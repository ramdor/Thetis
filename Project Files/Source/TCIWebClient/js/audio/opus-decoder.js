/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

class WebCodecsOpusDecoder {
  constructor() {
    this.generation = 0;
    this.decoder = null;
    this.mediaSourceDecoder = new NativeOpusMediaSourceFallback(this);
    this.sampleRate = 0;
    this.channels = 0;
    this.timestampUs = 0;
    this.chain = Promise.resolve();
    this.failed = false;
    this.warnedUnavailable = false;
    this.warnedFailure = false;
    this.warnedNoOutput = false;
    this.warnedFallback = false;
    this.queuedPackets = 0;
    this.droppedPackets = 0;
    this.mode = "";
    this.webCodecsRejected = false;
  }

  decode(payload, sampleRate, channels, samplesPerChannel) {
    if (this.queuedPackets >= OPUS_MAX_DECODE_QUEUE) {
      this.droppedPackets++;
      noteLinkQualityEvent("audio");
      state.opusDecoderStatus = `queue drop ${this.droppedPackets}`;
      logDiagnostic("opus-queue-drop", `Opus queue drop #${this.droppedPackets}; queued ${this.queuedPackets}`);
      return Promise.resolve();
    }
    this.queuedPackets++;
    const enqueuedAt = performance.now();
    const generation = this.generation;
    this.chain = this.chain
      .catch(() => undefined)
      .then(() => this.decodePacket(payload, sampleRate, channels, samplesPerChannel, enqueuedAt, generation))
      .finally(() => {
        if (generation === this.generation) this.queuedPackets = Math.max(0, this.queuedPackets - 1);
      });
    return this.chain;
  }

  async decodePacket(payload, sampleRate, channels, samplesPerChannel, enqueuedAt, generation) {
    if (generation !== this.generation) return;
    if (!payload || payload.length === 0) return;
    if (enqueuedAt && performance.now() - enqueuedAt > OPUS_MAX_PACKET_AGE_MS) {
      this.droppedPackets++;
      noteLinkQualityEvent("audio");
      state.opusDecoderStatus = `stale drop ${this.droppedPackets}`;
      logDiagnostic("opus-stale-drop", `Opus stale drop #${this.droppedPackets}; age ${formatDurationMs(performance.now() - enqueuedAt)}`);
      return;
    }
    if (!await this.ensure(sampleRate, channels, generation) || generation !== this.generation) return;
    if (this.mode === "webcodecs") {
      if (this.decodeWebCodecsPacket(payload, sampleRate, samplesPerChannel)) return;
      if (!await this.ensureMediaSourceFallback(sampleRate, channels) || generation !== this.generation) return;
    }
    this.decodeMediaSourcePacket(payload, sampleRate, channels, samplesPerChannel);
  }

  decodeWebCodecsPacket(payload, sampleRate, samplesPerChannel) {
    try {
      const durationUs = this.estimateDurationUs(sampleRate, samplesPerChannel);
      const chunk = new EncodedAudioChunk({
        type: "key",
        timestamp: this.timestampUs,
        duration: durationUs,
        data: payload
      });
      this.timestampUs += durationUs;
      this.decoder.decode(chunk);
      return true;
    } catch (error) {
      this.webCodecsRejected = true;
      this.closeWebCodecs();
      state.opusLastError = error && error.message ? error.message : String(error || "WebCodecs decode failed");
      state.opusDecoderStatus = "fallback check";
      return false;
    }
  }

  decodeMediaSourcePacket(payload, sampleRate, channels, samplesPerChannel) {
    this.mediaSourceDecoder.decode(payload, sampleRate, channels, samplesPerChannel);
  }

  async ensure(sampleRate, channels, generation) {
    state.opusConfiguredRate = sampleRate;
    state.opusConfiguredChannels = channels;

    if (this.mode === "webcodecs" && this.decoder && this.sampleRate === sampleRate && this.channels === channels && !this.failed) return true;
    if (this.mode === "media-source" && this.mediaSourceDecoder.isReady(sampleRate, channels) && !this.failed) return true;

    if (!this.webCodecsRejected && "AudioDecoder" in window && "EncodedAudioChunk" in window) {
      const webCodecsReady = await this.ensureWebCodecs(sampleRate, channels, generation);
      if (generation !== this.generation) return false;
      if (webCodecsReady) return true;
    } else if (!("AudioDecoder" in window) || !("EncodedAudioChunk" in window)) {
      state.opusSupport = "no-webcodecs";
      state.opusDecoderStatus = "fallback check";
      state.opusLastError = "AudioDecoder missing";
    }

    return await this.ensureMediaSourceFallback(sampleRate, channels);
  }

  async ensureWebCodecs(sampleRate, channels, generation) {
    this.closeWebCodecs();
    this.mediaSourceDecoder.close();
    this.failed = false;
    this.mode = "webcodecs";
    this.sampleRate = sampleRate;
    this.channels = channels;

    const config = { codec: "opus", sampleRate, numberOfChannels: channels };
    state.opusDecoderStatus = "support check";
    log(`Trying WebCodecs Opus decoder (${sampleRate} Hz, ${channels} ch).`);
    if (AudioDecoder.isConfigSupported) {
      try {
        const support = await AudioDecoder.isConfigSupported(config);
        if (generation !== this.generation) return false;
        state.opusSupport = support && support.supported ? "webcodecs" : "webcodecs-no";
        log(`WebCodecs Opus support: ${support && support.supported ? "yes" : "no"}.`);
        if (!support || !support.supported) {
          state.opusDecoderStatus = "fallback check";
          state.opusLastError = "unsupported WebCodecs config";
          this.webCodecsRejected = true;
          return false;
        }
      } catch {
        if (generation !== this.generation) return false;
        state.opusSupport = "webcodecs-check-failed";
        state.opusLastError = "support check failed";
        log("Could not check WebCodecs Opus support; trying decoder anyway.");
      }
    } else {
      state.opusSupport = "webcodecs-unchecked";
    }

    try {
      this.decoder = new AudioDecoder({
        output: (audioData) => this.onOutput(audioData),
        error: (error) => this.onError(error)
      });
      this.decoder.configure(config);
      state.opusDecoderStatus = "configured";
      state.opusLastError = "none";
      log(`WebCodecs Opus decoder ready (${sampleRate} Hz, ${channels} ch).`);
      return true;
    } catch (error) {
      state.opusLastError = error && error.message ? error.message : String(error || "WebCodecs configure failed");
      state.opusDecoderStatus = "fallback check";
      this.webCodecsRejected = true;
      this.closeWebCodecs();
      return false;
    }
  }

  async ensureMediaSourceFallback(sampleRate, channels) {
    this.closeWebCodecs();
    this.failed = false;
    this.mode = "media-source";
    this.sampleRate = sampleRate;
    this.channels = channels;

    const ready = await this.mediaSourceDecoder.ensure(sampleRate, channels);
    if (!ready) {
      state.opusSupport = "media-source-unavailable";
      state.opusDecoderStatus = "unavailable";
      if (!state.opusLastError || state.opusLastError === "none") state.opusLastError = "MediaSource Opus unavailable";
      if (!this.warnedUnavailable) {
        log("Opus decode needs WebCodecs or MediaSource WebM Opus support; switch audio codec to pcm in this browser.");
        this.warnedUnavailable = true;
      }
      this.failed = true;
      return false;
    }

    state.opusSupport = "media-source";
    state.opusDecoderStatus = "configured";
    state.opusLastError = "none";
    if (!this.warnedFallback) {
      log(`Using continuous MediaSource WebM Opus fallback for RX Opus (${sampleRate} Hz, ${channels} ch).`);
      this.warnedFallback = true;
    }
    return true;
  }

  onOutput(audioData) {
    try {
      const decoded = audioDataToInterleavedFloat32(audioData);
      const samples = decoded.samples;
      const channels = decoded.channels;
      const sampleRate = audioData.sampleRate || this.sampleRate;
      if (samples.length) this.onDecodedPcm(samples, sampleRate, channels);
    } finally {
      audioData.close();
    }
  }

  onDecodedPcm(samples, sampleRate, channels) {
    if (!samples || !samples.length) {
      this.reportNoOutput();
      return;
    }
    state.opusDecodedBlocks++;
    state.opusDecodedSamples += samples.length;
    state.opusDecoderStatus = "decoded";
    state.opusLastError = "none";
    if (!state.opusLoggedDecode) {
      log(`Opus decoded via ${this.decoderName()} (${samples.length} scalar samples, ${channels} ch at ${sampleRate} Hz).`);
      state.opusLoggedDecode = true;
    }
    handleDecodedAudio(samples, sampleRate, channels);
  }

  onError(error) {
    this.webCodecsRejected = true;
    this.reportFailure(error);
  }

  reportFailure(error) {
    this.failed = true;
    this.closeWebCodecs();
    if (this.mode === "media-source") this.mediaSourceDecoder.close();
    state.opusDecoderStatus = "failed";
    state.opusLastError = error && error.message ? error.message : String(error || "unknown error");
    if (!this.warnedFailure) {
      const message = state.opusLastError;
      log(`${this.decoderName()} Opus decode failed: ${message}. Switch audio codec to pcm if audio is silent.`);
      this.warnedFailure = true;
    }
  }

  reportNoOutput() {
    state.opusDecoderStatus = "no output";
    state.opusLastError = "no PCM output";
    if (!this.warnedNoOutput) {
      log("Opus packet decoded with no PCM output. If this repeats, switch audio codec to pcm.");
      this.warnedNoOutput = true;
    }
  }

  resetWarnings() {
    this.warnedUnavailable = false;
    this.warnedFailure = false;
    this.warnedNoOutput = false;
    this.warnedFallback = false;
  }

  reset() {
    this.generation++;
    this.closeWebCodecs();
    this.mediaSourceDecoder.close();
    this.sampleRate = 0;
    this.channels = 0;
    this.timestampUs = 0;
    this.chain = Promise.resolve();
    this.failed = false;
    this.queuedPackets = 0;
    this.droppedPackets = 0;
    this.mode = "";
    this.webCodecsRejected = false;
    this.resetWarnings();
  }

  estimateDurationUs(sampleRate, samplesPerChannel) {
    if (sampleRate > 0 && samplesPerChannel > 0) {
      return Math.max(1, Math.round((samplesPerChannel * 1000000) / sampleRate));
    }
    const frameMs = normalizeOpusFrameMs(20);
    return Math.round(frameMs * 1000);
  }

  decoderName() {
    return this.mode === "media-source" ? "MediaSource fallback" : "WebCodecs";
  }

  close() {
    this.closeWebCodecs();
    this.mediaSourceDecoder.close();
  }

  closeWebCodecs() {
    if (this.decoder) {
      try { this.decoder.close(); } catch {}
    }
    this.decoder = null;
  }
}

class NativeOpusMediaSourceFallback {
  constructor(owner) {
    this.owner = owner;
    this.mediaSource = null;
    this.sourceBuffer = null;
    this.audioElement = null;
    this.objectUrl = "";
    this.context = null;
    this.sourceNode = null;
    this.processorNode = null;
    this.sampleRate = 0;
    this.channels = 0;
    this.mimeType = "";
    this.ready = false;
    this.opening = null;
    this.appendQueue = [];
    this.packetTimeMs = 0;
    this.warnedPlay = false;
    this.seenPcm = false;
    this.lastTrimAt = 0;
    this.maxQueuedSegments = 96;
  }

  isReady(sampleRate, channels) {
    return this.ready && this.sourceBuffer && this.mediaSource && this.mediaSource.readyState === "open" && this.sampleRate === sampleRate && this.channels === channels;
  }

  async ensure(sampleRate, channels) {
    if (this.isReady(sampleRate, channels)) return true;
    this.close();
    this.sampleRate = sampleRate;
    this.channels = Math.max(1, Math.min(2, channels || 1));
    this.mimeType = this.selectMimeType();
    if (!this.mimeType) {
      state.opusLastError = "MediaSource WebM Opus unsupported";
      return false;
    }
    const MediaSourceClass = window.MediaSource || window.ManagedMediaSource;
    if (!MediaSourceClass) {
      state.opusLastError = "MediaSource missing";
      return false;
    }
    const generation = this.owner.generation;
    try {
      this.audioElement = document.createElement("audio");
      this.audioElement.preload = "auto";
      this.audioElement.autoplay = true;
      this.audioElement.playsInline = true;
      this.mediaSource = new MediaSourceClass();
      this.objectUrl = URL.createObjectURL(this.mediaSource);
      this.audioElement.src = this.objectUrl;
      const mediaSource = this.mediaSource;
      await this.openMediaSource();
      if (mediaSource !== this.mediaSource) return false;
      this.sourceBuffer = this.mediaSource.addSourceBuffer(this.mimeType);
      this.sourceBuffer.addEventListener("updateend", () => this.onUpdateEnd());
      this.sourceBuffer.addEventListener("error", () => this.fail("SourceBuffer error"));
      try { this.sourceBuffer.mode = "segments"; } catch {}
      await this.createAudioGraph(mediaSource);
      if (mediaSource !== this.mediaSource) return false;
      this.ready = true;
      this.appendBytes(this.buildWebMInitSegment(sampleRate, this.channels));
      this.tryStartPlayback();
      return true;
    } catch (error) {
      if (generation !== this.owner.generation) return false;
      state.opusLastError = error && error.message ? error.message : String(error || "MediaSource setup failed");
      this.close();
      return false;
    }
  }

  selectMimeType() {
    const MediaSourceClass = window.MediaSource || window.ManagedMediaSource;
    if (!MediaSourceClass || !MediaSourceClass.isTypeSupported) return "";
    const candidates = [
      'audio/webm; codecs="opus"',
      'audio/webm;codecs="opus"',
      'audio/webm; codecs=opus'
    ];
    for (let index = 0; index < candidates.length; index++) {
      if (MediaSourceClass.isTypeSupported(candidates[index])) return candidates[index];
    }
    return "";
  }

  openMediaSource() {
    if (this.mediaSource.readyState === "open") return Promise.resolve();
    if (this.opening) return this.opening;
    const mediaSource = this.mediaSource;
    this.opening = new Promise((resolve, reject) => {
      const cleanup = () => {
        mediaSource.removeEventListener("sourceopen", opened);
        mediaSource.removeEventListener("error", failed);
      };
      const opened = () => {
        cleanup();
        resolve();
      };
      const failed = () => {
        cleanup();
        reject(new Error("MediaSource open failed"));
      };
      this.mediaSource.addEventListener("sourceopen", opened, { once: true });
      this.mediaSource.addEventListener("error", failed, { once: true });
    });
    return this.opening;
  }

  async createAudioGraph(mediaSource) {
    const AudioContextClass = window.AudioContext || window.webkitAudioContext;
    if (!AudioContextClass) throw new Error("AudioContext missing");
    if (state.audioOut) {
      try { await state.audioOut.unlock(); } catch {}
    }
    if (mediaSource !== this.mediaSource) return;
    this.context = state.audioOut && state.audioOut.context ? state.audioOut.context : new AudioContextClass();
    try { await this.context.resume(); } catch {}
    if (mediaSource !== this.mediaSource) return;
    this.sourceNode = this.context.createMediaElementSource(this.audioElement);
    this.processorNode = this.context.createScriptProcessor(2048, this.channels, 2);
    this.processorNode.onaudioprocess = (event) => this.onAudioProcess(event);
    this.sourceNode.connect(this.processorNode);
    this.processorNode.connect(this.context.destination);
  }

  decode(payload, sampleRate, channels, samplesPerChannel) {
    if (!this.isReady(sampleRate, Math.max(1, Math.min(2, channels || 1)))) return;
    const packet = payload instanceof Uint8Array ? payload : new Uint8Array(payload);
    const segment = this.buildWebMMediaSegment(packet, sampleRate, samplesPerChannel);
    this.appendBytes(segment);
    this.tryStartPlayback();
  }

  appendBytes(bytes) {
    if (!bytes || !bytes.length || !this.sourceBuffer) return;
    if (this.appendQueue.length >= this.maxQueuedSegments) {
      this.appendQueue.shift();
      this.owner.droppedPackets++;
      noteLinkQualityEvent("audio");
      state.opusDecoderStatus = `media queue drop ${this.owner.droppedPackets}`;
      logDiagnostic("opus-media-queue-drop", `Opus MediaSource queue drop #${this.owner.droppedPackets}; queued ${this.appendQueue.length}`);
    }
    this.appendQueue.push(bytes);
    this.pumpAppendQueue();
  }

  pumpAppendQueue() {
    if (!this.sourceBuffer || this.sourceBuffer.updating || !this.appendQueue.length) return;
    const bytes = this.appendQueue.shift();
    try {
      const arrayBuffer = bytes.buffer.slice(bytes.byteOffset, bytes.byteOffset + bytes.byteLength);
      this.sourceBuffer.appendBuffer(arrayBuffer);
      state.opusDecoderStatus = "media append";
    } catch (error) {
      this.appendQueue.unshift(bytes);
      this.recoverAppendError(error);
    }
  }

  onUpdateEnd() {
    this.syncPlaybackPosition();
    this.trimBufferedMedia();
    this.pumpAppendQueue();
  }

  recoverAppendError(error) {
    if (!this.sourceBuffer || this.sourceBuffer.updating) return;
    const now = performance.now();
    if (now - this.lastTrimAt < 250) {
      this.fail(error);
      return;
    }
    this.lastTrimAt = now;
    try {
      const cut = Math.max(0, this.audioElement.currentTime - 0.25);
      if (cut > 0) {
        this.sourceBuffer.remove(0, cut);
        return;
      }
    } catch {}
    this.fail(error);
  }

  syncPlaybackPosition() {
    if (!this.audioElement) return;
    const ranges = this.audioElement.buffered;
    if (!ranges || ranges.length === 0) return;
    const last = ranges.length - 1;
    const start = ranges.start(last);
    const end = ranges.end(last);
    if (!(end > start)) return;
    const settings = getAudioBufferSettings();
    const target = clamp(settings.startSeconds * 0.5, 0.04, 0.16);
    const maxAhead = Math.max(target + 0.08, Math.min(settings.maxSeconds * 0.75, 0.35));
    let current = this.audioElement.currentTime;
    if (!Number.isFinite(current) || current < start || current > end) current = Math.max(start, end - target);
    const ahead = end - current;
    if (ahead > maxAhead) current = Math.max(start, end - target);
    try {
      if (Math.abs(this.audioElement.currentTime - current) > 0.025) this.audioElement.currentTime = current;
    } catch {}
    this.tryStartPlayback();
  }

  trimBufferedMedia() {
    if (!this.sourceBuffer || this.sourceBuffer.updating || !this.audioElement) return;
    if (this.appendQueue.length) return;
    const now = performance.now();
    if (now - this.lastTrimAt < 1000) return;
    const cut = this.audioElement.currentTime - 1.0;
    if (!(cut > 1.0)) return;
    try {
      const ranges = this.audioElement.buffered;
      if (ranges && ranges.length && ranges.start(0) < cut) {
        this.lastTrimAt = now;
        this.sourceBuffer.remove(0, cut);
      }
    } catch {}
  }

  tryStartPlayback() {
    if (!this.audioElement) return;
    try {
      const result = this.audioElement.play();
      if (result && result.catch) {
        result.catch((error) => {
          if (!this.warnedPlay) {
            state.opusLastError = error && error.message ? error.message : String(error || "play blocked");
            log("MediaSource Opus fallback is waiting for browser audio unlock.");
            this.warnedPlay = true;
          }
        });
      }
    } catch (error) {
      if (!this.warnedPlay) {
        state.opusLastError = error && error.message ? error.message : String(error || "play failed");
        log("MediaSource Opus fallback could not start playback yet.");
        this.warnedPlay = true;
      }
    }
  }

  onAudioProcess(event) {
    const outputBuffer = event.outputBuffer;
    for (let channel = 0; channel < outputBuffer.numberOfChannels; channel++) outputBuffer.getChannelData(channel).fill(0);
    if (!this.ready || !this.audioElement || !this.isCurrentTimeBuffered()) return;
    const inputBuffer = event.inputBuffer;
    const frames = inputBuffer.length || 0;
    const channels = Math.max(1, Math.min(inputBuffer.numberOfChannels || this.channels || 1, this.channels || 1));
    if (!frames || !channels) return;
    const samples = new Float32Array(frames * channels);
    let hasSignal = false;
    for (let channel = 0; channel < channels; channel++) {
      const input = inputBuffer.getChannelData(channel);
      for (let frame = 0; frame < frames; frame++) {
        const sample = input[frame] || 0;
        samples[frame * channels + channel] = sample;
        if (sample > 0.0000001 || sample < -0.0000001) hasSignal = true;
      }
    }
    if (!hasSignal && !this.seenPcm) return;
    this.seenPcm = true;
    this.owner.onDecodedPcm(samples, this.context.sampleRate || this.sampleRate, channels);
  }

  isCurrentTimeBuffered() {
    if (!this.audioElement) return false;
    const ranges = this.audioElement.buffered;
    if (!ranges || ranges.length === 0) return false;
    const current = this.audioElement.currentTime;
    for (let index = 0; index < ranges.length; index++) {
      if (current >= ranges.start(index) - 0.02 && current <= ranges.end(index) + 0.02) return true;
    }
    return false;
  }

  buildWebMInitSegment(sampleRate, channels) {
    const ebml = this.ebmlElement(0x1a45dfa3, this.concatUint8Arrays([
      this.ebmlUnsignedElement(0x4286, 1),
      this.ebmlUnsignedElement(0x42f7, 1),
      this.ebmlUnsignedElement(0x42f2, 4),
      this.ebmlUnsignedElement(0x42f3, 8),
      this.ebmlStringElement(0x4282, "webm"),
      this.ebmlUnsignedElement(0x4287, 4),
      this.ebmlUnsignedElement(0x4285, 2)
    ]));
    const info = this.ebmlElement(0x1549a966, this.concatUint8Arrays([
      this.ebmlUnsignedElement(0x2ad7b1, 1000000),
      this.ebmlStringElement(0x4d80, "Thetis Remote Web Client"),
      this.ebmlStringElement(0x5741, "Thetis Remote Web Client")
    ]));
    const audio = this.ebmlElement(0xe1, this.concatUint8Arrays([
      this.ebmlFloatElement(0xb5, Math.max(1, sampleRate || 48000)),
      this.ebmlUnsignedElement(0x9f, Math.max(1, Math.min(2, channels || 1)))
    ]));
    const trackEntry = this.ebmlElement(0xae, this.concatUint8Arrays([
      this.ebmlUnsignedElement(0xd7, 1),
      this.ebmlUnsignedElement(0x73c5, 1),
      this.ebmlUnsignedElement(0x83, 2),
      this.ebmlStringElement(0x86, "A_OPUS"),
      this.ebmlBinaryElement(0x63a2, this.buildOpusHeadPacket(sampleRate, channels)),
      this.ebmlUnsignedElement(0x56aa, 6500000),
      this.ebmlUnsignedElement(0x56bb, 80000000),
      audio
    ]));
    const tracks = this.ebmlElement(0x1654ae6b, trackEntry);
    return this.concatUint8Arrays([ebml, this.ebmlIdBytes(0x18538067), this.ebmlUnknownSizeBytes(8), info, tracks]);
  }

  buildWebMMediaSegment(payload, sampleRate, samplesPerChannel) {
    const durationMs = this.estimateDurationMs(sampleRate, samplesPerChannel);
    const timecode = Math.max(0, Math.round(this.packetTimeMs));
    this.packetTimeMs += durationMs;
    const block = new Uint8Array(4 + payload.length);
    block[0] = 0x81;
    block[1] = 0;
    block[2] = 0;
    block[3] = 0x80;
    block.set(payload, 4);
    const cluster = this.ebmlElement(0x1f43b675, this.concatUint8Arrays([
      this.ebmlUnsignedElement(0xe7, timecode),
      this.ebmlBinaryElement(0xa3, block)
    ]));
    return cluster;
  }

  estimateDurationMs(sampleRate, samplesPerChannel) {
    if (sampleRate > 0 && samplesPerChannel > 0) return Math.max(1, samplesPerChannel * 1000 / sampleRate);
    return normalizeOpusFrameMs(20);
  }

  buildOpusHeadPacket(sampleRate, channels) {
    const packet = new Uint8Array(19);
    packet.set(TEXT_ENCODER.encode("OpusHead"), 0);
    packet[8] = 1;
    packet[9] = Math.max(1, Math.min(2, channels || 1));
    this.writeUint16LE(packet, 10, 0);
    this.writeUint32LE(packet, 12, Math.max(1, sampleRate || 48000));
    this.writeUint16LE(packet, 16, 0);
    packet[18] = 0;
    return packet;
  }

  ebmlElement(id, payload) {
    return this.concatUint8Arrays([this.ebmlIdBytes(id), this.ebmlSizeBytes(payload.length), payload]);
  }

  ebmlUnsignedElement(id, value) {
    return this.ebmlElement(id, this.ebmlUnsignedBytes(value));
  }

  ebmlStringElement(id, value) {
    return this.ebmlElement(id, TEXT_ENCODER.encode(value));
  }

  ebmlBinaryElement(id, bytes) {
    return this.ebmlElement(id, bytes);
  }

  ebmlFloatElement(id, value) {
    const bytes = new Uint8Array(8);
    new DataView(bytes.buffer).setFloat64(0, Number(value) || 0, false);
    return this.ebmlElement(id, bytes);
  }

  ebmlIdBytes(id) {
    if (id <= 0xff) return new Uint8Array([id]);
    if (id <= 0xffff) return new Uint8Array([(id >>> 8) & 255, id & 255]);
    if (id <= 0xffffff) return new Uint8Array([(id >>> 16) & 255, (id >>> 8) & 255, id & 255]);
    return new Uint8Array([(id >>> 24) & 255, (id >>> 16) & 255, (id >>> 8) & 255, id & 255]);
  }

  ebmlSizeBytes(size) {
    const safeSize = Math.max(0, Math.floor(size || 0));
    for (let length = 1; length <= 8; length++) {
      const max = Math.pow(2, 7 * length) - 2;
      if (safeSize <= max) {
        const bytes = new Uint8Array(length);
        let value = safeSize;
        for (let index = length - 1; index >= 0; index--) {
          bytes[index] = value & 255;
          value = Math.floor(value / 256);
        }
        bytes[0] |= 1 << (8 - length);
        return bytes;
      }
    }
    throw new Error("EBML size too large");
  }

  ebmlUnknownSizeBytes(length) {
    const bytes = new Uint8Array(length);
    bytes.fill(255);
    const marker = 1 << (8 - length);
    bytes[0] = marker | (marker - 1);
    return bytes;
  }

  ebmlUnsignedBytes(value) {
    let safeValue = Math.max(0, Math.floor(value || 0));
    let length = 1;
    let limit = 256;
    while (safeValue >= limit && length < 8) {
      length++;
      limit *= 256;
    }
    const bytes = new Uint8Array(length);
    for (let index = length - 1; index >= 0; index--) {
      bytes[index] = safeValue & 255;
      safeValue = Math.floor(safeValue / 256);
    }
    return bytes;
  }

  concatUint8Arrays(arrays) {
    let length = 0;
    for (let index = 0; index < arrays.length; index++) length += arrays[index].length;
    const output = new Uint8Array(length);
    let offset = 0;
    for (let index = 0; index < arrays.length; index++) {
      output.set(arrays[index], offset);
      offset += arrays[index].length;
    }
    return output;
  }

  writeUint16LE(target, offset, value) {
    target[offset] = value & 255;
    target[offset + 1] = (value >>> 8) & 255;
  }

  writeUint32LE(target, offset, value) {
    const safeValue = Math.max(0, Math.floor(value || 0));
    target[offset] = safeValue & 255;
    target[offset + 1] = (safeValue >>> 8) & 255;
    target[offset + 2] = (safeValue >>> 16) & 255;
    target[offset + 3] = (safeValue >>> 24) & 255;
  }

  fail(error) {
    this.owner.reportFailure(error);
  }

  close() {
    this.ready = false;
    this.appendQueue = [];
    this.opening = null;
    this.packetTimeMs = 0;
    this.seenPcm = false;
    if (this.processorNode) {
      try { this.processorNode.disconnect(); } catch {}
      this.processorNode.onaudioprocess = null;
    }
    if (this.sourceNode) {
      try { this.sourceNode.disconnect(); } catch {}
    }
    if (this.audioElement) {
      try { this.audioElement.pause(); } catch {}
      try { this.audioElement.removeAttribute("src"); } catch {}
      try { this.audioElement.load(); } catch {}
    }
    if (this.mediaSource && this.mediaSource.readyState === "open") {
      try { this.mediaSource.endOfStream(); } catch {}
    }
    if (this.objectUrl) {
      try { URL.revokeObjectURL(this.objectUrl); } catch {}
    }
    this.mediaSource = null;
    this.sourceBuffer = null;
    this.audioElement = null;
    this.objectUrl = "";
    this.context = null;
    this.sourceNode = null;
    this.processorNode = null;
    this.sampleRate = 0;
    this.channels = 0;
    this.mimeType = "";
  }
}
