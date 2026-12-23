/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */
const APP_VERSION = "0.1.147";
"use strict";

const OVERLAY_CHANNELS = [0, 1];
const OVERLAY_REF_MAP = [
      ["panel", "rfOverlayPanel"],
      ["stateRow", "rfOverlayStateRow"],
      ["mutedRow", "rfOverlayMutedRow"],
      ["frequency", "rfOverlayFrequency"],
      ["modeText", "rfOverlayModeText"],
      ["modePopup", "rfOverlayModePopup"],
      ["bandPopup", "rfOverlayBandPopup"],
      ["bandwidth", "rfOverlayBandwidth"],
      ["meter", "rfOverlayMeter"],
      ["smeter", "rfOverlaySMeter"],
      ["scaleRow", "rfOverlayScaleRow"],
      ["splitButton", "rfOverlaySplitButton"],
      ["agcButton", "rfOverlayAgcButton"],
      ["agcPopup", "rfOverlayAgcPopup"],
      ["audioButton", "rfOverlayAudioButton"],
      ["audioIcon", "rfOverlayAudioIcon"],
      ["audioFallback", "rfOverlayAudioFallback"],
      ["audioPopup", "rfOverlayAudioPopup"],
      ["dspButton", "rfOverlayDspButton"],
      ["dspStates", "rfOverlayDspStates"],
      ["dspPopup", "rfOverlayDspPopup"],
      ["stepButton", "rfOverlayStepButton"],
      ["stepPopup", "rfOverlayStepPopup"]
    ];
;
"use strict";

const AUDIO_MIN_DB = -110;
const AUDIO_MAX_DB = -10;
const COALESCED_FAST_COMMAND_INTERVAL_MS = 80;
const COALESCED_DISPLAY_COMMAND_INTERVAL_MS = 160;
const ROUND_TRIP_PROBE_INTERVAL_MS = 1000;
const RX_SENSOR_UPDATE_INTERVAL_MS = 200;
const TX_SENSOR_UPDATE_INTERVAL_MS = 200;
const SMETER_BAR_ATTACK = 0.8;
const SMETER_BAR_DECAY = 0.6;
const TX_POWER_METER_ATTACK = 0.8;
const TX_POWER_METER_DECAY = 0.3;
const SIDE_METER_POWER_NEEDLE_COLOUR = "#ff3030";
const SIDE_METER_SWR_NEEDLE_COLOUR = "#ff9a00";
const READOUT_RENDER_INTERVAL_MS = 200;
const AUDIO_OUTPUT_STATUS_INTERVAL_MS = 500;
const LINK_QUALITY_SAMPLE_INTERVAL_MS = 1000;
const LINK_QUALITY_HISTORY_SECONDS = 180;
const RENDER_DIRTY_AUDIO = 1;
const RENDER_DIRTY_RF = 2;
const RENDER_DIRTY_OVERLAY = 4;
const RENDER_DIRTY_READOUTS = 8;
const RENDER_DIRTY_ALL = RENDER_DIRTY_AUDIO | RENDER_DIRTY_RF | RENDER_DIRTY_OVERLAY | RENDER_DIRTY_READOUTS;
const SIDE_METER_IMAGE_SRC = "meter-small.png";
const SIDE_METER_FLOAT_IMAGE_SRC = "meter-small-float.png";
const SIDE_METER_IMAGE = new Image();
const SIDE_METER_FLOAT_IMAGE = new Image();
const SMETER_SIGNAL_SOURCE_DEFAULT = "pk";
const SIDE_METER_IMAGE_WIDTH = 420;
const SIDE_METER_IMAGE_HEIGHT = 165;
const SMETER_OVER9_FULL_SCALE_DB = 80;
const SMETER_MIN_NEEDLE_DBM = -127;
const SIDE_METER_PIVOT = { x: 216, y: 232 };
const DEFAULT_TX_POWER_MAX_WATTS = 100;
const TX_SENSOR_STALE_MS = 2000;
const RADIO_MODEL_POWER_WATTS = Object.freeze({
  ANAN_G2: 100
});
const SIDE_METER_SCALE_POINTS = [
      { percent: 0, x: 47.2, y: 48.2 },
      { percent: 6, x: 66, y: 39.6 },
      { percent: 12, x: 86.8, y: 35.6 },
      { percent: 18, x: 104.8, y: 30.8 },
      { percent: 24, x: 123.8, y: 26.2 },
      { percent: 30, x: 144.6, y: 21.4 },
      { percent: 36, x: 163.8, y: 20.4 },
      { percent: 42, x: 183.6, y: 19 },
      { percent: 48, x: 203.2, y: 18.4 },
      { percent: 54, x: 223.8, y: 15.2 },
      { percent: 59.75, x: 248.8, y: 19 },
      { percent: 65.5, x: 272.4, y: 18.4 },
      { percent: 71.25, x: 298.8, y: 23.6 },
      { percent: 77, x: 327, y: 26.4 },
      { percent: 82.75, x: 354.8, y: 36.4 },
      { percent: 88.5, x: 386.8, y: 44.2 },
      { percent: 100, x: 417, y: 68 }
    ];
const SIDE_METER_POWER_SCALE_POINTS = [
      { percent: 0, x: 80, y: 81 },
      { percent: 6.6667, x: 113.25, y: 71.25 },
      { percent: 16.6667, x: 179.25, y: 61.25 },
      { percent: 33.3333, x: 238.5, y: 60.25 },
      { percent: 50, x: 275.25, y: 63.25 },
      { percent: 66.6667, x: 312, y: 69.75 },
      { percent: 100, x: 348, y: 79.25 }
    ];
const SIDE_METER_SWR_SCALE_POINTS = [
      { value: 1, x: 104.67, y: 102.67 },
      { value: 1.5, x: 152.33, y: 93 },
      { value: 2, x: 183.67, y: 89 },
      { value: 3, x: 220, y: 87.33 },
      { value: 10, x: 363, y: 113.67 }
    ];
const SIDE_METER_POWER_LABEL_FACTORS = Object.freeze([0, 0.10, 0.25, 0.50, 0.75, 1.00, 1.50]);
const SIDE_METER_POWER_LABEL_POINTS = Object.freeze([
      { x: 88, y: 96 },
      { x: 120, y: 88 },
      { x: 180, y: 78 },
      { x: 238, y: 77 },
      { x: 274, y: 80 },
      { x: 311, y: 87 },
      { x: 350, y: 96 }
    ]);
const OPUS_MAX_DECODE_QUEUE = 8;
const OPUS_MAX_PACKET_AGE_MS = 260;
const TX_AUDIO_STREAM_TYPE = 2;
const TX_CHRONO_STREAM_TYPE = 3;
const TX_AUDIO_BUFFERING_MS = 50;
const TX_RESPONSE_TIMEOUT_MS = 3000;
const TX_CHRONO_TIMEOUT_MS = 5000;
const TX_CAPTURE_BUFFER_SECONDS = 0.35;
const TX_CAPTURE_WORKLET_BLOCK_MS = 20;
const TX_MAX_PENDING_OPUS_FRAMES = 8;
const DIAGNOSTIC_LOG_MIN_INTERVAL_MS = 5000;
const AUDIO_GAP_GRACE_MS = 90;
const AUDIO_TX_RX_TRANSITION_GRACE_MS = 1500;
const AUDIO_OUTPUT_HARD_MAX_BUFFER_SECONDS = 3.0;
const CONNECT_TIMEOUT_MS = 8000;
const TEXT_ENCODER = new TextEncoder();
const RF_FREQUENCY_BAR_MIN_HEIGHT = 32;
const RF_SCALE_LEFT_PX = 46;
const RF_SCALE_RIGHT_PX = 18;
const RF_FREQUENCY_DRAG_RELEASE_HOLDOFF_MS = 350;
const RF_FILTER_DRAG_RELEASE_HOLDOFF_MS = 350;
const RF_CW_VISUAL_SHIFT_HZ = 600;
const DEFAULT_DISPLAY_MIN_DBM = -115;
const DEFAULT_DISPLAY_MAX_DBM = -60;
const DEFAULT_TX_DISPLAY_MIN_DBM = -90;
const DEFAULT_TX_DISPLAY_MAX_DBM = 0;
const WATERFALL_OFFSET_MIN_DB = -64;
const WATERFALL_OFFSET_MAX_DB = 64;
const WATERFALL_MIN_COLOR_SPREAD_DB = 1;
;
"use strict";

const BANDPLAN_DEFAULTS = {
      UK: [
        { key: "160", group: "Amateur", buttonLabel: "160m", displayLabel: "160m", lowHz: 1810000, highHz: 2000000, rxMinDbm: DEFAULT_DISPLAY_MIN_DBM, rxMaxDbm: DEFAULT_DISPLAY_MAX_DBM, txMinDbm: DEFAULT_TX_DISPLAY_MIN_DBM, txMaxDbm: DEFAULT_TX_DISPLAY_MAX_DBM },
        { key: "80", group: "Amateur", buttonLabel: "80m", displayLabel: "80m", lowHz: 3500000, highHz: 3800000, rxMinDbm: DEFAULT_DISPLAY_MIN_DBM, rxMaxDbm: DEFAULT_DISPLAY_MAX_DBM, txMinDbm: DEFAULT_TX_DISPLAY_MIN_DBM, txMaxDbm: DEFAULT_TX_DISPLAY_MAX_DBM },
        { key: "60", group: "Amateur", buttonLabel: "60m", displayLabel: "60m", lowHz: 5354000, highHz: 5358000, rxMinDbm: DEFAULT_DISPLAY_MIN_DBM, rxMaxDbm: DEFAULT_DISPLAY_MAX_DBM, txMinDbm: DEFAULT_TX_DISPLAY_MIN_DBM, txMaxDbm: DEFAULT_TX_DISPLAY_MAX_DBM },
        { key: "40", group: "Amateur", buttonLabel: "40m", displayLabel: "40m", lowHz: 7000000, highHz: 7200000, rxMinDbm: DEFAULT_DISPLAY_MIN_DBM, rxMaxDbm: DEFAULT_DISPLAY_MAX_DBM, txMinDbm: DEFAULT_TX_DISPLAY_MIN_DBM, txMaxDbm: DEFAULT_TX_DISPLAY_MAX_DBM },
        { key: "30", group: "Amateur", buttonLabel: "30m", displayLabel: "30m", lowHz: 10100000, highHz: 10150000, rxMinDbm: DEFAULT_DISPLAY_MIN_DBM, rxMaxDbm: DEFAULT_DISPLAY_MAX_DBM, txMinDbm: DEFAULT_TX_DISPLAY_MIN_DBM, txMaxDbm: DEFAULT_TX_DISPLAY_MAX_DBM },
        { key: "20", group: "Amateur", buttonLabel: "20m", displayLabel: "20m", lowHz: 14000000, highHz: 14350000, rxMinDbm: DEFAULT_DISPLAY_MIN_DBM, rxMaxDbm: DEFAULT_DISPLAY_MAX_DBM, txMinDbm: DEFAULT_TX_DISPLAY_MIN_DBM, txMaxDbm: DEFAULT_TX_DISPLAY_MAX_DBM },
        { key: "17", group: "Amateur", buttonLabel: "17m", displayLabel: "17m", lowHz: 18068000, highHz: 18168000, rxMinDbm: DEFAULT_DISPLAY_MIN_DBM, rxMaxDbm: DEFAULT_DISPLAY_MAX_DBM, txMinDbm: DEFAULT_TX_DISPLAY_MIN_DBM, txMaxDbm: DEFAULT_TX_DISPLAY_MAX_DBM },
        { key: "15", group: "Amateur", buttonLabel: "15m", displayLabel: "15m", lowHz: 21000000, highHz: 21450000, rxMinDbm: DEFAULT_DISPLAY_MIN_DBM, rxMaxDbm: DEFAULT_DISPLAY_MAX_DBM, txMinDbm: DEFAULT_TX_DISPLAY_MIN_DBM, txMaxDbm: DEFAULT_TX_DISPLAY_MAX_DBM },
        { key: "12", group: "Amateur", buttonLabel: "12m", displayLabel: "12m", lowHz: 24890000, highHz: 24990000, rxMinDbm: DEFAULT_DISPLAY_MIN_DBM, rxMaxDbm: DEFAULT_DISPLAY_MAX_DBM, txMinDbm: DEFAULT_TX_DISPLAY_MIN_DBM, txMaxDbm: DEFAULT_TX_DISPLAY_MAX_DBM },
        { key: "10", group: "Amateur", buttonLabel: "10m", displayLabel: "10m", lowHz: 28000000, highHz: 29700000, rxMinDbm: DEFAULT_DISPLAY_MIN_DBM, rxMaxDbm: DEFAULT_DISPLAY_MAX_DBM, txMinDbm: DEFAULT_TX_DISPLAY_MIN_DBM, txMaxDbm: DEFAULT_TX_DISPLAY_MAX_DBM },
        { key: "6m", group: "Amateur", buttonLabel: "6m", displayLabel: "6m", lowHz: 50000000, highHz: 52000000, rxMinDbm: DEFAULT_DISPLAY_MIN_DBM, rxMaxDbm: DEFAULT_DISPLAY_MAX_DBM, txMinDbm: DEFAULT_TX_DISPLAY_MIN_DBM, txMaxDbm: DEFAULT_TX_DISPLAY_MAX_DBM },
        { key: "4m", group: "Amateur", buttonLabel: "4m", displayLabel: "4m", lowHz: 70000000, highHz: 70500000, rxMinDbm: DEFAULT_DISPLAY_MIN_DBM, rxMaxDbm: DEFAULT_DISPLAY_MAX_DBM, txMinDbm: DEFAULT_TX_DISPLAY_MIN_DBM, txMaxDbm: DEFAULT_TX_DISPLAY_MAX_DBM },
        { key: "2m", group: "Amateur", buttonLabel: "2m", displayLabel: "2m", lowHz: 144000000, highHz: 146000000, rxMinDbm: DEFAULT_DISPLAY_MIN_DBM, rxMaxDbm: DEFAULT_DISPLAY_MAX_DBM, txMinDbm: DEFAULT_TX_DISPLAY_MIN_DBM, txMaxDbm: DEFAULT_TX_DISPLAY_MAX_DBM },
        { key: "bc120", group: "Broadcast", buttonLabel: "120m", displayLabel: "120m", lowHz: 2300000, highHz: 2495000, rxMinDbm: DEFAULT_DISPLAY_MIN_DBM, rxMaxDbm: DEFAULT_DISPLAY_MAX_DBM, txMinDbm: DEFAULT_TX_DISPLAY_MIN_DBM, txMaxDbm: DEFAULT_TX_DISPLAY_MAX_DBM },
        { key: "bc90", group: "Broadcast", buttonLabel: "90m", displayLabel: "90m", lowHz: 3200000, highHz: 3400000, rxMinDbm: DEFAULT_DISPLAY_MIN_DBM, rxMaxDbm: DEFAULT_DISPLAY_MAX_DBM, txMinDbm: DEFAULT_TX_DISPLAY_MIN_DBM, txMaxDbm: DEFAULT_TX_DISPLAY_MAX_DBM },
        { key: "bc75", group: "Broadcast", buttonLabel: "75m", displayLabel: "75m", lowHz: 3900000, highHz: 4000000, rxMinDbm: DEFAULT_DISPLAY_MIN_DBM, rxMaxDbm: DEFAULT_DISPLAY_MAX_DBM, txMinDbm: DEFAULT_TX_DISPLAY_MIN_DBM, txMaxDbm: DEFAULT_TX_DISPLAY_MAX_DBM },
        { key: "bc62", group: "Broadcast", buttonLabel: "62m", displayLabel: "62m", lowHz: 4750000, highHz: 5060000, rxMinDbm: DEFAULT_DISPLAY_MIN_DBM, rxMaxDbm: DEFAULT_DISPLAY_MAX_DBM, txMinDbm: DEFAULT_TX_DISPLAY_MIN_DBM, txMaxDbm: DEFAULT_TX_DISPLAY_MAX_DBM },
        { key: "bc49", group: "Broadcast", buttonLabel: "49m", displayLabel: "49m", lowHz: 5900000, highHz: 6200000, rxMinDbm: DEFAULT_DISPLAY_MIN_DBM, rxMaxDbm: DEFAULT_DISPLAY_MAX_DBM, txMinDbm: DEFAULT_TX_DISPLAY_MIN_DBM, txMaxDbm: DEFAULT_TX_DISPLAY_MAX_DBM },
        { key: "bc41", group: "Broadcast", buttonLabel: "41m", displayLabel: "41m", lowHz: 7200000, highHz: 7450000, rxMinDbm: DEFAULT_DISPLAY_MIN_DBM, rxMaxDbm: DEFAULT_DISPLAY_MAX_DBM, txMinDbm: DEFAULT_TX_DISPLAY_MIN_DBM, txMaxDbm: DEFAULT_TX_DISPLAY_MAX_DBM },
        { key: "bc31", group: "Broadcast", buttonLabel: "31m", displayLabel: "31m", lowHz: 9400000, highHz: 9900000, rxMinDbm: DEFAULT_DISPLAY_MIN_DBM, rxMaxDbm: DEFAULT_DISPLAY_MAX_DBM, txMinDbm: DEFAULT_TX_DISPLAY_MIN_DBM, txMaxDbm: DEFAULT_TX_DISPLAY_MAX_DBM },
        { key: "bc25", group: "Broadcast", buttonLabel: "25m", displayLabel: "25m", lowHz: 11600000, highHz: 12100000, rxMinDbm: DEFAULT_DISPLAY_MIN_DBM, rxMaxDbm: DEFAULT_DISPLAY_MAX_DBM, txMinDbm: DEFAULT_TX_DISPLAY_MIN_DBM, txMaxDbm: DEFAULT_TX_DISPLAY_MAX_DBM },
        { key: "bc22", group: "Broadcast", buttonLabel: "22m", displayLabel: "22m", lowHz: 13570000, highHz: 13870000, rxMinDbm: DEFAULT_DISPLAY_MIN_DBM, rxMaxDbm: DEFAULT_DISPLAY_MAX_DBM, txMinDbm: DEFAULT_TX_DISPLAY_MIN_DBM, txMaxDbm: DEFAULT_TX_DISPLAY_MAX_DBM },
        { key: "bc19", group: "Broadcast", buttonLabel: "19m", displayLabel: "19m", lowHz: 15100000, highHz: 15800000, rxMinDbm: DEFAULT_DISPLAY_MIN_DBM, rxMaxDbm: DEFAULT_DISPLAY_MAX_DBM, txMinDbm: DEFAULT_TX_DISPLAY_MIN_DBM, txMaxDbm: DEFAULT_TX_DISPLAY_MAX_DBM },
        { key: "bc18", group: "Broadcast", buttonLabel: "18m", displayLabel: "18m", lowHz: 17480000, highHz: 17900000, rxMinDbm: DEFAULT_DISPLAY_MIN_DBM, rxMaxDbm: DEFAULT_DISPLAY_MAX_DBM, txMinDbm: DEFAULT_TX_DISPLAY_MIN_DBM, txMaxDbm: DEFAULT_TX_DISPLAY_MAX_DBM },
        { key: "bc16", group: "Broadcast", buttonLabel: "16m", displayLabel: "16m", lowHz: 18900000, highHz: 19020000, rxMinDbm: DEFAULT_DISPLAY_MIN_DBM, rxMaxDbm: DEFAULT_DISPLAY_MAX_DBM, txMinDbm: DEFAULT_TX_DISPLAY_MIN_DBM, txMaxDbm: DEFAULT_TX_DISPLAY_MAX_DBM },
        { key: "bc13", group: "Broadcast", buttonLabel: "13m", displayLabel: "13m", lowHz: 21450000, highHz: 21850000, rxMinDbm: DEFAULT_DISPLAY_MIN_DBM, rxMaxDbm: DEFAULT_DISPLAY_MAX_DBM, txMinDbm: DEFAULT_TX_DISPLAY_MIN_DBM, txMaxDbm: DEFAULT_TX_DISPLAY_MAX_DBM },
        { key: "bc12", group: "Broadcast", buttonLabel: "12m", displayLabel: "12m", lowHz: 25600000, highHz: 26100000, rxMinDbm: DEFAULT_DISPLAY_MIN_DBM, rxMaxDbm: DEFAULT_DISPLAY_MAX_DBM, txMinDbm: DEFAULT_TX_DISPLAY_MIN_DBM, txMaxDbm: DEFAULT_TX_DISPLAY_MAX_DBM },
        { key: "GEN", group: "Other", buttonLabel: "GEN", displayLabel: "GEN", lowHz: 0, highHz: 0, catchAll: true, rxMinDbm: DEFAULT_DISPLAY_MIN_DBM, rxMaxDbm: DEFAULT_DISPLAY_MAX_DBM, txMinDbm: DEFAULT_TX_DISPLAY_MIN_DBM, txMaxDbm: DEFAULT_TX_DISPLAY_MAX_DBM }
      ]
    };
const BANDPLAN_DEFAULT_REGION = "UK";
;
"use strict";

const TUNING_STEP_OPTIONS = [
      { label: "1Hz", hz: 1 },
      { label: "2Hz", hz: 2 },
      { label: "10Hz", hz: 10 },
      { label: "25Hz", hz: 25 },
      { label: "50Hz", hz: 50 },
      { label: "100Hz", hz: 100 },
      { label: "250Hz", hz: 250 },
      { label: "500Hz", hz: 500 },
      { label: "1kHz", hz: 1000 },
      { label: "2kHz", hz: 2000 },
      { label: "2.5kHz", hz: 2500 },
      { label: "5kHz", hz: 5000 },
      { label: "6.25kHz", hz: 6250 },
      { label: "9kHz", hz: 9000 },
      { label: "10kHz", hz: 10000 },
      { label: "12.5kHz", hz: 12500 },
      { label: "15kHz", hz: 15000 },
      { label: "20kHz", hz: 20000 },
      { label: "25kHz", hz: 25000 },
      { label: "30kHz", hz: 30000 },
      { label: "50kHz", hz: 50000 },
      { label: "100kHz", hz: 100000 },
      { label: "250kHz", hz: 250000 },
      { label: "500kHz", hz: 500000 },
      { label: "1MHz", hz: 1000000 }
    ];
;
"use strict";

const AUDIO_NETWORK_PROFILES = {
      instant: { startMs: 45, maxMs: 180, capacityMs: 250 },
      low: { startMs: 60, maxMs: 220, capacityMs: 320 },
      balanced: { startMs: 140, maxMs: 450, capacityMs: 650 },
      internet: { startMs: 220, maxMs: 800, capacityMs: 1100 },
      weak: { startMs: 450, maxMs: 1500, capacityMs: 1800 }
    };
;
"use strict";

const SETTINGS_STORAGE_KEY = "tci-html-settings";
const SETTINGS_SCHEMA_VERSION = "0.0.4";
const AUDIO_STEREO_MIGRATION_VERSION = "0.0.56";
;
"use strict";

const RECEIVER_STATE_DEFAULTS = Object.freeze({
  lastIqRate: 0,
  lastDisplaySpan: 0,
  lastDisplayLeft: 0,
  centreHz: 0,
  tunedHz: 0,
  ifOffsetHz: 0,
  rx2CentreHz: 0,
  rx2TunedHz: 0,
  rx2IfOffsetHz: 0,
  hasRx2DdsFrequency: false,
  hasRx2VfoFrequency: false,
  hasRx2IfOffset: false,
  hasTxSensors: false,
  txSensorsMicDbm: 0,
  txSensorsRmsWatts: 0,
  txSensorsPeakWatts: 0,
  txSensorsSwr: 0,
  txSensorsLastAt: 0,
  txDrive: 0,
  hasTxDrive: false,
  txTuneDrive: 0,
  hasTxTuneDrive: false,
  txPowerSmoothedWatts: 0,
  txPowerSmoothingInitialized: false,
  txPowerSmoothingLastAt: 0,
  hasDdsFrequency: false,
  hasVfoFrequency: false,
  hasIfOffset: false,
  serverDdsHz: 0,
  serverVfoHz: 0,
  serverIfOffsetHz: 0,
  serverVfoByChannel: [0, 0],
  serverIfOffsetByChannel: [0, 0],
  hasServerDdsFrequency: false,
  hasServerVfoFrequency: false,
  hasServerIfOffset: false,
  hasServerVfoByChannel: [false, false],
  hasServerIfOffsetByChannel: [false, false],
  isCtunEnabled: false,
  hasCtunState: false,
  txActive: false,
  txEnabled: false,
  txDisabledAtStartup: false,
  displayDuplex: false,
  currentModulation: "",
  activeBandDbmKey: "",
  vfoByChannel: [0, 0],
  hasVfoByChannel: [false, false],
  splitEnabled: false,
  ritEnabled: false,
  xitEnabled: false,
  ritOffsetHz: 0,
  xitOffsetHz: 0,
  vfoLocked: false,
  tuneEnabled: false,
  twoToneEnabled: false,
  nbEnabled: false,
  nbMode: 0,
  snbEnabled: false,
  nrEnabled: false,
  nrMode: 0,
  anfEnabled: false,
  apfEnabled: false,
  binEnabled: false,
  agcMode: "",
  agcGain: 0,
  agcAuto: false,
  hasSignalDbm: false,
  signalDbm: -200,
  avgSignalDbm: -200,
  peakSignalDbm: -200,
  smeterBarDbm: [-200, -200],
  smeterBarInitialized: [false, false],
  smeterBarLastAt: [0, 0],
  displayZoomSlider: 0,
  displayPanSlider: 0.5,
  zoomCentreFrequencyHz: 0,
  hasZoomCentreFrequency: false,
  zoomCentreAnchorPosition: 0.5,
  zoomCentreZeroBeatLocked: false,
  zoomCentreZeroBeatLockChannel: 0,
  hasNoiseFloorDbm: false,
  noiseFloorDbm: 0,
  noiseFloorInvalid: false,
  filterLow: -300,
  filterHigh: 3000,
  hasFilterBand: false,
  activeDisplayMinDbm: -115,
  activeDisplayMaxDbm: -60
});

const RECEIVER_CHANNEL_STATE_DEFAULTS = Object.freeze({
  serverVfoHz: 0,
  hasServerVfoFrequency: false,
  serverIfOffsetHz: 0,
  hasServerIfOffset: false,
  vfoHz: 0,
  hasVfoFrequency: false,
  filterLow: -300,
  filterHigh: 3000,
  hasFilterBand: false,
  currentModulation: "",
  agcMode: "",
  agcGain: 0,
  agcAuto: false,
  hasSignalDbm: false,
  signalDbm: -200,
  avgSignalDbm: -200,
  peakSignalDbm: -200,
  muted: false,
  af: 100,
  balance: 0,
  sqlEnabled: false,
  sqlLevel: -80
});

const RECEIVER_STATE_KEYS = Object.freeze(Object.keys(RECEIVER_STATE_DEFAULTS));
;
"use strict";

const FILTER_PRESET_SUPPORTED_MODES = Object.freeze(["LSB", "USB", "DSB", "CWL", "CWU", "AM", "SAM", "DIGL", "DIGU"]);
const FILTER_PRESET_SUPPORTED_MODE_SET = new Set(FILTER_PRESET_SUPPORTED_MODES);
const FILTER_PRESET_MIN_HZ = -10000;
const FILTER_PRESET_MAX_HZ = 10000;
const FILTER_PRESET_NAME_MAX_LENGTH = 8;
const FILTER_PRESET_SSB_WIDTHS = Object.freeze([
  Object.freeze({ name: "5.0k", width: 5000 }),
  Object.freeze({ name: "4.4k", width: 4400 }),
  Object.freeze({ name: "3.8k", width: 3800 }),
  Object.freeze({ name: "3.3k", width: 3300 }),
  Object.freeze({ name: "2.9k", width: 2900 }),
  Object.freeze({ name: "2.7k", width: 2700 }),
  Object.freeze({ name: "2.4k", width: 2400 }),
  Object.freeze({ name: "2.1k", width: 2100 }),
  Object.freeze({ name: "1.8k", width: 1800 }),
  Object.freeze({ name: "1.0k", width: 1000 })
]);
const FILTER_PRESET_DSB_WIDTHS = Object.freeze([
  Object.freeze({ name: "16k", width: 16000 }),
  Object.freeze({ name: "12k", width: 12000 }),
  Object.freeze({ name: "10k", width: 10000 }),
  Object.freeze({ name: "8.0k", width: 8000 }),
  Object.freeze({ name: "6.6k", width: 6600 }),
  Object.freeze({ name: "5.2k", width: 5200 }),
  Object.freeze({ name: "4.0k", width: 4000 }),
  Object.freeze({ name: "3.1k", width: 3100 }),
  Object.freeze({ name: "2.9k", width: 2900 }),
  Object.freeze({ name: "2.4k", width: 2400 })
]);
const FILTER_PRESET_CW_WIDTHS = Object.freeze([
  Object.freeze({ name: "1.0k", width: 1000 }),
  Object.freeze({ name: "800", width: 800 }),
  Object.freeze({ name: "600", width: 600 }),
  Object.freeze({ name: "500", width: 500 }),
  Object.freeze({ name: "400", width: 400 }),
  Object.freeze({ name: "250", width: 250 }),
  Object.freeze({ name: "150", width: 150 }),
  Object.freeze({ name: "100", width: 100 }),
  Object.freeze({ name: "50", width: 50 }),
  Object.freeze({ name: "25", width: 25 })
]);
const FILTER_PRESET_AM_WIDTHS = Object.freeze([
  Object.freeze({ name: "20k", width: 20000 }),
  Object.freeze({ name: "18k", width: 18000 }),
  Object.freeze({ name: "16k", width: 16000 }),
  Object.freeze({ name: "12k", width: 12000 }),
  Object.freeze({ name: "10k", width: 10000 }),
  Object.freeze({ name: "9.0k", width: 9000 }),
  Object.freeze({ name: "8.0k", width: 8000 }),
  Object.freeze({ name: "7.0k", width: 7000 }),
  Object.freeze({ name: "6.0k", width: 6000 }),
  Object.freeze({ name: "5.0k", width: 5000 })
]);
const FILTER_PRESET_DIG_WIDTHS = Object.freeze([
  Object.freeze({ name: "3.0k", width: 3000 }),
  Object.freeze({ name: "2.5k", width: 2500 }),
  Object.freeze({ name: "2.0k", width: 2000 }),
  Object.freeze({ name: "1.5k", width: 1500 }),
  Object.freeze({ name: "1.0k", width: 1000 }),
  Object.freeze({ name: "800", width: 800 }),
  Object.freeze({ name: "600", width: 600 }),
  Object.freeze({ name: "300", width: 300 }),
  Object.freeze({ name: "150", width: 150 }),
  Object.freeze({ name: "75", width: 75 })
]);

const DEFAULT_FILTER_PRESETS_BY_MODE = Object.freeze({
  LSB: Object.freeze(makeSidebandFilterPresets("LSB", false, FILTER_PRESET_SSB_WIDTHS)),
  USB: Object.freeze(makeSidebandFilterPresets("USB", true, FILTER_PRESET_SSB_WIDTHS)),
  DSB: Object.freeze(makeCenteredFilterPresets("DSB", FILTER_PRESET_DSB_WIDTHS)),
  CWL: Object.freeze(makeCenteredFilterPresets("CWL", FILTER_PRESET_CW_WIDTHS)),
  CWU: Object.freeze(makeCenteredFilterPresets("CWU", FILTER_PRESET_CW_WIDTHS)),
  AM: Object.freeze(makeCenteredFilterPresets("AM", FILTER_PRESET_AM_WIDTHS)),
  SAM: Object.freeze(makeCenteredFilterPresets("SAM", FILTER_PRESET_AM_WIDTHS)),
  DIGL: Object.freeze(makeSidebandFilterPresets("DIGL", false, FILTER_PRESET_DIG_WIDTHS)),
  DIGU: Object.freeze(makeSidebandFilterPresets("DIGU", true, FILTER_PRESET_DIG_WIDTHS))
});

function makeDefaultFilterPreset(mode, item, low, high) {
  return Object.freeze({ id: `${String(mode).toLowerCase()}-${Math.round(item.width)}`, name: item.name, low, high, isDefault: true });
}

function makeSidebandFilterPresets(mode, upperSideband, items) {
  return items.map((item) => {
    const width = Math.round(item.width);
    const low = upperSideband ? 100 : -(width + 100);
    const high = upperSideband ? width + 100 : -100;
    return makeDefaultFilterPreset(mode, item, low, high);
  });
}

function makeCenteredFilterPresets(mode, items) {
  return items.map((item) => {
    const width = Math.round(item.width);
    const low = -Math.floor(width / 2);
    const high = Math.ceil(width / 2);
    return makeDefaultFilterPreset(mode, item, low, high);
  });
}

function isFilterPresetModeSupported(mode) {
  return FILTER_PRESET_SUPPORTED_MODE_SET.has(normalizeFilterPresetMode(mode));
}

function cloneFilterPresetItem(preset) {
  return {
    id: String(preset && preset.id || ""),
    name: String(preset && preset.name || ""),
    low: Number.parseInt(preset && preset.low, 10),
    high: Number.parseInt(preset && preset.high, 10),
    isDefault: !!(preset && preset.isDefault)
  };
}

function normalizeFilterPresetMode(mode) {
  const text = String(mode || "").trim().toUpperCase();
  return text || "USB";
}

function makeFilterPresetId(mode) {
  return `fp-${normalizeFilterPresetMode(mode).toLowerCase()}-${Date.now().toString(36)}-${Math.random().toString(36).slice(2, 7)}`;
}

function clampFilterPresetHz(value) {
  const number = Math.round(Number(value));
  if (!Number.isFinite(number)) return 0;
  return Math.max(FILTER_PRESET_MIN_HZ, Math.min(FILTER_PRESET_MAX_HZ, number));
}

function normalizeFilterPresetName(name, low, high) {
  const text = String(name || "").trim() || formatFilterPresetDefaultName(low, high);
  return text.slice(0, FILTER_PRESET_NAME_MAX_LENGTH);
}

function normalizeFilterPresetItem(preset, mode) {
  const output = cloneFilterPresetItem(preset);
  if (!output.id) output.id = makeFilterPresetId(mode);
  if (!Number.isFinite(output.low)) output.low = -300;
  if (!Number.isFinite(output.high)) output.high = 3000;
  output.low = clampFilterPresetHz(output.low);
  output.high = clampFilterPresetHz(output.high);
  if (output.high < output.low) {
    const swap = output.low;
    output.low = output.high;
    output.high = swap;
  }
  migrateLegacySidebandFilterPreset(output, mode);
  output.low = clampFilterPresetHz(output.low);
  output.high = clampFilterPresetHz(output.high);
  if (output.high < output.low) {
    const swap = output.low;
    output.low = output.high;
    output.high = swap;
  }
  output.name = normalizeFilterPresetName(output.name, output.low, output.high);
  return output;
}

function migrateLegacySidebandFilterPreset(preset, mode) {
  const key = normalizeFilterPresetMode(mode);
  const width = getFilterPresetBandwidth(preset);
  if (!Number.isFinite(width) || preset.id !== `${key.toLowerCase()}-${width}`) return;
  if (key === "USB" || key === "DIGU") {
    if (preset.low === 300 && preset.high === width + 300) {
      preset.low = 100;
      preset.high = width + 100;
    }
    return;
  }
  if (key === "LSB" || key === "DIGL") {
    if (preset.low === -(width + 300) && preset.high === -300) {
      preset.low = -(width + 100);
      preset.high = -100;
    }
  }
}

function getFilterPresetBandwidth(preset) {
  return Math.abs(Number(preset.high) - Number(preset.low));
}

function compareFilterPresetBandwidthDescending(left, right) {
  const leftWidth = getFilterPresetBandwidth(left);
  const rightWidth = getFilterPresetBandwidth(right);
  if (rightWidth !== leftWidth) return rightWidth - leftWidth;
  const leftName = String(left.name || "");
  const rightName = String(right.name || "");
  const nameCompare = leftName.localeCompare(rightName, undefined, { numeric: true, sensitivity: "base" });
  if (nameCompare) return nameCompare;
  if (left.low !== right.low) return left.low - right.low;
  return left.high - right.high;
}

function normalizeFilterPresetItems(items, mode) {
  if (!isFilterPresetModeSupported(mode) || !Array.isArray(items)) return [];
  const output = [];
  const seen = new Set();
  for (const item of items) {
    const preset = normalizeFilterPresetItem(item, mode);
    if (seen.has(preset.id)) preset.id = makeFilterPresetId(mode);
    seen.add(preset.id);
    output.push(preset);
  }
  output.sort(compareFilterPresetBandwidthDescending);
  return output;
}

function cloneFilterPresetsByMode(source) {
  const output = {};
  if (!source || typeof source !== "object") return output;
  Object.keys(source).forEach((mode) => {
    const key = normalizeFilterPresetMode(mode);
    if (!isFilterPresetModeSupported(key)) return;
    output[key] = normalizeFilterPresetItems(source[mode], key);
  });
  return output;
}

function getDefaultFilterPresetsByMode() {
  return cloneFilterPresetsByMode(DEFAULT_FILTER_PRESETS_BY_MODE);
}

function getDefaultFilterPresetsForMode(mode) {
  if (!isFilterPresetModeSupported(mode)) return [];
  const defaults = getDefaultFilterPresetsByMode();
  const key = normalizeFilterPresetMode(mode);
  return defaults[key] || [];
}

function isDefaultFilterPresetId(mode, presetId) {
  if (!isFilterPresetModeSupported(mode)) return false;
  const id = String(presetId || "");
  return getDefaultFilterPresetsForMode(mode).some((item) => item.id === id);
}

function normalizeFilterPresetModeMap(source) {
  const defaults = getDefaultFilterPresetsByMode();
  const output = cloneFilterPresetsByMode(source);
  Object.keys(defaults).forEach((mode) => {
    if (!(mode in output)) output[mode] = defaults[mode];
  });
  return output;
}

function formatFilterPresetDefaultName(low, high) {
  const width = Math.abs((Number.isFinite(high) ? high : 3000) - (Number.isFinite(low) ? low : -300));
  if (width >= 1000) {
    const value = width / 1000;
    return `${value % 1 === 0 ? value.toFixed(0) : value.toFixed(1)}k`;
  }
  return String(Math.round(width));
}
;
"use strict";

function createRfOverlayPanel(channelIndex) {
  const suffix = channelIndex === 1 ? "B" : "";
  const transparentPixel = "data:image/gif;base64,R0lGODlhAQABAIAAAAAAAP///ywAAAAAAQABAAACAUwAOw==";
  const panel = document.createElement("div");
  panel.id = `rfOverlayPanel${suffix}`;
  panel.className = "rf-overlay-panel";
  panel.hidden = true;
  panel.innerHTML = `
    <div class="rf-overlay-top">
      <div>
        <div class="rf-overlay-ant-row"><span>ANT1</span><span class="tx-ant">ANT1</span><span id="rfOverlayBandwidth${suffix}" class="filter-width">0.0K</span></div>
        <div id="rfOverlayMutedRow${suffix}" class="rf-overlay-muted-row"></div>
      </div>
      <div id="rfOverlayStateRow${suffix}" class="rf-overlay-state-row"></div>
    </div>
    <div class="rf-overlay-main-row">
      <div id="rfOverlayFrequency${suffix}" class="rf-overlay-frequency">0.000.000</div>
      <div id="rfOverlayModeText${suffix}" class="rf-overlay-mode-text" tabindex="0" role="button" aria-haspopup="true">-</div>
    </div>
    <div class="rf-overlay-meter-row">
      <div id="rfOverlayMeter${suffix}" class="rf-overlay-meter"><div class="rf-overlay-meter-green"></div><div class="rf-overlay-meter-red"></div><div class="rf-overlay-meter-hold"></div></div>
      <div id="rfOverlaySMeter${suffix}" class="rf-overlay-meter-label">S0</div>
    </div>
    <div id="rfOverlayScaleRow${suffix}" class="rf-overlay-scale-row"><span>1</span><span>3</span><span>5</span><span>7</span><span>9</span><span>+20</span><span>+40</span><span>+60</span><span>+80</span></div>
    <div class="rf-overlay-action-row">
      <button id="rfOverlayAudioButton${suffix}" class="rf-overlay-action-button rf-overlay-icon-button" type="button"><span id="rfOverlayAudioFallback${suffix}" class="rf-overlay-audio-fallback">Vol</span><img id="rfOverlayAudioIcon${suffix}" src="${transparentPixel}" alt="" aria-hidden="true"></button>
      <button id="rfOverlayAgcButton${suffix}" class="rf-overlay-action-button" type="button">AGC</button>
      <button id="rfOverlayDspButton${suffix}" class="rf-overlay-action-button" type="button">DSP</button>
      <button id="rfOverlayStepButton${suffix}" class="rf-overlay-action-button" type="button">STEP</button>
      <button id="rfOverlaySplitButton${suffix}" class="rf-overlay-action-button rf-overlay-split-button" type="button">SPLT</button>
    </div>
    <div id="rfOverlayBandPopup${suffix}" class="rf-overlay-popup rf-overlay-band-popup" hidden></div>
    <div id="rfOverlayModePopup${suffix}" class="rf-overlay-popup rf-overlay-mode-popup" hidden></div>
    <div id="rfOverlayAgcPopup${suffix}" class="rf-overlay-popup rf-overlay-agc-popup" hidden></div>
    <div id="rfOverlayAudioPopup${suffix}" class="rf-overlay-popup rf-overlay-audio-popup" hidden></div>
    <div id="rfOverlayDspPopup${suffix}" class="rf-overlay-popup rf-overlay-dsp-popup" hidden></div>
    <div id="rfOverlayStepPopup${suffix}" class="rf-overlay-popup rf-overlay-step-popup" hidden></div>`;
  return panel;
}

function buildRfOverlayPanels() {
  const layer = $("rfOverlayLayer");
  if (!layer || $("rfOverlayPanel")) return;
  layer.appendChild(createRfOverlayPanel(0));
  layer.appendChild(createRfOverlayPanel(1));
}
;
"use strict";

const $ = (id) => document.getElementById(id);

buildRfOverlayPanels();

const el = {
  app: $("app"),
  subtitle: $("subtitle"),
  subtitleText: $("subtitleText"),
  statusLight: $("statusLight"),
  endpoint: $("endpoint"),
  receiver: $("receiver"),
  channel: $("channel"),
  statusText: $("statusText"),
  streamText: $("streamText"),
  authModal: $("authModal"),
  authForm: $("authForm"),
  authAccessCode: $("authAccessCode"),
  authSubmitButton: $("authSubmitButton"),
  authCancelButton: $("authCancelButton"),
  authMessage: $("authMessage"),
  connectButton: $("connectButton"),
  disconnectButton: $("disconnectButton"),
  browserSpeakerMuted: $("browserSpeakerMuted"),
  browserSpeakerButton: $("browserSpeakerButton"),
  browserSpeakerFallback: $("browserSpeakerFallback"),
  browserSpeakerIcon: $("browserSpeakerIcon"),
  browserVolume: $("browserVolume"),
  browserMicMuted: $("browserMicMuted"),
  browserMicButton: $("browserMicButton"),
  browserMicFallback: $("browserMicFallback"),
  browserMicIcon: $("browserMicIcon"),
  browserMicLevel: $("browserMicLevel"),
  leftSideControlsToggle: $("leftSideControlsToggle"),
  sideControlsToggle: $("sideControlsToggle"),
  leftSideControls: $("leftSideControls"),
  rightSideControls: $("rightSideControls"),
  audioRate: $("audioRate"),
  audioChannels: $("audioChannels"),
  packetSamples: $("packetSamples"),
  codec: $("codec"),
  playAudio: $("playAudio"),
  useMic: $("useMic"),
  audioAdaptiveResampling: $("audioAdaptiveResampling"),
  audioNetworkProfile: $("audioNetworkProfile"),
  audioStartBufferMs: $("audioStartBufferMs"),
  audioMaxBufferMs: $("audioMaxBufferMs"),
  audioBufferCapacityMs: $("audioBufferCapacityMs"),
  opusApplication: $("opusApplication"),
  opusSignal: $("opusSignal"),
  opusBandwidth: $("opusBandwidth"),
  opusBitrate: $("opusBitrate"),
  opusComplexity: $("opusComplexity"),
  opusFrameMs: $("opusFrameMs"),
  opusVbr: $("opusVbr"),
  opusCvbr: $("opusCvbr"),
  opusFec: $("opusFec"),
  opusDtx: $("opusDtx"),
  opusPacketLoss: $("opusPacketLoss"),
  audioUnlockButton: $("audioUnlockButton"),
  rfMode: $("rfMode"),
  iqRate: $("iqRate"),
  rfAverage: $("rfAverage"),
  displayPixels: $("displayPixels"),
  displayRate: $("displayRate"),
  rfWaterfallFramesPerLine: $("rfWaterfallFramesPerLine"),
  displayMousewheelZoomStep: $("displayMousewheelZoomStep"),
  displayFft: $("displayFft"),
  displayWindow: $("displayWindow"),
  displayDetector: $("displayDetector"),
  displayAverage: $("displayAverage"),
  displayMin: $("displayMin"),
  displayMax: $("displayMax"),
  displayAvgTime: $("displayAvgTime"),
  displayAccuracy: $("displayAccuracy"),
  displayKeyframe: $("displayKeyframe"),
  displayOneHz: $("displayOneHz"),
  displayDelta: $("displayDelta"),
  displayBlockDelta: $("displayBlockDelta"),
  displayAdaptive: $("displayAdaptive"),
  quantBits: $("quantBits"),
  viewOptionsRows: $("viewOptionsRows"),
  filterPresetModeText: $("filterPresetModeText"),
  filterPresetRows: $("filterPresetRows"),
  bandplanRegion: $("bandplanRegion"),
  bandplanUkDefaultsButton: $("bandplanUkDefaultsButton"),
  bandplanRows: $("bandplanRows"),
  frequency: $("frequency"),
  mode: $("mode"),
  sensorsSmeter: $("sensorsSmeter"),
  txFwdPowerMeter: $("txFwdPowerMeter"),
  txFwdPowerMeterValue: $("txFwdPowerMeterValue"),
  txFwdPowerScale0: $("txFwdPowerScale0"),
  txFwdPowerScale1: $("txFwdPowerScale1"),
  txFwdPowerScale2: $("txFwdPowerScale2"),
  txFwdPowerScale3: $("txFwdPowerScale3"),
  txSwrMeter: $("txSwrMeter"),
  txSwrMeterValue: $("txSwrMeterValue"),
  txDrive: $("txDrive"),
  txDriveValue: $("txDriveValue"),
  txTuneDrive: $("txTuneDrive"),
  txTuneDriveValue: $("txTuneDriveValue"),
  sideMeterAvgButton: $("sideMeterAvgButton"),
  sideMeterPkButton: $("sideMeterPkButton"),
  sideMeterBinButton: $("sideMeterBinButton"),
  timeToReturn: $("timeToReturn"),
  showDebugRibbon: $("showDebugRibbon"),
  filterLow: $("filterLow"),
  filterHigh: $("filterHigh"),
  setFrequencyButton: $("setFrequencyButton"),
  pttButton: $("pttButton"),
  tuneButton: $("tuneButton"),
  twoToneButton: $("twoToneButton"),
  monButton: $("monButton"),
  psaButton: $("psaButton"),
  duplexButton: $("duplexButton"),
  clearLogButton: $("clearLogButton"),
  log: $("log"),
  rfBody: $("rfBody"),
  rfSlot: $("rfSlot"),
  rfCanvas: $("rfCanvas"),
  rfFrequencySlot: $("rfFrequencySlot"),
  rfFrequencyCanvas: $("rfFrequencyCanvas"),
  rfOverlayLayer: $("rfOverlayLayer"),
  rfOverlayPanel: $("rfOverlayPanel"),
  rfOverlayStateRow: $("rfOverlayStateRow"),
  rfOverlayMutedRow: $("rfOverlayMutedRow"),
  rfOverlayFrequency: $("rfOverlayFrequency"),
  rfOverlayModeText: $("rfOverlayModeText"),
  rfOverlayModePopup: $("rfOverlayModePopup"),
  rfOverlayBandPopup: $("rfOverlayBandPopup"),
  rfOverlayBandwidth: $("rfOverlayBandwidth"),
  rfOverlayMeter: $("rfOverlayMeter"),
  rfOverlaySMeter: $("rfOverlaySMeter"),
  rfOverlayScaleRow: $("rfOverlayScaleRow"),
  rfOverlaySplitButton: $("rfOverlaySplitButton"),
  rfOverlayAgcButton: $("rfOverlayAgcButton"),
  rfOverlayAgcPopup: $("rfOverlayAgcPopup"),
  rfOverlayAudioButton: $("rfOverlayAudioButton"),
  rfOverlayAudioIcon: $("rfOverlayAudioIcon"),
  rfOverlayAudioFallback: $("rfOverlayAudioFallback"),
  rfOverlayAudioPopup: $("rfOverlayAudioPopup"),
  rfOverlayDspButton: $("rfOverlayDspButton"),
  rfOverlayDspStates: $("rfOverlayDspStates"),
  rfOverlayDspPopup: $("rfOverlayDspPopup"),
  rfOverlayStepButton: $("rfOverlayStepButton"),
  rfOverlayStepPopup: $("rfOverlayStepPopup"),
  rfOverlayPanelB: $("rfOverlayPanelB"),
  rfOverlayStateRowB: $("rfOverlayStateRowB"),
  rfOverlayMutedRowB: $("rfOverlayMutedRowB"),
  rfOverlayFrequencyB: $("rfOverlayFrequencyB"),
  rfOverlayModeTextB: $("rfOverlayModeTextB"),
  rfOverlayModePopupB: $("rfOverlayModePopupB"),
  rfOverlayBandPopupB: $("rfOverlayBandPopupB"),
  rfOverlayBandwidthB: $("rfOverlayBandwidthB"),
  rfOverlayMeterB: $("rfOverlayMeterB"),
  rfOverlaySMeterB: $("rfOverlaySMeterB"),
  rfOverlayScaleRowB: $("rfOverlayScaleRowB"),
  rfOverlaySplitButtonB: $("rfOverlaySplitButtonB"),
  rfOverlayAgcButtonB: $("rfOverlayAgcButtonB"),
  rfOverlayAgcPopupB: $("rfOverlayAgcPopupB"),
  rfOverlayAudioButtonB: $("rfOverlayAudioButtonB"),
  rfOverlayAudioIconB: $("rfOverlayAudioIconB"),
  rfOverlayAudioFallbackB: $("rfOverlayAudioFallbackB"),
  rfOverlayAudioPopupB: $("rfOverlayAudioPopupB"),
  rfOverlayDspButtonB: $("rfOverlayDspButtonB"),
  rfOverlayDspStatesB: $("rfOverlayDspStatesB"),
  rfOverlayDspPopupB: $("rfOverlayDspPopupB"),
  rfOverlayStepButtonB: $("rfOverlayStepButtonB"),
  rfOverlayStepPopupB: $("rfOverlayStepPopupB"),
  rfWaterfallSlot: $("rfWaterfallSlot"),
  rfWaterfall: $("rfWaterfall"),
  rfWaterfallOverlay: $("rfWaterfallOverlay"),
  audioCanvas: $("audioCanvas"),
  audioWaterfall: $("audioWaterfall"),
  sideMeterCanvas: $("sideMeterCanvas"),
  sideMeterValueText: $("sideMeterValueText"),
  sideMeterView: $("sideMeterView"),
  sideAudioView: $("sideAudioView"),
  sideLinkView: $("sideLinkView"),
  sideLeftTopList: $("sideLeftTopList"),
  sideLeftBottomList: $("sideLeftBottomList"),
  sideLeftGroupSplitter: $("sideLeftGroupSplitter"),
  sideTopList: $("sideTopList"),
  sideBottomList: $("sideBottomList"),
  sideGroupSplitter: $("sideGroupSplitter"),
  sideGroupContextMenu: $("sideGroupContextMenu"),
  sideGroupSoloButton: $("sideGroupSoloButton"),
  sideGroupCloseAllButton: $("sideGroupCloseAllButton"),
  sideGroupOpenAllButton: $("sideGroupOpenAllButton"),
  rx1Button: $("rx1Button"),
  rx2Button: $("rx2Button"),
  linkQualityCanvas: $("linkQualityCanvas"),
  linkQualityStatus: $("linkQualityStatus"),
  linkRxRate: $("linkRxRate"),
  linkTxRate: $("linkTxRate"),
  linkRttRate: $("linkRttRate"),
  rfDebugRibbon: $("rfDebugRibbon"),
  rfRate: $("rfRate"),
  rfRawDbmRange: $("rfRawDbmRange"),
  rfLeftHz: $("rfLeftHz"),
  rfSizeHz: $("rfSizeHz"),
  rfDdsHz: $("rfDdsHz"),
  rfIfHz: $("rfIfHz"),
  rfTitle: $("rfTitle"),
  audioRateText: $("audioRateText"),
  rxKbps: $("rxKbps"),
  txKbps: $("txKbps"),
  roundTripText: $("roundTripText"),
  audioOutputText: $("audioOutputText")
};

function getOverlayElementKey(name, channelIndex) {
  return channelIndex === 1 ? `${name}B` : name;
}

function buildOverlayRefs(channelIndex) {
  const refs = { channelIndex };
  for (const item of OVERLAY_REF_MAP) {
    refs[item[0]] = el[getOverlayElementKey(item[1], channelIndex)] || null;
  }
  return refs;
}

function getOverlayRefs(channelIndex) {
  return overlayRefsByChannel[channelIndex === 1 ? 1 : 0];
}

function forEachOverlayRefs(callback) {
  for (const channelIndex of OVERLAY_CHANNELS) callback(getOverlayRefs(channelIndex), channelIndex);
}

const overlayRefsByChannel = OVERLAY_CHANNELS.map((channelIndex) => buildOverlayRefs(channelIndex));
;
"use strict";

const STATE_DEFAULTS = Object.freeze({
  connection: Object.freeze({
    socket: null,
    connectionTimer: 0,
    connectionId: 0,
    connected: false
  }),
  authentication: Object.freeze({
    authenticationRequired: false,
    authenticated: false,
    authenticationOkReceived: false,
    authPermissionsReceived: false,
    initialStreamsConfigured: false,
    authPermissions: new Set(),
    authPermissionText: "",
    authLastDeniedAt: 0
  }),
  radio: Object.freeze({
    previousAudioCodec: "opus",
    lastPcmPacketSamples: "2880",
    txActive: false,
    txEnabled: false,
    radioReady: false,
    txDisabledAtStartup: false,
    receiveOnly: false,
    displayDuplex: false,
    monEnabled: false,
    pureSignalAutoEnabled: false,
    processing: new Map(), // MW0LGE(ai) Shared by both receivers.
    processingPending: new Map(), // MW0LGE(ai)
    deviceName: "",
    radioModelMaxPowerWatts: DEFAULT_TX_POWER_MAX_WATTS,
    rx2Enabled: false,
    txReceiverIndex: 0,
    txChannelIndex: 0,
    txOnVfoB: false,
    hasTxRouting: false,
    hasTxSensors: false,
    txSensorsMicDbm: 0,
    txSensorsRmsWatts: 0,
    txSensorsPeakWatts: 0,
    txSensorsSwr: 0,
    txSensorsLastAt: 0,
    txDrive: 0,
    hasTxDrive: false,
    txTuneDrive: 0,
    hasTxTuneDrive: false,
    txPowerSmoothedWatts: 0,
    txPowerSmoothingInitialized: false,
    txPowerSmoothingLastAt: 0,
    centreHz: 0,
    tunedHz: 0,
    ifOffsetHz: 0,
    txFrequencyHz: 0,
    rx2CentreHz: 0,
    rx2TunedHz: 0,
    rx2IfOffsetHz: 0,
    hasRx2DdsFrequency: false,
    hasRx2VfoFrequency: false,
    hasRx2IfOffset: false,
    hasDdsFrequency: false,
    hasVfoFrequency: false,
    hasIfOffset: false,
    serverDdsHz: 0,
    serverVfoHz: 0,
    serverIfOffsetHz: 0,
    serverVfoByChannel: [0, 0],
    serverIfOffsetByChannel: [0, 0],
    hasServerDdsFrequency: false,
    hasServerVfoFrequency: false,
    hasServerIfOffset: false,
    hasServerVfoByChannel: [false, false],
    hasServerIfOffsetByChannel: [false, false],
    hasTxFrequency: false,
    isCtunEnabled: false,
    hasCtunState: false,
    cwPitchHz: RF_CW_VISUAL_SHIFT_HZ,
    currentModulation: "",
    splitEnabled: false,
    ritEnabled: false,
    xitEnabled: false,
    ritOffsetHz: 0,
    xitOffsetHz: 0,
    vfoLocked: false,
    tuneEnabled: false,
    twoToneEnabled: false,
    nbEnabled: false,
    nbMode: 0,
    snbEnabled: false,
    nrEnabled: false,
    nrMode: 0,
    anfEnabled: false,
    apfEnabled: false,
    binEnabled: false,
    agcMode: "",
    agcGain: 0,
    agcAuto: false,
    rxMute: [false, false],
    rxAf: [[100, 100], [100, 100]],
    rxBalance: [[0, 0], [0, 0]],
    sqlEnabled: [false, false],
    sqlLevel: [-80, -80],
    vfoByChannel: [0, 0],
    hasVfoByChannel: [false, false],
    filterLow: -300,
    filterHigh: 3000,
    hasFilterBand: false,
    filterPresetsByMode: null,
    filterPresetEditMode: "",
    filterPresetEditId: "",
    filterPresetEditIsNew: false,
    filterPresetEditName: "",
    filterPresetEditLow: 0,
    filterPresetEditHigh: 0,
    filterPresetActionMode: "",
    filterPresetActionRemaining: 0,
    filterPresetActionTimer: 0,
    filterSnapEnabled: false,
    txFilterLow: 0,
    txFilterHigh: 0,
    receivers: []
  }),
  txAudio: Object.freeze({
    txRequest: null,
    txRelease: null,
    previousTxReceiver: -1,
    txInhibitedReceiver: -1,
    rx2AwaitingTxEnable: false,
    txSourceRequested: false,
    txAudioCapture: null,
    txAudioStarting: null,
    txAudioSettings: null,
    txOpusEncoder: null,
    txAudioChronoFrames: 0,
    txAudioFramesSent: 0,
    txAudioBytesSent: 0,
    txAudioUnderflows: 0,
    txAudioDroppedSamples: 0,
    txAudioLastError: "none",
    txAudioLastFormat: -1,
    txAudioLastSentAt: 0,
    txAudioLoggedStart: false,
    txOpusLoggedEncode: false,
    txAudioReconfigureUntilAt: 0,
    txAudioExpectedFormat: -1,
    txAudioExpectedSampleRate: 0,
    txAudioExpectedChannels: 0,
    txAudioExpectedScalarLength: 0
  }),
  traffic: Object.freeze({
    audioBytes: 0,
    inboundBytes: 0,
    outboundBytes: 0,
    lastRateInboundBytes: 0,
    lastRateOutboundBytes: 0,
    lastRateAt: performance.now(),
    rxKbps: 0,
    txKbps: 0,
    roundTripMs: -1,
    roundTripProbeAt: 0,
    roundTripProbeSentAt: [],
    linkQualityHistory: [],
    linkQualityLastSampleAt: 0,
    linkQualityPendingAudioDrops: 0,
    linkQualityPendingDisplayErrors: 0
  }),
  rfDisplay: Object.freeze({
    rfActive: false,
    activeRfMode: "",
    rfFrames: 0,
    rfFps: 0,
    rfFpsAt: performance.now(),
    rfWaterfallScaleFps: 0,
    rfWaterfallFrameCounter: 0,
    rfWaterfallBuffer: null,
    rfWaterfallBufferInitialized: false,
    rfWaterfallTopRow: 0,
    rfWaterfallLineCount: 0,
    rfSpectrumSplitPercent: 58,
    rfSplitResizeHover: false,
    rfSplitResizePointerOffsetPx: 0,
    rfFilterHoverEdge: "",
    rfFilterDragEdge: "",
    rfFilterDragOverrideActive: false,
    rfFilterDragOverrideLowHz: 0,
    rfFilterDragOverrideHighHz: 0,
    rfFilterDragOverrideUntilAt: 0,
    rfFilterDragOverrideTimer: 0,
    lastDisplaySpan: 0,
    lastDisplayLeft: 0,
    activeDisplayMinDbm: -115,
    activeDisplayMaxDbm: -60,
    activeBandDbmKey: "",
    viewOptionsBandKey: "",
    hasNoiseFloorDbm: false,
    noiseFloorDbm: 0,
    noiseFloorInvalid: false,
    pendingDisplayMinDbm: -115,
    pendingDisplayMaxDbm: -60,
    hasPendingDisplayDbmRange: false,
    pendingDisplayDbmUntilAt: 0,
    displayDecodeDrops: 0,
    displayInvalidPackets: 0,
    audioDragHandle: "",
    audioFilterDragOverrideActive: false,
    audioFilterDragOverrideLowHz: 0,
    audioFilterDragOverrideHighHz: 0,
    audioFilterDragOverrideUntilAt: 0,
    audioFilterDragOverrideTimer: 0,
    rfDragging: false,
    rfDragMode: "",
    rfDragTargetChannel: 0,
    rfDragVfoPointerOffsetHz: 0,
    rfDragUseDirectVfoCommand: false,
    rfDragStartX: 0,
    rfDragStartCentreHz: 0,
    rfDragStartTunedHz: 0,
    rfDragLastFrequencyHz: 0,
    hasRfDragLastFrequency: false,
    rfDbmDragMode: "",
    rfDbmHoverMode: "",
    rfDbmDragStartY: 0,
    rfDbmStartMin: -115,
    rfDbmStartMax: -60,
    lastFilterAt: 0,
    lastDbmRangeAt: 0,
    pendingDisplayPanSlider: 0.5,
    hasPendingDisplayPanSlider: false,
    pendingDisplayPanUntilAt: 0,
    displayZoomSlider: 0,
    displayPanSlider: 0.5,
    zoomCentreFrequencyHz: 0,
    hasZoomCentreFrequency: false,
    zoomCentreAnchorPosition: 0.5,
    zoomCentreZeroBeatLocked: false,
    zoomCentreZeroBeatLockChannel: 0,
    zoomCentreZeroBeatSnapActive: false,
    zoomCentreZeroBeatSnapChannel: -1,
    isDraggingZoomCentre: false,
    isDraggingExistingZoomCentre: false,
    hasMovedZoomCentreDrag: false,
    pendingDisplayRecenterFrequencyHz: 0,
    hasPendingDisplayRecenter: false,
    pendingDisplayRecenterUntilAt: 0,
    ignoreDisplayZoomFrequencyUntilAt: 0,
    queuedTuneHz: 0,
    queuedTuneVfoHz: 0,
    queuedTuneIsFinal: false,
    queuedTuneDragMode: "",
    queuedTuneChannel: 0,
    hasQueuedTuneRequest: false,
    isTuneCommandInFlight: false,
    rfWheelTuneFrequencyHz: 0,
    rfWheelTuneChannel: 0,
    rfWheelTuneUntilAt: 0,
    queuedFilterLowHz: 0,
    queuedFilterHighHz: 0,
    queuedFilterIsFinal: false,
    hasQueuedFilterRequest: false,
    isFilterCommandInFlight: false,
    frequencyDragOverrideActive: false,
    frequencyDragOverrideMode: "",
    frequencyDragOverrideChannel: 0,
    frequencyDragOverrideDdsHz: 0,
    frequencyDragOverrideVfoHz: 0,
    frequencyDragOverrideIfOffsetHz: 0,
    frequencyDragOverrideUntilAt: 0,
    frequencyDragOverrideTimer: 0,
    sMeterDisplayMode: "sunit",
    sMeterSignalSource: SMETER_SIGNAL_SOURCE_DEFAULT,
    localControlHoldoffs: {},
    displayDecoder: null,
    lastDisplayFrame: null,
    renderPending: false,
    renderDirtyFlags: 0,
    lastReadoutRenderAt: 0,
    lastRfSpectrum: new Float32Array(0),
    lastRfSpectrumScaleMinDbm: 0,
    lastRfSpectrumScaleMaxDbm: 0,
    hasLastRfSpectrumScale: false,
    rfRawMinDbm: 0,
    rfRawMaxDbm: 0,
    hasRfRawDbmRange: false,
    holdRfSpectrumUntilNextDisplayFrame: false,
    rfAverageBuffer: null,
    displaySpectrumBuffer: new Float32Array(0),
    canvasContexts: new WeakMap(),
    imageRowCache: new WeakMap(),
    spectrumBackgroundCache: new WeakMap()
  }),
  audioReceive: Object.freeze({
    lastAudioRate: 0,
    lastIqRate: 0,
    opusFrames: 0,
    opusDecodedBlocks: 0,
    opusDecodedSamples: 0,
    opusLastPacketBytes: 0,
    opusMinPacketBytes: 0,
    opusMaxPacketBytes: 0,
    opusLastSampleRate: 0,
    opusLastChannels: 0,
    opusLastError: "none",
    opusDecoderStatus: "idle",
    opusSupport: "unknown",
    opusConfiguredRate: 0,
    opusConfiguredChannels: 0,
    audioFrames: 0,
    audioRxFrames: 0,
    audioLastStreamType: -1,
    audioLastFormat: -1,
    audioLastLength: 0,
    audioLastPayloadBytes: 0,
    audioLastCommand: "none",
    audioLastFrameAt: 0,
    audioInvalidPackets: 0,
    audioReconfigureUntilAt: 0,
    audioTransitionSuppressUntilAt: 0,
    audioExpectedReceiver: -1,
    audioExpectedFormat: -1,
    audioExpectedSampleRate: 0,
    audioExpectedChannels: 0,
    audioExpectedScalarLength: 0,
    audioLastPacketAt: 0,
    audioExpectedPacketMs: 0,
    audioSuspectedMissingFrames: 0,
    audioOutputDrops: 0,
    audioOutputUnderruns: 0,
    audioLastOutputStarvationAt: 0,
    opusLoggedReceive: false,
    opusLoggedDecode: false,
    opusDecoder: null,
    audioRing: null,
    iqRing: null,
    audioAnalyzer: null,
    iqAnalyzer: null,
    audioOut: null,
    lastAudioAnalysisAt: 0,
    lastAudioOutputStatusAt: 0,
    lastAudioOutputStatusText: "",
    lastAudioSpectrum: new Float32Array(0),
    audioAnalysisBuffer: new Float32Array(4096),
    iqAnalysisI: new Float32Array(8192),
    iqAnalysisQ: new Float32Array(8192)
  }),
  overlays: Object.freeze({
    hasSignalDbm: false,
    overlayModeOptionsKey: "",
    overlayStateKey: "",
    overlayDspOptionsKey: "",
    overlayStepOptionsKey: "",
    overlayBandOptionsKey: "",
    overlayAgcOptionsKey: "",
    overlayAudioOptionsKey: "",
    overlayModeOptionsKeyB: "",
    overlayStateKeyB: "",
    overlayDspOptionsKeyB: "",
    overlayStepOptionsKeyB: "",
    overlayBandOptionsKeyB: "",
    overlayAgcOptionsKeyB: "",
    overlayAudioOptionsKeyB: "",
    overlayFrequencyEditChannel: -1,
    overlayPlacementFreezeChannel: -1,
    overlayModeClickSuppressUntilAt: 0,
    overlayPopupClickSuppressUntilAt: {},
    overlayCollapsedA: false,
    overlayCollapsedB: false,
    rfOverlayStacked: false,
    rfOverlayStackedASide: "left",
    rfOverlayStackedBSide: "right"
  }),
  sideLayout: Object.freeze({
    sideControlsCollapsed: false,
    leftSideControlsCollapsed: true,
    sideMeterCollapsed: false,
    sideMeterFloating: false,
    sideMeterFloatingLeft: 80,
    sideMeterFloatingTop: 30,
    sideMeterFloatingLeftPercent: 0,
    sideMeterFloatingTopPercent: 0,
    sideMeterFloatingPositionMode: "percent",
    sideMeterFloatingWidth: 300,
    sideMeterFloatingHeight: 118,
    sideMeterFloatingSlot: "spectrum",
    sideAudioCollapsed: false,
    sideLinkCollapsed: true,
    sideTopSoloMode: false,
    sideBottomSoloMode: false,
    sideLeftTopSoloMode: false,
    sideLeftBottomSoloMode: false,
    sideContextMenuListId: "",
    sideContextMenuGroupId: "",
    sideGroupClickSuppressUntilAt: 0,
    sideSplitPercent: 66.666,
    sideLeftSplitPercent: 66.666
  }),
  tuning: Object.freeze({
    tuningDragStepHz: 1,
    tuningMouseWheelStepHz: 1,
    tuningSnapDragEnabled: false,
    tuningSnapMouseWheelEnabled: false
  }),
  metering: Object.freeze({
    signalDbm: -200,
    avgSignalDbm: -200,
    peakSignalDbm: -200,
    smeterBarDbm: [-200, -200],
    smeterBarInitialized: [false, false],
    smeterBarLastAt: [0, 0]
  }),
  commandQueue: Object.freeze({
    coalescedCommands: new Map()
  }),
  diagnostics: Object.freeze({
    diagnosticLastLogAt: {}
  }),
  cachedNodes: Object.freeze({
    bandButtonNodes: null,
    bandButtonsKey: ""
  })
});

function cloneInitialStateValue(value) {
  if (Array.isArray(value)) return value.map(cloneInitialStateValue);
  if (value instanceof Float32Array) return new Float32Array(value);
  if (value instanceof Map) return new Map(value);
  if (value instanceof Set) return new Set(value);
  if (value instanceof WeakMap) return new WeakMap();
  if (value && typeof value === "object") {
    const output = {};
    for (const key of Object.keys(value)) output[key] = cloneInitialStateValue(value[key]);
    return output;
  }
  return value;
}

function createInitialState() {
  const output = {};
  for (const groupName of Object.keys(STATE_DEFAULTS)) {
    const group = STATE_DEFAULTS[groupName];
    for (const key of Object.keys(group)) output[key] = cloneInitialStateValue(group[key]);
  }
  return output;
}

const state = createInitialState();
;
"use strict";

function intValue(node, fallback) {
  const value = Number.parseInt(node.value, 10);
  return Number.isFinite(value) ? value : fallback;
}

function floatValue(node, fallback) {
  const value = Number.parseFloat(node.value);
  return Number.isFinite(value) ? value : fallback;
}

function clamp(value, min, max) {
  return Math.max(min, Math.min(max, value));
}

function boolText(value) {
  return value ? "true" : "false";
}


function getSideControlsToggleLabelOffsetPx() {
  if (!el || !el.sideControlsToggle) return 0;
  const rect = el.sideControlsToggle.getBoundingClientRect();
  if (rect.width > 0) return rect.width / 2;
  const style = window.getComputedStyle(el.sideControlsToggle);
  const width = Number.parseFloat(style.width);
  return Number.isFinite(width) ? width / 2 : 0;
}

function updateRangeSliderVisual(slider) {
  if (!slider || slider.type !== "range" || slider.classList.contains("rf-overlay-sql-slider")) return;
  const min = Number.parseFloat(slider.min);
  const max = Number.parseFloat(slider.max);
  const value = Number.parseFloat(slider.value);
  if (!Number.isFinite(min) || !Number.isFinite(max) || !Number.isFinite(value) || Math.abs(max - min) < 0.000001) {
    slider.style.setProperty("--slider-fill-pct", "50%");
    return;
  }
  const percent = clamp(((value - min) / (max - min)) * 100, 0, 100);
  slider.style.setProperty("--slider-fill-pct", `${percent.toFixed(3)}%`);
}

function bindRangeSliderVisual(slider) {
  if (!slider || slider.type !== "range" || slider.classList.contains("rf-overlay-sql-slider")) return;
  updateRangeSliderVisual(slider);
  if (slider.dataset.rangeVisualBound === "1") return;
  slider.dataset.rangeVisualBound = "1";
  slider.addEventListener("input", () => updateRangeSliderVisual(slider));
  slider.addEventListener("change", () => updateRangeSliderVisual(slider));
}
function isCwModulationMode(mode) {
  const normalized = String(mode || "").trim().toUpperCase();
  return normalized === "CWL" || normalized === "CWU";
}

function getCurrentCwPitchHz() {
  const pitch = Number(state.cwPitchHz);
  return Number.isFinite(pitch) && pitch > 0 ? Math.round(pitch) : RF_CW_VISUAL_SHIFT_HZ;
}

function getCwVisualShiftHzForMode(mode) {
  const normalized = String(mode || "").trim().toUpperCase();
  const pitch = getCurrentCwPitchHz();
  if (normalized === "CWL") return pitch;
  if (normalized === "CWU") return -pitch;
  return 0;
}

function shouldUseSplitVfoBCwVisualShift(channelIndex = channel()) {
  const targetChannel = Number.isFinite(channelIndex) ? channelIndex : channel();
  return receiver() === 0 && targetChannel === 1 && state.splitEnabled && !state.rx2Enabled;
}

function getCtunCwVisualShiftHz(channelIndex = channel()) {
  if (!(state.hasCtunState && state.isCtunEnabled) && !shouldUseSplitVfoBCwVisualShift(channelIndex)) return 0;
  const modulation = getReceiverChannelStateValue(channelIndex, "currentModulation", state.currentModulation || "");
  return getCwVisualShiftHzForMode(modulation);
}

function applyCtunCwVisualShift(frequencyHz, channelIndex = channel()) {
  const frequency = Number(frequencyHz);
  if (!Number.isFinite(frequency) || frequency <= 0) return 0;
  const shift = getCtunCwVisualShiftHz(channelIndex);
  if (!shift) return Math.max(0, Math.round(frequency));
  return Math.max(0, Math.round(frequency + shift));
}

function removeCtunCwVisualShift(frequencyHz, channelIndex = channel()) {
  const frequency = Number(frequencyHz);
  if (!Number.isFinite(frequency) || frequency <= 0) return 0;
  const shift = getCtunCwVisualShiftHz(channelIndex);
  if (!shift) return Math.max(0, Math.round(frequency));
  return Math.max(0, Math.round(frequency - shift));
}
;
"use strict";

function persistSectionStates(settings) {
  document.querySelectorAll("details.section").forEach((node, index) => {
    const key = node.id || `section-${index}`;
    settings[`section:${key}`] = node.open;
  });
}

function restoreSectionStates(settings) {
  document.querySelectorAll("details.section").forEach((node, index) => {
    const key = node.id || `section-${index}`;
    const settingKey = `section:${key}`;
    if (!(settingKey in settings)) return;
    node.open = !!settings[settingKey];
  });
}

function clearStoredSettings() {
  try {
    const keys = [];
    for (let index = 0; index < localStorage.length; index++) {
      const key = localStorage.key(index);
      if (key && key.indexOf("tci-html-settings") === 0) keys.push(key);
    }
    keys.forEach((key) => localStorage.removeItem(key));
  } catch {
  }
}

function persistSettings() {
  const settings = { __schema: SETTINGS_SCHEMA_VERSION };
  document.querySelectorAll("input, select").forEach((node) => {
    if (!node.id || node.dataset.noPersist === "1") return;
    if (node === el.endpoint && node.value === node.dataset.discovered) return; // MW0LGE(ai) Refresh automatic endpoints on reload.
    settings[node.id] = node.type === "checkbox" ? node.checked : node.value;
  });
  settings.overlayCollapsedA = !!state.overlayCollapsedA;
  settings.overlayCollapsedB = !!state.overlayCollapsedB;
  settings.sMeterDisplayMode = state.sMeterDisplayMode === "dbm" ? "dbm" : "sunit";
  settings.sMeterSignalSource = normalizeSmeterSignalSource(state.sMeterSignalSource);
  settings.rfSpectrumSplitPercent = clamp(state.rfSpectrumSplitPercent, 0, 100).toFixed(2);
  persistSideGroupOrders(settings);
  settings.sideControlsCollapsed = !!state.sideControlsCollapsed;
  settings.leftSideControlsCollapsed = !!state.leftSideControlsCollapsed;
  settings.sideMeterCollapsed = !!state.sideMeterCollapsed;
  settings.sideMeterFloating = !!state.sideMeterFloating;
  settings.sideMeterFloatingPositionUnits = "percent";
  settings.sideMeterFloatingLeft = clamp(Number(state.sideMeterFloatingLeftPercent) || 0, 0, 100).toFixed(4);
  settings.sideMeterFloatingTop = clamp(Number(state.sideMeterFloatingTopPercent) || 0, 0, 100).toFixed(4);
  settings.sideMeterFloatingWidth = Math.round(Number(state.sideMeterFloatingWidth) || 300);
  settings.sideMeterFloatingHeight = Math.round(Number(state.sideMeterFloatingHeight) || 118);
  settings.sideMeterFloatingSlot = state.sideMeterFloatingSlot === "waterfall" ? "waterfall" : "spectrum";
  settings.sideAudioCollapsed = !!state.sideAudioCollapsed;
  settings.sideLinkCollapsed = !!state.sideLinkCollapsed;
  settings.sideTopSoloMode = !!state.sideTopSoloMode;
  settings.sideBottomSoloMode = !!state.sideBottomSoloMode;
  settings.sideLeftTopSoloMode = !!state.sideLeftTopSoloMode;
  settings.sideLeftBottomSoloMode = !!state.sideLeftBottomSoloMode;
  settings.sideSplitPercent = clamp(state.sideSplitPercent, 15, 85).toFixed(3);
  settings.sideLeftSplitPercent = clamp(state.sideLeftSplitPercent, 15, 85).toFixed(3);
  settings.tuningDragStepHz = getTuningDragStepHz();
  settings.tuningMouseWheelStepHz = getTuningMouseWheelStepHz();
  settings.tuningSnapDragEnabled = !!state.tuningSnapDragEnabled;
  settings.tuningSnapMouseWheelEnabled = !!state.tuningSnapMouseWheelEnabled;
  settings.filterPresetsByMode = cloneFilterPresetsByMode(state.filterPresetsByMode);
  settings.filterSnapEnabled = !!state.filterSnapEnabled;
  settings.__audioStereoMigration = AUDIO_STEREO_MIGRATION_VERSION;
  persistSectionStates(settings);
  try {
    localStorage.setItem(SETTINGS_STORAGE_KEY, JSON.stringify(settings));
  } catch {
  }
}

function migrateBandplanDbmSettings(settings) {
  if (!settings) return;
  for (const band of getBandplanDefaults()) {
    const oldMinKey = bandInputId(band.key, "minDbm");
    const oldMaxKey = bandInputId(band.key, "maxDbm");
    const rxMinKey = bandInputId(band.key, "rxMinDbm");
    const rxMaxKey = bandInputId(band.key, "rxMaxDbm");
    const txMinKey = bandInputId(band.key, "txMinDbm");
    const txMaxKey = bandInputId(band.key, "txMaxDbm");
    if (oldMinKey in settings && !(rxMinKey in settings) && getBandplanInput(band.key, "rxMinDbm")) getBandplanInput(band.key, "rxMinDbm").value = settings[oldMinKey];
    if (oldMaxKey in settings && !(rxMaxKey in settings) && getBandplanInput(band.key, "rxMaxDbm")) getBandplanInput(band.key, "rxMaxDbm").value = settings[oldMaxKey];
    if (!(txMinKey in settings) && getBandplanInput(band.key, "txMinDbm")) getBandplanInput(band.key, "txMinDbm").value = String(getBandDefaultDbm(band, "txMinDbm", DEFAULT_TX_DISPLAY_MIN_DBM));
    if (!(txMaxKey in settings) && getBandplanInput(band.key, "txMaxDbm")) getBandplanInput(band.key, "txMaxDbm").value = String(getBandDefaultDbm(band, "txMaxDbm", DEFAULT_TX_DISPLAY_MAX_DBM));
  }
}

function restoreSettings() {
  let settings;
  try {
    settings = JSON.parse(localStorage.getItem(SETTINGS_STORAGE_KEY) || "null");
  } catch {
    clearStoredSettings();
    return;
  }
  if (!settings || settings.__schema !== SETTINGS_SCHEMA_VERSION) {
    clearStoredSettings();
    return;
  }
  document.querySelectorAll("input, select").forEach((node) => {
    if (!node.id || node.dataset.noPersist === "1" || !(node.id in settings)) return;
    if (node.type === "checkbox") node.checked = !!settings[node.id];
    else {
      node.value = settings[node.id];
      if (node === el.displayAvgTime || node === el.displayKeyframe) node.value = String(displayTimingValue(node));
      if (node.tagName === "SELECT" && node.selectedIndex < 0) {
        if (node === el.audioRate) node.value = "48000";
        else node.selectedIndex = 0;
      }
    }
  });
  migrateBandplanDbmSettings(settings);
  state.filterPresetsByMode = normalizeFilterPresetModeMap(settings.filterPresetsByMode);
  state.filterSnapEnabled = !!settings.filterSnapEnabled;
  state.overlayCollapsedA = !!settings.overlayCollapsedA;
  state.overlayCollapsedB = !!settings.overlayCollapsedB;
  applySideGroupOrders(settings);
  const sideSplitPercent = Number.parseFloat(settings.sideSplitPercent);
  if (Number.isFinite(sideSplitPercent)) state.sideSplitPercent = clamp(sideSplitPercent, 15, 85);
  const sideLeftSplitPercent = Number.parseFloat(settings.sideLeftSplitPercent);
  if (Number.isFinite(sideLeftSplitPercent)) state.sideLeftSplitPercent = clamp(sideLeftSplitPercent, 15, 85);
  applySideGroupSplitLayout();
  state.sideControlsCollapsed = !!settings.sideControlsCollapsed;
  state.leftSideControlsCollapsed = "leftSideControlsCollapsed" in settings ? !!settings.leftSideControlsCollapsed : true;
  applySideControlsCollapsedState(state.sideControlsCollapsed);
  applyLeftSideControlsCollapsedState(state.leftSideControlsCollapsed);
  state.sideMeterCollapsed = !!settings.sideMeterCollapsed;
  state.sideMeterFloating = !!settings.sideMeterFloating;
  if (settings.sideMeterFloatingPositionUnits === "percent") {
    const sideMeterFloatingLeftPercent = Number(settings.sideMeterFloatingLeft);
    const sideMeterFloatingTopPercent = Number(settings.sideMeterFloatingTop);
    state.sideMeterFloatingLeftPercent = Number.isFinite(sideMeterFloatingLeftPercent) ? clamp(sideMeterFloatingLeftPercent, 0, 100) : state.sideMeterFloatingLeftPercent;
    state.sideMeterFloatingTopPercent = Number.isFinite(sideMeterFloatingTopPercent) ? clamp(sideMeterFloatingTopPercent, 0, 100) : state.sideMeterFloatingTopPercent;
    state.sideMeterFloatingPositionMode = "percent";
  } else {
    state.sideMeterFloatingLeft = Number.isFinite(Number(settings.sideMeterFloatingLeft)) ? Number(settings.sideMeterFloatingLeft) : state.sideMeterFloatingLeft;
    state.sideMeterFloatingTop = Number.isFinite(Number(settings.sideMeterFloatingTop)) ? Number(settings.sideMeterFloatingTop) : state.sideMeterFloatingTop;
    state.sideMeterFloatingPositionMode = "pixel";
  }
  state.sideMeterFloatingWidth = Number.isFinite(Number(settings.sideMeterFloatingWidth)) ? Number(settings.sideMeterFloatingWidth) : state.sideMeterFloatingWidth;
  state.sideMeterFloatingHeight = Number.isFinite(Number(settings.sideMeterFloatingHeight)) ? Number(settings.sideMeterFloatingHeight) : state.sideMeterFloatingHeight;
  state.sideMeterFloatingSlot = settings.sideMeterFloatingSlot === "waterfall" ? "waterfall" : "spectrum";
  state.sideAudioCollapsed = !!settings.sideAudioCollapsed;
  state.sideLinkCollapsed = !!settings.sideLinkCollapsed;
  state.sideTopSoloMode = !!settings.sideTopSoloMode;
  state.sideBottomSoloMode = !!settings.sideBottomSoloMode;
  state.sideLeftTopSoloMode = !!settings.sideLeftTopSoloMode;
  state.sideLeftBottomSoloMode = !!settings.sideLeftBottomSoloMode;
  const legacyTuningStepHz = Number.parseInt(settings.tuningStepHz, 10);
  const storedTuningDragStepHz = Number.parseInt(settings.tuningDragStepHz, 10);
  const storedTuningMouseWheelStepHz = Number.parseInt(settings.tuningMouseWheelStepHz, 10);
  if (Number.isFinite(storedTuningDragStepHz)) state.tuningDragStepHz = normalizeTuningStepHz(storedTuningDragStepHz);
  else if (Number.isFinite(legacyTuningStepHz)) state.tuningDragStepHz = normalizeTuningStepHz(legacyTuningStepHz);
  if (Number.isFinite(storedTuningMouseWheelStepHz)) state.tuningMouseWheelStepHz = normalizeTuningStepHz(storedTuningMouseWheelStepHz);
  else if (Number.isFinite(legacyTuningStepHz)) state.tuningMouseWheelStepHz = normalizeTuningStepHz(legacyTuningStepHz);
  const legacyTuningSnapEnabled = !!settings.tuningSnapEnabled;
  state.tuningSnapDragEnabled = "tuningSnapDragEnabled" in settings ? !!settings.tuningSnapDragEnabled : legacyTuningSnapEnabled;
  state.tuningSnapMouseWheelEnabled = "tuningSnapMouseWheelEnabled" in settings ? !!settings.tuningSnapMouseWheelEnabled : legacyTuningSnapEnabled;
  applySidePaneCollapsedState("meter", state.sideMeterCollapsed);
  applySidePaneCollapsedState("audio", state.sideAudioCollapsed);
  applySidePaneCollapsedState("link", state.sideLinkCollapsed);
  restoreSectionStates(settings);
  enforceSideSoloModes();
  applyAudioProfileControls(true);
  if (settings.__audioStereoMigration !== AUDIO_STEREO_MIGRATION_VERSION) {
    el.audioChannels.value = "1";
  }
  state.sMeterDisplayMode = settings.sMeterDisplayMode === "dbm" ? "dbm" : "sunit";
  state.sMeterSignalSource = normalizeSmeterSignalSource(settings.sMeterSignalSource);
  syncSideMeterSourceButtons();
  const splitPercent = Number.parseFloat(settings.rfSpectrumSplitPercent);
  if (Number.isFinite(splitPercent)) state.rfSpectrumSplitPercent = clamp(splitPercent, 0, 100);
  if (typeof syncViewOptionSliderOutputs === "function") syncViewOptionSliderOutputs();
}
;
"use strict";

const FILTER_PRESET_ACTION_SECONDS = 5;

function getFilterPresetActiveMode() {
  return normalizeFilterPresetMode(state.currentModulation || (el.mode && el.mode.value) || "USB");
}

function ensureFilterPresetState() {
  state.filterPresetsByMode = normalizeFilterPresetModeMap(state.filterPresetsByMode);
}

function getFilterPresetsForMode(mode) {
  ensureFilterPresetState();
  const key = normalizeFilterPresetMode(mode);
  if (!isFilterPresetModeSupported(key)) return [];
  if (!state.filterPresetsByMode[key]) state.filterPresetsByMode[key] = [];
  return state.filterPresetsByMode[key];
}

function setFilterPresetsForMode(mode, presets) {
  ensureFilterPresetState();
  const key = normalizeFilterPresetMode(mode);
  if (!isFilterPresetModeSupported(key)) return;
  state.filterPresetsByMode[key] = normalizeFilterPresetItems(presets, key);
}

function hasCurrentFilterPresetSource() {
  return !!state.connected && !!state.hasFilterBand && Number.isFinite(Number(state.filterLow)) && Number.isFinite(Number(state.filterHigh));
}

function formatFilterPresetRange(low, high) {
  return `${Math.round(low)} to ${Math.round(high)} Hz`;
}

function isFilterPresetActive(preset) {
  return hasCurrentFilterPresetSource() && preset && Math.round(Number(preset.low)) === Math.round(Number(state.filterLow)) && Math.round(Number(preset.high)) === Math.round(Number(state.filterHigh));
}

function getCurrentFilterPresetBandwidth() {
  return Math.abs(Math.round(Number(state.filterHigh)) - Math.round(Number(state.filterLow)));
}

function formatCurrentFilterPresetRange() {
  return `Low ${Math.round(Number(state.filterLow))} Hz  High ${Math.round(Number(state.filterHigh))} Hz  BW ${getCurrentFilterPresetBandwidth()} Hz`;
}


function isFilterSnapEnabled() {
  return !!state.filterSnapEnabled;
}

function getFilterSnapWidthsForMode(mode) {
  const key = normalizeFilterPresetMode(mode || getFilterPresetActiveMode());
  if (!isFilterPresetModeSupported(key)) return [];
  const widths = [];
  const seen = new Set();
  for (const preset of getFilterPresetsForMode(key)) {
    const width = Math.round(getFilterPresetBandwidth(preset));
    if (!Number.isFinite(width) || width <= 0 || seen.has(width)) continue;
    seen.add(width);
    widths.push(width);
  }
  widths.sort((left, right) => right - left);
  return widths;
}

function getNearestFilterSnapWidth(width, mode) {
  if (!isFilterSnapEnabled()) return 0;
  const requestedWidth = Math.max(1, Math.round(Math.abs(Number(width) || 0)));
  const widths = getFilterSnapWidthsForMode(mode);
  if (!widths.length) return 0;
  let bestWidth = widths[0];
  let bestDistance = Math.abs(bestWidth - requestedWidth);
  for (let index = 1; index < widths.length; index++) {
    const candidate = widths[index];
    const distance = Math.abs(candidate - requestedWidth);
    if (distance < bestDistance) {
      bestWidth = candidate;
      bestDistance = distance;
    }
  }
  return bestWidth;
}

function snapFilterBandToPresetWidth(band, changedEdge, mode) {
  if (!band || !isFilterSnapEnabled()) return band;
  const low = Math.round(Number(band.low));
  const high = Math.round(Number(band.high));
  if (!Number.isFinite(low) || !Number.isFinite(high)) return band;
  const width = getNearestFilterSnapWidth(Math.abs(high - low), mode);
  if (!width) return band;
  if (changedEdge === "symmetric") return { low: -Math.floor(width / 2), high: Math.ceil(width / 2) };
  if (changedEdge === "low") return { low: high - width, high };
  if (changedEdge === "high") return { low, high: low + width };
  return band;
}

function handleFilterPresetPopupOutsidePointerDown(event) {
  const popup = document.getElementById("filterPresetEditorPopup");
  if (!popup || popup.hidden) return;
  if (popup.contains(event.target)) return;
  clearFilterPresetEditor();
  refreshFilterPresetControls();
}

document.addEventListener("pointerdown", handleFilterPresetPopupOutsidePointerDown, true);

function getFilterPresetEditorPopup() {
  let popup = document.getElementById("filterPresetEditorPopup");
  if (popup) return popup;
  popup = document.createElement("div");
  popup.id = "filterPresetEditorPopup";
  popup.className = "filter-preset-editor-popup";
  popup.hidden = true;
  popup.addEventListener("keydown", (event) => {
    if (event.key !== "Escape") return;
    clearFilterPresetEditor();
    refreshFilterPresetControls();
  });
  document.body.appendChild(popup);
  return popup;
}

function hideFilterPresetEditorPopup() {
  const popup = document.getElementById("filterPresetEditorPopup");
  if (!popup) return;
  popup.hidden = true;
  popup.replaceChildren();
}

function positionFilterPresetEditorPopup(popup, anchorRect) {
  const popupWidth = popup.offsetWidth || 230;
  const popupHeight = popup.offsetHeight || 150;
  let left = anchorRect ? anchorRect.left : Math.round((window.innerWidth - popupWidth) / 2);
  let top = anchorRect ? anchorRect.bottom + 6 : 72;
  if (anchorRect && top + popupHeight > window.innerHeight - 8) top = anchorRect.top - popupHeight - 6;
  left = Math.max(8, Math.min(left, Math.max(8, window.innerWidth - popupWidth - 8)));
  top = Math.max(8, Math.min(top, Math.max(8, window.innerHeight - popupHeight - 8)));
  popup.style.left = `${Math.round(left)}px`;
  popup.style.top = `${Math.round(top)}px`;
}

function showFilterPresetEditorPopup(anchorRect) {
  const popup = getFilterPresetEditorPopup();
  popup.replaceChildren(makeFilterPresetEditor());
  popup.hidden = false;
  requestAnimationFrame(() => positionFilterPresetEditorPopup(popup, anchorRect));
}

function clearFilterPresetEditor() {
  state.filterPresetEditMode = "";
  state.filterPresetEditId = "";
  state.filterPresetEditIsNew = false;
  state.filterPresetEditName = "";
  state.filterPresetEditLow = 0;
  state.filterPresetEditHigh = 0;
  hideFilterPresetEditorPopup();
}

function stopFilterPresetAction(refresh) {
  if (state.filterPresetActionTimer) clearInterval(state.filterPresetActionTimer);
  state.filterPresetActionTimer = 0;
  state.filterPresetActionMode = "";
  state.filterPresetActionRemaining = 0;
  if (refresh) refreshFilterPresetControls();
}

function armFilterPresetAction(actionMode) {
  const mode = getFilterPresetActiveMode();
  if (!isFilterPresetModeSupported(mode)) return;
  if (state.filterPresetActionMode === actionMode) {
    stopFilterPresetAction(true);
    return;
  }
  stopFilterPresetAction(false);
  clearFilterPresetEditor();
  state.filterPresetActionMode = actionMode;
  state.filterPresetActionRemaining = FILTER_PRESET_ACTION_SECONDS;
  state.filterPresetActionTimer = setInterval(() => {
    state.filterPresetActionRemaining--;
    if (state.filterPresetActionRemaining <= 0) stopFilterPresetAction(true);
    else updateFilterPresetActionCountdown();
  }, 1000);
  refreshFilterPresetControls();
}

function updateFilterPresetActionCountdown() {
  if (!el.filterPresetRows) return;
  const countNodes = el.filterPresetRows.querySelectorAll(".filter-preset-action-count");
  for (const countNode of countNodes) countNode.textContent = String(state.filterPresetActionRemaining);
}

function beginAddCurrentFilterPreset(anchorRect) {
  const mode = getFilterPresetActiveMode();
  if (!isFilterPresetModeSupported(mode) || !hasCurrentFilterPresetSource()) return;
  stopFilterPresetAction(false);
  state.filterPresetEditMode = mode;
  state.filterPresetEditId = makeFilterPresetId(mode);
  state.filterPresetEditIsNew = true;
  state.filterPresetEditLow = Math.round(Number(state.filterLow) || 0);
  state.filterPresetEditHigh = Math.round(Number(state.filterHigh) || 0);
  state.filterPresetEditName = formatFilterPresetDefaultName(state.filterPresetEditLow, state.filterPresetEditHigh);
  refreshFilterPresetControls();
  showFilterPresetEditorPopup(anchorRect);
}

function beginEditFilterPreset(mode, presetId, anchorRect) {
  const key = normalizeFilterPresetMode(mode);
  if (!isFilterPresetModeSupported(key)) return;
  const preset = getFilterPresetsForMode(key).find((item) => item.id === presetId);
  if (!preset) return;
  state.filterPresetEditMode = key;
  state.filterPresetEditId = preset.id;
  state.filterPresetEditIsNew = false;
  state.filterPresetEditName = preset.name;
  state.filterPresetEditLow = preset.low;
  state.filterPresetEditHigh = preset.high;
  refreshFilterPresetControls();
  showFilterPresetEditorPopup(anchorRect);
}

function saveFilterPresetEdit(nameInput, lowInput, highInput) {
  const mode = normalizeFilterPresetMode(state.filterPresetEditMode || getFilterPresetActiveMode());
  if (!isFilterPresetModeSupported(mode)) return;
  const presets = getFilterPresetsForMode(mode).slice();
  const existingIndex = presets.findIndex((item) => item.id === state.filterPresetEditId);
  const existingPreset = existingIndex >= 0 ? presets[existingIndex] : null;
  const preset = normalizeFilterPresetItem({
    id: state.filterPresetEditId || makeFilterPresetId(mode),
    name: String(nameInput && nameInput.value || "").trim(),
    low: Number.parseInt(lowInput && lowInput.value, 10),
    high: Number.parseInt(highInput && highInput.value, 10),
    isDefault: !state.filterPresetEditIsNew && (!!(existingPreset && existingPreset.isDefault) || isDefaultFilterPresetId(mode, state.filterPresetEditId))
  }, mode);
  if (existingIndex >= 0) presets[existingIndex] = preset;
  else presets.push(preset);
  setFilterPresetsForMode(mode, presets);
  clearFilterPresetEditor();
  persistSettings();
  refreshFilterPresetControls();
}

function deleteFilterPreset(mode, presetId) {
  const key = normalizeFilterPresetMode(mode);
  if (!isFilterPresetModeSupported(key)) return;
  setFilterPresetsForMode(key, getFilterPresetsForMode(key).filter((item) => item.id !== presetId));
  if (state.filterPresetEditMode === key && state.filterPresetEditId === presetId) clearFilterPresetEditor();
  persistSettings();
  refreshFilterPresetControls();
}

function resetDefaultFilterPresets(mode) {
  const key = normalizeFilterPresetMode(mode);
  if (!isFilterPresetModeSupported(key)) return;
  const defaults = getDefaultFilterPresetsForMode(key);
  const presets = getFilterPresetsForMode(key).filter((item) => !item.isDefault && !isDefaultFilterPresetId(key, item.id));
  for (const preset of defaults) presets.push(cloneFilterPresetItem(preset));
  setFilterPresetsForMode(key, presets);
  persistSettings();
  refreshFilterPresetControls();
}

function restoreDefaultFilterPresets(mode) {
  const key = normalizeFilterPresetMode(mode);
  if (!isFilterPresetModeSupported(key)) return;
  if (typeof showYesNoPrompt === "function") {
    showYesNoPrompt(`Reset standard ${key} filters to default?`, () => resetDefaultFilterPresets(key));
    return;
  }
  resetDefaultFilterPresets(key);
}

function applyFilterPreset(mode, presetId) {
  const key = normalizeFilterPresetMode(mode);
  if (!isFilterPresetModeSupported(key)) return;
  const preset = getFilterPresetsForMode(key).find((item) => item.id === presetId);
  if (!preset) return;
  sendFilterBand(preset.low, preset.high, true);
  refreshFilterPresetControls();
}

function handleFilterPresetButtonClick(mode, presetId, sourceNode) {
  const actionMode = state.filterPresetActionMode;
  const anchorRect = sourceNode && sourceNode.getBoundingClientRect ? sourceNode.getBoundingClientRect() : null;
  if (actionMode === "edit") {
    stopFilterPresetAction(false);
    beginEditFilterPreset(mode, presetId, anchorRect);
    return;
  }
  if (actionMode === "delete") {
    stopFilterPresetAction(false);
    deleteFilterPreset(mode, presetId);
    return;
  }
  applyFilterPreset(mode, presetId);
}

function makeFilterPresetButton(mode, preset) {
  const cell = document.createElement("div");
  cell.className = "filter-preset-cell";
  const button = document.createElement("button");
  button.type = "button";
  button.className = "filter-preset-button";
  button.dataset.filterPresetControl = "1";
  button.dataset.filterPresetMode = normalizeFilterPresetMode(mode);
  button.dataset.filterPresetId = preset.id;
  button.textContent = preset.name;
  button.title = `${normalizeFilterPresetMode(mode)} ${preset.name}: ${formatFilterPresetRange(preset.low, preset.high)}`;
  button.disabled = typeof canUsePermission === "function" && !canUsePermission("change_rx_filter");
  if (isFilterPresetActive(preset)) button.classList.add("active");
  if (state.filterPresetActionMode) {
    button.classList.add("action-pending");
    if (state.filterPresetActionMode === "delete") button.classList.add("delete-pending");
  }
  button.addEventListener("click", (event) => {
    event.preventDefault();
    event.stopPropagation();
    handleFilterPresetButtonClick(button.dataset.filterPresetMode, button.dataset.filterPresetId, button);
  });
  cell.appendChild(button);
  return cell;
}

function makeFilterPresetEditor() {
  const editor = document.createElement("div");
  editor.className = "filter-preset-editor";
  const nameField = document.createElement("div");
  nameField.className = "field";
  const nameLabel = document.createElement("label");
  nameLabel.textContent = "Name";
  const nameInput = document.createElement("input");
  nameInput.type = "text";
  nameInput.maxLength = FILTER_PRESET_NAME_MAX_LENGTH;
  nameInput.value = normalizeFilterPresetName(state.filterPresetEditName || "", state.filterPresetEditLow, state.filterPresetEditHigh);
  nameInput.dataset.noPersist = "1";
  nameField.append(nameLabel, nameInput);
  const lowField = document.createElement("div");
  lowField.className = "field";
  const lowLabel = document.createElement("label");
  lowLabel.textContent = "Low";
  const lowInput = document.createElement("input");
  lowInput.type = "number";
  lowInput.step = "1";
  lowInput.min = String(FILTER_PRESET_MIN_HZ);
  lowInput.max = String(FILTER_PRESET_MAX_HZ);
  lowInput.value = String(clampFilterPresetHz(state.filterPresetEditLow));
  lowInput.dataset.noPersist = "1";
  lowField.append(lowLabel, lowInput);
  const highField = document.createElement("div");
  highField.className = "field";
  const highLabel = document.createElement("label");
  highLabel.textContent = "High";
  const highInput = document.createElement("input");
  highInput.type = "number";
  highInput.step = "1";
  highInput.min = String(FILTER_PRESET_MIN_HZ);
  highInput.max = String(FILTER_PRESET_MAX_HZ);
  highInput.value = String(clampFilterPresetHz(state.filterPresetEditHigh));
  highInput.dataset.noPersist = "1";
  highField.append(highLabel, highInput);
  const actions = document.createElement("div");
  actions.className = "filter-preset-editor-actions";
  const saveButton = document.createElement("button");
  saveButton.type = "button";
  saveButton.className = "primary";
  saveButton.textContent = "Save";
  saveButton.addEventListener("click", () => saveFilterPresetEdit(nameInput, lowInput, highInput));
  const cancelButton = document.createElement("button");
  cancelButton.type = "button";
  cancelButton.textContent = "Cancel";
  cancelButton.addEventListener("click", () => {
    clearFilterPresetEditor();
    refreshFilterPresetControls();
  });
  actions.append(saveButton, cancelButton);
  editor.append(nameField, lowField, highField, actions);
  requestAnimationFrame(() => nameInput.focus());
  return editor;
}

function makeFilterPresetIcon(src, alt) {
  const icon = document.createElement("img");
  icon.src = src;
  icon.alt = alt;
  icon.width = 32;
  icon.height = 32;
  icon.draggable = false;
  return icon;
}


function makeFilterSnapControl(disabled) {
  const label = document.createElement("label");
  label.className = "filter-snap-control";
  const checkbox = document.createElement("input");
  checkbox.type = "checkbox";
  checkbox.checked = !!state.filterSnapEnabled;
  checkbox.disabled = !!disabled;
  checkbox.dataset.filterPresetControl = "1";
  checkbox.dataset.noPersist = "1";
  checkbox.addEventListener("change", () => {
    state.filterSnapEnabled = !!checkbox.checked;
    persistSettings();
  });
  const text = document.createElement("span");
  text.textContent = "Filter snap";
  label.append(checkbox, text);
  return label;
}

function makeFilterPresetActionButton(text, actionMode, iconSrc, disabled) {
  const button = document.createElement("button");
  button.type = "button";
  button.dataset.filterPresetControl = "1";
  button.className = "filter-preset-icon-action";
  button.title = text;
  button.setAttribute("aria-label", text);
  button.appendChild(makeFilterPresetIcon(iconSrc, text));
  if (state.filterPresetActionMode === actionMode) {
    const count = document.createElement("span");
    count.className = "filter-preset-action-count";
    count.textContent = String(state.filterPresetActionRemaining);
    button.appendChild(count);
  }
  button.classList.toggle("active", state.filterPresetActionMode === actionMode);
  button.classList.toggle("delete-active", state.filterPresetActionMode === "delete" && actionMode === "delete");
  button.disabled = !!disabled;
  button.addEventListener("click", () => armFilterPresetAction(actionMode));
  return button;
}

function refreshFilterPresetControls() {
  if (!el.filterPresetRows) return;
  ensureFilterPresetState();
  const mode = getFilterPresetActiveMode();
  const modeSupported = isFilterPresetModeSupported(mode);
  const hasCurrent = hasCurrentFilterPresetSource();
  const canChangeFilter = typeof canUsePermission !== "function" || canUsePermission("change_rx_filter");
  const presets = getFilterPresetsForMode(mode);
  if (el.filterPresetModeText) el.filterPresetModeText.textContent = mode;
  if (!modeSupported && state.filterPresetActionMode) stopFilterPresetAction(false);
  if (state.filterPresetEditMode && state.filterPresetEditMode !== mode) clearFilterPresetEditor();
  el.filterPresetRows.replaceChildren();
  if (modeSupported && hasCurrent) {
    const current = document.createElement("div");
    current.className = "filter-preset-current";
    current.textContent = formatCurrentFilterPresetRange();
    el.filterPresetRows.appendChild(current);
  }
  const grid = document.createElement("div");
  grid.className = "filter-preset-grid";
  for (const preset of presets) grid.appendChild(makeFilterPresetButton(mode, preset));
  if (!presets.length) {
    const empty = document.createElement("div");
    empty.className = "filter-preset-empty";
    empty.textContent = "No filters for this mode";
    grid.appendChild(empty);
  }
  el.filterPresetRows.appendChild(grid);
  const actions = document.createElement("div");
  actions.className = "filter-preset-actions";
  const snapControl = makeFilterSnapControl(!modeSupported || !presets.length || !canChangeFilter);
  const editButton = makeFilterPresetActionButton("Edit", "edit", "edit-32.png", !modeSupported || !presets.length || !canChangeFilter);
  const deleteButton = makeFilterPresetActionButton("Del", "delete", "delete-32.png", !modeSupported || !presets.length || !canChangeFilter);
  const addButton = document.createElement("button");
  addButton.type = "button";
  addButton.dataset.filterPresetControl = "1";
  addButton.className = "filter-preset-icon-action";
  addButton.title = "Add";
  addButton.setAttribute("aria-label", "Add");
  addButton.appendChild(makeFilterPresetIcon("add-32.png", "Add"));
  addButton.disabled = !modeSupported || !hasCurrent || !canChangeFilter;
  addButton.addEventListener("click", () => beginAddCurrentFilterPreset(addButton.getBoundingClientRect()));
  const defaultsButton = document.createElement("button");
  defaultsButton.type = "button";
  defaultsButton.dataset.filterPresetControl = "1";
  defaultsButton.textContent = "DEF";
  defaultsButton.disabled = !modeSupported;
  defaultsButton.addEventListener("click", () => restoreDefaultFilterPresets(mode));
  actions.append(snapControl, editButton, deleteButton, addButton, defaultsButton);
  el.filterPresetRows.appendChild(actions);
}

function buildFilterPresetControls() {
  ensureFilterPresetState();
  clearFilterPresetEditor();
  stopFilterPresetAction(false);
  refreshFilterPresetControls();
}
;
"use strict";

function percentControlValue(node, fallback) {
  if (!node) return fallback;
  const value = Number.parseFloat(node.value);
  return Number.isFinite(value) ? clamp(value, 0, 100) : fallback;
}

function normaliseBrowserMuteValue(node) {
  if (!node) return false;
  const muted = node.value === "1" || node.value === "true";
  node.value = muted ? "1" : "0";
  return muted;
}

function getBrowserSpeakerMuted() {
  return normaliseBrowserMuteValue(el.browserSpeakerMuted);
}

function getBrowserMicMuted() {
  return normaliseBrowserMuteValue(el.browserMicMuted);
}

function browserOutputGain() {
  if (getBrowserSpeakerMuted()) return 0;
  return percentControlValue(el.browserVolume, 100) / 100;
}

function browserMicGain() {
  if (!canUseTxAudio() || getBrowserMicMuted()) return 0;
  return percentControlValue(el.browserMicLevel, 100) / 100;
}

function scaleBrowserSamples(samples, gain) {
  if (!samples || samples.length === 0) return samples;
  const safeGain = Number.isFinite(gain) ? clamp(gain, 0, 1) : 1;
  if (safeGain >= 0.999) return samples;
  const output = new Float32Array(samples.length);
  for (let index = 0; index < samples.length; index++) output[index] = (samples[index] || 0) * safeGain;
  return output;
}

function updateBrowserAudioImage(button, image, fallback, source, fallbackText) {
  if (!button || !image || !fallback) return;
  fallback.textContent = fallbackText;
  if (image.dataset.browserSource === source) return;
  image.dataset.browserSource = source;
  image.classList.remove("loaded");
  button.classList.remove("image-loaded");
  button.classList.add("image-loading");
  image.src = source;
}

function updateBrowserAudioControls() {
  const speakerMuted = getBrowserSpeakerMuted();
  const micMuted = getBrowserMicMuted();
  const micVisible = canUseTxAudio();
  [el.browserMicMuted, el.browserMicButton, el.browserMicLevel].forEach((node) => {
    if (node) node.hidden = !micVisible;
  });
  [el.browserMicButton, el.browserMicLevel].forEach((node) => {
    if (node) node.disabled = !micVisible;
  });
  if (el.browserSpeakerButton) {
    el.browserSpeakerButton.classList.toggle("muted", speakerMuted);
    el.browserSpeakerButton.setAttribute("aria-pressed", boolText(speakerMuted));
    el.browserSpeakerButton.title = speakerMuted ? "Unmute browser audio" : "Mute browser audio";
  }
  if (el.browserMicButton) {
    el.browserMicButton.classList.toggle("muted", micMuted);
    el.browserMicButton.setAttribute("aria-pressed", boolText(micMuted));
    el.browserMicButton.title = micMuted ? "Unmute browser mic" : "Mute browser mic";
  }
  updateBrowserAudioImage(el.browserSpeakerButton, el.browserSpeakerIcon, el.browserSpeakerFallback, speakerMuted ? "speaker-mute-32.png" : "speaker-32.png", speakerMuted ? "MUT" : "VOL");
  updateBrowserAudioImage(el.browserMicButton, el.browserMicIcon, el.browserMicFallback, micMuted ? "mic-off-32.png" : "mic-on-32.png", micMuted ? "MMUT" : "MIC");
}

function setBrowserSpeakerMuted(muted, shouldPersist = true) {
  if (!el.browserSpeakerMuted) return;
  el.browserSpeakerMuted.value = muted ? "1" : "0";
  updateBrowserAudioControls();
  if (shouldPersist) persistSettings();
}

function setBrowserMicMuted(muted, shouldPersist = true) {
  if (!el.browserMicMuted || !canUseTxAudio()) return;
  el.browserMicMuted.value = muted ? "1" : "0";
  updateBrowserTxControls(); // MW0LGE(ai)
  updateBrowserAudioControls();
  if (shouldPersist) persistSettings();
}

function setupBrowserAudioImage(button, image) {
  if (!button || !image) return;
  image.addEventListener("load", () => {
    image.classList.add("loaded");
    button.classList.add("image-loaded");
    button.classList.remove("image-loading");
  });
  image.addEventListener("error", () => {
    image.classList.remove("loaded");
    button.classList.remove("image-loaded");
    button.classList.remove("image-loading");
  });
}

function setupBrowserAudioControls() {
  if (el.browserVolume) el.browserVolume.value = String(Math.round(percentControlValue(el.browserVolume, 100)));
  if (el.browserMicLevel) el.browserMicLevel.value = String(Math.round(percentControlValue(el.browserMicLevel, 100)));
  bindRangeSliderVisual(el.browserVolume);
  bindRangeSliderVisual(el.browserMicLevel);
  normaliseBrowserMuteValue(el.browserSpeakerMuted);
  normaliseBrowserMuteValue(el.browserMicMuted);
  setupBrowserAudioImage(el.browserSpeakerButton, el.browserSpeakerIcon);
  setupBrowserAudioImage(el.browserMicButton, el.browserMicIcon);
  if (el.browserSpeakerButton) el.browserSpeakerButton.addEventListener("click", () => setBrowserSpeakerMuted(!getBrowserSpeakerMuted(), true));
  if (el.browserMicButton) el.browserMicButton.addEventListener("click", () => setBrowserMicMuted(!getBrowserMicMuted(), true));
  if (el.browserVolume) {
    el.browserVolume.addEventListener("input", () => setBrowserSpeakerMuted(false, false));
    el.browserVolume.addEventListener("change", () => {
      setBrowserSpeakerMuted(false, false);
      persistSettings();
    });
  }
  if (el.browserMicLevel) {
    el.browserMicLevel.addEventListener("input", () => setBrowserMicMuted(false, false));
    el.browserMicLevel.addEventListener("change", () => {
      setBrowserMicMuted(false, false);
      persistSettings();
    });
  }
  updateBrowserAudioControls();
}
;
"use strict";

let confirmPromptElements = null;
let confirmPromptPreviousFocus = null;
let confirmPromptYesCallback = null;
let confirmPromptNoCallback = null;

function getConfirmPromptElements() {
  if (confirmPromptElements) return confirmPromptElements;
  const modal = document.createElement("div");
  modal.id = "confirmPromptModal";
  modal.className = "confirm-prompt-modal";
  modal.hidden = true;
  modal.setAttribute("role", "dialog");
  modal.setAttribute("aria-modal", "true");
  modal.setAttribute("aria-labelledby", "confirmPromptTitle");
  modal.setAttribute("aria-describedby", "confirmPromptMessage");
  const card = document.createElement("div");
  card.className = "confirm-prompt-card";
  card.tabIndex = -1;
  const main = document.createElement("div");
  main.className = "confirm-prompt-main";
  const icon = document.createElement("img");
  icon.className = "confirm-prompt-icon";
  icon.src = "question.png";
  icon.alt = "";
  icon.setAttribute("aria-hidden", "true");
  icon.addEventListener("error", () => {
    icon.hidden = true;
  });
  const textWrap = document.createElement("div");
  const title = document.createElement("h2");
  title.id = "confirmPromptTitle";
  title.className = "confirm-prompt-title";
  title.textContent = "Confirm action";
  const message = document.createElement("p");
  message.id = "confirmPromptMessage";
  message.className = "confirm-prompt-message";
  textWrap.appendChild(title);
  textWrap.appendChild(message);
  main.appendChild(icon);
  main.appendChild(textWrap);
  const actions = document.createElement("div");
  actions.className = "confirm-prompt-actions";
  const yesButton = document.createElement("button");
  yesButton.type = "button";
  yesButton.className = "confirm-prompt-yes";
  yesButton.textContent = "Yes";
  const noButton = document.createElement("button");
  noButton.type = "button";
  noButton.className = "confirm-prompt-no";
  noButton.textContent = "No";
  actions.appendChild(yesButton);
  actions.appendChild(noButton);
  card.appendChild(main);
  card.appendChild(actions);
  modal.appendChild(card);
  document.body.appendChild(modal);
  yesButton.addEventListener("click", () => closeConfirmPrompt(true));
  noButton.addEventListener("click", () => closeConfirmPrompt(false));
  modal.addEventListener("pointerdown", (event) => {
    if (card.contains(event.target)) return;
    event.preventDefault();
    event.stopPropagation();
    noButton.focus();
  });
  confirmPromptElements = { modal, card, title, message, yesButton, noButton };
  return confirmPromptElements;
}

function handleConfirmPromptDocumentPointer(event) {
  const refs = getConfirmPromptElements();
  if (refs.modal.hidden || refs.modal.contains(event.target)) return;
  event.preventDefault();
  event.stopPropagation();
}

function handleConfirmPromptKeydown(event) {
  const refs = getConfirmPromptElements();
  if (refs.modal.hidden) return;
  if (event.key === "Escape") {
    event.preventDefault();
    closeConfirmPrompt(false);
    return;
  }
  if (event.key !== "Tab") return;
  const focusable = [refs.yesButton, refs.noButton];
  const index = focusable.indexOf(document.activeElement);
  if (event.shiftKey && index <= 0) {
    event.preventDefault();
    focusable[focusable.length - 1].focus();
  } else if (!event.shiftKey && index === focusable.length - 1) {
    event.preventDefault();
    focusable[0].focus();
  }
}

function closeConfirmPrompt(confirmed) {
  const refs = getConfirmPromptElements();
  const callback = confirmed ? confirmPromptYesCallback : confirmPromptNoCallback;
  refs.modal.hidden = true;
  document.body.classList.remove("confirm-prompt-open");
  document.removeEventListener("keydown", handleConfirmPromptKeydown, true);
  document.removeEventListener("pointerdown", handleConfirmPromptDocumentPointer, true);
  confirmPromptYesCallback = null;
  confirmPromptNoCallback = null;
  if (confirmPromptPreviousFocus && typeof confirmPromptPreviousFocus.focus === "function") {
    confirmPromptPreviousFocus.focus();
  }
  confirmPromptPreviousFocus = null;
  if (typeof callback === "function") callback();
}

function showYesNoPrompt(message, yesCallback, noCallback) {
  const refs = getConfirmPromptElements();
  confirmPromptPreviousFocus = document.activeElement;
  confirmPromptYesCallback = yesCallback;
  confirmPromptNoCallback = noCallback;
  refs.message.textContent = message;
  refs.modal.hidden = false;
  document.body.classList.add("confirm-prompt-open");
  document.addEventListener("keydown", handleConfirmPromptKeydown, true);
  document.addEventListener("pointerdown", handleConfirmPromptDocumentPointer, true);
  refs.yesButton.focus();
}
;
"use strict";

function getSelectedBandplanRegion() {
  if (el.bandplanRegion && el.bandplanRegion.value) return el.bandplanRegion.value;
  return BANDPLAN_DEFAULT_REGION;
}

function getBandplanDefaults(region) {
  const selectedRegion = region || getSelectedBandplanRegion();
  return BANDPLAN_DEFAULTS[selectedRegion] || BANDPLAN_DEFAULTS[BANDPLAN_DEFAULT_REGION];
}

function getBandplanDefault(key) {
  return getBandplanDefaults().find((band) => band.key === key) || null;
}

function bandInputId(key, side) {
  return `bandplan_${key}_${side}`;
}

function getBandplanInput(key, side) {
  return $(bandInputId(key, side));
}

function getBandDefaultDbm(band, side, fallback) {
  const value = Number(band && band[side]);
  return Number.isFinite(value) ? value : fallback;
}

function isCatchAllBand(band) {
  return !!(band && (band.catchAll || String(band.key || "").toUpperCase() === "GEN"));
}

function getConfiguredBandDbmRange(key, band, bank) {
  const fallbackMin = bank === "tx" ? DEFAULT_TX_DISPLAY_MIN_DBM : DEFAULT_DISPLAY_MIN_DBM;
  const fallbackMax = bank === "tx" ? DEFAULT_TX_DISPLAY_MAX_DBM : DEFAULT_DISPLAY_MAX_DBM;
  const minDefault = getBandDefaultDbm(band, `${bank}MinDbm`, getBandDefaultDbm(band, "minDbm", fallbackMin));
  const maxDefault = getBandDefaultDbm(band, `${bank}MaxDbm`, getBandDefaultDbm(band, "maxDbm", fallbackMax));
  return normalizeDisplayDbmRange(floatValue(getBandplanInput(key, `${bank}MinDbm`), minDefault), floatValue(getBandplanInput(key, `${bank}MaxDbm`), maxDefault));
}

function getConfiguredBandWaterfallOffsets(key, bank) {
  const lowInput = getBandplanInput(key, `${bank}WaterfallLowOffset`);
  const highInput = getBandplanInput(key, `${bank}WaterfallHighOffset`);
  return {
    lowOffset: clamp(lowInput ? floatValue(lowInput, 0) : 0, WATERFALL_OFFSET_MIN_DB, WATERFALL_OFFSET_MAX_DB),
    highOffset: clamp(highInput ? floatValue(highInput, 0) : 0, WATERFALL_OFFSET_MIN_DB, WATERFALL_OFFSET_MAX_DB)
  };
}

function getConfiguredBand(key) {
  const band = getBandplanDefault(key);
  if (!band) return null;
  const rxDbmRange = getConfiguredBandDbmRange(key, band, "rx");
  const txDbmRange = getConfiguredBandDbmRange(key, band, "tx");
  const rxWaterfallOffsets = getConfiguredBandWaterfallOffsets(key, "rx");
  const txWaterfallOffsets = getConfiguredBandWaterfallOffsets(key, "tx");
  if (isCatchAllBand(band)) {
    return {
      key: band.key,
      group: band.group || "",
      buttonLabel: band.buttonLabel,
      displayLabel: band.displayLabel,
      lowHz: 0,
      highHz: 0,
      centerHz: 0,
      catchAll: true,
      minDbm: rxDbmRange.minDb,
      maxDbm: rxDbmRange.maxDb,
      rxMinDbm: rxDbmRange.minDb,
      rxMaxDbm: rxDbmRange.maxDb,
      txMinDbm: txDbmRange.minDb,
      txMaxDbm: txDbmRange.maxDb,
      rxWaterfallLowOffset: rxWaterfallOffsets.lowOffset,
      rxWaterfallHighOffset: rxWaterfallOffsets.highOffset,
      txWaterfallLowOffset: txWaterfallOffsets.lowOffset,
      txWaterfallHighOffset: txWaterfallOffsets.highOffset
    };
  }
  const lowInput = getBandplanInput(key, "low");
  const highInput = getBandplanInput(key, "high");
  let lowHz = intValue(lowInput, band.lowHz);
  let highHz = intValue(highInput, band.highHz);
  if (highHz < lowHz) {
    const swap = lowHz;
    lowHz = highHz;
    highHz = swap;
  }
  return {
    key: band.key,
    group: band.group || "",
    buttonLabel: band.buttonLabel,
    displayLabel: band.displayLabel,
    lowHz,
    highHz,
    centerHz: Math.round((lowHz + highHz) / 2),
    catchAll: false,
    minDbm: rxDbmRange.minDb,
    maxDbm: rxDbmRange.maxDb,
    rxMinDbm: rxDbmRange.minDb,
    rxMaxDbm: rxDbmRange.maxDb,
    txMinDbm: txDbmRange.minDb,
    txMaxDbm: txDbmRange.maxDb,
    rxWaterfallLowOffset: rxWaterfallOffsets.lowOffset,
    rxWaterfallHighOffset: rxWaterfallOffsets.highOffset,
    txWaterfallLowOffset: txWaterfallOffsets.lowOffset,
    txWaterfallHighOffset: txWaterfallOffsets.highOffset
  };
}

function getConfiguredBands() {
  return getBandplanDefaults().map((band) => getConfiguredBand(band.key)).filter(Boolean);
}

function getBandForFrequency(frequencyHz) {
  const frequency = Math.round(Number(frequencyHz) || 0);
  const bands = getConfiguredBands();
  for (const band of bands) {
    if (isCatchAllBand(band)) continue;
    if (frequency > 0 && frequency >= band.lowHz && frequency <= band.highHz) return band;
  }
  return bands.find((band) => isCatchAllBand(band)) || null;
}

function getOverlayBandFrequencyHz(channelIndex) {
  const index = Number.isFinite(channelIndex) ? channelIndex : channel();
  if (index === channel()) return getRxRfTunedFrequencyHz();
  if (index >= 0 && index < state.vfoByChannel.length && state.hasVfoByChannel[index]) return state.vfoByChannel[index];
  return 0;
}

function createBandplanNumberField(band, side, labelText, value, min, step, max = null) {
  const field = document.createElement("div");
  field.className = "field";
  const label = document.createElement("label");
  label.setAttribute("for", bandInputId(band.key, side));
  label.textContent = labelText;
  const input = document.createElement("input");
  input.id = bandInputId(band.key, side);
  input.type = "number";
  input.value = String(value);
  input.min = String(min);
  if (max !== null) input.max = String(max);
  input.step = String(step);
  input.inputMode = side === "low" || side === "high" ? "numeric" : "decimal";
  field.appendChild(label);
  field.appendChild(input);
  return { field, input };
}

function createBandplanCheckboxField(band, side, labelText, checked) {
  const label = document.createElement("label");
  label.className = "check-row";
  const input = document.createElement("input");
  input.id = bandInputId(band.key, side);
  input.type = "checkbox";
  input.checked = !!checked;
  input.dataset.viewOptionControl = "1";
  const text = document.createElement("span");
  text.textContent = labelText;
  label.appendChild(input);
  label.appendChild(text);
  return { field: label, input };
}

function formatViewOptionOffset(value) {
  const rounded = Math.round(Number(value) || 0);
  return `${rounded > 0 ? "+" : ""}${rounded} dB`;
}

function createBandplanRangeField(band, side, labelText, value, min, max, step) {
  const field = document.createElement("div");
  field.className = "field view-options-slider-field";
  const label = document.createElement("label");
  label.setAttribute("for", bandInputId(band.key, side));
  const labelSpan = document.createElement("span");
  labelSpan.textContent = labelText;
  const output = document.createElement("output");
  output.id = `${bandInputId(band.key, side)}_value`;
  output.textContent = formatViewOptionOffset(value);
  const input = document.createElement("input");
  input.id = bandInputId(band.key, side);
  input.type = "range";
  input.value = String(value);
  input.min = String(min);
  input.max = String(max);
  input.step = String(step);
  input.dataset.viewOptionControl = "1";
  bindRangeSliderVisual(input);
  input.addEventListener("input", () => {
    output.textContent = formatViewOptionOffset(input.value);
    refreshViewOptionsWaterfallOffsetChange(false);
  });
  input.addEventListener("change", () => {
    output.textContent = formatViewOptionOffset(input.value);
    refreshViewOptionsWaterfallOffsetChange(true);
  });
  label.appendChild(labelSpan);
  label.appendChild(output);
  field.appendChild(label);
  field.appendChild(input);
  return { field, input, output };
}

function refreshBandplanAfterConfigChange() {
  syncViewOptionSliderOutputs();
  persistSettings();
  updateBandButtons();
  state.overlayStateKey = "";
  state.overlayStateKeyB = "";
  state.overlayBandOptionsKey = "";
  state.overlayBandOptionsKeyB = "";
  state.activeBandDbmKey = "";
  applyDbmRangeForActiveBand(true);
  scheduleRender();
}

function markViewOptionControls(fields) {
  fields.forEach((field) => {
    if (field && field.input) field.input.dataset.viewOptionControl = "1";
  });
}

function syncViewOptionSliderOutputs() {
  if (!el.viewOptionsRows) return;
  el.viewOptionsRows.querySelectorAll("input[type='range'][data-view-option-control='1']").forEach((input) => {
    const output = $(`${input.id}_value`);
    if (output) output.textContent = formatViewOptionOffset(input.value);
    updateRangeSliderVisual(input);
  });
}

function refreshViewOptionsWaterfallOffsetChange(shouldPersist) {
  syncViewOptionSliderOutputs();
  if (shouldPersist) persistSettings();
  scheduleRender(RENDER_DIRTY_RF);
}

function getActiveWaterfallOffsets(bank = getActiveDisplayDbmBank()) {
  const safeBank = bank === "tx" ? "tx" : "rx";
  const band = getBandForFrequency(getActiveBandFrequencyHz(safeBank));
  if (!band) return { lowOffset: 0, highOffset: 0 };
  return {
    lowOffset: clamp(Number(band[`${safeBank}WaterfallLowOffset`]) || 0, WATERFALL_OFFSET_MIN_DB, WATERFALL_OFFSET_MAX_DB),
    highOffset: clamp(Number(band[`${safeBank}WaterfallHighOffset`]) || 0, WATERFALL_OFFSET_MIN_DB, WATERFALL_OFFSET_MAX_DB)
  };
}

function applyNoiseFloorFollowIfNeeded(noiseFloorDbm) {
  if (!canUsePermission("change_display") || !Number.isFinite(noiseFloorDbm) || getActiveDisplayDbmBank() !== "rx") return false;
  const band = getBandForFrequency(getActiveBandFrequencyHz("rx"));
  if (!band) return false;
  const followInput = getBandplanInput(band.key, "rxFollowNoiseFloor");
  if (!followInput || !followInput.checked) return false;
  const minInput = getBandplanInput(band.key, "rxMinDbm");
  const maxInput = getBandplanInput(band.key, "rxMaxDbm");
  if (!minInput || !maxInput) return false;
  const offsetInput = getBandplanInput(band.key, "rxNoiseFloorOffset");
  const maintainInput = getBandplanInput(band.key, "rxFollowNoiseFloorMaintainDelta");
  const offset = clamp(offsetInput ? floatValue(offsetInput, 0) : 0, -24, 24);
  if (offsetInput && String(offsetInput.value) !== String(offset)) offsetInput.value = String(offset);
  const currentMin = floatValue(minInput, band.rxMinDbm);
  const currentMax = floatValue(maxInput, band.rxMaxDbm);
  const targetMin = noiseFloorDbm - offset;
  const targetMax = maintainInput && maintainInput.checked ? currentMax + (targetMin - currentMin) : currentMax;
  const normalized = normalizeDisplayDbmRange(targetMin, targetMax);
  if (Math.abs(normalized.minDb - currentMin) < 0.001 && Math.abs(normalized.maxDb - currentMax) < 0.001) return false;
  minInput.value = normalized.minDb.toFixed(1);
  maxInput.value = normalized.maxDb.toFixed(1);
  sendDisplayDbmRange(normalized.minDb, normalized.maxDb, true);
  return true;
}

function refreshNoiseFloorFollowOptionChange() {
  persistSettings();
  if (state.hasNoiseFloorDbm) applyNoiseFloorFollowIfNeeded(state.noiseFloorDbm);
  scheduleRender(RENDER_DIRTY_RF);
}

function copyViewOptionInputValue(sourceKey, targetKey, side) {
  const sourceInput = getBandplanInput(sourceKey, side);
  const targetInput = getBandplanInput(targetKey, side);
  if (!sourceInput || !targetInput) return;
  if (sourceInput.type === "checkbox") targetInput.checked = sourceInput.checked;
  else targetInput.value = sourceInput.value;
}

function copyViewOptionsToAllBands(sourceKey) {
  const fields = [
    "rxMinDbm",
    "rxMaxDbm",
    "txMinDbm",
    "txMaxDbm",
    "rxFollowNoiseFloor",
    "rxNoiseFloorOffset",
    "rxFollowNoiseFloorMaintainDelta",
    "rxWaterfallLowOffset",
    "rxWaterfallHighOffset",
    "txWaterfallLowOffset",
    "txWaterfallHighOffset"
  ];
  for (const band of getBandplanDefaults()) {
    if (!band || band.key === sourceKey) continue;
    fields.forEach((field) => copyViewOptionInputValue(sourceKey, band.key, field));
  }
  syncViewOptionSliderOutputs();
  persistSettings();
  updateBandButtons();
  state.overlayStateKey = "";
  state.overlayStateKeyB = "";
  state.overlayBandOptionsKey = "";
  state.overlayBandOptionsKeyB = "";
  state.activeBandDbmKey = "";
  applyDbmRangeForActiveBand(true);
  scheduleRender(RENDER_DIRTY_RF);
}

function createBandGroupHeading(text, className) {
  const heading = document.createElement("div");
  heading.className = className;
  heading.textContent = text;
  return heading;
}

function buildBandplanConfigControls() {
  if (!el.bandplanRows) return;
  el.bandplanRows.innerHTML = "";
  let currentGroup = "";
  for (const band of getBandplanDefaults()) {
    const group = band.group || "Other";
    if (group !== currentGroup) {
      currentGroup = group;
      el.bandplanRows.appendChild(createBandGroupHeading(group, "bandplan-group-heading"));
      if (!isCatchAllBand(band)) {
        const headerRow = document.createElement("div");
        headerRow.className = "bandplan-header-row";
        ["", "Low Hz", "High Hz"].forEach((text) => {
          const header = document.createElement("span");
          header.textContent = text;
          headerRow.appendChild(header);
        });
        el.bandplanRows.appendChild(headerRow);
      }
    }
    if (isCatchAllBand(band)) {
      const row = document.createElement("div");
      row.className = "bandplan-catchall-row";
      const label = document.createElement("span");
      label.textContent = band.displayLabel;
      const info = document.createElement("span");
      info.textContent = "Outside configured band ranges";
      row.appendChild(label);
      row.appendChild(info);
      el.bandplanRows.appendChild(row);
      continue;
    }
    const row = document.createElement("div");
    row.className = "bandplan-row";
    const rangeRow = document.createElement("div");
    rangeRow.className = "bandplan-range-row";
    const label = document.createElement("span");
    label.textContent = band.displayLabel;
    const low = createBandplanNumberField(band, "low", "Low Hz", band.lowHz, 0, 1);
    const high = createBandplanNumberField(band, "high", "High Hz", band.highHz, 0, 1);
    [low.input, high.input].forEach((input) => {
      input.addEventListener("change", refreshBandplanAfterConfigChange);
    });
    rangeRow.appendChild(label);
    rangeRow.appendChild(low.field);
    rangeRow.appendChild(high.field);
    row.appendChild(rangeRow);
    el.bandplanRows.appendChild(row);
  }
}

function getCurrentViewOptionsBand() {
  const frequencyHz = getActiveBandFrequencyHz(getActiveDisplayDbmBank()) || getRfCenterFrequencyHz() || intValue(el.frequency, 0);
  return getBandForFrequency(frequencyHz);
}

function updateViewOptionsBandText(band) {
  const node = $("viewOptionsBandText");
  if (!node) return;
  setTextIfChanged(node, band ? band.displayLabel : "GEN");
}

function syncViewOptionsCurrentBand(force = false) {
  if (!el.viewOptionsRows) return;
  const band = getCurrentViewOptionsBand();
  updateViewOptionsBandText(band);
  const bandKey = band ? band.key : "GEN";
  if (!force && state.viewOptionsBandKey === bandKey) return;
  state.viewOptionsBandKey = bandKey;
  const activeHost = $("viewOptionsActiveBand");
  const storage = $("viewOptionsStorage");
  const empty = $("viewOptionsEmpty");
  if (!activeHost || !storage) return;
  const wrappers = Array.from(el.viewOptionsRows.querySelectorAll("[data-view-options-band-key]"));
  for (const wrapper of wrappers) {
    wrapper.hidden = true;
    if (wrapper.parentNode !== storage) storage.appendChild(wrapper);
  }
  const wrapper = band ? $(`viewOptionsBand_${band.key}`) : null;
  if (wrapper) {
    wrapper.hidden = false;
    activeHost.appendChild(wrapper);
    if (empty) empty.hidden = true;
  } else if (empty) {
    empty.hidden = false;
  }
}

function buildViewOptionsControls() {
  if (!el.viewOptionsRows) return;
  el.viewOptionsRows.innerHTML = "";
  const activeHost = document.createElement("div");
  activeHost.id = "viewOptionsActiveBand";
  activeHost.className = "view-options-active-band";
  const empty = document.createElement("div");
  empty.id = "viewOptionsEmpty";
  empty.className = "view-options-empty";
  empty.textContent = "No band specific dBm settings for this frequency.";
  empty.hidden = true;
  const storage = document.createElement("div");
  storage.id = "viewOptionsStorage";
  storage.hidden = true;
  for (const band of getBandplanDefaults()) {
    const wrapper = document.createElement("div");
    wrapper.className = "view-options-band-controls";
    wrapper.id = `viewOptionsBand_${band.key}`;
    wrapper.dataset.viewOptionsBandKey = band.key;
    wrapper.hidden = true;
    const row = document.createElement("div");
    row.className = "view-options-dbm-row";
    const rxMinDbm = createBandplanNumberField(band, "rxMinDbm", "RdBm Min", getBandDefaultDbm(band, "rxMinDbm", getBandDefaultDbm(band, "minDbm", DEFAULT_DISPLAY_MIN_DBM)), -200, 1);
    const rxMaxDbm = createBandplanNumberField(band, "rxMaxDbm", "RdBm Max", getBandDefaultDbm(band, "rxMaxDbm", getBandDefaultDbm(band, "maxDbm", DEFAULT_DISPLAY_MAX_DBM)), -200, 1);
    const txMinDbm = createBandplanNumberField(band, "txMinDbm", "TdBm Min", getBandDefaultDbm(band, "txMinDbm", getBandDefaultDbm(band, "minDbm", DEFAULT_TX_DISPLAY_MIN_DBM)), -200, 1);
    const txMaxDbm = createBandplanNumberField(band, "txMaxDbm", "TdBm Max", getBandDefaultDbm(band, "txMaxDbm", getBandDefaultDbm(band, "maxDbm", DEFAULT_TX_DISPLAY_MAX_DBM)), -200, 1);
    markViewOptionControls([rxMinDbm, rxMaxDbm, txMinDbm, txMaxDbm]);
    [rxMinDbm.input, rxMaxDbm.input, txMinDbm.input, txMaxDbm.input].forEach((input) => {
      input.addEventListener("change", refreshBandplanAfterConfigChange);
    });
    row.appendChild(rxMinDbm.field);
    row.appendChild(rxMaxDbm.field);
    row.appendChild(txMinDbm.field);
    row.appendChild(txMaxDbm.field);
    const followRow = document.createElement("div");
    followRow.className = "view-options-follow-row";
    const followNoiseFloor = createBandplanCheckboxField(band, "rxFollowNoiseFloor", "RdBm Min follows Noise Floor", false);
    const noiseFloorOffset = createBandplanNumberField(band, "rxNoiseFloorOffset", "NF offset dB", 0, -24, 1, 24);
    const maintainDelta = createBandplanCheckboxField(band, "rxFollowNoiseFloorMaintainDelta", "Maintain delta", false);
    markViewOptionControls([noiseFloorOffset]);
    [followNoiseFloor.input, noiseFloorOffset.input, maintainDelta.input].forEach((input) => {
      input.addEventListener("change", refreshNoiseFloorFollowOptionChange);
    });
    followRow.appendChild(followNoiseFloor.field);
    followRow.appendChild(noiseFloorOffset.field);
    followRow.appendChild(maintainDelta.field);
    const waterfallRow = document.createElement("div");
    waterfallRow.className = "view-options-waterfall-row";
    const rxWaterfallLow = createBandplanRangeField(band, "rxWaterfallLowOffset", "RX waterfall low", 0, WATERFALL_OFFSET_MIN_DB, WATERFALL_OFFSET_MAX_DB, 1);
    const rxWaterfallHigh = createBandplanRangeField(band, "rxWaterfallHighOffset", "RX waterfall high", 0, WATERFALL_OFFSET_MIN_DB, WATERFALL_OFFSET_MAX_DB, 1);
    const txWaterfallLow = createBandplanRangeField(band, "txWaterfallLowOffset", "TX waterfall low", 0, WATERFALL_OFFSET_MIN_DB, WATERFALL_OFFSET_MAX_DB, 1);
    const txWaterfallHigh = createBandplanRangeField(band, "txWaterfallHighOffset", "TX waterfall high", 0, WATERFALL_OFFSET_MIN_DB, WATERFALL_OFFSET_MAX_DB, 1);
    waterfallRow.appendChild(rxWaterfallLow.field);
    waterfallRow.appendChild(rxWaterfallHigh.field);
    waterfallRow.appendChild(txWaterfallLow.field);
    waterfallRow.appendChild(txWaterfallHigh.field);
    const copyRow = document.createElement("div");
    copyRow.className = "view-options-copy-row";
    const copyButton = document.createElement("button");
    copyButton.type = "button";
    copyButton.className = "view-options-copy-button";
    copyButton.textContent = "Copy to all bands";
    copyButton.addEventListener("click", () => {
      showYesNoPrompt("Do you want to copy to all bands?", () => copyViewOptionsToAllBands(band.key));
    });
    copyRow.appendChild(copyButton);
    wrapper.appendChild(row);
    wrapper.appendChild(followRow);
    wrapper.appendChild(waterfallRow);
    wrapper.appendChild(copyRow);
    storage.appendChild(wrapper);
  }
  el.viewOptionsRows.appendChild(activeHost);
  el.viewOptionsRows.appendChild(empty);
  el.viewOptionsRows.appendChild(storage);
  state.viewOptionsBandKey = "";
  syncViewOptionsCurrentBand(true);
}

function resetBandplanToSelectedDefaults() {
  const region = getSelectedBandplanRegion();
  for (const band of getBandplanDefaults(region)) {
    const lowInput = getBandplanInput(band.key, "low");
    const highInput = getBandplanInput(band.key, "high");
    const rxMinDbmInput = getBandplanInput(band.key, "rxMinDbm");
    const rxMaxDbmInput = getBandplanInput(band.key, "rxMaxDbm");
    const txMinDbmInput = getBandplanInput(band.key, "txMinDbm");
    const txMaxDbmInput = getBandplanInput(band.key, "txMaxDbm");
    const followNoiseFloorInput = getBandplanInput(band.key, "rxFollowNoiseFloor");
    const noiseFloorOffsetInput = getBandplanInput(band.key, "rxNoiseFloorOffset");
    const maintainDeltaInput = getBandplanInput(band.key, "rxFollowNoiseFloorMaintainDelta");
    const rxWaterfallLowInput = getBandplanInput(band.key, "rxWaterfallLowOffset");
    const rxWaterfallHighInput = getBandplanInput(band.key, "rxWaterfallHighOffset");
    const txWaterfallLowInput = getBandplanInput(band.key, "txWaterfallLowOffset");
    const txWaterfallHighInput = getBandplanInput(band.key, "txWaterfallHighOffset");
    if (lowInput) lowInput.value = String(band.lowHz);
    if (highInput) highInput.value = String(band.highHz);
    if (rxMinDbmInput) rxMinDbmInput.value = String(getBandDefaultDbm(band, "rxMinDbm", getBandDefaultDbm(band, "minDbm", DEFAULT_DISPLAY_MIN_DBM)));
    if (rxMaxDbmInput) rxMaxDbmInput.value = String(getBandDefaultDbm(band, "rxMaxDbm", getBandDefaultDbm(band, "maxDbm", DEFAULT_DISPLAY_MAX_DBM)));
    if (txMinDbmInput) txMinDbmInput.value = String(getBandDefaultDbm(band, "txMinDbm", getBandDefaultDbm(band, "minDbm", DEFAULT_TX_DISPLAY_MIN_DBM)));
    if (txMaxDbmInput) txMaxDbmInput.value = String(getBandDefaultDbm(band, "txMaxDbm", getBandDefaultDbm(band, "maxDbm", DEFAULT_TX_DISPLAY_MAX_DBM)));
    if (followNoiseFloorInput) followNoiseFloorInput.checked = false;
    if (noiseFloorOffsetInput) noiseFloorOffsetInput.value = "0";
    if (maintainDeltaInput) maintainDeltaInput.checked = false;
    if (rxWaterfallLowInput) rxWaterfallLowInput.value = "0";
    if (rxWaterfallHighInput) rxWaterfallHighInput.value = "0";
    if (txWaterfallLowInput) txWaterfallLowInput.value = "0";
    if (txWaterfallHighInput) txWaterfallHighInput.value = "0";
  }
  if (el.bandplanRegion) el.bandplanRegion.value = region;
  syncViewOptionSliderOutputs();
  persistSettings();
  updateBandButtons();
  state.overlayStateKey = "";
  state.overlayStateKeyB = "";
  state.overlayBandOptionsKey = "";
  state.overlayBandOptionsKeyB = "";
  state.activeBandDbmKey = "";
  applyDbmRangeForActiveBand(true);
  scheduleRender();
}

function getCommandChannelForIf(targetChannel) {
  const channelIndex = Number.isFinite(targetChannel) ? targetChannel : channel();
  if (receiver() === 1) return 0;
  return channelIndex;
}

function applyLocalBandCentreTune(frequencyHz, targetChannel) {
  const clamped = Math.max(0, Math.round(frequencyHz));
  const channelIndex = Number.isFinite(targetChannel) ? targetChannel : channel();
  const serverState = getServerDisplayFrequencyState(channelIndex);
  const ifOffsetHz = serverState.hasIf ? serverState.ifOffsetHz : null;
  const vfoHz = serverState.hasIf ? Math.max(0, Math.round(clamped + ifOffsetHz)) : clamped;
  setFrequencyDragOverride("dds", channelIndex, clamped, vfoHz, ifOffsetHz, RF_FREQUENCY_DRAG_RELEASE_HOLDOFF_MS);
  if (channelIndex === channel()) el.frequency.value = String(vfoHz);
}

async function sendBandCentreTune(frequencyHz, targetChannel) {
  if (!requireUiPermission("change_frequency")) return;
  const rx = receiver();
  const commandChannel = getCommandChannelForIf(targetChannel);
  const clamped = Math.max(0, Math.round(frequencyHz));
  if (!state.connected || !state.socket || state.socket.readyState !== WebSocket.OPEN) return;
  await sendCoalescedTciCommand(
    `DDS:${rx}`,
    "DDS",
    [rx, clamped],
    COALESCED_FAST_COMMAND_INTERVAL_MS,
    true
  );
  if (el.rfMode.value === "Display") {
    sendCoalescedTciCommand(
      `DISPLAY_ZOOM:${rx}`,
      "DISPLAY_ZOOM",
      [rx, state.displayZoomSlider.toFixed(5).replace(/0+$/, "").replace(/\.$/, ".0"), clamped],
      COALESCED_DISPLAY_COMMAND_INTERVAL_MS,
      true
    );
  }
}

function tuneToBand(key, targetChannel = channel()) {
  if (!requireUiPermission("change_frequency")) return;
  const band = getConfiguredBand(key);
  if (!band || isCatchAllBand(band)) return;
  const channelIndex = Number.isFinite(targetChannel) ? targetChannel : channel();
  applyLocalBandCentreTune(band.centerHz, channelIndex);
  persistSettings();
  if (state.connected) void sendBandCentreTune(band.centerHz, channelIndex);
  if (channelIndex === channel()) {
    state.activeBandDbmKey = "";
    applyDbmRangeForActiveBand(true);
  }
  updateBandButtons();
  syncRfOverlayBandOptions(channelIndex, true);
  scheduleRender();
}

function syncRfOverlayBandOptions(channelIndex, force = false, activeFrequencyHz = null) {
  const refs = getOverlayRefs(channelIndex);
  if (!refs.bandPopup) return;
  const bands = getConfiguredBands();
  const activeBandFrequencyHz = activeFrequencyHz || getOverlayBandFrequencyHz(channelIndex);
  const activeBand = getBandForFrequency(activeBandFrequencyHz);
  const activeKey = activeBand ? activeBand.key : "";
  const key = `${activeKey}|${bands.map((band) => `${band.key}:${band.group || ""}:${band.lowHz}:${band.highHz}:${isCatchAllBand(band) ? 1 : 0}`).join("|")}`;
  const stateKeyName = channelIndex === 1 ? "overlayBandOptionsKeyB" : "overlayBandOptionsKey";
  if (!force && state[stateKeyName] === key && refs.bandPopup.dataset.renderKey === key) return;
  state[stateKeyName] = key;
  refs.bandPopup.dataset.renderKey = key;
  refs.bandPopup.innerHTML = "";
  let currentGroup = "";
  for (const band of bands) {
    const group = band.group || "Other";
    if (group !== currentGroup) {
      currentGroup = group;
      refs.bandPopup.appendChild(createBandGroupHeading(group, "rf-overlay-band-heading"));
    }
    const button = document.createElement("button");
    button.type = "button";
    setClickableText(button, band.displayLabel);
    button.dataset.bandKey = band.key;
    button.title = isCatchAllBand(band) ? "Outside configured band ranges" : `${band.displayLabel} ${formatHz(band.lowHz)} to ${formatHz(band.highHz)}`;
    button.classList.toggle("active", band.key === activeKey);
    button.addEventListener("pointerdown", (event) => {
      stopOverlayPointerEvent(event);
    });
    button.addEventListener("click", (event) => {
      stopOverlayPointerEvent(event);
      if (!isCatchAllBand(band)) tuneToBand(band.key, channelIndex);
      refs.bandPopup.hidden = true;
      const bandButton = getOverlayBandButton(channelIndex);
      if (bandButton) bandButton.classList.remove("active");
    });
    refs.bandPopup.appendChild(button);
  }
}

function getOverlayBandButton(channelIndex) {
  const refs = getOverlayRefs(channelIndex);
  if (!refs.stateRow) return null;
  return refs.stateRow.querySelector('[data-action="band"]');
}




function updateBandButtons() {
  const centreHz = getRfCenterFrequencyHz() || intValue(el.frequency, 0);
  const bands = getConfiguredBands();
  const activeBand = getBandForFrequency(centreHz);
  const activeKey = activeBand ? activeBand.key : (centreHz > 0 ? "GEN" : "");
  syncViewOptionsCurrentBand(false);
  const key = `${activeKey}|${bands.map((band) => `${band.key}:${band.buttonLabel}:${band.displayLabel}:${band.lowHz}:${band.highHz}:${band.rxMinDbm}:${band.rxMaxDbm}:${band.txMinDbm}:${band.txMaxDbm}`).join("|")}`;
  if (state.bandButtonsKey === key) {
    applyDbmRangeForActiveBand(false);
    return;
  }
  state.bandButtonsKey = key;
  if (!state.bandButtonNodes) state.bandButtonNodes = el.rfTitle ? Array.from(el.rfTitle.querySelectorAll("[data-band-key]")) : [];
  const bandMap = new Map();
  bands.forEach((band) => bandMap.set(band.key, band));
  state.bandButtonNodes.forEach((button) => {
    const buttonKey = button.dataset.bandKey || "";
    if (buttonKey.toUpperCase() === "GEN") {
      if (button.textContent !== "GEN") setClickableText(button, "GEN");
      if (button.title !== "General coverage") button.title = "General coverage";
      button.classList.toggle("active", activeKey === "GEN");
      return;
    }
    const band = bandMap.get(buttonKey);
    const isActive = activeKey === buttonKey;
    button.classList.toggle("active", isActive);
    if (band) {
      const title = `${band.displayLabel} ${formatHz(band.lowHz)} to ${formatHz(band.highHz)} | R ${band.rxMinDbm.toFixed(0)} to ${band.rxMaxDbm.toFixed(0)} dBm | T ${band.txMinDbm.toFixed(0)} to ${band.txMaxDbm.toFixed(0)} dBm`;
      if (button.textContent !== band.buttonLabel) setClickableText(button, band.buttonLabel);
      if (button.title !== title) button.title = title;
    }
  });
  applyDbmRangeForActiveBand(false);
}

function isTxDisplayDbmBankActive() {
  return !!(state.txActive || state.txSourceRequested || state.tuneEnabled);
}

function getActiveDisplayDbmBank() {
  return isTxDisplayDbmBankActive() ? "tx" : "rx";
}

function getActiveBandFrequencyHz(bank = getActiveDisplayDbmBank()) {
  if (bank === "tx" && state.hasTxFrequency && state.txFrequencyHz > 0) return state.txFrequencyHz;
  return getRfCenterFrequencyHz() || intValue(el.frequency, 0);
}

function getBandDbmRange(band, bank = getActiveDisplayDbmBank()) {
  if (!band) return null;
  const minKey = bank === "tx" ? "txMinDbm" : "rxMinDbm";
  const maxKey = bank === "tx" ? "txMaxDbm" : "rxMaxDbm";
  const fallbackMin = bank === "tx" ? DEFAULT_TX_DISPLAY_MIN_DBM : DEFAULT_DISPLAY_MIN_DBM;
  const fallbackMax = bank === "tx" ? DEFAULT_TX_DISPLAY_MAX_DBM : DEFAULT_DISPLAY_MAX_DBM;
  return normalizeDisplayDbmRange(floatValue({ value: band[minKey] }, fallbackMin), floatValue({ value: band[maxKey] }, fallbackMax));
}

function updateActiveBandDbmRangeControls(minDb, maxDb, bank = getActiveDisplayDbmBank(), shouldPersist = false) {
  const band = getBandForFrequency(getActiveBandFrequencyHz(bank));
  if (!band) {
    state.activeBandDbmKey = "";
    return;
  }
  const normalized = normalizeDisplayDbmRange(minDb, maxDb);
  const minDbmInput = getBandplanInput(band.key, `${bank}MinDbm`);
  const maxDbmInput = getBandplanInput(band.key, `${bank}MaxDbm`);
  if (minDbmInput) minDbmInput.value = normalized.minDb.toFixed(1);
  if (maxDbmInput) maxDbmInput.value = normalized.maxDb.toFixed(1);
  state.activeBandDbmKey = `${bank}:${band.key}`;
  if (shouldPersist) persistSettings();
}

function storeActiveBandDbmRange(minDb, maxDb, bank = getActiveDisplayDbmBank()) {
  updateActiveBandDbmRangeControls(minDb, maxDb, bank, true);
}

function applyDbmRangeForActiveBand(force, bank = getActiveDisplayDbmBank()) {
  const band = getBandForFrequency(getActiveBandFrequencyHz(bank));
  const bandKey = band ? `${bank}:${band.key}` : `${bank}:`;
  if (!force && state.activeBandDbmKey === bandKey) return;
  state.activeBandDbmKey = bandKey;
  if (!band) return;
  const range = getBandDbmRange(band, bank);
  if (!range) return;
  sendDisplayDbmRange(range.minDb, range.maxDb, true);
}

function applyDbmRangeForActiveBandLocally(force, bank = getActiveDisplayDbmBank()) {
  const band = getBandForFrequency(getActiveBandFrequencyHz(bank));
  const bandKey = band ? `${bank}:${band.key}` : `${bank}:`;
  if (!force && state.activeBandDbmKey === bandKey) return;
  state.activeBandDbmKey = bandKey;
  if (!band) return;
  const range = getBandDbmRange(band, bank);
  if (!range) return;
  applyDisplayDbmRangeFromServerOrLocal(range.minDb, range.maxDb);
}

function sendDbmRangeForCurrentRxTxMode(force = true) {
  state.activeBandDbmKey = "";
  applyDbmRangeForActiveBand(force, getActiveDisplayDbmBank());
}
;
"use strict";

function getSideControlsNode() {
  return el.sideTopList;
}

function getSidePanelConfig(side) {
  if (side === "left") {
    return {
      side: "left",
      panel: el.leftSideControls,
      toggle: el.leftSideControlsToggle,
      topList: el.sideLeftTopList,
      bottomList: el.sideLeftBottomList,
      splitter: el.sideLeftGroupSplitter,
      collapsedKey: "leftSideControlsCollapsed",
      appClass: "left-side-controls-collapsed",
      splitKey: "sideLeftSplitPercent",
      topSoloKey: "sideLeftTopSoloMode",
      bottomSoloKey: "sideLeftBottomSoloMode",
      topOrderKey: "sideLeftTopGroupOrder",
      bottomOrderKey: "sideLeftBottomGroupOrder",
      expandedLabel: "Collapse left controls",
      collapsedLabel: "Expand left controls"
    };
  }
  return {
    side: "right",
    panel: el.rightSideControls,
    toggle: el.sideControlsToggle,
    topList: el.sideTopList,
    bottomList: el.sideBottomList,
    splitter: el.sideGroupSplitter,
    collapsedKey: "sideControlsCollapsed",
    appClass: "side-controls-collapsed",
    splitKey: "sideSplitPercent",
    topSoloKey: "sideTopSoloMode",
    bottomSoloKey: "sideBottomSoloMode",
    topOrderKey: "sideTopGroupOrder",
    bottomOrderKey: "sideBottomGroupOrder",
    expandedLabel: "Collapse controls",
    collapsedLabel: "Expand controls"
  };
}

function getSidePanelConfigs() {
  return [getSidePanelConfig("left"), getSidePanelConfig("right")].filter((config) => config.panel);
}

function applySidePanelCollapsedState(side, collapsed) {
  const config = getSidePanelConfig(side);
  if (!config) return;
  state[config.collapsedKey] = !!collapsed;
  if (el.app) el.app.classList.toggle(config.appClass, state[config.collapsedKey]);
  if (config.toggle) {
    const label = state[config.collapsedKey] ? config.collapsedLabel : config.expandedLabel;
    config.toggle.setAttribute("aria-expanded", state[config.collapsedKey] ? "false" : "true");
    config.toggle.setAttribute("aria-label", label);
    config.toggle.title = label;
  }
  refreshSideMeterFloatingLayout();
}

function applySideControlsCollapsedState(collapsed) {
  applySidePanelCollapsedState("right", collapsed);
}

function applyLeftSideControlsCollapsedState(collapsed) {
  applySidePanelCollapsedState("left", collapsed);
}

function toggleSidePanelControls(side) {
  const config = getSidePanelConfig(side);
  if (!config) return;
  applySidePanelCollapsedState(side, !state[config.collapsedKey]);
  persistSettings();
  scheduleRender(RENDER_DIRTY_ALL);
}

function toggleSideControls() {
  toggleSidePanelControls("right");
}

function toggleLeftSideControls() {
  toggleSidePanelControls("left");
}

function setupSideControlsToggle() {
  if (el.sideControlsToggle) el.sideControlsToggle.addEventListener("click", toggleSideControls);
  if (el.leftSideControlsToggle) el.leftSideControlsToggle.addEventListener("click", toggleLeftSideControls);
  applySideControlsCollapsedState(state.sideControlsCollapsed);
  applyLeftSideControlsCollapsedState(state.leftSideControlsCollapsed);
}

function getSideListNodes() {
  const lists = [];
  getSidePanelConfigs().forEach((config) => {
    if (config.topList) lists.push(config.topList);
    if (config.bottomList) lists.push(config.bottomList);
  });
  return lists;
}

function isSideGroupNode(node) {
  return !!node && node.nodeType === 1 && node.classList.contains("side-group-item") && !!node.id;
}

function getSideGroupNodes() {
  const groups = [];
  getSideListNodes().forEach((list) => {
    Array.from(list.children).forEach((node) => {
      if (isSideGroupNode(node)) groups.push(node);
    });
  });
  if (el.sideMeterView && groups.indexOf(el.sideMeterView) < 0) groups.push(el.sideMeterView);
  return groups;
}

function getSideGroupOrderForList(list) {
  if (!list) return [];
  return Array.from(list.children).filter(isSideGroupNode).map((node) => node.id);
}

function persistSideGroupOrders(settings) {
  getSidePanelConfigs().forEach((config) => {
    settings[config.topOrderKey] = getSideGroupOrderForList(config.topList);
    settings[config.bottomOrderKey] = getSideGroupOrderForList(config.bottomList);
  });
}

function applySideGroupOrderToList(list, order) {
  if (!list || !Array.isArray(order)) return;
  order.forEach((id) => {
    const node = document.getElementById(id);
    if (isSideGroupNode(node)) list.appendChild(node);
  });
}

function getSideGroupOrderSettings(settingsOrTopOrder, bottomOrder) {
  if (settingsOrTopOrder && !Array.isArray(settingsOrTopOrder)) return settingsOrTopOrder;
  return { sideTopGroupOrder: settingsOrTopOrder, sideBottomGroupOrder: bottomOrder };
}

function applySideGroupOrders(settingsOrTopOrder, bottomOrder) {
  const settings = getSideGroupOrderSettings(settingsOrTopOrder, bottomOrder);
  getSidePanelConfigs().forEach((config) => {
    applySideGroupOrderToList(config.topList, settings[config.topOrderKey]);
    applySideGroupOrderToList(config.bottomList, settings[config.bottomOrderKey]);
  });
  placeDefaultViewOptionsPosition(settings);
  // MW0LGE(ai) Place the new group next to TX Control on first use, including saved layouts.
  const processing = $("sectionAudioProcessing");
  const tx = $("sectionTxControl");
  if (processing && tx && !isSideGroupStoredInOrders(processing.id, settings)) tx.after(processing);
}

function isSideGroupStoredInOrders(groupId, settings) {
  if (!groupId || !settings) return false;
  for (const config of getSidePanelConfigs()) {
    if (Array.isArray(settings[config.topOrderKey]) && settings[config.topOrderKey].indexOf(groupId) >= 0) return true;
    if (Array.isArray(settings[config.bottomOrderKey]) && settings[config.bottomOrderKey].indexOf(groupId) >= 0) return true;
  }
  return false;
}

function placeDefaultViewOptionsPosition(settings) {
  const group = document.getElementById("sectionViewOptions");
  const display = document.getElementById("sectionDisplay");
  if (!group || !display) return;
  if (isSideGroupStoredInOrders(group.id, settings)) return;
  const list = getSideListForGroup(display) || el.sideTopList;
  if (!list) return;
  list.insertBefore(group, display.nextSibling);
}

function applySideGroupSplitLayout(side = "") {
  if (!side) {
    getSidePanelConfigs().forEach((config) => applySideGroupSplitLayout(config.side));
    return;
  }
  const config = getSidePanelConfig(side);
  if (!config || !config.panel) return;
  const percent = clamp(Number(state[config.splitKey]) || 66.666, 15, 85);
  state[config.splitKey] = percent;
  config.panel.style.setProperty("--side-top-fr", `${percent.toFixed(3)}fr`);
  config.panel.style.setProperty("--side-bottom-fr", `${(100 - percent).toFixed(3)}fr`);
  if (config.splitter) config.splitter.setAttribute("aria-valuenow", percent.toFixed(0));
}

function setupSideGroupSplitterForConfig(config) {
  if (!config || !config.splitter || !config.panel) return;
  config.splitter.addEventListener("pointerdown", (event) => {
    if (event.button !== 0) return;
    const panelRect = config.panel.getBoundingClientRect();
    const splitterRect = config.splitter.getBoundingClientRect();
    const availablePixels = Math.max(1, panelRect.height - splitterRect.height);
    const minimumPixels = 80;
    const maximumTopPixels = Math.max(minimumPixels, availablePixels - minimumPixels);
    const applyFromClientY = (clientY) => {
      const topPixels = clamp(clientY - panelRect.top - splitterRect.height / 2, minimumPixels, maximumTopPixels);
      state[config.splitKey] = clamp((topPixels / availablePixels) * 100, 15, 85);
      applySideGroupSplitLayout(config.side);
      scheduleRender(RENDER_DIRTY_ALL);
    };
    const pointerMove = (moveEvent) => {
      moveEvent.preventDefault();
      applyFromClientY(moveEvent.clientY);
    };
    const pointerEnd = (endEvent) => {
      document.removeEventListener("pointermove", pointerMove);
      document.removeEventListener("pointerup", pointerEnd);
      document.removeEventListener("pointercancel", pointerEnd);
      config.splitter.classList.remove("dragging");
      if (endEvent && endEvent.pointerId !== undefined && config.splitter.releasePointerCapture) {
        try { config.splitter.releasePointerCapture(endEvent.pointerId); } catch {
        }
      }
      persistSettings();
      scheduleRender(RENDER_DIRTY_ALL);
    };
    event.preventDefault();
    config.splitter.classList.add("dragging");
    if (config.splitter.setPointerCapture) config.splitter.setPointerCapture(event.pointerId);
    applyFromClientY(event.clientY);
    document.addEventListener("pointermove", pointerMove);
    document.addEventListener("pointerup", pointerEnd);
    document.addEventListener("pointercancel", pointerEnd);
  });
  config.splitter.addEventListener("keydown", (event) => {
    let delta = 0;
    if (event.key === "ArrowUp") delta = -2;
    else if (event.key === "ArrowDown") delta = 2;
    else if (event.key === "Home") state[config.splitKey] = 15;
    else if (event.key === "End") state[config.splitKey] = 85;
    else return;
    if (delta) state[config.splitKey] = clamp(state[config.splitKey] + delta, 15, 85);
    event.preventDefault();
    applySideGroupSplitLayout(config.side);
    persistSettings();
    scheduleRender(RENDER_DIRTY_ALL);
  });
}

function setupSideGroupSplitter() {
  getSidePanelConfigs().forEach(setupSideGroupSplitterForConfig);
}

function getDragAfterSideGroup(container, y) {
  const candidates = Array.from(container.children).filter((node) => isSideGroupNode(node) && !node.classList.contains("dragging"));
  let closest = { offset: Number.NEGATIVE_INFINITY, node: null };
  for (const node of candidates) {
    const rect = node.getBoundingClientRect();
    const offset = y - rect.top - rect.height / 2;
    if (offset < 0 && offset > closest.offset) closest = { offset, node };
  }
  return closest.node;
}

function getSideGroupDragHandle(group) {
  if (!group) return null;
  if (group.matches("details.section")) return group.querySelector("summary");
  return group.querySelector(".view-header");
}

function getSideListForGroup(group) {
  return group ? group.closest(".side-group-list") : null;
}

function getSideSoloStateName(list) {
  for (const config of getSidePanelConfigs()) {
    if (list === config.topList) return config.topSoloKey;
    if (list === config.bottomList) return config.bottomSoloKey;
  }
  return "sideTopSoloMode";
}

function getSideGroupKind(group) {
  if (group === el.sideMeterView) return "meter";
  if (group === el.sideAudioView) return "audio";
  if (group === el.sideLinkView) return "link";
  return "";
}

function isSideGroupOpen(group) {
  if (!group) return false;
  if (group.matches("details.section")) return !!group.open;
  const kind = getSideGroupKind(group);
  if (kind) return !state[getSidePaneToggleParts(kind).stateKey];
  return !group.classList.contains("collapsed");
}

function setSideGroupOpen(group, open) {
  if (!group) return;
  if (group.matches("details.section")) {
    group.open = !!open;
    return;
  }
  const kind = getSideGroupKind(group);
  if (!kind) return;
  const parts = getSidePaneToggleParts(kind);
  state[parts.stateKey] = !open;
  applySidePaneCollapsedState(kind, !open);
}

function closeOtherSideGroups(group) {
  const list = getSideListForGroup(group);
  if (!list) return;
  Array.from(list.children).forEach((node) => {
    if (node !== group && isSideGroupNode(node)) setSideGroupOpen(node, false);
  });
}

function enforceSideSoloForGroup(group) {
  const list = getSideListForGroup(group);
  if (!list || !isSideGroupOpen(group)) return;
  if (!state[getSideSoloStateName(list)]) return;
  closeOtherSideGroups(group);
}

function enforceSideSoloForList(list, preferredGroup = null) {
  if (!list || !state[getSideSoloStateName(list)]) return;
  const groups = Array.from(list.children).filter(isSideGroupNode);
  let keepGroup = preferredGroup && getSideListForGroup(preferredGroup) === list && isSideGroupOpen(preferredGroup) ? preferredGroup : null;
  if (!keepGroup) keepGroup = groups.find(isSideGroupOpen) || null;
  if (!keepGroup) return;
  groups.forEach((node) => {
    if (node !== keepGroup) setSideGroupOpen(node, false);
  });
}

function enforceSideSoloModes() {
  getSideListNodes().forEach((list) => enforceSideSoloForList(list));
}

function setSideListSoloMode(list, enabled, preferredGroup = null) {
  if (!list) return;
  state[getSideSoloStateName(list)] = !!enabled;
  if (enabled) enforceSideSoloForList(list, preferredGroup);
  persistSettings();
  scheduleRender(RENDER_DIRTY_ALL);
}

function setSideListGroupsOpen(list, open) {
  if (!list) return;
  if (open) state[getSideSoloStateName(list)] = false;
  Array.from(list.children).forEach((node) => {
    if (isSideGroupNode(node)) setSideGroupOpen(node, open);
  });
  persistSettings();
  scheduleRender(RENDER_DIRTY_ALL);
}

function updateSideGroupContextMenu() {
  if (!el.sideGroupContextMenu || !el.sideGroupSoloButton) return;
  const list = document.getElementById(state.sideContextMenuListId || "");
  const solo = !!(list && state[getSideSoloStateName(list)]);
  el.sideGroupSoloButton.dataset.checked = solo ? "1" : "0";
  el.sideGroupSoloButton.setAttribute("aria-checked", solo ? "true" : "false");
}

function hideSideGroupContextMenu() {
  if (!el.sideGroupContextMenu) return;
  el.sideGroupContextMenu.hidden = true;
  state.sideContextMenuListId = "";
  state.sideContextMenuGroupId = "";
}

function showSideGroupContextMenu(event, group) {
  const list = getSideListForGroup(group);
  if (!list || !el.sideGroupContextMenu) return;
  event.preventDefault();
  event.stopPropagation();
  state.sideContextMenuListId = list.id || "";
  state.sideContextMenuGroupId = group.id || "";
  updateSideGroupContextMenu();
  el.sideGroupContextMenu.hidden = false;
  const rect = el.sideGroupContextMenu.getBoundingClientRect();
  const left = clamp(event.clientX, 4, Math.max(4, window.innerWidth - rect.width - 4));
  const top = clamp(event.clientY, 4, Math.max(4, window.innerHeight - rect.height - 4));
  el.sideGroupContextMenu.style.left = `${Math.round(left)}px`;
  el.sideGroupContextMenu.style.top = `${Math.round(top)}px`;
  const firstButton = el.sideGroupContextMenu.querySelector("button");
  if (firstButton) firstButton.focus({ preventScroll: true });
}

function setupSideGroupContextMenu() {
  getSideGroupNodes().forEach((group) => {
    const handle = getSideGroupDragHandle(group);
    if (!handle) return;
    handle.addEventListener("contextmenu", (event) => showSideGroupContextMenu(event, group));
  });
  if (el.sideGroupSoloButton) {
    el.sideGroupSoloButton.addEventListener("click", () => {
      const list = document.getElementById(state.sideContextMenuListId || "");
      const group = document.getElementById(state.sideContextMenuGroupId || "");
      if (!list) return;
      setSideListSoloMode(list, !state[getSideSoloStateName(list)], group);
      updateSideGroupContextMenu();
    });
  }
  if (el.sideGroupCloseAllButton) {
    el.sideGroupCloseAllButton.addEventListener("click", () => {
      const list = document.getElementById(state.sideContextMenuListId || "");
      setSideListGroupsOpen(list, false);
      hideSideGroupContextMenu();
    });
  }
  if (el.sideGroupOpenAllButton) {
    el.sideGroupOpenAllButton.addEventListener("click", () => {
      const list = document.getElementById(state.sideContextMenuListId || "");
      setSideListGroupsOpen(list, true);
      hideSideGroupContextMenu();
    });
  }
  document.addEventListener("pointerdown", (event) => {
    if (!el.sideGroupContextMenu || el.sideGroupContextMenu.hidden) return;
    if (el.sideGroupContextMenu.contains(event.target)) return;
    hideSideGroupContextMenu();
  });
  document.addEventListener("keydown", (event) => {
    if (event.key === "Escape") hideSideGroupContextMenu();
  });
  window.addEventListener("resize", hideSideGroupContextMenu);
}

let sideMeterDockPlaceholder = null;
let sideMeterFloatingResizeObserver = null;
let sideMeterFloatingResizeFrame = 0;

function refreshSideMeterFloatingLayout() {
  if (!state.sideMeterFloating) return;
  if (sideMeterFloatingResizeFrame) return;
  sideMeterFloatingResizeFrame = requestAnimationFrame(() => {
    sideMeterFloatingResizeFrame = 0;
    if (!state.sideMeterFloating) return;
    applySideMeterFloatingStyles();
    scheduleRender(RENDER_DIRTY_ALL);
  });
}

function setupSideMeterFloatingResizeObserver() {
  if (sideMeterFloatingResizeObserver || typeof ResizeObserver === "undefined") return;
  sideMeterFloatingResizeObserver = new ResizeObserver(refreshSideMeterFloatingLayout);
  [el.app, el.rfBody, el.rfSlot, el.rfWaterfallSlot].forEach((node) => {
    if (node) sideMeterFloatingResizeObserver.observe(node);
  });
}

function getSideMeterDockPlaceholder() {
  if (!sideMeterDockPlaceholder) {
    sideMeterDockPlaceholder = document.createElement("div");
    sideMeterDockPlaceholder.className = "side-meter-dock-placeholder";
    const burger = document.createElement("span");
    burger.className = "drag-burger";
    burger.setAttribute("aria-hidden", "true");
    burger.textContent = "☰";
    const title = document.createElement("div");
    title.className = "view-title";
    title.textContent = "Meter";
    const tools = document.createElement("div");
    tools.className = "view-header-tools";
    sideMeterDockPlaceholder.appendChild(burger);
    sideMeterDockPlaceholder.appendChild(title);
    sideMeterDockPlaceholder.appendChild(tools);
  }
  return sideMeterDockPlaceholder;
}

function clearSideMeterDockPlaceholder() {
  if (sideMeterDockPlaceholder && sideMeterDockPlaceholder.parentElement) sideMeterDockPlaceholder.parentElement.removeChild(sideMeterDockPlaceholder);
  getSideListNodes().forEach((node) => node.classList.remove("drag-over"));
}

function updateSideMeterDockPlaceholder(list, clientY) {
  clearSideMeterDockPlaceholder();
  if (!list) return;
  const placeholder = getSideMeterDockPlaceholder();
  const after = getDragAfterSideGroup(list, clientY);
  if (after) list.insertBefore(placeholder, after);
  else list.appendChild(placeholder);
  list.classList.add("drag-over");
}

function clearSideDragState() {
  getSideGroupNodes().forEach((node) => node.classList.remove("dragging"));
  clearSideMeterDockPlaceholder();
}

function setupSideGroupReordering() {
  getSideGroupNodes().forEach((group) => {
    const handle = getSideGroupDragHandle(group);
    if (!handle) return;
    handle.draggable = true;
    handle.addEventListener("dragstart", (event) => {
      group.classList.add("dragging");
      event.dataTransfer.effectAllowed = "move";
      event.dataTransfer.setData("text/plain", group.id);
    });
    handle.addEventListener("dragend", () => {
      state.sideGroupClickSuppressUntilAt = performance.now() + 250;
      clearSideDragState();
      persistSettings();
      scheduleRender(RENDER_DIRTY_ALL);
    });
  });
  getSideListNodes().forEach((list) => {
    list.addEventListener("dragover", (event) => {
      const dragging = getSideGroupNodes().find((node) => node.classList.contains("dragging"));
      if (!dragging) return;
      event.preventDefault();
      list.classList.add("drag-over");
      const after = getDragAfterSideGroup(list, event.clientY);
      if (after) list.insertBefore(dragging, after);
      else list.appendChild(dragging);
    });
    list.addEventListener("dragleave", (event) => {
      if (!list.contains(event.relatedTarget)) list.classList.remove("drag-over");
    });
    list.addEventListener("drop", (event) => {
      event.preventDefault();
      clearSideDragState();
      persistSettings();
      scheduleRender(RENDER_DIRTY_ALL);
    });
  });
}


function getSideMeterFloatingSize() {
  return {
    width: clamp(Number(state.sideMeterFloatingWidth) || 300, 180, 620),
    height: clamp(Number(state.sideMeterFloatingHeight) || 118, 80, 260)
  };
}

function getSideMeterResizeHandle() {
  return el.sideMeterView ? el.sideMeterView.querySelector(".side-meter-resize-handle") : null;
}

function getSideMeterFloatingSlotFromName(name) {
  return name === "waterfall" ? el.rfWaterfallSlot : el.rfSlot;
}

function getSideMeterFloatingSlotNameFromPoint(clientX, clientY, preferredName) {
  const slots = [
    { name: "spectrum", node: el.rfSlot },
    { name: "waterfall", node: el.rfWaterfallSlot }
  ];
  for (const slot of slots) {
    if (!slot.node) continue;
    const rect = slot.node.getBoundingClientRect();
    if (clientX >= rect.left && clientX <= rect.right && clientY >= rect.top && clientY <= rect.bottom) return slot.name;
  }
  if (preferredName === "waterfall" || preferredName === "spectrum") return preferredName;
  let bestName = "spectrum";
  let bestDistance = Number.POSITIVE_INFINITY;
  for (const slot of slots) {
    if (!slot.node) continue;
    const rect = slot.node.getBoundingClientRect();
    const distance = Math.abs(clientY - (rect.top + rect.height / 2));
    if (distance < bestDistance) {
      bestDistance = distance;
      bestName = slot.name;
    }
  }
  return bestName;
}

function getSideMeterFloatingBounds(slotName, width, height) {
  const bodyRect = el.rfBody ? el.rfBody.getBoundingClientRect() : { left: 0, top: 0, right: 0, bottom: 0 };
  const spectrumRect = el.rfSlot ? el.rfSlot.getBoundingClientRect() : null;
  const waterfallRect = el.rfWaterfallSlot ? el.rfWaterfallSlot.getBoundingClientRect() : null;
  let areaRect = null;
  if (spectrumRect && waterfallRect) {
    areaRect = {
      left: Math.min(spectrumRect.left, waterfallRect.left),
      right: Math.max(spectrumRect.right, waterfallRect.right),
      top: Math.min(spectrumRect.top, waterfallRect.top),
      bottom: Math.max(spectrumRect.bottom, waterfallRect.bottom)
    };
  } else {
    const slot = getSideMeterFloatingSlotFromName(slotName);
    areaRect = slot ? slot.getBoundingClientRect() : bodyRect;
  }
  const margin = 6;
  const leftScale = RF_SCALE_LEFT_PX + margin;
  const minLeft = Math.round(areaRect.left - bodyRect.left + leftScale);
  const maxLeft = Math.round(Math.max(minLeft, areaRect.right - bodyRect.left - width - margin));
  const minTop = Math.round(areaRect.top - bodyRect.top + margin);
  const maxTop = Math.round(Math.max(minTop, areaRect.bottom - bodyRect.top - height - margin));
  return { minLeft, maxLeft, minTop, maxTop };
}

function getSideMeterFloatingPercent(value, minimum, maximum) {
  if (maximum <= minimum) return 0;
  return clamp(((value - minimum) / (maximum - minimum)) * 100, 0, 100);
}

function getSideMeterFloatingPixel(percent, minimum, maximum) {
  if (maximum <= minimum) return minimum;
  return minimum + ((clamp(Number(percent) || 0, 0, 100) / 100) * (maximum - minimum));
}

function updateSideMeterFloatingPercentFromPixel(left, top, bounds) {
  const clampedLeft = clamp(Math.round(Number(left) || bounds.minLeft), bounds.minLeft, bounds.maxLeft);
  const clampedTop = clamp(Math.round(Number(top) || bounds.minTop), bounds.minTop, bounds.maxTop);
  state.sideMeterFloatingLeft = clampedLeft;
  state.sideMeterFloatingTop = clampedTop;
  state.sideMeterFloatingLeftPercent = getSideMeterFloatingPercent(clampedLeft, bounds.minLeft, bounds.maxLeft);
  state.sideMeterFloatingTopPercent = getSideMeterFloatingPercent(clampedTop, bounds.minTop, bounds.maxTop);
  state.sideMeterFloatingPositionMode = "percent";
}

function setSideMeterFloatingPositionFromClient(clientX, clientY, offsetX, offsetY) {
  if (!el.rfBody) return;
  const size = getSideMeterFloatingSize();
  const bodyRect = el.rfBody.getBoundingClientRect();
  const slotName = getSideMeterFloatingSlotNameFromPoint(clientX, clientY, state.sideMeterFloatingSlot);
  const bounds = getSideMeterFloatingBounds(slotName, size.width, size.height);
  const left = clamp(Math.round(clientX - bodyRect.left - offsetX), bounds.minLeft, bounds.maxLeft);
  const top = clamp(Math.round(clientY - bodyRect.top - offsetY), bounds.minTop, bounds.maxTop);
  state.sideMeterFloatingSlot = slotName;
  state.sideMeterFloatingWidth = size.width;
  state.sideMeterFloatingHeight = size.height;
  updateSideMeterFloatingPercentFromPixel(left, top, bounds);
}

function constrainSideMeterFloatingPosition() {
  if (!state.sideMeterFloating) return;
  const size = getSideMeterFloatingSize();
  const slotName = state.sideMeterFloatingSlot === "waterfall" ? "waterfall" : "spectrum";
  const bounds = getSideMeterFloatingBounds(slotName, size.width, size.height);
  state.sideMeterFloatingSlot = slotName;
  state.sideMeterFloatingWidth = size.width;
  state.sideMeterFloatingHeight = size.height;
  if (state.sideMeterFloatingPositionMode !== "percent") {
    updateSideMeterFloatingPercentFromPixel(state.sideMeterFloatingLeft, state.sideMeterFloatingTop, bounds);
  }
  state.sideMeterFloatingLeftPercent = clamp(Number(state.sideMeterFloatingLeftPercent) || 0, 0, 100);
  state.sideMeterFloatingTopPercent = clamp(Number(state.sideMeterFloatingTopPercent) || 0, 0, 100);
  state.sideMeterFloatingLeft = clamp(Math.round(getSideMeterFloatingPixel(state.sideMeterFloatingLeftPercent, bounds.minLeft, bounds.maxLeft)), bounds.minLeft, bounds.maxLeft);
  state.sideMeterFloatingTop = clamp(Math.round(getSideMeterFloatingPixel(state.sideMeterFloatingTopPercent, bounds.minTop, bounds.maxTop)), bounds.minTop, bounds.maxTop);
}

function applySideMeterFloatingStyles() {
  if (!el.sideMeterView) return;
  const size = getSideMeterFloatingSize();
  constrainSideMeterFloatingPosition();
  el.sideMeterView.classList.add("floating-meter");
  el.sideMeterView.classList.remove("collapsed");
  el.sideMeterView.style.left = `${Math.round(state.sideMeterFloatingLeft)}px`;
  el.sideMeterView.style.top = `${Math.round(state.sideMeterFloatingTop)}px`;
  el.sideMeterView.style.width = `${Math.round(size.width)}px`;
  el.sideMeterView.style.height = `${Math.round(size.height)}px`;
}

function applySideMeterDockState(saveSettings = false) {
  if (!el.sideMeterView) return;
  if (state.sideMeterFloating) {
    state.sideMeterCollapsed = false;
    if (el.rfBody && el.sideMeterView.parentElement !== el.rfBody) el.rfBody.appendChild(el.sideMeterView);
    applySideMeterFloatingStyles();
  } else {
    el.sideMeterView.classList.remove("floating-meter");
    el.sideMeterView.style.left = "";
    el.sideMeterView.style.top = "";
    el.sideMeterView.style.width = "";
    el.sideMeterView.style.height = "";
    applySidePaneCollapsedState("meter", state.sideMeterCollapsed);
  }
  if (saveSettings) persistSettings();
  scheduleRender(RENDER_DIRTY_ALL);
}

function undockSideMeterAt(clientX, clientY) {
  if (!el.sideMeterView || !el.rfBody) return;
  const size = getSideMeterFloatingSize();
  state.sideMeterFloating = true;
  state.sideMeterCollapsed = false;
  setSideMeterFloatingPositionFromClient(clientX, clientY, size.width / 2, size.height / 2);
  clearSideDragState();
  applySideMeterDockState(true);
}

function getSideDockListFromPoint(clientX, clientY) {
  if (!Number.isFinite(clientX) || !Number.isFinite(clientY)) return null;
  const hit = document.elementFromPoint(clientX, clientY);
  const hitList = hit ? hit.closest(".side-group-list") : null;
  if (hitList && getSideListNodes().indexOf(hitList) >= 0) return hitList;
  for (const list of getSideListNodes()) {
    const rect = list.getBoundingClientRect();
    if (rect.width <= 0 || rect.height <= 0) continue;
    if (clientX >= rect.left && clientX <= rect.right && clientY >= rect.top && clientY <= rect.bottom) return list;
  }
  const snap = 24;
  let bestList = null;
  let bestDistance = Number.POSITIVE_INFINITY;
  getSidePanelConfigs().forEach((config) => {
    if (!config.panel || state[config.collapsedKey]) return;
    const panelRect = config.panel.getBoundingClientRect();
    if (panelRect.width <= 0 || panelRect.height <= 0) return;
    if (clientX < panelRect.left - snap || clientX > panelRect.right + snap || clientY < panelRect.top || clientY > panelRect.bottom) return;
    [config.topList, config.bottomList].forEach((list) => {
      if (!list) return;
      const rect = list.getBoundingClientRect();
      if (rect.width <= 0 || rect.height <= 0) return;
      const distance = Math.abs(clientY - (rect.top + rect.height / 2));
      if (distance < bestDistance) {
        bestDistance = distance;
        bestList = list;
      }
    });
  });
  return bestList;
}

function moveSideMeterIntoDockList(list, clientY) {
  if (!list || !el.sideMeterView) return false;
  const after = getDragAfterSideGroup(list, clientY);
  if (after) list.insertBefore(el.sideMeterView, after);
  else list.appendChild(el.sideMeterView);
  return true;
}

function showSideMeterDockPreview(list, clientY) {
  if (!moveSideMeterIntoDockList(list, clientY)) return false;
  state.sideMeterFloating = false;
  state.sideMeterCollapsed = false;
  clearSideMeterDockPlaceholder();
  el.sideMeterView.classList.remove("floating-meter", "collapsed");
  el.sideMeterView.style.left = "";
  el.sideMeterView.style.top = "";
  el.sideMeterView.style.width = "";
  el.sideMeterView.style.height = "";
  el.sideMeterView.classList.add("dragging");
  list.classList.add("drag-over");
  scheduleRender(RENDER_DIRTY_READOUTS);
  return true;
}

function showSideMeterFloatingDrag(clientX, clientY, offsetX, offsetY) {
  if (!el.sideMeterView || !el.rfBody) return;
  clearSideMeterDockPlaceholder();
  if (!state.sideMeterFloating) {
    state.sideMeterFloating = true;
    state.sideMeterCollapsed = false;
    if (el.sideMeterView.parentElement !== el.rfBody) el.rfBody.appendChild(el.sideMeterView);
  }
  setSideMeterFloatingPositionFromClient(clientX, clientY, offsetX, offsetY);
  applySideMeterFloatingStyles();
  el.sideMeterView.classList.add("dragging");
  scheduleRender(RENDER_DIRTY_READOUTS);
}

function dockSideMeterToList(list, clientY) {
  if (!list || !el.sideMeterView) return false;
  state.sideMeterFloating = false;
  state.sideMeterCollapsed = false;
  moveSideMeterIntoDockList(list, clientY);
  clearSideDragState();
  applySideMeterDockState(false);
  persistSettings();
  scheduleRender(RENDER_DIRTY_ALL);
  return true;
}

function setupSideMeterFloating() {
  if (!el.sideMeterView) return;
  [el.rfSlot, el.rfWaterfallSlot].forEach((target) => {
    if (!target) return;
    target.addEventListener("dragover", (event) => {
      const dragging = getSideGroupNodes().find((node) => node.classList.contains("dragging"));
      if (dragging !== el.sideMeterView) return;
      event.preventDefault();
      event.dataTransfer.dropEffect = "move";
    });
    target.addEventListener("drop", (event) => {
      const dragging = getSideGroupNodes().find((node) => node.classList.contains("dragging"));
      if (dragging !== el.sideMeterView) return;
      event.preventDefault();
      undockSideMeterAt(event.clientX, event.clientY);
    });
  });
  const resizeHandle = getSideMeterResizeHandle();
  if (resizeHandle) {
    resizeHandle.addEventListener("pointerdown", (event) => {
      if (!state.sideMeterFloating || event.button !== 0) return;
      const startX = event.clientX;
      const startY = event.clientY;
      const startSize = getSideMeterFloatingSize();
      let finished = false;
      const pointerMove = (moveEvent) => {
        moveEvent.preventDefault();
        const nextWidth = clamp(Math.round(startSize.width + moveEvent.clientX - startX), 180, 620);
        const nextHeight = clamp(Math.round(startSize.height + moveEvent.clientY - startY), 80, 260);
        state.sideMeterFloatingWidth = nextWidth;
        state.sideMeterFloatingHeight = nextHeight;
        state.sideMeterFloatingPositionMode = "pixel";
        constrainSideMeterFloatingPosition();
        applySideMeterFloatingStyles();
        scheduleRender(RENDER_DIRTY_READOUTS);
      };
      const pointerEnd = (endEvent) => {
        if (finished) return;
        finished = true;
        window.removeEventListener("pointermove", pointerMove, true);
        window.removeEventListener("pointerup", pointerEnd, true);
        window.removeEventListener("pointercancel", pointerEnd, true);
        resizeHandle.removeEventListener("lostpointercapture", pointerEnd);
        if (endEvent && endEvent.pointerId !== undefined && resizeHandle.releasePointerCapture) {
          try { resizeHandle.releasePointerCapture(endEvent.pointerId); } catch {
          }
        }
        constrainSideMeterFloatingPosition();
        applySideMeterFloatingStyles();
        persistSettings();
        scheduleRender(RENDER_DIRTY_ALL);
      };
      event.preventDefault();
      event.stopPropagation();
      if (resizeHandle.setPointerCapture) resizeHandle.setPointerCapture(event.pointerId);
      window.addEventListener("pointermove", pointerMove, true);
      window.addEventListener("pointerup", pointerEnd, true);
      window.addEventListener("pointercancel", pointerEnd, true);
      resizeHandle.addEventListener("lostpointercapture", pointerEnd);
    });
  }
  el.sideMeterView.addEventListener("pointerdown", (event) => {
    if (!state.sideMeterFloating || event.button !== 0) return;
    if (event.target.closest("button, input, select, textarea, .side-meter-resize-handle")) return;
    const rect = el.sideMeterView.getBoundingClientRect();
    const offsetX = clamp(event.clientX - rect.left, 0, rect.width);
    const offsetY = clamp(event.clientY - rect.top, 0, rect.height);
    let lastClientX = event.clientX;
    let lastClientY = event.clientY;
    let finished = false;
    const pointerMove = (moveEvent) => {
      lastClientX = Number.isFinite(moveEvent.clientX) ? moveEvent.clientX : lastClientX;
      lastClientY = Number.isFinite(moveEvent.clientY) ? moveEvent.clientY : lastClientY;
      moveEvent.preventDefault();
      const dockList = getSideDockListFromPoint(lastClientX, lastClientY);
      if (dockList) showSideMeterDockPreview(dockList, lastClientY);
      else showSideMeterFloatingDrag(lastClientX, lastClientY, offsetX, offsetY);
    };
    const pointerEnd = (endEvent) => {
      if (finished) return;
      finished = true;
      window.removeEventListener("pointermove", pointerMove, true);
      window.removeEventListener("pointerup", pointerEnd, true);
      window.removeEventListener("pointercancel", pointerEnd, true);
      if (endEvent && Number.isFinite(endEvent.clientX)) lastClientX = endEvent.clientX;
      if (endEvent && Number.isFinite(endEvent.clientY)) lastClientY = endEvent.clientY;
      if (endEvent && endEvent.pointerId !== undefined && el.sideMeterView.releasePointerCapture) {
        try { el.sideMeterView.releasePointerCapture(endEvent.pointerId); } catch {
        }
      }
      const dockList = getSideDockListFromPoint(lastClientX, lastClientY);
      if (dockList) dockSideMeterToList(dockList, lastClientY);
      else {
        showSideMeterFloatingDrag(lastClientX, lastClientY, offsetX, offsetY);
        clearSideDragState();
        constrainSideMeterFloatingPosition();
        applySideMeterFloatingStyles();
        persistSettings();
        scheduleRender(RENDER_DIRTY_ALL);
      }
    };
    event.preventDefault();
    el.sideMeterView.classList.add("dragging");
    if (el.sideMeterView.setPointerCapture) el.sideMeterView.setPointerCapture(event.pointerId);
    window.addEventListener("pointermove", pointerMove, true);
    window.addEventListener("pointerup", pointerEnd, true);
    window.addEventListener("pointercancel", pointerEnd, true);
  });
  window.addEventListener("resize", refreshSideMeterFloatingLayout);
  setupSideMeterFloatingResizeObserver();
  applySideMeterDockState(false);
}

function getSidePaneToggleParts(kind) {
  if (kind === "meter") {
    return { pane: el.sideMeterView, header: el.sideMeterView ? el.sideMeterView.querySelector(".view-header") : null, stateKey: "sideMeterCollapsed", label: "meter" };
  }
  if (kind === "audio") {
    return { pane: el.sideAudioView, header: el.sideAudioView ? el.sideAudioView.querySelector(".view-header") : null, stateKey: "sideAudioCollapsed", label: "audio spectrum" };
  }
  return { pane: el.sideLinkView, header: el.sideLinkView ? el.sideLinkView.querySelector(".view-header") : null, stateKey: "sideLinkCollapsed", label: "link quality" };
}

function applySidePaneCollapsedState(kind, collapsed) {
  const parts = getSidePaneToggleParts(kind);
  if (!parts.pane || !parts.header) return;
  parts.pane.classList.toggle("collapsed", collapsed);
  parts.header.setAttribute("aria-expanded", collapsed ? "false" : "true");
  parts.header.setAttribute("aria-label", `${collapsed ? "Restore" : "Minimise"} ${parts.label}`);
  parts.header.title = `${collapsed ? "Restore" : "Minimise"} ${parts.label}`;
}

function toggleSidePane(kind) {
  const parts = getSidePaneToggleParts(kind);
  state[parts.stateKey] = !state[parts.stateKey];
  applySidePaneCollapsedState(kind, state[parts.stateKey]);
  if (!state[parts.stateKey]) enforceSideSoloForGroup(parts.pane);
  persistSettings();
  scheduleRender(RENDER_DIRTY_ALL);
}

function setupSidePaneToggles() {
  ["meter", "audio", "link"].forEach((kind) => {
    const parts = getSidePaneToggleParts(kind);
    if (!parts.header) return;
    parts.header.setAttribute("role", "button");
    parts.header.setAttribute("tabindex", "0");
    parts.header.addEventListener("click", (event) => {
      if (state.sideGroupClickSuppressUntilAt && performance.now() < state.sideGroupClickSuppressUntilAt) return;
      event.preventDefault();
      toggleSidePane(kind);
    });
    parts.header.addEventListener("keydown", (event) => {
      if (event.key !== "Enter" && event.key !== " ") return;
      event.preventDefault();
      toggleSidePane(kind);
    });
  });
  applySidePaneCollapsedState("meter", state.sideMeterCollapsed);
  applySideMeterDockState(false);
  applySidePaneCollapsedState("audio", state.sideAudioCollapsed);
  applySidePaneCollapsedState("link", state.sideLinkCollapsed);
}
;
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
;
"use strict";

function canUsePermission(permission) {
  if (!permission) return true;
  if (state.connected && !state.authenticated) return false;
  if (!state.authenticationRequired) return true;
  return state.authPermissions.has(permission);
}

function canUseTxAudio() {
  return canUsePermission("tx_ptt") && canUsePermission("tx_audio");
}

function showPermissionDenied(permission) {
  const now = performance.now();
  if (state.authLastDeniedAt && now - state.authLastDeniedAt < 600) return;
  state.authLastDeniedAt = now;
  const text = String(permission || "command").trim() || "command";
  log(`Permission denied: ${text}`);
  if (el.authMessage && !el.authModal.hidden) el.authMessage.textContent = `Permission denied: ${text}`;
}
;
"use strict";

function audioRateForCodec() {
  const requested = Math.min(48000, intValue(el.audioRate, 48000));
  if (String(requested) !== el.audioRate.value) el.audioRate.value = String(requested);
  if (el.codec.value === "pcm" && requested === 16000) {
    if (el.audioRate.value !== "48000") el.audioRate.value = "48000";
    return 48000;
  }
  return requested;
}

function getAudioAdaptiveResamplingEnabled() {
  return !!(el.audioAdaptiveResampling && el.audioAdaptiveResampling.checked);
}

function getAudioBufferSettings() {
  const profile = String(el.audioNetworkProfile ? el.audioNetworkProfile.value : "balanced");
  const preset = AUDIO_NETWORK_PROFILES[profile];
  if (preset) {
    return {
      profile,
      startSeconds: preset.startMs / 1000,
      maxSeconds: preset.maxMs / 1000,
      capacitySeconds: preset.capacityMs / 1000
    };
  }
  const startMs = clamp(intValue(el.audioStartBufferMs, 140), 20, 1000);
  const maxMs = clamp(intValue(el.audioMaxBufferMs, Math.max(450, startMs + 80)), startMs + 40, 2500);
  const capacityMs = clamp(intValue(el.audioBufferCapacityMs, Math.max(650, maxMs + 120)), maxMs + 40, 3000);
  if (el.audioStartBufferMs) el.audioStartBufferMs.value = String(startMs);
  if (el.audioMaxBufferMs) el.audioMaxBufferMs.value = String(maxMs);
  if (el.audioBufferCapacityMs) el.audioBufferCapacityMs.value = String(capacityMs);
  return {
    profile: "custom",
    startSeconds: startMs / 1000,
    maxSeconds: maxMs / 1000,
    capacitySeconds: capacityMs / 1000
  };
}

function applyAudioProfileControls(updatePresetValues = true) {
  const profile = String(el.audioNetworkProfile ? el.audioNetworkProfile.value : "balanced");
  const preset = AUDIO_NETWORK_PROFILES[profile];
  const custom = !preset;
  if (preset && updatePresetValues) {
    el.audioStartBufferMs.value = String(preset.startMs);
    el.audioMaxBufferMs.value = String(preset.maxMs);
    el.audioBufferCapacityMs.value = String(preset.capacityMs);
  }
  [el.audioStartBufferMs, el.audioMaxBufferMs, el.audioBufferCapacityMs].forEach((node) => {
    if (node) node.disabled = !custom;
  });
  if (state.audioOut) state.audioOut.applySettings();
}

function opusFrameMsValue() {
  return normalizeOpusFrameMs(floatValue(el.opusFrameMs, 20));
}

function opusPacketSamplesFor(rate, frameMs) {
  return Math.max(1, Math.round(rate * normalizeOpusFrameMs(frameMs) / 1000));
}

function syncAudioControlsToCSharp() {
  if (!canUsePermission("change_rx_audio")) return;
  const codec = el.codec.value;
  const isOff = codec === "off";
  const isOpus = codec === "opus";
  const sampleRate = audioRateForCodec();
  if (state.previousAudioCodec !== "opus" && codec === "opus") {
    state.lastPcmPacketSamples = el.packetSamples.value || state.lastPcmPacketSamples || "512";
  }
  if (isOpus) {
    const opusPacketSamples = String(opusPacketSamplesFor(sampleRate, opusFrameMsValue()));
    if ([...el.packetSamples.options].some((option) => option.value === opusPacketSamples)) {
      el.packetSamples.value = opusPacketSamples;
    }
  } else if (state.previousAudioCodec === "opus" && state.lastPcmPacketSamples) {
    el.packetSamples.value = state.lastPcmPacketSamples;
  }
  el.packetSamples.disabled = isOff || isOpus;
  el.opusApplication.disabled = isOff || !isOpus;
  el.opusSignal.disabled = isOff || !isOpus;
  el.opusBandwidth.disabled = isOff || !isOpus;
  el.opusBitrate.disabled = isOff || !isOpus;
  el.opusComplexity.disabled = isOff || !isOpus;
  el.opusFrameMs.disabled = isOff || !isOpus;
  el.opusVbr.disabled = isOff || !isOpus;
  el.opusCvbr.disabled = isOff || !isOpus;
  el.opusFec.disabled = isOff || !isOpus;
  el.opusDtx.disabled = isOff || !isOpus;
  el.opusPacketLoss.disabled = isOff || !isOpus;
  state.previousAudioCodec = codec;
}

function syncConnectionControlsToCSharp() {
  updateReceiverButtons();
}

function displayTimingValue(node) {
  const value = clamp(floatValue(node, Number(node.defaultValue)), Number(node.min), Number(node.max));
  return node === el.displayKeyframe ? Math.trunc(value) : Number(value.toFixed(1));
}

function syncRfControlsToCSharp() {
  if (!canUsePermission("change_display")) return;
  const mode = el.rfMode.value;
  const isIq = mode === "IQ";
  const isDisplay = mode === "Display";
  el.iqRate.disabled = !isIq;
  if (el.rfAverage) el.rfAverage.disabled = !isIq;
  const displayControls = [
    el.displayPixels,
    el.displayRate,
    el.rfWaterfallFramesPerLine,
    el.displayMousewheelZoomStep,
    el.displayFft,
    el.displayWindow,
    el.displayDetector,
    el.displayAverage,
    el.displayMin,
    el.displayMax,
    el.displayAvgTime,
    el.displayAccuracy,
    el.displayKeyframe,
    el.quantBits,
    el.displayOneHz,
    el.displayDelta,
    el.displayBlockDelta,
    el.displayAdaptive
  ];
  displayControls.forEach((node) => { if (node) node.disabled = !isDisplay; });
  if (isDisplay) {
    el.displayBlockDelta.disabled = !el.displayDelta.checked;
    el.displayAdaptive.disabled = !el.displayDelta.checked || !el.displayBlockDelta.checked;
  }
}
;
"use strict";

function sendAudioReconfigureCommands(settings) {
  sendTciCommand("AUDIO_RECONFIGURE_BEGIN");
  sendTciCommand("AUDIO_CODEC", settings.codec);
  sendTciCommand("AUDIO_STREAM_SAMPLE_TYPE", settings.codec === "opus" ? "opus" : "float32");
  if (settings.codec !== "off") {
    sendTciCommand("AUDIO_SAMPLERATE", settings.sampleRate);
    sendTciCommand("AUDIO_STREAM_CHANNELS", settings.channels);
    if (settings.codec === "opus") sendOpusSettings(settings.opus);
    sendTciCommand("AUDIO_STREAM_SAMPLES", settings.packetSamples);
    sendTciCommand("TX_STREAM_AUDIO_BUFFERING", TX_AUDIO_BUFFERING_MS);
  }
  sendTciCommand("AUDIO_RECONFIGURE_END");
}

function restartAudioLikeCSharp() {
  const rx = receiver();
  const settings = getAudioSettingsLikeCSharp();
  resetOpusDiagnostics();
  beginAudioReconfigure(settings, true);
  sendTciCommand("AUDIO_STOP", rx);
  sendAudioReconfigureCommands(settings);
  if (settings.codec !== "off") {
    state.audioRing = new RingBuffer(262144);
    state.opusDecoderStatus = settings.codec === "opus" ? "waiting packets" : "pcm active";
    sendTciCommand("AUDIO_START", rx);
  }
}

const txAudioSettingNodes = new Set();
const audioRestartSettingNodes = new Set();
const opusSettingCommands = new Map();

function initialiseAudioSettingMaps() {
  [
    el.codec,
    el.audioRate,
    el.audioChannels,
    el.packetSamples,
    el.opusApplication,
    el.opusSignal,
    el.opusBandwidth,
    el.opusBitrate,
    el.opusVbr,
    el.opusCvbr,
    el.opusComplexity,
    el.opusFec,
    el.opusDtx,
    el.opusPacketLoss,
    el.opusFrameMs
  ].forEach((node) => txAudioSettingNodes.add(node));
  [el.audioRate, el.audioChannels, el.packetSamples, el.opusFrameMs].forEach((node) => audioRestartSettingNodes.add(node));
  opusSettingCommands.set(el.opusApplication, (settings) => ["AUDIO_OPUS_APPLICATION", settings.opus.application]);
  opusSettingCommands.set(el.opusSignal, (settings) => ["AUDIO_OPUS_SIGNAL", settings.opus.signal]);
  opusSettingCommands.set(el.opusBandwidth, (settings) => ["AUDIO_OPUS_BANDWIDTH", settings.opus.bandwidth]);
  opusSettingCommands.set(el.opusBitrate, (settings) => ["AUDIO_OPUS_BITRATE", settings.opus.bitrate]);
  opusSettingCommands.set(el.opusVbr, (settings) => ["AUDIO_OPUS_VBR", boolText(settings.opus.vbr)]);
  opusSettingCommands.set(el.opusCvbr, (settings) => ["AUDIO_OPUS_CVBR", boolText(settings.opus.cvbr)]);
  opusSettingCommands.set(el.opusComplexity, (settings) => ["AUDIO_OPUS_COMPLEXITY", settings.opus.complexity]);
  opusSettingCommands.set(el.opusFec, (settings) => ["AUDIO_OPUS_FEC", boolText(settings.opus.fec)]);
  opusSettingCommands.set(el.opusDtx, (settings) => ["AUDIO_OPUS_DTX", boolText(settings.opus.dtx)]);
  opusSettingCommands.set(el.opusPacketLoss, (settings) => ["AUDIO_OPUS_PACKET_LOSS", settings.opus.packetLoss]);
}

function resetTxAudioAfterSettingChange(settings) {
  state.txAudioSettings = settings;
  clearTxAudioReconfigureWait();
  if (state.txAudioCapture) state.txAudioCapture.clear();
  if (state.txOpusEncoder) state.txOpusEncoder.reset();
  if (state.txActive && settings.codec !== "off") beginTxAudioReconfigure(settings);
}

function stopAudioForDisabledCodec(rx) {
  if (state.txRequest && state.txRequest.command === "TRX") abortTxAudio("TX stopped because audio codec was turned off");
  resetOpusDiagnostics();
  if (state.audioOut) state.audioOut.clear();
  state.audioRing = new RingBuffer(262144);
  sendTciCommand("AUDIO_STOP", rx);
  state.lastAudioRate = 0;
}

function applyAudioSetting(node) {
  syncAudioControlsToCSharp();
  persistSettings();
  if (node === el.playAudio || node === el.audioAdaptiveResampling) {
    if (state.audioOut) state.audioOut.applySettings(true);
    return;
  }
  if (node === el.useMic) {
    handleUseMicChanged();
    return;
  }
  if (!state.connected || !state.socket || state.socket.readyState !== WebSocket.OPEN) return;
  const rx = receiver();
  const settings = getAudioSettingsLikeCSharp();
  if (txAudioSettingNodes.has(node)) disarmBrowserVox(); // MW0LGE(ai)
  if (txAudioSettingNodes.has(node)) resetTxAudioAfterSettingChange(settings);
  updateBrowserTxControls(); // MW0LGE(ai)
  if (node === el.codec) {
    if (settings.codec === "off") stopAudioForDisabledCodec(rx);
    else restartAudioLikeCSharp();
    return;
  }
  if (settings.codec === "off") return;
  if (audioRestartSettingNodes.has(node)) {
    beginAudioReconfigure(settings, true);
    sendAudioReconfigureCommands(settings);
    state.audioRing = new RingBuffer(262144);
    return;
  }
  if (settings.codec !== "opus") return;
  const commandBuilder = opusSettingCommands.get(node);
  if (!commandBuilder) return;
  beginAudioReconfigure(settings, false);
  sendTciCommand(...commandBuilder(settings));
}

const displaySettingCommands = new Map();

function initialiseDisplaySettingCommands() {
  displaySettingCommands.set(el.displayPixels, (rx) => [["DISPLAY_PIXELS", [rx, intValue(el.displayPixels, 512)]]]);
  displaySettingCommands.set(el.displayRate, (rx) => [["DISPLAY_FRAMERATE", [rx, intValue(el.displayRate, 30)]]]);
  displaySettingCommands.set(el.displayFft, (rx) => [["DISPLAY_FFTSIZE", [rx, intValue(el.displayFft, 65536)]]]);
  displaySettingCommands.set(el.displayWindow, (rx) => [["DISPLAY_WINDOW", [rx, intValue(el.displayWindow, 2)]]]);
  displaySettingCommands.set(el.displayDetector, (rx) => [["DISPLAY_DETECTOR", [rx, intValue(el.displayDetector, 0)]]]);
  displaySettingCommands.set(el.displayAverage, (rx) => [["DISPLAY_AVERAGING", [rx, intValue(el.displayAverage, 3)]]]);
  displaySettingCommands.set(el.displayAvgTime, (rx) => [["DISPLAY_AVERAGE_TIME", [rx, displayTimingValue(el.displayAvgTime).toFixed(1)]]]);
  displaySettingCommands.set(el.displayOneHz, (rx) => [["DISPLAY_ONE_HZ", [rx, boolText(el.displayOneHz.checked)]]]);
  displaySettingCommands.set(el.displayDelta, (rx) => [
    ["DISPLAY_DELTA_MODE", [rx, boolText(el.displayDelta.checked)]],
    ["DISPLAY_BLOCK_DELTA_MODE", [rx, boolText(el.displayDelta.checked && el.displayBlockDelta.checked)]],
    ["DISPLAY_ADAPTIVE_BLOCKS", [rx, boolText(el.displayDelta.checked && el.displayBlockDelta.checked && el.displayAdaptive.checked)]]
  ]);
  displaySettingCommands.set(el.displayBlockDelta, (rx) => [
    ["DISPLAY_BLOCK_DELTA_MODE", [rx, boolText(el.displayDelta.checked && el.displayBlockDelta.checked)]],
    ["DISPLAY_ADAPTIVE_BLOCKS", [rx, boolText(el.displayDelta.checked && el.displayBlockDelta.checked && el.displayAdaptive.checked)]]
  ]);
  displaySettingCommands.set(el.displayAccuracy, (rx) => [["DISPLAY_ACCURACY_MODE", [rx, clamp(intValue(el.displayAccuracy, 2), 0, 5)]]]);
  displaySettingCommands.set(el.displayAdaptive, (rx) => [["DISPLAY_ADAPTIVE_BLOCKS", [rx, boolText(el.displayDelta.checked && el.displayBlockDelta.checked && el.displayAdaptive.checked)]]]);
  displaySettingCommands.set(el.displayKeyframe, (rx) => [["DISPLAY_KEYFRAME_INTERVAL", [rx, displayTimingValue(el.displayKeyframe)]]]);
  displaySettingCommands.set(el.quantBits, (rx) => [["DISPLAY_QUANT_BITS", [rx, clamp(intValue(el.quantBits, 7), 6, 8)]]]);
}

function sendDisplaySettingCommand(node) {
  if (node === el.displayMin || node === el.displayMax) {
    sendDisplayDbmRange(floatValue(el.displayMin, -115), floatValue(el.displayMax, -60), true);
    return;
  }
  const commandBuilder = displaySettingCommands.get(node);
  if (!commandBuilder) return;
  for (const command of commandBuilder(receiver())) sendTciCommand(command[0], command[1]);
}

function applyRfSetting(node) {
  if (!canUsePermission("change_display")) return;
  if (node === el.displayAvgTime || node === el.displayKeyframe) node.value = String(displayTimingValue(node));
  persistSettings();
  syncRfControlsToCSharp();
  if (node === el.rfWaterfallFramesPerLine) {
    state.rfWaterfallFrameCounter = 0;
    return;
  }
  if (node === el.rfAverage) {
    resetRfAveragingState();
    return;
  }
  if (!state.connected || !state.socket || state.socket.readyState !== WebSocket.OPEN) return;
  if (node === el.rfMode) {
    startRf();
    return;
  }
  if (el.rfMode.value === "Off") return;
  if (!state.rfActive) {
    startRf();
    return;
  }
  if (node === el.iqRate) {
    if (state.activeRfMode === "IQ") {
      resetRfAveragingState();
      state.iqRing = new ComplexRingBuffer(262144);
      state.lastRfSpectrum = new Float32Array(0);
      invalidateRfSpectrumScale();
      state.lastIqRate = 0;
      sendTciCommand("IQ_STOP", receiver());
      sendTciCommand("IQ_SAMPLERATE", intValue(el.iqRate, 96000));
      sendTciCommand("IQ_START", receiver());
    }
    return;
  }
  if (state.activeRfMode !== el.rfMode.value) {
    startRf();
    return;
  }
  if (state.activeRfMode === "Display") sendDisplaySettingCommand(node);
}
;
"use strict";

function handleUseMicChanged() {
  persistSettings();
  updateBrowserTxControls(); // MW0LGE(ai)
  if (!el.useMic || !el.useMic.checked) {
    if (state.txRequest && state.txRequest.command === "TRX") finishTxRequest();
    stopTxAudioCapture();
    return;
  }
  if (state.connected && state.socket && state.socket.readyState === WebSocket.OPEN && canUseTxAudio()) {
    ensureTxMicCapture("option").catch(() => undefined);
  }
}

function addEvents(node, eventNames, handler, options) {
  if (!node) return;
  for (const eventName of eventNames) node.addEventListener(eventName, handler, options);
}

function addKeyboardActivation(node, handler) {
  if (!node) return;
  node.addEventListener("keydown", (event) => {
    if (event.key === "Enter" || event.key === " ") handler(event);
  });
}

function hookOverlayPopupButton(node, channelIndex, pointerHandler, clickHandler, keyHandler) {
  if (!node) return;
  node.addEventListener("pointerup", (event) => pointerHandler(channelIndex, event));
  node.addEventListener("click", (event) => clickHandler(channelIndex, event));
  addKeyboardActivation(node, (event) => keyHandler(channelIndex, event));
}

function hookOverlayEvents(channelIndex) {
  const refs = getOverlayRefs(channelIndex);
  [refs.panel, refs.frequency, refs.modeText, refs.modePopup, refs.bandPopup, refs.stateRow, refs.splitButton, refs.agcButton, refs.agcPopup, refs.audioButton, refs.audioPopup, refs.dspButton, refs.dspPopup, refs.dspStates, refs.stepButton, refs.stepPopup].filter(Boolean).forEach((node) => {
    addEvents(node, ["pointerdown", "pointerup", "click", "dblclick", "wheel", "contextmenu"], stopOverlayPointerEvent, { passive: false });
  });

  refs.frequency.addEventListener("click", (event) => {
    if (shouldBeginOverlayFrequencyEdit(event)) beginOverlayFrequencyEdit(channelIndex, event);
    else changeOverlayFrequencyDigit(event, channelIndex, 1);
  });
  refs.frequency.addEventListener("contextmenu", (event) => changeOverlayFrequencyDigit(event, channelIndex, -1));
  refs.frequency.addEventListener("wheel", (event) => wheelOverlayFrequency(event, channelIndex), { passive: false });
  refs.frequency.addEventListener("keydown", (event) => {
    if (refs.frequency.dataset.editing === "1") {
      if (event.key === "Enter") {
        event.preventDefault();
        stopOverlayPointerEvent(event);
        finishOverlayFrequencyEdit(channelIndex, true);
      } else if (event.key === "Escape") {
        event.preventDefault();
        stopOverlayPointerEvent(event);
        finishOverlayFrequencyEdit(channelIndex, false);
      }
      return;
    }
    if (event.key === "Enter" || event.key === " ") beginOverlayFrequencyEdit(channelIndex, event);
  });
  refs.frequency.addEventListener("blur", () => finishOverlayFrequencyEdit(channelIndex, true));
  refs.panel.addEventListener("pointerleave", () => {
    releaseRfOverlayPlacement(channelIndex);
    scheduleRender();
  });
  hookOverlayPopupButton(refs.modeText, channelIndex, toggleModePopupFromPointer, toggleModePopupFromClick, toggleModePopup);
  hookOverlayPopupButton(refs.agcButton, channelIndex, toggleAgcPopupFromPointer, toggleAgcPopupFromClick, toggleAgcPopup);
  hookOverlayPopupButton(refs.audioButton, channelIndex, toggleAudioPopupFromPointer, toggleAudioPopupFromClick, toggleAudioPopup);
  hookOverlayPopupButton(refs.dspButton, channelIndex, toggleDspPopupFromPointer, toggleDspPopupFromClick, toggleDspPopup);
  hookOverlayPopupButton(refs.stepButton, channelIndex, toggleStepPopupFromPointer, toggleStepPopupFromClick, toggleStepPopup);
  refs.stateRow.addEventListener("pointerup", (event) => {
    const target = closestEventElement(event, "[data-action]");
    if (!target || target.dataset.action !== "band") return;
    if (!requireUiPermission("change_frequency")) return;
    toggleBandPopupFromPointer(channelIndex, event);
  });
  refs.stateRow.addEventListener("click", (event) => handleOverlayStateAction(event, channelIndex, false));
  refs.stateRow.addEventListener("keydown", (event) => handleOverlayStateAction(event, channelIndex, true));
  refs.splitButton.addEventListener("click", toggleSplit);
  addKeyboardActivation(refs.splitButton, toggleSplit);
  refs.smeter.addEventListener("pointerup", (event) => {
    if (!isPrimaryOverlayPointerEvent(event)) return;
    state.overlayPopupClickSuppressUntilAt[getOverlayPopupSuppressKey("smeter", channelIndex)] = performance.now() + 450;
    toggleSMeterDisplayMode(event);
  });
  refs.smeter.addEventListener("click", (event) => {
    const key = getOverlayPopupSuppressKey("smeter", channelIndex);
    if (state.overlayPopupClickSuppressUntilAt[key] && performance.now() < state.overlayPopupClickSuppressUntilAt[key]) {
      stopOverlayPointerEvent(event);
      return;
    }
    toggleSMeterDisplayMode(event);
  });
  addKeyboardActivation(refs.smeter, toggleSMeterDisplayMode);
}

function handleOverlayStateAction(event, channelIndex, keyboardOnly) {
  const target = closestEventElement(event, "[data-action]");
  if (!target) return;
  if (keyboardOnly && event.key !== "Enter" && event.key !== " ") return;
  stopOverlayPointerEvent(event);
  if (target.dataset.action === "band") {
    if (!requireUiPermission("change_frequency")) return;
    if (keyboardOnly) toggleBandPopup(channelIndex, event);
    else toggleBandPopupFromClick(channelIndex, event);
  }
  if (target.dataset.action === "ctun") toggleCtun(event);
  if (target.dataset.action === "split") toggleSplit(event);
  if (target.dataset.action === "collapse") toggleOverlayCollapsed(channelIndex, event);
}

function hookRfCanvasEvents(node) {
  if (!node) return;
  node.addEventListener("pointerdown", rfPointerDown);
  node.addEventListener("pointermove", rfPointerMove);
  node.addEventListener("pointerup", rfPointerUp);
  node.addEventListener("pointercancel", rfPointerUp);
  node.addEventListener("pointerleave", rfPointerLeave);
  node.addEventListener("wheel", rfWheel, { passive: false });
  node.addEventListener("dblclick", rfDoubleClick);
  node.addEventListener("contextmenu", (event) => event.preventDefault());
}

function hookEvents() {
  el.connectButton.addEventListener("click", connect);
  el.disconnectButton.addEventListener("click", disconnect);
  if (el.authForm) {
    el.authForm.addEventListener("submit", (event) => {
      event.preventDefault();
      sendAuthenticationPincode();
    });
  }
  if (el.authCancelButton) el.authCancelButton.addEventListener("click", disconnect);
  el.audioUnlockButton.addEventListener("click", () => state.audioOut.unlock());
  if (el.setFrequencyButton) el.setFrequencyButton.addEventListener("click", setFrequency);
  el.pttButton.addEventListener("click", togglePtt);
  if (el.tuneButton) el.tuneButton.addEventListener("click", toggleTune);
  if (el.twoToneButton) el.twoToneButton.addEventListener("click", toggleTwoTone);
  if (el.monButton) el.monButton.addEventListener("click", toggleMon);
  if (el.psaButton) el.psaButton.addEventListener("click", togglePureSignalAuto);
  if (el.duplexButton) el.duplexButton.addEventListener("click", toggleDuplex);
  setupTxControlEvents();
  el.clearLogButton.addEventListener("click", () => { el.log.value = ""; });
  if (el.showDebugRibbon) {
    const syncDebugRibbonSetting = () => syncDebugRibbonVisibility(true);
    el.showDebugRibbon.addEventListener("input", syncDebugRibbonSetting);
    el.showDebugRibbon.addEventListener("change", syncDebugRibbonSetting);
    requestAnimationFrame(() => syncDebugRibbonVisibility(false));
  }
  setupSideControlsToggle();
  setupBrowserAudioControls();
  if (el.rx1Button) el.rx1Button.addEventListener("click", () => switchReceiver(0));
  if (el.rx2Button) el.rx2Button.addEventListener("click", () => switchReceiver(1));
  setupSideGroupReordering();
  setupSideGroupSplitter();
  setupSidePaneToggles();
  el.audioNetworkProfile.addEventListener("change", () => {
    applyAudioProfileControls(true);
    persistSettings();
  });
  [el.audioStartBufferMs, el.audioMaxBufferMs, el.audioBufferCapacityMs].forEach((node) => {
    node.addEventListener("change", () => {
      if (el.audioNetworkProfile.value !== "custom") return;
      applyAudioProfileControls(false);
      persistSettings();
    });
  });

  [
    el.audioRate,
    el.audioChannels,
    el.packetSamples,
    el.codec,
    el.playAudio,
    el.useMic,
    el.audioAdaptiveResampling,
    el.opusApplication,
    el.opusSignal,
    el.opusBandwidth,
    el.opusBitrate,
    el.opusComplexity,
    el.opusFrameMs,
    el.opusVbr,
    el.opusCvbr,
    el.opusFec,
    el.opusDtx,
    el.opusPacketLoss
  ].forEach((node) => node.addEventListener("change", () => applyAudioSetting(node)));

  [
    el.rfMode,
    el.iqRate,
    el.rfAverage,
    el.displayPixels,
    el.displayRate,
    el.rfWaterfallFramesPerLine,
    el.displayFft,
    el.displayWindow,
    el.displayDetector,
    el.displayAverage,
    el.displayMin,
    el.displayMax,
    el.displayAvgTime,
    el.displayAccuracy,
    el.displayKeyframe,
    el.quantBits,
    el.displayOneHz,
    el.displayDelta,
    el.displayBlockDelta,
    el.displayAdaptive
  ].forEach((node) => node.addEventListener("change", () => applyRfSetting(node)));

  el.mode.addEventListener("change", () => {
    persistSettings();
    if (state.connected) setMode();
  });
  el.sensorsSmeter.addEventListener("change", applySensorsSmeterSetting);
  [el.sideMeterAvgButton, el.sideMeterPkButton, el.sideMeterBinButton].forEach((button) => {
    if (!button) return;
    button.addEventListener("click", (event) => {
      event.stopPropagation();
      setSmeterSignalSource(button.dataset.smeterSource);
    });
  });
  syncSideMeterSourceButtons();
  el.timeToReturn.addEventListener("change", applyTimeToReturnSetting);

  OVERLAY_CHANNELS.forEach((channelIndex) => hookOverlayEvents(channelIndex));
  document.addEventListener("pointerdown", (event) => {
    const refsA = getOverlayRefs(0);
    const refsB = getOverlayRefs(1);
    if ((refsA.panel && refsA.panel.contains(event.target)) || (refsB.panel && refsB.panel.contains(event.target))) return;
    hideAllOverlayPopups();
  });

  document.querySelectorAll("input, select").forEach((node) => node.addEventListener("change", persistSettings));
  document.querySelectorAll("details.section").forEach((node) => {
    node.addEventListener("toggle", () => {
      enforceSideSoloForGroup(node);
      persistSettings();
    });
  });
  hardenClickableTextTargets();
  setupSideGroupContextMenu();
  setupSideMeterFloating();
  if (el.bandplanRegion) el.bandplanRegion.addEventListener("change", resetBandplanToSelectedDefaults);
  if (el.bandplanUkDefaultsButton) el.bandplanUkDefaultsButton.addEventListener("click", resetBandplanToSelectedDefaults);
  document.querySelectorAll("[data-band-key]").forEach((button) => {
    button.addEventListener("click", () => tuneToBand(button.dataset.bandKey || ""));
  });
  window.addEventListener("resize", () => scheduleRender(RENDER_DIRTY_ALL));
  document.addEventListener("visibilitychange", () => {
    if (document.hidden) disarmBrowserVox(); // MW0LGE(ai)
    if (!document.hidden && state.renderDirtyFlags) scheduleRender(RENDER_DIRTY_ALL);
  });
  window.addEventListener("pagehide", stopTxAudioForPageExit);
  window.addEventListener("beforeunload", stopTxAudioForPageExit);
  el.audioCanvas.addEventListener("pointerdown", audioPointerDown);
  el.audioCanvas.addEventListener("pointermove", audioPointerMove);
  el.audioCanvas.addEventListener("pointerup", audioPointerUp);
  el.audioCanvas.addEventListener("pointercancel", audioPointerUp);
  [el.rfCanvas, el.rfFrequencyCanvas, el.rfWaterfallOverlay].forEach(hookRfCanvasEvents);
}
;
"use strict";

document.getElementById("licenceLink").addEventListener("click", (event) => {
  const modal = document.getElementById("licenceModal");
  if (!modal || !modal.showModal) return;
  event.preventDefault();
  modal.showModal();
});
;
"use strict";

function parsePermissionCsv(args) {
  return String(args || "")
    .split(",")
    .map((item) => item.trim().toLowerCase())
    .filter((item) => item.length > 0);
}

function sendAuthenticationPincode() {
  if (!state.socket || state.socket.readyState !== WebSocket.OPEN) return false;
  const code = el.authAccessCode ? el.authAccessCode.value : "";
  if (!code) {
    if (el.authMessage) el.authMessage.textContent = "Enter the access code.";
    return false;
  }
  if (el.authSubmitButton) el.authSubmitButton.disabled = true;
  if (el.authMessage) el.authMessage.textContent = "Checking access code...";
  const message = makeTciCommand("AUTHENTICATION_PINCODE", code);
  sendRawCommand(message, false);
  if (el.authAccessCode) el.authAccessCode.value = "";
  return true;
}

function configureInitialStreamsOnce() {
  if (!state.authenticated || state.initialStreamsConfigured) return;
  state.initialStreamsConfigured = true;
  configureInitialStreams();
  requestMicAfterConnect();
}

function requestMicAfterConnect() {
  if (!el.useMic || !el.useMic.checked) return;
  if (!canUseTxAudio()) return;
  ensureTxMicCapture("connect").catch(() => undefined);
}

function completeAuthenticationIfReady() {
  if (!state.authenticationRequired) {
    state.authenticated = true;
  } else {
    if (!state.authenticationOkReceived || !state.authPermissionsReceived) return false;
    state.authenticated = true;
  }
  setStatus("Connected");
  setStream("Authenticated");
  refreshPermissionUi();
  configureInitialStreamsOnce();
  return true;
}

function handleAuthenticationCommand(command, args) {
  switch (command) {
    case "READY":
      if (!state.authenticated && !state.authenticationRequired) completeAuthenticationIfReady();
      state.radioReady = state.authenticated;
      updateRadioControlButtons();
      return true;
    case "AUTHENTICATION_REQUIRED":
      state.radioReady = false;
      state.authenticationRequired = String(args || "true").trim().toLowerCase() !== "false";
      state.authenticated = !state.authenticationRequired;
      state.authenticationOkReceived = false;
      state.authPermissionsReceived = false;
      state.authPermissions = new Set();
      state.authPermissionText = "";
      if (state.authenticationRequired) {
        clearProcessingRequests(); // MW0LGE(ai)
        state.processing.clear(); // MW0LGE(ai)
        state.initialStreamsConfigured = false;
        finishTxRequest(false);
        stopTxAudioCapture();
        setStatus("Authentication required");
        setStream("Login required");
        showAuthenticationDialog("Enter the access code to continue.");
        refreshPermissionUi();
      } else {
        hideAuthenticationDialog();
        completeAuthenticationIfReady();
      }
      return true;
    case "AUTHENTICATION_OK":
      state.authenticationOkReceived = true;
      state.authenticated = !state.authenticationRequired;
      hideAuthenticationDialog();
      setStatus("Connected");
      setStream("Waiting for permissions");
      log("Authentication accepted");
      completeAuthenticationIfReady();
      return true;
    case "AUTHENTICATION_FAIL": {
      state.authenticationOkReceived = false;
      state.authPermissionsReceived = false;
      state.authenticated = false;
      const attemptsLeft = Number.parseInt(args, 10);
      const suffix = Number.isFinite(attemptsLeft) ? ` ${attemptsLeft} attempt${attemptsLeft === 1 ? "" : "s"} left.` : "";
      showAuthenticationDialog(`Access code rejected.${suffix}`);
      if (el.authSubmitButton) el.authSubmitButton.disabled = false;
      return true;
    }
    case "AUTHENTICATION_LOCKED": {
      state.authenticationOkReceived = false;
      state.authPermissionsReceived = false;
      state.authenticated = false;
      const seconds = Math.max(0, Number.parseInt(args, 10) || 0);
      showAuthenticationDialog(`Too many failed attempts. Try again in ${seconds} second${seconds === 1 ? "" : "s"}.`);
      if (el.authAccessCode) el.authAccessCode.disabled = true;
      if (el.authSubmitButton) el.authSubmitButton.disabled = true;
      return true;
    }
    case "AUTHENTICATION_PERMISSIONS": {
      const permissions = new Set(parsePermissionCsv(args));
      const allowMic = permissions.has("tx_ptt") && permissions.has("tx_audio");
      const request = state.txRequest;
      if (request && (!permissions.has(request.permission) || (request.command === "TRX" && !allowMic))) finishTxRequest();
      if (state.txAudioCapture && !allowMic) stopTxAudioCapture();
      state.authPermissions = permissions;
      state.authPermissionText = Array.from(state.authPermissions).join(",");
      state.authPermissionsReceived = true;
      completeAuthenticationIfReady();
      return true;
    }
    case "PERMISSION_DENIED": {
      const permission = args.trim().toLowerCase();
      if (["tx_ptt", "tx_settings", "change_rx_dsp"].includes(permission)) {
        clearProcessingRequests(); // MW0LGE(ai) Revert to confirmed settings after a refused write.
        updateProcessingControls();
      }
      const request = state.txRequest;
      if (request && request.permission === permission) finishTxRequest(request.confirmed);
      if (permission === "tx_audio" && request && request.command === "TRX") finishTxRequest();
      if (permission === "tx_audio" || permission === "tx_ptt") {
        stopTxAudioCapture();
        if (state.authPermissions.delete(permission)) {
          state.authPermissionText = Array.from(state.authPermissions).join(",");
          refreshPermissionUi();
        }
      }
      showPermissionDenied(args || "command");
      return true;
    }
    default:
      return false;
  }
}
;
"use strict";

function handleText(text) {
  let start = 0;
  while (start < text.length) {
    let end = text.indexOf(";", start);
    if (end < 0) end = text.length;
    const part = text.slice(start, end).trim();
    start = end + 1;
    if (!part) continue;
    if (part.toLowerCase() === "rt") {
      updateRoundTripTime();
      continue;
    }
    const colon = part.indexOf(":");
    const command = colon >= 0 ? part.slice(0, colon).trim().toUpperCase() : part.toUpperCase();
    const args = colon >= 0 ? part.slice(colon + 1).trim() : "";
    if (handleAuthenticationCommand(command, args)) continue;
    handleCommand(command, args);
  }
}

function handleCommand(command, args) {
  if (dispatchTciCommand(command, args)) return;
  if (!command.startsWith("AUDIO_") && !command.startsWith("DISPLAY_")) {
    log(`${command}${args ? ":" + args : ""};`);
  }
}

function handleAudioSamplerate(command, args) {
  state.lastAudioRate = Number.parseInt(args, 10) || state.lastAudioRate;
}

function handleAudioCodec(command, args) {
  state.opusDecoderStatus = `codec ${args || el.codec.value}`;
}

function handleAudioStreamSampleType(command, args) {
  state.opusDecoderStatus = `type ${args || "-"}`;
}

function handleAudioOpusSetting(command, args) {
  state.opusDecoderStatus = `${command.replace("AUDIO_OPUS_", "").toLowerCase()} ${args || "-"}`;
}

function handleIqSamplerate(command, args) {
  state.lastIqRate = Number.parseInt(args, 10) || state.lastIqRate;
}

function parseDisplayDbmRange(args, fromStart = false) {
  if (fromStart && canUsePermission("change_display")) return;
  const p = args.split(",");
  const rxIndex = Number.parseInt(p[0], 10);
  const minDb = Number.parseFloat(p[fromStart ? 9 : 1]);
  const maxDb = Number.parseFloat(p[fromStart ? 10 : 2]);
  if (Number.isFinite(rxIndex) && Number.isFinite(minDb) && Number.isFinite(maxDb)) {
    updateStoredReceiverState(rxIndex, (target, isActive) => {
      if (isActive) {
        if (fromStart || !shouldIgnoreDisplayDbmEcho(minDb, maxDb)) applyDisplayDbmRangeFromServerOrLocal(minDb, maxDb);
      } else {
        const normalized = normalizeDisplayDbmRange(minDb, maxDb);
        target.activeDisplayMinDbm = normalized.minDb;
        target.activeDisplayMaxDbm = normalized.maxDb;
      }
    });
  }
}

function parseDds(args) {
  const p = args.split(",");
  const rxIndex = Number.parseInt(p[0], 10);
  const frequency = Number.parseInt(p[1], 10);
  if (!Number.isFinite(rxIndex) || !Number.isFinite(frequency)) return;
  const clamped = Math.max(0, Math.round(frequency));
  const active = updateStoredReceiverState(rxIndex, (target, isActive) => {
    target.serverDdsHz = clamped;
    target.hasServerDdsFrequency = true;
    target.centreHz = clamped;
    target.hasDdsFrequency = true;
    if (isActive) {
      if (isPendingDisplayRecenterFrequency(frequency)) clearPendingDisplayRecenter(frequency);
      syncLegacyFrequencyStateFromServer(channel());
    } else {
      syncStoredReceiverLegacyFrequency(target, 0);
    }
  });
  if (rxIndex === 1) {
    syncRx2LegacyFrequencyFromReceiverState();
  }
  if (active || rxIndex === 1) scheduleRender(RENDER_DIRTY_RF);
}

function normalizeReceiverVfoChannel(rxIndex, channelIndex) {
  if (rxIndex === 1) return 0;
  return Number.isFinite(channelIndex) ? channelIndex : 0;
}

function parseVfo(args) {
  const p = args.split(",");
  const rxIndex = Number.parseInt(p[0], 10);
  const rawChannelIndex = p.length > 2 ? Number.parseInt(p[1], 10) : 0;
  const channelIndex = normalizeReceiverVfoChannel(rxIndex, rawChannelIndex);
  const frequency = Number.parseInt(p.length > 2 ? p[2] : p[1], 10);
  if (!Number.isFinite(rxIndex) || !Number.isFinite(frequency)) return;
  const clamped = Math.max(0, Math.round(frequency));
  const active = updateStoredReceiverState(rxIndex, (target, isActive) => {
    const validChannel = Number.isFinite(channelIndex) && channelIndex >= 0 && channelIndex < target.serverVfoByChannel.length;
    if (validChannel) {
      target.serverVfoByChannel[channelIndex] = clamped;
      target.hasServerVfoByChannel[channelIndex] = true;
    }
    if (channelIndex === 0) {
      target.serverVfoHz = clamped;
      target.hasServerVfoFrequency = true;
    }
    if (isActive) syncLegacyFrequencyStateFromServer(channelIndex);
    else syncStoredReceiverLegacyFrequency(target, channelIndex);
  });
  if (rxIndex === 1) {
    syncRx2LegacyFrequencyFromReceiverState();
  }
  if (active || rxIndex === 1) {
    if (active && isDdsFrequencyDragActiveForChannel(channelIndex)) scheduleRender(RENDER_DIRTY_RF | RENDER_DIRTY_OVERLAY | RENDER_DIRTY_READOUTS);
    else scheduleRender(RENDER_DIRTY_AUDIO);
  }
}

function parseIf(args) {
  const p = args.split(",");
  const rxIndex = Number.parseInt(p[0], 10);
  const rawChannelIndex = p.length > 2 ? Number.parseInt(p[1], 10) : 0;
  const channelIndex = normalizeReceiverVfoChannel(rxIndex, rawChannelIndex);
  const offset = Number.parseInt(p.length > 2 ? p[2] : p[1], 10);
  if (!Number.isFinite(rxIndex) || !Number.isFinite(offset)) return;
  const rounded = Math.round(offset);
  const active = updateStoredReceiverState(rxIndex, (target, isActive) => {
    ensureReceiverStateStructure(target);
    const validChannel = Number.isFinite(channelIndex) && channelIndex >= 0 && channelIndex < target.serverIfOffsetByChannel.length;
    if (validChannel) {
      target.serverIfOffsetByChannel[channelIndex] = rounded;
      target.hasServerIfOffsetByChannel[channelIndex] = true;
      const channelState = ensureReceiverChannelStateSnapshot(target, channelIndex);
      if (channelState) {
        channelState.serverIfOffsetHz = rounded;
        channelState.hasServerIfOffset = true;
      }
    }
    if ((isActive && channelIndex === channel()) || (!isActive && channelIndex === 0)) {
      target.serverIfOffsetHz = rounded;
      target.hasServerIfOffset = true;
    }
    if (isActive) syncLegacyFrequencyStateFromServer(channelIndex);
    else syncStoredReceiverLegacyFrequency(target, channelIndex);
  });
  if (rxIndex === 1) {
    syncRx2LegacyFrequencyFromReceiverState();
  }
  if (active || rxIndex === 1) scheduleRender();
}

function alignActiveVfoToCurrentDds() {
  const frequencyState = getServerDisplayFrequencyState(channel());
  if (!frequencyState.hasDds || frequencyState.ddsHz <= 0) return false;
  syncLegacyFrequencyStateFromServer(channel());
  el.frequency.value = String(frequencyState.vfoHz || frequencyState.ddsHz);
  return true;
}

function syncRx2LegacyFrequencyFromReceiverState() {
  const frequencyState = getReceiverDisplayFrequencyState(1, 0);
  state.rx2CentreHz = frequencyState.ddsHz;
  state.rx2TunedHz = frequencyState.vfoHz;
  state.rx2IfOffsetHz = frequencyState.ifOffsetHz;
  state.hasRx2DdsFrequency = frequencyState.hasDds;
  state.hasRx2VfoFrequency = frequencyState.hasVfo;
  state.hasRx2IfOffset = frequencyState.hasIf;
}

function getRadioModelMaxPowerWatts(deviceName) {
  const key = String(deviceName || "").trim().toUpperCase().replace(/[\s-]+/g, "_");
  const watts = RADIO_MODEL_POWER_WATTS[key];
  return Number.isFinite(watts) && watts > 0 ? watts : DEFAULT_TX_POWER_MAX_WATTS;
}

function parseDevice(args) {
  const deviceName = String(args || "").split(",")[0].trim();
  if (!deviceName) return;
  state.deviceName = deviceName;
  state.radioModelMaxPowerWatts = getRadioModelMaxPowerWatts(deviceName);
  scheduleRender(RENDER_DIRTY_READOUTS);
}

function parseTxSensors(args) {
  if (!isSensorsSmeterEnabled()) return;
  const p = args.split(",").map((part) => part.trim());
  if (p.length < 5) return;
  const rxIndex = Number.parseInt(p[0], 10);
  const micDbm = Number.parseFloat(p[1]);
  const rmsWatts = Number.parseFloat(p[2]);
  const peakWatts = Number.parseFloat(p[3]);
  const swr = Number.parseFloat(p[4]);
  if (!Number.isFinite(rxIndex)) return;
  const now = performance.now();
  const active = updateStoredReceiverState(rxIndex, (target) => {
    target.hasTxSensors = Number.isFinite(rmsWatts) || Number.isFinite(peakWatts) || Number.isFinite(swr);
    if (Number.isFinite(micDbm)) target.txSensorsMicDbm = micDbm;
    if (Number.isFinite(rmsWatts)) target.txSensorsRmsWatts = Math.max(0, rmsWatts);
    if (Number.isFinite(peakWatts)) target.txSensorsPeakWatts = Math.max(0, peakWatts);
    if (Number.isFinite(swr)) target.txSensorsSwr = Math.max(0, swr);
    target.txSensorsLastAt = now;
  });
  if (active || rxIndex === getSideMeterTxReceiverIndex()) scheduleRender(RENDER_DIRTY_READOUTS);
}

// Thetis reports the end on the current TX VFO, which may differ from the start.
function txStatusReceiver(rx, enabled, key) {
  if (enabled || !state.radioReady) return rx;
  const other = rx === 0 ? 1 : 0;
  const previous = state.receivers[other];
  if (!previous || !previous[key]) return rx;
  const release = state.txRelease;
  if (release && release.rx === other && release.stopRx === rx) return other;
  return state.hasTxRouting && rx === state.txReceiverIndex && state.previousTxReceiver === other ? other : rx;
}

function parseTrx(args) {
  const p = args.split(",");
  const rx = Number.parseInt(p[0], 10);
  if (!Number.isFinite(rx) || p.length <= 1) return;
  const txActive = /^true$/i.test(p[1]);
  const rxIndex = txStatusReceiver(rx, txActive, "txActive");
  if (txActive && state.hasTxRouting && rxIndex !== state.txReceiverIndex) {
    const routed = state.receivers[state.txReceiverIndex];
    if (routed && routed.txActive) return;
  }
  const wasTxDbmBank = rxIndex === receiver() ? isTxDisplayDbmBankActive() : false;
  let txStateChanged = false;
  const active = updateStoredReceiverState(rxIndex, (target, isActive) => {
    txStateChanged = target.txActive !== txActive;
    // When joining during MOX, Thetis disables both receivers and later re-enables only the other one.
    if (txActive && !target.txActive && state.radioReady) target.txDisabledAtStartup = false;
    if (!txActive && target.txDisabledAtStartup) {
      if (target.txActive && (rxIndex === 0 || state.rx2Enabled)) target.txEnabled = true;
      target.txDisabledAtStartup = false;
    }
    target.txActive = txActive;
    if (txActive) {
      target.hasNoiseFloorDbm = false;
      target.noiseFloorDbm = 0;
      target.noiseFloorInvalid = false;
    }
    if (isActive) updateRfTitle();
  });
  if (txStateChanged && txActive) {
    state.previousTxReceiver = state.hasTxRouting && rx !== state.txReceiverIndex ? rx : -1;
    if (state.txInhibitedReceiver === rx) state.txInhibitedReceiver = -1;
    if (!state.radioReady && state.rx2Enabled && state.receivers[rx].txDisabledAtStartup) state.txInhibitedReceiver = 1 - rx;
  }
  if (txStateChanged && !txActive) {
    const release = state.txRelease;
    if (release && release.command !== "TRX" && release.rx === rxIndex && !release.confirmed) clearTxRelease();
    state.rx2AwaitingTxEnable = false;
    // MOX inhibited the other receiver. Thetis re-enables only the receiver opposite the final route.
    if (rx !== rxIndex && state.txInhibitedReceiver === rx && (rx === 0 || state.rx2Enabled)) {
      updateStoredReceiverState(rx, (target) => { target.txEnabled = true; });
    }
    state.txInhibitedReceiver = -1;
  }
  updateTxRequest("TRX", rxIndex, txActive);
  updateRadioControlButtons();
  if (active && txStateChanged) beginAudioTransitionGrace();
  if (active && wasTxDbmBank !== isTxDisplayDbmBankActive()) {
    beginRfDisplayRangeTransition();
    sendDbmRangeForCurrentRxTxMode(true);
  }
  if (active) scheduleRender();
}

function parseReceiveOnly(args) {
  state.receiveOnly = /^true$/i.test(args.trim());
  if (state.receiveOnly) {
    finishTxRequest();
    stopTxAudioCapture();
  }
  updateRadioControlButtons();
}

function parseTxEnable(args) {
  const p = args.split(",");
  const rxIndex = Number.parseInt(p[0], 10);
  if (!Number.isFinite(rxIndex) || p.length <= 1) return;
  const txEnabled = /^true$/i.test(p[1]);
  const active = updateStoredReceiverState(rxIndex, (target) => {
    // Thetis inhibits the opposite receiver on MOX, including transmissions started elsewhere.
    if (state.txInhibitedReceiver === rxIndex) state.txInhibitedReceiver = -1;
    const joiningTx = rxIndex === 1 && state.rx2AwaitingTxEnable;
    if (rxIndex === 1) state.rx2AwaitingTxEnable = false;
    if (!txEnabled && (target.txEnabled || joiningTx) && state.radioReady && (rxIndex === 0 || state.rx2Enabled)) {
      state.txInhibitedReceiver = rxIndex;
    }
    target.txEnabled = txEnabled;
    target.txDisabledAtStartup = !state.radioReady && !txEnabled;
  });
  if (active) {
    if (!txEnabled && state.txRequest) finishTxRequest(state.txRequest.command !== "TRX" || state.txRequest.confirmed);
    updateRadioControlButtons();
    scheduleRender();
  }
}

function updateTxRouting(rx2Enabled, txOnVfoB) {
  const txOnSub = rx2Enabled && !txOnVfoB && state.receivers[0].splitEnabled;
  const txChannelIndex = txOnSub || (txOnVfoB && !rx2Enabled) ? 1 : 0;
  if (state.hasTxRouting && state.rx2Enabled === rx2Enabled && state.txOnVfoB === txOnVfoB &&
      state.txChannelIndex === txChannelIndex) return;
  const previousRx = state.txReceiverIndex;
  const previousChannel = state.txChannelIndex;
  const previousTxOnVfoB = state.txOnVfoB;
  state.rx2Enabled = rx2Enabled;
  state.txOnVfoB = txOnVfoB;
  state.txReceiverIndex = txOnVfoB && rx2Enabled ? 1 : 0;
  state.txChannelIndex = txChannelIndex;
  const previous = state.receivers[previousRx];
  if (previousRx !== state.txReceiverIndex && previous && (previous.txActive || previous.tuneEnabled || previous.twoToneEnabled)) {
    state.previousTxReceiver = previousRx;
  }
  state.hasTxRouting = true;
  if (previousRx !== state.txReceiverIndex || previousChannel !== state.txChannelIndex || previousTxOnVfoB !== txOnVfoB) {
    const request = state.txRequest;
    // End voice TX on a route change. Never move live microphone audio to another VFO.
    if (request && request.command === "TRX" && (!request.sent || request.rx === previousRx)) {
      request.pttRx = state.txReceiverIndex;
      finishTxRequest();
    }
    const release = state.txRelease;
    if (release) {
      if (release.command === "TRX") release.pttRx = state.txReceiverIndex;
      if (release.confirmed && release.stopRx !== state.txReceiverIndex) sendTxRelease(release);
    }
  }
  updateRadioControlButtons();
}

function parseVfoTx(args) {
  const p = args.split(",").map((part) => part.trim());
  if (!/^[01]$/.test(p[0]) || !/^true$/i.test(p[1])) return;
  updateTxRouting(state.rx2Enabled, p[0] === "1");
  scheduleRender();
}

function parseTxFrequency(args, isExtended) {
  const p = args.split(",").map((part) => part.trim());
  const frequency = Number.parseInt(p[0], 10);
  if (!Number.isFinite(frequency)) return;
  state.txFrequencyHz = frequency;
  state.hasTxFrequency = frequency > 0;
  if (isExtended && p.length >= 4) {
    const rx2Enabled = /^true$/i.test(p[2] || "");
    const txOnVfoB = /^true$/i.test(p[3] || "");
    updateTxRouting(rx2Enabled, txOnVfoB);
  }
  scheduleRender();
}

function setRx2Enabled(enabled) {
  if (state.hasTxRouting) updateTxRouting(enabled, state.txOnVfoB);
  else state.rx2Enabled = enabled;
  scheduleRender();
}

function parseRxEnable(args) {
  const p = args.split(",").map((part) => part.trim());
  if (p[0] !== "1") return;
  setRx2Enabled(/^true$/i.test(p[p.length - 1]));
  // Thetis follows RX_ENABLE with TX_ENABLE:false when RX2 joins an active transmission.
  state.rx2AwaitingTxEnable = state.radioReady && state.rx2Enabled && state.receivers[0].txActive;
}

function parseRxChannelEnable(args) {
  const p = args.split(",").map((part) => part.trim());
  if (p[0] === "1" && p[1] === "0") setRx2Enabled(/^true$/i.test(p[p.length - 1]));
}

function parseTxFilter(args) {
  const p = args.split(",");
  const low = Number.parseInt(p[0], 10);
  const high = Number.parseInt(p[1], 10);
  if (!Number.isFinite(low) || !Number.isFinite(high)) return;
  state.txFilterLow = low;
  state.txFilterHigh = high;
  scheduleRender();
}

function parseCwPitch(args) {
  const values = String(args || "")
    .split(",")
    .map((part) => Number.parseFloat(part.trim()))
    .filter((value) => Number.isFinite(value) && value > 0);
  if (!values.length) return;
  const pitch = Math.round(values[values.length - 1]);
  if (pitch <= 0 || state.cwPitchHz === pitch) return;
  state.cwPitchHz = pitch;
  scheduleRender(RENDER_DIRTY_RF | RENDER_DIRTY_OVERLAY | RENDER_DIRTY_READOUTS);
}

function parseModulationsList(args) {
  const modes = args.split(",").map((part) => part.trim().toUpperCase()).filter(Boolean);
  if (!modes.length) return;
  const selected = state.currentModulation || String(el.mode.value || "").toUpperCase();
  setModeOptions(modes, selected);
}

function setModeOptions(modes, selectedMode) {
  const uniqueModes = [];
  const seen = new Set();
  for (const mode of modes) {
    if (!mode || seen.has(mode)) continue;
    seen.add(mode);
    uniqueModes.push(mode);
  }
  if (selectedMode && !seen.has(selectedMode)) uniqueModes.push(selectedMode);
  el.mode.innerHTML = "";
  for (const mode of uniqueModes) {
    const option = document.createElement("option");
    option.value = mode;
    option.textContent = mode;
    el.mode.appendChild(option);
  }
  if (selectedMode) el.mode.value = selectedMode;
  syncRfOverlayModeOptions();
}

function selectModeFromServer(mode) {
  const normalizedMode = String(mode || "").trim().toUpperCase();
  if (!normalizedMode) return false;
  state.currentModulation = normalizedMode;
  let found = false;
  for (const option of el.mode.options) {
    if (String(option.value || option.textContent).toUpperCase() === normalizedMode) {
      el.mode.value = option.value;
      found = true;
      break;
    }
  }
  if (!found) {
    const option = document.createElement("option");
    option.value = normalizedMode;
    option.textContent = normalizedMode;
    el.mode.appendChild(option);
    el.mode.value = normalizedMode;
  }
  syncRfOverlayModeOptions();
  refreshFilterPresetControls();
  return true;
}

function parseModulation(args) {
  const p = args.split(",").map((part) => part.trim()).filter(Boolean);
  if (!p.length) return;
  let rxIndex = receiver();
  let mode = "";
  if (p.length >= 2) {
    rxIndex = Number.parseInt(p[0], 10);
    mode = p[1];
  } else {
    mode = p[0];
  }
  if (!Number.isFinite(rxIndex)) return;
  const normalizedMode = String(mode || "").trim().toUpperCase();
  if (!normalizedMode) return;
  let sidebandChanged = false;
  const activeChannel = channel();
  const active = updateStoredReceiverState(rxIndex, (target, isActive) => {
    if (isActive) {
      const previousMode = getReceiverChannelStateValue(activeChannel, "currentModulation", state.currentModulation || target.currentModulation || "");
      sidebandChanged = clearFrequencyDragOverrideForCwSidebandChange(previousMode, normalizedMode, activeChannel);
    }
    target.currentModulation = normalizedMode;
    if (isActive) selectModeFromServer(normalizedMode);
  });
  setReceiverChannelStateValues(rxIndex, { currentModulation: normalizedMode });
  if (active) {
    const refreshCwFrequency = sidebandChanged || state.hasCtunState && !state.isCtunEnabled && isCwModulationMode(normalizedMode);
    requestCwSidebandFrequencyRefresh(refreshCwFrequency, activeChannel);
    scheduleRender();
  }
}

function parseSplitEnable(args) {
  const p = args.split(",").map((part) => part.trim());
  const rxIndex = Number.parseInt(p[0], 10);
  if (!Number.isFinite(rxIndex)) return;
  const value = /^true$/i.test(p[1] || "");
  const active = updateStoredReceiverState(rxIndex, (target) => {
    target.splitEnabled = value;
  });
  if (rxIndex === 0 && state.hasTxRouting && state.rx2Enabled) updateTxRouting(state.rx2Enabled, state.txOnVfoB);
  if (active) scheduleRender();
}

function parseRitEnable(args) {
  const p = args.split(",").map((part) => part.trim());
  const rxIndex = Number.parseInt(p[0], 10);
  if (!Number.isFinite(rxIndex)) return;
  const value = /^true$/i.test(p[1] || "");
  const active = updateStoredReceiverState(rxIndex, (target) => {
    target.ritEnabled = value;
  });
  if (active) scheduleRender();
}

function parseXitEnable(args) {
  const p = args.split(",").map((part) => part.trim());
  const rxIndex = Number.parseInt(p[0], 10);
  if (!Number.isFinite(rxIndex)) return;
  const value = /^true$/i.test(p[1] || "");
  const active = updateStoredReceiverState(rxIndex, (target) => {
    target.xitEnabled = value;
  });
  if (active) scheduleRender();
}

function parseRitOffset(args) {
  const p = args.split(",").map((part) => part.trim());
  const rxIndex = Number.parseInt(p[0], 10);
  const offset = Number.parseInt(p[1], 10);
  if (!Number.isFinite(rxIndex) || !Number.isFinite(offset)) return;
  const active = updateStoredReceiverState(rxIndex, (target) => {
    target.ritOffsetHz = offset;
  });
  if (active) scheduleRender();
}

function parseXitOffset(args) {
  const p = args.split(",").map((part) => part.trim());
  const rxIndex = Number.parseInt(p[0], 10);
  const offset = Number.parseInt(p[1], 10);
  if (!Number.isFinite(rxIndex) || !Number.isFinite(offset)) return;
  const active = updateStoredReceiverState(rxIndex, (target) => {
    target.xitOffsetHz = offset;
  });
  if (active) scheduleRender();
}

function parseLock(args) {
  const p = args.split(",").map((part) => part.trim());
  const rxIndex = Number.parseInt(p[0], 10);
  if (!Number.isFinite(rxIndex)) return;
  const value = /^true$/i.test(p[p.length - 1] || "");
  const active = updateStoredReceiverState(rxIndex, (target) => {
    target.vfoLocked = value;
  });
  if (active) scheduleRender();
}

function parseVfoLock(args) {
  const p = args.split(",").map((part) => part.trim());
  const rxIndex = Number.parseInt(p[0], 10);
  const rawChannelIndex = p.length >= 3 ? Number.parseInt(p[1], 10) : 0;
  const channelIndex = normalizeReceiverVfoChannel(rxIndex, rawChannelIndex);
  if (!Number.isFinite(rxIndex)) return;
  if (p.length >= 3 && rxIndex === receiver() && channelIndex !== channel()) return;
  const value = /^true$/i.test(p[p.length - 1] || "");
  const active = updateStoredReceiverState(rxIndex, (target) => {
    target.vfoLocked = value;
  });
  if (active) scheduleRender();
}

function parseTune(args) {
  const p = args.split(",").map((part) => part.trim());
  const rx = Number.parseInt(p[0], 10);
  if (!Number.isFinite(rx)) return;
  const value = /^true$/i.test(p[1] || "");
  const rxIndex = txStatusReceiver(rx, value, "tuneEnabled");
  const wasTxDbmBank = rxIndex === receiver() ? isTxDisplayDbmBankActive() : false;
  const active = updateStoredReceiverState(rxIndex, (target) => {
    target.tuneEnabled = value;
  });
  updateTxRequest("TUNE", rxIndex, value, rx);
  updateRadioControlButtons();
  if (active && wasTxDbmBank !== isTxDisplayDbmBankActive()) {
    beginRfDisplayRangeTransition();
    sendDbmRangeForCurrentRxTxMode(true);
  }
  if (active) scheduleRender();
}

function parseTxDriveValue(args, key, hasKey) {
  const p = args.split(",").map((part) => part.trim());
  let rxIndex = Number.parseInt(p[0], 10);
  let valueIndex = 1;
  if (!Number.isFinite(rxIndex) || p.length === 1) {
    rxIndex = receiver();
    valueIndex = 0;
  }
  const rawValue = Number.parseFloat(p[valueIndex]);
  if (!Number.isFinite(rawValue)) return;
  const value = clamp(Math.round(rawValue), 0, 100);
  if (shouldIgnoreLocalControlEcho(getTxControlDriveHoldoffKey(key, rxIndex), value, 0)) return;
  const active = updateStoredReceiverState(rxIndex, (target, isActive) => {
    target[key] = value;
    target[hasKey] = true;
    if (isActive) updateRadioControlButtons();
  });
  if (active) scheduleRender(RENDER_DIRTY_READOUTS);
}

function parseDrive(args) {
  parseTxDriveValue(args, "txDrive", "hasTxDrive");
}

function parseTuneDrive(args) {
  parseTxDriveValue(args, "txTuneDrive", "hasTxTuneDrive");
}

function parseFeatureEnable(args, key) {
  const p = args.split(",").map((part) => part.trim());
  const rxIndex = Number.parseInt(p[0], 10);
  if (!Number.isFinite(rxIndex)) return;
  const value = /^true$/i.test(p[1] || "");
  const active = updateStoredReceiverState(rxIndex, (target) => {
    target[key] = value;
  });
  if (active) scheduleRender();
}

function parseNbEnable(args, isExtended) {
  const p = args.split(",").map((part) => part.trim());
  const rxIndex = Number.parseInt(p[0], 10);
  if (!Number.isFinite(rxIndex)) return;
  const enabled = /^true$/i.test(p[1] || "");
  const selection = isExtended && p.length >= 3 ? Number.parseInt(p[2], 10) : NaN;
  const active = updateStoredReceiverState(rxIndex, (target) => {
    target.nbEnabled = enabled;
    if (isExtended && Number.isFinite(selection)) target.nbMode = selection;
    else if (!target.nbEnabled) target.nbMode = 0;
    else if (target.nbMode <= 0) target.nbMode = 1;
  });
  if (active) scheduleRender();
}

function parseNrEnable(args, isExtended) {
  const p = args.split(",").map((part) => part.trim());
  const rxIndex = Number.parseInt(p[0], 10);
  if (!Number.isFinite(rxIndex)) return;
  const enabled = /^true$/i.test(p[1] || "");
  const selection = isExtended && p.length >= 3 ? Number.parseInt(p[2], 10) : NaN;
  const active = updateStoredReceiverState(rxIndex, (target) => {
    target.nrEnabled = enabled;
    if (!enabled) target.nrMode = 0;
    else if (Number.isFinite(selection)) target.nrMode = selection >= 1 && selection <= 3 ? selection : 0;
    else if (target.nrMode <= 0) target.nrMode = 1;
  });
  if (active) scheduleRender();
}

function parseAgcMode(args) {
  const p = args.split(",").map((part) => part.trim()).filter(Boolean);
  if (!p.length) return;
  const rxIndex = p.length >= 2 ? Number.parseInt(p[0], 10) : receiver();
  const mode = p.length >= 2 ? p[1] : p[0];
  if (!Number.isFinite(rxIndex)) return;
  const agcMode = String(mode || "").toUpperCase();
  const active = updateStoredReceiverState(rxIndex, (target) => {
    target.agcMode = agcMode;
  });
  setReceiverChannelStateValues(rxIndex, { agcMode });
  if (active) scheduleRender();
}

function parseAgcGain(args) {
  const p = args.split(",").map((part) => part.trim()).filter(Boolean);
  const rx = p.length >= 2 ? Number.parseInt(p[0], 10) : receiver();
  if (!Number.isFinite(rx)) return;
  const gain = Number.parseInt(p.length >= 2 ? p[1] : p[0], 10);
  if (!Number.isFinite(gain)) return;
  const clampedGain = clamp(gain, -20, 120);
  if (shouldIgnoreLocalControlEcho(`agc_gain_${rx}`, clampedGain, 0)) return;
  const active = updateStoredReceiverState(rx, (target) => {
    target.agcGain = clampedGain;
  });
  setReceiverChannelStateValues(rx, { agcGain: clampedGain });
  if (active) scheduleRender();
}

function parseAgcAuto(args) {
  const p = args.split(",").map((part) => part.trim()).filter(Boolean);
  if (!p.length) return;
  const rxIndex = p.length >= 2 ? Number.parseInt(p[0], 10) : receiver();
  if (!Number.isFinite(rxIndex)) return;
  const value = /^true$/i.test(p.length >= 2 ? p[1] : p[0]);
  const active = updateStoredReceiverState(rxIndex, (target) => {
    target.agcAuto = value;
  });
  setReceiverChannelStateValues(rxIndex, { agcAuto: value });
  if (active) scheduleRender();
}

function dbToAudioPercent(db) {
  const value = Number.parseFloat(db);
  if (!Number.isFinite(value) || value <= -60) return 0;
  if (value >= 0) return 100;
  return clamp(Math.round(Math.pow(10, value / 20) * 100), 0, 100);
}

function audioPercentToDb(percent) {
  const value = clamp(Number.parseInt(percent, 10), 0, 100);
  if (value <= 0) return -60;
  if (value >= 100) return 0;
  return 20 * Math.log10(value / 100);
}

function getTxControlDriveHoldoffKey(stateKey, rxIndex) {
  return `${stateKey}_${rxIndex}`;
}

function setLocalControlHoldoff(key, value, durationMs = 900) {
  state.localControlHoldoffs[key] = {
    value,
    untilAt: performance.now() + durationMs
  };
}

function shouldIgnoreLocalControlEcho(key, value, tolerance = 0) {
  const holdoff = state.localControlHoldoffs[key];
  if (!holdoff) return false;
  if (performance.now() > holdoff.untilAt) {
    delete state.localControlHoldoffs[key];
    return false;
  }
  const heldValue = Number(holdoff.value);
  const nextValue = Number(value);
  if (Number.isFinite(heldValue) && Number.isFinite(nextValue) && Math.abs(heldValue - nextValue) <= tolerance) {
    delete state.localControlHoldoffs[key];
    return false;
  }
  return true;
}

function parseGlobalMute(args) {
  const muted = /^true$/i.test(String(args || "").trim());
  state.rxMute[0] = muted;
  state.rxMute[1] = muted;
  setReceiverChannelAudioMute(0, muted);
  setReceiverChannelAudioMute(1, muted);
  scheduleRender();
}

function parseRxMute(args) {
  const p = args.split(",").map((part) => part.trim()).filter(Boolean);
  if (p.length < 2) return;
  const rx = Number.parseInt(p[0], 10);
  if (!ensureReceiverAudioArrays(rx)) return;
  state.rxMute[rx] = /^true$/i.test(p[1]);
  setReceiverChannelAudioMute(rx, state.rxMute[rx]);
  scheduleRender();
}

function parseRxVolume(args) {
  const p = args.split(",").map((part) => part.trim()).filter(Boolean);
  if (p.length < 3) return;
  const rx = Number.parseInt(p[0], 10);
  const chan = Number.parseInt(p[1], 10);
  if (!ensureReceiverAudioArrays(rx) || !Number.isFinite(chan) || chan < 0 || chan > 1) return;
  const af = dbToAudioPercent(p[2]);
  if (shouldIgnoreLocalControlEcho(`rx_volume_${rx}_${chan}`, af, 1)) return;
  state.rxAf[rx][chan] = af;
  updateReceiverChannelState(rx, chan, (channelState) => {
    channelState.af = af;
  });
  scheduleRender();
}

function parseRxBalance(args) {
  const p = args.split(",").map((part) => part.trim()).filter(Boolean);
  if (p.length < 3) return;
  const rx = Number.parseInt(p[0], 10);
  const chan = Number.parseInt(p[1], 10);
  const balance = Number.parseFloat(p[2]);
  if (!ensureReceiverAudioArrays(rx) || !Number.isFinite(chan) || chan < 0 || chan > 1 || !Number.isFinite(balance)) return;
  const pan = clamp(-Math.round(balance), -40, 40);
  if (shouldIgnoreLocalControlEcho(`rx_balance_${rx}_${chan}`, pan, 0)) return;
  state.rxBalance[rx][chan] = pan;
  updateReceiverChannelState(rx, chan, (channelState) => {
    channelState.balance = pan;
  });
  scheduleRender();
}

function parseSqlEnable(args) {
  const p = args.split(",").map((part) => part.trim()).filter(Boolean);
  if (p.length < 2) return;
  const rx = Number.parseInt(p[0], 10);
  if (!ensureReceiverAudioArrays(rx)) return;
  state.sqlEnabled[rx] = /^true$/i.test(p[1]);
  setReceiverChannelSqlState(rx, "sqlEnabled", state.sqlEnabled[rx]);
  scheduleRender();
}

function parseSqlLevel(args) {
  const p = args.split(",").map((part) => part.trim()).filter(Boolean);
  if (p.length < 2) return;
  const rx = Number.parseInt(p[0], 10);
  const level = Number.parseInt(p[1], 10);
  if (!ensureReceiverAudioArrays(rx) || !Number.isFinite(level)) return;
  const clampedLevel = clamp(level, -160, 0);
  if (shouldIgnoreLocalControlEcho(`sql_level_${rx}`, clampedLevel, 0)) return;
  state.sqlLevel[rx] = clampedLevel;
  setReceiverChannelSqlState(rx, "sqlLevel", clampedLevel);
  scheduleRender();
}

function formatDisplayScaleDbm(value) {
  const dbm = Number(value);
  if (!Number.isFinite(dbm)) return "n/a";
  return dbm.toFixed(1);
}

function clampMeterNeedleDbm(value) {
  const dbm = Number(value);
  if (!Number.isFinite(dbm)) return NaN;
  return Math.max(SMETER_MIN_NEEDLE_DBM, dbm);
}

function formatMeterDbm(value) {
  const dbm = Number(value);
  if (!Number.isFinite(dbm)) return "n/a";
  return dbm.toFixed(1);
}

function normalizeSmeterSignalSource(source) {
  const value = String(source || "").trim().toLowerCase();
  if (value === "avg" || value === "bin") return value;
  return SMETER_SIGNAL_SOURCE_DEFAULT;
}

function getSmeterSignalDbmForSource(source, snapshot = state) {
  const valueSource = normalizeSmeterSignalSource(source);
  if (valueSource === "avg") return Number(snapshot.avgSignalDbm);
  if (valueSource === "bin") return Number(snapshot.peakSignalDbm);
  return Number(snapshot.signalDbm);
}

function getActiveSmeterSignalDbm(snapshot = state) {
  return getSmeterSignalDbmForSource(state.sMeterSignalSource, snapshot);
}

function setSmeterSignalSource(source) {
  const nextSource = normalizeSmeterSignalSource(source);
  if (state.sMeterSignalSource === nextSource) return;
  state.sMeterSignalSource = nextSource;
  resetSmeterBarSmoothing();
  syncSideMeterSourceButtons();
  persistSettings();
  scheduleRender();
}

function syncSideMeterSourceButtons() {
  const source = normalizeSmeterSignalSource(state.sMeterSignalSource);
  [
    [el.sideMeterAvgButton, "avg"],
    [el.sideMeterPkButton, "pk"],
    [el.sideMeterBinButton, "bin"]
  ].forEach((item) => {
    const button = item[0];
    if (!button) return;
    const active = item[1] === source;
    button.classList.toggle("active", active);
    button.setAttribute("aria-pressed", active ? "true" : "false");
  });
}

function resetSmeterBarSmoothing(channelIndex = -1) {
  if (channelIndex === 0 || channelIndex === 1) {
    state.smeterBarDbm[channelIndex] = -200;
    state.smeterBarInitialized[channelIndex] = false;
    state.smeterBarLastAt[channelIndex] = 0;
    return;
  }
  state.smeterBarDbm = [-200, -200];
  state.smeterBarInitialized = [false, false];
  state.smeterBarLastAt = [0, 0];
}

function getSmoothedSmeterBarDbm(targetDbm, channelIndex = 0) {
  const index = channelIndex === 1 ? 1 : 0;
  const target = Number(targetDbm);
  if (!Number.isFinite(target)) {
    resetSmeterBarSmoothing(index);
    return -200;
  }
  const now = performance.now();
  const current = Number(state.smeterBarDbm[index]);
  const lastAt = Number(state.smeterBarLastAt[index]);
  if (!state.smeterBarInitialized[index] || !Number.isFinite(current) || !Number.isFinite(lastAt) || lastAt <= 0) {
    state.smeterBarDbm[index] = target;
    state.smeterBarInitialized[index] = true;
    state.smeterBarLastAt[index] = now;
    return target;
  }
  const elapsedMs = clamp(now - lastAt, 0, 1000);
  state.smeterBarLastAt[index] = now;
  const baseFactor = target > current ? SMETER_BAR_ATTACK : SMETER_BAR_DECAY;
  const intervalCount = elapsedMs / RX_SENSOR_UPDATE_INTERVAL_MS;
  const factor = clamp(1 - Math.pow(1 - baseFactor, intervalCount), 0, 1);
  const smoothed = current + (target - current) * factor;
  state.smeterBarDbm[index] = smoothed;
  return smoothed;
}

function parseRxChannelSensors(args) {
  const p = args.split(",").map((part) => part.trim()).filter(Boolean);
  if (p.length < 6) return;
  const rx = Number.parseInt(p[0], 10);
  const ch = Number.parseInt(p[1], 10);
  const signalDbm = Number.parseFloat(p[2]);
  const avgSignalDbm = Number.parseFloat(p[3]);
  const peakSignalDbm = Number.parseFloat(p[4]);
  const noiseFloorDbm = Number.parseFloat(p[5]);
  const noiseFloorInvalid = noiseFloorDbm === -999;
  if (!Number.isFinite(rx) || !Number.isFinite(ch) || ch < 0 || !Number.isFinite(noiseFloorDbm)) return;
  updateReceiverChannelState(rx, ch, (channelState) => {
    if (Number.isFinite(signalDbm)) {
      channelState.signalDbm = signalDbm;
      channelState.hasSignalDbm = true;
    }
    if (Number.isFinite(avgSignalDbm)) channelState.avgSignalDbm = avgSignalDbm;
    if (Number.isFinite(peakSignalDbm)) channelState.peakSignalDbm = peakSignalDbm;
  });
  const activeChannel = rx === receiver() && ch === channel();
  if (ch === 0 || activeChannel) {
    const active = updateStoredReceiverState(rx, (target) => {
      if (Number.isFinite(signalDbm)) {
        target.signalDbm = signalDbm;
        target.hasSignalDbm = true;
      }
      if (Number.isFinite(avgSignalDbm)) target.avgSignalDbm = avgSignalDbm;
      if (Number.isFinite(peakSignalDbm)) target.peakSignalDbm = peakSignalDbm;
      if (target.txActive) {
        target.hasNoiseFloorDbm = false;
        target.noiseFloorDbm = 0;
        target.noiseFloorInvalid = false;
      } else if (noiseFloorInvalid) {
        target.noiseFloorInvalid = true;
      } else {
        target.noiseFloorDbm = noiseFloorDbm;
        target.hasNoiseFloorDbm = true;
        target.noiseFloorInvalid = false;
      }
    });
    if (active) {
      if (!noiseFloorInvalid && typeof applyNoiseFloorFollowIfNeeded === "function") applyNoiseFloorFollowIfNeeded(noiseFloorDbm);
      scheduleRender();
    }
    return;
  }
  if (rx === receiver()) scheduleRender();
}

function parseCtunEx(args) {
  const p = args.split(",");
  const rxIndex = Number.parseInt(p[0], 10);
  if (!Number.isFinite(rxIndex)) return;
  const enabled = /^true$/i.test((p[1] || "").trim());
  const active = updateStoredReceiverState(rxIndex, (target, isActive) => {
    const hadCtunState = target.hasCtunState;
    const wasEnabled = target.isCtunEnabled;
    target.hasCtunState = true;
    target.isCtunEnabled = enabled;
    if (isActive) {
      if (hadCtunState && wasEnabled !== enabled) {
        state.ignoreDisplayZoomFrequencyUntilAt = performance.now() + 1500;
      }
      if (!enabled || (hadCtunState && wasEnabled !== enabled)) {
        alignActiveVfoToCurrentDds();
      }
      updateRfTitle();
    } else if (!enabled || (hadCtunState && wasEnabled !== enabled)) {
      syncStoredReceiverLegacyFrequency(target, 0);
    }
  });
  if (active) scheduleRender();
}

function parseTwoTone(args) {
  const p = args.split(",").map((part) => part.trim());
  const rx = Number.parseInt(p[0], 10);
  if (!Number.isFinite(rx)) return;
  const value = /^true$/i.test(p[1] || "");
  const rxIndex = txStatusReceiver(rx, value, "twoToneEnabled");
  const active = updateStoredReceiverState(rxIndex, (target) => {
    target.twoToneEnabled = value;
  });
  updateTxRequest("TUNE_TWOTONE", rxIndex, value, rx);
  updateRadioControlButtons();
  if (active) scheduleRender();
}

function parseMonEnable(args) {
  state.monEnabled = /^true$/i.test(String(args || "").trim());
  updateRadioControlButtons();
}

function parsePureSignalAuto(args) {
  state.pureSignalAutoEnabled = /^true$/i.test(String(args || "").trim());
  updateRadioControlButtons();
}

function parseDuplex(args) {
  const p = args.split(",").map((part) => part.trim());
  const value = /^true$/i.test(p[p.length - 1] || "");
  state.displayDuplex = value;
  if (state.txActive || state.txSourceRequested) beginRfDisplayRangeTransition();
  updateRadioControlButtons();
  scheduleRender();
}

function parseFilter(args) {
  const p = args.split(",");
  const rxIndex = Number.parseInt(p[0], 10);
  if (!Number.isFinite(rxIndex)) return;
  const low = Number.parseInt(p[p.length - 2], 10);
  const high = Number.parseInt(p[p.length - 1], 10);
  if (!Number.isFinite(low) || !Number.isFinite(high)) return;
  const active = updateStoredReceiverState(rxIndex, (target, isActive) => {
    target.filterLow = low;
    target.filterHigh = high;
    target.hasFilterBand = true;
    if (isActive) {
      el.filterLow.value = String(low);
      el.filterHigh.value = String(high);
      tryReleaseRfFilterDragOverrideFromServer(low, high);
      tryReleaseAudioFilterDragOverrideFromServer(low, high);
      refreshFilterPresetControls();
    }
  });
  setReceiverChannelStateValues(rxIndex, { filterLow: low, filterHigh: high, hasFilterBand: true });
  if (active) scheduleRender();
}
;
"use strict";

function handleBinary(buffer) {
  const bytes = new Uint8Array(buffer);
  const displayPacket = parseDisplayPacket(bytes);
  if (displayPacket) {
    if (!state.rfActive || state.activeRfMode !== "Display") return;
    if (displayPacket.receiver !== receiver()) return;
    if (displayPacket.kind !== 0 && !state.displayDecoder.hasState(displayPacket.receiver)) return;
    const displayFrame = state.displayDecoder.decode(displayPacket);
    if (displayFrame) {
      handleDisplayFrame(displayFrame);
    } else {
      state.displayDecodeDrops++;
      noteLinkQualityEvent("display");
      logDiagnostic(
        "display-decode-drop",
        `Display err decode #${state.displayDecodeDrops}; kind ${displayPacket.kind}, ${displayPacket.payload ? displayPacket.payload.length : 0} B`
      );
    }
    return;
  }
  if (bytes.length >= 3 && bytes[0] === 84 && bytes[1] === 68 && bytes[2] === 1) {
    state.displayInvalidPackets++;
    noteLinkQualityEvent("display");
    logDiagnostic("display-invalid", `Display err packet #${state.displayInvalidPackets}; ${bytes.length} B`);
    return;
  }

  const frame = parseAudioFrame(buffer);
  if (!frame) return;
  if (frame.invalid) {
    if (isAudioTransitionGraceActive()) return;
    state.audioInvalidPackets++;
    noteLinkQualityEvent("audio");
    logDiagnostic("audio-invalid", `Audio err packet #${state.audioInvalidPackets}; ${frame.reason || "invalid"}, ${buffer.byteLength || 0} B`);
    return;
  }
  if (frame.receiver !== receiver()) {
    if (frame.streamType === TX_CHRONO_STREAM_TYPE) handleTxChronoFrame(frame);
    return;
  }
  if (frame.streamType === 1 && (el.codec.value === "off" || !canUsePermission("listen_rx_audio"))) return;
  const now = performance.now();
  if (shouldIgnoreAudioFrameDuringReconfigure(frame, now)) return;
  state.audioFrames++;
  state.audioLastStreamType = frame.streamType;
  state.audioLastFormat = frame.format;
  state.audioLastLength = frame.length;
  state.audioLastPayloadBytes = Math.max(0, buffer.byteLength - 64);
  state.audioLastFrameAt = now;
  if (frame.streamType === 1 && !shouldSuppressAudioGapDetection(frame)) noteAudioPacketTiming(frame, now);
  else if (frame.streamType === 1) state.audioLastPacketAt = now;

  if (frame.streamType === 0) {
    if (!state.rfActive || state.activeRfMode !== "IQ") return;
    state.iqRing.writeInterleaved(frame.rawSamples, frame.channels);
    state.lastIqRate = frame.sampleRate;
    scheduleRender(RENDER_DIRTY_RF);
  } else if (frame.streamType === 1) {
    state.audioRxFrames++;
    state.audioBytes += buffer.byteLength;
    if (frame.format !== 10) state.lastAudioRate = frame.sampleRate;
    if (frame.format === 10) {
      handleOpusFrame(frame);
    } else {
      handleDecodedAudio(frame.rawSamples && frame.rawSamples.length ? frame.rawSamples : frame.samples, frame.sampleRate, frame.channels);
    }
  } else if (frame.streamType === TX_CHRONO_STREAM_TYPE) {
    handleTxChronoFrame(frame);
  }
}

function invalidAudioFrame(reason, receiver = -1, sampleRate = 0, format = -1, length = 0, streamType = -1, channels = 0) {
  return { invalid: true, reason, receiver, sampleRate, format, length, streamType, channels, samples: new Float32Array(0), rawSamples: new Float32Array(0), byteSamples: new Uint8Array(0), reservedBytes: new Uint8Array(0) };
}

function parseAudioFrame(buffer) {
  if (!buffer || buffer.byteLength < 64) return null;
  const view = new DataView(buffer);
  const receiver = view.getUint32(0, true);
  const sampleRate = view.getUint32(4, true);
  const format = view.getUint32(8, true);
  const length = view.getUint32(20, true);
  const streamType = view.getUint32(24, true);
  const channels = view.getUint32(28, true);
  const payloadBytes = Math.max(0, buffer.byteLength - 64);
  const reservedBytes = new Uint8Array(32);
  reservedBytes.set(new Uint8Array(buffer, 32, 32));
  if (!length || !channels) return invalidAudioFrame("empty length or channels", receiver, sampleRate, format, length, streamType, channels);

  if (streamType === TX_CHRONO_STREAM_TYPE) {
    const payload = new Uint8Array(buffer, 64);
    return { receiver, sampleRate, format, length, streamType, channels, samples: new Float32Array(0), rawSamples: new Float32Array(0), byteSamples: payload, reservedBytes };
  }

  if (format === 10) {
    if (payloadBytes <= 0) return invalidAudioFrame("empty opus payload", receiver, sampleRate, format, length, streamType, channels);
    const payload = new Uint8Array(buffer, 64);
    return { receiver, sampleRate, format, length, streamType, channels, samples: new Float32Array(0), rawSamples: new Float32Array(0), byteSamples: payload, reservedBytes };
  }

  const sampleSize = format === 0 ? 2 : format === 1 ? 3 : format === 2 || format === 3 ? 4 : 0;
  if (!sampleSize) return invalidAudioFrame(`unsupported format ${format}`, receiver, sampleRate, format, length, streamType, channels);
  const expectedPayloadBytes = length * sampleSize;
  if (payloadBytes !== expectedPayloadBytes) {
    return invalidAudioFrame(`payload ${payloadBytes} B expected ${expectedPayloadBytes} B`, receiver, sampleRate, format, length, streamType, channels);
  }
  const frameCount = Math.floor(length / channels);
  if (frameCount <= 0 || frameCount * channels !== length) return invalidAudioFrame("length not divisible by channels", receiver, sampleRate, format, length, streamType, channels);
  const rawSamples = new Float32Array(length);
  for (let index = 0; index < rawSamples.length; index++) {
    rawSamples[index] = readSample(view, 64 + index * sampleSize, format);
  }
  return { receiver, sampleRate, format, length, streamType, channels, samples: new Float32Array(0), rawSamples, byteSamples: new Uint8Array(0), reservedBytes };
}

function readSample(view, offset, format) {
  if (format === 0) return view.getInt16(offset, true) / 32768;
  if (format === 1) {
    let raw = view.getUint8(offset) | (view.getUint8(offset + 1) << 8) | (view.getUint8(offset + 2) << 16);
    if (raw & 0x00800000) raw |= 0xff000000;
    return raw / 8388608;
  }
  if (format === 2) return view.getInt32(offset, true) / 2147483648;
  if (format === 3) return view.getFloat32(offset, true);
  return 0;
}

function parseDisplayPacket(bytes) {
  if (bytes.length < 5 || bytes[0] !== 84 || bytes[1] !== 68 || bytes[2] !== 1) return null;
  const kind = bytes[3];
  const receiver = bytes[4];
  let headerSize = 5;
  const packet = { kind, receiver, hzLeft: 0, hzSpan: 0, channels: 1, length: 0, quantizationBits: 0, deltaBits: 0, blockSize: 0, payload: null };
  const view = new DataView(bytes.buffer, bytes.byteOffset, bytes.byteLength);
  if (kind === 0) {
    if (bytes.length < 18) return null;
    headerSize = 18;
    packet.quantizationBits = bytes[5];
    packet.hzLeft = view.getInt32(6, true);
    packet.hzSpan = view.getInt32(10, true);
    packet.length = view.getUint32(14, true);
    if (packet.length <= 0 || packet.quantizationBits < 6 || packet.quantizationBits > 8) return null;
  } else if (kind === 1) {
    if (bytes.length < 6) return null;
    headerSize = 6;
    packet.deltaBits = bytes[5];
    if (packet.deltaBits < 2 || packet.deltaBits > 7) return null;
  } else if (kind === 2) {
    if (bytes.length < 6) return null;
    headerSize = 6;
    packet.blockSize = bytes[5];
    if (packet.blockSize <= 0) return null;
  } else if (kind !== 3) {
    return null;
  }
  if (kind === 3 && bytes.length !== headerSize) return null;
  packet.payload = bytes.subarray(headerSize);
  return packet;
}

function unpackRawFrame(payload, pixelCount, quantizationBits) {
  const bits = clamp(quantizationBits, 6, 8);
  if (bits >= 8) {
    if (payload.length !== pixelCount) return null;
    const frame = new Uint8Array(pixelCount);
    frame.set(payload);
    return frame;
  }
  const expected = Math.ceil(pixelCount * bits / 8);
  if (payload.length !== expected) return null;
  const frame = new Uint8Array(pixelCount);
  let bitOffset = 0;
  for (let i = 0; i < pixelCount; i++) {
    let packed = 0;
    for (let b = 0; b < bits; b++) {
      const byteIndex = bitOffset >> 3;
      const bitInByte = 7 - (bitOffset & 7);
      packed = (packed << 1) | ((payload[byteIndex] >> bitInByte) & 1);
      bitOffset++;
    }
    frame[i] = packed;
  }
  return frame;
}

function decodeDeltaBlock(source, sourceOffset, previous, current, start, count, bits, maxValue) {
  const bias = (1 << (bits - 1)) - 1;
  let bitOffset = 0;
  for (let i = 0; i < count; i++) {
    let packed = 0;
    for (let b = 0; b < bits; b++) {
      const byteIndex = sourceOffset + (bitOffset >> 3);
      const bitInByte = 7 - (bitOffset & 7);
      packed = (packed << 1) | ((source[byteIndex] >> bitInByte) & 1);
      bitOffset++;
    }
    const frameIndex = start + i;
    current[frameIndex] = clamp(previous[frameIndex] + packed - bias, 0, maxValue);
  }
}
;
"use strict";

function formatWebSocketCloseCode(code) {
  switch (code) {
    case 1000: return "normal closure";
    case 1001: return "going away";
    case 1002: return "protocol error";
    case 1003: return "unsupported data";
    case 1005: return "no status received";
    case 1006: return "abnormal closure";
    case 1007: return "invalid frame payload";
    case 1008: return "policy violation";
    case 1009: return "message too big";
    case 1010: return "extension required";
    case 1011: return "internal error";
    case 1012: return "service restart";
    case 1013: return "try again later";
    case 1014: return "bad gateway";
    case 1015: return "TLS handshake failure";
  }
  if (code >= 3000 && code <= 4999) return "application defined";
  return "unknown";
}

function formatWebSocketCloseEvent(event) {
  if (!event) return "close details unavailable";
  const code = Number.isFinite(event.code) ? event.code : 0;
  const clean = event.wasClean ? "clean" : "not clean";
  const reason = event.reason ? event.reason : "no reason";
  return `code ${code} ${formatWebSocketCloseCode(code)}, ${clean}, reason: ${reason}`;
}

function sendRawCommand(command, trackLastCommand) {
  if (!state.socket || state.socket.readyState !== WebSocket.OPEN) {
    if (!isAuthenticationCommand(command)) log(`Not connected: ${command}`);
    return false;
  }
  state.socket.send(command);
  state.outboundBytes += TEXT_ENCODER.encode(command).length;
  if (trackLastCommand && /^(AUDIO_|DISPLAY_|IQ_|TRX|VFO|DDS|RX_FILTER|MODULATION)/i.test(command)) {
    state.audioLastCommand = command.length > 48 ? command.slice(0, 45) + "..." : command;
  }
  return true;
}

function sendBestEffortPageExitCommand(command) {
  if (!command || !state.socket || state.socket.readyState !== WebSocket.OPEN) return false;
  try {
    state.socket.send(command);
    state.outboundBytes += TEXT_ENCODER.encode(command).length;
    return true;
  } catch {
    return false;
  }
}

function send(command) {
  if (isAuthenticationCommand(command)) return sendRawCommand(command, false);
  if (state.connected && !state.authenticated) {
    showPermissionDenied("authentication");
    return false;
  }
  const permission = getRequiredPermissionForCommand(command);
  if (!canUsePermission(permission)) {
    showPermissionDenied(permission || getOutgoingCommandName(command));
    return false;
  }
  const sent = sendRawCommand(command, true);
  if (sent) syncRfOverlayModeOptions();
  return sent;
}

function sendBinaryFrame(payload, trackTxAudio = false) {
  if (trackTxAudio && (!state.txActive || !state.txSourceRequested || !canUseTxAudio())) return false;
  if (!payload || !state.socket || state.socket.readyState !== WebSocket.OPEN) return false;
  const byteLength = payload.byteLength || payload.length || 0;
  try {
    state.socket.send(payload);
    state.outboundBytes += byteLength;
    if (trackTxAudio) {
      state.txAudioFramesSent++;
      state.txAudioBytesSent += byteLength;
      state.txAudioLastSentAt = performance.now();
      // Require both fresh capture samples and successful packet output, including asynchronous Opus.
      const request = state.txRequest;
      if (request && request.hasMicSamples) {
        request.hasMicSamples = false;
        armTxTimeout(request);
      }
    }
    return true;
  } catch (error) {
    state.txAudioLastError = error && error.message ? error.message : String(error || "send failed");
    logDiagnostic("tx-audio-send", `TX audio send failed: ${state.txAudioLastError}`);
    return false;
  }
}

function sendCoalesced(key, command, intervalMs, immediate = false) {
  if (!key || !command) return Promise.resolve(false);
  const now = performance.now();
  let stateEntry = state.coalescedCommands.get(key);
  if (!stateEntry) {
    stateEntry = { lastSentAt: 0, pendingCommand: "", timer: 0 };
    state.coalescedCommands.set(key, stateEntry);
  }
  if (immediate) {
    if (stateEntry.timer) clearTimeout(stateEntry.timer);
    stateEntry.timer = 0;
    stateEntry.pendingCommand = "";
    stateEntry.lastSentAt = now;
    return Promise.resolve(send(command));
  }
  if (!stateEntry.lastSentAt || now - stateEntry.lastSentAt >= intervalMs) {
    stateEntry.lastSentAt = now;
    return Promise.resolve(send(command));
  }
  stateEntry.pendingCommand = command;
  if (stateEntry.timer) clearTimeout(stateEntry.timer);
  const dueMs = Math.max(1, intervalMs - (now - stateEntry.lastSentAt));
  stateEntry.timer = setTimeout(() => {
    const pending = stateEntry.pendingCommand;
    stateEntry.pendingCommand = "";
    stateEntry.timer = 0;
    if (!pending) return;
    stateEntry.lastSentAt = performance.now();
    send(pending);
  }, dueMs);
  return Promise.resolve(true);
}

function clearCoalescedCommands() {
  for (const entry of state.coalescedCommands.values()) {
    if (entry.timer) clearTimeout(entry.timer);
  }
  state.coalescedCommands.clear();
}

function cancelCoalescedCommand(key) {
  const entry = state.coalescedCommands.get(key);
  if (entry && entry.timer) clearTimeout(entry.timer);
  state.coalescedCommands.delete(key);
}

// MW0LGE(ai) Only the embedded Thetis server advertises this configuration.
async function discoverTciEndpoint() {
  const config = document.querySelector('meta[name="thetis-config"]');
  if (!config || el.endpoint.value || !/^https?:$/.test(location.protocol)) return;
  const controller = new AbortController();
  const timer = setTimeout(() => controller.abort(), 4000);
  try {
    const response = await fetch(config.content, { mode: "same-origin", cache: "no-store", signal: controller.signal });
    if (!response.ok) return;
    const { tciPort } = await response.json();
    if (el.endpoint.value || state.socket) return;
    const secure = location.protocol === "https:";
    if (!Number.isInteger(tciPort) || tciPort < 1 || tciPort > 65535) {
      setStatus(secure ? "TCI WSS unavailable. Check Thetis and reload." : "TCI unavailable. Check Thetis and reload.");
      return;
    }
    el.endpoint.dataset.discovered = `${secure ? "wss" : "ws"}://${location.hostname}:${tciPort}/`;
    el.endpoint.value = el.endpoint.dataset.discovered;
  } catch (error) {
    log("Could not load the Thetis endpoint. Enter it manually.");
  } finally {
    clearTimeout(timer);
  }
}

async function connect() {
  if (state.connected || state.socket) return;
  resetAuthenticationState();
  persistSettings();
  const endpoint = el.endpoint.value.trim();
  if (!/^wss?:\/\//i.test(endpoint)) {
    setStatus("Enter a ws:// or wss:// endpoint");
    applySidePanelCollapsedState(el.leftSideControls.contains(el.endpoint) ? "left" : "right", false);
    setSideGroupOpen(el.endpoint.closest("details"), true);
    el.endpoint.focus();
    log("Endpoint must start with ws:// or wss://");
    return;
  }

  let socket;
  try {
    socket = new WebSocket(endpoint);
  } catch (error) {
    setStatus("Connection failed");
    setStream("Closed");
    log("WebSocket could not open: " + error.message);
    return;
  }
  let timedOut = false;
  const connectionId = ++state.connectionId;
  setStatus("Connecting...");
  setStream("Connecting");
  el.connectButton.disabled = true;
  el.disconnectButton.disabled = false;
  socket.binaryType = "arraybuffer";
  state.socket = socket;
  syncConnectionControlsToCSharp();
  if (state.connectionTimer) clearTimeout(state.connectionTimer);
  state.connectionTimer = setTimeout(() => {
    if (state.connectionId !== connectionId || state.socket !== socket || socket.readyState !== WebSocket.CONNECTING) {
      return;
    }

    timedOut = true;
    log(`Connection timeout after ${(CONNECT_TIMEOUT_MS / 1000).toFixed(0)} seconds: ${endpoint}`);
    setStatus("Connection timeout");
    setStream("Timed out");
    try {
      socket.close();
    } catch {
    }
  }, CONNECT_TIMEOUT_MS);

  socket.onopen = async () => {
    if (state.connectionId !== connectionId || state.socket !== socket) {
      try {
        socket.close();
      } catch {
      }
      return;
    }

    if (state.connectionTimer) clearTimeout(state.connectionTimer);
    state.connectionTimer = 0;
    state.connected = true;
    syncConnectionControlsToCSharp();
    state.audioBytes = 0;
    state.inboundBytes = 0;
    state.outboundBytes = 0;
    state.lastRateInboundBytes = 0;
    state.lastRateOutboundBytes = 0;
    state.lastRateAt = performance.now();
    state.rxKbps = 0;
    state.txKbps = 0;
    state.roundTripMs = -1;
    state.roundTripProbeAt = 0;
    state.roundTripProbeSentAt = [];
    resetStreamDiagnostics("all");
    clearReceiverState();
    resetReceiverAudioArrays();
    resetCanonicalReceiverStates();
    restoreReceiverState(receiver());
    clearCoalescedCommands();
    el.disconnectButton.disabled = false;
    setStatus("Connected");
    log(`Connected to ${endpoint}`);
    refreshPermissionUi();
  };

  socket.onmessage = (event) => {
    if (state.connectionId !== connectionId || state.socket !== socket) return;
    if (typeof event.data === "string") {
      state.inboundBytes += event.data.length;
      handleText(event.data);
    } else {
      state.inboundBytes += event.data.byteLength || 0;
      handleBinary(event.data);
    }
  };

  socket.onerror = () => {
    if (state.connectionId !== connectionId || state.socket !== socket) return;
    log("WebSocket error");
    if (!state.connected) {
      setStatus("Connection failed");
      setStream("Error");
    }
  };

  socket.onclose = (event) => {
    if (state.connectionId !== connectionId || state.socket !== socket) return;
    const closeDetails = formatWebSocketCloseEvent(event);
    if (state.connectionTimer) clearTimeout(state.connectionTimer);
    state.connectionTimer = 0;
    state.connected = false;
    state.rfActive = false;
    finishTxRequest(false);
    clearTxRelease();
    stopTxAudioCapture();
    if (state.opusDecoder) state.opusDecoder.reset();
    if (state.audioOut) state.audioOut.clear();
    state.socket = null;
    syncConnectionControlsToCSharp();
    state.displayDecoder.clear();
    clearCoalescedCommands();
    state.roundTripMs = -1;
    state.roundTripProbeSentAt = [];
    clearReceiverState();
    resetReceiverAudioArrays();
    state.receivers = [];
    el.connectButton.disabled = false;
    el.disconnectButton.disabled = true;
    resetAuthenticationState();
    setStatus(timedOut ? "Connection timeout" : "Disconnected");
    setStream(timedOut ? "Timed out" : "Closed");
    log(timedOut ? `Connection attempt closed after timeout: ${closeDetails}` : `Disconnected: ${closeDetails}`);
  };
}

function disconnect() {
  if (!state.socket) return;
  const socket = state.socket;
  finishTxRequest();
  stopTxAudioCapture();
  const release = state.txRelease;
  if (socket.readyState === WebSocket.OPEN && release && release.command === "TRX" && !release.confirmed) {
    if (!release.disconnectTimer) release.disconnectTimer = setTimeout(clearTxRelease, TX_RESPONSE_TIMEOUT_MS);
    return;
  }
  if (socket.readyState !== WebSocket.OPEN) {
    try {
      socket.close();
    } catch {
    }
    return;
  }

  try {
    if (canUsePermission("view_status")) {
      sendTciCommand("RX_SENSORS_ENABLE_EX", [receiver(), 0, false, RX_SENSOR_UPDATE_INTERVAL_MS]);
      sendTciCommand("TX_SENSORS_ENABLE", boolText(false));
    }
    stopRf();
    if (canUsePermission("listen_rx_audio") && el.codec.value !== "off") sendTciCommand("AUDIO_STOP", receiver());
    if (state.audioOut) state.audioOut.clear();
    socket.close(1000, "Client disconnect");
  } catch {
    socket.close();
  }
}
;
class DisplayDecoder {
  constructor() {
    this.states = new Map();
  }

  clear(receiver) {
    if (receiver === undefined) {
      this.states.clear();
    } else {
      this.states.delete(receiver);
    }
  }


  hasState(receiver) {
    const state = this.states.get(receiver);
    return !!(state && state.frame && state.frame.length === state.length);
  }

  decode(packet) {
    if (!packet) return null;
    if (packet.kind === 0) {
      const frame = unpackRawFrame(packet.payload, packet.length, packet.quantizationBits);
      if (!frame) return null;
      const state = {
        frame,
        scratch: new Uint8Array(frame.length),
        hzLeft: packet.hzLeft,
        hzSpan: packet.hzSpan,
        channels: packet.channels,
        length: packet.length,
        quantizationBits: packet.quantizationBits
      };
      this.states.set(packet.receiver, state);
      return this.createFrame(packet, state, frame);
    }

    const state = this.states.get(packet.receiver);
    if (!state || !state.frame || state.frame.length !== state.length) return null;
    if (packet.kind === 3) return this.createFrame(packet, state, state.frame);
    if (packet.kind === 1) return this.decodeDelta(packet, state);
    if (packet.kind === 2) return this.decodeBlockDelta(packet, state);
    return null;
  }

  decodeDelta(packet, state) {
    const bits = packet.deltaBits;
    const expected = Math.ceil(state.length * bits / 8);
    if (packet.payload.length !== expected) return null;
    const maxValue = (1 << clamp(state.quantizationBits, 6, 8)) - 1;
    const bias = (1 << (bits - 1)) - 1;
    const current = this.takeScratch(state);
    let bitOffset = 0;
    for (let i = 0; i < state.length; i++) {
      let packed = 0;
      for (let b = 0; b < bits; b++) {
        const byteIndex = bitOffset >> 3;
        const bitInByte = 7 - (bitOffset & 7);
        packed = (packed << 1) | ((packet.payload[byteIndex] >> bitInByte) & 1);
        bitOffset++;
      }
      current[i] = clamp(state.frame[i] + packed - bias, 0, maxValue);
    }
    this.commitFrame(state, current);
    return this.createFrame(packet, state, current);
  }

  decodeBlockDelta(packet, state) {
    const blockSize = packet.blockSize;
    const blockCount = Math.ceil(state.length / blockSize);
    if (packet.payload.length < blockCount) return null;
    const maxValue = (1 << clamp(state.quantizationBits, 6, 8)) - 1;
    const current = this.takeScratch(state);
    let payloadOffset = blockCount;
    for (let block = 0; block < blockCount; block++) {
      const mode = packet.payload[block];
      const start = block * blockSize;
      const count = Math.min(blockSize, state.length - start);
      if (mode === 1) {
        current.set(state.frame.subarray(start, start + count), start);
      } else if (mode === 0) {
        if (payloadOffset + count > packet.payload.length) return null;
        current.set(packet.payload.subarray(payloadOffset, payloadOffset + count), start);
        payloadOffset += count;
      } else if (mode >= 2 && mode <= 7) {
        const payloadLength = Math.ceil(count * mode / 8);
        if (payloadOffset + payloadLength > packet.payload.length) return null;
        decodeDeltaBlock(packet.payload, payloadOffset, state.frame, current, start, count, mode, maxValue);
        payloadOffset += payloadLength;
      } else {
        return null;
      }
    }
    if (payloadOffset !== packet.payload.length) return null;
    this.commitFrame(state, current);
    return this.createFrame(packet, state, current);
  }

  takeScratch(state) {
    if (!state.scratch || state.scratch.length !== state.length) {
      state.scratch = new Uint8Array(state.length);
    }
    return state.scratch;
  }

  commitFrame(state, current) {
    const previous = state.frame;
    state.frame = current;
    state.scratch = previous && previous.length === current.length ? previous : new Uint8Array(current.length);
  }

  createFrame(packet, state, byteSamples) {
    return {
      receiver: packet.receiver,
      hzLeft: state.hzLeft,
      hzSpan: state.hzSpan,
      channels: state.channels,
      length: byteSamples.length,
      quantizationBits: state.quantizationBits,
      kind: packet.kind,
      byteSamples
    };
  }
}
;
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
;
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
;
"use strict";

class RxAdaptiveResampler {
  constructor() {
    this.ratio = 1;
    this.readFraction = 0;
  }

  reset() {
    this.ratio = 1;
    this.readFraction = 0;
  }

  resetReadPosition() {
    this.readFraction = 0;
  }

  setEnabled(enabled) {
    if (!enabled) this.ratio = 1;
  }

  updateRatio(adaptiveEnabled, pendingStart, outputStarted, bufferedSeconds, targetSeconds) {
    let targetRatio = 1;
    if (adaptiveEnabled && !pendingStart && outputStarted && targetSeconds > 0) {
      const bufferedMs = Math.max(0, Number(bufferedSeconds) || 0) * 1000;
      const targetMs = Math.max(0, Number(targetSeconds) || 0) * 1000;
      const deadbandMs = Math.max(10, Math.min(30, targetMs * 0.15));
      const errorMs = bufferedMs - targetMs;
      if (Math.abs(errorMs) > deadbandMs) {
        const ppm = Math.max(-2000, Math.min(2000, errorMs * 6));
        targetRatio = 1 + ppm / 1000000;
      }
    }
    this.ratio += (targetRatio - this.ratio) * 0.05;
    if (!Number.isFinite(this.ratio) || Math.abs(this.ratio - 1) < 0.000001) this.ratio = 1;
    return this.ratio;
  }

  readStereo(options) {
    const buffer = options.buffer;
    const leftOutput = options.leftOutput;
    const rightOutput = options.rightOutput;
    const bufferLength = buffer ? buffer.length : 0;
    const readIndex = Math.max(0, options.readIndex || 0);
    const count = Math.max(0, options.count || 0);
    const frames = Math.max(0, options.frames || 0);
    const availableFrames = Math.floor(count / 2);
    if (!buffer || bufferLength === 0 || !leftOutput || !rightOutput || frames <= 0 || availableFrames <= 0) {
      return { frames: 0, consumedSamples: 0 };
    }
    this.updateRatio(!!options.adaptiveEnabled, !!options.pendingStart, !!options.outputStarted, options.bufferedSeconds, options.targetSeconds);
    let frame = 0;
    let position = this.readFraction;
    while (frame < frames) {
      const baseFrame = Math.floor(position);
      if (baseFrame >= availableFrames) break;
      const nextFrame = Math.min(baseFrame + 1, availableFrames - 1);
      const frac = position - baseFrame;
      const baseIndex = (readIndex + baseFrame * 2) % bufferLength;
      const nextIndex = (readIndex + nextFrame * 2) % bufferLength;
      const leftA = buffer[baseIndex] || 0;
      const rightA = buffer[(baseIndex + 1) % bufferLength] || 0;
      const leftB = buffer[nextIndex] || 0;
      const rightB = buffer[(nextIndex + 1) % bufferLength] || 0;
      leftOutput[frame] = leftA + (leftB - leftA) * frac;
      rightOutput[frame] = rightA + (rightB - rightA) * frac;
      position += this.ratio;
      frame++;
    }
    const consumedFrames = Math.min(availableFrames, Math.floor(position));
    if (consumedFrames > 0) position -= consumedFrames;
    this.readFraction = count - consumedFrames * 2 <= 0 ? 0 : position;
    return { frames: frame, consumedSamples: consumedFrames * 2 };
  }
}

function buildRxAudioOutputWorkletSource() {
  return `
class RxAdaptiveResampler {
  constructor() {
    this.ratio = 1;
    this.readFraction = 0;
  }

  reset() {
    this.ratio = 1;
    this.readFraction = 0;
  }

  resetReadPosition() {
    this.readFraction = 0;
  }

  setEnabled(enabled) {
    if (!enabled) this.ratio = 1;
  }

  updateRatio(adaptiveEnabled, pendingStart, outputStarted, bufferedSeconds, targetSeconds) {
    let targetRatio = 1;
    if (adaptiveEnabled && !pendingStart && outputStarted && targetSeconds > 0) {
      const bufferedMs = Math.max(0, Number(bufferedSeconds) || 0) * 1000;
      const targetMs = Math.max(0, Number(targetSeconds) || 0) * 1000;
      const deadbandMs = Math.max(10, Math.min(30, targetMs * 0.15));
      const errorMs = bufferedMs - targetMs;
      if (Math.abs(errorMs) > deadbandMs) {
        const ppm = Math.max(-2000, Math.min(2000, errorMs * 6));
        targetRatio = 1 + ppm / 1000000;
      }
    }
    this.ratio += (targetRatio - this.ratio) * 0.05;
    if (!Number.isFinite(this.ratio) || Math.abs(this.ratio - 1) < 0.000001) this.ratio = 1;
    return this.ratio;
  }

  readStereo(options) {
    const buffer = options.buffer;
    const leftOutput = options.leftOutput;
    const rightOutput = options.rightOutput;
    const bufferLength = buffer ? buffer.length : 0;
    const readIndex = Math.max(0, options.readIndex || 0);
    const count = Math.max(0, options.count || 0);
    const frames = Math.max(0, options.frames || 0);
    const availableFrames = Math.floor(count / 2);
    if (!buffer || bufferLength === 0 || !leftOutput || !rightOutput || frames <= 0 || availableFrames <= 0) {
      return { frames: 0, consumedSamples: 0 };
    }
    this.updateRatio(!!options.adaptiveEnabled, !!options.pendingStart, !!options.outputStarted, options.bufferedSeconds, options.targetSeconds);
    let frame = 0;
    let position = this.readFraction;
    while (frame < frames) {
      const baseFrame = Math.floor(position);
      if (baseFrame >= availableFrames) break;
      const nextFrame = Math.min(baseFrame + 1, availableFrames - 1);
      const frac = position - baseFrame;
      const baseIndex = (readIndex + baseFrame * 2) % bufferLength;
      const nextIndex = (readIndex + nextFrame * 2) % bufferLength;
      const leftA = buffer[baseIndex] || 0;
      const rightA = buffer[(baseIndex + 1) % bufferLength] || 0;
      const leftB = buffer[nextIndex] || 0;
      const rightB = buffer[(nextIndex + 1) % bufferLength] || 0;
      leftOutput[frame] = leftA + (leftB - leftA) * frac;
      rightOutput[frame] = rightA + (rightB - rightA) * frac;
      position += this.ratio;
      frame++;
    }
    const consumedFrames = Math.min(availableFrames, Math.floor(position));
    if (consumedFrames > 0) position -= consumedFrames;
    this.readFraction = count - consumedFrames * 2 <= 0 ? 0 : position;
    return { frames: frame, consumedSamples: consumedFrames * 2 };
  }
}
class TciAudioOutputProcessor extends AudioWorkletProcessor {
  constructor(options) {
    super();
    const processorOptions = options && options.processorOptions ? options.processorOptions : {};
    this.startBufferSeconds = Math.max(0.02, Number(processorOptions.startBufferSeconds) || 0.12);
    this.maxBufferSeconds = Math.max(this.startBufferSeconds + 0.04, Number(processorOptions.maxBufferSeconds) || 0.5);
    this.capacitySeconds = Math.max(this.maxBufferSeconds + 0.04, Number(processorOptions.capacitySeconds) || 1);
    this.buffer = new Float32Array(Math.max(4096, Math.ceil(sampleRate * this.capacitySeconds) * 2));
    this.readIndex = 0;
    this.writeIndex = 0;
    this.count = 0;
    this.pendingStart = true;
    this.outputStarted = false;
    this.adaptiveResamplingEnabled = true;
    this.resampler = new RxAdaptiveResampler();
    this.reportCounter = 0;
    this.port.onmessage = (event) => this.handleMessage(event.data || {});
  }

  handleMessage(data) {
    if (data.type === "clear") {
      this.clear();
    } else if (data.type === "config") {
      this.startBufferSeconds = Math.max(0.02, Number(data.startSeconds) || this.startBufferSeconds);
      this.maxBufferSeconds = Math.max(this.startBufferSeconds + 0.04, Number(data.maxSeconds) || this.maxBufferSeconds);
      this.adaptiveResamplingEnabled = data.adaptiveEnabled !== false;
      this.resampler.setEnabled(this.adaptiveResamplingEnabled);
      if (data.forceRefill && this.bufferedSeconds() < this.startBufferSeconds) {
        this.pendingStart = true;
        this.outputStarted = false;
      }
    } else if (data.type === "samples" && data.samples) {
      this.write(data.samples);
    }
  }

  clear() {
    this.readIndex = 0;
    this.writeIndex = 0;
    this.count = 0;
    this.pendingStart = true;
    this.outputStarted = false;
    this.resampler.reset();
  }

  bufferedSeconds() {
    return (this.count / 2) / sampleRate;
  }

  dropOldestSamples(drop, reason) {
    const evenDrop = Math.min(this.count, Math.max(0, drop + (drop % 2)));
    if (evenDrop <= 0) return;
    this.readIndex = (this.readIndex + evenDrop) % this.buffer.length;
    this.count -= evenDrop;
    this.resampler.resetReadPosition();
    this.pendingStart = this.bufferedSeconds() < this.startBufferSeconds;
    this.port.postMessage({ type: "diagnostic", kind: "drop", reason, droppedFrames: Math.floor(evenDrop / 2), bufferedFrames: Math.floor(this.count / 2), sampleRate });
  }

  trimToMaxBuffer() {
    if (this.bufferedSeconds() <= this.maxBufferSeconds) return;
    const targetFrames = Math.max(0, Math.floor(sampleRate * Math.max(this.startBufferSeconds, this.maxBufferSeconds * 0.62)));
    const targetSamples = Math.min(this.count, targetFrames * 2);
    this.dropOldestSamples(this.count - targetSamples, "worklet-buffer-trim");
  }

  write(samples) {
    if (!samples || !samples.length) return;
    this.trimToMaxBuffer();
    const evenLength = samples.length - (samples.length % 2);
    const overflow = Math.max(0, this.count + evenLength - this.buffer.length);
    if (overflow > 0) this.dropOldestSamples(overflow, "worklet-overflow");
    const available = this.buffer.length - this.count;
    const count = Math.min(evenLength, available - (available % 2));
    if (count <= 0) return;
    const first = Math.min(count, this.buffer.length - this.writeIndex);
    this.buffer.set(samples.subarray(0, first), this.writeIndex);
    if (count > first) this.buffer.set(samples.subarray(first, count), 0);
    this.writeIndex = (this.writeIndex + count) % this.buffer.length;
    this.count += count;
  }

  process(inputs, outputs) {
    const output = outputs[0];
    const left = output && output[0];
    const right = output && output[1];
    if (!left || !right) return true;
    left.fill(0);
    right.fill(0);
    if (this.pendingStart) {
      if (this.bufferedSeconds() < this.startBufferSeconds) {
        if (this.outputStarted) this.port.postMessage({ type: "diagnostic", kind: "underrun", bufferedFrames: Math.floor(this.count / 2), sampleRate });
        this.report();
        return true;
      }
      this.pendingStart = false;
      this.outputStarted = true;
    }
    const frames = Math.min(left.length, right.length);
    const outputFrames = this.readAdaptive(left, right, frames);
    if (outputFrames < frames) this.pendingStart = true;
    if (this.count === 0) this.pendingStart = true;
    this.report();
    return true;
  }

  readAdaptive(left, right, frames) {
    const result = this.resampler.readStereo({
      buffer: this.buffer,
      readIndex: this.readIndex,
      count: this.count,
      leftOutput: left,
      rightOutput: right,
      frames,
      adaptiveEnabled: this.adaptiveResamplingEnabled,
      pendingStart: this.pendingStart,
      outputStarted: this.outputStarted,
      bufferedSeconds: this.bufferedSeconds(),
      targetSeconds: this.startBufferSeconds
    });
    if (result.consumedSamples > 0) {
      this.readIndex = (this.readIndex + result.consumedSamples) % this.buffer.length;
      this.count -= result.consumedSamples;
    }
    return result.frames;
  }

  report() {
    this.reportCounter++;
    if (this.reportCounter >= 16) {
      this.reportCounter = 0;
      this.port.postMessage({ type: "buffered", frames: Math.floor(this.count / 2), adaptiveRatio: this.resampler.ratio });
    }
  }
}
registerProcessor("tci-audio-output", TciAudioOutputProcessor);
`;
}
;
class RingBuffer {
  constructor(capacity) {
    this.buffer = new Float32Array(capacity);
    this.writeIndex = 0;
    this.count = 0;
  }

  write(samples) {
    for (let i = 0; i < samples.length; i++) {
      this.buffer[this.writeIndex] = samples[i];
      this.writeIndex = (this.writeIndex + 1) % this.buffer.length;
      this.count = Math.min(this.count + 1, this.buffer.length);
    }
  }

  readLatest(length) {
    const output = new Float32Array(length);
    return this.readLatestInto(output, length);
  }

  readLatestInto(output, length = output ? output.length : 0) {
    if (!output || length <= 0) return new Float32Array(0);
    if (output.length !== length) output = new Float32Array(length);
    output.fill(0);
    const available = Math.min(length, this.count);
    const start = (this.writeIndex - available + this.buffer.length) % this.buffer.length;
    const destStart = length - available;
    for (let i = 0; i < available; i++) output[destStart + i] = this.buffer[(start + i) % this.buffer.length];
    return output;
  }
}
;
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
;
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
;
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
;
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
;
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
;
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
;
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
;
"use strict";

function scheduleRender(flags = RENDER_DIRTY_ALL) {
  state.renderDirtyFlags |= flags;
  if (document.hidden) return;
  if (state.renderPending) return;
  state.renderPending = true;
  requestAnimationFrame(render);
}

function scheduleReadoutRender(force) {
  const now = performance.now();
  if (!force && state.lastReadoutRenderAt && now - state.lastReadoutRenderAt < READOUT_RENDER_INTERVAL_MS) return;
  scheduleRender(RENDER_DIRTY_READOUTS);
}

function isControlsPaneVisible() {
  return true;
}

function isSideMeterVisible() {
  return !!state.sideMeterFloating || (!state.sideMeterCollapsed && isControlsPaneVisible());
}

function isAudioSpectrumVisible() {
  return !state.sideAudioCollapsed && isControlsPaneVisible();
}

function isLinkQualityVisible() {
  return !state.sideLinkCollapsed && isControlsPaneVisible();
}

function setTextIfChanged(node, text) {
  if (node && node.textContent !== text) node.textContent = text;
}

function render() {
  state.renderPending = false;
  const flags = state.renderDirtyFlags;
  state.renderDirtyFlags = 0;
  const now = performance.now();
  const readoutsDue = !state.lastReadoutRenderAt || now - state.lastReadoutRenderAt >= READOUT_RENDER_INTERVAL_MS;
  const audioDirty = (flags & RENDER_DIRTY_AUDIO) !== 0;
  const rfDirty = (flags & RENDER_DIRTY_RF) !== 0;
  const overlayDirty = (flags & RENDER_DIRTY_OVERLAY) !== 0;
  const meterVisible = isSideMeterVisible();
  const audioVisible = isAudioSpectrumVisible();

  let audioSpectrumUpdated = false;
  if (audioDirty && audioVisible && state.audioRing && state.audioRing.count > 0) {
    state.lastAudioAnalysisAt = now;
    const audioSamples = state.audioRing.readLatestInto(state.audioAnalysisBuffer, state.audioAnalysisBuffer.length);
    const audioSpectrum = state.audioAnalyzer.analyzeMono(audioSamples);
    if (audioSpectrum.length) {
      state.lastAudioSpectrum = audioSpectrum;
      audioSpectrumUpdated = true;
    }
  }
  if (audioVisible && (audioDirty || audioSpectrumUpdated) && state.lastAudioSpectrum.length) {
    const visibleAudioSpectrum = getVisibleAudioSpectrum(state.lastAudioSpectrum, state.lastAudioRate || intValue(el.audioRate, 48000));
    drawSpectrum(el.audioCanvas, visibleAudioSpectrum, AUDIO_MIN_DB, AUDIO_MAX_DB, false, audioOverlay(), {
      startHz: 0,
      spanHz: getAudioDisplayMaxHz(state.lastAudioRate || intValue(el.audioRate, 48000)),
      labelMode: "audio"
    });
    if (audioSpectrumUpdated) {
      drawWaterfall(el.audioWaterfall, visibleAudioSpectrum, AUDIO_MIN_DB, AUDIO_MAX_DB, { labelMode: "audio" });
    }
  }

  const shouldDrawRf = rfDirty || overlayDirty;
  const rfAnalysisDue = rfDirty;
  if (rfAnalysisDue && state.rfActive && state.activeRfMode === "IQ") {
    const iq = state.iqRing.readLatestInto(state.iqAnalysisI, state.iqAnalysisQ, state.iqAnalysisI.length);
    const rfSpectrum = state.iqAnalyzer.analyzeIq(iq.i, iq.q);
    if (rfSpectrum.length) {
      updateRfRawDbmRangeFromSpectrum(rfSpectrum);
      state.lastRfSpectrum = applyRfAveraging(rfSpectrum);
      invalidateRfSpectrumScale();
      state.rfFrames++;
    }
  } else if (rfAnalysisDue && state.activeRfMode !== "Display") {
    resetRfAveragingState();
  }

  const minDb = state.activeDisplayMinDbm;
  const maxDb = state.activeDisplayMaxDbm;
  const renderRfSpectrum = getRenderableRfSpectrum(minDb, maxDb);
  if (shouldDrawRf) {
    const rfGeometryReady = isRfOverlayGeometryReady();
    const currentRfOverlay = rfGeometryReady ? rfOverlay(0) : null;
    const splitRfOverlay = rfGeometryReady ? rfOverlay(1) : null;
    const renderRfOverlay = currentRfOverlay || (rfGeometryReady && state.activeRfMode !== "Display" ? placeholderRfOverlay(0) : null);
    const panelRfOverlay = currentRfOverlay;
    if (!isRfSpectrumPlotHidden()) {
      drawSpectrum(el.rfCanvas, renderRfSpectrum, minDb, maxDb, state.activeRfMode !== "Display", renderRfOverlay, {
        startHz: renderRfOverlay ? renderRfOverlay.startOffsetHz : 0,
        spanHz: renderRfOverlay ? renderRfOverlay.span : intValue(el.iqRate, 96000),
        centerFrequencyHz: renderRfOverlay ? renderRfOverlay.centerFrequencyHz : intValue(el.frequency, 7100000),
        labelMode: "rf",
        hasNoiseFloorDbm: state.hasNoiseFloorDbm,
        noiseFloorDbm: state.noiseFloorDbm,
        noiseFloorInvalid: state.noiseFloorInvalid,
        rfDbmHoverMode: state.rfDbmDragMode || state.rfDbmHoverMode,
        spectrumHidden: false,
        separateFrequencyBar: true
      });
    } else {
      clearCanvasNow(el.rfCanvas);
    }
    if (renderRfOverlay) drawRfFrequencyCanvas(renderRfOverlay);
    else clearCanvasNow(el.rfFrequencyCanvas);
    presentRfWaterfallBuffer();
    updateRfOverlayPanel(panelRfOverlay, 0);
    updateRfOverlayPanel(splitRfOverlay, 1);
    layoutRfOverlayPanels(panelRfOverlay, splitRfOverlay);
    drawRfWaterfallOverlayCanvas(renderRfOverlay);
  }

  if (meterVisible) drawSideMeter();

  if (readoutsDue) {
    state.lastReadoutRenderAt = now;
    updateAudioReadouts();
    updateRfReadouts();
  }
  applyPermissionRestrictionsOnly();
}
;
"use strict";

function getCanvasContext(canvas, options) {
  if (!canvas) return null;
  const key = options && options.willReadFrequently ? "2d-read" : "2d";
  let cached = state.canvasContexts.get(canvas);
  if (!cached) {
    cached = {};
    state.canvasContexts.set(canvas, cached);
  }
  if (!cached[key]) cached[key] = canvas.getContext("2d", options);
  return cached[key];
}

function getCachedImageRow(canvas, width) {
  let cached = state.imageRowCache.get(canvas);
  if (!cached || cached.width !== width) {
    const ctx = getCanvasContext(canvas, { willReadFrequently: true });
    cached = { width, image: ctx.createImageData(width, 1) };
    state.imageRowCache.set(canvas, cached);
  }
  return cached.image;
}

function getCanvasDpr() {
  return Math.max(1, Math.min(2, window.devicePixelRatio || 1));
}

function getCanvasScaledPx(value) {
  return Math.max(1, Math.round(value * getCanvasDpr()));
}

function resizeCanvas(canvas) {
  const rect = canvas.getBoundingClientRect();
  const dpr = getCanvasDpr();
  const width = Math.max(1, Math.ceil(rect.width * dpr));
  const height = Math.max(1, Math.ceil(rect.height * dpr));
  if (canvas.width !== width || canvas.height !== height) {
    canvas.width = width;
    canvas.height = height;
    canvas._waterfallInitialized = false;
    state.imageRowCache.delete(canvas);
    state.spectrumBackgroundCache.delete(canvas);
  }
  return { width, height };
}

function getPlotBounds(width, height, compact = false) {
  const left = compact ? 0 : getCanvasScaledPx(RF_SCALE_LEFT_PX);
  const right = compact ? 0 : getCanvasScaledPx(RF_SCALE_RIGHT_PX);
  const top = compact ? 0 : getCanvasScaledPx(18);
  const bottom = compact ? 0 : getCanvasScaledPx(28);
  return {
    left,
    top,
    right: Math.max(left + 1, width - right),
    bottom: Math.max(top + 1, height - bottom),
    width: Math.max(1, width - left - right),
    height: Math.max(1, height - top - bottom)
  };
}

function getWaterfallPlotBounds(width, height, labelMode) {
  if (labelMode === "audio") {
    const left = getCanvasScaledPx(RF_SCALE_LEFT_PX);
    const right = getCanvasScaledPx(RF_SCALE_RIGHT_PX);
    const top = 0;
    const bottom = height;
    return {
      left,
      top,
      right: Math.max(left + 1, width - right),
      bottom: Math.max(top + 1, bottom),
      width: Math.max(1, width - left - right),
      height: Math.max(1, bottom - top)
    };
  }
  return getPlotBounds(width, height, true);
}

function getRfScaleLeftCssWidth() {
  return RF_SCALE_LEFT_PX;
}

function getRfScaleLeftCanvasWidth(plot) {
  const scaleWidth = getCanvasScaledPx(RF_SCALE_LEFT_PX);
  return Math.max(getCanvasScaledPx(12), plot.left > 0 ? plot.left : Math.min(plot.right, scaleWidth));
}

function getCssPlotBounds(canvas, compact = false) {
  const rect = canvas.getBoundingClientRect();
  const dpr = getCanvasDpr();
  const plot = !compact && canvas === el.rfCanvas ? getRfSpectrumOnlyPlotBounds(rect.width * dpr, rect.height * dpr) : getPlotBounds(rect.width * dpr, rect.height * dpr, compact);
  if (!compact && canvas === el.rfCanvas && isRfSpectrumPlotHidden()) {
    plot.top = 0;
    plot.bottom = 0;
    plot.height = 0;
  }
  return {
    left: plot.left / dpr,
    top: plot.top / dpr,
    right: plot.right / dpr,
    bottom: plot.bottom / dpr,
    width: plot.width / dpr,
    height: plot.height / dpr
  };
}

function getRfSpectrumOnlyPlotBounds(width, height) {
  const left = 0;
  const right = 0;
  const top = 0;
  const bottom = 0;
  return {
    left,
    top,
    right: Math.max(left + 1, width - right),
    bottom: Math.max(top + 1, height - bottom),
    width: Math.max(1, width - left - right),
    height: Math.max(1, height - top - bottom)
  };
}

function getRfFrequencyBarPlotBounds(width, height) {
  const left = 0;
  const right = 0;
  return {
    left,
    top: 0,
    right: Math.max(left + 1, width - right),
    bottom: 0,
    width: Math.max(1, width - left - right),
    height: 0
  };
}

function getCssFrequencyBarPlotBounds() {
  const rect = el.rfFrequencyCanvas.getBoundingClientRect();
  const dpr = getCanvasDpr();
  const plot = getRfFrequencyBarPlotBounds(rect.width * dpr, rect.height * dpr);
  return {
    left: plot.left / dpr,
    top: 0,
    right: plot.right / dpr,
    bottom: 0,
    width: plot.width / dpr,
    height: 0
  };
}

function getCssWaterfallOverlayPlotBounds() {
  const bodyRect = (el.rfBody || el.rfSlot).getBoundingClientRect();
  const waterfallRect = el.rfWaterfall.getBoundingClientRect();
  const dpr = getCanvasDpr();
  const plot = getPlotBounds(waterfallRect.width * dpr, waterfallRect.height * dpr, true);
  const leftOffset = waterfallRect.left - bodyRect.left;
  const topOffset = waterfallRect.top - bodyRect.top;
  return {
    left: leftOffset + plot.left / dpr,
    top: topOffset + plot.top / dpr,
    right: leftOffset + plot.right / dpr,
    bottom: topOffset + plot.bottom / dpr,
    width: plot.width / dpr,
    height: plot.height / dpr
  };
}

function getCssRfSpectrumPlotBoundsInBody() {
  const bodyRect = (el.rfBody || el.rfSlot).getBoundingClientRect();
  const canvasRect = el.rfCanvas.getBoundingClientRect();
  const plot = getCssPlotBounds(el.rfCanvas, false);
  const leftOffset = canvasRect.left - bodyRect.left;
  const topOffset = canvasRect.top - bodyRect.top;
  return {
    left: leftOffset + plot.left,
    top: topOffset + plot.top,
    right: leftOffset + plot.right,
    bottom: topOffset + plot.bottom,
    width: plot.width,
    height: plot.height
  };
}

function csharpAlpha(value) {
  return clamp(value, 0, 255) / 255;
}

function getSpectrumBackground(canvas, width, height, plot, minDb, maxDb, options) {
  const key = `${width}:${height}:${plot.left}:${plot.top}:${plot.right}:${plot.bottom}:${minDb}:${maxDb}:${options.labelMode || ""}:${options.startHz || 0}:${options.spanHz || 0}:${options.centerFrequencyHz || 0}:${options.separateFrequencyBar ? 1 : 0}:${options.rfDbmHoverMode || ""}`;
  let cached = state.spectrumBackgroundCache.get(canvas);
  if (!cached || cached.key !== key) {
    const background = document.createElement("canvas");
    background.width = width;
    background.height = height;
    const backgroundCtx = background.getContext("2d");
    drawGrid(backgroundCtx, width, height, plot, minDb, maxDb, options);
    cached = { key, canvas: background };
    state.spectrumBackgroundCache.set(canvas, cached);
  }
  return cached.canvas;
}
;
"use strict";

function initialiseSideMeterImage() {
  if (!SIDE_METER_IMAGE) return;
  SIDE_METER_IMAGE.addEventListener("load", () => {
    sideMeterImageReady = true;
    scheduleRender(RENDER_DIRTY_READOUTS);
  });
  SIDE_METER_IMAGE.addEventListener("error", () => {
    sideMeterImageReady = false;
    scheduleRender(RENDER_DIRTY_READOUTS);
  });
  SIDE_METER_IMAGE.src = SIDE_METER_IMAGE_SRC;
  if (SIDE_METER_IMAGE.complete && SIDE_METER_IMAGE.naturalWidth > 0) sideMeterImageReady = true;
  if (SIDE_METER_FLOAT_IMAGE) {
    SIDE_METER_FLOAT_IMAGE.addEventListener("load", () => {
      sideMeterFloatImageReady = true;
      scheduleRender(RENDER_DIRTY_READOUTS);
    });
    SIDE_METER_FLOAT_IMAGE.addEventListener("error", () => {
      sideMeterFloatImageReady = false;
      scheduleRender(RENDER_DIRTY_READOUTS);
    });
    SIDE_METER_FLOAT_IMAGE.src = SIDE_METER_FLOAT_IMAGE_SRC;
    if (SIDE_METER_FLOAT_IMAGE.complete && SIDE_METER_FLOAT_IMAGE.naturalWidth > 0) sideMeterFloatImageReady = true;
  }
}

function getSideMeterPoint(percent, points) {
  const value = clamp(Number(percent), 0, 100);
  for (let index = 1; index < points.length; index++) {
    const previous = points[index - 1];
    const next = points[index];
    if (value <= next.percent) {
      const span = Math.max(0.0001, next.percent - previous.percent);
      const amount = clamp((value - previous.percent) / span, 0, 1);
      return {
        x: previous.x + (next.x - previous.x) * amount,
        y: previous.y + (next.y - previous.y) * amount
      };
    }
  }
  const last = points[points.length - 1];
  return { x: last.x, y: last.y };
}

function getSideMeterValuePoint(value, points) {
  const number = Number(value);
  const first = points[0];
  if (!Number.isFinite(number) || number <= first.value) return { x: first.x, y: first.y };
  for (let index = 1; index < points.length; index++) {
    const previous = points[index - 1];
    const next = points[index];
    if (number <= next.value) {
      const span = Math.max(0.0001, next.value - previous.value);
      const amount = clamp((number - previous.value) / span, 0, 1);
      return {
        x: previous.x + (next.x - previous.x) * amount,
        y: previous.y + (next.y - previous.y) * amount
      };
    }
  }
  const last = points[points.length - 1];
  return { x: last.x, y: last.y };
}

function getSideMeterNeedlePoint(percent) {
  return getSideMeterPoint(percent, SIDE_METER_SCALE_POINTS);
}

function getSideMeterPowerNeedlePoint(percent) {
  return getSideMeterPoint(percent, SIDE_METER_POWER_SCALE_POINTS);
}

function getSideMeterSwrNeedlePoint(swr) {
  return getSideMeterValuePoint(swr, SIDE_METER_SWR_SCALE_POINTS);
}

function drawSideMeterNeedle(ctx, left, top, scale, percent, pointGetter = getSideMeterNeedlePoint, foregroundColour = "#ffffff") {
  const pivotX = left + SIDE_METER_PIVOT.x * scale;
  const pivotY = top + SIDE_METER_PIVOT.y * scale;
  const point = pointGetter(percent);
  const targetX = left + point.x * scale;
  const targetY = top + point.y * scale;
  const dx = targetX - pivotX;
  const dy = targetY - pivotY;
  const length = Math.max(1, Math.sqrt(dx * dx + dy * dy));
  const tail = Math.min(18 * scale, length * 0.10);
  const startX = pivotX - (dx / length) * tail;
  const startY = pivotY - (dy / length) * tail;
  ctx.save();
  ctx.lineCap = "round";
  ctx.strokeStyle = "rgba(0, 0, 0, 0.82)";
  ctx.lineWidth = Math.max(3, 4.6 * scale);
  ctx.beginPath();
  ctx.moveTo(startX, startY);
  ctx.lineTo(targetX, targetY);
  ctx.stroke();
  ctx.strokeStyle = foregroundColour;
  ctx.lineWidth = Math.max(1.5, 2.3 * scale);
  ctx.beginPath();
  ctx.moveTo(startX, startY);
  ctx.lineTo(targetX, targetY);
  ctx.stroke();
  ctx.fillStyle = foregroundColour;
  ctx.beginPath();
  ctx.arc(pivotX, pivotY, Math.max(2.2, 3.2 * scale), 0, Math.PI * 2);
  ctx.fill();
  ctx.restore();
}

function formatSideMeterPowerNumber(value) {
  const watts = Number(value);
  if (!Number.isFinite(watts)) return "0";
  const rounded = Math.round(watts);
  if (Math.abs(watts - rounded) < 0.05) return String(rounded);
  return watts.toFixed(watts >= 10 ? 1 : 2).replace(/\.0+$/, "").replace(/(\.\d*[1-9])0+$/, "$1");
}

function formatSideMeterTxHeaderNumber(value) {
  const number = Number(value);
  return Number.isFinite(number) ? number.toFixed(1) : "n/a";
}

function getSideMeterModelMaxPowerWatts() {
  const watts = Number(state.radioModelMaxPowerWatts);
  return Number.isFinite(watts) && watts > 0 ? watts : DEFAULT_TX_POWER_MAX_WATTS;
}

function drawSideMeterPowerLabels(ctx, left, top, scale) {
  const maxPowerWatts = getSideMeterModelMaxPowerWatts();
  ctx.save();
  ctx.textAlign = "center";
  ctx.textBaseline = "middle";
  ctx.font = `${Math.max(9, Math.round(14 * scale))}px Segoe UI, Arial, sans-serif`;
  for (let index = 0; index < SIDE_METER_POWER_LABEL_FACTORS.length; index++) {
    const point = SIDE_METER_POWER_LABEL_POINTS[index];
    const label = formatSideMeterPowerNumber(maxPowerWatts * SIDE_METER_POWER_LABEL_FACTORS[index]) + (index === SIDE_METER_POWER_LABEL_FACTORS.length - 1 ? "W" : "");
    const x = left + point.x * scale;
    const y = top + point.y * scale;
    ctx.fillStyle = "#ffffff";
    ctx.fillText(label, x, y);
  }
  ctx.restore();
}

function getSideMeterTxReceiverIndex() {
  if (state.hasTxRouting && Number.isFinite(Number(state.txReceiverIndex))) return Math.max(0, Math.round(Number(state.txReceiverIndex)));
  return receiver();
}

function getSideMeterTxSnapshot() {
  const txRx = getSideMeterTxReceiverIndex();
  if (txRx === receiver()) return state;
  return getReceiverStateSnapshot(txRx);
}

function shouldDrawSideMeterTxNeedle() {
  const snapshot = getSideMeterTxSnapshot();
  return !!(state.txSourceRequested || state.txActive || snapshot && snapshot.txActive);
}

function resetSideMeterTxPowerSmoothing(snapshot) {
  if (!snapshot) return;
  snapshot.txPowerSmoothedWatts = 0;
  snapshot.txPowerSmoothingInitialized = false;
  snapshot.txPowerSmoothingLastAt = 0;
}

function getSmoothedSideMeterTxPeakWatts(snapshot, targetWatts) {
  if (!snapshot) return null;
  const target = Number(targetWatts);
  if (!Number.isFinite(target)) {
    resetSideMeterTxPowerSmoothing(snapshot);
    return null;
  }
  const now = performance.now();
  const current = Number(snapshot.txPowerSmoothedWatts);
  const lastAt = Number(snapshot.txPowerSmoothingLastAt);
  if (!snapshot.txPowerSmoothingInitialized || !Number.isFinite(current) || !Number.isFinite(lastAt) || lastAt <= 0) {
    snapshot.txPowerSmoothedWatts = target;
    snapshot.txPowerSmoothingInitialized = true;
    snapshot.txPowerSmoothingLastAt = now;
    return target;
  }
  const elapsedMs = clamp(now - lastAt, 0, 1000);
  snapshot.txPowerSmoothingLastAt = now;
  const baseFactor = target > current ? TX_POWER_METER_ATTACK : TX_POWER_METER_DECAY;
  const intervalCount = elapsedMs / TX_SENSOR_UPDATE_INTERVAL_MS;
  const factor = clamp(1 - Math.pow(1 - baseFactor, intervalCount), 0, 1);
  const smoothed = current + (target - current) * factor;
  snapshot.txPowerSmoothedWatts = smoothed;
  return smoothed;
}

function getSideMeterTxPeakWatts(snapshot = getSideMeterTxSnapshot()) {
  if (!snapshot || !snapshot.hasTxSensors) return null;
  const lastAt = Number(snapshot.txSensorsLastAt) || 0;
  if (lastAt > 0 && performance.now() - lastAt > TX_SENSOR_STALE_MS) return null;
  const peakWatts = Number(snapshot.txSensorsPeakWatts);
  return Number.isFinite(peakWatts) ? Math.max(0, peakWatts) : null;
}

function getSideMeterTxSwr(snapshot = getSideMeterTxSnapshot()) {
  if (!snapshot || !snapshot.hasTxSensors) return null;
  const lastAt = Number(snapshot.txSensorsLastAt) || 0;
  if (lastAt > 0 && performance.now() - lastAt > TX_SENSOR_STALE_MS) return null;
  const swr = Number(snapshot.txSensorsSwr);
  return Number.isFinite(swr) && swr >= 1 ? swr : null;
}

function drawSideMeter() {
  if (!el.sideMeterCanvas) return;
  const size = resizeCanvas(el.sideMeterCanvas);
  const ctx = getCanvasContext(el.sideMeterCanvas);
  if (!ctx) return;
  ctx.clearRect(0, 0, size.width, size.height);
  if (!state.sideMeterFloating) {
    ctx.fillStyle = "#1b1f24";
    ctx.fillRect(0, 0, size.width, size.height);
  }
  const padding = Math.max(6, Math.round(Math.min(size.width, size.height) * 0.04));
  const availableWidth = Math.max(1, size.width - padding * 2);
  const availableHeight = Math.max(1, size.height - padding * 2);
  const scale = Math.min(availableWidth / SIDE_METER_IMAGE_WIDTH, availableHeight / SIDE_METER_IMAGE_HEIGHT);
  const drawWidth = SIDE_METER_IMAGE_WIDTH * scale;
  const drawHeight = SIDE_METER_IMAGE_HEIGHT * scale;
  const left = Math.round((size.width - drawWidth) / 2);
  const top = Math.round((size.height - drawHeight) / 2);
  const image = state.sideMeterFloating && sideMeterFloatImageReady ? SIDE_METER_FLOAT_IMAGE : SIDE_METER_IMAGE;
  const ready = image === SIDE_METER_FLOAT_IMAGE ? sideMeterFloatImageReady || (SIDE_METER_FLOAT_IMAGE.complete && SIDE_METER_FLOAT_IMAGE.naturalWidth > 0) : sideMeterImageReady || (SIDE_METER_IMAGE.complete && SIDE_METER_IMAGE.naturalWidth > 0);
  if (ready) ctx.drawImage(image, left, top, drawWidth, drawHeight);
  else {
    ctx.fillStyle = "rgba(159, 176, 184, 0.82)";
    ctx.font = `${Math.max(11, Math.round(12 * scale))}px Segoe UI, Arial, sans-serif`;
    ctx.textAlign = "center";
    ctx.fillText(state.sideMeterFloating ? "meter-small-float.png" : "meter-small.png", size.width / 2, Math.max(18, size.height * 0.36));
  }
  drawSideMeterPowerLabels(ctx, left, top, scale);
  const txMode = shouldDrawSideMeterTxNeedle();
  let text = "n/a";
  ctx.save();
  ctx.beginPath();
  ctx.rect(left, top, drawWidth, drawHeight);
  ctx.clip();
  if (txMode) {
    const txSnapshot = getSideMeterTxSnapshot();
    const peakWatts = getSideMeterTxPeakWatts(txSnapshot);
    const swr = getSideMeterTxSwr(txSnapshot);
    if (peakWatts !== null) {
      const smoothedPeakWatts = getSmoothedSideMeterTxPeakWatts(txSnapshot, peakWatts);
      const maxPowerWatts = getSideMeterModelMaxPowerWatts();
      const powerPercent = clamp((smoothedPeakWatts / (maxPowerWatts * 1.5)) * 100, 0, 100);
      drawSideMeterNeedle(ctx, left, top, scale, powerPercent, getSideMeterPowerNeedlePoint, SIDE_METER_POWER_NEEDLE_COLOUR);
    } else {
      resetSideMeterTxPowerSmoothing(txSnapshot);
      drawSideMeterNeedle(ctx, left, top, scale, 0, getSideMeterPowerNeedlePoint, SIDE_METER_POWER_NEEDLE_COLOUR);
    }
    if (peakWatts !== null || swr !== null) text = `${formatSideMeterTxHeaderNumber(swr)} SWR ${formatSideMeterTxHeaderNumber(peakWatts)} W pk`;
    drawSideMeterNeedle(ctx, left, top, scale, swr !== null ? swr : 1, getSideMeterSwrNeedlePoint, SIDE_METER_SWR_NEEDLE_COLOUR);
  } else {
    const channelIndex = channel();
    const signalDbm = state.hasSignalDbm ? getActiveSmeterSignalDbm() : -200;
    const hasSignalDbm = state.hasSignalDbm && Number.isFinite(signalDbm);
    const needleDbm = hasSignalDbm ? getSmoothedSmeterBarDbm(signalDbm, channelIndex) : -200;
    if (!hasSignalDbm) resetSmeterBarSmoothing(channelIndex);
    const needleMeter = dbmToSUnit(clampMeterNeedleDbm(needleDbm), channelIndex);
    const textMeter = dbmToSUnit(signalDbm, channelIndex);
    drawSideMeterNeedle(ctx, left, top, scale, hasSignalDbm ? needleMeter.hold : 0);
    text = hasSignalDbm ? state.sMeterDisplayMode === "dbm" ? `${formatMeterDbm(signalDbm)} dBm` : textMeter.text : "n/a";
  }
  ctx.restore();
  setTextIfChanged(el.sideMeterValueText, text);
}
;
"use strict";

function getAudioSpectrumBitmap(canvas, width, height) {
  let bitmap = canvas._audioSpectrumBitmap;
  if (!bitmap || bitmap.width !== width || bitmap.height !== height) {
    const bitmapCanvas = document.createElement("canvas");
    bitmapCanvas.width = width;
    bitmapCanvas.height = height;
    const bitmapCtx = bitmapCanvas.getContext("2d");
    bitmap = {
      width,
      height,
      canvas: bitmapCanvas,
      ctx: bitmapCtx,
      image: bitmapCtx.createImageData(width, height),
      lineY: new Int16Array(width),
      fillAlpha: new Uint8Array(height)
    };
    for (let y = 0; y < height; y++) {
      const gradientPosition = height <= 1 ? 0 : y / (height - 1);
      bitmap.fillAlpha[y] = Math.round(100 + (8 - 100) * gradientPosition);
    }
    canvas._audioSpectrumBitmap = bitmap;
  }
  return bitmap;
}

function setAudioSpectrumPixel(data, width, height, x, y, red, green, blue, alpha) {
  if (x < 0 || y < 0 || x >= width || y >= height) return;
  const offset = (y * width + x) * 4;
  data[offset] = red;
  data[offset + 1] = green;
  data[offset + 2] = blue;
  data[offset + 3] = alpha;
}

function drawAudioSpectrumLine(data, width, height, x0, y0, x1, y1) {
  let dx = Math.abs(x1 - x0);
  let sx = x0 < x1 ? 1 : -1;
  let dy = -Math.abs(y1 - y0);
  let sy = y0 < y1 ? 1 : -1;
  let error = dx + dy;
  while (true) {
    setAudioSpectrumPixel(data, width, height, x0, y0, 92, 255, 214, 246);
    if (x0 === x1 && y0 === y1) break;
    const error2 = error * 2;
    if (error2 >= dy) {
      error += dy;
      x0 += sx;
    }
    if (error2 <= dx) {
      error += dx;
      y0 += sy;
    }
  }
}

function drawAudioSpectrumBitmap(ctx, canvas, plot, yValues, pixelCount) {
  const width = Math.max(1, Math.round(plot.width));
  const height = Math.max(1, Math.round(plot.height));
  const bitmap = getAudioSpectrumBitmap(canvas, width, height);
  const image = bitmap.image;
  const data = image.data;
  data.fill(0);
  for (let pixel = 0; pixel < pixelCount; pixel++) {
    const x = Math.min(width - 1, pixel);
    const yAbsolute = yValues[pixel];
    const lineY = clamp(Math.round(yAbsolute) - plot.top, 0, height - 1);
    const fillStart = clamp(Math.ceil(yAbsolute - plot.top), 0, height);
    bitmap.lineY[x] = lineY;
    for (let y = fillStart; y < height; y++) {
      const offset = (y * width + x) * 4;
      data[offset] = 36;
      data[offset + 1] = 214;
      data[offset + 2] = 178;
      data[offset + 3] = bitmap.fillAlpha[y];
    }
  }
  for (let pixel = 1; pixel < pixelCount; pixel++) {
    drawAudioSpectrumLine(data, width, height, pixel - 1, bitmap.lineY[pixel - 1], pixel, bitmap.lineY[pixel]);
  }
  if (pixelCount === 1) setAudioSpectrumPixel(data, width, height, 0, bitmap.lineY[0], 92, 255, 214, 246);
  bitmap.ctx.putImageData(image, 0, 0);
  ctx.drawImage(bitmap.canvas, plot.left, plot.top);
}

function getRfSpectrumBitmap(canvas, width, height) {
  let bitmap = canvas._rfSpectrumBitmap;
  if (!bitmap || bitmap.width !== width || bitmap.height !== height) {
    const bitmapCanvas = document.createElement("canvas");
    bitmapCanvas.width = width;
    bitmapCanvas.height = height;
    const bitmapCtx = bitmapCanvas.getContext("2d");
    bitmap = {
      width,
      height,
      canvas: bitmapCanvas,
      ctx: bitmapCtx
    };
    canvas._rfSpectrumBitmap = bitmap;
  }
  return bitmap;
}

function getRfSpectrumBitmapY(sample, minDb, maxDb, height) {
  if (!Number.isFinite(sample)) return height;
  if (sample < minDb) return height + 1;
  if (sample > maxDb) return -1;
  const normalized = (sample - minDb) / Math.max(1e-6, maxDb - minDb);
  return Math.round((height - 1) - (normalized * (height - 1)));
}

function drawRfSpectrumBitmap(ctx, canvas, plot, spectrum, minDb, maxDb, fill) {
  const plotWidth = Math.max(1, Math.round(plot.width));
  const sourceWidth = Math.max(2, plotWidth < spectrum.length ? plotWidth : spectrum.length);
  const sourceHeight = Math.max(1, Math.round(plot.height));
  const bitmap = getRfSpectrumBitmap(canvas, sourceWidth, sourceHeight);
  const bitmapCtx = bitmap.ctx;
  const bottom = sourceHeight - 1;
  bitmapCtx.clearRect(0, 0, sourceWidth, sourceHeight);
  bitmapCtx.save();
  bitmapCtx.imageSmoothingEnabled = false;
  bitmapCtx.strokeStyle = fill ? `rgba(42, 180, 255, ${csharpAlpha(90)})` : `rgba(42, 180, 255, ${csharpAlpha(38)})`;
  bitmapCtx.lineWidth = 1;
  bitmapCtx.beginPath();
  for (let index = 0; index < sourceWidth; index++) {
    const sample = sourceWidth === spectrum.length ? spectrum[index] : getSpectrumPixelValue(spectrum, index, sourceWidth, true);
    const y = getRfSpectrumBitmapY(sample, minDb, maxDb, sourceHeight);
    if (y < bottom) {
      bitmapCtx.moveTo(index + 0.5, y);
      bitmapCtx.lineTo(index + 0.5, bottom);
    }
  }
  bitmapCtx.stroke();
  bitmapCtx.beginPath();
  for (let index = 0; index < sourceWidth; index++) {
    const sample = sourceWidth === spectrum.length ? spectrum[index] : getSpectrumPixelValue(spectrum, index, sourceWidth, true);
    const y = getRfSpectrumBitmapY(sample, minDb, maxDb, sourceHeight);
    const x = index + 0.5;
    if (index === 0) bitmapCtx.moveTo(x, y);
    else bitmapCtx.lineTo(x, y);
  }
  bitmapCtx.lineWidth = 1;
  bitmapCtx.strokeStyle = `rgba(116, 233, 255, ${csharpAlpha(235)})`;
  bitmapCtx.stroke();
  bitmapCtx.restore();

  ctx.save();
  ctx.imageSmoothingEnabled = false;
  ctx.beginPath();
  ctx.rect(plot.left, plot.top, plot.width, plot.height);
  ctx.clip();
  ctx.drawImage(bitmap.canvas, 0, 0, sourceWidth, sourceHeight, plot.left, plot.top, plot.width, plot.height);
  ctx.restore();
}

function drawSpectrum(canvas, spectrum, minDb, maxDb, fill, overlay, options = {}) {
  const { width, height } = resizeCanvas(canvas);
  const ctx = getCanvasContext(canvas);
  const isAudio = options.labelMode === "audio";
  const plot = !isAudio && options.separateFrequencyBar ? getRfSpectrumOnlyPlotBounds(width, height) : getPlotBounds(width, height, false);
  if (!isAudio && options.spectrumHidden) {
    ctx.clearRect(0, 0, width, height);
    return;
  }
  const background = getSpectrumBackground(canvas, width, height, plot, minDb, maxDb, options);
  ctx.drawImage(background, 0, 0);
  if (!spectrum || spectrum.length < 2) {
    if (isAudio) drawCenteredMessage(ctx, plot, "Waiting for audio stream...");
    if (!isAudio && options.hasNoiseFloorDbm) drawNoiseFloorLine(ctx, plot, options.noiseFloorDbm, minDb, maxDb, options.noiseFloorInvalid);
    if (overlay && overlay.kind === "audio") drawAudioOverlay(ctx, plot, overlay);
    else if (overlay) drawRfOverlay(ctx, plot, overlay);
    if (!isAudio) drawSpectrumScaleOverlay(ctx, width, height, plot, minDb, maxDb, options);
    if (!isAudio) drawRfSplitResizeHandle(ctx, width, height, plot, !!options.rfSplitResizeHover);
    return;
  }

  if (isAudio) {
    const pixelCount = plot.width;
    if (!canvas._spectrumYBuffer || canvas._spectrumYBuffer.length !== pixelCount) {
      canvas._spectrumYBuffer = new Float32Array(pixelCount);
    }
    const yValues = canvas._spectrumYBuffer;
    for (let pixel = 0; pixel < pixelCount; pixel++) {
      const sample = getSpectrumPixelValue(spectrum, pixel, pixelCount, false);
      let y = plot.bottom;
      if (Number.isFinite(sample)) {
        const normalized = clamp((sample - minDb) / Math.max(1e-6, maxDb - minDb), 0, 1);
        y = plot.bottom - (normalized * plot.height);
      }
      yValues[pixel] = y;
    }
    ctx.save();
    ctx.imageSmoothingEnabled = false;
    ctx.beginPath();
    ctx.rect(plot.left, plot.top, plot.width, plot.height);
    ctx.clip();
    drawAudioSpectrumBitmap(ctx, canvas, plot, yValues, pixelCount);
    ctx.restore();
  } else {
    drawRfSpectrumBitmap(ctx, canvas, plot, spectrum, minDb, maxDb, fill);
  }

  if (!isAudio && options.hasNoiseFloorDbm) drawNoiseFloorLine(ctx, plot, options.noiseFloorDbm, minDb, maxDb, options.noiseFloorInvalid);

  if (overlay && overlay.kind === "audio") drawAudioOverlay(ctx, plot, overlay);
  else if (overlay) drawRfOverlay(ctx, plot, overlay);
  if (!isAudio) drawSpectrumScaleOverlay(ctx, width, height, plot, minDb, maxDb, options);
  if (!isAudio) drawRfSplitResizeHandle(ctx, width, height, plot, !!options.rfSplitResizeHover);
}

function drawCenteredMessage(ctx, plot, message) {
  ctx.save();
  ctx.fillStyle = "rgba(210, 220, 228, 0.92)";
  ctx.font = `${Math.max(12, Math.round(11 * (window.devicePixelRatio || 1)))}px Segoe UI, sans-serif`;
  ctx.textAlign = "center";
  ctx.textBaseline = "middle";
  ctx.fillText(message, plot.left + plot.width / 2, plot.top + plot.height / 2);
  ctx.restore();
}

function drawNoiseFloorLine(ctx, plot, noiseFloorDbm, minDb, maxDb, invalid) {
  if (maxDb <= minDb || !Number.isFinite(noiseFloorDbm)) return;
  const normalized = (noiseFloorDbm - minDb) / (maxDb - minDb);
  const y = plot.bottom - normalized * plot.height;
  if (y < plot.top || y > plot.bottom) return;
  ctx.save();
  ctx.beginPath();
  ctx.rect(plot.left, plot.top, plot.width, plot.height);
  ctx.clip();
  ctx.imageSmoothingEnabled = false;
  ctx.strokeStyle = invalid ? "rgba(150, 150, 150, 0.75)" : "rgba(245, 245, 245, 0.863)";
  ctx.lineWidth = 1;
  ctx.setLineDash([2, 3]);
  ctx.beginPath();
  ctx.moveTo(plot.left, Math.round(y) + 0.5);
  ctx.lineTo(plot.right, Math.round(y) + 0.5);
  ctx.stroke();
  ctx.setLineDash([]);
  const dpr = window.devicePixelRatio || 1;
  ctx.font = `${Math.max(10, Math.round(8 * dpr))}px Segoe UI, sans-serif`;
  const text = `NF ${noiseFloorDbm.toFixed(1)} dBm`;
  const textHeight = Math.max(10, Math.round(12 * dpr));
  const textX = getRfScaleLeftCanvasWidth(plot) + 6;
  const minimumTextY = plot.top + Math.max(20, Math.round(20 * dpr));
  let textY = y - textHeight - 3;
  if (textY < minimumTextY) textY = minimumTextY;
  if (textY + textHeight > plot.bottom - 2) textY = Math.max(plot.top + 2, plot.bottom - textHeight - 2);
  ctx.fillStyle = invalid ? "#999999" : "#ffffff";
  ctx.fillText(text, textX, textY + textHeight - 2);
  ctx.restore();
}

function drawSpectrumScaleOverlay(ctx, width, height, plot, minDb, maxDb, options = {}) {
  if (options.labelMode === "audio") return;
  const dpr = getCanvasDpr();
  const dbTickInfo = getDbGridTickInfo(minDb, maxDb, 6, plot.height, dpr);
  const dbSpan = Math.max(1, maxDb - minDb);
  const scaleMetrics = getLeftScaleMetrics(plot, dpr);
  const scaleWidth = Math.min(width, Math.max(scaleMetrics.tickX2 + Math.max(1, Math.round(2 * dpr)), getCanvasScaledPx(RF_SCALE_LEFT_PX)));
  const unitLabel = "dBm";
  const unitY = plot.bottom - Math.max(6, Math.round(6 * dpr));
  const fontSize = Math.max(10, Math.round(8 * dpr));
  const unitTop = unitY - fontSize;
  const labelMargin = Math.max(Math.ceil(fontSize / 2), Math.round(4 * dpr));
  ctx.save();
  ctx.fillStyle = `rgba(222, 222, 222, ${csharpAlpha(30)})`;
  ctx.fillRect(0, plot.top, scaleWidth, plot.height);
  if (options.rfDbmHoverMode) {
    const scaleTop = Math.max(0, plot.top - 14);
    const scaleBottom = Math.min(height, plot.bottom + 14);
    const scaleHeight = Math.max(1, scaleBottom - scaleTop);
    ctx.fillStyle = `rgba(222, 222, 222, ${csharpAlpha(58)})`;
    if (options.rfDbmHoverMode === "max") ctx.fillRect(0, scaleTop, scaleWidth, Math.max(1, scaleHeight / 4));
    else if (options.rfDbmHoverMode === "min") ctx.fillRect(0, scaleBottom - Math.max(1, scaleHeight / 4), scaleWidth, Math.max(1, scaleHeight / 4));
    else if (options.rfDbmHoverMode === "both") ctx.fillRect(0, scaleTop + scaleHeight / 4, scaleWidth, Math.max(1, scaleHeight / 2));
  }
  ctx.fillStyle = `rgba(232, 239, 244, ${csharpAlpha(220)})`;
  ctx.font = `${fontSize}px Segoe UI, sans-serif`;
  ctx.textAlign = "right";
  ctx.textBaseline = "middle";
  ctx.strokeStyle = `rgba(116, 154, 180, ${csharpAlpha(70)})`;
  ctx.lineWidth = 1;
  for (let db = dbTickInfo.firstTickDb; db <= maxDb + (dbTickInfo.stepDb * 0.25); db += dbTickInfo.stepDb) {
    if (db < minDb - 1e-9) continue;
    const ratio = (maxDb - db) / dbSpan;
    const y = plot.top + (ratio * plot.height) + 0.5;
    ctx.beginPath();
    ctx.moveTo(scaleMetrics.tickX1, y);
    ctx.lineTo(scaleMetrics.tickX2, y);
    ctx.stroke();
    const label = formatDisplayScaleDbm(db, options);
    const labelY = clamp(y, plot.top + labelMargin, plot.bottom - labelMargin);
    if (labelY < unitTop - Math.max(2, Math.round(2 * dpr))) ctx.fillText(label, scaleMetrics.labelX, labelY);
  }
  ctx.textBaseline = "alphabetic";
  ctx.fillText(unitLabel, scaleMetrics.labelX, unitY);
  ctx.restore();
}

function getSpectrumPixelValue(spectrum, pixel, pixelCount, useMaximum) {
  if (!spectrum || spectrum.length === 0) return Number.NaN;
  if (spectrum.length === pixelCount) return spectrum[pixel];

  if (spectrum.length < pixelCount) {
    const sourcePosition = pixelCount <= 1 ? 0 : (pixel * (spectrum.length - 1)) / (pixelCount - 1);
    const leftIndex = Math.floor(sourcePosition);
    const rightIndex = leftIndex + 1;
    if (rightIndex >= spectrum.length) return spectrum[spectrum.length - 1];
    const leftSample = spectrum[leftIndex];
    const rightSample = spectrum[rightIndex];
    if (!Number.isFinite(leftSample)) return rightSample;
    if (!Number.isFinite(rightSample)) return leftSample;
    const fraction = sourcePosition - leftIndex;
    return leftSample + ((rightSample - leftSample) * fraction);
  }

  let startIndex = Math.floor((pixel * spectrum.length) / pixelCount);
  let endIndex = Math.floor(((pixel + 1) * spectrum.length) / pixelCount);
  if (endIndex <= startIndex) endIndex = startIndex + 1;
  if (endIndex > spectrum.length) endIndex = spectrum.length;

  if (useMaximum) {
    let maximum = -Infinity;
    let hasValue = false;
    for (let index = startIndex; index < endIndex; index++) {
      const sample = spectrum[index];
      if (!Number.isFinite(sample)) continue;
      if (!hasValue || sample > maximum) {
        maximum = sample;
        hasValue = true;
      }
    }
    return hasValue ? maximum : Number.NaN;
  }

  let total = 0;
  let count = 0;
  for (let index = startIndex; index < endIndex; index++) {
    const sample = spectrum[index];
    if (!Number.isFinite(sample)) continue;
    total += sample;
    count++;
  }
  return count === 0 ? Number.NaN : total / count;
}

function getNiceFrequencyStepHz(targetHz) {
  if (!Number.isFinite(targetHz) || targetHz <= 0) return 1000;
  const exponent = Math.floor(Math.log10(targetHz));
  const magnitude = Math.pow(10, exponent);
  const normalized = targetHz / magnitude;
  const steps = [1, 2, 2.5, 5, 10];
  let best = steps[steps.length - 1];
  let bestDistance = Infinity;
  for (const step of steps) {
    const distance = Math.abs(Math.log(normalized / step));
    if (distance < bestDistance) {
      bestDistance = distance;
      best = step;
    }
  }
  return best * magnitude;
}

function getNiceLinearStep(targetValue) {
  if (!Number.isFinite(targetValue) || targetValue <= 0) return 1;
  const exponent = Math.floor(Math.log10(targetValue));
  const magnitude = Math.pow(10, exponent);
  const normalized = targetValue / magnitude;
  const steps = [1, 1.5, 2, 2.5, 5, 10];
  let best = steps[steps.length - 1];
  let bestDistance = Infinity;
  for (const step of steps) {
    const distance = Math.abs(Math.log(normalized / step));
    if (distance < bestDistance) {
      bestDistance = distance;
      best = step;
    }
  }
  return best * magnitude;
}

function getNiceLinearStepAtLeast(targetValue) {
  if (!Number.isFinite(targetValue) || targetValue <= 0) return 1;
  const exponent = Math.floor(Math.log10(targetValue));
  const magnitude = Math.pow(10, exponent);
  const normalized = targetValue / magnitude;
  const steps = [1, 1.5, 2, 2.5, 5, 10];
  for (const step of steps) {
    if (step >= normalized - 1e-9) return step * magnitude;
  }
  return 10 * magnitude;
}

function getLeftScaleMetrics(plot, dpr = 1) {
  const tickLength = Math.max(10, Math.round(10 * Math.max(1, dpr)));
  const labelGap = Math.max(2, Math.round(2 * Math.max(1, dpr)));
  const tickX2 = getRfScaleLeftCanvasWidth(plot);
  const tickX1 = Math.max(0, tickX2 - tickLength);
  const labelX = Math.max(4, tickX1 - labelGap);
  return { tickX1, tickX2, labelX };
}

function getRfFrequencyTickInfo(plotStartHz, spanHz, plotWidth = 0, dpr = 1) {
  if (!Number.isFinite(spanHz) || spanHz <= 0) return { stepHz: 1000, firstTickHz: 0 };
  const estimatedLabelWidth = Math.max(64, Math.round(68 * Math.max(1, dpr)));
  const desiredDivisions = clamp(Math.round(plotWidth > 0 ? plotWidth / estimatedLabelWidth : 8), 4, 10);
  const stepHz = getNiceFrequencyStepHz(Math.max(1, spanHz / desiredDivisions));
  const firstTickHz = Math.ceil((plotStartHz - 1e-9) / stepHz) * stepHz;
  return { stepHz, firstTickHz };
}

function getDbGridTickInfo(minDb, maxDb, targetLines = 6, plotHeight = 0, dpr = 1) {
  const span = Math.max(1, Math.abs(maxDb - minDb));
  let desiredLines = Math.max(1, targetLines);
  if (Number.isFinite(plotHeight) && plotHeight > 0) {
    const minimumSpacing = Math.max(26, Math.round(26 * Math.max(1, dpr)));
    desiredLines = Math.max(1, Math.floor(plotHeight / minimumSpacing));
  }
  const rawStep = span / Math.max(1, desiredLines);
  const stepDb = getNiceLinearStepAtLeast(rawStep);
  const firstTickDb = Math.ceil((minDb - 1e-9) / stepDb) * stepDb;
  return { stepDb, firstTickDb };
}

function formatRfFrequencyBarLabel(frequencyHz, stepHz) {
  const safeStep = Math.max(1, Math.abs(stepHz || 0));
  let decimals = 3;
  if (safeStep < 100) decimals = 6;
  else if (safeStep < 1000) decimals = 5;
  else if (safeStep < 10000) decimals = 4;
  else if (safeStep < 100000) decimals = 3;
  else decimals = 2;
  return (frequencyHz / 1000000).toFixed(decimals);
}

function drawGrid(ctx, width, height, plot, minDb, maxDb, options = {}) {
  const isAudio = options.labelMode === "audio";
  const background = ctx.createLinearGradient(0, 0, 0, height);
  if (isAudio) {
    background.addColorStop(0, "rgb(9, 18, 34)");
    background.addColorStop(1, "rgb(20, 42, 58)");
  } else {
    background.addColorStop(0, "rgb(7, 14, 24)");
    background.addColorStop(1, "rgb(16, 30, 42)");
  }
  ctx.fillStyle = background;
  ctx.fillRect(0, 0, width, height);
  if (options.rfDbmHoverMode) {
    const gutterWidth = getRfScaleLeftCanvasWidth(plot);
    const scaleTop = Math.max(0, plot.top - 14);
    const scaleBottom = Math.min(height, plot.bottom + 14);
    const scaleHeight = Math.max(1, scaleBottom - scaleTop);
    ctx.fillStyle = `rgba(222, 222, 222, ${csharpAlpha(58)})`;
    if (options.rfDbmHoverMode === "max") ctx.fillRect(0, scaleTop, gutterWidth, Math.max(1, scaleHeight / 4));
    else if (options.rfDbmHoverMode === "min") ctx.fillRect(0, scaleBottom - Math.max(1, scaleHeight / 4), gutterWidth, Math.max(1, scaleHeight / 4));
    else if (options.rfDbmHoverMode === "both") ctx.fillRect(0, scaleTop + scaleHeight / 4, gutterWidth, Math.max(1, scaleHeight / 2));
  }

  ctx.lineWidth = 1;
  if (!isAudio) {
    ctx.strokeStyle = `rgba(116, 154, 180, ${csharpAlpha(70)})`;
    ctx.beginPath();
    ctx.moveTo(plot.left + 0.5, 0);
    ctx.lineTo(plot.left + 0.5, height);
    ctx.stroke();
  }
  if (isAudio) {
    for (let vertical = 0; vertical <= 10; vertical++) {
      const x = plot.left + (plot.width * vertical / 10) + 0.5;
      ctx.strokeStyle = vertical % 5 === 0 ? `rgba(120, 150, 170, ${csharpAlpha(65)})` : `rgba(120, 150, 170, ${csharpAlpha(28)})`;
      ctx.beginPath();
      ctx.moveTo(x, plot.top);
      ctx.lineTo(x, plot.bottom);
      ctx.stroke();
    }
    for (let horizontal = 0; horizontal <= 5; horizontal++) {
      const y = plot.top + (plot.height * horizontal / 5) + 0.5;
      ctx.strokeStyle = `rgba(120, 150, 170, ${csharpAlpha(28)})`;
      ctx.beginPath();
      ctx.moveTo(plot.left, y);
      ctx.lineTo(plot.right, y);
      ctx.stroke();
    }
  } else {
    const dpr = getCanvasDpr();
    if (options.spanHz > 0) {
      const plotStartHz = (options.centerFrequencyHz || 0) + (options.startHz || 0);
      const plotEndHz = plotStartHz + options.spanHz;
      const tickInfo = getRfFrequencyTickInfo(plotStartHz, options.spanHz, plot.width, dpr);
      const stepHz = tickInfo.stepHz;
      const firstTickHz = tickInfo.firstTickHz;
      let gridIndex = 0;
      for (let tickHz = firstTickHz; tickHz <= plotEndHz + (stepHz * 0.25); tickHz += stepHz) {
        const ratio = (tickHz - plotStartHz) / options.spanHz;
        if (ratio < -0.001 || ratio > 1.001) continue;
        const x = plot.left + (ratio * plot.width) + 0.5;
        ctx.strokeStyle = gridIndex % 2 === 0 ? `rgba(116, 154, 180, ${csharpAlpha(70)})` : `rgba(116, 154, 180, ${csharpAlpha(28)})`;
        ctx.beginPath();
        ctx.moveTo(x, 0);
        ctx.lineTo(x, plot.bottom);
        ctx.stroke();
        gridIndex++;
      }
    }
    const dbTickInfo = getDbGridTickInfo(minDb, maxDb, 6, plot.height, dpr);
    const dbSpan = Math.max(1, maxDb - minDb);
    for (let db = dbTickInfo.firstTickDb; db <= maxDb + (dbTickInfo.stepDb * 0.25); db += dbTickInfo.stepDb) {
      if (db < minDb - 1e-9) continue;
      const ratio = (maxDb - db) / dbSpan;
      const y = plot.top + (ratio * plot.height) + 0.5;
      ctx.strokeStyle = `rgba(116, 154, 180, ${csharpAlpha(28)})`;
      ctx.beginPath();
      ctx.moveTo(plot.left, y);
      ctx.lineTo(plot.right, y);
      ctx.stroke();
    }
  }

  ctx.fillStyle = `rgba(232, 239, 244, ${csharpAlpha(220)})`;
  ctx.font = `${Math.max(10, Math.round(8 * (window.devicePixelRatio || 1)))}px Segoe UI, sans-serif`;
  ctx.textBaseline = "alphabetic";
  if (isAudio) {
    const horizontalTicks = 5;
    for (let i = 0; i <= horizontalTicks; i++) {
      const y = plot.top + plot.height * i / horizontalTicks - 8;
      const db = maxDb - (maxDb - minDb) * i / horizontalTicks;
      ctx.fillText(`${db.toFixed(0)} dB`, 4, y);
    }
  } else {
    const dpr = getCanvasDpr();
    const dbTickInfo = getDbGridTickInfo(minDb, maxDb, 6, plot.height, dpr);
    const dbSpan = Math.max(1, maxDb - minDb);
    const scaleMetrics = getLeftScaleMetrics(plot, dpr);
    const unitLabel = "dBm";
    const unitY = plot.bottom - Math.max(6, Math.round(6 * dpr));
    const fontSize = Math.max(10, Math.round(8 * dpr));
    const unitTop = unitY - fontSize;
    ctx.font = `${fontSize}px Segoe UI, sans-serif`;
    const labelMargin = Math.max(Math.ceil(fontSize / 2), Math.round(4 * dpr));
    ctx.textAlign = "right";
    ctx.textBaseline = "middle";
    ctx.strokeStyle = `rgba(116, 154, 180, ${csharpAlpha(70)})`;
    for (let db = dbTickInfo.firstTickDb; db <= maxDb + (dbTickInfo.stepDb * 0.25); db += dbTickInfo.stepDb) {
      if (db < minDb - 1e-9) continue;
      const ratio = (maxDb - db) / dbSpan;
      const y = plot.top + (ratio * plot.height) + 0.5;
      ctx.beginPath();
      ctx.moveTo(scaleMetrics.tickX1, y);
      ctx.lineTo(scaleMetrics.tickX2, y);
      ctx.stroke();
      const label = formatDisplayScaleDbm(db, options);
      const labelY = clamp(y, plot.top + labelMargin, plot.bottom - labelMargin);
      if (labelY < unitTop - Math.max(2, Math.round(2 * dpr))) ctx.fillText(label, scaleMetrics.labelX, labelY);
    }
    ctx.textBaseline = "alphabetic";
    ctx.fillText(unitLabel, scaleMetrics.labelX, unitY);
    ctx.textAlign = "left";
  }

  if (options.spanHz > 0 && (isAudio || !options.separateFrequencyBar)) {
    const ticks = isAudio ? 4 : 4;
    const labelY = plot.bottom + (isAudio ? 6 : 7) + Math.max(10, Math.round(8 * (window.devicePixelRatio || 1)));
    if (isAudio) {
      for (let i = 0; i <= ticks; i++) {
        const x = plot.left + plot.width * i / ticks;
        const labelHz = (options.startHz || 0) + (options.spanHz * i / ticks);
        const label = `${(labelHz / 1000).toFixed(1)} kHz`;
        const labelX = x - 18;
        ctx.fillText(label, labelX, labelY);
      }
    } else {
      const dpr = window.devicePixelRatio || 1;
      ctx.textAlign = "left";
      const unitLabel = "MHz";
      const unitPadding = Math.max(8, Math.round(8 * dpr));
      const unitOffset = getSideControlsToggleLabelOffsetPx();
      const unitWidth = ctx.measureText(unitLabel).width;
      const unitX = Math.max(plot.left, plot.right - unitWidth - unitOffset);
      const maxTextRight = Math.max(plot.left, unitX - unitPadding);
      for (let i = 0; i <= ticks; i++) {
        const x = plot.left + plot.width * i / ticks;
        let labelHz = (options.startHz || 0) + (options.spanHz * i / ticks);
        if (options.centerFrequencyHz && options.labelMode === "rf") labelHz += options.centerFrequencyHz;
        const label = (labelHz / 1000000).toFixed(3);
        const textWidth = ctx.measureText(label).width;
        const textX = x - (textWidth / 2);
        if (textX >= plot.left && textX + textWidth <= maxTextRight) ctx.fillText(label, textX, labelY);
      }
      ctx.fillText(unitLabel, unitX, labelY);
    }
  }
}
;
"use strict";

function drawBandPlanOverlay(ctx, plot, plotStartHz, span, options = {}) {
  const plotEndHz = plotStartHz + span;
  const activeBand = getBandForFrequency(getRfCenterFrequencyHz());
  const dpr = Math.max(1, Math.min(2, window.devicePixelRatio || 1));
  const topOffset = Math.max(0, Number(options.topOffsetPx) || 0) * dpr;
  const showLabels = !!options.showLabels;
  ctx.save();
  ctx.beginPath();
  ctx.rect(plot.left, plot.top, plot.width, plot.height);
  ctx.clip();
  for (const band of getConfiguredBands()) {
    if (isCatchAllBand(band)) continue;
    if (band.highHz < plotStartHz || band.lowHz > plotEndHz) continue;
    const active = !!activeBand && activeBand.key === band.key;
    drawBandPlanEdgeLine(ctx, plot, plotStartHz, span, band.lowHz, active, topOffset);
    drawBandPlanEdgeLine(ctx, plot, plotStartHz, span, band.highHz, active, topOffset);
    drawBandPlanTopLine(ctx, plot, plotStartHz, span, band, active, topOffset, showLabels, dpr);
  }
  ctx.restore();
}

function drawBandPlanEdgeLine(ctx, plot, plotStartHz, span, frequencyHz, active, topOffset = 0) {
  if (frequencyHz < plotStartHz || frequencyHz > plotStartHz + span) return;
  const x = plot.left + ((frequencyHz - plotStartHz) / span) * plot.width;
  const y1 = Math.round(clamp(plot.top + topOffset, plot.top, plot.bottom - 1)) + 0.5;
  ctx.strokeStyle = active ? "rgba(255, 238, 134, 0.84)" : "rgba(225, 232, 238, 0.34)";
  ctx.lineWidth = active ? 1.5 : 1;
  ctx.setLineDash([2, 3]);
  ctx.beginPath();
  ctx.moveTo(x + 0.5, y1);
  ctx.lineTo(x + 0.5, plot.bottom);
  ctx.stroke();
  ctx.setLineDash([]);
}

function drawBandPlanTopLine(ctx, plot, plotStartHz, span, band, active, topOffset = 0, showLabel = false, dpr = 1) {
  const left = plot.left + ((band.lowHz - plotStartHz) / span) * plot.width;
  const right = plot.left + ((band.highHz - plotStartHz) / span) * plot.width;
  const x1 = clamp(Math.min(left, right), plot.left, plot.right);
  const x2 = clamp(Math.max(left, right), plot.left, plot.right);
  if (x2 <= x1) return;
  const y = Math.round(clamp(plot.top + topOffset, plot.top, plot.bottom - 1)) + 0.5;
  ctx.strokeStyle = active ? "rgba(255, 238, 134, 0.84)" : "rgba(225, 232, 238, 0.34)";
  ctx.lineWidth = active ? 1.5 : 1;
  ctx.setLineDash([2, 3]);
  ctx.beginPath();
  ctx.moveTo(x1 + 0.5, y);
  ctx.lineTo(x2 + 0.5, y);
  ctx.stroke();
  ctx.setLineDash([]);
  if (!showLabel) return;
  const label = band.displayLabel || band.buttonLabel || band.key;
  if (!label) return;
  const paddingX = Math.max(3, Math.round(3 * dpr));
  const fontSize = Math.max(9, Math.round(9 * dpr));
  const textHeight = Math.max(10, Math.round(11 * dpr));
  ctx.font = `${fontSize}px Segoe UI, sans-serif`;
  ctx.textBaseline = "top";
  ctx.textAlign = "left";
  const textWidth = ctx.measureText(label).width;
  const textX = clamp(x1 + paddingX, plot.left + paddingX, Math.max(plot.left + paddingX, plot.right - textWidth - paddingX));
  const textY = clamp(y + Math.max(2, Math.round(2 * dpr)), plot.top, Math.max(plot.top, plot.bottom - textHeight));
  ctx.fillStyle = active ? "rgba(255, 246, 196, 0.92)" : "rgba(225, 232, 238, 0.72)";
  ctx.fillText(label, textX, textY);
}

function drawRfFrequencyBarOnly(ctx, width, height, plot, options = {}) {
  const background = ctx.createLinearGradient(0, 0, 0, height);
  background.addColorStop(0, "rgb(7, 14, 24)");
  background.addColorStop(1, "rgb(16, 30, 42)");
  ctx.fillStyle = background;
  ctx.fillRect(0, 0, width, height);
  ctx.strokeStyle = `rgba(116, 154, 180, ${csharpAlpha(70)})`;
  ctx.lineWidth = 1;
  ctx.beginPath();
  ctx.moveTo(plot.left, 0.5);
  ctx.lineTo(plot.right, 0.5);
  ctx.stroke();
  if (options.placeholder) {
    const dpr = window.devicePixelRatio || 1;
    ctx.fillStyle = `rgba(232, 239, 244, ${csharpAlpha(210)})`;
    ctx.font = `${Math.max(12, Math.round(10 * dpr))}px Segoe UI, sans-serif`;
    ctx.textBaseline = "middle";
    ctx.textAlign = "center";
    ctx.fillText("- MHz", plot.left + plot.width / 2, Math.max(13, Math.min(height - 9, height / 2 + 5)));
    ctx.textAlign = "left";
    return;
  }
  if (options.spanHz > 0) {
    const dpr = window.devicePixelRatio || 1;
    const plotStartHz = (options.centerFrequencyHz || 0) + (options.startHz || 0);
    const plotEndHz = plotStartHz + options.spanHz;
    const tickInfo = getRfFrequencyTickInfo(plotStartHz, options.spanHz, plot.width, dpr);
    const stepHz = tickInfo.stepHz;
    const firstTickHz = tickInfo.firstTickHz;
    const labelY = Math.max(13, Math.min(height - 9, height / 2 + 5));
    const dotY = Math.max(4, Math.min(labelY - Math.max(8, Math.round(7 * dpr)), height * 0.24));
    const dotRadius = Math.max(1.5, Math.round(1.6 * dpr) / 1.5);
    ctx.fillStyle = `rgba(232, 239, 244, ${csharpAlpha(220)})`;
    const dotColor = `rgba(170, 198, 222, ${csharpAlpha(170)})`;
    ctx.font = `${Math.max(12, Math.round(10 * dpr))}px Segoe UI, sans-serif`;
    ctx.textBaseline = "middle";
    ctx.textAlign = "left";
    const unitLabel = "MHz";
    const unitPadding = Math.max(8, Math.round(8 * dpr));
    const unitOffset = getSideControlsToggleLabelOffsetPx();
    const unitWidth = ctx.measureText(unitLabel).width;
    const unitX = Math.max(plot.left, plot.right - unitWidth - unitOffset);
    const reservedRight = Math.max(0, plot.right - unitX) + unitPadding;
    for (let tickHz = firstTickHz; tickHz <= plotEndHz + (stepHz * 0.25); tickHz += stepHz) {
      const ratio = (tickHz - plotStartHz) / options.spanHz;
      if (ratio < -0.001 || ratio > 1.001) continue;
      const x = plot.left + (ratio * plot.width);
      ctx.save();
      ctx.fillStyle = dotColor;
      ctx.beginPath();
      ctx.arc(x, dotY, dotRadius, 0, Math.PI * 2);
      ctx.fill();
      ctx.restore();
      const label = formatRfFrequencyBarLabel(tickHz, stepHz);
      const textWidth = ctx.measureText(label).width;
      const maxTextRight = Math.max(plot.left, plot.right - reservedRight);
      const textX = x - (textWidth / 2);
      if (textX >= plot.left && textX + textWidth <= maxTextRight) ctx.fillText(label, textX, labelY);
    }
    ctx.fillText(unitLabel, unitX, labelY);
  }
}

function drawRfFrequencyCanvas(overlay) {
  if (!el.rfFrequencyCanvas) return;
  const { width, height } = resizeCanvas(el.rfFrequencyCanvas);
  const ctx = getCanvasContext(el.rfFrequencyCanvas);
  const plot = getRfFrequencyBarPlotBounds(width, height);
  const options = {
    startHz: overlay ? getRfFrequencyBarStartOffsetHz(overlay.span) : 0,
    spanHz: overlay ? overlay.span : state.lastIqRate,
    centerFrequencyHz: overlay ? overlay.centerFrequencyHz : getRfCenterFrequencyHz(),
    placeholder: overlay ? !!overlay.placeholder : false
  };
  drawRfFrequencyBarOnly(ctx, width, height, plot, options);
  drawZoomCentreMarker(ctx, plot);
  drawRfSplitResizeHandle(ctx, width, height, plot, state.rfSplitResizeHover || state.rfDragMode === "split-resize");
}

function drawRfSplitResizeHandle(ctx, width, height, plot, active) {
  const barTop = plot.bottom;
  const barBottom = height;
  if (barBottom <= barTop + 1) return;
  const handleWidth = getRfSplitHandleWidth(plot, false);
  const left = 0;
  const widthPx = Math.min(width, handleWidth);
  ctx.save();
  ctx.fillStyle = active ? "rgba(110, 205, 255, 0.24)" : "rgba(110, 205, 255, 0.075)";
  ctx.fillRect(left, barTop, widthPx, barBottom - barTop);
  const centreX = Math.max(8, Math.min(widthPx - 8, Math.round(widthPx / 2)));
  const centreY = Math.round(barTop + (barBottom - barTop) / 2);
  ctx.strokeStyle = active ? "rgba(220, 245, 255, 0.92)" : "rgba(159, 176, 184, 0.82)";
  ctx.lineWidth = 1.5;
  ctx.lineCap = "round";
  for (let index = -1; index <= 1; index++) {
    const y = centreY + index * 5 + 0.5;
    ctx.beginPath();
    ctx.moveTo(centreX - 7, y);
    ctx.lineTo(centreX + 7, y);
    ctx.stroke();
  }
  ctx.restore();
}

function getRfWaterfallBufferTargetSize() {
  const source = el.rfBody || el.rfWaterfallSlot || el.rfWaterfall;
  const rect = source.getBoundingClientRect();
  const dpr = getCanvasDpr();
  const fullHeight = Math.max(1, rect.height - RF_FREQUENCY_BAR_MIN_HEIGHT);
  return {
    width: Math.max(1, Math.ceil(rect.width * dpr)),
    height: Math.max(1, Math.ceil(fullHeight * dpr)),
    dpr
  };
}

function waterfallBackground(labelMode) {
  return labelMode === "audio" ? "rgb(6, 12, 22)" : "rgb(5, 10, 18)";
}

function fillWaterfallBackground(ctx, width, height, labelMode) {
  if (labelMode === "audio") {
    const plot = getWaterfallPlotBounds(width, height, labelMode);
    const background = ctx.createLinearGradient(0, 0, 0, height);
    background.addColorStop(0, "rgb(20, 42, 58)");
    background.addColorStop(1, "rgb(9, 18, 34)");
    ctx.fillStyle = background;
    ctx.fillRect(0, 0, width, height);
    if (plot.left > 0) {
      const leftGradient = ctx.createLinearGradient(0, 0, plot.left, 0);
      leftGradient.addColorStop(0, "rgba(24, 36, 48, 0.78)");
      leftGradient.addColorStop(1, "rgba(24, 36, 48, 0)");
      ctx.fillStyle = leftGradient;
      ctx.fillRect(0, 0, plot.left, height);
    }
    if (plot.right < width) {
      const rightGradient = ctx.createLinearGradient(plot.right, 0, width, 0);
      rightGradient.addColorStop(0, "rgba(24, 36, 48, 0)");
      rightGradient.addColorStop(1, "rgba(24, 36, 48, 0.78)");
      ctx.fillStyle = rightGradient;
      ctx.fillRect(plot.right, 0, width - plot.right, height);
    }
    ctx.strokeStyle = `rgba(120, 150, 170, ${csharpAlpha(20)})`;
    ctx.lineWidth = 1;
    ctx.beginPath();
    ctx.moveTo(plot.left + 0.5, 0);
    ctx.lineTo(plot.left + 0.5, height);
    ctx.moveTo(plot.right + 0.5, 0);
    ctx.lineTo(plot.right + 0.5, height);
    ctx.stroke();
    return;
  }
  ctx.fillStyle = waterfallBackground(labelMode);
  ctx.fillRect(0, 0, width, height);
}

function copyCircularWaterfallHistory(source, target, topRow, lineCount, labelMode) {
  const sourcePlot = getWaterfallPlotBounds(source.width, source.height, labelMode);
  const targetPlot = getWaterfallPlotBounds(target.width, target.height, labelMode);
  const rows = Math.min(lineCount || 0, sourcePlot.height, targetPlot.height);
  const ctx = getCanvasContext(target, { willReadFrequently: true });
  fillWaterfallBackground(ctx, target.width, target.height, labelMode);
  for (let row = 0; row < rows; row++) {
    const sourceRow = (topRow + row) % sourcePlot.height;
    ctx.drawImage(source, sourcePlot.left, sourcePlot.top + sourceRow, sourcePlot.width, 1, targetPlot.left, targetPlot.top + row, targetPlot.width, 1);
  }
  return rows;
}

function drawCircularWaterfallToCanvas(target, source, topRow, lineCount, labelMode) {
  const ctx = getCanvasContext(target);
  const sourcePlot = getWaterfallPlotBounds(source.width, source.height, labelMode);
  const targetPlot = getWaterfallPlotBounds(target.width, target.height, labelMode);
  fillWaterfallBackground(ctx, target.width, target.height, labelMode);
  const rows = Math.min(lineCount || 0, sourcePlot.height, targetPlot.height);
  if (rows <= 0 || targetPlot.height <= 0) return;
  const firstRows = Math.min(rows, sourcePlot.height - topRow);
  ctx.drawImage(source, sourcePlot.left, sourcePlot.top + topRow, sourcePlot.width, firstRows, targetPlot.left, targetPlot.top, targetPlot.width, firstRows);
  const secondRows = rows - firstRows;
  if (secondRows > 0) {
    ctx.drawImage(source, sourcePlot.left, sourcePlot.top, sourcePlot.width, secondRows, targetPlot.left, targetPlot.top + firstRows, targetPlot.width, secondRows);
  }
}

function ensureRfWaterfallBuffer() {
  const size = getRfWaterfallBufferTargetSize();
  let buffer = state.rfWaterfallBuffer;
  if (!buffer) {
    buffer = document.createElement("canvas");
    buffer.width = size.width;
    buffer.height = size.height;
    const ctx = getCanvasContext(buffer, { willReadFrequently: true });
    fillWaterfallBackground(ctx, buffer.width, buffer.height, "rf");
    state.rfWaterfallBuffer = buffer;
    state.rfWaterfallBufferInitialized = true;
    state.rfWaterfallTopRow = 0;
    state.rfWaterfallLineCount = 0;
    return buffer;
  }
  if (buffer.width !== size.width || buffer.height !== size.height) {
    const replacement = document.createElement("canvas");
    replacement.width = size.width;
    replacement.height = size.height;
    const copiedRows = copyCircularWaterfallHistory(buffer, replacement, state.rfWaterfallTopRow || 0, state.rfWaterfallLineCount || 0, "rf");
    state.rfWaterfallBuffer = replacement;
    state.rfWaterfallBufferInitialized = true;
    state.rfWaterfallTopRow = 0;
    state.rfWaterfallLineCount = copiedRows;
    buffer = replacement;
  }
  return buffer;
}

function drawRfWaterfallLine(spectrum, minDb, maxDb) {
  if (!spectrum || spectrum.length < 2) return;
  const canvas = ensureRfWaterfallBuffer();
  const plot = getPlotBounds(canvas.width, canvas.height, true);
  if (plot.height <= 0) return;
  const ctx = getCanvasContext(canvas, { willReadFrequently: true });
  state.rfWaterfallTopRow = (state.rfWaterfallTopRow - 1 + plot.height) % plot.height;
  state.rfWaterfallLineCount = Math.min(plot.height, state.rfWaterfallLineCount + 1);
  const image = getCachedImageRow(canvas, plot.width);
  const waterfallOffsets = typeof getActiveWaterfallOffsets === "function" ? getActiveWaterfallOffsets() : { lowOffset: 0, highOffset: 0 };
  for (let x = 0; x < plot.width; x++) {
    const value = getWaterfallPixelValue(spectrum, x, plot.width);
    const color = waterfallColor(value, minDb, maxDb, waterfallOffsets.lowOffset, waterfallOffsets.highOffset);
    const off = x * 4;
    image.data[off] = color[0];
    image.data[off + 1] = color[1];
    image.data[off + 2] = color[2];
    image.data[off + 3] = 255;
  }
  ctx.putImageData(image, plot.left, plot.top + state.rfWaterfallTopRow);
}

function presentRfWaterfallBuffer() {
  if (!el.rfWaterfall || !state.rfWaterfallBuffer) return;
  const rect = el.rfWaterfall.getBoundingClientRect();
  if (rect.width <= 0 || rect.height <= 0 || isRfWaterfallHidden()) return;
  resizeCanvas(el.rfWaterfall);
  const buffer = ensureRfWaterfallBuffer();
  if (!buffer || buffer.width <= 0 || buffer.height <= 0) return;
  drawCircularWaterfallToCanvas(el.rfWaterfall, buffer, state.rfWaterfallTopRow || 0, state.rfWaterfallLineCount || 0, "rf");
  el.rfWaterfall._waterfallInitialized = true;
}

function drawRfWaterfallOverlayCanvas(overlay) {
  if (!el.rfWaterfallOverlay) return;
  const size = resizeCanvas(el.rfWaterfallOverlay);
  const ctx = getCanvasContext(el.rfWaterfallOverlay);
  ctx.clearRect(0, 0, size.width, size.height);
  if (isRfWaterfallHidden()) return;
  const plot = getPlotBounds(size.width, size.height, true);
  drawRfWaterfallTimeScale(ctx, plot);
  if (isRfSpectrumPlotHidden() && overlay) drawRfWaterfallOverlay(ctx, plot, overlay);
  drawZoomCentreWaterfallDragGuide(ctx, plot, overlay);
}

function getRfWaterfallLineRateHz() {
  let frameRate = state.rfWaterfallScaleFps > 0.1 ? state.rfWaterfallScaleFps : state.rfFps;
  if (!Number.isFinite(frameRate) || frameRate <= 0.1) frameRate = intValue(el.displayRate, 30);
  const framesPerLine = getSelectedRfWaterfallFramesPerLine();
  if (!Number.isFinite(frameRate) || frameRate <= 0 || !Number.isFinite(framesPerLine) || framesPerLine <= 0) return 0;
  return frameRate / framesPerLine;
}

function getNiceWaterfallTickSeconds(rawSeconds) {
  const values = [1, 2, 5, 10, 15, 20, 30, 60, 120, 300, 600, 900, 1200, 1800, 3600, 7200];
  for (const value of values) {
    if (value >= rawSeconds) return value;
  }
  return Math.ceil(rawSeconds / 3600) * 3600;
}

function formatWaterfallAge(seconds) {
  const value = Math.max(0, Math.round(seconds));
  if (value < 60) return `${value}s`;
  const minutes = Math.floor(value / 60);
  const remainingSeconds = value % 60;
  if (remainingSeconds === 0) return `${minutes}m`;
  if (minutes < 10) return `${minutes}m${String(remainingSeconds).padStart(2, "0")}`;
  return `${minutes}m`;
}

function drawRfWaterfallTimeScale(ctx, plot) {
  const lineRate = getRfWaterfallLineRateHz();
  if (lineRate <= 0 || plot.height <= 4) return;
  const secondsPerPixel = 1 / lineRate;
  const dpr = getCanvasDpr();
  const tickSeconds = getNiceWaterfallTickSeconds(secondsPerPixel * Math.max(34, Math.round(34 * dpr)));
  const maxSeconds = plot.height * secondsPerPixel;
  const scaleMetrics = getLeftScaleMetrics(plot, dpr);
  const scaleWidth = Math.min(ctx.canvas.width, Math.max(scaleMetrics.tickX2 + Math.max(1, Math.round(2 * dpr)), getCanvasScaledPx(RF_SCALE_LEFT_PX)));
  const labelMargin = Math.max(8, Math.round(8 * dpr));
  ctx.save();
  ctx.fillStyle = `rgba(222, 222, 222, ${csharpAlpha(30)})`;
  ctx.fillRect(0, plot.top, scaleWidth, plot.height);
  ctx.font = `${Math.max(9, Math.round(7 * dpr))}px Segoe UI, sans-serif`;
  ctx.textBaseline = "middle";
  ctx.textAlign = "right";
  ctx.fillStyle = "rgba(232, 239, 244, 0.82)";
  ctx.strokeStyle = "rgba(140, 170, 190, 0.52)";
  for (let seconds = 0; seconds <= maxSeconds + 0.0001; seconds += tickSeconds) {
    const y = plot.top + seconds / secondsPerPixel;
    if (y < plot.top - 1 || y > plot.bottom + 1) continue;
    const alignedY = Math.round(y) + 0.5;
    ctx.beginPath();
    ctx.moveTo(scaleMetrics.tickX1, alignedY);
    ctx.lineTo(scaleMetrics.tickX2, alignedY);
    ctx.stroke();
    ctx.fillText(formatWaterfallAge(seconds), scaleMetrics.labelX, clamp(y, plot.top + labelMargin, plot.bottom - labelMargin));
  }
  ctx.restore();
}

function drawRfWaterfallOverlay(ctx, plot, overlay) {
  if (overlay && overlay.placeholder) return;
  const span = Math.max(1, overlay.span);
  const centreHz = pickFrequencyValue(overlay.centerFrequencyHz, 0);
  const tunedHz = pickFrequencyValue(overlay.tunedFrequencyHz, centreHz);
  const markerCentreHz = pickFrequencyValue(overlay.markerCenterFrequencyHz, centreHz);
  const markerTunedHz = pickFrequencyValue(overlay.markerTunedFrequencyHz, markerCentreHz);
  const startHz = overlay.startOffsetHz ?? -span / 2;
  const filterRange = getDisplayFilterRange(pickFrequencyValue(overlay.anchorFrequencyHz, tunedHz), overlay.low, overlay.high, overlay.filterMode);
  const plotStartHz = centreHz + startHz;
  drawBandPlanOverlay(ctx, plot, plotStartHz, span);
  drawRfFilterBand(ctx, plot, plotStartHz, span, filterRange, "rgba(245, 205, 84, 0.150)", "rgba(245, 205, 84, 0.620)", getRfFilterEdgeHighlight(), overlay.filterMode);
  drawRfFilterSnapGuides(ctx, plot, plotStartHz, span, overlay, filterRange);
  if (shouldShowOverlayChannel(1)) {
    const filterBandB = getCurrentRfFilterBand(1);
    const filterModeB = getRfFilterDisplayMode(filterBandB.low, filterBandB.high, 1);
    const vfoBFrequencyHz = getOverlayChannelTunedFrequencyHz(1);
    const filterAnchorB = applyCtunCwVisualShift(vfoBFrequencyHz, 1);
    const filterRangeB = getDisplayFilterRange(filterAnchorB, filterBandB.low, filterBandB.high, filterModeB);
    drawRfFilterBand(ctx, plot, plotStartHz, span, filterRangeB, "rgba(245, 205, 84, 0.080)", "rgba(245, 205, 84, 0.320)", "", filterModeB);
  }
  const ddsX = plot.left + ((markerCentreHz - plotStartHz) / span) * plot.width;
  const vfoX = plot.left + ((markerTunedHz - plotStartHz) / span) * plot.width;
  drawVerticalMarker(ctx, plot, ddsX, "rgba(108, 226, 255, 0.78)", "DDS", plot.top + 5, 1, true);
  drawVerticalMarker(ctx, plot, vfoX, "rgba(255, 88, 88, 0.82)", "", plot.top + 5, 2, false);
  if (shouldShowOverlayChannel(1)) {
    const vfoBFrequencyHz = getOverlayChannelTunedFrequencyHz(1);
    const vfoBVisualFrequencyHz = applyCtunCwVisualShift(vfoBFrequencyHz, 1);
    const vfoBX = plot.left + ((vfoBVisualFrequencyHz - plotStartHz) / span) * plot.width;
    drawVerticalMarker(ctx, plot, vfoBX, "rgba(255, 204, 92, 0.86)", "", plot.top + 5, 2, false);
  }
}

function ensureWaterfallBufferForCanvas(canvas, width, height, labelMode) {
  let buffer = canvas._waterfallBuffer;
  if (!buffer) {
    buffer = document.createElement("canvas");
    buffer.width = width;
    buffer.height = height;
    const ctx = getCanvasContext(buffer, { willReadFrequently: true });
    fillWaterfallBackground(ctx, width, height, labelMode);
    canvas._waterfallBuffer = buffer;
    canvas._waterfallTopRow = 0;
    canvas._waterfallLineCount = 0;
    return buffer;
  }
  if (buffer.width !== width || buffer.height !== height) {
    const replacement = document.createElement("canvas");
    replacement.width = width;
    replacement.height = height;
    const copiedRows = copyCircularWaterfallHistory(buffer, replacement, canvas._waterfallTopRow || 0, canvas._waterfallLineCount || 0, labelMode);
    canvas._waterfallBuffer = replacement;
    canvas._waterfallTopRow = 0;
    canvas._waterfallLineCount = copiedRows;
    buffer = replacement;
  }
  return buffer;
}

function drawWaterfall(canvas, spectrum, minDb, maxDb, options = {}) {
  const { width, height } = resizeCanvas(canvas);
  const labelMode = options.labelMode === "audio" ? "audio" : "rf";
  const plot = getWaterfallPlotBounds(width, height, labelMode);
  if (!spectrum || spectrum.length < 2 || plot.height <= 0) return;
  const buffer = ensureWaterfallBufferForCanvas(canvas, width, height, labelMode);
  const bufferPlot = getWaterfallPlotBounds(buffer.width, buffer.height, labelMode);
  const ctx = getCanvasContext(buffer, { willReadFrequently: true });
  canvas._waterfallTopRow = ((canvas._waterfallTopRow || 0) - 1 + bufferPlot.height) % bufferPlot.height;
  canvas._waterfallLineCount = Math.min(bufferPlot.height, (canvas._waterfallLineCount || 0) + 1);
  const image = getCachedImageRow(buffer, bufferPlot.width);
  for (let x = 0; x < bufferPlot.width; x++) {
    const value = labelMode === "audio"
      ? getAudioWaterfallPixelValue(spectrum, x, bufferPlot.width)
      : getWaterfallPixelValue(spectrum, x, bufferPlot.width);
    const color = waterfallColor(value, minDb, maxDb);
    const off = x * 4;
    image.data[off] = color[0];
    image.data[off + 1] = color[1];
    image.data[off + 2] = color[2];
    image.data[off + 3] = 255;
  }
  ctx.putImageData(image, bufferPlot.left, bufferPlot.top + canvas._waterfallTopRow);
  drawCircularWaterfallToCanvas(canvas, buffer, canvas._waterfallTopRow || 0, canvas._waterfallLineCount || 0, labelMode);
  canvas._waterfallInitialized = true;
}

function getWaterfallPixelValue(spectrum, pixel, pixelCount) {
  if (!spectrum || spectrum.length === 0) return Number.NaN;
  if (spectrum.length === pixelCount) return spectrum[pixel];

  if (spectrum.length < pixelCount) {
    const sourcePosition = pixelCount <= 1 ? 0 : (pixel * (spectrum.length - 1)) / (pixelCount - 1);
    const leftIndex = Math.floor(sourcePosition);
    const rightIndex = leftIndex + 1;
    if (rightIndex >= spectrum.length) return spectrum[spectrum.length - 1];
    const leftSample = spectrum[leftIndex];
    const rightSample = spectrum[rightIndex];
    if (!Number.isFinite(leftSample)) return rightSample;
    if (!Number.isFinite(rightSample)) return leftSample;
    const fraction = sourcePosition - leftIndex;
    return leftSample + ((rightSample - leftSample) * fraction);
  }

  let startIndex = Math.floor((pixel * spectrum.length) / pixelCount);
  let endIndex = Math.floor(((pixel + 1) * spectrum.length) / pixelCount);
  if (endIndex <= startIndex) endIndex = startIndex + 1;
  if (endIndex > spectrum.length) endIndex = spectrum.length;

  let maximum = -Infinity;
  let hasValue = false;
  for (let index = startIndex; index < endIndex; index++) {
    const sample = spectrum[index];
    if (!Number.isFinite(sample)) continue;
    if (!hasValue || sample > maximum) {
      maximum = sample;
      hasValue = true;
    }
  }
  return hasValue ? maximum : Number.NEGATIVE_INFINITY;
}

function waterfallColor(value, minDb, maxDb, lowOffset = 0, highOffset = 0) {
  const safeMinDb = Number.isFinite(minDb) ? minDb : DEFAULT_DISPLAY_MIN_DBM;
  const safeMaxDb = Number.isFinite(maxDb) ? maxDb : DEFAULT_DISPLAY_MAX_DBM;
  const clippedLowOffset = clamp(Number.isFinite(lowOffset) ? lowOffset : 0, WATERFALL_OFFSET_MIN_DB, WATERFALL_OFFSET_MAX_DB);
  const clippedHighOffset = clamp(Number.isFinite(highOffset) ? highOffset : 0, WATERFALL_OFFSET_MIN_DB, WATERFALL_OFFSET_MAX_DB);
  let colorMinDb = safeMinDb - clippedLowOffset;
  let colorMaxDb = safeMaxDb - clippedHighOffset;
  if (colorMaxDb < colorMinDb + WATERFALL_MIN_COLOR_SPREAD_DB) colorMaxDb = colorMinDb + WATERFALL_MIN_COLOR_SPREAD_DB;
  const level = Number.isFinite(value) ? clamp((value - colorMinDb) / (colorMaxDb - colorMinDb), 0, 1) : 0;
  let red;
  let green;
  let blue;

  if (level < 0.25) {
    const scaled = level / 0.25;
    red = 0;
    green = 0;
    blue = 48 + Math.round(scaled * 160);
  } else if (level < 0.5) {
    const scaled = (level - 0.25) / 0.25;
    red = 0;
    green = Math.round(scaled * 220);
    blue = 208 - Math.round(scaled * 120);
  } else if (level < 0.75) {
    const scaled = (level - 0.5) / 0.25;
    red = Math.round(scaled * 255);
    green = 220;
    blue = 0;
  } else {
    const scaled = (level - 0.75) / 0.25;
    red = 255;
    green = 220 - Math.round(scaled * 80);
    blue = Math.round(scaled * 80);
  }

  return [clamp(red, 0, 255), clamp(green, 0, 255), clamp(blue, 0, 255)];
}

function drawZoomCentreMarker(ctx, plot) {
  if (!shouldShowZoomCentreMarker()) return;
  const span = getRfFrequencySpanHz();
  const centre = getRfCenterFrequencyHz();
  if (!span || !centre) return;
  const markerFrequencyHz = getEffectiveZoomCentreFrequencyHz();
  const x = frequencyToRfBarX(markerFrequencyHz, span, centre, plot);
  const frequencyBarBottom = ctx.canvas.height - 2;
  let markerTop = frequencyBarBottom - 18;
  if (markerTop < plot.bottom) markerTop = plot.bottom;
  let points;
  const zeroBeatActive = isZoomCentreZeroBeatActive();
  let fillStyle = zeroBeatActive ? "rgba(255, 225, 80, 0.922)" : "rgba(160, 255, 120, 0.922)";
  if (x < plot.left) {
    const markerX = plot.left + 2;
    fillStyle = zeroBeatActive ? "rgba(255, 225, 80, 0.753)" : "rgba(160, 255, 120, 0.753)";
    points = [[markerX, markerTop + (frequencyBarBottom - markerTop) / 2], [markerX + 20, markerTop], [markerX + 20, frequencyBarBottom]];
  } else if (x > plot.right) {
    const markerX = plot.right - 2;
    fillStyle = zeroBeatActive ? "rgba(255, 225, 80, 0.753)" : "rgba(160, 255, 120, 0.753)";
    points = [[markerX, markerTop + (frequencyBarBottom - markerTop) / 2], [markerX - 20, markerTop], [markerX - 20, frequencyBarBottom]];
  } else {
    points = [[x, markerTop], [x - 10, frequencyBarBottom], [x + 10, frequencyBarBottom]];
  }
  ctx.save();
  ctx.fillStyle = fillStyle;
  ctx.strokeStyle = "rgb(24, 30, 32)";
  ctx.lineWidth = 1;
  ctx.beginPath();
  ctx.moveTo(points[0][0], points[0][1]);
  ctx.lineTo(points[1][0], points[1][1]);
  ctx.lineTo(points[2][0], points[2][1]);
  ctx.closePath();
  ctx.fill();
  ctx.stroke();
  ctx.restore();
}

function drawZoomCentreDragGuide(ctx, plot) {
  if (!state.isDraggingZoomCentre) return;
  const span = getRfFrequencySpanHz();
  const centre = getRfCenterFrequencyHz();
  if (!span || !centre) return;
  const x = frequencyToRfBarX(getEffectiveZoomCentreFrequencyHz(), span, centre, plot);
  drawZoomCentreGuideLine(ctx, plot, x);
}

function drawZoomCentreWaterfallDragGuide(ctx, plot, overlay) {
  if (!state.isDraggingZoomCentre) return;
  const span = overlay && overlay.span > 0 ? overlay.span : getRfFrequencySpanHz();
  const centre = overlay && overlay.centerFrequencyHz > 0 ? overlay.centerFrequencyHz : getRfCenterFrequencyHz();
  if (!span || !centre) return;
  const startHz = centre + getRfFrequencyBarStartOffsetHz(span);
  const x = plot.left + ((getEffectiveZoomCentreFrequencyHz() - startHz) / Math.max(1, span)) * plot.width;
  drawZoomCentreGuideLine(ctx, plot, x);
}

function drawZoomCentreGuideLine(ctx, plot, x) {
  if (x < plot.left || x > plot.right) return;
  ctx.save();
  ctx.beginPath();
  ctx.rect(plot.left, plot.top, plot.width, plot.height);
  ctx.clip();
  ctx.strokeStyle = isZoomCentreZeroBeatActive() ? "rgba(255, 225, 80, 0.902)" : "rgba(120, 255, 120, 0.902)";
  ctx.lineWidth = 1.5;
  ctx.setLineDash([1, 4]);
  ctx.beginPath();
  ctx.moveTo(x + 0.5, plot.top);
  ctx.lineTo(x + 0.5, plot.bottom);
  ctx.stroke();
  ctx.restore();
}

function drawRfOverlay(ctx, plot, overlay) {
  if (overlay && overlay.placeholder) return;
  const span = Math.max(1, overlay.span);
  const centreHz = pickFrequencyValue(overlay.centerFrequencyHz, 0);
  const tunedHz = pickFrequencyValue(overlay.tunedFrequencyHz, centreHz);
  const markerCentreHz = pickFrequencyValue(overlay.markerCenterFrequencyHz, centreHz);
  const markerTunedHz = pickFrequencyValue(overlay.markerTunedFrequencyHz, markerCentreHz);
  const startHz = overlay.startOffsetHz ?? -span / 2;
  const filterRange = getDisplayFilterRange(pickFrequencyValue(overlay.anchorFrequencyHz, tunedHz), overlay.low, overlay.high, overlay.filterMode);
  const plotStartHz = centreHz + startHz;
  drawBandPlanOverlay(ctx, plot, plotStartHz, span, { topOffsetPx: 10, showLabels: true });
  drawRfFilterBand(ctx, plot, plotStartHz, span, filterRange, "rgba(245, 205, 84, 0.204)", "rgba(245, 205, 84, 0.706)", getRfFilterEdgeHighlight(), overlay.filterMode);
  drawRfFilterSnapGuides(ctx, plot, plotStartHz, span, overlay, filterRange);

  if (shouldShowOverlayChannel(1)) {
    const filterBandB = getCurrentRfFilterBand(1);
    const filterModeB = getRfFilterDisplayMode(filterBandB.low, filterBandB.high, 1);
    const vfoBFrequencyHz = getOverlayChannelTunedFrequencyHz(1);
    const filterAnchorB = applyCtunCwVisualShift(vfoBFrequencyHz, 1);
    const filterRangeB = getDisplayFilterRange(filterAnchorB, filterBandB.low, filterBandB.high, filterModeB);
    drawRfFilterBand(ctx, plot, plotStartHz, span, filterRangeB, "rgba(245, 205, 84, 0.100)", "rgba(245, 205, 84, 0.360)", "", filterModeB);
  }

  const ddsX = plot.left + ((markerCentreHz - plotStartHz) / span) * plot.width;
  const vfoX = plot.left + ((markerTunedHz - plotStartHz) / span) * plot.width;
  drawVerticalMarker(ctx, plot, ddsX, "rgba(108, 226, 255, 0.84)", "DDS", plot.top + 1, 1, true);
  drawVerticalMarker(ctx, plot, vfoX, "rgba(255, 88, 88, 0.88)", "", plot.top + 1, 2, false);
  if (shouldShowOverlayChannel(1)) {
    const vfoBFrequencyHz = getOverlayChannelTunedFrequencyHz(1);
    const vfoBVisualFrequencyHz = applyCtunCwVisualShift(vfoBFrequencyHz, 1);
    const vfoBX = plot.left + ((vfoBVisualFrequencyHz - plotStartHz) / span) * plot.width;
    drawVerticalMarker(ctx, plot, vfoBX, "rgba(255, 204, 92, 0.92)", "", plot.top + 1, 2, false);
  }
  drawZoomCentreDragGuide(ctx, plot);
}

function drawRfFilterBand(ctx, plot, plotStartHz, span, filterRange, fillStyle, strokeStyle, highlightEdge = "", filterMode = "") {
  const lowX = plot.left + ((filterRange.leftFrequencyHz - plotStartHz) / span) * plot.width;
  const highX = plot.left + ((filterRange.rightFrequencyHz - plotStartHz) / span) * plot.width;
  const filterLeft = Math.min(lowX, highX);
  const filterRight = Math.max(lowX, highX);
  if (filterRight <= plot.left || filterLeft >= plot.right) return;
  ctx.save();
  ctx.beginPath();
  ctx.rect(plot.left, plot.top, plot.width, plot.height);
  ctx.clip();
  ctx.fillStyle = fillStyle;
  ctx.fillRect(filterLeft, plot.top, filterRight - filterLeft, plot.height);
  ctx.strokeStyle = strokeStyle;
  ctx.lineWidth = 1.5;
  ctx.strokeRect(filterLeft, plot.top + 1, filterRight - filterLeft, Math.max(1, plot.height - 2));
  if (highlightEdge === "left" || highlightEdge === "right") {
    const dpr = window.devicePixelRatio || 1;
    const dotRadius = Math.max(5, Math.round(5 * dpr));
    const dotY = plot.top + plot.height / 2;
    const symmetric = filterMode === "symmetric";
    const color = symmetric ? getRfFilterEdgeColor("right") : getRfFilterEdgeColor(highlightEdge);
    const edges = symmetric ? [lowX, highX] : [highlightEdge === "left" ? lowX : highX];
    for (const edgeX of edges) {
      if (edgeX < plot.left || edgeX > plot.right) continue;
      ctx.strokeStyle = color;
      ctx.lineWidth = Math.max(2, Math.round(2 * dpr));
      ctx.beginPath();
      ctx.moveTo(edgeX + 0.5, plot.top);
      ctx.lineTo(edgeX + 0.5, plot.bottom);
      ctx.stroke();
      ctx.fillStyle = color;
      ctx.strokeStyle = "#12181e";
      ctx.lineWidth = Math.max(1, Math.round(dpr));
      ctx.beginPath();
      ctx.arc(edgeX, dotY, dotRadius, 0, Math.PI * 2);
      ctx.fill();
      ctx.stroke();
    }
  }
  ctx.restore();
}


function drawRfFilterSnapGuides(ctx, plot, plotStartHz, span, overlay, filterRange) {
  if (typeof isFilterSnapEnabled !== "function" || !isFilterSnapEnabled()) return;
  if (state.rfDragMode !== "filter-edge" || !state.rfFilterDragEdge) return;
  if (!overlay || !filterRange) return;
  const modulation = getReceiverChannelStateValue(channel(), "currentModulation", state.currentModulation || "");
  const widths = typeof getFilterSnapWidthsForMode === "function" ? getFilterSnapWidthsForMode(modulation) : [];
  if (!widths.length) return;
  const anchorFrequencyHz = overlay.anchorFrequencyHz || overlay.tunedFrequencyHz || overlay.centerFrequencyHz || 0;
  const guideFrequencies = [];
  if (overlay.filterMode === "symmetric") {
    for (const width of widths) {
      const lowFrequencyHz = anchorFrequencyHz - Math.floor(width / 2);
      const highFrequencyHz = anchorFrequencyHz + Math.ceil(width / 2);
      guideFrequencies.push(lowFrequencyHz, highFrequencyHz);
    }
  } else if (state.rfFilterDragEdge === "left") {
    const fixedFrequencyHz = filterRange.rightFrequencyHz;
    for (const width of widths) guideFrequencies.push(fixedFrequencyHz - width);
  } else if (state.rfFilterDragEdge === "right") {
    const fixedFrequencyHz = filterRange.leftFrequencyHz;
    for (const width of widths) guideFrequencies.push(fixedFrequencyHz + width);
  }
  drawRfFilterSnapGuideLines(ctx, plot, plotStartHz, span, guideFrequencies);
}

function drawRfFilterSnapGuideLines(ctx, plot, plotStartHz, span, guideFrequencies) {
  if (!guideFrequencies.length) return;
  const seen = new Set();
  ctx.save();
  ctx.beginPath();
  ctx.rect(plot.left, plot.top, plot.width, plot.height);
  ctx.clip();
  ctx.strokeStyle = "rgba(230, 238, 244, 0.58)";
  ctx.lineWidth = Math.max(1, window.devicePixelRatio || 1);
  ctx.setLineDash([1, 4]);
  ctx.lineCap = "round";
  for (const frequencyHz of guideFrequencies) {
    if (!Number.isFinite(frequencyHz)) continue;
    const x = plot.left + ((frequencyHz - plotStartHz) / span) * plot.width;
    if (x < plot.left || x > plot.right) continue;
    const alignedX = Math.round(x) + 0.5;
    const key = Math.round(alignedX);
    if (seen.has(key)) continue;
    seen.add(key);
    ctx.beginPath();
    ctx.moveTo(alignedX, plot.top);
    ctx.lineTo(alignedX, plot.bottom);
    ctx.stroke();
  }
  ctx.restore();
}

function drawVerticalMarker(ctx, plot, x, color, label, y, lineWidth = 1.5, dashed = false) {
  if (x < plot.left || x > plot.right) return;
  ctx.save();
  ctx.beginPath();
  ctx.rect(plot.left, plot.top, plot.width, plot.height);
  ctx.clip();
  ctx.strokeStyle = color;
  ctx.lineWidth = lineWidth;
  if (dashed) ctx.setLineDash([5, 4]);
  ctx.beginPath();
  ctx.moveTo(x + 0.5, plot.top);
  ctx.lineTo(x + 0.5, plot.bottom);
  ctx.stroke();
  ctx.restore();

  if (!label) return;
  ctx.fillStyle = "rgba(8, 14, 20, 0.82)";
  ctx.strokeStyle = color;
  ctx.font = `${Math.max(10, Math.round(10 * (window.devicePixelRatio || 1)))}px Segoe UI, sans-serif`;
  const w = ctx.measureText(label).width + 9;
  const bx = clamp(x - w / 2, plot.left, plot.right - w);
  ctx.fillRect(bx, y, w, 16);
  ctx.strokeRect(bx, y, w, 16);
  ctx.fillStyle = "#eef4f6";
  ctx.fillText(label, bx + 4, y + 12);
}
;
"use strict";

function audioOverlay() {
  if (!shouldShowAudioFilterOverlay()) return null;
  const sampleRate = state.lastAudioRate || intValue(el.audioRate, 48000);
  const maxHz = getAudioDisplayMaxHz(sampleRate);
  if (!maxHz) return null;
  const band = getCurrentAudioFilterBand();
  return {
    kind: "audio",
    maxHz,
    low: band.low,
    high: band.high,
    useSymmetricBand: useSymmetricAudioBand()
  };
}

function shouldShowAudioFilterOverlay() {
  return !state.txSourceRequested && !state.txActive;
}

function clearAudioFilterDragOverride() {
  if (state.audioFilterDragOverrideTimer) clearTimeout(state.audioFilterDragOverrideTimer);
  state.audioFilterDragOverrideTimer = 0;
  state.audioFilterDragOverrideActive = false;
  state.audioFilterDragOverrideLowHz = 0;
  state.audioFilterDragOverrideHighHz = 0;
  state.audioFilterDragOverrideUntilAt = 0;
}

function hasActiveAudioFilterDragOverride() {
  if (!state.audioFilterDragOverrideActive) return false;
  if (state.audioDragHandle) return true;
  if (performance.now() <= state.audioFilterDragOverrideUntilAt) return true;
  clearAudioFilterDragOverride();
  return false;
}

function setAudioFilterDragOverride(lowHz, highHz, holdMs = 0) {
  state.audioFilterDragOverrideActive = true;
  state.audioFilterDragOverrideLowHz = Math.round(Number(lowHz) || 0);
  state.audioFilterDragOverrideHighHz = Math.round(Number(highHz) || 0);
  state.audioFilterDragOverrideUntilAt = holdMs > 0 ? performance.now() + holdMs : 0;
  if (state.audioFilterDragOverrideTimer) clearTimeout(state.audioFilterDragOverrideTimer);
  state.audioFilterDragOverrideTimer = 0;
  if (holdMs > 0) {
    state.audioFilterDragOverrideTimer = setTimeout(() => {
      if (state.audioFilterDragOverrideActive && !state.audioDragHandle && performance.now() > state.audioFilterDragOverrideUntilAt) {
        clearAudioFilterDragOverride();
        scheduleRender();
      }
    }, holdMs + 40);
  }
}

function tryReleaseAudioFilterDragOverrideFromServer(lowHz, highHz) {
  if (!state.audioFilterDragOverrideActive || state.audioDragHandle) return;
  if (state.audioFilterDragOverrideLowHz !== lowHz || state.audioFilterDragOverrideHighHz !== highHz) return;
  clearAudioFilterDragOverride();
}

function getCurrentAudioFilterBand() {
  if (hasActiveAudioFilterDragOverride()) return { low: state.audioFilterDragOverrideLowHz, high: state.audioFilterDragOverrideHighHz };
  return { low: state.filterLow, high: state.filterHigh };
}

function useSymmetricAudioBand() {
  const modulation = state.currentModulation || "";
  if (modulation === "AM" || modulation === "DSB" || modulation.startsWith("SAM")) return true;
  const band = getCurrentAudioFilterBand();
  return band.low < 0 && band.high > 0 && Math.abs(band.low) === Math.abs(band.high);
}

function getAudioDisplayMaxHz(sampleRate) {
  return sampleRate > 0 ? Math.min(10000, sampleRate / 2) : 0;
}

function getVisibleAudioSpectrum(spectrum, sampleRate) {
  if (!spectrum || spectrum.length < 2 || sampleRate <= 0) return spectrum || new Float32Array(0);
  const nyquist = sampleRate / 2;
  const maxHz = getAudioDisplayMaxHz(sampleRate);
  if (maxHz >= nyquist) return spectrum;
  const ratio = maxHz / nyquist;
  const visibleLength = Math.max(2, Math.min(spectrum.length, 1 + Math.round((spectrum.length - 1) * ratio)));
  return spectrum.subarray(0, visibleLength);
}

function getAudioWaterfallPixelValue(spectrum, pixel, pixelCount) {
  const safeLength = Math.min(Math.max(spectrum.length, 1), spectrum.length);
  const denominator = Math.max(1, pixelCount - 1);
  const index = safeLength === 1 ? 0 : Math.round((pixel / denominator) * (safeLength - 1));
  return spectrum[Math.min(spectrum.length - 1, Math.max(0, index))];
}

function drawAudioOverlay(ctx, plot, overlay) {
  const maxHz = Math.max(1, overlay.maxHz);
  const handleY = plot.top + plot.height * 0.25;
  ctx.fillStyle = "rgba(255, 196, 74, 0.188)";
  ctx.strokeStyle = "rgba(255, 196, 74, 0.839)";
  ctx.lineWidth = 1.5;
  if (overlay.useSymmetricBand) {
    const highHz = Math.max(Math.abs(overlay.low || 0), Math.abs(overlay.high || 0));
    const highX = plot.left + clamp(highHz / maxHz, 0, 1) * plot.width;
    ctx.fillRect(plot.left, plot.top, Math.max(1, highX - plot.left), plot.height);
    ctx.beginPath();
    ctx.moveTo(highX + 0.5, plot.top);
    ctx.lineTo(highX + 0.5, plot.bottom);
    ctx.stroke();
    drawAudioFilterSnapGuides(ctx, plot, overlay);
    drawHandle(ctx, highX, handleY, "rgba(110, 224, 255, 1)");
    drawHandleLabel(ctx, highX, handleY, "High", -14);
    return;
  }

  const handles = getDisplayHandleFrequencies(overlay.low || 0, overlay.high || 0);
  const lowX = plot.left + clamp(handles.low / maxHz, 0, 1) * plot.width;
  const highX = plot.left + clamp(handles.high / maxHz, 0, 1) * plot.width;
  const leftX = Math.min(lowX, highX);
  const rightX = Math.max(lowX, highX);
  ctx.fillRect(leftX, plot.top, Math.max(1, rightX - leftX), plot.height);
  ctx.beginPath();
  ctx.moveTo(lowX + 0.5, plot.top);
  ctx.lineTo(lowX + 0.5, plot.bottom);
  ctx.moveTo(highX + 0.5, plot.top);
  ctx.lineTo(highX + 0.5, plot.bottom);
  ctx.stroke();
  drawAudioFilterSnapGuides(ctx, plot, overlay);
  drawHandle(ctx, lowX, handleY, "rgba(255, 214, 110, 1)");
  drawHandle(ctx, highX, handleY, "rgba(110, 224, 255, 1)");
  drawHandleLabel(ctx, lowX, handleY, "Low", -12);
  drawHandleLabel(ctx, highX, handleY, "High", -14);
}


function drawAudioFilterSnapGuides(ctx, plot, overlay) {
  if (typeof isFilterSnapEnabled !== "function" || !isFilterSnapEnabled()) return;
  if (!state.audioDragHandle) return;
  const widths = typeof getFilterSnapWidthsForMode === "function" ? getFilterSnapWidthsForMode(state.currentModulation || "") : [];
  if (!widths.length) return;
  const maxHz = Math.max(1, overlay.maxHz);
  const guideHz = [];
  if (overlay.useSymmetricBand) {
    for (const width of widths) guideHz.push(Math.ceil(width / 2));
  } else {
    const handles = getDisplayHandleFrequencies(overlay.low || 0, overlay.high || 0);
    if (state.audioDragHandle === "low") {
      for (const width of widths) guideHz.push(handles.high - width);
    } else if (state.audioDragHandle === "high") {
      for (const width of widths) guideHz.push(handles.low + width);
    }
  }
  drawAudioFilterSnapGuideLines(ctx, plot, maxHz, guideHz);
}

function drawAudioFilterSnapGuideLines(ctx, plot, maxHz, guideHz) {
  if (!guideHz.length) return;
  const seen = new Set();
  ctx.save();
  ctx.beginPath();
  ctx.rect(plot.left, plot.top, plot.width, plot.height);
  ctx.clip();
  ctx.strokeStyle = "rgba(230, 238, 244, 0.58)";
  ctx.lineWidth = Math.max(1, window.devicePixelRatio || 1);
  ctx.setLineDash([1, 4]);
  ctx.lineCap = "round";
  for (const hz of guideHz) {
    if (!Number.isFinite(hz) || hz < 0 || hz > maxHz) continue;
    const x = plot.left + clamp(hz / maxHz, 0, 1) * plot.width;
    const alignedX = Math.round(x) + 0.5;
    const key = Math.round(alignedX);
    if (seen.has(key)) continue;
    seen.add(key);
    ctx.beginPath();
    ctx.moveTo(alignedX, plot.top);
    ctx.lineTo(alignedX, plot.bottom);
    ctx.stroke();
  }
  ctx.restore();
}

function drawHandle(ctx, x, y, color) {
  ctx.fillStyle = color;
  ctx.strokeStyle = "#12181e";
  ctx.beginPath();
  ctx.arc(clamp(x, 6, ctx.canvas.width - 6), y, 6, 0, Math.PI * 2);
  ctx.fill();
  ctx.stroke();
}

function drawHandleLabel(ctx, x, y, label, offsetX) {
  ctx.fillStyle = "rgb(236, 244, 247)";
  ctx.font = `${Math.max(10, Math.round(7.5 * (window.devicePixelRatio || 1)))}px Segoe UI, sans-serif`;
  ctx.fillText(label, x + offsetX, y + 16);
}
;
"use strict";

function updateLinkQualityReadouts() {
  setTextIfChanged(el.linkRxRate, formatBitRate(state.rxKbps));
  setTextIfChanged(el.linkTxRate, formatBitRate(state.txKbps));
  const rttText = isTimeToReturnEnabled() ? (state.roundTripMs >= 0 ? `${state.roundTripMs} ms` : "n/a") : "off";
  setTextIfChanged(el.linkRttRate, rttText);
  setTextIfChanged(el.linkQualityStatus, isTimeToReturnEnabled() ? `RTT ${rttText}` : "RTT off");
  sampleLinkQualityIfDue(performance.now());
  if (isLinkQualityVisible()) drawLinkQualityGraph();
}

function sampleLinkQualityIfDue(now) {
  if (state.linkQualityLastSampleAt && now - state.linkQualityLastSampleAt < LINK_QUALITY_SAMPLE_INTERVAL_MS) return;
  state.linkQualityLastSampleAt = now;
  state.linkQualityHistory.push({
    t: now,
    rtt: state.roundTripMs >= 0 ? state.roundTripMs : null,
    rxKbps: state.rxKbps || 0,
    txKbps: state.txKbps || 0,
    audioDrops: state.linkQualityPendingAudioDrops,
    displayErrors: state.linkQualityPendingDisplayErrors
  });
  state.linkQualityPendingAudioDrops = 0;
  state.linkQualityPendingDisplayErrors = 0;
  const cutoff = now - LINK_QUALITY_HISTORY_SECONDS * 1000;
  while (state.linkQualityHistory.length && state.linkQualityHistory[0].t < cutoff) {
    state.linkQualityHistory.shift();
  }
}

function drawLinkQualityGraph() {
  const canvas = el.linkQualityCanvas;
  if (!canvas) return;
  resizeCanvas(canvas);
  const ctx = getCanvasContext(canvas);
  const width = canvas.width || 0;
  const height = canvas.height || 0;
  if (!width || !height) return;
  ctx.clearRect(0, 0, width, height);
  ctx.fillStyle = "rgba(8, 12, 16, 0.92)";
  ctx.fillRect(0, 0, width, height);
  const dpr = Math.max(1, Math.min(2, window.devicePixelRatio || 1));
  const padLeft = Math.round(6 * dpr);
  const padRight = Math.round(8 * dpr);
  const padTop = Math.round(10 * dpr);
  const padBottom = Math.round(24 * dpr);
  const plot = {
    left: padLeft,
    top: padTop,
    right: Math.max(padLeft + 1, width - padRight),
    bottom: Math.max(padTop + 1, height - padBottom)
  };
  plot.width = plot.right - plot.left;
  plot.height = plot.bottom - plot.top;

  const legendItems = [
    ["RTT", "rgba(101, 210, 255, 1)"],
    ["Audio err", "rgba(50, 205, 50, 0.94)"],
    ["Display err", "rgba(255, 107, 122, 0.94)"]
  ];
  ctx.save();
  ctx.font = `${Math.max(10, Math.round(9 * dpr))}px Segoe UI, sans-serif`;
  ctx.textAlign = "left";
  ctx.textBaseline = "middle";
  let legendCursorX = Math.round(8 * dpr);
  const legendY = height - Math.round(14 * dpr);
  const legendBoxSize = Math.max(7, Math.round(8 * dpr));
  for (const legendItem of legendItems) {
    ctx.fillStyle = legendItem[1];
    ctx.fillRect(legendCursorX, legendY - Math.round(legendBoxSize / 2), legendBoxSize, legendBoxSize);
    legendCursorX += legendBoxSize + Math.round(4 * dpr);
    ctx.fillStyle = "rgba(159, 176, 184, 0.95)";
    ctx.fillText(legendItem[0], legendCursorX, legendY);
    legendCursorX += Math.ceil(ctx.measureText(legendItem[0]).width) + Math.round(10 * dpr);
  }
  ctx.restore();

  ctx.strokeStyle = "rgba(90, 112, 126, 0.42)";
  ctx.lineWidth = Math.max(1, Math.round(dpr));
  for (let i = 0; i <= 3; i++) {
    const y = plot.top + (plot.height * i / 3);
    ctx.beginPath();
    ctx.moveTo(plot.left, y + 0.5);
    ctx.lineTo(plot.right, y + 0.5);
    ctx.stroke();
  }

  const history = state.linkQualityHistory;
  const now = performance.now();
  const points = history
    .filter((sample) => Number.isFinite(sample.rtt))
    .map((sample) => ({ t: sample.t, rtt: sample.rtt }));
  if (state.roundTripMs >= 0 && (!points.length || now - points[points.length - 1].t > 150)) {
    points.push({ t: now, rtt: state.roundTripMs });
  }
  const validRtt = points.map((sample) => sample.rtt);
  const maxRtt = Math.max(100, ...validRtt);
  const scaleMax = Math.ceil(maxRtt / 50) * 50;
  const start = now - LINK_QUALITY_HISTORY_SECONDS * 1000;
  const xForTime = (t) => plot.left + clamp((t - start) / (LINK_QUALITY_HISTORY_SECONDS * 1000), 0, 1) * plot.width;
  const yForRtt = (rtt) => plot.bottom - clamp(rtt / scaleMax, 0, 1) * plot.height;

  for (const sample of history) {
    const x = Math.round(xForTime(sample.t));
    if (sample.displayErrors > 0) {
      ctx.fillStyle = "rgba(255, 107, 122, 0.76)";
      ctx.fillRect(x, plot.top, Math.max(1, Math.round(2 * dpr)), plot.height);
    }
    if (sample.audioDrops > 0) {
      ctx.fillStyle = "rgba(50, 205, 50, 0.86)";
      ctx.fillRect(x + Math.round(2 * dpr), plot.top, Math.max(1, Math.round(2 * dpr)), plot.height);
    }
  }

  ctx.strokeStyle = "rgba(111, 222, 255, 1)";
  ctx.lineWidth = Math.max(2, Math.round(2.25 * dpr));
  ctx.lineJoin = "round";
  ctx.lineCap = "round";
  if (points.length === 1) {
    const x = xForTime(points[0].t);
    const y = yForRtt(points[0].rtt);
    ctx.beginPath();
    ctx.moveTo(Math.max(plot.left, x - Math.round(26 * dpr)), y);
    ctx.lineTo(x, y);
    ctx.stroke();
  } else if (points.length > 1) {
    ctx.beginPath();
    points.forEach((sample, index) => {
      const x = xForTime(sample.t);
      const y = yForRtt(sample.rtt);
      if (index === 0) ctx.moveTo(x, y);
      else ctx.lineTo(x, y);
    });
    ctx.stroke();
  }
  if (points.length) {
    const last = points[points.length - 1];
    const x = xForTime(last.t);
    const y = yForRtt(last.rtt);
    ctx.fillStyle = "rgba(111, 222, 255, 1)";
    ctx.beginPath();
    ctx.arc(x, y, Math.max(3, Math.round(3.5 * dpr)), 0, Math.PI * 2);
    ctx.fill();
  }

  ctx.fillStyle = "rgba(220, 232, 238, 0.86)";
  ctx.font = `${Math.max(10, Math.round(9 * dpr))}px Segoe UI, sans-serif`;
  ctx.textAlign = "left";
  const labelInsetX = plot.left + Math.round(3 * dpr);
  const topLabelY = plot.top + Math.round(2 * dpr);
  const bottomLabelY = plot.bottom - Math.round(2 * dpr);
  ctx.textBaseline = "top";
  ctx.fillText(`${scaleMax} ms`, labelInsetX, topLabelY);
  ctx.textBaseline = "bottom";
  ctx.fillText("0 ms", labelInsetX, bottomLabelY);
  if (!points.length) {
    ctx.textAlign = "center";
    ctx.textBaseline = "middle";
    ctx.fillText("Waiting for link samples", plot.left + plot.width / 2, plot.top + plot.height / 2);
  }
}
;
"use strict";

function updateAudioReadouts() {
  setTextIfChanged(el.audioRateText, `${state.lastAudioRate || intValue(el.audioRate, 0)} Hz`);
  updateBandwidthRates();
  setTextIfChanged(el.rxKbps, `RX ${formatBitRate(state.rxKbps)}`);
  setTextIfChanged(el.txKbps, `TX ${formatBitRate(state.txKbps)}`);
  setTextIfChanged(el.roundTripText, isTimeToReturnEnabled() ? (state.roundTripMs >= 0 ? `RTT ${state.roundTripMs} ms` : "RTT n/a") : "RTT off");
  updateAudioOutputStatusReadout(false);
  updateLinkQualityReadouts();
  updateTxControlReadouts();
}

function updateAudioOutputStatusReadout(force) {
  if (!el.audioOutputText) return;
  const now = performance.now();
  const text = formatAudioOutputStatus(false);
  if (!force && state.lastAudioOutputStatusText === text && state.lastAudioOutputStatusAt && now - state.lastAudioOutputStatusAt < AUDIO_OUTPUT_STATUS_INTERVAL_MS) return;
  if (!force && state.lastAudioOutputStatusAt && now - state.lastAudioOutputStatusAt < AUDIO_OUTPUT_STATUS_INTERVAL_MS) return;
  state.lastAudioOutputStatusAt = now;
  state.lastAudioOutputStatusText = text;
  setTextIfChanged(el.audioOutputText, text);
}

function formatAudioOutputStatus(debug) {
  if (!state.audioOut) return debug ? "out idle" : "Audio idle";
  const status = state.audioOut.status();
  const mode = status.mode || "idle";
  const bufferedMs = Math.max(0, status.bufferedMs || 0);
  const resampleRatio = Number.isFinite(status.adaptiveRatio) ? status.adaptiveRatio : 1;
  const resampleText = `resample ${resampleRatio.toFixed(6)}x`;
  if (debug) return `out ${mode} ${formatDurationMs(bufferedMs)} / target ${formatDurationMs(status.targetMs || 0)} / ${resampleText}`;
  return `Audio ${mode} ${formatDurationMs(bufferedMs)} ${resampleText}`;
}

function updateBandwidthRates() {
  const now = performance.now();
  const elapsed = (now - state.lastRateAt) / 1000;
  if (elapsed < 0.5) return;
  const inboundDelta = state.inboundBytes - state.lastRateInboundBytes;
  const outboundDelta = state.outboundBytes - state.lastRateOutboundBytes;
  const rx = inboundDelta * 8 / elapsed / 1000;
  const tx = outboundDelta * 8 / elapsed / 1000;
  state.rxKbps = state.rxKbps ? (state.rxKbps * 0.65 + rx * 0.35) : rx;
  state.txKbps = state.txKbps ? (state.txKbps * 0.65 + tx * 0.35) : tx;
  state.lastRateInboundBytes = state.inboundBytes;
  state.lastRateOutboundBytes = state.outboundBytes;
  state.lastRateAt = now;
}

function formatTxControlPowerNumber(value) {
  const watts = Number(value);
  if (!Number.isFinite(watts)) return "--";
  if (typeof formatSideMeterPowerNumber === "function") return formatSideMeterPowerNumber(watts);
  const rounded = Math.round(watts);
  return Math.abs(watts - rounded) < 0.05 ? String(rounded) : watts.toFixed(watts >= 10 ? 1 : 2).replace(/\.0+$/, "").replace(/(\.\d*[1-9])0+$/, "$1");
}

function formatTxControlSwrNumber(value) {
  const swr = Number(value);
  return Number.isFinite(swr) ? swr.toFixed(1) : "--";
}

function getTxControlMaxPowerWatts() {
  if (typeof getSideMeterModelMaxPowerWatts === "function") return getSideMeterModelMaxPowerWatts();
  const watts = Number(state.radioModelMaxPowerWatts);
  return Number.isFinite(watts) && watts > 0 ? watts : DEFAULT_TX_POWER_MAX_WATTS;
}

function getTxControlSnapshot() {
  if (typeof getSideMeterTxSnapshot === "function") return getSideMeterTxSnapshot();
  return state;
}

function hasFreshTxSensorSnapshot(snapshot) {
  if (!snapshot || !snapshot.hasTxSensors) return false;
  const lastAt = Number(snapshot.txSensorsLastAt) || 0;
  return !lastAt || performance.now() - lastAt <= TX_SENSOR_STALE_MS;
}

function getTxControlFwdPowerWatts(snapshot) {
  if (!hasFreshTxSensorSnapshot(snapshot)) return null;
  const watts = Number(snapshot.txSensorsRmsWatts);
  return Number.isFinite(watts) ? Math.max(0, watts) : null;
}

function getTxControlSwr(snapshot) {
  if (!hasFreshTxSensorSnapshot(snapshot)) return null;
  const swr = Number(snapshot.txSensorsSwr);
  return Number.isFinite(swr) && swr >= 1 ? swr : null;
}

function setTxControlMeterPercent(node, percent) {
  if (!node) return;
  node.style.setProperty("--tx-meter-pct", `${clamp(Number(percent), 0, 100).toFixed(2)}%`);
}

function updateTxControlPowerScale(maxPowerWatts) {
  if (!el.txFwdPowerScale0) return;
  const modelMaxWatts = Math.max(1, Number(maxPowerWatts) || DEFAULT_TX_POWER_MAX_WATTS);
  setTextIfChanged(el.txFwdPowerScale0, "0");
  setTextIfChanged(el.txFwdPowerScale1, formatTxControlPowerNumber(modelMaxWatts * 0.5));
  setTextIfChanged(el.txFwdPowerScale2, formatTxControlPowerNumber(modelMaxWatts));
  setTextIfChanged(el.txFwdPowerScale3, formatTxControlPowerNumber(modelMaxWatts * 1.5));
}

function updateTxControlReadouts() {
  updateTxControlDriveControls();
  const snapshot = getTxControlSnapshot();
  const maxPowerWatts = getTxControlMaxPowerWatts();
  updateTxControlPowerScale(maxPowerWatts);
  const fwdWatts = getTxControlFwdPowerWatts(snapshot);
  const swr = getTxControlSwr(snapshot);
  setTxControlMeterPercent(el.txFwdPowerMeter, fwdWatts === null ? 0 : fwdWatts / (maxPowerWatts * 1.5) * 100);
  setTxControlMeterPercent(el.txSwrMeter, swr === null ? 0 : (swr - 1) / 2 * 100);
  if (el.txSwrMeter) el.txSwrMeter.classList.toggle("warning", swr !== null && swr >= 2.5);
  setTextIfChanged(el.txFwdPowerMeterValue, fwdWatts === null ? "-- W" : `${formatTxControlPowerNumber(fwdWatts)} W`);
  setTextIfChanged(el.txSwrMeterValue, formatTxControlSwrNumber(swr));
}

function updateRfReadouts() {
  const now = performance.now();
  if (now - state.rfFpsAt > 1000) {
    const measuredFps = state.rfFrames * 1000 / (now - state.rfFpsAt);
    state.rfFps = measuredFps;
    if (measuredFps > 0.1) {
      if (state.rfWaterfallScaleFps <= 0.1) state.rfWaterfallScaleFps = measuredFps;
      else state.rfWaterfallScaleFps += (measuredFps - state.rfWaterfallScaleFps) * 0.12;
    }
    state.rfFrames = 0;
    state.rfFpsAt = now;
  }
  const span = getRfFrequencySpanHz();
  const leftHz = state.activeRfMode === "Display" ? state.lastDisplayLeft : getRfStartOffsetHz(span || 0);
  const ddsHz = getRfDisplayDdsHz();
  const serverDdsHz = getRfServerDisplayDdsHz();
  const serverFrequencyState = getServerDisplayFrequencyState(channel());
  const serverDdsKnown = serverFrequencyState.hasDds;
  const serverDdsText = serverDdsKnown ? String(Math.round(serverDdsHz || 0)) : "n/a";
  const ifState0 = getEffectiveFrequencyState(0);
  const ifState1 = getEffectiveFrequencyState(1);
  const serverIfState0 = getServerDisplayFrequencyState(0);
  const serverIfState1 = getServerDisplayFrequencyState(1);
  const ifText0 = ifState0.hasIf ? String(Math.round(ifState0.ifOffsetHz || 0)) : "n/a";
  const ifText1 = ifState1.hasIf ? String(Math.round(ifState1.ifOffsetHz || 0)) : "n/a";
  const serverIfText0 = serverIfState0.hasIf ? String(Math.round(serverIfState0.ifOffsetHz || 0)) : "n/a";
  const serverIfText1 = serverIfState1.hasIf ? String(Math.round(serverIfState1.ifOffsetHz || 0)) : "n/a";
  setTextIfChanged(el.rfRate, `${state.rfFps.toFixed(1)} fps`);
  setTextIfChanged(el.rfRawDbmRange, formatRfRawDbmRangeText());
  setTextIfChanged(el.rfLeftHz, `LHz ${Math.round(leftHz || 0)}`);
  setTextIfChanged(el.rfSizeHz, `SHz ${Math.round(span || 0)}`);
  setTextIfChanged(el.rfDdsHz, `DDS ${Math.round(ddsHz || 0)} srv ${serverDdsText}`);
  setTextIfChanged(el.rfIfHz, `IF0 ${ifText0} srv0 ${serverIfText0} IF1 ${ifText1} srv1 ${serverIfText1}`);
  updateBandButtons();
}
;
"use strict";

let sideMeterImageReady = false;
let sideMeterFloatImageReady = false;

function syncDebugRibbonVisibility(shouldPersist) {
  const show = !!(el.showDebugRibbon && el.showDebugRibbon.checked);
  if (el.rfDebugRibbon) {
    const header = el.rfDebugRibbon.parentElement;
    el.rfDebugRibbon.hidden = !show;
    el.rfDebugRibbon.style.display = show ? "" : "none";
    if (header) header.hidden = !show;
  }
  if (shouldPersist) persistSettings();
}

function log(message) {
  const date = new Date();
  const stamp = date.toLocaleTimeString();
  el.log.value += `[${stamp}] ${message}\n`;
  el.log.scrollTop = el.log.scrollHeight;
}

function formatDurationMs(value) {
  if (!Number.isFinite(value)) return "n/a";
  if (value < 1000) return `${Math.round(value)} ms`;
  return `${(value / 1000).toFixed(2)} s`;
}

function formatBitRate(kbps) {
  const value = Number(kbps);
  if (!Number.isFinite(value) || value <= 0) return "0.0 kbit/s";
  if (value >= 1000) return `${(value / 1000).toFixed(value >= 10000 ? 1 : 2)} Mbit/s`;
  return `${value.toFixed(value >= 100 ? 0 : 1)} kbit/s`;
}

function beginAudioTransitionGrace(now = performance.now()) {
  state.audioTransitionSuppressUntilAt = Math.max(state.audioTransitionSuppressUntilAt || 0, now + AUDIO_TX_RX_TRANSITION_GRACE_MS);
  state.audioLastPacketAt = 0;
  state.audioExpectedPacketMs = 0;
}

function isAudioTransitionGraceActive(now = performance.now()) {
  return !!state.audioTransitionSuppressUntilAt && now < state.audioTransitionSuppressUntilAt;
}

function noteLinkQualityEvent(kind, count = 1) {
  const amount = Math.max(1, Math.round(Number(count) || 1));
  if (kind === "audio") {
    if (isAudioTransitionGraceActive()) return;
    state.linkQualityPendingAudioDrops += amount;
  } else if (kind === "display") state.linkQualityPendingDisplayErrors += amount;
}

function logDiagnostic(key, message, minIntervalMs = DIAGNOSTIC_LOG_MIN_INTERVAL_MS) {
  const now = performance.now();
  const last = state.diagnosticLastLogAt[key] || 0;
  if (last && now - last < minIntervalMs) return false;
  state.diagnosticLastLogAt[key] = now;
  log(message);
  return true;
}

function resetStreamDiagnostics(scope = "all") {
  if (scope === "all" || scope === "audio") {
    state.audioLastPacketAt = 0;
    state.audioExpectedPacketMs = 0;
    state.audioSuspectedMissingFrames = 0;
    state.audioOutputDrops = 0;
    state.audioOutputUnderruns = 0;
    state.audioInvalidPackets = 0;
    state.audioReconfigureUntilAt = 0;
    state.audioTransitionSuppressUntilAt = 0;
    state.audioExpectedReceiver = -1;
    state.audioExpectedFormat = -1;
    state.audioExpectedSampleRate = 0;
    state.audioExpectedChannels = 0;
    state.audioExpectedScalarLength = 0;
  }
  if (scope === "all" || scope === "audio") {
    clearTxAudioReconfigureWait();
  }
  if (scope === "all" || scope === "display") {
    state.displayDecodeDrops = 0;
    state.displayInvalidPackets = 0;
  }
  if (scope === "all") {
    state.linkQualityHistory = [];
    state.linkQualityLastSampleAt = 0;
    state.linkQualityPendingAudioDrops = 0;
    state.linkQualityPendingDisplayErrors = 0;
  }
  state.diagnosticLastLogAt = {};
}

function noteAudioPacketTiming(frame, now) {
  if (isAudioTransitionGraceActive(now)) {
    state.audioLastPacketAt = now;
    return;
  }
  const sampleRate = frame && frame.sampleRate > 0 ? frame.sampleRate : state.lastAudioRate;
  const channels = frame && frame.channels > 0 ? frame.channels : intValue(el.audioChannels, 1);
  const scalarSamples = frame && frame.length > 0 ? frame.length : 0;
  const samplesPerChannel = channels > 0 && scalarSamples > 0 ? Math.max(1, Math.floor(scalarSamples / channels)) : 0;
  const expectedMs = sampleRate > 0 && samplesPerChannel > 0 ? (samplesPerChannel * 1000) / sampleRate : state.audioExpectedPacketMs;
  if (expectedMs > 0) state.audioExpectedPacketMs = expectedMs;
  if (state.audioLastPacketAt && expectedMs > 0) {
    const gapMs = now - state.audioLastPacketAt;
    const thresholdMs = Math.max(expectedMs * 2.5, expectedMs + AUDIO_GAP_GRACE_MS);
    if (gapMs > thresholdMs) {
      const softLongFrameGap = expectedMs >= 40 && gapMs <= expectedMs * 4;
      if (!softLongFrameGap || isAudioOutputUnderPressure(expectedMs, now)) {
        const missed = Math.max(1, Math.floor(gapMs / expectedMs) - 1);
        state.audioSuspectedMissingFrames += missed;
        logDiagnostic(
          "audio-gap",
          `Audio gap ${formatDurationMs(gapMs)}; missed ${missed}, total ${state.audioSuspectedMissingFrames}`
        );
      }
    }
  }
  state.audioLastPacketAt = now;
}

function noteAudioOutputStarvation() {
  state.audioLastOutputStarvationAt = performance.now();
}

function isAudioOutputUnderPressure(expectedMs, now) {
  if (!el.playAudio || !el.playAudio.checked || !state.audioOut) return false;
  if (state.audioLastOutputStarvationAt && now - state.audioLastOutputStarvationAt < 1200) return true;
  return state.audioOut.isUnderPressure(expectedMs);
}


function setStatus(text) {
  el.statusText.textContent = text;
  if (el.subtitleText) el.subtitleText.textContent = text;
  if (el.statusLight) {
    const lower = String(text || "").toLowerCase();
    const connected = lower === "connected";
    const connecting = lower.indexOf("connecting") >= 0;
    el.statusLight.classList.toggle("connected", connected);
    el.statusLight.classList.toggle("connecting", connecting);
    el.statusLight.classList.toggle("disconnected", !connected && !connecting);
  }
}

function setStream(text) {
  if (el.streamText) el.streamText.textContent = text;
}





function clearDisplayFrameState() {
  if (state.displayDecoder) state.displayDecoder.clear(receiver());
}

function invalidateRfSpectrumScale() {
  state.lastRfSpectrumScaleMinDbm = 0;
  state.lastRfSpectrumScaleMaxDbm = 0;
  state.hasLastRfSpectrumScale = false;
}

function resetRfRawDbmRange() {
  state.rfRawMinDbm = 0;
  state.rfRawMaxDbm = 0;
  state.hasRfRawDbmRange = false;
  setTextIfChanged(el.rfRawDbmRange, "Raw min n/a max n/a dBm");
}

function updateRfRawDbmRangeFromSpectrum(spectrum) {
  if (!spectrum || !spectrum.length) {
    resetRfRawDbmRange();
    return;
  }
  let minDbm = Infinity;
  let maxDbm = -Infinity;
  for (let i = 0; i < spectrum.length; i++) {
    const value = spectrum[i];
    if (!Number.isFinite(value)) continue;
    if (value < minDbm) minDbm = value;
    if (value > maxDbm) maxDbm = value;
  }
  if (!Number.isFinite(minDbm) || !Number.isFinite(maxDbm)) {
    resetRfRawDbmRange();
    return;
  }
  state.rfRawMinDbm = minDbm;
  state.rfRawMaxDbm = maxDbm;
  state.hasRfRawDbmRange = true;
}

function formatRfRawDbmRangeText() {
  if (!state.hasRfRawDbmRange) return "Raw min n/a max n/a dBm";
  return `Raw min ${state.rfRawMinDbm.toFixed(1)} max ${state.rfRawMaxDbm.toFixed(1)} dBm`;
}

function beginRfDisplayRangeTransition() {
  state.holdRfSpectrumUntilNextDisplayFrame = true;
  invalidateRfSpectrumScale();
  resetRfRawDbmRange();
  scheduleRender(RENDER_DIRTY_RF);
}
;
"use strict";

function receiver() {
  return clamp(intValue(el.receiver, 0), 0, 15);
}

function channel() {
  if (receiver() === 1) return 0;
  return clamp(intValue(el.channel, 0), 0, 15);
}

function cloneReceiverStateValue(value) {
  if (Array.isArray(value)) return value.map((item) => cloneReceiverStateValue(item));
  if (value instanceof Float32Array) return new Float32Array(value);
  if (value && typeof value === "object") {
    const copy = {};
    Object.keys(value).forEach((key) => {
      copy[key] = cloneReceiverStateValue(value[key]);
    });
    return copy;
  }
  return value;
}

function normalizeReceiverIndex(rxIndex) {
  const rx = Math.round(Number(rxIndex));
  return Number.isFinite(rx) && rx >= 0 ? rx : -1;
}

function normalizeChannelIndex(channelIndex) {
  const ch = Math.round(Number(channelIndex));
  return Number.isFinite(ch) && ch >= 0 ? ch : -1;
}

function createReceiverChannelStateFromDefaults() {
  return cloneReceiverStateValue(RECEIVER_CHANNEL_STATE_DEFAULTS);
}

function createReceiverStateFromDefaults() {
  const snapshot = cloneReceiverStateValue(RECEIVER_STATE_DEFAULTS);
  snapshot.channels = [createReceiverChannelStateFromDefaults(), createReceiverChannelStateFromDefaults()];
  return snapshot;
}

function ensureReceiverStateStructure(snapshot) {
  if (!snapshot) return null;
  if (!Array.isArray(snapshot.channels)) snapshot.channels = [];
  while (snapshot.channels.length < 2) snapshot.channels.push(createReceiverChannelStateFromDefaults());
  if (!Array.isArray(snapshot.serverIfOffsetByChannel)) snapshot.serverIfOffsetByChannel = [snapshot.serverIfOffsetHz || 0, 0];
  if (!Array.isArray(snapshot.hasServerIfOffsetByChannel)) snapshot.hasServerIfOffsetByChannel = [!!snapshot.hasServerIfOffset, false];
  while (snapshot.serverVfoByChannel.length < snapshot.channels.length) snapshot.serverVfoByChannel.push(0);
  while (snapshot.serverIfOffsetByChannel.length < snapshot.channels.length) snapshot.serverIfOffsetByChannel.push(0);
  while (snapshot.hasServerVfoByChannel.length < snapshot.channels.length) snapshot.hasServerVfoByChannel.push(false);
  while (snapshot.hasServerIfOffsetByChannel.length < snapshot.channels.length) snapshot.hasServerIfOffsetByChannel.push(false);
  while (snapshot.vfoByChannel.length < snapshot.channels.length) snapshot.vfoByChannel.push(0);
  while (snapshot.hasVfoByChannel.length < snapshot.channels.length) snapshot.hasVfoByChannel.push(false);
  return snapshot;
}

function ensureReceiverState(rxIndex) {
  const rx = normalizeReceiverIndex(rxIndex);
  if (rx < 0) return null;
  if (!Array.isArray(state.receivers)) state.receivers = [];
  if (!state.receivers[rx]) state.receivers[rx] = createReceiverStateFromDefaults();
  return ensureReceiverStateStructure(state.receivers[rx]);
}

function ensureReceiverChannelStateSnapshot(snapshot, channelIndex) {
  const ch = normalizeChannelIndex(channelIndex);
  if (!snapshot || ch < 0) return null;
  ensureReceiverStateStructure(snapshot);
  while (snapshot.channels.length <= ch) snapshot.channels.push(createReceiverChannelStateFromDefaults());
  while (snapshot.serverVfoByChannel.length <= ch) snapshot.serverVfoByChannel.push(0);
  while (snapshot.serverIfOffsetByChannel.length <= ch) snapshot.serverIfOffsetByChannel.push(0);
  while (snapshot.hasServerVfoByChannel.length <= ch) snapshot.hasServerVfoByChannel.push(false);
  while (snapshot.hasServerIfOffsetByChannel.length <= ch) snapshot.hasServerIfOffsetByChannel.push(false);
  while (snapshot.vfoByChannel.length <= ch) snapshot.vfoByChannel.push(0);
  while (snapshot.hasVfoByChannel.length <= ch) snapshot.hasVfoByChannel.push(false);
  if (!snapshot.channels[ch]) snapshot.channels[ch] = createReceiverChannelStateFromDefaults();
  return snapshot.channels[ch];
}

function ensureReceiverChannelState(rxIndex, channelIndex) {
  const snapshot = ensureReceiverState(rxIndex);
  return ensureReceiverChannelStateSnapshot(snapshot, channelIndex);
}

function getActiveReceiverState() {
  return ensureReceiverState(receiver());
}

function getActiveChannelState(channelIndex = channel()) {
  return ensureReceiverChannelState(receiver(), channelIndex);
}

function syncReceiverChannelStateFromLegacy(snapshot, channelIndex) {
  const ch = normalizeChannelIndex(channelIndex);
  if (!snapshot || ch < 0) return;
  const channelState = ensureReceiverChannelStateSnapshot(snapshot, ch);
  const validVfoChannel = ch >= 0 && ch < snapshot.serverVfoByChannel.length;
  const validIfChannel = ch >= 0 && ch < snapshot.serverIfOffsetByChannel.length;
  if (validVfoChannel) {
    channelState.serverVfoHz = snapshot.serverVfoByChannel[ch];
    channelState.hasServerVfoFrequency = !!snapshot.hasServerVfoByChannel[ch];
    channelState.vfoHz = snapshot.vfoByChannel[ch];
    channelState.hasVfoFrequency = !!snapshot.hasVfoByChannel[ch];
  }
  if (validIfChannel) {
    channelState.serverIfOffsetHz = snapshot.serverIfOffsetByChannel[ch];
    channelState.hasServerIfOffset = !!snapshot.hasServerIfOffsetByChannel[ch];
  }
  if (ch === 0) {
    if (snapshot.hasServerVfoFrequency) {
      channelState.serverVfoHz = snapshot.serverVfoHz;
      channelState.hasServerVfoFrequency = true;
    }
    if (snapshot.hasServerIfOffset) {
      channelState.serverIfOffsetHz = snapshot.serverIfOffsetHz;
      channelState.hasServerIfOffset = true;
    }
    if (snapshot.hasVfoFrequency) {
      channelState.vfoHz = snapshot.tunedHz;
      channelState.hasVfoFrequency = true;
    }
  }
}

function syncReceiverChannelStatesFromLegacy(snapshot) {
  if (!snapshot) return;
  ensureReceiverStateStructure(snapshot);
  for (let index = 0; index < snapshot.channels.length; index++) syncReceiverChannelStateFromLegacy(snapshot, index);
}

function updateReceiverChannelState(rxIndex, channelIndex, updateAction) {
  const rx = normalizeReceiverIndex(rxIndex);
  const ch = normalizeChannelIndex(channelIndex);
  if (rx < 0 || ch < 0) return false;
  const channelState = ensureReceiverChannelState(rx, ch);
  if (!channelState) return false;
  updateAction(channelState, rx === receiver() && ch === channel());
  return rx === receiver();
}

function setReceiverChannelStateValues(rxIndex, values) {
  const snapshot = ensureReceiverState(rxIndex);
  if (!snapshot || !values) return;
  ensureReceiverStateStructure(snapshot);
  for (let index = 0; index < snapshot.channels.length; index++) {
    const channelState = ensureReceiverChannelStateSnapshot(snapshot, index);
    Object.keys(values).forEach((key) => {
      channelState[key] = values[key];
    });
  }
}

function getReceiverChannelStateValue(channelIndex, key, fallback) {
  const channelState = getActiveChannelState(channelIndex);
  if (!channelState || !Object.prototype.hasOwnProperty.call(channelState, key)) return fallback;
  const value = channelState[key];
  if (value === "" || value === null || typeof value === "undefined") return fallback;
  return value;
}

function setReceiverChannelAudioMute(rxIndex, muted) {
  const snapshot = ensureReceiverState(rxIndex);
  if (!snapshot) return;
  ensureReceiverStateStructure(snapshot);
  for (let index = 0; index < snapshot.channels.length; index++) {
    const channelState = ensureReceiverChannelStateSnapshot(snapshot, index);
    channelState.muted = !!muted;
  }
}

function setReceiverChannelSqlState(rxIndex, key, value) {
  const snapshot = ensureReceiverState(rxIndex);
  if (!snapshot) return;
  ensureReceiverStateStructure(snapshot);
  for (let index = 0; index < snapshot.channels.length; index++) {
    const channelState = ensureReceiverChannelStateSnapshot(snapshot, index);
    channelState[key] = value;
  }
}

function resetCanonicalReceiverStates() {
  state.receivers = [createReceiverStateFromDefaults(), createReceiverStateFromDefaults()];
}

function saveReceiverState(rxIndex = receiver()) {
  const rx = normalizeReceiverIndex(rxIndex);
  if (rx < 0) return;
  const snapshot = ensureReceiverState(rx);
  if (!snapshot) return;
  RECEIVER_STATE_KEYS.forEach((key) => {
    snapshot[key] = cloneReceiverStateValue(state[key]);
  });
  syncReceiverChannelStatesFromLegacy(snapshot);
}

function getReceiverStateSnapshot(rxIndex) {
  return ensureReceiverState(rxIndex);
}

function updateStoredReceiverState(rxIndex, updateAction) {
  const rx = normalizeReceiverIndex(rxIndex);
  if (rx < 0) return false;
  const snapshot = ensureReceiverState(rx);
  if (!snapshot) return false;
  if (rx === receiver()) {
    updateAction(state, true);
    saveReceiverState(rx);
    return true;
  }
  updateAction(snapshot, false);
  syncReceiverChannelStatesFromLegacy(snapshot);
  return false;
}

function ensureReceiverAudioArrays(rxIndex) {
  const rx = Math.round(Number(rxIndex));
  if (!Number.isFinite(rx) || rx < 0) return false;
  while (state.rxMute.length <= rx) state.rxMute.push(false);
  while (state.rxAf.length <= rx) state.rxAf.push([100, 100]);
  while (state.rxBalance.length <= rx) state.rxBalance.push([0, 0]);
  while (state.sqlEnabled.length <= rx) state.sqlEnabled.push(false);
  while (state.sqlLevel.length <= rx) state.sqlLevel.push(-80);
  ensureReceiverState(rx);
  return true;
}

function resetReceiverAudioArrays() {
  state.rxMute = [false, false];
  state.rxAf = [[100, 100], [100, 100]];
  state.rxBalance = [[0, 0], [0, 0]];
  state.sqlEnabled = [false, false];
  state.sqlLevel = [-80, -80];
}

function getReceiverSnapshotFrequencyState(snapshot, channelIndex) {
  if (!snapshot) return { ddsHz: 0, vfoHz: 0, ifOffsetHz: 0, hasDds: false, hasVfo: false, hasIf: false };
  ensureReceiverStateStructure(snapshot);
  const ch = normalizeChannelIndex(channelIndex);
  const channelState = ensureReceiverChannelStateSnapshot(snapshot, ch < 0 ? 0 : ch);
  const validChannel = ch >= 0 && ch < snapshot.serverVfoByChannel.length;
  let hasDds = !!snapshot.hasServerDdsFrequency;
  let ddsHz = hasDds ? snapshot.serverDdsHz : 0;
  let hasIf = !!(channelState && channelState.hasServerIfOffset);
  let ifOffsetHz = hasIf ? channelState.serverIfOffsetHz : 0;
  if (!hasIf && validChannel && snapshot.hasServerIfOffsetByChannel[ch]) {
    hasIf = true;
    ifOffsetHz = snapshot.serverIfOffsetByChannel[ch];
  }
  if (!hasIf && ch === 0 && snapshot.hasServerIfOffset) {
    hasIf = true;
    ifOffsetHz = snapshot.serverIfOffsetHz;
  }
  let hasVfo = !!(channelState && channelState.hasServerVfoFrequency);
  let vfoHz = hasVfo ? channelState.serverVfoHz : 0;
  if (!hasVfo && validChannel && snapshot.hasServerVfoByChannel[ch]) {
    hasVfo = true;
    vfoHz = snapshot.serverVfoByChannel[ch];
  }
  if (!hasVfo && ch === 0 && snapshot.hasServerVfoFrequency) {
    hasVfo = true;
    vfoHz = snapshot.serverVfoHz;
  }
  if (!hasDds && hasVfo && hasIf) {
    ddsHz = Math.max(0, Math.round(vfoHz - ifOffsetHz));
    hasDds = true;
  }
  if (!hasVfo && ch === 0 && hasDds && hasIf) {
    vfoHz = Math.max(0, Math.round(ddsHz + ifOffsetHz));
    hasVfo = true;
  }
  if (snapshot.hasCtunState && snapshot.isCtunEnabled && hasDds && hasIf && (!hasVfo || ch === 0 && !snapshot.hasServerVfoByChannel[0])) {
    vfoHz = Math.max(0, Math.round(ddsHz + ifOffsetHz));
    hasVfo = true;
  }
  if (!hasVfo && ch === 0 && hasDds) {
    vfoHz = ddsHz;
    hasVfo = true;
  }
  if (!hasDds && hasVfo) {
    ddsHz = vfoHz;
    hasDds = true;
  }
  const modulation = String((channelState && channelState.currentModulation) || snapshot.currentModulation || "").toUpperCase();
  if (snapshot.hasCtunState && !snapshot.isCtunEnabled && ch === 0 && !isCwModulationMode(modulation)) {
    if (hasDds) {
      vfoHz = ddsHz;
      hasVfo = true;
    } else if (hasVfo) {
      ddsHz = vfoHz;
      hasDds = true;
    }
  }
  return { ddsHz, vfoHz, ifOffsetHz, hasDds, hasVfo, hasIf };
}

function getReceiverDisplayFrequencyState(rxIndex, channelIndex) {
  const rx = normalizeReceiverIndex(rxIndex);
  if (rx < 0) return { ddsHz: 0, vfoHz: 0, ifOffsetHz: 0, hasDds: false, hasVfo: false, hasIf: false };
  const selectedChannel = Number.isFinite(channelIndex) ? channelIndex : rx === 1 ? 0 : channel();
  return getReceiverSnapshotFrequencyState(ensureReceiverState(rx), selectedChannel);
}

function syncStoredReceiverLegacyFrequency(snapshot, channelIndex) {
  const frequencyState = getReceiverSnapshotFrequencyState(snapshot, channelIndex);
  const ch = normalizeChannelIndex(channelIndex);
  if (frequencyState.hasDds) {
    snapshot.centreHz = frequencyState.ddsHz;
    snapshot.hasDdsFrequency = true;
  }
  if (frequencyState.hasIf) {
    snapshot.ifOffsetHz = frequencyState.ifOffsetHz;
    snapshot.hasIfOffset = true;
  }
  const validChannel = ch >= 0 && ch < snapshot.vfoByChannel.length;
  if (validChannel && frequencyState.hasVfo) {
    snapshot.vfoByChannel[ch] = frequencyState.vfoHz;
    snapshot.hasVfoByChannel[ch] = true;
  }
  if (ch === 0 && frequencyState.hasVfo) {
    snapshot.tunedHz = frequencyState.vfoHz;
    snapshot.hasVfoFrequency = true;
  }
  syncReceiverChannelStateFromLegacy(snapshot, ch);
}

function applyReceiverStateSnapshot(snapshot) {
  if (!snapshot) return;
  ensureReceiverStateStructure(snapshot);
  RECEIVER_STATE_KEYS.forEach((key) => {
    if (Object.prototype.hasOwnProperty.call(snapshot, key)) {
      state[key] = cloneReceiverStateValue(snapshot[key]);
    }
  });
  state.overlayStateKey = "";
  state.overlayStateKeyB = "";
  state.overlayModeOptionsKey = "";
  state.overlayModeOptionsKeyB = "";
  state.overlayDspOptionsKey = "";
  state.overlayDspOptionsKeyB = "";
  state.overlayStepOptionsKey = "";
  state.overlayStepOptionsKeyB = "";
  state.overlayBandOptionsKey = "";
  state.overlayBandOptionsKeyB = "";
  state.overlayAgcOptionsKey = "";
  state.overlayAgcOptionsKeyB = "";
  state.overlayAudioOptionsKey = "";
  state.overlayAudioOptionsKeyB = "";
  clearRfFilterDragOverride();
  clearFrequencyDragOverride();
  state.overlayFrequencyEditChannel = -1;
  el.filterLow.value = String(state.filterLow);
  el.filterHigh.value = String(state.filterHigh);
  if (state.currentModulation) selectModeFromServer(state.currentModulation);
  const displayFrequencyHz = state.hasVfoFrequency ? state.tunedHz : state.hasDdsFrequency ? state.centreHz : state.serverVfoHz || state.serverDdsHz || 0;
  if (displayFrequencyHz > 0) el.frequency.value = String(Math.round(displayFrequencyHz));
  updateRadioControlButtons();
  updateRfTitle();
  updateBandButtons();
  refreshFilterPresetControls();
}

function restoreReceiverState(rxIndex) {
  const rx = normalizeReceiverIndex(rxIndex);
  const snapshot = rx >= 0 ? ensureReceiverState(rx) : null;
  if (snapshot) {
    applyReceiverStateSnapshot(snapshot);
    return true;
  }
  clearReceiverState();
  return false;
}

function updateReceiverButtons() {
  const rx = receiver();
  if (el.rx1Button) el.rx1Button.classList.toggle("active", rx === 0);
  if (el.rx2Button) el.rx2Button.classList.toggle("active", rx === 1);
}

function setReceiverValue(rx) {
  const clamped = Math.max(0, Math.round(Number(rx) || 0));
  el.receiver.value = String(clamped);
  el.channel.value = "0";
  updateReceiverButtons();
  return clamped;
}

function switchReceiver(rx) {
  const nextRx = Math.max(0, Math.round(Number(rx) || 0));
  const previousRx = receiver();
  if (nextRx === previousRx) {
    updateReceiverButtons();
    return;
  }

  disarmBrowserVox(); // MW0LGE(ai)
  finishTxRequest();
  saveReceiverState(previousRx);

  if (!state.authenticated || !state.connected || !state.socket || state.socket.readyState !== WebSocket.OPEN) {
    setReceiverValue(nextRx);
    restoreReceiverState(nextRx);
    persistSettings();
    syncRfControlsToCSharp();
    scheduleRender(RENDER_DIRTY_ALL);
    return;
  }

  if (canUsePermission("view_status")) sendTciCommand("RX_SENSORS_ENABLE_EX", [previousRx, 0, false, RX_SENSOR_UPDATE_INTERVAL_MS]);
  stopRf(false);
  if (canUsePermission("listen_rx_audio") && el.codec.value !== "off") sendTciCommand("AUDIO_STOP", previousRx);
  if (state.audioOut) state.audioOut.clear();
  clearCoalescedCommands();
  resetStreamDiagnostics("all");
  setReceiverValue(nextRx);
  restoreReceiverState(nextRx);
  state.rfActive = false;
  state.activeRfMode = "Off";
  configureInitialStreams();
  persistSettings();
  scheduleRender(RENDER_DIRTY_ALL);
}


function resetRfAveragingState() {
  state.rfAverageBuffer = null;
}

function getSelectedRfAverageFrameCount() {
  if (!el.rfAverage || el.rfAverage.value === "Off") return 1;
  return clamp(intValue(el.rfAverage, 1), 1, 32);
}

function applyRfAveraging(spectrum) {
  if (!spectrum || !spectrum.length) {
    state.rfAverageBuffer = null;
    return new Float32Array(0);
  }
  const frameCount = getSelectedRfAverageFrameCount();
  if (frameCount <= 1) {
    state.rfAverageBuffer = null;
    return spectrum;
  }
  if (!state.rfAverageBuffer || state.rfAverageBuffer.length !== spectrum.length) {
    state.rfAverageBuffer = new Float32Array(spectrum);
    return state.rfAverageBuffer;
  }
  const alpha = 1 / frameCount;
  for (let index = 0; index < spectrum.length; index++) {
    state.rfAverageBuffer[index] += (spectrum[index] - state.rfAverageBuffer[index]) * alpha;
  }
  return state.rfAverageBuffer;
}
;
"use strict";

function getAudioSettingsLikeCSharp() {
  const codec = el.codec.value;
  if (codec === "off") {
    return { codec, sampleRate: 0, channels: 0, packetSamples: 0 };
  }
  const sampleRate = audioRateForCodec();
  const channels = intValue(el.audioChannels, 1);
  if (codec === "opus") {
    const frameMs = opusFrameMsValue();
    const bitrate = clamp(intValue(el.opusBitrate, 16000), 6000, 512000);
    el.opusBitrate.value = String(bitrate);
    return {
      codec,
      sampleRate,
      channels,
      packetSamples: opusPacketSamplesFor(sampleRate, frameMs),
      opus: {
        application: el.opusApplication.value,
        signal: el.opusSignal.value,
        bandwidth: el.opusBandwidth.value,
        bitrate,
        vbr: el.opusVbr.checked,
        cvbr: el.opusCvbr.checked,
        complexity: clamp(intValue(el.opusComplexity, 10), 0, 10),
        fec: el.opusFec.checked,
        dtx: el.opusDtx.checked,
        packetLoss: clamp(intValue(el.opusPacketLoss, 0), 0, 100),
        frameMs
      }
    };
  }
  return {
    codec,
    sampleRate,
    channels,
    packetSamples: intValue(el.packetSamples, 2880)
  };
}

function audioFormatForSettings(settings) {
  if (!settings || settings.codec === "off") return -1;
  return settings.codec === "opus" ? 10 : 3;
}

function beginAudioReconfigure(settings, clearOutput) {
  const safeSettings = settings || getAudioSettingsLikeCSharp();
  const channels = Math.max(1, safeSettings.channels || 1);
  state.audioReconfigureUntilAt = performance.now() + 1500;
  state.audioExpectedReceiver = receiver();
  state.audioExpectedFormat = audioFormatForSettings(safeSettings);
  state.audioExpectedSampleRate = safeSettings.sampleRate || 0;
  state.audioExpectedChannels = safeSettings.channels || 0;
  state.audioExpectedScalarLength = safeSettings.packetSamples > 0 ? safeSettings.packetSamples * channels : 0;
  state.audioLastPacketAt = 0;
  state.audioExpectedPacketMs = 0;
  if (clearOutput && state.audioOut) state.audioOut.clear();
  if (safeSettings.codec === "opus" && state.opusDecoder) state.opusDecoder.reset();
}

function clearAudioReconfigureWait() {
  state.audioReconfigureUntilAt = 0;
  state.audioExpectedReceiver = -1;
  state.audioExpectedFormat = -1;
  state.audioExpectedSampleRate = 0;
  state.audioExpectedChannels = 0;
  state.audioExpectedScalarLength = 0;
  state.audioLastPacketAt = 0;
  state.audioExpectedPacketMs = 0;
}

function beginTxAudioReconfigure(settings) {
  const safeSettings = settings || getAudioSettingsLikeCSharp();
  const channels = Math.max(1, safeSettings.channels || 1);
  state.txAudioReconfigureUntilAt = performance.now() + 1500;
  state.txAudioExpectedFormat = audioFormatForSettings(safeSettings);
  state.txAudioExpectedSampleRate = safeSettings.sampleRate || 0;
  state.txAudioExpectedChannels = safeSettings.channels || 0;
  state.txAudioExpectedScalarLength = safeSettings.packetSamples > 0 ? safeSettings.packetSamples * channels : 0;
  if (state.txAudioCapture) state.txAudioCapture.clear();
  if (state.txOpusEncoder) state.txOpusEncoder.reset();
}

function clearTxAudioReconfigureWait() {
  state.txAudioReconfigureUntilAt = 0;
  state.txAudioExpectedFormat = -1;
  state.txAudioExpectedSampleRate = 0;
  state.txAudioExpectedChannels = 0;
  state.txAudioExpectedScalarLength = 0;
}

function shouldIgnoreTxChronoFrameDuringReconfigure(frame) {
  if (!state.txAudioReconfigureUntilAt || !frame || frame.streamType !== TX_CHRONO_STREAM_TYPE) return false;
  const now = performance.now();
  if (now > state.txAudioReconfigureUntilAt) {
    clearTxAudioReconfigureWait();
    return false;
  }
  if (state.txAudioExpectedFormat >= 0 && frame.format !== state.txAudioExpectedFormat) return true;
  if (state.txAudioExpectedSampleRate > 0 && frame.sampleRate !== state.txAudioExpectedSampleRate) return true;
  if (state.txAudioExpectedChannels > 0 && frame.channels !== state.txAudioExpectedChannels) return true;
  if (state.txAudioExpectedScalarLength > 0 && frame.length !== state.txAudioExpectedScalarLength) return true;
  clearTxAudioReconfigureWait();
  return false;
}

function shouldIgnoreAudioFrameDuringReconfigure(frame, now) {
  if (!state.audioReconfigureUntilAt || !frame || frame.streamType !== 1) return false;
  if (now > state.audioReconfigureUntilAt) {
    clearAudioReconfigureWait();
    return false;
  }
  if (state.audioExpectedReceiver >= 0 && frame.receiver !== state.audioExpectedReceiver) return true;
  if (state.audioExpectedFormat >= 0 && frame.format !== state.audioExpectedFormat) return true;
  if (state.audioExpectedSampleRate > 0 && frame.sampleRate !== state.audioExpectedSampleRate) return true;
  if (state.audioExpectedChannels > 0 && frame.channels !== state.audioExpectedChannels) return true;
  if (state.audioExpectedScalarLength > 0 && frame.length !== state.audioExpectedScalarLength) return true;
  clearAudioReconfigureWait();
  return false;
}

function shouldSuppressAudioGapDetection(frame) {
  return frame && frame.streamType === 1 && frame.format === 10 && el.opusDtx && el.opusDtx.checked;
}
;
"use strict";

function resetAuthenticationState() {
  clearProcessingRequests(); // MW0LGE(ai)
  state.processing.clear(); // MW0LGE(ai) Never replay radio settings on reconnect.
  state.receiveOnly = false;
  state.radioReady = false;
  state.authenticationRequired = false;
  state.authenticated = false;
  state.authenticationOkReceived = false;
  state.authPermissionsReceived = false;
  state.initialStreamsConfigured = false;
  state.authPermissions = new Set();
  state.authPermissionText = "";
  hideAuthenticationDialog();
  refreshPermissionUi();
}


function showAuthenticationDialog(message) {
  if (!el.authModal) return;
  el.authModal.hidden = false;
  if (el.authMessage) el.authMessage.textContent = message || "";
  if (el.authAccessCode) {
    el.authAccessCode.disabled = false;
    el.authAccessCode.focus();
    el.authAccessCode.select();
  }
  if (el.authSubmitButton) el.authSubmitButton.disabled = false;
}

function hideAuthenticationDialog() {
  if (el.authModal) el.authModal.hidden = true;
  if (el.authAccessCode) el.authAccessCode.value = "";
  if (el.authMessage) el.authMessage.textContent = "";
}






function clearPermissionDisabledState() {
  document.querySelectorAll("[data-permission-was-disabled]").forEach((node) => {
    if ("disabled" in node) node.disabled = node.dataset.permissionWasDisabled === "1";
    delete node.dataset.permissionWasDisabled;
  });
  document.querySelectorAll(".permission-disabled").forEach((node) => {
    node.classList.remove("permission-disabled");
    node.removeAttribute("aria-disabled");
  });
}

function setPermissionBlocked(node, blocked, permission) {
  if (!node) return;
  if (!blocked) return;
  if ("disabled" in node) {
    if (!("permissionWasDisabled" in node.dataset)) node.dataset.permissionWasDisabled = node.disabled ? "1" : "0";
    node.disabled = true;
  }
  node.classList.add("permission-disabled");
  node.setAttribute("aria-disabled", "true");
  if (permission) node.title = node.title || `Requires ${permission}`;
}

function blockNodesForPermission(nodes, permission, extraBlocked = false) {
  const blocked = extraBlocked || !canUsePermission(permission);
  nodes.filter(Boolean).forEach((node) => setPermissionBlocked(node, blocked, permission));
}

function requireUiPermission(permission) {
  if (canUsePermission(permission)) return true;
  showPermissionDenied(permission);
  return false;
}

function applyPermissionRestrictionsOnly() {
  const audioSettings = [el.audioRate, el.audioChannels, el.packetSamples, el.codec, el.audioNetworkProfile, el.audioStartBufferMs, el.audioMaxBufferMs, el.audioBufferCapacityMs, el.opusApplication, el.opusSignal, el.opusBandwidth, el.opusBitrate, el.opusComplexity, el.opusFrameMs, el.opusVbr, el.opusCvbr, el.opusFec, el.opusDtx, el.opusPacketLoss];
  blockNodesForPermission([el.playAudio, el.audioUnlockButton, el.audioAdaptiveResampling], "listen_rx_audio");
  blockNodesForPermission([el.useMic, el.pttButton], canUsePermission("tx_ptt") ? "tx_audio" : "tx_ptt");
  blockNodesForPermission(audioSettings, "change_rx_audio");
  blockNodesForPermission([el.rfMode], "change_display", !canUsePermission("view_spectrum"));
  blockNodesForPermission([el.iqRate, el.rfAverage, el.displayPixels, el.displayRate, el.rfWaterfallFramesPerLine, el.displayMousewheelZoomStep, el.displayFft, el.displayWindow, el.displayDetector, el.displayAverage, el.displayMin, el.displayMax, el.displayAvgTime, el.displayAccuracy, el.displayKeyframe, el.quantBits, el.displayOneHz, el.displayDelta, el.displayBlockDelta, el.displayAdaptive], "change_display");
  blockNodesForPermission(Array.from(document.querySelectorAll("[data-view-option-control='1']")), "change_display");
  blockNodesForPermission([el.sensorsSmeter, el.timeToReturn], "view_status");
  blockNodesForPermission([el.mode], "change_mode");
  blockNodesForPermission([el.filterLow, el.filterHigh], "change_rx_filter");
  blockNodesForPermission(Array.from(document.querySelectorAll("[data-filter-preset-control='1']")), "change_rx_filter");
  blockNodesForPermission([el.tuneButton], "tx_tune");
  blockNodesForPermission([el.twoToneButton, el.txDrive, el.txTuneDrive], "tx_power");
  blockNodesForPermission([el.monButton], "change_rx_audio");
  blockNodesForPermission([el.psaButton], "tx_settings");
  blockNodesForPermission([el.duplexButton], "change_display");
  document.querySelectorAll("[data-band-key]").forEach((node) => setPermissionBlocked(node, !canUsePermission("change_frequency"), "change_frequency"));
  OVERLAY_CHANNELS.forEach((channelIndex) => {
    const refs = getOverlayRefs(channelIndex);
    blockNodesForPermission([refs.frequency], "change_frequency");
    blockNodesForPermission([refs.modeText], "change_mode");
    blockNodesForPermission([refs.splitButton], "tx_settings");
    blockNodesForPermission([refs.agcButton, refs.dspButton], "change_rx_dsp");
    blockNodesForPermission([refs.audioButton], "change_rx_audio", !canUsePermission("listen_rx_audio"));
    blockNodesForPermission([refs.stepButton], "change_frequency");
    if (!canUsePermission("change_frequency") && refs.stepPopup) refs.stepPopup.hidden = true;
    if (refs.stateRow) {
      refs.stateRow.querySelectorAll('[data-action="band"]').forEach((node) => setPermissionBlocked(node, !canUsePermission("change_frequency"), "change_frequency"));
      refs.stateRow.querySelectorAll('[data-action="ctun"]').forEach((node) => setPermissionBlocked(node, !canUsePermission("change_rx_frontend"), "change_rx_frontend"));
      refs.stateRow.querySelectorAll('[data-action="split"]').forEach((node) => setPermissionBlocked(node, !canUsePermission("tx_settings"), "tx_settings"));
    }
  });
}

function refreshPermissionUi() {
  clearPermissionDisabledState();
  syncAudioControlsToCSharp();
  syncRfControlsToCSharp();
  updateReceiverButtons();
  refreshFilterPresetControls();
  applyPermissionRestrictionsOnly();
  updateRadioControlButtons();
  updateBrowserAudioControls();
}



function configureInitialStreams() {
  const rx = receiver();
  const canListen = canUsePermission("listen_rx_audio");
  const canChangeRxAudio = canUsePermission("change_rx_audio");
  const canViewSpectrum = canUsePermission("view_spectrum");
  const settings = canListen && canChangeRxAudio ? getAudioSettingsLikeCSharp() : { codec: el.codec.value };
  if (settings.codec !== "off" && canListen && canChangeRxAudio) beginAudioReconfigure(settings, true);
  else clearAudioReconfigureWait();
  if (canUsePermission("view_status")) {
    sendTciCommand("RX_SENSORS_ENABLE_EX", [rx, 0, boolText(isSensorsSmeterEnabled()), RX_SENSOR_UPDATE_INTERVAL_MS]);
    sendTciCommand("TX_SENSORS_ENABLE", [boolText(isSensorsSmeterEnabled()), TX_SENSOR_UPDATE_INTERVAL_MS]);
  }
  if (canListen && canChangeRxAudio) {
    sendTciCommand("AUDIO_CODEC", settings.codec);
    sendTciCommand("AUDIO_STREAM_SAMPLE_TYPE", settings.codec === "opus" ? "opus" : "float32");
    if (settings.codec !== "off") {
      sendTciCommand("AUDIO_SAMPLERATE", settings.sampleRate);
      sendTciCommand("AUDIO_STREAM_CHANNELS", settings.channels);
      if (settings.codec === "opus") sendOpusSettings(settings.opus);
      sendTciCommand("AUDIO_STREAM_SAMPLES", settings.packetSamples);
      sendTciCommand("TX_STREAM_AUDIO_BUFFERING", TX_AUDIO_BUFFERING_MS);
    }
  }
  // Thetis pushes receiver-specific TRX and Tune states. Queries return global MOX and Tune.
  function query(name, args = rx) {
    if (canUsePermission(getTciCommandDefinition(name).permission)) sendTciCommand(name, args);
  }
  query("DDS");
  query("IF", [rx, 0]);
  query("IF", [rx, 1]);
  query("MODULATION");
  query("LOCK");
  query("SPLIT_ENABLE");
  query("RIT_ENABLE");
  query("XIT_ENABLE");
  query("RIT_OFFSET");
  query("XIT_OFFSET");
  query("DRIVE");
  query("TUNE_DRIVE");
  query("RX_NB_ENABLE");
  query("RX_NB_ENABLE_EX");
  query("RX_NR_ENABLE");
  query("RX_NR_ENABLE_EX");
  query("RX_ANF_ENABLE");
  query("RX_SNB_ENABLE");
  query("RX_APF_ENABLE");
  query("RX_BIN_ENABLE");
  query("AGC_MODE");
  query("AGC_GAIN");
  query("AGC_AUTO_EX");
  query("RX_MUTE");
  query("RX_VOLUME", [rx, 0]);
  query("RX_VOLUME", [rx, 1]);
  query("RX_BALANCE", [rx, 0]);
  query("RX_BALANCE", [rx, 1]);
  query("SQL_ENABLE");
  query("SQL_LEVEL");
  query("RX_FILTER_BAND");
  if (canListen && settings.codec !== "off") sendTciCommand("AUDIO_START", rx);
  if (canViewSpectrum) startRf();
  else setStream(canListen && settings.codec !== "off" ? "Audio only" : "Status only");
}
;
"use strict";

function resetOpusDiagnostics() {
  state.opusFrames = 0;
  state.opusDecodedBlocks = 0;
  state.opusDecodedSamples = 0;
  state.opusLastPacketBytes = 0;
  state.opusMinPacketBytes = 0;
  state.opusMaxPacketBytes = 0;
  state.opusLastSampleRate = 0;
  state.opusLastChannels = 0;
  state.opusLastError = "none";
  state.opusDecoderStatus = "reset";
  state.opusSupport = "unknown";
  state.audioFrames = 0;
  state.audioRxFrames = 0;
  state.audioLastStreamType = -1;
  state.audioLastFormat = -1;
  state.audioLastLength = 0;
  state.audioLastPayloadBytes = 0;
  state.audioLastFrameAt = 0;
  resetStreamDiagnostics("audio");
  state.opusLoggedReceive = false;
  state.opusLoggedDecode = false;
  if (state.opusDecoder) state.opusDecoder.reset();
  if (state.audioOut) state.audioOut.clear();
}

function sendOpusSettings(opus) {
  sendTciCommand("AUDIO_OPUS_APPLICATION", opus.application);
  sendTciCommand("AUDIO_OPUS_SIGNAL", opus.signal);
  sendTciCommand("AUDIO_OPUS_BANDWIDTH", opus.bandwidth);
  sendTciCommand("AUDIO_OPUS_BITRATE", opus.bitrate);
  sendTciCommand("AUDIO_OPUS_VBR", boolText(opus.vbr));
  sendTciCommand("AUDIO_OPUS_CVBR", boolText(opus.cvbr));
  sendTciCommand("AUDIO_OPUS_COMPLEXITY", opus.complexity);
  sendTciCommand("AUDIO_OPUS_FEC", boolText(opus.fec));
  sendTciCommand("AUDIO_OPUS_DTX", boolText(opus.dtx));
  sendTciCommand("AUDIO_OPUS_PACKET_LOSS", opus.packetLoss);
  sendTciCommand("AUDIO_OPUS_FRAME_MS", opus.frameMs.toFixed(1));
}

function clearCanvasNow(canvas) {
  if (!canvas) return;
  const ctx = getCanvasContext(canvas);
  if (!ctx) return;
  ctx.clearRect(0, 0, canvas.width || 0, canvas.height || 0);
  canvas._waterfallInitialized = false;
}

function clearRfWaterfallBuffer() {
  state.rfWaterfallBuffer = null;
  state.rfWaterfallBufferInitialized = false;
  state.rfWaterfallTopRow = 0;
  state.rfWaterfallLineCount = 0;
  if (el.rfWaterfall) el.rfWaterfall._waterfallInitialized = false;
}

function clearRfStreamVisuals() {
  state.displayDecoder.clear(receiver());
  state.lastRfSpectrum = new Float32Array(0);
  invalidateRfSpectrumScale();
  resetRfRawDbmRange();
  resetRfAveragingState();
  state.lastDisplayFrame = null;
  state.lastIqRate = 0;
  state.lastDisplaySpan = 0;
  state.lastDisplayLeft = 0;
  resetStreamDiagnostics("display");
  state.rfFrames = 0;
  state.rfFps = 0;
  state.rfWaterfallScaleFps = 0;
  state.rfWaterfallFrameCounter = 0;
  resetRfAveragingState();
  clearCanvasNow(el.rfCanvas);
  clearCanvasNow(el.rfFrequencyCanvas);
  clearRfWaterfallBuffer();
  clearCanvasNow(el.rfWaterfall);
  clearCanvasNow(el.rfWaterfallOverlay);
  scheduleRender();
}

function startRf() {
  if (!canUsePermission("view_spectrum")) return;
  persistSettings();
  syncRfControlsToCSharp();
  const rx = receiver();
  const requestedMode = el.rfMode.value;
  stopRf(false);
  state.displayDecoder.clear(rx);
  state.rfActive = false;
  state.activeRfMode = requestedMode;
  state.rfWaterfallFrameCounter = 0;
  clearRfWaterfallBuffer();
  clearRfStreamVisuals();
  if (requestedMode === "Off") {
    setStream(el.codec.value !== "off" ? "Audio only" : "Stopped");
    updateRfTitle();
    return;
  }
  state.rfActive = true;
  if (requestedMode === "Display") {
    if (canUsePermission("change_display")) applyDbmRangeForActiveBandLocally(true);
    else applyDisplayDbmRangeFromServerOrLocal(DEFAULT_DISPLAY_MIN_DBM, DEFAULT_DISPLAY_MAX_DBM);
    const minDbm = state.activeDisplayMinDbm;
    const maxDbm = state.activeDisplayMaxDbm;
    sendTciCommand("DISPLAY_START", [
      rx,
      intValue(el.displayPixels, 512),
      intValue(el.displayRate, 30),
      intValue(el.displayFft, 65536),
      intValue(el.displayWindow, 2),
      intValue(el.displayDetector, 0),
      intValue(el.displayAverage, 3),
      displayTimingValue(el.displayAvgTime).toFixed(1),
      boolText(el.displayOneHz.checked),
      minDbm.toFixed(1),
      maxDbm.toFixed(1)
    ]);
    if (canUsePermission("change_display")) {
      sendTciCommand("DISPLAY_DELTA_MODE", [rx, boolText(el.displayDelta.checked)]);
      sendTciCommand("DISPLAY_BLOCK_DELTA_MODE", [rx, boolText(el.displayDelta.checked && el.displayBlockDelta.checked)]);
      sendTciCommand("DISPLAY_ACCURACY_MODE", [rx, clamp(intValue(el.displayAccuracy, 2), 0, 5)]);
      sendTciCommand("DISPLAY_ADAPTIVE_BLOCKS", [rx, boolText(el.displayAdaptive.checked)]);
      sendTciCommand("DISPLAY_KEYFRAME_INTERVAL", [rx, displayTimingValue(el.displayKeyframe)]);
      sendTciCommand("DISPLAY_QUANT_BITS", [rx, clamp(intValue(el.quantBits, 7), 6, 8)]);
    }
    setStream("Display RF");
  } else if (requestedMode === "IQ") {
    clearDisplayFrameState();
    state.lastDisplayFrame = null;
    state.lastDisplaySpan = 0;
    state.lastDisplayLeft = 0;
    if (canUsePermission("change_display")) sendTciCommand("IQ_SAMPLERATE", intValue(el.iqRate, 96000));
    sendTciCommand("IQ_START", rx);
    setStream("IQ RF");
  }
  updateRfTitle();
}

function stopRf(markInactive = true) {
  const rx = receiver();
  const mode = state.activeRfMode || el.rfMode.value;
  if (state.rfActive) {
    if (mode === "Display") sendTciCommand("DISPLAY_STOP", rx);
    else if (mode === "IQ") sendTciCommand("IQ_STOP", rx);
  }
  if (markInactive) {
    state.rfActive = false;
    state.activeRfMode = "Off";
    clearRfStreamVisuals();
    setStream(el.codec.value !== "off" ? "Audio only" : "Stopped");
    updateRfTitle();
    syncRfControlsToCSharp();
  }
}




















































function clearReceiverState() {
  state.lastIqRate = 0;
  state.lastDisplaySpan = 0;
  state.lastDisplayLeft = 0;
  state.centreHz = 0;
  state.tunedHz = 0;
  state.txFrequencyHz = 0;
  state.rx2CentreHz = 0;
  state.rx2TunedHz = 0;
  state.hasRx2DdsFrequency = false;
  state.hasRx2VfoFrequency = false;
  state.hasRx2IfOffset = false;
  state.txReceiverIndex = 0;
  state.txChannelIndex = 0;
  state.txOnVfoB = false;
  state.hasTxRouting = false;
  clearRfFilterDragOverride();
  state.rx2Enabled = false;
  state.hasDdsFrequency = false;
  state.hasVfoFrequency = false;
  state.hasIfOffset = false;
  state.serverDdsHz = 0;
  state.serverVfoHz = 0;
  state.serverVfoByChannel = [0, 0];
  state.hasServerDdsFrequency = false;
  state.hasServerVfoFrequency = false;
  state.hasServerIfOffset = false;
  state.hasServerVfoByChannel = [false, false];
  state.hasServerIfOffsetByChannel = [false, false];
  clearFrequencyDragOverride();
  state.hasTxFrequency = false;
  state.isCtunEnabled = false;
  state.hasCtunState = false;
  state.cwPitchHz = RF_CW_VISUAL_SHIFT_HZ;
  state.txActive = false;
  state.txEnabled = false;
  state.txSourceRequested = false;
  state.previousTxReceiver = -1;
  state.txInhibitedReceiver = -1;
  state.rx2AwaitingTxEnable = false;
  state.displayDuplex = false;
  state.monEnabled = false;
  state.pureSignalAutoEnabled = false;
  state.deviceName = "";
  state.radioModelMaxPowerWatts = DEFAULT_TX_POWER_MAX_WATTS;
  state.hasTxSensors = false;
  state.txSensorsMicDbm = 0;
  state.txSensorsRmsWatts = 0;
  state.txSensorsPeakWatts = 0;
  state.txSensorsSwr = 0;
  state.txSensorsLastAt = 0;
  state.txDrive = 0;
  state.hasTxDrive = false;
  state.txTuneDrive = 0;
  state.hasTxTuneDrive = false;
  state.txPowerSmoothedWatts = 0;
  state.txPowerSmoothingInitialized = false;
  state.txPowerSmoothingLastAt = 0;
  state.currentModulation = "";
  state.activeBandDbmKey = "";
  state.overlayStateKey = "";
  state.overlayStateKeyB = "";
  state.overlayModeOptionsKey = "";
  state.overlayModeOptionsKeyB = "";
  state.overlayDspOptionsKey = "";
  state.overlayDspOptionsKeyB = "";
  state.overlayStepOptionsKey = "";
  state.overlayStepOptionsKeyB = "";
  state.overlayBandOptionsKey = "";
  state.overlayBandOptionsKeyB = "";
  state.overlayAgcOptionsKey = "";
  state.overlayAgcOptionsKeyB = "";
  state.overlayAudioOptionsKey = "";
  state.overlayAudioOptionsKeyB = "";
  state.overlayFrequencyEditChannel = -1;
  state.rfOverlayStacked = false;
  state.rfOverlayStackedASide = "left";
  state.rfOverlayStackedBSide = "right";
  state.vfoByChannel = [0, 0];
  state.hasVfoByChannel = [false, false];
  state.splitEnabled = false;
  state.ritEnabled = false;
  state.xitEnabled = false;
  state.ritOffsetHz = 0;
  state.xitOffsetHz = 0;
  state.vfoLocked = false;
  state.tuneEnabled = false;
  state.twoToneEnabled = false;
  state.nbEnabled = false;
  state.nrEnabled = false;
  state.nrMode = 0;
  state.snbEnabled = false;
  state.anfEnabled = false;
  state.apfEnabled = false;
  state.binEnabled = false;
  state.agcMode = "";
  state.agcGain = 0;
  state.agcAuto = false;
  state.localControlHoldoffs = {};
  state.hasSignalDbm = false;
  state.signalDbm = -200;
  state.avgSignalDbm = -200;
  state.peakSignalDbm = -200;
  resetSmeterBarSmoothing();
  state.rfDragVfoPointerOffsetHz = 0;
  state.displayZoomSlider = 0;
  state.displayPanSlider = 0.5;
  state.activeDisplayMinDbm = DEFAULT_DISPLAY_MIN_DBM;
  state.activeDisplayMaxDbm = DEFAULT_DISPLAY_MAX_DBM;
  clearZoomCentreFrequency();
  state.ignoreDisplayZoomFrequencyUntilAt = 0;
  state.hasNoiseFloorDbm = false;
  state.noiseFloorDbm = 0;
  state.noiseFloorInvalid = false;
  state.hasFilterBand = false;
  state.rfWaterfallFrameCounter = 0;
  state.lastRfSpectrum = new Float32Array(0);
  invalidateRfSpectrumScale();
  resetRfAveragingState();
  state.lastDisplayFrame = null;
  clearRfWaterfallBuffer();
  updateRadioControlButtons();
  updateRfTitle();
  refreshFilterPresetControls();
}
;
"use strict";

function isFrequencyDragMode(mode) {
  return mode === "vfo" || mode === "dds";
}

function clearRfFilterDragOverride() {
  if (state.rfFilterDragOverrideTimer) clearTimeout(state.rfFilterDragOverrideTimer);
  state.rfFilterDragOverrideTimer = 0;
  state.rfFilterDragOverrideActive = false;
  state.rfFilterDragOverrideLowHz = 0;
  state.rfFilterDragOverrideHighHz = 0;
  state.rfFilterDragOverrideUntilAt = 0;
}

function hasActiveRfFilterDragOverride() {
  if (!state.rfFilterDragOverrideActive) return false;
  if (state.rfDragging && state.rfDragMode === "filter-edge") return true;
  if (performance.now() <= state.rfFilterDragOverrideUntilAt) return true;
  clearRfFilterDragOverride();
  return false;
}

function setRfFilterDragOverride(lowHz, highHz, holdMs = 0) {
  state.rfFilterDragOverrideActive = true;
  state.rfFilterDragOverrideLowHz = Math.round(Number(lowHz) || 0);
  state.rfFilterDragOverrideHighHz = Math.round(Number(highHz) || 0);
  state.rfFilterDragOverrideUntilAt = holdMs > 0 ? performance.now() + holdMs : 0;
  if (state.rfFilterDragOverrideTimer) clearTimeout(state.rfFilterDragOverrideTimer);
  state.rfFilterDragOverrideTimer = 0;
  if (holdMs > 0) {
    state.rfFilterDragOverrideTimer = setTimeout(() => {
      if (state.rfFilterDragOverrideActive && !state.rfDragging && performance.now() > state.rfFilterDragOverrideUntilAt) {
        clearRfFilterDragOverride();
        scheduleRender();
      }
    }, holdMs + 40);
  }
}

function tryReleaseRfFilterDragOverrideFromServer(lowHz, highHz) {
  if (!state.rfFilterDragOverrideActive || state.rfDragging) return;
  if (state.rfFilterDragOverrideLowHz !== lowHz || state.rfFilterDragOverrideHighHz !== highHz) return;
  clearRfFilterDragOverride();
}

function clearFrequencyDragOverride() {
  if (state.frequencyDragOverrideTimer) clearTimeout(state.frequencyDragOverrideTimer);
  state.frequencyDragOverrideTimer = 0;
  state.frequencyDragOverrideActive = false;
  state.frequencyDragOverrideMode = "";
  state.frequencyDragOverrideChannel = 0;
  state.frequencyDragOverrideDdsHz = 0;
  state.frequencyDragOverrideVfoHz = 0;
  state.frequencyDragOverrideIfOffsetHz = 0;
  state.frequencyDragOverrideHasIfOffset = false;
  state.frequencyDragOverrideUntilAt = 0;
}

function hasActiveFrequencyDragOverride() {
  if (!state.frequencyDragOverrideActive) return false;
  const now = performance.now();
  if (state.frequencyDragOverrideUntilAt > 0 && now > state.frequencyDragOverrideUntilAt) {
    clearFrequencyDragOverride();
    return false;
  }
  if (state.rfDragging && isFrequencyDragMode(state.rfDragMode)) return true;
  if (state.frequencyDragOverrideUntilAt > 0 && now <= state.frequencyDragOverrideUntilAt) return true;
  clearFrequencyDragOverride();
  return false;
}

function isCtunOffCwSidebandChange(previousMode, nextMode, channelIndex = channel()) {
  const previous = String(previousMode || "").trim().toUpperCase();
  const next = String(nextMode || "").trim().toUpperCase();
  const targetChannel = Number.isFinite(channelIndex) ? channelIndex : channel();
  if (targetChannel !== channel()) return false;
  if (previous === next) return false;
  if (!state.hasCtunState || state.isCtunEnabled) return false;
  if (!isCwModulationMode(previous) || !isCwModulationMode(next)) return false;
  return true;
}

function clearFrequencyDragOverrideForCwSidebandChange(previousMode, nextMode, channelIndex = channel()) {
  if (!isCtunOffCwSidebandChange(previousMode, nextMode, channelIndex)) return false;
  clearFrequencyDragOverride();
  return true;
}

function setFrequencyDragOverride(mode, channelIndex, ddsHz, vfoHz, ifOffsetHz, holdMs = 0) {
  state.frequencyDragOverrideActive = true;
  state.frequencyDragOverrideMode = mode;
  state.frequencyDragOverrideChannel = Number.isFinite(channelIndex) ? channelIndex : channel();
  state.frequencyDragOverrideDdsHz = Math.max(0, Math.round(Number(ddsHz) || 0));
  state.frequencyDragOverrideVfoHz = Math.max(0, Math.round(Number(vfoHz) || 0));
  state.frequencyDragOverrideHasIfOffset = ifOffsetHz !== null && typeof ifOffsetHz !== "undefined" && Number.isFinite(Number(ifOffsetHz));
  state.frequencyDragOverrideIfOffsetHz = state.frequencyDragOverrideHasIfOffset ? Math.round(Number(ifOffsetHz)) : 0;
  state.frequencyDragOverrideUntilAt = holdMs > 0 ? performance.now() + holdMs : 0;
  if (state.frequencyDragOverrideTimer) clearTimeout(state.frequencyDragOverrideTimer);
  state.frequencyDragOverrideTimer = 0;
  if (holdMs > 0) {
    state.frequencyDragOverrideTimer = setTimeout(() => {
      if (state.frequencyDragOverrideActive && !state.rfDragging && performance.now() > state.frequencyDragOverrideUntilAt) {
        clearFrequencyDragOverride();
        scheduleRender();
      }
    }, holdMs + 40);
  }
  if (state.frequencyDragOverrideChannel === channel()) el.frequency.value = String(state.frequencyDragOverrideVfoHz);
  scheduleRender();
}

function getServerDisplayFrequencyState(channelIndex = channel()) {
  const validChannel = Number.isFinite(channelIndex) && channelIndex >= 0 && channelIndex < state.serverVfoByChannel.length;
  let hasDds = state.hasServerDdsFrequency;
  let ddsHz = hasDds ? state.serverDdsHz : 0;
  let hasIf = validChannel && state.hasServerIfOffsetByChannel[channelIndex];
  let ifOffsetHz = hasIf ? state.serverIfOffsetByChannel[channelIndex] : 0;
  if (!hasIf && channelIndex === 0 && state.hasServerIfOffset) {
    hasIf = true;
    ifOffsetHz = state.serverIfOffsetHz;
  }
  let hasVfo = validChannel && state.hasServerVfoByChannel[channelIndex];
  let vfoHz = hasVfo ? state.serverVfoByChannel[channelIndex] : 0;
  if (!hasVfo && channelIndex === channel() && state.hasServerVfoFrequency) {
    hasVfo = true;
    vfoHz = state.serverVfoHz;
  }
  if (!hasDds && hasVfo && hasIf) {
    ddsHz = Math.max(0, Math.round(vfoHz - ifOffsetHz));
    hasDds = true;
  }
  if (!hasVfo && channelIndex === channel() && hasDds && hasIf) {
    vfoHz = Math.max(0, Math.round(ddsHz + ifOffsetHz));
    hasVfo = true;
  }
  if (state.hasCtunState && state.isCtunEnabled && hasDds && hasIf && (!hasVfo || channelIndex === channel() && !state.hasServerVfoByChannel[channelIndex])) {
    vfoHz = Math.max(0, Math.round(ddsHz + ifOffsetHz));
    hasVfo = true;
  }
  if (!hasVfo && channelIndex === channel() && hasDds) {
    vfoHz = ddsHz;
    hasVfo = true;
  }
  if (!hasDds && hasVfo) {
    ddsHz = vfoHz;
    hasDds = true;
  }
  const modulation = String(getReceiverChannelStateValue(channelIndex, "currentModulation", state.currentModulation || "")).toUpperCase();
  if (state.hasCtunState && !state.isCtunEnabled && channelIndex === channel() && !isCwModulationMode(modulation)) {
    if (hasDds) {
      vfoHz = ddsHz;
      hasVfo = true;
    } else if (hasVfo) {
      ddsHz = vfoHz;
      hasDds = true;
    }
  }
  return { ddsHz, vfoHz, ifOffsetHz, hasDds, hasVfo, hasIf };
}

function hasExplicitServerVfoForChannel(channelIndex = channel()) {
  const validChannel = Number.isFinite(channelIndex) && channelIndex >= 0 && channelIndex < state.serverVfoByChannel.length;
  if (validChannel && state.hasServerVfoByChannel[channelIndex]) return true;
  return channelIndex === channel() && state.hasServerVfoFrequency;
}

function isDdsFrequencyDragActiveForChannel(channelIndex = channel()) {
  return state.rfDragging && state.rfDragMode === "dds" && state.frequencyDragOverrideActive && state.frequencyDragOverrideMode === "dds" && state.frequencyDragOverrideChannel === channelIndex;
}

function getBestKnownVfoForDdsDrag(channelIndex, serverState) {
  if (isDdsFrequencyDragActiveForChannel(channelIndex) && hasExplicitServerVfoForChannel(channelIndex) && serverState.hasVfo) return serverState.vfoHz;
  const validChannel = Number.isFinite(channelIndex) && channelIndex >= 0 && channelIndex < state.vfoByChannel.length;
  if (validChannel && state.hasVfoByChannel[channelIndex]) return state.vfoByChannel[channelIndex];
  if (channelIndex === channel() && state.hasVfoFrequency) return state.tunedHz;
  if (channelIndex === state.frequencyDragOverrideChannel && state.frequencyDragOverrideVfoHz > 0) return state.frequencyDragOverrideVfoHz;
  if (state.rfDragging && state.rfDragMode === "dds" && channelIndex === state.frequencyDragOverrideChannel && state.rfDragStartTunedHz > 0) return state.rfDragStartTunedHz;
  if (serverState.hasVfo) return serverState.vfoHz;
  return 0;
}

function shouldAcceptServerVfoDuringDdsDrag(channelIndex = channel()) {
  return isDdsFrequencyDragActiveForChannel(channelIndex) && hasExplicitServerVfoForChannel(channelIndex);
}

function isCtunOffCwFrequencyState(channelIndex = channel()) {
  const modulation = String(getReceiverChannelStateValue(channelIndex, "currentModulation", state.currentModulation || "")).toUpperCase();
  return state.hasCtunState && !state.isCtunEnabled && isCwModulationMode(modulation);
}

function getEffectiveFrequencyState(channelIndex = channel()) {
  const serverState = getServerDisplayFrequencyState(channelIndex);
  if (!hasActiveFrequencyDragOverride()) return serverState;
  if (state.frequencyDragOverrideMode === "dds") {
    if (channelIndex !== state.frequencyDragOverrideChannel) return serverState;
    const overrideDdsHz = state.frequencyDragOverrideDdsHz;
    let ifOffsetHz = serverState.hasIf ? serverState.ifOffsetHz : state.frequencyDragOverrideIfOffsetHz;
    let hasIf = serverState.hasIf || state.frequencyDragOverrideHasIfOffset;
    let vfoHz = state.isCtunEnabled ? getBestKnownVfoForDdsDrag(channelIndex, serverState) : overrideDdsHz;
    if (isCtunOffCwFrequencyState(channelIndex) && hasIf) vfoHz = Math.max(0, Math.round(overrideDdsHz + ifOffsetHz));
    let hasVfo = vfoHz > 0;
    return {
      ddsHz: overrideDdsHz,
      vfoHz,
      ifOffsetHz,
      hasDds: true,
      hasVfo,
      hasIf
    };
  }
  if (state.frequencyDragOverrideMode === "vfo" && channelIndex === state.frequencyDragOverrideChannel) {
    return {
      ddsHz: state.frequencyDragOverrideDdsHz,
      vfoHz: state.frequencyDragOverrideVfoHz,
      ifOffsetHz: state.frequencyDragOverrideIfOffsetHz,
      hasDds: true,
      hasVfo: true,
      hasIf: state.frequencyDragOverrideHasIfOffset
    };
  }
  return serverState;
}

function syncLegacyFrequencyStateFromServer(channelIndex = channel()) {
  const frequencyState = getServerDisplayFrequencyState(channelIndex);
  if (frequencyState.hasDds) {
    state.centreHz = frequencyState.ddsHz;
    state.hasDdsFrequency = true;
  }
  if (frequencyState.hasIf) {
    state.ifOffsetHz = frequencyState.ifOffsetHz;
    state.hasIfOffset = true;
  }
  const validChannel = Number.isFinite(channelIndex) && channelIndex >= 0 && channelIndex < state.vfoByChannel.length;
  if (validChannel && frequencyState.hasVfo) {
    state.vfoByChannel[channelIndex] = frequencyState.vfoHz;
    state.hasVfoByChannel[channelIndex] = true;
  }
  if (channelIndex === channel() && frequencyState.hasVfo) {
    state.tunedHz = frequencyState.vfoHz;
    state.hasVfoFrequency = true;
    if (!hasActiveFrequencyDragOverride() || state.frequencyDragOverrideChannel !== channelIndex || shouldAcceptServerVfoDuringDdsDrag(channelIndex)) el.frequency.value = String(frequencyState.vfoHz);
  }
  tryReleaseFrequencyDragOverrideFromServer(channelIndex);
  saveReceiverState(receiver());
}

function updateDerivedReceiverState() {
  syncLegacyFrequencyStateFromServer(channel());
}

function tryReleaseFrequencyDragOverrideFromServer(channelIndex = channel()) {
  if (!state.frequencyDragOverrideActive || state.rfDragging) return;
  if (!isFrequencyDragMode(state.frequencyDragOverrideMode)) return;
  const frequencyState = getServerDisplayFrequencyState(channelIndex);
  const ddsOk = frequencyState.hasDds && Math.abs(frequencyState.ddsHz - state.frequencyDragOverrideDdsHz) <= 0;
  const vfoOk = frequencyState.hasVfo && Math.abs(frequencyState.vfoHz - state.frequencyDragOverrideVfoHz) <= 0;
  const ifOk = frequencyState.hasIf && Math.abs(frequencyState.ifOffsetHz - state.frequencyDragOverrideIfOffsetHz) <= 0;
  let settled = false;
  if (state.frequencyDragOverrideMode === "dds") settled = ddsOk;
  else settled = state.isCtunEnabled ? (ifOk || vfoOk) : (ddsOk || vfoOk);
  if (!settled) return;
  clearFrequencyDragOverride();
  syncLegacyFrequencyStateFromServer(channelIndex);
  scheduleRender();
}

function isCurrentReceiverTxTarget() {
  if (!state.hasTxRouting) return true;
  const rxIndex = receiver();
  if (rxIndex === 1) return state.txReceiverIndex === 1;
  if (rxIndex === 0) return state.txReceiverIndex === 0;
  return false;
}

function shouldUseTxDisplayOverlay() {
  return el.rfMode.value === "Display" && (state.txActive || state.txSourceRequested) && !state.displayDuplex && isCurrentReceiverTxTarget();
}

function getRxRfCenterFrequencyHz() {
  const frequencyState = getEffectiveFrequencyState(channel());
  return frequencyState.hasDds ? frequencyState.ddsHz : 0;
}

function getRxRfTunedFrequencyHz() {
  const frequencyState = getEffectiveFrequencyState(channel());
  return frequencyState.hasVfo ? frequencyState.vfoHz : 0;
}

function getRfCenterFrequencyHz() {
  if (shouldUseTxDisplayOverlay() && state.hasTxFrequency) return state.txFrequencyHz;
  return getRxRfCenterFrequencyHz();
}

function getRfDisplayDdsHz() {
  const frequencyState = getEffectiveFrequencyState(channel());
  return frequencyState.hasDds ? frequencyState.ddsHz : 0;
}

function getRfServerDisplayDdsHz() {
  const frequencyState = getServerDisplayFrequencyState(channel());
  return frequencyState.hasDds ? frequencyState.ddsHz : 0;
}

function getRfDisplayIfHz() {
  const frequencyState = getEffectiveFrequencyState(channel());
  return frequencyState.hasIf ? frequencyState.ifOffsetHz : 0;
}

function getRfServerDisplayIfHz() {
  const frequencyState = getServerDisplayFrequencyState(channel());
  return frequencyState.hasIf ? frequencyState.ifOffsetHz : 0;
}

function getRfTunedFrequencyHz() {
  if (shouldUseTxDisplayOverlay()) {
    if (state.hasTxFrequency) return state.txFrequencyHz;
    return getRfCenterFrequencyHz();
  }
  return getRxRfTunedFrequencyHz();
}

function getDisplayZoomCentreFrequencyForCommand(requestedFrequencyHz) {
  if (shouldUseTxDisplayOverlay()) {
    if (state.hasDdsFrequency) return state.centreHz;
    return getRfCenterFrequencyHz();
  }
  return requestedFrequencyHz;
}


function getSelectedDisplayFftSize() {
  return Math.max(1, intValue(el.displayFft, 4096));
}

const ZOOM_CENTRE_ZERO_BEAT_SNAP_IN_PX = 12;
const ZOOM_CENTRE_ZERO_BEAT_SNAP_OUT_PX = 28;

function shouldShowZoomCentreMarker() {
  return !shouldUseTxDisplayOverlay();
}

function clearZoomCentreZeroBeatSnap() {
  state.zoomCentreZeroBeatSnapActive = false;
  state.zoomCentreZeroBeatSnapChannel = -1;
}

function clearZoomCentreZeroBeatLock() {
  state.zoomCentreZeroBeatLocked = false;
  state.zoomCentreZeroBeatLockChannel = 0;
  clearZoomCentreZeroBeatSnap();
}

function getZoomCentreZeroBeatFrequencyHz(channelIndex) {
  if (!shouldShowZoomCentreMarker()) return 0;
  const targetChannel = Number.isFinite(channelIndex) ? Math.round(channelIndex) : channel();
  if (!shouldShowOverlayChannel(targetChannel)) return 0;
  const overlay = rfOverlay(targetChannel);
  if (!overlay || overlay.placeholder) return 0;
  const modulation = getReceiverChannelStateValue(targetChannel, "currentModulation", state.currentModulation || "");
  if (isCwModulationMode(modulation)) {
    const anchorFrequencyHz = Math.round(pickFrequencyValue(overlay.anchorFrequencyHz, overlay.markerTunedFrequencyHz, 0));
    if (anchorFrequencyHz > 0) {
      const filterRange = getDisplayFilterRange(anchorFrequencyHz, overlay.low, overlay.high, overlay.filterMode);
      if (Number.isFinite(filterRange.leftFrequencyHz) && Number.isFinite(filterRange.rightFrequencyHz)) {
        const frequencyHz = Math.round((filterRange.leftFrequencyHz + filterRange.rightFrequencyHz) / 2);
        if (frequencyHz > 0) return frequencyHz;
      }
    }
  }
  const frequencyHz = Math.round(pickFrequencyValue(overlay.markerTunedFrequencyHz, 0));
  return frequencyHz > 0 ? frequencyHz : 0;
}

function isZoomCentreZeroBeatActive() {
  if (state.zoomCentreZeroBeatSnapActive && getZoomCentreZeroBeatFrequencyHz(state.zoomCentreZeroBeatSnapChannel) > 0) return true;
  return !!(state.zoomCentreZeroBeatLocked && getZoomCentreZeroBeatFrequencyHz(state.zoomCentreZeroBeatLockChannel) > 0);
}

function getZoomCentreZeroBeatCandidates() {
  const candidates = [];
  if (!shouldShowZoomCentreMarker()) return candidates;
  for (const channelIndex of OVERLAY_CHANNELS) {
    const frequencyHz = getZoomCentreZeroBeatFrequencyHz(channelIndex);
    if (frequencyHz > 0) candidates.push({ channelIndex, frequencyHz });
  }
  return candidates;
}

function getZoomCentreZeroBeatSnapCandidate(plot, x) {
  const span = getRfFrequencySpanHz();
  const centre = getRfCenterFrequencyHz();
  if (!span || !centre) return null;
  const snapDistancePx = state.zoomCentreZeroBeatSnapActive || state.zoomCentreZeroBeatLocked ? ZOOM_CENTRE_ZERO_BEAT_SNAP_OUT_PX : ZOOM_CENTRE_ZERO_BEAT_SNAP_IN_PX;
  let selected = null;
  for (const candidate of getZoomCentreZeroBeatCandidates()) {
    const markerX = frequencyToRfBarX(candidate.frequencyHz, span, centre, plot);
    const distancePx = Math.abs(x - markerX);
    if (distancePx <= snapDistancePx && (!selected || distancePx < selected.distancePx)) {
      selected = { channelIndex: candidate.channelIndex, frequencyHz: candidate.frequencyHz, distancePx };
    }
  }
  return selected;
}

function clearZoomCentreFrequency() {
  state.hasZoomCentreFrequency = false;
  state.zoomCentreFrequencyHz = 0;
  state.zoomCentreAnchorPosition = 0.5;
  clearZoomCentreZeroBeatLock();
}

function getEffectiveZoomCentreFrequencyHz() {
  if (!shouldShowZoomCentreMarker()) return getRfCenterFrequencyHz();
  if (state.zoomCentreZeroBeatSnapActive) {
    const snapFrequencyHz = getZoomCentreZeroBeatFrequencyHz(state.zoomCentreZeroBeatSnapChannel);
    if (snapFrequencyHz > 0) return snapFrequencyHz;
  }
  if (state.zoomCentreZeroBeatLocked) {
    const lockFrequencyHz = getZoomCentreZeroBeatFrequencyHz(state.zoomCentreZeroBeatLockChannel);
    if (lockFrequencyHz > 0) return lockFrequencyHz;
  }
  if (state.hasZoomCentreFrequency && state.zoomCentreFrequencyHz > 0) return state.zoomCentreFrequencyHz;
  return getRfCenterFrequencyHz();
}

function setZoomCentreFrequency(frequencyHz) {
  if (!Number.isFinite(frequencyHz) || frequencyHz <= 0) {
    clearZoomCentreFrequency();
    scheduleRender();
    return;
  }
  state.zoomCentreFrequencyHz = Math.round(frequencyHz);
  state.hasZoomCentreFrequency = true;
  state.zoomCentreAnchorPosition = getZoomCentreAnchorPosition();
  scheduleRender();
}

function setZoomCentreFrequencyAtCentre(frequencyHz) {
  state.displayPanSlider = 0.5;
  state.zoomCentreAnchorPosition = 0.5;
  if (!Number.isFinite(frequencyHz) || frequencyHz <= 0) {
    state.hasZoomCentreFrequency = false;
    state.zoomCentreFrequencyHz = 0;
  } else {
    state.zoomCentreFrequencyHz = Math.round(frequencyHz);
    state.hasZoomCentreFrequency = true;
  }
  scheduleRender();
}

function getZoomCentreOffsetHz() {
  return getEffectiveZoomCentreFrequencyHz() - getRfCenterFrequencyHz();
}

function calculateZoomValue(slider) {
  return Math.log10(9 * clamp(slider, 0, 1) + 1);
}

function zoomSliderToWidthFraction(zoomSlider) {
  const zoom = calculateZoomValue(zoomSlider);
  return clamp(1 - (1 - 1 / 100) * zoom, 1 / 100, 1);
}

function widthFractionToZoomSlider(widthFraction) {
  const width = clamp(widthFraction, 1 / 100, 1);
  const zoom = clamp((1 - width) / (1 - 1 / 100), 0, 1);
  return clamp((Math.pow(10, zoom) - 1) / 9, 0, 1);
}

function calculateMousewheelZoomSlider(steps) {
  const step = getMousewheelZoomStep();
  const currentWidth = zoomSliderToWidthFraction(state.displayZoomSlider);
  const nextWidth = clamp(currentWidth * Math.pow(1 - step, steps), 1 / 100, 1);
  return widthFractionToZoomSlider(nextWidth);
}

function hasDisplayPanRange(frequencySpanHz, fftSize, zoomSlider) {
  if (frequencySpanHz <= 0 || fftSize <= 0) return false;
  const binWidth = frequencySpanHz / fftSize;
  const intervals = fftSize - 2;
  if (intervals <= 0 || binWidth <= 0) return false;
  const zoom = calculateZoomValue(zoomSlider);
  const width = intervals * (1 - (1 - 1 / 100) * zoom);
  return intervals - width > 0.000001;
}

function calculatePanForCentreOffset(frequencySpanHz, fftSize, zoomSlider, centreOffsetHz, anchorPosition) {
  if (frequencySpanHz <= 0 || fftSize <= 0) return 0.5;
  const binWidth = frequencySpanHz / fftSize;
  const intervals = fftSize - 2;
  if (intervals <= 0 || binWidth <= 0) return 0.5;
  const zoom = calculateZoomValue(zoomSlider);
  const width = intervals * (1 - (1 - 1 / 100) * zoom);
  const panWidth = intervals - width;
  if (panWidth <= 0) return 0.5;
  const anchor = clamp(anchorPosition, 0, 1);
  return clamp((centreOffsetHz / binWidth + intervals / 2 - anchor * width) / panWidth, 0, 1);
}

function calculatePositionForCentreOffset(frequencySpanHz, fftSize, zoomSlider, panSlider, centreOffsetHz) {
  if (frequencySpanHz <= 0 || fftSize <= 0) return 0.5;
  const binWidth = frequencySpanHz / fftSize;
  const intervals = fftSize - 2;
  if (intervals <= 0 || binWidth <= 0) return 0.5;
  const zoom = calculateZoomValue(zoomSlider);
  const width = intervals * (1 - (1 - 1 / 100) * zoom);
  if (width <= 0) return 0.5;
  const panWidth = intervals - width;
  const leftOffsetIntervals = -intervals / 2 + clamp(panSlider, 0, 1) * panWidth;
  return clamp((centreOffsetHz / binWidth - leftOffsetIntervals) / width, 0, 1);
}

function getZoomCentreAnchorPosition() {
  const span = getRfFrequencySpanHz();
  const centre = getRfCenterFrequencyHz();
  const frequencyHz = getEffectiveZoomCentreFrequencyHz();
  if (el.rfMode.value === "Display" && state.lastDisplaySpan > 0 && centre > 0) {
    return clamp((frequencyHz - (centre + getRfFrequencyBarStartOffsetHz(state.lastDisplaySpan))) / state.lastDisplaySpan, 0, 1);
  }
  return calculatePositionForCentreOffset(span, getSelectedDisplayFftSize(), state.displayZoomSlider, state.displayPanSlider, getZoomCentreOffsetHz());
}

function updateDisplayPanForZoomCentre() {
  const span = getRfFrequencySpanHz();
  const centre = getRfCenterFrequencyHz();
  if (!state.hasZoomCentreFrequency || span <= 0 || centre <= 0 || state.rfDragMode === "dds") return;
  state.displayPanSlider = calculatePanForCentreOffset(span, getSelectedDisplayFftSize(), state.displayZoomSlider, getZoomCentreOffsetHz(), state.zoomCentreAnchorPosition);
}

function updateZoomCentreAnchorPosition() {
  const span = getRfFrequencySpanHz();
  const centre = getRfCenterFrequencyHz();
  if (!state.hasZoomCentreFrequency || getEffectiveZoomCentreFrequencyHz() <= 0 || span <= 0 || centre <= 0) return;
  state.zoomCentreAnchorPosition = getZoomCentreAnchorPosition();
}

function setDisplayZoomSlider(zoomSlider) {
  const clampedZoomSlider = clamp(zoomSlider, 0, 1);
  if (Math.abs(state.displayZoomSlider - clampedZoomSlider) < 0.000001) return;
  state.displayZoomSlider = clampedZoomSlider;
  if (!shouldShowZoomCentreMarker()) state.displayPanSlider = 0.5;
  else updateDisplayPanForZoomCentre();
  scheduleRender();
}

function setDisplayPanSlider(panSlider) {
  const clampedPanSlider = clamp(panSlider, 0, 1);
  if (Math.abs(state.displayPanSlider - clampedPanSlider) < 0.000001) return;
  state.displayPanSlider = clampedPanSlider;
  if (state.hasZoomCentreFrequency && shouldShowZoomCentreMarker()) state.zoomCentreAnchorPosition = getZoomCentreAnchorPosition();
  scheduleRender();
}

function getMousewheelZoomStep() {
  const stepPercent = clamp(floatValue(el.displayMousewheelZoomStep, 5), 0.5, 25);
  if (el.displayMousewheelZoomStep) el.displayMousewheelZoomStep.value = String(stepPercent);
  return stepPercent / 100;
}

function raiseDisplayZoomChanged(steps) {
  if (!requireUiPermission("change_display")) return;
  const span = getRfFrequencySpanHz();
  const centre = getRfCenterFrequencyHz();
  if (!span || !centre) return;
  const zoomSlider = calculateMousewheelZoomSlider(steps);
  if (Math.abs(zoomSlider - state.displayZoomSlider) < 0.000001) return;
  let zoomCentreFrequencyHz;
  if (!shouldShowZoomCentreMarker()) {
    zoomCentreFrequencyHz = centre;
    if (zoomCentreFrequencyHz <= 0) return;
    state.displayZoomSlider = zoomSlider;
    state.displayPanSlider = 0.5;
  } else {
    if (!state.hasZoomCentreFrequency || state.zoomCentreFrequencyHz <= 0) {
      state.zoomCentreFrequencyHz = centre;
      state.hasZoomCentreFrequency = centre > 0;
      state.zoomCentreAnchorPosition = 0.5;
    }
    if (!hasDisplayPanRange(span, getSelectedDisplayFftSize(), state.displayZoomSlider)) {
      updateZoomCentreAnchorPosition();
    }
    zoomCentreFrequencyHz = getEffectiveZoomCentreFrequencyHz();
    state.displayZoomSlider = zoomSlider;
    updateDisplayPanForZoomCentre();
  }
  scheduleRender();
  const commandFrequencyHz = getDisplayZoomCentreFrequencyForCommand(zoomCentreFrequencyHz);
  if (commandFrequencyHz > 0 && el.rfMode.value === "Display") {
    sendCoalescedTciCommand(
      `DISPLAY_ZOOM:${receiver()}`,
      "DISPLAY_ZOOM",
      [receiver(), state.displayZoomSlider.toFixed(5).replace(/0+$/, "").replace(/\.$/, ".0"), commandFrequencyHz],
      COALESCED_DISPLAY_COMMAND_INTERVAL_MS,
      false
    );
  }
}

function isInFrequencyBar(x, y, plot, canvas) {
  const rect = canvas.getBoundingClientRect();
  if (canvas === el.rfFrequencyCanvas) return x >= plot.left && x <= plot.right && y >= 0 && y <= rect.height;
  return x >= plot.left && x <= plot.right && y >= plot.bottom && y <= rect.height;
}

function getRfSplitHandleWidth(plot, css = false) {
  const scaleWidth = plot.left > 0 ? plot.left : css ? getRfScaleLeftCssWidth() : getCanvasScaledPx(RF_SCALE_LEFT_PX);
  return Math.max(css ? 28 : getCanvasScaledPx(28), scaleWidth);
}

function isRfSpectrumPlotHidden() {
  return clamp(state.rfSpectrumSplitPercent, 0, 100) <= 0.0001;
}

function isRfWaterfallHidden() {
  return clamp(state.rfSpectrumSplitPercent, 0, 100) >= 99.9999;
}

function isInRfSplitResizeArea(x, y, plot, canvas) {
  if (canvas === el.rfWaterfallOverlay) return false;
  const rect = canvas.getBoundingClientRect();
  const inFrequencyBar = canvas === el.rfFrequencyCanvas
    ? y >= 0 && y <= rect.height
    : y >= plot.bottom && y <= rect.height;
  if (!inFrequencyBar) return false;
  const handleWidth = getRfSplitHandleWidth(plot, true);
  return x >= 0 && x <= handleWidth;
}

function applyRfSpectrumSplitLayout() {
  const percent = clamp(state.rfSpectrumSplitPercent, 0, 100);
  state.rfSpectrumSplitPercent = percent;
  const view = el.rfBody || (el.rfSlot ? el.rfSlot.closest(".view") : null);
  if (!view) return;
  view.style.setProperty("--rf-spectrum-split", `${percent.toFixed(3)}fr`);
  view.style.setProperty("--rf-waterfall-split", `${(100 - percent).toFixed(3)}fr`);
  view.style.setProperty("--rf-frequency-bar-height", `${RF_FREQUENCY_BAR_MIN_HEIGHT}px`);
  if (el.rfWaterfallOverlay) el.rfWaterfallOverlay.style.pointerEvents = isRfSpectrumPlotHidden() ? "auto" : "none";
  if (isRfSpectrumPlotHidden()) clearCanvasNow(el.rfCanvas);
  scheduleRender();
}

function setRfSpectrumSplitFromClientY(clientY) {
  const bodyRect = (el.rfBody || el.rfSlot).getBoundingClientRect();
  const top = bodyRect.top;
  const height = Math.max(1, bodyRect.height);
  const fixedBarHeight = Math.min(RF_FREQUENCY_BAR_MIN_HEIGHT, Math.max(0, height - 1));
  const usableHeight = Math.max(1, height - fixedBarHeight);
  const offsetPx = clamp(Number.isFinite(state.rfSplitResizePointerOffsetPx) ? state.rfSplitResizePointerOffsetPx : 0, 0, fixedBarHeight);
  const desiredBarTop = clientY - offsetPx;
  let percent;
  if (desiredBarTop <= top) percent = 0;
  else if (desiredBarTop >= top + usableHeight) percent = 100;
  else percent = ((desiredBarTop - top) / usableHeight) * 100;
  state.rfSpectrumSplitPercent = clamp(percent, 0, 100);
  applyRfSpectrumSplitLayout();
}

function zoomCentreFrequencyFromX(x, plot) {
  const span = getRfFrequencySpanHz();
  const centre = getRfCenterFrequencyHz();
  if (!span || !centre) return 0;
  const ratio = clamp((x - plot.left) / Math.max(1, plot.width), 0, 1);
  return Math.max(0, Math.round(centre + getRfFrequencyBarStartOffsetHz(span) + ratio * span));
}

function setLocalZoomCentreFrequency(plot, x, isFinal = false) {
  const candidate = getZoomCentreZeroBeatSnapCandidate(plot, x);
  let frequencyHz = candidate ? candidate.frequencyHz : zoomCentreFrequencyFromX(x, plot);
  if (frequencyHz <= 0) return;
  if (candidate) {
    state.zoomCentreZeroBeatSnapActive = !isFinal;
    state.zoomCentreZeroBeatSnapChannel = candidate.channelIndex;
    state.zoomCentreZeroBeatLocked = isFinal;
    state.zoomCentreZeroBeatLockChannel = candidate.channelIndex;
  } else {
    clearZoomCentreZeroBeatLock();
  }
  state.zoomCentreFrequencyHz = frequencyHz;
  state.hasZoomCentreFrequency = true;
  state.zoomCentreAnchorPosition = getZoomCentreAnchorPosition();
  scheduleRender();
}

function resetZoomCentreToDds() {
  const centre = getRfCenterFrequencyHz();
  if (centre <= 0) return;
  clearZoomCentreZeroBeatLock();
  state.zoomCentreFrequencyHz = centre;
  state.hasZoomCentreFrequency = true;
  state.zoomCentreAnchorPosition = getZoomCentreAnchorPosition();
  scheduleRender();
}

function isZoomCentreMarkerHit(x, y, plot) {
  const markerCanvas = plot.bottom === 0 ? el.rfFrequencyCanvas : el.rfCanvas;
  if (!shouldShowZoomCentreMarker() || !isInFrequencyBar(x, y, plot, markerCanvas)) return false;
  const span = getRfFrequencySpanHz();
  const centre = getRfCenterFrequencyHz();
  if (!span || !centre) return false;
  const markerFrequencyHz = getEffectiveZoomCentreFrequencyHz();
  const markerX = frequencyToRfBarX(markerFrequencyHz, span, centre, plot);
  if (markerX < plot.left) return x <= plot.left + 24;
  if (markerX > plot.right) return x >= plot.right - 24;
  return Math.abs(x - markerX) <= 20;
}

function centreZoomCentreMarker() {
  if (!requireUiPermission("change_display")) return;
  if (!requireUiPermission("change_frequency")) return;
  if (shouldUseTxDisplayOverlay()) return;
  const frequencyHz = getEffectiveZoomCentreFrequencyHz();
  if (frequencyHz <= 0) return;
  if (el.rfMode.value === "Display") {
    setPendingDisplayPan(0.5);
    setPendingDisplayRecenter(frequencyHz);
    setZoomCentreFrequencyAtCentre(frequencyHz);
  }
  queueTune(frequencyHz, true, "dds");
  if (el.rfMode.value === "Display") {
    sendCoalescedTciCommand(
      `DISPLAY_ZOOM:${receiver()}`,
      "DISPLAY_ZOOM",
      [receiver(), state.displayZoomSlider.toFixed(5).replace(/0+$/, "").replace(/\.$/, ".0"), frequencyHz],
      COALESCED_DISPLAY_COMMAND_INTERVAL_MS,
      true
    );
    sendCoalescedTciCommand(
      `DISPLAY_PAN:${receiver()}`,
      "DISPLAY_PAN",
      [receiver(), "0.5"],
      COALESCED_DISPLAY_COMMAND_INTERVAL_MS,
      true
    );
  }
}
;
"use strict";

function handleDisplayFrame(frame) {
  state.lastDisplayLeft = frame.hzLeft;
  state.lastDisplaySpan = frame.hzSpan;
  state.lastDisplayFrame = frame;
  const minDb = state.activeDisplayMinDbm;
  const maxDb = state.activeDisplayMaxDbm;
  const rfSpectrum = decodeDisplaySpectrum(frame, minDb, maxDb);
  if (rfSpectrum.length) {
    updateRfRawDbmRangeFromSpectrum(rfSpectrum);
    state.holdRfSpectrumUntilNextDisplayFrame = false;
    state.lastRfSpectrum = rfSpectrum;
    state.lastRfSpectrumScaleMinDbm = minDb;
    state.lastRfSpectrumScaleMaxDbm = maxDb;
    state.hasLastRfSpectrumScale = true;
    if (state.activeRfMode === "Display" && shouldAddRfWaterfallLine()) {
      drawRfWaterfallLine(rfSpectrum, minDb, maxDb);
    }
  }
  state.rfFrames++;
  scheduleRender(RENDER_DIRTY_RF);
}

function getRenderableRfSpectrum(minDb, maxDb) {
  if (state.activeRfMode === "Display" && state.holdRfSpectrumUntilNextDisplayFrame) return null;
  return state.lastRfSpectrum;
}

function getSelectedRfWaterfallFramesPerLine() {
  return clamp(intValue(el.rfWaterfallFramesPerLine, 2), 1, 9999);
}

function shouldAddRfWaterfallLine() {
  const framesPerLine = getSelectedRfWaterfallFramesPerLine();
  if (framesPerLine <= 1) {
    state.rfWaterfallFrameCounter = 0;
    return true;
  }
  state.rfWaterfallFrameCounter++;
  if (state.rfWaterfallFrameCounter < framesPerLine) {
    return false;
  }
  state.rfWaterfallFrameCounter = 0;
  return true;
}

function decodeDisplaySpectrum(frame, minDbm, maxDbm) {
  if (!frame || !frame.byteSamples || frame.byteSamples.length === 0) return new Float32Array(0);
  const quantizationBits = clamp(frame.quantizationBits || 8, 6, 8);
  const maxValue = (1 << quantizationBits) - 1;
  const inRangeLevels = Math.max(1, maxValue - 2);
  const span = maxDbm - minDbm;
  const bucketSpan = span / inRangeLevels;
  if (!state.displaySpectrumBuffer || state.displaySpectrumBuffer.length !== frame.byteSamples.length) {
    state.displaySpectrumBuffer = new Float32Array(frame.byteSamples.length);
  }
  const spectrum = state.displaySpectrumBuffer;
  for (let i = 0; i < frame.byteSamples.length; i++) {
    const value = frame.byteSamples[i];
    if (value === 0) spectrum[i] = minDbm - bucketSpan;
    else if (value >= maxValue) spectrum[i] = maxDbm + bucketSpan;
    else spectrum[i] = minDbm + ((value - 1) / inRangeLevels) * span;
  }
  return spectrum;
}



function handleDecodedAudio(samples, sampleRate, channels = 1) {
  if (!samples || samples.length === 0) return;
  const safeChannels = Math.max(1, channels || 1);
  if (sampleRate > 0) state.lastAudioRate = sampleRate;
  if (isAudioSpectrumVisible()) {
    state.audioRing.write(mixToMono(samples, safeChannels));
    scheduleRender(RENDER_DIRTY_AUDIO);
  } else {
    scheduleReadoutRender(false);
  }
  if (el.playAudio.checked) state.audioOut.enqueue(scaleBrowserSamples(samples, browserOutputGain()), sampleRate, safeChannels);
}

function handleOpusFrame(frame) {
  if (!state.opusDecoder || !frame.byteSamples || frame.byteSamples.length === 0) return;
  state.opusFrames++;
  state.opusLastPacketBytes = frame.byteSamples.length;
  state.opusMinPacketBytes = state.opusMinPacketBytes ? Math.min(state.opusMinPacketBytes, frame.byteSamples.length) : frame.byteSamples.length;
  state.opusMaxPacketBytes = Math.max(state.opusMaxPacketBytes, frame.byteSamples.length);
  state.opusLastSampleRate = frame.sampleRate;
  state.opusLastChannels = frame.channels;
  state.opusDecoderStatus = "packet received";
  if (!state.opusLoggedReceive) {
    log(`Opus frame received (${frame.sampleRate} Hz, ${frame.channels} ch, ${frame.byteSamples.length} bytes).`);
    state.opusLoggedReceive = true;
  }
  const samplesPerChannel = frame.channels > 0 ? Math.max(0, Math.floor(frame.length / frame.channels)) : frame.length;
  state.opusDecoder.decode(frame.byteSamples, frame.sampleRate, frame.channels, samplesPerChannel)
    .catch((error) => {
      state.opusDecoder.reportFailure(error);
    });
}


async function ensureTxMicCapture(reason = "tx") {
  if (state.receiveOnly || !state.authenticated || !canUseTxAudio() || !state.socket || state.socket.readyState !== WebSocket.OPEN) return false;
  if (state.txAudioStarting) return state.txAudioStarting;
  if (!el.useMic || !el.useMic.checked) {
    if (reason === "ptt") log("Enable Use mic in browser before starting TX.");
    return false;
  }
  const settings = getAudioSettingsLikeCSharp();
  state.txAudioSettings = settings;
  const capture = state.txAudioCapture || new BrowserTxAudioCapture();
  state.txAudioCapture = capture;
  const isCurrent = () => state.txAudioCapture === capture;
  const starting = (async () => {
    try {
      if (capture.isActive()) {
        await capture.ensureRunning();
        return isCurrent() && capture.isActive();
      }
      await capture.start(settings.sampleRate || 48000, isCurrent);
      if (!isCurrent() || !capture.isActive()) return false;
      if (reason !== "connect") resetTxAudioCounters();
      if (!state.txAudioLoggedStart) {
        log(`TX microphone capture ready (${capture.sampleRate} Hz, ${capture.mode}).`);
        state.txAudioLoggedStart = true;
      }
      return true;
    } catch (error) {
      if (!isCurrent()) return false;
      const message = error && error.name === "NotAllowedError" ? "microphone permission denied" : error && error.message ? error.message : String(error || "microphone unavailable");
      state.txAudioLastError = message;
      log(`TX microphone unavailable: ${message}`);
      stopTxAudioCapture();
      return false;
    }
  })();
  state.txAudioStarting = starting;
  updateBrowserTxControls(); // MW0LGE(ai)
  try {
    return await starting;
  } finally {
    if (state.txAudioStarting === starting) state.txAudioStarting = null;
    updateBrowserTxControls(); // MW0LGE(ai)
  }
}
;
"use strict";

function resetTxAudioCounters() {
  clearTxAudioReconfigureWait();
  state.txAudioChronoFrames = 0;
  state.txAudioFramesSent = 0;
  state.txAudioBytesSent = 0;
  state.txAudioUnderflows = 0;
  state.txAudioDroppedSamples = 0;
  state.txAudioLastError = "none";
  state.txAudioLastFormat = -1;
  state.txAudioLastSentAt = 0;
  state.txOpusLoggedEncode = false;
}

async function ensureTxAudioForPtt(request) {
  if (!requireUiPermission("tx_ptt") || !requireUiPermission("tx_audio")) return false;
  const settings = getAudioSettingsLikeCSharp();
  if (settings.codec === "off") {
    log("TX audio needs the audio codec set to pcm or opus.");
    return false;
  }
  // Without RX audio negotiation Thetis requests its default PCM stream, regardless of saved preferences.
  request.negotiatedAudio = canUsePermission("listen_rx_audio") && canUsePermission("change_rx_audio");
  if (request.negotiatedAudio && settings.codec === "opus" && (!("AudioEncoder" in window) || !("AudioData" in window))) {
    log("TX Opus encode needs WebCodecs AudioEncoder support in this browser.");
    return false;
  }
  if (!await ensureTxMicCapture("ptt") || state.txRequest !== request) return false;
  state.txAudioSettings = settings;
  if (state.txAudioCapture && !request.browserVox) state.txAudioCapture.clear(); // MW0LGE(ai) Keep the start of speech.
  resetTxAudioCounters();
  return true;
}

function stopTxAudioCapture() {
  disarmBrowserVox(); // MW0LGE(ai)
  clearTxAudioReconfigureWait();
  const capture = state.txAudioCapture;
  state.txAudioCapture = null;
  state.txAudioStarting = null;
  state.txAudioLoggedStart = false;
  state.txAudioSettings = null;
  if (capture) capture.stop();
  if (state.txOpusEncoder) state.txOpusEncoder.reset();
}

function releaseTxAudioAfterPtt() {
  if (el.useMic && el.useMic.checked && state.connected && state.socket && state.socket.readyState === WebSocket.OPEN) {
    if (state.txAudioCapture && state.txAudioCapture.isActive()) {
      state.txAudioCapture.clear();
      if (state.txOpusEncoder) state.txOpusEncoder.reset();
      return;
    }
    if (state.txAudioStarting) return;
  }
  stopTxAudioCapture();
}

function stopTxAudioForPageExit() {
  finishTxRequest(true, sendBestEffortPageExitTciCommand);
  stopTxAudioCapture();
}

function abortTxAudio(reason) {
  const message = String(reason || "TX audio stopped");
  if (state.txAudioLastError !== message) {
    state.txAudioLastError = message;
    log(message);
  }
  if (state.txRequest && state.txRequest.command === "TRX") finishTxRequest();
  stopTxAudioCapture();
  updateRadioControlButtons();
  updateRfTitle();
  scheduleRender();
}

function feedTxMicSpectrum(samples, sampleRate) {
  if (!state.txActive || !samples || samples.length === 0 || !isAudioSpectrumVisible()) return;
  if (sampleRate > 0) state.lastAudioRate = sampleRate;
  state.audioRing.write(samples);
  scheduleRender(RENDER_DIRTY_AUDIO);
}

function handleTxChronoFrame(frame) {
  if (!frame || (frame.receiver !== 0 && frame.receiver !== 1)) return;
  const request = state.txRequest;
  // The audio clock belongs to this socket, but follows the radio's current TX VFO.
  if (request && state.txSourceRequested && request.rx !== frame.receiver) {
    request.pttRx = frame.receiver;
    finishTxRequest();
  }
  const release = state.txRelease;
  if (release && release.command === "TRX") {
    if (frame.receiver !== release.rx && release.pttRx === undefined) {
      release.pttRx = frame.receiver;
      if (release.confirmed) sendTxRelease(release);
    }
    if (release.confirmed) return;
    clearTimeout(release.timer);
    release.confirmed = true;
    sendTxRelease(release);
    if (release.disconnectTimer) clearTxRelease();
    else release.timer = setTimeout(clearTxRelease, TX_RESPONSE_TIMEOUT_MS);
    return;
  }
  if (!request || !state.txSourceRequested || request.rx !== frame.receiver) return;
  if (!request.confirmed) {
    request.confirmed = true;
    armTxTimeout(request);
  }
  if (!state.txActive) return;
  if (shouldIgnoreTxChronoFrameDuringReconfigure(frame)) return;
  if (!state.txAudioCapture || !state.txAudioCapture.isActive()) {
    abortTxAudio("TX microphone capture is not active");
    return;
  }
  const settings = state.txAudioSettings || getAudioSettingsLikeCSharp();
  if (settings.codec === "off") return;
  const channels = frame.channels === 2 ? 2 : 1;
  const sampleRate = frame.sampleRate || settings.sampleRate || 48000;
  // Legacy PCM clocks count samples per channel until the client negotiates stream settings.
  const scalarSampleCount = frame.length * (!request.negotiatedAudio && frame.format === 3 ? channels : 1);
  if (scalarSampleCount <= 0) return;
  const monoSampleCount = channels > 0 ? Math.ceil(scalarSampleCount / channels) : scalarSampleCount;
  // Silence and mute still deliver samples. An empty capture queue is only zero padding.
  const hasSamples = state.txAudioCapture.hasSamples();
  const monoSamples = scaleBrowserSamples(state.txAudioCapture.readMono(monoSampleCount, sampleRate), browserMicGain());
  feedTxMicSpectrum(monoSamples, sampleRate);
  const interleaved = expandTxMonoSamples(monoSamples, channels, scalarSampleCount);
  state.txAudioChronoFrames++;
  if (hasSamples) request.hasMicSamples = true;
  if (frame.format === 10) {
    if (!state.txOpusEncoder) state.txOpusEncoder = new WebCodecsOpusEncoder();
    state.txOpusEncoder.encode(interleaved, sampleRate, channels, frame, settings.opus).catch((error) => {
      if (state.txRequest !== request) return;
      state.txAudioLastError = error && error.message ? error.message : String(error || "TX Opus encode failed");
      logDiagnostic("tx-opus-encode", `TX Opus encode failed: ${state.txAudioLastError}`);
      abortTxAudio("TX Opus encoder failed");
    });
    return;
  }
  const payload = buildTxFloatPayload(frame, interleaved, sampleRate, channels);
  state.txAudioLastFormat = 3;
  sendBinaryFrame(payload, true);
}

function expandTxMonoSamples(monoSamples, channels, scalarSampleCount) {
  const safeChannels = Math.max(1, channels || 1);
  const output = new Float32Array(Math.max(0, scalarSampleCount || 0));
  for (let index = 0; index < output.length; index++) {
    const sourceIndex = Math.floor(index / safeChannels);
    let sample = monoSamples && sourceIndex < monoSamples.length ? monoSamples[sourceIndex] : 0;
    if (!Number.isFinite(sample)) sample = 0;
    output[index] = clamp(sample, -1, 1);
  }
  return output;
}

function writeTxHeader(view, frame, format, sampleRate, channels, scalarSampleCount) {
  view.setUint32(0, Math.max(0, frame.receiver || 0), true);
  view.setUint32(4, Math.max(0, sampleRate || 48000), true);
  view.setUint32(8, format, true);
  view.setUint32(12, 0, true);
  view.setUint32(16, 0, true);
  view.setUint32(20, Math.max(0, scalarSampleCount || 0), true);
  view.setUint32(24, TX_AUDIO_STREAM_TYPE, true);
  view.setUint32(28, Math.max(1, channels || 1), true);
  if (frame.reservedBytes && frame.reservedBytes.length) new Uint8Array(view.buffer, 32, 32).set(frame.reservedBytes.subarray(0, 32));
}

function buildTxFloatPayload(frame, interleaved, sampleRate, channels) {
  const scalarSampleCount = interleaved.length;
  const buffer = new ArrayBuffer(64 + scalarSampleCount * 4);
  const view = new DataView(buffer);
  writeTxHeader(view, frame, 3, sampleRate, channels, scalarSampleCount);
  for (let index = 0; index < scalarSampleCount; index++) view.setFloat32(64 + index * 4, interleaved[index] || 0, true);
  return buffer;
}

function buildTxOpusPayload(frame, encodedBytes, sampleRate, channels, scalarSampleCountOverride = 0) {
  const payloadBytes = encodedBytes || new Uint8Array(0);
  const scalarSampleCount = scalarSampleCountOverride > 0 ? scalarSampleCountOverride : frame.length > 0 ? frame.length : 0;
  const buffer = new ArrayBuffer(64 + payloadBytes.length);
  const view = new DataView(buffer);
  writeTxHeader(view, frame, 10, sampleRate, channels, scalarSampleCount);
  new Uint8Array(buffer, 64).set(payloadBytes);
  return buffer;
}

function normalizeOpusText(value, fallback, allowed) {
  const text = String(value || fallback || "").trim().toLowerCase();
  return allowed && allowed.indexOf(text) >= 0 ? text : fallback;
}

function normalizeOpusFrameMs(frameMs) {
  const valid = [2.5, 5, 10, 20, 40, 60];
  let best = 20;
  let bestDistance = Infinity;
  for (const value of valid) {
    const distance = Math.abs(value - frameMs);
    if (distance < bestDistance) {
      best = value;
      bestDistance = distance;
    }
  }
  return best;
}
;
"use strict";

function rfOverlay(channelIndex = channel()) {
  const span = getRfFrequencySpanHz();
  if (!span) return null;
  const centerFrequencyHz = getRfCenterFrequencyHz();
  const actualTunedFrequencyHz = getOverlayChannelTunedFrequencyHz(channelIndex);
  const modulation = getReceiverChannelStateValue(channelIndex, "currentModulation", state.currentModulation || "");
  const isCwMode = isCwModulationMode(modulation);
  const displayTunedFrequencyHz = state.isCtunEnabled || isCwMode ? actualTunedFrequencyHz : centerFrequencyHz;
  const visualTunedFrequencyHz = applyCtunCwVisualShift(displayTunedFrequencyHz, channelIndex);
  const splitVfoBCwVisualShift = shouldUseSplitVfoBCwVisualShift(channelIndex);
  const markerTunedFrequencyHz = isCwMode && !state.isCtunEnabled && !splitVfoBCwVisualShift ? centerFrequencyHz : visualTunedFrequencyHz;
  const rxCenterFrequencyHz = getRxRfCenterFrequencyHz();
  const rxActualTunedFrequencyHz = getRxRfTunedFrequencyHz();
  const rxDisplayTunedFrequencyHz = state.isCtunEnabled || isCwMode ? rxActualTunedFrequencyHz : rxCenterFrequencyHz;
  const rxVisualTunedFrequencyHz = applyCtunCwVisualShift(rxDisplayTunedFrequencyHz, channel());
  const rxMarkerTunedFrequencyHz = isCwMode && !state.isCtunEnabled ? rxCenterFrequencyHz : rxVisualTunedFrequencyHz;
  const anchorToCenter = shouldAnchorRfFilterToCenterFrequency();
  const filterBand = getCurrentRfFilterBand(channelIndex);
  return {
    span,
    centerFrequencyHz,
    tunedFrequencyHz: displayTunedFrequencyHz,
    actualTunedFrequencyHz,
    markerCenterFrequencyHz: shouldUseTxDisplayOverlay() && channelIndex === 0 ? rxCenterFrequencyHz : centerFrequencyHz,
    markerTunedFrequencyHz: shouldUseTxDisplayOverlay() && channelIndex === 0 ? rxMarkerTunedFrequencyHz : markerTunedFrequencyHz,
    low: filterBand.low,
    high: filterBand.high,
    filterMode: getRfFilterDisplayMode(filterBand.low, filterBand.high, channelIndex),
    startOffsetHz: getRfStartOffsetHz(span),
    anchorFrequencyHz: anchorToCenter || (isCwMode && !state.isCtunEnabled && !splitVfoBCwVisualShift) ? centerFrequencyHz : visualTunedFrequencyHz
  };
}

function placeholderRfOverlay(channelIndex = channel()) {
  const span = state.lastDisplaySpan || state.lastIqRate || intValue(el.iqRate, 96000);
  const centre = pickFrequencyValue(getRfCenterFrequencyHz(), intValue(el.frequency, 7100000));
  const tuned = pickFrequencyValue(getOverlayChannelTunedFrequencyHz(channelIndex), centre);
  const filterBand = getCurrentRfFilterBand(channelIndex);
  return {
    span,
    centerFrequencyHz: centre,
    tunedFrequencyHz: tuned,
    actualTunedFrequencyHz: tuned,
    markerCenterFrequencyHz: centre,
    markerTunedFrequencyHz: tuned,
    low: filterBand.low,
    high: filterBand.high,
    filterMode: getRfFilterDisplayMode(filterBand.low, filterBand.high, channelIndex),
    startOffsetHz: -span / 2,
    anchorFrequencyHz: tuned,
    placeholder: true
  };
}


function isRfOverlayGeometryReady() {
  if (state.activeRfMode !== "Display") return true;
  return Number.isFinite(state.lastDisplaySpan) && state.lastDisplaySpan > 0 && Number.isFinite(state.lastDisplayLeft);
}

function getRfFrequencySpanHz() {
  if (state.activeRfMode === "Display") return state.lastDisplaySpan;
  return state.lastIqRate;
}

function getRfStartOffsetHz(span) {
  if (state.activeRfMode === "Display") return state.lastDisplayLeft;
  return -span / 2;
}

function getRfFrequencyBarStartOffsetHz(span) {
  return getRfStartOffsetHz(span);
}

function frequencyToRfBarX(frequencyHz, span, centreHz, plot) {
  const plotStartHz = centreHz + getRfFrequencyBarStartOffsetHz(span);
  return plot.left + ((frequencyHz - plotStartHz) / Math.max(1, span)) * plot.width;
}

function getCurrentRfFilterBand(channelIndex = channel()) {
  if (shouldUseTxDisplayOverlay() && channelIndex === 0) return { low: state.txFilterLow, high: state.txFilterHigh };
  if (channelIndex === channel() && hasActiveRfFilterDragOverride()) return { low: state.rfFilterDragOverrideLowHz, high: state.rfFilterDragOverrideHighHz };
  const low = getReceiverChannelStateValue(channelIndex, "filterLow", state.filterLow);
  const high = getReceiverChannelStateValue(channelIndex, "filterHigh", state.filterHigh);
  return { low, high };
}

function getRfFilterDisplayMode(low, high, channelIndex = channel()) {
  const modulation = getReceiverChannelStateValue(channelIndex, "currentModulation", state.currentModulation || "");
  if (["LSB", "DIGL"].includes(modulation)) return "lower";
  if (["USB", "DIGU"].includes(modulation)) return "upper";
  if (["AM", "DSB", "FM", "NFM", "WFM"].includes(modulation) || modulation.startsWith("SAM")) return "symmetric";
  if (low < 0 && high <= 0) return "lower";
  if (low >= 0 && high > 0) return "upper";
  if (low < 0 && high > 0) return "symmetric";
  return "raw";
}

function getDisplayFilterRange(anchorFrequencyHz, low, high, mode) {
  const lowMagnitude = Math.abs(low);
  const highMagnitude = Math.abs(high);
  const innerMagnitude = Math.min(lowMagnitude, highMagnitude);
  const outerMagnitude = Math.max(lowMagnitude, highMagnitude);
  let leftFrequencyHz;
  let rightFrequencyHz;
  if (mode === "lower") {
    leftFrequencyHz = anchorFrequencyHz - outerMagnitude;
    rightFrequencyHz = anchorFrequencyHz - innerMagnitude;
  } else if (mode === "upper") {
    leftFrequencyHz = anchorFrequencyHz + innerMagnitude;
    rightFrequencyHz = anchorFrequencyHz + outerMagnitude;
  } else if (mode === "symmetric") {
    leftFrequencyHz = anchorFrequencyHz - outerMagnitude;
    rightFrequencyHz = anchorFrequencyHz + outerMagnitude;
  } else {
    leftFrequencyHz = anchorFrequencyHz + low;
    rightFrequencyHz = anchorFrequencyHz + high;
  }
  if (rightFrequencyHz < leftFrequencyHz) {
    const temporary = leftFrequencyHz;
    leftFrequencyHz = rightFrequencyHz;
    rightFrequencyHz = temporary;
  }
  return { leftFrequencyHz, rightFrequencyHz };
}

function shouldAnchorRfFilterToCenterFrequency() {
  return shouldUseTxDisplayOverlay();
}



function getRfFilterEdgeColor(edge) {
  return edge === "left" ? "rgba(255, 214, 110, 1)" : "rgba(110, 224, 255, 1)";
}

function getRfFilterEdgeHighlight() {
  if (state.rfDragMode === "filter-edge") return state.rfFilterDragEdge;
  return state.rfFilterHoverEdge || "";
}

function getRfFilterEdgeGeometry(plot) {
  if (isRfSpectrumPlotHidden() || shouldUseTxDisplayOverlay()) return null;
  const overlay = rfOverlay(channel());
  if (!overlay || overlay.placeholder) return null;
  const span = Math.max(1, overlay.span);
  const centreHz = overlay.centerFrequencyHz || 0;
  if (!centreHz) return null;
  const tunedHz = overlay.tunedFrequencyHz || centreHz;
  const startHz = overlay.startOffsetHz ?? -span / 2;
  const plotStartHz = centreHz + startHz;
  const filterRange = getDisplayFilterRange(overlay.anchorFrequencyHz || tunedHz, overlay.low, overlay.high, overlay.filterMode);
  const leftX = plot.left + ((filterRange.leftFrequencyHz - plotStartHz) / span) * plot.width;
  const rightX = plot.left + ((filterRange.rightFrequencyHz - plotStartHz) / span) * plot.width;
  const dpr = window.devicePixelRatio || 1;
  return {
    leftX,
    rightX,
    dotY: plot.top + plot.height / 2,
    edgeThreshold: Math.max(8, Math.round(7 * dpr)),
    dotRadius: Math.max(5, Math.round(5 * dpr))
  };
}

function getRfFilterEdgeHit(x, y, plot) {
  const geometry = getRfFilterEdgeGeometry(plot);
  if (!geometry) return "";
  const threshold = geometry.edgeThreshold;
  if (x < plot.left - threshold || x > plot.right + threshold || y < plot.top || y > plot.bottom) return "";
  const leftDistance = Math.abs(x - geometry.leftX);
  const rightDistance = Math.abs(x - geometry.rightX);
  const leftVisible = geometry.leftX >= plot.left - threshold && geometry.leftX <= plot.right + threshold;
  const rightVisible = geometry.rightX >= plot.left - threshold && geometry.rightX <= plot.right + threshold;
  if (leftVisible && rightVisible && (leftDistance <= threshold || rightDistance <= threshold)) {
    return leftDistance <= rightDistance ? "left" : "right";
  }
  if (leftVisible && leftDistance <= threshold) return "left";
  if (rightVisible && rightDistance <= threshold) return "right";
  return "";
}

function getRfFilterEdgeDotHit(x, y, plot) {
  const geometry = getRfFilterEdgeGeometry(plot);
  if (!geometry) return "";
  const dotHitRadius = geometry.dotRadius + Math.max(3, Math.round(3 * (window.devicePixelRatio || 1)));
  const leftDistance = Math.hypot(x - geometry.leftX, y - geometry.dotY);
  const rightDistance = Math.hypot(x - geometry.rightX, y - geometry.dotY);
  const leftVisible = geometry.leftX >= plot.left - dotHitRadius && geometry.leftX <= plot.right + dotHitRadius;
  const rightVisible = geometry.rightX >= plot.left - dotHitRadius && geometry.rightX <= plot.right + dotHitRadius;
  if (leftVisible && rightVisible && (leftDistance <= dotHitRadius || rightDistance <= dotHitRadius)) {
    return leftDistance <= rightDistance ? "left" : "right";
  }
  if (leftVisible && leftDistance <= dotHitRadius) return "left";
  if (rightVisible && rightDistance <= dotHitRadius) return "right";
  return "";
}

function updateRfFilterEdgeFromPointer(event, isFinal) {
  if (!requireUiPermission("change_rx_filter")) return;
  const overlay = rfOverlay(channel());
  if (!overlay || overlay.placeholder || shouldUseTxDisplayOverlay()) return;
  const pointerFrequency = frequencyFromRfPointer(event, true);
  if (!pointerFrequency) return;
  const span = Math.max(1, overlay.span);
  const centreHz = overlay.centerFrequencyHz || 0;
  const tunedHz = overlay.tunedFrequencyHz || centreHz;
  if (!centreHz) return;
  const anchorFrequencyHz = overlay.anchorFrequencyHz || tunedHz;
  const startHz = overlay.startOffsetHz ?? -span / 2;
  const visibleLeftFrequencyHz = centreHz + startHz;
  const visibleRightFrequencyHz = visibleLeftFrequencyHz + span;
  const minimumWidthHz = getRfFilterMinimumWidthHz(span);
  const maximumOffsetHz = getRfFilterDragLimitHz();
  const dragBounds = getRfFilterDragBounds(anchorFrequencyHz, visibleLeftFrequencyHz, visibleRightFrequencyHz, maximumOffsetHz, overlay.filterMode);
  let band;
  if (overlay.filterMode === "symmetric") {
    const availableMagnitude = Math.max(0, Math.min(anchorFrequencyHz - dragBounds.leftFrequencyHz, dragBounds.rightFrequencyHz - anchorFrequencyHz));
    const requestedMagnitude = Math.round(Math.abs(pointerFrequency - anchorFrequencyHz));
    const minimumMagnitude = Math.min(minimumWidthHz, availableMagnitude);
    const magnitude = clamp(Math.max(minimumMagnitude, requestedMagnitude), minimumMagnitude, availableMagnitude || minimumMagnitude);
    band = { low: -magnitude, high: magnitude };
  } else {
    const filterRange = getDisplayFilterRange(anchorFrequencyHz, overlay.low, overlay.high, overlay.filterMode);
    let leftFrequencyHz = filterRange.leftFrequencyHz;
    let rightFrequencyHz = filterRange.rightFrequencyHz;
    if (state.rfFilterDragEdge === "left") leftFrequencyHz = pointerFrequency;
    else if (state.rfFilterDragEdge === "right") rightFrequencyHz = pointerFrequency;
    else return;
    const clampedEdges = clampRfFilterDisplayEdgesForDrag(leftFrequencyHz, rightFrequencyHz, dragBounds.leftFrequencyHz, dragBounds.rightFrequencyHz, minimumWidthHz, state.rfFilterDragEdge);
    band = createRfFilterBandFromDisplayEdges(anchorFrequencyHz, clampedEdges.leftFrequencyHz, clampedEdges.rightFrequencyHz, overlay.filterMode, overlay.low, overlay.high, minimumWidthHz);
  }
  if (typeof snapFilterBandToPresetWidth === "function") {
    const changedEdge = overlay.filterMode === "symmetric" ? "symmetric" : (state.rfFilterDragEdge === "left" ? "low" : "high");
    band = snapFilterBandToPresetWidth(band, changedEdge, getReceiverChannelStateValue(channel(), "currentModulation", state.currentModulation || ""));
  }
  setRfFilterDragOverride(band.low, band.high, isFinal ? RF_FILTER_DRAG_RELEASE_HOLDOFF_MS : 0);
  el.filterLow.value = String(band.low);
  el.filterHigh.value = String(band.high);
  scheduleRender();
  queueFilterBand(band.low, band.high, isFinal);
}

function getRfFilterMinimumWidthHz(span) {
  return Math.max(10, Math.round(Math.max(1, span) / 2000));
}

function getRfFilterDragLimitHz() {
  const maxHz = getAudioDisplayMaxHz(state.lastAudioRate || intValue(el.audioRate, 48000));
  return Math.max(10, Math.round(maxHz || 10000));
}

function getRfFilterDragBounds(anchorFrequencyHz, visibleLeftFrequencyHz, visibleRightFrequencyHz, maximumOffsetHz, mode) {
  const visibleLeft = Math.min(visibleLeftFrequencyHz, visibleRightFrequencyHz);
  const visibleRight = Math.max(visibleLeftFrequencyHz, visibleRightFrequencyHz);
  const safeMaximumOffsetHz = Math.max(10, Math.round(Number(maximumOffsetHz) || 10000));
  let limitLeft = anchorFrequencyHz - safeMaximumOffsetHz;
  let limitRight = anchorFrequencyHz + safeMaximumOffsetHz;
  if (mode === "lower") limitRight = anchorFrequencyHz;
  else if (mode === "upper") limitLeft = anchorFrequencyHz;
  const leftFrequencyHz = Math.max(visibleLeft, limitLeft);
  const rightFrequencyHz = Math.min(visibleRight, limitRight);
  if (rightFrequencyHz >= leftFrequencyHz) return { leftFrequencyHz, rightFrequencyHz };
  return { leftFrequencyHz: visibleLeft, rightFrequencyHz: visibleRight };
}

function clampRfFilterDisplayEdgesForDrag(leftFrequencyHz, rightFrequencyHz, visibleLeftFrequencyHz, visibleRightFrequencyHz, minimumWidthHz, draggedEdge) {
  const visibleLeft = Math.min(visibleLeftFrequencyHz, visibleRightFrequencyHz);
  const visibleRight = Math.max(visibleLeftFrequencyHz, visibleRightFrequencyHz);
  const availableWidth = Math.max(0, visibleRight - visibleLeft);
  const safeMinimumWidth = Math.min(Math.max(10, minimumWidthHz), availableWidth);
  if (draggedEdge === "left") {
    rightFrequencyHz = clamp(rightFrequencyHz, visibleLeft + safeMinimumWidth, visibleRight);
    leftFrequencyHz = clamp(leftFrequencyHz, visibleLeft, rightFrequencyHz - safeMinimumWidth);
  } else if (draggedEdge === "right") {
    leftFrequencyHz = clamp(leftFrequencyHz, visibleLeft, visibleRight - safeMinimumWidth);
    rightFrequencyHz = clamp(rightFrequencyHz, leftFrequencyHz + safeMinimumWidth, visibleRight);
  } else {
    leftFrequencyHz = clamp(leftFrequencyHz, visibleLeft, visibleRight);
    rightFrequencyHz = clamp(rightFrequencyHz, visibleLeft, visibleRight);
    if (rightFrequencyHz < leftFrequencyHz) {
      const temporary = leftFrequencyHz;
      leftFrequencyHz = rightFrequencyHz;
      rightFrequencyHz = temporary;
    }
    if (rightFrequencyHz < leftFrequencyHz + safeMinimumWidth) rightFrequencyHz = Math.min(visibleRight, leftFrequencyHz + safeMinimumWidth);
    if (rightFrequencyHz < leftFrequencyHz + safeMinimumWidth) leftFrequencyHz = Math.max(visibleLeft, rightFrequencyHz - safeMinimumWidth);
  }
  return { leftFrequencyHz, rightFrequencyHz };
}

function createRfFilterBandFromDisplayEdges(anchorFrequencyHz, leftFrequencyHz, rightFrequencyHz, mode, currentLow, currentHigh, minimumWidthHz = 10) {
  if (rightFrequencyHz < leftFrequencyHz) {
    const temporary = leftFrequencyHz;
    leftFrequencyHz = rightFrequencyHz;
    rightFrequencyHz = temporary;
  }
  minimumWidthHz = Math.max(10, Math.round(Number(minimumWidthHz) || 10));
  if (mode === "lower") {
    let outer = Math.max(0, Math.round(anchorFrequencyHz - leftFrequencyHz));
    let inner = Math.max(0, Math.round(anchorFrequencyHz - rightFrequencyHz));
    if (outer < inner + minimumWidthHz) outer = inner + minimumWidthHz;
    return { low: -outer, high: -inner };
  }
  if (mode === "upper") {
    let inner = Math.max(0, Math.round(leftFrequencyHz - anchorFrequencyHz));
    let outer = Math.max(0, Math.round(rightFrequencyHz - anchorFrequencyHz));
    if (outer < inner + minimumWidthHz) outer = inner + minimumWidthHz;
    return { low: inner, high: outer };
  }
  if (mode === "symmetric") {
    const magnitude = Math.max(minimumWidthHz, Math.round(Math.max(Math.abs(anchorFrequencyHz - leftFrequencyHz), Math.abs(rightFrequencyHz - anchorFrequencyHz))));
    return { low: -magnitude, high: magnitude };
  }
  let low = Math.round(leftFrequencyHz - anchorFrequencyHz);
  let high = Math.round(rightFrequencyHz - anchorFrequencyHz);
  if (high < low) {
    const temporary = low;
    low = high;
    high = temporary;
  }
  if (high < low + minimumWidthHz) high = low + minimumWidthHz;
  return { low, high };
}

function stopOverlayPointerEvent(event) {
  if (event && (event.type === "wheel" || event.type === "contextmenu" || event.type === "dblclick")) {
    event.preventDefault();
  }
  if (event) event.stopPropagation();
}

function getEventElement(event) {
  const target = event ? event.target : null;
  if (!target) return null;
  if (target.nodeType === 1) return target;
  return target.parentElement || null;
}

function closestEventElement(event, selector) {
  const target = getEventElement(event);
  return target && target.closest ? target.closest(selector) : null;
}

function setClickableText(node, text) {
  if (!node) return;
  const value = String(text === null || text === undefined ? "" : text);
  if (node.dataset.clickText === value && node.firstElementChild && node.firstElementChild.classList && node.firstElementChild.classList.contains("button-hit-text")) return;
  node.dataset.clickText = value;
  node.textContent = "";
  const span = document.createElement("span");
  span.className = "button-hit-text";
  span.textContent = value;
  node.appendChild(span);
}

function hardenClickableTextTargets(root = document) {
  if (!root || !root.querySelectorAll) return;
  root.querySelectorAll('button, [role="button"], [data-action], .rf-overlay-meter-label').forEach((node) => {
    if (!node || node.childNodes.length !== 1 || node.childNodes[0].nodeType !== 3) return;
    setClickableText(node, node.childNodes[0].nodeValue || "");
  });
}

function isFrequencyValue(value) {
  if (value === null || value === undefined) return false;
  return Number.isFinite(Number(value));
}

function pickFrequencyValue(...values) {
  for (const value of values) {
    if (isFrequencyValue(value)) return Math.max(0, Math.round(Number(value)));
  }
  return 0;
}

function overlayHasFrequencyValue(overlay) {
  return !!overlay && (isFrequencyValue(overlay.markerTunedFrequencyHz) || isFrequencyValue(overlay.tunedFrequencyHz) || isFrequencyValue(overlay.centerFrequencyHz));
}

function freezeRfOverlayPlacement(channelIndex) {
  const refs = getOverlayRefs(channelIndex);
  if (!refs.panel || refs.panel.hidden) return;
  state.overlayPlacementFreezeChannel = channelIndex;
}

function releaseRfOverlayPlacement(channelIndex) {
  if (state.overlayPlacementFreezeChannel !== channelIndex) return;
  state.overlayPlacementFreezeChannel = -1;
  scheduleRender();
}

function isPrimaryOverlayPointerEvent(event) {
  if (!event) return true;
  if ("button" in event && event.button !== 0) return false;
  if (event.pointerType === "mouse" && "buttons" in event && event.buttons !== 0) return false;
  return true;
}
















function formatOverlayFrequencyMhz(value) {
  const hz = Math.max(0, Math.round(value));
  const mhz = String(Math.floor(hz / 1000000)).padStart(3, "0");
  const rest = String(hz % 1000000).padStart(6, "0");
  return `${mhz}.${rest.slice(0, 3)}.${rest.slice(3)}`;
}

function setOverlayFrequencyDisplay(node, value) {
  if (!node || node.dataset.editing === "1") return;
  const text = formatOverlayFrequencyMhz(value);
  if (node.dataset.frequencyText === text) return;
  node.dataset.frequencyText = text;
  const digits = text.replace(/\D/g, "");
  const firstUsedDigit = digits.search(/[1-9]/);
  const unusedDigitLimit = firstUsedDigit < 0 ? digits.length - 1 : firstUsedDigit;
  let digitIndex = 0;
  node.innerHTML = "";
  for (const ch of text) {
    const span = document.createElement("span");
    span.textContent = ch;
    if (/\d/.test(ch)) {
      span.className = digitIndex < unusedDigitLimit ? "freq-digit unused" : "freq-digit";
      const power = digits.length - digitIndex - 1;
      span.dataset.step = String(Math.pow(10, Math.max(0, power)));
      digitIndex++;
    } else {
      span.className = "freq-separator";
    }
    node.appendChild(span);
  }
  const editZone = document.createElement("span");
  editZone.className = "freq-edit-zone";
  editZone.dataset.editZone = "1";
  editZone.setAttribute("aria-hidden", "true");
  node.appendChild(editZone);
}

function parseOverlayFrequencyInput(value) {
  let text = String(value || "").trim().toLowerCase();
  if (!text) return 0;
  text = text.replace(/\s+/g, "").replace(/,/g, "");
  let multiplier = 1;
  if (text.endsWith("mhz")) {
    multiplier = 1000000;
    text = text.slice(0, -3);
  } else if (text.endsWith("m")) {
    multiplier = 1000000;
    text = text.slice(0, -1);
  } else if (text.endsWith("khz")) {
    multiplier = 1000;
    text = text.slice(0, -3);
  } else if (text.endsWith("k")) {
    multiplier = 1000;
    text = text.slice(0, -1);
  } else if (text.endsWith("hz")) {
    text = text.slice(0, -2);
  }
  if ((text.match(/\./g) || []).length > 1) {
    const grouped = text.replace(/\./g, "");
    const groupedValue = Number.parseInt(grouped, 10);
    return Number.isFinite(groupedValue) ? Math.max(0, groupedValue) : 0;
  }
  const numeric = Number.parseFloat(text);
  if (!Number.isFinite(numeric)) return 0;
  if (multiplier === 1 && text.includes(".") && numeric < 1000) multiplier = 1000000;
  return Math.max(0, Math.round(numeric * multiplier));
}

function normalizeTuningStepHz(value) {
  const hz = Math.max(1, Math.round(Number(value) || 1));
  const found = TUNING_STEP_OPTIONS.find((item) => item.hz === hz);
  return found ? found.hz : 1;
}

function getTuningDragStepHz() {
  state.tuningDragStepHz = normalizeTuningStepHz(state.tuningDragStepHz);
  return state.tuningDragStepHz;
}

function getTuningMouseWheelStepHz() {
  state.tuningMouseWheelStepHz = normalizeTuningStepHz(state.tuningMouseWheelStepHz);
  return state.tuningMouseWheelStepHz;
}

function getTuningStepLabel(value) {
  const hz = normalizeTuningStepHz(value);
  const found = TUNING_STEP_OPTIONS.find((item) => item.hz === hz);
  return found ? found.label : "1Hz";
}

function setTuningDragStepHz(value) {
  if (!requireUiPermission("change_frequency")) return;
  state.tuningDragStepHz = normalizeTuningStepHz(value);
  state.overlayStepOptionsKey = "";
  state.overlayStepOptionsKeyB = "";
  persistSettings();
  syncRfOverlayStepOptions(0, true);
  syncRfOverlayStepOptions(1, true);
}

function setTuningMouseWheelStepHz(value) {
  if (!requireUiPermission("change_frequency")) return;
  state.tuningMouseWheelStepHz = normalizeTuningStepHz(value);
  state.overlayStepOptionsKey = "";
  state.overlayStepOptionsKeyB = "";
  persistSettings();
  syncRfOverlayStepOptions(0, true);
  syncRfOverlayStepOptions(1, true);
}

function setTuningSnapDragEnabled(enabled) {
  if (!requireUiPermission("change_frequency")) return;
  state.tuningSnapDragEnabled = !!enabled;
  state.overlayStepOptionsKey = "";
  state.overlayStepOptionsKeyB = "";
  persistSettings();
  syncRfOverlayStepOptions(0, true);
  syncRfOverlayStepOptions(1, true);
}

function setTuningSnapMouseWheelEnabled(enabled) {
  if (!requireUiPermission("change_frequency")) return;
  state.tuningSnapMouseWheelEnabled = !!enabled;
  state.overlayStepOptionsKey = "";
  state.overlayStepOptionsKeyB = "";
  persistSettings();
  syncRfOverlayStepOptions(0, true);
  syncRfOverlayStepOptions(1, true);
}

function snapFrequencyToTuningStep(frequencyHz, stepHz = 1) {
  const frequency = Math.max(0, Math.round(Number(frequencyHz) || 0));
  const step = Math.max(1, Math.round(Number(stepHz) || 1));
  return Math.max(0, Math.round(frequency / step) * step);
}

function steppedFrequencyBySteps(frequencyHz, steps) {
  const step = getTuningMouseWheelStepHz();
  const base = state.tuningSnapMouseWheelEnabled ? snapFrequencyToTuningStep(frequencyHz, step) : Math.max(0, Math.round(Number(frequencyHz) || 0));
  return Math.max(0, Math.round(base + Math.round(Number(steps) || 0) * step));
}

function steppedFrequencyByDigitSteps(frequencyHz, steps, digitStepHz) {
  const step = Math.max(1, Math.round(Number(digitStepHz) || 1));
  const base = Math.max(0, Math.round(Number(frequencyHz) || 0));
  return Math.max(0, Math.round(base + Math.round(Number(steps) || 0) * step));
}

function getOverlayWheelDigit(event) {
  let digit = closestEventElement(event, ".freq-digit");
  if (digit) return digit;
  if (!document.elementFromPoint) return null;
  const node = document.elementFromPoint(event.clientX, event.clientY);
  return node && node.closest ? node.closest(".freq-digit") : null;
}

function getPendingOverlayWheelFrequency(node, fallback) {
  const now = performance.now();
  const untilAt = Number.parseFloat(node.dataset.pendingWheelUntilAt || "0");
  const frequency = Number.parseInt(node.dataset.pendingWheelFrequencyHz || "0", 10);
  if (untilAt > now && Number.isFinite(frequency)) return Math.max(0, frequency);
  node.dataset.pendingWheelFrequencyHz = "0";
  node.dataset.pendingWheelUntilAt = "0";
  return fallback;
}

function setPendingOverlayWheelFrequency(node, frequencyHz) {
  node.dataset.pendingWheelFrequencyHz = String(Math.max(0, Math.round(Number(frequencyHz) || 0)));
  node.dataset.pendingWheelUntilAt = String(performance.now() + RF_FREQUENCY_DRAG_RELEASE_HOLDOFF_MS * 2);
}

function getOverlayFrequencyDisplayHz(node, serverFrequencyHz) {
  const serverFrequency = Math.max(0, Math.round(Number(serverFrequencyHz) || 0));
  const pendingFrequency = getPendingOverlayWheelFrequency(node, serverFrequency);
  if (pendingFrequency > 0 && Math.abs(pendingFrequency - serverFrequency) <= 0) {
    node.dataset.pendingWheelFrequencyHz = "0";
    node.dataset.pendingWheelUntilAt = "0";
    return serverFrequency;
  }
  return pendingFrequency;
}

function getPendingRfWheelTuneFrequency(channelIndex) {
  if (state.rfWheelTuneChannel !== channelIndex) return 0;
  if (performance.now() > state.rfWheelTuneUntilAt) return 0;
  return Math.max(0, Math.round(Number(state.rfWheelTuneFrequencyHz) || 0));
}

function setPendingRfWheelTuneFrequency(channelIndex, frequencyHz) {
  state.rfWheelTuneChannel = Number.isFinite(channelIndex) ? channelIndex : channel();
  state.rfWheelTuneFrequencyHz = Math.max(0, Math.round(Number(frequencyHz) || 0));
  state.rfWheelTuneUntilAt = performance.now() + RF_FREQUENCY_DRAG_RELEASE_HOLDOFF_MS;
}

function steppedFrequencyFromDrag(startFrequencyHz, deltaHz) {
  const step = getTuningDragStepHz();
  const start = Math.max(0, Math.round(Number(startFrequencyHz) || 0));
  const base = state.tuningSnapDragEnabled ? snapFrequencyToTuningStep(start, step) : start;
  const stepDelta = Math.round((Number(deltaHz) || 0) / step) * step;
  return Math.max(0, Math.round(base + stepDelta));
}

function getWheelStepCount(event) {
  let steps = Math.trunc(-event.deltaY / 120);
  if (steps === 0) steps = event.deltaY < 0 ? 1 : -1;
  return steps;
}

function isAnyOverlayPopupOpen() {
  for (const channelIndex of OVERLAY_CHANNELS) {
    const refs = getOverlayRefs(channelIndex);
    if (refs.modePopup && !refs.modePopup.hidden) return true;
    if (refs.bandPopup && !refs.bandPopup.hidden) return true;
    if (refs.agcPopup && !refs.agcPopup.hidden) return true;
    if (refs.audioPopup && !refs.audioPopup.hidden) return true;
    if (refs.dspPopup && !refs.dspPopup.hidden) return true;
    if (refs.stepPopup && !refs.stepPopup.hidden) return true;
  }
  return false;
}

function changeOverlayFrequencyDigit(event, channelIndex, steps) {
  if (!requireUiPermission("change_frequency")) {
    if (event) stopOverlayPointerEvent(event);
    return;
  }
  const refs = getOverlayRefs(channelIndex);
  if (!refs.frequency || refs.frequency.dataset.editing === "1") return;
  if (isAnyOverlayPopupOpen()) return;
  const digit = closestEventElement(event, ".freq-digit");
  if (!digit || !refs.frequency.contains(digit)) return;
  stopOverlayPointerEvent(event);
  freezeRfOverlayPlacement(channelIndex);
  const baseFrequency = pickFrequencyValue(getOverlayChannelTunedFrequencyHz(channelIndex), getRfTunedFrequencyHz(), intValue(el.frequency, 0));
  const current = getPendingOverlayWheelFrequency(refs.frequency, baseFrequency);
  const frequency = steppedFrequencyByDigitSteps(current, steps, Number.parseInt(digit.dataset.step || "1", 10));
  setPendingOverlayWheelFrequency(refs.frequency, frequency);
  setOverlayFrequencyDisplay(refs.frequency, frequency);
  sendGadgetVfoFrequency(frequency, channelIndex);
}

function shouldBeginOverlayFrequencyEdit(event) {
  if (!event) return true;
  if (closestEventElement(event, ".freq-digit")) return false;
  return true;
}

function beginOverlayFrequencyEdit(channelIndex, event) {
  if (event) stopOverlayPointerEvent(event);
  if (!requireUiPermission("change_frequency")) return;
  if (isAnyOverlayPopupOpen()) return;
  const refs = getOverlayRefs(channelIndex);
  const node = refs.frequency;
  if (!node || node.dataset.editing === "1") return;
  const current = pickFrequencyValue(getOverlayChannelTunedFrequencyHz(channelIndex), getRfTunedFrequencyHz(), intValue(el.frequency, 0));
  const text = formatOverlayFrequencyMhz(current);
  state.overlayFrequencyEditChannel = channelIndex;
  node.dataset.editing = "1";
  node.dataset.frequencyText = text;
  node.classList.add("editing");
  node.innerHTML = "";
  const input = document.createElement("input");
  input.className = "rf-overlay-frequency-input";
  input.type = "text";
  input.inputMode = "decimal";
  input.autocomplete = "off";
  input.spellcheck = false;
  input.value = text;
  input.addEventListener("keydown", (inputEvent) => {
    if (inputEvent.key === "Enter") {
      inputEvent.preventDefault();
      stopOverlayPointerEvent(inputEvent);
      finishOverlayFrequencyEdit(channelIndex, true);
    } else if (inputEvent.key === "Escape") {
      inputEvent.preventDefault();
      stopOverlayPointerEvent(inputEvent);
      finishOverlayFrequencyEdit(channelIndex, false);
    }
  });
  input.addEventListener("blur", () => finishOverlayFrequencyEdit(channelIndex, true));
  node.appendChild(input);
  input.focus();
  input.select();
}

function finishOverlayFrequencyEdit(channelIndex, commit) {
  const refs = getOverlayRefs(channelIndex);
  const node = refs.frequency;
  if (!node || node.dataset.editing !== "1") return;
  const current = pickFrequencyValue(getOverlayChannelTunedFrequencyHz(channelIndex), getRfTunedFrequencyHz(), intValue(el.frequency, 0));
  const input = node.querySelector ? node.querySelector(".rf-overlay-frequency-input") : null;
  const enteredText = input ? input.value : (node.textContent || "");
  node.classList.remove("editing");
  node.dataset.editing = "0";
  node.dataset.frequencyText = "";
  state.overlayFrequencyEditChannel = -1;
  const frequency = parseOverlayFrequencyInput(enteredText);
  if (commit && frequency > 0 && canUsePermission("change_frequency")) {
    setOverlayFrequencyDisplay(node, frequency);
    sendGadgetVfoFrequency(frequency, channelIndex);
  } else {
    setOverlayFrequencyDisplay(node, current);
  }
}

function wheelOverlayFrequency(event, channelIndex) {
  if (!requireUiPermission("change_frequency")) {
    if (event) stopOverlayPointerEvent(event);
    return;
  }
  const refs = getOverlayRefs(channelIndex);
  if (refs.frequency && refs.frequency.dataset.editing === "1") return;
  if (isAnyOverlayPopupOpen()) return;
  const digit = getOverlayWheelDigit(event);
  if (!digit || !refs.frequency || !refs.frequency.contains(digit)) return;
  stopOverlayPointerEvent(event);
  freezeRfOverlayPlacement(channelIndex);
  const baseFrequency = pickFrequencyValue(getOverlayChannelTunedFrequencyHz(channelIndex), getRfTunedFrequencyHz(), intValue(el.frequency, 0));
  const current = getPendingOverlayWheelFrequency(refs.frequency, baseFrequency);
  const frequency = steppedFrequencyByDigitSteps(current, getWheelStepCount(event), Number.parseInt(digit.dataset.step || "1", 10));
  setPendingOverlayWheelFrequency(refs.frequency, frequency);
  setOverlayFrequencyDisplay(refs.frequency, frequency);
  sendGadgetVfoFrequency(frequency, channelIndex);
}

function getVfoChannelLabel(channelIndex = channel()) {
  if (receiver() === 1) return "B";
  if (channelIndex === 0) return "A";
  if (channelIndex === 1) return "B";
  return String(channelIndex);
}

function shouldShowReceiverZeroVfoB() {
  return receiver() === 0 && state.splitEnabled && !state.rx2Enabled && state.hasVfoByChannel[1];
}

function shouldShowOverlayChannel(channelIndex) {
  if (receiver() === 1) return channelIndex === 0;
  if (channelIndex === 0) return true;
  if (channelIndex === 1) return shouldShowReceiverZeroVfoB();
  return false;
}

function getOverlayChannelTunedFrequencyHz(channelIndex) {
  const frequencyState = getEffectiveFrequencyState(channelIndex);
  if (frequencyState.hasVfo) return frequencyState.vfoHz;
  if (channelIndex >= 0 && channelIndex < state.vfoByChannel.length && state.hasVfoByChannel[channelIndex]) return state.vfoByChannel[channelIndex];
  return 0;
}

function isOverlayTxChannel(channelIndex) {
  if (state.hasTxRouting) {
    const rxIndex = receiver();
    if (rxIndex === 1) return state.txReceiverIndex === 1 && channelIndex === 0;
    if (rxIndex === 0) return state.txReceiverIndex === 0 && state.txChannelIndex === channelIndex;
    return false;
  }
  return state.splitEnabled ? channelIndex === 1 : channelIndex === 0;
}

function formatFilterWidthCompact(valueHz) {
  const absHz = Math.abs(valueHz);
  if (absHz >= 1000) return `${(absHz / 1000).toFixed(1)}K`;
  return `${absHz}Hz`;
}

function createOverlayState(text, className = "", action = "", channelIndex = 0) {
  const span = document.createElement("span");
  span.className = className ? `rf-overlay-state ${className}` : "rf-overlay-state";
  setClickableText(span, text);
  if (action) {
    span.dataset.action = action;
    span.dataset.channel = String(channelIndex);
    span.tabIndex = 0;
    span.title = action === "ctun" ? "Toggle CTUN" : action === "split" ? "Toggle Split" : action === "collapse" ? "Toggle VFO controls" : action === "band" ? "Choose band" : "";
  }
  return span;
}

function syncRfOverlayModeOptions(channelIndex, force = false) {
  const refs = getOverlayRefs(channelIndex);
  if (!refs.modePopup) return;
  const modes = Array.from(el.mode.options).map((option) => String(option.value || option.textContent || "").toUpperCase()).filter(Boolean);
  const selected = String(getReceiverChannelStateValue(channelIndex, "currentModulation", state.currentModulation || el.mode.value || "")).toUpperCase();
  const key = `${selected}|${modes.join("|")}`;
  const stateKeyName = channelIndex === 1 ? "overlayModeOptionsKeyB" : "overlayModeOptionsKey";
  if (!force && state[stateKeyName] === key && refs.modePopup.childElementCount === modes.length) return;
  state[stateKeyName] = key;
  refs.modePopup.innerHTML = "";
  for (const mode of modes) {
    const button = document.createElement("button");
    button.type = "button";
    setClickableText(button, mode);
    button.dataset.mode = mode;
    button.classList.toggle("active", mode === selected);
    button.addEventListener("pointerdown", (event) => {
      stopOverlayPointerEvent(event);
    });
    button.addEventListener("click", (event) => {
      stopOverlayPointerEvent(event);
      setModeFromOverlay(mode, channelIndex);
    });
    refs.modePopup.appendChild(button);
  }
}

function positionModePopup(channelIndex) {
  const refs = getOverlayRefs(channelIndex);
  if (!refs.panel || !refs.modePopup || !refs.modeText) return;
  const panelRect = refs.panel.getBoundingClientRect();
  const modeRect = refs.modeText.getBoundingClientRect();
  const popupWidth = refs.modePopup.offsetWidth || 150;
  let left = Math.round(modeRect.left - panelRect.left);
  const top = Math.round(modeRect.bottom - panelRect.top + 5);
  left = clamp(left, 6, Math.max(6, Math.round(panelRect.width - popupWidth - 6)));
  refs.panel.style.setProperty("--mode-popup-left", `${left}px`);
  refs.panel.style.setProperty("--mode-popup-top", `${top}px`);
}

function getNrDisplayText() {
  if (!state.nrEnabled) return "NR";
  if (state.nrMode === 3) return "NNR";
  return state.nrMode === 2 ? "NR2" : "NR";
}

function getActiveDspLabels() {
  const labels = [];
  if (state.nrEnabled) labels.push(getNrDisplayText());
  if (state.nbEnabled) labels.push(state.nbMode > 1 ? "NB2" : "NB");
  if (state.snbEnabled) labels.push("SNB");
  if (state.anfEnabled) labels.push("ANF");
  if (state.binEnabled) labels.push("BIN");
  return labels;
}

function getAgcDisplayText(channelIndex = channel()) {
  const mode = String(getReceiverChannelStateValue(channelIndex, "agcMode", state.agcMode || "OFF")).trim().toUpperCase();
  if (!mode || mode === "OFF" || mode === "FIXD" || mode === "FIXED") return "AGC OFF";
  if (mode === "LONG") return "AGC LONG";
  if (mode === "SLOW") return "AGC SLOW";
  if (mode === "MED" || mode === "NORMAL") return "AGC MED";
  if (mode === "FAST") return "AGC FAST";
  if (mode === "CUST" || mode === "CUSTOM") return "AGC CUST";
  return `AGC ${mode}`;
}

function isAgcActive(channelIndex = channel()) {
  return getAgcDisplayText(channelIndex) !== "AGC OFF";
}

function normalizeAgcModeName(mode) {
  const text = String(mode || "").trim().toUpperCase();
  if (!text || text === "OFF" || text === "FIXD" || text === "FIXED") return "OFF";
  if (text === "MED" || text === "MEDIUM" || text === "NORMAL") return "NORMAL";
  if (text === "CUST") return "CUSTOM";
  return text;
}

function getAgcPopupItems() {
  return [
    { label: "OFF", value: "off", key: "OFF" },
    { label: "LONG", value: "long", key: "LONG" },
    { label: "SLOW", value: "slow", key: "SLOW" },
    { label: "MED", value: "normal", key: "NORMAL" },
    { label: "FAST", value: "fast", key: "FAST" },
    { label: "CUSTOM", value: "custom", key: "CUSTOM" }
  ];
}

function isAgcItemActive(item, channelIndex = channel()) {
  return normalizeAgcModeName(getReceiverChannelStateValue(channelIndex, "agcMode", state.agcMode)) === item.key;
}

function updateRfOverlayAgcButton(channelIndex) {
  const refs = getOverlayRefs(channelIndex);
  if (!refs.agcButton) return;
  setClickableText(refs.agcButton, "AGC");
  refs.agcButton.title = getAgcDisplayText(channelIndex);
  refs.agcButton.classList.toggle("active", refs.agcPopup && !refs.agcPopup.hidden);
}

function syncRfOverlayAgcOptions(channelIndex, force = false) {
  const refs = getOverlayRefs(channelIndex);
  if (!refs.agcPopup) return;
  const items = getAgcPopupItems();
  const selected = normalizeAgcModeName(getReceiverChannelStateValue(channelIndex, "agcMode", state.agcMode));
  const agcAuto = !!getReceiverChannelStateValue(channelIndex, "agcAuto", state.agcAuto);
  const agcGain = getReceiverChannelStateValue(channelIndex, "agcGain", state.agcGain);
  const key = `${selected}|${items.map((item) => `${item.label}:${selected === item.key ? 1 : 0}`).join("|")}`;
  const stateKeyName = channelIndex === 1 ? "overlayAgcOptionsKeyB" : "overlayAgcOptionsKey";
  if (!force && state[stateKeyName] === key && refs.agcPopup.childElementCount > 0) {
    const slider = refs.agcPopup.querySelector(".rf-overlay-agc-gain-slider");
    const gainValue = refs.agcPopup.querySelector(".rf-overlay-agc-gain-value");
    const autoCheck = refs.agcPopup.querySelector(".rf-overlay-agc-auto-row input");
    if (slider) {
      slider.value = String(agcGain);
      updateRangeSliderVisual(slider);
    }
    if (gainValue) gainValue.textContent = String(agcGain);
    if (autoCheck) autoCheck.checked = agcAuto;
    return;
  }
  state[stateKeyName] = key;
  refs.agcPopup.innerHTML = "";

  const controls = document.createElement("div");
  controls.className = "rf-overlay-agc-controls";

  const gainRow = document.createElement("div");
  gainRow.className = "rf-overlay-agc-gain-row";
  const gainLabel = document.createElement("span");
  gainLabel.textContent = "Gain";
  const gainValue = document.createElement("span");
  gainValue.className = "rf-overlay-agc-gain-value";
  gainValue.textContent = String(agcGain);
  gainRow.appendChild(gainLabel);
  gainRow.appendChild(gainValue);

  const slider = document.createElement("input");
  slider.type = "range";
  slider.className = "rf-overlay-agc-gain-slider";
  slider.setAttribute("aria-label", "AGC gain");
  slider.title = "AGC gain";
  slider.min = "-20";
  slider.max = "120";
  slider.step = "1";
  slider.value = String(agcGain);
  bindRangeSliderVisual(slider);
  slider.addEventListener("pointerdown", (event) => {
    stopOverlayPointerEvent(event);
    disableAgcAutoFromManualGain(channelIndex);
  });
  slider.addEventListener("input", (event) => {
    stopOverlayPointerEvent(event);
    disableAgcAutoFromManualGain(channelIndex);
    setAgcGainFromOverlay(slider.value, channelIndex, false);
    gainValue.textContent = String(state.agcGain);
    updateRangeSliderVisual(slider);
  });
  slider.addEventListener("change", (event) => {
    stopOverlayPointerEvent(event);
    disableAgcAutoFromManualGain(channelIndex);
    setAgcGainFromOverlay(slider.value, channelIndex, true);
    gainValue.textContent = String(state.agcGain);
    updateRangeSliderVisual(slider);
  });

  const autoRow = document.createElement("label");
  autoRow.className = "rf-overlay-agc-auto-row";
  const autoCheck = document.createElement("input");
  autoCheck.type = "checkbox";
  autoCheck.checked = agcAuto;
  autoCheck.addEventListener("pointerdown", (event) => {
    stopOverlayPointerEvent(event);
  });
  autoCheck.addEventListener("change", (event) => {
    stopOverlayPointerEvent(event);
    setAgcAutoFromOverlay(autoCheck.checked, channelIndex);
  });
  const autoText = document.createElement("span");
  autoText.textContent = "Auto";
  autoRow.appendChild(autoCheck);
  autoRow.appendChild(autoText);

  controls.appendChild(gainRow);
  controls.appendChild(slider);
  controls.appendChild(autoRow);
  refs.agcPopup.appendChild(controls);

  for (const item of items) {
    const button = document.createElement("button");
    button.type = "button";
    setClickableText(button, item.label);
    button.classList.toggle("active", selected === item.key);
    button.addEventListener("pointerdown", (event) => {
      stopOverlayPointerEvent(event);
    });
    button.addEventListener("click", (event) => {
      stopOverlayPointerEvent(event);
      setAgcModeFromOverlay(item, channelIndex);
    });
    refs.agcPopup.appendChild(button);
  }
}

function positionAgcPopup(channelIndex) {
  const refs = getOverlayRefs(channelIndex);
  if (!refs.panel || !refs.agcPopup || !refs.agcButton) return;
  const panelRect = refs.panel.getBoundingClientRect();
  const buttonRect = refs.agcButton.getBoundingClientRect();
  const popupWidth = refs.agcPopup.offsetWidth || 150;
  let left = Math.round(buttonRect.left - panelRect.left);
  const top = Math.round(buttonRect.bottom - panelRect.top + 5);
  left = clamp(left, 6, Math.max(6, Math.round(panelRect.width - popupWidth - 6)));
  refs.panel.style.setProperty("--agc-popup-left", `${left}px`);
  refs.panel.style.setProperty("--agc-popup-top", `${top}px`);
}

function getOverlayAudioChannel(channelIndex) {
  if (receiver() === 1) return 0;
  return channelIndex === 1 ? 1 : 0;
}

function updateRfOverlayAudioButton(channelIndex) {
  const refs = getOverlayRefs(channelIndex);
  if (!refs.audioButton) return;
  const rx = receiver();
  const muted = !!state.rxMute[rx];
  const iconName = muted ? "speaker-mute-32.png" : "speaker-32.png";
  refs.audioButton.title = muted ? "Audio muted" : "Audio";
  refs.audioButton.classList.toggle("active", refs.audioPopup && !refs.audioPopup.hidden);
  if (refs.audioFallback) refs.audioFallback.textContent = muted ? "Mut" : "Vol";
  if (!refs.audioIcon) return;
  if (refs.audioIcon.dataset.iconName === iconName) return;
  const wasLoaded = refs.audioButton.classList.contains("image-loaded");
  const hasImageMode = refs.audioButton.dataset.imageMode === "1" || wasLoaded;
  refs.audioIcon.dataset.iconName = iconName;
  refs.audioButton.classList.toggle("image-loading", hasImageMode);
  if (!hasImageMode) {
    refs.audioIcon.classList.remove("loaded");
    refs.audioButton.classList.remove("image-loaded");
    refs.audioButton.classList.remove("image-loading");
    refs.audioButton.dataset.imageMode = "0";
    refs.audioIcon.removeAttribute("src");
  }
  refs.audioIcon.onload = () => {
    if (refs.audioIcon.dataset.iconName !== iconName) return;
    refs.audioIcon.classList.add("loaded");
    refs.audioButton.classList.add("image-loaded");
    refs.audioButton.classList.remove("image-loading");
    refs.audioButton.dataset.imageMode = "1";
  };
  refs.audioIcon.onerror = () => {
    if (refs.audioIcon.dataset.iconName !== iconName) return;
    refs.audioIcon.classList.remove("loaded");
    refs.audioButton.classList.remove("image-loaded");
    refs.audioButton.classList.remove("image-loading");
    refs.audioButton.dataset.imageMode = "0";
    refs.audioIcon.removeAttribute("src");
  };
  refs.audioIcon.src = iconName;
}

function setAudioMuteFromOverlay(enabled, channelIndex = 0) {
  const rx = receiver();
  state.rxMute[rx] = !!enabled;
  setReceiverChannelAudioMute(rx, state.rxMute[rx]);
  sendTciCommand("RX_MUTE", [rx, boolText(state.rxMute[rx])]);
  syncRfOverlayAudioOptions(channelIndex, true);
  updateRfOverlayAudioButton(channelIndex);
  scheduleRender();
}

function setAudioAfFromOverlay(value, channelIndex = 0, immediate = false) {
  const rx = receiver();
  const chan = getOverlayAudioChannel(channelIndex);
  const af = clamp(Number.parseInt(value, 10), 0, 100);
  if (!Number.isFinite(af)) return;
  state.rxAf[rx][chan] = af;
  updateReceiverChannelState(rx, chan, (channelState) => {
    channelState.af = af;
  });
  setLocalControlHoldoff(`rx_volume_${rx}_${chan}`, af, immediate ? 1200 : 900);
  const db = audioPercentToDb(af);
  sendCoalescedTciCommand(`rx_volume_${rx}_${chan}`, "RX_VOLUME", [rx, chan, db.toFixed(2)], COALESCED_FAST_COMMAND_INTERVAL_MS, immediate);
  scheduleRender();
}

function setAudioBalanceFromOverlay(value, channelIndex = 0, immediate = false) {
  const rx = receiver();
  const chan = getOverlayAudioChannel(channelIndex);
  const balance = clamp(Number.parseInt(value, 10), -40, 40);
  if (!Number.isFinite(balance)) return;
  state.rxBalance[rx][chan] = balance;
  updateReceiverChannelState(rx, chan, (channelState) => {
    channelState.balance = balance;
  });
  setLocalControlHoldoff(`rx_balance_${rx}_${chan}`, balance, immediate ? 1200 : 900);
  sendCoalescedTciCommand(`rx_balance_${rx}_${chan}`, "RX_BALANCE", [rx, chan, (-balance).toFixed(2)], COALESCED_FAST_COMMAND_INTERVAL_MS, immediate);
  scheduleRender();
}

function setSqlEnableFromOverlay(enabled, channelIndex = 0) {
  const rx = receiver();
  state.sqlEnabled[rx] = !!enabled;
  setReceiverChannelSqlState(rx, "sqlEnabled", state.sqlEnabled[rx]);
  sendTciCommand("SQL_ENABLE", [rx, boolText(state.sqlEnabled[rx])]);
  syncRfOverlayAudioOptions(channelIndex, true);
  scheduleRender();
}

function setSqlLevelFromOverlay(value, channelIndex = 0, immediate = false) {
  const rx = receiver();
  const level = clamp(Number.parseInt(value, 10), -160, 0);
  if (!Number.isFinite(level)) return;
  state.sqlLevel[rx] = level;
  setReceiverChannelSqlState(rx, "sqlLevel", level);
  setLocalControlHoldoff(`sql_level_${rx}`, level, immediate ? 1200 : 900);
  sendCoalescedTciCommand(`sql_level_${rx}`, "SQL_LEVEL", [rx, level], COALESCED_FAST_COMMAND_INTERVAL_MS, immediate);
  scheduleRender();
}

function getSqlSliderPercent(dbm) {
  const value = Number(dbm);
  if (!Number.isFinite(value)) return 0;
  return clamp(((value + 160) * 100) / 160, 0, 100);
}

function getSqlSignalDbm(channelIndex = 0) {
  if (state.txActive || !state.hasSignalDbm) return -160;
  return clamp(state.signalDbm, -160, 0);
}

function applySqlSliderVisual(slider, channelIndex = 0) {
  if (!slider || slider.dataset.audioRole !== "sql") return;
  const sqlLevel = clamp(Number.parseInt(slider.value, 10), -160, 0);
  const signalDbm = getSqlSignalDbm(channelIndex);
  const sqlPct = clamp(getSqlSliderPercent(sqlLevel), 0, 100);
  const signalPct = clamp(getSqlSliderPercent(signalDbm), 0, 100);
  const green = "rgba(65, 210, 84, 0.92)";
  const red = "rgba(232, 58, 52, 0.94)";
  const dark = "rgba(92, 96, 102, 0.92)";
  const signalStop = signalPct >= 99.75 ? 100 : signalPct;
  let background;
  if (signalStop <= 0.05) {
    background = `linear-gradient(90deg, ${dark} 0%, ${dark} 100%)`;
  } else if (signalStop > sqlPct) {
    background = `linear-gradient(90deg, ${green} 0%, ${green} ${sqlPct.toFixed(2)}%, ${red} ${sqlPct.toFixed(2)}%, ${red} ${signalStop.toFixed(2)}%, ${dark} ${signalStop.toFixed(2)}%, ${dark} 100%)`;
  } else {
    background = `linear-gradient(90deg, ${green} 0%, ${green} ${signalStop.toFixed(2)}%, ${dark} ${signalStop.toFixed(2)}%, ${dark} 100%)`;
  }
  slider.style.setProperty("--sql-slider-background", background);
  slider.title = `Signal ${signalDbm.toFixed(1)} dBm, SQL ${sqlLevel} dBm`;
}

function appendOverlayAudioSlider(controls, role, labelText, valueText, min, max, value, inputHandler, changeHandler, dblClickHandler, channelIndex = 0) {
  const row = document.createElement("div");
  row.className = "rf-overlay-audio-row";
  const label = document.createElement("span");
  label.textContent = labelText;
  const valueNode = document.createElement("span");
  valueNode.className = "rf-overlay-audio-value";
  valueNode.textContent = valueText(value);
  row.appendChild(label);
  row.appendChild(valueNode);

  const slider = document.createElement("input");
  slider.type = "range";
  slider.min = String(min);
  slider.max = String(max);
  slider.step = "1";
  slider.value = String(value);
  slider.setAttribute("aria-label", labelText);
  slider.title = labelText;
  slider.dataset.audioRole = role;
  slider.dataset.channelIndex = String(channelIndex);
  if (role === "sql") {
    slider.classList.add("rf-overlay-sql-slider");
    applySqlSliderVisual(slider, channelIndex);
  } else {
    bindRangeSliderVisual(slider);
  }
  slider.addEventListener("pointerdown", (event) => {
    stopOverlayPointerEvent(event);
  });
  slider.addEventListener("input", (event) => {
    stopOverlayPointerEvent(event);
    inputHandler(slider.value);
    valueNode.textContent = valueText(Number.parseInt(slider.value, 10));
    if (role === "sql") applySqlSliderVisual(slider, channelIndex);
  });
  slider.addEventListener("change", (event) => {
    stopOverlayPointerEvent(event);
    changeHandler(slider.value);
    valueNode.textContent = valueText(Number.parseInt(slider.value, 10));
    if (role === "sql") applySqlSliderVisual(slider, channelIndex);
  });
  if (dblClickHandler) {
    slider.addEventListener("dblclick", (event) => {
      stopOverlayPointerEvent(event);
      const nextValue = dblClickHandler();
      slider.value = String(nextValue);
      valueNode.textContent = valueText(nextValue);
    });
  }
  controls.appendChild(row);
  controls.appendChild(slider);
}

function updateOverlayAudioSlider(parent, role, value, valueText, channelIndex = 0) {
  const slider = parent.querySelector(`input[data-audio-role="${role}"]`);
  if (slider) slider.value = String(value);
  if (slider) {
    const valueNode = slider.previousElementSibling ? slider.previousElementSibling.querySelector(".rf-overlay-audio-value") : null;
    if (valueNode) valueNode.textContent = valueText(value);
    if (role === "sql") applySqlSliderVisual(slider, channelIndex);
    else updateRangeSliderVisual(slider);
  }
}

function syncRfOverlayAudioOptions(channelIndex, force = false) {
  const refs = getOverlayRefs(channelIndex);
  if (!refs.audioPopup) return;
  refs.audioPopup.dataset.channelIndex = String(channelIndex);
  const rx = receiver();
  const chan = getOverlayAudioChannel(channelIndex);
  const af = state.rxAf[rx][chan];
  const balance = state.rxBalance[rx][chan];
  const muted = !!state.rxMute[rx];
  const sqlEnabled = !!state.sqlEnabled[rx];
  const sqlLevel = state.sqlLevel[rx];
  const key = `${muted ? 1 : 0}|${sqlEnabled ? 1 : 0}`;
  const stateKeyName = channelIndex === 1 ? "overlayAudioOptionsKeyB" : "overlayAudioOptionsKey";
  if (!force && state[stateKeyName] === key && refs.audioPopup.childElementCount > 0) {
    updateOverlayAudioSlider(refs.audioPopup, "af", af, (value) => `${value}%`, channelIndex);
    updateOverlayAudioSlider(refs.audioPopup, "balance", balance, (value) => value === 0 ? "0" : value > 0 ? `+${value}` : String(value), channelIndex);
    updateOverlayAudioSlider(refs.audioPopup, "sql", sqlLevel, (value) => `${value}`, channelIndex);
    const muteCheckbox = refs.audioPopup.querySelector('input[data-audio-role="mute"]');
    const sqlCheckbox = refs.audioPopup.querySelector('input[data-audio-role="sqlEnable"]');
    if (muteCheckbox) muteCheckbox.checked = muted;
    if (sqlCheckbox) sqlCheckbox.checked = sqlEnabled;
    return;
  }
  state[stateKeyName] = key;
  refs.audioPopup.innerHTML = "";

  const controls = document.createElement("div");
  controls.className = "rf-overlay-audio-controls";

  const muteRow = document.createElement("label");
  muteRow.className = "rf-overlay-audio-check-row";
  const muteCheckbox = document.createElement("input");
  muteCheckbox.type = "checkbox";
  muteCheckbox.checked = muted;
  muteCheckbox.dataset.audioRole = "mute";
  const muteText = document.createElement("span");
  muteText.textContent = "Mute";
  muteRow.addEventListener("pointerdown", (event) => {
    stopOverlayPointerEvent(event);
  });
  muteCheckbox.addEventListener("change", (event) => {
    stopOverlayPointerEvent(event);
    setAudioMuteFromOverlay(muteCheckbox.checked, channelIndex);
  });
  muteRow.appendChild(muteCheckbox);
  muteRow.appendChild(muteText);
  controls.appendChild(muteRow);

  appendOverlayAudioSlider(controls, "af", "RX AF", (value) => `${value}%`, 0, 100, af, (value) => setAudioAfFromOverlay(value, channelIndex, false), (value) => setAudioAfFromOverlay(value, channelIndex, true), null, channelIndex);
  appendOverlayAudioSlider(controls, "balance", "Balance", (value) => value === 0 ? "0" : value > 0 ? `+${value}` : String(value), -40, 40, balance, (value) => setAudioBalanceFromOverlay(value, channelIndex, false), (value) => setAudioBalanceFromOverlay(value, channelIndex, true), () => {
    setAudioBalanceFromOverlay(0, channelIndex, true);
    return 0;
  }, channelIndex);

  const divider = document.createElement("div");
  divider.className = "rf-overlay-audio-divider";
  controls.appendChild(divider);

  const sqlRow = document.createElement("label");
  sqlRow.className = "rf-overlay-audio-check-row";
  const sqlCheckbox = document.createElement("input");
  sqlCheckbox.type = "checkbox";
  sqlCheckbox.checked = sqlEnabled;
  sqlCheckbox.dataset.audioRole = "sqlEnable";
  const sqlText = document.createElement("span");
  sqlText.textContent = "SQL";
  sqlRow.addEventListener("pointerdown", (event) => {
    stopOverlayPointerEvent(event);
  });
  sqlCheckbox.addEventListener("change", (event) => {
    stopOverlayPointerEvent(event);
    setSqlEnableFromOverlay(sqlCheckbox.checked, channelIndex);
  });
  sqlRow.appendChild(sqlCheckbox);
  sqlRow.appendChild(sqlText);
  controls.appendChild(sqlRow);

  appendOverlayAudioSlider(controls, "sql", "Squelch", (value) => `${value}`, -160, 0, sqlLevel, (value) => setSqlLevelFromOverlay(value, channelIndex, false), (value) => setSqlLevelFromOverlay(value, channelIndex, true), null, channelIndex);
  refs.audioPopup.appendChild(controls);
}

function positionAudioPopup(channelIndex) {
  const refs = getOverlayRefs(channelIndex);
  if (!refs.panel || !refs.audioPopup || !refs.audioButton) return;
  const panelRect = refs.panel.getBoundingClientRect();
  const buttonRect = refs.audioButton.getBoundingClientRect();
  const popupWidth = refs.audioPopup.offsetWidth || 190;
  let left = Math.round(buttonRect.left - panelRect.left);
  const top = Math.round(buttonRect.bottom - panelRect.top + 5);
  left = clamp(left, 6, Math.max(6, Math.round(panelRect.width - popupWidth - 6)));
  refs.panel.style.setProperty("--audio-popup-left", `${left}px`);
  refs.panel.style.setProperty("--audio-popup-top", `${top}px`);
}

function appendOverlayMutedItem(parent, text, active) {
  const span = document.createElement("span");
  span.className = active ? "rf-overlay-muted-item active" : "rf-overlay-muted-item";
  span.textContent = text;
  parent.appendChild(span);
}

function renderRfOverlayMutedRow(parent, channelIndex = channel()) {
  parent.innerHTML = "";
  appendOverlayMutedItem(parent, getAgcDisplayText(channelIndex), isAgcActive(channelIndex));
  const nbText = state.nbEnabled ? (state.nbMode > 1 ? "NB2" : "NB") : "NB";
  appendOverlayMutedItem(parent, getNrDisplayText(), state.nrEnabled);
  appendOverlayMutedItem(parent, nbText, state.nbEnabled);
  appendOverlayMutedItem(parent, "SNB", state.snbEnabled);
  appendOverlayMutedItem(parent, "ANF", state.anfEnabled);
  appendOverlayMutedItem(parent, "BIN", state.binEnabled);
}

function syncRfOverlayDspStates(channelIndex) {
  const refs = getOverlayRefs(channelIndex);
  if (!refs.dspStates) return;
  const labels = getActiveDspLabels();
  refs.dspStates.innerHTML = "";
  for (const label of labels) {
    const span = document.createElement("span");
    span.className = "rf-overlay-dsp-state active";
    span.textContent = label;
    refs.dspStates.appendChild(span);
  }
}

function getDspPopupItems() {
  return [
    { label: "NR", type: "nr", value: 1 },
    { label: "NR2", type: "nr", value: 2 },
    { label: "NNR", type: "nr", value: 3, title: "NR3 - Neural noise reduction" },
    { label: "NB", type: "nb", value: 1 },
    { label: "NB2", type: "nb", value: 2 },
    { label: "SNB", type: "toggle", key: "snbEnabled", command: "RX_SNB_ENABLE" },
    { label: "ANF", type: "toggle", key: "anfEnabled", command: "RX_ANF_ENABLE" },
    { label: "BIN", type: "toggle", key: "binEnabled", command: "RX_BIN_ENABLE" }
  ];
}

function isDspItemActive(item) {
  if (item.type === "nr") return state.nrEnabled && state.nrMode === item.value;
  if (item.type === "nb") return state.nbEnabled && state.nbMode === item.value;
  return !!state[item.key];
}

function syncRfOverlayDspOptions(channelIndex, force = false) {
  const refs = getOverlayRefs(channelIndex);
  if (!refs.dspPopup) return;
  const items = getDspPopupItems();
  const key = items.map((item) => `${item.label}:${isDspItemActive(item) ? 1 : 0}`).join("|");
  const stateKeyName = channelIndex === 1 ? "overlayDspOptionsKeyB" : "overlayDspOptionsKey";
  if (!force && state[stateKeyName] === key && refs.dspPopup.childElementCount === items.length) return;
  state[stateKeyName] = key;
  refs.dspPopup.innerHTML = "";
  for (const item of items) {
    const button = document.createElement("button");
    button.type = "button";
    setClickableText(button, item.label);
    if (item.title) button.title = item.title;
    button.classList.toggle("active", isDspItemActive(item));
    button.addEventListener("pointerdown", (event) => {
      stopOverlayPointerEvent(event);
    });
    button.addEventListener("click", (event) => {
      stopOverlayPointerEvent(event);
      activateOverlayDspItem(item, channelIndex);
    });
    refs.dspPopup.appendChild(button);
  }
}

function positionDspPopup(channelIndex) {
  const refs = getOverlayRefs(channelIndex);
  if (!refs.panel || !refs.dspPopup || !refs.dspButton) return;
  const panelRect = refs.panel.getBoundingClientRect();
  const buttonRect = refs.dspButton.getBoundingClientRect();
  const popupWidth = refs.dspPopup.offsetWidth || 150;
  let left = Math.round(buttonRect.left - panelRect.left);
  const top = Math.round(buttonRect.bottom - panelRect.top + 5);
  left = clamp(left, 6, Math.max(6, Math.round(panelRect.width - popupWidth - 6)));
  refs.panel.style.setProperty("--dsp-popup-left", `${left}px`);
  refs.panel.style.setProperty("--dsp-popup-top", `${top}px`);
}

function setModeFromOverlay(mode, channelIndex = 0) {
  const normalized = String(mode || "").trim().toUpperCase();
  if (!normalized) return;
  const previousMode = getReceiverChannelStateValue(channelIndex, "currentModulation", state.currentModulation || "");
  const sidebandChanged = clearFrequencyDragOverrideForCwSidebandChange(previousMode, normalized, channelIndex);
  el.mode.value = normalized;
  state.currentModulation = normalized;
  updateReceiverChannelState(receiver(), channelIndex, (channelState) => {
    channelState.currentModulation = normalized;
  });
  saveReceiverState(receiver());
  syncRfOverlayModeOptions(channelIndex, true);
  const refs = getOverlayRefs(channelIndex);
  refs.modePopup.hidden = true;
  refs.modeText.classList.remove("active");
  if (state.connected) {
    setMode();
    requestCwSidebandFrequencyRefresh(sidebandChanged, channelIndex);
  }
  scheduleRender();
}

function syncRfOverlayStepOptions(channelIndex, force = false) {
  const refs = getOverlayRefs(channelIndex);
  if (!refs.stepPopup) return;
  const dragStepHz = getTuningDragStepHz();
  const mouseWheelStepHz = getTuningMouseWheelStepHz();
  const snapDrag = !!state.tuningSnapDragEnabled;
  const snapMouseWheel = !!state.tuningSnapMouseWheelEnabled;
  const key = `${dragStepHz}|${mouseWheelStepHz}|${snapDrag ? 1 : 0}|${snapMouseWheel ? 1 : 0}`;
  const stateKeyName = channelIndex === 1 ? "overlayStepOptionsKeyB" : "overlayStepOptionsKey";
  if (!force && state[stateKeyName] === key && refs.stepPopup.childElementCount === 2) return;
  state[stateKeyName] = key;
  refs.stepPopup.innerHTML = "";

  const addStepRow = (labelText, value, changeHandler, snapChecked, snapChangeHandler) => {
    const group = document.createElement("div");
    group.className = "rf-overlay-step-control-group";
    const snapLabel = document.createElement("label");
    snapLabel.className = "rf-overlay-step-snap-control";
    const snapCheckbox = document.createElement("input");
    snapCheckbox.type = "checkbox";
    snapCheckbox.checked = snapChecked;
    const snapText = document.createElement("span");
    snapText.textContent = "Snap";
    const row = document.createElement("div");
    row.className = "rf-overlay-step-control-row";
    const text = document.createElement("span");
    text.textContent = labelText;
    const select = document.createElement("select");
    select.value = String(value);
    for (const item of TUNING_STEP_OPTIONS) {
      const option = document.createElement("option");
      option.value = String(item.hz);
      option.textContent = item.label;
      select.appendChild(option);
    }
    select.value = String(value);
    group.addEventListener("pointerdown", (event) => {
      stopOverlayPointerEvent(event);
    });
    select.addEventListener("change", (event) => {
      stopOverlayPointerEvent(event);
      changeHandler(select.value);
    });
    snapCheckbox.addEventListener("change", (event) => {
      stopOverlayPointerEvent(event);
      snapChangeHandler(snapCheckbox.checked);
    });
    snapLabel.appendChild(snapCheckbox);
    snapLabel.appendChild(snapText);
    row.appendChild(text);
    row.appendChild(select);
    group.appendChild(snapLabel);
    group.appendChild(row);
    refs.stepPopup.appendChild(group);
  };

  addStepRow("Drag Step", dragStepHz, setTuningDragStepHz, snapDrag, setTuningSnapDragEnabled);
  addStepRow("Mouse Wheel Step", mouseWheelStepHz, setTuningMouseWheelStepHz, snapMouseWheel, setTuningSnapMouseWheelEnabled);

  if (refs.stepButton) {
    const snapParts = [];
    if (snapDrag) snapParts.push("drag");
    if (snapMouseWheel) snapParts.push("mouse wheel");
    refs.stepButton.title = `Drag step ${getTuningStepLabel(dragStepHz)}, mouse wheel step ${getTuningStepLabel(mouseWheelStepHz)}${snapParts.length ? ` with snap ${snapParts.join(" and ")}` : ""}`;
  }
}

function positionStepPopup(channelIndex) {
  const refs = getOverlayRefs(channelIndex);
  if (!refs.panel || !refs.stepPopup || !refs.stepButton) return;
  const panelRect = refs.panel.getBoundingClientRect();
  const buttonRect = refs.stepButton.getBoundingClientRect();
  const popupWidth = refs.stepPopup.offsetWidth || 250;
  let left = Math.round(buttonRect.left - panelRect.left);
  const top = Math.round(buttonRect.bottom - panelRect.top + 5);
  left = clamp(left, 6, Math.max(6, Math.round(panelRect.width - popupWidth - 6)));
  refs.panel.style.setProperty("--step-popup-left", `${left}px`);
  refs.panel.style.setProperty("--step-popup-top", `${top}px`);
}


function setAgcModeFromOverlay(item, channelIndex = 0) {
  if (!item) return;
  const rx = receiver();
  state.agcMode = String(item.value || "").toUpperCase();
  updateReceiverChannelState(rx, channelIndex, (channelState) => {
    channelState.agcMode = state.agcMode;
  });
  saveReceiverState(rx);
  sendTciCommand("AGC_MODE", [rx, item.value]);
  syncRfOverlayAgcOptions(channelIndex, true);
  updateRfOverlayAgcButton(channelIndex);
  const refs = getOverlayRefs(channelIndex);
  if (refs.agcPopup) refs.agcPopup.hidden = true;
  if (refs.agcButton) refs.agcButton.classList.remove("active");
  scheduleRender();
}

function setAgcGainFromOverlay(value, channelIndex = 0, immediate = false) {
  const gain = clamp(Number.parseInt(value, 10), -20, 120);
  if (!Number.isFinite(gain)) return;
  const rx = receiver();
  state.agcGain = gain;
  updateReceiverChannelState(rx, channelIndex, (channelState) => {
    channelState.agcGain = gain;
  });
  saveReceiverState(rx);
  setLocalControlHoldoff(`agc_gain_${rx}`, gain, immediate ? 1200 : 900);
  sendCoalescedTciCommand(`agc_gain_${rx}`, "AGC_GAIN", [rx, gain], COALESCED_FAST_COMMAND_INTERVAL_MS, immediate);
  scheduleRender();
}

function setAgcAutoFromOverlay(enabled, channelIndex = 0, refreshOverlay = true) {
  const rx = receiver();
  state.agcAuto = !!enabled;
  updateReceiverChannelState(rx, channelIndex, (channelState) => {
    channelState.agcAuto = state.agcAuto;
  });
  saveReceiverState(rx);
  sendTciCommand("AGC_AUTO_EX", [rx, boolText(state.agcAuto)]);
  if (refreshOverlay) syncRfOverlayAgcOptions(channelIndex, true);
  scheduleRender();
}

function disableAgcAutoFromManualGain(channelIndex = 0) {
  const enabled = !!getReceiverChannelStateValue(channelIndex, "agcAuto", state.agcAuto);
  if (!enabled) return;
  setAgcAutoFromOverlay(false, channelIndex, false);
  const refs = getOverlayRefs(channelIndex);
  if (!refs.agcPopup) return;
  const autoCheck = refs.agcPopup.querySelector(".rf-overlay-agc-auto-row input");
  if (autoCheck) autoCheck.checked = false;
}

function toggleAgcPopup(channelIndex, event) {
  if (event) stopOverlayPointerEvent(event);
  const refs = getOverlayRefs(channelIndex);
  syncRfOverlayAgcOptions(channelIndex, true);
  const show = refs.agcPopup.hidden;
  hideAllOverlayPopups();
  refs.agcPopup.hidden = !show;
  refs.agcButton.classList.toggle("active", show);
  if (show) afterOverlayPopupShown(positionAgcPopup, channelIndex);
}

function toggleAudioPopup(channelIndex, event) {
  if (event) stopOverlayPointerEvent(event);
  const refs = getOverlayRefs(channelIndex);
  syncRfOverlayAudioOptions(channelIndex, true);
  const show = refs.audioPopup.hidden;
  hideAllOverlayPopups();
  refs.audioPopup.hidden = !show;
  refs.audioButton.classList.toggle("active", show);
  if (show) afterOverlayPopupShown(positionAudioPopup, channelIndex);
}

function activateOverlayDspItem(item, channelIndex = 0) {
  const rx = receiver();
  if (item.type === "nr") {
    if (![1, 2, 3].includes(item.value)) return;
    const active = state.nrEnabled && state.nrMode === item.value;
    if (active) sendTciCommand("RX_NR_ENABLE_EX", [rx, false, 0]);
    else sendTciCommand("RX_NR_ENABLE_EX", [rx, true, item.value]);
  } else if (item.type === "nb") {
    const active = state.nbEnabled && state.nbMode === item.value;
    if (active) sendTciCommand("RX_NB_ENABLE_EX", [rx, false, 0]);
    else sendTciCommand("RX_NB_ENABLE_EX", [rx, true, item.value]);
  } else if (item.type === "toggle") {
    const nextState = !state[item.key];
    sendTciCommand(item.command, [rx, boolText(nextState)]);
  }
  syncRfOverlayDspOptions(channelIndex, true);
}

function toggleDspPopup(channelIndex, event) {
  if (event) stopOverlayPointerEvent(event);
  const refs = getOverlayRefs(channelIndex);
  syncRfOverlayDspOptions(channelIndex, true);
  const show = refs.dspPopup.hidden;
  hideAllOverlayPopups();
  refs.dspPopup.hidden = !show;
  refs.dspButton.classList.toggle("active", show);
  if (show) afterOverlayPopupShown(positionDspPopup, channelIndex);
}

function toggleSMeterDisplayMode(event) {
  if (event) stopOverlayPointerEvent(event);
  state.sMeterDisplayMode = state.sMeterDisplayMode === "dbm" ? "sunit" : "dbm";
  persistSettings();
  scheduleRender();
}

function isAboveS9ReferenceFrequency(channelIndex) {
  const frequencyHz = getOverlayBandFrequencyHz(channelIndex);
  return Number.isFinite(frequencyHz) && frequencyHz >= 30000000;
}

function getSMeterUnits(dbm, aboveS9Frequency) {
  if (!Number.isFinite(dbm)) return 0;
  return aboveS9Frequency ? 9 + ((dbm + 93) / 6) : 9 + ((dbm + 73) / 6);
}

function getSMeterFromDbm(dbm, aboveS9Frequency) {
  if (!Number.isFinite(dbm)) return { s: 0, over9Dbm: 0 };
  if (aboveS9Frequency) {
    if (dbm <= -144) return { s: 0, over9Dbm: 0 };
    if (dbm <= -138) return { s: 1, over9Dbm: 0 };
    if (dbm <= -132) return { s: 2, over9Dbm: 0 };
    if (dbm <= -126) return { s: 3, over9Dbm: 0 };
    if (dbm <= -120) return { s: 4, over9Dbm: 0 };
    if (dbm <= -114) return { s: 5, over9Dbm: 0 };
    if (dbm <= -108) return { s: 6, over9Dbm: 0 };
    if (dbm <= -102) return { s: 7, over9Dbm: 0 };
    if (dbm <= -96) return { s: 8, over9Dbm: 0 };
    if (dbm <= -90) return { s: 9, over9Dbm: 0 };
    const over9Dbm = clamp(Math.round(dbm + 93), 0, SMETER_OVER9_FULL_SCALE_DB);
    return { s: 9, over9Dbm };
  }
  if (dbm <= -124) return { s: 0, over9Dbm: 0 };
  if (dbm <= -118) return { s: 1, over9Dbm: 0 };
  if (dbm <= -112) return { s: 2, over9Dbm: 0 };
  if (dbm <= -106) return { s: 3, over9Dbm: 0 };
  if (dbm <= -100) return { s: 4, over9Dbm: 0 };
  if (dbm <= -94) return { s: 5, over9Dbm: 0 };
  if (dbm <= -88) return { s: 6, over9Dbm: 0 };
  if (dbm <= -82) return { s: 7, over9Dbm: 0 };
  if (dbm <= -76) return { s: 8, over9Dbm: 0 };
  if (dbm <= -70) return { s: 9, over9Dbm: 0 };
  const over9Dbm = clamp(Math.round(dbm + 73), 0, SMETER_OVER9_FULL_SCALE_DB);
  return { s: 9, over9Dbm };
}

function dbmToSUnit(dbm, channelIndex = 0) {
  const s9Percent = 54;
  const overPercent = 100 - s9Percent;
  if (!Number.isFinite(dbm)) return { text: "S0", percent: 0, redLeft: s9Percent, redWidth: 0, hold: 0 };
  const aboveS9Frequency = isAboveS9ReferenceFrequency(channelIndex);
  const sMeter = getSMeterFromDbm(dbm, aboveS9Frequency);
  const sUnits = getSMeterUnits(dbm, aboveS9Frequency);
  const s9Dbm = aboveS9Frequency ? -93 : -73;
  const percent = clamp((clamp(sUnits, 0, 9) / 9) * s9Percent, 0, s9Percent);
  if (dbm <= s9Dbm) return { text: `S${sMeter.s}`, percent, redLeft: s9Percent, redWidth: 0, hold: percent };
  const over = Math.max(0, dbm - s9Dbm);
  const redWidth = clamp((over / SMETER_OVER9_FULL_SCALE_DB) * overPercent, 0, overPercent);
  const text = sMeter.over9Dbm > 0 ? `S9+${sMeter.over9Dbm}` : "S9";
  return { text, percent: s9Percent, redLeft: s9Percent, redWidth, hold: clamp(s9Percent + redWidth, 0, 100) };
}

function getOverlayCollapsedStateName(channelIndex) {
  return getVfoChannelLabel(channelIndex) === "B" ? "overlayCollapsedB" : "overlayCollapsedA";
}

function isOverlayCollapsed(channelIndex) {
  return !!state[getOverlayCollapsedStateName(channelIndex)];
}

function refreshOverlayPanelPlacement() {
  OVERLAY_CHANNELS.forEach((channelIndex) => {
    const refs = getOverlayRefs(channelIndex);
    if (!refs.panel) return;
    refs.panel.style.left = "";
    refs.panel.style.top = "";
    refs.panel.style.removeProperty("--anchor-x");
  });
  state.overlayPlacementFreezeChannel = -1;
  state.rfOverlayStacked = false;
}

function setOverlayCollapsed(channelIndex, collapsed) {
  state[getOverlayCollapsedStateName(channelIndex)] = !!collapsed;
  hideAllOverlayPopups();
  refreshOverlayPanelPlacement();
  persistSettings();
  scheduleRender();
}

function toggleOverlayCollapsed(channelIndex, event) {
  if (event) stopOverlayPointerEvent(event);
  setOverlayCollapsed(channelIndex, !isOverlayCollapsed(channelIndex));
}

function renderRfOverlayStates(channelIndex, bandFrequencyHz = null) {
  const refs = getOverlayRefs(channelIndex);
  const items = [];
  const band = getBandForFrequency(bandFrequencyHz || getOverlayBandFrequencyHz(channelIndex));
  if (band) items.push({ text: band.displayLabel, className: "yellow band-button clickable", action: "band" });
  else items.push({ text: "GEN", className: "disabled band-button clickable", action: "band" });
  items.push({ text: "CTUN", className: state.isCtunEnabled ? "purple ctun clickable" : "disabled ctun clickable", action: "ctun" });
  items.push({ text: "TX", className: isOverlayTxChannel(channelIndex) ? "red tx-indicator active" : "tx-indicator dim" });
  items.push({ text: getVfoChannelLabel(channelIndex), className: "blue vfo-channel clickable", action: "collapse" });
  const key = items.map((item) => `${item.text}:${item.className}:${item.action || ""}`).join("|");
  const keyName = channelIndex === 1 ? "overlayStateKeyB" : "overlayStateKey";
  if (state[keyName] === key && refs.stateRow.childElementCount === items.length) return;
  state[keyName] = key;
  refs.stateRow.innerHTML = "";
  for (const item of items) refs.stateRow.appendChild(createOverlayState(item.text, item.className, item.action || "", channelIndex));
}

function updateRfOverlaySplitButton(channelIndex) {
  const refs = getOverlayRefs(channelIndex);
  if (!refs.splitButton) return;
  setClickableText(refs.splitButton, "SPLT");
  const splitAvailable = receiver() === 0;
  refs.splitButton.disabled = !canToggleSplit();
  refs.splitButton.classList.toggle('active', splitAvailable && !!state.splitEnabled);
}

function updateRfOverlayPanel(overlay, channelIndex = 0) {
  const refs = getOverlayRefs(channelIndex);
  if (!refs.panel) return;
  const show = overlay && isRfOverlayGeometryReady() && state.rfActive && state.activeRfMode !== "Off" && shouldShowOverlayChannel(channelIndex) && overlayHasFrequencyValue(overlay);
  if (!show) {
    if (state.overlayPlacementFreezeChannel === channelIndex) state.overlayPlacementFreezeChannel = -1;
    refs.panel.hidden = true;
    if (refs.modePopup) refs.modePopup.hidden = true;
    if (refs.modeText) refs.modeText.classList.remove("active");
    hideOverlayPopupsForChannel(channelIndex);
    return;
  }
  const tunedHz = pickFrequencyValue(getOverlayChannelTunedFrequencyHz(channelIndex), overlay.actualTunedFrequencyHz, overlay.markerTunedFrequencyHz, overlay.tunedFrequencyHz, overlay.centerFrequencyHz, 0);
  refs.panel.hidden = false;
  renderRfOverlayStates(channelIndex, tunedHz);
  const collapsed = isOverlayCollapsed(channelIndex);
  refs.panel.classList.toggle("collapsed", collapsed);
  if (collapsed) {
    if (refs.modePopup) refs.modePopup.hidden = true;
    if (refs.modeText) refs.modeText.classList.remove("active");
    hideOverlayPopupsForChannel(channelIndex);
    return;
  }
  syncRfOverlayModeOptions(channelIndex);
  syncRfOverlayBandOptions(channelIndex, false, tunedHz);
  const modeText = String(getReceiverChannelStateValue(channelIndex, "currentModulation", state.currentModulation || "-")).toUpperCase();
  const displayTunedHz = getOverlayFrequencyDisplayHz(refs.frequency, tunedHz);
  setOverlayFrequencyDisplay(refs.frequency, displayTunedHz);
  setClickableText(refs.modeText, modeText);
  const overlayFilterBand = getCurrentRfFilterBand(channelIndex);
  refs.bandwidth.textContent = formatFilterWidthCompact(Math.abs(overlayFilterBand.high - overlayFilterBand.low));
  renderRfOverlayMutedRow(refs.mutedRow, channelIndex);
  const meterDisabled = receiver() === 0 && channelIndex === 1;
  refs.meter.classList.toggle("disabled", meterDisabled);
  refs.smeter.classList.toggle("disabled", meterDisabled);
  refs.smeter.tabIndex = meterDisabled ? -1 : 0;
  if (refs.scaleRow) refs.scaleRow.classList.toggle("disabled", meterDisabled);
  const signalDbm = !meterDisabled && state.hasSignalDbm ? getActiveSmeterSignalDbm() : -200;
  const hasSignalDbm = !meterDisabled && state.hasSignalDbm && Number.isFinite(signalDbm);
  const barSignalDbm = hasSignalDbm ? getSmoothedSmeterBarDbm(signalDbm, channelIndex) : -200;
  if (meterDisabled || !hasSignalDbm) resetSmeterBarSmoothing(channelIndex);
  const barMeter = dbmToSUnit(clampMeterNeedleDbm(barSignalDbm), channelIndex);
  const textMeter = dbmToSUnit(signalDbm, channelIndex);
  refs.meter.style.setProperty("--meter-green", `${barMeter.percent.toFixed(1)}%`);
  refs.meter.style.setProperty("--meter-red-left", `${barMeter.redLeft.toFixed(1)}%`);
  refs.meter.style.setProperty("--meter-red", `${barMeter.redWidth.toFixed(1)}%`);
  refs.meter.style.setProperty("--meter-hold", `${barMeter.hold.toFixed(1)}%`);
  refs.smeter.classList.toggle("dbm-mode", hasSignalDbm && state.sMeterDisplayMode === "dbm");
  setClickableText(refs.smeter, meterDisabled ? "n/a" : state.sMeterDisplayMode === "dbm" ? formatMeterDbm(signalDbm) : textMeter.text);
  refs.smeter.title = meterDisabled ? "S-meter unavailable" : "Click to toggle S-meter / dBm";
  updateRfOverlaySplitButton(channelIndex);
  updateRfOverlayAgcButton(channelIndex);
  syncRfOverlayAgcOptions(channelIndex);
  updateRfOverlayAudioButton(channelIndex);
  syncRfOverlayAudioOptions(channelIndex);
  syncRfOverlayDspStates(channelIndex);
  syncRfOverlayDspOptions(channelIndex);
  positionOpenOverlayPopups(channelIndex);
}

function getRfOverlayPanelPlacement(overlay, channelIndex, side = "left") {
  const refs = getOverlayRefs(channelIndex);
  if (!refs.panel || refs.panel.hidden || !overlay) return null;
  const spectrumHidden = isRfSpectrumPlotHidden();
  const plot = spectrumHidden ? getCssWaterfallOverlayPlotBounds() : getCssRfSpectrumPlotBoundsInBody();
  const span = Math.max(1, overlay.span || getRfFrequencySpanHz() || 1);
  const centreHz = pickFrequencyValue(overlay.centerFrequencyHz, getRfCenterFrequencyHz(), 0);
  const tunedHz = pickFrequencyValue(getOverlayChannelTunedFrequencyHz(channelIndex), overlay.actualTunedFrequencyHz, overlay.markerTunedFrequencyHz, overlay.tunedFrequencyHz, overlay.centerFrequencyHz, 0);
  const startHz = overlay.startOffsetHz ?? (-span / 2);
  const plotStartHz = centreHz + startHz;
  const vfoX = plot.left + ((tunedHz - plotStartHz) / span) * plot.width;
  const panelWidth = refs.panel.offsetWidth || 296;
  const panelHeight = refs.panel.offsetHeight || 98;
  const minLeft = Math.round(plot.left + 4);
  const maxLeft = Math.round(plot.right - panelWidth - 4);
  let left = side === "right" ? Math.round(vfoX) : Math.round(vfoX - panelWidth);
  left = clamp(left, minLeft, Math.max(minLeft, maxLeft));
  const minTop = Math.round(plot.top + 20);
  const maxTop = Math.max(minTop, Math.round(plot.bottom - panelHeight - 4));
  const top = clamp(minTop, minTop, maxTop);
  return { left, top, width: panelWidth, height: panelHeight, right: left + panelWidth, bottom: top + panelHeight, vfoX, side };
}

function applyRfOverlayPanelPlacement(channelIndex, placement) {
  const refs = getOverlayRefs(channelIndex);
  if (!refs.panel || !placement) return;
  const placementFrozen = state.overlayPlacementFreezeChannel === channelIndex;
  if (placementFrozen && refs.panel.style.left && refs.panel.style.top) return;
  refs.panel.style.left = `${placement.left}px`;
  refs.panel.style.top = `${placement.top}px`;
  const anchorX = clamp(Math.round(placement.vfoX - placement.left), 14, Math.max(14, placement.width - 14));
  refs.panel.style.setProperty("--anchor-x", `${anchorX}px`);
  positionOpenOverlayPopups(channelIndex);
}

function rectanglesOverlap(a, b) {
  if (!a || !b) return false;
  return !(a.right <= b.left || b.right <= a.left || a.bottom <= b.top || b.bottom <= a.top);
}

function shiftPlacementDown(placement, minimumTop) {
  if (!placement) return placement;
  const plot = isRfSpectrumPlotHidden() ? getCssWaterfallOverlayPlotBounds() : getCssRfSpectrumPlotBoundsInBody();
  const maxTop = Math.round(plot.bottom - placement.height - 4);
  const shiftedTop = clamp(Math.round(minimumTop), Math.round(plot.top + 4), maxTop);
  return {
    left: placement.left,
    top: shiftedTop,
    width: placement.width,
    height: placement.height,
    right: placement.right,
    bottom: shiftedTop + placement.height,
    vfoX: placement.vfoX,
    side: placement.side
  };
}

function layoutRfOverlayPanels(overlayA, overlayB) {
  const refsA = getOverlayRefs(0);
  const refsB = getOverlayRefs(1);
  const hiddenA = refsA.panel.hidden || !overlayA;
  const hiddenB = refsB.panel.hidden || !overlayB;
  if (hiddenA && hiddenB) {
    state.rfOverlayStacked = false;
    return;
  }

  if (receiver() !== 0) {
    state.rfOverlayStacked = false;
    if (!hiddenA) applyRfOverlayPanelPlacement(0, getRfOverlayPanelPlacement(overlayA, 0, "left"));
    return;
  }

  if (!hiddenA && hiddenB) {
    state.rfOverlayStacked = false;
    applyRfOverlayPanelPlacement(0, getRfOverlayPanelPlacement(overlayA, 0, "left"));
    return;
  }

  if (hiddenA && !hiddenB) {
    state.rfOverlayStacked = false;
    applyRfOverlayPanelPlacement(1, getRfOverlayPanelPlacement(overlayB, 1, "right"));
    return;
  }

  const probeA = getRfOverlayPanelPlacement(overlayA, 0, "left");
  const probeB = getRfOverlayPanelPlacement(overlayB, 1, "left");
  const aIsRightOfB = probeA.vfoX > probeB.vfoX;
  let finalA = getRfOverlayPanelPlacement(overlayA, 0, aIsRightOfB ? "right" : "left");
  let finalB = getRfOverlayPanelPlacement(overlayB, 1, aIsRightOfB ? "left" : "right");
  let stacked = false;

  if (rectanglesOverlap(finalA, finalB)) {
    const alternateA = getRfOverlayPanelPlacement(overlayA, 0, aIsRightOfB ? "left" : "right");
    const alternateB = getRfOverlayPanelPlacement(overlayB, 1, aIsRightOfB ? "right" : "left");

    if (!rectanglesOverlap(alternateA, finalB)) {
      finalA = alternateA;
    } else if (!rectanglesOverlap(finalA, alternateB)) {
      finalB = alternateB;
    } else if (!rectanglesOverlap(alternateA, alternateB)) {
      finalA = alternateA;
      finalB = alternateB;
    } else {
      const stackedASide = state.rfOverlayStacked ? state.rfOverlayStackedASide : finalA.side;
      const stackedBSide = state.rfOverlayStacked ? state.rfOverlayStackedBSide : finalB.side;
      finalA = getRfOverlayPanelPlacement(overlayA, 0, stackedASide);
      finalB = getRfOverlayPanelPlacement(overlayB, 1, stackedBSide);
      finalB = shiftPlacementDown(finalB, finalA.bottom + 4);
      stacked = true;
    }
  }

  if (stacked) {
    state.rfOverlayStacked = true;
    state.rfOverlayStackedASide = finalA.side;
    state.rfOverlayStackedBSide = finalB.side;
  } else {
    state.rfOverlayStacked = false;
  }

  applyRfOverlayPanelPlacement(0, finalA);
  applyRfOverlayPanelPlacement(1, finalB);
}
;
"use strict";

function sendBooleanCommand(command, value) {
  if (!state.connected || !state.socket || state.socket.readyState !== WebSocket.OPEN) return;
  sendTciCommand(command, [receiver(), boolText(value)]);
}

function toggleCtun(event) {
  if (event) stopOverlayPointerEvent(event);
  const requestedState = !state.isCtunEnabled;
  if (state.connected && state.socket && state.socket.readyState === WebSocket.OPEN) {
    sendTciCommand("RX_CTUN_EX", [receiver(), boolText(requestedState)]);
  }
}

function canToggleSplit() {
  return receiver() === 0 && canUsePermission("tx_settings") && !state.txRequest && !state.txRelease &&
    !state.receivers.some((rx) => rx && (rx.txActive || rx.tuneEnabled || rx.twoToneEnabled));
}

function toggleSplit(event) {
  if (event) stopOverlayPointerEvent(event);
  if (!canToggleSplit()) return;
  const requestedState = !state.splitEnabled;
  if (state.connected && state.socket && state.socket.readyState === WebSocket.OPEN) {
    sendTciCommand("SPLIT_ENABLE", [receiver(), boolText(requestedState)]);
  }
}

function toggleRit() {
  state.ritEnabled = !state.ritEnabled;
  sendBooleanCommand("RIT_ENABLE", state.ritEnabled);
  scheduleRender();
}

function formatHz(value) {
  if (value >= 1000000) return `${(value / 1000000).toFixed(6)} MHz`;
  if (value >= 1000) return `${(value / 1000).toFixed(3)} kHz`;
  return `${value} Hz`;
}

function updateRfTitle() {
  updateReceiverButtons();
  updateBandButtons();
}

function setFrequency() {
  const frequency = intValue(el.frequency, 0);
  sendGadgetVfoFrequency(frequency);
}

function requestCwSidebandFrequencyRefresh(sidebandChanged, targetChannel = channel()) {
  if (!sidebandChanged) return;
  if (!state.connected || !state.socket || state.socket.readyState !== WebSocket.OPEN) return;
  const targetReceiver = receiver();
  const commandChannel = getCommandChannelForIf(targetChannel);
  sendTciCommand("IF", [targetReceiver, commandChannel]);
  sendTciCommand("DDS", targetReceiver);
}

function setMode() {
  const mode = String(el.mode.value || "").trim().toUpperCase();
  if (!mode) return;
  const activeChannel = channel();
  const previousMode = getReceiverChannelStateValue(activeChannel, "currentModulation", state.currentModulation || "");
  const sidebandChanged = clearFrequencyDragOverrideForCwSidebandChange(previousMode, mode, activeChannel);
  state.currentModulation = mode;
  updateReceiverChannelState(receiver(), activeChannel, (channelState) => {
    channelState.currentModulation = mode;
  });
  saveReceiverState(receiver());
  sendTciCommand("MODULATION", [receiver(), mode]);
  requestCwSidebandFrequencyRefresh(sidebandChanged, activeChannel);
  refreshFilterPresetControls();
  scheduleRender();
}

function isSensorsSmeterEnabled() {
  return !el.sensorsSmeter || el.sensorsSmeter.checked;
}

function clearTxSensorsSnapshot(snapshot) {
  if (!snapshot) return;
  snapshot.hasTxSensors = false;
  snapshot.txSensorsMicDbm = 0;
  snapshot.txSensorsRmsWatts = 0;
  snapshot.txSensorsPeakWatts = 0;
  snapshot.txSensorsSwr = 0;
  snapshot.txSensorsLastAt = 0;
  snapshot.txPowerSmoothedWatts = 0;
  snapshot.txPowerSmoothingInitialized = false;
  snapshot.txPowerSmoothingLastAt = 0;
}

function clearTxSensorsState() {
  clearTxSensorsSnapshot(state);
  if (!Array.isArray(state.receivers)) return;
  state.receivers.forEach((snapshot) => clearTxSensorsSnapshot(snapshot));
}

function isTimeToReturnEnabled() {
  return !el.timeToReturn || el.timeToReturn.checked;
}

function applySensorsSmeterSetting() {
  persistSettings();
  if (state.connected && state.socket && state.socket.readyState === WebSocket.OPEN) {
    sendTciCommand("RX_SENSORS_ENABLE_EX", [receiver(), 0, boolText(isSensorsSmeterEnabled()), RX_SENSOR_UPDATE_INTERVAL_MS]);
    sendTciCommand("TX_SENSORS_ENABLE", [boolText(isSensorsSmeterEnabled()), TX_SENSOR_UPDATE_INTERVAL_MS]);
  }
  if (!isSensorsSmeterEnabled()) {
    state.hasSignalDbm = false;
    state.signalDbm = -200;
    state.avgSignalDbm = -200;
    state.peakSignalDbm = -200;
    resetSmeterBarSmoothing();
    clearTxSensorsState();
  }
  scheduleRender();
}

function applyTimeToReturnSetting() {
  persistSettings();
  if (!isTimeToReturnEnabled()) {
    state.roundTripMs = -1;
    state.roundTripProbeAt = 0;
    state.roundTripProbeSentAt = [];
  }
  updateAudioReadouts();
}

function sendFilterBand(low, high, force) {
  if (!requireUiPermission("change_rx_filter")) return;
  state.filterLow = low;
  state.filterHigh = high;
  state.hasFilterBand = true;
  updateReceiverChannelState(receiver(), channel(), (channelState) => {
    channelState.filterLow = low;
    channelState.filterHigh = high;
    channelState.hasFilterBand = true;
  });
  saveReceiverState(receiver());
  refreshFilterPresetControls();
  queueFilterBand(low, high, force);
}

function sendDisplayDbmRange(minDb, maxDb, force) {
  if (!canUsePermission("view_spectrum") || !canUsePermission("change_display")) return;
  applyDisplayDbmRangeFromServerOrLocal(minDb, maxDb);
  storeActiveBandDbmRange(state.activeDisplayMinDbm, state.activeDisplayMaxDbm);
  if (state.activeRfMode !== "Display") return;
  state.pendingDisplayMinDbm = state.activeDisplayMinDbm;
  state.pendingDisplayMaxDbm = state.activeDisplayMaxDbm;
  state.hasPendingDisplayDbmRange = true;
  state.pendingDisplayDbmUntilAt = performance.now() + 750;
  sendCoalescedTciCommand(
    `DISPLAY_DBM_RANGE:${receiver()}`,
    "DISPLAY_DBM_RANGE",
    [receiver(), state.activeDisplayMinDbm.toFixed(1), state.activeDisplayMaxDbm.toFixed(1)],
    COALESCED_DISPLAY_COMMAND_INTERVAL_MS,
    false
  );
}

function sendDisplayDbmRangeCommandOnly(minDb, maxDb, force) {
  if (!canUsePermission("view_spectrum")) return;
  const normalized = normalizeDisplayDbmRange(minDb, maxDb);
  if (state.activeRfMode !== "Display") return;
  state.hasPendingDisplayDbmRange = false;
  sendCoalescedTciCommand(
    `DISPLAY_DBM_RANGE:${receiver()}`,
    "DISPLAY_DBM_RANGE",
    [receiver(), normalized.minDb.toFixed(1), normalized.maxDb.toFixed(1)],
    COALESCED_DISPLAY_COMMAND_INTERVAL_MS,
    !!force
  );
}

function normalizeDisplayDbmRange(minDb, maxDb) {
  let normalizedMin = Number.isFinite(minDb) ? minDb : -115;
  let normalizedMax = Number.isFinite(maxDb) ? maxDb : -60;
  if (normalizedMin < -200) {
    const delta = -200 - normalizedMin;
    normalizedMin += delta;
    normalizedMax += delta;
  }
  if (normalizedMax > 200) {
    const delta = normalizedMax - 200;
    normalizedMin -= delta;
    normalizedMax -= delta;
  }
  if (normalizedMin < -200) normalizedMin = -200;
  if (normalizedMax > 200) normalizedMax = 200;
  if (normalizedMax < normalizedMin + 5) {
    normalizedMax = normalizedMin + 5;
    if (normalizedMax > 200) {
      normalizedMax = 200;
      normalizedMin = normalizedMax - 5;
    }
  }
  return { minDb: normalizedMin, maxDb: normalizedMax };
}

function applyDisplayDbmRangeFromServerOrLocal(minDb, maxDb) {
  const normalized = normalizeDisplayDbmRange(minDb, maxDb);
  const rangeChanged = Math.abs(state.activeDisplayMinDbm - normalized.minDb) > 0.001 || Math.abs(state.activeDisplayMaxDbm - normalized.maxDb) > 0.001;
  state.activeDisplayMinDbm = normalized.minDb;
  state.activeDisplayMaxDbm = normalized.maxDb;
  if (rangeChanged) invalidateRfSpectrumScale();
  if (canUsePermission("change_display")) {
    el.displayMin.value = normalized.minDb.toFixed(0);
    el.displayMax.value = normalized.maxDb.toFixed(0);
    updateActiveBandDbmRangeControls(normalized.minDb, normalized.maxDb, getActiveDisplayDbmBank(), false);
  }
  scheduleRender();
}

function shouldIgnoreDisplayDbmEcho(minDb, maxDb) {
  if (!state.hasPendingDisplayDbmRange) return false;
  if (performance.now() > state.pendingDisplayDbmUntilAt) {
    state.hasPendingDisplayDbmRange = false;
    return false;
  }
  if (Math.abs(minDb - state.pendingDisplayMinDbm) <= 0.001 && Math.abs(maxDb - state.pendingDisplayMaxDbm) <= 0.001) {
    state.hasPendingDisplayDbmRange = false;
    return false;
  }
  return true;
}

function queueTune(frequencyHz, isFinal, dragMode, targetChannel = channel(), useLocalOverride = true, useCtunCwVisualCommand = false) {
  if (!requireUiPermission("change_frequency")) return;
  const clamped = Math.max(0, Math.round(frequencyHz));
  const channelIndex = Number.isFinite(targetChannel) ? targetChannel : channel();
  const targetReceiver = receiver();
  const commandChannel = getCommandChannelForIf(channelIndex);
  if (dragMode === "vfo") {
    cancelCoalescedCommand(`DDS:${targetReceiver}`);
  } else if (dragMode === "dds") {
    cancelCoalescedCommand(`IF:${targetReceiver}:${commandChannel}`);
  }
  const serverState = getServerDisplayFrequencyState(channelIndex);
  const ctunCwVisualVfoCommand = (state.rfDragging || useCtunCwVisualCommand) && dragMode === "vfo" && getCtunCwVisualShiftHz(channelIndex) !== 0;
  let queuedVfoHz = clamped;
  let renderVfoHz = clamped;
  let renderDdsHz = serverState.hasDds ? serverState.ddsHz : clamped;
  let renderIfOffsetHz = serverState.hasIf ? serverState.ifOffsetHz : null;
  if (dragMode === "dds") {
    renderDdsHz = clamped;
    if (state.isCtunEnabled) {
      queuedVfoHz = Math.max(0, Math.round(getBestKnownVfoForDdsDrag(channelIndex, serverState) || clamped));
      renderIfOffsetHz = serverState.hasIf ? serverState.ifOffsetHz : queuedVfoHz - renderDdsHz;
    } else {
      renderIfOffsetHz = serverState.hasIf ? serverState.ifOffsetHz : null;
      queuedVfoHz = isCtunOffCwFrequencyState(channelIndex) && serverState.hasIf ? Math.max(0, Math.round(clamped + serverState.ifOffsetHz)) : clamped;
    }
    renderVfoHz = queuedVfoHz;
  } else {
    queuedVfoHz = clamped;
    renderVfoHz = queuedVfoHz;
    if (state.isCtunEnabled) {
      renderDdsHz = serverState.hasDds ? serverState.ddsHz : Math.max(0, Math.round((state.rfDragStartCentreHz || getRfServerDisplayDdsHz() || clamped)));
      renderIfOffsetHz = queuedVfoHz - renderDdsHz;
      if (ctunCwVisualVfoCommand) renderVfoHz = removeCtunCwVisualShift(queuedVfoHz, channelIndex);
    } else {
      if (ctunCwVisualVfoCommand) {
        queuedVfoHz = removeCtunCwVisualShift(clamped, channelIndex);
        renderVfoHz = queuedVfoHz;
      }
      renderIfOffsetHz = serverState.hasIf ? serverState.ifOffsetHz : null;
      if (isCtunOffCwFrequencyState(channelIndex) && serverState.hasIf) {
        renderDdsHz = Math.max(0, Math.round(queuedVfoHz - serverState.ifOffsetHz));
      } else {
        renderDdsHz = queuedVfoHz;
      }
    }
  }
  if (useLocalOverride) setFrequencyDragOverride(dragMode, channelIndex, renderDdsHz, renderVfoHz, renderIfOffsetHz, isFinal ? RF_FREQUENCY_DRAG_RELEASE_HOLDOFF_MS : 0);
  state.queuedTuneHz = clamped;
  state.queuedTuneVfoHz = queuedVfoHz;
  state.queuedTuneDragMode = dragMode;
  state.queuedTuneChannel = channelIndex;
  state.hasQueuedTuneRequest = true;
  state.queuedTuneIsFinal = state.queuedTuneIsFinal || isFinal;
  if (!state.isTuneCommandInFlight) {
    state.isTuneCommandInFlight = true;
    void sendQueuedTune();
  }
}

function getTuneCommandDdsHz(frequencyHz, dragMode) {
  if (dragMode === "dds") return Math.max(0, Math.round(frequencyHz));
  if (!state.isCtunEnabled) return Math.max(0, Math.round(frequencyHz));
  const serverState = getServerDisplayFrequencyState(state.queuedTuneChannel);
  if (serverState.hasDds) return Math.max(0, Math.round(serverState.ddsHz));
  return Math.max(0, Math.round(frequencyHz));
}

function getTuneCommandIfOffsetHz(frequencyHz, dragMode, ddsHz, vfoHz) {
  if (!state.isCtunEnabled) return 0;
  const tunedFrequency = Math.max(0, Math.round(vfoHz || frequencyHz));
  return Math.round(tunedFrequency - ddsHz);
}


function sendGadgetVfoFrequency(frequencyHz, targetChannel = channel()) {
  if (!requireUiPermission("change_frequency")) return;
  const clamped = Math.max(0, Math.round(frequencyHz));
  const channelIndex = Number.isFinite(targetChannel) ? targetChannel : channel();
  const targetReceiver = receiver();
  const commandChannel = getCommandChannelForIf(channelIndex);
  state.hasQueuedTuneRequest = false;
  state.queuedTuneIsFinal = false;
  state.queuedTuneChannel = 0;
  cancelCoalescedCommand(`DDS:${targetReceiver}`);
  cancelCoalescedCommand(`IF:${targetReceiver}:${commandChannel}`);
  if (!state.connected || !state.socket || state.socket.readyState !== WebSocket.OPEN) return;
  sendCoalescedTciCommand(
    `VFO:${targetReceiver}:${commandChannel}`,
    "VFO",
    [targetReceiver, commandChannel, clamped],
    COALESCED_FAST_COMMAND_INTERVAL_MS,
    false
  );
}

async function sendQueuedTune() {
  while (true) {
    if (!state.hasQueuedTuneRequest) {
      state.isTuneCommandInFlight = false;
      return;
    }
    const frequencyHz = state.queuedTuneHz;
    const vfoHz = state.queuedTuneVfoHz;
    const dragMode = state.queuedTuneDragMode;
    const targetChannel = state.queuedTuneChannel;
    const targetReceiver = receiver();
    const commandChannel = getCommandChannelForIf(targetChannel);
    const isFinal = state.queuedTuneIsFinal;
    const ddsHz = getTuneCommandDdsHz(frequencyHz, dragMode);
    const ifOffsetHz = getTuneCommandIfOffsetHz(frequencyHz, dragMode, ddsHz, vfoHz);
    state.hasQueuedTuneRequest = false;
    state.queuedTuneIsFinal = false;
    if (!state.connected || !state.socket || state.socket.readyState !== WebSocket.OPEN) {
      state.isTuneCommandInFlight = false;
      state.hasQueuedTuneRequest = false;
      state.queuedTuneIsFinal = false;
      state.queuedTuneChannel = 0;
      return;
    }
    if (dragMode === "vfo") {
      if (state.isCtunEnabled) {
        await sendCoalescedTciCommand(
          `IF:${targetReceiver}:${commandChannel}`,
          "IF",
          [targetReceiver, commandChannel, ifOffsetHz],
          COALESCED_FAST_COMMAND_INTERVAL_MS,
          false
        );
      } else {
        await sendCoalescedTciCommand(
          `VFO:${targetReceiver}:${commandChannel}`,
          "VFO",
          [targetReceiver, commandChannel, vfoHz],
          COALESCED_FAST_COMMAND_INTERVAL_MS,
          false
        );
      }
    } else {
      await sendCoalescedTciCommand(
        `DDS:${targetReceiver}`,
        "DDS",
        [targetReceiver, ddsHz],
        COALESCED_FAST_COMMAND_INTERVAL_MS,
        false
      );
    }
  }
}

function queueFilterBand(lowHz, highHz, isFinal) {
  if (!requireUiPermission("change_rx_filter")) return;
  state.queuedFilterLowHz = lowHz;
  state.queuedFilterHighHz = highHz;
  state.hasQueuedFilterRequest = true;
  state.queuedFilterIsFinal = state.queuedFilterIsFinal || isFinal;
  if (!state.isFilterCommandInFlight) {
    state.isFilterCommandInFlight = true;
    void sendQueuedFilterBand();
  }
}

async function sendQueuedFilterBand() {
  while (true) {
    if (!state.hasQueuedFilterRequest) {
      state.isFilterCommandInFlight = false;
      return;
    }
    const lowHz = state.queuedFilterLowHz;
    const highHz = state.queuedFilterHighHz;
    const isFinal = state.queuedFilterIsFinal;
    state.hasQueuedFilterRequest = false;
    state.queuedFilterIsFinal = false;
    if (!state.connected || !state.socket || state.socket.readyState !== WebSocket.OPEN) {
      state.isFilterCommandInFlight = false;
      return;
    }
    await sendCoalescedTciCommand(
      `RX_FILTER_BAND:${receiver()}`,
      "RX_FILTER_BAND",
      [receiver(), lowHz, highHz],
      COALESCED_FAST_COMMAND_INTERVAL_MS,
      false
    );
  }
}

function setTxControlOutputText(node, hasValue, value) {
  if (!node) return;
  node.textContent = hasValue ? String(Math.round(clamp(Number(value), 0, 100))) : "--";
}

function setTxControlSliderValue(slider, hasValue, value) {
  if (!slider) return;
  if (hasValue) slider.value = String(Math.round(clamp(Number(value), 0, 100)));
  updateRangeSliderVisual(slider);
}

function updateTxControlDriveControls() {
  setTxControlSliderValue(el.txDrive, state.hasTxDrive, state.txDrive);
  setTxControlOutputText(el.txDriveValue, state.hasTxDrive, state.txDrive);
  setTxControlSliderValue(el.txTuneDrive, state.hasTxTuneDrive, state.txTuneDrive);
  setTxControlOutputText(el.txTuneDriveValue, state.hasTxTuneDrive, state.txTuneDrive);
}

function getTxControlSliderValue(slider) {
  const value = Number.parseFloat(slider && slider.value);
  return Number.isFinite(value) ? clamp(Math.round(value), 0, 100) : 0;
}

function sendTxControlDriveValue(command, stateKey, hasKey, slider, final) {
  if (!requireUiPermission("tx_power")) return;
  const rx = receiver();
  const value = getTxControlSliderValue(slider);
  state[stateKey] = value;
  state[hasKey] = true;
  saveReceiverState(rx);
  updateTxControlDriveControls();
  setLocalControlHoldoff(getTxControlDriveHoldoffKey(stateKey, rx), value, final ? 1200 : 900);
  if (!state.connected || !state.socket || state.socket.readyState !== WebSocket.OPEN) return;
  sendCoalescedTciCommand(`${command}:${rx}`, command, [rx, value], COALESCED_FAST_COMMAND_INTERVAL_MS, !!final);
}

function sendTxDriveValue(final) {
  sendTxControlDriveValue("DRIVE", "txDrive", "hasTxDrive", el.txDrive, final);
}

function sendTxTuneDriveValue(final) {
  sendTxControlDriveValue("TUNE_DRIVE", "txTuneDrive", "hasTxTuneDrive", el.txTuneDrive, final);
}

function setupTxControlEvents() {
  setupProcessingEvents(); // MW0LGE(ai)
  bindRangeSliderVisual(el.txDrive);
  bindRangeSliderVisual(el.txTuneDrive);
  if (el.txDrive) {
    el.txDrive.addEventListener("input", () => sendTxDriveValue(false));
    el.txDrive.addEventListener("change", () => sendTxDriveValue(true));
  }
  if (el.txTuneDrive) {
    el.txTuneDrive.addEventListener("input", () => sendTxTuneDriveValue(false));
    el.txTuneDrive.addEventListener("change", () => sendTxTuneDriveValue(true));
  }
  updateTxControlDriveControls();
}

function canStartTx(permission) {
  return state.connected && state.socket && state.socket.readyState === WebSocket.OPEN &&
    state.authenticated && state.radioReady && canUsePermission(permission) && !state.receiveOnly && state.txEnabled &&
    !state.txRelease && (permission === "tx_ptt" ? canUseTxAudio() : isCurrentReceiverTxTarget()) &&
    !state.txActive && !state.tuneEnabled && !state.twoToneEnabled &&
    !state.receivers.some((rx, index) => index !== receiver() && rx && (rx.txActive || rx.tuneEnabled || rx.twoToneEnabled));
}

function pendingToneRelease() {
  const release = state.txRelease;
  return release && release.confirmed && release.command !== "TRX" ? release : null;
}

function updateRadioControlButtons() {
  updateTxControlDriveControls();
  updateProcessingControls(); // MW0LGE(ai)
  OVERLAY_CHANNELS.forEach(updateRfOverlaySplitButton);
  updateBrowserTxControls(); // MW0LGE(ai)
  const request = state.txRequest || pendingToneRelease();
  if (el.pttButton) {
    el.pttButton.disabled = request ? request.command !== "TRX" : !canStartTx("tx_ptt");
    el.pttButton.classList.toggle("active", state.txActive);
    el.pttButton.setAttribute("aria-pressed", boolText(state.txActive));
  }
  if (el.tuneButton) {
    el.tuneButton.disabled = request ? request.command !== "TUNE" : !canStartTx("tx_tune");
    el.tuneButton.classList.toggle("active", state.tuneEnabled);
    el.tuneButton.setAttribute("aria-pressed", boolText(state.tuneEnabled));
  }
  if (el.twoToneButton) {
    el.twoToneButton.disabled = request ? request.command !== "TUNE_TWOTONE" : !canStartTx("tx_power");
    el.twoToneButton.classList.toggle("active", state.twoToneEnabled);
    el.twoToneButton.setAttribute("aria-pressed", boolText(state.twoToneEnabled));
  }
  if (el.monButton) {
    el.monButton.classList.toggle("active", state.monEnabled);
    el.monButton.setAttribute("aria-pressed", boolText(state.monEnabled));
  }
  if (el.psaButton) {
    el.psaButton.classList.toggle("active", state.pureSignalAutoEnabled);
    el.psaButton.setAttribute("aria-pressed", boolText(state.pureSignalAutoEnabled));
  }
  if (el.duplexButton) {
    el.duplexButton.classList.toggle("active", state.displayDuplex);
    el.duplexButton.setAttribute("aria-pressed", boolText(state.displayDuplex));
  }
}

function armTxTimeout(request) {
  if (!request) return;
  clearTimeout(request.timer);
  if (request.confirmed && request.command !== "TRX") return;
  request.timer = setTimeout(() => {
    if (state.txRequest !== request) return;
    if (request.confirmed) abortTxAudio("TX microphone samples, audio timing or outgoing audio stopped");
    else if (request.command === "TRX") {
      state.txAudioLastError = "PTT not confirmed. Check the radio, TX routing and CW break-in."; // MW0LGE(ai)
      log("PTT ownership was not confirmed. Check TX at the radio.");
      finishTxRequest();
    } else {
      log(request.command + " was not confirmed. Cancelling request.");
      finishTxRequest();
    }
  }, request.confirmed ? TX_CHRONO_TIMEOUT_MS : TX_RESPONSE_TIMEOUT_MS);
}

function clearTxRelease() {
  const release = state.txRelease;
  if (!release) return;
  clearTimeout(release.timer);
  state.txRelease = null;
  updateRadioControlButtons();
  if (release.disconnectTimer) {
    clearTimeout(release.disconnectTimer);
    if (state.connected && release.socket === state.socket) disconnect();
  }
}

function updateTxRequest(command, rx, enabled, reportedRx = rx) {
  const release = state.txRelease;
  const pending = state.txRequest || release;
  // After a VFO round trip, Stop can match the request while clearing the other receiver's tone flag.
  if (!enabled && pending && (pending.rx === reportedRx || pending.stopRx === reportedRx)) rx = reportedRx;
  // The tone indication can move to the new VFO before the routing update arrives.
  if (enabled && command !== "TRX" && pending && pending.sent && pending.command === command &&
      pending.rx !== rx && state.receivers[pending.rx].txActive) rx = pending.rx;
  if (release && release.command === command && (release.rx === rx || release.stopRx === rx)) {
    if (enabled && !release.confirmed) {
      clearTimeout(release.timer);
      if (command === "TRX") release.sawTx = true;
      else {
        // Stop may have crossed the tone start acknowledgement.
        release.confirmed = true;
        if (state.hasTxRouting && release.stopRx !== state.txReceiverIndex) sendTxRelease(release);
      }
    } else if (!enabled && (release.sawTx || release.confirmed)) {
      clearTxRelease();
    }
  }
  const request = state.txRequest;
  if (!request) return;
  if (enabled && request.command === "TRX" && !request.confirmed && (command !== "TRX" || rx !== request.rx)) {
    finishTxRequest(false);
    return;
  }
  if (request.command !== command || request.rx !== rx) return;
  if (!request.sent) {
    if (enabled) finishTxRequest(false);
  } else if (enabled && command === "TRX") {
    // TRX is broadcast to every client. Only the audio owner receives TX_CHRONO.
    request.sawTx = true;
  } else if (enabled) {
    request.confirmed = true;
    armTxTimeout(request);
  } else if (request.confirmed || request.sawTx) {
    finishTxRequest(false);
  }
}

function sendTxRelease(request, sendCommand = sendTciCommand) {
  if (request.socket !== state.socket || request.socket.readyState !== WebSocket.OPEN) return;
  request.stopRx = request.command === "TRX" ? (request.pttRx ?? request.rx) :
    request.confirmed && state.hasTxRouting ? state.txReceiverIndex : request.rx;
  sendCommand(request.command, [request.stopRx, false]);
}

function finishTxRequest(sendOff = true, sendCommand = sendTciCommand) {
  const request = state.txRequest;
  if (!request) return;
  clearTimeout(request.timer);
  state.txRequest = null;
  if (request.browserVox && !request.voxComplete) disarmBrowserVox(); // MW0LGE(ai)
  state.txSourceRequested = false;
  if (sendOff && request.sent && request.socket === state.socket && request.socket.readyState === WebSocket.OPEN) {
    state.txRelease = request;
    // If a broadcast crossed our PTT request, wait for this socket's audio clock before releasing.
    if (request.command !== "TRX" || request.confirmed) sendTxRelease(request, sendCommand);
    if (!pendingToneRelease() && (!request.sawTx || request.confirmed)) {
      request.timer = setTimeout(() => {
        // A late tone acknowledgement may still need to redirect Stop to the current VFO.
        if (request.command !== "TRX" && state.receivers[request.rx].txActive) return;
        if (state.txRelease === request) clearTxRelease();
      }, TX_RESPONSE_TIMEOUT_MS);
    }
  }
  if (request.command === "TRX") releaseTxAudioAfterPtt();
  updateRadioControlButtons();
}

async function toggleTransmit(command, permission, browser_vox = false) { // MW0LGE(ai)
  if (!browser_vox) disarmBrowserVox(false);
  const release = pendingToneRelease();
  if (release && release.command === command) {
    sendTxRelease(release);
    return;
  }
  if (state.txRequest) {
    if (state.txRequest.command === command) finishTxRequest();
    return;
  }
  if (!canStartTx(permission)) return;

  const request = { command, permission, rx: receiver(), socket: state.socket, sent: false, confirmed: false, sawTx: false, timer: 0 };
  request.browserVox = browser_vox; // MW0LGE(ai)
  state.txRequest = request;
  updateRadioControlButtons();
  const ptt = command === "TRX";
  if (ptt) {
    const ready = await ensureTxAudioForPtt(request);
    if (state.txRequest !== request) return;
    if (!ready || request.rx !== receiver() || request.socket !== state.socket || !canStartTx(permission)) {
      finishTxRequest(false);
      return;
    }
  }
  request.sent = sendTciCommand(command, ptt ? [request.rx, true, "tci"] : [request.rx, true]);
  if (!request.sent) finishTxRequest(false);
  else {
    state.txSourceRequested = ptt;
    armTxTimeout(request);
  }
}

function togglePtt() {
  return toggleTransmit("TRX", "tx_ptt");
}

function toggleTune() {
  return toggleTransmit("TUNE", "tx_tune");
}

function toggleTwoTone() {
  return toggleTransmit("TUNE_TWOTONE", "tx_power");
}

function toggleMon() {
  if (!requireUiPermission("change_rx_audio")) return;
  const nextMonEnabled = !state.monEnabled;
  sendTciCommand("MON_ENABLE", boolText(nextMonEnabled));
}

function togglePureSignalAuto() {
  if (!requireUiPermission("tx_settings")) return;
  const nextPureSignalAutoEnabled = !state.pureSignalAutoEnabled;
  sendTciCommand("PS-A", boolText(nextPureSignalAutoEnabled));
}

function toggleDuplex() {
  if (!requireUiPermission("change_display")) return;
  const nextDisplayDuplex = !state.displayDuplex;
  sendTciCommand("DUPLEX", [0, boolText(nextDisplayDuplex)]);
}

function shouldIgnoreDisplayZoomFrequencyFromCtunChange() {
  if (!state.hasZoomCentreFrequency) return false;
  if (!state.ignoreDisplayZoomFrequencyUntilAt) return false;
  if (performance.now() > state.ignoreDisplayZoomFrequencyUntilAt) {
    state.ignoreDisplayZoomFrequencyUntilAt = 0;
    return false;
  }
  return true;
}

function parseDisplayZoom(args) {
  const p = args.split(",").map((part) => part.trim()).filter(Boolean);
  const rxIndex = Number.parseInt(p[0], 10);
  const zoom = Number.parseFloat(p[1]);
  const frequency = Number.parseInt(p[2], 10);
  if (!Number.isFinite(rxIndex) || !Number.isFinite(zoom) || !Number.isFinite(frequency)) return;
  updateStoredReceiverState(rxIndex, (target, isActive) => {
    const clampedZoomSlider = clamp(zoom, 0, 1);
    if (isActive) {
      const ignoreFrequency = shouldIgnoreDisplayZoomFrequencyFromCtunChange();
      if (!shouldUseTxDisplayOverlay() && !ignoreFrequency && !state.zoomCentreZeroBeatLocked) {
        if (isPendingDisplayRecenterFrequency(frequency)) setZoomCentreFrequencyAtCentre(frequency);
        else setZoomCentreFrequency(frequency);
      }
      setDisplayZoomSlider(clampedZoomSlider);
      if (!ignoreFrequency && Number.isFinite(frequency) && isPendingDisplayRecenterFrequency(frequency)) {
        clearPendingDisplayRecenter(frequency);
      }
    } else {
      target.displayZoomSlider = clampedZoomSlider;
      if (frequency > 0 && !target.zoomCentreZeroBeatLocked) {
        target.zoomCentreFrequencyHz = Math.round(frequency);
        target.hasZoomCentreFrequency = true;
        target.zoomCentreAnchorPosition = 0.5;
      }
    }
  });
}

function parseDisplayPan(args) {
  const p = args.split(",").map((part) => part.trim()).filter(Boolean);
  const rxIndex = Number.parseInt(p[0], 10);
  const pan = Number.parseFloat(p[1]);
  if (!Number.isFinite(rxIndex) || !Number.isFinite(pan)) return;
  updateStoredReceiverState(rxIndex, (target, isActive) => {
    const clampedPan = clamp(pan, 0, 1);
    if (isActive) {
      if (shouldIgnoreDisplayPanEcho(pan)) return;
      setDisplayPanSlider(clampedPan);
    } else {
      target.displayPanSlider = clampedPan;
    }
  });
}

function updateRoundTripTime() {
  if (!isTimeToReturnEnabled()) return;
  if (!state.roundTripProbeSentAt.length) return;
  const sentAt = state.roundTripProbeSentAt.shift();
  const elapsed = performance.now() - sentAt;
  if (elapsed >= 0) state.roundTripMs = Math.round(elapsed);
}

function sendRoundTripProbeIfDue() {
  if (!isTimeToReturnEnabled()) return;
  if (!state.connected || !state.socket || state.socket.readyState !== WebSocket.OPEN) return;
  if (!state.authenticated || !canUsePermission("view_status")) return;
  const now = performance.now();
  if (state.roundTripProbeAt && now - state.roundTripProbeAt < ROUND_TRIP_PROBE_INTERVAL_MS) return;
  state.roundTripProbeAt = now;
  state.roundTripProbeSentAt.push(now);
  while (state.roundTripProbeSentAt.length > 8) state.roundTripProbeSentAt.shift();
  sendTciCommand("RT");
}

function setPendingDisplayPan(panSlider) {
  state.pendingDisplayPanSlider = clamp(panSlider, 0, 1);
  state.hasPendingDisplayPanSlider = true;
  state.pendingDisplayPanUntilAt = performance.now() + 750;
}

function setPendingDisplayRecenter(frequencyHz) {
  state.pendingDisplayRecenterFrequencyHz = frequencyHz;
  state.hasPendingDisplayRecenter = true;
  state.pendingDisplayRecenterUntilAt = performance.now() + 1500;
}

function isPendingDisplayRecenterFrequency(frequencyHz) {
  if (!state.hasPendingDisplayRecenter) return false;
  if (performance.now() > state.pendingDisplayRecenterUntilAt) {
    state.hasPendingDisplayRecenter = false;
    return false;
  }
  return Math.abs(frequencyHz - state.pendingDisplayRecenterFrequencyHz) <= 1;
}

function clearPendingDisplayRecenter(frequencyHz) {
  if (isPendingDisplayRecenterFrequency(frequencyHz)) {
    state.hasPendingDisplayRecenter = false;
  }
}

function shouldIgnoreDisplayPanEcho(panSlider) {
  if (!state.hasPendingDisplayPanSlider) return false;
  if (performance.now() > state.pendingDisplayPanUntilAt) {
    state.hasPendingDisplayPanSlider = false;
    return false;
  }
  if (Math.abs(panSlider - state.pendingDisplayPanSlider) <= 0.0001) {
    state.hasPendingDisplayPanSlider = false;
    return false;
  }
  return true;
}
;
"use strict";

// MW0LGE(ai) These controls belong to the radio, even when the selected receiver changes.
const PROCESSING_CONTROLS = Array.from(document.querySelectorAll("[data-processing]"));

// MW0LGE(ai) Keep the last request separate from the confirmed radio state.
function clearProcessingRequest(command) {
  const pending = state.processingPending.get(command);
  if (!pending) return;
  clearTimeout(pending.timer);
  state.processingPending.delete(command);
}

function clearProcessingRequests() {
  for (const command of state.processingPending.keys()) clearProcessingRequest(command);
}

function requestProcessingValue(command, value) {
  if (!sendTciCommand(command, value)) return;
  const pending = state.processingPending.get(command) || { replies: 0 };
  clearTimeout(pending.timer);
  pending.value = value;
  pending.replies++;
  pending.timer = setTimeout(() => {
    clearProcessingRequest(command);
    updateProcessingControls();
  }, 2500);
  state.processingPending.set(command, pending);
}

function parseProcessing(command, args) {
  const pending = state.processingPending.get(command); // The DEXP alias also reports threshold changes.
  let value = args;
  if (command.endsWith("_PROFILES_EX")) {
    value = args.split(",").filter(Boolean);
  } else if (command.endsWith("_THRESHOLD_EX") || command === "TX_VOX_HANG_EX" || command === "TX_COMP_LEVEL_EX") {
    if (!/^-?\d+$/.test(args)) return;
    value = Number(args);
    if (command.endsWith("_THRESHOLD_EX")) command = "TX_VOX_THRESHOLD_EX";
    const slider = PROCESSING_CONTROLS.find((node) => node.dataset.processing === command);
    if (!slider || value < Number(slider.min) || value > Number(slider.max)) return;
  } else if (!command.endsWith("_PROFILE_EX")) {
    if (!/^(true|false)$/i.test(args)) return;
    value = args.toLowerCase() === "true";
  }
  if (pending && --pending.replies === 0) clearProcessingRequest(command);
  state.processing.set(command, value);
  updateProcessingControls();
}

function canChangeProcessing(node) {
  const command = node.dataset.processing;
  if (!state.connected || !state.authenticated || !state.radioReady || !state.socket ||
      state.socket.readyState !== WebSocket.OPEN || !state.processing.has(command) ||
      !canUsePermission("view_status") || !canUsePermission(getTciCommandDefinition(command).setterPermission)) return false;
  if (node.dataset.requires && !state.processing.get(node.dataset.requires)) return false;
  if (command === "RX_EQ_ENABLE_EX") return true;
  // MW0LGE(ai) VOX off must remain available during an inhibit.
  const vox = state.processing.get("TX_VOX_ENABLE_EX");
  if (command === "TX_VOX_ENABLE_EX") {
    const requested = state.processingPending.get(command)?.value ?? vox;
    return requested || (!state.receiveOnly && canUsePermission("tx_ptt"));
  }
  if (state.receiveOnly) return false;
  if ((command === "TX_VOX_THRESHOLD_EX" || command === "TX_VOX_HANG_EX") &&
      (vox !== false || state.processingPending.get("TX_VOX_ENABLE_EX")?.value)) return canUsePermission("tx_ptt");
  if (node.dataset.list) {
    if (!state.processing.get(node.dataset.list)?.length || state.processing.get("PA_PROFILE_LOCKED_EX") !== false) return false;
    return !state.txRequest && !state.txRelease && !state.txActive && !state.tuneEnabled && !state.twoToneEnabled &&
      !state.receivers.some((rx) => rx && (rx.txActive || rx.tuneEnabled || rx.twoToneEnabled));
  }
  return true;
}

function updateProfileOptions(node, current) {
  const names = state.processing.get(node.dataset.list) || [];
  const selected = current || "";
  const options = names.includes(selected) ? names : [selected, ...names];
  if (node.options.length !== options.length || options.some((name, i) => node.options[i].value !== name)) {
    node.replaceChildren();
    for (const name of options) {
      let label = name;
      if (node.dataset.processing === "PA_PROFILE_EX") {
        try { label = decodeURIComponent(name); } catch { /* Keep the original text. */ }
      }
      const option = new Option(label || "n/a", name);
      option.disabled = !names.includes(name);
      node.add(option);
    }
  }
  if (node.value !== selected) node.value = selected;
}

function showProcessingLevel(node, value) {
  const output = node.nextElementSibling;
  const text = value === undefined ? "--" : `${value} ${node.dataset.unit}`;
  output.textContent = text;
  node.setAttribute("aria-valuetext", text);
  updateRangeSliderVisual(node);
}

function updateProcessingControls() {
  updateAudioEditors(); // MW0LGE(ai)
  for (const node of PROCESSING_CONTROLS) {
    const command = node.dataset.processing;
    const value = state.processing.get(command);
    node.disabled = !canChangeProcessing(node);
    if (node.disabled) clearProcessingRequest(command);
    const pending = state.processingPending.get(command);
    node.setAttribute("aria-busy", boolText(!!pending));
    if (node.dataset.list) {
      updateProfileOptions(node, value);
    } else if (node.type === "range") {
      if (node.disabled || node.dataset.editing !== "1") {
        delete node.dataset.editing;
        const level = pending?.value ?? value;
        node.value = level === undefined ? node.min : String(level);
        showProcessingLevel(node, level);
      }
    } else {
      node.classList.toggle("active", value === true);
      node.setAttribute("aria-pressed", boolText(value === true));
    }
  }
}

function setupProcessingEvents() {
  setupAudioEditors(); // MW0LGE(ai)
  setupBrowserVox();
  for (const node of PROCESSING_CONTROLS) {
    const command = node.dataset.processing;
    if (node.type === "range") {
      node.addEventListener("input", () => {
        node.dataset.editing = "1";
        showProcessingLevel(node, node.value);
      });
      // A drag back to its starting value may end without a change event.
      const finish = () => {
        if (node.dataset.editing !== "1") return;
        delete node.dataset.editing;
        updateProcessingControls();
      };
      node.addEventListener("pointercancel", finish);
      node.addEventListener("blur", finish);
      node.addEventListener("pointerup", () => setTimeout(finish, 0));
      node.addEventListener("lostpointercapture", () => setTimeout(finish, 0));
    }
    node.addEventListener(node.type === "button" ? "click" : "change", () => {
      delete node.dataset.editing;
      if (canChangeProcessing(node)) {
        if (node.dataset.list) {
          if (state.processing.get(node.dataset.list).includes(node.value)) sendTciCommand(command, node.value);
        } else {
          const current = state.processingPending.get(command)?.value ?? state.processing.get(command);
          requestProcessingValue(command, node.type === "button" ? !current : Number(node.value));
        }
      }
      updateProcessingControls();
    });
  }
}
;
"use strict";

// MW0LGE(ai) Browser VOX only owns requests that it started. Never persist an armed microphone.
let browserVox = null;

function browserMicProblem() {
  if (!state.connected || !state.authenticated || !state.radioReady) return "";
  if (!canUsePermission("tx_ptt")) return "PTT needs TX PTT permission.";
  if (!canUsePermission("tx_audio")) return "PTT needs TX Audio permission.";
  if (state.receiveOnly || !state.txEnabled) return "Thetis has disabled transmit.";
  if (!el.useMic.checked) return "For PTT, tick “Use mic in browser” under Audio.";
  if (!window.isSecureContext || !navigator.mediaDevices?.getUserMedia) return "Microphone unavailable. Use HTTPS or localhost.";
  if (el.codec.value === "off") return "For PTT, choose PCM or Opus under Audio.";
  if (el.codec.value === "opus" && canUsePermission("listen_rx_audio") && canUsePermission("change_rx_audio") &&
      (!window.AudioEncoder || !window.AudioData)) return "Opus encoding unavailable. Choose PCM under Audio.";
  if (!browserMicGain()) return "Browser microphone muted or level at zero.";
  return "";
}

function updateBrowserTxControls() {
  const issue = browserMicProblem();
  const request = state.txRequest;
  const available = canStartTx("tx_ptt") && !request && !issue && !document.hidden;
  if (browserVox && (issue || !state.connected || !state.authenticated || !state.radioReady ||
      browserVox.socket !== state.socket || browserVox.rx !== receiver() || document.hidden ||
      (!request?.browserVox && !state.txRelease?.browserVox && !available))) {
    disarmBrowserVox();
    return;
  }
  let message = issue;
  if (!message && state.connected && state.authenticated && state.radioReady) {
    if (state.txAudioStarting) message = "Waiting for the browser microphone…";
    else if (state.txAudioLastError && state.txAudioLastError !== "none") message = state.txAudioLastError;
    else if (request?.command === "TRX" && !request.confirmed) message = "Waiting for Thetis to confirm PTT…";
  }
  const status = $("pttStatus");
  status.hidden = !message;
  status.textContent = message;
  el.pttButton.title = request?.command === "TRX" ? "Release PTT" : message || "Toggle PTT";
  const button = $("browserVox");
  button.disabled = !browserVox && !available;
  button.setAttribute("aria-pressed", boolText(!!browserVox));
  button.textContent = browserVox ? "Disarm browser VOX" : "Arm browser VOX";
  if (!browserVox || !browserVox.running) $("browserVoxStatus").textContent = browserVox ? "Starting…" : "Off";
}

function disarmBrowserVox(release = true) {
  if (!browserVox) return;
  clearInterval(browserVox.timer);
  browserVox = null;
  if (release && state.txRequest?.browserVox) finishTxRequest();
  else updateBrowserTxControls();
}

async function toggleBrowserVox() {
  if (browserVox) return disarmBrowserVox();
  if (document.hidden || state.txRequest || !canStartTx("tx_ptt") || browserMicProblem()) return;
  const session = { socket: state.socket, rx: receiver(), attack: 0, level: -99, timer: 0 };
  browserVox = session;
  updateBrowserTxControls();
  const ready = await ensureTxMicCapture("vox");
  if (browserVox !== session) return;
  if (!ready || !canStartTx("tx_ptt") || state.txRequest || browserMicProblem()) return disarmBrowserVox();
  const capture = state.txAudioCapture;
  capture.clear();
  session.running = true;
  session.lastSample = performance.now();
  session.timer = setInterval(() => {
    if (browserVox !== session) return;
    const now = performance.now();
    if (document.hidden || browserMicProblem() || capture !== state.txAudioCapture || !capture.isActive() ||
        capture.context.state !== "running" || now - session.lastSample > 600) {
      disarmBrowserVox();
      return;
    }
    const request = state.txRequest;
    const sending = request?.browserVox;
    $("browserVoxStatus").textContent = (sending ? "PTT " : "Armed ") + Math.round(session.level) + " dB";
    if (sending && now >= session.releaseAt) {
      // A failed start needs manual rearming. A normal pause leaves the detector listening.
      request.voxComplete = request.confirmed && state.txAudioFramesSent > 0;
      finishTxRequest();
    }
  }, 50);
}

function handleBrowserVoxSamples(capture, samples) {
  const session = browserVox;
  if (!session?.running || capture !== state.txAudioCapture || !samples.length) return;
  const now = performance.now();
  if (document.hidden || now - session.lastSample > 600 || capture.context.state !== "running" || !browserMicGain()) {
    disarmBrowserVox();
    return;
  }
  session.lastSample = now;
  let power = 0;
  for (let i = 0; i < samples.length; i++) power += samples[i] * samples[i];
  session.level = 20 * Math.log10(Math.max(0.00001, browserMicGain() * Math.sqrt(power / samples.length)));
  const speaking = session.level >= Number($("browserVoxThreshold").value);
  if (!state.txRequest) {
    // Keep 100 ms of lead-in, including the attack, so the first consonant is sent.
    capture.queue.dropOldest(capture.queue.count - Math.floor(capture.sampleRate / 10));
    session.attack = speaking && !state.txRelease ? session.attack + samples.length : 0;
    if (session.attack < capture.sampleRate * 0.02) return;
    session.attack = 0;
    if (canStartTx("tx_ptt") && !browserMicProblem()) toggleTransmit("TRX", "tx_ptt", true);
  }
  if (speaking && state.txRequest?.browserVox) {
    session.releaseAt = now + Number($("browserVoxHang").value) + 1000 * capture.queue.count / capture.sampleRate;
  }
}

function setupBrowserVox() {
  $("browserVox").addEventListener("click", toggleBrowserVox);
  for (const id of ["browserVoxThreshold", "browserVoxHang"]) {
    const node = $(id);
    bindRangeSliderVisual(node);
    node.addEventListener("input", () => {
      node.nextElementSibling.textContent = node.value + (id === "browserVoxHang" ? " ms" : " dB");
    });
  }
}
;
"use strict";

// MW0LGE(ai) On-demand meters and editing of the currently selected desktop curves.
let audioCurve = null;
let curveWait = 0;

function parseProcessingMeter(command, args) {
  if (command === "TX_VOX_ACTIVE_EX") {
    if (!/^(true|false)$/i.test(args)) return;
    state.processing.set(command, args.toLowerCase() === "true");
  } else {
    const fields = args.split(",");
    if (args !== "off" && (fields.length !== 5 || !["manual", "locked", "searching"].includes(fields[0]) ||
        !fields.slice(1).every(value => value.length && Number.isFinite(Number(value))))) return;
    state.processing.set(command, fields);
  }
  showProcessingMeters();
}

function showProcessingMeters() {
  const active = state.processing.get("TX_VOX_ACTIVE_EX");
  const vox = $("radioVoxStatus");
  vox.textContent = active === undefined ? "Radio VOX —" : active ? "Radio VOX active" : "Radio VOX idle";
  vox.classList.toggle("active", active === true);
  const phase = state.processing.get("TX_PHASE_ROTATOR_STATUS_EX");
  const output = $("phaseStatus");
  output.textContent = "Phase —";
  if (!phase) return;
  if (phase[0] === "off" || !state.processing.get("TX_PHASE_ROTATOR_ENABLE_EX")) {
    output.textContent = "Phase off";
    return;
  }
  const [mode, hz, before, after, step] = phase;
  const progress = mode === "searching" ? " · step " + Number(step) + " Hz" : "";
  output.textContent = mode[0].toUpperCase() + mode.slice(1) + " · " + hz + " Hz" + progress +
    "\nAsymmetry   In " + before + "%   →   Out " + after + "%";
}

function canReadAudioEditors() {
  return state.connected && state.authenticated && state.radioReady && state.socket?.readyState === WebSocket.OPEN &&
    canUsePermission("view_status") && state.processing.has("TX_LEVELER_ENABLE_EX");
}

function canEditCurve() {
  const command = $("curveSource").value;
  return canReadAudioEditors() && canUsePermission(getTciCommandDefinition(command).setterPermission) &&
    (command === "RX_EQ_CURVE_EX" || !state.receiveOnly);
}

function updateAudioEditors() {
  const ready = canReadAudioEditors();
  $("editCurves").disabled = !ready;
  $("phaseReset").disabled = !(ready && !state.receiveOnly && canUsePermission("tx_settings") &&
    state.processing.get("TX_PHASE_ROTATOR_ENABLE_EX") && state.processing.get("TX_PHASE_ROTATOR_AUTO_EX"));
  showProcessingMeters();
  if (!$("curveEditor").open) return;
  if (!ready) $("curveEditor").close();
  else if (audioCurve && audioCurve.editable !== canEditCurve()) loadAudioCurve();
}

function refreshProcessingMeters() {
  if (!canReadAudioEditors() || document.hidden || !$("sectionAudioProcessing").open) return;
  sendTciCommand("TX_VOX_ACTIVE_EX");
  if (state.processing.get("TX_PHASE_ROTATOR_ENABLE_EX")) sendTciCommand("TX_PHASE_ROTATOR_STATUS_EX");
}

function sendCurveRequest(write) {
  if (!canReadAudioEditors() || curveWait) return;
  const command = $("curveSource").value;
  if (!sendTciCommand(command, write ? curveFields(audioCurve) : undefined)) return;
  curveWait = setTimeout(() => {
    curveWait = 0;
    audioCurve = null;
    showAudioCurve("No confirmation from Thetis. Reload to check the settings.");
  }, 3500);
}

function loadAudioCurve() {
  clearTimeout(curveWait);
  curveWait = 0;
  audioCurve = null;
  showAudioCurve("Reading from Thetis…");
  sendCurveRequest(false);
}

function curveFields(curve) {
  // MW0LGE(ai) Keep any weight edits in the preview until Apply. Linear mode retains the radio's weights.
  const points = curve.points.flatMap(([hz, gain, weight], i) =>
    [hz, gain, curve.mode === "weighted" ? weight : curve.savedWeights[i]]);
  return [curve.revision, curve.mode, curve.hold, curve.global, ...points];
}

function parseAudioCurve(command, args) {
  if (!$("curveEditor").open || $("curveSource").value !== command || !canReadAudioEditors()) return;
  const [revision, mode, hold, global, ...fields] = args.split(",");
  const legacy = mode === "legacy";
  const rx = command === "RX_EQ_CURVE_EX";
  const cfc = command.startsWith("TX_CFC");
  const post = command === "TX_CFC_POST_EQ_CURVE_EX";
  const count = fields.length / 3;
  if (!/^[0-9a-f]{32}$/i.test(revision) || !["legacy", "linear", "weighted"].includes(mode) ||
      !/^(false|true)$/.test(hold) || !(legacy ? count === 10 || (rx && count === 3) : [5, 10, 18].includes(count)) ||
      ![global, ...fields].every(value => value.length && Number.isFinite(Number(value)))) return;
  clearTimeout(curveWait);
  curveWait = 0;
  const previous = audioCurve;
  if (previous && !previous.saving && previous.revision === revision) return;
  if (previous?.dirty && !previous.saving) {
    previous.stale = true;
    showAudioCurve("Changed at Thetis. Reload before editing again.");
    return;
  }
  const points = [];
  for (let i = 0; i < fields.length; i += 3) points.push(fields.slice(i, i + 3).map(Number));
  const curve = {
    revision, mode, hold: hold === "true", global: Number(global), points, rx, cfc, post, legacy,
    savedWeights: points.map(point => point[2]),
    min: cfc && !post ? 0 : legacy ? (post ? -10 : -12) : -24,
    max: legacy ? (cfc ? 10 : 15) : cfc && !post ? 16 : 24,
    selected: Math.min(previous?.selected || 0, count - 1), editable: canEditCurve()
  };
  audioCurve = curve;
  const same = previous && curveFields(previous).slice(1).join() === curveFields(curve).slice(1).join();
  const message = previous?.saving ? (same ? "Applied to Thetis." : "Edit refused. Showing current settings.") : "";
  $("curvePoint").replaceChildren(...points.map((p, i) => new Option(String(i + 1), String(i))));
  showAudioCurve(message);
}

function curveHzLimits(curve) {
  const i = curve.selected;
  const last = curve.points.length - 1;
  const gap = curve.legacy ? 1 : 5;
  if (curve.legacy ? curve.rx : i === 0 || i === last) return null;
  return [i ? curve.points[i - 1][0] + gap : 0, i < last ? curve.points[i + 1][0] - gap : curve.cfc ? 10000 : 20000];
}

function showAudioCurve(message = "") {
  const c = audioCurve;
  const locked = !c?.editable || c.stale || c.saving;
  $("curveSource").disabled = !!(c?.saving || c?.dirty);
  $("curveReload").disabled = !!c?.saving;
  $("curveApply").disabled = locked || !c.dirty;
  $("curveStatus").textContent = message || (!c?.editable ? "View only" : c.dirty ? "Unapplied edits" : "Current settings");
  $("curvePlot").hidden = !c;
  $("curveMode").textContent = c ? c.points.length + " points · " + c.mode : "";
  $("curveHint").textContent = c ? "Drag a point or enter values. Preview excludes global gain." +
    (c.cfc ? " CFC and Post EQ share frequencies" + (c.legacy ? "." : " and the NURBS setting.") : "") : "";
  const nurbs = $("curveNurbs"); // MW0LGE(ai)
  nurbs.checked = c?.mode === "weighted";
  nurbs.disabled = locked || c.legacy;
  nurbs.parentElement.title = c?.legacy ? "Switch off Legacy in Thetis to use NURBS." :
    "Use a smooth weighted curve. Untick for straight lines and keep the saved weights.";
  $("curvePoint").disabled = !c || c.saving;
  $("curveHold").parentElement.hidden = !c || c.cfc;
  $("curveHold").disabled = locked || c.cfc;
  for (const name of ["Hz", "Gain", "Weight", "Global"]) $("curve" + name).disabled = locked;
  if (!c) return;
  $("curveHold").checked = c.hold;
  $("curvePoint").value = String(c.selected);
  const [hz, gain, weight] = c.points[c.selected];
  const limits = curveHzLimits(c);
  const configure = (id, value, min, max, step, fixed) => {
    const node = $(id);
    node.min = min;
    node.max = max;
    node.step = step;
    node.value = value;
    node.disabled = locked || !!fixed;
  };
  configure("curveHz", hz, limits?.[0] ?? hz, limits?.[1] ?? hz, c.legacy ? 1 : 0.001, !limits);
  configure("curveGain", gain, c.min, c.max, c.legacy ? 1 : 0.1);
  configure("curveWeight", c.mode === "weighted" ? weight : c.savedWeights[c.selected], 0.2, 20, 0.01, c.mode !== "weighted");
  configure("curveGlobal", c.global, c.legacy && c.post ? -16 : c.min,
    c.legacy && c.cfc && !c.post ? 16 : c.max, c.legacy ? 1 : 0.1);
  drawAudioCurve(c);
}

// Use the same frequency knots and rational weights as the desktop graph.
function curvePreview(curve) {
  const points = curve.points;
  if (curve.mode !== "weighted") return points.length === 3 ? [[150, points[0][1]], ...points] : points.slice();
  const spans = points.length - 3;
  const knots = Array.from({ length: points.length + 4 }, (_, i) => {
    const pos = clamp((i - 3) / spans, 0, 1) * (points.length - 1);
    const j = Math.min(Math.floor(pos), points.length - 2);
    return points[j][0] + (pos - j) * (points[j + 1][0] - points[j][0]);
  });
  const result = [];
  for (let span = 0; span < spans; span++) {
    const k = span + 3;
    for (let sample = 0; sample < 64; sample++) {
      const u = knots[k] + sample / 64 * (knots[k + 1] - knots[k]);
      const basis = [1];
      for (let d = 1; d <= 3; d++) {
        let carry = 0;
        for (let j = 0; j < d; j++) {
          const lo = knots[k + 1 + j - d], hi = knots[k + 1 + j];
          const scale = hi > lo ? basis[j] / (hi - lo) : 0;
          basis[j] = carry + (hi - u) * scale;
          carry = (u - lo) * scale;
        }
        basis[d] = carry;
      }
      let x = 0, y = 0, total = 0;
      for (let j = 0; j < 4; j++) {
        const [hz, gain, weight] = points[span + j];
        const factor = weight * basis[j];
        x += factor * hz;
        y += factor * gain;
        total += factor;
      }
      if (total) result.push([x / total, y / total]);
    }
  }
  result.push(points[points.length - 1]);
  return result;
}

function drawAudioCurve(c) {
  const ctx = $("curvePlot").getContext("2d");
  ctx.setTransform(2, 0, 0, 2, 0, 0);
  ctx.clearRect(0, 0, 680, 270);
  const upper = c.legacy && !c.rx ? (c.cfc ? 10000 : 20000) : c.points[c.points.length - 1][0];
  const low = c.legacy ? 0 : c.points[0][0];
  const range = Math.log1p((upper - low) / 180);
  const x = hz => 42 + 606 * Math.log1p((hz - low) / 180) / range;
  const y = gain => 240 - 220 * (gain - c.min) / (c.max - c.min);
  c.toHz = px => low + 180 * Math.expm1((px - 42) * range / 606);
  c.toGain = py => c.min + (240 - py) * (c.max - c.min) / 220;
  ctx.font = "12px system-ui";
  ctx.fillStyle = "#a9becb";
  ctx.textAlign = "center";
  let last = -10;
  for (const hz of [low, 100, 200, 400, 800, 1500, 3000, 6000, 10000, 15000, upper]) {
    if (hz < low || hz > upper || x(hz) - last < 48 || (hz !== upper && x(upper) - x(hz) < 48)) continue;
    last = x(hz);
    ctx.fillText(String(hz), last, 260);
    ctx.fillStyle = "#22333e";
    ctx.fillRect(last, 20, 1, 220);
    ctx.fillStyle = "#a9becb";
  }
  ctx.textAlign = "right";
  const step = (c.max - c.min) > 24 ? 6 : (c.max - c.min) <= 10 ? 2 : 4;
  for (let db = Math.ceil(c.min / step) * step; db <= c.max; db += step) {
    ctx.fillStyle = db ? "#22333e" : "#527687";
    ctx.fillRect(42, y(db), 606, 1);
    ctx.fillStyle = "#a9becb";
    ctx.fillText(String(db), 32, y(db) + 4);
  }
  c.handles = c.points.map(([hz, gain], i) => ({
    x: x(hz), y: y(gain), color: "hsl(" + (175 + 258 * i / (c.points.length - 1)) + " 85% 65%)"
  }));
  const gradient = ctx.createLinearGradient(42, 0, 648, 0);
  for (const point of c.handles) gradient.addColorStop(clamp((point.x - 42) / 606, 0, 1), point.color);
  const preview = curvePreview(c);
  if (c.hold) {
    preview.unshift([low, preview[0][1]]);
    preview.push([upper, preview[preview.length - 1][1]]);
  }
  ctx.beginPath();
  for (const [hz, gain] of preview) ctx.lineTo(x(hz), y(gain));
  ctx.strokeStyle = gradient;
  ctx.lineWidth = 2.4;
  ctx.stroke();
  ctx.lineTo(x(preview[preview.length - 1][0]), y(0));
  ctx.lineTo(x(preview[0][0]), y(0));
  ctx.fillStyle = gradient;
  ctx.globalAlpha = 0.19;
  ctx.fill();
  ctx.globalAlpha = 1;
  c.handles.forEach((p, i) => {
    ctx.beginPath();
    ctx.arc(p.x, p.y, i === c.selected ? 7 : 5, 0, Math.PI * 2);
    ctx.fillStyle = p.color;
    ctx.fill();
    ctx.strokeStyle = i === c.selected ? "#fff" : "#10181e";
    ctx.lineWidth = 2;
    ctx.stroke();
  });
}

function setupAudioEditors() {
  const dialog = $("curveEditor"), plot = $("curvePlot");
  $("sectionAudioProcessing").addEventListener("toggle", refreshProcessingMeters);
  setInterval(refreshProcessingMeters, 400);
  $("phaseReset").addEventListener("click", () => {
    if (!$("phaseReset").disabled) sendTciCommand("TX_PHASE_ROTATOR_RESET_EX", true);
  });
  $("editCurves").addEventListener("click", () => {
    if (!canReadAudioEditors()) return;
    dialog.showModal();
    loadAudioCurve();
  });
  $("curveClose").addEventListener("click", () => dialog.close());
  dialog.addEventListener("close", () => {
    clearTimeout(curveWait);
    curveWait = 0;
    audioCurve = null;
  });
  $("curveSource").addEventListener("change", loadAudioCurve);
  $("curveReload").addEventListener("click", loadAudioCurve);
  setInterval(() => {
    if (dialog.open && !document.hidden && audioCurve && !audioCurve.saving && !audioCurve.stale &&
        !audioCurve.drag && !dialog.querySelector("input:focus")) sendCurveRequest(false);
  }, 1800);
  $("curveApply").addEventListener("click", () => {
    const c = audioCurve;
    if (!c?.dirty || c.stale || c.saving || !canEditCurve()) return;
    if (curveWait) {
      showAudioCurve("Checking for changes. Press Apply again shortly.");
      return;
    }
    c.saving = true;
    showAudioCurve("Applying…");
    sendCurveRequest(true);
  });
  $("curvePoint").addEventListener("change", () => {
    if (!audioCurve) return;
    audioCurve.selected = Number($("curvePoint").value);
    showAudioCurve();
  });
  for (const name of ["Hz", "Gain", "Weight", "Global", "Hold", "Nurbs"]) {
    const node = $("curve" + name);
    node.addEventListener("change", () => {
      const c = audioCurve;
      if (node.disabled || !c || !canEditCurve()) return;
      if (name === "Hold") c.hold = node.checked;
      else if (name === "Nurbs") c.mode = node.checked ? "weighted" : "linear"; // MW0LGE(ai)
      else {
        if (!node.value || !node.validity.valid) {
          showAudioCurve("Enter " + node.min + " to " + node.max + " in steps of " + node.step + ".");
          return;
        }
        const index = ["Hz", "Gain", "Weight"].indexOf(name);
        if (index < 0) c.global = node.valueAsNumber;
        else c.points[c.selected][index] = node.valueAsNumber;
      }
      c.dirty = true;
      showAudioCurve();
    });
  }
  function position(event) {
    const rect = plot.getBoundingClientRect();
    return [(event.clientX - rect.left) * 680 / rect.width, (event.clientY - rect.top) * 270 / rect.height];
  }
  plot.addEventListener("pointerdown", event => {
    const c = audioCurve;
    if (!c || c.saving || c.drag || event.button !== 0) return;
    const [x, y] = position(event);
    let distance = 20;
    c.handles.forEach((point, i) => {
      const d = Math.hypot(point.x - x, point.y - y);
      if (d < distance) { distance = d; c.selected = i; }
    });
    if (distance === 20) return;
    if (canEditCurve() && !c.stale) {
      plot.setPointerCapture(event.pointerId);
      c.drag = event.pointerId;
    }
    showAudioCurve();
  });
  plot.addEventListener("pointermove", event => {
    const c = audioCurve;
    if (!c || c.drag !== event.pointerId || c.saving || c.stale || !canEditCurve()) return;
    const [x, y] = position(event);
    const point = c.points[c.selected], limits = curveHzLimits(c);
    if (limits) point[0] = Number(clamp(Math.round(c.toHz(x)), ...limits).toFixed(3));
    point[1] = Number(clamp(c.toGain(y), c.min, c.max).toFixed(c.legacy ? 0 : 1));
    c.dirty = true;
    showAudioCurve();
  });
  plot.addEventListener("lostpointercapture", () => { if (audioCurve) audioCurve.drag = null; });
  updateAudioEditors();
}
;
"use strict";

function audioPointerDown(event) {
  if (!requireUiPermission("change_rx_filter")) return;
  const hit = getAudioHandleAt(event);
  if (!hit) return;
  state.audioDragHandle = hit;
  el.audioCanvas.setPointerCapture(event.pointerId);
  updateAudioFilterFromPointer(event, false);
}

function audioPointerMove(event) {
  if (!canUsePermission("change_rx_filter")) {
    if (el.audioCanvas) el.audioCanvas.style.cursor = "default";
    return;
  }
  if (state.audioDragHandle) {
    updateAudioFilterFromPointer(event, false);
    return;
  }
  el.audioCanvas.style.cursor = getAudioHandleAt(event) ? "ew-resize" : "default";
}

function audioPointerUp(event) {
  if (!canUsePermission("change_rx_filter")) {
    state.audioDragHandle = "";
    if (el.audioCanvas) el.audioCanvas.style.cursor = "default";
    return;
  }
  if (!state.audioDragHandle) return;
  updateAudioFilterFromPointer(event, true);
  state.audioDragHandle = "";
  try { el.audioCanvas.releasePointerCapture(event.pointerId); } catch {}
  el.audioCanvas.style.cursor = "default";
}

function getAudioHandleAt(event) {
  if (!canUsePermission("change_rx_filter")) return "";
  if (!shouldShowAudioFilterOverlay()) return "";
  const sampleRate = state.lastAudioRate || intValue(el.audioRate, 48000);
  const maxHz = getAudioDisplayMaxHz(sampleRate);
  if (!maxHz) return "";
  const rect = el.audioCanvas.getBoundingClientRect();
  const plot = getCssPlotBounds(el.audioCanvas, false);
  const x = event.clientX - rect.left;
  const y = event.clientY - rect.top;
  if (x < plot.left || x > plot.right || y < plot.top || y > plot.bottom) return "";
  const handleY = plot.top + plot.height * 0.25;
  const currentBand = getCurrentAudioFilterBand();
  if (useSymmetricAudioBand()) {
    const highHz = getSymmetricHighHandleFrequency(currentBand.low, currentBand.high);
    const highX = plot.left + clamp(highHz / maxHz, 0, 1) * plot.width;
    return distance(x, y, highX, handleY) <= 10 ? "high" : "";
  }
  const handles = getDisplayHandleFrequencies(currentBand.low, currentBand.high);
  const lowX = plot.left + clamp(handles.low / maxHz, 0, 1) * plot.width;
  const highX = plot.left + clamp(handles.high / maxHz, 0, 1) * plot.width;
  const lowDistance = distance(x, y, lowX, handleY);
  const highDistance = distance(x, y, highX, handleY);
  if (lowDistance <= 10 || highDistance <= 10) return lowDistance <= highDistance ? "low" : "high";
  return "";
}

function getAudioFilterSnapChangedEdge(mode) {
  if (useSymmetricAudioBand()) return "symmetric";
  if (mode === "negative") return state.audioDragHandle === "low" ? "high" : "low";
  if (state.audioDragHandle === "low") return "low";
  if (state.audioDragHandle === "high") return "high";
  return "";
}

function updateAudioFilterFromPointer(event, isFinal) {
  if (!requireUiPermission("change_rx_filter")) return;
  const maxHz = getAudioDisplayMaxHz(state.lastAudioRate || intValue(el.audioRate, 48000));
  if (!maxHz) return;
  const rect = el.audioCanvas.getBoundingClientRect();
  const plot = getCssPlotBounds(el.audioCanvas, false);
  const x = clamp(event.clientX - rect.left, plot.left, plot.right);
  const draggedHz = Math.round((x - plot.left) / Math.max(1, plot.width) * maxHz);
  const currentBand = getCurrentAudioFilterBand();
  let band;
  if (useSymmetricAudioBand()) {
    band = { low: -draggedHz, high: draggedHz };
  } else {
    const mode = getFilterMode(currentBand.low, currentBand.high);
    const handles = getDisplayHandleFrequencies(currentBand.low, currentBand.high);
    if (state.audioDragHandle === "low") handles.low = draggedHz;
    else if (state.audioDragHandle === "high") handles.high = draggedHz;
    normalizeDisplayHandleOrder(mode, handles);
    band = createFilterBandFromDisplayHandles(mode, handles.low, handles.high);
  }
  if (typeof snapFilterBandToPresetWidth === "function") band = snapFilterBandToPresetWidth(band, getAudioFilterSnapChangedEdge(getFilterMode(currentBand.low, currentBand.high)), state.currentModulation);
  setAudioFilterDragOverride(band.low, band.high, isFinal ? RF_FILTER_DRAG_RELEASE_HOLDOFF_MS : 0);
  state.filterLow = band.low;
  state.filterHigh = band.high;
  state.hasFilterBand = true;
  updateReceiverChannelState(receiver(), channel(), (channelState) => {
    channelState.filterLow = band.low;
    channelState.filterHigh = band.high;
    channelState.hasFilterBand = true;
  });
  saveReceiverState(receiver());
  el.filterLow.value = String(band.low);
  el.filterHigh.value = String(band.high);
  scheduleRender();
  sendFilterBand(band.low, band.high, isFinal);
}

function getSymmetricHighHandleFrequency(low, high) {
  return Math.max(Math.abs(low), Math.abs(high));
}

function distance(x1, y1, x2, y2) {
  const dx = x1 - x2;
  const dy = y1 - y2;
  return Math.sqrt(dx * dx + dy * dy);
}

function getFilterMode(low, high) {
  if (low < 0 && high <= 0) return "negative";
  if (low < 0 && high > 0) return "cross";
  return "positive";
}

function getDisplayHandleFrequencies(low, high) {
  if (getFilterMode(low, high) === "negative") {
    return { low: Math.abs(high), high: Math.abs(low) };
  }
  return { low: Math.abs(low), high: Math.abs(high) };
}

function normalizeDisplayHandleOrder(mode, handles) {
  if (mode === "cross") return;
  if (handles.low > handles.high) {
    const temporary = handles.low;
    handles.low = handles.high;
    handles.high = temporary;
  }
}

function createFilterBandFromDisplayHandles(mode, low, high) {
  low = Math.max(0, low);
  high = Math.max(0, high);
  if (mode === "negative") return { low: -Math.max(low, high), high: -Math.min(low, high) };
  if (mode === "cross") return { low: -low, high };
  return { low: Math.min(low, high), high: Math.max(low, high) };
}

function isDdsDragBlocked() {
  return state.txActive || state.txSourceRequested || !canUsePermission("change_frequency");
}

function getRfVfoMarkerHitChannel(x, y, plot) {
  const hit = getRfVfoDragHit(x, y, plot, false);
  return hit ? hit.channelIndex : -1;
}

function isVfoMarkerHit(x, y, plot) {
  return getRfVfoMarkerHitChannel(x, y, plot) >= 0;
}

function shouldIncludeRfVfoFilterHit() {
  return state.isCtunEnabled || (receiver() === 0 && state.splitEnabled && !state.rx2Enabled);
}

function rfFrequencyFromX(x, span, centreHz, plot) {
  const startOffset = getRfStartOffsetHz(span);
  const ratio = (x - plot.left) / Math.max(1, plot.width);
  return Math.max(0, Math.round(centreHz + startOffset + ratio * span));
}

function getRfVfoDragHit(x, y, plot, includeFilter) {
  const allowSplitVfoBDrag = receiver() === 0 && state.splitEnabled && !state.rx2Enabled;
  const splitVfoBCtunOff = allowSplitVfoBDrag && !state.isCtunEnabled;
  if (!state.isCtunEnabled && !allowSplitVfoBDrag) return null;
  if (x < plot.left || x > plot.right || y < plot.top || y > plot.bottom) return null;
  const span = getRfFrequencySpanHz();
  const centreHz = getRfCenterFrequencyHz();
  if (!span || !centreHz) return null;

  if (splitVfoBCtunOff) {
    const overlayA = rfOverlay(0);
    const vfoAFrequency = overlayA ? pickFrequencyValue(overlayA.markerTunedFrequencyHz, overlayA.tunedFrequencyHz, centreHz) : centreHz;
    const vfoAX = frequencyToRfX(vfoAFrequency, span, centreHz, plot);
    if (vfoAX >= plot.left && vfoAX <= plot.right && Math.abs(x - vfoAX) <= 12) return null;
  }

  const candidates = [];
  for (const channelIndex of OVERLAY_CHANNELS) {
    if (splitVfoBCtunOff && channelIndex !== 1) continue;
    if (!state.isCtunEnabled && channelIndex === 0) continue;
    if (!shouldShowOverlayChannel(channelIndex)) continue;
    const frequency = getOverlayChannelTunedFrequencyHz(channelIndex);
    if (frequency <= 0) continue;
    const overlay = rfOverlay(channelIndex);
    const markerFrequency = splitVfoBCtunOff && channelIndex === 1 ? applyCtunCwVisualShift(frequency, channelIndex) : (overlay ? pickFrequencyValue(overlay.markerTunedFrequencyHz, frequency) : frequency);
    const vfoX = frequencyToRfX(markerFrequency, span, centreHz, plot);
    if (vfoX >= plot.left && vfoX <= plot.right) {
      const markerDistance = Math.abs(x - vfoX);
      if (markerDistance <= 12) {
        candidates.push({ channelIndex, frequency, distance: markerDistance, source: "marker" });
      }
    }

    if (!includeFilter) continue;
    if (!overlay) continue;
    const filterAnchorFrequency = splitVfoBCtunOff && channelIndex === 1 ? applyCtunCwVisualShift(frequency, channelIndex) : (overlay.anchorFrequencyHz || markerFrequency || frequency);
    const filterAnchorX = frequencyToRfX(filterAnchorFrequency, span, centreHz, plot);
    const filterRange = getDisplayFilterRange(filterAnchorFrequency, overlay.low, overlay.high, overlay.filterMode);
    const leftX = frequencyToRfX(filterRange.leftFrequencyHz, span, centreHz, plot);
    const rightX = frequencyToRfX(filterRange.rightFrequencyHz, span, centreHz, plot);
    const filterLeft = Math.max(plot.left, Math.min(leftX, rightX));
    const filterRight = Math.min(plot.right, Math.max(leftX, rightX));
    const filterWidth = filterRight - filterLeft;
    if (filterWidth >= 8) {
      if (x >= filterLeft && x <= filterRight) {
        candidates.push({ channelIndex, frequency, distance: Math.abs(x - filterAnchorX), source: "filter" });
      }
    } else if (Math.abs(x - filterAnchorX) <= 18) {
      candidates.push({ channelIndex, frequency, distance: Math.abs(x - filterAnchorX), source: "narrow-filter" });
    }
  }

  if (!candidates.length) return null;
  candidates.sort((a, b) => {
    if (a.source === "marker" && b.source !== "marker") return -1;
    if (a.source !== "marker" && b.source === "marker") return 1;
    return a.distance - b.distance;
  });
  const best = candidates[0];
  const pointerFrequency = rfFrequencyFromX(x, span, centreHz, plot);
  return {
    channelIndex: best.channelIndex,
    pointerOffsetHz: best.frequency - pointerFrequency,
    source: best.source
  };
}

function getVisibleRfWidthHz(span, centerFrequencyHz) {
  if (el.rfMode.value === "Display" && state.lastDisplaySpan > 0) return state.lastDisplaySpan;
  return span;
}

function getRfEventCanvas(event) {
  if (event && event.currentTarget === el.rfFrequencyCanvas) return el.rfFrequencyCanvas;
  if (event && event.currentTarget === el.rfWaterfallOverlay && isRfSpectrumPlotHidden()) return el.rfWaterfallOverlay;
  return el.rfCanvas;
}

function getRfCanvasPlot(canvas) {
  if (canvas === el.rfFrequencyCanvas) return getCssFrequencyBarPlotBounds();
  if (canvas === el.rfWaterfallOverlay) return getCssPlotBounds(el.rfWaterfallOverlay, true);
  return getCssPlotBounds(el.rfCanvas, false);
}

function setRfPointerCapture(event) {
  const node = getRfEventCanvas(event);
  state.rfPointerCanvas = node;
  try { node.setPointerCapture(event.pointerId); } catch {}
}

function releaseRfPointerCapture(event) {
  const node = state.rfPointerCanvas || getRfEventCanvas(event);
  try { node.releasePointerCapture(event.pointerId); } catch {}
  state.rfPointerCanvas = null;
}

function setRfCursor(value) {
  if (el.rfCanvas) el.rfCanvas.style.cursor = value;
  if (el.rfFrequencyCanvas) el.rfFrequencyCanvas.style.cursor = value;
  if (el.rfWaterfallOverlay) el.rfWaterfallOverlay.style.cursor = value;
}

function getRfActivePointerCanvas(event) {
  return state.rfPointerCanvas || getRfEventCanvas(event);
}

function isOverlayFrequencyEditActive() {
  if (state.overlayFrequencyEditChannel >= 0) return true;
  for (const channelIndex of OVERLAY_CHANNELS) {
    const refs = getOverlayRefs(channelIndex);
    if (refs.frequency && refs.frequency.dataset.editing === "1") return true;
  }
  return false;
}

function rfPointerDown(event) {
  const canvas = getRfEventCanvas(event);
  const rect = canvas.getBoundingClientRect();
  const plot = getRfCanvasPlot(canvas);
  const x = event.clientX - rect.left;
  const y = event.clientY - rect.top;
  const inPlot = canvas !== el.rfFrequencyCanvas && x >= plot.left && x <= plot.right && y >= plot.top && y <= plot.bottom;
  const inFrequencyBar = canvas === el.rfFrequencyCanvas || (x >= plot.left && x <= plot.right && y > plot.bottom);
  const dbmMode = canUsePermission("change_display") && canvas !== el.rfFrequencyCanvas ? getRfDbmDragMode(x, y, plot) : "";
  if (event.button === 0 && dbmMode) {
    state.rfDragging = true;
    state.rfDragMode = `dbm:${dbmMode}`;
    state.rfDbmDragMode = dbmMode;
    state.rfDbmDragStartY = y;
    const startDbmRange = normalizeDisplayDbmRange(floatValue(el.displayMin, state.activeDisplayMinDbm), floatValue(el.displayMax, state.activeDisplayMaxDbm));
    state.rfDbmStartMin = startDbmRange.minDb;
    state.rfDbmStartMax = startDbmRange.maxDb;
    setRfPointerCapture(event);
    return;
  }
  if (event.button === 2 && isZoomCentreMarkerHit(x, y, plot)) {
    event.preventDefault();
    if (!requireUiPermission("change_display")) return;
    resetZoomCentreToDds();
    return;
  }
  if (event.button === 0 && shouldShowZoomCentreMarker() && inFrequencyBar && isZoomCentreMarkerHit(x, y, plot)) {
    if (!requireUiPermission("change_display")) return;
    state.rfDragging = true;
    state.rfDragMode = "zoom-centre";
    state.isDraggingZoomCentre = true;
    state.isDraggingExistingZoomCentre = true;
    state.hasMovedZoomCentreDrag = false;
    state.hasRfDragLastFrequency = false;
        state.rfDragStartX = x;
    setRfPointerCapture(event);
    scheduleRender();
    return;
  }
  if (event.button === 0 && isInRfSplitResizeArea(x, y, plot, canvas)) {
    const barTop = canvas === el.rfFrequencyCanvas ? 0 : plot.bottom;
    const barHeight = Math.max(1, rect.height - barTop);
    state.rfSplitResizePointerOffsetPx = clamp(y - barTop, 0, Math.min(RF_FREQUENCY_BAR_MIN_HEIGHT, barHeight));
    state.rfDragging = true;
    state.rfDragMode = "split-resize";
    state.rfSplitResizeHover = true;
    setRfPointerCapture(event);
    setRfSpectrumSplitFromClientY(event.clientY);
    return;
  }
  if (event.button === 0 && shouldShowZoomCentreMarker() && inFrequencyBar) {
    if (!requireUiPermission("change_display")) return;
    state.rfDragging = true;
    state.rfDragMode = "zoom-centre";
    state.isDraggingZoomCentre = true;
    state.isDraggingExistingZoomCentre = false;
    state.hasMovedZoomCentreDrag = false;
    state.hasRfDragLastFrequency = false;
        state.rfDragStartX = x;
    setRfPointerCapture(event);
    setLocalZoomCentreFrequency(plot, x);
    return;
  }
  if (event.button === 2 && inFrequencyBar) {
    event.preventDefault();
    if (isDdsDragBlocked()) return;
    state.rfDragging = true;
    state.rfDragMode = "dds";
    state.rfDragStartX = x;
    state.rfDragStartCentreHz = getRfCenterFrequencyHz() || getRfTunedFrequencyHz() || intValue(el.frequency, 0);
    state.rfDragStartTunedHz = getRfTunedFrequencyHz() || getRfCenterFrequencyHz() || intValue(el.frequency, 0);
        if (!state.hasZoomCentreFrequency && state.rfDragStartCentreHz > 0) {
      state.zoomCentreFrequencyHz = state.rfDragStartCentreHz;
      state.hasZoomCentreFrequency = true;
      state.zoomCentreAnchorPosition = calculatePositionForCentreOffset(getRfFrequencySpanHz(), getSelectedDisplayFftSize(), state.displayZoomSlider, state.displayPanSlider, 0);
    }
    setRfPointerCapture(event);
    return;
  }
  if (isOverlayFrequencyEditActive() && inPlot) return;
  if (event.button === 2 && inPlot) {
    event.preventDefault();
    if (!requireUiPermission("change_frequency")) return;
    if (receiver() !== 0 || !state.splitEnabled || !shouldShowOverlayChannel(1)) return;
    const frequency = frequencyFromRfPointer(event, true);
    if (frequency <= 0) return;
    state.rfDragging = true;
    state.rfDragMode = "vfo";
    state.rfDragUseDirectVfoCommand = true;
    state.rfDragTargetChannel = 1;
    state.rfDragVfoPointerOffsetHz = 0;
    state.rfDragLastFrequencyHz = frequency;
    state.hasRfDragLastFrequency = true;
    state.rfDragStartX = x;
    state.rfDragStartCentreHz = getRfCenterFrequencyHz() || getRfTunedFrequencyHz() || intValue(el.frequency, 0);
    state.rfDragStartTunedHz = frequency;
    setRfPointerCapture(event);
    sendDirectVfoDragFrequency(frequency, false);
    return;
  }
  const filterDotHit = canUsePermission("change_rx_filter") && canvas !== el.rfFrequencyCanvas ? getRfFilterEdgeDotHit(x, y, plot) : "";
  if (event.button === 0 && inPlot && filterDotHit) {
    state.rfDragging = true;
    state.rfDragMode = "filter-edge";
    state.rfFilterDragEdge = filterDotHit;
    state.rfFilterHoverEdge = filterDotHit;
    setRfPointerCapture(event);
    updateRfFilterEdgeFromPointer(event, false);
    return;
  }
  if (event.button !== 0 || !inPlot) return;
  const vfoDragHit = getRfVfoDragHit(x, y, plot, shouldIncludeRfVfoFilterHit());
  const dragMode = state.isCtunEnabled || vfoDragHit ? "vfo" : "dds";
  if (!requireUiPermission("change_frequency")) return;
  if (dragMode === "dds" && isDdsDragBlocked()) return;
  state.rfDragging = true;
  state.rfDragMode = dragMode;
  state.rfDragTargetChannel = vfoDragHit ? vfoDragHit.channelIndex : 0;
  state.rfDragVfoPointerOffsetHz = vfoDragHit ? vfoDragHit.pointerOffsetHz : 0;
  state.rfDragLastFrequencyHz = 0;
  state.hasRfDragLastFrequency = false;
  state.rfDragStartX = x;
  state.rfDragStartCentreHz = getRfCenterFrequencyHz() || getRfTunedFrequencyHz() || intValue(el.frequency, 0);
  const pointerFrequency = Math.max(0, Math.round(frequencyFromRfPointer(event, false) || 0));
  if (state.rfDragMode === "dds") {
    state.rfDragStartTunedHz = getRfTunedFrequencyHz() || getRfCenterFrequencyHz() || intValue(el.frequency, 0);
  } else if (pointerFrequency > 0 && getCtunCwVisualShiftHz(state.rfDragTargetChannel)) {
    state.rfDragStartTunedHz = pointerFrequency;
  } else if (vfoDragHit) {
    state.rfDragStartTunedHz = getOverlayChannelTunedFrequencyHz(state.rfDragTargetChannel) || getRfTunedFrequencyHz() || getRfCenterFrequencyHz() || intValue(el.frequency, 0);
  } else {
    state.rfDragStartTunedHz = pointerFrequency > 0 ? pointerFrequency : Math.max(0, Math.round(getRfTunedFrequencyHz() || getRfCenterFrequencyHz() || intValue(el.frequency, 0)));
  }
  setRfPointerCapture(event);
  if (state.rfDragMode === "dds") {
    scheduleRender();
  } else if (!vfoDragHit) {
    tuneVfoFromRfPointer(event, false, true);
  } else {
    scheduleRender();
  }
}

function rfPointerMove(event) {
  const hoverCanvas = getRfEventCanvas(event);
  const activeCanvas = getRfActivePointerCanvas(event);
  const plot = getRfCanvasPlot(state.rfDragging ? activeCanvas : hoverCanvas);
  if (!state.rfDragging) {
    const rect = hoverCanvas.getBoundingClientRect();
    const x = event.clientX - rect.left;
    const y = event.clientY - rect.top;
    const mode = canUsePermission("change_display") && hoverCanvas !== el.rfFrequencyCanvas ? getRfDbmDragMode(x, y, plot) : "";
    const filterEdgeHit = canUsePermission("change_rx_filter") && hoverCanvas !== el.rfFrequencyCanvas ? getRfFilterEdgeHit(x, y, plot) : "";
    const filterDotHit = canUsePermission("change_rx_filter") && hoverCanvas !== el.rfFrequencyCanvas ? getRfFilterEdgeDotHit(x, y, plot) : "";
    const inSplitArea = isInRfSplitResizeArea(x, y, plot, hoverCanvas);
    const markerHit = canUsePermission("change_display") && shouldShowZoomCentreMarker() && isZoomCentreMarkerHit(x, y, plot);
    let nextCursor = "default";
    if (mode) nextCursor = "ns-resize";
    else if (filterDotHit) nextCursor = "ew-resize";
    else if (markerHit) nextCursor = "ew-resize";
    else if (inSplitArea) nextCursor = "ns-resize";
    else if (canUsePermission("change_display") && shouldShowZoomCentreMarker() && isInFrequencyBar(x, y, plot, hoverCanvas)) nextCursor = "ew-resize";
    else if (canUsePermission("change_frequency") && hoverCanvas !== el.rfFrequencyCanvas && getRfVfoDragHit(x, y, plot, shouldIncludeRfVfoFilterHit())) nextCursor = "ew-resize";
    else if (canUsePermission("change_frequency") && hoverCanvas !== el.rfFrequencyCanvas && !state.isCtunEnabled && !isDdsDragBlocked()) nextCursor = "ew-resize";
    else if (canUsePermission("change_frequency") && hoverCanvas !== el.rfFrequencyCanvas && state.isCtunEnabled) nextCursor = "ew-resize";
    if (state.rfDbmHoverMode !== mode || state.rfFilterHoverEdge !== filterEdgeHit || state.rfSplitResizeHover !== inSplitArea || hoverCanvas.style.cursor !== nextCursor) {
      state.rfDbmHoverMode = mode;
      state.rfFilterHoverEdge = filterEdgeHit;
      state.rfSplitResizeHover = inSplitArea;
      setRfCursor(nextCursor);
      scheduleRender();
    }
    return;
  }
  if (state.rfDragMode === "zoom-centre") {
    const rect = activeCanvas.getBoundingClientRect();
    const x = event.clientX - rect.left;
    if (!state.isDraggingExistingZoomCentre || x !== state.rfDragStartX) {
      state.hasMovedZoomCentreDrag = true;
      setLocalZoomCentreFrequency(plot, x);
    }
  } else if (state.rfDragMode === "split-resize") setRfSpectrumSplitFromClientY(event.clientY);
  else if (state.rfDragMode === "filter-edge") updateRfFilterEdgeFromPointer(event, false);
  else if (state.rfDragMode === "dds") dragDdsFromRfPointer(event, false);
  else if (state.rfDragMode.startsWith("dbm:")) dragRfDbmFromPointer(event, false);
  else if (state.rfDragUseDirectVfoCommand) dragDirectVfoFromRfPointer(event, false);
  else tuneVfoFromRfPointer(event, false);
}

function rfPointerUp(event) {
  if (!state.rfDragging) return;
  if (state.rfDragMode === "zoom-centre") {
    const canvas = getRfActivePointerCanvas(event);
    const rect = canvas.getBoundingClientRect();
    const plot = getRfCanvasPlot(canvas);
    const x = event.clientX - rect.left;
    if (!state.isDraggingExistingZoomCentre || state.hasMovedZoomCentreDrag) setLocalZoomCentreFrequency(plot, x, true);
  } else if (state.rfDragMode === "split-resize") {
    setRfSpectrumSplitFromClientY(event.clientY);
    persistSettings();
  } else if (state.rfDragMode === "filter-edge") updateRfFilterEdgeFromPointer(event, true);
  else if (state.rfDragMode === "dds") dragDdsFromRfPointer(event, true);
  else if (state.rfDragMode.startsWith("dbm:")) dragRfDbmFromPointer(event, true);
  else if (state.rfDragUseDirectVfoCommand) dragDirectVfoFromRfPointer(event, true);
  else tuneVfoFromRfPointer(event, true, true);
  state.rfDragging = false;
  state.rfDragMode = "";
  state.rfDragTargetChannel = 0;
  state.rfDragVfoPointerOffsetHz = 0;
  state.rfDragUseDirectVfoCommand = false;
  state.rfDbmDragMode = "";
  state.rfDbmHoverMode = "";
  state.rfFilterDragEdge = "";
  state.rfFilterHoverEdge = "";
  state.rfSplitResizeHover = false;
  state.isDraggingZoomCentre = false;
  state.isDraggingExistingZoomCentre = false;
  state.hasMovedZoomCentreDrag = false;
  state.rfDragLastFrequencyHz = 0;
  state.hasRfDragLastFrequency = false;
  state.rfDragStartTunedHz = 0;
  state.rfDragTargetChannel = 0;
  state.rfDragVfoPointerOffsetHz = 0;
  state.rfDragUseDirectVfoCommand = false;
  scheduleRender();
  releaseRfPointerCapture(event);
}

function rfPointerLeave() {
  if (state.rfDragging) return;
  if (!state.rfDbmHoverMode && !state.rfFilterHoverEdge && !state.rfSplitResizeHover && el.rfCanvas.style.cursor === "default" && (!el.rfFrequencyCanvas || el.rfFrequencyCanvas.style.cursor === "default") && (!el.rfWaterfallOverlay || el.rfWaterfallOverlay.style.cursor === "default")) return;
  state.rfDbmHoverMode = "";
  state.rfFilterHoverEdge = "";
  state.rfSplitResizeHover = false;
  setRfCursor("default");
  scheduleRender();
}

function rfWheel(event) {
  event.preventDefault();
  const canvas = getRfEventCanvas(event);
  const rect = canvas.getBoundingClientRect();
  const plot = getRfCanvasPlot(canvas);
  const x = event.clientX - rect.left;
  const y = event.clientY - rect.top;
  const steps = getWheelStepCount(event);
  const dbmMode = canUsePermission("change_display") && canvas !== el.rfFrequencyCanvas ? getRfDbmDragMode(x, y, plot) : "";
  if (dbmMode) {
    adjustRfDbmBySteps(dbmMode, steps);
    return;
  }
  if (isInFrequencyBar(x, y, plot, canvas)) {
    raiseDisplayZoomChanged(steps);
    return;
  }
  if (x < plot.left || x > plot.right || y < plot.top || y > plot.bottom) return;
  const channelIndex = channel();
  const tunedFrequencyHz = getPendingRfWheelTuneFrequency(channelIndex) || getRfTunedFrequencyHz();
  if (!tunedFrequencyHz) return;
  if (!requireUiPermission("change_frequency")) return;
  const next = steppedFrequencyBySteps(tunedFrequencyHz, steps);
  const useCtunCwVisualCommand = getCtunCwVisualShiftHz(channelIndex) !== 0;
  const commandFrequency = useCtunCwVisualCommand ? applyCtunCwVisualShift(next, channelIndex) : next;
  setPendingRfWheelTuneFrequency(channelIndex, next);
  queueTune(commandFrequency, true, "vfo", channelIndex, true, useCtunCwVisualCommand);
}

function rfDoubleClick(event) {
  const canvas = getRfEventCanvas(event);
  const rect = canvas.getBoundingClientRect();
  const plot = getRfCanvasPlot(canvas);
  const x = event.clientX - rect.left;
  const y = event.clientY - rect.top;
  if (event.button !== 0 || !isZoomCentreMarkerHit(x, y, plot)) return;
  centreZoomCentreMarker();
}

function tuneVfoFromRfPointer(event, isFinal, forceRaise = false) {
  if (!requireUiPermission("change_frequency")) return;
  const canvas = getRfActivePointerCanvas(event);
  const rect = canvas.getBoundingClientRect();
  const plot = getRfCanvasPlot(canvas);
  const x = event.clientX - rect.left;
  if (x === state.rfDragStartX && !state.hasRfDragLastFrequency && state.rfDragVfoPointerOffsetHz !== 0 && getCtunCwVisualShiftHz(state.rfDragTargetChannel)) return;
  const span = getRfFrequencySpanHz();
  if (!span) return;
  const startTuned = state.rfDragStartTunedHz || getRfTunedFrequencyHz();
  const startCentre = state.rfDragStartCentreHz || getRfCenterFrequencyHz();
  if (!startTuned || !startCentre) return;
  const visibleWidthHz = getVisibleRfWidthHz(span, startCentre);
  const deltaHz = Math.round((x - state.rfDragStartX) * visibleWidthHz / Math.max(1, plot.width));
  const frequency = steppedFrequencyFromDrag(startTuned, deltaHz);
  if (!forceRaise && state.hasRfDragLastFrequency && state.rfDragLastFrequencyHz === frequency && !isFinal) return;
  state.rfDragLastFrequencyHz = frequency;
  state.hasRfDragLastFrequency = true;
  queueTune(frequency, isFinal, "vfo", state.rfDragTargetChannel);
}

function sendDirectVfoDragFrequency(frequencyHz, isFinal) {
  const channelIndex = Number.isFinite(state.rfDragTargetChannel) ? state.rfDragTargetChannel : 1;
  const frequency = Math.max(0, Math.round(Number(frequencyHz) || 0));
  const commandFrequency = getCtunCwVisualShiftHz(channelIndex) !== 0 ? removeCtunCwVisualShift(frequency, channelIndex) : frequency;
  const frequencyState = getServerDisplayFrequencyState(channelIndex);
  const ddsHz = frequencyState.hasDds ? frequencyState.ddsHz : (state.rfDragStartCentreHz || getRfCenterFrequencyHz() || commandFrequency);
  const ifOffsetHz = Math.round(commandFrequency - ddsHz);
  setFrequencyDragOverride("vfo", channelIndex, ddsHz, commandFrequency, ifOffsetHz, isFinal ? RF_FREQUENCY_DRAG_RELEASE_HOLDOFF_MS : 0);
  sendGadgetVfoFrequency(commandFrequency, channelIndex);
}

function dragDirectVfoFromRfPointer(event, isFinal) {
  if (!requireUiPermission("change_frequency")) return;
  const canvas = getRfActivePointerCanvas(event);
  const rect = canvas.getBoundingClientRect();
  const plot = getRfCanvasPlot(canvas);
  const x = event.clientX - rect.left;
  if (isFinal && x === state.rfDragStartX && state.hasRfDragLastFrequency && state.rfDragLastFrequencyHz === state.rfDragStartTunedHz) return;
  const span = getRfFrequencySpanHz();
  if (!span) return;
  const startTuned = state.rfDragStartTunedHz || frequencyFromRfPointer(event, true);
  const startCentre = state.rfDragStartCentreHz || getRfCenterFrequencyHz();
  if (!startTuned || !startCentre) return;
  const visibleWidthHz = getVisibleRfWidthHz(span, startCentre);
  const deltaHz = Math.round((x - state.rfDragStartX) * visibleWidthHz / Math.max(1, plot.width));
  const frequency = steppedFrequencyFromDrag(startTuned, deltaHz);
  if (state.hasRfDragLastFrequency && state.rfDragLastFrequencyHz === frequency && !isFinal) return;
  state.rfDragLastFrequencyHz = frequency;
  state.hasRfDragLastFrequency = true;
  sendDirectVfoDragFrequency(frequency, isFinal);
}

function dragDdsFromRfPointer(event, isFinal) {
  if (!requireUiPermission("change_frequency")) return;
  const canvas = getRfActivePointerCanvas(event);
  const rect = canvas.getBoundingClientRect();
  const plot = getRfCanvasPlot(canvas);
  const x = event.clientX - rect.left;
  const span = getRfFrequencySpanHz();
  if (!span) return;
  const startCentre = state.rfDragStartCentreHz || getRfCenterFrequencyHz();
  if (!startCentre) return;
  const visibleWidthHz = getVisibleRfWidthHz(span, startCentre);
  const deltaHz = Math.round((x - state.rfDragStartX) * visibleWidthHz / Math.max(1, plot.width));
  const nextCentre = steppedFrequencyFromDrag(startCentre, -deltaHz);
  if (!state.hasRfDragLastFrequency && !isFinal && x === state.rfDragStartX) return;
  if (state.hasRfDragLastFrequency && state.rfDragLastFrequencyHz === nextCentre && !isFinal) return;
  state.rfDragLastFrequencyHz = nextCentre;
  state.hasRfDragLastFrequency = true;
  queueTune(nextCentre, isFinal, "dds");
}

function getRfDbmDragMode(x, y, plot) {
  if (isRfSpectrumPlotHidden()) return "";
  const scaleWidth = plot.left > 0 ? plot.left : getRfScaleLeftCssWidth();
  if (x < 0 || x > scaleWidth || y < plot.top - 14 || y > plot.bottom + 14) return "";
  const relativeY = (y - plot.top) / Math.max(1, plot.height);
  const previous = state.rfDbmDragMode || state.rfDbmHoverMode || "";
  if (previous === "max") {
    if (relativeY <= 0.30) return "max";
  } else if (relativeY <= 0.24) {
    return "max";
  }
  if (previous === "min") {
    if (relativeY >= 0.70) return "min";
  } else if (relativeY >= 0.76) {
    return "min";
  }
  return "both";
}

function dragRfDbmFromPointer(event, isFinal) {
  const plot = getCssPlotBounds(el.rfCanvas, false);
  const span = Math.max(5, state.rfDbmStartMax - state.rfDbmStartMin);
  const deltaDb = (state.rfDbmDragStartY - (event.clientY - el.rfCanvas.getBoundingClientRect().top)) * span / Math.max(1, plot.height);
  let minDb = state.rfDbmStartMin;
  let maxDb = state.rfDbmStartMax;
  if (state.rfDbmDragMode === "max") {
    maxDb = Math.min(200, Math.max(minDb + 5, state.rfDbmStartMax - deltaDb));
  } else if (state.rfDbmDragMode === "min") {
    minDb = Math.max(-200, Math.min(maxDb - 5, state.rfDbmStartMin - deltaDb));
  } else {
    const shift = clamp(-deltaDb, -200 - state.rfDbmStartMin, 200 - state.rfDbmStartMax);
    minDb = state.rfDbmStartMin + shift;
    maxDb = state.rfDbmStartMax + shift;
  }
  sendDisplayDbmRangeCommandOnly(minDb, maxDb, isFinal);
}

function adjustRfDbmBySteps(mode, steps) {
  if (!requireUiPermission("change_display")) return;
  if (!mode || steps === 0) return;
  const startRange = normalizeDisplayDbmRange(floatValue(el.displayMin, state.activeDisplayMinDbm), floatValue(el.displayMax, state.activeDisplayMaxDbm));
  const startMinDb = startRange.minDb;
  const startMaxDb = startRange.maxDb;
  let minDb = startMinDb;
  let maxDb = startMaxDb;
  const deltaDb = steps;
  if (mode === "max") {
    maxDb = startMaxDb - deltaDb;
    if (maxDb < startMinDb + 5) maxDb = startMinDb + 5;
    if (maxDb > 200) maxDb = 200;
  } else if (mode === "min") {
    minDb = startMinDb - deltaDb;
    if (minDb > startMaxDb - 5) minDb = startMaxDb - 5;
    if (minDb < -200) minDb = -200;
  } else {
    const shift = clamp(-deltaDb, -200 - startMinDb, 200 - startMaxDb);
    minDb = startMinDb + shift;
    maxDb = startMaxDb + shift;
  }
  sendDisplayDbmRangeCommandOnly(minDb, maxDb, true);
}

function frequencyToRfX(frequencyHz, span, centreHz, plot) {
  const startOffset = getRfStartOffsetHz(span);
  const plotStartHz = centreHz + startOffset;
  return plot.left + ((frequencyHz - plotStartHz) / Math.max(1, span)) * plot.width;
}

function frequencyFromRfPointer(event, clampToPlot = true) {
  const canvas = getRfActivePointerCanvas(event);
  const rect = canvas.getBoundingClientRect();
  const plot = getRfCanvasPlot(canvas);
  const rawRatio = (event.clientX - rect.left - plot.left) / Math.max(1, plot.width);
  const ratio = clampToPlot ? clamp(rawRatio, 0, 1) : rawRatio;
  const span = getRfFrequencySpanHz();
  if (!span) return 0;
  const centre = getRfCenterFrequencyHz();
  if (!centre) return 0;
  const startOffset = getRfStartOffsetHz(span);
  return Math.max(0, Math.round(centre + startOffset + ratio * span));
}
;
"use strict";

function positionBandPopup(channelIndex) {
  const refs = getOverlayRefs(channelIndex);
  const bandButton = getOverlayBandButton(channelIndex);
  if (!refs.panel || !refs.bandPopup || !bandButton) return;
  const panelRect = refs.panel.getBoundingClientRect();
  const buttonRect = bandButton.getBoundingClientRect();
  const popupWidth = refs.bandPopup.offsetWidth || 188;
  let left = Math.round(buttonRect.left - panelRect.left);
  const top = Math.round(buttonRect.bottom - panelRect.top + 5);
  left = clamp(left, 6, Math.max(6, Math.round(panelRect.width - popupWidth - 6)));
  refs.panel.style.setProperty("--band-popup-left", `${left}px`);
  refs.panel.style.setProperty("--band-popup-top", `${top}px`);
}

function hideAllBandPopups() {
  hideOverlayPopups("band");
}

function toggleBandPopup(channelIndex, event) {
  toggleConfiguredOverlayPopup("band", channelIndex, event);
}

function getOverlayPopupSuppressKey(kind, channelIndex) {
  return `${kind}:${channelIndex}`;
}

function toggleOverlayPopupFromPointer(kind, channelIndex, event, toggleFunction) {
  if (!isPrimaryOverlayPointerEvent(event)) return;
  state.overlayPopupClickSuppressUntilAt[getOverlayPopupSuppressKey(kind, channelIndex)] = performance.now() + 450;
  toggleFunction(channelIndex, event);
}

function toggleOverlayPopupFromClick(kind, channelIndex, event, toggleFunction) {
  const key = getOverlayPopupSuppressKey(kind, channelIndex);
  if (state.overlayPopupClickSuppressUntilAt[key] && performance.now() < state.overlayPopupClickSuppressUntilAt[key]) {
    if (event) stopOverlayPointerEvent(event);
    return;
  }
  toggleFunction(channelIndex, event);
}

function afterOverlayPopupShown(positionFunction, channelIndex) {
  positionFunction(channelIndex);
  requestAnimationFrame(() => positionFunction(channelIndex));
}

const OVERLAY_POPUP_CONFIG = {
  mode: { popup: "modePopup", active: "modeText", sync: syncRfOverlayModeOptions, position: positionModePopup },
  band: { popup: "bandPopup", activeGetter: getOverlayBandButton, sync: syncRfOverlayBandOptions, position: positionBandPopup },
  agc: { popup: "agcPopup", active: "agcButton", sync: syncRfOverlayAgcOptions, position: positionAgcPopup },
  audio: { popup: "audioPopup", active: "audioButton", sync: syncRfOverlayAudioOptions, position: positionAudioPopup },
  dsp: { popup: "dspPopup", active: "dspButton", sync: syncRfOverlayDspOptions, position: positionDspPopup },
  step: { popup: "stepPopup", active: "stepButton", sync: syncRfOverlayStepOptions, position: positionStepPopup, permission: "change_frequency" }
};

function getOverlayPopupConfig(kind) {
  return OVERLAY_POPUP_CONFIG[kind] || null;
}

function getOverlayPopupNode(refs, config) {
  return refs && config ? refs[config.popup] : null;
}

function getOverlayPopupActiveNode(refs, config, channelIndex) {
  if (!refs || !config) return null;
  if (config.activeGetter) return config.activeGetter(channelIndex);
  return refs[config.active] || null;
}

function hideOverlayPopup(kind, channelIndex) {
  const config = getOverlayPopupConfig(kind);
  const refs = getOverlayRefs(channelIndex);
  const popup = getOverlayPopupNode(refs, config);
  const activeNode = getOverlayPopupActiveNode(refs, config, channelIndex);
  if (popup) popup.hidden = true;
  if (activeNode) activeNode.classList.remove("active");
}

function hideOverlayPopups(kind) {
  for (const channelIndex of OVERLAY_CHANNELS) hideOverlayPopup(kind, channelIndex);
}

function hideAllOverlayPopups() {
  for (const kind of Object.keys(OVERLAY_POPUP_CONFIG)) hideOverlayPopups(kind);
}

function hideOverlayPopupsForChannel(channelIndex) {
  for (const kind of Object.keys(OVERLAY_POPUP_CONFIG)) hideOverlayPopup(kind, channelIndex);
}

function isOverlayPopupOpen(kind, channelIndex) {
  const config = getOverlayPopupConfig(kind);
  const popup = getOverlayPopupNode(getOverlayRefs(channelIndex), config);
  return !!popup && !popup.hidden;
}

function positionOpenOverlayPopups(channelIndex) {
  for (const kind of Object.keys(OVERLAY_POPUP_CONFIG)) {
    const config = getOverlayPopupConfig(kind);
    if (!config || !config.position || !isOverlayPopupOpen(kind, channelIndex)) continue;
    config.position(channelIndex);
  }
}

function toggleConfiguredOverlayPopup(kind, channelIndex, event) {
  if (event) stopOverlayPointerEvent(event);
  const config = getOverlayPopupConfig(kind);
  if (!config) return;
  if (config.permission && !requireUiPermission(config.permission)) return;
  const refs = getOverlayRefs(channelIndex);
  const popup = getOverlayPopupNode(refs, config);
  const activeNode = getOverlayPopupActiveNode(refs, config, channelIndex);
  if (!popup || !activeNode) return;
  if (config.sync) config.sync(channelIndex, true);
  const show = popup.hidden;
  hideAllOverlayPopups();
  popup.hidden = !show;
  activeNode.classList.toggle("active", show);
  if (show && config.position) afterOverlayPopupShown(config.position, channelIndex);
}

function hideAllStepPopups() {
  hideOverlayPopups("step");
}

function toggleStepPopup(channelIndex, event) {
  toggleConfiguredOverlayPopup("step", channelIndex, event);
}

function hideAllModePopups() {
  hideOverlayPopups("mode");
}

function hideAllAgcPopups() {
  hideOverlayPopups("agc");
}

function hideAllAudioPopups() {
  hideOverlayPopups("audio");
}

function hideAllDspPopups() {
  hideOverlayPopups("dsp");
}

function toggleModePopup(channelIndex, event) {
  toggleConfiguredOverlayPopup("mode", channelIndex, event);
}

function toggleModePopupFromPointer(channelIndex, event) {
  toggleOverlayPopupFromPointer("mode", channelIndex, event, toggleModePopup);
}

function toggleModePopupFromClick(channelIndex, event) {
  toggleOverlayPopupFromClick("mode", channelIndex, event, toggleModePopup);
}

function toggleBandPopupFromPointer(channelIndex, event) {
  toggleOverlayPopupFromPointer("band", channelIndex, event, toggleBandPopup);
}

function toggleBandPopupFromClick(channelIndex, event) {
  toggleOverlayPopupFromClick("band", channelIndex, event, toggleBandPopup);
}

function toggleAgcPopupFromClick(channelIndex, event) {
  toggleOverlayPopupFromClick("agc", channelIndex, event, toggleAgcPopup);
}

function toggleAgcPopupFromPointer(channelIndex, event) {
  toggleOverlayPopupFromPointer("agc", channelIndex, event, toggleAgcPopup);
}

function toggleAudioPopupFromClick(channelIndex, event) {
  toggleOverlayPopupFromClick("audio", channelIndex, event, toggleAudioPopup);
}

function toggleAudioPopupFromPointer(channelIndex, event) {
  toggleOverlayPopupFromPointer("audio", channelIndex, event, toggleAudioPopup);
}

function toggleDspPopupFromClick(channelIndex, event) {
  toggleOverlayPopupFromClick("dsp", channelIndex, event, toggleDspPopup);
}

function toggleDspPopupFromPointer(channelIndex, event) {
  toggleOverlayPopupFromPointer("dsp", channelIndex, event, toggleDspPopup);
}

function toggleStepPopupFromPointer(channelIndex, event) {
  toggleOverlayPopupFromPointer("step", channelIndex, event, toggleStepPopup);
}

function toggleStepPopupFromClick(channelIndex, event) {
  toggleOverlayPopupFromClick("step", channelIndex, event, toggleStepPopup);
}
;
"use strict";

state.displayDecoder = new DisplayDecoder();
state.opusDecoder = new WebCodecsOpusDecoder();
state.txOpusEncoder = new WebCodecsOpusEncoder();
state.audioRing = new RingBuffer(262144);
state.iqRing = new ComplexRingBuffer(262144);
state.audioAnalyzer = new SpectrumAnalyzer(false);
state.iqAnalyzer = new SpectrumAnalyzer(true);
state.audioOut = new BrowserAudioOutput();
initialiseSideMeterImage();

buildBandplanConfigControls();
buildViewOptionsControls();
initialiseAudioSettingMaps();
initialiseDisplaySettingCommands();
restoreSettings();
discoverTciEndpoint(); // MW0LGE(ai)
buildFilterPresetControls();
syncDebugRibbonVisibility(false);
applySideGroupSplitLayout();
applyAudioProfileControls(false);
applyRfSpectrumSplitLayout();
applyDbmRangeForActiveBandLocally(true);
syncAudioControlsToCSharp();
syncRfControlsToCSharp();
syncConnectionControlsToCSharp();
refreshPermissionUi();
hookEvents();
updateRfTitle();
setStatus("Disconnected");
setInterval(sendRoundTripProbeIfDue, Math.max(250, Math.round(ROUND_TRIP_PROBE_INTERVAL_MS / 2)));
;
