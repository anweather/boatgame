// The combat prototype (B1): encounters a second at a time, fixed by the seed and never rolled (D2, D23, D24, D27): a hunter met ashore (a bear, a big cat, a griffin) by one to four sailors holding torches, spears, oars or nothing; a shark or a sea serpent at the boat; a raider boat in its own waters (flags, smoke, a horn), ramming and boarding; the ship's bow harpoon gun, and the ship fitted light and fast or with cannons, heavier and slower, loaded by players and hired hands; a holed boat's leaking against bailing; fire and wet on the cells of a deck. Harm is kept as the body and the boat show it (limping, a hand hanging, knocked down, overboard, washed up; holed, leaking, full of water). No page or Node code.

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

export const Held = {
  nothing: { name: 'bare hands', kg: 0.6, tip: 7, fear: 0, brace: false, sweep: true },
  torch: { name: 'a torch', kg: 1, tip: 8, fear: 0, fire: 1, brace: false, sweep: true },
  spear: { name: 'a spear', kg: 2, tip: 9, fear: 0.5, brace: true, sweep: false, pierce: 2, up: true },
  oar: { name: 'an oar', kg: 3.5, tip: 12, fear: 0.5, brace: true, sweep: true, fends: true },
  hook: { name: 'a boat hook', kg: 2, tip: 11, fear: 0.5, brace: true, sweep: true, fends: true, clears: true },
  harpoon: { name: 'a harpoon', kg: 2, tip: 8, fear: 0.5, brace: true, sweep: false, pierce: 2, throw: 20, up: true },
  club: { name: 'a club', kg: 2, tip: 11.5, fear: 0.5, brace: false, sweep: true },
};

export const Marks = { touch: 30, down: 150, hurtPer: 150, limp: 1, hand: 1.6, fall: 2.2, upHurt: 1.2 };
export const Push = { arm: 300, fendSeconds: 2 };
export const Bail = { bucket: 6.2, pump: 10, patchSeconds: 40, patchLeft: 0.15, capShare: 0.8 };
export const Hour = 50;

export function blow(kg, speed, pierce = 1) { return 0.5 * kg * speed * speed * pierce; }

export function strikeOf(name) { const h = Held[name]; return blow(h.kg, h.tip, h.pierce ?? 1); }

export function sailor(id, kit, seed, side = 0) {
  const hands = kit.split('+');
  return { id, side, hands, react: +(0.25 + unit(seed, 31, id, side) * 0.3).toFixed(2), hurt: 0, down: false, downAt: 0, helped: -1, overboard: false, washed: false, busy: 0, downs: 0 };
}

export function looks(s) {
  if (s.washed) return 'washed up';
  if (s.overboard) return 'in the water';
  if (s.down) return 'knocked down';
  if (s.hurt >= Marks.hand) return 'a hand hangs';
  if (s.hurt >= Marks.limp) return 'limping';
  return 'well';
}

export const up = s => !s.down && !s.overboard && !s.washed;
const weapon = s => s.hands.map(n => Held[n]).sort((a, b) => strikeOf2(b) - strikeOf2(a))[0] ?? Held.nothing;
const strikeOf2 = h => blow(h.kg, h.tip, h.pierce ?? 1) + (h.brace ? 1000 : 0);
const reactOf = s => s.react + (s.hurt >= Marks.limp ? 0.1 : 0);

export function hit(s, joules, t) {
  if (!up(s) || joules < Marks.touch) return 'nothing';
  if (joules >= Marks.down) s.hurt = Math.max(s.hurt, Marks.fall);
  else s.hurt += joules / Marks.hurtPer;
  if (s.hurt >= Marks.hand && s.hands.length && s.hurt < Marks.fall) {
    const dropped = s.hands.shift();
    if (!s.hands.length) s.hands = ['nothing'];
    if (dropped !== 'nothing') s.dropped = dropped;
  }
  if (s.hurt >= Marks.fall) { s.down = true; s.downAt = t; s.downs++; return 'knocked down'; }
  return looks(s);
}

export function harms(from, to, host = {}) {
  if (from === 'player' && to === 'player') return !!host.pvp;
  return true;
}

export function rise(crew, t, upAlone = 30, helpTakes = 2) {
  for (const s of crew) {
    if (!s.down || s.overboard || s.washed) continue;
    if (s.helped >= 0 && t >= s.helped) { s.down = false; s.hurt = Marks.upHurt; s.helped = -1; continue; }
    if (s.helped < 0 && t - s.downAt >= upAlone) { s.down = false; s.hurt = Marks.upHurt; continue; }
    if (s.helped < 0) {
      const mate = crew.find(m => m !== s && up(m) && m.busy <= t);
      if (mate) { mate.busy = t + helpTakes; s.helped = t + helpTakes; }
    }
  }
}

export const Hunters = {
  bear: { name: 'a bear', kg: 300, speed: 8, from: 8, swipe: blow(12, 7), resolve: 900, bold: 4, torch: 2, patience: 40, tries: 4, ambush: false, flies: false, awake: [6, 20], roams: 0.3, sign: 'claw marks high on the trunks, a strong musk, a dug-out log' },
  cat: { name: 'a big cat', kg: 60, speed: 12, from: 8, swipe: blow(4.5, 7.5), resolve: 300, bold: 2.4, torch: 2.5, patience: 25, tries: 3, ambush: true, flies: false, awake: [17, 7], roams: 0.4, sign: 'a goat carcass up in a fork, pugmarks in the stream mud, birds gone quiet' },
  griffin: { name: 'a griffin', kg: 220, speed: 15, from: 20, swipe: blow(8, 8), resolve: 700, bold: 5, torch: 0, patience: 30, tries: 5, ambush: false, flies: true, awake: [7, 18], roams: 0.25, sign: 'long barred feathers and cracked bones below the crags, a shadow wheeling' },
};

export const Errand = 600;
export const MaxWait = 300;

export function isAwake(h, hr) {
  const [a, b] = h.awake;
  return a < b ? hr >= a && hr < b : hr >= a || hr < b;
}

export function waitFor(h, hr) {
  let k = 0;
  while (isAwake(h, (hr + k) % 24) && k < 24) k++;
  return k * Hour;
}

export function hungerOf(h, seed) { return 0.7 + unit(seed, 5, h.name.length) * 0.6; }

export function ashore(o) {
  const { hunter, kit = 'torch', n = 2, mode = 'heedless', seed = 1, host = {}, upAlone = 30, helpTakes = 2 } = o;
  const h = Hunters[hunter];
  const crew = Array.from({ length: n }, (_, i) => sailor(i, Array.isArray(kit) ? kit[i % kit.length] : kit, seed));
  const hr = o.hour ?? 6 + Math.floor(unit(seed, 1) * 16);
  const awake = isAwake(h, hr);
  const roams = awake && unit(seed, 2, hunter.length) < h.roams;
  const night = hr >= 19 || hr < 6;
  const out = { hunter, kit: Array.isArray(kit) ? kit.join(',') : kit, n, mode, seed, hour: hr, seconds: Errand, met: false, result: 'passed', downs: 0, beaten: false, lost: 0, friendly: 0, friendlyDowns: 0, fight: 0, looks: [] };
  let prepared = false, sleeping = false;
  if (mode === 'reads') {
    if (!awake) { out.seconds += 60; out.result = 'went round it asleep'; return end(out, crew); }
    if (!roams) {
      const wait = waitFor(h, hr);
      if (wait <= MaxWait) { out.seconds += wait; out.result = 'waited for it to sleep'; }
      else { out.seconds += 120; out.result = 'went round its ground'; }
      return end(out, crew);
    }
    if (hungerOf(h, seed) < 1) { out.seconds += 90; out.result = 'it had fed: backed away from it'; out.met = true; return end(out, crew); }
    prepared = true;
  } else if (mode === 'heedless') {
    if (!awake && n < 3) return end(out, crew);
    if (!awake) out.woke = true;
  } else {
    prepared = true;
    sleeping = !awake;
    out.seconds += 120;
  }
  out.met = true;
  const f = meet(h, crew, { prepared, lit: prepared || night, sleeping, seed, host, upAlone, helpTakes });
  Object.assign(out, f);
  out.seconds += f.fight;
  return end(out, crew, upAlone);
}

function end(out, crew, upAlone = 30) {
  const longest = Math.max(0, ...crew.filter(s => s.down).map(s => upAlone - (out.fight - s.downAt)));
  out.seconds += longest;
  out.downs = crew.reduce((a, s) => a + s.downs, 0);
  out.looks = crew.map(looks).map(l => (l === 'knocked down' ? 'limping' : l));
  out.hurt = out.looks.filter(l => l !== 'well').length;
  return out;
}

function meet(h, crew, { prepared, lit, sleeping, seed, host, upAlone, helpTakes }) {
  let harm = 0, fear = 0, heldOff = 0, next = prepared ? 3 : 0, friendly = 0, friendlyDowns = 0, charges = 0;
  const hk = h.name.length;
  const hunger = hungerOf(h, seed);
  const bold = h.bold * hunger;
  if (sleeping) {
    for (const s of crew) harm += strikeOf(weapon(s) === Held.nothing ? 'nothing' : s.hands.find(x => Held[x] === weapon(s)));
    fear += 1;
  }
  for (let t = 0; t < 300; t++) {
    rise(crew, t, upAlone, helpTakes);
    const standing = crew.filter(up);
    if (!standing.length) return { fight: t, result: 'beaten', beaten: true, lost: 1, friendly, friendlyDowns, charges };
    if (harm >= h.resolve) return { fight: t, result: 'drove it off', friendly, friendlyDowns, charges };
    const torches = standing.reduce((a, s) => a + s.hands.filter(x => x === 'torch').length, 0);
    const levelled = standing.reduce((a, s) => a + s.hands.reduce((b, x) => b + Held[x].fear, 0), 0);
    const nerve = (lit ? torches * h.torch : 0) + levelled + 0.6 * (standing.length - 1) + fear;
    if (nerve >= bold) {
      heldOff++;
      if (heldOff >= h.patience) return { fight: t, result: 'held it off', friendly, friendlyDowns, charges };
      continue;
    }
    if (t < next) continue;
    if (charges >= h.tries) return { fight: t, result: 'it gave up', friendly, friendlyDowns, charges };
    charges++;
    next = t + 4 + Math.floor(unit(seed, 7, t, hk) * 4);
    const seen = !(h.ambush && !prepared && charges === 1);
    const window = h.from * (0.5 + unit(seed, 6, t, hk)) / h.speed;
    const line = crew.map((s, i) => ({ s, i })).filter(x => up(x.s));
    const guard = x => (weapon(x.s).brace ? 2 : 0) + (x.s.hands.includes('torch') && lit ? 1 : 0) - (x.i === 0 || x.i === crew.length - 1 ? 0.5 : 0) - (x.s.hurt >= Marks.limp ? 1 : 0) + unit(seed, 8, t, x.i) * 0.4;
    const target = (h.ambush && charges === 1 ? line[line.length - 1] : line.slice().sort((a, b) => guard(a) - guard(b))[0]);
    if (seen) {
      for (const x of line) {
        if (x === target || Math.abs(x.i - target.i) > 2 || x.s.busy > t) continue;
        const w = weapon(x.s);
        if (h.flies && !w.up) continue;
        if (reactOf(x.s) + 0.25 > window) continue;
        harm += blow(w.kg, w.tip, w.pierce ?? 1);
        fear += x.s.hands.includes('torch') && lit ? 1.5 : 0.5;
        if (w.sweep && x.i > target.i) {
          for (const y of line) {
            if (y.i <= target.i || y.i >= x.i) continue;
            friendly++;
            const e = blow(w.kg, w.tip) * 0.6;
            if (harms('player', 'player', host) && hit(y.s, e, t) === 'knocked down') friendlyDowns++;
          }
        }
      }
    }
    if (harm >= h.resolve) continue;
    const tw = weapon(target.s);
    const braced = seen && tw.brace && (!h.flies || tw.up) && reactOf(target.s) + 0.1 <= window;
    const strikes = seen && !braced && (!h.flies || tw.up) && reactOf(target.s) + 0.25 <= window;
    if (braced || strikes) { harm += blow(tw.kg, tw.tip, tw.pierce ?? 1); fear += 0.5; }
    if (harm >= h.resolve) continue;
    if (braced) { if (h.kg >= 150) hit(target.s, h.swipe * 0.5, t); }
    else hit(target.s, h.swipe, t);
  }
  return { fight: 300, result: 'it gave up', friendly, friendlyDowns, charges };
}

export const Boats = {
  raft: { name: 'the raft', kg: 820, speed: 2.2, hold: 0, rail: 2, pump: false },
  canoe: { name: 'the canoe', kg: 260, speed: 3.5, hold: 900, rail: 2, pump: false },
  ship: { name: 'the ship', kg: 6500, speed: 4.8, hold: 15000, rail: 4, pump: true, gun: true },
};

export function holeFrom(speed) { return speed <= 1.2 ? 0 : Math.min((speed - 1.2) * (speed - 1.2) * 0.5, 12); }

export function ram(rammer, rammed, closing, beamOn = true, fenders = 0) {
  const mR = rammer.kg, mT = rammed.kg;
  const v = Math.max(0, closing - fenders * Push.arm * Push.fendSeconds / mR);
  const felt = v * mR / (mR + mT) * (beamOn ? 1.6 : 1);
  const bow = v * mT / (mR + mT) * 0.5;
  return { closing: +v.toFixed(2), felt: +felt.toFixed(2), holed: +holeFrom(felt).toFixed(2), bowHoled: +holeFrom(bow).toFixed(2) };
}

export function bilge(o) {
  const { boat, holes, bailers, patchers = 0, seconds = 900, comeTo = 0, cap = true, crew = bailers + patchers } = o;
  const B = Boats[boat];
  if (!B.hold) return { full: false, water: 0, peak: 0, seconds: 0, steady: 0 };
  const rate = (B.pump ? Bail.pump : Bail.bucket);
  const top = Bail.capShare * Math.max(1, crew) * rate;
  let list = holes.slice();
  const total = list.reduce((a, b) => a + b, 0);
  if (cap && total > top) list = list.map(x => x * top / total);
  let water = 0, peak = 0, fullAt = -1;
  const patched = list.map(() => -1);
  for (let t = 0; t < seconds; t++) {
    const working = t >= comeTo;
    if (working && patchers > 0) {
      const slot = Math.floor((t - comeTo) / Bail.patchSeconds);
      for (let p = 0; p < patchers; p++) {
        const k = slot * patchers + p;
        const order = list.map((x, i) => i).sort((a, b) => list[b] - list[a]);
        if (k < order.length && (t - comeTo) % Bail.patchSeconds === Bail.patchSeconds - 1) patched[order[k]] = t;
      }
    }
    const inflow = list.reduce((a, x, i) => a + (patched[i] >= 0 ? x * Bail.patchLeft : x), 0);
    const out = working ? bailers * rate : 0;
    water = Math.max(0, water + inflow - (water > 0 || inflow > out ? out : 0));
    peak = Math.max(peak, water);
    if (water >= B.hold && fullAt < 0) { fullAt = t; break; }
  }
  const inflowEnd = list.reduce((a, x, i) => a + (patched[i] >= 0 ? x * Bail.patchLeft : x), 0);
  return { full: fullAt >= 0, fullAt, peak: Math.round(peak), share: +(peak / B.hold).toFixed(2), inflow: +list.reduce((a, b) => a + b, 0).toFixed(1), left: +inflowEnd.toFixed(1), keeps: +(bailers * rate).toFixed(1) };
}

export const Creatures = {
  shark: { name: 'a shark', kg: 300, speed: 6, resolve: 500, every: 8, passes: 5, seize: 0, sign: 'a fin circling, closer each turn, the fish on the line jerking', waters: 0 },
  serpent: { name: 'a sea serpent', kg: 4000, speed: 4, resolve: 6000, every: 14, passes: 4, seize: 10, ships: { raft: 0, canoe: 9, ship: 14 }, sign: 'the sea bulges and goes smooth, the birds lift off it, a dark shape under the swell', waters: 300 },
};

export const Gun = { kg: 5, speed: 40, range: 60, reload: 10, line: 60 };

export function atBoat(o) {
  const { creature, boat, n = 2, seed = 1, gun = false, kit = ['oar', 'hook', 'harpoon', 'oar'], upAlone = 30 } = o;
  let mode = o.mode ?? 'heeds';
  const C = Creatures[creature], B = Boats[boat];
  const crew = Array.from({ length: n }, (_, i) => sailor(i, kit[i % kit.length], seed, 1));
  const out = { creature, boat, n, mode, gun: gun && !!B.gun, seed, seconds: 0, result: 'passed', lost: 0, downs: 0, overboard: 0, washed: 0, shipped: 0, holed: 0, towed: 0, gunHits: 0, full: false };
  if (mode === 'heeds') {
    if (!C.seize) { out.result = 'hauled the line in, hands aboard'; return out; }
    const start = 120 + unit(seed, 3) * 160;
    const edge = C.waters + unit(seed, 4) * 200;
    const gain = C.speed - B.speed;
    const tEdge = edge / B.speed + 10;
    if (gain <= 0 || gain * tEdge < start) { out.result = 'sailed out of its waters'; out.seconds = Math.round(edge / B.speed * 0.5); return out; }
    out.caught = true;
    mode = 'fights';
  }
  let harm = 0, water = 0, seized = 0, ended = -1;
  if (out.gun && mode === 'fights') {
    for (let d = Gun.range, ready = 0; d > 0; d -= C.speed, ready--) if (ready <= 0) { harm += blow(Gun.kg, Gun.speed); ready = Gun.reload; out.gunHits++; if (harm >= C.resolve) break; }
    if (harm > 0) out.towed = C.seize ? 12 : 6;
  }
  const fights = mode === 'fights';
  for (let t = 0, pass = 0; t < 600; t++) {
    rise(crew, t, upAlone);
    if (harm >= C.resolve || (pass >= C.passes && seized === 0)) { out.result = harm >= C.resolve ? 'drove it off' : 'it gave up'; ended = t; break; }
    const standing = crew.filter(up);
    if (seized > 0) { water += C.ships[boat]; out.shipped += C.ships[boat]; seized--; }
    if (fights && (seized > 0 || t % C.every === 0)) {
      for (const s of standing) {
        if (s.busy > t) continue;
        const w = weapon(s);
        if (w.throw && seized === 0 && !s.thrown) { harm += blow(w.kg, w.throw, w.pierce ?? 1); s.thrown = true; s.busy = t + 3; continue; }
        harm += blow(w.kg, w.tip, w.pierce ?? 1);
        s.busy = t + 2;
      }
    }
    if (t % C.every !== 0 || seized > 0) continue;
    pass++;
    if (harm >= C.resolve) continue;
    const fenders = fights ? standing.filter(s => weapon(s).fends).length : 0;
    const dv = fenders * Push.arm / C.kg;
    if (C.seize) {
      seized = C.seize;
      if (fights && boat !== 'ship') {
        const striker = standing[Math.floor(unit(seed, 9, t) * Math.max(1, standing.length))];
        if (striker) { striker.overboard = true; out.overboard++; }
      }
    } else if (dv < 1) {
      out.holed += B.hold ? holeFrom(2.5 * C.kg / (C.kg + B.kg) * 1.6) : 0;
      if (!fights && out.lost === 0) { out.lost = 1; const hauler = standing[0]; if (hauler) hit(hauler, Marks.down, t); }
    }
  }
  out.seconds = (ended < 0 ? 600 : ended) + (out.gunHits ? (out.gunHits - 1) * Gun.reload + 1 : 0);
  out.full = B.hold > 0 && water > B.hold + n * Bail.bucket * out.seconds * 0.5;
  for (const s of crew) {
    if (!s.overboard) continue;
    s.overboard = false;
    out.seconds += crew.some(up) ? 6 : 20;
    if (out.full) { s.washed = true; out.washed++; }
  }
  out.downs = crew.reduce((a, s) => a + s.downs, 0);
  out.looks = crew.map(looks);
  out.mode = o.mode ?? 'heeds';
  return out;
}

export const Raiders = {
  canoe: { name: 'a raider canoe', boat: 'canoe', kg: 260 + 3 * 80, crew: 3, kit: ['club', 'club', 'hook'], speed: 3.8, breakAt: 5, fearDown: 2 },
  ship: { name: 'a raider ship', boat: 'ship', kg: 6500 + 8 * 80, crew: 8, kit: ['club', 'club', 'hook', 'oar'], speed: 4.8, spread: 0.8, breakAt: 6, fearDown: 4 },
};

export const Cannon = { kg: 400, hands: 2, reload: 40, reloadAlone: 80, reach: { canoe: 150, ship: 250 }, holes: { canoe: 6, ship: 2.5 } };

export function fitted(guns = 0, lost = null, kgPerGun = Cannon.kg) {
  const kg = Boats.ship.kg + guns * kgPerGun;
  const speed = lost === null ? Boats.ship.speed * Math.cbrt(Boats.ship.kg / kg) : Boats.ship.speed - lost;
  return { guns, kg, speed: +speed.toFixed(2), lost: +(Boats.ship.speed - speed).toFixed(2) };
}

export const Signs = { smoke: 10000, flags: 6000, horn: 'when they push off', sighted: [150, 600] };

export function raiders(o) {
  const { raider = 'canoe', boat = 'ship', n = 4, mode = 'fight', seed = 1, gun = boat === 'ship', cannon = false, cap = true, host = {}, kit = ['oar', 'hook', 'oar', 'hook'], upAlone = 30, hired = 0, reloadAlone = Cannon.reloadAlone } = o;
  const R0 = Raiders[raider], Bs = Boats[boat];
  const R = R0.spread ? { ...R0, speed: +(R0.speed - R0.spread / 2 + unit(seed, 6) * R0.spread).toFixed(2), breakAt: +(R0.breakAt - 1.5 + unit(seed, 7) * 3).toFixed(1) } : R0;
  const guns = boat === 'ship' ? (o.guns ?? (cannon ? 4 : 0)) : 0;
  const fit = boat === 'ship' ? (o.fit ?? fitted(guns, o.lost ?? null)) : null;
  const B = fit ? { ...Bs, speed: fit.speed, kg: fit.kg } : Bs;
  const us = Array.from({ length: n + hired }, (_, i) => ({ ...sailor(i, i < n ? kit[i % kit.length] : 'hook', seed, 0), hired: i >= n }));
  const them = Array.from({ length: R.crew }, (_, i) => sailor(i, R.kit[i % R.kit.length], seed, 2));
  const ourKg = B.kg + (n + hired) * 80;
  const out = { raider, boat, n, hired, guns, speed: B.speed, raiderSpeed: R.speed, mode, seed, gun: gun && !!B.gun, cannon: guns > 0, seconds: 0, result: '', downs: 0, overboard: 0, washed: 0, lost: 0, holed: 0, theirHoles: 0, boarded: false, full: false, fullNoCap: false, ram: null };
  const inside = 500 + unit(seed, 1) * 2500;
  const narrows = unit(seed, 2) < 0.25;
  const sightedAt = Signs.sighted[0] + unit(seed, 3) * (Signs.sighted[1] - Signs.sighted[0]);
  if (mode === 'keepout') {
    if (!narrows) { out.seconds = Math.round(2000 / B.speed); out.result = 'kept clear (read the flags)'; return out; }
    out.seconds = Math.round((2 + unit(seed, 4) * 8) * Hour); out.result = 'slipped past at night'; return out;
  }
  if (mode === 'turn') {
    const gain = R.speed - B.speed;
    const tEdge = inside / B.speed + 8;
    if (gain <= 0 || gain * tEdge < sightedAt) { out.seconds = Math.round(tEdge); out.result = 'turned at the horn and got away'; return out; }
    out.caught = true;
    out.seconds = Math.round(sightedAt / gain);
  }
  const closing = mode === 'turn' ? R.speed - B.speed + 0.8 : R.speed * 0.8;
  let gap = 250, t = 0, theirHoles = 0, pins = 0, reload = 0;
  const aboard = n + hired;
  const gunner = out.gun && (guns === 0 || aboard >= 2) ? us[0] : null;
  const helm = mode === 'turn' ? 1 : 0;
  const hands = Math.max(0, aboard - (gunner ? 1 : 0) - helm);
  const bearing = guns > 0 ? Math.ceil(guns / 2) : 0;
  const gunCrew = Array.from({ length: bearing }, (_, g) => Math.floor(hands / bearing) + (g < hands % bearing ? 1 : 0));
  const readyAt = gunCrew.map(() => 0);
  out.manned = gunCrew.filter(c => c > 0).length;
  out.shots = 0;
  while (gap > 0 && t < 400) {
    for (let g = 0; g < bearing; g++) {
      if (t < readyAt[g] || gap > Cannon.reach[R.boat]) continue;
      theirHoles += Cannon.holes[R.boat];
      out.shots++;
      readyAt[g] = gunCrew[g] >= Cannon.hands ? t + Cannon.reload : gunCrew[g] === 1 ? t + reloadAlone : Infinity;
    }
    if (gunner && gap <= 60 && reload <= 0) {
      const range = R.boat === 'ship' ? 60 : 40;
      if (gap <= range) { theirHoles += R.boat === 'ship' ? 0.3 : 2.5; pins++; reload = 10; t += 6; }
    }
    reload--;
    gap -= closing;
    t++;
    if (theirHoles >= R.breakAt) { out.seconds += t; out.theirHoles = +theirHoles.toFixed(1); out.pins = pins; out.result = 'drove them off before they closed'; return out; }
  }
  out.pins = pins;
  out.theirHoles = +theirHoles.toFixed(1);
  const rail = us.filter(s => s !== gunner);
  const fenders = rail.filter(s => weapon(s).fends).slice(0, B.rail).length;
  const holes = [];
  if (R.kg >= 0.4 * ourKg) {
    const beamOn = mode !== 'turn' && unit(seed, 5) < 0.5;
    const r = ram({ kg: R.kg }, { kg: ourKg }, Math.min(4, closing + 0.6), beamOn, fenders);
    out.ram = r;
    if (r.holed > 0 && B.hold) holes.push(r.holed);
    if (!B.hold && r.felt > 1.2) { const s = us[us.length - 1]; s.overboard = true; out.overboard++; }
  } else {
    const hooks = rail.filter(s => weapon(s).clears).length;
    const tries = 3;
    let held = false;
    for (let k = 0; k < tries && !held; k++) {
      t += 6;
      const grapples = 2;
      if (grapples > hooks * 1.5) held = true;
    }
    if (!held) { out.seconds += t; out.result = 'fended them off at the rail'; return out; }
  }
  out.boarded = true;
  let fight = 0;
  for (; fight < 180; fight++) {
    rise(us, fight, upAlone);
    rise(them, fight, upAlone);
    const ours = us.filter(up), theirs = them.filter(up);
    if (!ours.length) break;
    if (them.filter(s => !up(s)).length >= R.fearDown || !theirs.length) break;
    swing(theirs, ours, fight, seed, out, true);
    swing(ours, theirs, fight, seed + 101, out, false);
  }
  out.seconds += t + fight;
  const beaten = !us.some(up);
  out.result = beaten ? 'beaten: they took the strongbox' : 'drove the boarders off';
  if (beaten) { out.lost = 1; if (B.hold) holes.push(3); }
  for (const s of us) {
    if (!s.overboard) continue;
    if (us.some(m => up(m) || (m.down && !m.overboard))) { s.overboard = false; s.down = false; out.seconds += 6; }
    else { s.washed = true; out.washed++; }
  }
  const able = us.filter(s => !s.washed).length;
  out.washedPlayers = us.filter(s => s.washed && !s.hired).length;
  const comeTo = beaten ? upAlone : 0;
  out.holed = +holes.reduce((a, b) => a + b, 0).toFixed(1);
  const patchers = able >= 2 && holes.length ? 1 : 0;
  const withCap = bilge({ boat, holes, bailers: Math.max(0, able - patchers), patchers, comeTo, cap, crew: n + hired });
  const noCap = bilge({ boat, holes, bailers: Math.max(0, able - patchers), patchers, comeTo, cap: false, crew: n + hired });
  out.full = withCap.full;
  out.fullNoCap = noCap.full;
  out.peak = withCap.share;
  out.downs = us.reduce((a, s) => a + s.downs, 0);
  out.looks = us.map(looks);
  out.boat_looks = holes.length ? (withCap.full ? 'full of water' : 'holed, leaking, bailed') : 'sound';
  return out;
}

function swing(attackers, defenders, t, seed, out, raidersSwing) {
  if (!defenders.length) return;
  const on = new Map(), parried = new Set();
  attackers.forEach((a, k) => {
    if ((t + a.id) % 2 !== 0 || a.busy > t) return;
    const d = defenders[k % defenders.length];
    if (!up(d) || (on.get(d) ?? 0) >= 2) return;
    on.set(d, (on.get(d) ?? 0) + 1);
    const aw = weapon(a), dw = weapon(d);
    if (dw.brace && !parried.has(d) && reactOf(d) <= reactOf(a) + 0.05) { parried.add(d); d.busy = t + 1; return; }
    const r = hit(d, blow(aw.kg, aw.tip, aw.pierce ?? 1), t);
    if (r === 'knocked down' && unit(seed, 13, t, d.id) < 0.25) { d.overboard = true; if (raidersSwing) out.overboard++; }
  });
}

export const Fire = { notice: 10, bucket: 8, burns: 30, ignite: [6, 12, 24] };

export function deck(o) {
  const { boat = 'canoe', wet = 0, buckets = 1, seconds = 300, spray = 0, rain = false, start = 'middle', seed = 1 } = o;
  const walk = { raft: 2, canoe: 3, ship: 8 }[boat];
  const [W, H] = { raft: [6, 4], canoe: [10, 2], ship: [30, 8] }[boat];
  const ignite = [...Fire.ignite, Infinity];
  const cells = Array.from({ length: W * H }, () => ({ wet, heat: 0, burn: 0, charred: false }));
  const at = (x, y) => (x >= 0 && y >= 0 && x < W && y < H ? cells[y * W + x] : null);
  const sx = start === 'bow' ? 0 : Math.floor(W / 2), sy = Math.floor(H / 2);
  at(sx, sy).burn = Fire.burns;
  at(sx, sy).wet = 0;
  let peak = 0, outAt = -1;
  for (let t = 0; t < seconds; t++) {
    if (spray && t % 20 === 0) for (let x = 0; x < W; x++) { const c = at(x, 0); if (!c.burn) c.wet = Math.min(3, c.wet + spray); }
    if (rain && t % 30 === 0) for (const c of cells) if (!c.burn) c.wet = Math.min(3, c.wet + 1);
    if (t % 120 === 119 && !rain) for (const c of cells) if (c.wet > 0 && c.wet < 3) c.wet--;
    const burning = [];
    for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) if (at(x, y).burn > 0) burning.push([x, y]);
    for (const [x, y] of burning) {
      for (const [dx, dy] of [[1, 0], [-1, 0], [0, 1], [0, -1]]) {
        const c = at(x + dx, y + dy);
        if (!c || c.burn || c.charred) continue;
        c.heat += dx === 1 ? 2 : 1;
        if (c.heat >= ignite[c.wet]) { if (c.wet > 0) { c.wet--; c.heat = 0; } else c.burn = Fire.burns; }
      }
    }
    for (const [x, y] of burning) { const c = at(x, y); c.burn--; if (c.burn === 0) c.charred = true; }
    for (let b = 0; b < buckets; b++) {
      if (t < Fire.notice + walk || (t - Fire.notice - walk + b * 3) % Fire.bucket !== 0) continue;
      const fire = cells.map((c, i) => [c, i]).filter(([c]) => c.burn > 0);
      if (!fire.length) break;
      const [, i] = fire[(b * 7 + Math.floor(unit(seed, t, b) * fire.length)) % fire.length];
      const x = i % W, y = Math.floor(i / W);
      for (const [dx, dy] of [[0, 0], [1, 0], [0, 1], [1, 1]]) { const c = at(x + dx, y + dy); if (c) { c.burn = 0; c.heat = 0; c.wet = 3; } }
    }
    const now = cells.filter(c => c.burn > 0).length;
    peak = Math.max(peak, now);
    if (now === 0) { outAt = t; break; }
  }
  const charred = cells.filter(c => c.charred).length;
  return { boat, wet, buckets, cells: W * H, peak, charred, out: outAt >= 0, outAt, leaks: +(charred * 0.5).toFixed(1), share: +(charred / (W * H)).toFixed(2) };
}
