#!/usr/bin/env node
// Jumping off the raft (B240), checked in play: Play mode in the open Editor, begun aboard off the village, the sea calm unless said. The player stands at the raft's edge and jumps outward in four places: open water 40 m off the dock's head (deep: a dive), alongside the dock's head (a hop onto the dock), in the shallows beside the dock about 0.8 m deep (a hop down onto the bottom, on its feet) and beached in a hand's depth facing the beach (a hop onto the sand). Then, in a swell, it walks hard at the raft's side for 20 s (the edge holds it: never over without a jump). For each: whether it dived, where it came down (the water's depth there), and whether it stood. With --film <folder>: an MP4 from one's own eyes (15 frames a second, played twice as fast) and a still of each.
import { mkdirSync, rmSync, readdirSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/play/hop.mjs [--film <folder>]
    a line for each jump and check, then "hop: as meant" or "hop: NOT as meant"`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const filmTo = flag('--film', null);

const pre = `var s = Sailor.Mine; var c = Castaway.Instance; var v = Village.Instance; var sea = SeaInScene.Handed.InScene; var isles = Islands.Instance; var inv = System.Globalization.CultureInfo.InvariantCulture; var up = UnityEngine.Vector3.up;
var plan = IslandPlan.Home(v.seed); var way = new UnityEngine.Vector3(plan.villageWay.x, 0f, plan.villageWay.y).normalized; var side = new UnityEngine.Vector3(way.z, 0f, -way.x);
var raft = UnityEngine.GameObject.Find("Log raft").GetComponent<Boat>(); float half = HullShape.HalfWidth(raft.design, 0f);
float Ground(UnityEngine.Vector3 p) => isles.HeightAt(new UnityEngine.Vector2(p.x, p.z));
float Depth(UnityEngine.Vector3 p) => sea.HeightAt(p) - Ground(p);
UnityEngine.Vector3 Along(float wanted) { var from = new UnityEngine.Vector3(plan.dockFrom.x, 0f, plan.dockFrom.y) + side * 16f; for (float t = -60f; t < 200f; t += 0.25f) { var p = from + way * t; if (Depth(p) >= wanted) return p; } return from; }`;
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`));
const gameSeconds = async (n) => { const t = Number(await ev('return GameClock.Time;')); await editor.until(`return GameClock.Time >= ${t + n}f;`, { seconds: n * 10 + 60, every: 100, what: `${n} s of play` }); };

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };
let filming = false;
const framesDir = filmTo ? path.resolve(filmTo, 'frames') : null;
const picture = async (name) => { if (filmTo) await editor.capture(path.join(path.resolve(filmTo), `${name}.png`)); };

const calm = 'SkyInScene.Handed.InScene.driveSea = false; var w = sea.weather; w.windStrength = 1f; w.gusts = 0f; w.swellHeight = 0f; sea.weather = w;';
const place = (at, facing) => `var at = ${at}; at.y = 0.2f; c.Place(at, UnityEngine.Quaternion.LookRotation(${facing}, up)); raft.Afloat.ShowTie(null, 0f);`;

async function jump(what, lay, toward, want) {
  await ev(`${lay} return 1;`);
  await gameSeconds(2.5);
  await ev(`var dir = ${toward}; var local = raft.transform.InverseTransformDirection(dir); local.y = 0f; s.Board(raft, raft.transform.TransformPoint(local.normalized * 3f)); var look = raft.transform.position + dir * 8f + up * 0.5f; s.TestLook(() => look); return 1;`);
  await gameSeconds(2);
  const before = await ev('return s.Aboard ? "aboard" : "not aboard";');
  const under = await ev(`var dir = ${toward}; var p = s.transform.position + dir * 2f; return Depth(p).ToString("0.00", inv);`);
  await ev('s.TestJump(); return 1;');
  let dived = false;
  for (let i = 0; i < 25; i++) {
    if (editor.yes(await ev('return s.Diving;'))) dived = true;
    await gameSeconds(0.12);
  }
  await gameSeconds(1.5);
  const end = (await ev('var p = s.transform.position; return (s.Aboard ? "aboard" : s.Swimming ? "swimming" : s.InAir ? "in the air" : "on its feet") + "|" + Depth(p).ToString("0.00", inv) + "|" + (p.y - Ground(p)).ToString("0.00", inv) + "|" + (v.DockHead.y - p.y).ToString("0.00", inv);')).split('|');
  await picture(what.replace(/[^a-z]+/gi, '-'));
  const r = { what, before, under: Number(under), dived, end: end[0], depth: Number(end[1]), overGround: Number(end[2]), belowDock: Number(end[3]) };
  console.log(`     ${what}: ${before}, ${r.under.toFixed(2)} m of water 2 m out; ${dived ? 'dived' : 'no dive'}; came down ${r.end} in ${r.depth.toFixed(2)} m of water, the feet ${r.overGround.toFixed(2)} m over the ground`);
  check(before === 'aboard' && want(r), `${what}: as meant`);
  return r;
}

try {
  if (filmTo) await take('hop.mjs');
  await editor.ready();
  await editor.stopPlay().catch(() => { });
  await editor.openScene();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && UnityEngine.Camera.main != null && Castaway.Instance != null && Village.Instance != null && Sailor.Mine != null' });
  await editor.evaluate('Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip;', { seconds: 120, what: 'the start ready' });
  await editor.evaluate('Castaway.Instance.SkipToVillage(); return 1;');
  await editor.until('return Islands.Instance.Ready && Sailor.Mine.Aboard;', { seconds: 120, what: 'aboard at the village' });
  await editor.command('console clear');
  await ev(`SkyInScene.Handed.InScene.SetHour(10f); ${calm} return 1;`);
  if (filmTo) {
    rmSync(framesDir, { recursive: true, force: true });
    mkdirSync(framesDir, { recursive: true });
    const dir = framesDir.replace(/\\/g, '/');
    await ev(`var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (fm != null) fm.show = false; var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.show = false;
System.Collections.IEnumerator Run() { UnityEngine.Time.captureFramerate = 15; int i = 0; while (UnityEngine.Time.captureFramerate == 15 && i < 12000) { yield return new UnityEngine.WaitForEndOfFrame(); var tex = UnityEngine.ScreenCapture.CaptureScreenshotAsTexture(); System.IO.File.WriteAllBytes("${dir}/f" + i.ToString("00000") + ".jpg", tex.EncodeToJPG(80)); UnityEngine.Object.Destroy(tex); i++; } }
fm.StartCoroutine(Run()); return 1;`);
    filming = true;
  }

  await jump('1 deep water', place('v.DockHead + way * 40f', 'side'), 'way', (r) => r.dived && r.end === 'swimming');
  await jump('2 at the dock', place('v.DockHead + way * (1.3f + half + 0.35f)', 'side'), '-way', (r) => !r.dived && r.end === 'on its feet' && Math.abs(r.belowDock) < 0.3);
  await jump('3 in the shallows', place('Along(0.8f)', 'way'), 'side', (r) => !r.dived && r.end === 'on its feet' && r.depth < 1.25 && r.overGround < 0.2);
  await jump('4 onto the beach', place('Along(0.35f)', 'way'), '-way', (r) => !r.dived && r.end === 'on its feet' && r.depth < 0.3);

  await ev(`${place('v.DockHead + way * 40f', 'side')} var w = sea.weather; w.swellHeight = 0.6f; w.swellLength = 30f; w.swellToward = new UnityEngine.Vector2(way.z, -way.x); w.windStrength = 4f; sea.weather = w; return 1;`);
  await gameSeconds(3);
  await ev('s.Board(raft, raft.transform.TransformPoint(UnityEngine.Vector3.up * 0.3f)); s.TestLook(() => raft.transform.position + raft.transform.right * 10f); return 1;');
  console.log(`     before the walk: ${await ev('return (s.Aboard ? "aboard " + s.boat.name : "not aboard");')}`);
  await gameSeconds(1);
  await ev('s.TestMove(new UnityEngine.Vector2(0f, 1f)); return 1;');
  let off = 0, n = 0, tilt = 0;
  for (let i = 0; i < 40; i++) {
    await gameSeconds(0.5);
    const [aboard, t] = (await ev('return (s.Aboard && s.boat == raft ? 1 : 0) + " " + UnityEngine.Vector3.Angle(raft.transform.up, up).ToString("0.0", inv);')).split(' ');
    n++;
    if (aboard !== '1') off++;
    tilt = Math.max(tilt, Number(t));
    if (i === 20) await picture('5-walking-at-the-edge-in-a-swell');
  }
  await ev('s.TestMove(UnityEngine.Vector2.zero); return 1;');
  check(off === 0, `walking hard at the raft's side for 20 s in a 0.6 m swell (the raft tipping to ${tilt.toFixed(0)} degrees): aboard at ${n - off} of ${n} looks`);

  const { ours } = await editor.gameErrors();
  check(ours.length === 0, `errors in the console: ${ours.length}${ours.length ? ` (${String(ours[0]).slice(0, 160)})` : ''}`);
} catch (e) {
  editor.fail(e);
  ok = false;
} finally {
  if (filming) await editor.evaluate('UnityEngine.Time.captureFramerate = 0; return 1;').catch(() => { });
  await editor.evaluate('if (SkyInScene.Handed.InScene != null) SkyInScene.Handed.InScene.driveSea = true; return 1;').catch(() => { });
  await editor.stopPlay().catch(() => { });
  await editor.autoTick(false).catch(() => { });
}
if (filmTo) {
  const n = readdirSync(framesDir).filter((f) => f.endsWith('.jpg')).length;
  const out = path.resolve(filmTo, 'hop-eyes.mp4');
  const made = spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', '30', '-i', `${framesDir}/f%05d.jpg`, '-vf', 'scale=640:-2', '-c:v', 'libx264', '-preset', 'slow', '-crf', '32', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', out], { stdio: 'inherit' });
  if (made.status === 0) rmSync(framesDir, { recursive: true, force: true });
  console.log(made.status === 0 ? `${out}: ${n} frames, twice as fast` : `ffmpeg failed; the frames are in ${framesDir}`);
}
console.log(ok ? 'hop: as meant' : 'hop: NOT as meant');
process.exit(ok ? 0 : 1);
