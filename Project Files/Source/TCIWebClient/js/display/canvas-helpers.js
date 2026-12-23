/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

"use strict";

function getCanvasContext(canvas, options) {
  if (!canvas) return null;
  const key = options && options.willReadFrequently ? "2d-read" : "2d";
  let cached = state.canvasContexts.get(canvas);
  if (!cached) {
    cached = {};
    state.canvasContexts.set(canvas, cached);
  }
  if (!cached[key]) cached[key] = canvas.getContext("2d", options);
  return cached[key];
}

function getCachedImageRow(canvas, width) {
  let cached = state.imageRowCache.get(canvas);
  if (!cached || cached.width !== width) {
    const ctx = getCanvasContext(canvas, { willReadFrequently: true });
    cached = { width, image: ctx.createImageData(width, 1) };
    state.imageRowCache.set(canvas, cached);
  }
  return cached.image;
}

function getCanvasDpr() {
  return Math.max(1, Math.min(2, window.devicePixelRatio || 1));
}

function getCanvasScaledPx(value) {
  return Math.max(1, Math.round(value * getCanvasDpr()));
}

function resizeCanvas(canvas) {
  const rect = canvas.getBoundingClientRect();
  const dpr = getCanvasDpr();
  const width = Math.max(1, Math.ceil(rect.width * dpr));
  const height = Math.max(1, Math.ceil(rect.height * dpr));
  if (canvas.width !== width || canvas.height !== height) {
    canvas.width = width;
    canvas.height = height;
    canvas._waterfallInitialized = false;
    state.imageRowCache.delete(canvas);
    state.spectrumBackgroundCache.delete(canvas);
  }
  return { width, height };
}

function getPlotBounds(width, height, compact = false) {
  const left = compact ? 0 : getCanvasScaledPx(RF_SCALE_LEFT_PX);
  const right = compact ? 0 : getCanvasScaledPx(RF_SCALE_RIGHT_PX);
  const top = compact ? 0 : getCanvasScaledPx(18);
  const bottom = compact ? 0 : getCanvasScaledPx(28);
  return {
    left,
    top,
    right: Math.max(left + 1, width - right),
    bottom: Math.max(top + 1, height - bottom),
    width: Math.max(1, width - left - right),
    height: Math.max(1, height - top - bottom)
  };
}

function getWaterfallPlotBounds(width, height, labelMode) {
  if (labelMode === "audio") {
    const left = getCanvasScaledPx(RF_SCALE_LEFT_PX);
    const right = getCanvasScaledPx(RF_SCALE_RIGHT_PX);
    const top = 0;
    const bottom = height;
    return {
      left,
      top,
      right: Math.max(left + 1, width - right),
      bottom: Math.max(top + 1, bottom),
      width: Math.max(1, width - left - right),
      height: Math.max(1, bottom - top)
    };
  }
  return getPlotBounds(width, height, true);
}

function getRfScaleLeftCssWidth() {
  return RF_SCALE_LEFT_PX;
}

function getRfScaleLeftCanvasWidth(plot) {
  const scaleWidth = getCanvasScaledPx(RF_SCALE_LEFT_PX);
  return Math.max(getCanvasScaledPx(12), plot.left > 0 ? plot.left : Math.min(plot.right, scaleWidth));
}

function getCssPlotBounds(canvas, compact = false) {
  const rect = canvas.getBoundingClientRect();
  const dpr = getCanvasDpr();
  const plot = !compact && canvas === el.rfCanvas ? getRfSpectrumOnlyPlotBounds(rect.width * dpr, rect.height * dpr) : getPlotBounds(rect.width * dpr, rect.height * dpr, compact);
  if (!compact && canvas === el.rfCanvas && isRfSpectrumPlotHidden()) {
    plot.top = 0;
    plot.bottom = 0;
    plot.height = 0;
  }
  return {
    left: plot.left / dpr,
    top: plot.top / dpr,
    right: plot.right / dpr,
    bottom: plot.bottom / dpr,
    width: plot.width / dpr,
    height: plot.height / dpr
  };
}

function getRfSpectrumOnlyPlotBounds(width, height) {
  const left = 0;
  const right = 0;
  const top = 0;
  const bottom = 0;
  return {
    left,
    top,
    right: Math.max(left + 1, width - right),
    bottom: Math.max(top + 1, height - bottom),
    width: Math.max(1, width - left - right),
    height: Math.max(1, height - top - bottom)
  };
}

function getRfFrequencyBarPlotBounds(width, height) {
  const left = 0;
  const right = 0;
  return {
    left,
    top: 0,
    right: Math.max(left + 1, width - right),
    bottom: 0,
    width: Math.max(1, width - left - right),
    height: 0
  };
}

function getCssFrequencyBarPlotBounds() {
  const rect = el.rfFrequencyCanvas.getBoundingClientRect();
  const dpr = getCanvasDpr();
  const plot = getRfFrequencyBarPlotBounds(rect.width * dpr, rect.height * dpr);
  return {
    left: plot.left / dpr,
    top: 0,
    right: plot.right / dpr,
    bottom: 0,
    width: plot.width / dpr,
    height: 0
  };
}

function getCssWaterfallOverlayPlotBounds() {
  const bodyRect = (el.rfBody || el.rfSlot).getBoundingClientRect();
  const waterfallRect = el.rfWaterfall.getBoundingClientRect();
  const dpr = getCanvasDpr();
  const plot = getPlotBounds(waterfallRect.width * dpr, waterfallRect.height * dpr, true);
  const leftOffset = waterfallRect.left - bodyRect.left;
  const topOffset = waterfallRect.top - bodyRect.top;
  return {
    left: leftOffset + plot.left / dpr,
    top: topOffset + plot.top / dpr,
    right: leftOffset + plot.right / dpr,
    bottom: topOffset + plot.bottom / dpr,
    width: plot.width / dpr,
    height: plot.height / dpr
  };
}

function getCssRfSpectrumPlotBoundsInBody() {
  const bodyRect = (el.rfBody || el.rfSlot).getBoundingClientRect();
  const canvasRect = el.rfCanvas.getBoundingClientRect();
  const plot = getCssPlotBounds(el.rfCanvas, false);
  const leftOffset = canvasRect.left - bodyRect.left;
  const topOffset = canvasRect.top - bodyRect.top;
  return {
    left: leftOffset + plot.left,
    top: topOffset + plot.top,
    right: leftOffset + plot.right,
    bottom: topOffset + plot.bottom,
    width: plot.width,
    height: plot.height
  };
}

function csharpAlpha(value) {
  return clamp(value, 0, 255) / 255;
}

function getSpectrumBackground(canvas, width, height, plot, minDb, maxDb, options) {
  const key = `${width}:${height}:${plot.left}:${plot.top}:${plot.right}:${plot.bottom}:${minDb}:${maxDb}:${options.labelMode || ""}:${options.startHz || 0}:${options.spanHz || 0}:${options.centerFrequencyHz || 0}:${options.separateFrequencyBar ? 1 : 0}:${options.rfDbmHoverMode || ""}`;
  let cached = state.spectrumBackgroundCache.get(canvas);
  if (!cached || cached.key !== key) {
    const background = document.createElement("canvas");
    background.width = width;
    background.height = height;
    const backgroundCtx = background.getContext("2d");
    drawGrid(backgroundCtx, width, height, plot, minDb, maxDb, options);
    cached = { key, canvas: background };
    state.spectrumBackgroundCache.set(canvas, cached);
  }
  return cached.canvas;
}
