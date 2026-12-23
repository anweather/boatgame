#!/usr/bin/env node
// A town's sounds laid and handed over: `lay <list> <spots> <clips> <sounds folder>` joins the list of what sounds (docs/research/sound/<town>.json), the places its plan says (dotnet run --project core/Islands -- cap-spots <file>) and the made clips (town.py make) into one plain file, <key>.json, beside the clips where the game reads them (unity/Assets/Resources/TownSound); `page <key>` writes the walk page's copy of the same: sound-<key>.json and the clips in base64 in parts of under 1 MB; `credits <list>` prints the recordings and who made them; `twin <key>` writes what the page's sound.js hears at sixty places and hours for the game's own sums to be held to (core/Tests.Sound/town-hearing.json), from the made page.
import { copyFileSync, mkdirSync, readFileSync, readdirSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const root = resolve(dirname(fileURLToPath(import.meta.url)), '../..'), kept = join(root, 'unity/Assets/Resources/TownSound'), page = join(root, 'tools/walk-page/page'), PartMost = 900000;
const read = (f) => JSON.parse(readFileSync(f, 'utf8'));

const isPoint = (v) => typeof v[0] === 'number';

function said(v, spots, high) {
  const at = typeof v === 'string' ? spots[v] : v;
  if (!at) throw new Error(`the plan has no ${v}`);
  return (isPoint(at) ? [at] : at).map((p) => (isPoint(p) ? [p[0], p[1] ?? high, p[2]] : p));
}

export function laid(list, spots, clips, key) {
  const sounds = list.sounds.map((s) => {
    const o = { ...s };
    for (const k of ['at', 'paths', 'line']) if (s[k]) o[k] = said(s[k], spots, 5);
    return o;
  });
  return { town: key, seed: list.seed, feet: { ...list.feet, paved: spots.ways }, clips, sounds };
}

function rows(town) {
  const lines = town.sounds.map((s) => `  ${JSON.stringify(s)}`).join(',\n'), clips = Object.entries(town.clips).map(([k, v]) => `  ${JSON.stringify(k)}: ${JSON.stringify(v)}`).join(',\n');
  return `{\n "town": ${JSON.stringify(town.town)},\n "seed": ${town.seed},\n "clips": {\n${clips}\n },\n "sounds": [\n${lines}\n ],\n "feet": ${JSON.stringify(town.feet)}\n}\n`;
}

const [asked, ...args] = process.argv.slice(2);
if (asked === 'lay') {
  const [list, spots, clips, key] = args;
  mkdirSync(kept, { recursive: true });
  const town = laid(read(list), read(spots), read(join(clips, 'clips.json')), key);
  for (const c of Object.values(town.clips)) copyFileSync(join(clips, c.file), join(kept, c.file));
  writeFileSync(join(kept, `${key}.json`), rows(town));
  const size = Object.values(town.clips).reduce((n, c) => n + statSync(join(kept, c.file)).size, 0);
  console.log(`${town.sounds.length} sounds at ${town.sounds.reduce((n, s) => n + (s.at?.length ?? s.paths?.length ?? 1), 0)} places, ${(size / 1e6).toFixed(2)} MB of mp3`);
} else if (asked === 'page') {
  const [key] = args, town = read(join(kept, `${key}.json`)), parts = [{}];
  let size = 0;
  for (const [name, c] of Object.entries(town.clips)) {
    const text = readFileSync(join(kept, c.file)).toString('base64');
    if (size + text.length > PartMost) {
      parts.push({});
      size = 0;
    }
    parts.at(-1)[name] = text;
    size += text.length;
  }
  for (const f of readdirSync(page)) if (f.startsWith(`sound-${key}`)) rmSync(join(page, f));
  writeFileSync(join(page, `sound-${key}.json`), JSON.stringify({ parts: parts.length, ...town }));
  parts.forEach((p, i) => writeFileSync(join(page, `sound-${key}-${i}.json`), JSON.stringify(p)));
  console.log(`${parts.length} parts for the page`);
} else if (asked === 'credits') {
  const list = read(args[0]), used = Object.fromEntries(Object.values(list.clips).flatMap((c) => c.from ?? []).map((f) => [f[0], []]));
  for (const [name, c] of Object.entries(list.clips)) for (const [f] of c.from ?? []) if (!used[f].includes(name)) used[f].push(name);
  for (const [f, by] of Object.entries(used)) {
    const r = list.recordings[f];
    if (r?.item) console.log(`- ${by.join(', ')}: "${r.title}" by ${r.by}, https://archive.org/details/${r.item} (${r.licence})`);
  }
} else if (asked === 'twin') {
  const [key] = args, { heard, unit } = await import('../walk-page/page/sound.js'), { townOf } = await import('../walk-page/route.mjs');
  const { facts } = await townOf(key), town = read(join(kept, `${key}.json`)), rows = [];
  const shape = { rooms: facts.rooms.map(({ at, size, turn, doors }) => ({ at, size, turn, doors })), canopies: facts.canopies };
  for (let i = 0; i < 60; i++) {
    const room = shape.rooms[i], ear = i % 4 === 3 ? [room.at[0], room.at[1] + 1.6, room.at[2]] : [200 + 170 * unit(9, i, 0, 0), 4 + 16 * unit(9, i, 1, 0), 110 + 190 * unit(9, i, 2, 0)], now = { clock: 86000 * unit(9, i, 3, 0), hour: (i * 2.4) % 24, wet: i % 5 === 0 ? 1 : 0 };
    rows.push({ ear, ...now, heard: heard(town, shape, ear, now).map((h) => [h.key, h.clip, h.loud, h.dull, h.wet, h.take ?? 0, h.pitch ?? 1, ...h.at]) });
  }
  writeFileSync(join(root, 'core/Tests.Sound/town-hearing.json'), `{"town":"${key}","shape":${JSON.stringify(shape)},\n"rows":[\n${rows.map((r) => JSON.stringify(r)).join(',\n')}\n]}\n`);
  console.log(`${rows.length} rows`);
} else if (asked) throw new Error('town.mjs lay | page | credits | twin');
