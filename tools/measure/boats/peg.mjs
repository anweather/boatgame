#!/usr/bin/env node
// The autopilot peg by the tiller (B253), checked in play: Play mode in the open Editor, the raft in the open sea in a fresh wind (level 2 by hand) under full sail. The player takes the peg (the tiller lashed: the raft holds the heading it had), then walks the deck fore and aft for five minutes of play while the heading is read every two seconds: how far off it drifted, at most and on the average. Then the tiller is taken (the peg lets go), the peg worked again and the raft laid 150 m off the village heading for the shore (the peg lets go within 100 m of land). With --film <folder>: an MP4 from one's own eyes through the five minutes (a frame every two seconds of play, a time-lapse) and a still at its start and end.
import { mkdirSync, rmSync, readdirSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/boats/peg.mjs [--minutes 5] [--film <folder>]
    the heading's drift, the peg let go by the tiller and by land, then "peg: as meant" or "peg: NOT as meant"`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const filmTo = flag('--film', null);
const minutes = Number(flag('--minutes', '5'));

const pre = `var s = Sailor.Mine; var c = Castaway.Instance; var v = Village.Instance; var sea = SeaInScene.Handed.InScene; var inv = System.Globalization.CultureInfo.InvariantCulture; var up = UnityEngine.Vector3.up;
var raft = UnityEngine.GameObject.Find("Log raft").GetComponent<Boat>();`;
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`));
const gameSeconds = async (n) => { const t = Number(await ev('return GameClock.Time;')); await editor.until(`return GameClock.Time >= ${t + n}f;`, { seconds: n * 10 + 60, every: 200, what: `${n} s of play` }); };

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };
let filming = false;
const framesDir = filmTo ? path.resolve(filmTo, 'frames') : null;
const picture = async (name) => { if (filmTo) await editor.capture(path.join(path.resolve(filmTo), `${name}.png`)); };
const pegged = async () => (await ev('return raft.Helm.Pegged + "|" + raft.Helm.PegHeading.ToString("0.0", inv) + "|" + PegPlan.Heading(raft.transform.forward).ToString("0.0", inv) + "|" + raft.Helm.PegLetGo;')).split('|');
const workPeg = async () => { await ev('s.TestGrab(1, Grip.Peg); return 1;'); await gameSeconds(0.5); await ev('s.TestLetGo(); return 1;'); await gameSeconds(0.5); };

try {
  if (filmTo) await take('peg.mjs');
  await editor.ready();
  await editor.stopPlay().catch(() => { });
  await editor.openScene();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && UnityEngine.Camera.main != null && Castaway.Instance != null && Village.Instance != null && Sailor.Mine != null' });
  await editor.evaluate('Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip;', { seconds: 120, what: 'the start ready' });
  await editor.evaluate('Castaway.Instance.SkipToOpenSea(); return 1;');
  await editor.until('return Islands.Instance.Ready && Sailor.Mine.Aboard;', { seconds: 120, what: 'aboard in the open sea' });
  await editor.command('console clear');
  await ev('SkyInScene.Handed.InScene.SetHour(10f); SkyInScene.Handed.InScene.driveSea = false; var w = sea.weather; w.windStrength = 2f; sea.weather = w; raft.Sail.set = 1f; return 1;');
  await gameSeconds(20);
  const toWind = await ev('var wd = sea.weather.Wind; var from = -new UnityEngine.Vector3(wd.x, 0f, wd.z).normalized; return UnityEngine.Vector3.Angle(from, raft.transform.forward).ToString("0", inv);');
  if (filmTo) {
    rmSync(framesDir, { recursive: true, force: true });
    mkdirSync(framesDir, { recursive: true });
    const dir = framesDir.replace(/\\/g, '/');
    await ev(`var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (fm != null) fm.show = false; var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.show = false;
System.Collections.IEnumerator Run() { UnityEngine.Time.captureFramerate = 15; int i = 0, k = 0; while (UnityEngine.Time.captureFramerate == 15 && i < 12000) { yield return new UnityEngine.WaitForEndOfFrame(); if (k++ % 30 != 0) continue; var tex = UnityEngine.ScreenCapture.CaptureScreenshotAsTexture(); System.IO.File.WriteAllBytes("${dir}/f" + i.ToString("00000") + ".jpg", tex.EncodeToJPG(80)); UnityEngine.Object.Destroy(tex); i++; } }
fm.StartCoroutine(Run()); return 1;`);
    filming = true;
  }

  await workPeg();
  const [on, heading] = await pegged();
  check(on === 'True', `the peg taken: the tiller lashed at ${heading} degrees, ${toWind} degrees off the wind`);
  await picture('1-the-peg-taken');
  let worst = 0, sum = 0, n = 0, letGo = '';
  for (let t = 0; t < minutes * 60; t += 2) {
    if (t % 20 === 0) await ev(`s.TestLook(() => raft.transform.position + raft.transform.forward * ${t % 40 === 0 ? 30 : -30}f + up * 1.5f); s.TestMove(new UnityEngine.Vector2(0f, 1f)); return 1;`);
    await gameSeconds(2);
    const [still, held, now, why] = await pegged();
    if (still !== 'True') { letGo = why; break; }
    const off = Math.abs(((Number(now) - Number(held) + 540) % 360) - 180);
    worst = Math.max(worst, off);
    sum += off;
    n++;
  }
  await ev('s.TestMove(UnityEngine.Vector2.zero); return 1;');
  const aboard = await ev('return s.Aboard && s.boat == raft ? "aboard" : "not aboard";');
  await picture('2-five-minutes-on');
  check(!letGo && n >= minutes * 30 - 1, `held ${(n * 2 / 60).toFixed(1)} min while the player walked the deck (${aboard}): off its heading at most ${worst.toFixed(1)} degrees, ${(n ? sum / n : 0).toFixed(1)} on the average${letGo ? `; it let go: ${letGo}` : ''}`);
  check(worst < 15, 'within 15 degrees all the way');

  await ev('s.TestGrab(0, Grip.Tiller); return 1;');
  await gameSeconds(1);
  const [afterTiller, , , why1] = await pegged();
  check(afterTiller === 'False', `the tiller taken: the peg ${afterTiller === 'False' ? `let go (${why1})` : 'still lashed'}`);
  await ev('s.TestLetGo(); return 1;');
  await gameSeconds(0.5);
  await workPeg();
  const [again] = await pegged();
  check(again === 'True', 'the peg taken again: lashed');
  await workPeg();
  const [third, , , why2] = await pegged();
  check(third === 'False', `the peg taken once more: ${third === 'False' ? `let go (${why2})` : 'still lashed'}`);

  await ev('var plan = IslandPlan.Home(v.seed); var way = new UnityEngine.Vector3(plan.villageWay.x, 0f, plan.villageWay.y).normalized; var at = v.DockHead + way * 60f; at.y = 0.2f; c.Place(at, UnityEngine.Quaternion.LookRotation(-way, up)); raft.Afloat.ShowTie(null, 0f); return 1;');
  await gameSeconds(3);
  await ev('s.Board(raft); return 1;');
  await gameSeconds(1);
  await workPeg();
  const [nearOn, , , nearWhy] = await pegged();
  let landGo = nearOn === 'True' ? '' : nearWhy, far = '';
  for (let i = 0; i < 90 && !landGo; i++) {
    await gameSeconds(1);
    const [still, , , why] = await pegged();
    if (still !== 'True') landGo = why;
  }
  far = await ev('var p = raft.transform.position; float near = 1000f; var isles = Islands.Instance; for (int k = 0; k < 64; k++) { float a = k * UnityEngine.Mathf.PI * 2f / 64f; for (float r = 0f; r < 300f; r += 2f) { var q = new UnityEngine.Vector2(p.x + UnityEngine.Mathf.Sin(a) * r, p.z + UnityEngine.Mathf.Cos(a) * r); if (isles.HeightAt(q) > sea.level) { near = UnityEngine.Mathf.Min(near, r); break; } } } return near.ToString("0", inv);');
  check(landGo === 'land within 100 m' && Number(far) <= 100, `laid 60 m off the dock head heading in and pegged: ${landGo ? `it let go (${landGo}), the nearest land ${far} m off` : 'it never let go'}`);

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
  const out = path.resolve(filmTo, 'peg-eyes.mp4');
  const made = spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', '10', '-i', `${framesDir}/f%05d.jpg`, '-vf', 'scale=640:-2', '-c:v', 'libx264', '-preset', 'slow', '-crf', '32', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', out], { stdio: 'inherit' });
  if (made.status === 0) rmSync(framesDir, { recursive: true, force: true });
  console.log(made.status === 0 ? `${out}: ${n} frames, a frame every two seconds of play` : `ffmpeg failed; the frames are in ${framesDir}`);
}
console.log(ok ? 'peg: as meant' : 'peg: NOT as meant');
process.exit(ok ? 0 : 1);
