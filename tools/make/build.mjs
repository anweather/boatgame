#!/usr/bin/env node
// Compiles and builds the player for this machine from the open Editor (Boat > Build Windows on the PC, Boat > Build Mac on the Mac), prints the result, and stamps a build that worked with the commit and version it was made from (build-stamp.json, which release.mjs checks), with whose work is in it beside it (licences.txt, licences.mjs) and the lines the players agree to (terms.txt, terms.mjs); a Windows build loses the voices' library for ARM chips, which it cannot run (lib/leftout.mjs); a Mac build gets the library that keeps its compiled code together (code-together.mjs, D69) and is no build without it. It waits as long as Unity's log says a shader is still being compiled (lib/building.mjs).
import * as editor from '../lib/editor.mjs';
import { claim, clearRunInfo } from '../lib/driver.mjs';
import { here, root } from '../lib/machine.mjs';
import { leaveOutArm } from '../lib/leftout.mjs';
import { clearStamp, stampOf, writeStamp } from '../lib/release-guards.mjs';
import { buildLooks, buildMark, buildSaid, buildWorked } from '../lib/tour.mjs';
import { onExit } from '../lib/steps.mjs';
import { builtOrQuiet, logSince, logSize } from '../lib/building.mjs';
import { alive } from '../lib/reopen.mjs';
import { putIn, said } from './licences.mjs';
import { putIn as putTerms } from './terms.mjs';
import { appIn, putIn as putTogether, whyNot } from './code-together.mjs';
import { bareTheBuild } from '../lib/pdb-paths.mjs';
import { existsSync, readFileSync } from 'node:fs';
import path from 'node:path';
import { lacking, shadersForMany } from '../lib/many-in-one-draw.mjs';
import { lay } from '../lib/newer-compiler.mjs';
import { againstPlayed, playedFolder, startFilesOf } from '../lib/played.mjs';

const usage = `node tools/make/build.mjs [--single-looks] [--mountain] [--no-low-haze] [--direct3d12] [--development] [--played [<folder>]]     (here: ${here.menu}, into ${here.folder})
    --single-looks: with the shaders that draw one new look of the sky or the sea without the others (-cloud-fluff alone) at its own cost; a build without them draws every mix of them too, by the shader that holds them all
    --mountain: with the clouds that pass in front of a mountain and lie round it, for the city above the clouds (tools/make/three-cities.mjs); a build without them has no shader for it
    --no-low-haze: without the shaders that let the haze lie low (everybody has it since 2026-12-24), a third fewer in all, sooner made; its haze lies as before
    --direct3d12: for Direct3D 12 alone, our shaders by Unity's newer compiler (DXC): minutes where the older one takes an hour, for a build to look at; no release can ship it (unity/docs/newer-compiler.md)
    --development: a development build, the only kind that can record the shaders' forms (tools/measure/play/forms.mjs record); no release can ship it
    --played: for the start files of a play build alone (${playedFolder} unless a folder is said): what every one of them asks for, and the looks of the sky and the sea, is always on in it whatever is typed, so its sky, clouds, land, cliffs and sea need a third of the forms or fewer; it stops when a start file asks for something else; no release can ship it`;
if (process.argv.includes('--help') || process.argv.includes('-h')) { console.log(usage); process.exit(0); }
const single = process.argv.includes('--single-looks'), mountain = process.argv.includes('--mountain'), lowHaze = !process.argv.includes('--no-low-haze'), direct3d12 = process.argv.includes('--direct3d12'), development = process.argv.includes('--development'), played = process.argv.includes('--played');
if (played) {
  const said = process.argv[process.argv.indexOf('--played') + 1], folder = path.resolve(root, said && !said.startsWith('--') ? said : playedFolder), against = againstPlayed(startFilesOf(folder), readFileSync(path.join(root, 'unity/Assets/Boat/Scripts/World/AllNew.cs'), 'utf8'), readFileSync(path.join(root, 'unity/Assets/Boat/Scripts/World/AllLooks.cs'), 'utf8'));
  if (against.length) { console.log(`NOT built: a build for the start files in ${folder} would not be what they ask for:\n${against.join('\n')}`); process.exit(1); }
}
onExit('build.mjs', 'build');

function keptTogether(folder) {
  try { console.log(putTogether(appIn(folder))); } catch (e) {
    console.log(`NOT built: the game's compiled code could not be kept together, and the Mac's could crash (#1791, tools/make/code-together.mjs): ${whyNot(e)}`);
    process.exit(1);
  }
}

claim('build.mjs');
if (clearRunInfo()) console.log('removed a stray PerformanceTestRunInfo.json');
process.on('exit', () => {
  clearRunInfo();
  lay(root, false);
});
try {
  await editor.ready();
  const madeOf = stampOf(root), marks = lay(root, direct3d12);
  if (marks) console.log(direct3d12 ? `${marks} shaders asked of the newer compiler for this build` : `${marks} shaders were still marked for the newer compiler: taken out`);
  await editor.refresh();
  const cs = await editor.compileErrors();
  if (cs.length) {
    for (const m of cs.slice(0, 8)) console.log(m);
    console.log(`NOT built: ${cs.length} C# error${cs.length === 1 ? '' : 's'} (above)`);
    process.exit(1);
  }
  const counts = new Map();
  for (const m of await editor.errors()) { const k = m.slice(0, 300); counts.set(k, (counts.get(k) ?? 0) + 1); }
  for (const [m, n] of [...counts].sort().slice(0, 5)) console.log(`${String(n).padStart(7)} ${m}`);
  const stamp = { ...madeOf, looks: single ? 'each by itself too' : 'none, all or mixed', ...(development ? { development } : {}), ...(mountain ? { mountain } : {}), ...(lowHaze ? { lowHaze } : {}), ...(direct3d12 ? { direct3d12 } : {}), ...(played ? { played } : {}) };
  clearStamp(here.folder);
  const mark = buildMark(Date.now());
  await editor.evaluate(`UnityEngine.Debug.Log("${mark}"); return 1;`);
  const log = editor.text(await editor.evaluate('return UnityEngine.Application.consoleLogPath;')), pid = Number(await editor.evaluate('return System.Diagnostics.Process.GetCurrentProcess().Id;')), from = logSize(log);
  await editor.evaluate(`UnityEditor.SessionState.SetBool(WindowsBuild.SingleLooksAsked, ${single}); UnityEditor.SessionState.SetBool(WindowsBuild.DevelopmentAsked, ${development}); UnityEditor.SessionState.SetBool(WindowsBuild.MountainAsked, ${mountain}); UnityEditor.SessionState.SetBool(WindowsBuild.LowHazeAsked, ${lowHaze}); UnityEditor.SessionState.SetBool(WindowsBuild.PlayedAsked, ${played}); UnityEditor.SessionState.SetBool(WindowsBuild.Direct3D12Asked, ${direct3d12}); return 1;`);
  let returned = false;
  const menu = editor.menu(here.menu, 900).then(() => { returned = true; });
  await builtOrQuiet({ ready: async () => returned && await editor.tryEvaluate('return 1;', { timeoutSeconds: 20 }) === 1, log: () => logSince(log, from), alive: () => alive(pid) });
  await menu;
  await editor.answers();
  if (direct3d12 && lay(root, false)) await editor.refresh();
  const all = await editor.allLogs(), done = buildSaid(all, mark, here.name);
  const looks = buildLooks(all, mark, here.name);
  if (looks) console.log(looks);
  console.log(done ? done.slice(0, 200) : `no "${here.name} build" line in the console since this build began: the build did not finish`);
  if (!buildWorked(done)) process.exit(1);
  const refused = [...new Set([...logSince(log, from).matchAll(/Shader error in '([^']+)': (.*)/g)].map((m) => `${m[1]}: ${m[2]}`))];
  if (refused.length) {
    for (const r of refused.slice(0, 8)) console.log(`shader error: ${r.slice(0, 240)}`);
    console.log(`NOT built: ${refused.length} shader error${refused.length === 1 ? '' : 's'}, and what it draws would be missing (above)`);
    process.exit(1);
  }
  const forms = path.join(root, 'unity', 'Builds', `shader-forms-${here.name.toLowerCase()}.txt`), unseen = existsSync(forms) ? lacking(readFileSync(forms, 'utf8'), shadersForMany(root)) : null;
  if (unseen?.length) {
    console.log(`the build cannot draw what ${unseen.join(' and ')} draw${unseen.length === 1 ? 's' : ''} many at once, and it would not be there: tools/lib/many-in-one-draw.mjs`);
    process.exit(1);
  }
  if (process.platform === 'win32') console.log(leaveOutArm(here.folder));
  if (process.platform === 'darwin') keptTogether(here.folder);
  writeStamp(here.folder, stamp);
  if (process.platform === 'win32') console.log(`the place they were made at taken out of ${bareTheBuild(here.folder)} of the game's compiled files`);
  console.log(said(putIn(here.folder)));
  console.log(putTerms(here.folder));
  console.log(`stamped: the build is of ${stamp.commit.slice(0, 9)}, version ${stamp.version}${stamp.dirty ? ', with uncommitted changes (no release can ship it)' : ''}, the new looks ${stamp.looks}${direct3d12 ? ', for Direct3D 12 alone (no release can ship it)' : ''}${development ? ', a development build (no release can ship it)' : ''}${played ? ', for the start files of a play build alone (no release can ship it)' : ''}`);
  process.exit(0);
} catch (e) { editor.fail(e); }
