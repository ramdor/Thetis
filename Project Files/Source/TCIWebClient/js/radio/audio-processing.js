/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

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
