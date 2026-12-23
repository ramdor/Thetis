/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

"use strict";

function audioRateForCodec() {
  const requested = Math.min(48000, intValue(el.audioRate, 48000));
  if (String(requested) !== el.audioRate.value) el.audioRate.value = String(requested);
  if (el.codec.value === "pcm" && requested === 16000) {
    if (el.audioRate.value !== "48000") el.audioRate.value = "48000";
    return 48000;
  }
  return requested;
}

function getAudioAdaptiveResamplingEnabled() {
  return !!(el.audioAdaptiveResampling && el.audioAdaptiveResampling.checked);
}

function getAudioBufferSettings() {
  const profile = String(el.audioNetworkProfile ? el.audioNetworkProfile.value : "balanced");
  const preset = AUDIO_NETWORK_PROFILES[profile];
  if (preset) {
    return {
      profile,
      startSeconds: preset.startMs / 1000,
      maxSeconds: preset.maxMs / 1000,
      capacitySeconds: preset.capacityMs / 1000
    };
  }
  const startMs = clamp(intValue(el.audioStartBufferMs, 140), 20, 1000);
  const maxMs = clamp(intValue(el.audioMaxBufferMs, Math.max(450, startMs + 80)), startMs + 40, 2500);
  const capacityMs = clamp(intValue(el.audioBufferCapacityMs, Math.max(650, maxMs + 120)), maxMs + 40, 3000);
  if (el.audioStartBufferMs) el.audioStartBufferMs.value = String(startMs);
  if (el.audioMaxBufferMs) el.audioMaxBufferMs.value = String(maxMs);
  if (el.audioBufferCapacityMs) el.audioBufferCapacityMs.value = String(capacityMs);
  return {
    profile: "custom",
    startSeconds: startMs / 1000,
    maxSeconds: maxMs / 1000,
    capacitySeconds: capacityMs / 1000
  };
}

function applyAudioProfileControls(updatePresetValues = true) {
  const profile = String(el.audioNetworkProfile ? el.audioNetworkProfile.value : "balanced");
  const preset = AUDIO_NETWORK_PROFILES[profile];
  const custom = !preset;
  if (preset && updatePresetValues) {
    el.audioStartBufferMs.value = String(preset.startMs);
    el.audioMaxBufferMs.value = String(preset.maxMs);
    el.audioBufferCapacityMs.value = String(preset.capacityMs);
  }
  [el.audioStartBufferMs, el.audioMaxBufferMs, el.audioBufferCapacityMs].forEach((node) => {
    if (node) node.disabled = !custom;
  });
  if (state.audioOut) state.audioOut.applySettings();
}

function opusFrameMsValue() {
  return normalizeOpusFrameMs(floatValue(el.opusFrameMs, 20));
}

function opusPacketSamplesFor(rate, frameMs) {
  return Math.max(1, Math.round(rate * normalizeOpusFrameMs(frameMs) / 1000));
}

function syncAudioControlsToCSharp() {
  if (!canUsePermission("change_rx_audio")) return;
  const codec = el.codec.value;
  const isOff = codec === "off";
  const isOpus = codec === "opus";
  const sampleRate = audioRateForCodec();
  if (state.previousAudioCodec !== "opus" && codec === "opus") {
    state.lastPcmPacketSamples = el.packetSamples.value || state.lastPcmPacketSamples || "512";
  }
  if (isOpus) {
    const opusPacketSamples = String(opusPacketSamplesFor(sampleRate, opusFrameMsValue()));
    if ([...el.packetSamples.options].some((option) => option.value === opusPacketSamples)) {
      el.packetSamples.value = opusPacketSamples;
    }
  } else if (state.previousAudioCodec === "opus" && state.lastPcmPacketSamples) {
    el.packetSamples.value = state.lastPcmPacketSamples;
  }
  el.packetSamples.disabled = isOff || isOpus;
  el.opusApplication.disabled = isOff || !isOpus;
  el.opusSignal.disabled = isOff || !isOpus;
  el.opusBandwidth.disabled = isOff || !isOpus;
  el.opusBitrate.disabled = isOff || !isOpus;
  el.opusComplexity.disabled = isOff || !isOpus;
  el.opusFrameMs.disabled = isOff || !isOpus;
  el.opusVbr.disabled = isOff || !isOpus;
  el.opusCvbr.disabled = isOff || !isOpus;
  el.opusFec.disabled = isOff || !isOpus;
  el.opusDtx.disabled = isOff || !isOpus;
  el.opusPacketLoss.disabled = isOff || !isOpus;
  state.previousAudioCodec = codec;
}

function syncConnectionControlsToCSharp() {
  updateReceiverButtons();
}

function displayTimingValue(node) {
  const value = clamp(floatValue(node, Number(node.defaultValue)), Number(node.min), Number(node.max));
  return node === el.displayKeyframe ? Math.trunc(value) : Number(value.toFixed(1));
}

function syncRfControlsToCSharp() {
  if (!canUsePermission("change_display")) return;
  const mode = el.rfMode.value;
  const isIq = mode === "IQ";
  const isDisplay = mode === "Display";
  el.iqRate.disabled = !isIq;
  if (el.rfAverage) el.rfAverage.disabled = !isIq;
  const displayControls = [
    el.displayPixels,
    el.displayRate,
    el.rfWaterfallFramesPerLine,
    el.displayMousewheelZoomStep,
    el.displayFft,
    el.displayWindow,
    el.displayDetector,
    el.displayAverage,
    el.displayMin,
    el.displayMax,
    el.displayAvgTime,
    el.displayAccuracy,
    el.displayKeyframe,
    el.quantBits,
    el.displayOneHz,
    el.displayDelta,
    el.displayBlockDelta,
    el.displayAdaptive
  ];
  displayControls.forEach((node) => { if (node) node.disabled = !isDisplay; });
  if (isDisplay) {
    el.displayBlockDelta.disabled = !el.displayDelta.checked;
    el.displayAdaptive.disabled = !el.displayDelta.checked || !el.displayBlockDelta.checked;
  }
}
