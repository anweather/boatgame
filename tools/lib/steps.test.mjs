// The step log (#1542): a line a tool run, tab-separated, appended to the log the environment names, read back by prototype.mjs.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { mkdtempSync, readFileSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { logStep, stepLine, timed } from './steps.mjs';
import { readSteps } from './prototype.mjs';

test('a step is one line: when, tool, part, seconds, branch, commit', () => {
  const line = stepLine({ tool: 'compile.mjs', part: 'build', seconds: 61.26, branch: 'look/x', commit: 'abc', at: new Date('2026-12-22T10:00:00Z') });
  assert.equal(line, '2026-12-22T10:00:00.000Z\tcompile.mjs\tbuild\t61.3\tlook/x\tabc\n');
  assert.deepEqual(readSteps(line), [{ at: Date.parse('2026-12-22T10:00:00Z'), tool: 'compile.mjs', part: 'build', seconds: 61.3, branch: 'look/x', commit: 'abc' }]);
});

test('logStep appends to the log named, takes only a known part, and is off when asked', () => {
  const dir = mkdtempSync(join(tmpdir(), 'steps-'));
  try {
    const file = join(dir, 'deep', 'steps.log');
    const env = { BOAT_STEPS_LOG: file };
    logStep({ tool: 'views.mjs', part: 'measure', seconds: 3, env });
    timed('golden.mjs', 'check', { env })();
    const steps = readSteps(readFileSync(file, 'utf8'));
    assert.deepEqual(steps.map((s) => [s.tool, s.part]), [['views.mjs', 'measure'], ['golden.mjs', 'check']]);
    assert.throws(() => logStep({ tool: 't', part: 'lunch', seconds: 1, env }), /part is one of build, measure, check/);
    assert.equal(logStep({ tool: 't', part: 'build', seconds: 1, env: { BOAT_STEPS_LOG: 'off' } }), null);
  } finally { rmSync(dir, { recursive: true, force: true }); }
});
