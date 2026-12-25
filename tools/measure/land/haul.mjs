#!/usr/bin/env node
// Timber and resin from the forest island, checked in play by one player (B152): Play mode in the open Editor. The raft laid off the forest island's landing; the player walks empty-handed by a timber log, then takes its lower end and drags it down the logs' slope to the cove's water (how fast, against walking), lets it go there (it floats), boards the raft and ties it astern looking at it; the raft sails 500 m on its autopilot with the log in tow (the line's length and pull, the log astern), is jumped off the village's beach (the log comes along astern), and the player swims to it, casts it off by taking it and drags it ashore to the village ("landed"). Then resin: a resin tree's lumps gathered by hand until it has none. Saved and loaded: the log and the lumps where they were.
import * as editor from '../../lib/editor.mjs';
import { clearEditorSaves } from '../../lib/machine.mjs';

const usage = `node tools/measure/land/haul.mjs [--verbose]
    a line a check, then "haul: as meant" or "haul: NOT as meant"`;

const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const verbose = args.includes('--verbose');
const wait = (ms) => new Promise((r) => setTimeout(r, ms));

const pre = `var s = Sailor.Mine; var things = LooseThings.Instance; var inv = System.Globalization.CultureInfo.InvariantCulture; var up = UnityEngine.Vector3.up; var sea = SeaInScene.Handed.InScene; var v = Village.Instance;
var isle = IslandPlan.Forest(v.seed); var t = isle.tall;
Boat Raft() { foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.IsTheRaft && !b.Stowed) return b; return null; }
UnityEngine.Vector3 W(UnityEngine.Vector2 p) => new UnityEngine.Vector3(p.x, isle.Height(p), p.y);
UnityEngine.Vector3 Flat(UnityEngine.Vector3 d) { d.y = 0f; return d.normalized; }
float Yaw(UnityEngine.Vector3 d) => UnityEngine.Mathf.Atan2(d.x, d.z) * UnityEngine.Mathf.Rad2Deg;
string P(UnityEngine.Vector3 p) => string.Format(inv, "({0:0.0}, {1:0.0}, {2:0.0})", p.x, p.y, p.z);
Loose Log() => things.Find(LOG);
UnityEngine.Vector3 Low(Loose x) { var a = x.transform.position - x.transform.forward * 3f; var b = x.transform.position + x.transform.forward * 3f; return a.y < b.y ? a : b; }
UnityEngine.Vector3 High(Loose x) { var a = x.transform.position - x.transform.forward * 3f; var b = x.transform.position + x.transform.forward * 3f; return a.y < b.y ? b : a; }`;
let log = 70;
const ev = async (code) => {
  const said = editor.text(await editor.evaluate(`${pre.replace('LOG', String(log))} ${code}`));
  if (verbose) console.log(`    ${code.slice(0, 110).replace(/\s+/g, ' ')} => ${said}`);
  return said;
};
const vec = async (code) => (await ev(`var p = ${code}; return string.Format(inv, "{0:0.000} {1:0.000} {2:0.000}", p.x, p.y, p.z);`)).split(' ').map(Number);
const flat = (a, b) => Math.hypot(a[0] - b[0], a[2] - b[2]);
const still = 's.TestTake(null, UnityEngine.Vector2.zero); s.TestMove(UnityEngine.Vector2.zero); s.TestRun(false);';

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };

async function walk(target, seconds, stop = 'false') {
  await ev(`var to = ${target}; s.TestLookAndHold(() => to + up * 1.2f); s.TestMove(new UnityEngine.Vector2(0f, 1f)); return 1;`);
  const from = Date.now();
  while (Date.now() - from < seconds * 1000) {
    await wait(500);
    if (editor.yes(await ev(`return ${stop};`))) break;
  }
  await ev('s.TestMove(UnityEngine.Vector2.zero); return 1;');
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
  await ev('SkyInScene.Handed.InScene.SetHour(10f); return 1;');

  const count = Number(await ev('int n = 0; foreach (var x in things.All) if (x != null && x.IsTimber) n++; return n;'));
  check(count >= 3, `timber logs lying on the forest island: ${count} (${await ev('var sb = new System.Text.StringBuilder(); foreach (var x in things.All) if (x != null && x.IsTimber) sb.Append(x.Id + " " + x.State + " " + P(x.transform.position) + "; "); return sb.ToString();')})`);

  await ev('var r = Raft(); var w = new UnityEngine.Vector3(t.landingWater.x, 0f, t.landingWater.y); var at = r.Afloat.Floating(SeaInScene.Handed, w); Castaway.Instance.Place(at, r.Afloat.Level(SeaInScene.Handed, at, UnityEngine.Quaternion.LookRotation(Flat(W(t.landing) - w), up))); r.Afloat.LayOnSeaAgain(); return 1;');
  await editor.until('return Islands.Instance != null && Islands.Instance.Ready && ResinTree.All.Count > 0;', { seconds: 120, what: 'the forest island built' });
  await wait(2000);
  const grounded = await ev('var x = Log(); float down = -99f; foreach (var hit in UnityEngine.Physics.RaycastAll(x.transform.position + up * 3f, -up, 10f)) if (hit.collider.attachedRigidbody == null) down = UnityEngine.Mathf.Max(down, hit.point.y); return string.Format(inv, "{0:0.00}", x.transform.position.y - down);');
  check(Number(grounded) > 0 && Number(grounded) < 0.9, `log ${log} lies on the drawn ground beside its windfall (its middle ${grounded} m over the ground under it)`);

  const toward = 'W(t.logFoot)';
  await ev(`var x = Log(); var lo = Low(x); var d = Flat(lo - High(x)); var at = lo + d * 2.5f; at.y = isle.Height(new UnityEngine.Vector2(at.x, at.z)); s.Strand(at, Yaw(d)); return 1;`);
  await wait(800);
  const p0 = await vec('s.transform.position');
  const w0 = Date.now();
  await walk(toward, 4);
  const empty = flat(p0, await vec('s.transform.position')) / ((Date.now() - w0) / 1000);

  await ev(`${still} var x = Log(); var lo = Low(x); var d = Flat(lo - High(x)); var at = lo + d * 0.9f; at.y = isle.Height(new UnityEngine.Vector2(at.x, at.z)); s.Strand(at, Yaw(-d)); s.TestLook(() => lo); return 1;`);
  await wait(800);
  await ev('s.TestClose(true); return 1;');
  await wait(800);
  const took = await ev('var x = Log(); return string.Format(inv, "{0} by {1}, hauling {2}, carrying {3}, pace {4:0.00}", x.State, x.Who, things.Hauling == x, s.Carrying, s.Hauls);');
  check(/^Held by 0, hauling True, carrying 8, pace 0\.30/.test(took), `an empty hand on its lower end takes it: ${took}`);
  const s0 = await vec('s.transform.position');
  const l0 = await vec('Log().transform.position');
  const t0 = Date.now();
  await walk(toward, 12);
  const s1 = await vec('s.transform.position');
  const l1 = await vec('Log().transform.position');
  const dragged = flat(s0, s1) / ((Date.now() - t0) / 1000);
  check(dragged > 0.15 && dragged < empty * 0.5, `dragged alone down the logs' slope: the player ${flat(s0, s1).toFixed(1)} m at ${dragged.toFixed(2)} m/s against ${empty.toFixed(2)} walking empty-handed; the log ${flat(l0, l1).toFixed(1)} m, its middle ${flat(s1, l1).toFixed(1)} m from the player`);

  await walk('W(t.landingWater) - up * 3f', 150, 's.Swimming');
  await walk('W(t.landingWater) - up * 3f', 4);
  await ev('s.TestClose(false); return 1;');
  await wait(3000);
  const floats = await ev('var x = Log(); var p = x.transform.position; return string.Format(inv, "{0} {1:0.00} m over the sea, kinematic {2}", x.State, p.y - sea.HeightAt(p), x.Body.isKinematic);');
  check(/^Free/.test(floats) && Math.abs(Number(floats.split(' ')[1])) < 0.45, `let go in the cove's water it floats: ${floats}`);

  await ev(`${still} var x = Log(); var r = Raft(); var d = Flat(x.transform.position - W(t.landing)); var at = r.Afloat.Floating(SeaInScene.Handed, x.transform.position + d * 3.5f); Castaway.Instance.Place(at, r.Afloat.Level(SeaInScene.Handed, at, UnityEngine.Quaternion.LookRotation(d, up))); r.Afloat.LayOnSeaAgain(); return 1;`);
  await wait(1500);
  await ev('var r = Raft(); s.Board(r, r.transform.position); return 1;');
  await wait(800);
  let tied = '';
  let tries = 0;
  for (; tries < 3 && tied !== 'Towed True'; tries++) {
    await ev('var x = Log(); s.TestLook(() => x.transform.position); return 1;');
    await wait(600);
    const looked = await ev('var x = Log(); var e = UnityEngine.Camera.main.transform.position; return string.Format(inv, "{0:0.0} m from the eye, the aim ring {1}", UnityEngine.Vector3.Distance(e, x.transform.position), s.LooseAt.HasValue ? "on it" : "off");');
    if (verbose) console.log(`    ${looked}`);
    await ev('s.TestClose(true); return 1;');
    await wait(800);
    await ev('s.TestClose(false); s.TestLook(() => null); return 1;');
    tied = await ev('var x = Log(); return x.State + " " + (LooseThings.TowedBy(x) == Raft());');
    if (tied !== 'Towed True') console.log(`     (not tied at try ${tries + 1}: ${looked})`);
  }
  check(tied === 'Towed True', `aboard, an empty hand on the floating log ties it astern: ${tied}, at try ${tries}`);

  const moored = await ev('var r = Raft(); return string.Format(inv, "tied to a post {0}, the anchor line out {1:0.0} m", r.Afloat.TiedTo != null, r.Anchor.Out);').catch(() => 'unknown');
  console.log(`     (the raft before the tow: ${moored})`);
  await ev('var r = Raft(); r.Afloat.MakeFast(null, 0f); r.Anchor.Stow(); var d = Flat(W(t.landingWater) - W(t.landing)); var at = r.Afloat.Floating(SeaInScene.Handed, W(t.landingWater) + d * 200f); Castaway.Instance.Place(at, r.Afloat.Level(SeaInScene.Handed, at, UnityEngine.Quaternion.LookRotation(d, up))); r.Afloat.LayOnSeaAgain(); return 1;');
  await wait(2000);
  await ev('SkyInScene.Handed.InScene.driveSea = false; var w = sea.weather; w.windStrength = 2.5f; var off = Flat(Raft().transform.position - W(t.landing)); w.windToward = new UnityEngine.Vector2(off.x, off.z); sea.weather = w; var r = Raft(); r.Sail.set = 1f; var a = r.gameObject.AddComponent<Autopilot>(); a.offWind = 160f; GameClock.SetMultiplier(8f); return 1;');
  const from = await vec('Raft().transform.position');
  const world0 = Number(await ev('return GameClock.World.ToString(inv);'));
  const samples = [];
  let gone = 0;
  let towState = '';
  const towFrom = Date.now();
  while (Date.now() - towFrom < 900000 && gone < 500) {
    await wait(2000);
    const l = (await ev('var r = Raft(); var x = Log(); var tow = x.GetComponent<Tow>(); return string.Format(inv, "{0:0.00} {1:0} {2:0.00} {3}", tow != null ? (tow.Tied - tow.Stern).magnitude : -1f, tow != null ? tow.Pull : 0f, r.Body.linearVelocity.magnitude, x.State);')).split(' ');
    samples.push(l.slice(0, 3).map(Number));
    towState = l[3];
    gone = flat(from, await vec('Raft().transform.position'));
  }
  const game = Number(await ev('return GameClock.World.ToString(inv);')) - world0;
  const mean = (k) => samples.reduce((a, b) => a + b[k], 0) / Math.max(1, samples.length);
  const most = (k) => Math.max(...samples.map((x) => x[k]));
  const broke = await ev('return Raft().Rig.MastBroken.ToString();');
  check(gone >= 500 && towState === 'Towed' && most(0) < 7 && broke === 'False', `towed ${gone.toFixed(0)} m on the autopilot in ${game.toFixed(0)} s of the game (${((Date.now() - towFrom) / 1000).toFixed(0)} s real), ${(gone / game).toFixed(2)} m/s: the log astern all the way, the line from the stern to it ${mean(0).toFixed(1)} m on average and at most ${most(0).toFixed(1)} (${5} m of line), pulling ${mean(1).toFixed(0)} N on average and at most ${most(1).toFixed(0)}; the mast broken ${broke}`);
  await ev('var r = Raft(); UnityEngine.Object.Destroy(r.GetComponent<Autopilot>()); GameClock.SetMultiplier(1f); r.Sail.set = 0f; SkyInScene.Handed.InScene.driveSea = true; return 1;');

  const shore = 'var home = IslandPlan.Home(v.seed); var way = new UnityEngine.Vector3(home.villageWay.x, 0f, home.villageWay.y).normalized; var side = UnityEngine.Vector3.Cross(up, way); var beach = v.Hearth + side * 22f;';
  await ev(`${shore} var r = Raft(); var at = r.Afloat.Floating(SeaInScene.Handed, v.DockHead + side * 22f + way * 25f); Castaway.Instance.Place(at, r.Afloat.Level(SeaInScene.Handed, at, UnityEngine.Quaternion.LookRotation(-way, up))); r.Afloat.LayOnSeaAgain(); return 1;`);
  await wait(3000);
  const came = await ev('var x = Log(); var tow = x.GetComponent<Tow>(); return string.Format(inv, "{0} {1:0.0}", x.State, (tow.Tied - tow.Stern).magnitude);');
  check(/^Towed/.test(came) && Number(came.split(' ')[1]) < 8, `the raft jumped off the village's beach: the log came along astern (${came} m of line)`);

  await ev(`${still} var x = Log(); var near = x.transform.position; var to = Flat(v.Hearth - near); var at = near - to * 0.5f + UnityEngine.Vector3.Cross(up, to) * 0.6f; s.Strand(new UnityEngine.Vector3(at.x, sea.HeightAt(at) - 0.6f, at.z), Yaw(to)); s.TestLook(() => Log().transform.position); return 1;`);
  await wait(1000);
  await ev('s.TestClose(true); return 1;');
  await wait(800);
  const cast = await ev('var x = Log(); return x.State + " " + (things.Hauling == x) + " " + (x.GetComponent<Tow>() == null);');
  check(cast === 'Held True True', `swimming, an empty hand on it casts it off and takes it: ${cast}`);
  await walk('v.Hearth + UnityEngine.Vector3.Cross(up, new UnityEngine.Vector3(IslandPlan.Home(v.seed).villageWay.x, 0f, IslandPlan.Home(v.seed).villageWay.y).normalized) * 22f', 240, 'Log().transform.position.y > sea.HeightAt(Log().transform.position) + 1.2f && UnityEngine.Vector3.Distance(Log().transform.position, v.Hearth) < 50f');
  await ev('s.TestClose(false); return 1;');
  await wait(3000);
  const landed = await ev('var x = Log(); return string.Format(inv, "{0} landed {1}, {2:0} m from the fire, {3:0.0} m over the sea", x.State, things.Landed(x.Id), UnityEngine.Vector3.Distance(x.transform.position, v.Hearth), x.transform.position.y - sea.HeightAt(x.transform.position));');
  check(/^Free landed True/.test(landed), `dragged ashore and let go at the village: ${landed}`);

  await ev(`${still} var r = Raft(); var w = new UnityEngine.Vector3(t.landingWater.x, 0f, t.landingWater.y); var at = r.Afloat.Floating(SeaInScene.Handed, w); Castaway.Instance.Place(at, r.Afloat.Level(SeaInScene.Handed, at, UnityEngine.Quaternion.LookRotation(Flat(W(t.landing) - w), up))); r.Afloat.LayOnSeaAgain(); s.Board(r, r.transform.position); return 1;`);
  await editor.until('return ResinTree.All.Count > 0 && Islands.Instance.Ready;', { seconds: 120, what: 'the forest island built again' });
  await wait(2000);
  await ev(`${still} var r = ResinTree.All[0]; var foot = r.transform.position; var d = Flat(W(t.landing) - foot); var at = foot + d * (r.Radius + 0.9f); at.y = isle.Height(new UnityEngine.Vector2(at.x, at.z)); s.Strand(at, Yaw(-d)); return 1;`);
  await wait(1500);
  const lumps = [];
  for (let i = 0; i < 4; i++) {
    await ev('var r = ResinTree.All[0]; s.TestLook(() => r.Look(UnityEngine.Camera.main.transform.position)); return 1;');
    await wait(600);
    await ev('s.TestClose(true); return 1;');
    await wait(700);
    lumps.push(await ev('var h = things.InHand(0); var r = ResinTree.All[0]; return string.Format(inv, "{0} left {1}", h != null ? h.Kind.ToString() : "nothing", r.Left);'));
    await ev('s.TestClose(false); s.TestLook(() => s.transform.position + s.transform.forward * 1.2f - up * 1.4f); return 1;');
    await wait(700);
  }
  check(lumps[0] === 'Resin left 2' && lumps[1] === 'Resin left 1' && lumps[2] === 'Resin left 0' && lumps[3] === 'nothing left 0', `an empty hand at a resin tree's scored bark gathers a lump, ${3} a tree: ${lumps.join('; ')}`);

  kept = clearEditorSaves();
  const listed = 'var all = new System.Collections.Generic.List<string>(); foreach (var x in things.All) if (x != null && (x.IsTimber || x.IsResin)) all.Add(string.Format(inv, "{0} {1} {2:0} {3:0} {4:0}", x.Kind, x.State, x.transform.position.x, x.transform.position.y, x.transform.position.z)); all.Sort(); return string.Join("; ", all);';
  await wait(4000);
  const near = (a, b) => { const A = a.split('; '), B = b.split('; '); return A.length === B.length && A.every((l, i) => { const p = l.split(' '), q = B[i].split(' '); return p[0] === q[0] && p[1] === q[1] && [2, 3, 4].every((k) => Math.abs(Number(p[k]) - Number(q[k])) <= 1.5); }); };
  const before = await ev(listed);
  await ev('UnityEngine.Object.FindFirstObjectByType<PauseMenu>().SaveNow(); return 1;');
  await wait(1500);
  await ev('var x = Log(); things.DropAt(x, x.transform.position + up * 40f, x.transform.rotation, UnityEngine.Vector3.zero); return 1;');
  await ev('UnityEngine.Object.FindFirstObjectByType<PauseMenu>().LoadNow(); return 1;');
  await wait(3000);
  const loaded = await ev(listed);
  check(near(before, loaded), `saved and loaded, the logs and the lumps where they were (within 1.5 m: the lumps slide on the slope):\n       before ${before}\n       after  ${loaded}`);

  const errs = (await editor.errors()).filter((m) => !/Starter Assets|RobotKit|UnityEditor\.Search|Failed to handle \/api\//.test(m));
  check(errs.length === 0, `errors in the console: ${errs.length}${errs.length ? ` (${String(errs[0]).slice(0, 200)})` : ''}`);
} catch (e) {
  console.error(e?.message ?? String(e));
  ok = false;
} finally {
  if (kept) clearEditorSaves();
  await editor.evaluate('GameClock.SetMultiplier(1f); return 1;').catch(() => { });
  await editor.stopPlay().catch(() => { });
  await editor.autoTick(false).catch(() => { });
}
console.log(ok ? 'haul: as meant' : 'haul: NOT as meant');
process.exit(ok ? 0 : 1);
