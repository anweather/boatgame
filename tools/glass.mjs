#!/usr/bin/env node
// The glass sea's skip point (B73, Shift F9), in Play mode in the open Editor: pressed four times (by day, at dusk, at night, by day again), each time after a few seconds the wind, the sun's height, the calm and tools/calm.cs's small waves, and with a folder a picture from the raft; then how long the calm holds and the wind after it, the game run faster.
import { execFileSync } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, statSync } from 'node:fs';
import path from 'node:path';
import * as editor from './lib/editor.mjs';
import { here, root } from './lib/machine.mjs';
import { take } from './lib/lock.mjs';

const usage = `node tools/glass.mjs [folder] [--settle 8] [--times 8] [--no-after]
  --settle: seconds of game time after each press before the numbers; --times: how much faster the game runs while waiting for the wind to come back; --no-after: stop after the presses`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? Number(args[i + 1]) : d; };
const folder = args[0] && !args[0].startsWith('--') ? path.resolve(args[0]) : null;
const settle = flag('--settle', 8), times = flag('--times', 8);
const check = readFileSync(path.join(root, 'tools', 'calm.cs'), 'utf8');
const r = async (code) => editor.text(await editor.evaluate(code));
const meant = { day: [20, 90], dusk: [-6, 3], night: [-90, -18] };

const state = `var inv = System.Globalization.CultureInfo.InvariantCulture; var sky = Sky.Instance; var c = Castaway.Instance; var raft = UnityEngine.Camera.main.transform.position;
var sun = UnityEngine.Mathf.Asin(Sky.SunDirection(sky.hour, sky.latitude).y) * UnityEngine.Mathf.Rad2Deg;
var spells = WeatherKinds.Spells(Calm.Weather, sky.seed, c.GlassAt, GameClock.World - 900.0, 1800.0, Pace.Settings);
double goes = double.NaN, comes = double.NaN; foreach (var s in spells) if (s.comes <= GameClock.World && s.goes >= GameClock.World) { comes = s.comes; goes = s.goes; }
return string.Format(inv, "{0:0.00} {1:0.0} {2:0.0} {3:0.0} {4:0.0} {5:0.0} {6:0.0} {7:0.000} {8:0.00}", sky.hour, sun, GameClock.World, comes, goes, raft.x, raft.z, sky.WindHere.magnitude, Sea.Instance.WindAt(raft).magnitude);`;

async function shoot(name) {
  if (!folder) return;
  const toward = name.includes('dusk') ? 'var s = Sky.SunDirection(Sky.Instance.hour, Sky.Instance.latitude); var d = new UnityEngine.Vector2(s.x, s.z);' : 'var w = Sea.Instance.weather.windToward; var d = w.sqrMagnitude > 0.01f ? -w : new UnityEngine.Vector2(0f, 1f);';
  await r(`var cam = UnityEngine.Camera.main; ${toward}
float yaw = UnityEngine.Mathf.Atan2(d.x, d.y) * UnityEngine.Mathf.Rad2Deg; var at = cam.transform.position;
cam.transform.SetPositionAndRotation(new UnityEngine.Vector3(at.x, Sea.Instance.level + 2.5f, at.z), UnityEngine.Quaternion.Euler(4f, yaw, 0f)); return 1;`);
  await editor.frames(3);
  const shot = path.join(folder, `${name}.png`);
  if (!(await editor.capture(shot))) console.log(`capture failed: ${name}`);
  for (let n = 0; n < 50 && !(existsSync(shot) && statSync(shot).size > 0); n++) await editor.tryEvaluate('return 1;');
}

let failed = false;
try {
  await take('glass.mjs');
  if (folder) mkdirSync(folder, { recursive: true });
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Sky.Instance != null && UnityEngine.Camera.main != null && Castaway.Instance != null' });
  await r('if (!Castaway.Instance.CanSkip) Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip;', { seconds: 60, what: 'the skip points open' });
  await r(`var m = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (m != null) m.show = false;
var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false; return 1;`);
  let goes = NaN;
  for (const [n, name] of [[1, 'day'], [2, 'dusk'], [3, 'night'], [4, 'day']]) {
    const next = await r('return Castaway.GlassNames[Castaway.Instance.GlassNext];');
    await r(`var helm = UnityEngine.Object.FindFirstObjectByType<Helm>(); if (helm != null) helm.Aboard(true); Castaway.Instance.SkipToGlass(); return 1;`);
    const from = Number(await r('return GameClock.World.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture);'));
    await editor.until(`return GameClock.World >= ${(from + settle).toFixed(1)};`, { seconds: settle * 3 + 60, every: 250 });
    await r('var helm = UnityEngine.Object.FindFirstObjectByType<Helm>(); if (helm != null) { helm.Aboard(false); if (helm.overview != null) helm.overview.enabled = false; } return 1;');
    await editor.frames(2);
    const [hour, sun, world, comes, g, x, z, wind, sails] = (await r(state)).split(' ').map(Number);
    const sea = await r(check);
    const small = Number(/small waves ([\d.]+) mm/.exec(sea)?.[1]);
    const [lo, hi] = meant[name];
    const ok = next === name && wind < 0.5 && small < 20 && sun >= lo && sun <= hi;
    if (!ok) failed = true;
    goes = g;
    console.log(`press ${n} (${next}): ${ok ? 'ok' : 'NOT AS MEANT'}; the raft at (${x.toFixed(0)}, ${z.toFixed(0)}), hour ${hour.toFixed(2)}, the sun ${sun.toFixed(1)} deg (meant ${lo} to ${hi}), the weather's wind ${wind.toFixed(2)} m/s (the sails feel ${sails.toFixed(2)}), small waves ${small.toFixed(1)} mm; the dead wind from ${(comes - world).toFixed(0)} s to ${(g - world).toFixed(0)} s from now`);
    console.log(`  ${sea}`);
    await shoot(`${n}-${name}`);
  }
  if (!args.includes('--no-after') && Number.isFinite(goes)) {
    await r(`GameClock.SetMultiplier(${times}f); return 1;`);
    for (const [name, at] of [['the dead wind\'s end', goes - 5], ['the wind back', goes + 90]]) {
      await editor.until(`return GameClock.World >= ${at.toFixed(1)};`, { seconds: 900, every: 500 });
      console.log(`${name.padEnd(20)} the weather's wind ${await r('return Sky.Instance.WindHere.magnitude.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);')} m/s; ${await r(check)}`);
    }
    await r('GameClock.SetMultiplier(1f); return 1;');
  }
  if (folder) {
    execFileSync(here.python, [path.join(root, 'tools', 'sheet.py'), folder], { stdio: 'ignore' });
    console.log(path.join(folder, 'sheet.png'));
  }
  await editor.stopPlay();
  await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }).catch(() => { });
  await editor.autoTick(false);
  console.log(failed ? 'not as meant' : 'all as meant');
} catch (e) { editor.fail(e); }
process.exit(failed ? 1 : 0);
