#!/usr/bin/env node
// The navigation prototype from the command line (N1): `node tools/nav/nav.mjs [legs|radius|sky|chart|sound|fog ...] [--count 100] [--world tools/loop/out/loop.json]` prints how far off a crew lands by each aid, how often it sees no land, the horizon on a 600 and a 2,000 km world, a drawn chart against the true one, what is heard in fog and a fog bank's warning.
import { readFileSync, existsSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import * as N from './nav.js';

const args = process.argv.slice(2);
if (args.includes('--help')) {
  console.log('node tools/nav/nav.mjs [legs|radius|sky|chart|sound|fog ...] [--count 100] [--world <loop.json>]\nWith no section named, all of them. The world is the island maker\'s: dotnet run --project core/Islands -c Release -- loop');
  process.exit(0);
}
const flag = (n, d) => { const k = args.indexOf(n); return k >= 0 ? args[k + 1] : d; };
const here = dirname(fileURLToPath(import.meta.url));
const file = flag('--world', join(here, '..', 'loop', 'out', 'loop.json'));
const count = Number(flag('--count', 100));
const named = args.filter((a, i) => !a.startsWith('--') && !(i > 0 && args[i - 1].startsWith('--')));
const want = s => named.length === 0 || named.includes(s);
const pct = x => `${Math.round(x * 100)}%`;
const km = x => (Number.isFinite(x) ? x.toFixed(1) : '-');
const row = cells => console.log(`| ${cells.join(' | ')} |`);
const head = cells => { row(cells); row(cells.map(() => '---')); };

const needsWorld = ['legs', 'radius', 'sky', 'chart'].some(want);
if (needsWorld && !existsSync(file)) {
  console.error(`no world at ${file}: make it with dotnet run --project core/Islands -c Release -- loop`);
  process.exit(1);
}
const json = needsWorld ? JSON.parse(readFileSync(file, 'utf8')) : null;
const lengths = [5, 15, 40];
const aids = Object.keys(N.Aids);

if (want('legs')) {
  const w = N.world(json, 2000000);
  console.log(`\n# Reckoning alone: how far the crew is from where it thinks it is when it thinks it has arrived (no land looked at), km, median / 90th percentile, ${count} legs each between real islands; 5 km by raft, 15 by canoe, 40 by ship`);
  head(['aid', ...lengths.map(l => `${l} km`)]);
  for (const aid of aids) row([N.Aids[aid].name, ...lengths.map(l => { const s = N.summary(N.legs(w, l, aid, { count, sights: false })); return `${km(s.reckoningMedianKm)} / ${km(s.reckoningP90Km)}`; })]);
  for (const R of [2000000, 600000]) {
    const wr = N.world(json, R);
    console.log(`\n# Open-water legs (no other island near the middle), ${R / 1000} km world, clear air, land seen only by day, bearings to charted peaks taken: found the island / median miss of those that did not (km) / share of the day's looks with no land in sight`);
    head(['aid', ...lengths.map(l => `${l} km (${N.pairs(wr, l, count, 1, true).length} legs)`)]);
    for (const aid of aids) row([N.Aids[aid].name, ...lengths.map(l => { const s = N.summary(N.legs(wr, l, aid, { count, open: true, fixes: true })); return `${pct(s.found)} / ${km(s.missMedianKm)} / ${pct(s.blindShare)}`; })]);
  }
}

if (want('radius')) {
  console.log('\n# Islands in sight from a point of the open sea (the island maker\'s 550), by the world\'s radius and the eye\'s height, clear air: none in sight / median');
  head(['world', 'eye', 'everywhere', 'open ocean', 'scattered seas', 'archipelagos']);
  for (const R of [600000, 2000000]) for (const eye of [2.5, 15]) {
    const c = N.censusSummary(N.census(N.world(json, R), eye, N.Air.clear, 1200));
    row([`${R / 1000} km`, `${eye} m`, ...['all', 'Open', 'Scattered', 'Archipelago'].map(k => `${pct(c[k].none)} / ${c[k].median}`)]);
  }
  console.log('\n# How far an island\'s top is seen from the deck (2.5 m), km, by the world\'s radius');
  head(['top', '600 km', '2,000 km']);
  for (const top of [5, 20, 40, 80, 150, 350]) row([`${top} m`, km(N.seenRange(600000, 2.5, top) / 1000), km(N.seenRange(2000000, 2.5, top) / 1000)]);
}

if (want('sky')) {
  console.log(`\n# The sun by the hour, by eye: the heading error from misjudging the hour by ${N.Errors.sunEye.hourError} h (a game day is ${N.Sky.day / 60} minutes of play, so ${Math.round(N.Errors.sunEye.hourError * N.Sky.day / 24)} s), latitude ${N.Sky.latitude}`);
  head(['hour', 'sun height', 'its bearing', 'error, sun on the line (equinox)', 'error, midsummer']);
  for (const h of [7, 8, 9, 10, 11, 11.5, 13, 15, 17]) {
    const s = N.sun(h, 0), e = N.turn(N.sun(h + N.Errors.sunEye.hourError, 0).az - s.az), m = N.turn(N.sun(h + N.Errors.sunEye.hourError, 20).az - N.sun(h, 20).az);
    row([h, `${s.alt.toFixed(0)}°`, `${s.az.toFixed(0)}°`, `${Math.abs(e).toFixed(0)}°`, `${Math.abs(m).toFixed(0)}°`]);
  }
  const w = N.world(json, 2000000);
  console.log('\n# What each aid held the heading by, share of a 15 km canoe leg (the rest of the time the swell)');
  head(['aid', 'by its own reference', 'by the swell or the other swell']);
  for (const aid of ['sunEye', 'sunBoard', 'star', 'sky']) {
    const tot = {};
    for (const r of N.legs(w, 15, aid, { count, sights: false })) for (const [k, n] of Object.entries(r.refs)) tot[k] = (tot[k] ?? 0) + n;
    const all = Object.values(tot).reduce((a, b) => a + b, 0), swell = (tot.swell ?? 0) + (tot['the other swell'] ?? 0);
    row([N.Aids[aid].name, pct(1 - swell / all), pct(swell / all)]);
  }
}

if (want('chart')) {
  const w = N.world(json, 2000000);
  console.log('\n# The chart a canoe\'s crew draws on a voyage of 12 legs out from home and back (to the nearest island on its chart not yet landed on), 8 voyages: islands charted per voyage / median and 90th percentile error of every charted island, km / median error of the islands landed on / how far off home the crew thinks it is on coming home / farthest island landed on');
  head(['aid', 'climbs each island', 'charted', 'all: median / 90th', 'landed on', 'home off by', 'farthest']);
  for (const aid of ['none', 'swell', 'twoNovice', 'sky', 'compass']) for (const climbs of [false, true]) {
    const all = [], landed = [], closing = [], far = [];
    let charted = 0;
    for (let s = 1; s <= 8; s++) {
      const v = N.voyage(w, aid, { seed: s, climbs });
      charted += v.errors.length;
      for (const e of v.errors) { all.push(e.km); if (e.visited) landed.push(e.km); }
      if (v.closingKm != null) closing.push(v.closingKm);
      far.push(Math.max(0, ...v.errors.filter(e => e.visited).map(e => e.fromHomeKm)));
    }
    row([N.Aids[aid].name, climbs ? 'yes' : 'no', Math.round(charted / 8), `${km(N.median(all))} / ${km(N.percentile(all, 0.9))}`, km(N.median(landed)), km(N.median(closing)), km(N.median(far))]);
  }
}

if (want('sound')) {
  console.log(`\n# In fog: how far each sound is heard (${N.Sound.heard} dB against the boat's own noise) / clear enough to steer by (+${N.Sound.steer} dB), metres; real-world levels, spreading, ${N.Sound.absorbPer100m} dB per 100 m in damp air`);
  head(['sound', ...Object.values(N.Sound.noise).map(n => `${n.name} (${n.level} dB)`)]);
  for (const k of Object.keys(N.Sound.sources)) row([N.Sound.sources[k].name, ...Object.keys(N.Sound.noise).map(n => `${Math.round(N.soundRange(k, n, N.Sound.heard))} / ${Math.round(N.soundRange(k, n, N.Sound.steer))}`)]);
  const g = N.Sound.game, fogAir = N.Sound.noise.fogAir.level;
  console.log('\n# Against the game today (B67\'s measures), dB over the boat\'s own noise sailing in fog\'s light air');
  head(['sound', 'where', 'the game today', 'this reckoning']);
  row(['the reef\'s surf', `${g.surfAt} m`, `-${g.surfUnder[0]} to -${g.surfUnder[1]}`, `${(N.soundLevel('surfCalm', g.surfAt) - fogAir).toFixed(0)} in near calm, ${(N.soundLevel('surfSwell', g.surfAt) - fogAir).toFixed(0)} in the swell`]);
  row(['the horn', `${g.hornAt} m`, `+${g.hornOver}`, `${(N.soundLevel('horn', g.hornAt) - fogAir).toFixed(0)}`]);
  row(['the village\'s fire', `${g.fireAt} m`, 'silent', `${(N.soundLevel('fire', g.fireAt) - fogAir).toFixed(0)} (silent)`]);
  row(['the dock\'s bell', `${g.fireAt} m`, '-', `${(N.soundLevel('bell', g.fireAt) - fogAir).toFixed(0)}`]);
  console.log('\n# Steering in by sound alone: the raft starts that far off (from the reef for the surf, from the dock for the rest), sees 40 m, steers by what it hears; found within a 10-minute fog / median seconds, 50 starts');
  const starts = [100, 300, 600, 1000];
  head(['sound', ...starts.map(d => `${d} m`)]);
  for (const k of ['bell', 'horn', 'voices', 'surfSwell', 'surfCalm']) row([N.Sound.sources[k].name, ...starts.map(d => {
    const rs = Array.from({ length: 50 }, (_, s) => N.homeBySound(k, d, 'fogAir', { seed: s + 1, seconds: 600 }));
    const f = rs.filter(r => r.found);
    return `${pct(f.length / rs.length)} / ${f.length ? N.median(f.map(r => r.seconds)) : '-'}`;
  })]);
}

if (want('fog')) {
  const F = N.FogBank;
  console.log(`\n# A fog bank rolling in: how far its top is seen from the deck (2.5 m), the minutes until it arrives, and how thick it must be to last ${F.lastsLeast} to ${F.lastsMost} minutes at a place as today's fog does; grey on grey is taken to be lost past ${F.greyContrastReach / 1000} km`);
  head(['world', 'bank height', 'bank speed', 'seen from', 'warning, lying still', 'warning, raft running from it', 'thick enough to last 3 to 10 min']);
  for (const R of [600000, 2000000]) for (const h of F.heights) for (const v of [1, 2.4, 5, F.todayGrows]) {
    const a = N.bankWarning(R, 2.5, h, v), b = N.bankWarning(R, 2.5, h, v, N.Boats.raft.speed);
    row([`${R / 1000} km`, `${h} m`, `${v} m/s`, `${km(a.seenKm)} km`, `${km(a.minutes)} min`, Number.isFinite(b.minutes) ? `${km(b.minutes)} min` : 'never caught', `${a.thicknessForLastsKm.map(x => x.toFixed(1)).join(' to ')} km`]);
  }
  console.log(`\nToday: the wall is drawn within ${F.todaySeenMetres} m and the fog forms round the boat at ${F.todayGrows} m/s, so it is seen ${(F.todaySeenMetres / F.todayGrows).toFixed(0)} s before it is there; its signs come first: the wind falls light ${F.todaySignMinutes} min before, a haze ${(F.todaySignMinutes * F.todayHazeShare).toFixed(1)} min before.`);
}
