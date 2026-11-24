#!/usr/bin/env node
// The co-op crossing from the command line (prototype C1): `node tools/coop/coop.mjs [ship | crew] [--minutes 40] [--seed 1] [--seeds 5]` prints, for each boat and weather, a crew of one to four: what went undone, the speed lost, how often two or more acted together, and how busy the least and the most busy player were; `ship` the ship with hired hands who pump and row, with a setting that needs two to a sheet, with the wheel holding where it is left or not, rowed by one to four from the rowing place, and how far the crow's nest sees; `crew` the ship with hirelings hired for a job (bosun, deckhand, rower, lookout), left to their standing rules or given orders, new or seasoned, a whole crew with one player who only steers or only gives orders, how many to hire and their wages.
import { run, Boats, Weathers, rowed, seenFrom, skillOf, wages, Skill } from './crossing.js';

const args = process.argv.slice(2);
const flag = (n, d) => { const k = args.indexOf(n); return k >= 0 ? Number(args[k + 1]) : d; };
const minutes = flag('--minutes', 40), seed = flag('--seed', 1);
if (args.includes('crew')) {
  const seeds = Array.from({ length: flag('--seeds', 5) }, (_, i) => seed + i);
  const hire = (jobs, crossings = 6) => jobs.map(job => ({ job, crossings }));
  const three = ['bosun', 'deckhand', 'rower'], whole = ['bosun', 'deckhand', 'rower', 'lookout', 'deckhand'];
  const mean = (w, n, o, f) => Math.round(seeds.reduce((a, s) => a + f(run('ship', w, n, minutes, s, o)), 0) / seeds.length);
  const line = (w, n, o) => {
    const p = f => mean(w, n, o, r => Math.max(...r.crew.map(f)));
    return `${mean(w, n, o, r => r.missed)}/${mean(w, n, o, r => r.events)} undone, ${mean(w, n, o, r => r.lost)}% lost, ${mean(w, n, o, r => r.orders)} orders; a player at most steers ${p(c => c.steer)}%, sails ${p(c => c.sailing)}%, finds ${p(c => c.finding)}%, watches ${p(c => c.watch)}%, chores ${p(c => c.chores)}%, idle ${p(c => c.idle)}%`;
  };
  const ways = [
    ['no one hired', {}],
    ['two hands', { hands: 2 }],
    ['three hired, standing rules', { hirelings: hire(three) }],
    ['three hired, given orders', { hirelings: hire(three), orders: 'well' }],
    ['three hired green, orders', { hirelings: hire(three, 0), orders: 'well' }],
  ];
  const alone = [
    ['five hired, player does all', { hirelings: hire(whole), orders: 'well' }],
    ['five hired, player only steers', { hirelings: hire(whole), orders: 'well', roles: ['steer'] }],
    ['five hired, player only orders', { hirelings: hire(whole), orders: 'well', roles: ['orders'] }],
  ];
  console.log(`the ship with hired crew, a ${minutes}-minute crossing, the mean of seeds ${seeds[0]} to ${seeds[seeds.length - 1]}; a hireling reacts ${Skill.green.react} s late and works at ${Skill.green.rate * 100}% when new, ${skillOf(3).react} s and ${skillOf(3).rate * 100}% after 3 crossings, ${Skill.seasoned.react} s and full speed after ${Skill.crossings}`);
  for (const w of Object.keys(Weathers)) {
    for (const n of [1, 2]) for (const [name, o] of ways) console.log(`${Weathers[w].name.padEnd(11)} ${n} player${n > 1 ? 's' : ' '} ${name.padEnd(31)} ${line(w, n, o)}`);
    for (const [name, o] of alone) console.log(`${Weathers[w].name.padEnd(11)} 1 player  ${name.padEnd(31)} ${line(w, 1, o)}`);
  }
  for (const n of [1, 2]) console.log(`how many, ${n} player${n > 1 ? 's' : ''}, given orders: ${[0, 1, 2, 3, 4, 5].map(k => `${k}: ${['fresh', 'storm', 'turning'].map(w => `${w} ${mean(w, n, { hirelings: hire(whole.slice(0, k)), orders: 'well' }, r => r.missed)} undone ${mean(w, n, { hirelings: hire(whole.slice(0, k)), orders: 'well' }, r => r.lost)}%`).join(', ')}, least busy idle ${mean('turning', n, { hirelings: hire(whole.slice(0, k)), orders: 'well' }, r => Math.max(...r.crew.map(c => c.idle)))}%`).join(' | ')}`);
  console.log(`skill, 1 player, three hired, a storm: ${[0, 2, 4, 6].map(k => `${k} crossings: ${mean('storm', 1, { hirelings: hire(three, k), orders: 'well' }, r => r.missed)} undone, ${mean('storm', 1, { hirelings: hire(three, k), orders: 'well' }, r => r.lost)}% lost`).join('; ')}`);
  console.log(`wages a game day (${minutes} min is ${minutes / 20} days): ${[['bosun'], ['bosun', 'deckhand'], three, whole].map(j => `${j.join(', ')}: ${wages(j).day} bronze, ${wages(j).share}% of what the loop earns`).join('; ')}`);
  process.exit(0);
}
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
