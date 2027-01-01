// Makes the page of the great fall one can walk behind (634), out/great-fall.html: its gorge, rock, water, stones, plants and way as the game's own plain C# makes them (tools/ashore-bench/Laid/RiverPage.cs, great-page), drawn by the game's own shaders turned to the page's language (tools/walk-page/hlsl.mjs), its sounds the game's own recipes, all in one file. Usage: node tools/great-fall-page/make.mjs [--page (the page alone, the place as it was made last)] [--world 1 --island 537591904].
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
const Handed = ['Core.hlsl', 'Lighting.hlsl', 'CloudShadow.hlsl', 'Air.hlsl', 'FireLight.hlsl'];
const Round = JSON.parse(readFileSync(join(here, 'round.json'), 'utf8'));
const said = (name, or) => (process.argv.includes(`--${name}`) ? process.argv[process.argv.indexOf(`--${name}`) + 1] : or);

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
  const pass = readFileSync(join(shaders, file), 'utf8').split('HLSLPROGRAM')[1].split('ENDHLSL')[0], reads = (f) => readFileSync(join(shaders, f), 'utf8');
  const text = brought({ from: file, text: pass }, { handed: Handed, has, hasNot, reads });
  const turned_ = glsl(without(without(text, /struct Attributes/), /Varyings Vert\(/)).replace(/^\s*(float _RiverClock(, _GlintLess)?|vec4 _SunDirection|TEXTURE2D(_X)?\(\w+\)|SAMPLER\(\w+\)|TEXTURE2D\(\w+\); SAMPLER\(\w+\));$/gm, '');
  return turned_.replace(/vec([234]) (\w+) = (\d\.\d);/g, 'vec$1 $2 = vec$1($3);').replace(/vec4 (\w+) = 0\.5, (\w+) = 0\.5;/g, 'vec4 $1 = vec4(0.5), $2 = vec4(0.5);').replace(/vec3 (\w+) = 0\.0, (\w+) = 0\.0;/g, 'vec3 $1 = vec3(0.0), $2 = vec3(0.0);').replace(/, (\d\.\d)\)(?= \* (?:0\.\d|Finest))/g, ', vec2($1))').split(/(?=^vec4 \w+\()/m).map((f) => (f.startsWith('vec4 ') ? f.replace(/return 0\.0;/g, 'return vec4(0.0);') : f)).join('');
}

function pressed() {
  for (const f of readdirSync(build).filter((f) => /^leaves.*rgba$/.test(f))) execFileSync('python3', ['-c', Pressed, join(build, f), join(build, f.replace('rgba', 'webp'))]);
}

function made() {
  const dll = join(root, 'tools/ashore-bench/build/laid/ashorelaid.dll'), run = (...a) => execFileSync('dotnet', a, { cwd: root, stdio: ['ignore', 'pipe', 'inherit'] });
  run('build', join(root, 'tools/ashore-bench/Laid'), '-c', 'Release', '-o', dirname(dll), '-v', 'q', '--nologo', '-clp:ErrorsOnly');
  mkdirSync(build, { recursive: true });
  console.log(String(run(dll, 'great-page', build, said('world', '1'), said('island', '537591904'))).trim());
  pressed();
  const heard = join(build, 'sounds');
  if (existsSync(join(heard, 'loop4.mp3')) && !process.argv.includes('--sounds')) return;
  run(dll, 'river-sounds', heard);
  for (const f of readdirSync(heard).filter((f) => f.endsWith('.wav'))) execFileSync('ffmpeg', ['-y', '-loglevel', 'error', '-i', join(heard, f), '-c:a', 'libmp3lame', '-b:a', '56k', join(heard, f.replace('wav', 'mp3'))]);
}

const Lived = ['RiverLife:new0,Step,trout,frogs,perches,pools,stands,calls,splashes,croaker,heardAt', 'RiverTrout:new0,home,hides,up,own,size', 'RiverFrog:new0,sits,dives,own', 'RiverLifeShape:Seen', 'RiverPieces+Piece:new0,Empty,at,normal,tint,more,tris', 'RiverHeard:new1,From,points', 'RiverSounding:at,strength', 'OldFireBurns:new2,Step,Burning,Burns', 'PatchAir:new3', 'RiverTrunk:new0,from,to'];
const Handled = ['RiverLife$', 'RiverTrout$', 'RiverFrog$', 'RiverLifeShape$', 'RiverPieces_Piece$', 'RiverHeard$', 'RiverSounding$', 'Vector3$', 'OldFireBurns$', 'PatchAir$', 'RiverTrunk$'];

function lived() {
  const kept = join(build, 'lived.js');
  if (!process.argv.includes('--page') || !existsSync(kept)) writeFileSync(kept, turned(Lived, join(build, 'lived-whole.js'), Handled));
  return `const game = (() => {\n${readFileSync(kept, 'utf8').replace(/^export /gm, '')}\nreturn { ${Handled.join(', ')} };\n})();`;
}

function sounds() {
  const from = join(build, 'sounds');
  return `const sounds = ${JSON.stringify(Object.fromEntries(readdirSync(from).filter((f) => f.endsWith('.mp3')).map((f) => [f.slice(0, -4), readFileSync(join(from, f)).toString('base64')])))};`;
}

const packed = (file) => gzipSync(readFileSync(file), { level: 9 }).toString('base64');

export function make() {
  mkdirSync(out, { recursive: true });
  if (!process.argv.includes('--page') || !existsSync(join(build, 'river.bin'))) made();
  const paints = {
    pool: drawn('RiverWater.shader', ['_RIVER_POOL', '_RIVER_BROWN'], ['_RIVER_FALL', '_RIVER_TORN', '_RIVER_GREAT']), falls: drawn('RiverWater.shader', ['_RIVER_TORN', '_RIVER_GREAT'], ['_RIVER_FALL', '_RIVER_POOL', '_RIVER_BROWN']),
    things: drawn('RiverThings.shader', ['_RIVER_HOLLOWED'], ['_RIVER_SPRAYED']),
  };
  const scenes = [
    `<script type="application/json" id="told-fall">${readFileSync(join(build, 'river.json'), 'utf8')}</script>`, `<script type="text/plain" id="river-fall">${packed(join(build, 'river.bin'))}</script>`, `<script type="text/plain" id="torn">${packed(join(build, 'torn.rgba'))}</script>`,
    ...readdirSync(build).filter((f) => f.endsWith('.webp')).sort().map((f) => `<script type="text/plain" class="leaves-fall">${readFileSync(join(build, f)).toString('base64')}</script>`),
  ].join('\n');
  const text = page('index.html')
    .replace('/*css*/', () => page('page.css'))
    .replace('/*looks*/', () => `const paint = ${JSON.stringify(paints)};\n${lived()}\n${sounds()}\n${page('looks.js')}\n${page('alive.js')}`)
    .replace('/*main*/', () => page('main.js'))
    .replace('{round}', () => `Round ${Round.round} (brief 646), ${Round.on}`)
    .replace('{scenes}', () => scenes);
  writeFileSync(join(out, 'great-fall.html'), text);
  console.log(`great-fall.html: ${(text.length / 1048576).toFixed(1)} MB`);
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) make();
