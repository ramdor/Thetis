/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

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
