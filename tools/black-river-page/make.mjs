// Makes the page of the black river (docs/design/studies/black-river): the rock and the water from the game's plain C# (Maker/), its rules turned to the browser's language (tools/walk-code), the raft as the crossing's page keeps her, the page's files and those it shares with the way in on foot and the walking page, into out/. Usage: node tools/black-river-page/make.mjs [--page (the page's files alone, the rock as it was made last)] [--rules (and the rules again)] [--publish "<what changed>" (one commit on pages/black-river, by force, that branch only)].
import { execFileSync, spawnSync } from 'node:child_process';
import { copyFileSync, existsSync, mkdirSync, mkdtempSync, readFileSync, readdirSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { gzipSync } from 'node:zlib';
import { turner } from '../walk-code/make.mjs';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), out = join(here, 'out'), build = join(here, 'build'), Branch = 'pages/black-river', Most = 940000, Part = 900000;
export const Asked = [
  'BlackRiver:Make,Begin,Rivers,RightWay,Loud,Landings,LineFrom,LineTo,Dangers,Signs', 'RiverRun:new2,Current,Level,White,Wave,ArmNamed,LongOf', 'RiverRaft:new3,Step,Out,In,at,vel,yaw,spin,dip,lean,mast,mastBroken,pinned,grounded,tied,horn,over,half,falls,knocked,scrapes,whiteHere,clock',
  'RiverLamp:new0,On,lit,lost,holder,hangs,lies,blown', 'RiverCrew:new3,Step,Eye,Feet,LampAt,where,left,right,does,on,tip,hold,yaw,pitch,high,beat,roof,body,polesFree,paddleFree,ropeFree,lamp,PoleLong', 'RiverPilot:new2,Asks,ends,leg',
  'PassageBody:new2,Step,at,vel,high,turned,breath,hurt,climbed,gone,swims,under,torch,grounded,washed,holds,Eye', 'BodyAsks', 'PassageRock:new1,Air,WaterAt,PlaceAt,Out', 'PassageWalker:new2,To,Through,Asks,Done,yaw,pitch,next',
];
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
  if (flag('--rules')) rules(join(build, 'rules.js'));
  if (!flag('--page') && !flag('--rules') || !existsSync(join(build, 'made/told.json'))) {
    run('dotnet', 'build', join(here, 'Maker'), '-c', 'Release', '-o', join(build, 'bin'), '-v', 'q', '--nologo', '-clp:ErrorsOnly');
    run('dotnet', join(build, 'bin/rivermade.dll'), join(build, 'made'));
    rules(join(build, 'rules.js'));
  }
  rmSync(out, { recursive: true, force: true });
  for (const f of ['walk', 'cave']) mkdirSync(join(out, f), { recursive: true });
  for (const f of readdirSync(join(here, 'page'))) copyFileSync(join(here, 'page', f), join(out, f));
  for (const f of ['gl.js', 'shaders.js', 'people.js', 'friends.js', 'manners.js', 'words.js', 'rules.js', 'gorgeshaders.js']) copyFileSync(join(root, 'tools/walk-page/page', f), join(out, 'walk', f));
  for (const f of ['cave.js', 'looks.js', 'tubes.js', 'stone.js']) writeFileSync(join(out, 'cave', f), readFileSync(join(root, 'tools/hollow-way-page/page', f), 'utf8').replaceAll("'./walk/", "'../walk/"));
  copyFileSync(join(root, 'tools/walk-sail/kept/raft.json'), join(out, 'raft.json'));
  writeFileSync(join(out, 'clip-market.json'), JSON.stringify(readFileSync(join(root, 'unity/Assets/Resources/TownSound/market.mp3')).toString('base64')));
  copyFileSync(join(build, 'rules.js'), join(out, 'rules.js'));
  copyFileSync(join(build, 'made/told.json'), join(out, 'told.json'));
  const people = Buffer.concat([0, 1].map((i) => Buffer.from(JSON.parse(readFileSync(join(root, `tools/walk-page/people/${i}.json`), 'utf8')), 'base64')));
  const sent = { skin: parted('skin', gzipSync(readFileSync(join(build, 'made/skin.bin')), { level: 9 })), river: parted('river', gzipSync(readFileSync(join(build, 'made/river.bin')), { level: 9 })), people: parted('people', people) };
  if (existsSync(join(build, 'town.bin'))) {
    sent.town = parted('town', gzipSync(readFileSync(join(build, 'town.bin')), { level: 9 }));
    copyFileSync(join(build, 'town.json'), join(out, 'town.json'));
  }
  writeFileSync(join(out, 'sent.json'), JSON.stringify(sent));
}

function files(folder) {
  return readdirSync(folder).flatMap((f) => (statSync(join(folder, f)).isDirectory() ? files(join(folder, f)) : [join(folder, f)]));
}

function publish(said) {
  const work = mkdtempSync(join(tmpdir(), 'river-')), message = join(work, 'message'), git = (args) => execFileSync('git', ['--git-dir', join(root, '.git'), '--work-tree', out, ...args], { cwd: out, encoding: 'utf8', maxBuffer: 1e9, env: { ...process.env, GIT_INDEX_FILE: join(work, 'index') } }).trim();
  git(['add', '-A', '-f', '.']);
  writeFileSync(message, `${said}\n\nCo-Authored-By: Claude Opus 5.6 <noreply@anthropic.com>\n`);
  const commit = git(['commit-tree', git(['write-tree']), '-F', message]);
  console.log(git(['push', '--force', 'origin', `${commit}:refs/heads/${Branch}`]) || `${Branch}: ${commit.slice(0, 9)}`);
  rmSync(work, { recursive: true });
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  make();
  const all = files(out), size = all.reduce((sum, f) => sum + statSync(f).size, 0), big = all.filter((f) => statSync(f).size > Most);
  console.log(`black river: ${all.length} files, ${(size / 1e6).toFixed(1)} MB${big.length ? `, too big: ${big.join(', ')}` : ''}`);
  if (big.length || size > 45e6 || all.length > 250) process.exit(1);
  if (flag('--publish')) publish(process.argv[process.argv.indexOf('--publish') + 1]);
}
