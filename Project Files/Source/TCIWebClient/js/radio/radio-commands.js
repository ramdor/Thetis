/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

"use strict";

function sendBooleanCommand(command, value) {
  if (!state.connected || !state.socket || state.socket.readyState !== WebSocket.OPEN) return;
  sendTciCommand(command, [receiver(), boolText(value)]);
}

function toggleCtun(event) {
  if (event) stopOverlayPointerEvent(event);
  const requestedState = !state.isCtunEnabled;
  if (state.connected && state.socket && state.socket.readyState === WebSocket.OPEN) {
    sendTciCommand("RX_CTUN_EX", [receiver(), boolText(requestedState)]);
  }
}

function canToggleSplit() {
  return receiver() === 0 && canUsePermission("tx_settings") && !state.txRequest && !state.txRelease &&
    !state.receivers.some((rx) => rx && (rx.txActive || rx.tuneEnabled || rx.twoToneEnabled));
}

function toggleSplit(event) {
  if (event) stopOverlayPointerEvent(event);
  if (!canToggleSplit()) return;
  const requestedState = !state.splitEnabled;
  if (state.connected && state.socket && state.socket.readyState === WebSocket.OPEN) {
    sendTciCommand("SPLIT_ENABLE", [receiver(), boolText(requestedState)]);
  }
}

function toggleRit() {
  state.ritEnabled = !state.ritEnabled;
  sendBooleanCommand("RIT_ENABLE", state.ritEnabled);
  scheduleRender();
}

function formatHz(value) {
  if (value >= 1000000) return `${(value / 1000000).toFixed(6)} MHz`;
  if (value >= 1000) return `${(value / 1000).toFixed(3)} kHz`;
  return `${value} Hz`;
}

function updateRfTitle() {
  updateReceiverButtons();
  updateBandButtons();
}

function setFrequency() {
  const frequency = intValue(el.frequency, 0);
  sendGadgetVfoFrequency(frequency);
}

function requestCwSidebandFrequencyRefresh(sidebandChanged, targetChannel = channel()) {
  if (!sidebandChanged) return;
  if (!state.connected || !state.socket || state.socket.readyState !== WebSocket.OPEN) return;
  const targetReceiver = receiver();
  const commandChannel = getCommandChannelForIf(targetChannel);
  sendTciCommand("IF", [targetReceiver, commandChannel]);
  sendTciCommand("DDS", targetReceiver);
}

function setMode() {
  const mode = String(el.mode.value || "").trim().toUpperCase();
  if (!mode) return;
  const activeChannel = channel();
  const previousMode = getReceiverChannelStateValue(activeChannel, "currentModulation", state.currentModulation || "");
  const sidebandChanged = clearFrequencyDragOverrideForCwSidebandChange(previousMode, mode, activeChannel);
  state.currentModulation = mode;
  updateReceiverChannelState(receiver(), activeChannel, (channelState) => {
    channelState.currentModulation = mode;
  });
  saveReceiverState(receiver());
  sendTciCommand("MODULATION", [receiver(), mode]);
  requestCwSidebandFrequencyRefresh(sidebandChanged, activeChannel);
  refreshFilterPresetControls();
  scheduleRender();
}

function isSensorsSmeterEnabled() {
  return !el.sensorsSmeter || el.sensorsSmeter.checked;
}

function clearTxSensorsSnapshot(snapshot) {
  if (!snapshot) return;
  snapshot.hasTxSensors = false;
  snapshot.txSensorsMicDbm = 0;
  snapshot.txSensorsRmsWatts = 0;
  snapshot.txSensorsPeakWatts = 0;
  snapshot.txSensorsSwr = 0;
  snapshot.txSensorsLastAt = 0;
  snapshot.txPowerSmoothedWatts = 0;
  snapshot.txPowerSmoothingInitialized = false;
  snapshot.txPowerSmoothingLastAt = 0;
}

function clearTxSensorsState() {
  clearTxSensorsSnapshot(state);
  if (!Array.isArray(state.receivers)) return;
  state.receivers.forEach((snapshot) => clearTxSensorsSnapshot(snapshot));
}

function isTimeToReturnEnabled() {
  return !el.timeToReturn || el.timeToReturn.checked;
}

function applySensorsSmeterSetting() {
  persistSettings();
  if (state.connected && state.socket && state.socket.readyState === WebSocket.OPEN) {
    sendTciCommand("RX_SENSORS_ENABLE_EX", [receiver(), 0, boolText(isSensorsSmeterEnabled()), RX_SENSOR_UPDATE_INTERVAL_MS]);
    sendTciCommand("TX_SENSORS_ENABLE", [boolText(isSensorsSmeterEnabled()), TX_SENSOR_UPDATE_INTERVAL_MS]);
  }
  if (!isSensorsSmeterEnabled()) {
    state.hasSignalDbm = false;
    state.signalDbm = -200;
    state.avgSignalDbm = -200;
    state.peakSignalDbm = -200;
    resetSmeterBarSmoothing();
    clearTxSensorsState();
  }
  scheduleRender();
}

function applyTimeToReturnSetting() {
  persistSettings();
  if (!isTimeToReturnEnabled()) {
    state.roundTripMs = -1;
    state.roundTripProbeAt = 0;
    state.roundTripProbeSentAt = [];
  }
  updateAudioReadouts();
}

function sendFilterBand(low, high, force) {
  if (!requireUiPermission("change_rx_filter")) return;
  state.filterLow = low;
  state.filterHigh = high;
  state.hasFilterBand = true;
  updateReceiverChannelState(receiver(), channel(), (channelState) => {
    channelState.filterLow = low;
    channelState.filterHigh = high;
    channelState.hasFilterBand = true;
  });
  saveReceiverState(receiver());
  refreshFilterPresetControls();
  queueFilterBand(low, high, force);
}

function sendDisplayDbmRange(minDb, maxDb, force) {
  if (!canUsePermission("view_spectrum") || !canUsePermission("change_display")) return;
  applyDisplayDbmRangeFromServerOrLocal(minDb, maxDb);
  storeActiveBandDbmRange(state.activeDisplayMinDbm, state.activeDisplayMaxDbm);
  if (state.activeRfMode !== "Display") return;
  state.pendingDisplayMinDbm = state.activeDisplayMinDbm;
  state.pendingDisplayMaxDbm = state.activeDisplayMaxDbm;
  state.hasPendingDisplayDbmRange = true;
  state.pendingDisplayDbmUntilAt = performance.now() + 750;
  sendCoalescedTciCommand(
    `DISPLAY_DBM_RANGE:${receiver()}`,
    "DISPLAY_DBM_RANGE",
    [receiver(), state.activeDisplayMinDbm.toFixed(1), state.activeDisplayMaxDbm.toFixed(1)],
    COALESCED_DISPLAY_COMMAND_INTERVAL_MS,
    false
  );
}

function sendDisplayDbmRangeCommandOnly(minDb, maxDb, force) {
  if (!canUsePermission("view_spectrum")) return;
  const normalized = normalizeDisplayDbmRange(minDb, maxDb);
  if (state.activeRfMode !== "Display") return;
  state.hasPendingDisplayDbmRange = false;
  sendCoalescedTciCommand(
    `DISPLAY_DBM_RANGE:${receiver()}`,
    "DISPLAY_DBM_RANGE",
    [receiver(), normalized.minDb.toFixed(1), normalized.maxDb.toFixed(1)],
    COALESCED_DISPLAY_COMMAND_INTERVAL_MS,
    !!force
  );
}

function normalizeDisplayDbmRange(minDb, maxDb) {
  let normalizedMin = Number.isFinite(minDb) ? minDb : -115;
  let normalizedMax = Number.isFinite(maxDb) ? maxDb : -60;
  if (normalizedMin < -200) {
    const delta = -200 - normalizedMin;
    normalizedMin += delta;
    normalizedMax += delta;
  }
  if (normalizedMax > 200) {
    const delta = normalizedMax - 200;
    normalizedMin -= delta;
    normalizedMax -= delta;
  }
  if (normalizedMin < -200) normalizedMin = -200;
  if (normalizedMax > 200) normalizedMax = 200;
  if (normalizedMax < normalizedMin + 5) {
    normalizedMax = normalizedMin + 5;
    if (normalizedMax > 200) {
      normalizedMax = 200;
      normalizedMin = normalizedMax - 5;
    }
  }
  return { minDb: normalizedMin, maxDb: normalizedMax };
}

function applyDisplayDbmRangeFromServerOrLocal(minDb, maxDb) {
  const normalized = normalizeDisplayDbmRange(minDb, maxDb);
  const rangeChanged = Math.abs(state.activeDisplayMinDbm - normalized.minDb) > 0.001 || Math.abs(state.activeDisplayMaxDbm - normalized.maxDb) > 0.001;
  state.activeDisplayMinDbm = normalized.minDb;
  state.activeDisplayMaxDbm = normalized.maxDb;
  if (rangeChanged) invalidateRfSpectrumScale();
  if (canUsePermission("change_display")) {
    el.displayMin.value = normalized.minDb.toFixed(0);
    el.displayMax.value = normalized.maxDb.toFixed(0);
    updateActiveBandDbmRangeControls(normalized.minDb, normalized.maxDb, getActiveDisplayDbmBank(), false);
  }
  scheduleRender();
}

function shouldIgnoreDisplayDbmEcho(minDb, maxDb) {
  if (!state.hasPendingDisplayDbmRange) return false;
  if (performance.now() > state.pendingDisplayDbmUntilAt) {
    state.hasPendingDisplayDbmRange = false;
    return false;
  }
  if (Math.abs(minDb - state.pendingDisplayMinDbm) <= 0.001 && Math.abs(maxDb - state.pendingDisplayMaxDbm) <= 0.001) {
    state.hasPendingDisplayDbmRange = false;
    return false;
  }
  return true;
}

function queueTune(frequencyHz, isFinal, dragMode, targetChannel = channel(), useLocalOverride = true, useCtunCwVisualCommand = false) {
  if (!requireUiPermission("change_frequency")) return;
  const clamped = Math.max(0, Math.round(frequencyHz));
  const channelIndex = Number.isFinite(targetChannel) ? targetChannel : channel();
  const targetReceiver = receiver();
  const commandChannel = getCommandChannelForIf(channelIndex);
  if (dragMode === "vfo") {
    cancelCoalescedCommand(`DDS:${targetReceiver}`);
  } else if (dragMode === "dds") {
    cancelCoalescedCommand(`IF:${targetReceiver}:${commandChannel}`);
  }
  const serverState = getServerDisplayFrequencyState(channelIndex);
  const ctunCwVisualVfoCommand = (state.rfDragging || useCtunCwVisualCommand) && dragMode === "vfo" && getCtunCwVisualShiftHz(channelIndex) !== 0;
  let queuedVfoHz = clamped;
  let renderVfoHz = clamped;
  let renderDdsHz = serverState.hasDds ? serverState.ddsHz : clamped;
  let renderIfOffsetHz = serverState.hasIf ? serverState.ifOffsetHz : null;
  if (dragMode === "dds") {
    renderDdsHz = clamped;
    if (state.isCtunEnabled) {
      queuedVfoHz = Math.max(0, Math.round(getBestKnownVfoForDdsDrag(channelIndex, serverState) || clamped));
      renderIfOffsetHz = serverState.hasIf ? serverState.ifOffsetHz : queuedVfoHz - renderDdsHz;
    } else {
      renderIfOffsetHz = serverState.hasIf ? serverState.ifOffsetHz : null;
      queuedVfoHz = isCtunOffCwFrequencyState(channelIndex) && serverState.hasIf ? Math.max(0, Math.round(clamped + serverState.ifOffsetHz)) : clamped;
    }
    renderVfoHz = queuedVfoHz;
  } else {
    queuedVfoHz = clamped;
    renderVfoHz = queuedVfoHz;
    if (state.isCtunEnabled) {
      renderDdsHz = serverState.hasDds ? serverState.ddsHz : Math.max(0, Math.round((state.rfDragStartCentreHz || getRfServerDisplayDdsHz() || clamped)));
      renderIfOffsetHz = queuedVfoHz - renderDdsHz;
      if (ctunCwVisualVfoCommand) renderVfoHz = removeCtunCwVisualShift(queuedVfoHz, channelIndex);
    } else {
      if (ctunCwVisualVfoCommand) {
        queuedVfoHz = removeCtunCwVisualShift(clamped, channelIndex);
        renderVfoHz = queuedVfoHz;
      }
      renderIfOffsetHz = serverState.hasIf ? serverState.ifOffsetHz : null;
      if (isCtunOffCwFrequencyState(channelIndex) && serverState.hasIf) {
        renderDdsHz = Math.max(0, Math.round(queuedVfoHz - serverState.ifOffsetHz));
      } else {
        renderDdsHz = queuedVfoHz;
      }
    }
  }
  if (useLocalOverride) setFrequencyDragOverride(dragMode, channelIndex, renderDdsHz, renderVfoHz, renderIfOffsetHz, isFinal ? RF_FREQUENCY_DRAG_RELEASE_HOLDOFF_MS : 0);
  state.queuedTuneHz = clamped;
  state.queuedTuneVfoHz = queuedVfoHz;
  state.queuedTuneDragMode = dragMode;
  state.queuedTuneChannel = channelIndex;
  state.hasQueuedTuneRequest = true;
  state.queuedTuneIsFinal = state.queuedTuneIsFinal || isFinal;
  if (!state.isTuneCommandInFlight) {
    state.isTuneCommandInFlight = true;
    void sendQueuedTune();
  }
}

function getTuneCommandDdsHz(frequencyHz, dragMode) {
  if (dragMode === "dds") return Math.max(0, Math.round(frequencyHz));
  if (!state.isCtunEnabled) return Math.max(0, Math.round(frequencyHz));
  const serverState = getServerDisplayFrequencyState(state.queuedTuneChannel);
  if (serverState.hasDds) return Math.max(0, Math.round(serverState.ddsHz));
  return Math.max(0, Math.round(frequencyHz));
}

function getTuneCommandIfOffsetHz(frequencyHz, dragMode, ddsHz, vfoHz) {
  if (!state.isCtunEnabled) return 0;
  const tunedFrequency = Math.max(0, Math.round(vfoHz || frequencyHz));
  return Math.round(tunedFrequency - ddsHz);
}


function sendGadgetVfoFrequency(frequencyHz, targetChannel = channel()) {
  if (!requireUiPermission("change_frequency")) return;
  const clamped = Math.max(0, Math.round(frequencyHz));
  const channelIndex = Number.isFinite(targetChannel) ? targetChannel : channel();
  const targetReceiver = receiver();
  const commandChannel = getCommandChannelForIf(channelIndex);
  state.hasQueuedTuneRequest = false;
  state.queuedTuneIsFinal = false;
  state.queuedTuneChannel = 0;
  cancelCoalescedCommand(`DDS:${targetReceiver}`);
  cancelCoalescedCommand(`IF:${targetReceiver}:${commandChannel}`);
  if (!state.connected || !state.socket || state.socket.readyState !== WebSocket.OPEN) return;
  sendCoalescedTciCommand(
    `VFO:${targetReceiver}:${commandChannel}`,
    "VFO",
    [targetReceiver, commandChannel, clamped],
    COALESCED_FAST_COMMAND_INTERVAL_MS,
    false
  );
}

async function sendQueuedTune() {
  while (true) {
    if (!state.hasQueuedTuneRequest) {
      state.isTuneCommandInFlight = false;
      return;
    }
    const frequencyHz = state.queuedTuneHz;
    const vfoHz = state.queuedTuneVfoHz;
    const dragMode = state.queuedTuneDragMode;
    const targetChannel = state.queuedTuneChannel;
    const targetReceiver = receiver();
    const commandChannel = getCommandChannelForIf(targetChannel);
    const isFinal = state.queuedTuneIsFinal;
    const ddsHz = getTuneCommandDdsHz(frequencyHz, dragMode);
    const ifOffsetHz = getTuneCommandIfOffsetHz(frequencyHz, dragMode, ddsHz, vfoHz);
    state.hasQueuedTuneRequest = false;
    state.queuedTuneIsFinal = false;
    if (!state.connected || !state.socket || state.socket.readyState !== WebSocket.OPEN) {
      state.isTuneCommandInFlight = false;
      state.hasQueuedTuneRequest = false;
      state.queuedTuneIsFinal = false;
      state.queuedTuneChannel = 0;
      return;
    }
    if (dragMode === "vfo") {
      if (state.isCtunEnabled) {
        await sendCoalescedTciCommand(
          `IF:${targetReceiver}:${commandChannel}`,
          "IF",
          [targetReceiver, commandChannel, ifOffsetHz],
          COALESCED_FAST_COMMAND_INTERVAL_MS,
          false
        );
      } else {
        await sendCoalescedTciCommand(
          `VFO:${targetReceiver}:${commandChannel}`,
          "VFO",
          [targetReceiver, commandChannel, vfoHz],
          COALESCED_FAST_COMMAND_INTERVAL_MS,
          false
        );
      }
    } else {
      await sendCoalescedTciCommand(
        `DDS:${targetReceiver}`,
        "DDS",
        [targetReceiver, ddsHz],
        COALESCED_FAST_COMMAND_INTERVAL_MS,
        false
      );
    }
  }
}

function queueFilterBand(lowHz, highHz, isFinal) {
  if (!requireUiPermission("change_rx_filter")) return;
  state.queuedFilterLowHz = lowHz;
  state.queuedFilterHighHz = highHz;
  state.hasQueuedFilterRequest = true;
  state.queuedFilterIsFinal = state.queuedFilterIsFinal || isFinal;
  if (!state.isFilterCommandInFlight) {
    state.isFilterCommandInFlight = true;
    void sendQueuedFilterBand();
  }
}

async function sendQueuedFilterBand() {
  while (true) {
    if (!state.hasQueuedFilterRequest) {
      state.isFilterCommandInFlight = false;
      return;
    }
    const lowHz = state.queuedFilterLowHz;
    const highHz = state.queuedFilterHighHz;
    const isFinal = state.queuedFilterIsFinal;
    state.hasQueuedFilterRequest = false;
    state.queuedFilterIsFinal = false;
    if (!state.connected || !state.socket || state.socket.readyState !== WebSocket.OPEN) {
      state.isFilterCommandInFlight = false;
      return;
    }
    await sendCoalescedTciCommand(
      `RX_FILTER_BAND:${receiver()}`,
      "RX_FILTER_BAND",
      [receiver(), lowHz, highHz],
      COALESCED_FAST_COMMAND_INTERVAL_MS,
      false
    );
  }
}

function setTxControlOutputText(node, hasValue, value) {
  if (!node) return;
  node.textContent = hasValue ? String(Math.round(clamp(Number(value), 0, 100))) : "--";
}

function setTxControlSliderValue(slider, hasValue, value) {
  if (!slider) return;
  if (hasValue) slider.value = String(Math.round(clamp(Number(value), 0, 100)));
  updateRangeSliderVisual(slider);
}

function updateTxControlDriveControls() {
  setTxControlSliderValue(el.txDrive, state.hasTxDrive, state.txDrive);
  setTxControlOutputText(el.txDriveValue, state.hasTxDrive, state.txDrive);
  setTxControlSliderValue(el.txTuneDrive, state.hasTxTuneDrive, state.txTuneDrive);
  setTxControlOutputText(el.txTuneDriveValue, state.hasTxTuneDrive, state.txTuneDrive);
}

function getTxControlSliderValue(slider) {
  const value = Number.parseFloat(slider && slider.value);
  return Number.isFinite(value) ? clamp(Math.round(value), 0, 100) : 0;
}

function sendTxControlDriveValue(command, stateKey, hasKey, slider, final) {
  if (!requireUiPermission("tx_power")) return;
  const rx = receiver();
  const value = getTxControlSliderValue(slider);
  state[stateKey] = value;
  state[hasKey] = true;
  saveReceiverState(rx);
  updateTxControlDriveControls();
  setLocalControlHoldoff(getTxControlDriveHoldoffKey(stateKey, rx), value, final ? 1200 : 900);
  if (!state.connected || !state.socket || state.socket.readyState !== WebSocket.OPEN) return;
  sendCoalescedTciCommand(`${command}:${rx}`, command, [rx, value], COALESCED_FAST_COMMAND_INTERVAL_MS, !!final);
}

function sendTxDriveValue(final) {
  sendTxControlDriveValue("DRIVE", "txDrive", "hasTxDrive", el.txDrive, final);
}

function sendTxTuneDriveValue(final) {
  sendTxControlDriveValue("TUNE_DRIVE", "txTuneDrive", "hasTxTuneDrive", el.txTuneDrive, final);
}

function setupTxControlEvents() {
  setupProcessingEvents(); // MW0LGE(ai)
  bindRangeSliderVisual(el.txDrive);
  bindRangeSliderVisual(el.txTuneDrive);
  if (el.txDrive) {
    el.txDrive.addEventListener("input", () => sendTxDriveValue(false));
    el.txDrive.addEventListener("change", () => sendTxDriveValue(true));
  }
  if (el.txTuneDrive) {
    el.txTuneDrive.addEventListener("input", () => sendTxTuneDriveValue(false));
    el.txTuneDrive.addEventListener("change", () => sendTxTuneDriveValue(true));
  }
  updateTxControlDriveControls();
}

function canStartTx(permission) {
  return state.connected && state.socket && state.socket.readyState === WebSocket.OPEN &&
    state.authenticated && state.radioReady && canUsePermission(permission) && !state.receiveOnly && state.txEnabled &&
    !state.txRelease && (permission === "tx_ptt" ? canUseTxAudio() : isCurrentReceiverTxTarget()) &&
    !state.txActive && !state.tuneEnabled && !state.twoToneEnabled &&
    !state.receivers.some((rx, index) => index !== receiver() && rx && (rx.txActive || rx.tuneEnabled || rx.twoToneEnabled));
}

function pendingToneRelease() {
  const release = state.txRelease;
  return release && release.confirmed && release.command !== "TRX" ? release : null;
}

function updateRadioControlButtons() {
  updateTxControlDriveControls();
  updateProcessingControls(); // MW0LGE(ai)
  OVERLAY_CHANNELS.forEach(updateRfOverlaySplitButton);
  updateBrowserTxControls(); // MW0LGE(ai)
  const request = state.txRequest || pendingToneRelease();
  if (el.pttButton) {
    el.pttButton.disabled = request ? request.command !== "TRX" : !canStartTx("tx_ptt");
    el.pttButton.classList.toggle("active", state.txActive);
    el.pttButton.setAttribute("aria-pressed", boolText(state.txActive));
  }
  if (el.tuneButton) {
    el.tuneButton.disabled = request ? request.command !== "TUNE" : !canStartTx("tx_tune");
    el.tuneButton.classList.toggle("active", state.tuneEnabled);
    el.tuneButton.setAttribute("aria-pressed", boolText(state.tuneEnabled));
  }
  if (el.twoToneButton) {
    el.twoToneButton.disabled = request ? request.command !== "TUNE_TWOTONE" : !canStartTx("tx_power");
    el.twoToneButton.classList.toggle("active", state.twoToneEnabled);
    el.twoToneButton.setAttribute("aria-pressed", boolText(state.twoToneEnabled));
  }
  if (el.monButton) {
    el.monButton.classList.toggle("active", state.monEnabled);
    el.monButton.setAttribute("aria-pressed", boolText(state.monEnabled));
  }
  if (el.psaButton) {
    el.psaButton.classList.toggle("active", state.pureSignalAutoEnabled);
    el.psaButton.setAttribute("aria-pressed", boolText(state.pureSignalAutoEnabled));
  }
  if (el.duplexButton) {
    el.duplexButton.classList.toggle("active", state.displayDuplex);
    el.duplexButton.setAttribute("aria-pressed", boolText(state.displayDuplex));
  }
}

function armTxTimeout(request) {
  if (!request) return;
  clearTimeout(request.timer);
  if (request.confirmed && request.command !== "TRX") return;
  request.timer = setTimeout(() => {
    if (state.txRequest !== request) return;
    if (request.confirmed) abortTxAudio("TX microphone samples, audio timing or outgoing audio stopped");
    else if (request.command === "TRX") {
      state.txAudioLastError = "PTT not confirmed. Check the radio, TX routing and CW break-in."; // MW0LGE(ai)
      log("PTT ownership was not confirmed. Check TX at the radio.");
      finishTxRequest();
    } else {
      log(request.command + " was not confirmed. Cancelling request.");
      finishTxRequest();
    }
  }, request.confirmed ? TX_CHRONO_TIMEOUT_MS : TX_RESPONSE_TIMEOUT_MS);
}

function clearTxRelease() {
  const release = state.txRelease;
  if (!release) return;
  clearTimeout(release.timer);
  state.txRelease = null;
  updateRadioControlButtons();
  if (release.disconnectTimer) {
    clearTimeout(release.disconnectTimer);
    if (state.connected && release.socket === state.socket) disconnect();
  }
}

function updateTxRequest(command, rx, enabled, reportedRx = rx) {
  const release = state.txRelease;
  const pending = state.txRequest || release;
  // After a VFO round trip, Stop can match the request while clearing the other receiver's tone flag.
  if (!enabled && pending && (pending.rx === reportedRx || pending.stopRx === reportedRx)) rx = reportedRx;
  // The tone indication can move to the new VFO before the routing update arrives.
  if (enabled && command !== "TRX" && pending && pending.sent && pending.command === command &&
      pending.rx !== rx && state.receivers[pending.rx].txActive) rx = pending.rx;
  if (release && release.command === command && (release.rx === rx || release.stopRx === rx)) {
    if (enabled && !release.confirmed) {
      clearTimeout(release.timer);
      if (command === "TRX") release.sawTx = true;
      else {
        // Stop may have crossed the tone start acknowledgement.
        release.confirmed = true;
        if (state.hasTxRouting && release.stopRx !== state.txReceiverIndex) sendTxRelease(release);
      }
    } else if (!enabled && (release.sawTx || release.confirmed)) {
      clearTxRelease();
    }
  }
  const request = state.txRequest;
  if (!request) return;
  if (enabled && request.command === "TRX" && !request.confirmed && (command !== "TRX" || rx !== request.rx)) {
    finishTxRequest(false);
    return;
  }
  if (request.command !== command || request.rx !== rx) return;
  if (!request.sent) {
    if (enabled) finishTxRequest(false);
  } else if (enabled && command === "TRX") {
    // TRX is broadcast to every client. Only the audio owner receives TX_CHRONO.
    request.sawTx = true;
  } else if (enabled) {
    request.confirmed = true;
    armTxTimeout(request);
  } else if (request.confirmed || request.sawTx) {
    finishTxRequest(false);
  }
}

function sendTxRelease(request, sendCommand = sendTciCommand) {
  if (request.socket !== state.socket || request.socket.readyState !== WebSocket.OPEN) return;
  request.stopRx = request.command === "TRX" ? (request.pttRx ?? request.rx) :
    request.confirmed && state.hasTxRouting ? state.txReceiverIndex : request.rx;
  sendCommand(request.command, [request.stopRx, false]);
}

function finishTxRequest(sendOff = true, sendCommand = sendTciCommand) {
  const request = state.txRequest;
  if (!request) return;
  clearTimeout(request.timer);
  state.txRequest = null;
  if (request.browserVox && !request.voxComplete) disarmBrowserVox(); // MW0LGE(ai)
  state.txSourceRequested = false;
  if (sendOff && request.sent && request.socket === state.socket && request.socket.readyState === WebSocket.OPEN) {
    state.txRelease = request;
    // If a broadcast crossed our PTT request, wait for this socket's audio clock before releasing.
    if (request.command !== "TRX" || request.confirmed) sendTxRelease(request, sendCommand);
    if (!pendingToneRelease() && (!request.sawTx || request.confirmed)) {
      request.timer = setTimeout(() => {
        // A late tone acknowledgement may still need to redirect Stop to the current VFO.
        if (request.command !== "TRX" && state.receivers[request.rx].txActive) return;
        if (state.txRelease === request) clearTxRelease();
      }, TX_RESPONSE_TIMEOUT_MS);
    }
  }
  if (request.command === "TRX") releaseTxAudioAfterPtt();
  updateRadioControlButtons();
}

async function toggleTransmit(command, permission, browser_vox = false) { // MW0LGE(ai)
  if (!browser_vox) disarmBrowserVox(false);
  const release = pendingToneRelease();
  if (release && release.command === command) {
    sendTxRelease(release);
    return;
  }
  if (state.txRequest) {
    if (state.txRequest.command === command) finishTxRequest();
    return;
  }
  if (!canStartTx(permission)) return;

  const request = { command, permission, rx: receiver(), socket: state.socket, sent: false, confirmed: false, sawTx: false, timer: 0 };
  request.browserVox = browser_vox; // MW0LGE(ai)
  state.txRequest = request;
  updateRadioControlButtons();
  const ptt = command === "TRX";
  if (ptt) {
    const ready = await ensureTxAudioForPtt(request);
    if (state.txRequest !== request) return;
    if (!ready || request.rx !== receiver() || request.socket !== state.socket || !canStartTx(permission)) {
      finishTxRequest(false);
      return;
    }
  }
  request.sent = sendTciCommand(command, ptt ? [request.rx, true, "tci"] : [request.rx, true]);
  if (!request.sent) finishTxRequest(false);
  else {
    state.txSourceRequested = ptt;
    armTxTimeout(request);
  }
}

function togglePtt() {
  return toggleTransmit("TRX", "tx_ptt");
}

function toggleTune() {
  return toggleTransmit("TUNE", "tx_tune");
}

function toggleTwoTone() {
  return toggleTransmit("TUNE_TWOTONE", "tx_power");
}

function toggleMon() {
  if (!requireUiPermission("change_rx_audio")) return;
  const nextMonEnabled = !state.monEnabled;
  sendTciCommand("MON_ENABLE", boolText(nextMonEnabled));
}

function togglePureSignalAuto() {
  if (!requireUiPermission("tx_settings")) return;
  const nextPureSignalAutoEnabled = !state.pureSignalAutoEnabled;
  sendTciCommand("PS-A", boolText(nextPureSignalAutoEnabled));
}

function toggleDuplex() {
  if (!requireUiPermission("change_display")) return;
  const nextDisplayDuplex = !state.displayDuplex;
  sendTciCommand("DUPLEX", [0, boolText(nextDisplayDuplex)]);
}

function shouldIgnoreDisplayZoomFrequencyFromCtunChange() {
  if (!state.hasZoomCentreFrequency) return false;
  if (!state.ignoreDisplayZoomFrequencyUntilAt) return false;
  if (performance.now() > state.ignoreDisplayZoomFrequencyUntilAt) {
    state.ignoreDisplayZoomFrequencyUntilAt = 0;
    return false;
  }
  return true;
}

function parseDisplayZoom(args) {
  const p = args.split(",").map((part) => part.trim()).filter(Boolean);
  const rxIndex = Number.parseInt(p[0], 10);
  const zoom = Number.parseFloat(p[1]);
  const frequency = Number.parseInt(p[2], 10);
  if (!Number.isFinite(rxIndex) || !Number.isFinite(zoom) || !Number.isFinite(frequency)) return;
  updateStoredReceiverState(rxIndex, (target, isActive) => {
    const clampedZoomSlider = clamp(zoom, 0, 1);
    if (isActive) {
      const ignoreFrequency = shouldIgnoreDisplayZoomFrequencyFromCtunChange();
      if (!shouldUseTxDisplayOverlay() && !ignoreFrequency && !state.zoomCentreZeroBeatLocked) {
        if (isPendingDisplayRecenterFrequency(frequency)) setZoomCentreFrequencyAtCentre(frequency);
        else setZoomCentreFrequency(frequency);
      }
      setDisplayZoomSlider(clampedZoomSlider);
      if (!ignoreFrequency && Number.isFinite(frequency) && isPendingDisplayRecenterFrequency(frequency)) {
        clearPendingDisplayRecenter(frequency);
      }
    } else {
      target.displayZoomSlider = clampedZoomSlider;
      if (frequency > 0 && !target.zoomCentreZeroBeatLocked) {
        target.zoomCentreFrequencyHz = Math.round(frequency);
        target.hasZoomCentreFrequency = true;
        target.zoomCentreAnchorPosition = 0.5;
      }
    }
  });
}

function parseDisplayPan(args) {
  const p = args.split(",").map((part) => part.trim()).filter(Boolean);
  const rxIndex = Number.parseInt(p[0], 10);
  const pan = Number.parseFloat(p[1]);
  if (!Number.isFinite(rxIndex) || !Number.isFinite(pan)) return;
  updateStoredReceiverState(rxIndex, (target, isActive) => {
    const clampedPan = clamp(pan, 0, 1);
    if (isActive) {
      if (shouldIgnoreDisplayPanEcho(pan)) return;
      setDisplayPanSlider(clampedPan);
    } else {
      target.displayPanSlider = clampedPan;
    }
  });
}

function updateRoundTripTime() {
  if (!isTimeToReturnEnabled()) return;
  if (!state.roundTripProbeSentAt.length) return;
  const sentAt = state.roundTripProbeSentAt.shift();
  const elapsed = performance.now() - sentAt;
  if (elapsed >= 0) state.roundTripMs = Math.round(elapsed);
}

function sendRoundTripProbeIfDue() {
  if (!isTimeToReturnEnabled()) return;
  if (!state.connected || !state.socket || state.socket.readyState !== WebSocket.OPEN) return;
  if (!state.authenticated || !canUsePermission("view_status")) return;
  const now = performance.now();
  if (state.roundTripProbeAt && now - state.roundTripProbeAt < ROUND_TRIP_PROBE_INTERVAL_MS) return;
  state.roundTripProbeAt = now;
  state.roundTripProbeSentAt.push(now);
  while (state.roundTripProbeSentAt.length > 8) state.roundTripProbeSentAt.shift();
  sendTciCommand("RT");
}

function setPendingDisplayPan(panSlider) {
  state.pendingDisplayPanSlider = clamp(panSlider, 0, 1);
  state.hasPendingDisplayPanSlider = true;
  state.pendingDisplayPanUntilAt = performance.now() + 750;
}

function setPendingDisplayRecenter(frequencyHz) {
  state.pendingDisplayRecenterFrequencyHz = frequencyHz;
  state.hasPendingDisplayRecenter = true;
  state.pendingDisplayRecenterUntilAt = performance.now() + 1500;
}

function isPendingDisplayRecenterFrequency(frequencyHz) {
  if (!state.hasPendingDisplayRecenter) return false;
  if (performance.now() > state.pendingDisplayRecenterUntilAt) {
    state.hasPendingDisplayRecenter = false;
    return false;
  }
  return Math.abs(frequencyHz - state.pendingDisplayRecenterFrequencyHz) <= 1;
}

function clearPendingDisplayRecenter(frequencyHz) {
  if (isPendingDisplayRecenterFrequency(frequencyHz)) {
    state.hasPendingDisplayRecenter = false;
  }
}

function shouldIgnoreDisplayPanEcho(panSlider) {
  if (!state.hasPendingDisplayPanSlider) return false;
  if (performance.now() > state.pendingDisplayPanUntilAt) {
    state.hasPendingDisplayPanSlider = false;
    return false;
  }
  if (Math.abs(panSlider - state.pendingDisplayPanSlider) <= 0.0001) {
    state.hasPendingDisplayPanSlider = false;
    return false;
  }
  return true;
}
