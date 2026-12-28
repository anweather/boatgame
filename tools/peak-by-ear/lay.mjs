// Lays the peak's sounds where a place has them: sounds.json's names, spots.json's points and the made clips' own settings (docs/research/sound/peak.json) joined to one list as the walking page takes it, tools/walk-page/heard/<key>.json (peak, or the spots file's own `key`). Whoever builds the place hands over a spots file of their own; a name it lacks leaves its sounds out, and is said. A spots file with `clipsOf` (a key whose clips hear.mjs has packed) gets its page file at once and shares those clips. Usage: node tools/peak-by-ear/lay.mjs [spots file].
import { readFileSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), read = (f) => JSON.parse(readFileSync(f, 'utf8'));

export function laid(list, spots, clips) {
  const lacks = [], sounds = [];
  for (const s of list.sounds) {
    const o = { ...s, ...(s.hours === 'wind' ? { hours: list.wind.day } : {}) };
    if (s.high && spots.rises) o.high = s.high.map(([y, share]) => [y + spots.rises, share]);
    const name = ['at', 'line', 'paths'].find((k) => typeof s[k] === 'string');
    if (name && !spots[s[name]]) {
      lacks.push(s[name]);
      continue;
    }
    if (name) o[name] = spots[s[name]];
    if (o.at && typeof o.at[0] === 'number') o.at = [o.at];
    sounds.push(o);
  }
  const own = Object.fromEntries(Object.entries(clips).map(([k, { kbps, takes, make }]) => [k, { kbps, ...(make === 'lift' ? { whole: true } : TakesOf(k, takes)) }]));
  return { lacks, list: { seed: list.seed, feet: list.feet, wind: { ...list.wind, ...(spots.from ? { from: spots.from } : {}) }, clips: own, sounds } };
}

const Kept = { voices: 12, children: 10, steps: 12 }, Cut = { thunder: 3, loom: 4 };
const TakesOf = (name, takes) => {
  const n = takes ?? Kept[name] ?? Cut[name];
  return n ? { takes: n } : {};
};

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const spots = read(process.argv[2] ?? join(here, 'spots.json')), key = spots.key ?? 'peak', { lacks, list } = laid(read(join(here, 'sounds.json')), spots, read(join(root, 'docs/research/sound/peak.json')).clips);
  const used = new Set(list.sounds.map((s) => s.clip));
  for (const k of Object.keys(list.clips)) if (!used.has(k)) delete list.clips[k];
  const rows = list.sounds.map((s) => `  ${JSON.stringify(s)}`).join(',\n'), clips = Object.entries(list.clips).map(([k, v]) => `  ${JSON.stringify(k)}: ${JSON.stringify(v)}`).join(',\n');
  writeFileSync(join(root, 'tools/walk-page/heard', `${key}.json`), `{\n "seed": ${list.seed},\n "feet": ${JSON.stringify(list.feet)},\n "wind": ${JSON.stringify(list.wind)},\n "clips": {\n${clips}\n },\n "sounds": [\n${rows}\n ]\n}\n`);
  if (spots.clipsOf) {
    const page = join(root, 'tools/walk-page/page'), packed = read(join(page, `sound-${spots.clipsOf}.json`)), walks = packed.sounds.filter((s) => s.walks && !list.sounds.some((o) => o.walks === s.walks));
    const lacking = Object.keys(list.clips).filter((k) => !packed.clips[k]);
    if (lacking.length) throw new Error(`lay: ${spots.clipsOf} has no ${lacking.join(', ')}`);
    writeFileSync(join(page, `sound-${key}.json`), JSON.stringify({ ...packed, town: key, clipsOf: spots.clipsOf, sounds: [...list.sounds, ...walks], wind: list.wind }));
  }
  console.log(`lay: ${key}: ${list.sounds.length} sounds, ${Object.keys(list.clips).length} clips${lacks.length ? `; no place for ${[...new Set(lacks)].join(', ')}` : ''}`);
}
