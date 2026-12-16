// Whether a builder's clone has moved (tools/work/watch.mjs), on a throwaway clone with set times: stalled only when nothing moved for over an hour and neither Unity nor the game runs.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { execFileSync } from 'node:child_process';
import { mkdirSync, mkdtempSync, rmSync, utimesSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import path from 'node:path';
import { ageOf, look, newestPicture, parsePs, parseTasklist, render, stalled } from './watch.mjs';

const now = Date.parse('2026-12-16T18:00:00Z');
const hours = (h) => new Date(now - h * 3600 * 1000);

function clone(commitHoursAgo) {
  const dir = mkdtempSync(path.join(tmpdir(), 'boat-watch-'));
  const git = (...args) => execFileSync('git', args, { cwd: dir, encoding: 'utf8', stdio: ['ignore', 'pipe', 'pipe'], env: { ...process.env, GIT_COMMITTER_DATE: hours(commitHoursAgo).toISOString(), GIT_AUTHOR_DATE: hours(commitHoursAgo).toISOString() } });
  git('init', '--quiet', '--initial-branch=feature/T9-watch');
  git('config', 'user.name', 'Watch Test');
  git('config', 'user.email', 'watch-test@example.invalid');
  git('config', 'commit.gpgsign', 'false');
  git('config', 'core.hooksPath', path.join(dir, '.no-hooks'));
  writeFileSync(path.join(dir, 'a.txt'), 'a\n');
  utimesSync(path.join(dir, 'a.txt'), hours(commitHoursAgo), hours(commitHoursAgo));
  git('add', 'a.txt');
  git('commit', '--quiet', '-m', 'the boat sails');
  return { dir, done: () => rmSync(dir, { recursive: true, force: true }) };
}

const picture = (dir, rel, hoursAgo) => {
  const file = path.join(dir, 'unity', 'Builds', 'pictures', rel);
  mkdirSync(path.dirname(file), { recursive: true });
  writeFileSync(file, 'png');
  utimesSync(file, hours(hoursAgo), hours(hoursAgo));
  return file;
};

test('an old commit, no picture, nothing uncommitted and nothing running is stalled', () => {
  const c = clone(3);
  try {
    const seen = look(c.dir, { now, processes: [] });
    assert.equal(seen.branch, 'feature/T9-watch');
    assert.equal(seen.commit.split(' ').slice(1).join(' '), 'the boat sails');
    assert.equal(ageOf(seen.commitAge), '3 h 0 min');
    assert.deepEqual(seen.dirty, []);
    assert.equal(seen.picture, null);
    assert.equal(stalled(seen), true);
    const lines = render(seen);
    assert.ok(lines.length <= 6);
    assert.match(lines.at(-1), /STALLED: nothing moved for 3 h 0 min/);
  } finally { c.done(); }
});

test('Unity running, a new picture or a fresh uncommitted file each count as moving', () => {
  const c = clone(3);
  try {
    assert.equal(stalled(look(c.dir, { now, processes: [{ name: 'Unity.exe', pid: 4, mb: 9000 }] })), false);
    picture(c.dir, 'sky/dusk.png', 0.25);
    const seen = look(c.dir, { now, processes: [] });
    assert.equal(seen.picture.file, 'unity/Builds/pictures/sky/dusk.png');
    assert.equal(stalled(seen), false);
    rmSync(path.join(c.dir, 'unity'), { recursive: true, force: true });
    writeFileSync(path.join(c.dir, 'a.txt'), 'changed\n');
    utimesSync(path.join(c.dir, 'a.txt'), hours(0.5), hours(0.5));
    const dirty = look(c.dir, { now, processes: [] });
    assert.deepEqual(dirty.dirty, [' M a.txt']);
    assert.equal(ageOf(dirty.dirtyAge), '30 min');
    assert.equal(stalled(dirty), false);
  } finally { c.done(); }
});

test('the newest picture is looked for in the pictures folder and one folder down, never deeper', () => {
  const c = clone(3);
  try {
    picture(c.dir, 'old.png', 5);
    picture(c.dir, 'set/a.png', 2);
    const deep = picture(c.dir, 'set/deeper/b.png', 0.1);
    utimesSync(path.dirname(deep), hours(2), hours(2));
    utimesSync(path.join(c.dir, 'unity', 'Builds', 'pictures', 'set'), hours(2), hours(2));
    const found = newestPicture(c.dir);
    assert.notEqual(found.file, deep);
    assert.ok(Math.abs(found.mtimeMs - hours(2).getTime()) < 2000);
  } finally { c.done(); }
});

test("Windows' tasklist and ps elsewhere are read for Unity and the game with their memory", () => {
  const tasklist = '"explorer.exe","1200","Console","1","150,000 K"\r\n"Unity.exe","4242","Console","1","8,388,608 K"\r\n"Boat.exe","77","Console","1","1,048,576 K"\r\n"UnityHub.exe","5","Console","1","10 K"\r\n';
  assert.deepEqual(parseTasklist(tasklist), [{ name: 'Unity.exe', pid: 4242, mb: 8192 }, { name: 'Boat.exe', pid: 77, mb: 1024 }]);
  const ps = '  101  2097152 /Applications/Unity/Hub/Editor/6000.0/Unity.app/Contents/MacOS/Unity\n  102     2048 /usr/bin/ssh\n';
  assert.deepEqual(parsePs(ps), [{ name: 'Unity', pid: 101, mb: 2048 }]);
  assert.deepEqual(parseTasklist(''), []);
});

test('ages read plainly', () => {
  assert.equal(ageOf(null), 'never');
  assert.equal(ageOf(20 * 1000), 'under a minute');
  assert.equal(ageOf(59 * 60000), '59 min');
  assert.equal(ageOf(3 * 86400000), '3 days');
});
