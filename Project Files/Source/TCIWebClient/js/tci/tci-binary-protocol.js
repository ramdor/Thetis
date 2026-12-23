/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

"use strict";

function handleBinary(buffer) {
  const bytes = new Uint8Array(buffer);
  const displayPacket = parseDisplayPacket(bytes);
  if (displayPacket) {
    if (!state.rfActive || state.activeRfMode !== "Display") return;
    if (displayPacket.receiver !== receiver()) return;
    if (displayPacket.kind !== 0 && !state.displayDecoder.hasState(displayPacket.receiver)) return;
    const displayFrame = state.displayDecoder.decode(displayPacket);
    if (displayFrame) {
      handleDisplayFrame(displayFrame);
    } else {
      state.displayDecodeDrops++;
      noteLinkQualityEvent("display");
      logDiagnostic(
        "display-decode-drop",
        `Display err decode #${state.displayDecodeDrops}; kind ${displayPacket.kind}, ${displayPacket.payload ? displayPacket.payload.length : 0} B`
      );
    }
    return;
  }
  if (bytes.length >= 3 && bytes[0] === 84 && bytes[1] === 68 && bytes[2] === 1) {
    state.displayInvalidPackets++;
    noteLinkQualityEvent("display");
    logDiagnostic("display-invalid", `Display err packet #${state.displayInvalidPackets}; ${bytes.length} B`);
    return;
  }

  const frame = parseAudioFrame(buffer);
  if (!frame) return;
  if (frame.invalid) {
    if (isAudioTransitionGraceActive()) return;
    state.audioInvalidPackets++;
    noteLinkQualityEvent("audio");
    logDiagnostic("audio-invalid", `Audio err packet #${state.audioInvalidPackets}; ${frame.reason || "invalid"}, ${buffer.byteLength || 0} B`);
    return;
  }
  if (frame.receiver !== receiver()) {
    if (frame.streamType === TX_CHRONO_STREAM_TYPE) handleTxChronoFrame(frame);
    return;
  }
  if (frame.streamType === 1 && (el.codec.value === "off" || !canUsePermission("listen_rx_audio"))) return;
  const now = performance.now();
  if (shouldIgnoreAudioFrameDuringReconfigure(frame, now)) return;
  state.audioFrames++;
  state.audioLastStreamType = frame.streamType;
  state.audioLastFormat = frame.format;
  state.audioLastLength = frame.length;
  state.audioLastPayloadBytes = Math.max(0, buffer.byteLength - 64);
  state.audioLastFrameAt = now;
  if (frame.streamType === 1 && !shouldSuppressAudioGapDetection(frame)) noteAudioPacketTiming(frame, now);
  else if (frame.streamType === 1) state.audioLastPacketAt = now;

  if (frame.streamType === 0) {
    if (!state.rfActive || state.activeRfMode !== "IQ") return;
    state.iqRing.writeInterleaved(frame.rawSamples, frame.channels);
    state.lastIqRate = frame.sampleRate;
    scheduleRender(RENDER_DIRTY_RF);
  } else if (frame.streamType === 1) {
    state.audioRxFrames++;
    state.audioBytes += buffer.byteLength;
    if (frame.format !== 10) state.lastAudioRate = frame.sampleRate;
    if (frame.format === 10) {
      handleOpusFrame(frame);
    } else {
      handleDecodedAudio(frame.rawSamples && frame.rawSamples.length ? frame.rawSamples : frame.samples, frame.sampleRate, frame.channels);
    }
  } else if (frame.streamType === TX_CHRONO_STREAM_TYPE) {
    handleTxChronoFrame(frame);
  }
}

function invalidAudioFrame(reason, receiver = -1, sampleRate = 0, format = -1, length = 0, streamType = -1, channels = 0) {
  return { invalid: true, reason, receiver, sampleRate, format, length, streamType, channels, samples: new Float32Array(0), rawSamples: new Float32Array(0), byteSamples: new Uint8Array(0), reservedBytes: new Uint8Array(0) };
}

function parseAudioFrame(buffer) {
  if (!buffer || buffer.byteLength < 64) return null;
  const view = new DataView(buffer);
  const receiver = view.getUint32(0, true);
  const sampleRate = view.getUint32(4, true);
  const format = view.getUint32(8, true);
  const length = view.getUint32(20, true);
  const streamType = view.getUint32(24, true);
  const channels = view.getUint32(28, true);
  const payloadBytes = Math.max(0, buffer.byteLength - 64);
  const reservedBytes = new Uint8Array(32);
  reservedBytes.set(new Uint8Array(buffer, 32, 32));
  if (!length || !channels) return invalidAudioFrame("empty length or channels", receiver, sampleRate, format, length, streamType, channels);

  if (streamType === TX_CHRONO_STREAM_TYPE) {
    const payload = new Uint8Array(buffer, 64);
    return { receiver, sampleRate, format, length, streamType, channels, samples: new Float32Array(0), rawSamples: new Float32Array(0), byteSamples: payload, reservedBytes };
  }

  if (format === 10) {
    if (payloadBytes <= 0) return invalidAudioFrame("empty opus payload", receiver, sampleRate, format, length, streamType, channels);
    const payload = new Uint8Array(buffer, 64);
    return { receiver, sampleRate, format, length, streamType, channels, samples: new Float32Array(0), rawSamples: new Float32Array(0), byteSamples: payload, reservedBytes };
  }

  const sampleSize = format === 0 ? 2 : format === 1 ? 3 : format === 2 || format === 3 ? 4 : 0;
  if (!sampleSize) return invalidAudioFrame(`unsupported format ${format}`, receiver, sampleRate, format, length, streamType, channels);
  const expectedPayloadBytes = length * sampleSize;
  if (payloadBytes !== expectedPayloadBytes) {
    return invalidAudioFrame(`payload ${payloadBytes} B expected ${expectedPayloadBytes} B`, receiver, sampleRate, format, length, streamType, channels);
  }
  const frameCount = Math.floor(length / channels);
  if (frameCount <= 0 || frameCount * channels !== length) return invalidAudioFrame("length not divisible by channels", receiver, sampleRate, format, length, streamType, channels);
  const rawSamples = new Float32Array(length);
  for (let index = 0; index < rawSamples.length; index++) {
    rawSamples[index] = readSample(view, 64 + index * sampleSize, format);
  }
  return { receiver, sampleRate, format, length, streamType, channels, samples: new Float32Array(0), rawSamples, byteSamples: new Uint8Array(0), reservedBytes };
}

function readSample(view, offset, format) {
  if (format === 0) return view.getInt16(offset, true) / 32768;
  if (format === 1) {
    let raw = view.getUint8(offset) | (view.getUint8(offset + 1) << 8) | (view.getUint8(offset + 2) << 16);
    if (raw & 0x00800000) raw |= 0xff000000;
    return raw / 8388608;
  }
  if (format === 2) return view.getInt32(offset, true) / 2147483648;
  if (format === 3) return view.getFloat32(offset, true);
  return 0;
}

function parseDisplayPacket(bytes) {
  if (bytes.length < 5 || bytes[0] !== 84 || bytes[1] !== 68 || bytes[2] !== 1) return null;
  const kind = bytes[3];
  const receiver = bytes[4];
  let headerSize = 5;
  const packet = { kind, receiver, hzLeft: 0, hzSpan: 0, channels: 1, length: 0, quantizationBits: 0, deltaBits: 0, blockSize: 0, payload: null };
  const view = new DataView(bytes.buffer, bytes.byteOffset, bytes.byteLength);
  if (kind === 0) {
    if (bytes.length < 18) return null;
    headerSize = 18;
    packet.quantizationBits = bytes[5];
    packet.hzLeft = view.getInt32(6, true);
    packet.hzSpan = view.getInt32(10, true);
    packet.length = view.getUint32(14, true);
    if (packet.length <= 0 || packet.quantizationBits < 6 || packet.quantizationBits > 8) return null;
  } else if (kind === 1) {
    if (bytes.length < 6) return null;
    headerSize = 6;
    packet.deltaBits = bytes[5];
    if (packet.deltaBits < 2 || packet.deltaBits > 7) return null;
  } else if (kind === 2) {
    if (bytes.length < 6) return null;
    headerSize = 6;
    packet.blockSize = bytes[5];
    if (packet.blockSize <= 0) return null;
  } else if (kind !== 3) {
    return null;
  }
  if (kind === 3 && bytes.length !== headerSize) return null;
  packet.payload = bytes.subarray(headerSize);
  return packet;
}

function unpackRawFrame(payload, pixelCount, quantizationBits) {
  const bits = clamp(quantizationBits, 6, 8);
  if (bits >= 8) {
    if (payload.length !== pixelCount) return null;
    const frame = new Uint8Array(pixelCount);
    frame.set(payload);
    return frame;
  }
  const expected = Math.ceil(pixelCount * bits / 8);
  if (payload.length !== expected) return null;
  const frame = new Uint8Array(pixelCount);
  let bitOffset = 0;
  for (let i = 0; i < pixelCount; i++) {
    let packed = 0;
    for (let b = 0; b < bits; b++) {
      const byteIndex = bitOffset >> 3;
      const bitInByte = 7 - (bitOffset & 7);
      packed = (packed << 1) | ((payload[byteIndex] >> bitInByte) & 1);
      bitOffset++;
    }
    frame[i] = packed;
  }
  return frame;
}

function decodeDeltaBlock(source, sourceOffset, previous, current, start, count, bits, maxValue) {
  const bias = (1 << (bits - 1)) - 1;
  let bitOffset = 0;
  for (let i = 0; i < count; i++) {
    let packed = 0;
    for (let b = 0; b < bits; b++) {
      const byteIndex = sourceOffset + (bitOffset >> 3);
      const bitInByte = 7 - (bitOffset & 7);
      packed = (packed << 1) | ((source[byteIndex] >> bitInByte) & 1);
      bitOffset++;
    }
    const frameIndex = start + i;
    current[frameIndex] = clamp(previous[frameIndex] + packed - bias, 0, maxValue);
  }
}

