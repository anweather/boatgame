// The deep's hearing as the game has it (unity/Assets/Boat/Scripts/Sound/DeepHearing.cs), turned to the page's language by tools/walk-code's turner and never written by hand: page/hearing.js. Run it after a change to that file; deep.test.mjs says when the two are not the same. Usage: node tools/deep-by-ear/rules.mjs
import { spawnSync } from 'node:child_process';
import { mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { turner } from '../walk-code/make.mjs';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..');
export const kept = join(here, 'page/hearing.js');
export const Asked = ['DeepHearing:Sides,SkinDb,SkinHz,FirstEar,SecondEar,EarShutHz,EarOpenHz,EarSwallows,TownAt,BubblePitch,Laps,Swell,Rain,RainHz,Crackle,CrackleHz,Body,BodyHz,Heart,HeartApart,Hum,HumHz,Near,EarHz,Grotto', 'Seeded:Unit'];

export function turned() {
  const folder = mkdtempSync(join(tmpdir(), 'deep-hearing-')), to = join(folder, 'hearing.js');
  const said = spawnSync('dotnet', [turner(), root, to, '--small', ...Asked], { encoding: 'utf8', maxBuffer: 1e8 }), told = JSON.parse(said.stdout || '{}');
  if (!told.fine) throw new Error(`not turned:\n  ${(told.refused ?? [said.stderr]).join('\n  ')}`);
  const text = `// The deep's hearing, made from the game's C# by tools/deep-by-ear/rules.mjs and never changed here.\n${readFileSync(to, 'utf8').replace(/^\/\/[^\n]*\n/, '')}`;
  rmSync(folder, { recursive: true });
  return text;
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const text = turned();
  writeFileSync(kept, text);
  console.log(`tools/deep-by-ear/page/hearing.js: ${text.length} bytes`);
}
