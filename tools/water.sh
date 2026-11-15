#!/bin/sh
# Screenshots of the close water at a wind strength set by hand, for judging the sea's look.
# Usage: tools/water.sh <folder> [strength 0-6, default 2]     (the views: tools/water-views.txt)
out="${1:?folder}"; wind="${2:-2}"
here="$(cd "$(dirname "$0")" && pwd)"
mkdir -p "$out"
cd "$here/../unity" || exit 1
u() { unity command --no-banner "$@"; }
r() { u eval --result-only "$1" 2>/dev/null | tr -d '"\r'; }
u editor set_auto_tick --enabled true >/dev/null 2>&1
if [ "$(r 'return UnityEngine.Application.isPlaying;')" != true ]; then
  u editor.playmode start --run-in-background true >/dev/null
  n=0; until [ "$(r 'return UnityEngine.Application.isPlaying && UnityEngine.Time.time > 2;')" = true ] || [ $n -gt 120 ]; do n=$((n+1)); done
fi
r "Sky.Instance.driveSea = false; var w = Sea.Instance.weather; w.windStrength = ${wind}f; Sea.Instance.weather = w; var m = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (m != null) m.show = false; return 1;" >/dev/null
"$here/sky.sh" "$out" "$here/water-views.txt"
