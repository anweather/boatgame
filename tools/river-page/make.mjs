// Makes the page of the river to follow (#1756): the valley's ground, water, stones, plants and way from the game's own plain C# (tools/ashore-bench/Laid/RiverPage.cs), its water and stones drawn by the game's own shaders turned to the page's language (tools/walk-page/hlsl.mjs), all in one file, out/river-to-follow.html. Usage: node tools/river-page/make.mjs [--page (the page alone, the river as it was made last)].
import { execFileSync } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, readdirSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { gzipSync } from 'node:zlib';
import { brought, glsl } from '../walk-page/hlsl.mjs';
import { turned } from '../walk-code/make.mjs';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), build = join(here, 'build'), out = join(here, 'out');
const shaders = join(root, 'unity/Assets/Boat/Scripts/Land/Shaders'), page = (name) => readFileSync(join(here, 'page', name), 'utf8');
const Pressed = "import sys\nfrom PIL import Image\nImage.frombytes('RGBA', (2048, 1024), open(sys.argv[1], 'rb').read()).save(sys.argv[2], quality=82, alpha_quality=90, exact=True)";
const Handed = ['Core.hlsl', 'Lighting.hlsl', 'CloudShadow.hlsl', 'Air.hlsl'];

function without(text, from) {
  const at = text.search(from);
  if (at < 0) return text;
  let k = text.indexOf('{', at), deep = 0;
  do {
    deep += text[k] === '{' ? 1 : text[k] === '}' ? -1 : 0;
    k++;
  } while (deep);
  return text.slice(0, at) + text.slice(text[k] === ';' ? k + 1 : k);
}

export function drawn(file, has, hasNot) {
  const whole = readFileSync(join(shaders, file), 'utf8'), pass = whole.split('HLSLPROGRAM')[1].split('ENDHLSL')[0];
  const text = brought({ from: file, text: pass }, { handed: Handed, has, hasNot });
  return glsl(without(without(text, /struct Attributes/), /Varyings Vert\(/)).replace(/^\s*(float _RiverClock|vec4 _SunDirection);$/gm, '');
}

const Other = ['1', '538116144', '70', '-90'];

function pressed() {
  for (const folder of [build, join(build, 'other')]) for (const f of readdirSync(folder).filter((f) => f.endsWith('.rgba'))) execFileSync('python3', ['-c', Pressed, join(folder, f), join(folder, f.replace('rgba', 'webp'))]);
}

const scene = (name, folder) => [
  `<script type="application/json" id="told-${name}">${readFileSync(join(folder, 'river.json'), 'utf8')}</script>`,
  `<script type="text/plain" id="river-${name}">${gzipSync(readFileSync(join(folder, 'river.bin')), { level: 9 }).toString('base64')}</script>`,
  ...readdirSync(folder).filter((f) => f.endsWith('.webp')).sort().map((f) => `<script type="text/plain" class="leaves-${name}">${readFileSync(join(folder, f)).toString('base64')}</script>`),
].join('\n');

function made() {
  const dll = join(root, 'tools/ashore-bench/build/laid/ashorelaid.dll'), run = (...a) => execFileSync('dotnet', a, { cwd: root, stdio: ['ignore', 'pipe', 'inherit'] });
  run('build', join(root, 'tools/ashore-bench/Laid'), '-c', 'Release', '-o', dirname(dll), '-v', 'q', '--nologo', '-clp:ErrorsOnly');
  console.log(String(run(dll, 'river-page', build)).trim());
  const heard = join(build, 'sounds');
  run(dll, 'river-sounds', heard);
  console.log(String(run(dll, 'river-page', join(build, 'other'), ...Other)).trim());
  for (const f of readdirSync(heard).filter((f) => f.endsWith('.wav'))) execFileSync('ffmpeg', ['-y', '-loglevel', 'error', '-i', join(heard, f), '-c:a', 'libmp3lame', '-b:a', '48k', join(heard, f.replace('wav', 'mp3'))]);
  pressed();
}

const Lived = ['RiverLife:new0,Step,trout,frogs,perches,pools,stands,calls,splashes,croaker,heardAt', 'RiverTrout:new0,home,hides,up,own,size', 'RiverFrog:new0,sits,dives,own', 'RiverLifeShape:Seen', 'RiverPieces+Piece:new0,Empty,at,normal,tint,more,tris', 'RiverHeard:new1,From,points', 'RiverSounding:at,strength'];
const Handled = ['RiverLife$', 'RiverTrout$', 'RiverFrog$', 'RiverLifeShape$', 'RiverPieces_Piece$', 'RiverHeard$', 'RiverSounding$', 'Vector3$'];

function lived() {
  const kept = join(build, 'lived.js');
  if (!process.argv.includes('--page') || !existsSync(kept)) writeFileSync(kept, turned(Lived, join(build, 'lived-whole.js'), Handled));
  return `const game = (() => {\n${readFileSync(kept, 'utf8').replace(/^export /gm, '')}\nreturn { ${Handled.join(', ')} };\n})();`;
}

function sounds() {
  const from = join(build, 'sounds');
  return `const sounds = ${JSON.stringify(Object.fromEntries(readdirSync(from).filter((f) => f.endsWith('.mp3')).map((f) => [f.slice(0, -4), readFileSync(join(from, f)).toString('base64')])))};`;
}

export function make() {
  mkdirSync(out, { recursive: true });
  if (!process.argv.includes('--page') || !existsSync(join(build, 'river.bin'))) made();
  const said = { water: drawn('RiverWater.shader', [], ['_RIVER_FALL']), falls: drawn('RiverWater.shader', ['_RIVER_FALL'], []), things: drawn('RiverThings.shader', [], []) };
  const text = page('index.html')
    .replace('/*css*/', () => page('page.css'))
    .replace('/*looks*/', () => `const paint = ${JSON.stringify(said)};\n${lived()}\n${sounds()}\n${page('looks.js')}\n${page('alive.js')}`)
    .replace('/*main*/', () => page('main.js'))
    .replace('{scenes}', () => `${scene('valley', build)}\n${scene('other', join(build, 'other'))}`);
  writeFileSync(join(out, 'river-to-follow.html'), text);
  console.log(`river-to-follow.html: ${(text.length / 1048576).toFixed(1)} MB`);
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) make();
