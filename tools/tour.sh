#!/bin/sh
# The tour: the same stretches of play every time and a line of numbers for each (Play/Probe): how far the
# raft got and whether the way it was meant to, how long it sat aground, how far it tipped, whether you stayed
# aboard, the slowest frame, how much of the time the view was inside something solid or one's own body, the
# first crossing's minutes. No pictures: compare with the last run (tools/tour.txt, kept in git), and look
# closer only where a number has moved.
# Run by the game itself in a build (Play/TourRunner): game time fixed per frame, so it goes as fast as the
# machine draws a small window, with no Editor between steps. The build is made first only if code, a shader
# or the scene changed since it was. "quick": three stretches (the crossing, off the wreck beach, the storm).
# (The old tour, driven step by step through the Editor, is tools/tour-editor.sh.)
# "from <seconds>": the world's clock begins there, not at 30 s (the first crossing in later weather, B35); its
# lines go to unity/Builds/tour-from.txt, not over the kept ones.
# Usage: tools/tour.sh [quick] [from <seconds>] [file to write, default tools/tour.txt, or tools/tour-quick.txt]
here="$(cd "$(dirname "$0")/.." && pwd)"
quick=""; [ "$1" = quick ] && { quick="-tour-quick"; shift; }
from=""; [ "$1" = from ] && { from="-tour-from $2"; shift 2; }
out="${1:-$here/tools/tour${quick:+-quick}.txt}"
[ -n "$from" ] && [ -z "$1" ] && out="$here/unity/Builds/tour-from.txt"
exe="$here/unity/Builds/Windows/Boat.exe"
start=$(date +%s)
# (A stamp, not the exe: a Unity build keeps the player exe's old date.)
stamp="$here/unity/Builds/Windows/.tour-built"
if [ ! -f "$exe" ] || [ ! -f "$stamp" ] || [ -n "$(find "$here/unity/Assets" -newer "$stamp" \( -name '*.cs' -o -name '*.shader' -o -name '*.hlsl' -o -name '*.compute' -o -name '*.unity' \) 2>/dev/null | head -1)" ]; then
  echo "building first (code changed since the last build)"
  touch "$stamp"
  sh "$here/tools/build.sh" | tail -1
fi
w="$(cygpath -w "$out.run")"
rm -f "$out.run" "$out.new"
timeout 900 "$exe" -tour "$w" $quick $from -screen-width 640 -screen-height 360 -screen-fullscreen 0 -detail 0 -logFile "$(cygpath -w "$here/unity/Builds/tour.log")" >/dev/null 2>&1
{ git -C "$here" log --oneline -1 | cut -c1-70; cat "$out.run" 2>/dev/null; } > "$out.new"
rm -f "$out.run"
cat "$out.new"
echo "(wall $(( $(date +%s) - start )) s)"
if [ -f "$out" ]; then echo "--- against the last run:"; diff "$out" "$out.new" | cut -c1-240; fi
mv "$out.new" "$out"
