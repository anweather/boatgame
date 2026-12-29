// No kind of high cloud is ruled in evenly spaced parallel lines (#1814): the count is red on the picture the user ringed, and holds over every kind, by day and with a low sun, low and straight up.
import test from 'node:test';
import assert from 'node:assert/strict';
import { mkdtempSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { cannotCount, counted, everyKind, ruledMost } from './even-lines.mjs';
import { tools } from './bench.mjs';

const ringed = join(dirname(fileURLToPath(import.meta.url)), '../../docs/research/looks/a-sky-like-the-photographs/wavy-before.jpg');

test('the picture the user ringed is over the count, where they ringed it', { skip: cannotCount }, () => {
  const [seen] = counted([{ name: 'ringed', file: ringed, to: 0.8 }]), { x, y } = seen.places[0];
  assert.ok(seen.ruled > ruledMost, `${seen.ruled} ruled patches`);
  assert.ok(x < 510 && y < 400, `the most even at ${x}, ${y}`);
});

function missing() {
  try {
    tools();
    return false;
  } catch (e) {
    return e.message;
  }
}

test('no kind of high cloud is ruled in lines', { skip: cannotCount || missing() }, async () => {
  for (const { name, ruled, places } of await everyKind(mkdtempSync(join(tmpdir(), 'even-lines-')))) assert.ok(ruled <= ruledMost, `${name}: ${ruled} ruled patches, the most even at ${places[0]?.x}, ${places[0]?.y}`);
});
