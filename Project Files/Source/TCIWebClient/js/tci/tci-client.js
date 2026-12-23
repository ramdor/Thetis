/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

"use strict";

function formatWebSocketCloseCode(code) {
  switch (code) {
    case 1000: return "normal closure";
    case 1001: return "going away";
    case 1002: return "protocol error";
    case 1003: return "unsupported data";
    case 1005: return "no status received";
    case 1006: return "abnormal closure";
    case 1007: return "invalid frame payload";
    case 1008: return "policy violation";
    case 1009: return "message too big";
    case 1010: return "extension required";
    case 1011: return "internal error";
    case 1012: return "service restart";
    case 1013: return "try again later";
    case 1014: return "bad gateway";
    case 1015: return "TLS handshake failure";
  }
  if (code >= 3000 && code <= 4999) return "application defined";
  return "unknown";
}

function formatWebSocketCloseEvent(event) {
  if (!event) return "close details unavailable";
  const code = Number.isFinite(event.code) ? event.code : 0;
  const clean = event.wasClean ? "clean" : "not clean";
  const reason = event.reason ? event.reason : "no reason";
  return `code ${code} ${formatWebSocketCloseCode(code)}, ${clean}, reason: ${reason}`;
}

function sendRawCommand(command, trackLastCommand) {
  if (!state.socket || state.socket.readyState !== WebSocket.OPEN) {
    if (!isAuthenticationCommand(command)) log(`Not connected: ${command}`);
    return false;
  }
  state.socket.send(command);
  state.outboundBytes += TEXT_ENCODER.encode(command).length;
  if (trackLastCommand && /^(AUDIO_|DISPLAY_|IQ_|TRX|VFO|DDS|RX_FILTER|MODULATION)/i.test(command)) {
    state.audioLastCommand = command.length > 48 ? command.slice(0, 45) + "..." : command;
  }
  return true;
}

function sendBestEffortPageExitCommand(command) {
  if (!command || !state.socket || state.socket.readyState !== WebSocket.OPEN) return false;
  try {
    state.socket.send(command);
    state.outboundBytes += TEXT_ENCODER.encode(command).length;
    return true;
  } catch {
    return false;
  }
}

function send(command) {
  if (isAuthenticationCommand(command)) return sendRawCommand(command, false);
  if (state.connected && !state.authenticated) {
    showPermissionDenied("authentication");
    return false;
  }
  const permission = getRequiredPermissionForCommand(command);
  if (!canUsePermission(permission)) {
    showPermissionDenied(permission || getOutgoingCommandName(command));
    return false;
  }
  const sent = sendRawCommand(command, true);
  if (sent) syncRfOverlayModeOptions();
  return sent;
}

function sendBinaryFrame(payload, trackTxAudio = false) {
  if (trackTxAudio && (!state.txActive || !state.txSourceRequested || !canUseTxAudio())) return false;
  if (!payload || !state.socket || state.socket.readyState !== WebSocket.OPEN) return false;
  const byteLength = payload.byteLength || payload.length || 0;
  try {
    state.socket.send(payload);
    state.outboundBytes += byteLength;
    if (trackTxAudio) {
      state.txAudioFramesSent++;
      state.txAudioBytesSent += byteLength;
      state.txAudioLastSentAt = performance.now();
      // Require both fresh capture samples and successful packet output, including asynchronous Opus.
      const request = state.txRequest;
      if (request && request.hasMicSamples) {
        request.hasMicSamples = false;
        armTxTimeout(request);
      }
    }
    return true;
  } catch (error) {
    state.txAudioLastError = error && error.message ? error.message : String(error || "send failed");
    logDiagnostic("tx-audio-send", `TX audio send failed: ${state.txAudioLastError}`);
    return false;
  }
}

function sendCoalesced(key, command, intervalMs, immediate = false) {
  if (!key || !command) return Promise.resolve(false);
  const now = performance.now();
  let stateEntry = state.coalescedCommands.get(key);
  if (!stateEntry) {
    stateEntry = { lastSentAt: 0, pendingCommand: "", timer: 0 };
    state.coalescedCommands.set(key, stateEntry);
  }
  if (immediate) {
    if (stateEntry.timer) clearTimeout(stateEntry.timer);
    stateEntry.timer = 0;
    stateEntry.pendingCommand = "";
    stateEntry.lastSentAt = now;
    return Promise.resolve(send(command));
  }
  if (!stateEntry.lastSentAt || now - stateEntry.lastSentAt >= intervalMs) {
    stateEntry.lastSentAt = now;
    return Promise.resolve(send(command));
  }
  stateEntry.pendingCommand = command;
  if (stateEntry.timer) clearTimeout(stateEntry.timer);
  const dueMs = Math.max(1, intervalMs - (now - stateEntry.lastSentAt));
  stateEntry.timer = setTimeout(() => {
    const pending = stateEntry.pendingCommand;
    stateEntry.pendingCommand = "";
    stateEntry.timer = 0;
    if (!pending) return;
    stateEntry.lastSentAt = performance.now();
    send(pending);
  }, dueMs);
  return Promise.resolve(true);
}

function clearCoalescedCommands() {
  for (const entry of state.coalescedCommands.values()) {
    if (entry.timer) clearTimeout(entry.timer);
  }
  state.coalescedCommands.clear();
}

function cancelCoalescedCommand(key) {
  const entry = state.coalescedCommands.get(key);
  if (entry && entry.timer) clearTimeout(entry.timer);
  state.coalescedCommands.delete(key);
}

// MW0LGE(ai) Only the embedded Thetis server advertises this configuration.
async function discoverTciEndpoint() {
  const config = document.querySelector('meta[name="thetis-config"]');
  if (!config || el.endpoint.value || !/^https?:$/.test(location.protocol)) return;
  const controller = new AbortController();
  const timer = setTimeout(() => controller.abort(), 4000);
  try {
    const response = await fetch(config.content, { mode: "same-origin", cache: "no-store", signal: controller.signal });
    if (!response.ok) return;
    const { tciPort } = await response.json();
    if (el.endpoint.value || state.socket) return;
    const secure = location.protocol === "https:";
    if (!Number.isInteger(tciPort) || tciPort < 1 || tciPort > 65535) {
      setStatus(secure ? "TCI WSS unavailable. Check Thetis and reload." : "TCI unavailable. Check Thetis and reload.");
      return;
    }
    el.endpoint.dataset.discovered = `${secure ? "wss" : "ws"}://${location.hostname}:${tciPort}/`;
    el.endpoint.value = el.endpoint.dataset.discovered;
  } catch (error) {
    log("Could not load the Thetis endpoint. Enter it manually.");
  } finally {
    clearTimeout(timer);
  }
}

async function connect() {
  if (state.connected || state.socket) return;
  resetAuthenticationState();
  persistSettings();
  const endpoint = el.endpoint.value.trim();
  if (!/^wss?:\/\//i.test(endpoint)) {
    setStatus("Enter a ws:// or wss:// endpoint");
    applySidePanelCollapsedState(el.leftSideControls.contains(el.endpoint) ? "left" : "right", false);
    setSideGroupOpen(el.endpoint.closest("details"), true);
    el.endpoint.focus();
    log("Endpoint must start with ws:// or wss://");
    return;
  }

  let socket;
  try {
    socket = new WebSocket(endpoint);
  } catch (error) {
    setStatus("Connection failed");
    setStream("Closed");
    log("WebSocket could not open: " + error.message);
    return;
  }
  let timedOut = false;
  const connectionId = ++state.connectionId;
  setStatus("Connecting...");
  setStream("Connecting");
  el.connectButton.disabled = true;
  el.disconnectButton.disabled = false;
  socket.binaryType = "arraybuffer";
  state.socket = socket;
  syncConnectionControlsToCSharp();
  if (state.connectionTimer) clearTimeout(state.connectionTimer);
  state.connectionTimer = setTimeout(() => {
    if (state.connectionId !== connectionId || state.socket !== socket || socket.readyState !== WebSocket.CONNECTING) {
      return;
    }

    timedOut = true;
    log(`Connection timeout after ${(CONNECT_TIMEOUT_MS / 1000).toFixed(0)} seconds: ${endpoint}`);
    setStatus("Connection timeout");
    setStream("Timed out");
    try {
      socket.close();
    } catch {
    }
  }, CONNECT_TIMEOUT_MS);

  socket.onopen = async () => {
    if (state.connectionId !== connectionId || state.socket !== socket) {
      try {
        socket.close();
      } catch {
      }
      return;
    }

    if (state.connectionTimer) clearTimeout(state.connectionTimer);
    state.connectionTimer = 0;
    state.connected = true;
    syncConnectionControlsToCSharp();
    state.audioBytes = 0;
    state.inboundBytes = 0;
    state.outboundBytes = 0;
    state.lastRateInboundBytes = 0;
    state.lastRateOutboundBytes = 0;
    state.lastRateAt = performance.now();
    state.rxKbps = 0;
    state.txKbps = 0;
    state.roundTripMs = -1;
    state.roundTripProbeAt = 0;
    state.roundTripProbeSentAt = [];
    resetStreamDiagnostics("all");
    clearReceiverState();
    resetReceiverAudioArrays();
    resetCanonicalReceiverStates();
    restoreReceiverState(receiver());
    clearCoalescedCommands();
    el.disconnectButton.disabled = false;
    setStatus("Connected");
    log(`Connected to ${endpoint}`);
    refreshPermissionUi();
  };

  socket.onmessage = (event) => {
    if (state.connectionId !== connectionId || state.socket !== socket) return;
    if (typeof event.data === "string") {
      state.inboundBytes += event.data.length;
      handleText(event.data);
    } else {
      state.inboundBytes += event.data.byteLength || 0;
      handleBinary(event.data);
    }
  };

  socket.onerror = () => {
    if (state.connectionId !== connectionId || state.socket !== socket) return;
    log("WebSocket error");
    if (!state.connected) {
      setStatus("Connection failed");
      setStream("Error");
    }
  };

  socket.onclose = (event) => {
    if (state.connectionId !== connectionId || state.socket !== socket) return;
    const closeDetails = formatWebSocketCloseEvent(event);
    if (state.connectionTimer) clearTimeout(state.connectionTimer);
    state.connectionTimer = 0;
    state.connected = false;
    state.rfActive = false;
    finishTxRequest(false);
    clearTxRelease();
    stopTxAudioCapture();
    if (state.opusDecoder) state.opusDecoder.reset();
    if (state.audioOut) state.audioOut.clear();
    state.socket = null;
    syncConnectionControlsToCSharp();
    state.displayDecoder.clear();
    clearCoalescedCommands();
    state.roundTripMs = -1;
    state.roundTripProbeSentAt = [];
    clearReceiverState();
    resetReceiverAudioArrays();
    state.receivers = [];
    el.connectButton.disabled = false;
    el.disconnectButton.disabled = true;
    resetAuthenticationState();
    setStatus(timedOut ? "Connection timeout" : "Disconnected");
    setStream(timedOut ? "Timed out" : "Closed");
    log(timedOut ? `Connection attempt closed after timeout: ${closeDetails}` : `Disconnected: ${closeDetails}`);
  };
}

function disconnect() {
  if (!state.socket) return;
  const socket = state.socket;
  finishTxRequest();
  stopTxAudioCapture();
  const release = state.txRelease;
  if (socket.readyState === WebSocket.OPEN && release && release.command === "TRX" && !release.confirmed) {
    if (!release.disconnectTimer) release.disconnectTimer = setTimeout(clearTxRelease, TX_RESPONSE_TIMEOUT_MS);
    return;
  }
  if (socket.readyState !== WebSocket.OPEN) {
    try {
      socket.close();
    } catch {
    }
    return;
  }

  try {
    if (canUsePermission("view_status")) {
      sendTciCommand("RX_SENSORS_ENABLE_EX", [receiver(), 0, false, RX_SENSOR_UPDATE_INTERVAL_MS]);
      sendTciCommand("TX_SENSORS_ENABLE", boolText(false));
    }
    stopRf();
    if (canUsePermission("listen_rx_audio") && el.codec.value !== "off") sendTciCommand("AUDIO_STOP", receiver());
    if (state.audioOut) state.audioOut.clear();
    socket.close(1000, "Client disconnect");
  } catch {
    socket.close();
  }
}
