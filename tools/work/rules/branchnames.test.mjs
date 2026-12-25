// The retired branches rule (T137, T142, D54), tools/work/rules/branchnames.mjs: an old development line named outside the history fails, in it passes, a work branch (chore/ too) is no retired line, and the repository holds it.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { execFileSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';
import { retiredFindings, isHistory } from './branchnames.mjs';
import { retiredBranches, prefixes } from '../../lib/branches.mjs';

const [first, second] = retiredBranches;

test('a retired line named in a tool, a skill or a doc fails; in the rulings or a study it passes', () => {
  const r = retiredFindings([
    ['tools/check/picked.mjs', `const base = 'origin/${first}';`],
    ['.claude/skills/batch-merge/SKILL.md', `merge into ${second}-2026-11-29`],
    ['docs/work/RULINGS.md', `made from ${second}-2026-11-29 with ${first} merged in`],
    ['docs/design/studies/C50/README.md', `on ${first}`],
    ['docs/work/how-we-work.md', 'branch from develop'],
    ['docs/design/adr/0054-git-flow-develop-and-main.md', 'a chore on chore/T138-the-baseline, cut from develop'],
  ]);
  assert.equal(r.errors.length, 2);
  assert.match(r.errors[0], /tools\/check\/picked\.mjs:1: branch: .* is retired/);
  assert.match(r.errors[1], /SKILL\.md:1/);
  assert.equal(r.inHistory, 2);
  assert.ok(isHistory('docs/design/studies/T118/plan.txt'));
  assert.ok(!isHistory('docs/work/HANDOFF.md'));
});

test('no work branch, chore/ with feature/, bugfix/, hotfix/ and release/, reads as a retired line (T142)', () => {
  const named = Object.values(prefixes).map((p) => `${p}X1-a-task`);
  assert.ok(named.includes('chore/X1-a-task'));
  assert.deepEqual(retiredFindings(named.map((b, i) => [`tools/lib/f${i}.mjs`, `cut ${b} from develop`])).errors, []);
});

test('the repository names no retired line outside the history', () => {
  const root = fileURLToPath(new URL('../../..', import.meta.url));
  let paths = [];
  try { paths = execFileSync('git', ['-C', root, 'grep', '-l', '-I', '-E', retiredBranches.map((b) => b.replace(/[/-]/g, '.')).join('|')], { encoding: 'utf8' }).split('\n').filter(Boolean); } catch (e) { if (e.status !== 1) throw e; }
  assert.deepEqual(retiredFindings(paths.map((p) => [p, readFileSync(root + p, 'utf8')])).errors, []);
});
