#!/bin/sh
# Packs the Windows build (node tools/make/build.mjs first) into a zip and publishes it as a GitHub release of
# this commit. The version is WindowsBuild.Version; the stage (alpha, beta, or nothing) is the
# argument. Everything must be committed and pushed: the release's tag is made on the pushed commit.
# Usage: tools/make/release.sh [alpha]        -> tag v0.0.1-alpha, Boat-0.0.1-alpha-windows.zip
stage="${1:-}"
here="$(cd "$(dirname "$0")/../.." && pwd)"
cd "$here" || exit 1
version="$(sed -n 's/.*Version = "\([^"]*\)".*/\1/p' unity/Assets/Boat/Editor/WindowsBuild.cs)"
[ -z "$version" ] && { echo "no version in WindowsBuild.cs"; exit 1; }
name="$version${stage:+-$stage}"
[ -n "$(git status --porcelain)" ] && { echo "uncommitted changes: commit and push first"; exit 1; }
[ "$(git rev-parse HEAD)" = "$(git rev-parse '@{u}')" ] || { echo "this commit is not pushed"; exit 1; }
[ -f unity/Builds/Windows/Boat.exe ] || { echo "no build: node tools/make/build.mjs first"; exit 1; }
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
You begin wrecked on a small island. Build a raft from what washed up, and sail to the smoke on the horizon: a village. Alone or with friends, with voices. Windows, 64-bit. Unzip and run \`Boat/Boat.exe\`.

**The beginning**
- It opens on the whole screen (Alt+Enter makes it a window). Nothing is on the screen but a soft ring on things a hand can take; **F2 opens the debug panel**, which lists every key and has the buttons for playing together.
- WASD walk, Shift runs, Space or X jumps, mouse look. The left and right mouse buttons are your left and right hands: hold one to take hold of what you look at (a soft ring shows on a thing a hand can take).
- The frame of a raft lies in the shallows in front of you, by a spar stood in the sand with a strip of sailcloth on it. Four more logs lie round the island's shore, and the mast with its sail on the far side. Carry them to the frame, one at a time, and let go there: the logs first, then the mast. That is the raft.
- Take hold of the raft to climb aboard. What you hold decides what WASD does: the halyard at the mast raises the sail (W), the tiller steers (A/D), an oar rows, the post at the bow lets the anchor go (W) and hauls it in (S).
- If the deck tips far enough with no hand on anything fixed (the tiller, an oar, a line, the post at the bow), you slide off it into the sea. Hold on.
- Steer for the smoke by day, the fire's light by night. The village has a dock.
- **To skip ahead: F6 the raft already built, F7 already at the village, F8 a storm far out at sea (hold on to something), F9 the open sea in fair weather** (or the buttons under the debug panel, F2). In a session they are the host's.

**In the water**
- Space at the boat's edge steps over the side; going forward, it is a dive.
- You swim with your head above the water; look down and swim to go under (a breath lasts half a minute).
- Take hold of a boat from the water and you hang on to its side: both hands and W haul you aboard. Someone aboard who takes hold of you pulls you up at once.

**Together**
- **Esc (or Start on a gamepad) opens the menu.** Play together: **Host online** gives a join code; a friend opens the same page, types it in the box and presses **Join**. (**Host on this network** and an address is for one network.)
- The menu also saves and loads (one save; in a session it is the host's), switches between the whole screen and a window, and leaves the game.
- Voices carry as far as a voice does (online sessions only). M mutes you. The speaking horn on each boat, held in a hand, carries much further.

**The test's own keys**
- **F10 takes a note**: when something looks or plays wrong, press it. It saves a picture and a line about where you were and what was happening, in `%USERPROFILE%\\AppData\\LocalLow\\anweather\\Boat\\notes`.
- F2 the debug panel (it lists the rest), F3 frame times, F5 time faster, F4 time at normal speed, 9 0 the time of day.

Everything here is a first pass, and most of it has not been played by a person yet. The first crossing is long: F5 hurries time, F7 skips it.
EOF
gh release create "v$name" "$zip" --title "${stage:+$(echo "$stage" | sed 's/./\U&/') }$version" --notes-file "$notes" --target "$(git rev-parse HEAD)" ${stage:+--prerelease}
