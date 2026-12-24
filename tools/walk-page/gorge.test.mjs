// The gorge as it was sent, walked by the page's own body with no browser: from the three white stones up the stream to the pool, round it and behind the falls to the map in the cave, back and up the ledge to the bridge; over the bridge by the game's own rule, where two planks are gone and one falls into deep water, or leaps and comes to the far side. And the page's painting of it is the game's own shaders as they stand now. Needs the made page; without it the walk is left out.
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { test } from 'node:test';
import { written } from './hlsl.mjs';
import { bodyIn, townOf } from './route.mjs';

const Up = [[719.4, 348.2], [717.6, 351.6], [716.1, 355.1], [714.7, 358.8], [713.1, 362.5], [711.7, 366.2], [710.8, 370.1], [710.1, 373.9], [709.4, 377.2], [709.6, 380.4], [710.5, 383.8], [712.1, 386.7], [714.6, 389.8], [717.2, 392.5], [720.0, 395.2], [722.8, 398.1], [725.7, 401.0], [728.6, 404.1], [730.9, 408.0], [731.4, 412.7], [730.0, 416.9], [728.0, 420.7], [725.8, 424.2], [723.4, 427.4], [721.3, 430.4], [720.6, 434.2], [720.5, 438.5], [720.2, 442.9], [719.6, 446.8], [719.0, 450.4], [717.8, 453.8], [716.4, 457.0], [715.1, 460.7], [713.9, 464.7], [712.4, 468.8], [709.9, 472.6], [706.5, 476.0], [701.9, 479.1], [695.6, 480.9], [689.4, 482.6], [685.3, 485.3], [682.6, 488.5], [680.4, 492.1], [678.9, 496.1], [678.1, 500.3], [677.5, 504.2], [676.6, 507.6], [675.6, 510.9], [675.3, 514.3], [676.7, 518.2], [681.3, 521.6], [682.9, 526.5], [684.4, 532.4], [683.9, 538.1], [682.9, 542.0], [681.9, 546.3], [679.8, 550.9], [677.5, 554.5], [675.4, 557.8], [673.2, 561.2], [671.1, 564.6], [667.9, 567.3], [664.4, 569.8], [662.1, 573.1], [659.8, 576.4], [657.6, 579.7], [655.3, 583.0], [653.0, 586.3], [650.9, 589.7], [648.8, 593.1], [646.6, 596.4], [644.7, 599.9]];
const Behind = [[641.3, 615.3], [641.5, 616.7], [641.5, 618.1], [641.3, 619.5], [640.9, 620.9], [640.4, 622.2], [639.6, 623.4], [638.7, 624.5], [637.7, 625.5], [636.1, 627.1], [633.5, 629.1], [629.9, 630.5], [626.4, 631.9], [624.0, 631.8]];
const Down = [[642.8, 603.5], [644.7, 599.9], [646.6, 596.4], [648.8, 593.1], [650.9, 589.7], [653.0, 586.3], [655.3, 583.0], [657.6, 579.7], [659.8, 576.4], [662.1, 573.1], [664.4, 569.8], [667.9, 567.3], [671.1, 564.6], [673.2, 561.2]];
const Ledge = [[667.9, 570.9], [666.2, 573.4], [664.5, 575.8], [662.6, 578.2], [661.0, 580.7], [659.3, 583.2], [657.7, 585.7], [656.2, 588.3], [654.7, 590.9], [653.3, 593.6], [652.0, 596.3], [650.8, 599.1], [649.5, 601.8], [648.2, 604.5], [646.8, 607.2], [645.2, 609.8], [646.0, 610.3], [647.7, 607.8], [649.4, 605.3], [650.9, 602.7], [652.4, 600.1], [653.9, 597.5], [655.4, 594.9], [657.0, 592.4], [658.8, 589.9], [660.6, 587.6], [662.6, 585.2], [664.5, 582.9], [666.3, 580.5], [668.1, 578.1], [669.8, 575.6], [671.4, 573.1], [673.2, 570.7], [675.2, 568.4], [677.0, 566.0], [678.9, 563.7], [681, 561.4], [683.0, 559.2], [685.0, 556.8], [687.2, 553.6]];
const town = await townOf('the-gorge'), skip = town ? false : 'the page is not made', Part = 1 / 30;

function walker() {
  const { gorge } = town, body = bodyIn(town), solid = body.ready;
  let clock = 100;
  gorge.on = null;
  body.steps = (vx = 0, vz = 0, leaps = false) => {
    solid();
    gorge.hangs((clock += Part), [body.at], Part);
    body.water = gorge.water(body.at[0], body.at[2]) ?? 0;
    if (!gorge.walks(Part, vx, vz, leaps, body)) body.step(Part, vx * Part, vz * Part, leaps);
  };
  body.goes = (list, within = 1.1) => {
    for (const [x, z] of list) {
      let left = 14 * 30;
      for (let far; (far = Math.hypot(x - body.at[0], z - body.at[2])) > within; left--) {
        assert.ok(left > 0, `held up at ${body.at.map((v) => v.toFixed(1))} on the way to ${x}, ${z}`);
        body.steps(((x - body.at[0]) / far) * 1.4, ((z - body.at[2]) / far) * 1.4);
        assert.ok(!body.swims, `swims at ${body.at.map((v) => v.toFixed(1))}`);
      }
    }
  };
  return body;
}

test('from the beach to the map in the cave, and up the ledge to the bridge', { skip }, () => {
  const { gorge } = town, body = walker(), { slab, bridge } = gorge.said;
  body.goes(Up);
  body.goes(Behind);
  assert.ok(Math.hypot(body.at[0] - slab[0], body.at[2] - slab[2]) < 4.5, `${body.at} is by the slab ${slab}`);
  body.goes([...Behind].reverse());
  body.goes(Down);
  body.goes(Ledge);
  assert.ok(Math.hypot(...body.at.map((v, i) => v - bridge.a[i])) < 6, `${body.at} is by the bridge ${bridge.a}`);
});

test('the bridge gives and swings; one falls through the gap into the pool, or leaps it', { skip }, () => {
  const { gorge } = town, { a, b } = gorge.said.bridge, long = Math.hypot(b[0] - a[0], b[2] - a[2]), way = [(b[0] - a[0]) / long, (b[2] - a[2]) / long];
  for (const leaps of [false, true]) {
    const body = walker(), gap = gorge.bridge.gone * 0.34;
    body.at = [a[0] + way[0] * 1.5, a[1], a[2] + way[1] * 1.5];
    let most = 0, gave = 0, was = false;
    for (let i = 0; i < 1500 && !(was && !gorge.on); i++) {
      const on = gorge.on;
      if (on) [was, most, gave] = [true, Math.max(most, Math.abs(gorge.bridge.Pose.swing1)), Math.min(gave, gorge.bridge.Pose.give1)];
      body.steps(way[0] * 1.4, way[1] * 1.4, leaps && !!on && on.high === 0 && on.along > gap - 0.2 && on.along < gap);
    }
    assert.ok(most > 0.02 && gave < -0.1, `swings ${most}, gives ${gave}`);
    for (let i = 0; i < 300; i++) body.steps();
    if (leaps) assert.ok(Math.hypot(body.at[0] - b[0], body.at[2] - b[2]) < 3 && body.at[1] > b[1] - 1.5, `${body.at} is the far side ${b}`);
    else assert.ok(body.swims && body.at[1] < a[1] - 40, `${body.at} swims in the pool`);
  }
});

test('its rock is laid by the finer the nearer, within what a computer and a phone are held to', { skip }, () => {
  const { gorge } = town, [x, z] = Up.at(-1), eye = [x, 23, z], many = (reach) => gorge.picked(eye, reach).reduce((n, o) => n + o.c.tri.length / 3, 0);
  assert.ok(many([Infinity, 380, 120, 30]) < 400e3, 'a computer');
  assert.ok(many([Infinity, 170, 40, 11]) < 230e3, `a phone: ${many([Infinity, 170, 40, 11])}`);
});

test('the page paints it by the game\'s own shaders as they stand', () => {
  for (const which of ['gorge', 'homefall', 'leaf', 'floor']) assert.ok(readFileSync(new URL(`page/${which}shaders.js`, import.meta.url), 'utf8') === written(which), `${which}: node tools/walk-page/hlsl.mjs`);
});
