#!/usr/bin/env node
// Coconuts from under the home island's palms, checked in play by one player (#1559): Play mode in the open Editor, by the village. How many lie near the fire; one looked at (the aim ring on it) and taken in the left hand, a second in the right, each gone from under its palm; run with both; one let go on the sand (it lies still), one let go in the sea (it floats), one laid on the raft's deck (it rides with her as she is moved); what the land told of each hand's deed; a game day on, the taken ones are back; saved and loaded, each nut where it lay and the taken ones still taken. With --pictures <folder>, a picture of the nuts from 3 m and 15 m and of one in each hand.
import path from 'node:path';
import { mkdirSync } from 'node:fs';
import * as editor from '../../lib/editor.mjs';
import { clearEditorSaves } from '../../lib/machine.mjs';

const usage = `node tools/measure/land/coconuts.mjs [--pictures <folder>] [--verbose]
    a line a check, then "coconuts: as meant" or "coconuts: NOT as meant"`;

const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const verbose = args.includes('--verbose');
const pictures = args.includes('--pictures') ? path.resolve(args[args.indexOf('--pictures') + 1]) : null;
if (pictures) mkdirSync(pictures, { recursive: true });
const wait = (ms) => new Promise((r) => setTimeout(r, ms));

const pre = `var s = Sailor.Mine; var things = LooseThings.Instance; var inv = System.Globalization.CultureInfo.InvariantCulture; var up = UnityEngine.Vector3.up; var sea = SeaInScene.Handed.InScene; var v = Village.Instance;
var isle = IslandPlan.Home(v.seed); long key = Flax.Island(isle);
UnityEngine.Vector3 On(CoconutsLying.Nut n) => n.at + up * (CarriedParts.NutSize * 0.38f);
System.Collections.Generic.List<CoconutsLying.Nut> Nuts() { var home = new System.Collections.Generic.List<CoconutsLying.Nut>(); foreach (var n in CoconutsLying.All) if (n.Island == key) home.Add(n); return home; }
int Left(CoconutsLying.Nut n) => n.Left;
int Drawn(CoconutsLying.Nut n) => n.drawn != null && n.drawn.activeSelf ? 1 : 0;
UnityEngine.Vector3 Flat(UnityEngine.Vector3 d) { d.y = 0f; return d.normalized; }
float Yaw(UnityEngine.Vector3 d) => UnityEngine.Mathf.Atan2(d.x, d.z) * UnityEngine.Mathf.Rad2Deg;
UnityEngine.Vector3 Ground(UnityEngine.Vector3 p) { p.y = isle.Height(new UnityEngine.Vector2(p.x, p.z)); return p; }
string Hand(int h) { var x = things.InHand(h); return x != null ? x.Kind.ToString() + " " + x.State : "nothing"; }
Boat Raft() { foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.IsTheRaft && !b.Stowed) return b; return null; }`;
const ev = async (code) => {
  const said = editor.text(await editor.evaluate(`${pre} ${code}`));
  if (verbose) console.log(`    ${code.slice(0, 120).replace(/\s+/g, ' ')} => ${said}`);
  return said;
};
const still = 's.TestTake(null, UnityEngine.Vector2.zero); s.TestMove(UnityEngine.Vector2.zero); s.TestRun(false);';

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };
const shoot = async (name) => { if (pictures) await editor.capture(path.join(pictures, `${name}.png`)); };

const byThe = async (nut, away, left = false, right = false) => ev(`${still} var at = On(Nuts()[${nut}]); var from = Flat(v.Hearth - at); var stand = Ground(at + from * ${away}f); s.Strand(stand, Yaw(-from)); s.TestLook(() => at); s.TestHands(${left}, ${right}); return 1;`);
const lying = (id) => ev(`var x = things.Find(${id}); if (x == null) return "gone"; var p = x.transform.position; float down = -99f; foreach (var hit in UnityEngine.Physics.RaycastAll(p + up * 2f, -up, 8f)) if (hit.collider.attachedRigidbody == null) down = UnityEngine.Mathf.Max(down, hit.point.y); return string.Format(inv, "{0} still {1} {2:0.00} m over the ground, {3:0.00} m over the sea", x.State, x.Body.isKinematic, p.y - down, p.y - sea.HeightAt(p));`);

async function take(nut, hand, keep) {
  await byThe(nut, 1.0, keep && hand === 1, keep && hand === 0);
  await wait(900);
  const ring = await ev(`var at = On(Nuts()[${nut}]); return s.LooseAt.HasValue ? string.Format(inv, "{0:0.00}", (s.LooseAt.Value - at).magnitude) : "off";`);
  const before = Number(await ev(`return Drawn(Nuts()[${nut}]);`));
  await ev(`s.TestHands(${hand === 0 || keep}, ${hand === 1 || keep}); return 1;`);
  await wait(900);
  const after = Number(await ev(`return Drawn(Nuts()[${nut}]);`));
  return { ring, drawnBefore: before, drawnAfter: after, hand: await ev(`return Hand(${hand});`), left: await ev(`return Left(Nuts()[${nut}]);`), id: await ev(`var x = things.InHand(${hand}); return x != null ? x.Id : -1;`) };
}

let kept;
try {
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && Castaway.Instance != null && Sailor.Mine != null && Village.Instance != null && LooseThings.Instance != null' });
  await editor.command('console clear');
  await editor.evaluate('Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip;', { seconds: 120, what: 'the skip points ready' });
  await ev(`${still} Castaway.Instance.SkipToVillage(); return 1;`);
  await wait(4000);
  await ev('SkyInScene.Handed.InScene.SetHour(10f); things.Taken += d => UnityEngine.Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "TOLD taken {0} {1} by {2}", d.kind, d.id, d.who)); things.PutDown += d => UnityEngine.Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "TOLD put down {0} {1} by {2} still {3}", d.kind, d.id, d.who, d.still)); return 1;');
  await editor.until('return Islands.Instance != null && Islands.Instance.Ready;', { seconds: 180, what: 'home built' });
  await ev('CoconutsLying.Begin(v.seed); return 1;');
  await editor.until('return CoconutsLying.All.Count > 0;', { seconds: 60, what: 'the nuts found' });

  const count = (await ev('int near = 0; float nearest = 999f; foreach (var n in Nuts()) { float d = (On(n) - v.Hearth).magnitude; if (d <= 80f) near++; nearest = UnityEngine.Mathf.Min(nearest, d); } return string.Format(inv, "{0} {1} {2:0}", Nuts().Count, near, nearest);')).split(' ');
  check(Number(count[1]) >= 12, `${count[0]} coconuts lie on the island, ${count[1]} within 80 m of the fire, the nearest ${count[2]} m from it`);

  const pair = (await ev('var list = Nuts(); int a = -1, b = -1; float best = 1e9f; for (int i = 0; i < list.Count; i++) { float d = (On(list[i]) - v.DockHead).magnitude; if (d > best || (On(list[i]) - v.Hearth).magnitude > 80f) continue; for (int j = 0; j < list.Count; j++) if (j != i && (On(list[i]) - On(list[j])).magnitude < 4f && (On(list[i]) - On(list[j])).magnitude > 0.6f) { best = d; a = i; b = j; break; } } return string.Format(inv, "{0} {1} {2:0}", a, b, best);')).split(' ').map(Number);
  check(pair[0] >= 0, `the two taken lie ${pair[2]} m from the dock's head`);
  if (pictures) {
    await byThe(pair[0], 15);
    await wait(1500);
    await shoot('15m');
    await byThe(pair[0], 3);
    await wait(1500);
    await shoot('3m');
  }

  const one = await take(pair[0], 0, false);
  check(one.ring !== 'off' && Number(one.ring) < 0.05, `an empty hand looking at one has the aim ring on it (${one.ring} m off its middle)`);
  check(one.hand === 'Coconut Held' && one.left === '0', `the left hand closes on it: ${one.hand}, ${one.left} left there`);
  check(one.drawnBefore === 1 && one.drawnAfter === 0, `it is gone from under its palm: drawn there before ${one.drawnBefore === 1}, after ${one.drawnAfter === 1}`);
  const two = await take(pair[1], 1, true);
  check(two.hand === 'Coconut Held' && (await ev('return Hand(0);')) === 'Coconut Held', `a second in the right hand, the first still in the left: ${await ev('return Hand(0) + ", " + Hand(1);')}`);
  await ev('s.TestLook(() => s.transform.position + s.transform.forward * 3f + up * 0.6f); s.TestHands(true, true); return 1;');
  await wait(900);
  await shoot('hands');

  await ev('var to = v.Hearth; s.TestLookAndHold(() => to + up * 1.2f); s.TestHands(true, true); s.TestRun(true); s.TestMove(new UnityEngine.Vector2(0f, 1f)); return 1;');
  const p0 = (await ev('var p = s.transform.position; return string.Format(inv, "{0:0.00} {1:0.00}", p.x, p.z);')).split(' ').map(Number);
  await wait(3000);
  const p1 = (await ev('var p = s.transform.position; return string.Format(inv, "{0:0.00} {1:0.00}", p.x, p.z);')).split(' ').map(Number);
  await ev(`${still} return 1;`);
  const ran = Math.hypot(p1[0] - p0[0], p1[1] - p0[1]);
  check(ran > 4 && (await ev('return Hand(0) + ", " + Hand(1);')) === 'Coconut Held, Coconut Held', `run ${ran.toFixed(0)} m in 3 s with one in each hand`);

  await ev('s.TestLook(() => s.transform.position + s.transform.forward * 1.2f - up * 1.2f); s.TestHands(true, true); return 1;');
  await wait(600);
  await ev('s.TestHands(false, true); return 1;');
  await wait(4500);
  const ashore = await lying(one.id);
  check(/^Free still True 0\.(0|1)/.test(ashore), `let go on the ground it falls and lies still: ${ashore}`);

  await ev(`${still} var way = new UnityEngine.Vector3(isle.villageWay.x, 0f, isle.villageWay.y).normalized; var side = UnityEngine.Vector3.Cross(up, way); var at = v.DockHead + side * 12f; for (int k = 0; k < 60 && isle.Height(new UnityEngine.Vector2(at.x, at.z)) > -1.8f; k++) at += way; s.Strand(new UnityEngine.Vector3(at.x, sea.HeightAt(at) - 0.6f, at.z), Yaw(way)); s.TestLook(() => s.transform.position + way * 2f + up * 0.8f); s.TestHands(false, true); return 1;`);
  await wait(1500);
  const swum = await ev('return s.Swimming + " " + Hand(1);');
  await ev('s.TestHands(false, false); return 1;');
  await wait(4000);
  const afloat = await lying(two.id);
  check(/^True Coconut Held/.test(swum) && /^Free still False/.test(afloat) && Math.abs(Number(/ground, (-?[\d.]+) m over the sea/.exec(afloat)[1])) < 0.15, `swum with, then let go in the sea it floats: ${afloat}`);

  await ev(`${still} var x = things.Find(${one.id}); var from = Flat(v.DockHead - x.transform.position); s.Strand(Ground(x.transform.position - from * 1f), Yaw(from)); s.TestLook(() => things.Find(${one.id}).transform.position); return 1;`);
  await wait(900);
  await ev('s.TestHands(true, false); return 1;');
  await wait(700);
  const again = await ev('return Hand(0);');
  await ev('var r = Raft(); s.Board(r, r.transform.position); return 1;');
  await wait(1200);
  await ev('var r = Raft(); s.TestLook(() => r.transform.TransformPoint(new UnityEngine.Vector3(0.3f, r.Floor, 0.8f))); s.TestHands(true, false); return 1;');
  await wait(900);
  await ev('s.TestHands(false, false); return 1;');
  await wait(1200);
  const place = `var x = things.Find(${one.id}); var l = x.transform.localPosition; return string.Format(inv, "{0} {1} {2:0.00} {3:0.00} {4:0.00}", x.State, x.On != null && x.On.transform == Raft().transform, l.x, l.y, l.z);`;
  const laid = await ev(place);
  await ev('var r = Raft(); r.Afloat.MakeFast(null, 0f); r.Anchor.Stow(); var way = new UnityEngine.Vector3(isle.villageWay.x, 0f, isle.villageWay.y).normalized; var at = r.Afloat.Floating(SeaInScene.Handed, v.DockHead + way * 60f); Castaway.Instance.Place(at, r.Afloat.Level(SeaInScene.Handed, at, UnityEngine.Quaternion.LookRotation(way, up))); r.Afloat.LayOnSeaAgain(); return 1;');
  await wait(3000);
  const rode = await ev(place);
  check(again === 'Coconut Held' && /^Aboard True/.test(laid) && laid === rode, `taken up again and laid on the raft's deck it rides with her, 60 m off: ${laid}; then ${rode}`);
  await shoot('raft');

  const told = (await editor.allLogs()).map((l) => l.message ?? String(l)).filter((m) => /^TOLD /.test(m)).map((m) => m.split('\n')[0]);
  const heard = (what) => told.some((m) => what.test(m));
  check(heard(new RegExp(`taken Coconut ${one.id} by 0`)) && heard(new RegExp(`put down Coconut ${one.id} by 0 still False`)) && heard(new RegExp(`put down Coconut ${one.id} by 0 still True`)) && heard(new RegExp(`taken Coconut ${two.id} by 0`)) && heard(new RegExp(`put down Coconut ${two.id} by 0 still False`)) && !heard(new RegExp(`put down Coconut ${two.id} by 0 still True`)), `the land told of ${told.length} deeds: each taken, each let go, and the one ashore come to rest (${told.slice(0, 3).join('; ')}...)`);

  kept = clearEditorSaves();
  await ev(`${still} return 1;`);
  const listed = 'var all = new System.Collections.Generic.List<string>(); foreach (var x in things.All) if (x != null && x.IsCoconut) all.Add(string.Format(inv, "{0} {1:0} {2:0} {3:0}", x.State, x.transform.position.x, x.transform.position.y, x.transform.position.z)); all.Sort(); return string.Join("; ", all) + string.Format(inv, " | taken {0} {1}", 1 - Left(Nuts()[PAIR0]), 1 - Left(Nuts()[PAIR1]));'.replace('PAIR0', pair[0]).replace('PAIR1', pair[1]);
  const before = await ev(listed);
  await ev('UnityEngine.Object.FindFirstObjectByType<PauseMenu>().SaveNow(); return 1;');
  await wait(1500);
  await ev(`var x = things.Find(${two.id}); things.DropAt(x, x.transform.position + up * 30f, x.transform.rotation, UnityEngine.Vector3.zero); return 1;`);
  await ev('UnityEngine.Object.FindFirstObjectByType<PauseMenu>().LoadNow(); return 1;');
  await wait(3500);
  const loaded = await ev(listed);
  const near = (a, b) => { const [A, ta] = a.split(' | '), [B, tb] = b.split(' | '); const p = A.split('; '), q = B.split('; '); return ta === tb && p.length === q.length && p.every((l, i) => { const m = l.split(' '), n = q[i].split(' '); return m[0] === n[0] && [1, 2, 3].every((k) => Math.abs(Number(m[k]) - Number(n[k])) <= 6); }); };
  check(near(before, loaded), `saved and loaded, each where it lay (the one adrift within 6 m) and the two still taken from under their palms:\n       before ${before}\n       after  ${loaded}`);

  await editor.until('return Islands.Instance != null && Islands.Instance.Ready;', { seconds: 180, what: 'home built again' });
  await ev('GameClock.MoveAhead(Pace.DaySeconds + 5.0); return 1;');
  await wait(2500);
  const back = await ev(`return Left(Nuts()[${pair[0]}]) + " " + Left(Nuts()[${pair[1]}]);`);
  await byThe(pair[0], 1.5);
  await editor.until('return Islands.Instance.Ready;', { seconds: 60, what: 'the nuts drawn again' });
  await wait(800);
  const drawn = Number(await ev(`return Drawn(Nuts()[${pair[0]}]);`));
  check(back === '1 1' && drawn === 1, `a game day on, both are back under their palms (${back}; drawn there ${drawn === 1})`);

  const errs = (await editor.errors()).filter((m) => !/Starter Assets|RobotKit|UnityEditor\.Search|Failed to handle \/api\//.test(m));
  check(errs.length === 0, `errors in the console: ${errs.length}${errs.length ? ` (${String(errs[0]).slice(0, 200)})` : ''}`);
} catch (e) {
  console.error(e?.message ?? String(e));
  ok = false;
} finally {
  if (kept) clearEditorSaves();
  await editor.stopPlay().catch(() => { });
  await editor.autoTick(false).catch(() => { });
}
console.log(ok ? 'coconuts: as meant' : 'coconuts: NOT as meant');
process.exit(ok ? 0 : 1);
