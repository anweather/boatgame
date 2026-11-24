// The loop prototype's rules (prototype A and E, D25, D34, D36): a crew on the generated world, in real minutes of play (a game day is 20 of them, as play's pace; boats sail at their real speeds; storms come over a place every 1.5 game days, 4 minutes overhead after 6 minutes of signs, never within 10 km of home): boards that offer asks, sailing between islands that are sighted, charting, climbing for the view, gathering, fishing, diving, hunting, selling, and earning the canoe and the ship. No page code: the browser page and the computer crew (bot.mjs) both play these rules.

export const Boats = {
  raft: { name: 'the raft', speed: 1.7, kg: 150, leg: 6000, night: false, swamps: true, dives: false },
  canoe: { name: 'the canoe', speed: 2.6, kg: 320, leg: 20000, night: true, swamps: true, dives: true },
  ship: { name: 'the ship', speed: 4.0, kg: 6000, leg: Infinity, night: true, swamps: false, dives: true },
};

export const Paces = {
  today: { label: 'as today', raft: 1.7, canoe: 2.6, ship: 4.0, raftLeg: 6000, canoeLeg: 20000, pay: 'km', payPerMinute: 0, stormEvery: 30, stormSigns: 6, homeCalmKm: 10, laneCalmKm: 0, peg: 1, shipAt: 'city', standing: 5, spoilMinutes: 0, feast: 'tomorrow', canoeCost: { coins: 20, timber: 4, resin: 2 }, shipCost: { coins: 600, timber: 10, resin: 6, sail: 3 } },
  tuned: { label: 'tuned', raft: 2.2, canoe: 3.5, ship: 4.8, raftLeg: 8000, canoeLeg: 25000, pay: 'time', payPerMinute: 1, stormEvery: 45, stormSigns: 15, homeCalmKm: 12, laneCalmKm: 3, peg: 3, shipAt: 'home', standing: 0, spoilMinutes: 90, feast: 'tonight', canoeCost: { coins: 30, timber: 2, resin: 2 }, shipCost: { coins: 500, timber: 8, resin: 4, sail: 2 } },
};

export let Pace = Paces.today;

import * as E from './economy.js';

export const Extras = { hunters: false, projects: false, provisions: false, outward: false, closed: false };

export function useClosed(on) { Extras.closed = !!on; }

export function useOutward(on) { Extras.outward = !!on; }

export function wealth(s) { return s.coins + (s.chest ?? 0); }

export function useExtras(on) { Extras.hunters = Extras.projects = Extras.provisions = !!on; }

export const Projects = [
  { id: 'lookout', name: 'a lookout tower', coins: 80, goods: { timber: 3 }, minutes: 30, does: 'from it every island within 25 km of home is sighted' },
  { id: 'smokehouse', name: 'a smokehouse', coins: 60, goods: { timber: 2 }, minutes: 30, does: 'fish salted at home keep for good: food for long crossings' },
  { id: 'loft', name: 'a sail loft', coins: 120, goods: { flax: 12 }, minutes: 40, does: 'a sail woven from 4 flax, and a better sail makes the canoe a tenth faster' },
  { id: 'market', name: 'a market', coins: 200, goods: { timber: 4, resin: 2 }, minutes: 60, does: 'two more asks on the home board each day, and a fifth more for goods sold at home' },
  { id: 'shrine', name: 'a calm shrine', coins: 150, goods: { resin: 4 }, minutes: 40, does: 'no storm comes within 20 km of home' },
  { id: 'quay', name: 'a dredged quay', coins: 300, goods: { timber: 6 }, minutes: 60, does: 'the ship lies alongside at home, no row' },
];

export function built(s, id) { return Extras.projects && s.projects?.[id] !== undefined && s.t >= s.projects[id]; }

const Tame = /eagle|falcon|hawk|skua|otter|fox|kestrel|owl|osprey|lynx|wildcat|monitor/;
const Bites = /adder|viper|snake|python|centipede|wolf|raptor|caiman|crocodile/;

export function dangers(isl) { return (isl.hunters || []).filter(h => !Tame.test(h.n) && (h.myth || h.body === 'Large' || h.body === 'Huge' || Bites.test(h.n))); }

export function awake(h, t) {
  const hr = hour(t);
  if (h.active === 'Always') return true;
  if (h.active === 'Day') return hr >= 6 && hr < 18;
  if (h.active === 'Dusk') return (hr >= 17 && hr < 21) || (hr >= 5 && hr < 7);
  return hr >= 20 || hr < 6;
}

export function threat(s) { return Extras.hunters ? dangers(s.w.islands[s.at]).filter(h => awake(h, s.t)) : []; }

export function crewOf(s) { return s.crew ?? { raft: 1, canoe: 2, ship: 4 }[s.boat]; }

const Food = /coconut|salted fish|dates|bananas|cheese|grain|breadfruit|sea grapes|ration|fruit/;

export function foodIn(s) { return s.hold.filter(h => (Food.test(h.good) || h.fish) && !spoiled(s, h)).reduce((a, h) => a + h.n, 0); }

function eat(s, n) {
  let left = n;
  for (const h of s.hold) {
    if (left <= 0) break;
    if (!(Food.test(h.good) || h.fish) || spoiled(s, h)) continue;
    const k = Math.min(h.n, left);
    h.n -= k;
    left -= k;
  }
  s.hold = s.hold.filter(h => h.n > 0);
  return n - left;
}

export function needsFor(s, sailed) { return { water: Math.ceil(crewOf(s) * sailed / 60), food: Math.ceil(crewOf(s) * sailed / 120) }; }

export const Costs = {
  canoe: { coins: 20, timber: 4, resin: 2 },
  ship: { coins: 600, timber: 10, resin: 6, sail: 3, standing: 5 },
  sailFlax: 8,
  mend: 10,
  citySail: 30,
};

export function usePace(name) {
  Pace = Paces[name] ?? Paces.today;
  Boats.raft.speed = Pace.raft; Boats.canoe.speed = Pace.canoe; Boats.ship.speed = Pace.ship;
  Boats.raft.leg = Pace.raftLeg; Boats.canoe.leg = Pace.canoeLeg;
  Costs.canoe = { ...Pace.canoeCost };
  Costs.ship = { ...Pace.shipCost, standing: Pace.standing };
  Rules.stormEvery = Pace.stormEvery; Rules.stormSigns = Pace.stormSigns; Rules.homeCalmKm = Pace.homeCalmKm;
  return Pace;
}

export const Rules = {
  coinsPerKm: 6,
  shipMetresASecond: 4,
  dayMinutes: 20,
  startHour: 7,
  stormEvery: 30,
  stormLasts: 4,
  stormSigns: 6,
  stormCellKm: 12,
  homeCalmKm: 10,
  hazeMetres: 30000,
  deckEye: 2.5,
  dawn: 6,
  dusk: 20,
  mostJobs: 3,
  slots: 3,
  rowMetresASecond: 1.2,
  walk: 1.3,
  margin: 0.25,
};

const Goods = {
  flax: [3, 8], coconut: [1, 1.5], timber: [12, 60], resin: [6, 2], salt: [5, 5], pearl: [40, 0.01], ambergris: [120, 2],
  amethyst: [30, 0.5], lens: [60, 0.2], lodestone: [45, 3], 'glow moss': [8, 0.5, 72], 'lantern cap': [9, 1, 48], guano: [2, 20],
  'walrus ivory': [35, 4], 'deer hide': [10, 6], 'goat hide': [6, 4], 'seal oil': [14, 8], parrotfish: [3, 2, 24], 'reef snapper': [4, 3, 24],
  tuna: [12, 20, 24], cod: [6, 6, 24], 'salted fish': [9, 3], 'bronze bell': [80, 30], 'old anchor': [25, 40], 'giant clam': [18, 15],
  parcel: [0, 5], passenger: [0, 70], consignment: [0, 40], 'fresh water': [1, 10], sail: [30, 15], torch: [3, 1], spear: [15, 2], ration: [2, 1],
};

export function good(id, fish = false) {
  const g = Goods[id];
  if (g) return { id, value: g[0], kg: g[1], spoils: g[2] ?? (fish ? 24 : 0) };
  return { id, value: 4, kg: fish ? 3 : 1, spoils: fish ? 24 : 0 };
}

export function unit(...keys) {
  let h = 0x9e3779b9 | 0;
  for (const k of keys) {
    h = Math.imul(h ^ (k | 0), 0x85ebca6b);
    h ^= h >>> 13;
    h = Math.imul(h, 0xc2b2ae35);
    h ^= h >>> 16;
  }
  return (h >>> 0) / 4294967296;
}

const Starts = ['ka', 'ta', 'mo', 'ri', 'ne', 'ha', 'lo', 'vi', 'su', 'ke', 'po', 'ra', 'to', 'ma', 'sa', 'ni', 'pe', 'wo', 'fa', 'ze'];
const Middles = ['ra', 'ne', 'lo', 'mu', 'ki', 'ta', 'wa', 'ri', 'no', 'pa', 'se', 'ho', 'li', 'va', 'du', 'me', 'go', 'ru'];
const Ends = ['', '', 'n', 'r', 'l', 's', 'th', 'k'];

export function nameFor(key) {
  const u = k => unit(key, k, 77);
  const parts = [Starts[Math.floor(u(1) * Starts.length)]];
  const end = Ends[Math.floor(u(6) * Ends.length)];
  const mids = u(2) < 0.35 && end ? 0 : u(2) < 0.85 ? 1 : 2;
  for (let k = 0; k < mids; k++) parts.push(Middles[Math.floor(u(3 + k) * Middles.length)]);
  parts.push(end);
  const n = parts.join('');
  return n[0].toUpperCase() + n.slice(1);
}

export function world(data) {
  const w = { ...data, byId: data.islands };
  for (const isl of w.islands) {
    isl.title = isl.key < 0 ? isl.name : nameFor(isl.key);
    isl.settled = isl.sites.some(s => s.kind === 'Settlement') || isl.grant === 'City' || isl.id === data.home;
    isl.city = isl.grant === 'City';
    const mean = isl.coast.reduce((a, b) => a + b, 0) / isl.coast.length;
    isl.shore = Math.max(mean, 20);
    isl.near = [];
  }
  for (const a of w.islands) {
    const list = [];
    for (const b of w.islands) if (b !== a) { const d = metres(w, a, b); if (d < 30000) list.push([d, b.id]); }
    list.sort((x, y) => x[0] - y[0]);
    a.near = list.map(x => x[1]);
  }
  return w;
}

export function offset(w, ax, az, bx, bz) {
  let dx = bx - ax;
  dx -= w.around * Math.round(dx / w.around);
  return [dx, bz - az];
}

export function metres(w, a, b) {
  const [dx, dz] = offset(w, a.x, a.z, b.x, b.z);
  return Math.hypot(dx, dz);
}

export const km = (w, a, b) => metres(w, w.islands[a], w.islands[b]) / 1000;

export function weather(state, day) {
  const wind = 1 + Math.floor(unit(state.seed, day, 8) * 4);
  return { wind };
}

const signs = ['cirrus mares\' tails high up', 'a halo round the sun', 'a long swell from the south-west', 'a grey veil thickening', 'the glass falling'];

function onLane(s, x, z) {
  const city = nearestCity(s);
  if (city === null) return Infinity;
  const h = s.w.islands[s.w.home], c = s.w.islands[city];
  const [cx, cz] = offset(s.w, h.x, h.z, c.x, c.z), [px, pz] = offset(s.w, h.x, h.z, x, z);
  const t = Math.max(0, Math.min(1, (px * cx + pz * cz) / Math.max(1, cx * cx + cz * cz)));
  return Math.hypot(px - cx * t, pz - cz * t);
}

export function stormAt(s, x, z, t) {
  const [hx, hz] = offset(s.w, s.w.islands[s.w.home].x, s.w.islands[s.w.home].z, x, z);
  if (Math.hypot(hx, hz) < (built(s, 'shrine') ? 20 : Rules.homeCalmKm) * 1000) return null;
  if (Pace.laneCalmKm > 0 && onLane(s, x, z) < Pace.laneCalmKm * 1000) return null;
  const cx = Math.floor(x / (Rules.stormCellKm * 1000)), cz = Math.floor(z / (Rules.stormCellKm * 1000));
  const phase = unit(s.seed, cx, cz, 11) * Rules.stormEvery;
  const k = Math.floor((t - phase) / Rules.stormEvery);
  const start = phase + k * Rules.stormEvery + unit(s.seed, cx, cz, k) * (Rules.stormEvery - Rules.stormLasts - Rules.stormSigns) + Rules.stormSigns;
  if (t >= start - Rules.stormSigns && t < start + Rules.stormLasts) return { start, end: start + Rules.stormLasts, overhead: t >= start, sign: signs[Math.floor(unit(s.seed, cx, cz, k, 3) * signs.length)] };
  return null;
}

const windFactor = wind => [0.4, 0.6, 1, 1.15, 0.9, 0.6][wind];

export function named(isl) { return isl.key < 0 ? isl.name.replace(/^The /, 'the ') : isl.title; }

export function hour(t) { return ((Rules.startHour + t / Rules.dayMinutes * 24) % 24 + 24) % 24; }
export function dayOf(t) { return Math.floor((Rules.startHour / 24 * Rules.dayMinutes + t) / Rules.dayMinutes); }
export function untilDawn(t) { return ((Rules.dawn - hour(t) + 24) % 24) / 24 * Rules.dayMinutes; }
export function played(t) { const m = Math.floor(t); return m >= 60 ? `${Math.floor(m / 60)} h ${String(m % 60).padStart(2, '0')} min` : `${m} min`; }
export function clock(t) { const h = hour(t); return `${played(t)} in (day ${dayOf(t) + 1}, ${String(Math.floor(h)).padStart(2, '0')}:${String(Math.floor((h % 1) * 60)).padStart(2, '0')})`; }

export function money(c) {
  const g = Math.floor(c / 100), s = Math.floor((c % 100) / 10), b = c % 10;
  return [g && `${g} gold`, s && `${s} silver`, (b || !(g || s)) && `${b} bronze`].filter(Boolean).join(', ');
}

export function newGame(data, seed = 1) {
  const w = data.byId ? data : world(data);
  const s = {
    w, seed, t: 0, at: w.home, boat: 'raft', damaged: false, coins: 0, hold: [], store: { timber: 0, resin: 0, sail: 0, flax: 0, salt: 0 }, projects: {}, weak: false, hurtUntil: 0,
    chest: 0, sold: {}, standing: {}, jobs: [], taken: new Set(), sighted: new Set([w.home]), charted: new Set([w.home]), visited: new Set([w.home]),
    seen: new Set(), climbed: new Set(), building: null, journal: [], stats: { hours: {}, asks: [], failed: [], swamped: 0, canoe: null, ship: null },
  };
  look(s, w.islands[w.home], Rules.deckEye);
  const city = nearestCity(s);
  if (city !== null) { s.sighted.add(city); s.told = city; }
  note(s, `You wake in the village on Home with ${Boats.raft.name}. ${w.islands.filter(i => s.sighted.has(i.id)).length - 1} islands stand on the horizon. The elders tell you the way to the great city on ${s.told !== undefined ? named(w.islands[s.told]) : 'the far side of the sea'}, ${s.told !== undefined ? (metres(w, w.islands[w.home], w.islands[s.told]) / 1000).toFixed(0) : '?'} km off, where ships are built.`);
  return s;
}

export function nearestCity(s) {
  let best = null, bd = Infinity;
  for (const id of s.w.cities) { const d = metres(s.w, s.w.islands[id], s.w.islands[s.w.home]); if (d < bd) { best = id; bd = d; } }
  return best;
}

export function note(s, line) { s.journal.push({ t: s.t, line }); }

function spend(s, what, minutes) {
  if (what !== 'sailing' && what !== 'waiting' && (s.t < s.hurtUntil || s.weak)) minutes *= 1.4;
  s.stats.hours[what] = (s.stats.hours[what] ?? 0) + minutes;
  s.t += minutes;
  if (Extras.projects) for (const p of Projects) if (s.projects[p.id] !== undefined && s.t >= s.projects[p.id] && !s.finished?.has(p.id)) finish(s, p);
}

function finish(s, p) {
  (s.finished ??= new Set()).add(p.id);
  (s.stats.projects ??= []).push({ id: p.id, at: s.t });
  note(s, `The village has finished ${p.name}: ${p.does}.`);
  if (p.id === 'lookout') {
    const home = s.w.islands[s.w.home];
    let n = 0;
    for (const isl of s.w.islands) if (!s.sighted.has(isl.id) && metres(s.w, home, isl) < 25000) { s.sighted.add(isl.id); n++; }
    note(s, `From the tower ${n} more islands are on the chart.`);
  }
}

function meet(s) {
  const near = threat(s);
  if (!near.length) return true;
  const h = near[0];
  s.stats.met = (s.stats.met ?? 0) + 1;
  if (have(s, 'torch') > 0 && (!h.myth || have(s, 'spear') > 0)) {
    take(s, 'torch', 1);
    s.stats.drove = (s.stats.drove ?? 0) + 1;
    note(s, `The ${h.n} comes out of the trees; you swing a burning torch${h.myth ? ' and level a spear' : ''} and it backs away.`);
    return true;
  }
  if (!h.myth && have(s, 'spear') > 0 && crewOf(s) >= 2) {
    s.stats.drove = (s.stats.drove ?? 0) + 1;
    note(s, `The ${h.n} comes at you; your crew stand together with spears levelled and it turns away.`);
    return true;
  }
  s.hold = s.hold.filter(x => ['parcel', 'passenger'].includes(x.good));
  s.hurtUntil = s.t + 30;
  if (Extras.outward) { const lost = Math.floor(s.coins / 2); s.coins -= lost; s.stats.lostCoins = (s.stats.lostCoins ?? 0) + lost; }
  s.stats.mauled = (s.stats.mauled ?? 0) + 1;
  spend(s, 'hurt', 5);
  note(s, `The ${h.n} was about; the signs were there (${h.tell}). It mauls you. You get back to the boat, but what you carried is lost, and you are slow for half an hour.`);
  return false;
}

export function seesFrom(s, x, z, eye, isl) {
  const [dx, dz] = offset(s.w, x, z, isl.x, isl.z);
  const d = Math.max(0, Math.hypot(dx, dz) - isl.shore * 0.8);
  const R = s.w.worldRadius;
  const horizon = Math.sqrt(2 * R * Math.max(eye, 0.5)) + Math.sqrt(2 * R * Math.max(isl.peak, 3));
  return d <= Math.min(horizon, Rules.hazeMetres);
}

export function look(s, from, eye, x = from.x, z = from.z) {
  let found = 0;
  const candidates = from ? [from.id, ...from.near] : s.w.islands.map(i => i.id);
  for (const id of candidates) {
    if (s.sighted.has(id)) continue;
    if (seesFrom(s, x, z, eye, s.w.islands[id])) { s.sighted.add(id); found++; }
  }
  return found;
}

function lookAlong(s, a, b) {
  let found = 0;
  const [dx, dz] = offset(s.w, a.x, a.z, b.x, b.z);
  const n = Math.max(1, Math.ceil(Math.hypot(dx, dz) / 2000));
  const near = new Set([...a.near, ...b.near]);
  for (let k = 1; k <= n; k++) {
    const x = a.x + dx * k / n, z = a.z + dz * k / n;
    for (const id of near) {
      if (s.sighted.has(id)) continue;
      if (seesFrom(s, x, z, Rules.deckEye, s.w.islands[id])) { s.sighted.add(id); found++; }
    }
  }
  return found;
}

export function holdKg(s) { return s.hold.reduce((a, h) => a + good(h.good, h.fish).kg * h.n, 0); }
export function room(s, id, fish = false) { return Math.floor((Boats[s.boat].kg - holdKg(s)) / Math.max(good(id, fish).kg, 0.01)); }
export function have(s, id) { return s.hold.filter(h => h.good === id && !spoiled(s, h)).reduce((a, h) => a + h.n, 0); }
function spoiled(s, h) { const g = good(h.good, h.fish); return g.spoils > 0 && s.t - h.got > (Pace.spoilMinutes || g.spoils / 24 * Rules.dayMinutes); }

export function put(s, id, n, fish = false) {
  if (n <= 0) return 0;
  n = Math.min(n, Math.max(0, room(s, id, fish)));
  if (n > 0) s.hold.push({ good: id, n, got: s.t, fish });
  return n;
}

export function take(s, id, n) {
  let left = n;
  for (const h of s.hold) {
    if (h.good !== id || spoiled(s, h) || left <= 0) continue;
    const k = Math.min(h.n, left);
    h.n -= k;
    left -= k;
  }
  s.hold = s.hold.filter(h => h.n > 0);
  return n - left;
}

function trip(s, a, b) {
  if (Pace.pay !== 'time') return Math.floor(km(s.w, a, b) * Rules.coinsPerKm);
  const gap = Math.max(200, metres(s.w, s.w.islands[a], s.w.islands[b]) - s.w.islands[a].shore - s.w.islands[b].shore);
  const boat = gap <= Boats.raft.leg ? Boats.raft : gap <= Boats.canoe.leg ? Boats.canoe : Boats.ship;
  return Math.floor(gap / boat.speed / 60 * Pace.payPerMinute);
}

function nearFor(s, place, fits) {
  const isl = s.w.islands[place];
  return isl.near.slice(0, 6).filter(p => p !== place && (!fits || fits(s.w.islands[p])));
}

const Kinds = [
  ['fetch', 3], ['carry', 2], ['ferry', 1], ['find', 1], ['chart', 1], ['catch', 2], ['raise', 1], ['hunt', 0.75], ['race', 0.75], ['supply', 1], ['sound', 0.5], ['weather', 0.4], ['tell', 1],
];

function pickKind(u) {
  const total = Kinds.reduce((a, k) => a + k[1], 0);
  let x = u * total;
  for (const [id, wgt] of Kinds) { if ((x -= wgt) < 0) return id; }
  return Kinds[0][0];
}

function makeAsk(s, place, day, slot, tries) {
  const U = k => unit(s.seed, place, day * 64 + slot * 8 + 1 + tries * 1000, k);
  const pick = (list, k) => list.length ? list[Math.min(list.length - 1, Math.floor(U(k) * list.length))] : undefined;
  const isl = s.w.islands[place];
  const start = s.t;
  const dayLong = Rules.dayMinutes;
  const kind = pickKind(U(0));
  const ask = { id: `${place}:${day}:${slot}`, kind, giver: place, coins: 0, standing: 1, steps: [], until: null, words: '' };
  const S = (k, what, where, need) => ({ kind: k, what, where, need, have: 0 });
  const elsewhere = fits => pick(nearFor(s, place, fits), 1);
  switch (kind) {
    case 'fetch': {
      const from = elsewhere(i => i.goods.length > 0);
      if (from === undefined) return null;
      const g = pick(s.w.islands[from].goods, 2);
      const n = 3 + Math.floor(U(3) * 8);
      ask.words = `Bring me ${n} ${g}.`;
      ask.coins = Math.floor(good(g).value * n * 3 / 2) + trip(s, place, from);
      ask.steps.push(S('gave', g, place, n));
      ask.hint = from;
      break;
    }
    case 'carry': {
      const to = elsewhere(i => s.sighted.has(i.id));
      if (to === undefined) return null;
      ask.words = `Take this parcel to them on ${named(s.w.islands[to])}.`;
      ask.coins = trip(s, place, to) + 10;
      ask.steps.push(S('got', 'parcel', place, 1), S('gave', 'parcel', to, 1));
      break;
    }
    case 'ferry': {
      const to = elsewhere(i => s.sighted.has(i.id));
      if (to === undefined) return null;
      ask.words = `Take me across to ${named(s.w.islands[to])}, and be quick about it.`;
      ask.coins = trip(s, place, to) * 2;
      ask.steps.push(S('got', 'passenger', place, 1), S('gave', 'passenger', to, 1));
      ask.until = start + km(s.w, place, to) * 1000 / Rules.shipMetresASecond / 60 * 2 + dayLong / 4;
      break;
    }
    case 'find': {
      const it = elsewhere(i => !s.sighted.has(i.id));
      if (it === undefined) return null;
      ask.words = 'The birds fly home that way at dusk. Find where they go, and tell me.';
      ask.coins = trip(s, place, it) * 2;
      ask.standing = 2;
      ask.steps.push(S('sighted', null, it, 1), S('reached', null, place, 1));
      break;
    }
    case 'chart': {
      const it = elsewhere(i => s.sighted.has(i.id) && !s.charted.has(i.id));
      if (it === undefined) return null;
      ask.words = `Draw me the shore of ${named(s.w.islands[it])}, every cove.`;
      ask.coins = trip(s, place, it) + 75;
      ask.steps.push(S('charted', null, it, 1), S('reached', null, place, 1));
      break;
    }
    case 'catch': {
      if (!isl.fish.length) return null;
      const f = pick(isl.fish, 1);
      const n = 2 + Math.floor(U(2) * 6);
      ask.words = `We feast ${Pace.feast}. ${n} ${f}, fresh.`;
      ask.coins = good(f, true).value * n * 2;
      ask.steps.push(S('gave', f, place, n));
      ask.fish = true;
      ask.until = start + (Pace.spoilMinutes || dayLong);
      break;
    }
    case 'raise': {
      const at = elsewhere(i => i.wrecks.length > 0);
      if (at === undefined) return null;
      const wreck = pick(s.w.islands[at].wrecks, 2);
      const thing = U(3) < 0.5 ? 'bronze bell' : 'old anchor';
      ask.words = `My grandfather's ${wreck} went down off ${named(s.w.islands[at])}. Bring up its ${thing}.`;
      ask.coins = good(thing).value + trip(s, place, at);
      ask.standing = 2;
      ask.steps.push(S('raised', thing, at, 1), S('gave', thing, place, 1));
      break;
    }
    case 'hunt': {
      const at = elsewhere(i => i.hunts.length > 0);
      if (at === undefined) return null;
      const beast = pick(s.w.islands[at].hunts, 2);
      ask.words = `The ${beast} on ${named(s.w.islands[at])} has taken two of ours. Drive it off.`;
      ask.coins = 40 + trip(s, place, at);
      ask.standing = 3;
      ask.steps.push(S('hunted', beast, at, 1), S('reached', null, place, 1));
      break;
    }
    case 'race': {
      const to = elsewhere(i => s.sighted.has(i.id));
      if (to === undefined) return null;
      const k = km(s.w, place, to);
      ask.words = `My boat is faster than yours. To ${named(s.w.islands[to])} and back before mine.`;
      ask.coins = Math.floor(k * 10);
      ask.steps.push(S('reached', null, to, 1), S('reached', null, place, 1));
      ask.race = 2 * k * 1000 / Rules.shipMetresASecond / 60 * 1.15;
      break;
    }
    case 'supply': {
      const to = elsewhere(i => s.sighted.has(i.id));
      if (to === undefined) return null;
      const n = 4 + Math.floor(U(2) * 6);
      ask.words = `The hermit on ${named(s.w.islands[to])} is out of water again. Take ${n} jars.`;
      ask.coins = Math.floor(trip(s, place, to) / 2);
      ask.standing = 3;
      ask.steps.push(S('gave', 'fresh water', to, n));
      break;
    }
    case 'sound': {
      const at = elsewhere(i => s.charted.has(i.id));
      if (at === undefined) return null;
      ask.words = `Is the gap in ${named(s.w.islands[at])}'s reef deep enough for a ship? Sound it.`;
      ask.coins = 25 + Math.floor(trip(s, place, at) / 2);
      ask.steps.push(S('sounded', 'gap', at, 1), S('reached', null, place, 1));
      break;
    }
    case 'weather': {
      ask.words = 'No one is a sailor until they have ridden out a storm at sea.';
      ask.coins = 30;
      ask.standing = 2;
      ask.steps.push(S('weathered', 'storm', null, 1), S('reached', null, place, 1));
      break;
    }
    case 'tell': {
      const at = elsewhere(i => i.views.length > 0);
      if (at === undefined) return null;
      const v = Math.min(s.w.islands[at].views.length - 1, Math.floor(U(2) * s.w.islands[at].views.length));
      ask.words = `A painter here wants to hear of ${s.w.islands[at].views[v].n}, on ${named(s.w.islands[at])}.`;
      ask.coins = 30 + trip(s, place, at);
      ask.standing = 2;
      ask.steps.push(S('seen', `${at}:${v}`, at, 1), S('reached', null, place, 1));
      break;
    }
  }
  return ask;
}

export function board(s, place = s.at) {
  const isl = s.w.islands[place];
  if (!isl.settled) return [];
  const day = dayOf(s.t);
  const out = [];
  const count = Rules.slots + (isl.city ? 2 : 0) + (place === s.w.home && built(s, 'market') ? 2 : 0);
  for (let slot = 0; slot < (Extras.closed ? E.slots(s, place, count) : count); slot++) {
    let a = null;
    for (let tries = 0; tries < 4 && !a; tries++) a = makeAsk(s, place, day, slot, tries);
    if (a && Extras.closed && E.barters(s, place)) { a.barter = true; a.words += ' (paid in goods)'; }
    if (a && !s.taken.has(a.id)) out.push(a);
  }
  if (Extras.outward && s.boat === 'ship') {
    const far = makeFar(s, place, day);
    if (far && !s.taken.has(far.id)) out.push(far);
    if (place === s.w.home) { const song = songAsk(s); if (song) out.push(song); }
  }
  if (Extras.closed && place === s.w.home && s.boat === 'ship') { const m = marketAsk(s, day); if (m && !s.taken.has(m.id)) out.push(m); }
  return out;
}

export function wayThrough(w, from, to, leg = Boats.canoe.leg) {
  const key = `${from}|${to}|${leg}`;
  w.ways ??= new Map();
  if (w.ways.has(key)) return w.ways.get(key);
  const gap = (a, b) => Math.max(200, metres(w, w.islands[a], w.islands[b]) - w.islands[a].shore - w.islands[b].shore);
  const dist = new Map([[from, 0]]), prev = new Map(), done = new Set(), open = [[0, from]];
  while (open.length) {
    let k = 0;
    for (let i = 1; i < open.length; i++) if (open[i][0] < open[k][0]) k = i;
    const [d, at] = open.splice(k, 1)[0];
    if (done.has(at)) continue;
    done.add(at);
    if (at === to) break;
    for (const n of w.islands[at].near) {
      const g = gap(at, n);
      if (g > leg || done.has(n)) continue;
      if (d + g + 300 < (dist.get(n) ?? Infinity)) { dist.set(n, d + g + 300); prev.set(n, at); open.push([d + g + 300, n]); }
    }
  }
  let path = null;
  if (dist.has(to)) { path = [to]; while (path[0] !== from) path.unshift(prev.get(path[0])); }
  w.ways.set(key, path);
  return path;
}

export const Market = { most: 10, share: 0.25, reach: 40000, barterTold: 80000 };

function marketAsk(s, day) {
  const home = s.w.islands[s.w.home];
  const goods = Object.keys(E.place(s, home.id).stock).map(g => [g, Math.min(Market.most, E.surplus(s, home.id, g))]).filter(x => x[1] > 0);
  if (!goods.length) return null;
  let best = null;
  for (const isl of s.w.islands) {
    if (!isl.settled || isl.id === home.id || metres(s.w, home, isl) > Market.reach || E.barters(s, isl.id)) continue;
    let worth = 0;
    for (const [g, n] of goods) worth += E.price(s, isl.id, g) * n;
    worth = Math.min(worth, E.place(s, isl.id).chest);
    if (!best || worth > best.worth) best = { to: isl.id, worth };
  }
  if (!best) return null;
  return {
    id: `market:${day}`, kind: 'market', giver: home.id, coins: Math.floor(best.worth * Market.share), standing: 1, until: null, goods, to: best.to, tells: wayThrough(s.w, home.id, best.to, 60000) ?? undefined,
    words: `Take the village's ${goods.map(([g, n]) => `${n} ${g}`).join(', ')} to market on ${named(s.w.islands[best.to])} and sell it for us; a quarter of what it fetches is yours.`,
    steps: [{ kind: 'got', what: 'consignment', where: home.id, need: 1, have: 0 }, { kind: 'gave', what: 'consignment', where: best.to, need: 1, have: 0 }],
  };
}

function sellMarket(s, a) {
  const home = E.place(s, s.w.home), city = E.place(s, a.to);
  let fetched = 0;
  for (const [g, n] of a.goods) for (let k = 0; k < n; k++) {
    const pr = E.price(s, a.to, g);
    if (city.chest < pr) break;
    city.chest -= pr; fetched += pr; city.stock[g] = (city.stock[g] ?? 0) + 1;
  }
  const mine = Math.floor(fetched * Market.share);
  home.chest += fetched - mine;
  s.stats.marketFor = (s.stats.marketFor ?? 0) + fetched - mine;
  return mine;
}

function makeFar(s, place, day) {
  const isl = s.w.islands[place];
  const [lo, hi] = Trade.farAsk;
  const list = s.w.islands.filter(o => o.settled && o.id !== place && metres(s.w, isl, o) >= lo && metres(s.w, isl, o) <= hi);
  if (!list.length) return null;
  const to = list[Math.floor(unit(s.seed, place, day, 77) * list.length)];
  const way = wayThrough(s.w, place, to.id);
  if (!way) return null;
  let sailed = 0;
  for (let k = 1; k < way.length; k++) sailed += Math.max(200, metres(s.w, s.w.islands[way[k - 1]], s.w.islands[way[k]]) - s.w.islands[way[k - 1]].shore - s.w.islands[way[k]].shore);
  const g = isl.goods[0] ?? 'parcel';
  const coins = Pace.pay === 'time' ? Math.floor(sailed / Boats.canoe.speed / 60 * Pace.payPerMinute * Trade.farPay) + 40 : Math.floor(sailed / 1000 * Rules.coinsPerKm * Trade.farPay) + 40;
  return {
    id: `far:${place}:${day}`, kind: 'far', giver: place, coins, standing: 2, until: null, tells: way,
    words: `A trader's cargo of ${g} for the village on ${named(to)}, ${(metres(s.w, isl, to) / 1000).toFixed(0)} km off, beyond the horizon. They tell you the way: by ${way.slice(1, -1).map(i => named(s.w.islands[i])).join(', ') || 'open water'}.`,
    steps: [{ kind: 'got', what: 'parcel', where: place, need: 1, have: 0 }, { kind: 'gave', what: 'parcel', where: to.id, need: 1, have: 0 }],
  };
}

const Compass = ['north', 'north-north-east', 'north-east', 'east-north-east', 'east', 'east-south-east', 'south-east', 'south-south-east', 'south', 'south-south-west', 'south-west', 'west-south-west', 'west', 'west-north-west', 'north-west', 'north-north-west'];

export function bearing(w, a, b) {
  const [dx, dz] = offset(w, a.x, a.z, b.x, b.z);
  return Compass[Math.round(((Math.atan2(dx, dz) * 180 / Math.PI + 360) % 360) / 22.5) % 16];
}

export const Song = { landmark: 60, hop: [8000, 30000], length: 4, startKm: 25 };

export function landmarksFrom(w, a) {
  w.marks ??= new Map();
  if (w.marks.has(a.id)) return w.marks.get(a.id);
  const out = [];
  for (const b of w.islands) {
    if (b === a || b.peak < Song.landmark) continue;
    const d = metres(w, a, b);
    if (d < Song.hop[0] || d > Song.hop[1] || !seesFrom({ w }, a.x, a.z, a.peak + 1.6, b)) continue;
    out.push({ to: b.id, km: +(d / 1000).toFixed(1) });
  }
  w.marks.set(a.id, out);
  return out;
}

export function songs(w, length = Song.length, startKm = Song.startKm) {
  const home = w.islands[w.home];
  const out = [];
  const walk = chain => {
    if (out.length >= 4000) return;
    if (chain.length === length + 1) { out.push([...chain]); return; }
    for (const f of landmarksFrom(w, w.islands[chain[chain.length - 1]])) if (!chain.includes(f.to)) { chain.push(f.to); walk(chain); chain.pop(); }
  };
  for (const isl of w.islands) if (isl.id !== w.home && isl.peak >= Song.landmark && metres(w, home, isl) < startKm * 1000) walk([isl.id]);
  const span = c => metres(w, home, w.islands[c[c.length - 1]]);
  return out.sort((x, y) => span(y) - span(x) || x.join().localeCompare(y.join())).slice(0, 40);
}

export function verses(w, chain) {
  const home = w.islands[w.home];
  const first = w.islands[chain[0]];
  const peak = i => i.key < 0 ? named(i) : `the ${i.name.toLowerCase()} peak`;
  return [`Sail ${bearing(w, home, first)} from home to ${peak(first)}, ${(metres(w, home, first) / 1000).toFixed(0)} km off.`,
    ...chain.slice(1).map((to, k) => {
      const from = w.islands[chain[k]], b = w.islands[to];
      return `From its top, ${peak(b)} stands ${bearing(w, from, b)}, ${(metres(w, from, b) / 1000).toFixed(0)} km: sail to it.`;
    })];
}

function songAsk(s) {
  const all = s.w.songs ??= songs(s.w);
  if (!all.length) return null;
  const n = s.songsDone ?? 0;
  if (n >= 3) return null;
  const chain = all[Math.floor(unit(s.seed, 91, n) * all.length)];
  const id = `song:${n}`;
  if (s.taken.has(id)) return null;
  const first = wayThrough(s.w, s.w.home, chain[0]) ?? [s.w.home, chain[0]];
  const ways = [first];
  for (let k = 1; k < chain.length; k++) ways.push(wayThrough(s.w, chain[k - 1], chain[k], Boats.ship.leg === Infinity ? 60000 : Boats.ship.leg) ?? [chain[k - 1], chain[k]]);
  let sailed = 0;
  const path = ways.flat();
  for (let k = 1; k < path.length; k++) sailed += metres(s.w, s.w.islands[path[k - 1]], s.w.islands[path[k]]);
  sailed += metres(s.w, s.w.islands[chain[chain.length - 1]], s.w.islands[s.w.home]);
  return {
    id, kind: 'song', giver: s.w.home, coins: Math.floor(sailed / Boats.ship.speed / 60 * Math.max(Pace.payPerMinute, 1) * Trade.songPay) + Trade.songBonus, standing: 3, until: null, tells: ways.flat(), song: chain,
    words: `The old song of the voyagers: ${verses(s.w, chain).join(' ')}`,
    steps: [...chain.map(i => ({ kind: 'reached', what: null, where: i, need: 1, have: 0 })), { kind: 'reached', what: null, where: s.w.home, need: 1, have: 0 }],
  };
}

function step(a) { return a.steps.find(x => x.have < x.need); }

export function takeAsk(s, a) {
  if (s.jobs.length >= Rules.mostJobs) return 'You have as many asks as you can keep in mind.';
  if (a.steps[0].kind === 'got' && room(s, a.steps[0].what) < 1) return `${Boats[s.boat].name} has no room for a ${a.steps[0].what}.`;
  s.taken.add(a.id);
  a.taken = s.t;
  if (a.tells) for (const i of a.tells) s.sighted.add(i);
  if (a.kind === 'market') { const home = E.place(s, s.w.home); for (const [g, n] of a.goods) home.stock[g] = Math.max(0, (home.stock[g] ?? 0) - n); }
  if (a.kind === 'song') s.songsDone = (s.songsDone ?? 0) + 1;
  if (a.race) a.until = s.t + a.race;
  s.jobs.push(a);
  note(s, `You take the ask: "${a.words}" (${money(a.coins)})`);
  advance(s);
  return null;
}

export function advance(s, event = {}) {
  let changed = true;
  while (changed) {
    changed = false;
    for (const a of [...s.jobs]) {
      if (a.until !== null && s.t > a.until) {
        s.jobs = s.jobs.filter(x => x !== a);
        s.standing[a.giver] = (s.standing[a.giver] ?? 0) - 1;
        s.stats.failed.push({ kind: a.kind, coins: a.coins });
        note(s, `Too late: "${a.words}"`);
        changed = true;
        continue;
      }
      const st = step(a);
      if (!st) continue;
      let done = false;
      switch (st.kind) {
        case 'got': if (s.at === st.where && put(s, st.what, 1) === 1) done = true; break;
        case 'gave': if (s.at === st.where && have(s, st.what) >= st.need) { take(s, st.what, st.need); done = true; } break;
        case 'sighted': done = s.sighted.has(st.where); break;
        case 'reached': done = s.at === st.where; break;
        case 'charted': done = s.charted.has(st.where); break;
        case 'raised': done = event.raised === st.where && s.at === st.where && put(s, st.what, 1) === 1; break;
        case 'hunted': done = event.hunted === st.where && s.at === st.where; break;
        case 'sounded': done = event.sounded === st.where && s.at === st.where; break;
        case 'weathered': done = !!event.weathered; break;
        case 'seen': done = s.seen.has(st.what); break;
      }
      if (done) {
        st.have = st.need;
        changed = true;
        if (!step(a)) {
          s.jobs = s.jobs.filter(x => x !== a);
          const paid = a.kind === 'market' ? sellMarket(s, a) : Extras.closed ? E.pay(s, a.giver, a.coins) : a.coins;
          if (Extras.closed) { s.gained = (s.gained ?? 0) + paid; s.stats.unpaid = (s.stats.unpaid ?? 0) + a.coins - paid; }
          s.coins += paid;
          s.standing[a.giver] = (s.standing[a.giver] ?? 0) + a.standing;
          s.stats.asks.push({ kind: a.kind, barter: !!a.barter, coins: a.coins, hours: s.t - a.taken, day: dayOf(s.t) });
          note(s, `Done: "${a.words}" You are paid ${money(a.coins)}.`);
        }
      }
    }
  }
}

export function legOf(s, to) {
  const a = s.w.islands[s.at], b = s.w.islands[to];
  const boat = Boats[s.boat];
  const gap = Math.max(200, metres(s.w, a, b) - a.shore - b.shore);
  const wx = weather(s, dayOf(s.t));
  const speed = boat.speed * windFactor(wx.wind) * (s.damaged ? 0.6 : 1) * (s.weak ? 0.75 : 1) * (s.boat === 'canoe' && built(s, 'loft') ? 1.1 : 1);
  let minutes = gap / speed / 60;
  if (s.boat === 'ship') for (const isl of [a, b]) if (isl.ship && !isl.ship.quay && !isl.ship.close && !(isl.id === s.w.home && built(s, 'quay'))) minutes += isl.ship.row / Rules.rowMetresASecond / 60 * 2;
  const why = [];
  if (gap > boat.leg) why.push(`${boat.name} can't make ${(gap / 1000).toFixed(1)} km of open water (at most ${(boat.leg / 1000).toFixed(0)} km)`);
  const [dx, dz] = offset(s.w, a.x, a.z, b.x, b.z);
  let meets = null;
  const n = Math.max(2, Math.ceil(minutes));
  for (let k = 0; k <= n && !meets; k++) {
    const f = k / n;
    const st = stormAt(s, a.x + dx * f, a.z + dz * f, s.t + minutes * f);
    if (st && st.overhead) meets = { at: f, st };
  }
  const played = meets ? minutes : minutes / Pace.peg;
  return { gap, minutes: played, sailed: minutes, why, meets };
}

export function signsAlong(s, to) {
  const a = s.w.islands[s.at], b = s.w.islands[to];
  const [dx, dz] = offset(s.w, a.x, a.z, b.x, b.z);
  const n = Math.max(2, Math.ceil(Math.hypot(dx, dz) / 2000));
  for (let k = 0; k <= n; k++) {
    const st = stormAt(s, a.x + dx * k / n, a.z + dz * k / n, s.t);
    if (st) return st;
  }
  return null;
}

export function signsHere(s) {
  const isl = s.w.islands[s.at];
  const out = [];
  for (let b = 0; b < 8; b++) {
    const ang = b * Math.PI / 4;
    for (const d of [0, 8000, 16000]) {
      const st = stormAt(s, isl.x + Math.sin(ang) * d, isl.z + Math.cos(ang) * d, s.t);
      if (st) { out.push({ bearing: ['north', 'north-east', 'east', 'south-east', 'south', 'south-west', 'west', 'north-west'][b], km: d / 1000, ...st }); break; }
    }
  }
  return out;
}

export function sail(s, to) {
  const leg = legOf(s, to);
  if (leg.why.length) return leg.why.join('; ');
  const from = s.w.islands[s.at], dest = s.w.islands[to];
  if (Extras.outward && from.id === s.w.home && s.coins > Trade.float) { s.chest += s.coins - Trade.float; s.coins = Trade.float; }
  if (Extras.outward && !Extras.closed) meetTraders(s, from, dest, leg);
  if (leg.meets && s.boat === 'raft') {
    spend(s, 'sailing', leg.minutes * leg.meets.at + Rules.stormLasts);
    const lost = Math.floor(s.coins / 2);
    s.coins -= lost;
    s.stats.lostCoins = (s.stats.lostCoins ?? 0) + lost;
    s.hold = [];
    s.damaged = true;
    s.stats.swamped++;
    const shore = leg.meets.at < 0.5 ? from.id : to;
    s.at = shore;
    s.visited.add(shore);
    note(s, `The storm catches ${Boats[s.boat].name} in open water. She is swamped; the hold is lost and ${money(lost)} with it. You wash up on ${named(s.w.islands[shore])}, the raft broken up.`);
    advance(s);
    return null;
  }
  if (leg.meets && s.boat === 'canoe') {
    const lost = s.hold.filter(h => !['parcel', 'passenger'].includes(h.good)).length;
    s.hold = s.hold.filter(h => ['parcel', 'passenger'].includes(h.good));
    s.stats.swamped++;
    if (lost) note(s, 'The storm catches the canoe; you bail and hold on, but the cargo goes over the side.');
  }
  spend(s, 'sailing', leg.minutes + (leg.meets ? Rules.stormLasts : 0));
  if (Extras.provisions) {
    const need = needsFor(s, leg.sailed);
    const drank = take(s, 'fresh water', need.water), ate = eat(s, need.food);
    if (drank < need.water || ate < need.food) {
      if (!s.weak) note(s, `The ${drank < need.water ? 'water' : 'food'} ran out on the crossing; the crew is weak until fed and watered ashore.`);
      s.weak = true;
      s.stats.short = (s.stats.short ?? 0) + 1;
    }
  }
  const found = lookAlong(s, from, dest);
  s.at = to;
  if (Extras.outward && to === s.w.home && s.chest) { s.coins += s.chest; s.chest = 0; }
  const first = !s.visited.has(to);
  s.visited.add(to);
  s.sighted.add(to);
  const more = look(s, dest, Rules.deckEye);
  note(s, `You sail ${(leg.gap / 1000).toFixed(1)} km to ${named(dest)} in ${played(leg.minutes)}${first ? ', the first time anyone of the village has landed there' : ''}${leg.meets ? ', riding out a storm on the way' : ''}.${found + more ? ` ${found + more} new island${found + more > 1 ? 's' : ''} on the horizon.` : ''}`);
  if (Extras.provisions && s.weak && (dest.water || dest.settled)) {
    if (dest.settled && s.coins >= crewOf(s) && !(Extras.closed && E.barters(s, dest.id))) { s.coins -= crewOf(s); if (Extras.closed) { E.received(s, to, crewOf(s)); s.bought = (s.bought ?? 0) + crewOf(s); } s.weak = false; note(s, `You eat and drink in the village (${money(crewOf(s))}); the crew is strong again.`); }
    else if (dest.water && eat(s, crewOf(s)) >= 1) { s.weak = false; note(s, 'You drink at the stream and eat from the hold; the crew is strong again.'); }
  }
  if (Extras.hunters && dangers(dest).length) note(s, `Signs here: ${dangers(dest).map(h => h.tell).join('; ')}.`);
  advance(s, { weathered: !!leg.meets && s.boat !== 'raft' });
  return null;
}

export function lanes(w) {
  if (w.lanes) return w.lanes;
  const seen = new Set();
  w.lanes = [];
  for (const a of w.cities) {
    const others = w.cities.filter(b => b !== a).sort((p, q) => metres(w, w.islands[a], w.islands[p]) - metres(w, w.islands[a], w.islands[q]));
    for (const b of others.slice(0, 2)) { const k = [a, b].sort((x, y) => x - y).join('-'); if (!seen.has(k)) { seen.add(k); w.lanes.push([a, b]); } }
  }
  return w.lanes;
}

export function tradersAt(s, t) {
  const out = [];
  const every = Trade.traderEvery * Rules.dayMinutes;
  for (const [a, b] of lanes(s.w)) {
    const A = s.w.islands[a], B = s.w.islands[b];
    const [dx, dz] = offset(s.w, A.x, A.z, B.x, B.z);
    const length = Math.hypot(dx, dz);
    const minutes = length / Boats.ship.speed / 60;
    for (const [sx, sz, dir] of [[A.x, A.z, 1], [B.x, B.z, -1]]) {
      const phase = unit(s.seed, a, b, dir) * every;
      for (let k = Math.floor((t - phase - minutes) / every); k <= Math.floor((t - phase) / every); k++) {
        const f = (t - phase - k * every) / minutes;
        if (f < 0 || f > 1) continue;
        out.push({ lane: `${a}-${b}`, x: sx + dx * dir * f, z: sz + dz * dir * f });
      }
    }
  }
  return out;
}

function meetTraders(s, from, dest, leg) {
  const [dx, dz] = offset(s.w, from.x, from.z, dest.x, dest.z);
  const n = Math.max(2, Math.ceil(leg.sailed / 2));
  for (let k = 0; k <= n; k++) {
    const f = k / n, t = s.t + leg.sailed * f, x = from.x + dx * f, z = from.z + dz * f;
    const near = tradersAt(s, t).find(tr => Math.hypot(...offset(s.w, x, z, tr.x, tr.z)) < Trade.traderMeetKm * 1000);
    if (!near) continue;
    s.stats.traders = (s.stats.traders ?? 0) + 1;
    let coins = 0;
    for (const h of [...s.hold]) {
      if (Unsold.has(h.good) || ['timber', 'resin', 'flax', 'sail'].includes(h.good) || s.jobs.some(a => a.steps.some(st => st.what === h.good && st.have < st.need))) continue;
      coins += Math.floor(good(h.good, h.fish).value * Trade.traderPays) * h.n;
      h.n = 0;
    }
    s.hold = s.hold.filter(h => h.n > 0);
    s.coins += coins;
    s.stats.traderCoins = (s.stats.traderCoins ?? 0) + coins;
    note(s, `A trader's ship on the ${near.lane} lane comes alongside${coins ? ` and buys your cargo for ${money(coins)}` : ''}.`);
    return;
  }
}

export const Minutes = { gather: 3, fish: 4, dive: 6, hunt: 10, sound: 4, water: 2, trade: 1, mend: 10, wait: 5 };
export function climbMinutes(isl) { return 2 + isl.peak * 6 * 2 / Rules.walk / 60 * (1 + isl.canopy / 25); }
export function chartMinutes(s, isl) { return 2 * Math.PI * isl.shore / Boats[s.boat].speed / 60 * 1.2 + 1; }
export function viewMinutes(v, isl) { return ({ Trail: 6, Track: 10, Wild: 16 }[v.way] ?? 10) * (1 + isl.canopy / 40); }

export function options(s) {
  const isl = s.w.islands[s.at];
  const h = hour(s.t);
  const day = h >= Rules.dawn && h < Rules.dusk;
  const o = [];
  if (s.building && s.t >= s.building.ready && s.at === s.building.at) o.push({ id: 'launch', label: `Take ${Boats[s.building.boat].name} out`, minutes: 0 });
  for (const a of board(s)) o.push({ id: 'ask', ask: a, label: `Take: "${a.words}" (${money(a.coins)})`, minutes: 0 });
  if (day && !s.climbed.has(isl.id)) o.push({ id: 'climb', label: `Climb to the summit (${isl.peak.toFixed(0)} m)`, minutes: climbMinutes(isl) });
  if (!s.charted.has(isl.id)) o.push({ id: 'chart', label: 'Sail round and chart its shore', minutes: chartMinutes(s, isl) });
  if (day) isl.views.forEach((v, k) => { if (!s.seen.has(`${isl.id}:${k}`)) o.push({ id: 'view', view: k, label: `Go and see ${v.n} (${v.way.toLowerCase()})`, minutes: viewMinutes(v, isl) }); });
  for (const g of isl.goods) if (room(s, g) > 0) o.push({ id: 'gather', good: g, label: `Gather ${g}`, minutes: Minutes.gather });
  for (const f of isl.fish) if (room(s, f, true) > 0) o.push({ id: 'fish', good: f, label: `Fish for ${f}`, minutes: Minutes.fish });
  if (Boats[s.boat].dives && isl.wrecks.length) o.push({ id: 'dive', label: `Dive on the ${isl.wrecks[0]}`, minutes: Minutes.dive });
  if (day && isl.hunts.length) o.push({ id: 'hunt', label: `Track the ${isl.hunts[0]}`, minutes: Minutes.hunt });
  if (s.boat !== 'raft' && isl.landings > 0 && s.charted.has(isl.id)) o.push({ id: 'sound', label: 'Sound the gap in its reef', minutes: Minutes.sound });
  if (room(s, 'fresh water') > 0) o.push({ id: 'water', label: 'Fill water jars', minutes: Minutes.water });
  const barter = Extras.closed && isl.settled && E.barters(s, isl.id);
  if (isl.settled && Extras.closed && !barter) for (const g of [...isl.goods, ...isl.fish]) if (E.surplus(s, isl.id, g) > 0 && room(s, g, isl.fish.includes(g)) > 0) o.push({ id: 'buygood', good: g, label: `Buy ${g} (${money(price(s, g))} each, ${E.surplus(s, isl.id, g)} to spare)`, minutes: Minutes.trade, off: s.coins < price(s, g) });
  if (isl.settled) {
    for (const g of new Set(s.hold.map(x => x.good))) if (price(s, g) > 0 && have(s, g) > 0) o.push({ id: 'sell', good: g, label: `Sell ${have(s, g)} ${g} (${money(price(s, g))} each)`, minutes: Minutes.trade });
    if (s.damaged && s.coins >= Costs.mend) o.push({ id: 'mend', label: `Mend the hull (${money(Costs.mend)})`, minutes: Minutes.mend });
    if (Extras.hunters) {
      o.push({ id: 'buy', good: 'torch', price: 3, label: `Buy a torch (${money(3)})`, minutes: Minutes.trade, off: barter || s.coins < 3 || room(s, 'torch') < 1 });
      o.push({ id: 'buy', good: 'spear', price: 15, label: `Buy a spear (${money(15)})`, minutes: Minutes.trade, off: barter || s.coins < 15 || room(s, 'spear') < 1 });
    }
    if (Extras.provisions) o.push({ id: 'buy', good: 'ration', price: 2, count: 4, label: `Buy 4 days' rations of dried food (${money(8)})`, minutes: Minutes.trade, off: barter || s.coins < 8 || room(s, 'ration') < 4 });
  }
  for (const h of threat(s)) {
    let wait = 1;
    while (wait < Rules.dayMinutes && awake(h, s.t + wait)) wait++;
    o.push({ id: 'rest', minutes: wait, label: `Wait in the boat until the ${h.n} sleeps (signs: ${h.tell})` });
  }
  if (isl.id === s.w.home) {
    for (const g of ['timber', 'resin', 'flax', 'sail', 'salt']) if (have(s, g) > 0) o.push({ id: 'store', good: g, label: `Leave ${have(s, g)} ${g} in the village's store`, minutes: Minutes.trade });
    const flax = built(s, 'loft') ? 4 : Costs.sailFlax;
    if (s.store.flax >= flax) o.push({ id: 'weave', label: `Have a sail woven from ${flax} flax`, minutes: 0 });
    if (Extras.projects) for (const p of Projects) if (s.projects[p.id] === undefined) {
      const lacks = Object.entries(p.goods).filter(([g, n]) => (s.store[g] ?? 0) < n);
      o.push({ id: 'project', project: p.id, label: `Have the village build ${p.name} (${money(p.coins)}${Object.entries(p.goods).map(([g, n]) => `, ${n} ${g}`).join('')}): ${p.does}`, minutes: 0, off: s.coins < p.coins || lacks.length > 0 });
    }
    if (built(s, 'smokehouse') && s.hold.some(h => h.fish)) o.push({ id: 'salt', label: 'Salt the fish in the smokehouse', minutes: Minutes.trade });
    const c = Costs.canoe;
    if (s.boat === 'raft' && !s.building && s.store.timber >= c.timber && s.store.resin >= c.resin && s.coins >= c.coins) o.push({ id: 'canoe', label: `Have the village build a canoe (${c.timber} timber, ${c.resin} resin, ${money(c.coins)})`, minutes: 0 });
  }
  if (Pace.shipAt === 'home' && isl.id === s.w.home && s.boat !== 'ship' && !s.building) {
    const c = Costs.ship;
    o.push({ id: 'ship', label: `Have the village's shipwrights build the ship (${money(c.coins)}, and ${c.timber} timber, ${c.resin} resin, ${c.sail} sails in the store)`, minutes: 0, off: !(s.coins >= c.coins && s.store.timber >= c.timber && s.store.resin >= c.resin && s.store.sail >= c.sail) });
  }
  if (isl.city) {
    const c = Costs.ship;
    o.push({ id: 'buysail', label: `Buy a sail at the city's loft (${money(Costs.citySail)})`, minutes: Minutes.trade, off: s.coins < Costs.citySail || room(s, 'sail') < 1 });
    if (Pace.shipAt === 'city' && s.boat !== 'ship' && !s.building) o.push({ id: 'ship', label: `Commission the ship (${money(c.coins)}, standing ${c.standing} here, and ${c.timber} timber, ${c.resin} resin, ${c.sail} sails in the village's store)`, minutes: 0, off: !(s.coins >= c.coins && (s.standing[isl.id] ?? 0) >= c.standing && s.store.timber >= c.timber && s.store.resin >= c.resin && s.store.sail >= c.sail) });
  }
  o.push({ id: 'rest', label: day ? `Wait ${Minutes.wait} minutes` : 'Sleep until dawn', minutes: day ? Minutes.wait : untilDawn(s.t) || Minutes.wait });
  for (const id of [...s.sighted].filter(i => i !== s.at)) {
    const leg = legOf(s, id);
    if (leg.gap < 30000) o.push({ id: 'sail', to: id, label: `Sail to ${named(s.w.islands[id])} (${(leg.gap / 1000).toFixed(1)} km, ${played(leg.minutes)})`, minutes: leg.minutes, off: leg.why.length > 0, why: leg.why.join('; ') });
  }
  return o;
}

const Unsold = new Set(['fresh water', 'ration', 'torch', 'spear', 'parcel', 'passenger', 'consignment']);

export function price(s, g) {
  if (Unsold.has(g)) return 0;
  if (Extras.closed) return s.w.islands[s.at].settled ? E.price(s, s.at, g) : 0;
  const isl = s.w.islands[s.at];
  const local = isl.goods.includes(g) || isl.fish.includes(g);
  const far = Extras.outward ? Math.min(Trade.farMost, 1 + sourceKm(s.w, isl, g) / Trade.farKm) : 1;
  return Math.max(good(g).value > 0 ? 1 : 0, Math.floor(good(g, isl.fish.includes(g)).value * (local ? 0.6 : 1) * (1 - Rules.margin) * (isl.id === s.w.home && built(s, 'market') ? 1.2 : 1) * far * glut(s, isl.id, g)));
}

export const Trade = { farKm: 25, farMost: 2.5, glutEach: 0.06, glutLeast: 0.3, glutHalfDays: 2, float: 40, traderEvery: 2, traderMeetKm: 2.5, traderPays: 0.9, farAsk: [15000, 60000], farPay: 4, songPay: 4, songBonus: 150 };

export function sourceKm(w, isl, g) {
  const key = `${isl.id}|${g}`;
  w.sources ??= new Map();
  if (w.sources.has(key)) return w.sources.get(key);
  let best = Infinity;
  for (const o of w.islands) if (o.goods.includes(g) || o.fish.includes(g)) best = Math.min(best, metres(w, isl, o));
  const k = Number.isFinite(best) ? best / 1000 : 60;
  w.sources.set(key, k);
  return k;
}

function glutCount(s, at, g) {
  const r = s.sold?.[`${at}|${g}`];
  return r ? r.n * Math.pow(0.5, (s.t - r.t) / (Trade.glutHalfDays * Rules.dayMinutes)) : 0;
}

export function glut(s, at, g) { return Extras.outward ? Math.max(Trade.glutLeast, 1 - Trade.glutEach * glutCount(s, at, g)) : 1; }

function sold(s, at, g, n) { s.sold[`${at}|${g}`] = { n: glutCount(s, at, g) + n, t: s.t }; }

export function sellAll(s, g) {
  if (Extras.closed) {
    const r = E.sell(s, g);
    s.gained = (s.gained ?? 0) + r.coins;
    (s.stats.sales ??= {})[g] = (s.stats.sales[g] ?? 0) + r.coins;
    return r;
  }
  const n = have(s, g);
  let coins = 0;
  for (let k = 0; k < n; k++) { coins += price(s, g); if (Extras.outward) sold(s, s.at, g, 1); }
  take(s, g, n);
  s.coins += coins;
  (s.stats.sales ??= {})[g] = ((s.stats.sales ??= {})[g] ?? 0) + coins;
  return { n, coins };
}

export function act(s, o) {
  const isl = s.w.islands[s.at];
  const before = s.t;
  const purse0 = s.coins + (s.chest ?? 0), gained0 = s.gained ?? 0, bought0 = s.bought ?? 0, lost0 = s.stats.lostCoins ?? 0;
  let why = null;
  switch (o.id) {
    case 'ask': why = takeAsk(s, o.ask); break;
    case 'sail': why = sail(s, o.to); break;
    case 'climb': {
      if (!meet(s)) break;
      spend(s, 'climbing', climbMinutes(isl));
      s.climbed.add(isl.id);
      const found = look(s, null, isl.peak + 1.6, isl.x, isl.z);
      const far = (isl.far || []).map(f => { s.sighted.add(f.to); return `${f.n} on ${named(s.w.islands[f.to])}, ${f.km} km off`; });
      note(s, `From the summit ${found} new island${found === 1 ? '' : 's'}.${far.length ? ' Far off: ' + far.join('; ') + '.' : ''}`);
      advance(s);
      break;
    }
    case 'chart': spend(s, 'charting', chartMinutes(s, isl)); s.charted.add(isl.id); note(s, `You chart ${named(isl)}'s shore.`); advance(s); break;
    case 'view': {
      if (!meet(s)) break;
      spend(s, 'views', viewMinutes(isl.views[o.view], isl));
      const v = isl.views[o.view];
      s.seen.add(`${isl.id}:${o.view}`);
      note(s, `You see ${v.n}${v.shows !== 'Always' ? ` (it shows ${v.shows.toLowerCase()})` : ''}.`);
      advance(s);
      break;
    }
    case 'gather': {
      if (!meet(s)) break;
      spend(s, 'gathering', Minutes.gather);
      const n = put(s, o.good, Math.max(1, Math.round(Math.min(6, 16 / Math.max(good(o.good).value, 1)))));
      note(s, `You gather ${n} ${o.good}.`);
      advance(s);
      break;
    }
    case 'fish': {
      spend(s, 'fishing', Minutes.fish);
      const n = put(s, o.good, 2 + Math.floor(unit(s.seed, isl.id, Math.floor(s.t * 4), 3) * 3), true);
      note(s, `You catch ${n} ${o.good}.`);
      advance(s);
      break;
    }
    case 'dive': spend(s, 'diving', Minutes.dive); note(s, `You dive on the ${isl.wrecks[0]}.`); advance(s, { raised: isl.id }); break;
    case 'hunt': if (!meet(s)) break; spend(s, 'hunting', Minutes.hunt); note(s, `You track the ${isl.hunts[0]} to its lair and drive it off with fire.`); advance(s, { hunted: isl.id }); break;
    case 'sound': spend(s, 'sounding', Minutes.sound); note(s, 'You sound the gap with a lead line.'); advance(s, { sounded: isl.id }); break;
    case 'water': spend(s, 'gathering', Minutes.water); note(s, `You fill ${put(s, 'fresh water', 10)} jars.`); advance(s); break;
    case 'sell': {
      const { n, coins } = sellAll(s, o.good);
      spend(s, 'trading', Minutes.trade);
      note(s, `You sell ${n} ${o.good} for ${money(coins)}.`);
      break;
    }
    case 'store': { const n = take(s, o.good, have(s, o.good)); s.store[o.good] += n; spend(s, 'trading', Minutes.trade); note(s, `You leave ${n} ${o.good} in the store.`); break; }
    case 'weave': s.store.flax -= built(s, 'loft') ? 4 : Costs.sailFlax; s.store.sail++; note(s, 'The village weaves a sail.'); break;
    case 'buy': { const n = o.count ?? 1; s.coins -= o.price * n; put(s, o.good, n); spend(s, 'trading', Minutes.trade); note(s, `You buy ${n === 1 ? 'a' : n} ${o.good}${n === 1 ? '' : 's'}.`); break; }
    case 'project': {
      const p = Projects.find(x => x.id === o.project);
      s.coins -= p.coins;
      for (const [g, n] of Object.entries(p.goods)) s.store[g] -= n;
      s.projects[p.id] = s.t + p.minutes;
      note(s, `The village starts on ${p.name}. It will be done in ${played(p.minutes)} of play, while you sail.`);
      break;
    }
    case 'salt': { let n = 0; for (const h of s.hold) if (h.fish) { n += h.n; h.good = 'salted fish'; h.fish = false; } spend(s, 'trading', Minutes.trade); note(s, `You salt ${n} fish; they will keep.`); break; }
    case 'mend': s.coins -= Costs.mend; s.damaged = false; spend(s, 'mending', Minutes.mend); note(s, 'The hull is mended.'); break;
    case 'buysail': s.coins -= Costs.citySail; put(s, 'sail', 1); note(s, 'You buy a sail.'); break;
    case 'canoe': {
      const c = Costs.canoe;
      s.store.timber -= c.timber; s.store.resin -= c.resin; s.coins -= c.coins;
      s.building = { boat: 'canoe', at: isl.id, ready: s.t + untilDawn(s.t) + (untilDawn(s.t) < 2 ? Rules.dayMinutes : 0) };
      note(s, 'The village starts on a canoe. She will be ready at dawn.');
      break;
    }
    case 'ship': {
      const c = Costs.ship;
      s.store.timber -= c.timber; s.store.resin -= c.resin; s.store.sail -= c.sail; s.coins -= c.coins;
      s.building = { boat: 'ship', at: isl.id, ready: s.t + 3 * Rules.dayMinutes };
      note(s, `The shipwrights of the city lay her keel. She will be ready in three days.`);
      break;
    }
    case 'launch': {
      s.boat = s.building.boat;
      s.damaged = false;
      s.stats[s.boat] = s.t;
      if (Extras.closed && s.boat === 'ship') {
        const told = [];
        for (const isl of s.w.islands) if (E.barters(s, isl.id) && metres(s.w, s.w.islands[s.w.home], isl) < Market.barterTold) { const way = wayThrough(s.w, s.w.home, isl.id, 60000); if (way) { for (const i of way) s.sighted.add(i); told.push(named(isl)); } }
        if (told.length) note(s, `The elders tell of villages beyond the cities' reach that trade goods for goods and keep no coin: ${told.join(', ')}.`);
      }
      note(s, `${Boats[s.boat].name[0].toUpperCase()}${Boats[s.boat].name.slice(1)} is yours.`);
      s.building = null;
      break;
    }
    case 'rest': spend(s, 'waiting', o.minutes ?? Minutes.wait); advance(s); break;
    case 'buygood': {
      const r = E.buy(s, o.good, o.most ?? 999);
      s.bought = (s.bought ?? 0) + r.coins;
      spend(s, 'trading', Minutes.trade);
      note(s, `You buy ${r.n} ${o.good} for ${money(r.coins)}.`);
      break;
    }
  }
  if (Extras.closed) {
    const lost = (s.stats.lostCoins ?? 0) - lost0;
    const spent = purse0 + ((s.gained ?? 0) - gained0) - (s.coins + (s.chest ?? 0)) - ((s.bought ?? 0) - bought0) - lost;
    if (spent > 0) E.received(s, s.at, spent);
    if (lost > 0) s.econ.sea += lost;
  }
  if (s.t > before) {
    const fresh = signsHere(s).filter(st => !st.overhead && !s.warned?.has(st.start));
    for (const st of fresh) (s.warned ??= new Set()).add(st.start);
    if (fresh.length) note(s, `Signs of ${fresh.length === 1 ? 'a storm' : 'storms'} to the ${fresh.map(st => st.bearing).join(', ')}: ${fresh[0].sign}.`);
  }
  return why;
}
