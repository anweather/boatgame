// The navigation prototype (N1, finding your way): on the island maker's world (tools/loop/out/loop.json), a crew holds a heading by an aid (nothing, the swell, two swells, the sun, the pole star, a found compass), reckons where it is from heading and time, sees peaks over the curve of the world, fixes its place by bearings to charted peaks, and draws a chart; and in fog, what it hears against its own boat's noise, and how much warning a fog bank gives.

export const Air = { clear: 60000, damp: 18000 };
export const Sight = { noticed: Math.log(5), widest: 0.0017, trees: 16, nearMetres: 50 };
export const Sky = { day: 1200, latitude: 15, cloudShare: 0.3, cloudBlock: 180, sunUp: 3, sunBoardLow: 5, sunBoardHigh: 70, starNight: -12, daylight: -4 };
export const Boats = {
  raft: { name: 'the raft', speed: 1.7, eye: 2.5 },
  canoe: { name: 'the canoe', speed: 2.6, eye: 2.5 },
  ship: { name: 'the ship', speed: 4, eye: 5 },
};
export const LegBoat = { 5: 'raft', 15: 'canoe', 40: 'ship' };

export const Aids = {
  none: { name: 'nothing (the wind and the feel of the sea)' },
  swell: { name: 'the swell' },
  twoNovice: { name: 'two swells, not yet learned' },
  twoLearned: { name: 'two swells, learned' },
  sunEye: { name: 'the sun by the hour, by eye' },
  sunBoard: { name: 'the sun board (shadow on a marked disc)' },
  star: { name: 'the pole star at night' },
  sky: { name: 'sun board by day, pole star by night' },
  compass: { name: 'a found compass' },
};

export const Errors = {
  wind: { bias: 15, wander: 20, stretch: 300 },
  swell: { start: 4, fromSky: 2, wander: 6, stretch: 120, turn: 8, turnPeriod: 7200 },
  twoSwells: { wander: 7, mixFrom: 0.6, angleLeast: 50, angleMost: 130 },
  sunEye: { hourError: 0.75, wander: 5, stretch: 60 },
  sunBoard: { bias: 2, wander: 3, stretch: 60 },
  star: { bias: 1, wander: 2, stretch: 60 },
  compass: { bias: 2, wander: 2, stretch: 60 },
  leeway: 3, speed: 0.1, bearing: 1.5, distanceByEye: 0.3,
};

const rad = Math.PI / 180;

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

export function gauss(...keys) {
  const a = Math.max(unit(...keys, 1), 1e-12), b = unit(...keys, 2);
  return Math.sqrt(-2 * Math.log(a)) * Math.cos(2 * Math.PI * b);
}

export const turn = a => ((a % 360) + 540) % 360 - 180;
export const toward = b => [Math.sin(b * rad), Math.cos(b * rad)];
export const median = xs => { const s = [...xs].sort((a, b) => a - b); return s.length ? s[Math.floor(s.length / 2)] : NaN; };
export const percentile = (xs, p) => { const s = [...xs].sort((a, b) => a - b); return s.length ? s[Math.min(s.length - 1, Math.floor(s.length * p))] : NaN; };

export function world(json, radius = json.worldRadius) {
  const islands = json.islands.map(i => ({
    id: i.id, name: i.name, x: i.x, z: i.z, peak: i.peak, sea: i.sea, coast: i.coast,
    top: Math.max(2, i.peak + (i.canopy > 0 ? Sight.trees : 0)),
    shore: Math.max(20, i.coast.reduce((a, b) => a + b, 0) / i.coast.length),
    far: i.far.map(f => f.to),
  }));
  return { around: json.around, west: json.west, south: json.south, northSouth: json.northSouth, radius, islands, home: json.home };
}

export function offset(w, ax, az, bx, bz) {
  let dx = bx - ax;
  dx -= w.around * Math.round(dx / w.around);
  return [dx, bz - az];
}

export function bearing(w, ax, az, bx, bz) {
  const [dx, dz] = offset(w, ax, az, bx, bz);
  return ((Math.atan2(dx, dz) / rad) + 360) % 360;
}

export function distance(w, ax, az, bx, bz) {
  const [dx, dz] = offset(w, ax, az, bx, bz);
  return Math.hypot(dx, dz);
}

export function coastToward(isl, b) {
  const k = Math.round((((b % 360) + 360) % 360) / (360 / isl.coast.length)) % isl.coast.length;
  return isl.coast[k];
}

export function fromShore(w, x, z, isl) {
  const d = distance(w, isl.x, isl.z, x, z);
  return d - coastToward(isl, bearing(w, isl.x, isl.z, x, z));
}

export function seen(w, x, z, eye, isl, reach = Air.clear) {
  const d = fromShore(w, x, z, isl);
  if (d < Sight.nearMetres) return true;
  if (d > Math.sqrt(2 * w.radius * eye) + Math.sqrt(2 * w.radius * isl.top)) return false;
  if (d > reach * Sight.noticed) return false;
  return (2 * isl.shore) / d >= Sight.widest;
}

export function seenRange(radius, eye, top, reach = Air.clear) {
  return Math.min(Math.sqrt(2 * radius * eye) + Math.sqrt(2 * radius * top), reach * Sight.noticed);
}

export function within(w, x, z, metres) {
  return w.islands.filter(i => distance(w, x, z, i.x, i.z) < metres + i.shore);
}

export function sun(hour, declination = 0, latitude = Sky.latitude) {
  const H = (hour - 12) * 15 * rad, d = declination * rad, f = latitude * rad;
  const alt = Math.asin(Math.sin(f) * Math.sin(d) + Math.cos(f) * Math.cos(d) * Math.cos(H)) / rad;
  const az = ((Math.atan2(-Math.cos(d) * Math.sin(H), Math.sin(d) * Math.cos(f) - Math.cos(d) * Math.cos(H) * Math.sin(f)) / rad) + 360) % 360;
  return { alt, az };
}

export function skyAt(seed, t, t0, declination) {
  const clock = t0 + t;
  const hour = 24 * ((clock / Sky.day) % 1);
  const s = sun(hour, declination);
  const clouded = unit(seed, 31, Math.floor(clock / Sky.cloudBlock)) < Sky.cloudShare;
  return { hour, day: Math.floor(clock / Sky.day), alt: s.alt, az: s.az, clouded, light: s.alt > Sky.daylight };
}

export function helm(aid, seed, legSeconds) {
  const E = Errors;
  const wander = (sigma, stretch, key, t) => gauss(seed, key, Math.floor(t / stretch)) * sigma;
  const swellTurn = t => E.swell.turn * Math.sin((2 * Math.PI * t) / E.swell.turnPeriod + 2 * Math.PI * unit(seed, 51));
  let calibratedAt = 0, calibration = gauss(seed, 52) * E.swell.start, mixed = 0;
  const second = 0.3 + 0.6 * unit(seed, 71);
  const mixAt = unit(seed, 72) * legSeconds;
  const mixAngle = (E.twoSwells.angleLeast + (E.twoSwells.angleMost - E.twoSwells.angleLeast) * unit(seed, 73)) * (unit(seed, 74) < 0.5 ? -1 : 1);
  const bySwell = (t, wanderSigma) => calibration + swellTurn(t) - swellTurn(calibratedAt) + wander(wanderSigma, E.swell.stretch, 53, t);
  const skyFix = (t, err) => { calibratedAt = t; calibration = err + gauss(seed, 54, Math.floor(t / 60)) * E.swell.fromSky; return err; };
  return (t, sky) => {
    if (aid === 'none') return { ref: 'wind', err: gauss(seed, 61) * E.wind.bias + wander(E.wind.wander, E.wind.stretch, 62, t) };
    if (aid === 'compass') return { ref: 'compass', err: gauss(seed, 63) * E.compass.bias + wander(E.compass.wander, E.compass.stretch, 64, t) };
    if (aid === 'twoNovice') {
      if (second > E.twoSwells.mixFrom && t >= mixAt) mixed = mixAngle;
      return { ref: mixed ? 'the other swell' : 'swell', err: bySwell(t, E.twoSwells.wander) + mixed };
    }
    if (aid === 'twoLearned') return { ref: 'swell', err: bySwell(t, E.twoSwells.wander) };
    const clear = !sky.clouded;
    if (clear && (aid === 'sunEye') && sky.alt > Sky.sunUp) {
      const e = gauss(seed, 81, sky.day) * E.sunEye.hourError;
      const s = sun(sky.hour + e, sky.declination);
      return { ref: 'sun', err: skyFix(t, turn(s.az - sky.az) + wander(E.sunEye.wander, E.sunEye.stretch, 82, t)) };
    }
    if (clear && (aid === 'sunBoard' || aid === 'sky') && sky.alt > Sky.sunBoardLow && sky.alt < Sky.sunBoardHigh)
      return { ref: 'sun board', err: skyFix(t, gauss(seed, 83, sky.day) * E.sunBoard.bias + wander(E.sunBoard.wander, E.sunBoard.stretch, 84, t)) };
    if (clear && (aid === 'star' || aid === 'sky') && sky.alt < Sky.starNight)
      return { ref: 'pole star', err: skyFix(t, gauss(seed, 85, sky.day) * E.star.bias + wander(E.star.wander, E.star.stretch, 86, t)) };
    return { ref: 'swell', err: bySwell(t, E.swell.wander) };
  };
}

function fix(w, P, marks, err, seed, k) {
  let best = null;
  for (let a = 0; a < marks.length; a++) for (let b = a + 1; b < marks.length; b++) {
    const s = Math.abs(Math.sin((marks[a].b - marks[b].b) * rad));
    if (s > 0.5 && (!best || s > best.s)) best = { s, A: marks[a], B: marks[b] };
  }
  if (!best) return null;
  const read = m => m.b + err + gauss(seed, 21, k, m.isl.id) * Errors.bearing;
  const [ax, az] = offset(w, P[0], P[1], best.A.isl.x, best.A.isl.z);
  const [bx, bz] = offset(w, P[0], P[1], best.B.isl.x, best.B.isl.z);
  const [u1x, u1z] = toward(read(best.A)), [u2x, u2z] = toward(read(best.B));
  const det = u1x * -u2z - -u2x * u1z;
  if (Math.abs(det) < 1e-6) return null;
  const rx = ax - bx, rz = az - bz;
  const s1 = (rx * -u2z - -u2x * rz) / det;
  return [P[0] + ax - s1 * u1x, P[1] + az - s1 * u1z];
}

export function summitSees(w, isl, reach = Air.clear) {
  const near = within(w, isl.x, isl.z, 60000);
  return near.filter(o => o !== isl && seen(w, isl.x, isl.z, Math.max(isl.peak, 2.5), o, reach)).map(o => o.id);
}

export function leg(w, from, to, aid, o = {}) {
  const boat = Boats[o.boat ?? 'canoe'], v = boat.speed, dt = o.dt ?? 30, seed = o.seed ?? 1, reach = o.reach ?? Air.clear;
  const total = distance(w, from.x, from.z, to.x, to.z);
  const out = bearing(w, from.x, from.z, to.x, to.z);
  const [ox, oz] = toward(out);
  const startOff = coastToward(from, out) + 50;
  const P = [from.x + ox * startOff, from.z + oz * startOff], B = [...P];
  const legSeconds = total / v;
  const t0 = unit(seed, 3) * Sky.day, declination = (unit(seed, 4) * 2 - 1) * 20;
  const steer = helm(aid, seed, legSeconds);
  const speedErr = gauss(seed, 11) * Errors.speed, leeway = gauss(seed, 12) * Errors.leeway;
  const sights = o.sights !== false;
  const candidates = sights ? within(w, from.x, from.z, total + 60000) : [];
  const known = new Set(o.fixes ? [from.id, to.id, ...summitSees(w, from, reach)] : []);
  const look = Math.max(250, total / 40);
  const track = [];
  let travelled = 0, nextLook = 0, lookedByDay = 0, blind = 0, run = 0, longestBlind = 0, found = -1, fixes = 0, lastFix = -Infinity, k = 0;
  const refs = {};
  for (let t = 0; t < legSeconds * 3; t += dt, k++) {
    if (distance(w, B[0], B[1], to.x, to.z) < Math.max(to.shore, 100)) break;
    const sky = { ...skyAt(seed, t, t0, declination), declination };
    const psi = bearing(w, B[0], B[1], to.x, to.z);
    const h = steer(t, sky);
    refs[h.ref] = (refs[h.ref] ?? 0) + 1;
    const [tx, tz] = toward(psi + h.err + leeway), [bx, bz] = toward(psi);
    P[0] += v * dt * tx; P[1] += v * dt * tz;
    B[0] += v * (1 + speedErr) * dt * bx; B[1] += v * (1 + speedErr) * dt * bz;
    travelled += v * dt;
    if (o.track) track.push({ t, x: P[0], z: P[1], bx: B[0], bz: B[1], ref: h.ref, err: h.err + leeway });
    if (!sights || travelled < nextLook) continue;
    nextLook += look;
    if (!sky.light) continue;
    lookedByDay++;
    const inSight = candidates.filter(i => seen(w, P[0], P[1], boat.eye, i, reach));
    if (inSight.length === 0) { blind++; run += look; longestBlind = Math.max(longestBlind, run); } else run = 0;
    if (inSight.includes(to)) {
      found = travelled;
      const ahead = bearing(w, P[0], P[1], to.x, to.z), run = Math.max(0, fromShore(w, P[0], P[1], to));
      const [ax, az] = toward(ahead), [rx, rz] = toward(ahead - h.err - leeway);
      P[0] += ax * run; P[1] += az * run;
      B[0] += rx * run * (1 + speedErr); B[1] += rz * run * (1 + speedErr);
      if (o.track) track.push({ t: t + run / v, x: P[0], z: P[1], bx: B[0], bz: B[1], ref: h.ref, err: h.err + leeway });
      break;
    }
    if (o.fixes && travelled - lastFix > 2000) {
      const marks = inSight.filter(i => known.has(i.id)).map(isl => ({ isl, b: bearing(w, P[0], P[1], isl.x, isl.z) }));
      const at = fix(w, P, marks, h.err + leeway, seed, k);
      if (at) { B[0] = at[0]; B[1] = at[1]; fixes++; lastFix = travelled; }
    }
  }
  const landedSees = found < 0 && sights && seen(w, P[0], P[1], boat.eye, to, reach);
  const miss = found >= 0 || landedSees ? 0 : Math.max(0, fromShore(w, P[0], P[1], to));
  return {
    from: from.id, to: to.id, km: total / 1000, found: found >= 0 || landedSees, foundAtKm: found >= 0 ? found / 1000 : null,
    miss, reckoningMiss: distance(w, P[0], P[1], B[0], B[1]), blindShare: lookedByDay ? blind / lookedByDay : 0,
    longestBlindKm: longestBlind / 1000, fixes, refs, track, end: [...P], believed: [...B],
  };
}

export function openWater(w, a, b, km) {
  const [dx, dz] = offset(w, a.x, a.z, b.x, b.z);
  const mx = a.x + dx / 2, mz = a.z + dz / 2;
  return within(w, mx, mz, km * 500).every(i => i === a || i === b || fromShore(w, mx, mz, i) > km * 300);
}

export function pairs(w, km, count = 100, seed = 1, open = false) {
  const order = w.islands.map(i => ({ i, u: unit(seed, 5, i.id) })).sort((a, b) => a.u - b.u).map(x => x.i);
  const out = [];
  for (const a of order) {
    if (out.length >= count) break;
    let best = null;
    for (const b of w.islands) {
      if (b === a) continue;
      const d = distance(w, a.x, a.z, b.x, b.z) / 1000;
      if (d < km * 0.85 || d > km * 1.15) continue;
      if (open && !openWater(w, a, b, km)) continue;
      const u = unit(seed, 6, a.id, b.id);
      if (!best || u < best.u) best = { b, u };
    }
    if (best) out.push([a, best.b]);
  }
  return out;
}

export function legs(w, km, aid, o = {}) {
  const ps = pairs(w, km, o.count ?? 100, o.seed ?? 1, o.open);
  return ps.map(([a, b], n) => leg(w, a, b, aid, { ...o, boat: o.boat ?? LegBoat[km] ?? 'canoe', seed: (o.seed ?? 1) * 1000 + n }));
}

export function summary(results) {
  const reck = results.map(r => r.reckoningMiss / 1000);
  const misses = results.filter(r => !r.found).map(r => r.miss / 1000);
  return {
    n: results.length,
    reckoningMedianKm: median(reck), reckoningP90Km: percentile(reck, 0.9),
    found: results.filter(r => r.found).length / results.length,
    missMedianKm: misses.length ? median(misses) : 0,
    blindShare: results.reduce((a, r) => a + r.blindShare, 0) / results.length,
    blindLegs: results.filter(r => r.longestBlindKm > 0).length / results.length,
    fixes: results.reduce((a, r) => a + r.fixes, 0) / results.length,
  };
}

export function census(w, eye, reach = Air.clear, n = 1500, seed = 7) {
  const out = [];
  for (let k = 0; out.length < n && k < n * 4; k++) {
    const x = w.west + unit(seed, k, 1) * w.around, z = w.south + unit(seed, k, 2) * w.northSouth;
    const near = within(w, x, z, 80000);
    if (near.some(i => fromShore(w, x, z, i) < 200)) continue;
    let nearest = null, nd = Infinity;
    for (const i of near) { const d = distance(w, x, z, i.x, i.z); if (d < nd) { nd = d; nearest = i; } }
    const sea = nearest && nd < 6000 ? nearest.sea : 'Open';
    out.push({ x, z, sea, count: near.filter(i => seen(w, x, z, eye, i, reach)).length });
  }
  return out;
}

export function censusSummary(points) {
  const by = sea => points.filter(p => !sea || p.sea === sea).map(p => p.count);
  const one = xs => ({ n: xs.length, none: xs.filter(c => c === 0).length / Math.max(1, xs.length), median: median(xs) });
  return { all: one(by()), Open: one(by('Open')), Scattered: one(by('Scattered')), Archipelago: one(by('Archipelago')) };
}

export const Chart = {
  crossing: 30,
  summitRead: { none: 15, swell: 5, twoNovice: 6, twoLearned: 5, sunEye: 6, sunBoard: 3, star: 2, sky: 3, compass: 2 },
};

export function plot(lines) {
  let a = 0, b = 0, c = 0, rx = 0, rz = 0, least = Infinity, most = -Infinity;
  const first = lines[0];
  for (const l of lines) {
    const [ux, uz] = toward(l.b);
    const nx = -uz, nz = ux, px = l.x - first.x, pz = l.z - first.z;
    a += nx * nx; b += nx * nz; c += nz * nz;
    const dot = nx * px + nz * pz;
    rx += nx * dot; rz += nz * dot;
    const rel = turn(l.b - first.b);
    least = Math.min(least, rel); most = Math.max(most, rel);
  }
  const spread = most - least, det = a * c - b * b;
  if (spread >= Chart.crossing && Math.abs(det) > 1e-9) return { x: first.x + (c * rx - b * rz) / det, z: first.z + (a * rz - b * rx) / det, spread };
  const n = lines.length;
  let x = 0, z = 0;
  for (const l of lines) { const [ux, uz] = toward(l.b); x += l.x + ux * l.d; z += l.z + uz * l.d; }
  return { x: x / n, z: z / n, spread };
}

export function voyage(w, aid, o = {}) {
  const seed = o.seed ?? 1, legsMost = o.legs ?? 12, boat = Boats[o.boat ?? 'canoe'], reach = o.reach ?? Air.clear;
  const home = w.islands[w.home];
  const chart = new Map([[home.id, { x: home.x, z: home.z, lines: [], visited: true, legs: 0 }]]);
  const visited = new Set([home.id]);
  let at = home, believedAt = [home.x, home.z], legsDone = 0;
  const sightFrom = (P, B, eye, err, k) => {
    for (const isl of within(w, P[0], P[1], 60000)) {
      if (isl === at || !seen(w, P[0], P[1], eye, isl, reach)) continue;
      const b = bearing(w, P[0], P[1], isl.x, isl.z) + err + gauss(seed, 41, k, isl.id) * Errors.bearing;
      const d = distance(w, P[0], P[1], isl.x, isl.z) * Math.max(0.3, 1 + gauss(seed, 42, k, isl.id) * Errors.distanceByEye);
      const c = chart.get(isl.id) ?? { lines: [], visited: false, legs: legsDone };
      if (!chart.has(isl.id)) chart.set(isl.id, c);
      if (c.visited) continue;
      c.lines.push({ x: B[0], z: B[1], b, d });
      Object.assign(c, plot(c.lines));
    }
  };
  sightFrom([home.x, home.z], [home.x, home.z], Math.max(home.peak, 2.5), gauss(seed, 43) * 2, -1);
  const closing = [];
  for (let n = 0; n <= legsMost; n++) {
    let next = null;
    if (n === legsMost) next = home;
    else {
      let best = Infinity;
      for (const [id, c] of chart) {
        if (visited.has(id)) continue;
        const d = Math.hypot(c.x - believedAt[0], c.z - believedAt[1]);
        if (d < best) { best = d; next = w.islands[id]; }
      }
    }
    if (!next) break;
    const r = leg(w, at, next, aid, { boat: o.boat ?? 'canoe', seed: seed * 97 + n, reach, fixes: false, sights: true, track: true });
    const ended = r.track.length ? r.track[r.track.length - 1] : { x: at.x, z: at.z, bx: believedAt[0], bz: believedAt[1] };
    const shift = [believedAt[0] - at.x, believedAt[1] - at.z];
    for (let k = 0; k < r.track.length; k += 20) {
      const s = r.track[k];
      const sky = skyAt(seed * 97 + n, s.t, unit(seed * 97 + n, 3) * Sky.day, 0);
      if (sky.light) sightFrom([s.x, s.z], [s.bx + shift[0], s.bz + shift[1]], boat.eye, s.err, n * 1000 + k);
    }
    const believed = [ended.bx + shift[0], ended.bz + shift[1]];
    if (!r.found) { legsDone++; at = w.islands[next.id]; believedAt = believed; visited.add(next.id); continue; }
    const c = chart.get(next.id);
    if (next === home) closing.push(Math.hypot(believed[0] - home.x, believed[1] - home.z));
    if (c && !c.visited) { const crossed = c.spread >= Chart.crossing; c.x = crossed ? (c.x + believed[0]) / 2 : believed[0]; c.z = crossed ? (c.z + believed[1]) / 2 : believed[1]; c.visited = true; c.legs = legsDone + 1; }
    else if (!c) chart.set(next.id, { x: believed[0], z: believed[1], lines: [], visited: true, legs: legsDone + 1 });
    const cc = chart.get(next.id);
    believedAt = next === home ? [home.x, home.z] : [cc.x, cc.z];
    if (o.climbs && next !== home) sightFrom([next.x, next.z], believedAt, Math.max(next.peak, 2.5), gauss(seed, 45, n) * Chart.summitRead[aid], -100 - n);
    visited.add(next.id);
    at = next;
    legsDone++;
  }
  const errors = [...chart].filter(([id]) => id !== home.id).map(([id, c]) => {
    const t = w.islands[id];
    return { id, visited: c.visited, legs: c.legs, km: distance(w, c.x, c.z, t.x, t.z) / 1000, fromHomeKm: distance(w, home.x, home.z, t.x, t.z) / 1000 };
  });
  return { chart, errors, closingKm: closing.length ? closing[0] / 1000 : null, legs: legsDone };
}

export const Sound = {
  sources: {
    horn: { name: 'a crew mate\'s voice through the horn', at1m: 95 },
    bell: { name: 'the dock\'s bell, struck', at1m: 105 },
    voices: { name: 'the village\'s voices and work', at1m: 70 },
    fire: { name: 'the village\'s fire crackling', at1m: 55 },
    surfSwell: { name: 'surf on the reef in the swell (1.2 m)', at10m: 75, line: 300 },
    surfCalm: { name: 'surf on the reef in near calm (0.4 m)', at10m: 65, line: 300 },
  },
  noise: {
    breeze: { name: 'sailing in a fresh breeze', level: 60 },
    fogAir: { name: 'sailing in fog\'s light air', level: 48 },
    quiet: { name: 'drifting or paddling quietly in fog', level: 40 },
  },
  absorbPer100m: 0.3, heard: -3, steer: 3, sigmaSteer: 10, sigmaHeard: 25,
  game: { surfUnder: [29, 38], surfAt: 150, hornOver: 8.2, hornAt: 100, fireAt: 300 },
};

export function soundLevel(key, d) {
  const s = Sound.sources[key], m = Math.max(d, 1);
  const absorb = (Sound.absorbPer100m * m) / 100;
  if (s.line) {
    const near = s.at10m - 10 * Math.log10(Math.max(m, 10) / 10);
    if (m <= s.line) return near - absorb;
    return s.at10m - 10 * Math.log10(s.line / 10) - 20 * Math.log10(m / s.line) - absorb;
  }
  return s.at1m - 20 * Math.log10(m) - absorb;
}

export function soundRange(key, noise, over) {
  const N = Sound.noise[noise].level;
  let lo = 1, hi = 20000;
  if (soundLevel(key, lo) - N < over) return 0;
  if (soundLevel(key, hi) - N >= over) return hi;
  for (let i = 0; i < 60; i++) { const mid = (lo + hi) / 2; if (soundLevel(key, mid) - N >= over) lo = mid; else hi = mid; }
  return lo;
}

export function homeBySound(key, startMetres, noise, o = {}) {
  const seed = o.seed ?? 1, v = Boats[o.boat ?? 'raft'].speed, dt = 15, limit = o.seconds ?? 600, fogSee = o.fogSee ?? 40;
  const N = Sound.noise[noise].level;
  const a = unit(seed, 91) * 2 * Math.PI;
  let x = Math.sin(a) * startMetres, z = Math.cos(a) * startMetres, heading = unit(seed, 92) * 360;
  const isSurf = key.startsWith('surf');
  const shoreAt = (px, pz) => isSurf ? Math.abs(Math.hypot(px, pz) - (o.reefRadius ?? 0)) : Math.hypot(px, pz);
  for (let t = 0; t <= limit; t += dt) {
    const d = shoreAt(x, z);
    if (d <= fogSee) return { found: true, seconds: t };
    const snr = soundLevel(key, d) - N;
    if (snr >= Sound.heard) {
      const sigma = snr >= Sound.steer ? Sound.sigmaSteer : Sound.sigmaHeard;
      const truth = Math.atan2(-x, -z) / rad;
      const inward = isSurf && Math.hypot(x, z) < (o.reefRadius ?? 0) ? truth + 180 : truth;
      heading = inward + gauss(seed, 93, t) * sigma;
    }
    const [ux, uz] = toward(heading);
    x += ux * v * dt; z += uz * v * dt;
  }
  return { found: false, seconds: limit };
}

export const FogBank = {
  heights: [20, 50],
  todaySeenMetres: 1000, todayGrows: 12, todaySignMinutes: 4, todayHazeShare: 2 / 3,
  greyContrastReach: 12000, lastsLeast: 3, lastsMost: 10,
};

export function bankWarning(radius, eye, height, bankSpeed, boatAway = 0) {
  const seenAt = Math.min(Math.sqrt(2 * radius * eye) + Math.sqrt(2 * radius * height), FogBank.greyContrastReach);
  const closing = bankSpeed - boatAway;
  return { seenKm: seenAt / 1000, minutes: closing > 0 ? seenAt / closing / 60 : Infinity, thicknessForLastsKm: [FogBank.lastsLeast, FogBank.lastsMost].map(m => (m * 60 * bankSpeed) / 1000) };
}
