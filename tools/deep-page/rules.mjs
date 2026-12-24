// Turns the game's C# into the rules the page of the city under the sea runs on (page/rules.js, brief 361): one's breath, one's body in the water, the hand that comes when the breath is gone, and the solid they all ask (LandPlan/Deep). Run it after changing one of those; its test says when they are not the same. Usage: node tools/deep-page/rules.mjs
import { mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { turned } from '../walk-code/make.mjs';

export const Asked = ['DeepBreath', 'DeepSolid:Off,Out,Clear,Runs,TurnsBack,AirAt,ToAir', 'DeepSolid+House:Settled', 'DeepSwim:new2,Step,Wished,Wide,Stroke', 'DeepRescue:new3,Step,At,Holds,Near,Done,Comes,Tows', 'DeepAir', 'DeepWish'];
export const File = join(dirname(fileURLToPath(import.meta.url)), 'page/rules.js');
const Head = '// The game\'s own rules of a body under the sea, made from its C# (LandPlan/Deep) by tools/deep-page/rules.mjs and never changed here.\n';

export function fresh() {
  const folder = mkdtempSync(join(tmpdir(), 'deep-rules-')), to = join(folder, 'rules.js');
  turned(Asked, to);
  const text = readFileSync(to, 'utf8');
  rmSync(folder, { recursive: true });
  return Head + text.split('\n').filter((l) => !l.startsWith('//')).join('\n');
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) writeFileSync(File, fresh());
