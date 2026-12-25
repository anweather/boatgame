import { test } from 'node:test';
import assert from 'node:assert/strict';
import { mkdtempSync, mkdirSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import path from 'node:path';
import { nightOf, gitChanges, benchRows, benchDrops, lineDrops, goldenHeadline, report, summaryLine, nightData, failures, didNotRun, checksOf, bisectPlan, bisectHtml, listedGuards, editorsOf, lineFault, desktopHolder } from './nightly.mjs';
import { waitedForLock } from './nightstages.mjs';
import { cmdFile } from '../make/nightly-install.mjs';

test("a night's name is its date, with the time when that date has a report already", () => {
  const d = new Date(2026, 10, 23, 3, 0);
  assert.equal(nightOf(d), '2026-11-23');
  assert.equal(nightOf(d, () => true), '2026-11-23-0300');
});

test('only commits outside docs/ count as changes', () => {
  assert.deepEqual(gitChanges(''), []);
  assert.equal(gitChanges('abc fix\ndef more\n').length, 2);
});

test('the frame rate: a drop over 7% against last night is named', () => {
  const now = benchRows('# card\nview,fps,frame_ms\nisland,250,4\nfair-sea,400,2.5\n');
  assert.deepEqual(now, { island: 250, 'fair-sea': 400 });
  assert.deepEqual(benchDrops(now, { island: 300, 'fair-sea': 410 }).map((d) => d.view), ['island']);
});

test('the report: failures first, films beside last night, a summary line', () => {
  const home = mkdtempSync(path.join(tmpdir(), 'nightly-'));
  const last = path.join(home, '2026-11-22'), out = path.join(home, '2026-11-23');
  for (const d of [last, out]) { mkdirSync(path.join(d, 'guards'), { recursive: true }); mkdirSync(path.join(d, 'films'), { recursive: true }); }
  writeFileSync(path.join(last, 'guards', 'guards.json'), JSON.stringify({ results: [{ name: 'body', pass: true, value: 0.01 }] }));
  writeFileSync(path.join(out, 'guards', 'guards.json'), JSON.stringify({ results: [{ name: 'body', task: 'B241', pass: false, value: 0.2, max: 0.03, unit: 'm', film: path.join(out, 'guards', 'body', 'x.mp4') }, { name: 'walk', pass: true, value: 0.9, min: 0.85 }] }));
  writeFileSync(path.join(last, 'films', 'stops.json'), JSON.stringify([{ name: 'rowing', eyes: 'rowing-eyes.mp4', beside: 'rowing-beside.mp4' }]));
  writeFileSync(path.join(out, 'films', 'stops.json'), JSON.stringify([{ name: 'rowing', eyes: 'rowing-eyes.mp4', beside: 'rowing-beside.mp4' }]));
  mkdirSync(path.join(out, 'net', 'moored'), { recursive: true });
  writeFileSync(path.join(out, 'net', 'moored', 'host.log'), 'NullReferenceException: boom\n  at Sailor.Update ()\n');
  writeFileSync(path.join(out, 'guards.log'), 'NullReferenceException: only the tool saying so\n');
  const r = report({ out, before: last, night: '2026-11-23', tip: 'abcdef123', commits: 'abc fix', steps: { build: { code: 0, minutes: 5 }, 'net-moored': { code: 1, minutes: 2 } }, minutes: 80 });
  assert.match(r.html, /guard body \(B241\), broken since last night/);
  assert.match(r.html, /\.\.\/2026-11-22\/films\/rowing-eyes\.mp4/);
  assert.match(r.html, /two players, moored: did not agree/);
  assert.match(r.html, /1 errors of ours in the logs/);
  assert.ok(r.html.indexOf('What failed') < r.html.indexOf('Guards'));
  const line = summaryLine(r.night, out);
  assert.match(line, /^- 2026-11-23 at abcdef1, 80 min: 3 passed, 3 failed \(guard body, net moored, errors in the logs\), 0 did not run; guards 1\/2 \(failed: body\)/);
});

test("the scheduler's command file carries the PATH and appends to the log", () => {
  const c = cmdFile({ node: 'C:\\node\\node.exe', script: 'C:\\N\\boatgame\\tools\\make\\nightly.mjs', home: 'C:\\N', pathEnv: 'C:\\a;C:\\b' });
  assert.match(c, /set "PATH=C:\\a;C:\\b"/);
  assert.match(c, /"C:\\node\\node.exe" "C:\\N\\boatgame\\tools\\make\\nightly.mjs" --home "C:\\N" >> "C:\\N\\scheduler.log" 2>&1/);
});

test('the frame rate held to the kept lines, not to last night, and the golden views not approved named (T55)', () => {
  const lines = { size: '2560x1440', views: { island: 158, 'fair-sea': 191 } };
  assert.deepEqual(lineDrops({ island: 160, 'fair-sea': 171 }, lines).map((d) => d.view), ['fair-sea']);
  assert.deepEqual(lineDrops({ island: 158 * 0.9 }, lines).map((d) => d.view), ['island']);
  assert.equal(goldenHeadline([{ name: 'a', pass: true, unapproved: true }, { name: 'b', pass: true, unapproved: true }]), 'golden views 0 of 2 as approved, 2 NOT APPROVED');
  assert.equal(goldenHeadline([{ name: 'a', pass: true }, { name: 'b', pass: true, moved: ['sky'] }, { name: 'c', pass: true, unapproved: true }]), 'golden views 1 of 3 as approved, 1 NOT APPROVED, moved: b');
  assert.equal(goldenHeadline([{ name: 'a', pass: true }, { name: 'b', pass: false, moved: ['sky'], rails: ['sky gone black'] }]), 'golden views 1 of 2 as approved, OFF THE RAILS: b');
  assert.deepEqual(failures({ build: true, guards: [], golden: [{ name: 'b', pass: true, moved: ['sky'] }, { name: 'c', pass: false, moved: ['sky'], rails: ['sky gone black'] }], net: {}, drops: [], unmeasured: [], stops: [], errors: [], steps: {} }), ['golden view c off the rails (sky gone black)']);
  assert.equal(goldenHeadline([]), 'golden views not taken');
});

test('a bench that crashed is not held to its lines: each lined view with no row is NOT measured, and a failed bench step says so (T59)', () => {
  const lines = { size: '2560x1440', views: { 'aboard-fair': 230, 'fair-sea': 189 } };
  const empty = mkdtempSync(path.join(tmpdir(), 'night-'));
  const n = nightData({ out: empty, before: null, night: 'n', tip: 'abcdef1234', steps: { bench: { code: 1, minutes: 1 } }, minutes: 5, lines });
  assert.deepEqual(failures(n), ['frame rate aboard-fair: NOT measured', 'frame rate fair-sea: NOT measured']);
  assert.match(summaryLine(n, empty), /frame rate NOT measured in 2 views/);
  writeFileSync(path.join(empty, 'bench.csv'), 'view,fps\naboard-fair,231\nfair-sea,190\n');
  const crashedLate = nightData({ out: empty, before: null, night: 'n', tip: 'abcdef1234', steps: { bench: { code: 1, minutes: 1 } }, minutes: 5, lines });
  assert.deepEqual(failures(crashedLate), ['step bench ended 1']);
  assert.match(summaryLine(crashedLate, empty), /frame rate NOT held: the bench failed/);
  const held = nightData({ out: empty, before: null, night: 'n', tip: 'abcdef1234', steps: { bench: { code: 0, minutes: 1 } }, minutes: 5, lines });
  assert.deepEqual(failures(held), []);
  assert.match(summaryLine(held, empty), /frame rate held to its lines/);
});

test('after a batch: each check that fails is bisected from where it last passed, and passing ones move up', () => {
  const n = {
    steps: { build: { code: 0 }, corePlain: { code: 0 }, faults: { code: 1 }, core: { code: 1 }, tour: { code: 0 }, repeat: { code: 2 }, bench: { code: 0 } },
    guards: [{ name: 'tied', pass: false, editor: true }, { name: 'arrive', pass: true, build: true }, { name: 'walk', pass: false, editor: true }],
    golden: [{ name: 'dock', pass: true }],
    net: { plain: 0, 'plain-three': 1 },
    drops: [], unmeasured: [], stops: [], errors: [], bench: {},
  };
  const checks = checksOf(n);
  assert.deepEqual(checks.filter((c) => !c.pass).map((c) => c.name), ['planted faults', 'core long', 'tour twice', 'guard tied', 'guard walk', 'net plain-three']);
  assert.equal(checks.find((c) => c.name === 'tour twice').command, 'node tools/make/build.mjs && node tools/check/tour.mjs quick repeat 2');
  assert.equal(checks.find((c) => c.name === 'core plain').command, 'dotnet test core');
  assert.equal(checks.find((c) => c.name === 'planted faults').command, 'node tools/check/faults.mjs');
  assert.equal(checks.find((c) => c.name === 'guard arrive').command, 'node tools/make/build.mjs && node tools/check/guards.mjs arrive --no-film');
  assert.equal(checks.find((c) => c.name === 'net plain-three').command, 'node tools/make/build.mjs && node tools/make/net.mjs unity/Builds/bisect-net 60 local --three');
  const { plans, passes } = bisectPlan(checks, { 'guard tied': 'aaaaaaaaaaaa1111', 'core long': 'bbbbbbbbbbbb' }, 'cccccccccccc');
  assert.equal(plans.find((p) => p.check === 'guard tied').command, 'node tools/work/stack.mjs bisect aaaaaaaaaa --unity -- node tools/check/guards.mjs tied --no-film');
  assert.equal(plans.find((p) => p.check === 'core long').command, 'node tools/work/stack.mjs bisect bbbbbbbbbb -- dotnet test core --settings core/Tests/long.runsettings');
  assert.equal(plans.find((p) => p.check === 'guard walk').command, null);
  assert.match(plans.find((p) => p.check === 'net plain-three').command ?? 'none', /none/);
  assert.equal(passes['guard tied'], 'aaaaaaaaaaaa1111');
  assert.equal(passes['guard arrive'], 'cccccccccccc');
  assert.equal(passes.tour, 'cccccccccccc');
  assert.match(bisectHtml(plans, (b) => (b ? '3' : 'all')), /never here/);
  assert.equal(bisectHtml([], () => ''), '<p>Nothing to bisect.</p>');
});

test("after a batch: a failing Editor test run is bisected from where it last passed, and a passing one moves up (#1585)", () => {
  const n = (code) => ({ steps: { build: { code: 0 }, corePlain: { code: 0 }, editor: { code } }, guards: [], golden: [], net: {}, drops: [], unmeasured: [], stops: [], errors: [], bench: {} });
  const { plans } = bisectPlan(checksOf(n(1)), { 'editor tests': 'aaaaaaaaaaaa1111' }, 'cccccccccccc');
  assert.deepEqual(plans, [{ check: 'editor tests', base: 'aaaaaaaaaaaa1111', command: 'node tools/work/stack.mjs bisect aaaaaaaaaa --unity -- node tools/check/tests.mjs --all --quiet' }]);
  assert.equal(bisectPlan(checksOf(n(0)), {}, 'cccccccccccc').passes['editor tests'], 'cccccccccccc');
});

test('a run that left out two players and the frame rate says so, not that they passed', () => {
  const n = { night: 'n', tip: 'abcdef0', minutes: 3, guards: [{ name: 'tied', pass: true }], golden: [], net: {}, bench: {}, drops: [], unmeasured: [], errors: [], stops: [], steps: { guards: { code: 0 } }, lines: { views: { a: 1 } } };
  const line = summaryLine(n, 'out');
  assert.match(line, /two players not run/);
  assert.match(line, /frame rate not measured/);
});

test('a step stopped at its deadline while waiting for the graphics lock did not run, and is not failed (T69, #1551)', () => {
  assert.equal(waitedForLock('graphics lock: waiting for C:/x (views.mjs, pid 4) since 10:00:00\n(stopped after 8 min)'), true);
  assert.equal(waitedForLock('graphics lock: waiting for C:/x (views.mjs, pid 4) since 10:00:00\ngraphics lock: taken at 10:03:00\n(stopped after 8 min)'), false);
  assert.equal(waitedForLock('graphics lock: waiting for C:/x (views.mjs, pid 4) since 10:00:00\ngraphics lock: taken at 10:03:00\nexit'), false);
  const n = { night: 'n', tip: 'abcdef0', minutes: 3, guards: [], golden: [], net: { plain: 'did not run', hands: 0 }, bench: {}, drops: [], unmeasured: [], errors: [], stops: [], steps: { tour: { code: 1, notRun: 'waited for the graphics lock past its deadline' }, 'net-plain': { code: 1, notRun: 'waited for the graphics lock past its deadline' }, 'net-hands': { code: 0 } }, lines: null };
  assert.deepEqual(failures(n), []);
  assert.deepEqual(didNotRun(n), ['tour: waited for the graphics lock past its deadline', 'net plain: waited for the graphics lock past its deadline']);
  assert.match(summaryLine(n, 'out'), /two players agree in hands, plain did not run/);
  assert.deepEqual(checksOf(n).map((c) => c.name), ['net hands']);
});

test("the clone's Editor is found among the machine's Unity processes by its project path (T69)", () => {
  const ps = [
    { pid: 15064, commandLine: '"C:/Program Files/Unity Hub/resources/unity.exe" serve' },
    { pid: 21252, commandLine: '"C:/Program Files/Unity/Hub/Editor/6000.3.27f1/Editor/Unity.exe" -projectPath C:/Users/Andrew/Nightly/boatgame/unity' },
    { pid: 31, commandLine: 'Unity.exe -projectpath "C:/Users/Andrew/Development/boatgame/unity" -logFile x' },
  ];
  assert.deepEqual(editorsOf('C:/Users/Andrew/Nightly/boatgame/unity', ps), process.platform === 'win32' ? [21252] : editorsOf('C:/Users/Andrew/Nightly/boatgame/unity', ps));
  if (process.platform === 'win32') assert.deepEqual(editorsOf('C:/Users/Andrew/Development/boatgame/unity/', ps), [31]);
});

test('a nightly on a retired line, or on one unmoved three days, fails loudly (T178)', () => {
  const now = new Date('2026-12-17T03:00:00Z');
  assert.match(lineFault({ branch: ['u1', 'sailing', 'test'].join('-'), tipTime: '2026-12-16T20:00:00Z', now }), /retired/);
  assert.match(lineFault({ branch: 'develop', tipTime: '2026-12-06T10:00:00Z', now }), /has not moved for 10 days/);
  assert.equal(lineFault({ branch: 'develop', tipTime: '2026-12-15T10:00:00Z', now }), null);
});

test("the scheduler's file moves the clone to the work line before it starts the clone's own nightly (T178)", () => {
  const c = cmdFile({ node: 'C:\\node\\node.exe', script: 'C:\\N\\boatgame\\tools\\make\\nightly.mjs', home: 'C:\\N', pathEnv: 'C:\\a' }).split('\r\n');
  const checkout = c.findIndex((l) => l.startsWith('git checkout --quiet --force -B develop origin/develop'));
  assert.ok(c.findIndex((l) => l.startsWith('git fetch --quiet origin develop')) < checkout && checkout >= 0);
  assert.ok(checkout < c.findIndex((l) => l.includes('nightly.mjs" --home')));
});

test('the desktop lock: a holder written in desktop-lock.txt keeps the nightly off the screen, an empty file does not (T178)', () => {
  assert.equal(desktopHolder('elden-drink-day 06:54 (user: keeps the PC today)\n'), 'elden-drink-day 06:54 (user: keeps the PC today)');
  assert.equal(desktopHolder(''), null);
  assert.equal(desktopHolder('\r\n  \r\n'), null);
});

test('guards stopped at their deadline: those never run named and counted apart from the failures (#1391, #1551)', () => {
  const home = mkdtempSync(path.join(tmpdir(), 'nightly-'));
  const last = path.join(home, 'last'), out = path.join(home, 'out');
  for (const d of [last, out]) mkdirSync(path.join(d, 'guards'), { recursive: true });
  const names = ['body', 'walk', 'far', 'dock', 'dry', 'arrive'];
  writeFileSync(path.join(last, 'guards', 'guards.json'), JSON.stringify({ results: names.map((name) => ({ name, pass: true, value: 0 })) }));
  writeFileSync(path.join(out, 'guards', 'guards.json'), JSON.stringify({ results: [{ name: 'body', pass: true, value: 0 }, { name: 'walk', pass: false, value: 0.5 }] }));
  const steps = { guards: { code: 1, minutes: 50, text: 'FAIL walk\n(stopped after 50 min)', notRun: 'cut short at its deadline of 50 min, before it ended' } };
  const n = nightData({ out, before: last, night: 'n', tip: 'abcdef1234', steps, minutes: 60 });
  const f = failures(n);
  assert.deepEqual(didNotRun(n), ['4 guards (far, dock, dry, arrive): cut short at its deadline of 50 min, before it ended']);
  assert.deepEqual(f, ['guard walk, broken since last night: 0.5']);
  assert.match(summaryLine(n, out), /: 2 passed, 1 failed \(guard walk\), 4 did not run \(.*\); guards 1\/6 \(failed: walk; did not run: 4\)/);
  assert.deepEqual(checksOf(n).map((c) => c.name), ['guard body', 'guard walk']);
  const r = report({ out, before: last, night: 'n', tip: 'abcdef1234', commits: '', steps, minutes: 60 });
  assert.match(r.html, /DID NOT RUN<\/td><td>far/);
  const asked = nightData({ out, before: null, night: 'n', tip: 'abcdef1234', steps: { guards: { code: 1, minutes: 9 } }, minutes: 10, asked: ['body', 'walk', 'errors'] });
  assert.deepEqual(didNotRun(asked), ['guard errors: the guards step ended 1 before it']);
  const ranAll = nightData({ out, before: last, night: 'n', tip: 'abcdef1234', steps: { guards: { code: 1, minutes: 9 } }, minutes: 10, asked: ['body', 'walk'] });
  assert.deepEqual(failures(ranAll), ['guard walk, broken since last night: 0.5']);
  const named = nightData({ out, before: last, night: 'n', tip: 'abcdef1234', steps: { guards: { code: 0, minutes: 9 } }, minutes: 10 });
  assert.equal(named.guards.length, 2);
});

test('golden views whose compare failed with no compare.json is a failure and a failing check, not "not taken" (#1391)', () => {
  const out = mkdtempSync(path.join(tmpdir(), 'night-'));
  const n = nightData({ out, before: null, night: 'n', tip: 'abcdef1234', steps: { goldenTake: { code: 0, minutes: 2 }, golden: { code: 1, minutes: 1 } }, minutes: 5 });
  assert.deepEqual(failures(n), ['golden views NOT compared: the compare step ended 1 with no results']);
  assert.match(summaryLine(n, out), /: 0 passed, 1 failed \(golden\), .*golden views NOT compared/);
  assert.deepEqual(checksOf(n).filter((c) => c.name === 'golden').map((c) => c.pass), [false]);
  const skipped = nightData({ out, before: null, night: 'n', tip: 'abcdef1234', steps: {}, minutes: 5 });
  assert.deepEqual(failures(skipped), []);
  assert.match(summaryLine(skipped, out), /golden views not taken/);
});

test("the guards asked are read from guards.mjs --list's lines, a name each (#1391)", () => {
  assert.deepEqual(listedGuards('body             B241  how deep one\'s own body goes\r\nwalk             B245  the pace\n\n'), ['body', 'walk']);
});
