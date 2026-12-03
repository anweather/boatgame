#!/usr/bin/env node
// A raft run aground and got off again (B187), in Play mode in the open Editor: at the home beach, the wreck island's beach and the home reef's shallowest coral, the raft is run in at speed with its oars full ahead (or laid high on the shore), then rowed full astern; if it is still on after the rowing, the player gets off at the bow and walks into it from the water. Prints the seconds each took to get it 3 m back and afloat.
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/boats/aground.mjs [home wreck reef] [--high 0.1] [--sail] [--row 30] [--push 40]
    for each place: the raft brought 25 m off the shore facing it at 2.5 m/s with both oars full ahead until it
    stops aground (40 s at most), or with --high laid on the shore where the water is that deep (m) under its middle (less than 0: ground that far over the still sea);
    then rowed full astern (--row seconds) and, if it is not off, the player in the water at the bow walking into it
    (--push seconds). --sail keeps the sail set throughout (its sheet as it is). A line a place: where it stopped,
    then the seconds the rowing and the push took to get it 3 m back and afloat, or how far it got`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? Number(args[i + 1]) : d; };
const places = args.filter((a, i) => !a.startsWith('--') && !(i > 0 && args[i - 1].startsWith('--') && args[i - 1] !== '--sail'));
const high = flag("--high", -99), rowFor = flag('--row', 30), pushFor = flag('--push', 40), sail = args.includes('--sail');

const start = (place) => `Boat raft = null; foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.IsTheRaft) raft = b;
var inv = System.Globalization.CultureInfo.InvariantCulture; int seed = Islands.Instance.seed; var home = IslandPlan.Home(seed);
string place = "${place}"; float high = ${high}f; bool laid = high > -50f;
UnityEngine.Vector2 Turned(UnityEngine.Vector2 v, float deg) { float a = deg * UnityEngine.Mathf.Deg2Rad; return new UnityEngine.Vector2(v.x * UnityEngine.Mathf.Cos(a) - v.y * UnityEngine.Mathf.Sin(a), v.x * UnityEngine.Mathf.Sin(a) + v.y * UnityEngine.Mathf.Cos(a)); }
UnityEngine.Vector2 c, dir; float shore = -1f;
if (place == "home") { c = home.centre; dir = Turned((home.DockHead - home.centre).normalized, 25f); }
else if (place == "wreck") { var w = IslandPlan.Wreck(seed); c = w.centre; dir = Turned((home.DockHead - w.centre).normalized, 30f); }
else { c = home.centre; float br = 315f * UnityEngine.Mathf.Deg2Rad; dir = new UnityEngine.Vector2(UnityEngine.Mathf.Sin(br), UnityEngine.Mathf.Cos(br)); }
if (place == "reef") { float best = -99f; for (float r = 150f; r < 240f; r += 0.5f) { float h = Islands.Instance.HeightAt(c + dir * r); if (h > best) { best = h; shore = r; } } }
else for (float r = 400f; r > 0f; r -= 0.25f) if (Islands.Instance.HeightAt(c + dir * r) > (laid ? -high : -0.1f)) { shore = r; break; }
var inward = new UnityEngine.Vector3(-dir.x, 0f, -dir.y);
var at2 = c + dir * (laid ? shore : shore + 25f);
var pos = raft.Afloat.Floating(SeaInScene.Handed, new UnityEngine.Vector3(at2.x, 0f, at2.y));
if (laid) pos.y = UnityEngine.Mathf.Max(pos.y, Islands.Instance.HeightAt(at2) + raft.design.depth + 0.1f);
var rot = UnityEngine.Quaternion.LookRotation(inward);
raft.Body.position = pos; raft.transform.position = pos; raft.Body.rotation = rot; raft.transform.rotation = rot;
raft.Body.linearVelocity = laid ? UnityEngine.Vector3.zero : inward * 2.5f; raft.Body.angularVelocity = UnityEngine.Vector3.zero;
if (Sailor.Mine != null && Sailor.Mine.boat != raft) Sailor.Mine.Board(raft);
if (Sailor.Mine != null) Sailor.Mine.TestMove(UnityEngine.Vector2.zero);
raft.Sail.set = ${sail ? 1 : 0}f; raft.row = laid ? 0f : 1f; raft.steer = 0f;
var result = new float[] { -1f, -1f, -1f, -1f, -1f, -1f, -1f, 0f, 0f };
System.AppDomain.CurrentDomain.SetData("aground.result", result);
float t0 = GameClock.Time, stuckSince = -1f, phaseAt = t0; int phase = 0; var stuckAt = pos;
UnityEditor.EditorApplication.CallbackFunction f = null; double last = -1;
float Back() { var p = raft.Body.position; return UnityEngine.Vector3.Dot(new UnityEngine.Vector3(stuckAt.x - p.x, 0f, stuckAt.z - p.z), inward); }
void Next(int to) { phase = to; phaseAt = GameClock.Time; }
f = () => { if (!UnityEngine.Application.isPlaying) { UnityEditor.EditorApplication.update -= f; return; } if (GameClock.Now == last) return; last = GameClock.Now;
  float t = GameClock.Time; var v = raft.Body.linearVelocity; float sp = new UnityEngine.Vector2(v.x, v.z).magnitude;
  if (phase == 0) {
    if (sp < 0.15f && raft.Afloat.Aground) { if (stuckSince < 0f) stuckSince = t; } else stuckSince = -1f;
    if ((laid && t - t0 > 4f) || (stuckSince > 0f && t - stuckSince > 3f) || t - t0 > 40f) {
      stuckAt = raft.Body.position; var sxz = new UnityEngine.Vector2(stuckAt.x, stuckAt.z);
      result[0] = raft.Afloat.Aground ? 1f : 0f; result[1] = SeaInScene.Handed.InScene.HeightAt(stuckAt) - Islands.Instance.HeightAt(sxz); result[2] = UnityEngine.Vector3.Dot(new UnityEngine.Vector3(stuckAt.x - pos.x, 0f, stuckAt.z - pos.z), inward);
      raft.row = -1f; Next(1); } }
  else if (phase == 1) {
    if (Back() > 3f && !raft.Afloat.Aground) { result[3] = t - phaseAt; raft.row = 0f; Next(3); }
    else if (t - phaseAt > ${rowFor}f) { result[4] = Back(); raft.row = 0f;
      var bow = raft.Body.position + inward * (raft.design.length * 0.5f + 0.55f); bow.y = Islands.Instance.HeightAt(new UnityEngine.Vector2(bow.x, bow.z));
      if (Sailor.Mine != null) { Sailor.Mine.Strand(bow, UnityEngine.Quaternion.LookRotation(-inward).eulerAngles.y); Sailor.Mine.TestClose(false); Sailor.Mine.TestMove(new UnityEngine.Vector2(0f, 1f)); }
      Next(2); } }
  else if (phase == 2) {
    result[8] += 1f; if (Sailor.Mine != null && Sailor.Mine.Shoving == raft) result[7] += 1f;
    if (Back() > 3f && !raft.Afloat.Aground) { result[5] = t - phaseAt; if (Sailor.Mine != null) Sailor.Mine.TestMove(UnityEngine.Vector2.zero); Next(3); }
    else if (t - phaseAt > ${pushFor}f) { result[6] = Back(); if (Sailor.Mine != null) Sailor.Mine.TestMove(UnityEngine.Vector2.zero); Next(3); } }
  else { UnityEditor.EditorApplication.update -= f; System.AppDomain.CurrentDomain.SetData("aground.done", 1); } };
System.AppDomain.CurrentDomain.SetData("aground.done", 0);
UnityEditor.EditorApplication.update += f;
return 1;`;

async function one(place) {
  await editor.evaluate(start(place));
  await editor.until('var d = System.AppDomain.CurrentDomain.GetData("aground.done"); return d != null && (int)d == 1;', { seconds: 400, every: 2000, what: `the raft at ${place} done` });
  const r = editor.text(await editor.evaluate('var r = (float[])System.AppDomain.CurrentDomain.GetData("aground.result"); var inv = System.Globalization.CultureInfo.InvariantCulture; return string.Join(" ", System.Array.ConvertAll(r, x => x.ToString("0.00", inv)));')).split(' ').map(Number);
  const [aground, water, ran, rowed, rowBack, pushed, pushBack, shoving, frames] = r;
  const leaning = frames > 0 ? ` (walking into the hull ${Math.round(100 * shoving / frames)}% of the frames)` : "";
  const how = rowed >= 0 ? `rowing astern got it off in ${rowed.toFixed(1)} s`
    : `rowing astern did NOT get it off in ${rowFor} s (${rowBack.toFixed(1)} m back); ` + (pushed >= 0 ? `walking into the bow from the water got it off in ${pushed.toFixed(1)} s${leaning}` : `the push did NOT in ${pushFor} s (${pushBack.toFixed(1)} m back${leaning})`);
  console.log(`${place}${high > -50 ? `, laid high (${high} m of water)` : ', run in at 2.5 m/s'}${sail ? ', the sail set' : ''}: ${aground ? 'aground' : 'NOT aground'} ${high > -50 ? "" : `${ran.toFixed(1)} m in `}in ${water.toFixed(2)} m of water; ${how}`);
}

try {
  await take('aground.mjs');
  await editor.ready();
  if (!(await editor.playing())) await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && UnityEngine.Camera.main != null && Castaway.Instance != null' });
  for (const p of places.length ? places : ['home', 'wreck', 'reef']) await one(p);
  await editor.evaluate('foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.IsTheRaft) b.row = 0f; return 1;');
  await editor.stopPlay();
} catch (e) {
  editor.fail(e);
}
