#!/usr/bin/env node
// The long tests that name a change, run (T180): the core's [Category("Long")] test classes whose file changed or whose text names a changed C# file (its file name as a word) or a word given, run a project at a time with how many ran; --check fails when one of them has not passed on this commit (the record .cache/long-named.json).
import { execFileSync, spawnSync } from 'node:child_process';
import { readFileSync } from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { developTip } from '../lib/branches.mjs';
import { longTests, namedBy, byProject, whereOf, countOf, readNamed, writeNamed, notRunOn, namedRecordFile } from '../lib/longnamed.mjs';

const root = path.join(path.dirname(fileURLToPath(import.meta.url)), '..', '..');
const usage = `node tools/check/long.mjs [base] [--words a,b] [--as <path,...>] [--run | --check]
  the long test classes ([Category("Long")]) that name the change since base (origin/develop): a changed test file, or a
  long test whose text names a changed C# file's name (Fog.cs: Fog) or a word given; printed with why
  --run    run them, a test project at a time, and say how many ran; a class that passed is recorded for this commit
           (${namedRecordFile}) when the tree has no change
  --check  exit 1 when one of them has not passed on this commit (run with --run first)`;
const args = process.argv.slice(2);
const opt = (n) => { const i = args.indexOf(n); return i >= 0 ? args[i + 1] : undefined; };
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const g = (...a) => execFileSync('git', ['-C', root, ...a], { encoding: 'utf8', maxBuffer: 1 << 28 });
const base = args.find((a, i) => !a.startsWith('--') && !['--words', '--as'].includes(args[i - 1])) ?? developTip;
const as = opt('--as');
const changed = as ? as.split(',').filter(Boolean) : [...new Set((g('diff', '--name-only', '--no-renames', `${base}...HEAD`) + g('diff', '--name-only', '--no-renames', 'HEAD') + g('ls-files', '--others', '--exclude-standard')).split('\n').filter(Boolean))];
const words = (opt('--words') ?? '').split(',').filter(Boolean);
const read = (f) => { try { return readFileSync(path.join(root, f), 'utf8'); } catch { return null; } };
const named = namedBy(longTests(read), changed, words);
console.log(`${as ? `as if ${changed.length} files changed` : `since ${base}: ${changed.length} files changed`}${words.length ? `, and the words ${words.join(', ')}` : ''}`);
if (!named.length) { console.log('long tests naming the change: none'); process.exit(0); }
console.log(`long tests naming the change: ${named.length} classes`);
for (const x of named) console.log(`  ${x.c} (${x.p.split('/').pop().replace('.csproj', '')}): ${x.why}`);
const commit = g('rev-parse', 'HEAD').trim();
const clean = !as && g('status', '--porcelain', '--untracked-files=no').trim() === '';
if (args.includes('--check')) {
  const left = notRunOn(readNamed(root), commit, named);
  console.log(left.length ? `not passed on ${commit.slice(0, 9)}: ${left.map((x) => x.c).join(', ')}; run: node tools/check/long.mjs ${base === developTip ? '' : `${base} `}--run` : `every one passed on ${commit.slice(0, 9)}`);
  process.exit(left.length ? 1 : 0);
}
if (!args.includes('--run')) {
  for (const [p, cs] of byProject(named)) console.log(`run: dotnet test ${p} -- "${whereOf(cs)}"`);
  process.exit(0);
}
const record = readNamed(root);
let failed = false;
for (const [p, cs] of byProject(named)) {
  console.log(`dotnet test ${p}: ${cs.join(', ')}`);
  const r = spawnSync(process.env.DOTNET ?? 'dotnet', ['test', p, '--', whereOf(cs)], { cwd: root, encoding: 'utf8', maxBuffer: 1 << 28 });
  const out = (r.stdout ?? '') + (r.stderr ?? '');
  process.stdout.write(out.split('\n').filter((l) => /Failed |Passed!|Failed!|error|Expected|But was/.test(l)).join('\n') + '\n');
  const n = countOf(out);
  const ok = r.status === 0 && n && n.total > 0;
  console.log(n ? `  ${n.total} long tests ran: ${n.passed} passed, ${n.failed} failed` : '  no count: the run did not finish');
  if (!ok) failed = true;
  if (clean) for (const c of cs) (record[commit] ??= {})[c] = ok ? 'passed' : 'failed';
}
if (clean) writeNamed(root, record);
else console.log(`not recorded: ${as ? '--as' : 'the tree has changes'}; commit and run again for --check`);
process.exit(failed ? 1 : 0);
