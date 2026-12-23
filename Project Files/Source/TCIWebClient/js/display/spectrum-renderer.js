/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

"use strict";

function getAudioSpectrumBitmap(canvas, width, height) {
  let bitmap = canvas._audioSpectrumBitmap;
  if (!bitmap || bitmap.width !== width || bitmap.height !== height) {
    const bitmapCanvas = document.createElement("canvas");
    bitmapCanvas.width = width;
    bitmapCanvas.height = height;
    const bitmapCtx = bitmapCanvas.getContext("2d");
    bitmap = {
      width,
      height,
      canvas: bitmapCanvas,
      ctx: bitmapCtx,
      image: bitmapCtx.createImageData(width, height),
      lineY: new Int16Array(width),
      fillAlpha: new Uint8Array(height)
    };
    for (let y = 0; y < height; y++) {
      const gradientPosition = height <= 1 ? 0 : y / (height - 1);
      bitmap.fillAlpha[y] = Math.round(100 + (8 - 100) * gradientPosition);
    }
    canvas._audioSpectrumBitmap = bitmap;
  }
  return bitmap;
}

function setAudioSpectrumPixel(data, width, height, x, y, red, green, blue, alpha) {
  if (x < 0 || y < 0 || x >= width || y >= height) return;
  const offset = (y * width + x) * 4;
  data[offset] = red;
  data[offset + 1] = green;
  data[offset + 2] = blue;
  data[offset + 3] = alpha;
}

function drawAudioSpectrumLine(data, width, height, x0, y0, x1, y1) {
  let dx = Math.abs(x1 - x0);
  let sx = x0 < x1 ? 1 : -1;
  let dy = -Math.abs(y1 - y0);
  let sy = y0 < y1 ? 1 : -1;
  let error = dx + dy;
  while (true) {
    setAudioSpectrumPixel(data, width, height, x0, y0, 92, 255, 214, 246);
    if (x0 === x1 && y0 === y1) break;
    const error2 = error * 2;
    if (error2 >= dy) {
      error += dy;
      x0 += sx;
    }
    if (error2 <= dx) {
      error += dx;
      y0 += sy;
    }
  }
}

function drawAudioSpectrumBitmap(ctx, canvas, plot, yValues, pixelCount) {
  const width = Math.max(1, Math.round(plot.width));
  const height = Math.max(1, Math.round(plot.height));
  const bitmap = getAudioSpectrumBitmap(canvas, width, height);
  const image = bitmap.image;
  const data = image.data;
  data.fill(0);
  for (let pixel = 0; pixel < pixelCount; pixel++) {
    const x = Math.min(width - 1, pixel);
    const yAbsolute = yValues[pixel];
    const lineY = clamp(Math.round(yAbsolute) - plot.top, 0, height - 1);
    const fillStart = clamp(Math.ceil(yAbsolute - plot.top), 0, height);
    bitmap.lineY[x] = lineY;
    for (let y = fillStart; y < height; y++) {
      const offset = (y * width + x) * 4;
      data[offset] = 36;
      data[offset + 1] = 214;
      data[offset + 2] = 178;
      data[offset + 3] = bitmap.fillAlpha[y];
    }
  }
  for (let pixel = 1; pixel < pixelCount; pixel++) {
    drawAudioSpectrumLine(data, width, height, pixel - 1, bitmap.lineY[pixel - 1], pixel, bitmap.lineY[pixel]);
  }
  if (pixelCount === 1) setAudioSpectrumPixel(data, width, height, 0, bitmap.lineY[0], 92, 255, 214, 246);
  bitmap.ctx.putImageData(image, 0, 0);
  ctx.drawImage(bitmap.canvas, plot.left, plot.top);
}

function getRfSpectrumBitmap(canvas, width, height) {
  let bitmap = canvas._rfSpectrumBitmap;
  if (!bitmap || bitmap.width !== width || bitmap.height !== height) {
    const bitmapCanvas = document.createElement("canvas");
    bitmapCanvas.width = width;
    bitmapCanvas.height = height;
    const bitmapCtx = bitmapCanvas.getContext("2d");
    bitmap = {
      width,
      height,
      canvas: bitmapCanvas,
      ctx: bitmapCtx
    };
    canvas._rfSpectrumBitmap = bitmap;
  }
  return bitmap;
}

function getRfSpectrumBitmapY(sample, minDb, maxDb, height) {
  if (!Number.isFinite(sample)) return height;
  if (sample < minDb) return height + 1;
  if (sample > maxDb) return -1;
  const normalized = (sample - minDb) / Math.max(1e-6, maxDb - minDb);
  return Math.round((height - 1) - (normalized * (height - 1)));
}

function drawRfSpectrumBitmap(ctx, canvas, plot, spectrum, minDb, maxDb, fill) {
  const plotWidth = Math.max(1, Math.round(plot.width));
  const sourceWidth = Math.max(2, plotWidth < spectrum.length ? plotWidth : spectrum.length);
  const sourceHeight = Math.max(1, Math.round(plot.height));
  const bitmap = getRfSpectrumBitmap(canvas, sourceWidth, sourceHeight);
  const bitmapCtx = bitmap.ctx;
  const bottom = sourceHeight - 1;
  bitmapCtx.clearRect(0, 0, sourceWidth, sourceHeight);
  bitmapCtx.save();
  bitmapCtx.imageSmoothingEnabled = false;
  bitmapCtx.strokeStyle = fill ? `rgba(42, 180, 255, ${csharpAlpha(90)})` : `rgba(42, 180, 255, ${csharpAlpha(38)})`;
  bitmapCtx.lineWidth = 1;
  bitmapCtx.beginPath();
  for (let index = 0; index < sourceWidth; index++) {
    const sample = sourceWidth === spectrum.length ? spectrum[index] : getSpectrumPixelValue(spectrum, index, sourceWidth, true);
    const y = getRfSpectrumBitmapY(sample, minDb, maxDb, sourceHeight);
    if (y < bottom) {
      bitmapCtx.moveTo(index + 0.5, y);
      bitmapCtx.lineTo(index + 0.5, bottom);
    }
  }
  bitmapCtx.stroke();
  bitmapCtx.beginPath();
  for (let index = 0; index < sourceWidth; index++) {
    const sample = sourceWidth === spectrum.length ? spectrum[index] : getSpectrumPixelValue(spectrum, index, sourceWidth, true);
    const y = getRfSpectrumBitmapY(sample, minDb, maxDb, sourceHeight);
    const x = index + 0.5;
    if (index === 0) bitmapCtx.moveTo(x, y);
    else bitmapCtx.lineTo(x, y);
  }
  bitmapCtx.lineWidth = 1;
  bitmapCtx.strokeStyle = `rgba(116, 233, 255, ${csharpAlpha(235)})`;
  bitmapCtx.stroke();
  bitmapCtx.restore();

  ctx.save();
  ctx.imageSmoothingEnabled = false;
  ctx.beginPath();
  ctx.rect(plot.left, plot.top, plot.width, plot.height);
  ctx.clip();
  ctx.drawImage(bitmap.canvas, 0, 0, sourceWidth, sourceHeight, plot.left, plot.top, plot.width, plot.height);
  ctx.restore();
}

function drawSpectrum(canvas, spectrum, minDb, maxDb, fill, overlay, options = {}) {
  const { width, height } = resizeCanvas(canvas);
  const ctx = getCanvasContext(canvas);
  const isAudio = options.labelMode === "audio";
  const plot = !isAudio && options.separateFrequencyBar ? getRfSpectrumOnlyPlotBounds(width, height) : getPlotBounds(width, height, false);
  if (!isAudio && options.spectrumHidden) {
    ctx.clearRect(0, 0, width, height);
    return;
  }
  const background = getSpectrumBackground(canvas, width, height, plot, minDb, maxDb, options);
  ctx.drawImage(background, 0, 0);
  if (!spectrum || spectrum.length < 2) {
    if (isAudio) drawCenteredMessage(ctx, plot, "Waiting for audio stream...");
    if (!isAudio && options.hasNoiseFloorDbm) drawNoiseFloorLine(ctx, plot, options.noiseFloorDbm, minDb, maxDb, options.noiseFloorInvalid);
    if (overlay && overlay.kind === "audio") drawAudioOverlay(ctx, plot, overlay);
    else if (overlay) drawRfOverlay(ctx, plot, overlay);
    if (!isAudio) drawSpectrumScaleOverlay(ctx, width, height, plot, minDb, maxDb, options);
    if (!isAudio) drawRfSplitResizeHandle(ctx, width, height, plot, !!options.rfSplitResizeHover);
    return;
  }

  if (isAudio) {
    const pixelCount = plot.width;
    if (!canvas._spectrumYBuffer || canvas._spectrumYBuffer.length !== pixelCount) {
      canvas._spectrumYBuffer = new Float32Array(pixelCount);
    }
    const yValues = canvas._spectrumYBuffer;
    for (let pixel = 0; pixel < pixelCount; pixel++) {
      const sample = getSpectrumPixelValue(spectrum, pixel, pixelCount, false);
      let y = plot.bottom;
      if (Number.isFinite(sample)) {
        const normalized = clamp((sample - minDb) / Math.max(1e-6, maxDb - minDb), 0, 1);
        y = plot.bottom - (normalized * plot.height);
      }
      yValues[pixel] = y;
    }
    ctx.save();
    ctx.imageSmoothingEnabled = false;
    ctx.beginPath();
    ctx.rect(plot.left, plot.top, plot.width, plot.height);
    ctx.clip();
    drawAudioSpectrumBitmap(ctx, canvas, plot, yValues, pixelCount);
    ctx.restore();
  } else {
    drawRfSpectrumBitmap(ctx, canvas, plot, spectrum, minDb, maxDb, fill);
  }

  if (!isAudio && options.hasNoiseFloorDbm) drawNoiseFloorLine(ctx, plot, options.noiseFloorDbm, minDb, maxDb, options.noiseFloorInvalid);

  if (overlay && overlay.kind === "audio") drawAudioOverlay(ctx, plot, overlay);
  else if (overlay) drawRfOverlay(ctx, plot, overlay);
  if (!isAudio) drawSpectrumScaleOverlay(ctx, width, height, plot, minDb, maxDb, options);
  if (!isAudio) drawRfSplitResizeHandle(ctx, width, height, plot, !!options.rfSplitResizeHover);
}

function drawCenteredMessage(ctx, plot, message) {
  ctx.save();
  ctx.fillStyle = "rgba(210, 220, 228, 0.92)";
  ctx.font = `${Math.max(12, Math.round(11 * (window.devicePixelRatio || 1)))}px Segoe UI, sans-serif`;
  ctx.textAlign = "center";
  ctx.textBaseline = "middle";
  ctx.fillText(message, plot.left + plot.width / 2, plot.top + plot.height / 2);
  ctx.restore();
}

function drawNoiseFloorLine(ctx, plot, noiseFloorDbm, minDb, maxDb, invalid) {
  if (maxDb <= minDb || !Number.isFinite(noiseFloorDbm)) return;
  const normalized = (noiseFloorDbm - minDb) / (maxDb - minDb);
  const y = plot.bottom - normalized * plot.height;
  if (y < plot.top || y > plot.bottom) return;
  ctx.save();
  ctx.beginPath();
  ctx.rect(plot.left, plot.top, plot.width, plot.height);
  ctx.clip();
  ctx.imageSmoothingEnabled = false;
  ctx.strokeStyle = invalid ? "rgba(150, 150, 150, 0.75)" : "rgba(245, 245, 245, 0.863)";
  ctx.lineWidth = 1;
  ctx.setLineDash([2, 3]);
  ctx.beginPath();
  ctx.moveTo(plot.left, Math.round(y) + 0.5);
  ctx.lineTo(plot.right, Math.round(y) + 0.5);
  ctx.stroke();
  ctx.setLineDash([]);
  const dpr = window.devicePixelRatio || 1;
  ctx.font = `${Math.max(10, Math.round(8 * dpr))}px Segoe UI, sans-serif`;
  const text = `NF ${noiseFloorDbm.toFixed(1)} dBm`;
  const textHeight = Math.max(10, Math.round(12 * dpr));
  const textX = getRfScaleLeftCanvasWidth(plot) + 6;
  const minimumTextY = plot.top + Math.max(20, Math.round(20 * dpr));
  let textY = y - textHeight - 3;
  if (textY < minimumTextY) textY = minimumTextY;
  if (textY + textHeight > plot.bottom - 2) textY = Math.max(plot.top + 2, plot.bottom - textHeight - 2);
  ctx.fillStyle = invalid ? "#999999" : "#ffffff";
  ctx.fillText(text, textX, textY + textHeight - 2);
  ctx.restore();
}

function drawSpectrumScaleOverlay(ctx, width, height, plot, minDb, maxDb, options = {}) {
  if (options.labelMode === "audio") return;
  const dpr = getCanvasDpr();
  const dbTickInfo = getDbGridTickInfo(minDb, maxDb, 6, plot.height, dpr);
  const dbSpan = Math.max(1, maxDb - minDb);
  const scaleMetrics = getLeftScaleMetrics(plot, dpr);
  const scaleWidth = Math.min(width, Math.max(scaleMetrics.tickX2 + Math.max(1, Math.round(2 * dpr)), getCanvasScaledPx(RF_SCALE_LEFT_PX)));
  const unitLabel = "dBm";
  const unitY = plot.bottom - Math.max(6, Math.round(6 * dpr));
  const fontSize = Math.max(10, Math.round(8 * dpr));
  const unitTop = unitY - fontSize;
  const labelMargin = Math.max(Math.ceil(fontSize / 2), Math.round(4 * dpr));
  ctx.save();
  ctx.fillStyle = `rgba(222, 222, 222, ${csharpAlpha(30)})`;
  ctx.fillRect(0, plot.top, scaleWidth, plot.height);
  if (options.rfDbmHoverMode) {
    const scaleTop = Math.max(0, plot.top - 14);
    const scaleBottom = Math.min(height, plot.bottom + 14);
    const scaleHeight = Math.max(1, scaleBottom - scaleTop);
    ctx.fillStyle = `rgba(222, 222, 222, ${csharpAlpha(58)})`;
    if (options.rfDbmHoverMode === "max") ctx.fillRect(0, scaleTop, scaleWidth, Math.max(1, scaleHeight / 4));
    else if (options.rfDbmHoverMode === "min") ctx.fillRect(0, scaleBottom - Math.max(1, scaleHeight / 4), scaleWidth, Math.max(1, scaleHeight / 4));
    else if (options.rfDbmHoverMode === "both") ctx.fillRect(0, scaleTop + scaleHeight / 4, scaleWidth, Math.max(1, scaleHeight / 2));
  }
  ctx.fillStyle = `rgba(232, 239, 244, ${csharpAlpha(220)})`;
  ctx.font = `${fontSize}px Segoe UI, sans-serif`;
  ctx.textAlign = "right";
  ctx.textBaseline = "middle";
  ctx.strokeStyle = `rgba(116, 154, 180, ${csharpAlpha(70)})`;
  ctx.lineWidth = 1;
  for (let db = dbTickInfo.firstTickDb; db <= maxDb + (dbTickInfo.stepDb * 0.25); db += dbTickInfo.stepDb) {
    if (db < minDb - 1e-9) continue;
    const ratio = (maxDb - db) / dbSpan;
    const y = plot.top + (ratio * plot.height) + 0.5;
    ctx.beginPath();
    ctx.moveTo(scaleMetrics.tickX1, y);
    ctx.lineTo(scaleMetrics.tickX2, y);
    ctx.stroke();
    const label = formatDisplayScaleDbm(db, options);
    const labelY = clamp(y, plot.top + labelMargin, plot.bottom - labelMargin);
    if (labelY < unitTop - Math.max(2, Math.round(2 * dpr))) ctx.fillText(label, scaleMetrics.labelX, labelY);
  }
  ctx.textBaseline = "alphabetic";
  ctx.fillText(unitLabel, scaleMetrics.labelX, unitY);
  ctx.restore();
}

function getSpectrumPixelValue(spectrum, pixel, pixelCount, useMaximum) {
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

  if (useMaximum) {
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
    return hasValue ? maximum : Number.NaN;
  }

  let total = 0;
  let count = 0;
  for (let index = startIndex; index < endIndex; index++) {
    const sample = spectrum[index];
    if (!Number.isFinite(sample)) continue;
    total += sample;
    count++;
  }
  return count === 0 ? Number.NaN : total / count;
}

function getNiceFrequencyStepHz(targetHz) {
  if (!Number.isFinite(targetHz) || targetHz <= 0) return 1000;
  const exponent = Math.floor(Math.log10(targetHz));
  const magnitude = Math.pow(10, exponent);
  const normalized = targetHz / magnitude;
  const steps = [1, 2, 2.5, 5, 10];
  let best = steps[steps.length - 1];
  let bestDistance = Infinity;
  for (const step of steps) {
    const distance = Math.abs(Math.log(normalized / step));
    if (distance < bestDistance) {
      bestDistance = distance;
      best = step;
    }
  }
  return best * magnitude;
}

function getNiceLinearStep(targetValue) {
  if (!Number.isFinite(targetValue) || targetValue <= 0) return 1;
  const exponent = Math.floor(Math.log10(targetValue));
  const magnitude = Math.pow(10, exponent);
  const normalized = targetValue / magnitude;
  const steps = [1, 1.5, 2, 2.5, 5, 10];
  let best = steps[steps.length - 1];
  let bestDistance = Infinity;
  for (const step of steps) {
    const distance = Math.abs(Math.log(normalized / step));
    if (distance < bestDistance) {
      bestDistance = distance;
      best = step;
    }
  }
  return best * magnitude;
}

function getNiceLinearStepAtLeast(targetValue) {
  if (!Number.isFinite(targetValue) || targetValue <= 0) return 1;
  const exponent = Math.floor(Math.log10(targetValue));
  const magnitude = Math.pow(10, exponent);
  const normalized = targetValue / magnitude;
  const steps = [1, 1.5, 2, 2.5, 5, 10];
  for (const step of steps) {
    if (step >= normalized - 1e-9) return step * magnitude;
  }
  return 10 * magnitude;
}

function getLeftScaleMetrics(plot, dpr = 1) {
  const tickLength = Math.max(10, Math.round(10 * Math.max(1, dpr)));
  const labelGap = Math.max(2, Math.round(2 * Math.max(1, dpr)));
  const tickX2 = getRfScaleLeftCanvasWidth(plot);
  const tickX1 = Math.max(0, tickX2 - tickLength);
  const labelX = Math.max(4, tickX1 - labelGap);
  return { tickX1, tickX2, labelX };
}

function getRfFrequencyTickInfo(plotStartHz, spanHz, plotWidth = 0, dpr = 1) {
  if (!Number.isFinite(spanHz) || spanHz <= 0) return { stepHz: 1000, firstTickHz: 0 };
  const estimatedLabelWidth = Math.max(64, Math.round(68 * Math.max(1, dpr)));
  const desiredDivisions = clamp(Math.round(plotWidth > 0 ? plotWidth / estimatedLabelWidth : 8), 4, 10);
  const stepHz = getNiceFrequencyStepHz(Math.max(1, spanHz / desiredDivisions));
  const firstTickHz = Math.ceil((plotStartHz - 1e-9) / stepHz) * stepHz;
  return { stepHz, firstTickHz };
}

function getDbGridTickInfo(minDb, maxDb, targetLines = 6, plotHeight = 0, dpr = 1) {
  const span = Math.max(1, Math.abs(maxDb - minDb));
  let desiredLines = Math.max(1, targetLines);
  if (Number.isFinite(plotHeight) && plotHeight > 0) {
    const minimumSpacing = Math.max(26, Math.round(26 * Math.max(1, dpr)));
    desiredLines = Math.max(1, Math.floor(plotHeight / minimumSpacing));
  }
  const rawStep = span / Math.max(1, desiredLines);
  const stepDb = getNiceLinearStepAtLeast(rawStep);
  const firstTickDb = Math.ceil((minDb - 1e-9) / stepDb) * stepDb;
  return { stepDb, firstTickDb };
}

function formatRfFrequencyBarLabel(frequencyHz, stepHz) {
  const safeStep = Math.max(1, Math.abs(stepHz || 0));
  let decimals = 3;
  if (safeStep < 100) decimals = 6;
  else if (safeStep < 1000) decimals = 5;
  else if (safeStep < 10000) decimals = 4;
  else if (safeStep < 100000) decimals = 3;
  else decimals = 2;
  return (frequencyHz / 1000000).toFixed(decimals);
}

function drawGrid(ctx, width, height, plot, minDb, maxDb, options = {}) {
  const isAudio = options.labelMode === "audio";
  const background = ctx.createLinearGradient(0, 0, 0, height);
  if (isAudio) {
    background.addColorStop(0, "rgb(9, 18, 34)");
    background.addColorStop(1, "rgb(20, 42, 58)");
  } else {
    background.addColorStop(0, "rgb(7, 14, 24)");
    background.addColorStop(1, "rgb(16, 30, 42)");
  }
  ctx.fillStyle = background;
  ctx.fillRect(0, 0, width, height);
  if (options.rfDbmHoverMode) {
    const gutterWidth = getRfScaleLeftCanvasWidth(plot);
    const scaleTop = Math.max(0, plot.top - 14);
    const scaleBottom = Math.min(height, plot.bottom + 14);
    const scaleHeight = Math.max(1, scaleBottom - scaleTop);
    ctx.fillStyle = `rgba(222, 222, 222, ${csharpAlpha(58)})`;
    if (options.rfDbmHoverMode === "max") ctx.fillRect(0, scaleTop, gutterWidth, Math.max(1, scaleHeight / 4));
    else if (options.rfDbmHoverMode === "min") ctx.fillRect(0, scaleBottom - Math.max(1, scaleHeight / 4), gutterWidth, Math.max(1, scaleHeight / 4));
    else if (options.rfDbmHoverMode === "both") ctx.fillRect(0, scaleTop + scaleHeight / 4, gutterWidth, Math.max(1, scaleHeight / 2));
  }

  ctx.lineWidth = 1;
  if (!isAudio) {
    ctx.strokeStyle = `rgba(116, 154, 180, ${csharpAlpha(70)})`;
    ctx.beginPath();
    ctx.moveTo(plot.left + 0.5, 0);
    ctx.lineTo(plot.left + 0.5, height);
    ctx.stroke();
  }
  if (isAudio) {
    for (let vertical = 0; vertical <= 10; vertical++) {
      const x = plot.left + (plot.width * vertical / 10) + 0.5;
      ctx.strokeStyle = vertical % 5 === 0 ? `rgba(120, 150, 170, ${csharpAlpha(65)})` : `rgba(120, 150, 170, ${csharpAlpha(28)})`;
      ctx.beginPath();
      ctx.moveTo(x, plot.top);
      ctx.lineTo(x, plot.bottom);
      ctx.stroke();
    }
    for (let horizontal = 0; horizontal <= 5; horizontal++) {
      const y = plot.top + (plot.height * horizontal / 5) + 0.5;
      ctx.strokeStyle = `rgba(120, 150, 170, ${csharpAlpha(28)})`;
      ctx.beginPath();
      ctx.moveTo(plot.left, y);
      ctx.lineTo(plot.right, y);
      ctx.stroke();
    }
  } else {
    const dpr = getCanvasDpr();
    if (options.spanHz > 0) {
      const plotStartHz = (options.centerFrequencyHz || 0) + (options.startHz || 0);
      const plotEndHz = plotStartHz + options.spanHz;
      const tickInfo = getRfFrequencyTickInfo(plotStartHz, options.spanHz, plot.width, dpr);
      const stepHz = tickInfo.stepHz;
      const firstTickHz = tickInfo.firstTickHz;
      let gridIndex = 0;
      for (let tickHz = firstTickHz; tickHz <= plotEndHz + (stepHz * 0.25); tickHz += stepHz) {
        const ratio = (tickHz - plotStartHz) / options.spanHz;
        if (ratio < -0.001 || ratio > 1.001) continue;
        const x = plot.left + (ratio * plot.width) + 0.5;
        ctx.strokeStyle = gridIndex % 2 === 0 ? `rgba(116, 154, 180, ${csharpAlpha(70)})` : `rgba(116, 154, 180, ${csharpAlpha(28)})`;
        ctx.beginPath();
        ctx.moveTo(x, 0);
        ctx.lineTo(x, plot.bottom);
        ctx.stroke();
        gridIndex++;
      }
    }
    const dbTickInfo = getDbGridTickInfo(minDb, maxDb, 6, plot.height, dpr);
    const dbSpan = Math.max(1, maxDb - minDb);
    for (let db = dbTickInfo.firstTickDb; db <= maxDb + (dbTickInfo.stepDb * 0.25); db += dbTickInfo.stepDb) {
      if (db < minDb - 1e-9) continue;
      const ratio = (maxDb - db) / dbSpan;
      const y = plot.top + (ratio * plot.height) + 0.5;
      ctx.strokeStyle = `rgba(116, 154, 180, ${csharpAlpha(28)})`;
      ctx.beginPath();
      ctx.moveTo(plot.left, y);
      ctx.lineTo(plot.right, y);
      ctx.stroke();
    }
  }

  ctx.fillStyle = `rgba(232, 239, 244, ${csharpAlpha(220)})`;
  ctx.font = `${Math.max(10, Math.round(8 * (window.devicePixelRatio || 1)))}px Segoe UI, sans-serif`;
  ctx.textBaseline = "alphabetic";
  if (isAudio) {
    const horizontalTicks = 5;
    for (let i = 0; i <= horizontalTicks; i++) {
      const y = plot.top + plot.height * i / horizontalTicks - 8;
      const db = maxDb - (maxDb - minDb) * i / horizontalTicks;
      ctx.fillText(`${db.toFixed(0)} dB`, 4, y);
    }
  } else {
    const dpr = getCanvasDpr();
    const dbTickInfo = getDbGridTickInfo(minDb, maxDb, 6, plot.height, dpr);
    const dbSpan = Math.max(1, maxDb - minDb);
    const scaleMetrics = getLeftScaleMetrics(plot, dpr);
    const unitLabel = "dBm";
    const unitY = plot.bottom - Math.max(6, Math.round(6 * dpr));
    const fontSize = Math.max(10, Math.round(8 * dpr));
    const unitTop = unitY - fontSize;
    ctx.font = `${fontSize}px Segoe UI, sans-serif`;
    const labelMargin = Math.max(Math.ceil(fontSize / 2), Math.round(4 * dpr));
    ctx.textAlign = "right";
    ctx.textBaseline = "middle";
    ctx.strokeStyle = `rgba(116, 154, 180, ${csharpAlpha(70)})`;
    for (let db = dbTickInfo.firstTickDb; db <= maxDb + (dbTickInfo.stepDb * 0.25); db += dbTickInfo.stepDb) {
      if (db < minDb - 1e-9) continue;
      const ratio = (maxDb - db) / dbSpan;
      const y = plot.top + (ratio * plot.height) + 0.5;
      ctx.beginPath();
      ctx.moveTo(scaleMetrics.tickX1, y);
      ctx.lineTo(scaleMetrics.tickX2, y);
      ctx.stroke();
      const label = formatDisplayScaleDbm(db, options);
      const labelY = clamp(y, plot.top + labelMargin, plot.bottom - labelMargin);
      if (labelY < unitTop - Math.max(2, Math.round(2 * dpr))) ctx.fillText(label, scaleMetrics.labelX, labelY);
    }
    ctx.textBaseline = "alphabetic";
    ctx.fillText(unitLabel, scaleMetrics.labelX, unitY);
    ctx.textAlign = "left";
  }

  if (options.spanHz > 0 && (isAudio || !options.separateFrequencyBar)) {
    const ticks = isAudio ? 4 : 4;
    const labelY = plot.bottom + (isAudio ? 6 : 7) + Math.max(10, Math.round(8 * (window.devicePixelRatio || 1)));
    if (isAudio) {
      for (let i = 0; i <= ticks; i++) {
        const x = plot.left + plot.width * i / ticks;
        const labelHz = (options.startHz || 0) + (options.spanHz * i / ticks);
        const label = `${(labelHz / 1000).toFixed(1)} kHz`;
        const labelX = x - 18;
        ctx.fillText(label, labelX, labelY);
      }
    } else {
      const dpr = window.devicePixelRatio || 1;
      ctx.textAlign = "left";
      const unitLabel = "MHz";
      const unitPadding = Math.max(8, Math.round(8 * dpr));
      const unitOffset = getSideControlsToggleLabelOffsetPx();
      const unitWidth = ctx.measureText(unitLabel).width;
      const unitX = Math.max(plot.left, plot.right - unitWidth - unitOffset);
      const maxTextRight = Math.max(plot.left, unitX - unitPadding);
      for (let i = 0; i <= ticks; i++) {
        const x = plot.left + plot.width * i / ticks;
        let labelHz = (options.startHz || 0) + (options.spanHz * i / ticks);
        if (options.centerFrequencyHz && options.labelMode === "rf") labelHz += options.centerFrequencyHz;
        const label = (labelHz / 1000000).toFixed(3);
        const textWidth = ctx.measureText(label).width;
        const textX = x - (textWidth / 2);
        if (textX >= plot.left && textX + textWidth <= maxTextRight) ctx.fillText(label, textX, labelY);
      }
      ctx.fillText(unitLabel, unitX, labelY);
    }
  }
}
