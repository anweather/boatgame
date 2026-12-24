// The page's rules held to the game's (brief 421): its wind is CutWind's at four hundred places; a raft sails through with the wind along the cut, is put out again against it, and rows through when it is still; a body walks from the beach to the wedged stone and to the top, and no further up a wall. Needs tools/cut-page/build (make.mjs); left out where it is not made.
import assert from 'node:assert/strict';
import { existsSync, readFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import test from 'node:test';
import { fileURLToPath } from 'node:url';
import { isleOf, raftFits, sailed, walked, windOf } from './page/sums.js';
import { voyageOf } from './page/voyage.js';

const here = dirname(fileURLToPath(import.meta.url));
for (const name of ['red', 'honey']) {
  const folder = join(here, 'build', name), skip = existsSync(join(folder, 'isle.bin')) ? false : 'the island is not made: node tools/cut-page/make.mjs', facts = skip ? null : JSON.parse(readFileSync(join(folder, 'isle.json'), 'utf8')), bin = skip ? null : readFileSync(join(folder, 'isle.bin'));
  const isle = skip ? null : isleOf(facts, bin.buffer.slice(bin.byteOffset, bin.byteOffset + bin.length)), wind = skip ? null : windOf(isle);

  test(`${name}: the wind and the swell are the game's`, { skip }, () => {
    for (const [x, z, wx, wz, now, gx, gz, dark, swell] of facts.asked) {
      const [ax, az] = wind.at(x, z, [wx, wz], now), said = `at ${x}, ${z} in ${wx}, ${wz} at ${now}`;
      assert.ok(Math.hypot(ax - gx, az - gz) < 0.15, `${said}: ${ax}, ${az} and not ${gx}, ${gz}`);
      assert.ok(Math.abs(wind.fallen(isle.inCut(x, z)[1], [wx, wz], now).dark - dark) < 0.02, said);
      assert.ok(Math.abs(wind.swell(x, z, [wx, wz]) - swell) < 0.03, said);
    }
  });

  const goes = (from, open, sail, seconds) => {
    let [x, z] = isle.at(isle.mid(from), from), raft = { x, z, yaw: 0, vx: 0, vz: 0, sail };
    const aims = -Math.sign(from), dt = 0.1, along = Math.atan2(facts.along[0] * aims, facts.along[1] * aims);
    raft.yaw = along;
    assert.ok(raftFits(isle, raft), 'she does not fit where she begins');
    for (let t = 0; t < seconds; t += dt) {
      const [u, v] = isle.inCut(raft.x, raft.z), ahead = v + aims * 26, [ax, az] = isle.at(isle.mid(ahead), ahead), want = Math.atan2(ax - raft.x, az - raft.z), off = Math.atan2(Math.sin(want - raft.yaw), Math.cos(want - raft.yaw));
      raft = sailed(isle, wind, raft, { row: sail ? 0 : 1, turn: Math.max(-1, Math.min(1, off * 3)) }, open, t, dt);
      if (Math.abs(v) > isle.longHalf + 45) return { v, t };
    }
    return { v: isle.inCut(raft.x, raft.z)[1], t: seconds };
  };

  test(`${name}: with the wind one sails through, against it one is put out, in a still cut one rows`, { skip }, () => {
    const L = isle.longHalf, along = (s) => facts.along.map((x) => x * s), through = goes(-L - 25, along(2.5), true, 900), against = goes(-L + 70, along(-2.6), false, 900), still = goes(-L - 25, facts.across.map((x) => x * 1.4), false, 2400);
    assert.ok(through.v > L, `she ends at ${through.v}`);
    assert.ok(against.v < -L, `she ends at ${against.v}`);
    assert.ok(still.v > L, `she ends at ${still.v}`);
  });

  test(`${name}: the voyage begins where the island is whole, shows its daylight, and ends in the evening on the far side`, { skip }, () => {
    const way = voyageOf(isle), dt = 0.1;
    let raft = { x: way.begins[0], z: way.begins[1], yaw: Math.atan2(...way.sets), vx: 0, vz: 0, sail: true }, at = way.begun(), t = 0, opensAt = 0, shutsAt = 0;
    assert.ok(raftFits(isle, raft));
    assert.ok(!way.opened(raft.x, raft.z), 'one sees through it from the start');
    for (; t < 1500 && at.stage !== 'out'; t += dt) {
      at = way.goes(at, raft.x, raft.z, t);
      const [, v] = isle.inCut(raft.x, raft.z), ahead = v + way.enters * 26, aim = at.stage === 'along' ? way.turnsIn.map((x, k) => x + 90 * way.sets[k]) : v * way.enters < -isle.longHalf - 30 ? way.mouth : isle.at(isle.mid(ahead), ahead), off = Math.atan2(aim[0] - raft.x, aim[1] - raft.z) - raft.yaw;
      raft = sailed(isle, wind, raft, { row: 0, turn: Math.max(-1, Math.min(1, 3 * Math.atan2(Math.sin(off), Math.cos(off)))) }, way.wind(at, t), t, dt);
      if (!opensAt && way.opened(raft.x, raft.z)) opensAt = t;
      if (at.stage === 'in' && !shutsAt) shutsAt = t;
    }
    console.log(`${name}: daylight after ${opensAt.toFixed(0)} s, she turns in at ${shutsAt.toFixed(0)} s, through at ${t.toFixed(0)} s`);
    assert.equal(at.stage, 'out', `she is at ${isle.inCut(raft.x, raft.z).map(Math.round)}`);
    assert.ok(shutsAt - opensAt > 18, `daylight for ${shutsAt - opensAt} s`);
    assert.ok(opensAt > 40 && opensAt < 220, `daylight after ${opensAt} s`);
    assert.ok(way.hour(at) > 0.8);
    for (let v = -isle.longHalf; v < isle.longHalf; v += 40)
      for (let s = 0; s < 80; s += 0.5) {
        const g = way.gust(s, v);
        if (g.felt > 0.5) assert.ok(Math.abs(g.v - v) < 40, 'a gust felt where none is seen');
      }
  });

  test(`${name}: a body walks from the beach to the stone and to the top`, { skip }, () => {
    let body = { x: facts.beach[0], z: facts.beach[1], y: isle.stood(...facts.beach), up: 0, down: true, yaw: 0, swims: false };
    const to = (goals, near) => {
      for (const [gx, gz] of goals) {
        let t = 0;
        while (Math.hypot(gx - body.x, gz - body.z) > near && t < 90) {
          body = walked(isle, { ...body, yaw: Math.atan2(gx - body.x, gz - body.z) }, { x: 0, z: 1 }, 0.04);
          t += 0.04;
        }
        assert.ok(t < 90, `stuck at ${body.x.toFixed(0)}, ${body.z.toFixed(0)}, ${body.y.toFixed(1)} m up, on the way to ${gx}, ${gz}`);
      }
    };
    const way = facts.ravine, cleft = way.reduce((b, p, k) => (Math.hypot(p[0] - facts.turning[0], p[1] - facts.turning[1]) < Math.hypot(way[b][0] - facts.turning[0], way[b][1] - facts.turning[1]) ? k : b), 0);
    to(way.slice(0, cleft + 1), 2.5);
    const back = [body.x, body.z];
    to([facts.turning, [facts.stone[0], facts.stone[2]]], 1.5);
    assert.ok(Math.abs(body.y - facts.stoneHigh) < 1.5, `on the stone at ${body.y}`);
    to([facts.turning, back, ...way.slice(cleft + 1)], 2.5);
    assert.ok(body.y > 0.75 * facts.high_, `at the top ${body.y}`);
  });
}
