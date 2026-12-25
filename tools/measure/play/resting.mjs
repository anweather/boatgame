#!/usr/bin/env node
// Resting places and passing time in play (L16): Play mode in the open Editor. Each of the fire's log seats, the bench and every hut's beds taken as a player takes them (stood in front, looked at, an empty hand closed): the pose, the eyes' height over the place and a picture of some; then alone in a bed at 20:00, the real seconds until the world stops at dawn, the hour reached and every boat still tied; the village's next storm in the night (W20's switch: homeShare 1, laneShare 1, stormDays 1.5; the next storm in the seed's weather brought to 1,100 s after bedtime by WeatherAhead.StormIn) wakes the sleeper (the hour of its first signs and the hour it stopped); --film <folder> sits by the fire at dusk and takes a picture a second until dawn, made into an MP4.
import { execFileSync } from 'node:child_process';
import { mkdirSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/play/resting.mjs [--pictures <folder>] [--film <folder>] [--only places,night,storm]
    a line a place, the night alone, the storm in the night; "resting: as meant" or "resting: NOT as meant"`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const pictures = flag('--pictures', null);
const film = flag('--film', null);
const only = flag('--only', 'places,night,storm').split(',');
const wait = (ms) => new Promise((r) => setTimeout(r, ms));
const inv = 'System.Globalization.CultureInfo.InvariantCulture';
const pre = `var s = Sailor.Mine; var cam = UnityEngine.Camera.main.transform; var inv = ${inv}; var places = Sailor.VillagePlaces;`;
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`));

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };

async function picture(folder, name) {
  if (!folder) return;
  mkdirSync(path.resolve(folder), { recursive: true });
  const file = path.join(path.resolve(folder), `${name}.png`);
  await editor.capture(file);
  return file;
}

async function standUp() {
  await ev('s.TestMove(new UnityEngine.Vector2(0f, 1f)); return 1;');
  await wait(300);
  await ev('s.TestMove(UnityEngine.Vector2.zero); return 1;');
  await wait(300);
}

async function takePlace(i) {
  const from = await ev(`var p = places[${i}]; var spot = p.Spot(0);
UnityEngine.Vector3 stand = spot + p.Way * (p.kind == RestingPlaces.Kind.Bed ? 0.9f : 1.1f); if (p.kind == RestingPlaces.Kind.Bed) { var huts = Village.Instance.Huts; stand.y = p.hut < huts.Count ? huts[p.hut].middle.y + HutPlan.FloorUp + 0.02f : Village.Instance.Rooms[p.hut - huts.Count].floor.y + 0.02f; }
var d = spot - stand; d.y = 0f; s.Strand(stand + UnityEngine.Vector3.up * 0.05f, UnityEngine.Mathf.Atan2(d.x, d.z) * UnityEngine.Mathf.Rad2Deg); s.TestMove(UnityEngine.Vector2.zero); s.TestLook(() => spot); return p.kind.ToString();`);
  await editor.frames(40);
  await ev('s.TestClose(true); return 1;');
  await editor.frames(4);
  await ev('s.TestClose(false); return 1;');
  await editor.frames(10);
  await ev(`var p = places[${i}]; var e = cam.position; var ahead = p.Lying ? e + p.Way * 3f + UnityEngine.Vector3.up * 2.5f : e + p.Way * 10f - UnityEngine.Vector3.up * 1.5f; s.TestLook(() => ahead); return 1;`);
  await editor.frames(30);
  const r = (await ev(`var p = places[${i}]; var top = p.at.y; return string.Format(inv, "{0}|{1}|{2:0.00}|{3:0.00}|{4}", s.Pose, s.RestingAt, cam.position.y - top, s.transform.position.y - top, p.hut);`)).split('|');
  return { kind: from, pose: r[0], at: Number(r[1]), eyes: Number(r[2]), feet: Number(r[3]), hut: Number(r[4]) };
}

async function places() {
  const kinds = (await ev('return string.Join(",", System.Linq.Enumerable.Select(places, p => p.kind.ToString()));')).split(',');
  console.log(`the village's resting places: ${kinds.length} (${['FireLog', 'Bench', 'Bed', 'DockEdge', 'DockHead'].map((k) => `${kinds.filter((x) => x === k).length} ${k}`).join(', ')})`);
  console.log('place                 pose     eyes over its top  feet over it');
  const wanted = kinds.map((k, i) => [k, i]).filter(([k]) => k === 'FireLog' || k === 'Bench' || k === 'Bed');
  const pictured = new Set();
  let beds = 0, bedsLying = 0;
  for (const [k, i] of wanted) {
    const r = await takePlace(i);
    const meant = k === 'Bed' ? 'Lying' : 'Sitting';
    const good = r.pose === meant && r.at === i;
    if (k === 'Bed') { beds++; if (good) bedsLying++; }
    console.log(`${(k + ' ' + i + (r.hut >= 0 ? ` (hut ${r.hut})` : '')).padEnd(22)}${r.pose.padEnd(9)}${r.eyes.toFixed(2).padStart(6)} m${''.padEnd(12)}${r.feet.toFixed(2).padStart(6)} m${good ? '' : '  NOT'}`);
    if (!good) ok = false;
    if (!pictured.has(k) || k === 'FireLog') {
      pictured.add(k);
      const f = await picture(pictures, `${k.toLowerCase()}-${i}`);
      if (f) console.log(`    picture ${f}`);
    }
    await standUp();
  }
  check(bedsLying === beds && beds > 0, `lying down works on ${bedsLying} of ${beds} beds`);
}

async function night() {
  await ev('var sky = SkyInScene.Handed.InScene; sky.ShiftHour(UnityEngine.Mathf.Repeat(20f - sky.hour, 24f)); return 1;');
  await editor.frames(10);
  const bed = Number(await ev('for (int i = 0; i < places.Count; i++) if (places[i].kind == RestingPlaces.Kind.Bed) return i.ToString(); return "-1";'));
  console.log(`  laid for the night: ${await ev('var raft = OwnRafts.Instance != null ? OwnRafts.Instance.Strike() : null; var canoe = CanoeYard.Instance != null ? (Boat)CanoeYard.Instance.LaunchNow() : null; return (raft != null ? raft.name + (raft.Afloat.TiedTo != null ? " tied" : " not tied") : "no raft") + ", " + (canoe != null ? canoe.name + (canoe.Afloat.TiedTo != null ? " tied" : " not tied") : "no canoe");')}`);
  await editor.frames(60);
  const tiedCode = 'var sb = new System.Text.StringBuilder(); foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) { if (b.Stowed || !b.gameObject.activeInHierarchy || b.Afloat.TiedTo == null && b.name != "Village canoe") continue; var p = b.transform.position; sb.Append(string.Format(inv, "{0}={1:0.0},{2:0.0};", b.name, p.x, p.z)); } return sb.ToString();';
  const tiedBefore = (await ev(tiedCode)).split(';').filter(Boolean);
  const r = await takePlace(bed);
  check(r.pose === 'Lying', `in bed ${bed} at 20:00: ${r.pose}`);
  const t0 = Date.now();
  const w0 = Number(await ev('return GameClock.World.ToString(inv);'));
  let said = '';
  while (Date.now() - t0 < 120000) {
    await wait(500);
    said = await ev('var h = Hurrying.Instance; return string.Format(inv, "{0}|{1}|{2:0.00}|{3:0.0}|{4:0.0}", h.passing.Passing, h.passing.Stopped, SkyInScene.Handed.InScene.hour, GameClock.World, h.passing.Pace);');
    const [passing, stopped] = said.split('|');
    if (passing === 'False' && stopped !== 'None' && Date.now() - t0 > 2000) break;
  }
  const real = (Date.now() - t0) / 1000;
  const [, stopped, hour, world] = said.split('|');
  const after = Object.fromEntries((await ev(tiedCode)).split(';').filter(Boolean).map((x) => x.split('=')));
  const moved = tiedBefore.map((x) => x.split('=')).map(([n, xz]) => {
    if (!after[n]) return `${n} no longer tied`;
    const [a, b] = xz.split(',').map(Number), [c, d] = after[n].split(',').map(Number);
    const m = Math.hypot(c - a, d - b);
    return m > 3 ? `${n} moved ${m.toFixed(1)} m` : null;
  }).filter(Boolean);
  const all = tiedBefore.length, loose = moved.length, which = moved.join('; ');
  check(stopped === 'Light' && Math.abs(Number(hour) - 6) < 0.1, `alone in bed from 20:00: the world ran ${(Number(world) - w0).toFixed(0)} s in ${real.toFixed(1)} s of play and stopped (${stopped}) at ${hour} h`);
  check(loose === 0, `after the night the ${all} boats tied or laid before it (${tiedBefore.map((x) => x.split('=')[0]).join(', ')}) still tied within 3 m${loose ? ': ' + which : ''}`);
  await standUp();
}

async function storm() {
  await ev('var sky = SkyInScene.Handed.InScene; sky.ShiftHour(UnityEngine.Mathf.Repeat(20f - sky.hour, 24f)); return 1;');
  await editor.frames(10);
  const bed = Number(await ev('for (int i = 0; i < places.Count; i++) if (places[i].kind == RestingPlaces.Kind.Bed) return i.ToString(); return "-1";'));
  const brought = await ev('var pace = Pace.Settings; pace[Storms.HomeShare] = 1f; pace[Storms.LaneShare] = 1f; pace[Storms.StormDays] = 1.5f; Pace.Use(pace); var f = Village.Instance.Fire; return WeatherAhead.StormIn(Islands.Instance.seed, new UnityEngine.Vector2(f.x, f.z), 1100f) ? "the village\'s next storm in the seed\'s weather brought to 1,100 s on" : "no storm over the village in the next 48 hours of the weather";');
  console.log(`  W20's switch: the home waters and the lane as stormy as anywhere (homeShare 1, laneShare 1), a storm every 1.5 days a place, applied (Pace.Use); ${brought}`);
  const r = await takePlace(bed);
  check(r.pose === 'Lying', `in bed at 20:00 with a storm brought to the village 1,100 s of the world on (its signs 900 s before it): ${r.pose}`);
  const t0 = Date.now();
  let said = '';
  while (Date.now() - t0 < 120000) {
    await wait(500);
    said = await ev('var h = Hurrying.Instance; return string.Format(inv, "{0}|{1}|{2:0.00}", h.passing.Passing, h.passing.Stopped, SkyInScene.Handed.InScene.hour);');
    const [passing, stopped] = said.split('|');
    if (passing === 'False' && stopped !== 'None' && Date.now() - t0 > 2000) break;
  }
  const [, stopped, hour] = said.split('|');
  const signs = await ev('var f = Village.Instance.Fire; var sky = SkyInScene.Handed.InScene; bool now = PassingTime.StormSigns(Islands.Instance.seed, new UnityEngine.Vector2(f.x, f.z), GameClock.World, Pace.Settings, sky.HourShift); return now.ToString();');
  check(stopped === 'Sign', `the storm's first signs woke the sleeper: stopped (${stopped}) at ${hour} h, the signs ${signs === 'True' ? 'on' : 'not yet'} at the village`);
  await ev('var pace = Pace.Settings; pace[Storms.HomeShare] = 0f; pace[Storms.LaneShare] = 0f; pace[Storms.StormDays] = 2.25f; Pace.Use(pace); return 1;');
  await standUp();
}

async function fireFilm() {
  const folder = path.resolve(film);
  const frames = path.join(folder, 'frames');
  mkdirSync(frames, { recursive: true });
  await ev('var sky = SkyInScene.Handed.InScene; sky.ShiftHour(UnityEngine.Mathf.Repeat(18.1f - sky.hour, 24f)); return 1;');
  await editor.frames(10);
  const log = Number(await ev('for (int i = 0; i < places.Count; i++) if (places[i].kind == RestingPlaces.Kind.FireLog) return i.ToString(); return "-1";'));
  const r = await takePlace(log);
  check(r.pose === 'Sitting', `on the fire's log at 18:06 for the film: ${r.pose}`);
  await ev('var fire = Village.Instance.Fire + UnityEngine.Vector3.up * 0.6f; s.TestLook(() => fire); return 1;');
  const t0 = Date.now();
  let n = 0, said = '';
  while (Date.now() - t0 < 400000) {
    await editor.capture(path.join(frames, `${String(n).padStart(4, '0')}.png`));
    n++;
    said = await ev('var h = Hurrying.Instance; return string.Format(inv, "{0}|{1}|{2:0.00}", h.passing.Passing, h.passing.Stopped, SkyInScene.Handed.InScene.hour);');
    const [passing, stopped] = said.split('|');
    if (passing === 'False' && stopped !== 'None' && Date.now() - t0 > 3000) break;
    await wait(400);
  }
  const real = (Date.now() - t0) / 1000;
  const out = path.join(folder, 'by-the-fire-dusk-to-dawn.mp4');
  execFileSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', '12', '-i', path.join(frames, '%04d.png'), '-vf', 'scale=1280:-2', '-c:v', 'libx264', '-pix_fmt', 'yuv420p', '-crf', '26', out]);
  console.log(`film: ${n} pictures over ${real.toFixed(0)} s of play, sitting by the fire from 18:06 until it stopped (${said.split('|')[1]}) at ${said.split('|')[2]} h: ${out}`);
  await standUp();
}

let done = false;
try {
  await take(`resting.mjs ${only.join(',')}`);
  await editor.ready();
  if (await editor.playing()) await editor.stopPlay();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Village.Instance != null && Village.Instance.Huts.Count > 0 && Islands.Instance.Ready && Hurrying.Instance != null' });
  await ev('var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false; var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (fm != null) fm.show = false; return 1;');
  if (only.includes('places')) await places();
  if (only.includes('night')) await night();
  if (only.includes('storm')) await storm();
  if (film) await fireFilm();
  done = true;
} catch (e) { editor.fail(e); }
finally { await editor.stopPlay().catch(() => { }); }
console.log(`resting: ${ok && done ? 'as meant' : 'NOT as meant'}`);
process.exit(ok && done ? 0 : 1);
