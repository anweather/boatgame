// Makes the people of the walk page (people/, kept in the repository, copied into the page by make.mjs) from a clone that holds the game's own people (Scripts/People and People/Cities, feature/149-nine-peoples until it is merged): the ten builds and what they do, once for every town (people/), and each city's own outfits (people/<city>/), packed as the towns are packed. A city's near figures are not kept anywhere: `city_game.py near <folder> <cities>` in that clone's study writes them. Usage: node tools/walk-page/folk.mjs <the clone> [--near <folder> --only cap,bone (cities; all when not said)] [--shared (the ten builds too)].
import { execFileSync } from 'node:child_process';
import { mkdirSync, mkdtempSync, readFileSync, readdirSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { cut } from './make.mjs';
import { printOf } from './towns.mjs';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..');
export const Peoples = ['', 'home', 'cap', 'cone', 'salt'], fromOf = (city) => ['tools/walk-page/Folk', 'unity/Assets/Boat/People/Moves', 'unity/Assets/Boat/People/bodies.txt', ...(city ? ['unity/Assets/Boat/People/Cities', 'docs/design/studies/149-figures/people/making'] : ['unity/Assets/Boat/People/Whole', 'unity/Assets/Boat/People/Crowd', 'unity/Assets/Boat/People/people.txt', 'unity/Assets/Boat/People/parts.txt']), ...['PersonShape', 'CrowdMesh', 'PersonActs', 'PersonActing', 'PersonHands', 'PersonPose', 'PersonThings', 'PersonTurns', 'PersonBones', 'PersonFrame', 'PersonMove', 'MovePlayer', 'PeopleRows'].map((f) => `unity/Assets/Boat/Scripts/People/${f}.cs`)];
export const stampOf = (city) => join(here, 'people', city, 'made-from.txt');

function packed(from, city) {
  const to = join(here, 'people', city);
  const head = readFileSync(join(from, 'folk.json')), size = Buffer.alloc(4);
  size.writeUInt32LE(head.length);
  const parts = cut(Buffer.concat([size, head, readFileSync(join(from, 'folk.bin'))]));
  mkdirSync(to, { recursive: true });
  for (const f of readdirSync(to)) if (f.endsWith('.json')) rmSync(join(to, f));
  parts.forEach((p, i) => writeFileSync(join(to, `${i}.json`), p));
  writeFileSync(stampOf(city), `${printOf(root, fromOf(city))}\n`);
  console.log(`folk: ${to}: ${parts.length} files, ${(parts.reduce((n, p) => n + p.length, 0) / 1e6).toFixed(2)} MB as sent`);
}

function main(args) {
  const taken = (n) => (args.includes(`--${n}`) ? args[args.indexOf(`--${n}`) + 1] : undefined), alive = resolve(args[0]), near = taken('near'), work = mkdtempSync(join(tmpdir(), 'walk-folk-')), cities = near ? (taken('only') ?? 'cap,bone,stilt,salt,rookery,hulks,chalk,cone,giant,home').split(',') : [];
  execFileSync('dotnet', ['build', join(here, 'Folk'), '-c', 'Release', '-v', 'q', '--nologo', `-p:Alive=${alive}`, '-o', join(work, 'bin')], { stdio: 'inherit' });
  for (const city of cities) {
    execFileSync('dotnet', [join(work, 'bin/folkmaker.dll'), alive, join(work, city), city, resolve(near)], { stdio: 'inherit' });
    packed(join(work, city), city);
  }
  if (!cities.length || args.includes('--shared')) {
    execFileSync('dotnet', [join(work, 'bin/folkmaker.dll'), alive, work], { stdio: 'inherit' });
    packed(work, '');
  }
  rmSync(work, { recursive: true });
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) main(process.argv.slice(2));
