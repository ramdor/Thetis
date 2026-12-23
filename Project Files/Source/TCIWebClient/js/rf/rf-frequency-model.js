/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

"use strict";

function isFrequencyDragMode(mode) {
  return mode === "vfo" || mode === "dds";
}

function clearRfFilterDragOverride() {
  if (state.rfFilterDragOverrideTimer) clearTimeout(state.rfFilterDragOverrideTimer);
  state.rfFilterDragOverrideTimer = 0;
  state.rfFilterDragOverrideActive = false;
  state.rfFilterDragOverrideLowHz = 0;
  state.rfFilterDragOverrideHighHz = 0;
  state.rfFilterDragOverrideUntilAt = 0;
}

function hasActiveRfFilterDragOverride() {
  if (!state.rfFilterDragOverrideActive) return false;
  if (state.rfDragging && state.rfDragMode === "filter-edge") return true;
  if (performance.now() <= state.rfFilterDragOverrideUntilAt) return true;
  clearRfFilterDragOverride();
  return false;
}

function setRfFilterDragOverride(lowHz, highHz, holdMs = 0) {
  state.rfFilterDragOverrideActive = true;
  state.rfFilterDragOverrideLowHz = Math.round(Number(lowHz) || 0);
  state.rfFilterDragOverrideHighHz = Math.round(Number(highHz) || 0);
  state.rfFilterDragOverrideUntilAt = holdMs > 0 ? performance.now() + holdMs : 0;
  if (state.rfFilterDragOverrideTimer) clearTimeout(state.rfFilterDragOverrideTimer);
  state.rfFilterDragOverrideTimer = 0;
  if (holdMs > 0) {
    state.rfFilterDragOverrideTimer = setTimeout(() => {
      if (state.rfFilterDragOverrideActive && !state.rfDragging && performance.now() > state.rfFilterDragOverrideUntilAt) {
        clearRfFilterDragOverride();
        scheduleRender();
      }
    }, holdMs + 40);
  }
}

function tryReleaseRfFilterDragOverrideFromServer(lowHz, highHz) {
  if (!state.rfFilterDragOverrideActive || state.rfDragging) return;
  if (state.rfFilterDragOverrideLowHz !== lowHz || state.rfFilterDragOverrideHighHz !== highHz) return;
  clearRfFilterDragOverride();
}

function clearFrequencyDragOverride() {
  if (state.frequencyDragOverrideTimer) clearTimeout(state.frequencyDragOverrideTimer);
  state.frequencyDragOverrideTimer = 0;
  state.frequencyDragOverrideActive = false;
  state.frequencyDragOverrideMode = "";
  state.frequencyDragOverrideChannel = 0;
  state.frequencyDragOverrideDdsHz = 0;
  state.frequencyDragOverrideVfoHz = 0;
  state.frequencyDragOverrideIfOffsetHz = 0;
  state.frequencyDragOverrideHasIfOffset = false;
  state.frequencyDragOverrideUntilAt = 0;
}

function hasActiveFrequencyDragOverride() {
  if (!state.frequencyDragOverrideActive) return false;
  const now = performance.now();
  if (state.frequencyDragOverrideUntilAt > 0 && now > state.frequencyDragOverrideUntilAt) {
    clearFrequencyDragOverride();
    return false;
  }
  if (state.rfDragging && isFrequencyDragMode(state.rfDragMode)) return true;
  if (state.frequencyDragOverrideUntilAt > 0 && now <= state.frequencyDragOverrideUntilAt) return true;
  clearFrequencyDragOverride();
  return false;
}

function isCtunOffCwSidebandChange(previousMode, nextMode, channelIndex = channel()) {
  const previous = String(previousMode || "").trim().toUpperCase();
  const next = String(nextMode || "").trim().toUpperCase();
  const targetChannel = Number.isFinite(channelIndex) ? channelIndex : channel();
  if (targetChannel !== channel()) return false;
  if (previous === next) return false;
  if (!state.hasCtunState || state.isCtunEnabled) return false;
  if (!isCwModulationMode(previous) || !isCwModulationMode(next)) return false;
  return true;
}

function clearFrequencyDragOverrideForCwSidebandChange(previousMode, nextMode, channelIndex = channel()) {
  if (!isCtunOffCwSidebandChange(previousMode, nextMode, channelIndex)) return false;
  clearFrequencyDragOverride();
  return true;
}

function setFrequencyDragOverride(mode, channelIndex, ddsHz, vfoHz, ifOffsetHz, holdMs = 0) {
  state.frequencyDragOverrideActive = true;
  state.frequencyDragOverrideMode = mode;
  state.frequencyDragOverrideChannel = Number.isFinite(channelIndex) ? channelIndex : channel();
  state.frequencyDragOverrideDdsHz = Math.max(0, Math.round(Number(ddsHz) || 0));
  state.frequencyDragOverrideVfoHz = Math.max(0, Math.round(Number(vfoHz) || 0));
  state.frequencyDragOverrideHasIfOffset = ifOffsetHz !== null && typeof ifOffsetHz !== "undefined" && Number.isFinite(Number(ifOffsetHz));
  state.frequencyDragOverrideIfOffsetHz = state.frequencyDragOverrideHasIfOffset ? Math.round(Number(ifOffsetHz)) : 0;
  state.frequencyDragOverrideUntilAt = holdMs > 0 ? performance.now() + holdMs : 0;
  if (state.frequencyDragOverrideTimer) clearTimeout(state.frequencyDragOverrideTimer);
  state.frequencyDragOverrideTimer = 0;
  if (holdMs > 0) {
    state.frequencyDragOverrideTimer = setTimeout(() => {
      if (state.frequencyDragOverrideActive && !state.rfDragging && performance.now() > state.frequencyDragOverrideUntilAt) {
        clearFrequencyDragOverride();
        scheduleRender();
      }
    }, holdMs + 40);
  }
  if (state.frequencyDragOverrideChannel === channel()) el.frequency.value = String(state.frequencyDragOverrideVfoHz);
  scheduleRender();
}

function getServerDisplayFrequencyState(channelIndex = channel()) {
  const validChannel = Number.isFinite(channelIndex) && channelIndex >= 0 && channelIndex < state.serverVfoByChannel.length;
  let hasDds = state.hasServerDdsFrequency;
  let ddsHz = hasDds ? state.serverDdsHz : 0;
  let hasIf = validChannel && state.hasServerIfOffsetByChannel[channelIndex];
  let ifOffsetHz = hasIf ? state.serverIfOffsetByChannel[channelIndex] : 0;
  if (!hasIf && channelIndex === 0 && state.hasServerIfOffset) {
    hasIf = true;
    ifOffsetHz = state.serverIfOffsetHz;
  }
  let hasVfo = validChannel && state.hasServerVfoByChannel[channelIndex];
  let vfoHz = hasVfo ? state.serverVfoByChannel[channelIndex] : 0;
  if (!hasVfo && channelIndex === channel() && state.hasServerVfoFrequency) {
    hasVfo = true;
    vfoHz = state.serverVfoHz;
  }
  if (!hasDds && hasVfo && hasIf) {
    ddsHz = Math.max(0, Math.round(vfoHz - ifOffsetHz));
    hasDds = true;
  }
  if (!hasVfo && channelIndex === channel() && hasDds && hasIf) {
    vfoHz = Math.max(0, Math.round(ddsHz + ifOffsetHz));
    hasVfo = true;
  }
  if (state.hasCtunState && state.isCtunEnabled && hasDds && hasIf && (!hasVfo || channelIndex === channel() && !state.hasServerVfoByChannel[channelIndex])) {
    vfoHz = Math.max(0, Math.round(ddsHz + ifOffsetHz));
    hasVfo = true;
  }
  if (!hasVfo && channelIndex === channel() && hasDds) {
    vfoHz = ddsHz;
    hasVfo = true;
  }
  if (!hasDds && hasVfo) {
    ddsHz = vfoHz;
    hasDds = true;
  }
  const modulation = String(getReceiverChannelStateValue(channelIndex, "currentModulation", state.currentModulation || "")).toUpperCase();
  if (state.hasCtunState && !state.isCtunEnabled && channelIndex === channel() && !isCwModulationMode(modulation)) {
    if (hasDds) {
      vfoHz = ddsHz;
      hasVfo = true;
    } else if (hasVfo) {
      ddsHz = vfoHz;
      hasDds = true;
    }
  }
  return { ddsHz, vfoHz, ifOffsetHz, hasDds, hasVfo, hasIf };
}

function hasExplicitServerVfoForChannel(channelIndex = channel()) {
  const validChannel = Number.isFinite(channelIndex) && channelIndex >= 0 && channelIndex < state.serverVfoByChannel.length;
  if (validChannel && state.hasServerVfoByChannel[channelIndex]) return true;
  return channelIndex === channel() && state.hasServerVfoFrequency;
}

function isDdsFrequencyDragActiveForChannel(channelIndex = channel()) {
  return state.rfDragging && state.rfDragMode === "dds" && state.frequencyDragOverrideActive && state.frequencyDragOverrideMode === "dds" && state.frequencyDragOverrideChannel === channelIndex;
}

function getBestKnownVfoForDdsDrag(channelIndex, serverState) {
  if (isDdsFrequencyDragActiveForChannel(channelIndex) && hasExplicitServerVfoForChannel(channelIndex) && serverState.hasVfo) return serverState.vfoHz;
  const validChannel = Number.isFinite(channelIndex) && channelIndex >= 0 && channelIndex < state.vfoByChannel.length;
  if (validChannel && state.hasVfoByChannel[channelIndex]) return state.vfoByChannel[channelIndex];
  if (channelIndex === channel() && state.hasVfoFrequency) return state.tunedHz;
  if (channelIndex === state.frequencyDragOverrideChannel && state.frequencyDragOverrideVfoHz > 0) return state.frequencyDragOverrideVfoHz;
  if (state.rfDragging && state.rfDragMode === "dds" && channelIndex === state.frequencyDragOverrideChannel && state.rfDragStartTunedHz > 0) return state.rfDragStartTunedHz;
  if (serverState.hasVfo) return serverState.vfoHz;
  return 0;
}

function shouldAcceptServerVfoDuringDdsDrag(channelIndex = channel()) {
  return isDdsFrequencyDragActiveForChannel(channelIndex) && hasExplicitServerVfoForChannel(channelIndex);
}

function isCtunOffCwFrequencyState(channelIndex = channel()) {
  const modulation = String(getReceiverChannelStateValue(channelIndex, "currentModulation", state.currentModulation || "")).toUpperCase();
  return state.hasCtunState && !state.isCtunEnabled && isCwModulationMode(modulation);
}

function getEffectiveFrequencyState(channelIndex = channel()) {
  const serverState = getServerDisplayFrequencyState(channelIndex);
  if (!hasActiveFrequencyDragOverride()) return serverState;
  if (state.frequencyDragOverrideMode === "dds") {
    if (channelIndex !== state.frequencyDragOverrideChannel) return serverState;
    const overrideDdsHz = state.frequencyDragOverrideDdsHz;
    let ifOffsetHz = serverState.hasIf ? serverState.ifOffsetHz : state.frequencyDragOverrideIfOffsetHz;
    let hasIf = serverState.hasIf || state.frequencyDragOverrideHasIfOffset;
    let vfoHz = state.isCtunEnabled ? getBestKnownVfoForDdsDrag(channelIndex, serverState) : overrideDdsHz;
    if (isCtunOffCwFrequencyState(channelIndex) && hasIf) vfoHz = Math.max(0, Math.round(overrideDdsHz + ifOffsetHz));
    let hasVfo = vfoHz > 0;
    return {
      ddsHz: overrideDdsHz,
      vfoHz,
      ifOffsetHz,
      hasDds: true,
      hasVfo,
      hasIf
    };
  }
  if (state.frequencyDragOverrideMode === "vfo" && channelIndex === state.frequencyDragOverrideChannel) {
    return {
      ddsHz: state.frequencyDragOverrideDdsHz,
      vfoHz: state.frequencyDragOverrideVfoHz,
      ifOffsetHz: state.frequencyDragOverrideIfOffsetHz,
      hasDds: true,
      hasVfo: true,
      hasIf: state.frequencyDragOverrideHasIfOffset
    };
  }
  return serverState;
}

function syncLegacyFrequencyStateFromServer(channelIndex = channel()) {
  const frequencyState = getServerDisplayFrequencyState(channelIndex);
  if (frequencyState.hasDds) {
    state.centreHz = frequencyState.ddsHz;
    state.hasDdsFrequency = true;
  }
  if (frequencyState.hasIf) {
    state.ifOffsetHz = frequencyState.ifOffsetHz;
    state.hasIfOffset = true;
  }
  const validChannel = Number.isFinite(channelIndex) && channelIndex >= 0 && channelIndex < state.vfoByChannel.length;
  if (validChannel && frequencyState.hasVfo) {
    state.vfoByChannel[channelIndex] = frequencyState.vfoHz;
    state.hasVfoByChannel[channelIndex] = true;
  }
  if (channelIndex === channel() && frequencyState.hasVfo) {
    state.tunedHz = frequencyState.vfoHz;
    state.hasVfoFrequency = true;
    if (!hasActiveFrequencyDragOverride() || state.frequencyDragOverrideChannel !== channelIndex || shouldAcceptServerVfoDuringDdsDrag(channelIndex)) el.frequency.value = String(frequencyState.vfoHz);
  }
  tryReleaseFrequencyDragOverrideFromServer(channelIndex);
  saveReceiverState(receiver());
}

function updateDerivedReceiverState() {
  syncLegacyFrequencyStateFromServer(channel());
}

function tryReleaseFrequencyDragOverrideFromServer(channelIndex = channel()) {
  if (!state.frequencyDragOverrideActive || state.rfDragging) return;
  if (!isFrequencyDragMode(state.frequencyDragOverrideMode)) return;
  const frequencyState = getServerDisplayFrequencyState(channelIndex);
  const ddsOk = frequencyState.hasDds && Math.abs(frequencyState.ddsHz - state.frequencyDragOverrideDdsHz) <= 0;
  const vfoOk = frequencyState.hasVfo && Math.abs(frequencyState.vfoHz - state.frequencyDragOverrideVfoHz) <= 0;
  const ifOk = frequencyState.hasIf && Math.abs(frequencyState.ifOffsetHz - state.frequencyDragOverrideIfOffsetHz) <= 0;
  let settled = false;
  if (state.frequencyDragOverrideMode === "dds") settled = ddsOk;
  else settled = state.isCtunEnabled ? (ifOk || vfoOk) : (ddsOk || vfoOk);
  if (!settled) return;
  clearFrequencyDragOverride();
  syncLegacyFrequencyStateFromServer(channelIndex);
  scheduleRender();
}

function isCurrentReceiverTxTarget() {
  if (!state.hasTxRouting) return true;
  const rxIndex = receiver();
  if (rxIndex === 1) return state.txReceiverIndex === 1;
  if (rxIndex === 0) return state.txReceiverIndex === 0;
  return false;
}

function shouldUseTxDisplayOverlay() {
  return el.rfMode.value === "Display" && (state.txActive || state.txSourceRequested) && !state.displayDuplex && isCurrentReceiverTxTarget();
}

function getRxRfCenterFrequencyHz() {
  const frequencyState = getEffectiveFrequencyState(channel());
  return frequencyState.hasDds ? frequencyState.ddsHz : 0;
}

function getRxRfTunedFrequencyHz() {
  const frequencyState = getEffectiveFrequencyState(channel());
  return frequencyState.hasVfo ? frequencyState.vfoHz : 0;
}

function getRfCenterFrequencyHz() {
  if (shouldUseTxDisplayOverlay() && state.hasTxFrequency) return state.txFrequencyHz;
  return getRxRfCenterFrequencyHz();
}

function getRfDisplayDdsHz() {
  const frequencyState = getEffectiveFrequencyState(channel());
  return frequencyState.hasDds ? frequencyState.ddsHz : 0;
}

function getRfServerDisplayDdsHz() {
  const frequencyState = getServerDisplayFrequencyState(channel());
  return frequencyState.hasDds ? frequencyState.ddsHz : 0;
}

function getRfDisplayIfHz() {
  const frequencyState = getEffectiveFrequencyState(channel());
  return frequencyState.hasIf ? frequencyState.ifOffsetHz : 0;
}

function getRfServerDisplayIfHz() {
  const frequencyState = getServerDisplayFrequencyState(channel());
  return frequencyState.hasIf ? frequencyState.ifOffsetHz : 0;
}

function getRfTunedFrequencyHz() {
  if (shouldUseTxDisplayOverlay()) {
    if (state.hasTxFrequency) return state.txFrequencyHz;
    return getRfCenterFrequencyHz();
  }
  return getRxRfTunedFrequencyHz();
}

function getDisplayZoomCentreFrequencyForCommand(requestedFrequencyHz) {
  if (shouldUseTxDisplayOverlay()) {
    if (state.hasDdsFrequency) return state.centreHz;
    return getRfCenterFrequencyHz();
  }
  return requestedFrequencyHz;
}


function getSelectedDisplayFftSize() {
  return Math.max(1, intValue(el.displayFft, 4096));
}

const ZOOM_CENTRE_ZERO_BEAT_SNAP_IN_PX = 12;
const ZOOM_CENTRE_ZERO_BEAT_SNAP_OUT_PX = 28;

function shouldShowZoomCentreMarker() {
  return !shouldUseTxDisplayOverlay();
}

function clearZoomCentreZeroBeatSnap() {
  state.zoomCentreZeroBeatSnapActive = false;
  state.zoomCentreZeroBeatSnapChannel = -1;
}

function clearZoomCentreZeroBeatLock() {
  state.zoomCentreZeroBeatLocked = false;
  state.zoomCentreZeroBeatLockChannel = 0;
  clearZoomCentreZeroBeatSnap();
}

function getZoomCentreZeroBeatFrequencyHz(channelIndex) {
  if (!shouldShowZoomCentreMarker()) return 0;
  const targetChannel = Number.isFinite(channelIndex) ? Math.round(channelIndex) : channel();
  if (!shouldShowOverlayChannel(targetChannel)) return 0;
  const overlay = rfOverlay(targetChannel);
  if (!overlay || overlay.placeholder) return 0;
  const modulation = getReceiverChannelStateValue(targetChannel, "currentModulation", state.currentModulation || "");
  if (isCwModulationMode(modulation)) {
    const anchorFrequencyHz = Math.round(pickFrequencyValue(overlay.anchorFrequencyHz, overlay.markerTunedFrequencyHz, 0));
    if (anchorFrequencyHz > 0) {
      const filterRange = getDisplayFilterRange(anchorFrequencyHz, overlay.low, overlay.high, overlay.filterMode);
      if (Number.isFinite(filterRange.leftFrequencyHz) && Number.isFinite(filterRange.rightFrequencyHz)) {
        const frequencyHz = Math.round((filterRange.leftFrequencyHz + filterRange.rightFrequencyHz) / 2);
        if (frequencyHz > 0) return frequencyHz;
      }
    }
  }
  const frequencyHz = Math.round(pickFrequencyValue(overlay.markerTunedFrequencyHz, 0));
  return frequencyHz > 0 ? frequencyHz : 0;
}

function isZoomCentreZeroBeatActive() {
  if (state.zoomCentreZeroBeatSnapActive && getZoomCentreZeroBeatFrequencyHz(state.zoomCentreZeroBeatSnapChannel) > 0) return true;
  return !!(state.zoomCentreZeroBeatLocked && getZoomCentreZeroBeatFrequencyHz(state.zoomCentreZeroBeatLockChannel) > 0);
}

function getZoomCentreZeroBeatCandidates() {
  const candidates = [];
  if (!shouldShowZoomCentreMarker()) return candidates;
  for (const channelIndex of OVERLAY_CHANNELS) {
    const frequencyHz = getZoomCentreZeroBeatFrequencyHz(channelIndex);
    if (frequencyHz > 0) candidates.push({ channelIndex, frequencyHz });
  }
  return candidates;
}

function getZoomCentreZeroBeatSnapCandidate(plot, x) {
  const span = getRfFrequencySpanHz();
  const centre = getRfCenterFrequencyHz();
  if (!span || !centre) return null;
  const snapDistancePx = state.zoomCentreZeroBeatSnapActive || state.zoomCentreZeroBeatLocked ? ZOOM_CENTRE_ZERO_BEAT_SNAP_OUT_PX : ZOOM_CENTRE_ZERO_BEAT_SNAP_IN_PX;
  let selected = null;
  for (const candidate of getZoomCentreZeroBeatCandidates()) {
    const markerX = frequencyToRfBarX(candidate.frequencyHz, span, centre, plot);
    const distancePx = Math.abs(x - markerX);
    if (distancePx <= snapDistancePx && (!selected || distancePx < selected.distancePx)) {
      selected = { channelIndex: candidate.channelIndex, frequencyHz: candidate.frequencyHz, distancePx };
    }
  }
  return selected;
}

function clearZoomCentreFrequency() {
  state.hasZoomCentreFrequency = false;
  state.zoomCentreFrequencyHz = 0;
  state.zoomCentreAnchorPosition = 0.5;
  clearZoomCentreZeroBeatLock();
}

function getEffectiveZoomCentreFrequencyHz() {
  if (!shouldShowZoomCentreMarker()) return getRfCenterFrequencyHz();
  if (state.zoomCentreZeroBeatSnapActive) {
    const snapFrequencyHz = getZoomCentreZeroBeatFrequencyHz(state.zoomCentreZeroBeatSnapChannel);
    if (snapFrequencyHz > 0) return snapFrequencyHz;
  }
  if (state.zoomCentreZeroBeatLocked) {
    const lockFrequencyHz = getZoomCentreZeroBeatFrequencyHz(state.zoomCentreZeroBeatLockChannel);
    if (lockFrequencyHz > 0) return lockFrequencyHz;
  }
  if (state.hasZoomCentreFrequency && state.zoomCentreFrequencyHz > 0) return state.zoomCentreFrequencyHz;
  return getRfCenterFrequencyHz();
}

function setZoomCentreFrequency(frequencyHz) {
  if (!Number.isFinite(frequencyHz) || frequencyHz <= 0) {
    clearZoomCentreFrequency();
    scheduleRender();
    return;
  }
  state.zoomCentreFrequencyHz = Math.round(frequencyHz);
  state.hasZoomCentreFrequency = true;
  state.zoomCentreAnchorPosition = getZoomCentreAnchorPosition();
  scheduleRender();
}

function setZoomCentreFrequencyAtCentre(frequencyHz) {
  state.displayPanSlider = 0.5;
  state.zoomCentreAnchorPosition = 0.5;
  if (!Number.isFinite(frequencyHz) || frequencyHz <= 0) {
    state.hasZoomCentreFrequency = false;
    state.zoomCentreFrequencyHz = 0;
  } else {
    state.zoomCentreFrequencyHz = Math.round(frequencyHz);
    state.hasZoomCentreFrequency = true;
  }
  scheduleRender();
}

function getZoomCentreOffsetHz() {
  return getEffectiveZoomCentreFrequencyHz() - getRfCenterFrequencyHz();
}

function calculateZoomValue(slider) {
  return Math.log10(9 * clamp(slider, 0, 1) + 1);
}

function zoomSliderToWidthFraction(zoomSlider) {
  const zoom = calculateZoomValue(zoomSlider);
  return clamp(1 - (1 - 1 / 100) * zoom, 1 / 100, 1);
}

function widthFractionToZoomSlider(widthFraction) {
  const width = clamp(widthFraction, 1 / 100, 1);
  const zoom = clamp((1 - width) / (1 - 1 / 100), 0, 1);
  return clamp((Math.pow(10, zoom) - 1) / 9, 0, 1);
}

function calculateMousewheelZoomSlider(steps) {
  const step = getMousewheelZoomStep();
  const currentWidth = zoomSliderToWidthFraction(state.displayZoomSlider);
  const nextWidth = clamp(currentWidth * Math.pow(1 - step, steps), 1 / 100, 1);
  return widthFractionToZoomSlider(nextWidth);
}

function hasDisplayPanRange(frequencySpanHz, fftSize, zoomSlider) {
  if (frequencySpanHz <= 0 || fftSize <= 0) return false;
  const binWidth = frequencySpanHz / fftSize;
  const intervals = fftSize - 2;
  if (intervals <= 0 || binWidth <= 0) return false;
  const zoom = calculateZoomValue(zoomSlider);
  const width = intervals * (1 - (1 - 1 / 100) * zoom);
  return intervals - width > 0.000001;
}

function calculatePanForCentreOffset(frequencySpanHz, fftSize, zoomSlider, centreOffsetHz, anchorPosition) {
  if (frequencySpanHz <= 0 || fftSize <= 0) return 0.5;
  const binWidth = frequencySpanHz / fftSize;
  const intervals = fftSize - 2;
  if (intervals <= 0 || binWidth <= 0) return 0.5;
  const zoom = calculateZoomValue(zoomSlider);
  const width = intervals * (1 - (1 - 1 / 100) * zoom);
  const panWidth = intervals - width;
  if (panWidth <= 0) return 0.5;
  const anchor = clamp(anchorPosition, 0, 1);
  return clamp((centreOffsetHz / binWidth + intervals / 2 - anchor * width) / panWidth, 0, 1);
}

function calculatePositionForCentreOffset(frequencySpanHz, fftSize, zoomSlider, panSlider, centreOffsetHz) {
  if (frequencySpanHz <= 0 || fftSize <= 0) return 0.5;
  const binWidth = frequencySpanHz / fftSize;
  const intervals = fftSize - 2;
  if (intervals <= 0 || binWidth <= 0) return 0.5;
  const zoom = calculateZoomValue(zoomSlider);
  const width = intervals * (1 - (1 - 1 / 100) * zoom);
  if (width <= 0) return 0.5;
  const panWidth = intervals - width;
  const leftOffsetIntervals = -intervals / 2 + clamp(panSlider, 0, 1) * panWidth;
  return clamp((centreOffsetHz / binWidth - leftOffsetIntervals) / width, 0, 1);
}

function getZoomCentreAnchorPosition() {
  const span = getRfFrequencySpanHz();
  const centre = getRfCenterFrequencyHz();
  const frequencyHz = getEffectiveZoomCentreFrequencyHz();
  if (el.rfMode.value === "Display" && state.lastDisplaySpan > 0 && centre > 0) {
    return clamp((frequencyHz - (centre + getRfFrequencyBarStartOffsetHz(state.lastDisplaySpan))) / state.lastDisplaySpan, 0, 1);
  }
  return calculatePositionForCentreOffset(span, getSelectedDisplayFftSize(), state.displayZoomSlider, state.displayPanSlider, getZoomCentreOffsetHz());
}

function updateDisplayPanForZoomCentre() {
  const span = getRfFrequencySpanHz();
  const centre = getRfCenterFrequencyHz();
  if (!state.hasZoomCentreFrequency || span <= 0 || centre <= 0 || state.rfDragMode === "dds") return;
  state.displayPanSlider = calculatePanForCentreOffset(span, getSelectedDisplayFftSize(), state.displayZoomSlider, getZoomCentreOffsetHz(), state.zoomCentreAnchorPosition);
}

function updateZoomCentreAnchorPosition() {
  const span = getRfFrequencySpanHz();
  const centre = getRfCenterFrequencyHz();
  if (!state.hasZoomCentreFrequency || getEffectiveZoomCentreFrequencyHz() <= 0 || span <= 0 || centre <= 0) return;
  state.zoomCentreAnchorPosition = getZoomCentreAnchorPosition();
}

function setDisplayZoomSlider(zoomSlider) {
  const clampedZoomSlider = clamp(zoomSlider, 0, 1);
  if (Math.abs(state.displayZoomSlider - clampedZoomSlider) < 0.000001) return;
  state.displayZoomSlider = clampedZoomSlider;
  if (!shouldShowZoomCentreMarker()) state.displayPanSlider = 0.5;
  else updateDisplayPanForZoomCentre();
  scheduleRender();
}

function setDisplayPanSlider(panSlider) {
  const clampedPanSlider = clamp(panSlider, 0, 1);
  if (Math.abs(state.displayPanSlider - clampedPanSlider) < 0.000001) return;
  state.displayPanSlider = clampedPanSlider;
  if (state.hasZoomCentreFrequency && shouldShowZoomCentreMarker()) state.zoomCentreAnchorPosition = getZoomCentreAnchorPosition();
  scheduleRender();
}

function getMousewheelZoomStep() {
  const stepPercent = clamp(floatValue(el.displayMousewheelZoomStep, 5), 0.5, 25);
  if (el.displayMousewheelZoomStep) el.displayMousewheelZoomStep.value = String(stepPercent);
  return stepPercent / 100;
}

function raiseDisplayZoomChanged(steps) {
  if (!requireUiPermission("change_display")) return;
  const span = getRfFrequencySpanHz();
  const centre = getRfCenterFrequencyHz();
  if (!span || !centre) return;
  const zoomSlider = calculateMousewheelZoomSlider(steps);
  if (Math.abs(zoomSlider - state.displayZoomSlider) < 0.000001) return;
  let zoomCentreFrequencyHz;
  if (!shouldShowZoomCentreMarker()) {
    zoomCentreFrequencyHz = centre;
    if (zoomCentreFrequencyHz <= 0) return;
    state.displayZoomSlider = zoomSlider;
    state.displayPanSlider = 0.5;
  } else {
    if (!state.hasZoomCentreFrequency || state.zoomCentreFrequencyHz <= 0) {
      state.zoomCentreFrequencyHz = centre;
      state.hasZoomCentreFrequency = centre > 0;
      state.zoomCentreAnchorPosition = 0.5;
    }
    if (!hasDisplayPanRange(span, getSelectedDisplayFftSize(), state.displayZoomSlider)) {
      updateZoomCentreAnchorPosition();
    }
    zoomCentreFrequencyHz = getEffectiveZoomCentreFrequencyHz();
    state.displayZoomSlider = zoomSlider;
    updateDisplayPanForZoomCentre();
  }
  scheduleRender();
  const commandFrequencyHz = getDisplayZoomCentreFrequencyForCommand(zoomCentreFrequencyHz);
  if (commandFrequencyHz > 0 && el.rfMode.value === "Display") {
    sendCoalescedTciCommand(
      `DISPLAY_ZOOM:${receiver()}`,
      "DISPLAY_ZOOM",
      [receiver(), state.displayZoomSlider.toFixed(5).replace(/0+$/, "").replace(/\.$/, ".0"), commandFrequencyHz],
      COALESCED_DISPLAY_COMMAND_INTERVAL_MS,
      false
    );
  }
}

function isInFrequencyBar(x, y, plot, canvas) {
  const rect = canvas.getBoundingClientRect();
  if (canvas === el.rfFrequencyCanvas) return x >= plot.left && x <= plot.right && y >= 0 && y <= rect.height;
  return x >= plot.left && x <= plot.right && y >= plot.bottom && y <= rect.height;
}

function getRfSplitHandleWidth(plot, css = false) {
  const scaleWidth = plot.left > 0 ? plot.left : css ? getRfScaleLeftCssWidth() : getCanvasScaledPx(RF_SCALE_LEFT_PX);
  return Math.max(css ? 28 : getCanvasScaledPx(28), scaleWidth);
}

function isRfSpectrumPlotHidden() {
  return clamp(state.rfSpectrumSplitPercent, 0, 100) <= 0.0001;
}

function isRfWaterfallHidden() {
  return clamp(state.rfSpectrumSplitPercent, 0, 100) >= 99.9999;
}

function isInRfSplitResizeArea(x, y, plot, canvas) {
  if (canvas === el.rfWaterfallOverlay) return false;
  const rect = canvas.getBoundingClientRect();
  const inFrequencyBar = canvas === el.rfFrequencyCanvas
    ? y >= 0 && y <= rect.height
    : y >= plot.bottom && y <= rect.height;
  if (!inFrequencyBar) return false;
  const handleWidth = getRfSplitHandleWidth(plot, true);
  return x >= 0 && x <= handleWidth;
}

function applyRfSpectrumSplitLayout() {
  const percent = clamp(state.rfSpectrumSplitPercent, 0, 100);
  state.rfSpectrumSplitPercent = percent;
  const view = el.rfBody || (el.rfSlot ? el.rfSlot.closest(".view") : null);
  if (!view) return;
  view.style.setProperty("--rf-spectrum-split", `${percent.toFixed(3)}fr`);
  view.style.setProperty("--rf-waterfall-split", `${(100 - percent).toFixed(3)}fr`);
  view.style.setProperty("--rf-frequency-bar-height", `${RF_FREQUENCY_BAR_MIN_HEIGHT}px`);
  if (el.rfWaterfallOverlay) el.rfWaterfallOverlay.style.pointerEvents = isRfSpectrumPlotHidden() ? "auto" : "none";
  if (isRfSpectrumPlotHidden()) clearCanvasNow(el.rfCanvas);
  scheduleRender();
}

function setRfSpectrumSplitFromClientY(clientY) {
  const bodyRect = (el.rfBody || el.rfSlot).getBoundingClientRect();
  const top = bodyRect.top;
  const height = Math.max(1, bodyRect.height);
  const fixedBarHeight = Math.min(RF_FREQUENCY_BAR_MIN_HEIGHT, Math.max(0, height - 1));
  const usableHeight = Math.max(1, height - fixedBarHeight);
  const offsetPx = clamp(Number.isFinite(state.rfSplitResizePointerOffsetPx) ? state.rfSplitResizePointerOffsetPx : 0, 0, fixedBarHeight);
  const desiredBarTop = clientY - offsetPx;
  let percent;
  if (desiredBarTop <= top) percent = 0;
  else if (desiredBarTop >= top + usableHeight) percent = 100;
  else percent = ((desiredBarTop - top) / usableHeight) * 100;
  state.rfSpectrumSplitPercent = clamp(percent, 0, 100);
  applyRfSpectrumSplitLayout();
}

function zoomCentreFrequencyFromX(x, plot) {
  const span = getRfFrequencySpanHz();
  const centre = getRfCenterFrequencyHz();
  if (!span || !centre) return 0;
  const ratio = clamp((x - plot.left) / Math.max(1, plot.width), 0, 1);
  return Math.max(0, Math.round(centre + getRfFrequencyBarStartOffsetHz(span) + ratio * span));
}

function setLocalZoomCentreFrequency(plot, x, isFinal = false) {
  const candidate = getZoomCentreZeroBeatSnapCandidate(plot, x);
  let frequencyHz = candidate ? candidate.frequencyHz : zoomCentreFrequencyFromX(x, plot);
  if (frequencyHz <= 0) return;
  if (candidate) {
    state.zoomCentreZeroBeatSnapActive = !isFinal;
    state.zoomCentreZeroBeatSnapChannel = candidate.channelIndex;
    state.zoomCentreZeroBeatLocked = isFinal;
    state.zoomCentreZeroBeatLockChannel = candidate.channelIndex;
  } else {
    clearZoomCentreZeroBeatLock();
  }
  state.zoomCentreFrequencyHz = frequencyHz;
  state.hasZoomCentreFrequency = true;
  state.zoomCentreAnchorPosition = getZoomCentreAnchorPosition();
  scheduleRender();
}

function resetZoomCentreToDds() {
  const centre = getRfCenterFrequencyHz();
  if (centre <= 0) return;
  clearZoomCentreZeroBeatLock();
  state.zoomCentreFrequencyHz = centre;
  state.hasZoomCentreFrequency = true;
  state.zoomCentreAnchorPosition = getZoomCentreAnchorPosition();
  scheduleRender();
}

function isZoomCentreMarkerHit(x, y, plot) {
  const markerCanvas = plot.bottom === 0 ? el.rfFrequencyCanvas : el.rfCanvas;
  if (!shouldShowZoomCentreMarker() || !isInFrequencyBar(x, y, plot, markerCanvas)) return false;
  const span = getRfFrequencySpanHz();
  const centre = getRfCenterFrequencyHz();
  if (!span || !centre) return false;
  const markerFrequencyHz = getEffectiveZoomCentreFrequencyHz();
  const markerX = frequencyToRfBarX(markerFrequencyHz, span, centre, plot);
  if (markerX < plot.left) return x <= plot.left + 24;
  if (markerX > plot.right) return x >= plot.right - 24;
  return Math.abs(x - markerX) <= 20;
}

function centreZoomCentreMarker() {
  if (!requireUiPermission("change_display")) return;
  if (!requireUiPermission("change_frequency")) return;
  if (shouldUseTxDisplayOverlay()) return;
  const frequencyHz = getEffectiveZoomCentreFrequencyHz();
  if (frequencyHz <= 0) return;
  if (el.rfMode.value === "Display") {
    setPendingDisplayPan(0.5);
    setPendingDisplayRecenter(frequencyHz);
    setZoomCentreFrequencyAtCentre(frequencyHz);
  }
  queueTune(frequencyHz, true, "dds");
  if (el.rfMode.value === "Display") {
    sendCoalescedTciCommand(
      `DISPLAY_ZOOM:${receiver()}`,
      "DISPLAY_ZOOM",
      [receiver(), state.displayZoomSlider.toFixed(5).replace(/0+$/, "").replace(/\.$/, ".0"), frequencyHz],
      COALESCED_DISPLAY_COMMAND_INTERVAL_MS,
      true
    );
    sendCoalescedTciCommand(
      `DISPLAY_PAN:${receiver()}`,
      "DISPLAY_PAN",
      [receiver(), "0.5"],
      COALESCED_DISPLAY_COMMAND_INTERVAL_MS,
      true
    );
  }
}
