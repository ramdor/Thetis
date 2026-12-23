/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

"use strict";

function getSelectedBandplanRegion() {
  if (el.bandplanRegion && el.bandplanRegion.value) return el.bandplanRegion.value;
  return BANDPLAN_DEFAULT_REGION;
}

function getBandplanDefaults(region) {
  const selectedRegion = region || getSelectedBandplanRegion();
  return BANDPLAN_DEFAULTS[selectedRegion] || BANDPLAN_DEFAULTS[BANDPLAN_DEFAULT_REGION];
}

function getBandplanDefault(key) {
  return getBandplanDefaults().find((band) => band.key === key) || null;
}

function bandInputId(key, side) {
  return `bandplan_${key}_${side}`;
}

function getBandplanInput(key, side) {
  return $(bandInputId(key, side));
}

function getBandDefaultDbm(band, side, fallback) {
  const value = Number(band && band[side]);
  return Number.isFinite(value) ? value : fallback;
}

function isCatchAllBand(band) {
  return !!(band && (band.catchAll || String(band.key || "").toUpperCase() === "GEN"));
}

function getConfiguredBandDbmRange(key, band, bank) {
  const fallbackMin = bank === "tx" ? DEFAULT_TX_DISPLAY_MIN_DBM : DEFAULT_DISPLAY_MIN_DBM;
  const fallbackMax = bank === "tx" ? DEFAULT_TX_DISPLAY_MAX_DBM : DEFAULT_DISPLAY_MAX_DBM;
  const minDefault = getBandDefaultDbm(band, `${bank}MinDbm`, getBandDefaultDbm(band, "minDbm", fallbackMin));
  const maxDefault = getBandDefaultDbm(band, `${bank}MaxDbm`, getBandDefaultDbm(band, "maxDbm", fallbackMax));
  return normalizeDisplayDbmRange(floatValue(getBandplanInput(key, `${bank}MinDbm`), minDefault), floatValue(getBandplanInput(key, `${bank}MaxDbm`), maxDefault));
}

function getConfiguredBandWaterfallOffsets(key, bank) {
  const lowInput = getBandplanInput(key, `${bank}WaterfallLowOffset`);
  const highInput = getBandplanInput(key, `${bank}WaterfallHighOffset`);
  return {
    lowOffset: clamp(lowInput ? floatValue(lowInput, 0) : 0, WATERFALL_OFFSET_MIN_DB, WATERFALL_OFFSET_MAX_DB),
    highOffset: clamp(highInput ? floatValue(highInput, 0) : 0, WATERFALL_OFFSET_MIN_DB, WATERFALL_OFFSET_MAX_DB)
  };
}

function getConfiguredBand(key) {
  const band = getBandplanDefault(key);
  if (!band) return null;
  const rxDbmRange = getConfiguredBandDbmRange(key, band, "rx");
  const txDbmRange = getConfiguredBandDbmRange(key, band, "tx");
  const rxWaterfallOffsets = getConfiguredBandWaterfallOffsets(key, "rx");
  const txWaterfallOffsets = getConfiguredBandWaterfallOffsets(key, "tx");
  if (isCatchAllBand(band)) {
    return {
      key: band.key,
      group: band.group || "",
      buttonLabel: band.buttonLabel,
      displayLabel: band.displayLabel,
      lowHz: 0,
      highHz: 0,
      centerHz: 0,
      catchAll: true,
      minDbm: rxDbmRange.minDb,
      maxDbm: rxDbmRange.maxDb,
      rxMinDbm: rxDbmRange.minDb,
      rxMaxDbm: rxDbmRange.maxDb,
      txMinDbm: txDbmRange.minDb,
      txMaxDbm: txDbmRange.maxDb,
      rxWaterfallLowOffset: rxWaterfallOffsets.lowOffset,
      rxWaterfallHighOffset: rxWaterfallOffsets.highOffset,
      txWaterfallLowOffset: txWaterfallOffsets.lowOffset,
      txWaterfallHighOffset: txWaterfallOffsets.highOffset
    };
  }
  const lowInput = getBandplanInput(key, "low");
  const highInput = getBandplanInput(key, "high");
  let lowHz = intValue(lowInput, band.lowHz);
  let highHz = intValue(highInput, band.highHz);
  if (highHz < lowHz) {
    const swap = lowHz;
    lowHz = highHz;
    highHz = swap;
  }
  return {
    key: band.key,
    group: band.group || "",
    buttonLabel: band.buttonLabel,
    displayLabel: band.displayLabel,
    lowHz,
    highHz,
    centerHz: Math.round((lowHz + highHz) / 2),
    catchAll: false,
    minDbm: rxDbmRange.minDb,
    maxDbm: rxDbmRange.maxDb,
    rxMinDbm: rxDbmRange.minDb,
    rxMaxDbm: rxDbmRange.maxDb,
    txMinDbm: txDbmRange.minDb,
    txMaxDbm: txDbmRange.maxDb,
    rxWaterfallLowOffset: rxWaterfallOffsets.lowOffset,
    rxWaterfallHighOffset: rxWaterfallOffsets.highOffset,
    txWaterfallLowOffset: txWaterfallOffsets.lowOffset,
    txWaterfallHighOffset: txWaterfallOffsets.highOffset
  };
}

function getConfiguredBands() {
  return getBandplanDefaults().map((band) => getConfiguredBand(band.key)).filter(Boolean);
}

function getBandForFrequency(frequencyHz) {
  const frequency = Math.round(Number(frequencyHz) || 0);
  const bands = getConfiguredBands();
  for (const band of bands) {
    if (isCatchAllBand(band)) continue;
    if (frequency > 0 && frequency >= band.lowHz && frequency <= band.highHz) return band;
  }
  return bands.find((band) => isCatchAllBand(band)) || null;
}

function getOverlayBandFrequencyHz(channelIndex) {
  const index = Number.isFinite(channelIndex) ? channelIndex : channel();
  if (index === channel()) return getRxRfTunedFrequencyHz();
  if (index >= 0 && index < state.vfoByChannel.length && state.hasVfoByChannel[index]) return state.vfoByChannel[index];
  return 0;
}

function createBandplanNumberField(band, side, labelText, value, min, step, max = null) {
  const field = document.createElement("div");
  field.className = "field";
  const label = document.createElement("label");
  label.setAttribute("for", bandInputId(band.key, side));
  label.textContent = labelText;
  const input = document.createElement("input");
  input.id = bandInputId(band.key, side);
  input.type = "number";
  input.value = String(value);
  input.min = String(min);
  if (max !== null) input.max = String(max);
  input.step = String(step);
  input.inputMode = side === "low" || side === "high" ? "numeric" : "decimal";
  field.appendChild(label);
  field.appendChild(input);
  return { field, input };
}

function createBandplanCheckboxField(band, side, labelText, checked) {
  const label = document.createElement("label");
  label.className = "check-row";
  const input = document.createElement("input");
  input.id = bandInputId(band.key, side);
  input.type = "checkbox";
  input.checked = !!checked;
  input.dataset.viewOptionControl = "1";
  const text = document.createElement("span");
  text.textContent = labelText;
  label.appendChild(input);
  label.appendChild(text);
  return { field: label, input };
}

function formatViewOptionOffset(value) {
  const rounded = Math.round(Number(value) || 0);
  return `${rounded > 0 ? "+" : ""}${rounded} dB`;
}

function createBandplanRangeField(band, side, labelText, value, min, max, step) {
  const field = document.createElement("div");
  field.className = "field view-options-slider-field";
  const label = document.createElement("label");
  label.setAttribute("for", bandInputId(band.key, side));
  const labelSpan = document.createElement("span");
  labelSpan.textContent = labelText;
  const output = document.createElement("output");
  output.id = `${bandInputId(band.key, side)}_value`;
  output.textContent = formatViewOptionOffset(value);
  const input = document.createElement("input");
  input.id = bandInputId(band.key, side);
  input.type = "range";
  input.value = String(value);
  input.min = String(min);
  input.max = String(max);
  input.step = String(step);
  input.dataset.viewOptionControl = "1";
  bindRangeSliderVisual(input);
  input.addEventListener("input", () => {
    output.textContent = formatViewOptionOffset(input.value);
    refreshViewOptionsWaterfallOffsetChange(false);
  });
  input.addEventListener("change", () => {
    output.textContent = formatViewOptionOffset(input.value);
    refreshViewOptionsWaterfallOffsetChange(true);
  });
  label.appendChild(labelSpan);
  label.appendChild(output);
  field.appendChild(label);
  field.appendChild(input);
  return { field, input, output };
}

function refreshBandplanAfterConfigChange() {
  syncViewOptionSliderOutputs();
  persistSettings();
  updateBandButtons();
  state.overlayStateKey = "";
  state.overlayStateKeyB = "";
  state.overlayBandOptionsKey = "";
  state.overlayBandOptionsKeyB = "";
  state.activeBandDbmKey = "";
  applyDbmRangeForActiveBand(true);
  scheduleRender();
}

function markViewOptionControls(fields) {
  fields.forEach((field) => {
    if (field && field.input) field.input.dataset.viewOptionControl = "1";
  });
}

function syncViewOptionSliderOutputs() {
  if (!el.viewOptionsRows) return;
  el.viewOptionsRows.querySelectorAll("input[type='range'][data-view-option-control='1']").forEach((input) => {
    const output = $(`${input.id}_value`);
    if (output) output.textContent = formatViewOptionOffset(input.value);
    updateRangeSliderVisual(input);
  });
}

function refreshViewOptionsWaterfallOffsetChange(shouldPersist) {
  syncViewOptionSliderOutputs();
  if (shouldPersist) persistSettings();
  scheduleRender(RENDER_DIRTY_RF);
}

function getActiveWaterfallOffsets(bank = getActiveDisplayDbmBank()) {
  const safeBank = bank === "tx" ? "tx" : "rx";
  const band = getBandForFrequency(getActiveBandFrequencyHz(safeBank));
  if (!band) return { lowOffset: 0, highOffset: 0 };
  return {
    lowOffset: clamp(Number(band[`${safeBank}WaterfallLowOffset`]) || 0, WATERFALL_OFFSET_MIN_DB, WATERFALL_OFFSET_MAX_DB),
    highOffset: clamp(Number(band[`${safeBank}WaterfallHighOffset`]) || 0, WATERFALL_OFFSET_MIN_DB, WATERFALL_OFFSET_MAX_DB)
  };
}

function applyNoiseFloorFollowIfNeeded(noiseFloorDbm) {
  if (!canUsePermission("change_display") || !Number.isFinite(noiseFloorDbm) || getActiveDisplayDbmBank() !== "rx") return false;
  const band = getBandForFrequency(getActiveBandFrequencyHz("rx"));
  if (!band) return false;
  const followInput = getBandplanInput(band.key, "rxFollowNoiseFloor");
  if (!followInput || !followInput.checked) return false;
  const minInput = getBandplanInput(band.key, "rxMinDbm");
  const maxInput = getBandplanInput(band.key, "rxMaxDbm");
  if (!minInput || !maxInput) return false;
  const offsetInput = getBandplanInput(band.key, "rxNoiseFloorOffset");
  const maintainInput = getBandplanInput(band.key, "rxFollowNoiseFloorMaintainDelta");
  const offset = clamp(offsetInput ? floatValue(offsetInput, 0) : 0, -24, 24);
  if (offsetInput && String(offsetInput.value) !== String(offset)) offsetInput.value = String(offset);
  const currentMin = floatValue(minInput, band.rxMinDbm);
  const currentMax = floatValue(maxInput, band.rxMaxDbm);
  const targetMin = noiseFloorDbm - offset;
  const targetMax = maintainInput && maintainInput.checked ? currentMax + (targetMin - currentMin) : currentMax;
  const normalized = normalizeDisplayDbmRange(targetMin, targetMax);
  if (Math.abs(normalized.minDb - currentMin) < 0.001 && Math.abs(normalized.maxDb - currentMax) < 0.001) return false;
  minInput.value = normalized.minDb.toFixed(1);
  maxInput.value = normalized.maxDb.toFixed(1);
  sendDisplayDbmRange(normalized.minDb, normalized.maxDb, true);
  return true;
}

function refreshNoiseFloorFollowOptionChange() {
  persistSettings();
  if (state.hasNoiseFloorDbm) applyNoiseFloorFollowIfNeeded(state.noiseFloorDbm);
  scheduleRender(RENDER_DIRTY_RF);
}

function copyViewOptionInputValue(sourceKey, targetKey, side) {
  const sourceInput = getBandplanInput(sourceKey, side);
  const targetInput = getBandplanInput(targetKey, side);
  if (!sourceInput || !targetInput) return;
  if (sourceInput.type === "checkbox") targetInput.checked = sourceInput.checked;
  else targetInput.value = sourceInput.value;
}

function copyViewOptionsToAllBands(sourceKey) {
  const fields = [
    "rxMinDbm",
    "rxMaxDbm",
    "txMinDbm",
    "txMaxDbm",
    "rxFollowNoiseFloor",
    "rxNoiseFloorOffset",
    "rxFollowNoiseFloorMaintainDelta",
    "rxWaterfallLowOffset",
    "rxWaterfallHighOffset",
    "txWaterfallLowOffset",
    "txWaterfallHighOffset"
  ];
  for (const band of getBandplanDefaults()) {
    if (!band || band.key === sourceKey) continue;
    fields.forEach((field) => copyViewOptionInputValue(sourceKey, band.key, field));
  }
  syncViewOptionSliderOutputs();
  persistSettings();
  updateBandButtons();
  state.overlayStateKey = "";
  state.overlayStateKeyB = "";
  state.overlayBandOptionsKey = "";
  state.overlayBandOptionsKeyB = "";
  state.activeBandDbmKey = "";
  applyDbmRangeForActiveBand(true);
  scheduleRender(RENDER_DIRTY_RF);
}

function createBandGroupHeading(text, className) {
  const heading = document.createElement("div");
  heading.className = className;
  heading.textContent = text;
  return heading;
}

function buildBandplanConfigControls() {
  if (!el.bandplanRows) return;
  el.bandplanRows.innerHTML = "";
  let currentGroup = "";
  for (const band of getBandplanDefaults()) {
    const group = band.group || "Other";
    if (group !== currentGroup) {
      currentGroup = group;
      el.bandplanRows.appendChild(createBandGroupHeading(group, "bandplan-group-heading"));
      if (!isCatchAllBand(band)) {
        const headerRow = document.createElement("div");
        headerRow.className = "bandplan-header-row";
        ["", "Low Hz", "High Hz"].forEach((text) => {
          const header = document.createElement("span");
          header.textContent = text;
          headerRow.appendChild(header);
        });
        el.bandplanRows.appendChild(headerRow);
      }
    }
    if (isCatchAllBand(band)) {
      const row = document.createElement("div");
      row.className = "bandplan-catchall-row";
      const label = document.createElement("span");
      label.textContent = band.displayLabel;
      const info = document.createElement("span");
      info.textContent = "Outside configured band ranges";
      row.appendChild(label);
      row.appendChild(info);
      el.bandplanRows.appendChild(row);
      continue;
    }
    const row = document.createElement("div");
    row.className = "bandplan-row";
    const rangeRow = document.createElement("div");
    rangeRow.className = "bandplan-range-row";
    const label = document.createElement("span");
    label.textContent = band.displayLabel;
    const low = createBandplanNumberField(band, "low", "Low Hz", band.lowHz, 0, 1);
    const high = createBandplanNumberField(band, "high", "High Hz", band.highHz, 0, 1);
    [low.input, high.input].forEach((input) => {
      input.addEventListener("change", refreshBandplanAfterConfigChange);
    });
    rangeRow.appendChild(label);
    rangeRow.appendChild(low.field);
    rangeRow.appendChild(high.field);
    row.appendChild(rangeRow);
    el.bandplanRows.appendChild(row);
  }
}

function getCurrentViewOptionsBand() {
  const frequencyHz = getActiveBandFrequencyHz(getActiveDisplayDbmBank()) || getRfCenterFrequencyHz() || intValue(el.frequency, 0);
  return getBandForFrequency(frequencyHz);
}

function updateViewOptionsBandText(band) {
  const node = $("viewOptionsBandText");
  if (!node) return;
  setTextIfChanged(node, band ? band.displayLabel : "GEN");
}

function syncViewOptionsCurrentBand(force = false) {
  if (!el.viewOptionsRows) return;
  const band = getCurrentViewOptionsBand();
  updateViewOptionsBandText(band);
  const bandKey = band ? band.key : "GEN";
  if (!force && state.viewOptionsBandKey === bandKey) return;
  state.viewOptionsBandKey = bandKey;
  const activeHost = $("viewOptionsActiveBand");
  const storage = $("viewOptionsStorage");
  const empty = $("viewOptionsEmpty");
  if (!activeHost || !storage) return;
  const wrappers = Array.from(el.viewOptionsRows.querySelectorAll("[data-view-options-band-key]"));
  for (const wrapper of wrappers) {
    wrapper.hidden = true;
    if (wrapper.parentNode !== storage) storage.appendChild(wrapper);
  }
  const wrapper = band ? $(`viewOptionsBand_${band.key}`) : null;
  if (wrapper) {
    wrapper.hidden = false;
    activeHost.appendChild(wrapper);
    if (empty) empty.hidden = true;
  } else if (empty) {
    empty.hidden = false;
  }
}

function buildViewOptionsControls() {
  if (!el.viewOptionsRows) return;
  el.viewOptionsRows.innerHTML = "";
  const activeHost = document.createElement("div");
  activeHost.id = "viewOptionsActiveBand";
  activeHost.className = "view-options-active-band";
  const empty = document.createElement("div");
  empty.id = "viewOptionsEmpty";
  empty.className = "view-options-empty";
  empty.textContent = "No band specific dBm settings for this frequency.";
  empty.hidden = true;
  const storage = document.createElement("div");
  storage.id = "viewOptionsStorage";
  storage.hidden = true;
  for (const band of getBandplanDefaults()) {
    const wrapper = document.createElement("div");
    wrapper.className = "view-options-band-controls";
    wrapper.id = `viewOptionsBand_${band.key}`;
    wrapper.dataset.viewOptionsBandKey = band.key;
    wrapper.hidden = true;
    const row = document.createElement("div");
    row.className = "view-options-dbm-row";
    const rxMinDbm = createBandplanNumberField(band, "rxMinDbm", "RdBm Min", getBandDefaultDbm(band, "rxMinDbm", getBandDefaultDbm(band, "minDbm", DEFAULT_DISPLAY_MIN_DBM)), -200, 1);
    const rxMaxDbm = createBandplanNumberField(band, "rxMaxDbm", "RdBm Max", getBandDefaultDbm(band, "rxMaxDbm", getBandDefaultDbm(band, "maxDbm", DEFAULT_DISPLAY_MAX_DBM)), -200, 1);
    const txMinDbm = createBandplanNumberField(band, "txMinDbm", "TdBm Min", getBandDefaultDbm(band, "txMinDbm", getBandDefaultDbm(band, "minDbm", DEFAULT_TX_DISPLAY_MIN_DBM)), -200, 1);
    const txMaxDbm = createBandplanNumberField(band, "txMaxDbm", "TdBm Max", getBandDefaultDbm(band, "txMaxDbm", getBandDefaultDbm(band, "maxDbm", DEFAULT_TX_DISPLAY_MAX_DBM)), -200, 1);
    markViewOptionControls([rxMinDbm, rxMaxDbm, txMinDbm, txMaxDbm]);
    [rxMinDbm.input, rxMaxDbm.input, txMinDbm.input, txMaxDbm.input].forEach((input) => {
      input.addEventListener("change", refreshBandplanAfterConfigChange);
    });
    row.appendChild(rxMinDbm.field);
    row.appendChild(rxMaxDbm.field);
    row.appendChild(txMinDbm.field);
    row.appendChild(txMaxDbm.field);
    const followRow = document.createElement("div");
    followRow.className = "view-options-follow-row";
    const followNoiseFloor = createBandplanCheckboxField(band, "rxFollowNoiseFloor", "RdBm Min follows Noise Floor", false);
    const noiseFloorOffset = createBandplanNumberField(band, "rxNoiseFloorOffset", "NF offset dB", 0, -24, 1, 24);
    const maintainDelta = createBandplanCheckboxField(band, "rxFollowNoiseFloorMaintainDelta", "Maintain delta", false);
    markViewOptionControls([noiseFloorOffset]);
    [followNoiseFloor.input, noiseFloorOffset.input, maintainDelta.input].forEach((input) => {
      input.addEventListener("change", refreshNoiseFloorFollowOptionChange);
    });
    followRow.appendChild(followNoiseFloor.field);
    followRow.appendChild(noiseFloorOffset.field);
    followRow.appendChild(maintainDelta.field);
    const waterfallRow = document.createElement("div");
    waterfallRow.className = "view-options-waterfall-row";
    const rxWaterfallLow = createBandplanRangeField(band, "rxWaterfallLowOffset", "RX waterfall low", 0, WATERFALL_OFFSET_MIN_DB, WATERFALL_OFFSET_MAX_DB, 1);
    const rxWaterfallHigh = createBandplanRangeField(band, "rxWaterfallHighOffset", "RX waterfall high", 0, WATERFALL_OFFSET_MIN_DB, WATERFALL_OFFSET_MAX_DB, 1);
    const txWaterfallLow = createBandplanRangeField(band, "txWaterfallLowOffset", "TX waterfall low", 0, WATERFALL_OFFSET_MIN_DB, WATERFALL_OFFSET_MAX_DB, 1);
    const txWaterfallHigh = createBandplanRangeField(band, "txWaterfallHighOffset", "TX waterfall high", 0, WATERFALL_OFFSET_MIN_DB, WATERFALL_OFFSET_MAX_DB, 1);
    waterfallRow.appendChild(rxWaterfallLow.field);
    waterfallRow.appendChild(rxWaterfallHigh.field);
    waterfallRow.appendChild(txWaterfallLow.field);
    waterfallRow.appendChild(txWaterfallHigh.field);
    const copyRow = document.createElement("div");
    copyRow.className = "view-options-copy-row";
    const copyButton = document.createElement("button");
    copyButton.type = "button";
    copyButton.className = "view-options-copy-button";
    copyButton.textContent = "Copy to all bands";
    copyButton.addEventListener("click", () => {
      showYesNoPrompt("Do you want to copy to all bands?", () => copyViewOptionsToAllBands(band.key));
    });
    copyRow.appendChild(copyButton);
    wrapper.appendChild(row);
    wrapper.appendChild(followRow);
    wrapper.appendChild(waterfallRow);
    wrapper.appendChild(copyRow);
    storage.appendChild(wrapper);
  }
  el.viewOptionsRows.appendChild(activeHost);
  el.viewOptionsRows.appendChild(empty);
  el.viewOptionsRows.appendChild(storage);
  state.viewOptionsBandKey = "";
  syncViewOptionsCurrentBand(true);
}

function resetBandplanToSelectedDefaults() {
  const region = getSelectedBandplanRegion();
  for (const band of getBandplanDefaults(region)) {
    const lowInput = getBandplanInput(band.key, "low");
    const highInput = getBandplanInput(band.key, "high");
    const rxMinDbmInput = getBandplanInput(band.key, "rxMinDbm");
    const rxMaxDbmInput = getBandplanInput(band.key, "rxMaxDbm");
    const txMinDbmInput = getBandplanInput(band.key, "txMinDbm");
    const txMaxDbmInput = getBandplanInput(band.key, "txMaxDbm");
    const followNoiseFloorInput = getBandplanInput(band.key, "rxFollowNoiseFloor");
    const noiseFloorOffsetInput = getBandplanInput(band.key, "rxNoiseFloorOffset");
    const maintainDeltaInput = getBandplanInput(band.key, "rxFollowNoiseFloorMaintainDelta");
    const rxWaterfallLowInput = getBandplanInput(band.key, "rxWaterfallLowOffset");
    const rxWaterfallHighInput = getBandplanInput(band.key, "rxWaterfallHighOffset");
    const txWaterfallLowInput = getBandplanInput(band.key, "txWaterfallLowOffset");
    const txWaterfallHighInput = getBandplanInput(band.key, "txWaterfallHighOffset");
    if (lowInput) lowInput.value = String(band.lowHz);
    if (highInput) highInput.value = String(band.highHz);
    if (rxMinDbmInput) rxMinDbmInput.value = String(getBandDefaultDbm(band, "rxMinDbm", getBandDefaultDbm(band, "minDbm", DEFAULT_DISPLAY_MIN_DBM)));
    if (rxMaxDbmInput) rxMaxDbmInput.value = String(getBandDefaultDbm(band, "rxMaxDbm", getBandDefaultDbm(band, "maxDbm", DEFAULT_DISPLAY_MAX_DBM)));
    if (txMinDbmInput) txMinDbmInput.value = String(getBandDefaultDbm(band, "txMinDbm", getBandDefaultDbm(band, "minDbm", DEFAULT_TX_DISPLAY_MIN_DBM)));
    if (txMaxDbmInput) txMaxDbmInput.value = String(getBandDefaultDbm(band, "txMaxDbm", getBandDefaultDbm(band, "maxDbm", DEFAULT_TX_DISPLAY_MAX_DBM)));
    if (followNoiseFloorInput) followNoiseFloorInput.checked = false;
    if (noiseFloorOffsetInput) noiseFloorOffsetInput.value = "0";
    if (maintainDeltaInput) maintainDeltaInput.checked = false;
    if (rxWaterfallLowInput) rxWaterfallLowInput.value = "0";
    if (rxWaterfallHighInput) rxWaterfallHighInput.value = "0";
    if (txWaterfallLowInput) txWaterfallLowInput.value = "0";
    if (txWaterfallHighInput) txWaterfallHighInput.value = "0";
  }
  if (el.bandplanRegion) el.bandplanRegion.value = region;
  syncViewOptionSliderOutputs();
  persistSettings();
  updateBandButtons();
  state.overlayStateKey = "";
  state.overlayStateKeyB = "";
  state.overlayBandOptionsKey = "";
  state.overlayBandOptionsKeyB = "";
  state.activeBandDbmKey = "";
  applyDbmRangeForActiveBand(true);
  scheduleRender();
}

function getCommandChannelForIf(targetChannel) {
  const channelIndex = Number.isFinite(targetChannel) ? targetChannel : channel();
  if (receiver() === 1) return 0;
  return channelIndex;
}

function applyLocalBandCentreTune(frequencyHz, targetChannel) {
  const clamped = Math.max(0, Math.round(frequencyHz));
  const channelIndex = Number.isFinite(targetChannel) ? targetChannel : channel();
  const serverState = getServerDisplayFrequencyState(channelIndex);
  const ifOffsetHz = serverState.hasIf ? serverState.ifOffsetHz : null;
  const vfoHz = serverState.hasIf ? Math.max(0, Math.round(clamped + ifOffsetHz)) : clamped;
  setFrequencyDragOverride("dds", channelIndex, clamped, vfoHz, ifOffsetHz, RF_FREQUENCY_DRAG_RELEASE_HOLDOFF_MS);
  if (channelIndex === channel()) el.frequency.value = String(vfoHz);
}

async function sendBandCentreTune(frequencyHz, targetChannel) {
  if (!requireUiPermission("change_frequency")) return;
  const rx = receiver();
  const commandChannel = getCommandChannelForIf(targetChannel);
  const clamped = Math.max(0, Math.round(frequencyHz));
  if (!state.connected || !state.socket || state.socket.readyState !== WebSocket.OPEN) return;
  await sendCoalescedTciCommand(
    `DDS:${rx}`,
    "DDS",
    [rx, clamped],
    COALESCED_FAST_COMMAND_INTERVAL_MS,
    true
  );
  if (el.rfMode.value === "Display") {
    sendCoalescedTciCommand(
      `DISPLAY_ZOOM:${rx}`,
      "DISPLAY_ZOOM",
      [rx, state.displayZoomSlider.toFixed(5).replace(/0+$/, "").replace(/\.$/, ".0"), clamped],
      COALESCED_DISPLAY_COMMAND_INTERVAL_MS,
      true
    );
  }
}

function tuneToBand(key, targetChannel = channel()) {
  if (!requireUiPermission("change_frequency")) return;
  const band = getConfiguredBand(key);
  if (!band || isCatchAllBand(band)) return;
  const channelIndex = Number.isFinite(targetChannel) ? targetChannel : channel();
  applyLocalBandCentreTune(band.centerHz, channelIndex);
  persistSettings();
  if (state.connected) void sendBandCentreTune(band.centerHz, channelIndex);
  if (channelIndex === channel()) {
    state.activeBandDbmKey = "";
    applyDbmRangeForActiveBand(true);
  }
  updateBandButtons();
  syncRfOverlayBandOptions(channelIndex, true);
  scheduleRender();
}

function syncRfOverlayBandOptions(channelIndex, force = false, activeFrequencyHz = null) {
  const refs = getOverlayRefs(channelIndex);
  if (!refs.bandPopup) return;
  const bands = getConfiguredBands();
  const activeBandFrequencyHz = activeFrequencyHz || getOverlayBandFrequencyHz(channelIndex);
  const activeBand = getBandForFrequency(activeBandFrequencyHz);
  const activeKey = activeBand ? activeBand.key : "";
  const key = `${activeKey}|${bands.map((band) => `${band.key}:${band.group || ""}:${band.lowHz}:${band.highHz}:${isCatchAllBand(band) ? 1 : 0}`).join("|")}`;
  const stateKeyName = channelIndex === 1 ? "overlayBandOptionsKeyB" : "overlayBandOptionsKey";
  if (!force && state[stateKeyName] === key && refs.bandPopup.dataset.renderKey === key) return;
  state[stateKeyName] = key;
  refs.bandPopup.dataset.renderKey = key;
  refs.bandPopup.innerHTML = "";
  let currentGroup = "";
  for (const band of bands) {
    const group = band.group || "Other";
    if (group !== currentGroup) {
      currentGroup = group;
      refs.bandPopup.appendChild(createBandGroupHeading(group, "rf-overlay-band-heading"));
    }
    const button = document.createElement("button");
    button.type = "button";
    setClickableText(button, band.displayLabel);
    button.dataset.bandKey = band.key;
    button.title = isCatchAllBand(band) ? "Outside configured band ranges" : `${band.displayLabel} ${formatHz(band.lowHz)} to ${formatHz(band.highHz)}`;
    button.classList.toggle("active", band.key === activeKey);
    button.addEventListener("pointerdown", (event) => {
      stopOverlayPointerEvent(event);
    });
    button.addEventListener("click", (event) => {
      stopOverlayPointerEvent(event);
      if (!isCatchAllBand(band)) tuneToBand(band.key, channelIndex);
      refs.bandPopup.hidden = true;
      const bandButton = getOverlayBandButton(channelIndex);
      if (bandButton) bandButton.classList.remove("active");
    });
    refs.bandPopup.appendChild(button);
  }
}

function getOverlayBandButton(channelIndex) {
  const refs = getOverlayRefs(channelIndex);
  if (!refs.stateRow) return null;
  return refs.stateRow.querySelector('[data-action="band"]');
}




function updateBandButtons() {
  const centreHz = getRfCenterFrequencyHz() || intValue(el.frequency, 0);
  const bands = getConfiguredBands();
  const activeBand = getBandForFrequency(centreHz);
  const activeKey = activeBand ? activeBand.key : (centreHz > 0 ? "GEN" : "");
  syncViewOptionsCurrentBand(false);
  const key = `${activeKey}|${bands.map((band) => `${band.key}:${band.buttonLabel}:${band.displayLabel}:${band.lowHz}:${band.highHz}:${band.rxMinDbm}:${band.rxMaxDbm}:${band.txMinDbm}:${band.txMaxDbm}`).join("|")}`;
  if (state.bandButtonsKey === key) {
    applyDbmRangeForActiveBand(false);
    return;
  }
  state.bandButtonsKey = key;
  if (!state.bandButtonNodes) state.bandButtonNodes = el.rfTitle ? Array.from(el.rfTitle.querySelectorAll("[data-band-key]")) : [];
  const bandMap = new Map();
  bands.forEach((band) => bandMap.set(band.key, band));
  state.bandButtonNodes.forEach((button) => {
    const buttonKey = button.dataset.bandKey || "";
    if (buttonKey.toUpperCase() === "GEN") {
      if (button.textContent !== "GEN") setClickableText(button, "GEN");
      if (button.title !== "General coverage") button.title = "General coverage";
      button.classList.toggle("active", activeKey === "GEN");
      return;
    }
    const band = bandMap.get(buttonKey);
    const isActive = activeKey === buttonKey;
    button.classList.toggle("active", isActive);
    if (band) {
      const title = `${band.displayLabel} ${formatHz(band.lowHz)} to ${formatHz(band.highHz)} | R ${band.rxMinDbm.toFixed(0)} to ${band.rxMaxDbm.toFixed(0)} dBm | T ${band.txMinDbm.toFixed(0)} to ${band.txMaxDbm.toFixed(0)} dBm`;
      if (button.textContent !== band.buttonLabel) setClickableText(button, band.buttonLabel);
      if (button.title !== title) button.title = title;
    }
  });
  applyDbmRangeForActiveBand(false);
}

function isTxDisplayDbmBankActive() {
  return !!(state.txActive || state.txSourceRequested || state.tuneEnabled);
}

function getActiveDisplayDbmBank() {
  return isTxDisplayDbmBankActive() ? "tx" : "rx";
}

function getActiveBandFrequencyHz(bank = getActiveDisplayDbmBank()) {
  if (bank === "tx" && state.hasTxFrequency && state.txFrequencyHz > 0) return state.txFrequencyHz;
  return getRfCenterFrequencyHz() || intValue(el.frequency, 0);
}

function getBandDbmRange(band, bank = getActiveDisplayDbmBank()) {
  if (!band) return null;
  const minKey = bank === "tx" ? "txMinDbm" : "rxMinDbm";
  const maxKey = bank === "tx" ? "txMaxDbm" : "rxMaxDbm";
  const fallbackMin = bank === "tx" ? DEFAULT_TX_DISPLAY_MIN_DBM : DEFAULT_DISPLAY_MIN_DBM;
  const fallbackMax = bank === "tx" ? DEFAULT_TX_DISPLAY_MAX_DBM : DEFAULT_DISPLAY_MAX_DBM;
  return normalizeDisplayDbmRange(floatValue({ value: band[minKey] }, fallbackMin), floatValue({ value: band[maxKey] }, fallbackMax));
}

function updateActiveBandDbmRangeControls(minDb, maxDb, bank = getActiveDisplayDbmBank(), shouldPersist = false) {
  const band = getBandForFrequency(getActiveBandFrequencyHz(bank));
  if (!band) {
    state.activeBandDbmKey = "";
    return;
  }
  const normalized = normalizeDisplayDbmRange(minDb, maxDb);
  const minDbmInput = getBandplanInput(band.key, `${bank}MinDbm`);
  const maxDbmInput = getBandplanInput(band.key, `${bank}MaxDbm`);
  if (minDbmInput) minDbmInput.value = normalized.minDb.toFixed(1);
  if (maxDbmInput) maxDbmInput.value = normalized.maxDb.toFixed(1);
  state.activeBandDbmKey = `${bank}:${band.key}`;
  if (shouldPersist) persistSettings();
}

function storeActiveBandDbmRange(minDb, maxDb, bank = getActiveDisplayDbmBank()) {
  updateActiveBandDbmRangeControls(minDb, maxDb, bank, true);
}

function applyDbmRangeForActiveBand(force, bank = getActiveDisplayDbmBank()) {
  const band = getBandForFrequency(getActiveBandFrequencyHz(bank));
  const bandKey = band ? `${bank}:${band.key}` : `${bank}:`;
  if (!force && state.activeBandDbmKey === bandKey) return;
  state.activeBandDbmKey = bandKey;
  if (!band) return;
  const range = getBandDbmRange(band, bank);
  if (!range) return;
  sendDisplayDbmRange(range.minDb, range.maxDb, true);
}

function applyDbmRangeForActiveBandLocally(force, bank = getActiveDisplayDbmBank()) {
  const band = getBandForFrequency(getActiveBandFrequencyHz(bank));
  const bandKey = band ? `${bank}:${band.key}` : `${bank}:`;
  if (!force && state.activeBandDbmKey === bandKey) return;
  state.activeBandDbmKey = bandKey;
  if (!band) return;
  const range = getBandDbmRange(band, bank);
  if (!range) return;
  applyDisplayDbmRangeFromServerOrLocal(range.minDb, range.maxDb);
}

function sendDbmRangeForCurrentRxTxMode(force = true) {
  state.activeBandDbmKey = "";
  applyDbmRangeForActiveBand(force, getActiveDisplayDbmBank());
}
