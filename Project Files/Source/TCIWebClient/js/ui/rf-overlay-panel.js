/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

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
