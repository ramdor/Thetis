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

# MW0LGE(ai) Run in an x64 Visual Studio developer shell after building Thetis.
# Uses a temporary directory and stub devices. No connected radio is needed.
from pathlib import Path
import argparse
import ctypes
import os
import shutil
import subprocess
import sys
import tempfile
import xml.etree.ElementTree as ET

parser = argparse.ArgumentParser()
parser.add_argument("config", choices=("Debug", "Release"), default="Release", nargs="?")
parser.add_argument("--strict-timing", action="store_true", help="Fail on missed production callback deadlines")
# MW0LGE(ai) Keep routine routing and callback tests at four cables.
parser.add_argument("--include-16", action="store_true", help="Also run the 16-cable stress and timing tests")
args = parser.parse_args()
config = args.config
late = []
root = Path(__file__).resolve().parents[2]
cm = root / "ChannelMaster"
app = root.parent / "bin" / "x64" / config
libs = root.parent / "build" / "x64" / config
project = ET.parse(cm / "ChannelMaster.vcxproj")
# vac_checks includes ivac.c for simulated devices and vacroute.c for lock contention tests.
sources = [cm / node.get("Include") for node in project.findall(".//{*}ClCompile[@Include]")
           if node.get("Include") not in ("ivac.c", "vacroute.c")]
compiler = shutil.which("cl.exe")
if not compiler:
    raise SystemExit("Run from an x64 Visual Studio developer shell")
ctypes.windll.kernel32.SetErrorMode(0x8003)
with tempfile.TemporaryDirectory(prefix="thetis-vac-tests-") as tmp:
    for name in ("wdsp.dll", "PA19.dll", "cmASIO.dll", "libfftw3-3.dll", "libfftw3f-3.dll"):
        shutil.copyfile(app / name, Path(tmp) / name)
    # MW0LGE(ai) Use the .NET Framework compiler and the actual x64 build in an isolated process.
    csc = Path(os.environ["SystemRoot"]) / "Microsoft.NET/Framework64/v4.0.30319/csc.exe"
    subprocess.run([csc, "/nologo", "/platform:x64", "/out:controls.exe",
                    Path(__file__).resolve().with_name("VacChecks.cs")], cwd=tmp, check=True)
    subprocess.run([Path(tmp) / "controls.exe", app / "Thetis.exe"], cwd=tmp, check=True, timeout=30)
    # MW0LGE(ai) Match ChannelMaster's x64 compiler settings for the selected build.
    flags = ["/MDd", "/Od", "/D_DEBUG"] if config == "Debug" else ["/MD", "/O2", "/DNDEBUG"]
    print("Native VAC tests", config, *flags, flush=True)
    command = [compiler, "/nologo", *flags, "/MP4", "/DWIN32", "/D_WINDOWS",
               "/D_USRDLL", "/DCHANNELMASTER_EXPORTS", "/I" + str(cm), "/I" + str(root / "wdsp"),
               "/I" + str(root.parent / "lib/portaudio-19.7.0/include"),
               Path(__file__).resolve().with_name("vac_checks.c"), *sources,
               "/link", "/LIBPATH:" + str(libs), "wdsp.lib", "cmASIO.lib", "PA19.lib",
               "avrt.lib", "user32.lib", "ws2_32.lib", "winmm.lib", "/out:vac_checks.exe"]
    for separate in (False, True):
        tests = ["four64", "four256"]
        if args.include_16:
            tests.extend(["timing64", "timing256"])
        if separate:
            command.insert(1, "/DVAC_TEST_UNPAIRED")
        else:
            # MW0LGE(ai) Include clock acquisition, batched callbacks and recovery from missed periods.
            routing = ["settling", "batched", "recovery", "latency", "stress4", "tx", "stalls", "contention",
                       "async", "pairing", "transitions", "sustained"]
            if args.include_16:
                routing.append("stress")
            tests = routing + tests
        subprocess.run(command, cwd=tmp, check=True)
        print("Independent matchers" if separate else "Production routing", flush=True)
        for test in tests:
            result = subprocess.run([Path(tmp) / "vac_checks.exe", test], cwd=tmp, timeout=180)
            if result.returncode == 3 and test.startswith(("four", "timing")):
                if not separate:
                    late.append(test)
            else:
                result.check_returncode()
if late and args.strict_timing:
    raise SystemExit("Missed production deadlines in " + ", ".join(late))
