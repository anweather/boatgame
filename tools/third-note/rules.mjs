// The third note's rules as the game has them (unity/Assets/Boat/Scripts/LandPlan/Deep/ThirdNote.cs, ThirdNoteLeft.cs; Sound/ThirdTone.cs), turned to the page's language by tools/walk-code's turner and never written by hand: page/rules.js. Run it after a change to those files; third.test.mjs says when the two are not the same. Usage: node tools/third-note/rules.mjs
import { spawnSync } from 'node:child_process';
import { mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { turner } from '../walk-code/make.mjs';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..');
export const kept = join(here, 'page/rules.js');
export const Asked = ['ThirdTone:Partials,Partial', 'ThirdNote:LooksLow,LooksHigh,PullEvery,PullAt,NetDeep,BreathBegins,StillUnder,OfLook,OfHand,Raised,LookFor,Cents,Apart,Slides,Drawn,SameNote,Gives,Breath,BreathLoud,Shimmer,Heard,Between,PullsWith,Risen,TownLacks,InTown', 'ThirdNoteLeft:Begins,Step,Answers,Note,family,free,sought,filled,kept,gives,beat,still,beside,phase,shimmer,own', 'ReefSpeaks:Ground,Lacking,GapFrom,GapFilled,Chord', 'DeepHearing:Hum,HumHz'];

export function turned() {
  const folder = mkdtempSync(join(tmpdir(), 'third-note-')), to = join(folder, 'rules.js');
  const said = spawnSync('dotnet', [turner(), root, to, '--small', ...Asked], { encoding: 'utf8', maxBuffer: 1e8 }), told = JSON.parse(said.stdout || '{}');
  if (!told.fine) throw new Error(`not turned:\n  ${(told.refused ?? [said.stderr]).join('\n  ')}`);
  const text = `// The third note's rules, made from the game's C# by tools/third-note/rules.mjs and never changed here.\n${readFileSync(to, 'utf8').replace(/^\/\/[^\n]*\n/, '')}`;
  rmSync(folder, { recursive: true });
  return text;
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const text = turned();
  writeFileSync(kept, text);
  console.log(`tools/third-note/page/rules.js: ${text.length} bytes`);
}
