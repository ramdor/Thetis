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
