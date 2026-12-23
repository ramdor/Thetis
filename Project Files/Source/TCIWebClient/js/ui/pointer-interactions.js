/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

"use strict";

function audioPointerDown(event) {
  if (!requireUiPermission("change_rx_filter")) return;
  const hit = getAudioHandleAt(event);
  if (!hit) return;
  state.audioDragHandle = hit;
  el.audioCanvas.setPointerCapture(event.pointerId);
  updateAudioFilterFromPointer(event, false);
}

function audioPointerMove(event) {
  if (!canUsePermission("change_rx_filter")) {
    if (el.audioCanvas) el.audioCanvas.style.cursor = "default";
    return;
  }
  if (state.audioDragHandle) {
    updateAudioFilterFromPointer(event, false);
    return;
  }
  el.audioCanvas.style.cursor = getAudioHandleAt(event) ? "ew-resize" : "default";
}

function audioPointerUp(event) {
  if (!canUsePermission("change_rx_filter")) {
    state.audioDragHandle = "";
    if (el.audioCanvas) el.audioCanvas.style.cursor = "default";
    return;
  }
  if (!state.audioDragHandle) return;
  updateAudioFilterFromPointer(event, true);
  state.audioDragHandle = "";
  try { el.audioCanvas.releasePointerCapture(event.pointerId); } catch {}
  el.audioCanvas.style.cursor = "default";
}

function getAudioHandleAt(event) {
  if (!canUsePermission("change_rx_filter")) return "";
  if (!shouldShowAudioFilterOverlay()) return "";
  const sampleRate = state.lastAudioRate || intValue(el.audioRate, 48000);
  const maxHz = getAudioDisplayMaxHz(sampleRate);
  if (!maxHz) return "";
  const rect = el.audioCanvas.getBoundingClientRect();
  const plot = getCssPlotBounds(el.audioCanvas, false);
  const x = event.clientX - rect.left;
  const y = event.clientY - rect.top;
  if (x < plot.left || x > plot.right || y < plot.top || y > plot.bottom) return "";
  const handleY = plot.top + plot.height * 0.25;
  const currentBand = getCurrentAudioFilterBand();
  if (useSymmetricAudioBand()) {
    const highHz = getSymmetricHighHandleFrequency(currentBand.low, currentBand.high);
    const highX = plot.left + clamp(highHz / maxHz, 0, 1) * plot.width;
    return distance(x, y, highX, handleY) <= 10 ? "high" : "";
  }
  const handles = getDisplayHandleFrequencies(currentBand.low, currentBand.high);
  const lowX = plot.left + clamp(handles.low / maxHz, 0, 1) * plot.width;
  const highX = plot.left + clamp(handles.high / maxHz, 0, 1) * plot.width;
  const lowDistance = distance(x, y, lowX, handleY);
  const highDistance = distance(x, y, highX, handleY);
  if (lowDistance <= 10 || highDistance <= 10) return lowDistance <= highDistance ? "low" : "high";
  return "";
}

function getAudioFilterSnapChangedEdge(mode) {
  if (useSymmetricAudioBand()) return "symmetric";
  if (mode === "negative") return state.audioDragHandle === "low" ? "high" : "low";
  if (state.audioDragHandle === "low") return "low";
  if (state.audioDragHandle === "high") return "high";
  return "";
}

function updateAudioFilterFromPointer(event, isFinal) {
  if (!requireUiPermission("change_rx_filter")) return;
  const maxHz = getAudioDisplayMaxHz(state.lastAudioRate || intValue(el.audioRate, 48000));
  if (!maxHz) return;
  const rect = el.audioCanvas.getBoundingClientRect();
  const plot = getCssPlotBounds(el.audioCanvas, false);
  const x = clamp(event.clientX - rect.left, plot.left, plot.right);
  const draggedHz = Math.round((x - plot.left) / Math.max(1, plot.width) * maxHz);
  const currentBand = getCurrentAudioFilterBand();
  let band;
  if (useSymmetricAudioBand()) {
    band = { low: -draggedHz, high: draggedHz };
  } else {
    const mode = getFilterMode(currentBand.low, currentBand.high);
    const handles = getDisplayHandleFrequencies(currentBand.low, currentBand.high);
    if (state.audioDragHandle === "low") handles.low = draggedHz;
    else if (state.audioDragHandle === "high") handles.high = draggedHz;
    normalizeDisplayHandleOrder(mode, handles);
    band = createFilterBandFromDisplayHandles(mode, handles.low, handles.high);
  }
  if (typeof snapFilterBandToPresetWidth === "function") band = snapFilterBandToPresetWidth(band, getAudioFilterSnapChangedEdge(getFilterMode(currentBand.low, currentBand.high)), state.currentModulation);
  setAudioFilterDragOverride(band.low, band.high, isFinal ? RF_FILTER_DRAG_RELEASE_HOLDOFF_MS : 0);
  state.filterLow = band.low;
  state.filterHigh = band.high;
  state.hasFilterBand = true;
  updateReceiverChannelState(receiver(), channel(), (channelState) => {
    channelState.filterLow = band.low;
    channelState.filterHigh = band.high;
    channelState.hasFilterBand = true;
  });
  saveReceiverState(receiver());
  el.filterLow.value = String(band.low);
  el.filterHigh.value = String(band.high);
  scheduleRender();
  sendFilterBand(band.low, band.high, isFinal);
}

function getSymmetricHighHandleFrequency(low, high) {
  return Math.max(Math.abs(low), Math.abs(high));
}

function distance(x1, y1, x2, y2) {
  const dx = x1 - x2;
  const dy = y1 - y2;
  return Math.sqrt(dx * dx + dy * dy);
}

function getFilterMode(low, high) {
  if (low < 0 && high <= 0) return "negative";
  if (low < 0 && high > 0) return "cross";
  return "positive";
}

function getDisplayHandleFrequencies(low, high) {
  if (getFilterMode(low, high) === "negative") {
    return { low: Math.abs(high), high: Math.abs(low) };
  }
  return { low: Math.abs(low), high: Math.abs(high) };
}

function normalizeDisplayHandleOrder(mode, handles) {
  if (mode === "cross") return;
  if (handles.low > handles.high) {
    const temporary = handles.low;
    handles.low = handles.high;
    handles.high = temporary;
  }
}

function createFilterBandFromDisplayHandles(mode, low, high) {
  low = Math.max(0, low);
  high = Math.max(0, high);
  if (mode === "negative") return { low: -Math.max(low, high), high: -Math.min(low, high) };
  if (mode === "cross") return { low: -low, high };
  return { low: Math.min(low, high), high: Math.max(low, high) };
}

function isDdsDragBlocked() {
  return state.txActive || state.txSourceRequested || !canUsePermission("change_frequency");
}

function getRfVfoMarkerHitChannel(x, y, plot) {
  const hit = getRfVfoDragHit(x, y, plot, false);
  return hit ? hit.channelIndex : -1;
}

function isVfoMarkerHit(x, y, plot) {
  return getRfVfoMarkerHitChannel(x, y, plot) >= 0;
}

function shouldIncludeRfVfoFilterHit() {
  return state.isCtunEnabled || (receiver() === 0 && state.splitEnabled && !state.rx2Enabled);
}

function rfFrequencyFromX(x, span, centreHz, plot) {
  const startOffset = getRfStartOffsetHz(span);
  const ratio = (x - plot.left) / Math.max(1, plot.width);
  return Math.max(0, Math.round(centreHz + startOffset + ratio * span));
}

function getRfVfoDragHit(x, y, plot, includeFilter) {
  const allowSplitVfoBDrag = receiver() === 0 && state.splitEnabled && !state.rx2Enabled;
  const splitVfoBCtunOff = allowSplitVfoBDrag && !state.isCtunEnabled;
  if (!state.isCtunEnabled && !allowSplitVfoBDrag) return null;
  if (x < plot.left || x > plot.right || y < plot.top || y > plot.bottom) return null;
  const span = getRfFrequencySpanHz();
  const centreHz = getRfCenterFrequencyHz();
  if (!span || !centreHz) return null;

  if (splitVfoBCtunOff) {
    const overlayA = rfOverlay(0);
    const vfoAFrequency = overlayA ? pickFrequencyValue(overlayA.markerTunedFrequencyHz, overlayA.tunedFrequencyHz, centreHz) : centreHz;
    const vfoAX = frequencyToRfX(vfoAFrequency, span, centreHz, plot);
    if (vfoAX >= plot.left && vfoAX <= plot.right && Math.abs(x - vfoAX) <= 12) return null;
  }

  const candidates = [];
  for (const channelIndex of OVERLAY_CHANNELS) {
    if (splitVfoBCtunOff && channelIndex !== 1) continue;
    if (!state.isCtunEnabled && channelIndex === 0) continue;
    if (!shouldShowOverlayChannel(channelIndex)) continue;
    const frequency = getOverlayChannelTunedFrequencyHz(channelIndex);
    if (frequency <= 0) continue;
    const overlay = rfOverlay(channelIndex);
    const markerFrequency = splitVfoBCtunOff && channelIndex === 1 ? applyCtunCwVisualShift(frequency, channelIndex) : (overlay ? pickFrequencyValue(overlay.markerTunedFrequencyHz, frequency) : frequency);
    const vfoX = frequencyToRfX(markerFrequency, span, centreHz, plot);
    if (vfoX >= plot.left && vfoX <= plot.right) {
      const markerDistance = Math.abs(x - vfoX);
      if (markerDistance <= 12) {
        candidates.push({ channelIndex, frequency, distance: markerDistance, source: "marker" });
      }
    }

    if (!includeFilter) continue;
    if (!overlay) continue;
    const filterAnchorFrequency = splitVfoBCtunOff && channelIndex === 1 ? applyCtunCwVisualShift(frequency, channelIndex) : (overlay.anchorFrequencyHz || markerFrequency || frequency);
    const filterAnchorX = frequencyToRfX(filterAnchorFrequency, span, centreHz, plot);
    const filterRange = getDisplayFilterRange(filterAnchorFrequency, overlay.low, overlay.high, overlay.filterMode);
    const leftX = frequencyToRfX(filterRange.leftFrequencyHz, span, centreHz, plot);
    const rightX = frequencyToRfX(filterRange.rightFrequencyHz, span, centreHz, plot);
    const filterLeft = Math.max(plot.left, Math.min(leftX, rightX));
    const filterRight = Math.min(plot.right, Math.max(leftX, rightX));
    const filterWidth = filterRight - filterLeft;
    if (filterWidth >= 8) {
      if (x >= filterLeft && x <= filterRight) {
        candidates.push({ channelIndex, frequency, distance: Math.abs(x - filterAnchorX), source: "filter" });
      }
    } else if (Math.abs(x - filterAnchorX) <= 18) {
      candidates.push({ channelIndex, frequency, distance: Math.abs(x - filterAnchorX), source: "narrow-filter" });
    }
  }

  if (!candidates.length) return null;
  candidates.sort((a, b) => {
    if (a.source === "marker" && b.source !== "marker") return -1;
    if (a.source !== "marker" && b.source === "marker") return 1;
    return a.distance - b.distance;
  });
  const best = candidates[0];
  const pointerFrequency = rfFrequencyFromX(x, span, centreHz, plot);
  return {
    channelIndex: best.channelIndex,
    pointerOffsetHz: best.frequency - pointerFrequency,
    source: best.source
  };
}

function getVisibleRfWidthHz(span, centerFrequencyHz) {
  if (el.rfMode.value === "Display" && state.lastDisplaySpan > 0) return state.lastDisplaySpan;
  return span;
}

function getRfEventCanvas(event) {
  if (event && event.currentTarget === el.rfFrequencyCanvas) return el.rfFrequencyCanvas;
  if (event && event.currentTarget === el.rfWaterfallOverlay && isRfSpectrumPlotHidden()) return el.rfWaterfallOverlay;
  return el.rfCanvas;
}

function getRfCanvasPlot(canvas) {
  if (canvas === el.rfFrequencyCanvas) return getCssFrequencyBarPlotBounds();
  if (canvas === el.rfWaterfallOverlay) return getCssPlotBounds(el.rfWaterfallOverlay, true);
  return getCssPlotBounds(el.rfCanvas, false);
}

function setRfPointerCapture(event) {
  const node = getRfEventCanvas(event);
  state.rfPointerCanvas = node;
  try { node.setPointerCapture(event.pointerId); } catch {}
}

function releaseRfPointerCapture(event) {
  const node = state.rfPointerCanvas || getRfEventCanvas(event);
  try { node.releasePointerCapture(event.pointerId); } catch {}
  state.rfPointerCanvas = null;
}

function setRfCursor(value) {
  if (el.rfCanvas) el.rfCanvas.style.cursor = value;
  if (el.rfFrequencyCanvas) el.rfFrequencyCanvas.style.cursor = value;
  if (el.rfWaterfallOverlay) el.rfWaterfallOverlay.style.cursor = value;
}

function getRfActivePointerCanvas(event) {
  return state.rfPointerCanvas || getRfEventCanvas(event);
}

function isOverlayFrequencyEditActive() {
  if (state.overlayFrequencyEditChannel >= 0) return true;
  for (const channelIndex of OVERLAY_CHANNELS) {
    const refs = getOverlayRefs(channelIndex);
    if (refs.frequency && refs.frequency.dataset.editing === "1") return true;
  }
  return false;
}

function rfPointerDown(event) {
  const canvas = getRfEventCanvas(event);
  const rect = canvas.getBoundingClientRect();
  const plot = getRfCanvasPlot(canvas);
  const x = event.clientX - rect.left;
  const y = event.clientY - rect.top;
  const inPlot = canvas !== el.rfFrequencyCanvas && x >= plot.left && x <= plot.right && y >= plot.top && y <= plot.bottom;
  const inFrequencyBar = canvas === el.rfFrequencyCanvas || (x >= plot.left && x <= plot.right && y > plot.bottom);
  const dbmMode = canUsePermission("change_display") && canvas !== el.rfFrequencyCanvas ? getRfDbmDragMode(x, y, plot) : "";
  if (event.button === 0 && dbmMode) {
    state.rfDragging = true;
    state.rfDragMode = `dbm:${dbmMode}`;
    state.rfDbmDragMode = dbmMode;
    state.rfDbmDragStartY = y;
    const startDbmRange = normalizeDisplayDbmRange(floatValue(el.displayMin, state.activeDisplayMinDbm), floatValue(el.displayMax, state.activeDisplayMaxDbm));
    state.rfDbmStartMin = startDbmRange.minDb;
    state.rfDbmStartMax = startDbmRange.maxDb;
    setRfPointerCapture(event);
    return;
  }
  if (event.button === 2 && isZoomCentreMarkerHit(x, y, plot)) {
    event.preventDefault();
    if (!requireUiPermission("change_display")) return;
    resetZoomCentreToDds();
    return;
  }
  if (event.button === 0 && shouldShowZoomCentreMarker() && inFrequencyBar && isZoomCentreMarkerHit(x, y, plot)) {
    if (!requireUiPermission("change_display")) return;
    state.rfDragging = true;
    state.rfDragMode = "zoom-centre";
    state.isDraggingZoomCentre = true;
    state.isDraggingExistingZoomCentre = true;
    state.hasMovedZoomCentreDrag = false;
    state.hasRfDragLastFrequency = false;
        state.rfDragStartX = x;
    setRfPointerCapture(event);
    scheduleRender();
    return;
  }
  if (event.button === 0 && isInRfSplitResizeArea(x, y, plot, canvas)) {
    const barTop = canvas === el.rfFrequencyCanvas ? 0 : plot.bottom;
    const barHeight = Math.max(1, rect.height - barTop);
    state.rfSplitResizePointerOffsetPx = clamp(y - barTop, 0, Math.min(RF_FREQUENCY_BAR_MIN_HEIGHT, barHeight));
    state.rfDragging = true;
    state.rfDragMode = "split-resize";
    state.rfSplitResizeHover = true;
    setRfPointerCapture(event);
    setRfSpectrumSplitFromClientY(event.clientY);
    return;
  }
  if (event.button === 0 && shouldShowZoomCentreMarker() && inFrequencyBar) {
    if (!requireUiPermission("change_display")) return;
    state.rfDragging = true;
    state.rfDragMode = "zoom-centre";
    state.isDraggingZoomCentre = true;
    state.isDraggingExistingZoomCentre = false;
    state.hasMovedZoomCentreDrag = false;
    state.hasRfDragLastFrequency = false;
        state.rfDragStartX = x;
    setRfPointerCapture(event);
    setLocalZoomCentreFrequency(plot, x);
    return;
  }
  if (event.button === 2 && inFrequencyBar) {
    event.preventDefault();
    if (isDdsDragBlocked()) return;
    state.rfDragging = true;
    state.rfDragMode = "dds";
    state.rfDragStartX = x;
    state.rfDragStartCentreHz = getRfCenterFrequencyHz() || getRfTunedFrequencyHz() || intValue(el.frequency, 0);
    state.rfDragStartTunedHz = getRfTunedFrequencyHz() || getRfCenterFrequencyHz() || intValue(el.frequency, 0);
        if (!state.hasZoomCentreFrequency && state.rfDragStartCentreHz > 0) {
      state.zoomCentreFrequencyHz = state.rfDragStartCentreHz;
      state.hasZoomCentreFrequency = true;
      state.zoomCentreAnchorPosition = calculatePositionForCentreOffset(getRfFrequencySpanHz(), getSelectedDisplayFftSize(), state.displayZoomSlider, state.displayPanSlider, 0);
    }
    setRfPointerCapture(event);
    return;
  }
  if (isOverlayFrequencyEditActive() && inPlot) return;
  if (event.button === 2 && inPlot) {
    event.preventDefault();
    if (!requireUiPermission("change_frequency")) return;
    if (receiver() !== 0 || !state.splitEnabled || !shouldShowOverlayChannel(1)) return;
    const frequency = frequencyFromRfPointer(event, true);
    if (frequency <= 0) return;
    state.rfDragging = true;
    state.rfDragMode = "vfo";
    state.rfDragUseDirectVfoCommand = true;
    state.rfDragTargetChannel = 1;
    state.rfDragVfoPointerOffsetHz = 0;
    state.rfDragLastFrequencyHz = frequency;
    state.hasRfDragLastFrequency = true;
    state.rfDragStartX = x;
    state.rfDragStartCentreHz = getRfCenterFrequencyHz() || getRfTunedFrequencyHz() || intValue(el.frequency, 0);
    state.rfDragStartTunedHz = frequency;
    setRfPointerCapture(event);
    sendDirectVfoDragFrequency(frequency, false);
    return;
  }
  const filterDotHit = canUsePermission("change_rx_filter") && canvas !== el.rfFrequencyCanvas ? getRfFilterEdgeDotHit(x, y, plot) : "";
  if (event.button === 0 && inPlot && filterDotHit) {
    state.rfDragging = true;
    state.rfDragMode = "filter-edge";
    state.rfFilterDragEdge = filterDotHit;
    state.rfFilterHoverEdge = filterDotHit;
    setRfPointerCapture(event);
    updateRfFilterEdgeFromPointer(event, false);
    return;
  }
  if (event.button !== 0 || !inPlot) return;
  const vfoDragHit = getRfVfoDragHit(x, y, plot, shouldIncludeRfVfoFilterHit());
  const dragMode = state.isCtunEnabled || vfoDragHit ? "vfo" : "dds";
  if (!requireUiPermission("change_frequency")) return;
  if (dragMode === "dds" && isDdsDragBlocked()) return;
  state.rfDragging = true;
  state.rfDragMode = dragMode;
  state.rfDragTargetChannel = vfoDragHit ? vfoDragHit.channelIndex : 0;
  state.rfDragVfoPointerOffsetHz = vfoDragHit ? vfoDragHit.pointerOffsetHz : 0;
  state.rfDragLastFrequencyHz = 0;
  state.hasRfDragLastFrequency = false;
  state.rfDragStartX = x;
  state.rfDragStartCentreHz = getRfCenterFrequencyHz() || getRfTunedFrequencyHz() || intValue(el.frequency, 0);
  const pointerFrequency = Math.max(0, Math.round(frequencyFromRfPointer(event, false) || 0));
  if (state.rfDragMode === "dds") {
    state.rfDragStartTunedHz = getRfTunedFrequencyHz() || getRfCenterFrequencyHz() || intValue(el.frequency, 0);
  } else if (pointerFrequency > 0 && getCtunCwVisualShiftHz(state.rfDragTargetChannel)) {
    state.rfDragStartTunedHz = pointerFrequency;
  } else if (vfoDragHit) {
    state.rfDragStartTunedHz = getOverlayChannelTunedFrequencyHz(state.rfDragTargetChannel) || getRfTunedFrequencyHz() || getRfCenterFrequencyHz() || intValue(el.frequency, 0);
  } else {
    state.rfDragStartTunedHz = pointerFrequency > 0 ? pointerFrequency : Math.max(0, Math.round(getRfTunedFrequencyHz() || getRfCenterFrequencyHz() || intValue(el.frequency, 0)));
  }
  setRfPointerCapture(event);
  if (state.rfDragMode === "dds") {
    scheduleRender();
  } else if (!vfoDragHit) {
    tuneVfoFromRfPointer(event, false, true);
  } else {
    scheduleRender();
  }
}

function rfPointerMove(event) {
  const hoverCanvas = getRfEventCanvas(event);
  const activeCanvas = getRfActivePointerCanvas(event);
  const plot = getRfCanvasPlot(state.rfDragging ? activeCanvas : hoverCanvas);
  if (!state.rfDragging) {
    const rect = hoverCanvas.getBoundingClientRect();
    const x = event.clientX - rect.left;
    const y = event.clientY - rect.top;
    const mode = canUsePermission("change_display") && hoverCanvas !== el.rfFrequencyCanvas ? getRfDbmDragMode(x, y, plot) : "";
    const filterEdgeHit = canUsePermission("change_rx_filter") && hoverCanvas !== el.rfFrequencyCanvas ? getRfFilterEdgeHit(x, y, plot) : "";
    const filterDotHit = canUsePermission("change_rx_filter") && hoverCanvas !== el.rfFrequencyCanvas ? getRfFilterEdgeDotHit(x, y, plot) : "";
    const inSplitArea = isInRfSplitResizeArea(x, y, plot, hoverCanvas);
    const markerHit = canUsePermission("change_display") && shouldShowZoomCentreMarker() && isZoomCentreMarkerHit(x, y, plot);
    let nextCursor = "default";
    if (mode) nextCursor = "ns-resize";
    else if (filterDotHit) nextCursor = "ew-resize";
    else if (markerHit) nextCursor = "ew-resize";
    else if (inSplitArea) nextCursor = "ns-resize";
    else if (canUsePermission("change_display") && shouldShowZoomCentreMarker() && isInFrequencyBar(x, y, plot, hoverCanvas)) nextCursor = "ew-resize";
    else if (canUsePermission("change_frequency") && hoverCanvas !== el.rfFrequencyCanvas && getRfVfoDragHit(x, y, plot, shouldIncludeRfVfoFilterHit())) nextCursor = "ew-resize";
    else if (canUsePermission("change_frequency") && hoverCanvas !== el.rfFrequencyCanvas && !state.isCtunEnabled && !isDdsDragBlocked()) nextCursor = "ew-resize";
    else if (canUsePermission("change_frequency") && hoverCanvas !== el.rfFrequencyCanvas && state.isCtunEnabled) nextCursor = "ew-resize";
    if (state.rfDbmHoverMode !== mode || state.rfFilterHoverEdge !== filterEdgeHit || state.rfSplitResizeHover !== inSplitArea || hoverCanvas.style.cursor !== nextCursor) {
      state.rfDbmHoverMode = mode;
      state.rfFilterHoverEdge = filterEdgeHit;
      state.rfSplitResizeHover = inSplitArea;
      setRfCursor(nextCursor);
      scheduleRender();
    }
    return;
  }
  if (state.rfDragMode === "zoom-centre") {
    const rect = activeCanvas.getBoundingClientRect();
    const x = event.clientX - rect.left;
    if (!state.isDraggingExistingZoomCentre || x !== state.rfDragStartX) {
      state.hasMovedZoomCentreDrag = true;
      setLocalZoomCentreFrequency(plot, x);
    }
  } else if (state.rfDragMode === "split-resize") setRfSpectrumSplitFromClientY(event.clientY);
  else if (state.rfDragMode === "filter-edge") updateRfFilterEdgeFromPointer(event, false);
  else if (state.rfDragMode === "dds") dragDdsFromRfPointer(event, false);
  else if (state.rfDragMode.startsWith("dbm:")) dragRfDbmFromPointer(event, false);
  else if (state.rfDragUseDirectVfoCommand) dragDirectVfoFromRfPointer(event, false);
  else tuneVfoFromRfPointer(event, false);
}

function rfPointerUp(event) {
  if (!state.rfDragging) return;
  if (state.rfDragMode === "zoom-centre") {
    const canvas = getRfActivePointerCanvas(event);
    const rect = canvas.getBoundingClientRect();
    const plot = getRfCanvasPlot(canvas);
    const x = event.clientX - rect.left;
    if (!state.isDraggingExistingZoomCentre || state.hasMovedZoomCentreDrag) setLocalZoomCentreFrequency(plot, x, true);
  } else if (state.rfDragMode === "split-resize") {
    setRfSpectrumSplitFromClientY(event.clientY);
    persistSettings();
  } else if (state.rfDragMode === "filter-edge") updateRfFilterEdgeFromPointer(event, true);
  else if (state.rfDragMode === "dds") dragDdsFromRfPointer(event, true);
  else if (state.rfDragMode.startsWith("dbm:")) dragRfDbmFromPointer(event, true);
  else if (state.rfDragUseDirectVfoCommand) dragDirectVfoFromRfPointer(event, true);
  else tuneVfoFromRfPointer(event, true, true);
  state.rfDragging = false;
  state.rfDragMode = "";
  state.rfDragTargetChannel = 0;
  state.rfDragVfoPointerOffsetHz = 0;
  state.rfDragUseDirectVfoCommand = false;
  state.rfDbmDragMode = "";
  state.rfDbmHoverMode = "";
  state.rfFilterDragEdge = "";
  state.rfFilterHoverEdge = "";
  state.rfSplitResizeHover = false;
  state.isDraggingZoomCentre = false;
  state.isDraggingExistingZoomCentre = false;
  state.hasMovedZoomCentreDrag = false;
  state.rfDragLastFrequencyHz = 0;
  state.hasRfDragLastFrequency = false;
  state.rfDragStartTunedHz = 0;
  state.rfDragTargetChannel = 0;
  state.rfDragVfoPointerOffsetHz = 0;
  state.rfDragUseDirectVfoCommand = false;
  scheduleRender();
  releaseRfPointerCapture(event);
}

function rfPointerLeave() {
  if (state.rfDragging) return;
  if (!state.rfDbmHoverMode && !state.rfFilterHoverEdge && !state.rfSplitResizeHover && el.rfCanvas.style.cursor === "default" && (!el.rfFrequencyCanvas || el.rfFrequencyCanvas.style.cursor === "default") && (!el.rfWaterfallOverlay || el.rfWaterfallOverlay.style.cursor === "default")) return;
  state.rfDbmHoverMode = "";
  state.rfFilterHoverEdge = "";
  state.rfSplitResizeHover = false;
  setRfCursor("default");
  scheduleRender();
}

function rfWheel(event) {
  event.preventDefault();
  const canvas = getRfEventCanvas(event);
  const rect = canvas.getBoundingClientRect();
  const plot = getRfCanvasPlot(canvas);
  const x = event.clientX - rect.left;
  const y = event.clientY - rect.top;
  const steps = getWheelStepCount(event);
  const dbmMode = canUsePermission("change_display") && canvas !== el.rfFrequencyCanvas ? getRfDbmDragMode(x, y, plot) : "";
  if (dbmMode) {
    adjustRfDbmBySteps(dbmMode, steps);
    return;
  }
  if (isInFrequencyBar(x, y, plot, canvas)) {
    raiseDisplayZoomChanged(steps);
    return;
  }
  if (x < plot.left || x > plot.right || y < plot.top || y > plot.bottom) return;
  const channelIndex = channel();
  const tunedFrequencyHz = getPendingRfWheelTuneFrequency(channelIndex) || getRfTunedFrequencyHz();
  if (!tunedFrequencyHz) return;
  if (!requireUiPermission("change_frequency")) return;
  const next = steppedFrequencyBySteps(tunedFrequencyHz, steps);
  const useCtunCwVisualCommand = getCtunCwVisualShiftHz(channelIndex) !== 0;
  const commandFrequency = useCtunCwVisualCommand ? applyCtunCwVisualShift(next, channelIndex) : next;
  setPendingRfWheelTuneFrequency(channelIndex, next);
  queueTune(commandFrequency, true, "vfo", channelIndex, true, useCtunCwVisualCommand);
}

function rfDoubleClick(event) {
  const canvas = getRfEventCanvas(event);
  const rect = canvas.getBoundingClientRect();
  const plot = getRfCanvasPlot(canvas);
  const x = event.clientX - rect.left;
  const y = event.clientY - rect.top;
  if (event.button !== 0 || !isZoomCentreMarkerHit(x, y, plot)) return;
  centreZoomCentreMarker();
}

function tuneVfoFromRfPointer(event, isFinal, forceRaise = false) {
  if (!requireUiPermission("change_frequency")) return;
  const canvas = getRfActivePointerCanvas(event);
  const rect = canvas.getBoundingClientRect();
  const plot = getRfCanvasPlot(canvas);
  const x = event.clientX - rect.left;
  if (x === state.rfDragStartX && !state.hasRfDragLastFrequency && state.rfDragVfoPointerOffsetHz !== 0 && getCtunCwVisualShiftHz(state.rfDragTargetChannel)) return;
  const span = getRfFrequencySpanHz();
  if (!span) return;
  const startTuned = state.rfDragStartTunedHz || getRfTunedFrequencyHz();
  const startCentre = state.rfDragStartCentreHz || getRfCenterFrequencyHz();
  if (!startTuned || !startCentre) return;
  const visibleWidthHz = getVisibleRfWidthHz(span, startCentre);
  const deltaHz = Math.round((x - state.rfDragStartX) * visibleWidthHz / Math.max(1, plot.width));
  const frequency = steppedFrequencyFromDrag(startTuned, deltaHz);
  if (!forceRaise && state.hasRfDragLastFrequency && state.rfDragLastFrequencyHz === frequency && !isFinal) return;
  state.rfDragLastFrequencyHz = frequency;
  state.hasRfDragLastFrequency = true;
  queueTune(frequency, isFinal, "vfo", state.rfDragTargetChannel);
}

function sendDirectVfoDragFrequency(frequencyHz, isFinal) {
  const channelIndex = Number.isFinite(state.rfDragTargetChannel) ? state.rfDragTargetChannel : 1;
  const frequency = Math.max(0, Math.round(Number(frequencyHz) || 0));
  const commandFrequency = getCtunCwVisualShiftHz(channelIndex) !== 0 ? removeCtunCwVisualShift(frequency, channelIndex) : frequency;
  const frequencyState = getServerDisplayFrequencyState(channelIndex);
  const ddsHz = frequencyState.hasDds ? frequencyState.ddsHz : (state.rfDragStartCentreHz || getRfCenterFrequencyHz() || commandFrequency);
  const ifOffsetHz = Math.round(commandFrequency - ddsHz);
  setFrequencyDragOverride("vfo", channelIndex, ddsHz, commandFrequency, ifOffsetHz, isFinal ? RF_FREQUENCY_DRAG_RELEASE_HOLDOFF_MS : 0);
  sendGadgetVfoFrequency(commandFrequency, channelIndex);
}

function dragDirectVfoFromRfPointer(event, isFinal) {
  if (!requireUiPermission("change_frequency")) return;
  const canvas = getRfActivePointerCanvas(event);
  const rect = canvas.getBoundingClientRect();
  const plot = getRfCanvasPlot(canvas);
  const x = event.clientX - rect.left;
  if (isFinal && x === state.rfDragStartX && state.hasRfDragLastFrequency && state.rfDragLastFrequencyHz === state.rfDragStartTunedHz) return;
  const span = getRfFrequencySpanHz();
  if (!span) return;
  const startTuned = state.rfDragStartTunedHz || frequencyFromRfPointer(event, true);
  const startCentre = state.rfDragStartCentreHz || getRfCenterFrequencyHz();
  if (!startTuned || !startCentre) return;
  const visibleWidthHz = getVisibleRfWidthHz(span, startCentre);
  const deltaHz = Math.round((x - state.rfDragStartX) * visibleWidthHz / Math.max(1, plot.width));
  const frequency = steppedFrequencyFromDrag(startTuned, deltaHz);
  if (state.hasRfDragLastFrequency && state.rfDragLastFrequencyHz === frequency && !isFinal) return;
  state.rfDragLastFrequencyHz = frequency;
  state.hasRfDragLastFrequency = true;
  sendDirectVfoDragFrequency(frequency, isFinal);
}

function dragDdsFromRfPointer(event, isFinal) {
  if (!requireUiPermission("change_frequency")) return;
  const canvas = getRfActivePointerCanvas(event);
  const rect = canvas.getBoundingClientRect();
  const plot = getRfCanvasPlot(canvas);
  const x = event.clientX - rect.left;
  const span = getRfFrequencySpanHz();
  if (!span) return;
  const startCentre = state.rfDragStartCentreHz || getRfCenterFrequencyHz();
  if (!startCentre) return;
  const visibleWidthHz = getVisibleRfWidthHz(span, startCentre);
  const deltaHz = Math.round((x - state.rfDragStartX) * visibleWidthHz / Math.max(1, plot.width));
  const nextCentre = steppedFrequencyFromDrag(startCentre, -deltaHz);
  if (!state.hasRfDragLastFrequency && !isFinal && x === state.rfDragStartX) return;
  if (state.hasRfDragLastFrequency && state.rfDragLastFrequencyHz === nextCentre && !isFinal) return;
  state.rfDragLastFrequencyHz = nextCentre;
  state.hasRfDragLastFrequency = true;
  queueTune(nextCentre, isFinal, "dds");
}

function getRfDbmDragMode(x, y, plot) {
  if (isRfSpectrumPlotHidden()) return "";
  const scaleWidth = plot.left > 0 ? plot.left : getRfScaleLeftCssWidth();
  if (x < 0 || x > scaleWidth || y < plot.top - 14 || y > plot.bottom + 14) return "";
  const relativeY = (y - plot.top) / Math.max(1, plot.height);
  const previous = state.rfDbmDragMode || state.rfDbmHoverMode || "";
  if (previous === "max") {
    if (relativeY <= 0.30) return "max";
  } else if (relativeY <= 0.24) {
    return "max";
  }
  if (previous === "min") {
    if (relativeY >= 0.70) return "min";
  } else if (relativeY >= 0.76) {
    return "min";
  }
  return "both";
}

function dragRfDbmFromPointer(event, isFinal) {
  const plot = getCssPlotBounds(el.rfCanvas, false);
  const span = Math.max(5, state.rfDbmStartMax - state.rfDbmStartMin);
  const deltaDb = (state.rfDbmDragStartY - (event.clientY - el.rfCanvas.getBoundingClientRect().top)) * span / Math.max(1, plot.height);
  let minDb = state.rfDbmStartMin;
  let maxDb = state.rfDbmStartMax;
  if (state.rfDbmDragMode === "max") {
    maxDb = Math.min(200, Math.max(minDb + 5, state.rfDbmStartMax - deltaDb));
  } else if (state.rfDbmDragMode === "min") {
    minDb = Math.max(-200, Math.min(maxDb - 5, state.rfDbmStartMin - deltaDb));
  } else {
    const shift = clamp(-deltaDb, -200 - state.rfDbmStartMin, 200 - state.rfDbmStartMax);
    minDb = state.rfDbmStartMin + shift;
    maxDb = state.rfDbmStartMax + shift;
  }
  sendDisplayDbmRangeCommandOnly(minDb, maxDb, isFinal);
}

function adjustRfDbmBySteps(mode, steps) {
  if (!requireUiPermission("change_display")) return;
  if (!mode || steps === 0) return;
  const startRange = normalizeDisplayDbmRange(floatValue(el.displayMin, state.activeDisplayMinDbm), floatValue(el.displayMax, state.activeDisplayMaxDbm));
  const startMinDb = startRange.minDb;
  const startMaxDb = startRange.maxDb;
  let minDb = startMinDb;
  let maxDb = startMaxDb;
  const deltaDb = steps;
  if (mode === "max") {
    maxDb = startMaxDb - deltaDb;
    if (maxDb < startMinDb + 5) maxDb = startMinDb + 5;
    if (maxDb > 200) maxDb = 200;
  } else if (mode === "min") {
    minDb = startMinDb - deltaDb;
    if (minDb > startMaxDb - 5) minDb = startMaxDb - 5;
    if (minDb < -200) minDb = -200;
  } else {
    const shift = clamp(-deltaDb, -200 - startMinDb, 200 - startMaxDb);
    minDb = startMinDb + shift;
    maxDb = startMaxDb + shift;
  }
  sendDisplayDbmRangeCommandOnly(minDb, maxDb, true);
}

function frequencyToRfX(frequencyHz, span, centreHz, plot) {
  const startOffset = getRfStartOffsetHz(span);
  const plotStartHz = centreHz + startOffset;
  return plot.left + ((frequencyHz - plotStartHz) / Math.max(1, span)) * plot.width;
}

function frequencyFromRfPointer(event, clampToPlot = true) {
  const canvas = getRfActivePointerCanvas(event);
  const rect = canvas.getBoundingClientRect();
  const plot = getRfCanvasPlot(canvas);
  const rawRatio = (event.clientX - rect.left - plot.left) / Math.max(1, plot.width);
  const ratio = clampToPlot ? clamp(rawRatio, 0, 1) : rawRatio;
  const span = getRfFrequencySpanHz();
  if (!span) return 0;
  const centre = getRfCenterFrequencyHz();
  if (!centre) return 0;
  const startOffset = getRfStartOffsetHz(span);
  return Math.max(0, Math.round(centre + startOffset + ratio * span));
}
