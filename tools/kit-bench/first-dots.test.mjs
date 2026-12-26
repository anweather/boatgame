// The shares KitFirstDots holds are the first dot of each kit paint's picture over its mean, as the graphics card reads a mesh with no texture places.
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { test } from 'node:test';
import { fileURLToPath } from 'node:url';
import { materials, painting, readPng } from './lib.mjs';

const boat = join(dirname(fileURLToPath(import.meta.url)), '../../unity/Assets/Boat');

test('every paint with a picture has its first dot in KitFirstDots', () => {
  const kept = {}, code = readFileSync(join(boat, 'Scripts/Kit/KitFirstDots.cs'), 'utf8');
  for (const m of code.matchAll(/\["(\w+)"\] = new\(([\d.]+)f, ([\d.]+)f, ([\d.]+)f\)/g)) kept[m[1]] = m.slice(2, 5).map(Number);
  const pictures = {};
  for (const [look, { picture }] of Object.entries(materials(boat))) {
    if (!picture) continue;
    const p = (pictures[picture] ??= painting(readPng(readFileSync(picture)), { firstRowOnTop: true, mips: false }));
    const corners = [0, p.width - 1, (p.height - 1) * p.width, p.height * p.width - 1];
    assert.ok(kept[look], `${look} has no line`);
    for (let c = 0; c < 3; c++) assert.ok(Math.abs(corners.reduce((sum, at) => sum + p.data[at * 4 + c], 0) / 4 / p.mean[c] - kept[look][c]) < 0.002, `${look}, colour ${c}`);
  }
});
