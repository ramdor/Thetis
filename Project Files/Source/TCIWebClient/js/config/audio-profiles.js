/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

"use strict";

const AUDIO_NETWORK_PROFILES = {
      instant: { startMs: 45, maxMs: 180, capacityMs: 250 },
      low: { startMs: 60, maxMs: 220, capacityMs: 320 },
      balanced: { startMs: 140, maxMs: 450, capacityMs: 650 },
      internet: { startMs: 220, maxMs: 800, capacityMs: 1100 },
      weak: { startMs: 450, maxMs: 1500, capacityMs: 1800 }
    };
