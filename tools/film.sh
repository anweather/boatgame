#!/bin/sh
# Films the game in the open Editor (Play mode, as it stands; begun if it is not) for some seconds, to find a flicker or a
# hitch: small pictures thirty times a second, and frames.csv with every frame's length, how bright
# three patches of the picture were, and where the sea's mesh was (FrameMeter.Record). Prints the
# moments where the picture changed far more from one frame to the next than it usually does.
# Usage: tools/film.sh <folder> [seconds, default 10]
out="${1:?folder}"; seconds="${2:-10}"
mkdir -p "$out"; out="$(cd "$out" && pwd)"
cd "$(dirname "$0")/../unity" || exit 1
r() { unity command --no-banner eval --result-only "$1" 2>/dev/null | tr -d '"\r'; }
# (Not playing: Play mode begun, aboard the raft as the tools begin, rather than refused. B20.)
if [ "$(r 'return UnityEngine.Application.isPlaying;')" != true ]; then
  unity command --no-banner editor set_auto_tick --enabled true >/dev/null 2>&1
  unity command --no-banner editor.playmode start --run-in-background true >/dev/null
  n=0; until [ "$(r 'return UnityEngine.Application.isPlaying && Sea.Instance != null && UnityEngine.Time.time > 4f;')" = true ] || [ $n -gt 60 ]; do sleep 2; n=$((n+1)); done
fi
r "var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); fm.show = false; var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.show = false; fm.Record(@\"$(cygpath -w "$out")\", ${seconds}f, 30f); return 1;" >/dev/null
n=0; until [ "$(r 'return UnityEngine.Object.FindFirstObjectByType<FrameMeter>().IsRecording;')" = False ] || [ $n -gt 200 ]; do n=$((n+1)); done
python - "$out/frames.csv" <<'PY'
import csv, statistics, sys
rows = list(csv.DictReader(open(sys.argv[1])))
steps = [i for i in range(1, len(rows)) if rows[i]['origin_x'] != rows[i-1]['origin_x'] or rows[i]['origin_z'] != rows[i-1]['origin_z']]
print(len(rows), 'frames; longest', max(float(r['dt_ms']) for r in rows[3:]), 'ms; the sea mesh stepped', len(steps), 'times')
for k in ['near', 'far', 'sky']:
    v = [float(r[k]) for r in rows]
    d = [v[i] - v[i-1] for i in range(1, len(v))]
    med = statistics.median(abs(x) for x in d)
    big = [i for i in range(len(d)) if abs(d[i]) > max(6 * med, 0.6)]
    back = sum(1 for i in big if i > 0 and d[i] * d[i-1] < 0 and abs(d[i-1]) > max(6 * med, 0.6))
    at = [abs(d[i-1]) for i in steps]
    print(f"{k}: usual change {med:.2f}; {len(big)} big changes, {back} of them straight back again (a flicker); at the mesh's steps {statistics.median(at) if at else 0:.2f}")
PY
