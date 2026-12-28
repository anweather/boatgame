// Whether the chalk city's planner still gives the very city another commit gave (#1794): lays the seeds by both, in a worktree of its own, and compares every bit of land, ground, ways, plots and plan. Usage: node tools/cities/alike.mjs <commit that has ashorelaid's fresh-print> [seeds]; exits 1 when they differ.
import { spawnSync } from 'node:child_process';
import { mkdtempSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { tools } from '../sky-bench/bench.mjs';

const root = resolve(dirname(fileURLToPath(import.meta.url)), '../..'), [commit, ...seeds] = process.argv.slice(2);
if (!commit) throw new Error('usage: node tools/cities/alike.mjs <commit> [seeds]');
const t = tools(), there = join(mkdtempSync(join(tmpdir(), 'cities-')), 'was');
const run = (what, args, cwd) => {
  const r = spawnSync(what, args, { cwd, env: t.env, encoding: 'utf8', maxBuffer: 1 << 28 });
  if (r.status) throw new Error((r.stdout + r.stderr).slice(-2000));
  return r.stdout;
};
const printed = (at) => {
  run(t.dotnet, ['build', 'tools/ashore-bench/Laid', '-c', 'Release', '-o', 'tools/ashore-bench/build/laid'], at);
  return run(t.dotnet, ['tools/ashore-bench/build/laid/ashorelaid.dll', 'fresh-print', ...(seeds.length ? seeds : ['18', '23', '5', '7'])], at).trim().split('\n');
};
run('git', ['worktree', 'add', '--detach', there, commit], root);
try {
  const was = printed(there), now = printed(root), apart = now.filter((l, k) => l !== was[k]);
  console.log(apart.length ? `differs:\n${apart.map((l) => `  was ${was[now.indexOf(l)]}\n  now ${l}`).join('\n')}` : `the same to the bit: seeds ${now.map((l) => l.split('\t')[0]).join(', ')}`);
  process.exitCode = apart.length ? 1 : 0;
} finally {
  run('git', ['worktree', 'remove', '--force', there], root);
}
