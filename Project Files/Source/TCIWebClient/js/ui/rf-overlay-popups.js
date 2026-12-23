/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

"use strict";

function positionBandPopup(channelIndex) {
  const refs = getOverlayRefs(channelIndex);
  const bandButton = getOverlayBandButton(channelIndex);
  if (!refs.panel || !refs.bandPopup || !bandButton) return;
  const panelRect = refs.panel.getBoundingClientRect();
  const buttonRect = bandButton.getBoundingClientRect();
  const popupWidth = refs.bandPopup.offsetWidth || 188;
  let left = Math.round(buttonRect.left - panelRect.left);
  const top = Math.round(buttonRect.bottom - panelRect.top + 5);
  left = clamp(left, 6, Math.max(6, Math.round(panelRect.width - popupWidth - 6)));
  refs.panel.style.setProperty("--band-popup-left", `${left}px`);
  refs.panel.style.setProperty("--band-popup-top", `${top}px`);
}

function hideAllBandPopups() {
  hideOverlayPopups("band");
}

function toggleBandPopup(channelIndex, event) {
  toggleConfiguredOverlayPopup("band", channelIndex, event);
}

function getOverlayPopupSuppressKey(kind, channelIndex) {
  return `${kind}:${channelIndex}`;
}

function toggleOverlayPopupFromPointer(kind, channelIndex, event, toggleFunction) {
  if (!isPrimaryOverlayPointerEvent(event)) return;
  state.overlayPopupClickSuppressUntilAt[getOverlayPopupSuppressKey(kind, channelIndex)] = performance.now() + 450;
  toggleFunction(channelIndex, event);
}

function toggleOverlayPopupFromClick(kind, channelIndex, event, toggleFunction) {
  const key = getOverlayPopupSuppressKey(kind, channelIndex);
  if (state.overlayPopupClickSuppressUntilAt[key] && performance.now() < state.overlayPopupClickSuppressUntilAt[key]) {
    if (event) stopOverlayPointerEvent(event);
    return;
  }
  toggleFunction(channelIndex, event);
}

function afterOverlayPopupShown(positionFunction, channelIndex) {
  positionFunction(channelIndex);
  requestAnimationFrame(() => positionFunction(channelIndex));
}

const OVERLAY_POPUP_CONFIG = {
  mode: { popup: "modePopup", active: "modeText", sync: syncRfOverlayModeOptions, position: positionModePopup },
  band: { popup: "bandPopup", activeGetter: getOverlayBandButton, sync: syncRfOverlayBandOptions, position: positionBandPopup },
  agc: { popup: "agcPopup", active: "agcButton", sync: syncRfOverlayAgcOptions, position: positionAgcPopup },
  audio: { popup: "audioPopup", active: "audioButton", sync: syncRfOverlayAudioOptions, position: positionAudioPopup },
  dsp: { popup: "dspPopup", active: "dspButton", sync: syncRfOverlayDspOptions, position: positionDspPopup },
  step: { popup: "stepPopup", active: "stepButton", sync: syncRfOverlayStepOptions, position: positionStepPopup, permission: "change_frequency" }
};

function getOverlayPopupConfig(kind) {
  return OVERLAY_POPUP_CONFIG[kind] || null;
}

function getOverlayPopupNode(refs, config) {
  return refs && config ? refs[config.popup] : null;
}

function getOverlayPopupActiveNode(refs, config, channelIndex) {
  if (!refs || !config) return null;
  if (config.activeGetter) return config.activeGetter(channelIndex);
  return refs[config.active] || null;
}

function hideOverlayPopup(kind, channelIndex) {
  const config = getOverlayPopupConfig(kind);
  const refs = getOverlayRefs(channelIndex);
  const popup = getOverlayPopupNode(refs, config);
  const activeNode = getOverlayPopupActiveNode(refs, config, channelIndex);
  if (popup) popup.hidden = true;
  if (activeNode) activeNode.classList.remove("active");
}

function hideOverlayPopups(kind) {
  for (const channelIndex of OVERLAY_CHANNELS) hideOverlayPopup(kind, channelIndex);
}

function hideAllOverlayPopups() {
  for (const kind of Object.keys(OVERLAY_POPUP_CONFIG)) hideOverlayPopups(kind);
}

function hideOverlayPopupsForChannel(channelIndex) {
  for (const kind of Object.keys(OVERLAY_POPUP_CONFIG)) hideOverlayPopup(kind, channelIndex);
}

function isOverlayPopupOpen(kind, channelIndex) {
  const config = getOverlayPopupConfig(kind);
  const popup = getOverlayPopupNode(getOverlayRefs(channelIndex), config);
  return !!popup && !popup.hidden;
}

function positionOpenOverlayPopups(channelIndex) {
  for (const kind of Object.keys(OVERLAY_POPUP_CONFIG)) {
    const config = getOverlayPopupConfig(kind);
    if (!config || !config.position || !isOverlayPopupOpen(kind, channelIndex)) continue;
    config.position(channelIndex);
  }
}

function toggleConfiguredOverlayPopup(kind, channelIndex, event) {
  if (event) stopOverlayPointerEvent(event);
  const config = getOverlayPopupConfig(kind);
  if (!config) return;
  if (config.permission && !requireUiPermission(config.permission)) return;
  const refs = getOverlayRefs(channelIndex);
  const popup = getOverlayPopupNode(refs, config);
  const activeNode = getOverlayPopupActiveNode(refs, config, channelIndex);
  if (!popup || !activeNode) return;
  if (config.sync) config.sync(channelIndex, true);
  const show = popup.hidden;
  hideAllOverlayPopups();
  popup.hidden = !show;
  activeNode.classList.toggle("active", show);
  if (show && config.position) afterOverlayPopupShown(config.position, channelIndex);
}

function hideAllStepPopups() {
  hideOverlayPopups("step");
}

function toggleStepPopup(channelIndex, event) {
  toggleConfiguredOverlayPopup("step", channelIndex, event);
}

function hideAllModePopups() {
  hideOverlayPopups("mode");
}

function hideAllAgcPopups() {
  hideOverlayPopups("agc");
}

function hideAllAudioPopups() {
  hideOverlayPopups("audio");
}

function hideAllDspPopups() {
  hideOverlayPopups("dsp");
}

function toggleModePopup(channelIndex, event) {
  toggleConfiguredOverlayPopup("mode", channelIndex, event);
}

function toggleModePopupFromPointer(channelIndex, event) {
  toggleOverlayPopupFromPointer("mode", channelIndex, event, toggleModePopup);
}

function toggleModePopupFromClick(channelIndex, event) {
  toggleOverlayPopupFromClick("mode", channelIndex, event, toggleModePopup);
}

function toggleBandPopupFromPointer(channelIndex, event) {
  toggleOverlayPopupFromPointer("band", channelIndex, event, toggleBandPopup);
}

function toggleBandPopupFromClick(channelIndex, event) {
  toggleOverlayPopupFromClick("band", channelIndex, event, toggleBandPopup);
}

function toggleAgcPopupFromClick(channelIndex, event) {
  toggleOverlayPopupFromClick("agc", channelIndex, event, toggleAgcPopup);
}

function toggleAgcPopupFromPointer(channelIndex, event) {
  toggleOverlayPopupFromPointer("agc", channelIndex, event, toggleAgcPopup);
}

function toggleAudioPopupFromClick(channelIndex, event) {
  toggleOverlayPopupFromClick("audio", channelIndex, event, toggleAudioPopup);
}

function toggleAudioPopupFromPointer(channelIndex, event) {
  toggleOverlayPopupFromPointer("audio", channelIndex, event, toggleAudioPopup);
}

function toggleDspPopupFromClick(channelIndex, event) {
  toggleOverlayPopupFromClick("dsp", channelIndex, event, toggleDspPopup);
}

function toggleDspPopupFromPointer(channelIndex, event) {
  toggleOverlayPopupFromPointer("dsp", channelIndex, event, toggleDspPopup);
}

function toggleStepPopupFromPointer(channelIndex, event) {
  toggleOverlayPopupFromPointer("step", channelIndex, event, toggleStepPopup);
}

function toggleStepPopupFromClick(channelIndex, event) {
  toggleOverlayPopupFromClick("step", channelIndex, event, toggleStepPopup);
}
