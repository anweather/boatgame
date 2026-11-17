#!/usr/bin/env node
// Asking the weather (B43): for a place, the next hours of the weather in words and numbers at the world's pace (WeatherAhead in the game): when the wind passes each wind level, when each storm arrives and leaves, when the sun sets and rises and the village's fires are lit. `storms` (B48) counts the storms overhead at several places over days. Through the open Editor, in or out of Play mode.
import * as editor from './lib/editor.mjs';

const usage = `node tools/weather.mjs [place] [--hours 3] [--from <s>] [--day-minutes <m>] [--start-hour <h>]
       [--weather-pace <x>] [--weather-start <s>] [--storm-days <d>] [--storm-minutes <m>] [--sign-minutes <m>]
       [--quiet-days <d>] [--great-share <x>] [--storm-dial <x>] [--seas-km <km>] [--seas-wide-km <km>]
       [--seas-share <x>] [--seas-great <x>] [--home-km <km>] [--home-fade-km <km>] [--home-share <x>]
       [--reach <wind level>] [--storm-in <s>]
node tools/weather.mjs storms [places...] [--days 180] [--list] [the pace's flags]
       each storm overhead (storm over 0.5) at each place over so many days of the pace (B50: game days, each the
       pace's day long) from --from: how many, the first, the shortest and longest gap between, how many have their
       middle at night (the sun below the horizon), the shortest and longest time overhead, and their signs (the
       last cirrus, high veil, grey veil and the storm's own towers before it: how many came bare, with no veil,
       how many out of order, and the least time from the first sign to the storm), their sizes (how many light,
       how many great, the shortest and longest time between great ones) and with --waves the highest sea any
       raised (the significant height, from the sea's memory of the wind as the game has it); with --list each
       one; the places by default the village, the wreck, the crossing and across20, across40, across60
node tools/weather.mjs home [places...] [--days 180] [--step 60] [--no-sea] [the pace's flags]
       the home waters (B55) at each place over so many days of the pace: how far it is from the home island's
       middle and how much of the home waters it is, how much of the time at least one storm's towers stand in sight
       (towers of 0.3 and up, within the sky's drawing range, 60 km, and above the horizon from 3 m up), the longest
       stretch with none, how far off the nearest was, the strongest wind and the highest sea there (the sea
       sampled every 2 steps); the places by default the village, the wreck and the crossing
place: here (the camera, in Play mode), crossing (the first crossing's middle, the default), village (the dock's
head), wreck (where the raft is built), lane (32 km off the village across the weather's way, to the left),
across20, across40, across60 (20, 40, 60 km off the village across the weather's way, to the right), seas (the
stormy seas' middle, B50), seasout (10 km outside the stormy seas' edge, on the far side from home), <km>km@<degrees>
(so far from the home island's middle on that compass bearing, B55: 12km@0, 8km@120), or x,z in metres.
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
const counting = positional[0] === 'storms' || positional[0] === 'home';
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
  seas: 'Storms.SeasMiddle(seed, pace)',
  seasout: 'Storms.SeasMiddle(seed, pace) + (Storms.SeasMiddle(seed, pace) - IslandPlan.Home(seed).centre).normalized * (Storms.SeasRadius(pace) + 10000f)',
  here: 'UnityEngine.Camera.main != null ? new UnityEngine.Vector2(UnityEngine.Camera.main.transform.position.x, UnityEngine.Camera.main.transform.position.z) : UnityEngine.Vector2.zero',
};
const placeCode = (name) => {
  if (places[name]) return places[name];
  const r = /^([\d.]+)km@(-?[\d.]+)$/.exec(name);
  if (r) {
    const a = Number(r[2]) * Math.PI / 180, d = Number(r[1]) * 1000;
    return `(IslandPlan.Home(seed).centre + new UnityEngine.Vector2(${(Math.sin(a) * d).toFixed(1)}f, ${(Math.cos(a) * d).toFixed(1)}f))`;
  }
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
double? stormDays = ${cs(number('--storm-days'))}, stormMinutes = ${cs(number('--storm-minutes'))}, signMinutes = ${cs(number('--sign-minutes'))}, quietDays = ${cs(number('--quiet-days'))};
double? greatShare = ${cs(number('--great-share'))}, stormDial = ${cs(number('--storm-dial'))};
if (greatShare != null) pace.greatShare = (float)greatShare.Value;
if (stormDial != null) pace.stormDial = (float)stormDial.Value;
if (greatShare != null || stormDial != null) said += ", changed by the flags";
double? seasKm = ${cs(number('--seas-km'))}, seasWide = ${cs(number('--seas-wide-km'))}, seasShare = ${cs(number('--seas-share'))}, seasGreat = ${cs(number('--seas-great'))};
if (seasKm != null) pace.seasKm = (float)seasKm.Value;
if (seasWide != null) pace.seasWideKm = (float)seasWide.Value;
if (seasShare != null) pace.seasShare = (float)seasShare.Value;
if (seasGreat != null) pace.seasGreat = (float)seasGreat.Value;
if (seasKm != null || seasWide != null || seasShare != null || seasGreat != null) said += ", changed by the flags";
double? homeKm = ${cs(number('--home-km'))}, homeFade = ${cs(number('--home-fade-km'))}, homeShare = ${cs(number('--home-share'))};
if (homeKm != null) pace.homeKm = (float)homeKm.Value;
if (homeFade != null) pace.homeFadeKm = (float)homeFade.Value;
if (homeShare != null) pace.homeShare = (float)homeShare.Value;
if (homeKm != null || homeFade != null || homeShare != null) said += ", changed by the flags";
if (stormDays != null) pace.stormDays = (float)stormDays.Value;
if (stormMinutes != null) pace.stormMinutes = (float)stormMinutes.Value;
if (signMinutes != null) pace.signMinutes = (float)signMinutes.Value;
if (quietDays != null) pace.quietDays = (float)quietDays.Value;
if (stormDays != null || stormMinutes != null || signMinutes != null || quietDays != null) said += ", changed by the flags";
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

const countCode = (name, days, list, waves) => `${paceCode}
double from = (double)(${number('--from') ?? 0});
var place = ${placeCode(name)};
var inv = System.Globalization.CultureInfo.InvariantCulture;
float latitude = sky != null ? sky.latitude : 15f;
double span = ${days} * pace.DaySeconds;
var storms = WeatherAhead.Storms(seed, place, from, span, pace);
var r = new System.Text.StringBuilder();
r.Append(string.Format(inv, "{0}|{1:0}|{2:0}|{3}|{4}|{5:0.0}|", "${name}", place.x, place.y, storms.Count, said + "; " + pace, span / 3600.0));
double overheadAll = 0.0;
foreach (var st in storms) overheadAll += (double.IsNaN(st.leaves) ? from + span : st.leaves) - st.arrives;
double first = storms.Count > 0 ? storms[0].arrives - from : double.NaN, least = double.PositiveInfinity, most = 0.0, longest = 0.0, shortest = double.PositiveInfinity, leastLead = double.PositiveInfinity;
int night = 0, bare = 0, outOfOrder = 0, great = 0, light = 0;
double lastGreat = double.NaN, greatLeast = double.PositiveInfinity, greatMost = 0.0;
float seaMost = 0f, seaLight = 0f, seaMiddling = 0f, seaGreat = 0f;
var each = new System.Text.StringBuilder();
for (int i = 0; i < storms.Count; i++)
{
    var st = storms[i];
    if (i > 0) { double gap = st.arrives - storms[i - 1].arrives; least = System.Math.Min(least, gap); most = System.Math.Max(most, gap); }
    double over = double.IsNaN(st.leaves) ? double.NaN : st.leaves - st.arrives;
    if (!double.IsNaN(over)) { longest = System.Math.Max(longest, over); shortest = System.Math.Min(shortest, over); }
    double middle = double.IsNaN(st.leaves) ? st.arrives : 0.5 * (st.arrives + st.leaves);
    float hour = pace.HourAt(middle, 0f);
    bool dark = Sky.SunDirection(hour, latitude).y < 0f;
    if (dark) night++;
    var signs = WeatherAhead.SignsBefore(seed, place, st.arrives, pace);
    if (signs.Bare) bare++;
    if (!signs.InOrder) outOfOrder++;
    double lead = st.arrives - signs.First;
    if (!double.IsNaN(lead)) leastLead = System.Math.Min(leastLead, lead);
    string kind = Storms.Kind(st.size);
    if (kind == "light") light++;
    if (kind == "great")
    {
        great++;
        if (!double.IsNaN(lastGreat)) { greatLeast = System.Math.Min(greatLeast, st.arrives - lastGreat); greatMost = System.Math.Max(greatMost, st.arrives - lastGreat); }
        lastGreat = st.arrives;
    }
    float sea = ${waves ? 'WeatherAhead.HighestSea(seed, place, st, pace)' : 'float.NaN'};
    if (!float.IsNaN(sea))
    {
        seaMost = System.Math.Max(seaMost, sea);
        if (kind == "light") seaLight = System.Math.Max(seaLight, sea); else if (kind == "great") seaGreat = System.Math.Max(seaGreat, sea); else seaMiddling = System.Math.Max(seaMiddling, sea);
    }
    ${list ? `each.Append(string.Format(inv, "{0:0.0} {1:0.0} {2:0.00} {3:0.00} {4} {5:0.0} {6:0.0} {7:0.0} {8:0.0} {9:0.00} {10:0.00};", st.arrives, over, st.most, hour, dark ? 1 : 0, st.arrives - signs.cirrus, st.arrives - signs.high, st.arrives - signs.mid, st.arrives - signs.towers, st.size, sea));` : ''}
}
r.Append(string.Format(inv, "{0:0.0}|{1:0}|{2:0}|{3:0}|{4:0}|{5}|{6}|{7}|{8:0}|{9}|{10}|{11:0}|{12:0}|{13:0.00}|{14:0.00}|{15:0.00}|{16:0.00}|{17:0.000}|", first, least, most, shortest, longest, night, bare, outOfOrder, leastLead, light, great, greatLeast, greatMost, seaMost, seaLight, seaMiddling, seaGreat, overheadAll / span));
r.Append(each.ToString());
return r.ToString();`;

const homeCode = (name, days, step, sea) => `${paceCode}
double from = (double)(${number('--from') ?? 0});
var place = ${placeCode(name)};
var inv = System.Globalization.CultureInfo.InvariantCulture;
float latitude = sky != null ? sky.latitude : 15f, cloudBase = sky != null ? sky.cloudBase : 1500f, cloudTop = sky != null ? sky.cloudTop : 11000f;
const float earth = 6371000f, eye = 3f, range = 60000f;
double span = ${days} * pace.DaySeconds, step = ${step};
var all = new WeatherCells.Systems(); var s = new WeatherCells.Systems();
var waves = new SeaWaves(); var energy = new float[SeaWaves.BankSize]; var scratch = new float[SeaWaves.BankSize];
int samples = 0, seen = 0, seenNear = 0, run = 0, runMost = 0, k = 0;
double runMostEnds = from;
float nearMost = 0f, nearLeast = float.MaxValue, windMost = 0f, seaMost = 0f; double windAt = from, seaAt = from;
for (double t = from; t < from + span; t += step, k++)
{
    Storms.Gather(seed, pace.Weather(t), pace, place, range, all);
    float near = float.MaxValue;
    for (int n = 0; n < Storms.Count(all); n++)
    {
        var site = all.sites[n];
        if (site.towers < WeatherAhead.TowersAt) continue;
        float d = (site.at - place).magnitude;
        if (d > range) continue;
        float top = cloudBase + site.towers * UnityEngine.Mathf.Lerp(0.6f, 1f, site.size) * (cloudTop - cloudBase);
        if (UnityEngine.Mathf.Sqrt(2f * earth * top) + UnityEngine.Mathf.Sqrt(2f * earth * eye) < d) continue;
        near = UnityEngine.Mathf.Min(near, d);
    }
    samples++;
    if (near <= 30000f) seenNear++;
    if (near < float.MaxValue) { seen++; run = 0; nearMost = UnityEngine.Mathf.Max(nearMost, near); nearLeast = UnityEngine.Mathf.Min(nearLeast, near); }
    else if (++run > runMost) { runMost = run; runMostEnds = t; }
    var m = WeatherAhead.At(seed, place, t, pace, 0f, latitude, s);
    if (m.strength > windMost) { windMost = m.strength; windAt = t; }
    if (${sea ? 'true' : 'false'} && k % 2 == 0)
    {
        float h = WeatherAhead.Sea(seed, place, t, pace, waves, energy, scratch, s);
        if (h > seaMost) { seaMost = h; seaAt = t; }
    }
}
var home = Storms.Home(place, IslandPlan.Home(seed).centre, pace);
return string.Join("|", "${name}", place.x.ToString("0", inv), place.y.ToString("0", inv), ((place - IslandPlan.Home(seed).centre).magnitude / 1000f).ToString("0.0", inv), home.ToString("0.00", inv),
  said + "; " + pace, (span / 3600.0).ToString("0.0", inv), samples, seen, (runMost * step).ToString("0", inv), runMostEnds.ToString("0", inv), nearLeast.ToString("0", inv), nearMost.ToString("0", inv),
  windMost.ToString("0.00", inv), windAt.ToString("0", inv), seaMost.ToString("0.00", inv), seaAt.ToString("0", inv), seenNear);`;

async function homeWaters() {
  const days = number('--days') ?? 180, step = number('--step') ?? 60, sea = !args.includes('--no-sea');
  const names = positional.length > 1 ? positional.slice(1) : ['village', 'wreck', 'crossing'];
  await editor.ready();
  let said = false;
  for (const name of names) {
    const v = editor.text(await editor.evaluate(homeCode(name, days, step, sea), { timeoutSeconds: 3600 })).split('|');
    if (!said) { console.log(`The home waters over ${days} days of the pace (${v[6]} hours of the world's clock) from ${number('--from') ?? 0} s, every ${step} s, seed 1 (${v[5]}):`); said = true; }
    const n = Number(v[7]), seen = Number(v[8]);
    console.log(`  ${v[0].padEnd(12)} (${v[1]}, ${v[2]}), ${v[3]} km from the home island's middle, ${v[4]} of the home waters`);
    console.log(`      a storm's towers in sight ${(100 * seen / n).toFixed(1)}% of the time, the longest stretch with none ${(Number(v[9]) / 60).toFixed(1)} min (ending at ${clock(Number(v[10]))}), the nearest in sight ${seen ? (Number(v[11]) / 1000).toFixed(1) + ' to ' + (Number(v[12]) / 1000).toFixed(1) + ' km off' : '-'}; within 30 km ${(100 * Number(v[17]) / n).toFixed(1)}% of the time`);
    console.log(`      the strongest wind wind level ${v[13]} (at ${clock(Number(v[14]))})${sea ? `, the highest sea ${v[15]} m (at ${clock(Number(v[16]))})` : ''}`);
  }
}

const clock = (s) => {
  if (!Number.isFinite(s)) return '-';
  const h = Math.floor(s / 3600), m = Math.floor((s % 3600) / 60);
  return `${h} h ${String(m).padStart(2, '0')} min`;
};

async function count() {
  const days = number('--days') ?? 180;
  const list = args.includes('--list'), waves = args.includes('--waves');
  const names = positional.length > 1 ? positional.slice(1) : ['village', 'wreck', 'crossing', 'across20', 'across40', 'across60'];
  await editor.ready();
  const rows = [];
  for (const name of names) {
    const v = editor.text(await editor.evaluate(countCode(name, days, list, waves), { timeoutSeconds: 3600 })).split('|');
    rows.push({ name: v[0], x: v[1], z: v[2], n: Number(v[3]), said: v[4], hours: Number(v[5]), first: Number(v[6]), least: Number(v[7]), most: Number(v[8]),
      shortest: Number(v[9]), longest: Number(v[10]), night: Number(v[11]), bare: Number(v[12]), disorder: Number(v[13]), lead: Number(v[14]), light: Number(v[15]), great: Number(v[16]), greatLeast: Number(v[17]), greatMost: Number(v[18]),
      sea: Number(v[19]), seaLight: Number(v[20]), seaMiddling: Number(v[21]), seaGreat: Number(v[22]), share: Number(v[23]), list: v[24] ?? '' });
  }
  const mins = (s) => (Number.isFinite(s) ? (s / 60).toFixed(1) : '-');
  console.log(`Storms overhead (storm over 0.5) over ${days} days of the pace (${rows[0].hours} hours of the world's clock) from ${number('--from') ?? 0} s, seed 1 (${rows[0].said}):`);
  console.log('  place        where (x, z)          storms  every (min)  the first     gaps (min)    overhead (min)  at night   bare  out of order  first sign (min, least)');
  for (const r of rows) {
    const every = r.n ? mins(r.hours * 3600 / r.n) : '-';
    const night = r.n ? `${r.night} (${Math.round(100 * r.night / r.n)}%)` : '-';
    console.log(`  ${r.name.padEnd(12)} (${r.x}, ${r.z})`.padEnd(37) + `${String(r.n).padStart(6)}  ${every.padStart(11)}  ${clock(r.first).padEnd(12)}  ${(r.n > 1 ? mins(r.least) + ' to ' + mins(r.most) : '-').padEnd(12)}  ${(r.n ? mins(r.shortest) + ' to ' + mins(r.longest) : '-').padEnd(14)}  ${night.padEnd(9)}  ${String(r.bare).padStart(4)}  ${String(r.disorder).padStart(12)}  ${mins(r.lead).padStart(10)}`);
    const pc = (k) => (r.n ? `${k} (${Math.round(100 * k / r.n)}%)` : '-');
    console.log(`      a storm overhead ${(100 * r.share).toFixed(1)}% of the time; sizes: ${pc(r.light)} light, ${pc(r.n - r.light - r.great)} middling, ${pc(r.great)} great; between great ones ${r.great > 1 ? mins(r.greatLeast) + ' to ' + mins(r.greatMost) + ' min' : '-'}` +
      (waves ? `; the highest sea ${r.sea.toFixed(2)} m (light ${r.seaLight.toFixed(2)}, middling ${r.seaMiddling.toFixed(2)}, great ${r.seaGreat.toFixed(2)})` : ''));
    if (list && r.list) for (const e of r.list.split(';').filter(Boolean)) {
      const [a, d, m, h, dark, c, hv, gv, tw, size, sea] = e.split(' ').map(Number);
      const kind = size < 1 / 3 ? 'light' : size < 0.75 ? 'middling' : 'great';
      console.log(`      ${a.toFixed(1).padStart(10)} s (${clock(a)}), ${kind} (${size.toFixed(2)}), overhead ${Number.isFinite(d) ? mins(d) + ' min' : 'to the end'}, at most ${m.toFixed(2)}, its middle at ${h.toFixed(1)} h${dark ? ' (night)' : ''}; signs before it (min): cirrus ${mins(c)}, high veil ${mins(hv)}, grey veil ${mins(gv)}, towers ${mins(tw)}${Number.isFinite(sea) ? `; the sea to ${sea.toFixed(2)} m` : ''}`);
    }
  }
}

try {
  if (positional[0] === 'storms') await count();
  else if (positional[0] === 'home') await homeWaters();
  else {
    await editor.ready();
    console.log(editor.text(await editor.evaluate(code, { timeoutSeconds: 300 })).trimEnd());
  }
} catch (e) { editor.fail(e); }
