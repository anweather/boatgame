// The speed pieces' timing tool: it reads the game's line, every switch it uses is the game's and only of the picture, and each piece is taken back by itself.
import test from 'node:test';
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { pieces, runs, timesOf } from './speed-pieces.mjs';

const world = (name) => readFileSync(new URL(`../../../unity/Assets/Boat/Scripts/World/${name}`, import.meta.url), 'utf8');

test('the line the game says is read', () => {
  const line = 'see 1: FPS village: 58 frames a second, middle 17.1 ms, one in a hundred over 20.0 ms, the worst 31.0 ms, at 2560x1440, hour 10.5; the main thread 6.1 ms, the render thread 7.2 ms, the graphics card 16.2 ms';
  assert.deepEqual(timesOf(line), { place: 'village', frames: '58', card: '16.2', render: '7.2', main: '6.1' });
  assert.equal(timesOf('the isle stands'), null);
});

test('each piece has a switch of the game that changes the world for nobody', () => {
  const lines = world('CommandLine.cs'), same = world('SameWorld.cs'), host = same.slice(0, same.indexOf('TheHosts'));
  for (const [, flag] of pieces) {
    assert.ok(lines.includes(`new("${flag}"`), flag);
    assert.ok((same.includes(`"${flag.slice(1)}"`) || lines.includes(`new("${flag}", "measure"`)) && !host.includes(`"${flag.slice(1)}"`), flag);
  }
});

test('one at a time, then all, and the first again', () => {
  const all = runs();
  assert.equal(all.length, pieces.length + 3);
  assert.deepEqual(all.slice(1, -2).map((r) => r[1].length), pieces.map(() => 1));
  assert.equal(all.at(-2)[1].length, pieces.length);
  assert.deepEqual([all[0][1], all.at(-1)[1]], [[], []]);
});
