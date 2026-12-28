// Makes the listening page of the way into the hollow, whole, in out/: what the rock gives back at each place (Told, .NET, asked of DarkWay.cs by way.json), the dry clips (tools/sound/town.py by docs/research/sound/dark-by-ear.json, made in <clips>), the score and the page's own files; no file over 940,000 bytes. Usage: node tools/dark-by-ear/make.mjs [--clips <folder of town.py make>] [--told (ask the rock again)]
import { execFileSync } from 'node:child_process';
import { copyFileSync, existsSync, mkdirSync, readFileSync, readdirSync, statSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), out = join(here, 'out'), PartMost = 900000, args = process.argv.slice(2), read = (f) => JSON.parse(readFileSync(f, 'utf8'));
const town = join(root, 'unity/Assets/Resources/TownSound');
mkdirSync(out, { recursive: true });

if (args.includes('--told') || !existsSync(join(out, 'told.json'))) {
  execFileSync('dotnet', ['build', join(here, 'Told'), '-c', 'Release', '-v', 'q', '--nologo'], { stdio: ['ignore', 'ignore', 2] });
  console.log(execFileSync('dotnet', [join(here, 'Told/bin/Release/net8.0/darktold.dll'), 'tell', join(here, 'way.json'), join(out, 'told.json')], { encoding: 'utf8' }).trim());
}
if (args.includes('--clips')) {
  const folder = resolve(args[args.indexOf('--clips') + 1]), clips = read(join(folder, 'clips.json')), voices = read(join(town, 'cap-landing.json')).clips.voices, parts = [{}];
  let size = 0;
  for (const [name, file] of [...Object.keys(clips).map((n) => [n, join(folder, clips[n].file)]), ['voices', join(town, voices.file)]]) {
    const text = readFileSync(file).toString('base64');
    if (size + text.length > PartMost) {
      parts.push({});
      size = 0;
    }
    parts.at(-1)[name] = text;
    size += text.length;
  }
  writeFileSync(join(out, 'clips.json'), JSON.stringify({ parts: parts.length, clips: { ...clips, voices } }));
  parts.forEach((p, i) => writeFileSync(join(out, `clips-${i}.json`), JSON.stringify(p)));
}
for (const f of readdirSync(join(here, 'page'))) copyFileSync(join(here, 'page', f), join(out, f));
for (const f of ['way.json', 'score.json']) copyFileSync(join(here, f), join(out, f));
const spec = read(join(root, 'docs/research/sound/dark-by-ear.json')), used = new Set(Object.values(spec.clips).flatMap((c) => c.from.map((f) => f[0]))), more = read(join(root, 'docs/research/sound/cap-town.json')), spoken = more.clips.voices.from.map((f) => f[0]);
const credits = [...[...used].map((n) => spec.recordings[n]), ...[...new Set(spoken)].map((n) => more.recordings[n])].filter((r) => r.item).map(({ title, by, licence }) => ({ title, by, licence }));
writeFileSync(join(out, 'credits.json'), JSON.stringify(credits));
const sizes = readdirSync(out).map((f) => [f, statSync(join(out, f)).size]);
for (const [f, n] of sizes) if (n > 940000) throw new Error(`${f} is ${n} bytes, over 940,000`);
console.log(`${sizes.length} files, ${(sizes.reduce((n, s) => n + s[1], 0) / 1e6).toFixed(2)} MB`);
