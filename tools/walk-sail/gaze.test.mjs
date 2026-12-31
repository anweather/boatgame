// The view and the walk for thumbs (page/gaze.js): how far a drag turns, what the walking thumb steers, and that one stops before somebody, walks past if one means to, and is never turned against one's thumb.
import assert from 'node:assert/strict';
import { test } from 'node:test';
import { around, Gaze, reach, Stops } from './page/gaze.js';

const someone = { id: 'loth', at: [0, 12], head: [0, 1.4, 12] };

function walker({ yaw = 0, pitch = 0, all = [someone] } = {}) {
  const state = { yaw, pitch, stick: null, look: null, ahead: 0, aside: 0 }, g = new Gaze(state, { people: () => all, wide: () => 390 }), at = [0, 0, 0], goes = (seconds, ahead, aside = 0, until = () => false) => {
    state.stick ??= { id: 3 };
    for (let i = 0; i < seconds * 30 && !until(); i++) {
      Object.assign(state, { ahead, aside });
      g.step(1 / 30, { at, eye: [at[0], 1.6, at[2]] });
      const s = Math.sin(state.yaw), c = Math.cos(state.yaw), [vx, vz] = g.halts((aside * c + ahead * s) * 1.4, (ahead * c - aside * s) * 1.4, false, 1 / 30);
      at[0] += vx / 30;
      at[2] += vz / 30;
    }
  };
  return { state, g, at, goes, far: () => Math.hypot(at[0] - someone.at[0], at[2] - someone.at[1]) };
}

test('a slow drag aims and a quick one turns round', () => {
  assert.ok(reach(100) * 40 <= 0.2);
  const w = walker();
  for (let i = 0; i < 12; i++) w.g.turns(14, 0, 16);
  assert.ok(w.state.yaw > 1.4 && w.state.yaw < 2.4, `${w.state.yaw}`);
});

test('a thumb at the picture\'s edge goes on turning, and stops when it is lifted or goes back', () => {
  const w = walker({ all: [] }), step = () => w.g.step(1, { at: w.at });
  w.state.look = {};
  w.g.turns(60, 0, 100, 375, 300);
  const was = w.state.yaw;
  step();
  assert.ok(w.state.yaw - was > 1);
  w.g.turns(-30, 0, 100, 345, 300);
  const now = w.state.yaw;
  step();
  assert.equal(w.state.yaw, now);
});

test('whoever walks about towards somebody comes to stand before them and looks at them', () => {
  for (const yaw of [-0.3, 0, 0.3]) {
    const w = walker({ yaw });
    w.goes(8.4, 1);
    assert.ok(w.far() > Stops - 0.2 && w.far() < Stops + 0.7, `${yaw}: ${w.far()}`);
    assert.ok(Math.abs(around(Math.atan2(-w.at[0], 12 - w.at[2]) - w.state.yaw)) < 0.12);
  }
});

test('whoever has stopped before somebody stays there while the thumb rests, and does not slide round them', () => {
  const w = walker({ yaw: 0.25 });
  w.goes(9, 1, 0, () => w.far() < 2.1);
  const was = [...w.at];
  w.goes(1.2, 1, 0.1);
  assert.ok(Math.hypot(w.at[0] - was[0], w.at[2] - was[2]) < 0.3, `${was} to ${w.at}`);
});

test('a thumb that stays goes on past them, and is not turned back', () => {
  const w = walker();
  w.goes(18, 1);
  assert.ok(w.at[2] > 14, `${w.at}`);
});

test('a look away is never taken back', () => {
  const w = walker({ yaw: 0.2 });
  w.goes(1, 1);
  w.state.look = {};
  for (let i = 0; i < 10; i++) w.g.turns(12, 0, 16, 300, 200), w.goes(1 / 30, 1);
  w.state.look = null;
  const { yaw } = w.state;
  w.goes(3, 1);
  assert.ok(Math.abs(w.state.yaw - yaw) < 0.02, `${yaw} to ${w.state.yaw}`);
});

test('nobody is turned who stands still, or walks another way', () => {
  const w = walker({ yaw: 0.4 });
  for (let i = 0; i < 90; i++) w.g.step(1 / 30, { at: w.at });
  assert.equal(w.state.yaw, 0.4);
  const o = walker({ yaw: 1.2 });
  o.goes(3, 1);
  assert.equal(o.state.yaw, 1.2);
});

test('one thumb alone steers, and brings a view left in the sky level', () => {
  const w = walker({ all: [], pitch: 1 });
  w.goes(1.2, 0.6, 0.8);
  assert.ok(w.state.yaw > 1 && w.state.yaw < 2, `${w.state.yaw}`);
  w.goes(4, 1);
  assert.ok(w.state.pitch < 0.35, `${w.state.pitch}`);
});
