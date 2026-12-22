// Round times (#1542): the report on made-up commits and steps: the minutes, the median, the flags, and the loop split into build, measure and learn.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { report, readCommits } from './rounds.mjs';
import { readSteps } from '../lib/prototype.mjs';

const t0 = Date.parse('2026-12-22T10:00:00Z');
const at = (min) => t0 + min * 60000;
const iso = (min) => new Date(at(min)).toISOString();

test("a branch's rounds: minutes since the one before, the median and the flags", () => {
  const commits = [0, 8, 20, 60, 70].map((m, i) => ({ commit: `c${i}aaaaaaaa`, at: at(m), subject: `#1518 round ${i + 1}: try` }));
  const out = report({ branch: 'look/x', commits }).join('\n');
  assert.match(out, /look\/x: 5 rounds/);
  assert.match(out, /round   4 #1518 +40\.0 min/);
  assert.match(out, /median 11\.0 min a round/);
  assert.match(out, /no step log here/);
  assert.match(out, /FLAG: round 4 \(#1518\) took 40\.0 minutes, over 30/);
  assert.equal(report({ branch: 'look/y', commits: [{ commit: 'a', at: 0, subject: 'no rounds' }] })[0], 'look/y: no round commits ("#<issue> round <n>: ...")');
});

test("with the step log, each round's build, measure and learn, only this branch's steps", () => {
  const commits = [0, 10].map((m, i) => ({ commit: `c${i}aaaaaaaa`, at: at(m), subject: `#7 round ${i + 1}` }));
  const steps = readSteps([`${iso(2)}\tcompile.mjs\tbuild\t60\tlook/x\tc0`, `${iso(5)}\tviews.mjs\tmeasure\t120\tlook/x\tc0`, `${iso(6)}\tviews.mjs\tmeasure\t500\tfeature/other\tz`].join('\n'));
  const out = report({ branch: 'look/x', commits, steps }).join('\n');
  assert.match(out, /round   2  build   1:00  measure   2:00  learn   5:00  of 10:00/);
  assert.match(out, /the loop in all: build 1:00 \(10%\), measure 2:00 \(20%\), learn 5:00 \(50%\)/);
  assert.match(out, /views\.mjs: 1 runs/);
});

test("git's log lines are read as commits", () => {
  assert.deepEqual(readCommits('abc\t1766397600\t#1 round 2: a\tb\n'), [{ commit: 'abc', at: 1766397600000, subject: '#1 round 2: a\tb' }]);
});
