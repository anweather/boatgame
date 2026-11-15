#!/bin/sh
# Screenshots of the sailing test for checking the look: aboard each boat, then from the overview camera.
# Usage: tools/shots.sh <folder> [seconds to wait first]. Leaves Play mode stopped.
out="${1:?folder}"; wait="${2:-4}"
mkdir -p "$out"
cd "$(dirname "$0")/../unity" || exit 1
u() { unity command --no-banner "$@"; }
tick() { i=0; while [ $i -lt "$1" ]; do u eval 'return 1;' >/dev/null 2>&1; i=$((i+1)); done; }
u editor.playmode start --run-in-background true >/dev/null
until [ "$(u eval --result-only 'return UnityEngine.Application.isPlaying && UnityEngine.Time.time > '"$wait"';' 2>/dev/null | tr -d '"\r')" = true ]; do :; done
shot() { tick 4; u capture --result-only -- game_view --output-path "$(cygpath -w "$out/$1.png")" | grep -q savedPath || echo "capture failed: $1"; echo "$out/$1.png"; }
boats="$(u eval --result-only 'return UnityEngine.Object.FindFirstObjectByType<Helm>().boats.Length;' | tr -d '"\r')"
b=0
while [ "$b" -lt "${boats:-1}" ]; do
  u eval "var h=UnityEngine.Object.FindFirstObjectByType<Helm>(); h.current=$b; h.sailor.Board(h.Boat); return 1;" >/dev/null
  shot "aboard$b"
  b=$((b+1))
done
u eval 'var h=UnityEngine.Object.FindFirstObjectByType<Helm>(); h.current=0; h.Aboard(false); return 1;' >/dev/null
shot overview
u editor.playmode stop >/dev/null
