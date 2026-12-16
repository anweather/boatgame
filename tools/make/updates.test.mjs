// The game's updates in small steps (T87): a stand-in game packed at three versions and a nightly into a local feed, installed, updated, held, let go, put back, on each channel, and with no network, its save untouched; Windows only (vpk and the launcher are built into .cache the first time).
import { test, before, after } from 'node:test';
import assert from 'node:assert/strict';
import { createHash, randomBytes } from 'node:crypto';
import { execFileSync } from 'node:child_process';
import { createServer } from 'node:net';
import { existsSync, mkdirSync, readdirSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import * as u from '../lib/updates.mjs';

const windows = process.platform === 'win32';
const work = path.join(os.tmpdir(), `boat-t87-test-${process.pid}-${randomBytes(3).toString('hex')}`);
const feed = path.join(work, 'feed');
const installers = path.join(work, 'installers');
const saves = path.join(work, 'saves');
const nightly = '0.0.14-nightly.20261126.300';
let runs = 0;

function savesHash() {
  const h = createHash('sha256');
  for (const f of readdirSync(saves).sort()) h.update(f).update(readFileSync(path.join(saves, f)));
  return h.digest('hex');
}

let savedAtStart;

before(() => {
  if (!windows) return;
  mkdirSync(saves, { recursive: true });
  writeFileSync(path.join(saves, 'save.json'), randomBytes(4096));
  writeFileSync(path.join(saves, 'settings.txt'), 'detail 1\nvolume 0.8\n');
  savedAtStart = savesHash();
  const app = path.join(work, 'app');
  for (const [version, channel, gameVersion] of [['0.0.12', 'stable'], ['0.0.13', 'stable'], [nightly, 'nightly', '0.0.13']]) {
    u.makeStandIn(app, version, { scale: 0.02, gameVersion });
    u.pack({ dir: app, version, channel, out: feed, installers });
  }
});

after(() => { if (windows) rmSync(work, { recursive: true, force: true }); });

function install(version, channel = 'stable') {
  return u.installFrom(installers, feed, channel, version, path.join(work, `install-${++runs}`));
}

async function start(inst, args = [], { leaveRunning = false } = {}) {
  const run = await u.launchAndWait(inst, [...args, '-save-folder', saves], path.join(inst, 'game.log'), { leaveRunning });
  if (!leaveRunning) assert.equal(run.code, 0, run.out);
  return run;
}

const opts = { skip: !windows && 'the launcher and vpk are Windows builds' };

test('the delta is small against the full package', opts, () => {
  const assets = u.feedOf(feed, 'stable').Assets;
  const full = assets.find((a) => a.Version === '0.0.13' && a.Type === 'Full');
  const delta = assets.find((a) => a.Version === '0.0.13' && a.Type === 'Delta');
  assert.ok(delta, 'a delta of 0.0.13 against 0.0.12');
  assert.ok(delta.Size < full.Size / 10, `delta ${delta.Size} against full ${full.Size}`);
});

test('a copy on 0.0.12 takes the delta at start and runs 0.0.13, keeping 0.0.12 to go back to', opts, async () => {
  const inst = install('0.0.12');
  const run = await start(inst, ['--feed', feed]);
  assert.equal(run.version, '0.0.13');
  assert.match(run.log, /found 0\.0\.13 on stable: 1 small steps/);
  assert.match(run.log, /kept 0\.0\.12/);
  assert.ok(readdirSync(path.join(inst, 'kept')).includes('Boat-0.0.12-stable-full.nupkg'));
  assert.equal(savesHash(), savedAtStart);
});

test('held: a newer version in the feed is not taken; let go: it is', opts, async () => {
  const inst = install('0.0.12');
  u.setChoices(inst, { stayOn: '0.0.12' });
  const held = await start(inst, ['--feed', feed]);
  assert.equal(held.version, '0.0.12');
  assert.match(held.said, /staying on this version/);
  assert.doesNotMatch(held.log, /found/);
  const again = await start(inst, ['--feed', feed]);
  assert.equal(again.version, '0.0.12');
  const free = await start(inst, ['--feed', feed, '--let-go']);
  assert.equal(free.version, '0.0.13');
  assert.equal(u.choices(inst).stayOn, 'no');
  assert.equal(savesHash(), savedAtStart);
});

test('held from the command line: --stay holds the version it is on', opts, async () => {
  const inst = install('0.0.12');
  const held = await start(inst, ['--feed', feed, '--stay']);
  assert.equal(held.version, '0.0.12');
  assert.equal(u.choices(inst).stayOn, '0.0.12');
});

test('put back: the version before starts from disk, with no network, and the newer is not fetched again', opts, async () => {
  const inst = install('0.0.12');
  assert.equal((await start(inst, ['--feed', feed])).version, '0.0.13');
  const nowhere = path.join(work, 'no-feed-here');
  const back = await start(inst, ['--feed', nowhere, '--back']);
  assert.equal(back.version, '0.0.12');
  assert.match(back.log, /go back from 0\.0\.13 to 0\.0\.12 \(kept on disk\)/);
  assert.equal(u.choices(inst).stayOn, '0.0.12');
  assert.equal(u.choices(inst).goBack, 'no');
  const later = await start(inst, ['--feed', feed]);
  assert.equal(later.version, '0.0.12');
  assert.equal(later.log.split('\n').filter((l) => /found 0\.0\.13/.test(l)).length, 1, 'fetched once, before going back');
  const free = await start(inst, ['--feed', feed, '--let-go']);
  assert.equal(free.version, '0.0.13');
  assert.equal(savesHash(), savedAtStart);
});

test('going back by the file beside the game: "go back: yes"', opts, async () => {
  const inst = install('0.0.12');
  await start(inst, ['--feed', feed]);
  u.setChoices(inst, { goBack: 'yes' });
  const back = await start(inst, ['--feed', feed]);
  assert.equal(back.version, '0.0.12');
  assert.equal(u.choices(inst).stayOn, '0.0.12');
});

test('channels: stable never takes a nightly; nightly takes the nightly; back to stable takes the release', opts, async () => {
  const table = [];
  const inst = install('0.0.12');
  const stable = await start(inst, ['--feed', feed]);
  table.push(['stable', '0.0.12', stable.version]);
  assert.equal(stable.version, '0.0.13');
  const still = await start(inst, ['--feed', feed]);
  assert.equal(still.version, '0.0.13');
  const toNightly = await start(inst, ['--feed', feed, '--channel', 'nightly']);
  table.push(['nightly', '0.0.13', toNightly.version]);
  assert.match(toNightly.log, new RegExp(`found ${nightly.replace(/\./g, '\\.')} on nightly`));
  assert.equal(toNightly.version, '0.0.13', 'the nightly stand-in is game 0.0.13 built that night');
  assert.match(readFileSync(path.join(inst, 'current', 'sq.version'), 'utf8'), new RegExp(nightly.replace(/\./g, '\\.')));
  const toStable = await start(inst, ['--feed', feed, '--channel', 'stable']);
  table.push(['stable again', nightly, toStable.version]);
  assert.match(toStable.log, /found 0\.0\.13 on stable: a full package/);
  assert.match(readFileSync(path.join(inst, 'current', 'sq.version'), 'utf8'), /<version>0\.0\.13<\/version>/);
  console.log(table.map((r) => r.join(' | ')).join('\n'));
  assert.equal(savesHash(), savedAtStart);
});

const CheckMs = 2000;
const Slack = 500;
const HangGuardMs = 20000;

function thisStart(log) {
  const lines = log.split('\n').map((l) => /\+(\d+) ms (.*)$/.exec(l)).filter(Boolean).map((m) => ({ ms: Number(m[1]), said: m[2] }));
  const from = lines.findLastIndex((l) => l.said.startsWith('start '));
  return lines.slice(from);
}

function waitedForTheFeed(run, why) {
  const lines = thisStart(run.log);
  const asked = lines.find((l) => l.said.startsWith('asking the feed')), started = lines.find((l) => l.said.startsWith('starting the game'));
  assert.ok(asked && started, run.log);
  assert.ok(lines.some((l) => why.test(l.said)), `${why} in:\n${run.log}`);
  const waited = started.ms - asked.ms;
  assert.ok(waited <= CheckMs + Slack, `the launcher waited ${waited} ms by its own clock for the feed, more than ${CheckMs} + ${Slack}:\n${run.log}`);
  console.log(`${why}: the launcher waited ${waited} ms for the feed by its own clock, ${asked.ms - lines[0].ms} ms from its start line to asking, ${run.ms} ms from the spawn`);
  assert.ok(run.ms < HangGuardMs, `${run.ms} ms from the spawn: the launcher hung`);
}

test('with no network the game starts as it is, the launcher waiting no more than its 2 s for the feed', opts, async () => {
  const silent = createServer((socket) => { socket.on('error', () => {}); });
  await new Promise((r) => silent.listen(0, '127.0.0.1', r));
  const port = silent.address().port;
  try {
    const inst = install('0.0.12');
    const hangs = await start(inst, ['--feed', `http://127.0.0.1:${port}/`], { leaveRunning: true });
    assert.equal(hangs.version, '0.0.12');
    assert.match(hangs.said, /not checked/);
    waitedForTheFeed(hangs, /^no answer from the feed in 2 s/);
    const refused = await start(inst, ['--feed', 'http://127.0.0.1:9/'], { leaveRunning: true });
    assert.equal(refused.version, '0.0.12');
    assert.match(refused.said, /not checked/);
    waitedForTheFeed(refused, /^(check failed|no answer from the feed in 2 s)/);
  } finally {
    silent.close();
  }
});

test('an update too big to take at once is downloaded while the game runs, and taken at the next start', opts, async () => {
  const inst = install('0.0.12');
  const first = await start(inst, ['--feed', feed, '--now-at-most', '1000']);
  assert.equal(first.version, '0.0.12');
  assert.match(first.said, /Boat 0\.0\.13 is downloading and starts next time/);
  assert.match(first.log, /downloaded 0\.0\.13 while the game ran/);
  const next = await start(inst, ['--feed', path.join(work, 'no-feed-here')]);
  assert.equal(next.version, '0.0.13');
  assert.match(next.log, /taking 0\.0\.13, downloaded at an earlier start/);
  assert.equal(savesHash(), savedAtStart);
});

test('release.mjs --dry-run packs into a local feed, a delta against the version before, and a copy updates from the feed it names', opts, async () => {
  const own = path.join(work, 'release-feed');
  const app = path.join(work, 'release-app');
  const release = path.join(u.root, 'tools', 'make', 'release.mjs');
  for (const version of ['0.0.30', '0.0.31']) {
    u.makeStandIn(app, version, { scale: 0.02 });
    rmSync(path.join(app, u.launcherExe));
    const said = execFileSync('node', [release, 'alpha', '--dry-run', '--feed', own, '--build', app, '--version', version], { encoding: 'utf8' });
    assert.match(said, new RegExp(`dry run: ${version.replace(/\./g, '\\.')} on stable`));
    assert.match(said, /nothing published/);
    assert.ok(!existsSync(path.join(app, u.launcherExe)), 'the build folder is copied, never changed');
  }
  assert.ok(u.feedOf(own, 'stable').Assets.find((a) => a.Version === '0.0.31' && a.Type === 'Delta'));
  const inst = u.installFrom(path.join(own, 'installers'), own, 'stable', '0.0.30', path.join(work, 'install-release'));
  assert.equal(readFileSync(path.join(inst, 'current', 'feed.txt'), 'utf8').trim(), own);
  const run = await start(inst);
  assert.equal(run.version, '0.0.31');
});
