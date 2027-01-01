// Makes the page of the plank walk on the sea cliff (brief 700), out/plank-walk.html: the walk, its feet and its boards are the game's own plain C# (LandPlan/PlankWalk), laid on a cliff shaped by hand (Maker/), its sounds made from numbers, all in one file. Usage: node tools/plank-walk-page/make.mjs [--page (the page's files alone, the place as it was made last)].
import { execFileSync } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, statSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { gzipSync } from 'node:zlib';
import { turned } from '../walk-code/make.mjs';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), build = join(here, 'build'), made = join(build, 'made'), out = join(here, 'out'), page = (name) => readFileSync(join(here, 'page', name), 'utf8');
const Round = JSON.parse(readFileSync(join(here, 'round.json'), 'utf8'));
const Asked = ['PlankLine:new3,At,Seaward,Place,Near', 'PlankFeet:new0,floors,shoreFrom,shoreEvery,shore,Under', 'PlankFloor', 'PlankBody:new0,Stand,Step', 'PlankTread:new2,Step,Gives,BoardUnder,pebbles,told,boardAt,beamAt,PebbleUp', 'PlankPebble:new0', 'PlankLoad', 'PlankTold', 'PlankBoard', 'PlankWind:Gust,RopeHums,Pace,PressesOut,ClothLifts,IsADayForIt'];
const Handled = ['PlankLine$', 'PlankFeet$', 'PlankFloor$', 'PlankBody$', 'PlankTread$', 'PlankPebble$', 'PlankLoad$', 'PlankTold$', 'PlankBoard$', 'PlankWind$', 'Vector2$', 'Vector3$'];

function rules() {
  const kept = join(build, 'rules.js');
  const newer = !existsSync(kept) || ['Line', 'Walk', 'Tread', 'Wind', 'Feet'].some((n) => statSync(join(root, `unity/Assets/Boat/Scripts/LandPlan/PlankWalk/Plank${n}.cs`)).mtimeMs > statSync(kept).mtimeMs);
  if (newer) writeFileSync(kept, turned(Asked, join(build, 'rules-whole.js'), Handled));
  return `const game = (() => {\n${readFileSync(kept, 'utf8').replace(/^export /gm, '')}\nreturn { ${Handled.join(', ')} };\n})();`;
}

export function make() {
  mkdirSync(out, { recursive: true });
  mkdirSync(build, { recursive: true });
  if (!process.argv.includes('--page') || !existsSync(join(made, 'plank.bin'))) {
    execFileSync('dotnet', ['build', join(here, 'Maker'), '-c', 'Release', '-o', join(build, 'bin'), '-v', 'q', '--nologo', '-clp:ErrorsOnly'], { stdio: ['ignore', 'inherit', 'inherit'] });
    execFileSync('dotnet', [join(build, 'bin/plankmade.dll'), made], { stdio: ['ignore', 'inherit', 'inherit'] });
  }
  const scenes = `<script type="application/json" id="told">${readFileSync(join(made, 'plank.json'), 'utf8')}</script>\n<script type="text/plain" id="made">${gzipSync(readFileSync(join(made, 'plank.bin')), { level: 9 }).toString('base64')}</script>`;
  const text = page('index.html').replace('/*css*/', () => page('page.css')).replace('/*looks*/', () => `${rules()}\n${page('looks.js')}\n${page('heard.js')}\n${page('walker.js')}`).replace('/*main*/', () => page('main.js'))
    .replace('{round}', () => `Round ${Round.round} (brief 700), ${Round.on}`).replace('{scenes}', () => scenes);
  writeFileSync(join(out, 'plank-walk.html'), text);
  console.log(`plank-walk.html: ${(text.length / 1048576).toFixed(1)} MB`);
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) make();
