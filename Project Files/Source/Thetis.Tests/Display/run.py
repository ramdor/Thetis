# run.py
#
# This file is part of a program that implements a Software-Defined Radio.
#
# This code/file can be found on GitHub : https://github.com/ramdor/Thetis
#
# Copyright (C) 2026 Richard Samphire MW0LGE
#
# This program is free software; you can redistribute it and/or
# modify it under the terms of the GNU General Public License
# as published by the Free Software Foundation; either version 2
# of the License, or (at your option) any later version.
#
# This program is distributed in the hope that it will be useful,
# but WITHOUT ANY WARRANTY; without even the implied warranty of
# MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
# GNU General Public License for more details.
#
# You should have received a copy of the GNU General Public License
# along with this program; if not, write to the Free Software
# Foundation, Inc., 51 Franklin Street, Fifth Floor, Boston, MA  02110-1301, USA.
#
# The author can be reached by email at
#
# mw0lge@grange-lane.co.uk
#
# Dual-Licensing Statement (Applies Only to Author's Contributions, Richard Samphire MW0LGE)
# For any code originally written by Richard Samphire MW0LGE, or for any modifications
# made by him, the copyright holder for those portions (Richard Samphire) reserves the
# right to use, license, and distribute such code under different terms, including
# closed-source and proprietary licences, in addition to the GNU General Public License
# granted above. Nothing in this statement restricts any rights granted to recipients under
# the GNU GPL. Code contributed by others (not Richard Samphire) remains licensed under
# its original terms and is not affected by this dual-licensing statement in any way.
# Richard Samphire can be reached by email at :  mw0lge@grange-lane.co.uk

# MW0LGE(ai) Exercise the real display in isolated x64 processes after a Thetis build.
# Add --benchmark for hardware drawing times without VSync, Present, radio or frame pacing.
from pathlib import Path
import argparse
import ctypes
import os
import shutil
import subprocess
import tempfile

parser = argparse.ArgumentParser()
parser.add_argument("config", choices=("Debug", "Release"), default="Release", nargs="?")
parser.add_argument("--benchmark", action="store_true")
args = parser.parse_args()
source = Path(__file__).resolve().parent
app = source.parents[2] / "bin" / "x64" / args.config
csc = Path(os.environ["SystemRoot"]) / "Microsoft.NET/Framework64/v4.0.30319/csc.exe"
ctypes.windll.kernel32.SetErrorMode(0x8003)

with tempfile.TemporaryDirectory(prefix="thetis-display-tests-") as tmp:
    root = Path(tmp)
    for path in [app / "Thetis.exe", *app.glob("*.dll")]:
        shutil.copyfile(path, root / path.name)
    shutil.copyfile(app / "Thetis.exe.config", root / "check.exe.config")
    references = ["/r:" + dll.name for dll in root.glob("SharpDX*.dll")]
    subprocess.run([csc, "/nologo", "/platform:x64", "/optimize+", *references, "/out:check.exe",
                    source / "RendererChecks.cs"], cwd=root, check=True)

    def run(engine, scenario, width, height, receivers):
        subprocess.run([root / "check.exe", engine, scenario, str(width), str(height), str(receivers)],
                       cwd=root, check=True, timeout=120)

    width, height = 641, 512
    for engine in ("classic", "shaders", "fallback"):
        run(engine, "check", width, height, 2)
    classic = (root / "classic.raw").read_bytes()
    shaders = (root / "shaders.raw").read_bytes()
    if len(classic) != width * height * 4 or len(shaders) != len(classic):
        raise RuntimeError("Incomplete frame")
    if classic != (root / "fallback.raw").read_bytes():
        raise RuntimeError("Fallback differs from Classic")
    for pane in range(4):
        start = pane * width * height
        end = start + width * height
        a, b = classic[start:end], shaders[start:end]
        if len(set(a[0::4])) < 3 or len(set(b[0::4])) < 3:
            raise RuntimeError(f"Empty output on pane {pane}")
        # Allow subpixel edge coverage differences. Compare each waterfall independently.
        error = sum(abs(x - y) for x, y in zip(a, b)) / len(a)
        if error > (0.15 if pane % 2 else 1.0):
            raise RuntimeError(f"Pane {pane} mean absolute byte difference {error:.3f}")
    print("Both receivers, tuning, history wrap, renderer changes, palettes and fallback passed.", flush=True)

    # MW0LGE(ai) Exercise widths on both sides of 4096 and the dual-monitor case.
    for width in (2560, 4096, 4097, 5120, 7680):
        run("classic", "detail", width, 640, 1)
    run("classic", "switch", 5120, 640, 1)
    run("classic", "timing", 320, 512, 2)
    # MW0LGE(ai) Check independent full-width GPU density maps, including the dual-monitor case.
    for width in (641, 5120):
        run("shaders", "density", width, 800, 2)

    if args.benchmark:
        for width, height, receivers in [(1920, 1080, 1), (1920, 1080, 2), (3840, 2160, 2), (5120, 1600, 1), (5120, 1600, 2)]:
            for engine in ("classic", "shaders", "density"):
                run(engine, "benchmark", width, height, receivers)
