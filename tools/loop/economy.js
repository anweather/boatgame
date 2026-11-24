// The loop's closed economy (K05, the user 2026-11-24: "Trade should be an economy. I want a closed economy game, or at least explore it."): every settlement's people make goods by their jobs from what their island has and eat and use goods every game day; each good's price there follows its stock against its need; each settlement keeps a chest of coins, and every coin in the world is counted: asks are paid from the giver's chest, a crew's sales are bought with it and what a crew spends goes into it, and the trade ships buy where a good is cheap and sell where it is dear along the city lanes. No coin is made or destroyed but those strewn at sea. Weavers make sailcloth from flax (home's export, the user 2026-11-24); villages far from any city barter, keeping no coins, paying asks in their own goods and swapping goods for goods, each swap judged on its own.
import * as R from './rules.js';
import * as P from './people.js';

export const Econ = {
  coinsEach: 20, makes: { fisher: 4, grower: 4, gatherer: 2, few: 1.5 }, eats: 1, wants: { timber: 0.1, resin: 0.05, salt: 0.03, sail: 0.02, flax: 0.05 },
  worth: 10, liquid: 0.5, sailcloth: true, weave: { flax: 4, each: 1 }, barterKm: 40, money: 'coins', factions: false, rateMoves: 0.05, luxury: 0.01, days: 7, least: 0.25, most: 4, fishKeeps: 0.5, stockMost: 60, keep: 3, traderCoins: 2000, traderCargo: 30, askShare: 0.25,
};

const FoodWord = /coconut|salted fish|dates|bananas|cheese|grain|breadfruit|sea grapes|ration|fruit|taro|yam/;

export function isFood(isl, g) { return isl.fish.includes(g) || FoodWord.test(g); }

function goodsOf(isl) { return [...new Set([...isl.goods, ...isl.fish])]; }

export function setUp(s) {
  const w = s.w;
  const e = { day: R.dayOf(s.t), places: new Map(), traders: { chest: Econ.money === 'coins' ? Econ.traderCoins : 0, hold: {} }, sea: 0, log: { shortDays: 0, trades: 0 } };
  for (const isl of w.islands) {
    if (!isl.settled) continue;
    const people = isl.id === w.home ? P.peopleOf(isl) : null;
    const n = people ? people.length : P.sizeOf(isl);
    const jobs = {};
    if (people) for (const p of people) jobs[p.job] = (jobs[p.job] ?? 0) + 1;
    else for (const j of P.Jobs) jobs[j.id] = Math.round(n * j.share);
    const stock = {};
    for (const g of goodsOf(isl)) stock[g] = Math.round(n * 2);
    const barter = Econ.barterKm > 0 && !isl.city && isl.id !== w.home && cityKm(w, isl) > Econ.barterKm;
    e.places.set(isl.id, { id: isl.id, n, jobs, stock, chest: Econ.money === 'coins' && !barter ? n * Econ.coinsEach : 0, short: 0, faction: factionOf(w, isl), barter });
  }
  e.rates = w.cities.map(() => 1);
  e.traders.chests = w.cities.map(() => Econ.money === 'coins' ? Econ.traderCoins / w.cities.length : 0);
  if (!Econ.factions) e.traders.chests = [e.traders.chest];
  s.econ = e;
  return e;
}

export function cityKm(w, isl) {
  let best = Infinity;
  for (const c of w.cities) best = Math.min(best, R.metres(w, isl, w.islands[c]));
  return best / 1000;
}

export function barters(s, at) { const p = s.econ ? s.econ.places.get(at) : place(s, at); return !!p?.barter; }

export function factionOf(w, isl) {
  if (!Econ.factions || !w.cities.length) return 0;
  let best = 0, bd = Infinity;
  w.cities.forEach((c, k) => { const d = R.metres(w, isl, w.islands[c]); if (d < bd) { bd = d; best = k; } });
  return best;
}

function liquidity(p) {
  if (!Econ.liquid || Econ.money !== 'coins') return 1;
  return Math.max(1 / 3, Math.min(3, Math.pow(Math.max(p.chest, 1) / p.n / Econ.coinsEach, Econ.liquid)));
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
  return Math.max(1, Math.round(base * ratio * liquidity(p)));
}

export function place(s, at) { tick(s); return s.econ.places.get(at); }

export function day(s, e = s.econ ?? setUp(s)) {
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
    if (Econ.sailcloth && p.jobs.weaver) {
      const n = Math.min(p.jobs.weaver * Econ.weave.each, Math.floor((p.stock.flax ?? 0) / Econ.weave.flax));
      if (n > 0) { p.stock.flax -= n * Econ.weave.flax; p.stock.sail = (p.stock.sail ?? 0) + n; e.log.woven = (e.log.woven ?? 0) + n; }
    }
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
  if (Econ.money === 'coins') traders(s, e); else barter(s, e);
  if (Econ.money === 'coins' && !Econ.factions) {
    const spare = e.traders.chest - Econ.traderCoins;
    const ports = s.w.cities.map(c => e.places.get(c)).filter(Boolean);
    if (spare > ports.length && ports.length) { const each = Math.floor(spare / ports.length); for (const p of ports) p.chest += each; e.traders.chest -= each * ports.length; }
  }
  if (Econ.factions && Econ.money === 'coins') floatRates(s, e);
}

export function priceLevel(s, e, faction = null) {
  let sum = 0, n = 0;
  for (const p of e.places.values()) {
    if (faction !== null && p.faction !== faction) continue;
    const isl = s.w.islands[p.id];
    for (const g of Object.keys(p.stock)) { const base = R.good(g, isl.fish.includes(g)).value * Econ.worth; if (base > 0) { sum += priceIn(s, e, p.id, g) / base; n++; } }
  }
  return n ? sum / n : 1;
}

function floatRates(s, e) {
  const levels = s.w.cities.map((c, k) => priceLevel(s, e, k));
  const mean = levels.reduce((a, b) => a + b, 0) / levels.length;
  e.rates = e.rates.map((r, k) => r + Econ.rateMoves * (mean / levels[k] - r));
}

function barter(s, e) {
  const lanes = R.lanes(s.w);
  const medium = Econ.money === 'barter' ? null : Econ.money;
  for (const [a, b] of lanes) {
    const A = e.places.get(a), B = e.places.get(b);
    if (!A || !B) continue;
    for (let round = 0; round < Econ.traderCargo; round++) {
      let best = null;
      for (const ga of Object.keys(A.stock)) {
        if ((A.stock[ga] ?? 0) < 3) continue;
        for (const gb of Object.keys(B.stock)) {
          if (ga === gb || (B.stock[gb] ?? 0) < 3) continue;
          const aGives = worthIn(s, e, a, ga), aGets = worthIn(s, e, a, gb), bGives = worthIn(s, e, b, gb), bGets = worthIn(s, e, b, ga);
          const gain = Math.min(aGets - aGives, bGets - bGives);
          if (gain > 0 && (!best || gain > best.gain)) best = { ga, gb, gain };
        }
      }
      if (best) {
        A.stock[best.ga]--; B.stock[best.ga] = (B.stock[best.ga] ?? 0) + 1;
        B.stock[best.gb]--; A.stock[best.gb] = (A.stock[best.gb] ?? 0) + 1;
        e.log.trades++;
        continue;
      }
      if (!medium) break;
      let moved = false;
      for (const [X, Y, x, y] of [[A, B, a, b], [B, A, b, a]]) {
        for (const g of Object.keys(X.stock)) {
          if ((X.stock[g] ?? 0) < 3 || g === medium) continue;
          const sellsFor = worthIn(s, e, y, g) - worthIn(s, e, x, g);
          if (sellsFor <= 0 || (Y.stock[medium] ?? 0) < 1) continue;
          if (worthIn(s, e, x, medium) > worthIn(s, e, y, g) * 1.5) continue;
          X.stock[g]--; Y.stock[g] = (Y.stock[g] ?? 0) + 1;
          Y.stock[medium]--; X.stock[medium] = (X.stock[medium] ?? 0) + 1;
          e.log.trades++; moved = true; break;
        }
        if (moved) break;
      }
      if (!moved) break;
    }
  }
}

function traders(s, e) {
  for (const [a, b] of R.lanes(s.w)) {
    for (const [from, to] of [[a, b], [b, a]]) {
      const A = e.places.get(from), B = e.places.get(to);
      if (!A || !B) continue;
      let best = null, gain = 0;
      for (const g of Object.keys(A.stock)) {
        if ((A.stock[g] ?? 0) < 5) continue;
        const d = priceIn(s, e, to, g) * (Econ.factions ? e.rates[B.faction] : 1) - priceIn(s, e, from, g) * (Econ.factions ? e.rates[A.faction] : 1);
        if (d > gain) { gain = d; best = g; }
      }
      if (!best) continue;
      const n = Math.min(Econ.traderCargo, A.stock[best] - 2);
      let paid = 0, got = 0;
      for (let k = 0; k < n; k++) {
        const buy = priceIn(s, e, from, best), sell = priceIn(s, e, to, best);
        const fa = Econ.factions ? A.faction : 0, fb = Econ.factions ? B.faction : 0;
        const ra = Econ.factions ? e.rates[fa] : 1, rb = Econ.factions ? e.rates[fb] : 1;
        if (sell * rb <= buy * ra || B.chest < sell) break;
        if (Econ.factions) { if (!exchange(s, e, fa, buy)) break; e.traders.chests[fa] -= buy; } else { if (e.traders.chest < buy) break; e.traders.chest -= buy; }
        A.stock[best]--; A.chest += buy;
        B.stock[best] = (B.stock[best] ?? 0) + 1; B.chest -= sell;
        if (Econ.factions) e.traders.chests[fb] += sell; else e.traders.chest += sell;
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
  return Math.max(1, Math.round(base * Math.max(Econ.least, Math.min(Econ.most, (want + 1) / ((p.stock[g] ?? 0) + 1))) * liquidity(p)));
}

export function worthIn(s, e, at, g) {
  const isl = s.w.islands[at], p = e.places.get(at);
  const base = R.good(g, isl.fish.includes(g)).value * Econ.worth;
  return base * Math.max(Econ.least, Math.min(Econ.most, (need(isl, p, g) * Econ.days + 1) / ((p.stock[g] ?? 0) + 1)));
}

function exchange(s, e, want, coins) {
  const ch = e.traders.chests;
  if (ch[want] >= coins) return true;
  for (let f = 0; f < ch.length && ch[want] < coins; f++) {
    if (f === want || ch[f] <= 0) continue;
    const port = e.places.get(s.w.cities[f]), there = e.places.get(s.w.cities[want]);
    const needIn = coins - ch[want];
    const give = Math.min(ch[f], Math.ceil(needIn * e.rates[want] / e.rates[f] * 1.05));
    const get = Math.min(there.chest, Math.floor(give * e.rates[f] / e.rates[want] / 1.05));
    if (get <= 0) continue;
    ch[f] -= give; port.chest += give;
    there.chest -= get; ch[want] += get;
    e.rates[f] *= 1 - Econ.rateMoves * give / Math.max(1, moneyOf(e, f));
    e.rates[want] *= 1 + Econ.rateMoves * get / Math.max(1, moneyOf(e, want));
  }
  return ch[want] >= coins;
}

export function moneyOf(e, f) {
  let c = e.traders.chests[f] ?? 0;
  for (const p of e.places.values()) if (p.faction === f) c += p.chest;
  return c;
}

export function tick(s) {
  const e = s.econ ?? setUp(s);
  const now = R.dayOf(s.t);
  while (e.day < now) { e.day++; day(s, e); }
}

function spareGood(s, at, not) {
  const p = place(s, at);
  let best = null, most = 0;
  for (const g of Object.keys(p.stock)) { if (g === not) continue; const n = surplus(s, at, g); if (n > most) { most = n; best = g; } }
  return best;
}

function give(s, at, worth, not = null) {
  const e = s.econ, p = place(s, at), isl = s.w.islands[at];
  let credit = worth, given = 0;
  const got = {};
  for (let tries = 0; tries < 6 && credit > 0; tries++) {
    const h = spareGood(s, at, not);
    if (!h) break;
    const each = worthIn(s, e, at, h);
    if (credit < each) break;
    while (credit >= each && surplus(s, at, h) > 0 && R.room(s, h, isl.fish.includes(h)) > 0) {
      p.stock[h]--; R.put(s, h, 1, isl.fish.includes(h)); credit -= each; given += each; got[h] = (got[h] ?? 0) + 1;
    }
    if (R.room(s, h, isl.fish.includes(h)) < 1) break;
  }
  return { given, got };
}

export function sell(s, g) {
  const p = place(s, s.at);
  if (p.barter) {
    let n = 0, worth = 0;
    while (R.have(s, g) > 0 && n < 60) {
      R.take(s, g, 1);
      p.stock[g] = (p.stock[g] ?? 0) + 1;
      worth += worthIn(s, s.econ, s.at, g); n++;
    }
    const r = give(s, s.at, worth, g);
    s.stats.swaps = (s.stats.swaps ?? 0) + 1;
    s.stats.swapped = (s.stats.swapped ?? 0) + r.given;
    return { n, coins: 0, got: r.got };
  }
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
  if (p.barter) return { n: 0, coins: 0 };
  let n = 0, coins = 0;
  while (n < most && (place(s, s.at).stock[g] ?? 0) > 0 && R.room(s, g, s.w.islands[s.at].fish.includes(g)) > 0) {
    const pr = price(s, s.at, g);
    if (s.coins < pr) break;
    p.stock[g]--; p.chest += pr; s.coins -= pr; coins += pr; n++;
    R.put(s, g, 1, s.w.islands[s.at].fish.includes(g));
  }
  return { n, coins };
}

export function pay(s, giver, coins) {
  const p = place(s, giver);
  if (p.barter) {
    const at = s.at;
    s.at = giver;
    const r = give(s, giver, coins);
    s.at = at;
    s.stats.paidInGoods = (s.stats.paidInGoods ?? 0) + r.given;
    return 0;
  }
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
  if (p?.barter) return n;
  return p ? Math.max(1, Math.min(n, Math.floor(p.chest * Econ.askShare / 40))) : n;
}

export function total(s) {
  const e = s.econ ?? setUp(s);
  let c = (Econ.factions ? e.traders.chests.reduce((a, b) => a + b, 0) : e.traders.chest) + s.coins + (s.chest ?? 0) + e.sea;
  for (const p of e.places.values()) c += p.chest;
  return c;
}
