// Finds a way through a made town for the page's own body (page/body.js), with no browser: opens the town's files from the made page, and searches quarter-metre steps, each one the body's own move against the triangles that are drawn, from where it stands to a place. `node tools/walk-page/route.mjs <key> <x,up,z> [x,up,z ...]` says of each place how far the way is, or how near it came; `homes` in place of the places tries the middle of every room.
import { existsSync, readFileSync, readdirSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { Body, Solid } from './page/body.js';
import { opened, unzipped } from './page/town.js';

const here = dirname(fileURLToPath(import.meta.url)), Stride = 0.25;

export async function townOf(key, out = join(here, 'out')) {
  const folder = join(out, key);
  if (!existsSync(folder)) return null;
  const all = readdirSync(folder), texts = (start) => Array.from({ length: all.filter((f) => new RegExp(`^${start}\\d+\\.json$`).test(f)).length }, (_, i) => JSON.parse(readFileSync(join(folder, `${start}${i}.json`), 'utf8')));
  const town = await opened(texts('')), later = texts('later-');
  if (later.length) town.more(await unzipped(later));
  return town;
}

export function bodyIn(town) {
  const solid = new Solid(town), body = new Body(solid, town.facts.water), [x, up, z] = town.facts.eye;
  body.ready = () => {
    for (const c of solid.near(body.at[0], body.at[2], 2)) if (!c.solid) solid.put(c, [town.lay(c, 0), town.lay(c, 0, true)]);
  };
  body.at = [x, up ?? 3, z];
  body.ready();
  body.set(x, up, z);
  return body;
}

function moved(body, from, dx, dz) {
  body.at = [...from];
  body.stands = true;
  body.swims = false;
  body.up = 0;
  body.ready();
  const long = Math.hypot(dx, dz);
  for (let s = 0; s < 22; s++) {
    const lx = from[0] + dx - body.at[0], lz = from[2] + dz - body.at[2], left = Math.hypot(lx, lz);
    if (left < 0.03) break;
    const k = Math.min(1, 0.0234 / left);
    body.step(1 / 60, lx * k, lz * k, false);
    if (body.swims) return null;
  }
  for (let s = 0; !body.stands && s < 20; s++) body.step(0.04, 0, 0, false);
  if (!body.stands || from[1] - body.at[1] > 1.3) return null;
  return Math.hypot(from[0] + dx - body.at[0], from[2] + dz - body.at[2]) < 0.09 * (long / Stride) ? [...body.at] : null;
}

class Heap {
  list = [];
  push(k, v) {
    const l = this.list;
    let i = l.push([k, v]) - 1;
    while (i && l[(i - 1) >> 1][0] > l[i][0]) {
      const p = (i - 1) >> 1;
      [l[i], l[p]] = [l[p], l[i]];
      i = p;
    }
  }
  pop() {
    const l = this.list, top = l[0], last = l.pop();
    if (l.length) {
      l[0] = last;
      for (let i = 0; ; ) {
        let m = i;
        for (const c of [2 * i + 1, 2 * i + 2]) if (c < l.length && l[c][0] < l[m][0]) m = c;
        if (m === i) break;
        [l[i], l[m]] = [l[m], l[i]];
        i = m;
      }
    }
    return top[1];
  }
}

export function way(body, from, to, { most = 120000, within = 0.6, up = 0.9, greed = 1.4 } = {}) {
  const open = new Heap(), told = new Map(), keyOf = (p) => `${Math.round(p[0] / Stride)},${Math.round(p[2] / Stride)},${Math.round(p[1] / 0.35)}`;
  const left = (p) => Math.hypot(p[0] - to[0], p[2] - to[2], (p[1] - to[1]) * 1.6), begin = { at: from, far: 0, was: null };
  let near = begin, tries = 0;
  told.set(keyOf(from), 0);
  open.push(left(from), begin);
  while (open.list.length && tries < most) {
    const n = open.pop();
    if (n.far > (told.get(keyOf(n.at)) ?? 1e9) + 1e-6) continue;
    if (left(n.at) < left(near.at)) near = n;
    if (Math.hypot(n.at[0] - to[0], n.at[2] - to[2]) < within && Math.abs(n.at[1] - to[1]) < up) {
      const path = [];
      for (let k = n; k; k = k.was) path.unshift(k.at);
      return { path, far: n.far, tries };
    }
    for (let k = 0; k < 8; k++) {
      const a = (k * Math.PI) / 4, long = Stride * (k % 2 ? Math.SQRT2 : 1), gx = Math.round(n.at[0] / Stride + Math.cos(a) * (long / Stride)) * Stride, gz = Math.round(n.at[2] / Stride + Math.sin(a) * (long / Stride)) * Stride;
      tries++;
      const at = moved(body, n.at, gx - n.at[0], gz - n.at[2]);
      if (!at) continue;
      const far = n.far + long, key = keyOf(at);
      if (far >= (told.get(key) ?? 1e9) - 1e-6) continue;
      told.set(key, far);
      open.push(far + left(at) * greed, { at, far, was: n });
    }
  }
  return { path: null, near: near.at, left: left(near.at), tries };
}

export function walked(body, path, pace = 1.4) {
  let steps = 0;
  body.at = [...path[0]];
  body.stands = true;
  body.up = 0;
  body.ready();
  for (let k = 1, again = 0; k < path.length; k++) {
    const p = path[k];
    let there = false;
    for (let i = 0; i < 40 && !there; i++) {
      const dx = p[0] - body.at[0], dz = p[2] - body.at[2], far = Math.hypot(dx, dz);
      there = far < 0.08;
      if (there) break;
      const share = Math.min(1, pace / 60 / far);
      body.ready();
      body.step(1 / 60, dx * share, dz * share, false);
      steps++;
    }
    if (!there && again++ < 12) k = Math.max(0, k - 4);
  }
  return { at: body.at, seconds: steps / 60 };
}

async function main() {
  const [key, ...places] = process.argv.slice(2), town = await townOf(key);
  if (!town) throw new Error('make the page first: node tools/walk-page/make.mjs');
  const body = bodyIn(town), from = [...body.at], began = Date.now();
  const homes = places[0] === 'homes', angle = (p) => Math.atan2(p[0] - from[0], p[2] - from[2]), nameOf = (at) => town.facts.names.map((n) => [Math.hypot(n.at[0] - at[0], n.at[2] - at[2]) + Math.abs(n.at[1] - at[1]) * 0.3, n.name]).sort((a, b) => a[0] - b[0])[0][1];
  let goals = homes ? (town.facts.rooms.length ? town.facts.rooms.map((r) => ({ name: nameOf(r.at), at: r.at })) : town.facts.names).sort((a, b) => angle(a.at) - angle(b.at)) : places.map((p) => ({ name: p, at: p.split(',').map(Number) }));
  if (homes && places[1]) goals = goals.slice(Math.floor((goals.length * places[1]) / places[2]), Math.floor((goals.length * (Number(places[1]) + 1)) / places[2]));
  goals.sort((a, b) => Math.hypot(a.at[0] - from[0], a.at[2] - from[2]) - Math.hypot(b.at[0] - from[0], b.at[2] - from[2]));
  const been = [from], off = (p, g) => Math.hypot(p[0] - g[0], p[2] - g[2]) + 3 * Math.abs(p[1] - g[1]);
  for (const g of goals) {
    if (Date.now() - began > 100000) {
      console.log(`${g.name}: not tried, time is up`);
      continue;
    }
    been.sort((a, b) => off(a, g.at) - off(b, g.at));
    let r = null;
    for (const start of been.slice(0, homes ? 2 : 1)) {
      r = way(body, start, g.at, { within: 1.4, most: homes ? 45000 : 400000, greed: homes ? 2 : 1.6 });
      if (r.path) break;
    }
    if (r.path) been.push(r.path.at(-1), ...r.path.filter((_, i) => i % 60 === 30));
    console.log(r.path ? `${g.name}: ${r.far.toFixed(0)} m, ${r.tries} tries` : `${g.name} at ${g.at.map((v) => v.toFixed(1))}: NOT, came to ${r.near.map((v) => v.toFixed(1))}, ${r.left.toFixed(1)} off, ${r.tries} tries`);
  }
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) await main();
