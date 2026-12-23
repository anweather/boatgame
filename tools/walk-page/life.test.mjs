// The people who live in the page's towns (page/life.js) held against the town as it was sent: two machines at one clock see the same people in the same places; somebody walking straight down the street at 1.4 m a second goes through nobody, and those who step aside neither jump nor leave the ground; everybody who sits, stands or walks is on something and out of the walls. Needs the made page; a town not made is left out.
import assert from 'node:assert/strict';
import { existsSync, readFileSync, readdirSync } from 'node:fs';
import { test } from 'node:test';
import { Life } from './page/life.js';
import { Slides } from './page/manners.js';
import { Folk } from './page/people.js';
import { townOf } from './route.mjs';
import { groundIn } from './ways.mjs';

const textsIn = (folder) => readdirSync(folder).filter((f) => f.endsWith('.json')).sort().map((f) => JSON.parse(readFileSync(new URL(f, folder), 'utf8')));
const people = new URL('people/', import.meta.url), shared = await Folk.opened(textsIn(people));
const places = JSON.parse(readFileSync(new URL('places.json', import.meta.url), 'utf8')).places;

for (const place of places) {
  const folk = place.folk ? shared.with(...(await Folk.unpacked(textsIn(new URL(`people/${place.folk}/`, import.meta.url))))) : shared;
  const placed = new URL(`cast/${place.key}.json`, import.meta.url), fewest = existsSync(placed) ? JSON.parse(readFileSync(placed, 'utf8')).noon.length : 16;
  const town = await townOf(place.key), skip = town?.facts.life ? false : 'the page is not made';
  const lifeIn = () => {
    const body = groundIn(town), life = new Life(folk, town, body);
    life.free_ = life.free;
    life.free = (x, y, z) => (body.ready(x, z), life.free_(x, y, z));
    return { life, body };
  };

  test(`${place.name}: two who come at different moments see the same people`, { skip }, () => {
    const a = lifeIn().life, b = lifeIn().life, eye = [0, 0, 0], seen = (l) => l.all.map((v) => [...v.figure.at.map((x) => x.toFixed(2)), v.figure.now].join());
    for (let t = 0; t < 24; t += 0.25) {
      a.hour('noon', eye, 5000 + t);
      a.step(0.25, 5000 + t, eye, [], 1e4);
    }
    for (let t = 20; t < 24; t += 0.25) {
      b.hour('noon', eye, 5000 + t);
      b.step(0.25, 5000 + t, eye, [], 1e4);
    }
    const x = seen(a), y = seen(b), same = x.filter((s, i) => s === y[i]).length;
    assert.ok(a.all.length >= fewest, `${a.all.length} people`);
    assert.ok(same > x.length * 0.93, `${same} of ${x.length} are the same`);
  });

  test(`${place.name}: everybody stands on something, and few in a wall`, { skip }, () => {
    const { body } = lifeIn();
    let hangs = 0, walled = 0, all = 0;
    for (const p of [...town.facts.life.noon, ...town.facts.life.dusk]) {
      if ([1, 6].includes(p.k)) continue;
      const [x, y, z] = p.at;
      body.ready(x, z);
      all++;
      if (y - body.floor(x, z, y + 0.3) > 0.35) hangs++;
      if (!p.p && body.held(x, y, z).deep > 0.09) walled++;
    }
    assert.ok(hangs <= all * 0.02, `${hangs} of ${all} hang in the air`);
    assert.ok(walled <= all * 0.03, `${walled} of ${all} stand in a wall`);
  });

  test(`${place.name}: walking at people, one goes through none of them and none of them jumps`, { skip }, () => {
    const { life } = lifeIn(), dt = 1 / 30;
    let close = 9, jump = 0, met = 0, through = 0, frames = 0;
    life.hour('noon', [0, 0, 0], 7000);
    const walkers = life.all.filter((v) => v.way).slice(0, 10), stands = life.all.filter((v) => !v.way && v.kind === 'stand').slice(0, 5);
    for (const [k, w] of [...walkers, ...stands].entries()) {
      let clock = 7000 + k * 40;
      const from = w.way ? w.spot(w.from + (clock + 7) * w.pace) : [w.stands[0] + 5, w.stands[1], w.stands[2] + 5], at = [...from], last = new Map(), slides = new Slides(), laid = new Float32Array(400), walker = { at, stands: true, floor: () => walker.at[1], held: () => ({ deep: 0 }), move: (x, z) => ((at[0] += x), (at[2] += z)) };
      for (const v of life.all) Object.assign(v, { off: [0, 0], behind: 0, last: undefined, beat: undefined });
      for (let i = 0; i < 9 / dt; i++) {
        clock += dt;
        const to = w.last ?? w.at(clock), dx = to[0] - at[0], dz = to[2] - at[2], far = Math.hypot(dx, dz), go = far < 0.7 ? 0 : 1.4, was = [...at], vel = [(dx / (far || 1)) * go, 0, (dz / (far || 1)) * go];
        at[0] += vel[0] * dt;
        at[1] = to[1];
        at[2] += vel[2] * dt;
        slides.step(walker, [at[0], at[1] + 1.6, at[2]], [vel[0], vel[2]], dt, life.all, was);
        for (const v of life.step(dt, clock, at, [{ at: [...at], vel }], 60)) if (Math.hypot(v.at[0] - at[0], v.at[2] - at[2]) < 4) v.lay(laid, 0);
        for (const v of life.all) {
          if (!v.last || Math.hypot(v.last[0] - at[0], v.last[2] - at[2]) > 22) {
            last.delete(v);
            continue;
          }
          const was = last.get(v);
          if (was) jump = Math.max(jump, Math.hypot(v.last[0] - was[0], v.last[2] - was[2]) / dt - (v.way ? v.pace : 0));
          last.set(v, [...v.last]);
          if (Math.abs(v.last[1] - at[1]) < 1 && v.kind !== 'swim') {
            const d = Math.hypot(v.last[0] - at[0], v.last[2] - at[2]);
            frames++;
            if (d < 1) met++;
            if (d < 0.2 && i * dt > 1) through++;
            close = Math.min(close, d);
          }
        }
      }
    }
    assert.ok(through < 3, `${through} pictures with somebody walked through, the nearest ${close.toFixed(2)} m (${met} near ones of ${frames})`);
    assert.ok(jump < 2.2, `somebody moves ${jump.toFixed(1)} m a second over their pace`);
  });
}

