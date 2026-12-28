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
    assert.match(r.stdout, /lash.*at least 230 s/);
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

for (const [mode, seconds, needs] of [['cityawaylate', '60', 150], ['citylate', '220', 260]]) {
  test(`a ${mode} run too short for its late joiner to lay the city and report fails at once and starts no game (#1423)`, () => {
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

test('every city door run starts its rounds at an hour of the city\'s own, the same on both machines, not the home\'s (#1291)', () => {
  for (const mode of ['citytwo', 'cityaway', 'cityawayjoiner']) {
    const r = spawnSync(process.execPath, [net, path.join(tmpdir(), 'net-args-unused'), '700', 'local', mode, '--args'], { encoding: 'utf8', timeout: 30000 });
    assert.equal(r.status, 0, r.stdout + r.stderr);
    const { hoster, joiner } = JSON.parse(r.stdout);
    const hourOf = (args) => {
      const i = args.indexOf('-city-hour');
      return i >= 0 ? Number(args[i + 1]) : NaN;
    };
    assert.ok(hoster.includes('-city-doors-two') && joiner.includes('-city-doors-two'), mode);
    assert.ok(hourOf(hoster) >= 0 && hourOf(hoster) < 24, `${mode}: the host is given the city's hour`);
    assert.equal(hourOf(joiner), hourOf(hoster), `${mode}: both machines find the same moment`);
    assert.ok(hourOf(hoster) > 18.75, `${mode}: the rounds begin after the 18:30 homecoming, when people's own comings and goings swing the doors the run pushes`);
    assert.equal(existsSync(path.join(tmpdir(), 'net-args-unused')), false, `${mode}: --args starts nothing`);
  }
});

test('the host and the joiner may be of two builds, and one that is not there starts nothing (#1791)', () => {
  const said = (...more) => spawnSync(process.execPath, [net, '--host-build', path.join(tmpdir(), 'no-such-build'), path.join(tmpdir(), 'net-args-unused'), '160', 'local', '--joiner-build', tmpdir(), 'hands', ...more], { encoding: 'utf8', timeout: 30000 });
  assert.deepEqual(JSON.parse(said('--args').stdout).hoster, ['-net-test-hands'], 'the folders are not taken for the run\'s own words');
  const none = said();
  assert.equal(none.status, 1);
  assert.match(none.stdout, /no build/);
  rmSync(path.join(tmpdir(), 'net-args-unused'), { recursive: true, force: true });
});
