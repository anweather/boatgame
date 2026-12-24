import { test } from 'node:test';
import assert from 'node:assert/strict';
import { existsSync, mkdirSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import path from 'node:path';
import { backupOf, editorPath, editorPid, launchArgs, leftPlay, logFileOf, setAside, stamp, staleBackup } from './reopen.mjs';

function project() {
  const unity = mkdtempSync(path.join(tmpdir(), 'reopen-'));
  mkdirSync(path.join(unity, 'Temp'));
  return unity;
}

test('a scene backup is stale only when no Editor has the project open', () => {
  const unity = project();
  try {
    assert.equal(staleBackup(unity, false), null);
    mkdirSync(backupOf(unity));
    assert.equal(staleBackup(unity, true), null);
    assert.equal(staleBackup(unity, false), backupOf(unity));
  } finally { rmSync(unity, { recursive: true, force: true }); }
});

test('a stale backup is set aside whole, never deleted, and a second one beside the first', () => {
  const unity = project();
  const into = path.join(unity, 'aside');
  try {
    const when = new Date('2026-11-21T06:30:00.123Z');
    mkdirSync(backupOf(unity));
    writeFileSync(path.join(backupOf(unity), '0.backup'), 'scene');
    const first = setAside(backupOf(unity), into, when);
    assert.equal(path.basename(first), '__Backupscenes-20261121T063000Z');
    assert.equal(readFileSync(path.join(first, '0.backup'), 'utf8'), 'scene');
    assert.ok(!existsSync(backupOf(unity)));
    mkdirSync(backupOf(unity));
    const second = setAside(backupOf(unity), into, when);
    assert.equal(path.basename(second), '__Backupscenes-20261121T063000Z-2');
    assert.ok(existsSync(first));
  } finally { rmSync(unity, { recursive: true, force: true }); }
});

test('the stamp has no characters a folder name cannot hold', () => {
  assert.match(stamp(new Date('2026-01-02T03:04:05.999Z')), /^20260102T030405Z$/);
});

test('the Editor of the project version on each machine', () => {
  assert.equal(editorPath('6000.3.27f1', 'darwin'), '/Applications/Unity/Hub/Editor/6000.3.27f1/Unity.app/Contents/MacOS/Unity');
  assert.equal(editorPath('6000.3.27f1', 'win32'), 'C:\\Program Files\\Unity\\Hub\\Editor\\6000.3.27f1\\Editor\\Unity.exe');
});

test('the log file of a running Editor is kept for the next', () => {
  assert.equal(logFileOf('/A/Unity -projectPath /p/unity -logFile /Users/x/boatgame-logs/editor.log'), '/Users/x/boatgame-logs/editor.log');
  assert.equal(logFileOf('Unity.exe -logFile "C:\\a b\\editor.log" -projectPath x'), 'C:\\a b\\editor.log');
  assert.equal(logFileOf('/A/Unity -projectPath /p/unity'), null);
  assert.deepEqual(launchArgs('/p/unity', null), ['-projectPath', '/p/unity']);
  assert.deepEqual(launchArgs('/p/unity', '/l.log'), ['-projectPath', '/p/unity', '-logFile', '/l.log']);
  assert.deepEqual(launchArgs('/p/unity', null, ['-people']), ['-projectPath', '/p/unity', '-people']);
});

test('the pid of this project\'s Editor from unity status, not another clone\'s', () => {
  const status = JSON.stringify({ data: { instances: [
    { project: '/Users/x/boatgame-2/unity', pid: 11 },
    { project: '/Users/x/boatgame/unity', pid: 22 },
  ] } });
  assert.equal(editorPid(status, '/Users/x/boatgame/unity'), 22);
  assert.equal(editorPid(status, '/Users/x/other/unity'), null);
  assert.equal(editorPid('not json', '/Users/x/boatgame/unity'), null);
});

test('an Editor is closed only out of Play mode, and one too busy to answer is asked again, not taken for stopped', async () => {
  const run = async (answers, tries) => {
    const said = [...answers];
    let stops = 0, rests = 0;
    const left = await leftPlay({ playing: async () => said.shift(), stop: async () => { stops++; }, rest: async () => { rests++; }, tries });
    return { left, stops, rests };
  };
  assert.deepEqual(await run([false]), { left: true, stops: 0, rests: 0 });
  assert.deepEqual(await run([undefined, undefined, true, true, false]), { left: true, stops: 2, rests: 4 });
  assert.deepEqual(await run([undefined, undefined, undefined], 3), { left: false, stops: 0, rests: 3 }, 'one that never answers is given up on, and quit by its pid');
});
