// The page's joined lists (lists.mjs): every place still has each of its sounds, whole and in order, once its own parts and the shared files are laid together as page/sound.js lays them, and nothing is over what one file may hold.
import assert from 'node:assert/strict';
import { mkdtempSync, readFileSync, readdirSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join } from 'node:path';
import { test } from 'node:test';
import { fileURLToPath } from 'node:url';
import { joined } from './lists.mjs';

const page = join(dirname(fileURLToPath(import.meta.url)), 'page'), read = (...f) => JSON.parse(readFileSync(join(...f), 'utf8'));
const laid = (parts, shares, shared) => {
  const whole = {};
  for (const p of parts) for (const [name, text] of Object.entries(p)) whole[name.split('+')[0]] = (whole[name.split('+')[0]] ?? '') + text;
  for (const [name, n] of Object.entries(shares)) whole[name] = shared(n)[name];
  return whole;
};

test('every place has all its sounds from the joined files', () => {
  const folder = mkdtempSync(join(tmpdir(), 'lists-'));
  joined(folder);
  const sounds = read(folder, 'sounds.json'), keys = Object.keys(sounds);
  assert.ok(keys.length >= 11);
  for (const key of keys) {
    const was = read(page, `sound-${key}.json`), now = sounds[key], parts = (dir, n) => Array.from({ length: n }, (_, i) => read(dir, `sound-${key}-${i}.json`));
    assert.deepEqual(laid(parts(folder, now.parts), now.shared, (n) => read(folder, `shared-${n}.json`)), laid(parts(page, was.parts), {}), key);
  }
  for (const f of readdirSync(folder)) assert.ok(readFileSync(join(folder, f)).length < 960000, f);
  rmSync(folder, { recursive: true });
});
