/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

"use strict";

function sendAudioReconfigureCommands(settings) {
  sendTciCommand("AUDIO_RECONFIGURE_BEGIN");
  sendTciCommand("AUDIO_CODEC", settings.codec);
  sendTciCommand("AUDIO_STREAM_SAMPLE_TYPE", settings.codec === "opus" ? "opus" : "float32");
  if (settings.codec !== "off") {
    sendTciCommand("AUDIO_SAMPLERATE", settings.sampleRate);
    sendTciCommand("AUDIO_STREAM_CHANNELS", settings.channels);
    if (settings.codec === "opus") sendOpusSettings(settings.opus);
    sendTciCommand("AUDIO_STREAM_SAMPLES", settings.packetSamples);
    sendTciCommand("TX_STREAM_AUDIO_BUFFERING", TX_AUDIO_BUFFERING_MS);
  }
  sendTciCommand("AUDIO_RECONFIGURE_END");
}

function restartAudioLikeCSharp() {
  const rx = receiver();
  const settings = getAudioSettingsLikeCSharp();
  resetOpusDiagnostics();
  beginAudioReconfigure(settings, true);
  sendTciCommand("AUDIO_STOP", rx);
  sendAudioReconfigureCommands(settings);
  if (settings.codec !== "off") {
    state.audioRing = new RingBuffer(262144);
    state.opusDecoderStatus = settings.codec === "opus" ? "waiting packets" : "pcm active";
    sendTciCommand("AUDIO_START", rx);
  }
}

const txAudioSettingNodes = new Set();
const audioRestartSettingNodes = new Set();
const opusSettingCommands = new Map();

function initialiseAudioSettingMaps() {
  [
    el.codec,
    el.audioRate,
    el.audioChannels,
    el.packetSamples,
    el.opusApplication,
    el.opusSignal,
    el.opusBandwidth,
    el.opusBitrate,
    el.opusVbr,
    el.opusCvbr,
    el.opusComplexity,
    el.opusFec,
    el.opusDtx,
    el.opusPacketLoss,
    el.opusFrameMs
  ].forEach((node) => txAudioSettingNodes.add(node));
  [el.audioRate, el.audioChannels, el.packetSamples, el.opusFrameMs].forEach((node) => audioRestartSettingNodes.add(node));
  opusSettingCommands.set(el.opusApplication, (settings) => ["AUDIO_OPUS_APPLICATION", settings.opus.application]);
  opusSettingCommands.set(el.opusSignal, (settings) => ["AUDIO_OPUS_SIGNAL", settings.opus.signal]);
  opusSettingCommands.set(el.opusBandwidth, (settings) => ["AUDIO_OPUS_BANDWIDTH", settings.opus.bandwidth]);
  opusSettingCommands.set(el.opusBitrate, (settings) => ["AUDIO_OPUS_BITRATE", settings.opus.bitrate]);
  opusSettingCommands.set(el.opusVbr, (settings) => ["AUDIO_OPUS_VBR", boolText(settings.opus.vbr)]);
  opusSettingCommands.set(el.opusCvbr, (settings) => ["AUDIO_OPUS_CVBR", boolText(settings.opus.cvbr)]);
  opusSettingCommands.set(el.opusComplexity, (settings) => ["AUDIO_OPUS_COMPLEXITY", settings.opus.complexity]);
  opusSettingCommands.set(el.opusFec, (settings) => ["AUDIO_OPUS_FEC", boolText(settings.opus.fec)]);
  opusSettingCommands.set(el.opusDtx, (settings) => ["AUDIO_OPUS_DTX", boolText(settings.opus.dtx)]);
  opusSettingCommands.set(el.opusPacketLoss, (settings) => ["AUDIO_OPUS_PACKET_LOSS", settings.opus.packetLoss]);
}

function resetTxAudioAfterSettingChange(settings) {
  state.txAudioSettings = settings;
  clearTxAudioReconfigureWait();
  if (state.txAudioCapture) state.txAudioCapture.clear();
  if (state.txOpusEncoder) state.txOpusEncoder.reset();
  if (state.txActive && settings.codec !== "off") beginTxAudioReconfigure(settings);
}

function stopAudioForDisabledCodec(rx) {
  if (state.txRequest && state.txRequest.command === "TRX") abortTxAudio("TX stopped because audio codec was turned off");
  resetOpusDiagnostics();
  if (state.audioOut) state.audioOut.clear();
  state.audioRing = new RingBuffer(262144);
  sendTciCommand("AUDIO_STOP", rx);
  state.lastAudioRate = 0;
}

function applyAudioSetting(node) {
  syncAudioControlsToCSharp();
  persistSettings();
  if (node === el.playAudio || node === el.audioAdaptiveResampling) {
    if (state.audioOut) state.audioOut.applySettings(true);
    return;
  }
  if (node === el.useMic) {
    handleUseMicChanged();
    return;
  }
  if (!state.connected || !state.socket || state.socket.readyState !== WebSocket.OPEN) return;
  const rx = receiver();
  const settings = getAudioSettingsLikeCSharp();
  if (txAudioSettingNodes.has(node)) disarmBrowserVox(); // MW0LGE(ai)
  if (txAudioSettingNodes.has(node)) resetTxAudioAfterSettingChange(settings);
  updateBrowserTxControls(); // MW0LGE(ai)
  if (node === el.codec) {
    if (settings.codec === "off") stopAudioForDisabledCodec(rx);
    else restartAudioLikeCSharp();
    return;
  }
  if (settings.codec === "off") return;
  if (audioRestartSettingNodes.has(node)) {
    beginAudioReconfigure(settings, true);
    sendAudioReconfigureCommands(settings);
    state.audioRing = new RingBuffer(262144);
    return;
  }
  if (settings.codec !== "opus") return;
  const commandBuilder = opusSettingCommands.get(node);
  if (!commandBuilder) return;
  beginAudioReconfigure(settings, false);
  sendTciCommand(...commandBuilder(settings));
}

const displaySettingCommands = new Map();

function initialiseDisplaySettingCommands() {
  displaySettingCommands.set(el.displayPixels, (rx) => [["DISPLAY_PIXELS", [rx, intValue(el.displayPixels, 512)]]]);
  displaySettingCommands.set(el.displayRate, (rx) => [["DISPLAY_FRAMERATE", [rx, intValue(el.displayRate, 30)]]]);
  displaySettingCommands.set(el.displayFft, (rx) => [["DISPLAY_FFTSIZE", [rx, intValue(el.displayFft, 65536)]]]);
  displaySettingCommands.set(el.displayWindow, (rx) => [["DISPLAY_WINDOW", [rx, intValue(el.displayWindow, 2)]]]);
  displaySettingCommands.set(el.displayDetector, (rx) => [["DISPLAY_DETECTOR", [rx, intValue(el.displayDetector, 0)]]]);
  displaySettingCommands.set(el.displayAverage, (rx) => [["DISPLAY_AVERAGING", [rx, intValue(el.displayAverage, 3)]]]);
  displaySettingCommands.set(el.displayAvgTime, (rx) => [["DISPLAY_AVERAGE_TIME", [rx, displayTimingValue(el.displayAvgTime).toFixed(1)]]]);
  displaySettingCommands.set(el.displayOneHz, (rx) => [["DISPLAY_ONE_HZ", [rx, boolText(el.displayOneHz.checked)]]]);
  displaySettingCommands.set(el.displayDelta, (rx) => [
    ["DISPLAY_DELTA_MODE", [rx, boolText(el.displayDelta.checked)]],
    ["DISPLAY_BLOCK_DELTA_MODE", [rx, boolText(el.displayDelta.checked && el.displayBlockDelta.checked)]],
    ["DISPLAY_ADAPTIVE_BLOCKS", [rx, boolText(el.displayDelta.checked && el.displayBlockDelta.checked && el.displayAdaptive.checked)]]
  ]);
  displaySettingCommands.set(el.displayBlockDelta, (rx) => [
    ["DISPLAY_BLOCK_DELTA_MODE", [rx, boolText(el.displayDelta.checked && el.displayBlockDelta.checked)]],
    ["DISPLAY_ADAPTIVE_BLOCKS", [rx, boolText(el.displayDelta.checked && el.displayBlockDelta.checked && el.displayAdaptive.checked)]]
  ]);
  displaySettingCommands.set(el.displayAccuracy, (rx) => [["DISPLAY_ACCURACY_MODE", [rx, clamp(intValue(el.displayAccuracy, 2), 0, 5)]]]);
  displaySettingCommands.set(el.displayAdaptive, (rx) => [["DISPLAY_ADAPTIVE_BLOCKS", [rx, boolText(el.displayDelta.checked && el.displayBlockDelta.checked && el.displayAdaptive.checked)]]]);
  displaySettingCommands.set(el.displayKeyframe, (rx) => [["DISPLAY_KEYFRAME_INTERVAL", [rx, displayTimingValue(el.displayKeyframe)]]]);
  displaySettingCommands.set(el.quantBits, (rx) => [["DISPLAY_QUANT_BITS", [rx, clamp(intValue(el.quantBits, 7), 6, 8)]]]);
}

function sendDisplaySettingCommand(node) {
  if (node === el.displayMin || node === el.displayMax) {
    sendDisplayDbmRange(floatValue(el.displayMin, -115), floatValue(el.displayMax, -60), true);
    return;
  }
  const commandBuilder = displaySettingCommands.get(node);
  if (!commandBuilder) return;
  for (const command of commandBuilder(receiver())) sendTciCommand(command[0], command[1]);
}

function applyRfSetting(node) {
  if (!canUsePermission("change_display")) return;
  if (node === el.displayAvgTime || node === el.displayKeyframe) node.value = String(displayTimingValue(node));
  persistSettings();
  syncRfControlsToCSharp();
  if (node === el.rfWaterfallFramesPerLine) {
    state.rfWaterfallFrameCounter = 0;
    return;
  }
  if (node === el.rfAverage) {
    resetRfAveragingState();
    return;
  }
  if (!state.connected || !state.socket || state.socket.readyState !== WebSocket.OPEN) return;
  if (node === el.rfMode) {
    startRf();
    return;
  }
  if (el.rfMode.value === "Off") return;
  if (!state.rfActive) {
    startRf();
    return;
  }
  if (node === el.iqRate) {
    if (state.activeRfMode === "IQ") {
      resetRfAveragingState();
      state.iqRing = new ComplexRingBuffer(262144);
      state.lastRfSpectrum = new Float32Array(0);
      invalidateRfSpectrumScale();
      state.lastIqRate = 0;
      sendTciCommand("IQ_STOP", receiver());
      sendTciCommand("IQ_SAMPLERATE", intValue(el.iqRate, 96000));
      sendTciCommand("IQ_START", receiver());
    }
    return;
  }
  if (state.activeRfMode !== el.rfMode.value) {
    startRf();
    return;
  }
  if (state.activeRfMode === "Display") sendDisplaySettingCommand(node);
}
