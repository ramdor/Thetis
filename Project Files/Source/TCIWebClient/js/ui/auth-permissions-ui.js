/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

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
