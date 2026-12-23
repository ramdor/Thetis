/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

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
