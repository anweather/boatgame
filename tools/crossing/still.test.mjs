// What the lint asks of a branch: a listed file that its change stops in the browser is named with its line, one that was refused before and is on no list is let be (left out where there is no .NET 8), and nothing is asked when no plain file changed.
import assert from 'node:assert/strict';
import { mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { test } from 'node:test';
import { hasNet } from '../rule-page/dotnet.mjs';
import { root } from './crossing.mjs';
import { asksWhat, fallenOff } from './still.mjs';

const S = 'unity/Assets/Boat/Scripts/', refused = 'LandPlan/RockKept.cs', skip = hasNet() ? false : 'no .NET 8 on this machine';

test('only a plain file, the turner or the sums under it make it ask', () => {
  const plain = new Set([S + 'Life/A.cs']);
  assert.deepEqual(asksWhat([S + 'Life/B.cs', 'docs/a.md'], plain), { ask: false, files: [] });
  assert.deepEqual(asksWhat([S + 'Life/A.cs', S + 'Life/B.cs'], plain), { ask: true, files: ['Life/A.cs'] });
  assert.deepEqual(asksWhat(['tools/walk-code/Turner/Sums.cs', S + 'Life/A.cs'], plain), { ask: true, files: [] });
});

test('a listed file that is refused is named with its line; one refused before and on no list is not', { skip, timeout: 300000 }, () => {
  const folder = mkdtempSync(join(tmpdir(), 'listed-')), list = join(folder, 'list.txt'), before = () => readFileSync(join(root, S + refused), 'utf8'), asked = () => fallenOff(root, [S + refused], new Set([S + refused]), before, list);
  try {
    writeFileSync(list, '# none\n');
    assert.deepEqual(asked().errors, []);
    writeFileSync(list, `${refused}\n`);
    assert.match(asked().errors[0], /RockKept\.cs ran in the browser .* stopped at \w+\.cs:\d+ /);
  } finally {
    rmSync(folder, { recursive: true });
  }
});
