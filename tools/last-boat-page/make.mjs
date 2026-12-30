// Makes the page to try the last boat's rule on (-last-boat; docs/work/reviews/the-last-boat/play.html), one file with everything in it: the rule turned from the game's C# by tools/walk-code, the shores of three worlds told by core/Experiments/FirstHour, and page/. Usage: node tools/last-boat-page/make.mjs [out.html] [--look (page/ alone, the rest as made before)]
import { execFileSync, spawnSync } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { turner } from '../walk-code/make.mjs';

export const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), kept = join(root, 'docs/work/reviews/the-last-boat/play.html');
export const Worlds = [2, 3, 6];
export const Asked = ['LastBoat:new1,Step,Waits,said,water,Apart,HasAPair,Tick', 'LastBoatWater:new5,Place,Seaward,Aside,reef,outside,landing,Sees,Inside', 'LastBoatSaid:At,Facing,Arrived,evening,does,helped,since,doing,Out', 'LastBoatSigns:Swing,Lifted,Bright,Strokes,Calls', 'LastBoatVoice:Notes', 'BoatPalm:new5', 'LeadingLine:new2', 'UnityEngine.Vector2:x,y,new2', 'BoatLamp:at,high,shows', 'HumNote:at,seconds,pitch,loud'];
const build = join(here, 'build');

export function rules(to) {
  const said = spawnSync('dotnet', [turner(), root, to, '--small', ...Asked], { encoding: 'utf8', maxBuffer: 1e8 }), told = JSON.parse(said.stdout || '{}');
  if (!told.fine) throw new Error(`not turned:\n  ${(told.refused ?? [said.stderr]).join('\n  ')}`);
  return readFileSync(to, 'utf8');
}

function shores() {
  const bin = join(build, 'bin');
  execFileSync('dotnet', ['build', join(root, 'core/Experiments/FirstHour'), '-c', 'Release', '-v', 'q', '--nologo', '-clp:ErrorsOnly', '-o', bin], { cwd: root, stdio: 'inherit' });
  writeFileSync(join(build, 'shores.json'), `[${Worlds.map((w) => execFileSync('dotnet', [join(bin, 'first-hour.dll'), String(w), 'boat-shore'], { encoding: 'utf8', maxBuffer: 1e8 }).trim()).join(',')}]`);
}

export const pageOf = (made, shore, page, play) => page.replace('/*rules*/', () => made.replace(/^export (?=const|class|function|let)/gm, '')).replace('/*shores*/', () => `const Shores = ${shore};`).replace('/*play*/', () => play);

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const args = process.argv.slice(2), out = resolve(args.find((a) => !a.startsWith('--')) ?? kept), again = args.includes('--look') && existsSync(join(build, 'shores.json')) && existsSync(join(build, 'rules.js'));
  mkdirSync(build, { recursive: true });
  mkdirSync(dirname(out), { recursive: true });
  if (!again) {
    rules(join(build, 'rules.js'));
    shores();
  }
  const read = (f) => readFileSync(f, 'utf8');
  writeFileSync(out, pageOf(read(join(build, 'rules.js')), read(join(build, 'shores.json')), read(join(here, 'page/index.html')), read(join(here, 'page/play.js'))));
  console.log(`${out}: ${(read(out).length / 1e3).toFixed(0)} kB`);
}
