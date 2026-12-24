// Joins the page's small lists (page/sound-<place>.json, talk-<place>.json, letters-<people>.json) into one file a kind in a made page (sounds.json, talks.json, letters.json), as a page has 256 files at most, and sends once each sound that more than one place has: Together says which such sounds are one file, shared-<n>.json, asked for by the places that have one of them. `joined(folder)` is called by whatever makes or changes a made page.
import { readFileSync, readdirSync, rmSync, writeFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';

const page = join(dirname(fileURLToPath(import.meta.url)), 'page'), PartMost = 900000;
const Together = [['wind', 'boards', 'moss', 'sand', 'shore'], ['stream', 'falls', 'tuff', 'drop'], ['leaves', 'cricket', 'dove'], ['reef', 'tern']];
const Kinds = ['sound', 'talk', 'letter'];
const nameOf = (file) => file.match(/^(sound|talk|letter)s?-(.+?)(-\d+)?\.json$/)?.slice(1) ?? null;
const read = (file) => JSON.parse(readFileSync(join(page, file), 'utf8'));

export function shared(towns) {
  const known = new Map(), files = [];
  for (const { pieces } of towns) for (const [name, text] of pieces) known.set(`${name} ${text}`, { name, text, times: (known.get(`${name} ${text}`)?.times ?? 0) + 1 });
  const twice = [...known.values()].filter((c) => c.times > 1), at = new Map();
  for (const c of twice) {
    const group = Together.findIndex((g) => g.includes(c.name)), key = group < 0 || twice.find((o) => o.name === c.name) !== c ? `${c.name} ${at.size}` : group;
    let file = files.find((f) => f.key === key);
    if (!file) files.push((file = { key, holds: {} }));
    file.holds[c.name] = c.text;
    at.set(`${c.name} ${c.text}`, files.indexOf(file));
  }
  return {
    files: files.map((f) => f.holds),
    towns: towns.map(({ key, list, pieces }) => {
      const parts = [], long = [], from = {}, last = {};
      for (const [name, text] of pieces) {
        const file = at.get(`${name} ${text}`), clip = name.split('+')[0];
        if (file !== undefined) {
          from[clip] = file;
          continue;
        }
        let k = parts.findIndex((_, i) => i >= (last[clip] ?? 0) && long[i] + text.length <= PartMost);
        if (k < 0) k = parts.push({}) - 1;
        parts[k][name] = text;
        long[k] = (long[k] ?? 0) + text.length;
        last[clip] = k;
      }
      return { key, parts, list: { ...list, parts: parts.length, shared: from } };
    }),
  };
}

export function joined(folder) {
  for (const file of readdirSync(folder)) if (nameOf(file) || /^shared-\d+\.json$/.test(file)) rmSync(join(folder, file));
  const files = readdirSync(page).sort().map((f) => [f, nameOf(f)]).filter(([, n]) => n && !n[2]), all = Object.fromEntries(Kinds.map((k) => [k, {}]));
  for (const [file, [kind, key]] of files) all[kind][key] = read(file);
  const heard = shared(Object.entries(all.sound).map(([key, list]) => ({ key, list, pieces: Array.from({ length: list.parts }, (_, i) => Object.entries(read(`sound-${key}-${i}.json`))).flat() })));
  heard.files.forEach((f, i) => writeFileSync(join(folder, `shared-${i}.json`), JSON.stringify(f)));
  for (const { key, parts, list } of heard.towns) {
    all.sound[key] = list;
    parts.forEach((p, i) => writeFileSync(join(folder, `sound-${key}-${i}.json`), JSON.stringify(p)));
  }
  for (const kind of Kinds) writeFileSync(join(folder, `${kind}s.json`), JSON.stringify(all[kind]));
}
