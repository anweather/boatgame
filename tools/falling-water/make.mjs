// Makes the page of falling water (620), out/falling-water.html: the falls as the game's own C# makes them (Made/), drawn by the game's own shader turned to the page's language (tools/walk-page/hlsl.mjs), beside the photograph. Every round is kept in rounds/<name>/ (its shader, its corners, its picture), so that the page can show them all; `now` is what stands in unity/ this minute. Usage: node tools/falling-water/make.mjs [--keep <name> (keeps what stands now as that round)] [--old (with --keep, the one sheet of before)] [--page (the C# as it was made last)].
import { execFileSync } from 'node:child_process';
import { cpSync, existsSync, mkdirSync, readFileSync, readdirSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { gzipSync } from 'node:zlib';
import { brought, glsl } from '../walk-page/hlsl.mjs';

export const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), build = join(here, 'build'), out = join(here, 'out');
const shaders = join(root, 'unity/Assets/Boat/Scripts/Land/Shaders'), Handed = ['Core.hlsl', 'Lighting.hlsl', 'Air.hlsl'], args = process.argv.slice(2);
const Names = ['wide', 'tall', 'thin'];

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

function drawn(has, hasNot) {
  const pass = readFileSync(join(shaders, 'RiverWater.shader'), 'utf8').split('HLSLPROGRAM')[1].split('ENDHLSL')[0], reads = (f) => readFileSync(join(shaders, f), 'utf8');
  const text = brought({ from: 'RiverWater.shader', text: pass }, { handed: Handed, has, hasNot, reads });
  const said = glsl(without(without(text, /struct Attributes/), /Varyings Vert\(/)).replace(/^\s*(float _RiverClock, _GlintLess|vec4 _SunDirection|TEXTURE2D\(\w+\)|SAMPLER\(\w+\)|TEXTURE2D\(\w+\); SAMPLER\(\w+\));$/gm, '');
  return said.replace(/vec4 (\w+) = 0\.5, (\w+) = 0\.5;/g, 'vec4 $1 = vec4(0.5), $2 = vec4(0.5);').replace(/vec3 (\w+) = 0\.0, (\w+) = 0\.0;/g, 'vec3 $1 = vec3(0.0), $2 = vec3(0.0);').replace(/, (\d\.\d)\)(?= \* (?:0\.\d|Finest))/g, ', vec2($1))').split(/(?=^vec4 \w+\()/m).map((f) => (f.startsWith('vec4 ') ? f.replace(/return 0\.0;/g, 'return vec4(0.0);') : f)).join('');
}

const pressed = "import sys\nfrom PIL import Image\nImage.frombytes('RGBA', (int(sys.argv[3]),) * 2, open(sys.argv[1], 'rb').read()).save(sys.argv[2])";

function made(old) {
  const dll = join(build, 'made/fallmade.dll'), run = (...a) => String(execFileSync('dotnet', a, { cwd: root, stdio: ['ignore', 'pipe', 'inherit'] })).trim();
  run('build', join(here, 'Made'), '-c', 'Release', '-o', dirname(dll), '-v', 'q', '--nologo', '-clp:ErrorsOnly');
  console.log(run(dll, join(build, 'now'), ...(old ? ['old'] : [])));
}

function keeps(folder, old) {
  mkdirSync(folder, { recursive: true });
  writeFileSync(join(folder, 'fall.glsl'), drawn([old ? '_RIVER_FALL' : '_RIVER_TORN'], old ? ['_RIVER_TORN', '_RIVER_POOL'] : ['_RIVER_FALL', '_RIVER_POOL']));
  const pooled = readFileSync(join(shaders, 'RiverWater.shader'), 'utf8').includes('_RIVER_POOL');
  if (!old && pooled) writeFileSync(join(folder, 'pool.glsl'), drawn(['_RIVER_POOL'], ['_RIVER_FALL', '_RIVER_TORN']));
  const now = join(build, 'now');
  for (const n of Names) {
    const v = readFileSync(join(now, `${n}.bin`)), t = readFileSync(join(now, `${n}-tris.bin`)), short = Uint16Array.from(new Int32Array(t.buffer, t.byteOffset, t.length / 4));
    writeFileSync(join(folder, `${n}.gz`), gzipSync(Buffer.concat([Buffer.from(Uint32Array.of(v.length / 60).buffer), v, Buffer.from(short.buffer)]), { level: 9 }));
  }
  if (!old && existsSync(join(now, 'torn.rgba')) && readFileSync(join(folder, 'fall.glsl'), 'utf8').includes('_TornPicture')) {
    const raw = readFileSync(join(now, 'torn.rgba'));
    writeFileSync(join(folder, 'torn.gz'), gzipSync(raw, { level: 9 }));
  }
  writeFileSync(join(folder, 'falls.json'), readFileSync(join(now, 'falls.json')));
}

const kept = (folder) => Object.fromEntries(readdirSync(folder).map((f) => [f.split('.')[0], f.endsWith('.gz') ? readFileSync(join(folder, f)).toString('base64') : f.endsWith('.json') ? JSON.parse(readFileSync(join(folder, f), 'utf8')) : readFileSync(join(folder, f), 'utf8')]));

export function make() {
  mkdirSync(join(build, 'now'), { recursive: true });
  mkdirSync(out, { recursive: true });
  const old = args.includes('--old'), name = args.includes('--keep') ? args[args.indexOf('--keep') + 1] : null;
  if (!args.includes('--page')) made(old);
  if (!args.includes('--only-rounds')) keeps(join(build, 'round-now'), old);
  if (name) cpSync(join(build, 'round-now'), join(here, 'rounds', name), { recursive: true });
  const order = JSON.parse(readFileSync(join(here, 'rounds/order.json'), 'utf8')), rounds = Object.fromEntries(order.filter((r) => existsSync(join(here, 'rounds', r.name))).map((r) => [r.name, { ...kept(join(here, 'rounds', r.name)), said: r.said }]));
  if (args.includes('--with-now')) rounds.now = { ...kept(join(build, 'round-now')), said: 'now' };
  const water = drawn([], ['_RIVER_FALL', '_RIVER_TORN', '_RIVER_POOL']), page = (f) => readFileSync(join(here, 'page', f), 'utf8');
  const photos = JSON.parse(page('photographs.json')).map((p) => ({ ...p, data: readFileSync(join(here, 'page', p.file)).toString('base64') }));
  const text = page('index.html').replace('/*css*/', () => page('page.css')).replace('/*data*/', () => `const rounds = ${JSON.stringify(rounds)}, waterShader = ${JSON.stringify(water)}, photographs = ${JSON.stringify(photos)}, made_on = ${JSON.stringify(new Date().toLocaleDateString('en-GB', { day: 'numeric', month: 'long', year: 'numeric' }))};`.replaceAll('</', '<\\/')).replace('/*looks*/', () => page('looks.js')).replace('/*main*/', () => page('main.js'));
  writeFileSync(join(out, 'falling-water.html'), text);
  console.log(`falling-water.html: ${(text.length / 1048576).toFixed(2)} MB, rounds ${Object.keys(rounds).join(' ')}`);
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) make();
