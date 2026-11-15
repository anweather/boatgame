#!/bin/sh
# Runs the build's benchmark (FrameMeter's views, the same every run) and prints the table of frame
# times. Build first: Boat > Build Windows. A window opens for about three minutes.
# Usage: tools/bench.sh [width height] [out.csv] [more arguments for the game]     (default 2560 1440)
#   e.g. tools/bench.sh 2560 1440 "" -bench-views fair-sea,island -bench-seconds 20
w="${1:-2560}"; h="${2:-1440}"
here="$(cd "$(dirname "$0")/.." && pwd)"
out="${3:-}"; [ -z "$out" ] && out="$here/unity/Builds/bench-${w}x${h}.csv"
[ $# -ge 3 ] && shift 3 || shift $#
rm -f "$out"
"$here/unity/Builds/Windows/Boat.exe" -screen-width "$w" -screen-height "$h" -screen-fullscreen 0 -bench "$(cygpath -w "$out")" -logFile "$(cygpath -w "$here/unity/Builds/bench.log")" "$@"
column -s, -t "$out" 2>/dev/null || cat "$out"
