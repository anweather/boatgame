// The lint's rules (tools/lint.mjs): a test that prints with TestContext.WriteLine is an error (node --test tools).
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { unsafePrints, isTestFile } from './lint.mjs';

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
