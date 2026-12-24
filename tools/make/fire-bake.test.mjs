// The fire's sheets are taken into the game at the sizes the bake writes: the fire whole, its motion at half (#1726), so a new bake does not bring the megabytes back.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import path from 'node:path';
import { fires, metaOf, sheetSizes, shippedSize, textures } from './fire-bake.mjs';

const sizesIn = (meta) => [...meta.matchAll(/maxTextureSize: (\d+)/g)].map((m) => Number(m[1]));

test('each sheet is imported at the size the bake writes, the motion at half the fire', () => {
  for (const name of Object.keys(fires)) {
    for (const motion of [false, true]) {
      const file = `Fire ${name}${motion ? ' motion' : ''}.png`, wanted = shippedSize(name, motion);
      assert.equal(wanted, motion ? sheetSizes[name] / 2 : sheetSizes[name]);
      const kept = sizesIn(readFileSync(path.join(textures, `${file}.meta`), 'utf8'));
      assert.deepEqual(kept, [wanted, wanted, wanted], file);
      assert.deepEqual(sizesIn(metaOf(file, motion, wanted)), kept, file);
    }
  }
});
