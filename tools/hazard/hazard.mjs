#!/usr/bin/env node
// The hazard prototype from the command line (H1): `node tools/hazard/hazard.mjs [--hours 200] [--seed 1] [--crew n]` sails many hours of the loop's crossings on each boat with crews that read the signs well, badly or not at all, and prints how often each danger and chance moment comes in real minutes, how much warning it gives, the share each crew comes through, the worst loss, how they stack with storms, and the whirlpool's drift test.
import { readFileSync, existsSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { newGame, Paces } from '../loop/rules.js';
import { simulate, summary, whirl, flood, latestRepair, Leak, Severity, Chance, Fixed, Crews, Boats } from './hazards.js';

const args = process.argv.slice(2);
if (args.includes('--help')) { console.log('node tools/hazard/hazard.mjs [--hours 200] [--seed 1] [--crew n]: the hazards on the loop\'s crossings (H1, docs/PROTOTYPES.md); needs tools/loop/out/loop.json (dotnet run --project core/Islands -c Release -- loop)'); process.exit(0); }
const flag = (n, d) => { const k = args.indexOf(n); return k >= 0 ? Number(args[k + 1]) : d; };
const hours = flag('--hours', 200), seed = flag('--seed', 1), crewSize = flag('--crew', null);
const file = join(dirname(fileURLToPath(import.meta.url)), '..', 'loop', 'out', 'loop.json');
if (!existsSync(file)) { console.error(`no ${file}: run dotnet run --project core/Islands -c Release -- loop`); process.exit(1); }
const s = newGame(JSON.parse(readFileSync(file, 'utf8')), seed);
const sim = simulate(s, { hours, seed, crewSize });
const sum = summary(sim);
const pad = (x, n) => String(x).padEnd(n);
const f1 = x => (Number.isFinite(x) ? x.toFixed(1) : '-');
const mmss = sec => `${Math.floor(sec / 60)}:${String(Math.round(sec % 60)).padStart(2, '0')}`;
const pct = (a, b) => (b ? `${Math.round(a / b * 100)}%` : '-');
const kinds = ['bite', 'lightning', 'freak', 'chafe', 'rogue', 'whirl', 'ice', 'calving', 'sand'];

console.log(`${hours} hours of crossings a boat, seed ${seed}; the loop's world (${sim.raft.pools} whirlpools in the narrows)`);
for (const [boat, r] of Object.entries(sim)) {
  const z = r.zones;
  console.log(`\n${Boats[boat].name}, a crew of ${crewSize ?? Boats[boat].crew}: ${r.crossings} crossings, ${f1(r.hours)} h at sea; storm overhead ${pct(z.storm, r.hours * 60)} of it, a great storm ${pct(z.great, r.hours * 60)}, near the ice ${pct(z.north, r.hours * 60)}, off the sand coast ${pct(z.south, r.hours * 60)}`);
  console.log(`  ${pad('crew', 22)}${pad('chance/h', 10)}${pad('skipped/h', 11)}${pad('longest gap', 13)}${pad('fish/h', 8)}${pad('min lost/h', 12)}worst by chance / by a fixed danger; voyages ended`);
  for (const [ck, x] of Object.entries(sum[boat])) {
    console.log(`  ${pad(Crews[ck].name, 22)}${pad(f1(x.momentsAnHour), 10)}${pad(f1(x.skippedAnHour), 11)}${pad(f1(x.longestGap) + ' min', 13)}${pad(f1(x.fishAnHour), 8)}${pad(f1(x.lostAnHour), 12)}${x.worstChance} / ${x.worstFixed}; ${x.ended} (by chance ${x.endedByChance})`);
  }
  const zoneOf = kind => (kind === 'ice' || kind === 'calving' ? z.north / 60 : kind === 'sand' ? z.south / 60 : kind === 'rogue' || kind === 'freak' ? z.great / 60 : kind === 'lightning' ? z.storm / 60 : r.hours);
  console.log(`  ${pad('danger', 10)}${pad('met/h', 7)}${pad('in its waters/h', 17)}${pad('warning s', 10)}${pad('least', 7)}${pad('storm', 7)}${pad('crowded', 9)}${Object.keys(Crews).map(ck => pad(`${ck}: ready, harmed, worst`, 27)).join('')}`);
  for (const kind of kinds) {
    const w = Object.values(sum[boat]).map(x => x.by[kind]).find(Boolean);
    if (!w) continue;
    const cells = Object.keys(Crews).map(ck => {
      const k = sum[boat][ck].by[kind];
      if (!k) return pad('-', 27);
      if (kind === 'bite') return pad(`fish ${pct(k.fish, k.n)}`, 27);
      return pad(`${pct(k.ready, k.n)}, ${pct(k.harmed, k.n)}, ${k.worst}${k.happened ? ` (${pct(k.happened, k.n)} fell)` : ''}`, 27);
    });
    const zone = zoneOf(kind);
    console.log(`  ${pad(kind, 10)}${pad(f1(w.n / r.hours), 7)}${pad(zone > 0.05 ? f1(w.n / zone) : '-', 17)}${pad(Math.round(w.warn / w.n), 10)}${pad(Math.round(w.warnMin), 7)}${pad(pct(w.inStorm, w.n), 7)}${pad(pct(w.crowded, w.n), 9)}${cells.join('')}`);
  }
  const stack = Object.keys(Crews).map(ck => {
    const by = Object.entries(sum[boat][ck].by).filter(([kind]) => kind !== 'bite').map(([, k]) => k);
    const n = by.reduce((a, k) => a + k.inStorm, 0), h = by.reduce((a, k) => a + k.stormHarmed, 0);
    const n2 = by.reduce((a, k) => a + k.n - k.inStorm, 0), h2 = by.reduce((a, k) => a + k.harmed - k.stormHarmed, 0);
    return `${ck} ${pct(h, n)} of ${n} under a storm, ${pct(h2, n2)} of ${n2} out of one`;
  });
  console.log(`  harmed (water aboard or worse), under a storm against out of one: ${stack.join('; ')}`);
}

const stormy = summary(simulate(s, { hours, seed, crewSize, storm: true }));
console.log('\nstacked with a storm: the same crossings with a storm overhead the whole way (up to two hands busy at the helm and bailing); ready / harmed, fair against stormy');
for (const boat of Object.keys(sum)) {
  console.log(`  ${Boats[boat].name}`);
  for (const ck of Object.keys(Crews)) {
    const cells = ['chafe', 'whirl', 'ice', 'sand'].map(kind => {
      const a = sum[boat][ck].by[kind], b = stormy[boat][ck].by[kind];
      if (!a || !b) return `${kind} -`;
      return `${kind} ${pct(a.ready, a.n)}/${pct(a.harmed, a.n)} -> ${pct(b.ready, b.n)}/${pct(b.harmed, b.n)}`;
    });
    const st = stormy[boat][ck];
    console.log(`    ${pad(ck, 6)}${cells.join(', ')}; chance moments ${f1(st.momentsAnHour)}/h (${f1(st.skippedAnHour)}/h held back, one at a time), worst by chance ${st.worstChance}`);
  }
}

console.log('\nholed by a wave that breaks aboard unready (a rogue wave, or a freak wave beam-on), under the storm: the leak, the repair and the bailing');
for (const boat of Object.keys(Boats)) {
  const L = Leak[boat];
  console.log(`  ${Boats[boat].name}: ${L.bail ? `${L.inflow} L/s in, founders at ${L.founders} L (${f1(L.founders / L.inflow / 60)} min with nobody ${L.bails})` : `the lashings parted, she comes apart in ${f1(L.founders / L.inflow / 60)} min`}; repair: ${L.what}, ${L.repair} hand-seconds, at most ${L.hands} hands, ${L.walk} s to the hole${L.bail ? `; ${L.bails}: ${L.bail} L/s a hand` : ''}`);
  for (let n = 1; n <= 4; n++) {
    const cells = Object.keys(Crews).map(ck => { const f = flood(boat, n, ck); return pad(`${ck}: ${f.fate}${f.at ? ` at ${mmss(f.at)}` : ''}, ${Math.round(f.peak * 100)}% full`, 40); });
    console.log(`    crew of ${n}: the repair must start within ${mmss(latestRepair(boat, n))} | ${cells.join('')}`);
  }
}
const sunk = Object.entries(sim).flatMap(([boat, r]) => Object.entries(r.runs).map(([ck, list]) => {
  const all = list.flatMap(x => x.results).filter(e => e.loss.sunk);
  if (!all.length) return null;
  const km = all.map(e => e.loss.wreck.shoreKm).sort((p, q) => p - q);
  return `${boat}, ${ck}: ${all.length} in ${f1(r.hours)} h (${all.filter(e => e.kind === 'rogue').length} rogue, ${all.filter(e => e.kind === 'freak').length} freak; shore a median ${km[km.length >> 1]} km off)`;
})).filter(Boolean);
const cost = Object.entries(Paces.today.shipCost).map(([k, v]) => `${v} ${k}`).join(', ');
console.log(`  lost on the crossings: ${sunk.join('; ') || 'none'}`);
console.log(`  a sinking: the strongbox (on the ship) and the hold stay in the wreck where she went down, to be dived for; the crew washes up on the nearest shore ${f1(Leak.washUpMinutes)} min later (three game hours), half of each purse strewn on the beach; the ship built again (${cost}) or raised`);

console.log('\nthe whirlpool: a raft drifting past at 0.6 m/s, and sailing past at 1.7 m/s');
for (const off of [50, 100, 150, 200, 300]) {
  const d = whirl(off), sv = whirl(off, { speed: 1.7 }), e = whirl(off, { speed: 1.7, escapeAt: Fixed.whirl.plainAt });
  console.log(`  ${pad(off + ' m', 7)}drifting: ${pad(`${d.fate}, ${d.minutes} min`, 26)}sailing on: ${pad(`${sv.fate}, ${sv.minutes} min`, 26)}sailing out hard once plain: ${e.fate}, ${e.minutes} min`);
}
console.log(`\nworst loss: ${Severity.map((t, i) => `${i} ${t}`).join('; ')}`);
console.log(`numbers: a bite ${f1(1 / Chance.bite.perMinute.fish)} min apart in fish waters, ${f1(1 / Chance.bite.perMinute.birds)} under birds, ${f1(1 / Chance.bite.perMinute.open)} in open sea; lightning's glow ${Chance.lightning.glowPerMinute} a storm minute, 1 in ${f1(1 / Chance.lightning.odds)} a minute of glow for a ${Chance.lightning.tallMast} m mast; a line frays after ${Chance.chafe.frayMinutes} min of hard load, a strand springs at ${Chance.chafe.frayMinutes + Chance.chafe.strandMinutes}, then 1 in ${f1(1 / Chance.chafe.oddsPerMinute)} a minute; a freak wave 1 in ${f1(1 / Chance.freak.perMinute)} great-storm minutes, ${Chance.freak.lead} s seen`);
