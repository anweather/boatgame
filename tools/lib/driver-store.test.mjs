// The driver's kept shaders set aside and put back (tools/lib/driver-store.mjs), on made-up folders: the player's own is never deleted.
import assert from 'node:assert/strict';
import { existsSync, mkdirSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import { tmpdir } from 'node:os';
import path from 'node:path';
import { test } from 'node:test';
import { driverStore, driverStoreOf, restoreLeft } from './driver-store.mjs';

const made = (t, words = 'the player\'s') => {
  const dir = mkdtempSync(path.join(tmpdir(), 'driver-store-')), kept = driverStoreOf('a.b.c', dir);
  t.after(() => rmSync(dir, { recursive: true, force: true }));
  mkdirSync(kept, { recursive: true });
  writeFileSync(path.join(kept, 'x'), words);
  return kept;
};
const lies = (kept) => readFileSync(path.join(kept, 'x'), 'utf8');
const run = (kept, words) => { mkdirSync(kept, { recursive: true }); writeFileSync(path.join(kept, 'x'), words); };
const quiet = { atEnd: () => {}, say: () => {} };

test('three fresh runs each start with none, and the player\'s own comes back', (t) => {
  const kept = made(t), store = driverStore(kept, quiet);
  for (const r of ['one', 'two', 'three']) {
    assert.equal(store.empty(), true);
    assert.equal(existsSync(kept), false);
    run(kept, r);
  }
  assert.equal(store.restore(), true);
  assert.equal(lies(kept), 'the player\'s');
  assert.equal(existsSync(`${kept}.aside`), false);
  assert.equal(store.restore(), false);
});

test('with an older one aside nothing is begun, and it is put back by hand beside what was made since', (t) => {
  const kept = made(t);
  driverStore(kept, quiet).empty();
  run(kept, 'made since');
  assert.throws(() => driverStore(kept, quiet).empty(), /still aside/);
  assert.equal(lies(`${kept}.aside`), 'the player\'s');
  assert.match(restoreLeft(kept), /made since/);
  assert.equal(lies(kept), 'the player\'s');
  assert.equal(lies(`${kept}.made-since`), 'made since');
  assert.equal(restoreLeft(kept), 'none is aside');
});

const fell = 'throw new Error("fell")', toldToStop = 'process.on("SIGTERM", () => process.exit(130)); process.kill(process.pid, "SIGTERM"); setTimeout(() => {}, 5000)', windowsStopsWithoutAWord = process.platform === 'win32';

test('a tool that falls over or is told to stop puts it back', (t) => {
  for (const end of windowsStopsWithoutAWord ? [fell] : [fell, toldToStop]) {
    const kept = made(t), code = `import { driverStore } from ${JSON.stringify(new URL('./driver-store.mjs', import.meta.url).href)}; driverStore(${JSON.stringify(kept)}).empty(); ${end}`;
    assert.notEqual(spawnSync(process.execPath, ['--input-type=module', '-e', code]).status, 0);
    assert.equal(lies(kept), 'the player\'s');
  }
});

test('with none kept nothing is aside and nothing is made', (t) => {
  const kept = made(t);
  rmSync(kept, { recursive: true });
  assert.equal(driverStore(kept, quiet).empty(), false);
  assert.equal(existsSync(`${kept}.aside`), false);
});
