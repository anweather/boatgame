// The day above the clouds as numbers (page/dayplan.js) held to what brief 405 asks of it: about five minutes, never a cut from one moment to the next, the eight moments in their hours and in their order, two long quiet stretches, three things said, a head that turns no further than a neck does, no two days alike and every day the same again by its number.
import assert from 'node:assert/strict';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { readFileSync } from 'node:fs';
import { test } from 'node:test';
import { dayAt, foldedAt, gazeAt, highOf, hourAtSecond, Long, looksAt, saidOn, sunAt } from './page/dayplan.js';
import { caw, parting, withSail } from './page/day.js';
import { Layer } from './page/cloudlayer.js';
import { Clouds } from './page/clouds.js';

const here = dirname(fileURLToPath(import.meta.url)), Days = Array.from({ length: 40 }, (_, i) => i * 7 + 1), seconds = (step = 0.5) => Array.from({ length: Math.floor(Long / step) + 1 }, (_, i) => i * step), when = (day, of, least = 0.5) => seconds().filter((s) => of(dayAt(day, s)) > least);

test('a day lasts about five minutes and its hour only goes forward, round to where it began', () => {
  assert.ok(Long > 270 && Long < 345);
  for (const s of seconds().slice(1)) assert.ok(hourAtSecond(s) > hourAtSecond(s - 0.5), `${s} s`);
  assert.ok(Math.abs(hourAtSecond(Long) - 24 - hourAtSecond(0)) < 1e-6);
});

test('the sun stands where the game\'s own does, turned to the page\'s west', () => {
  for (const [hour, high, from] of [[6, 0, 74], [7, 14.5, 78], [12, 75, 164], [17, 14.5, -110], [18, 0, -106]]) {
    const way = sunAt(hour);
    assert.ok(Math.abs(highOf(way) - high) < 1, `${hour}: ${highOf(way)}`);
    assert.ok(Math.abs((Math.atan2(way[0], way[2]) * 180) / Math.PI - from) < 1.5, `${hour}: ${(Math.atan2(way[0], way[2]) * 180) / Math.PI}`);
  }
});

test('nothing is cut: no part of the day jumps from one frame to the next, but for the storm\'s place in the white, where nobody sees it', () => {
  for (const day of Days.slice(0, 12)) for (const s of seconds(1 / 30).slice(1)) {
    const a = dayAt(day, s - 1 / 30), b = dayAt(day, s);
    for (const [name, u, v, most] of [['fog', a.fog, b.fog, 0.02], ['hole', a.hole.much, b.hole.much, 0.02], ['glory', a.glory, b.glory, 0.02], ['white', a.white, b.white, 0.02], ['hour', a.hour, b.hour, 0.02], ['light', a.t, b.t, 0.03]]) assert.ok(Math.abs(u - v) < most, `day ${day}, ${s.toFixed(2)} s: ${name} ${u} to ${v}`);
    if (a.storm.from !== b.storm.from) assert.ok(b.white > 0.97, `day ${day}: the storm moves at ${s} s in ${b.white} of white`);
    else assert.ok(Math.abs(a.storm.wide - b.storm.wide) < 6);
  }
  for (const s of seconds(1 / 30).slice(1)) for (const of of [gazeAt, looksAt]) of(s).forEach((v, k) => assert.ok(Math.abs(v - of(s - 1 / 30)[k]) < 0.022, `${of.name} ${s}`));
});

test('the moments come one after the other, each in its own light', () => {
  for (const day of Days) {
    const fog = when(day, (p) => (p.s < 150 ? p.fog : 0)), hole = when(day, (p) => p.hole.much), glory = when(day, (p) => p.glory), white = when(day, (p) => p.white, 0.9), storm = when(day, (p) => (p.white < 0.1 && p.s > 200 ? p.storm.wide / 2500 : 0), 0.9), flashes = when(day, (p) => p.storm.flashes, 0.3), first = [fog, hole, glory, white, storm, flashes].map((l) => l[0]);
    assert.deepEqual([...first].sort((a, b) => a - b), first, `day ${day}: ${first}`);
    assert.ok(white.length / 2 >= 9 && white.length / 2 < 16, `day ${day}: white for ${white.length / 2} s`);
    for (const s of glory) assert.ok(highOf(sunAt(hourAtSecond(s))) > 9 && highOf(sunAt(hourAtSecond(s))) < 20, `the sun stands at ${highOf(sunAt(hourAtSecond(s)))} for one's own shadow`);
    for (const s of flashes) assert.ok(highOf(sunAt(hourAtSecond(s))) < -4, `it flickers by day at ${s}`);
  }
});

test('nobody is led for long: twice there are twenty seconds in which only the clouds move', () => {
  for (const day of Days) {
    const busy = (s) => [saidOn(day).some(({ at }) => s >= at - 0.5 && s < at + 7), dayAt(day, s).fog > 0.5 && s < 150, dayAt(day, s).hole.much > 0.5, dayAt(day, s).glory > 0.1, dayAt(day, s).white > 0.05].some(Boolean);
    let run = 0;
    const runs = [];
    for (const s of seconds()) {
      if (!busy(s)) run += 0.5;
      else if (run) runs.push(run), (run = 0);
    }
    runs.push(run);
    assert.ok(runs.filter((r) => r >= 20).length >= 2, `day ${day}: ${runs}`);
  }
});

test('three things are said in a day, out of what the town already says, and never in the white', () => {
  const town = JSON.parse(readFileSync(join(here, 'page/talk-peak-crown.json'), 'utf8')).lines;
  for (const day of Days) {
    const said = saidOn(day);
    assert.equal(said.length, 3);
    for (const { at, text } of said) {
      assert.ok(town.includes(text), text);
      assert.ok(dayAt(day, at).white < 0.2, `day ${day}: ${at}`);
    }
  }
});

test('a day comes again by its number, and two days are two', () => {
  const key = (day) => JSON.stringify([60, 110, 180, 240, 300].map((s) => dayAt(day, s)).map(({ day: _, ...p }) => p)) + JSON.stringify(saidOn(day));
  assert.equal(key(5), key(5));
  assert.equal(new Set(Array.from({ length: 400 }, (_, i) => key(i))).size, 400);
});

test('lamps burn at night and not at noon, whichever way the hour is told', () => {
  assert.equal(foldedAt(12), 0);
  assert.equal(foldedAt(0), 2);
  assert.ok(foldedAt(18) > 1 && foldedAt(6) > 1);
  assert.equal(foldedAt(28.5), foldedAt(4.5));
});

test('the sail and the hole are laid into the clouds\' own layer, and the plain layer asks for neither hole', () => {
  assert.ok(withSail(Layer).includes('sailed(seen, d, t)'));
  assert.ok(!withSail(Layer).includes('parted('));
  assert.ok(parting(Layer).includes('c = parted(c, d);'));
});

test('a crow is a short rough call that ends in silence', () => {
  const d = caw(24000, 3), loud = (a, b) => Math.sqrt(d.slice(a, b).reduce((n, v) => n + v * v, 0) / (b - a));
  assert.ok(d.every((v) => Number.isFinite(v) && Math.abs(v) <= 0.5001));
  assert.ok(loud(2000, 5000) > 0.03 && loud(d.length - 200, d.length) < 0.01);
});

test('the moon keeps its size between two hours of the sky\'s own book', () => {
  const file = { still: {}, moves: [['_MoonDir', 4]], rows: Float32Array.from([1, 0, 0, 0.0192, 0, 1, 0, 0.0192]), wide: 4 }, at = Clouds.prototype.at.call({ light: { hours: [0, 12] }, file }, 6)._MoonDir;
  assert.ok(Math.abs(Math.hypot(at[0], at[1], at[2]) - 1) < 1e-6 && Math.abs(at[3] - 0.0192) < 1e-6);
});
