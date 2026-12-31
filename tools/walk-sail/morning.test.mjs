// The first ten minutes' rules as the page runs them: the raft made whole by hand, the mast tried too early, the squall that takes the mast of whoever keeps the sail and spares whoever lets it go, the oars; and the watcher's count. Left out, and said so, where there is no .NET.
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { join } from 'node:path';
import { test } from 'node:test';
import { pathToFileURL } from 'node:url';
import { hasNet } from '../walk-code/make.mjs';
import { begins, build, here, rules } from './make.mjs';
import { Day, atHour, hourOf, secondsAt } from './page/day.js';
import { Watched } from './page/watched.js';

const skip = hasNet() ? false : 'no .NET 8 on this machine: the first ten minutes\' rules are not turned', kept = (f) => JSON.parse(readFileSync(join(here, 'kept', f), 'utf8')), told = kept('begins.json'), crossing = kept('crossing.json');

const beach = async () => {
  const file = join(build, 'begins-tested.js');
  begins(file);
  const { Beach$ } = await import(pathToFileURL(file)), b = Beach$.make(told.laid, told.site[0], told.site[1], told.thick, told.length, told.mastForward, Float32Array.from(told.lie));
  b.groundAt = () => 0.6;
  b.mended = true;
  const at = (p, to, closes, holds) => {
    const d = to.map((v, k) => v - p[k]), l = Math.hypot(...d);
    b.Step(...p, ...d.map((v) => v / l), (Math.atan2(d[0], d[2]) * 180) / Math.PI, closes, holds, true, 0, 0.05);
  }, takes = (i) => {
    const { x, y, z } = b.things[i].at, p = [x, y + 1.4, z - 1];
    at(p, [x, y, z], true, true);
    assert.equal(b.held, i);
    return p;
  };
  return { b, at, takes };
};

test('two logs and then the mast make her whole; a mast brought first falls and is counted', { skip }, async () => {
  const { b, at, takes } = await beach(), [sx, sz] = told.site, by = [sx, 1.6, sz - 2.6], frame = [sx, 0, sz];
  assert.equal(b.raft.LogsPlaced, 4);
  takes(2);
  at(by, frame, false, true);
  assert.equal(b.lays, false, 'the frame offered the mast a place among the gaps');
  at(by, frame, false, false);
  assert.equal(b.tooEarly, 1);
  for (let i = 0; i < 60; i++) at(by, frame, false, false);
  assert.equal(b.things[2].falls, false, 'it never came to lie');
  for (const i of [0, 1, 2]) {
    takes(i);
    at(by, frame, false, true);
    assert.equal(b.lays, true);
    at(by, frame, false, false);
    assert.equal(b.held, -1);
  }
  assert.ok(b.Whole);
});

test('a log let go on the way lies on the ground there', { skip }, async () => {
  const { b, at, takes } = await beach(), p = takes(0), far = [p[0] - 6, 2.2, p[2] - 6];
  at(far, [far[0], 1, far[2] + 5], false, true);
  at(far, [far[0], 1, far[2] + 5], false, false);
  for (let i = 0; i < 60; i++) at(far, [far[0], 1, far[2] + 5], false, false);
  const { x, y } = b.things[0].at;
  assert.ok(Math.abs(x - far[0]) < 0.3 && y > 0.6 && y < 0.85, `it lies at ${x}, ${y}`);
  assert.equal(b.raft.LogsPlaced, 4);
});

test('the squall takes the mast of whoever keeps the sail, spares whoever took it down in time or let it go, and the oars bring her on', { skip }, async () => {
  const file = join(build, 'squall-tested.js');
  rules(file);
  const { Aboard$ } = await import(pathToFileURL(file)), { told: t, home } = crossing, [hx, hz] = home.dockHead, sails = (keeps, lowers = null) => {
    const a = Aboard$.make(Float32Array.from(t)), she = a.she, far = () => Math.hypot(she.boat.body.position.x - hx, she.boat.body.position.z - hz);
    a.Squalls(hx, hz);
    a.Stands(0, true, 0.6, -1.4, true);
    a.Holds(true);
    const k = 185 / Math.hypot(t[10] - hx, t[11] - hz);
    she.Put(hx + (t[10] - hx) * k, hz + (t[11] - hz) * k, t[12]);
    let broke = null, seen = null;
    for (let i = 0; i < 75 * 20; i++) {
      a.Pass(0.05, i * 0.05);
      a.squall.Say(she);
      if (!keeps && a.squall.said[1] > -2 && a.squall.said[0]) a.Holds(false);
      const { said } = a.squall;
      if (said[0] && said[1] > -100) seen ??= said[1];
      if (lowers !== null && said[0] && said[1] > lowers) she.furled = true;
      if (broke === null && she.boat.step.MastBroken) broke = a.squall.said[1];
      if (broke !== null) break;
    }
    return { a, she, broke, far, seen };
  };
  assert.equal(sails(false).broke, null, 'the mast of a sail let go broke');
  const down = sails(true, -8);
  assert.equal(down.broke, null, 'the mast broke though the sail was down');
  assert.ok(down.seen < -29, `it was seen only ${-down.seen} s before it struck`);
  assert.notEqual(sails(true, 1).broke, null, 'a sail taken down too late saved the mast');
  const { a, she, broke, far } = sails(true);
  assert.ok(broke > 0 && broke < 4.5, `it broke ${broke} s after the squall struck`);
  she.boat.body.velocity.x = she.boat.body.velocity.z = 0;
  const was = far();
  a.Stands(0, true, 0, -0.45, false);
  a.Rows(1, 0);
  for (let i = 0; i < 20 * 20; i++) a.Pass(0.05, i * 0.05);
  assert.ok(was - far() > 8, `twenty seconds at the oars brought her ${(was - far()).toFixed(1)} m nearer`);
});

test('a thumb that says where to brings her the last 120 m in a minute and a half, whichever way she lies', { skip }, async () => {
  const { Aboard$ } = await import(pathToFileURL(join(build, 'squall-tested.js'))), { told: t, home } = crossing, [hx, hz] = home.dockHead, l = Math.hypot(t[10] - hx, t[11] - hz), way = (Math.atan2(hx - t[10], hz - t[11]) * 180) / Math.PI;
  for (const off of [0, 100, 180]) {
    const a = Aboard$.make(Float32Array.from(t)), { she } = a;
    a.Stands(0, true, 0, -0.45, false);
    she.boat.step.BreakMast();
    she.Put(hx + ((t[10] - hx) * 120) / l, hz + ((t[11] - hz) * 120) / l, way + off);
    let took = 0;
    for (; took < 90 && Math.hypot(she.boat.body.position.x - hx, she.boat.body.position.z - hz) > 6; took += 0.1) {
      const { position: at } = she.boat.body, clumsy = 25 * Math.sin(took * 0.9);
      a.RowsTo((Math.atan2(hx - at.x, hz - at.z) * 180) / Math.PI + clumsy, 0.9);
      a.Pass(0.1, took);
    }
    assert.ok(took < 90, `lying ${off} degrees off she was not there after 90 s`);
  }
});

test('a page that follows takes the sail down by the word of the one that sails her, and she can be rowed under it', { skip }, async () => {
  const { Aboard$ } = await import(pathToFileURL(join(build, 'squall-tested.js'))), make = () => Aboard$.make(Float32Array.from(crossing.told)), sails = make(), follows = make();
  sails.she.furled = true;
  follows.Follows(true);
  assert.ok(follows.Hears(sails.Word(), 0));
  for (let i = 0; i < 60; i++) follows.Pass(0.05, i * 0.05), sails.Pass(0.05, i * 0.05);
  assert.ok(follows.she.furled && follows.she.Low && sails.she.Low);
  const { she } = sails, { x, z } = she.boat.body.position, up = crossing.told.slice(3, 5).map((v) => -v), yaw = (Math.atan2(up[0], up[1]) * 180) / Math.PI;
  sails.Stands(0, true, 0, -0.45, false);
  for (let i = 0; i < 30 * 20; i++) sails.RowsTo(yaw, 1), sails.Pass(0.05, 3 + i * 0.05);
  const gone = (she.boat.body.position.x - x) * up[0] + (she.boat.body.position.z - z) * up[1];
  assert.ok(gone > 12, `half a minute at the oars brought her ${gone.toFixed(1)} m against the wind`);
});

test('one sees under the middle of the sail, and its clews stay low', { skip }, async () => {
  const { Aboard$ } = await import(pathToFileURL(join(build, 'squall-tested.js'))), a = Aboard$.make(Float32Array.from(crossing.told)), foot = (i) => a.said[32 + i * 3 + 1];
  a.Say(0.05);
  assert.ok(foot(12) > 1.9, `the foot's middle hangs ${foot(12)} m over the logs`);
  assert.ok(foot(0) < 0.6 && foot(24) < 0.6);
});

test('a small gust comes first, shoves her and breaks nothing; before the squall strikes the wind drops', { skip }, async () => {
  const { Aboard$ } = await import(pathToFileURL(join(build, 'squall-tested.js'))), { told: t, home } = crossing, [hx, hz] = home.dockHead;
  for (const k of [250, 244]) {
    const a = Aboard$.make(Float32Array.from(t)), she = a.she, l = Math.hypot(t[10] - hx, t[11] - hz), breeze = she.weather.windStrength, blows = { patch: 0, lull: 9 };
    a.Squalls(hx, hz);
    a.Stands(0, true, 0.6, -1.4, true);
    a.Holds(true);
    she.Put(hx + ((t[10] - hx) * k) / l, hz + ((t[11] - hz) * k) / l, t[12]);
    let first = 0;
    for (let i = 0; i < 150 * 20; i++) {
      a.Pass(0.05, i * 0.05);
      a.squall.Say(she);
      const s = a.squall.said;
      if (s[0] && s[1] < -99) {
        first ||= s[13];
        blows.patch = Math.max(blows.patch, she.weather.windStrength / breeze);
        assert.equal(s[12], 0);
        assert.equal(she.boat.step.MastBroken, false, 'the small gust took the mast');
      } else if (s[0] && s[1] < 0) blows.lull = Math.min(blows.lull, she.weather.windStrength / breeze);
      else if (s[0]) break;
    }
    assert.ok(first < -4, `it was told ${first} s before it came`);
    assert.ok(blows.patch > 1.6 && blows.lull < 0.35, JSON.stringify(blows));
  }
});

test('a page that follows loses her mast by the word of the one that sails her', { skip }, async () => {
  const { Aboard$ } = await import(pathToFileURL(join(build, 'squall-tested.js'))), make = () => Aboard$.make(Float32Array.from(crossing.told)), sails = make(), follows = make();
  sails.she.boat.step.BreakMast();
  follows.Follows(true);
  assert.ok(follows.Hears(sails.Word(), 0));
  follows.Pass(0.05, 0.05);
  assert.equal(follows.she.boat.step.MastBroken, true);
});

test('the day goes on by the cay\'s own hours, and never past dusk', () => {
  assert.equal(hourOf(0), 7);
  assert.ok(Math.abs(hourOf(9 * 60) - 17.8) < 0.11);
  assert.equal(hourOf(1e5), 19.4);
  for (let h = 7, was = -1; h <= 19.4; h += 0.1) {
    assert.ok(atHour(h) > was);
    was = atHour(h);
  }
});

test('a party has one day: whoever is behind goes over to the furthest, whoever comes new is there at once, and nobody goes back', () => {
  const ann = new Day(), eve = new Day();
  ann.begins(520);
  eve.step(1);
  eve.hears(ann.gone);
  assert.equal(eve.gone, 520);
  ann.gone = 700;
  eve.hears(ann.gone);
  assert.equal(eve.gone, 520);
  for (let i = 0; i < 400; i++) {
    for (const d of [eve, ann]) d.step(0.05);
    if (i % 5 === 0) eve.hears(Math.round(ann.gone)), ann.hears(Math.round(eve.gone));
  }
  assert.ok(Math.abs(eve.gone - ann.gone) < 4 && Math.abs(ann.gone - 720) < 1, `${eve.gone} and ${ann.gone}`);
});

test('the seconds of a light are found again from it', () => {
  for (const gone of [0, 90, 300, 520, 600]) assert.ok(Math.abs(secondsAt(atHour(hourOf(gone))) - gone) < 6, `${gone}: ${secondsAt(atHour(hourOf(gone)))}`);
});

test('standing still is counted from twenty seconds on, and doing something new ends it', () => {
  const w = new Watched();
  for (let i = 0; i < 100; i++) w.step(0.1, [i * 0.1, 0], 'walking');
  assert.equal(w.stood.length, 0);
  for (let i = 0; i < 300; i++) w.step(0.1, [10, 0], 'before the frame');
  w.did('log');
  for (let i = 0; i < 100; i++) w.step(0.1, [10, 0], 'before the frame');
  assert.equal(w.stood.length, 1);
  assert.ok(Math.abs(w.stood[0].long - 30) < 1.2);
  assert.equal(w.did('log'), false);
});
