#!/bin/sh
# The tour: the same stretches of play every time and a line of numbers for each (Play/Probe): how far the
# raft got and whether the way it was meant to, how long it sat aground, how far it tipped, whether you stayed
# aboard, the slowest frame, how much of the time the view was inside something solid or one's own body, the
# first crossing's minutes. No pictures: compare with the last run (tools/tour.txt, kept in git), and look
# closer only where a number has moved.
# Run by the game itself in a build (Play/TourRunner): the game clock scripted (a fixed step a frame from a fixed
# start, D17), so it goes as fast as the machine draws a small window, with no Editor between steps, and two runs
# give the same lines. The build is made first only if code, a shader or the scene changed since it was.
# "quick": three stretches (the crossing, off the wreck beach, the storm).
# (The old tour, driven step by step through the Editor, is tools/tour-editor.sh.)
# "repeat <n>": runs it n times on one build and prints, for each line, whether every run agreed and the spread
# where they did not (tools/tour-spread.mjs); the runs go to unity/Builds/repeat/, not over the kept file.
# "from <seconds>": the world's clock begins there, not at 30 s (the first crossing in later weather, B35); its
# lines go to unity/Builds/tour-from.txt, not over the kept ones.
# "times <x>": the game clock's multiplier (the whole game x times as fast a frame, physics too); its lines go to
# unity/Builds/tour-times.txt.
# The file's last line sums the run up in one number (a hash of every line but the commit, the slowest frames and
# the wall time): two runs that agree have the same one.
# Usage: tools/tour.sh [quick] [repeat <n>] [from <seconds>] [times <x>] [file to write, default tools/tour.txt,
# or tools/tour-quick.txt]
here="$(cd "$(dirname "$0")/.." && pwd)"
quick=""; [ "$1" = quick ] && { quick="-tour-quick"; shift; }
repeat=""; [ "$1" = repeat ] && { repeat="$2"; shift 2; }
from=""; [ "$1" = from ] && { from="-tour-from $2"; shift 2; }
times=""; [ "$1" = times ] && { times="-tour-times $2"; shift 2; }
out="${1:-$here/tools/tour${quick:+-quick}.txt}"
[ -n "$from" ] && [ -z "$1" ] && out="$here/unity/Builds/tour-from.txt"
[ -n "$times" ] && [ -z "$1" ] && out="$here/unity/Builds/tour-times.txt"
exe="$here/unity/Builds/Windows/Boat.exe"
# (A stamp, not the exe: a Unity build keeps the player exe's old date.)
stamp="$here/unity/Builds/Windows/.tour-built"
if [ ! -f "$exe" ] || [ ! -f "$stamp" ] || [ -n "$(find "$here/unity/Assets" -newer "$stamp" \( -name '*.cs' -o -name '*.shader' -o -name '*.hlsl' -o -name '*.compute' -o -name '*.unity' \) 2>/dev/null | head -1)" ]; then
  echo "building first (code changed since the last build)"
  said="$(sh "$here/tools/build.sh" | tail -1)"
  echo "$said"
  case "$said" in
    *Succeeded*) touch "$stamp" ;;
    *) echo "the build did not succeed (the Editor busy? build by hand: tools/build.sh): no tour run" >&2; exit 1 ;;
  esac
fi

once() {
  run="$1.run"
  w="$(cygpath -w "$run")"
  rm -f "$run" "$1.new"
  timeout 900 "$exe" -tour "$w" $quick $from $times $TOUR_ARGS -screen-width 640 -screen-height 360 -screen-fullscreen 0 -detail 0 -logFile "$(cygpath -w "$2")" >/dev/null 2>&1
  { git -C "$here" log --oneline -1 | cut -c1-70; cat "$run" 2>/dev/null; } > "$1.new"
  sum=$(tail -n +2 "$1.new" | grep -v '^(the tour took ' | sed 's/slowest frame -\?[0-9]* ms/slowest frame _ ms/' | sha1sum | cut -c1-12)
  echo "the run in one number: $sum" >> "$1.new"
  rm -f "$run"
}

if [ -n "$repeat" ]; then
  dir="$here/unity/Builds/repeat"
  mkdir -p "$dir"
  rm -f "$dir"/run-*.txt "$dir"/run-*.log
  files=""
  k=1
  while [ "$k" -le "$repeat" ]; do
    start=$(date +%s)
    once "$dir/run-$k.txt" "$dir/run-$k.log"
    mv "$dir/run-$k.txt.new" "$dir/run-$k.txt"
    echo "run $k of $repeat: $(tail -1 "$dir/run-$k.txt") (wall $(( $(date +%s) - start )) s)"
    files="$files $dir/run-$k.txt"
    k=$((k + 1))
  done
  node "$here/tools/tour-spread.mjs" $files
  exit $?
fi

start=$(date +%s)
once "$out" "$here/unity/Builds/tour.log"
cat "$out.new"
echo "(wall $(( $(date +%s) - start )) s)"
if [ -f "$out" ]; then echo "--- against the last run:"; diff "$out" "$out.new" | cut -c1-240; fi
mv "$out.new" "$out"
