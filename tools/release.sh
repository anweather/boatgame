#!/bin/sh
# Packs the Windows build (tools/build.sh first) into a zip and publishes it as a GitHub release of
# this commit. The version is WindowsBuild.Version; the stage (alpha, beta, or nothing) is the
# argument. Everything must be committed and pushed: the release's tag is made on the pushed commit.
# Usage: tools/release.sh [alpha]        -> tag v0.0.1-alpha, Boat-0.0.1-alpha-windows.zip
stage="${1:-}"
here="$(cd "$(dirname "$0")/.." && pwd)"
cd "$here" || exit 1
version="$(sed -n 's/.*Version = "\([^"]*\)".*/\1/p' unity/Assets/Boat/Editor/WindowsBuild.cs)"
[ -z "$version" ] && { echo "no version in WindowsBuild.cs"; exit 1; }
name="$version${stage:+-$stage}"
[ -n "$(git status --porcelain)" ] && { echo "uncommitted changes: commit and push first"; exit 1; }
[ "$(git rev-parse HEAD)" = "$(git rev-parse '@{u}')" ] || { echo "this commit is not pushed"; exit 1; }
[ -f unity/Builds/Windows/Boat.exe ] || { echo "no build: tools/build.sh first"; exit 1; }
zip="unity/Builds/Boat-$name-windows.zip"
rm -f "$zip"
python - "$zip" <<'EOF'
import os, sys, zipfile
root = 'unity/Builds/Windows'
with zipfile.ZipFile(sys.argv[1], 'w', zipfile.ZIP_DEFLATED, compresslevel=6) as z:
    for folder, dirs, files in os.walk(root):
        dirs[:] = [d for d in dirs if 'DoNotShip' not in d]
        for f in files:
            full = os.path.join(folder, f)
            z.write(full, os.path.join('Boat', os.path.relpath(full, root)))
print(sys.argv[1], os.path.getsize(sys.argv[1]) // (1024 * 1024), 'MB')
EOF
notes="$here/unity/Builds/release-notes.md"
cat > "$notes" <<EOF
The sailing test: a log raft and a motor canoe on an open sea with weather, islands, birds, and a day and night that run by the clock. Windows, 64-bit. Unzip and run \`Boat/Boat.exe\`.

**Aboard (the default)**
- WASD walk, mouse look. Left and right mouse buttons take hold with the left and right hand; what you hold decides what WASD does (the tiller steers, an oar rows, the sheet trims, the halyard raises and lowers the sail).
- Tab moves to the next boat. On the motor canoe, hold the tiller: A/D steer, W/S the motor.
- Space at the boat's edge steps over the side. You swim with your head above the water; look down and swim to dive (a breath lasts half a minute). Take hold of a boat you look at to climb aboard.
- Backspace puts the boat back at its start.

**The test's own keys**
- F1 hands / helm keys, F2 the debug panel, F3 frame times.
- F5 time faster (x2, 3, 6, 12, 30), F4 time at normal speed.
- [ ] wind strength, , . wind direction, \\ the weather's own wind again, 9 0 time of day.
- Alt+F4 quits.

Everything here is a first pass.
EOF
gh release create "v$name" "$zip" --title "${stage:+$(echo "$stage" | sed 's/./\U&/') }$version" --notes-file "$notes" --target "$(git rev-parse HEAD)" ${stage:+--prerelease}
