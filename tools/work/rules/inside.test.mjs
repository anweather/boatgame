// The inside of the modules: what counts as a long file, a long or deep method, a static that can change and a name nobody says twice, and that a module's numbers may only fall.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readMap } from './modules.mjs';
import { countsOf, insideFindings, insideOf, knownText, membersOf, newIn, readKnown, spokenOf } from './inside.mjs';

const B = 'unity/Assets/Boat/Scripts/';
const map = readMap('module sea uses\nmodule tests uses *\nScripts/Sea/ sea\nScripts/Sea/Tests/ tests');
const method = (name, lines, body = 'int a = 0;') => `    public static void ${name}()\n    {\n${Array(lines - 3).fill('        ' + body).join('\n')}\n    }\n`;
const names = (found, kind) => found.filter((f) => f.kind === kind).map((f) => f.name);

test('a file over 400 lines and a method over 60 are counted, those at the limit are not', () => {
  const files = new Map([[B + 'Sea/Long.cs', `class Long\n{\n${method('Over', 61)}${method('At', 60)}}\n` + '\n'.repeat(300)], [B + 'Sea/Short.cs', 'class Short { }\n']]);
  const { found, lines } = insideOf(files, map);
  assert.deepEqual(names(found, 'methods'), ['Long.Over']);
  assert.equal(names(found, 'files').length, 1);
  assert.equal(lines.get('sea'), 425);
});

test('depth is the control statements inside each other, braces or not, an else if on its level', () => {
  const deep = 'class C { void F() { for (int i = 0; i < 3; i++) if (i > 0) foreach (var x in y) while (true) x.Go(); } }';
  assert.equal(membersOf(deep).members[0].deep, 4);
  const flat = 'class C { void F() { if (a) { } else if (b) { } else if (c) { } } }';
  assert.equal(membersOf(flat).members[0].deep, 1);
  assert.equal(membersOf('class C { int F(int a) => a > 1 ? 2 : 3; }').members[0].deep, 0);
});

test('a static that can change is a field or a property with a set, never a constant, a method or a sum', () => {
  const text = `class C
{
    static int a, b = 2;
    static (int x, int y) pair;
    public static C Instance { get; private set; }
    [ThreadStatic] static float[] room;
    static readonly int[] fixedOne = { 1, 2 };
    const int Six = 6;
    static int Sum => a + b;
    static int Read { get; } = 3;
    static (int, int) Both(int q) => (q, q);
    static readonly Func<int> f = () => { int c = 0; return c; };
    int own;
}`;
  assert.deepEqual(membersOf(text).members.filter((m) => m.changes).map((m) => m.name), ['a', 'b', 'pair', 'Instance', 'room']);
});

test('strings, comments and nested types do not confuse the reader', () => {
  const text = 'namespace N { /* class X { */ class C { string s = "{ static int no;"; class Inner { static int yes; } void F() { } } }';
  const { members } = membersOf(text);
  assert.deepEqual(members.map((m) => `${m.type}.${m.name}`), ['C.s', 'Inner.yes', 'C.F']);
});

test('a name said nowhere else is counted, not one Unity calls, one asked for by an attribute or one a tool says', () => {
  const files = new Map([[B + 'Sea/Sea.cs', 'class Sea { void Update() { } void Lonely() { } public static void Asked() { } [Menu] static void Marked() { } public override string Text() => null; }'], ['tools/measure/bench.mjs', 'eval("Sea.Asked()")']]);
  assert.deepEqual(names(insideOf(files, map).found, 'unnamed'), ['Sea.Lonely']);
});

test('tests and Editor code are left out', () => {
  const files = new Map([[B + 'Sea/Tests/T.cs', 'class T { static int a; }'], [B + 'Sea/Editor/E.cs', 'class E { static int a; }']]);
  assert.equal(insideOf(files, map).found.length, 0);
});

test('a number may fall, never grow, and the file is read back as written', () => {
  const counts = new Map([['sea', { files: 2, methods: 5, statics: 1, unnamed: 0, unused: 3 }]]);
  const known = readKnown(knownText(counts));
  assert.deepEqual(known.get('sea'), counts.get('sea'));
  const now = countsOf([...Array(3)].map(() => ({ module: 'sea', kind: 'files' })), ['sea']);
  const { errors, fewer } = insideFindings(now, known);
  assert.equal(errors.length, 1);
  assert.match(errors[0], /sea has 3 files over 400 lines, over the 2/);
  assert.equal(fewer.length, 2);
});

test('what is new is told from what was there', () => {
  const before = [{ path: 'a', kind: 'methods', name: 'A.F' }];
  assert.deepEqual(newIn([...before, { path: 'a', kind: 'methods', name: 'A.G' }], before).map((f) => f.name), ['A.G']);
});

test('what is said outside the game counts as used: a scene, a tool, a string, and apart from them the tests', () => {
  const files = new Map([['unity/Assets/a.unity', '  m_Script: {fileID: 1, guid: 0123456789abcdef0123456789abcdef, type: 3}\n  shownFar: 1\n'], ['tools/measure/bench.mjs', "run('return Sea.Go + Sea.Hooks')"], ['core/Tests.Sea/T.cs', 'Sea.Still();'], [B + 'Sea/S.cs', 'Send("Struck");']]);
  const { said, saidByTests, guids } = spokenOf(files);
  assert.ok(['shownFar', 'Go', 'Hooks', 'Struck'].every((n) => said.has(n)));
  assert.ok(saidByTests.has('Still') && !said.has('Still'));
  assert.ok(guids.has('0123456789abcdef0123456789abcdef'));
});
