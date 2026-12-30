#!/usr/bin/env node
// The dock's bell and its berth (B255), checked in play: Play mode in the open Editor, begun aboard off the village. The player is put on the dock's head by the bell, looks at it (the ring shows on it) and closes a hand: a raft comes to the berth and ties up; struck again while it lies there, the bell sounds flat and nothing comes. The player boards it, casts it off and it is laid 40 m out (taken away); struck again, a second raft comes. After each: what lies at the berth, tied to which post, whose, how often the bell rang and sounded flat. With --film <folder>: an MP4 from one's own eyes (15 frames a second) and stills.
import { mkdirSync, rmSync, readdirSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/boats/bell.mjs [--film <folder>]
    a line for each step and check, then "bell: as meant" or "bell: NOT as meant"`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const filmTo = flag('--film', null);

const pre = `var s = Sailor.Mine; var o = OwnRafts.Instance; var bell = DockBell.Instance; var v = Village.Instance; var inv = System.Globalization.CultureInfo.InvariantCulture; var up = UnityEngine.Vector3.up;
var plan = IslandPlan.Home(v.seed); var way = new UnityEngine.Vector3(plan.villageWay.x, 0f, plan.villageWay.y).normalized;`;
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`));
const gameSeconds = async (n) => { const t = Number(await ev('return GameClock.Time;')); await editor.until(`return GameClock.Time >= ${t + n}f;`, { seconds: n * 10 + 60, every: 100, what: `${n} s of play` }); };

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };
let filming = false;
const framesDir = filmTo ? path.resolve(filmTo, 'frames') : null;
const picture = async (name) => { if (filmTo) await editor.capture(path.join(path.resolve(filmTo), `${name}.png`)); };

const berth = () => ev('var b = o.AtBerth(); if (b == null) return "none"; int i = o.IndexOf(b); return string.Format(inv, "{0} at ({1:0.0}, {2:0.0}) tied to post {3}, owner {4}, rung {5} flat {6}", b.name, b.transform.position.x, b.transform.position.z, b.Afloat.TiedTo != null ? b.Afloat.TiedTo.Index : -1, i >= 0 ? (o.Book.OwnerOf(i) ?? "none") : "-", bell.Rung, bell.Flat);');
const counts = async () => (await ev('return bell.Rung + " " + bell.Flat;')).split(' ').map(Number);

async function strike() {
  await ev('var feet = bell.Bell - way * 1.0f; feet.y = 1.1f; s.Strand(feet, UnityEngine.Quaternion.LookRotation(way).eulerAngles.y); s.TestLook(() => bell.Bell); return 1;');
  await gameSeconds(1.5);
  const ring = await ev('return s.LooseAt.HasValue ? (s.LooseAt.Value - bell.Bell).magnitude.ToString("0.00", inv) : "none";');
  await ev('s.TestHands(false, true); return 1;');
  await gameSeconds(0.4);
  await ev('s.TestHands(false, false); return 1;');
  await gameSeconds(2.5);
  return ring;
}

try {
  if (filmTo) await take('bell.mjs');
  await editor.ready();
  await editor.stopPlay().catch(() => { });
  await editor.openScene();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && UnityEngine.Camera.main != null && Sailor.Mine != null && OwnRafts.Instance != null && DockBell.Instance != null && Village.Instance != null' });
  await editor.command('console clear');
  await ev('SkyInScene.Handed.InScene.SetHour(10f); return 1;');
  check(await berth() === 'none', `at the start nothing lies at the berth (${await berth()}); spares stowed: ${await ev('int n = 0; foreach (var r in o.rafts) if (r.Stowed) n++; return n + " of " + o.rafts.Length;')}`);
  if (filmTo) {
    rmSync(framesDir, { recursive: true, force: true });
    mkdirSync(framesDir, { recursive: true });
    const dir = framesDir.replace(/\\/g, '/');
    await ev(`var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (fm != null) fm.show = false; var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.show = false;
System.Collections.IEnumerator Run() { UnityEngine.Time.captureFramerate = 15; int i = 0; while (UnityEngine.Time.captureFramerate == 15 && i < 12000) { yield return new UnityEngine.WaitForEndOfFrame(); var tex = UnityEngine.ScreenCapture.CaptureScreenshotAsTexture(); System.IO.File.WriteAllBytes("${dir}/f" + i.ToString("00000") + ".jpg", tex.EncodeToJPG(80)); UnityEngine.Object.Destroy(tex); i++; } }
fm.StartCoroutine(Run()); return 1;`);
    filming = true;
  }

  let ring = await strike();
  let at = await berth();
  let [rung, flat] = await counts();
  check(ring !== 'none' && at !== 'none' && rung === 1, `looking at the bell the ring shows on it (${ring} m off); a hand closed: rung ${rung}, a raft at the berth: ${at}`);
  await ev('s.TestLook(() => o.AtBerth() != null ? o.AtBerth().transform.position : (UnityEngine.Vector3?)null); return 1;');
  await gameSeconds(1);
  await picture('1-a-raft-at-the-berth');
  const first = at.split(' ')[0] + ' ' + at.split(' ')[1] + ' ' + at.split(' ')[2];
  await strike();
  [rung, flat] = await counts();
  check(flat === 1 && rung === 1 && (await berth()).startsWith(first), `struck again while it lies there: flat ${flat}, rung still ${rung}, the same raft at the berth`);

  await ev('var b = o.AtBerth(); s.TestLook(() => null); s.Board(b); return 1;');
  await gameSeconds(1.5);
  await ev('var b = s.boat; b.Afloat.MakeFast(null, 0f); return 1;');
  await gameSeconds(1.5);
  const whose = await ev('var b = s.boat; return b.name + " owner " + (o.Book.OwnerOf(o.IndexOf(b)) ?? "none");');
  check(/owner (?!none)/.test(whose), `boarded and cast off: ${whose}`);
  await ev('var b = s.boat; b.Afloat.LayAt(v.DockHead + way * 40f + new UnityEngine.Vector3(way.z, 0f, -way.x) * 15f, b.transform.rotation); return 1;');
  await gameSeconds(2);
  at = await berth();
  check(at === 'none', `taken 40 m out: the berth empty (${at})`);
  ring = await strike();
  at = await berth();
  [rung, flat] = await counts();
  check(at !== 'none' && !at.startsWith(first) && rung === 2, `struck again, the berth empty: rung ${rung}, a second raft at the berth: ${at}`);
  await ev('s.TestLook(() => o.AtBerth() != null ? o.AtBerth().transform.position : (UnityEngine.Vector3?)null); return 1;');
  await gameSeconds(1.5);
  await picture('2-a-second-raft-at-the-berth');
  const { ours } = await editor.gameErrors();
  check(ours.length === 0, `errors in the console: ${ours.length}${ours.length ? ` (${String(ours[0]).slice(0, 160)})` : ''}`);
} catch (e) {
  editor.fail(e);
  ok = false;
} finally {
  if (filming) await editor.evaluate('UnityEngine.Time.captureFramerate = 0; return 1;').catch(() => { });
  await editor.stopPlay().catch(() => { });
  await editor.autoTick(false).catch(() => { });
}
if (filmTo) {
  const n = readdirSync(framesDir).filter((f) => f.endsWith('.jpg')).length;
  const out = path.resolve(filmTo, 'bell-eyes.mp4');
  const made = spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', '30', '-i', `${framesDir}/f%05d.jpg`, '-vf', 'scale=640:-2', '-c:v', 'libx264', '-preset', 'slow', '-crf', '32', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', out], { stdio: 'inherit' });
  if (made.status === 0) rmSync(framesDir, { recursive: true, force: true });
  console.log(made.status === 0 ? `${out}: ${n} frames, twice as fast` : `ffmpeg failed; the frames are in ${framesDir}`);
}
console.log(ok ? 'bell: as meant' : 'bell: NOT as meant');
process.exit(ok ? 0 : 1);
