// Makes the people of the walk page once for all its towns (people/, kept in the repository, copied into the page by make.mjs): runs Folk/ against a clone that holds the game's own people (Scripts/People, feature/149-people-make-way until it is merged) and packs what it says as the towns are packed. Usage: node tools/walk-page/folk.mjs [<the clone, this one if not said>].
import { execFileSync } from 'node:child_process';
import { mkdirSync, mkdtempSync, readFileSync, readdirSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { cut } from './make.mjs';

const here = dirname(fileURLToPath(import.meta.url)), alive = resolve(process.argv[2] ?? join(here, '../..')), work = mkdtempSync(join(tmpdir(), 'walk-folk-')), to = join(here, 'people');
execFileSync('dotnet', ['build', join(here, 'Folk'), '-c', 'Release', '-v', 'q', '--nologo', `-p:Alive=${alive}`, '-o', join(work, 'bin')], { stdio: 'inherit' });
execFileSync('dotnet', [join(work, 'bin/folkmaker.dll'), alive, work], { stdio: 'inherit' });
const head = readFileSync(join(work, 'folk.json')), size = Buffer.alloc(4);
size.writeUInt32LE(head.length);
const parts = cut(Buffer.concat([size, head, readFileSync(join(work, 'folk.bin'))]));
mkdirSync(to, { recursive: true });
for (const f of readdirSync(to)) if (f.endsWith('.json')) rmSync(join(to, f));
parts.forEach((p, i) => writeFileSync(join(to, `${i}.json`), p));
rmSync(work, { recursive: true });
console.log(`folk: ${parts.length} files, ${(parts.reduce((n, p) => n + p.length, 0) / 1e6).toFixed(2)} MB as sent`);
