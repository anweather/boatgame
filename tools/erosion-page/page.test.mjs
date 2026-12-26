// The erosion page's rule in the browser's own language gives the ground .NET gives, to the bit, on both islands: long ages, beds and a storm (#1770). Left out, and said so, where there is no .NET.
import assert from 'node:assert/strict';
import { execFileSync } from 'node:child_process';
import { mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join } from 'node:path';
import { test } from 'node:test';
import { fileURLToPath, pathToFileURL } from 'node:url';
import { hasNet } from '../walk-code/make.mjs';

const here = dirname(fileURLToPath(import.meta.url));

test('the page works the same ground as the game', { skip: !hasNet() && 'no .NET here' }, async () => {
  const made = process.env.PAGE ?? mkdtempSync(join(tmpdir(), 'erosion-'));
  if (!process.env.PAGE) execFileSync('node', [join(here, 'make.mjs'), made], { stdio: 'ignore' });
  const tried = mkdtempSync(join(tmpdir(), 'erosion-tried-'));
  writeFileSync(join(tried, 'package.json'), '{"type":"module"}');
  for (const f of ['worker.js', 'rules.js']) writeFileSync(join(tried, f), readFileSync(join(made, f)));
  globalThis.fetch = async (f) => ({ json: async () => JSON.parse(readFileSync(join(made, f), 'utf8')) });
  const { told, digest } = await import(pathToFileURL(join(tried, 'worker.js')));
  for (const name of ['dome', 'valley']) {
    const it = await told(name);
    assert.equal(digest(it), it.digest, name);
  }
  rmSync(tried, { recursive: true });
  if (!process.env.PAGE) rmSync(made, { recursive: true });
});
