/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

"use strict";

function updateLinkQualityReadouts() {
  setTextIfChanged(el.linkRxRate, formatBitRate(state.rxKbps));
  setTextIfChanged(el.linkTxRate, formatBitRate(state.txKbps));
  const rttText = isTimeToReturnEnabled() ? (state.roundTripMs >= 0 ? `${state.roundTripMs} ms` : "n/a") : "off";
  setTextIfChanged(el.linkRttRate, rttText);
  setTextIfChanged(el.linkQualityStatus, isTimeToReturnEnabled() ? `RTT ${rttText}` : "RTT off");
  sampleLinkQualityIfDue(performance.now());
  if (isLinkQualityVisible()) drawLinkQualityGraph();
}

function sampleLinkQualityIfDue(now) {
  if (state.linkQualityLastSampleAt && now - state.linkQualityLastSampleAt < LINK_QUALITY_SAMPLE_INTERVAL_MS) return;
  state.linkQualityLastSampleAt = now;
  state.linkQualityHistory.push({
    t: now,
    rtt: state.roundTripMs >= 0 ? state.roundTripMs : null,
    rxKbps: state.rxKbps || 0,
    txKbps: state.txKbps || 0,
    audioDrops: state.linkQualityPendingAudioDrops,
    displayErrors: state.linkQualityPendingDisplayErrors
  });
  state.linkQualityPendingAudioDrops = 0;
  state.linkQualityPendingDisplayErrors = 0;
  const cutoff = now - LINK_QUALITY_HISTORY_SECONDS * 1000;
  while (state.linkQualityHistory.length && state.linkQualityHistory[0].t < cutoff) {
    state.linkQualityHistory.shift();
  }
}

function drawLinkQualityGraph() {
  const canvas = el.linkQualityCanvas;
  if (!canvas) return;
  resizeCanvas(canvas);
  const ctx = getCanvasContext(canvas);
  const width = canvas.width || 0;
  const height = canvas.height || 0;
  if (!width || !height) return;
  ctx.clearRect(0, 0, width, height);
  ctx.fillStyle = "rgba(8, 12, 16, 0.92)";
  ctx.fillRect(0, 0, width, height);
  const dpr = Math.max(1, Math.min(2, window.devicePixelRatio || 1));
  const padLeft = Math.round(6 * dpr);
  const padRight = Math.round(8 * dpr);
  const padTop = Math.round(10 * dpr);
  const padBottom = Math.round(24 * dpr);
  const plot = {
    left: padLeft,
    top: padTop,
    right: Math.max(padLeft + 1, width - padRight),
    bottom: Math.max(padTop + 1, height - padBottom)
  };
  plot.width = plot.right - plot.left;
  plot.height = plot.bottom - plot.top;

  const legendItems = [
    ["RTT", "rgba(101, 210, 255, 1)"],
    ["Audio err", "rgba(50, 205, 50, 0.94)"],
    ["Display err", "rgba(255, 107, 122, 0.94)"]
  ];
  ctx.save();
  ctx.font = `${Math.max(10, Math.round(9 * dpr))}px Segoe UI, sans-serif`;
  ctx.textAlign = "left";
  ctx.textBaseline = "middle";
  let legendCursorX = Math.round(8 * dpr);
  const legendY = height - Math.round(14 * dpr);
  const legendBoxSize = Math.max(7, Math.round(8 * dpr));
  for (const legendItem of legendItems) {
    ctx.fillStyle = legendItem[1];
    ctx.fillRect(legendCursorX, legendY - Math.round(legendBoxSize / 2), legendBoxSize, legendBoxSize);
    legendCursorX += legendBoxSize + Math.round(4 * dpr);
    ctx.fillStyle = "rgba(159, 176, 184, 0.95)";
    ctx.fillText(legendItem[0], legendCursorX, legendY);
    legendCursorX += Math.ceil(ctx.measureText(legendItem[0]).width) + Math.round(10 * dpr);
  }
  ctx.restore();

  ctx.strokeStyle = "rgba(90, 112, 126, 0.42)";
  ctx.lineWidth = Math.max(1, Math.round(dpr));
  for (let i = 0; i <= 3; i++) {
    const y = plot.top + (plot.height * i / 3);
    ctx.beginPath();
    ctx.moveTo(plot.left, y + 0.5);
    ctx.lineTo(plot.right, y + 0.5);
    ctx.stroke();
  }

  const history = state.linkQualityHistory;
  const now = performance.now();
  const points = history
    .filter((sample) => Number.isFinite(sample.rtt))
    .map((sample) => ({ t: sample.t, rtt: sample.rtt }));
  if (state.roundTripMs >= 0 && (!points.length || now - points[points.length - 1].t > 150)) {
    points.push({ t: now, rtt: state.roundTripMs });
  }
  const validRtt = points.map((sample) => sample.rtt);
  const maxRtt = Math.max(100, ...validRtt);
  const scaleMax = Math.ceil(maxRtt / 50) * 50;
  const start = now - LINK_QUALITY_HISTORY_SECONDS * 1000;
  const xForTime = (t) => plot.left + clamp((t - start) / (LINK_QUALITY_HISTORY_SECONDS * 1000), 0, 1) * plot.width;
  const yForRtt = (rtt) => plot.bottom - clamp(rtt / scaleMax, 0, 1) * plot.height;

  for (const sample of history) {
    const x = Math.round(xForTime(sample.t));
    if (sample.displayErrors > 0) {
      ctx.fillStyle = "rgba(255, 107, 122, 0.76)";
      ctx.fillRect(x, plot.top, Math.max(1, Math.round(2 * dpr)), plot.height);
    }
    if (sample.audioDrops > 0) {
      ctx.fillStyle = "rgba(50, 205, 50, 0.86)";
      ctx.fillRect(x + Math.round(2 * dpr), plot.top, Math.max(1, Math.round(2 * dpr)), plot.height);
    }
  }

  ctx.strokeStyle = "rgba(111, 222, 255, 1)";
  ctx.lineWidth = Math.max(2, Math.round(2.25 * dpr));
  ctx.lineJoin = "round";
  ctx.lineCap = "round";
  if (points.length === 1) {
    const x = xForTime(points[0].t);
    const y = yForRtt(points[0].rtt);
    ctx.beginPath();
    ctx.moveTo(Math.max(plot.left, x - Math.round(26 * dpr)), y);
    ctx.lineTo(x, y);
    ctx.stroke();
  } else if (points.length > 1) {
    ctx.beginPath();
    points.forEach((sample, index) => {
      const x = xForTime(sample.t);
      const y = yForRtt(sample.rtt);
      if (index === 0) ctx.moveTo(x, y);
      else ctx.lineTo(x, y);
    });
    ctx.stroke();
  }
  if (points.length) {
    const last = points[points.length - 1];
    const x = xForTime(last.t);
    const y = yForRtt(last.rtt);
    ctx.fillStyle = "rgba(111, 222, 255, 1)";
    ctx.beginPath();
    ctx.arc(x, y, Math.max(3, Math.round(3.5 * dpr)), 0, Math.PI * 2);
    ctx.fill();
  }

  ctx.fillStyle = "rgba(220, 232, 238, 0.86)";
  ctx.font = `${Math.max(10, Math.round(9 * dpr))}px Segoe UI, sans-serif`;
  ctx.textAlign = "left";
  const labelInsetX = plot.left + Math.round(3 * dpr);
  const topLabelY = plot.top + Math.round(2 * dpr);
  const bottomLabelY = plot.bottom - Math.round(2 * dpr);
  ctx.textBaseline = "top";
  ctx.fillText(`${scaleMax} ms`, labelInsetX, topLabelY);
  ctx.textBaseline = "bottom";
  ctx.fillText("0 ms", labelInsetX, bottomLabelY);
  if (!points.length) {
    ctx.textAlign = "center";
    ctx.textBaseline = "middle";
    ctx.fillText("Waiting for link samples", plot.left + plot.width / 2, plot.top + plot.height / 2);
  }
}
