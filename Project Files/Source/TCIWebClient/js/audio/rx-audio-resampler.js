/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

"use strict";

class RxAdaptiveResampler {
  constructor() {
    this.ratio = 1;
    this.readFraction = 0;
  }

  reset() {
    this.ratio = 1;
    this.readFraction = 0;
  }

  resetReadPosition() {
    this.readFraction = 0;
  }

  setEnabled(enabled) {
    if (!enabled) this.ratio = 1;
  }

  updateRatio(adaptiveEnabled, pendingStart, outputStarted, bufferedSeconds, targetSeconds) {
    let targetRatio = 1;
    if (adaptiveEnabled && !pendingStart && outputStarted && targetSeconds > 0) {
      const bufferedMs = Math.max(0, Number(bufferedSeconds) || 0) * 1000;
      const targetMs = Math.max(0, Number(targetSeconds) || 0) * 1000;
      const deadbandMs = Math.max(10, Math.min(30, targetMs * 0.15));
      const errorMs = bufferedMs - targetMs;
      if (Math.abs(errorMs) > deadbandMs) {
        const ppm = Math.max(-2000, Math.min(2000, errorMs * 6));
        targetRatio = 1 + ppm / 1000000;
      }
    }
    this.ratio += (targetRatio - this.ratio) * 0.05;
    if (!Number.isFinite(this.ratio) || Math.abs(this.ratio - 1) < 0.000001) this.ratio = 1;
    return this.ratio;
  }

  readStereo(options) {
    const buffer = options.buffer;
    const leftOutput = options.leftOutput;
    const rightOutput = options.rightOutput;
    const bufferLength = buffer ? buffer.length : 0;
    const readIndex = Math.max(0, options.readIndex || 0);
    const count = Math.max(0, options.count || 0);
    const frames = Math.max(0, options.frames || 0);
    const availableFrames = Math.floor(count / 2);
    if (!buffer || bufferLength === 0 || !leftOutput || !rightOutput || frames <= 0 || availableFrames <= 0) {
      return { frames: 0, consumedSamples: 0 };
    }
    this.updateRatio(!!options.adaptiveEnabled, !!options.pendingStart, !!options.outputStarted, options.bufferedSeconds, options.targetSeconds);
    let frame = 0;
    let position = this.readFraction;
    while (frame < frames) {
      const baseFrame = Math.floor(position);
      if (baseFrame >= availableFrames) break;
      const nextFrame = Math.min(baseFrame + 1, availableFrames - 1);
      const frac = position - baseFrame;
      const baseIndex = (readIndex + baseFrame * 2) % bufferLength;
      const nextIndex = (readIndex + nextFrame * 2) % bufferLength;
      const leftA = buffer[baseIndex] || 0;
      const rightA = buffer[(baseIndex + 1) % bufferLength] || 0;
      const leftB = buffer[nextIndex] || 0;
      const rightB = buffer[(nextIndex + 1) % bufferLength] || 0;
      leftOutput[frame] = leftA + (leftB - leftA) * frac;
      rightOutput[frame] = rightA + (rightB - rightA) * frac;
      position += this.ratio;
      frame++;
    }
    const consumedFrames = Math.min(availableFrames, Math.floor(position));
    if (consumedFrames > 0) position -= consumedFrames;
    this.readFraction = count - consumedFrames * 2 <= 0 ? 0 : position;
    return { frames: frame, consumedSamples: consumedFrames * 2 };
  }
}

function buildRxAudioOutputWorkletSource() {
  return `
class RxAdaptiveResampler {
  constructor() {
    this.ratio = 1;
    this.readFraction = 0;
  }

  reset() {
    this.ratio = 1;
    this.readFraction = 0;
  }

  resetReadPosition() {
    this.readFraction = 0;
  }

  setEnabled(enabled) {
    if (!enabled) this.ratio = 1;
  }

  updateRatio(adaptiveEnabled, pendingStart, outputStarted, bufferedSeconds, targetSeconds) {
    let targetRatio = 1;
    if (adaptiveEnabled && !pendingStart && outputStarted && targetSeconds > 0) {
      const bufferedMs = Math.max(0, Number(bufferedSeconds) || 0) * 1000;
      const targetMs = Math.max(0, Number(targetSeconds) || 0) * 1000;
      const deadbandMs = Math.max(10, Math.min(30, targetMs * 0.15));
      const errorMs = bufferedMs - targetMs;
      if (Math.abs(errorMs) > deadbandMs) {
        const ppm = Math.max(-2000, Math.min(2000, errorMs * 6));
        targetRatio = 1 + ppm / 1000000;
      }
    }
    this.ratio += (targetRatio - this.ratio) * 0.05;
    if (!Number.isFinite(this.ratio) || Math.abs(this.ratio - 1) < 0.000001) this.ratio = 1;
    return this.ratio;
  }

  readStereo(options) {
    const buffer = options.buffer;
    const leftOutput = options.leftOutput;
    const rightOutput = options.rightOutput;
    const bufferLength = buffer ? buffer.length : 0;
    const readIndex = Math.max(0, options.readIndex || 0);
    const count = Math.max(0, options.count || 0);
    const frames = Math.max(0, options.frames || 0);
    const availableFrames = Math.floor(count / 2);
    if (!buffer || bufferLength === 0 || !leftOutput || !rightOutput || frames <= 0 || availableFrames <= 0) {
      return { frames: 0, consumedSamples: 0 };
    }
    this.updateRatio(!!options.adaptiveEnabled, !!options.pendingStart, !!options.outputStarted, options.bufferedSeconds, options.targetSeconds);
    let frame = 0;
    let position = this.readFraction;
    while (frame < frames) {
      const baseFrame = Math.floor(position);
      if (baseFrame >= availableFrames) break;
      const nextFrame = Math.min(baseFrame + 1, availableFrames - 1);
      const frac = position - baseFrame;
      const baseIndex = (readIndex + baseFrame * 2) % bufferLength;
      const nextIndex = (readIndex + nextFrame * 2) % bufferLength;
      const leftA = buffer[baseIndex] || 0;
      const rightA = buffer[(baseIndex + 1) % bufferLength] || 0;
      const leftB = buffer[nextIndex] || 0;
      const rightB = buffer[(nextIndex + 1) % bufferLength] || 0;
      leftOutput[frame] = leftA + (leftB - leftA) * frac;
      rightOutput[frame] = rightA + (rightB - rightA) * frac;
      position += this.ratio;
      frame++;
    }
    const consumedFrames = Math.min(availableFrames, Math.floor(position));
    if (consumedFrames > 0) position -= consumedFrames;
    this.readFraction = count - consumedFrames * 2 <= 0 ? 0 : position;
    return { frames: frame, consumedSamples: consumedFrames * 2 };
  }
}
class TciAudioOutputProcessor extends AudioWorkletProcessor {
  constructor(options) {
    super();
    const processorOptions = options && options.processorOptions ? options.processorOptions : {};
    this.startBufferSeconds = Math.max(0.02, Number(processorOptions.startBufferSeconds) || 0.12);
    this.maxBufferSeconds = Math.max(this.startBufferSeconds + 0.04, Number(processorOptions.maxBufferSeconds) || 0.5);
    this.capacitySeconds = Math.max(this.maxBufferSeconds + 0.04, Number(processorOptions.capacitySeconds) || 1);
    this.buffer = new Float32Array(Math.max(4096, Math.ceil(sampleRate * this.capacitySeconds) * 2));
    this.readIndex = 0;
    this.writeIndex = 0;
    this.count = 0;
    this.pendingStart = true;
    this.outputStarted = false;
    this.adaptiveResamplingEnabled = true;
    this.resampler = new RxAdaptiveResampler();
    this.reportCounter = 0;
    this.port.onmessage = (event) => this.handleMessage(event.data || {});
  }

  handleMessage(data) {
    if (data.type === "clear") {
      this.clear();
    } else if (data.type === "config") {
      this.startBufferSeconds = Math.max(0.02, Number(data.startSeconds) || this.startBufferSeconds);
      this.maxBufferSeconds = Math.max(this.startBufferSeconds + 0.04, Number(data.maxSeconds) || this.maxBufferSeconds);
      this.adaptiveResamplingEnabled = data.adaptiveEnabled !== false;
      this.resampler.setEnabled(this.adaptiveResamplingEnabled);
      if (data.forceRefill && this.bufferedSeconds() < this.startBufferSeconds) {
        this.pendingStart = true;
        this.outputStarted = false;
      }
    } else if (data.type === "samples" && data.samples) {
      this.write(data.samples);
    }
  }

  clear() {
    this.readIndex = 0;
    this.writeIndex = 0;
    this.count = 0;
    this.pendingStart = true;
    this.outputStarted = false;
    this.resampler.reset();
  }

  bufferedSeconds() {
    return (this.count / 2) / sampleRate;
  }

  dropOldestSamples(drop, reason) {
    const evenDrop = Math.min(this.count, Math.max(0, drop + (drop % 2)));
    if (evenDrop <= 0) return;
    this.readIndex = (this.readIndex + evenDrop) % this.buffer.length;
    this.count -= evenDrop;
    this.resampler.resetReadPosition();
    this.pendingStart = this.bufferedSeconds() < this.startBufferSeconds;
    this.port.postMessage({ type: "diagnostic", kind: "drop", reason, droppedFrames: Math.floor(evenDrop / 2), bufferedFrames: Math.floor(this.count / 2), sampleRate });
  }

  trimToMaxBuffer() {
    if (this.bufferedSeconds() <= this.maxBufferSeconds) return;
    const targetFrames = Math.max(0, Math.floor(sampleRate * Math.max(this.startBufferSeconds, this.maxBufferSeconds * 0.62)));
    const targetSamples = Math.min(this.count, targetFrames * 2);
    this.dropOldestSamples(this.count - targetSamples, "worklet-buffer-trim");
  }

  write(samples) {
    if (!samples || !samples.length) return;
    this.trimToMaxBuffer();
    const evenLength = samples.length - (samples.length % 2);
    const overflow = Math.max(0, this.count + evenLength - this.buffer.length);
    if (overflow > 0) this.dropOldestSamples(overflow, "worklet-overflow");
    const available = this.buffer.length - this.count;
    const count = Math.min(evenLength, available - (available % 2));
    if (count <= 0) return;
    const first = Math.min(count, this.buffer.length - this.writeIndex);
    this.buffer.set(samples.subarray(0, first), this.writeIndex);
    if (count > first) this.buffer.set(samples.subarray(first, count), 0);
    this.writeIndex = (this.writeIndex + count) % this.buffer.length;
    this.count += count;
  }

  process(inputs, outputs) {
    const output = outputs[0];
    const left = output && output[0];
    const right = output && output[1];
    if (!left || !right) return true;
    left.fill(0);
    right.fill(0);
    if (this.pendingStart) {
      if (this.bufferedSeconds() < this.startBufferSeconds) {
        if (this.outputStarted) this.port.postMessage({ type: "diagnostic", kind: "underrun", bufferedFrames: Math.floor(this.count / 2), sampleRate });
        this.report();
        return true;
      }
      this.pendingStart = false;
      this.outputStarted = true;
    }
    const frames = Math.min(left.length, right.length);
    const outputFrames = this.readAdaptive(left, right, frames);
    if (outputFrames < frames) this.pendingStart = true;
    if (this.count === 0) this.pendingStart = true;
    this.report();
    return true;
  }

  readAdaptive(left, right, frames) {
    const result = this.resampler.readStereo({
      buffer: this.buffer,
      readIndex: this.readIndex,
      count: this.count,
      leftOutput: left,
      rightOutput: right,
      frames,
      adaptiveEnabled: this.adaptiveResamplingEnabled,
      pendingStart: this.pendingStart,
      outputStarted: this.outputStarted,
      bufferedSeconds: this.bufferedSeconds(),
      targetSeconds: this.startBufferSeconds
    });
    if (result.consumedSamples > 0) {
      this.readIndex = (this.readIndex + result.consumedSamples) % this.buffer.length;
      this.count -= result.consumedSamples;
    }
    return result.frames;
  }

  report() {
    this.reportCounter++;
    if (this.reportCounter >= 16) {
      this.reportCounter = 0;
      this.port.postMessage({ type: "buffered", frames: Math.floor(this.count / 2), adaptiveRatio: this.resampler.ratio });
    }
  }
}
registerProcessor("tci-audio-output", TciAudioOutputProcessor);
`;
}
