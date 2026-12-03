#!/usr/bin/env node
// A lashed pair run aground by its joined hull first (B341), in Play mode in the open Editor: at the home beach and the home reef's shallowest coral, the raft alone and then the raft with the first own raft lashed to its side by two beams (BoatLashing.Lash) are set so the leading hull (the lashed one, or the raft alone) is 20 m off the shore's point, heading 45 degrees off the shore with the lashed hull on the shore's side, at 2.5 m/s with the oars full ahead, for --seconds. Each step it reads how deep each hull's shape goes under the ground (Islands.HeightAt under every point of its collider), how far the craft went, and whether each hull touched, struck and was holed.
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/boats/lash-ground.mjs [beach reef laid] [--seconds 45]
    for each place: the raft alone, then the lashed pair, run in with the lashed hull leading (laid: laid still along the beach with the leading hull's middle on dry sand); the deepest each hull went into the ground (under 0.1 m), how far in, aground, struck and holed`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? Number(args[i + 1]) : d; };
const seconds = flag('--seconds', 45);
const places = args.filter((a, i) => !a.startsWith('--') && !(i > 0 && args[i - 1].startsWith('--')));

const pre = `Boat raft = null; foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.IsTheRaft) raft = b;
var mate = OwnRafts.Instance.rafts[0]; var inv = System.Globalization.CultureInfo.InvariantCulture; int seed = Islands.Instance.seed; var home = IslandPlan.Home(seed);`;

const run = (place, lashed) => `${pre}
string place = "${place}"; bool lashed = ${lashed};
UnityEngine.Vector2 Turned(UnityEngine.Vector2 v, float deg) { float a = deg * UnityEngine.Mathf.Deg2Rad; return new UnityEngine.Vector2(v.x * UnityEngine.Mathf.Cos(a) - v.y * UnityEngine.Mathf.Sin(a), v.x * UnityEngine.Mathf.Sin(a) + v.y * UnityEngine.Mathf.Cos(a)); }
var c = home.centre; UnityEngine.Vector2 dir; float shore = -1f;
if (place == "beach" || place == "laid") dir = Turned((home.DockHead - home.centre).normalized, 25f);
else { float br = 315f * UnityEngine.Mathf.Deg2Rad; dir = new UnityEngine.Vector2(UnityEngine.Mathf.Sin(br), UnityEngine.Mathf.Cos(br)); }
if (place == "reef") { float best = -99f; for (float r = 150f; r < 240f; r += 0.5f) { float h = Islands.Instance.HeightAt(c + dir * r); if (h > best) { best = h; shore = r; } } for (float r = 240f; r > 150f; r -= 0.5f) if (Islands.Instance.HeightAt(c + dir * r) > -0.2f) { shore = r; break; } }
else for (float r = 400f; r > 0f; r -= 0.25f) if (Islands.Instance.HeightAt(c + dir * r) > (place == "laid" ? 0.15f : -0.1f)) { shore = r; break; }
bool laid = place == "laid";
var inward = new UnityEngine.Vector3(-dir.x, 0f, -dir.y);
UnityEngine.Vector3 heading = UnityEngine.Quaternion.Euler(0f, laid ? 90f : 45f, 0f) * inward;
if (!laid && UnityEngine.Vector3.Dot(UnityEngine.Vector3.Cross(UnityEngine.Vector3.up, heading), inward) > 0f) heading = UnityEngine.Quaternion.Euler(0f, -45f, 0f) * inward;
var rot = UnityEngine.Quaternion.LookRotation(heading);
var target = c + dir * shore;
var far = new UnityEngine.Vector3(target.x, 0f, target.y) - heading * 20f + inward * -200f;
var start = raft.Afloat.Floating(SeaInScene.Handed, far);
raft.Body.position = start; raft.transform.SetPositionAndRotation(start, rot); raft.Body.rotation = rot; raft.Afloat.Jumped();
if (lashed && mate.LashedTo == null) {
  var side = start + rot * UnityEngine.Vector3.right * (raft.design.beam + 1.2f);
  OwnRafts.Instance.Lay(mate, mate.Afloat.Floating(SeaInScene.Handed, side), rot);
  var a = BoatLashing.Lash(raft, mate); var b2 = BoatLashing.Lash(raft, mate);
}
var leadLocal = lashed ? raft.transform.InverseTransformPoint(mate.transform.position) : UnityEngine.Vector3.zero;
leadLocal.y = 0f;
if (laid && UnityEngine.Vector3.Dot(rot * leadLocal, inward) < 0f) { heading = -heading; rot = UnityEngine.Quaternion.LookRotation(heading); }
else if (UnityEngine.Vector3.Dot(rot * leadLocal, inward) < 0f) { heading = UnityEngine.Quaternion.Euler(0f, -90f, 0f) * heading; if (UnityEngine.Vector3.Dot(UnityEngine.Quaternion.LookRotation(heading) * leadLocal, inward) < 0f) heading = UnityEngine.Quaternion.Euler(0f, 180f, 0f) * heading; rot = UnityEngine.Quaternion.LookRotation(heading); }
var lead = rot * leadLocal;
var aim = new UnityEngine.Vector3(target.x, 0f, target.y) - (laid ? UnityEngine.Vector3.zero : heading * 20f) - lead;
var pos = raft.Afloat.Floating(SeaInScene.Handed, aim);
raft.Body.position = pos; raft.transform.SetPositionAndRotation(pos, rot); raft.Body.rotation = rot; raft.Afloat.Jumped(); UnityEngine.Physics.SyncTransforms();
raft.Body.linearVelocity = laid ? UnityEngine.Vector3.zero : heading * 2.5f; raft.Body.angularVelocity = UnityEngine.Vector3.zero;
if (Sailor.Mine != null && Sailor.Mine.boat != raft) Sailor.Mine.Board(raft);
if (Sailor.Mine != null) Sailor.Mine.TestMove(UnityEngine.Vector2.zero);
raft.Sail.set = 0f; raft.row = laid ? 0f : 1f; raft.steer = 0f; raft.Bilge.holed = 0f; if (lashed) mate.Bilge.holed = 0f;
UnityEngine.Vector3[] Points(Boat b) { var m = b.GetComponent<UnityEngine.MeshCollider>().sharedMesh; return m.vertices; }
var raftPoints = Points(raft); var matePoints = Points(mate);
float Deepest(Boat b, UnityEngine.Vector3[] pts) { float most = 0f; foreach (var p in pts) { var w = b.transform.TransformPoint(p); most = UnityEngine.Mathf.Max(most, Islands.Instance.HeightAt(new UnityEngine.Vector2(w.x, w.z)) - w.y); } return most; }
var result = new float[] { 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, UnityEngine.Vector3.Dot(lead, inward), 0f };
System.AppDomain.CurrentDomain.SetData("lashground.result", result);
System.AppDomain.CurrentDomain.SetData("lashground.done", 0);
float t0 = GameClock.Time; double last = -1;
UnityEditor.EditorApplication.CallbackFunction f = null;
f = () => { if (!UnityEngine.Application.isPlaying) { UnityEditor.EditorApplication.update -= f; return; } if (GameClock.Now == last) return; last = GameClock.Now;
  result[0] = UnityEngine.Mathf.Max(result[0], Deepest(raft, raftPoints));
  if (lashed) result[1] = UnityEngine.Mathf.Max(result[1], Deepest(mate, matePoints));
  result[2] = UnityEngine.Mathf.Max(result[2], UnityEngine.Vector3.Dot(raft.Body.position - pos, heading));
  if (raft.Afloat.Aground) result[3] = 1f; if (lashed && mate.Afloat.Aground) result[4] = 1f;
  result[5] = UnityEngine.Mathf.Max(result[5], raft.Afloat.StruckAt > t0 ? raft.Afloat.StruckBy : 0f); if (lashed) result[6] = UnityEngine.Mathf.Max(result[6], mate.Afloat.StruckAt > t0 ? mate.Afloat.StruckBy : 0f);
  result[7] = raft.Bilge.holed; result[8] = lashed ? mate.Bilge.holed : 0f;
  var v = raft.Body.linearVelocity; result[9] = new UnityEngine.Vector2(v.x, v.z).magnitude; result[10] = lashed && mate.LashedTo == raft ? 1f : 0f; result[12] = UnityEngine.Mathf.Max(result[12], Islands.Instance.HeightAt(new UnityEngine.Vector2((lashed ? mate : raft).transform.position.x, (lashed ? mate : raft).transform.position.z)));
  if (GameClock.Time - t0 > ${seconds}f) { raft.row = 0f; UnityEditor.EditorApplication.update -= f; System.AppDomain.CurrentDomain.SetData("lashground.done", 1); } };
UnityEditor.EditorApplication.update += f;
return 1;`;

let ok = true;
async function one(place, lashed) {
  await editor.evaluate(run(place, lashed));
  await editor.until('var d = System.AppDomain.CurrentDomain.GetData("lashground.done"); return d != null && (int)d == 1;', { seconds: seconds * 10 + 120, every: 1000, what: `${place} done` });
  const [raftDeep, mateDeep, went, raftAground, mateAground, raftStruck, mateStruck, raftHoled, mateHoled, speed, still, shoreward, highest] = editor.text(await editor.evaluate('var r = (float[])System.AppDomain.CurrentDomain.GetData("lashground.result"); var inv = System.Globalization.CultureInfo.InvariantCulture; return string.Join(" ", System.Array.ConvertAll(r, x => x.ToString("0.000", inv)));')).split(' ').map(Number);
  const say = (n, deep, aground, struck, holed) => `${n} ${deep.toFixed(3)} m into the ground at the deepest, ${aground ? 'aground' : 'never aground'}${struck > 0 ? `, struck at ${(struck * 1.944).toFixed(1)} knots` : ''}${holed > 0 ? `, holed ${holed.toFixed(1)} L/s` : ''}`;
  console.log(`${place}, ${lashed ? 'the lashed pair' : 'the raft alone'}: went ${went.toFixed(1)} m along its way, ${speed.toFixed(2)} m/s at the end${lashed ? `, still lashed ${still ? 'yes' : 'NO'}, the lashed hull ${shoreward.toFixed(1)} m nearer the shore than the raft` : ''}; the ground under the leading hull's middle at most ${highest.toFixed(2)} m`);
  console.log(`  ${say('the raft', raftDeep, raftAground, raftStruck, raftHoled)}`);
  if (lashed) {
    console.log(`  ${say('the lashed raft', mateDeep, mateAground, mateStruck, mateHoled)}`);
    const good = mateDeep < 0.1;
    console.log(`${good ? 'ok  ' : 'NOT '} ${place}: the lashed hull ${mateDeep.toFixed(3)} m into the ground (under 0.1)`);
    ok = ok && good;
  }
}

try {
  await take('lash-ground.mjs');
  await editor.ready();
  await editor.stopPlay().catch(() => { });
  await editor.openScene();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && UnityEngine.Camera.main != null && Castaway.Instance != null && OwnRafts.Instance != null && Sailor.Mine != null && Islands.Instance != null && Islands.Instance.Ready' });
  await editor.evaluate('SkyInScene.Handed.InScene.SetHour(10f); SkyInScene.Handed.InScene.driveSea = false; var sea = SeaInScene.Handed.InScene; var w = sea.weather; w.windStrength = 0.5f; w.gusts = 0f; sea.weather = w; return 1;');
  for (const p of places.length ? places : ['beach', 'reef', 'laid']) {
    await one(p, false);
    await one(p, true);
  }
  const { ours } = await editor.gameErrors();
  if (ours.length) { console.log(`NOT  errors in the console: ${ours.length} (${String(ours[0]).slice(0, 200)})`); ok = false; }
} catch (e) {
  editor.fail(e);
  ok = false;
} finally {
  await editor.evaluate('if (SkyInScene.Handed.InScene != null) SkyInScene.Handed.InScene.driveSea = true; return 1;').catch(() => { });
  await editor.stopPlay().catch(() => { });
  await editor.autoTick(false).catch(() => { });
}
console.log(ok ? 'lash-ground: both hulls ground' : 'lash-ground: the lashed hull goes through the ground');
process.exit(ok ? 0 : 1);
