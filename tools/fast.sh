#!/bin/sh
# The motor canoe at full throttle on autopilot: how fast it goes, and whether it leaves the water.
# Prints, each few seconds, its speed, how long it has been thrown clear of the water in all, its
# longest flight, its hardest landing (in its own weights) and the water in it.
# Run in open water, four kilometres from any land (Castaway.StormAt): from the old start it ran up on the
# home island 300 m off within half a minute (B20).
# Usage: tools/fast.sh [wind strength 0-6, default 2] [degrees off the wind, default 0: into the waves] [seconds, default 60]
wind="${1:-2}"; off="${2:-0}"; run="${3:-60}"
cd "$(dirname "$0")/../unity" || exit 1
u() { unity command --no-banner "$@"; }
r() { u eval --result-only "$1" 2>/dev/null | tr -d '"\r'; }
u editor set_auto_tick --enabled true >/dev/null 2>&1
if [ "$(r 'return UnityEngine.Application.isPlaying;')" != true ]; then
  u editor.playmode start --run-in-background true >/dev/null
  n=0; until [ "$(r 'return UnityEngine.Application.isPlaying && UnityEngine.Time.time > 2;')" = true ] || [ $n -gt 120 ]; do n=$((n+1)); done
fi
r "var boat = System.Array.Find(UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None), b => b.design.motorPush > 0f);
if (boat == null) return \"no boat with a motor\";
var open = Castaway.StormAt; boat.Body.position = open; boat.transform.position = open; boat.Body.linearVelocity = UnityEngine.Vector3.zero; boat.Body.angularVelocity = UnityEngine.Vector3.zero;
var sea = Sea.Instance; var w = sea.weather; w.windStrength = ${wind}f; sea.weather = w;
if (Sky.Instance != null) Sky.Instance.driveSea = false;
var pilot = boat.GetComponent<Autopilot>(); if (pilot == null) pilot = boat.gameObject.AddComponent<Autopilot>();
pilot.offWind = ${off}f; pilot.trim = false; pilot.bail = false; pilot.row = 0f; boat.throttle = 1f;
return \"wind \" + w.Name + \", \" + ${off} + \" degrees off it, the sea \" + sea.Waves.SignificantHeight.ToString(\"0.0\") + \" m\";"
from="$(r 'return (int)UnityEngine.Time.time;')"; last=$from
while [ "$last" -lt $((from + run)) ]; do
  n=0; until [ "$(r 'return (int)UnityEngine.Time.time;')" -ge $((last + 10)) ] || [ $n -gt 300 ]; do n=$((n+1)); done
  last="$(r 'return (int)UnityEngine.Time.time;')"
  r "var boat = System.Array.Find(UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None), b => b.design.motorPush > 0f);
var v = boat.Body.linearVelocity; v.y = 0f;
return (UnityEngine.Time.time - $from).ToString(\"0\") + \" s: \" + v.magnitude.ToString(\"0.0\") + \" m/s (\" + (v.magnitude * 1.944f).ToString(\"0\") + \" kn), clear of the water \" + boat.TimeFlying.ToString(\"0.0\") + \" s in all, longest \" + boat.LongestFlight.ToString(\"0.00\") + \" s, hardest landing \" + boat.HardestSlam.ToString(\"0.0\") + \" weights, sea \" + Sea.Instance.Waves.SignificantHeight.ToString(\"0.0\") + \" m, water aboard \" + (boat.Bilge.Fill * 100f).ToString(\"0\") + \"%, upright \" + UnityEngine.Vector3.Dot(boat.transform.up, UnityEngine.Vector3.up).ToString(\"0.00\");"
done
r "var boat = System.Array.Find(UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None), b => b.design.motorPush > 0f); boat.throttle = 0f; return 1;" >/dev/null
