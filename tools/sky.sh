#!/bin/sh
# Screenshots of the sky at fixed moments, for judging clouds: each view fixes the shared clock and the
# time of day, puts the camera somewhere and looks a way. The same views give the same sky every run (D2).
# Usage: tools/sky.sh <folder> [views file] [--stop]
#   views file (default tools/sky-views.txt), one view a line:
#     name  clock(s)  hour  x  y  z  yaw(deg, 0 north, 90 east)  pitch(deg up)  [fov]
#   --stop leaves Play mode stopped (default: left running, for more shots).
# After editing SkyCommon.hlsl the shaders are reimported first, and shader errors are printed.
out="${1:?folder}"; views="${2:-$(dirname "$0")/sky-views.txt}"; stop="$3"
[ "$views" = "--stop" ] && { stop=--stop; views="$(dirname "$0")/sky-views.txt"; }
mkdir -p "$out"
out="$(cd "$out" && pwd)"
views="$(cd "$(dirname "$views")" && pwd)/$(basename "$views")"
cd "$(dirname "$0")/../unity" || exit 1
u() { unity command --no-banner "$@"; }
r() { u eval --result-only "$1" 2>/dev/null | tr -d '"\r'; }
# Wait for some frames to be drawn (the kept clouds take a few dozen to settle).
frames() { from=$(r 'return UnityEngine.Time.frameCount;'); until [ "$(r 'return UnityEngine.Time.frameCount;')" -ge $((from + $1)) ]; do :; done; }

# The shaders as they are on disk now, and any errors in them.
r 'UnityEditor.AssetDatabase.Refresh();
foreach (var p in new[]{"Assets/Boat/Shaders/Sky.shader","Assets/Boat/Shaders/CloudPass.shader"}) UnityEditor.AssetDatabase.ImportAsset(p, UnityEditor.ImportAssetOptions.ForceUpdate);
var sb = new System.Text.StringBuilder();
foreach (var n in new[]{"Boat/Sky","Hidden/Boat/Cloud Pass"}) foreach (var m in UnityEditor.ShaderUtil.GetShaderMessages(UnityEngine.Shader.Find(n))) if (m.severity == UnityEditor.Rendering.ShaderCompilerMessageSeverity.Error) sb.Append(n + ": " + m.message + " (" + m.line + "); ");
return sb.Length == 0 ? "shaders ok" : sb.ToString();'

if [ "$(r 'return UnityEngine.Application.isPlaying;')" != true ]; then
  u editor.playmode start --run-in-background true >/dev/null
  until [ "$(r 'return UnityEngine.Application.isPlaying && UnityEngine.Time.time > 2;')" = true ]; do :; done
fi
r 'var h = UnityEngine.Object.FindFirstObjectByType<Helm>(); h.Aboard(false); h.overview.enabled = false;
var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false;
Sky.Instance.driveSea = false; return 1;' >/dev/null

grep -v '^ *#' "$views" | grep -v '^ *$' | while read -r name clock hour x y z yaw pitch fov; do
  u eval "SeaClock.Source = () => (double)$clock; Sky.Instance.hour = ${hour}f;
var c = UnityEngine.Camera.main; c.transform.position = new UnityEngine.Vector3(${x}f, ${y}f, ${z}f);
c.transform.rotation = UnityEngine.Quaternion.Euler(-(${pitch}f), ${yaw}f, 0f); c.fieldOfView = ${fov:-60}f; return 1;" >/dev/null
  # The regional weather is baked every half second; then the kept clouds settle.
  frames 30; frames 60
  u capture --result-only -- game_view --output-path "$(cygpath -w "$out/$name.png")" | grep -q savedPath || echo "capture failed: $name"
  echo "$out/$name.png"
done
[ "$stop" = "--stop" ] && { u eval 'SeaClock.Source = null; return 1;' >/dev/null; u editor.playmode stop >/dev/null; }
exit 0
