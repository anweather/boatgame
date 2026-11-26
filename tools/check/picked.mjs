#!/usr/bin/env node
// The picked set (T97): the core's test classes a change can move, printed and run by dotnet test --filter; a change to a file in no module runs them all; --check the test map (tools/work/test-modules.txt), --write a fresh one.
import { execFileSync, spawnSync } from 'node:child_process';
import { existsSync, readFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { readMap } from '../work/rules/modules.mjs';
import { readTestMap, survey, checkMap, pick, filter, proposeRow, closure } from '../lib/picked.mjs';

const root = path.join(path.dirname(fileURLToPath(import.meta.url)), '..', '..');
const usage = `node tools/check/picked.mjs [base] [--to <rev>]   the modules the change since base touches, those that depend on them, the test classes
                                              picked and the dotnet test line (base: origin/u1-sailing-test; --to: that commit, not the working tree)
  --run            run it (dotnet test core with the filter; nothing when no class is picked); the tools' tests too when tools/ or docs changed
  --long           the long ones of the picked classes (core/Tests/long.runsettings) in place of the plain ones
  --classes        only the picked classes, a line each
  --by-file        pick by file, not by module: the classes whose files reach a changed file through the core's references (not yet the rule)
node tools/check/picked.mjs --check       the test map's check: every test class in a module, every module with its classes or marked none,
                                              every module a class uses reached from its row
node tools/check/picked.mjs --graph       which modules the core's files use, and each test class's row with what it reaches
node tools/check/picked.mjs --write       a test map made from the code, rows kept where they pass (for the curator to read and commit)`;
const args = process.argv.slice(2);
const opt = (n) => { const i = args.indexOf(n); return i >= 0 ? args[i + 1] : undefined; };
const git = (...a) => execFileSync('git', ['-C', root, ...a], { encoding: 'utf8', maxBuffer: 1 << 28 });

export function load(at = root, testMap = path.join(at, 'tools/work/test-modules.txt')) {
  const read = (f) => readFileSync(path.join(at, f), 'utf8');
  const tracked = execFileSync('git', ['-C', at, 'ls-files', '--cached', '--others', '--exclude-standard'], { encoding: 'utf8', maxBuffer: 1 << 28 }).split('\n').filter((f) => f && existsSync(path.join(at, f)));
  const map = readMap(read('tools/work/modules.txt'));
  const s = survey({ tracked, read, map });
  const tm = readTestMap(readFileSync(testMap, 'utf8'), new Set(map.order));
  return { map, s, tm, tracked, exists: (f) => existsSync(path.join(at, f)), now: (f) => (existsSync(path.join(at, f)) ? read(f) : null) };
}

export function shown(rev, at = root) {
  return (f) => { try { return execFileSync('git', ['-C', at, 'show', `${rev}:${f}`], { encoding: 'utf8', maxBuffer: 1 << 28, stdio: ['ignore', 'pipe', 'ignore'] }); } catch { return null; } };
}

export function changedSince(base, to, at = root) {
  const g = (...a) => execFileSync('git', ['-C', at, ...a], { encoding: 'utf8', maxBuffer: 1 << 28 });
  const diff = to ? g('diff', '--name-only', '--no-renames', base, to) : g('diff', '--name-only', '--no-renames', base) + g('ls-files', '--others', '--exclude-standard');
  return [...new Set(diff.split('\n').filter(Boolean))];
}

const isMain = process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url);
if (isMain) main();

function main() {
  if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
  const ctx = load();
  const { map, s, tm } = ctx;
  if (args.includes('--check')) {
    const problems = checkMap(tm, s, map.order);
    for (const p of problems) console.log(p);
    const homes = new Set([...tm.classes.values()].flat());
    console.log(problems.length ? `${problems.length} problems` : `the test map holds: ${s.classes.size} test classes in ${homes.size} modules, ${tm.none.size} marked none`);
    process.exit(problems.length ? 1 : 0);
  }
  if (args.includes('--graph')) {
    for (const m of map.order) if (s.edges.has(m)) console.log(`${m.padEnd(12)} uses ${[...s.edges.get(m)].filter((n) => !s.units.has(n)).sort().join(' ') || '-'}`);
    for (const [c, f] of [...s.classes].sort()) {
      const row = tm.classes.get(c) ?? [];
      console.log(`${c.padEnd(32)} ${row.join(' ').padEnd(20)} reaches ${[...closure(row, s.edges)].filter((n) => !s.units.has(n)).length} modules  (${f})`);
    }
    process.exit(0);
  }
  if (args.includes('--write')) {
    const head = readFileSync(path.join(root, 'tools/work/test-modules.txt'), 'utf8').split('\n').filter((l) => l.startsWith('#') || l.startsWith('path ')).join('\n');
    const rows = [];
    for (const [c, f] of [...s.classes].sort()) {
      const old = tm.classes.get(c);
      const row = old && checkMap({ ...tm, problems: [], classes: new Map([[c, old]]) }, { ...s, classes: new Map([[c, f]]) }, []).length === 0 ? old : proposeRow(f, s);
      rows.push(`${c.padEnd(32)} ${row.join(' ')}`);
    }
    const homes = new Set(rows.flatMap((r) => r.split(/\s+/).slice(1)));
    const none = map.order.filter((m) => !homes.has(m));
    console.log(`${head}\n\n${rows.join('\n')}\n\nnone ${none.join(' ')}`);
    process.exit(0);
  }
  const base = args.find((a, i) => !a.startsWith('--') && !['--to'].includes(args[i - 1])) ?? 'origin/u1-sailing-test';
  const to = opt('--to');
  const changed = changedSince(base, to);
  const r = pick(changed, { ...ctx, before: shown(base), ...(to ? { now: shown(to) } : {}), byFile: args.includes('--by-file') });
  const all = [...s.classes.keys()].sort();
  if (args.includes('--classes')) { for (const c of r.classes) console.log(c); process.exit(0); }
  console.log(`since ${base}${to ? ` to ${to}` : ''}: ${changed.length} files changed`);
  for (const w of r.why) console.log(`  ${w}`);
  const long = args.includes('--long');
  const settings = long ? ['--settings', 'core/Tests/long.runsettings'] : [];
  if (r.everything) console.log(`everything: ${r.everything}`);
  else if (args.includes('--by-file')) console.log(`modules touched: ${r.touched.join(', ') || 'none'}; picked by file`);
  else {
    console.log(`modules touched: ${r.touched.join(', ') || 'none'}`);
    console.log(`depending on them: ${r.dependents.join(', ') || 'none'}`);
  }
  console.log(`test classes picked: ${r.classes.length} of ${all.length}${r.everything || r.classes.length > 12 ? '' : r.classes.length ? ` (${r.classes.join(', ')})` : ''}`);
  const tools = changed.some((f) => f.startsWith('tools/') || f.endsWith('.md'));
  const line = r.classes.length === 0 ? null : r.classes.length === all.length ? ['test', 'core', ...settings] : ['test', 'core', '--filter', filter(r.classes, all, long)];
  console.log(line ? `run: dotnet ${line.map((a) => (/[|&!~ ]/.test(a) ? `"${a}"` : a)).join(' ')}` : 'run: no core test (dotnet build core still proves it compiles)');
  if (tools) console.log('and: node --test "tools/**/*.test.mjs"');
  if (!args.includes('--run')) process.exit(0);
  let failed = 0;
  const dotnet = process.env.DOTNET ?? 'dotnet';
  if (line) failed |= spawnSync(dotnet, line, { cwd: root, stdio: 'inherit' }).status !== 0;
  else failed |= spawnSync(dotnet, ['build', 'core', '-nologo', '-v', 'q'], { cwd: root, stdio: 'inherit' }).status !== 0;
  if (tools) failed |= spawnSync(process.execPath, ['--test', 'tools/**/*.test.mjs'], { cwd: root, stdio: 'inherit' }).status !== 0;
  process.exit(failed ? 1 : 0);
}
