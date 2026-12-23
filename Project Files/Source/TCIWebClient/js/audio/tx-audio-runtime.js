/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

"use strict";

function resetTxAudioCounters() {
  clearTxAudioReconfigureWait();
  state.txAudioChronoFrames = 0;
  state.txAudioFramesSent = 0;
  state.txAudioBytesSent = 0;
  state.txAudioUnderflows = 0;
  state.txAudioDroppedSamples = 0;
  state.txAudioLastError = "none";
  state.txAudioLastFormat = -1;
  state.txAudioLastSentAt = 0;
  state.txOpusLoggedEncode = false;
}

async function ensureTxAudioForPtt(request) {
  if (!requireUiPermission("tx_ptt") || !requireUiPermission("tx_audio")) return false;
  const settings = getAudioSettingsLikeCSharp();
  if (settings.codec === "off") {
    log("TX audio needs the audio codec set to pcm or opus.");
    return false;
  }
  // Without RX audio negotiation Thetis requests its default PCM stream, regardless of saved preferences.
  request.negotiatedAudio = canUsePermission("listen_rx_audio") && canUsePermission("change_rx_audio");
  if (request.negotiatedAudio && settings.codec === "opus" && (!("AudioEncoder" in window) || !("AudioData" in window))) {
    log("TX Opus encode needs WebCodecs AudioEncoder support in this browser.");
    return false;
  }
  if (!await ensureTxMicCapture("ptt") || state.txRequest !== request) return false;
  state.txAudioSettings = settings;
  if (state.txAudioCapture && !request.browserVox) state.txAudioCapture.clear(); // MW0LGE(ai) Keep the start of speech.
  resetTxAudioCounters();
  return true;
}

function stopTxAudioCapture() {
  disarmBrowserVox(); // MW0LGE(ai)
  clearTxAudioReconfigureWait();
  const capture = state.txAudioCapture;
  state.txAudioCapture = null;
  state.txAudioStarting = null;
  state.txAudioLoggedStart = false;
  state.txAudioSettings = null;
  if (capture) capture.stop();
  if (state.txOpusEncoder) state.txOpusEncoder.reset();
}

function releaseTxAudioAfterPtt() {
  if (el.useMic && el.useMic.checked && state.connected && state.socket && state.socket.readyState === WebSocket.OPEN) {
    if (state.txAudioCapture && state.txAudioCapture.isActive()) {
      state.txAudioCapture.clear();
      if (state.txOpusEncoder) state.txOpusEncoder.reset();
      return;
    }
    if (state.txAudioStarting) return;
  }
  stopTxAudioCapture();
}

function stopTxAudioForPageExit() {
  finishTxRequest(true, sendBestEffortPageExitTciCommand);
  stopTxAudioCapture();
}

function abortTxAudio(reason) {
  const message = String(reason || "TX audio stopped");
  if (state.txAudioLastError !== message) {
    state.txAudioLastError = message;
    log(message);
  }
  if (state.txRequest && state.txRequest.command === "TRX") finishTxRequest();
  stopTxAudioCapture();
  updateRadioControlButtons();
  updateRfTitle();
  scheduleRender();
}

function feedTxMicSpectrum(samples, sampleRate) {
  if (!state.txActive || !samples || samples.length === 0 || !isAudioSpectrumVisible()) return;
  if (sampleRate > 0) state.lastAudioRate = sampleRate;
  state.audioRing.write(samples);
  scheduleRender(RENDER_DIRTY_AUDIO);
}

function handleTxChronoFrame(frame) {
  if (!frame || (frame.receiver !== 0 && frame.receiver !== 1)) return;
  const request = state.txRequest;
  // The audio clock belongs to this socket, but follows the radio's current TX VFO.
  if (request && state.txSourceRequested && request.rx !== frame.receiver) {
    request.pttRx = frame.receiver;
    finishTxRequest();
  }
  const release = state.txRelease;
  if (release && release.command === "TRX") {
    if (frame.receiver !== release.rx && release.pttRx === undefined) {
      release.pttRx = frame.receiver;
      if (release.confirmed) sendTxRelease(release);
    }
    if (release.confirmed) return;
    clearTimeout(release.timer);
    release.confirmed = true;
    sendTxRelease(release);
    if (release.disconnectTimer) clearTxRelease();
    else release.timer = setTimeout(clearTxRelease, TX_RESPONSE_TIMEOUT_MS);
    return;
  }
  if (!request || !state.txSourceRequested || request.rx !== frame.receiver) return;
  if (!request.confirmed) {
    request.confirmed = true;
    armTxTimeout(request);
  }
  if (!state.txActive) return;
  if (shouldIgnoreTxChronoFrameDuringReconfigure(frame)) return;
  if (!state.txAudioCapture || !state.txAudioCapture.isActive()) {
    abortTxAudio("TX microphone capture is not active");
    return;
  }
  const settings = state.txAudioSettings || getAudioSettingsLikeCSharp();
  if (settings.codec === "off") return;
  const channels = frame.channels === 2 ? 2 : 1;
  const sampleRate = frame.sampleRate || settings.sampleRate || 48000;
  // Legacy PCM clocks count samples per channel until the client negotiates stream settings.
  const scalarSampleCount = frame.length * (!request.negotiatedAudio && frame.format === 3 ? channels : 1);
  if (scalarSampleCount <= 0) return;
  const monoSampleCount = channels > 0 ? Math.ceil(scalarSampleCount / channels) : scalarSampleCount;
  // Silence and mute still deliver samples. An empty capture queue is only zero padding.
  const hasSamples = state.txAudioCapture.hasSamples();
  const monoSamples = scaleBrowserSamples(state.txAudioCapture.readMono(monoSampleCount, sampleRate), browserMicGain());
  feedTxMicSpectrum(monoSamples, sampleRate);
  const interleaved = expandTxMonoSamples(monoSamples, channels, scalarSampleCount);
  state.txAudioChronoFrames++;
  if (hasSamples) request.hasMicSamples = true;
  if (frame.format === 10) {
    if (!state.txOpusEncoder) state.txOpusEncoder = new WebCodecsOpusEncoder();
    state.txOpusEncoder.encode(interleaved, sampleRate, channels, frame, settings.opus).catch((error) => {
      if (state.txRequest !== request) return;
      state.txAudioLastError = error && error.message ? error.message : String(error || "TX Opus encode failed");
      logDiagnostic("tx-opus-encode", `TX Opus encode failed: ${state.txAudioLastError}`);
      abortTxAudio("TX Opus encoder failed");
    });
    return;
  }
  const payload = buildTxFloatPayload(frame, interleaved, sampleRate, channels);
  state.txAudioLastFormat = 3;
  sendBinaryFrame(payload, true);
}

function expandTxMonoSamples(monoSamples, channels, scalarSampleCount) {
  const safeChannels = Math.max(1, channels || 1);
  const output = new Float32Array(Math.max(0, scalarSampleCount || 0));
  for (let index = 0; index < output.length; index++) {
    const sourceIndex = Math.floor(index / safeChannels);
    let sample = monoSamples && sourceIndex < monoSamples.length ? monoSamples[sourceIndex] : 0;
    if (!Number.isFinite(sample)) sample = 0;
    output[index] = clamp(sample, -1, 1);
  }
  return output;
}

function writeTxHeader(view, frame, format, sampleRate, channels, scalarSampleCount) {
  view.setUint32(0, Math.max(0, frame.receiver || 0), true);
  view.setUint32(4, Math.max(0, sampleRate || 48000), true);
  view.setUint32(8, format, true);
  view.setUint32(12, 0, true);
  view.setUint32(16, 0, true);
  view.setUint32(20, Math.max(0, scalarSampleCount || 0), true);
  view.setUint32(24, TX_AUDIO_STREAM_TYPE, true);
  view.setUint32(28, Math.max(1, channels || 1), true);
  if (frame.reservedBytes && frame.reservedBytes.length) new Uint8Array(view.buffer, 32, 32).set(frame.reservedBytes.subarray(0, 32));
}

function buildTxFloatPayload(frame, interleaved, sampleRate, channels) {
  const scalarSampleCount = interleaved.length;
  const buffer = new ArrayBuffer(64 + scalarSampleCount * 4);
  const view = new DataView(buffer);
  writeTxHeader(view, frame, 3, sampleRate, channels, scalarSampleCount);
  for (let index = 0; index < scalarSampleCount; index++) view.setFloat32(64 + index * 4, interleaved[index] || 0, true);
  return buffer;
}

function buildTxOpusPayload(frame, encodedBytes, sampleRate, channels, scalarSampleCountOverride = 0) {
  const payloadBytes = encodedBytes || new Uint8Array(0);
  const scalarSampleCount = scalarSampleCountOverride > 0 ? scalarSampleCountOverride : frame.length > 0 ? frame.length : 0;
  const buffer = new ArrayBuffer(64 + payloadBytes.length);
  const view = new DataView(buffer);
  writeTxHeader(view, frame, 10, sampleRate, channels, scalarSampleCount);
  new Uint8Array(buffer, 64).set(payloadBytes);
  return buffer;
}

function normalizeOpusText(value, fallback, allowed) {
  const text = String(value || fallback || "").trim().toLowerCase();
  return allowed && allowed.indexOf(text) >= 0 ? text : fallback;
}

function normalizeOpusFrameMs(frameMs) {
  const valid = [2.5, 5, 10, 20, 40, 60];
  let best = 20;
  let bestDistance = Infinity;
  for (const value of valid) {
    const distance = Math.abs(value - frameMs);
    if (distance < bestDistance) {
      best = value;
      bestDistance = distance;
    }
  }
  return best;
}
