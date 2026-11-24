// The hazard prototype (H1): the dangers and chance moments a crew meets on the loop's crossings (tools/loop/rules.js), second by second as the co-op crossing (tools/coop/crossing.js) plays them: each with its warning sign, how long before and how plain, what a crew can do once warned, and what happens if it does not (a wave that breaks aboard unready holes the boat, and she sinks only if the crew does not repair the hole in time); chance moments drawn once from a shared hash, shown while undecided, at most one waiting. No page or Node code.
import { unit, stormAt, weather, dayOf, hour, Rules, offset, metres, Boats as LoopBoats, Paces } from '../loop/rules.js';

export const Boats = {
  raft: { name: 'the raft', mast: 4, turn: 4, walk: 2, crew: 1, line: true },
  canoe: { name: 'the canoe', mast: 6, turn: 5, walk: 3, crew: 2, line: true },
  ship: { name: 'the ship', mast: 24, turn: 12, walk: 8, crew: 4, line: true },
};

export const Crews = {
  well: { name: 'reads the signs well', sees: 'first', delay: 3, actsOn: 0.05 },
  badly: { name: 'reads them badly', sees: 'plain', delay: 6, actsOn: 0.15 },
  not: { name: 'does not read them', sees: 'never', delay: Infinity, actsOn: Infinity },
};

export const Chance = {
  lightning: { glowPerMinute: 0.5, window: 60, odds: 1 / 6, tallMast: 12, turnAway: 0.5, act: { what: 'bear away from the cell\'s heart, sail down, nobody aloft', hands: 2, work: 20 } },
  chafe: { frayMinutes: 12, strandMinutes: 4, oddsPerMinute: 0.25, act: { what: 'ease the line and shift where it rubs', hands: 1, work: 30 }, knot: { hands: 2, work: 45 } },
  freak: { perMinute: 1 / 90, apartMinutes: 60, lead: 15, oddsLow: 0.3, oddsHigh: 0.7 },
  bite: { perMinute: { open: 1 / 20, fish: 1 / 10, birds: 1 / 5 }, odds: { open: 1 / 3, fish: 1 / 3, birds: 1 / 2 }, window: 20, plain: 15, grab: 5, fishWaters: 1500 },
};

export const Fixed = {
  rain: 0.5,
  rogue: { share: 1 / 16, lead: 90, plain: 25, act: { what: 'head to sea, hold on, close up', hands: 2, work: 15 } },
  whirl: { gapMost: 1500, share: 0.35, off: 250, sight: 600, nightSight: 250, plainAt: 150, every: 10, strong: 3, core: 30, reach: 300, spin: 3, swirl: 1.5, sink: 3, detour: 1 },
  ice: { band: 20000, sight: 300, fogSight: 70, plainAt: 40, rateFar: 0.05, rateWall: 0.5, fogBand: 10000, fogShare: 0.5, act: { what: 'the lookout calls it, the helm steers round', hands: 2, work: 6 } },
  calving: { band: 2000, every: 15, lead: 120, plain: 30, safe: 1000, falls: 300 },
  sand: { band: 3000, blowShare: 0.25, lead: 1200, plain: 300, after: 120, act: { what: 'stand off three kilometres, or anchor in a lee', hands: 1, work: 60 }, standOff: 3 },
};

export const Leak = {
  ship: { inflow: 40, founders: 24000, repair: 180, hands: 2, walk: 12, bail: 12, what: 'fother a sail over the sprung planks and nail a patch', bails: 'pumping' },
  canoe: { inflow: 5, founders: 900, repair: 30, hands: 1, walk: 3, bail: 3, what: 'plug the split plank', bails: 'bailing' },
  raft: { inflow: 1, founders: 300, repair: 90, hands: 2, walk: 2, bail: 0, what: 'lash the parted logs again', bails: null },
  wellSees: 5, plainShare: 0.2, notBailsAt: 0.3, stormSlow: 1.5, washUpMinutes: 3 / 24 * Rules.dayMinutes,
};

export function flood(boat, crew, crewKind, { storm = true, left = Infinity, startAt = null } = {}) {
  const L = Leak[boat];
  const helm = storm && crew >= 2 ? 1 : 0, free = crew - helm;
  const slow = storm && crew === 1 ? Leak.stormSlow : 1;
  let water = 0, done = 0, repairedAt = null, sees = startAt ?? (crewKind === 'well' ? Leak.wellSees : Infinity), peak = 0;
  const repairs = startAt !== null || crewKind !== 'not';
  for (let t = 1; t <= 7200; t++) {
    if (crewKind === 'badly' && startAt === null && !Number.isFinite(sees) && water >= Leak.plainShare * L.founders) sees = t;
    const working = repairs && repairedAt === null && t >= sees + L.walk;
    const fixers = working ? Math.min(L.hands, free) : 0;
    if (working) { done += fixers / slow; if (done >= L.repair) repairedAt = t; }
    const bailsNow = crewKind === 'not' && startAt === null ? Math.max(peak, water) >= Leak.notBailsAt * L.founders : t >= sees;
    const bailers = bailsNow ? free - fixers : 0;
    water = Math.max(0, water + (repairedAt === null ? L.inflow : 0) - L.bail * bailers);
    peak = Math.max(peak, water);
    if (water >= L.founders) return { fate: 'sunk', at: t, repairedAt, peak: 1, alone: L.founders / L.inflow };
    if (t >= left || (repairedAt !== null && water === 0)) break;
  }
  return { fate: repairedAt === null && water > 0 ? 'afloat, leaking, in port' : 'saved', at: repairedAt, repairedAt, peak: peak / L.founders, alone: L.founders / L.inflow };
}

export function latestRepair(boat, crew, storm = true) {
  let lo = 0, hi = 7200;
  if (flood(boat, crew, 'well', { storm, startAt: 0 }).fate === 'sunk') return -1;
  while (hi - lo > 1) { const mid = (lo + hi) >> 1; if (flood(boat, crew, 'well', { storm, startAt: mid }).fate === 'sunk') hi = mid; else lo = mid; }
  return lo;
}

export function sinking(c, sec) {
  const [x, z] = c.at(sec);
  let near = Infinity;
  for (const isl of c.s.w.islands) near = Math.min(near, Math.hypot(x - isl.x, z - isl.z) - isl.shore);
  const cost = c.boat === 'ship' ? Paces.today.shipCost : c.boat === 'canoe' ? Paces.today.canoeCost : null;
  return { shoreKm: +(Math.max(0, near) / 1000).toFixed(1), washUpMinutes: Leak.washUpMinutes, inWreck: c.boat === 'ship' ? 'the strongbox and the hold' : 'the hold', purses: 0.5, boat: cost };
}

function holed(c, crewKind, sec, also = {}) {
  const f = flood(c.boat, c.crew, crewKind, { storm: true, left: c.T - sec });
  if (f.fate === 'sunk') return loss({ ended: true, hold: 1, sunk: true, wreck: sinking(c, sec), flood: f, minutes: f.at / 60 + Leak.washUpMinutes });
  return loss({ ...also, part: also.part ? `${also.part}, holed and patched` : 'holed and patched', water: f.peak, minutes: (also.minutes ?? 0) + (f.repairedAt ?? 0) / 60, flood: f });
}

export const Signs = {
  lightning: 'a blue glow crawls up the masthead and the rigging hums; the brighter, the likelier the strike',
  chafe: 'strands show where the sheet rubs the rail; then one springs loose',
  freak: 'a deep trough opens ahead and the horizon goes behind a wall of water; the whiter its crest, the likelier it breaks on you',
  bite: 'the trailed line twitches and its float bobs; harder where birds are diving',
  rogue: 'the sets build, the lull between them grows long, the sea\'s roar changes',
  whirl: 'foam drawn into spirals ahead, a low roar, birds wheeling over one spot',
  ice: 'a growler of ice low in the water ahead, white against the grey',
  calving: 'the ice wall groans and cracks; small pieces fall from its face',
  sand: 'hot dry air off the land, the sky going amber, then a brown wall over the dunes',
};

export const Severity = ['nothing', 'time lost', 'water aboard or a mend at sea', 'a part broken until the village, the hold lost or a hand hurt', 'the voyage ended: washed up'];

export function severity(l) {
  if (l.ended) return 4;
  if (l.part || l.hold >= 0.5 || l.hurt) return 3;
  if (l.water >= 0.2 || l.mend) return 2;
  if (l.minutes > 0 || l.water > 0) return 1;
  return 0;
}

const loss = (o = {}) => ({ minutes: 0, water: 0, part: null, hold: 0, hurt: 0, mend: false, ended: false, ...o });

export function draw(seed, kind, x, z, second, k = 0) {
  return unit(seed, kind.length * 131 + kind.charCodeAt(0), Math.floor(x / 64), Math.floor(z / 64), Math.floor(second), k, 97);
}

export function lightningOdds(boat, heart) {
  const c = Chance.lightning;
  return Math.min(0.5, c.odds * (Boats[boat].mast / c.tallMast) ** 0.5 * heart);
}

export function biteOdds(water) { return Chance.bite.odds[water]; }

export function freakOdds(crest) { return Chance.freak.oddsLow + (Chance.freak.oddsHigh - Chance.freak.oddsLow) * crest; }

export function whirl(off, { speed = 0, current = 0.6, escapeAt = -1 } = {}) {
  const w = Fixed.whirl;
  let x = -w.reach, z = off, t = 0, swept = 0, last = Math.atan2(z, x), escaping = false;
  const straight = 2 * w.reach / (speed + current);
  while (t < 1800) {
    const r = Math.hypot(x, z);
    if (r < w.core) return { fate: 'drawn in', minutes: +(w.spin + (t - straight * 0.5) / 60).toFixed(1), water: 0.3 };
    if (x > w.reach || r > w.reach * 1.6) break;
    const fade = Math.max(0, 1 - r / w.reach);
    const vt = w.swirl * w.core / r * fade, vr = -w.sink * (w.core / r) ** 2 * fade;
    const ux = x / r, uz = z / r;
    let vx = current + vr * ux - vt * uz, vz = vr * uz + vt * ux;
    if (escapeAt >= 0 && r <= escapeAt) escaping = true;
    if (escaping) { vx += speed * ux; vz += speed * uz; } else vx += speed;
    x += vx; z += vz; t++;
    const a = Math.atan2(z, x);
    let d = a - last; d -= 2 * Math.PI * Math.round(d / (2 * Math.PI)); swept += Math.abs(d); last = a;
  }
  const minutes = Math.max(0, (t - straight) / 60);
  return { fate: minutes > 1 || swept > Math.PI * 1.1 ? 'carried round' : 'clear', minutes: +minutes.toFixed(1), water: 0 };
}

export function whirlpools(s) {
  const w = s.w, out = [];
  for (const a of w.islands) for (const id of a.near) {
    const b = w.islands[id];
    if (b.id <= a.id) continue;
    const gap = metres(w, a, b) - a.shore - b.shore;
    if (gap < 200 || gap > Fixed.whirl.gapMost) continue;
    if (unit(s.seed, a.key, b.key, 41) >= Fixed.whirl.share) continue;
    const [dx, dz] = offset(w, a.x, a.z, b.x, b.z);
    const d = Math.hypot(dx, dz), f = (a.shore + gap / 2) / d;
    const side = (unit(s.seed, a.key, b.key, 42) * 2 - 1) * Fixed.whirl.off;
    out.push({ a: a.id, b: b.id, x: a.x + dx * f - dz / d * side, z: a.z + dz * f + dx / d * side, phase: unit(s.seed, a.key, b.key, 43) * Fixed.whirl.every });
  }
  return out;
}

export function strong(wp, t) { return ((t - wp.phase) % Fixed.whirl.every + Fixed.whirl.every) % Fixed.whirl.every < Fixed.whirl.strong; }

export function legsFor(s, boat) {
  const w = s.w, out = [];
  for (const a of w.islands) for (const id of a.near) {
    const b = w.islands[id];
    if (b.id <= a.id) continue;
    const gap = Math.max(200, metres(w, a, b) - a.shore - b.shore);
    if (gap <= LoopBoats[boat].leg) out.push([a.id, b.id]);
  }
  return out;
}

const northEdge = w => w.south + w.northSouth;

export function crossing(s, boat, from, to, start, crew = Boats[boat].crew) {
  const w = s.w, a = w.islands[from], b = w.islands[to];
  const [dx, dz] = offset(w, a.x, a.z, b.x, b.z);
  const d = Math.hypot(dx, dz), gap = Math.max(200, d - a.shore - b.shore);
  const speed = LoopBoats[boat].speed;
  const T = Math.max(60, Math.round(gap / speed));
  const M = Math.ceil(T / 60);
  const at = sec => { const f = (a.shore + Math.min(sec, T) * speed) / d; return [a.x + dx * f, a.z + dz * f]; };
  const minutes = [];
  for (let m = 0; m < M; m++) {
    const t = start + (m * 60 + 30) / 60;
    const [x, z] = at(m * 60 + 30);
    const st = stormAt(s, x, z, t);
    const cx = Math.floor(x / (Rules.stormCellKm * 1000)), cz = Math.floor(z / (Rules.stormCellKm * 1000));
    const id = st ? Math.round(st.start * 10) : 0;
    const over = !!(st && st.overhead);
    const great = over && unit(s.seed, cx, cz, id, 21) < 1 / 3;
    const lightning = over && unit(s.seed, cx, cz, id, 22) < 1 / 2;
    const heart = over ? 0.6 + 0.4 * (1 - Math.abs(2 * (t - st.start) / Rules.stormLasts - 1)) : 0;
    const h = hour(t), night = h < Rules.dawn || h >= Rules.dusk;
    const north = northEdge(w) - z, south = z - w.south;
    const fog = north < Fixed.ice.fogBand && unit(s.seed, dayOf(t), Math.floor(x / 6000), 31) < Fixed.ice.fogShare;
    const near = Math.min(Math.hypot(x - a.x, z - a.z) - a.shore, Math.hypot(x - (a.x + dx), z - (a.z + dz)) - b.shore);
    const isl = Math.hypot(x - a.x, z - a.z) < Math.hypot(x - (a.x + dx), z - (a.z + dz)) ? a : b;
    const fishy = near < Chance.bite.fishWaters && isl.fish.length > 0;
    const water = !fishy ? 'open' : unit(s.seed, isl.key, Math.floor(t / 5), 33) < 0.4 ? 'birds' : 'fish';
    minutes.push({ m, t, x, z, over, signs: !!st && !over, cell: [cx, cz, id], great, lightning, heart, wind: over ? 5 : weather(s, dayOf(t)).wind, night, fog, north, south, water, blow: unit(s.seed, dayOf(t), 71) < Fixed.sand.blowShare });
  }
  return { s, boat, crew, from, to, start, T, gap, speed, minutes, at };
}

function fixedEvents(c, pools) {
  const { s, boat, speed, minutes, T } = c;
  const ev = [];
  const seenRogue = new Set();
  for (const k of minutes) {
    if (k.great) {
      const key = k.cell.join(',');
      if (!seenRogue.has(key)) {
        seenRogue.add(key);
        const st = stormAt(s, k.x, k.z, k.t);
        const tr = st.start + unit(s.seed, ...k.cell, 24) * Rules.stormLasts;
        const sec = Math.round((tr - c.start) * 60);
        if (sec >= 0 && sec < T && minutes[Math.floor(sec / 60)]?.great && unit(s.seed, ...k.cell, 25) < Fixed.rogue.share) ev.push({ kind: 'rogue', t: sec, lead: Fixed.rogue.lead, plain: Fixed.rogue.plain, act: Fixed.rogue.act });
      }
    }
    if (k.north < Fixed.ice.band) {
      const rate = Fixed.ice.rateFar + (Fixed.ice.rateWall - Fixed.ice.rateFar) * (1 - k.north / Fixed.ice.band);
      if (unit(s.seed, Math.floor(k.x / 200), Math.floor(k.z / 200), Math.floor(k.t), 51) < rate) {
        const sight = (k.night || k.fog ? Fixed.ice.fogSight : Fixed.ice.sight) * (k.over ? Fixed.rain : 1);
        ev.push({ kind: 'ice', t: k.m * 60 + 30, lead: sight / speed, plain: Fixed.ice.plainAt / speed, act: { ...Fixed.ice.act, work: Math.max(Fixed.ice.act.work, Boats[boat].turn) } });
      }
    }
    if (k.north < Fixed.calving.band && unit(s.seed, Math.floor(k.x / 1000), Math.floor(k.t), 61) < 1 / Fixed.calving.every) {
      ev.push({ kind: 'calving', t: k.m * 60 + 30, lead: Fixed.calving.lead, plain: Fixed.calving.plain, dist: k.north, act: { what: 'stand off past a kilometre', hands: 1, work: Boats[boat].turn + Math.max(0, Fixed.calving.safe - k.north) / speed } });
    }
  }
  const inSand = minutes.find(k => k.south < Fixed.sand.band && k.blow);
  if (inSand) ev.push({ kind: 'sand', t: Math.min(T - 1, inSand.m * 60 + Fixed.sand.after), lead: Fixed.sand.lead, plain: Fixed.sand.plain, act: Fixed.sand.act });
  for (const wp of pools) {
    let best = null;
    for (let sec = 0; sec < T; sec += 10) {
      const [x, z] = c.at(sec);
      const r = Math.hypot(x - wp.x, z - wp.z);
      if (!best || r < best.r) best = { r, sec };
    }
    if (best.r > Fixed.whirl.reach) continue;
    if (!strong(wp, c.start + best.sec / 60)) continue;
    const km = minutes[Math.floor(best.sec / 60)];
    const sight = (km.night ? Fixed.whirl.nightSight : Fixed.whirl.sight) * (km.over ? Fixed.rain : 1);
    ev.push({ kind: 'whirl', t: best.sec, lead: sight / speed, plain: Fixed.whirl.plainAt / speed, off: best.r, act: { what: 'steer wide of the spiral', hands: 1, work: Boats[boat].turn } });
  }
  return ev.sort((x, y) => x.t - y.t);
}

function hands(c, k) {
  const busy = k.over ? Math.min(c.crew - 1, 2) : 0;
  return { free: Math.max(1, c.crew - busy), slow: k.over && c.crew === 1 ? 1.5 : 1 };
}

function respond(c, crew, e, busy, kAt, walk = true) {
  const sign = Math.max(0, e.t - e.lead), plain = Math.max(0, e.t - e.plain);
  const seen = crew.sees === 'first' ? sign : crew.sees === 'plain' ? plain : Infinity;
  if (!Number.isFinite(seen)) return { sign, seen: Infinity, done: Infinity };
  const h = hands(c, kAt);
  const from = Math.max(seen + crew.delay, busy);
  const done = from + (walk ? Boats[c.boat].walk : 0) + e.act.work * Math.max(1, e.act.hands / h.free) * h.slow;
  return { sign, seen: seen + crew.delay, done };
}

function harmFixed(c, e, r, crewKind) {
  const ready = r.done <= e.t, late = !ready && r.seen <= e.t;
  const b = c.boat;
  switch (e.kind) {
    case 'rogue':
      if (ready) return loss({ water: b === 'ship' ? 0.15 : 0.3, minutes: 1 });
      if (late) return loss({ water: 0.5, minutes: 3, hurt: c.crew > 1 ? 0 : 0, mend: true });
      return holed(c, crewKind, e.t, b === 'ship' ? { hold: 0.5, part: 'a mast', minutes: 2 } : { hold: 1, minutes: 2 });
    case 'whirl': {
      if (ready) return loss({ minutes: Fixed.whirl.detour });
      const res = whirl(e.off, { speed: c.speed, current: 0.6, escapeAt: late ? Fixed.whirl.plainAt : -1 });
      return loss({ minutes: res.minutes, water: res.water, whirl: res.fate });
    }
    case 'ice':
      if (ready) return loss({ minutes: 0.2 });
      return b === 'raft' ? loss({ mend: true, minutes: 2 }) : b === 'canoe' ? loss({ part: 'the hull holed', water: 0.3, minutes: 3 }) : loss({ water: 0.15, mend: true, minutes: 2 });
    case 'calving':
      if (e.dist >= Fixed.calving.safe || ready) return loss({ water: 0.05 });
      if (e.dist < Fixed.calving.falls) return loss({ water: 0.5, part: 'falling ice', hurt: 1 });
      return loss({ water: 0.4, minutes: 1 });
    case 'sand':
      if (ready) return loss({ minutes: Fixed.sand.standOff });
      return loss({ minutes: 10, water: 0.1, mend: true });
  }
  return loss();
}

function chafeTimeline(c, crew) {
  const out = [];
  let load = 0, frayedAt = -1, strand = -1;
  for (const k of c.minutes) {
    const hard = k.wind >= 3;
    if (!hard) continue;
    load++;
    if (load === Chance.chafe.frayMinutes) frayedAt = k.m * 60;
    if (load === Chance.chafe.frayMinutes + Chance.chafe.strandMinutes) strand = k.m * 60 + 20;
    if (frayedAt >= 0 && crew.sees === 'first') { out.push({ kind: 'chafe-fix', t: frayedAt + crew.delay }); load = 0; frayedAt = -1; continue; }
    if (strand >= 0) { out.push({ kind: 'chafe', t: strand, frayedAt }); load = 0; frayedAt = -1; strand = -1; }
  }
  return out;
}

function chanceCandidates(c) {
  const { s, minutes, boat } = c;
  const out = [];
  let lastFreak = -Infinity;
  for (const k of minutes) {
    const base = k.m * 60 + Math.floor(unit(s.seed, Math.floor(k.x), Math.floor(k.t * 60), 81) * 40);
    if (k.lightning && unit(s.seed, Math.floor(k.x / 64), Math.floor(k.z / 64), Math.floor(k.t * 60), 82) < Chance.lightning.glowPerMinute) {
      out.push({ kind: 'lightning', t0: base, odds: lightningOdds(boat, k.heart), k });
    }
    if (k.great && k.t - lastFreak >= Chance.freak.apartMinutes && unit(s.seed, Math.floor(k.x / 64), Math.floor(k.z / 64), Math.floor(k.t * 60), 83) < Chance.freak.perMinute) {
      lastFreak = k.t;
      out.push({ kind: 'freak', t0: base, odds: freakOdds(unit(s.seed, Math.floor(k.x), Math.floor(k.t * 60), 84)), k });
    }
    if (Boats[boat].line && !k.over && !k.signs && unit(s.seed, Math.floor(k.x / 64), Math.floor(k.z / 64), Math.floor(k.t * 60), 85) < Chance.bite.perMinute[k.water]) {
      out.push({ kind: 'bite', t0: base, odds: biteOdds(k.water), water: k.water, k });
    }
  }
  return out;
}

export function run(c, crewKind) {
  const crew = Crews[crewKind];
  const { s, boat, minutes } = c;
  const kAt = sec => { const k = minutes[Math.max(0, Math.min(minutes.length - 1, Math.floor(sec / 60)))]; if (!k) throw new Error(`no minute at ${sec}`); return k; };
  const results = [];
  let busy = 0, waiting = -1, skipped = 0, delayed = 0, fish = 0, minutesLost = 0;
  const items = [
    ...fixedEvents(c, c.pools ?? []).map(e => ({ ...e, open: Math.max(0, e.t - e.lead) })),
    ...chanceCandidates(c).map(e => ({ ...e, open: e.t0 })),
    ...chafeTimeline(c, crew).map(e => ({ ...e, open: e.t })),
  ].sort((x, y) => x.open - y.open);
  for (const e of items) {
    const k = kAt(e.open);
    if (e.kind === 'chafe-fix') {
      busy = Math.max(busy, e.t) + Chance.chafe.act.work;
      results.push({ kind: 'chafe', chance: false, t: e.t + Chance.chafe.strandMinutes * 60, warning: Chance.chafe.strandMinutes * 60, readFor: Chance.chafe.strandMinutes * 60, acted: true, ready: true, inStorm: k.over, loss: loss({ minutes: 0.3 }), sev: 1, sign: Signs.chafe, what: Chance.chafe.act.what });
      continue;
    }
    if (e.t0 === undefined && e.kind !== 'chafe') {
      const r = respond(c, crew, e, busy, kAt(e.t));
      if (Number.isFinite(r.done)) busy = Math.max(busy, r.done);
      const l = harmFixed(c, e, r, crewKind);
      minutesLost += l.minutes;
      results.push({ kind: e.kind, chance: false, t: e.t, warning: Math.round(e.t - r.sign), readFor: Number.isFinite(r.seen) ? Math.max(0, Math.round(e.t - r.seen)) : 0, acted: Number.isFinite(r.done), ready: r.done <= e.t, inStorm: kAt(e.t).over, loss: l, sev: severity(l), sign: Signs[e.kind], what: e.act.what });
      continue;
    }
    let open = e.open;
    if (open < waiting) {
      if (e.kind !== 'chafe') { skipped++; continue; }
      open = waiting + 1; delayed++;
    }
    if (e.kind === 'chafe' && open + 5 > c.T) continue;
    const res = resolveChance(c, crew, e, open, busy, kAt, crewKind);
    busy = Math.max(busy, res.busy);
    waiting = res.settled;
    if (res.fish) fish++;
    minutesLost += res.loss.minutes;
    results.push({ kind: e.kind, chance: true, t: res.settled, open, odds: +res.odds.toFixed(3), warning: Math.round(res.settled - open), readFor: res.readFor, acted: res.acted, ready: res.ready, happened: res.happened, inStorm: k.over, loss: res.loss, sev: e.kind === 'bite' ? 0 : severity(res.loss), fish: res.fish, sign: Signs[e.kind], what: res.what });
  }
  const spans = results.filter(r => r.kind !== 'bite').map(r => [r.t - r.warning, r.t, r]);
  for (const [a0, a1, ra] of spans) ra.crowded = spans.some(([b0, b1, rb]) => rb !== ra && b0 < a1 && a0 < b1);
  return { boat, crewKind, crew: c.crew, T: c.T, results, skipped, delayed, fish, minutesLost, moments: results.filter(r => r.chance).length };
}

function resolveChance(c, crew, e, open, busy, kAt, crewKind) {
  const { s } = c;
  const k = kAt(open);
  const [x, z] = c.at(open);
  const h = hands(c, k);
  if (e.kind === 'lightning') {
    const settled = open + Chance.lightning.window;
    const seesIt = crew.sees !== 'never' && e.odds >= crew.actsOn;
    const need = c.boat === 'ship' ? Chance.lightning.act.hands : 1;
    const done = seesIt ? Math.max(open + crew.delay, busy) + Chance.lightning.act.work * Math.max(1, need / h.free) * h.slow : Infinity;
    const ready = done <= settled;
    const odds = ready ? e.odds * Chance.lightning.turnAway : e.odds;
    const happened = draw(s.seed, 'lightning', x, z, open) < odds;
    const l = !happened ? loss({ minutes: ready ? 0.5 : 0 }) : ready ? loss({ part: 'the mast split', minutes: 1 }) : loss({ part: 'the mast split, the sail torn', hurt: 1, minutes: 2 });
    return { settled, odds: e.odds, readFor: seesIt ? Math.max(0, Math.round(settled - open - crew.delay)) : 0, acted: seesIt, ready, happened, loss: l, busy: Number.isFinite(done) ? done : busy, what: Chance.lightning.act.what };
  }
  if (e.kind === 'freak') {
    const settled = open + Chance.freak.lead;
    const seesIt = crew.sees !== 'never';
    const seen = open + crew.delay;
    const turn = Boats[c.boat].turn;
    const ready = seesIt && seen + turn <= settled, half = seesIt && !ready && seen + turn / 2 <= settled;
    const happened = draw(s.seed, 'freak', x, z, open) < e.odds;
    const b = c.boat;
    let l = loss();
    if (happened) {
      if (ready) l = loss({ water: b === 'ship' ? 0.2 : 0.4, minutes: 1 });
      else if (half) l = loss({ water: b === 'ship' ? 0.35 : 0.6, minutes: 2, mend: true });
      else l = holed(c, crewKind, settled, b === 'raft' ? { hold: 1, hurt: 1, minutes: 2 } : b === 'canoe' ? { hold: 1, minutes: 2 } : { hold: 0.5, part: 'a mast', minutes: 2 });
    }
    return { settled, odds: e.odds, readFor: seesIt ? Math.max(0, settled - seen) : 0, acted: seesIt, ready, happened, loss: l, busy: seesIt ? seen + turn : busy, what: 'put her head to the sea and every hand hold on' };
  }
  if (e.kind === 'bite') {
    const settled = open + Chance.bite.window;
    const seen = crew.sees === 'first' ? open + crew.delay : crew.sees === 'plain' ? open + (Chance.bite.window - Chance.bite.plain) + crew.delay : Infinity;
    const at = Math.max(seen, busy) + (c.crew >= 3 ? 0 : Boats[c.boat].walk) + Chance.bite.grab;
    const ready = at <= settled;
    const happened = draw(s.seed, 'bite', x, z, open) < e.odds;
    return { settled, odds: e.odds, readFor: Number.isFinite(seen) ? Math.max(0, settled - seen) : 0, acted: Number.isFinite(seen), ready, happened, fish: happened && ready, loss: loss(), busy: ready ? at + 20 : busy, what: 'haul the line in' };
  }
  const cc = Chance.chafe;
  const seen = crew.sees === 'never' ? Infinity : open + crew.delay;
  const eased = Number.isFinite(seen) ? Math.max(seen, busy) + Boats[c.boat].walk + cc.act.work * Math.max(1, cc.act.hands / h.free) * h.slow : Infinity;
  let m = 1;
  for (;; m++) {
    const sec = open + m * 60;
    if (sec >= eased || sec >= c.T || kAt(sec).wind < 3) break;
    if (draw(s.seed, 'chafe', x, z, open, m) < cc.oddsPerMinute) {
      const storm = kAt(sec).over;
      const knot = cc.knot.work * Math.max(1, cc.knot.hands / h.free) * h.slow * (storm ? 2 : 1);
      return { settled: sec, odds: cc.oddsPerMinute, readFor: 0, acted: false, ready: false, happened: true, loss: loss({ minutes: (knot + 60) / 60, water: storm ? 0.25 : 0, mend: true }), busy: Math.max(busy, sec) + knot, what: 'catch the flogging line and knot it' };
    }
  }
  const settled = Math.min(c.T, Number.isFinite(eased) ? eased : open + m * 60);
  return { settled, odds: cc.oddsPerMinute, readFor: Number.isFinite(seen) ? Math.max(0, Math.round(open + 60 - seen)) : 0, acted: Number.isFinite(eased), ready: Number.isFinite(eased), happened: false, loss: loss({ minutes: Number.isFinite(eased) ? 0.3 : 0 }), busy: Number.isFinite(eased) ? eased : busy, what: cc.act.what };
}

export function underStorm(c) {
  for (const k of c.minutes) { k.over = true; k.signs = false; k.wind = 5; k.heart = 0.8; }
  return c;
}

export function simulate(s, { hours = 200, seed = 1, boats = Object.keys(Boats), crews = Object.keys(Crews), crewSize = null, storm = false } = {}) {
  const pools = whirlpools(s);
  const out = {};
  for (const boat of boats) {
    const legs = legsFor(s, boat);
    const runs = Object.fromEntries(crews.map(k => [k, []]));
    let sea = 0, i = 0, zones = { north: 0, south: 0, storm: 0, great: 0 };
    while (sea < hours * 3600) {
      const [a, b] = legs[Math.floor(unit(seed, i, 50) * legs.length)];
      const [from, to] = unit(seed, i, 52) < 0.5 ? [a, b] : [b, a];
      const start = unit(seed, i, 51) * Rules.dayMinutes * 365;
      const c = crossing(s, boat, from, to, start, crewSize ?? Boats[boat].crew);
      c.pools = pools;
      if (storm) underStorm(c);
      sea += c.T;
      for (const k of c.minutes) { if (k.north < Fixed.ice.band) zones.north++; if (k.south < Fixed.sand.band) zones.south++; if (k.over) zones.storm++; if (k.great) zones.great++; }
      for (const ck of crews) runs[ck].push(run(c, ck));
      i++;
    }
    out[boat] = { hours: sea / 3600, crossings: i, zones, runs, pools: pools.length };
  }
  return out;
}

export function summary(sim) {
  const rows = {};
  for (const [boat, r] of Object.entries(sim)) {
    rows[boat] = {};
    for (const [ck, list] of Object.entries(r.runs)) {
      const all = list.flatMap(x => x.results);
      const by = {};
      for (const e of all) {
        const k = (by[e.kind] ??= { n: 0, warn: 0, warnMin: Infinity, read: 0, ready: 0, harmed: 0, sev: 0, happened: 0, worst: 0, inStorm: 0, stormHarmed: 0, fish: 0, acted: 0, crowded: 0 });
        k.n++; k.warn += e.warning; k.warnMin = Math.min(k.warnMin, e.warning); k.read += e.readFor; k.sev += e.sev;
        if (e.ready) k.ready++;
        if (e.sev >= 2) k.harmed++;
        if (e.crowded) k.crowded++;
        if (e.happened) k.happened++;
        if (e.acted) k.acted++;
        if (e.fish) k.fish++;
        if (e.inStorm) { k.inStorm++; if (e.sev >= 2) k.stormHarmed++; }
        k.worst = Math.max(k.worst, e.sev);
      }
      const chance = all.filter(e => e.chance);
      rows[boat][ck] = {
        hours: r.hours, by,
        momentsAnHour: chance.length / r.hours,
        skippedAnHour: list.reduce((a, x) => a + x.skipped, 0) / r.hours,
        fishAnHour: list.reduce((a, x) => a + x.fish, 0) / r.hours,
        lostAnHour: list.reduce((a, x) => a + x.minutesLost, 0) / r.hours,
        worstChance: chance.reduce((a, e) => Math.max(a, e.sev), 0),
        worstFixed: all.filter(e => !e.chance).reduce((a, e) => Math.max(a, e.sev), 0),
        ended: all.filter(e => e.loss.ended).length,
        endedByChance: chance.filter(e => e.loss.ended).length,
        longestGap: longestGap(list),
      };
    }
  }
  return rows;
}

function longestGap(list) {
  let most = 0;
  for (const x of list) {
    let last = 0;
    for (const e of x.results.filter(r => r.chance)) { most = Math.max(most, e.open - last); last = e.t; }
  }
  return most / 60;
}
