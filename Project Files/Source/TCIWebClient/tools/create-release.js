/*  create-release.js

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
const zlib = require("zlib");
const child_process = require("child_process");

const root = path.resolve(__dirname, "..");
const releaseDirectory = path.join(root, "release");
const args = new Set(process.argv.slice(2));
const distOnly = args.has("--dist-only");
const skipChecks = args.has("--no-check");

function ensureDirectory(directory) {
  if (!fs.existsSync(directory)) fs.mkdirSync(directory, { recursive: true });
}

function normalisePath(value) {
  return value.replace(/\\/g, "/");
}

function parseVersion() {
  const indexText = fs.readFileSync(path.join(root, "index.html"), "utf8");
  const match = indexText.match(/const\s+APP_VERSION\s*=\s*"([^"]+)";/);
  if (!match) throw new Error("APP_VERSION was not found in index.html");
  return match[1];
}

function makeCrcTable() {
  const table = new Uint32Array(256);
  for (let index = 0; index < 256; index++) {
    let value = index;
    for (let bit = 0; bit < 8; bit++) {
      value = value & 1 ? 0xEDB88320 ^ (value >>> 1) : value >>> 1;
    }
    table[index] = value >>> 0;
  }
  return table;
}

const crcTable = makeCrcTable();

function crc32(buffer) {
  let value = 0xFFFFFFFF;
  for (let index = 0; index < buffer.length; index++) {
    value = crcTable[(value ^ buffer[index]) & 0xFF] ^ (value >>> 8);
  }
  return (value ^ 0xFFFFFFFF) >>> 0;
}

function dateToDosTime(date) {
  const year = Math.max(1980, date.getFullYear());
  const dosTime = (date.getHours() << 11) | (date.getMinutes() << 5) | Math.floor(date.getSeconds() / 2);
  const dosDate = ((year - 1980) << 9) | ((date.getMonth() + 1) << 5) | date.getDate();
  return { dosTime, dosDate };
}

function collectFiles(baseDirectory, sourceDirectory) {
  const entries = fs.readdirSync(sourceDirectory, { withFileTypes: true });
  const files = [];
  for (const entry of entries) {
    const fullPath = path.join(sourceDirectory, entry.name);
    const relative = normalisePath(path.relative(baseDirectory, fullPath));
    if (entry.isDirectory()) {
      if (entry.name === ".git" || entry.name === "node_modules" || entry.name === "release") continue;
      files.push(...collectFiles(baseDirectory, fullPath));
    } else if (entry.isFile()) {
      if (entry.name === ".DS_Store") continue;
      if (entry.name.toLowerCase().endsWith(".zip")) continue;
      files.push({ fullPath, relative });
    }
  }
  return files;
}

function writeZip(zipPath, files) {
  const localParts = [];
  const centralParts = [];
  let offset = 0;
  for (const file of files) {
    const data = fs.readFileSync(file.fullPath);
    const compressed = zlib.deflateRawSync(data, { level: 9 });
    const name = Buffer.from(file.relative, "utf8");
    const stat = fs.statSync(file.fullPath);
    const time = dateToDosTime(stat.mtime);
    const crc = crc32(data);
    const local = Buffer.alloc(30 + name.length);
    local.writeUInt32LE(0x04034B50, 0);
    local.writeUInt16LE(20, 4);
    local.writeUInt16LE(0x0800, 6);
    local.writeUInt16LE(8, 8);
    local.writeUInt16LE(time.dosTime, 10);
    local.writeUInt16LE(time.dosDate, 12);
    local.writeUInt32LE(crc, 14);
    local.writeUInt32LE(compressed.length, 18);
    local.writeUInt32LE(data.length, 22);
    local.writeUInt16LE(name.length, 26);
    local.writeUInt16LE(0, 28);
    name.copy(local, 30);
    localParts.push(local, compressed);
    const central = Buffer.alloc(46 + name.length);
    central.writeUInt32LE(0x02014B50, 0);
    central.writeUInt16LE(20, 4);
    central.writeUInt16LE(20, 6);
    central.writeUInt16LE(0x0800, 8);
    central.writeUInt16LE(8, 10);
    central.writeUInt16LE(time.dosTime, 12);
    central.writeUInt16LE(time.dosDate, 14);
    central.writeUInt32LE(crc, 16);
    central.writeUInt32LE(compressed.length, 20);
    central.writeUInt32LE(data.length, 24);
    central.writeUInt16LE(name.length, 28);
    central.writeUInt16LE(0, 30);
    central.writeUInt16LE(0, 32);
    central.writeUInt16LE(0, 34);
    central.writeUInt16LE(0, 36);
    central.writeUInt32LE(0, 38);
    central.writeUInt32LE(offset, 42);
    name.copy(central, 46);
    centralParts.push(central);
    offset += local.length + compressed.length;
  }
  const centralSize = centralParts.reduce(function (total, part) { return total + part.length; }, 0);
  const end = Buffer.alloc(22);
  end.writeUInt32LE(0x06054B50, 0);
  end.writeUInt16LE(0, 4);
  end.writeUInt16LE(0, 6);
  end.writeUInt16LE(files.length, 8);
  end.writeUInt16LE(files.length, 10);
  end.writeUInt32LE(centralSize, 12);
  end.writeUInt32LE(offset, 16);
  end.writeUInt16LE(0, 20);
  fs.writeFileSync(zipPath, Buffer.concat(localParts.concat(centralParts, [end])));
}

function run() {
  if (!skipChecks) {
    child_process.execFileSync(process.execPath, [path.join(root, "tools", "build-production.js")], { stdio: "inherit" });
    child_process.execFileSync(process.execPath, [path.join(root, "tools", "check-project.js")], { stdio: "inherit" });
  }
  const version = parseVersion();
  ensureDirectory(releaseDirectory);
  const baseDirectory = distOnly ? path.join(root, "dist") : root;
  const files = collectFiles(baseDirectory, baseDirectory).sort(function (left, right) { return left.relative.localeCompare(right.relative); });
  const suffix = distOnly ? "_dist" : "";
  const zipPath = path.join(releaseDirectory, `thetis_remote_web_client${suffix}_v${version}.zip`);
  writeZip(zipPath, files);
  console.log(`Release ZIP created: ${normalisePath(path.relative(root, zipPath))}`);
  console.log(`Files packaged: ${files.length}`);
}

try {
  run();
} catch (error) {
  console.error(error && error.message ? error.message : error);
  process.exit(1);
}
