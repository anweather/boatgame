#!/usr/bin/env node
// The forest island's cliffs touched (C185), in Play mode in the open Editor: a walker stood behind the waterfall under its cap and under an overhang of the sea cliff (where it stands after 3 s, how far over the rock's own ground, the rock over its head and whether that rock is the cliff's drawn mesh), then the raft rowed at the face at 2.5 m/s until it stops (the rock it stopped on, whether that rock is drawn where it is solid, and the gap between the hull and the rock it is stopped by). "cliffs touched: as meant" when all three hold.
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/land/cliffs.mjs [--along 380] [--under 310] [--hour 12]`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? Number(args[i + 1]) : d; };
const along = flag('--along', 380), under = flag('--under', 310), hour = flag('--hour', 12);

const pre = `var inv = System.Globalization.CultureInfo.InvariantCulture; var s = Sailor.Mine; var plan = IslandPlan.Forest(Islands.Instance.seed); var c2 = plan.centre;
RaisedIsland forest = null; foreach (var b in Islands.Instance.Raised) if (b.plan.kind == plan.kind && (b.plan.centre - c2).sqrMagnitude < 1f) forest = b;
var rock = forest != null ? CliffsStep.RockOf(forest) : null;
string Hit(UnityEngine.RaycastHit h) { var r = h.collider.GetComponent<UnityEngine.MeshRenderer>(); var f = h.collider.GetComponent<UnityEngine.MeshFilter>(); bool drawn = r != null && r.enabled && f != null && h.collider is UnityEngine.MeshCollider mc && mc.sharedMesh == f.sharedMesh; return h.collider.name.Replace(' ', '_') + " " + (drawn ? "drawn" : "undrawn"); }`;
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`));

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };

async function standAt(spotCode, what) {
  const where = await ev(`${spotCode} var w = new UnityEngine.Vector3(spot.x + c2.x, y + 1f, spot.y + c2.y); s.Strand(w, yaw); s.TestMove(UnityEngine.Vector2.zero); return string.Format(inv, "{0:0.00} {1:0.00} {2:0.00}", w.x, w.y, w.z);`);
  await editor.until(`return Islands.Instance.Ready;`, { seconds: 240, every: 1000, what: `the forest island and its cliffs near ${what}` });
  const ground = Number(await ev(`${spotCode} return rock == null ? "nan" : rock.GroundBelow(new UnityEngine.Vector3(spot.x, y + 1f, spot.y)).ToString("0.000", inv);`));
  await ev(`${spotCode} var w = new UnityEngine.Vector3(spot.x + c2.x, ${ground}f + 0.05f, spot.y + c2.y); s.Strand(w, yaw); s.TestMove(UnityEngine.Vector2.zero); return 1;`);
  await editor.frames(30);
  await new Promise((r) => setTimeout(r, 3000));
  const [fy, room, over] = (await ev(`var f = s.transform.position; string over = "nothing"; float room = -1f; if (UnityEngine.Physics.Raycast(f + UnityEngine.Vector3.up * 1f, UnityEngine.Vector3.up, out var h, 40f, ~0, UnityEngine.QueryTriggerInteraction.Ignore)) { room = h.point.y - f.y; over = Hit(h); } return string.Format(inv, "{0:0.000}|{1:0.00}|{2}", f.y, room, over);`)).split('|');
  const off = Number(fy) - ground;
  check(Math.abs(off) < 0.25 && Number(room) > 1.9 && over.includes('Cliff') && over.includes(' drawn'), `${what}: stands ${off.toFixed(2)} m over the rock's ground (${ground.toFixed(2)} m), ${Number(room).toFixed(2)} m from the feet to the rock over it (${over})`);
}

try {
  await take('cliffs.mjs');
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Islands.Instance != null && Islands.Instance.Ready' });
  await ev(`SkyInScene.Handed.InScene.SetHour(${hour}f); return 1;`);
  await standAt(`var cl = ForestCliffs.Of(plan); var spot = cl.falls.frame.World(ForestCliffs.FallsReach, -2.5f); float y = cl.beds.bench + 1.5f; var o = cl.falls.frame.Out(ForestCliffs.FallsReach); float yaw = UnityEngine.Mathf.Atan2(o.x, o.y) * UnityEngine.Mathf.Rad2Deg;`, 'behind the waterfall');
  await standAt(`var cl = ForestCliffs.Of(plan); var (spot, gy) = ForestCliffs.UnderOverhang(cl, ${under}f); float y = gy + 0.5f; var o = cl.sea.frame.Out(${under}f); float yaw = UnityEngine.Mathf.Atan2(o.x, o.y) * UnityEngine.Mathf.Rad2Deg;`, 'under the sea cliff\'s overhang');

  await ev(`Boat raft = null; foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.IsTheRaft) raft = b;
var cl = ForestCliffs.Of(plan); var o = cl.sea.frame.Out(${along}f); var at2 = cl.sea.frame.World(${along}f, 30f) + c2;
var inward = new UnityEngine.Vector3(-o.x, 0f, -o.y);
var pos = raft.Afloat.Floating(SeaInScene.Handed, new UnityEngine.Vector3(at2.x, 0f, at2.y)); var rot = UnityEngine.Quaternion.LookRotation(inward);
raft.Body.position = pos; raft.transform.position = pos; raft.Body.rotation = rot; raft.transform.rotation = rot;
raft.Body.linearVelocity = UnityEngine.Vector3.zero; raft.Body.angularVelocity = UnityEngine.Vector3.zero;
if (s.boat != raft) s.Board(raft); s.TestMove(UnityEngine.Vector2.zero); raft.Sail.set = 0f; raft.row = 0f; raft.steer = 0f; return 1;`);
  await editor.until(`return Islands.Instance.Ready;`, { seconds: 240, every: 1000, what: 'the cliffs near the raft' });
  await ev(`Boat raft = null; foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.IsTheRaft) raft = b; raft.Body.linearVelocity = raft.transform.forward * 2.5f; raft.row = 1f; return 1;`);
  let last = null, still = 0;
  for (let t = 0; t < 60; t++) {
    await new Promise((r) => setTimeout(r, 1000));
    const p = (await ev(`Boat raft = null; foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.IsTheRaft) raft = b; var q = raft.Body.position; return string.Format(inv, "{0:0.00} {1:0.00}", q.x, q.z);`)).split(' ').map(Number);
    if (last && Math.hypot(p[0] - last[0], p[1] - last[1]) < 0.15) still++; else still = 0;
    last = p;
    if (still >= 4) break;
  }
  const said = await ev(`Boat raft = null; foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.IsTheRaft) raft = b; raft.row = 0f;
var hulls = raft.GetComponentsInChildren<UnityEngine.Collider>(); float gap = 99f; string what = "nothing"; float travelled = 0f;
var cl = ForestCliffs.Of(plan); var start = cl.sea.frame.World(${along}f, 30f) + c2; travelled = (new UnityEngine.Vector2(raft.Body.position.x, raft.Body.position.z) - start).magnitude;
foreach (var hull in hulls) { if (hull.isTrigger) continue;
  var others = UnityEngine.Physics.OverlapBox(hull.bounds.center, hull.bounds.extents + UnityEngine.Vector3.one * 0.6f, UnityEngine.Quaternion.identity, ~0, UnityEngine.QueryTriggerInteraction.Ignore);
  foreach (var other in others) { if (!other.name.StartsWith("Cliff")) continue;
    var near = other.ClosestPoint(hull.bounds.center); var back = hull.ClosestPoint(near); float d = (near - back).magnitude;
    if (d < gap) { gap = d; var r = other.GetComponent<UnityEngine.MeshRenderer>(); var f = other.GetComponent<UnityEngine.MeshFilter>(); what = other.name.Replace(' ', '_') + ((r != null && r.enabled && f != null && other is UnityEngine.MeshCollider mc && mc.sharedMesh == f.sharedMesh) ? " drawn" : " undrawn"); } } }
var ground = Islands.Instance.GroundBelow(new UnityEngine.Vector3(raft.Body.position.x, 1f, raft.Body.position.z));
return string.Format(inv, "{0:0.000}|{1}|{2:0.0}|{3:0.00}", gap, what, travelled, ground);`);
  const [gap, what, travelled, ground] = said.split('|');
  check(Number(gap) < 0.3 && what.includes('Cliff') && what.includes(' drawn'), `the raft rowed at the face: stopped after ${travelled} m against ${what}, ${Number(gap).toFixed(2)} m between hull and rock; the ground under it for a hull ${ground} m`);
  await editor.stopPlay();
  console.log(ok ? 'cliffs touched: as meant' : 'cliffs touched: NOT as meant');
  process.exit(ok ? 0 : 1);
} catch (e) { editor.fail(e); }
