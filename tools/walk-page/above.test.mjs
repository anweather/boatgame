// The words of whoever speaks in the web game stand over their head when there is room, and never on their face or body while there is somewhere else: short and long lines, near and far, on an upright phone and a wide screen.
import assert from 'node:assert/strict';
import { test } from 'node:test';
import { placed, viewOf } from './page/words.js';

const Lines = ['I know.', 'A hen fell off the dock and I jumped in after her. She got us both out.', 'I pulled a man out of the sea once, and he thanked me for days. I never told him who had tied up his boat.'];

function stands(text, far, pitch, aspect, above, later = aspect) {
  const f = [0, Math.sin(pitch), Math.cos(pitch)], u = [0, Math.cos(pitch), -Math.sin(pitch)], tall = Math.tan((76 * Math.PI) / 360), eye = [0, 1.6, 0], l = { words: text.split(' ').map((t) => ({ text: t, wide: t.length * 0.52 })), space: 0.3 };
  const figure = { head: [0.05, 1.62, far], at: [0.05, 0, far], yaw: 0, headYaw: 0, size: 1 }, y = (up) => ((up - 1.6) * u[1] + far * u[2]) / (((up - 1.6) * f[1] + far * f[2]) * 2 * tall);
  let box;
  for (let i = 0; i < 40; i++) box = placed(l, { view: viewOf({ eye, f, r: [1, 0, 0], u }, tall, i < 20 ? aspect : later), figure, faces: [], others: [], high: 1, step: 0, above }, 0.05);
  return { low: box.y - box.h, high: box.y + box.h, top: y(1.77) };
}

test('over the head, near and far', () => {
  for (const aspect of [390 / 844, 16 / 9]) for (const text of Lines) for (const far of [1.2, 1.5, 2.2, 4]) for (const pitch of [-0.2, -0.05]) {
    const { low, high, top } = stands(text, far, pitch, aspect, true);
    assert.ok(low >= top - 0.005 && high < 0.47, `${text.length} letters from ${far} m, ${pitch}: ${low.toFixed(2)} to ${high.toFixed(2)}, the head ends at ${top.toFixed(2)}`);
  }
});

test('before, a long line from near by lay on the chest', () => {
  const { low, top } = stands(Lines[2], 1.5, -0.2, 390 / 844, false);
  assert.ok(low < top - 0.1);
});

test('and it stays there when the phone draws more or less sharply, which changes the picture by a hair', () => {
  for (const text of Lines) for (const far of [1.2, 1.5, 2.2]) for (const other of [391 / 844, 351 / 760]) {
    const { low, top } = stands(text, far, -0.2, 390 / 844, true, other);
    assert.ok(low >= top - 0.005, `${text.length} letters from ${far} m: ${low.toFixed(2)}, the head ends at ${top.toFixed(2)}`);
  }
});
