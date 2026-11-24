// The lint's rules (tools/work/lint.mjs): a test that prints with TestContext.WriteLine is an error, and so is a component's field set from Unity where it is declared (T33) (node --test tools).
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { unsafePrints, isTestFile, unityInitializers, unityClasses } from './lint.mjs';

const file = (body) => `using NUnit.Framework;\npublic class FogTests\n{\n    [Test]\n    public void Prints()\n    {\n${body}\n    }\n}\n`;

test('TestContext.WriteLine in a test file is an error, on its line', () => {
  const found = unsafePrints('unity/Assets/Boat/Editor/Tests/FogTests.cs', file('        TestContext.WriteLine($"{1} fog");'));
  assert.equal(found.length, 1);
  assert.match(found[0], /FogTests\.cs:7: print: .*TestContext\.Out\?\.WriteLine/);
});

test('TestContext.Out?.WriteLine and TestContext.Out.WriteLine are the safe forms', () => {
  assert.deepEqual(unsafePrints('core/Tests/FogTests.cs', file('        TestContext.Out?.WriteLine("a");\n        TestContext.Out.WriteLine("b");')), []);
});

test('in a string or a comment it is not a print', () => {
  assert.deepEqual(unsafePrints('core/Tests/FogTests.cs', file('        var s = "TestContext.WriteLine(";\n        // TestContext.WriteLine(s);')), []);
});

test('only test files are checked: a Tests folder or a file named *Tests.cs', () => {
  assert.equal(isTestFile('core/Tests/BoatForceTests.cs'), true);
  assert.equal(isTestFile('unity/Assets/Boat/Editor/Tests/StormTests.cs'), true);
  assert.equal(isTestFile('core/Tests/PlainBody.cs'), true);
  assert.equal(isTestFile('unity/Assets/Boat/Scripts/Sea/Storms.cs'), false);
  assert.deepEqual(unsafePrints('unity/Assets/Boat/Scripts/Sea/Storms.cs', file('        TestContext.WriteLine("x");')), []);
});

const path = 'unity/Assets/Boat/Scripts/Sea/Foam.cs';

test('a MaterialPropertyBlock made where a MonoBehaviour declares it is found, on its line', () => {
  const text = 'using UnityEngine;\n\npublic class Foam : MonoBehaviour\n{\n    public float size = 2f;\n    readonly MaterialPropertyBlock block = new MaterialPropertyBlock();\n    Material look = new(Shader.Find("Boat/Foam"));\n}\n';
  const found = unityInitializers(path, text);
  assert.deepEqual(found.map((f) => f.line), [6, 7]);
  assert.match(found[0].said, /Foam\.cs:6: initializer: new MaterialPropertyBlock/);
  assert.match(found[1].said, /Shader\.Find/);
});

test('the same made in Awake, a plain class, a const, a property id and a string are not', () => {
  const text = [
    'using UnityEngine;',
    'public class Foam : MonoBehaviour',
    '{',
    '    static readonly int SizeId = Shader.PropertyToID("_Size");',
    '    const string Name = "new Material(";',
    '    MaterialPropertyBlock block;',
    '    Material Look => look ??= new Material(Shader.Find("Boat/Foam"));',
    '    Material look;',
    '    void Awake() { block = new MaterialPropertyBlock(); var m = new Mesh(); }',
    '    sealed class Cache { public Mesh mesh = new Mesh(); }',
    '}',
    'public sealed class Plan { readonly Mesh mesh = new Mesh(); }',
    '',
  ].join('\n');
  assert.deepEqual(unityInitializers(path, text), []);
});

test('a class made from one of our MonoBehaviours is one too', () => {
  const base = 'public abstract class Look : UnityEngine.MonoBehaviour { }\n';
  const child = 'public class Foam : Look\n{\n    Mesh mesh = new Mesh();\n}\n';
  const unity = unityClasses([base, child]);
  assert.equal(unity.has('Foam'), true);
  assert.deepEqual(unityInitializers(path, child, unity).map((f) => f.line), [3]);
  assert.deepEqual(unityInitializers(path, child), []);
});

test('a ScriptableObject and a NetworkBehaviour are checked as a MonoBehaviour is', () => {
  const text = 'public class Kit : ScriptableObject\n{\n    Texture2D t = new Texture2D(4, 4);\n}\npublic class Net : Unity.Netcode.NetworkBehaviour\n{\n    GameObject g = GameObject.Find("x");\n}\n';
  assert.deepEqual(unityInitializers(path, text).map((f) => f.line), [3, 7]);
});
