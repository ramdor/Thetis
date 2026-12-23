/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

"use strict";

let sideMeterImageReady = false;
let sideMeterFloatImageReady = false;

function syncDebugRibbonVisibility(shouldPersist) {
  const show = !!(el.showDebugRibbon && el.showDebugRibbon.checked);
  if (el.rfDebugRibbon) {
    const header = el.rfDebugRibbon.parentElement;
    el.rfDebugRibbon.hidden = !show;
    el.rfDebugRibbon.style.display = show ? "" : "none";
    if (header) header.hidden = !show;
  }
  if (shouldPersist) persistSettings();
}

function log(message) {
  const date = new Date();
  const stamp = date.toLocaleTimeString();
  el.log.value += `[${stamp}] ${message}\n`;
  el.log.scrollTop = el.log.scrollHeight;
}

function formatDurationMs(value) {
  if (!Number.isFinite(value)) return "n/a";
  if (value < 1000) return `${Math.round(value)} ms`;
  return `${(value / 1000).toFixed(2)} s`;
}

function formatBitRate(kbps) {
  const value = Number(kbps);
  if (!Number.isFinite(value) || value <= 0) return "0.0 kbit/s";
  if (value >= 1000) return `${(value / 1000).toFixed(value >= 10000 ? 1 : 2)} Mbit/s`;
  return `${value.toFixed(value >= 100 ? 0 : 1)} kbit/s`;
}

function beginAudioTransitionGrace(now = performance.now()) {
  state.audioTransitionSuppressUntilAt = Math.max(state.audioTransitionSuppressUntilAt || 0, now + AUDIO_TX_RX_TRANSITION_GRACE_MS);
  state.audioLastPacketAt = 0;
  state.audioExpectedPacketMs = 0;
}

function isAudioTransitionGraceActive(now = performance.now()) {
  return !!state.audioTransitionSuppressUntilAt && now < state.audioTransitionSuppressUntilAt;
}

function noteLinkQualityEvent(kind, count = 1) {
  const amount = Math.max(1, Math.round(Number(count) || 1));
  if (kind === "audio") {
    if (isAudioTransitionGraceActive()) return;
    state.linkQualityPendingAudioDrops += amount;
  } else if (kind === "display") state.linkQualityPendingDisplayErrors += amount;
}

function logDiagnostic(key, message, minIntervalMs = DIAGNOSTIC_LOG_MIN_INTERVAL_MS) {
  const now = performance.now();
  const last = state.diagnosticLastLogAt[key] || 0;
  if (last && now - last < minIntervalMs) return false;
  state.diagnosticLastLogAt[key] = now;
  log(message);
  return true;
}

function resetStreamDiagnostics(scope = "all") {
  if (scope === "all" || scope === "audio") {
    state.audioLastPacketAt = 0;
    state.audioExpectedPacketMs = 0;
    state.audioSuspectedMissingFrames = 0;
    state.audioOutputDrops = 0;
    state.audioOutputUnderruns = 0;
    state.audioInvalidPackets = 0;
    state.audioReconfigureUntilAt = 0;
    state.audioTransitionSuppressUntilAt = 0;
    state.audioExpectedReceiver = -1;
    state.audioExpectedFormat = -1;
    state.audioExpectedSampleRate = 0;
    state.audioExpectedChannels = 0;
    state.audioExpectedScalarLength = 0;
  }
  if (scope === "all" || scope === "audio") {
    clearTxAudioReconfigureWait();
  }
  if (scope === "all" || scope === "display") {
    state.displayDecodeDrops = 0;
    state.displayInvalidPackets = 0;
  }
  if (scope === "all") {
    state.linkQualityHistory = [];
    state.linkQualityLastSampleAt = 0;
    state.linkQualityPendingAudioDrops = 0;
    state.linkQualityPendingDisplayErrors = 0;
  }
  state.diagnosticLastLogAt = {};
}

function noteAudioPacketTiming(frame, now) {
  if (isAudioTransitionGraceActive(now)) {
    state.audioLastPacketAt = now;
    return;
  }
  const sampleRate = frame && frame.sampleRate > 0 ? frame.sampleRate : state.lastAudioRate;
  const channels = frame && frame.channels > 0 ? frame.channels : intValue(el.audioChannels, 1);
  const scalarSamples = frame && frame.length > 0 ? frame.length : 0;
  const samplesPerChannel = channels > 0 && scalarSamples > 0 ? Math.max(1, Math.floor(scalarSamples / channels)) : 0;
  const expectedMs = sampleRate > 0 && samplesPerChannel > 0 ? (samplesPerChannel * 1000) / sampleRate : state.audioExpectedPacketMs;
  if (expectedMs > 0) state.audioExpectedPacketMs = expectedMs;
  if (state.audioLastPacketAt && expectedMs > 0) {
    const gapMs = now - state.audioLastPacketAt;
    const thresholdMs = Math.max(expectedMs * 2.5, expectedMs + AUDIO_GAP_GRACE_MS);
    if (gapMs > thresholdMs) {
      const softLongFrameGap = expectedMs >= 40 && gapMs <= expectedMs * 4;
      if (!softLongFrameGap || isAudioOutputUnderPressure(expectedMs, now)) {
        const missed = Math.max(1, Math.floor(gapMs / expectedMs) - 1);
        state.audioSuspectedMissingFrames += missed;
        logDiagnostic(
          "audio-gap",
          `Audio gap ${formatDurationMs(gapMs)}; missed ${missed}, total ${state.audioSuspectedMissingFrames}`
        );
      }
    }
  }
  state.audioLastPacketAt = now;
}

function noteAudioOutputStarvation() {
  state.audioLastOutputStarvationAt = performance.now();
}

function isAudioOutputUnderPressure(expectedMs, now) {
  if (!el.playAudio || !el.playAudio.checked || !state.audioOut) return false;
  if (state.audioLastOutputStarvationAt && now - state.audioLastOutputStarvationAt < 1200) return true;
  return state.audioOut.isUnderPressure(expectedMs);
}


function setStatus(text) {
  el.statusText.textContent = text;
  if (el.subtitleText) el.subtitleText.textContent = text;
  if (el.statusLight) {
    const lower = String(text || "").toLowerCase();
    const connected = lower === "connected";
    const connecting = lower.indexOf("connecting") >= 0;
    el.statusLight.classList.toggle("connected", connected);
    el.statusLight.classList.toggle("connecting", connecting);
    el.statusLight.classList.toggle("disconnected", !connected && !connecting);
  }
}

function setStream(text) {
  if (el.streamText) el.streamText.textContent = text;
}





function clearDisplayFrameState() {
  if (state.displayDecoder) state.displayDecoder.clear(receiver());
}

function invalidateRfSpectrumScale() {
  state.lastRfSpectrumScaleMinDbm = 0;
  state.lastRfSpectrumScaleMaxDbm = 0;
  state.hasLastRfSpectrumScale = false;
}

function resetRfRawDbmRange() {
  state.rfRawMinDbm = 0;
  state.rfRawMaxDbm = 0;
  state.hasRfRawDbmRange = false;
  setTextIfChanged(el.rfRawDbmRange, "Raw min n/a max n/a dBm");
}

function updateRfRawDbmRangeFromSpectrum(spectrum) {
  if (!spectrum || !spectrum.length) {
    resetRfRawDbmRange();
    return;
  }
  let minDbm = Infinity;
  let maxDbm = -Infinity;
  for (let i = 0; i < spectrum.length; i++) {
    const value = spectrum[i];
    if (!Number.isFinite(value)) continue;
    if (value < minDbm) minDbm = value;
    if (value > maxDbm) maxDbm = value;
  }
  if (!Number.isFinite(minDbm) || !Number.isFinite(maxDbm)) {
    resetRfRawDbmRange();
    return;
  }
  state.rfRawMinDbm = minDbm;
  state.rfRawMaxDbm = maxDbm;
  state.hasRfRawDbmRange = true;
}

function formatRfRawDbmRangeText() {
  if (!state.hasRfRawDbmRange) return "Raw min n/a max n/a dBm";
  return `Raw min ${state.rfRawMinDbm.toFixed(1)} max ${state.rfRawMaxDbm.toFixed(1)} dBm`;
}

function beginRfDisplayRangeTransition() {
  state.holdRfSpectrumUntilNextDisplayFrame = true;
  invalidateRfSpectrumScale();
  resetRfRawDbmRange();
  scheduleRender(RENDER_DIRTY_RF);
}
