#!/bin/sh
# The rudder seen (B36): in Play mode in the open Editor, the scene's raft is made each of the raft, the
# dugout canoe and the longship in turn (Boat.Build from the design) and put out on open water, rowed
# ahead with its sail down while the player holds the tiller hard over each way for 10 s. Printed for
# each: the rudder, the blade's angle as drawn (Boat.RudderBladeAngle, + its trailing edge to starboard),
# which side the tiller's bar is on, and the yaw gained (+ the bow to starboard). Then, still hard over,
# from the helm's own eyes looking aft and down: whether the blade is inside the camera's frustum and what
# a ray from the eyes to the blade's middle hits first (nothing, or a collider's name). With a folder,
# a picture of the helm's view hard over each way is saved there for each boat (raft-port.png, raft-starboard.png, canoe-..., longship-...).
# Leaves Play mode stopped.
# (And amidships, for the yaw the wind and the sea give without the rudder.)
# Usage: tools/rudder.sh [folder] [wind 0-6, default 2] [look down, degrees, default 35]
out="$1"; wind="${2:-2}"; down="${3:-35}"
cd "$(dirname "$0")/../unity" || exit 1
export UNITY_PROJECT_PATH="${UNITY_PROJECT_PATH:-$(pwd -W 2>/dev/null || pwd)}"
u() { unity command --no-banner "$@"; }
ev() { u eval --result-only --timeout 60 "$1" 2>&1 | tr -d '"\r'; }
[ -n "$out" ] && mkdir -p "$out"
u editor set_auto_tick --enabled true >/dev/null 2>&1
if [ "$(ev 'return UnityEngine.Application.isPlaying;')" != true ]; then
  u editor.playmode start --run-in-background true >/dev/null
fi
until [ "$(ev 'return UnityEngine.Application.isPlaying && Sea.Instance != null && UnityEngine.Time.time > 4f;')" = true ]; do sleep 1; done
ev 'Sky.Instance.driveSea = false; var w = Sea.Instance.weather; w.windStrength = '"$wind"'f; Sea.Instance.weather = w; return w.windStrength;' >/dev/null

k=0
for design in Raft Canoe Longship; do
  for side in -1 0 1; do
    k=$((k+1))
    # Made this design, put on open water heading north, rowed ahead with the sail down, the tiller taken.
    ev 'var h = UnityEngine.Object.FindFirstObjectByType<Helm>(); var b = h.boats[0];
if (b.design.name != BoatDesign.'"$design"'.name) { b.design = BoatDesign.'"$design"'; b.Build(); }
var at = new UnityEngine.Vector3(-2500f + '"$k"' * 120f, 0f, -2000f); at.y = Sea.Instance.HeightAt(at);
b.Body.linearVelocity = UnityEngine.Vector3.forward * 1.2f; b.Body.angularVelocity = UnityEngine.Vector3.zero;
b.Body.position = at; b.Body.rotation = UnityEngine.Quaternion.identity; b.transform.SetPositionAndRotation(at, UnityEngine.Quaternion.identity);
b.Bilge.Empty(); b.Sail.set = 0f; b.row = 1f; b.steer = 0f;
h.sailor.Board(b); h.sailor.TestTake(Grip.Tiller, new UnityEngine.Vector2('"$side"'f, 0f));
return 1;' >/dev/null
    # A second to settle into the water and take hold; then 10 s hard over.
    ev 'System.AppDomain.CurrentDomain.SetData("b36", UnityEngine.Time.time + 1f); return 1;' >/dev/null
    until [ "$(ev 'return UnityEngine.Time.time > (float)System.AppDomain.CurrentDomain.GetData("b36");')" = true ]; do sleep 0.5; done
    ev 'var b = UnityEngine.Object.FindFirstObjectByType<Helm>().boats[0]; System.AppDomain.CurrentDomain.SetData("b36h", b.transform.eulerAngles.y); System.AppDomain.CurrentDomain.SetData("b36", UnityEngine.Time.time + 10f); return 1;' >/dev/null
    until [ "$(ev 'return UnityEngine.Time.time > (float)System.AppDomain.CurrentDomain.GetData("b36");')" = true ]; do sleep 0.5; done
    ev 'var h = UnityEngine.Object.FindFirstObjectByType<Helm>(); var b = h.boats[0];
var bar = b.Handles.Find(x => x.grip == Grip.Tiller);
float barX = b.transform.InverseTransformPoint(bar.transform.position).x;
float yaw = UnityEngine.Mathf.DeltaAngle((float)System.AppDomain.CurrentDomain.GetData("b36h"), b.transform.eulerAngles.y);
var v = b.Body.linearVelocity; v.y = 0f;
return string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0,-12} helm {1,-9}: rudder {2,6:0.0} | blade {3,6:0.0} deg ({4}) | bar to {5} ({6:0.00} m) | yaw gained over 10 s {7,7:0.0} deg ({8}) | {9:0.0} m/s | holding the tiller {10}",
  b.design.name, '"$side"' < 0 ? "to port" : '"$side"' > 0 ? "starboard" : "amidships", b.Rudder.angle, b.RudderBladeAngle, b.RudderBladeAngle > 1f ? "starboard" : b.RudderBladeAngle < -1f ? "port" : "middle", barX > 0.05f ? "starboard" : barX < -0.05f ? "port" : "middle", barX, yaw, yaw > 0f ? "bow to starboard" : "bow to port", v.magnitude, h.sailor.HasTiller);'
    # The helm looks aft and down (its own yaw and pitch, set by hand: no input moves them after).
    ev 'var s = UnityEngine.Object.FindFirstObjectByType<Helm>().sailor; var f = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
typeof(Sailor).GetField("yaw", f).SetValue(s, 180f); typeof(Sailor).GetField("pitch", f).SetValue(s, '"$down"'f); return 1;' >/dev/null
    ev 'System.AppDomain.CurrentDomain.SetData("b36", UnityEngine.Time.time + 0.5f); return 1;' >/dev/null
    until [ "$(ev 'return UnityEngine.Time.time > (float)System.AppDomain.CurrentDomain.GetData("b36");')" = true ]; do sleep 0.3; done
    ev 'var h = UnityEngine.Object.FindFirstObjectByType<Helm>(); var b = h.boats[0]; var cam = h.sailor.view;
var blade = b.RudderBlade; var mid = blade.position; var eyes = cam.transform.position;
bool inside = UnityEngine.GeometryUtility.TestPlanesAABB(UnityEngine.GeometryUtility.CalculateFrustumPlanes(cam), blade.GetComponent<UnityEngine.Renderer>().bounds);
var vp = cam.WorldToViewportPoint(mid);
bool midIn = vp.z > 0f && vp.x > 0f && vp.x < 1f && vp.y > 0f && vp.y < 1f;
string hit = UnityEngine.Physics.Linecast(eyes, mid, out var r, ~0, UnityEngine.QueryTriggerInteraction.Ignore) ? r.collider.name + " at " + r.distance.ToString("0.00") : "nothing";
var e = b.transform.InverseTransformPoint(eyes);
// (The colliders are a convex stand-in, and the eyes are inside a hull'"'"'s: a ray from inside one hits nothing.
// So the drawn hull too: copies of its meshes as colliders, both faces, apart from the boat, for this test only.)
var copies = new System.Collections.Generic.List<UnityEngine.GameObject>();
foreach (var mf in b.transform.Find("Look").GetComponentsInChildren<UnityEngine.MeshFilter>())
{
    if (!(mf.name == "Hull" || mf.name.StartsWith("Log") || mf.name == "Cross beam")) continue;
    var c = new UnityEngine.GameObject("Drawn " + mf.name);
    c.transform.SetPositionAndRotation(mf.transform.position, mf.transform.rotation); c.transform.localScale = mf.transform.lossyScale;
    c.AddComponent<UnityEngine.MeshCollider>().sharedMesh = mf.sharedMesh; copies.Add(c);
}
UnityEngine.Physics.SyncTransforms();
bool backs = UnityEngine.Physics.queriesHitBackfaces; UnityEngine.Physics.queriesHitBackfaces = true;
System.Func<UnityEngine.Vector3, string> drawn = p => { foreach (var x in UnityEngine.Physics.RaycastAll(eyes, p - eyes, (p - eyes).magnitude)) if (x.collider.name.StartsWith("Drawn")) return x.collider.name.Substring(6); return null; };
string hullHit = drawn(mid) ?? "nothing";
// And over the blade'"'"'s face, 7 by 7 points: how many the eyes see, past the drawn hull and above the sea.
int seen = 0, dry = 0;
for (int i = 0; i < 7; i++) for (int j = 0; j < 7; j++)
{
    var p = blade.TransformPoint(new UnityEngine.Vector3(0f, i / 6f - 0.5f, j / 6f - 0.5f));
    if (Sea.Instance.HeightAt(p) > p.y) continue;
    dry++;
    var q = cam.WorldToViewportPoint(p);
    if (q.z > 0f && q.x > 0f && q.x < 1f && q.y > 0f && q.y < 1f && drawn(p) == null) seen++;
}
UnityEngine.Physics.queriesHitBackfaces = backs;
foreach (var c in copies) UnityEngine.Object.Destroy(c);
return string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0,-12}   view: eyes at ({1:0.00}, {2:0.00}, {3:0.00}) on the boat, looking aft {4:0} deg down | blade in the frustum {5}, its middle on screen at ({6:0.00}, {7:0.00}) {8} | {9:0.00} m from the eyes, {10:0.00} m above the sea | the ray to it hits {11} (colliders), {12} (the drawn hull) | of 49 points on the blade {13} above the sea, {14} of them seen",
  b.design.name, e.x, e.y, e.z, '"$down"', inside, vp.x, vp.y, midIn, (mid - eyes).magnitude, mid.y - Sea.Instance.HeightAt(mid), hit, hullHit, dry, seen);'
    if [ -n "$out" ]; then
      name="$(echo $design | tr A-Z a-z)-$([ "$side" = -1 ] && echo port || { [ "$side" = 0 ] && echo amidships || echo starboard; })"
      u eval 'return 1;' >/dev/null; u eval 'return 1;' >/dev/null
      u capture --result-only -- game_view --output-path "$(cygpath -w "$out/$name.png")" | grep -q savedPath || echo "capture failed: $name"
    fi
  done
done
u editor.playmode stop >/dev/null
u editor set_auto_tick --enabled false >/dev/null 2>&1
