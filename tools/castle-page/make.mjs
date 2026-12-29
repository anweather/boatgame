// Makes the castle island's page (#1823), one file to open: the island told by core/Experiments/E1823, the walker turned from the game's C# to JavaScript by tools/walk-code, and page/. Usage: node tools/castle-page/make.mjs [out.html] [--look (page/ alone, the island and the rules as made last)] [--quick (the island's own C# built over the core as built last)] [--sheet (the leaves painted again; needs Pillow)]
import { execFileSync, spawnSync } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { gzipSync } from 'node:zlib';
import { turner } from '../walk-code/make.mjs';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), args = process.argv.slice(2), flag = (n) => args.includes(n), out = resolve(args.find((a) => !a.startsWith('--')) ?? join(here, 'out/the-castle-island.html')), build = join(here, 'build');
export const Asked = ['CastleWalker:new2,Put,Step,Under,Stops,Ground,x,y,z,stopped', 'CastleKoi:new0,Step,x,z,way,pace', 'CastleFolkGoes:new2,Step,x,y,z,way,head,going', 'CastleWild:new4,Step,x,y,z,way,beat,flying,lifted'];

function rules() {
  const said = spawnSync('dotnet', [turner(), root, join(build, 'rules.js'), '--small', ...Asked], { encoding: 'utf8', maxBuffer: 1e8 }), told = JSON.parse(said.stdout || '{}');
  if (!told.fine) throw new Error(`not turned:\n  ${(told.refused ?? [said.stderr]).join('\n  ')}`);
}

export function island() {
  const quick = flag('--quick'), bin = join(build, quick ? 'quick' : 'bin');
  execFileSync('dotnet', ['build', join(root, 'core/Experiments/E1823'), '-c', 'Release', '-v', 'q', '--nologo', '-clp:ErrorsOnly', '-o', bin, ...(quick ? ['-p:Quick=1'] : [])], { cwd: root, stdio: 'inherit' });
  execFileSync('dotnet', [join(bin, 'e1823.dll'), 'page', build], { cwd: root, stdio: 'inherit' });
  if (existsSync(join(build, 'sheet.webp')) && !flag('--sheet')) return;
  execFileSync('dotnet', [join(bin, 'e1823.dll'), 'sheet', build], { cwd: root, stdio: 'inherit' });
  execFileSync('python3', ['-c', "import sys\nfrom PIL import Image\nb=sys.argv[1]\nImage.frombytes('RGBA',(2048,2048),open(b+'/sheet.rgba','rb').read()).save(b+'/sheet.webp',quality=86,alpha_quality=92,exact=True,method=5)", build], { stdio: 'inherit' });
}

const code = (f) => readFileSync(f, 'utf8'), module1 = (f) => code(f).replace(/^import .*$/gm, '').replace(/^export (async function|function|const|class)/gm, '$1').replace(/^export \{[^}]*\};?$/gm, '');

function page() {
  const p = join(here, 'page'), made = code(join(build, 'rules.js')), names = [...made.matchAll(/^export (?:const|class|function) ([\w$]+)/gm)].map((m) => m[1]).concat([...made.matchAll(/^export \{([^}]*)\}/gm)].flatMap((m) => m[1].split(',').map((v) => v.trim().split(' as ').at(-1)))).filter(Boolean);
  const rules = `const CastleRules = (() => {\n${module1(join(build, 'rules.js'))}\nreturn { ${[...new Set(names)].join(', ')} };\n})();\nwindow.CastleRules = CastleRules;`;
  const main = [rules, ...['sums.js', 'light.js', 'shaders.js', 'main.js'].map((f) => module1(join(p, f)))].join('\n'), sheet = ['sheet.webp', 'sheet.png'].map((f) => join(build, f)).find(existsSync);
  const fills = { '/*page.css*/': code(join(p, 'page.css')), '<script id="isle" type="application/json">': `<script id="isle" type="application/json">${JSON.stringify({ ...JSON.parse(code(join(build, 'isle.json'))), stops: JSON.parse(code(join(here, 'stops.json'))) }).replaceAll('<', '\\u003c')}`, '<script id="bin" type="text/plain">': `<script id="bin" type="text/plain">${gzipSync(readFileSync(join(build, 'isle.bin')), { level: 9 }).toString('base64')}`, '/*main*/': main.replaceAll('</script', '<\\/script'), '<img id="sheet"': sheet ? `<img id="sheet" src="data:image/${sheet.split('.').at(-1)};base64,${readFileSync(sheet).toString('base64')}"` : '<img id="sheet"' };
  let text = code(join(p, 'index.html'));
  for (const [a, b] of Object.entries(fills)) text = text.replace(a, () => b);
  mkdirSync(dirname(out), { recursive: true });
  writeFileSync(out, text);
  console.log(`${out}: ${(text.length / 1e6).toFixed(1)} MB`);
}

mkdirSync(build, { recursive: true });
if (!flag('--look')) island();
if (!flag('--look') || !existsSync(join(build, 'rules.js'))) rules();
page();
