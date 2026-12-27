# Jellyfin Plugin: Kbarr - Future Reference Documentation

> **Status**: Plugin installed and build is clean. Request functionality works.
> **Search provider**: NOT implemented in current v0.1.1 release.

---

## Summary

This Jellyfin plugin allows requesting anime from the Jellyfin UI directly to kbarr.
- **kbarr backend**: `https://github.com/KingBenny101/kbarr` — main branch has POST `/api/request` + CORS
- **Jellyfin plugin**: `https://github.com/KingBenny101/jellyfin-plugin-kbarr` — tag v0.1.1
- **Plugin format**: Old manifest format (JSON Array with `targetAbi`, `versions[]`) — confirmed working for Jellyfin 12.4

---

## What's Already Done ✅

| Component | Status |
|-----------|--------|
| kbarr POST `/api/request` handler | Complete (internal/core/api/handlers/request.go) |
| kbarr route registration `POST /api/request` | Complete |
| kbarr CORS `AllowOriginFunc` (any origin) | Complete (internal/core/api/server.go) |
| Jellyfin plugin project structure | Complete |
| Plugin build (`dotnet build --configuration Release`) | **0 errors** |
| Manifest format (JSON Array + targetAbi) | Working for Jellyfin 12.4 |
| Manifest MD5 checksum sync | Handled by release.yml |
| Developer name in manifest | `KingBenny101` |
| Release v0.1.1 published to GitHub | ✅ |
| Release zip MD5 matches manifest | ✅ |

---

## Installation Flow (User Steps)

```bash
# On Proxmox Jellyfin server

# Step 1: Add repository
sudo systemctl restart jellyfin
# Wait 1-2 minutes

# Step 2: Check Catalog
# Go to Plugins → Catalog → Look for "Kbarr"

# Step 3: Test Connection
# Plugins → Kbarr → Settings → Test Connection
# - Ensure kbarr server has `git pull origin main` and been rebuilt
# - CORS AllowOriginFunc already accepts any origin

# Step 4: Request anime
# Plugins → Kbarr → Settings → Enter anime title → Request

# Step 5: Manual fallback (if catalog doesn't show)
wget https://github.com/KingBenny101/jellyfin-plugin-kbarr/releases/download/v0.1.1/Jellyfin.Plugin.Kbarr.zip
sudo mkdir -p /var/lib/jellyfin/plugins/
sudo unzip Jellyfin.Plugin.Kbarr.zip -d /var/lib/jellyfin/plugins/
sudo systemctl restart jellyfin
```

---

## What Works ✅

| Feature | How to Use |
|---------|------------|
| **Request anime to kbarr** | Plugins → Kbarr → Settings → Enter title → Save → Request |
| **kbarr library integration** | Requested titles appear in kbarr with episode monitors |
| **Settings page** | Fully functional in Jellyfin UI |
| **Plugin install via catalog** | Add manifest URL: `https://raw.githubusercontent.com/KingBenny101/jellyfin-plugin-kbarr/main/manifest.json` |

---

## What Does NOT Work ❌

| Feature | Reason |
|---------|--------|
| **Search results from kbarr in Jellyfin search** | Search provider not implemented in v0.1.1. Was removed (commit 4758a20: "Remove search provider (not available in Jellyfin 10.x)") and re-add attempts failed due to Jellyfin 12.4 API changes (CS1626 yield-in-try, IExternalSearchProvider interface mismatches). |
| **"Results from kbarr" in search dropdown** | Requires re-implementing KbarrSearchProvider using Jellyfin 12.4's IExternalSearchProvider pattern. Not in current build. |

---

## To Add Search Provider Later 🔧

If you want to re-implement kbarr search in Jellyfin:

1. **Interface to implement**: `IExternalSearchProvider` (extends `ISearchProvider`)
2. **Required methods**:
   - `Name` → "Kbarr"
   - `Type` → `MetadataPluginType.SearchProvider`
   - `Priority` → int
   - `CanSearch(SearchProviderQuery)` → bool
   - `SearchAsync(SearchProviderQuery, CancellationToken)` → `IAsyncEnumerable<SearchResult>` (modern Jellyfin 12.x pattern) **or** `ISearchProvider.SearchAsync` (Task<IReadOnlyList<SearchResult>>)
3. **Implementation approach**:
   - Search kbarr API via `KbarrApiService.SearchAsync`
   - Match results against Jellyfin library items using `ILibraryManager.GetItemList` with `InternalItemsQuery`
   - Return `SearchResult` items with `ItemId`, `Name`, `Score`, `SearchProviderName`

4. **Known build obstacles** (already resolved in earlier attempts):
   - CS1626: Cannot yield a value in try block with catch clause → Restructure try/catch outside the async iterator
   - `MetadataPluginType.Series` → `MetadataPluginType.SearchProvider`
   - Missing usings: `MediaBrowser.Controller.Entities`, `MediaBrowser.Controller`, `System.Runtime.CompilerServices`
   - Interface return type mismatches (`IReadOnlyList` vs `List` vs `IAsyncEnumerable`)

5. **Files that would need creation/modification**:
   - `Search/KbarrSearchProvider.cs` (new – implements IExternalSearchProvider)
   - `Plugin.cs` (register services: `KbarrApiService` + `KbarrSearchProvider` as singletons)
   - Possibly update `Jellyfin.Plugin.Kbarr.csproj` package references

---

## Project Structure

```
/home/kingbenny101/Code/jellyfin-plugin-kbarr/
├── Configuration/           # Plugin settings UI (configPage.html + PluginConfiguration.cs)
├── Services/                # KbarrApiService.cs (HTTP client to kbarr backend)
├── Plugin.cs                # Main plugin class (IHasWebPages, registers services)
├── manifest.json            # Jellyfin catalog manifest (JSON Array format)
├── VERSION                  # "0.1.1"
├── Jellyfin.Plugin.Kbarr.csproj  # .NET 10.0, Jellyfin 12.4.0 packages
├── Makefile                 # build/publish/zip/release targets
├── scripts/release.sh       # Release workflow helper
├── .github/workflows/release.yml  # GitHub Actions: build + release + manifest upsert
├── README.md                # High-level install/usage docs
└── FUTURE_REFERENCE.md      # This file
```

---

## kbarr Integration Details

- **kbarr endpoint**: `POST /api/request` — takes a title, searches kbarr, resolves AniDB ID, adds media with monitors
- **CORS**: `AllowOriginFunc: func(r *http.Request, origin string) bool { return true }` — accepts any origin (no hardcoded IPs)
- **Zero kbarr code changes preferred**: Only the above endpoint + CORS needed from kbarr side
- ** kbarr repo**: `https://github.com/KingBenny101/kbarr` main branch

---

## Build Commands

```bash
# From plugin root
export PATH="$HOME/.dotnet/sdk:$PATH" 2>/dev/null
cd /home/kingbenny101/Code/jellyfin-plugin-kbarr

# Build
dotnet build --configuration Release

# Publish
dotnet publish --configuration Release --no-build -o ./publish/

# Create zip
zip -r Jellyfin.Plugin.Kbarr.zip ./publish/* ./Configuration ./Plugin.cs ./VERSION ./manifest.json ./Services/

# Or use make
make build      # dotnet build --configuration Release
make publish    # build + publish to ./publish/
make zip        # create Jellyfin.Plugin.Kbarr.zip
make release    # tag + push (triggers GitHub Actions release)
```

---

## Versioning

- **Current**: `0.1.1` (VERSION file, manifest.json versions array)
- **Released**: v0.1.1 on GitHub (tag + release + zip asset)
- **Manifest URL**: `https://raw.githubusercontent.com/KingBenny101/jellyfin-plugin-kbarr/main/manifest.json`
- **Release workflow**: After tag push, GitHub Actions builds, creates zip, computes MD5, upserts manifest.json entry, creates/updates GitHub release

---

## Troubleshooting

| Symptom | Likely Cause | Fix |
|---------|-------------|-----|
| Plugin not appearing in Catalog after adding repo | Jellyfin hasn't refreshed | `sudo systemctl restart jellyfin` + wait 1-2 min |
| "Test Connection" shows "Error: Failed to fetch" | kbarr server not rebuilt after CORS change | `git pull origin main` on kbarr, rebuild/redeploy |
| "Test Connection" succeeds but no results in search | Search provider not implemented | Request titles via settings UI → kbarr library; titles appear in kbarr library |
| Build fails with CS1626 | yield return in try/catch | Restructure try/catch outside the async iterator method |
| Build fails with MetadataPluginType errors | Wrong plugin type | Use `MetadataPluginType.SearchProvider` (not Series) |
| Manifest checksum mismatch | Release zip changed without updating manifest | Run release.yml or manually update manifest.json checksum |

---

## Contact / Maintainer

- **Developer**: KingBenny101
- **kbarr repo**: https://github.com/KingBenny101/kbarr
- **Plugin repo**: https://github.com/KingBenny101/jellyfin-plugin-kbarr
- **Manifest**: https://raw.githubusercontent.com/KingBenny101/jellyfin-plugin-kbarr/main/manifest.json
- **Release**: https://github.com/KingBenny101/jellyfin-plugin-kbarr/releases/tag/v0.1.1