// The co-op crossing (prototype C1): one crossing second by second for a crew of one to four on the raft, the canoe or the ship, in fair, fresh or stormy weather. Each boat has its stations (the helm, the sails' sheets, bailing, the lookout, the fishing line, the oars, the lead line, the pump, the crow's nest); the sea and the wind ask things of them (a wind shift to trim for, a gust to ease, water over the side, a fish on the line, a shoal to sound and steer through at once, a storm that wants every hand); the crew goes to what is most urgent. It measures how busy each player is with something that matters, what goes undone, and how often the crew must act together. No page or Node code.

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
};

const helmOf = b => (b === 'ship' ? 'wheel' : 'helm');
const sheetsOf = b => Boats[b].stations.filter(s => s.includes('sheet'));
const bailOf = b => (b === 'ship' ? 'pump' : 'bail');
const lookOf = b => (b === 'ship' ? 'crow\'s nest' : 'lookout');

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

export function plan(boat, weather, minutes, seed, opts = {}) {
  const b = Boats[boat], w = Weathers[weather];
  const T = Math.round(minutes * 60);
  const events = [];
  const every = (gap, k, make) => { for (let t = Math.floor(unit(seed, k, 1) * gap); t < T; t += Math.max(10, Math.floor(gap * (0.5 + unit(seed, k, t)))) ) make(t); };
  every(w.shiftEvery, 1, t => events.push({ t, kind: 'trim', at: sheetsOf(boat)[Math.floor(unit(seed, 2, t) * sheetsOf(boat).length)], window: 60, work: 10, why: 'the wind shifts: trim the sail' }));
  every(w.gustEvery, 3, t => events.push({ t, kind: 'gust', at: sheetsOf(boat)[0], also: boat === 'canoe' ? 'hike' : null, window: 8, work: 5, why: 'a gust: ease the sheet' + (boat === 'canoe' ? ' and lean out on the outrigger' : '') }));
  every(w.waveEvery, 5, t => events.push({ t, kind: 'water', at: bailOf(boat), window: 120, work: boat === 'ship' ? 40 : 20, why: 'water over the side: bail' }));
  if (b.stations.includes('line') && !w.storm) every(300, 7, t => events.push({ t, kind: 'fish', at: 'line', window: 30, work: 25, why: 'a fish on the line: haul it in' }));
  every(Math.max(240, T / 3), 9, t => events.push({ t, kind: 'sight', at: lookOf(boat), window: 90, work: 0, why: 'something on the horizon: an island, a sight, a storm\'s signs' }));
  if (w.calmShare > 0) every(Math.max(600, T / 2), 11, t => { if (unit(seed, 12, t) < w.calmShare * 4) events.push({ t, kind: 'calm', at: b.stations.includes('oars') ? 'oars' : 'paddle', window: 180, work: 120, rowers: boat === 'ship' ? 3 : 1, why: 'the wind dies: row' }); });
  if (T > 300) events.push({ t: T - 240, kind: 'shoal', at: b.stations.includes('lead line') ? 'lead line' : lookOf(boat), also: helmOf(boat), window: 20, work: 180, why: 'shoal water at the landing: sound the depth and steer through together' });
  if (w.storm) events.push({ t: Math.floor(T * 0.4), kind: 'reef', at: sheetsOf(boat)[0], also: sheetsOf(boat)[1] ?? bailOf(boat), window: 45, work: 60, why: 'the storm comes over: shorten sail together' });
  events.sort((a, c) => a.t - c.t);
  return { boat, weather, T, events, needsHelm: !(b.peg && opts.wheelHolds !== false && w.wind <= 2), helm: helmOf(boat) };
}

export const HandCan = ['pump', 'bail', 'oars', 'paddle'];

export function run(boat, weather, players, minutes = 40, seed = 1, opts = {}) {
  const p = plan(boat, weather, minutes, seed, opts);
  const b = Boats[boat];
  const hands = opts.hands ?? 0;
  const crew = Array.from({ length: players + hands }, (_, i) => ({ id: i, hand: i >= players, at: i >= players ? bailOf(boat) : i === 0 ? p.helm : lookOf(boat), busyUntil: 0, task: null, busy: 0, engaged: 0, idle: 0, moves: 0, log: [] }));
  const aboard = players + hands;
  const pairs = e => (opts.crewed && boat === 'ship' && ['trim', 'gust', 'reef'].includes(e.kind) ? 2 : 1);
  const open = [];
  const done = [], missed = [];
  let together = 0, slow = 0, bilge = 0, helmUnmanned = 0, lookoutSecs = 0;
  const queue = [...p.events];
  for (let t = 0; t < p.T; t++) {
    while (queue.length && queue[0].t <= t) open.push({ ...queue.shift(), people: [], left: 0 });
    for (const e of open) if (e.started === undefined && t > e.t + e.window) { e.missed = true; missed.push(e); for (const c of e.people) c.task = null; }
    for (let i = open.length - 1; i >= 0; i--) if (open[i].missed) open.splice(i, 1);
    const needs = (e) => Math.min(aboard, (e.also ? 2 : 1) * (e.rowers ?? 1) * pairs(e));
    const want = [...open].filter(e => e.started === undefined && e.people.length < needs(e)).sort((a, c) => (a.t + a.window) - (c.t + c.window));
    for (const e of want) {
      const free = crew.filter(c => c.busyUntil <= t && !c.task).sort((x, y) => (x.at === e.at ? -1 : 0) - (y.at === e.at ? -1 : 0));
      const helmsman = p.needsHelm ? crew.find(c => c.at === p.helm && !c.task) : null;
      for (const c of free) {
        if (e.people.length >= needs(e)) break;
        const station0 = e.people.length === 1 && e.also ? e.also : e.at;
        if (c.hand && !HandCan.includes(station0)) continue;
        if (c === helmsman && players > 1 && e.at !== p.helm) continue;
        const station = e.people.length === 1 && e.also ? e.also : e.at;
        if (c.at !== station) { c.busyUntil = t + b.walk; c.moves++; c.at = station; }
        c.task = e;
        e.people.push(c);
      }
      if (e.people.length >= needs(e)) { e.started = t; e.left = e.work * ((e.also ? 2 : 1) * (e.rowers ?? 1) * pairs(e)) / e.people.length; if (e.people.length > 1) together++; }
    }
    for (const e of open.filter(x => x.started !== undefined)) {
      if (e.people.every(c => c.busyUntil <= t)) e.left--;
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
    const atHelm = crew.some(c => c.at === p.helm && !c.task && c.busyUntil <= t);
    if (p.needsHelm && !atHelm) { helmUnmanned++; lose += 0.2; }
    slow += Math.min(0.9, lose);
    const looking = crew.some(c => c.at === lookOf(boat) && !c.task && c.busyUntil <= t);
    if (looking) lookoutSecs++;
    for (const c of crew) {
      if (c.task || c.busyUntil > t) { c.busy++; c.engaged++; }
      else if ((c.at === p.helm && p.needsHelm) || (c.at === lookOf(boat) && crew.filter(x => x.at === lookOf(boat) && !x.task).indexOf(c) === 0)) c.engaged++;
      else c.idle++;
    }
    for (const c of crew) {
      if (c.task || c.busyUntil > t || c.hand) continue;
      if (p.needsHelm && !crew.some(x => x.at === p.helm && !x.task)) { c.busyUntil = t + b.walk; c.at = p.helm; c.moves++; continue; }
      if (!crew.some(x => x.at === lookOf(boat) && !x.task) && c.at !== p.helm) { c.busyUntil = t + b.walk; c.at = lookOf(boat); c.moves++; }
    }
  }
  const T = p.T;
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
    hands, crew: crew.filter(c => !c.hand).map(c => ({ engaged: Math.round(c.engaged / T * 100), busy: Math.round(c.busy / T * 100), idle: Math.round(c.idle / T * 100), moves: c.moves })),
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
