#!/usr/bin/env node
// The crossing to the forest island, sailed in play (B155): Play mode in the open Editor, the raft under the woven sail in the weather as it comes, steered by the scripted run's helmsman (Probe) for the forest island's landing from 60 m off the village's dock, and back again from the landing, the whole game hurried; each way, how long it took, how near it came and where it ended. Each leg starts with the mast whole and the woven sail set (T22). With --film <folder>, the cove coming into sight from the crossing's middle (Shift F8), looking at the forest island, 20 s: at the first clear hour of the next two days (by day, no storm or fog, the air clear to --see times the island's distance, by the weather ahead as weather.mjs asks it), the world's clock moved on to it, seen from the bow, past the mast (T22).
import { mkdirSync, readFileSync } from 'node:fs';
import path from 'node:path';
import * as editor from './lib/editor.mjs';
import { take } from './lib/lock.mjs';
import { filmSummary } from './lib/frames.mjs';

const usage = `node tools/crossing.mjs [--times 8] [--most 5400] [--film <folder>] [--only film] [--see 1.5]
    a line each way, then "crossing: as meant" or "crossing: NOT as meant"`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, fallback) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : fallback; };
const times = Number(flag('--times', 8));
const most = Number(flag('--most', 5400));
const film = flag('--film', null);
const onlyFilm = flag('--only', '') === 'film';
const clearSee = Number(flag('--see', 1.5));
const wait = (ms) => new Promise((r) => setTimeout(r, ms));

const pre = `var s = Sailor.Mine; var c = Castaway.Instance; var p = Probe.Instance; var inv = System.Globalization.CultureInfo.InvariantCulture; var up = UnityEngine.Vector3.up; var sea = Sea.Instance; var seed = Village.Instance.seed;
Boat Raft() { foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.design.awash && !b.Stowed) return b; return null; }`;
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`));

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };

async function sail(outbound) {
  const from = outbound ? 'Castaway.CrossingFrom(seed)' : 'Castaway.ForestLanding(seed)';
  const to = outbound ? 'Castaway.ForestLanding(seed)' : 'Castaway.CrossingFrom(seed)';
  await ev(`var r = Raft(); var a = ${from}; var b = ${to}; var way = b - a; way.y = 0f; var at = r.Floating(sea, a); c.Place(at, r.Level(sea, at, UnityEngine.Quaternion.LookRotation(way.normalized, up))); r.LayOnSeaAgain(); r.MakeFast(null, 0f); r.Anchor.Stow(); if (r.MastBroken) r.StepMast(); if (r.Cloth != SailCloth.Woven) r.Fit(SailCloth.Woven); r.Sail.set = 1f; s.Board(r, r.transform.position); s.TestTake(Grip.Tiller, UnityEngine.Vector2.zero); return 1;`);
  await wait(2000);
  const whole = await ev('var r = Raft(); return string.Format(inv, "{0} {1:0} {2:0.00}", !r.MastBroken, r.Sail.area, r.Sail.set);');
  const [mastWhole, area, set] = whole.split(' ');
  check(mastWhole === 'True' && Number(area) > 0, `${outbound ? 'out' : 'home'}: the leg starts with the mast whole ${mastWhole}, the sail ${area} m2 set ${set}`);
  const w0 = Number(await ev('return GameClock.World.ToString(inv);'));
  await ev(`var b = ${to}; var a = Raft().transform.position; p.Begin("${outbound ? 'B155 out to the forest island' : 'B155 home to the village'}", b - a); p.ArriveWithin = 60f; p.SteerTo(b); p.Hurry(${times}f, ${most}f); return 1;`);
  let closest = Infinity;
  for (;;) {
    await wait(3000);
    const [done, left, set] = (await ev(`var b = ${to}; var r = Raft(); r.Sail.set = 1f; var q = r.transform.position; return string.Format(inv, "{0} {1:0} {2}", p.Finished, new UnityEngine.Vector2(q.x - b.x, q.z - b.z).magnitude, r.MastBroken);`)).split(' ');
    closest = Math.min(closest, Number(left));
    if (done === 'True') break;
  }
  const secs = Number(await ev('return GameClock.World.ToString(inv);')) - w0;
  const end = await ev(`var b = ${to}; var r = Raft(); var q = r.transform.position; var m = WeatherAhead.At(seed, new UnityEngine.Vector2(q.x, q.z), GameClock.World, Pace.Settings, Sky.Instance.HourShift, Sky.Instance.latitude, new WeatherCells.Systems()); return string.Format(inv, "{0:0} m from the mark, ended at ({1:0}, {2:0}), aground {3}, the mast broken {4}, the wind now level {5:0.0}", new UnityEngine.Vector2(q.x - b.x, q.z - b.z).magnitude, q.x, q.z, r.Aground, r.MastBroken, m.strength);`);
  const report = await ev('return p.Report();');
  const arrived = Number(end.split(' ')[0]) <= 60;
  const t = Math.round(secs);
  check(arrived, `${outbound ? 'out to the forest island' : 'home to the village'} under the woven sail: ${arrived ? `arrived in ${Math.floor(t / 60)} min ${String(t % 60).padStart(2, '0')} s of the game` : `not arrived in ${Math.round(secs / 60)} min of the game`}; ${end}; closest ${closest} m`);
  console.log(`     ${report.split('\n')[0].slice(0, 300)}`);
}

try {
  await take('crossing.mjs');
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Castaway.Instance != null && Sailor.Mine != null && Village.Instance != null && Probe.Instance != null' });
  await editor.evaluate('Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip;', { seconds: 120, what: 'the skip points ready' });
  await ev('c.SkipToVillage(); return 1;');
  await wait(3000);
  if (!onlyFilm) {
    await sail(true);
    await sail(false);
  }
  if (film) {
    const out = path.resolve(film);
    mkdirSync(out, { recursive: true });
    const clear = await ev(`var mid = UnityEngine.Vector3.Lerp(Castaway.CrossingFrom(seed), Castaway.ForestLanding(seed), 0.5f); var far = UnityEngine.Vector3.Distance(mid, Castaway.ForestLanding(seed)); var xz = new UnityEngine.Vector2(mid.x, mid.z); var sys = new WeatherCells.Systems(); double now = GameClock.World, best = double.NaN; float bestSee = 0f; WeatherAhead.Moment pick = default;
for (double t = now; t < now + 2.0 * Pace.Settings.DaySeconds && double.IsNaN(best); t += 300.0) { var m = WeatherAhead.At(seed, xz, t, Pace.Settings, Sky.Instance.HourShift, Sky.Instance.latitude, sys); if (m.sunHeight > 0.3f && m.storm < 0.1f && m.fog < 0.05f && m.see > far * ${clearSee}f) { best = t; bestSee = m.see; pick = m; } }
if (double.IsNaN(best)) return "none";
GameClock.Ahead += best - now; return string.Format(inv, "{0:0} {1:0.0} {2:0} {3:0.00} {4:0.00} {5:0}", best - now, pick.hour, bestSee, pick.storm, pick.sunHeight, far);`);
    if (clear === 'none') check(false, 'a clear hour in the next two days: none found');
    else {
      const [ahead, hour, see, storm, sun, far] = clear.split(' ');
      check(true, `the film's hour, picked from the weather ahead (WeatherAhead.At, as weather.mjs asks it): ${hour} h, ${ahead} s on; the air clear to ${see} m against the island ${far} m off, storm ${storm}, the sun ${sun} up`);
    }
    await ev('s.TestTake(null, UnityEngine.Vector2.zero); c.SkipToCrossing(); return 1;');
    await editor.until('return Islands.Instance != null && Islands.Instance.Ready;', { seconds: 120 });
    await ev('var r = Raft(); s.Board(r, r.transform.TransformPoint(new UnityEngine.Vector3(0f, 0.3f, r.design.length * 0.42f))); var t = Castaway.ForestLanding(seed); s.TestLook(() => t + up * 30f); return 1;');
    await wait(4000);
    const past = await ev('var r = Raft(); var cam = UnityEngine.Camera.main.transform; var top = r.MastFoot + r.transform.up * (r.design.sailHeight + r.design.depth); var a = UnityEngine.Vector3.Angle(cam.forward, top - cam.position); var b = UnityEngine.Vector3.Angle(cam.forward, r.MastFoot - cam.position); var t = Castaway.ForestLanding(seed); var see = UnityEngine.Vector3.Angle(cam.forward, t - cam.position); return string.Format(inv, "{0:0} {1:0} {2:0} {3:0}", UnityEngine.Mathf.Min(a, b), UnityEngine.Camera.main.fieldOfView, see, UnityEngine.Vector3.Distance(cam.position, t));');
    const [mastOff, fov, islandOff, islandFar] = past.split(' ').map(Number);
    check(mastOff > fov, `the view from the bow, past the mast: the mast ${mastOff} deg off the view's middle (the view ${fov} deg high), the forest island's landing ${islandOff} deg off it, ${islandFar} m away`);
    await ev(`var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); fm.show = false; var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.show = false; fm.Record(@"${out}", 20f, 15f); return 1;`);
    await editor.until('return !UnityEngine.Object.FindFirstObjectByType<FrameMeter>().IsRecording;', { seconds: 900, what: 'the film finished' });
    for (const l of filmSummary(readFileSync(path.join(out, 'frames.csv'), 'utf8'))) console.log(`     ${l}`);
    console.log(`     film in ${out}`);
  }
  const errs = (await editor.errors()).filter((m) => !/Starter Assets|RobotKit|UnityEditor\.Search|Failed to handle \/api\//.test(m));
  check(errs.length === 0, `errors in the console: ${errs.length}${errs.length ? ` (${String(errs[0]).slice(0, 200)})` : ''}`);
} catch (e) {
  console.error(e?.message ?? String(e));
  ok = false;
} finally {
  await editor.evaluate('GameClock.SetMultiplier(1f); return 1;').catch(() => { });
  await editor.stopPlay().catch(() => { });
  await editor.autoTick(false).catch(() => { });
}
console.log(ok ? 'crossing: as meant' : 'crossing: NOT as meant');
process.exit(ok ? 0 : 1);
