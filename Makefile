SHELL := /bin/bash

.PHONY: build publish zip release ci

VERSION := $(shell cat VERSION)

# Build the plugin in Release mode
build:
	dotnet build --configuration Release

# Publish the plugin to ./publish
publish: build
	dotnet publish --configuration Release --no-build --output ./publish

# Create the release zip from the published output
zip: publish
	cd publish && zip -r ../Jellyfin.Plugin.Kbarr.zip * && cd ..

# Tag and push a release (reads VERSION file, pushes tag to trigger GitHub Actions release)
release:
	./scripts/release.sh

# Run CI locally (build only)
ci: build
