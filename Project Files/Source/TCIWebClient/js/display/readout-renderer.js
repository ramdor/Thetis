/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

"use strict";

function updateAudioReadouts() {
  setTextIfChanged(el.audioRateText, `${state.lastAudioRate || intValue(el.audioRate, 0)} Hz`);
  updateBandwidthRates();
  setTextIfChanged(el.rxKbps, `RX ${formatBitRate(state.rxKbps)}`);
  setTextIfChanged(el.txKbps, `TX ${formatBitRate(state.txKbps)}`);
  setTextIfChanged(el.roundTripText, isTimeToReturnEnabled() ? (state.roundTripMs >= 0 ? `RTT ${state.roundTripMs} ms` : "RTT n/a") : "RTT off");
  updateAudioOutputStatusReadout(false);
  updateLinkQualityReadouts();
  updateTxControlReadouts();
}

function updateAudioOutputStatusReadout(force) {
  if (!el.audioOutputText) return;
  const now = performance.now();
  const text = formatAudioOutputStatus(false);
  if (!force && state.lastAudioOutputStatusText === text && state.lastAudioOutputStatusAt && now - state.lastAudioOutputStatusAt < AUDIO_OUTPUT_STATUS_INTERVAL_MS) return;
  if (!force && state.lastAudioOutputStatusAt && now - state.lastAudioOutputStatusAt < AUDIO_OUTPUT_STATUS_INTERVAL_MS) return;
  state.lastAudioOutputStatusAt = now;
  state.lastAudioOutputStatusText = text;
  setTextIfChanged(el.audioOutputText, text);
}

function formatAudioOutputStatus(debug) {
  if (!state.audioOut) return debug ? "out idle" : "Audio idle";
  const status = state.audioOut.status();
  const mode = status.mode || "idle";
  const bufferedMs = Math.max(0, status.bufferedMs || 0);
  const resampleRatio = Number.isFinite(status.adaptiveRatio) ? status.adaptiveRatio : 1;
  const resampleText = `resample ${resampleRatio.toFixed(6)}x`;
  if (debug) return `out ${mode} ${formatDurationMs(bufferedMs)} / target ${formatDurationMs(status.targetMs || 0)} / ${resampleText}`;
  return `Audio ${mode} ${formatDurationMs(bufferedMs)} ${resampleText}`;
}

function updateBandwidthRates() {
  const now = performance.now();
  const elapsed = (now - state.lastRateAt) / 1000;
  if (elapsed < 0.5) return;
  const inboundDelta = state.inboundBytes - state.lastRateInboundBytes;
  const outboundDelta = state.outboundBytes - state.lastRateOutboundBytes;
  const rx = inboundDelta * 8 / elapsed / 1000;
  const tx = outboundDelta * 8 / elapsed / 1000;
  state.rxKbps = state.rxKbps ? (state.rxKbps * 0.65 + rx * 0.35) : rx;
  state.txKbps = state.txKbps ? (state.txKbps * 0.65 + tx * 0.35) : tx;
  state.lastRateInboundBytes = state.inboundBytes;
  state.lastRateOutboundBytes = state.outboundBytes;
  state.lastRateAt = now;
}

function formatTxControlPowerNumber(value) {
  const watts = Number(value);
  if (!Number.isFinite(watts)) return "--";
  if (typeof formatSideMeterPowerNumber === "function") return formatSideMeterPowerNumber(watts);
  const rounded = Math.round(watts);
  return Math.abs(watts - rounded) < 0.05 ? String(rounded) : watts.toFixed(watts >= 10 ? 1 : 2).replace(/\.0+$/, "").replace(/(\.\d*[1-9])0+$/, "$1");
}

function formatTxControlSwrNumber(value) {
  const swr = Number(value);
  return Number.isFinite(swr) ? swr.toFixed(1) : "--";
}

function getTxControlMaxPowerWatts() {
  if (typeof getSideMeterModelMaxPowerWatts === "function") return getSideMeterModelMaxPowerWatts();
  const watts = Number(state.radioModelMaxPowerWatts);
  return Number.isFinite(watts) && watts > 0 ? watts : DEFAULT_TX_POWER_MAX_WATTS;
}

function getTxControlSnapshot() {
  if (typeof getSideMeterTxSnapshot === "function") return getSideMeterTxSnapshot();
  return state;
}

function hasFreshTxSensorSnapshot(snapshot) {
  if (!snapshot || !snapshot.hasTxSensors) return false;
  const lastAt = Number(snapshot.txSensorsLastAt) || 0;
  return !lastAt || performance.now() - lastAt <= TX_SENSOR_STALE_MS;
}

function getTxControlFwdPowerWatts(snapshot) {
  if (!hasFreshTxSensorSnapshot(snapshot)) return null;
  const watts = Number(snapshot.txSensorsRmsWatts);
  return Number.isFinite(watts) ? Math.max(0, watts) : null;
}

function getTxControlSwr(snapshot) {
  if (!hasFreshTxSensorSnapshot(snapshot)) return null;
  const swr = Number(snapshot.txSensorsSwr);
  return Number.isFinite(swr) && swr >= 1 ? swr : null;
}

function setTxControlMeterPercent(node, percent) {
  if (!node) return;
  node.style.setProperty("--tx-meter-pct", `${clamp(Number(percent), 0, 100).toFixed(2)}%`);
}

function updateTxControlPowerScale(maxPowerWatts) {
  if (!el.txFwdPowerScale0) return;
  const modelMaxWatts = Math.max(1, Number(maxPowerWatts) || DEFAULT_TX_POWER_MAX_WATTS);
  setTextIfChanged(el.txFwdPowerScale0, "0");
  setTextIfChanged(el.txFwdPowerScale1, formatTxControlPowerNumber(modelMaxWatts * 0.5));
  setTextIfChanged(el.txFwdPowerScale2, formatTxControlPowerNumber(modelMaxWatts));
  setTextIfChanged(el.txFwdPowerScale3, formatTxControlPowerNumber(modelMaxWatts * 1.5));
}

function updateTxControlReadouts() {
  updateTxControlDriveControls();
  const snapshot = getTxControlSnapshot();
  const maxPowerWatts = getTxControlMaxPowerWatts();
  updateTxControlPowerScale(maxPowerWatts);
  const fwdWatts = getTxControlFwdPowerWatts(snapshot);
  const swr = getTxControlSwr(snapshot);
  setTxControlMeterPercent(el.txFwdPowerMeter, fwdWatts === null ? 0 : fwdWatts / (maxPowerWatts * 1.5) * 100);
  setTxControlMeterPercent(el.txSwrMeter, swr === null ? 0 : (swr - 1) / 2 * 100);
  if (el.txSwrMeter) el.txSwrMeter.classList.toggle("warning", swr !== null && swr >= 2.5);
  setTextIfChanged(el.txFwdPowerMeterValue, fwdWatts === null ? "-- W" : `${formatTxControlPowerNumber(fwdWatts)} W`);
  setTextIfChanged(el.txSwrMeterValue, formatTxControlSwrNumber(swr));
}

function updateRfReadouts() {
  const now = performance.now();
  if (now - state.rfFpsAt > 1000) {
    const measuredFps = state.rfFrames * 1000 / (now - state.rfFpsAt);
    state.rfFps = measuredFps;
    if (measuredFps > 0.1) {
      if (state.rfWaterfallScaleFps <= 0.1) state.rfWaterfallScaleFps = measuredFps;
      else state.rfWaterfallScaleFps += (measuredFps - state.rfWaterfallScaleFps) * 0.12;
    }
    state.rfFrames = 0;
    state.rfFpsAt = now;
  }
  const span = getRfFrequencySpanHz();
  const leftHz = state.activeRfMode === "Display" ? state.lastDisplayLeft : getRfStartOffsetHz(span || 0);
  const ddsHz = getRfDisplayDdsHz();
  const serverDdsHz = getRfServerDisplayDdsHz();
  const serverFrequencyState = getServerDisplayFrequencyState(channel());
  const serverDdsKnown = serverFrequencyState.hasDds;
  const serverDdsText = serverDdsKnown ? String(Math.round(serverDdsHz || 0)) : "n/a";
  const ifState0 = getEffectiveFrequencyState(0);
  const ifState1 = getEffectiveFrequencyState(1);
  const serverIfState0 = getServerDisplayFrequencyState(0);
  const serverIfState1 = getServerDisplayFrequencyState(1);
  const ifText0 = ifState0.hasIf ? String(Math.round(ifState0.ifOffsetHz || 0)) : "n/a";
  const ifText1 = ifState1.hasIf ? String(Math.round(ifState1.ifOffsetHz || 0)) : "n/a";
  const serverIfText0 = serverIfState0.hasIf ? String(Math.round(serverIfState0.ifOffsetHz || 0)) : "n/a";
  const serverIfText1 = serverIfState1.hasIf ? String(Math.round(serverIfState1.ifOffsetHz || 0)) : "n/a";
  setTextIfChanged(el.rfRate, `${state.rfFps.toFixed(1)} fps`);
  setTextIfChanged(el.rfRawDbmRange, formatRfRawDbmRangeText());
  setTextIfChanged(el.rfLeftHz, `LHz ${Math.round(leftHz || 0)}`);
  setTextIfChanged(el.rfSizeHz, `SHz ${Math.round(span || 0)}`);
  setTextIfChanged(el.rfDdsHz, `DDS ${Math.round(ddsHz || 0)} srv ${serverDdsText}`);
  setTextIfChanged(el.rfIfHz, `IF0 ${ifText0} srv0 ${serverIfText0} IF1 ${ifText1} srv1 ${serverIfText1}`);
  updateBandButtons();
}
