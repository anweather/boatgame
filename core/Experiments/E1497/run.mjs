// Experiment #1497: runs each long test class alone (or `Sub=Picked` a subclass the picker knows by its parent's name; `--start` each project with no test, what loading and finding the tests runs), the island cache emptied first, with the runtime's method-load events on (EventPipe), and keeps the repository files whose methods ran (E1497's reader, through each assembly's PDB), a JSON file a class.
import { spawnSync } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, readdirSync, rmSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { load } from '../../../tools/check/picked.mjs';
import { layout } from '../../../tools/lib/testprojects.mjs';
import { longClasses, readTrxFolder } from '../../../tools/lib/longpass.mjs';

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..', '..', '..');
const out = path.join(root, 'docs/research/experiments/1497-test-map/runs');
const work = path.join(root, process.env.E1497_WORK ?? '.cache/e1497');
const reader = path.join(root, 'core/Experiments/E1497/bin/Debug/net8.0/e1497.dll');
const order = ['Measure', 'Life', 'Editor', 'Goals', 'Valleychem', 'Integration.Patches', 'Integration.Sailing', 'Landplan', 'Integration.Islands', 'Sea', 'Sky', 'Islandmaker', 'Boats', 'Ship'];
const rank = (p) => { const i = order.findIndex((o) => p.endsWith(`Tests.${o}.csproj`)); return i < 0 ? order.length : i; };
const traced = { DOTNET_EnableEventPipe: '1', DOTNET_EventPipeConfig: 'Microsoft-Windows-DotNETRuntime:0x18:5', DOTNET_EventPipeOutputStreaming: '1' };

const only = process.argv.slice(2);
const ctx = load(root);
const all = longClasses(ctx, layout(ctx));
const under = only.filter((a) => a.includes('=')).map((a) => a.split('=')).map(([c, as]) => ({ ...all.find((x) => x.c === as), c, pickedAs: as }));
const start = only.includes('--start');
const classes = start ? [...new Set(all.map((x) => x.p))].map((p) => ({ c: 'E1497NoTest', p, file: null, start: p.split('/')[1] })) : under.length ? under : all.filter((x) => !only.length || only.includes(x.c)).sort((a, b) => rank(a.p) - rank(b.p) || a.c.localeCompare(b.c));
mkdirSync(out, { recursive: true });
for (const x of classes) {
  const kept = x.start ? path.join(out, '..', 'runs-start', `${x.start}.json`) : path.join(out, `${x.c}.json`);
  mkdirSync(path.dirname(kept), { recursive: true });
  if (existsSync(kept)) continue;
  if (!x.start) rmSync(path.join(root, '.cache/islands'), { recursive: true, force: true });
  rmSync(work, { recursive: true, force: true });
  mkdirSync(path.join(work, 'traces'), { recursive: true });
  const began = Date.now();
  const r = spawnSync('dotnet', ['test', x.p, '--no-build', '--logger', 'trx', '--results-directory', path.join(work, 'trx'), '--', `NUnit.Where=cat == Long && class == ${x.c}`], { cwd: root, encoding: 'utf8', maxBuffer: 1 << 28, env: { ...process.env, ...traced, DOTNET_EventPipeOutputPath: path.join(work, 'traces', 't_{pid}.nettrace') } });
  const seconds = Math.round((Date.now() - began) / 1000);
  const results = readTrxFolder(path.join(work, 'trx')).get(x.c) ?? null;
  spawnSync('sleep', ['3']);
  const traces = readdirSync(path.join(work, 'traces')).map((f) => path.join(work, 'traces', f));
  const methods = path.join(work, 'files.json');
  const read = spawnSync('dotnet', [reader, root, methods, ...traces], { cwd: root, encoding: 'utf8', maxBuffer: 1 << 28 });
  if (read.status !== 0) console.log(read.stdout, read.stderr);
  const files = existsSync(methods) ? JSON.parse(readFileSync(methods, 'utf8')) : {};
  writeFileSync(kept, JSON.stringify({ class: x.c, ...(x.pickedAs ? { pickedAs: x.pickedAs } : {}), project: x.p, file: x.file, seconds, exit: r.status, results, files }, null, 1) + '\n');
  console.log(`${x.c}: ${seconds} s, exit ${r.status}, ${JSON.stringify(results)}, ${Object.keys(files).length} files ran`);
}
console.log(`kept ${readdirSync(path.dirname(path.join(out, '..', start ? 'runs-start' : 'runs', 'x'))).length} of ${classes.length}`);
