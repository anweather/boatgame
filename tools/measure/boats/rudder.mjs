#!/usr/bin/env node
// The rudder seen (B36): in Play mode the scene's raft is made the raft, the canoe and the longship in turn, rowed ahead with the tiller hard to port, amidships and hard to starboard for 10 s each; printed are the blade as drawn, the bar's side, the yaw gained, and from the helm's eyes looking aft and down what of the blade is seen. With a folder, a picture of each. Leaves Play mode stopped.
import { mkdirSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';

const usage = 'node tools/measure/boats/rudder.mjs [folder] [wind 0-6, default 2] [look down, degrees, default 35]';
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const out = args[0] ? path.resolve(args[0]) : '';
const wind = args[1] ?? '2', down = args[2] ?? '35';
if (out) mkdirSync(out, { recursive: true });

const ev = async (code) => editor.text(await editor.evaluate(code));
const after = async (s, first = '') => {
  await editor.evaluate(`${first}System.AppDomain.CurrentDomain.SetData("b36", UnityEngine.Time.time + ${s}f); return 1;`);
  await editor.until('return UnityEngine.Time.time > (float)System.AppDomain.CurrentDomain.GetData("b36");', { seconds: s * 30 + 60, every: 300 });
};

const report = (side) => `var h = UnityEngine.Object.FindFirstObjectByType<Helm>(); var b = h.boats[0];
var bar = b.Handles.Find(x => x.grip == Grip.Tiller);
float barX = b.transform.InverseTransformPoint(bar.transform.position).x;
float yaw = UnityEngine.Mathf.DeltaAngle((float)System.AppDomain.CurrentDomain.GetData("b36h"), b.transform.eulerAngles.y);
var v = b.Body.linearVelocity; v.y = 0f;
return string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0,-12} helm {1,-9}: rudder {2,6:0.0} | blade {3,6:0.0} deg ({4}) | bar to {5} ({6:0.00} m) | yaw gained over 10 s {7,7:0.0} deg ({8}) | {9:0.0} m/s | holding the tiller {10}",
  b.design.name, ${side} < 0 ? "to port" : ${side} > 0 ? "starboard" : "amidships", b.Rudder.angle, b.Look.RudderBladeAngle, b.Look.RudderBladeAngle > 1f ? "starboard" : b.Look.RudderBladeAngle < -1f ? "port" : "middle", barX > 0.05f ? "starboard" : barX < -0.05f ? "port" : "middle", barX, yaw, yaw > 0f ? "bow to starboard" : "bow to port", v.magnitude, h.sailor.HasTiller);`;

const view = `var h = UnityEngine.Object.FindFirstObjectByType<Helm>(); var b = h.boats[0]; var cam = h.sailor.view;
var blade = b.Look.RudderBlade; var mid = blade.position; var eyes = cam.transform.position;
bool inside = UnityEngine.GeometryUtility.TestPlanesAABB(UnityEngine.GeometryUtility.CalculateFrustumPlanes(cam), blade.GetComponent<UnityEngine.Renderer>().bounds);
var vp = cam.WorldToViewportPoint(mid);
bool midIn = vp.z > 0f && vp.x > 0f && vp.x < 1f && vp.y > 0f && vp.y < 1f;
string hit = UnityEngine.Physics.Linecast(eyes, mid, out var r, ~0, UnityEngine.QueryTriggerInteraction.Ignore) ? r.collider.name + " at " + r.distance.ToString("0.00") : "nothing";
var e = b.transform.InverseTransformPoint(eyes);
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
int seen = 0, dry = 0;
for (int i = 0; i < 7; i++) for (int j = 0; j < 7; j++)
{
    var p = blade.TransformPoint(new UnityEngine.Vector3(0f, i / 6f - 0.5f, j / 6f - 0.5f));
    if (SeaInScene.Handed.InScene.HeightAt(p) > p.y) continue;
    dry++;
    var q = cam.WorldToViewportPoint(p);
    if (q.z > 0f && q.x > 0f && q.x < 1f && q.y > 0f && q.y < 1f && drawn(p) == null) seen++;
}
UnityEngine.Physics.queriesHitBackfaces = backs;
foreach (var c in copies) UnityEngine.Object.Destroy(c);
return string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0,-12}   view: eyes at ({1:0.00}, {2:0.00}, {3:0.00}) on the boat, looking aft {4:0} deg down | blade in the frustum {5}, its middle on screen at ({6:0.00}, {7:0.00}) {8} | {9:0.00} m from the eyes, {10:0.00} m above the sea | the ray to it hits {11} (colliders), {12} (the drawn hull) | of 49 points on the blade {13} above the sea, {14} of them seen",
  b.design.name, e.x, e.y, e.z, ${down}, inside, vp.x, vp.y, midIn, (mid - eyes).magnitude, mid.y - SeaInScene.Handed.InScene.HeightAt(mid), hit, hullHit, dry, seen);`;

try {
  await editor.ready();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && SeaInScene.Handed.InScene != null && UnityEngine.Time.time > 4f' });
  await ev(`SkyInScene.Handed.InScene.driveSea = false; var w = SeaInScene.Handed.InScene.weather; w.windStrength = ${wind}f; SeaInScene.Handed.InScene.weather = w; return w.windStrength;`);
  let k = 0;
  for (const design of ['Raft', 'Canoe', 'Longship']) {
    for (const side of [-1, 0, 1]) {
      k++;
      await ev(`var h = UnityEngine.Object.FindFirstObjectByType<Helm>(); var b = h.boats[0];
if (b.design.name != BoatDesign.${design}.name) { b.design = BoatDesign.${design}; b.Build(); }
var at = new UnityEngine.Vector3(-2500f + ${k} * 120f, 0f, -2000f); at.y = SeaInScene.Handed.InScene.HeightAt(at);
b.Body.linearVelocity = UnityEngine.Vector3.forward * 1.2f; b.Body.angularVelocity = UnityEngine.Vector3.zero;
b.Body.position = at; b.Body.rotation = UnityEngine.Quaternion.identity; b.transform.SetPositionAndRotation(at, UnityEngine.Quaternion.identity);
b.Bilge.Empty(); b.Sail.set = 0f; b.row = 1f; b.steer = 0f;
h.sailor.Board(b); h.sailor.TestTake(Grip.Tiller, new UnityEngine.Vector2(${side}f, 0f));
return 1;`);
      await after(1);
      await after(10, 'var b = UnityEngine.Object.FindFirstObjectByType<Helm>().boats[0]; System.AppDomain.CurrentDomain.SetData("b36h", b.transform.eulerAngles.y); ');
      console.log(await ev(report(side)));
      await ev(`var s = UnityEngine.Object.FindFirstObjectByType<Helm>().sailor; var f = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
typeof(Sailor).GetField("yaw", f).SetValue(s, 180f); typeof(Sailor).GetField("pitch", f).SetValue(s, ${down}f); return 1;`);
      await after(0.5);
      console.log(await ev(view));
      if (out) {
        const name = `${design.toLowerCase()}-${side === -1 ? 'port' : side === 0 ? 'amidships' : 'starboard'}`;
        await ev('return 1;'); await ev('return 1;');
        if (!(await editor.capture(path.join(out, `${name}.png`)))) console.log(`capture failed: ${name}`);
      }
    }
  }
  await editor.stopPlay();
  await editor.autoTick(false);
} catch (e) { editor.fail(e); }
