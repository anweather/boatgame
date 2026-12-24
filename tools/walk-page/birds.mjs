// Hides five small carved birds in a made town (page/finds.js), each where the page's own body can walk to from where one begins: one on the way, one up high, one inside somebody's home, one by the water, one where nobody goes; on a wall, a barrel, a table or a sill if there is one within reach, else on the ground. Writes them into birds.json (x, up, z, turn), which make.mjs sends. Usage: node tools/walk-page/birds.mjs <key> [a file for this one alone]; run it again only when a town's shapes have changed, and walk.test.mjs holds that all can be reached.
import { existsSync, readFileSync, writeFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { bodyIn, townOf } from './route.mjs';
import { nearest } from './ways.mjs';

const here = dirname(fileURLToPath(import.meta.url)), Apart = 17, Reaches = 0.8, Pace = 0.5, Farthest = 130, Most = 300000;

function hidden(key, town) {
  const body = bodyIn(town), solid = body.solid, water = town.facts.water, begins = [...body.home], ways = JSON.parse(readFileSync(join(here, 'build', key, 'folk.json'), 'utf8')).ways, done = [];
  let seed = 4711;
  const U = () => (seed = (seed * 16807) % 2147483647) / 2147483647, r = (v) => Math.round(v * 1000) / 1000;
  const ready = (x, z) => {
    for (const c of solid.near(x, z, 2)) if (!c.solid) solid.put(c, [town.lay(c, 0), town.lay(c, 0, true)]);
  };
  const keyOf = (x, y, z) => `${Math.round(x / Pace)},${Math.round(z / Pace)},${Math.round(y / 1.2)}`, reached = [], been = new Set([keyOf(...begins)]), open = [{ at: begins, far: 0 }];
  for (let i = 0; i < open.length && i < Most; i++) {
    const { at: [x, y, z], far } = open[i];
    reached.push([x, y, z, far]);
    if (far > Farthest) continue;
    for (const [dx, dz] of [[Pace, 0], [-Pace, 0], [0, Pace], [0, -Pace]]) {
      if (been.has(keyOf(x + dx, y, z + dz))) continue;
      ready(x + dx, z + dz);
      body.at = [x, y, z];
      body.stands = true;
      body.swims = false;
      body.slides(dx, dz, 0.46);
      const [nx, high, nz] = body.at, ny = body.floor(nx, nz, high + 0.1), key = keyOf(nx, ny, nz);
      if (Math.hypot(nx - x - dx, nz - z - dz) > 0.22 || Math.abs(ny - y) > 0.8 || been.has(key) || ny < water + 0.05) continue;
      been.add(key);
      open.push({ at: [nx, ny, nz], far: far + Pace });
    }
  }
  const perch = (p, high) => {
    for (let k = 0; k < 40; k++) {
      const a = U() * Math.PI * 2, d = 0.35 + U() * (Reaches - 0.35), x = p[0] + Math.sin(a) * d, z = p[2] + Math.cos(a) * d, top = solid.over(x, z, p[1] + 0.3, p[1] + high);
      if (top === -Infinity || solid.under(x, z, top + 0.02, top + 0.5) < Infinity) continue;
      if ([[0.05, 0], [-0.05, 0], [0, 0.05], [0, -0.05]].some(([i, j]) => Math.abs(solid.over(x + i, z + j, p[1] + 0.3, top + 0.1) - top) > 0.025)) continue;
      return [r(x), r(top), r(z), r(Math.atan2(p[0] - x, p[2] - z))];
    }
    return null;
  };
  const free = (p) => done.every((b) => Math.hypot(b[0] - p[0], b[2] - p[2]) > Apart) && Math.hypot(begins[0] - p[0], begins[2] - p[2]) > 9;
  const takes = (list, high, needs) => {
    for (const needed of needs ? [true, false] : [false])
      for (const p of list) {
        if (!free(p)) continue;
        ready(p[0], p[2]);
        if (body.held(...p.slice(0, 3)).deep > 0.02) continue;
        const on = perch(p, high);
        if (needed && !on) continue;
        done.push(on ?? [r(p[0]), r(p[1]), r(p[2]), r(U() * 6)]);
        return `${p[3].toFixed(0)} m away, ${on ? 'on something' : 'on the ground'}`;
      }
    return 'NOT FOUND';
  };
  const lines = ways.map((w) => ({ line: w.line, half: w.half })), off = (p) => Math.min(...lines.map((w) => nearest(w.line, p[0], p[2]).off - w.half)), shuffled = (l) => l.map((p) => [U(), p]).sort((m, n) => m[0] - n[0]).map((p) => p[1]), said = {};
  const under = (p) => p[1] - Math.max(town.heightAt(p[0], p[2]), water), roofed = (p) => solid.under(p[0], p[2], p[1] + 1.7, p[1] + 5) < Infinity;
  const inRoom = (p) => town.facts.rooms.length ? town.facts.rooms.some((m) => {
    const dx = p[0] - m.at[0], dz = p[2] - m.at[2];
    return Math.abs(p[1] - m.at[1]) < 0.6 && Math.abs(dx * m.turn[0] + dz * m.turn[1]) < m.size[0] - 0.4 && Math.abs(dz * m.turn[0] - dx * m.turn[1]) < m.size[2] - 0.4;
  }) : roofed(p) && town.facts.names.some((n) => Math.hypot(n.at[0] - p[0], n.at[2] - p[2]) < 5);
  const wet = (p) => p[1] < water + 1.9 && [[1.2, 0], [-1.2, 0], [0, 1.2], [0, -1.2]].some(([i, j]) => (ready(p[0] + i, p[2] + j), body.floor(p[0] + i, p[2] + j, p[1] + 0.3) < water - 0.1));
  const some = shuffled(reached), first = (l, f, n = 60) => {
    const out = [];
    for (const p of l) if (f(p) && out.push(p) >= n) break;
    return out;
  };
  const decks = [...reached].filter((p) => under(p) > 2.6).sort((m, n) => under(n) - under(m)), tops = decks.length > 12 ? shuffled(decks.slice(0, Math.max(12, Math.ceil(decks.length * 0.12)))) : [...reached].sort((m, n) => n[1] - m[1]).slice(0, 60);
  said['on the way'] = takes(first(some, (p) => p[3] > 16 && p[3] < 60 && Math.abs(off(p) + 0.3) < 0.5 && under(p) < 1.6), 1.4, true);
  if (!done.length) said['on the way'] = takes(first(some, (p) => p[3] > 16 && p[3] < 105 && off(p) < 0.5), 1.4, true);
  said['up high'] = takes(tops, 1.3, true);
  said['in a home'] = takes(first(some, inRoom), 1.35, true);
  if (said['in a home'] === 'NOT FOUND') said['in a home'] = `nobody lives here, so ${takes(first(some, (p) => p[3] > 60 && Math.abs(off(p)) < 14), 1.35, true)}`;
  said['by the water'] = takes(first(some, (p) => p[3] > 25 && wet(p)), 1.2, false);
  said['where nobody goes'] = takes(first(some, (p) => p[3] > 35 && off(p) > 3.5 && !roofed(p) && !inRoom(p)), 1.3, true);
  said.reached = `${reached.length} spots`;
  return { birds: done, said };
}

const file = join(here, 'birds.json'), all = existsSync(file) ? JSON.parse(readFileSync(file, 'utf8')) : {}, one = process.argv[2], town = await townOf(one), { birds, said } = hidden(one, town);
console.log(`birds: ${one}: ${Object.entries(said).map(([k, v]) => `${k}: ${v}`).join('; ')}`);
writeFileSync(process.argv[3] ?? file, JSON.stringify(process.argv[3] ? birds : { ...all, [one]: birds }).replace(/\],/g, '],\n'));
