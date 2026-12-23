/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

class SpectrumAnalyzer {
  constructor(complex) {
    this.complex = complex;
    this.real = new Float64Array(0);
    this.imag = new Float64Array(0);
    this.window = new Float64Array(0);
    this.monoSpectrum = new Float32Array(0);
    this.iqSpectrum = new Float32Array(0);
  }

  analyzeMono(samples) {
    const fftSize = powerOfTwoFloor(samples.length);
    if (fftSize < 64) return new Float32Array(0);
    this.ensure(fftSize);
    const offset = samples.length - fftSize;
    for (let i = 0; i < fftSize; i++) {
      this.real[i] = samples[offset + i] * this.window[i];
      this.imag[i] = 0;
    }
    fft(this.real, this.imag);
    if (this.monoSpectrum.length !== fftSize / 2) this.monoSpectrum = new Float32Array(fftSize / 2);
    const spectrum = this.monoSpectrum;
    for (let i = 0; i < spectrum.length; i++) {
      const mag = Math.hypot(this.real[i], this.imag[i]) / fftSize;
      spectrum[i] = 20 * Math.log10(mag + 1e-12);
    }
    return spectrum;
  }

  analyzeIq(inPhase, quadrature) {
    const fftSize = powerOfTwoFloor(Math.min(inPhase.length, quadrature.length));
    if (fftSize < 64) return new Float32Array(0);
    this.ensure(fftSize);
    const offset = inPhase.length - fftSize;
    for (let i = 0; i < fftSize; i++) {
      this.real[i] = inPhase[offset + i] * this.window[i];
      this.imag[i] = quadrature[offset + i] * this.window[i];
    }
    fft(this.real, this.imag);
    if (this.iqSpectrum.length !== fftSize) this.iqSpectrum = new Float32Array(fftSize);
    const spectrum = this.iqSpectrum;
    const half = fftSize / 2;
    for (let i = 0; i < fftSize; i++) {
      const source = (i + half) % fftSize;
      const mag = Math.hypot(this.real[source], this.imag[source]) / fftSize;
      spectrum[i] = 20 * Math.log10(mag + 1e-12);
    }
    return spectrum;
  }

  ensure(size) {
    if (this.real.length === size) return;
    this.real = new Float64Array(size);
    this.imag = new Float64Array(size);
    this.window = new Float64Array(size);
    for (let i = 0; i < size; i++) this.window[i] = 0.5 - 0.5 * Math.cos((2 * Math.PI * i) / (size - 1));
  }
}
