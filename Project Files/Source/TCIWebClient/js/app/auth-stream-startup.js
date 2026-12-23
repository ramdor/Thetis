/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

"use strict";

function resetAuthenticationState() {
  clearProcessingRequests(); // MW0LGE(ai)
  state.processing.clear(); // MW0LGE(ai) Never replay radio settings on reconnect.
  state.receiveOnly = false;
  state.radioReady = false;
  state.authenticationRequired = false;
  state.authenticated = false;
  state.authenticationOkReceived = false;
  state.authPermissionsReceived = false;
  state.initialStreamsConfigured = false;
  state.authPermissions = new Set();
  state.authPermissionText = "";
  hideAuthenticationDialog();
  refreshPermissionUi();
}


function showAuthenticationDialog(message) {
  if (!el.authModal) return;
  el.authModal.hidden = false;
  if (el.authMessage) el.authMessage.textContent = message || "";
  if (el.authAccessCode) {
    el.authAccessCode.disabled = false;
    el.authAccessCode.focus();
    el.authAccessCode.select();
  }
  if (el.authSubmitButton) el.authSubmitButton.disabled = false;
}

function hideAuthenticationDialog() {
  if (el.authModal) el.authModal.hidden = true;
  if (el.authAccessCode) el.authAccessCode.value = "";
  if (el.authMessage) el.authMessage.textContent = "";
}






function clearPermissionDisabledState() {
  document.querySelectorAll("[data-permission-was-disabled]").forEach((node) => {
    if ("disabled" in node) node.disabled = node.dataset.permissionWasDisabled === "1";
    delete node.dataset.permissionWasDisabled;
  });
  document.querySelectorAll(".permission-disabled").forEach((node) => {
    node.classList.remove("permission-disabled");
    node.removeAttribute("aria-disabled");
  });
}

function setPermissionBlocked(node, blocked, permission) {
  if (!node) return;
  if (!blocked) return;
  if ("disabled" in node) {
    if (!("permissionWasDisabled" in node.dataset)) node.dataset.permissionWasDisabled = node.disabled ? "1" : "0";
    node.disabled = true;
  }
  node.classList.add("permission-disabled");
  node.setAttribute("aria-disabled", "true");
  if (permission) node.title = node.title || `Requires ${permission}`;
}

function blockNodesForPermission(nodes, permission, extraBlocked = false) {
  const blocked = extraBlocked || !canUsePermission(permission);
  nodes.filter(Boolean).forEach((node) => setPermissionBlocked(node, blocked, permission));
}

function requireUiPermission(permission) {
  if (canUsePermission(permission)) return true;
  showPermissionDenied(permission);
  return false;
}

function applyPermissionRestrictionsOnly() {
  const audioSettings = [el.audioRate, el.audioChannels, el.packetSamples, el.codec, el.audioNetworkProfile, el.audioStartBufferMs, el.audioMaxBufferMs, el.audioBufferCapacityMs, el.opusApplication, el.opusSignal, el.opusBandwidth, el.opusBitrate, el.opusComplexity, el.opusFrameMs, el.opusVbr, el.opusCvbr, el.opusFec, el.opusDtx, el.opusPacketLoss];
  blockNodesForPermission([el.playAudio, el.audioUnlockButton, el.audioAdaptiveResampling], "listen_rx_audio");
  blockNodesForPermission([el.useMic, el.pttButton], canUsePermission("tx_ptt") ? "tx_audio" : "tx_ptt");
  blockNodesForPermission(audioSettings, "change_rx_audio");
  blockNodesForPermission([el.rfMode], "change_display", !canUsePermission("view_spectrum"));
  blockNodesForPermission([el.iqRate, el.rfAverage, el.displayPixels, el.displayRate, el.rfWaterfallFramesPerLine, el.displayMousewheelZoomStep, el.displayFft, el.displayWindow, el.displayDetector, el.displayAverage, el.displayMin, el.displayMax, el.displayAvgTime, el.displayAccuracy, el.displayKeyframe, el.quantBits, el.displayOneHz, el.displayDelta, el.displayBlockDelta, el.displayAdaptive], "change_display");
  blockNodesForPermission(Array.from(document.querySelectorAll("[data-view-option-control='1']")), "change_display");
  blockNodesForPermission([el.sensorsSmeter, el.timeToReturn], "view_status");
  blockNodesForPermission([el.mode], "change_mode");
  blockNodesForPermission([el.filterLow, el.filterHigh], "change_rx_filter");
  blockNodesForPermission(Array.from(document.querySelectorAll("[data-filter-preset-control='1']")), "change_rx_filter");
  blockNodesForPermission([el.tuneButton], "tx_tune");
  blockNodesForPermission([el.twoToneButton, el.txDrive, el.txTuneDrive], "tx_power");
  blockNodesForPermission([el.monButton], "change_rx_audio");
  blockNodesForPermission([el.psaButton], "tx_settings");
  blockNodesForPermission([el.duplexButton], "change_display");
  document.querySelectorAll("[data-band-key]").forEach((node) => setPermissionBlocked(node, !canUsePermission("change_frequency"), "change_frequency"));
  OVERLAY_CHANNELS.forEach((channelIndex) => {
    const refs = getOverlayRefs(channelIndex);
    blockNodesForPermission([refs.frequency], "change_frequency");
    blockNodesForPermission([refs.modeText], "change_mode");
    blockNodesForPermission([refs.splitButton], "tx_settings");
    blockNodesForPermission([refs.agcButton, refs.dspButton], "change_rx_dsp");
    blockNodesForPermission([refs.audioButton], "change_rx_audio", !canUsePermission("listen_rx_audio"));
    blockNodesForPermission([refs.stepButton], "change_frequency");
    if (!canUsePermission("change_frequency") && refs.stepPopup) refs.stepPopup.hidden = true;
    if (refs.stateRow) {
      refs.stateRow.querySelectorAll('[data-action="band"]').forEach((node) => setPermissionBlocked(node, !canUsePermission("change_frequency"), "change_frequency"));
      refs.stateRow.querySelectorAll('[data-action="ctun"]').forEach((node) => setPermissionBlocked(node, !canUsePermission("change_rx_frontend"), "change_rx_frontend"));
      refs.stateRow.querySelectorAll('[data-action="split"]').forEach((node) => setPermissionBlocked(node, !canUsePermission("tx_settings"), "tx_settings"));
    }
  });
}

function refreshPermissionUi() {
  clearPermissionDisabledState();
  syncAudioControlsToCSharp();
  syncRfControlsToCSharp();
  updateReceiverButtons();
  refreshFilterPresetControls();
  applyPermissionRestrictionsOnly();
  updateRadioControlButtons();
  updateBrowserAudioControls();
}



function configureInitialStreams() {
  const rx = receiver();
  const canListen = canUsePermission("listen_rx_audio");
  const canChangeRxAudio = canUsePermission("change_rx_audio");
  const canViewSpectrum = canUsePermission("view_spectrum");
  const settings = canListen && canChangeRxAudio ? getAudioSettingsLikeCSharp() : { codec: el.codec.value };
  if (settings.codec !== "off" && canListen && canChangeRxAudio) beginAudioReconfigure(settings, true);
  else clearAudioReconfigureWait();
  if (canUsePermission("view_status")) {
    sendTciCommand("RX_SENSORS_ENABLE_EX", [rx, 0, boolText(isSensorsSmeterEnabled()), RX_SENSOR_UPDATE_INTERVAL_MS]);
    sendTciCommand("TX_SENSORS_ENABLE", [boolText(isSensorsSmeterEnabled()), TX_SENSOR_UPDATE_INTERVAL_MS]);
  }
  if (canListen && canChangeRxAudio) {
    sendTciCommand("AUDIO_CODEC", settings.codec);
    sendTciCommand("AUDIO_STREAM_SAMPLE_TYPE", settings.codec === "opus" ? "opus" : "float32");
    if (settings.codec !== "off") {
      sendTciCommand("AUDIO_SAMPLERATE", settings.sampleRate);
      sendTciCommand("AUDIO_STREAM_CHANNELS", settings.channels);
      if (settings.codec === "opus") sendOpusSettings(settings.opus);
      sendTciCommand("AUDIO_STREAM_SAMPLES", settings.packetSamples);
      sendTciCommand("TX_STREAM_AUDIO_BUFFERING", TX_AUDIO_BUFFERING_MS);
    }
  }
  // Thetis pushes receiver-specific TRX and Tune states. Queries return global MOX and Tune.
  function query(name, args = rx) {
    if (canUsePermission(getTciCommandDefinition(name).permission)) sendTciCommand(name, args);
  }
  query("DDS");
  query("IF", [rx, 0]);
  query("IF", [rx, 1]);
  query("MODULATION");
  query("LOCK");
  query("SPLIT_ENABLE");
  query("RIT_ENABLE");
  query("XIT_ENABLE");
  query("RIT_OFFSET");
  query("XIT_OFFSET");
  query("DRIVE");
  query("TUNE_DRIVE");
  query("RX_NB_ENABLE");
  query("RX_NB_ENABLE_EX");
  query("RX_NR_ENABLE");
  query("RX_NR_ENABLE_EX");
  query("RX_ANF_ENABLE");
  query("RX_SNB_ENABLE");
  query("RX_APF_ENABLE");
  query("RX_BIN_ENABLE");
  query("AGC_MODE");
  query("AGC_GAIN");
  query("AGC_AUTO_EX");
  query("RX_MUTE");
  query("RX_VOLUME", [rx, 0]);
  query("RX_VOLUME", [rx, 1]);
  query("RX_BALANCE", [rx, 0]);
  query("RX_BALANCE", [rx, 1]);
  query("SQL_ENABLE");
  query("SQL_LEVEL");
  query("RX_FILTER_BAND");
  if (canListen && settings.codec !== "off") sendTciCommand("AUDIO_START", rx);
  if (canViewSpectrum) startRf();
  else setStream(canListen && settings.codec !== "off" ? "Audio only" : "Status only");
}
