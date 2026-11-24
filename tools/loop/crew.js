// The computer-played crew's mind (prototype E, K09), with no Node or page code, so the command line (bot.mjs) and the page (index.html) both run it: on the loop's rules it takes the asks that pay best for the minutes they cost, gathers for the canoe and then the ship, works for the city's standing once it can afford the ship, waits ashore while a storm is signed on its course, and explores when idle.
import * as R from './rules.js';
import * as E from './economy.js';

const legGap = (s, a, b) => Math.max(200, R.metres(s.w, s.w.islands[a], s.w.islands[b]) - s.w.islands[a].shore - s.w.islands[b].shore);

function tree(s, from, boat) {
  const key = `${from}|${boat}|${s.sighted.size}`;
  s.routes ??= new Map();
  if (s.routes.has(key)) return s.routes.get(key);
  if (s.routes.size > 400) s.routes.clear();
  const known = new Set([...s.sighted, from]);
  const leg = R.Boats[boat].leg;
  const dist = new Map([[from, 0]]), prev = new Map(), done = new Set();
  const open = [[0, from]];
  while (open.length) {
    let k = 0;
    for (let i = 1; i < open.length; i++) if (open[i][0] < open[k][0]) k = i;
    const [d, at] = open.splice(k, 1)[0];
    if (done.has(at)) continue;
    done.add(at);
    for (const n of s.w.islands[at].near) {
      if (!known.has(n) || done.has(n)) continue;
      const g = legGap(s, at, n);
      if (g > leg) continue;
      const nd = d + g + 300;
      if (nd < (dist.get(n) ?? Infinity)) { dist.set(n, nd); prev.set(n, at); open.push([nd, n]); }
    }
  }
  const t = { dist, prev };
  s.routes.set(key, t);
  return t;
}

export function route(s, to, boat = s.boat, from = s.at) {
  if (to === from) return [from];
  const t = tree(s, from, boat);
  if (!t.dist.has(to)) return null;
  const path = [to];
  while (path[0] !== from) path.unshift(t.prev.get(path[0]));
  return path;
}

function routeMinutes(s, path) {
  let m = 0;
  for (let k = 1; k < path.length; k++) m += legGap(s, path[k - 1], path[k]) / R.Boats[s.boat].speed / 60;
  return m / R.Pace.peg;
}

function step(a) { return a.steps.find(x => x.have < x.need); }

function sourceOf(s, what, near) {
  let best = null, bd = Infinity;
  for (const id of s.sighted) {
    const isl = s.w.islands[id];
    if (!isl.goods.includes(what) && !isl.fish.includes(what)) continue;
    const d = R.metres(s.w, isl, s.w.islands[near]);
    if (d < bd && route(s, id)) { best = id; bd = d; }
  }
  return best;
}

function targetOf(s, a) {
  const st = step(a);
  if (!st) return null;
  switch (st.kind) {
    case 'gave':
      if (R.have(s, st.what) >= st.need) return { at: st.where };
      if (st.what === 'fresh water') return { at: s.at, act: 'water' };
      if (a.fish) return { at: a.giver, act: 'fish', good: st.what };
      { const src = a.hint !== undefined && route(s, a.hint) ? a.hint : sourceOf(s, st.what, st.where); return src === null ? null : { at: src, act: s.w.islands[src].fish.includes(st.what) ? 'fish' : 'gather', good: st.what }; }
    case 'reached': return { at: st.where };
    case 'sighted': {
      let best = null, bd = Infinity;
      for (const id of s.sighted) {
        const d = R.metres(s.w, s.w.islands[id], s.w.islands[st.where]);
        if (d < bd && route(s, id) && !(s.climbed.has(id) && id !== s.at)) { best = id; bd = d; }
      }
      return best === null ? null : { at: best, act: 'climb' };
    }
    case 'charted': return { at: st.where, act: 'chart' };
    case 'raised': return R.Boats[s.boat].dives ? { at: st.where, act: 'dive' } : null;
    case 'hunted': return { at: st.where, act: 'hunt' };
    case 'sounded': return s.boat === 'raft' ? null : { at: st.where, act: 'sound' };
    case 'seen': { const [isl, v] = st.what.split(':').map(Number); return { at: isl, act: 'view', view: v }; }
    case 'weathered': return null;
  }
  return null;
}

function estimate(s, a) {
  if (a.tells) {
    if (a.kind === 'song' && s.boat !== 'ship') return Infinity;
    let m = 0;
    for (let k = 1; k < a.tells.length; k++) m += legGap(s, a.tells[k - 1], a.tells[k]) / R.Boats[s.boat].speed / 60;
    return (a.kind === 'song' ? m * 2 : m) / R.Pace.peg + 6 * a.steps.length;
  }
  let at = s.at, h = 0;
  for (const st of a.steps) {
    const where = st.where ?? at;
    const p = route(s, where, s.boat, at);
    if (st.kind === 'sighted') continue;
    if (!p) return Infinity;
    h += routeMinutes(s, p) + 6;
    at = where;
  }
  return h + 2;
}

function plan(s) {
  const c = R.Costs;
  if (s.building && s.t >= s.building.ready) return { at: s.building.at, act: 'launch' };
  if (s.building) return null;
  if (s.at === s.w.home && ['timber', 'resin', 'flax'].some(g => R.have(s, g) && !s.jobs.some(a => step(a)?.what === g))) return { at: s.w.home, act: 'store' };
  if (s.boat === 'raft') {
    const store = s.store;
    if (store.timber + R.have(s, 'timber') < c.canoe.timber) return { at: 2, act: 'gather', good: 'timber' };
    if (store.resin + R.have(s, 'resin') < c.canoe.resin) return { at: 2, act: 'gather', good: 'resin' };
    if (R.have(s, 'timber') || R.have(s, 'resin')) return { at: s.w.home, act: 'store' };
    if (R.wealth(s) >= c.canoe.coins) return { at: s.w.home, act: 'canoe' };
    return null;
  }
  if (s.boat === 'canoe' && R.wealth(s) >= c.ship.coins * 0.6) {
    const city = nearestCity(s);
    const store = s.store;
    if (store.timber + R.have(s, 'timber') < c.ship.timber) return { at: 2, act: 'gather', good: 'timber' };
    if (store.resin + R.have(s, 'resin') < c.ship.resin) return { at: 2, act: 'gather', good: 'resin' };
    if (store.sail + Math.floor((store.flax + R.have(s, 'flax')) / c.sailFlax) < c.ship.sail) return { at: s.w.home, act: 'gather', good: 'flax' };
    if (['timber', 'resin', 'flax'].some(g => R.have(s, g))) return { at: s.w.home, act: 'store' };
    if (store.flax >= c.sailFlax) return { at: s.w.home, act: 'weave' };
    if (R.Pace.shipAt === 'home' && R.wealth(s) >= c.ship.coins) return { at: s.w.home, act: 'ship' };
    if (city !== null && s.coins >= c.ship.coins && (s.standing[city] ?? 0) >= c.ship.standing) return { at: city, act: 'ship' };
    if (R.Pace.shipAt === 'city' && city !== null && (s.standing[city] ?? 0) < c.ship.standing && s.at !== city && s.jobs.every(a => a.giver === city) && route(s, city)) return { at: city };
  }
  if (s.boat === 'ship' && R.Extras.projects) {
    const next = R.Projects.find(p => s.projects[p.id] === undefined);
    if (next && R.wealth(s) >= next.coins) {
      for (const [g, n] of Object.entries(next.goods)) {
        if ((s.store[g] ?? 0) + R.have(s, g) < n) return g === 'flax' ? { at: s.w.home, act: 'gather', good: 'flax' } : { at: 2, act: 'gather', good: g };
      }
      if (Object.keys(next.goods).some(g => R.have(s, g))) return { at: s.w.home, act: 'store' };
      return { at: s.w.home, act: 'project', project: next.id };
    }
  }
  return null;
}

function feasible(s, want) {
  if (want.act === 'gather' || want.act === 'fish') return R.room(s, want.good, want.act === 'fish') > 0;
  if (want.act === 'climb') return !s.climbed.has(want.at);
  if (want.act === 'dive') return R.room(s, 'old anchor') > 0;
  return true;
}

const nearestCity = R.nearestCity;

function pick(s, o, want) {
  return o.find(x => x.id === want.act && !x.off && (want.good === undefined || x.good === want.good) && (want.view === undefined || x.view === want.view) && (want.project === undefined || x.project === want.project));
}

const Ashore = new Set(['climb', 'view', 'gather', 'hunt']);

function wary(s, want) {
  if (!Ashore.has(want.act)) return null;
  const near = R.threat(s);
  if (!near.length || R.have(s, 'torch') > 0 && (!near.some(h => h.myth) || R.have(s, 'spear') > 0)) return null;
  const wait = R.options(s).find(o => o.id === 'rest' && o.label.startsWith('Wait in the boat'));
  return wait && wait.minutes <= 10 ? wait : 'skip';
}

function arm(s) {
  if (!R.Extras.hunters) return;
  const o = R.options(s);
  if (R.have(s, 'torch') < 2 && s.coins >= 12) { const t = o.find(x => x.id === 'buy' && x.good === 'torch' && !x.off); if (t) R.act(s, t); }
  if (R.have(s, 'spear') < 1 && s.coins >= 60 && s.boat !== 'raft') { const sp = o.find(x => x.id === 'buy' && x.good === 'spear' && !x.off); if (sp) R.act(s, sp); }
}

function takeAsks(s) {
  const city = nearestCity(s);
  const asks = R.board(s).map(a => ({ a, h: estimate(s, a) })).filter(x => Number.isFinite(x.h));
  for (const x of asks) x.score = x.a.coins / Math.max(5, x.h) * 60 * (x.a.giver === city && s.boat === 'canoe' ? 3 : 1) * (x.a.barter ? Barter.worth : 1);
  asks.sort((p, q) => q.score - p.score);
  const forShip = R.Pace.shipAt === 'city' && s.boat === 'canoe' && R.wealth(s) >= R.Costs.ship.coins * 0.6 && (s.standing[city] ?? 0) < R.Costs.ship.standing;
  for (const x of asks) {
    if (s.jobs.length >= R.Rules.mostJobs) break;
    if (forShip && x.a.giver !== city) continue;
    if (x.score < 20 || x.a.kind === 'weather' && s.boat !== 'ship') continue;
    if (x.a.until !== null && s.t + x.h > x.a.until) continue;
    R.takeAsk(s, x.a);
  }
}

export const Barter = { worth: 0.6, routes: true };

export const Trader = { mostMinutes: 45, leastPerMinute: 2, barterMinutes: 180, resale: 0.8 };

function barterBack(s, at, g) {
  const e = s.econ, p = e.places.get(at), isl = s.w.islands[at];
  const mine = E.worthIn(s, e, at, g);
  let best = 0;
  for (const h of Object.keys(p.stock)) {
    if (h === g || E.surplus(s, at, h) < 1) continue;
    const units = mine / E.worthIn(s, e, at, h);
    const market = nearestCoinMarket(s, at, h);
    if (market !== null) best = Math.max(best, units * E.price(s, market, h) * Trader.resale);
  }
  void isl;
  return best;
}

function nearestCoinMarket(s, from, g) {
  let best = null, bd = Infinity;
  for (const id of s.sighted) {
    const isl = s.w.islands[id];
    if (!isl.settled || E.barters(s, id)) continue;
    const d = R.metres(s.w, s.w.islands[from], isl);
    if (d < bd) { bd = d; best = id; }
  }
  return best;
}

function trade(s) {
  const here = s.w.islands[s.at];
  let best = null;
  for (const g of s.boat === 'ship' ? Object.keys(E.place(s, s.at).stock) : [...here.goods, ...here.fish]) {
    const spare = E.surplus(s, s.at, g);
    if (spare < 3 || ['timber', 'resin', 'flax'].includes(g) && s.boat !== 'ship') continue;
    const cost = R.price(s, g);
    const n = Math.min(spare, R.room(s, g, here.fish.includes(g)), Math.floor(s.coins / Math.max(cost, 1)));
    if (n < 2) continue;
    for (const id of s.sighted) {
      const to = s.w.islands[id];
      if (id === s.at || !to.settled) continue;
      const path = route(s, id);
      if (!path) continue;
      const m = routeMinutes(s, path) + 3;
      if (E.barters(s, id)) {
        if (!Barter.routes || s.boat !== 'ship' || m * 2 > Trader.barterMinutes) continue;
        const back = barterBack(s, id, g);
        if (!back) continue;
        const per = (back * n - cost * n) / (m * 2);
        if (per > Trader.leastPerMinute && (!best || per > best.per)) best = { to: id, good: g, n, per, barter: true };
        continue;
      }
      if (m > Trader.mostMinutes) continue;
      const sell = E.price(s, id, g) * 0.8;
      const per = (sell - cost) * n / m;
      if (per > Trader.leastPerMinute && (!best || per > best.per)) best = { to: id, good: g, n, per };
    }
  }
  if (!best) return;
  R.act(s, { id: 'buygood', good: best.good, most: best.n });
  if (R.have(s, best.good) > 0) { s.cargo = { to: best.to, good: best.good }; if (best.barter) s.stats.barterRuns = (s.stats.barterRuns ?? 0) + 1; }
}

function provision(s, leg) {
  if (!R.Extras.provisions) return false;
  const need = R.needsFor(s, leg.sailed);
  const here = s.w.islands[s.at];
  if (R.have(s, 'fresh water') < need.water && R.room(s, 'fresh water') > 0 && (here.water || here.settled)) { R.act(s, { id: 'water' }); return true; }
  if (R.foodIn(s) < need.food) {
    const buy = R.options(s).find(o => o.id === 'buy' && o.good === 'ration' && !o.off);
    if (buy) { R.act(s, buy); return true; }
    const fish = here.fish.find(f => R.room(s, f, true) > 0);
    if (fish && !s.fishedFor?.has(Math.floor(s.t))) { (s.fishedFor ??= new Set()).add(Math.floor(s.t)); R.act(s, { id: 'fish', good: fish }); return R.foodIn(s) > 0; }
  }
  return false;
}

function go(s, to) {
  const p = route(s, to);
  if (!p || p.length < 2) return false;
  const next = p[1];
  const leg = R.legOf(s, next);
  if (leg.why.length) return false;
  if (provision(s, leg)) return true;
  if (s.boat !== 'ship' && R.signsAlong(s, next)) { R.act(s, { id: 'rest', minutes: R.Minutes.wait }); return true; }
  R.sail(s, next);
  return true;
}

function turn(s) {
  const o = R.options(s);
  const launch = o.find(x => x.id === 'launch');
  if (launch) return R.act(s, launch);
  if (s.cargo && s.at === s.cargo.to) s.cargo = null;
  for (const x of o.filter(x => x.id === 'sell')) {
    const needed = s.jobs.some(a => step(a)?.what === x.good) || ['timber', 'resin', 'flax', 'sail'].includes(x.good) || (s.cargo && s.cargo.good === x.good);
    if (!needed) R.act(s, x);
  }
  if (R.board(s).length) takeAsks(s);
  if (s.w.islands[s.at].settled) arm(s);
  if (R.Extras.closed && !s.cargo && s.w.islands[s.at].settled) trade(s);
  if (s.damaged) { const m = o.find(x => x.id === 'mend'); if (m) return R.act(s, m); }
  const wants = [plan(s), ...s.jobs.map(a => targetOf(s, a)), s.cargo ? { at: s.cargo.to } : null].filter(w => w && feasible(s, w));
  wants.sort((p, q) => (p.at === s.at ? 0 : 1) - (q.at === s.at ? 0 : 1));
  for (const want of wants) {
    if (want.at !== s.at) { if (go(s, want.at)) return; continue; }
    if (!want.act) { R.act(s, { id: 'rest', minutes: 1 }); return; }
    const care = wary(s, want);
    if (care === 'skip') continue;
    if (care) return R.act(s, care);
    const x = pick(s, R.options(s), want);
    if (x) return R.act(s, x);
  }
  for (const a of [...s.jobs]) if (s.t - a.taken > 60 && !(targetOf(s, a) && feasible(s, targetOf(s, a)))) { s.jobs = s.jobs.filter(j => j !== a); s.stats.failed.push({ kind: a.kind, coins: a.coins, dropped: true }); }
  const here = s.w.islands[s.at];
  const climb = o.find(x => x.id === 'climb');
  if (climb) return R.act(s, climb);
  const unseen = [...s.sighted].filter(id => !s.visited.has(id) && route(s, id));
  unseen.sort((a, b) => R.metres(s.w, s.w.islands[a], here) - R.metres(s.w, s.w.islands[b], here));
  const settled = [...s.sighted].filter(id => s.w.islands[id].settled && id !== s.at && route(s, id));
  settled.sort((a, b) => R.metres(s.w, s.w.islands[a], here) - R.metres(s.w, s.w.islands[b], here));
  if (unseen.length && (s.jobs.length || R.unit(s.seed, Math.floor(s.t / 5), 5) < 0.5)) { if (go(s, unseen[0])) return; }
  if (!here.settled && settled.length) { if (go(s, settled[0])) return; }
  if (unseen.length && go(s, unseen[0])) return;
  return R.act(s, { id: 'rest', minutes: R.Minutes.wait });
}

export function play(data, seed, hours = 20, watch = null) {
  const s = R.newGame(data, seed);
  let guard = 0, still = 0;
  while (s.t < hours * 60 && guard++ < 400000) {
    const t = s.t, n = s.journal.length;
    turn(s);
    if (watch) watch(s);
    still = s.t === t && s.journal.length === n ? still + 1 : 0;
    if (still > 2) { s.stats.stuck = (s.stats.stuck ?? 0) + 1; R.act(s, { id: 'rest', minutes: 1 }); still = 0; }
  }
  return s;
}

export function report(s) {
  const by = {};
  for (const a of s.stats.asks) { const k = (by[a.kind] ??= { n: 0, coins: 0, minutes: 0 }); k.n++; k.coins += a.coins; k.minutes += a.hours; }
  const mins = Object.entries(s.stats.hours).sort((a, b) => b[1] - a[1]);
  const total = mins.reduce((a, h) => a + h[1], 0);
  const earned = s.stats.asks.reduce((a, x) => a + x.coins, 0);
  return {
    hours: +(s.t / 60).toFixed(1), coins: s.coins, earned, perHour: Math.round(earned / (s.t / 60)), asks: s.stats.asks.length, failed: s.stats.failed.length, swamped: s.stats.swamped,
    canoe: s.stats.canoe === null ? null : +(s.stats.canoe / 60).toFixed(1), ship: s.stats.ship === null ? null : +(s.stats.ship / 60).toFixed(1),
    sighted: s.sighted.size, visited: s.visited.size, charted: s.charted.size, views: s.seen.size, stuck: s.stats.stuck ?? 0,
    closed: s.econ ? { total: E.total(s), sea: s.econ.sea, shortDays: s.econ.log.shortDays, trades: s.econ.log.trades, unpaid: s.stats.unpaid ?? 0, chests: [...s.econ.places.values()].reduce((a, p) => a + p.chest, 0), homeChest: s.econ.places.get(s.w.home).chest, traderChest: s.econ.traders.chest, bought: s.bought ?? 0, marketFor: s.stats.marketFor ?? 0, woven: s.econ.log.woven ?? 0, paidInGoods: s.stats.paidInGoods ?? 0, swaps: s.stats.swaps ?? 0, swapped: s.stats.swapped ?? 0, barterAsks: s.stats.asks.filter(a => a.barter).length, barterRuns: s.stats.barterRuns ?? 0, markets: s.stats.asks.filter(a => a.kind === "market").length } : null,
    traders: s.stats.traders ?? 0, traderCoins: s.stats.traderCoins ?? 0, lostCoins: s.stats.lostCoins ?? 0, songs: s.stats.asks.filter(a => a.kind === 'song').length, far: s.stats.asks.filter(a => a.kind === 'far').length, sales: s.stats.sales ?? {},
    purse: R.wealth(s), met: s.stats.met ?? 0, drove: s.stats.drove ?? 0, mauled: s.stats.mauled ?? 0, short: s.stats.short ?? 0, projects: (s.stats.projects ?? []).map(p => `${p.id} ${(p.at / 60).toFixed(1)} h`),
    kinds: Object.fromEntries(Object.entries(by).map(([k, v]) => [k, { n: v.n, perHour: Math.round(v.coins / Math.max(v.minutes, 1) * 60), mean: Math.round(v.coins / v.n), minutes: Math.round(v.minutes / v.n) }])),
    time: Object.fromEntries(mins.map(([k, v]) => [k, Math.round(v / total * 100)])),
  };
}

