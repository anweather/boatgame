// Lays how a town one can sail to looks from far off into out/<its people>-far.json, for the horizon while the town itself has not come (page/horizon.js): its ground and every far shape of it, drawn together on a coarse lattice so that only what a phone can show from 300 m is left, its lamps as some hundred glows in their own colour, and the column of smoke over it if it burns; and with the caps the hours of the crossing's day into out/day.json, for whoever begins elsewhere than on the cay. Usage: node tools/walk-sail/far.mjs <cap-landing | cone-landing | salt-quarter> [lattice in metres (6 the caps, 9 the mountain, 6 the salt city)] (make.mjs asks for all three whenever it lays the towns)
import { readFileSync, writeFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { atOnce, opened, unzipped } from '../walk-page/page/town.js';

const here = dirname(fileURLToPath(import.meta.url)), out = join(here, 'out'), place = JSON.parse(readFileSync(join(out, 'places.json'), 'utf8')).places.find((p) => p.key === process.argv[2]), wide = Number(process.argv[3] ?? (process.argv[2] === 'cone-landing' ? 9 : 6)), Grain = 0.02, Crowd = 34, Tones = { 'cap-landing': [0.95, 0.72, 0.3], 'cone-landing': [1.25, 0.6, 0.22], 'salt-quarter': [1.1, 0.72, 0.42] };
const { isleOf } = await import('./out/farisle.js'), read = (n, stem = '') => Array.from({ length: n }, (_, i) => JSON.parse(readFileSync(join(out, place.key, `${stem}${i}.json`), 'utf8'))), town = await opened(read(place.parts)), same = { here: (...v) => v, world: (...v) => v };
town.more(await unzipped(read(place.later, 'later-')));
const { at, tint } = atOnce(isleOf(town, same, same, 8)), sums = new Map(), own = [], faces = new Map();
for (let i = 0; i < at.length / 3; i++) {
  const p = at.subarray(i * 3, i * 3 + 3), key = `${Math.round(p[0] / wide)},${Math.round(p[1] / (wide * 0.75))},${Math.round(p[2] / wide)}`, s = sums.get(key) ?? sums.set(key, { n: 0, at: [0, 0, 0], tint: [0, 0, 0], i: sums.size }).get(key);
  s.n++;
  for (let k = 0; k < 3; k++) {
    s.at[k] += p[k];
    s.tint[k] += tint[i * 3 + k];
  }
  own.push(s);
}
for (let i = 0; i < own.length; i += 3) {
  const f = [own[i].i, own[i + 1].i, own[i + 2].i];
  if (new Set(f).size === 3) faces.set([...f].sort((a, b) => a - b).join(), f);
}
const all = [...sums.values()], used = [...new Set([...faces.values()].flat())], named = new Map(used.map((v, i) => [v, i])), corners = used.map((i) => all[i]), from = [0, 1, 2].map((k) => Math.min(...corners.map((c) => c.at[k] / c.n))), text = (a) => Buffer.from(a.buffer, a.byteOffset, a.byteLength).toString('base64');
if (used.length > 65535) throw new Error('too many corners for the lattice: make it wider');
const lamps = new Map();
for (const { at: [x, y, z], size } of town.facts.lamps) {
  const key = `${Math.round(x / Crowd)},${Math.round(z / Crowd)}`, s = lamps.get(key) ?? lamps.set(key, [0, 0, 0, 0]).get(key);
  [x, y, z].forEach((v, k) => (s[k] += v * size));
  s[3] += size;
}
if (place.key === 'cap-landing') writeFileSync(join(here, 'out/day.json'), JSON.stringify((await opened(Array.from({ length: JSON.parse(readFileSync(join(out, 'places.json'), 'utf8')).places.find((p) => p.key === 'the-cay').parts }, (_, i) => JSON.parse(readFileSync(join(out, 'the-cay', `${i}.json`), 'utf8'))))).facts.hours));
const said = { corners: used.length, grain: Grain, from, at: text(Uint16Array.from(corners.flatMap((c) => c.at.map((v, k) => Math.round((v / c.n - from[k]) / Grain))))), tint: text(Uint8Array.from(corners.flatMap((c) => c.tint.map((v) => Math.round(v / c.n))))), tone: Tones[place.key], smoke: town.facts.column ? town.facts.smokes.at(-1) : null, faces: text(Uint16Array.from([...faces.values()].flatMap((f) => f.map((v) => named.get(v))))), lamps: [...lamps.values()].map(([x, y, z, n]) => [x / n, y / n, z / n, Math.min(6, Math.sqrt(n))].map((v) => Math.round(v * 100) / 100)) }, file = join(out, `${{ 'cap-landing': 'caps', 'cone-landing': 'cone', 'salt-quarter': 'salt' }[place.key]}-far.json`);
writeFileSync(file, JSON.stringify(said));
console.log(`${file.slice(here.length + 1)}: ${faces.size} triangles, ${used.length} corners, ${said.lamps.length} glows, ${JSON.stringify(said).length} bytes`);
