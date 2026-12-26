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

# MW0LGE(ai) After an x64 Thetis build, run the EQ/CFC profile checks without a radio.
from pathlib import Path
import argparse
import ctypes
import os
import shutil
import subprocess
import tempfile

parser = argparse.ArgumentParser()
parser.add_argument("config", choices=("Debug", "Release"), default="Release", nargs="?")
config = parser.parse_args().config
source = Path(__file__).resolve().parent
app = source.parents[2] / "bin" / "x64" / config
csc = Path(os.environ["SystemRoot"]) / "Microsoft.NET/Framework64/v4.0.30319/csc.exe"
ctypes.windll.kernel32.SetErrorMode(0x8003)
with tempfile.TemporaryDirectory(prefix="thetis-curve-tests-") as tmp:
    for path in [app / "Thetis.exe", *app.glob("*.dll")]:
        shutil.copyfile(path, Path(tmp) / path.name)
    subprocess.run([csc, "/nologo", "/platform:x64", "/r:Thetis.exe", "/out:curves.exe",
                    source / "CurveFitChecks.cs"], cwd=tmp, check=True)
    subprocess.run([Path(tmp) / "curves.exe"], cwd=tmp, check=True, timeout=90)
