// The game compiled as Unity compiles it, for whoever asks (unity-compile.mjs, tools/work/inside.mjs): the Editor's parts and the packages found or fetched, the assemblies planned for each player, and what the compiler said.
import { mkdirSync } from 'node:fs';
import path from 'node:path';
import { versionOf } from '../../lib/reopen.mjs';
import { planFor, settingsOf, targets, wholeOf } from './assemblies.mjs';
import { editorData, lockedPackages, packageFolders } from './editor.mjs';
import { compileAll } from './scripts.mjs';

export async function compiledGame({ unityDir, root, cache, log }) {
  mkdirSync(cache, { recursive: true });
  const relative = (f) => path.relative(root, f).split(path.sep).join('/');
  const version = versionOf(unityDir), builtIn = lockedPackages(unityDir).filter((p) => p.source === 'builtin').map((p) => p.name);
  const { data } = await editorData(version, cache, builtIn, log);
  const packages = await packageFolders(unityDir, cache, data, log), assets = path.join(unityDir, 'Assets');
  const whole = wholeOf([{ folder: assets, ours: true, id: 'assets', shown: (f) => `unity/Assets/${f}` }, ...packages.map((p) => ({ folder: p.folder, ours: p.ours, id: `${p.name}@${p.version}`, shown: (f) => (p.ours ? relative(path.join(p.folder, f)) : `${p.name}/${f}`) }))]);
  const settings = settingsOf(unityDir), plans = new Map(targets.map((t) => [t.id, planFor(t, whole, { version, settings, packages })]));
  return { data, version, packages, whole, plans, assets, ...(await compileAll({ plans, targets, version, data, cache, root })) };
}
