#!/usr/bin/env node
// Compiles the game's Unity code on a machine with no Unity open, or none at all: every assembly for the Editor, a Windows and a Mac player by Unity's own compiler, and with --shaders every shader in every keyword set the game can turn on (tools/check/unity-compile/).
import { spawnSync } from 'node:child_process';
import { existsSync, mkdirSync, readdirSync, rmSync, statSync } from 'node:fs';
import path from 'node:path';
import { root, unityDir } from '../lib/machine.mjs';
import { planFor, settingsOf, targets, walk, wholeOf } from './unity-compile/assemblies.mjs';
import { editorData, lockedPackages, packageFolders, versionOf } from './unity-compile/editor.mjs';
import { metaFaults } from './unity-compile/metas.mjs';
import { compileAll, gathered } from './unity-compile/scripts.mjs';
import { compileShaders, slowest, slowestOf } from './unity-compile/shaders.mjs';

const usage = `node tools/check/unity-compile.mjs [--shaders [name,...]] [--sets <n>]
    the game's C# as Unity compiles it, for the Editor, a Windows and a Mac player: errors as path:line, then "all N
      assemblies compile"; the .meta files too; exits 1 on an error. No Unity is needed: on Linux the parts of the Editor that are
      read are fetched once into .cache/unity-compile (some 300 MB); on Windows and a Mac the installed Editor is used
      (UNITY_EDITOR names its Data folder, on a Mac Unity.app/Contents, when the Hub did not install it)
    --shaders: then every pass of every shader too, or of those whose path holds a name, for D3D11 and Metal,
      on Windows also by the older compiler Unity uses there (d3dcompiler_47.dll); the ten slowest are listed, and one over 60 s is an error
    --sets: a pass with more keyword sets than this (64) is compiled in few that hold every pair of keywords together`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const after = (flag) => { const next = args[args.indexOf(flag) + 1]; return args.includes(flag) && next && !next.startsWith('--') ? next : null; };
const unknown = args.filter((a, i) => a.startsWith('--') ? !['--shaders', '--sets'].includes(a) : !['--shaders', '--sets'].includes(args[i - 1]));
if (unknown.length) { console.log(`not known: ${unknown.join(' ')}\n${usage}`); process.exit(2); }

const proxied = process.env.HTTPS_PROXY || process.env.https_proxy;
if (proxied && !process.env.NODE_USE_ENV_PROXY) {
  const again = spawnSync(process.execPath, ['--no-warnings', ...process.argv.slice(1)], { stdio: 'inherit', env: { ...process.env, NODE_USE_ENV_PROXY: '1', NODE_EXTRA_CA_CERTS: process.env.NODE_EXTRA_CA_CERTS ?? process.env.SSL_CERT_FILE ?? '' } });
  process.exit(again.status ?? 2);
}

const daysKept = 14;
function sweep(folder) {
  if (!existsSync(folder)) return;
  for (const f of readdirSync(folder)) {
    const at = path.join(folder, f);
    if (f !== 'whole' && Date.now() - statSync(at).mtimeMs > daysKept * 86400000) rmSync(at, { recursive: true, force: true });
  }
}

const cache = path.join(root, '.cache', 'unity-compile'), began = Date.now(), seconds = () => `${Math.round((Date.now() - began) / 1000)} s`;
const relative = (f) => path.relative(root, f).split(path.sep).join('/');

async function main() {
  mkdirSync(cache, { recursive: true });
  const version = versionOf(unityDir), builtIn = lockedPackages(unityDir).filter((p) => p.source === 'builtin').map((p) => p.name);
  const { data } = await editorData(version, cache, builtIn, console.log);
  const packages = await packageFolders(unityDir, cache, data, console.log);
  const assets = path.join(unityDir, 'Assets'), ours = packages.filter((p) => p.ours);
  const metas = [metaFaults(assets, (f) => `unity/Assets/${f}`), ...ours.map((p) => metaFaults(p.folder, (f) => relative(path.join(p.folder, f))))].flat();
  const whole = wholeOf([{ folder: assets, ours: true, id: 'assets', shown: (f) => `unity/Assets/${f}` }, ...packages.map((p) => ({ folder: p.folder, ours: p.ours, id: `${p.name}@${p.version}`, shown: (f) => (p.ours ? relative(path.join(p.folder, f)) : `${p.name}/${f}`) }))]);
  const settings = settingsOf(unityDir), plans = new Map(targets.map((t) => [t.id, planFor(t, whole, { version, settings, packages })]));
  const faults = [...metas.filter((m) => !m.left).map((m) => m.error), ...whole.faults];
  for (const e of faults) console.log(e);
  for (const m of metas.filter((m) => m.left)) console.log(`note: ${m.error}`);
  const { results, untried, compiled, taken } = await compileAll({ plans, targets, version, data, cache, root });
  const all = new Set([...plans.values()].flatMap((p) => [...p.values()].filter((a) => a.ours).map((a) => a.name)));
  const failed = new Set(results.filter((r) => r.errors.length).map((r) => r.assembly)), few = new Map();
  for (const line of gathered(results, targets)) {
    const name = /\[([^\],]+)[^\]]*\]$/.exec(line)[1], seen = (few.get(name) ?? 0) + 1;
    few.set(name, seen);
    if (all.has(name) || seen <= 3) console.log(line);
  }
  const strange = [...failed].filter((n) => !all.has(n));
  if (strange.length) console.log(`Unity's own ${strange.join(', ')} did not compile: this tool is at fault, not the game`);
  if (untried.length) console.log(`not tried, they stand on what failed: ${untried.sort().join(', ')}`);
  const bad = new Set([...failed, ...untried].filter((n) => all.has(n)));
  console.log(`${bad.size ? `${all.size - bad.size} of ${all.size}` : `all ${all.size}`} assemblies compile${faults.length ? `, ${faults.length} other fault${faults.length > 1 ? 's' : ''}` : ''} (the Editor, a Windows and a Mac player; ${compiled} compiled, ${taken} unchanged, ${seconds()})`);
  let wrong = faults.length + failed.size;
  if (args.includes('--shaders')) {
    const files = [...walk(assets).map((f) => `Assets/${f}`), 'ProjectSettings/QualitySettings.asset'];
    const { faults: shaderFaults, counted } = await compileShaders({ unity: unityDir, root, data, cache, packages, version, files, only: after('--shaders')?.split(','), most: Number(after('--sets') ?? 64) });
    for (const [e, where] of [...shaderFaults].sort(([a], [b]) => a.localeCompare(b))) console.log(`${e} [${[...where][0]}${where.size > 1 ? ` and ${where.size - 1} more` : ''}]`);
    if (counted.times.length) console.log(`the ten slowest, in seconds (over ${slowest} is an error${counted.older ? '' : '; the older compiler, which Unity uses, is tried on Windows alone'}):\n${slowestOf(counted.times).join('\n')}`);
    if (counted.partly.size) console.log(`in pairs of keywords, not every set: ${[...counted.partly].sort().join(', ')}`);
    console.log(`${shaderFaults.size ? `${shaderFaults.size} shader error${shaderFaults.size > 1 ? 's' : ''}` : `all ${counted.shaders} shaders compile`} (${counted.passes} passes, ${counted.variants} variants for D3D11 and Metal${counted.older ? ", D3D11 by the older compiler too" : ''}; ${counted.taken} unchanged, ${seconds()})`);
    if (after('--shaders') && !counted.shaders) console.log('no shader of that name');
    wrong += shaderFaults.size + (counted.shaders ? 0 : 1);
  }
  ['assemblies', 'shaders', path.join('shaders', 'whole')].forEach((f) => sweep(path.join(cache, f)));
  return wrong ? 1 : 0;
}

try { process.exitCode = await main(); } catch (e) { console.log(`unity-compile stopped: ${e.message}`); process.exitCode = 2; }
