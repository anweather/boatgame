import { test } from 'node:test';
import assert from 'node:assert/strict';
import { verdict, line, compare, notMet, limitText } from './guard.mjs';
import { flicker, joinerOn } from '../guards/moored.mjs';
import { exceptions } from '../guards/errors.mjs';
import { worstGap } from '../guards/hands.mjs';
import { tiedAfter } from '../guards/tied.mjs';
import { arrivals } from '../guards/arrive.mjs';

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

test('the moored rafts: a flicker between two places is a big second difference, a slow bob a small one', () => {
  const rows = ['frame,clock,raft,x,y,z,yaw,owned,crew'];
  for (let f = 0; f < 200; f++) rows.push(`${f},0,1,${(0.001 * f).toFixed(4)},${(0.05 * Math.sin(f / 30)).toFixed(4)},0,0,0,0`);
  for (let f = 0; f < 200; f++) rows.push(`${f},0,2,${f % 2 ? 0.3 : 0},0,0,0,0,0`);
  for (let f = 0; f < 50; f++) rows.push(`${f},0,3,${f % 2 ? 5 : 0},0,0,0,1,1`);
  const r = flicker(rows.join('\n'));
  assert.equal(r.length, 2);
  assert.ok(r.find((x) => x.raft === 1).p99 < 0.001);
  assert.ok(r.find((x) => x.raft === 2).p99 > 0.5);
  assert.equal(joinerOn('NET OWN clock=9.0 joiner a=(1,2,3) b=(1,2,3) shown=11 apart=1.0 on=Log_raft times=1.0\nNET OWN clock=9.5 joiner a=(1,2,3) b=(1,2,3) shown=11 apart=1.0 on=Own_raft_2 times=1.0'), 'Own_raft_2');
});

test("the build's log: exceptions of ours counted, the Render Graph's and the robot kit's not", () => {
  const log = ['NullReferenceException: Object reference not set', '  at Sailor.Update ()', '', 'Render Graph Execution error', '', 'InvalidOperationException: x', '  at RobotKit.Awake ()', '', 'fine'].join('\n');
  assert.equal(exceptions(log).length, 1);
});

test("the wrapped tools' numbers read from their lines", () => {
  const hands = Array.from({ length: 7 }, (_, i) => `raft h${i}: the hands at most 0.0${i} m from their grips; each hand moved`).join('\n');
  assert.equal(worstGap(hands).value, 0.06);
  assert.equal(worstGap(hands).pass, true);
  assert.equal(worstGap(`${hands}\nraft sheet: not taken`).pass, false);
  const t = tiedAfter('the save loaded: x\n  0.40 m from where it was saved\na minute later: Own raft at (1, 2) tied to post 3 on 3.00 m resting, owner me\n  0.52 m from where it was saved');
  assert.equal(t.value, 0.52);
  assert.equal(t.pass, true);
  assert.equal(tiedAfter('a minute later: Own raft at (1, 2) untied').pass, false);
  const csv = '# card\nview,fps,frame_ms,main_ms,render_ms,gpu_ms,p99_ms,worst_ms,frames,hitches (when:ms over 25)\narrive-home,200,5,1,1,1,9,31.5,900,3.2:31.5\narrive-forest,180,5,1,1,1,9,22,900,';
  assert.deepEqual(arrivals(csv).map((r) => r.worst), [31.5, 22]);
});
