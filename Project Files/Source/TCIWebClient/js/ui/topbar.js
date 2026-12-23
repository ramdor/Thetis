/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

"use strict";

function percentControlValue(node, fallback) {
  if (!node) return fallback;
  const value = Number.parseFloat(node.value);
  return Number.isFinite(value) ? clamp(value, 0, 100) : fallback;
}

function normaliseBrowserMuteValue(node) {
  if (!node) return false;
  const muted = node.value === "1" || node.value === "true";
  node.value = muted ? "1" : "0";
  return muted;
}

function getBrowserSpeakerMuted() {
  return normaliseBrowserMuteValue(el.browserSpeakerMuted);
}

function getBrowserMicMuted() {
  return normaliseBrowserMuteValue(el.browserMicMuted);
}

function browserOutputGain() {
  if (getBrowserSpeakerMuted()) return 0;
  return percentControlValue(el.browserVolume, 100) / 100;
}

function browserMicGain() {
  if (!canUseTxAudio() || getBrowserMicMuted()) return 0;
  return percentControlValue(el.browserMicLevel, 100) / 100;
}

function scaleBrowserSamples(samples, gain) {
  if (!samples || samples.length === 0) return samples;
  const safeGain = Number.isFinite(gain) ? clamp(gain, 0, 1) : 1;
  if (safeGain >= 0.999) return samples;
  const output = new Float32Array(samples.length);
  for (let index = 0; index < samples.length; index++) output[index] = (samples[index] || 0) * safeGain;
  return output;
}

function updateBrowserAudioImage(button, image, fallback, source, fallbackText) {
  if (!button || !image || !fallback) return;
  fallback.textContent = fallbackText;
  if (image.dataset.browserSource === source) return;
  image.dataset.browserSource = source;
  image.classList.remove("loaded");
  button.classList.remove("image-loaded");
  button.classList.add("image-loading");
  image.src = source;
}

function updateBrowserAudioControls() {
  const speakerMuted = getBrowserSpeakerMuted();
  const micMuted = getBrowserMicMuted();
  const micVisible = canUseTxAudio();
  [el.browserMicMuted, el.browserMicButton, el.browserMicLevel].forEach((node) => {
    if (node) node.hidden = !micVisible;
  });
  [el.browserMicButton, el.browserMicLevel].forEach((node) => {
    if (node) node.disabled = !micVisible;
  });
  if (el.browserSpeakerButton) {
    el.browserSpeakerButton.classList.toggle("muted", speakerMuted);
    el.browserSpeakerButton.setAttribute("aria-pressed", boolText(speakerMuted));
    el.browserSpeakerButton.title = speakerMuted ? "Unmute browser audio" : "Mute browser audio";
  }
  if (el.browserMicButton) {
    el.browserMicButton.classList.toggle("muted", micMuted);
    el.browserMicButton.setAttribute("aria-pressed", boolText(micMuted));
    el.browserMicButton.title = micMuted ? "Unmute browser mic" : "Mute browser mic";
  }
  updateBrowserAudioImage(el.browserSpeakerButton, el.browserSpeakerIcon, el.browserSpeakerFallback, speakerMuted ? "speaker-mute-32.png" : "speaker-32.png", speakerMuted ? "MUT" : "VOL");
  updateBrowserAudioImage(el.browserMicButton, el.browserMicIcon, el.browserMicFallback, micMuted ? "mic-off-32.png" : "mic-on-32.png", micMuted ? "MMUT" : "MIC");
}

function setBrowserSpeakerMuted(muted, shouldPersist = true) {
  if (!el.browserSpeakerMuted) return;
  el.browserSpeakerMuted.value = muted ? "1" : "0";
  updateBrowserAudioControls();
  if (shouldPersist) persistSettings();
}

function setBrowserMicMuted(muted, shouldPersist = true) {
  if (!el.browserMicMuted || !canUseTxAudio()) return;
  el.browserMicMuted.value = muted ? "1" : "0";
  updateBrowserTxControls(); // MW0LGE(ai)
  updateBrowserAudioControls();
  if (shouldPersist) persistSettings();
}

function setupBrowserAudioImage(button, image) {
  if (!button || !image) return;
  image.addEventListener("load", () => {
    image.classList.add("loaded");
    button.classList.add("image-loaded");
    button.classList.remove("image-loading");
  });
  image.addEventListener("error", () => {
    image.classList.remove("loaded");
    button.classList.remove("image-loaded");
    button.classList.remove("image-loading");
  });
}

function setupBrowserAudioControls() {
  if (el.browserVolume) el.browserVolume.value = String(Math.round(percentControlValue(el.browserVolume, 100)));
  if (el.browserMicLevel) el.browserMicLevel.value = String(Math.round(percentControlValue(el.browserMicLevel, 100)));
  bindRangeSliderVisual(el.browserVolume);
  bindRangeSliderVisual(el.browserMicLevel);
  normaliseBrowserMuteValue(el.browserSpeakerMuted);
  normaliseBrowserMuteValue(el.browserMicMuted);
  setupBrowserAudioImage(el.browserSpeakerButton, el.browserSpeakerIcon);
  setupBrowserAudioImage(el.browserMicButton, el.browserMicIcon);
  if (el.browserSpeakerButton) el.browserSpeakerButton.addEventListener("click", () => setBrowserSpeakerMuted(!getBrowserSpeakerMuted(), true));
  if (el.browserMicButton) el.browserMicButton.addEventListener("click", () => setBrowserMicMuted(!getBrowserMicMuted(), true));
  if (el.browserVolume) {
    el.browserVolume.addEventListener("input", () => setBrowserSpeakerMuted(false, false));
    el.browserVolume.addEventListener("change", () => {
      setBrowserSpeakerMuted(false, false);
      persistSettings();
    });
  }
  if (el.browserMicLevel) {
    el.browserMicLevel.addEventListener("input", () => setBrowserMicMuted(false, false));
    el.browserMicLevel.addEventListener("change", () => {
      setBrowserMicMuted(false, false);
      persistSettings();
    });
  }
  updateBrowserAudioControls();
}
