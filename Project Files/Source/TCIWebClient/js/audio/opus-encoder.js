/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

class WebCodecsOpusEncoder {
  constructor() {
    this.generation = 0;
    this.encoder = null;
    this.sampleRate = 0;
    this.channels = 0;
    this.settingsKey = "";
    this.timestampUs = 0;
    this.pendingFrames = [];
    this.dtxFrame = null;
    this.chain = Promise.resolve();
    this.failed = false;
    this.warnedUnavailable = false;
    this.warnedFailure = false;
  }

  encode(interleaved, sampleRate, channels, chronoFrame, settings) {
    const generation = this.generation;
    this.chain = this.chain
      .catch(() => undefined)
      .then(() => this.encodePacket(interleaved, sampleRate, channels, chronoFrame, settings, generation));
    return this.chain;
  }

  async encodePacket(interleaved, sampleRate, channels, chronoFrame, settings, generation) {
    if (generation !== this.generation) return;
    if (!interleaved || interleaved.length === 0 || !chronoFrame) return;
    // DTX can consume silent frames without producing an output callback.
    const dtx = settings && settings.dtx;
    const pendingCount = dtx && this.encoder ? this.encoder.encodeQueueSize : this.pendingFrames.length;
    if (pendingCount >= TX_MAX_PENDING_OPUS_FRAMES) {
      state.txAudioLastError = "opus encoder backlog";
      logDiagnostic("tx-opus-backlog", `TX Opus backlog; dropping chrono at ${pendingCount} pending frames`);
      return;
    }
    const ready = await this.ensure(sampleRate, channels, settings, generation);
    if (generation !== this.generation) return;
    if (!ready) {
      abortTxAudio("TX Opus encode is unavailable in this browser");
      return;
    }
    const frames = Math.floor(interleaved.length / Math.max(1, channels));
    if (frames <= 0) return;
    const packed = toPlanarFloat32(interleaved, channels);
    const durationUs = Math.max(1, Math.round(frames * 1000000 / sampleRate));
    const audioData = new AudioData({
      format: "f32-planar",
      sampleRate,
      numberOfFrames: frames,
      numberOfChannels: channels,
      timestamp: this.timestampUs,
      duration: durationUs,
      data: packed
    });
    const pending = { chronoFrame, sampleRate, channels, durationUs, remainingUs: durationUs, scalarSampleCount: interleaved.length };
    if (dtx) this.dtxFrame = pending;
    else this.pendingFrames.push(pending);
    this.timestampUs += durationUs;
    try {
      this.encoder.encode(audioData);
    } finally {
      audioData.close();
    }
  }

  async ensure(sampleRate, channels, settings, generation) {
    if (!("AudioEncoder" in window) || !("AudioData" in window) || !("EncodedAudioChunk" in window)) {
      if (!this.warnedUnavailable) {
        log("TX Opus encode needs WebCodecs AudioEncoder. Use a browser with Opus encode support for remote TX.");
        this.warnedUnavailable = true;
      }
      this.failed = true;
      return false;
    }
    const audioSettings = settings || getAudioSettingsLikeCSharp().opus || {};
    const bitrate = clamp(Number.isFinite(Number(audioSettings.bitrate)) ? Number(audioSettings.bitrate) : 64000, 6000, 512000);
    const frameDurationUs = Math.max(2500, Math.round(normalizeOpusFrameMs(Number(audioSettings.frameMs) || 20) * 1000));
    const complexity = Number.isFinite(Number(audioSettings.complexity)) ? clamp(Number(audioSettings.complexity), 0, 10) : 10;
    const packetLoss = Number.isFinite(Number(audioSettings.packetLoss)) ? clamp(Number(audioSettings.packetLoss), 0, 100) : 0;
    const bitrateMode = audioSettings.vbr === false ? "constant" : "variable";
    const selectedBandwidth = normalizeOpusText(audioSettings.bandwidth, "auto", ["auto", "narrowband", "mediumband", "wideband", "superwideband", "fullband"]);
    const opusConfig = {
      format: "opus",
      signal: normalizeOpusText(audioSettings.signal, "auto", ["auto", "voice", "music"]),
      application: normalizeOpusText(audioSettings.application, "audio", ["voip", "audio", "lowdelay"]),
      frameDuration: frameDurationUs,
      complexity,
      packetlossperc: packetLoss,
      useinbandfec: !!audioSettings.fec,
      usedtx: !!audioSettings.dtx
    };
    const selectedOpusSettings = {
      application: opusConfig.application,
      signal: opusConfig.signal,
      bandwidth: selectedBandwidth,
      bitrate,
      vbr: audioSettings.vbr !== false,
      cvbr: !!audioSettings.cvbr,
      complexity,
      frameMs: frameDurationUs / 1000,
      fec: !!audioSettings.fec,
      dtx: !!audioSettings.dtx,
      packetLoss
    };
    const settingsKey = JSON.stringify({ sampleRate, channels, bitrate, bitrateMode, opus: opusConfig, selectedOpusSettings });
    if (this.encoder && this.sampleRate === sampleRate && this.channels === channels && this.settingsKey === settingsKey && !this.failed) return true;
    this.close();
    this.failed = false;
    this.sampleRate = sampleRate;
    this.channels = channels;
    this.settingsKey = settingsKey;
    const fullConfig = {
      codec: "opus",
      sampleRate,
      numberOfChannels: channels,
      bitrate,
      bitrateMode,
      opus: opusConfig
    };
    const fullNoModeConfig = {
      codec: "opus",
      sampleRate,
      numberOfChannels: channels,
      bitrate,
      opus: opusConfig
    };
    const candidates = [fullConfig, fullNoModeConfig];
    let config = null;
    if (AudioEncoder.isConfigSupported) {
      for (let index = 0; index < candidates.length; index++) {
        try {
          const support = await AudioEncoder.isConfigSupported(candidates[index]);
          if (generation !== this.generation) return false;
          if (support && support.supported) {
            config = candidates[index];
            break;
          }
        } catch {
        }
      }
      if (generation !== this.generation) return false;
      if (!config) {
        this.failed = true;
        log("This browser reports that TX Opus encode with the selected RX Opus settings is unsupported.");
        return false;
      }
    } else {
      config = fullConfig;
    }
    try {
      this.encoder = new AudioEncoder({
        output: (chunk) => this.onOutput(chunk),
        error: (error) => this.onError(error)
      });
      this.encoder.configure(config);
      state.txAudioLastError = "none";
      if (!state.txOpusLoggedEncode) {
        const modeText = config === fullConfig ? "full" : "full without bitrate mode";
        log(`WebCodecs TX Opus encoder ready (${sampleRate} Hz, ${channels} ch, ${bitrate} bit/s, ${frameDurationUs / 1000} ms, ${opusConfig.application}/${opusConfig.signal}, ${selectedBandwidth}, VBR ${boolText(selectedOpusSettings.vbr)}, CVBR ${boolText(selectedOpusSettings.cvbr)}, FEC ${boolText(selectedOpusSettings.fec)}, DTX ${boolText(selectedOpusSettings.dtx)}, ${modeText} settings).`);
        state.txOpusLoggedEncode = true;
      }
      return true;
    } catch (error) {
      for (let index = candidates.indexOf(config) + 1; index < candidates.length; index++) {
        try {
          this.encoder = new AudioEncoder({
            output: (chunk) => this.onOutput(chunk),
            error: (encodeError) => this.onError(encodeError)
          });
          this.encoder.configure(candidates[index]);
          state.txAudioLastError = "none";
          return true;
        } catch {
          if (this.encoder) {
            try { this.encoder.close(); } catch {}
            this.encoder = null;
          }
        }
      }
      this.reportFailure(error);
      return false;
    }
  }

  onOutput(chunk) {
    const pending = this.dtxFrame || this.pendingFrames[0];
    if (!pending || !chunk) return;
    const payload = new Uint8Array(chunk.byteLength || 0);
    try {
      chunk.copyTo(payload);
    } catch (error) {
      this.reportFailure(error);
      return;
    }
    const chunkDurationUs = Number.isFinite(Number(chunk.duration)) && Number(chunk.duration) > 0 ? Math.round(Number(chunk.duration)) : pending.remainingUs || pending.durationUs;
    if (!this.dtxFrame) {
      pending.remainingUs = Math.max(0, (pending.remainingUs || pending.durationUs) - chunkDurationUs);
      if (pending.remainingUs <= 1000) this.pendingFrames.shift();
    }
    if (!payload.length) return;
    const samplesPerChannel = Math.max(1, Math.round(chunkDurationUs * pending.sampleRate / 1000000));
    const scalarSampleCount = pending.scalarSampleCount || pending.chronoFrame.length || (samplesPerChannel * Math.max(1, pending.channels || 1));
    const framePayload = buildTxOpusPayload(pending.chronoFrame, payload, pending.sampleRate, pending.channels, scalarSampleCount);
    state.txAudioLastFormat = 10;
    sendBinaryFrame(framePayload, true);
  }

  onError(error) {
    this.reportFailure(error);
    abortTxAudio("TX Opus encoder failed");
  }

  reportFailure(error) {
    this.failed = true;
    state.txAudioLastError = error && error.message ? error.message : String(error || "Opus encoder failed");
    if (!this.warnedFailure) {
      log(`TX Opus encode failed: ${state.txAudioLastError}.`);
      this.warnedFailure = true;
    }
    this.close();
  }

  reset() {
    this.generation++;
    this.close();
    this.sampleRate = 0;
    this.channels = 0;
    this.timestampUs = 0;
    this.pendingFrames = [];
    this.chain = Promise.resolve();
    this.failed = false;
    this.warnedFailure = false;
  }

  close() {
    if (this.encoder) {
      try { this.encoder.close(); } catch {}
    }
    this.encoder = null;
    this.pendingFrames = [];
    this.dtxFrame = null;
  }
}
