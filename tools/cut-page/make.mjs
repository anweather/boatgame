// The page of the island cut in two (brief 421): node tools/cut-page/make.mjs [--page] writes tools/cut-page/out/: the page and, for each seed, the island as core/Experiments/CloudPeak/CutPaged.cs tells it, gzipped and in pieces under 0.9 MB. --page leaves the islands as they were made last.
import { execFileSync } from 'node:child_process';
import { copyFileSync, existsSync, mkdirSync, readFileSync, readdirSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { gzipSync } from 'node:zlib';
import { build, dotnet } from '../lib/core.mjs';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), out = join(here, 'out'), project = join(root, 'core/Experiments/CloudPeak/CloudPeak.csproj'), tool = join(dirname(project), 'bin/Release/net8.0/cloud-peak.dll');
export const Isles = { red: { seed: 421, cut: 66 }, honey: { seed: 77, cut: 137 } }, Most = 660000;

mkdirSync(out, { recursive: true });
for (const f of readdirSync(join(here, 'page'))) copyFileSync(join(here, 'page', f), join(out, f));
copyFileSync(join(here, '../walk-page/page/gl.js'), join(out, 'gl.js'));
if (!process.argv.includes('--page')) build(project);
for (const [name, { seed, cut }] of Object.entries(Isles)) {
  const folder = join(here, 'build', name);
  if (!process.argv.includes('--page') || !existsSync(join(folder, 'isle.bin'))) console.log(name, execFileSync(dotnet(), [tool, 'cut-page', folder, String(seed), String(cut)], { encoding: 'utf8' }).trim().split('\n').join('; '));
  const packed = gzipSync(readFileSync(join(folder, 'isle.bin')), { level: 9 }), n = Math.ceil(packed.length / Most), facts = JSON.parse(readFileSync(join(folder, 'isle.json'), 'utf8'));
  for (let k = 0; k < n; k++) writeFileSync(join(out, `${name}-${k}.json`), JSON.stringify(packed.subarray(k * Most, (k + 1) * Most).toString('base64')));
  writeFileSync(join(out, `${name}.json`), JSON.stringify({ ...facts, asked: undefined, parts: n, bytes: packed.length }));
  console.log(`${name}: ${n} pieces, ${(packed.length / 1e6).toFixed(1)} MB`);
}
