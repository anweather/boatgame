#!/usr/bin/env node
// The shaders' forms recorded on the PC in one go, no hand on it (unity/docs/first-met.md): the game started as each start file starts it, taken to every place that has forms of its own (tools/lib/forms-tour.mjs), and what each place was the first to draw kept with the build's files, a list a place. It makes the development build it needs. It takes the graphics lock.
import { spawnSync } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, readdirSync, rmSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { here, normalGame, playing, root, startGame, stopGames, unityDir } from '../../lib/machine.mjs';
import { keptFolder, kinds, metaFor, nameOf } from '../../lib/firstmet.mjs';
import { addedByName, argsOf, counted, doneByItself, filled, kept, starts, switchesOf, told, trimmed } from '../../lib/forms-tour.mjs';
import { passNamed, rare } from '../../lib/forms-where.mjs';
import { versionOf } from '../../lib/reopen.mjs';
import { walk } from '../../check/unity-compile/assemblies.mjs';
import { editorData, lockedPackages, packageFolders } from '../../check/unity-compile/editor.mjs';
import { machines, placer, variantsOf, worldOf } from '../../check/unity-compile/shaders.mjs';
import { readStamp } from '../../lib/release-guards.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/play/forms-tour.mjs [--only castle-town,cave] [--no-build] [--folder "<the start files>"]
    three hours or so on the PC (never timed), the build aside; then a table: how many forms each place added, and the lists kept in ${keptFolder}/${kinds.Windows}. Commit them and build again without --development
    --only: those starts again, joined with what this machine recorded before (${starts.map((s) => s.name).join(', ')})
    --no-build: the build that is there, if it is a development build; else one is made first (node tools/make/build.mjs --development --mountain --played, the Editor open)
    join     nothing started: what was recorded joined and kept again`;
const args = process.argv.slice(2), after = (f) => (args.includes(f) ? args[args.indexOf(f) + 1] : null);
const strange = args.filter((a, i) => !['--only', '--no-build', '--folder', 'join'].includes(a) && !['--only', '--folder'].includes(args[i - 1]));
const only = after('--only')?.split(',') ?? null;
if (strange.length || only?.some((n) => !starts.some((s) => s.name === n))) { console.log(usage); process.exit(1); }
if (process.platform !== 'win32') { console.log(`the tour is the PC's (Direct3D 11, where Unity keeps no pipeline states); the Mac's recording is node tools/measure/play/forms.mjs record\n${usage}`); process.exit(1); }

const raw = path.join(root, 'unity', 'Builds', 'forms-tour'), files = path.resolve(after('--folder') ?? path.join(root, 'docs', 'work', 'reviews', 'seventh-build', 'folder'));
const read = (f) => readFileSync(path.join(root, f), 'utf8'), switchesHere = read('unity/Assets/Boat/Scripts/World/CommandLine.cs');
const standing = starts.filter((s) => !s.needs || switchesHere.includes(`new("${s.needs}"`)), missing = starts.filter((s) => !standing.includes(s));
for (const s of missing) console.log(`${s.name}: not in this game yet (it has no ${s.needs})`);

function run(script, more) {
  const r = spawnSync(process.execPath, [path.join(root, script), ...more], { stdio: 'inherit' });
  return r.status === 0;
}

function built() {
  const ready = () => readStamp(here.folder)?.development && readStamp(here.folder)?.mountain && readStamp(here.folder)?.played;
  if (!ready() && (args.includes('--no-build') || !run('tools/make/build.mjs', ['--development', '--mountain', '--played', files]) || !ready())) { console.log(`no development build with the mountain in ${here.folder}: node tools/make/build.mjs --development --mountain --played`); return false; }
  return run('tools/make/three-cities.mjs', ['files', here.folder]);
}

async function played(args, log, minutes) {
  const game = startGame(playing(normalGame, args), { saves: 'forms-tour' }), until = Date.now() + minutes * 60000;
  let asked = false;
  while (game.exitCode === null && game.signalCode === null && Date.now() < until) {
    await new Promise((r) => setTimeout(r, 1000));
    if (asked || !existsSync(log) || !doneByItself.test(readFileSync(log, 'utf8'))) continue;
    asked = true;
    spawnSync('taskkill', ['/PID', String(game.pid)], { stdio: 'ignore' });
  }
  if (game.exitCode === null) stopGames([game]);
  return game.exitCode;
}

async function recorded(start) {
  const folder = path.join(raw, start.name), log = path.join(folder, 'walk.log'), began = Date.now();
  rmSync(folder, { recursive: true, force: true });
  mkdirSync(folder, { recursive: true });
  const startFile = readdirSync(files).find((f) => f.startsWith(`${start.file} `) && f.endsWith('.cmd')), tried = start.tried || start.lines ? path.join(folder, start.tried ? path.basename(start.tried) : 'eyes.txt') : null;
  if (!startFile) { console.log(`${start.name}: NOT recorded, no start file ${start.file} in ${files}`); return false; }
  if (tried) writeFileSync(tried, start.tried ? read(`tools/${start.tried}`) : `${start.lines(read).join('\n')}\n`);
  const code = await played(['-screen-width', '1920', '-screen-height', '1080', '-screen-fullscreen', '0', '-not', 'warm-ahead', ...argsOf(start, switchesOf(readFileSync(path.join(files, startFile), 'utf8')), { folder, tried }), '-logFile', log], log, start.minutes);
  const text = existsSync(log) ? readFileSync(log, 'utf8') : '', said = readdirSync(folder).filter((f) => f.endsWith('said.txt')).map((f) => readFileSync(path.join(folder, f), 'utf8')).join('\n');
  for (const l of new Set([...text.split(/\r?\n/).filter((l) => /^FORMS /.test(l)), ...said.split('\n').filter((l) => /: NOT /.test(l))])) console.log(`    ${l}`);
  const whole = (code === 0 || start.city) && /^FORMS recorded/m.test(text);
  console.log(`${start.name}: ${whole ? 'recorded' : `NOT whole (the game ended with ${code}; ${log})`}, ${((Date.now() - began) / 60000).toFixed(1)} minutes`);
  return whole;
}

async function shadersHere() {
  const cache = path.join(root, '.cache', 'unity-compile');
  mkdirSync(cache, { recursive: true });
  const { data } = await editorData(versionOf(unityDir), cache, lockedPackages(unityDir).filter((p) => p.source === 'builtin').map((p) => p.name), console.log);
  const place = placer(unityDir, new Map((await packageFolders(unityDir, cache, data, console.log)).map((p) => [p.name, p.folder])), root), files = [...walk(path.join(unityDir, 'Assets')).map((f) => `Assets/${f}`), 'ProjectSettings/QualitySettings.asset'], world = worldOf(unityDir, files);
  const texts = new Map(files.filter((f) => f.endsWith('.shader')).map((f) => [f, readFileSync(path.join(unityDir, f), 'utf8')])), named = new Map([...texts].map(([f, text]) => [nameOf(text), f])), had = new Map();
  const all = (shader) => { const f = named.get(shader); if (!had.has(shader)) had.set(shader, f ? variantsOf(`unity/${f}`, texts.get(f), { place, world, most: 512, macros: machines[0].macros }).variants : []); return had.get(shader); };
  return { variantsOf: all, declaredBy: (shader, pass) => { const v = all(shader).find((v) => passNamed(v.pass) === pass && v.profile.startsWith('ps')); return v ? new Set(v.declared) : null; } };
}

async function join() {
  const places = standing.flatMap((s) => { const folder = path.join(raw, s.name), walked = path.join(folder, 'walk.log'), log = existsSync(walked) ? readFileSync(walked, 'utf8') : ''; return (existsSync(folder) ? readdirSync(folder) : []).filter((f) => f.endsWith('.forms.txt')).sort().map((f) => ({ start: s.name, name: f.slice(0, -'.forms.txt'.length), text: filled(readFileSync(path.join(folder, f), 'utf8'), f.slice(0, -'.forms.txt'.length), log) })); });
  const lacking = standing.filter((s) => !places.some((p) => p.start === s.name));
  if (lacking.length) { console.log(`NOT kept: not recorded on this machine yet: ${lacking.map((s) => s.name).join(', ')}. What was recorded stays in ${raw}: --only ${lacking.map((s) => s.name).join(',')}`); return 1; }
  const strangers = places.filter((p) => !p.text.startsWith(`# ${kinds.Windows},`));
  if (strangers.length) { console.log(`NOT kept: ${strangers[0].start} was not recorded under Direct3D 11: ${strangers[0].text.split('\n')[0]}`); return 1; }
  const shaders = await shadersHere(), known = places.map((p) => ({ ...p, text: trimmed(p.text, shaders.declaredBy) })), rows = counted([...known, ...addedByName(known, shaders, Object.keys(rare))]), folder = `${keptFolder}/${kinds.Windows}`, to = path.join(root, folder);
  for (const l of told(rows)) console.log(l);
  mkdirSync(to, { recursive: true });
  for (const f of readdirSync(to)) rmSync(path.join(to, f), { force: true });
  const meta = (f) => { if (!existsSync(path.join(root, `${f}.meta`))) writeFileSync(path.join(root, `${f}.meta`), metaFor(f)); };
  meta(folder);
  for (const { file, text } of kept(rows)) { writeFileSync(path.join(to, file), text); meta(`${folder}/${file}`); }
  writeFileSync(path.join(raw, 'table.md'), `${told(rows).join('\n')}\n`);
  console.log(`kept in ${folder}: ${kept(rows).length} lists. Commit them, build again without --development, then: node tools/check/first-met.mjs --on Windows`);
  return 0;
}

if (args.includes('join')) process.exit(await join());
if (!built()) process.exit(1);
await take('forms-tour.mjs');
let whole = true;
for (const start of standing.filter((s) => !only || only.includes(s.name))) whole = await recorded(start) && whole;
const joined = await join();
process.exit(whole ? joined : 1);
