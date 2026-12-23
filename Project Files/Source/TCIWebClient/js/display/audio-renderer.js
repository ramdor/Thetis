/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

"use strict";

function audioOverlay() {
  if (!shouldShowAudioFilterOverlay()) return null;
  const sampleRate = state.lastAudioRate || intValue(el.audioRate, 48000);
  const maxHz = getAudioDisplayMaxHz(sampleRate);
  if (!maxHz) return null;
  const band = getCurrentAudioFilterBand();
  return {
    kind: "audio",
    maxHz,
    low: band.low,
    high: band.high,
    useSymmetricBand: useSymmetricAudioBand()
  };
}

function shouldShowAudioFilterOverlay() {
  return !state.txSourceRequested && !state.txActive;
}

function clearAudioFilterDragOverride() {
  if (state.audioFilterDragOverrideTimer) clearTimeout(state.audioFilterDragOverrideTimer);
  state.audioFilterDragOverrideTimer = 0;
  state.audioFilterDragOverrideActive = false;
  state.audioFilterDragOverrideLowHz = 0;
  state.audioFilterDragOverrideHighHz = 0;
  state.audioFilterDragOverrideUntilAt = 0;
}

function hasActiveAudioFilterDragOverride() {
  if (!state.audioFilterDragOverrideActive) return false;
  if (state.audioDragHandle) return true;
  if (performance.now() <= state.audioFilterDragOverrideUntilAt) return true;
  clearAudioFilterDragOverride();
  return false;
}

function setAudioFilterDragOverride(lowHz, highHz, holdMs = 0) {
  state.audioFilterDragOverrideActive = true;
  state.audioFilterDragOverrideLowHz = Math.round(Number(lowHz) || 0);
  state.audioFilterDragOverrideHighHz = Math.round(Number(highHz) || 0);
  state.audioFilterDragOverrideUntilAt = holdMs > 0 ? performance.now() + holdMs : 0;
  if (state.audioFilterDragOverrideTimer) clearTimeout(state.audioFilterDragOverrideTimer);
  state.audioFilterDragOverrideTimer = 0;
  if (holdMs > 0) {
    state.audioFilterDragOverrideTimer = setTimeout(() => {
      if (state.audioFilterDragOverrideActive && !state.audioDragHandle && performance.now() > state.audioFilterDragOverrideUntilAt) {
        clearAudioFilterDragOverride();
        scheduleRender();
      }
    }, holdMs + 40);
  }
}

function tryReleaseAudioFilterDragOverrideFromServer(lowHz, highHz) {
  if (!state.audioFilterDragOverrideActive || state.audioDragHandle) return;
  if (state.audioFilterDragOverrideLowHz !== lowHz || state.audioFilterDragOverrideHighHz !== highHz) return;
  clearAudioFilterDragOverride();
}

function getCurrentAudioFilterBand() {
  if (hasActiveAudioFilterDragOverride()) return { low: state.audioFilterDragOverrideLowHz, high: state.audioFilterDragOverrideHighHz };
  return { low: state.filterLow, high: state.filterHigh };
}

function useSymmetricAudioBand() {
  const modulation = state.currentModulation || "";
  if (modulation === "AM" || modulation === "DSB" || modulation.startsWith("SAM")) return true;
  const band = getCurrentAudioFilterBand();
  return band.low < 0 && band.high > 0 && Math.abs(band.low) === Math.abs(band.high);
}

function getAudioDisplayMaxHz(sampleRate) {
  return sampleRate > 0 ? Math.min(10000, sampleRate / 2) : 0;
}

function getVisibleAudioSpectrum(spectrum, sampleRate) {
  if (!spectrum || spectrum.length < 2 || sampleRate <= 0) return spectrum || new Float32Array(0);
  const nyquist = sampleRate / 2;
  const maxHz = getAudioDisplayMaxHz(sampleRate);
  if (maxHz >= nyquist) return spectrum;
  const ratio = maxHz / nyquist;
  const visibleLength = Math.max(2, Math.min(spectrum.length, 1 + Math.round((spectrum.length - 1) * ratio)));
  return spectrum.subarray(0, visibleLength);
}

function getAudioWaterfallPixelValue(spectrum, pixel, pixelCount) {
  const safeLength = Math.min(Math.max(spectrum.length, 1), spectrum.length);
  const denominator = Math.max(1, pixelCount - 1);
  const index = safeLength === 1 ? 0 : Math.round((pixel / denominator) * (safeLength - 1));
  return spectrum[Math.min(spectrum.length - 1, Math.max(0, index))];
}

function drawAudioOverlay(ctx, plot, overlay) {
  const maxHz = Math.max(1, overlay.maxHz);
  const handleY = plot.top + plot.height * 0.25;
  ctx.fillStyle = "rgba(255, 196, 74, 0.188)";
  ctx.strokeStyle = "rgba(255, 196, 74, 0.839)";
  ctx.lineWidth = 1.5;
  if (overlay.useSymmetricBand) {
    const highHz = Math.max(Math.abs(overlay.low || 0), Math.abs(overlay.high || 0));
    const highX = plot.left + clamp(highHz / maxHz, 0, 1) * plot.width;
    ctx.fillRect(plot.left, plot.top, Math.max(1, highX - plot.left), plot.height);
    ctx.beginPath();
    ctx.moveTo(highX + 0.5, plot.top);
    ctx.lineTo(highX + 0.5, plot.bottom);
    ctx.stroke();
    drawAudioFilterSnapGuides(ctx, plot, overlay);
    drawHandle(ctx, highX, handleY, "rgba(110, 224, 255, 1)");
    drawHandleLabel(ctx, highX, handleY, "High", -14);
    return;
  }

  const handles = getDisplayHandleFrequencies(overlay.low || 0, overlay.high || 0);
  const lowX = plot.left + clamp(handles.low / maxHz, 0, 1) * plot.width;
  const highX = plot.left + clamp(handles.high / maxHz, 0, 1) * plot.width;
  const leftX = Math.min(lowX, highX);
  const rightX = Math.max(lowX, highX);
  ctx.fillRect(leftX, plot.top, Math.max(1, rightX - leftX), plot.height);
  ctx.beginPath();
  ctx.moveTo(lowX + 0.5, plot.top);
  ctx.lineTo(lowX + 0.5, plot.bottom);
  ctx.moveTo(highX + 0.5, plot.top);
  ctx.lineTo(highX + 0.5, plot.bottom);
  ctx.stroke();
  drawAudioFilterSnapGuides(ctx, plot, overlay);
  drawHandle(ctx, lowX, handleY, "rgba(255, 214, 110, 1)");
  drawHandle(ctx, highX, handleY, "rgba(110, 224, 255, 1)");
  drawHandleLabel(ctx, lowX, handleY, "Low", -12);
  drawHandleLabel(ctx, highX, handleY, "High", -14);
}


function drawAudioFilterSnapGuides(ctx, plot, overlay) {
  if (typeof isFilterSnapEnabled !== "function" || !isFilterSnapEnabled()) return;
  if (!state.audioDragHandle) return;
  const widths = typeof getFilterSnapWidthsForMode === "function" ? getFilterSnapWidthsForMode(state.currentModulation || "") : [];
  if (!widths.length) return;
  const maxHz = Math.max(1, overlay.maxHz);
  const guideHz = [];
  if (overlay.useSymmetricBand) {
    for (const width of widths) guideHz.push(Math.ceil(width / 2));
  } else {
    const handles = getDisplayHandleFrequencies(overlay.low || 0, overlay.high || 0);
    if (state.audioDragHandle === "low") {
      for (const width of widths) guideHz.push(handles.high - width);
    } else if (state.audioDragHandle === "high") {
      for (const width of widths) guideHz.push(handles.low + width);
    }
  }
  drawAudioFilterSnapGuideLines(ctx, plot, maxHz, guideHz);
}

function drawAudioFilterSnapGuideLines(ctx, plot, maxHz, guideHz) {
  if (!guideHz.length) return;
  const seen = new Set();
  ctx.save();
  ctx.beginPath();
  ctx.rect(plot.left, plot.top, plot.width, plot.height);
  ctx.clip();
  ctx.strokeStyle = "rgba(230, 238, 244, 0.58)";
  ctx.lineWidth = Math.max(1, window.devicePixelRatio || 1);
  ctx.setLineDash([1, 4]);
  ctx.lineCap = "round";
  for (const hz of guideHz) {
    if (!Number.isFinite(hz) || hz < 0 || hz > maxHz) continue;
    const x = plot.left + clamp(hz / maxHz, 0, 1) * plot.width;
    const alignedX = Math.round(x) + 0.5;
    const key = Math.round(alignedX);
    if (seen.has(key)) continue;
    seen.add(key);
    ctx.beginPath();
    ctx.moveTo(alignedX, plot.top);
    ctx.lineTo(alignedX, plot.bottom);
    ctx.stroke();
  }
  ctx.restore();
}

function drawHandle(ctx, x, y, color) {
  ctx.fillStyle = color;
  ctx.strokeStyle = "#12181e";
  ctx.beginPath();
  ctx.arc(clamp(x, 6, ctx.canvas.width - 6), y, 6, 0, Math.PI * 2);
  ctx.fill();
  ctx.stroke();
}

function drawHandleLabel(ctx, x, y, label, offsetX) {
  ctx.fillStyle = "rgb(236, 244, 247)";
  ctx.font = `${Math.max(10, Math.round(7.5 * (window.devicePixelRatio || 1)))}px Segoe UI, sans-serif`;
  ctx.fillText(label, x + offsetX, y + 16);
}
