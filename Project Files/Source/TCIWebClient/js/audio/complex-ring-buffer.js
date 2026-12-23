/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

class ComplexRingBuffer {
  constructor(capacity) {
    this.i = new Float32Array(capacity);
    this.q = new Float32Array(capacity);
    this.writeIndex = 0;
    this.count = 0;
  }

  writeInterleaved(samples, channels) {
    if (channels < 2) return;
    const frames = Math.floor(samples.length / channels);
    for (let frame = 0; frame < frames; frame++) {
      const index = frame * channels;
      this.i[this.writeIndex] = samples[index];
      this.q[this.writeIndex] = samples[index + 1];
      this.writeIndex = (this.writeIndex + 1) % this.i.length;
      this.count = Math.min(this.count + 1, this.i.length);
    }
  }

  readLatest(length) {
    const iOut = new Float32Array(length);
    const qOut = new Float32Array(length);
    return this.readLatestInto(iOut, qOut, length);
  }

  readLatestInto(iOut, qOut, length = iOut ? iOut.length : 0) {
    if (!iOut || !qOut || length <= 0) return { i: new Float32Array(0), q: new Float32Array(0) };
    if (iOut.length !== length) iOut = new Float32Array(length);
    if (qOut.length !== length) qOut = new Float32Array(length);
    iOut.fill(0);
    qOut.fill(0);
    const available = Math.min(length, this.count);
    const start = (this.writeIndex - available + this.i.length) % this.i.length;
    const destStart = length - available;
    for (let n = 0; n < available; n++) {
      const source = (start + n) % this.i.length;
      iOut[destStart + n] = this.i[source];
      qOut[destStart + n] = this.q[source];
    }
    return { i: iOut, q: qOut };
  }
}
