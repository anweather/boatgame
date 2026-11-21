import { test } from 'node:test';
import assert from 'node:assert/strict';
import { firstFailing } from './stack.mjs';

test('the first stacked commit that fails, the last tried first', () => {
  for (let n = 0; n <= 9; n++)
    for (let first = 0; first <= n; first++) {
      const tried = [];
      const at = firstFailing(n, (i) => { tried.push(i); return i < first; });
      assert.equal(at, first === n ? -1 : first, `${n} commits, the first failing ${first}`);
      if (n > 0) assert.equal(tried[0], n - 1);
      assert.ok(tried.length <= 1 + Math.ceil(Math.log2(n + 1)));
    }
});
