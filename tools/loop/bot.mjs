#!/usr/bin/env node
// The computer-played crew from the command line (prototype E, K09): `node tools/loop/bot.mjs [loop.json] [--hours 20] [--crews 8] [--tuned] [--extras] [--outward] [--closed]` plays crew.js on a world from `islands loop` and prints the pacing: coins an hour by ask kind, how many hours of play the canoe and the ship took, where the time went.
import { readFileSync } from 'node:fs';
import { pathToFileURL } from 'node:url';
import * as R from './rules.js';
import { play, report } from './crew.js';

export * from './crew.js';

if (process.argv[1] && import.meta.url === pathToFileURL(process.argv[1]).href) {
  const args = process.argv.slice(2);
  const file = args.find(a => a.endsWith('.json')) ?? 'tools/loop/out/loop.json';
  const flag = (name, d) => { const k = args.indexOf(name); return k >= 0 ? Number(args[k + 1]) : d; };
  const hours = flag('--hours', 20), crews = flag('--crews', 8);
  const pace = args.includes('--tuned') ? 'tuned' : 'today';
  R.usePace(pace);
  R.useExtras(args.includes('--extras'));
  R.useOutward(args.includes('--outward'));
  R.useClosed(args.includes('--closed'));
  console.log(`pace: ${R.Pace.label}`);
  const w = R.world(JSON.parse(readFileSync(file, 'utf8')));
  const all = [];
  for (let c = 1; c <= crews; c++) {
    const r = report(play(w, c, hours));
    all.push(r);
    console.log(`crew ${c}: ${r.hours} h of play, earned ${R.money(r.earned)} (${R.money(r.perHour)} an hour) from ${r.asks} asks (${r.failed} failed or dropped); canoe after ${r.canoe ?? '-'} h, ship after ${r.ship ?? '-'} h; caught by storms ${r.swamped}; islands sighted ${r.sighted}, landed on ${r.visited}, charted ${r.charted}; views ${r.views}`);
  }
  const kinds = {};
  for (const r of all) for (const [k, v] of Object.entries(r.kinds)) { const x = (kinds[k] ??= { n: 0, perHour: 0, runs: 0, minutes: 0 }); x.n += v.n; x.perHour += v.perHour; x.minutes += v.minutes; x.runs++; }
  console.log('\nasks by kind (all crews): ' + Object.entries(kinds).sort((a, b) => b[1].n - a[1].n).map(([k, v]) => `${k} ${v.n} done, ${Math.round(v.perHour / v.runs)} bronze an hour, ${Math.round(v.minutes / v.runs)} min each`).join('; '));
  const time = {};
  for (const r of all) for (const [k, v] of Object.entries(r.time)) time[k] = (time[k] ?? 0) + v / all.length;
  console.log('where the time goes: ' + Object.entries(time).sort((a, b) => b[1] - a[1]).map(([k, v]) => `${k} ${v.toFixed(0)}%`).join(', '));
  const at = k => all.map(r => r[k]).filter(v => v !== null).sort((a, b) => a - b);
  const median = v => v.length ? v[Math.floor(v.length / 2)] : '-';
  if (R.Extras.hunters) console.log(`hunters met ${all.map(r => r.met).join(', ')}; driven off ${all.map(r => r.drove).join(', ')}; mauled ${all.map(r => r.mauled).join(', ')}; crossings short of food or water ${all.map(r => r.short).join(', ')}; coins in hand at the end ${all.map(r => r.purse).join(', ')}`);
  if (R.Extras.outward) console.log(`far asks done ${all.map(r => r.far).join(', ')}; songs followed ${all.map(r => r.songs).join(', ')}; traders met at sea ${all.map(r => r.traders).join(', ')} (bought ${all.map(r => R.money(r.traderCoins)).join('; ')}); coins strewn when washed up or mauled ${all.map(r => r.lostCoins).join(', ')}; earned from selling goods ${all.map(r => Object.values(r.sales).reduce((a, b) => a + b, 0)).join(', ')}`);
  if (R.Extras.closed) for (const [k, r] of all.entries()) console.log(`  crew ${k + 1} economy: coins in the world ${r.closed.total}, strewn at sea ${r.closed.sea}; the crew holds ${r.purse}, the settlements' chests ${r.closed.chests} (home ${r.closed.homeChest}), the trade ships ${r.closed.traderChest}; asks left unpaid ${r.closed.unpaid}; the crew bought goods for ${r.closed.bought} and sold for ${Object.values(r.sales).reduce((a, b) => a + b, 0)}; settlement-days short of food ${r.closed.shortDays}; trade ships' runs ${r.closed.trades}; markets sold for home ${r.closed.markets}, bringing home ${r.closed.marketFor}`);
  if (R.Extras.projects) for (const [k, r] of all.entries()) console.log(`  crew ${k + 1} village: ${r.projects.join(', ') || 'none'}`);
  console.log(`canoe: ${at('canoe').length} of ${all.length} crews, median after ${median(at('canoe'))} h of play; ship: ${at('ship').length} of ${all.length}, median after ${median(at('ship'))} h`);
}
