/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

"use strict";

document.getElementById("licenceLink").addEventListener("click", (event) => {
  const modal = document.getElementById("licenceModal");
  if (!modal || !modal.showModal) return;
  event.preventDefault();
  modal.showModal();
});
