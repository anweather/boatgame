#!/usr/bin/env node
// Flying (B243, B317), in Play mode in the open Editor: from the village's dock head to the forest island with a gamepad made by the Input System (both sticks clicked together to fly, B317; the left stick ahead, the stick pressed to go fast, south held to rise), "Stop flying" over the island to drop onto it (the flight ends within 25 m of a mark 40 m inland of the landing, Inland: aimed at the landing, on the shore's edge, it ended in the shallows, C174); flying turned on from its beach with both sticks and how far that moved you (0), and off again; then back toward the village with a keyboard made by the Input System (W, Shift, Space held to rise, C held to sink under the sea), "Stop flying" over the sea to drop in and swim; then flying again from the swim with the gamepad, the look level and sunk to within 1.5 m of the sea so it stays low, the right trigger's boost low over the sea against the plain pace (2.5 to 3.3 times), the left trigger's brake to a hover within 0.7 s with the stick still ahead, held still with south held, and rising again let go (#1530). The flying in a leg is steered and stopped inside the game, frame by frame (at 350 m/s a stop asked for from outside came some hundreds of metres late: past the island and on over the sea, or down on the reef by the village). A line for each leg: how far, how long (game seconds), the top speed, the highest and lowest the feet went, the wind in the ears' loudness (its mean, its most and its largest jump from one read to the next), where it came down. With --film <folder>: an MP4 from one's eyes (every third frame).
import { mkdirSync, rmSync, readdirSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/play/fly.mjs [--film <folder>] [--third]
    --third: in third person (the flying pose seen), the setting put back after
    a line for each press and leg, then "fly: as meant" or "fly: NOT as meant"`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const filmTo = flag('--film', null);
const third = args.includes('--third');
let thirdWas = '0';
const wait = (ms) => new Promise((r) => setTimeout(r, ms));

const pre = `var menu = UnityEngine.Object.FindFirstObjectByType<PauseMenu>(); var s = Sailor.Mine; var inv = System.Globalization.CultureInfo.InvariantCulture;
UnityEngine.InputSystem.Gamepad Pad() { foreach (var d in UnityEngine.InputSystem.InputSystem.devices) if (d.name.StartsWith("FlyPad")) return (UnityEngine.InputSystem.Gamepad)d; return null; }
UnityEngine.InputSystem.Keyboard Keys() { foreach (var d in UnityEngine.InputSystem.InputSystem.devices) if (d.name.StartsWith("FlyKeys")) return (UnityEngine.InputSystem.Keyboard)d; return null; }`;
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`));

export const Inland = 40;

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

const where = async () => (await ev('var p = s.transform.position; var ss = UnityEngine.Object.FindFirstObjectByType<SeaSound>(); var w = ss != null ? (Voice)typeof(SeaSound).GetField("wind", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).GetValue(ss) : null; return string.Format(inv, "{0:0.00} {1:0.00} {2:0.00} {3} {4} {5} {6:0.00} {7:0.000} {8:0.00}", p.x, p.y, p.z, s.Flying ? 1 : 0, s.Swimming ? 1 : 0, s.InAir ? 1 : 0, SeaInScene.Handed.InScene.HeightAt(p), w != null ? w.source.volume : -1f, GameClock.Time);')).split(' ').map(Number);

let steering = 0;
const steers = async ({ picks, there }) => {
  steering++;
  await ev(`void Send(UnityEngine.InputSystem.LowLevel.GamepadState st) => UnityEngine.InputSystem.InputSystem.QueueStateEvent(Pad(), st);
void Hold(params UnityEngine.InputSystem.Key[] held) => UnityEngine.InputSystem.InputSystem.QueueStateEvent(Keys(), new UnityEngine.InputSystem.LowLevel.KeyboardState(held));
System.Collections.IEnumerator Run() { while (${steering}.Equals(System.AppDomain.CurrentDomain.GetData("fly.steering"))) { var p = s.transform.position; if (${there}) { Send(new UnityEngine.InputSystem.LowLevel.GamepadState()); Hold(); System.AppDomain.CurrentDomain.SetData("fly.steering", 0); yield break; } ${picks} yield return null; } }
System.AppDomain.CurrentDomain.SetData("fly.steering", ${steering}); UnityEngine.Object.FindFirstObjectByType<FrameMeter>().StartCoroutine(Run()); return 1;`);
};
const steered = async () => editor.yes(await ev('return 0.Equals(System.AppDomain.CurrentDomain.GetData("fly.steering"));'));
const letGo = async () => {
  await ev('System.AppDomain.CurrentDomain.SetData("fly.steering", 0); return 1;');
  await pad();
  await keys([]);
};

async function leg(name, to, picks, near, most) {
  const start = await where();
  const left = `new UnityEngine.Vector2(p.x - (${to[0]}f), p.z - (${to[1]}f)).magnitude`;
  await steers({ picks, there: `${left} < ${near}f` });
  const t0 = Date.now();
  let low = start[1], high = start[1], p = start, top = 0, last = start, loud = [], jump = 0;
  while ((Date.now() - t0) / 1000 < most) {
    p = await where();
    low = Math.min(low, p[1]);
    high = Math.max(high, p[1]);
    if (p[8] > last[8] + 0.05) top = Math.max(top, Math.hypot(p[0] - last[0], p[2] - last[2]) / (p[8] - last[8]));
    if (loud.length) jump = Math.max(jump, Math.abs(p[7] - loud.at(-1)));
    loud.push(p[7]);
    last = p;
    if (await steered()) break;
    await wait(100);
  }
  await letGo();
  p = await where();
  const went = Math.hypot(p[0] - start[0], p[2] - start[2]);
  const secs = p[8] - start[8];
  const mean = loud.reduce((a, b) => a + b, 0) / Math.max(1, loud.length);
  console.log(`     ${name}: ${went.toFixed(0)} m in ${secs.toFixed(0)} s of game time, at most ${top.toFixed(0)} m/s, the feet from ${low.toFixed(1)} to ${high.toFixed(1)} m, ${Math.hypot(to[0] - p[0], to[1] - p[2]).toFixed(0)} m short of the mark; the wind in the ears ${mean.toFixed(3)} on the mean, ${Math.max(...loud).toFixed(3)} at most, its largest jump ${jump.toFixed(3)}`);
  return { went, low, high, p, top, secs };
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
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && UnityEngine.Camera.main != null && Sailor.Mine != null && Village.Instance != null && Islands.Instance != null && Islands.Instance.Ready' });
  await editor.command('console clear');
  const [vx, vz, fx, fz] = (await ev(`var v = Village.Instance; var fp = IslandPlan.Forest(v.seed); var f = fp.tall.landing + (fp.centre - fp.tall.landing).normalized * ${Inland}f; var d = v.DockHead; var face = UnityEngine.Mathf.Atan2(f.x - d.x, f.y - d.z) * UnityEngine.Mathf.Rad2Deg;
SkyInScene.Handed.InScene.SetHour(10f); var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.show = false; var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (fm != null) fm.show = false;
s.Strand(new UnityEngine.Vector3(d.x, d.y + 1.2f, d.z), face);
${editor.madeGone('FlyPad')} var p = UnityEngine.InputSystem.InputSystem.AddDevice<UnityEngine.InputSystem.Gamepad>("FlyPad"); ${editor.padsAside('p')} ${editor.madeGone('FlyKeys')} var k = UnityEngine.InputSystem.InputSystem.AddDevice<UnityEngine.InputSystem.Keyboard>("FlyKeys"); k.MakeCurrent();
return string.Format(inv, "{0:0.0} {1:0.0} {2:0.0} {3:0.0}", d.x, d.z, f.x, f.y);`)).split(' ').map(Number);
  console.log(`     the village's dock head at (${vx}, ${vz}), a mark ${Inland} m inland of the forest island's landing at (${fx}, ${fz}), ${Math.hypot(fx - vx, fz - vz).toFixed(0)} m apart`);
  if (third) thirdWas = await ev('var was = Settings.ThirdPerson; Settings.ThirdPerson = true; return was ? "1" : "0";');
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

  let st;
  let p0 = await where();
  await pad(['LeftStick', 'RightStick']);
  await editor.frames(3);
  await pad();
  await editor.frames(3);
  let p = await where();
  check(p[3] === 1, `both sticks clicked together: flying ${p[3] === 1}, moved ${Math.hypot(p[0] - p0[0], p[1] - p0[1], p[2] - p0[2]).toFixed(2)} m by it`);
  await pad(['South']);
  await wait(2500);
  await pad(['South', 'LeftStick'], [0, 1]);
  await editor.frames(3);
  await pad(['South'], [0, 1]);
  const pads = await leg('the gamepad, to the forest island', [fx, fz], 'var st = new UnityEngine.InputSystem.LowLevel.GamepadState { leftStick = new UnityEngine.Vector2(0f, 1f) }; Send(p.y < 30f ? st.WithButton(UnityEngine.InputSystem.LowLevel.GamepadButton.South) : st);', 25, 150);
  await pad();
  check(pads.went > 0.8 * Math.hypot(fx - vx, fz - vz) && pads.high > 20, `the gamepad flew ${pads.went.toFixed(0)} m and rose to ${pads.high.toFixed(1)} m`);
  st = await debugRow('Stop flying');
  p = await landed();
  const ground = Number(await ev('return Islands.Instance != null ? 1 : 0;'));
  check(!st.open && p[3] === 0 && p[4] === 0 && p[1] > p[6], `south on "Stop flying" over the island: down on its feet at (${p[0].toFixed(0)}, ${p[1].toFixed(1)}, ${p[2].toFixed(0)}), ${Math.hypot(fx - p[0], fz - p[2]).toFixed(0)} m from the mark, the sea at ${p[6].toFixed(1)} (${ground ? 'the islands up' : 'no islands'})`);
  if (filmTo) await editor.capture(path.join(path.resolve(filmTo), '1-down-on-the-forest-island.png'));
  await ev(`var t = IslandPlan.Forest(Village.Instance.seed).tall; var l = t.landing; s.Strand(new UnityEngine.Vector3(l.x, Islands.Instance.HeightAt(l) + 0.05f, l.y), 0f); return 1;`);
  await wait(2000);
  p0 = await where();
  await pad(['LeftStick', 'RightStick']);
  await editor.frames(3);
  await pad();
  await editor.frames(3);
  p = await where();
  const moved = Math.hypot(p[0] - p0[0], p[1] - p0[1], p[2] - p0[2]);
  check(p[3] === 1 && moved < 0.05, `on the forest island's beach, both sticks clicked together: flying ${p[3] === 1}, moved ${moved.toFixed(2)} m by turning it on`);
  await pad(['LeftStick', 'RightStick']);
  await editor.frames(3);
  await pad();
  p = await landed();
  check(p[3] === 0, `both sticks clicked together again: flying ${p[3] === 1}, on its feet at (${p[0].toFixed(0)}, ${p[1].toFixed(1)}, ${p[2].toFixed(0)})`);

  await ev(`var v = Village.Instance; var d = v.DockHead; var face = UnityEngine.Mathf.Atan2(d.x - s.transform.position.x, d.z - s.transform.position.z) * UnityEngine.Mathf.Rad2Deg; s.Strand(s.transform.position + UnityEngine.Vector3.up * 0.05f, face); return 1;`);
  st = await debugRow('Fly');
  p = await where();
  check(p[3] === 1, `south on "Fly" again: flying ${p[3] === 1}`);
  await keys(['Space']);
  await wait(2000);
  const back = Math.hypot(vx - p[0], vz - p[2]);
  const kb = await leg('the keyboard, back toward the village', [vx, vz], 'if (p.y < 25f) Hold(UnityEngine.InputSystem.Key.W, UnityEngine.InputSystem.Key.LeftShift, UnityEngine.InputSystem.Key.Space); else Hold(UnityEngine.InputSystem.Key.W, UnityEngine.InputSystem.Key.LeftShift);', 300, 150);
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

  st = await debugRow('Fly');
  await pad();
  await ev('s.TestFacing(s.Yaw, 0f); return 1;');
  await wait(1000);
  const padPulled = async (buttons, stick, brake, boost) => ev(`var st = ${padState(buttons)}; st.leftStick = new UnityEngine.Vector2(${stick[0]}f, ${stick[1]}f); st.leftTrigger = ${brake}f; st.rightTrigger = ${boost}f; UnityEngine.InputSystem.InputSystem.QueueStateEvent(Pad(), st); return 1;`);
  const pace = async (ms) => {
    const a = await where();
    await wait(ms);
    const b = await where();
    const secs = Math.max(1e-3, b[8] - a[8]);
    return { over: b[1] - b[6], flat: Math.hypot(b[0] - a[0], b[2] - a[2]) / secs, up: (b[1] - a[1]) / secs, speed: Number(await ev('return s.FlightSpeed.ToString(inv);')) };
  };
  const sunk = Date.now();
  await steers({ picks: 'Send(new UnityEngine.InputSystem.LowLevel.GamepadState().WithButton(UnityEngine.InputSystem.LowLevel.GamepadButton.East));', there: 'p.y - SeaInScene.Handed.InScene.HeightAt(p) < 1.5f' });
  while ((Date.now() - sunk) / 1000 < 30 && !(await steered())) await wait(50);
  await letGo();
  await padPulled([], [0, 1], 0, 0);
  await wait(1500);
  const plain = await pace(1500);
  await padPulled([], [0, 1], 0, 1);
  await wait(1500);
  const boosted = await pace(1500);
  check(boosted.flat > 2.5 * plain.flat && boosted.flat < 3.3 * plain.flat, `the right trigger pulled, low over the sea: ${boosted.flat.toFixed(1)} m/s against ${plain.flat.toFixed(1)} without (${(boosted.flat / Math.max(1e-3, plain.flat)).toFixed(2)} times; the pace ${boosted.speed.toFixed(1)} against ${plain.speed.toFixed(1)}; the feet ${plain.over.toFixed(1)} and ${boosted.over.toFixed(1)} m over the sea)`);
  await padPulled([], [0, 1], 1, 0);
  await wait(700);
  const braked = await pace(1000);
  check(braked.speed < 0.5 && braked.flat < 0.5, `the left trigger pulled with the stick still ahead: ${braked.flat.toFixed(2)} m/s after 0.7 s, the pace ${braked.speed.toFixed(2)}: a hover`);
  await padPulled(['South'], [0, 0], 1, 0);
  await wait(300);
  const held = await pace(1000);
  check(Math.abs(held.up) < 0.3 && held.flat < 0.3, `the left trigger held fully with south held and no move: rising ${held.up.toFixed(2)} m/s, ${held.flat.toFixed(2)} m/s across: held still`);
  await padPulled(['South'], [0, 0], 0, 0);
  await wait(1000);
  const freed = await pace(800);
  check(freed.up > 5, `let go of the brake, south still held: rising again at ${freed.up.toFixed(1)} m/s`);
  await pad();
  st = await debugRow('Stop flying');
  p = await landed();
  check(p[3] === 0, `"Stop flying" after the boost and the brake: flying ${p[3] === 1}`);
  const { ours } = await editor.gameErrors();
  check(ours.length === 0, `errors in the console: ${ours.length}${ours.length ? ` (${String(ours[0]).slice(0, 160)})` : ''}`);
} catch (e) {
  editor.failed(e);
  ok = false;
} finally {
  if (filming) await editor.evaluate('var f = UnityEngine.GameObject.Find("FlyFilm"); if (f != null) UnityEngine.Object.Destroy(f); return 1;').catch(() => { });
  await editor.evaluate(`${editor.madeGone('FlyPad')} ${editor.madeGone('FlyKeys')} ${editor.padsBack} return 1;`).catch(() => { });
  if (third) await editor.evaluate(`Settings.ThirdPerson = ${thirdWas === '1'}; return 1;`).catch(() => { });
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
