#!/usr/bin/env node
// The co-op crossing from the command line (prototype C1): `node tools/coop/coop.mjs [ship] [--minutes 40] [--seed 1]` prints, for each boat and weather, a crew of one to four: what went undone, the speed lost, how often two or more acted together, and how busy the least and the most busy player were; `ship` the ship with hired hands who pump and row, with a setting that needs two to a sheet, with the wheel holding where it is left or not, rowed by one to four from the rowing place, and how far the crow's nest sees.
import { run, Boats, Weathers, rowed, seenFrom } from './crossing.js';

const args = process.argv.slice(2);
const flag = (n, d) => { const k = args.indexOf(n); return k >= 0 ? Number(args[k + 1]) : d; };
const minutes = flag('--minutes', 40), seed = flag('--seed', 1);
if (args.includes('ship')) {
  const cell = r => `${r.missed}/${r.events} undone, ${r.lost}% speed lost, players ${Math.min(...r.crew.map(c => c.engaged))}-${Math.max(...r.crew.map(c => c.engaged))}% engaged`;
  console.log(`the ship, a ${minutes}-minute crossing, seed ${seed}`);
  for (const w of Object.keys(Weathers)) for (const n of [1, 2]) console.log(`hands  ${Weathers[w].name.padEnd(11)} ${n} player${n > 1 ? 's' : ' '}: ${[0, 1, 2, 3].map(h => `${h} hands: ${cell(run('ship', w, n, minutes, seed, { hands: h }))}`).join(' | ')}`);
  for (const w of Object.keys(Weathers)) console.log(`crewed ${Weathers[w].name.padEnd(11)} ${[1, 2, 3, 4].map(n => `${n}: ${cell(run('ship', w, n, minutes, seed, { crewed: true }))}`).join(' | ')}`);
  for (const w of ['fair', 'fresh']) console.log(`wheel  ${Weathers[w].name.padEnd(11)} ${[1, 2, 3].map(n => { const a = run('ship', w, n, minutes, seed), b = run('ship', w, n, minutes, seed, { wheelHolds: false }); return `${n}: holds ${a.lost}% lost, helmsman ${a.crew[0].engaged}% engaged; not ${b.lost}%, ${b.crew[0].engaged}%`; }).join(' | ')}`);
  console.log(`rowing 2 km in a calm: ${[0, 1, 2, 3, 4].map(n => `${n} rowing ${rowed(n, 2000).speed} m/s, ${rowed(n, 2000).minutes} min`).join('; ')}`);
  console.log(`seen over the horizon (2,000 km world): ${[2.5, 4, 18].map(e => `from ${e} m a 30 m island ${seenFrom(e, 30)} km, a 150 m peak ${seenFrom(e, 150)} km`).join('; ')}`);
  process.exit(0);
}
console.log(`a ${minutes}-minute crossing, seed ${seed}; per crew: undone / asked, speed lost, acting together an hour, least to most engaged player`);
for (const boat of Object.keys(Boats)) for (const w of Object.keys(Weathers)) {
  const cells = [1, 2, 3, 4].map(n => {
    const r = run(boat, w, n, minutes, seed);
    const e = r.crew.map(c => c.engaged);
    return `${n}: ${r.missed}/${r.events}, ${r.lost}%, ${r.togetherAnHour}/h, ${Math.min(...e)}-${Math.max(...e)}%`;
  });
  console.log(`${Boats[boat].name.padEnd(9)} ${Weathers[w].name.padEnd(11)} ${cells.join(' | ')}`);
}
