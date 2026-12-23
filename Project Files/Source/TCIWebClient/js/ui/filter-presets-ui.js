/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */


"use strict";

const FILTER_PRESET_ACTION_SECONDS = 5;

function getFilterPresetActiveMode() {
  return normalizeFilterPresetMode(state.currentModulation || (el.mode && el.mode.value) || "USB");
}

function ensureFilterPresetState() {
  state.filterPresetsByMode = normalizeFilterPresetModeMap(state.filterPresetsByMode);
}

function getFilterPresetsForMode(mode) {
  ensureFilterPresetState();
  const key = normalizeFilterPresetMode(mode);
  if (!isFilterPresetModeSupported(key)) return [];
  if (!state.filterPresetsByMode[key]) state.filterPresetsByMode[key] = [];
  return state.filterPresetsByMode[key];
}

function setFilterPresetsForMode(mode, presets) {
  ensureFilterPresetState();
  const key = normalizeFilterPresetMode(mode);
  if (!isFilterPresetModeSupported(key)) return;
  state.filterPresetsByMode[key] = normalizeFilterPresetItems(presets, key);
}

function hasCurrentFilterPresetSource() {
  return !!state.connected && !!state.hasFilterBand && Number.isFinite(Number(state.filterLow)) && Number.isFinite(Number(state.filterHigh));
}

function formatFilterPresetRange(low, high) {
  return `${Math.round(low)} to ${Math.round(high)} Hz`;
}

function isFilterPresetActive(preset) {
  return hasCurrentFilterPresetSource() && preset && Math.round(Number(preset.low)) === Math.round(Number(state.filterLow)) && Math.round(Number(preset.high)) === Math.round(Number(state.filterHigh));
}

function getCurrentFilterPresetBandwidth() {
  return Math.abs(Math.round(Number(state.filterHigh)) - Math.round(Number(state.filterLow)));
}

function formatCurrentFilterPresetRange() {
  return `Low ${Math.round(Number(state.filterLow))} Hz  High ${Math.round(Number(state.filterHigh))} Hz  BW ${getCurrentFilterPresetBandwidth()} Hz`;
}


function isFilterSnapEnabled() {
  return !!state.filterSnapEnabled;
}

function getFilterSnapWidthsForMode(mode) {
  const key = normalizeFilterPresetMode(mode || getFilterPresetActiveMode());
  if (!isFilterPresetModeSupported(key)) return [];
  const widths = [];
  const seen = new Set();
  for (const preset of getFilterPresetsForMode(key)) {
    const width = Math.round(getFilterPresetBandwidth(preset));
    if (!Number.isFinite(width) || width <= 0 || seen.has(width)) continue;
    seen.add(width);
    widths.push(width);
  }
  widths.sort((left, right) => right - left);
  return widths;
}

function getNearestFilterSnapWidth(width, mode) {
  if (!isFilterSnapEnabled()) return 0;
  const requestedWidth = Math.max(1, Math.round(Math.abs(Number(width) || 0)));
  const widths = getFilterSnapWidthsForMode(mode);
  if (!widths.length) return 0;
  let bestWidth = widths[0];
  let bestDistance = Math.abs(bestWidth - requestedWidth);
  for (let index = 1; index < widths.length; index++) {
    const candidate = widths[index];
    const distance = Math.abs(candidate - requestedWidth);
    if (distance < bestDistance) {
      bestWidth = candidate;
      bestDistance = distance;
    }
  }
  return bestWidth;
}

function snapFilterBandToPresetWidth(band, changedEdge, mode) {
  if (!band || !isFilterSnapEnabled()) return band;
  const low = Math.round(Number(band.low));
  const high = Math.round(Number(band.high));
  if (!Number.isFinite(low) || !Number.isFinite(high)) return band;
  const width = getNearestFilterSnapWidth(Math.abs(high - low), mode);
  if (!width) return band;
  if (changedEdge === "symmetric") return { low: -Math.floor(width / 2), high: Math.ceil(width / 2) };
  if (changedEdge === "low") return { low: high - width, high };
  if (changedEdge === "high") return { low, high: low + width };
  return band;
}

function handleFilterPresetPopupOutsidePointerDown(event) {
  const popup = document.getElementById("filterPresetEditorPopup");
  if (!popup || popup.hidden) return;
  if (popup.contains(event.target)) return;
  clearFilterPresetEditor();
  refreshFilterPresetControls();
}

document.addEventListener("pointerdown", handleFilterPresetPopupOutsidePointerDown, true);

function getFilterPresetEditorPopup() {
  let popup = document.getElementById("filterPresetEditorPopup");
  if (popup) return popup;
  popup = document.createElement("div");
  popup.id = "filterPresetEditorPopup";
  popup.className = "filter-preset-editor-popup";
  popup.hidden = true;
  popup.addEventListener("keydown", (event) => {
    if (event.key !== "Escape") return;
    clearFilterPresetEditor();
    refreshFilterPresetControls();
  });
  document.body.appendChild(popup);
  return popup;
}

function hideFilterPresetEditorPopup() {
  const popup = document.getElementById("filterPresetEditorPopup");
  if (!popup) return;
  popup.hidden = true;
  popup.replaceChildren();
}

function positionFilterPresetEditorPopup(popup, anchorRect) {
  const popupWidth = popup.offsetWidth || 230;
  const popupHeight = popup.offsetHeight || 150;
  let left = anchorRect ? anchorRect.left : Math.round((window.innerWidth - popupWidth) / 2);
  let top = anchorRect ? anchorRect.bottom + 6 : 72;
  if (anchorRect && top + popupHeight > window.innerHeight - 8) top = anchorRect.top - popupHeight - 6;
  left = Math.max(8, Math.min(left, Math.max(8, window.innerWidth - popupWidth - 8)));
  top = Math.max(8, Math.min(top, Math.max(8, window.innerHeight - popupHeight - 8)));
  popup.style.left = `${Math.round(left)}px`;
  popup.style.top = `${Math.round(top)}px`;
}

function showFilterPresetEditorPopup(anchorRect) {
  const popup = getFilterPresetEditorPopup();
  popup.replaceChildren(makeFilterPresetEditor());
  popup.hidden = false;
  requestAnimationFrame(() => positionFilterPresetEditorPopup(popup, anchorRect));
}

function clearFilterPresetEditor() {
  state.filterPresetEditMode = "";
  state.filterPresetEditId = "";
  state.filterPresetEditIsNew = false;
  state.filterPresetEditName = "";
  state.filterPresetEditLow = 0;
  state.filterPresetEditHigh = 0;
  hideFilterPresetEditorPopup();
}

function stopFilterPresetAction(refresh) {
  if (state.filterPresetActionTimer) clearInterval(state.filterPresetActionTimer);
  state.filterPresetActionTimer = 0;
  state.filterPresetActionMode = "";
  state.filterPresetActionRemaining = 0;
  if (refresh) refreshFilterPresetControls();
}

function armFilterPresetAction(actionMode) {
  const mode = getFilterPresetActiveMode();
  if (!isFilterPresetModeSupported(mode)) return;
  if (state.filterPresetActionMode === actionMode) {
    stopFilterPresetAction(true);
    return;
  }
  stopFilterPresetAction(false);
  clearFilterPresetEditor();
  state.filterPresetActionMode = actionMode;
  state.filterPresetActionRemaining = FILTER_PRESET_ACTION_SECONDS;
  state.filterPresetActionTimer = setInterval(() => {
    state.filterPresetActionRemaining--;
    if (state.filterPresetActionRemaining <= 0) stopFilterPresetAction(true);
    else updateFilterPresetActionCountdown();
  }, 1000);
  refreshFilterPresetControls();
}

function updateFilterPresetActionCountdown() {
  if (!el.filterPresetRows) return;
  const countNodes = el.filterPresetRows.querySelectorAll(".filter-preset-action-count");
  for (const countNode of countNodes) countNode.textContent = String(state.filterPresetActionRemaining);
}

function beginAddCurrentFilterPreset(anchorRect) {
  const mode = getFilterPresetActiveMode();
  if (!isFilterPresetModeSupported(mode) || !hasCurrentFilterPresetSource()) return;
  stopFilterPresetAction(false);
  state.filterPresetEditMode = mode;
  state.filterPresetEditId = makeFilterPresetId(mode);
  state.filterPresetEditIsNew = true;
  state.filterPresetEditLow = Math.round(Number(state.filterLow) || 0);
  state.filterPresetEditHigh = Math.round(Number(state.filterHigh) || 0);
  state.filterPresetEditName = formatFilterPresetDefaultName(state.filterPresetEditLow, state.filterPresetEditHigh);
  refreshFilterPresetControls();
  showFilterPresetEditorPopup(anchorRect);
}

function beginEditFilterPreset(mode, presetId, anchorRect) {
  const key = normalizeFilterPresetMode(mode);
  if (!isFilterPresetModeSupported(key)) return;
  const preset = getFilterPresetsForMode(key).find((item) => item.id === presetId);
  if (!preset) return;
  state.filterPresetEditMode = key;
  state.filterPresetEditId = preset.id;
  state.filterPresetEditIsNew = false;
  state.filterPresetEditName = preset.name;
  state.filterPresetEditLow = preset.low;
  state.filterPresetEditHigh = preset.high;
  refreshFilterPresetControls();
  showFilterPresetEditorPopup(anchorRect);
}

function saveFilterPresetEdit(nameInput, lowInput, highInput) {
  const mode = normalizeFilterPresetMode(state.filterPresetEditMode || getFilterPresetActiveMode());
  if (!isFilterPresetModeSupported(mode)) return;
  const presets = getFilterPresetsForMode(mode).slice();
  const existingIndex = presets.findIndex((item) => item.id === state.filterPresetEditId);
  const existingPreset = existingIndex >= 0 ? presets[existingIndex] : null;
  const preset = normalizeFilterPresetItem({
    id: state.filterPresetEditId || makeFilterPresetId(mode),
    name: String(nameInput && nameInput.value || "").trim(),
    low: Number.parseInt(lowInput && lowInput.value, 10),
    high: Number.parseInt(highInput && highInput.value, 10),
    isDefault: !state.filterPresetEditIsNew && (!!(existingPreset && existingPreset.isDefault) || isDefaultFilterPresetId(mode, state.filterPresetEditId))
  }, mode);
  if (existingIndex >= 0) presets[existingIndex] = preset;
  else presets.push(preset);
  setFilterPresetsForMode(mode, presets);
  clearFilterPresetEditor();
  persistSettings();
  refreshFilterPresetControls();
}

function deleteFilterPreset(mode, presetId) {
  const key = normalizeFilterPresetMode(mode);
  if (!isFilterPresetModeSupported(key)) return;
  setFilterPresetsForMode(key, getFilterPresetsForMode(key).filter((item) => item.id !== presetId));
  if (state.filterPresetEditMode === key && state.filterPresetEditId === presetId) clearFilterPresetEditor();
  persistSettings();
  refreshFilterPresetControls();
}

function resetDefaultFilterPresets(mode) {
  const key = normalizeFilterPresetMode(mode);
  if (!isFilterPresetModeSupported(key)) return;
  const defaults = getDefaultFilterPresetsForMode(key);
  const presets = getFilterPresetsForMode(key).filter((item) => !item.isDefault && !isDefaultFilterPresetId(key, item.id));
  for (const preset of defaults) presets.push(cloneFilterPresetItem(preset));
  setFilterPresetsForMode(key, presets);
  persistSettings();
  refreshFilterPresetControls();
}

function restoreDefaultFilterPresets(mode) {
  const key = normalizeFilterPresetMode(mode);
  if (!isFilterPresetModeSupported(key)) return;
  if (typeof showYesNoPrompt === "function") {
    showYesNoPrompt(`Reset standard ${key} filters to default?`, () => resetDefaultFilterPresets(key));
    return;
  }
  resetDefaultFilterPresets(key);
}

function applyFilterPreset(mode, presetId) {
  const key = normalizeFilterPresetMode(mode);
  if (!isFilterPresetModeSupported(key)) return;
  const preset = getFilterPresetsForMode(key).find((item) => item.id === presetId);
  if (!preset) return;
  sendFilterBand(preset.low, preset.high, true);
  refreshFilterPresetControls();
}

function handleFilterPresetButtonClick(mode, presetId, sourceNode) {
  const actionMode = state.filterPresetActionMode;
  const anchorRect = sourceNode && sourceNode.getBoundingClientRect ? sourceNode.getBoundingClientRect() : null;
  if (actionMode === "edit") {
    stopFilterPresetAction(false);
    beginEditFilterPreset(mode, presetId, anchorRect);
    return;
  }
  if (actionMode === "delete") {
    stopFilterPresetAction(false);
    deleteFilterPreset(mode, presetId);
    return;
  }
  applyFilterPreset(mode, presetId);
}

function makeFilterPresetButton(mode, preset) {
  const cell = document.createElement("div");
  cell.className = "filter-preset-cell";
  const button = document.createElement("button");
  button.type = "button";
  button.className = "filter-preset-button";
  button.dataset.filterPresetControl = "1";
  button.dataset.filterPresetMode = normalizeFilterPresetMode(mode);
  button.dataset.filterPresetId = preset.id;
  button.textContent = preset.name;
  button.title = `${normalizeFilterPresetMode(mode)} ${preset.name}: ${formatFilterPresetRange(preset.low, preset.high)}`;
  button.disabled = typeof canUsePermission === "function" && !canUsePermission("change_rx_filter");
  if (isFilterPresetActive(preset)) button.classList.add("active");
  if (state.filterPresetActionMode) {
    button.classList.add("action-pending");
    if (state.filterPresetActionMode === "delete") button.classList.add("delete-pending");
  }
  button.addEventListener("click", (event) => {
    event.preventDefault();
    event.stopPropagation();
    handleFilterPresetButtonClick(button.dataset.filterPresetMode, button.dataset.filterPresetId, button);
  });
  cell.appendChild(button);
  return cell;
}

function makeFilterPresetEditor() {
  const editor = document.createElement("div");
  editor.className = "filter-preset-editor";
  const nameField = document.createElement("div");
  nameField.className = "field";
  const nameLabel = document.createElement("label");
  nameLabel.textContent = "Name";
  const nameInput = document.createElement("input");
  nameInput.type = "text";
  nameInput.maxLength = FILTER_PRESET_NAME_MAX_LENGTH;
  nameInput.value = normalizeFilterPresetName(state.filterPresetEditName || "", state.filterPresetEditLow, state.filterPresetEditHigh);
  nameInput.dataset.noPersist = "1";
  nameField.append(nameLabel, nameInput);
  const lowField = document.createElement("div");
  lowField.className = "field";
  const lowLabel = document.createElement("label");
  lowLabel.textContent = "Low";
  const lowInput = document.createElement("input");
  lowInput.type = "number";
  lowInput.step = "1";
  lowInput.min = String(FILTER_PRESET_MIN_HZ);
  lowInput.max = String(FILTER_PRESET_MAX_HZ);
  lowInput.value = String(clampFilterPresetHz(state.filterPresetEditLow));
  lowInput.dataset.noPersist = "1";
  lowField.append(lowLabel, lowInput);
  const highField = document.createElement("div");
  highField.className = "field";
  const highLabel = document.createElement("label");
  highLabel.textContent = "High";
  const highInput = document.createElement("input");
  highInput.type = "number";
  highInput.step = "1";
  highInput.min = String(FILTER_PRESET_MIN_HZ);
  highInput.max = String(FILTER_PRESET_MAX_HZ);
  highInput.value = String(clampFilterPresetHz(state.filterPresetEditHigh));
  highInput.dataset.noPersist = "1";
  highField.append(highLabel, highInput);
  const actions = document.createElement("div");
  actions.className = "filter-preset-editor-actions";
  const saveButton = document.createElement("button");
  saveButton.type = "button";
  saveButton.className = "primary";
  saveButton.textContent = "Save";
  saveButton.addEventListener("click", () => saveFilterPresetEdit(nameInput, lowInput, highInput));
  const cancelButton = document.createElement("button");
  cancelButton.type = "button";
  cancelButton.textContent = "Cancel";
  cancelButton.addEventListener("click", () => {
    clearFilterPresetEditor();
    refreshFilterPresetControls();
  });
  actions.append(saveButton, cancelButton);
  editor.append(nameField, lowField, highField, actions);
  requestAnimationFrame(() => nameInput.focus());
  return editor;
}

function makeFilterPresetIcon(src, alt) {
  const icon = document.createElement("img");
  icon.src = src;
  icon.alt = alt;
  icon.width = 32;
  icon.height = 32;
  icon.draggable = false;
  return icon;
}


function makeFilterSnapControl(disabled) {
  const label = document.createElement("label");
  label.className = "filter-snap-control";
  const checkbox = document.createElement("input");
  checkbox.type = "checkbox";
  checkbox.checked = !!state.filterSnapEnabled;
  checkbox.disabled = !!disabled;
  checkbox.dataset.filterPresetControl = "1";
  checkbox.dataset.noPersist = "1";
  checkbox.addEventListener("change", () => {
    state.filterSnapEnabled = !!checkbox.checked;
    persistSettings();
  });
  const text = document.createElement("span");
  text.textContent = "Filter snap";
  label.append(checkbox, text);
  return label;
}

function makeFilterPresetActionButton(text, actionMode, iconSrc, disabled) {
  const button = document.createElement("button");
  button.type = "button";
  button.dataset.filterPresetControl = "1";
  button.className = "filter-preset-icon-action";
  button.title = text;
  button.setAttribute("aria-label", text);
  button.appendChild(makeFilterPresetIcon(iconSrc, text));
  if (state.filterPresetActionMode === actionMode) {
    const count = document.createElement("span");
    count.className = "filter-preset-action-count";
    count.textContent = String(state.filterPresetActionRemaining);
    button.appendChild(count);
  }
  button.classList.toggle("active", state.filterPresetActionMode === actionMode);
  button.classList.toggle("delete-active", state.filterPresetActionMode === "delete" && actionMode === "delete");
  button.disabled = !!disabled;
  button.addEventListener("click", () => armFilterPresetAction(actionMode));
  return button;
}

function refreshFilterPresetControls() {
  if (!el.filterPresetRows) return;
  ensureFilterPresetState();
  const mode = getFilterPresetActiveMode();
  const modeSupported = isFilterPresetModeSupported(mode);
  const hasCurrent = hasCurrentFilterPresetSource();
  const canChangeFilter = typeof canUsePermission !== "function" || canUsePermission("change_rx_filter");
  const presets = getFilterPresetsForMode(mode);
  if (el.filterPresetModeText) el.filterPresetModeText.textContent = mode;
  if (!modeSupported && state.filterPresetActionMode) stopFilterPresetAction(false);
  if (state.filterPresetEditMode && state.filterPresetEditMode !== mode) clearFilterPresetEditor();
  el.filterPresetRows.replaceChildren();
  if (modeSupported && hasCurrent) {
    const current = document.createElement("div");
    current.className = "filter-preset-current";
    current.textContent = formatCurrentFilterPresetRange();
    el.filterPresetRows.appendChild(current);
  }
  const grid = document.createElement("div");
  grid.className = "filter-preset-grid";
  for (const preset of presets) grid.appendChild(makeFilterPresetButton(mode, preset));
  if (!presets.length) {
    const empty = document.createElement("div");
    empty.className = "filter-preset-empty";
    empty.textContent = "No filters for this mode";
    grid.appendChild(empty);
  }
  el.filterPresetRows.appendChild(grid);
  const actions = document.createElement("div");
  actions.className = "filter-preset-actions";
  const snapControl = makeFilterSnapControl(!modeSupported || !presets.length || !canChangeFilter);
  const editButton = makeFilterPresetActionButton("Edit", "edit", "edit-32.png", !modeSupported || !presets.length || !canChangeFilter);
  const deleteButton = makeFilterPresetActionButton("Del", "delete", "delete-32.png", !modeSupported || !presets.length || !canChangeFilter);
  const addButton = document.createElement("button");
  addButton.type = "button";
  addButton.dataset.filterPresetControl = "1";
  addButton.className = "filter-preset-icon-action";
  addButton.title = "Add";
  addButton.setAttribute("aria-label", "Add");
  addButton.appendChild(makeFilterPresetIcon("add-32.png", "Add"));
  addButton.disabled = !modeSupported || !hasCurrent || !canChangeFilter;
  addButton.addEventListener("click", () => beginAddCurrentFilterPreset(addButton.getBoundingClientRect()));
  const defaultsButton = document.createElement("button");
  defaultsButton.type = "button";
  defaultsButton.dataset.filterPresetControl = "1";
  defaultsButton.textContent = "DEF";
  defaultsButton.disabled = !modeSupported;
  defaultsButton.addEventListener("click", () => restoreDefaultFilterPresets(mode));
  actions.append(snapControl, editButton, deleteButton, addButton, defaultsButton);
  el.filterPresetRows.appendChild(actions);
}

function buildFilterPresetControls() {
  ensureFilterPresetState();
  clearFilterPresetEditor();
  stopFilterPresetAction(false);
  refreshFilterPresetControls();
}
