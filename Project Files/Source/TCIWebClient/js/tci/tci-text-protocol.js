/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

"use strict";

function handleText(text) {
  let start = 0;
  while (start < text.length) {
    let end = text.indexOf(";", start);
    if (end < 0) end = text.length;
    const part = text.slice(start, end).trim();
    start = end + 1;
    if (!part) continue;
    if (part.toLowerCase() === "rt") {
      updateRoundTripTime();
      continue;
    }
    const colon = part.indexOf(":");
    const command = colon >= 0 ? part.slice(0, colon).trim().toUpperCase() : part.toUpperCase();
    const args = colon >= 0 ? part.slice(colon + 1).trim() : "";
    if (handleAuthenticationCommand(command, args)) continue;
    handleCommand(command, args);
  }
}

function handleCommand(command, args) {
  if (dispatchTciCommand(command, args)) return;
  if (!command.startsWith("AUDIO_") && !command.startsWith("DISPLAY_")) {
    log(`${command}${args ? ":" + args : ""};`);
  }
}

function handleAudioSamplerate(command, args) {
  state.lastAudioRate = Number.parseInt(args, 10) || state.lastAudioRate;
}

function handleAudioCodec(command, args) {
  state.opusDecoderStatus = `codec ${args || el.codec.value}`;
}

function handleAudioStreamSampleType(command, args) {
  state.opusDecoderStatus = `type ${args || "-"}`;
}

function handleAudioOpusSetting(command, args) {
  state.opusDecoderStatus = `${command.replace("AUDIO_OPUS_", "").toLowerCase()} ${args || "-"}`;
}

function handleIqSamplerate(command, args) {
  state.lastIqRate = Number.parseInt(args, 10) || state.lastIqRate;
}

function parseDisplayDbmRange(args, fromStart = false) {
  if (fromStart && canUsePermission("change_display")) return;
  const p = args.split(",");
  const rxIndex = Number.parseInt(p[0], 10);
  const minDb = Number.parseFloat(p[fromStart ? 9 : 1]);
  const maxDb = Number.parseFloat(p[fromStart ? 10 : 2]);
  if (Number.isFinite(rxIndex) && Number.isFinite(minDb) && Number.isFinite(maxDb)) {
    updateStoredReceiverState(rxIndex, (target, isActive) => {
      if (isActive) {
        if (fromStart || !shouldIgnoreDisplayDbmEcho(minDb, maxDb)) applyDisplayDbmRangeFromServerOrLocal(minDb, maxDb);
      } else {
        const normalized = normalizeDisplayDbmRange(minDb, maxDb);
        target.activeDisplayMinDbm = normalized.minDb;
        target.activeDisplayMaxDbm = normalized.maxDb;
      }
    });
  }
}

function parseDds(args) {
  const p = args.split(",");
  const rxIndex = Number.parseInt(p[0], 10);
  const frequency = Number.parseInt(p[1], 10);
  if (!Number.isFinite(rxIndex) || !Number.isFinite(frequency)) return;
  const clamped = Math.max(0, Math.round(frequency));
  const active = updateStoredReceiverState(rxIndex, (target, isActive) => {
    target.serverDdsHz = clamped;
    target.hasServerDdsFrequency = true;
    target.centreHz = clamped;
    target.hasDdsFrequency = true;
    if (isActive) {
      if (isPendingDisplayRecenterFrequency(frequency)) clearPendingDisplayRecenter(frequency);
      syncLegacyFrequencyStateFromServer(channel());
    } else {
      syncStoredReceiverLegacyFrequency(target, 0);
    }
  });
  if (rxIndex === 1) {
    syncRx2LegacyFrequencyFromReceiverState();
  }
  if (active || rxIndex === 1) scheduleRender(RENDER_DIRTY_RF);
}

function normalizeReceiverVfoChannel(rxIndex, channelIndex) {
  if (rxIndex === 1) return 0;
  return Number.isFinite(channelIndex) ? channelIndex : 0;
}

function parseVfo(args) {
  const p = args.split(",");
  const rxIndex = Number.parseInt(p[0], 10);
  const rawChannelIndex = p.length > 2 ? Number.parseInt(p[1], 10) : 0;
  const channelIndex = normalizeReceiverVfoChannel(rxIndex, rawChannelIndex);
  const frequency = Number.parseInt(p.length > 2 ? p[2] : p[1], 10);
  if (!Number.isFinite(rxIndex) || !Number.isFinite(frequency)) return;
  const clamped = Math.max(0, Math.round(frequency));
  const active = updateStoredReceiverState(rxIndex, (target, isActive) => {
    const validChannel = Number.isFinite(channelIndex) && channelIndex >= 0 && channelIndex < target.serverVfoByChannel.length;
    if (validChannel) {
      target.serverVfoByChannel[channelIndex] = clamped;
      target.hasServerVfoByChannel[channelIndex] = true;
    }
    if (channelIndex === 0) {
      target.serverVfoHz = clamped;
      target.hasServerVfoFrequency = true;
    }
    if (isActive) syncLegacyFrequencyStateFromServer(channelIndex);
    else syncStoredReceiverLegacyFrequency(target, channelIndex);
  });
  if (rxIndex === 1) {
    syncRx2LegacyFrequencyFromReceiverState();
  }
  if (active || rxIndex === 1) {
    if (active && isDdsFrequencyDragActiveForChannel(channelIndex)) scheduleRender(RENDER_DIRTY_RF | RENDER_DIRTY_OVERLAY | RENDER_DIRTY_READOUTS);
    else scheduleRender(RENDER_DIRTY_AUDIO);
  }
}

function parseIf(args) {
  const p = args.split(",");
  const rxIndex = Number.parseInt(p[0], 10);
  const rawChannelIndex = p.length > 2 ? Number.parseInt(p[1], 10) : 0;
  const channelIndex = normalizeReceiverVfoChannel(rxIndex, rawChannelIndex);
  const offset = Number.parseInt(p.length > 2 ? p[2] : p[1], 10);
  if (!Number.isFinite(rxIndex) || !Number.isFinite(offset)) return;
  const rounded = Math.round(offset);
  const active = updateStoredReceiverState(rxIndex, (target, isActive) => {
    ensureReceiverStateStructure(target);
    const validChannel = Number.isFinite(channelIndex) && channelIndex >= 0 && channelIndex < target.serverIfOffsetByChannel.length;
    if (validChannel) {
      target.serverIfOffsetByChannel[channelIndex] = rounded;
      target.hasServerIfOffsetByChannel[channelIndex] = true;
      const channelState = ensureReceiverChannelStateSnapshot(target, channelIndex);
      if (channelState) {
        channelState.serverIfOffsetHz = rounded;
        channelState.hasServerIfOffset = true;
      }
    }
    if ((isActive && channelIndex === channel()) || (!isActive && channelIndex === 0)) {
      target.serverIfOffsetHz = rounded;
      target.hasServerIfOffset = true;
    }
    if (isActive) syncLegacyFrequencyStateFromServer(channelIndex);
    else syncStoredReceiverLegacyFrequency(target, channelIndex);
  });
  if (rxIndex === 1) {
    syncRx2LegacyFrequencyFromReceiverState();
  }
  if (active || rxIndex === 1) scheduleRender();
}

function alignActiveVfoToCurrentDds() {
  const frequencyState = getServerDisplayFrequencyState(channel());
  if (!frequencyState.hasDds || frequencyState.ddsHz <= 0) return false;
  syncLegacyFrequencyStateFromServer(channel());
  el.frequency.value = String(frequencyState.vfoHz || frequencyState.ddsHz);
  return true;
}

function syncRx2LegacyFrequencyFromReceiverState() {
  const frequencyState = getReceiverDisplayFrequencyState(1, 0);
  state.rx2CentreHz = frequencyState.ddsHz;
  state.rx2TunedHz = frequencyState.vfoHz;
  state.rx2IfOffsetHz = frequencyState.ifOffsetHz;
  state.hasRx2DdsFrequency = frequencyState.hasDds;
  state.hasRx2VfoFrequency = frequencyState.hasVfo;
  state.hasRx2IfOffset = frequencyState.hasIf;
}

function getRadioModelMaxPowerWatts(deviceName) {
  const key = String(deviceName || "").trim().toUpperCase().replace(/[\s-]+/g, "_");
  const watts = RADIO_MODEL_POWER_WATTS[key];
  return Number.isFinite(watts) && watts > 0 ? watts : DEFAULT_TX_POWER_MAX_WATTS;
}

function parseDevice(args) {
  const deviceName = String(args || "").split(",")[0].trim();
  if (!deviceName) return;
  state.deviceName = deviceName;
  state.radioModelMaxPowerWatts = getRadioModelMaxPowerWatts(deviceName);
  scheduleRender(RENDER_DIRTY_READOUTS);
}

function parseTxSensors(args) {
  if (!isSensorsSmeterEnabled()) return;
  const p = args.split(",").map((part) => part.trim());
  if (p.length < 5) return;
  const rxIndex = Number.parseInt(p[0], 10);
  const micDbm = Number.parseFloat(p[1]);
  const rmsWatts = Number.parseFloat(p[2]);
  const peakWatts = Number.parseFloat(p[3]);
  const swr = Number.parseFloat(p[4]);
  if (!Number.isFinite(rxIndex)) return;
  const now = performance.now();
  const active = updateStoredReceiverState(rxIndex, (target) => {
    target.hasTxSensors = Number.isFinite(rmsWatts) || Number.isFinite(peakWatts) || Number.isFinite(swr);
    if (Number.isFinite(micDbm)) target.txSensorsMicDbm = micDbm;
    if (Number.isFinite(rmsWatts)) target.txSensorsRmsWatts = Math.max(0, rmsWatts);
    if (Number.isFinite(peakWatts)) target.txSensorsPeakWatts = Math.max(0, peakWatts);
    if (Number.isFinite(swr)) target.txSensorsSwr = Math.max(0, swr);
    target.txSensorsLastAt = now;
  });
  if (active || rxIndex === getSideMeterTxReceiverIndex()) scheduleRender(RENDER_DIRTY_READOUTS);
}

// Thetis reports the end on the current TX VFO, which may differ from the start.
function txStatusReceiver(rx, enabled, key) {
  if (enabled || !state.radioReady) return rx;
  const other = rx === 0 ? 1 : 0;
  const previous = state.receivers[other];
  if (!previous || !previous[key]) return rx;
  const release = state.txRelease;
  if (release && release.rx === other && release.stopRx === rx) return other;
  return state.hasTxRouting && rx === state.txReceiverIndex && state.previousTxReceiver === other ? other : rx;
}

function parseTrx(args) {
  const p = args.split(",");
  const rx = Number.parseInt(p[0], 10);
  if (!Number.isFinite(rx) || p.length <= 1) return;
  const txActive = /^true$/i.test(p[1]);
  const rxIndex = txStatusReceiver(rx, txActive, "txActive");
  if (txActive && state.hasTxRouting && rxIndex !== state.txReceiverIndex) {
    const routed = state.receivers[state.txReceiverIndex];
    if (routed && routed.txActive) return;
  }
  const wasTxDbmBank = rxIndex === receiver() ? isTxDisplayDbmBankActive() : false;
  let txStateChanged = false;
  const active = updateStoredReceiverState(rxIndex, (target, isActive) => {
    txStateChanged = target.txActive !== txActive;
    // When joining during MOX, Thetis disables both receivers and later re-enables only the other one.
    if (txActive && !target.txActive && state.radioReady) target.txDisabledAtStartup = false;
    if (!txActive && target.txDisabledAtStartup) {
      if (target.txActive && (rxIndex === 0 || state.rx2Enabled)) target.txEnabled = true;
      target.txDisabledAtStartup = false;
    }
    target.txActive = txActive;
    if (txActive) {
      target.hasNoiseFloorDbm = false;
      target.noiseFloorDbm = 0;
      target.noiseFloorInvalid = false;
    }
    if (isActive) updateRfTitle();
  });
  if (txStateChanged && txActive) {
    state.previousTxReceiver = state.hasTxRouting && rx !== state.txReceiverIndex ? rx : -1;
    if (state.txInhibitedReceiver === rx) state.txInhibitedReceiver = -1;
    if (!state.radioReady && state.rx2Enabled && state.receivers[rx].txDisabledAtStartup) state.txInhibitedReceiver = 1 - rx;
  }
  if (txStateChanged && !txActive) {
    const release = state.txRelease;
    if (release && release.command !== "TRX" && release.rx === rxIndex && !release.confirmed) clearTxRelease();
    state.rx2AwaitingTxEnable = false;
    // MOX inhibited the other receiver. Thetis re-enables only the receiver opposite the final route.
    if (rx !== rxIndex && state.txInhibitedReceiver === rx && (rx === 0 || state.rx2Enabled)) {
      updateStoredReceiverState(rx, (target) => { target.txEnabled = true; });
    }
    state.txInhibitedReceiver = -1;
  }
  updateTxRequest("TRX", rxIndex, txActive);
  updateRadioControlButtons();
  if (active && txStateChanged) beginAudioTransitionGrace();
  if (active && wasTxDbmBank !== isTxDisplayDbmBankActive()) {
    beginRfDisplayRangeTransition();
    sendDbmRangeForCurrentRxTxMode(true);
  }
  if (active) scheduleRender();
}

function parseReceiveOnly(args) {
  state.receiveOnly = /^true$/i.test(args.trim());
  if (state.receiveOnly) {
    finishTxRequest();
    stopTxAudioCapture();
  }
  updateRadioControlButtons();
}

function parseTxEnable(args) {
  const p = args.split(",");
  const rxIndex = Number.parseInt(p[0], 10);
  if (!Number.isFinite(rxIndex) || p.length <= 1) return;
  const txEnabled = /^true$/i.test(p[1]);
  const active = updateStoredReceiverState(rxIndex, (target) => {
    // Thetis inhibits the opposite receiver on MOX, including transmissions started elsewhere.
    if (state.txInhibitedReceiver === rxIndex) state.txInhibitedReceiver = -1;
    const joiningTx = rxIndex === 1 && state.rx2AwaitingTxEnable;
    if (rxIndex === 1) state.rx2AwaitingTxEnable = false;
    if (!txEnabled && (target.txEnabled || joiningTx) && state.radioReady && (rxIndex === 0 || state.rx2Enabled)) {
      state.txInhibitedReceiver = rxIndex;
    }
    target.txEnabled = txEnabled;
    target.txDisabledAtStartup = !state.radioReady && !txEnabled;
  });
  if (active) {
    if (!txEnabled && state.txRequest) finishTxRequest(state.txRequest.command !== "TRX" || state.txRequest.confirmed);
    updateRadioControlButtons();
    scheduleRender();
  }
}

function updateTxRouting(rx2Enabled, txOnVfoB) {
  const txOnSub = rx2Enabled && !txOnVfoB && state.receivers[0].splitEnabled;
  const txChannelIndex = txOnSub || (txOnVfoB && !rx2Enabled) ? 1 : 0;
  if (state.hasTxRouting && state.rx2Enabled === rx2Enabled && state.txOnVfoB === txOnVfoB &&
      state.txChannelIndex === txChannelIndex) return;
  const previousRx = state.txReceiverIndex;
  const previousChannel = state.txChannelIndex;
  const previousTxOnVfoB = state.txOnVfoB;
  state.rx2Enabled = rx2Enabled;
  state.txOnVfoB = txOnVfoB;
  state.txReceiverIndex = txOnVfoB && rx2Enabled ? 1 : 0;
  state.txChannelIndex = txChannelIndex;
  const previous = state.receivers[previousRx];
  if (previousRx !== state.txReceiverIndex && previous && (previous.txActive || previous.tuneEnabled || previous.twoToneEnabled)) {
    state.previousTxReceiver = previousRx;
  }
  state.hasTxRouting = true;
  if (previousRx !== state.txReceiverIndex || previousChannel !== state.txChannelIndex || previousTxOnVfoB !== txOnVfoB) {
    const request = state.txRequest;
    // End voice TX on a route change. Never move live microphone audio to another VFO.
    if (request && request.command === "TRX" && (!request.sent || request.rx === previousRx)) {
      request.pttRx = state.txReceiverIndex;
      finishTxRequest();
    }
    const release = state.txRelease;
    if (release) {
      if (release.command === "TRX") release.pttRx = state.txReceiverIndex;
      if (release.confirmed && release.stopRx !== state.txReceiverIndex) sendTxRelease(release);
    }
  }
  updateRadioControlButtons();
}

function parseVfoTx(args) {
  const p = args.split(",").map((part) => part.trim());
  if (!/^[01]$/.test(p[0]) || !/^true$/i.test(p[1])) return;
  updateTxRouting(state.rx2Enabled, p[0] === "1");
  scheduleRender();
}

function parseTxFrequency(args, isExtended) {
  const p = args.split(",").map((part) => part.trim());
  const frequency = Number.parseInt(p[0], 10);
  if (!Number.isFinite(frequency)) return;
  state.txFrequencyHz = frequency;
  state.hasTxFrequency = frequency > 0;
  if (isExtended && p.length >= 4) {
    const rx2Enabled = /^true$/i.test(p[2] || "");
    const txOnVfoB = /^true$/i.test(p[3] || "");
    updateTxRouting(rx2Enabled, txOnVfoB);
  }
  scheduleRender();
}

function setRx2Enabled(enabled) {
  if (state.hasTxRouting) updateTxRouting(enabled, state.txOnVfoB);
  else state.rx2Enabled = enabled;
  scheduleRender();
}

function parseRxEnable(args) {
  const p = args.split(",").map((part) => part.trim());
  if (p[0] !== "1") return;
  setRx2Enabled(/^true$/i.test(p[p.length - 1]));
  // Thetis follows RX_ENABLE with TX_ENABLE:false when RX2 joins an active transmission.
  state.rx2AwaitingTxEnable = state.radioReady && state.rx2Enabled && state.receivers[0].txActive;
}

function parseRxChannelEnable(args) {
  const p = args.split(",").map((part) => part.trim());
  if (p[0] === "1" && p[1] === "0") setRx2Enabled(/^true$/i.test(p[p.length - 1]));
}

function parseTxFilter(args) {
  const p = args.split(",");
  const low = Number.parseInt(p[0], 10);
  const high = Number.parseInt(p[1], 10);
  if (!Number.isFinite(low) || !Number.isFinite(high)) return;
  state.txFilterLow = low;
  state.txFilterHigh = high;
  scheduleRender();
}

function parseCwPitch(args) {
  const values = String(args || "")
    .split(",")
    .map((part) => Number.parseFloat(part.trim()))
    .filter((value) => Number.isFinite(value) && value > 0);
  if (!values.length) return;
  const pitch = Math.round(values[values.length - 1]);
  if (pitch <= 0 || state.cwPitchHz === pitch) return;
  state.cwPitchHz = pitch;
  scheduleRender(RENDER_DIRTY_RF | RENDER_DIRTY_OVERLAY | RENDER_DIRTY_READOUTS);
}

function parseModulationsList(args) {
  const modes = args.split(",").map((part) => part.trim().toUpperCase()).filter(Boolean);
  if (!modes.length) return;
  const selected = state.currentModulation || String(el.mode.value || "").toUpperCase();
  setModeOptions(modes, selected);
}

function setModeOptions(modes, selectedMode) {
  const uniqueModes = [];
  const seen = new Set();
  for (const mode of modes) {
    if (!mode || seen.has(mode)) continue;
    seen.add(mode);
    uniqueModes.push(mode);
  }
  if (selectedMode && !seen.has(selectedMode)) uniqueModes.push(selectedMode);
  el.mode.innerHTML = "";
  for (const mode of uniqueModes) {
    const option = document.createElement("option");
    option.value = mode;
    option.textContent = mode;
    el.mode.appendChild(option);
  }
  if (selectedMode) el.mode.value = selectedMode;
  syncRfOverlayModeOptions();
}

function selectModeFromServer(mode) {
  const normalizedMode = String(mode || "").trim().toUpperCase();
  if (!normalizedMode) return false;
  state.currentModulation = normalizedMode;
  let found = false;
  for (const option of el.mode.options) {
    if (String(option.value || option.textContent).toUpperCase() === normalizedMode) {
      el.mode.value = option.value;
      found = true;
      break;
    }
  }
  if (!found) {
    const option = document.createElement("option");
    option.value = normalizedMode;
    option.textContent = normalizedMode;
    el.mode.appendChild(option);
    el.mode.value = normalizedMode;
  }
  syncRfOverlayModeOptions();
  refreshFilterPresetControls();
  return true;
}

function parseModulation(args) {
  const p = args.split(",").map((part) => part.trim()).filter(Boolean);
  if (!p.length) return;
  let rxIndex = receiver();
  let mode = "";
  if (p.length >= 2) {
    rxIndex = Number.parseInt(p[0], 10);
    mode = p[1];
  } else {
    mode = p[0];
  }
  if (!Number.isFinite(rxIndex)) return;
  const normalizedMode = String(mode || "").trim().toUpperCase();
  if (!normalizedMode) return;
  let sidebandChanged = false;
  const activeChannel = channel();
  const active = updateStoredReceiverState(rxIndex, (target, isActive) => {
    if (isActive) {
      const previousMode = getReceiverChannelStateValue(activeChannel, "currentModulation", state.currentModulation || target.currentModulation || "");
      sidebandChanged = clearFrequencyDragOverrideForCwSidebandChange(previousMode, normalizedMode, activeChannel);
    }
    target.currentModulation = normalizedMode;
    if (isActive) selectModeFromServer(normalizedMode);
  });
  setReceiverChannelStateValues(rxIndex, { currentModulation: normalizedMode });
  if (active) {
    const refreshCwFrequency = sidebandChanged || state.hasCtunState && !state.isCtunEnabled && isCwModulationMode(normalizedMode);
    requestCwSidebandFrequencyRefresh(refreshCwFrequency, activeChannel);
    scheduleRender();
  }
}

function parseSplitEnable(args) {
  const p = args.split(",").map((part) => part.trim());
  const rxIndex = Number.parseInt(p[0], 10);
  if (!Number.isFinite(rxIndex)) return;
  const value = /^true$/i.test(p[1] || "");
  const active = updateStoredReceiverState(rxIndex, (target) => {
    target.splitEnabled = value;
  });
  if (rxIndex === 0 && state.hasTxRouting && state.rx2Enabled) updateTxRouting(state.rx2Enabled, state.txOnVfoB);
  if (active) scheduleRender();
}

function parseRitEnable(args) {
  const p = args.split(",").map((part) => part.trim());
  const rxIndex = Number.parseInt(p[0], 10);
  if (!Number.isFinite(rxIndex)) return;
  const value = /^true$/i.test(p[1] || "");
  const active = updateStoredReceiverState(rxIndex, (target) => {
    target.ritEnabled = value;
  });
  if (active) scheduleRender();
}

function parseXitEnable(args) {
  const p = args.split(",").map((part) => part.trim());
  const rxIndex = Number.parseInt(p[0], 10);
  if (!Number.isFinite(rxIndex)) return;
  const value = /^true$/i.test(p[1] || "");
  const active = updateStoredReceiverState(rxIndex, (target) => {
    target.xitEnabled = value;
  });
  if (active) scheduleRender();
}

function parseRitOffset(args) {
  const p = args.split(",").map((part) => part.trim());
  const rxIndex = Number.parseInt(p[0], 10);
  const offset = Number.parseInt(p[1], 10);
  if (!Number.isFinite(rxIndex) || !Number.isFinite(offset)) return;
  const active = updateStoredReceiverState(rxIndex, (target) => {
    target.ritOffsetHz = offset;
  });
  if (active) scheduleRender();
}

function parseXitOffset(args) {
  const p = args.split(",").map((part) => part.trim());
  const rxIndex = Number.parseInt(p[0], 10);
  const offset = Number.parseInt(p[1], 10);
  if (!Number.isFinite(rxIndex) || !Number.isFinite(offset)) return;
  const active = updateStoredReceiverState(rxIndex, (target) => {
    target.xitOffsetHz = offset;
  });
  if (active) scheduleRender();
}

function parseLock(args) {
  const p = args.split(",").map((part) => part.trim());
  const rxIndex = Number.parseInt(p[0], 10);
  if (!Number.isFinite(rxIndex)) return;
  const value = /^true$/i.test(p[p.length - 1] || "");
  const active = updateStoredReceiverState(rxIndex, (target) => {
    target.vfoLocked = value;
  });
  if (active) scheduleRender();
}

function parseVfoLock(args) {
  const p = args.split(",").map((part) => part.trim());
  const rxIndex = Number.parseInt(p[0], 10);
  const rawChannelIndex = p.length >= 3 ? Number.parseInt(p[1], 10) : 0;
  const channelIndex = normalizeReceiverVfoChannel(rxIndex, rawChannelIndex);
  if (!Number.isFinite(rxIndex)) return;
  if (p.length >= 3 && rxIndex === receiver() && channelIndex !== channel()) return;
  const value = /^true$/i.test(p[p.length - 1] || "");
  const active = updateStoredReceiverState(rxIndex, (target) => {
    target.vfoLocked = value;
  });
  if (active) scheduleRender();
}

function parseTune(args) {
  const p = args.split(",").map((part) => part.trim());
  const rx = Number.parseInt(p[0], 10);
  if (!Number.isFinite(rx)) return;
  const value = /^true$/i.test(p[1] || "");
  const rxIndex = txStatusReceiver(rx, value, "tuneEnabled");
  const wasTxDbmBank = rxIndex === receiver() ? isTxDisplayDbmBankActive() : false;
  const active = updateStoredReceiverState(rxIndex, (target) => {
    target.tuneEnabled = value;
  });
  updateTxRequest("TUNE", rxIndex, value, rx);
  updateRadioControlButtons();
  if (active && wasTxDbmBank !== isTxDisplayDbmBankActive()) {
    beginRfDisplayRangeTransition();
    sendDbmRangeForCurrentRxTxMode(true);
  }
  if (active) scheduleRender();
}

function parseTxDriveValue(args, key, hasKey) {
  const p = args.split(",").map((part) => part.trim());
  let rxIndex = Number.parseInt(p[0], 10);
  let valueIndex = 1;
  if (!Number.isFinite(rxIndex) || p.length === 1) {
    rxIndex = receiver();
    valueIndex = 0;
  }
  const rawValue = Number.parseFloat(p[valueIndex]);
  if (!Number.isFinite(rawValue)) return;
  const value = clamp(Math.round(rawValue), 0, 100);
  if (shouldIgnoreLocalControlEcho(getTxControlDriveHoldoffKey(key, rxIndex), value, 0)) return;
  const active = updateStoredReceiverState(rxIndex, (target, isActive) => {
    target[key] = value;
    target[hasKey] = true;
    if (isActive) updateRadioControlButtons();
  });
  if (active) scheduleRender(RENDER_DIRTY_READOUTS);
}

function parseDrive(args) {
  parseTxDriveValue(args, "txDrive", "hasTxDrive");
}

function parseTuneDrive(args) {
  parseTxDriveValue(args, "txTuneDrive", "hasTxTuneDrive");
}

function parseFeatureEnable(args, key) {
  const p = args.split(",").map((part) => part.trim());
  const rxIndex = Number.parseInt(p[0], 10);
  if (!Number.isFinite(rxIndex)) return;
  const value = /^true$/i.test(p[1] || "");
  const active = updateStoredReceiverState(rxIndex, (target) => {
    target[key] = value;
  });
  if (active) scheduleRender();
}

function parseNbEnable(args, isExtended) {
  const p = args.split(",").map((part) => part.trim());
  const rxIndex = Number.parseInt(p[0], 10);
  if (!Number.isFinite(rxIndex)) return;
  const enabled = /^true$/i.test(p[1] || "");
  const selection = isExtended && p.length >= 3 ? Number.parseInt(p[2], 10) : NaN;
  const active = updateStoredReceiverState(rxIndex, (target) => {
    target.nbEnabled = enabled;
    if (isExtended && Number.isFinite(selection)) target.nbMode = selection;
    else if (!target.nbEnabled) target.nbMode = 0;
    else if (target.nbMode <= 0) target.nbMode = 1;
  });
  if (active) scheduleRender();
}

function parseNrEnable(args, isExtended) {
  const p = args.split(",").map((part) => part.trim());
  const rxIndex = Number.parseInt(p[0], 10);
  if (!Number.isFinite(rxIndex)) return;
  const enabled = /^true$/i.test(p[1] || "");
  const selection = isExtended && p.length >= 3 ? Number.parseInt(p[2], 10) : NaN;
  const active = updateStoredReceiverState(rxIndex, (target) => {
    target.nrEnabled = enabled;
    if (!enabled) target.nrMode = 0;
    else if (Number.isFinite(selection)) target.nrMode = selection >= 1 && selection <= 3 ? selection : 0;
    else if (target.nrMode <= 0) target.nrMode = 1;
  });
  if (active) scheduleRender();
}

function parseAgcMode(args) {
  const p = args.split(",").map((part) => part.trim()).filter(Boolean);
  if (!p.length) return;
  const rxIndex = p.length >= 2 ? Number.parseInt(p[0], 10) : receiver();
  const mode = p.length >= 2 ? p[1] : p[0];
  if (!Number.isFinite(rxIndex)) return;
  const agcMode = String(mode || "").toUpperCase();
  const active = updateStoredReceiverState(rxIndex, (target) => {
    target.agcMode = agcMode;
  });
  setReceiverChannelStateValues(rxIndex, { agcMode });
  if (active) scheduleRender();
}

function parseAgcGain(args) {
  const p = args.split(",").map((part) => part.trim()).filter(Boolean);
  const rx = p.length >= 2 ? Number.parseInt(p[0], 10) : receiver();
  if (!Number.isFinite(rx)) return;
  const gain = Number.parseInt(p.length >= 2 ? p[1] : p[0], 10);
  if (!Number.isFinite(gain)) return;
  const clampedGain = clamp(gain, -20, 120);
  if (shouldIgnoreLocalControlEcho(`agc_gain_${rx}`, clampedGain, 0)) return;
  const active = updateStoredReceiverState(rx, (target) => {
    target.agcGain = clampedGain;
  });
  setReceiverChannelStateValues(rx, { agcGain: clampedGain });
  if (active) scheduleRender();
}

function parseAgcAuto(args) {
  const p = args.split(",").map((part) => part.trim()).filter(Boolean);
  if (!p.length) return;
  const rxIndex = p.length >= 2 ? Number.parseInt(p[0], 10) : receiver();
  if (!Number.isFinite(rxIndex)) return;
  const value = /^true$/i.test(p.length >= 2 ? p[1] : p[0]);
  const active = updateStoredReceiverState(rxIndex, (target) => {
    target.agcAuto = value;
  });
  setReceiverChannelStateValues(rxIndex, { agcAuto: value });
  if (active) scheduleRender();
}

function dbToAudioPercent(db) {
  const value = Number.parseFloat(db);
  if (!Number.isFinite(value) || value <= -60) return 0;
  if (value >= 0) return 100;
  return clamp(Math.round(Math.pow(10, value / 20) * 100), 0, 100);
}

function audioPercentToDb(percent) {
  const value = clamp(Number.parseInt(percent, 10), 0, 100);
  if (value <= 0) return -60;
  if (value >= 100) return 0;
  return 20 * Math.log10(value / 100);
}

function getTxControlDriveHoldoffKey(stateKey, rxIndex) {
  return `${stateKey}_${rxIndex}`;
}

function setLocalControlHoldoff(key, value, durationMs = 900) {
  state.localControlHoldoffs[key] = {
    value,
    untilAt: performance.now() + durationMs
  };
}

function shouldIgnoreLocalControlEcho(key, value, tolerance = 0) {
  const holdoff = state.localControlHoldoffs[key];
  if (!holdoff) return false;
  if (performance.now() > holdoff.untilAt) {
    delete state.localControlHoldoffs[key];
    return false;
  }
  const heldValue = Number(holdoff.value);
  const nextValue = Number(value);
  if (Number.isFinite(heldValue) && Number.isFinite(nextValue) && Math.abs(heldValue - nextValue) <= tolerance) {
    delete state.localControlHoldoffs[key];
    return false;
  }
  return true;
}

function parseGlobalMute(args) {
  const muted = /^true$/i.test(String(args || "").trim());
  state.rxMute[0] = muted;
  state.rxMute[1] = muted;
  setReceiverChannelAudioMute(0, muted);
  setReceiverChannelAudioMute(1, muted);
  scheduleRender();
}

function parseRxMute(args) {
  const p = args.split(",").map((part) => part.trim()).filter(Boolean);
  if (p.length < 2) return;
  const rx = Number.parseInt(p[0], 10);
  if (!ensureReceiverAudioArrays(rx)) return;
  state.rxMute[rx] = /^true$/i.test(p[1]);
  setReceiverChannelAudioMute(rx, state.rxMute[rx]);
  scheduleRender();
}

function parseRxVolume(args) {
  const p = args.split(",").map((part) => part.trim()).filter(Boolean);
  if (p.length < 3) return;
  const rx = Number.parseInt(p[0], 10);
  const chan = Number.parseInt(p[1], 10);
  if (!ensureReceiverAudioArrays(rx) || !Number.isFinite(chan) || chan < 0 || chan > 1) return;
  const af = dbToAudioPercent(p[2]);
  if (shouldIgnoreLocalControlEcho(`rx_volume_${rx}_${chan}`, af, 1)) return;
  state.rxAf[rx][chan] = af;
  updateReceiverChannelState(rx, chan, (channelState) => {
    channelState.af = af;
  });
  scheduleRender();
}

function parseRxBalance(args) {
  const p = args.split(",").map((part) => part.trim()).filter(Boolean);
  if (p.length < 3) return;
  const rx = Number.parseInt(p[0], 10);
  const chan = Number.parseInt(p[1], 10);
  const balance = Number.parseFloat(p[2]);
  if (!ensureReceiverAudioArrays(rx) || !Number.isFinite(chan) || chan < 0 || chan > 1 || !Number.isFinite(balance)) return;
  const pan = clamp(-Math.round(balance), -40, 40);
  if (shouldIgnoreLocalControlEcho(`rx_balance_${rx}_${chan}`, pan, 0)) return;
  state.rxBalance[rx][chan] = pan;
  updateReceiverChannelState(rx, chan, (channelState) => {
    channelState.balance = pan;
  });
  scheduleRender();
}

function parseSqlEnable(args) {
  const p = args.split(",").map((part) => part.trim()).filter(Boolean);
  if (p.length < 2) return;
  const rx = Number.parseInt(p[0], 10);
  if (!ensureReceiverAudioArrays(rx)) return;
  state.sqlEnabled[rx] = /^true$/i.test(p[1]);
  setReceiverChannelSqlState(rx, "sqlEnabled", state.sqlEnabled[rx]);
  scheduleRender();
}

function parseSqlLevel(args) {
  const p = args.split(",").map((part) => part.trim()).filter(Boolean);
  if (p.length < 2) return;
  const rx = Number.parseInt(p[0], 10);
  const level = Number.parseInt(p[1], 10);
  if (!ensureReceiverAudioArrays(rx) || !Number.isFinite(level)) return;
  const clampedLevel = clamp(level, -160, 0);
  if (shouldIgnoreLocalControlEcho(`sql_level_${rx}`, clampedLevel, 0)) return;
  state.sqlLevel[rx] = clampedLevel;
  setReceiverChannelSqlState(rx, "sqlLevel", clampedLevel);
  scheduleRender();
}

function formatDisplayScaleDbm(value) {
  const dbm = Number(value);
  if (!Number.isFinite(dbm)) return "n/a";
  return dbm.toFixed(1);
}

function clampMeterNeedleDbm(value) {
  const dbm = Number(value);
  if (!Number.isFinite(dbm)) return NaN;
  return Math.max(SMETER_MIN_NEEDLE_DBM, dbm);
}

function formatMeterDbm(value) {
  const dbm = Number(value);
  if (!Number.isFinite(dbm)) return "n/a";
  return dbm.toFixed(1);
}

function normalizeSmeterSignalSource(source) {
  const value = String(source || "").trim().toLowerCase();
  if (value === "avg" || value === "bin") return value;
  return SMETER_SIGNAL_SOURCE_DEFAULT;
}

function getSmeterSignalDbmForSource(source, snapshot = state) {
  const valueSource = normalizeSmeterSignalSource(source);
  if (valueSource === "avg") return Number(snapshot.avgSignalDbm);
  if (valueSource === "bin") return Number(snapshot.peakSignalDbm);
  return Number(snapshot.signalDbm);
}

function getActiveSmeterSignalDbm(snapshot = state) {
  return getSmeterSignalDbmForSource(state.sMeterSignalSource, snapshot);
}

function setSmeterSignalSource(source) {
  const nextSource = normalizeSmeterSignalSource(source);
  if (state.sMeterSignalSource === nextSource) return;
  state.sMeterSignalSource = nextSource;
  resetSmeterBarSmoothing();
  syncSideMeterSourceButtons();
  persistSettings();
  scheduleRender();
}

function syncSideMeterSourceButtons() {
  const source = normalizeSmeterSignalSource(state.sMeterSignalSource);
  [
    [el.sideMeterAvgButton, "avg"],
    [el.sideMeterPkButton, "pk"],
    [el.sideMeterBinButton, "bin"]
  ].forEach((item) => {
    const button = item[0];
    if (!button) return;
    const active = item[1] === source;
    button.classList.toggle("active", active);
    button.setAttribute("aria-pressed", active ? "true" : "false");
  });
}

function resetSmeterBarSmoothing(channelIndex = -1) {
  if (channelIndex === 0 || channelIndex === 1) {
    state.smeterBarDbm[channelIndex] = -200;
    state.smeterBarInitialized[channelIndex] = false;
    state.smeterBarLastAt[channelIndex] = 0;
    return;
  }
  state.smeterBarDbm = [-200, -200];
  state.smeterBarInitialized = [false, false];
  state.smeterBarLastAt = [0, 0];
}

function getSmoothedSmeterBarDbm(targetDbm, channelIndex = 0) {
  const index = channelIndex === 1 ? 1 : 0;
  const target = Number(targetDbm);
  if (!Number.isFinite(target)) {
    resetSmeterBarSmoothing(index);
    return -200;
  }
  const now = performance.now();
  const current = Number(state.smeterBarDbm[index]);
  const lastAt = Number(state.smeterBarLastAt[index]);
  if (!state.smeterBarInitialized[index] || !Number.isFinite(current) || !Number.isFinite(lastAt) || lastAt <= 0) {
    state.smeterBarDbm[index] = target;
    state.smeterBarInitialized[index] = true;
    state.smeterBarLastAt[index] = now;
    return target;
  }
  const elapsedMs = clamp(now - lastAt, 0, 1000);
  state.smeterBarLastAt[index] = now;
  const baseFactor = target > current ? SMETER_BAR_ATTACK : SMETER_BAR_DECAY;
  const intervalCount = elapsedMs / RX_SENSOR_UPDATE_INTERVAL_MS;
  const factor = clamp(1 - Math.pow(1 - baseFactor, intervalCount), 0, 1);
  const smoothed = current + (target - current) * factor;
  state.smeterBarDbm[index] = smoothed;
  return smoothed;
}

function parseRxChannelSensors(args) {
  const p = args.split(",").map((part) => part.trim()).filter(Boolean);
  if (p.length < 6) return;
  const rx = Number.parseInt(p[0], 10);
  const ch = Number.parseInt(p[1], 10);
  const signalDbm = Number.parseFloat(p[2]);
  const avgSignalDbm = Number.parseFloat(p[3]);
  const peakSignalDbm = Number.parseFloat(p[4]);
  const noiseFloorDbm = Number.parseFloat(p[5]);
  const noiseFloorInvalid = noiseFloorDbm === -999;
  if (!Number.isFinite(rx) || !Number.isFinite(ch) || ch < 0 || !Number.isFinite(noiseFloorDbm)) return;
  updateReceiverChannelState(rx, ch, (channelState) => {
    if (Number.isFinite(signalDbm)) {
      channelState.signalDbm = signalDbm;
      channelState.hasSignalDbm = true;
    }
    if (Number.isFinite(avgSignalDbm)) channelState.avgSignalDbm = avgSignalDbm;
    if (Number.isFinite(peakSignalDbm)) channelState.peakSignalDbm = peakSignalDbm;
  });
  const activeChannel = rx === receiver() && ch === channel();
  if (ch === 0 || activeChannel) {
    const active = updateStoredReceiverState(rx, (target) => {
      if (Number.isFinite(signalDbm)) {
        target.signalDbm = signalDbm;
        target.hasSignalDbm = true;
      }
      if (Number.isFinite(avgSignalDbm)) target.avgSignalDbm = avgSignalDbm;
      if (Number.isFinite(peakSignalDbm)) target.peakSignalDbm = peakSignalDbm;
      if (target.txActive) {
        target.hasNoiseFloorDbm = false;
        target.noiseFloorDbm = 0;
        target.noiseFloorInvalid = false;
      } else if (noiseFloorInvalid) {
        target.noiseFloorInvalid = true;
      } else {
        target.noiseFloorDbm = noiseFloorDbm;
        target.hasNoiseFloorDbm = true;
        target.noiseFloorInvalid = false;
      }
    });
    if (active) {
      if (!noiseFloorInvalid && typeof applyNoiseFloorFollowIfNeeded === "function") applyNoiseFloorFollowIfNeeded(noiseFloorDbm);
      scheduleRender();
    }
    return;
  }
  if (rx === receiver()) scheduleRender();
}

function parseCtunEx(args) {
  const p = args.split(",");
  const rxIndex = Number.parseInt(p[0], 10);
  if (!Number.isFinite(rxIndex)) return;
  const enabled = /^true$/i.test((p[1] || "").trim());
  const active = updateStoredReceiverState(rxIndex, (target, isActive) => {
    const hadCtunState = target.hasCtunState;
    const wasEnabled = target.isCtunEnabled;
    target.hasCtunState = true;
    target.isCtunEnabled = enabled;
    if (isActive) {
      if (hadCtunState && wasEnabled !== enabled) {
        state.ignoreDisplayZoomFrequencyUntilAt = performance.now() + 1500;
      }
      if (!enabled || (hadCtunState && wasEnabled !== enabled)) {
        alignActiveVfoToCurrentDds();
      }
      updateRfTitle();
    } else if (!enabled || (hadCtunState && wasEnabled !== enabled)) {
      syncStoredReceiverLegacyFrequency(target, 0);
    }
  });
  if (active) scheduleRender();
}

function parseTwoTone(args) {
  const p = args.split(",").map((part) => part.trim());
  const rx = Number.parseInt(p[0], 10);
  if (!Number.isFinite(rx)) return;
  const value = /^true$/i.test(p[1] || "");
  const rxIndex = txStatusReceiver(rx, value, "twoToneEnabled");
  const active = updateStoredReceiverState(rxIndex, (target) => {
    target.twoToneEnabled = value;
  });
  updateTxRequest("TUNE_TWOTONE", rxIndex, value, rx);
  updateRadioControlButtons();
  if (active) scheduleRender();
}

function parseMonEnable(args) {
  state.monEnabled = /^true$/i.test(String(args || "").trim());
  updateRadioControlButtons();
}

function parsePureSignalAuto(args) {
  state.pureSignalAutoEnabled = /^true$/i.test(String(args || "").trim());
  updateRadioControlButtons();
}

function parseDuplex(args) {
  const p = args.split(",").map((part) => part.trim());
  const value = /^true$/i.test(p[p.length - 1] || "");
  state.displayDuplex = value;
  if (state.txActive || state.txSourceRequested) beginRfDisplayRangeTransition();
  updateRadioControlButtons();
  scheduleRender();
}

function parseFilter(args) {
  const p = args.split(",");
  const rxIndex = Number.parseInt(p[0], 10);
  if (!Number.isFinite(rxIndex)) return;
  const low = Number.parseInt(p[p.length - 2], 10);
  const high = Number.parseInt(p[p.length - 1], 10);
  if (!Number.isFinite(low) || !Number.isFinite(high)) return;
  const active = updateStoredReceiverState(rxIndex, (target, isActive) => {
    target.filterLow = low;
    target.filterHigh = high;
    target.hasFilterBand = true;
    if (isActive) {
      el.filterLow.value = String(low);
      el.filterHigh.value = String(high);
      tryReleaseRfFilterDragOverrideFromServer(low, high);
      tryReleaseAudioFilterDragOverrideFromServer(low, high);
      refreshFilterPresetControls();
    }
  });
  setReceiverChannelStateValues(rxIndex, { filterLow: low, filterHigh: high, hasFilterBand: true });
  if (active) scheduleRender();
}
