/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

"use strict";

function intValue(node, fallback) {
  const value = Number.parseInt(node.value, 10);
  return Number.isFinite(value) ? value : fallback;
}

function floatValue(node, fallback) {
  const value = Number.parseFloat(node.value);
  return Number.isFinite(value) ? value : fallback;
}

function clamp(value, min, max) {
  return Math.max(min, Math.min(max, value));
}

function boolText(value) {
  return value ? "true" : "false";
}


function getSideControlsToggleLabelOffsetPx() {
  if (!el || !el.sideControlsToggle) return 0;
  const rect = el.sideControlsToggle.getBoundingClientRect();
  if (rect.width > 0) return rect.width / 2;
  const style = window.getComputedStyle(el.sideControlsToggle);
  const width = Number.parseFloat(style.width);
  return Number.isFinite(width) ? width / 2 : 0;
}

function updateRangeSliderVisual(slider) {
  if (!slider || slider.type !== "range" || slider.classList.contains("rf-overlay-sql-slider")) return;
  const min = Number.parseFloat(slider.min);
  const max = Number.parseFloat(slider.max);
  const value = Number.parseFloat(slider.value);
  if (!Number.isFinite(min) || !Number.isFinite(max) || !Number.isFinite(value) || Math.abs(max - min) < 0.000001) {
    slider.style.setProperty("--slider-fill-pct", "50%");
    return;
  }
  const percent = clamp(((value - min) / (max - min)) * 100, 0, 100);
  slider.style.setProperty("--slider-fill-pct", `${percent.toFixed(3)}%`);
}

function bindRangeSliderVisual(slider) {
  if (!slider || slider.type !== "range" || slider.classList.contains("rf-overlay-sql-slider")) return;
  updateRangeSliderVisual(slider);
  if (slider.dataset.rangeVisualBound === "1") return;
  slider.dataset.rangeVisualBound = "1";
  slider.addEventListener("input", () => updateRangeSliderVisual(slider));
  slider.addEventListener("change", () => updateRangeSliderVisual(slider));
}
function isCwModulationMode(mode) {
  const normalized = String(mode || "").trim().toUpperCase();
  return normalized === "CWL" || normalized === "CWU";
}

function getCurrentCwPitchHz() {
  const pitch = Number(state.cwPitchHz);
  return Number.isFinite(pitch) && pitch > 0 ? Math.round(pitch) : RF_CW_VISUAL_SHIFT_HZ;
}

function getCwVisualShiftHzForMode(mode) {
  const normalized = String(mode || "").trim().toUpperCase();
  const pitch = getCurrentCwPitchHz();
  if (normalized === "CWL") return pitch;
  if (normalized === "CWU") return -pitch;
  return 0;
}

function shouldUseSplitVfoBCwVisualShift(channelIndex = channel()) {
  const targetChannel = Number.isFinite(channelIndex) ? channelIndex : channel();
  return receiver() === 0 && targetChannel === 1 && state.splitEnabled && !state.rx2Enabled;
}

function getCtunCwVisualShiftHz(channelIndex = channel()) {
  if (!(state.hasCtunState && state.isCtunEnabled) && !shouldUseSplitVfoBCwVisualShift(channelIndex)) return 0;
  const modulation = getReceiverChannelStateValue(channelIndex, "currentModulation", state.currentModulation || "");
  return getCwVisualShiftHzForMode(modulation);
}

function applyCtunCwVisualShift(frequencyHz, channelIndex = channel()) {
  const frequency = Number(frequencyHz);
  if (!Number.isFinite(frequency) || frequency <= 0) return 0;
  const shift = getCtunCwVisualShiftHz(channelIndex);
  if (!shift) return Math.max(0, Math.round(frequency));
  return Math.max(0, Math.round(frequency + shift));
}

function removeCtunCwVisualShift(frequencyHz, channelIndex = channel()) {
  const frequency = Number(frequencyHz);
  if (!Number.isFinite(frequency) || frequency <= 0) return 0;
  const shift = getCtunCwVisualShiftHz(channelIndex);
  if (!shift) return Math.max(0, Math.round(frequency));
  return Math.max(0, Math.round(frequency - shift));
}

