// The valley isle's file's sync and check (I20): a file whose hash is not the manifest's is refused and nothing is copied; the copies in the game are those the sync took.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { existsSync, mkdirSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { check, folder, record, sha, take } from './valley-isle.mjs';

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..', '..');

function made() {
  const at = mkdtempSync(path.join(tmpdir(), 'valley-isle-test-'));
  const header = Buffer.from('{\n  "map": "valley-isle"\n}\n');
  const rows = Buffer.from([1, 0, 255, 255, 0, 9]);
  mkdirSync(path.join(at, 'made'));
  writeFileSync(path.join(at, 'made', 'island.json'), header);
  writeFileSync(path.join(at, 'made', 'island.bin'), rows);
  const manifest = { map: 'valley-isle', chemCore: '0.1.1', files: { 'island.json': { bytes: header.length, sha256: sha(header) }, 'island.bin': { bytes: rows.length, sha256: sha(rows) } } };
  return { at, manifest };
}

const source = { from: 'anweather/5e-compatible-game', tag: 'chem-core-0.1.1', commit: 'e6b869eb' };

test('a file whose hash is not the manifest\'s is refused, and nothing is copied', () => {
  const { at, manifest } = made();
  try {
    const wrong = structuredClone(manifest);
    wrong.files['island.bin'].sha256 = '0'.repeat(64);
    const into = path.join(at, 'game');
    const refused = take(wrong, path.join(at, 'made'), source, into);
    assert.equal(refused.length, 1);
    assert.match(refused[0], /island\.bin's SHA-256 is [0-9a-f]{64}, the manifest says 0{64}/);
    assert.equal(existsSync(path.join(into, folder)), false);
  } finally {
    rmSync(at, { recursive: true, force: true });
  }
});

test('a file of another length is refused too', () => {
  const { at, manifest } = made();
  try {
    writeFileSync(path.join(at, 'made', 'island.json'), '{}\n');
    const refused = take(manifest, path.join(at, 'made'), source, path.join(at, 'game'));
    assert.ok(refused.some((p) => /island\.json is 3 bytes/.test(p)));
  } finally {
    rmSync(at, { recursive: true, force: true });
  }
});

test('a file the manifest names is copied with its record, and a copy changed after is found', () => {
  const { at, manifest } = made();
  try {
    const into = path.join(at, 'game');
    assert.deepEqual(take(manifest, path.join(at, 'made'), source, into), []);
    assert.deepEqual(check(into), []);
    const rec = JSON.parse(readFileSync(path.join(into, record), 'utf8'));
    assert.equal(rec.tag, 'chem-core-0.1.1');
    assert.deepEqual(rec.files, manifest.files);
    writeFileSync(path.join(into, folder, 'island.bin'), Buffer.from([1, 0, 255, 255, 0, 8]));
    assert.match(check(into)[0], /island\.bin's SHA-256 .* not as synced from chem-core-0\.1\.1/);
  } finally {
    rmSync(at, { recursive: true, force: true });
  }
});

test('the game\'s copy of the valley isle\'s file is the one its record names', () => {
  assert.deepEqual(check(root), []);
});
