# Jellyfin Plugin: Kbarr

> **Disclaimer:** A hobby project. Works for personal use, not actively maintained. Use at your own risk.

---

Request anime from Jellyfin directly to kbarr. Search the kbarr catalog from Jellyfin search and request titles to be added to your kbarr library with episode monitors.

## Install

1. Jellyfin Dashboard → Plugins → Catalog → Install plugin from URL
2. Manifest: `https://raw.githubusercontent.com/KingBenny101/jellyfin-plugin-kbarr/main/manifest.json`
3. Go to Plugins → Kbarr → enter your kbarr URL, username, and password → Save → Test Connection
4. Restart Jellyfin

## Usage

Search for an anime in Jellyfin. kbarr results appear alongside library items. Click a result to request it — kbarr resolves the AniDB ID, fetches metadata, and creates episode monitors so the indexer starts searching for torrents.

## Build

Requires .NET 10.0 SDK (Jellyfin 12.4 packages target .NET 10.0).

```bash
make build        # dotnet build --configuration Release
make publish      # build + publish to ./publish/
make zip          # create Jellyfin.Plugin.Kbarr.zip
make release      # tag + push (triggers GitHub Actions release)
```

Reads version from `VERSION` file (currently `0.1.0`).

## Requirements

- kbarr server with the `POST /api/request` endpoint
- Jellyfin URL added to kbarr's CORS allowed origins (default `http://localhost:8096` included)
