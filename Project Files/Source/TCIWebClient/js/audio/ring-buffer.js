/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

class RingBuffer {
  constructor(capacity) {
    this.buffer = new Float32Array(capacity);
    this.writeIndex = 0;
    this.count = 0;
  }

  write(samples) {
    for (let i = 0; i < samples.length; i++) {
      this.buffer[this.writeIndex] = samples[i];
      this.writeIndex = (this.writeIndex + 1) % this.buffer.length;
      this.count = Math.min(this.count + 1, this.buffer.length);
    }
  }

  readLatest(length) {
    const output = new Float32Array(length);
    return this.readLatestInto(output, length);
  }

  readLatestInto(output, length = output ? output.length : 0) {
    if (!output || length <= 0) return new Float32Array(0);
    if (output.length !== length) output = new Float32Array(length);
    output.fill(0);
    const available = Math.min(length, this.count);
    const start = (this.writeIndex - available + this.buffer.length) % this.buffer.length;
    const destStart = length - available;
    for (let i = 0; i < available; i++) output[destStart + i] = this.buffer[(start + i) % this.buffer.length];
    return output;
  }
}
