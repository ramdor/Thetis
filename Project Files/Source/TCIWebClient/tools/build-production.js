/*  build-production.js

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
const crypto = require("crypto");

const root = path.resolve(__dirname, "..");
const dist = path.join(root, "dist");
const indexPath = path.join(root, "index.html");
const distIndexPath = path.join(dist, "index.html");
const distCssPath = path.join(dist, "css", "app.min.css");
const distJsPath = path.join(dist, "js", "app.bundle.js");
const args = new Set(process.argv.slice(2));
const checkOnly = args.has("--check");

let failed = false;

function fail(message) {
  failed = true;
  console.error(message);
}

function ensureDirectory(directory) {
  if (!fs.existsSync(directory)) fs.mkdirSync(directory, { recursive: true });
}

function readText(filePath) {
  return fs.readFileSync(filePath, "utf8");
}

function writeText(filePath, text) {
  ensureDirectory(path.dirname(filePath));
  fs.writeFileSync(filePath, text, "utf8");
}

function normalisePath(value) {
  return value.replace(/\\/g, "/");
}

function parseVersion(indexText) {
  const match = indexText.match(/const\s+APP_VERSION\s*=\s*"([^"]+)";/);
  if (!match) throw new Error("APP_VERSION was not found in index.html");
  return match[1];
}

function parseScriptFiles(indexText) {
  const blockMatch = indexText.match(/const\s+APP_SCRIPT_FILES\s*=\s*\[([\s\S]*?)\];/);
  if (!blockMatch) throw new Error("APP_SCRIPT_FILES was not found in index.html");
  const files = [];
  const scriptRegex = /"([^"]+\.js)"/g;
  let scriptMatch = scriptRegex.exec(blockMatch[1]);
  while (scriptMatch) {
    files.push(scriptMatch[1]);
    scriptMatch = scriptRegex.exec(blockMatch[1]);
  }
  return files;
}

function parseStyleFiles(indexText) {
  const files = [];
  const styleRegex = /<link\s+rel="stylesheet"\s+href="([^"]+\.css)">/g;
  let styleMatch = styleRegex.exec(indexText);
  while (styleMatch) {
    files.push(styleMatch[1]);
    styleMatch = styleRegex.exec(indexText);
  }
  return files;
}

function stripLeadingBlock(text) {
  return text.replace(/^\s*\/\*[\s\S]*?\*\/\s*/, "");
}

function getLeadingBlock(text) {
  const match = text.match(/^\s*(\/\*[\s\S]*?\*\/)\s*/);
  return match ? match[1].trim() : "";
}

function getBundleHeader(files) {
  for (const file of files) {
    const fullPath = path.join(root, file);
    if (!fs.existsSync(fullPath)) throw new Error(`Missing source file: ${file}`);
    const header = getLeadingBlock(readText(fullPath));
    if (header) return header;
  }
  throw new Error("No licence header was found for the production bundle");
}

function minifyCss(text) {
  return text
    .replace(/\/\*[\s\S]*?\*\//g, "")
    .replace(/\s+/g, " ")
    .replace(/\s*([{}:;,>+~])\s*/g, "$1")
    .replace(/;}/g, "}")
    .trim();
}

function makeCssBundle(styleFiles) {
  const header = getBundleHeader(styleFiles);
  let output = "";
  for (const styleFile of styleFiles) {
    const fullPath = path.join(root, styleFile);
    if (!fs.existsSync(fullPath)) throw new Error(`Missing CSS file: ${styleFile}`);
    output += stripLeadingBlock(readText(fullPath)) + "\n";
  }
  return header + "\n" + minifyCss(output) + "\n";
}

function makeJsBundle(version, scriptFiles) {
  const header = getBundleHeader(scriptFiles);
  let output = header + `\nconst APP_VERSION = "${version}";\n`;
  for (const scriptFile of scriptFiles) {
    const fullPath = path.join(root, scriptFile);
    if (!fs.existsSync(fullPath)) throw new Error(`Missing script file: ${scriptFile}`);
    output += stripLeadingBlock(readText(fullPath)).trim() + "\n;\n";
  }
  return output;
}

function makeProductionIndex(indexText, version) {
  const styleRegex = /\s*<link\s+rel="stylesheet"\s+href="[^"]+\.css">/g;
  let replacedStyle = false;
  let html = indexText.replace(styleRegex, function () {
    if (replacedStyle) return "";
    replacedStyle = true;
    return `\n  <link rel="stylesheet" href="css/app.min.css?v=${version}">`;
  });
  html = html.replace(/\n\s*<script>\s*const\s+APP_VERSION\s*=\s*"[^"]+";[\s\S]*?APP_SCRIPT_FILES[\s\S]*?<\/script>/, `\n  <script src="js/app.bundle.js?v=${version}"></script>`);
  if (html.indexOf("APP_SCRIPT_FILES") >= 0 || html.indexOf("document.write") >= 0) throw new Error("Failed to replace development script loader");
  return html;
}

function hashText(text) {
  return crypto.createHash("sha256").update(text, "utf8").digest("hex");
}

function assetEntries() {
  return fs.readdirSync(root, { withFileTypes: true })
    .filter(function (entry) {
      if (!entry.isFile()) return false;
      const extension = path.extname(entry.name).toLowerCase();
      return extension === ".png" || extension === ".ico" || extension === ".txt";
    })
    .map(function (entry) {
      return entry.name;
    });
}

function copyAssetFiles(assets) {
  const copied = [];
  for (const asset of assets) {
    const source = path.join(root, asset);
    const target = path.join(dist, asset);
    ensureDirectory(path.dirname(target));
    fs.copyFileSync(source, target);
    copied.push(asset);
  }
  return copied;
}

function makeBuild() {
  const indexText = readText(indexPath);
  const version = parseVersion(indexText);
  const scriptFiles = parseScriptFiles(indexText);
  const styleFiles = parseStyleFiles(indexText);
  const css = makeCssBundle(styleFiles);
  const js = makeJsBundle(version, scriptFiles);
  const html = makeProductionIndex(indexText, version);
  const assets = assetEntries();
  return { version, scriptFiles, styleFiles, css, js, html, assets };
}

function checkFile(filePath, expectedText) {
  if (!fs.existsSync(filePath)) {
    fail(`Missing production file: ${normalisePath(path.relative(root, filePath))}`);
    return;
  }
  const actualText = readText(filePath);
  if (hashText(actualText) !== hashText(expectedText)) fail(`Production file is not current: ${normalisePath(path.relative(root, filePath))}`);
}

function runCheck() {
  const build = makeBuild();
  checkFile(distIndexPath, build.html);
  checkFile(distCssPath, build.css);
  checkFile(distJsPath, build.js);
  for (const asset of build.assets) {
    const source = path.join(root, asset);
    const target = path.join(dist, asset);
    if (!fs.existsSync(target)) {
      fail(`Missing production asset: dist/${asset}`);
    } else {
      const sourceHash = crypto.createHash("sha256").update(fs.readFileSync(source)).digest("hex");
      const targetHash = crypto.createHash("sha256").update(fs.readFileSync(target)).digest("hex");
      if (sourceHash !== targetHash) fail(`Production asset is not current: dist/${asset}`);
    }
  }
  if (failed) process.exit(1);
  console.log("Production build checks passed");
}

function runBuild() {
  const build = makeBuild();
  ensureDirectory(dist);
  ensureDirectory(path.join(dist, "css"));
  ensureDirectory(path.join(dist, "js"));
  writeText(distIndexPath, build.html);
  writeText(distCssPath, build.css);
  writeText(distJsPath, build.js);
  const copied = copyAssetFiles(build.assets);
  console.log(`Production build completed v${build.version}`);
  console.log(`CSS files bundled: ${build.styleFiles.length}`);
  console.log(`JS files bundled: ${build.scriptFiles.length}`);
  console.log(`Assets copied: ${copied.length}`);
}

try {
  if (checkOnly) runCheck();
  else runBuild();
} catch (error) {
  console.error(error && error.message ? error.message : error);
  process.exit(1);
}
