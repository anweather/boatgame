// Makes the page of the way in to the city in the cave (docs/design/studies/hollow-way-in): the rock from the game's plain C# (Maker/), its rules turned to the browser's language (tools/walk-code), the page's files and those it shares with the walking page, into out/. Usage: node tools/hollow-way-page/make.mjs [--page (the page's files alone, the rock as it was made last)] [--publish "<what changed>" (one commit on pages/hollow-way-in, by force, that branch only)].
import { execFileSync, spawnSync } from 'node:child_process';
import { copyFileSync, existsSync, mkdirSync, mkdtempSync, readFileSync, readdirSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { gunzipSync, gzipSync } from 'node:zlib';
import { turner } from '../walk-code/make.mjs';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), out = join(here, 'out'), build = join(here, 'build'), Branch = 'pages/hollow-way-in', Most = 940000, Part = 900000;
export const Asked = ['PassageBody:new2,Step,at,vel,high,turned,breath,hurt,climbed,gone,swims,under,torch,grounded,washed,holds,Eye', 'BodyAsks', 'PassageRock:new1,Air,WaterAt,Draught,PlaceAt,Out', 'PassageWalker:new2,To,Through,Asks,Done,yaw,pitch,next', 'HollowWayIn:Make,RightWay'];
const Town = 'origin/pages/hollow';
const flag = (n) => process.argv.includes(n), run = (...a) => execFileSync(a[0], a.slice(1), { cwd: root, stdio: ['ignore', 'inherit', 'inherit'] });

export function rules(to) {
  const said = spawnSync('dotnet', [turner(), root, to, ...Asked, '--apart'], { encoding: 'utf8', maxBuffer: 1e8 }), told = JSON.parse(said.stdout || '{}');
  if (!told.fine) throw new Error(`not turned:\n  ${(told.refused ?? [said.stderr]).join('\n  ')}`);
}

function parted(name, bytes) {
  const each = (Part / 4) * 3, n = Math.ceil(bytes.length / each);
  for (let i = 0; i < n; i++) writeFileSync(join(out, `${name}-${i}.json`), JSON.stringify(bytes.subarray(i * each, (i + 1) * each).toString('base64')));
  return n;
}

function make() {
  mkdirSync(build, { recursive: true });
  if (!flag('--page') || !existsSync(join(build, 'made/told.json'))) {
    run('dotnet', 'build', join(here, 'Maker'), '-c', 'Release', '-o', join(build, 'bin'), '-v', 'q', '--nologo', '-clp:ErrorsOnly');
    run('dotnet', join(build, 'bin/hollowmade.dll'), join(build, 'made'));
    rules(join(build, 'rules.js'));
  }
  rmSync(out, { recursive: true, force: true });
  mkdirSync(join(out, 'walk'), { recursive: true });
  for (const f of readdirSync(join(here, 'page'))) copyFileSync(join(here, 'page', f), join(out, f));
  for (const f of ['gl.js', 'shaders.js', 'people.js', 'friends.js', 'manners.js', 'words.js', 'rules.js']) copyFileSync(join(root, 'tools/walk-page/page', f), join(out, 'walk', f));
  writeFileSync(join(out, 'clip-market.json'), JSON.stringify(readFileSync(join(root, 'unity/Assets/Resources/TownSound/market.mp3')).toString('base64')));
  copyFileSync(join(build, 'rules.js'), join(out, 'rules.js'));
  writeFileSync(join(out, 'told.json'), JSON.stringify({ ...JSON.parse(readFileSync(join(build, 'made/told.json'), 'utf8')), rooms: JSON.parse(readFileSync(join(here, 'rooms.json'), 'utf8')).places }));
  for (const f of ['cave.js', 'sounds.js']) copyFileSync(join(root, 'tools/dark-by-ear/page', f), join(out, f === 'cave.js' ? 'hearing.js' : f));
  writeFileSync(join(out, 'sounds.js'), swapped(readFileSync(join(out, 'sounds.js'), 'utf8'), [["'./cave.js'", "'./hearing.js'"]]));
  const limbs = join(root, 'tools/cave-page/page/shapes.json'), wanted = ['open', 'hook', 'fist', 'sleeve', 'stick', 'head'];
  if (!existsSync(limbs)) run('node', join(root, 'tools/cave-page/shapes.mjs'));
  const every = JSON.parse(gunzipSync(Buffer.from(JSON.parse(readFileSync(limbs, 'utf8')), 'base64')));
  writeFileSync(join(out, 'limbs.json'), JSON.stringify(gzipSync(JSON.stringify(Object.fromEntries(wanted.map((n) => [n, every[n]])))).toString('base64')));
  const town = !flag('--alone') && townInto(join(out, 'town'));
  const people = Buffer.concat([0, 1].map((i) => Buffer.from(JSON.parse(readFileSync(join(root, `tools/walk-page/people/${i}.json`), 'utf8')), 'base64')));
  const sent = { skin: parted('skin', gzipSync(readFileSync(join(build, 'made/skin.bin')), { level: 6 })), people: town ? JSON.parse(readFileSync(join(out, 'town/folk.json'), 'utf8')).all : parted('people', people), town };
  writeFileSync(join(out, 'sent.json'), JSON.stringify(sent));
}

function swapped(text, pairs) {
  for (const [from, to] of pairs) {
    if (!text.includes(from)) throw new Error(`the town's page has changed: ${from} is not in it`);
    text = text.replaceAll(from, to);
  }
  return text;
}

function townInto(folder) {
  mkdirSync(folder, { recursive: true });
  const packed = execFileSync('git', ['archive', Town], { cwd: root, maxBuffer: 1e9 });
  execFileSync('tar', ['-x', '-C', folder], { input: packed });
  const at = (f) => join(folder, f), change = (f, pairs) => writeFileSync(at(f), swapped(readFileSync(at(f), 'utf8'), pairs));
  change('main.js', [['document.getElementById(id)', "document.getElementById(id === 'view' ? id : `town-${id}`)"], ['Object.assign(window, { hollow: {', 'Object.assign(window, { town: { frame,'], ["fetch('folk.json')", "fetch('town/folk.json')"]]);
  change('hall.js', [['fetch(`${name}', 'fetch(`town/${name}'], ["fetch('told.json')", "fetch('town/told.json')"], ['aspect, 0.07, 520', 'aspect, this.near ?? 0.07, 520']]);
  change('ears.js', [["fetch('clips.json')", "fetch('town/clips.json')"], ['fetch(`clip-', 'fetch(`town/clip-']]);
  change('people.js', [['fetch(`people/', 'fetch(`town/people/']]);
  writeFileSync(at('sent.json'), JSON.stringify({ from: execFileSync('git', ['rev-parse', '--short', Town], { cwd: root, encoding: 'utf8' }).trim() }));
  for (const f of ['index.html', 'page.css']) rmSync(at(f));
  return true;
}

function files(folder) {
  return readdirSync(folder).flatMap((f) => (statSync(join(folder, f)).isDirectory() ? files(join(folder, f)) : [join(folder, f)]));
}

function publish(said) {
  const work = mkdtempSync(join(tmpdir(), 'hollow-')), message = join(work, 'message'), git = (args) => execFileSync('git', ['--git-dir', join(root, '.git'), '--work-tree', out, ...args], { cwd: out, encoding: 'utf8', maxBuffer: 1e9, env: { ...process.env, GIT_INDEX_FILE: join(work, 'index') } }).trim();
  git(['add', '-A', '-f', '.']);
  writeFileSync(message, `${said}\n\nCo-Authored-By: Claude Opus 5.6 <noreply@anthropic.com>\n`);
  const commit = git(['commit-tree', git(['write-tree']), '-F', message]);
  console.log(git(['push', '--force', 'origin', `${commit}:refs/heads/${Branch}`]) || `${Branch}: ${commit.slice(0, 9)}`);
  rmSync(work, { recursive: true });
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  make();
  const all = files(out), size = all.reduce((sum, f) => sum + statSync(f).size, 0), big = all.filter((f) => statSync(f).size > Most);
  console.log(`hollow: ${all.length} files, ${(size / 1e6).toFixed(1)} MB${big.length ? `, too big: ${big.join(', ')}` : ''}`);
  if (big.length || size > 45e6 || all.length > 250) process.exit(1);
  if (flag('--publish')) publish(process.argv[process.argv.indexOf('--publish') + 1]);
}
