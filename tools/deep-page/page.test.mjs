// The page of the city under the sea, held without drawing: its water is the game's, a swimmer who does nothing is carried round the whole ring of currents, every door lets one through, a bell of air holds one at its water's skin, and the made page keeps within what a page may be. Left out where the page is not made. Usage: node --test tools/deep-page/page.test.mjs.
import assert from 'node:assert/strict';
import { existsSync, readFileSync, readdirSync, statSync } from 'node:fs';
import { dirname, join } from 'node:path';
import test from 'node:test';
import { fileURLToPath } from 'node:url';
import { gunzipSync } from 'node:zlib';
import { Deep } from './page/deep.js';
import { Swimmer, Wide } from './page/swim.js';

const here = dirname(fileURLToPath(import.meta.url)), out = join(here, 'out'), made = existsSync(join(out, 'deep.json')), scripts = join(here, '../../unity/Assets/Boat/Scripts');
const read = (f) => readFileSync(join(scripts, f), 'utf8'), numbers = (t) => [...t.matchAll(/([\d.]+)f?/g)].map((m) => Number(m[1]));
let kept;
const deep = () => {
  if (kept) return kept;
  const parts = JSON.parse(readFileSync(join(out, 'deep.json'), 'utf8')).parts, text = Array.from({ length: parts }, (_, i) => JSON.parse(readFileSync(join(out, `deep/${i}.json`), 'utf8'))).join('');
  return (kept = new Deep(new Uint8Array(gunzipSync(Buffer.from(text, 'base64')))));
};

test('the water takes the colours by the game’s own numbers', () => {
  const under = read('Sea/Underwater.cs'), by = numbers(under.match(/FallsByColour = new\(([^)]*)\)/)[1]), falls = Number(under.match(/lightFalls = ([\d.]+)f/)[1]), own = read('LandPlan/Deep/DeepWater.cs');
  assert.deepEqual(numbers(own.match(/FallsDown = new\(([^)]*)\)/)[1]), by.map((v) => Number((v * falls).toFixed(3))));
  assert.deepEqual(numbers(own.match(/TakesAlong = new\(([^)]*)\)/)[1]), numbers(read('Sea/Shaders/Sea.shader').match(/absorbed = half3\(([^)]*)\)/)[1]));
});

test('a swimmer who does nothing is carried round the whole ring', { skip: !made }, () => {
  const solid = deep().solid, s = new Swimmer(solid, [...solid.lines[0].at.slice(0, 3)]), seen = new Set();
  let back = 0;
  for (let i = 0; i < 60 * 400 && !back; i++) {
    s.step(1 / 60, {});
    seen.add(s.run.line);
    assert.ok(s.run.off < 3.4, `put out of ${solid.lines[s.run.line].name} at ${s.at.map((v) => v.toFixed(1))}`);
    if (seen.size === 3 && s.run.line === 0) back = i / 60;
  }
  assert.ok(back > 60, 'never came round');
  console.log(`round the ring in ${back.toFixed(0)} s`);
});

test('every door lets one through', { skip: !made }, () => {
  const solid = deep().solid, shut = [];
  for (const h of deep().facts.homes) for (const d of h.doors) {
    const s = new Swimmer(solid, d.at.map((v, i) => v + d.way[i] * 0.75));
    s.solid = { off: (p) => solid.off(p), out: (p) => solid.out(p), runs: () => ({ flow: [0, 0, 0], off: 9, line: 0 }), bell: () => null };
    for (let i = 0; i < 60 * 5; i++) s.step(1 / 60, { ahead: 1, yaw: Math.atan2(-d.way[0], -d.way[2]), pitch: Math.asin(-d.way[1]) });
    const through = d.at.reduce((n, v, i) => n + (v - s.at[i]) * d.way[i], 0);
    if (through < 0.4) shut.push(`${h.kind}, ${h.who}: ${through.toFixed(2)} m`);
  }
  assert.deepEqual(shut, []);
});

test('nobody is ever inside the rock, and a bell holds one at its water', { skip: !made }, () => {
  const solid = deep().solid, b = deep().facts.bells[0], s = new Swimmer(solid, [b.at[0], b.at[1] - 1.2, b.at[2]]);
  for (let i = 0; i < 300; i++) {
    s.step(1 / 60, { up: 1 });
    assert.ok(solid.off(s.at) > Wide - 0.12);
  }
  assert.ok(s.dry && Math.abs(s.at[1] - b.at[1] - 0.62) < 0.25, `${s.at}`);
});

test('the page keeps within its size', { skip: !made }, () => {
  const files = readdirSync(out, { recursive: true }).map((f) => join(out, f)).filter((f) => statSync(f).isFile()), sizes = files.map((f) => statSync(f).size);
  assert.ok(files.length <= 250 && Math.max(...sizes) <= 940000 && sizes.reduce((a, b) => a + b) < 45e6);
});
