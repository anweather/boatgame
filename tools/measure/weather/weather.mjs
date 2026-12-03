#!/usr/bin/env node
// Asking the weather (B43): for a place, the next hours of the weather in words and numbers at the world's pace (WeatherAhead in the game): when the wind passes each wind level, when each storm arrives and leaves, when the sun sets and rises and the village's fires are lit. `storms` (B48) counts the storms overhead at several places over days; `breeze` (B61) the land and sea breezes at a place by the hour. Through the open Editor, in or out of Play mode, or with --core through the .NET build of the same code (core/, T08), on a machine with no Unity.
import { existsSync, readFileSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import * as core from '../../lib/core.mjs';
import { machine, root } from '../../lib/machine.mjs';
import { flagsRefused, paceFlagsFrom, paceOwnFlags } from '../../lib/weather-flags.mjs';
import { compareWaves, differences, keptFile, readWaves, sayDifferences, waveColumns } from '../../lib/tables.mjs';

const usage = `node tools/measure/weather/weather.mjs [place] [--hours 3] [--from <s>] [--day-minutes <m>] [--start-hour <h>]
       [--weather-pace <x>] [--weather-start <s>] [--storm-days <d>] [--storm-minutes <m>] [--sign-minutes <m>]
       [--quiet-days <d>] [--great-share <x>] [--storm-dial <x>] [--seas-km <km>] [--seas-wide-km <km>]
       [--seas-share <x>] [--seas-great <x>] [--home-km <km>] [--home-fade-km <km>] [--home-share <x>]
       [--sea-breeze <level>] [--land-breeze <level>] [--breeze-km <km>] [--reach <wind level>] [--storm-in <s>] [--core | --both]
node tools/measure/weather/weather.mjs storms [places...] [--days 180] [--list] [the pace's flags] [--core | --both]
       each storm overhead (storm over 0.5) at each place over so many days of the pace (B50: game days, each the
       pace's day long) from --from: how many, the first, the shortest and longest gap between, how many have their
       middle at night (the sun below the horizon), the shortest and longest time overhead, and their signs (the
       last cirrus, high veil, grey veil and the storm's own towers before it: how many came bare, with no veil,
       how many out of order, and the least time from the first sign to the storm), their sizes (how many light,
       how many great, the shortest and longest time between great ones) and with --waves the highest sea any
       raised (the significant height, from the sea's memory of the wind as the game has it); with --list each
       one; the places by default the village, the wreck, the crossing and across20, across40, across60
node tools/measure/weather/weather.mjs home [places...] [--days 180] [--step 60] [--no-sea] [the pace's flags] [--core | --both]
       the home waters (B55) at each place over so many days of the pace: how far it is from the home island's
       middle and how much of the home waters it is, how much of the time at least one storm's towers stand in sight
       (towers of 0.3 and up, within the sky's drawing range, 60 km, and above the horizon from 3 m up), the longest
       stretch with none, how far off the nearest was, the strongest wind and the highest sea there (the sea
       sampled every 2 steps); the places by default the village, the wreck and the crossing
node tools/measure/weather/weather.mjs breeze [place, default village] [--day <n>] [--light] [--strong] [the pace's flags] [--core | --both]
       the land and sea breezes (B61) at a place over one day of the pace, every game hour: the weather's own wind,
       the breeze alone, the wind felt (each the way it blows toward and its wind level), how far the wind felt is
       from straight off the island (its middle to the place) and what the breeze adds to the weather's own; the day
       --day (from 1), or with --light the first day whose own wind stays under wind level 2 all day, or with
       --strong the first whose own wind reaches 3.9 (the home waters never blow that hard: with --home-share 1)
node tools/measure/weather/weather.mjs breeze reach [the pace's flags] [--core | --both]
       the breeze alone, in no weather of its own, along the way out from the home island past the village's dock
       (from the island's middle through the dock's head), at the shore and 0.5 to 6 km out, at the land breeze's
       strongest hour and the sea breeze's: its wind level and its share of the strength at the shore
node tools/measure/weather/weather.mjs passes [--days 180] [--seeds 1,5,9,13] [--overhead] [the pace's flags] [--core | --both]
       the storms that pass near the village and three other islands at its latitude (W20: the islands nearest
       30, 60 and 90 km east and west of home, 20 km or more from it and out of the stormy seas) for each seed, with
       the home waters and the stormy seas each as set and switched off (homeShare 1, seasShare 0): how many storms'
       middles came within 1, 3 and 10 km of each while overhead (StormPasses), and with --overhead how many were
       overhead at the place itself (as storms counts them; slower)
node tools/measure/weather/weather.mjs kinds [--core | --both]
       every kind of weather (W01, WeatherKind): its name, its settings (each with its flag, default, range and what it
       does) and its warning signs in order (each with its lead, a share of the kind's own, and the level it shows at)
node tools/measure/weather/weather.mjs kind <name> [places...] [--days 180] [--list] [the pace's flags] [--core | --both]
       one kind of weather at each place over so many days of the pace, from the kind's one answer (how much of it is
       here, and when it comes and goes): how much of it is here at --from, how many times it came (over its own
       threshold, 0.5 for most), the first, the gaps, how long each stayed, the share of the time it was here, and its
       warning signs: how many came bare (a sign it must have missing), how many out of order, and the least time from
       the first sign; with --list each one; the places by default the six of B50 (as storms)
node tools/measure/weather/weather.mjs calm [places...] [--days 180] [--list] [the pace's flags] [--core | --both]
       the calms (B59) at each place over so many days of the pace: how many against the set rate (the span over
       calmDays), the first, the gaps, how long each stayed (its wind under a twentieth), the share of the time, the
       wind in each one's middle at most (m/s and wind level), how many met a storm overhead and how many had a storm's
       sign showing (0.4) at the place while they lasted, their signs (bare, out of order, the least time from the first)
       and how wide their regions were across (the narrowest and widest, through the region's middle); with --list each
       one; the places by default the village, the crossing and across20, across40, across60 (20 km apart)
node tools/measure/weather/weather.mjs fog [places...] [--days 180] [--list] [the pace's flags] [--core | --both]
       the fogs (B60) at each place over so many days of the pace: how many against the set rate (the span over
       fogDays), the first, the gaps, how long each stayed (fog over 0.5: you see about a kilometre or less), the share
       of the time, how many came within an hour of dawn and how many after rain there (it rained there at most an hour
       before its first sign, fogSignMinutes before it, or since), and how many either, the
       strongest wind level in it (and in its signs before it), how far you could see at each one's thickest (the least and
       the most of those, and how many within 25% of fogSee), and its signs (bare, out of order, the least time from the
       first); with --list each one, its hour and its signs' leads; the places by default the village, the crossing and
       across20, across40, across60 (20 km apart)
node tools/measure/weather/weather.mjs waves [--count 100] [the pace's flags] [--core | --both]
       the sea (SeaWaves, D3) at so many places and times round the home island: the significant height from the
       sea's memory of the wind, the water's height and velocity at a point and how high the waves lift the place
node tools/measure/weather/weather.mjs swell [crossing or a place] [--minutes 60] [--step 1] [--from <s>] [the pace's flags] [--core | --both]
       the swell (H02) a minute at a time on the way from the village's dock to the nearest island (crossing) or to a
       place: the way it comes from, its height, length and period, beside the wind sea's way, height and period
node tools/measure/weather/weather.mjs lane [--hours 100] [--raft 1.7] [--canoe 2.6] [--every 10] [the pace's flags] [--core | --both]
       the home lane (K17): from home to the nearest great city; the storms over the village, the lane's middle and
       20 km off it, how often and their warning signs' lead; and the raft's and canoe's crossings along it, one
       setting off every so many minutes, and how many met a storm
node tools/measure/weather/weather.mjs script [--core | --both]
       tools/measure/weather/weather.cs (the weather at one place over time, the map's sky, the cost of a bake)
node tools/measure/weather/weather.mjs kept
       writes the Editor's answers to the questions the .NET tests ask (core/Tests/editor-numbers.txt), out of Play
       mode; run it after changing the weather or the sea's code, and commit it
place: here (the camera, in Play mode), crossing (the first crossing's middle, the default), village (the dock's
head), wreck (where the raft is built), lane (32 km off the village across the weather's way, to the left),
across20, across40, across60 (20, 40, 60 km off the village across the weather's way, to the right), seas (the
stormy seas' middle, B50), seasout (10 km outside the stormy seas' edge, on the far side from home), <km>km@<degrees>
(so far from the home island's middle on that compass bearing, B55: 12km@0, 8km@120), or x,z in metres.
The settings are the game's own: in Play mode the pace it is playing at, else pace.json beside the save if there
is one, else the defaults; each flag sets one of them. --from is the world's clock to start from (default 0, or
now in Play mode). --reach prints when the wind first reaches a wind level; --storm-in prints the weather's start
that brings the next storm here that many seconds after --from.
--core works the tables out in the .NET build (core/, dotnet 8 or later; the default pace and the flags, seed 1)
with no Editor; --both asks the Editor and the .NET build and says where they differ.`;

const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : undefined; };
const number = (name) => {
  const v = flag(name);
  if (v === undefined) return undefined;
  if (!Number.isFinite(Number(v))) { console.error(`${name} wants a number, not ${v}`); process.exit(1); }
  return Number(v);
};
const switches = new Set(['--list', '--waves', '--no-sea', '--core', '--both', '--light', '--strong', '--overhead']);
const taken = new Set();
for (let i = 0; i < args.length; i++) if (args[i].startsWith('--')) { taken.add(i); if (!switches.has(args[i])) taken.add(i + 1); }
const positional = args.filter((a, i) => !taken.has(i));
const counting = positional[0] === 'storms' || positional[0] === 'home' || positional[0] === 'breeze' || positional[0] === 'kind' || positional[0] === 'calm' || positional[0] === 'fog';
const place = (counting ? positional[1] : positional[0]) ?? 'crossing';
const hours = number('--hours') ?? 3;
const source = args.includes('--both') ? 'both' : args.includes('--core') ? 'core' : 'editor';
const given = [];
for (let i = 0; i + 1 < args.length; i++) if (args[i].startsWith('--') && !switches.has(args[i]) && Number.isFinite(Number(args[i + 1]))) given.push(args[i], args[i + 1]);

const answerCode = (words) => `
var sky = SkyInScene.Handed.InScene;
int seed = sky != null ? sky.seed : Sky.DefaultSeed;
bool playing = UnityEngine.Application.isPlaying;
var pace = playing ? Pace.Settings : (Pace.InFile(out var kept) ? kept : PaceSettings.Default);
string said = playing ? "the pace the game is playing at" : Pace.InFile(out _) ? "the pace in " + Pace.FilePath : "the default pace";
var cam = UnityEngine.Camera.main;
UnityEngine.Vector2? here = playing && cam != null ? new UnityEngine.Vector2(cam.transform.position.x, cam.transform.position.z) : (UnityEngine.Vector2?)null;
return WeatherTables.Answer(new string[] { ${words.map((w) => JSON.stringify(String(w))).join(', ')} }, seed, pace, said,
    sky != null ? sky.latitude : Sky.DefaultLatitude, sky != null ? sky.cloudBase : Sky.DefaultCloudBase, sky != null ? sky.cloudTop : Sky.DefaultCloudTop,
    sky != null && playing ? sky.HourShift : 0f, playing ? GameClock.World : 0.0, here);`;

let editorReady = false;
async function fromEditor(code) {
  if (!editorReady) { await editor.ready(); editorReady = true; }
  return editor.text(await editor.evaluate(code, { timeoutSeconds: 3600 }));
}

const comparisons = [];
async function ask(words, { code = answerCode(words), skip } = {}) {
  if (source === 'core') return core.ask(words);
  const fromUnity = await fromEditor(code);
  if (source === 'both') comparisons.push({ words, found: differences(fromUnity, core.ask(words), { skip }) });
  return fromUnity;
}

function sayComparisons() {
  if (source !== 'both' || comparisons.length === 0) return;
  const found = comparisons.flatMap((c) => c.found);
  console.log(`\nThe .NET build's answers against the Editor's (${comparisons.length} asked): ${sayDifferences(found)}`);
}

function sayWhere() {
  if (source !== 'core') return;
  console.log('(the .NET build takes the default pace and the flags, not a pace.json the Editor may have in its own save folder)');
  console.log('(worked out by the .NET build, core/, not the Editor)');
}

const clock = (s) => {
  if (!Number.isFinite(s)) return '-';
  const h = Math.floor(s / 3600), m = Math.floor((s % 3600) / 60);
  return `${h} h ${String(m).padStart(2, '0')} min`;
};

async function homeWaters() {
  const days = number('--days') ?? 180, step = number('--step') ?? 60, sea = !args.includes('--no-sea');
  const names = positional.length > 1 ? positional.slice(1) : ['village', 'wreck', 'crossing'];
  let said = false;
  for (const name of names) {
    const v = (await ask(['home', name, days, step, sea ? 1 : 0, ...given].map(String))).split('|');
    if (!said) { console.log(`The home waters over ${days} days of the pace (${v[6]} hours of the world's clock) from ${number('--from') ?? 0} s, every ${step} s, seed 1 (${v[5]}):`); said = true; }
    const n = Number(v[7]), seen = Number(v[8]);
    console.log(`  ${v[0].padEnd(12)} (${v[1]}, ${v[2]}), ${v[3]} km from the home island's middle, ${v[4]} of the home waters`);
    console.log(`      a storm's towers in sight ${(100 * seen / n).toFixed(1)}% of the time, the longest stretch with none ${(Number(v[9]) / 60).toFixed(1)} min (ending at ${clock(Number(v[10]))}), the nearest in sight ${seen ? (Number(v[11]) / 1000).toFixed(1) + ' to ' + (Number(v[12]) / 1000).toFixed(1) + ' km off' : '-'}; within 30 km ${(100 * Number(v[17]) / n).toFixed(1)}% of the time, the longest stretch with none within 30 km ${(Number(v[18]) / 60).toFixed(1)} min, the longest with one ${(Number(v[19]) / 60).toFixed(1)} min`);
    console.log(`      the strongest wind wind level ${v[13]} (at ${clock(Number(v[14]))})${sea ? `, the highest sea ${v[15]} m (at ${clock(Number(v[16]))})` : ''}`);
  }
}

const options = new Set(['--days', '--hours', '--from', '--step', '--minutes', '--count', '--day', '--reach', '--storm-in', '--seeds']);

async function checkFlags() {
  const asked = args.filter((a) => a.startsWith('--') && !switches.has(a) && !options.has(a));
  if (asked.length === 0) return;
  const paceFlags = asked.every((a) => paceOwnFlags.includes(a)) ? new Set(paceOwnFlags) : paceFlagsFrom(await ask(['kinds']));
  const refused = flagsRefused(args, { switches: new Set([...switches, '--help']), options, paceFlags });
  if (refused.length === 0) return;
  for (const r of refused) console.error(r);
  process.exit(1);
}

async function passes() {
  const days = number('--days') ?? 180, seeds = flag('--seeds') ?? '1,5,9,13', overhead = args.includes('--overhead');
  if (!/^-?\d+(,-?\d+)*$/.test(seeds)) { console.error(`--seeds wants seeds apart by commas, not ${seeds}`); process.exit(1); }
  const [said, ...lines] = (await ask(['passes', seeds, days, overhead ? 1 : 0, ...given].map(String))).trimEnd().split('\n');
  console.log(`Storms passing near the village and three other islands over ${days} days of the pace (${said}):`);
  console.log(`  seed  switches          place        where (x, z)          within 1 km  3 km  10 km${overhead ? '  overhead' : ''}`);
  for (const line of lines) {
    const [seed, sw, place, x, z, within, over] = line.split('|');
    const [a, b, c] = within.split(' ');
    console.log(`  ${seed.padStart(4)}  ${sw.padEnd(16)}  ${place.padEnd(11)}  ${`(${x}, ${z})`.padEnd(20)}  ${a.padStart(11)}  ${b.padStart(4)}  ${c.padStart(5)}${overhead ? over.padStart(10) : ''}`);
  }
}

async function count() {
  const days = number('--days') ?? 180;
  const list = args.includes('--list'), waves = args.includes('--waves');
  const names = positional.length > 1 ? positional.slice(1) : ['village', 'wreck', 'crossing', 'across20', 'across40', 'across60'];
  const rows = [];
  for (const name of names) {
    const v = (await ask(['count', name, days, list ? 1 : 0, waves ? 1 : 0, ...given].map(String))).split('|');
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

async function kinds() {
  const out = await ask(['kinds']);
  for (const line of out.split('\n').filter(Boolean)) {
    const [name, over, settings, signs] = line.split('|');
    console.log(`${name} (here when over ${over}):`);
    for (const s of settings.split(';').filter(Boolean)) {
      const [setting, flag, byDefault, least, most, ...what] = s.split(' ');
      console.log(`  ${setting.padEnd(16)} -${flag.padEnd(20)} ${byDefault.padStart(6)} (${least} to ${most})  ${what.join(' ')}`);
    }
    const listed = signs.split(';').filter(Boolean);
    if (listed.length) console.log(`  its warning signs, in order: ${listed.map((x) => { const w = x.split(' '); const [ordered, needed, at, lead] = [w.pop(), w.pop(), w.pop(), w.pop()]; return `${w.join(' ')} (from ${lead} of its lead, at ${at}${needed === '1' ? ', bare without it' : ''}${ordered === '1' ? '' : ', not in the order'})`; }).join(', ')}`);
  }
}

async function kind() {
  const name = positional[1];
  if (!name) { console.error('kind wants a name: node tools/measure/weather/weather.mjs kinds lists them'); process.exit(1); }
  const days = number('--days') ?? 180, list = args.includes('--list');
  const names = positional.length > 2 ? positional.slice(2) : ['village', 'wreck', 'crossing', 'across20', 'across40', 'across60'];
  const mins = (s) => (Number.isFinite(Number(s)) ? (Number(s) / 60).toFixed(1) : '-');
  let said = false;
  for (const place of names) {
    const v = (await ask(['kind', name, place, days, list ? 1 : 0, ...given].map(String))).split('|');
    if (!said) { console.log(`${v[0]} over ${days} days of the pace (${v[5]} hours of the world's clock) from ${number('--from') ?? 0} s, seed 1 (${v[4]}):`); said = true; }
    const n = Number(v[7]);
    console.log(`  ${v[1].padEnd(12)} (${v[2]}, ${v[3]}): ${v[6]} of it here at the start; came ${n} times${n ? `, first after ${clock(Number(v[8]))}, gaps ${n > 1 ? mins(v[9]) + ' to ' + mins(v[10]) + ' min' : '-'}, stayed ${mins(v[11])} to ${mins(v[12])} min` : ''}; here ${(100 * Number(v[13])).toFixed(1)}% of the time` +
      (v[14] === '-' ? '; no warning signs' : `; bare ${v[14]}, out of order ${v[15]}, the first sign at least ${mins(v[16])} min before`));
    if (list && v[18]) {
      const signs = v[17].split(';').filter(Boolean);
      for (const e of v[18].split(';').filter(Boolean)) {
        const [comes, goes, most, ...before] = e.split(' ');
        console.log(`      ${Number(comes).toFixed(1).padStart(10)} s (${clock(Number(comes))}) to ${goes === 'NaN' ? 'the end' : Number(goes).toFixed(1) + ' s'}, at most ${most}${before.length ? '; signs before it (min): ' + before.map((b, i) => `${signs[i]} ${mins(b)}`).join(', ') : ''}`);
      }
    }
  }
}

async function calms() {
  const days = number('--days') ?? 180, list = args.includes('--list');
  const names = positional.length > 1 ? positional.slice(1) : ['village', 'crossing', 'across20', 'across40', 'across60'];
  const mins = (s) => (Number.isFinite(Number(s)) ? (Number(s) / 60).toFixed(1) : '-');
  let said = false;
  const rows = [];
  for (const place of names) {
    const v = (await ask(['calm', place, days, list ? 1 : 0, ...given].map(String))).split('|');
    if (!said) { console.log(`Calms over ${days} days of the pace (${v[4]} hours of the world's clock) from ${number('--from') ?? 0} s, seed 1 (${v[3]}):`); said = true; }
    const n = Number(v[5]), set = Number(v[6]);
    rows.push({ place: v[0], n, set });
    console.log(`  ${v[0].padEnd(10)} (${v[1]}, ${v[2]}): ${n} calms, ${(n / set).toFixed(2)} of the set rate (${set}); ${n ? `first after ${clock(Number(v[7]))}, gaps ${n > 1 ? mins(v[8]) + ' to ' + mins(v[9]) + ' min' : '-'}, each ${mins(v[10])} to ${mins(v[11])} min, ${(100 * Number(v[12])).toFixed(1)}% of the time; ` : ''}` +
      `the wind in a calm's middle at most ${v[13]} m/s (wind level ${v[14]}); meeting a storm overhead ${v[15]} (of ${v[17]} storms there), with a storm's sign showing ${v[16]}; signs bare ${v[18]}, out of order ${v[19]}, the first at least ${mins(v[20])} min before; ${n ? `the region ${v[21]} to ${v[22]} km across` : ''}`);
    if (list && v[23]) {
      for (const e of v[23].split(';').filter(Boolean)) {
        const [comes, goes, wind, level, storm, narrow, wide, ...before] = e.split(' ');
        console.log(`      ${Number(comes).toFixed(1).padStart(10)} s (${clock(Number(comes))}) for ${goes === 'NaN' ? 'to the end' : mins(Number(goes) - Number(comes)) + ' min'}, the wind in its middle ${wind} m/s (level ${level})${storm === '1' ? ', MEETS A STORM' : storm === '2' ? ', a storm\'s sign showing' : ''}, ${narrow} to ${wide} km across${before.length ? '; signs before it (min): ' + before.map((b, i) => `${['the wind eases', 'the clouds stand still', 'the wind eases again'][i]} ${mins(b)}`).join(', ') : ''}`);
      }
    }
  }
  const home = ['village', 'crossing'];
  const out = rows.filter((r) => (home.includes(r.place) && r.n / r.set < 0.5) || r.n / r.set > 2);
  const short = rows.filter((r) => !home.includes(r.place) && r.n / r.set < 0.5);
  console.log(out.length ? `outside the rate (0.5 to 2 times in the home waters and on the crossing, at most 2 elsewhere): ${out.map((r) => `${r.place} ${(r.n / r.set).toFixed(2)}`).join(', ')}` : 'every place within the rate (0.5 to 2 times in the home waters and on the crossing, at most 2 elsewhere)');
  if (short.length) console.log(`below 0.5 in stormy waters, allowed (the user, 2026-11-17): ${short.map((r) => `${r.place} ${(r.n / r.set).toFixed(2)}`).join(', ')}`);
}

async function fogs() {
  const days = number('--days') ?? 180, list = args.includes('--list');
  const names = positional.length > 1 ? positional.slice(1) : ['village', 'crossing', 'across20', 'across40', 'across60'];
  const mins = (s) => (Number.isFinite(Number(s)) ? (Number(s) / 60).toFixed(1) : '-');
  const names3 = ['the wind falls light', 'a haze', 'a grey wall'];
  let said = false;
  const rows = [];
  for (const place of names) {
    const v = (await ask(['fog', place, days, list ? 1 : 0, ...given].map(String))).split('|');
    if (!said) { console.log(`Fogs over ${days} days of the pace (${v[4]} hours of the world's clock) from ${number('--from') ?? 0} s, seed 1 (${v[3]}):`); said = true; }
    const n = Number(v[5]), set = Number(v[6]);
    rows.push({ place: v[0], n, set, either: Number(v[15]), wind: Number(v[16]), thick: Number(v[19]), bare: Number(v[20]), order: Number(v[21]), lead: Number(v[22]), signWind: Number(v[23]) });
    console.log(`  ${v[0].padEnd(10)} (${v[1]}, ${v[2]}): ${n} fogs, ${(n / set).toFixed(2)} of the set rate (${set}); ${n ? `first after ${clock(Number(v[7]))}, gaps ${n > 1 ? mins(v[8]) + ' to ' + mins(v[9]) + ' min' : '-'}, each ${mins(v[10])} to ${mins(v[11])} min, ${(100 * Number(v[12])).toFixed(1)}% of the time; ` : ''}` +
      `${v[13]} within an hour of dawn, ${v[14]} after rain (at most an hour before its signs), ${v[15]} either (${n ? (100 * Number(v[15]) / n).toFixed(0) : '-'}%); the strongest wind in a fog wind level ${v[16]} (in its signs ${v[23]}); seen at the thickest ${v[17]} to ${v[18]} m, ${v[19]} within 25% of the setting; signs bare ${v[20]}, out of order ${v[21]}, the first at least ${mins(v[22])} min before`);
    if (list && v[24]) {
      for (const e of v[24].split(';').filter(Boolean)) {
        const [comes, goes, hour, dawn, rain, wind, thinnest, why, ...before] = e.split(' ');
        const h = Number(hour);
        console.log(`      ${Number(comes).toFixed(1).padStart(10)} s (${clock(Number(comes))}, ${String(Math.floor(h)).padStart(2, '0')}:${String(Math.floor((h % 1) * 60)).padStart(2, '0')} h) for ${goes === 'NaN' ? 'to the end' : mins(Number(goes) - Number(comes)) + ' min'}${dawn === '1' ? ', at dawn' : ''}${rain === '1' ? ', after rain' : ''}, wind level at most ${wind} in it, seen ${thinnest} m at its thickest, its bank's ${['own moment', 'dawn', 'after rain there'][Number(why)] ?? why}${before.length ? '; signs before it (min): ' + before.map((b, i) => `${names3[i]} ${mins(b)}`).join(', ') : ''}`);
      }
    }
  }
  const home = ['village', 'crossing'];
  const out = rows.filter((r) => (home.includes(r.place) && r.n / r.set < 0.5) || r.n / r.set > 2 || r.either <= r.n / 2 || r.wind >= 3);
  const few = rows.filter((r) => !home.includes(r.place) && r.n / r.set < 0.5);
  console.log(out.length ? `outside the spec (0.5 to 2 times the set rate at home and on the crossing, at most 2 elsewhere, over half at dawn or after rain, no wind level 3 in a fog): ${out.map((r) => r.place).join(', ')}` : 'every place within the spec: 0.5 to 2 times the set rate at home and on the crossing, at most 2 elsewhere, over half at dawn or after rain, none at wind level 3 or more in a fog');
  if (few.length) console.log(`below 0.5 in stormy waters, where a fog needs a light wind and no storm: ${few.map((r) => `${r.place} ${(r.n / r.set).toFixed(2)}`).join(', ')}`);
}

async function seaSamples() {
  const n = number('--count') ?? 100;
  const words = ['waves', n, ...given].map(String);
  const fromUnity = source === 'core' ? undefined : readWaves(await fromEditor(answerCode(words)));
  const fromCore = source === 'editor' ? undefined : readWaves(core.ask(words));
  const rows = fromUnity ?? fromCore;
  console.log(`The sea at ${n} places and times round the home island, seed 1 (SeaWaves: the sea's memory of the wind there, then the water at a point 4 m off):`);
  console.log('    #       x       z    world (s)   sea (m)  height (m)  velocity (m/s, x y z)     lifted (m)  waves');
  for (const r of rows.slice(0, 12)) {
    console.log(`  ${String(r.i).padStart(3)} ${r.x.toFixed(0).padStart(7)} ${r.z.toFixed(0).padStart(7)} ${r.world.toFixed(1).padStart(11)} ${r.sea.toFixed(3).padStart(8)} ${r.height.toFixed(4).padStart(10)}  ${[r.vx, r.vy, r.vz].map((v) => v.toFixed(3).padStart(7)).join(' ')}   ${r.lifted.toFixed(4).padStart(9)}  ${r.count}/${r.drawn}`);
  }
  if (rows.length > 12) console.log(`  ... and ${rows.length - 12} more`);
  const most = rows.reduce((m, r) => Math.max(m, r.sea), 0);
  console.log(`  the highest sea ${most.toFixed(2)} m`);
  if (source === 'both') {
    const c = compareWaves(fromUnity, fromCore);
    console.log(`\nThe .NET build's sea against the Editor's: ${c.same} of ${c.rows} samples identical to the bit${c.lengths ? '' : ' (and a different number of samples)'}${c.counts ? `, ${c.counts} with a different number of waves` : ''}; the largest differences: ${waveColumns.map((k) => `${k} ${c.most[k].toExponential(2)}`).join(', ')}`);
  }
}

async function breezes() {
  if (positional[1] === 'reach') {
    const [said, rows] = (await ask(['breeze-reach', ...given].map(String))).split('#');
    console.log(`The home island's own breeze alone (no weather of its own, no other island's) on the way out from the home island past the village's dock, seed 1 (${said}):`);
    console.log('  from the shore   at the land breeze\'s strongest          at the sea breeze\'s strongest');
    for (const r of rows.split(';').filter(Boolean)) {
      const [km, hl, ll, ls, hs, sl, ss] = r.split(' ').map(Number);
      console.log(`  ${(km.toFixed(1) + ' km').padStart(8)}         ${hl.toFixed(1)} h: wind level ${ll.toFixed(2)}, ${(100 * ls).toFixed(0).padStart(3)}% of the shore's      ${hs.toFixed(1)} h: wind level ${sl.toFixed(2)}, ${(100 * ss).toFixed(0).padStart(3)}% of the shore's`);
    }
    return;
  }
  const name = positional[1] ?? 'village';
  const find = args.includes('--strong') ? 'strong' : 'light';
  const day = number('--day') ?? 0;
  const out = await ask(['breeze', name, day, find, ...given].map(String));
  if (out === 'none') { console.log(`no such day in the first 400 (${find})`); return; }
  const [d, said, rows] = out.split('#');
  const compass = (b) => ['N', 'NNE', 'NE', 'ENE', 'E', 'ESE', 'SE', 'SSE', 'S', 'SSW', 'SW', 'WSW', 'W', 'WNW', 'NW', 'NNW'][Math.round(((b % 360) + 360) % 360 / 22.5) % 16];
  const lines = rows.split(';').filter(Boolean).map((r) => r.split(' ').map(Number));
  const most = Math.max(...lines.map((l) => l[3]));
  console.log(`The land and sea breezes at ${name} on day ${d} of the pace${number('--day') ? '' : find === 'strong' ? ' (the first whose own wind reaches 3.9)' : ' (the first whose own wind stays under wind level 2)'}, the weather's own at most wind level ${most.toFixed(2)}; seed 1 (${said})`);
  console.log(`  (the wind's way is the way it blows toward; "off the island" is how far the wind felt is from straight off it, the island's middle to the place: under 45 offshore, over 135 onshore)`);
  console.log('   hour    sun   the weather\'s own       the breeze alone        the wind felt           off the island   adds');
  for (const [h, sun, ot, ol, bt, bl, ft, fl, off, adds] of lines) {
    const kind = off < 45 ? 'offshore' : off > 135 ? 'onshore' : 'along';
    console.log(`  ${h.toFixed(1).padStart(5)}  ${sun.toFixed(2).padStart(5)}   toward ${compass(ot).padEnd(3)} ${ot.toFixed(0).padStart(3)} at ${ol.toFixed(2)}   toward ${compass(bt).padEnd(3)} ${bt.toFixed(0).padStart(3)} at ${bl.toFixed(2)}   toward ${compass(ft).padEnd(3)} ${ft.toFixed(0).padStart(3)} at ${fl.toFixed(2)}   ${off.toFixed(0).padStart(4)} ${kind.padEnd(9)}  ${(100 * adds).toFixed(0).padStart(4)}%`);
  }
  if (lines.length) console.log(`  ${lines[0][10].toFixed(0)} m from the nearest island's shore (as the breeze reckons it)`);
}

async function script() {
  const code = readFileSync(path.join(root, 'tools', 'measure', 'weather', 'weather.cs'), 'utf8');
  const bake = (line) => line.startsWith('bake: ');
  const out = await ask(['script'], { code, skip: bake });
  console.log(out.trimEnd());
}

const keptQuestions = [
  ...['village', 'wreck', 'crossing', 'across20', 'across40', 'across60'].map((p) => ['count', p, '30', '0', '0']),
  ['count', 'seas', '30', '1', '1'],
  ['count', 'seasout', '30', '0', '1'],
  ['count', 'village', '30', '1', '1', '--home-share', '1'],
  ['home', 'village', '30', '120', '1'],
  ['home', '12km@120', '30', '120', '0'],
  ['calm', 'village', '30', '1'],
  ['calm', 'across60', '30', '1'],
  ['fog', 'village', '30', '1'],
  ['fog', 'across60', '30', '1'],
  ['ahead', 'crossing', '3', '--reach', '3.9', '--storm-in', '600'],
  ['ahead', 'seas', '1.5', '--weather-pace', '2', '--from', '3000'],
  ['waves', '100'],
];

async function writeKept() {
  await editor.ready();
  if (editor.yes(await editor.evaluate('return UnityEngine.Application.isPlaying;'))) throw new editor.EditorError('stop Play mode first: the kept answers are for the default pace');
  const blocks = [];
  for (const words of keptQuestions) {
    blocks.push({ ask: words, answer: await fromEditor(answerCode(words)) });
    console.log(`  ${words.join(' ')}`);
  }
  const file = path.join(root, 'core', 'Tests', 'editor-numbers.txt');
  writeFileSync(file, keptFile(blocks));
  console.log(`the Editor's answers to ${blocks.length} questions in ${path.relative(root, file)}`);
}

try {
  await checkFlags();
  sayWhere();
  if (positional[0] === 'storms') await count();
  else if (positional[0] === 'passes') await passes();
  else if (positional[0] === 'home') await homeWaters();
  else if (positional[0] === 'breeze') await breezes();
  else if (positional[0] === 'waves') await seaSamples();
  else if (positional[0] === 'kinds') await kinds();
  else if (positional[0] === 'kind') await kind();
  else if (positional[0] === 'calm') await calms();
  else if (positional[0] === 'fog') await fogs();
  else if (positional[0] === 'swell') console.log((await ask(['swell', positional[1] ?? 'crossing', number('--minutes') ?? 60, number('--step') ?? 1, ...given].map(String))).trimEnd());
  else if (positional[0] === 'script') await script();
  else if (positional[0] === 'lane') console.log((await ask(['lane', number('--hours') ?? 100, ...given].map(String))).trimEnd());
  else if (positional[0] === 'kept') await writeKept();
  else {
    if (place === 'here' && source !== 'editor') throw new core.CoreError('here is the camera: only the Editor in Play mode knows it');
    console.log((await ask(['ahead', place, hours, ...given].map(String))).trimEnd());
  }
  sayComparisons();
} catch (e) {
  if (e instanceof core.CoreError) { console.error(e.message); process.exit(1); }
  editor.fail(e);
}
