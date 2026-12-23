/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

"use strict";

function resetOpusDiagnostics() {
  state.opusFrames = 0;
  state.opusDecodedBlocks = 0;
  state.opusDecodedSamples = 0;
  state.opusLastPacketBytes = 0;
  state.opusMinPacketBytes = 0;
  state.opusMaxPacketBytes = 0;
  state.opusLastSampleRate = 0;
  state.opusLastChannels = 0;
  state.opusLastError = "none";
  state.opusDecoderStatus = "reset";
  state.opusSupport = "unknown";
  state.audioFrames = 0;
  state.audioRxFrames = 0;
  state.audioLastStreamType = -1;
  state.audioLastFormat = -1;
  state.audioLastLength = 0;
  state.audioLastPayloadBytes = 0;
  state.audioLastFrameAt = 0;
  resetStreamDiagnostics("audio");
  state.opusLoggedReceive = false;
  state.opusLoggedDecode = false;
  if (state.opusDecoder) state.opusDecoder.reset();
  if (state.audioOut) state.audioOut.clear();
}

function sendOpusSettings(opus) {
  sendTciCommand("AUDIO_OPUS_APPLICATION", opus.application);
  sendTciCommand("AUDIO_OPUS_SIGNAL", opus.signal);
  sendTciCommand("AUDIO_OPUS_BANDWIDTH", opus.bandwidth);
  sendTciCommand("AUDIO_OPUS_BITRATE", opus.bitrate);
  sendTciCommand("AUDIO_OPUS_VBR", boolText(opus.vbr));
  sendTciCommand("AUDIO_OPUS_CVBR", boolText(opus.cvbr));
  sendTciCommand("AUDIO_OPUS_COMPLEXITY", opus.complexity);
  sendTciCommand("AUDIO_OPUS_FEC", boolText(opus.fec));
  sendTciCommand("AUDIO_OPUS_DTX", boolText(opus.dtx));
  sendTciCommand("AUDIO_OPUS_PACKET_LOSS", opus.packetLoss);
  sendTciCommand("AUDIO_OPUS_FRAME_MS", opus.frameMs.toFixed(1));
}

function clearCanvasNow(canvas) {
  if (!canvas) return;
  const ctx = getCanvasContext(canvas);
  if (!ctx) return;
  ctx.clearRect(0, 0, canvas.width || 0, canvas.height || 0);
  canvas._waterfallInitialized = false;
}

function clearRfWaterfallBuffer() {
  state.rfWaterfallBuffer = null;
  state.rfWaterfallBufferInitialized = false;
  state.rfWaterfallTopRow = 0;
  state.rfWaterfallLineCount = 0;
  if (el.rfWaterfall) el.rfWaterfall._waterfallInitialized = false;
}

function clearRfStreamVisuals() {
  state.displayDecoder.clear(receiver());
  state.lastRfSpectrum = new Float32Array(0);
  invalidateRfSpectrumScale();
  resetRfRawDbmRange();
  resetRfAveragingState();
  state.lastDisplayFrame = null;
  state.lastIqRate = 0;
  state.lastDisplaySpan = 0;
  state.lastDisplayLeft = 0;
  resetStreamDiagnostics("display");
  state.rfFrames = 0;
  state.rfFps = 0;
  state.rfWaterfallScaleFps = 0;
  state.rfWaterfallFrameCounter = 0;
  resetRfAveragingState();
  clearCanvasNow(el.rfCanvas);
  clearCanvasNow(el.rfFrequencyCanvas);
  clearRfWaterfallBuffer();
  clearCanvasNow(el.rfWaterfall);
  clearCanvasNow(el.rfWaterfallOverlay);
  scheduleRender();
}

function startRf() {
  if (!canUsePermission("view_spectrum")) return;
  persistSettings();
  syncRfControlsToCSharp();
  const rx = receiver();
  const requestedMode = el.rfMode.value;
  stopRf(false);
  state.displayDecoder.clear(rx);
  state.rfActive = false;
  state.activeRfMode = requestedMode;
  state.rfWaterfallFrameCounter = 0;
  clearRfWaterfallBuffer();
  clearRfStreamVisuals();
  if (requestedMode === "Off") {
    setStream(el.codec.value !== "off" ? "Audio only" : "Stopped");
    updateRfTitle();
    return;
  }
  state.rfActive = true;
  if (requestedMode === "Display") {
    if (canUsePermission("change_display")) applyDbmRangeForActiveBandLocally(true);
    else applyDisplayDbmRangeFromServerOrLocal(DEFAULT_DISPLAY_MIN_DBM, DEFAULT_DISPLAY_MAX_DBM);
    const minDbm = state.activeDisplayMinDbm;
    const maxDbm = state.activeDisplayMaxDbm;
    sendTciCommand("DISPLAY_START", [
      rx,
      intValue(el.displayPixels, 512),
      intValue(el.displayRate, 30),
      intValue(el.displayFft, 65536),
      intValue(el.displayWindow, 2),
      intValue(el.displayDetector, 0),
      intValue(el.displayAverage, 3),
      displayTimingValue(el.displayAvgTime).toFixed(1),
      boolText(el.displayOneHz.checked),
      minDbm.toFixed(1),
      maxDbm.toFixed(1)
    ]);
    if (canUsePermission("change_display")) {
      sendTciCommand("DISPLAY_DELTA_MODE", [rx, boolText(el.displayDelta.checked)]);
      sendTciCommand("DISPLAY_BLOCK_DELTA_MODE", [rx, boolText(el.displayDelta.checked && el.displayBlockDelta.checked)]);
      sendTciCommand("DISPLAY_ACCURACY_MODE", [rx, clamp(intValue(el.displayAccuracy, 2), 0, 5)]);
      sendTciCommand("DISPLAY_ADAPTIVE_BLOCKS", [rx, boolText(el.displayAdaptive.checked)]);
      sendTciCommand("DISPLAY_KEYFRAME_INTERVAL", [rx, displayTimingValue(el.displayKeyframe)]);
      sendTciCommand("DISPLAY_QUANT_BITS", [rx, clamp(intValue(el.quantBits, 7), 6, 8)]);
    }
    setStream("Display RF");
  } else if (requestedMode === "IQ") {
    clearDisplayFrameState();
    state.lastDisplayFrame = null;
    state.lastDisplaySpan = 0;
    state.lastDisplayLeft = 0;
    if (canUsePermission("change_display")) sendTciCommand("IQ_SAMPLERATE", intValue(el.iqRate, 96000));
    sendTciCommand("IQ_START", rx);
    setStream("IQ RF");
  }
  updateRfTitle();
}

function stopRf(markInactive = true) {
  const rx = receiver();
  const mode = state.activeRfMode || el.rfMode.value;
  if (state.rfActive) {
    if (mode === "Display") sendTciCommand("DISPLAY_STOP", rx);
    else if (mode === "IQ") sendTciCommand("IQ_STOP", rx);
  }
  if (markInactive) {
    state.rfActive = false;
    state.activeRfMode = "Off";
    clearRfStreamVisuals();
    setStream(el.codec.value !== "off" ? "Audio only" : "Stopped");
    updateRfTitle();
    syncRfControlsToCSharp();
  }
}




















































function clearReceiverState() {
  state.lastIqRate = 0;
  state.lastDisplaySpan = 0;
  state.lastDisplayLeft = 0;
  state.centreHz = 0;
  state.tunedHz = 0;
  state.txFrequencyHz = 0;
  state.rx2CentreHz = 0;
  state.rx2TunedHz = 0;
  state.hasRx2DdsFrequency = false;
  state.hasRx2VfoFrequency = false;
  state.hasRx2IfOffset = false;
  state.txReceiverIndex = 0;
  state.txChannelIndex = 0;
  state.txOnVfoB = false;
  state.hasTxRouting = false;
  clearRfFilterDragOverride();
  state.rx2Enabled = false;
  state.hasDdsFrequency = false;
  state.hasVfoFrequency = false;
  state.hasIfOffset = false;
  state.serverDdsHz = 0;
  state.serverVfoHz = 0;
  state.serverVfoByChannel = [0, 0];
  state.hasServerDdsFrequency = false;
  state.hasServerVfoFrequency = false;
  state.hasServerIfOffset = false;
  state.hasServerVfoByChannel = [false, false];
  state.hasServerIfOffsetByChannel = [false, false];
  clearFrequencyDragOverride();
  state.hasTxFrequency = false;
  state.isCtunEnabled = false;
  state.hasCtunState = false;
  state.cwPitchHz = RF_CW_VISUAL_SHIFT_HZ;
  state.txActive = false;
  state.txEnabled = false;
  state.txSourceRequested = false;
  state.previousTxReceiver = -1;
  state.txInhibitedReceiver = -1;
  state.rx2AwaitingTxEnable = false;
  state.displayDuplex = false;
  state.monEnabled = false;
  state.pureSignalAutoEnabled = false;
  state.deviceName = "";
  state.radioModelMaxPowerWatts = DEFAULT_TX_POWER_MAX_WATTS;
  state.hasTxSensors = false;
  state.txSensorsMicDbm = 0;
  state.txSensorsRmsWatts = 0;
  state.txSensorsPeakWatts = 0;
  state.txSensorsSwr = 0;
  state.txSensorsLastAt = 0;
  state.txDrive = 0;
  state.hasTxDrive = false;
  state.txTuneDrive = 0;
  state.hasTxTuneDrive = false;
  state.txPowerSmoothedWatts = 0;
  state.txPowerSmoothingInitialized = false;
  state.txPowerSmoothingLastAt = 0;
  state.currentModulation = "";
  state.activeBandDbmKey = "";
  state.overlayStateKey = "";
  state.overlayStateKeyB = "";
  state.overlayModeOptionsKey = "";
  state.overlayModeOptionsKeyB = "";
  state.overlayDspOptionsKey = "";
  state.overlayDspOptionsKeyB = "";
  state.overlayStepOptionsKey = "";
  state.overlayStepOptionsKeyB = "";
  state.overlayBandOptionsKey = "";
  state.overlayBandOptionsKeyB = "";
  state.overlayAgcOptionsKey = "";
  state.overlayAgcOptionsKeyB = "";
  state.overlayAudioOptionsKey = "";
  state.overlayAudioOptionsKeyB = "";
  state.overlayFrequencyEditChannel = -1;
  state.rfOverlayStacked = false;
  state.rfOverlayStackedASide = "left";
  state.rfOverlayStackedBSide = "right";
  state.vfoByChannel = [0, 0];
  state.hasVfoByChannel = [false, false];
  state.splitEnabled = false;
  state.ritEnabled = false;
  state.xitEnabled = false;
  state.ritOffsetHz = 0;
  state.xitOffsetHz = 0;
  state.vfoLocked = false;
  state.tuneEnabled = false;
  state.twoToneEnabled = false;
  state.nbEnabled = false;
  state.nrEnabled = false;
  state.nrMode = 0;
  state.snbEnabled = false;
  state.anfEnabled = false;
  state.apfEnabled = false;
  state.binEnabled = false;
  state.agcMode = "";
  state.agcGain = 0;
  state.agcAuto = false;
  state.localControlHoldoffs = {};
  state.hasSignalDbm = false;
  state.signalDbm = -200;
  state.avgSignalDbm = -200;
  state.peakSignalDbm = -200;
  resetSmeterBarSmoothing();
  state.rfDragVfoPointerOffsetHz = 0;
  state.displayZoomSlider = 0;
  state.displayPanSlider = 0.5;
  state.activeDisplayMinDbm = DEFAULT_DISPLAY_MIN_DBM;
  state.activeDisplayMaxDbm = DEFAULT_DISPLAY_MAX_DBM;
  clearZoomCentreFrequency();
  state.ignoreDisplayZoomFrequencyUntilAt = 0;
  state.hasNoiseFloorDbm = false;
  state.noiseFloorDbm = 0;
  state.noiseFloorInvalid = false;
  state.hasFilterBand = false;
  state.rfWaterfallFrameCounter = 0;
  state.lastRfSpectrum = new Float32Array(0);
  invalidateRfSpectrumScale();
  resetRfAveragingState();
  state.lastDisplayFrame = null;
  clearRfWaterfallBuffer();
  updateRadioControlButtons();
  updateRfTitle();
  refreshFilterPresetControls();
}
