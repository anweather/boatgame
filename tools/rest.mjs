#!/usr/bin/env node
// Resting, checked in play (B120): Play mode in the open Editor, begun wrecked. On the beach: the eyes' height and the pace standing, crouched while walking, sitting, lying and standing again; a jump while sitting stands you up; no rest wading or swimming. Then aboard the raft laid 70 m off the village's dock: the raft's roll over 15 s windows with the crew kneeling, sitting and lying in its middle (and the crew's middle over the deck); sitting on its starboard edge facing out (legs over), staying aboard as it rocks, lying back, sitting up and standing by walking in; sitting at the tiller and still steering. Then at the dock's end: sitting on its edge, legs over, lying back, standing. In each seated pose looking down, tools/own-view.cs's share of the view that sees into the wrap or inside a limb (0% each). With --pictures <folder>: the view in each pose.
import { mkdirSync, readFileSync } from 'node:fs';
import path from 'node:path';
import * as editor from './lib/editor.mjs';
import { root } from './lib/machine.mjs';

const usage = `node tools/rest.mjs [--pictures <folder>] [--window <seconds, 15>] [--verbose]
    a line a check, the roll table, then "rest: as meant" or "rest: NOT as meant"`;

const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const pictures = flag('--pictures', null);
const windowSeconds = Number(flag('--window', 15));
const verbose = args.includes('--verbose');
const wait = (ms) => new Promise((r) => setTimeout(r, ms));
const measure = readFileSync(path.join(root, 'tools', 'own-view.cs'), 'utf8');

const pre = `var s = Sailor.Mine; var cam = UnityEngine.Camera.main.transform; var inv = System.Globalization.CultureInfo.InvariantCulture; var up = UnityEngine.Vector3.up;
UnityEngine.Vector3 Flat(UnityEngine.Vector3 v) { v.y = 0f; return v; }
float Yaw(UnityEngine.Vector3 d) => UnityEngine.Mathf.Atan2(d.x, d.z) * UnityEngine.Mathf.Rad2Deg;
Boat Raft() { foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.design.awash && !b.Stowed) return b; return null; }
UnityEngine.Vector3? Down() { var f = Flat(cam.forward); if (f.sqrMagnitude < 1e-4f) f = s.transform.forward; return cam.position + f.normalized * 0.2f - up * 10f; }`;
const ev = async (code) => {
  const said = editor.text(await editor.evaluate(`${pre} ${code}`));
  if (verbose) console.log(`    ${code.slice(0, 110).replace(/\s+/g, ' ')} => ${said}`);
  return said;
};

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };
const gizmos = (on) => editor.evaluate(`var t = typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.GameView"); foreach (var w in UnityEngine.Resources.FindObjectsOfTypeAll(t)) t.GetProperty("drawGizmos", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic).SetValue(w, ${on}); return 1;`);
async function picture(name) {
  if (!pictures) return;
  await gizmos(false);
  await wait(600);
  const file = path.join(path.resolve(pictures), `${name}.png`);
  await editor.capture(file);
  console.log(`    picture ${file}`);
}

const state = async () => {
  const t = (await ev('var f = s.transform.position; var e = cam.position; var local = s.Aboard ? s.Feet : f; return string.Format(inv, "{0} {1} {2:0.000} {3:0.000} {4} {5:0.000} {6:0.000} {7:0.000} {8:0.000} {9}", s.Pose, s.OnEdge, e.y - f.y, Flat(e - f).magnitude, s.Aboard, local.x, local.y, local.z, GameClock.Time, s.InAir);')).split(' ');
  return { pose: t[0], edge: t[1] === 'True', eyes: Number(t[2]), back: Number(t[3]), aboard: t[4] === 'True', at: t.slice(5, 8).map(Number), time: Number(t[8]), inAir: t[9] === 'True' };
};
const say = (st) => `${st.pose}${st.edge ? ' on the edge' : ''}, eyes ${st.eyes.toFixed(2)} m over the feet${st.back > 0.05 ? `, ${st.back.toFixed(2)} m back from them` : ''}`;
const press = async (settle = 900) => { await ev('s.TestRest(); return 1;'); await wait(settle); return state(); };
const reset = 's.TestTake(null, UnityEngine.Vector2.zero); s.TestMove(UnityEngine.Vector2.zero); s.TestRun(false);';

const views = [];
async function ownView(name) {
  await ev('s.TestLook(Down); return 1;');
  await wait(900);
  const said = [];
  for (let k = 0; k < 3; k++) {
    said.push(editor.text(await editor.evaluate(measure, { timeoutSeconds: 120 })));
    await wait(300);
  }
  const num = (line, key) => Number((line.match(new RegExp(`${key} (-?[0-9.]+)`)) ?? [0, NaN])[1]);
  const into = Math.max(...said.map((l) => num(l, 'into the wrap')));
  const inside = Math.max(...said.map((l) => num(l, 'inside')));
  const body = said.map((l) => num(l, 'body')).reduce((a, b) => a + b, 0) / said.length;
  const worst = said.map((l) => l.split(' | ').pop()).find((w) => w !== 'clear') ?? 'clear';
  const solid = said.map((l) => (l.match(/in something ([^|]+) \|/) ?? [0, '?'])[1].trim()).find((w) => w !== 'no') ?? 'no';
  views.push({ name, into, inside, body, worst, solid, pitch: num(said[0], 'pitch') });
  if (verbose || !/^into/.test(said[0])) console.log(`    ${said.join('\n    ')}`);
  await picture(`${name}-looking-down`);
}

async function roll(seconds) {
  const rows = [];
  const end = Date.now() + seconds * 1000;
  while (Date.now() < end) {
    const t = (await ev('var r = Raft(); return string.Format(inv, "{0:0.000} {1:0.000} {2:0.000} {3}", GameClock.Time, UnityEngine.Mathf.Asin(UnityEngine.Mathf.Clamp(r.transform.right.y, -1f, 1f)) * UnityEngine.Mathf.Rad2Deg, r.transform.InverseTransformPoint(r.Body.worldCenterOfMass).y, s.boat == r);')).split(' ');
    rows.push({ t: Number(t[0]), roll: Number(t[1]), mid: Number(t[2]), aboard: t[3] === 'True' });
    await wait(150);
  }
  const mean = rows.reduce((a, r) => a + r.roll, 0) / rows.length;
  const rms = Math.sqrt(rows.reduce((a, r) => a + (r.roll - mean) ** 2, 0) / rows.length);
  const most = Math.max(...rows.map((r) => Math.abs(r.roll)));
  return { n: rows.length, mean, rms, most, mid: rows.reduce((a, r) => a + r.mid, 0) / rows.length, aboard: rows.every((r) => r.aboard) };
}

const middle = `${reset} var r = Raft(); s.Board(r, r.transform.position); s.TestLook(() => Raft().transform.position + Raft().transform.forward * 20f + up * 0.8f);`;
const starboard = 's.TestLook(() => Raft().transform.position + Raft().transform.right * 12f + up * 0.6f);';

try {
  await editor.ready();
  if (pictures) mkdirSync(path.resolve(pictures), { recursive: true });
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Sky.Instance != null && UnityEngine.Camera.main != null && Castaway.Instance != null && Sailor.Mine != null' });
  await editor.command('console clear');
  await editor.evaluate('Sky.Instance.SetHour(10f); return 1;');
  await wait(2000);

  await editor.evaluate('Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip;', { seconds: 120, what: 'the start ready on the beach' });
  await wait(1500);
  const beach = 'var c = Castaway.Instance; var way = Flat(c.Site - c.Camp).normalized;';
  const speed = async (seconds) => {
    const a = await state();
    await wait(seconds * 1000);
    const b = await state();
    return Math.hypot(b.at[0] - a.at[0], b.at[2] - a.at[2]) / (b.time - a.time);
  };
  await ev(`${reset} ${beach} s.Strand(c.Camp - way * 6f, Yaw(-way)); s.TestLook(() => s.transform.position + Flat(s.transform.forward) * 30f + up * 1.6f); return 1;`);
  await wait(1200);
  const standing = await state();
  await ev('s.TestMove(new UnityEngine.Vector2(0f, 1f)); return 1;');
  await wait(400);
  const walk = await speed(1);
  const crouched = await press(800);
  const crouchWalk = await speed(1);
  check(Math.abs(standing.eyes - 1.6) < 0.05 && crouched.pose === 'Crouched' && crouched.eyes < 1.25 && crouchWalk < walk * 0.65 && crouchWalk > walk * 0.35, `on the ground: standing ${say(standing)}, walking ${walk.toFixed(2)} m/s; the key while walking: ${say(crouched)}, ${crouchWalk.toFixed(2)} m/s`);
  await ownView('crouched');
  await ev('s.TestMove(UnityEngine.Vector2.zero); s.TestLook(() => s.transform.position + Flat(s.transform.forward) * 30f + up * 1.2f); return 1;');
  await wait(800);
  const stillCrouched = await state();
  const sitting = await press(1200);
  check(stillCrouched.pose === 'Crouched' && sitting.pose === 'Sitting' && !sitting.edge && Math.abs(sitting.eyes - 0.78) < 0.05, `stopped, still crouched; the key again, still: ${say(sitting)}`);
  await picture('ground-sitting');
  await ownView('ground-sitting');
  await ev('s.TestLook(() => s.transform.position + Flat(s.transform.forward) * 30f + up * 1.2f); return 1;');
  await wait(600);
  const lying = await press(1500);
  check(lying.pose === 'Lying' && lying.eyes < 0.5 && lying.back > 0.3, `again: ${say(lying)}`);
  await picture('ground-lying');
  await ownView('ground-lying');
  const sitAgain = await press(1200);
  await ev('s.TestMove(new UnityEngine.Vector2(0f, 1f)); return 1;');
  await wait(1200);
  await ev('s.TestMove(UnityEngine.Vector2.zero); return 1;');
  await wait(600);
  const up = await state();
  check(sitAgain.pose === 'Sitting' && up.pose === 'Up' && Math.abs(up.eyes - 1.6) < 0.05, `again: ${say(sitAgain)}; walking on: ${say(up)}`);
  const seatedAgain = await press(1200);
  await ev('s.TestJump(); return 1;');
  await wait(300);
  const jumped = await state();
  check(seatedAgain.pose === 'Sitting' && jumped.pose === 'Up' && !jumped.inAir && Math.abs(jumped.at[1] - seatedAgain.at[1]) < 0.05, `sitting, a jump stands you up and does not jump: ${say(jumped)}, in the air ${jumped.inAir}, the feet ${(jumped.at[1] - seatedAgain.at[1]).toFixed(2)} m higher`);

  const sea = `${beach} var plan = IslandPlan.Wreck(c.seed); UnityEngine.Vector3 Sea(float deep) { for (float d = 0f; d < 200f; d += 0.5f) { var p = c.Site + way * d; if (plan.Height(new UnityEngine.Vector2(p.x, p.z)) < -deep) return new UnityEngine.Vector3(p.x, -deep, p.z); } return c.Site + way * 30f; }`;
  await ev(`${reset} ${sea} s.Strand(Sea(0.7f), Yaw(way)); s.TestLook(() => s.transform.position + Flat(s.transform.forward) * 30f + up * 1.6f); return 1;`);
  await wait(2500);
  const wading = await press(900);
  await ev(`${reset} ${sea} s.Strand(Sea(2.5f) + way * 4f, Yaw(way)); return 1;`);
  await wait(2500);
  const swimming = await press(900);
  const swims = await ev('return s.Swimming.ToString();');
  check(wading.pose === 'Up' && swimming.pose === 'Up' && swims === 'True', `no rest in the water: wading 0.7 m deep the key leaves you ${wading.pose}; swimming, ${swimming.pose}`);

  await ev(`${reset} Castaway.Instance.SkipToVillage(); return 1;`);
  await editor.until('return Islands.Instance != null && Islands.Instance.Ready && Village.Instance != null;', { seconds: 120, what: 'the village built' });
  await ev('var r = Raft(); var home = IslandPlan.Home(Village.Instance.seed); var way = new UnityEngine.Vector3(home.villageWay.x, 0f, home.villageWay.y).normalized; var at = Village.Instance.DockHead + way * 70f; at.y = 0.2f; var turn = UnityEngine.Quaternion.LookRotation(new UnityEngine.Vector3(way.z, 0f, -way.x), up); r.MakeFast(null, 0f); r.Anchor.Stow(); r.Sail.set = 0f; r.Body.position = at; r.Body.rotation = turn; r.transform.SetPositionAndRotation(at, turn); r.Body.linearVelocity = r.Body.angularVelocity = UnityEngine.Vector3.zero; return 1;');
  await wait(4000);
  const upright = await ev('var r = Raft(); return string.Format(inv, "{0:0.00} {1}", r.transform.up.y, s.Aboard);');
  check(Number(upright.split(' ')[0]) > 0.9, `the raft laid 70 m off the village's dock, upright (its up ${upright})`);
  const windows = [];
  for (const [kind, presses] of [['kneeling', 0], ['sitting', 1], ['kneeling', 0], ['sitting', 1], ['lying', 2]]) {
    await ev(`${middle} return 1;`);
    await wait(1200);
    for (let k = 0; k < presses; k++) await press(600);
    const st = await state();
    const w = await roll(windowSeconds);
    windows.push({ kind, pose: st.pose, eyes: st.eyes, ...w });
  }
  console.log('\n| crew in the middle | pose | eyes over the deck | samples | roll mean | roll rms | roll most | the raft\'s middle of weight over its deck |');
  console.log('|---|---|---|---|---|---|---|---|');
  for (const w of windows) console.log(`| ${w.kind} | ${w.pose} | ${w.eyes.toFixed(2)} m | ${w.n} | ${w.mean.toFixed(2)} deg | ${w.rms.toFixed(2)} deg | ${w.most.toFixed(2)} deg | ${w.mid.toFixed(3)} m |`);
  console.log(`(${windowSeconds} s windows one after another at sea; the sea differs window to window, so the roll is a guide; the middle of weight is what the pose changes)\n`);
  const mids = Object.fromEntries(['kneeling', 'sitting', 'lying'].map((k) => [k, windows.filter((w) => w.kind === k).reduce((a, w, _, all) => a + w.mid / all.length, 0)]));
  check(windows.every((w) => w.pose === { kneeling: 'Up', sitting: 'Sitting', lying: 'Lying' }[w.kind]), `the poses held through each window: ${windows.map((w) => w.pose).join(', ')}`);
  check(mids.sitting < mids.kneeling - 0.005 && mids.lying < mids.sitting - 0.005, `the raft's middle of weight comes down with the crew: kneeling ${mids.kneeling.toFixed(3)} m, sitting ${mids.sitting.toFixed(3)}, lying ${mids.lying.toFixed(3)}`);

  await ev(`${reset} var r = Raft(); s.Board(r, r.transform.TransformPoint(new UnityEngine.Vector3(5f, 0f, 0f))); ${starboard} return 1;`);
  await wait(1500);
  const before = await state();
  const sat = await press(1500);
  const half = Number(await ev('var r = Raft(); return string.Format(inv, "{0:0.000}", HullShape.HalfWidth(r.design, s.Feet.z));'));
  check(sat.pose === 'Sitting' && sat.edge && Math.abs(sat.at[0]) > half - 0.2 && Math.abs(sat.at[0]) <= half, `aboard at sea, still and facing starboard: ${say(sat)}, the seat ${Math.abs(sat.at[0]).toFixed(2)} m out of the raft's ${half.toFixed(2)} (from ${Math.abs(before.at[0]).toFixed(2)})`);
  await picture('raft-edge');
  const rocked = await roll(20);
  const after = await state();
  check(rocked.aboard && after.pose === 'Sitting' && Math.hypot(after.at[0] - sat.at[0], after.at[2] - sat.at[2]) < 0.05, `sitting on the edge 20 s as the raft rocks (most ${rocked.most.toFixed(1)} deg, mean ${rocked.mean.toFixed(1)}): still aboard and seated, moved ${Math.hypot(after.at[0] - sat.at[0], after.at[2] - sat.at[2]).toFixed(3)} m`);
  await ownView('raft-edge');
  await ev(`${starboard} return 1;`);
  await wait(600);
  const lay = await press(1500);
  check(lay.pose === 'Lying' && lay.edge && lay.eyes < 0.5 && lay.back > 0.3, `again: ${say(lay)}`);
  await picture('raft-edge-lying');
  await ownView('raft-edge-lying');
  const satUp = await press(1200);
  check(satUp.pose === 'Sitting' && satUp.edge, `again: ${say(satUp)}`);
  await ev(`${starboard} s.TestMove(new UnityEngine.Vector2(0f, -0.3f)); return 1;`);
  await editor.until(`${pre} if (!s.Aboard || UnityEngine.Mathf.Abs(s.Feet.x) < 0.6f) { s.TestMove(UnityEngine.Vector2.zero); return true; } return false;`, { seconds: 10, every: 50, what: 'walking in' });
  await wait(900);
  const stood = await state();
  check(stood.pose === 'Up' && stood.aboard && Math.abs(stood.at[0]) < Math.abs(satUp.at[0]) - 0.2 && Math.abs(stood.eyes - 1) < 0.1, `walking in stands you up: ${say(stood)}, ${Math.abs(stood.at[0]).toFixed(2)} m out`);

  await ev(`${reset} var r = Raft(); s.Board(r); s.TestLook(() => Raft().transform.position + Raft().transform.forward * 20f + up * 0.8f); return 1;`);
  await wait(1200);
  const atTiller = await press(900);
  await ev('s.TestTake(Grip.Tiller, new UnityEngine.Vector2(1f, 0f)); return 1;');
  await wait(1500);
  const steer = await ev('var r = Raft(); return string.Format(inv, "{0} {1} {2:0.00} {3:0.0}", s.Pose, s.HasTiller, s.Steer, r.Rudder.angle);');
  check(atTiller.pose === 'Sitting' && /^Sitting True 1\.00/.test(steer) && Math.abs(Number(steer.split(' ')[3])) > 20, `sitting at the tiller, the hand still steers: ${steer} (pose, tiller in hand, steer, the rudder's angle)`);
  await picture('raft-tiller-sitting');
  await ev(`${reset} return 1;`);
  await wait(600);

  const dock = 'var v = Village.Instance; var home = IslandPlan.Home(v.seed); var way = new UnityEngine.Vector3(home.villageWay.x, 0f, home.villageWay.y).normalized; float G(UnityEngine.Vector3 p) { float best = -1000f; foreach (var h in UnityEngine.Physics.RaycastAll(p + up * 4f, UnityEngine.Vector3.down, 12f, ~0, UnityEngine.QueryTriggerInteraction.Ignore)) if (h.rigidbody == null) best = UnityEngine.Mathf.Max(best, h.point.y); return best; } var lip = v.DockHead - way * 4f; float top = G(lip); while (G(lip + way * 0.05f) > top - 0.3f && (lip - v.DockHead).magnitude < 6f) lip += way * 0.05f;';
  const lip = (await ev(`${reset} ${dock} s.Strand(new UnityEngine.Vector3(lip.x, top + 0.02f, lip.z) - way * 0.45f, Yaw(way)); s.TestLook(() => s.transform.position + way * 30f + up * 1.2f); return string.Format(inv, "{0:0.000} {1:0.000} {2:0.000} {3:0.000} {4:0.000}", lip.x, top, lip.z, way.x, way.z);`)).split(' ').map(Number);
  await wait(1500);
  const onDock = await press(1500);
  const fromLip = (st) => ((lip[0] - st.at[0]) * lip[3] + (lip[2] - st.at[2]) * lip[4]);
  check(onDock.pose === 'Sitting' && onDock.edge && Math.abs(fromLip(onDock) - 0.12) < 0.08 && Math.abs(onDock.eyes - 0.78) < 0.05, `at the dock's end (its top ${lip[1].toFixed(2)} m), still and facing out: ${say(onDock)}, the seat ${fromLip(onDock).toFixed(2)} m in from the end (stood 0.45 m in)`);
  await picture('dock-end');
  await ownView('dock-end');
  await ev(`${dock} s.TestLook(() => s.transform.position + way * 30f + up * 1.2f); return 1;`);
  await wait(600);
  const dockLying = await press(1500);
  check(dockLying.pose === 'Lying' && dockLying.edge && dockLying.eyes < 0.5, `again: ${say(dockLying)}`);
  await picture('dock-end-lying');
  await ownView('dock-end-lying');
  await press(1200);
  await ev('s.TestMove(new UnityEngine.Vector2(0f, -1f)); return 1;');
  await wait(800);
  await ev('s.TestMove(UnityEngine.Vector2.zero); return 1;');
  await wait(800);
  const offDock = await state();
  check(offDock.pose === 'Up' && !offDock.aboard && Math.abs(offDock.eyes - 1.6) < 0.05 && fromLip(offDock) > 0.5, `walking back stands you up on the dock: ${say(offDock)}, ${fromLip(offDock).toFixed(2)} m in from the end`);

  console.log('\n| seated, looking down | pitch | into the wrap | inside | body in view | view in something | worst |');
  console.log('|---|---|---|---|---|---|---|');
  for (const r of views) console.log(`| ${r.name} | ${r.pitch} | ${r.into.toFixed(2)}% | ${r.inside.toFixed(2)}% | ${r.body.toFixed(1)}% | ${r.solid} | ${r.worst} |`);
  console.log('(the most of three frames a pose; "body in view" their mean)\n');
  for (const r of views) check(r.into === 0 && r.inside === 0 && r.solid === 'no', `${r.name}: nothing of one's own body seen from inside (into the wrap ${r.into.toFixed(2)}%, inside ${r.inside.toFixed(2)}%, the eyes in something: ${r.solid})`);

  const errs = (await editor.errors()).filter((m) => !/Starter Assets|RobotKit|UnityEditor\.Search|Failed to handle \/api\//.test(m));
  check(errs.length === 0, `errors in the console: ${errs.length}${errs.length ? ` (${String(errs[0]).slice(0, 160)})` : ''}`);
} catch (e) {
  editor.fail(e);
  ok = false;
} finally {
  if (pictures) await gizmos(true).catch(() => { });
  await editor.stopPlay().catch(() => { });
  await editor.autoTick(false).catch(() => { });
}
console.log(ok ? 'rest: as meant' : 'rest: NOT as meant');
process.exit(ok ? 0 : 1);
