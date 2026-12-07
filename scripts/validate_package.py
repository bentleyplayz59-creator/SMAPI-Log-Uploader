from pathlib import Path
from zipfile import ZipFile
import sys

release_dir = Path("_releases")
archives = sorted(release_dir.glob("*.zip")) if release_dir.exists() else []
if not archives:
    print("ERROR: no release ZIP files found in _releases/")
    sys.exit(1)

expected_root = "SMAPI-Log-Uploader"
failed = False

for archive in archives:
    with ZipFile(archive) as zf:
        names = [
            name.replace("\\", "/").lstrip("/")
            for name in zf.namelist()
            if not name.endswith("/")
        ]
        roots = {name.split("/", 1)[0] for name in names}
        root_files = [name for name in names if "/" not in name]
        required = {
            f"{expected_root}/manifest.json",
            f"{expected_root}/SMAPI-Log-Uploader.dll",
            f"{expected_root}/config.json",
        }
        missing = sorted(required - set(names))
        nested_zips = sorted(
            name for name in names
            if name.startswith(f"{expected_root}/") and name.lower().endswith(".zip")
        )

        if roots != {expected_root} or root_files or missing or nested_zips:
            failed = True
            print(
                f"ERROR: invalid package: {archive}; roots={sorted(roots)}; "
                f"root_files={root_files}; missing={missing}; nested_zips={nested_zips}"
            )
        else:
            print(
                f"PASS: {archive} has one {expected_root}/ root, "
                "manifest, DLL, and config.json; no nested ZIP."
            )

if failed:
    sys.exit(1)
