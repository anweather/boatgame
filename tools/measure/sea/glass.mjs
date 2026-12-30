#!/usr/bin/env node
// The glass sea's skip point (B73, Shift F9), in Play mode in the open Editor: pressed four times (by day, at dusk, at night, by day again), each time after a few seconds the wind, the sun's height, the calm and tools/measure/sea/calm.cs's small waves, and with a folder a picture from the raft; then the raft under full sail set going at 2 m/s in the dead wind, its speed (and what it made good over each 10 s, the swell's to and fro left out), the wind on its sail and how far its pennant hangs below level every 10 s for a minute (B87; --no-sail leaves it out); then how long the calm holds and the wind after it, the game run faster. With --reflect (B74) and a folder: three presses, each with a picture level with the horizon and the reflection's strength above and below it (tools/measure/sea/reflect.py), at night the sky held clear (and the water held glass, CalmWater.held, as the clear sky's own wind would end the calm) and the stars counted in the sky and in the water, a near flash's light on the water, and the stars again at night once the wind is back.
import { execFileSync } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, statSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { here, root } from '../../lib/machine.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/sea/glass.mjs [folder] [--settle 8] [--times 8] [--no-after] [--no-sail] [--reflect] [--moments 1] [--fov 60]
  --settle: seconds of game time after each press before the numbers; --times: how much faster the game runs while waiting for the wind to come back; --no-after: stop after the presses; --no-sail: leave out the raft under sail in the dead wind;
  --reflect: by day, at dusk and at night only, a level picture each and the reflection measured, and the stars in the water again with the wind back (the night held); --moments: with --reflect, the night's glass measured at that many moments 3 s apart and summed, as the swell's tilt under the view moves the stars up or down the water, and the water's stars against the sky's in the picture's outer quarters and its middle half (B121: as bright at the sides of a wide view); --fov: the view's height in degrees`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? Number(args[i + 1]) : d; };
const folder = args[0] && !args[0].startsWith('--') ? path.resolve(args[0]) : null;
const settle = flag('--settle', 8), times = flag('--times', 8), moments = Math.max(1, flag('--moments', 1));
const reflect = args.includes('--reflect') && folder;
const fov = flag('--fov', 60);
const check = readFileSync(path.join(root, 'tools', 'measure', 'sea', 'calm.cs'), 'utf8');
const r = async (code) => editor.text(await editor.evaluate(code));
const meant = { day: [20, 90], dusk: [-6, 3], night: [-90, -18] };

const state = `var inv = System.Globalization.CultureInfo.InvariantCulture; var sky = SkyInScene.Handed.InScene; var c = Castaway.Instance; var raft = UnityEngine.Camera.main.transform.position;
var sun = UnityEngine.Mathf.Asin(Sky.SunDirection(sky.hour, sky.Latitude).y) * UnityEngine.Mathf.Rad2Deg;
var spells = WeatherKinds.Spells(Calm.Weather, sky.seed, c.GlassAt, GameClock.World - 900.0, 1800.0, Pace.Settings);
double goes = double.NaN, comes = double.NaN; foreach (var s in spells) if (s.comes <= GameClock.World && s.goes >= GameClock.World) { comes = s.comes; goes = s.goes; }
return string.Format(inv, "{0:0.00} {1:0.0} {2:0.0} {3:0.0} {4:0.0} {5:0.0} {6:0.0} {7:0.000} {8:0.00}", sky.hour, sun, GameClock.World, comes, goes, raft.x, raft.z, sky.WindHere.magnitude, SeaInScene.Handed.InScene.WindAt(raft).magnitude);`;

async function shoot(name) {
  if (!folder) return;
  const toward = name.includes('dusk') ? 'var s = Sky.SunDirection(SkyInScene.Handed.InScene.hour, SkyInScene.Handed.InScene.Latitude); var d = new UnityEngine.Vector2(s.x, s.z);' : 'var w = SeaInScene.Handed.InScene.weather.windToward; var d = w.sqrMagnitude > 0.01f ? -w : new UnityEngine.Vector2(0f, 1f);';
  await r(`var cam = UnityEngine.Camera.main; ${toward}
float yaw = UnityEngine.Mathf.Atan2(d.x, d.y) * UnityEngine.Mathf.Rad2Deg; var at = cam.transform.position;
cam.transform.SetPositionAndRotation(new UnityEngine.Vector3(at.x, SeaInScene.Handed.InScene.level + 2.5f, at.z), UnityEngine.Quaternion.Euler(4f, yaw, 0f)); return 1;`);
  await editor.frames(3);
  const shot = path.join(folder, `${name}.png`);
  if (!(await editor.capture(shot))) console.log(`capture failed: ${name}`);
  for (let n = 0; n < 50 && !(existsSync(shot) && statSync(shot).size > 0); n++) await editor.tryEvaluate('return 1;');
}

const py = (...a) => execFileSync(here.python, [path.join(root, 'tools', 'measure', 'sea', 'reflect.py'), ...a.map(String)], { encoding: 'utf8' }).trim();

async function levelShot(name, yawFrom, before = '') {
  await r(`var cam = UnityEngine.Camera.main; ${yawFrom}
float yaw = UnityEngine.Mathf.Atan2(d.x, d.y) * UnityEngine.Mathf.Rad2Deg; var at = cam.transform.position; cam.fieldOfView = ${fov}f;
cam.transform.SetPositionAndRotation(new UnityEngine.Vector3(at.x, SeaInScene.Handed.InScene.level + 2.5f, at.z), UnityEngine.Quaternion.Euler(0f, yaw, 0f)); return 1;`);
  await editor.frames(30);
  if (before) { await r(before); await editor.frames(2); await r(before); }
  const shot = path.join(folder, `${name}.png`);
  if (!(await editor.capture(shot))) console.log(`capture failed: ${name}`);
  for (let n = 0; n < 50 && !(existsSync(shot) && statSync(shot).size > 0); n++) await editor.tryEvaluate('return 1;');
  return shot;
}

const clearSky = 'var sky = SkyInScene.Handed.InScene; sky.held = (at, into) => WeatherCells.Hold(sky.seed, at, new WeatherCells.Local { humidity = 0.15f }, into); return 1;';

async function level(name, yawFrom, glassHeld = false) {
  const night = name.includes('night');
  if (night) { await r(`${clearSky.replace('return 1;', '')} CalmWater.held = ${glassHeld ? '1f' : '-1f'}; CalmWater.Again(); return 1;`); await editor.frames(240); }
  const shot = await levelShot(name, yawFrom);
  const shots = [shot];
  if (night && glassHeld) for (let m = 1; m < moments; m++) {
    const at = Number(await r('return GameClock.World.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);'));
    await editor.until(`return GameClock.World >= ${(at + 3).toFixed(2)};`, { seconds: 60, every: 100 });
    shots.push(await levelShot(`${name}-${m + 1}`, yawFrom));
  }
  if (night) console.log(`  ${name}, the sky held clear${glassHeld ? ' and the water held glass' : ''}: ${await r(check)}`);
  if (night) await r('SkyInScene.Handed.InScene.held = null; CalmWater.held = -1f; CalmWater.Again(); return 1;');
  let up = 0, down = 0;
  const sides = { sides: [0, 0], middle: [0, 0] };
  for (const [i, s] of shots.entries()) {
    const at = shots.length > 1 ? `, moment ${i + 1}` : '';
    console.log(`  ${name}${at}: the water against the sky the same angle above it`);
    for (const l of py('bands', s, fov).split('\n')) console.log(`    ${l}`);
    console.log(`    ${py('dashes', s, fov)}`);
    if (!night) continue;
    const line = py('stars', s, fov, 2, 25);
    const m = /up: (\d+); in the water .* down: (\d+);/.exec(line);
    up += Number(m[1]); down += Number(m[2]);
    console.log(`    ${line}`);
    for (const l of py('sides', s, fov, 2, 25).split('\n')) {
      const k = /^(sides|middle): sky (\d+) water (\d+)/.exec(l);
      if (k) { sides[k[1]][0] += Number(k[2]); sides[k[1]][1] += Number(k[3]); }
    }
  }
  if (shots.length > 1) console.log(`  ${name}, the ${shots.length} moments together: stars 2 to 25 deg up ${up}, in the water ${down}; water / sky ${(down / Math.max(up, 1)).toFixed(2)}`);
  if (night) {
    const share = ([sky, water]) => water / Math.max(sky, 1);
    console.log(`  ${name}: water / sky at the sides ${share(sides.sides).toFixed(2)} (${sides.sides[1]} of ${sides.sides[0]}), in the middle ${share(sides.middle).toFixed(2)} (${sides.middle[1]} of ${sides.middle[0]}); sides / middle ${(share(sides.sides) / Math.max(share(sides.middle), 1e-6)).toFixed(2)}`);
  }
}

async function nearFlash() {
  await r('GameClock.SetMultiplier(1f); var l = UnityEngine.Object.FindFirstObjectByType<Lightning>(); if (l != null) l.enabled = false; return 1;');
  const means = [];
  for (const [name, on] of [['5-near-flash-dark', false], ['6-near-flash-lit', true]]) {
    const set = `var cam = UnityEngine.Camera.main.transform; var f = cam.position + new UnityEngine.Vector3(cam.forward.x, 0f, cam.forward.z).normalized * 2000f;
UnityEngine.Shader.SetGlobalVector("_SeaFlashAt", new UnityEngine.Vector4(f.x, f.z, ${on ? '1.5f' : '0f'}, Lightning.SeaFlashReach)); UnityEngine.Shader.SetGlobalVector("_SeaFarFlash", UnityEngine.Vector4.zero); return 1;`;
    const shot = await levelShot(name, upwind, set);
    means.push(Number(/mean ([\d.]+)/.exec(py('below', shot, fov))[1]));
  }
  console.log(`  a near flash 2 km ahead (its light on the water set by hand, the lightning off): the water below the horizon ${means[0].toFixed(5)} unlit, ${means[1].toFixed(5)} lit (+${(((means[1] - means[0]) / means[0]) * 100).toFixed(0)}%)`);
  await r(`var l = UnityEngine.Object.FindFirstObjectByType<Lightning>(); if (l != null) l.enabled = true; GameClock.SetMultiplier(${times}f); return 1;`);
}

const awayFromMoon = 'var m = SkyInScene.Handed.InScene.MoonDirection; var d = new UnityEngine.Vector2(-m.x, -m.z); if (d.sqrMagnitude < 0.01f) d = new UnityEngine.Vector2(0f, 1f);';
const towardSun = 'var s = Sky.SunDirection(SkyInScene.Handed.InScene.hour, SkyInScene.Handed.InScene.Latitude); var d = new UnityEngine.Vector2(s.x, s.z);';
const upwind = 'var w = SeaInScene.Handed.InScene.weather.windToward; var d = w.sqrMagnitude > 0.01f ? -w : new UnityEngine.Vector2(0f, 1f);';

const sailing = `var inv = System.Globalization.CultureInfo.InvariantCulture; var eye = UnityEngine.Camera.main.transform.position; Boat raft = null;
foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (!b.Stowed && (raft == null || (b.transform.position - eye).sqrMagnitude < (raft.transform.position - eye).sqrMagnitude)) raft = b;
UnityEngine.Transform pennant = null; foreach (var t in raft.GetComponentsInChildren<UnityEngine.Transform>()) if (t.name == "Pennant") pennant = t;
var v = raft.Body.linearVelocity; v.y = 0f; var f = pennant.forward;
return string.Format(inv, "{0:0.000} {1:0.000} {2:0.000} {3:0.0} {4:0.00} {5:0.000} {6:0.000}", v.magnitude, SeaInScene.Handed.InScene.WindAt(raft.transform.position).magnitude, raft.Sail.ApparentWind.magnitude, UnityEngine.Mathf.Asin(-f.y) * UnityEngine.Mathf.Rad2Deg, raft.Sail.Spilled ? 0f : raft.Sail.set, raft.transform.position.x, raft.transform.position.z);`;

async function underSail() {
  await r('var helm = UnityEngine.Object.FindFirstObjectByType<Helm>(); if (helm != null) helm.Aboard(true); return 1;');
  await r(`var eye = UnityEngine.Camera.main.transform.position; Boat raft = null;
foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (!b.Stowed && (raft == null || (b.transform.position - eye).sqrMagnitude < (raft.transform.position - eye).sqrMagnitude)) raft = b;
raft.Sail.set = 1f; var fwd = raft.transform.forward; fwd.y = 0f; raft.Body.linearVelocity = fwd.normalized * 2f; return 1;`);
  const from = Number(await r('return GameClock.World.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture);'));
  let speed = NaN, felt = 0, hang = 90, was = null;
  console.log('the raft under full sail, set going at 2 m/s in the dead wind:');
  for (let t = 0; t <= 60; t += 10) {
    if (t > 0) await editor.until(`return GameClock.World >= ${(from + t).toFixed(1)};`, { seconds: 60, every: 250 });
    const [v, wind, apparent, droop, set, x, z] = (await r(sailing)).split(' ').map(Number);
    const made = was ? Math.hypot(x - was[0], z - was[1]) / 10 : NaN;
    was = [x, z];
    speed = made; felt = Math.max(felt, wind); if (t >= 30) hang = Math.min(hang, droop);
    console.log(`  +${String(t).padStart(2)} s: speed ${v.toFixed(3)} m/s (the swell's to and fro in it), ${t > 0 ? `made good over the last 10 s ${made.toFixed(3)} m/s` : 'set going'}, the wind on the sail ${wind.toFixed(3)} m/s (apparent ${apparent.toFixed(3)}), the pennant ${droop.toFixed(1)} deg below level, the sail set ${set.toFixed(2)}${set > 0.99 ? '' : ' (spilled or reefed)'}`);
  }
  const ok = speed < 0.2 && felt < 0.2 && hang > 60;
  if (!ok) failed = true;
  await r('var helm = UnityEngine.Object.FindFirstObjectByType<Helm>(); if (helm != null) helm.Aboard(false); return 1;');
  console.log(`  ${ok ? 'ok' : 'NOT AS MEANT'}: made good over the minute's last 10 s ${speed.toFixed(3)} m/s (meant under 0.2); the most wind on the sail ${felt.toFixed(3)} m/s (meant under 0.2); the pennant hangs at least ${hang.toFixed(1)} deg from 30 s (meant over 60)`);
}

let failed = false;
try {
  await take('glass.mjs');
  if (folder) mkdirSync(folder, { recursive: true });
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && UnityEngine.Camera.main != null && Castaway.Instance != null' });
  await r('if (!Castaway.Instance.CanSkip) Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip;', { seconds: 60, what: 'the skip points open' });
  await r(`var m = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (m != null) m.show = false;
var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false; return 1;`);
  let goes = NaN;
  let nightHour = 0;
  for (const [n, name] of (reflect ? [[1, 'day'], [2, 'dusk'], [3, 'night']] : [[1, 'day'], [2, 'dusk'], [3, 'night'], [4, 'day']])) {
    const next = await r('return CastawayPlaces.GlassNames[Castaway.Instance.GlassNext];');
    await r(`var helm = UnityEngine.Object.FindFirstObjectByType<Helm>(); if (helm != null) helm.Aboard(true); Castaway.Instance.SkipToGlass(); return 1;`);
    const from = Number(await r('return GameClock.World.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture);'));
    await editor.until(`return GameClock.World >= ${(from + settle).toFixed(1)};`, { seconds: settle * 3 + 60, every: 250 });
    await r('var helm = UnityEngine.Object.FindFirstObjectByType<Helm>(); if (helm != null) { helm.Aboard(false); if (helm.overview != null) helm.overview.enabled = false; } return 1;');
    await editor.frames(2);
    const [hour, sun, world, comes, g, x, z, wind, sails] = (await r(state)).split(' ').map(Number);
    const sea = await r(check);
    const small = Number(/small waves ([\d.]+) mm/.exec(sea)?.[1]);
    const [lo, hi] = meant[name];
    const ok = next === name && wind < 0.5 && sails < 0.2 && small < 20 && sun >= lo && sun <= hi;
    if (!ok) failed = true;
    goes = g;
    console.log(`press ${n} (${next}): ${ok ? 'ok' : 'NOT AS MEANT'}; the raft at (${x.toFixed(0)}, ${z.toFixed(0)}), hour ${hour.toFixed(2)}, the sun ${sun.toFixed(1)} deg (meant ${lo} to ${hi}), the weather's wind ${wind.toFixed(2)} m/s (the sails feel ${sails.toFixed(2)}), small waves ${small.toFixed(1)} mm; the dead wind from ${(comes - world).toFixed(0)} s to ${(g - world).toFixed(0)} s from now`);
    console.log(`  ${sea}`);
    await shoot(`${n}-${name}`);
    if (reflect) await level(`${n}-${name}-level`, name === 'dusk' ? towardSun : name === 'night' ? awayFromMoon : upwind, true);
    nightHour = hour;
  }
  if (!reflect && !args.includes('--no-sail')) await underSail();
  if (!args.includes('--no-after') && Number.isFinite(goes)) {
    if (reflect) await r(`SkyInScene.Handed.InScene.dayByClock = false; SkyInScene.Handed.InScene.SetHour(${nightHour}f); return 1;`);
    await r(`GameClock.SetMultiplier(${times}f); return 1;`);
    for (const [name, at] of [['the dead wind\'s end', goes - 5], ['the wind back', goes + 90]]) {
      await editor.until(`return GameClock.World >= ${at.toFixed(1)};`, { seconds: 900, every: 500 });
      console.log(`${name.padEnd(20)} the weather's wind ${await r('return SkyInScene.Handed.InScene.WindHere.magnitude.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);')} m/s; ${await r(check)}`);
      if (reflect && name.startsWith('the dead wind')) await nearFlash();
      if (reflect && name === 'the wind back') {
        await r('GameClock.SetMultiplier(1f); return 1;');
        await level('4-night-wind-back-level', awayFromMoon);
      }
    }
    if (reflect) await r('SkyInScene.Handed.InScene.dayByClock = true; return 1;');
    await r('GameClock.SetMultiplier(1f); return 1;');
  }
  if (folder) {
    execFileSync(here.python, [path.join(root, 'tools', 'views', 'sheet.py'), folder], { stdio: 'ignore' });
    console.log(path.join(folder, 'sheet.png'));
  }
  await editor.stopPlay();
  await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }).catch(() => { });
  await editor.autoTick(false);
  console.log(failed ? 'not as meant' : 'all as meant');
} catch (e) { editor.fail(e); }
process.exit(failed ? 1 : 0);
