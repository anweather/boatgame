// Makes the diving bell's page (tools/bell-page/out): the game's own C# rules turned to JavaScript by tools/walk-code/Turner, beside the page's files. `--push` puts it on the branch pages/bell, one commit of plain files, that branch only. Usage: node tools/bell-page/make.mjs [--push "<what changed>"]
import { execFileSync, spawnSync } from 'node:child_process';
import { copyFileSync, mkdirSync, mkdtempSync, readFileSync, readdirSync, rmSync, statSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { turner } from '../walk-code/make.mjs';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), out = join(here, 'out'), Branch = 'pages/bell';
const Asked = ['BellRound:new0,Step,Man,Gone,Pulls,Takes,Leaves,Catches,Frees,ThingNear,ThingBy,Load,InAir,UnderTheRim,Bell,Inside,Weight,crew,things,ended', 'MateAbove:Step,new2', 'MateBelow:Step,new2', 'MateBeside:Step,new2', 'BellSea:Swell,Told,Lift,Roll,Wall', 'BellAir:Flame,Foul,WaterUp', 'BellRope:Worn', 'BellDiver:Hurts,Pace', 'BellCord:Felt,Run,Word', 'AirBarrel:At,CanCatch', 'UnityEngine.Vector3:x,new3'];

export function made() {
  rmSync(out, { recursive: true, force: true });
  mkdirSync(out, { recursive: true });
  const to = join(out, 'rules.js'), said = spawnSync('dotnet', [turner(), root, to, '--small', ...Asked], { encoding: 'utf8', maxBuffer: 1e8 }), told = JSON.parse(said.stdout || '{}');
  if (!told.fine) throw new Error(`not turned:\n  ${(told.refused ?? [said.stderr]).join('\n  ')}`);
  writeFileSync(to, `// The diving bell's rules, made from the game's C# by tools/bell-page/make.mjs and never changed here.\n${readFileSync(to, 'utf8')}`);
  for (const f of readdirSync(join(here, 'page'))) copyFileSync(join(here, 'page', f), join(out, f));
  return out;
}

function pushed(what) {
  const work = mkdtempSync(join(tmpdir(), 'bell-page-')), git = (args) => execFileSync('git', ['--git-dir', join(root, '.git'), '--work-tree', out, ...args], { cwd: out, encoding: 'utf8', env: { ...process.env, GIT_INDEX_FILE: join(work, 'index') } }).trim();
  for (const f of readdirSync(out)) if (statSync(join(out, f)).size > 940000) throw new Error(`${f} is over 940,000 bytes`);
  git(['add', '-A', '-f', '.']);
  writeFileSync(join(work, 'message'), `${what}\n\nCo-Authored-By: Claude Opus 5.6 <noreply@anthropic.com>\n`);
  const commit = git(['commit-tree', git(['write-tree']), '-F', join(work, 'message')]);
  git(['push', '--force', 'origin', `${commit}:refs/heads/${Branch}`]);
  rmSync(work, { recursive: true });
  console.log(`${Branch}: ${commit.slice(0, 9)}`);
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  made();
  console.log(readdirSync(out).map((f) => `${f} ${statSync(join(out, f)).size}`).join(', '));
  const at = process.argv.indexOf('--push');
  if (at > 0) pushed(process.argv[at + 1]);
}
