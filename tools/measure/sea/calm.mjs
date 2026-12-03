#!/usr/bin/env node
// The sea in a calm (B65), in Play mode in the open Editor: the crew landed at the village, the hour held, the view some way off the home island's dock looking back at it, a calm brought over the view (WeatherAhead.CalmIn), the whole game run faster; tools/measure/sea/calm.cs's numbers before the calm's signs, through it and after, and with a folder, pictures toward the island and toward the wind as the calm comes, in its middle and as the wind comes back.
import { execFileSync } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, statSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { here, root } from '../../lib/machine.mjs';
import { take } from '../../lib/lock.mjs';
import { filmSummary } from '../../lib/frames.mjs';

const usage = `node tools/measure/sea/calm.mjs [folder] [--lead 300] [--off 200] [--times 4] [--hour 15.5] [--film <folder> [--film-before 30] [--film-seconds 20] [--no-probe] [--no-lightning]]
  --lead: seconds from the asking to the calm's dead wind; --off: metres off the dock's head; --times: how much faster the game runs; --hour: the hour held all through;
  --film: instead of the moments, films --film-seconds of real time from --film-before s of game time before the wind comes back, toward the wind, and says where the picture jumped (tools/views/film.mjs); --no-probe stops the sky's reflection probe from refreshing while filming; --no-lightning turns the lightning off while filming`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? Number(args[i + 1]) : d; };
const folder = args[0] && !args[0].startsWith('--') ? path.resolve(args[0]) : null;
const filmAt = args.includes('--film') ? path.resolve(args[args.indexOf('--film') + 1]) : null;
const lead = flag('--lead', 300), off = flag('--off', 200), times = flag('--times', 4), hour = flag('--hour', 15.5);
const check = readFileSync(path.join(root, 'tools', 'measure', 'sea', 'calm.cs'), 'utf8');
const r = async (code) => editor.text(await editor.evaluate(code));
const wait = (ms) => new Promise((res) => setTimeout(res, ms));

async function until(world) {
  await editor.until(`return GameClock.World >= ${world.toFixed(1)};`, { seconds: (world / times) * 2 + 120, every: 250 });
}

async function look(toward) {
  const yaw = toward === 'island' ? 'var d = home.centre - at2; float up = 2.5f, pitch = 3f;' : 'var w = CalmWater.Way; var d = -w; float up = 8f, pitch = 7f;';
  await r(`var home = IslandPlan.Home(1); var cam = UnityEngine.Camera.main; var at2 = new UnityEngine.Vector2(cam.transform.position.x, cam.transform.position.z);
${yaw} float yaw = UnityEngine.Mathf.Atan2(d.x, d.y) * UnityEngine.Mathf.Rad2Deg;
cam.transform.SetPositionAndRotation(new UnityEngine.Vector3(at2.x, SeaInScene.Handed.InScene.level + up, at2.y), UnityEngine.Quaternion.Euler(pitch, yaw, 0f)); return 1;`);
}

async function shoot(name) {
  if (!folder) return;
  for (const toward of ['island', 'wind']) {
    await look(toward);
    await editor.frames(3);
    const shot = path.join(folder, `${name}-${toward}.png`);
    if (!(await editor.capture(shot))) console.log(`capture failed: ${name}-${toward}`);
    for (let n = 0; n < 50 && !(existsSync(shot) && statSync(shot).size > 0); n++) await editor.tryEvaluate('return 1;');
  }
  await look('island');
}

try {
  await take('calm.mjs');
  if (folder) mkdirSync(folder, { recursive: true });
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && UnityEngine.Camera.main != null' });
  await r('Castaway.Instance.SkipToVillage(); return 1;');
  await wait(3000);
  const placed = (await r(`var inv = System.Globalization.CultureInfo.InvariantCulture;
var m = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (m != null) m.show = false;
var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.enabled = false;
var helm = UnityEngine.Object.FindFirstObjectByType<Helm>(); if (helm != null) { helm.Aboard(false); if (helm.overview != null) helm.overview.enabled = false; }
var home = IslandPlan.Home(1); var outward = (home.DockHead - home.centre).normalized; var at2 = home.DockHead + outward * ${off}f;
SkyInScene.Handed.InScene.dayByClock = false; SkyInScene.Handed.InScene.SetHour(${hour}f);
var cam = UnityEngine.Camera.main; cam.fieldOfView = 60f; cam.transform.position = new UnityEngine.Vector3(at2.x, SeaInScene.Handed.InScene.level + 2.5f, at2.y);
bool ok = WeatherAhead.CalmIn(1, at2, ${lead}f); double w0 = GameClock.World;
var spells = WeatherKinds.Spells(Calm.Weather, 1, at2, w0, ${lead + 900}.0, Pace.Settings);
GameClock.SetMultiplier(${times}f);
return (ok && spells.Count > 0 ? "1" : "0") + " " + w0.ToString("0.0", inv) + " " + (spells.Count > 0 ? spells[0].comes : double.NaN).ToString("0.0", inv) + " " + (spells.Count > 0 ? spells[0].goes : double.NaN).ToString("0.0", inv) + " " + at2.x.ToString("0", inv) + " " + at2.y.ToString("0", inv);`)).split(' ');
  if (placed[0] !== '1') { console.log('no calm could be brought over the view'); process.exit(1); }
  await look('island');
  const w0 = Number(placed[1]), comes = Number(placed[2]), goes = Number(placed[3]);
  const signs = comes - 240;
  console.log(`the view ${off} m off the dock's head at (${placed[4]}, ${placed[5]}); at ${w0} s of the world's clock a calm brought: the wind dead from ${comes} to ${goes} s, its signs from about ${signs.toFixed(0)} s; the game ${times} times as fast`);
  const moments = [
    ['before', Math.max(w0 + 20, signs - 20)],
    ['coming', comes - 60],
    ['dead', comes + 10],
    ['middle', (comes + goes) / 2],
    ['back-coming', goes - 12],
    ['back', goes + 15],
    ['after', goes + 120],
  ];
  if (filmAt) {
    mkdirSync(filmAt, { recursive: true });
    await until(goes - flag('--film-before', 30));
    await look('wind');
    if (args.includes('--no-probe')) await r('Sky.noProbe = true; return 1;');
    if (args.includes('--no-lightning')) await r('var l = UnityEngine.Object.FindFirstObjectByType<Lightning>(); if (l != null) l.enabled = false; return 1;');
    const seen0 = (await r('var inv = System.Globalization.CultureInfo.InvariantCulture; int n = 0; float near = float.MaxValue, far = 0f; foreach (var kv in Lightning.Seen) { n += kv.Value.count; near = UnityEngine.Mathf.Min(near, kv.Value.distance); far = UnityEngine.Mathf.Max(far, kv.Value.distance); } return n + " " + (n > 0 ? near : 0f).ToString("0", inv) + " " + far.ToString("0", inv);')).split(' ').map(Number);
    await r(`UnityEngine.Object.FindFirstObjectByType<FrameMeter>().Record(@"${filmAt}", ${flag('--film-seconds', 20)}f, 30f); return 1;`);
    await editor.until('return !UnityEngine.Object.FindFirstObjectByType<FrameMeter>().IsRecording;', { seconds: 600, what: 'the film finished' });
    for (const l of filmSummary(readFileSync(path.join(filmAt, 'frames.csv'), 'utf8'))) console.log(l);
    const seen1 = (await r('var inv = System.Globalization.CultureInfo.InvariantCulture; int n = 0; float near = float.MaxValue, far = 0f; foreach (var kv in Lightning.Seen) { n += kv.Value.count; near = UnityEngine.Mathf.Min(near, kv.Value.distance); far = UnityEngine.Mathf.Max(far, kv.Value.distance); } return n + " " + (n > 0 ? near : 0f).ToString("0", inv) + " " + far.ToString("0", inv);')).split(' ').map(Number);
    console.log(`lightning while filming: ${seen1[0] - seen0[0]} flashes (all seen so far: ${seen1[1]} to ${seen1[2]} m off)`);
    console.log(execFileSync(here.python, [path.join(root, 'tools', 'measure', 'sea', 'reflect.py'), 'flash', filmAt, '0.394'], { encoding: 'utf8' }).trim());
    moments.length = 0;
  }
  const pictures = new Set(['coming', 'middle', 'back-coming', 'back']);
  for (const [name, at] of moments) {
    await until(at);
    console.log(`${name.padEnd(12)} ${await r(check)}`);
    if (pictures.has(name)) await shoot(name);
  }
  if (folder) {
    execFileSync(here.python, [path.join(root, 'tools', 'views', 'sheet.py'), folder], { stdio: 'ignore' });
    console.log(path.join(folder, 'sheet.png'));
  }
  await r('Sky.noProbe = false; GameClock.SetMultiplier(1f); Pace.Use(PaceSettings.Default); return 1;').catch(() => { });
  await editor.stopPlay();
  await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }).catch(() => { });
  await editor.autoTick(false);
} catch (e) { editor.fail(e); }
