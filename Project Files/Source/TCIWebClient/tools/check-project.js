/*  check-project.js

This file is part of a program that implements a Software-Defined Radio.

This code/file can be found on GitHub : https://github.com/ramdor/Thetis

Copyright (C) 2026 Richard Samphire MW0LGE

This program is free software; you can redistribute it and/or
modify it under the terms of the GNU General Public License
as published by the Free Software Foundation; either version 2
of the License, or (at your option) any later version.

This program is distributed in the hope that it will be useful,
but WITHOUT ANY WARRANTY; without even the implied warranty of
MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
GNU General Public License for more details.

You should have received a copy of the GNU General Public License
along with this program; if not, write to the Free Software
Foundation, Inc., 51 Franklin Street, Fifth Floor, Boston, MA  02110-1301, USA.

The author can be reached by email at

mw0lge@grange-lane.co.uk
*/
//
//============================================================================================//
// Dual-Licensing Statement (Applies Only to Author's Contributions, Richard Samphire MW0LGE) //
// ------------------------------------------------------------------------------------------ //
// For any code originally written by Richard Samphire MW0LGE, or for any modifications       //
// made by him, the copyright holder for those portions (Richard Samphire) reserves the       //
// right to use, license, and distribute such code under different terms, including           //
// closed-source and proprietary licences, in addition to the GNU General Public License      //
// granted above. Nothing in this statement restricts any rights granted to recipients under  //
// the GNU GPL. Code contributed by others (not Richard Samphire) remains licensed under      //
// its original terms and is not affected by this dual-licensing statement in any way.        //
// Richard Samphire can be reached by email at :  mw0lge@grange-lane.co.uk                    //
//============================================================================================//
// MW0LGE(ai) Licence header

const fs = require("fs");
const path = require("path");
const child_process = require("child_process");
const vm = require("vm");

const root = path.resolve(__dirname, "..");
const indexPath = path.join(root, "index.html");
const indexText = fs.readFileSync(indexPath, "utf8");
const scriptBlockMatch = indexText.match(/const\s+APP_SCRIPT_FILES\s*=\s*\[([\s\S]*?)\];/);

let failed = false;
let scriptFiles = [];
let styleFiles = [];

function fail(message) {
  failed = true;
  console.error(message);
}

function normalisePath(value) {
  return value.replace(/\\/g, "/");
}

function relativePath(filePath) {
  return normalisePath(path.relative(root, filePath));
}

function isExternalReference(value) {
  const trimmed = String(value || "").trim();
  return !trimmed || trimmed[0] === "#" || trimmed.indexOf("data:") === 0 || /^[a-z][a-z0-9+.-]*:/i.test(trimmed) || trimmed.indexOf("//") === 0;
}

function removeQueryAndHash(value) {
  return String(value || "").split("#")[0].split("?")[0];
}

function checkLocalReference(ownerPath, reference, baseDirectory) {
  if (isExternalReference(reference)) return;
  const cleaned = removeQueryAndHash(reference);
  if (!cleaned || cleaned[0] === "/") return;
  const target = path.resolve(baseDirectory, cleaned);
  if (!fs.existsSync(target)) fail(`Missing referenced file from ${ownerPath}: ${reference}`);
}

function parseFooterVersion(text, ownerPath) {
  const footerMatch = text.match(/id="appVersionText"[^>]*>v([^<]+)</);
  if (!footerMatch) fail(`${ownerPath}: footer app version was not found`);
  return footerMatch ? footerMatch[1] : "";
}

function parseVersionFromIndex(text, ownerPath) {
  const appMatch = text.match(/const\s+APP_VERSION\s*=\s*"([^"]+)";/);
  const footerVersion = parseFooterVersion(text, ownerPath);
  if (!appMatch) fail(`${ownerPath}: APP_VERSION was not found`);
  if (appMatch && footerVersion && appMatch[1] !== footerVersion) fail(`${ownerPath}: APP_VERSION ${appMatch[1]} does not match footer v${footerVersion}`);
  return appMatch ? appMatch[1] : "";
}

const sourceVersion = parseVersionFromIndex(indexText, "index.html");

if (!scriptBlockMatch) {
  fail("APP_SCRIPT_FILES was not found in index.html");
} else {
  scriptFiles = [];
  const scriptRegex = /"([^"]+\.js)"/g;
  let scriptMatch = scriptRegex.exec(scriptBlockMatch[1]);
  while (scriptMatch) {
    scriptFiles.push(scriptMatch[1]);
    scriptMatch = scriptRegex.exec(scriptBlockMatch[1]);
  }
  const seenScripts = new Set();
  for (const scriptFile of scriptFiles) {
    if (seenScripts.has(scriptFile)) fail(`Duplicate script entry: ${scriptFile}`);
    seenScripts.add(scriptFile);
    if (!fs.existsSync(path.join(root, scriptFile))) fail(`Missing script file: ${scriptFile}`);
  }
}

const styleRegex = /<link\s+rel="stylesheet"\s+href="([^"]+\.css(?:\?[^"]*)?)">/g;
let styleMatch = styleRegex.exec(indexText);
while (styleMatch) {
  styleFiles.push(removeQueryAndHash(styleMatch[1]));
  styleMatch = styleRegex.exec(indexText);
}
const seenStyles = new Set();
for (const styleFile of styleFiles) {
  if (seenStyles.has(styleFile)) fail(`Duplicate style entry: ${styleFile}`);
  seenStyles.add(styleFile);
  if (!fs.existsSync(path.join(root, styleFile))) fail(`Missing CSS file: ${styleFile}`);
}
if (!styleFiles.length) fail("No stylesheet entries were found in index.html");

if (scriptFiles.length) {
  const registryIndex = scriptFiles.indexOf("js/tci/tci-command-registry.js");
  const authPermissionIndex = scriptFiles.indexOf("js/ui/auth-permissions-ui.js");
  const textProtocolIndex = scriptFiles.indexOf("js/tci/tci-text-protocol.js");
  const clientIndex = scriptFiles.indexOf("js/tci/tci-client.js");
  if (registryIndex < 0) fail("Missing TCI command registry script entry");
  if (registryIndex >= 0 && authPermissionIndex >= 0 && registryIndex > authPermissionIndex) fail("TCI command registry must load before auth permissions");
  if (registryIndex >= 0 && textProtocolIndex >= 0 && registryIndex > textProtocolIndex) fail("TCI command registry must load before the text protocol");
  if (registryIndex >= 0 && clientIndex >= 0 && registryIndex > clientIndex) fail("TCI command registry must load before the TCI client");
}

function listFiles(directory, predicate) {
  const entries = fs.readdirSync(directory, { withFileTypes: true });
  const files = [];
  for (const entry of entries) {
    const fullPath = path.join(directory, entry.name);
    if (entry.isDirectory()) files.push(...listFiles(fullPath, predicate));
    else if (entry.isFile() && predicate(fullPath)) files.push(fullPath);
  }
  return files;
}

function stripTextLiteralsAndComments(text) {
  let output = "";
  let index = 0;
  let mode = "code";
  while (index < text.length) {
    const current = text[index];
    const next = text[index + 1];
    if (mode === "code") {
      if (current === "\"" || current === "'" || current === "`") {
        mode = current;
        output += " ";
      } else if (current === "/" && next === "/") {
        mode = "line";
        output += "  ";
        index++;
      } else if (current === "/" && next === "*") {
        mode = "block";
        output += "  ";
        index++;
      } else {
        output += current;
      }
    } else if (mode === "line") {
      if (current === "\n") {
        mode = "code";
        output += "\n";
      } else {
        output += " ";
      }
    } else if (mode === "block") {
      if (current === "*" && next === "/") {
        mode = "code";
        output += "  ";
        index++;
      } else {
        output += current === "\n" ? "\n" : " ";
      }
    } else {
      if (current === "\\") {
        output += " ";
        if (index + 1 < text.length) {
          output += text[index + 1] === "\n" ? "\n" : " ";
          index++;
        }
      } else if (current === mode) {
        mode = "code";
        output += " ";
      } else {
        output += current === "\n" ? "\n" : " ";
      }
    }
    index++;
  }
  return output;
}

function lineNumberAt(text, index) {
  let line = 1;
  for (let offset = 0; offset < index; offset++) {
    if (text[offset] === "\n") line++;
  }
  return line;
}

const jsFiles = listFiles(path.join(root, "js"), function (filePath) { return filePath.endsWith(".js"); });
const toolJsFiles = listFiles(path.join(root, "tools"), function (filePath) { return filePath.endsWith(".js"); });
const declarations = new Map();
for (const jsFile of jsFiles) {
  const original = fs.readFileSync(jsFile, "utf8");
  const cleaned = stripTextLiteralsAndComments(original);
  let depth = 0;
  let index = 0;
  while (index < cleaned.length) {
    const current = cleaned[index];
    if (current === "{") {
      depth++;
      index++;
      continue;
    }
    if (current === "}") {
      if (depth > 0) depth--;
      index++;
      continue;
    }
    if (depth === 0) {
      const match = cleaned.slice(index).match(/^function\s+([A-Za-z_$][A-Za-z0-9_$]*)\s*\(/);
      if (match) {
        const name = match[1];
        const item = `${relativePath(jsFile)}:${lineNumberAt(cleaned, index)}`;
        if (!declarations.has(name)) declarations.set(name, []);
        declarations.get(name).push(item);
        index += match[0].length;
        continue;
      }
    }
    index++;
  }
}

for (const [name, locations] of declarations.entries()) {
  if (locations.length > 1) fail(`Duplicate top level function ${name}: ${locations.join(", ")}`);
}

function checkNodeSyntax(filePath) {
  try {
    child_process.execFileSync(process.execPath, ["--check", filePath], { stdio: "pipe" });
  } catch (error) {
    fail(`JavaScript syntax check failed: ${relativePath(filePath)}`);
  }
}

for (const jsFile of jsFiles.concat(toolJsFiles)) checkNodeSyntax(jsFile);
const distBundlePath = path.join(root, "dist", "js", "app.bundle.js");
if (fs.existsSync(distBundlePath)) checkNodeSyntax(distBundlePath);

const registryPath = path.join(root, "js", "tci", "tci-command-registry.js");
if (fs.existsSync(registryPath)) {
  const registryText = fs.readFileSync(registryPath, "utf8");
  const registeredCommands = new Set();
  const definitionMatch = registryText.match(/const\s+TCI_COMMAND_DEFINITIONS\s*=\s*Object\.freeze\(\{([\s\S]*?)\}\);/);
  if (!definitionMatch) {
    fail("TCI_COMMAND_DEFINITIONS was not found");
  } else {
    const commandRegex = /^\s*(?:"([^"]+)"|([A-Z0-9_\-]+))\s*:/gm;
    let commandMatch = commandRegex.exec(definitionMatch[1]);
    while (commandMatch) {
      registeredCommands.add(String(commandMatch[1] || commandMatch[2]).toUpperCase());
      commandMatch = commandRegex.exec(definitionMatch[1]);
    }
  }

  const allowedRawSendFiles = new Set([
    "js/tci/tci-client.js",
    "js/tci/tci-command-registry.js"
  ]);
  const literalCommandCallRegex = /\b(?:sendTciCommand|sendBestEffortPageExitTciCommand)\s*\(\s*"([^"]+)"|\bsendCoalescedTciCommand\s*\([^\n]*?,\s*"([^"]+)"/g;
  const rawSendRegex = /\bsend\s*\(\s*(["`'])|\bsendCoalesced\s*\(/g;
  for (const jsFile of jsFiles) {
    const localPath = relativePath(jsFile);
    const text = fs.readFileSync(jsFile, "utf8");
    let literalMatch = literalCommandCallRegex.exec(text);
    while (literalMatch) {
      const commandName = String(literalMatch[1] || literalMatch[2] || "").toUpperCase();
      if (commandName && !registeredCommands.has(commandName)) fail(`Unregistered TCI command ${commandName}: ${localPath}`);
      literalMatch = literalCommandCallRegex.exec(text);
    }
    if (!allowedRawSendFiles.has(localPath)) {
      let rawMatch = rawSendRegex.exec(text);
      while (rawMatch) {
        fail(`Raw TCI send route outside registry helpers: ${localPath}:${lineNumberAt(text, rawMatch.index)}`);
        rawMatch = rawSendRegex.exec(text);
      }
    }
  }
}

function checkStateDefaults() {
  const statePath = path.join(root, "js", "core", "state.js");
  const constantsPath = path.join(root, "js", "core", "constants.js");
  if (!fs.existsSync(statePath)) {
    fail("Missing state file: js/core/state.js");
    return;
  }
  if (!fs.existsSync(constantsPath)) {
    fail("Missing constants file: js/core/constants.js");
    return;
  }
  const constantsScriptIndex = scriptFiles.indexOf("js/core/constants.js");
  const stateScriptIndex = scriptFiles.indexOf("js/core/state.js");
  if (constantsScriptIndex < 0) fail("Missing constants script entry: js/core/constants.js");
  if (stateScriptIndex < 0) fail("Missing state script entry: js/core/state.js");
  if (constantsScriptIndex >= 0 && stateScriptIndex >= 0 && constantsScriptIndex > stateScriptIndex) fail("Core constants must load before state defaults");
  const constantsText = fs.readFileSync(constantsPath, "utf8");
  const stateText = fs.readFileSync(statePath, "utf8");
  const sandbox = {
    performance: { now: function () { return 0; } },
    Float32Array: Float32Array,
    Image: function () { return {}; },
    Map: Map,
    Object: Object,
    Set: Set,
    TextEncoder: TextEncoder,
    WeakMap: WeakMap
  };
  try {
    vm.createContext(sandbox);
    vm.runInContext(constantsText, sandbox, { filename: "js/core/constants.js" });
    vm.runInContext(stateText + "\nthis.__stateDefaultGroups = STATE_DEFAULTS;\nthis.__stateKeys = Object.keys(state);", sandbox, { filename: "js/core/state.js" });
  } catch (error) {
    fail("State defaults failed to load: " + (error && error.message ? error.message : error));
    return;
  }
  const groups = sandbox.__stateDefaultGroups;
  const stateKeys = sandbox.__stateKeys || [];
  if (!groups || typeof groups !== "object") {
    fail("STATE_DEFAULTS was not found in js/core/state.js");
    return;
  }
  const seenStateKeys = new Set();
  for (const groupName of Object.keys(groups)) {
    const group = groups[groupName];
    for (const key of Object.keys(group)) {
      if (seenStateKeys.has(key)) fail(`Duplicate state default key ${key}: ${groupName}`);
      seenStateKeys.add(key);
    }
  }
  for (const key of stateKeys) {
    if (!seenStateKeys.has(key)) fail(`State key missing from defaults: ${key}`);
  }
  for (const key of seenStateKeys) {
    if (!stateKeys.includes(key)) fail(`State default key missing from state object: ${key}`);
  }
}

function checkHtmlReferences(filePath) {
  const html = fs.readFileSync(filePath, "utf8").replace(/<script[\s\S]*?<\/script>/g, "");
  const owner = relativePath(filePath);
  const attrRegex = /\b(?:src|href)="([^"]+)"/g;
  let attrMatch = attrRegex.exec(html);
  while (attrMatch) {
    checkLocalReference(owner, attrMatch[1], path.dirname(filePath));
    attrMatch = attrRegex.exec(html);
  }
}

function checkCssReferences(filePath) {
  const css = fs.readFileSync(filePath, "utf8");
  const owner = relativePath(filePath);
  const urlRegex = /url\(([^)]+)\)/g;
  let urlMatch = urlRegex.exec(css);
  while (urlMatch) {
    const value = urlMatch[1].trim().replace(/^['"]|['"]$/g, "");
    checkLocalReference(owner, value, path.dirname(filePath));
    urlMatch = urlRegex.exec(css);
  }
}

function checkJsAssetReferences(filePath) {
  const text = fs.readFileSync(filePath, "utf8");
  const owner = relativePath(filePath);
  const literalRegex = /["']([^"']+\.(?:png|ico|txt))["']/g;
  let literalMatch = literalRegex.exec(text);
  while (literalMatch) {
    checkLocalReference(owner, literalMatch[1], root);
    literalMatch = literalRegex.exec(text);
  }
}

function getLeadingBlock(text) {
  const match = text.match(/^\s*(\/\*[\s\S]*?\*\/)\s*/);
  return match ? match[1].trim() : "";
}

function getSourceBundleHeader(files, description) {
  for (const file of files) {
    const fullPath = path.join(root, file);
    if (!fs.existsSync(fullPath)) continue;
    const header = getLeadingBlock(fs.readFileSync(fullPath, "utf8"));
    if (header) return header;
  }
  fail(`No licence header was found in ${description} source files`);
  return "";
}

function checkProductionLicenceHeader(filePath, expectedHeader) {
  if (!expectedHeader || !fs.existsSync(filePath)) return;
  const actual = fs.readFileSync(filePath, "utf8");
  if (!actual.startsWith(expectedHeader)) fail(`${relativePath(filePath)} does not start with the source licence header`);
}

checkStateDefaults();
checkHtmlReferences(indexPath);
for (const styleFile of styleFiles) checkCssReferences(path.join(root, styleFile));
for (const jsFile of jsFiles) checkJsAssetReferences(jsFile);

const expectedJsHeader = getSourceBundleHeader(scriptFiles, "JavaScript");
const expectedCssHeader = getSourceBundleHeader(styleFiles, "CSS");

const distIndexPath = path.join(root, "dist", "index.html");
if (fs.existsSync(distIndexPath)) {
  const distIndexText = fs.readFileSync(distIndexPath, "utf8");
  const distVersion = parseFooterVersion(distIndexText, "dist/index.html");
  if (sourceVersion && distVersion && sourceVersion !== distVersion) fail(`dist/index.html version ${distVersion} does not match source version ${sourceVersion}`);
  const queryVersions = Array.from(distIndexText.matchAll(/[?&]v=([^\"&]+)/g)).map(function (match) { return decodeURIComponent(match[1]); });
  for (const queryVersion of queryVersions) {
    if (sourceVersion && queryVersion !== sourceVersion) fail(`dist/index.html asset version ${queryVersion} does not match source version ${sourceVersion}`);
  }
  if (distIndexText.indexOf("APP_SCRIPT_FILES") >= 0) fail("dist/index.html still contains APP_SCRIPT_FILES");
  if (distIndexText.indexOf("document.write") >= 0) fail("dist/index.html still contains document.write");
  checkHtmlReferences(distIndexPath);
}
const distCssPath = path.join(root, "dist", "css", "app.min.css");
if (fs.existsSync(distCssPath)) {
  checkCssReferences(distCssPath);
  checkProductionLicenceHeader(distCssPath, expectedCssHeader);
}
checkProductionLicenceHeader(distBundlePath, expectedJsHeader);

try {
  child_process.execFileSync(process.execPath, [path.join(root, "tools", "build-production.js"), "--check"], { stdio: "inherit" });
} catch (error) {
  fail("Production build check failed; run node tools\\build-production.js");
}

if (failed) process.exit(1);
console.log("Project checks passed");
