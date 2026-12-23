// Lays the quay's page in out/: the walking page's own modules, the town in the caps and its people as they stand on pages/walk, this page's few files, and the game's C# turned to JavaScript. Usage: node tools/walk-code/make.mjs [--tree <a clone with the C#>] [--net <the published Wasm folder>]
import { execFileSync } from 'node:child_process';
import { copyFileSync, cpSync, existsSync, mkdirSync, readFileSync, readdirSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { gzipSync } from 'node:zlib';

export const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), out = join(here, 'out'), Types = ['SolidFolk', 'WordsLaid', 'TownStride'];
export const given = (name) => (process.argv.includes(name) ? process.argv[process.argv.indexOf(name) + 1] : null);
export const tree = () => resolve(given('--tree') ?? root);
export const turner = () => {
  const made = join(here, 'build/turner/turner.dll');
  if (!existsSync(made)) execFileSync('dotnet', ['publish', join(here, 'Turner'), '-c', 'Release', '-o', dirname(made)], { stdio: 'inherit' });
  return made;
};

export function laid() {
  mkdirSync(out, { recursive: true });
  const git = (...args) => execFileSync('git', args, { cwd: root, maxBuffer: 1e9 }), From = 'origin/pages/walk';
  if (!existsSync(join(out, 'places.json'))) {
    const names = String(git('ls-tree', '-r', '--name-only', From)).split('\n').filter((n) => /^(cap-landing\/|people\/(\d|cap\/)|places\.json)/.test(n));
    for (const n of names) {
      mkdirSync(dirname(join(out, n)), { recursive: true });
      writeFileSync(join(out, n), git('show', `${From}:${n}`));
    }
  }
  for (const n of readdirSync(join(here, '../walk-page/page'))) if (n.endsWith('.js')) copyFileSync(join(here, '../walk-page/page', n), join(out, n));
  for (const n of readdirSync(join(here, 'page'))) copyFileSync(join(here, 'page', n), join(out, n));
  const net = given('--net');
  if (!net) return;
  cpSync(join(net, 'wwwroot/_framework'), join(out, 'net/_framework'), { recursive: true });
  const all = readdirSync(join(out, 'net/_framework')).filter((n) => n.endsWith('.wasm'));
  writeFileSync(join(out, 'net/packed.json'), JSON.stringify(Object.fromEntries(all.map((n) => [n, gzipSync(readFileSync(join(out, 'net/_framework', n)), { level: 9 }).toString('base64')]))));
}

if (process.argv[1] === fileURLToPath(import.meta.url)) {
  laid();
  console.log(execFileSync('dotnet', [turner(), tree(), join(out, 'game.js'), ...Types], { encoding: 'utf8' }).trim());
}
