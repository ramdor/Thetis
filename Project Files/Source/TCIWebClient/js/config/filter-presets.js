/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

"use strict";

const FILTER_PRESET_SUPPORTED_MODES = Object.freeze(["LSB", "USB", "DSB", "CWL", "CWU", "AM", "SAM", "DIGL", "DIGU"]);
const FILTER_PRESET_SUPPORTED_MODE_SET = new Set(FILTER_PRESET_SUPPORTED_MODES);
const FILTER_PRESET_MIN_HZ = -10000;
const FILTER_PRESET_MAX_HZ = 10000;
const FILTER_PRESET_NAME_MAX_LENGTH = 8;
const FILTER_PRESET_SSB_WIDTHS = Object.freeze([
  Object.freeze({ name: "5.0k", width: 5000 }),
  Object.freeze({ name: "4.4k", width: 4400 }),
  Object.freeze({ name: "3.8k", width: 3800 }),
  Object.freeze({ name: "3.3k", width: 3300 }),
  Object.freeze({ name: "2.9k", width: 2900 }),
  Object.freeze({ name: "2.7k", width: 2700 }),
  Object.freeze({ name: "2.4k", width: 2400 }),
  Object.freeze({ name: "2.1k", width: 2100 }),
  Object.freeze({ name: "1.8k", width: 1800 }),
  Object.freeze({ name: "1.0k", width: 1000 })
]);
const FILTER_PRESET_DSB_WIDTHS = Object.freeze([
  Object.freeze({ name: "16k", width: 16000 }),
  Object.freeze({ name: "12k", width: 12000 }),
  Object.freeze({ name: "10k", width: 10000 }),
  Object.freeze({ name: "8.0k", width: 8000 }),
  Object.freeze({ name: "6.6k", width: 6600 }),
  Object.freeze({ name: "5.2k", width: 5200 }),
  Object.freeze({ name: "4.0k", width: 4000 }),
  Object.freeze({ name: "3.1k", width: 3100 }),
  Object.freeze({ name: "2.9k", width: 2900 }),
  Object.freeze({ name: "2.4k", width: 2400 })
]);
const FILTER_PRESET_CW_WIDTHS = Object.freeze([
  Object.freeze({ name: "1.0k", width: 1000 }),
  Object.freeze({ name: "800", width: 800 }),
  Object.freeze({ name: "600", width: 600 }),
  Object.freeze({ name: "500", width: 500 }),
  Object.freeze({ name: "400", width: 400 }),
  Object.freeze({ name: "250", width: 250 }),
  Object.freeze({ name: "150", width: 150 }),
  Object.freeze({ name: "100", width: 100 }),
  Object.freeze({ name: "50", width: 50 }),
  Object.freeze({ name: "25", width: 25 })
]);
const FILTER_PRESET_AM_WIDTHS = Object.freeze([
  Object.freeze({ name: "20k", width: 20000 }),
  Object.freeze({ name: "18k", width: 18000 }),
  Object.freeze({ name: "16k", width: 16000 }),
  Object.freeze({ name: "12k", width: 12000 }),
  Object.freeze({ name: "10k", width: 10000 }),
  Object.freeze({ name: "9.0k", width: 9000 }),
  Object.freeze({ name: "8.0k", width: 8000 }),
  Object.freeze({ name: "7.0k", width: 7000 }),
  Object.freeze({ name: "6.0k", width: 6000 }),
  Object.freeze({ name: "5.0k", width: 5000 })
]);
const FILTER_PRESET_DIG_WIDTHS = Object.freeze([
  Object.freeze({ name: "3.0k", width: 3000 }),
  Object.freeze({ name: "2.5k", width: 2500 }),
  Object.freeze({ name: "2.0k", width: 2000 }),
  Object.freeze({ name: "1.5k", width: 1500 }),
  Object.freeze({ name: "1.0k", width: 1000 }),
  Object.freeze({ name: "800", width: 800 }),
  Object.freeze({ name: "600", width: 600 }),
  Object.freeze({ name: "300", width: 300 }),
  Object.freeze({ name: "150", width: 150 }),
  Object.freeze({ name: "75", width: 75 })
]);

const DEFAULT_FILTER_PRESETS_BY_MODE = Object.freeze({
  LSB: Object.freeze(makeSidebandFilterPresets("LSB", false, FILTER_PRESET_SSB_WIDTHS)),
  USB: Object.freeze(makeSidebandFilterPresets("USB", true, FILTER_PRESET_SSB_WIDTHS)),
  DSB: Object.freeze(makeCenteredFilterPresets("DSB", FILTER_PRESET_DSB_WIDTHS)),
  CWL: Object.freeze(makeCenteredFilterPresets("CWL", FILTER_PRESET_CW_WIDTHS)),
  CWU: Object.freeze(makeCenteredFilterPresets("CWU", FILTER_PRESET_CW_WIDTHS)),
  AM: Object.freeze(makeCenteredFilterPresets("AM", FILTER_PRESET_AM_WIDTHS)),
  SAM: Object.freeze(makeCenteredFilterPresets("SAM", FILTER_PRESET_AM_WIDTHS)),
  DIGL: Object.freeze(makeSidebandFilterPresets("DIGL", false, FILTER_PRESET_DIG_WIDTHS)),
  DIGU: Object.freeze(makeSidebandFilterPresets("DIGU", true, FILTER_PRESET_DIG_WIDTHS))
});

function makeDefaultFilterPreset(mode, item, low, high) {
  return Object.freeze({ id: `${String(mode).toLowerCase()}-${Math.round(item.width)}`, name: item.name, low, high, isDefault: true });
}

function makeSidebandFilterPresets(mode, upperSideband, items) {
  return items.map((item) => {
    const width = Math.round(item.width);
    const low = upperSideband ? 100 : -(width + 100);
    const high = upperSideband ? width + 100 : -100;
    return makeDefaultFilterPreset(mode, item, low, high);
  });
}

function makeCenteredFilterPresets(mode, items) {
  return items.map((item) => {
    const width = Math.round(item.width);
    const low = -Math.floor(width / 2);
    const high = Math.ceil(width / 2);
    return makeDefaultFilterPreset(mode, item, low, high);
  });
}

function isFilterPresetModeSupported(mode) {
  return FILTER_PRESET_SUPPORTED_MODE_SET.has(normalizeFilterPresetMode(mode));
}

function cloneFilterPresetItem(preset) {
  return {
    id: String(preset && preset.id || ""),
    name: String(preset && preset.name || ""),
    low: Number.parseInt(preset && preset.low, 10),
    high: Number.parseInt(preset && preset.high, 10),
    isDefault: !!(preset && preset.isDefault)
  };
}

function normalizeFilterPresetMode(mode) {
  const text = String(mode || "").trim().toUpperCase();
  return text || "USB";
}

function makeFilterPresetId(mode) {
  return `fp-${normalizeFilterPresetMode(mode).toLowerCase()}-${Date.now().toString(36)}-${Math.random().toString(36).slice(2, 7)}`;
}

function clampFilterPresetHz(value) {
  const number = Math.round(Number(value));
  if (!Number.isFinite(number)) return 0;
  return Math.max(FILTER_PRESET_MIN_HZ, Math.min(FILTER_PRESET_MAX_HZ, number));
}

function normalizeFilterPresetName(name, low, high) {
  const text = String(name || "").trim() || formatFilterPresetDefaultName(low, high);
  return text.slice(0, FILTER_PRESET_NAME_MAX_LENGTH);
}

function normalizeFilterPresetItem(preset, mode) {
  const output = cloneFilterPresetItem(preset);
  if (!output.id) output.id = makeFilterPresetId(mode);
  if (!Number.isFinite(output.low)) output.low = -300;
  if (!Number.isFinite(output.high)) output.high = 3000;
  output.low = clampFilterPresetHz(output.low);
  output.high = clampFilterPresetHz(output.high);
  if (output.high < output.low) {
    const swap = output.low;
    output.low = output.high;
    output.high = swap;
  }
  migrateLegacySidebandFilterPreset(output, mode);
  output.low = clampFilterPresetHz(output.low);
  output.high = clampFilterPresetHz(output.high);
  if (output.high < output.low) {
    const swap = output.low;
    output.low = output.high;
    output.high = swap;
  }
  output.name = normalizeFilterPresetName(output.name, output.low, output.high);
  return output;
}

function migrateLegacySidebandFilterPreset(preset, mode) {
  const key = normalizeFilterPresetMode(mode);
  const width = getFilterPresetBandwidth(preset);
  if (!Number.isFinite(width) || preset.id !== `${key.toLowerCase()}-${width}`) return;
  if (key === "USB" || key === "DIGU") {
    if (preset.low === 300 && preset.high === width + 300) {
      preset.low = 100;
      preset.high = width + 100;
    }
    return;
  }
  if (key === "LSB" || key === "DIGL") {
    if (preset.low === -(width + 300) && preset.high === -300) {
      preset.low = -(width + 100);
      preset.high = -100;
    }
  }
}

function getFilterPresetBandwidth(preset) {
  return Math.abs(Number(preset.high) - Number(preset.low));
}

function compareFilterPresetBandwidthDescending(left, right) {
  const leftWidth = getFilterPresetBandwidth(left);
  const rightWidth = getFilterPresetBandwidth(right);
  if (rightWidth !== leftWidth) return rightWidth - leftWidth;
  const leftName = String(left.name || "");
  const rightName = String(right.name || "");
  const nameCompare = leftName.localeCompare(rightName, undefined, { numeric: true, sensitivity: "base" });
  if (nameCompare) return nameCompare;
  if (left.low !== right.low) return left.low - right.low;
  return left.high - right.high;
}

function normalizeFilterPresetItems(items, mode) {
  if (!isFilterPresetModeSupported(mode) || !Array.isArray(items)) return [];
  const output = [];
  const seen = new Set();
  for (const item of items) {
    const preset = normalizeFilterPresetItem(item, mode);
    if (seen.has(preset.id)) preset.id = makeFilterPresetId(mode);
    seen.add(preset.id);
    output.push(preset);
  }
  output.sort(compareFilterPresetBandwidthDescending);
  return output;
}

function cloneFilterPresetsByMode(source) {
  const output = {};
  if (!source || typeof source !== "object") return output;
  Object.keys(source).forEach((mode) => {
    const key = normalizeFilterPresetMode(mode);
    if (!isFilterPresetModeSupported(key)) return;
    output[key] = normalizeFilterPresetItems(source[mode], key);
  });
  return output;
}

function getDefaultFilterPresetsByMode() {
  return cloneFilterPresetsByMode(DEFAULT_FILTER_PRESETS_BY_MODE);
}

function getDefaultFilterPresetsForMode(mode) {
  if (!isFilterPresetModeSupported(mode)) return [];
  const defaults = getDefaultFilterPresetsByMode();
  const key = normalizeFilterPresetMode(mode);
  return defaults[key] || [];
}

function isDefaultFilterPresetId(mode, presetId) {
  if (!isFilterPresetModeSupported(mode)) return false;
  const id = String(presetId || "");
  return getDefaultFilterPresetsForMode(mode).some((item) => item.id === id);
}

function normalizeFilterPresetModeMap(source) {
  const defaults = getDefaultFilterPresetsByMode();
  const output = cloneFilterPresetsByMode(source);
  Object.keys(defaults).forEach((mode) => {
    if (!(mode in output)) output[mode] = defaults[mode];
  });
  return output;
}

function formatFilterPresetDefaultName(low, high) {
  const width = Math.abs((Number.isFinite(high) ? high : 3000) - (Number.isFinite(low) ? low : -300));
  if (width >= 1000) {
    const value = width / 1000;
    return `${value % 1 === 0 ? value.toFixed(0) : value.toFixed(1)}k`;
  }
  return String(Math.round(width));
}
