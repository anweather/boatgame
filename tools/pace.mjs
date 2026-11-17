#!/usr/bin/env node
// The world's pace checked in play (B43): the day's length and the weather's pace on the running game's clock, a storm brought by the weather's start, a save keeping its pace, and a second player at the host's pace. day, storm and save drive Play mode in the open Editor (the whole game run faster by the multiplier); net runs two copies of the build.
import { existsSync, mkdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import * as editor from './lib/editor.mjs';
import { here, startGame, stopGames, setAside, putBack } from './lib/machine.mjs';

const usage = `node tools/pace.mjs day [--times 4]
    a day of 10 minutes and the weather at twice the pace: the sun's height over 1150 s of game time (each sunset and
    sunrise, and the time between), the hours the village's fires are lit and put out, and when the wind at the first
    crossing's middle first reaches wind level 3.9 (the weather tool's answer at the same pace beside it)
node tools/pace.mjs storm [--weather-pace 1] [--times 4]
    the raft taken 32 km off the village across the weather's way, where storms pass, and the weather's start set so the
    next storm there comes in 600 s: when the storm overhead passes 0.5, and how the wind and the waves rose around it
node tools/pace.mjs save
    a pace set, saved, changed and the save loaded: the pace after (the save folder is put back after)
node tools/pace.mjs net <folder> [seconds, default 45]
    two copies of the build, the host at a day of 10 minutes and the weather at twice the pace: the joiner's pace, and
    how far apart the two have the hour and the wind at the same moment of the shared clock`;

const args = process.argv.slice(2);
const mode = args[0];
if (!mode || args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(mode ? 0 : 1); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? Number(args[i + 1]) : d; };
const wait = (ms) => new Promise((r) => setTimeout(r, ms));
const f = (x, n = 1) => (Number.isFinite(x) ? x.toFixed(n) : '-');

const crossing = '0.5f * (IslandPlan.Wreck(1).dockFrom + IslandPlan.Home(1).DockHead)';
const lane = 'IslandPlan.Home(1).DockHead - new UnityEngine.Vector2(WeatherCells.Steering(1).y, -WeatherCells.Steering(1).x) * 32000f';
const raft = 'Boat raft = null; foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.design.awash) raft = b;';

async function startPlay(times) {
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Sky.Instance != null && UnityEngine.Camera.main != null' });
  await editor.evaluate(`GameClock.SetMultiplier(${times}f); return 1;`);
}

async function stopPlay() {
  await editor.evaluate('GameClock.SetMultiplier(1f); Pace.Use(PaceSettings.Default); return 1;').catch(() => { });
  await editor.stopPlay();
  await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }).catch(() => { });
  await editor.autoTick(false);
}

async function sample(expr, until, every = 150) {
  const rows = [];
  for (;;) {
    const v = await editor.tryEvaluate(expr);
    if (typeof v === 'string' && v.length) {
      const row = v.split(' ').map(Number);
      rows.push(row);
      if (row[0] >= until) return rows;
    }
    await wait(every);
  }
}

function crossed(rows, i, level, up) {
  const at = [];
  for (let k = 1; k < rows.length; k++) {
    const a = rows[k - 1], b = rows[k];
    if (up ? a[i] < level && b[i] >= level : a[i] >= level && b[i] < level) at.push(a[0] + (b[0] - a[0]) * (level - a[i]) / (b[i] - a[i]));
  }
  return at;
}

async function day() {
  const times = flag('--times', 4);
  await startPlay(times);
  try {
    const set = await editor.evaluate(`Pace.Use(new PaceSettings { dayMinutes = 10f, startHour = 10f, weatherPace = 2f, weatherStart = 0.0 });
var sky = Sky.Instance; sky.HourShift = 0f;
return Pace.Settings.ToString() + "; the world's clock " + GameClock.World.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture);`);
    console.log(`set: ${set}; the whole game ${times} times as fast`);
    const ahead = editor.text(await editor.evaluate(`return WeatherAhead.FirstReaches(1, ${crossing}, 0.0, 3.9f, Pace.Settings, 7200.0, 1.0).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + " " + WeatherAhead.FirstReaches(1, ${crossing}, 0.0, 3.9f, PaceSettings.Default, 7200.0, 1.0).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture);`)).split(' ').map(Number);
    const rows = await sample(`var sky = Sky.Instance; var v = UnityEngine.Object.FindFirstObjectByType<Village>(); var s = new WeatherCells.Systems();
var c = WeatherAhead.At(1, ${crossing}, GameClock.World, Pace.Settings, sky.HourShift, sky.latitude, s);
var cam = UnityEngine.Camera.main.transform.position; var h = WeatherAhead.At(sky.seed, new UnityEngine.Vector2(cam.x, cam.z), GameClock.World, Pace.Settings, sky.HourShift, sky.latitude, s);
var inv = System.Globalization.CultureInfo.InvariantCulture;
return string.Join(" ", GameClock.World.ToString("0.000", inv), sky.hour.ToString("0.0000", inv), Sky.SunDirection(sky.hour, sky.latitude).y.ToString("0.00000", inv), v != null && v.Lit ? "1" : "0",
  c.strength.ToString("0.0000", inv), Sea.Instance.weather.windStrength.ToString("0.0000", inv), h.strength.ToString("0.0000", inv), GameClock.Now.ToString("0.000", inv));`, 1160);
    const t0 = rows[0][0];
    console.log(`${rows.length} moments from ${f(t0)} s to ${f(rows.at(-1)[0])} s of the world's clock, ${f((rows.at(-1)[0] - t0) / (rows.length - 1), 2)} s apart on average`);
    const sets = crossed(rows, 2, 0, false), rises = crossed(rows, 2, 0, true);
    console.log(`the sun sets at ${sets.map((x) => f(x)).join(', ')} s; rises at ${rises.map((x) => f(x)).join(', ')} s`);
    if (sets.length >= 2) console.log(`a whole day, sunset to sunset: ${f(sets[1] - sets[0], 2)} s of game time (600 wanted)`);
    if (rises.length >= 2) console.log(`a whole day, sunrise to sunrise: ${f(rises[1] - rises[0], 2)} s of game time (600 wanted)`);
    const noon = rows.reduce((b, r) => (r[2] > b[2] ? r : b));
    console.log(`the sun highest at ${f(noon[0])} s, hour ${f(noon[1], 3)}, height ${f(noon[2], 4)}`);
    for (let k = 1; k < rows.length; k++)
      if (rows[k][3] !== rows[k - 1][3]) console.log(`the village's fires ${rows[k][3] ? 'lit' : 'put out'} between hour ${f(rows[k - 1][1], 3)} and ${f(rows[k][1], 3)} (${f(rows[k - 1][0])} to ${f(rows[k][0])} s)`);
    const reach = crossed(rows, 4, 3.9, true);
    console.log(`the wind at the first crossing's middle first reaches wind level 3.9 at ${reach.length ? f(reach[0], 1) : 'never'} s of the world's clock in play; the weather tool at this pace: ${f(ahead[0])} s; at the default pace: ${f(ahead[1])} s (half: ${f(ahead[1] / 2)})`);
    let worst = 0;
    for (const r of rows) worst = Math.max(worst, Math.abs(r[5] - r[6]));
    console.log(`the wind the sea has where the camera is against the weather tool's for the same place and moment: at most ${f(worst, 3)} apart (the sky refreshes it every 0.5 s of game time)`);
    const clock = rows.at(-1)[7] - rows[0][7], world = rows.at(-1)[0] - rows[0][0];
    console.log(`the shared clock ran ${f(clock, 1)} s while the world's ran ${f(world, 1)} s (F5 not used)`);
  } finally { await stopPlay(); }
}

async function storm() {
  const times = flag('--times', 4), pace = flag('--weather-pace', 1);
  await startPlay(times);
  try {
    await editor.evaluate(`${raft} var at = ${lane}; var p = new UnityEngine.Vector3(at.x, 0.3f, at.y);
raft.Anchor.Stow(); raft.Body.position = p; raft.transform.position = p; raft.Body.linearVelocity = UnityEngine.Vector3.zero; raft.Body.angularVelocity = UnityEngine.Vector3.zero;
var q = PaceSettings.Default; q.weatherPace = ${pace}f; Pace.Use(q); return 1;`);
    await wait(4000);
    const set = editor.text(await editor.evaluate(`var cam = UnityEngine.Camera.main.transform.position; var at = new UnityEngine.Vector2(cam.x, cam.z);
var w = GameClock.World; bool ok = WeatherAhead.StormIn(Sky.Instance.seed, at, 600f);
var inv = System.Globalization.CultureInfo.InvariantCulture;
return (ok ? "1" : "0") + " " + w.ToString("0.000", inv) + " " + Pace.Settings.weatherStart.ToString("0.0", inv) + " " + at.x.ToString("0", inv) + " " + at.y.ToString("0", inv);`)).split(' ');
    if (set[0] !== '1') { console.log(`no storm comes over (${set[3]}, ${set[4]}) in the next 48 hours of the weather`); return; }
    const w0 = Number(set[1]);
    console.log(`at ${f(w0)} s of the world's clock, over (${set[3]}, ${set[4]}): the weather's start ${set[2]} s, the weather at ${pace} times; the whole game ${times} times as fast`);
    const rows = await sample(`${raft} var sky = Sky.Instance; var sea = Sea.Instance; var inv = System.Globalization.CultureInfo.InvariantCulture;
var p = raft.transform.position;
return string.Join(" ", GameClock.World.ToString("0.000", inv), sky.Here.storm.ToString("0.0000", inv), sea.weather.windStrength.ToString("0.0000", inv), sea.Waves.SignificantHeight.ToString("0.000", inv), ((new UnityEngine.Vector2(p.x, p.z) - (${lane})).magnitude).ToString("0", inv));`, w0 + 1000);
    const onset = crossed(rows, 1, 0.5, true);
    console.log(`the storm overhead passes 0.5 at ${onset.length ? f(onset[0]) : 'never'} s, ${onset.length ? f(onset[0] - w0) : '-'} s after it was asked for (600 wanted)`);
    if (!onset.length) return;
    const at = (t) => rows.reduce((b, r) => (Math.abs(r[0] - t) < Math.abs(b[0] - t) ? r : b));
    const away = rows.find((r) => r[4] > 1000);
    console.log(`the raft ${at(onset[0])[4]} m from where it was put at the onset; ${away ? `thrown more than 1 km off at ${f(away[0] - onset[0])} s after the onset, ${rows.at(-1)[4]} m by the end` : `at most ${Math.max(...rows.map((r) => r[4]))} m from it throughout`}`);
    console.log('  from the onset   storm  wind level  waves (m)');
    for (let d = -300; d <= 390; d += 30) { const r = at(onset[0] + d); console.log(`  ${String(d).padStart(5)} s        ${f(r[1], 2)}     ${f(r[2], 2)}      ${f(r[3], 2)}`); }
    const span = rows.filter((r) => r[0] >= onset[0] - 300);
    const rise = (i) => {
      const lo = span[0][i], top = span.reduce((b, r) => (r[i] > b[i] ? r : b));
      const pick = (k) => span.find((r) => r[i] >= lo + k * (top[i] - lo));
      return { lo, hi: top[i], peakAt: top[0], t10: pick(0.1)[0], t90: pick(0.9)[0] };
    };
    const w = rise(2), s = rise(3);
    console.log(`the wind rose from ${f(w.lo, 2)} to ${f(w.hi, 2)}: 10% to 90% in ${f(w.t90 - w.t10)} s, highest ${f(w.peakAt - onset[0])} s after the onset`);
    console.log(`the waves rose from ${f(s.lo, 2)} to ${f(s.hi, 2)} m: 10% to 90% in ${f(s.t90 - s.t10)} s, highest ${f(s.peakAt - onset[0])} s after the onset`);
  } finally { await stopPlay(); }
}

async function save() {
  const kept = setAside();
  await startPlay(1);
  try {
    const r = editor.text(await editor.evaluate(`var menu = UnityEngine.Object.FindFirstObjectByType<PauseMenu>();
var made = new PaceSettings { dayMinutes = 10f, startHour = 7f, weatherPace = 2f, weatherStart = 1234.5 };
Pace.Use(made); menu.SaveNow();
var saved = PauseMenu.Parse(System.IO.File.ReadAllText(PauseMenu.SaveFile), out string problem);
Pace.Use(PaceSettings.Default);
return "made with: " + made + " | in the file: " + saved.pace + " | changed to: " + Pace.Settings;`));
    console.log(r.split(' | ').join('\n'));
    await editor.evaluate('UnityEngine.Object.FindFirstObjectByType<PauseMenu>().LoadNow(); return 1;');
    await wait(6000);
    console.log(`after loading: ${editor.text(await editor.evaluate('return Pace.Settings.ToString() + (Pace.Settings.Equals(new PaceSettings { dayMinutes = 10f, startHour = 7f, weatherPace = 2f, weatherStart = 1234.5 }) ? " (the pace it was saved with)" : " (NOT the pace it was saved with)");'))}`);
  } finally {
    await stopPlay();
    putBack(kept);
  }
}

function rowsOf(text) {
  const rows = [];
  for (const l of text.split(/\r?\n/)) {
    const c = /clock=([\d.]+) world=([\d.]+) hour=([\d.]+)/.exec(l);
    const w = /wind toward ([\d.]+) at ([\d.]+)/.exec(l);
    const p = /pace day=([\d.]+) begins=([\d.]+) weather=([\d.]+) from=(-?[\d.]+) weathertime=(-?[\d.]+)/.exec(l);
    const who = /^t=[\d.]+ (host|client) .*?clients=(-?\d+)/.exec(l);
    if (c && w && p && who) rows.push({ who: who[1], clock: +c[1], world: +c[2], hour: +c[3], toward: +w[1], strength: +w[2], pace: p.slice(1, 5).join(' '), weather: +p[5] });
  }
  return rows;
}

async function net() {
  const folder = args[1];
  if (!folder) { console.log(usage); process.exit(1); }
  const run = Number(args[2] ?? 45);
  if (!existsSync(here.game)) { console.log('no build: node tools/build.mjs first'); process.exit(1); }
  const outDir = path.resolve(folder);
  mkdirSync(outDir, { recursive: true });
  for (const n of ['host.txt', 'client.txt', 'host.log', 'client.log']) rmSync(path.join(outDir, n), { force: true });
  const at = (n) => path.join(outDir, n);
  const common = ['-aboard', '-screen-width', '960', '-screen-height', '540', '-screen-fullscreen', '0'];
  const kept = setAside();
  const games = [];
  try {
    games.push(startGame([...common, '-host-local', '-day-minutes', '10', '-weather-pace', '2', '-net-report', at('host.txt'), '-logFile', at('host.log')]));
    await wait(6000);
    games.push(startGame([...common, '-join-address', '127.0.0.1', '-net-report', at('client.txt'), '-logFile', at('client.log')]));
    await wait(run * 1000);
  } finally {
    stopGames(games);
    await wait(1000);
    putBack(kept);
  }
  const read = (n) => (existsSync(at(n)) ? readFileSync(at(n), 'utf8') : '');
  const host = rowsOf(read('host.txt')).filter((r) => r.who === 'host'), client = rowsOf(read('client.txt')).filter((r) => r.who === 'client');
  if (!host.length || !client.length) { console.log(`no report from ${host.length ? 'the joiner' : 'the host'} with the pace in it`); process.exit(1); }
  console.log(`the host's pace: ${host.at(-1).pace}; the joiner's own at its first report: ${client[0].pace}; at its last: ${client.at(-1).pace}`);
  let n = 0, hour = 0, strength = 0, angle = 0, weather = 0, samePace = 0;
  for (const c of client) {
    let h = null;
    for (let i = 0; i + 1 < host.length; i++) {
      const a = host[i], b = host[i + 1];
      if (a.clock <= c.clock && c.clock <= b.clock && b.clock > a.clock) {
        const t = (c.clock - a.clock) / (b.clock - a.clock);
        const turn = ((b.toward - a.toward + 540) % 360) - 180;
        h = { hour: a.hour + (((b.hour - a.hour + 36) % 24) - 12) * t, strength: a.strength + (b.strength - a.strength) * t, toward: a.toward + turn * t, weather: a.weather + (b.weather - a.weather) * t, pace: a.pace };
        break;
      }
    }
    if (!h || c.pace !== h.pace) continue;
    n++;
    hour = Math.max(hour, Math.abs((((c.hour - h.hour) % 24) + 36) % 24 - 12));
    strength = Math.max(strength, Math.abs(c.strength - h.strength));
    angle = Math.max(angle, Math.abs((((c.toward - h.toward) % 360) + 540) % 360 - 180));
    weather = Math.max(weather, Math.abs(c.weather - h.weather));
    samePace++;
  }
  console.log(`${n} moments of the shared clock with the joiner at the host's pace: the hour at most ${f(hour * 60, 2)} minutes of the day apart, the wind at most ${f(angle, 2)} degrees and ${f(strength, 3)} of a wind level apart, the weather's time ${f(weather, 2)} s apart`);
  console.log(`the hour over the run: the host's from ${f(host[0].hour, 3)} to ${f(host.at(-1).hour, 3)} in ${f(host.at(-1).clock - host[0].clock)} s of the shared clock (a day of 10 minutes: 0.04 hours a second)`);
  writeFileSync(at('pace.txt'), `${n} ${hour} ${angle} ${strength} ${weather}\n`);
}

try {
  if (mode === 'day') await day();
  else if (mode === 'storm') await storm();
  else if (mode === 'save') await save();
  else if (mode === 'net') await net();
  else { console.log(usage); process.exit(1); }
} catch (e) { editor.fail(e); }
