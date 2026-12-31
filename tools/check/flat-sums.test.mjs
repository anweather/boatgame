// Sums of our shaders that have no answer on flat, straight or empty ground (#1804): a square written as a power is not a number below nothing, and the way of nothing (atan2 of two noughts) is none either, by Unity's older compiler: the harbour's sand was black by it. Every atan2 stands here with why its two numbers are never both nought, or what holds it.
import assert from 'node:assert/strict';
import { readFileSync, readdirSync } from 'node:fs';
import path from 'node:path';
import { test } from 'node:test';
import { root } from '../lib/machine.mjs';

const scripts = path.join(root, 'unity/Assets/Boat');
const lines = readdirSync(scripts, { recursive: true }).map(String).filter((f) => /\.(hlsl|shader|compute)$/.test(f))
  .flatMap((f) => readFileSync(path.join(scripts, f), 'utf8').split('\n').map((text, i) => ({ file: path.basename(f), at: `${f}:${i + 1}`, text: text.replace(/\/\/.*/, '') })));

const whyNeverNothing = {
  'Whale.shader': 'the place on the skin, never on the body\'s own axis',
  'SeaWhirlpools.hlsl': 'one dot at the hole\'s very middle, where max() passes it over',
  'SeaWaves.hlsl': 'one dot at the head of a cape, under its own land',
  'Sea.shader': 'one dot at a breeze\'s middle, behind its front',
  'UnderLine.hlsl': 'one dot in a drop\'s middle, inside its edge',
  'Underwater.hlsl': 'one dot in the sun\'s middle, where the shafts are none',
  'Air.hlsl': 'the one dot straight overhead, where no far haze is asked',
  'CastleStuffs.hlsl': 'one dot in a flower\'s middle',
  'Sway.hlsl': 'the sine and cosine of an angle',
  'TreePicture.shader': 'the eye straight over a far tree',
  'Underfoot.hlsl': 'one dot in a leaf\'s middle',
  'DeepSkin.hlsl': 'one dot in an eye\'s middle, inside the pupil',
  'DeepHouse.hlsl': 'held: a nought becomes 1e-5',
  'DeepGrowth.shader': 'held: the second is 1e-4 at least',
  'Coals.shader': 'the skin of a stick, never its own axis',
  'BeachSand.hlsl': 'held: level ground is asked first',
  'TroddenGround.hlsl': 'one dot in a pebble\'s middle',
  'GroundMarks.shader': 'one dot in a mark\'s middle',
  'BeastHide.hlsl': 'one dot in an eye\'s middle, inside the pupil',
};

const powers = (text) => [...text.matchAll(/\bpow\(/g)].map((m) => {
  let deep = 1, comma = -1, i = m.index + 4;
  for (; i < text.length && deep > 0; i++) {
    if (text[i] === '(') deep++;
    else if (text[i] === ')') deep--;
    else if (text[i] === ',' && deep === 1) comma = i;
  }
  return { base: text.slice(m.index + 4, comma).trim(), by: text.slice(comma + 1, i - 1).trim() };
});

test('a square of what may be under nothing is written as a product', () => {
  const wrong = lines.filter((l) => powers(l.text).some((p) => /^2(\.0*)?$/.test(p.by) && / - |^-/.test(p.base) && !/^(saturate|abs|max)\(/.test(p.base)));
  assert.deepEqual(wrong.map((l) => l.at), []);
});

test('every way worked out by atan2 is known never to be the way of nothing', () => {
  const asked = [...new Set(lines.filter((l) => /\batan2\(/.test(l.text)).map((l) => l.file))].sort();
  assert.deepEqual(asked, Object.keys(whyNeverNothing).sort());
});
