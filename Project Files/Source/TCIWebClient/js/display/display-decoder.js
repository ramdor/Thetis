/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

class DisplayDecoder {
  constructor() {
    this.states = new Map();
  }

  clear(receiver) {
    if (receiver === undefined) {
      this.states.clear();
    } else {
      this.states.delete(receiver);
    }
  }


  hasState(receiver) {
    const state = this.states.get(receiver);
    return !!(state && state.frame && state.frame.length === state.length);
  }

  decode(packet) {
    if (!packet) return null;
    if (packet.kind === 0) {
      const frame = unpackRawFrame(packet.payload, packet.length, packet.quantizationBits);
      if (!frame) return null;
      const state = {
        frame,
        scratch: new Uint8Array(frame.length),
        hzLeft: packet.hzLeft,
        hzSpan: packet.hzSpan,
        channels: packet.channels,
        length: packet.length,
        quantizationBits: packet.quantizationBits
      };
      this.states.set(packet.receiver, state);
      return this.createFrame(packet, state, frame);
    }

    const state = this.states.get(packet.receiver);
    if (!state || !state.frame || state.frame.length !== state.length) return null;
    if (packet.kind === 3) return this.createFrame(packet, state, state.frame);
    if (packet.kind === 1) return this.decodeDelta(packet, state);
    if (packet.kind === 2) return this.decodeBlockDelta(packet, state);
    return null;
  }

  decodeDelta(packet, state) {
    const bits = packet.deltaBits;
    const expected = Math.ceil(state.length * bits / 8);
    if (packet.payload.length !== expected) return null;
    const maxValue = (1 << clamp(state.quantizationBits, 6, 8)) - 1;
    const bias = (1 << (bits - 1)) - 1;
    const current = this.takeScratch(state);
    let bitOffset = 0;
    for (let i = 0; i < state.length; i++) {
      let packed = 0;
      for (let b = 0; b < bits; b++) {
        const byteIndex = bitOffset >> 3;
        const bitInByte = 7 - (bitOffset & 7);
        packed = (packed << 1) | ((packet.payload[byteIndex] >> bitInByte) & 1);
        bitOffset++;
      }
      current[i] = clamp(state.frame[i] + packed - bias, 0, maxValue);
    }
    this.commitFrame(state, current);
    return this.createFrame(packet, state, current);
  }

  decodeBlockDelta(packet, state) {
    const blockSize = packet.blockSize;
    const blockCount = Math.ceil(state.length / blockSize);
    if (packet.payload.length < blockCount) return null;
    const maxValue = (1 << clamp(state.quantizationBits, 6, 8)) - 1;
    const current = this.takeScratch(state);
    let payloadOffset = blockCount;
    for (let block = 0; block < blockCount; block++) {
      const mode = packet.payload[block];
      const start = block * blockSize;
      const count = Math.min(blockSize, state.length - start);
      if (mode === 1) {
        current.set(state.frame.subarray(start, start + count), start);
      } else if (mode === 0) {
        if (payloadOffset + count > packet.payload.length) return null;
        current.set(packet.payload.subarray(payloadOffset, payloadOffset + count), start);
        payloadOffset += count;
      } else if (mode >= 2 && mode <= 7) {
        const payloadLength = Math.ceil(count * mode / 8);
        if (payloadOffset + payloadLength > packet.payload.length) return null;
        decodeDeltaBlock(packet.payload, payloadOffset, state.frame, current, start, count, mode, maxValue);
        payloadOffset += payloadLength;
      } else {
        return null;
      }
    }
    if (payloadOffset !== packet.payload.length) return null;
    this.commitFrame(state, current);
    return this.createFrame(packet, state, current);
  }

  takeScratch(state) {
    if (!state.scratch || state.scratch.length !== state.length) {
      state.scratch = new Uint8Array(state.length);
    }
    return state.scratch;
  }

  commitFrame(state, current) {
    const previous = state.frame;
    state.frame = current;
    state.scratch = previous && previous.length === current.length ? previous : new Uint8Array(current.length);
  }

  createFrame(packet, state, byteSamples) {
    return {
      receiver: packet.receiver,
      hzLeft: state.hzLeft,
      hzSpan: state.hzSpan,
      channels: state.channels,
      length: byteSamples.length,
      quantizationBits: state.quantizationBits,
      kind: packet.kind,
      byteSamples
    };
  }
}
