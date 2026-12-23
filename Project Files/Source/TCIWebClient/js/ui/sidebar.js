/*
 * Thetis Remote Web Client
 * Copyright (c) 2026 Richard Samphire, MW0LGE
 * Licensed under the same terms as Thetis. See LICENSE.txt.
 */

"use strict";

function getSideControlsNode() {
  return el.sideTopList;
}

function getSidePanelConfig(side) {
  if (side === "left") {
    return {
      side: "left",
      panel: el.leftSideControls,
      toggle: el.leftSideControlsToggle,
      topList: el.sideLeftTopList,
      bottomList: el.sideLeftBottomList,
      splitter: el.sideLeftGroupSplitter,
      collapsedKey: "leftSideControlsCollapsed",
      appClass: "left-side-controls-collapsed",
      splitKey: "sideLeftSplitPercent",
      topSoloKey: "sideLeftTopSoloMode",
      bottomSoloKey: "sideLeftBottomSoloMode",
      topOrderKey: "sideLeftTopGroupOrder",
      bottomOrderKey: "sideLeftBottomGroupOrder",
      expandedLabel: "Collapse left controls",
      collapsedLabel: "Expand left controls"
    };
  }
  return {
    side: "right",
    panel: el.rightSideControls,
    toggle: el.sideControlsToggle,
    topList: el.sideTopList,
    bottomList: el.sideBottomList,
    splitter: el.sideGroupSplitter,
    collapsedKey: "sideControlsCollapsed",
    appClass: "side-controls-collapsed",
    splitKey: "sideSplitPercent",
    topSoloKey: "sideTopSoloMode",
    bottomSoloKey: "sideBottomSoloMode",
    topOrderKey: "sideTopGroupOrder",
    bottomOrderKey: "sideBottomGroupOrder",
    expandedLabel: "Collapse controls",
    collapsedLabel: "Expand controls"
  };
}

function getSidePanelConfigs() {
  return [getSidePanelConfig("left"), getSidePanelConfig("right")].filter((config) => config.panel);
}

function applySidePanelCollapsedState(side, collapsed) {
  const config = getSidePanelConfig(side);
  if (!config) return;
  state[config.collapsedKey] = !!collapsed;
  if (el.app) el.app.classList.toggle(config.appClass, state[config.collapsedKey]);
  if (config.toggle) {
    const label = state[config.collapsedKey] ? config.collapsedLabel : config.expandedLabel;
    config.toggle.setAttribute("aria-expanded", state[config.collapsedKey] ? "false" : "true");
    config.toggle.setAttribute("aria-label", label);
    config.toggle.title = label;
  }
  refreshSideMeterFloatingLayout();
}

function applySideControlsCollapsedState(collapsed) {
  applySidePanelCollapsedState("right", collapsed);
}

function applyLeftSideControlsCollapsedState(collapsed) {
  applySidePanelCollapsedState("left", collapsed);
}

function toggleSidePanelControls(side) {
  const config = getSidePanelConfig(side);
  if (!config) return;
  applySidePanelCollapsedState(side, !state[config.collapsedKey]);
  persistSettings();
  scheduleRender(RENDER_DIRTY_ALL);
}

function toggleSideControls() {
  toggleSidePanelControls("right");
}

function toggleLeftSideControls() {
  toggleSidePanelControls("left");
}

function setupSideControlsToggle() {
  if (el.sideControlsToggle) el.sideControlsToggle.addEventListener("click", toggleSideControls);
  if (el.leftSideControlsToggle) el.leftSideControlsToggle.addEventListener("click", toggleLeftSideControls);
  applySideControlsCollapsedState(state.sideControlsCollapsed);
  applyLeftSideControlsCollapsedState(state.leftSideControlsCollapsed);
}

function getSideListNodes() {
  const lists = [];
  getSidePanelConfigs().forEach((config) => {
    if (config.topList) lists.push(config.topList);
    if (config.bottomList) lists.push(config.bottomList);
  });
  return lists;
}

function isSideGroupNode(node) {
  return !!node && node.nodeType === 1 && node.classList.contains("side-group-item") && !!node.id;
}

function getSideGroupNodes() {
  const groups = [];
  getSideListNodes().forEach((list) => {
    Array.from(list.children).forEach((node) => {
      if (isSideGroupNode(node)) groups.push(node);
    });
  });
  if (el.sideMeterView && groups.indexOf(el.sideMeterView) < 0) groups.push(el.sideMeterView);
  return groups;
}

function getSideGroupOrderForList(list) {
  if (!list) return [];
  return Array.from(list.children).filter(isSideGroupNode).map((node) => node.id);
}

function persistSideGroupOrders(settings) {
  getSidePanelConfigs().forEach((config) => {
    settings[config.topOrderKey] = getSideGroupOrderForList(config.topList);
    settings[config.bottomOrderKey] = getSideGroupOrderForList(config.bottomList);
  });
}

function applySideGroupOrderToList(list, order) {
  if (!list || !Array.isArray(order)) return;
  order.forEach((id) => {
    const node = document.getElementById(id);
    if (isSideGroupNode(node)) list.appendChild(node);
  });
}

function getSideGroupOrderSettings(settingsOrTopOrder, bottomOrder) {
  if (settingsOrTopOrder && !Array.isArray(settingsOrTopOrder)) return settingsOrTopOrder;
  return { sideTopGroupOrder: settingsOrTopOrder, sideBottomGroupOrder: bottomOrder };
}

function applySideGroupOrders(settingsOrTopOrder, bottomOrder) {
  const settings = getSideGroupOrderSettings(settingsOrTopOrder, bottomOrder);
  getSidePanelConfigs().forEach((config) => {
    applySideGroupOrderToList(config.topList, settings[config.topOrderKey]);
    applySideGroupOrderToList(config.bottomList, settings[config.bottomOrderKey]);
  });
  placeDefaultViewOptionsPosition(settings);
  // MW0LGE(ai) Place the new group next to TX Control on first use, including saved layouts.
  const processing = $("sectionAudioProcessing");
  const tx = $("sectionTxControl");
  if (processing && tx && !isSideGroupStoredInOrders(processing.id, settings)) tx.after(processing);
}

function isSideGroupStoredInOrders(groupId, settings) {
  if (!groupId || !settings) return false;
  for (const config of getSidePanelConfigs()) {
    if (Array.isArray(settings[config.topOrderKey]) && settings[config.topOrderKey].indexOf(groupId) >= 0) return true;
    if (Array.isArray(settings[config.bottomOrderKey]) && settings[config.bottomOrderKey].indexOf(groupId) >= 0) return true;
  }
  return false;
}

function placeDefaultViewOptionsPosition(settings) {
  const group = document.getElementById("sectionViewOptions");
  const display = document.getElementById("sectionDisplay");
  if (!group || !display) return;
  if (isSideGroupStoredInOrders(group.id, settings)) return;
  const list = getSideListForGroup(display) || el.sideTopList;
  if (!list) return;
  list.insertBefore(group, display.nextSibling);
}

function applySideGroupSplitLayout(side = "") {
  if (!side) {
    getSidePanelConfigs().forEach((config) => applySideGroupSplitLayout(config.side));
    return;
  }
  const config = getSidePanelConfig(side);
  if (!config || !config.panel) return;
  const percent = clamp(Number(state[config.splitKey]) || 66.666, 15, 85);
  state[config.splitKey] = percent;
  config.panel.style.setProperty("--side-top-fr", `${percent.toFixed(3)}fr`);
  config.panel.style.setProperty("--side-bottom-fr", `${(100 - percent).toFixed(3)}fr`);
  if (config.splitter) config.splitter.setAttribute("aria-valuenow", percent.toFixed(0));
}

function setupSideGroupSplitterForConfig(config) {
  if (!config || !config.splitter || !config.panel) return;
  config.splitter.addEventListener("pointerdown", (event) => {
    if (event.button !== 0) return;
    const panelRect = config.panel.getBoundingClientRect();
    const splitterRect = config.splitter.getBoundingClientRect();
    const availablePixels = Math.max(1, panelRect.height - splitterRect.height);
    const minimumPixels = 80;
    const maximumTopPixels = Math.max(minimumPixels, availablePixels - minimumPixels);
    const applyFromClientY = (clientY) => {
      const topPixels = clamp(clientY - panelRect.top - splitterRect.height / 2, minimumPixels, maximumTopPixels);
      state[config.splitKey] = clamp((topPixels / availablePixels) * 100, 15, 85);
      applySideGroupSplitLayout(config.side);
      scheduleRender(RENDER_DIRTY_ALL);
    };
    const pointerMove = (moveEvent) => {
      moveEvent.preventDefault();
      applyFromClientY(moveEvent.clientY);
    };
    const pointerEnd = (endEvent) => {
      document.removeEventListener("pointermove", pointerMove);
      document.removeEventListener("pointerup", pointerEnd);
      document.removeEventListener("pointercancel", pointerEnd);
      config.splitter.classList.remove("dragging");
      if (endEvent && endEvent.pointerId !== undefined && config.splitter.releasePointerCapture) {
        try { config.splitter.releasePointerCapture(endEvent.pointerId); } catch {
        }
      }
      persistSettings();
      scheduleRender(RENDER_DIRTY_ALL);
    };
    event.preventDefault();
    config.splitter.classList.add("dragging");
    if (config.splitter.setPointerCapture) config.splitter.setPointerCapture(event.pointerId);
    applyFromClientY(event.clientY);
    document.addEventListener("pointermove", pointerMove);
    document.addEventListener("pointerup", pointerEnd);
    document.addEventListener("pointercancel", pointerEnd);
  });
  config.splitter.addEventListener("keydown", (event) => {
    let delta = 0;
    if (event.key === "ArrowUp") delta = -2;
    else if (event.key === "ArrowDown") delta = 2;
    else if (event.key === "Home") state[config.splitKey] = 15;
    else if (event.key === "End") state[config.splitKey] = 85;
    else return;
    if (delta) state[config.splitKey] = clamp(state[config.splitKey] + delta, 15, 85);
    event.preventDefault();
    applySideGroupSplitLayout(config.side);
    persistSettings();
    scheduleRender(RENDER_DIRTY_ALL);
  });
}

function setupSideGroupSplitter() {
  getSidePanelConfigs().forEach(setupSideGroupSplitterForConfig);
}

function getDragAfterSideGroup(container, y) {
  const candidates = Array.from(container.children).filter((node) => isSideGroupNode(node) && !node.classList.contains("dragging"));
  let closest = { offset: Number.NEGATIVE_INFINITY, node: null };
  for (const node of candidates) {
    const rect = node.getBoundingClientRect();
    const offset = y - rect.top - rect.height / 2;
    if (offset < 0 && offset > closest.offset) closest = { offset, node };
  }
  return closest.node;
}

function getSideGroupDragHandle(group) {
  if (!group) return null;
  if (group.matches("details.section")) return group.querySelector("summary");
  return group.querySelector(".view-header");
}

function getSideListForGroup(group) {
  return group ? group.closest(".side-group-list") : null;
}

function getSideSoloStateName(list) {
  for (const config of getSidePanelConfigs()) {
    if (list === config.topList) return config.topSoloKey;
    if (list === config.bottomList) return config.bottomSoloKey;
  }
  return "sideTopSoloMode";
}

function getSideGroupKind(group) {
  if (group === el.sideMeterView) return "meter";
  if (group === el.sideAudioView) return "audio";
  if (group === el.sideLinkView) return "link";
  return "";
}

function isSideGroupOpen(group) {
  if (!group) return false;
  if (group.matches("details.section")) return !!group.open;
  const kind = getSideGroupKind(group);
  if (kind) return !state[getSidePaneToggleParts(kind).stateKey];
  return !group.classList.contains("collapsed");
}

function setSideGroupOpen(group, open) {
  if (!group) return;
  if (group.matches("details.section")) {
    group.open = !!open;
    return;
  }
  const kind = getSideGroupKind(group);
  if (!kind) return;
  const parts = getSidePaneToggleParts(kind);
  state[parts.stateKey] = !open;
  applySidePaneCollapsedState(kind, !open);
}

function closeOtherSideGroups(group) {
  const list = getSideListForGroup(group);
  if (!list) return;
  Array.from(list.children).forEach((node) => {
    if (node !== group && isSideGroupNode(node)) setSideGroupOpen(node, false);
  });
}

function enforceSideSoloForGroup(group) {
  const list = getSideListForGroup(group);
  if (!list || !isSideGroupOpen(group)) return;
  if (!state[getSideSoloStateName(list)]) return;
  closeOtherSideGroups(group);
}

function enforceSideSoloForList(list, preferredGroup = null) {
  if (!list || !state[getSideSoloStateName(list)]) return;
  const groups = Array.from(list.children).filter(isSideGroupNode);
  let keepGroup = preferredGroup && getSideListForGroup(preferredGroup) === list && isSideGroupOpen(preferredGroup) ? preferredGroup : null;
  if (!keepGroup) keepGroup = groups.find(isSideGroupOpen) || null;
  if (!keepGroup) return;
  groups.forEach((node) => {
    if (node !== keepGroup) setSideGroupOpen(node, false);
  });
}

function enforceSideSoloModes() {
  getSideListNodes().forEach((list) => enforceSideSoloForList(list));
}

function setSideListSoloMode(list, enabled, preferredGroup = null) {
  if (!list) return;
  state[getSideSoloStateName(list)] = !!enabled;
  if (enabled) enforceSideSoloForList(list, preferredGroup);
  persistSettings();
  scheduleRender(RENDER_DIRTY_ALL);
}

function setSideListGroupsOpen(list, open) {
  if (!list) return;
  if (open) state[getSideSoloStateName(list)] = false;
  Array.from(list.children).forEach((node) => {
    if (isSideGroupNode(node)) setSideGroupOpen(node, open);
  });
  persistSettings();
  scheduleRender(RENDER_DIRTY_ALL);
}

function updateSideGroupContextMenu() {
  if (!el.sideGroupContextMenu || !el.sideGroupSoloButton) return;
  const list = document.getElementById(state.sideContextMenuListId || "");
  const solo = !!(list && state[getSideSoloStateName(list)]);
  el.sideGroupSoloButton.dataset.checked = solo ? "1" : "0";
  el.sideGroupSoloButton.setAttribute("aria-checked", solo ? "true" : "false");
}

function hideSideGroupContextMenu() {
  if (!el.sideGroupContextMenu) return;
  el.sideGroupContextMenu.hidden = true;
  state.sideContextMenuListId = "";
  state.sideContextMenuGroupId = "";
}

function showSideGroupContextMenu(event, group) {
  const list = getSideListForGroup(group);
  if (!list || !el.sideGroupContextMenu) return;
  event.preventDefault();
  event.stopPropagation();
  state.sideContextMenuListId = list.id || "";
  state.sideContextMenuGroupId = group.id || "";
  updateSideGroupContextMenu();
  el.sideGroupContextMenu.hidden = false;
  const rect = el.sideGroupContextMenu.getBoundingClientRect();
  const left = clamp(event.clientX, 4, Math.max(4, window.innerWidth - rect.width - 4));
  const top = clamp(event.clientY, 4, Math.max(4, window.innerHeight - rect.height - 4));
  el.sideGroupContextMenu.style.left = `${Math.round(left)}px`;
  el.sideGroupContextMenu.style.top = `${Math.round(top)}px`;
  const firstButton = el.sideGroupContextMenu.querySelector("button");
  if (firstButton) firstButton.focus({ preventScroll: true });
}

function setupSideGroupContextMenu() {
  getSideGroupNodes().forEach((group) => {
    const handle = getSideGroupDragHandle(group);
    if (!handle) return;
    handle.addEventListener("contextmenu", (event) => showSideGroupContextMenu(event, group));
  });
  if (el.sideGroupSoloButton) {
    el.sideGroupSoloButton.addEventListener("click", () => {
      const list = document.getElementById(state.sideContextMenuListId || "");
      const group = document.getElementById(state.sideContextMenuGroupId || "");
      if (!list) return;
      setSideListSoloMode(list, !state[getSideSoloStateName(list)], group);
      updateSideGroupContextMenu();
    });
  }
  if (el.sideGroupCloseAllButton) {
    el.sideGroupCloseAllButton.addEventListener("click", () => {
      const list = document.getElementById(state.sideContextMenuListId || "");
      setSideListGroupsOpen(list, false);
      hideSideGroupContextMenu();
    });
  }
  if (el.sideGroupOpenAllButton) {
    el.sideGroupOpenAllButton.addEventListener("click", () => {
      const list = document.getElementById(state.sideContextMenuListId || "");
      setSideListGroupsOpen(list, true);
      hideSideGroupContextMenu();
    });
  }
  document.addEventListener("pointerdown", (event) => {
    if (!el.sideGroupContextMenu || el.sideGroupContextMenu.hidden) return;
    if (el.sideGroupContextMenu.contains(event.target)) return;
    hideSideGroupContextMenu();
  });
  document.addEventListener("keydown", (event) => {
    if (event.key === "Escape") hideSideGroupContextMenu();
  });
  window.addEventListener("resize", hideSideGroupContextMenu);
}

let sideMeterDockPlaceholder = null;
let sideMeterFloatingResizeObserver = null;
let sideMeterFloatingResizeFrame = 0;

function refreshSideMeterFloatingLayout() {
  if (!state.sideMeterFloating) return;
  if (sideMeterFloatingResizeFrame) return;
  sideMeterFloatingResizeFrame = requestAnimationFrame(() => {
    sideMeterFloatingResizeFrame = 0;
    if (!state.sideMeterFloating) return;
    applySideMeterFloatingStyles();
    scheduleRender(RENDER_DIRTY_ALL);
  });
}

function setupSideMeterFloatingResizeObserver() {
  if (sideMeterFloatingResizeObserver || typeof ResizeObserver === "undefined") return;
  sideMeterFloatingResizeObserver = new ResizeObserver(refreshSideMeterFloatingLayout);
  [el.app, el.rfBody, el.rfSlot, el.rfWaterfallSlot].forEach((node) => {
    if (node) sideMeterFloatingResizeObserver.observe(node);
  });
}

function getSideMeterDockPlaceholder() {
  if (!sideMeterDockPlaceholder) {
    sideMeterDockPlaceholder = document.createElement("div");
    sideMeterDockPlaceholder.className = "side-meter-dock-placeholder";
    const burger = document.createElement("span");
    burger.className = "drag-burger";
    burger.setAttribute("aria-hidden", "true");
    burger.textContent = "☰";
    const title = document.createElement("div");
    title.className = "view-title";
    title.textContent = "Meter";
    const tools = document.createElement("div");
    tools.className = "view-header-tools";
    sideMeterDockPlaceholder.appendChild(burger);
    sideMeterDockPlaceholder.appendChild(title);
    sideMeterDockPlaceholder.appendChild(tools);
  }
  return sideMeterDockPlaceholder;
}

function clearSideMeterDockPlaceholder() {
  if (sideMeterDockPlaceholder && sideMeterDockPlaceholder.parentElement) sideMeterDockPlaceholder.parentElement.removeChild(sideMeterDockPlaceholder);
  getSideListNodes().forEach((node) => node.classList.remove("drag-over"));
}

function updateSideMeterDockPlaceholder(list, clientY) {
  clearSideMeterDockPlaceholder();
  if (!list) return;
  const placeholder = getSideMeterDockPlaceholder();
  const after = getDragAfterSideGroup(list, clientY);
  if (after) list.insertBefore(placeholder, after);
  else list.appendChild(placeholder);
  list.classList.add("drag-over");
}

function clearSideDragState() {
  getSideGroupNodes().forEach((node) => node.classList.remove("dragging"));
  clearSideMeterDockPlaceholder();
}

function setupSideGroupReordering() {
  getSideGroupNodes().forEach((group) => {
    const handle = getSideGroupDragHandle(group);
    if (!handle) return;
    handle.draggable = true;
    handle.addEventListener("dragstart", (event) => {
      group.classList.add("dragging");
      event.dataTransfer.effectAllowed = "move";
      event.dataTransfer.setData("text/plain", group.id);
    });
    handle.addEventListener("dragend", () => {
      state.sideGroupClickSuppressUntilAt = performance.now() + 250;
      clearSideDragState();
      persistSettings();
      scheduleRender(RENDER_DIRTY_ALL);
    });
  });
  getSideListNodes().forEach((list) => {
    list.addEventListener("dragover", (event) => {
      const dragging = getSideGroupNodes().find((node) => node.classList.contains("dragging"));
      if (!dragging) return;
      event.preventDefault();
      list.classList.add("drag-over");
      const after = getDragAfterSideGroup(list, event.clientY);
      if (after) list.insertBefore(dragging, after);
      else list.appendChild(dragging);
    });
    list.addEventListener("dragleave", (event) => {
      if (!list.contains(event.relatedTarget)) list.classList.remove("drag-over");
    });
    list.addEventListener("drop", (event) => {
      event.preventDefault();
      clearSideDragState();
      persistSettings();
      scheduleRender(RENDER_DIRTY_ALL);
    });
  });
}


function getSideMeterFloatingSize() {
  return {
    width: clamp(Number(state.sideMeterFloatingWidth) || 300, 180, 620),
    height: clamp(Number(state.sideMeterFloatingHeight) || 118, 80, 260)
  };
}

function getSideMeterResizeHandle() {
  return el.sideMeterView ? el.sideMeterView.querySelector(".side-meter-resize-handle") : null;
}

function getSideMeterFloatingSlotFromName(name) {
  return name === "waterfall" ? el.rfWaterfallSlot : el.rfSlot;
}

function getSideMeterFloatingSlotNameFromPoint(clientX, clientY, preferredName) {
  const slots = [
    { name: "spectrum", node: el.rfSlot },
    { name: "waterfall", node: el.rfWaterfallSlot }
  ];
  for (const slot of slots) {
    if (!slot.node) continue;
    const rect = slot.node.getBoundingClientRect();
    if (clientX >= rect.left && clientX <= rect.right && clientY >= rect.top && clientY <= rect.bottom) return slot.name;
  }
  if (preferredName === "waterfall" || preferredName === "spectrum") return preferredName;
  let bestName = "spectrum";
  let bestDistance = Number.POSITIVE_INFINITY;
  for (const slot of slots) {
    if (!slot.node) continue;
    const rect = slot.node.getBoundingClientRect();
    const distance = Math.abs(clientY - (rect.top + rect.height / 2));
    if (distance < bestDistance) {
      bestDistance = distance;
      bestName = slot.name;
    }
  }
  return bestName;
}

function getSideMeterFloatingBounds(slotName, width, height) {
  const bodyRect = el.rfBody ? el.rfBody.getBoundingClientRect() : { left: 0, top: 0, right: 0, bottom: 0 };
  const spectrumRect = el.rfSlot ? el.rfSlot.getBoundingClientRect() : null;
  const waterfallRect = el.rfWaterfallSlot ? el.rfWaterfallSlot.getBoundingClientRect() : null;
  let areaRect = null;
  if (spectrumRect && waterfallRect) {
    areaRect = {
      left: Math.min(spectrumRect.left, waterfallRect.left),
      right: Math.max(spectrumRect.right, waterfallRect.right),
      top: Math.min(spectrumRect.top, waterfallRect.top),
      bottom: Math.max(spectrumRect.bottom, waterfallRect.bottom)
    };
  } else {
    const slot = getSideMeterFloatingSlotFromName(slotName);
    areaRect = slot ? slot.getBoundingClientRect() : bodyRect;
  }
  const margin = 6;
  const leftScale = RF_SCALE_LEFT_PX + margin;
  const minLeft = Math.round(areaRect.left - bodyRect.left + leftScale);
  const maxLeft = Math.round(Math.max(minLeft, areaRect.right - bodyRect.left - width - margin));
  const minTop = Math.round(areaRect.top - bodyRect.top + margin);
  const maxTop = Math.round(Math.max(minTop, areaRect.bottom - bodyRect.top - height - margin));
  return { minLeft, maxLeft, minTop, maxTop };
}

function getSideMeterFloatingPercent(value, minimum, maximum) {
  if (maximum <= minimum) return 0;
  return clamp(((value - minimum) / (maximum - minimum)) * 100, 0, 100);
}

function getSideMeterFloatingPixel(percent, minimum, maximum) {
  if (maximum <= minimum) return minimum;
  return minimum + ((clamp(Number(percent) || 0, 0, 100) / 100) * (maximum - minimum));
}

function updateSideMeterFloatingPercentFromPixel(left, top, bounds) {
  const clampedLeft = clamp(Math.round(Number(left) || bounds.minLeft), bounds.minLeft, bounds.maxLeft);
  const clampedTop = clamp(Math.round(Number(top) || bounds.minTop), bounds.minTop, bounds.maxTop);
  state.sideMeterFloatingLeft = clampedLeft;
  state.sideMeterFloatingTop = clampedTop;
  state.sideMeterFloatingLeftPercent = getSideMeterFloatingPercent(clampedLeft, bounds.minLeft, bounds.maxLeft);
  state.sideMeterFloatingTopPercent = getSideMeterFloatingPercent(clampedTop, bounds.minTop, bounds.maxTop);
  state.sideMeterFloatingPositionMode = "percent";
}

function setSideMeterFloatingPositionFromClient(clientX, clientY, offsetX, offsetY) {
  if (!el.rfBody) return;
  const size = getSideMeterFloatingSize();
  const bodyRect = el.rfBody.getBoundingClientRect();
  const slotName = getSideMeterFloatingSlotNameFromPoint(clientX, clientY, state.sideMeterFloatingSlot);
  const bounds = getSideMeterFloatingBounds(slotName, size.width, size.height);
  const left = clamp(Math.round(clientX - bodyRect.left - offsetX), bounds.minLeft, bounds.maxLeft);
  const top = clamp(Math.round(clientY - bodyRect.top - offsetY), bounds.minTop, bounds.maxTop);
  state.sideMeterFloatingSlot = slotName;
  state.sideMeterFloatingWidth = size.width;
  state.sideMeterFloatingHeight = size.height;
  updateSideMeterFloatingPercentFromPixel(left, top, bounds);
}

function constrainSideMeterFloatingPosition() {
  if (!state.sideMeterFloating) return;
  const size = getSideMeterFloatingSize();
  const slotName = state.sideMeterFloatingSlot === "waterfall" ? "waterfall" : "spectrum";
  const bounds = getSideMeterFloatingBounds(slotName, size.width, size.height);
  state.sideMeterFloatingSlot = slotName;
  state.sideMeterFloatingWidth = size.width;
  state.sideMeterFloatingHeight = size.height;
  if (state.sideMeterFloatingPositionMode !== "percent") {
    updateSideMeterFloatingPercentFromPixel(state.sideMeterFloatingLeft, state.sideMeterFloatingTop, bounds);
  }
  state.sideMeterFloatingLeftPercent = clamp(Number(state.sideMeterFloatingLeftPercent) || 0, 0, 100);
  state.sideMeterFloatingTopPercent = clamp(Number(state.sideMeterFloatingTopPercent) || 0, 0, 100);
  state.sideMeterFloatingLeft = clamp(Math.round(getSideMeterFloatingPixel(state.sideMeterFloatingLeftPercent, bounds.minLeft, bounds.maxLeft)), bounds.minLeft, bounds.maxLeft);
  state.sideMeterFloatingTop = clamp(Math.round(getSideMeterFloatingPixel(state.sideMeterFloatingTopPercent, bounds.minTop, bounds.maxTop)), bounds.minTop, bounds.maxTop);
}

function applySideMeterFloatingStyles() {
  if (!el.sideMeterView) return;
  const size = getSideMeterFloatingSize();
  constrainSideMeterFloatingPosition();
  el.sideMeterView.classList.add("floating-meter");
  el.sideMeterView.classList.remove("collapsed");
  el.sideMeterView.style.left = `${Math.round(state.sideMeterFloatingLeft)}px`;
  el.sideMeterView.style.top = `${Math.round(state.sideMeterFloatingTop)}px`;
  el.sideMeterView.style.width = `${Math.round(size.width)}px`;
  el.sideMeterView.style.height = `${Math.round(size.height)}px`;
}

function applySideMeterDockState(saveSettings = false) {
  if (!el.sideMeterView) return;
  if (state.sideMeterFloating) {
    state.sideMeterCollapsed = false;
    if (el.rfBody && el.sideMeterView.parentElement !== el.rfBody) el.rfBody.appendChild(el.sideMeterView);
    applySideMeterFloatingStyles();
  } else {
    el.sideMeterView.classList.remove("floating-meter");
    el.sideMeterView.style.left = "";
    el.sideMeterView.style.top = "";
    el.sideMeterView.style.width = "";
    el.sideMeterView.style.height = "";
    applySidePaneCollapsedState("meter", state.sideMeterCollapsed);
  }
  if (saveSettings) persistSettings();
  scheduleRender(RENDER_DIRTY_ALL);
}

function undockSideMeterAt(clientX, clientY) {
  if (!el.sideMeterView || !el.rfBody) return;
  const size = getSideMeterFloatingSize();
  state.sideMeterFloating = true;
  state.sideMeterCollapsed = false;
  setSideMeterFloatingPositionFromClient(clientX, clientY, size.width / 2, size.height / 2);
  clearSideDragState();
  applySideMeterDockState(true);
}

function getSideDockListFromPoint(clientX, clientY) {
  if (!Number.isFinite(clientX) || !Number.isFinite(clientY)) return null;
  const hit = document.elementFromPoint(clientX, clientY);
  const hitList = hit ? hit.closest(".side-group-list") : null;
  if (hitList && getSideListNodes().indexOf(hitList) >= 0) return hitList;
  for (const list of getSideListNodes()) {
    const rect = list.getBoundingClientRect();
    if (rect.width <= 0 || rect.height <= 0) continue;
    if (clientX >= rect.left && clientX <= rect.right && clientY >= rect.top && clientY <= rect.bottom) return list;
  }
  const snap = 24;
  let bestList = null;
  let bestDistance = Number.POSITIVE_INFINITY;
  getSidePanelConfigs().forEach((config) => {
    if (!config.panel || state[config.collapsedKey]) return;
    const panelRect = config.panel.getBoundingClientRect();
    if (panelRect.width <= 0 || panelRect.height <= 0) return;
    if (clientX < panelRect.left - snap || clientX > panelRect.right + snap || clientY < panelRect.top || clientY > panelRect.bottom) return;
    [config.topList, config.bottomList].forEach((list) => {
      if (!list) return;
      const rect = list.getBoundingClientRect();
      if (rect.width <= 0 || rect.height <= 0) return;
      const distance = Math.abs(clientY - (rect.top + rect.height / 2));
      if (distance < bestDistance) {
        bestDistance = distance;
        bestList = list;
      }
    });
  });
  return bestList;
}

function moveSideMeterIntoDockList(list, clientY) {
  if (!list || !el.sideMeterView) return false;
  const after = getDragAfterSideGroup(list, clientY);
  if (after) list.insertBefore(el.sideMeterView, after);
  else list.appendChild(el.sideMeterView);
  return true;
}

function showSideMeterDockPreview(list, clientY) {
  if (!moveSideMeterIntoDockList(list, clientY)) return false;
  state.sideMeterFloating = false;
  state.sideMeterCollapsed = false;
  clearSideMeterDockPlaceholder();
  el.sideMeterView.classList.remove("floating-meter", "collapsed");
  el.sideMeterView.style.left = "";
  el.sideMeterView.style.top = "";
  el.sideMeterView.style.width = "";
  el.sideMeterView.style.height = "";
  el.sideMeterView.classList.add("dragging");
  list.classList.add("drag-over");
  scheduleRender(RENDER_DIRTY_READOUTS);
  return true;
}

function showSideMeterFloatingDrag(clientX, clientY, offsetX, offsetY) {
  if (!el.sideMeterView || !el.rfBody) return;
  clearSideMeterDockPlaceholder();
  if (!state.sideMeterFloating) {
    state.sideMeterFloating = true;
    state.sideMeterCollapsed = false;
    if (el.sideMeterView.parentElement !== el.rfBody) el.rfBody.appendChild(el.sideMeterView);
  }
  setSideMeterFloatingPositionFromClient(clientX, clientY, offsetX, offsetY);
  applySideMeterFloatingStyles();
  el.sideMeterView.classList.add("dragging");
  scheduleRender(RENDER_DIRTY_READOUTS);
}

function dockSideMeterToList(list, clientY) {
  if (!list || !el.sideMeterView) return false;
  state.sideMeterFloating = false;
  state.sideMeterCollapsed = false;
  moveSideMeterIntoDockList(list, clientY);
  clearSideDragState();
  applySideMeterDockState(false);
  persistSettings();
  scheduleRender(RENDER_DIRTY_ALL);
  return true;
}

function setupSideMeterFloating() {
  if (!el.sideMeterView) return;
  [el.rfSlot, el.rfWaterfallSlot].forEach((target) => {
    if (!target) return;
    target.addEventListener("dragover", (event) => {
      const dragging = getSideGroupNodes().find((node) => node.classList.contains("dragging"));
      if (dragging !== el.sideMeterView) return;
      event.preventDefault();
      event.dataTransfer.dropEffect = "move";
    });
    target.addEventListener("drop", (event) => {
      const dragging = getSideGroupNodes().find((node) => node.classList.contains("dragging"));
      if (dragging !== el.sideMeterView) return;
      event.preventDefault();
      undockSideMeterAt(event.clientX, event.clientY);
    });
  });
  const resizeHandle = getSideMeterResizeHandle();
  if (resizeHandle) {
    resizeHandle.addEventListener("pointerdown", (event) => {
      if (!state.sideMeterFloating || event.button !== 0) return;
      const startX = event.clientX;
      const startY = event.clientY;
      const startSize = getSideMeterFloatingSize();
      let finished = false;
      const pointerMove = (moveEvent) => {
        moveEvent.preventDefault();
        const nextWidth = clamp(Math.round(startSize.width + moveEvent.clientX - startX), 180, 620);
        const nextHeight = clamp(Math.round(startSize.height + moveEvent.clientY - startY), 80, 260);
        state.sideMeterFloatingWidth = nextWidth;
        state.sideMeterFloatingHeight = nextHeight;
        state.sideMeterFloatingPositionMode = "pixel";
        constrainSideMeterFloatingPosition();
        applySideMeterFloatingStyles();
        scheduleRender(RENDER_DIRTY_READOUTS);
      };
      const pointerEnd = (endEvent) => {
        if (finished) return;
        finished = true;
        window.removeEventListener("pointermove", pointerMove, true);
        window.removeEventListener("pointerup", pointerEnd, true);
        window.removeEventListener("pointercancel", pointerEnd, true);
        resizeHandle.removeEventListener("lostpointercapture", pointerEnd);
        if (endEvent && endEvent.pointerId !== undefined && resizeHandle.releasePointerCapture) {
          try { resizeHandle.releasePointerCapture(endEvent.pointerId); } catch {
          }
        }
        constrainSideMeterFloatingPosition();
        applySideMeterFloatingStyles();
        persistSettings();
        scheduleRender(RENDER_DIRTY_ALL);
      };
      event.preventDefault();
      event.stopPropagation();
      if (resizeHandle.setPointerCapture) resizeHandle.setPointerCapture(event.pointerId);
      window.addEventListener("pointermove", pointerMove, true);
      window.addEventListener("pointerup", pointerEnd, true);
      window.addEventListener("pointercancel", pointerEnd, true);
      resizeHandle.addEventListener("lostpointercapture", pointerEnd);
    });
  }
  el.sideMeterView.addEventListener("pointerdown", (event) => {
    if (!state.sideMeterFloating || event.button !== 0) return;
    if (event.target.closest("button, input, select, textarea, .side-meter-resize-handle")) return;
    const rect = el.sideMeterView.getBoundingClientRect();
    const offsetX = clamp(event.clientX - rect.left, 0, rect.width);
    const offsetY = clamp(event.clientY - rect.top, 0, rect.height);
    let lastClientX = event.clientX;
    let lastClientY = event.clientY;
    let finished = false;
    const pointerMove = (moveEvent) => {
      lastClientX = Number.isFinite(moveEvent.clientX) ? moveEvent.clientX : lastClientX;
      lastClientY = Number.isFinite(moveEvent.clientY) ? moveEvent.clientY : lastClientY;
      moveEvent.preventDefault();
      const dockList = getSideDockListFromPoint(lastClientX, lastClientY);
      if (dockList) showSideMeterDockPreview(dockList, lastClientY);
      else showSideMeterFloatingDrag(lastClientX, lastClientY, offsetX, offsetY);
    };
    const pointerEnd = (endEvent) => {
      if (finished) return;
      finished = true;
      window.removeEventListener("pointermove", pointerMove, true);
      window.removeEventListener("pointerup", pointerEnd, true);
      window.removeEventListener("pointercancel", pointerEnd, true);
      if (endEvent && Number.isFinite(endEvent.clientX)) lastClientX = endEvent.clientX;
      if (endEvent && Number.isFinite(endEvent.clientY)) lastClientY = endEvent.clientY;
      if (endEvent && endEvent.pointerId !== undefined && el.sideMeterView.releasePointerCapture) {
        try { el.sideMeterView.releasePointerCapture(endEvent.pointerId); } catch {
        }
      }
      const dockList = getSideDockListFromPoint(lastClientX, lastClientY);
      if (dockList) dockSideMeterToList(dockList, lastClientY);
      else {
        showSideMeterFloatingDrag(lastClientX, lastClientY, offsetX, offsetY);
        clearSideDragState();
        constrainSideMeterFloatingPosition();
        applySideMeterFloatingStyles();
        persistSettings();
        scheduleRender(RENDER_DIRTY_ALL);
      }
    };
    event.preventDefault();
    el.sideMeterView.classList.add("dragging");
    if (el.sideMeterView.setPointerCapture) el.sideMeterView.setPointerCapture(event.pointerId);
    window.addEventListener("pointermove", pointerMove, true);
    window.addEventListener("pointerup", pointerEnd, true);
    window.addEventListener("pointercancel", pointerEnd, true);
  });
  window.addEventListener("resize", refreshSideMeterFloatingLayout);
  setupSideMeterFloatingResizeObserver();
  applySideMeterDockState(false);
}

function getSidePaneToggleParts(kind) {
  if (kind === "meter") {
    return { pane: el.sideMeterView, header: el.sideMeterView ? el.sideMeterView.querySelector(".view-header") : null, stateKey: "sideMeterCollapsed", label: "meter" };
  }
  if (kind === "audio") {
    return { pane: el.sideAudioView, header: el.sideAudioView ? el.sideAudioView.querySelector(".view-header") : null, stateKey: "sideAudioCollapsed", label: "audio spectrum" };
  }
  return { pane: el.sideLinkView, header: el.sideLinkView ? el.sideLinkView.querySelector(".view-header") : null, stateKey: "sideLinkCollapsed", label: "link quality" };
}

function applySidePaneCollapsedState(kind, collapsed) {
  const parts = getSidePaneToggleParts(kind);
  if (!parts.pane || !parts.header) return;
  parts.pane.classList.toggle("collapsed", collapsed);
  parts.header.setAttribute("aria-expanded", collapsed ? "false" : "true");
  parts.header.setAttribute("aria-label", `${collapsed ? "Restore" : "Minimise"} ${parts.label}`);
  parts.header.title = `${collapsed ? "Restore" : "Minimise"} ${parts.label}`;
}

function toggleSidePane(kind) {
  const parts = getSidePaneToggleParts(kind);
  state[parts.stateKey] = !state[parts.stateKey];
  applySidePaneCollapsedState(kind, state[parts.stateKey]);
  if (!state[parts.stateKey]) enforceSideSoloForGroup(parts.pane);
  persistSettings();
  scheduleRender(RENDER_DIRTY_ALL);
}

function setupSidePaneToggles() {
  ["meter", "audio", "link"].forEach((kind) => {
    const parts = getSidePaneToggleParts(kind);
    if (!parts.header) return;
    parts.header.setAttribute("role", "button");
    parts.header.setAttribute("tabindex", "0");
    parts.header.addEventListener("click", (event) => {
      if (state.sideGroupClickSuppressUntilAt && performance.now() < state.sideGroupClickSuppressUntilAt) return;
      event.preventDefault();
      toggleSidePane(kind);
    });
    parts.header.addEventListener("keydown", (event) => {
      if (event.key !== "Enter" && event.key !== " ") return;
      event.preventDefault();
      toggleSidePane(kind);
    });
  });
  applySidePaneCollapsedState("meter", state.sideMeterCollapsed);
  applySideMeterDockState(false);
  applySidePaneCollapsedState("audio", state.sideAudioCollapsed);
  applySidePaneCollapsedState("link", state.sideLinkCollapsed);
}
