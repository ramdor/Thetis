/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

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
