// The cave's hearing as the game has it (unity/Assets/Boat/Scripts/Sound/Cave*.cs), turned to the page's language by tools/walk-code's turner and never written by hand: page/cave.js. Run it after a change to one of those files; dark.test.mjs says when the two are not the same. Usage: node tools/dark-by-ear/rules.mjs
import { spawnSync } from 'node:child_process';
import { mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { turner } from '../walk-code/make.mjs';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..');
export const kept = join(here, 'page/cave.js');
export const Asked = ['CaveEcho:Heard,Sees,Reach,Sings,Luck,Bin,Bands,Speed', 'CaveHeard:new1,left,right,hollow,wall,open,lost,singsHz,singsSeconds,Bins,Dies,Answer,Close,Late', 'CaveAnswer:Samples,Large,Lift', 'CaveWays:new3,Comes', 'CaveCome:comes,metres,dull,loud,corners,x,y,z', 'CaveAir:Breath,Loud,Hz,Along,ShowsAlong,Drips,Falls,HeardAfter', 'CaveDrop:x', 'CaveDripped:at', 'Muffle:Cutoff'];

export function turned() {
  const folder = mkdtempSync(join(tmpdir(), 'cave-')), to = join(folder, 'cave.js');
  const said = spawnSync('dotnet', [turner(), root, to, '--small', ...Asked], { encoding: 'utf8', maxBuffer: 1e8 }), told = JSON.parse(said.stdout || '{}');
  if (!told.fine) throw new Error(`not turned:\n  ${(told.refused ?? [said.stderr]).join('\n  ')}`);
  const text = `// The cave's hearing, made from the game's C# by tools/dark-by-ear/rules.mjs and never changed here.\n${readFileSync(to, 'utf8').replace(/^\/\/[^\n]*\n/, '')}`;
  rmSync(folder, { recursive: true });
  return text;
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const text = turned();
  writeFileSync(kept, text);
  console.log(`tools/dark-by-ear/page/cave.js: ${text.length} bytes`);
}
