// Makes the castle town's page (#1824): lays the town from its recipe (core/Experiments/E1824), and puts page, shaders and town into one file that opens by itself. Usage: node tools/castle-town/make.mjs [folder] [--look (only page/ taken again)]
import { execFileSync } from 'node:child_process';
import { copyFileSync, mkdirSync, readFileSync, readdirSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { deflateRawSync } from 'node:zlib';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), args = process.argv.slice(2), out = resolve(args.find((a) => !a.startsWith('--')) ?? join(here, 'build'));
mkdirSync(out, { recursive: true });
if (!args.includes('--look')) execFileSync('dotnet', ['run', '--project', join(root, 'core/Experiments/E1824'), '-c', 'Release', '-v', 'q', '--', 'page', out], { cwd: root, stdio: 'inherit' });
for (const f of readdirSync(join(here, 'page'))) copyFileSync(join(here, 'page', f), join(out, f));

export const joined = (looks, main) => `${looks.replace(/^export const All = /m, 'const looks = {}; looks.All = ').replace(/^export /gm, '')}\n${main.replace(/^import .*looks\.js';$/m, '')}`;
const read = (f) => readFileSync(join(out, f), 'utf8'), town = deflateRawSync(readFileSync(join(out, 'town.bin')), { level: 9 }).toString('base64');
const whole = read('index.html').replace('<script type="module" src="main.js"></script>', () => `<script type="text/plain" id="town-json">${read('town.json').replaceAll('<', '\\u003c')}</script>\n<script type="text/plain" id="town-bin">${town}</script>\n<script type="module">\n${joined(read('looks.js'), read('main.js'))}\n</script>`);
writeFileSync(join(out, 'pinehold.html'), whole);
console.log(`${join(out, 'pinehold.html')}, ${(whole.length / 1e6).toFixed(1)} MB`);
