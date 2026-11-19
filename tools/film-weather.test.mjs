// Tests of film-weather.mjs's command line and the C# it sends.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { parse, holdWeather, film, ffmpegArgs } from './lib/film-weather.mjs';

test('the defaults film the raft in a gale for 12 s at 30 frames a second', () => {
  const o = parse(['a.mp4']);
  assert.equal(o.out, 'a.mp4');
  assert.equal(o.count, 360);
  assert.deepEqual(o.raft, [-700, -700]);
  assert.equal(o.at, null);
  assert.equal(o.settle, 45);
  assert.match(holdWeather(o), /aboard = true/);
  assert.match(holdWeather(o), /Log raft/);
  assert.match(film(o, 'x'), /BoatCamera/);
});

test('a still place leaves the raft where it is and turns the camera', () => {
  const o = parse(['b.mp4', '--at', '0,6,300', '--yaw', '200', '--turn', '6', '--seconds', '2', '--fps', '24']);
  assert.equal(o.raft, null);
  assert.equal(o.settle, 5);
  assert.equal(o.count, 48);
  assert.match(holdWeather(o), /at = new UnityEngine.Vector3\(0f, 6f, 300f\), yaw = 200f/);
  assert.doesNotMatch(holdWeather(o), /Log raft/);
  assert.match(film(o, 'x'), /turn\(0\.25f\)/);
  assert.ok(ffmpegArgs(o, 'd', 'b.mp4').includes('24'));
});

test('a bad option is refused', () => {
  assert.throws(() => parse(['c.mp4', '--wind']), /wants a value/);
  assert.throws(() => parse(['c.mp4', '--at', '1,2']), /3 numbers/);
  assert.throws(() => parse(['c.mp4', '--colour', 'red']), /no such option/);
  assert.throws(() => parse([]), /name the film/);
});
