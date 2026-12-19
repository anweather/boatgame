// The two-player run's own guards that need no build: a mode it does not know stops it before any game starts (#1371).
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { spawnSync } from 'node:child_process';
import { existsSync, mkdtempSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const net = path.join(path.dirname(fileURLToPath(import.meta.url)), 'net.mjs');

test('a mistyped mode fails at once, names the modes it knows and starts no game (#1371)', () => {
  const scratch = mkdtempSync(path.join(tmpdir(), 'net-mode-'));
  const out = path.join(scratch, 'out');
  try {
    const r = spawnSync(process.execPath, [net, out, '60', 'local', 'sandhand'], { encoding: 'utf8', timeout: 30000 });
    assert.equal(r.status, 1, r.stdout + r.stderr);
    assert.match(r.stdout, /no mode "sandhand"/);
    assert.match(r.stdout, /\bsandhands\b/);
    assert.equal(existsSync(out), false);
  } finally {
    rmSync(scratch, { recursive: true, force: true });
  }
});

test('a lash run too short to reach its load and the look after it fails at once and starts no game (#1421)', () => {
  const scratch = mkdtempSync(path.join(tmpdir(), 'net-lash-'));
  const out = path.join(scratch, 'out');
  try {
    const r = spawnSync(process.execPath, [net, out, '150', 'local', 'lash'], { encoding: 'utf8', timeout: 30000 });
    assert.equal(r.status, 1, r.stdout + r.stderr);
    assert.match(r.stdout, /lash.*at least 180 s/);
    assert.equal(existsSync(out), false);
  } finally {
    rmSync(scratch, { recursive: true, force: true });
  }
});

test('a hands run too short for the joiner to let go of its last hold fails at once and starts no game (#1420)', () => {
  const scratch = mkdtempSync(path.join(tmpdir(), 'net-hands-'));
  const out = path.join(scratch, 'out');
  try {
    const r = spawnSync(process.execPath, [net, out, '120', 'local', 'hands'], { encoding: 'utf8', timeout: 30000 });
    assert.equal(r.status, 1, r.stdout + r.stderr);
    assert.match(r.stdout, /hands.*at least 160 s/);
    assert.equal(existsSync(out), false);
  } finally {
    rmSync(scratch, { recursive: true, force: true });
  }
});

for (const [mode, seconds, needs] of [['linelate', '80', 90], ['citylate', '220', 260]]) {
  test(`a ${mode} run too short for its late joiner to join and report fails at once and starts no game (#1423)`, () => {
    const scratch = mkdtempSync(path.join(tmpdir(), 'net-late-'));
    const out = path.join(scratch, 'out');
    try {
      const r = spawnSync(process.execPath, [net, out, seconds, 'local', mode], { encoding: 'utf8', timeout: 30000 });
      assert.equal(r.status, 1, r.stdout + r.stderr);
      assert.match(r.stdout, new RegExp(`${mode}.*at least ${needs} s`));
      assert.equal(existsSync(out), false);
    } finally {
      rmSync(scratch, { recursive: true, force: true });
    }
  });
}
