/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

"use strict";

function rfOverlay(channelIndex = channel()) {
  const span = getRfFrequencySpanHz();
  if (!span) return null;
  const centerFrequencyHz = getRfCenterFrequencyHz();
  const actualTunedFrequencyHz = getOverlayChannelTunedFrequencyHz(channelIndex);
  const modulation = getReceiverChannelStateValue(channelIndex, "currentModulation", state.currentModulation || "");
  const isCwMode = isCwModulationMode(modulation);
  const displayTunedFrequencyHz = state.isCtunEnabled || isCwMode ? actualTunedFrequencyHz : centerFrequencyHz;
  const visualTunedFrequencyHz = applyCtunCwVisualShift(displayTunedFrequencyHz, channelIndex);
  const splitVfoBCwVisualShift = shouldUseSplitVfoBCwVisualShift(channelIndex);
  const markerTunedFrequencyHz = isCwMode && !state.isCtunEnabled && !splitVfoBCwVisualShift ? centerFrequencyHz : visualTunedFrequencyHz;
  const rxCenterFrequencyHz = getRxRfCenterFrequencyHz();
  const rxActualTunedFrequencyHz = getRxRfTunedFrequencyHz();
  const rxDisplayTunedFrequencyHz = state.isCtunEnabled || isCwMode ? rxActualTunedFrequencyHz : rxCenterFrequencyHz;
  const rxVisualTunedFrequencyHz = applyCtunCwVisualShift(rxDisplayTunedFrequencyHz, channel());
  const rxMarkerTunedFrequencyHz = isCwMode && !state.isCtunEnabled ? rxCenterFrequencyHz : rxVisualTunedFrequencyHz;
  const anchorToCenter = shouldAnchorRfFilterToCenterFrequency();
  const filterBand = getCurrentRfFilterBand(channelIndex);
  return {
    span,
    centerFrequencyHz,
    tunedFrequencyHz: displayTunedFrequencyHz,
    actualTunedFrequencyHz,
    markerCenterFrequencyHz: shouldUseTxDisplayOverlay() && channelIndex === 0 ? rxCenterFrequencyHz : centerFrequencyHz,
    markerTunedFrequencyHz: shouldUseTxDisplayOverlay() && channelIndex === 0 ? rxMarkerTunedFrequencyHz : markerTunedFrequencyHz,
    low: filterBand.low,
    high: filterBand.high,
    filterMode: getRfFilterDisplayMode(filterBand.low, filterBand.high, channelIndex),
    startOffsetHz: getRfStartOffsetHz(span),
    anchorFrequencyHz: anchorToCenter || (isCwMode && !state.isCtunEnabled && !splitVfoBCwVisualShift) ? centerFrequencyHz : visualTunedFrequencyHz
  };
}

function placeholderRfOverlay(channelIndex = channel()) {
  const span = state.lastDisplaySpan || state.lastIqRate || intValue(el.iqRate, 96000);
  const centre = pickFrequencyValue(getRfCenterFrequencyHz(), intValue(el.frequency, 7100000));
  const tuned = pickFrequencyValue(getOverlayChannelTunedFrequencyHz(channelIndex), centre);
  const filterBand = getCurrentRfFilterBand(channelIndex);
  return {
    span,
    centerFrequencyHz: centre,
    tunedFrequencyHz: tuned,
    actualTunedFrequencyHz: tuned,
    markerCenterFrequencyHz: centre,
    markerTunedFrequencyHz: tuned,
    low: filterBand.low,
    high: filterBand.high,
    filterMode: getRfFilterDisplayMode(filterBand.low, filterBand.high, channelIndex),
    startOffsetHz: -span / 2,
    anchorFrequencyHz: tuned,
    placeholder: true
  };
}


function isRfOverlayGeometryReady() {
  if (state.activeRfMode !== "Display") return true;
  return Number.isFinite(state.lastDisplaySpan) && state.lastDisplaySpan > 0 && Number.isFinite(state.lastDisplayLeft);
}

function getRfFrequencySpanHz() {
  if (state.activeRfMode === "Display") return state.lastDisplaySpan;
  return state.lastIqRate;
}

function getRfStartOffsetHz(span) {
  if (state.activeRfMode === "Display") return state.lastDisplayLeft;
  return -span / 2;
}

function getRfFrequencyBarStartOffsetHz(span) {
  return getRfStartOffsetHz(span);
}

function frequencyToRfBarX(frequencyHz, span, centreHz, plot) {
  const plotStartHz = centreHz + getRfFrequencyBarStartOffsetHz(span);
  return plot.left + ((frequencyHz - plotStartHz) / Math.max(1, span)) * plot.width;
}

function getCurrentRfFilterBand(channelIndex = channel()) {
  if (shouldUseTxDisplayOverlay() && channelIndex === 0) return { low: state.txFilterLow, high: state.txFilterHigh };
  if (channelIndex === channel() && hasActiveRfFilterDragOverride()) return { low: state.rfFilterDragOverrideLowHz, high: state.rfFilterDragOverrideHighHz };
  const low = getReceiverChannelStateValue(channelIndex, "filterLow", state.filterLow);
  const high = getReceiverChannelStateValue(channelIndex, "filterHigh", state.filterHigh);
  return { low, high };
}

function getRfFilterDisplayMode(low, high, channelIndex = channel()) {
  const modulation = getReceiverChannelStateValue(channelIndex, "currentModulation", state.currentModulation || "");
  if (["LSB", "DIGL"].includes(modulation)) return "lower";
  if (["USB", "DIGU"].includes(modulation)) return "upper";
  if (["AM", "DSB", "FM", "NFM", "WFM"].includes(modulation) || modulation.startsWith("SAM")) return "symmetric";
  if (low < 0 && high <= 0) return "lower";
  if (low >= 0 && high > 0) return "upper";
  if (low < 0 && high > 0) return "symmetric";
  return "raw";
}

function getDisplayFilterRange(anchorFrequencyHz, low, high, mode) {
  const lowMagnitude = Math.abs(low);
  const highMagnitude = Math.abs(high);
  const innerMagnitude = Math.min(lowMagnitude, highMagnitude);
  const outerMagnitude = Math.max(lowMagnitude, highMagnitude);
  let leftFrequencyHz;
  let rightFrequencyHz;
  if (mode === "lower") {
    leftFrequencyHz = anchorFrequencyHz - outerMagnitude;
    rightFrequencyHz = anchorFrequencyHz - innerMagnitude;
  } else if (mode === "upper") {
    leftFrequencyHz = anchorFrequencyHz + innerMagnitude;
    rightFrequencyHz = anchorFrequencyHz + outerMagnitude;
  } else if (mode === "symmetric") {
    leftFrequencyHz = anchorFrequencyHz - outerMagnitude;
    rightFrequencyHz = anchorFrequencyHz + outerMagnitude;
  } else {
    leftFrequencyHz = anchorFrequencyHz + low;
    rightFrequencyHz = anchorFrequencyHz + high;
  }
  if (rightFrequencyHz < leftFrequencyHz) {
    const temporary = leftFrequencyHz;
    leftFrequencyHz = rightFrequencyHz;
    rightFrequencyHz = temporary;
  }
  return { leftFrequencyHz, rightFrequencyHz };
}

function shouldAnchorRfFilterToCenterFrequency() {
  return shouldUseTxDisplayOverlay();
}



function getRfFilterEdgeColor(edge) {
  return edge === "left" ? "rgba(255, 214, 110, 1)" : "rgba(110, 224, 255, 1)";
}

function getRfFilterEdgeHighlight() {
  if (state.rfDragMode === "filter-edge") return state.rfFilterDragEdge;
  return state.rfFilterHoverEdge || "";
}

function getRfFilterEdgeGeometry(plot) {
  if (isRfSpectrumPlotHidden() || shouldUseTxDisplayOverlay()) return null;
  const overlay = rfOverlay(channel());
  if (!overlay || overlay.placeholder) return null;
  const span = Math.max(1, overlay.span);
  const centreHz = overlay.centerFrequencyHz || 0;
  if (!centreHz) return null;
  const tunedHz = overlay.tunedFrequencyHz || centreHz;
  const startHz = overlay.startOffsetHz ?? -span / 2;
  const plotStartHz = centreHz + startHz;
  const filterRange = getDisplayFilterRange(overlay.anchorFrequencyHz || tunedHz, overlay.low, overlay.high, overlay.filterMode);
  const leftX = plot.left + ((filterRange.leftFrequencyHz - plotStartHz) / span) * plot.width;
  const rightX = plot.left + ((filterRange.rightFrequencyHz - plotStartHz) / span) * plot.width;
  const dpr = window.devicePixelRatio || 1;
  return {
    leftX,
    rightX,
    dotY: plot.top + plot.height / 2,
    edgeThreshold: Math.max(8, Math.round(7 * dpr)),
    dotRadius: Math.max(5, Math.round(5 * dpr))
  };
}

function getRfFilterEdgeHit(x, y, plot) {
  const geometry = getRfFilterEdgeGeometry(plot);
  if (!geometry) return "";
  const threshold = geometry.edgeThreshold;
  if (x < plot.left - threshold || x > plot.right + threshold || y < plot.top || y > plot.bottom) return "";
  const leftDistance = Math.abs(x - geometry.leftX);
  const rightDistance = Math.abs(x - geometry.rightX);
  const leftVisible = geometry.leftX >= plot.left - threshold && geometry.leftX <= plot.right + threshold;
  const rightVisible = geometry.rightX >= plot.left - threshold && geometry.rightX <= plot.right + threshold;
  if (leftVisible && rightVisible && (leftDistance <= threshold || rightDistance <= threshold)) {
    return leftDistance <= rightDistance ? "left" : "right";
  }
  if (leftVisible && leftDistance <= threshold) return "left";
  if (rightVisible && rightDistance <= threshold) return "right";
  return "";
}

function getRfFilterEdgeDotHit(x, y, plot) {
  const geometry = getRfFilterEdgeGeometry(plot);
  if (!geometry) return "";
  const dotHitRadius = geometry.dotRadius + Math.max(3, Math.round(3 * (window.devicePixelRatio || 1)));
  const leftDistance = Math.hypot(x - geometry.leftX, y - geometry.dotY);
  const rightDistance = Math.hypot(x - geometry.rightX, y - geometry.dotY);
  const leftVisible = geometry.leftX >= plot.left - dotHitRadius && geometry.leftX <= plot.right + dotHitRadius;
  const rightVisible = geometry.rightX >= plot.left - dotHitRadius && geometry.rightX <= plot.right + dotHitRadius;
  if (leftVisible && rightVisible && (leftDistance <= dotHitRadius || rightDistance <= dotHitRadius)) {
    return leftDistance <= rightDistance ? "left" : "right";
  }
  if (leftVisible && leftDistance <= dotHitRadius) return "left";
  if (rightVisible && rightDistance <= dotHitRadius) return "right";
  return "";
}

function updateRfFilterEdgeFromPointer(event, isFinal) {
  if (!requireUiPermission("change_rx_filter")) return;
  const overlay = rfOverlay(channel());
  if (!overlay || overlay.placeholder || shouldUseTxDisplayOverlay()) return;
  const pointerFrequency = frequencyFromRfPointer(event, true);
  if (!pointerFrequency) return;
  const span = Math.max(1, overlay.span);
  const centreHz = overlay.centerFrequencyHz || 0;
  const tunedHz = overlay.tunedFrequencyHz || centreHz;
  if (!centreHz) return;
  const anchorFrequencyHz = overlay.anchorFrequencyHz || tunedHz;
  const startHz = overlay.startOffsetHz ?? -span / 2;
  const visibleLeftFrequencyHz = centreHz + startHz;
  const visibleRightFrequencyHz = visibleLeftFrequencyHz + span;
  const minimumWidthHz = getRfFilterMinimumWidthHz(span);
  const maximumOffsetHz = getRfFilterDragLimitHz();
  const dragBounds = getRfFilterDragBounds(anchorFrequencyHz, visibleLeftFrequencyHz, visibleRightFrequencyHz, maximumOffsetHz, overlay.filterMode);
  let band;
  if (overlay.filterMode === "symmetric") {
    const availableMagnitude = Math.max(0, Math.min(anchorFrequencyHz - dragBounds.leftFrequencyHz, dragBounds.rightFrequencyHz - anchorFrequencyHz));
    const requestedMagnitude = Math.round(Math.abs(pointerFrequency - anchorFrequencyHz));
    const minimumMagnitude = Math.min(minimumWidthHz, availableMagnitude);
    const magnitude = clamp(Math.max(minimumMagnitude, requestedMagnitude), minimumMagnitude, availableMagnitude || minimumMagnitude);
    band = { low: -magnitude, high: magnitude };
  } else {
    const filterRange = getDisplayFilterRange(anchorFrequencyHz, overlay.low, overlay.high, overlay.filterMode);
    let leftFrequencyHz = filterRange.leftFrequencyHz;
    let rightFrequencyHz = filterRange.rightFrequencyHz;
    if (state.rfFilterDragEdge === "left") leftFrequencyHz = pointerFrequency;
    else if (state.rfFilterDragEdge === "right") rightFrequencyHz = pointerFrequency;
    else return;
    const clampedEdges = clampRfFilterDisplayEdgesForDrag(leftFrequencyHz, rightFrequencyHz, dragBounds.leftFrequencyHz, dragBounds.rightFrequencyHz, minimumWidthHz, state.rfFilterDragEdge);
    band = createRfFilterBandFromDisplayEdges(anchorFrequencyHz, clampedEdges.leftFrequencyHz, clampedEdges.rightFrequencyHz, overlay.filterMode, overlay.low, overlay.high, minimumWidthHz);
  }
  if (typeof snapFilterBandToPresetWidth === "function") {
    const changedEdge = overlay.filterMode === "symmetric" ? "symmetric" : (state.rfFilterDragEdge === "left" ? "low" : "high");
    band = snapFilterBandToPresetWidth(band, changedEdge, getReceiverChannelStateValue(channel(), "currentModulation", state.currentModulation || ""));
  }
  setRfFilterDragOverride(band.low, band.high, isFinal ? RF_FILTER_DRAG_RELEASE_HOLDOFF_MS : 0);
  el.filterLow.value = String(band.low);
  el.filterHigh.value = String(band.high);
  scheduleRender();
  queueFilterBand(band.low, band.high, isFinal);
}

function getRfFilterMinimumWidthHz(span) {
  return Math.max(10, Math.round(Math.max(1, span) / 2000));
}

function getRfFilterDragLimitHz() {
  const maxHz = getAudioDisplayMaxHz(state.lastAudioRate || intValue(el.audioRate, 48000));
  return Math.max(10, Math.round(maxHz || 10000));
}

function getRfFilterDragBounds(anchorFrequencyHz, visibleLeftFrequencyHz, visibleRightFrequencyHz, maximumOffsetHz, mode) {
  const visibleLeft = Math.min(visibleLeftFrequencyHz, visibleRightFrequencyHz);
  const visibleRight = Math.max(visibleLeftFrequencyHz, visibleRightFrequencyHz);
  const safeMaximumOffsetHz = Math.max(10, Math.round(Number(maximumOffsetHz) || 10000));
  let limitLeft = anchorFrequencyHz - safeMaximumOffsetHz;
  let limitRight = anchorFrequencyHz + safeMaximumOffsetHz;
  if (mode === "lower") limitRight = anchorFrequencyHz;
  else if (mode === "upper") limitLeft = anchorFrequencyHz;
  const leftFrequencyHz = Math.max(visibleLeft, limitLeft);
  const rightFrequencyHz = Math.min(visibleRight, limitRight);
  if (rightFrequencyHz >= leftFrequencyHz) return { leftFrequencyHz, rightFrequencyHz };
  return { leftFrequencyHz: visibleLeft, rightFrequencyHz: visibleRight };
}

function clampRfFilterDisplayEdgesForDrag(leftFrequencyHz, rightFrequencyHz, visibleLeftFrequencyHz, visibleRightFrequencyHz, minimumWidthHz, draggedEdge) {
  const visibleLeft = Math.min(visibleLeftFrequencyHz, visibleRightFrequencyHz);
  const visibleRight = Math.max(visibleLeftFrequencyHz, visibleRightFrequencyHz);
  const availableWidth = Math.max(0, visibleRight - visibleLeft);
  const safeMinimumWidth = Math.min(Math.max(10, minimumWidthHz), availableWidth);
  if (draggedEdge === "left") {
    rightFrequencyHz = clamp(rightFrequencyHz, visibleLeft + safeMinimumWidth, visibleRight);
    leftFrequencyHz = clamp(leftFrequencyHz, visibleLeft, rightFrequencyHz - safeMinimumWidth);
  } else if (draggedEdge === "right") {
    leftFrequencyHz = clamp(leftFrequencyHz, visibleLeft, visibleRight - safeMinimumWidth);
    rightFrequencyHz = clamp(rightFrequencyHz, leftFrequencyHz + safeMinimumWidth, visibleRight);
  } else {
    leftFrequencyHz = clamp(leftFrequencyHz, visibleLeft, visibleRight);
    rightFrequencyHz = clamp(rightFrequencyHz, visibleLeft, visibleRight);
    if (rightFrequencyHz < leftFrequencyHz) {
      const temporary = leftFrequencyHz;
      leftFrequencyHz = rightFrequencyHz;
      rightFrequencyHz = temporary;
    }
    if (rightFrequencyHz < leftFrequencyHz + safeMinimumWidth) rightFrequencyHz = Math.min(visibleRight, leftFrequencyHz + safeMinimumWidth);
    if (rightFrequencyHz < leftFrequencyHz + safeMinimumWidth) leftFrequencyHz = Math.max(visibleLeft, rightFrequencyHz - safeMinimumWidth);
  }
  return { leftFrequencyHz, rightFrequencyHz };
}

function createRfFilterBandFromDisplayEdges(anchorFrequencyHz, leftFrequencyHz, rightFrequencyHz, mode, currentLow, currentHigh, minimumWidthHz = 10) {
  if (rightFrequencyHz < leftFrequencyHz) {
    const temporary = leftFrequencyHz;
    leftFrequencyHz = rightFrequencyHz;
    rightFrequencyHz = temporary;
  }
  minimumWidthHz = Math.max(10, Math.round(Number(minimumWidthHz) || 10));
  if (mode === "lower") {
    let outer = Math.max(0, Math.round(anchorFrequencyHz - leftFrequencyHz));
    let inner = Math.max(0, Math.round(anchorFrequencyHz - rightFrequencyHz));
    if (outer < inner + minimumWidthHz) outer = inner + minimumWidthHz;
    return { low: -outer, high: -inner };
  }
  if (mode === "upper") {
    let inner = Math.max(0, Math.round(leftFrequencyHz - anchorFrequencyHz));
    let outer = Math.max(0, Math.round(rightFrequencyHz - anchorFrequencyHz));
    if (outer < inner + minimumWidthHz) outer = inner + minimumWidthHz;
    return { low: inner, high: outer };
  }
  if (mode === "symmetric") {
    const magnitude = Math.max(minimumWidthHz, Math.round(Math.max(Math.abs(anchorFrequencyHz - leftFrequencyHz), Math.abs(rightFrequencyHz - anchorFrequencyHz))));
    return { low: -magnitude, high: magnitude };
  }
  let low = Math.round(leftFrequencyHz - anchorFrequencyHz);
  let high = Math.round(rightFrequencyHz - anchorFrequencyHz);
  if (high < low) {
    const temporary = low;
    low = high;
    high = temporary;
  }
  if (high < low + minimumWidthHz) high = low + minimumWidthHz;
  return { low, high };
}

function stopOverlayPointerEvent(event) {
  if (event && (event.type === "wheel" || event.type === "contextmenu" || event.type === "dblclick")) {
    event.preventDefault();
  }
  if (event) event.stopPropagation();
}

function getEventElement(event) {
  const target = event ? event.target : null;
  if (!target) return null;
  if (target.nodeType === 1) return target;
  return target.parentElement || null;
}

function closestEventElement(event, selector) {
  const target = getEventElement(event);
  return target && target.closest ? target.closest(selector) : null;
}

function setClickableText(node, text) {
  if (!node) return;
  const value = String(text === null || text === undefined ? "" : text);
  if (node.dataset.clickText === value && node.firstElementChild && node.firstElementChild.classList && node.firstElementChild.classList.contains("button-hit-text")) return;
  node.dataset.clickText = value;
  node.textContent = "";
  const span = document.createElement("span");
  span.className = "button-hit-text";
  span.textContent = value;
  node.appendChild(span);
}

function hardenClickableTextTargets(root = document) {
  if (!root || !root.querySelectorAll) return;
  root.querySelectorAll('button, [role="button"], [data-action], .rf-overlay-meter-label').forEach((node) => {
    if (!node || node.childNodes.length !== 1 || node.childNodes[0].nodeType !== 3) return;
    setClickableText(node, node.childNodes[0].nodeValue || "");
  });
}

function isFrequencyValue(value) {
  if (value === null || value === undefined) return false;
  return Number.isFinite(Number(value));
}

function pickFrequencyValue(...values) {
  for (const value of values) {
    if (isFrequencyValue(value)) return Math.max(0, Math.round(Number(value)));
  }
  return 0;
}

function overlayHasFrequencyValue(overlay) {
  return !!overlay && (isFrequencyValue(overlay.markerTunedFrequencyHz) || isFrequencyValue(overlay.tunedFrequencyHz) || isFrequencyValue(overlay.centerFrequencyHz));
}

function freezeRfOverlayPlacement(channelIndex) {
  const refs = getOverlayRefs(channelIndex);
  if (!refs.panel || refs.panel.hidden) return;
  state.overlayPlacementFreezeChannel = channelIndex;
}

function releaseRfOverlayPlacement(channelIndex) {
  if (state.overlayPlacementFreezeChannel !== channelIndex) return;
  state.overlayPlacementFreezeChannel = -1;
  scheduleRender();
}

function isPrimaryOverlayPointerEvent(event) {
  if (!event) return true;
  if ("button" in event && event.button !== 0) return false;
  if (event.pointerType === "mouse" && "buttons" in event && event.buttons !== 0) return false;
  return true;
}
















function formatOverlayFrequencyMhz(value) {
  const hz = Math.max(0, Math.round(value));
  const mhz = String(Math.floor(hz / 1000000)).padStart(3, "0");
  const rest = String(hz % 1000000).padStart(6, "0");
  return `${mhz}.${rest.slice(0, 3)}.${rest.slice(3)}`;
}

function setOverlayFrequencyDisplay(node, value) {
  if (!node || node.dataset.editing === "1") return;
  const text = formatOverlayFrequencyMhz(value);
  if (node.dataset.frequencyText === text) return;
  node.dataset.frequencyText = text;
  const digits = text.replace(/\D/g, "");
  const firstUsedDigit = digits.search(/[1-9]/);
  const unusedDigitLimit = firstUsedDigit < 0 ? digits.length - 1 : firstUsedDigit;
  let digitIndex = 0;
  node.innerHTML = "";
  for (const ch of text) {
    const span = document.createElement("span");
    span.textContent = ch;
    if (/\d/.test(ch)) {
      span.className = digitIndex < unusedDigitLimit ? "freq-digit unused" : "freq-digit";
      const power = digits.length - digitIndex - 1;
      span.dataset.step = String(Math.pow(10, Math.max(0, power)));
      digitIndex++;
    } else {
      span.className = "freq-separator";
    }
    node.appendChild(span);
  }
  const editZone = document.createElement("span");
  editZone.className = "freq-edit-zone";
  editZone.dataset.editZone = "1";
  editZone.setAttribute("aria-hidden", "true");
  node.appendChild(editZone);
}

function parseOverlayFrequencyInput(value) {
  let text = String(value || "").trim().toLowerCase();
  if (!text) return 0;
  text = text.replace(/\s+/g, "").replace(/,/g, "");
  let multiplier = 1;
  if (text.endsWith("mhz")) {
    multiplier = 1000000;
    text = text.slice(0, -3);
  } else if (text.endsWith("m")) {
    multiplier = 1000000;
    text = text.slice(0, -1);
  } else if (text.endsWith("khz")) {
    multiplier = 1000;
    text = text.slice(0, -3);
  } else if (text.endsWith("k")) {
    multiplier = 1000;
    text = text.slice(0, -1);
  } else if (text.endsWith("hz")) {
    text = text.slice(0, -2);
  }
  if ((text.match(/\./g) || []).length > 1) {
    const grouped = text.replace(/\./g, "");
    const groupedValue = Number.parseInt(grouped, 10);
    return Number.isFinite(groupedValue) ? Math.max(0, groupedValue) : 0;
  }
  const numeric = Number.parseFloat(text);
  if (!Number.isFinite(numeric)) return 0;
  if (multiplier === 1 && text.includes(".") && numeric < 1000) multiplier = 1000000;
  return Math.max(0, Math.round(numeric * multiplier));
}

function normalizeTuningStepHz(value) {
  const hz = Math.max(1, Math.round(Number(value) || 1));
  const found = TUNING_STEP_OPTIONS.find((item) => item.hz === hz);
  return found ? found.hz : 1;
}

function getTuningDragStepHz() {
  state.tuningDragStepHz = normalizeTuningStepHz(state.tuningDragStepHz);
  return state.tuningDragStepHz;
}

function getTuningMouseWheelStepHz() {
  state.tuningMouseWheelStepHz = normalizeTuningStepHz(state.tuningMouseWheelStepHz);
  return state.tuningMouseWheelStepHz;
}

function getTuningStepLabel(value) {
  const hz = normalizeTuningStepHz(value);
  const found = TUNING_STEP_OPTIONS.find((item) => item.hz === hz);
  return found ? found.label : "1Hz";
}

function setTuningDragStepHz(value) {
  if (!requireUiPermission("change_frequency")) return;
  state.tuningDragStepHz = normalizeTuningStepHz(value);
  state.overlayStepOptionsKey = "";
  state.overlayStepOptionsKeyB = "";
  persistSettings();
  syncRfOverlayStepOptions(0, true);
  syncRfOverlayStepOptions(1, true);
}

function setTuningMouseWheelStepHz(value) {
  if (!requireUiPermission("change_frequency")) return;
  state.tuningMouseWheelStepHz = normalizeTuningStepHz(value);
  state.overlayStepOptionsKey = "";
  state.overlayStepOptionsKeyB = "";
  persistSettings();
  syncRfOverlayStepOptions(0, true);
  syncRfOverlayStepOptions(1, true);
}

function setTuningSnapDragEnabled(enabled) {
  if (!requireUiPermission("change_frequency")) return;
  state.tuningSnapDragEnabled = !!enabled;
  state.overlayStepOptionsKey = "";
  state.overlayStepOptionsKeyB = "";
  persistSettings();
  syncRfOverlayStepOptions(0, true);
  syncRfOverlayStepOptions(1, true);
}

function setTuningSnapMouseWheelEnabled(enabled) {
  if (!requireUiPermission("change_frequency")) return;
  state.tuningSnapMouseWheelEnabled = !!enabled;
  state.overlayStepOptionsKey = "";
  state.overlayStepOptionsKeyB = "";
  persistSettings();
  syncRfOverlayStepOptions(0, true);
  syncRfOverlayStepOptions(1, true);
}

function snapFrequencyToTuningStep(frequencyHz, stepHz = 1) {
  const frequency = Math.max(0, Math.round(Number(frequencyHz) || 0));
  const step = Math.max(1, Math.round(Number(stepHz) || 1));
  return Math.max(0, Math.round(frequency / step) * step);
}

function steppedFrequencyBySteps(frequencyHz, steps) {
  const step = getTuningMouseWheelStepHz();
  const base = state.tuningSnapMouseWheelEnabled ? snapFrequencyToTuningStep(frequencyHz, step) : Math.max(0, Math.round(Number(frequencyHz) || 0));
  return Math.max(0, Math.round(base + Math.round(Number(steps) || 0) * step));
}

function steppedFrequencyByDigitSteps(frequencyHz, steps, digitStepHz) {
  const step = Math.max(1, Math.round(Number(digitStepHz) || 1));
  const base = Math.max(0, Math.round(Number(frequencyHz) || 0));
  return Math.max(0, Math.round(base + Math.round(Number(steps) || 0) * step));
}

function getOverlayWheelDigit(event) {
  let digit = closestEventElement(event, ".freq-digit");
  if (digit) return digit;
  if (!document.elementFromPoint) return null;
  const node = document.elementFromPoint(event.clientX, event.clientY);
  return node && node.closest ? node.closest(".freq-digit") : null;
}

function getPendingOverlayWheelFrequency(node, fallback) {
  const now = performance.now();
  const untilAt = Number.parseFloat(node.dataset.pendingWheelUntilAt || "0");
  const frequency = Number.parseInt(node.dataset.pendingWheelFrequencyHz || "0", 10);
  if (untilAt > now && Number.isFinite(frequency)) return Math.max(0, frequency);
  node.dataset.pendingWheelFrequencyHz = "0";
  node.dataset.pendingWheelUntilAt = "0";
  return fallback;
}

function setPendingOverlayWheelFrequency(node, frequencyHz) {
  node.dataset.pendingWheelFrequencyHz = String(Math.max(0, Math.round(Number(frequencyHz) || 0)));
  node.dataset.pendingWheelUntilAt = String(performance.now() + RF_FREQUENCY_DRAG_RELEASE_HOLDOFF_MS * 2);
}

function getOverlayFrequencyDisplayHz(node, serverFrequencyHz) {
  const serverFrequency = Math.max(0, Math.round(Number(serverFrequencyHz) || 0));
  const pendingFrequency = getPendingOverlayWheelFrequency(node, serverFrequency);
  if (pendingFrequency > 0 && Math.abs(pendingFrequency - serverFrequency) <= 0) {
    node.dataset.pendingWheelFrequencyHz = "0";
    node.dataset.pendingWheelUntilAt = "0";
    return serverFrequency;
  }
  return pendingFrequency;
}

function getPendingRfWheelTuneFrequency(channelIndex) {
  if (state.rfWheelTuneChannel !== channelIndex) return 0;
  if (performance.now() > state.rfWheelTuneUntilAt) return 0;
  return Math.max(0, Math.round(Number(state.rfWheelTuneFrequencyHz) || 0));
}

function setPendingRfWheelTuneFrequency(channelIndex, frequencyHz) {
  state.rfWheelTuneChannel = Number.isFinite(channelIndex) ? channelIndex : channel();
  state.rfWheelTuneFrequencyHz = Math.max(0, Math.round(Number(frequencyHz) || 0));
  state.rfWheelTuneUntilAt = performance.now() + RF_FREQUENCY_DRAG_RELEASE_HOLDOFF_MS;
}

function steppedFrequencyFromDrag(startFrequencyHz, deltaHz) {
  const step = getTuningDragStepHz();
  const start = Math.max(0, Math.round(Number(startFrequencyHz) || 0));
  const base = state.tuningSnapDragEnabled ? snapFrequencyToTuningStep(start, step) : start;
  const stepDelta = Math.round((Number(deltaHz) || 0) / step) * step;
  return Math.max(0, Math.round(base + stepDelta));
}

function getWheelStepCount(event) {
  let steps = Math.trunc(-event.deltaY / 120);
  if (steps === 0) steps = event.deltaY < 0 ? 1 : -1;
  return steps;
}

function isAnyOverlayPopupOpen() {
  for (const channelIndex of OVERLAY_CHANNELS) {
    const refs = getOverlayRefs(channelIndex);
    if (refs.modePopup && !refs.modePopup.hidden) return true;
    if (refs.bandPopup && !refs.bandPopup.hidden) return true;
    if (refs.agcPopup && !refs.agcPopup.hidden) return true;
    if (refs.audioPopup && !refs.audioPopup.hidden) return true;
    if (refs.dspPopup && !refs.dspPopup.hidden) return true;
    if (refs.stepPopup && !refs.stepPopup.hidden) return true;
  }
  return false;
}

function changeOverlayFrequencyDigit(event, channelIndex, steps) {
  if (!requireUiPermission("change_frequency")) {
    if (event) stopOverlayPointerEvent(event);
    return;
  }
  const refs = getOverlayRefs(channelIndex);
  if (!refs.frequency || refs.frequency.dataset.editing === "1") return;
  if (isAnyOverlayPopupOpen()) return;
  const digit = closestEventElement(event, ".freq-digit");
  if (!digit || !refs.frequency.contains(digit)) return;
  stopOverlayPointerEvent(event);
  freezeRfOverlayPlacement(channelIndex);
  const baseFrequency = pickFrequencyValue(getOverlayChannelTunedFrequencyHz(channelIndex), getRfTunedFrequencyHz(), intValue(el.frequency, 0));
  const current = getPendingOverlayWheelFrequency(refs.frequency, baseFrequency);
  const frequency = steppedFrequencyByDigitSteps(current, steps, Number.parseInt(digit.dataset.step || "1", 10));
  setPendingOverlayWheelFrequency(refs.frequency, frequency);
  setOverlayFrequencyDisplay(refs.frequency, frequency);
  sendGadgetVfoFrequency(frequency, channelIndex);
}

function shouldBeginOverlayFrequencyEdit(event) {
  if (!event) return true;
  if (closestEventElement(event, ".freq-digit")) return false;
  return true;
}

function beginOverlayFrequencyEdit(channelIndex, event) {
  if (event) stopOverlayPointerEvent(event);
  if (!requireUiPermission("change_frequency")) return;
  if (isAnyOverlayPopupOpen()) return;
  const refs = getOverlayRefs(channelIndex);
  const node = refs.frequency;
  if (!node || node.dataset.editing === "1") return;
  const current = pickFrequencyValue(getOverlayChannelTunedFrequencyHz(channelIndex), getRfTunedFrequencyHz(), intValue(el.frequency, 0));
  const text = formatOverlayFrequencyMhz(current);
  state.overlayFrequencyEditChannel = channelIndex;
  node.dataset.editing = "1";
  node.dataset.frequencyText = text;
  node.classList.add("editing");
  node.innerHTML = "";
  const input = document.createElement("input");
  input.className = "rf-overlay-frequency-input";
  input.type = "text";
  input.inputMode = "decimal";
  input.autocomplete = "off";
  input.spellcheck = false;
  input.value = text;
  input.addEventListener("keydown", (inputEvent) => {
    if (inputEvent.key === "Enter") {
      inputEvent.preventDefault();
      stopOverlayPointerEvent(inputEvent);
      finishOverlayFrequencyEdit(channelIndex, true);
    } else if (inputEvent.key === "Escape") {
      inputEvent.preventDefault();
      stopOverlayPointerEvent(inputEvent);
      finishOverlayFrequencyEdit(channelIndex, false);
    }
  });
  input.addEventListener("blur", () => finishOverlayFrequencyEdit(channelIndex, true));
  node.appendChild(input);
  input.focus();
  input.select();
}

function finishOverlayFrequencyEdit(channelIndex, commit) {
  const refs = getOverlayRefs(channelIndex);
  const node = refs.frequency;
  if (!node || node.dataset.editing !== "1") return;
  const current = pickFrequencyValue(getOverlayChannelTunedFrequencyHz(channelIndex), getRfTunedFrequencyHz(), intValue(el.frequency, 0));
  const input = node.querySelector ? node.querySelector(".rf-overlay-frequency-input") : null;
  const enteredText = input ? input.value : (node.textContent || "");
  node.classList.remove("editing");
  node.dataset.editing = "0";
  node.dataset.frequencyText = "";
  state.overlayFrequencyEditChannel = -1;
  const frequency = parseOverlayFrequencyInput(enteredText);
  if (commit && frequency > 0 && canUsePermission("change_frequency")) {
    setOverlayFrequencyDisplay(node, frequency);
    sendGadgetVfoFrequency(frequency, channelIndex);
  } else {
    setOverlayFrequencyDisplay(node, current);
  }
}

function wheelOverlayFrequency(event, channelIndex) {
  if (!requireUiPermission("change_frequency")) {
    if (event) stopOverlayPointerEvent(event);
    return;
  }
  const refs = getOverlayRefs(channelIndex);
  if (refs.frequency && refs.frequency.dataset.editing === "1") return;
  if (isAnyOverlayPopupOpen()) return;
  const digit = getOverlayWheelDigit(event);
  if (!digit || !refs.frequency || !refs.frequency.contains(digit)) return;
  stopOverlayPointerEvent(event);
  freezeRfOverlayPlacement(channelIndex);
  const baseFrequency = pickFrequencyValue(getOverlayChannelTunedFrequencyHz(channelIndex), getRfTunedFrequencyHz(), intValue(el.frequency, 0));
  const current = getPendingOverlayWheelFrequency(refs.frequency, baseFrequency);
  const frequency = steppedFrequencyByDigitSteps(current, getWheelStepCount(event), Number.parseInt(digit.dataset.step || "1", 10));
  setPendingOverlayWheelFrequency(refs.frequency, frequency);
  setOverlayFrequencyDisplay(refs.frequency, frequency);
  sendGadgetVfoFrequency(frequency, channelIndex);
}

function getVfoChannelLabel(channelIndex = channel()) {
  if (receiver() === 1) return "B";
  if (channelIndex === 0) return "A";
  if (channelIndex === 1) return "B";
  return String(channelIndex);
}

function shouldShowReceiverZeroVfoB() {
  return receiver() === 0 && state.splitEnabled && !state.rx2Enabled && state.hasVfoByChannel[1];
}

function shouldShowOverlayChannel(channelIndex) {
  if (receiver() === 1) return channelIndex === 0;
  if (channelIndex === 0) return true;
  if (channelIndex === 1) return shouldShowReceiverZeroVfoB();
  return false;
}

function getOverlayChannelTunedFrequencyHz(channelIndex) {
  const frequencyState = getEffectiveFrequencyState(channelIndex);
  if (frequencyState.hasVfo) return frequencyState.vfoHz;
  if (channelIndex >= 0 && channelIndex < state.vfoByChannel.length && state.hasVfoByChannel[channelIndex]) return state.vfoByChannel[channelIndex];
  return 0;
}

function isOverlayTxChannel(channelIndex) {
  if (state.hasTxRouting) {
    const rxIndex = receiver();
    if (rxIndex === 1) return state.txReceiverIndex === 1 && channelIndex === 0;
    if (rxIndex === 0) return state.txReceiverIndex === 0 && state.txChannelIndex === channelIndex;
    return false;
  }
  return state.splitEnabled ? channelIndex === 1 : channelIndex === 0;
}

function formatFilterWidthCompact(valueHz) {
  const absHz = Math.abs(valueHz);
  if (absHz >= 1000) return `${(absHz / 1000).toFixed(1)}K`;
  return `${absHz}Hz`;
}

function createOverlayState(text, className = "", action = "", channelIndex = 0) {
  const span = document.createElement("span");
  span.className = className ? `rf-overlay-state ${className}` : "rf-overlay-state";
  setClickableText(span, text);
  if (action) {
    span.dataset.action = action;
    span.dataset.channel = String(channelIndex);
    span.tabIndex = 0;
    span.title = action === "ctun" ? "Toggle CTUN" : action === "split" ? "Toggle Split" : action === "collapse" ? "Toggle VFO controls" : action === "band" ? "Choose band" : "";
  }
  return span;
}

function syncRfOverlayModeOptions(channelIndex, force = false) {
  const refs = getOverlayRefs(channelIndex);
  if (!refs.modePopup) return;
  const modes = Array.from(el.mode.options).map((option) => String(option.value || option.textContent || "").toUpperCase()).filter(Boolean);
  const selected = String(getReceiverChannelStateValue(channelIndex, "currentModulation", state.currentModulation || el.mode.value || "")).toUpperCase();
  const key = `${selected}|${modes.join("|")}`;
  const stateKeyName = channelIndex === 1 ? "overlayModeOptionsKeyB" : "overlayModeOptionsKey";
  if (!force && state[stateKeyName] === key && refs.modePopup.childElementCount === modes.length) return;
  state[stateKeyName] = key;
  refs.modePopup.innerHTML = "";
  for (const mode of modes) {
    const button = document.createElement("button");
    button.type = "button";
    setClickableText(button, mode);
    button.dataset.mode = mode;
    button.classList.toggle("active", mode === selected);
    button.addEventListener("pointerdown", (event) => {
      stopOverlayPointerEvent(event);
    });
    button.addEventListener("click", (event) => {
      stopOverlayPointerEvent(event);
      setModeFromOverlay(mode, channelIndex);
    });
    refs.modePopup.appendChild(button);
  }
}

function positionModePopup(channelIndex) {
  const refs = getOverlayRefs(channelIndex);
  if (!refs.panel || !refs.modePopup || !refs.modeText) return;
  const panelRect = refs.panel.getBoundingClientRect();
  const modeRect = refs.modeText.getBoundingClientRect();
  const popupWidth = refs.modePopup.offsetWidth || 150;
  let left = Math.round(modeRect.left - panelRect.left);
  const top = Math.round(modeRect.bottom - panelRect.top + 5);
  left = clamp(left, 6, Math.max(6, Math.round(panelRect.width - popupWidth - 6)));
  refs.panel.style.setProperty("--mode-popup-left", `${left}px`);
  refs.panel.style.setProperty("--mode-popup-top", `${top}px`);
}

function getNrDisplayText() {
  if (!state.nrEnabled) return "NR";
  if (state.nrMode === 3) return "NNR";
  return state.nrMode === 2 ? "NR2" : "NR";
}

function getActiveDspLabels() {
  const labels = [];
  if (state.nrEnabled) labels.push(getNrDisplayText());
  if (state.nbEnabled) labels.push(state.nbMode > 1 ? "NB2" : "NB");
  if (state.snbEnabled) labels.push("SNB");
  if (state.anfEnabled) labels.push("ANF");
  if (state.binEnabled) labels.push("BIN");
  return labels;
}

function getAgcDisplayText(channelIndex = channel()) {
  const mode = String(getReceiverChannelStateValue(channelIndex, "agcMode", state.agcMode || "OFF")).trim().toUpperCase();
  if (!mode || mode === "OFF" || mode === "FIXD" || mode === "FIXED") return "AGC OFF";
  if (mode === "LONG") return "AGC LONG";
  if (mode === "SLOW") return "AGC SLOW";
  if (mode === "MED" || mode === "NORMAL") return "AGC MED";
  if (mode === "FAST") return "AGC FAST";
  if (mode === "CUST" || mode === "CUSTOM") return "AGC CUST";
  return `AGC ${mode}`;
}

function isAgcActive(channelIndex = channel()) {
  return getAgcDisplayText(channelIndex) !== "AGC OFF";
}

function normalizeAgcModeName(mode) {
  const text = String(mode || "").trim().toUpperCase();
  if (!text || text === "OFF" || text === "FIXD" || text === "FIXED") return "OFF";
  if (text === "MED" || text === "MEDIUM" || text === "NORMAL") return "NORMAL";
  if (text === "CUST") return "CUSTOM";
  return text;
}

function getAgcPopupItems() {
  return [
    { label: "OFF", value: "off", key: "OFF" },
    { label: "LONG", value: "long", key: "LONG" },
    { label: "SLOW", value: "slow", key: "SLOW" },
    { label: "MED", value: "normal", key: "NORMAL" },
    { label: "FAST", value: "fast", key: "FAST" },
    { label: "CUSTOM", value: "custom", key: "CUSTOM" }
  ];
}

function isAgcItemActive(item, channelIndex = channel()) {
  return normalizeAgcModeName(getReceiverChannelStateValue(channelIndex, "agcMode", state.agcMode)) === item.key;
}

function updateRfOverlayAgcButton(channelIndex) {
  const refs = getOverlayRefs(channelIndex);
  if (!refs.agcButton) return;
  setClickableText(refs.agcButton, "AGC");
  refs.agcButton.title = getAgcDisplayText(channelIndex);
  refs.agcButton.classList.toggle("active", refs.agcPopup && !refs.agcPopup.hidden);
}

function syncRfOverlayAgcOptions(channelIndex, force = false) {
  const refs = getOverlayRefs(channelIndex);
  if (!refs.agcPopup) return;
  const items = getAgcPopupItems();
  const selected = normalizeAgcModeName(getReceiverChannelStateValue(channelIndex, "agcMode", state.agcMode));
  const agcAuto = !!getReceiverChannelStateValue(channelIndex, "agcAuto", state.agcAuto);
  const agcGain = getReceiverChannelStateValue(channelIndex, "agcGain", state.agcGain);
  const key = `${selected}|${items.map((item) => `${item.label}:${selected === item.key ? 1 : 0}`).join("|")}`;
  const stateKeyName = channelIndex === 1 ? "overlayAgcOptionsKeyB" : "overlayAgcOptionsKey";
  if (!force && state[stateKeyName] === key && refs.agcPopup.childElementCount > 0) {
    const slider = refs.agcPopup.querySelector(".rf-overlay-agc-gain-slider");
    const gainValue = refs.agcPopup.querySelector(".rf-overlay-agc-gain-value");
    const autoCheck = refs.agcPopup.querySelector(".rf-overlay-agc-auto-row input");
    if (slider) {
      slider.value = String(agcGain);
      updateRangeSliderVisual(slider);
    }
    if (gainValue) gainValue.textContent = String(agcGain);
    if (autoCheck) autoCheck.checked = agcAuto;
    return;
  }
  state[stateKeyName] = key;
  refs.agcPopup.innerHTML = "";

  const controls = document.createElement("div");
  controls.className = "rf-overlay-agc-controls";

  const gainRow = document.createElement("div");
  gainRow.className = "rf-overlay-agc-gain-row";
  const gainLabel = document.createElement("span");
  gainLabel.textContent = "Gain";
  const gainValue = document.createElement("span");
  gainValue.className = "rf-overlay-agc-gain-value";
  gainValue.textContent = String(agcGain);
  gainRow.appendChild(gainLabel);
  gainRow.appendChild(gainValue);

  const slider = document.createElement("input");
  slider.type = "range";
  slider.className = "rf-overlay-agc-gain-slider";
  slider.setAttribute("aria-label", "AGC gain");
  slider.title = "AGC gain";
  slider.min = "-20";
  slider.max = "120";
  slider.step = "1";
  slider.value = String(agcGain);
  bindRangeSliderVisual(slider);
  slider.addEventListener("pointerdown", (event) => {
    stopOverlayPointerEvent(event);
    disableAgcAutoFromManualGain(channelIndex);
  });
  slider.addEventListener("input", (event) => {
    stopOverlayPointerEvent(event);
    disableAgcAutoFromManualGain(channelIndex);
    setAgcGainFromOverlay(slider.value, channelIndex, false);
    gainValue.textContent = String(state.agcGain);
    updateRangeSliderVisual(slider);
  });
  slider.addEventListener("change", (event) => {
    stopOverlayPointerEvent(event);
    disableAgcAutoFromManualGain(channelIndex);
    setAgcGainFromOverlay(slider.value, channelIndex, true);
    gainValue.textContent = String(state.agcGain);
    updateRangeSliderVisual(slider);
  });

  const autoRow = document.createElement("label");
  autoRow.className = "rf-overlay-agc-auto-row";
  const autoCheck = document.createElement("input");
  autoCheck.type = "checkbox";
  autoCheck.checked = agcAuto;
  autoCheck.addEventListener("pointerdown", (event) => {
    stopOverlayPointerEvent(event);
  });
  autoCheck.addEventListener("change", (event) => {
    stopOverlayPointerEvent(event);
    setAgcAutoFromOverlay(autoCheck.checked, channelIndex);
  });
  const autoText = document.createElement("span");
  autoText.textContent = "Auto";
  autoRow.appendChild(autoCheck);
  autoRow.appendChild(autoText);

  controls.appendChild(gainRow);
  controls.appendChild(slider);
  controls.appendChild(autoRow);
  refs.agcPopup.appendChild(controls);

  for (const item of items) {
    const button = document.createElement("button");
    button.type = "button";
    setClickableText(button, item.label);
    button.classList.toggle("active", selected === item.key);
    button.addEventListener("pointerdown", (event) => {
      stopOverlayPointerEvent(event);
    });
    button.addEventListener("click", (event) => {
      stopOverlayPointerEvent(event);
      setAgcModeFromOverlay(item, channelIndex);
    });
    refs.agcPopup.appendChild(button);
  }
}

function positionAgcPopup(channelIndex) {
  const refs = getOverlayRefs(channelIndex);
  if (!refs.panel || !refs.agcPopup || !refs.agcButton) return;
  const panelRect = refs.panel.getBoundingClientRect();
  const buttonRect = refs.agcButton.getBoundingClientRect();
  const popupWidth = refs.agcPopup.offsetWidth || 150;
  let left = Math.round(buttonRect.left - panelRect.left);
  const top = Math.round(buttonRect.bottom - panelRect.top + 5);
  left = clamp(left, 6, Math.max(6, Math.round(panelRect.width - popupWidth - 6)));
  refs.panel.style.setProperty("--agc-popup-left", `${left}px`);
  refs.panel.style.setProperty("--agc-popup-top", `${top}px`);
}

function getOverlayAudioChannel(channelIndex) {
  if (receiver() === 1) return 0;
  return channelIndex === 1 ? 1 : 0;
}

function updateRfOverlayAudioButton(channelIndex) {
  const refs = getOverlayRefs(channelIndex);
  if (!refs.audioButton) return;
  const rx = receiver();
  const muted = !!state.rxMute[rx];
  const iconName = muted ? "speaker-mute-32.png" : "speaker-32.png";
  refs.audioButton.title = muted ? "Audio muted" : "Audio";
  refs.audioButton.classList.toggle("active", refs.audioPopup && !refs.audioPopup.hidden);
  if (refs.audioFallback) refs.audioFallback.textContent = muted ? "Mut" : "Vol";
  if (!refs.audioIcon) return;
  if (refs.audioIcon.dataset.iconName === iconName) return;
  const wasLoaded = refs.audioButton.classList.contains("image-loaded");
  const hasImageMode = refs.audioButton.dataset.imageMode === "1" || wasLoaded;
  refs.audioIcon.dataset.iconName = iconName;
  refs.audioButton.classList.toggle("image-loading", hasImageMode);
  if (!hasImageMode) {
    refs.audioIcon.classList.remove("loaded");
    refs.audioButton.classList.remove("image-loaded");
    refs.audioButton.classList.remove("image-loading");
    refs.audioButton.dataset.imageMode = "0";
    refs.audioIcon.removeAttribute("src");
  }
  refs.audioIcon.onload = () => {
    if (refs.audioIcon.dataset.iconName !== iconName) return;
    refs.audioIcon.classList.add("loaded");
    refs.audioButton.classList.add("image-loaded");
    refs.audioButton.classList.remove("image-loading");
    refs.audioButton.dataset.imageMode = "1";
  };
  refs.audioIcon.onerror = () => {
    if (refs.audioIcon.dataset.iconName !== iconName) return;
    refs.audioIcon.classList.remove("loaded");
    refs.audioButton.classList.remove("image-loaded");
    refs.audioButton.classList.remove("image-loading");
    refs.audioButton.dataset.imageMode = "0";
    refs.audioIcon.removeAttribute("src");
  };
  refs.audioIcon.src = iconName;
}

function setAudioMuteFromOverlay(enabled, channelIndex = 0) {
  const rx = receiver();
  state.rxMute[rx] = !!enabled;
  setReceiverChannelAudioMute(rx, state.rxMute[rx]);
  sendTciCommand("RX_MUTE", [rx, boolText(state.rxMute[rx])]);
  syncRfOverlayAudioOptions(channelIndex, true);
  updateRfOverlayAudioButton(channelIndex);
  scheduleRender();
}

function setAudioAfFromOverlay(value, channelIndex = 0, immediate = false) {
  const rx = receiver();
  const chan = getOverlayAudioChannel(channelIndex);
  const af = clamp(Number.parseInt(value, 10), 0, 100);
  if (!Number.isFinite(af)) return;
  state.rxAf[rx][chan] = af;
  updateReceiverChannelState(rx, chan, (channelState) => {
    channelState.af = af;
  });
  setLocalControlHoldoff(`rx_volume_${rx}_${chan}`, af, immediate ? 1200 : 900);
  const db = audioPercentToDb(af);
  sendCoalescedTciCommand(`rx_volume_${rx}_${chan}`, "RX_VOLUME", [rx, chan, db.toFixed(2)], COALESCED_FAST_COMMAND_INTERVAL_MS, immediate);
  scheduleRender();
}

function setAudioBalanceFromOverlay(value, channelIndex = 0, immediate = false) {
  const rx = receiver();
  const chan = getOverlayAudioChannel(channelIndex);
  const balance = clamp(Number.parseInt(value, 10), -40, 40);
  if (!Number.isFinite(balance)) return;
  state.rxBalance[rx][chan] = balance;
  updateReceiverChannelState(rx, chan, (channelState) => {
    channelState.balance = balance;
  });
  setLocalControlHoldoff(`rx_balance_${rx}_${chan}`, balance, immediate ? 1200 : 900);
  sendCoalescedTciCommand(`rx_balance_${rx}_${chan}`, "RX_BALANCE", [rx, chan, (-balance).toFixed(2)], COALESCED_FAST_COMMAND_INTERVAL_MS, immediate);
  scheduleRender();
}

function setSqlEnableFromOverlay(enabled, channelIndex = 0) {
  const rx = receiver();
  state.sqlEnabled[rx] = !!enabled;
  setReceiverChannelSqlState(rx, "sqlEnabled", state.sqlEnabled[rx]);
  sendTciCommand("SQL_ENABLE", [rx, boolText(state.sqlEnabled[rx])]);
  syncRfOverlayAudioOptions(channelIndex, true);
  scheduleRender();
}

function setSqlLevelFromOverlay(value, channelIndex = 0, immediate = false) {
  const rx = receiver();
  const level = clamp(Number.parseInt(value, 10), -160, 0);
  if (!Number.isFinite(level)) return;
  state.sqlLevel[rx] = level;
  setReceiverChannelSqlState(rx, "sqlLevel", level);
  setLocalControlHoldoff(`sql_level_${rx}`, level, immediate ? 1200 : 900);
  sendCoalescedTciCommand(`sql_level_${rx}`, "SQL_LEVEL", [rx, level], COALESCED_FAST_COMMAND_INTERVAL_MS, immediate);
  scheduleRender();
}

function getSqlSliderPercent(dbm) {
  const value = Number(dbm);
  if (!Number.isFinite(value)) return 0;
  return clamp(((value + 160) * 100) / 160, 0, 100);
}

function getSqlSignalDbm(channelIndex = 0) {
  if (state.txActive || !state.hasSignalDbm) return -160;
  return clamp(state.signalDbm, -160, 0);
}

function applySqlSliderVisual(slider, channelIndex = 0) {
  if (!slider || slider.dataset.audioRole !== "sql") return;
  const sqlLevel = clamp(Number.parseInt(slider.value, 10), -160, 0);
  const signalDbm = getSqlSignalDbm(channelIndex);
  const sqlPct = clamp(getSqlSliderPercent(sqlLevel), 0, 100);
  const signalPct = clamp(getSqlSliderPercent(signalDbm), 0, 100);
  const green = "rgba(65, 210, 84, 0.92)";
  const red = "rgba(232, 58, 52, 0.94)";
  const dark = "rgba(92, 96, 102, 0.92)";
  const signalStop = signalPct >= 99.75 ? 100 : signalPct;
  let background;
  if (signalStop <= 0.05) {
    background = `linear-gradient(90deg, ${dark} 0%, ${dark} 100%)`;
  } else if (signalStop > sqlPct) {
    background = `linear-gradient(90deg, ${green} 0%, ${green} ${sqlPct.toFixed(2)}%, ${red} ${sqlPct.toFixed(2)}%, ${red} ${signalStop.toFixed(2)}%, ${dark} ${signalStop.toFixed(2)}%, ${dark} 100%)`;
  } else {
    background = `linear-gradient(90deg, ${green} 0%, ${green} ${signalStop.toFixed(2)}%, ${dark} ${signalStop.toFixed(2)}%, ${dark} 100%)`;
  }
  slider.style.setProperty("--sql-slider-background", background);
  slider.title = `Signal ${signalDbm.toFixed(1)} dBm, SQL ${sqlLevel} dBm`;
}

function appendOverlayAudioSlider(controls, role, labelText, valueText, min, max, value, inputHandler, changeHandler, dblClickHandler, channelIndex = 0) {
  const row = document.createElement("div");
  row.className = "rf-overlay-audio-row";
  const label = document.createElement("span");
  label.textContent = labelText;
  const valueNode = document.createElement("span");
  valueNode.className = "rf-overlay-audio-value";
  valueNode.textContent = valueText(value);
  row.appendChild(label);
  row.appendChild(valueNode);

  const slider = document.createElement("input");
  slider.type = "range";
  slider.min = String(min);
  slider.max = String(max);
  slider.step = "1";
  slider.value = String(value);
  slider.setAttribute("aria-label", labelText);
  slider.title = labelText;
  slider.dataset.audioRole = role;
  slider.dataset.channelIndex = String(channelIndex);
  if (role === "sql") {
    slider.classList.add("rf-overlay-sql-slider");
    applySqlSliderVisual(slider, channelIndex);
  } else {
    bindRangeSliderVisual(slider);
  }
  slider.addEventListener("pointerdown", (event) => {
    stopOverlayPointerEvent(event);
  });
  slider.addEventListener("input", (event) => {
    stopOverlayPointerEvent(event);
    inputHandler(slider.value);
    valueNode.textContent = valueText(Number.parseInt(slider.value, 10));
    if (role === "sql") applySqlSliderVisual(slider, channelIndex);
  });
  slider.addEventListener("change", (event) => {
    stopOverlayPointerEvent(event);
    changeHandler(slider.value);
    valueNode.textContent = valueText(Number.parseInt(slider.value, 10));
    if (role === "sql") applySqlSliderVisual(slider, channelIndex);
  });
  if (dblClickHandler) {
    slider.addEventListener("dblclick", (event) => {
      stopOverlayPointerEvent(event);
      const nextValue = dblClickHandler();
      slider.value = String(nextValue);
      valueNode.textContent = valueText(nextValue);
    });
  }
  controls.appendChild(row);
  controls.appendChild(slider);
}

function updateOverlayAudioSlider(parent, role, value, valueText, channelIndex = 0) {
  const slider = parent.querySelector(`input[data-audio-role="${role}"]`);
  if (slider) slider.value = String(value);
  if (slider) {
    const valueNode = slider.previousElementSibling ? slider.previousElementSibling.querySelector(".rf-overlay-audio-value") : null;
    if (valueNode) valueNode.textContent = valueText(value);
    if (role === "sql") applySqlSliderVisual(slider, channelIndex);
    else updateRangeSliderVisual(slider);
  }
}

function syncRfOverlayAudioOptions(channelIndex, force = false) {
  const refs = getOverlayRefs(channelIndex);
  if (!refs.audioPopup) return;
  refs.audioPopup.dataset.channelIndex = String(channelIndex);
  const rx = receiver();
  const chan = getOverlayAudioChannel(channelIndex);
  const af = state.rxAf[rx][chan];
  const balance = state.rxBalance[rx][chan];
  const muted = !!state.rxMute[rx];
  const sqlEnabled = !!state.sqlEnabled[rx];
  const sqlLevel = state.sqlLevel[rx];
  const key = `${muted ? 1 : 0}|${sqlEnabled ? 1 : 0}`;
  const stateKeyName = channelIndex === 1 ? "overlayAudioOptionsKeyB" : "overlayAudioOptionsKey";
  if (!force && state[stateKeyName] === key && refs.audioPopup.childElementCount > 0) {
    updateOverlayAudioSlider(refs.audioPopup, "af", af, (value) => `${value}%`, channelIndex);
    updateOverlayAudioSlider(refs.audioPopup, "balance", balance, (value) => value === 0 ? "0" : value > 0 ? `+${value}` : String(value), channelIndex);
    updateOverlayAudioSlider(refs.audioPopup, "sql", sqlLevel, (value) => `${value}`, channelIndex);
    const muteCheckbox = refs.audioPopup.querySelector('input[data-audio-role="mute"]');
    const sqlCheckbox = refs.audioPopup.querySelector('input[data-audio-role="sqlEnable"]');
    if (muteCheckbox) muteCheckbox.checked = muted;
    if (sqlCheckbox) sqlCheckbox.checked = sqlEnabled;
    return;
  }
  state[stateKeyName] = key;
  refs.audioPopup.innerHTML = "";

  const controls = document.createElement("div");
  controls.className = "rf-overlay-audio-controls";

  const muteRow = document.createElement("label");
  muteRow.className = "rf-overlay-audio-check-row";
  const muteCheckbox = document.createElement("input");
  muteCheckbox.type = "checkbox";
  muteCheckbox.checked = muted;
  muteCheckbox.dataset.audioRole = "mute";
  const muteText = document.createElement("span");
  muteText.textContent = "Mute";
  muteRow.addEventListener("pointerdown", (event) => {
    stopOverlayPointerEvent(event);
  });
  muteCheckbox.addEventListener("change", (event) => {
    stopOverlayPointerEvent(event);
    setAudioMuteFromOverlay(muteCheckbox.checked, channelIndex);
  });
  muteRow.appendChild(muteCheckbox);
  muteRow.appendChild(muteText);
  controls.appendChild(muteRow);

  appendOverlayAudioSlider(controls, "af", "RX AF", (value) => `${value}%`, 0, 100, af, (value) => setAudioAfFromOverlay(value, channelIndex, false), (value) => setAudioAfFromOverlay(value, channelIndex, true), null, channelIndex);
  appendOverlayAudioSlider(controls, "balance", "Balance", (value) => value === 0 ? "0" : value > 0 ? `+${value}` : String(value), -40, 40, balance, (value) => setAudioBalanceFromOverlay(value, channelIndex, false), (value) => setAudioBalanceFromOverlay(value, channelIndex, true), () => {
    setAudioBalanceFromOverlay(0, channelIndex, true);
    return 0;
  }, channelIndex);

  const divider = document.createElement("div");
  divider.className = "rf-overlay-audio-divider";
  controls.appendChild(divider);

  const sqlRow = document.createElement("label");
  sqlRow.className = "rf-overlay-audio-check-row";
  const sqlCheckbox = document.createElement("input");
  sqlCheckbox.type = "checkbox";
  sqlCheckbox.checked = sqlEnabled;
  sqlCheckbox.dataset.audioRole = "sqlEnable";
  const sqlText = document.createElement("span");
  sqlText.textContent = "SQL";
  sqlRow.addEventListener("pointerdown", (event) => {
    stopOverlayPointerEvent(event);
  });
  sqlCheckbox.addEventListener("change", (event) => {
    stopOverlayPointerEvent(event);
    setSqlEnableFromOverlay(sqlCheckbox.checked, channelIndex);
  });
  sqlRow.appendChild(sqlCheckbox);
  sqlRow.appendChild(sqlText);
  controls.appendChild(sqlRow);

  appendOverlayAudioSlider(controls, "sql", "Squelch", (value) => `${value}`, -160, 0, sqlLevel, (value) => setSqlLevelFromOverlay(value, channelIndex, false), (value) => setSqlLevelFromOverlay(value, channelIndex, true), null, channelIndex);
  refs.audioPopup.appendChild(controls);
}

function positionAudioPopup(channelIndex) {
  const refs = getOverlayRefs(channelIndex);
  if (!refs.panel || !refs.audioPopup || !refs.audioButton) return;
  const panelRect = refs.panel.getBoundingClientRect();
  const buttonRect = refs.audioButton.getBoundingClientRect();
  const popupWidth = refs.audioPopup.offsetWidth || 190;
  let left = Math.round(buttonRect.left - panelRect.left);
  const top = Math.round(buttonRect.bottom - panelRect.top + 5);
  left = clamp(left, 6, Math.max(6, Math.round(panelRect.width - popupWidth - 6)));
  refs.panel.style.setProperty("--audio-popup-left", `${left}px`);
  refs.panel.style.setProperty("--audio-popup-top", `${top}px`);
}

function appendOverlayMutedItem(parent, text, active) {
  const span = document.createElement("span");
  span.className = active ? "rf-overlay-muted-item active" : "rf-overlay-muted-item";
  span.textContent = text;
  parent.appendChild(span);
}

function renderRfOverlayMutedRow(parent, channelIndex = channel()) {
  parent.innerHTML = "";
  appendOverlayMutedItem(parent, getAgcDisplayText(channelIndex), isAgcActive(channelIndex));
  const nbText = state.nbEnabled ? (state.nbMode > 1 ? "NB2" : "NB") : "NB";
  appendOverlayMutedItem(parent, getNrDisplayText(), state.nrEnabled);
  appendOverlayMutedItem(parent, nbText, state.nbEnabled);
  appendOverlayMutedItem(parent, "SNB", state.snbEnabled);
  appendOverlayMutedItem(parent, "ANF", state.anfEnabled);
  appendOverlayMutedItem(parent, "BIN", state.binEnabled);
}

function syncRfOverlayDspStates(channelIndex) {
  const refs = getOverlayRefs(channelIndex);
  if (!refs.dspStates) return;
  const labels = getActiveDspLabels();
  refs.dspStates.innerHTML = "";
  for (const label of labels) {
    const span = document.createElement("span");
    span.className = "rf-overlay-dsp-state active";
    span.textContent = label;
    refs.dspStates.appendChild(span);
  }
}

function getDspPopupItems() {
  return [
    { label: "NR", type: "nr", value: 1 },
    { label: "NR2", type: "nr", value: 2 },
    { label: "NNR", type: "nr", value: 3, title: "NR3 - Neural noise reduction" },
    { label: "NB", type: "nb", value: 1 },
    { label: "NB2", type: "nb", value: 2 },
    { label: "SNB", type: "toggle", key: "snbEnabled", command: "RX_SNB_ENABLE" },
    { label: "ANF", type: "toggle", key: "anfEnabled", command: "RX_ANF_ENABLE" },
    { label: "BIN", type: "toggle", key: "binEnabled", command: "RX_BIN_ENABLE" }
  ];
}

function isDspItemActive(item) {
  if (item.type === "nr") return state.nrEnabled && state.nrMode === item.value;
  if (item.type === "nb") return state.nbEnabled && state.nbMode === item.value;
  return !!state[item.key];
}

function syncRfOverlayDspOptions(channelIndex, force = false) {
  const refs = getOverlayRefs(channelIndex);
  if (!refs.dspPopup) return;
  const items = getDspPopupItems();
  const key = items.map((item) => `${item.label}:${isDspItemActive(item) ? 1 : 0}`).join("|");
  const stateKeyName = channelIndex === 1 ? "overlayDspOptionsKeyB" : "overlayDspOptionsKey";
  if (!force && state[stateKeyName] === key && refs.dspPopup.childElementCount === items.length) return;
  state[stateKeyName] = key;
  refs.dspPopup.innerHTML = "";
  for (const item of items) {
    const button = document.createElement("button");
    button.type = "button";
    setClickableText(button, item.label);
    if (item.title) button.title = item.title;
    button.classList.toggle("active", isDspItemActive(item));
    button.addEventListener("pointerdown", (event) => {
      stopOverlayPointerEvent(event);
    });
    button.addEventListener("click", (event) => {
      stopOverlayPointerEvent(event);
      activateOverlayDspItem(item, channelIndex);
    });
    refs.dspPopup.appendChild(button);
  }
}

function positionDspPopup(channelIndex) {
  const refs = getOverlayRefs(channelIndex);
  if (!refs.panel || !refs.dspPopup || !refs.dspButton) return;
  const panelRect = refs.panel.getBoundingClientRect();
  const buttonRect = refs.dspButton.getBoundingClientRect();
  const popupWidth = refs.dspPopup.offsetWidth || 150;
  let left = Math.round(buttonRect.left - panelRect.left);
  const top = Math.round(buttonRect.bottom - panelRect.top + 5);
  left = clamp(left, 6, Math.max(6, Math.round(panelRect.width - popupWidth - 6)));
  refs.panel.style.setProperty("--dsp-popup-left", `${left}px`);
  refs.panel.style.setProperty("--dsp-popup-top", `${top}px`);
}

function setModeFromOverlay(mode, channelIndex = 0) {
  const normalized = String(mode || "").trim().toUpperCase();
  if (!normalized) return;
  const previousMode = getReceiverChannelStateValue(channelIndex, "currentModulation", state.currentModulation || "");
  const sidebandChanged = clearFrequencyDragOverrideForCwSidebandChange(previousMode, normalized, channelIndex);
  el.mode.value = normalized;
  state.currentModulation = normalized;
  updateReceiverChannelState(receiver(), channelIndex, (channelState) => {
    channelState.currentModulation = normalized;
  });
  saveReceiverState(receiver());
  syncRfOverlayModeOptions(channelIndex, true);
  const refs = getOverlayRefs(channelIndex);
  refs.modePopup.hidden = true;
  refs.modeText.classList.remove("active");
  if (state.connected) {
    setMode();
    requestCwSidebandFrequencyRefresh(sidebandChanged, channelIndex);
  }
  scheduleRender();
}

function syncRfOverlayStepOptions(channelIndex, force = false) {
  const refs = getOverlayRefs(channelIndex);
  if (!refs.stepPopup) return;
  const dragStepHz = getTuningDragStepHz();
  const mouseWheelStepHz = getTuningMouseWheelStepHz();
  const snapDrag = !!state.tuningSnapDragEnabled;
  const snapMouseWheel = !!state.tuningSnapMouseWheelEnabled;
  const key = `${dragStepHz}|${mouseWheelStepHz}|${snapDrag ? 1 : 0}|${snapMouseWheel ? 1 : 0}`;
  const stateKeyName = channelIndex === 1 ? "overlayStepOptionsKeyB" : "overlayStepOptionsKey";
  if (!force && state[stateKeyName] === key && refs.stepPopup.childElementCount === 2) return;
  state[stateKeyName] = key;
  refs.stepPopup.innerHTML = "";

  const addStepRow = (labelText, value, changeHandler, snapChecked, snapChangeHandler) => {
    const group = document.createElement("div");
    group.className = "rf-overlay-step-control-group";
    const snapLabel = document.createElement("label");
    snapLabel.className = "rf-overlay-step-snap-control";
    const snapCheckbox = document.createElement("input");
    snapCheckbox.type = "checkbox";
    snapCheckbox.checked = snapChecked;
    const snapText = document.createElement("span");
    snapText.textContent = "Snap";
    const row = document.createElement("div");
    row.className = "rf-overlay-step-control-row";
    const text = document.createElement("span");
    text.textContent = labelText;
    const select = document.createElement("select");
    select.value = String(value);
    for (const item of TUNING_STEP_OPTIONS) {
      const option = document.createElement("option");
      option.value = String(item.hz);
      option.textContent = item.label;
      select.appendChild(option);
    }
    select.value = String(value);
    group.addEventListener("pointerdown", (event) => {
      stopOverlayPointerEvent(event);
    });
    select.addEventListener("change", (event) => {
      stopOverlayPointerEvent(event);
      changeHandler(select.value);
    });
    snapCheckbox.addEventListener("change", (event) => {
      stopOverlayPointerEvent(event);
      snapChangeHandler(snapCheckbox.checked);
    });
    snapLabel.appendChild(snapCheckbox);
    snapLabel.appendChild(snapText);
    row.appendChild(text);
    row.appendChild(select);
    group.appendChild(snapLabel);
    group.appendChild(row);
    refs.stepPopup.appendChild(group);
  };

  addStepRow("Drag Step", dragStepHz, setTuningDragStepHz, snapDrag, setTuningSnapDragEnabled);
  addStepRow("Mouse Wheel Step", mouseWheelStepHz, setTuningMouseWheelStepHz, snapMouseWheel, setTuningSnapMouseWheelEnabled);

  if (refs.stepButton) {
    const snapParts = [];
    if (snapDrag) snapParts.push("drag");
    if (snapMouseWheel) snapParts.push("mouse wheel");
    refs.stepButton.title = `Drag step ${getTuningStepLabel(dragStepHz)}, mouse wheel step ${getTuningStepLabel(mouseWheelStepHz)}${snapParts.length ? ` with snap ${snapParts.join(" and ")}` : ""}`;
  }
}

function positionStepPopup(channelIndex) {
  const refs = getOverlayRefs(channelIndex);
  if (!refs.panel || !refs.stepPopup || !refs.stepButton) return;
  const panelRect = refs.panel.getBoundingClientRect();
  const buttonRect = refs.stepButton.getBoundingClientRect();
  const popupWidth = refs.stepPopup.offsetWidth || 250;
  let left = Math.round(buttonRect.left - panelRect.left);
  const top = Math.round(buttonRect.bottom - panelRect.top + 5);
  left = clamp(left, 6, Math.max(6, Math.round(panelRect.width - popupWidth - 6)));
  refs.panel.style.setProperty("--step-popup-left", `${left}px`);
  refs.panel.style.setProperty("--step-popup-top", `${top}px`);
}


function setAgcModeFromOverlay(item, channelIndex = 0) {
  if (!item) return;
  const rx = receiver();
  state.agcMode = String(item.value || "").toUpperCase();
  updateReceiverChannelState(rx, channelIndex, (channelState) => {
    channelState.agcMode = state.agcMode;
  });
  saveReceiverState(rx);
  sendTciCommand("AGC_MODE", [rx, item.value]);
  syncRfOverlayAgcOptions(channelIndex, true);
  updateRfOverlayAgcButton(channelIndex);
  const refs = getOverlayRefs(channelIndex);
  if (refs.agcPopup) refs.agcPopup.hidden = true;
  if (refs.agcButton) refs.agcButton.classList.remove("active");
  scheduleRender();
}

function setAgcGainFromOverlay(value, channelIndex = 0, immediate = false) {
  const gain = clamp(Number.parseInt(value, 10), -20, 120);
  if (!Number.isFinite(gain)) return;
  const rx = receiver();
  state.agcGain = gain;
  updateReceiverChannelState(rx, channelIndex, (channelState) => {
    channelState.agcGain = gain;
  });
  saveReceiverState(rx);
  setLocalControlHoldoff(`agc_gain_${rx}`, gain, immediate ? 1200 : 900);
  sendCoalescedTciCommand(`agc_gain_${rx}`, "AGC_GAIN", [rx, gain], COALESCED_FAST_COMMAND_INTERVAL_MS, immediate);
  scheduleRender();
}

function setAgcAutoFromOverlay(enabled, channelIndex = 0, refreshOverlay = true) {
  const rx = receiver();
  state.agcAuto = !!enabled;
  updateReceiverChannelState(rx, channelIndex, (channelState) => {
    channelState.agcAuto = state.agcAuto;
  });
  saveReceiverState(rx);
  sendTciCommand("AGC_AUTO_EX", [rx, boolText(state.agcAuto)]);
  if (refreshOverlay) syncRfOverlayAgcOptions(channelIndex, true);
  scheduleRender();
}

function disableAgcAutoFromManualGain(channelIndex = 0) {
  const enabled = !!getReceiverChannelStateValue(channelIndex, "agcAuto", state.agcAuto);
  if (!enabled) return;
  setAgcAutoFromOverlay(false, channelIndex, false);
  const refs = getOverlayRefs(channelIndex);
  if (!refs.agcPopup) return;
  const autoCheck = refs.agcPopup.querySelector(".rf-overlay-agc-auto-row input");
  if (autoCheck) autoCheck.checked = false;
}

function toggleAgcPopup(channelIndex, event) {
  if (event) stopOverlayPointerEvent(event);
  const refs = getOverlayRefs(channelIndex);
  syncRfOverlayAgcOptions(channelIndex, true);
  const show = refs.agcPopup.hidden;
  hideAllOverlayPopups();
  refs.agcPopup.hidden = !show;
  refs.agcButton.classList.toggle("active", show);
  if (show) afterOverlayPopupShown(positionAgcPopup, channelIndex);
}

function toggleAudioPopup(channelIndex, event) {
  if (event) stopOverlayPointerEvent(event);
  const refs = getOverlayRefs(channelIndex);
  syncRfOverlayAudioOptions(channelIndex, true);
  const show = refs.audioPopup.hidden;
  hideAllOverlayPopups();
  refs.audioPopup.hidden = !show;
  refs.audioButton.classList.toggle("active", show);
  if (show) afterOverlayPopupShown(positionAudioPopup, channelIndex);
}

function activateOverlayDspItem(item, channelIndex = 0) {
  const rx = receiver();
  if (item.type === "nr") {
    if (![1, 2, 3].includes(item.value)) return;
    const active = state.nrEnabled && state.nrMode === item.value;
    if (active) sendTciCommand("RX_NR_ENABLE_EX", [rx, false, 0]);
    else sendTciCommand("RX_NR_ENABLE_EX", [rx, true, item.value]);
  } else if (item.type === "nb") {
    const active = state.nbEnabled && state.nbMode === item.value;
    if (active) sendTciCommand("RX_NB_ENABLE_EX", [rx, false, 0]);
    else sendTciCommand("RX_NB_ENABLE_EX", [rx, true, item.value]);
  } else if (item.type === "toggle") {
    const nextState = !state[item.key];
    sendTciCommand(item.command, [rx, boolText(nextState)]);
  }
  syncRfOverlayDspOptions(channelIndex, true);
}

function toggleDspPopup(channelIndex, event) {
  if (event) stopOverlayPointerEvent(event);
  const refs = getOverlayRefs(channelIndex);
  syncRfOverlayDspOptions(channelIndex, true);
  const show = refs.dspPopup.hidden;
  hideAllOverlayPopups();
  refs.dspPopup.hidden = !show;
  refs.dspButton.classList.toggle("active", show);
  if (show) afterOverlayPopupShown(positionDspPopup, channelIndex);
}

function toggleSMeterDisplayMode(event) {
  if (event) stopOverlayPointerEvent(event);
  state.sMeterDisplayMode = state.sMeterDisplayMode === "dbm" ? "sunit" : "dbm";
  persistSettings();
  scheduleRender();
}

function isAboveS9ReferenceFrequency(channelIndex) {
  const frequencyHz = getOverlayBandFrequencyHz(channelIndex);
  return Number.isFinite(frequencyHz) && frequencyHz >= 30000000;
}

function getSMeterUnits(dbm, aboveS9Frequency) {
  if (!Number.isFinite(dbm)) return 0;
  return aboveS9Frequency ? 9 + ((dbm + 93) / 6) : 9 + ((dbm + 73) / 6);
}

function getSMeterFromDbm(dbm, aboveS9Frequency) {
  if (!Number.isFinite(dbm)) return { s: 0, over9Dbm: 0 };
  if (aboveS9Frequency) {
    if (dbm <= -144) return { s: 0, over9Dbm: 0 };
    if (dbm <= -138) return { s: 1, over9Dbm: 0 };
    if (dbm <= -132) return { s: 2, over9Dbm: 0 };
    if (dbm <= -126) return { s: 3, over9Dbm: 0 };
    if (dbm <= -120) return { s: 4, over9Dbm: 0 };
    if (dbm <= -114) return { s: 5, over9Dbm: 0 };
    if (dbm <= -108) return { s: 6, over9Dbm: 0 };
    if (dbm <= -102) return { s: 7, over9Dbm: 0 };
    if (dbm <= -96) return { s: 8, over9Dbm: 0 };
    if (dbm <= -90) return { s: 9, over9Dbm: 0 };
    const over9Dbm = clamp(Math.round(dbm + 93), 0, SMETER_OVER9_FULL_SCALE_DB);
    return { s: 9, over9Dbm };
  }
  if (dbm <= -124) return { s: 0, over9Dbm: 0 };
  if (dbm <= -118) return { s: 1, over9Dbm: 0 };
  if (dbm <= -112) return { s: 2, over9Dbm: 0 };
  if (dbm <= -106) return { s: 3, over9Dbm: 0 };
  if (dbm <= -100) return { s: 4, over9Dbm: 0 };
  if (dbm <= -94) return { s: 5, over9Dbm: 0 };
  if (dbm <= -88) return { s: 6, over9Dbm: 0 };
  if (dbm <= -82) return { s: 7, over9Dbm: 0 };
  if (dbm <= -76) return { s: 8, over9Dbm: 0 };
  if (dbm <= -70) return { s: 9, over9Dbm: 0 };
  const over9Dbm = clamp(Math.round(dbm + 73), 0, SMETER_OVER9_FULL_SCALE_DB);
  return { s: 9, over9Dbm };
}

function dbmToSUnit(dbm, channelIndex = 0) {
  const s9Percent = 54;
  const overPercent = 100 - s9Percent;
  if (!Number.isFinite(dbm)) return { text: "S0", percent: 0, redLeft: s9Percent, redWidth: 0, hold: 0 };
  const aboveS9Frequency = isAboveS9ReferenceFrequency(channelIndex);
  const sMeter = getSMeterFromDbm(dbm, aboveS9Frequency);
  const sUnits = getSMeterUnits(dbm, aboveS9Frequency);
  const s9Dbm = aboveS9Frequency ? -93 : -73;
  const percent = clamp((clamp(sUnits, 0, 9) / 9) * s9Percent, 0, s9Percent);
  if (dbm <= s9Dbm) return { text: `S${sMeter.s}`, percent, redLeft: s9Percent, redWidth: 0, hold: percent };
  const over = Math.max(0, dbm - s9Dbm);
  const redWidth = clamp((over / SMETER_OVER9_FULL_SCALE_DB) * overPercent, 0, overPercent);
  const text = sMeter.over9Dbm > 0 ? `S9+${sMeter.over9Dbm}` : "S9";
  return { text, percent: s9Percent, redLeft: s9Percent, redWidth, hold: clamp(s9Percent + redWidth, 0, 100) };
}

function getOverlayCollapsedStateName(channelIndex) {
  return getVfoChannelLabel(channelIndex) === "B" ? "overlayCollapsedB" : "overlayCollapsedA";
}

function isOverlayCollapsed(channelIndex) {
  return !!state[getOverlayCollapsedStateName(channelIndex)];
}

function refreshOverlayPanelPlacement() {
  OVERLAY_CHANNELS.forEach((channelIndex) => {
    const refs = getOverlayRefs(channelIndex);
    if (!refs.panel) return;
    refs.panel.style.left = "";
    refs.panel.style.top = "";
    refs.panel.style.removeProperty("--anchor-x");
  });
  state.overlayPlacementFreezeChannel = -1;
  state.rfOverlayStacked = false;
}

function setOverlayCollapsed(channelIndex, collapsed) {
  state[getOverlayCollapsedStateName(channelIndex)] = !!collapsed;
  hideAllOverlayPopups();
  refreshOverlayPanelPlacement();
  persistSettings();
  scheduleRender();
}

function toggleOverlayCollapsed(channelIndex, event) {
  if (event) stopOverlayPointerEvent(event);
  setOverlayCollapsed(channelIndex, !isOverlayCollapsed(channelIndex));
}

function renderRfOverlayStates(channelIndex, bandFrequencyHz = null) {
  const refs = getOverlayRefs(channelIndex);
  const items = [];
  const band = getBandForFrequency(bandFrequencyHz || getOverlayBandFrequencyHz(channelIndex));
  if (band) items.push({ text: band.displayLabel, className: "yellow band-button clickable", action: "band" });
  else items.push({ text: "GEN", className: "disabled band-button clickable", action: "band" });
  items.push({ text: "CTUN", className: state.isCtunEnabled ? "purple ctun clickable" : "disabled ctun clickable", action: "ctun" });
  items.push({ text: "TX", className: isOverlayTxChannel(channelIndex) ? "red tx-indicator active" : "tx-indicator dim" });
  items.push({ text: getVfoChannelLabel(channelIndex), className: "blue vfo-channel clickable", action: "collapse" });
  const key = items.map((item) => `${item.text}:${item.className}:${item.action || ""}`).join("|");
  const keyName = channelIndex === 1 ? "overlayStateKeyB" : "overlayStateKey";
  if (state[keyName] === key && refs.stateRow.childElementCount === items.length) return;
  state[keyName] = key;
  refs.stateRow.innerHTML = "";
  for (const item of items) refs.stateRow.appendChild(createOverlayState(item.text, item.className, item.action || "", channelIndex));
}

function updateRfOverlaySplitButton(channelIndex) {
  const refs = getOverlayRefs(channelIndex);
  if (!refs.splitButton) return;
  setClickableText(refs.splitButton, "SPLT");
  const splitAvailable = receiver() === 0;
  refs.splitButton.disabled = !canToggleSplit();
  refs.splitButton.classList.toggle('active', splitAvailable && !!state.splitEnabled);
}

function updateRfOverlayPanel(overlay, channelIndex = 0) {
  const refs = getOverlayRefs(channelIndex);
  if (!refs.panel) return;
  const show = overlay && isRfOverlayGeometryReady() && state.rfActive && state.activeRfMode !== "Off" && shouldShowOverlayChannel(channelIndex) && overlayHasFrequencyValue(overlay);
  if (!show) {
    if (state.overlayPlacementFreezeChannel === channelIndex) state.overlayPlacementFreezeChannel = -1;
    refs.panel.hidden = true;
    if (refs.modePopup) refs.modePopup.hidden = true;
    if (refs.modeText) refs.modeText.classList.remove("active");
    hideOverlayPopupsForChannel(channelIndex);
    return;
  }
  const tunedHz = pickFrequencyValue(getOverlayChannelTunedFrequencyHz(channelIndex), overlay.actualTunedFrequencyHz, overlay.markerTunedFrequencyHz, overlay.tunedFrequencyHz, overlay.centerFrequencyHz, 0);
  refs.panel.hidden = false;
  renderRfOverlayStates(channelIndex, tunedHz);
  const collapsed = isOverlayCollapsed(channelIndex);
  refs.panel.classList.toggle("collapsed", collapsed);
  if (collapsed) {
    if (refs.modePopup) refs.modePopup.hidden = true;
    if (refs.modeText) refs.modeText.classList.remove("active");
    hideOverlayPopupsForChannel(channelIndex);
    return;
  }
  syncRfOverlayModeOptions(channelIndex);
  syncRfOverlayBandOptions(channelIndex, false, tunedHz);
  const modeText = String(getReceiverChannelStateValue(channelIndex, "currentModulation", state.currentModulation || "-")).toUpperCase();
  const displayTunedHz = getOverlayFrequencyDisplayHz(refs.frequency, tunedHz);
  setOverlayFrequencyDisplay(refs.frequency, displayTunedHz);
  setClickableText(refs.modeText, modeText);
  const overlayFilterBand = getCurrentRfFilterBand(channelIndex);
  refs.bandwidth.textContent = formatFilterWidthCompact(Math.abs(overlayFilterBand.high - overlayFilterBand.low));
  renderRfOverlayMutedRow(refs.mutedRow, channelIndex);
  const meterDisabled = receiver() === 0 && channelIndex === 1;
  refs.meter.classList.toggle("disabled", meterDisabled);
  refs.smeter.classList.toggle("disabled", meterDisabled);
  refs.smeter.tabIndex = meterDisabled ? -1 : 0;
  if (refs.scaleRow) refs.scaleRow.classList.toggle("disabled", meterDisabled);
  const signalDbm = !meterDisabled && state.hasSignalDbm ? getActiveSmeterSignalDbm() : -200;
  const hasSignalDbm = !meterDisabled && state.hasSignalDbm && Number.isFinite(signalDbm);
  const barSignalDbm = hasSignalDbm ? getSmoothedSmeterBarDbm(signalDbm, channelIndex) : -200;
  if (meterDisabled || !hasSignalDbm) resetSmeterBarSmoothing(channelIndex);
  const barMeter = dbmToSUnit(clampMeterNeedleDbm(barSignalDbm), channelIndex);
  const textMeter = dbmToSUnit(signalDbm, channelIndex);
  refs.meter.style.setProperty("--meter-green", `${barMeter.percent.toFixed(1)}%`);
  refs.meter.style.setProperty("--meter-red-left", `${barMeter.redLeft.toFixed(1)}%`);
  refs.meter.style.setProperty("--meter-red", `${barMeter.redWidth.toFixed(1)}%`);
  refs.meter.style.setProperty("--meter-hold", `${barMeter.hold.toFixed(1)}%`);
  refs.smeter.classList.toggle("dbm-mode", hasSignalDbm && state.sMeterDisplayMode === "dbm");
  setClickableText(refs.smeter, meterDisabled ? "n/a" : state.sMeterDisplayMode === "dbm" ? formatMeterDbm(signalDbm) : textMeter.text);
  refs.smeter.title = meterDisabled ? "S-meter unavailable" : "Click to toggle S-meter / dBm";
  updateRfOverlaySplitButton(channelIndex);
  updateRfOverlayAgcButton(channelIndex);
  syncRfOverlayAgcOptions(channelIndex);
  updateRfOverlayAudioButton(channelIndex);
  syncRfOverlayAudioOptions(channelIndex);
  syncRfOverlayDspStates(channelIndex);
  syncRfOverlayDspOptions(channelIndex);
  positionOpenOverlayPopups(channelIndex);
}

function getRfOverlayPanelPlacement(overlay, channelIndex, side = "left") {
  const refs = getOverlayRefs(channelIndex);
  if (!refs.panel || refs.panel.hidden || !overlay) return null;
  const spectrumHidden = isRfSpectrumPlotHidden();
  const plot = spectrumHidden ? getCssWaterfallOverlayPlotBounds() : getCssRfSpectrumPlotBoundsInBody();
  const span = Math.max(1, overlay.span || getRfFrequencySpanHz() || 1);
  const centreHz = pickFrequencyValue(overlay.centerFrequencyHz, getRfCenterFrequencyHz(), 0);
  const tunedHz = pickFrequencyValue(getOverlayChannelTunedFrequencyHz(channelIndex), overlay.actualTunedFrequencyHz, overlay.markerTunedFrequencyHz, overlay.tunedFrequencyHz, overlay.centerFrequencyHz, 0);
  const startHz = overlay.startOffsetHz ?? (-span / 2);
  const plotStartHz = centreHz + startHz;
  const vfoX = plot.left + ((tunedHz - plotStartHz) / span) * plot.width;
  const panelWidth = refs.panel.offsetWidth || 296;
  const panelHeight = refs.panel.offsetHeight || 98;
  const minLeft = Math.round(plot.left + 4);
  const maxLeft = Math.round(plot.right - panelWidth - 4);
  let left = side === "right" ? Math.round(vfoX) : Math.round(vfoX - panelWidth);
  left = clamp(left, minLeft, Math.max(minLeft, maxLeft));
  const minTop = Math.round(plot.top + 20);
  const maxTop = Math.max(minTop, Math.round(plot.bottom - panelHeight - 4));
  const top = clamp(minTop, minTop, maxTop);
  return { left, top, width: panelWidth, height: panelHeight, right: left + panelWidth, bottom: top + panelHeight, vfoX, side };
}

function applyRfOverlayPanelPlacement(channelIndex, placement) {
  const refs = getOverlayRefs(channelIndex);
  if (!refs.panel || !placement) return;
  const placementFrozen = state.overlayPlacementFreezeChannel === channelIndex;
  if (placementFrozen && refs.panel.style.left && refs.panel.style.top) return;
  refs.panel.style.left = `${placement.left}px`;
  refs.panel.style.top = `${placement.top}px`;
  const anchorX = clamp(Math.round(placement.vfoX - placement.left), 14, Math.max(14, placement.width - 14));
  refs.panel.style.setProperty("--anchor-x", `${anchorX}px`);
  positionOpenOverlayPopups(channelIndex);
}

function rectanglesOverlap(a, b) {
  if (!a || !b) return false;
  return !(a.right <= b.left || b.right <= a.left || a.bottom <= b.top || b.bottom <= a.top);
}

function shiftPlacementDown(placement, minimumTop) {
  if (!placement) return placement;
  const plot = isRfSpectrumPlotHidden() ? getCssWaterfallOverlayPlotBounds() : getCssRfSpectrumPlotBoundsInBody();
  const maxTop = Math.round(plot.bottom - placement.height - 4);
  const shiftedTop = clamp(Math.round(minimumTop), Math.round(plot.top + 4), maxTop);
  return {
    left: placement.left,
    top: shiftedTop,
    width: placement.width,
    height: placement.height,
    right: placement.right,
    bottom: shiftedTop + placement.height,
    vfoX: placement.vfoX,
    side: placement.side
  };
}

function layoutRfOverlayPanels(overlayA, overlayB) {
  const refsA = getOverlayRefs(0);
  const refsB = getOverlayRefs(1);
  const hiddenA = refsA.panel.hidden || !overlayA;
  const hiddenB = refsB.panel.hidden || !overlayB;
  if (hiddenA && hiddenB) {
    state.rfOverlayStacked = false;
    return;
  }

  if (receiver() !== 0) {
    state.rfOverlayStacked = false;
    if (!hiddenA) applyRfOverlayPanelPlacement(0, getRfOverlayPanelPlacement(overlayA, 0, "left"));
    return;
  }

  if (!hiddenA && hiddenB) {
    state.rfOverlayStacked = false;
    applyRfOverlayPanelPlacement(0, getRfOverlayPanelPlacement(overlayA, 0, "left"));
    return;
  }

  if (hiddenA && !hiddenB) {
    state.rfOverlayStacked = false;
    applyRfOverlayPanelPlacement(1, getRfOverlayPanelPlacement(overlayB, 1, "right"));
    return;
  }

  const probeA = getRfOverlayPanelPlacement(overlayA, 0, "left");
  const probeB = getRfOverlayPanelPlacement(overlayB, 1, "left");
  const aIsRightOfB = probeA.vfoX > probeB.vfoX;
  let finalA = getRfOverlayPanelPlacement(overlayA, 0, aIsRightOfB ? "right" : "left");
  let finalB = getRfOverlayPanelPlacement(overlayB, 1, aIsRightOfB ? "left" : "right");
  let stacked = false;

  if (rectanglesOverlap(finalA, finalB)) {
    const alternateA = getRfOverlayPanelPlacement(overlayA, 0, aIsRightOfB ? "left" : "right");
    const alternateB = getRfOverlayPanelPlacement(overlayB, 1, aIsRightOfB ? "right" : "left");

    if (!rectanglesOverlap(alternateA, finalB)) {
      finalA = alternateA;
    } else if (!rectanglesOverlap(finalA, alternateB)) {
      finalB = alternateB;
    } else if (!rectanglesOverlap(alternateA, alternateB)) {
      finalA = alternateA;
      finalB = alternateB;
    } else {
      const stackedASide = state.rfOverlayStacked ? state.rfOverlayStackedASide : finalA.side;
      const stackedBSide = state.rfOverlayStacked ? state.rfOverlayStackedBSide : finalB.side;
      finalA = getRfOverlayPanelPlacement(overlayA, 0, stackedASide);
      finalB = getRfOverlayPanelPlacement(overlayB, 1, stackedBSide);
      finalB = shiftPlacementDown(finalB, finalA.bottom + 4);
      stacked = true;
    }
  }

  if (stacked) {
    state.rfOverlayStacked = true;
    state.rfOverlayStackedASide = finalA.side;
    state.rfOverlayStackedBSide = finalB.side;
  } else {
    state.rfOverlayStacked = false;
  }

  applyRfOverlayPanelPlacement(0, finalA);
  applyRfOverlayPanelPlacement(1, finalB);
}
