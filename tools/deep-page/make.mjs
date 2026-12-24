// Makes the page of the city under the sea: runs the maker (Maker/, plain C#, .NET 8), lays its bytes so that they pack well, zips them, writes them as .json files under 940,000 bytes, and copies the page's own files beside, into out/. Usage: node tools/deep-page/make.mjs [--again (without building the maker)] [--page (the page's own files alone)].
import { execFileSync } from 'node:child_process';
import { cpSync, existsSync, mkdirSync, readFileSync, readdirSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { gzipSync } from 'node:zlib';

const here = dirname(fileURLToPath(import.meta.url)), out = join(here, 'out'), build = join(here, 'build'), Most = 930000, dotnet = existsSync('/root/.dotnet/dotnet') ? '/root/.dotnet/dotnet' : 'dotnet';

function laid(from, wide) {
  const n = from.length / wide, to = new Uint8Array(from.length);
  for (let c = 0; c < wide; c++) for (let i = 0, was = 0; i < n; i++) {
    const v = from[i * wide + c];
    to[c * n + i] = (v - was) & 255;
    was = v;
  }
  return to;
}

function packed(file) {
  const all = readFileSync(file), size = all.readUInt32LE(0), facts = JSON.parse(all.subarray(4, 4 + size).toString());
  let from = 4 + size;
  from += (4 - (from % 4)) % 4;
  const parts = [], sections = {}, wides = new Map(facts.meshes.flatMap((m) => [[`${m.name}-v`, 20], [`${m.name}-f`, m.wide ? 12 : 6]]));
  let at = 0;
  for (const [name, [start, long]] of Object.entries(facts.sections)) {
    const raw = all.subarray(from + start, from + start + long), wide = wides.get(name) ?? (/^things-/.test(name) ? 56 : name === 'sight' ? facts.sight.wide : /^(solid|air|toair)/.test(name) ? (name === 'air' ? 4 : 1) : 0), pad = (4 - (at % 4)) % 4;
    parts.push(Buffer.alloc(pad));
    at += pad;
    sections[name] = [at, long, long % wide === 0 ? wide : 0];
    parts.push(Buffer.from(sections[name][2] ? laid(raw, wide) : raw));
    at += long;
  }
  const head = Buffer.from(JSON.stringify({ ...facts, sections })), first = Buffer.alloc(4);
  first.writeUInt32LE(head.length);
  return Buffer.concat([first, head, Buffer.alloc((4 - (head.length % 4)) % 4), ...parts]);
}

mkdirSync(join(out, 'deep'), { recursive: true });
mkdirSync(build, { recursive: true });
for (const f of readdirSync(join(here, 'page'))) cpSync(join(here, 'page', f), join(out, f));
for (const f of ['gl.js', 'undershaders.js']) cpSync(join(here, '../walk-page/page', f), join(out, f));
for (const f of ['reef.js', 'skin.js', 'moves.js', 'turns.js', 'voice.js', 'hum.json', 'lines.json']) cpSync(join(here, '../reef-people/page', f), join(out, f));
mkdirSync(join(out, 'ear'), { recursive: true });
for (const f of readdirSync(join(here, '../deep-by-ear/page')).filter((f) => /^(heard|hearing|under)\.js$|^clips/.test(f))) cpSync(join(here, '../deep-by-ear/page', f), join(out, 'ear', f));
mkdirSync(join(out, 'third'), { recursive: true });
for (const f of readdirSync(join(here, '../third-note/page')).filter((f) => f.endsWith('.js'))) cpSync(join(here, '../third-note/page', f), join(out, 'third', f));
mkdirSync(join(out, 'people'), { recursive: true });
for (const f of readdirSync(join(here, '../reef-people/page/people')).filter((f) => f.startsWith('people'))) cpSync(join(here, '../reef-people/page/people', f), join(out, 'people', f));
if (!process.argv.includes('--page')) {
  if (!process.argv.includes('--again')) execFileSync(dotnet, ['build', join(here, 'Maker'), '-c', 'Release', '-o', join(build, 'maker'), '-v', 'q', '--nologo'], { stdio: 'inherit' });
  execFileSync(dotnet, [join(build, 'maker/deepmaker.dll'), join(build, 'deep.bin')], { stdio: 'inherit' });
  const zipped = gzipSync(packed(join(build, 'deep.bin')), { level: 9 }), text = zipped.toString('base64'), parts = Math.ceil(text.length / Most);
  rmSync(join(out, 'deep'), { recursive: true });
  mkdirSync(join(out, 'deep'));
  for (let i = 0; i < parts; i++) writeFileSync(join(out, 'deep', `${i}.json`), JSON.stringify(text.slice(i * Most, (i + 1) * Most)));
  writeFileSync(join(out, 'deep.json'), JSON.stringify({ parts }));
}
const files = readdirSync(out, { recursive: true }).map((f) => join(out, f)).filter((f) => statSync(f).isFile());
console.log(`make: ${files.length} files, ${(files.reduce((n, f) => n + statSync(f).size, 0) / 1e6).toFixed(1)} MB, the largest ${Math.max(...files.map((f) => statSync(f).size)).toLocaleString('en')} bytes`);
