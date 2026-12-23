/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

"use strict";

function powerOfTwoFloor(value) {
  let power = 1;
  while (power * 2 <= value) power *= 2;
  return power;
}

function fft(real, imag) {
  const n = real.length;
  const bits = Math.log2(n);
  for (let i = 0; i < n; i++) {
    const j = reverseBits(i, bits);
    if (j > i) {
      let t = real[i]; real[i] = real[j]; real[j] = t;
      t = imag[i]; imag[i] = imag[j]; imag[j] = t;
    }
  }
  for (let size = 2; size <= n; size <<= 1) {
    const half = size >> 1;
    const theta = -2 * Math.PI / size;
    const stepR = Math.cos(theta);
    const stepI = Math.sin(theta);
    for (let start = 0; start < n; start += size) {
      let wr = 1;
      let wi = 0;
      for (let off = 0; off < half; off++) {
        const even = start + off;
        const odd = even + half;
        const oddR = wr * real[odd] - wi * imag[odd];
        const oddI = wr * imag[odd] + wi * real[odd];
        real[odd] = real[even] - oddR;
        imag[odd] = imag[even] - oddI;
        real[even] += oddR;
        imag[even] += oddI;
        const nextR = wr * stepR - wi * stepI;
        wi = wr * stepI + wi * stepR;
        wr = nextR;
      }
    }
  }
}

function reverseBits(value, bits) {
  let reversed = 0;
  for (let i = 0; i < bits; i++) {
    reversed = (reversed << 1) | (value & 1);
    value >>= 1;
  }
  return reversed;
}
