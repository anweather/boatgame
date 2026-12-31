// The measure (tools/walk-page/page/measure.js) tried on made phones: each has a card that takes so many milliseconds for its dots, a processor that takes so many for the script, a screen that shows a frame only at its own beat, a hitch now and then, and some grow hot. It must find a rate that holds, soon, then keep still, and leave the card room.
import assert from 'node:assert/strict';
import { test } from 'node:test';
import { Measure, startsAt } from '../../walk-page/page/measure.js';

const Page = 390 * 844;
export const Phones = {
  'a strong one of this year': { dots: 3.2, base: 1.5, script: 2.5, hertz: 120 },
  'an iPhone of three years ago': { dots: 5, base: 2, script: 3, hertz: 60 },
  'a plain Android of three years ago, 90 a second': { dots: 11, base: 3, script: 6, hertz: 90 },
  'an iPhone of six years ago': { dots: 9, base: 3, script: 5, hertz: 60 },
  'a plain Android of six years ago': { dots: 26, base: 6, script: 11, hertz: 60 },
  'one whose processor is the slow part': { dots: 3.5, base: 2, script: 15, hertz: 60, eased: 0.6 },
  'one that saves its battery': { dots: 5, base: 2, script: 3, hertz: 30 },
  'one that grows hot': { dots: 7, base: 3, script: 4, hertz: 60, hot: 0.6 },
};

export function plays({ dots, base, script, hertz, hot = 0, eased = 0.35 }, seconds = 600, small = true) {
  let seed = 5, now = 0, heat = 0, spare = 0;
  const chance = () => (seed = (seed * 16807) % 2147483647) / 2147483647, m = new Measure(small, small ? 3 : 1), beat = 1000 / hertz, out = [], changes = [];
  while (now < seconds * 1000) {
    now += beat * Math.max(1, Math.ceil(spare / beat - 0.02));
    spare = 0;
    if (!m.due(now)) continue;
    const was = m.changes, by = out.length ? now - out.at(-1).now : beat, slow = 1 + hot * Math.min(1, heat), own = script * (1 - eased + eased * m.much) * (0.92 + 0.16 * chance()), card = slow * (base * (0.6 + 0.4 * m.much) + dots * m.dots ** 2) * (0.94 + 0.12 * chance()), hitch = chance() < 0.004 ? 40 : 0;
    m.took(now, own + hitch);
    spare = Math.max(own + hitch, card);
    heat = Math.max(0, heat + (card / m.frame - 0.72) * 0.00025 * by / 16);
    out.push({ now, by, card, side: m.dots, rate: m.rate, frame: m.frame, load: m.load });
    if (m.changes > was) changes.push({ now, side: m.side, rate: m.rate, load: m.load });
  }
  return { m, out, changes };
}

const share = (list, test) => list.filter(test).length / list.length;

for (const [name, phone] of Object.entries(Phones)) test(name, () => {
  const { m, out, changes } = plays(phone), late = out.filter((f) => f.now > 60000), fast = late.length / ((late.at(-1).now - late[0].now) / 1000), room = late.reduce((s, f) => s + f.card / f.frame, 0) / late.length, turns = changes.slice(1).filter((c, i) => (c.side - changes[i].side) * (changes[i].side - (changes[i - 1]?.side ?? 1.06)) < 0).length;
  const said = `${m.says()}; ${fast.toFixed(0)} a second, the card busy ${(room * 100).toFixed(0)}%, ${changes.length} changes, ${turns} turns, the last after ${((changes.at(-1)?.now ?? 0) / 1000).toFixed(0)} s`;
  console.log(`${name}: ${said}`);
  assert.ok(share(late, (f) => f.by > f.frame * 1.35) < 0.02, `late frames after the first minute: ${said}`);
  assert.ok(fast > 28, said);
  assert.ok(room < 0.85, `no room to stay cool: ${said}`);
  assert.ok(changes.filter((c) => c.now > 60000).length <= 6, `it does not keep still: ${said}`);
  assert.ok(turns <= 6, `to and fro: ${said}`);
  for (let i = 1; i < out.length; i++) assert.ok(out[i].side / out[i - 1].side < 1.061 && out[i - 1].side / out[i].side < 1.2, 'a step that can be seen');
});

test('a phone of three years ago has sixty (forty-five on a screen of ninety), one of six years ago thirty', () => {
  assert.equal(plays(Phones['an iPhone of three years ago'], 60).m.rate, 60);
  assert.equal(plays(Phones['a plain Android of three years ago, 90 a second'], 60).m.rate, 45);
  assert.equal(plays(Phones['a plain Android of six years ago'], 60).m.rate, 30);
});

test('it begins low, and is down within a second and a half', () => {
  const m = new Measure(true, 3);
  assert.ok(m.dots < 1.1);
  let now = 0;
  Object.assign(m, { side: 1.6, found: true });
  while (now < 1500) {
    now += 33.4;
    m.due(now);
    m.took(now, 3);
  }
  assert.ok(m.dots < 1.3, `${m.dots}`);
});

test('a computer begins at the whole picture, and a weak one goes down to about half of it', () => {
  assert.equal(new Measure(false, 1).dots, 1);
  const { m } = plays({ dots: 40, base: 3, script: 3, hertz: 60 }, 60, false);
  assert.ok(m.dots < 0.65 && m.rate === 60, m.says());
});

test('a page left alone and come back to is not a slow one', () => {
  const m = new Measure(true, 3), was = m.dots;
  for (let now = 0; now < 40000; now += 1000) {
    m.due(now);
    m.took(now, 3);
  }
  assert.equal(m.dots, was);
});

function runs(m, seconds, { own = () => 3, late = () => false, busy = 0 }) {
  for (let n = 0; n < seconds * 60; n++) {
    m.at_ = (m.at_ ?? 0) + (late(n) ? 33.4 : 16.7);
    m.due(m.at_);
    m.took(m.at_, own(n), busy);
  }
  return m;
}

test('a strong phone is at its finest within ten seconds', () => {
  assert.ok(runs(new Measure(true, 3), 4, {}).dots >= 1.6);
  assert.equal(runs(new Measure(true, 3), 14, {}).dots, 2.2);
  assert.equal(runs(new Measure(true, 3, startsAt('Apple GPU', 0)), 0.1, {}).dots, 1.42);
  assert.equal(startsAt('Mali-G68', 0), 1.06);
  assert.equal(startsAt('Mali-G68', 1.34), 1.34);
});

test('frames the script held up do not make the picture coarser', () => {
  const m = runs(new Measure(true, 3), 14, {}), was = m.dots;
  runs(m, 2, { own: (n) => (n % 3 === 2 ? 25 : 3), late: (n) => n % 3 === 0 });
  assert.equal(m.dots, was);
});

test('what comes late while a place arrives is answered, and forgotten once it has come', () => {
  const m = runs(new Measure(true, 3), 14, {}), was = m.dots;
  runs(m, 1, { late: (n) => n % 2 === 0, busy: 5 });
  assert.ok(m.dots < was, m.says());
  assert.ok(runs(m, 20, {}).dots >= was * 0.999, m.says());
});
