"""Assemble unfiltered Pet Life contact sheets after Tools/Tests/PetPlayer.sh forms."""
import subprocess
import tempfile
from pathlib import Path


def gallery(source, output):
    log = source.with_suffix(".log").read_text()
    if "PET_FORMS_PASS" not in log or "PET_FAIL" in log:
        raise RuntimeError("Run the forms check on the current macOS build first.")
    output.mkdir(parents=True, exist_ok=True)
    with tempfile.TemporaryDirectory(dir=output) as tmp:
        for prefix, cols, rows, filename in (("line", 10, 4, "lineages.jpg"),
                                             ("kin", 6, 5, "kin.jpg"),
                                             ("card", 4, 1, "portraits.jpg")):
            # Enumerate the current fixture in row order. Old captures in the
            # same directory must never shift a column or fill a missing cell.
            if prefix == "card":
                names = [f"card-{j}" for j in range(cols)]
                view, crop = "Portrait", ""
            else:
                names = [f"{prefix}-{i}-{j}" for i in range(rows) for j in range(cols)]
                view, crop = "Home", "crop=424:364:4:198,"
            for name in names:
                if f"PET_SCREEN {name} {view} " not in log or not (source / f"{name}.png").is_file():
                    raise ValueError(f"Missing capture from the latest run: {name}")
            subprocess.run([
                "ffmpeg", "-v", "error", "-xerror", "-f", "image2pipe", "-c:v", "png", "-i", "-",
                "-vf", f"{crop}tile={cols}x{rows}:padding=4:margin=4:color=0x102735",
                "-frames:v", "1", "-q:v", "2", str(Path(tmp) / filename),
            ], input=b"".join((source / f"{name}.png").read_bytes() for name in names), check=True)
        for path in Path(tmp).glob("*.jpg"):
            print(path.replace(output / path.name))


if __name__ == "__main__":
    root = Path(__file__).resolve().parents[2]
    gallery(root / "Artifacts/PetLifeRuns/portraits-forms", root / "Docs/Verification/COghePetLife/Lab")
