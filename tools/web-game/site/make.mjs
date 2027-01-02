// Makes the web game's site into out/: the voyage as tools/walk-sail/make.mjs makes it, with the four places of places.json and nothing of any other (cut.mjs says what goes), the first screen round it (page/), the people with minds (../minds), every file named by a print of what it holds, so that a browser may keep it for ever, and lying packed beside itself (.br and .gz). index.html alone keeps its name. Usage: node tools/web-game/site/make.mjs [--whole (makes tools/walk-sail/out first; needs .NET 8; done by itself when it is not there; the places are made from the game's code whenever that has changed, tools/walk-page/towns.mjs)] [--quick (packed lightly, for trying)] [--base /somewhere/ (where the site lies on its host, / if not said)] [--speed (into out-speed/ instead: the speed test alone, one page with relative paths, no room and no server)] [--commit <commit> --date <its date> (which version this is, told at /version, small under the question at the end, and with what players say; the commit checked out if not said)]
import { createHash } from 'node:crypto';
import { execFileSync } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, readdirSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { availableParallelism } from 'node:os';
import { dirname, extname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { promisify } from 'node:util';
import { brotliCompress, constants, gzip } from 'node:zlib';
import { plainOf } from './plainfolk.mjs';
import { hangsOf } from '../../walk-page/page/hangs.js';
import { opened, unzipped } from '../../walk-page/page/town.js';
import { Says } from '../../walk-page/page/says.js';
import { code, foreign, Ours, Packed, Parts, rules, talk } from './cut.mjs';

export const here = dirname(fileURLToPath(import.meta.url)), out = join(here, 'out'), alone = join(here, 'out-speed'), Tried = ['the-cay', 'home-village'];
const sail = join(here, '../../walk-sail'), from = join(sail, 'out'), page = join(here, 'page'), pictures = join(here, 'pictures'), minds = join(here, '../minds'), room = ['..', 'build/tools/web-game'].map((d) => join(here, d, 'room/room.js')).find((f) => existsSync(f));
export const print = (bytes) => createHash('sha256').update(bytes).digest('hex').slice(0, 10);
const text = (folder, f) => readFileSync(join(folder, f), 'utf8'), named = (f, bytes) => f.replace(/(\.\w+)$/, `.${print(bytes)}$1`);

export function placesOf(all, only = Object.keys(Ours.places)) {
  const places = all.places.filter((p) => only.includes(p.key)).map(({ leg, tale, picture, ...p }) => ({ ...p, ...Ours.places[p.key], joins: p.joins?.filter((j) => only.includes(j.to)) }));
  return { title: Says.title, said: '', people: all.people, places };
}

export function versionOf(args = []) {
  const said = (name) => (args.includes(name) ? args[args.indexOf(name) + 1] : null), git = (...a) => execFileSync('git', a, { cwd: here, encoding: 'utf8', stdio: ['ignore', 'pipe', 'ignore'] }).trim();
  try {
    const commit = git('rev-parse', `${said('--commit') ?? 'HEAD'}^{commit}`);
    return { commit, date: said('--date') ?? new Date(git('show', '-s', '--format=%cI', commit)).toISOString() };
  } catch {
    return said('--commit') ? { commit: said('--commit'), date: said('--date') ?? '' } : null;
  }
}

const dayOf = (date) => (date ? `, ${new Date(date).toLocaleDateString('en-US', { day: 'numeric', month: 'long', year: 'numeric', timeZone: 'UTC' })}` : ''), wordOf = (version) => (version ? `Version ${version.commit.slice(0, 8)}${dayOf(version.date)}` : '');

async function wholeTown({ key, parts, later }) {
  const read = (n, stem = '') => Array.from({ length: n ?? 0 }, (_, i) => JSON.parse(text(join(from, key), `${stem}${i}.json`))), town = await opened(read(parts));
  if (later) town.more(await unzipped(read(later, 'later-')));
  return town;
}

async function data(only) {
  const all = placesOf(JSON.parse(text(from, 'places.json')), only);
  for (const p of all.places) p.hangs = hangsOf(await wholeTown(p));
  const files = new Map([['places.json', JSON.stringify(all)]]), take = (f, change = (v) => v) => files.set(f, change(readFileSync(join(from, f))));
  for (const f of ['crossing.json', 'raft.json', 'begins.json', 'letters-home.json', ...(all.places.some((p) => p.key === 'cap-landing') ? ['caps-far.json', 'day.json', 'letters-cap.json'] : []), ...(all.places.some((p) => p.key === 'cone-landing') ? ['cone-far.json', 'letters-cone.json'] : []), ...(all.places.some((p) => p.key === 'salt-quarter') ? ['salt-far.json', 'letters-salt.json'] : [])]) take(f);
  for (let i = 0; i < all.people; i++) take(`people/${i}.json`);
  files.set('people/plain.json', plainOf(Array.from({ length: all.people }, (_, i) => text(from, `people/${i}.json`))));
  for (const own of new Set(all.places.flatMap((p) => (p.folk ? [p.folk] : [])))) for (const f of readdirSync(join(from, 'people', own))) take(`people/${own}/${f}`);
  for (const { key } of all.places) {
    for (const f of readdirSync(join(from, key))) take(`${key}/${f}`);
    for (const f of readdirSync(from)) if (f === `sound-${key}.json` || (f.startsWith(`sound-${key}-`) && f.endsWith('.json'))) take(f);
    if (existsSync(join(from, `talk-${key}.json`))) take(`talk-${key}.json`, (b) => talk(String(b)));
  }
  return files;
}

const castOf = () => `export const Said = ${JSON.stringify({ places: JSON.parse(text(minds, 'places.json')), ...JSON.parse(text(minds, 'people.json')), story: JSON.parse(text(minds, 'story.json')), errands: JSON.parse(text(minds, 'errands.json')), matters: JSON.parse(text(minds, 'matters.json')) })};\n`;

const Named = /(from |import |import\()'\.\/([\w-]+)\.js'|new URL\('(?:\.\/)?([\w-]+)\.js', import\.meta\.url\)/g;

function scripts(first, entry) {
  const texts = new Map(first), seen = (name) => {
    if (texts.has(name)) return;
    const mine = [page, minds].find((d) => name !== 'says' && existsSync(join(d, `${name}.js`))), own = !!mine, all = text(mine ?? from, `${name}.js`);
    texts.set(name, (own ? all.replace(/^(\/\/[^\n]*\n)+/, '') : ['sails', 'crew', 'begins', 'rules'].includes(name) ? rules(all) : code(all)).replace(/^[ \t]+/gm, '').replace(/^import '\.\/speed\.js';\n/m, ''));
  };
  seen(entry);
  for (const [name] of texts) {
    const led = texts.get(name).replace(Named, (all, how, a, b) => (Parts.includes(a) ? all.replace(`./${a}.js`, './without.js') : all));
    texts.set(name, led);
    for (const [, , a, b] of led.matchAll(Named)) seen(a ?? b);
  }
  return texts;
}

export function laid(texts) {
  const names = new Map(), order = [], under = new Set(), visit = (name) => {
    if (names.has(name)) return;
    if (under.has(name)) throw new Error(`${name}.js asks for itself in a round`);
    under.add(name);
    const needs = [...texts.get(name).matchAll(Named)].map(([, , a, b]) => a ?? b);
    needs.forEach(visit);
    const done = texts.get(name).replace(Named, (all, how, a, b) => all.replace(`${a ?? b}.js`, names.get(a ?? b)));
    texts.set(name, done);
    names.set(name, named(`${name}.js`, done));
    order.push(name);
  };
  [...texts.keys()].forEach(visit);
  return { names, order };
}

export function soonest(texts, name, met = new Set()) {
  if (met.has(name)) return met;
  met.add(name);
  for (const [, how, a] of texts.get(name).matchAll(/(from |import )'\.\/([\w-]+)\.[0-9a-f]{10}\.js'/g)) soonest(texts, a, met);
  return met;
}

export const said = (html) => html.replace(/\{says\.(\w+)\}/g, (_, k) => {
  if (typeof Says[k] !== 'string') throw new Error(`index.html asks for says.${k}, which says.js does not have`);
  return Says[k].replaceAll('&', '&amp;').replaceAll('<', '&lt;').replaceAll('"', '&quot;');
});

function aloneOf(html) {
  const without = html.replace(/<base [^>]*>\n/, '').replace(/ data-(room|base|version)="[^"]*"/g, '').replace(/<(section|form|ul) id="(ask|naming|lent|called|picked|worlds)"[\s\S]*?<\/\1>\n/g, '').replace(/<(label|a|p|button) id="(first-(name|fast|been|minds)|fresh|beside|more|worlds-note)"[\s\S]*?<\/\1>\n/g, '').replace(/<div id="bar">[\s\S]*?<\/section>\n/, '<div id="bar"></div>\n<div hidden id="panel"><i id="hour-said"></i><input id="hour" type="range"><input id="same" type="checkbox"><i id="same-row"></i><button id="back"></button><input id="words-size" type="range"><input id="words-glow" type="range"><input id="words-under" type="checkbox"></div>\n').replace(/<meta (name="(description|robots|referrer)"|property)[^>]*>\n/g, '');
  return without.replace(/<title>[^<]*<\/title>/, `<title>${Says.speedTitle}</title>`).replace(/<h1>[\s\S]*?<\/h1>/, `<h1>${Says.speedTitle}</h1>`);
}

async function packed(files, quick, out) {
  const br = promisify(brotliCompress), gz = promisify(gzip), todo = [...files].filter(([f]) => /\.(js|css|html|json)$/.test(f)), sizes = {};
  await Promise.all(Array.from({ length: Math.min(4, availableParallelism()) }, async () => {
    for (let one; (one = todo.pop()); ) {
      const [f, bytes] = one, body = Buffer.from(bytes), [b, g] = await Promise.all([br(body, { params: { [constants.BROTLI_PARAM_QUALITY]: quick ? 4 : 11, [constants.BROTLI_PARAM_LGWIN]: 22, [constants.BROTLI_PARAM_SIZE_HINT]: body.length } }), gz(body, { level: quick ? 3 : 9 })]);
      writeFileSync(join(out, `${f}.br`), b);
      writeFileSync(join(out, `${f}.gz`), g);
      sizes[f] = b.length;
    }
  }));
  return sizes;
}

export async function make({ quick = false, whole = false, base = '/', speed = false, version = versionOf() } = {}) {
  if (!/^\/([\w.-]+\/)*$/.test(base)) throw new Error('--base begins and ends with a stroke: / or /boat/');
  execFileSync('node', [join(sail, '../walk-page/towns.mjs'), '--stale'], { stdio: 'inherit' });
  execFileSync('node', [join(sail, 'make.mjs'), '--towns', ...(whole || !existsSync(join(from, 'sails.js')) ? [] : ['--files'])], { stdio: 'inherit' });
  const files = new Map(), at = {}, entry = speed ? 'alone' : 'start', to = speed ? alone : out, put = (f, bytes) => {
    const name = named(f, bytes);
    files.set(name, bytes);
    return name;
  };
  for (const [f, bytes] of await data(speed ? Tried : undefined)) at[f] = put(f, bytes);
  const texts = scripts([['files', `const at = ${JSON.stringify(at)}, real = window.fetch.bind(window);\nwindow.fetch = (f, how) => real(typeof f === 'string' ? (at[f] ?? f) : f, typeof f === 'string' && at[f] ? { priority: ['people/', 'the-cay/', 'raft', 'crossing', 'begins', 'places'].some((p) => f.startsWith(p) && !f.includes('later')) ? 'high' : 'low', ...how } : how);\n`], ...(speed ? [] : [['cast', castOf()]])], entry), { names, order } = laid(texts);
  for (const n of order) files.set(names.get(n), texts.get(n));
  for (const f of readdirSync(pictures)) at[f] = put(f, readFileSync(join(pictures, f)));
  const css = (text(from, 'page.css') + text(page, 'site.css')).replace(/\/\*[\s\S]*?\*\//g, '').replace(/^[^\n]*who\.jpg[^\n]*\n/gm, '').replace(/url\(([\w-]+\.jpg)\)/g, (_, f) => `url(${at[f]})`), sheet = put('page.css', css);
  const its = room && !speed ? put('room.js', readFileSync(room)) : '', early = soonest(texts, entry), later = [...soonest(texts, 'main'), ...soonest(texts, 'voyage')].filter((n) => !early.has(n));
  const links = [...early].map((n) => `<link rel="modulepreload" href="${names.get(n)}">`).concat([...new Set(later)].map((n) => `<link rel="modulepreload" href="${names.get(n)}" fetchpriority="low">`)).join('\n');
  const html = said(text(page, 'index.html'));
  files.set('index.html', (speed ? aloneOf(html) : html).replaceAll('{base}', base).replace('{version}', version?.commit.slice(0, 8) ?? '').replace('{said}', wordOf(version)).replace('{room}', its).replace('{preloads}', links).replace('href="page.css"', `href="${sheet}"`).replace('src="start.js"', `src="${names.get(entry)}"`));
  if (version && !speed) files.set('version', JSON.stringify(version));
  for (const [f, bytes] of files) {
    if (!/\.(js|css|html|json)$/.test(f) || Packed.test(String(bytes))) continue;
    const word = foreign(String(bytes));
    if (word) throw new Error(`${f} still says "${word}"`);
  }
  rmSync(to, { recursive: true, force: true });
  for (const [f, bytes] of files) {
    mkdirSync(dirname(join(to, f)), { recursive: true });
    writeFileSync(join(to, f), bytes);
  }
  const sizes = speed ? {} : await packed(files, quick, to);
  return { files: [...files.keys()], sizes, texts, names };
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const args = process.argv.slice(2), { files, sizes } = await make({ quick: args.includes('--quick'), whole: args.includes('--whole'), speed: args.includes('--speed'), version: versionOf(args), base: args.includes('--base') ? args[args.indexOf('--base') + 1] : '/' }), to = args.includes('--speed') ? alone : out;
  const sum = (want) => (files.filter(want).reduce((n, f) => n + (sizes[f] ?? statSync(join(to, f)).size), 0) / 1e6).toFixed(2);
  console.log(`${to.slice(here.length + 1)}/: ${files.length} files, ${sum(() => true)} MB as sent; the code ${sum((f) => extname(f) === '.js')}, the cay ${sum((f) => f.startsWith('the-cay/'))}, the home village ${sum((f) => f.startsWith('home-village/'))}, the hill ${sum((f) => f.startsWith('home-hill/'))}, the near village ${sum((f) => f.startsWith('near-village/'))}, the caps ${sum((f) => /^(cap-landing|people\/cap)\/|^[a-z]+-cap(s-far|-landing)?[.-]/.test(f))}, the mountain ${sum((f) => /^(cone-landing|people\/cone)\/|^[a-z]+-cone(-landing)?[.-]|^cone-far/.test(f))}, the salt city ${sum((f) => /^(salt-quarter|people\/salt)\/|^[a-z]+-salt(-quarter)?[.-]|^salt-far/.test(f))}, the people ${sum((f) => f.startsWith('people/'))}`);
}
