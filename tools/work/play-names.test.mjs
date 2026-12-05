// The play measures' names (T149, tools/work/play-names.mjs): every game type and member the play measures name is declared, and a gone one fails.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { gameTypes, missingHere, strings, unknownNames } from './play-names.mjs';

const game = gameTypes([
  'public sealed class Boat : MonoBehaviour\n{\n    public BoatGear Gear => null;\n    public enum Kind { Raft }\n}\n',
  'public sealed class BoatGear\n{\n    public (int a, int b) GripLine(Handle h) => default;\n}\n',
  'public enum Grip { Tiller, Oar }\n',
]);

test('every type and member the play measures name is in the game', () => {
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
