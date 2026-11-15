#!/bin/sh
# Screenshots of the close water at a wind strength set by hand, for judging the sea's look. The
# clock runs on from each view's moment (foam needs the waves to move), and each view is shot after
# the sea has run some seconds in it.
# Usage: tools/water.sh <folder> [strength 0-6, default 2] [seconds to run each view, default 14]
#   [views file]; the views (default tools/water-views.txt), one a line:  name  clock(s)  hour  x  y  z  yaw  pitch
out="${1:?folder}"; wind="${2:-2}"; run="${3:-14}"; views="${4:-$(dirname "$0")/water-views.txt}"
views="$(cd "$(dirname "$views")" && pwd)/$(basename "$views")"
here="$(cd "$(dirname "$0")" && pwd)"
mkdir -p "$out"
out="$(cd "$out" && pwd)"
cd "$here/../unity" || exit 1
u() { unity command --no-banner "$@"; }
r() { u eval --result-only "$1" 2>/dev/null | tr -d '"\r'; }
u editor set_auto_tick --enabled true >/dev/null 2>&1
r 'UnityEditor.AssetDatabase.Refresh();
var sb = new System.Text.StringBuilder();
foreach (var m in UnityEditor.ShaderUtil.GetShaderMessages(UnityEngine.Shader.Find("Boat/Sea"))) if (m.severity == UnityEditor.Rendering.ShaderCompilerMessageSeverity.Error) sb.Append(m.message + " (" + m.line + "); ");
return sb.Length == 0 ? "shader ok" : sb.ToString();'
if [ "$(r 'return UnityEngine.Application.isPlaying;')" != true ]; then
  u editor.playmode start --run-in-background true >/dev/null
  n=0; until [ "$(r 'return UnityEngine.Application.isPlaying && UnityEngine.Time.time > 2;')" = true ] || [ $n -gt 120 ]; do n=$((n+1)); done
fi
r 'var m = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (m != null) m.show = false;
var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false; return 1;' >/dev/null
grep -v '^ *#' "$views" | grep -v '^ *$' | while read -r name clock hour x y z yaw pitch rest; do
  r "FrameMeter.Set(new FrameMeter.View { name = \"$name\", clock = $clock, hour = ${hour}f, at = new UnityEngine.Vector3(${x}f, ${y}f, ${z}f), yaw = ${yaw}f, pitch = ${pitch}f, wind = ${wind}f }); return 1;" >/dev/null
  from="$(r 'return (int)UnityEngine.Time.time;')"
  n=0; until [ "$(r 'return (int)UnityEngine.Time.time;')" -ge $((from + run)) ] || [ $n -gt 400 ]; do n=$((n+1)); done
  u capture --result-only -- game_view --output-path "$(cygpath -w "$out/$name.png")" | grep -q savedPath || echo "capture failed: $name"
  n=0; until [ -s "$out/$name.png" ] || [ $n -ge 50 ]; do n=$((n + 1)); r 'return 1;' >/dev/null; done
done
python "$here/sheet.py" "$out" >/dev/null
echo "$out/sheet.png"
