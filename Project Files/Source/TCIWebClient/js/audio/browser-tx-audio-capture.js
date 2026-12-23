/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

class BrowserTxAudioCapture {
  constructor() {
    this.context = null;
    this.stream = null;
    this.source = null;
    this.node = null;
    this.zeroGain = null;
    this.workletUrl = "";
    this.queue = new TxSampleQueue(48000);
    this.sampleRate = 48000;
    this.mode = "idle";
    this.started = false;
  }

  async start(targetRate, isCurrent) {
    if (this.isActive()) {
      await this.ensureRunning();
      return;
    }
    await this.stop();
    if (!isCurrent()) return;
    const requestedRate = clamp(Number(targetRate) || 48000, 8000, 48000);
    const mediaStream = await this.openMicrophone(requestedRate, isCurrent);
    if (!isCurrent()) {
      this.stopStream(mediaStream);
      return;
    }
    const AudioContextClass = window.AudioContext || window.webkitAudioContext;
    if (!AudioContextClass) {
      this.stopStream(mediaStream);
      throw new Error("Web Audio is unavailable");
    }
    this.stream = mediaStream;
    mediaStream.getAudioTracks().forEach((track) => {
      track.addEventListener("mute", () => { if (isCurrent()) disarmBrowserVox(); }); // MW0LGE(ai)
      track.addEventListener("ended", () => {
        if (isCurrent() && this.stream === mediaStream) abortTxAudio("TX microphone disconnected");
      }, { once: true });
    });
    let audioContext;
    try {
      audioContext = new AudioContextClass({ sampleRate: requestedRate, latencyHint: "interactive" });
    } catch {
      audioContext = new AudioContextClass({ latencyHint: "interactive" });
    }
    this.context = audioContext;
    this.sampleRate = audioContext.sampleRate || requestedRate;
    this.queue.configure(Math.max(4096, Math.ceil(this.sampleRate * TX_CAPTURE_BUFFER_SECONDS)));
    this.queue.clear();
    this.source = audioContext.createMediaStreamSource(mediaStream);
    if (audioContext.audioWorklet && window.AudioWorkletNode) {
      try {
        await this.createWorkletNode();
      } catch (error) {
        if (!isCurrent()) return;
        log(`TX AudioWorklet unavailable, using ScriptProcessor fallback: ${error && error.message ? error.message : error}`);
      }
    }
    if (!isCurrent()) return;
    if (!this.node) this.createScriptNode();
    if (audioContext.state !== "running") await audioContext.resume();
    if (!isCurrent()) return;
    this.started = true;
    this.mode = this.node && this.node.port ? "worklet" : "script";
  }

  async openMicrophone(sampleRate, isCurrent) {
    if (!navigator.mediaDevices || !navigator.mediaDevices.getUserMedia) throw new Error("Microphone capture is unavailable");
    const constraints = {
      audio: {
        channelCount: { ideal: 1 },
        sampleRate: { ideal: sampleRate },
        echoCancellation: false,
        noiseSuppression: false,
        autoGainControl: false
      }
    };
    try {
      return await navigator.mediaDevices.getUserMedia(constraints);
    } catch (error) {
      if (!isCurrent() || (error && (error.name === "NotAllowedError" || error.name === "SecurityError"))) throw error;
      return navigator.mediaDevices.getUserMedia({ audio: true });
    }
  }

  async createWorkletNode() {
    const source = `
class TciTxCaptureProcessor extends AudioWorkletProcessor {
  constructor() {
super();
this.block = new Float32Array(Math.max(128, Math.round(sampleRate * ${TX_CAPTURE_WORKLET_BLOCK_MS} / 1000)));
this.offset = 0;
  }
  process(inputs, outputs) {
const input = inputs[0];
const output = outputs[0];
const out = output && output[0];
if (out) out.fill(0);
if (!input || !input.length || !input[0] || input[0].length === 0) return true;
const frames = input[0].length;
const channels = input.length;
for (let frame = 0; frame < frames; frame++) {
  let sum = 0;
  for (let channel = 0; channel < channels; channel++) sum += input[channel][frame] || 0;
  this.block[this.offset++] = sum / channels;
  if (this.offset >= this.block.length) {
    const samples = new Float32Array(this.block);
    this.port.postMessage({ type: "samples", samples }, [samples.buffer]);
    this.offset = 0;
  }
}
return true;
  }
}
registerProcessor("tci-tx-capture", TciTxCaptureProcessor);
`;
    const blob = new Blob([source], { type: "application/javascript" });
    this.workletUrl = URL.createObjectURL(blob);
    await this.context.audioWorklet.addModule(this.workletUrl);
    this.node = new AudioWorkletNode(this.context, "tci-tx-capture", {
      numberOfInputs: 1,
      numberOfOutputs: 1,
      outputChannelCount: [1]
    });
    this.node.port.onmessage = (event) => this.handleSamples(event.data);
    this.zeroGain = this.context.createGain();
    this.zeroGain.gain.value = 0;
    this.source.connect(this.node);
    this.node.connect(this.zeroGain);
    this.zeroGain.connect(this.context.destination);
  }

  createScriptNode() {
    this.node = this.context.createScriptProcessor(1024, 1, 1);
    this.node.onaudioprocess = (event) => {
      const inputBuffer = event.inputBuffer;
      const outputBuffer = event.outputBuffer;
      if (outputBuffer && outputBuffer.numberOfChannels > 0) outputBuffer.getChannelData(0).fill(0);
      if (!inputBuffer || inputBuffer.length <= 0) return;
      const frames = inputBuffer.length;
      const channels = inputBuffer.numberOfChannels || 1;
      const samples = new Float32Array(frames);
      for (let frame = 0; frame < frames; frame++) {
        let sum = 0;
        for (let channel = 0; channel < channels; channel++) sum += inputBuffer.getChannelData(channel)[frame] || 0;
        samples[frame] = sum / channels;
      }
      this.handleSamples({ type: "samples", samples }); // MW0LGE(ai)
    };
    this.zeroGain = this.context.createGain();
    this.zeroGain.gain.value = 0;
    this.source.connect(this.node);
    this.node.connect(this.zeroGain);
    this.zeroGain.connect(this.context.destination);
  }

  handleSamples(data) {
    if (!data || data.type !== "samples" || !data.samples) return;
    const samples = data.samples instanceof Float32Array ? data.samples : new Float32Array(data.samples);
    const dropped = this.queue.write(samples);
    if (browserVox) handleBrowserVoxSamples(this, samples); // MW0LGE(ai)
    if (dropped > 0) state.txAudioDroppedSamples += dropped;
  }

  hasSamples() {
    return this.context && this.context.state === "running" && this.queue.count > 0;
  }

  readMono(targetCount, targetRate) {
    const safeTargetCount = Math.max(0, targetCount || 0);
    const fromRate = this.sampleRate || targetRate || 48000;
    const toRate = targetRate || fromRate;
    if (safeTargetCount <= 0) return new Float32Array(0);
    const sourceExtra = Math.abs(fromRate - toRate) < 1 ? 0 : 1;
    const sourceCount = Math.max(1, Math.ceil(safeTargetCount * fromRate / Math.max(1, toRate)) + sourceExtra);
    const result = this.queue.read(sourceCount);
    if (result.underflow > 0) state.txAudioUnderflows += result.underflow;
    const resampled = resampleInterleaved(result.samples, fromRate, toRate, 1);
    if (resampled.length === safeTargetCount) return resampled;
    const output = new Float32Array(safeTargetCount);
    output.set(resampled.subarray(0, Math.min(safeTargetCount, resampled.length)));
    if (resampled.length < safeTargetCount) state.txAudioUnderflows += safeTargetCount - resampled.length;
    return output;
  }

  isActive() {
    if (!(this.started && this.context && this.stream)) return false;
    const tracks = this.stream.getAudioTracks ? this.stream.getAudioTracks() : this.stream.getTracks();
    return tracks.some((track) => track && track.readyState === "live");
  }

  async ensureRunning() {
    if (this.context && this.context.state !== "running") {
      try { await this.context.resume(); } catch {}
    }
  }

  clear() {
    if (this.queue) this.queue.clear();
  }

  async stop() {
    if (this.node) {
      try { this.node.disconnect(); } catch {}
      if (this.node.port) {
        try { this.node.port.onmessage = null; } catch {}
      }
      this.node = null;
    }
    if (this.source) {
      try { this.source.disconnect(); } catch {}
      this.source = null;
    }
    if (this.zeroGain) {
      try { this.zeroGain.disconnect(); } catch {}
      this.zeroGain = null;
    }
    if (this.stream) {
      this.stopStream(this.stream);
      this.stream = null;
    }
    if (this.context) {
      const context = this.context;
      this.context = null;
      try { await context.close(); } catch {}
    }
    if (this.workletUrl) {
      try { URL.revokeObjectURL(this.workletUrl); } catch {}
      this.workletUrl = "";
    }
    this.queue.clear();
    this.started = false;
    this.mode = "idle";
  }

  stopStream(stream) {
    if (!stream) return;
    stream.getTracks().forEach((track) => {
      try { track.stop(); } catch {}
    });
  }
}
