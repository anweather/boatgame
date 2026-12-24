// Makes a place's sounds out of clips other places of this page already have (heard/<key>.json's `borrowed`: which place lends which clips), for whoever has none of the recordings at hand: page/sound-<key>.json and its parts, as hear.mjs lays them. Usage: node tools/walk-page/lend.mjs <key>.
import { copyFileSync, existsSync, readFileSync, readdirSync, rmSync, writeFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), page = join(here, 'page'), key = process.argv[2], list = JSON.parse(readFileSync(join(here, 'heard', `${key}.json`), 'utf8')), PartMost = 900000, clips = {}, parts = [{}], walks = [];
const read = (name) => JSON.parse(readFileSync(join(page, name), 'utf8'));
let size = 0;
for (const [from, names] of Object.entries(list.borrowed)) {
  const told = read(`sound-${from}.json`), whole = {};
  for (let i = 0; i < told.parts; i++) for (const [name, text] of Object.entries(read(`sound-${from}-${i}.json`))) whole[name.split('+')[0]] = (whole[name.split('+')[0]] ?? '') + text;
  for (const name of names) {
    clips[name] = told.clips[name];
    walks.push(...told.sounds.filter((s) => s.walks && s.clip === name && s.walks === name));
    for (let at = 0, k = 0; at < whole[name].length; k++) {
      if (size >= PartMost) {
        parts.push({});
        size = 0;
      }
      const piece = whole[name].slice(at, at + PartMost - size);
      parts.at(-1)[`${name}+${k}`] = piece;
      at += piece.length;
      size += piece.length;
    }
  }
}
const usual = walks.find((w) => w.walks === list.feet.under[0]), { borrowed, ...own } = list;
for (const f of readdirSync(page)) if (new RegExp(`^sound-${key}(-\\d+)?\\.json$`).test(f)) rmSync(join(page, f));
writeFileSync(join(page, `sound-${key}.json`), JSON.stringify({ parts: parts.length, town: key, seed: own.seed, clips, sounds: [...own.sounds, ...['boards', 'tuff', 'sand', 'moss', 'hollow'].map((under) => ({ ...(walks.find((w) => w.walks === under) ?? usual), walks: under }))], feet: { sandUnder: own.feet.sandUnder, paved: [] }, ...(own.wind ? { wind: own.wind } : {}) }));
parts.forEach((p, i) => writeFileSync(join(page, `sound-${key}-${i}.json`), JSON.stringify(p)));
if (existsSync(join(here, 'out'))) for (const f of readdirSync(page)) if (f.startsWith(`sound-${key}`)) copyFileSync(join(page, f), join(here, 'out', f));
console.log(`lend: ${key}: ${own.sounds.length} sounds, ${Object.keys(clips).length} clips, ${parts.length} parts, ${(parts.reduce((n, p) => n + JSON.stringify(p).length, 0) / 1e6).toFixed(2)} MB`);
