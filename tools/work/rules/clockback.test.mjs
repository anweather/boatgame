// The rule for a clock that goes back, tools/work/rules/clockback.mjs: a part that keeps a moment of the world's clock and is not told fails, whether it reads the clock or is handed it; one that is told, one with a reason and one that keeps no moment pass; a part that is told but never says so fails; a row for nothing fails; and the repository holds it.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { execFileSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';
import { ClockBackFile, clockBackFindings, momentsKept } from './clockback.mjs';

const P = 'unity/Assets/Boat/Scripts/Life/New.cs';
const of = (body, head = 'class New') => new Map([[P, `public sealed ${head}\n{\n${body}\n}\n`]]);
const component = '    double next;\n\n    void Update()\n    {\n        double now = GameClock.World;\n        if (now < next) return;\n        next = now + 5.0;\n    }';

test('a new component that waits for a moment of the clock fails, on its line', () => {
  const { errors } = clockBackFindings(of(component), '');
  assert.equal(errors.length, 1);
  assert.match(errors[0], /New\.cs:3: clock back: next /);
});

test('a plain rule handed the clock fails too, by a field, a list, a pair or whole ticks', () => {
  const kept = (text) => momentsKept(text).map((k) => k.name);
  assert.deepEqual(kept('class A\n{\n    double last;\n    public void Step(double now) => last = now;\n}'), ['last']);
  assert.deepEqual(kept('class A\n{\n    readonly Dictionary<int, double> heard = new();\n    public void Hear(int who, double clock) { heard[who] = clock; }\n}'), ['heard']);
  assert.deepEqual(kept('class A\n{\n    double from, to;\n    public void Step(double now) { (from, to) = (now, now + 3.0); }\n}'), ['from', 'to']);
  assert.deepEqual(kept('class A\n{\n    long looked = long.MinValue;\n    public void Step(double now)\n    {\n        long last = Book.TickOf(now);\n        looked = last;\n    }\n}'), ['looked']);
});

test('the machine clock, a length of time and a constant are no moments', () => {
  assert.deepEqual(momentsKept('class A\n{\n    const double Every = 5.0;\n    float next;\n    double long_ = 3.0;\n    void Update() { next = GameClock.Next(1f); long_ = 4.0; }\n}'), []);
});

test('one that is told passes, and one that never says so fails', () => {
  const told = '    public New() => WentBack.Tells(this);\n\n    public void ClockWentBack(double was, double now) => next = 0.0;\n\n';
  assert.deepEqual(clockBackFindings(of(told + component, 'class New : IRemembersTime'), '').errors, []);
  assert.match(clockBackFindings(of(component, 'class New : IRemembersTime'), '').errors.join(), /never says so/);
});

test('a reason passes, and a row for nothing fails', () => {
  assert.deepEqual(clockBackFindings(of(component), 'Life/New.cs next saved').errors, []);
  assert.match(clockBackFindings(of(component), 'Life/New.cs next,other saved').errors.join(), /no moment named other/);
  assert.match(clockBackFindings(of(component), 'Life/New.cs next saved\nLife/Old.cs last saved').errors.join(), /Old\.cs is listed and not there/);
  assert.throws(() => clockBackFindings(of(component), 'Life/New.cs next'), /a row is/);
});

test('the repository holds it', () => {
  const root = fileURLToPath(new URL('../../../', import.meta.url));
  const paths = execFileSync('git', ['ls-files', 'unity/Assets/Boat/*.cs'], { cwd: root, encoding: 'utf8', maxBuffer: 1 << 28 }).split('\n').filter(Boolean);
  const { errors, told } = clockBackFindings(new Map(paths.map((p) => [p, readFileSync(root + p, 'utf8')])), readFileSync(root + ClockBackFile, 'utf8'));
  assert.deepEqual(errors, []);
  assert.ok(told > 20);
});
