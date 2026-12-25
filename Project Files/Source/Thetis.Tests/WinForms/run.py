# MW0LGE(ai) Exercise the built WinForms controls without opening Thetis or a user database.
import argparse
import ctypes
import os
from pathlib import Path
import shutil
import subprocess
import tempfile

parser = argparse.ArgumentParser()
parser.add_argument("config", choices=("Debug", "Release"), default="Release", nargs="?")
source = Path(__file__).resolve().parent
app = source.parents[2] / "bin" / "x64" / parser.parse_args().config
csc = Path(os.environ["SystemRoot"]) / "Microsoft.NET/Framework64/v4.0.30319/csc.exe"
ctypes.windll.kernel32.SetErrorMode(0x8003)
with tempfile.TemporaryDirectory(prefix="thetis-forms-") as tmp:
    for path in [app / "Thetis.exe", app / "Thetis.exe.config", *app.glob("*.dll")]:
        shutil.copyfile(path, Path(tmp) / path.name)
    subprocess.run([csc, "/nologo", "/platform:x64", "/r:System.Design.dll", "/r:Thetis.exe",
                    "/out:forms.exe", source / "DesignerChecks.cs"], cwd=tmp, check=True)
    subprocess.run([Path(tmp) / "forms.exe"], cwd=tmp, check=True, timeout=60)
