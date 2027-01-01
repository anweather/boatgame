// Makes the page of the pass through broken ledges (699), out/ledges-pass.html, one file: its rock, ground, steps, trees and ferns as the game's own plain C# lays them (LandPlan/Ledges, Paths/Steps), the kit of steps itself turned to JavaScript so that the page's dials run the game's rule; the drawing is the page's own. Usage: node tools/ledges-page/make.mjs [--page (the page alone, the place as it was laid last)] [--cell 0.17].
import { execFileSync } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { gzipSync } from 'node:zlib';
import { kit } from './kit.mjs';

const here = dirname(fileURLToPath(import.meta.url)), build = join(here, 'build'), out = join(here, 'out'), data = join(build, 'data'), page = (name) => readFileSync(join(here, 'page', name), 'utf8');
const Round = JSON.parse(readFileSync(join(here, 'round.json'), 'utf8')), said = (name, or) => (process.argv.includes(`--${name}`) ? process.argv[process.argv.indexOf(`--${name}`) + 1] : or);

function laid() {
  execFileSync('dotnet', ['build', join(here, 'Maker'), '-c', 'Release', '-o', join(build, 'maker'), '-v', 'q', '--nologo', '-clp:ErrorsOnly'], { stdio: ['ignore', 'pipe', 'inherit'] });
  console.log(String(execFileSync('dotnet', [join(build, 'maker/ledgesmade.dll'), data, said('cell', '0.17')])).trim());
}

const packed = (name) => `<script type="text/plain" id="${name}">${gzipSync(readFileSync(join(data, `${name}.bin`)), { level: 9 }).toString('base64')}</script>`;

export function make() {
  const only = process.argv.includes('--page');
  mkdirSync(out, { recursive: true });
  if (!only || !existsSync(join(data, 'rock.bin'))) laid();
  if (!only || !existsSync(join(build, 'kit.js'))) kit();
  const Sums = 'const norm = (v) => { const l = Math.hypot(...v) || 1; return v.map((x) => x / l); }, cross = (a, b) => [a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0]], dot = (a, b) => a[0] * b[0] + a[1] * b[1] + a[2] * b[2];';
  const steps = `const kit = (() => {\n${readFileSync(join(build, 'kit.js'), 'utf8').replace(/^export /gm, '')}\nreturn { StepsLaid$, StepsShapes$, WornPath$, Vector2$ };\n})();`;
  const text = page('index.html')
    .replace('/*css*/', () => page('page.css'))
    .replace('/*looks*/', () => `${Sums}\n${steps}\n${page('looks.js')}\n${page('plants.js')}`)
    .replace('/*main*/', () => page('main.js'))
    .replace('{round}', () => `Round ${Round.round}, ${Round.on}.`)
    .replace('{scenes}', () => [`<script type="application/json" id="told">${readFileSync(join(data, 'pass.json'), 'utf8')}</script>`, ...['rock', 'ground', 'far', 'walk'].map(packed)].join('\n'));
  writeFileSync(join(out, 'ledges-pass.html'), text);
  console.log(`ledges-pass.html: ${(text.length / 1048576).toFixed(1)} MB`);
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) make();
