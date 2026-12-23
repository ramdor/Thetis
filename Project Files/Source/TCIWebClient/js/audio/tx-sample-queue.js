/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

class TxSampleQueue {
  constructor(capacity) {
    this.buffer = new Float32Array(Math.max(1, capacity || 1));
    this.readIndex = 0;
    this.writeIndex = 0;
    this.count = 0;
  }

  configure(capacity) {
    const safeCapacity = Math.max(1, capacity || 1);
    if (this.buffer.length === safeCapacity) return;
    this.buffer = new Float32Array(safeCapacity);
    this.readIndex = 0;
    this.writeIndex = 0;
    this.count = 0;
  }

  clear() {
    this.readIndex = 0;
    this.writeIndex = 0;
    this.count = 0;
  }

  write(samples) {
    if (!samples || samples.length === 0) return 0;
    let dropped = 0;
    const overflow = Math.max(0, this.count + samples.length - this.buffer.length);
    if (overflow > 0) dropped = this.dropOldest(overflow);
    const writable = Math.min(samples.length, this.buffer.length - this.count);
    if (writable <= 0) return dropped;
    const first = Math.min(writable, this.buffer.length - this.writeIndex);
    this.buffer.set(samples.subarray(0, first), this.writeIndex);
    if (writable > first) this.buffer.set(samples.subarray(first, writable), 0);
    this.writeIndex = (this.writeIndex + writable) % this.buffer.length;
    this.count += writable;
    return dropped;
  }

  dropOldest(count) {
    const drop = Math.min(this.count, Math.max(0, count || 0));
    if (drop <= 0) return 0;
    this.readIndex = (this.readIndex + drop) % this.buffer.length;
    this.count -= drop;
    return drop;
  }

  read(count) {
    const length = Math.max(0, count || 0);
    const output = new Float32Array(length);
    const available = Math.min(length, this.count);
    if (available > 0) {
      const first = Math.min(available, this.buffer.length - this.readIndex);
      output.set(this.buffer.subarray(this.readIndex, this.readIndex + first), 0);
      if (available > first) output.set(this.buffer.subarray(0, available - first), first);
      this.readIndex = (this.readIndex + available) % this.buffer.length;
      this.count -= available;
    }
    return { samples: output, underflow: length - available };
  }
}
