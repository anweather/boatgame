// The words a browser's test is skipped with (tools/lib/playwright-here.mjs).
import assert from 'node:assert/strict';
import { test } from 'node:test';
import { fileURLToPath } from 'node:url';
import { noBrowser } from './playwright-here.mjs';

test('a browser that is there skips nothing; one that is not is named', () => {
  assert.equal(noBrowser(() => fileURLToPath(import.meta.url)), false);
  assert.match(noBrowser(() => 'no/such/browser'), /no browser/);
  assert.match(noBrowser(() => { throw new Error('gone'); }), /no playwright/);
});
