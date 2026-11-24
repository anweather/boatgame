#!/usr/bin/env node
// The co-op crossing from the command line (prototype C1): `node tools/coop/coop.mjs [--minutes 40] [--seed 1]` prints, for each boat and weather, a crew of one to four: what went undone, the speed lost, how often two or more acted together, and how busy the least and the most busy player were.
import { run, Boats, Weathers } from './crossing.js';

const args = process.argv.slice(2);
const flag = (n, d) => { const k = args.indexOf(n); return k >= 0 ? Number(args[k + 1]) : d; };
const minutes = flag('--minutes', 40), seed = flag('--seed', 1);
console.log(`a ${minutes}-minute crossing, seed ${seed}; per crew: undone / asked, speed lost, acting together an hour, least to most engaged player`);
for (const boat of Object.keys(Boats)) for (const w of Object.keys(Weathers)) {
  const cells = [1, 2, 3, 4].map(n => {
    const r = run(boat, w, n, minutes, seed);
    const e = r.crew.map(c => c.engaged);
    return `${n}: ${r.missed}/${r.events}, ${r.lost}%, ${r.togetherAnHour}/h, ${Math.min(...e)}-${Math.max(...e)}%`;
  });
  console.log(`${Boats[boat].name.padEnd(9)} ${Weathers[w].name.padEnd(11)} ${cells.join(' | ')}`);
}
