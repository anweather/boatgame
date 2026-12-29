#!/usr/bin/env node
// Which forms of the game's shaders a scene can ask for that no recording holds (unity/docs/first-met.md), without Unity: each pass in the keyword sets the game can turn on (check/unity-compile) against the lists kept with the build; which listed ones a shader has no more; and a word the game has on all the time that a recording was made without (lib/always-on.mjs).
import { existsSync, mkdirSync, readFileSync, readdirSync } from 'node:fs';
import path from 'node:path';
import { root, unityDir } from '../lib/machine.mjs';
import { askedBy, compared, keptFolder, kinds, nameOf, readForms, told } from '../lib/firstmet.mjs';
import { recordingsJudged, staleSaid } from '../lib/always-on.mjs';
import { versionOf } from '../lib/reopen.mjs';
import { walk } from './unity-compile/assemblies.mjs';
import { editorData, lockedPackages, packageFolders } from './unity-compile/editor.mjs';
import { machines, placer, variantsOf, worldOf } from './unity-compile/shaders.mjs';

const usage = `node tools/check/first-met.mjs [--scene Assets/Boat/Scenes/SailingTest.unity] [--on Windows|Mac] [--all]
    a line a pass that is not wholly recorded; --all: every form by name; exits 1 when a listed form is one its shader has no more, or a recording was made without a word the game has on all the time`;
const args = process.argv.slice(2), after = (f, d) => (args.includes(f) ? args[args.indexOf(f) + 1] : d);
const strange = args.filter((a, i) => (a.startsWith('--') ? !['--scene', '--on', '--all'].includes(a) : !['--scene', '--on'].includes(args[i - 1])));
if (strange.length) { console.log(`not known: ${strange.join(' ')}\n${usage}`); process.exit(2); }
const scene = after('--scene', 'Assets/Boat/Scenes/SailingTest.unity'), on = after('--on', null);
if (on !== null && !kinds[on]) { console.log(usage); process.exit(2); }
if (!existsSync(path.join(unityDir, scene))) { console.log(`no scene ${scene}\n${usage}`); process.exit(2); }

const cache = path.join(root, '.cache', 'unity-compile');
mkdirSync(cache, { recursive: true });
const files = [...walk(path.join(unityDir, 'Assets')).map((f) => `Assets/${f}`), 'ProjectSettings/QualitySettings.asset'];
const text = (f) => readFileSync(path.join(unityDir, f), 'utf8');
const { data } = await editorData(versionOf(unityDir), cache, lockedPackages(unityDir).filter((p) => p.source === 'builtin').map((p) => p.name), console.log);
const place = placer(unityDir, new Map((await packageFolders(unityDir, cache, data, console.log)).map((p) => [p.name, p.folder])), root), world = worldOf(unityDir, files);
const byGuid = new Map(files.filter((f) => f.endsWith('.meta')).map((f) => [/^guid: (\w+)/m.exec(text(f))?.[1], f.slice(0, -5)]));
const ours = files.filter((f) => f.endsWith('.shader')), code = files.filter((f) => f.endsWith('.cs') && !/\/(Tests|Editor)\//.test(f)).map(text).join('\n');
const names = new Map(ours.map((f) => [f, nameOf(text(f))]));
const asked = askedBy([scene], { text, byGuid, shaderNames: ours.filter((f) => code.includes(`"${names.get(f)}"`)) });

let stale = 0;
for (const { machine, stale: old } of recordingsJudged(root)) {
  if (on && machine !== on) continue;
  for (const line of staleSaid(machine, old)) console.log(line);
  stale += old.length;
}
for (const [i, name] of Object.keys(kinds).entries()) {
  if (on && name !== on) continue;
  const folder = path.join(root, keptFolder, kinds[name]), lists = existsSync(folder) ? readdirSync(folder).filter((f) => f.endsWith('.forms.txt')).sort() : [];
  if (!lists.length) { console.log(`${name}: nothing is recorded (${keptFolder}/${kinds[name]}): every form of the ${asked.length} shaders ${path.basename(scene)} can ask for is met first in play. node tools/measure/play/forms.mjs record`); continue; }
  const forms = lists.flatMap((f) => readForms(readFileSync(path.join(folder, f), 'utf8')));
  const wanted = asked.map((f) => [names.get(f), variantsOf(`unity/${f}`, text(f), { place, world, most: 64, macros: machines[i].macros }).variants.filter((v) => v.entry && v.profile.startsWith('ps'))]);
  const words = new Set([...world.pipeline.keys(), ...wanted.flatMap(([, variants]) => variants.flatMap((v) => v.declared))]), all = wanted.map(([shader, variants]) => compared(shader, variants, forms, words));
  for (const line of all.flatMap((c) => told(c, args.includes('--all')))) console.log(line);
  const gone = all.reduce((n, c) => n + c.stale.length, 0);
  stale += gone;
  console.log(`${name}: ${forms.filter((f) => f.kept).length} forms kept in ${lists.length} chapters; of the ${asked.length} shaders ${path.basename(scene)} can ask for ${all.filter((c) => !c.met).length} are in no list, ${all.filter((c) => c.met && c.lacking.length).length} are recorded in part${gone ? `; ${gone} listed forms are gone from their shaders: record again` : ''}`);
}
process.exit(stale ? 1 : 0);
