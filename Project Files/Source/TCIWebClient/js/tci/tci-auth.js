/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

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

