#!/usr/bin/env bash
# Fedia Morge — https://github.com/Sanvirtus/FediaMorge
# Copyright (C) 2026 Sanvirtus
# SPDX-License-Identifier: MIT
#
# Builds the distributable Fedia Morge for macOS or Linux and puts it into publish/<system>:
#
#   macOS   FediaMorge.app, also packed as FediaMorge-<system>.zip
#   Linux   FediaMorge, one self-contained executable, also packed as FediaMorge-<system>.tar.gz
#
# Usage: ./build.sh [--skip-tests] [linux-x64|linux-arm64|osx-arm64|osx-x64]   (default: this computer)

set -euo pipefail
cd "$(dirname "$0")"

system=""
run_tests=true
for argument in "$@"; do
  case "$argument" in
    --skip-tests) run_tests=false ;;
    linux-x64 | linux-arm64 | osx-arm64 | osx-x64) system="$argument" ;;
    *) echo "Unknown argument: $argument" >&2; exit 2 ;;
  esac
done

if [ -z "$system" ]; then
  case "$(uname -m)" in
    arm64 | aarch64) processor=arm64 ;;
    *) processor=x64 ;;
  esac
  if [ "$(uname -s)" = Darwin ]; then system="osx-$processor"; else system="linux-$processor"; fi
fi

if ! command -v dotnet > /dev/null; then
  echo "The .NET 11 SDK is required: https://dotnet.microsoft.com/download" >&2
  exit 1
fi

if [ "$run_tests" = true ]; then
  echo "==> Self-tests"
  dotnet run -c Release --project tests/FediaMorge.SelfTest
fi

echo "==> Publish $system"
output="publish/$system"
rm -rf "$output"
dotnet publish src/FediaMorge.Desktop -c Release -r "$system" -o "$output/files" -p:DebugType=none \
  -p:GenerateDocumentationFile=false

if [[ "$system" == linux-* ]]; then
  mv "$output/files/FediaMorge" "$output/FediaMorge"
  rm -r "$output/files"
  chmod +x "$output/FediaMorge"
  tar -C "$output" -czf "$output/FediaMorge-$system.tar.gz" FediaMorge
  echo "Done: $output/FediaMorge-$system.tar.gz"
  exit 0
fi

if [ "$(uname -s)" != Darwin ]; then
  echo "Done: $output/files/FediaMorge (FediaMorge.app can only be put together and signed on a Mac)"
  exit 0
fi

echo "==> FediaMorge.app"
app="$output/FediaMorge.app"
version="$(dotnet msbuild src/FediaMorge.Desktop -getProperty:Version)"
mkdir -p "$app/Contents/MacOS" "$app/Contents/Resources"
mv "$output/files/FediaMorge" "$app/Contents/MacOS/FediaMorge"
rm -r "$output/files"
chmod +x "$app/Contents/MacOS/FediaMorge"
tr -d "\r" < packaging/macos/Info.plist | sed "s/@VERSION@/$version/g" > "$app/Contents/Info.plist"

# The icon of macOS is a set of sizes, made here from the one picture in the repository.
icons="$(mktemp -d)/FediaMorge.iconset"
mkdir -p "$icons"
for size in 16 32 128 256; do
  sips -z "$size" "$size" src/FediaMorge.App/Assets/FediaMorge.png --out "$icons/icon_${size}x${size}.png" > /dev/null
done
iconutil -c icns "$icons" -o "$app/Contents/Resources/FediaMorge.icns"

# An ad-hoc signature: Apple silicon runs nothing without one. It does not replace notarization by Apple.
codesign --force --sign - "$app"
ditto -c -k --keepParent "$app" "$output/FediaMorge-$system.zip"
echo "Done: $output/FediaMorge-$system.zip"
