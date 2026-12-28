// The black sky guard's judging (#1779): one black dot in one frame fails, a film cut short fails, and black is counted above the horizon only.
import test from 'node:test';
import assert from 'node:assert/strict';
import { execFileSync } from 'node:child_process';
import { mkdtempSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import path from 'node:path';
import { python } from '../../lib/machine.mjs';
import { blackIn, framesATurn, judged } from './black-sky.mjs';

const clean = () => Array(framesATurn).fill(0);

test('two turns without black pass', () => {
  assert.ok(judged([{ name: 'right', black: clean() }, { name: 'left', black: clean() }]).pass);
});

test('one black dot in one frame fails', () => {
  const r = judged([{ name: 'right', black: clean() }, { name: 'left', black: [...clean().slice(1), 1] }]);
  assert.equal(r.value, 1);
  assert.equal(r.pass, false);
});

test('a film that is missing or cut short fails', () => {
  assert.equal(judged([{ name: 'right', black: clean() }]).pass, false);
  assert.equal(judged([{ name: 'right', black: clean() }, { name: 'left', black: [0, 0] }]).pass, false);
});

test('black is counted in the sky, not below the horizon', () => {
  const folder = mkdtempSync(path.join(tmpdir(), 'black-sky-'));
  try {
    execFileSync(python, ['-c', 'import sys, os\nfrom PIL import Image\np = Image.new("RGB", (40, 40), (60, 90, 160))\np.paste((0, 0, 0), (3, 4, 6, 6))\np.paste((0, 0, 0), (0, 30, 40, 40))\np.save(os.path.join(sys.argv[1], "f0000.png"))', folder]);
    assert.deepEqual(blackIn(folder), [6]);
  } finally {
    rmSync(folder, { recursive: true, force: true });
  }
});
