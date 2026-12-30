// Makes the erosion page (#1770): the two islands told by core/Experiments/E1770, the rule itself (LandPlan/Erosion) turned from the game's C# to JavaScript by tools/walk-code, and the files of page/, in one folder. Usage: node tools/erosion-page/make.mjs [folder] [--look (only page/ copied again)]
import { execFileSync, spawnSync } from 'node:child_process';
import { copyFileSync, mkdirSync, readFileSync, readdirSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { turner } from '../walk-code/make.mjs';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..');
export const Asked = ['AgesAsked:seed,wide,cell,years,soft,ground,holds,RainFrom', 'LongAges:new1,ground,water,soil,wide,cell', 'StreamBeds:new3,all,Whole,GroundAt', 'StreamBed:many,x,y,bed,bank,half,floor,bend,slope,into,water', 'StormGround:new6,Step,Day,Runs,Flood,Town,Level,ground,start,surface', 'BankKept:new4,KindOf,Stands,from,to,kept'];

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const args = process.argv.slice(2), look = args.includes('--look'), out = resolve(args.find((a) => !a.startsWith('--')) ?? join(here, 'out'));
  mkdirSync(out, { recursive: true });
  for (const f of readdirSync(join(here, 'page'))) copyFileSync(join(here, 'page', f), join(out, f));
  if (!look) {
    const said = spawnSync('dotnet', [turner(), root, join(out, 'rules.js'), '--small', ...Asked], { encoding: 'utf8', maxBuffer: 1e8 }), told = JSON.parse(said.stdout || '{}');
    if (!told.fine) throw new Error(`not turned:\n  ${(told.refused ?? [said.stderr]).join('\n  ')}`);
    writeFileSync(join(out, 'rules.js'), `// The game's own C# (unity/Assets/Boat/Scripts/LandPlan/Erosion) turned by tools/erosion-page/make.mjs, never changed here.\n${readFileSync(join(out, 'rules.js'), 'utf8')}`);
    execFileSync('dotnet', ['run', '--project', join(root, 'core/Experiments/E1770'), '-c', 'Release', '--', 'page', out], { cwd: root, stdio: 'inherit' });
  }
}
