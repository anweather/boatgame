// Makes the page "Challenges for two" (brief 527, #1782) as one file: the C# of core/Experiments/ChallengesForTwo turned to JavaScript by tools/walk-code, with page/. Usage: node tools/challenges-page/make.mjs [index.html to write]
import { spawnSync } from 'node:child_process';
import { mkdirSync, mkdtempSync, readFileSync, readdirSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { dotnet } from '../rule-page/dotnet.mjs';
import { root, turner } from '../walk-code/make.mjs';

const Own = 'core/Experiments/ChallengesForTwo';
const here = dirname(fileURLToPath(import.meta.url)), from = join(root, Own), page = (f) => readFileSync(join(here, 'page', f), 'utf8');
export const Asked = ['AllFifteen', 'Challenge:Steps,Wants,Shows,Ground,Swell,Darkness,Spot,Drift,Restful,Along,two,sounds,said,saidTimes,clock,done,doneAt,slips', 'Body', 'Shown', 'Wish', 'SunPlate:Lid'];

export function rules() {
  dotnet();
  const to = join(mkdtempSync(join(tmpdir(), 'two-')), 'rules.js'), files = readdirSync(from).filter((f) => f.endsWith('.cs') && f !== 'Program.cs').flatMap((f) => ['--with', join(from, f)]);
  const said = spawnSync('dotnet', [turner(), root, to, ...Asked, ...files], { encoding: 'utf8', maxBuffer: 1e8 }), told = JSON.parse(said.stdout || '{}');
  if (!told.fine) throw new Error(`not turned:\n  ${(told.refused ?? [said.stderr]).join('\n  ')}`);
  const text = readFileSync(to, 'utf8');
  rmSync(dirname(to), { recursive: true });
  return text;
}

export function whole(turned = rules()) {
  const { kept, round } = JSON.parse(page('round.json')), bare = (t) => t.replace(/^import .*\n/gm, '').replace(/^export (?=const|class|function|let)/gm, '');
  const made = `const { All, Round, Kept } = ${JSON.stringify({ All: JSON.parse(page('challenges.json')), Round: round, Kept: kept })};`;
  const module = (name, text, gives) => `const ${name} = (() => {\n${bare(text)}\nreturn { ${gives.join(', ')} };\n})();`;
  const js = [module('$rules', turned, ['AllFifteen$', 'Shown$', 'Wish$', 'SunPlate$']), 'const { AllFifteen$, Shown$, Wish$, SunPlate$ } = $rules;', module('$draw', page('draw.js'), ['Drawn', 'Shaders']), 'const { Drawn } = $draw;', module('$heard', page('heard.js'), ['Heard']), 'const { Heard } = $heard;', made, bare(page('main.js'))].join('\n');
  return page('index.html').replace('/*css*/', () => page('page.css')).replace('/*js*/', () => js.replace(/<\/script/g, '<\\/script'));
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const to = resolve(process.argv[2] ?? join(root, 'unity/Builds/seen/challenges/index.html')), text = whole();
  mkdirSync(dirname(to), { recursive: true });
  writeFileSync(to, text);
  console.log(`challenges for two: ${(text.length / 1024).toFixed(0)} KB, ${to}`);
}
