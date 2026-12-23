/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

"use strict";

function clampInterleavedFloat32(interleaved) {
  if (!interleaved || interleaved.length === 0) return new Float32Array(0);
  const output = new Float32Array(interleaved.length);
  for (let index = 0; index < interleaved.length; index++) {
    let sample = interleaved[index];
    if (!Number.isFinite(sample)) sample = 0;
    output[index] = clamp(sample, -1, 1);
  }
  return output;
}

function toPlanarFloat32(interleaved, channels) {
  const safeChannels = Math.max(1, channels || 1);
  if (!interleaved || interleaved.length === 0) return new Float32Array(0);
  if (safeChannels <= 1) return clampInterleavedFloat32(interleaved);
  const frames = Math.floor(interleaved.length / safeChannels);
  const output = new Float32Array(frames * safeChannels);
  for (let channel = 0; channel < safeChannels; channel++) {
    const channelOffset = channel * frames;
    for (let frame = 0; frame < frames; frame++) {
      let sample = interleaved[frame * safeChannels + channel];
      if (!Number.isFinite(sample)) sample = 0;
      output[channelOffset + frame] = clamp(sample, -1, 1);
    }
  }
  return output;
}

function audioDataToInterleavedFloat32(audioData) {
  const frames = audioData.numberOfFrames || 0;
  const channels = Math.max(1, audioData.numberOfChannels || 1);
  if (!frames || !channels || !audioData.copyTo) return { samples: new Float32Array(0), channels: 1 };
  const format = String(audioData.format || "");
  const output = new Float32Array(frames * channels);
  if (format.endsWith("-planar") || channels > 1) {
    for (let channel = 0; channel < channels; channel++) {
      const plane = new Float32Array(frames);
      try {
        audioData.copyTo(plane, { planeIndex: channel, format: "f32-planar" });
      } catch {
        audioData.copyTo(plane, { planeIndex: channel });
      }
      for (let frame = 0; frame < frames; frame++) {
        output[frame * channels + channel] = plane[frame];
      }
    }
    return { samples: output, channels };
  }
  try {
    audioData.copyTo(output, { planeIndex: 0, format: "f32" });
  } catch {
    audioData.copyTo(output, { planeIndex: 0 });
  }
  return { samples: output, channels };
}

function mixToMono(interleaved, channels) {
  if (!interleaved || interleaved.length === 0) return new Float32Array(0);
  if (channels <= 1) return interleaved;
  const frames = Math.floor(interleaved.length / channels);
  const mono = new Float32Array(frames);
  for (let frame = 0; frame < frames; frame++) {
    let sum = 0;
    for (let channel = 0; channel < channels; channel++) sum += interleaved[frame * channels + channel] || 0;
    mono[frame] = sum / channels;
  }
  return mono;
}

function toStereoInterleaved(samples, channels) {
  if (!samples || samples.length === 0) return new Float32Array(0);
  const safeChannels = Math.max(1, channels || 1);
  const frames = Math.floor(samples.length / safeChannels);
  const stereo = new Float32Array(frames * 2);
  for (let frame = 0; frame < frames; frame++) {
    const sourceIndex = frame * safeChannels;
    const destinationIndex = frame * 2;
    if (safeChannels === 1) {
      const sample = samples[sourceIndex] || 0;
      stereo[destinationIndex] = sample;
      stereo[destinationIndex + 1] = sample;
    } else if (safeChannels === 2) {
      stereo[destinationIndex] = samples[sourceIndex] || 0;
      stereo[destinationIndex + 1] = samples[sourceIndex + 1] || 0;
    } else {
      let sum = 0;
      for (let channel = 0; channel < safeChannels; channel++) sum += samples[sourceIndex + channel] || 0;
      const sample = sum / safeChannels;
      stereo[destinationIndex] = sample;
      stereo[destinationIndex + 1] = sample;
    }
  }
  return stereo;
}

function resampleInterleaved(samples, fromRate, toRate, channels) {
  const safeChannels = Math.max(1, channels || 1);
  if (!samples || samples.length === 0) return new Float32Array(0);
  if (!fromRate || !toRate || Math.abs(fromRate - toRate) < 1) return samples;
  const inputFrames = Math.floor(samples.length / safeChannels);
  if (inputFrames <= 0) return new Float32Array(0);
  const ratio = fromRate / toRate;
  const outputFrames = Math.max(1, Math.floor(inputFrames / ratio));
  const output = new Float32Array(outputFrames * safeChannels);
  for (let frame = 0; frame < outputFrames; frame++) {
    const source = frame * ratio;
    const index = Math.floor(source);
    const frac = source - index;
    const nextIndex = Math.min(index + 1, inputFrames - 1);
    for (let channel = 0; channel < safeChannels; channel++) {
      const a = samples[index * safeChannels + channel] || 0;
      const b = samples[nextIndex * safeChannels + channel] || 0;
      output[frame * safeChannels + channel] = a + (b - a) * frac;
    }
  }
  return output;
}
