/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

"use strict";

const TCI_COMMAND_DEFINITIONS = Object.freeze({
  AUTHENTICATION_PINCODE: { wireName: "authentication_pincode" },
  RT: { wireName: "rt", permission: "view_status" },
  TRX_COUNT: { permission: "view_status" },
  DEVICE: { permission: null, handler: "parseDevice" },
  AUDIO_START: { permission: "listen_rx_audio" },
  AUDIO_STOP: { permission: "listen_rx_audio" },
  AUDIO_RECONFIGURE_BEGIN: { permission: "change_rx_audio" },
  AUDIO_RECONFIGURE_END: { permission: "change_rx_audio" },
  AUDIO_CODEC: { permission: "change_rx_audio", handler: "handleAudioCodec", passCommand: true },
  AUDIO_SAMPLERATE: { permission: "change_rx_audio", handler: "handleAudioSamplerate", passCommand: true },
  AUDIO_STREAM_SAMPLE_TYPE: { permission: "change_rx_audio", handler: "handleAudioStreamSampleType", passCommand: true },
  AUDIO_STREAM_CHANNELS: { permission: "change_rx_audio" },
  AUDIO_STREAM_SAMPLES: { permission: "change_rx_audio" },
  AUDIO_OPUS_APPLICATION: { permission: "change_rx_audio", handler: "handleAudioOpusSetting", passCommand: true },
  AUDIO_OPUS_SIGNAL: { permission: "change_rx_audio", handler: "handleAudioOpusSetting", passCommand: true },
  AUDIO_OPUS_BANDWIDTH: { permission: "change_rx_audio", handler: "handleAudioOpusSetting", passCommand: true },
  AUDIO_OPUS_BITRATE: { permission: "change_rx_audio", handler: "handleAudioOpusSetting", passCommand: true },
  AUDIO_OPUS_VBR: { permission: "change_rx_audio", handler: "handleAudioOpusSetting", passCommand: true },
  AUDIO_OPUS_CVBR: { permission: "change_rx_audio", handler: "handleAudioOpusSetting", passCommand: true },
  AUDIO_OPUS_COMPLEXITY: { permission: "change_rx_audio", handler: "handleAudioOpusSetting", passCommand: true },
  AUDIO_OPUS_FEC: { permission: "change_rx_audio", handler: "handleAudioOpusSetting", passCommand: true },
  AUDIO_OPUS_DTX: { permission: "change_rx_audio", handler: "handleAudioOpusSetting", passCommand: true },
  AUDIO_OPUS_PACKET_LOSS: { permission: "change_rx_audio", handler: "handleAudioOpusSetting", passCommand: true },
  AUDIO_OPUS_FRAME_MS: { permission: "change_rx_audio", handler: "handleAudioOpusSetting", passCommand: true },
  TX_STREAM_AUDIO_BUFFERING: { permission: "change_rx_audio" },
  IQ_START: { permission: "view_spectrum" },
  IQ_STOP: { permission: "view_spectrum" },
  IQ_SAMPLERATE: { permission: "change_display", handler: "handleIqSamplerate", passCommand: true },
  DISPLAY_START: { permission: "view_spectrum", handler: "parseDisplayDbmRange", handlerArgs: [true] },
  DISPLAY_STOP: { permission: "view_spectrum" },
  DISPLAY_PIXELS: { permission: "change_display" },
  DISPLAY_FRAMERATE: { permission: "change_display" },
  DISPLAY_FFTSIZE: { permission: "change_display" },
  DISPLAY_WINDOW: { permission: "change_display" },
  DISPLAY_DETECTOR: { permission: "change_display" },
  DISPLAY_AVERAGING: { permission: "change_display" },
  DISPLAY_AVERAGE_TIME: { permission: "change_display" },
  DISPLAY_ONE_HZ: { permission: "change_display" },
  DISPLAY_DELTA_MODE: { permission: "change_display" },
  DISPLAY_BLOCK_DELTA_MODE: { permission: "change_display" },
  DISPLAY_ACCURACY_MODE: { permission: "change_display" },
  DISPLAY_ADAPTIVE_BLOCKS: { permission: "change_display" },
  DISPLAY_KEYFRAME_INTERVAL: { permission: "change_display" },
  DISPLAY_QUANT_BITS: { permission: "change_display" },
  DISPLAY_PAN: { permission: "change_display", coalescedInterval: COALESCED_DISPLAY_COMMAND_INTERVAL_MS, handler: "parseDisplayPan" },
  DISPLAY_ZOOM: { permission: "change_display", coalescedInterval: COALESCED_DISPLAY_COMMAND_INTERVAL_MS, handler: "parseDisplayZoom" },
  DISPLAY_DBM_RANGE: { permission: "change_display", coalescedInterval: COALESCED_DISPLAY_COMMAND_INTERVAL_MS, handler: "parseDisplayDbmRange" },
  DDS: { coalescedInterval: COALESCED_FAST_COMMAND_INTERVAL_MS, permission: "change_frequency", handler: "parseDds" },
  IF: { coalescedInterval: COALESCED_FAST_COMMAND_INTERVAL_MS, permission: "change_frequency", handler: "parseIf" },
  VFO: { coalescedInterval: COALESCED_FAST_COMMAND_INTERVAL_MS, queryPermission: "view_status", setterPermission: "change_frequency", setterArgCount: 3, handler: "parseVfo" },
  MODULATIONS_LIST: { permission: null, handler: "parseModulationsList" },
  MODULATION: { permission: "change_mode", handler: "parseModulation" },
  CW_PITCH: { wireName: "cw_pitch", queryPermission: "view_status", handler: "parseCwPitch" },
  RX_FILTER_BAND: { coalescedInterval: COALESCED_FAST_COMMAND_INTERVAL_MS, permission: "change_rx_filter", handler: "parseFilter" },
  TRX: { permission: "tx_ptt", handler: "parseTrx" },
  RECEIVE_ONLY: { permission: null, handler: "parseReceiveOnly" },
  VFO_TX: { permission: "tx_settings", handler: "parseVfoTx" },
  TX_ENABLE: { permission: null, handler: "parseTxEnable" },
  TX_SENSORS_ENABLE: { wireName: "tx_sensors_enable", permission: "view_status" },
  TX_SENSORS: { wireName: "tx_sensors", permission: "view_status", handler: "parseTxSensors" },
  TUNE: { permission: "tx_tune", handler: "parseTune" },
  TUNE_TWOTONE: { permission: "tx_power", handler: "parseTwoTone" },
  DRIVE: { coalescedInterval: COALESCED_FAST_COMMAND_INTERVAL_MS, permission: "tx_power", handler: "parseDrive" },
  TUNE_DRIVE: { coalescedInterval: COALESCED_FAST_COMMAND_INTERVAL_MS, permission: "tx_power", handler: "parseTuneDrive" },
  TX_FILTER_BAND_EX: { permission: "tx_settings", handler: "parseTxFilter" },
  TX_FREQUENCY: { queryPermission: "view_status", setterPermission: "tx_settings", setterArgCount: 2, handler: "parseTxFrequency", handlerArgs: [false] },
  TX_FREQUENCY_EX: { queryPermission: "view_status", setterPermission: "tx_settings", setterArgCount: 2, handler: "parseTxFrequency", handlerArgs: [true] },
  SPLIT_ENABLE: { permission: "tx_settings", handler: "parseSplitEnable" },
  MON_ENABLE: { permission: null, handler: "parseMonEnable" },
  // MW0LGE(ai)
  PA_PROFILES_EX: { queryPermission: "view_status", handler: "parseProcessing", passCommand: true },
  PA_PROFILE_EX: { queryPermission: "view_status", setterPermission: "tx_power", handler: "parseProcessing", passCommand: true },
  PA_PROFILE_LOCKED_EX: { queryPermission: "view_status", handler: "parseProcessing", passCommand: true },
  TX_PROFILES_EX: { queryPermission: "view_status", handler: "parseProcessing", passCommand: true },
  TX_PROFILE_EX: { queryPermission: "view_status", setterPermission: "tx_settings", handler: "parseProcessing", passCommand: true },
  RX_EQ_ENABLE_EX: { queryPermission: "view_status", setterPermission: "change_rx_dsp", handler: "parseProcessing", passCommand: true },
  TX_EQ_ENABLE_EX: { queryPermission: "view_status", setterPermission: "tx_settings", handler: "parseProcessing", passCommand: true },
  TX_CFC_ENABLE_EX: { queryPermission: "view_status", setterPermission: "tx_settings", handler: "parseProcessing", passCommand: true },
  TX_CFC_POST_EQ_ENABLE_EX: { queryPermission: "view_status", setterPermission: "tx_settings", handler: "parseProcessing", passCommand: true },
  TX_PHASE_ROTATOR_ENABLE_EX: { queryPermission: "view_status", setterPermission: "tx_settings", handler: "parseProcessing", passCommand: true },
  TX_PHASE_ROTATOR_AUTO_EX: { queryPermission: "view_status", setterPermission: "tx_settings", handler: "parseProcessing", passCommand: true },
  // MW0LGE(ai)
  TX_LEVELER_ENABLE_EX: { queryPermission: "view_status", setterPermission: "tx_settings", handler: "parseProcessing", passCommand: true },
  TX_TRUE_PEAK_ALC_EX: { queryPermission: "view_status", setterPermission: "tx_settings", handler: "parseProcessing", passCommand: true },
  TX_VOX_ACTIVE_EX: { queryPermission: "view_status", handler: "parseProcessingMeter", passCommand: true },
  TX_PHASE_ROTATOR_STATUS_EX: { queryPermission: "view_status", handler: "parseProcessingMeter", passCommand: true },
  TX_PHASE_ROTATOR_RESET_EX: { queryPermission: "view_status", setterPermission: "tx_settings" },
  RX_EQ_CURVE_EX: { queryPermission: "view_status", setterPermission: "change_rx_dsp", handler: "parseAudioCurve", passCommand: true },
  TX_EQ_CURVE_EX: { queryPermission: "view_status", setterPermission: "tx_settings", handler: "parseAudioCurve", passCommand: true },
  TX_CFC_CURVE_EX: { queryPermission: "view_status", setterPermission: "tx_settings", handler: "parseAudioCurve", passCommand: true },
  TX_CFC_POST_EQ_CURVE_EX: { queryPermission: "view_status", setterPermission: "tx_settings", handler: "parseAudioCurve", passCommand: true },
  TX_COMP_ENABLE_EX: { queryPermission: "view_status", setterPermission: "tx_settings", handler: "parseProcessing", passCommand: true },
  TX_COMP_LEVEL_EX: { queryPermission: "view_status", setterPermission: "tx_settings", handler: "parseProcessing", passCommand: true },
  TX_VOX_ENABLE_EX: { queryPermission: "view_status", setterPermission: "tx_settings", handler: "parseProcessing", passCommand: true },
  TX_VOX_THRESHOLD_EX: { queryPermission: "view_status", setterPermission: "tx_settings", handler: "parseProcessing", passCommand: true },
  TX_VOX_HANG_EX: { queryPermission: "view_status", setterPermission: "tx_settings", handler: "parseProcessing", passCommand: true },
  TX_DEXP_ENABLE_EX: { queryPermission: "view_status", setterPermission: "tx_settings", handler: "parseProcessing", passCommand: true },
  TX_DEXP_THRESHOLD_EX: { queryPermission: "view_status", setterPermission: "tx_settings", handler: "parseProcessing", passCommand: true },
  "PS-A": { permission: null, handler: "parsePureSignalAuto" },
  DUPLEX: { permission: null, handler: "parseDuplex" },
  RX_VOLUME: { coalescedInterval: COALESCED_FAST_COMMAND_INTERVAL_MS, permission: "change_rx_audio", handler: "parseRxVolume" },
  RX_BALANCE: { coalescedInterval: COALESCED_FAST_COMMAND_INTERVAL_MS, permission: "change_rx_audio", handler: "parseRxBalance" },
  RX_MUTE: { permission: "change_rx_audio", handler: "parseRxMute" },
  MUTE: { queryPermission: "view_status", setterPermission: "change_rx_audio", setterArgCount: 1, handler: "parseGlobalMute" },
  SQL_ENABLE: { permission: "change_rx_audio", handler: "parseSqlEnable" },
  SQL_LEVEL: { coalescedInterval: COALESCED_FAST_COMMAND_INTERVAL_MS, permission: "change_rx_audio", handler: "parseSqlLevel" },
  AGC_MODE: { permission: "change_rx_dsp", handler: "parseAgcMode" },
  AGC_GAIN: { coalescedInterval: COALESCED_FAST_COMMAND_INTERVAL_MS, permission: "change_rx_dsp", handler: "parseAgcGain" },
  AGC_AUTO_EX: { permission: "change_rx_dsp", handler: "parseAgcAuto" },
  RX_NB_ENABLE: { permission: "change_rx_dsp", handler: "parseNbEnable", handlerArgs: [false] },
  RX_NB_ENABLE_EX: { permission: "change_rx_dsp", handler: "parseNbEnable", handlerArgs: [true] },
  RX_NR_ENABLE: { permission: "change_rx_dsp", handler: "parseNrEnable", handlerArgs: [false] },
  RX_NR_ENABLE_EX: { permission: "change_rx_dsp", handler: "parseNrEnable", handlerArgs: [true] },
  RX_ANF_ENABLE: { permission: "change_rx_dsp", handler: "parseFeatureEnable", handlerArgs: ["anfEnabled"] },
  RX_SNB_ENABLE: { permission: "change_rx_dsp", handler: "parseFeatureEnable", handlerArgs: ["snbEnabled"] },
  RX_APF_ENABLE: { permission: "change_rx_dsp", handler: "parseFeatureEnable", handlerArgs: ["apfEnabled"] },
  RX_BIN_ENABLE: { permission: "change_rx_dsp", handler: "parseFeatureEnable", handlerArgs: ["binEnabled"] },
  RX_CTUN_EX: { queryPermission: "view_status", setterPermission: "change_rx_frontend", setterArgCount: 2, handler: "parseCtunEx" },
  RX_ENABLE: { queryPermission: "view_status", setterPermission: "change_rx_frontend", setterArgCount: 2, handler: "parseRxEnable" },
  RX_CHANNEL_ENABLE: { queryPermission: "view_status", setterPermission: "change_rx_frontend", setterArgCount: 2, handler: "parseRxChannelEnable" },
  RX_STEP_ATT_EX: { queryPermission: "view_status", setterPermission: "change_rx_frontend", setterArgCount: 2 },
  RX_PREAMP_ATT_EX: { queryPermission: "view_status", setterPermission: "change_rx_frontend", setterArgCount: 2 },
  RX_STEP_ATT_ENABLED_EX: { queryPermission: "view_status", setterPermission: "change_rx_frontend", setterArgCount: 2 },
  RX_SENSORS_ENABLE: { permission: "view_status" },
  RX_SENSORS_ENABLE_EX: { wireName: "rx_sensors_enable_ex", permission: "view_status" },
  SR: { permission: "view_status", handler: "parseRxChannelSensors" },
  LOCK: { permission: "view_status", handler: "parseLock" },
  VFO_LOCK: { permission: null, handler: "parseVfoLock" },
  RIT_ENABLE: { permission: "view_status", handler: "parseRitEnable" },
  XIT_ENABLE: { permission: "view_status", handler: "parseXitEnable" },
  RIT_OFFSET: { permission: "view_status", handler: "parseRitOffset" },
  XIT_OFFSET: { permission: "view_status", handler: "parseXitOffset" },
  START: { permission: "radio_power" },
  STOP: { permission: "radio_power" },
  CALLSIGN_SEND: { permission: "cw_keyer" }
});

function normalizeTciCommandName(name) {
  return String(name || "").trim().toUpperCase();
}

function getTciCommandDefinition(name) {
  return TCI_COMMAND_DEFINITIONS[normalizeTciCommandName(name)] || null;
}

function commandArgs(command) {
  const text = String(command || "").trim();
  const colon = text.indexOf(":");
  if (colon < 0) return "";
  return text.slice(colon + 1).replace(/;\s*$/, "").trim();
}

function commandArgCount(command) {
  const args = commandArgs(command);
  if (!args) return 0;
  return args.split(",").filter((part) => part.trim().length > 0).length;
}

function getOutgoingCommandName(command) {
  const text = String(command || "").trim();
  const colon = text.indexOf(":");
  const semi = text.indexOf(";");
  let end = text.length;
  if (colon >= 0) end = Math.min(end, colon);
  if (semi >= 0) end = Math.min(end, semi);
  return normalizeTciCommandName(text.slice(0, end));
}

function isAuthenticationCommand(command) {
  return getOutgoingCommandName(command) === "AUTHENTICATION_PINCODE";
}

function isSetterCommand(command, minimumArgs) {
  return commandArgCount(command) >= minimumArgs;
}

function getRequiredPermissionForCommand(command) {
  const name = getOutgoingCommandName(command);
  if (!name) return null;
  const definition = getTciCommandDefinition(name);
  if (!definition) {
    if (name.indexOf("SPOT") >= 0) return "spots";
    if (name.indexOf("CW_") === 0) return "cw_keyer";
    return null;
  }
  if (definition.setterPermission && isSetterCommand(command, definition.setterArgCount || 1)) return definition.setterPermission;
  if (Object.prototype.hasOwnProperty.call(definition, "queryPermission")) return definition.queryPermission;
  return Object.prototype.hasOwnProperty.call(definition, "permission") ? definition.permission : null;
}

function makeTciCommand(name, args) {
  const commandName = normalizeTciCommandName(name);
  const definition = getTciCommandDefinition(commandName);
  const wireName = definition && definition.wireName ? definition.wireName : commandName;
  if (args === undefined || args === null) return `${wireName};`;
  if (Array.isArray(args)) return `${wireName}:${args.map((item) => String(item)).join(",")};`;
  const argText = String(args);
  if (!argText.length) return `${wireName};`;
  return `${wireName}:${argText};`;
}

function sendTciCommand(name, args) {
  return send(makeTciCommand(name, args));
}

function getTciCoalescedInterval(name, fallbackIntervalMs) {
  const definition = getTciCommandDefinition(name);
  if (definition && Number.isFinite(definition.coalescedInterval)) return definition.coalescedInterval;
  return fallbackIntervalMs;
}

function sendCoalescedTciCommand(key, name, args, intervalMs, immediate = false) {
  return sendCoalesced(key, makeTciCommand(name, args), getTciCoalescedInterval(name, intervalMs), immediate);
}

function sendBestEffortPageExitTciCommand(name, args) {
  return sendBestEffortPageExitCommand(makeTciCommand(name, args));
}

function dispatchTciCommand(command, args) {
  const commandName = normalizeTciCommandName(command);
  const definition = getTciCommandDefinition(commandName);
  if (!definition || !definition.handler) return false;
  const handler = globalThis[definition.handler];
  if (typeof handler !== "function") return false;
  const extraArgs = definition.handlerArgs || [];
  if (definition.passCommand) handler(commandName, args, ...extraArgs);
  else handler(args, ...extraArgs);
  return true;
}
