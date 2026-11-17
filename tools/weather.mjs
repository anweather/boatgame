#!/usr/bin/env node
// Asking the weather (B43): for a place, the next hours of the weather in words and numbers at the world's pace (WeatherAhead in the game): when the wind passes each wind level, when each storm arrives and leaves, when the sun sets and rises and the village's fires are lit. Through the open Editor, in or out of Play mode.
import * as editor from './lib/editor.mjs';

const usage = `node tools/weather.mjs [place] [--hours 3] [--from <s>] [--day-minutes <m>] [--start-hour <h>]
       [--weather-pace <x>] [--weather-start <s>] [--reach <wind level>] [--storm-in <s>]
place: here (the camera, in Play mode), crossing (the first crossing's middle, the default), village (the dock's
head), wreck (where the raft is built), lane (32 km off the village across the weather's way, where storms pass),
or x,z in metres.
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
const place = args.find((a, i) => !taken.has(i)) ?? 'crossing';
const hours = number('--hours') ?? 3;
const cs = (v) => (v === undefined ? 'null' : `${v}`);

const places = {
  crossing: '0.5f * (IslandPlan.Wreck(seed).dockFrom + IslandPlan.Home(seed).DockHead)',
  village: 'IslandPlan.Home(seed).DockHead',
  wreck: 'IslandPlan.Wreck(seed).dockFrom',
  lane: 'IslandPlan.Home(seed).DockHead - new UnityEngine.Vector2(WeatherCells.Steering(seed).y, -WeatherCells.Steering(seed).x) * 32000f',
  here: 'UnityEngine.Camera.main != null ? new UnityEngine.Vector2(UnityEngine.Camera.main.transform.position.x, UnityEngine.Camera.main.transform.position.z) : UnityEngine.Vector2.zero',
};
let where = places[place];
if (!where) {
  const m = /^(-?[\d.]+),(-?[\d.]+)$/.exec(place);
  if (!m) { console.error(`no place called ${place}\n${usage}`); process.exit(1); }
  where = `new UnityEngine.Vector2(${Number(m[1])}f, ${Number(m[2])}f)`;
}

const code = `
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
pace = pace.Fit();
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

try {
  await editor.ready();
  console.log(editor.text(await editor.evaluate(code, { timeoutSeconds: 300 })).trimEnd());
} catch (e) { editor.fail(e); }
