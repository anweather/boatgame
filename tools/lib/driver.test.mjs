// The Editor's one driver (T37, driver.mjs): a stopped tool's process found by its pid and ended with what it started, its own or a dead one's file never ending anything, an old file left alone, and a build's stray run file and its empty folder removed.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { spawn } from 'node:child_process';
import { existsSync, mkdirSync, mkdtempSync, readFileSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import path from 'node:path';
import { alive, claim, clearRunInfo, isNode, stale } from './driver.mjs';

test('a live node left driving is ended, by its pid, and the file is taken', async () => {
  const dir = mkdtempSync(path.join(tmpdir(), 'driver-'));
  const file = path.join(dir, 'Temp', 'boat-driver.json');
  const left = spawn(process.execPath, ['-e', 'setInterval(() => {}, 1000)'], { stdio: 'ignore' });
  await new Promise((r) => setTimeout(r, 300));
  assert.ok(isNode(left.pid), 'the left tool is a node process');
  mkdirSync(path.dirname(file), { recursive: true });
  writeFileSync(file, JSON.stringify({ tool: 'build.mjs', pid: left.pid, started: Date.now() }));
  const said = [];
  const release = claim('compile.mjs', { file, say: (l) => said.push(l) });
  for (let i = 0; i < 50 && alive(left.pid); i++) await new Promise((r) => setTimeout(r, 100));
  assert.equal(alive(left.pid), false, 'ended');
  assert.match(said[0], /ending build\.mjs/);
  assert.equal(JSON.parse(readFileSync(file, 'utf8')).pid, process.pid);
  release();
  assert.equal(existsSync(file), false);
});

test('nothing is ended for its own, a dead, a foreign or an old file', () => {
  const now = Date.now();
  assert.equal(stale({ pid: 7, started: now }, { me: 7, now, isAlive: () => true, isOurs: () => true }), false);
  assert.equal(stale({ pid: 8, started: now }, { me: 7, now, isAlive: () => false, isOurs: () => true }), false);
  assert.equal(stale({ pid: 8, started: now }, { me: 7, now, isAlive: () => true, isOurs: () => false }), false);
  assert.equal(stale({ pid: 8, started: now - 13 * 3600e3 }, { me: 7, now, isAlive: () => true, isOurs: () => true }), false);
  assert.equal(stale({ pid: 8, started: now }, { me: 7, now, isAlive: () => true, isOurs: () => true }), true);
  assert.equal(stale(null), false);
});

test('a stray run file is removed, and its folder when it is left empty', () => {
  const dir = mkdtempSync(path.join(tmpdir(), 'driver-'));
  const resources = path.join(dir, 'Assets', 'Resources');
  mkdirSync(resources, { recursive: true });
  const file = path.join(resources, 'PerformanceTestRunInfo.json');
  writeFileSync(file, '{}');
  writeFileSync(`${file}.meta`, 'x');
  writeFileSync(`${resources}.meta`, 'x');
  assert.equal(clearRunInfo(file), true);
  assert.equal(existsSync(resources), false);
  assert.equal(existsSync(`${resources}.meta`), false);
  assert.equal(clearRunInfo(file), false);
});
