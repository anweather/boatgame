// The ways from home to the town in the caps, to the Smoking Mountain and to the White Salt City, by the page's own rules: it takes three to five minutes and the cay is still reached with the same wind; the wind then blows home; a caps' leg is believed over the line; the lamp line comes down while it is hauled, runs up slowly, and takes a lantern only while it is low; the small furnace is one go for two and one or two for one alone; the salt barges lead there and back and none is ever far; and the long saw takes a slab off in one beat for two, twice as long for one.
import assert from 'node:assert/strict';
import { existsSync, readFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { test } from 'node:test';
import { Caps, frameOf, isFire, isLamp, isSalt, Moored, Mountain, piles, Ports, Salt } from './page/ports.js';
import { Frame, turnedTo } from './page/frames.js';
import { Thumbs } from './page/thumbs.js';
import { Wish } from './page/wish.js';

const here = dirname(fileURLToPath(import.meta.url)), made = join(here, 'out/sails.js'), skip = existsSync(made) ? false : 'make the page first: node tools/walk-sail/make.mjs', told = JSON.parse(readFileSync(join(here, 'kept/crossing.json'), 'utf8')), dock = told.home.dockHead, cay = told.told.slice(10, 12);
const Head = Ports[Caps].head, Hill = Ports[Mountain].head, White = Ports[Salt].head, capsFrame = () => frameOf(Caps);
const around = (a) => Math.atan2(Math.sin(a), Math.cos(a)), far = (a, [x, z]) => Math.hypot(a.said[0] - x, a.said[2] - z);

async function out(from = dock, leg = 1) {
  const { Aboard$ } = await import('./out/sails.js'), a = Aboard$.make(Float32Array.from(told.told)), { she } = a;
  she.Lies(...cay.map(Math.fround), ...dock.map(Math.fround));
  for (const { head } of Object.values(Ports)) she.Further(...head.map(Math.fround));
  she.boat.time = 40;
  she.Begins(leg);
  she.Put(from[0] + told.home.seaWay[0] * 6 * (from === dock ? 1 : -1), from[1], from === dock ? 260 : 100);
  a.Stands(0, true, 0.3, -1.3, true);
  a.Holds(true);
  a.Say(0);
  return a;
}

function sails(a, to, most = 600, late = 0, near = 12) {
  let t = 0;
  for (; t < most && far(a, to) > near; t += 1 / 30) {
    if (t < late) {
      Object.assign(a, { steer: 0, haul: 0 });
      a.Pass(1 / 30, t);
      a.Say(1 / 30);
      continue;
    }
    const { said: d } = a, q = d.slice(3, 7), going = Math.hypot(d[7], d[9]) > 0.6 ? Math.atan2(d[7], d[9]) : Math.atan2(2 * (q[0] * q[2] + q[1] * q[3]), 1 - 2 * (q[0] * q[0] + q[1] * q[1])), off = (around(Math.atan2(to[0] - d[0], to[1] - d[2]) - going) * 180) / Math.PI, wants = Math.max(-30, Math.min(30, off * 0.9 - d[28] * 45));
    Object.assign(a, { steer: Math.abs(wants - d[16]) > 3 ? Math.sign(wants - d[16]) : 0, haul: Math.abs(d[29] - d[17]) > 4 ? Math.sign(d[29] - d[17]) : 0 });
    a.Pass(1 / 30, t);
    a.Say(1 / 30);
  }
  return t;
}

test('the wind out of home brings her to the caps in three to five minutes, and to the cay whoever steers for it', { skip }, async (t) => {
  const there = sails(await out(), Head), back = sails(await out(Head, 2), dock), other = sails(await out(), cay);
  t.diagnostic(`to the caps ${there.toFixed(0)} s, home from there ${back.toFixed(0)} s, to the cay ${other.toFixed(0)} s`);
  for (const s of [there, back]) assert.ok(s > 170 && s < 310, `${s} s`);
  assert.ok(other < 420, `${other} s`);
});

test('and to the Smoking Mountain whoever points her there, in as long, and home again', { skip }, async (t) => {
  const there = sails(await out(), Hill), back = sails(await out(Hill, 3), dock);
  t.diagnostic(`to the mountain ${there.toFixed(0)} s, home from there ${back.toFixed(0)} s`);
  for (const s of [there, back]) assert.ok(s > 170 && s < 330, `${s} s`);
});

test('and straight out after the barges to the White Salt City, in as long, and home again', { skip }, async (t) => {
  const there = sails(await out(), White, 600, 0, 24), back = sails(await out(White, 4), dock);
  t.diagnostic(`to the salt city ${there.toFixed(0)} s, home from there ${back.toFixed(0)} s`);
  for (const s of [there, back]) assert.ok(s > 170 && s < 330, `${s} s`);
});

test('whoever holds the oar a little over, as a thumb does, turns her to the mountain and is not turned back', { skip }, async (t) => {
  const a = await out(), bow = () => {
    const q = a.said.slice(3, 7);
    return Math.atan2(2 * (q[0] * q[2] + q[1] * q[3]), 1 - 2 * (q[0] * q[0] + q[1] * q[1]));
  }, to = () => around(Math.atan2(Hill[0] - a.said[0], Hill[1] - a.said[2]) - bow());
  a.she.Put(dock[0] + told.home.seaWay[0] * 6, dock[1], 81);
  a.Say(0);
  let took = 0;
  for (let i = 0; i < 30 * 40 && Math.abs(to()) > 0.35; i++, took += 1 / 30) {
    const oar = a.said[16];
    a.steer = Math.abs(20 - oar) > 2 ? Math.sign(20 - oar) : 0;
    a.Pass(1 / 30, i / 30);
    a.Say(1 / 30);
  }
  t.diagnostic(`the bow on the mountain after ${took.toFixed(0)} s with the oar at 20 degrees`);
  assert.ok(took < 14, `${took} s`);
});

test('whoever has looked at the mountain and takes the oar is pushed off towards it, and comes there with no hand on the oar', { skip }, async (t) => {
  const a = await out(), { she } = a, off = () => {
    const q = a.said.slice(3, 7), bow = Math.atan2(2 * (q[0] * q[2] + q[1] * q[3]), 1 - 2 * (q[0] * q[0] + q[1] * q[1]));
    return around(Math.atan2(Hill[0] - a.said[0], Hill[1] - a.said[2]) - bow);
  };
  she.bedAt = () => -30;
  she.Put(dock[0] + told.home.seaWay[0] * 3.4, dock[1] + told.home.seaWay[1] * 3.4, 81);
  assert.ok(she.Chooses(1));
  a.Say(0);
  let took = 0;
  for (; took < 40 && Math.abs(off()) > 0.35; took += 1 / 30) {
    a.Pass(1 / 30, took);
    a.Say(1 / 30);
  }
  t.diagnostic(`the bow on the mountain after ${took.toFixed(1)} s, ${far(a, dock).toFixed(0)} m from the dock`);
  assert.ok(took < 12, `${took} s`);
  const s = sails(a, Hill, 330, 330, 30);
  t.diagnostic(`there after ${s.toFixed(0)} s`);
  assert.ok(s < 300, `${s} s`);
});

test('the way the oar holds is the same way in the world when the page goes over to the next island', () => {
  const was = Frame.ofHome(), now = frameOf(Caps), t = new Thumbs(false, () => 0, () => 0), out = (f, yaw) => f.wayOut(Math.sin(yaw), Math.cos(yaw));
  t.heads(1.8);
  t.turns((yaw) => turnedTo(yaw, was, now));
  out(now, t.way).forEach((v, i) => assert.ok(Math.abs(v - out(was, 1.8)[i]) < 1e-6));
  assert.ok(Math.abs(around(t.way - 1.8)) > 0.5, 'the two are not laid alike');
});

test('a place is wished for by a long look or by pointing, not by a glance, and one hand on the oar ends it', () => {
  const places = [{ key: 'near', way: 0.4 }, { key: 'far', way: 1.5 }], w = new Wish(), looks = (yaw, s) => {
    for (let i = 0; i < s * 30; i++) w.looks(1 / 30, yaw, places);
  };
  looks(1.5, 0.2);
  assert.equal(w.key, null);
  looks(1.55, 1.5);
  assert.equal(w.key, 'far');
  looks(0.4, 6);
  assert.equal(w.key, 'near');
  assert.equal(w.points(2.6, places), null);
  assert.equal(w.points(1.3, places), 'far');
  assert.equal(w.key, 'far');
  w.sets('far');
  assert.equal(w.heads([0, 0], [100, 0], true, false), Math.PI / 2);
  assert.ok(w.heads([0, 0], [100, 0], true, false, [2, 0.4]) > Math.PI / 2, 'she points up against what sets her aside');
  assert.equal(w.heads([0, 0], [100, 0], true, true), null);
  assert.equal(w.heads([0, 0], [100, 0], true, false), null);
});

test('back from the caps the wind brings her to the mountain, with nobody steering for a while', { skip }, async (t) => {
  const a = await out(dock, 5), s = sails(a, Hill, 330, 60, 30);
  t.diagnostic(`${s.toFixed(0)} s`);
  assert.ok(s < 330, `${s} s`);
});

test('she heads for the caps by herself when nobody has steered yet', { skip }, async () => {
  const a = await out(), t = sails(a, Head, 100, 100), at = [a.said[0] - dock[0], a.said[2] - dock[1]], to = [Head[0] - dock[0], Head[1] - dock[1]];
  assert.ok(t > 99 && Math.hypot(...at) > 80);
  assert.ok((at[0] * to[0] + at[1] * to[1]) / Math.hypot(...at) / Math.hypot(...to) > 0.94, `${at}`);
});

test('whoever lets her run off for a minute and a half, or is blown past, is still brought to an island', { skip }, async (t) => {
  const a = await out(), s = sails(a, Head, 600, 90);
  t.diagnostic(`to the caps ${s.toFixed(0)} s with a minute and a half of nobody steering`);
  assert.ok(s < 420, `${s} s`);
  const past = await out([Head[0] + 170, Head[1] - 60], 1);
  const back = sails(past, Head);
  t.diagnostic(`back from 180 m past them ${back.toFixed(0)} s`);
  assert.ok(back < 240, `${back} s`);
});

test('the wind turns for home wherever she has come, and at home for the town she does not come from', { skip }, async () => {
  for (const [from, leg, next] of [[Head, 1, 2], [Hill, 1, 3], [cay, 1, 0], [White, 1, 4], [dock, 0, 1], [dock, 2, 5], [dock, 3, 6], [dock, 4, 1], [Hill, 5, 3], [Head, 5, 2], [White, 6, 4]]) {
    const a = await out(from, leg), { she } = a;
    a.Stands(0, false);
    she.TiedAt(she.boat.body.position.x, she.boat.body.position.z, 1, false);
    for (let i = 0; i < 60 * 30 && she.leg === leg; i++) a.Pass(1 / 30, i / 30);
    assert.equal(she.leg, next, `from leg ${leg}`);
    const { x, y } = she.weather.windToward, out_ = { 1: Head, 5: Hill, 6: White }[next], to = out_ ? out_.map((v, i) => v - dock[i]) : [dock[0] - from[0], dock[1] - from[1]];
    assert.ok((x * to[0] + y * to[1]) / Math.hypot(...to) / Math.hypot(x, y) > 0.9, `${x} ${y}`);
  }
});

test('a line to a post on another island does not hold her, nor throw her out of the world', { skip }, async () => {
  const a = await out(), { she } = a;
  she.TiedAt(...cay.map(Math.fround), 1.6, true);
  for (let i = 0; i < 60; i++) a.Pass(1 / 30, i / 30);
  a.Say(0);
  assert.ok(far(a, dock) < 60, `${far(a, dock)} m from the dock`);
  assert.equal(she.boat.step.tied, false);
});

test('the landing looks at home, and its place in the world comes back the same', () => {
  const f = capsFrame(), [x, z] = f.here(...f.world(281, 150)), [, ahead] = f.here(...dock);
  assert.ok(Math.abs(x - 281) < 1e-3 && Math.abs(z - 150) < 1e-3);
  assert.ok(ahead < -400, 'home lies out to sea before the pier');
  assert.equal(Caps, 'cap-landing');
});

test('the lamp line comes down while it is hauled and runs up by itself, slowly enough for one alone', { skip }, async () => {
  const { LampLine$: L } = await import('./out/crew.js'), post = { x: 295.6, y: 137 }, hook = { x: 300.3, y: 137 };
  let down = 0;
  for (let i = 0; i < 60; i++) down = L.Goes(down, true, 1 / 30);
  assert.equal(down, 1);
  assert.ok(!L.Hangs(post, hook, down), 'not from the post itself');
  assert.ok(L.Hangs({ x: 299, y: 136 }, hook, down));
  let late = 0;
  for (; L.Hangs(hook, hook, down); late += 1 / 30) down = L.Goes(down, false, 1 / 30);
  assert.ok(late > 2.5 && late < 6, `${late} s to run under it`);
  assert.ok(L.HighOf(0) > 3.5 && L.HighOf(1) < 2);
});

test('nothing but two small numbers is believed of a lantern', () => {
  for (const [v, fine] of [[[1, 0], true], [[0, 1], true], [[2, 0], false], [[1], false], ['10', false], [null, false], [[1, 0, 0], false]]) assert.equal(isLamp(v), fine);
});

test('she stops at the pier and does not slide in under it', { skip }, async () => {
  const f = capsFrame(), a = await out(Head, 1), to = f.world(300, 120), [x, z] = f.world(300, 78);
  for (const [u, v, r] of piles()) a.she.Post(...f.world(u, v).map(Math.fround), r);
  a.she.Put(x, z, 105);
  let most = -1e9;
  for (let i = 0; i < 30 * 60; i++) {
    a.Pass(1 / 30, i / 30);
    a.Say(1 / 30);
    const [u, v] = f.here(a.said[0], a.said[2]);
    if (u > 294 && u < 306) most = Math.max(most, v);
  }
  assert.ok(far(a, to) < 80 && most > 88 && most < 99, `${most}`);
});

test('she stops at the head of the mole', { skip }, async () => {
  const f = frameOf(Mountain), a = await out(Hill, 1), [x, z] = f.world(450, 238);
  for (const [u, v, r] of Ports[Mountain].posts()) a.she.Post(...f.world(u, v).map(Math.fround), r);
  a.she.Put(x, z, 165);
  a.she.Begins(1);
  a.Say(0);
  const took = sails(a, Hill, 90);
  let most = -1e9;
  for (let i = 0; i < 30 * 40; i++) {
    a.Pass(1 / 30, i / 30);
    a.Say(1 / 30);
    const [u, v] = f.here(a.said[0], a.said[2]);
    if (u > 447 && u < 453 && v < 299) most = Math.max(most, v);
  }
  assert.ok(took < 90 && most < 258, `${took} s, ${most}`);
});

test('she never gets in under the quay of the Smoking Mountain, nor under its mole, from wherever and however fast she comes at it', { skip }, async (t) => {
  const f = frameOf(Mountain), deepest = [], { opened } = await import('./out/town.js'), { parts } = JSON.parse(readFileSync(join(here, 'out/places.json'), 'utf8')).places.find((p) => p.key === Mountain), town = await opened(Array.from({ length: parts }, (_, i) => JSON.parse(readFileSync(join(here, 'out', Mountain, `${i}.json`), 'utf8'))));
  for (const [x, z, turn] of [[440, 262, 0], [430, 270, 10], [462, 262, 0], [470, 272, -10], [426, 250, 30], [474, 250, -30], [444, 284, 20], [456, 284, -20], [420, 280, 70], [480, 280, -70], [435, 240, 5], [465, 240, -5]]) {
    const a = await out(Hill, 1);
    for (const [u, v, r] of Ports[Mountain].posts()) a.she.Post(...f.world(u, v).map(Math.fround), r);
    a.she.bedAt = ({ x, y }) => town.heightAt(...f.here(x, y));
    a.she.Put(...f.world(x, z), 165 + turn);
    a.she.Begins(1);
    a.Say(0);
    let most = 0;
    for (let i = 0; i < 30 * 25; i++) {
      a.Pass(1 / 30, i / 30);
      a.Say(1 / 30);
      const [u, v] = f.here(a.said[0], a.said[2]);
      most = Math.max(most, Math.min(u - 424, 476 - u, v - 299.6), Math.min(u - 446.4, 453.6 - u, v - 257.8, 300 - v));
    }
    deepest.push(Number(most.toFixed(2)));
  }
  t.diagnostic(`her middle at most ${Math.max(...deepest).toFixed(1)} m in over its edge`);
  assert.ok(Math.max(...deepest) < 0.8, `${deepest}`);
});

test('a float is one go for two at the small furnace and at most two for one alone, who may take six seconds to think between them', { skip }, async () => {
  const { SmallFurnace$: F } = await import('./out/crew.js'), dt = 1 / 30, alone = () => {
    let heat = F.Dark, grown = 0, rounds = 0, t = 0;
    for (; grown < 1 && rounds < 9; rounds++, t += 6, heat = F.Goes(heat, 6)) {
      for (let k = 0; k < F.Strokes; k++, t += F.Beat) heat = F.Goes(F.Struck(heat), F.Beat);
      assert.ok(heat >= F.Ready, `one press is enough: ${heat}`);
      for (let walks = 0; walks < 2.5; walks += dt, t += dt) heat = F.Goes(heat, dt);
      for (; heat >= F.Hot && grown < 1; t += dt) [heat, grown] = [F.Goes(heat, dt), F.Grows(grown, heat, dt)];
    }
    return [rounds, t];
  }, two = () => {
    let heat = F.Dark, grown = 0, t = 0;
    for (; grown < 1; t += dt) {
      if (t % 8 < F.Beat * F.Strokes && Math.floor(t / F.Beat) !== Math.floor((t - dt) / F.Beat)) heat = F.Struck(heat);
      [heat, grown] = [F.Goes(heat, dt), F.Grows(grown, heat, dt)];
    }
    return t;
  }, [rounds, long] = alone(), short = two();
  assert.ok(rounds >= 1 && rounds <= 2 && long < 40, `${rounds} rounds, ${long} s`);
  assert.ok(short <= long, `${short} s against ${long}`);
});

test('nothing but six whole numbers in their bounds is believed of the furnace', () => {
  for (const [v, fine] of [[[0, 0, 0, 0, 0, 0], true], [[4, 12, 100, 3, 45000, -26000], true], [[5, 0, 0, 0, 0, 0], false], [[1, 0, 101, 0, 0, 0], false], [[1, 0, 0.5, 0, 0, 0], false], [[1, 0, 0], false], [null, false]]) assert.equal(isFire(v), fine);
});

test('a barge is never far from who looks for one, comes in white and goes out empty, and turns no corner faster than it goes', async () => {
  const { bargesAt, keptOff, laneOf } = await import('./out/saltlane.js'), lane = laneOf(dock, White), step = 1, turned = (a, b) => Math.abs(Math.atan2(Math.sin(a - b), Math.cos(a - b)));
  for (let s = 0; s < lane.round; s += step) {
    const a = lane.at(s), b = lane.at(s + step), long = Math.hypot(b.at[0] - a.at[0], b.at[1] - a.at[1]), way = Math.atan2(b.at[0] - a.at[0], b.at[1] - a.at[1]);
    assert.ok(long < step * 1.02 && long > step * 0.95, `${s}: ${long}`);
    assert.ok(turned(way, a.yaw) < 0.06, `${s}: ${way} ${a.yaw}`);
  }
  for (let clock = 0; clock < 700; clock += 7) {
    const all = bargesAt(lane, clock), off = all.map(({ at }) => Math.hypot(at[0] - dock[0], at[1] - dock[1]));
    assert.ok(Math.min(...off) < 200 && Math.min(...off) > 22, `${clock}: ${Math.min(...off)}`);
    assert.ok(all.some((b) => b.loaded) && all.some((b) => !b.loaded));
  }
  assert.ok(Math.hypot(...keptOff([3, 1], [0, 0])) > 10, 'and it keeps off a raft');
});

test('the long saw: a slab is one beat for two, longer for one alone, and nobody pulls twice from one end', { skip }, async (t) => {
  const { SaltSaw$: S } = await import('./out/crew.js'), dt = 1 / 30, takes = (two) => {
    let blade = 1, cut = 0, time = 0, end = 1, to = 1, pushed = false, pulls = false;
    for (; cut < 1 && time < 90; time += dt) {
      blade = S.Goes(blade, to, dt, pushed);
      if (blade !== to) continue;
      if (pulls) [cut, pulls, end] = [S.Cut(cut), false, two ? 3 - end : end];
      if (S.MayPull(blade, end)) [to, pushed, pulls] = [S.Side(end), false, true];
      else if (S.Pushes(two, 0)) [to, pushed] = [-S.Side(end), true];
    }
    return time;
  }, two = takes(true), one = takes(false);
  t.diagnostic(`two ${two.toFixed(0)} s, one ${one.toFixed(0)} s`);
  assert.ok(two > 6 && two < 12 && one > two * 2 && one < 30, `${two} ${one}`);
  assert.ok(!S.MayPull(-1, 1) && S.MayPull(1, 1) && S.MayPull(-1, 2));
  assert.ok(!S.Pushes(true, 1) && S.Pushes(true, 3));
});

test('whoever is led about the quay goes in and out of the fish hall by its door, and never through a wall or over the edge', async () => {
  const { pastThings, wayTo } = await import('./out/salt.js'), { Block, Fire, Tub } = await import('./out/saltspots.js');
  for (const [from, to] of [[[205, 66], [239, 70]], [[215, 73], [234, 68]], [[218, 62.9], [240, 71]], [[234, 67], [212, 62.9]], [[226, 74], [215, 62.9]], [[248, 76], [232.4, 69]], [[234.8, 68], [229, 62.9]], [[247, 68.8], [229, 62.9]], [[236, 72], [247, 72]]]) {
    let at = [...from], long = 0;
    for (; Math.hypot(to[0] - at[0], to[1] - at[1]) > 0.5 && long < 120; long += 0.2) {
      const [x, z] = pastThings(at, wayTo(at, to)), l = Math.hypot(x - at[0], z - at[1]) || 1, on = [at[0] + ((x - at[0]) / l) * 0.2, at[1] + ((z - at[1]) / l) * 0.2];
      assert.ok(on[1] > 62.5 && on[1] < 84, `over the edge at ${on}`);
      assert.ok(!(at[0] < 230.6 && Math.sign(at[1] - 63.6) !== Math.sign(on[1] - 63.6)), `through the wall at ${on}`);
      assert.ok(!(at[0] < 230.6 && on[0] >= 230.6 && on[1] > 63.6 && Math.abs(on[1] - 69.8) > 1.2), `beside the door at ${on}`);
      for (const [thing, wide] of [[Tub, 0.85], [Block, 0.95], [Fire, 0.7]]) assert.ok(Math.hypot(on[0] - thing[0], on[1] - thing[1]) > wide, `into what stands there at ${on}`);
      at = on;
    }
    assert.ok(long < 80, `${from} to ${to}: ${long} m`);
  }
});

test('nothing but six small numbers in their bounds is believed of the saw', () => {
  for (const [v, fine] of [[[0, 0, 0, 0, 0, 0], true], [[4, 2, 90, 100, 7, 3], true], [[5, 0, 0, 0, 0, 0], false], [[0, 3, 0, 0, 0, 0], false], [[0, 0, 0, 101, 0, 0], false], [[0, 0, -1, 0, 0, 0], false], [[0, 0, 0.5, 0, 0, 0], false], [[0, 0], false], [null, false]]) assert.equal(isSalt(v), fine);
});

test('its light is the crossing\'s far off and its own at the quay, whiter at noon and pink at dusk, with the sun where the crossing has it', async () => {
  const { dikedOf } = await import('./out/saltlane.js'), { lighted, nearly } = await import('./out/saltlight.js'), day = JSON.parse(readFileSync(join(here, 'kept/day.json'), 'utf8'));
  assert.deepEqual([nearly(640), nearly(100)], [0, 1]);
  assert.deepEqual(lighted(day, 0), day);
  const { noon, dusk } = lighted(day, 1);
  assert.equal(noon.sunHigh, day.noon.sunHigh);
  assert.ok(Math.min(...noon.mean) > 2 * Math.max(...day.noon.mean), 'the shade is white too');
  assert.ok(dusk.low[0] > dusk.low[2] && dusk.low[2] > dusk.low[1], 'pink');
  const diked = dikedOf({ x: 0, z: 0, step: 120, wide: 4, heights: Float32Array.from({ length: 16 }, (_, i) => (i < 4 ? -3 : -0.2)) });
  assert.ok(diked[0] === -3 && diked[9] > 1, 'the sea runs before the quay and not over the pans');
});

test('she never gets in under the quay of the White Salt City, from wherever and however fast she comes at it', { skip }, async (t) => {
  const f = frameOf(Salt), deepest = [];
  for (const [x, z, turn] of [[238, 40, 0], [215, 38, 25], [262, 38, -30], [292, 48, -50], [190, 48, 50], [294, 74, -90], [250, 96, 200], [225, 110, 120], [252, 42, 0], [240, 50, 60]]) {
    const a = await out(White, 1);
    for (const [u, v, r] of Ports[Salt].posts()) a.she.Post(...f.world(u, v).map(Math.fround), r);
    a.she.Put(...f.world(x, z), 70 + turn);
    a.she.Begins(1);
    a.Say(0);
    let most = 0;
    for (let i = 0; i < 30 * 45; i++) {
      a.Pass(1 / 30, i / 30);
      a.Say(1 / 30);
      const [u, v] = f.here(a.said[0], a.said[2]);
      most = Math.max(most, Math.min(u - 196, 285.6 - u, v - 62.4, 84 - v), ...Moored.map(([l, r]) => Math.min(u - l, r - u, v - 54.8, 62.4 - v)));
    }
    deepest.push(most);
  }
  t.diagnostic(`her middle at most ${Math.max(...deepest).toFixed(1)} m in over its edge`);
  assert.ok(Math.max(...deepest) < 0.8, `${deepest}`);
});
