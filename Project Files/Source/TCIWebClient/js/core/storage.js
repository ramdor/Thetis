/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

"use strict";

function persistSectionStates(settings) {
  document.querySelectorAll("details.section").forEach((node, index) => {
    const key = node.id || `section-${index}`;
    settings[`section:${key}`] = node.open;
  });
}

function restoreSectionStates(settings) {
  document.querySelectorAll("details.section").forEach((node, index) => {
    const key = node.id || `section-${index}`;
    const settingKey = `section:${key}`;
    if (!(settingKey in settings)) return;
    node.open = !!settings[settingKey];
  });
}

function clearStoredSettings() {
  try {
    const keys = [];
    for (let index = 0; index < localStorage.length; index++) {
      const key = localStorage.key(index);
      if (key && key.indexOf("tci-html-settings") === 0) keys.push(key);
    }
    keys.forEach((key) => localStorage.removeItem(key));
  } catch {
  }
}

function persistSettings() {
  const settings = { __schema: SETTINGS_SCHEMA_VERSION };
  document.querySelectorAll("input, select").forEach((node) => {
    if (!node.id || node.dataset.noPersist === "1") return;
    if (node === el.endpoint && node.value === node.dataset.discovered) return; // MW0LGE(ai) Refresh automatic endpoints on reload.
    settings[node.id] = node.type === "checkbox" ? node.checked : node.value;
  });
  settings.overlayCollapsedA = !!state.overlayCollapsedA;
  settings.overlayCollapsedB = !!state.overlayCollapsedB;
  settings.sMeterDisplayMode = state.sMeterDisplayMode === "dbm" ? "dbm" : "sunit";
  settings.sMeterSignalSource = normalizeSmeterSignalSource(state.sMeterSignalSource);
  settings.rfSpectrumSplitPercent = clamp(state.rfSpectrumSplitPercent, 0, 100).toFixed(2);
  persistSideGroupOrders(settings);
  settings.sideControlsCollapsed = !!state.sideControlsCollapsed;
  settings.leftSideControlsCollapsed = !!state.leftSideControlsCollapsed;
  settings.sideMeterCollapsed = !!state.sideMeterCollapsed;
  settings.sideMeterFloating = !!state.sideMeterFloating;
  settings.sideMeterFloatingPositionUnits = "percent";
  settings.sideMeterFloatingLeft = clamp(Number(state.sideMeterFloatingLeftPercent) || 0, 0, 100).toFixed(4);
  settings.sideMeterFloatingTop = clamp(Number(state.sideMeterFloatingTopPercent) || 0, 0, 100).toFixed(4);
  settings.sideMeterFloatingWidth = Math.round(Number(state.sideMeterFloatingWidth) || 300);
  settings.sideMeterFloatingHeight = Math.round(Number(state.sideMeterFloatingHeight) || 118);
  settings.sideMeterFloatingSlot = state.sideMeterFloatingSlot === "waterfall" ? "waterfall" : "spectrum";
  settings.sideAudioCollapsed = !!state.sideAudioCollapsed;
  settings.sideLinkCollapsed = !!state.sideLinkCollapsed;
  settings.sideTopSoloMode = !!state.sideTopSoloMode;
  settings.sideBottomSoloMode = !!state.sideBottomSoloMode;
  settings.sideLeftTopSoloMode = !!state.sideLeftTopSoloMode;
  settings.sideLeftBottomSoloMode = !!state.sideLeftBottomSoloMode;
  settings.sideSplitPercent = clamp(state.sideSplitPercent, 15, 85).toFixed(3);
  settings.sideLeftSplitPercent = clamp(state.sideLeftSplitPercent, 15, 85).toFixed(3);
  settings.tuningDragStepHz = getTuningDragStepHz();
  settings.tuningMouseWheelStepHz = getTuningMouseWheelStepHz();
  settings.tuningSnapDragEnabled = !!state.tuningSnapDragEnabled;
  settings.tuningSnapMouseWheelEnabled = !!state.tuningSnapMouseWheelEnabled;
  settings.filterPresetsByMode = cloneFilterPresetsByMode(state.filterPresetsByMode);
  settings.filterSnapEnabled = !!state.filterSnapEnabled;
  settings.__audioStereoMigration = AUDIO_STEREO_MIGRATION_VERSION;
  persistSectionStates(settings);
  try {
    localStorage.setItem(SETTINGS_STORAGE_KEY, JSON.stringify(settings));
  } catch {
  }
}

function migrateBandplanDbmSettings(settings) {
  if (!settings) return;
  for (const band of getBandplanDefaults()) {
    const oldMinKey = bandInputId(band.key, "minDbm");
    const oldMaxKey = bandInputId(band.key, "maxDbm");
    const rxMinKey = bandInputId(band.key, "rxMinDbm");
    const rxMaxKey = bandInputId(band.key, "rxMaxDbm");
    const txMinKey = bandInputId(band.key, "txMinDbm");
    const txMaxKey = bandInputId(band.key, "txMaxDbm");
    if (oldMinKey in settings && !(rxMinKey in settings) && getBandplanInput(band.key, "rxMinDbm")) getBandplanInput(band.key, "rxMinDbm").value = settings[oldMinKey];
    if (oldMaxKey in settings && !(rxMaxKey in settings) && getBandplanInput(band.key, "rxMaxDbm")) getBandplanInput(band.key, "rxMaxDbm").value = settings[oldMaxKey];
    if (!(txMinKey in settings) && getBandplanInput(band.key, "txMinDbm")) getBandplanInput(band.key, "txMinDbm").value = String(getBandDefaultDbm(band, "txMinDbm", DEFAULT_TX_DISPLAY_MIN_DBM));
    if (!(txMaxKey in settings) && getBandplanInput(band.key, "txMaxDbm")) getBandplanInput(band.key, "txMaxDbm").value = String(getBandDefaultDbm(band, "txMaxDbm", DEFAULT_TX_DISPLAY_MAX_DBM));
  }
}

function restoreSettings() {
  let settings;
  try {
    settings = JSON.parse(localStorage.getItem(SETTINGS_STORAGE_KEY) || "null");
  } catch {
    clearStoredSettings();
    return;
  }
  if (!settings || settings.__schema !== SETTINGS_SCHEMA_VERSION) {
    clearStoredSettings();
    return;
  }
  document.querySelectorAll("input, select").forEach((node) => {
    if (!node.id || node.dataset.noPersist === "1" || !(node.id in settings)) return;
    if (node.type === "checkbox") node.checked = !!settings[node.id];
    else {
      node.value = settings[node.id];
      if (node === el.displayAvgTime || node === el.displayKeyframe) node.value = String(displayTimingValue(node));
      if (node.tagName === "SELECT" && node.selectedIndex < 0) {
        if (node === el.audioRate) node.value = "48000";
        else node.selectedIndex = 0;
      }
    }
  });
  migrateBandplanDbmSettings(settings);
  state.filterPresetsByMode = normalizeFilterPresetModeMap(settings.filterPresetsByMode);
  state.filterSnapEnabled = !!settings.filterSnapEnabled;
  state.overlayCollapsedA = !!settings.overlayCollapsedA;
  state.overlayCollapsedB = !!settings.overlayCollapsedB;
  applySideGroupOrders(settings);
  const sideSplitPercent = Number.parseFloat(settings.sideSplitPercent);
  if (Number.isFinite(sideSplitPercent)) state.sideSplitPercent = clamp(sideSplitPercent, 15, 85);
  const sideLeftSplitPercent = Number.parseFloat(settings.sideLeftSplitPercent);
  if (Number.isFinite(sideLeftSplitPercent)) state.sideLeftSplitPercent = clamp(sideLeftSplitPercent, 15, 85);
  applySideGroupSplitLayout();
  state.sideControlsCollapsed = !!settings.sideControlsCollapsed;
  state.leftSideControlsCollapsed = "leftSideControlsCollapsed" in settings ? !!settings.leftSideControlsCollapsed : true;
  applySideControlsCollapsedState(state.sideControlsCollapsed);
  applyLeftSideControlsCollapsedState(state.leftSideControlsCollapsed);
  state.sideMeterCollapsed = !!settings.sideMeterCollapsed;
  state.sideMeterFloating = !!settings.sideMeterFloating;
  if (settings.sideMeterFloatingPositionUnits === "percent") {
    const sideMeterFloatingLeftPercent = Number(settings.sideMeterFloatingLeft);
    const sideMeterFloatingTopPercent = Number(settings.sideMeterFloatingTop);
    state.sideMeterFloatingLeftPercent = Number.isFinite(sideMeterFloatingLeftPercent) ? clamp(sideMeterFloatingLeftPercent, 0, 100) : state.sideMeterFloatingLeftPercent;
    state.sideMeterFloatingTopPercent = Number.isFinite(sideMeterFloatingTopPercent) ? clamp(sideMeterFloatingTopPercent, 0, 100) : state.sideMeterFloatingTopPercent;
    state.sideMeterFloatingPositionMode = "percent";
  } else {
    state.sideMeterFloatingLeft = Number.isFinite(Number(settings.sideMeterFloatingLeft)) ? Number(settings.sideMeterFloatingLeft) : state.sideMeterFloatingLeft;
    state.sideMeterFloatingTop = Number.isFinite(Number(settings.sideMeterFloatingTop)) ? Number(settings.sideMeterFloatingTop) : state.sideMeterFloatingTop;
    state.sideMeterFloatingPositionMode = "pixel";
  }
  state.sideMeterFloatingWidth = Number.isFinite(Number(settings.sideMeterFloatingWidth)) ? Number(settings.sideMeterFloatingWidth) : state.sideMeterFloatingWidth;
  state.sideMeterFloatingHeight = Number.isFinite(Number(settings.sideMeterFloatingHeight)) ? Number(settings.sideMeterFloatingHeight) : state.sideMeterFloatingHeight;
  state.sideMeterFloatingSlot = settings.sideMeterFloatingSlot === "waterfall" ? "waterfall" : "spectrum";
  state.sideAudioCollapsed = !!settings.sideAudioCollapsed;
  state.sideLinkCollapsed = !!settings.sideLinkCollapsed;
  state.sideTopSoloMode = !!settings.sideTopSoloMode;
  state.sideBottomSoloMode = !!settings.sideBottomSoloMode;
  state.sideLeftTopSoloMode = !!settings.sideLeftTopSoloMode;
  state.sideLeftBottomSoloMode = !!settings.sideLeftBottomSoloMode;
  const legacyTuningStepHz = Number.parseInt(settings.tuningStepHz, 10);
  const storedTuningDragStepHz = Number.parseInt(settings.tuningDragStepHz, 10);
  const storedTuningMouseWheelStepHz = Number.parseInt(settings.tuningMouseWheelStepHz, 10);
  if (Number.isFinite(storedTuningDragStepHz)) state.tuningDragStepHz = normalizeTuningStepHz(storedTuningDragStepHz);
  else if (Number.isFinite(legacyTuningStepHz)) state.tuningDragStepHz = normalizeTuningStepHz(legacyTuningStepHz);
  if (Number.isFinite(storedTuningMouseWheelStepHz)) state.tuningMouseWheelStepHz = normalizeTuningStepHz(storedTuningMouseWheelStepHz);
  else if (Number.isFinite(legacyTuningStepHz)) state.tuningMouseWheelStepHz = normalizeTuningStepHz(legacyTuningStepHz);
  const legacyTuningSnapEnabled = !!settings.tuningSnapEnabled;
  state.tuningSnapDragEnabled = "tuningSnapDragEnabled" in settings ? !!settings.tuningSnapDragEnabled : legacyTuningSnapEnabled;
  state.tuningSnapMouseWheelEnabled = "tuningSnapMouseWheelEnabled" in settings ? !!settings.tuningSnapMouseWheelEnabled : legacyTuningSnapEnabled;
  applySidePaneCollapsedState("meter", state.sideMeterCollapsed);
  applySidePaneCollapsedState("audio", state.sideAudioCollapsed);
  applySidePaneCollapsedState("link", state.sideLinkCollapsed);
  restoreSectionStates(settings);
  enforceSideSoloModes();
  applyAudioProfileControls(true);
  if (settings.__audioStereoMigration !== AUDIO_STEREO_MIGRATION_VERSION) {
    el.audioChannels.value = "1";
  }
  state.sMeterDisplayMode = settings.sMeterDisplayMode === "dbm" ? "dbm" : "sunit";
  state.sMeterSignalSource = normalizeSmeterSignalSource(settings.sMeterSignalSource);
  syncSideMeterSourceButtons();
  const splitPercent = Number.parseFloat(settings.rfSpectrumSplitPercent);
  if (Number.isFinite(splitPercent)) state.rfSpectrumSplitPercent = clamp(splitPercent, 0, 100);
  if (typeof syncViewOptionSliderOutputs === "function") syncViewOptionSliderOutputs();
}
