// Makes the page of the island with a dam (701), one file to open: the island told by core/Experiments/E0701, its rules turned from the game's C# by tools/walk-code, the castle page's leaves, and page/. Usage: node tools/dam-page/make.mjs [--look (page/ alone, the island and the rules as made last)] [--core <Boat.World.dll> (the island's own C# built over a core built before)]
import { execFileSync, spawnSync } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, readdirSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { gzipSync } from 'node:zlib';
import { turner } from '../walk-code/make.mjs';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), build = join(here, 'build'), out = join(here, 'out/the-dam.html'), args = process.argv.slice(2), read = (f) => readFileSync(f, 'utf8');
export const Asked = ['DamWater:new1,Turn,Step,One,Stored,Full,level,opened,flood,over,through,held,Horn', 'DamBelow:new2,At,Nearest,High,Carries,Step,barge,bargeHigh,x,z,bed,wayX,wayZ', 'DamBody:new3,Put,Step,Under,InLake,Water,x,y,z,borne,swimming'];

function rules() {
  const said = spawnSync('dotnet', [turner(), root, join(build, 'rules.js'), '--small', ...Asked], { encoding: 'utf8', maxBuffer: 1e8 }), told = JSON.parse(said.stdout || '{}');
  if (!told.fine) throw new Error(`not turned:\n  ${(told.refused ?? [said.stderr]).join('\n  ')}`);
}

function island() {
  const core = args.includes('--core') ? resolve(args[args.indexOf('--core') + 1]) : null, bin = join(build, 'bin'), run = (...a) => execFileSync('dotnet', a, { cwd: root, stdio: 'inherit' });
  run('build', join(root, 'core/Experiments/E0701'), '-c', 'Release', '-v', 'q', '--nologo', '-clp:ErrorsOnly', '-o', bin, ...(core ? ['-p:Quick=1', `-p:CoreBuilt=${core}`] : []));
  run(join(bin, 'e0701.dll'), 'page', build);
}

function sheet() {
  const kept = join(build, 'sheet.webp'), from = join(root, 'tools/castle-page/build/sheet.rgba');
  if (existsSync(kept)) return kept;
  if (!existsSync(from)) throw new Error('the leaves are the castle page\'s: node tools/castle-page/make.mjs --sheet first');
  execFileSync('python3', ['-c', "import sys\nfrom PIL import Image\nImage.frombytes('RGBA',(2048,2048),open(sys.argv[1],'rb').read()).save(sys.argv[2],quality=84,alpha_quality=90,exact=True,method=5)", from, kept]);
  return kept;
}

const plain = (text) => text.replace(/^import .*$/gm, '').replace(/^export (async function|function|const|class)/gm, '$1').replace(/^export \{[^}]*\};?$/gm, '');
const boxed = (name, text, gives) => `const ${name} = (() => {\n${plain(text)}\nreturn { ${gives} };\n})();`;

function sounds() {
  const from = join(build, 'sounds'), all = existsSync(from) ? readdirSync(from).filter((f) => /^loop[134]\.mp3$/.test(f)) : [];
  return `window.damSounds = ${JSON.stringify(Object.fromEntries(all.map((f) => [f.slice(0, -4), readFileSync(join(from, f)).toString('base64')])))};`;
}

function page() {
  const p = (f) => read(join(here, 'page', f)), castle = (f) => read(join(here, '../castle-page/page', f)), made = read(join(build, 'rules.js'));
  const names = [...made.matchAll(/^export (?:const|class|function) ([\w$]+)/gm)].map((m) => m[1]).concat([...made.matchAll(/^export \{([^}]*)\}/gm)].flatMap((m) => m[1].split(',').map((v) => v.trim().split(' as ').at(-1)))).filter(Boolean);
  const main = [boxed('Castle', castle('shaders.js'), '...All'), plain(castle('light.js')), plain(castle('sums.js')), plain(p('sound.js')), boxed('Shaders', p('shaders.js'), '...All'), plain(p('main.js')).replaceAll(/\bAll\b/g, 'Shaders')].join('\n');
  const fills = {
    '/*page.css*/': p('page.css'), '{round}': JSON.parse(read(join(here, 'stops.json'))).round,
    '<script id="isle" type="application/json">': `<script id="isle" type="application/json">${JSON.stringify({ ...JSON.parse(read(join(build, 'isle.json'))), stops: JSON.parse(read(join(here, 'stops.json'))).stops }).replaceAll('<', '\\u003c')}`,
    '<script id="bin" type="text/plain">': `<script id="bin" type="text/plain">${gzipSync(readFileSync(join(build, 'isle.bin')), { level: 9 }).toString('base64')}`,
    '/*rules*/': `window.DamRules = (() => {\n${plain(made)}\nreturn { ${[...new Set(names)].join(', ')} };\n})();\n${sounds()}`,
    '/*main*/': main.replaceAll('</script', '<\\/script'), '<img id="sheet"': `<img id="sheet" src="data:image/webp;base64,${readFileSync(sheet()).toString('base64')}"`,
  };
  let text = p('index.html');
  for (const [a, b] of Object.entries(fills)) text = text.replace(a, () => b);
  mkdirSync(dirname(out), { recursive: true });
  writeFileSync(out, text);
  console.log(`${out}: ${(text.length / 1e6).toFixed(1)} MB`);
}

mkdirSync(build, { recursive: true });
if (!args.includes('--look')) island();
if (!args.includes('--look') || !existsSync(join(build, 'rules.js'))) rules();
page();
