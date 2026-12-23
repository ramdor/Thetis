/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

"use strict";

function handleUseMicChanged() {
  persistSettings();
  updateBrowserTxControls(); // MW0LGE(ai)
  if (!el.useMic || !el.useMic.checked) {
    if (state.txRequest && state.txRequest.command === "TRX") finishTxRequest();
    stopTxAudioCapture();
    return;
  }
  if (state.connected && state.socket && state.socket.readyState === WebSocket.OPEN && canUseTxAudio()) {
    ensureTxMicCapture("option").catch(() => undefined);
  }
}

function addEvents(node, eventNames, handler, options) {
  if (!node) return;
  for (const eventName of eventNames) node.addEventListener(eventName, handler, options);
}

function addKeyboardActivation(node, handler) {
  if (!node) return;
  node.addEventListener("keydown", (event) => {
    if (event.key === "Enter" || event.key === " ") handler(event);
  });
}

function hookOverlayPopupButton(node, channelIndex, pointerHandler, clickHandler, keyHandler) {
  if (!node) return;
  node.addEventListener("pointerup", (event) => pointerHandler(channelIndex, event));
  node.addEventListener("click", (event) => clickHandler(channelIndex, event));
  addKeyboardActivation(node, (event) => keyHandler(channelIndex, event));
}

function hookOverlayEvents(channelIndex) {
  const refs = getOverlayRefs(channelIndex);
  [refs.panel, refs.frequency, refs.modeText, refs.modePopup, refs.bandPopup, refs.stateRow, refs.splitButton, refs.agcButton, refs.agcPopup, refs.audioButton, refs.audioPopup, refs.dspButton, refs.dspPopup, refs.dspStates, refs.stepButton, refs.stepPopup].filter(Boolean).forEach((node) => {
    addEvents(node, ["pointerdown", "pointerup", "click", "dblclick", "wheel", "contextmenu"], stopOverlayPointerEvent, { passive: false });
  });

  refs.frequency.addEventListener("click", (event) => {
    if (shouldBeginOverlayFrequencyEdit(event)) beginOverlayFrequencyEdit(channelIndex, event);
    else changeOverlayFrequencyDigit(event, channelIndex, 1);
  });
  refs.frequency.addEventListener("contextmenu", (event) => changeOverlayFrequencyDigit(event, channelIndex, -1));
  refs.frequency.addEventListener("wheel", (event) => wheelOverlayFrequency(event, channelIndex), { passive: false });
  refs.frequency.addEventListener("keydown", (event) => {
    if (refs.frequency.dataset.editing === "1") {
      if (event.key === "Enter") {
        event.preventDefault();
        stopOverlayPointerEvent(event);
        finishOverlayFrequencyEdit(channelIndex, true);
      } else if (event.key === "Escape") {
        event.preventDefault();
        stopOverlayPointerEvent(event);
        finishOverlayFrequencyEdit(channelIndex, false);
      }
      return;
    }
    if (event.key === "Enter" || event.key === " ") beginOverlayFrequencyEdit(channelIndex, event);
  });
  refs.frequency.addEventListener("blur", () => finishOverlayFrequencyEdit(channelIndex, true));
  refs.panel.addEventListener("pointerleave", () => {
    releaseRfOverlayPlacement(channelIndex);
    scheduleRender();
  });
  hookOverlayPopupButton(refs.modeText, channelIndex, toggleModePopupFromPointer, toggleModePopupFromClick, toggleModePopup);
  hookOverlayPopupButton(refs.agcButton, channelIndex, toggleAgcPopupFromPointer, toggleAgcPopupFromClick, toggleAgcPopup);
  hookOverlayPopupButton(refs.audioButton, channelIndex, toggleAudioPopupFromPointer, toggleAudioPopupFromClick, toggleAudioPopup);
  hookOverlayPopupButton(refs.dspButton, channelIndex, toggleDspPopupFromPointer, toggleDspPopupFromClick, toggleDspPopup);
  hookOverlayPopupButton(refs.stepButton, channelIndex, toggleStepPopupFromPointer, toggleStepPopupFromClick, toggleStepPopup);
  refs.stateRow.addEventListener("pointerup", (event) => {
    const target = closestEventElement(event, "[data-action]");
    if (!target || target.dataset.action !== "band") return;
    if (!requireUiPermission("change_frequency")) return;
    toggleBandPopupFromPointer(channelIndex, event);
  });
  refs.stateRow.addEventListener("click", (event) => handleOverlayStateAction(event, channelIndex, false));
  refs.stateRow.addEventListener("keydown", (event) => handleOverlayStateAction(event, channelIndex, true));
  refs.splitButton.addEventListener("click", toggleSplit);
  addKeyboardActivation(refs.splitButton, toggleSplit);
  refs.smeter.addEventListener("pointerup", (event) => {
    if (!isPrimaryOverlayPointerEvent(event)) return;
    state.overlayPopupClickSuppressUntilAt[getOverlayPopupSuppressKey("smeter", channelIndex)] = performance.now() + 450;
    toggleSMeterDisplayMode(event);
  });
  refs.smeter.addEventListener("click", (event) => {
    const key = getOverlayPopupSuppressKey("smeter", channelIndex);
    if (state.overlayPopupClickSuppressUntilAt[key] && performance.now() < state.overlayPopupClickSuppressUntilAt[key]) {
      stopOverlayPointerEvent(event);
      return;
    }
    toggleSMeterDisplayMode(event);
  });
  addKeyboardActivation(refs.smeter, toggleSMeterDisplayMode);
}

function handleOverlayStateAction(event, channelIndex, keyboardOnly) {
  const target = closestEventElement(event, "[data-action]");
  if (!target) return;
  if (keyboardOnly && event.key !== "Enter" && event.key !== " ") return;
  stopOverlayPointerEvent(event);
  if (target.dataset.action === "band") {
    if (!requireUiPermission("change_frequency")) return;
    if (keyboardOnly) toggleBandPopup(channelIndex, event);
    else toggleBandPopupFromClick(channelIndex, event);
  }
  if (target.dataset.action === "ctun") toggleCtun(event);
  if (target.dataset.action === "split") toggleSplit(event);
  if (target.dataset.action === "collapse") toggleOverlayCollapsed(channelIndex, event);
}

function hookRfCanvasEvents(node) {
  if (!node) return;
  node.addEventListener("pointerdown", rfPointerDown);
  node.addEventListener("pointermove", rfPointerMove);
  node.addEventListener("pointerup", rfPointerUp);
  node.addEventListener("pointercancel", rfPointerUp);
  node.addEventListener("pointerleave", rfPointerLeave);
  node.addEventListener("wheel", rfWheel, { passive: false });
  node.addEventListener("dblclick", rfDoubleClick);
  node.addEventListener("contextmenu", (event) => event.preventDefault());
}

function hookEvents() {
  el.connectButton.addEventListener("click", connect);
  el.disconnectButton.addEventListener("click", disconnect);
  if (el.authForm) {
    el.authForm.addEventListener("submit", (event) => {
      event.preventDefault();
      sendAuthenticationPincode();
    });
  }
  if (el.authCancelButton) el.authCancelButton.addEventListener("click", disconnect);
  el.audioUnlockButton.addEventListener("click", () => state.audioOut.unlock());
  if (el.setFrequencyButton) el.setFrequencyButton.addEventListener("click", setFrequency);
  el.pttButton.addEventListener("click", togglePtt);
  if (el.tuneButton) el.tuneButton.addEventListener("click", toggleTune);
  if (el.twoToneButton) el.twoToneButton.addEventListener("click", toggleTwoTone);
  if (el.monButton) el.monButton.addEventListener("click", toggleMon);
  if (el.psaButton) el.psaButton.addEventListener("click", togglePureSignalAuto);
  if (el.duplexButton) el.duplexButton.addEventListener("click", toggleDuplex);
  setupTxControlEvents();
  el.clearLogButton.addEventListener("click", () => { el.log.value = ""; });
  if (el.showDebugRibbon) {
    const syncDebugRibbonSetting = () => syncDebugRibbonVisibility(true);
    el.showDebugRibbon.addEventListener("input", syncDebugRibbonSetting);
    el.showDebugRibbon.addEventListener("change", syncDebugRibbonSetting);
    requestAnimationFrame(() => syncDebugRibbonVisibility(false));
  }
  setupSideControlsToggle();
  setupBrowserAudioControls();
  if (el.rx1Button) el.rx1Button.addEventListener("click", () => switchReceiver(0));
  if (el.rx2Button) el.rx2Button.addEventListener("click", () => switchReceiver(1));
  setupSideGroupReordering();
  setupSideGroupSplitter();
  setupSidePaneToggles();
  el.audioNetworkProfile.addEventListener("change", () => {
    applyAudioProfileControls(true);
    persistSettings();
  });
  [el.audioStartBufferMs, el.audioMaxBufferMs, el.audioBufferCapacityMs].forEach((node) => {
    node.addEventListener("change", () => {
      if (el.audioNetworkProfile.value !== "custom") return;
      applyAudioProfileControls(false);
      persistSettings();
    });
  });

  [
    el.audioRate,
    el.audioChannels,
    el.packetSamples,
    el.codec,
    el.playAudio,
    el.useMic,
    el.audioAdaptiveResampling,
    el.opusApplication,
    el.opusSignal,
    el.opusBandwidth,
    el.opusBitrate,
    el.opusComplexity,
    el.opusFrameMs,
    el.opusVbr,
    el.opusCvbr,
    el.opusFec,
    el.opusDtx,
    el.opusPacketLoss
  ].forEach((node) => node.addEventListener("change", () => applyAudioSetting(node)));

  [
    el.rfMode,
    el.iqRate,
    el.rfAverage,
    el.displayPixels,
    el.displayRate,
    el.rfWaterfallFramesPerLine,
    el.displayFft,
    el.displayWindow,
    el.displayDetector,
    el.displayAverage,
    el.displayMin,
    el.displayMax,
    el.displayAvgTime,
    el.displayAccuracy,
    el.displayKeyframe,
    el.quantBits,
    el.displayOneHz,
    el.displayDelta,
    el.displayBlockDelta,
    el.displayAdaptive
  ].forEach((node) => node.addEventListener("change", () => applyRfSetting(node)));

  el.mode.addEventListener("change", () => {
    persistSettings();
    if (state.connected) setMode();
  });
  el.sensorsSmeter.addEventListener("change", applySensorsSmeterSetting);
  [el.sideMeterAvgButton, el.sideMeterPkButton, el.sideMeterBinButton].forEach((button) => {
    if (!button) return;
    button.addEventListener("click", (event) => {
      event.stopPropagation();
      setSmeterSignalSource(button.dataset.smeterSource);
    });
  });
  syncSideMeterSourceButtons();
  el.timeToReturn.addEventListener("change", applyTimeToReturnSetting);

  OVERLAY_CHANNELS.forEach((channelIndex) => hookOverlayEvents(channelIndex));
  document.addEventListener("pointerdown", (event) => {
    const refsA = getOverlayRefs(0);
    const refsB = getOverlayRefs(1);
    if ((refsA.panel && refsA.panel.contains(event.target)) || (refsB.panel && refsB.panel.contains(event.target))) return;
    hideAllOverlayPopups();
  });

  document.querySelectorAll("input, select").forEach((node) => node.addEventListener("change", persistSettings));
  document.querySelectorAll("details.section").forEach((node) => {
    node.addEventListener("toggle", () => {
      enforceSideSoloForGroup(node);
      persistSettings();
    });
  });
  hardenClickableTextTargets();
  setupSideGroupContextMenu();
  setupSideMeterFloating();
  if (el.bandplanRegion) el.bandplanRegion.addEventListener("change", resetBandplanToSelectedDefaults);
  if (el.bandplanUkDefaultsButton) el.bandplanUkDefaultsButton.addEventListener("click", resetBandplanToSelectedDefaults);
  document.querySelectorAll("[data-band-key]").forEach((button) => {
    button.addEventListener("click", () => tuneToBand(button.dataset.bandKey || ""));
  });
  window.addEventListener("resize", () => scheduleRender(RENDER_DIRTY_ALL));
  document.addEventListener("visibilitychange", () => {
    if (document.hidden) disarmBrowserVox(); // MW0LGE(ai)
    if (!document.hidden && state.renderDirtyFlags) scheduleRender(RENDER_DIRTY_ALL);
  });
  window.addEventListener("pagehide", stopTxAudioForPageExit);
  window.addEventListener("beforeunload", stopTxAudioForPageExit);
  el.audioCanvas.addEventListener("pointerdown", audioPointerDown);
  el.audioCanvas.addEventListener("pointermove", audioPointerMove);
  el.audioCanvas.addEventListener("pointerup", audioPointerUp);
  el.audioCanvas.addEventListener("pointercancel", audioPointerUp);
  [el.rfCanvas, el.rfFrequencyCanvas, el.rfWaterfallOverlay].forEach(hookRfCanvasEvents);
}
