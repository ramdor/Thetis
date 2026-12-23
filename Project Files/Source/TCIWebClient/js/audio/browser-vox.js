/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

"use strict";

// MW0LGE(ai) Browser VOX only owns requests that it started. Never persist an armed microphone.
let browserVox = null;

function browserMicProblem() {
  if (!state.connected || !state.authenticated || !state.radioReady) return "";
  if (!canUsePermission("tx_ptt")) return "PTT needs TX PTT permission.";
  if (!canUsePermission("tx_audio")) return "PTT needs TX Audio permission.";
  if (state.receiveOnly || !state.txEnabled) return "Thetis has disabled transmit.";
  if (!el.useMic.checked) return "For PTT, tick “Use mic in browser” under Audio.";
  if (!window.isSecureContext || !navigator.mediaDevices?.getUserMedia) return "Microphone unavailable. Use HTTPS or localhost.";
  if (el.codec.value === "off") return "For PTT, choose PCM or Opus under Audio.";
  if (el.codec.value === "opus" && canUsePermission("listen_rx_audio") && canUsePermission("change_rx_audio") &&
      (!window.AudioEncoder || !window.AudioData)) return "Opus encoding unavailable. Choose PCM under Audio.";
  if (!browserMicGain()) return "Browser microphone muted or level at zero.";
  return "";
}

function updateBrowserTxControls() {
  const issue = browserMicProblem();
  const request = state.txRequest;
  const available = canStartTx("tx_ptt") && !request && !issue && !document.hidden;
  if (browserVox && (issue || !state.connected || !state.authenticated || !state.radioReady ||
      browserVox.socket !== state.socket || browserVox.rx !== receiver() || document.hidden ||
      (!request?.browserVox && !state.txRelease?.browserVox && !available))) {
    disarmBrowserVox();
    return;
  }
  let message = issue;
  if (!message && state.connected && state.authenticated && state.radioReady) {
    if (state.txAudioStarting) message = "Waiting for the browser microphone…";
    else if (state.txAudioLastError && state.txAudioLastError !== "none") message = state.txAudioLastError;
    else if (request?.command === "TRX" && !request.confirmed) message = "Waiting for Thetis to confirm PTT…";
  }
  const status = $("pttStatus");
  status.hidden = !message;
  status.textContent = message;
  el.pttButton.title = request?.command === "TRX" ? "Release PTT" : message || "Toggle PTT";
  const button = $("browserVox");
  button.disabled = !browserVox && !available;
  button.setAttribute("aria-pressed", boolText(!!browserVox));
  button.textContent = browserVox ? "Disarm browser VOX" : "Arm browser VOX";
  if (!browserVox || !browserVox.running) $("browserVoxStatus").textContent = browserVox ? "Starting…" : "Off";
}

function disarmBrowserVox(release = true) {
  if (!browserVox) return;
  clearInterval(browserVox.timer);
  browserVox = null;
  if (release && state.txRequest?.browserVox) finishTxRequest();
  else updateBrowserTxControls();
}

async function toggleBrowserVox() {
  if (browserVox) return disarmBrowserVox();
  if (document.hidden || state.txRequest || !canStartTx("tx_ptt") || browserMicProblem()) return;
  const session = { socket: state.socket, rx: receiver(), attack: 0, level: -99, timer: 0 };
  browserVox = session;
  updateBrowserTxControls();
  const ready = await ensureTxMicCapture("vox");
  if (browserVox !== session) return;
  if (!ready || !canStartTx("tx_ptt") || state.txRequest || browserMicProblem()) return disarmBrowserVox();
  const capture = state.txAudioCapture;
  capture.clear();
  session.running = true;
  session.lastSample = performance.now();
  session.timer = setInterval(() => {
    if (browserVox !== session) return;
    const now = performance.now();
    if (document.hidden || browserMicProblem() || capture !== state.txAudioCapture || !capture.isActive() ||
        capture.context.state !== "running" || now - session.lastSample > 600) {
      disarmBrowserVox();
      return;
    }
    const request = state.txRequest;
    const sending = request?.browserVox;
    $("browserVoxStatus").textContent = (sending ? "PTT " : "Armed ") + Math.round(session.level) + " dB";
    if (sending && now >= session.releaseAt) {
      // A failed start needs manual rearming. A normal pause leaves the detector listening.
      request.voxComplete = request.confirmed && state.txAudioFramesSent > 0;
      finishTxRequest();
    }
  }, 50);
}

function handleBrowserVoxSamples(capture, samples) {
  const session = browserVox;
  if (!session?.running || capture !== state.txAudioCapture || !samples.length) return;
  const now = performance.now();
  if (document.hidden || now - session.lastSample > 600 || capture.context.state !== "running" || !browserMicGain()) {
    disarmBrowserVox();
    return;
  }
  session.lastSample = now;
  let power = 0;
  for (let i = 0; i < samples.length; i++) power += samples[i] * samples[i];
  session.level = 20 * Math.log10(Math.max(0.00001, browserMicGain() * Math.sqrt(power / samples.length)));
  const speaking = session.level >= Number($("browserVoxThreshold").value);
  if (!state.txRequest) {
    // Keep 100 ms of lead-in, including the attack, so the first consonant is sent.
    capture.queue.dropOldest(capture.queue.count - Math.floor(capture.sampleRate / 10));
    session.attack = speaking && !state.txRelease ? session.attack + samples.length : 0;
    if (session.attack < capture.sampleRate * 0.02) return;
    session.attack = 0;
    if (canStartTx("tx_ptt") && !browserMicProblem()) toggleTransmit("TRX", "tx_ptt", true);
  }
  if (speaking && state.txRequest?.browserVox) {
    session.releaseAt = now + Number($("browserVoxHang").value) + 1000 * capture.queue.count / capture.sampleRate;
  }
}

function setupBrowserVox() {
  $("browserVox").addEventListener("click", toggleBrowserVox);
  for (const id of ["browserVoxThreshold", "browserVoxHang"]) {
    const node = $(id);
    bindRangeSliderVisual(node);
    node.addEventListener("input", () => {
      node.nextElementSibling.textContent = node.value + (id === "browserVoxHang" ? " ms" : " dB");
    });
  }
}
