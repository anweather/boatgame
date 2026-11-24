#!/usr/bin/env node
// The world's people and the story's move from the command line (K04, B32, S02, X04): `node tools/loop/story.mjs [loop.json] [--tuned]` prints how many people live on the world's settlements by kind, home's people by job and where they are through the day, then the islands the village could move to after a great storm and how many ship trips and minutes of play each move takes; `times` prints sailing times from home by raft, canoe and ship (K08).
import { readFileSync } from 'node:fs';
import * as R from './rules.js';
import * as P from './people.js';

const args = process.argv.slice(2);
const file = args.find(a => a.endsWith('.json')) ?? 'tools/loop/out/loop.json';
R.usePace(args.includes('--tuned') ? 'tuned' : 'today');
const w = R.world(JSON.parse(readFileSync(file, 'utf8')));
const s = R.newGame(w, 1);
const home = w.islands[w.home];

if (args.includes('times')) {
  const winds = [1, 2, 3, 4];
  const factor = [0.4, 0.6, 1, 1.15, 0.9, 0.6];
  const targets = [...home.near.slice(0, 8), R.nearestCity(s), ...w.islands.filter(i => i.settled && R.metres(w, home, i) > 30000 && R.metres(w, home, i) < 60000).slice(0, 3).map(i => i.id)];
  console.log(`pace ${R.Pace.label}; minutes of play at sea (the peg's speed-up applied, ${R.Pace.peg}x), from home, in winds 1 to 4; legs: the hops the boat needs, island to island`);
  for (const id of targets) {
    const isl = w.islands[id];
    const cells = Object.entries(R.Boats).map(([b, boat]) => {
      const way = R.wayThrough(w, w.home, id, boat.leg === Infinity ? 1e9 : boat.leg);
      if (!way) return `${b}: can't`;
      let gap = 0;
      for (let k = 1; k < way.length; k++) gap += Math.max(200, R.metres(w, w.islands[way[k - 1]], w.islands[way[k]]) - w.islands[way[k - 1]].shore - w.islands[way[k]].shore);
      return `${b}: ${winds.map(v => Math.round(gap / (boat.speed * factor[v]) / 60 / R.Pace.peg)).join('/')} min, ${way.length - 1} leg${way.length > 2 ? 's' : ''}`;
    });
    let met = 0;
    for (let t = 0; t < 20 * R.Rules.dayMinutes; t += 7) { s.t = t; s.boat = 'ship'; s.at = w.home; if (R.legOf(s, id).meets) met++; }
    console.log(`${R.named(isl).padEnd(22)} ${(R.metres(w, home, isl) / 1000).toFixed(1).padStart(5)} km ${isl.city ? 'city ' : isl.settled ? 'village' : '      '} ${cells.join('; ')}; straight across, the ship meets a storm on ${Math.round(met / Math.ceil(20 * R.Rules.dayMinutes / 7) * 100)}% of sailings`);
  }
  process.exit(0);
}

const kinds = {};
let total = 0;
for (const isl of w.islands) {
  if (!isl.settled) continue;
  const n = P.sizeOf(isl);
  const k = isl.city ? 'city' : isl.sites.find(x => x.kind === 'Settlement')?.n ?? 'home';
  const e = (kinds[k] ??= { places: 0, people: 0 });
  e.places++; e.people += n; total += n;
}
console.log(`people on the world: ${total} on ${Object.values(kinds).reduce((a, k) => a + k.places, 0)} settlements`);
for (const [k, v] of Object.entries(kinds).sort((a, b) => b[1].people - a[1].people)) console.log(`  ${k}: ${v.places} places, ${v.people} people`);
const people = P.peopleOf(home);
const jobs = {};
for (const p of people) jobs[p.job] = (jobs[p.job] ?? 0) + 1;
console.log(`\nhome: ${people.length} people: ${Object.entries(jobs).map(([j, n]) => `${n} ${n > 1 ? (j === 'child' ? 'children' : j + 's') : j}`).join(', ')}`);
for (const h of [6, 9, 12, 15, 19, 23]) {
  const at = {};
  for (const p of people) { const where = P.whereAt(p, h); at[where] = (at[where] ?? 0) + 1; }
  console.log(`  ${String(h).padStart(2, '0')}:00 ${Object.entries(at).map(([k, n]) => `${n} at ${k}`).join(', ')}`);
}
const homes = P.newHomes(s);
console.log(`\nwhere the village could go after a great storm strips home (water, two landings, as big as home, no hunters, within ${P.Move.most / 1000} km): ${homes.length} islands`);
for (const h of homes.slice(0, 8)) {
  const m = P.moveVillage(s, h.isl);
  console.log(`  ${R.named(h.isl).padEnd(20)} ${h.km.toFixed(1).padStart(5)} km, ${h.isl.name}, peak ${Math.round(h.isl.peak)} m: ${m.people} people in ${m.trips} ship trips, ${Math.round(m.legMinutes)} min a crossing, ${Math.round(m.minutes)} min of play`);
}
