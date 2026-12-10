#!/usr/bin/env node
// Flax checked in play (B09): Play mode in the open Editor, the game begun and the raft jumped to the flax (F11). Seven bundles pulled from the stands by hand and let go on the raft's deck; the raft jumped to the open sea and sailed 200 m before the wind (every bundle where it was on the deck?); one taken up and let go over the side (does it float and fall astern?); the raft jumped to the village and six carried to the rack, two at a time; saved, three taken off again, loaded (six on the rack?).
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/land/flax.mjs [--times 2] [--sail 200]
    each step's numbers, then "flax: as meant" or "flax: NOT as meant"`;

const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? Number(args[i + 1]) : d; };
const times = flag('--times', 2);
const sailFor = flag('--sail', 200);
const wait = (ms) => new Promise((r) => setTimeout(r, ms));

const pre = `var s = Sailor.Mine; Boat raft = null; foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.IsTheRaft && !b.Stowed) raft = b;
var things = LooseThings.Instance; var c = Castaway.Instance; var inv = System.Globalization.CultureInfo.InvariantCulture; var up = UnityEngine.Vector3.up;`;
const verbose = args.includes('--verbose');
const state = `var sb = new System.Text.StringBuilder(); sb.Append("hands " + s.Down(0) + "/" + s.Down(1) + " in " + (things.InHand(0)?.Id ?? -1) + "/" + (things.InHand(1)?.Id ?? -1) + " looking " + (s.LookingAt != null ? s.LookingAt.grip.ToString() : "-") + " holding " + (s.Holding[0]?.grip.ToString() ?? "-") + "/" + (s.Holding[1]?.grip.ToString() ?? "-") + (s.boat != null ? " aboard" : " off") + " |"); foreach (var x in things.All) if (x != null && x.OneHanded) sb.Append(" " + x.Id + ":" + x.State); return sb.ToString();`;
const ev = async (code) => {
  const said = editor.text(await editor.evaluate(`${pre} ${code}`));
  if (verbose) console.log(`    ${code.slice(0, 90).replace(/\s+/g, ' ')} => ${said} || ${editor.text(await editor.evaluate(`${pre} ${state}`))}`);
  return said;
};
const settle = (ms = 700) => wait(ms / times + 250);

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };

const nearestStand = `FlaxStand st = null; foreach (var x in FlaxStand.All) if (x.Left > 0 && (st == null || (x.transform.position - c.FlaxStandAt).sqrMagnitude < (st.transform.position - c.FlaxStandAt).sqrMagnitude)) st = x;`;

async function pullTwo(both) {
  await ev(`${nearestStand} var isle = Flax.FirstIsland(1); var to = (st.transform.position - c.FlaxStandAt); var out_ = new UnityEngine.Vector3(c.FlaxStandAt.x - raft.transform.position.x, 0f, c.FlaxStandAt.z - raft.transform.position.z).normalized;
var at = st.transform.position - out_ * 1.3f; at.y = isle.Height(new UnityEngine.Vector2(at.x, at.z)); s.Strand(at, UnityEngine.Mathf.Atan2(out_.x, out_.z) * UnityEngine.Mathf.Rad2Deg); s.TestLook(() => st.Look); return 1;`);
  await settle();
  await ev('s.TestHands(true, false); return 1;');
  await settle();
  if (both) {
    await ev(`${nearestStand} s.TestLook(() => st.Look); s.TestHands(true, false); return 1;`);
    await settle();
    await ev('s.TestHands(true, true); return 1;');
    await settle();
  }
  return ev('return (things.InHand(0) != null ? 1 : 0) + (things.InHand(1) != null ? 1 : 0);');
}

const spot = `UnityEngine.Vector3 Spot(int k) { var d = raft.design; float x = (k % 2 == 0 ? -1f : 1f) * HullShape.HalfWidth(d, 0f) * 0.55f; float z = ((k / 2) - 1.5f) * d.length * 0.2f; return raft.transform.TransformPoint(new UnityEngine.Vector3(x, Sailor.Floor(d), z)); }`;

async function layTwo(first, count) {
  const holding = count > 1 ? 'true, true' : 'true, false';
  await ev(`s.Board(raft, raft.transform.TransformPoint(new UnityEngine.Vector3(0f, 0f, -raft.design.length * 0.05f))); s.TestHands(${holding}); return 1;`);
  await settle();
  const steps = count > 1 ? [['true, true', 'false, true'], ['false, true', 'false, false']] : [['true, false', 'false, false']];
  for (let k = 0; k < steps.length; k++) {
    await ev(`${spot} var p = Spot(${first + k}); s.TestLook(() => p); s.TestHands(${steps[k][0]}); return 1;`);
    await settle();
    await ev(`s.TestHands(${steps[k][1]}); return 1;`);
    await settle();
  }
}

const deck = `var sb = new System.Text.StringBuilder(); foreach (var x in things.All) if (x != null && x.OneHanded && x.State == LooseState.Aboard && x.On == raft) sb.Append(string.Format(inv, "{0}:{1:0.000},{2:0.000},{3:0.000};", x.Id, x.transform.localPosition.x, x.transform.localPosition.y, x.transform.localPosition.z)); return sb.ToString();`;
const parse = (t) => Object.fromEntries(t.split(';').filter(Boolean).map((e) => { const [id, p] = e.split(':'); return [id, p.split(',').map(Number)]; }));

try {
  await take('flax.mjs');
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && UnityEngine.Camera.main != null && Castaway.Instance != null && LooseThings.Instance != null' });
  await editor.evaluate('Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip;', { seconds: 120, what: 'the start ready on the beach' });
  await editor.evaluate(`GameClock.SetMultiplier(${times}f); return 1;`);
  const none = await ev('return FlaxStand.All.Count;');
  check(Number(none) === 0, `on the starting island: ${none} stands of flax in sight`);
  await ev('c.SkipToFlax(); s.TestLook(() => null); return 1;');
  await editor.until(`${pre} return Islands.Instance.Ready && FlaxStand.All.Count > 0 && raft != null && (raft.transform.position - c.FlaxStandAt).magnitude < 200f;`, { seconds: 120, what: 'the flax island built' });
  const stands = await ev(`var isle = Flax.FirstIsland(1); var want = Flax.Stands(isle); int same = 0; foreach (var x in FlaxStand.All) foreach (var w in want) if ((x.transform.position - (w - up * 0.05f)).magnitude < 0.01f) same++;
return string.Format(inv, "{0} stands drawn, {1} of the seed's {2} in place; the raft {3:0} m from the nearest; {4} in the village's island's sight", FlaxStand.All.Count, same, want.Count, (raft.transform.position - c.FlaxStandAt).magnitude, Flax.Stands(IslandPlan.Home(1)).Count);`);
  console.log(`at the flax: ${stands}`);
  check(/(\d+) stands drawn, \1 of the seed's \1 in place/.test(stands), 'every stand where the seed puts it');

  let pulled = 0;
  for (let trip = 0; trip < 4; trip++) {
    const both = trip < 3;
    const n = Number(await pullTwo(both));
    pulled += n;
    await layTwo(trip * 2, n);
  }
  const left = await ev('var n = 0; foreach (var x in FlaxStand.All) n += Flax.Bundles - x.Left; return n;');
  const before = parse(await ev(deck));
  check(pulled === 7 && Object.keys(before).length === 7, `pulled ${pulled} bundles (stands ${left} the shorter); ${Object.keys(before).length} on the raft's deck`);
  const mass = await ev('return string.Format(inv, "{0:0} kg, cargo {1}", raft.Body.mass, raft.Cargo.Count);');
  console.log(`the raft weighs ${mass}`);

  await ev('c.SkipToSea(); s.TestLook(() => null); s.TestHands(false, false); return 1;');
  await settle(1500);
  const after0 = parse(await ev(deck));
  check(Object.keys(after0).length === 7, `jumped to the open sea with the raft: ${Object.keys(after0).length} on the deck`);
  await ev('raft.Sail.set = 1f; s.TestTake(Grip.Tiller, UnityEngine.Vector2.zero); return 1;');
  const from = await ev('return string.Format(inv, "{0:0.00},{1:0.00}", raft.transform.position.x, raft.transform.position.z);');
  const [fx, fz] = from.split(',').map(Number);
  let went = 0;
  const started = Date.now();
  while (went < sailFor && Date.now() - started < 600000) {
    await wait(2000);
    const [x, z] = (await ev('return string.Format(inv, "{0:0.00},{1:0.00}", raft.transform.position.x, raft.transform.position.z);')).split(',').map(Number);
    went = Math.hypot(x - fx, z - fz);
  }
  const after = parse(await ev(deck));
  let most = 0;
  for (const [id, p] of Object.entries(before)) if (after[id]) most = Math.max(most, Math.hypot(p[0] - after[id][0], p[1] - after[id][1], p[2] - after[id][2]));
  const tip = await ev('return string.Format(inv, "{0:0}", UnityEngine.Vector3.Angle(raft.transform.up, up));');
  check(went >= sailFor && Object.keys(after).length === 7 && Object.keys(before).every((id) => after[id]) && most < 0.001,
    `sailed ${went.toFixed(0)} m: ${Object.keys(after).length} on the deck, each at most ${most.toFixed(3)} m from where it was let go in the raft's frame (tipped ${tip} deg at the end)`);

  await ev('raft.Sail.set = 0f; s.TestTake(null, UnityEngine.Vector2.zero); return 1;');
  await settle();
  const over = await ev(`Loose one = null; foreach (var x in things.All) if (x != null && x.OneHanded && x.State == LooseState.Aboard) one = x;
s.Board(raft, one.transform.position); s.TestLook(() => one.transform.position); s.TestHands(false, false); return one.Id;`);
  await settle();
  await ev('s.TestHands(true, false); return 1;');
  await settle();
  await ev(`s.Board(raft, raft.transform.TransformPoint(new UnityEngine.Vector3(HullShape.HalfWidth(raft.design, 0f) * 0.8f, 0f, 0f))); s.TestLook(() => raft.transform.TransformPoint(new UnityEngine.Vector3(HullShape.HalfWidth(raft.design, 0f) + 2.2f, -1.2f, 0f))); s.TestHands(true, false); return 1;`);
  await settle();
  const held = await ev(`return things.Find(${over}).State.ToString();`);
  await ev('s.TestHands(false, false); return 1;');
  await settle();
  check(held === 'Held', `bundle ${over} taken up off the deck: ${held}`);
  await ev('raft.Sail.set = 1f; s.TestTake(Grip.Tiller, UnityEngine.Vector2.zero); return 1;');
  await wait(4000);
  const floated = [];
  for (let k = 0; k < 6; k++) {
    await wait(2500);
    floated.push(await ev(`var one = things.Find(${over}); var p = one.transform.position; return string.Format(inv, "{0}|{1:0.00}|{2:0.0}", one.State, p.y - SeaInScene.Handed.InScene.HeightAt(p), (new UnityEngine.Vector2(p.x - raft.transform.position.x, p.z - raft.transform.position.z)).magnitude);`));
  }
  const rows = floated.map((f) => f.split('|'));
  const floats = rows.every((r) => r[0] === 'Free' && Math.abs(Number(r[1])) < 0.3);
  const astern = Number(rows.at(-1)[2]) > Number(rows[0][2]) + 3;
  check(floats && astern, `one let go over the side: ${rows.map((r) => `${r[0]} ${r[1]} m from the water, ${r[2]} m from the raft`).join('; ')}`);
  const aboardNow = Object.keys(parse(await ev(deck))).length;
  check(aboardNow === 6, `${aboardNow} still on the deck`);

  await ev('raft.Sail.set = 0f; s.TestTake(null, UnityEngine.Vector2.zero); c.SkipToVillage(); s.TestLook(() => null); return 1;');
  await settle(1500);
  check(Object.keys(parse(await ev(deck))).length === 6, 'jumped to the village with the raft: the six with it');
  for (let trip = 0; trip < 3; trip++) {
    await ev(`Loose a = null; foreach (var x in things.All) if (x != null && x.OneHanded && x.State == LooseState.Aboard && x.On == raft && a == null) a = x;
s.Board(raft, a.transform.position); s.TestLook(() => a.transform.position); s.TestHands(false, false); return 1;`);
    await settle();
    await ev('s.TestHands(true, false); return 1;');
    await settle();
    await ev(`Loose b2 = null; foreach (var x in things.All) if (x != null && x.OneHanded && x.State == LooseState.Aboard && x.On == raft && b2 == null) b2 = x; s.Board(raft, b2.transform.position); s.TestLook(() => b2.transform.position); s.TestHands(true, false); return 1;`);
    await settle();
    await ev('s.TestHands(true, true); return 1;');
    await settle();
    await ev(`var rack = FlaxRack.Instance; var front = rack.transform.position - rack.transform.forward * 2.2f; s.Strand(new UnityEngine.Vector3(front.x, IslandPlan.Home(1).Height(new UnityEngine.Vector2(front.x, front.z)), front.z), rack.transform.eulerAngles.y); s.TestLook(() => rack.Middle); s.TestHands(true, true); return 1;`);
    await settle();
    await ev('s.TestHands(false, true); return 1;');
    await settle();
    await ev('s.TestHands(false, false); return 1;');
    await settle();
  }
  const hung = await ev('return things.Count(LooseKind.Flax, LooseState.Hung).ToString();');
  check(Number(hung) === 6, `${hung} hang on the village's rack`);
  await ev('UnityEngine.Object.FindFirstObjectByType<PauseMenu>().SaveNow(); return 1;');
  await settle();
  for (let k = 0; k < 3; k++) {
    await ev(`Loose a = null; foreach (var x in things.All) if (x != null && x.OneHanded && x.State == LooseState.Hung && a == null) a = x; s.TestLook(() => a.transform.position); s.TestHands(false, false); return 1;`);
    await settle();
    await ev('s.TestHands(true, false); return 1;');
    await settle();
    await ev('var away = s.transform.position - FlaxRack.Instance.transform.forward * 4f + up * 0.3f; s.TestLook(() => away); s.TestHands(true, false); return 1;');
    await settle();
    await ev('s.TestHands(false, false); return 1;');
    await settle();
  }
  const taken = await ev('return things.Count(LooseKind.Flax, LooseState.Hung).ToString();');
  console.log(`saved, then ${6 - Number(taken)} taken off the rack again: ${taken} on it`);
  await ev('UnityEngine.Object.FindFirstObjectByType<PauseMenu>().LoadNow(); return 1;');
  await wait(5000);
  const loaded = await ev('return string.Format(inv, "{0} on the rack, {1} lying about, {2} on the raft, {3} in all", things.Count(LooseKind.Flax, LooseState.Hung), things.Count(LooseKind.Flax, LooseState.Free), things.Count(LooseKind.Flax, LooseState.Aboard), things.All.FindAll(x => x != null && x.Kind == LooseKind.Flax).Count);');
  check(/^6 on the rack, 1 lying about, 0 on the raft, 7 in all/.test(loaded), `loaded: ${loaded} (the one lying about is the one let go at sea)`);
} catch (e) {
  editor.fail(e);
  ok = false;
} finally {
  await editor.evaluate('GameClock.SetMultiplier(1f); return 1;').catch(() => { });
  await editor.stopPlay().catch(() => { });
  await editor.autoTick(false).catch(() => { });
}
console.log(ok ? 'flax: as meant' : 'flax: NOT as meant');
process.exit(ok ? 0 : 1);
