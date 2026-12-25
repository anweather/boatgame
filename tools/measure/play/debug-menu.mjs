#!/usr/bin/env node
// The menu's Debug page worked with a controller (B249): Play mode in the open Editor, begun wrecked on the starting island (so the page has its jumps). A gamepad made by the Input System (no hands on a real one) presses Start, moves down the menu to Debug with the d-pad, takes it with the south button, and checks the page holds only a few one-press actions (the places, the times of day, a storm) and Advanced, takes noon, then on the Advanced page works the dials: the debug panel shown, time made faster with right and back to normal with left, the wind's strength by hand and given back to the weather; then a jump to the open sea taken from the Debug page. After each press: the menu's page, the chosen row, and what the row changed in the game. With --film <folder>: an MP4 of the menu as it is worked (every third frame) and a still of the page.
import { mkdirSync, rmSync, readdirSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/play/debug-menu.mjs [--film <folder>]
    a line for each press and check, then "debug menu: as meant" or "debug menu: NOT as meant"`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const filmTo = flag('--film', null);
const wait = (ms) => new Promise((r) => setTimeout(r, ms));

const pre = `var menu = UnityEngine.Object.FindFirstObjectByType<PauseMenu>(); var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); var inv = System.Globalization.CultureInfo.InvariantCulture;
UnityEngine.InputSystem.Gamepad Pad() { foreach (var d in UnityEngine.InputSystem.InputSystem.devices) if (d.name.StartsWith("DebugMenuPad")) return (UnityEngine.InputSystem.Gamepad)d; return null; }`;
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`));

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };
let filming = false;
const framesDir = filmTo ? path.resolve(filmTo, 'frames') : null;

const state = async () => {
  const [page, chosen, open] = (await ev('return menu.PageName + "|" + menu.ChosenLabel + "|" + (PauseMenu.Open ? 1 : 0);')).split('|');
  return { page, chosen, open: open === '1' };
};

async function press(button) {
  const from = Number(await ev(`var p = Pad(); UnityEngine.InputSystem.InputSystem.QueueStateEvent(p, new UnityEngine.InputSystem.LowLevel.GamepadState().WithButton(UnityEngine.InputSystem.LowLevel.GamepadButton.${button})); return UnityEngine.Time.frameCount;`));
  while (Number(await ev('return UnityEngine.Time.frameCount;')) < from + 2) await wait(15);
  await ev('var p = Pad(); UnityEngine.InputSystem.InputSystem.QueueStateEvent(p, new UnityEngine.InputSystem.LowLevel.GamepadState()); return 1;');
  await editor.frames(2);
  await wait(250);
}

async function downTo(label, most = 40) {
  for (let i = 0; i < most; i++) {
    const s = await state();
    if (s.chosen.startsWith(label)) return s;
    await press('DpadDown');
  }
  return state();
}

try {
  if (filmTo) await take('debug-menu.mjs');
  await editor.ready();
  await editor.stopPlay().catch(() => { });
  await editor.openScene();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && UnityEngine.Camera.main != null && Castaway.Instance != null && Sailor.Mine != null && Islands.Instance != null && Islands.Instance.Ready' });
  await editor.evaluate('Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip && Islands.Instance.Ready;', { seconds: 120, what: 'begun wrecked, the jumps ready' });
  await editor.command('console clear');
  await ev(`SkyInScene.Handed.InScene.SetHour(10f); var p = UnityEngine.InputSystem.InputSystem.AddDevice<UnityEngine.InputSystem.Gamepad>("DebugMenuPad"); ${editor.padsAside('p')} hud.show = false; return 1;`);
  check(editor.yes(await ev('return UnityEngine.InputSystem.Gamepad.current != null && UnityEngine.InputSystem.Gamepad.current.name.StartsWith("DebugMenuPad");')), 'a gamepad made by the Input System is the current pad');
  if (filmTo) {
    rmSync(framesDir, { recursive: true, force: true });
    mkdirSync(framesDir, { recursive: true });
    const dir = framesDir.replace(/\\/g, '/');
    await ev(`var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (fm != null) fm.show = false;
new UnityEngine.GameObject("DebugMenuFilm");
System.Collections.IEnumerator Run() { int i = 0; while (UnityEngine.GameObject.Find("DebugMenuFilm") != null && i < 12000) { yield return new UnityEngine.WaitForEndOfFrame(); if (UnityEngine.Time.frameCount % 3 != 0) continue; var tex = UnityEngine.ScreenCapture.CaptureScreenshotAsTexture(); System.IO.File.WriteAllBytes("${dir}/f" + i.ToString("00000") + ".jpg", tex.EncodeToJPG(80)); UnityEngine.Object.Destroy(tex); i++; } }
fm.StartCoroutine(Run()); return 1;`);
    filming = true;
  }

  await press('Start');
  let s = await state();
  check(s.open && s.page === 'Main', `Start: the menu open on its first page (${s.open ? 'open' : 'shut'}, ${s.page}, "${s.chosen}" chosen)`);
  s = await downTo('Debug');
  check(s.chosen === 'Debug', `d-pad down to "${s.chosen}"`);
  await press('South');
  s = await state();
  check(s.page === 'Debug', `south: the ${s.page} page, "${s.chosen}" chosen`);
  if (filmTo) await editor.capture(path.join(path.resolve(filmTo), '1-the-debug-page.png'));
  const labels = (await ev('return string.Join("|", menu.DebugLabels);')).split('|');
  console.log(`     its rows: ${labels.join(', ')}`);
  check(labels.length <= 11 && !labels.includes('A raft of my own') && labels.includes('Go to the village') && labels.includes('Go to the forest island') && labels.includes('Go to the open sea') && ['dawn', 'noon', 'dusk', 'night'].every((h) => labels.includes(`Time: ${h}`)) && labels.includes('A storm in 10 minutes') && labels.at(-1) === 'Advanced', `the page holds a few one-press actions and Advanced (${labels.length} rows, none a dial)`);
  check(!labels.some((l) => /^A day|^Wind|^Weather|^Pace/.test(l)), 'no pace or weather dial on the Debug page');

  s = await downTo('Time: noon');
  await press('South');
  s = await state();
  const noon = Number(await ev('return SkyInScene.Handed.InScene.hour;'));
  check(!s.open && Math.abs(noon - 12) < 0.1, `south on "Time: noon": the menu shut, the hour ${noon.toFixed(2)}`);
  await press('Start');
  await downTo('Debug');
  await press('South');
  s = await downTo('Advanced');
  await press('South');
  s = await state();
  check(s.page === 'Advanced', `south on Advanced: the ${s.page} page`);
  const more = (await ev('return string.Join("|", menu.DebugLabels);')).split('|');
  console.log(`     Advanced's rows: ${more.join(', ')}`);
  await press('South');
  check(editor.yes(await ev('return hud.show;')), `south on "${s.chosen}": the debug panel shown (${await ev('return hud.show;')})`);
  s = await downTo('Time x');
  const speed0 = Number(await ev('return GameClock.Speed;'));
  await press('DpadRight');
  await press('DpadRight');
  const speed2 = Number(await ev('return GameClock.Speed;'));
  s = await state();
  check(speed2 > speed0, `right twice on the time: x${speed0} to x${speed2} ("${s.chosen}")`);
  await press('DpadLeft');
  const speed3 = Number(await ev('return GameClock.Speed;'));
  check(speed3 === 1, `left: time back to x${speed3}`);
  s = await downTo('Wind strength');
  const wind0 = Number(await ev('return UnityEngine.Mathf.Round(SeaInScene.Handed.InScene.weather.windStrength);'));
  await press('DpadRight');
  const wind1 = Number(await ev('return UnityEngine.Mathf.Round(SeaInScene.Handed.InScene.weather.windStrength);'));
  const byHand = await ev('return !SkyInScene.Handed.InScene.driveSea;');
  check(wind1 === Math.min(wind0 + 1, 12) && editor.yes(byHand), `right on the wind: strength ${wind0} to ${wind1}, by hand ${byHand}`);
  await press('South');
  check(editor.yes(await ev('return SkyInScene.Handed.InScene.driveSea;')), 'south on the wind: given back to the weather');
  if (filmTo) await editor.capture(path.join(path.resolve(filmTo), '2-advanced.png'));

  await press('East');
  s = await state();
  check(s.open && s.page === 'Debug', `east: back to the Debug page (${s.page})`);
  await press('East');
  s = await state();
  check(s.open && s.page === 'Main', `east: back to the first page (${s.page})`);
  await press('Start');
  s = await state();
  check(!s.open, `Start: the menu shut (${s.open ? 'open' : 'shut'})`);

  const at0 = (await ev('var b = UnityEngine.GameObject.Find("Log raft"); return b != null ? b.transform.position.ToString("F0") : "none";'));
  await press('Start');
  await downTo('Debug');
  await press('South');
  s = await downTo('Go to the open sea');
  check(s.chosen === 'Go to the open sea', `d-pad down to "${s.chosen}"`);
  await press('South');
  await wait(4000);
  s = await state();
  const at1 = (await ev('var b = UnityEngine.GameObject.Find("Log raft"); return b != null ? b.transform.position.ToString("F0") : "none";'));
  const xyz = (t) => (t.match(/-?[\d.]+/g) ?? []).map(Number);
  const went = Math.hypot(xyz(at1)[0] - xyz(at0)[0], xyz(at1)[2] - xyz(at0)[2]);
  check(!s.open && went > 50, `south: the menu shut and the raft jumped ${went.toFixed(0)} m, ${at0} to ${at1}`);
  if (filmTo) await editor.capture(path.join(path.resolve(filmTo), '3-at-the-open-sea.png'));
  check(editor.yes(await ev('return hud.show;')), 'F2\'s panel still shown after (the old key keeps its toggle)');

  const { ours } = await editor.gameErrors();
  check(ours.length === 0, `errors in the console: ${ours.length}${ours.length ? ` (${String(ours[0]).slice(0, 160)})` : ''}`);
} catch (e) {
  editor.fail(e);
  ok = false;
} finally {
  if (filming) await editor.evaluate('var f = UnityEngine.GameObject.Find("DebugMenuFilm"); if (f != null) UnityEngine.Object.Destroy(f); return 1;').catch(() => { });
  await editor.evaluate(`${pre} var p = Pad(); if (p != null) UnityEngine.InputSystem.InputSystem.RemoveDevice(p); ${editor.padsBack} return 1;`).catch(() => { });
  await editor.stopPlay().catch(() => { });
  await editor.autoTick(false).catch(() => { });
}
if (filmTo) {
  const n = readdirSync(framesDir).filter((f) => f.endsWith('.jpg')).length;
  const out = path.resolve(filmTo, 'debug-menu-pad.mp4');
  const made = spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', '15', '-i', `${framesDir}/f%05d.jpg`, '-vf', 'scale=640:-2', '-c:v', 'libx264', '-preset', 'slow', '-crf', '30', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', out], { stdio: 'inherit' });
  if (made.status === 0) rmSync(framesDir, { recursive: true, force: true });
  console.log(made.status === 0 ? `${out}: ${n} frames` : `ffmpeg failed; the frames are in ${framesDir}`);
}
console.log(ok ? 'debug menu: as meant' : 'debug menu: NOT as meant');
process.exit(ok ? 0 : 1);
