// The health of the modules: what the text gives, the score's sum, what a change is stopped for and what it is not, the kept files, the month, and the merges played again.
import assert from 'node:assert/strict';
import { test } from 'node:test';
import { KnownFile, beginsIn, factsIn, healthFindings, healthOf, isBase, kept, keptOf, knownText, overdue, readScores, scoreLine, scoreOf, scoresOf } from './health.mjs';
import { played } from './health-replay.mjs';
import { readMap } from './modules.mjs';

const at = (file) => `unity/Assets/Boat/Scripts/${file}`;
const names = ['world', 'land', 'city', 'sea', 'sky', 'life', 'menu'];
const map = readMap([...names, 'fresh'].map((n) => `module ${n} uses *`).join('\n') + '\n' + [...names, 'fresh'].map((n) => `${'Scripts/' + n[0].toUpperCase() + n.slice(1)}/ ${n}`).join('\n'));
const base = {
  'World/Clock.cs': 'public static class Clock { public static float Now => 1f; }\n',
  'Land/Islands.cs': 'public class Islands { public static Islands Instance { get; private set; } public static int Lid; public static System.Func<int> Asked; public static bool On = CommandLine.Has("-x"); public static int Count { get; private set; } }\n',
  'City/Quay.cs': 'public class Quay { float a = Clock.Now; object b = Islands.Instance; }\n',
  'Sea/Waves.cs': 'public class Waves { float a = Clock.Now; }\n',
  'Sky/Cloud.cs': 'public class Cloud { float a = Clock.Now; }\n',
  'Life/Gull.cs': 'public class Gull { float a = Clock.Now; }\n',
  'Menu/Page.cs': 'public class Page { float a = Clock.Now; }\n',
};
const health = (changes = {}) => healthOf(factsIn(new Map(Object.entries({ ...base, ...changes }).filter(([, t]) => t !== null).map(([f, t]) => [at(f), t]))), map);
const known = keptOf(health());
const stopped = (changes, begins) => healthFindings(health(changes), known, begins).errors.map((e) => e.rule);

test('a reach is a single object of another module or a static others may set; a face handed in, a switch and what only its owner sets are none', () => {
  const { pairs, modules } = health({ 'Menu/Page.cs': 'public class Page { int a = Islands.Lid + Islands.Lid; int b = Islands.Asked(); bool c = Islands.On; int d = Islands.Count; }\n' });
  assert.deepEqual({ ...pairs.get('menu>land'), at: null }, { from: 'menu', to: 'land', single: 0, state: 2, at: null });
  assert.equal(pairs.get('city>land').single, 1);
  assert.equal(modules.get('land').reachedIn, 3);
  assert.deepEqual([...modules.get('city').uses].sort(), ['land', 'world']);
});

test('tests and Editor code are not the game\'s', () => {
  assert.equal(health({ 'City/Tests/QuayTests.cs': 'class T { object a = Islands.Instance; }\n', 'City/Editor/Part.cs': 'class P { object a = Islands.Instance; }\n' }).modules.get('land').reachedIn, 1);
});

test('nothing changed is not stopped', () => assert.deepEqual(stopped({}), []));

test('one more .Instance from another module is stopped, and the line says what to do', () => {
  const { errors } = healthFindings(health({ 'City/Quay.cs': base['City/Quay.cs'].replace('object b', 'object c = Islands.Instance; object b') }), known);
  assert.equal(errors.length, 1);
  assert.match(errors[0].said, /^health: city reaches into land by \.Instance 2 times, 1 held \(Islands\.Instance 2 times in Quay\.cs\): take it as an argument/);
  assert.ok(!errors[0].said.includes('\n'));
});

test('a reach moved from one module to another is no new one', () => {
  assert.deepEqual(stopped({ 'City/Quay.cs': 'public class Quay { object b = Page.Made; float a = Clock.Now; }\n', 'Menu/Page.cs': 'public class Page { public const int Made = 1; object b = Islands.Instance; float a = Clock.Now; }\n' }).filter((r) => r === 'pair'), []);
});

test('a module used that was not is stopped, but for the base, which is for everybody', () => {
  assert.deepEqual(stopped({ 'Sea/Waves.cs': 'public class Waves { float a = Clock.Now; Gull g; }\n' }), ['uses']);
  assert.ok(isBase(health().modules.get('world'), 7));
  assert.deepEqual(stopped({ 'Land/Islands.cs': base['Land/Islands.cs'].replace('public static int Lid;', 'public static int Lid; float n = Clock.Now;') }), []);
});

test('the base grown is stopped, another module grown is not', () => {
  const more = 'public class More\n{\n' + '    int a;\n'.repeat(30) + '}\n';
  assert.deepEqual(stopped({ 'World/More.cs': more }), ['base']);
  assert.deepEqual(stopped({ 'Sea/More.cs': more }), []);
});

test('a score fallen by more than its room is stopped', () => {
  const statics = 'public class Pots { ' + Array.from({ length: 12 }, (_, i) => `static int p${i};`).join(' ') + ' }\n';
  assert.deepEqual(stopped({ 'Sea/Pots.cs': statics }), ['score']);
});

test('a new module begins with a guide, a face, a test and a good score', () => {
  const fresh = { 'Fresh/Kite.cs': 'public class Kite { public const int Long = 2; }\n', 'Sky/Cloud.cs': 'public class Cloud { float a = Clock.Now; int k = Kite.Long; }\n' };
  const texts = new Map(Object.entries({ ...base, ...fresh }).map(([f, t]) => [at(f), t]));
  assert.deepEqual(stopped(fresh, beginsIn([], texts, map)), ['begins']);
  const faced = new Map([...texts, [at('Fresh/KiteFaces.cs'), 'public interface IKite { }\n']]), paths = [at('Fresh/CLAUDE.md'), 'core/Tests.Fresh/KiteTests.cs'];
  assert.deepEqual(healthFindings(healthOf(factsIn(faced), map), known, beginsIn(paths, faced, map)).errors, []);
  const reaching = { ...fresh, 'Fresh/Kite.cs': 'public class Kite { object a = Islands.Instance; }\n' };
  assert.ok(stopped(reaching).includes('pair'));
});

test('the score is the sum the file says', () => {
  const m = { lines: 10000, long: 20, statics: 30, uses: new Set('abcd'), usedBy: new Set('abcde'), reachedIn: 70, reachesOut: 30 };
  assert.equal(scoreOf(m), Math.round(10 * (10 - 4 / 8 - 0.5 * 3 - 0.2 * 2 - 0.5 * 2 - 0.3 * 2 - 0.4 * 1)) / 10);
  assert.equal(scoreOf({ ...m, reachedIn: 1e9, statics: 1e9, uses: new Set(Array(60).keys()) }), 1);
});

test('the kept numbers come back as written, and keeping never raises the base or lowers a score', () => {
  const again = kept(knownText(known));
  assert.deepEqual([...again.modules.keys()].sort(), [...known.modules.keys()].sort());
  assert.equal(again.pairs.get('city>land').single, 1);
  assert.deepEqual(healthFindings(health(), again).errors, []);
  const worse = health({ 'World/A.cs': 'class A {\n}\n' });
  assert.equal(keptOf(worse, known).modules.get('world').lines, 1);
  assert.equal(keptOf(worse).modules.get('world').lines, 3);
  assert.throws(() => kept('modul x 1 2 3'), new RegExp(KnownFile));
});

test('a line a merge holds the scores that moved, and one under five for a month is said', () => {
  const first = scoreLine('2026-11-01', 'where: it began', new Map([['land', 3], ['sea', 7]]));
  const rows = readScores(`# head\n${first}\n${scoreLine('2026-11-20', 'a merge', new Map([['land', 3.2], ['sea', 7]]), new Map([['land', 3], ['sea', 7]]))}\n`);
  assert.equal(first, '2026-11-01 where it began: land 3.0, sea 7.0');
  assert.equal(rows[1].scores.get('sea'), 7);
  assert.equal(rows[1].scores.get('land'), 3.2);
  assert.deepEqual(overdue(rows, new Map([['land', 3], ['sea', 4]]), '2026-12-05'), ['land 3.0, 3.0 a month ago']);
  assert.deepEqual(overdue(rows, new Map([['land', 3.2]]), '2026-12-05'), []);
  assert.deepEqual(overdue(rows, new Map([['land', 3]]), '2026-11-25'), []);
  assert.match(scoreLine('2026-12-01', 'x', scoresOf(health()), scoresOf(health())), /no score moved$/);
});

test('played again, a merge is judged by what it brought alone', () => {
  const twice = base['City/Quay.cs'].replace('object b', 'object c = Islands.Instance; object b');
  const steps = [{ id: '0', now: health() }, { id: '1', merge: true, now: health({ 'City/Quay.cs': twice }) }, { id: '2', merge: true, now: health({ 'City/Quay.cs': twice, 'Sea/B.cs': 'class B { }\n' }) }, { id: '3', merge: true, now: null }];
  assert.deepEqual(played(steps).map((s) => s.id), ['1']);
});
