// How much of the game can be tried without Unity: measured by module, kept, and a fall fails.
import assert from 'node:assert/strict';
import { test } from 'node:test';
import { deciders, fallen, keptText, readKept, rowsOf, whole } from './browser-first.mjs';

const S = 'unity/Assets/Boat/Scripts/', map = 'Scripts/Life/ life\nScripts/Net/ net\nmodule life uses\nmodule net uses\n';
const texts = new Map([[`${S}Life/A.cs`, 'a\nb\nc\n'], [`${S}Life/B.cs`, 'a\n'], [`${S}Life/C.cs`, 'a\nb\n'], [`${S}Net/D.cs`, 'a\n'], [`${S}Life/Tests/E.cs`, 'a\n']]);
const rows = rowsOf(texts, new Set([`${S}Life/A.cs`, `${S}Life/B.cs`]), '# head\nLife/A.cs\n', map);

test('a module\'s lines, those without Unity and those in the browser', () => {
  assert.deepEqual(rows[0], { module: 'life', files: 3, plainFiles: 2, browserFiles: 1, lines: 6, plain: 4, browser: 3, share: 75 });
  assert.deepEqual(whole(rows), { files: 3, plainFiles: 2, browserFiles: 1, lines: 6, plain: 4, browser: 3 });
});

test('a fall is an error, a rise a note, a new component changes nothing', () => {
  const kept = readKept(keptText(rows));
  assert.deepEqual([...kept], [['life', 75]]);
  assert.deepEqual(fallen(rows, kept), { errors: [], notes: [] });
  assert.match(fallen([{ ...rows[0], share: 60 }], kept).errors[0], /life module's plain lines 60\.0% run in the browser, 75\.0% before/);
  assert.equal(fallen([{ ...rows[0], share: 80 }], kept).notes.length, 1);
  assert.equal(rowsOf(new Map([...texts, [`${S}Life/F.cs`, 'a\n']]), new Set([`${S}Life/A.cs`, `${S}Life/B.cs`]), 'Life/A.cs\n', map)[0].share, 75);
});

test('what decides much and changes often comes first', () => {
  const one = (n) => `public class X : MonoBehaviour\n{\n    void Update()\n    {\n${'        if (far < 2f) Go();\n'.repeat(n)}    }\n}\n`;
  const all = deciders(new Map([[`${S}Life/A.cs`, one(5)], [`${S}Life/B.cs`, one(2)]]), new Map([[`${S}Life/B.cs`, 9]]));
  assert.deepEqual(all.map((d) => [d.paths[0].split('/').pop(), d.decides, d.changes]), [['B.cs', 2, 9], ['A.cs', 5, 0]]);
});
