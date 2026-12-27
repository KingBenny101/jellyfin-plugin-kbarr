#!/usr/bin/env python3
import json
import os
import sys

tag = os.environ.get("TAG", "")
version = tag.lstrip("v")
checksum = os.environ.get("CHECKSUM", "")
timestamp = os.environ.get("TIMESTAMP", "")
changelog = f"Release {version}"
source_url = os.environ.get("SOURCE_URL", "")

with open("manifest.json", "r") as f:
    manifest = json.load(f)

entry = {
    "version": version,
    "targetAbi": "12.4.0.0",
    "sourceUrl": source_url,
    "checksum": checksum,
    "changelog": changelog,
    "timestamp": timestamp,
}

versions = manifest[0].get("versions", [])
found = False
for i, v in enumerate(versions):
    if v.get("version") == version:
        versions[i] = entry
        found = True
        break

if not found:
    versions.append(entry)

manifest[0]["versions"] = versions

with open("manifest.json", "w") as f:
    json.dump(manifest, f, indent=2)

print(f"Upserted version {version}")
