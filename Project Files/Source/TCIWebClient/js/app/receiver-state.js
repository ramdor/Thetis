/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

"use strict";

function receiver() {
  return clamp(intValue(el.receiver, 0), 0, 15);
}

function channel() {
  if (receiver() === 1) return 0;
  return clamp(intValue(el.channel, 0), 0, 15);
}

function cloneReceiverStateValue(value) {
  if (Array.isArray(value)) return value.map((item) => cloneReceiverStateValue(item));
  if (value instanceof Float32Array) return new Float32Array(value);
  if (value && typeof value === "object") {
    const copy = {};
    Object.keys(value).forEach((key) => {
      copy[key] = cloneReceiverStateValue(value[key]);
    });
    return copy;
  }
  return value;
}

function normalizeReceiverIndex(rxIndex) {
  const rx = Math.round(Number(rxIndex));
  return Number.isFinite(rx) && rx >= 0 ? rx : -1;
}

function normalizeChannelIndex(channelIndex) {
  const ch = Math.round(Number(channelIndex));
  return Number.isFinite(ch) && ch >= 0 ? ch : -1;
}

function createReceiverChannelStateFromDefaults() {
  return cloneReceiverStateValue(RECEIVER_CHANNEL_STATE_DEFAULTS);
}

function createReceiverStateFromDefaults() {
  const snapshot = cloneReceiverStateValue(RECEIVER_STATE_DEFAULTS);
  snapshot.channels = [createReceiverChannelStateFromDefaults(), createReceiverChannelStateFromDefaults()];
  return snapshot;
}

function ensureReceiverStateStructure(snapshot) {
  if (!snapshot) return null;
  if (!Array.isArray(snapshot.channels)) snapshot.channels = [];
  while (snapshot.channels.length < 2) snapshot.channels.push(createReceiverChannelStateFromDefaults());
  if (!Array.isArray(snapshot.serverIfOffsetByChannel)) snapshot.serverIfOffsetByChannel = [snapshot.serverIfOffsetHz || 0, 0];
  if (!Array.isArray(snapshot.hasServerIfOffsetByChannel)) snapshot.hasServerIfOffsetByChannel = [!!snapshot.hasServerIfOffset, false];
  while (snapshot.serverVfoByChannel.length < snapshot.channels.length) snapshot.serverVfoByChannel.push(0);
  while (snapshot.serverIfOffsetByChannel.length < snapshot.channels.length) snapshot.serverIfOffsetByChannel.push(0);
  while (snapshot.hasServerVfoByChannel.length < snapshot.channels.length) snapshot.hasServerVfoByChannel.push(false);
  while (snapshot.hasServerIfOffsetByChannel.length < snapshot.channels.length) snapshot.hasServerIfOffsetByChannel.push(false);
  while (snapshot.vfoByChannel.length < snapshot.channels.length) snapshot.vfoByChannel.push(0);
  while (snapshot.hasVfoByChannel.length < snapshot.channels.length) snapshot.hasVfoByChannel.push(false);
  return snapshot;
}

function ensureReceiverState(rxIndex) {
  const rx = normalizeReceiverIndex(rxIndex);
  if (rx < 0) return null;
  if (!Array.isArray(state.receivers)) state.receivers = [];
  if (!state.receivers[rx]) state.receivers[rx] = createReceiverStateFromDefaults();
  return ensureReceiverStateStructure(state.receivers[rx]);
}

function ensureReceiverChannelStateSnapshot(snapshot, channelIndex) {
  const ch = normalizeChannelIndex(channelIndex);
  if (!snapshot || ch < 0) return null;
  ensureReceiverStateStructure(snapshot);
  while (snapshot.channels.length <= ch) snapshot.channels.push(createReceiverChannelStateFromDefaults());
  while (snapshot.serverVfoByChannel.length <= ch) snapshot.serverVfoByChannel.push(0);
  while (snapshot.serverIfOffsetByChannel.length <= ch) snapshot.serverIfOffsetByChannel.push(0);
  while (snapshot.hasServerVfoByChannel.length <= ch) snapshot.hasServerVfoByChannel.push(false);
  while (snapshot.hasServerIfOffsetByChannel.length <= ch) snapshot.hasServerIfOffsetByChannel.push(false);
  while (snapshot.vfoByChannel.length <= ch) snapshot.vfoByChannel.push(0);
  while (snapshot.hasVfoByChannel.length <= ch) snapshot.hasVfoByChannel.push(false);
  if (!snapshot.channels[ch]) snapshot.channels[ch] = createReceiverChannelStateFromDefaults();
  return snapshot.channels[ch];
}

function ensureReceiverChannelState(rxIndex, channelIndex) {
  const snapshot = ensureReceiverState(rxIndex);
  return ensureReceiverChannelStateSnapshot(snapshot, channelIndex);
}

function getActiveReceiverState() {
  return ensureReceiverState(receiver());
}

function getActiveChannelState(channelIndex = channel()) {
  return ensureReceiverChannelState(receiver(), channelIndex);
}

function syncReceiverChannelStateFromLegacy(snapshot, channelIndex) {
  const ch = normalizeChannelIndex(channelIndex);
  if (!snapshot || ch < 0) return;
  const channelState = ensureReceiverChannelStateSnapshot(snapshot, ch);
  const validVfoChannel = ch >= 0 && ch < snapshot.serverVfoByChannel.length;
  const validIfChannel = ch >= 0 && ch < snapshot.serverIfOffsetByChannel.length;
  if (validVfoChannel) {
    channelState.serverVfoHz = snapshot.serverVfoByChannel[ch];
    channelState.hasServerVfoFrequency = !!snapshot.hasServerVfoByChannel[ch];
    channelState.vfoHz = snapshot.vfoByChannel[ch];
    channelState.hasVfoFrequency = !!snapshot.hasVfoByChannel[ch];
  }
  if (validIfChannel) {
    channelState.serverIfOffsetHz = snapshot.serverIfOffsetByChannel[ch];
    channelState.hasServerIfOffset = !!snapshot.hasServerIfOffsetByChannel[ch];
  }
  if (ch === 0) {
    if (snapshot.hasServerVfoFrequency) {
      channelState.serverVfoHz = snapshot.serverVfoHz;
      channelState.hasServerVfoFrequency = true;
    }
    if (snapshot.hasServerIfOffset) {
      channelState.serverIfOffsetHz = snapshot.serverIfOffsetHz;
      channelState.hasServerIfOffset = true;
    }
    if (snapshot.hasVfoFrequency) {
      channelState.vfoHz = snapshot.tunedHz;
      channelState.hasVfoFrequency = true;
    }
  }
}

function syncReceiverChannelStatesFromLegacy(snapshot) {
  if (!snapshot) return;
  ensureReceiverStateStructure(snapshot);
  for (let index = 0; index < snapshot.channels.length; index++) syncReceiverChannelStateFromLegacy(snapshot, index);
}

function updateReceiverChannelState(rxIndex, channelIndex, updateAction) {
  const rx = normalizeReceiverIndex(rxIndex);
  const ch = normalizeChannelIndex(channelIndex);
  if (rx < 0 || ch < 0) return false;
  const channelState = ensureReceiverChannelState(rx, ch);
  if (!channelState) return false;
  updateAction(channelState, rx === receiver() && ch === channel());
  return rx === receiver();
}

function setReceiverChannelStateValues(rxIndex, values) {
  const snapshot = ensureReceiverState(rxIndex);
  if (!snapshot || !values) return;
  ensureReceiverStateStructure(snapshot);
  for (let index = 0; index < snapshot.channels.length; index++) {
    const channelState = ensureReceiverChannelStateSnapshot(snapshot, index);
    Object.keys(values).forEach((key) => {
      channelState[key] = values[key];
    });
  }
}

function getReceiverChannelStateValue(channelIndex, key, fallback) {
  const channelState = getActiveChannelState(channelIndex);
  if (!channelState || !Object.prototype.hasOwnProperty.call(channelState, key)) return fallback;
  const value = channelState[key];
  if (value === "" || value === null || typeof value === "undefined") return fallback;
  return value;
}

function setReceiverChannelAudioMute(rxIndex, muted) {
  const snapshot = ensureReceiverState(rxIndex);
  if (!snapshot) return;
  ensureReceiverStateStructure(snapshot);
  for (let index = 0; index < snapshot.channels.length; index++) {
    const channelState = ensureReceiverChannelStateSnapshot(snapshot, index);
    channelState.muted = !!muted;
  }
}

function setReceiverChannelSqlState(rxIndex, key, value) {
  const snapshot = ensureReceiverState(rxIndex);
  if (!snapshot) return;
  ensureReceiverStateStructure(snapshot);
  for (let index = 0; index < snapshot.channels.length; index++) {
    const channelState = ensureReceiverChannelStateSnapshot(snapshot, index);
    channelState[key] = value;
  }
}

function resetCanonicalReceiverStates() {
  state.receivers = [createReceiverStateFromDefaults(), createReceiverStateFromDefaults()];
}

function saveReceiverState(rxIndex = receiver()) {
  const rx = normalizeReceiverIndex(rxIndex);
  if (rx < 0) return;
  const snapshot = ensureReceiverState(rx);
  if (!snapshot) return;
  RECEIVER_STATE_KEYS.forEach((key) => {
    snapshot[key] = cloneReceiverStateValue(state[key]);
  });
  syncReceiverChannelStatesFromLegacy(snapshot);
}

function getReceiverStateSnapshot(rxIndex) {
  return ensureReceiverState(rxIndex);
}

function updateStoredReceiverState(rxIndex, updateAction) {
  const rx = normalizeReceiverIndex(rxIndex);
  if (rx < 0) return false;
  const snapshot = ensureReceiverState(rx);
  if (!snapshot) return false;
  if (rx === receiver()) {
    updateAction(state, true);
    saveReceiverState(rx);
    return true;
  }
  updateAction(snapshot, false);
  syncReceiverChannelStatesFromLegacy(snapshot);
  return false;
}

function ensureReceiverAudioArrays(rxIndex) {
  const rx = Math.round(Number(rxIndex));
  if (!Number.isFinite(rx) || rx < 0) return false;
  while (state.rxMute.length <= rx) state.rxMute.push(false);
  while (state.rxAf.length <= rx) state.rxAf.push([100, 100]);
  while (state.rxBalance.length <= rx) state.rxBalance.push([0, 0]);
  while (state.sqlEnabled.length <= rx) state.sqlEnabled.push(false);
  while (state.sqlLevel.length <= rx) state.sqlLevel.push(-80);
  ensureReceiverState(rx);
  return true;
}

function resetReceiverAudioArrays() {
  state.rxMute = [false, false];
  state.rxAf = [[100, 100], [100, 100]];
  state.rxBalance = [[0, 0], [0, 0]];
  state.sqlEnabled = [false, false];
  state.sqlLevel = [-80, -80];
}

function getReceiverSnapshotFrequencyState(snapshot, channelIndex) {
  if (!snapshot) return { ddsHz: 0, vfoHz: 0, ifOffsetHz: 0, hasDds: false, hasVfo: false, hasIf: false };
  ensureReceiverStateStructure(snapshot);
  const ch = normalizeChannelIndex(channelIndex);
  const channelState = ensureReceiverChannelStateSnapshot(snapshot, ch < 0 ? 0 : ch);
  const validChannel = ch >= 0 && ch < snapshot.serverVfoByChannel.length;
  let hasDds = !!snapshot.hasServerDdsFrequency;
  let ddsHz = hasDds ? snapshot.serverDdsHz : 0;
  let hasIf = !!(channelState && channelState.hasServerIfOffset);
  let ifOffsetHz = hasIf ? channelState.serverIfOffsetHz : 0;
  if (!hasIf && validChannel && snapshot.hasServerIfOffsetByChannel[ch]) {
    hasIf = true;
    ifOffsetHz = snapshot.serverIfOffsetByChannel[ch];
  }
  if (!hasIf && ch === 0 && snapshot.hasServerIfOffset) {
    hasIf = true;
    ifOffsetHz = snapshot.serverIfOffsetHz;
  }
  let hasVfo = !!(channelState && channelState.hasServerVfoFrequency);
  let vfoHz = hasVfo ? channelState.serverVfoHz : 0;
  if (!hasVfo && validChannel && snapshot.hasServerVfoByChannel[ch]) {
    hasVfo = true;
    vfoHz = snapshot.serverVfoByChannel[ch];
  }
  if (!hasVfo && ch === 0 && snapshot.hasServerVfoFrequency) {
    hasVfo = true;
    vfoHz = snapshot.serverVfoHz;
  }
  if (!hasDds && hasVfo && hasIf) {
    ddsHz = Math.max(0, Math.round(vfoHz - ifOffsetHz));
    hasDds = true;
  }
  if (!hasVfo && ch === 0 && hasDds && hasIf) {
    vfoHz = Math.max(0, Math.round(ddsHz + ifOffsetHz));
    hasVfo = true;
  }
  if (snapshot.hasCtunState && snapshot.isCtunEnabled && hasDds && hasIf && (!hasVfo || ch === 0 && !snapshot.hasServerVfoByChannel[0])) {
    vfoHz = Math.max(0, Math.round(ddsHz + ifOffsetHz));
    hasVfo = true;
  }
  if (!hasVfo && ch === 0 && hasDds) {
    vfoHz = ddsHz;
    hasVfo = true;
  }
  if (!hasDds && hasVfo) {
    ddsHz = vfoHz;
    hasDds = true;
  }
  const modulation = String((channelState && channelState.currentModulation) || snapshot.currentModulation || "").toUpperCase();
  if (snapshot.hasCtunState && !snapshot.isCtunEnabled && ch === 0 && !isCwModulationMode(modulation)) {
    if (hasDds) {
      vfoHz = ddsHz;
      hasVfo = true;
    } else if (hasVfo) {
      ddsHz = vfoHz;
      hasDds = true;
    }
  }
  return { ddsHz, vfoHz, ifOffsetHz, hasDds, hasVfo, hasIf };
}

function getReceiverDisplayFrequencyState(rxIndex, channelIndex) {
  const rx = normalizeReceiverIndex(rxIndex);
  if (rx < 0) return { ddsHz: 0, vfoHz: 0, ifOffsetHz: 0, hasDds: false, hasVfo: false, hasIf: false };
  const selectedChannel = Number.isFinite(channelIndex) ? channelIndex : rx === 1 ? 0 : channel();
  return getReceiverSnapshotFrequencyState(ensureReceiverState(rx), selectedChannel);
}

function syncStoredReceiverLegacyFrequency(snapshot, channelIndex) {
  const frequencyState = getReceiverSnapshotFrequencyState(snapshot, channelIndex);
  const ch = normalizeChannelIndex(channelIndex);
  if (frequencyState.hasDds) {
    snapshot.centreHz = frequencyState.ddsHz;
    snapshot.hasDdsFrequency = true;
  }
  if (frequencyState.hasIf) {
    snapshot.ifOffsetHz = frequencyState.ifOffsetHz;
    snapshot.hasIfOffset = true;
  }
  const validChannel = ch >= 0 && ch < snapshot.vfoByChannel.length;
  if (validChannel && frequencyState.hasVfo) {
    snapshot.vfoByChannel[ch] = frequencyState.vfoHz;
    snapshot.hasVfoByChannel[ch] = true;
  }
  if (ch === 0 && frequencyState.hasVfo) {
    snapshot.tunedHz = frequencyState.vfoHz;
    snapshot.hasVfoFrequency = true;
  }
  syncReceiverChannelStateFromLegacy(snapshot, ch);
}

function applyReceiverStateSnapshot(snapshot) {
  if (!snapshot) return;
  ensureReceiverStateStructure(snapshot);
  RECEIVER_STATE_KEYS.forEach((key) => {
    if (Object.prototype.hasOwnProperty.call(snapshot, key)) {
      state[key] = cloneReceiverStateValue(snapshot[key]);
    }
  });
  state.overlayStateKey = "";
  state.overlayStateKeyB = "";
  state.overlayModeOptionsKey = "";
  state.overlayModeOptionsKeyB = "";
  state.overlayDspOptionsKey = "";
  state.overlayDspOptionsKeyB = "";
  state.overlayStepOptionsKey = "";
  state.overlayStepOptionsKeyB = "";
  state.overlayBandOptionsKey = "";
  state.overlayBandOptionsKeyB = "";
  state.overlayAgcOptionsKey = "";
  state.overlayAgcOptionsKeyB = "";
  state.overlayAudioOptionsKey = "";
  state.overlayAudioOptionsKeyB = "";
  clearRfFilterDragOverride();
  clearFrequencyDragOverride();
  state.overlayFrequencyEditChannel = -1;
  el.filterLow.value = String(state.filterLow);
  el.filterHigh.value = String(state.filterHigh);
  if (state.currentModulation) selectModeFromServer(state.currentModulation);
  const displayFrequencyHz = state.hasVfoFrequency ? state.tunedHz : state.hasDdsFrequency ? state.centreHz : state.serverVfoHz || state.serverDdsHz || 0;
  if (displayFrequencyHz > 0) el.frequency.value = String(Math.round(displayFrequencyHz));
  updateRadioControlButtons();
  updateRfTitle();
  updateBandButtons();
  refreshFilterPresetControls();
}

function restoreReceiverState(rxIndex) {
  const rx = normalizeReceiverIndex(rxIndex);
  const snapshot = rx >= 0 ? ensureReceiverState(rx) : null;
  if (snapshot) {
    applyReceiverStateSnapshot(snapshot);
    return true;
  }
  clearReceiverState();
  return false;
}

function updateReceiverButtons() {
  const rx = receiver();
  if (el.rx1Button) el.rx1Button.classList.toggle("active", rx === 0);
  if (el.rx2Button) el.rx2Button.classList.toggle("active", rx === 1);
}

function setReceiverValue(rx) {
  const clamped = Math.max(0, Math.round(Number(rx) || 0));
  el.receiver.value = String(clamped);
  el.channel.value = "0";
  updateReceiverButtons();
  return clamped;
}

function switchReceiver(rx) {
  const nextRx = Math.max(0, Math.round(Number(rx) || 0));
  const previousRx = receiver();
  if (nextRx === previousRx) {
    updateReceiverButtons();
    return;
  }

  disarmBrowserVox(); // MW0LGE(ai)
  finishTxRequest();
  saveReceiverState(previousRx);

  if (!state.authenticated || !state.connected || !state.socket || state.socket.readyState !== WebSocket.OPEN) {
    setReceiverValue(nextRx);
    restoreReceiverState(nextRx);
    persistSettings();
    syncRfControlsToCSharp();
    scheduleRender(RENDER_DIRTY_ALL);
    return;
  }

  if (canUsePermission("view_status")) sendTciCommand("RX_SENSORS_ENABLE_EX", [previousRx, 0, false, RX_SENSOR_UPDATE_INTERVAL_MS]);
  stopRf(false);
  if (canUsePermission("listen_rx_audio") && el.codec.value !== "off") sendTciCommand("AUDIO_STOP", previousRx);
  if (state.audioOut) state.audioOut.clear();
  clearCoalescedCommands();
  resetStreamDiagnostics("all");
  setReceiverValue(nextRx);
  restoreReceiverState(nextRx);
  state.rfActive = false;
  state.activeRfMode = "Off";
  configureInitialStreams();
  persistSettings();
  scheduleRender(RENDER_DIRTY_ALL);
}


function resetRfAveragingState() {
  state.rfAverageBuffer = null;
}

function getSelectedRfAverageFrameCount() {
  if (!el.rfAverage || el.rfAverage.value === "Off") return 1;
  return clamp(intValue(el.rfAverage, 1), 1, 32);
}

function applyRfAveraging(spectrum) {
  if (!spectrum || !spectrum.length) {
    state.rfAverageBuffer = null;
    return new Float32Array(0);
  }
  const frameCount = getSelectedRfAverageFrameCount();
  if (frameCount <= 1) {
    state.rfAverageBuffer = null;
    return spectrum;
  }
  if (!state.rfAverageBuffer || state.rfAverageBuffer.length !== spectrum.length) {
    state.rfAverageBuffer = new Float32Array(spectrum);
    return state.rfAverageBuffer;
  }
  const alpha = 1 / frameCount;
  for (let index = 0; index < spectrum.length; index++) {
    state.rfAverageBuffer[index] += (spectrum[index] - state.rfAverageBuffer[index]) * alpha;
  }
  return state.rfAverageBuffer;
}
