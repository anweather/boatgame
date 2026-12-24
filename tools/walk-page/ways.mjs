// The people of a made town given somewhere to be, against what is drawn and before it is sent: those who stand are set on the floor under them and the lonely brought beside each other; those who go are walked, by the page's own body (page/body.js), along the nearest of the town's ways, there on its right and back on its other side, as far as nothing stops them, and one who gets nowhere stands. Who looks like whom is chosen so that neighbours differ. lifeOf(town, folk said by the maker, the people's looks) is what the page's life.js plays.
import { Body, Solid } from './page/body.js';

const Company = 2.3, Fetch = 14, Apart = 0.92, Longest = 46, Least = 6, Step = 0.07, Every = 0.4, Alike = 9, Fewest = 26;
const Goes = { Walk: 1, Carry: 1, Pole: 1, Run: 1 }, Sits = { Sit: 1, Swing: 1, Mend: 1 };
export const Kinds = ['stand', 'sit', 'floor', 'squat', 'work', 'play', 'swim', 'keep', 'walk', 'carry', 'run'];
const unit = (n, salt) => {
  let h = Math.imul(n + 1, 374761393) ^ Math.imul(salt + 7, 668265263);
  h = Math.imul(h ^ (h >>> 13), 1274126177);
  return ((h ^ (h >>> 16)) >>> 0) / 4294967296;
};
const flat = (a, b) => Math.hypot(a[0] - b[0], a[2] - b[2]);

export function groundIn(town) {
  const solid = new Solid(town), body = new Body(solid, town.facts.water);
  body.ready = (x = body.at[0], z = body.at[2]) => {
    for (const c of solid.near(x, z, 2)) if (!c.solid) solid.put(c, [town.lay(c, 0), town.lay(c, 0, true)]);
  };
  return body;
}

export function nearest(line, x, z) {
  let best = { off: Infinity }, run = 0;
  for (let i = 2; i < line.length; i += 2) {
    const ax = line[i - 2], az = line[i - 1], dx = line[i] - ax, dz = line[i + 1] - az, long = Math.hypot(dx, dz), u = Math.max(0, Math.min(1, ((x - ax) * dx + (z - az) * dz) / Math.max(1e-6, long * long))), off = Math.hypot(ax + dx * u - x, az + dz * u - z);
    if (off < best.off) best = { off, along: run + u * long };
    run += long;
  }
  return { ...best, long: run };
}

export function pointAt(line, along) {
  for (let i = 2; ; i += 2) {
    const dx = line[i] - line[i - 2], dz = line[i + 1] - line[i - 1], long = Math.hypot(dx, dz) || 1e-6;
    if (along <= long || i + 2 >= line.length) {
      const u = Math.max(0, Math.min(1, along / long));
      return [line[i - 2] + dx * u, line[i - 1] + dz * u, dx / long, dz / long];
    }
    along -= long;
  }
}

export function walkedBy(body, from, line, along, sign, side, stood, most) {
  body.at = [...from];
  body.up = 0;
  body.stands = true;
  body.swims = false;
  body.ready();
  const out = [[...body.at]];
  let gone = 0, stuck = 0, off = 0;
  for (let s = along; gone < most; ) {
    if (off < 0.8) s += sign * Step;
    if (s < 0 || s > nearest(line, 0, 0).long) break;
    const [px, pz, hx, hz] = pointAt(line, s), ease = Math.min(1, gone / 2), tx = px + hz * side * sign * ease, tz = pz - hx * side * sign * ease;
    let dx = tx - body.at[0], dz = tz - body.at[2];
    for (const p of stood) {
      if (Math.abs(p[1] - body.at[1]) > 1.5) continue;
      const ax = body.at[0] - p[0], az = body.at[2] - p[2], d = Math.hypot(ax, az);
      if (d < 0.75 && d > 1e-3) {
        dx += (ax / d) * (0.75 - d) * 0.5;
        dz += (az / d) * (0.75 - d) * 0.5;
      }
    }
    const far = Math.hypot(dx, dz), k = Math.min(1, (Step * 1.6) / Math.max(far, 1e-6)), was = [...body.at];
    body.ready();
    body.step(1 / 20, dx * k, dz * k, false);
    if (body.swims || !body.stands || was[1] - body.at[1] > 0.6) break;
    off = far;
    stuck = flat(body.at, was) < 0.02 || far > 4 ? stuck + 1 : 0;
    if (stuck > 12) break;
    gone += flat(body.at, was);
    if (flat(body.at, out.at(-1)) >= Every) out.push([...body.at]);
  }
  while (out.length > 1 && stuck > 12 && out.length > 3 && flat(out.at(-1), out.at(-3)) < Every * 1.2) out.pop();
  return out;
}

function smoothed(loop) {
  const n = loop.length;
  return loop.map((p, i) => {
    const a = loop[(i + n - 1) % n], b = loop[(i + 1) % n];
    return [(a[0] + p[0] * 2 + b[0]) / 4, p[1], (a[2] + p[2] * 2 + b[2]) / 4];
  });
}

export function castOf(town, said, cast, looks) {
  const body = groundIn(town), water = town.facts.water, life = {}, r = (v) => Math.round(v * 100) / 100, faults = [];
  const floorAt = (x, z, up, near = 0.6) => {
    body.ready(x, z);
    return Math.max(body.floor(x, z, up + near), town.heightAt(x, z));
  };
  const lookOf = (name, child, old, taken, n) => {
    if (looks.who?.[n]) return 0;
    const fit = looks.looks.map((l, i) => i).filter((i) => (name ? looks.builds[looks.looks[i].build] === name : looks.looks[i].child === !!child && (child || !!looks.looks[i].old === !!old)));
    if (!fit.length) throw new Error(`nobody looks like ${name}`);
    return fit.sort((a, b) => (taken.get(a) ?? 0) - (taken.get(b) ?? 0))[0];
  };
  const placed = (c) => {
    if (!cast.frame || c.ashore) return c;
    const { at: o, turn } = cast.frame, a = (turn * Math.PI) / 180, W = (p) => (p.length > 2 ? [o[0] + p[0] * Math.cos(a) + p[2] * Math.sin(a), o[1] + p[1], o[2] - p[0] * Math.sin(a) + p[2] * Math.cos(a)] : p);
    return { ...c, at: W(c.at), t: (c.t ?? 0) + turn, ...(c.path ? { path: c.path.map(W) } : {}), ...(c.rope ? { rope: W(c.rope) } : {}) };
  };
  for (const hour of ['noon', 'dusk']) {
    const taken = new Map(), circles = new Map();
    life[hour] = cast[hour].map(placed).map((c, i) => {
      const own = said?.[hour]?.find((p) => p.number + 1 === c.n) ?? {}, kind = c.kind ?? { Sit: 'sit', Swing: 'sit', Mend: 'sit', Floor: 'floor', Squat: 'squat', Work: 'work', Play: 'play', Swim: 'swim', Walk: 'walk', Run: 'run', Carry: 'carry' }[own.pose] ?? 'stand', tall = c.tall ?? own.tall ?? 1.68, child = c.child ?? tall < 1.45;
      const look = lookOf(c.look, child, c.old ?? own.old, taken, c.n), given = c.at ?? own.at, [x, z] = [given[0], given.at(-1)], up = given.length > 2 ? given[1] : Math.max(town.heightAt(x, z), water) + 0.5;
      taken.set(look, (taken.get(look) ?? 0) + 1);
      let y = floorAt(x, z, up), seat;
      if (kind === 'swim') y = water - 1.25;
      if (kind === 'sit' && !c.floor) {
        const t = ((c.t ?? own.turn ?? 0) * Math.PI) / 180, under = floorAt(x + Math.sin(t) * 0.42, z + Math.cos(t) * 0.42, up - 0.1, 0.05);
        seat = up - under > 0.15 && up - under < 0.85 ? up - under : 0.42;
        y = up - seat;
      }
      if (kind === 'stand' || kind === 'work') {
        const held = body.held(x, y, z);
        if (held.deep > 0.12) faults.push(`${hour} ${c.who ?? c.n} stands in something by ${held.deep.toFixed(2)} m`);
      }
      if (Math.abs(y - up) > 1.2 && kind !== 'swim') faults.push(`${hour} ${c.who ?? c.n} is ${(y - up).toFixed(1)} m off where they were set`);
      let path;
      if (c.path) {
        const at = [];
        let high = y;
        const line = c.path.map((p) => (p.length > 2 ? [p[0], p[2], p[1]] : p));
        for (let k = 1; k < line.length; k++) {
          const [a, b] = [line[k - 1], line[k]], n = Math.max(1, Math.round(Math.hypot(b[0] - a[0], b[1] - a[1]) / 0.4));
          for (let q = k > 1 ? 1 : 0; q <= n; q++) {
            const px = a[0] + ((b[0] - a[0]) * q) / n, pz = a[1] + ((b[1] - a[1]) * q) / n;
            high = floorAt(px, pz, high, 0.5);
            const held = body.held(px, high, pz);
            if (held.deep > 0.14) faults.push(`${hour} ${c.who ?? c.n} walks into something at ${px.toFixed(1)}, ${pz.toFixed(1)}`);
            at.push([held.deep > 0.02 ? held.x : px, high, held.deep > 0.02 ? held.z : pz]);
          }
        }
        path = c.round ? at : [...at, ...at.slice(1, -1).reverse()];
      }
      let later;
      if (c.evening) {
        const e = c.evening, at = [], [ex, ez] = [e.at[0], e.at.at(-1)], eup = e.at.length > 2 ? e.at[1] : Math.max(town.heightAt(ex, ez), water) + 0.15;
        let high = y;
        for (let k = 1; k < e.path.length; k++) {
          const [a, b] = [e.path[k - 1], e.path[k]], n = Math.max(1, Math.round(Math.hypot(b[0] - a[0], b[1] - a[1]) / 0.5));
          for (let q = k > 1 ? 1 : 0; q <= n; q++) {
            const px = a[0] + ((b[0] - a[0]) * q) / n, pz = a[1] + ((b[1] - a[1]) * q) / n;
            high = floorAt(px, pz, Math.max(town.heightAt(px, pz), water), 0.4);
            const held = body.held(px, high, pz);
            if (held.deep > 0.14) faults.push(`${hour} ${c.who ?? c.n} walks into something of an evening at ${px.toFixed(1)}, ${pz.toFixed(1)}`);
            at.push([held.deep > 0.02 ? held.x : px, high, held.deep > 0.02 ? held.z : pz]);
          }
        }
        let ey = floorAt(ex, ez, eup, 0.1), es;
        if (e.kind === 'sit') {
          const t = (e.t * Math.PI) / 180, under = floorAt(ex + Math.sin(t) * 0.42, ez + Math.cos(t) * 0.42, eup - 0.1, 0.05);
          es = eup - under > 0.15 && eup - under < 0.85 ? eup - under : 0.42;
          ey = eup - es;
        }
        if (body.held(ex, ey, ez).deep > 0.14 && e.kind !== 'sit') faults.push(`${hour} ${c.who ?? c.n} sits in something of an evening`);
        circles.set(e.with, circles.get(e.with) ?? circles.size);
        later = { f: e.goes, k: Kinds.indexOf(e.kind), at: [ex, ey, ez].map(r), t: r((e.t * Math.PI) / 180), c: circles.get(e.with), a: e.acts, ...(es ? { s: r(es) } : {}), p: at.flatMap((q, k) => q.map((v, d) => Math.round(v * 100) - (k ? Math.round(at[k - 1][d] * 100) : 0))) };
      }
      if (c.with) circles.set(c.with, circles.get(c.with) ?? circles.size);
      return {
        k: Kinds.indexOf(path && kind !== 'run' && kind !== 'carry' ? 'walk' : kind), n: c.n, l: look, at: [x, y, z].map(r), t: r(((c.t ?? own.turn ?? 0) * Math.PI) / 180), z: looks.who?.[c.n] ? looks.who[c.n].z : r(child ? tall / 1.24 : tall / 1.68),
        ...(seat ? { s: r(seat) } : {}), ...(c.with ? { c: circles.get(c.with) } : {}), ...(c.acts ? { a: c.acts } : {}), ...(c.goes ? { g: c.goes } : {}), ...(c.pace ? { w: c.pace } : {}), ...(c.back ? { b: c.back } : {}), ...(c.over ? { o: c.over } : {}), ...(c.rope ? { r: c.rope } : {}), ...(later ? { e: later } : {}),
        ...(path ? { p: path.flatMap((q, k) => q.map((v, d) => Math.round(v * 100) - (k ? Math.round(path[k - 1][d] * 100) : 0))) } : {}),
      };
    });
    life[`${hour}Said`] = `${life[hour].length} people, ${life[hour].filter((p) => p.p).length} on their way, each placed by hand`;
  }
  if (faults.length) console.log(`cast: ${town.facts.key}: ${faults.join('\n      ')}`);
  return life;
}

export function lifeOf(town, said, looks, fewest = Fewest) {
  const body = groundIn(town), solid = body.solid, life = {}, water = town.facts.water;
  const clear = (x, y, z) => {
    body.ready(x, z);
    return body.held(x, y, z).deep < 0.02;
  };
  for (const hour of ['noon', 'dusk']) {
    const all = [], goes = [];
    said[hour].forEach((p, i) => {
      const child = p.tall < 1.45, one = { i, n: (p.number || i) + 1, child, old: p.old, cloth: p.cloth, turn: (p.turn * Math.PI) / 180, at: [...p.at] }, [x, y, z] = p.at;
      body.ready(x, z);
      if (p.pose === 'Swim') return void all.push({ ...one, kind: 'swim', at: [x, water - 1.25, z] });
      if (Sits[p.pose]) {
        const fx = x + Math.sin(one.turn) * 0.42, fz = z + Math.cos(one.turn) * 0.42, floor = body.floor(fx, fz, y - 0.12), seat = y - floor;
        return void all.push({ ...one, kind: 'sit', seat: seat > 0.15 && seat < 0.72 ? seat : 0.42, at: [x, seat > 0.15 && seat < 0.72 ? floor : y - 0.42, z] });
      }
      const floor = body.floor(x, z, y + 0.45);
      if (Math.abs(floor - y) < 0.6) one.at[1] = floor;
      if (Goes[p.pose]) return void goes.push({ ...one, kind: p.pose === 'Walk' ? 'walk' : p.pose === 'Run' ? 'run' : 'carry' });
      const h = body.held(x, one.at[1], z);
      if (h.deep > 0.09 || !(y - floor < 2.2)) return;
      one.at[1] = floor;
      if (h.deep > 0.02 || flat(one.at, [h.x, 0, h.z]) > 0.01) Object.assign(one, { at: [h.x, one.at[1], h.z] });
      all.push({ ...one, kind: p.pose === 'Floor' ? 'floor' : p.pose === 'Squat' ? 'squat' : p.pose === 'Work' ? 'work' : p.pose === 'Play' ? 'play' : p.pose === 'Give' || p.pose === 'Wave' || p.pose === 'Reach' ? 'keep' : child ? 'play' : 'stand' });
    });
    const alleys = said.ways.filter((w) => nearest(w.line, 0, 0).long > 10), sum = alleys.reduce((n, w) => n + nearest(w.line, 0, 0).long, 0);
    const met = (k, salt) => {
      let left = unit(k, salt) * sum;
      for (const w of alleys) {
        const long = nearest(w.line, 0, 0).long;
        if (left < long) return { w, at: pointAt(w.line, left) };
        left -= long;
      }
      return { w: alleys[0], at: pointAt(alleys[0].line, 1) };
    };
    const floorAt = (x, z) => {
      body.ready(x, z);
      const g = Math.max(town.heightAt(x, z), water - 0.5);
      return [g + 7, g + 3.5, g + 1.2].map((y) => body.floor(x, z, y)).find((y) => y > water + 0.1 && clear(x, y, z));
    };
    const few = alleys.length ? Math.max(0, fewest - goes.length) : 0;
    for (let k = 0, made = 0; made < few && k < few * 5; k++) {
      const { at: [x, z] } = met(k + 900, 31), y = floorAt(x, z);
      if (y === undefined) continue;
      made++;
      goes.push({ i: 1000 + k, n: 900 + k, child: unit(k, 41) < 0.18, old: false, turn: 0, at: [x, y, z], kind: unit(k, 42) < 0.25 ? 'carry' : 'walk' });
    }
    for (let k = 0, made = all.length; alleys.length && made < fewest && k < 90; k++) {
      const { w, at: [x, z, hx, hz] } = met(k + 700, 51), side = (unit(k, 52) < 0.5 ? -1 : 1) * Math.max(0.2, w.half - 0.45), px = x + hz * side, pz = z - hx * side, y = floorAt(px, pz);
      if (y === undefined || all.some((o) => flat(o.at, [px, y, pz]) < 3)) continue;
      made++;
      all.push({ i: 2000 + k, n: 700 + k, child: unit(k, 53) < 0.2, old: unit(k, 54) < 0.12, turn: Math.atan2(-hz * side, hx * side), at: [px, y, pz], kind: 'stand' });
    }
    const posted = [...all], stood = posted.map((p) => p.at);
    let failed = 0;
    for (const g of goes) {
      const near = said.ways.map((w) => ({ w, ...nearest(w.line, g.at[0], g.at[2]) })).filter((w) => w.long > Least && w.off < w.w.half + 2.5).sort((a, b) => a.off - a.w.half - (b.off - b.w.half));
      const crowd = goes.filter((o) => flat(o.at, g.at) < 11).length, most = crowd > 4 ? 13 + 9 * unit(g.n, 8) : Longest;
      let path = null;
      for (const { w, along } of near.slice(0, 3)) {
        const side = Math.max(0, Math.min(w.half - 0.3, w.half * (0.3 + 0.3 * unit(g.n, 3)))), on = walkedBy(body, g.at, w.line, along, 1, side, stood, most / 2), end = on.at(-1), back = walkedBy(body, end, w.line, nearest(w.line, end[0], end[2]).along, -1, side, stood, most), last = back.at(-1), home = walkedBy(body, last, w.line, nearest(w.line, last[0], last[2]).along, 1, side, stood, flat(last, g.at) + 1.5);
        let cut = home.length, best = 1.2;
        home.forEach((p, k) => {
          const d = flat(p, g.at);
          if (d < best && Math.abs(p[1] - g.at[1]) < 0.5) [best, cut] = [d, k];
        });
        if (cut === home.length) {
          let close = -1, d0 = 1.6;
          back.forEach((p, k) => {
            const d = flat(p, g.at);
            if (k > 6 && d < d0 && Math.abs(p[1] - g.at[1]) < 0.4) [d0, close] = [d, k];
          });
          if (close < 0) continue;
          back.length = close + 1;
          cut = 0;
        }
        const loop = [...on, ...back.slice(1), ...home.slice(1, cut)];
        let long = 0;
        loop.forEach((p, k) => (long += flat(p, loop[(k + 1) % loop.length])));
        if (long > Least * 1.6 && (!path || long > path.long)) path = { loop: smoothed(loop), long };
        if (path && path.long > most * 0.8) break;
      }
      if (path) all.push({ ...g, path: path.loop, long: path.long });
      else {
        failed++;
        body.ready(g.at[0], g.at[2]);
        const spot = body.held(g.at[0], g.at[1], g.at[2]);
        if (spot.deep > 0.09 || g.at[1] - body.floor(g.at[0], g.at[2], g.at[1] + 0.3) > 0.3) continue;
        posted.push({ ...g, at: [spot.x, g.at[1], spot.z], kind: g.child ? 'play' : 'stand' });
        all.push(posted.at(-1));
      }
    }
    const lone = posted.filter((p) => p.kind === 'stand' && !posted.some((o) => o !== p && flat(o.at, p.at) < Company && Math.abs(o.at[1] - p.at[1]) < 1));
    while (lone.length > 1) {
      const a = lone.shift(), with_ = [a];
      for (const b of [...lone].sort((p, q) => flat(p.at, a.at) - flat(q.at, a.at)).slice(0, a.n % 3 === 0 ? 2 : 1)) {
        if (flat(a.at, b.at) > Fetch || Math.abs(a.at[1] - b.at[1]) > 2) break;
        for (let k = 0; k < 12; k++) {
          const turn = a.turn + (Math.PI / 6) * ((k + 1) >> 1) * (k % 2 ? 1 : -1), x = a.at[0] + Math.sin(turn) * Apart, z = a.at[2] + Math.cos(turn) * Apart;
          body.ready(x, z);
          const y = body.floor(x, z, a.at[1] + 0.3);
          if (Math.abs(y - a.at[1]) > 0.22 || !clear(x, y, z) || with_.slice(1).some((o) => Math.hypot(o.at[0] - x, o.at[2] - z) < 0.8)) continue;
          b.at = [x, y, z];
          with_.push(b);
          lone.splice(lone.indexOf(b), 1);
          break;
        }
      }
      if (with_.length < 2) continue;
      const mid = [0, 1, 2].map((c) => with_.reduce((s, o) => s + o.at[c], 0) / with_.length);
      for (const o of with_) o.turn = Math.atan2(mid[0] - o.at[0], mid[2] - o.at[2]);
    }
    const circle = posted.map((_, i) => i), root = (i) => (circle[i] === i ? i : (circle[i] = root(circle[i])));
    posted.forEach((a, i) => posted.forEach((b, j) => {
      if (j > i && a.kind !== 'swim' && b.kind !== 'swim' && flat(a.at, b.at) < 1.9 && Math.abs(a.at[1] - b.at[1]) < 0.8) circle[root(i)] = root(j);
    }));
    posted.forEach((p, i) => (p.circle = root(i)));
    const placed = [], used = new Map(), eldest = (l) => l.old ?? /^old/.test(looks.builds[l.build]);
    for (const p of all) {
      let best = 0, most = -1;
      looks.looks.forEach((l, k) => {
        if (l.child !== p.child || (!p.child && eldest(l) !== !!p.old)) return;
        let near = Alike;
        for (const o of placed) if (looks.looks[o.look].build === l.build) near = Math.min(near, flat(o.at, p.at));
        const score = near - (used.get(k) ?? 0) * 0.4 + unit(p.n, 20 + k) * 0.8;
        if (score > most) [best, most] = [k, score];
      });
      p.look = best;
      used.set(best, (used.get(best) ?? 0) + 1);
      placed.push(p);
    }
    const r = (v) => Math.round(v * 100) / 100;
    life[hour] = all.map((p) => ({
      k: Kinds.indexOf(p.kind), n: p.n, l: p.look, at: p.at.map(r), t: r(p.turn), ...(p.seat ? { s: r(p.seat) } : {}), ...(p.path ? { p: p.path.flatMap((q, i) => q.map((v, c) => Math.round(v * 100) - (i ? Math.round(p.path[i - 1][c] * 100) : 0))) } : {}), ...(p.circle !== undefined ? { c: p.circle } : {}), ...(p.cloth && !looks.own ? { d: p.cloth.map((v) => Math.round(v * 255)) } : {}),
    }));
    life[`${hour}Said`] = `${all.length} people, ${all.filter((p) => p.path).length} on their way, ${failed} of ${goes.length} got nowhere`;
  }
  return life;
}
