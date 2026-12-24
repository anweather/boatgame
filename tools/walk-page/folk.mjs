// Makes the people of the walk page (people/, kept in the repository, copied into the page by make.mjs) from a clone that holds the game's own people (Scripts/People and People/Cities, feature/149-nine-peoples until it is merged): the ten builds and what they do, once for every town (people/), and each city's own outfits (people/<city>/), packed as the towns are packed. A city's near figures are not kept anywhere: `city_game.py near <folder> <cities>` in that clone's study writes them. Usage: node tools/walk-page/folk.mjs <the clone> [--near <folder> --only cap,bone (cities; all when not said)] [--shared (the ten builds too)].
import { execFileSync } from 'node:child_process';
import { mkdirSync, mkdtempSync, readFileSync, readdirSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { cut } from './make.mjs';

const here = dirname(fileURLToPath(import.meta.url)), args = process.argv.slice(2), taken = (n) => (args.includes(`--${n}`) ? args[args.indexOf(`--${n}`) + 1] : undefined), alive = resolve(args[0]), near = taken('near'), work = mkdtempSync(join(tmpdir(), 'walk-folk-'));
const cities = near ? (taken('only') ?? 'cap,bone,stilt,salt,rookery,hulks,chalk,cone,giant,home').split(',') : [];

function packed(from, to) {
  const head = readFileSync(join(from, 'folk.json')), size = Buffer.alloc(4);
  size.writeUInt32LE(head.length);
  const parts = cut(Buffer.concat([size, head, readFileSync(join(from, 'folk.bin'))]));
  mkdirSync(to, { recursive: true });
  for (const f of readdirSync(to)) if (f.endsWith('.json')) rmSync(join(to, f));
  parts.forEach((p, i) => writeFileSync(join(to, `${i}.json`), p));
  console.log(`folk: ${to}: ${parts.length} files, ${(parts.reduce((n, p) => n + p.length, 0) / 1e6).toFixed(2)} MB as sent`);
}

execFileSync('dotnet', ['build', join(here, 'Folk'), '-c', 'Release', '-v', 'q', '--nologo', `-p:Alive=${alive}`, '-o', join(work, 'bin')], { stdio: 'inherit' });
for (const city of cities) {
  execFileSync('dotnet', [join(work, 'bin/folkmaker.dll'), alive, join(work, city), city, resolve(near)], { stdio: 'inherit' });
  packed(join(work, city), join(here, 'people', city));
}
if (!cities.length || args.includes('--shared')) {
  execFileSync('dotnet', [join(work, 'bin/folkmaker.dll'), alive, work], { stdio: 'inherit' });
  packed(work, join(here, 'people'));
}
rmSync(work, { recursive: true });
