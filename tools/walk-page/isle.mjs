// Tells the strange islands anew for make.mjs, each into its `told` folder by its `isle` in places.json (the world's seed, the island's key, the box one walks in, a path worn). Usage: node tools/walk-page/isle.mjs <isletold.dll, built from Isle/ with -p:Isles=<a clone that plants the islands>> [key,key].
import { execFileSync } from 'node:child_process';
import { readFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), [tool, asked] = process.argv.slice(2);
for (const p of JSON.parse(readFileSync(join(here, 'places.json'), 'utf8')).places) if (p.isle && (!asked || asked.split(',').includes(p.key))) console.log(execFileSync('dotnet', [tool, join(here, p.told), ...p.isle], { encoding: 'utf8' }).split('\n').slice(-3).join('\n'));
