import { test } from 'node:test';
import assert from 'node:assert/strict';
import { csErrors, ownErrors } from './editor.mjs';

const kept = [
  "Assets/Boat/Scripts/Look/RobotBody.cs(122,19): error CS0103: The name 'Dyes' does not exist in the current context\n",
  "Assets/Boat/Scripts/Look/RobotBody.cs(122,43): error CS0103: The name 'Dyes' does not exist in the current context",
  "Assets/Boat/Scripts/Look/RobotBody.cs(122,19): error CS0103: The name 'Dyes' does not exist in the current context",
  "Render Graph Execution error\nat UnityEngine.Rendering.RenderGraph",
  "NullReferenceException: Object reference not set to an instance of an object\n  at Sailor.Update ()",
  "Assets/Boat/Scripts/Sea/SeaAhead.cs(7,45): error CS0535: 'SeaAhead' does not implement interface member 'IBreakingSea.Surge'",
];

test('the C# errors in the console, each once, other errors left out (T98: the RobotBody CS0103 the Mac met)', () => {
  assert.deepEqual(csErrors(kept), [
    "Assets/Boat/Scripts/Look/RobotBody.cs(122,19): error CS0103: The name 'Dyes' does not exist in the current context",
    "Assets/Boat/Scripts/Look/RobotBody.cs(122,43): error CS0103: The name 'Dyes' does not exist in the current context",
    "Assets/Boat/Scripts/Sea/SeaAhead.cs(7,45): error CS0535: 'SeaAhead' does not implement interface member 'IBreakingSea.Surge'",
  ]);
  assert.deepEqual(csErrors(['all good', 'warning CS0219: unused']), []);
});

test('only the errors logged since the tool began are its own (B377: the 31 errors the Editor tests left in the console)', () => {
  const began = new Date('2026-12-05T20:00:00Z');
  const entries = [
    { timestampUtc: '2026-12-05T19:59:00Z', message: 'Destroy may not be called from edit mode! Use DestroyImmediate instead.' },
    { timestampUtc: '2026-12-05T20:01:00Z', message: 'NullReferenceException', stackTrace: 'Sailor:Update () (at Assets/Boat/Scripts/Play/Sailor.cs:9)' },
    { timestampUtc: '2026-12-05T20:02:00Z', message: 'Render Graph Execution error' },
    { timestampUtc: '2026-12-05T20:03:00Z', message: 'x', stackTrace: 'at Starter Assets' },
  ];
  assert.deepEqual(ownErrors(entries, began), { ours: ['NullReferenceException [Sailor:Update () (at Assets/Boat/Scripts/Play/Sailor.cs:9)]'], renderGraph: 1 });
  assert.equal(ownErrors(entries, null).ours.length, 2);
});
