// Tests of film-weather.mjs's command line and the C# it sends.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { parse, holdWeather, bringStorm, film, ffmpegArgs, summary } from '../lib/film-weather.mjs';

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

test('--measure counts the spray and the wake once a second and sums them up', () => {
  const o = parse(['d.mp4', '--measure', '--seconds', '2']);
  assert.equal(o.measure, true);
  assert.match(film(o, 'x'), /_WakeTex/);
  assert.match(film(o, 'x'), /if \(i % 30 == 0\) measure\(i\);/);
  assert.doesNotMatch(film(parse(['e.mp4']), 'x'), /_WakeTex/);
  const lines = 'frame 0 specks 10 over0.3m 4 largest 0.90 streaks 100 wake 20.0 m2 reach 5.0 m wide 6.0 m ahead 10% speed 1.0\n'
    + 'frame 30 specks 30 over0.3m 2 largest 1.10 streaks 300 wake 40.0 m2 reach 7.0 m wide 8.0 m ahead 30% speed 1.2\n';
  assert.equal(summary(lines), "over 2 seconds: round specks 20 (over 0.3 m 3, the largest 1.10 m), streaks 200; the wake's foam 30.0 m2, reaching 6.0 m, 7.0 m wide (its area over its reach), 20% ahead of the raft");
});

test('--flash holds a flash that far off the eye that way for the whole film, then lets it go', () => {
  const o = parse(['e.mp4', '--at', '0,4,0', '--flash', '1.5@90']);
  assert.deepEqual(o.flash, [1.5, 90]);
  const code = film(o, 'x');
  assert.match(code, /Lightning\.Held = \(new UnityEngine\.Vector3\(eye\.x \+ 1500f, SkyInScene.Handed.InScene.cloudBase \+ 600f, eye\.z \+ [0-9.e-]+f\), false, 1f\);/);
  assert.match(code, /Lightning\.Held = null;/);
  assert.doesNotMatch(film(parse(['f.mp4']), 'x'), /Lightning\.Held/);
  assert.throws(() => parse(['g.mp4', '--flash', 'near']), /km>@<bearing/);
});

test('--fair films under a fair sky in place of the grey veil', () => {
  const o = parse(['out.mp4', '--fair', '--wind', '3']);
  assert.equal(o.fair, true);
  assert.match(holdWeather(o), /ViewWeather\.Fair\(3f, 0\.4f\)/);
  assert.doesNotMatch(holdWeather(parse(['out.mp4'])), /ViewWeather\.Fair/);
});

test('--met holds no weather and brings the seed\'s next storm over the raft after the settle', () => {
  const o = parse(['m.mp4', '--met', '420', '--seconds', '600', '--every', '30']);
  assert.equal(o.met, 420);
  assert.equal(o.count, 600);
  assert.doesNotMatch(holdWeather(o), /FrameMeter\.Set|ViewWeather|rb\.position/);
  assert.match(bringStorm(o), /WeatherAhead\.StormIn\(seed, at, 420f\)/);
  assert.match(bringStorm(o), /Storms\.HomeKm\] \+ p\[Storms\.HomeFadeKm\]/);
  assert.match(film(o, 'x'), /for \(int k = 1; k < 30; k\+\+\)/);
  assert.equal(ffmpegArgs(o, 'd', 'm.mp4')[4], '30');
  assert.throws(() => parse(['n.mp4', '--met', '60', '--at', '0,4,0']), /films from the raft/);
  assert.throws(() => parse(['n.mp4', '--every', '0']), /whole number/);
});

test('--met keeps the follow camera on the filmed boat, before the storm is brought and after the boat is moved', () => {
  const o = parse(['m.mp4', '--met', '420']);
  for (const code of [holdWeather(o), bringStorm(o)]) {
    assert.match(code, /h\.boats\[i\]\.name == "Log raft"\) h\.current = i;/);
    assert.match(code, /h\.overview\.enabled = true;/);
  }
  assert.doesNotMatch(holdWeather(o), /overview\.enabled = false/);
  assert.match(holdWeather(parse(['m.mp4', '--met', '420', '--deck'])), /h\.overview\.enabled = false;/);
  assert.match(bringStorm(parse(['m.mp4', '--met', '420', '--boat', 'Village canoe'])), /"Village canoe"\) h\.current = i;/);
});

test('--far stands the eye at the bow, held level and above the water, looking off the heading', () => {
  const o = parse(['f.mp4', '--far', '--yaw', '30', '--pitch', '2', '--turn', '6']);
  const code = film(o, 'x');
  assert.match(code, /hullMesh\.bounds\.max\.z - 0\.4f/);
  assert.match(code, /SeaInScene.Handed.InScene.HeightAt\(eye\) \+ 1\.2f/);
  assert.match(code, /float farYaw = 30f;/);
  assert.match(code, /turn\(0\.2f\)/);
  assert.match(code, /follow\.enabled = false/);
  assert.throws(() => parse(['g.mp4', '--far', '--deck']), /not both/);
  assert.throws(() => parse(['g.mp4', '--far', '--at', '0,4,0']), /films from the raft/);
});
