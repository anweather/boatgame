// What far places make is given back (given-back.mjs): how it reads a file, and that nothing of the three far cities is left behind.
import assert from 'node:assert/strict';
import { dirname, join, resolve } from 'node:path';
import test from 'node:test';
import { fileURLToPath } from 'node:url';
import { look, made } from './given-back.mjs';

const game = resolve(dirname(fileURLToPath(import.meta.url)), '../../unity/Assets/Boat/Scripts/City');
const how = (text) => made(text).map((m) => m.how);

test('a mesh kept by a name and destroyed by it is given back', () => assert.deepEqual(how('mesh = new Mesh();\nvoid OnDestroy() => Destroy(mesh);'), ['given back']));
test('one nobody destroys is not', () => assert.deepEqual(how('mesh = new Mesh();\nvoid OnDestroy() { }'), ['none']));
test('one put in a list is given back where the list is gone through', () => assert.deepEqual(how('var m = new Mesh();\nmade.Add(m);\nforeach (var o in made) if (o != null) Destroy(o);'), ['given back']));
test('an event listened to is let go by the same hand', () => {
  assert.deepEqual(how('Shared.Said += Heard;\nvoid Heard() { }'), ['none']);
  assert.deepEqual(how('Shared.Said += Heard;\nShared.Said -= Heard;\nvoid Heard() { }'), ['given back']);
});
test('nothing of the three far cities is left behind', () => {
  const ours = ['Game/Hollow', 'Game/Deep', 'Game/Peak', 'Game/FarTowns', 'Game/TownInWorld.cs', 'Game/TownInWorldArrives.cs', 'Game/TownHandsShared.cs', 'Game/TownUpon.cs', 'Game/TownHandsInWorld.cs', 'Game/WingsDrawn.cs', 'Game/WingWhite.cs', 'Game/TownLift.cs', 'Game/TownChair.cs', 'Scene/TownLaid.cs', 'Scene/TownDrawn.cs', 'Scene/TownFolkShown.cs', 'Scene/TownGrass.cs'];
  assert.deepEqual(look(ours.map((f) => join(game, f))).filter((m) => m.how === 'none').map((m) => `${m.file}:${m.line} ${m.what}`), []);
});
