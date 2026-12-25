#!/usr/bin/env node
// The world's pace checked in play (B43): the day's length and the weather's pace on the running game's clock, a storm brought by the weather's start, a save keeping its pace, a second player at the host's pace, and the weather's own storms reaching the village (B48). day, storm, village and save drive Play mode in the open Editor (the whole game run faster by the multiplier); net runs two copies of the build.
import { existsSync, mkdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { here, startGame, stopGames, clearEditorSaves, oldGame, playing } from '../../lib/machine.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/weather/pace.mjs day [--times 4]
    a day of 10 minutes and the weather at twice the pace: the sun's height over 1150 s of game time (each sunset and
    sunrise, and the time between), the hours the village's fires are lit and put out, and when the wind at the first
    crossing's middle first reaches wind level 3.9 (the weather tool's answer at the same pace beside it)
node tools/measure/weather/pace.mjs storm [--weather-pace 1] [--times 4]
    the raft taken 32 km off the village across the weather's way, where storms pass, and the weather's start set so the
    next storm there comes in 600 s: when the storm overhead passes 0.5, and how the wind and the waves rose around it
node tools/measure/weather/pace.mjs village [--storms 3] [--lead 600] [--times 4]
    the raft tied at the dock and, for each of the village's first storms of a new world (the weather tool's, with the
    home waters as stormy as anywhere, B55), the
    weather's start set so that storm comes in --lead seconds: when each sign comes in play (cirrus, the high veil,
    the grey veil, the storm's towers in sight, the wind rising) and the storm overhead passes 0.5, against the weather
    tool's forecast for the same settings; and what the storm did to the raft
node tools/measure/weather/pace.mjs sizes [folder] [--lead 900] [--times 4]
    the raft tied at the dock and the village's first light, middling and great storm of a new world (the weather
    tool's, the home waters as stormy as anywhere, B55) each brought --lead seconds on (B50): from then, the coming storm's towers (how tall at its middle) and
    the first of its lightning seen, a picture looking at it 2.5 and 1 minutes before it comes (with a folder), and
    through it the wind level, the highest sea, the rain and how many of its flashes; a table at the end
node tools/measure/weather/pace.mjs seas [folder]
    from the village's dock on a clear day (no storm, no veil overhead, the hour held at 11): the stormy seas' storms
    (B50) in that direction, how many of their towers stand within the sky's drawing range, how far and how tall,
    and with a folder a picture looking that way
node tools/measure/weather/pace.mjs horizon [folder] [--from <s>]
    from the village's dock on a clear day in the home waters (B55: no storm, no veil overhead, the hour held at 11),
    the first storm of middling size or more 10 to 25 km off from --from after the quiet start: how far, which way,
    how tall, how many storms' towers stand within 60 km, and with a folder a picture looking at it
node tools/measure/weather/pace.mjs breeze [--day 3] [--times 4] [--minutes 6] [--out 800] [--dawn] [--land-breeze <level>] [--land-breeze-most <h>] ...
    leaving the village under sail on the land and sea breezes (B61), on a day of light weather (the weather tool's
    first day whose own wind stays under wind level 2 at the dock, or --day): the hour and the weather's start set to
    that day's dawn (6 h), the raft laid untied at the dock's head, bow out, its sail up, nobody rowing, steered for a
    mark 1.5 km out on the way off the island: how far from the dock's head each minute and when it is 1 km off; then
    the same at 14 h; then at 14 h the raft laid --out m off on that way, sail up, steered for the dock's head: when it
    is within 15 m of it; the breeze's settings (--sea-breeze, --land-breeze, --breeze-km, --sea-breeze-from, -most, -to,
    --land-breeze-from, -most, -to) change the pace for the run; --dawn runs only the first
node tools/measure/weather/pace.mjs calm [--lead 420] [--out 1500] [--times 4]
    a calm (B59) in play: the crew landed at the village, the raft laid --out m off the dock's head on the way out,
    its sail up, nobody rowing, steered before the weather's wind, and the weather's start set so the next calm there
    comes --lead seconds on; every 10 s the raft's speed, the wind there (m/s and wind level) and the calm (0 to 1):
    when the wind dies in play against the weather tool's forecast for the same place and settings, how fast the raft
    went before the signs and how long after the wind died it took to slow below 0.2 m/s, and when the wind came back
node tools/measure/weather/pace.mjs calmsave [--lead 40] [--times 4]
    a save and load across a calm (B59): the crew landed at the village, a calm brought over the camera --lead seconds
    on, saved a minute into its dead wind, the pace changed so the calm is gone, the save loaded: the calm and the
    wind where the camera is before saving, after the change and after loading (the save folder is put back after)
node tools/measure/weather/pace.mjs fog [--lead 300] [--times 4]
    a fog (B60) in play: the crew landed at the village, the weather's start set so the next fog where the camera is
    comes --lead seconds on; every moment the fog (0 to 1), how far you can see and the wind's stillness where the
    camera is: when the fog came (0.5) and lifted in play against the weather tool's forecast for the same place and
    settings, when its first sign (the wind falling light) began against the forecast's, and the least seen in it
node tools/measure/weather/pace.mjs fogsave [--lead 40] [--times 4]
    a save and load across a fog (B60): as calmsave, a fog brought over the camera, saved a minute into it, the pace
    changed so it is gone, the save loaded: the fog and how far you see where the camera is before saving, after the
    change and after loading (the save folder is put back after)
node tools/measure/weather/pace.mjs save
    a pace set (with the breezes' settings), saved, changed and the save loaded: the pace after and the breeze at the
    dock's head before saving, after the change and after loading (the save folder is put back after)
node tools/measure/weather/pace.mjs net <folder> [seconds, default 45] [--storm-in <s>] [--calm-in <s>] [--fog-in <s>] [--storm-days <d>] [--home-share <x>]
    two copies of the build, the host at a day of 10 minutes and the weather at twice the pace: the joiner's pace, and
    how far apart the two have the hour, the wind and the storm overhead at the same moment of the shared clock;
    --storm-in has the host bring the next storm over the raft that many seconds after it starts; --storm-days gives
    the host that interval between storms (B50); --home-share gives the host that share of the world's storms in the
    home waters (B55)`;

const args = process.argv.slice(2);
const mode = args[0];
if (!mode || args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(mode ? 0 : 1); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? Number(args[i + 1]) : d; };
const wait = (ms) => new Promise((r) => setTimeout(r, ms));
const f = (x, n = 1) => (Number.isFinite(x) ? x.toFixed(n) : '-');

const crossing = '0.5f * (IslandPlan.Wreck(1).dockFrom + IslandPlan.Home(1).DockHead)';
const lane = 'IslandPlan.Home(1).DockHead - new UnityEngine.Vector2(WeatherCells.Steering(1).y, -WeatherCells.Steering(1).x) * 32000f';
const raft = 'Boat raft = null; foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.IsTheRaft) raft = b;';

async function startPlay(times) {
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && UnityEngine.Camera.main != null' });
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
    const set = await editor.evaluate(`Pace.Use(new PaceSettings { dayMinutes = 10f, startHour = 10f, weatherPace = 2f, weatherStart = 0.0, [Storms.HomeShare] = 1f });
var sky = SkyInScene.Handed.InScene; sky.HourShift = 0f;
return Pace.Settings.ToString() + "; the world's clock " + GameClock.World.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture);`);
    console.log(`set: ${set}; the whole game ${times} times as fast`);
    const ahead = editor.text(await editor.evaluate(`var anywhere = PaceSettings.Default; anywhere[Storms.HomeShare] = 1f; return WeatherAhead.FirstReaches(1, ${crossing}, 0.0, 3.9f, Pace.Settings, 7200.0, 1.0).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + " " + WeatherAhead.FirstReaches(1, ${crossing}, 0.0, 3.9f, anywhere, 7200.0, 1.0).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture);`)).split(' ').map(Number);
    const rows = await sample(`var sky = SkyInScene.Handed.InScene; var v = UnityEngine.Object.FindFirstObjectByType<Village>(); var s = new WeatherCells.Systems();
var c = WeatherAhead.At(1, ${crossing}, GameClock.World, Pace.Settings, sky.HourShift, sky.Latitude, s);
var cam = UnityEngine.Camera.main.transform.position; var h = WeatherAhead.At(sky.seed, new UnityEngine.Vector2(cam.x, cam.z), GameClock.World, Pace.Settings, sky.HourShift, sky.Latitude, s);
var inv = System.Globalization.CultureInfo.InvariantCulture;
return string.Join(" ", GameClock.World.ToString("0.000", inv), sky.hour.ToString("0.0000", inv), Sky.SunDirection(sky.hour, sky.Latitude).y.ToString("0.00000", inv), v != null && v.Lit ? "1" : "0",
  c.strength.ToString("0.0000", inv), SeaInScene.Handed.InScene.weather.windStrength.ToString("0.0000", inv), h.strength.ToString("0.0000", inv), GameClock.Now.ToString("0.000", inv));`, 1160);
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
var w = GameClock.World; bool ok = WeatherAhead.StormIn(SkyInScene.Handed.InScene.seed, at, 600f);
var inv = System.Globalization.CultureInfo.InvariantCulture;
return (ok ? "1" : "0") + " " + w.ToString("0.000", inv) + " " + Pace.Settings.weatherStart.ToString("0.0", inv) + " " + at.x.ToString("0", inv) + " " + at.y.ToString("0", inv);`)).split(' ');
    if (set[0] !== '1') { console.log(`no storm comes over (${set[3]}, ${set[4]}) in the next 48 hours of the weather`); return; }
    const w0 = Number(set[1]);
    console.log(`at ${f(w0)} s of the world's clock, over (${set[3]}, ${set[4]}): the weather's start ${set[2]} s, the weather at ${pace} times; the whole game ${times} times as fast`);
    const rows = await sample(`${raft} var sky = SkyInScene.Handed.InScene; var sea = SeaInScene.Handed.InScene; var inv = System.Globalization.CultureInfo.InvariantCulture;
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

const signs = [['cirrus', 2, 0.4], ['the high veil', 3, 0.4], ['the grey veil', 4, 0.4], ['the storm\'s own towers building', 6, 0.5], ['the wind past wind level 3', 7, 3]];

async function village() {
  const times = flag('--times', 4), count = flag('--storms', 3), lead = flag('--lead', 600);
  await startPlay(times);
  try {
    const found = editor.text(await editor.evaluate(`var inv = System.Globalization.CultureInfo.InvariantCulture;
var anywhere = PaceSettings.Default; anywhere[Storms.HomeShare] = 1f;
var storms = WeatherAhead.Storms(1, IslandPlan.Home(1).DockHead, 0.0, 12 * 3600.0, anywhere);
var r = new System.Text.StringBuilder();
for (int i = 0; i < storms.Count && i < ${count}; i++) r.Append(storms[i].arrives.ToString("0.000", inv)).Append(' ');
return r.ToString().Trim();`, { timeoutSeconds: 600 })).split(' ').map(Number);
    console.log(`the village's first ${found.length} storms in a new world (the weather tool, the default pace): ${found.map((x) => `${f(x)} s (${f(x / 3600, 2)} h)`).join(', ')}`);
    await editor.evaluate(`Castaway.Instance.SkipToVillage(); return 1;`);
    await wait(3000);
    const tied = editor.text(await editor.evaluate(`${raft} var inv = System.Globalization.CultureInfo.InvariantCulture;
Bollard best = null; float d = float.MaxValue; var bow = raft.transform.TransformPoint(raft.Gear.PainterCleat);
foreach (var post in Bollard.All) { float e = (post.Top - bow).magnitude; if (e < d) { d = e; best = post; } }
var flat = new UnityEngine.Vector3(bow.x - best.Top.x, 0f, bow.z - best.Top.z);
var shift = new UnityEngine.Vector3(best.Top.x, bow.y, best.Top.z) + flat.normalized * 3f - bow;
var p = raft.Body.position + shift; raft.Body.position = p; raft.transform.position = p; raft.Body.linearVelocity = UnityEngine.Vector3.zero; raft.Body.angularVelocity = UnityEngine.Vector3.zero;

raft.Afloat.MakeFast(best, 3f);
return best.Index + " " + (best.Top - raft.transform.TransformPoint(raft.Gear.PainterCleat)).magnitude.ToString("0.0", inv);`)).split(' ');
    console.log(`the raft made fast to post ${tied[0]} on 3 m of line, its bow ${tied[1]} m from it, the sail down; the whole game ${times} times as fast`);
    await wait(4000);
    const results = [];
    for (let k = 0; k < found.length; k++) {
      const set = editor.text(await editor.evaluate(`var inv = System.Globalization.CultureInfo.InvariantCulture; var w = GameClock.World;
var q = PaceSettings.Default; q[Storms.HomeShare] = 1f; q.weatherStart = ${found[k]} - (w + ${lead}); Pace.Use(q);
var cam = UnityEngine.Camera.main.transform.position; var at = new UnityEngine.Vector2(cam.x, cam.z);
var here = WeatherAhead.Storms(1, at, w, ${lead} + 1200.0, Pace.Settings);
var dock = WeatherAhead.Storms(1, IslandPlan.Home(1).DockHead, w, ${lead} + 1200.0, Pace.Settings);
long si = 0, sj = 0; if (here.Count > 0) { var ss = new WeatherCells.Systems(); WeatherCells.Now(1, Pace.Settings.Weather(here[0].arrives + 1.0), Pace.Settings, at, ss, 1000f); Storms.Strongest(at, ss, out si, out sj); }
return string.Join(" ", w.ToString("0.000", inv), Pace.Settings.weatherStart.ToString("0.000", inv), here.Count > 0 ? here[0].arrives.ToString("0.000", inv) : "NaN", dock.Count > 0 ? dock[0].arrives.ToString("0.000", inv) : "NaN", at.x.ToString("0.0", inv), at.y.ToString("0.0", inv), si, sj);`)).split(' ').map(Number);
      const [w0, start, forecastHere, forecastDock] = set;
      console.log(`\nstorm ${k + 1}: at ${f(w0)} s of the world's clock the weather's start set to ${f(start, 3)} s; the forecast for the camera's place (${set[4]}, ${set[5]}): a storm overhead at ${f(forecastHere)} s, ${f(forecastHere - w0)} s on; for the dock's head ${f(forecastDock)} s`);
      console.log(`  the tool, to check it: node tools/measure/weather/weather.mjs village --from ${f(w0, 3)} --weather-start ${f(start, 3)} --hours ${f((lead + 600) / 3600, 2)}`);
      const rows = await sample(`${raft} var sky = SkyInScene.Handed.InScene; var sea = SeaInScene.Handed.InScene; var inv = System.Globalization.CultureInfo.InvariantCulture; var h = sky.Here;
var cam = UnityEngine.Camera.main.transform.position; var at = new UnityEngine.Vector2(cam.x, cam.z); var sys = sky.Systems; float near = 1e9f;
if (Storms.SiteAt(${set[6]}, ${set[7]}, sys, out var own) && own.towers >= 0.3f) near = UnityEngine.Mathf.Min(near, (own.at - at).magnitude);
float tilt = UnityEngine.Vector3.Angle(raft.transform.up, UnityEngine.Vector3.up);
float off = raft.Afloat.TiedTo != null ? (raft.Afloat.TiedTo.Top - raft.transform.TransformPoint(raft.Gear.PainterCleat)).magnitude : -1f;
return string.Join(" ", GameClock.World.ToString("0.000", inv), h.storm.ToString("0.0000", inv), h.cirrus.ToString("0.000", inv), h.high.ToString("0.000", inv), h.mid.ToString("0.000", inv), h.tops.ToString("0.000", inv),
  near < 1e8f ? "1" : "0", sea.weather.windStrength.ToString("0.000", inv), tilt.ToString("0.0", inv), off.ToString("0.00", inv), Sailor.Mine != null && Sailor.Mine.boat == raft ? "1" : "0", sea.Waves.SignificantHeight.ToString("0.00", inv), (near / 1000f).ToString("0.0", inv));`, w0 + lead + 420);
      const onset = crossed(rows, 1, 0.5, true);
      const arrived = onset.length ? onset[0] : NaN;
      console.log(`  in play: the storm overhead passes 0.5 at ${f(arrived)} s (${f(arrived - w0)} s on): ${f(arrived - forecastHere)} s from the forecast for the camera's place`);
      const before = rows.filter((r) => r[0] <= arrived);
      const firsts = [];
      for (const [name, i, level] of signs) {
        const start0 = before.length && before[0][i] >= level;
        const up = crossed(before, i, level, true);
        const t = start0 ? before[0][0] : up.length ? up[0] : NaN;
        firsts.push(t);
        console.log(`  ${name.padEnd(34)} ${start0 ? 'already at the start,' : Number.isFinite(t) ? `from ${f(t)} s,` : 'not before the storm'} ${Number.isFinite(t) ? `${f((arrived - t) / 60, 1)} min before the storm` : ''}`);
      }
      const order = firsts.slice(1, 4);
      const inOrder = order.every((t, i) => i === 0 || (Number.isFinite(t) && Number.isFinite(order[i - 1]) && order[i - 1] <= t));
      const firstSign = Math.min(...firsts.filter(Number.isFinite));
      console.log(`  the high veil, the grey veil, the towers: ${inOrder ? 'in that order' : 'NOT in that order'}; from the first sign to the storm overhead ${f((arrived - firstSign) / 60, 1)} min`);
      const after = rows.filter((r) => r[0] >= arrived - 60);
      const top = (i) => Math.max(...after.map((r) => r[i]));
      const lost = after.find((r) => r[10] === 0);
      console.log(`  through the storm (from a minute before it to 7 min after): the wind up to wind level ${f(top(7), 2)}, waves up to ${f(top(11), 2)} m, the raft tipped up to ${f(top(8), 1)} deg, its bow up to ${f(top(9), 2)} m from the post${after.some((r) => r[9] < 0) ? ', the line let go' : ''}, ${lost ? `the player off it at ${f(lost[0] - arrived)} s` : 'the player aboard throughout'}`);
      results.push({ arrived, forecastHere, firstSign });
    }
    console.log(`\nthe forecast against play: ${results.map((r) => f(r.arrived - r.forecastHere)).join(', ')} s`);
  } finally { await stopPlay(); }
}

async function tieAtTheDock() {
  await editor.evaluate(`Castaway.Instance.SkipToVillage(); return 1;`);
  await wait(3000);
  const tied = editor.text(await editor.evaluate(`${raft} var inv = System.Globalization.CultureInfo.InvariantCulture;
Bollard best = null; float d = float.MaxValue; var bow = raft.transform.TransformPoint(raft.Gear.PainterCleat);
foreach (var post in Bollard.All) { float e = (post.Top - bow).magnitude; if (e < d) { d = e; best = post; } }
var flat = new UnityEngine.Vector3(bow.x - best.Top.x, 0f, bow.z - best.Top.z);
var shift = new UnityEngine.Vector3(best.Top.x, bow.y, best.Top.z) + flat.normalized * 3f - bow;
var p = raft.Body.position + shift; raft.Body.position = p; raft.transform.position = p; raft.Body.linearVelocity = UnityEngine.Vector3.zero; raft.Body.angularVelocity = UnityEngine.Vector3.zero;
raft.Afloat.MakeFast(best, 3f);
return best.Index + " " + (best.Top - raft.transform.TransformPoint(raft.Gear.PainterCleat)).magnitude.ToString("0.0", inv);`)).split(' ');
  await wait(4000);
  return tied;
}

async function sizes() {
  const times = flag('--times', 4), lead = flag('--lead', 900);
  const folder = args[1] && !args[1].startsWith('--') ? path.resolve(args[1]) : null;
  if (folder) mkdirSync(folder, { recursive: true });
  await startPlay(times);
  const table = [];
  try {
    const found = editor.text(await editor.evaluate(`var inv = System.Globalization.CultureInfo.InvariantCulture;
var anywhere = PaceSettings.Default; anywhere[Storms.HomeShare] = 1f;
var storms = WeatherAhead.Storms(1, IslandPlan.Home(1).DockHead, 0.0, 12 * 3600.0, anywhere);
string light = null, middling = null, great = null;
foreach (var st in storms)
{
    string k = Storms.Kind(st.size), v = st.arrives.ToString("0.000", inv) + ":" + st.size.ToString("0.000", inv) + ":" + (st.leaves - st.arrives).ToString("0.0", inv);
    if (k == "light" && light == null) light = v; else if (k == "middling" && middling == null) middling = v; else if (k == "great" && great == null) great = v;
}
return light + " " + middling + " " + great;`, { timeoutSeconds: 600 })).split(' ').map((x) => x.split(':').map(Number));
    const tied = await tieAtTheDock();
    console.log(`the raft made fast to post ${tied[0]} on 3 m of line, its bow ${tied[1]} m from it, the sail down; the whole game ${times} times as fast`);
    const names = ['light', 'middling', 'great'];
    for (let k = 0; k < 3; k++) {
      const [arrivesNew, size, overhead] = found[k];
      const set = editor.text(await editor.evaluate(`var inv = System.Globalization.CultureInfo.InvariantCulture; var w = GameClock.World;
var q = PaceSettings.Default; q[Storms.HomeShare] = 1f; q.weatherStart = ${arrivesNew} - (w + ${lead}); Pace.Use(q);
var cam = UnityEngine.Camera.main.transform.position; var at = new UnityEngine.Vector2(cam.x, cam.z);
var here = WeatherAhead.Storms(1, at, w, ${lead} + 1200.0, Pace.Settings);
double arrives = here.Count > 0 ? here[0].arrives : double.NaN;
var ss = new WeatherCells.Systems(); WeatherCells.Now(1, Pace.Settings.Weather(arrives + 1.0), Pace.Settings, at, ss, 1000f);
Storms.Strongest(at, ss, out long si, out long sj); Storms.SiteAt(si, sj, ss, out var site);
return string.Join(" ", w.ToString("0.000", inv), arrives.ToString("0.000", inv), si, sj, site.key, site.at.x.ToString("0.0", inv), site.at.y.ToString("0.0", inv), (site.at - at).magnitude.ToString("0", inv), here.Count > 0 ? here[0].size.ToString("0.000", inv) : "NaN");`)).split(' ').map(Number);
      const [w0, arrives, si, sj, key, sx, sz, away, sizeHere] = set;
      console.log(`\nthe ${names[k]} storm (size ${f(size, 2)}; ${f(sizeHere, 2)} over the raft): brought to ${f(arrives - w0)} s on, its site ${f(away / 1000, 1)} km off at (${sx}, ${sz})`);
      const row = `${raft} var sky = SkyInScene.Handed.InScene; var sea = SeaInScene.Handed.InScene; var inv = System.Globalization.CultureInfo.InvariantCulture; var h = sky.Here;
var mid = sky.WeatherAt(new UnityEngine.Vector2(${sx}f, ${sz}f));
Lightning.Seen.TryGetValue(${key}, out var fl);
return string.Join(" ", GameClock.World.ToString("0.000", inv), h.storm.ToString("0.000", inv), sea.weather.windStrength.ToString("0.000", inv), sea.Waves.SignificantHeight.ToString("0.00", inv), h.Rain.ToString("0.000", inv),
  fl.count, fl.count > 0 ? fl.first.ToString("0.0", inv) : "NaN", fl.count > 0 ? fl.distance.ToString("0", inv) : "NaN", mid.tops.ToString("0.000", inv), mid.storm.ToString("0.000", inv));`;
      const rows = [];
      if (folder) {
        await editor.evaluate(`${raft} Sailor.Mine.TestTake(null, UnityEngine.Vector2.zero); Sailor.Mine.TestLook(() => new UnityEngine.Vector3(${sx}f, 2500f, ${sz}f)); return 1;`);
        for (const before of [150, 60]) {
          rows.push(...await sample(row, arrives - before));
          const name = path.join(folder, `${names[k]}-${before}s-before.png`);
          await editor.capture(name);
          console.log(`  ${path.basename(name)}: looking at its site ${f(before / 60, 1)} min before it comes`);
        }
      }
      rows.push(...await sample(row, arrives + overhead + 300));
      const at = (t) => rows.find((r) => r[0] >= t) ?? rows.at(-1);
      const towers = [900, 600, 300, 120, 0].map((b) => `${f(b / 60, 0)} min before ${f(at(arrives - b)[8], 2)}`).join(', ');
      const through = rows.filter((r) => r[0] >= arrives - 60);
      const top = (i) => Math.max(...through.map((r) => r[i]));
      const last = rows.at(-1);
      const firstFlash = last[6];
      console.log(`  the towers at its middle (how tall, 0 to 1): ${towers}`);
      console.log(`  its first lightning seen: ${Number.isFinite(firstFlash) ? `${f((arrives - firstFlash) / 60, 1)} min before it came overhead` : 'none'}; its flashes in all ${last[5]}`);
      console.log(`  through it: the wind up to wind level ${f(top(2), 2)}, the sea up to ${f(top(3), 2)} m, the rain up to ${f(top(4), 2)}`);
      table.push({ name: names[k], size, wind: top(2), sea: top(3), rain: top(4), flashes: last[5], first: Number.isFinite(firstFlash) ? (arrives - firstFlash) / 60 : NaN, tops: Math.max(...rows.filter((r) => r[0] <= arrives).map((r) => r[8])) });
    }
    console.log('\nthe three side by side:');
    console.log('  storm      size   wind level   highest sea (m)   rain   flashes   first lightning (min before)   tallest towers before it');
    for (const r of table) console.log(`  ${r.name.padEnd(9)}  ${f(r.size, 2).padStart(4)}   ${f(r.wind, 2).padStart(10)}   ${f(r.sea, 2).padStart(15)}   ${f(r.rain, 2).padStart(4)}   ${String(r.flashes).padStart(7)}   ${(Number.isFinite(r.first) ? f(r.first, 1) : 'none').padStart(28)}   ${f(r.tops, 2).padStart(24)}`);
  } finally { await stopPlay(); }
}

async function seas() {
  const folder = args[1] && !args[1].startsWith('--') ? path.resolve(args[1]) : null;
  if (folder) mkdirSync(folder, { recursive: true });
  await startPlay(1);
  try {
    await editor.evaluate(`Castaway.Instance.SkipToVillage(); return 1;`);
    await wait(3000);
    const set = editor.text(await editor.evaluate(`var inv = System.Globalization.CultureInfo.InvariantCulture; var w = GameClock.World;
var pace = PaceSettings.Default; var dock = IslandPlan.Home(1).DockHead; var s = new WeatherCells.Systems();
double clear = double.NaN;
for (double t = Storms.QuietSeconds(pace) + 600.0; t < 40000.0 && double.IsNaN(clear); t += 30.0)
{
    WeatherCells.Now(1, t, pace, dock, s, 1000f);
    var l = WeatherCells.At(1, dock, UnityEngine.Vector2.zero, s);
    if (l.storm > 0.01f || l.high > 0.2f || l.mid > 0.2f || l.cirrus > 0.35f || l.rainSheet > 0.1f || l.stratus > 0.2f) continue;
    var middle = Storms.SeasMiddle(1, pace); WeatherCells.Now(1, t, pace, middle, s, 1000f);
    if (WeatherCells.At(1, middle, UnityEngine.Vector2.zero, s).storm >= 0.5f) clear = t;
}
var q = pace; q.weatherStart = clear - (w + 20.0); Pace.Use(q); SkyInScene.Handed.InScene.SetHour(11f);
return string.Join(" ", w.ToString("0.0", inv), clear.ToString("0.0", inv));`, { timeoutSeconds: 600 })).split(' ').map(Number);
    console.log(`a clear moment at the dock with a storm over the stormy seas' middle: ${f(set[1])} s into the seed's weather, brought to 20 s on; the hour held at 11`);
    await editor.until(`return GameClock.World >= ${set[0] + 25};`, { seconds: 120, every: 100 });
    await wait(3000);
    const r = editor.text(await editor.evaluate(`var inv = System.Globalization.CultureInfo.InvariantCulture; var sky = SkyInScene.Handed.InScene; var sys = sky.Systems; var pace = Pace.Settings;
var cam = UnityEngine.Camera.main.transform.position; var at = new UnityEngine.Vector2(cam.x, cam.z);
var middle = Storms.SeasMiddle(1, pace); var way = (middle - at).normalized; var h = sky.Here;
int towers = 0, storming = 0; float nearest = 1e9f, farthest = 0f, tallest = 0f;
for (int i = 0; i < Storms.Count(sys); i++)
{
    var site = sys.sites[i];
    if (Storms.Seas(site.at, middle, pace) <= 0f || site.towers < 0.3f) continue;
    var d = site.at - at;
    if (UnityEngine.Mathf.Abs(d.x) > Sky.MapSize * 0.5f || UnityEngine.Mathf.Abs(d.y) > Sky.MapSize * 0.5f) continue;
    towers++; if (site.storm >= 0.5f) storming++;
    nearest = UnityEngine.Mathf.Min(nearest, d.magnitude); farthest = UnityEngine.Mathf.Max(farthest, d.magnitude);
    tallest = UnityEngine.Mathf.Max(tallest, sky.WeatherAt(site.at).tops);
}
float bearing = UnityEngine.Mathf.Repeat(UnityEngine.Mathf.Atan2(way.x, way.y) * UnityEngine.Mathf.Rad2Deg, 360f);
return string.Join("|", (middle - at).magnitude.ToString("0", inv), bearing.ToString("0", inv), towers, storming, nearest.ToString("0", inv), farthest.ToString("0", inv), tallest.ToString("0.00", inv),
  h.storm.ToString("0.00", inv), h.high.ToString("0.00", inv), h.mid.ToString("0.00", inv), h.cirrus.ToString("0.00", inv), middle.x.ToString("0", inv), middle.y.ToString("0", inv));`)).split('|');
    console.log(`the stormy seas' middle ${f(Number(r[0]) / 1000, 1)} km off, bearing ${r[1]} deg; overhead at the dock: storm ${r[7]}, high veil ${r[8]}, grey veil ${r[9]}, cirrus ${r[10]}`);
    console.log(`its storms' towers within the sky's drawing range (60 km each way): ${r[2]} (${r[3]} of them storming), ${f(Number(r[4]) / 1000, 1)} to ${f(Number(r[5]) / 1000, 1)} km off, the tallest ${r[6]} of the sky`);
    if (folder) {
      await editor.evaluate(`${raft} Sailor.Mine.TestTake(null, UnityEngine.Vector2.zero); Sailor.Mine.TestLook(() => new UnityEngine.Vector3(${r[11]}f, 1800f, ${r[12]}f)); return 1;`);
      await wait(4000);
      const name = path.join(folder, 'stormy-seas-from-the-village.png');
      await editor.capture(name);
      console.log(`picture: ${name}`);
    }
  } finally { await stopPlay(); }
}

async function horizon() {
  const folder = args[1] && !args[1].startsWith('--') ? path.resolve(args[1]) : null;
  if (folder) mkdirSync(folder, { recursive: true });
  const from = flag('--from', 0);
  await startPlay(1);
  try {
    await editor.evaluate(`Castaway.Instance.SkipToVillage(); return 1;`);
    await wait(3000);
    const set = editor.text(await editor.evaluate(`var inv = System.Globalization.CultureInfo.InvariantCulture; var w = GameClock.World;
var pace = PaceSettings.Default; var dock = IslandPlan.Home(1).DockHead; var s = new WeatherCells.Systems(); var all = new WeatherCells.Systems();
double clear = double.NaN; UnityEngine.Vector2 at = UnityEngine.Vector2.zero;
for (double t = Storms.QuietSeconds(pace) + ${from}; t < Storms.QuietSeconds(pace) + ${from} + 40000.0 && double.IsNaN(clear); t += 30.0)
{
    WeatherCells.Now(1, t, pace, dock, s, 1000f);
    var l = WeatherCells.At(1, dock, UnityEngine.Vector2.zero, s);
    if (l.storm > 0.01f || l.high > 0.2f || l.mid > 0.2f || l.cirrus > 0.35f || l.rainSheet > 0.1f || l.stratus > 0.2f) continue;
    Storms.Gather(1, t, pace, dock, 30000f, all);
    for (int k = 0; k < Storms.Count(all); k++)
    {
        var site = all.sites[k]; float d = (site.at - dock).magnitude;
        if (site.storm >= 0.5f && site.size >= 1f / 3f && d >= 10000f && d <= 25000f) { clear = t; at = site.at; break; }
    }
}
var q = pace; q.weatherStart = clear - (w + 20.0); Pace.Use(q); SkyInScene.Handed.InScene.SetHour(11f);
return string.Join(" ", w.ToString("0.0", inv), clear.ToString("0.0", inv), at.x.ToString("0", inv), at.y.ToString("0", inv));`, { timeoutSeconds: 600 })).split(' ').map(Number);
    if (!Number.isFinite(set[1])) { console.log('no clear moment at the dock with a storm 10 to 25 km off'); return; }
    console.log(`a clear moment at the dock with a storm 10 to 25 km off: ${f(set[1])} s into the seed's weather, brought to 20 s on; the hour held at 11`);
    await editor.until(`return GameClock.World >= ${set[0] + 25};`, { seconds: 120, every: 100 });
    await wait(3000);
    const r = editor.text(await editor.evaluate(`var inv = System.Globalization.CultureInfo.InvariantCulture; var sky = SkyInScene.Handed.InScene; var sys = sky.Systems;
var cam = UnityEngine.Camera.main.transform.position; var at = new UnityEngine.Vector2(cam.x, cam.z); var h = sky.Here;
var storm = new UnityEngine.Vector2(${set[2]}f, ${set[3]}f); var d = storm - at; var mid = sky.WeatherAt(storm);
int towers = 0; for (int i = 0; i < Storms.Count(sys); i++) { var site = sys.sites[i]; if (site.towers >= 0.3f && (site.at - at).magnitude <= 60000f) towers++; }
return string.Join("|", (d.magnitude / 1000f).ToString("0.0", inv), UnityEngine.Mathf.Repeat(UnityEngine.Mathf.Atan2(d.x, d.y) * UnityEngine.Mathf.Rad2Deg, 360f).ToString("0", inv), mid.storm.ToString("0.00", inv), mid.tops.ToString("0.00", inv), towers,
  h.storm.ToString("0.00", inv), h.high.ToString("0.00", inv), h.mid.ToString("0.00", inv), h.cirrus.ToString("0.00", inv), SeaInScene.Handed.InScene.weather.windStrength.ToString("0.00", inv));`)).split('|');
    console.log(`the storm ${r[0]} km off, bearing ${r[1]} deg: storm ${r[2]} at its middle, its towers ${r[3]} of the sky; ${r[4]} storms' towers within 60 km; overhead at the dock: storm ${r[5]}, high veil ${r[6]}, grey veil ${r[7]}, cirrus ${r[8]}, the wind level ${r[9]}`);
    if (folder) {
      await editor.evaluate(`${raft} Sailor.Mine.TestTake(null, UnityEngine.Vector2.zero); Sailor.Mine.TestLook(() => new UnityEngine.Vector3(${set[2]}f, 1500f, ${set[3]}f)); return 1;`);
      await wait(4000);
      const name = path.join(folder, 'a-storm-on-the-horizon-from-the-dock.png');
      await editor.capture(name);
      console.log(`picture: ${name}`);
    }
  } finally { await stopPlay(); }
}

const breezeSettings = ['--sea-breeze', '--land-breeze', '--breeze-km', '--sea-breeze-from', '--sea-breeze-most', '--sea-breeze-to', '--land-breeze-from', '--land-breeze-most', '--land-breeze-to'];
const breezeFlags = () => breezeSettings.filter((k) => Number.isFinite(flag(k, NaN))).map((k) => `q[WeatherKinds.ByFlag("${k.slice(1)}")] = ${flag(k, NaN)}f;`).join(' ');

async function breezeRun(label, hour, day, start, times, minutes) {
  const set = editor.text(await editor.evaluate(`var inv = System.Globalization.CultureInfo.InvariantCulture; var w = GameClock.World;
var q = Pace.Settings; ${breezeFlags()} double target = WeatherAhead.DayBegins(${day}, PaceSettings.Default) + ${hour} * PaceSettings.Default.DaySeconds / 24.0;
q.weatherStart = target - w * q.weatherPace; Pace.Use(q);
var sky = SkyInScene.Handed.InScene; sky.HourShift = 0f; sky.HourShift = UnityEngine.Mathf.Repeat(${hour}f - Pace.Settings.HourAt(w, 0f), 24f);
return w.ToString("0.000", inv) + " " + Pace.Settings.HourAt(w, sky.HourShift).ToString("0.00", inv);`)).split(' ').map(Number);
  await wait(1500);
  const placed = editor.text(await editor.evaluate(`${raft} var inv = System.Globalization.CultureInfo.InvariantCulture;
var home = IslandPlan.Home(1); var outward = (home.DockHead - home.centre).normalized; var way = new UnityEngine.Vector3(outward.x, 0f, outward.y);
var head = new UnityEngine.Vector3(home.DockHead.x, raft.transform.position.y, home.DockHead.y);
var at = head + way * (${start} + 6f); var turned = UnityEngine.Quaternion.LookRotation(${start} > 0 ? -way : way, UnityEngine.Vector3.up);
raft.Anchor.Stow(); raft.Body.position = at; raft.Body.rotation = turned; raft.transform.SetPositionAndRotation(at, turned);
if (raft.TryGetComponent(out NetBoat shared)) shared.Jump(at, turned);
raft.Body.linearVelocity = UnityEngine.Vector3.zero; raft.Body.angularVelocity = UnityEngine.Vector3.zero;
raft.Sail.set = 1f; raft.row = 0f;
var probe = Probe.Instance; probe.Begin("${label}", ${start} > 0 ? -way : way);
var mark = ${start} > 0 ? head : head + way * 1500f; probe.SteerTo(mark); probe.ArriveWithin = ${start} > 0 ? 15f : 0f; probe.Hurry(${times}f, ${minutes * 60}f);
return GameClock.World.ToString("0.000", inv);`)).split(' ').map(Number);
  const w0 = placed[0];
  const rows = await sample(`${raft} var inv = System.Globalization.CultureInfo.InvariantCulture; var home = IslandPlan.Home(1); var p = raft.transform.position;
bool done = Probe.Instance.Finished; raft.row = 0f;
var sea = SeaInScene.Handed.InScene; var b = SkyInScene.Handed.InScene.BreezeHere;
return string.Join(" ", (GameClock.World - ${w0}).ToString("0.00", inv), (new UnityEngine.Vector2(p.x, p.z) - home.DockHead).magnitude.ToString("0.0", inv), SkyInScene.Handed.InScene.hour.ToString("0.00", inv),
  sea.weather.windStrength.ToString("0.000", inv), UnityEngine.Mathf.Repeat(UnityEngine.Mathf.Atan2(sea.weather.windToward.x, sea.weather.windToward.y) * UnityEngine.Mathf.Rad2Deg, 360f).ToString("0", inv),
  (raft.Afloat.Aground ? 1 : 0), done ? 1 : 0, Sailor.Mine != null && Sailor.Mine.boat == raft ? 1 : 0, WeatherCells.Strength(b.breeze.magnitude).ToString("0.00", inv));`, minutes * 60, 250);
  const report = editor.text(await editor.evaluate('return Probe.Instance.Report();'));
  return { set, rows, report };
}

async function breeze() {
  const times = flag('--times', 4), minutes = flag('--minutes', 6), out = flag('--out', 800);
  await startPlay(times);
  try {
    let day = flag('--day', NaN);
    if (!Number.isFinite(day)) day = Number(editor.text(await editor.evaluate('return WeatherAhead.FindDay(1, IslandPlan.Home(1).DockHead, PaceSettings.Default, 1, 400, true).ToString();', { timeoutSeconds: 900 })));
    console.log(`day ${day} of the pace (light weather at the dock); the whole game ${times} times as fast`);
    await editor.evaluate('Castaway.Instance.SkipToVillage(); return 1;');
    await wait(3000);
    const say = (r, what) => {
      const { rows } = r;
      const kmAt = rows.find((x) => x[1] >= 1000);
      console.log(`\n${what}: the hour ${f(r.set[1], 2)} at the start`);
      for (let m = 0; m <= minutes; m++) {
        const x = rows.reduce((b, y) => (Math.abs(y[0] - m * 60) < Math.abs(b[0] - m * 60) ? y : b));
        console.log(`  ${String(m).padStart(2)} min (${f(x[0], 0)} s): ${f(x[1], 0).padStart(5)} m from the dock's head, the hour ${f(x[2], 2)}, the wind toward ${f(x[4], 0)} at wind level ${f(x[3], 2)} (the breeze alone ${f(x[8], 2)})${x[5] ? ', aground' : ''}${x[7] ? '' : ', the player NOT aboard'}`);
      }
      const far = Math.max(...rows.map((x) => x[1]));
      return { kmAt: kmAt ? kmAt[0] : NaN, far, last: rows.at(-1)[1], near: Math.min(...rows.map((x) => x[1])) };
    };
    const dawn = say(await breezeRun('leaving at dawn', 6, day, 0, times, minutes), 'at dawn, untied at the dock, sail up, nobody rowing');
    console.log(`  1 km from the dock's head ${Number.isFinite(dawn.kmAt) ? `after ${f(dawn.kmAt / 60, 2)} min` : `not reached in ${minutes} min (at most ${f(dawn.far, 0)} m)`}`);
    if (args.includes('--dawn')) return;
    await editor.evaluate('Castaway.Instance.SkipToVillage(); return 1;');
    await wait(3000);
    const noon = say(await breezeRun('leaving in the afternoon', 14, day, 0, times, minutes), 'at 14 h, the same');
    console.log(`  1 km from the dock's head ${Number.isFinite(noon.kmAt) ? `after ${f(noon.kmAt / 60, 2)} min` : `not reached in ${minutes} min (at most ${f(noon.far, 0)} m, ${f(noon.last, 0)} m at the end)`}`);
    await editor.evaluate('Castaway.Instance.SkipToVillage(); return 1;');
    await wait(3000);
    const home = await breezeRun('sailing in in the afternoon', 14, day, out, times, minutes);
    const inn = say(home, `at 14 h, laid ${out} m off, sail up, steered for the dock's head`);
    console.log(`  ${home.report}`);
    console.log(`  the nearest to the dock's head ${f(inn.near, 0)} m`);
  } finally { await stopPlay(); }
}

async function calmsave() {
  const times = flag('--times', 4), lead = flag('--lead', 40);
  clearEditorSaves();
  await startPlay(times);
  try {
    await editor.evaluate('Castaway.Instance.SkipToVillage(); return 1;');
    await wait(3000);
    const here = 'var inv = System.Globalization.CultureInfo.InvariantCulture; var sky = SkyInScene.Handed.InScene;';
    const now = `${here} return string.Join(" ", GameClock.World.ToString("0.000", inv), sky.CalmHere.ToString("0.000", inv), sky.WindHere.magnitude.ToString("0.000", inv), Pace.Settings.weatherStart.ToString("0.0", inv));`;
    const placed = editor.text(await editor.evaluate(`${here} var eye = UnityEngine.Camera.main.transform.position; var at = new UnityEngine.Vector2(eye.x, eye.z);
bool ok = WeatherAhead.CalmIn(1, at, ${lead}f); double w0 = GameClock.World;
var spells = WeatherKinds.Spells(Calm.Weather, 1, at, w0, ${lead + 900}.0, Pace.Settings);
return (ok && spells.Count > 0 ? "1" : "0") + " " + w0.ToString("0.000", inv) + " " + (spells.Count > 0 ? spells[0].comes : double.NaN).ToString("0.0", inv) + " " + (spells.Count > 0 ? spells[0].goes : double.NaN).ToString("0.0", inv);`)).split(' ');
    if (placed[0] !== '1') { console.log('no calm could be brought over the camera'); return; }
    const comes = Number(placed[2]), goes = Number(placed[3]);
    console.log(`a calm brought over the camera: the forecast's dead wind from ${f(comes)} to ${f(goes)} s of the world's clock (now ${placed[1]})`);
    await sample(now, comes + 60, 200);
    const row = (v) => { const [w, c, wind, start] = editor.text(v).split(' '); return `at ${w} s the calm ${c}, the wind ${wind} m/s, the weather's start ${start} s`; };
    console.log(`before saving: ${row(await editor.evaluate(now))}`);
    await editor.evaluate('UnityEngine.Object.FindFirstObjectByType<PauseMenu>().SaveNow(); return 1;');
    console.log(`saved; the file's pace: ${editor.text(await editor.evaluate('var saved = SaveGame.Parse(System.IO.File.ReadAllText(PauseMenu.SaveFile), PauseMenu.Format, out string problem); return saved.pace.weatherStart.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + " s weather start";'))}`);
    await editor.evaluate('Pace.Use(PaceSettings.Default); return 1;');
    await wait(1500);
    console.log(`the pace changed to the default: ${row(await editor.evaluate(now))}`);
    await editor.evaluate('UnityEngine.Object.FindFirstObjectByType<PauseMenu>().LoadNow(); return 1;');
    await wait(3000);
    const after = editor.text(await editor.evaluate(now)).split(' ');
    console.log(`after loading: ${row(await editor.evaluate(now))}`);
    const inside = Number(after[0]) >= comes && Number(after[0]) <= goes;
    console.log(Number(after[1]) >= 0.95 && inside ? 'the calm is back after loading, inside the forecast\'s dead wind' : `NOT back after loading (the calm ${after[1]}, ${inside ? 'inside' : 'outside'} the forecast's dead wind)`);
  } finally {
    await stopPlay();
    clearEditorSaves();
  }
}

const fogNow = 'var inv = System.Globalization.CultureInfo.InvariantCulture; var sky = SkyInScene.Handed.InScene; return string.Join(" ", GameClock.World.ToString("0.000", inv), sky.FogHere.ToString("0.000", inv), sky.SeeHere.ToString("0.0", inv), sky.StillHere.ToString("0.000", inv), Pace.Settings.weatherStart.ToString("0.0", inv));';

const bringFog = (lead) => `var inv = System.Globalization.CultureInfo.InvariantCulture; var eye = UnityEngine.Camera.main.transform.position; var at = new UnityEngine.Vector2(eye.x, eye.z);
bool ok = WeatherAhead.FogIn(1, at, ${lead}f); double w0 = GameClock.World; var pace = Pace.Settings;
var spells = WeatherKinds.Spells(Fog.Weather, 1, at, w0, ${lead + 900}.0, pace);
double comes = spells.Count > 0 ? spells[0].comes : double.NaN, goes = spells.Count > 0 ? spells[0].goes : double.NaN;
var signs = spells.Count > 0 ? WeatherKinds.SignsBefore(Fog.Weather, 1, at, comes, pace) : new double[] { double.NaN, double.NaN, double.NaN };
float least = float.MaxValue; for (double t = comes; t <= goes; t += 2.0) least = UnityEngine.Mathf.Min(least, Fog.SeeFar(1, at, pace.Weather(t), pace));
return string.Join(" ", ok && spells.Count > 0 ? "1" : "0", w0.ToString("0.000", inv), comes.ToString("0.0", inv), goes.ToString("0.0", inv), signs[0].ToString("0.0", inv), signs[1].ToString("0.0", inv), signs[2].ToString("0.0", inv), least.ToString("0.0", inv), at.x.ToString("0", inv), at.y.ToString("0", inv), pace.weatherStart.ToString("0.0", inv));`;

async function fog() {
  const times = flag('--times', 4), lead = flag('--lead', 300);
  await startPlay(times);
  try {
    await editor.evaluate('Castaway.Instance.SkipToVillage(); return 1;');
    await wait(3000);
    const v = editor.text(await editor.evaluate(bringFog(lead))).split(' ');
    if (v[0] !== '1') { console.log('no fog could be brought over the camera'); return; }
    const w0 = Number(v[1]), comes = Number(v[2]), goes = Number(v[3]), first = Number(v[4]), haze = Number(v[5]), wall = Number(v[6]);
    console.log(`at ${f(w0)} s of the world's clock the weather's start set to ${v[10]} s for a fog over the camera at (${v[8]}, ${v[9]}); the whole game ${times} times as fast`);
    console.log(`the weather tool's forecast there: the fog from ${f(comes)} s (${f(comes - w0)} s on) to ${f(goes)} s (${f((goes - comes) / 60, 2)} min), you see ${v[7]} m at its thickest; its signs: the wind falls light at ${f(first)} s, a haze at ${f(haze)} s, a grey wall at ${f(wall)} s`);
    const until = (Number.isFinite(goes) ? goes : comes + 600) + 90;
    const rows = await sample(fogNow, until, 150);
    const came = crossed(rows, 1, 0.5, true), lifted = crossed(rows, 1, 0.5, false), stilled = crossed(rows, 3, 0.3, true);
    const at = (t) => rows.reduce((b, r) => (Math.abs(r[0] - t) < Math.abs(b[0] - t) ? r : b));
    console.log('  from the asking   fog    seen (m)   stillness');
    for (let d = 0; d <= until - w0; d += 30) { const x = at(w0 + d); console.log(`  ${String(d).padStart(5)} s        ${f(x[1], 2).padStart(5)}  ${f(x[2], 0).padStart(8)}   ${f(x[3], 2)}`); }
    if (!came.length) { console.log('the fog never came in play'); return; }
    const inFog = rows.filter((x) => x[0] >= came[0] && (!lifted.length || x[0] <= lifted[0]));
    console.log(`in play the fog (0.5) came at ${f(came[0])} s, ${f(came[0] - comes)} s from the forecast; it lifted at ${lifted.length ? f(lifted[0]) : '-'} s (the forecast ${f(goes)} s, ${lifted.length ? f(lifted[0] - goes) : '-'} s apart)`);
    console.log(`the wind falling light (stillness 0.3) at ${stilled.length ? f(stilled[0]) : '-'} s, ${stilled.length ? f(stilled[0] - first) : '-'} s from the forecast's first sign and ${stilled.length ? f(came[0] - stilled[0]) : '-'} s before the fog; the least seen in it ${f(Math.min(...inFog.map((x) => x[2])), 1)} m (the forecast ${v[7]} m)`);
  } finally { await stopPlay(); }
}

async function fogsave() {
  const times = flag('--times', 4), lead = flag('--lead', 40);
  clearEditorSaves();
  await startPlay(times);
  try {
    await editor.evaluate('Castaway.Instance.SkipToVillage(); return 1;');
    await wait(3000);
    const v = editor.text(await editor.evaluate(bringFog(lead))).split(' ');
    if (v[0] !== '1') { console.log('no fog could be brought over the camera'); return; }
    const comes = Number(v[2]), goes = Number(v[3]);
    console.log(`a fog brought over the camera: the forecast's fog from ${f(comes)} to ${f(goes)} s of the world's clock (now ${v[1]})`);
    await sample(fogNow, comes + 60, 200);
    const row = (x) => { const [w, fg, see, still, start] = editor.text(x).split(' '); return `at ${w} s the fog ${fg}, seen ${see} m, the stillness ${still}, the weather's start ${start} s`; };
    console.log(`before saving: ${row(await editor.evaluate(fogNow))}`);
    await editor.evaluate('UnityEngine.Object.FindFirstObjectByType<PauseMenu>().SaveNow(); return 1;');
    console.log(`saved; the file's pace: ${editor.text(await editor.evaluate('var saved = SaveGame.Parse(System.IO.File.ReadAllText(PauseMenu.SaveFile), PauseMenu.Format, out string problem); return saved.pace.weatherStart.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + " s weather start, fogDays " + saved.pace[Fog.FogDays].ToString("0.##", System.Globalization.CultureInfo.InvariantCulture) + ", fogSee " + saved.pace[Fog.FogSee].ToString("0.#", System.Globalization.CultureInfo.InvariantCulture);'))}`);
    await editor.evaluate('Pace.Use(PaceSettings.Default); return 1;');
    await wait(1500);
    console.log(`the pace changed to the default: ${row(await editor.evaluate(fogNow))}`);
    await editor.evaluate('UnityEngine.Object.FindFirstObjectByType<PauseMenu>().LoadNow(); return 1;');
    await wait(3000);
    const after = editor.text(await editor.evaluate(fogNow)).split(' ');
    console.log(`after loading: ${row(await editor.evaluate(fogNow))}`);
    const inside = Number(after[0]) >= comes && Number(after[0]) <= goes;
    console.log(Number(after[1]) >= 0.5 && inside ? 'the fog is back after loading, inside the forecast\'s fog' : `NOT back after loading (the fog ${after[1]}, ${inside ? 'inside' : 'outside'} the forecast's fog)`);
  } finally {
    await stopPlay();
    clearEditorSaves();
  }
}

async function calm() {
  const times = flag('--times', 4), lead = flag('--lead', 420), out = flag('--out', 1500);
  await startPlay(times);
  try {
    await editor.evaluate('Castaway.Instance.SkipToVillage(); return 1;');
    await wait(3000);
    const placed = editor.text(await editor.evaluate(`${raft} var inv = System.Globalization.CultureInfo.InvariantCulture;
var home = IslandPlan.Home(1); var outward = (home.DockHead - home.centre).normalized;
var at2 = home.DockHead + outward * ${out}f; var at = new UnityEngine.Vector3(at2.x, raft.transform.position.y, at2.y);
var toward = SeaInScene.Handed.InScene.weather.windToward; var way = new UnityEngine.Vector3(toward.x, 0f, toward.y).normalized; var turned = UnityEngine.Quaternion.LookRotation(way, UnityEngine.Vector3.up);
raft.Anchor.Stow(); raft.Body.position = at; raft.Body.rotation = turned; raft.transform.SetPositionAndRotation(at, turned);
if (raft.TryGetComponent(out NetBoat shared)) shared.Jump(at, turned);
raft.Body.linearVelocity = UnityEngine.Vector3.zero; raft.Body.angularVelocity = UnityEngine.Vector3.zero;
raft.Sail.set = 1f; raft.row = 0f;
var probe = Probe.Instance; probe.Begin("calm", way); probe.SteerTo(at + way * 5000f); probe.ArriveWithin = 0f; probe.Hurry(${times}f, ${lead + 900}f);
bool ok = WeatherAhead.CalmIn(1, at2, ${lead}f); double w0 = GameClock.World;
var spells = WeatherKinds.Spells(Calm.Weather, 1, at2, w0, ${lead + 900}.0, Pace.Settings);
double comes = spells.Count > 0 ? spells[0].comes : double.NaN, goes = spells.Count > 0 ? spells[0].goes : double.NaN;
return (ok ? "1" : "0") + " " + w0.ToString("0.000", inv) + " " + comes.ToString("0.0", inv) + " " + goes.ToString("0.0", inv) + " " + at2.x.ToString("0", inv) + " " + at2.y.ToString("0", inv) + " " + Pace.Settings.weatherStart.ToString("0.0", inv);`)).split(' ');
    if (placed[0] !== '1') { console.log(`no calm comes over (${placed[4]}, ${placed[5]}) in the next 48 hours of the weather`); return; }
    const w0 = Number(placed[1]), comes = Number(placed[2]), goes = Number(placed[3]);
    console.log(`the raft laid ${out} m off the dock's head at (${placed[4]}, ${placed[5]}), sail up, steered before the wind; at ${f(w0)} s of the world's clock the weather's start set to ${placed[6]} s; the whole game ${times} times as fast`);
    console.log(`the weather tool's forecast there: the wind dead from ${f(comes)} s (${f(comes - w0)} s on) to ${f(goes)} s (${f((goes - comes) / 60, 2)} min)`);
    const until = (Number.isFinite(goes) ? goes : comes + 480) + 180;
    const rows = await sample(`${raft} var inv = System.Globalization.CultureInfo.InvariantCulture; var sky = SkyInScene.Handed.InScene; var v = raft.Body.linearVelocity;
return string.Join(" ", GameClock.World.ToString("0.000", inv), new UnityEngine.Vector2(v.x, v.z).magnitude.ToString("0.000", inv), sky.WindHere.magnitude.ToString("0.000", inv), SeaInScene.Handed.InScene.weather.windStrength.ToString("0.000", inv), sky.CalmHere.ToString("0.000", inv), Sailor.Mine != null && Sailor.Mine.boat == raft ? "1" : "0");`, until, 200);
    const dies = crossed(rows, 4, 0.95, true), back = crossed(rows, 4, 0.95, false), still = crossed(rows, 2, 0.5, false);
    const at = (t) => rows.reduce((b, r) => (Math.abs(r[0] - t) < Math.abs(b[0] - t) ? r : b));
    console.log('  from the asking   speed (m/s)   wind (m/s)   wind level   calm');
    for (let d = 0; d <= until - w0; d += 30) { const x = at(w0 + d); console.log(`  ${String(d).padStart(5)} s        ${f(x[1], 2).padStart(6)}       ${f(x[2], 2).padStart(6)}       ${f(x[3], 2).padStart(5)}     ${f(x[4], 2)}${x[5] ? '' : '  (the player not aboard)'}`); }
    if (!dies.length) { console.log('the calm never came in play'); return; }
    const before = rows.filter((x) => x[0] >= comes - 300 && x[0] <= comes - 250);
    const slow = rows.find((x) => x[0] >= dies[0] && x[1] < 0.2);
    console.log(`in play the calm (0.95) came at ${f(dies[0])} s, ${f(dies[0] - comes)} s from the forecast; the wind under 0.5 m/s from ${still.length ? f(still[0]) : '-'} s; it went at ${back.length ? f(back[0]) : '-'} s (the forecast ${f(goes)} s, ${back.length ? f(back[0] - goes) : '-'} s apart)`);
    console.log(`the raft before the signs ${before.length ? f(before.reduce((a, x) => a + x[1], 0) / before.length, 2) : '-'} m/s; below 0.2 m/s ${slow ? `${f(slow[0] - dies[0])} s after the wind died` : 'never while the calm lasted'}; the slowest in the calm ${f(Math.min(...rows.filter((x) => x[0] >= dies[0] && (!back.length || x[0] <= back[0])).map((x) => x[1])), 3)} m/s`);
  } finally { await stopPlay(); }
}

const breezeAtDock = `var inv = System.Globalization.CultureInfo.InvariantCulture; var home = IslandPlan.Home(1); var h = SkyInScene.Handed.InScene.hour;
var bz = LandAndSeaBreeze.At(1, home.DockHead, h, Pace.Settings);
return "at the dock's head at " + h.ToString("0.00", inv) + " h, wind level " + WeatherCells.Strength(bz.breeze.magnitude).ToString("0.00", inv) + " (land breeze " + bz.land.ToString("0.00", inv) + ", sea breeze " + bz.sea.ToString("0.00", inv) + ")";`;

async function save() {
  clearEditorSaves();
  await startPlay(1);
  try {
    const r = editor.text(await editor.evaluate(`var menu = UnityEngine.Object.FindFirstObjectByType<PauseMenu>();
var made = new PaceSettings { dayMinutes = 10f, startHour = 7f, weatherPace = 2f, weatherStart = 1234.5, [Storms.StormDays] = 3f, [Storms.StormMinutes] = 5f, [Storms.SignMinutes] = 8f, [Storms.QuietDays] = 0.5f, [Storms.GreatShare] = 0.4f, [Storms.StormDial] = 0.5f, [Storms.SeasKm] = 30f, [Storms.SeasWideKm] = 8f, [Storms.SeasShare] = 0.6f, [Storms.SeasGreat] = 0.5f, [Storms.HomeKm] = 4f, [Storms.HomeFadeKm] = 3f, [Storms.HomeShare] = 0.25f, [LandAndSeaBreeze.SeaBreeze] = 1.5f, [LandAndSeaBreeze.LandBreeze] = 2.5f, [LandAndSeaBreeze.BreezeKm] = 4f, [LandAndSeaBreeze.SeaBreezeFrom] = 10f, [LandAndSeaBreeze.SeaBreezeMost] = 14f, [LandAndSeaBreeze.SeaBreezeTo] = 19f, [LandAndSeaBreeze.LandBreezeFrom] = 22f, [LandAndSeaBreeze.LandBreezeMost] = 5f, [LandAndSeaBreeze.LandBreezeTo] = 10f };
Pace.Use(made); menu.SaveNow();
var saved = SaveGame.Parse(System.IO.File.ReadAllText(PauseMenu.SaveFile), PauseMenu.Format, out string problem);
return "made with: " + made + " | in the file: " + saved.pace;`));
    console.log(r.split(' | ').join('\n'));
    await wait(1500);
    console.log(`the breeze before saving: ${editor.text(await editor.evaluate(breezeAtDock))}`);
    console.log(`changed to: ${editor.text(await editor.evaluate('Pace.Use(PaceSettings.Default); return Pace.Settings.ToString();'))}`);
    await wait(1500);
    console.log(`the breeze changed to: ${editor.text(await editor.evaluate(breezeAtDock))}`);
    await editor.evaluate('UnityEngine.Object.FindFirstObjectByType<PauseMenu>().LoadNow(); return 1;');
    await wait(6000);
    console.log(`the breeze after loading: ${editor.text(await editor.evaluate(breezeAtDock))}`);
    console.log(`after loading: ${editor.text(await editor.evaluate('return Pace.Settings.ToString() + (Pace.Settings.Equals(new PaceSettings { dayMinutes = 10f, startHour = 7f, weatherPace = 2f, weatherStart = 1234.5, [Storms.StormDays] = 3f, [Storms.StormMinutes] = 5f, [Storms.SignMinutes] = 8f, [Storms.QuietDays] = 0.5f, [Storms.GreatShare] = 0.4f, [Storms.StormDial] = 0.5f, [Storms.SeasKm] = 30f, [Storms.SeasWideKm] = 8f, [Storms.SeasShare] = 0.6f, [Storms.SeasGreat] = 0.5f, [Storms.HomeKm] = 4f, [Storms.HomeFadeKm] = 3f, [Storms.HomeShare] = 0.25f, [LandAndSeaBreeze.SeaBreeze] = 1.5f, [LandAndSeaBreeze.LandBreeze] = 2.5f, [LandAndSeaBreeze.BreezeKm] = 4f, [LandAndSeaBreeze.SeaBreezeFrom] = 10f, [LandAndSeaBreeze.SeaBreezeMost] = 14f, [LandAndSeaBreeze.SeaBreezeTo] = 19f, [LandAndSeaBreeze.LandBreezeFrom] = 22f, [LandAndSeaBreeze.LandBreezeMost] = 5f, [LandAndSeaBreeze.LandBreezeTo] = 10f }) ? " (the pace it was saved with)" : " (NOT the pace it was saved with)");'))}`);
  } finally {
    await stopPlay();
    clearEditorSaves();
  }
}

function rowsOf(text) {
  const rows = [];
  for (const l of text.split(/\r?\n/)) {
    const c = /clock=([\d.]+) world=([\d.]+) hour=([\d.]+)/.exec(l);
    const w = /wind toward ([\d.]+) at ([\d.]+)/.exec(l);
    const p = /pace day=([\d.]+) begins=([\d.]+) weather=([\d.]+) from=(-?[\d.]+) weathertime=(-?[\d.]+)/.exec(l);
    const who = /^t=[\d.]+ (host|client) .*?clients=(-?\d+)/.exec(l);
    const st = /storm=([\d.]+) stormnow=([\d.]+)/.exec(l);
    const cm = / calm=([\d.]+)/.exec(l);
    const fg = / fog=([\d.]+) see=([\d.]+)/.exec(l);
    const ev = /storms every=([\d.]+) lasting=([\d.]+) signs=([\d.]+) quiet=([\d.]+)/.exec(l);
    const hm = /home=([\d.]+) fade=([\d.]+) homeshare=([\d.]+)/.exec(l);
    if (c && w && p && who) rows.push({ who: who[1], clock: +c[1], world: +c[2], hour: +c[3], toward: +w[1], strength: +w[2], pace: p.slice(1, 5).join(' ') + (ev ? ` storms ${ev.slice(1, 5).join(' ')}` : '') + (hm ? ` home ${hm.slice(1, 4).join(' ')}` : ''), weather: +p[5], storm: st ? +st[1] : NaN, stormNow: st ? +st[2] : NaN, calm: cm ? +cm[1] : NaN, fog: fg ? +fg[1] : NaN, see: fg ? +fg[2] : NaN });
  }
  return rows;
}

async function net() {
  const folder = args[1];
  if (!folder) { console.log(usage); process.exit(1); }
  const run = Number(args[2] && !args[2].startsWith('--') ? args[2] : 45);
  if (!existsSync(here.game)) { console.log('no build: node tools/make/build.mjs first'); process.exit(1); }
  const outDir = path.resolve(folder);
  mkdirSync(outDir, { recursive: true });
  for (const n of ['host.txt', 'client.txt', 'host.log', 'client.log']) rmSync(path.join(outDir, n), { force: true });
  const at = (n) => path.join(outDir, n);
  const common = ['-aboard', '-screen-width', '960', '-screen-height', '540', '-screen-fullscreen', '0'];
  const games = [];
  try {
    const stormIn = flag('--storm-in', NaN), calmIn = flag('--calm-in', NaN), fogIn = flag('--fog-in', NaN), stormDays = flag('--storm-days', NaN), homeShare = flag('--home-share', NaN);
    games.push(startGame(playing(oldGame, [...common, '-host-local', '-day-minutes', '10', '-weather-pace', '2', ...(Number.isFinite(stormIn) ? ['-storm-in', String(stormIn)] : []), ...(Number.isFinite(calmIn) ? ['-calm-in', String(calmIn)] : []), ...(Number.isFinite(fogIn) ? ['-fog-in', String(fogIn)] : []),
      ...(Number.isFinite(stormDays) ? ['-storm-days', String(stormDays)] : []), ...(Number.isFinite(homeShare) ? ['-home-share', String(homeShare)] : []), '-net-report', at('host.txt'), '-logFile', at('host.log')])));
    await wait(6000);
    games.push(startGame(playing(oldGame, [...common, '-join-address', '127.0.0.1', '-net-report', at('client.txt'), '-logFile', at('client.log')])));
    await wait(run * 1000);
  } finally {
    stopGames(games);
    await wait(1000);
  }
  const read = (n) => (existsSync(at(n)) ? readFileSync(at(n), 'utf8') : '');
  const host = rowsOf(read('host.txt')).filter((r) => r.who === 'host'), client = rowsOf(read('client.txt')).filter((r) => r.who === 'client');
  if (!host.length || !client.length) { console.log(`no report from ${host.length ? 'the joiner' : 'the host'} with the pace in it`); process.exit(1); }
  console.log(`the host's pace: ${host.at(-1).pace}; the joiner's own at its first report: ${client[0].pace}; at its last: ${client.at(-1).pace}`);
  let n = 0, hour = 0, strength = 0, angle = 0, weather = 0, samePace = 0, storm = 0, stormNow = 0, mostStorm = 0, calmApart = 0, mostCalm = 0, fogApart = 0, mostFog = 0, seeApart = 0;
  for (const c of client) {
    let h = null;
    for (let i = 0; i + 1 < host.length; i++) {
      const a = host[i], b = host[i + 1];
      if (a.clock <= c.clock && c.clock <= b.clock && b.clock > a.clock) {
        const t = (c.clock - a.clock) / (b.clock - a.clock);
        const turn = ((b.toward - a.toward + 540) % 360) - 180;
        h = { hour: a.hour + (((b.hour - a.hour + 36) % 24) - 12) * t, strength: a.strength + (b.strength - a.strength) * t, toward: a.toward + turn * t, weather: a.weather + (b.weather - a.weather) * t, pace: a.pace,
          storm: a.storm + (b.storm - a.storm) * t, stormNow: a.stormNow + (b.stormNow - a.stormNow) * t, calm: a.calm + (b.calm - a.calm) * t, fog: a.fog + (b.fog - a.fog) * t, see: a.see + (b.see - a.see) * t };
        break;
      }
    }
    if (!h || c.pace !== h.pace) continue;
    n++;
    hour = Math.max(hour, Math.abs((((c.hour - h.hour) % 24) + 36) % 24 - 12));
    strength = Math.max(strength, Math.abs(c.strength - h.strength));
    angle = Math.max(angle, Math.abs((((c.toward - h.toward) % 360) + 540) % 360 - 180));
    weather = Math.max(weather, Math.abs(c.weather - h.weather));
    if (Number.isFinite(c.storm) && Number.isFinite(h.storm)) {
      storm = Math.max(storm, Math.abs(c.storm - h.storm));
      stormNow = Math.max(stormNow, Math.abs(c.stormNow - h.stormNow));
      mostStorm = Math.max(mostStorm, c.stormNow, h.stormNow);
    }
    if (Number.isFinite(c.calm) && Number.isFinite(h.calm)) {
      calmApart = Math.max(calmApart, Math.abs(c.calm - h.calm));
      mostCalm = Math.max(mostCalm, c.calm, h.calm);
    }
    if (Number.isFinite(c.fog) && Number.isFinite(h.fog)) {
      fogApart = Math.max(fogApart, Math.abs(c.fog - h.fog));
      seeApart = Math.max(seeApart, Math.abs(c.see - h.see));
      mostFog = Math.max(mostFog, c.fog, h.fog);
    }
    samePace++;
  }
  console.log(`${n} moments of the shared clock with the joiner at the host's pace: the hour at most ${f(hour * 60, 2)} minutes of the day apart, the wind at most ${f(angle, 2)} degrees and ${f(strength, 3)} of a wind level apart, the weather's time ${f(weather, 2)} s apart`);
  console.log(`the storm overhead: at most ${f(mostStorm, 2)} on either machine; the two at most ${f(stormNow, 4)} apart at the same moment (the weather at the camera then), ${f(storm, 4)} as each sky last had it (refreshed every 0.5 s of game time on each)`);
  const calmAt = (rows) => { const r = rows.find((x) => x.calm >= 0.95); return r ? f(r.clock, 1) : 'never'; };
  if (host.some((r) => Number.isFinite(r.calm))) console.log(`the calm where each camera is: at most ${f(mostCalm, 2)} on either machine; the two at most ${f(calmApart, 4)} apart at the same moment; it reached 0.95 at ${calmAt(host)} s of the shared clock on the host's reports and ${calmAt(client)} s on the joiner's`);
  const fogAt = (rows) => { const r = rows.find((x) => x.fog >= 0.5); return r ? f(r.clock, 1) : 'never'; };
  if (host.some((r) => Number.isFinite(r.fog))) console.log(`the fog where each camera is: at most ${f(mostFog, 2)} on either machine; the two at most ${f(fogApart, 4)} apart at the same moment, how far each sees at most ${f(seeApart, 1)} m apart; it reached 0.5 at ${fogAt(host)} s of the shared clock on the host's reports and ${fogAt(client)} s on the joiner's`);
  console.log(`the hour over the run: the host's from ${f(host[0].hour, 3)} to ${f(host.at(-1).hour, 3)} in ${f(host.at(-1).clock - host[0].clock)} s of the shared clock (a day of 10 minutes: 0.04 hours a second)`);
  writeFileSync(at('pace.txt'), `${n} ${hour} ${angle} ${strength} ${weather}\n`);
}

try {
  const pictures = ['sizes', 'seas', 'horizon'].includes(mode) && args[1] && !args[1].startsWith('--');
  if (pictures || mode === 'net' || mode === 'save' || mode === 'calmsave' || mode === 'fogsave') await take(`pace.mjs ${mode}`);
  if (mode === 'day') await day();
  else if (mode === 'storm') await storm();
  else if (mode === 'save') await save();
  else if (mode === 'calmsave') await calmsave();
  else if (mode === 'fogsave') await fogsave();
  else if (mode === 'fog') await fog();
  else if (mode === 'breeze') await breeze();
  else if (mode === 'calm') await calm();
  else if (mode === 'village') await village();
  else if (mode === 'sizes') await sizes();
  else if (mode === 'seas') await seas();
  else if (mode === 'horizon') await horizon();
  else if (mode === 'net') await net();
  else { console.log(usage); process.exit(1); }
} catch (e) { editor.fail(e); }
