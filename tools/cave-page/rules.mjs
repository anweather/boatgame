// Turns the game's C# for a body in a cave (unity/Assets/Boat/Scripts/Play/Cave) into the rules a page runs on, tools/cave-page/page/rules.js, by the walking page's own turner. A page with a cave in it takes that file as it is. Usage: node tools/cave-page/rules.mjs [--check]
import { spawnSync } from 'node:child_process';
import { mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { root, turner } from '../walk-code/make.mjs';

const here = dirname(fileURLToPath(import.meta.url));
export const kept = join(here, 'page/rules.js');
export const Asked = [
  'UnityEngine.Vector3:x,y,z,new3', 'CaveSkin:new1,Free,Sees', 'CaveBodyNumbers:new0,tires,walk,run', 'CaveBody:new2,Set,Step,Eyes,Chest,Going,Low,Wet,Depth,Fits,Under,at,way,tall,turned,eyes,stands,swims,fell,went,free,water,leftFree,rightFree,Upright,Bent,Knees,Least',
  'CaveGrip:new4,Nearest,offered,a,b,side,kind', 'CaveRope:new5,Step,At,Lets,Takes,Leaves,Of,Slips,Laid,chain,length,loads,holder,tied,over,knotted,most', 'CaveRope+Load:who,along,at,was', 'CaveHands:new3,Step,Trembling,Shoulder,OnRope,left,right,grips,ropes,climbs,teeth,torchHand,tired', 'CaveHands+Hand:closed,reaching,at,to,grip,rope,Holds',
  'CaveTorch:new0,Step,LitFrom,Flame,left,bright,reach,lean,lit,at,seed,flutter,Burns', 'CaveFelt:new0,Step,Breathes,close,breaths,breath,loud,draws,roll,scrapes,cold',
];

export function turned() {
  const folder = mkdtempSync(join(tmpdir(), 'cave-rules-')), to = join(folder, 'rules.js'), said = spawnSync('dotnet', [turner(), root, to, ...Asked], { encoding: 'utf8', maxBuffer: 1e8 });
  const told = JSON.parse(said.stdout || '{}');
  if (!told.fine) throw new Error(`not turned:\n  ${(told.refused ?? [said.stderr]).join('\n  ')}`);
  const text = `// The game's rules of a body in a cave, made from its C# by tools/cave-page/rules.mjs and never changed here.\n${readFileSync(to, 'utf8').split('\n').filter((l) => !/^\s*\/\//.test(l)).join('\n').replace(/^const \$at = .*$/m, 'const $at = (a, i) => a[i];').replace(/^const \$put = .*$/m, 'const $put = (a, i, v) => (a[i] = v);')}`;
  rmSync(folder, { recursive: true });
  return text;
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const text = turned();
  if (process.argv.includes('--check')) {
    if (text !== readFileSync(kept, 'utf8')) throw new Error('page/rules.js is not what the C# says: run node tools/cave-page/rules.mjs');
  } else writeFileSync(kept, text);
  console.log(`page/rules.js: ${text.length} bytes`);
}
