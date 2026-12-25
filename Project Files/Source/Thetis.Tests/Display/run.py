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

    if args.benchmark:
        for width, height, receivers in [(1920, 1080, 1), (1920, 1080, 2), (3840, 2160, 2), (5120, 1600, 1), (5120, 1600, 2)]:
            for engine in ("classic", "shaders"):
                run(engine, "benchmark", width, height, receivers)
