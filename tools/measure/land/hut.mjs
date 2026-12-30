#!/usr/bin/env node
// Into a hut, checked in play (B234): Play mode in the open Editor at an hour, the player set down 5 m out from a hut's doorway and walked in by script (looking at the hut's middle, the walk key held), looking round, sitting and lying by the hearth, standing and walking out again; prints whether the walls hold (walking at the wall from inside goes nowhere), how far in it got and how long it took, the floor under the feet, the head's clearance under the lintel, the wind and rain dulled inside (SeaSound.Sheltered, the gain and the cutoff), each rest pose, and "hut: as meant" or "hut: NOT as meant". --film <folder>: a picture every few frames along the way and an MP4 of them (ffmpeg), with a second player's figure standing inside.
import { existsSync, mkdirSync, readdirSync, rmSync, statSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/land/hut.mjs [--hour 10] [--hut 2] [--film <folder>] [--verbose]`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const hour = Number(flag('--hour', 10));
const which = Number(flag('--hut', 2));
const film = flag('--film', null);
const verbose = args.includes('--verbose');
const wait = (ms) => new Promise((r) => setTimeout(r, ms));

const pre = `var s = Sailor.Mine; var v = Village.Instance; var h = v.Huts[${which}]; var cam = UnityEngine.Camera.main.transform; var inv = System.Globalization.CultureInfo.InvariantCulture; var up = UnityEngine.Vector3.up;
UnityEngine.Vector3 Out() { var d = h.Door - h.middle; d.y = 0f; return d.normalized; }`;
const ev = async (code) => {
  const said = editor.text(await editor.evaluate(`${pre} ${code}`));
  if (verbose) console.log(`    ${code.slice(0, 110).replace(/\s+/g, ' ')} => ${said}`);
  return said;
};

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };
let shot = 0;
const frames = film ? path.resolve(film, 'frames') : null;
async function picture() {
  if (!film) return;
  const file = path.join(frames, `${String(shot++).padStart(4, '0')}.png`);
  await editor.capture(file);
  for (let n = 0; n < 50 && !(existsSync(file) && statSync(file).size > 0); n++) await editor.tryEvaluate('return 1;');
}
async function walk(seconds, until) {
  const end = Date.now() + seconds * 1000;
  let said = '';
  while (Date.now() < end) {
    await picture();
    said = await ev(until);
    if (said.startsWith('yes')) return said;
    if (!film) await wait(150);
  }
  return said;
}
const state = async () => ev('var f = s.transform.position; var e = cam.position; return string.Format(inv, "{0} {1:0.00} {2:0.00} {3:0.00} {4} {5:0.00} {6:0.000} {7:0}", s.Pose, (new UnityEngine.Vector2(f.x - h.middle.x, f.z - h.middle.z)).magnitude, f.y - h.middle.y, e.y - f.y, v.Indoors(e), NewSounds.Ears ? EarsHeard.Now.inside : SeaSound.Sheltered, NewSounds.Ears ? EarsHeard.Now.throughWalls : Muffle.Gain(SeaSound.Sheltered), NewSounds.Ears ? EarsHeard.Now.throughWallsHz : Muffle.Cutoff(SeaSound.Sheltered));');

try {
  if (film) { rmSync(frames, { recursive: true, force: true }); mkdirSync(frames, { recursive: true }); }
  if (film) await take('hut.mjs');
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Village.Instance != null && Village.Instance.Huts.Count > 0 && Islands.Instance.Ready' });
  await ev(`SkyInScene.Handed.InScene.SetHour(${hour}f); var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false; return 1;`);
  const size = await ev('return string.Format(inv, "{0:0.00} across, wall {1:0.00}, eaves {2:0.00}, peak {3:0.00}, doorway {4:0.00} high", h.Across, h.wall, h.eaves, h.peak, HutPlan.DoorHigh);');
  console.log(`hut ${which}: ${size}`);
  const radius = Number(await ev('return h.r.ToString(inv);'));
  if (film) await ev(`var b = RobotBody.Make("Second player", false, 3); if (b == null) return 0; var at = h.middle + UnityEngine.Quaternion.Euler(0f, h.doorTo + 140f, 0f) * UnityEngine.Vector3.forward * (h.r * 0.5f); at.y = h.middle.y + HutPlan.FloorUp; var d = h.middle - at; float yaw = UnityEngine.Mathf.Atan2(d.x, d.z) * UnityEngine.Mathf.Rad2Deg; b.Pose(at + up * 1.62f, yaw, 0f, 0f, false, 0f, null, null); return 1;`);

  await ev('var at = h.Door + Out() * 5f; at.y = IslandPlan.Home(Islands.Instance.seed).Height(new UnityEngine.Vector2(at.x, at.z)) + 0.05f; var d = -Out(); s.Strand(at, UnityEngine.Mathf.Atan2(d.x, d.z) * UnityEngine.Mathf.Rad2Deg); s.TestMove(UnityEngine.Vector2.zero); return 1;');
  await editor.frames(30);
  const began = Number(await ev('return GameClock.Time.ToString(inv);'));
  await ev('var target = h.middle + up * 1.5f; s.TestLook(() => target); s.TestMove(new UnityEngine.Vector2(0f, 1f)); return 1;');
  const inAt = await walk(40, `var f = s.transform.position; var e = cam.position; float flat = (new UnityEngine.Vector2(f.x - h.Door.x, f.z - h.Door.z)).magnitude; return (new UnityEngine.Vector2(f.x - h.middle.x, f.z - h.middle.z)).magnitude < 1.2f ? "yes " + GameClock.Time.ToString(inv) : "no " + string.Format(inv, "{0:0.00} {1:0.00}", flat, e.y - (h.middle.y + HutPlan.DoorHigh));`);
  await ev('s.TestMove(UnityEngine.Vector2.zero); return 1;');
  const walkedIn = inAt.startsWith('yes');
  const tookIn = walkedIn ? Number(inAt.split(' ')[1]) - began : NaN;
  let st = (await state()).split(' ');
  check(walkedIn && st[4] === 'True', `walked in from 5 m out: ${walkedIn ? `${tookIn.toFixed(1)} s` : 'did not get in'}; ${st[1]} m from the middle, the feet ${st[2]} m over the clearing (the floor ${0.1}), indoors ${st[4]}`);
  const head = await ev('return (h.middle.y + HutPlan.DoorHigh - (h.middle.y + HutPlan.FloorUp) - (cam.position.y - s.transform.position.y)).ToString("0.00", inv);');
  console.log(`     the eyes ${st[3]} m over the feet; the lintel ${head} m over the eyes at the threshold`);
  const ears = (await ev('return NewSounds.Ears;')) === 'True';
  check(Number(st[5]) > 0.9 && Number(st[6]) < 0.9, `inside, the wind and rain dulled${ears ? ' as the new ears have it' : ''}: sheltered ${st[5]}, gain ${st[6]} (${(20 * Math.log10(Number(st[6]))).toFixed(1)} dB), cut above ${st[7]} Hz`);

  for (const yaw of [0, 90, 180, 270]) {
    await ev(`var target = h.middle + UnityEngine.Quaternion.Euler(0f, h.doorTo + ${yaw}f, 0f) * UnityEngine.Vector3.forward * 3f + up * 1.9f; s.TestLook(() => target); return 1;`);
    await editor.frames(20);
    await picture();
    await picture();
  }
  await ev('var target = h.middle + up * 0.3f; s.TestLook(() => target); return 1;');
  await ev('s.TestRest(); return 1;');
  await wait(1200);
  for (let i = 0; i < 4; i++) await picture();
  const sat = (await state()).split(' ');
  await ev('s.TestRest(); return 1;');
  await wait(1200);
  for (let i = 0; i < 4; i++) await picture();
  const lay = (await state()).split(' ');
  check(sat[0] !== 'Up' && lay[0] !== 'Up' && sat[4] === 'True' && lay[4] === 'True', `rests inside: ${sat[0]} (the eyes ${sat[3]} m up), then ${lay[0]} (${lay[3]} m), still indoors`);
  await ev('s.TestJump(); return 1;');
  await wait(1200);

  await ev('var target = h.middle - Out() * 10f + up * 1.5f; s.TestLook(() => target); s.TestMove(new UnityEngine.Vector2(0f, 1f)); return 1;');
  await walk(6, 'return "no";');
  await ev('s.TestMove(UnityEngine.Vector2.zero); return 1;');
  st = (await state()).split(' ');
  check(Number(st[1]) < radius && st[4] === 'True', `walking at the back wall for 6 s: still inside, ${st[1]} m from the middle`);

  await ev('var target = h.Door + Out() * 8f + up * 1.5f; s.TestLook(() => target); s.TestMove(new UnityEngine.Vector2(0f, 1f)); return 1;');
  const outAt = await walk(40, 'var f = s.transform.position; return (new UnityEngine.Vector2(f.x - h.Door.x, f.z - h.Door.z)).magnitude > 3f && !v.Indoors(cam.position) ? "yes" : "no";');
  await ev('s.TestMove(UnityEngine.Vector2.zero); return 1;');
  for (let i = 0; i < 6; i++) await picture();
  st = (await state()).split(' ');
  check(outAt.startsWith('yes'), `walked out again: ${st[1]} m from the middle, indoors ${st[4]}, sheltered ${st[5]}`);

  await editor.stopPlay();
  if (film) {
    const n = readdirSync(frames).length;
    const mp4 = path.resolve(film, `hut-${hour}h.mp4`);
    const made = spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', '6', '-i', path.join(frames, '%04d.png'), '-vf', 'scale=960:-2', '-c:v', 'libx264', '-crf', '28', '-pix_fmt', 'yuv420p', mp4], { stdio: 'inherit' });
    console.log(made.status === 0 ? `${mp4} (${n} frames)` : 'ffmpeg failed');
  }
  console.log(ok ? 'hut: as meant' : 'hut: NOT as meant');
  process.exit(ok ? 0 : 1);
} catch (e) { editor.fail(e); }

