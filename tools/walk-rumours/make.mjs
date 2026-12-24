// Makes the page of the three rumours, whole, in out/: the walk's own page files (tools/walk-page/page), the raft and the sea from the crossing (tools/walk-sail), this folder's page/, the home village as it stands on pages/walk with its dawn, its tree and its people set by rumours.json, and an empty sea for the two that are met on the water. The far mountain's heights are kept in kept/peak.json (--peak tells them again from the mountain's own branch; needs .NET 8). Usage: node tools/walk-rumours/make.mjs [--files (the page's own files alone)] [--peak]
import { execFileSync } from 'node:child_process';
import { copyFileSync, existsSync, mkdirSync, readFileSync, readdirSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { gunzipSync } from 'node:zlib';
import { cut } from '../walk-page/make.mjs';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), walk = join(root, 'tools/walk-page'), sail = join(root, 'tools/walk-sail'), build = join(here, 'build'), Most = 936000, Wide = 65, Step = 8, Bed = -30;
export const out = join(here, 'out');
const read = (f) => JSON.parse(readFileSync(f, 'utf8'));

function towns() {
  const to = join(build, 'walk');
  if (existsSync(join(to, 'home-village/0.json'))) return to;
  mkdirSync(to, { recursive: true });
  execFileSync('git', ['fetch', 'origin', 'pages/walk:refs/remotes/origin/pages/walk'], { cwd: root, stdio: 'ignore' });
  execFileSync('tar', ['x', '-C', to], { input: execFileSync('git', ['archive', 'origin/pages/walk', 'home-village', 'people/0.json', 'people/1.json', 'people/home'], { cwd: root, maxBuffer: 1e9 }) });
  return to;
}

export function opened(folder, stem = '') {
  const names = readdirSync(folder).filter((f) => new RegExp(`^${stem}\\d+\\.json$`).test(f)).sort((a, b) => parseInt(a.replace(/\D/g, '')) - parseInt(b.replace(/\D/g, '')));
  const all = gunzipSync(Buffer.from(names.map((f) => read(join(folder, f))).join(''), 'base64')), size = all.readUInt32LE(0);
  return { facts: JSON.parse(all.subarray(4, 4 + size).toString()), rest: all.subarray(4 + size) };
}

export function closed({ facts, rest }) {
  const head = Buffer.from(JSON.stringify(facts)), size = Buffer.alloc(4);
  size.writeUInt32LE(head.length);
  return Buffer.concat([size, head, rest]);
}

const hoursOf = (was, said) => Object.fromEntries(Object.entries(said).map(([k, h]) => [k, Array.isArray(h) ? h.map((o) => ({ ...was[o.of], ...o })) : { ...was[h.of], ...h }]));

function dressed(facts, place, hours) {
  return Object.assign(facts, { key: place.key, name: place.name, line: place.line, eye: place.eye, look: place.look, tilt: place.tilt ?? null, wakes: place.wakes ?? null, hour: place.rumour.marks[0][1], hours: hoursOf(hours, place.hours), rumour: place.rumour, birds: [] });
}

function dawn(place, home) {
  const facts = dressed(structuredClone(home.facts), place, home.facts.hours), { rumour } = place, all = facts.life.noon.map((p) => ({ ...p })), of = (n) => all.find((p) => p.n === n), [x, z] = rumour.tree, away = (rumour.toward * 180) / Math.PI;
  const kas = of(2), old = of(3);
  Object.assign(kas, { k: 0, at: [x, 12, z], t: (206 * Math.PI) / 180, c: 50, a: ['pointing the way, standing', 'shading the eyes, standing', 'shading the eyes, standing'] });
  Object.assign(old, { k: 0, at: rumour.beside ?? [x + 1.9, 3.7, z + 2.2], t: Math.atan2(-1.9, -2.2), c: 51, a: ['hands on the hips, standing', 'standing easy', 'hands on the hips, standing'] });
  const kept = all.filter((p) => !(rumour.leaves ?? []).includes(p.n));
  facts.life = { ...facts.life, noon: kept, dusk: structuredClone(kept) };
  facts.smokes = [...facts.smokes, ...(rumour.embers ?? [])];
  return { facts, rest: home.rest };
}

function sea(place, home) {
  const n = Wide * Wide, heights = Buffer.alloc(n * 2), first = Math.abs(Bed / 0.01) * 2 - 1;
  heights[0] = first & 255;
  heights[n] = first >> 8;
  const parts = [], sections = {};
  let at = 0;
  const put = (name, bytes) => {
    sections[name] = [at, bytes.length];
    parts.push(bytes);
    at += bytes.length;
  };
  for (const g of ['fine', 'coarse']) {
    put(`${g}-heights`, heights);
    put(`${g}-colours`, Buffer.alloc(n * 4));
  }
  for (const name of ['heads', 'names', 'low0', 'low1', 'low2', 'high0', 'high1', 'high2']) put(name, Buffer.alloc(0));
  const none = Object.fromEntries(['late', 'parts', 'flocks', 'lamps', 'canopies', 'rooms', 'smokes', 'shines', 'names', 'shapes', 'shadeAt'].map((k) => [k, []])), { glows, who } = home.facts;
  const facts = { key: place.key, size: Wide * Step, water: 0, looks: [[0.3, 0.3, 0.3, 0.1, 0, 0]], lookNames: ['none'], cell: 24, open: true, land: [['fine', place.rumour.at[0] - (Wide - 1) / 2, place.rumour.at[1] - (Wide - 1) / 2, 1], ['coarse', 0, 0, Step]].map(([name, x, z, step]) => ({ name, x, z, step, wide: Wide, deep: Wide, high: 0.01, shades: 63 })), ...none, lamps: place.rumour.lamps ?? [], glows, sections, life: null };
  dressed(facts, place, home.facts.hours);
  if (place.rumour.singer) {
    const singer = [{ k: 2, n: place.rumour.singer, l: 1, at: [place.rumour.at[0], 0, place.rumour.at[1]], t: 0, c: 0, a: ['hands in the lap, on the ground', 'arms round the knees, knees up', 'hands in the lap, on the ground'] }];
    facts.life = { noon: singer, dusk: structuredClone(singer) };
    facts.who = { [place.rumour.singer]: { ...who['10'], name: 'The singer', w: [[150, 104, 72], [30, 22, 18], [44, 74, 92], [120, 98, 70], [31, 18, 11], [150, 62, 44], [150, 62, 44]], z: 0.98 } };
  }
  return { facts, rest: Buffer.concat(parts) };
}

function talks(place) {
  const home = read(join(walk, 'page/talk-home-village.json')), own = (lines, who) => ({ ...home, lines, noon: who, dusk: who, tried: undefined, loud: 0.8 });
  if (place.rumour.kind === 'night') return own(['It had lamps.', 'Go and lie down. I have the oar.', 'Listen.'], [[1, -0.6, -1, -1, [0, 1, 2]]]);
  const lines = [...home.lines, 'Twice. Both times early.', 'He has. Ask him about the hat.'], at = home.lines.length, who = home.noon.map((p) => (p[0] === 2 ? [...p.slice(0, 4), [at, ...p[4]]] : p[0] === 3 ? [...p.slice(0, 4), [at + 1, ...p[4]]] : p));
  return { ...home, lines, noon: who, dusk: who, loud: 0.8 };
}

function sounds(place) {
  const cay = read(join(walk, 'page/sound-the-cay.json')), by = (name) => structuredClone(cay.sounds.find((s) => s.name === name)), feet = cay.sounds.filter((s) => s.walks), afloat = place.rumour.at;
  const surf = by('the bay on the sand'), palms = by('wind in the palms'), ropes = by("the wreck's ropes");
  if (!afloat) Object.assign(surf, { at: undefined, line: [[1260, 0.3, 834], [1290, 0.3, 832], [1325, 0.3, 838], [1338, 0.3, 868]], near: 9, far: 95, level: 0.36 });
  else Object.assign(surf, { at: undefined, line: [[afloat[0], 0, 0], [afloat[0], 0, 512]], near: 2, far: 40, level: place.rumour.kind === 'noon' ? 0.13 : 0.17 });
  if (!surf.at) delete surf.at;
  const list = place.rumour.kind === 'noon' ? [surf, ...feet] : [surf, palms, ...feet];
  if (afloat) list.push(Object.assign(ropes, { at: [[afloat[0], 1.5, afloat[1] + 1.4]], level: 0.3 }));
  return { ...cay, town: place.key, sounds: list };
}

function files() {
  mkdirSync(out, { recursive: true });
  for (const f of readdirSync(join(walk, 'page'))) if (/\.(js|css|html)$/.test(f) || f === 'letters-home.json' || f === 'clip-bubbles.json') copyFileSync(join(walk, 'page', f), join(out, f));
  for (const f of ['raft.js', 'water.js']) copyFileSync(join(sail, 'page', f), join(out, f));
  copyFileSync(join(sail, 'kept/raft.json'), join(out, 'raft.json'));
  copyFileSync(join(here, 'kept/peak.json'), join(out, 'peak.json'));
  copyFileSync(join(walk, 'pictures/who.jpg'), join(out, 'who.jpg'));
  for (const f of readdirSync(join(here, 'page')).filter((n) => n.endsWith('.js'))) copyFileSync(join(here, 'page', f), join(out, f));
  writeFileSync(join(out, 'page.css'), `${readFileSync(join(walk, 'page/page.css'), 'utf8')}${readFileSync(join(here, 'page/rumours.css'), 'utf8')}`);
  const list = read(join(here, 'rumours.json')), html = readFileSync(join(walk, 'page/index.html'), 'utf8');
  writeFileSync(join(out, 'index.html'), html.replace(/<title>.*?<\/title>/, `<title>${list.title}</title>`).replace(/(<h1 id="title">).*?(<\/h1>)/, `$1${list.title}$2`).replace(/(name="claude:search" content=").*?"/, '$1Three moments of a sailing game, each two minutes: a dawn at home, a still noon at sea, a night over deep water. Alone or with a friend."'));
}

function peak() {
  const from = join(build, 'CloudPeakGround.cs');
  mkdirSync(build, { recursive: true });
  writeFileSync(from, execFileSync('git', ['show', 'origin/feature/a-mountain-above-the-clouds:unity/Assets/Boat/Scripts/IslandMaker/CloudPeak/CloudPeakGround.cs'], { cwd: root }));
  execFileSync('dotnet', ['build', join(here, 'Peak'), '-c', 'Release', `-p:Ground=${from}`, '-o', join(build, 'peak'), '-v', 'q', '--nologo'], { stdio: ['ignore', 'ignore', 2] });
  console.log(execFileSync('dotnet', [join(build, 'peak/peaktold.dll'), join(here, 'kept/peak.json')], { encoding: 'utf8' }).trim());
}

function main() {
  const list = read(join(here, 'rumours.json')), args = process.argv.slice(2);
  if (args.includes('--peak')) peak();
  files();
  const from = towns(), said = [];
  if (!args.includes('--files')) {
    mkdirSync(join(out, 'people/home'), { recursive: true });
    for (const f of ['0.json', '1.json']) {
      const whole = read(join(from, 'people', f));
      if (whole.length + 2 > 960000) throw new Error(`people/${f} is too long`);
    }
    const shared = ['0.json', '1.json'].map((f) => read(join(from, 'people', f))).join(''), pieces = Array.from({ length: Math.ceil(shared.length / Most) }, (_, i) => shared.slice(i * Most, (i + 1) * Most));
    pieces.forEach((p, i) => writeFileSync(join(out, 'people', `${i}.json`), JSON.stringify(p)));
    copyFileSync(join(from, 'people/home/0.json'), join(out, 'people/home/0.json'));
  }
  const home = opened(join(from, 'home-village'));
  for (const place of list.places) {
    const to = join(out, place.key), { kind } = place.rumour;
    rmSync(to, { recursive: true, force: true });
    mkdirSync(to, { recursive: true });
    const parts = cut(closed(kind === 'dawn' ? dawn(place, home) : sea(place, home)), Most);
    parts.forEach((p, i) => writeFileSync(join(to, `${i}.json`), p));
    const rest = kind === 'dawn' ? cut(closed(opened(join(from, 'home-village'), 'later-')), Most) : [];
    rest.forEach((p, i) => writeFileSync(join(to, `later-${i}.json`), p));
    if (kind === 'dawn') copyFileSync(join(from, 'home-village/paint.webp'), join(to, 'paint.webp'));
    if (kind !== 'noon') writeFileSync(join(out, `talk-${place.key}.json`), JSON.stringify(talks(place)));
    writeFileSync(join(out, `sound-${place.key}.json`), JSON.stringify(sounds(place)));
    copyFileSync(join(walk, 'page/sound-the-cay-0.json'), join(out, `sound-${place.key}-0.json`));
    const picture = join(here, 'pictures', `${place.key}.jpg`);
    if (existsSync(picture)) copyFileSync(picture, join(out, `${place.key}.jpg`));
    said.push({ key: place.key, name: place.name, line: place.line, tale: place.tale, parts: parts.length, later: rest.length, sound: true, bytes: readdirSync(to).reduce((n, f) => n + statSync(join(to, f)).size, 0), folk: 'home', folks: 1, picture: existsSync(picture) ? `${place.key}.jpg` : null });
  }
  writeFileSync(join(out, 'places.json'), JSON.stringify({ title: list.title, said: list.said, people: 2, places: said }, null, 1));
  const all = readdirSync(out, { recursive: true, encoding: 'utf8' }).map((f) => join(out, f)).filter((f) => !statSync(f).isDirectory()), sum = all.reduce((n, f) => n + statSync(f).size, 0);
  console.log(`rumours: ${all.length} files, ${(sum / 1e6).toFixed(1)} MB; ${said.map((p) => `${p.key} ${(p.bytes / 1e6).toFixed(2)}`).join(', ')}`);
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) main();
