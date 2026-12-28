// Makes the fresh city's page (#1792): the city of one seed laid and packed by the ashore bench (Laid/FreshPage.cs), and the files of page/, in one folder. Usage: node tools/fresh-city-page/make.mjs [folder] [--seed 18] [--look (only page/ copied again)]
import { execFileSync } from 'node:child_process';
import { copyFileSync, mkdirSync, readdirSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), args = process.argv.slice(2), look = args.includes('--look'), seed = args.includes('--seed') ? args.splice(args.indexOf('--seed'), 2)[1] : '18', out = resolve(args.find((a) => !a.startsWith('--')) ?? join(here, 'out'));
mkdirSync(out, { recursive: true });
for (const f of readdirSync(join(here, 'page'))) copyFileSync(join(here, 'page', f), join(out, f));
if (!look) execFileSync('dotnet', ['run', '--project', join(root, 'tools/ashore-bench/Laid'), '-c', 'Release', '-v', 'q', '--', 'fresh-page', seed, out, '-paved-streets', '-chalk-houses', '-city-houses-whole'], { cwd: root, stdio: 'inherit' });
