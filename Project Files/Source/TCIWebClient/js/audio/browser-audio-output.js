/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

class BrowserAudioOutput {
  constructor() {
    this.context = null;
    this.node = null;
    this.nodeMode = "";
    this.workletUrl = "";
    this.workletBufferedFrames = 0;
    this.unlocking = null;
    this.unlocked = false;
    this.pendingStart = true;
    this.outputStarted = false;
    this.buffer = new Float32Array(0);
    this.readIndex = 0;
    this.writeIndex = 0;
    this.count = 0;
    this.appliedCapacitySeconds = 0;
    this.appliedSettingsKey = "";
    this.resampler = new RxAdaptiveResampler();
    this.adaptiveResampleRatio = 1;
  }

  async unlock() {
    if (this.unlocked && this.context && this.context.state === "running") return;
    if (this.unlocking) return this.unlocking;
    this.unlocking = this.doUnlock();
    try {
      await this.unlocking;
    } finally {
      this.unlocking = null;
    }
  }

  async doUnlock() {
    const AudioContextClass = window.AudioContext || window.webkitAudioContext;
    if (!AudioContextClass) {
      log("Web Audio is unavailable in this browser");
      return;
    }
    if (!this.context) {
      this.context = new AudioContextClass();
      if (this.context.audioWorklet && window.AudioWorkletNode) {
        try {
          await this.createWorkletNode();
        } catch (error) {
          log(`AudioWorklet unavailable, using ScriptProcessor fallback: ${error && error.message ? error.message : error}`);
        }
      }
      if (!this.node) {
        this.nodeMode = "script";
        this.ensureBufferForRate(this.context.sampleRate);
        this.node = this.context.createScriptProcessor(2048, 0, 2);
        this.node.onaudioprocess = (event) => this.process(event.outputBuffer.getChannelData(0), event.outputBuffer.getChannelData(1));
      }
      this.node.connect(this.context.destination);
    }
    const wasRunning = this.context.state === "running";
    await this.context.resume();
    this.unlocked = this.context.state === "running";
    if (!wasRunning && this.unlocked) log("Browser audio unlocked");
  }

  async createWorkletNode() {
    const settings = getAudioBufferSettings();
    const source = buildRxAudioOutputWorkletSource();
    const blob = new Blob([source], { type: "application/javascript" });
    this.workletUrl = URL.createObjectURL(blob);
    await this.context.audioWorklet.addModule(this.workletUrl);
    const node = new AudioWorkletNode(this.context, "tci-audio-output", {
      numberOfInputs: 0,
      numberOfOutputs: 1,
      outputChannelCount: [2],
      processorOptions: {
        startBufferSeconds: settings.startSeconds,
        maxBufferSeconds: settings.maxSeconds,
        capacitySeconds: AUDIO_OUTPUT_HARD_MAX_BUFFER_SECONDS
      }
    });
    node.port.onmessage = (event) => this.handleWorkletMessage(event.data || {});
    this.nodeMode = "worklet";
    this.node = node;
    this.applySettings(true);
  }

  handleWorkletMessage(data) {
    if (data.type === "buffered") {
      this.workletBufferedFrames = data.frames || 0;
      if (Number.isFinite(data.adaptiveRatio)) this.adaptiveResampleRatio = data.adaptiveRatio;
    }
    if (data.type === "diagnostic") {
      if (Number.isFinite(data.bufferedFrames)) this.workletBufferedFrames = data.bufferedFrames;
      if (data.kind === "underrun") {
        this.handleWorkletUnderrun(data);
      } else if (data.kind === "drop") {
        this.handleWorkletDrop(data);
      }
    }
  }

  handleWorkletUnderrun(data) {
    if (isAudioTransitionGraceActive()) return;
    if (!state.audioLastPacketAt || performance.now() - state.audioLastPacketAt > 1000) return;
    state.audioOutputUnderruns++;
    noteAudioOutputStarvation();
    noteLinkQualityEvent("audio");
    const rate = data.sampleRate || (this.context ? this.context.sampleRate : 0);
    const bufferedMs = rate > 0 ? (data.bufferedFrames || 0) * 1000 / rate : 0;
    logDiagnostic("audio-worklet-underrun", `Audio underrun #${state.audioOutputUnderruns}; buffer ${formatDurationMs(bufferedMs)}`);
  }

  handleWorkletDrop(data) {
    if (isAudioTransitionGraceActive()) return;
    state.audioOutputDrops++;
    noteLinkQualityEvent("audio", data.droppedFrames || 1);
    const rate = data.sampleRate || (this.context ? this.context.sampleRate : 0);
    const bufferedMs = rate > 0 ? (data.bufferedFrames || 0) * 1000 / rate : 0;
    logDiagnostic("audio-worklet-drop", `Audio drop #${state.audioOutputDrops}; ${data.droppedFrames || 0} frames, buffer ${formatDurationMs(bufferedMs)}`);
  }

  applySettings(force = false) {
    const settings = getAudioBufferSettings();
    const adaptiveEnabled = getAudioAdaptiveResamplingEnabled();
    const bufferKey = `${settings.startSeconds}:${settings.maxSeconds}:${settings.capacitySeconds}`;
    const key = `${bufferKey}:${adaptiveEnabled ? 1 : 0}`;
    if (!force && key === this.appliedSettingsKey) return;
    const previousBufferKey = this.appliedSettingsKey ? this.appliedSettingsKey.split(":").slice(0, 3).join(":") : "";
    const resetForSettingChange = !!this.appliedSettingsKey && previousBufferKey !== bufferKey;
    this.resampler.setEnabled(adaptiveEnabled);
    this.adaptiveResampleRatio = this.resampler.ratio;
    this.appliedSettingsKey = key;
    if (this.nodeMode === "worklet" && this.node && this.node.port) {
      this.node.port.postMessage({
        type: "config",
        startSeconds: settings.startSeconds,
        maxSeconds: settings.maxSeconds,
        adaptiveEnabled,
        forceRefill: false
      });
      if (resetForSettingChange) this.clear();
    }
    if (this.context && this.nodeMode !== "worklet") {
      this.ensureBufferForRate(this.context.sampleRate);
      if (resetForSettingChange) this.clear();
    }
  }

  enqueue(samples, inputRate, channels = 1) {
    if (!samples || samples.length === 0) return;
    this.unlock();
    const rate = this.context ? this.context.sampleRate : inputRate;
    this.applySettings();
    if (this.nodeMode !== "worklet") this.ensureBufferForRate(rate);
    const safeChannels = Math.max(1, channels || 1);
    const resampled = resampleInterleaved(samples, inputRate, rate, safeChannels);
    const stereo = toStereoInterleaved(resampled, safeChannels);
    if (this.nodeMode === "worklet" && this.node && this.node.port) {
      this.workletBufferedFrames += Math.floor(stereo.length / 2);
      this.node.port.postMessage({ type: "samples", samples: stereo }, [stereo.buffer]);
      return;
    }
    const settings = getAudioBufferSettings();
    if (this.bufferedDurationSeconds(rate) > settings.maxSeconds) {
      const targetFrames = Math.max(0, Math.floor(rate * Math.max(settings.startSeconds, settings.maxSeconds * 0.62)));
      const dropped = this.dropOldestSamples(this.count - targetFrames * 2);
      if (!isAudioTransitionGraceActive()) {
        state.audioOutputDrops++;
        noteLinkQualityEvent("audio", Math.max(1, Math.floor(dropped / 2)));
        logDiagnostic("audio-output-drop", `Audio trim #${state.audioOutputDrops}; ${Math.floor(dropped / 2)} frames, buffer ${formatDurationMs(this.bufferedDurationSeconds(rate) * 1000)}`);
      }
    }
    this.write(stereo);
  }

  process(leftOutput, rightOutput) {
    if (leftOutput) leftOutput.fill(0);
    if (rightOutput) rightOutput.fill(0);
    const rate = this.context ? this.context.sampleRate : 0;
    if (this.pendingStart) {
      const settings = getAudioBufferSettings();
      if (this.bufferedDurationSeconds(rate) < settings.startSeconds) {
        if (this.outputStarted && rate > 0 && state.audioLastPacketAt && performance.now() - state.audioLastPacketAt < 1000 && !isAudioTransitionGraceActive()) {
          state.audioOutputUnderruns++;
          noteAudioOutputStarvation();
          noteLinkQualityEvent("audio");
          logDiagnostic("audio-output-underrun", `Audio underrun #${state.audioOutputUnderruns}; buffer ${formatDurationMs(this.bufferedDurationSeconds(rate) * 1000)}, target ${formatDurationMs(settings.startSeconds * 1000)}`);
        }
        return;
      }
      this.pendingStart = false;
      this.outputStarted = true;
    }
    this.read(leftOutput, rightOutput);
    if (this.count === 0) this.pendingStart = true;
  }

  bufferedDurationSeconds(rate) {
    if (!rate) return 0;
    if (this.nodeMode === "worklet") return this.workletBufferedFrames / rate;
    return (this.count / 2) / rate;
  }

  bufferedDurationMs() {
    const rate = this.context ? this.context.sampleRate : 0;
    return this.bufferedDurationSeconds(rate) * 1000;
  }

  status() {
    const settings = getAudioBufferSettings();
    return {
      mode: this.nodeMode || "idle",
      bufferedMs: this.bufferedDurationMs(),
      targetMs: settings.startSeconds * 1000,
      unlocked: this.unlocked,
      outputStarted: this.outputStarted,
      adaptiveRatio: this.adaptiveResampleRatio,
      adaptiveEnabled: getAudioAdaptiveResamplingEnabled()
    };
  }

  isUnderPressure(expectedMs) {
    if (!this.outputStarted) return false;
    const status = this.status();
    const expected = Math.max(20, Number(expectedMs) || 0);
    const limit = Math.max(expected * 1.25, status.targetMs * 0.5);
    return status.bufferedMs <= limit;
  }

  clear() {
    if (this.nodeMode === "worklet" && this.node && this.node.port) {
      this.workletBufferedFrames = 0;
      this.node.port.postMessage({ type: "clear" });
      this.pendingStart = true;
      this.outputStarted = false;
      this.resampler.reset();
      this.adaptiveResampleRatio = 1;
      return;
    }
    this.readIndex = 0;
    this.writeIndex = 0;
    this.count = 0;
    this.pendingStart = true;
    this.outputStarted = false;
    this.resampler.reset();
    this.adaptiveResampleRatio = 1;
  }

  ensureBufferForRate(rate, force = false) {
    if (!rate) return;
    const settings = getAudioBufferSettings();
    const capacitySeconds = Math.max(settings.capacitySeconds, settings.maxSeconds + 0.04);
    const capacity = Math.max(4096, Math.ceil(rate * capacitySeconds) * 2);
    if (!force && this.buffer.length === capacity && this.appliedCapacitySeconds === capacitySeconds) return;
    this.buffer = new Float32Array(capacity);
    this.appliedCapacitySeconds = capacitySeconds;
    this.clear();
  }

  dropOldestSamples(drop) {
    const evenDrop = Math.min(this.count, Math.max(0, drop + (drop % 2)));
    if (evenDrop <= 0 || this.buffer.length === 0) return 0;
    this.readIndex = (this.readIndex + evenDrop) % this.buffer.length;
    this.count -= evenDrop;
    this.pendingStart = true;
    this.resampler.resetReadPosition();
    return evenDrop;
  }

  write(samples) {
    if (!samples || samples.length === 0 || this.buffer.length === 0) return;
    const evenLength = samples.length - (samples.length % 2);
    const overflow = Math.max(0, this.count + evenLength - this.buffer.length);
    if (overflow > 0) {
      const dropped = this.dropOldestSamples(overflow);
      const droppedFrames = Math.floor(dropped / 2);
      if (!isAudioTransitionGraceActive()) {
        state.audioOutputDrops++;
        noteLinkQualityEvent("audio", droppedFrames || 1);
        logDiagnostic("audio-output-write-drop", `Audio write drop #${state.audioOutputDrops}; ${droppedFrames} frames`);
      }
    }
    const available = this.buffer.length - this.count;
    const count = Math.min(evenLength, available - (available % 2));
    if (count <= 0) return;
    const first = Math.min(count, this.buffer.length - this.writeIndex);
    this.buffer.set(samples.subarray(0, first), this.writeIndex);
    if (count > first) this.buffer.set(samples.subarray(first, count), 0);
    this.writeIndex = (this.writeIndex + count) % this.buffer.length;
    this.count += count;
  }

  read(leftOutput, rightOutput) {
    if (!leftOutput || !rightOutput || leftOutput.length === 0 || rightOutput.length === 0 || this.buffer.length === 0) return;
    const rate = this.context ? this.context.sampleRate : 0;
    const settings = getAudioBufferSettings();
    const frames = Math.min(leftOutput.length, rightOutput.length);
    const result = this.resampler.readStereo({
      buffer: this.buffer,
      readIndex: this.readIndex,
      count: this.count,
      leftOutput,
      rightOutput,
      frames,
      adaptiveEnabled: getAudioAdaptiveResamplingEnabled(),
      pendingStart: this.pendingStart,
      outputStarted: this.outputStarted,
      bufferedSeconds: this.bufferedDurationSeconds(rate),
      targetSeconds: settings.startSeconds
    });
    if (result.consumedSamples > 0) {
      this.readIndex = (this.readIndex + result.consumedSamples) % this.buffer.length;
      this.count -= result.consumedSamples;
    }
    this.adaptiveResampleRatio = this.resampler.ratio;
  }
}
