// Gathers the deep's sounds into page/clips.json and page/clips-N.json, none over 900,000 bytes: what tools/sound/town.py cut from recordings (docs/research/sound/deep.json) and what core/SoundRender made from numbers (`soundrender deep`), the latter as small MP3s; what a room gives back is kept as FLAC so that it stays whole. Needs ffmpeg. Usage: node tools/deep-by-ear/clips.mjs <cut folder> <sums folder>
import { execFileSync } from 'node:child_process';
import { mkdtempSync, readFileSync, readdirSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), page = join(here, 'page'), [cut, sums] = process.argv.slice(2), Most = 900000, read = (f) => JSON.parse(readFileSync(f, 'utf8')), town = join(root, 'unity/Assets/Resources/TownSound');
const made = Object.assign({}, ...readdirSync(sums).filter((f) => /^clips.*\.json$/.test(f)).map((f) => read(join(sums, f)))), work = mkdtempSync(join(tmpdir(), 'deep-clips-')), parts = [{}], clips = {}, Kbps = { 'hum-town': 72, 'hum-lullaby': 48 };
let size = 0;
function keeps(name, file, told) {
  const text = readFileSync(file).toString('base64');
  if (size + text.length > Most) {
    parts.push({});
    size = 0;
  }
  parts.at(-1)[name] = text;
  size += text.length;
  const { file: _, ...rest } = told;
  clips[name] = rest;
}
for (const [name, told] of Object.entries(read(join(cut, 'clips.json')))) keeps(name, join(cut, told.file), told);
const voices = read(join(town, 'cap-landing.json')).clips.voices;
keeps('voices', join(town, voices.file), voices);
for (const [name, told] of Object.entries(made)) {
  const to = join(work, `${name}.${told.answer ? 'flac' : 'mp3'}`), kbps = Kbps[name] ?? (name.startsWith('hum-') ? 56 : 40);
  execFileSync('ffmpeg', ['-y', '-v', 'error', '-i', join(sums, told.file), '-map_metadata', '-1', '-fflags', '+bitexact', '-flags:a', '+bitexact', ...(told.answer ? ['-c:a', 'flac', '-compression_level', '12'] : ['-c:a', 'libmp3lame', '-b:a', `${kbps}k`]), to]);
  keeps(name, to, told);
}
for (const f of readdirSync(page).filter((n) => /^clips-?\d*\.json$/.test(n))) rmSync(join(page, f));
parts.forEach((p, i) => writeFileSync(join(page, `clips-${i}.json`), JSON.stringify(p)));
writeFileSync(join(page, 'clips.json'), JSON.stringify({ parts: parts.length, clips }));
rmSync(work, { recursive: true });
console.log(`${Object.keys(clips).length} sounds, ${(parts.reduce((n, p) => n + JSON.stringify(p).length, 0) / 1e6).toFixed(2)} MB in ${parts.length} files`);
