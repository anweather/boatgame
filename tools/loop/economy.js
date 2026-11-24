// The loop's closed economy (K05, the user 2026-11-24: "Trade should be an economy. I want a closed economy game, or at least explore it."): every settlement's people make goods by their jobs from what their island has and eat and use goods every game day; each good's price there follows its stock against its need; each settlement keeps a chest of coins, and every coin in the world is counted: asks are paid from the giver's chest, a crew's sales are bought with it and what a crew spends goes into it, and the trade ships buy where a good is cheap and sell where it is dear along the city lanes. No coin is made or destroyed but those strewn at sea.
import * as R from './rules.js';
import * as P from './people.js';

export const Econ = {
  coinsEach: 20, makes: { fisher: 4, grower: 4, gatherer: 2, few: 1.5 }, eats: 1, wants: { timber: 0.1, resin: 0.05, salt: 0.03, sail: 0.02, flax: 0.05 },
  worth: 10, luxury: 0.01, days: 7, least: 0.25, most: 4, fishKeeps: 0.5, stockMost: 60, keep: 3, traderCoins: 2000, traderCargo: 30, askShare: 0.25,
};

const FoodWord = /coconut|salted fish|dates|bananas|cheese|grain|breadfruit|sea grapes|ration|fruit|taro|yam/;

export function isFood(isl, g) { return isl.fish.includes(g) || FoodWord.test(g); }

function goodsOf(isl) { return [...new Set([...isl.goods, ...isl.fish])]; }

export function setUp(s) {
  const w = s.w;
  const e = { day: R.dayOf(s.t), places: new Map(), traders: { chest: Econ.traderCoins, hold: {} }, sea: 0, log: { shortDays: 0, trades: 0 } };
  for (const isl of w.islands) {
    if (!isl.settled) continue;
    const people = isl.id === w.home ? P.peopleOf(isl) : null;
    const n = people ? people.length : P.sizeOf(isl);
    const jobs = {};
    if (people) for (const p of people) jobs[p.job] = (jobs[p.job] ?? 0) + 1;
    else for (const j of P.Jobs) jobs[j.id] = Math.round(n * j.share);
    const stock = {};
    for (const g of goodsOf(isl)) stock[g] = Math.round(n * 2);
    e.places.set(isl.id, { id: isl.id, n, jobs, stock, chest: n * Econ.coinsEach, short: 0 });
  }
  s.econ = e;
  return e;
}

function need(isl, p, g) {
  if (isFood(isl, g)) return p.n * Econ.eats;
  return p.n * (Econ.wants[g] ?? Econ.luxury);
}

export function price(s, at, g) {
  const isl = s.w.islands[at], p = place(s, at);
  if (!p) return 0;
  const base = R.good(g, isl.fish.includes(g)).value * Econ.worth;
  if (base <= 0) return 0;
  const want = need(isl, p, g) * Econ.days;
  const ratio = Math.max(Econ.least, Math.min(Econ.most, (want + 1) / ((p.stock[g] ?? 0) + 1)));
  return Math.max(1, Math.round(base * ratio));
}

export function place(s, at) { tick(s); return s.econ.places.get(at); }

function day(s, e) {
  for (const p of e.places.values()) {
    const isl = s.w.islands[p.id];
    const goods = goodsOf(isl);
    const food = goods.filter(g => FoodWord.test(g) && !isl.fish.includes(g));
    const other = goods.filter(g => !isFood(isl, g));
    for (const f of isl.fish) p.stock[f] = Math.floor((p.stock[f] ?? 0) * Econ.fishKeeps);
    const few = p.n <= 3 ? Math.round(p.n * Econ.makes.few) : 0;
    const fishers = (p.jobs.fisher ?? 0) * Econ.makes.fisher + (food.length ? 0 : (p.jobs.grower ?? 0) * Econ.makes.grower) + (food.length ? 0 : few);
    if (isl.fish.length) p.stock[isl.fish[0]] = (p.stock[isl.fish[0]] ?? 0) + fishers;
    if (food.length) p.stock[food[0]] = (p.stock[food[0]] ?? 0) + (p.jobs.grower ?? 0) * Econ.makes.grower + few;
    other.forEach((g, k) => { p.stock[g] = (p.stock[g] ?? 0) + Math.round((p.jobs.gatherer ?? 0) * Econ.makes.gatherer / other.length + (k === 0 ? 0 : 0)); });
    let hungry = p.n * Econ.eats;
    for (const g of Object.keys(p.stock).filter(g => isFood(isl, g)).sort((a, b) => (p.stock[b] ?? 0) - (p.stock[a] ?? 0))) {
      const ate = Math.min(hungry, p.stock[g]);
      p.stock[g] -= ate;
      hungry -= ate;
    }
    if (hungry > 0) { p.short++; e.log.shortDays++; }
    for (const [g, k] of Object.entries(Econ.wants)) if (p.stock[g]) p.stock[g] = Math.max(0, p.stock[g] - Math.ceil(p.n * k));
    for (const g of Object.keys(p.stock)) p.stock[g] = Math.min(p.stock[g], Math.max(Econ.stockMost, p.n * 4));
  }
  traders(s, e);
  const spare = e.traders.chest - Econ.traderCoins;
  const ports = s.w.cities.map(c => e.places.get(c)).filter(Boolean);
  if (spare > ports.length && ports.length) { const each = Math.floor(spare / ports.length); for (const p of ports) p.chest += each; e.traders.chest -= each * ports.length; }
}

function traders(s, e) {
  for (const [a, b] of R.lanes(s.w)) {
    for (const [from, to] of [[a, b], [b, a]]) {
      const A = e.places.get(from), B = e.places.get(to);
      if (!A || !B) continue;
      let best = null, gain = 0;
      for (const g of Object.keys(A.stock)) {
        if ((A.stock[g] ?? 0) < 5) continue;
        const d = priceIn(s, e, to, g) - priceIn(s, e, from, g);
        if (d > gain) { gain = d; best = g; }
      }
      if (!best) continue;
      const n = Math.min(Econ.traderCargo, A.stock[best] - 2);
      let paid = 0, got = 0;
      for (let k = 0; k < n; k++) {
        const buy = priceIn(s, e, from, best), sell = priceIn(s, e, to, best);
        if (sell <= buy || e.traders.chest < buy || B.chest < sell) break;
        A.stock[best]--; A.chest += buy; e.traders.chest -= buy;
        B.stock[best] = (B.stock[best] ?? 0) + 1; B.chest -= sell; e.traders.chest += sell;
        paid += buy; got += sell;
      }
      if (got) e.log.trades++;
    }
  }
}

function priceIn(s, e, at, g) {
  const isl = s.w.islands[at], p = e.places.get(at);
  const base = R.good(g, isl.fish.includes(g)).value * Econ.worth;
  const want = need(isl, p, g) * Econ.days;
  return Math.max(1, Math.round(base * Math.max(Econ.least, Math.min(Econ.most, (want + 1) / ((p.stock[g] ?? 0) + 1)))));
}

export function tick(s) {
  const e = s.econ ?? setUp(s);
  const now = R.dayOf(s.t);
  while (e.day < now) { e.day++; day(s, e); }
}

export function sell(s, g) {
  const p = place(s, s.at);
  let n = 0, coins = 0;
  while (R.have(s, g) > 0) {
    const pr = price(s, s.at, g);
    if (p.chest < pr) break;
    R.take(s, g, 1);
    p.stock[g] = (p.stock[g] ?? 0) + 1;
    p.chest -= pr; s.coins += pr; coins += pr; n++;
  }
  return { n, coins };
}

export function surplus(s, at, g) {
  const p = place(s, at), isl = s.w.islands[at];
  return Math.max(0, (p.stock[g] ?? 0) - Math.ceil(need(isl, p, g) * Econ.keep));
}

export function buy(s, g, most) {
  const p = place(s, s.at);
  let n = 0, coins = 0;
  while (n < most && surplus(s, s.at, g) > 0 && R.room(s, g, s.w.islands[s.at].fish.includes(g)) > 0) {
    const pr = price(s, s.at, g);
    if (s.coins < pr) break;
    p.stock[g]--; p.chest += pr; s.coins -= pr; coins += pr; n++;
    R.put(s, g, 1, s.w.islands[s.at].fish.includes(g));
  }
  return { n, coins };
}

export function pay(s, giver, coins) {
  const p = place(s, giver);
  const paid = Math.max(0, Math.min(coins, p.chest));
  p.chest -= paid;
  return paid;
}

export function received(s, at, coins) {
  const p = place(s, at) ?? place(s, s.w.home);
  p.chest += coins;
}

export function slots(s, at, n) {
  const p = place(s, at);
  return p ? Math.max(1, Math.min(n, Math.floor(p.chest * Econ.askShare / 40))) : n;
}

export function total(s) {
  const e = s.econ ?? setUp(s);
  let c = e.traders.chest + s.coins + (s.chest ?? 0) + e.sea;
  for (const p of e.places.values()) c += p.chest;
  return c;
}
