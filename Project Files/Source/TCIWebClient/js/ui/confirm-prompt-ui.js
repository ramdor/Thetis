/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

"use strict";

let confirmPromptElements = null;
let confirmPromptPreviousFocus = null;
let confirmPromptYesCallback = null;
let confirmPromptNoCallback = null;

function getConfirmPromptElements() {
  if (confirmPromptElements) return confirmPromptElements;
  const modal = document.createElement("div");
  modal.id = "confirmPromptModal";
  modal.className = "confirm-prompt-modal";
  modal.hidden = true;
  modal.setAttribute("role", "dialog");
  modal.setAttribute("aria-modal", "true");
  modal.setAttribute("aria-labelledby", "confirmPromptTitle");
  modal.setAttribute("aria-describedby", "confirmPromptMessage");
  const card = document.createElement("div");
  card.className = "confirm-prompt-card";
  card.tabIndex = -1;
  const main = document.createElement("div");
  main.className = "confirm-prompt-main";
  const icon = document.createElement("img");
  icon.className = "confirm-prompt-icon";
  icon.src = "question.png";
  icon.alt = "";
  icon.setAttribute("aria-hidden", "true");
  icon.addEventListener("error", () => {
    icon.hidden = true;
  });
  const textWrap = document.createElement("div");
  const title = document.createElement("h2");
  title.id = "confirmPromptTitle";
  title.className = "confirm-prompt-title";
  title.textContent = "Confirm action";
  const message = document.createElement("p");
  message.id = "confirmPromptMessage";
  message.className = "confirm-prompt-message";
  textWrap.appendChild(title);
  textWrap.appendChild(message);
  main.appendChild(icon);
  main.appendChild(textWrap);
  const actions = document.createElement("div");
  actions.className = "confirm-prompt-actions";
  const yesButton = document.createElement("button");
  yesButton.type = "button";
  yesButton.className = "confirm-prompt-yes";
  yesButton.textContent = "Yes";
  const noButton = document.createElement("button");
  noButton.type = "button";
  noButton.className = "confirm-prompt-no";
  noButton.textContent = "No";
  actions.appendChild(yesButton);
  actions.appendChild(noButton);
  card.appendChild(main);
  card.appendChild(actions);
  modal.appendChild(card);
  document.body.appendChild(modal);
  yesButton.addEventListener("click", () => closeConfirmPrompt(true));
  noButton.addEventListener("click", () => closeConfirmPrompt(false));
  modal.addEventListener("pointerdown", (event) => {
    if (card.contains(event.target)) return;
    event.preventDefault();
    event.stopPropagation();
    noButton.focus();
  });
  confirmPromptElements = { modal, card, title, message, yesButton, noButton };
  return confirmPromptElements;
}

function handleConfirmPromptDocumentPointer(event) {
  const refs = getConfirmPromptElements();
  if (refs.modal.hidden || refs.modal.contains(event.target)) return;
  event.preventDefault();
  event.stopPropagation();
}

function handleConfirmPromptKeydown(event) {
  const refs = getConfirmPromptElements();
  if (refs.modal.hidden) return;
  if (event.key === "Escape") {
    event.preventDefault();
    closeConfirmPrompt(false);
    return;
  }
  if (event.key !== "Tab") return;
  const focusable = [refs.yesButton, refs.noButton];
  const index = focusable.indexOf(document.activeElement);
  if (event.shiftKey && index <= 0) {
    event.preventDefault();
    focusable[focusable.length - 1].focus();
  } else if (!event.shiftKey && index === focusable.length - 1) {
    event.preventDefault();
    focusable[0].focus();
  }
}

function closeConfirmPrompt(confirmed) {
  const refs = getConfirmPromptElements();
  const callback = confirmed ? confirmPromptYesCallback : confirmPromptNoCallback;
  refs.modal.hidden = true;
  document.body.classList.remove("confirm-prompt-open");
  document.removeEventListener("keydown", handleConfirmPromptKeydown, true);
  document.removeEventListener("pointerdown", handleConfirmPromptDocumentPointer, true);
  confirmPromptYesCallback = null;
  confirmPromptNoCallback = null;
  if (confirmPromptPreviousFocus && typeof confirmPromptPreviousFocus.focus === "function") {
    confirmPromptPreviousFocus.focus();
  }
  confirmPromptPreviousFocus = null;
  if (typeof callback === "function") callback();
}

function showYesNoPrompt(message, yesCallback, noCallback) {
  const refs = getConfirmPromptElements();
  confirmPromptPreviousFocus = document.activeElement;
  confirmPromptYesCallback = yesCallback;
  confirmPromptNoCallback = noCallback;
  refs.message.textContent = message;
  refs.modal.hidden = false;
  document.body.classList.add("confirm-prompt-open");
  document.addEventListener("keydown", handleConfirmPromptKeydown, true);
  document.addEventListener("pointerdown", handleConfirmPromptDocumentPointer, true);
  refs.yesButton.focus();
}
