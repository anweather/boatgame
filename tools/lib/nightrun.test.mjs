// A night settled on made-up results (#1551): the Editor and the build given to each stage, three answers, every red check run once more alone at the end, flakes kept and an issue asked for at three in 14 days, a known red counted once, and another branch's red run on develop.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { spawnSync } from 'node:child_process';
import { existsSync, mkdtempSync, readFileSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { editorKeeper, flakesDue, lockKeeper, openFlakeIssues, readFlakes, runStages } from './nightrun.mjs';
import { checksOf, countsOf, failures, lockSaid } from './nightly.mjs';
import { madeUpNight } from './madeupnight.mjs';

const here = path.dirname(fileURLToPath(import.meta.url));
const fixture = path.join(here, 'fixtures', 'nightly', 'made-up.json');
const guard = (name, pass, value) => ({ name, pass, value, max: 1 });
const guards = (code, ...results) => ({ code, files: { 'guards/guards.json': { results } } });
const failedTest = (name) => ({ code: 1, text: `  Failed ${name} [1 s]\nFailed!  - Failed: 1` });

async function night(made, use) {
  const out = mkdtempSync(path.join(tmpdir(), 'made-up-night-'));
  try {
    await use(await madeUpNight({ night: '2026-12-23', commit: 'abcdef1234567890', minutes: 190, guards: ['body', 'walk'], ...made }, out), out);
  } finally { rmSync(out, { recursive: true, force: true }); }
}
const names = (rows) => rows.map((r) => r.name);
const all = guards(0, guard('body', true, 0), guard('walk', true, 0));
const walkRed = guards(1, guard('body', true, 0), guard('walk', false, 2));
const walkAgain = guards(1, guard('walk', false, 3));

test('the dry run prints one summary line with all three answers and says what it would keep and open', () => {
  const out = mkdtempSync(path.join(tmpdir(), 'nightly-dry-run-'));
  try {
    const r = spawnSync(process.execPath, [path.join(here, '..', 'make', 'nightly.mjs'), '--dry-run', '--out', out], { encoding: 'utf8', timeout: 60000 });
    assert.equal(r.status, 0, r.stderr);
    assert.match(r.stdout, /^- 2026-12-23 at abcdef1, 190 min: 12 passed, 1 failed \(guard tied\), 3 did not run \(2 guards \(dock, errors\): cut short at its deadline of 120 min, before it ended; net hands: .*at least 160 s.*, 3 nights running\), 2 failed at random, passed when run again \(core long, guard hands\), 1 known already, not counted again \(guard walk, red since 2026-12-19\);/);
    assert.match(r.stdout, /^flakes\.txt: 2026-12-23 \| guard hands \| abcdef1234 \| first 0\.12 m \| again 0\.05 m$/m);
    assert.match(r.stdout, /^an issue it would open: The check "guard hands" fails at random: mend it or delete it by 2027-01-06$/m);
    const page = readFileSync(path.join(out, 'index.html'), 'utf8');
    for (const answer of ['PASSED', 'FAILED', 'DID NOT RUN', 'FAILED, then passed', 'FAILED, known']) assert.ok(page.includes(`<td>${answer}</td>`), answer);
  } finally { rmSync(out, { recursive: true, force: true }); }
});

test('a night where all passes: nothing runs again, nothing failed or was left out', () => night({ first: { guards: all } }, ({ line, ran }) => {
  assert.match(line, /: \d+ passed, 0 failed, 0 did not run; guards 2\/2; /);
  assert.ok(ran.every((r) => r.phase === 'first'));
}));

test('the quick run twice has the Editor open, and it is closed before two players and the frame rate', () => night({ first: { guards: all } }, ({ done }) => {
  const at = (what) => done.indexOf(what);
  assert.ok(at('open') < at('first repeat') && at('first repeat') < at('close'));
  assert.ok(at('close') < at('first net-plain') && at('close') < at('first bench'));
  assert.equal(done.filter((d) => d === 'open').length, 1);
}));

test('the red checks run again only after every other stage, and only they', () => night({ first: { guards: walkRed, core: failedTest('Sea.Swells') }, again: { guards: walkAgain } }, ({ ran, line }) => {
  const second = ran.filter((r) => r.phase === 'again');
  assert.deepEqual(second.map((r) => r.key), ['guards', 'core']);
  assert.equal(second[0].args.at(-1), 'walk');
  assert.equal(ran.findIndex((r) => r.phase === 'again'), ran.length - 2);
  assert.match(line, /1 failed \(guard walk\), 0 did not run, 1 failed at random, passed when run again \(core long\)/);
}));

test('red, then passed: a line in flakes.txt with its date, check and commit, no failure, and its pass kept for the bisect', () => night({ first: { guards: walkRed }, again: { guards: guards(0, guard('walk', true, 0.5)) } }, ({ settled, night: n }) => {
  assert.deepEqual(settled.flakes, ['2026-12-23 | guard walk | abcdef1234 | first 2 | again 0.5']);
  assert.deepEqual(failures(n), []);
  assert.equal(checksOf(n).find((c) => c.name === 'guard walk').pass, true);
  assert.equal(settled.state.known['guard walk'], undefined);
}));

test('red twice on develop: counted the first night, known the second, gone from the known once it passes', async () => {
  const red = { first: { guards: walkRed }, again: { guards: walkAgain } };
  let state;
  await night(red, (r) => {
    assert.match(r.line, /1 failed \(guard walk\)/);
    assert.match(failures(r.night)[0], /guard walk: 2 \(red again when run alone \(3\)\)/);
    state = r.state;
  });
  await night({ ...red, night: '2026-12-24', state }, (r) => {
    assert.match(r.line, /0 failed, .*1 known already, not counted again \(guard walk, red since 2026-12-23\)/);
    assert.deepEqual(failures(r.night), []);
    assert.equal(checksOf(r.night).some((c) => c.name === 'guard walk'), false);
    state = r.state;
  });
  await night({ night: '2026-12-25', first: { guards: all }, state }, (r) => { assert.deepEqual(r.state.known, {}); });
});

test('a new failing test inside a set already known red is counted, and one inside what is known is not', async () => {
  const known = { 'core long': { since: '2026-12-20', commit: 'aaaa', signs: ['Sea.Swells'] } };
  const both = { code: 1, text: '  Failed Sea.Swells [1 s]\n  Failed Fog.Lifts [1 s]' };
  await night({ first: { guards: all, core: both }, again: { core: both }, state: { known } }, (r) => {
    assert.match(r.line, /1 failed \(core long\)/);
    assert.match(failures(r.night)[0], /known since 2026-12-20, new: Fog\.Lifts/);
    assert.deepEqual(r.state.known['core long'].signs, ['Fog.Lifts', 'Sea.Swells']);
  });
  await night({ first: { guards: all, core: { code: 1, text: 'error CS1002: ; expected' } }, again: { core: { code: 1, text: 'error CS1002: ; expected' } }, state: { known } }, (r) => assert.match(r.line, /1 failed \(core long\)/));
  await night({ first: { guards: all, core: failedTest('Sea.Swells') }, again: { core: failedTest('Sea.Swells') }, state: { known } }, (r) => assert.match(r.line, /0 failed, .*1 known already/));
});

test('a red whose second run did not run stays red, says so, and is not taken for known', () => night({ first: { guards: all, core: failedTest('Sea.Swells') }, again: { core: { code: 1, text: '(stopped after 90 min)' } } }, (r) => {
  assert.match(failures(r.night)[0], /not run again: cut short at its deadline of 90 min/);
  assert.deepEqual(r.state.known, {});
}));

test('a failed build is red and what needs it did not run; an Editor that does not open leaves its stages not run', async () => {
  await night({ first: { build: { code: 1 }, guards: all }, again: { build: { code: 1 } } }, ({ night: n, line }) => {
    assert.match(line, /1 failed \(build\)/);
    assert.deepEqual(names(countsOf(n).notRun), ['tour twice', 'golden', 'net plain', 'net hands', 'net hands-everything-new', 'bench']);
  });
  await night({ editor: 1 }, ({ night: n, ran }) => {
    assert.deepEqual(countsOf(n).red, []);
    assert.ok(names(countsOf(n).notRun).includes('guards'));
    assert.deepEqual(ran.map((r) => r.key), ['corePlain', 'core', 'faults']);
  });
});

test("another branch's red runs on develop too: red there is known, green there is the branch's, and the clone goes back", async () => {
  const made = { branch: 'feature/T1-x', afterBatch: true, first: { guards: walkRed }, again: { guards: walkAgain } };
  await night({ ...made, develop: { guards: walkAgain } }, (r) => {
    assert.match(r.line, /0 failed, .*1 known already, not counted again \(guard walk\)/);
    assert.deepEqual(r.ran.filter((x) => x.phase === 'develop').map((x) => x.key), ['build', 'guards']);
    assert.equal(r.done.at(-1), 'back');
    assert.deepEqual(r.state.known, {});
  });
  await night({ ...made, develop: { guards: guards(0, guard('walk', true, 0)) } }, (r) => {
    assert.match(failures(r.night)[0], /passed on develop: it is feature\/T1-x's/);
  });
  await night({ ...made, noDevelop: 'could not fetch' }, (r) => {
    assert.match(failures(r.night)[0], /not settled on develop/);
    assert.equal(r.done.at(-1), 'back');
  });
});

test('develop itself is not run a third time: its second run was on its own tip', () => night({ first: { guards: walkRed }, again: { guards: walkAgain } }, (r) => {
  assert.equal(r.ran.some((x) => x.phase === 'develop'), false);
}));

test("nights a check has not run are counted, and start again once it runs", async () => {
  const refused = { code: 1, text: 'no build: node tools/make/build.mjs first' };
  let state;
  await night({ first: { guards: all, 'net-plain': refused } }, (r) => { state = r.state; assert.equal(state.unrun['net plain'], 1); });
  await night({ first: { guards: all, 'net-plain': refused }, state }, (r) => { state = r.state; assert.match(r.line, /net plain: no build.*, 2 nights running/); });
  await night({ first: { guards: all }, state }, (r) => assert.deepEqual(r.state.unrun, {}));
});

test('only the parts asked for are run and settled', () => night({ only: ['core'], state: { known: { 'guard walk': { since: '2026-12-01', commit: 'a', signs: [] } } } }, (r) => {
  assert.deepEqual(r.ran.map((x) => x.key), ['corePlain', 'core', 'faults']);
  assert.ok(r.state.known['guard walk']);
}));

test('no stage begins when the time for second runs is gone', async () => {
  const stages = [{ key: 'a', minutes: 5 }, { key: 'b', minutes: 50 }, { key: 'c', minutes: 5 }];
  let left = 30;
  const given = [];
  const done = await runStages(stages, { step: async (s) => { given.push(s.minutes); left -= 15; return { code: 0, text: '', minutes: 15 }; }, editor: editorKeeper({}), hasBuild: () => true, minutesLeft: () => left });
  assert.deepEqual(given, [5, 15]);
  assert.equal(done.c.notRun, 'no time left');
});

function underTheLock(done) {
  let held = false;
  const under = [], outside = [];
  for (const d of done) {
    if (d === 'lock') held = true;
    else if (d === 'unlock') held = false;
    else if (/^(first|again|develop) /.test(d)) (held ? under : outside).push(d.split(' ')[1]);
  }
  return { under, outside };
}
const noUnity = ['corePlain', 'core', 'faults', 'golden'];

test('no stage without Unity runs under the graphics lock, and every stage with it does; the Editor is closed before it is let go', () => night({ first: { guards: all } }, ({ done, html, night: n }) => {
  const { under, outside } = underTheLock(done);
  assert.deepEqual(outside.toSorted(), noUnity.toSorted());
  assert.ok(under.length > 5 && under.every((k) => !noUnity.includes(k)), under.join());
  assert.equal(done.filter((d) => d === 'lock').length, 1);
  assert.ok(done.indexOf('unlock') > done.indexOf('first bench') && done.indexOf('unlock') < done.indexOf('first corePlain'));
  assert.ok(done.indexOf('close') < done.indexOf('unlock'));
  assert.match(html, /The graphics lock: held \d\d:\d\d to \d\d:\d\d \(0 min\)\./);
  assert.equal(n.lock.length, 1);
}));

test('an Editor still open when the lock is let go is closed first', () => night({ only: ['editor', 'core'] }, ({ done }) => {
  assert.deepEqual(done.slice(0, 5), ['lock', 'open', 'first editor', 'close', 'unlock']);
}));

test('a red with no Unity in it runs again without the lock; a red guard takes it again', async () => {
  await night({ first: { guards: all, core: failedTest('Sea.Swells') } }, ({ done }) => assert.equal(done.filter((d) => d === 'lock').length, 1));
  await night({ first: { guards: walkRed, core: failedTest('Sea.Swells') }, again: { guards: walkAgain } }, ({ done }) => {
    assert.equal(done.filter((d) => d === 'lock').length, 2);
    const { under, outside } = underTheLock(done.slice(done.lastIndexOf('lock')));
    assert.deepEqual([under, outside], [['guards'], ['core']]);
  });
});

test('a second run that cannot have the lock did not run, and what needs none still does', () => night({ first: { guards: walkRed, core: failedTest('Sea.Swells') }, lock: { first: 'held' } }, ({ done, ran, night: n, line }) => {
  assert.ok(ran.every((r) => noUnity.includes(r.key)), ran.map((r) => r.key).join());
  assert.ok(!done.includes('open'));
  assert.equal(n.steps.build.notRun, 'waited for the graphics lock past its deadline');
  assert.match(line, /did not run/);
}));

test("after a batch the nightly takes no lock itself: each tool takes its own", () => night({ afterBatch: true, first: { guards: all } }, ({ done, html }) => {
  assert.ok(!done.includes('lock') && !done.includes('unlock'));
  assert.match(html, /taken by each tool for itself/);
}));

test('the waits for the lock together never pass their hour, and a wait never passes the time the second runs have left', async () => {
  let clock = 0, get = false;
  const asked = [];
  const lock = lockKeeper({ now: () => clock, release: () => {}, waitMinutes: 60, take: async (most) => { asked.push(most); if (get) return {}; clock += most * 60000; return null; } });
  assert.match(await lock.want(25), /graphics lock/);
  assert.match(await lock.want(), /graphics lock/);
  assert.match(await lock.want(), /graphics lock/);
  assert.deepEqual(asked, [25, 35, 0]);
  get = true;
  assert.equal(await lock.want(), null);
  assert.equal(await lock.want(), null);
  assert.equal(asked.length, 4);
  clock += 150 * 60000;
  assert.equal(lock.spans[0].to, null);
  lock.free();
  lock.free();
  assert.deepEqual(lock.spans, [{ from: 60 * 60000, to: 210 * 60000 }]);
  assert.match(lockSaid(lock.spans), /\(150 min\)/);
});

const flake = (date, check = 'guard hands') => `${date} | ${check} | abcdef1234 | first 1 | again 0`;

test('three lines in 14 days ask for an issue with a date; two, or three spread wider, do not', () => {
  const due = (...lines) => flakesDue(readFlakes(lines.join('\n')), { today: '2026-12-23' });
  assert.deepEqual(due(flake('2026-12-10'), flake('2026-12-15'), flake('2026-12-23')).map((d) => [d.check, d.by]), [['guard hands', '2027-01-06']]);
  assert.deepEqual(due(flake('2026-12-15'), flake('2026-12-23')), []);
  assert.deepEqual(due(flake('2026-12-09'), flake('2026-12-15'), flake('2026-12-23')), []);
  assert.deepEqual(due(flake('2026-12-15'), flake('2026-12-16', 'golden'), flake('2026-12-23')), []);
});

test('an issue is asked for once, again only after three new lines, and one GitHub refused is asked for the next night', async () => {
  const flakes = readFlakes([flake('2026-12-15'), flake('2026-12-16'), flake('2026-12-23')].join('\n'));
  const refused = await openFlakeIssues({ flakes, state: {}, today: '2026-12-23', post: async () => { throw new Error('HTTP 403'); } });
  assert.match(refused.said[0], /could NOT be opened \(HTTP 403\)/);
  let asked = 0;
  const post = async (issue) => { asked++; assert.match(issue.body, /By 2027-01-07/); return 1600; };
  const opened = await openFlakeIssues({ flakes, state: refused.state, today: '2026-12-24', post });
  assert.match(opened.said[0], /issue #1600, due 2027-01-07/);
  const next = await openFlakeIssues({ flakes, state: opened.state, today: '2026-12-25', post });
  assert.deepEqual([asked, next.said], [1, []]);
});

test('the made-up night is where the dry run looks for it', () => assert.ok(existsSync(fixture)));
