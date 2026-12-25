#!/usr/bin/env node
// Compiles the game's C# as Unity would, with no Editor open: every assembly by Unity's own compiler, its options and its references, taken from the calls the Editor left in a clone's Library (tools/lib/offline.mjs).
import { execFileSync, spawn } from 'node:child_process';
import { createHash } from 'node:crypto';
import { existsSync, mkdirSync, readFileSync, readdirSync, writeFileSync } from 'node:fs';
import { cpus } from 'node:os';
import path from 'node:path';
import { root, unityDir } from '../lib/machine.mjs';
import { assembliesOf, callFor, needsOf, scriptingOf, wantedOf, likestOf } from '../lib/offline.mjs';

const usage = `node tools/make/compile-offline.mjs [--tests | --build] [--only Boat.Land,Boat.Asks] [--library <a clone's unity folder>] [--gently]
    this clone's or worktree's C#, compiled with no Editor: the errors, then how many assemblies compile; exits 1 on an error
    --tests: the Editor's test assemblies too; --build: as the built game compiles it, without the Editor's halves (after one build
      in that Library); --only: those named and all they stand on
    --library: whose Library to take Unity's calls from (default: this folder's own, or the first worktree beside it that has one;
      the Editor must have compiled there once)
    --gently: on the slow cores of a Mac, beside something that is being timed
    Shaders, scenes, .meta files and imports are not looked at: before a merge the Editor still compiles (make/compile.mjs)`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const given = (flag) => (args.includes(flag) ? args[args.indexOf(flag) + 1] : null);
const slashed = (f) => f.split(path.sep).join('/');

const built = args.includes('--build');

function callsIn(unity) {
  const bee = path.join(unity, 'Library', 'Bee', 'artifacts');
  if (!existsSync(bee)) return null;
  const dags = readdirSync(bee).filter((d) => d.endsWith(built ? 'P.dag' : 'E.dag')).map((d) => path.join(bee, d));
  const best = dags.map((d) => [d, readdirSync(d).filter((f) => /^Boat\..*\.rsp$/.test(f) && !f.endsWith('.mvfrm.rsp'))]).sort((a, b) => b[1].length - a[1].length)[0];
  return best?.[1].length ? new Map(best[1].map((f) => [f.slice(0, -4), path.join(best[0], f)])) : null;
}

function library() {
  const asked = given('--library');
  if (asked) return path.resolve(asked);
  const beside = execFileSync('git', ['worktree', 'list', '--porcelain'], { cwd: root, encoding: 'utf8' }).split('\n').filter((l) => l.startsWith('worktree ')).map((l) => path.join(l.slice(9), 'unity'));
  return [unityDir, ...beside].find(callsIn) ?? unityDir;
}

const unity = library(), calls = callsIn(unity);
if (!calls) { console.log(`no calls of Unity's compiler in ${unity}: ${built ? 'build the game' : 'open the Editor'} there once, or name a clone with --library`); process.exit(2); }

const assets = path.join(unityDir, 'Assets'), out = path.join(unityDir, 'Builds', built ? 'offline-build' : 'offline');
mkdirSync(out, { recursive: true });
const files = readdirSync(assets, { recursive: true, withFileTypes: true }).filter((e) => e.isFile() && /\.(cs|asmdef|asmref)$/.test(e.name)).map((e) => slashed(path.relative(assets, path.join(e.parentPath, e.name))));
const all = assembliesOf(files, (f) => readFileSync(path.join(assets, f), 'utf8'));
const wanted = wantedOf(all, { tests: args.includes('--tests'), only: given('--only')?.split(','), built });
const plainest = calls.get('Boat.World') ?? [...calls.values()][0];
const linesOf = (f) => readFileSync(f, 'utf8').split(/\r?\n/).filter(Boolean);
const scripting = scriptingOf(linesOf(plainest));
const dotnet = path.join(scripting, 'NetCoreRuntime', process.platform === 'win32' ? 'dotnet.exe' : 'dotnet'), csc = path.join(scripting, 'DotNetSdkRoslyn', 'csc.dll');
const hash = (parts) => { const h = createHash('sha1'); for (const p of parts) h.update(p); return h.digest('hex'); };

function compile(name) {
  const a = all.get(name), call = callFor(a, linesOf(calls.get(name) ?? calls.get(likestOf(a, all, calls.keys())) ?? plainest), all, { out: slashed(out), sources: slashed(assets) });
  const rsp = path.join(out, `${name}.rsp`), stamp = path.join(out, `${name}.stamp`), dll = path.join(out, `${name}.dll`);
  const key = hash([call.join('\n'), ...a.sources.map((s) => readFileSync(path.join(assets, s))), ...needsOf(a, all).filter((n) => n !== 'Boat.Analyzers').map((n) => readFileSync(path.join(out, `${n}.ref.dll`)))]);
  if (existsSync(dll) && existsSync(stamp) && readFileSync(stamp, 'utf8') === key) return Promise.resolve({ name, code: 0, kept: true, errors: [] });
  writeFileSync(rsp, call.join('\n'));
  const run = [dotnet, 'exec', csc, '/nostdlib', '/noconfig', `@${rsp}`], quiet = args.includes('--gently') && process.platform === 'darwin' ? ['taskpolicy', '-b', ...run] : run;
  return new Promise((done) => {
    const c = spawn(quiet[0], quiet.slice(1), { cwd: unity });
    let text = '';
    c.stdout.on('data', (d) => (text += d));
    c.stderr.on('data', (d) => (text += d));
    c.on('close', (code) => {
      if (code === 0) writeFileSync(stamp, key);
      done({ name, code, errors: [...new Set(text.split(/\r?\n/).filter((l) => /error /.test(l)))], text });
    });
  });
}

const began = Date.now(), left = new Set(wanted), running = new Map(), over = new Set(), failed = new Set();
const most = args.includes('--gently') ? 4 : Math.max(2, Math.floor(cpus().length * 0.7));
const untried = [];
let kept = 0;
while (left.size || running.size) {
  for (const name of [...left]) {
    const mine = needsOf(all.get(name), all).filter((r) => r !== 'Boat.Analyzers');
    if (mine.some((r) => failed.has(r))) { left.delete(name); failed.add(name); untried.push(name); }
    else if (running.size < most && mine.every((r) => over.has(r))) { left.delete(name); running.set(name, compile(name)); }
  }
  if (!running.size) break;
  const r = await Promise.race(running.values());
  running.delete(r.name);
  if (r.kept) kept++;
  if (r.code === 0) { over.add(r.name); continue; }
  failed.add(r.name);
  console.log(`${r.name}${calls.has(r.name) ? '' : ' (a new assembly)'}:`);
  for (const e of r.errors.length ? r.errors : [r.text.trim()]) console.log(`  ${slashed(e).replace(`${slashed(root)}/`, '')}`);
}
if (untried.length) console.log(`not tried, they stand on what failed: ${untried.join(', ')}`);
for (const name of left) { failed.add(name); console.log(`${name}: not tried, its references go round in a circle`); }
console.log(`${over.size} of ${wanted.length} assemblies compile${kept ? `, ${kept} of them unchanged since the last run` : ''}, ${((Date.now() - began) / 1000).toFixed(0)} s`);
process.exit(failed.size ? 1 : 0);
