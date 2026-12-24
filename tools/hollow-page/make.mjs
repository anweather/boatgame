// Makes the hollow's page into out/: runs the maker (Maker/, plain C#) unless told not to, packs its streams as base64 files of under 900,000 bytes, and lays the page's own files beside the parts of the walking page it uses. Usage: node tools/hollow-page/make.mjs [--shapes <folder already made>] [--quick] [--dark] [--page (the page's files alone)] [--chair (with the chair in it, into out-chair/, by the shapes already in out/)].
import { execFileSync, spawnSync } from 'node:child_process';
import { cpSync, existsSync, mkdirSync, readFileSync, readdirSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { gzipSync } from 'node:zlib';
import { hasNet, turner } from '../walk-code/make.mjs';

const Steps = { 8: 4, 9: 4, 10: 4, 11: 8, 12: 8, 13: 8, 14: 8, 15: 2, 16: 14, 17: 14, 18: 14 };

function closer(bytes, { corners: n, cells }) {
  for (const [s, step] of Object.entries(Steps)) {
    const from = s * n, small = s < 11 || s > 15;
    for (let i = from; i < from + n; i++) {
      const v = small ? (bytes[i] << 24) >> 24 : bytes[i], near = Math.round(v / step) * step;
      bytes[i] = small ? Math.max(-127, Math.min(127, near)) & 255 : v && Math.max(1, Math.min(255, near));
    }
  }
  let first = 0;
  for (const [layer, count] of cells) {
    for (let axis = 0; axis < 3; axis++) {
      const low = axis * 2 * n + first, high = low + n;
      for (let i = 0, was = 0; i < count; i++) {
        const v = bytes[low + i] | (bytes[high + i] << 8), kept = layer === 0 || layer === 4 ? v : v & 0xfffe, d = (kept - was) << 16 >> 16, z = (d << 1) ^ (d >> 31);
        was = kept;
        bytes[low + i] = z & 255;
        bytes[high + i] = (z >> 8) & 255;
      }
    }
    first += count;
  }
  return bytes;
}

const here = dirname(fileURLToPath(import.meta.url)), args = process.argv.slice(2), given = args.includes('--shapes') ? args[args.indexOf('--shapes') + 1] : null, out = join(here, args.includes('--chair') ? 'out-chair' : 'out'), walk = join(here, '../walk-page'), made = given ?? join(tmpdir(), 'hollow-made');
if (args.includes('--chair')) {
  if (!args.includes('--page')) args.push('--page');
  mkdirSync(out, { recursive: true });
  for (const f of readdirSync(join(here, 'out'))) if (/^((shapes|loose|air)-\d+|told)\.json$/.test(f)) cpSync(join(here, 'out', f), join(out, f));
}
rmSync(join(out, 'people'), { recursive: true, force: true });
mkdirSync(join(out, 'people/hollow'), { recursive: true });
if (!args.includes('--page')) {
  if (!given) {
    const bin = join(tmpdir(), 'hollow-bin');
    execFileSync('dotnet', ['build', join(here, 'Maker'), '-c', 'Release', '-o', bin, '-v', 'q', '--nologo'], { stdio: 'inherit' });
    execFileSync('dotnet', [join(bin, 'hollowmaker.dll'), made, ...['--quick', '--dark'].filter((a) => args.includes(a))], { stdio: 'inherit' });
  }
  for (const f of readdirSync(out)) if (/^(shapes|loose|air)-\d+\.json$/.test(f)) rmSync(join(out, f));
  const sent = {}, told = JSON.parse(readFileSync(join(made, 'told.json'), 'utf8'));
  for (const name of ['shapes', 'loose', 'air']) {
    const packed = gzipSync(name === 'shapes' ? closer(readFileSync(join(made, 'shapes.bin')), told) : readFileSync(join(made, `${name}.bin`)), { level: 9 }), each = 660000;
    sent[name] = Math.ceil(packed.length / each);
    for (let i = 0; i < sent[name]; i++) writeFileSync(join(out, `${name}-${i}.json`), JSON.stringify(packed.subarray(i * each, (i + 1) * each).toString('base64')));
  }
  writeFileSync(join(out, 'told.json'), JSON.stringify({ ...told, sent }));
}
for (const f of readdirSync(join(here, 'page'))) cpSync(join(here, 'page', f), join(out, f));
for (const f of ['gl.js', 'people.js', 'manners.js', 'words.js', 'rules.js', 'shaders.js']) cpSync(join(walk, 'page', f), join(out, f));
writeFileSync(join(out, 'body.js'), readFileSync(join(walk, 'page/body.js'), 'utf8').replace("import { Stride, Unit } from './town.js';", 'const Stride = 16, Unit = 0.002;'));
const folk = {};
for (const who of ['', 'hollow']) {
  const from = join(walk, 'people', who), whole = Buffer.concat(readdirSync(from).filter((f) => f.endsWith('.json')).sort().map((f) => Buffer.from(JSON.parse(readFileSync(join(from, f), 'utf8')), 'base64'))), each = 660000;
  folk[who || 'all'] = Math.ceil(whole.length / each);
  for (let i = 0; i * each < whole.length; i++) writeFileSync(join(out, 'people', who, `${i}.json`), JSON.stringify(whole.subarray(i * each, (i + 1) * each).toString('base64')));
}
writeFileSync(join(out, 'folk.json'), JSON.stringify(folk));
for (const f of ['cave.js', 'sounds.js']) cpSync(join(here, '../dark-by-ear/page', f), join(out, f));
const heard = join(here, '../../unity/Assets/Resources/TownSound'), every = JSON.parse(readFileSync(join(heard, 'cap-landing.json'), 'utf8')).clips, clips = Object.fromEntries(['market', 'voices', 'drops', 'tuff', 'children', 'quay'].map((n) => [n, every[n]]));
writeFileSync(join(out, 'clips.json'), JSON.stringify(clips));
for (const n of Object.keys(clips)) writeFileSync(join(out, `clip-${n}.json`), JSON.stringify(readFileSync(join(heard, clips[n].file)).toString('base64')));
if (args.includes('--chair')) {
  const from = join(here, 'chair');
  if (hasNet()) {
    const said = spawnSync('dotnet', [turner(), join(here, '../..'), join(from, 'rules-chair.js'), '--small', 'HollowChair', 'ChairForTwo', 'HollowSun'], { encoding: 'utf8', maxBuffer: 1e8 }), told = JSON.parse(said.stdout || '{}');
    if (!told.fine) throw new Error(`the chair's rule was not turned: ${(told.refused ?? [said.stderr]).join(' ')}`);
    writeFileSync(join(from, 'rules-chair.js'), `// The chair's rule, made from the game's HollowChair.cs by tools/hollow-page/make.mjs --chair and never changed here.\n${readFileSync(join(from, 'rules-chair.js'), 'utf8').replace(/^\s*\/\/.*\n/gm, '')}`);
  }
  for (const f of ['chair.js', 'company.js', 'laid.js', 'rounder.js', 'rules-chair.js', 'with.js']) cpSync(join(from, f), join(out, f));
  cpSync(join(walk, 'page/friends.js'), join(out, 'friends.js'));
  const page = readFileSync(join(here, 'page/index.html'), 'utf8'), swapped = readFileSync(join(from, 'swaps.json'), 'utf8');
  writeFileSync(join(out, 'index.html'), JSON.parse(swapped).reduce((t, [was, now]) => {
    if (!t.includes(was)) throw new Error(`index.html has no ${was}`);
    return t.replace(was, now);
  }, page));
  writeFileSync(join(out, 'page.css'), readFileSync(join(here, 'page/page.css'), 'utf8') + readFileSync(join(from, 'chair.css'), 'utf8'));
}
const files = readdirSync(out, { recursive: true }).map((f) => join(out, f)).filter((f) => statSync(f).isFile()), sizes = files.map((f) => statSync(f).size);
if (Math.max(...sizes) > 940000 || files.length > 250) throw new Error(`too large: ${files[sizes.indexOf(Math.max(...sizes))]}, ${files.length} files`);
console.log(`hollow: ${files.length} files, ${(sizes.reduce((a, b) => a + b, 0) / 1e6).toFixed(1)} MB in ${out}${existsSync(join(out, 'index.html')) ? '' : ' (no page)'}`);
