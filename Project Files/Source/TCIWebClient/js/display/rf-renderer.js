/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

"use strict";

function drawBandPlanOverlay(ctx, plot, plotStartHz, span, options = {}) {
  const plotEndHz = plotStartHz + span;
  const activeBand = getBandForFrequency(getRfCenterFrequencyHz());
  const dpr = Math.max(1, Math.min(2, window.devicePixelRatio || 1));
  const topOffset = Math.max(0, Number(options.topOffsetPx) || 0) * dpr;
  const showLabels = !!options.showLabels;
  ctx.save();
  ctx.beginPath();
  ctx.rect(plot.left, plot.top, plot.width, plot.height);
  ctx.clip();
  for (const band of getConfiguredBands()) {
    if (isCatchAllBand(band)) continue;
    if (band.highHz < plotStartHz || band.lowHz > plotEndHz) continue;
    const active = !!activeBand && activeBand.key === band.key;
    drawBandPlanEdgeLine(ctx, plot, plotStartHz, span, band.lowHz, active, topOffset);
    drawBandPlanEdgeLine(ctx, plot, plotStartHz, span, band.highHz, active, topOffset);
    drawBandPlanTopLine(ctx, plot, plotStartHz, span, band, active, topOffset, showLabels, dpr);
  }
  ctx.restore();
}

function drawBandPlanEdgeLine(ctx, plot, plotStartHz, span, frequencyHz, active, topOffset = 0) {
  if (frequencyHz < plotStartHz || frequencyHz > plotStartHz + span) return;
  const x = plot.left + ((frequencyHz - plotStartHz) / span) * plot.width;
  const y1 = Math.round(clamp(plot.top + topOffset, plot.top, plot.bottom - 1)) + 0.5;
  ctx.strokeStyle = active ? "rgba(255, 238, 134, 0.84)" : "rgba(225, 232, 238, 0.34)";
  ctx.lineWidth = active ? 1.5 : 1;
  ctx.setLineDash([2, 3]);
  ctx.beginPath();
  ctx.moveTo(x + 0.5, y1);
  ctx.lineTo(x + 0.5, plot.bottom);
  ctx.stroke();
  ctx.setLineDash([]);
}

function drawBandPlanTopLine(ctx, plot, plotStartHz, span, band, active, topOffset = 0, showLabel = false, dpr = 1) {
  const left = plot.left + ((band.lowHz - plotStartHz) / span) * plot.width;
  const right = plot.left + ((band.highHz - plotStartHz) / span) * plot.width;
  const x1 = clamp(Math.min(left, right), plot.left, plot.right);
  const x2 = clamp(Math.max(left, right), plot.left, plot.right);
  if (x2 <= x1) return;
  const y = Math.round(clamp(plot.top + topOffset, plot.top, plot.bottom - 1)) + 0.5;
  ctx.strokeStyle = active ? "rgba(255, 238, 134, 0.84)" : "rgba(225, 232, 238, 0.34)";
  ctx.lineWidth = active ? 1.5 : 1;
  ctx.setLineDash([2, 3]);
  ctx.beginPath();
  ctx.moveTo(x1 + 0.5, y);
  ctx.lineTo(x2 + 0.5, y);
  ctx.stroke();
  ctx.setLineDash([]);
  if (!showLabel) return;
  const label = band.displayLabel || band.buttonLabel || band.key;
  if (!label) return;
  const paddingX = Math.max(3, Math.round(3 * dpr));
  const fontSize = Math.max(9, Math.round(9 * dpr));
  const textHeight = Math.max(10, Math.round(11 * dpr));
  ctx.font = `${fontSize}px Segoe UI, sans-serif`;
  ctx.textBaseline = "top";
  ctx.textAlign = "left";
  const textWidth = ctx.measureText(label).width;
  const textX = clamp(x1 + paddingX, plot.left + paddingX, Math.max(plot.left + paddingX, plot.right - textWidth - paddingX));
  const textY = clamp(y + Math.max(2, Math.round(2 * dpr)), plot.top, Math.max(plot.top, plot.bottom - textHeight));
  ctx.fillStyle = active ? "rgba(255, 246, 196, 0.92)" : "rgba(225, 232, 238, 0.72)";
  ctx.fillText(label, textX, textY);
}

function drawRfFrequencyBarOnly(ctx, width, height, plot, options = {}) {
  const background = ctx.createLinearGradient(0, 0, 0, height);
  background.addColorStop(0, "rgb(7, 14, 24)");
  background.addColorStop(1, "rgb(16, 30, 42)");
  ctx.fillStyle = background;
  ctx.fillRect(0, 0, width, height);
  ctx.strokeStyle = `rgba(116, 154, 180, ${csharpAlpha(70)})`;
  ctx.lineWidth = 1;
  ctx.beginPath();
  ctx.moveTo(plot.left, 0.5);
  ctx.lineTo(plot.right, 0.5);
  ctx.stroke();
  if (options.placeholder) {
    const dpr = window.devicePixelRatio || 1;
    ctx.fillStyle = `rgba(232, 239, 244, ${csharpAlpha(210)})`;
    ctx.font = `${Math.max(12, Math.round(10 * dpr))}px Segoe UI, sans-serif`;
    ctx.textBaseline = "middle";
    ctx.textAlign = "center";
    ctx.fillText("- MHz", plot.left + plot.width / 2, Math.max(13, Math.min(height - 9, height / 2 + 5)));
    ctx.textAlign = "left";
    return;
  }
  if (options.spanHz > 0) {
    const dpr = window.devicePixelRatio || 1;
    const plotStartHz = (options.centerFrequencyHz || 0) + (options.startHz || 0);
    const plotEndHz = plotStartHz + options.spanHz;
    const tickInfo = getRfFrequencyTickInfo(plotStartHz, options.spanHz, plot.width, dpr);
    const stepHz = tickInfo.stepHz;
    const firstTickHz = tickInfo.firstTickHz;
    const labelY = Math.max(13, Math.min(height - 9, height / 2 + 5));
    const dotY = Math.max(4, Math.min(labelY - Math.max(8, Math.round(7 * dpr)), height * 0.24));
    const dotRadius = Math.max(1.5, Math.round(1.6 * dpr) / 1.5);
    ctx.fillStyle = `rgba(232, 239, 244, ${csharpAlpha(220)})`;
    const dotColor = `rgba(170, 198, 222, ${csharpAlpha(170)})`;
    ctx.font = `${Math.max(12, Math.round(10 * dpr))}px Segoe UI, sans-serif`;
    ctx.textBaseline = "middle";
    ctx.textAlign = "left";
    const unitLabel = "MHz";
    const unitPadding = Math.max(8, Math.round(8 * dpr));
    const unitOffset = getSideControlsToggleLabelOffsetPx();
    const unitWidth = ctx.measureText(unitLabel).width;
    const unitX = Math.max(plot.left, plot.right - unitWidth - unitOffset);
    const reservedRight = Math.max(0, plot.right - unitX) + unitPadding;
    for (let tickHz = firstTickHz; tickHz <= plotEndHz + (stepHz * 0.25); tickHz += stepHz) {
      const ratio = (tickHz - plotStartHz) / options.spanHz;
      if (ratio < -0.001 || ratio > 1.001) continue;
      const x = plot.left + (ratio * plot.width);
      ctx.save();
      ctx.fillStyle = dotColor;
      ctx.beginPath();
      ctx.arc(x, dotY, dotRadius, 0, Math.PI * 2);
      ctx.fill();
      ctx.restore();
      const label = formatRfFrequencyBarLabel(tickHz, stepHz);
      const textWidth = ctx.measureText(label).width;
      const maxTextRight = Math.max(plot.left, plot.right - reservedRight);
      const textX = x - (textWidth / 2);
      if (textX >= plot.left && textX + textWidth <= maxTextRight) ctx.fillText(label, textX, labelY);
    }
    ctx.fillText(unitLabel, unitX, labelY);
  }
}

function drawRfFrequencyCanvas(overlay) {
  if (!el.rfFrequencyCanvas) return;
  const { width, height } = resizeCanvas(el.rfFrequencyCanvas);
  const ctx = getCanvasContext(el.rfFrequencyCanvas);
  const plot = getRfFrequencyBarPlotBounds(width, height);
  const options = {
    startHz: overlay ? getRfFrequencyBarStartOffsetHz(overlay.span) : 0,
    spanHz: overlay ? overlay.span : state.lastIqRate,
    centerFrequencyHz: overlay ? overlay.centerFrequencyHz : getRfCenterFrequencyHz(),
    placeholder: overlay ? !!overlay.placeholder : false
  };
  drawRfFrequencyBarOnly(ctx, width, height, plot, options);
  drawZoomCentreMarker(ctx, plot);
  drawRfSplitResizeHandle(ctx, width, height, plot, state.rfSplitResizeHover || state.rfDragMode === "split-resize");
}

function drawRfSplitResizeHandle(ctx, width, height, plot, active) {
  const barTop = plot.bottom;
  const barBottom = height;
  if (barBottom <= barTop + 1) return;
  const handleWidth = getRfSplitHandleWidth(plot, false);
  const left = 0;
  const widthPx = Math.min(width, handleWidth);
  ctx.save();
  ctx.fillStyle = active ? "rgba(110, 205, 255, 0.24)" : "rgba(110, 205, 255, 0.075)";
  ctx.fillRect(left, barTop, widthPx, barBottom - barTop);
  const centreX = Math.max(8, Math.min(widthPx - 8, Math.round(widthPx / 2)));
  const centreY = Math.round(barTop + (barBottom - barTop) / 2);
  ctx.strokeStyle = active ? "rgba(220, 245, 255, 0.92)" : "rgba(159, 176, 184, 0.82)";
  ctx.lineWidth = 1.5;
  ctx.lineCap = "round";
  for (let index = -1; index <= 1; index++) {
    const y = centreY + index * 5 + 0.5;
    ctx.beginPath();
    ctx.moveTo(centreX - 7, y);
    ctx.lineTo(centreX + 7, y);
    ctx.stroke();
  }
  ctx.restore();
}

function getRfWaterfallBufferTargetSize() {
  const source = el.rfBody || el.rfWaterfallSlot || el.rfWaterfall;
  const rect = source.getBoundingClientRect();
  const dpr = getCanvasDpr();
  const fullHeight = Math.max(1, rect.height - RF_FREQUENCY_BAR_MIN_HEIGHT);
  return {
    width: Math.max(1, Math.ceil(rect.width * dpr)),
    height: Math.max(1, Math.ceil(fullHeight * dpr)),
    dpr
  };
}

function waterfallBackground(labelMode) {
  return labelMode === "audio" ? "rgb(6, 12, 22)" : "rgb(5, 10, 18)";
}

function fillWaterfallBackground(ctx, width, height, labelMode) {
  if (labelMode === "audio") {
    const plot = getWaterfallPlotBounds(width, height, labelMode);
    const background = ctx.createLinearGradient(0, 0, 0, height);
    background.addColorStop(0, "rgb(20, 42, 58)");
    background.addColorStop(1, "rgb(9, 18, 34)");
    ctx.fillStyle = background;
    ctx.fillRect(0, 0, width, height);
    if (plot.left > 0) {
      const leftGradient = ctx.createLinearGradient(0, 0, plot.left, 0);
      leftGradient.addColorStop(0, "rgba(24, 36, 48, 0.78)");
      leftGradient.addColorStop(1, "rgba(24, 36, 48, 0)");
      ctx.fillStyle = leftGradient;
      ctx.fillRect(0, 0, plot.left, height);
    }
    if (plot.right < width) {
      const rightGradient = ctx.createLinearGradient(plot.right, 0, width, 0);
      rightGradient.addColorStop(0, "rgba(24, 36, 48, 0)");
      rightGradient.addColorStop(1, "rgba(24, 36, 48, 0.78)");
      ctx.fillStyle = rightGradient;
      ctx.fillRect(plot.right, 0, width - plot.right, height);
    }
    ctx.strokeStyle = `rgba(120, 150, 170, ${csharpAlpha(20)})`;
    ctx.lineWidth = 1;
    ctx.beginPath();
    ctx.moveTo(plot.left + 0.5, 0);
    ctx.lineTo(plot.left + 0.5, height);
    ctx.moveTo(plot.right + 0.5, 0);
    ctx.lineTo(plot.right + 0.5, height);
    ctx.stroke();
    return;
  }
  ctx.fillStyle = waterfallBackground(labelMode);
  ctx.fillRect(0, 0, width, height);
}

function copyCircularWaterfallHistory(source, target, topRow, lineCount, labelMode) {
  const sourcePlot = getWaterfallPlotBounds(source.width, source.height, labelMode);
  const targetPlot = getWaterfallPlotBounds(target.width, target.height, labelMode);
  const rows = Math.min(lineCount || 0, sourcePlot.height, targetPlot.height);
  const ctx = getCanvasContext(target, { willReadFrequently: true });
  fillWaterfallBackground(ctx, target.width, target.height, labelMode);
  for (let row = 0; row < rows; row++) {
    const sourceRow = (topRow + row) % sourcePlot.height;
    ctx.drawImage(source, sourcePlot.left, sourcePlot.top + sourceRow, sourcePlot.width, 1, targetPlot.left, targetPlot.top + row, targetPlot.width, 1);
  }
  return rows;
}

function drawCircularWaterfallToCanvas(target, source, topRow, lineCount, labelMode) {
  const ctx = getCanvasContext(target);
  const sourcePlot = getWaterfallPlotBounds(source.width, source.height, labelMode);
  const targetPlot = getWaterfallPlotBounds(target.width, target.height, labelMode);
  fillWaterfallBackground(ctx, target.width, target.height, labelMode);
  const rows = Math.min(lineCount || 0, sourcePlot.height, targetPlot.height);
  if (rows <= 0 || targetPlot.height <= 0) return;
  const firstRows = Math.min(rows, sourcePlot.height - topRow);
  ctx.drawImage(source, sourcePlot.left, sourcePlot.top + topRow, sourcePlot.width, firstRows, targetPlot.left, targetPlot.top, targetPlot.width, firstRows);
  const secondRows = rows - firstRows;
  if (secondRows > 0) {
    ctx.drawImage(source, sourcePlot.left, sourcePlot.top, sourcePlot.width, secondRows, targetPlot.left, targetPlot.top + firstRows, targetPlot.width, secondRows);
  }
}

function ensureRfWaterfallBuffer() {
  const size = getRfWaterfallBufferTargetSize();
  let buffer = state.rfWaterfallBuffer;
  if (!buffer) {
    buffer = document.createElement("canvas");
    buffer.width = size.width;
    buffer.height = size.height;
    const ctx = getCanvasContext(buffer, { willReadFrequently: true });
    fillWaterfallBackground(ctx, buffer.width, buffer.height, "rf");
    state.rfWaterfallBuffer = buffer;
    state.rfWaterfallBufferInitialized = true;
    state.rfWaterfallTopRow = 0;
    state.rfWaterfallLineCount = 0;
    return buffer;
  }
  if (buffer.width !== size.width || buffer.height !== size.height) {
    const replacement = document.createElement("canvas");
    replacement.width = size.width;
    replacement.height = size.height;
    const copiedRows = copyCircularWaterfallHistory(buffer, replacement, state.rfWaterfallTopRow || 0, state.rfWaterfallLineCount || 0, "rf");
    state.rfWaterfallBuffer = replacement;
    state.rfWaterfallBufferInitialized = true;
    state.rfWaterfallTopRow = 0;
    state.rfWaterfallLineCount = copiedRows;
    buffer = replacement;
  }
  return buffer;
}

function drawRfWaterfallLine(spectrum, minDb, maxDb) {
  if (!spectrum || spectrum.length < 2) return;
  const canvas = ensureRfWaterfallBuffer();
  const plot = getPlotBounds(canvas.width, canvas.height, true);
  if (plot.height <= 0) return;
  const ctx = getCanvasContext(canvas, { willReadFrequently: true });
  state.rfWaterfallTopRow = (state.rfWaterfallTopRow - 1 + plot.height) % plot.height;
  state.rfWaterfallLineCount = Math.min(plot.height, state.rfWaterfallLineCount + 1);
  const image = getCachedImageRow(canvas, plot.width);
  const waterfallOffsets = typeof getActiveWaterfallOffsets === "function" ? getActiveWaterfallOffsets() : { lowOffset: 0, highOffset: 0 };
  for (let x = 0; x < plot.width; x++) {
    const value = getWaterfallPixelValue(spectrum, x, plot.width);
    const color = waterfallColor(value, minDb, maxDb, waterfallOffsets.lowOffset, waterfallOffsets.highOffset);
    const off = x * 4;
    image.data[off] = color[0];
    image.data[off + 1] = color[1];
    image.data[off + 2] = color[2];
    image.data[off + 3] = 255;
  }
  ctx.putImageData(image, plot.left, plot.top + state.rfWaterfallTopRow);
}

function presentRfWaterfallBuffer() {
  if (!el.rfWaterfall || !state.rfWaterfallBuffer) return;
  const rect = el.rfWaterfall.getBoundingClientRect();
  if (rect.width <= 0 || rect.height <= 0 || isRfWaterfallHidden()) return;
  resizeCanvas(el.rfWaterfall);
  const buffer = ensureRfWaterfallBuffer();
  if (!buffer || buffer.width <= 0 || buffer.height <= 0) return;
  drawCircularWaterfallToCanvas(el.rfWaterfall, buffer, state.rfWaterfallTopRow || 0, state.rfWaterfallLineCount || 0, "rf");
  el.rfWaterfall._waterfallInitialized = true;
}

function drawRfWaterfallOverlayCanvas(overlay) {
  if (!el.rfWaterfallOverlay) return;
  const size = resizeCanvas(el.rfWaterfallOverlay);
  const ctx = getCanvasContext(el.rfWaterfallOverlay);
  ctx.clearRect(0, 0, size.width, size.height);
  if (isRfWaterfallHidden()) return;
  const plot = getPlotBounds(size.width, size.height, true);
  drawRfWaterfallTimeScale(ctx, plot);
  if (isRfSpectrumPlotHidden() && overlay) drawRfWaterfallOverlay(ctx, plot, overlay);
  drawZoomCentreWaterfallDragGuide(ctx, plot, overlay);
}

function getRfWaterfallLineRateHz() {
  let frameRate = state.rfWaterfallScaleFps > 0.1 ? state.rfWaterfallScaleFps : state.rfFps;
  if (!Number.isFinite(frameRate) || frameRate <= 0.1) frameRate = intValue(el.displayRate, 30);
  const framesPerLine = getSelectedRfWaterfallFramesPerLine();
  if (!Number.isFinite(frameRate) || frameRate <= 0 || !Number.isFinite(framesPerLine) || framesPerLine <= 0) return 0;
  return frameRate / framesPerLine;
}

function getNiceWaterfallTickSeconds(rawSeconds) {
  const values = [1, 2, 5, 10, 15, 20, 30, 60, 120, 300, 600, 900, 1200, 1800, 3600, 7200];
  for (const value of values) {
    if (value >= rawSeconds) return value;
  }
  return Math.ceil(rawSeconds / 3600) * 3600;
}

function formatWaterfallAge(seconds) {
  const value = Math.max(0, Math.round(seconds));
  if (value < 60) return `${value}s`;
  const minutes = Math.floor(value / 60);
  const remainingSeconds = value % 60;
  if (remainingSeconds === 0) return `${minutes}m`;
  if (minutes < 10) return `${minutes}m${String(remainingSeconds).padStart(2, "0")}`;
  return `${minutes}m`;
}

function drawRfWaterfallTimeScale(ctx, plot) {
  const lineRate = getRfWaterfallLineRateHz();
  if (lineRate <= 0 || plot.height <= 4) return;
  const secondsPerPixel = 1 / lineRate;
  const dpr = getCanvasDpr();
  const tickSeconds = getNiceWaterfallTickSeconds(secondsPerPixel * Math.max(34, Math.round(34 * dpr)));
  const maxSeconds = plot.height * secondsPerPixel;
  const scaleMetrics = getLeftScaleMetrics(plot, dpr);
  const scaleWidth = Math.min(ctx.canvas.width, Math.max(scaleMetrics.tickX2 + Math.max(1, Math.round(2 * dpr)), getCanvasScaledPx(RF_SCALE_LEFT_PX)));
  const labelMargin = Math.max(8, Math.round(8 * dpr));
  ctx.save();
  ctx.fillStyle = `rgba(222, 222, 222, ${csharpAlpha(30)})`;
  ctx.fillRect(0, plot.top, scaleWidth, plot.height);
  ctx.font = `${Math.max(9, Math.round(7 * dpr))}px Segoe UI, sans-serif`;
  ctx.textBaseline = "middle";
  ctx.textAlign = "right";
  ctx.fillStyle = "rgba(232, 239, 244, 0.82)";
  ctx.strokeStyle = "rgba(140, 170, 190, 0.52)";
  for (let seconds = 0; seconds <= maxSeconds + 0.0001; seconds += tickSeconds) {
    const y = plot.top + seconds / secondsPerPixel;
    if (y < plot.top - 1 || y > plot.bottom + 1) continue;
    const alignedY = Math.round(y) + 0.5;
    ctx.beginPath();
    ctx.moveTo(scaleMetrics.tickX1, alignedY);
    ctx.lineTo(scaleMetrics.tickX2, alignedY);
    ctx.stroke();
    ctx.fillText(formatWaterfallAge(seconds), scaleMetrics.labelX, clamp(y, plot.top + labelMargin, plot.bottom - labelMargin));
  }
  ctx.restore();
}

function drawRfWaterfallOverlay(ctx, plot, overlay) {
  if (overlay && overlay.placeholder) return;
  const span = Math.max(1, overlay.span);
  const centreHz = pickFrequencyValue(overlay.centerFrequencyHz, 0);
  const tunedHz = pickFrequencyValue(overlay.tunedFrequencyHz, centreHz);
  const markerCentreHz = pickFrequencyValue(overlay.markerCenterFrequencyHz, centreHz);
  const markerTunedHz = pickFrequencyValue(overlay.markerTunedFrequencyHz, markerCentreHz);
  const startHz = overlay.startOffsetHz ?? -span / 2;
  const filterRange = getDisplayFilterRange(pickFrequencyValue(overlay.anchorFrequencyHz, tunedHz), overlay.low, overlay.high, overlay.filterMode);
  const plotStartHz = centreHz + startHz;
  drawBandPlanOverlay(ctx, plot, plotStartHz, span);
  drawRfFilterBand(ctx, plot, plotStartHz, span, filterRange, "rgba(245, 205, 84, 0.150)", "rgba(245, 205, 84, 0.620)", getRfFilterEdgeHighlight(), overlay.filterMode);
  drawRfFilterSnapGuides(ctx, plot, plotStartHz, span, overlay, filterRange);
  if (shouldShowOverlayChannel(1)) {
    const filterBandB = getCurrentRfFilterBand(1);
    const filterModeB = getRfFilterDisplayMode(filterBandB.low, filterBandB.high, 1);
    const vfoBFrequencyHz = getOverlayChannelTunedFrequencyHz(1);
    const filterAnchorB = applyCtunCwVisualShift(vfoBFrequencyHz, 1);
    const filterRangeB = getDisplayFilterRange(filterAnchorB, filterBandB.low, filterBandB.high, filterModeB);
    drawRfFilterBand(ctx, plot, plotStartHz, span, filterRangeB, "rgba(245, 205, 84, 0.080)", "rgba(245, 205, 84, 0.320)", "", filterModeB);
  }
  const ddsX = plot.left + ((markerCentreHz - plotStartHz) / span) * plot.width;
  const vfoX = plot.left + ((markerTunedHz - plotStartHz) / span) * plot.width;
  drawVerticalMarker(ctx, plot, ddsX, "rgba(108, 226, 255, 0.78)", "DDS", plot.top + 5, 1, true);
  drawVerticalMarker(ctx, plot, vfoX, "rgba(255, 88, 88, 0.82)", "", plot.top + 5, 2, false);
  if (shouldShowOverlayChannel(1)) {
    const vfoBFrequencyHz = getOverlayChannelTunedFrequencyHz(1);
    const vfoBVisualFrequencyHz = applyCtunCwVisualShift(vfoBFrequencyHz, 1);
    const vfoBX = plot.left + ((vfoBVisualFrequencyHz - plotStartHz) / span) * plot.width;
    drawVerticalMarker(ctx, plot, vfoBX, "rgba(255, 204, 92, 0.86)", "", plot.top + 5, 2, false);
  }
}

function ensureWaterfallBufferForCanvas(canvas, width, height, labelMode) {
  let buffer = canvas._waterfallBuffer;
  if (!buffer) {
    buffer = document.createElement("canvas");
    buffer.width = width;
    buffer.height = height;
    const ctx = getCanvasContext(buffer, { willReadFrequently: true });
    fillWaterfallBackground(ctx, width, height, labelMode);
    canvas._waterfallBuffer = buffer;
    canvas._waterfallTopRow = 0;
    canvas._waterfallLineCount = 0;
    return buffer;
  }
  if (buffer.width !== width || buffer.height !== height) {
    const replacement = document.createElement("canvas");
    replacement.width = width;
    replacement.height = height;
    const copiedRows = copyCircularWaterfallHistory(buffer, replacement, canvas._waterfallTopRow || 0, canvas._waterfallLineCount || 0, labelMode);
    canvas._waterfallBuffer = replacement;
    canvas._waterfallTopRow = 0;
    canvas._waterfallLineCount = copiedRows;
    buffer = replacement;
  }
  return buffer;
}

function drawWaterfall(canvas, spectrum, minDb, maxDb, options = {}) {
  const { width, height } = resizeCanvas(canvas);
  const labelMode = options.labelMode === "audio" ? "audio" : "rf";
  const plot = getWaterfallPlotBounds(width, height, labelMode);
  if (!spectrum || spectrum.length < 2 || plot.height <= 0) return;
  const buffer = ensureWaterfallBufferForCanvas(canvas, width, height, labelMode);
  const bufferPlot = getWaterfallPlotBounds(buffer.width, buffer.height, labelMode);
  const ctx = getCanvasContext(buffer, { willReadFrequently: true });
  canvas._waterfallTopRow = ((canvas._waterfallTopRow || 0) - 1 + bufferPlot.height) % bufferPlot.height;
  canvas._waterfallLineCount = Math.min(bufferPlot.height, (canvas._waterfallLineCount || 0) + 1);
  const image = getCachedImageRow(buffer, bufferPlot.width);
  for (let x = 0; x < bufferPlot.width; x++) {
    const value = labelMode === "audio"
      ? getAudioWaterfallPixelValue(spectrum, x, bufferPlot.width)
      : getWaterfallPixelValue(spectrum, x, bufferPlot.width);
    const color = waterfallColor(value, minDb, maxDb);
    const off = x * 4;
    image.data[off] = color[0];
    image.data[off + 1] = color[1];
    image.data[off + 2] = color[2];
    image.data[off + 3] = 255;
  }
  ctx.putImageData(image, bufferPlot.left, bufferPlot.top + canvas._waterfallTopRow);
  drawCircularWaterfallToCanvas(canvas, buffer, canvas._waterfallTopRow || 0, canvas._waterfallLineCount || 0, labelMode);
  canvas._waterfallInitialized = true;
}

function getWaterfallPixelValue(spectrum, pixel, pixelCount) {
  if (!spectrum || spectrum.length === 0) return Number.NaN;
  if (spectrum.length === pixelCount) return spectrum[pixel];

  if (spectrum.length < pixelCount) {
    const sourcePosition = pixelCount <= 1 ? 0 : (pixel * (spectrum.length - 1)) / (pixelCount - 1);
    const leftIndex = Math.floor(sourcePosition);
    const rightIndex = leftIndex + 1;
    if (rightIndex >= spectrum.length) return spectrum[spectrum.length - 1];
    const leftSample = spectrum[leftIndex];
    const rightSample = spectrum[rightIndex];
    if (!Number.isFinite(leftSample)) return rightSample;
    if (!Number.isFinite(rightSample)) return leftSample;
    const fraction = sourcePosition - leftIndex;
    return leftSample + ((rightSample - leftSample) * fraction);
  }

  let startIndex = Math.floor((pixel * spectrum.length) / pixelCount);
  let endIndex = Math.floor(((pixel + 1) * spectrum.length) / pixelCount);
  if (endIndex <= startIndex) endIndex = startIndex + 1;
  if (endIndex > spectrum.length) endIndex = spectrum.length;

  let maximum = -Infinity;
  let hasValue = false;
  for (let index = startIndex; index < endIndex; index++) {
    const sample = spectrum[index];
    if (!Number.isFinite(sample)) continue;
    if (!hasValue || sample > maximum) {
      maximum = sample;
      hasValue = true;
    }
  }
  return hasValue ? maximum : Number.NEGATIVE_INFINITY;
}

function waterfallColor(value, minDb, maxDb, lowOffset = 0, highOffset = 0) {
  const safeMinDb = Number.isFinite(minDb) ? minDb : DEFAULT_DISPLAY_MIN_DBM;
  const safeMaxDb = Number.isFinite(maxDb) ? maxDb : DEFAULT_DISPLAY_MAX_DBM;
  const clippedLowOffset = clamp(Number.isFinite(lowOffset) ? lowOffset : 0, WATERFALL_OFFSET_MIN_DB, WATERFALL_OFFSET_MAX_DB);
  const clippedHighOffset = clamp(Number.isFinite(highOffset) ? highOffset : 0, WATERFALL_OFFSET_MIN_DB, WATERFALL_OFFSET_MAX_DB);
  let colorMinDb = safeMinDb - clippedLowOffset;
  let colorMaxDb = safeMaxDb - clippedHighOffset;
  if (colorMaxDb < colorMinDb + WATERFALL_MIN_COLOR_SPREAD_DB) colorMaxDb = colorMinDb + WATERFALL_MIN_COLOR_SPREAD_DB;
  const level = Number.isFinite(value) ? clamp((value - colorMinDb) / (colorMaxDb - colorMinDb), 0, 1) : 0;
  let red;
  let green;
  let blue;

  if (level < 0.25) {
    const scaled = level / 0.25;
    red = 0;
    green = 0;
    blue = 48 + Math.round(scaled * 160);
  } else if (level < 0.5) {
    const scaled = (level - 0.25) / 0.25;
    red = 0;
    green = Math.round(scaled * 220);
    blue = 208 - Math.round(scaled * 120);
  } else if (level < 0.75) {
    const scaled = (level - 0.5) / 0.25;
    red = Math.round(scaled * 255);
    green = 220;
    blue = 0;
  } else {
    const scaled = (level - 0.75) / 0.25;
    red = 255;
    green = 220 - Math.round(scaled * 80);
    blue = Math.round(scaled * 80);
  }

  return [clamp(red, 0, 255), clamp(green, 0, 255), clamp(blue, 0, 255)];
}

function drawZoomCentreMarker(ctx, plot) {
  if (!shouldShowZoomCentreMarker()) return;
  const span = getRfFrequencySpanHz();
  const centre = getRfCenterFrequencyHz();
  if (!span || !centre) return;
  const markerFrequencyHz = getEffectiveZoomCentreFrequencyHz();
  const x = frequencyToRfBarX(markerFrequencyHz, span, centre, plot);
  const frequencyBarBottom = ctx.canvas.height - 2;
  let markerTop = frequencyBarBottom - 18;
  if (markerTop < plot.bottom) markerTop = plot.bottom;
  let points;
  const zeroBeatActive = isZoomCentreZeroBeatActive();
  let fillStyle = zeroBeatActive ? "rgba(255, 225, 80, 0.922)" : "rgba(160, 255, 120, 0.922)";
  if (x < plot.left) {
    const markerX = plot.left + 2;
    fillStyle = zeroBeatActive ? "rgba(255, 225, 80, 0.753)" : "rgba(160, 255, 120, 0.753)";
    points = [[markerX, markerTop + (frequencyBarBottom - markerTop) / 2], [markerX + 20, markerTop], [markerX + 20, frequencyBarBottom]];
  } else if (x > plot.right) {
    const markerX = plot.right - 2;
    fillStyle = zeroBeatActive ? "rgba(255, 225, 80, 0.753)" : "rgba(160, 255, 120, 0.753)";
    points = [[markerX, markerTop + (frequencyBarBottom - markerTop) / 2], [markerX - 20, markerTop], [markerX - 20, frequencyBarBottom]];
  } else {
    points = [[x, markerTop], [x - 10, frequencyBarBottom], [x + 10, frequencyBarBottom]];
  }
  ctx.save();
  ctx.fillStyle = fillStyle;
  ctx.strokeStyle = "rgb(24, 30, 32)";
  ctx.lineWidth = 1;
  ctx.beginPath();
  ctx.moveTo(points[0][0], points[0][1]);
  ctx.lineTo(points[1][0], points[1][1]);
  ctx.lineTo(points[2][0], points[2][1]);
  ctx.closePath();
  ctx.fill();
  ctx.stroke();
  ctx.restore();
}

function drawZoomCentreDragGuide(ctx, plot) {
  if (!state.isDraggingZoomCentre) return;
  const span = getRfFrequencySpanHz();
  const centre = getRfCenterFrequencyHz();
  if (!span || !centre) return;
  const x = frequencyToRfBarX(getEffectiveZoomCentreFrequencyHz(), span, centre, plot);
  drawZoomCentreGuideLine(ctx, plot, x);
}

function drawZoomCentreWaterfallDragGuide(ctx, plot, overlay) {
  if (!state.isDraggingZoomCentre) return;
  const span = overlay && overlay.span > 0 ? overlay.span : getRfFrequencySpanHz();
  const centre = overlay && overlay.centerFrequencyHz > 0 ? overlay.centerFrequencyHz : getRfCenterFrequencyHz();
  if (!span || !centre) return;
  const startHz = centre + getRfFrequencyBarStartOffsetHz(span);
  const x = plot.left + ((getEffectiveZoomCentreFrequencyHz() - startHz) / Math.max(1, span)) * plot.width;
  drawZoomCentreGuideLine(ctx, plot, x);
}

function drawZoomCentreGuideLine(ctx, plot, x) {
  if (x < plot.left || x > plot.right) return;
  ctx.save();
  ctx.beginPath();
  ctx.rect(plot.left, plot.top, plot.width, plot.height);
  ctx.clip();
  ctx.strokeStyle = isZoomCentreZeroBeatActive() ? "rgba(255, 225, 80, 0.902)" : "rgba(120, 255, 120, 0.902)";
  ctx.lineWidth = 1.5;
  ctx.setLineDash([1, 4]);
  ctx.beginPath();
  ctx.moveTo(x + 0.5, plot.top);
  ctx.lineTo(x + 0.5, plot.bottom);
  ctx.stroke();
  ctx.restore();
}

function drawRfOverlay(ctx, plot, overlay) {
  if (overlay && overlay.placeholder) return;
  const span = Math.max(1, overlay.span);
  const centreHz = pickFrequencyValue(overlay.centerFrequencyHz, 0);
  const tunedHz = pickFrequencyValue(overlay.tunedFrequencyHz, centreHz);
  const markerCentreHz = pickFrequencyValue(overlay.markerCenterFrequencyHz, centreHz);
  const markerTunedHz = pickFrequencyValue(overlay.markerTunedFrequencyHz, markerCentreHz);
  const startHz = overlay.startOffsetHz ?? -span / 2;
  const filterRange = getDisplayFilterRange(pickFrequencyValue(overlay.anchorFrequencyHz, tunedHz), overlay.low, overlay.high, overlay.filterMode);
  const plotStartHz = centreHz + startHz;
  drawBandPlanOverlay(ctx, plot, plotStartHz, span, { topOffsetPx: 10, showLabels: true });
  drawRfFilterBand(ctx, plot, plotStartHz, span, filterRange, "rgba(245, 205, 84, 0.204)", "rgba(245, 205, 84, 0.706)", getRfFilterEdgeHighlight(), overlay.filterMode);
  drawRfFilterSnapGuides(ctx, plot, plotStartHz, span, overlay, filterRange);

  if (shouldShowOverlayChannel(1)) {
    const filterBandB = getCurrentRfFilterBand(1);
    const filterModeB = getRfFilterDisplayMode(filterBandB.low, filterBandB.high, 1);
    const vfoBFrequencyHz = getOverlayChannelTunedFrequencyHz(1);
    const filterAnchorB = applyCtunCwVisualShift(vfoBFrequencyHz, 1);
    const filterRangeB = getDisplayFilterRange(filterAnchorB, filterBandB.low, filterBandB.high, filterModeB);
    drawRfFilterBand(ctx, plot, plotStartHz, span, filterRangeB, "rgba(245, 205, 84, 0.100)", "rgba(245, 205, 84, 0.360)", "", filterModeB);
  }

  const ddsX = plot.left + ((markerCentreHz - plotStartHz) / span) * plot.width;
  const vfoX = plot.left + ((markerTunedHz - plotStartHz) / span) * plot.width;
  drawVerticalMarker(ctx, plot, ddsX, "rgba(108, 226, 255, 0.84)", "DDS", plot.top + 1, 1, true);
  drawVerticalMarker(ctx, plot, vfoX, "rgba(255, 88, 88, 0.88)", "", plot.top + 1, 2, false);
  if (shouldShowOverlayChannel(1)) {
    const vfoBFrequencyHz = getOverlayChannelTunedFrequencyHz(1);
    const vfoBVisualFrequencyHz = applyCtunCwVisualShift(vfoBFrequencyHz, 1);
    const vfoBX = plot.left + ((vfoBVisualFrequencyHz - plotStartHz) / span) * plot.width;
    drawVerticalMarker(ctx, plot, vfoBX, "rgba(255, 204, 92, 0.92)", "", plot.top + 1, 2, false);
  }
  drawZoomCentreDragGuide(ctx, plot);
}

function drawRfFilterBand(ctx, plot, plotStartHz, span, filterRange, fillStyle, strokeStyle, highlightEdge = "", filterMode = "") {
  const lowX = plot.left + ((filterRange.leftFrequencyHz - plotStartHz) / span) * plot.width;
  const highX = plot.left + ((filterRange.rightFrequencyHz - plotStartHz) / span) * plot.width;
  const filterLeft = Math.min(lowX, highX);
  const filterRight = Math.max(lowX, highX);
  if (filterRight <= plot.left || filterLeft >= plot.right) return;
  ctx.save();
  ctx.beginPath();
  ctx.rect(plot.left, plot.top, plot.width, plot.height);
  ctx.clip();
  ctx.fillStyle = fillStyle;
  ctx.fillRect(filterLeft, plot.top, filterRight - filterLeft, plot.height);
  ctx.strokeStyle = strokeStyle;
  ctx.lineWidth = 1.5;
  ctx.strokeRect(filterLeft, plot.top + 1, filterRight - filterLeft, Math.max(1, plot.height - 2));
  if (highlightEdge === "left" || highlightEdge === "right") {
    const dpr = window.devicePixelRatio || 1;
    const dotRadius = Math.max(5, Math.round(5 * dpr));
    const dotY = plot.top + plot.height / 2;
    const symmetric = filterMode === "symmetric";
    const color = symmetric ? getRfFilterEdgeColor("right") : getRfFilterEdgeColor(highlightEdge);
    const edges = symmetric ? [lowX, highX] : [highlightEdge === "left" ? lowX : highX];
    for (const edgeX of edges) {
      if (edgeX < plot.left || edgeX > plot.right) continue;
      ctx.strokeStyle = color;
      ctx.lineWidth = Math.max(2, Math.round(2 * dpr));
      ctx.beginPath();
      ctx.moveTo(edgeX + 0.5, plot.top);
      ctx.lineTo(edgeX + 0.5, plot.bottom);
      ctx.stroke();
      ctx.fillStyle = color;
      ctx.strokeStyle = "#12181e";
      ctx.lineWidth = Math.max(1, Math.round(dpr));
      ctx.beginPath();
      ctx.arc(edgeX, dotY, dotRadius, 0, Math.PI * 2);
      ctx.fill();
      ctx.stroke();
    }
  }
  ctx.restore();
}


function drawRfFilterSnapGuides(ctx, plot, plotStartHz, span, overlay, filterRange) {
  if (typeof isFilterSnapEnabled !== "function" || !isFilterSnapEnabled()) return;
  if (state.rfDragMode !== "filter-edge" || !state.rfFilterDragEdge) return;
  if (!overlay || !filterRange) return;
  const modulation = getReceiverChannelStateValue(channel(), "currentModulation", state.currentModulation || "");
  const widths = typeof getFilterSnapWidthsForMode === "function" ? getFilterSnapWidthsForMode(modulation) : [];
  if (!widths.length) return;
  const anchorFrequencyHz = overlay.anchorFrequencyHz || overlay.tunedFrequencyHz || overlay.centerFrequencyHz || 0;
  const guideFrequencies = [];
  if (overlay.filterMode === "symmetric") {
    for (const width of widths) {
      const lowFrequencyHz = anchorFrequencyHz - Math.floor(width / 2);
      const highFrequencyHz = anchorFrequencyHz + Math.ceil(width / 2);
      guideFrequencies.push(lowFrequencyHz, highFrequencyHz);
    }
  } else if (state.rfFilterDragEdge === "left") {
    const fixedFrequencyHz = filterRange.rightFrequencyHz;
    for (const width of widths) guideFrequencies.push(fixedFrequencyHz - width);
  } else if (state.rfFilterDragEdge === "right") {
    const fixedFrequencyHz = filterRange.leftFrequencyHz;
    for (const width of widths) guideFrequencies.push(fixedFrequencyHz + width);
  }
  drawRfFilterSnapGuideLines(ctx, plot, plotStartHz, span, guideFrequencies);
}

function drawRfFilterSnapGuideLines(ctx, plot, plotStartHz, span, guideFrequencies) {
  if (!guideFrequencies.length) return;
  const seen = new Set();
  ctx.save();
  ctx.beginPath();
  ctx.rect(plot.left, plot.top, plot.width, plot.height);
  ctx.clip();
  ctx.strokeStyle = "rgba(230, 238, 244, 0.58)";
  ctx.lineWidth = Math.max(1, window.devicePixelRatio || 1);
  ctx.setLineDash([1, 4]);
  ctx.lineCap = "round";
  for (const frequencyHz of guideFrequencies) {
    if (!Number.isFinite(frequencyHz)) continue;
    const x = plot.left + ((frequencyHz - plotStartHz) / span) * plot.width;
    if (x < plot.left || x > plot.right) continue;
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

function drawVerticalMarker(ctx, plot, x, color, label, y, lineWidth = 1.5, dashed = false) {
  if (x < plot.left || x > plot.right) return;
  ctx.save();
  ctx.beginPath();
  ctx.rect(plot.left, plot.top, plot.width, plot.height);
  ctx.clip();
  ctx.strokeStyle = color;
  ctx.lineWidth = lineWidth;
  if (dashed) ctx.setLineDash([5, 4]);
  ctx.beginPath();
  ctx.moveTo(x + 0.5, plot.top);
  ctx.lineTo(x + 0.5, plot.bottom);
  ctx.stroke();
  ctx.restore();

  if (!label) return;
  ctx.fillStyle = "rgba(8, 14, 20, 0.82)";
  ctx.strokeStyle = color;
  ctx.font = `${Math.max(10, Math.round(10 * (window.devicePixelRatio || 1)))}px Segoe UI, sans-serif`;
  const w = ctx.measureText(label).width + 9;
  const bx = clamp(x - w / 2, plot.left, plot.right - w);
  ctx.fillRect(bx, y, w, 16);
  ctx.strokeRect(bx, y, w, 16);
  ctx.fillStyle = "#eef4f6";
  ctx.fillText(label, bx + 4, y + 12);
}
