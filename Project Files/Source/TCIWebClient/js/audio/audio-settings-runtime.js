/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

"use strict";

function getAudioSettingsLikeCSharp() {
  const codec = el.codec.value;
  if (codec === "off") {
    return { codec, sampleRate: 0, channels: 0, packetSamples: 0 };
  }
  const sampleRate = audioRateForCodec();
  const channels = intValue(el.audioChannels, 1);
  if (codec === "opus") {
    const frameMs = opusFrameMsValue();
    const bitrate = clamp(intValue(el.opusBitrate, 16000), 6000, 512000);
    el.opusBitrate.value = String(bitrate);
    return {
      codec,
      sampleRate,
      channels,
      packetSamples: opusPacketSamplesFor(sampleRate, frameMs),
      opus: {
        application: el.opusApplication.value,
        signal: el.opusSignal.value,
        bandwidth: el.opusBandwidth.value,
        bitrate,
        vbr: el.opusVbr.checked,
        cvbr: el.opusCvbr.checked,
        complexity: clamp(intValue(el.opusComplexity, 10), 0, 10),
        fec: el.opusFec.checked,
        dtx: el.opusDtx.checked,
        packetLoss: clamp(intValue(el.opusPacketLoss, 0), 0, 100),
        frameMs
      }
    };
  }
  return {
    codec,
    sampleRate,
    channels,
    packetSamples: intValue(el.packetSamples, 2880)
  };
}

function audioFormatForSettings(settings) {
  if (!settings || settings.codec === "off") return -1;
  return settings.codec === "opus" ? 10 : 3;
}

function beginAudioReconfigure(settings, clearOutput) {
  const safeSettings = settings || getAudioSettingsLikeCSharp();
  const channels = Math.max(1, safeSettings.channels || 1);
  state.audioReconfigureUntilAt = performance.now() + 1500;
  state.audioExpectedReceiver = receiver();
  state.audioExpectedFormat = audioFormatForSettings(safeSettings);
  state.audioExpectedSampleRate = safeSettings.sampleRate || 0;
  state.audioExpectedChannels = safeSettings.channels || 0;
  state.audioExpectedScalarLength = safeSettings.packetSamples > 0 ? safeSettings.packetSamples * channels : 0;
  state.audioLastPacketAt = 0;
  state.audioExpectedPacketMs = 0;
  if (clearOutput && state.audioOut) state.audioOut.clear();
  if (safeSettings.codec === "opus" && state.opusDecoder) state.opusDecoder.reset();
}

function clearAudioReconfigureWait() {
  state.audioReconfigureUntilAt = 0;
  state.audioExpectedReceiver = -1;
  state.audioExpectedFormat = -1;
  state.audioExpectedSampleRate = 0;
  state.audioExpectedChannels = 0;
  state.audioExpectedScalarLength = 0;
  state.audioLastPacketAt = 0;
  state.audioExpectedPacketMs = 0;
}

function beginTxAudioReconfigure(settings) {
  const safeSettings = settings || getAudioSettingsLikeCSharp();
  const channels = Math.max(1, safeSettings.channels || 1);
  state.txAudioReconfigureUntilAt = performance.now() + 1500;
  state.txAudioExpectedFormat = audioFormatForSettings(safeSettings);
  state.txAudioExpectedSampleRate = safeSettings.sampleRate || 0;
  state.txAudioExpectedChannels = safeSettings.channels || 0;
  state.txAudioExpectedScalarLength = safeSettings.packetSamples > 0 ? safeSettings.packetSamples * channels : 0;
  if (state.txAudioCapture) state.txAudioCapture.clear();
  if (state.txOpusEncoder) state.txOpusEncoder.reset();
}

function clearTxAudioReconfigureWait() {
  state.txAudioReconfigureUntilAt = 0;
  state.txAudioExpectedFormat = -1;
  state.txAudioExpectedSampleRate = 0;
  state.txAudioExpectedChannels = 0;
  state.txAudioExpectedScalarLength = 0;
}

function shouldIgnoreTxChronoFrameDuringReconfigure(frame) {
  if (!state.txAudioReconfigureUntilAt || !frame || frame.streamType !== TX_CHRONO_STREAM_TYPE) return false;
  const now = performance.now();
  if (now > state.txAudioReconfigureUntilAt) {
    clearTxAudioReconfigureWait();
    return false;
  }
  if (state.txAudioExpectedFormat >= 0 && frame.format !== state.txAudioExpectedFormat) return true;
  if (state.txAudioExpectedSampleRate > 0 && frame.sampleRate !== state.txAudioExpectedSampleRate) return true;
  if (state.txAudioExpectedChannels > 0 && frame.channels !== state.txAudioExpectedChannels) return true;
  if (state.txAudioExpectedScalarLength > 0 && frame.length !== state.txAudioExpectedScalarLength) return true;
  clearTxAudioReconfigureWait();
  return false;
}

function shouldIgnoreAudioFrameDuringReconfigure(frame, now) {
  if (!state.audioReconfigureUntilAt || !frame || frame.streamType !== 1) return false;
  if (now > state.audioReconfigureUntilAt) {
    clearAudioReconfigureWait();
    return false;
  }
  if (state.audioExpectedReceiver >= 0 && frame.receiver !== state.audioExpectedReceiver) return true;
  if (state.audioExpectedFormat >= 0 && frame.format !== state.audioExpectedFormat) return true;
  if (state.audioExpectedSampleRate > 0 && frame.sampleRate !== state.audioExpectedSampleRate) return true;
  if (state.audioExpectedChannels > 0 && frame.channels !== state.audioExpectedChannels) return true;
  if (state.audioExpectedScalarLength > 0 && frame.length !== state.audioExpectedScalarLength) return true;
  clearAudioReconfigureWait();
  return false;
}

function shouldSuppressAudioGapDetection(frame) {
  return frame && frame.streamType === 1 && frame.format === 10 && el.opusDtx && el.opusDtx.checked;
}
