import { test } from 'node:test';
import assert from 'node:assert/strict';
import { verdict, line, compare, notMet, limitText } from './guard.mjs';
import { flickered } from '../check/guards/dock.mjs';
import { exceptions } from '../check/guards/errors.mjs';
import { worstGap } from '../check/guards/hands.mjs';
import { tiedAfter } from '../check/guards/tied.mjs';
import { movedPull } from '../check/guards/anchor.mjs';
import { insane } from '../check/guards/sane.mjs';
import { arrivals, stalls, ownSlowest, judged } from '../check/guards/arrive.mjs';

test('a guard passes within its limit and fails past it, or when it could not measure', () => {
  assert.equal(verdict({ value: 0.02, max: 0.03 }).pass, true);
  assert.equal(verdict({ value: 0.04, max: 0.03 }).pass, false);
  assert.equal(verdict({ value: 0.9, min: 0.85 }).pass, true);
  assert.equal(verdict({ value: 0.5, min: 0.85 }).pass, false);
  assert.equal(verdict({ value: 0.9, min: 0.85, pass: false }).pass, false);
  assert.equal(verdict({ error: 'no Editor' }).pass, false);
  assert.equal(verdict({ value: NaN, max: 1 }).pass, false);
});

test('a guard line says pass or fail, its number and its limit', () => {
  assert.equal(line({ name: 'body', pass: false, value: 0.257, max: 0.03, unit: 'm' }), 'FAIL body: 0.257 m (at most 0.030 m)');
  assert.equal(line({ name: 'walk', pass: true, value: 0.9, min: 0.85 }), 'PASS walk: 0.900 (at least 0.850)');
  assert.match(line({ name: 'x', pass: false, error: 'boom' }), /could not be measured: boom/);
  assert.equal(limitText({ min: 1, max: 2, unit: 'm' }), '1 to 2 m');
});

test('a night against the last: what broke, what mended, what is new', () => {
  const r = compare([{ name: 'a', pass: false, value: 2 }, { name: 'b', pass: true, value: 1 }, { name: 'c', pass: true }], [{ name: 'a', pass: true, value: 1 }, { name: 'b', pass: false, value: 3 }]);
  assert.deepEqual(r.map((x) => x.change), ['broke', 'mended', 'new']);
  assert.equal(r[0].before, 1);
});

test('a wrapped tool: its NOT lines counted', () => {
  const m = notMet('ok   one\nNOT  two\nok   three\nhut: NOT as meant', 1);
  assert.equal(m.value, 1);
  assert.match(m.lines[0], /2 met, 1 not/);
  assert.equal(notMet('it fell over', 1).value, 1);
});

test("the dock's rafts: the half-seconds any raft flickered on any copy, summed", () => {
  const out = ['dock: BELL rung', 'dock: host (host): own raft 1 out 10 half-seconds, 5 of them tied at the dock; flickering (turned back 4+ times in half a second, a step over 0.05 m) in 0; its largest step in a frame 0.010 m, most turns 1', 'dock: joiner (client2): own raft 1 out 10 half-seconds, 5 of them tied at the dock; flickering (turned back 4+ times in half a second, a step over 0.05 m) in 3 from clock 20; its largest step in a frame 0.400 m, most turns 6'].join('\n');
  const r = flickered(out);
  assert.equal(r.value, 3);
  assert.match(r.lines[0], /2 rafts watched.*0\.400 m/);
  assert.equal(flickered('dock: no NET DOCK lines').pass, false);
  const pennant = `the second joiner: pennant: ${'left out; '.repeat(40)}(FAIL, more than one in 10)`;
  assert.ok(flickered(`${out}\n${pennant}`).lines.includes(pennant), 'what failed the run beside the rafts is said, and whole');
});

test("the build's log: exceptions of ours counted, the Render Graph's and the robot kit's not", () => {
  const log = ['NullReferenceException: Object reference not set', '  at Sailor.Update ()', '', 'Render Graph Execution error', '', 'InvalidOperationException: x', '  at RobotKit.Awake ()', '', 'fine'].join('\n');
  assert.equal(exceptions(log).length, 1);
});

test("a job of the graphics card's that did not run for want of a picture is an error of ours", () => {
  assert.equal(exceptions('CLOUDS light: detail 1\nCompute shader (CloudTrace): Property (_CloudNeeds) at kernel index (0) is not set\nPASSING stopped').length, 1);
});

test('a look the graphics card could not make, so that what wears it is not drawn, is an error of ours', () => {
  assert.equal(exceptions('CITY stands\nMetal: Error creating pipeline state (Boat/Broken Cliff): Fragment input(s) `user(TEXCOORD11)` mismatching vertex shader output type(s) or not written by vertex shader\n(null)').length, 1);
});

test("the wrapped tools' numbers read from their lines", () => {
  const hands = Array.from({ length: 7 }, (_, i) => `raft h${i}: the hands at most 0.0${i} m from their grips; each hand moved`).join('\n');
  assert.equal(worstGap(hands).value, 0.06);
  assert.equal(worstGap(hands).pass, true);
  assert.equal(worstGap(`${hands}\nraft sheet: not taken`).pass, false);
  const swung = 'a minute later: Own raft at (1, 2) tied to post 3 on 3.00 m resting, owner me\n  1.89 m from where it was saved\nover the minute: tied to post 3 in 121 of 121 samples, the cleat at most 3.10 m from the post (at 12.5 s) on a 3.00 m rope, least 2.40 m';
  assert.equal(tiedAfter(swung).value, 0.1);
  assert.equal(tiedAfter(swung).pass, true);
  assert.equal(tiedAfter(swung.replace('at most 3.10', 'at most 3.40')).pass, false);
  assert.equal(tiedAfter(swung.replace('in 121 of', 'in 40 of')).pass, false);
  assert.equal(tiedAfter('a minute later: Own raft at (1, 2) untied').pass, false);
  const before = '"A ship by the dock": moved Ship; the largest pull on a moved boat\'s line 1665.8 kN; a cone past its line by 153.51 m FAIL\nthe largest pull on a moved boat\'s line in 10 s: 1665.8 kN; a cone past its line by at most 153.51 m; FAIL';
  assert.equal(movedPull(before).value, 1665.8);
  assert.equal(movedPull(before).pass, false);
  assert.equal(movedPull(before).lines.length, 3);
  assert.equal(movedPull(before).lines[0], "what failed: a moved boat's line pulled 1665.8 kN");
  const onlySane = 'every boat sane: 52000 boat frames watched, the fastest 284.0 m/s, 10 not sane (Ship too fast)\nthe largest pull on a moved boat\'s line in 10 s: 0.0 kN; a cone past its line by at most 0.13 m; FAIL (not sane: 10 boat frames (the sane guard\'s check))';
  assert.equal(movedPull(onlySane).pass, false);
  assert.equal(movedPull(onlySane).value, 0);
  assert.equal(movedPull(onlySane).lines[0], "what failed: not sane: 10 boat frames (the sane guard's check)");
  assert.equal(movedPull('the largest pull on a moved boat\'s line in 10 s: 0.0 kN; a cone past its line by at most 0.13 m; PASS').pass, true);
  assert.equal(movedPull('nothing').pass, false);
  assert.equal(insane('every boat sane: 52000 boat frames watched, the fastest 7.1 m/s, 0 not sane').pass, true);
  assert.equal(insane('every boat sane: 52000 boat frames watched, the fastest 9e9 m/s, 3 not sane (Ship out of the world)').value, 3);
  assert.equal(insane('every boat sane: 0 boat frames watched, the fastest 0.0 m/s, 0 not sane').pass, false);
  const csv = '# card\nview,fps,frame_ms,main_ms,render_ms,gpu_ms,p99_ms,worst_ms,frames,hitches (when:ms over 25)\narrive-home,200,5,1,1,1,9,31.5,900,3.2:31.5\narrive-forest,180,5,1,1,1,9,22,900,';
  assert.deepEqual(arrivals(csv).map((r) => r.worst), [31.5, 22]);
  const now = '# card\nview,fps,frame_ms,main_ms,render_ms,gpu_ms,p99_ms,worst_ms,frames,over_16.6_pct,hitches (when:ms over 16.6)\narrive-home,200,5,1,1,1,9,17.5,900,0.11, 3.2:17.5gcw[Islands.Update:9.1]';
  assert.deepEqual(arrivals(now).map((r) => [r.worst, r.over, r.hitches.trim()]), [[17.5, 0.11, '3.2:17.5gcw[Islands.Update:9.1]']]);
  const t81 = ' 14.5s:29.2[Hull.FixedUpdate:3.9]{before:29.3_steps:0_update:1.5_wait:27.5[Birds.Update:0.6]}<main:2.5,render:0.3,gpu:1.9> @14.5s<frame:29.3,main:1.8,wait:27.5,render:0.4,gpu:2.0,submit:30.1,present:30.5,done:32.0,back:0> 17.2s:28.5w[FarShapes.Update:22.2]{before:28.5_steps:1_physics:3.4_update:24.3_draw:0.5}';
  assert.deepEqual(stalls(t81), { waited: 1, ours: 1, oursWorst: 28.5, waitedWorst: 29.2, waitedOwn: 29.2 - 27.5 });
  assert.deepEqual(stalls(''), { waited: 0, ours: 0, oursWorst: 0, waitedWorst: 0, waitedOwn: 0 });
  const head = '# card\nview,fps,frame_ms,main_ms,render_ms,gpu_ms,p99_ms,worst_ms,frames,over_16.6_pct,hitches (when:ms over 16.6)\n';
  assert.equal(stalls(arrivals(`${head}arrive-home,200,5,1,1,1,9,29.2,900,0.11,${t81}`)[0].hitches).waited, 1);
});

test("the arrive guard holds the game's own long frames to a sixtieth of a second and counts the screen's waits apart (T81)", () => {
  const head = '# card\nview,fps,frame_ms,main_ms,render_ms,gpu_ms,p99_ms,worst_ms,frames,over_16.6_pct,hitches (when:ms over 16.6)\n';
  const wait = ' 14.5s:29.2[Hull.FixedUpdate:3.9]{before:29.3_steps:0_update:1.5_wait:27.5[Birds.Update:0.6]}<main:2.5,render:0.3,gpu:1.9>';
  const own = ' 17.2s:28.5w[FarShapes.Update:22.2]{before:28.5_steps:1_physics:3.4_update:24.3_draw:0.5}';
  const onlyWaits = arrivals(`${head}arrive-home,200,5,1,1,1,9.4,29.2,900,0.11,${wait}\narrive-wreck,200,5,1,1,1,8,12.5,900,0,`);
  assert.equal(ownSlowest(onlyWaits[0]), 9.4);
  assert.equal(ownSlowest(onlyWaits[1]), 12.5);
  const j = judged(onlyWaits);
  assert.equal(j.value, 12.5);
  assert.equal(j.waits, 1);
  assert.match(j.lines[0], /1 waiting on the screen to take the last picture \(outside the game's code, the slowest 29\.2 ms\)/);
  const both = judged(arrivals(`${head}arrive-forest,200,5,1,1,1,9,29.2,900,0.22,${wait}${own}`));
  assert.equal(both.value, 28.5);
  assert.equal(both.waits, 1);
  assert.match(both.lines[0], /the game's own slowest frame 28\.5 ms \(1 of its own over 16\.6 ms\)/);
  assert.ok(Number.isNaN(judged([]).value));
});

test('a guard last night had and tonight lacks is NOT RUN, not left out (#1391)', () => {
  const r = compare([{ name: 'a', pass: true, value: 1 }], [{ name: 'a', pass: true, value: 1 }, { name: 'b', task: 'B1', what: 'w', unit: 'm', pass: true, value: 2 }]);
  assert.deepEqual(r.map((x) => [x.name, x.change, x.pass]), [['a', 'same', true], ['b', 'not run', false]]);
  assert.equal(r[1].notRun, true);
  assert.equal(r[1].before, 2);
  assert.equal(r[1].task, 'B1');
  const asked = compare([{ name: 'a', pass: true }], [{ name: 'b', pass: true }], ['a', 'c']);
  assert.deepEqual(asked.map((x) => [x.name, x.change]), [['a', 'new'], ['c', 'not run']]);
});
