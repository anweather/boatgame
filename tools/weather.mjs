#!/usr/bin/env node
// Asking the weather (B43): for a place, the next hours of the weather in words and numbers at the world's pace (WeatherAhead in the game): when the wind passes each wind level, when each storm arrives and leaves, when the sun sets and rises and the village's fires are lit. `storms` (B48) counts the storms overhead at several places over days. Through the open Editor, in or out of Play mode.
import * as editor from './lib/editor.mjs';

const usage = `node tools/weather.mjs [place] [--hours 3] [--from <s>] [--day-minutes <m>] [--start-hour <h>]
       [--weather-pace <x>] [--weather-start <s>] [--reach <wind level>] [--storm-in <s>]
node tools/weather.mjs storms [places...] [--days 30] [--list] [the pace's flags]
       each storm overhead (storm over 0.5) at each place over so many days of the world's clock from --from: how
       many, the first, the shortest and longest gap between, and with --list each one's time; the places by
       default the village, the wreck, the crossing and across20, across40, across60
place: here (the camera, in Play mode), crossing (the first crossing's middle, the default), village (the dock's
head), wreck (where the raft is built), lane (32 km off the village across the weather's way, to the left),
across20, across40, across60 (20, 40, 60 km off the village across the weather's way, to the right), or x,z in metres.
The settings are the game's own: in Play mode the pace it is playing at, else pace.json beside the save if there
is one, else the defaults; each flag sets one of them. --from is the world's clock to start from (default 0, or
now in Play mode). --reach prints when the wind first reaches a wind level; --storm-in prints the weather's start
that brings the next storm here that many seconds after --from.`;

const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : undefined; };
const number = (name) => {
  const v = flag(name);
  if (v === undefined) return undefined;
  if (!Number.isFinite(Number(v))) { console.error(`${name} wants a number, not ${v}`); process.exit(1); }
  return Number(v);
};
const taken = new Set();
for (let i = 0; i < args.length; i++) if (args[i].startsWith('--')) { taken.add(i); taken.add(i + 1); }
const positional = args.filter((a, i) => !taken.has(i));
const counting = positional[0] === 'storms';
const place = (counting ? positional[1] : positional[0]) ?? 'crossing';
const hours = number('--hours') ?? 3;
const cs = (v) => (v === undefined ? 'null' : `${v}`);

const places = {
  crossing: '0.5f * (IslandPlan.Wreck(seed).dockFrom + IslandPlan.Home(seed).DockHead)',
  village: 'IslandPlan.Home(seed).DockHead',
  wreck: 'IslandPlan.Wreck(seed).dockFrom',
  lane: 'IslandPlan.Home(seed).DockHead - new UnityEngine.Vector2(WeatherCells.Steering(seed).y, -WeatherCells.Steering(seed).x) * 32000f',
  across20: 'IslandPlan.Home(seed).DockHead + new UnityEngine.Vector2(WeatherCells.Steering(seed).y, -WeatherCells.Steering(seed).x) * 20000f',
  across40: 'IslandPlan.Home(seed).DockHead + new UnityEngine.Vector2(WeatherCells.Steering(seed).y, -WeatherCells.Steering(seed).x) * 40000f',
  across60: 'IslandPlan.Home(seed).DockHead + new UnityEngine.Vector2(WeatherCells.Steering(seed).y, -WeatherCells.Steering(seed).x) * 60000f',
  here: 'UnityEngine.Camera.main != null ? new UnityEngine.Vector2(UnityEngine.Camera.main.transform.position.x, UnityEngine.Camera.main.transform.position.z) : UnityEngine.Vector2.zero',
};
const placeCode = (name) => {
  if (places[name]) return places[name];
  const m = /^(-?[\d.]+),(-?[\d.]+)$/.exec(name);
  if (!m) { console.error(`no place called ${name}\n${usage}`); process.exit(1); }
  return `new UnityEngine.Vector2(${Number(m[1])}f, ${Number(m[2])}f)`;
};
const where = placeCode(place);

const paceCode = `
var sky = Sky.Instance;
int seed = sky != null ? sky.seed : 1;
bool playing = UnityEngine.Application.isPlaying;
var pace = playing ? Pace.Settings : (Pace.InFile(out var kept) ? kept : PaceSettings.Default);
string said = playing ? "the pace the game is playing at" : Pace.InFile(out _) ? "the pace in " + Pace.FilePath : "the default pace";
double? day = ${cs(number('--day-minutes'))}, start = ${cs(number('--start-hour'))}, weather = ${cs(number('--weather-pace'))}, weatherStart = ${cs(number('--weather-start'))};
if (day != null) pace.dayMinutes = (float)day.Value;
if (start != null) pace.startHour = (float)start.Value;
if (weather != null) pace.weatherPace = (float)weather.Value;
if (weatherStart != null) pace.weatherStart = weatherStart.Value;
if (day != null || start != null || weather != null || weatherStart != null) said += ", changed by the flags";
pace = pace.Fit();`;

const code = `${paceCode}
double? fromGiven = ${cs(number('--from'))};
double from = fromGiven ?? (playing ? GameClock.World : 0.0);
float shift = sky != null && playing ? sky.HourShift : 0f, latitude = sky != null ? sky.latitude : 15f;
var place = ${where};
var r = new System.Text.StringBuilder();
r.Append("(" + said + ")\\n");
r.Append(WeatherAhead.Ahead(seed, place, from, ${hours}, pace, shift, latitude));
double? reach = ${cs(number('--reach'))};
if (reach != null)
{
    double at = WeatherAhead.FirstReaches(seed, place, from, (float)reach.Value, pace, 48 * 3600.0, 1.0);
    r.Append(double.IsNaN(at) ? "The wind does not reach wind level " + reach.Value.ToString("0.0#", System.Globalization.CultureInfo.InvariantCulture) + " in 48 hours\\n"
        : string.Format(System.Globalization.CultureInfo.InvariantCulture, "The wind first reaches wind level {0:0.0#} at {1:0.0} s of the world's clock ({2:0.0} s after {3:0}), {4:0.0} s into the seed's weather\\n", reach.Value, at, at - from, from, pace.Weather(at)));
}
double? stormIn = ${cs(number('--storm-in'))};
if (stormIn != null)
{
    double onset = WeatherAhead.NextStorm(seed, place, from, (float)stormIn.Value, pace);
    r.Append(double.IsNaN(onset) ? "No storm comes overhead here in the next 48 hours of the weather\\n"
        : string.Format(System.Globalization.CultureInfo.InvariantCulture, "The next storm here with {0:0} s calm before it: {1:0.0} s into the seed's weather; to have it {0:0} s after {2:0}, the weather's start is {3:0.0} s\\n",
            stormIn.Value, pace.Weather(onset), from, pace.Weather(onset) - (from + stormIn.Value) * pace.weatherPace));
}
return r.ToString();`;

const countCode = (name, days, list) => `${paceCode}
double from = (double)(${number('--from') ?? 0});
var place = ${placeCode(name)};
var inv = System.Globalization.CultureInfo.InvariantCulture;
var storms = WeatherAhead.Storms(seed, place, from, ${days} * 86400.0, pace);
var r = new System.Text.StringBuilder();
r.Append(string.Format(inv, "{0}|{1:0}|{2:0}|{3}|{4}|", "${name}", place.x, place.y, storms.Count, said));
double first = storms.Count > 0 ? storms[0].arrives - from : double.NaN, least = double.PositiveInfinity, most = 0.0, longest = 0.0;
for (int i = 0; i < storms.Count; i++)
{
    if (i > 0) { double gap = storms[i].arrives - storms[i - 1].arrives; least = System.Math.Min(least, gap); most = System.Math.Max(most, gap); }
    if (!double.IsNaN(storms[i].leaves)) longest = System.Math.Max(longest, storms[i].leaves - storms[i].arrives);
}
r.Append(string.Format(inv, "{0:0.0}|{1:0}|{2:0}|{3:0}|", first, least, most, longest));
${list ? `foreach (var st in storms) r.Append(string.Format(inv, "{0:0.0} {1:0.0} {2:0.00};", st.arrives, st.leaves - st.arrives, st.most));` : ''}
return r.ToString();`;

const clock = (s) => {
  if (!Number.isFinite(s)) return '-';
  const d = Math.floor(s / 86400), h = Math.floor((s % 86400) / 3600), m = Math.floor((s % 3600) / 60);
  return `${d ? `${d} d ` : ''}${h} h ${String(m).padStart(2, '0')} min`;
};

async function count() {
  const days = number('--days') ?? 30;
  const list = args.includes('--list');
  const names = positional.length > 1 ? positional.slice(1) : ['village', 'wreck', 'crossing', 'across20', 'across40', 'across60'];
  await editor.ready();
  const rows = [];
  for (const name of names) {
    const v = editor.text(await editor.evaluate(countCode(name, days, list), { timeoutSeconds: 900 })).split('|');
    rows.push({ name: v[0], x: v[1], z: v[2], n: Number(v[3]), said: v[4], first: Number(v[5]), least: Number(v[6]), most: Number(v[7]), longest: Number(v[8]), list: v[9] ?? '' });
  }
  console.log(`Storms overhead (storm over 0.5) over ${days} days of the world's clock from ${number('--from') ?? 0} s, seed 1 (${rows[0].said}):`);
  console.log('  place        where (x, z)       storms  a storm every  the first           gaps between, shortest to longest   longest overhead');
  for (const r of rows) {
    const every = r.n ? (days / r.n).toFixed(1) + ' days' : '-';
    console.log(`  ${r.name.padEnd(12)} (${r.x}, ${r.z})`.padEnd(34) + `${String(r.n).padStart(6)}  ${every.padStart(13)}  ${clock(r.first).padEnd(18)}  ${(r.n > 1 ? clock(r.least) + ' to ' + clock(r.most) : '-').padEnd(34)}  ${r.n ? (r.longest / 60).toFixed(1) + ' min' : '-'}`);
    if (list && r.list) for (const e of r.list.split(';').filter(Boolean)) { const [a, d, m] = e.split(' ').map(Number); console.log(`      ${a.toFixed(1).padStart(10)} s (${clock(a)}), overhead ${Number.isFinite(d) ? (d / 60).toFixed(1) + ' min' : 'to the end'}, at most ${m.toFixed(2)}`); }
  }
}

try {
  if (counting) await count();
  else {
    await editor.ready();
    console.log(editor.text(await editor.evaluate(code, { timeoutSeconds: 300 })).trimEnd());
  }
} catch (e) { editor.fail(e); }
