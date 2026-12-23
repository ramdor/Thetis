/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

"use strict";

function scheduleRender(flags = RENDER_DIRTY_ALL) {
  state.renderDirtyFlags |= flags;
  if (document.hidden) return;
  if (state.renderPending) return;
  state.renderPending = true;
  requestAnimationFrame(render);
}

function scheduleReadoutRender(force) {
  const now = performance.now();
  if (!force && state.lastReadoutRenderAt && now - state.lastReadoutRenderAt < READOUT_RENDER_INTERVAL_MS) return;
  scheduleRender(RENDER_DIRTY_READOUTS);
}

function isControlsPaneVisible() {
  return true;
}

function isSideMeterVisible() {
  return !!state.sideMeterFloating || (!state.sideMeterCollapsed && isControlsPaneVisible());
}

function isAudioSpectrumVisible() {
  return !state.sideAudioCollapsed && isControlsPaneVisible();
}

function isLinkQualityVisible() {
  return !state.sideLinkCollapsed && isControlsPaneVisible();
}

function setTextIfChanged(node, text) {
  if (node && node.textContent !== text) node.textContent = text;
}

function render() {
  state.renderPending = false;
  const flags = state.renderDirtyFlags;
  state.renderDirtyFlags = 0;
  const now = performance.now();
  const readoutsDue = !state.lastReadoutRenderAt || now - state.lastReadoutRenderAt >= READOUT_RENDER_INTERVAL_MS;
  const audioDirty = (flags & RENDER_DIRTY_AUDIO) !== 0;
  const rfDirty = (flags & RENDER_DIRTY_RF) !== 0;
  const overlayDirty = (flags & RENDER_DIRTY_OVERLAY) !== 0;
  const meterVisible = isSideMeterVisible();
  const audioVisible = isAudioSpectrumVisible();

  let audioSpectrumUpdated = false;
  if (audioDirty && audioVisible && state.audioRing && state.audioRing.count > 0) {
    state.lastAudioAnalysisAt = now;
    const audioSamples = state.audioRing.readLatestInto(state.audioAnalysisBuffer, state.audioAnalysisBuffer.length);
    const audioSpectrum = state.audioAnalyzer.analyzeMono(audioSamples);
    if (audioSpectrum.length) {
      state.lastAudioSpectrum = audioSpectrum;
      audioSpectrumUpdated = true;
    }
  }
  if (audioVisible && (audioDirty || audioSpectrumUpdated) && state.lastAudioSpectrum.length) {
    const visibleAudioSpectrum = getVisibleAudioSpectrum(state.lastAudioSpectrum, state.lastAudioRate || intValue(el.audioRate, 48000));
    drawSpectrum(el.audioCanvas, visibleAudioSpectrum, AUDIO_MIN_DB, AUDIO_MAX_DB, false, audioOverlay(), {
      startHz: 0,
      spanHz: getAudioDisplayMaxHz(state.lastAudioRate || intValue(el.audioRate, 48000)),
      labelMode: "audio"
    });
    if (audioSpectrumUpdated) {
      drawWaterfall(el.audioWaterfall, visibleAudioSpectrum, AUDIO_MIN_DB, AUDIO_MAX_DB, { labelMode: "audio" });
    }
  }

  const shouldDrawRf = rfDirty || overlayDirty;
  const rfAnalysisDue = rfDirty;
  if (rfAnalysisDue && state.rfActive && state.activeRfMode === "IQ") {
    const iq = state.iqRing.readLatestInto(state.iqAnalysisI, state.iqAnalysisQ, state.iqAnalysisI.length);
    const rfSpectrum = state.iqAnalyzer.analyzeIq(iq.i, iq.q);
    if (rfSpectrum.length) {
      updateRfRawDbmRangeFromSpectrum(rfSpectrum);
      state.lastRfSpectrum = applyRfAveraging(rfSpectrum);
      invalidateRfSpectrumScale();
      state.rfFrames++;
    }
  } else if (rfAnalysisDue && state.activeRfMode !== "Display") {
    resetRfAveragingState();
  }

  const minDb = state.activeDisplayMinDbm;
  const maxDb = state.activeDisplayMaxDbm;
  const renderRfSpectrum = getRenderableRfSpectrum(minDb, maxDb);
  if (shouldDrawRf) {
    const rfGeometryReady = isRfOverlayGeometryReady();
    const currentRfOverlay = rfGeometryReady ? rfOverlay(0) : null;
    const splitRfOverlay = rfGeometryReady ? rfOverlay(1) : null;
    const renderRfOverlay = currentRfOverlay || (rfGeometryReady && state.activeRfMode !== "Display" ? placeholderRfOverlay(0) : null);
    const panelRfOverlay = currentRfOverlay;
    if (!isRfSpectrumPlotHidden()) {
      drawSpectrum(el.rfCanvas, renderRfSpectrum, minDb, maxDb, state.activeRfMode !== "Display", renderRfOverlay, {
        startHz: renderRfOverlay ? renderRfOverlay.startOffsetHz : 0,
        spanHz: renderRfOverlay ? renderRfOverlay.span : intValue(el.iqRate, 96000),
        centerFrequencyHz: renderRfOverlay ? renderRfOverlay.centerFrequencyHz : intValue(el.frequency, 7100000),
        labelMode: "rf",
        hasNoiseFloorDbm: state.hasNoiseFloorDbm,
        noiseFloorDbm: state.noiseFloorDbm,
        noiseFloorInvalid: state.noiseFloorInvalid,
        rfDbmHoverMode: state.rfDbmDragMode || state.rfDbmHoverMode,
        spectrumHidden: false,
        separateFrequencyBar: true
      });
    } else {
      clearCanvasNow(el.rfCanvas);
    }
    if (renderRfOverlay) drawRfFrequencyCanvas(renderRfOverlay);
    else clearCanvasNow(el.rfFrequencyCanvas);
    presentRfWaterfallBuffer();
    updateRfOverlayPanel(panelRfOverlay, 0);
    updateRfOverlayPanel(splitRfOverlay, 1);
    layoutRfOverlayPanels(panelRfOverlay, splitRfOverlay);
    drawRfWaterfallOverlayCanvas(renderRfOverlay);
  }

  if (meterVisible) drawSideMeter();

  if (readoutsDue) {
    state.lastReadoutRenderAt = now;
    updateAudioReadouts();
    updateRfReadouts();
  }
  applyPermissionRestrictionsOnly();
}
