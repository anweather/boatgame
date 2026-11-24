#!/usr/bin/env node
// Flying (B243), in Play mode in the open Editor: from the village's dock head to the forest island with a gamepad made by the Input System (Start, down to "Fly" on the Debug page, south; the left stick ahead, the stick pressed to go fast, south held to rise), "Stop flying" over the island to drop onto it; then back toward the village with a keyboard made by the Input System (W, Shift, Space held to rise, C held to sink under the sea), "Stop flying" over the sea to drop in and swim. A line for each leg: how far, how long, the highest and lowest the feet went, where it came down. With --film <folder>: an MP4 from one's eyes (every third frame).
import { mkdirSync, rmSync, readdirSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/play/fly.mjs [--film <folder>]
    a line for each press and leg, then "fly: as meant" or "fly: NOT as meant"`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const filmTo = flag('--film', null);
const wait = (ms) => new Promise((r) => setTimeout(r, ms));

const pre = `var menu = UnityEngine.Object.FindFirstObjectByType<PauseMenu>(); var s = Sailor.Mine; var inv = System.Globalization.CultureInfo.InvariantCulture;
UnityEngine.InputSystem.Gamepad Pad() { foreach (var d in UnityEngine.InputSystem.InputSystem.devices) if (d.name.StartsWith("FlyPad")) return (UnityEngine.InputSystem.Gamepad)d; return null; }
UnityEngine.InputSystem.Keyboard Keys() { foreach (var d in UnityEngine.InputSystem.InputSystem.devices) if (d.name.StartsWith("FlyKeys")) return (UnityEngine.InputSystem.Keyboard)d; return null; }`;
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`));

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };
let filming = false;
const framesDir = filmTo ? path.resolve(filmTo, 'frames') : null;

const state = async () => {
  const [page, chosen, open] = (await ev('return menu.PageName + "|" + menu.ChosenLabel + "|" + (PauseMenu.Open ? 1 : 0);')).split('|');
  return { page, chosen, open: open === '1' };
};

const padState = (buttons) => `new UnityEngine.InputSystem.LowLevel.GamepadState()${buttons.map((b) => `.WithButton(UnityEngine.InputSystem.LowLevel.GamepadButton.${b})`).join('')}`;

async function pad(buttons = [], stick = null) {
  const st = stick ? `var st = ${padState(buttons)}; st.leftStick = new UnityEngine.Vector2(${stick[0]}f, ${stick[1]}f);` : `var st = ${padState(buttons)};`;
  await ev(`${st} UnityEngine.InputSystem.InputSystem.QueueStateEvent(Pad(), st); return 1;`);
}

async function press(button) {
  const from = Number(await ev(`UnityEngine.InputSystem.InputSystem.QueueStateEvent(Pad(), ${padState([button])}); return UnityEngine.Time.frameCount;`));
  while (Number(await ev('return UnityEngine.Time.frameCount;')) < from + 2) await wait(15);
  await pad();
  await editor.frames(2);
  await wait(250);
}

async function keys(list) {
  const held = list.map((k) => `UnityEngine.InputSystem.Key.${k}`).join(', ');
  await ev(`UnityEngine.InputSystem.InputSystem.QueueStateEvent(Keys(), new UnityEngine.InputSystem.LowLevel.KeyboardState(${held})); return 1;`);
}

async function downTo(label, most = 40) {
  for (let i = 0; i < most; i++) {
    const s = await state();
    if (s.chosen.startsWith(label)) return s;
    await press('DpadDown');
  }
  return state();
}

async function debugRow(label) {
  await press('Start');
  await downTo('Debug');
  await press('South');
  const s = await downTo(label);
  check(s.chosen === label, `the Debug page: d-pad down to "${s.chosen}"`);
  await press('South');
  return state();
}

const where = async () => (await ev('var p = s.transform.position; return string.Format(inv, "{0:0.00} {1:0.00} {2:0.00} {3} {4} {5} {6:0.00}", p.x, p.y, p.z, s.Flying ? 1 : 0, s.Swimming ? 1 : 0, s.InAir ? 1 : 0, Sea.Instance.HeightAt(p));')).split(' ').map(Number);

async function leg(name, to, hold, near, most) {
  const start = await where();
  const t0 = Date.now();
  let low = start[1], high = start[1], p = start;
  while ((Date.now() - t0) / 1000 < most) {
    p = await where();
    low = Math.min(low, p[1]);
    high = Math.max(high, p[1]);
    const left = Math.hypot(to[0] - p[0], to[1] - p[2]);
    if (left < near) break;
    await hold(p, left);
    await wait(100);
  }
  const went = Math.hypot(p[0] - start[0], p[2] - start[2]);
  const secs = (Date.now() - t0) / 1000;
  console.log(`     ${name}: ${went.toFixed(0)} m in ${secs.toFixed(0)} s, the feet from ${low.toFixed(1)} to ${high.toFixed(1)} m, ${Math.hypot(to[0] - p[0], to[1] - p[2]).toFixed(0)} m short of the mark`);
  return { went, low, high, p };
}

async function landed(most = 30) {
  const t0 = Date.now();
  let p = await where();
  while ((Date.now() - t0) / 1000 < most) {
    p = await where();
    if (!p[3] && (!p[5] || p[4])) break;
    await wait(200);
  }
  await wait(1500);
  return where();
}

try {
  await take('fly.mjs');
  await editor.ready();
  await editor.stopPlay().catch(() => { });
  await editor.openScene();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Sky.Instance != null && UnityEngine.Camera.main != null && Sailor.Mine != null && Village.Instance != null && Islands.Instance != null && Islands.Instance.Ready' });
  await editor.command('console clear');
  const [vx, vz, fx, fz] = (await ev(`var v = Village.Instance; var f = IslandPlan.Forest(v.seed).tall.landing; var d = v.DockHead; var face = UnityEngine.Mathf.Atan2(f.x - d.x, f.y - d.z) * UnityEngine.Mathf.Rad2Deg;
Sky.Instance.SetHour(10f); var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.show = false; var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (fm != null) fm.show = false;
s.Strand(new UnityEngine.Vector3(d.x, d.y + 1.2f, d.z), face);
var p = UnityEngine.InputSystem.InputSystem.AddDevice<UnityEngine.InputSystem.Gamepad>("FlyPad"); p.MakeCurrent(); var k = UnityEngine.InputSystem.InputSystem.AddDevice<UnityEngine.InputSystem.Keyboard>("FlyKeys"); k.MakeCurrent();
return string.Format(inv, "{0:0.0} {1:0.0} {2:0.0} {3:0.0}", d.x, d.z, f.x, f.y);`)).split(' ').map(Number);
  console.log(`     the village's dock head at (${vx}, ${vz}), the forest island's landing at (${fx}, ${fz}), ${Math.hypot(fx - vx, fz - vz).toFixed(0)} m apart`);
  await wait(1500);
  if (filmTo) {
    rmSync(framesDir, { recursive: true, force: true });
    mkdirSync(framesDir, { recursive: true });
    const dir = framesDir.replace(/\\/g, '/');
    await ev(`new UnityEngine.GameObject("FlyFilm");
System.Collections.IEnumerator Run() { int i = 0; while (UnityEngine.GameObject.Find("FlyFilm") != null && i < 6000) { yield return new UnityEngine.WaitForEndOfFrame(); if (UnityEngine.Time.frameCount % 3 != 0) continue; var tex = UnityEngine.ScreenCapture.CaptureScreenshotAsTexture(); System.IO.File.WriteAllBytes("${dir}/f" + i.ToString("00000") + ".jpg", tex.EncodeToJPG(75)); UnityEngine.Object.Destroy(tex); i++; } }
UnityEngine.Object.FindFirstObjectByType<FrameMeter>().StartCoroutine(Run()); return 1;`);
    filming = true;
  }

  let st = await debugRow('Fly');
  let p = await where();
  check(!st.open && p[3] === 1, `south on "Fly": the menu shut, flying ${p[3] === 1}`);
  await pad(['South']);
  await wait(2500);
  await pad(['South', 'LeftStick'], [0, 1]);
  await editor.frames(3);
  await pad(['South'], [0, 1]);
  const pads = await leg('the gamepad, to the forest island', [fx, fz], async (q) => pad(q[1] < 30 ? ['South'] : [], [0, 1]), 25, 150);
  await pad();
  check(pads.went > 0.8 * Math.hypot(fx - vx, fz - vz) && pads.high > 20, `the gamepad flew ${pads.went.toFixed(0)} m and rose to ${pads.high.toFixed(1)} m`);
  st = await debugRow('Stop flying');
  p = await landed();
  const ground = Number(await ev('return Islands.Instance != null ? 1 : 0;'));
  check(!st.open && p[3] === 0 && p[4] === 0 && p[1] > p[6], `south on "Stop flying" over the island: down on its feet at (${p[0].toFixed(0)}, ${p[1].toFixed(1)}, ${p[2].toFixed(0)}), ${Math.hypot(fx - p[0], fz - p[2]).toFixed(0)} m from the landing, the sea at ${p[6].toFixed(1)} (${ground ? 'the islands up' : 'no islands'})`);
  if (filmTo) await editor.capture(path.join(path.resolve(filmTo), '1-down-on-the-forest-island.png'));

  await ev(`var v = Village.Instance; var d = v.DockHead; var face = UnityEngine.Mathf.Atan2(d.x - s.transform.position.x, d.z - s.transform.position.z) * UnityEngine.Mathf.Rad2Deg; s.Strand(s.transform.position + UnityEngine.Vector3.up * 0.05f, face); return 1;`);
  st = await debugRow('Fly');
  p = await where();
  check(p[3] === 1, `south on "Fly" again: flying ${p[3] === 1}`);
  await keys(['Space']);
  await wait(2000);
  const back = Math.hypot(vx - p[0], vz - p[2]);
  const kb = await leg('the keyboard, back toward the village', [vx, vz], async (q) => keys(q[1] < 25 ? ['W', 'LeftShift', 'Space'] : ['W', 'LeftShift']), 300, 150);
  await keys([]);
  check(kb.went > 0.7 * back, `the keyboard flew ${kb.went.toFixed(0)} m of ${back.toFixed(0)}`);
  await keys(['C']);
  const t0 = Date.now();
  while ((Date.now() - t0) / 1000 < 20) {
    p = await where();
    if (p[1] < p[6] - 4) break;
    await wait(100);
  }
  await keys([]);
  check(p[1] < p[6] - 4 && p[3] === 1, `C held: sank through the sea to ${p[1].toFixed(1)} m, the sea at ${p[6].toFixed(1)}, still flying (nothing in the way)`);
  await keys(['Space']);
  const t1 = Date.now();
  while ((Date.now() - t1) / 1000 < 20) {
    p = await where();
    if (p[1] > p[6] + 8) break;
    await wait(100);
  }
  await keys([]);
  st = await debugRow('Stop flying');
  p = await landed();
  check(p[3] === 0 && p[4] === 1, `south on "Stop flying" over the sea: dropped in and swimming ${p[4] === 1} at (${p[0].toFixed(0)}, ${p[1].toFixed(1)}, ${p[2].toFixed(0)}), the sea at ${p[6].toFixed(1)}`);
  if (filmTo) await editor.capture(path.join(path.resolve(filmTo), '2-swimming-off-the-village.png'));
  const { ours } = await editor.gameErrors();
  check(ours.length === 0, `errors in the console: ${ours.length}${ours.length ? ` (${String(ours[0]).slice(0, 160)})` : ''}`);
} catch (e) {
  editor.fail(e);
  ok = false;
} finally {
  if (filming) await editor.evaluate('var f = UnityEngine.GameObject.Find("FlyFilm"); if (f != null) UnityEngine.Object.Destroy(f); return 1;').catch(() => { });
  await editor.evaluate(`${pre} var p = Pad(); if (p != null) UnityEngine.InputSystem.InputSystem.RemoveDevice(p); var k = Keys(); if (k != null) UnityEngine.InputSystem.InputSystem.RemoveDevice(k); return 1;`).catch(() => { });
  await editor.stopPlay().catch(() => { });
  await editor.autoTick(false).catch(() => { });
}
if (filmTo) {
  const n = readdirSync(framesDir).filter((f) => f.endsWith('.jpg')).length;
  const out = path.resolve(filmTo, 'flying-village-to-forest.mp4');
  const made = spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', '20', '-i', `${framesDir}/f%05d.jpg`, '-vf', 'scale=480:-2', '-c:v', 'libx264', '-preset', 'slow', '-crf', '32', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', out], { stdio: 'inherit' });
  if (made.status === 0) rmSync(framesDir, { recursive: true, force: true });
  console.log(made.status === 0 ? `${out}: ${n} frames` : `ffmpeg failed; the frames are in ${framesDir}`);
}
console.log(ok ? 'fly: as meant' : 'fly: NOT as meant');
process.exit(ok ? 0 : 1);
