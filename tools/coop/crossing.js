// The co-op crossing (prototype C1): one crossing second by second for a crew of one to four on the raft, the canoe or the ship, in fair, fresh, stormy or turning weather (fair, freshening, a storm, easing). Each boat has its stations (the helm, the sails' sheets, bailing, the lookout, the fishing line, the oars, the lead line, the pump, the crow's nest); the sea and the wind ask things of them (a wind shift to trim for, a gust to ease, water over the side, a fish on the line, a shoal to sound and steer through at once, a storm that wants every hand); the crew goes to what is most urgent. Aboard with the players can be hired hands, who only pump and row, or hirelings hired for a job (deckhand, rower, lookout, a bosun who steers short of a storm) whose skill grows with their crossings, who keep their job's standing rule until a player gives an order (a word, or a walk to them in a storm), and wages a game day. It measures how busy each player is with something that matters and with what (steering, sailing, finding, watching, chores, giving orders), what goes undone, and how often the crew must act together. No page or Node code.

export const Boats = {
  raft: {
    name: 'the raft', speed: 2.2, walk: 2, peg: true,
    stations: ['helm', 'sheet', 'bail', 'lookout', 'paddle'],
  },
  canoe: {
    name: 'the canoe', speed: 3.5, walk: 3, peg: true,
    stations: ['helm', 'sheet', 'bail', 'lookout', 'hike', 'line', 'paddle'],
  },
  ship: {
    name: 'the ship', speed: 4.8, walk: 8, peg: true,
    stations: ['wheel', 'main sheet', 'fore sheet', 'mizzen sheet', 'pump', 'crow\'s nest', 'lead line', 'line', 'oars'],
  },
};

export const Weathers = {
  fair: { name: 'fair', wind: 2, shiftEvery: 240, gustEvery: 420, waveEvery: 300, calmShare: 0.15, storm: false },
  fresh: { name: 'fresh', wind: 3, shiftEvery: 150, gustEvery: 160, waveEvery: 90, calmShare: 0.03, storm: false },
  storm: { name: 'a storm met', wind: 5, shiftEvery: 90, gustEvery: 60, waveEvery: 25, calmShare: 0, storm: true },
  turning: { name: 'turning', legs: [['fair', 0.3], ['fresh', 0.3], ['storm', 0.25], ['fresh', 0.15]] },
};

const helmOf = b => (b === 'ship' ? 'wheel' : 'helm');
const sheetsOf = b => Boats[b].stations.filter(s => s.includes('sheet'));
const bailOf = b => (b === 'ship' ? 'pump' : 'bail');
const lookOf = b => (b === 'ship' ? 'crow\'s nest' : 'lookout');
const oarsOf = b => (Boats[b].stations.includes('oars') ? 'oars' : 'paddle');
const leadOf = b => (Boats[b].stations.includes('lead line') ? 'lead line' : lookOf(b));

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

export function legsOf(weather, T) {
  const legs = Weathers[weather].legs ?? [[weather, 1]];
  let t0 = 0;
  return legs.map(([w, share], i) => {
    const t1 = i === legs.length - 1 ? T : t0 + Math.round(share * T);
    const leg = { weather: w, t0, t1 };
    t0 = t1;
    return leg;
  });
}

export function plan(boat, weather, minutes, seed, opts = {}) {
  const b = Boats[boat];
  const T = Math.round(minutes * 60);
  const legs = legsOf(weather, T);
  const events = [];
  const every = (t0, t1, gap, k, make) => { for (let t = t0 + Math.floor(unit(seed, k, 1) * gap); t < t1; t += Math.max(10, Math.floor(gap * (0.5 + unit(seed, k, t)))) ) make(t); };
  for (const { weather: lw, t0, t1 } of legs) {
    const w = Weathers[lw];
    every(t0, t1, w.shiftEvery, 1, t => events.push({ t, kind: 'trim', at: sheetsOf(boat)[Math.floor(unit(seed, 2, t) * sheetsOf(boat).length)], window: 60, work: 10, why: 'the wind shifts: trim the sail' }));
    every(t0, t1, w.gustEvery, 3, t => events.push({ t, kind: 'gust', at: sheetsOf(boat)[0], also: boat === 'canoe' ? 'hike' : null, window: 8, work: 5, why: 'a gust: ease the sheet' + (boat === 'canoe' ? ' and lean out on the outrigger' : '') }));
    every(t0, t1, w.waveEvery, 5, t => events.push({ t, kind: 'water', at: bailOf(boat), window: 120, work: boat === 'ship' ? 40 : 20, why: 'water over the side: bail' }));
    if (b.stations.includes('line') && !w.storm) every(t0, t1, 300, 7, t => events.push({ t, kind: 'fish', at: 'line', window: 30, work: 25, why: 'a fish on the line: haul it in' }));
  }
  every(0, T, Math.max(240, T / 3), 9, t => events.push({ t, kind: 'sight', at: lookOf(boat), window: 90, work: 0, why: 'something on the horizon: an island, a sight, a storm\'s signs' }));
  for (const { weather: lw, t0, t1 } of legs) {
    const w = Weathers[lw];
    if (w.calmShare > 0) every(t0, t1, Math.max(600, (t1 - t0) / 2), 11, t => { if (unit(seed, 12, t) < w.calmShare * 4) events.push({ t, kind: 'calm', at: b.stations.includes('oars') ? 'oars' : 'paddle', window: 180, work: 120, rowers: boat === 'ship' ? 3 : 1, why: 'the wind dies: row' }); });
  }
  if (T > 300) events.push({ t: T - 240, kind: 'shoal', at: b.stations.includes('lead line') ? 'lead line' : lookOf(boat), also: helmOf(boat), window: 20, work: 180, why: 'shoal water at the landing: sound the depth and steer through together' });
  for (const { weather: lw, t0 } of legs) if (Weathers[lw].storm) events.push({ t: legs.length === 1 ? Math.floor(T * 0.4) : t0 + 30, kind: 'reef', at: sheetsOf(boat)[0], also: sheetsOf(boat)[1] ?? bailOf(boat), window: 45, work: 60, why: 'the storm comes over: shorten sail together' });
  events.sort((a, c) => a.t - c.t);
  const legAt = t => legs.find(l => t < l.t1) ?? legs[legs.length - 1];
  const windAt = t => Weathers[legAt(t).weather].wind;
  const helmNeeded = wind => !(b.peg && opts.wheelHolds !== false && wind <= 2);
  return { boat, weather, T, events, legs, legAt, windAt, needsHelmAt: t => helmNeeded(windAt(t)), needsHelm: legs.some(l => helmNeeded(Weathers[l.weather].wind)), helm: helmOf(boat) };
}

export const HandCan = ['pump', 'bail', 'oars', 'paddle'];

export const Skill = { green: { react: 12, rate: 0.5 }, seasoned: { react: 2, rate: 1 }, crossings: 6 };

export function skillOf(crossings = 0) {
  const s = Math.min(1, Math.max(0, crossings) / Skill.crossings);
  return { react: Math.round(Skill.green.react + (Skill.seasoned.react - Skill.green.react) * s), rate: +(Skill.green.rate + (Skill.seasoned.rate - Skill.green.rate) * s).toFixed(2) };
}

export const Jobs = {
  hand: { does: () => HandCan, post: bailOf, wage: 3 },
  deckhand: { does: b => [...sheetsOf(b), bailOf(b)], post: b => sheetsOf(b)[0], wage: 3 },
  rower: { does: b => [oarsOf(b), bailOf(b)], post: bailOf, wage: 3 },
  lookout: { does: b => [lookOf(b), leadOf(b)], post: lookOf, wage: 3 },
  bosun: { does: b => [...sheetsOf(b), bailOf(b), oarsOf(b)], post: b => sheetsOf(b)[0], steersUpTo: 3, wage: 5 },
};

const chores = b => [...sheetsOf(b), bailOf(b), oarsOf(b), leadOf(b)];

export const Orders = {
  'take the wheel': (c, b) => (Jobs[c.job].steersUpTo ? { does: [helmOf(b)], post: helmOf(b) } : null),
  'trim the main': (c, b) => ({ does: sheetsOf(b), post: sheetsOf(b)[0] }),
  pump: (c, b) => ({ does: [bailOf(b)], post: bailOf(b) }),
  row: (c, b) => ({ does: [oarsOf(b), bailOf(b)], post: oarsOf(b) }),
  'keep a lookout': (c, b) => ({ does: [lookOf(b), leadOf(b)], post: lookOf(b) }),
  'all hands': (c, b) => ({ does: chores(b), post: null }),
  'stand easy': (c, b) => ({ does: Jobs[c.job].does(b), post: Jobs[c.job].post(b) }),
};

export const OrderCost = { word: 3, walkExtra: 2 };

export const Pace = { bronzeAnHour: 180, dayMinutes: 20 };

export function wages(hirelings) {
  const day = hirelings.reduce((n, h) => n + Jobs[typeof h === 'string' ? h : h.job].wage, 0);
  const income = Pace.bronzeAnHour * Pace.dayMinutes / 60;
  return { day, share: Math.round(day / income * 100) };
}

export function wellOrders(p, hires, boat) {
  const out = [];
  const now = hires.map(() => 'stand easy');
  const say = (t, to, order) => {
    const who = to === 'all' ? hires.map((_, i) => i) : to;
    const change = who.filter(i => now[i] !== order && (order !== 'take the wheel' || Jobs[hires[i].job].steersUpTo));
    if (!change.length) return;
    for (const i of change) now[i] = order;
    out.push({ t, to: to === 'all' ? 'all' : change, say: order });
  };
  const bosun = hires.findIndex(h => h.job === 'bosun');
  const others = hires.map((h, i) => i).filter(i => i !== bosun && hires[i].job !== 'lookout' && hires[i].job !== 'hand');
  for (const leg of p.legs) {
    const w = Weathers[leg.weather];
    if (w.storm) { say(leg.t0, 'all', 'all hands'); continue; }
    if (bosun >= 0 && w.wind > 2 && w.wind <= Jobs.bosun.steersUpTo) say(leg.t0, [bosun], 'take the wheel');
    if (w.wind > 2) say(leg.t0, others, 'all hands');
    else say(leg.t0, 'all', 'stand easy');
  }
  for (const e of p.events.filter(x => x.kind === 'calm')) {
    say(e.t, hires.map((_, k) => k).filter(i => hires[i].job !== 'lookout' && now[i] !== 'take the wheel'), 'row');
    say(e.t + e.window, hires.map((_, k) => k).filter(i => now[i] === 'row'), Weathers[p.legAt(e.t).weather].wind > 2 ? 'all hands' : 'stand easy');
  }
  return out.sort((a, c) => a.t - c.t);
}

const Sailing = new Set(['trim', 'gust', 'reef']);
const Finding = new Set(['sight', 'shoal', 'fish']);
const Chores = new Set(['water', 'calm']);

export function run(boat, weather, players, minutes = 40, seed = 1, opts = {}) {
  const p = plan(boat, weather, minutes, seed, opts);
  const b = Boats[boat];
  const hands = opts.hands ?? 0;
  const hires = [...Array.from({ length: hands }, () => ({ job: 'hand' })), ...(opts.hirelings ?? []).map(h => (typeof h === 'string' ? { job: h } : h))];
  const roles = opts.roles ?? [];
  const crew = Array.from({ length: players + hires.length }, (_, i) => {
    const h = hires[i - players];
    const skill = h ? (h.job === 'hand' ? { react: 0, rate: 1 } : skillOf(h.crossings)) : { react: 0, rate: 1 };
    return {
      id: i, hand: i >= players, job: h?.job ?? null, role: h ? null : roles[i] ?? null, ...skill, order: null,
      at: h ? Jobs[h.job].post(boat) : i === 0 ? p.helm : lookOf(boat),
      busyUntil: 0, orderingUntil: 0, task: null, rateHere: 1, busy: 0, engaged: 0, idle: 0, moves: 0, log: [],
      steer: 0, sailing: 0, finding: 0, watch: 0, chores: 0, walking: 0, ordering: 0, orders: 0,
    };
  });
  const aboard = players + hires.length;
  const ruleOf = (c, t) => {
    const r = c.order ? Orders[c.order](c, boat) : null;
    const job = { does: Jobs[c.job].does(boat), post: Jobs[c.job].post(boat) };
    if (!r) return job;
    if (r.does.includes(p.helm) && p.windAt(t) > (Jobs[c.job].steersUpTo ?? 0)) return job;
    return { does: r.does, post: r.post ?? c.at };
  };
  const steers = (c, t) => (c.hand ? ruleOf(c, t).does.includes(p.helm) : c.role !== 'orders');
  const can = (c, station, e, t) => {
    if (!c.hand) return !c.role || (c.role === 'steer' && station === p.helm);
    if (t < e.t + c.react) return false;
    return ruleOf(c, t).does.includes(station);
  };
  const rateAt = (c, station) => (!c.hand || c.job === 'hand' || Jobs[c.job].does(boat).includes(station) || (station === p.helm && Jobs[c.job].steersUpTo) ? c.rate : Math.min(c.rate, Skill.green.rate));
  const hired = crew.filter(c => c.hand && c.job !== 'hand');
  const orders = (opts.orders === 'well' ? wellOrders(p, hired, boat) : opts.orders ?? []).map(o => ({ ...o }));
  const pairs = e => (opts.crewed && boat === 'ship' && ['trim', 'gust', 'reef'].includes(e.kind) ? 2 : 1);
  const open = [];
  const done = [], missed = [];
  let together = 0, slow = 0, bilge = 0, helmUnmanned = 0, lookoutSecs = 0, ordersGiven = 0, orderWait = 0;
  const queue = [...p.events];
  for (let t = 0; t < p.T; t++) {
    const needsHelm = p.needsHelmAt(t);
    while (orders.length && orders[0].t <= t) {
      const givers = crew.filter(c => !c.hand && !c.task && c.busyUntil <= t);
      const giver = givers.find(c => c.role === 'orders') ?? givers[0];
      if (!giver) break;
      const o = orders.shift();
      orderWait += t - o.t;
      const to = o.to === 'all' ? hired : [o.to].flat().map(i => hired[i]);
      const cost = to.length > 1 || !Weathers[p.legAt(t).weather].storm ? OrderCost.word : b.walk + OrderCost.walkExtra;
      giver.busyUntil = t + cost; giver.orderingUntil = t + cost; giver.orders++; ordersGiven++;
      for (const c of to) c.order = o.say === 'stand easy' ? null : o.say;
    }
    while (queue.length && queue[0].t <= t) open.push({ ...queue.shift(), people: [], left: 0 });
    for (const e of open) if (e.started === undefined && t > e.t + e.window) { e.missed = true; missed.push(e); for (const c of e.people) c.task = null; }
    for (let i = open.length - 1; i >= 0; i--) if (open[i].missed) open.splice(i, 1);
    const needs = (e) => Math.min(aboard, (e.also ? 2 : 1) * (e.rowers ?? 1) * pairs(e));
    const want = [...open].filter(e => e.started === undefined && e.people.length < needs(e)).sort((a, c) => (a.t + a.window) - (c.t + c.window));
    for (const e of want) {
      const free = crew.filter(c => c.busyUntil <= t && !c.task).sort((x, y) => (x.at === e.at ? -1 : 0) - (y.at === e.at ? -1 : 0));
      const atWheel = crew.filter(c => c.at === p.helm && !c.task && steers(c, t));
      const helmsman = needsHelm ? atWheel.find(c => c.hand) ?? atWheel[0] : null;
      for (const c of free) {
        if (e.people.length >= needs(e)) break;
        const station = e.people.length === 1 && e.also ? e.also : e.at;
        if (!can(c, station, e, t)) continue;
        if (!c.hand && Chores.has(e.kind) && t < e.t + e.window / 2 && hired.some(h => !h.task && ruleOf(h, t).does.includes(station))) continue;
        if (c === helmsman && players > 1 && e.at !== p.helm) continue;
        if (c === helmsman && c.hand && station !== p.helm) continue;
        if (c.at !== station) { c.busyUntil = t + b.walk; c.moves++; c.at = station; }
        c.task = e;
        c.rateHere = rateAt(c, station);
        e.people.push(c);
      }
      if (e.people.length >= needs(e)) { e.started = t; e.left = e.work * ((e.also ? 2 : 1) * (e.rowers ?? 1) * pairs(e)) / e.people.length; if (e.people.length > 1) together++; }
    }
    for (const e of open.filter(x => x.started !== undefined)) {
      if (e.people.every(c => c.busyUntil <= t)) e.left -= e.people.reduce((n, c) => n + c.rateHere, 0) / e.people.length;
      if (e.left <= 0) {
        done.push(e);
        for (const c of e.people) { c.task = null; c.log.push({ t, what: e.kind }); }
        open.splice(open.indexOf(e), 1);
        if (e.kind === 'water') bilge = Math.max(0, bilge - 1);
      }
    }
    for (const e of open) if (e.kind === 'water' && e.started === undefined && t === e.t) bilge++;
    let lose = 0;
    if (open.some(e => e.kind === 'trim' && e.started === undefined)) lose += 0.15;
    if (bilge > 2) lose += 0.1 * (bilge - 2);
    const steerers = crew.filter(c => c.at === p.helm && !c.task && c.busyUntil <= t && steers(c, t));
    if (needsHelm && !steerers.length) { helmUnmanned++; lose += 0.2; }
    slow += Math.min(0.9, lose);
    const looking = crew.some(c => c.at === lookOf(boat) && !c.task && c.busyUntil <= t);
    if (looking) lookoutSecs++;
    const hiredSteers = steerers.some(c => c.hand);
    for (const c of crew) {
      if (c.task || c.busyUntil > t) {
        c.busy++; c.engaged++;
        if (c.task) c[Sailing.has(c.task.kind) ? 'sailing' : Finding.has(c.task.kind) ? 'finding' : 'chores']++;
        else c[c.orderingUntil > t ? 'ordering' : 'walking']++;
      } else if ((c.at === p.helm && needsHelm && steers(c, t) && (!hiredSteers || c.hand)) || (c.at === lookOf(boat) && crew.filter(x => x.at === lookOf(boat) && !x.task).indexOf(c) === 0)) {
        c.engaged++;
        if (c.at === p.helm) c.steer++; else c.watch++;
      } else c.idle++;
    }
    for (const c of crew) {
      if (c.task || c.busyUntil > t) continue;
      if (c.hand) {
        if (c.job === 'hand') continue;
        const post = ruleOf(c, t).post;
        if (c.at !== post) { c.busyUntil = t + b.walk; c.at = post; c.moves++; }
        continue;
      }
      if (c.role === 'orders') continue;
      if (c.role === 'steer') { if (c.at !== p.helm) { c.busyUntil = t + b.walk; c.at = p.helm; c.moves++; } continue; }
      if (needsHelm && !crew.some(x => x.at === p.helm && !x.task && steers(x, t))) { c.busyUntil = t + b.walk; c.at = p.helm; c.moves++; continue; }
      if (!crew.some(x => x.at === lookOf(boat) && !x.task) && c.at !== p.helm) { c.busyUntil = t + b.walk; c.at = lookOf(boat); c.moves++; }
    }
  }
  const T = p.T;
  const pc = n => Math.round(n / T * 100);
  const byKind = {};
  for (const e of p.events) { const k = (byKind[e.kind] ??= { asked: 0, done: 0, missed: 0 }); k.asked++; }
  for (const e of done) byKind[e.kind].done++;
  for (const e of missed) byKind[e.kind].missed++;
  return {
    boat, weather, players, minutes, events: p.events.length, done: done.length, missed: missed.length, together,
    togetherAnHour: +(together / (T / 3600)).toFixed(1),
    lost: Math.round(slow / T * 100),
    helmUnmanned: Math.round(helmUnmanned / T * 100),
    lookout: Math.round(lookoutSecs / T * 100),
    needsHelm: p.needsHelm,
    hands, orders: ordersGiven, orderWait, orderSeconds: crew.reduce((n, c) => n + c.ordering, 0),
    crew: crew.filter(c => !c.hand).map(c => ({ engaged: pc(c.engaged), busy: pc(c.busy), idle: pc(c.idle), moves: c.moves, role: c.role, steer: pc(c.steer), sailing: pc(c.sailing), finding: pc(c.finding), watch: pc(c.watch), chores: pc(c.chores), walking: pc(c.walking), ordering: pc(c.ordering), orders: c.orders })),
    hirelings: hired.map(c => ({ job: c.job, react: c.react, rate: c.rate, busy: pc(c.busy), steer: pc(c.steer), sailing: pc(c.sailing), finding: pc(c.finding), watch: pc(c.watch), chores: pc(c.chores), jobs: c.log.length })),
    byKind,
    timeline: p.events.map(e => ({ t: e.t, kind: e.kind, at: e.at, also: e.also ?? null, why: e.why, done: done.includes(e) || done.some(d => d.t === e.t && d.kind === e.kind), missed: missed.some(m => m.t === e.t && m.kind === e.kind) })),
  };
}

export const Rowing = { first: 0.6, more: 0.35, most: 4, coast: 0.25 };

export function rowed(rowers, metres) {
  const speed = rowers > 0 ? Rowing.first + Rowing.more * (Math.min(rowers, Rowing.most) - 1) : Rowing.coast;
  return { speed: +speed.toFixed(2), minutes: +(metres / speed / 60).toFixed(1) };
}

export function seenFrom(eye, height, radius = 2000000) {
  return +((Math.sqrt(2 * radius * eye) + Math.sqrt(2 * radius * height)) / 1000).toFixed(1);
}
