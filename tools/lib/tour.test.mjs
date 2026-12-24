// The scripted run's closing hash (tools/check/tour.mjs) against the PC's kept runs, made there by sha1sum (node --test tools).
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { mkdtempSync, readFileSync, rmSync, utimesSync, writeFileSync, mkdirSync } from 'node:fs';
import { tmpdir } from 'node:os';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { spawnSync } from 'node:child_process';
import * as tour from './tour.mjs';

const tools = path.join(path.dirname(fileURLToPath(import.meta.url)), '..');
const kept = (name) => readFileSync(path.join(tools, 'lib', 'fixtures', 'tour', name), 'utf8');

test("the kept runs' hashes are the ones the PC's shell wrote", () => {
  assert.equal(tour.hashOf(kept('tour.txt')), '3706e01788d7');
  assert.equal(tour.hashOf(kept('tour-quick.txt')), 'd161ba823bb5');
});

test('the slowest frame and the wall time do not change the hash; any other number does', () => {
  const lines = tour.gameLines(kept('tour.txt')).slice(1, -1);
  const same = lines.map((l) => l.replace(/slowest frame \d+ ms/, 'slowest frame 999 ms').replace(/took \d+ s of the clock/, 'took 1 s of the clock'));
  assert.equal(tour.summed(same), '3706e01788d7');
  assert.notEqual(tour.summed(lines.map((l) => l.replace('620 m the way', '621 m the way'))), '3706e01788d7');
});

test('a tour file is the commit, the game lines and the hash of them', () => {
  const text = tour.tourFile('abc1234 a commit', 'a line: 1 s | slowest frame 5 ms\n(the tour took 3 s of the clock for 9 s of game time)\n');
  const lines = text.trimEnd().split('\n');
  assert.equal(lines.length, 4);
  assert.equal(lines[0], 'abc1234 a commit');
  assert.equal(lines[3], tour.hashLine + tour.hashOf(text));
});

test('a game that wrote nothing still gets a closing line, the hash of nothing', () => {
  assert.equal(tour.tourFile('c', ''), 'c\nthe run in one number: da39a3ee5e6b\n');
});

test('the build is due when code, a shader or the scene is newer than the stamp', () => {
  const dir = mkdtempSync(path.join(tmpdir(), 'tour-'));
  mkdirSync(path.join(dir, 'Scripts'));
  writeFileSync(path.join(dir, 'Scripts', 'A.cs'), '');
  writeFileSync(path.join(dir, 'notes.txt'), '');
  utimesSync(path.join(dir, 'Scripts', 'A.cs'), 1000, 1000);
  assert.equal(tour.changedSince(dir, 2000 * 1000), false);
  assert.equal(tour.changedSince(dir, 500 * 1000), true);
  assert.equal(tour.changedSince(path.join(dir, 'none'), 0), false);
});

test('B38: only a build line said since this build began counts, and only Succeeded is a build', () => {
  const mark = tour.buildMark(42);
  const before = ['Mac build: Succeeded, 900 MB, 300 s, 0 errors', 'something else'];
  assert.equal(tour.buildSaid([...before, mark, 'error CS1002: ; expected'], mark, 'Mac'), null);
  assert.equal(tour.buildWorked(tour.buildSaid([...before, mark, 'error CS1002: ; expected'], mark, 'Mac')), false);
  assert.equal(tour.buildWorked(tour.buildSaid([...before, mark, 'Mac build: Failed, 0 MB, 3 s, 2 errors'], mark, 'Mac')), false);
  assert.equal(tour.buildWorked(tour.buildSaid([...before, mark, 'Mac build: Succeeded, 901 MB, 290 s, 0 errors'], mark, 'Mac')), true);
  assert.equal(tour.buildWorked(tour.buildSaid(['Mac build: Succeeded, 901 MB, 290 s, 0 errors'], mark, 'Mac')), true);
  assert.equal(tour.buildSaid([mark, 'Windows build: Succeeded, 1 MB, 1 s, 0 errors'], mark, 'Mac'), null);
  assert.equal(tour.buildLooks(['Mac looks: old', mark, 'Mac looks: all or none; 812 shader variants asked for\n  at WindowsBuild'], mark, 'Mac'), 'Mac looks: all or none; 812 shader variants asked for');
  assert.equal(tour.buildLooks(['Mac looks: old', mark], mark, 'Mac'), null);
});

test('B38: a run whose build failed leaves no stamp, so the next run builds again', () => {
  const dir = mkdtempSync(path.join(tmpdir(), 'built-'));
  const game = path.join(dir, 'game'), stamp = path.join(dir, '.tour-built'), assets = path.join(dir, 'Assets');
  mkdirSync(assets);
  writeFileSync(path.join(assets, 'A.cs'), '');
  const old = new Date(Date.now() - 60000);
  utimesSync(path.join(assets, 'A.cs'), old, old);
  writeFileSync(game, '');
  assert.equal(tour.needsBuild(game, stamp, assets), true);
  writeFileSync(stamp, '');
  assert.equal(tour.needsBuild(game, stamp, assets), false);
  writeFileSync(path.join(assets, 'A.cs'), 'changed');
  assert.equal(tour.needsBuild(game, stamp, assets), true);
});

test('T70: a file changed in the same clock tick as the stamp still asks for a build', () => {
  const dir = mkdtempSync(path.join(tmpdir(), 'built-'));
  const game = path.join(dir, 'game'), stamp = path.join(dir, '.tour-built'), assets = path.join(dir, 'Assets');
  mkdirSync(assets);
  writeFileSync(game, '');
  writeFileSync(stamp, '');
  writeFileSync(path.join(assets, 'A.cs'), '');
  const tick = new Date(Date.now() - 60000);
  utimesSync(stamp, tick, tick);
  utimesSync(path.join(assets, 'A.cs'), tick, tick);
  assert.equal(tour.needsBuild(game, stamp, assets), true);
  const before = new Date(tick.getTime() - 1000);
  utimesSync(path.join(assets, 'A.cs'), before, before);
  assert.equal(tour.needsBuild(game, stamp, assets), false);
});

test('the scripted run fails when the first crossing says the mast held, not when it broke (B398)', () => {
  const held = "9 the first crossing: arrived in 3 min 14 s | raft went 640 m (3.29 m/s) | the warning sign 120.0 m from the dock's head, the gust 95.0 m, the mast held | aboard 100%\n";
  const broke = "9 the first crossing: arrived in 3 min 14 s | the warning sign 120.0 m from the dock's head, the gust 95.0 m, the mast broke 92.8 m, 2 min 51 s into the trip\n";
  assert.equal(tour.firstMastHeld('0 the start aboard | upright\n' + held), true);
  assert.equal(tour.firstMastHeld(broke), false);
  assert.equal(tour.firstMastHeld('12 the village: the mast held at the dock\n'), false);
});

test('the spread of runs: one cut short where the others went on differs, and so does the one number, even when every shared line agrees (B400)', () => {
  const dir = mkdtempSync(path.join(tmpdir(), 'spread-'));
  const a = ['0 the start: 30 s | slowest frame 150 ms', '9 the first crossing: arrived | slowest frame 210 ms'];
  const write = (name, lines) => { const f = path.join(dir, name); writeFileSync(f, tour.tourFile('abc commit', lines.join('\n') + '\n')); return f; };
  const spread = (...files) => spawnSync(process.execPath, [path.join(tools, 'check', 'tour-spread.mjs'), ...files], { encoding: 'utf8' });
  const wall = '(the tour took 101 s of the clock for 452 s of game time)';
  const whole = write('1.txt', [...a, '2 away: 60 s | slowest frame 100 ms', wall]);
  const short = write('2.txt', [...a, `${tour.cutShort} 1500 s of the clock and was stopped`]);
  const r = spread(whole, short);
  assert.equal(r.status, 2, r.stdout);
  assert.match(r.stdout, /DIFF  2 away: the words differ/);
  assert.match(r.stdout, /DIFF  the run in one number/);
  assert.ok(tour.wasCutShort(readFileSync(short, 'utf8')));
  assert.ok(!tour.wasCutShort(readFileSync(whole, 'utf8')));
  const same = spread(whole, write('3.txt', [...a.map((l) => l.replace(/\d+ ms/, '90 ms')), '2 away: 60 s | slowest frame 300 ms', wall.replace('101', '99')]));
  assert.equal(same.status, 0, same.stdout);
  assert.match(same.stdout, /same  the run in one number/);
});

const crashed = kept('tour-quick-crashed.run.txt');
const whole = tour.gameLines(kept('tour-quick.txt')).slice(1, -1).join('\n') + '\n';

test('a run is closed by its "(the tour took ...)" line, or -tour-swim\'s and -tour-wrap\'s "errors in the log"; a crashed one is not', () => {
  assert.equal(tour.closed(kept('tour-quick.txt')), true);
  assert.equal(tour.closed(kept('tour.txt')), true);
  assert.equal(tour.closed(whole), true);
  assert.equal(tour.closed('5 the swim under the raft: 12 s\nerrors in the log: 0\n'), true);
  assert.equal(tour.closed(crashed), false);
  assert.equal(tour.closed(tour.tourFile('abc commit', crashed)), false);
  assert.equal(tour.closed(''), false);
});

test('a run that ended with its closing line and exit code 0 ends as it is; a crash, a quit partway or a timeout is marked', () => {
  assert.equal(tour.runEnding(whole, 0, 1500), '');
  const quit = tour.runEnding(crashed, 0, 1500);
  assert.match(quit, /^the game stopped before the end of the run: its exit code 0, its last line: 2 away from the wreck island/);
  const crash = tour.runEnding(whole, -1073741819, 1500);
  assert.match(crash, /^the game stopped before the end of the run: its exit code -1073741819, its last line: \(the tour took/);
  assert.match(tour.runEnding(crashed, -1073741819, 1500), /exit code -1073741819, its last line: 2 away/);
  assert.match(tour.runEnding('', 1, 1500), /exit code 1, its last line: \(none\)\n$/);
  assert.equal(tour.runEnding(crashed, null, 1500), `${tour.cutShort} 1500 s of the clock and was stopped\n`);
  const file = tour.tourFile('abc commit', crashed + quit);
  assert.ok(tour.wasCutShort(file));
  assert.ok(!tour.wasCutShort(kept('tour-quick.txt')));
});

test('two runs that crashed at the same place agree line for line and still fail the spread', () => {
  const dir = mkdtempSync(path.join(tmpdir(), 'spread-'));
  const write = (name, text) => { const f = path.join(dir, name); writeFileSync(f, tour.tourFile('abc commit', text)); return f; };
  const spread = (...files) => spawnSync(process.execPath, [path.join(tools, 'check', 'tour-spread.mjs'), ...files], { encoding: 'utf8' });
  const one = write('1.txt', crashed), two = write('2.txt', crashed);
  const r = spread(one, two);
  assert.equal(r.status, 2, r.stdout);
  assert.match(r.stdout, /0 not/);
  assert.match(r.stdout, /STOP  run 1 .*the game stopped before the end of the run; its last line: 2 away from the wreck island/);
  assert.match(r.stdout, /STOP  run 2 /);
  const marked = write('3.txt', crashed + tour.runEnding(crashed, 0, 1500));
  assert.equal(spread(marked, write('4.txt', crashed + tour.runEnding(crashed, 0, 1500))).status, 2);
  const good = spread(write('5.txt', whole), write('6.txt', whole));
  assert.equal(good.status, 0, good.stdout);
  assert.doesNotMatch(good.stdout, /STOP/);
  assert.equal(spread(write('7.txt', whole), one).status, 2);
});

test('B1393: the build is due when anything it is made from changed, a material, a setting, the packages or a deleted script, committed or not', () => {
  const dir = mkdtempSync(path.join(tmpdir(), 'source-'));
  const git = (...a) => spawnSync('git', ['-C', dir, ...a], { encoding: 'utf8' });
  git('init', '-q');
  git('config', 'user.email', 't@t');
  git('config', 'user.name', 't');
  const put = (p, text) => { mkdirSync(path.dirname(path.join(dir, p)), { recursive: true }); writeFileSync(path.join(dir, p), text); };
  for (const p of ['unity/Assets/A.cs', 'unity/Assets/B.cs', 'unity/Assets/Land.mat', 'unity/Packages/manifest.json', 'unity/ProjectSettings/Graphics.asset', 'packages/core/C.cs', 'docs/notes.md']) put(p, p);
  git('add', '-A');
  git('commit', '-q', '-m', 'one');
  const game = path.join(dir, 'game'), stamp = path.join(dir, '.tour-built'), assets = path.join(dir, 'unity', 'Assets');
  writeFileSync(game, '');
  const old = new Date(Date.now() - 600000);
  const built = () => { writeFileSync(stamp, tour.buildSource(dir)); utimesSync(stamp, new Date(), new Date()); };
  const aged = (p) => utimesSync(path.join(dir, p), old, old);
  const due = () => tour.needsBuild(game, stamp, assets, tour.buildSource(dir));
  built();
  assert.equal(due(), false);
  put('docs/notes.md', 'changed');
  assert.equal(due(), false);
  for (const p of ['unity/Assets/Land.mat', 'unity/Packages/manifest.json', 'unity/ProjectSettings/Graphics.asset', 'packages/core/C.cs']) {
    put(p, 'changed ' + p);
    aged(p);
    assert.equal(due(), true, p);
    git('commit', '-q', '-am', p);
    assert.equal(due(), true, p + ' committed');
    built();
    assert.equal(due(), false, p + ' built');
  }
  rmSync(path.join(dir, 'unity/Assets/B.cs'));
  assert.equal(due(), true, 'a deleted script');
  git('commit', '-q', '-am', 'gone');
  assert.equal(due(), true, 'a deleted script committed');
  built();
  put('unity/Assets/New.mat', 'new');
  aged('unity/Assets/New.mat');
  assert.equal(due(), true, 'a file not yet in git');
  built();
  put('unity/Assets/New.mat', 'newer');
  aged('unity/Assets/New.mat');
  assert.equal(due(), true, 'a file not yet in git, changed');
  writeFileSync(stamp, '');
  assert.equal(due(), true, 'a stamp from before the source was kept');
  assert.equal(tour.buildSource(path.join(dir, 'not-a-repo')), null);
});

test('a run\'s own faults: cut short or stopped, the first gust not breaking the mast, the raft not upright at the start or no start line written (#1392)', () => {
  const start = '0 the start aboard, the raft as it lies: 30 s | raft went 140 m | upright\n';
  const broke = "9 the first crossing: arrived in 3 min 14 s | the gust 95.0 m, the mast broke 92.8 m\n";
  assert.deepEqual(tour.runFaults(start + broke), []);
  assert.match(tour.runFaults(start.replace('| upright', '| tipped over') + broke).join(), /did NOT stay upright/);
  assert.match(tour.runFaults(broke).join(), /wrote no line/);
  assert.match(tour.runFaults(start.replace(': 30 s | raft went 140 m', ': 0 s | raft went 0 m') + broke).join(), /nothing measured: 0 the start aboard/);
  assert.match(tour.runFaults(start + broke.replace(', the mast broke 92.8 m', ', the mast held')).join(), /did NOT break the mast/);
  assert.match(tour.runFaults(start + `${tour.cutShort} 452 s\n`).join(), /cut short/);
});

test('the scripted run repeated fails on any run\'s own faults, whatever the spread says (#1392)', () => {
  const text = readFileSync(path.join(tools, 'check', 'tour.mjs'), 'utf8');
  const repeat = text.slice(text.indexOf('if (repeat) {'), text.indexOf("await takeLock('tour.mjs');"));
  assert.match(repeat, /runFaults\(/);
});
