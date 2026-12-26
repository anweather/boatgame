// The measures' names (T149, T150, tools/work/play-names.mjs): every game type and member the measures name is declared, and a gone one fails.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { gameTypes, missingHere, namedForItsType, strings, unknownNames, unknownQuoted } from './play-names.mjs';

const game = gameTypes([
  'public sealed class Boat : MonoBehaviour\n{\n    public BoatGear Gear => null;\n    public enum Kind { Raft }\n}\n',
  'public sealed class BoatGear\n{\n    public (int a, int b) GripLine(Handle h) => default;\n}\n',
  'public enum Grip { Tiller, Oar }\n',
  'public sealed class Helm { public int Old; }\n',
  'public sealed class BoatHelm { public bool Pegged; }\npublic sealed class Ship { public BoatHelm Helm => null; public Boat Boat => null; }\n',
]);

test('every type and member the measures name is in the game', () => {
  assert.deepEqual(missingHere(), []);
});

test('a member gone from its type fails, through the type or a property named for it', () => {
  assert.deepEqual(unknownNames('t', 'var x = h.Boat.GripLine(h);', game), ['t: Boat.GripLine']);
  assert.deepEqual(unknownNames('t', 'var x = h.Boat.Gear.GripLine(h); var y = Grip.Oar;', game), []);
});

test('a type gone from the game fails; Unity\'s, a local and a nested type do not', () => {
  assert.deepEqual(unknownNames('t', 'var s = Sailor.Mine;', game), ['t: the type Sailor']);
  assert.deepEqual(unknownNames('t', 'var S = UnityEngine.Vector3.up; var k = Kind.Raft; return S.x + Boat.Kind.Raft.ToString() + b.transform;', game), []);
});

test('only the strings with C# in them are read, a template\'s holes left out', () => {
  assert.deepEqual(strings("const a = 'Assets/City.unity'; ev(`return ${n}; Grip.Oar;`);"), ['return  ; Grip.Oar;']);
});

test('a member through a property of another type than its name is not read as that type\'s', () => {
  assert.equal(namedForItsType(game, 'Helm'), false);
  assert.equal(namedForItsType(game, 'Boat'), true);
  assert.deepEqual(unknownNames('t', 'var p = ship.Helm.Pegged; var q = ship.Boat.Nope;', game), ['t: Boat.Nope']);
  assert.deepEqual(unknownNames('t', 'var p = Helm.Pegged;', game), ['t: Helm.Pegged']);
});

test('a name in quotes is looked for as the kind asked: a field made a property fails (the arms and fly guards, 2026-12-23)', () => {
  const now = gameTypes(['public class Sailor\n{\n    readonly State own = new();\n    float lean, lowered;\n    ref float pitch => ref own.pitch;\n    public float Yaw => 1f;\n    void Update()\n    {\n        pitch = 0f;\n    }\n}\n']);
  assert.deepEqual(unknownQuoted('t', 'typeof(Sailor).GetField("pitch", f).SetValue(s, 0f);', now), ['t: Sailor has no field pitch']);
  assert.deepEqual(unknownQuoted('t', 'var t = typeof(Sailor); t.GetField("pitch", f); t.GetMethod("LateUpdate", f);', now), ['t: Sailor has no field pitch', 't: Sailor has no method LateUpdate']);
  assert.deepEqual(unknownQuoted('t', 'typeof(Sailor).GetField("own"); typeof(Sailor).GetField("lowered"); typeof(Sailor).GetField("lean"); typeof(Sailor).GetProperty("Yaw"); typeof(Sailor).GetMethod("Update"); typeof(UnityEditor.Editor).GetField("x"); typeof(Nobody).GetField("x");', now), []);
});
