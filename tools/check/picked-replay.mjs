#!/usr/bin/env node
// The picked set's replay (T97, T105): for each commit named, the commit's code taken back out with its tests kept, the core's whole set run on that, and whether the classes that fail are all in the set tools/check/picked.mjs picks for the commit (the classes of the projects it runs).
import { execFileSync, spawn } from 'node:child_process';
import { existsSync, mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { load, changedSince, shown } from './picked.mjs';
import { pickProjects, layout, classesOf } from '../lib/testprojects.mjs';

const root = path.join(path.dirname(fileURLToPath(import.meta.url)), '..', '..');
const usage = `node tools/check/picked-replay.mjs <folder> <commit>...   [--side-by-side 3] [--as-is]
  each commit in a worktree of its own under <folder>: its changes to the code the core compiles taken back (its tests and
  project files kept), dotnet test core whole, and a line: the classes that failed, the classes of the projects picked (T105), and
  any failed class the picked set would have missed; a commit whose code taken back does not build is caught by the build,
  which both sets run. Writes <folder>/replay.json. A commit whose worktree already holds its run (replay.trx) is not run again,
  only picked again. --as-is runs each commit as it is (a commit that breaks a test on purpose, to see the picked set hold it).`;
const git = (...a) => execFileSync('git', ['-C', root, ...a], { encoding: 'utf8', maxBuffer: 1 << 28 });
const testMap = path.join(root, 'tools/work/test-modules.txt');

export function failedClasses(trx) {
  const cls = new Map();
  for (const m of trx.matchAll(/<UnitTest name="[^"]*"[^>]*id="([^"]+)"[\s\S]*?<TestMethod[^>]*className="([^"]+)"/g)) cls.set(m[1], m[2]);
  const failed = new Set();
  let ran = 0;
  for (const m of trx.matchAll(/<UnitTestResult [^>]*testId="([^"]+)"[^>]*outcome="([^"]+)"/g)) { ran++; if (m[2] !== 'Passed') failed.add(cls.get(m[1])); }
  return { failed: [...failed].sort(), ran };
}

export const missed = (failed, picked) => failed.filter((c) => !picked.includes(c));

function run(cmd, a, cwd, log) {
  return new Promise((resolve) => {
    const p = spawn(cmd, a, { cwd, stdio: ['ignore', 'pipe', 'pipe'] });
    let out = '';
    p.stdout.on('data', (d) => { out += d; });
    p.stderr.on('data', (d) => { out += d; });
    p.on('close', (code) => { writeFileSync(log, out); resolve({ code, out }); });
  });
}

async function replay(folder, commit, asIs = false) {
  const sha = git('rev-parse', commit).trim();
  const at = path.join(folder, sha.slice(0, 10));
  if (!existsSync(at)) git('worktree', 'add', '--detach', at, sha);
  const ctx = load(at, testMap);
  const changed = changedSince(`${sha}^`, sha);
  const asked = { ...ctx, before: shown(`${sha}^`), now: shown(sha) };
  const L = layout(ctx);
  const r0 = pickProjects(changed, { ...asked, layout: L });
  const picked = classesOf(r0.projects, L, ctx.s);
  const code = changed.filter((f) => ctx.s.units.get(f)?.game || (/^core\/(SeaLook|Weather)\/.*\.cs$/.test(f)));
  const back = code.filter((f) => { try { execFileSync('git', ['-C', root, 'cat-file', '-e', `${sha}^:${f}`], { stdio: 'ignore' }); return true; } catch { return false; } });
  if (back.length && !asIs) execFileSync('git', ['-C', at, 'checkout', `${sha}^`, '--', ...back]);
  const trx = path.join(at, 'replay.trx');
  const r = existsSync(trx) ? { code: null } : await run(process.env.DOTNET ?? 'dotnet', ['test', 'core', '--logger', `trx;LogFileName=${trx}`], at, path.join(at, 'replay.log'));
  const built = existsSync(trx);
  const { failed, ran } = built ? failedClasses(readFileSync(trx, 'utf8')) : { failed: [], ran: 0 };
  const line = {
    commit: sha.slice(0, 10), subject: git('log', '-1', '--format=%s', sha).trim().slice(0, 80), changed: changed.length, codeTakenBack: asIs ? 0 : back.length,
    built, ran, failed, projects: r0.projects.length, picked: picked.length, everything: r0.everything,
    missed: missed(failed, picked), exit: r.code,
  };
  console.log(JSON.stringify(line));
  return line;
}

const isMain = process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url);
if (isMain) {
  const args = process.argv.slice(2);
  if (args.includes('--help') || args.includes('-h') || args.length < 2) { console.log(usage); process.exit(args.length < 2 ? 2 : 0); }
  const most = Number(args[args.indexOf('--side-by-side') + 1]) || 3;
  const [folder, ...rest] = args.filter((a, i) => !a.startsWith('--') && args[i - 1] !== '--side-by-side');
  mkdirSync(folder, { recursive: true });
  const out = new Array(rest.length);
  let next = 0;
  await Promise.all(Array.from({ length: Math.min(most, rest.length) }, async () => { while (next < rest.length) { const i = next++; out[i] = await replay(folder, rest[i], args.includes('--as-is')); } }));
  writeFileSync(path.join(folder, 'replay.json'), JSON.stringify(out, null, 1));
}
