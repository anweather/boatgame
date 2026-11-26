import { test } from 'node:test';
import assert from 'node:assert/strict';
import { csErrors } from './editor.mjs';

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
