#!/usr/bin/env node
// A torch, checked in play (B83): Play mode in the open Editor at night. A lit torch taken from the dock's head and carried aboard the raft (its light: the lamp's strength, reach and the light it puts on the deck), stood on the deck, taken again and let go over the side (out within a second), a spare from the rack by the fire lit at the fire, a second spare lit from it, the first in steady rain (its flame shrinking, out within the set time, not back once the rain stops), relit at the fire; saved and loaded (each torch's place and whether it burns). With --pictures <folder>: aboard the raft at night with the torch in hand burning and out, in the rain in hand, one stood in the ground with the village's fire beyond.
import { mkdirSync } from 'node:fs';
import path from 'node:path';
import * as editor from './lib/editor.mjs';
import { setAside, putBack } from './lib/machine.mjs';

const usage = `node tools/torch.mjs [--pictures <folder>] [--rain-out 12] [--verbose]
    each check, then "torch: as meant" or "torch: NOT as meant"`;

const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const pictures = flag('--pictures', null);
const rainOut = Number(flag('--rain-out', 12));
const verbose = args.includes('--verbose');
const wait = (ms) => new Promise((r) => setTimeout(r, ms));

const pre = `var s = Sailor.Mine; var things = LooseThings.Instance; var v = Village.Instance; var inv = System.Globalization.CultureInfo.InvariantCulture; var up = UnityEngine.Vector3.up; var home = IslandPlan.Home(v.seed);
Boat Raft() { foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.design.awash && !b.Stowed) return b; return null; }
Torch T(int id) { var x = things.Find(id); return x != null ? x.GetComponent<Torch>() : null; }
UnityEngine.Vector3 Ground(UnityEngine.Vector3 p) { p.y = UnityEngine.Mathf.Max(home.Height(new UnityEngine.Vector2(p.x, p.z)), 0f); return p; }
UnityEngine.Vector3 Flat(UnityEngine.Vector3 p) { p.y = 0f; return p; }
float Yaw(UnityEngine.Vector3 d) => UnityEngine.Mathf.Atan2(d.x, d.z) * UnityEngine.Mathf.Rad2Deg;
string Says(Torch t) => t == null ? "none" : string.Format(inv, "{0} {1} {2:0.000} {3}", t.Thing.State, t.Thing.Slot, t.Flame, t.Thing.Hand);`;
const ev = async (code) => {
  const said = editor.text(await editor.evaluate(`${pre} ${code}`));
  if (verbose) console.log(`    ${code.slice(0, 110).replace(/\s+/g, ' ')} => ${said}`);
  return said;
};

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };
const settle = () => wait(900);
const shots = [];
const gizmos = (on) => editor.evaluate(`var t = typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.GameView"); foreach (var w in UnityEngine.Resources.FindObjectsOfTypeAll(t)) t.GetProperty("drawGizmos", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic).SetValue(w, ${on}); return 1;`);
async function picture(name) {
  if (!pictures) return;
  await gizmos(false);
  await wait(2000);
  const file = path.join(path.resolve(pictures), `${name}.png`);
  await editor.capture(file);
  shots.push(file);
  console.log(`    picture ${file}`);
}

const FIRST = 50, POSTS = 2;
const dockTorch = FIRST, spare = FIRST + POSTS, second = FIRST + POSTS + 1;

async function standBy(id, metres, { from = 'v.Hearth', holding = false, extra = '' } = {}) {
  await ev(`var t = T(${id}); var p = t.transform.position; var to = Flat(p - ${from}).normalized; var feet = Ground(p - to * ${metres}f); ${extra} s.Strand(feet, Yaw(Flat(p - feet))); ${holding ? 's.TestLookAndHold' : 's.TestLook'}(() => T(${id}).transform.position); return 1;`);
  await settle();
}

async function take(id, hand = 'true, false') {
  await ev(`s.TestHands(${hand}); return 1;`);
  await settle();
  return ev(`return Says(T(${id}));`);
}

try {
  await editor.ready();
  if (pictures) mkdirSync(path.resolve(pictures), { recursive: true });
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Sky.Instance != null && UnityEngine.Camera.main != null && Village.Instance != null && LooseThings.Instance != null && Sailor.Mine != null' });
  await editor.until('return Torch.All.Count >= 6 && Islands.Instance != null && Islands.Instance.Ready;', { seconds: 120, what: 'the village and its torches' });
  await editor.command('console clear');
  await ev('Sky.Instance.SetHour(22f); return 1;');
  await wait(2500);

  const atStart = await ev('var sb = new System.Text.StringBuilder(); foreach (var t in Torch.All) sb.Append(Says(t)).Append("; "); return sb.ToString();');
  check(/^Stood 0 1\.000 .*Stood 1 1\.000 .*Stood 2 0\.000 .*Stood 3 0\.000 .*Stood 4 0\.000 .*Stood 5 0\.000/.test(atStart), `at night the dock's two burn on their posts, the rack's four spares are out: ${atStart}`);

  const raftLook = 'var r = Raft(); s.Board(r, r.transform.position); var ahead = r.transform.position + r.transform.forward * 8f - r.transform.right * 8f - up * 1.5f; s.TestLook(() => ahead); return 1;';
  await ev(raftLook);
  await settle();
  const dark = await ev('var r = Raft(); var p = r.transform.position + up * 0.1f; float lit = 0f; foreach (var t in Torch.All) { if (!t.Burning) continue; var l = t.GetComponentInChildren<UnityEngine.Light>(); float d = (l.transform.position - p).magnitude; if (l.enabled && d < l.range) lit += l.intensity / (d * d); } return string.Format(inv, "{0:0.000}", lit);');

  await standBy(dockTorch, 0.9, { from: 'v.DockHead', extra: 'feet.y = v.DockHead.y;' });
  const taken = await take(dockTorch);
  check(/^Held -1 1\.000 0$/.test(taken), `a lit torch taken from the dock's post into the left hand: ${taken}`);

  await ev(raftLook.replace('s.TestLook(', 's.TestLookAndHold('));
  await wait(1500);
  const aboard = await ev('var t = T(50); var l = t.GetComponentInChildren<UnityEngine.Light>(); var r = Raft(); var deck = r.transform.position + up * 0.1f; float d = (l.transform.position - deck).magnitude; var eye = UnityEngine.Camera.main.transform.position; return string.Format(inv, "{0} | lamp {1} {2:0.00} reach {3:0.0} m | {4:0.00} m above the deck: {5:0.000} on the deck under it | head {6:0.00} m below the eye, {7:0.00} m out", Says(t), l.enabled ? "on" : "off", l.intensity, l.range, d, l.intensity / (d * d), eye.y - t.Head.y, Flat(t.Head - eye).magnitude);');
  check(/^Held -1 1\.000 0 \| lamp on/.test(aboard), `carried aboard the raft, still lit: ${aboard}`);
  const onDeck = Number(aboard.split(':').pop().split(' ')[1]);
  check(onDeck > Number(dark) * 3 + 0.2, `the light on the raft's deck at night: ${onDeck.toFixed(3)} with the torch, ${Number(dark).toFixed(3)} from every other light`);
  await picture('raft-night-torch');
  if (pictures) {
    await ev('T(50).Flame = 0f; return 1;');
    await picture('raft-night-torch-out');
    await ev('T(50).Flame = 1f; return 1;');
  }

  await ev('var r = Raft(); var spot = r.transform.position + r.transform.forward * 1.2f; s.TestLookAndHold(() => spot); return 1;');
  await settle();
  await ev('s.TestHands(false, false); return 1;');
  await settle();
  const stood = await ev('var t = T(50); return string.Format(inv, "{0} upright {1:0} deg, head {2:0.00} m over the deck", Says(t), UnityEngine.Vector3.Angle(t.transform.forward, up), t.Head.y - Raft().transform.position.y);');
  check(/^Aboard -1 1\.000/.test(stood) && Number(stood.split('upright ')[1].split(' ')[0]) < 5, `let go looking at the deck, it stands on it: ${stood}`);

  await ev('var r = Raft(); s.Board(r, T(50).transform.position - r.transform.forward * 1.0f); s.TestLook(() => T(50).transform.position); return 1;');
  await settle();
  const again = await take(dockTorch);
  check(/^Held -1 1\.000 0$/.test(again), `taken up again: ${again}`);
  await ev('var r = Raft(); var half = HullShape.HalfWidth(r.design, 0f); s.Board(r, r.transform.TransformPoint(new UnityEngine.Vector3(half * 0.95f, 0f, 0f))); var out_ = r.transform.TransformPoint(new UnityEngine.Vector3(half + 12f, 0f, 0f)) + up * 0.6f; s.TestLookAndHold(() => out_); return 1;');
  await settle();
  await ev('s.TestHands(false, false); return 1;');
  const letGo = Number(await ev('return string.Format(inv, "{0:0.000}", GameClock.Time);'));
  let outAt = null;
  for (let k = 0; k < 40 && outAt === null; k++) {
    await wait(100);
    const [t, flame, state] = (await ev('var t = T(50); return string.Format(inv, "{0:0.000} {1:0.000} {2}", GameClock.Time, t.Flame, t.Thing.State);')).split(' ');
    if (Number(flame) === 0) outAt = { t: Number(t) - letGo, state };
  }
  const where = await ev('var t = T(50); var sea = Sea.Instance.HeightAt(t.Head); return string.Format(inv, "{0}, head {1:0.00} m over the sea", Says(t), t.Head.y - sea);');
  check(outAt !== null && outAt.t < 1.0, `let go over the side: out ${outAt ? `${outAt.t.toFixed(2)} s after letting go (${outAt.state})` : 'not within 4 s'}; then ${where}`);

  await standBy(spare, 0.7);
  const spareTaken = await take(spare);
  check(/^Held -1 0\.000 0$/.test(spareTaken), `a spare taken from the rack by the fire, out: ${spareTaken}`);
  await ev('var to = Flat(v.Hearth - s.transform.position).normalized; var feet = Ground(v.Hearth - to * 1.0f); s.Strand(feet, Yaw(to)); s.TestLookAndHold(() => v.Hearth); return 1;');
  await settle();
  const atFire = await ev('return Says(T(52));');
  check(/^Held -1 1\.000 0$/.test(atFire), `held to the village's fire, it lights: ${atFire}`);

  await standBy(second, 0.55, { holding: true });
  const fromTorch = await ev('return Says(T(53)) + " | the held one " + Says(T(52));');
  check(/^Stood 3 1\.000/.test(fromTorch), `held to a spare still on the rack, it lights that one: ${fromTorch}`);

  await ev(`Torches.RainOutSeconds = ${rainOut}f; var away = Ground(v.Hearth + Flat(v.DockHead - v.Hearth).normalized * 8f); s.Strand(away, 0f); s.TestLookAndHold(() => null); return 1;`);
  await settle();
  const rainFrom = Number(await ev('Sky.Instance.force = Castaway.StormSky; return string.Format(inv, "{0:0.000}", GameClock.Time);'));
  await ev('s.TestLookAndHold(() => s.transform.position + s.transform.forward * 4f + up * 0.4f); return 1;');
  const flames = [];
  let rainShot = false;
  let rainOutAt = null;
  for (let k = 0; k < (rainOut + 4) * 4 && rainOutAt === null; k++) {
    await wait(250);
    const [t, flame] = (await ev('return string.Format(inv, "{0:0.000} {1:0.000}", GameClock.Time, T(52).Flame);')).split(' ').map(Number);
    flames.push([t - rainFrom, flame]);
    if (flame === 0) rainOutAt = t - rainFrom;
    if (!rainShot && t - rainFrom >= rainOut * 0.4) { rainShot = true; await picture('torch-in-rain'); }
  }
  const pick = (at) => flames.reduce((b, f) => (Math.abs(f[0] - at) < Math.abs(b[0] - at) ? f : b), flames[0]);
  const marks = [0.25, 0.5, 0.75].map((q) => pick(rainOut * q));
  const shrinking = flames.every((f, i) => i === 0 || f[1] <= flames[i - 1][1] + 1e-6);
  check(shrinking && marks[0][1] < 1 && marks[1][1] < marks[0][1] && rainOutAt !== null && rainOutAt <= rainOut + 1.5, `in steady rain (set to ${rainOut} s): ${marks.map(([t, f]) => `${f.toFixed(2)} at ${t.toFixed(1)} s`).join(', ')}, out ${rainOutAt !== null ? `at ${rainOutAt.toFixed(1)} s` : 'NOT within the time'}`);
  await ev('Sky.Instance.force = null; return 1;');
  await wait(3000);
  const after = await ev('return Says(T(52));');
  check(/^Held -1 0\.000 0$/.test(after), `out of the rain 3 s, it does not come back by itself: ${after}`);
  await ev('var to = Flat(v.Hearth - s.transform.position).normalized; var feet = Ground(v.Hearth - to * 1.0f); s.Strand(feet, Yaw(to)); s.TestLookAndHold(() => v.Hearth); return 1;');
  await settle();
  const relit = await ev('return Says(T(52));');
  check(/^Held -1 1\.000 0$/.test(relit), `relit at the village's fire: ${relit}`);
  await ev('Torches.RainOutSeconds = Torches.RainOutDefault; return 1;');

  await ev('var feet = Ground(v.Hearth + Flat(v.DockHead - v.Hearth).normalized * 5f); s.Strand(feet, Yaw(Flat(v.DockHead - v.Hearth))); var down = feet + s.transform.forward * 1.4f; s.TestLookAndHold(() => down); return 1;');
  await settle();
  await ev('s.TestHands(false, false); return 1;');
  await settle();
  const inSand = await ev('var t = T(52); return string.Format(inv, "{0} upright {1:0} deg", Says(t), UnityEngine.Vector3.Angle(t.transform.forward, up));');
  check(/^Stood -1 1\.000/.test(inSand), `let go looking at the ground, it stands in it: ${inSand}`);
  await ev('var t = T(52).transform.position; var feet = Ground(t + Flat(t - v.Hearth).normalized * 4f); s.Strand(feet, Yaw(Flat(v.Hearth - feet))); s.TestLook(() => v.Hearth + up * 0.5f); return 1;');
  await picture('torch-in-the-sand');

  const list = 'var sb = new System.Text.StringBuilder(); var all = new System.Collections.Generic.List<string>(); foreach (var t in Torch.All) all.Add(string.Format(inv, "{0} {1} {2} {3:0} {4:0} {5:0}", t.Thing.State, t.Thing.Slot, t.Burning ? "burning" : "out", t.transform.position.x, t.transform.position.y, t.transform.position.z)); all.Sort(); return string.Join("; ", all);';
  const kept = setAside();
  try {
    const before = await ev(list);
    await ev('UnityEngine.Object.FindFirstObjectByType<PauseMenu>().SaveNow(); return 1;');
    await settle();
    await ev('var t = T(53); things.Stand(t.Thing, -1, t.transform.position + up * 3f, t.transform.rotation); t.Flame = 0f; T(51).Flame = 0f; return 1;');
    await settle();
    await ev('UnityEngine.Object.FindFirstObjectByType<PauseMenu>().LoadNow(); return 1;');
    await wait(3000);
    const loaded = await ev(list);
    const still = (txt) => txt.split('; ').filter((l) => !l.startsWith('Free')).join('; ');
    check(still(before) === still(loaded) && before.split('; ').length === loaded.split('; ').length, `saved and loaded, the torches stood and aboard as they were:\n       before ${before}\n       after  ${loaded}`);
  } finally {
    putBack(kept);
  }

  const errs = (await editor.errors()).filter((m) => !/Starter Assets|RobotKit|UnityEditor\.Search|Failed to handle \/api\//.test(m));
  check(errs.length === 0, `errors in the console: ${errs.length}${errs.length ? ` (${String(errs[0]).slice(0, 160)})` : ''}`);
} catch (e) {
  editor.fail(e);
  ok = false;
} finally {
  await editor.evaluate('Torches.RainOutSeconds = Torches.RainOutDefault; if (Sky.Instance != null) Sky.Instance.force = null; return 1;').catch(() => { });
  if (pictures) await gizmos(true).catch(() => { });
  await editor.stopPlay().catch(() => { });
  await editor.autoTick(false).catch(() => { });
}
console.log(ok ? 'torch: as meant' : 'torch: NOT as meant');
process.exit(ok ? 0 : 1);
