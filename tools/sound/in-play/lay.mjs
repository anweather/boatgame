// What a place sounds like in the game itself, laid from what its web page has: `node tools/sound/in-play/lay.mjs <place>` reads tools/sound/in-play/<place>.json (which of the page's clips and sounds come along, and clips kept on another page's branch, what the game changes in them because it knows its own clouds, lift, rock and light, and what is new), takes the page's own clips out of its files as they are, makes the few that are sums (made.mjs), and writes unity/Assets/Resources/TownSound/<place>.json with its clips beside it, each with the settings Unity reads it by. The same in, the same out.
import { execFileSync } from 'node:child_process';
import { createHash } from 'node:crypto';
import { existsSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { DeepHearing$ } from '../../deep-by-ear/page/hearing.js';
import { made } from './made.mjs';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../../..'), sounds = join(root, 'unity/Assets/Resources/TownSound'), read = (f) => JSON.parse(readFileSync(f, 'utf8'));
export const Rate = 44100;

function meta(file, key) {
  if (existsSync(`${file}.meta`)) return;
  const like = readFileSync(join(sounds, 'gills.mp3.meta'), 'utf8');
  writeFileSync(`${file}.meta`, file.endsWith('.json') ? `fileFormatVersion: 2\nguid: ${key}\nTextScriptImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n` : like.replace(/guid: \w+/, `guid: ${key}`));
}

const keyOf = (name) => createHash('md5').update(`boat town sound ${name}`).digest('hex');

export function wav(samples, rate = Rate) {
  const b = Buffer.alloc(44 + samples.length * 2);
  b.write('RIFF', 0), b.writeUInt32LE(36 + samples.length * 2, 4), b.write('WAVEfmt ', 8), b.writeUInt32LE(16, 16), b.writeUInt16LE(1, 20), b.writeUInt16LE(1, 22), b.writeUInt32LE(rate, 24), b.writeUInt32LE(rate * 2, 28), b.writeUInt16LE(2, 32), b.writeUInt16LE(16, 34), b.write('data', 36), b.writeUInt32LE(samples.length * 2, 40);
  samples.forEach((v, i) => b.writeInt16LE(Math.round(Math.max(-1, Math.min(1, v)) * 32767), 44 + i * 2));
  return b;
}

const Tail = 0.05, Under = 48, Slice = 0.01;

function trimmed(file, takes) {
  const b = execFileSync('ffmpeg', ['-v', 'error', '-i', join(sounds, file), '-ac', '1', '-ar', String(Rate), '-f', 'f32le', '-'], { maxBuffer: 1 << 28 }), s = new Float32Array(b.buffer.slice(b.byteOffset, b.byteOffset + b.length)), step = Math.round(Slice * Rate);
  return takes.map(([from, long]) => {
    const levels = [];
    for (let i = Math.round(from * Rate); i + step <= Math.min(s.length, (from + long) * Rate); i += step) levels.push(Math.sqrt(s.subarray(i, i + step).reduce((n, v) => n + v * v, 0) / step));
    const least = Math.max(...levels) * 10 ** (-Under / 20), last = levels.findLastIndex((v) => v > least);
    return [+from.toFixed(4), +Math.min(long, (last + 1) * Slice + Tail).toFixed(4)];
  });
}

function pageClips(page) {
  const whole = {};
  for (let i = 0; i < page.town.parts; i++) for (const [name, text] of Object.entries(read(join(root, `${page.at}-${i}.json`)))) whole[name.split('+')[0]] = (whole[name.split('+')[0]] ?? '') + text;
  return whole;
}

const shown = (at) => (at.startsWith('tools/') ? read(join(root, at)) : JSON.parse(execFileSync('git', ['show', at], { cwd: root, maxBuffer: 1 << 28 }).toString())), kepts = new Map();

function keptOf(branch) {
  if (!kepts.has(branch)) {
    const from = branch.startsWith('tools/') ? `${branch}/` : `origin/${branch}:`, { parts, clips } = shown(`${from}clips.json`), whole = {};
    for (let i = 0; i < parts; i++) Object.assign(whole, shown(`${from}clips-${i}.json`));
    kepts.set(branch, { list: clips, whole });
  }
  return kepts.get(branch);
}

const Diagonal = Math.SQRT1_2, inTheHall = ([x, y, z]) => [-108 + (x - 309.5 - (z - 50)) * Diagonal, y, -58 + (x - 309.5 + z - 50) * Diagonal].map((v) => +v.toFixed(2));

const places = existsSync(join(here, 'the-deep-places.json')) ? read(join(here, 'the-deep-places.json')) : null, turned = ([x, y, z]) => [-x || 0, y, -z || 0], round3 = (v) => +v.toFixed(3);
const Dusk = 18.5, heart = (from, to) => (d) => DeepHearing$.Heart(d) * Math.max(0, Math.min(1, (d - from) / 4)) * Math.max(0, Math.min(1, (to - d) / 4)), byDepth = { body: DeepHearing$.Body, swell: DeepHearing$.Swell, laps: DeepHearing$.Laps, rain: DeepHearing$.Rain, crackle: (d) => DeepHearing$.Crackle(d, Dusk, 0), 'the heart above': heart(4, 22), 'the heart below': heart(18, 200) };

function deep({ homes, greets, pens, edge, ship, depth, crackles, ...s }) {
  const lived = places.homes.filter((h) => !['Stall', 'Bell', 'Skull'].includes(h.kind)), at = homes ? homes.map((who) => places.homes.find((h) => h.who === who).at) : greets !== undefined ? lived.filter((_, i) => i % 10 === greets).map((h) => h.at) : pens ? places.pens : ship ? [places.ship] : null;
  if (at) s.at = at.map(turned);
  if (edge) s.line = places.edge.map(turned);
  if (depth) s.high = [...Array.from({ length: 31 }, (_, i) => 60 - 2 * i).map((d) => [-d || 0, round3(byDepth[depth](d))]), [0.3, 0]];
  if (s.high?.some(([, v]) => Number.isNaN(v))) throw new Error(`"${s.name}" has a depth without a share`);
  if (crackles) s.hours = Array.from({ length: 24 }, (_, h) => [h, round3(DeepHearing$.Crackle(0, h, 0))]);
  return s;
}

const placed = (s) => (s.deep ? deep((({ deep: _, ...rest }) => rest)(s)) : laidOut(s));

const laidOut = ({ ways, ...s }) => (ways ? { ...s, ...(s.at ? { at: s.at.map(inTheHall) } : {}), ...(s.line ? { line: s.line.map(inTheHall) } : {}) } : s);

function lay(place) {
  const plan = read(join(here, `${place}.json`)), work = mkdtempSync(join(tmpdir(), 'in-play-')), clips = {}, list = [], cap = read(join(sounds, 'cap-landing.json')).clips;
  const page = plan.page ? { at: plan.page, town: read(join(root, `${plan.page}.json`)) } : null, whole = page ? pageClips(page) : {};
  const encoded = (name, from, arguments_ = []) => {
    const file = `${plan.short}-${name}.ogg`, to = join(work, file);
    execFileSync('ffmpeg', ['-y', '-v', 'error', '-i', from, '-ac', '1', ...arguments_, '-c:a', 'libvorbis', '-q:a', '3', '-fflags', '+bitexact', '-flags:a', '+bitexact', '-map_metadata', '-1', to]);
    const now = readFileSync(to), kept = join(sounds, file);
    if (!existsSync(kept) || !readFileSync(kept).equals(now)) writeFileSync(kept, now);
    meta(kept, keyOf(file));
    return file;
  };
  const pageFile = {};
  for (const [name, c] of Object.entries(plan.clips)) {
    if (c.kept) {
      const from = keptOf(c.kept), asked = from.list[c.clip ?? name], raw = join(work, `${name}.mp3`);
      writeFileSync(raw, Buffer.from(from.whole[c.clip ?? name], 'base64'));
      const file = encoded(name, raw, c.rate ? ['-ar', String(c.rate)] : []);
      clips[name] = { file, ...(asked.takes ? { takes: trimmed(file, asked.takes) } : { loop: asked.loop }) };
    } else if (c.cap) clips[name] = cap[c.cap].takes ? { file: cap[c.cap].file, takes: trimmed(cap[c.cap].file, cap[c.cap].takes) } : cap[c.cap];
    else if (c.made) {
      const { samples, takes, loop } = made[c.made]();
      const raw = join(work, `${name}.wav`);
      writeFileSync(raw, wav(samples));
      const file = encoded(name, raw);
      clips[name] = { file, ...(takes ? { takes: trimmed(file, takes) } : { loop }) };
    } else {
      const from = c.page ?? name, asked = page.town.clips[from], raw = join(work, `${from}.mp3`);
      if (!pageFile[from]) {
        writeFileSync(raw, Buffer.from(whole[from], 'base64'));
        pageFile[from] = encoded(from, raw, c.rate ? ['-ar', String(c.rate)] : []);
      }
      clips[name] = { file: pageFile[from], ...(c.takes ? { takes: c.takes } : asked.takes ? { takes: trimmed(pageFile[from], asked.takes) } : { loop: asked.loop }) };
    }
  }
  for (const s of page?.town.sounds ?? []) {
    if (s.walks || plan.leaves.includes(s.name)) continue;
    const changed = { ...s, ...plan.changes[s.name] };
    for (const k of Object.keys(changed)) if (changed[k] === null) delete changed[k];
    list.push(changed);
  }
  for (const name of [...(plan.leaves ?? []), ...Object.keys(plan.changes ?? {})]) if (!page.town.sounds.some((s) => s.name === name)) throw new Error(`the page has no sound called "${name}"`);
  list.push(...plan.sounds.map(placed));
  for (const s of list) if (!clips[s.clip]) throw new Error(`"${s.name}" asks for a clip ${s.clip} that the plan does not bring`);
  for (const name of Object.keys(clips)) if (!list.some((s) => s.clip === name)) throw new Error(`nothing plays the clip ${name}`);
  const wind = plan.wind ?? page?.town.wind, to = join(sounds, `${place}.json`);
  writeFileSync(to, `{\n "town": ${JSON.stringify(place)},\n "seed": ${plan.seed ?? page.town.seed},\n${wind ? ` "wind": ${JSON.stringify(wind)},\n` : ''} "clips": {\n${Object.entries(clips).map(([k, v]) => `  ${JSON.stringify(k)}: ${JSON.stringify(v)}`).join(',\n')}\n },\n "sounds": [\n${list.map((s) => `  ${JSON.stringify(s)}`).join(',\n')}\n ]\n}\n`);
  meta(to, keyOf(`${place}.json`));
  rmSync(work, { recursive: true });
  console.log(`lay: ${place}: ${list.length} sounds, ${Object.keys(clips).length} clips, ${(Object.values(clips).map((c) => c.file).filter((f, i, all) => all.indexOf(f) === i && f.startsWith(plan.short)).reduce((n, f) => n + readFileSync(join(sounds, f)).length, 0) / 1e6).toFixed(2)} MB of its own`);
}

if (process.argv[1] === fileURLToPath(import.meta.url) && process.argv[2]) lay(process.argv[2]);
