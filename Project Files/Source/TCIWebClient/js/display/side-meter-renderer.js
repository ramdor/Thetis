/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

"use strict";

function initialiseSideMeterImage() {
  if (!SIDE_METER_IMAGE) return;
  SIDE_METER_IMAGE.addEventListener("load", () => {
    sideMeterImageReady = true;
    scheduleRender(RENDER_DIRTY_READOUTS);
  });
  SIDE_METER_IMAGE.addEventListener("error", () => {
    sideMeterImageReady = false;
    scheduleRender(RENDER_DIRTY_READOUTS);
  });
  SIDE_METER_IMAGE.src = SIDE_METER_IMAGE_SRC;
  if (SIDE_METER_IMAGE.complete && SIDE_METER_IMAGE.naturalWidth > 0) sideMeterImageReady = true;
  if (SIDE_METER_FLOAT_IMAGE) {
    SIDE_METER_FLOAT_IMAGE.addEventListener("load", () => {
      sideMeterFloatImageReady = true;
      scheduleRender(RENDER_DIRTY_READOUTS);
    });
    SIDE_METER_FLOAT_IMAGE.addEventListener("error", () => {
      sideMeterFloatImageReady = false;
      scheduleRender(RENDER_DIRTY_READOUTS);
    });
    SIDE_METER_FLOAT_IMAGE.src = SIDE_METER_FLOAT_IMAGE_SRC;
    if (SIDE_METER_FLOAT_IMAGE.complete && SIDE_METER_FLOAT_IMAGE.naturalWidth > 0) sideMeterFloatImageReady = true;
  }
}

function getSideMeterPoint(percent, points) {
  const value = clamp(Number(percent), 0, 100);
  for (let index = 1; index < points.length; index++) {
    const previous = points[index - 1];
    const next = points[index];
    if (value <= next.percent) {
      const span = Math.max(0.0001, next.percent - previous.percent);
      const amount = clamp((value - previous.percent) / span, 0, 1);
      return {
        x: previous.x + (next.x - previous.x) * amount,
        y: previous.y + (next.y - previous.y) * amount
      };
    }
  }
  const last = points[points.length - 1];
  return { x: last.x, y: last.y };
}

function getSideMeterValuePoint(value, points) {
  const number = Number(value);
  const first = points[0];
  if (!Number.isFinite(number) || number <= first.value) return { x: first.x, y: first.y };
  for (let index = 1; index < points.length; index++) {
    const previous = points[index - 1];
    const next = points[index];
    if (number <= next.value) {
      const span = Math.max(0.0001, next.value - previous.value);
      const amount = clamp((number - previous.value) / span, 0, 1);
      return {
        x: previous.x + (next.x - previous.x) * amount,
        y: previous.y + (next.y - previous.y) * amount
      };
    }
  }
  const last = points[points.length - 1];
  return { x: last.x, y: last.y };
}

function getSideMeterNeedlePoint(percent) {
  return getSideMeterPoint(percent, SIDE_METER_SCALE_POINTS);
}

function getSideMeterPowerNeedlePoint(percent) {
  return getSideMeterPoint(percent, SIDE_METER_POWER_SCALE_POINTS);
}

function getSideMeterSwrNeedlePoint(swr) {
  return getSideMeterValuePoint(swr, SIDE_METER_SWR_SCALE_POINTS);
}

function drawSideMeterNeedle(ctx, left, top, scale, percent, pointGetter = getSideMeterNeedlePoint, foregroundColour = "#ffffff") {
  const pivotX = left + SIDE_METER_PIVOT.x * scale;
  const pivotY = top + SIDE_METER_PIVOT.y * scale;
  const point = pointGetter(percent);
  const targetX = left + point.x * scale;
  const targetY = top + point.y * scale;
  const dx = targetX - pivotX;
  const dy = targetY - pivotY;
  const length = Math.max(1, Math.sqrt(dx * dx + dy * dy));
  const tail = Math.min(18 * scale, length * 0.10);
  const startX = pivotX - (dx / length) * tail;
  const startY = pivotY - (dy / length) * tail;
  ctx.save();
  ctx.lineCap = "round";
  ctx.strokeStyle = "rgba(0, 0, 0, 0.82)";
  ctx.lineWidth = Math.max(3, 4.6 * scale);
  ctx.beginPath();
  ctx.moveTo(startX, startY);
  ctx.lineTo(targetX, targetY);
  ctx.stroke();
  ctx.strokeStyle = foregroundColour;
  ctx.lineWidth = Math.max(1.5, 2.3 * scale);
  ctx.beginPath();
  ctx.moveTo(startX, startY);
  ctx.lineTo(targetX, targetY);
  ctx.stroke();
  ctx.fillStyle = foregroundColour;
  ctx.beginPath();
  ctx.arc(pivotX, pivotY, Math.max(2.2, 3.2 * scale), 0, Math.PI * 2);
  ctx.fill();
  ctx.restore();
}

function formatSideMeterPowerNumber(value) {
  const watts = Number(value);
  if (!Number.isFinite(watts)) return "0";
  const rounded = Math.round(watts);
  if (Math.abs(watts - rounded) < 0.05) return String(rounded);
  return watts.toFixed(watts >= 10 ? 1 : 2).replace(/\.0+$/, "").replace(/(\.\d*[1-9])0+$/, "$1");
}

function formatSideMeterTxHeaderNumber(value) {
  const number = Number(value);
  return Number.isFinite(number) ? number.toFixed(1) : "n/a";
}

function getSideMeterModelMaxPowerWatts() {
  const watts = Number(state.radioModelMaxPowerWatts);
  return Number.isFinite(watts) && watts > 0 ? watts : DEFAULT_TX_POWER_MAX_WATTS;
}

function drawSideMeterPowerLabels(ctx, left, top, scale) {
  const maxPowerWatts = getSideMeterModelMaxPowerWatts();
  ctx.save();
  ctx.textAlign = "center";
  ctx.textBaseline = "middle";
  ctx.font = `${Math.max(9, Math.round(14 * scale))}px Segoe UI, Arial, sans-serif`;
  for (let index = 0; index < SIDE_METER_POWER_LABEL_FACTORS.length; index++) {
    const point = SIDE_METER_POWER_LABEL_POINTS[index];
    const label = formatSideMeterPowerNumber(maxPowerWatts * SIDE_METER_POWER_LABEL_FACTORS[index]) + (index === SIDE_METER_POWER_LABEL_FACTORS.length - 1 ? "W" : "");
    const x = left + point.x * scale;
    const y = top + point.y * scale;
    ctx.fillStyle = "#ffffff";
    ctx.fillText(label, x, y);
  }
  ctx.restore();
}

function getSideMeterTxReceiverIndex() {
  if (state.hasTxRouting && Number.isFinite(Number(state.txReceiverIndex))) return Math.max(0, Math.round(Number(state.txReceiverIndex)));
  return receiver();
}

function getSideMeterTxSnapshot() {
  const txRx = getSideMeterTxReceiverIndex();
  if (txRx === receiver()) return state;
  return getReceiverStateSnapshot(txRx);
}

function shouldDrawSideMeterTxNeedle() {
  const snapshot = getSideMeterTxSnapshot();
  return !!(state.txSourceRequested || state.txActive || snapshot && snapshot.txActive);
}

function resetSideMeterTxPowerSmoothing(snapshot) {
  if (!snapshot) return;
  snapshot.txPowerSmoothedWatts = 0;
  snapshot.txPowerSmoothingInitialized = false;
  snapshot.txPowerSmoothingLastAt = 0;
}

function getSmoothedSideMeterTxPeakWatts(snapshot, targetWatts) {
  if (!snapshot) return null;
  const target = Number(targetWatts);
  if (!Number.isFinite(target)) {
    resetSideMeterTxPowerSmoothing(snapshot);
    return null;
  }
  const now = performance.now();
  const current = Number(snapshot.txPowerSmoothedWatts);
  const lastAt = Number(snapshot.txPowerSmoothingLastAt);
  if (!snapshot.txPowerSmoothingInitialized || !Number.isFinite(current) || !Number.isFinite(lastAt) || lastAt <= 0) {
    snapshot.txPowerSmoothedWatts = target;
    snapshot.txPowerSmoothingInitialized = true;
    snapshot.txPowerSmoothingLastAt = now;
    return target;
  }
  const elapsedMs = clamp(now - lastAt, 0, 1000);
  snapshot.txPowerSmoothingLastAt = now;
  const baseFactor = target > current ? TX_POWER_METER_ATTACK : TX_POWER_METER_DECAY;
  const intervalCount = elapsedMs / TX_SENSOR_UPDATE_INTERVAL_MS;
  const factor = clamp(1 - Math.pow(1 - baseFactor, intervalCount), 0, 1);
  const smoothed = current + (target - current) * factor;
  snapshot.txPowerSmoothedWatts = smoothed;
  return smoothed;
}

function getSideMeterTxPeakWatts(snapshot = getSideMeterTxSnapshot()) {
  if (!snapshot || !snapshot.hasTxSensors) return null;
  const lastAt = Number(snapshot.txSensorsLastAt) || 0;
  if (lastAt > 0 && performance.now() - lastAt > TX_SENSOR_STALE_MS) return null;
  const peakWatts = Number(snapshot.txSensorsPeakWatts);
  return Number.isFinite(peakWatts) ? Math.max(0, peakWatts) : null;
}

function getSideMeterTxSwr(snapshot = getSideMeterTxSnapshot()) {
  if (!snapshot || !snapshot.hasTxSensors) return null;
  const lastAt = Number(snapshot.txSensorsLastAt) || 0;
  if (lastAt > 0 && performance.now() - lastAt > TX_SENSOR_STALE_MS) return null;
  const swr = Number(snapshot.txSensorsSwr);
  return Number.isFinite(swr) && swr >= 1 ? swr : null;
}

function drawSideMeter() {
  if (!el.sideMeterCanvas) return;
  const size = resizeCanvas(el.sideMeterCanvas);
  const ctx = getCanvasContext(el.sideMeterCanvas);
  if (!ctx) return;
  ctx.clearRect(0, 0, size.width, size.height);
  if (!state.sideMeterFloating) {
    ctx.fillStyle = "#1b1f24";
    ctx.fillRect(0, 0, size.width, size.height);
  }
  const padding = Math.max(6, Math.round(Math.min(size.width, size.height) * 0.04));
  const availableWidth = Math.max(1, size.width - padding * 2);
  const availableHeight = Math.max(1, size.height - padding * 2);
  const scale = Math.min(availableWidth / SIDE_METER_IMAGE_WIDTH, availableHeight / SIDE_METER_IMAGE_HEIGHT);
  const drawWidth = SIDE_METER_IMAGE_WIDTH * scale;
  const drawHeight = SIDE_METER_IMAGE_HEIGHT * scale;
  const left = Math.round((size.width - drawWidth) / 2);
  const top = Math.round((size.height - drawHeight) / 2);
  const image = state.sideMeterFloating && sideMeterFloatImageReady ? SIDE_METER_FLOAT_IMAGE : SIDE_METER_IMAGE;
  const ready = image === SIDE_METER_FLOAT_IMAGE ? sideMeterFloatImageReady || (SIDE_METER_FLOAT_IMAGE.complete && SIDE_METER_FLOAT_IMAGE.naturalWidth > 0) : sideMeterImageReady || (SIDE_METER_IMAGE.complete && SIDE_METER_IMAGE.naturalWidth > 0);
  if (ready) ctx.drawImage(image, left, top, drawWidth, drawHeight);
  else {
    ctx.fillStyle = "rgba(159, 176, 184, 0.82)";
    ctx.font = `${Math.max(11, Math.round(12 * scale))}px Segoe UI, Arial, sans-serif`;
    ctx.textAlign = "center";
    ctx.fillText(state.sideMeterFloating ? "meter-small-float.png" : "meter-small.png", size.width / 2, Math.max(18, size.height * 0.36));
  }
  drawSideMeterPowerLabels(ctx, left, top, scale);
  const txMode = shouldDrawSideMeterTxNeedle();
  let text = "n/a";
  ctx.save();
  ctx.beginPath();
  ctx.rect(left, top, drawWidth, drawHeight);
  ctx.clip();
  if (txMode) {
    const txSnapshot = getSideMeterTxSnapshot();
    const peakWatts = getSideMeterTxPeakWatts(txSnapshot);
    const swr = getSideMeterTxSwr(txSnapshot);
    if (peakWatts !== null) {
      const smoothedPeakWatts = getSmoothedSideMeterTxPeakWatts(txSnapshot, peakWatts);
      const maxPowerWatts = getSideMeterModelMaxPowerWatts();
      const powerPercent = clamp((smoothedPeakWatts / (maxPowerWatts * 1.5)) * 100, 0, 100);
      drawSideMeterNeedle(ctx, left, top, scale, powerPercent, getSideMeterPowerNeedlePoint, SIDE_METER_POWER_NEEDLE_COLOUR);
    } else {
      resetSideMeterTxPowerSmoothing(txSnapshot);
      drawSideMeterNeedle(ctx, left, top, scale, 0, getSideMeterPowerNeedlePoint, SIDE_METER_POWER_NEEDLE_COLOUR);
    }
    if (peakWatts !== null || swr !== null) text = `${formatSideMeterTxHeaderNumber(swr)} SWR ${formatSideMeterTxHeaderNumber(peakWatts)} W pk`;
    drawSideMeterNeedle(ctx, left, top, scale, swr !== null ? swr : 1, getSideMeterSwrNeedlePoint, SIDE_METER_SWR_NEEDLE_COLOUR);
  } else {
    const channelIndex = channel();
    const signalDbm = state.hasSignalDbm ? getActiveSmeterSignalDbm() : -200;
    const hasSignalDbm = state.hasSignalDbm && Number.isFinite(signalDbm);
    const needleDbm = hasSignalDbm ? getSmoothedSmeterBarDbm(signalDbm, channelIndex) : -200;
    if (!hasSignalDbm) resetSmeterBarSmoothing(channelIndex);
    const needleMeter = dbmToSUnit(clampMeterNeedleDbm(needleDbm), channelIndex);
    const textMeter = dbmToSUnit(signalDbm, channelIndex);
    drawSideMeterNeedle(ctx, left, top, scale, hasSignalDbm ? needleMeter.hold : 0);
    text = hasSignalDbm ? state.sMeterDisplayMode === "dbm" ? `${formatMeterDbm(signalDbm)} dBm` : textMeter.text : "n/a";
  }
  ctx.restore();
  setTextIfChanged(el.sideMeterValueText, text);
}
