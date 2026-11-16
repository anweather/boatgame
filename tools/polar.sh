#!/usr/bin/env bash
# The sailing probe (U1 step 6): sails each boat on autopilot at fixed angles off the wind in the open
# Editor and prints its polar (speed, heel, leeway, speed made good upwind). The Editor must be open on
# Assets/Boat/Scenes/SailingTest.unity with no compile errors. Run from Git Bash on Windows.
#   tools/polar.sh [Canoe|Raft|Longship ...] [--seconds 60] [--row 0] [--wind 2] [--sail 1] [--pair 0] [--outrigger] [--flat]
set -euo pipefail
export UNITY_PROJECT_PATH="${UNITY_PROJECT_PATH:-$(cd "$(dirname "$0")/../unity" && pwd -W 2>/dev/null || pwd)}"
seconds=60 row=0 sail=1 pair=0 outrigger=false wind="" flat=false boats=()
while [ $# -gt 0 ]; do
  case "$1" in
    --seconds) seconds="$2"; shift 2 ;;
    --row) row="$2"; shift 2 ;;
    --wind) wind="$2"; shift 2 ;;
    --sail) sail="$2"; shift 2 ;;
    --pair) pair="$2"; shift 2 ;;
    --outrigger) outrigger=true; shift ;;
    --flat) flat=true; shift ;;
    *) boats+=("$1"); shift ;;
  esac
done
[ ${#boats[@]} -eq 0 ] && boats=(Raft Canoe Longship)

eval_cs() { unity command script eval --no-banner --result-only --timeout 60 -- --code "$1"; }

if [ "$(eval_cs 'return Application.isPlaying;')" != "true" ]; then
  unity command editor.playmode start --run-in-background true --result-only --no-banner >/dev/null
  # Wait until Play mode is really on: poking the sea before then changes the scene itself.
  until [ "$(eval_cs 'return Application.isPlaying && Sea.Instance != null;')" = "true" ]; do sleep 2; done
  sleep 3
fi
eval_cs "Sea.Instance.flat = ${flat}; return Sea.Instance.flat;" >/dev/null
# (The wind taken by hand, as the test's [ ] keys do: else the weather sets it back the next frame.)
[ -n "$wind" ] && eval_cs "Sky.Instance.driveSea = false; var w = Sea.Instance.weather; w.windStrength = ${wind}f; Sea.Instance.weather = w; return w.windStrength;" >/dev/null

for b in "${boats[@]}"; do
  eval_cs "PolarProbe.Begin(BoatDesign.${b}, ${seconds}f, ${row}f, 4f, ${sail}f, ${pair}, ${outrigger}); return PolarProbe.Running;" >/dev/null
  while [ "$(eval_cs 'return PolarProbe.Running;')" = "true" ]; do sleep 3; done
  # The report comes back as a JSON string: print it as text.
  eval_cs 'return PolarProbe.Report;' | python -c 'import json,sys; print(json.loads(sys.stdin.read()))'
done
