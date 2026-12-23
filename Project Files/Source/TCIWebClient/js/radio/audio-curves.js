/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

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
