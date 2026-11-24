#!/usr/bin/env node
// The closed economy's money experiments (K05, the user 2026-11-24): `node tools/loop/money.mjs [loop.json] [--days 360] [treasure|barter|factions|buyout|all]` runs the world's settlements and trade ships for a game year with a crew that finds treasure and spends what it earns, and prints how the money in the world, the price of everything (prices over their worth, averaged), the treasure's own price, hunger and trade move: treasure sold as a good against treasure that is money (new coins), prices that follow the money a settlement holds, barter, salt as the money, a coin for each faction with rates that float and a faction whose coin is forged, and buying a village out; `crews` plays six computer crews for 40 hours in the closed economy as it was, with home's sailcloth, and with sailcloth and the far villages bartering.
import { readFileSync } from 'node:fs';
import * as R from './rules.js';
import * as E from './economy.js';
import { play, report, Barter } from './crew.js';

const args = process.argv.slice(2);
const file = args.find(a => a.endsWith('.json')) ?? 'tools/loop/out/loop.json';
const flag = (n, d) => { const k = args.indexOf(n); return k >= 0 ? Number(args[k + 1]) : d; };
const days = flag('--days', 360);
const Modes = ['treasure', 'barter', 'factions', 'buyout', 'crews'];
const which = Modes.filter(k => args.includes(k) || args.includes('all') || (!args.some(a => [...Modes, 'all'].includes(a)) && k !== 'crews'));
const data = JSON.parse(readFileSync(file, 'utf8'));
const defaults = { ...E.Econ };

export const Crew = { pearlsADay: 0, as: 'good', spend: 0.5, forged: 0, forgedFaction: 1, buys: 6 };

function setTo(o) { Object.assign(E.Econ, defaults, o.econ ?? {}); Object.assign(Crew, { pearlsADay: 0, as: 'good', spend: 0.5, forged: 0, forgedFaction: 1, buys: 6 }, o.crew ?? {}); }

function run(o) {
  setTo(o);
  R.useClosed(true);
  const w = R.world(JSON.parse(JSON.stringify(data)));
  const s = R.newGame(w, 1);
  const e = E.setUp(s);
  const city = w.islands[R.nearestCity(s)];
  const cityPlace = e.places.get(city.id);
  const settled = [...e.places.values()].filter(p => p.n >= 4 && (!E.Econ.factions || p.faction === cityPlace.faction));
  let purse = 0, sold = 0, minted = 0;
  const rows = [];
  const food = () => { const v = []; for (const p of e.places.values()) { const isl = w.islands[p.id]; for (const g of Object.keys(p.stock)) if (E.isFood(isl, g)) v.push(E.worthIn(s, e, p.id, g) / (R.good(g, isl.fish.includes(g)).value * E.Econ.worth)); } const m = v.reduce((a, b) => a + b, 0) / v.length; return Math.sqrt(v.reduce((a, b) => a + (b - m) ** 2, 0) / v.length) / m; };
  const money = () => [...e.places.values()].reduce((a, p) => a + p.chest, 0) + (E.Econ.factions ? e.traders.chests.reduce((a, b) => a + b, 0) : e.traders.chest) + purse;
  const snap = d => rows.push({ day: d, money: money(), level: +E.priceLevel(s, e).toFixed(2), pearl: E.Econ.money === 'coins' ? Math.round(priceOf(s, e, city.id, 'pearl')) : '-', short: e.log.shortDays, trades: e.log.trades, spread: +food().toFixed(2), rates: E.Econ.factions ? e.rates.map(r => r.toFixed(2)).join('/') : '', purse, sold, minted });
  snap(0);
  for (let d = 1; d <= days; d++) {
    e.day++;
    E.day(s, e);
    if (E.Econ.money === 'coins') {
      for (let k = 0; k < Crew.pearlsADay; k++) {
        if (Crew.as === 'coin') { const c = R.good('pearl').value * E.Econ.worth; purse += c; minted += c; continue; }
        const pr = priceOf(s, e, city.id, 'pearl');
        if (cityPlace.chest < pr) break;
        cityPlace.chest -= pr; purse += pr; sold += pr;
        cityPlace.stock.pearl = (cityPlace.stock.pearl ?? 0) + 1;
      }
      if (Crew.forged) for (const p of e.places.values()) if (p.faction === Crew.forgedFaction) p.chest += Math.round(p.chest * Crew.forged);
      let budget = Math.floor(purse * Crew.spend);
      for (let k = 0; k < Crew.buys && budget > 0; k++) {
        const p = settled[Math.floor(R.unit(d, k, 31) * settled.length)];
        const isl = w.islands[p.id];
        const goods = Object.keys(p.stock).filter(g => (p.stock[g] ?? 0) > 0);
        if (!goods.length) continue;
        const g = goods[Math.floor(R.unit(d, k, 32) * goods.length)];
        while (budget > 0 && (p.stock[g] ?? 0) > 0) {
          const pr = priceOf(s, e, p.id, g);
          if (pr > budget) break;
          p.stock[g]--; p.chest += pr; purse -= pr; budget -= pr;
        }
        void isl;
      }
    }
    if ([30, 90, 180, 360, days].includes(d) && rows[rows.length - 1].day !== d) snap(d);
  }
  R.useClosed(false);
  Object.assign(E.Econ, defaults);
  return rows;
}

function priceOf(s, e, at, g) {
  const isl = s.w.islands[at], p = e.places.get(at);
  const base = R.good(g, isl.fish.includes(g)).value * E.Econ.worth;
  const want = (isl.fish.includes(g) || E.isFood(isl, g) ? p.n * E.Econ.eats : p.n * (E.Econ.wants[g] ?? E.Econ.luxury)) * E.Econ.days;
  const liq = E.Econ.liquid && E.Econ.money === 'coins' ? Math.max(1 / 3, Math.min(3, Math.pow(Math.max(p.chest, 1) / p.n / E.Econ.coinsEach, E.Econ.liquid))) : 1;
  return Math.max(1, Math.round(base * Math.max(E.Econ.least, Math.min(E.Econ.most, (want + 1) / ((p.stock[g] ?? 0) + 1))) * liq));
}

function show(name, rows, cols) {
  console.log(`\n${name}`);
  for (const r of rows) console.log(`  day ${String(r.day).padStart(3)}: ${cols.map(c => `${c} ${r[c]}`).join(', ')}`);
}

if (which.includes('treasure')) {
  console.log('TREASURE: the crew finds pearls (400 a pearl at their worth) and sells them at the city, or the pearls are money (new coins); it spends half its purse a day buying goods around the world');
  for (const liquid of [0, 0.5]) {
    for (const [label, crew] of [['no treasure', {}], ['3 pearls a day, sold as a good', { pearlsADay: 3 }], ['10 a day, sold as a good', { pearlsADay: 10 }], ['3 a day, as new coins', { pearlsADay: 3, as: 'coin' }], ['10 a day, as new coins', { pearlsADay: 10, as: 'coin' }]]) {
      const rows = run({ econ: { liquid }, crew });
      show(`${label}; prices ${liquid ? 'follow the money a settlement holds' : 'by stock and need alone'}`, [rows[0], rows[rows.length - 1]], ['money', 'level', 'pearl', 'purse', 'sold', 'minted']);
    }
  }
}

if (which.includes('barter')) {
  console.log('\nBARTER: the trade ships with coins, by barter alone (a swap only where each side wants what the other has), and with salt as the money');
  for (const [label, econ] of [['coins', { liquid: 0.5 }], ['barter', { money: 'barter' }], ['salt as the money', { money: 'salt' }], ['salted fish as the money', { money: 'salted fish' }]]) show(label, run({ econ }), ['short', 'trades', 'spread', 'level']);
}

if (which.includes('factions')) {
  console.log('\nFACTIONS: a coin for each of the five cities\' peoples, rates that float with what each coin buys and with what the trade ships change');
  for (const [label, crew] of [['no treasure', {}], ['10 pearls a day as new coins of the nearest city (Rik\'s)', { pearlsADay: 10, as: 'coin' }], ['the second city\'s coin forged, 0.5% more a day', { forged: 0.005 }]]) show(label, run({ econ: { factions: true, liquid: 0.5 }, crew }), ['rates', 'level', 'trades', 'short']);
}

if (which.includes('barter')) {
  setTo({});
  const w = R.world(JSON.parse(JSON.stringify(data)));
  const s = R.newGame(w, 1);
  const e = E.setUp(s);
  const places = [...e.places.values()];
  const tally = { pairs: 0, both: 0, one: 0, none: 0, salt: 0 };
  for (const a of places) for (const b of places) {
    if (a.id >= b.id || R.metres(w, w.islands[a.id], w.islands[b.id]) > 30000) continue;
    const ga = new Set(Object.keys(a.stock)), gb = new Set(Object.keys(b.stock));
    const aHas = [...ga].some(g => !gb.has(g)), bHas = [...gb].some(g => !ga.has(g));
    tally.pairs++;
    if (aHas && bHas) tally.both++; else if (aHas || bHas) tally.one++; else tally.none++;
  }
  const bySize = {};
  for (const p of places) { const k = p.n <= 1 ? 'a hermit' : p.n <= 8 ? 'a farmstead' : p.n <= 48 ? 'a village' : 'a city or great settlement'; const x = (bySize[k] ??= { places: 0, goods: 0 }); x.places++; x.goods += Object.keys(p.stock).length; }
  console.log(`\nBARTER'S DOUBLE WANT: of ${tally.pairs} pairs of settlements within 30 km, ${tally.both} could swap (each has a good the other has none of), ${tally.one} only one way (a coin or a credit needed), ${tally.none} have the same goods`);
  console.log('  goods a settlement makes: ' + Object.entries(bySize).map(([k, v]) => `${k} ${(v.goods / v.places).toFixed(1)} (${v.places})`).join(', '));
}

if (which.includes('buyout')) {
  console.log('\nBUYING A VILLAGE OUT: the price of each coconut as a crew buys the whole stock of a village');
  setTo({});
  R.useClosed(true);
  const w = R.world(JSON.parse(JSON.stringify(data)));
  const s = R.newGame(w, 1);
  const e = E.setUp(s);
  const p = [...e.places.values()].find(x => x.n >= 14 && Object.keys(x.stock).some(g => E.isFood(w.islands[x.id], g) && !w.islands[x.id].fish.includes(g)));
  const isl = w.islands[p.id];
  const g = Object.keys(p.stock).find(x => E.isFood(isl, x) && !isl.fish.includes(x));
  const prices = [];
  while ((p.stock[g] ?? 0) > 0 && prices.length < 200) { prices.push(priceOf(s, e, p.id, g)); p.stock[g]--; }
  console.log(`  ${R.named(isl)} (${p.n} people), ${g}: ${prices.length} bought; the 1st at ${prices[0]}, the ${Math.ceil(prices.length / 2)}th at ${prices[Math.ceil(prices.length / 2) - 1]}, the last at ${prices[prices.length - 1]}; the whole lot ${prices.reduce((a, b) => a + b, 0)}`);
  R.useClosed(false);
}

if (which.includes('crews')) {
  console.log('\nCREWS: six computer crews, 40 hours each, the tuned pace, the closed economy');
  R.usePace('tuned'); R.useExtras(true); R.useOutward(true); R.useClosed(true);
  const med = v => [...v].sort((a, b) => a - b)[Math.floor(v.length / 2)];
  for (const [label, o, routes] of [['as it was', { sailcloth: false, barterKm: 0 }, false], ['with home\'s sailcloth', { barterKm: 0 }, false], ['sailcloth, and the villages over 40 km from a city barter', {}, false], ['the same, and the crew runs goods out to the barter villages', {}, true]]) {
    Object.assign(E.Econ, defaults, o);
    Barter.routes = routes;
    const w = R.world(JSON.parse(JSON.stringify(data)));
    const rs = [1, 2, 3, 4, 5, 6].map(c => report(play(w, c, 40)));
    const m = k => med(rs.map(k));
    console.log(`  ${label}: earned ${m(r => r.earned)}, ship after ${m(r => r.ship ?? 99)} h, islands landed on ${m(r => r.visited)}, home's chest at the end ${m(r => r.closed.homeChest)}, asks unpaid ${m(r => r.closed.unpaid)}, home's markets ${m(r => r.closed.markets)} bringing it ${m(r => r.closed.marketFor)}, sails woven in the world ${m(r => r.closed.woven)}, goods-paid asks ${m(r => r.closed.barterAsks)}, swaps ${m(r => r.closed.swaps)}, runs to barter villages ${m(r => r.closed.barterRuns)}, crew's goods sold ${m(r => Object.values(r.sales).reduce((a, b) => a + b, 0))}`);
  }
  Object.assign(E.Econ, defaults);
  Barter.routes = true;
  R.useExtras(false); R.useOutward(false); R.useClosed(false);
}
