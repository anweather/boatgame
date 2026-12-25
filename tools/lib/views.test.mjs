import { test } from 'node:test';
import assert from 'node:assert/strict';
import { views, forced, held, flash, fog, worldKm } from './views.mjs';

const names = ['name', 'clock', 'hour', 'x', 'y', 'z', 'yaw', 'pitch', 'fov', 'weather'];

test('a held flash sits that far off that way, over the cloud base, and leaves the weather alone', () => {
  const [v] = views('a 2400 21 100 23 200 175 12 60 humidity=0.3,storm=8@90:0.9,flash=2@90', names);
  assert.equal(flash(v.weather, v), '(new UnityEngine.Vector3(2100.0f, SkyInScene.Handed.InScene.cloudBase + 600f, 200.0f), false, 1f)');
  assert.match(held(v.weather, v), /new WeatherCells.Local \{ humidity=0.3f \}/);
  assert.equal(forced(v.weather), 'null');
});

test('a bolt strikes, flash=off holds none, and no flash leaves the clock its own', () => {
  assert.match(flash('bolt=1@0', { x: 0, z: 0 }), /0\.0f, SkyInScene.Handed.InScene.cloudBase \+ 600f, 1000\.0f\), true, 1f\)$/);
  assert.equal(flash('humidity=0.3,flash=off', { x: 0, z: 0 }), '(UnityEngine.Vector3.zero, false, 0f)');
  assert.equal(forced('humidity=0.3,flash=off'), 'new WeatherCells.Local { humidity=0.3f }');
  assert.equal(flash('humidity=0.3', { x: 0, z: 0 }), 'null');
});

test('a fog part holds a fog and leaves the weather fields alone', () => {
  assert.equal(fog('fog=0.8,humidity=0.9'), 'new Fog.Amounts { fog = 0.8f }');
  assert.equal(fog('humidity=0.9'), 'null');
  assert.equal(forced('humidity=0.9,fog=0.8'), 'new WeatherCells.Local { humidity=0.9f }');
  assert.equal(forced('fog=1'), 'null');
});

test('a world part sets the radius in km, flat is 0, none the 600 km a new game gets (T27), and leaves the weather fields alone', () => {
  assert.equal(worldKm('humidity=0.25,world=600'), '600f');
  assert.equal(worldKm('world=0.5,humidity=0.25'), '0.5f');
  assert.equal(worldKm('humidity=0.25,world=flat'), '0f');
  assert.equal(worldKm('humidity=0.25'), 'WorldShapes.NewGameKm');
  assert.equal(forced('humidity=0.25,world=38'), 'new WeatherCells.Local { humidity=0.25f }');
  assert.equal(forced('world=flat'), 'null');
});
