// The slow mode of health: what its rules make of the history, the shaders, the switches and the compiler's answer; and the compiler's half on a small game of its own, where Unity's compiler is on the machine.
import assert from 'node:assert/strict';
import { existsSync, mkdtempSync, readdirSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import path from 'node:path';
import { test } from 'node:test';
import { root, unityDir } from '../../lib/machine.mjs';
import { versionOf } from '../../lib/reopen.mjs';
import { installedEditors, partOf } from '../../check/unity-compile/editor.mjs';
import { opened } from '../../check/unity-compile/host.mjs';
import { changesIn, countsIn, countsText, deadSwitches, fromCompiler, readCounts, risen, shadersOf, togetherOf, topTen } from './health-slow.mjs';
import { readMap } from './modules.mjs';

const at = (f) => `unity/Assets/Boat/Scripts/${f}`;
const map = readMap('module sea uses\nmodule land uses\nScripts/Sea/ sea\nScripts/Land/ land\n');

test('files of two modules that change together are found when neither names the other', () => {
  const [a, b, c] = [at('Sea/Waves.cs'), at('Land/Shore.shader'), at('Sea/Foam.cs')], history = changesIn([...Array(6).fill([a, b, c]), [a]]);
  const texts = new Map([[a, 'class Waves { }'], [b, 'Shader "Shore" { }'], [c, 'class Foam { }']]);
  const found = togetherOf(history, texts, map);
  assert.deepEqual(found.map((f) => f.path).sort(), [b, b].sort());
  assert.match(found[0].said, /^changed in 6 commits with/);
  assert.equal(togetherOf(history, new Map([...texts, [a, 'class Waves { Shore s; }'], [c, 'class Foam { Shore s; }']]), map).length, 0);
  assert.equal(togetherOf(changesIn(Array(4).fill([a, b])), texts, map).length, 0);
  assert.equal(togetherOf(changesIn(Array(6).fill([a, b, ...Array.from({ length: 30 }, (_, i) => at(`Sea/F${i}.cs`))])), texts, map).length, 0);
});

test('shader numbers are counted once a name for each pair of modules', () => {
  const ref = (target, line) => ({ kind: 'global', from: 'land', to: 'sea', path: at('Land/Shore.shader'), line, target });
  const found = shadersOf([ref('_Tide', 3), ref('_Tide', 9), ref('_Foam', 4), { ...ref('_Own', 5), to: 'land' }]);
  assert.equal(found.length, 1);
  assert.equal(found[0].count, 2);
  assert.match(found[0].said, /^the shaders of land read 2 numbers sea writes in C# \(_Foam, _Tide\)/);
});

test('a switch is dead when its experiment is closed', () => {
  const table = 'x = { new("-a", "sea", "off: no foam", "#12"), new("-b", "sea", "off", "#13"), new("-c", "sea", "off") };';
  const found = deadSwitches(table, 'C.cs', new Map([[12, 'closed'], [13, 'open']]));
  assert.deepEqual(found.map((f) => /^\S+/.exec(f.said)[0]), ["-a's"]);
});

test('the ten that matter most hold no more than two of a kind and one of a file, and only what an honest change can avoid is held', () => {
  const f = (kind, weight, name) => ({ kind, weight, path: `${name}.cs`, line: 1, said: '' });
  const found = [f('hard', 0.9, 'a'), f('hard', 0.8, 'a'), f('hard', 0.7, 'b'), f('hard', 0.6, 'c'), f('silent', 0.1, 'd')];
  assert.deepEqual(topTen(found).map((x) => x.path), ['a.cs', 'b.cs', 'd.cs']);
  const counts = countsIn(found), known = readCounts(countsText(counts));
  assert.equal(known.has('hard'), false);
  assert.deepEqual(risen(counts, known), []);
  assert.equal(risen(countsIn([...found, f('silent', 0.1, 'e')]), known).length, 1);
});

const version = versionOf(unityDir), fetched = path.join(root, '.cache', 'unity-compile', `editor-${version}`, 'Editor', 'Data'), unity = [...installedEditors(version), fetched].find((d) => existsSync(d) && partOf(d, 'DotNetSdkRoslyn')), here = Boolean(unity);
const game = {
  'Unity.cs': 'namespace UnityEngine { public class Object { public string name { get; set; } } public class MonoBehaviour : Object { } public class Camera : Object { public static Camera main => null; } public static class Shader { public static void SetGlobalFloat(int id, float v) { } } }',
  'Rook.cs': `using System.Collections.Generic; using System.Linq; using UnityEngine;
class Rook : MonoBehaviour
{
    float next; bool shown; List<int> eggs; int[] kept; Rook[] all;
    void Update()
    {
        var made = new List<int>();
        kept ??= new int[3];
        if (shown) eggs = new List<int>();
        var eye = Camera.main;
        Each();
        if (next > 1f) return;
        eggs = new List<int>();
    }
    void Each() { int n = eggs.Count(e => e > 2); for (int i = 0; i < n; i++) { if (i > 2) continue; kept = new int[i]; } Shader.SetGlobalFloat(3, 1f); }
    void Seldom() { eggs = new List<int>(); }
}`,
  'Gull.cs': `using System; using System.Collections.Generic; using UnityEngine;
interface IFlies { int[] Beats(); }
class Gull : MonoBehaviour
{
    List<int> perch; IFlies wing; IReadOnlyList<int> far; int[] once; float next; bool Reached(float t) => t > 0f;
    void LateUpdate()
    {
        once ??= new int[9];
        if (Reached(next)) perch = new List<int>();
        int near = far.Count; perch.Exists(p => p > near);
        perch.Exists(p => p > 3);
        if (near > 2) Said("at " + near);
        if (perch == null) perch = new List<int>();
        wing.Beats();
        Said(string.Format("{0}", next));
        foreach (int p in perch) { }
        foreach (int p in far) { }
        LowWork.Run(() => new int[9]);
        Keeps();
    }
    int kept; int[] made;
    void Keeps() { if (kept == far.Count) return; kept = far.Count; made = new int[kept]; }
    void Said(string s) { }
    void Seldom() { perch = new List<int>(); }
}
static class LowWork { public static void Run(Func<int[]> work) { } }
class Wing : IFlies
{
    public int[] Beats() => new int[4];
}`,
  'Two.cs': `class Two
{
    int a, b, c, d;
    void A1() { a = b; A2(); } void A2() { b++; } void A3() { a++; b++; }
    void B1() { c = d; } void B2() { d++; c++; } void B3() { c++; }
}
class One { int a, b, c, d; void A1() { a = b; } void A2() { b = c; } void A3() { c = d; } void B1() { d = a; } void B2() { d++; } void B3() { c++; } }
class Ring { Second s; } class Second { Third t; } class Third { Ring r; } class Loose { Ring r; }`,
  'Tests.cs': 'class T { [Test] public void Silent() { new Two(); } [Test] public void Says() { Assert.IsTrue(true); } [Test] public void ByAnother() => Held(2); [Test] public void Handed() => Each(Held); void Held(int n) { Assert.AreEqual(2, n); } void Each(object f) { } }',
};

test('the compiler\'s half: what is made each frame and what only sometimes, jobs, circles, copies and silent tests', { skip: here ? false : 'Unity\'s compiler is not here: node tools/check/unity-compile.mjs fetches it' }, async () => {
  const dir = mkdtempSync(path.join(tmpdir(), 'boat-health-')), file = (n) => path.join(dir, n), cache = path.join(root, '.cache', 'unity-compile');
  try {
    const body = Array.from({ length: 14 }, (_, i) => `        total += first[${i}] * second.Weigh(kind, total) - third;`).join('\n'), copied = (name) => `class ${name}\n{\n    float Sum(float[] first, Scale second, int kind, float third)\n    {\n        float total = 0f;\n${body}\n        return total;\n    }\n}\n`;
    for (const [n, t] of Object.entries({ ...game, 'Left.cs': copied('Left') + 'class Scale { public float Weigh(int k, float t) => k * t; }\n', 'Right.cs': copied('Right') })) writeFileSync(file(n), t);
    const standard = path.join(partOf(unity, 'NetStandard'), 'ref', '2.1.0');
    const sources = ['Unity.cs', 'Rook.cs', 'Gull.cs', 'Two.cs', 'Left.cs', 'Right.cs'];
    writeFileSync(file('call.rsp'), ['-target:library', '-nostdlib', '-langversion:9.0', ...readdirSync(standard).filter((f) => f.endsWith('.dll')).map((f) => `-r:"${path.join(standard, f)}"`), ...sources.map((n) => `"${file(n)}"`)].join('\n'));
    writeFileSync(file('ask.json'), JSON.stringify({ calls: [file('call.rsp')], modules: Object.fromEntries(sources.slice(1).map((n) => [file(n), n === 'Right.cs' ? 'land' : 'sea'])), tests: [file('Tests.cs')] }));
    const host = opened('Health', unity, cache), waiting = host.ask('health', file('ask.json')), answer = await waiting;
    await host.close();
    assert.deepEqual(answer.frames.filter((f) => f.path.endsWith('Rook.cs')).map((f) => `${f.kind} ${f.line} ${f.what}`).sort(), ['garbage 15 asks Linq (Count)', 'garbage 7 makes a new List', 'lookup 10 Camera.main', 'lookup 15 SetGlobalFloat writes the same number again']);
    assert.deepEqual(answer.litter.filter((l) => l.path.endsWith('Gull.cs')).map((l) => `${l.line} ${l.what} ${l.often}`).sort(), ['10 makes a function that holds near 60', '12 makes a string 18', '15 boxes a Single 60', '15 makes a string (Format) 60', '17 walks a IReadOnlyList by an object made for it 60', '29 makes a new array 60', '7 makes a room for near, which a function holds 60', '9 makes a new List 4']);
    assert.deepEqual(answer.jobs.map((j) => j.name), ['Two']);
    assert.equal(answer.jobs[0].jobs.length, 2);
    assert.deepEqual(answer.circles.map((c) => c.types.join(' ')), ['Ring Second Third']);
    assert.equal(answer.copies.length, 1);
    assert.equal(answer.copies[0].across, true);
    assert.deepEqual(answer.silent.map((s) => s.name), ['Silent']);
    const said = fromCompiler(answer, new Map(), (f) => path.basename(f));
    assert.ok(said.every((f) => f.line > 0 && f.said && !f.said.includes('\n')));
  } finally { rmSync(dir, { recursive: true, force: true }); }
});
