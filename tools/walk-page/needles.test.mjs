// The needles the day page draws (page/needles.js) held to the game's own: twelve heights asked of PeakMountain.cs (`Needles` without its last roughness, on feature/the-peak-stands-in-the-game 30027d428), and the cut planes that are drawn lying on those heights.
import assert from 'node:assert/strict';
import { test } from 'node:test';
import { bladesOf, Foot, fineFor, FromTown, highAt, madeOf, SeaUnder, Spires } from './page/needles.js';

const Game = [[330, 560, 3205.49], [318, 541, 3222.03], [371, 590, 3009.35], [-560, 668, 2605.15], [-531, 655, 2349.64], [-404, 676, 2317.6], [-420, 690, 2110.38], [-690, 150, 2260.79], [-683, 139, 2283.6], [14, 650, 2494.21], [205, 596, 2830.79], [588, 612, 2854.39]];

test('a needle is as high as the game\'s at every place asked', () => {
  for (const [x, z, high] of Game) assert.ok(Math.abs(highAt(x, z) - high) < 0.05, `${x}, ${z}: ${highAt(x, z)}, the game ${high}`);
});

test('what is drawn lies on the needle\'s own faces, but for the roughness', () => {
  for (const k of [11, 16]) {
    const blades = bladesOf(k), at = madeOf(blades, Foot, 40), off = [];
    for (let i = 0; i < at.length; i += 6) {
      const [x, y, z] = [at[i] - FromTown[0], at[i + 1] - FromTown[1] - SeaUnder, at[i + 2] - FromTown[2]];
      assert.ok(y > Foot - 12 && y < Spires[k][2] + 60, `${y}`);
      const rounds = [[0, 0], [9, 0], [-9, 0], [0, 9], [0, -9]].map(([a, b]) => highAt(x + a, z + b, blades));
      off.push(y < Math.max(...rounds) + 9);
    }
    assert.ok(off.filter(Boolean).length / off.length > 0.985, `spire ${k}: ${off.filter(Boolean).length / off.length}`);
  }
});

test('all of them together stay light enough to draw', () => {
  const eye = [239.1, 97.2, 350], many = Spires.reduce((n, [x, z], k) => n + madeOf(bladesOf(k), Foot, fineFor(Math.hypot(x + FromTown[0] - eye[0], z + FromTown[2] - eye[2]), k > 8), eye).length / 18, 0);
  assert.ok(many > 40000 && many < 260000, `${many} triangles`);
});
