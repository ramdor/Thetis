/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

"use strict";

function handleDisplayFrame(frame) {
  state.lastDisplayLeft = frame.hzLeft;
  state.lastDisplaySpan = frame.hzSpan;
  state.lastDisplayFrame = frame;
  const minDb = state.activeDisplayMinDbm;
  const maxDb = state.activeDisplayMaxDbm;
  const rfSpectrum = decodeDisplaySpectrum(frame, minDb, maxDb);
  if (rfSpectrum.length) {
    updateRfRawDbmRangeFromSpectrum(rfSpectrum);
    state.holdRfSpectrumUntilNextDisplayFrame = false;
    state.lastRfSpectrum = rfSpectrum;
    state.lastRfSpectrumScaleMinDbm = minDb;
    state.lastRfSpectrumScaleMaxDbm = maxDb;
    state.hasLastRfSpectrumScale = true;
    if (state.activeRfMode === "Display" && shouldAddRfWaterfallLine()) {
      drawRfWaterfallLine(rfSpectrum, minDb, maxDb);
    }
  }
  state.rfFrames++;
  scheduleRender(RENDER_DIRTY_RF);
}

function getRenderableRfSpectrum(minDb, maxDb) {
  if (state.activeRfMode === "Display" && state.holdRfSpectrumUntilNextDisplayFrame) return null;
  return state.lastRfSpectrum;
}

function getSelectedRfWaterfallFramesPerLine() {
  return clamp(intValue(el.rfWaterfallFramesPerLine, 2), 1, 9999);
}

function shouldAddRfWaterfallLine() {
  const framesPerLine = getSelectedRfWaterfallFramesPerLine();
  if (framesPerLine <= 1) {
    state.rfWaterfallFrameCounter = 0;
    return true;
  }
  state.rfWaterfallFrameCounter++;
  if (state.rfWaterfallFrameCounter < framesPerLine) {
    return false;
  }
  state.rfWaterfallFrameCounter = 0;
  return true;
}

function decodeDisplaySpectrum(frame, minDbm, maxDbm) {
  if (!frame || !frame.byteSamples || frame.byteSamples.length === 0) return new Float32Array(0);
  const quantizationBits = clamp(frame.quantizationBits || 8, 6, 8);
  const maxValue = (1 << quantizationBits) - 1;
  const inRangeLevels = Math.max(1, maxValue - 2);
  const span = maxDbm - minDbm;
  const bucketSpan = span / inRangeLevels;
  if (!state.displaySpectrumBuffer || state.displaySpectrumBuffer.length !== frame.byteSamples.length) {
    state.displaySpectrumBuffer = new Float32Array(frame.byteSamples.length);
  }
  const spectrum = state.displaySpectrumBuffer;
  for (let i = 0; i < frame.byteSamples.length; i++) {
    const value = frame.byteSamples[i];
    if (value === 0) spectrum[i] = minDbm - bucketSpan;
    else if (value >= maxValue) spectrum[i] = maxDbm + bucketSpan;
    else spectrum[i] = minDbm + ((value - 1) / inRangeLevels) * span;
  }
  return spectrum;
}



function handleDecodedAudio(samples, sampleRate, channels = 1) {
  if (!samples || samples.length === 0) return;
  const safeChannels = Math.max(1, channels || 1);
  if (sampleRate > 0) state.lastAudioRate = sampleRate;
  if (isAudioSpectrumVisible()) {
    state.audioRing.write(mixToMono(samples, safeChannels));
    scheduleRender(RENDER_DIRTY_AUDIO);
  } else {
    scheduleReadoutRender(false);
  }
  if (el.playAudio.checked) state.audioOut.enqueue(scaleBrowserSamples(samples, browserOutputGain()), sampleRate, safeChannels);
}

function handleOpusFrame(frame) {
  if (!state.opusDecoder || !frame.byteSamples || frame.byteSamples.length === 0) return;
  state.opusFrames++;
  state.opusLastPacketBytes = frame.byteSamples.length;
  state.opusMinPacketBytes = state.opusMinPacketBytes ? Math.min(state.opusMinPacketBytes, frame.byteSamples.length) : frame.byteSamples.length;
  state.opusMaxPacketBytes = Math.max(state.opusMaxPacketBytes, frame.byteSamples.length);
  state.opusLastSampleRate = frame.sampleRate;
  state.opusLastChannels = frame.channels;
  state.opusDecoderStatus = "packet received";
  if (!state.opusLoggedReceive) {
    log(`Opus frame received (${frame.sampleRate} Hz, ${frame.channels} ch, ${frame.byteSamples.length} bytes).`);
    state.opusLoggedReceive = true;
  }
  const samplesPerChannel = frame.channels > 0 ? Math.max(0, Math.floor(frame.length / frame.channels)) : frame.length;
  state.opusDecoder.decode(frame.byteSamples, frame.sampleRate, frame.channels, samplesPerChannel)
    .catch((error) => {
      state.opusDecoder.reportFailure(error);
    });
}


async function ensureTxMicCapture(reason = "tx") {
  if (state.receiveOnly || !state.authenticated || !canUseTxAudio() || !state.socket || state.socket.readyState !== WebSocket.OPEN) return false;
  if (state.txAudioStarting) return state.txAudioStarting;
  if (!el.useMic || !el.useMic.checked) {
    if (reason === "ptt") log("Enable Use mic in browser before starting TX.");
    return false;
  }
  const settings = getAudioSettingsLikeCSharp();
  state.txAudioSettings = settings;
  const capture = state.txAudioCapture || new BrowserTxAudioCapture();
  state.txAudioCapture = capture;
  const isCurrent = () => state.txAudioCapture === capture;
  const starting = (async () => {
    try {
      if (capture.isActive()) {
        await capture.ensureRunning();
        return isCurrent() && capture.isActive();
      }
      await capture.start(settings.sampleRate || 48000, isCurrent);
      if (!isCurrent() || !capture.isActive()) return false;
      if (reason !== "connect") resetTxAudioCounters();
      if (!state.txAudioLoggedStart) {
        log(`TX microphone capture ready (${capture.sampleRate} Hz, ${capture.mode}).`);
        state.txAudioLoggedStart = true;
      }
      return true;
    } catch (error) {
      if (!isCurrent()) return false;
      const message = error && error.name === "NotAllowedError" ? "microphone permission denied" : error && error.message ? error.message : String(error || "microphone unavailable");
      state.txAudioLastError = message;
      log(`TX microphone unavailable: ${message}`);
      stopTxAudioCapture();
      return false;
    }
  })();
  state.txAudioStarting = starting;
  updateBrowserTxControls(); // MW0LGE(ai)
  try {
    return await starting;
  } finally {
    if (state.txAudioStarting === starting) state.txAudioStarting = null;
    updateBrowserTxControls(); // MW0LGE(ai)
  }
}
