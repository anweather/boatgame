// What the towns' people say (page/talk-<town>.json) and how (page/talk.js) held to the rules: everybody who lives in a made town has words of their own number, two short sentences at most, no slot left open and no key named; a child says no; two people in each town and hour hint at a carved bird; the murmur's beats are the game's own (Murmur, told by Talk/); the hum is a voice with pauses and never clips; a wave goes to whoever is in front and near; and what a friend's page says is believed only when it could be true. A town not made is held only to what its file says.
import assert from 'node:assert/strict';
import { existsSync, readFileSync, statSync } from 'node:fs';
import { test } from 'node:test';
import { beatsOf, believed, Hummed, loudAt, meant, spoken } from './page/talk.js';
import { townOf } from './route.mjs';

const read = (f) => JSON.parse(readFileSync(new URL(f, import.meta.url), 'utf8')), places = read('places.json').places, words = read('Talk/words.json');
const count = (text) => (text.replace(/\.\.\./g, ',').match(/[.?!]+(?= |$)/g) ?? []).length;

for (const { key, name } of places) {
  const file = new URL(`page/talk-${key}.json`, import.meta.url), data = existsSync(file) ? read(`page/talk-${key}.json`) : null, skip = data ? false : 'nobody here has words yet';

  test(`${name}: two short sentences at most, nothing left open, small enough for a phone`, { skip }, () => {
    assert.ok(statSync(file).size < 200e3);
    for (const l of data.lines) {
      assert.ok(l.length > 1 && l.length <= 110, l);
      assert.ok(!/[{}]|undefined| {2}|\bpress\b|\bbutton\b|\bkey\b|\bclick\b/i.test(l), l);
      if (data.voice !== 'rookery' && !/^(No|Mm|\.\.\.)/.test(l)) assert.ok(count(l) <= 2, l);
    }
  });

  test(`${name}: everybody has something to say, the children say no, two know of a bird`, { skip }, async () => {
    const hints = Object.values(words[key]?.bird ?? {}), town = await townOf(key);
    if (words[key]) assert.equal(hints.length, 2);
    for (const hour of ['noon', 'dusk']) {
      const all = data[hour], said = (p) => p[4].map((s) => data.lines[Array.isArray(s) ? s[0] : s]);
      for (const p of all) {
        const lines = said(p), child = lines.every((l) => l.startsWith('No'));
        assert.ok(lines.every(Boolean) && lines.length >= (child ? 4 : 5) && data.lines[p[2]], `${hour} ${p[0]}`);
        assert.equal(new Set(lines).size, lines.length, `${hour} ${p[0]} says a thing twice`);
      }
      for (const h of hints) assert.equal(all.filter((p) => said(p).includes(h)).length, 1, h);
      if (town?.facts.life) assert.deepEqual(all.map((p) => p[0]), town.facts.life[hour].map((p) => p.n), 'run talk.mjs again: the people have changed');
    }
  });

  test(`${name}: the murmur is the game's own`, { skip }, () => {
    for (const [line, own, beats] of data.tried) {
      const mine = beatsOf(data.lines[line], { ...data.murmur, spread: 0 }, own).beats;
      assert.equal(mine.length, beats.length, data.lines[line]);
      mine.forEach((b, i) => [b.at, b.seconds, b.pitch, b.loud].forEach((v, k) => assert.ok(Math.abs(v - beats[i][k]) < 0.003, `${data.lines[line]}: beat ${i}, ${k}: ${v} for ${beats[i][k]}`)));
    }
  });
}

test('the hum is a voice: it keeps the line\'s time, pauses between sentences, never clips, and no two people hum alike', () => {
  const { murmur } = read('page/talk-chalk-quarter.json'), { beats, seconds } = beatsOf('Sat down, and I\'ll not pretend otherwise. Mind the step.', murmur, 0, 3), one = new Hummed(beats, { build: 0, seed: 3 }), two = new Hummed(beats, { build: 0, seed: 9 });
  assert.ok(one.run() && two.run());
  const loud = (h, from, to) => Math.sqrt(h.data.slice(from * h.rate, to * h.rate).reduce((s, v) => s + v * v, 0) / ((to - from) * h.rate)), end = beats.findIndex((b) => b.last), pause = beats[end].at + beats[end].seconds + 0.3;
  assert.ok(one.data.every((v) => Number.isFinite(v) && Math.abs(v) <= 0.81));
  assert.ok(loud(one, beats[0].at, beats[end].at) > 0.05 && loud(one, pause, pause + 0.3) < 0.004);
  assert.ok(Math.abs(one.data.length / one.rate - seconds - 0.45) < 0.01);
  assert.ok(one.data.some((v, i) => Math.abs(v - two.data[i]) > 0.05));
  const warped = spoken(beats, 3), whole = (l) => l.reduce((s, b) => s + b.seconds, 0);
  assert.ok(Math.abs(whole(warped) - whole(beats)) < 1e-6);
});

test('a wave is for whoever is near and in front, and somebody already spoken to keeps it', () => {
  const at = (x, z) => ({ figure: { head: [x, 1.6, z] } }), near = at(0.2, 3), far = at(0, 6), behind = at(0, -2), beside = at(0.9, 3), all = [far, behind, beside, near], me = { eye: [0, 1.6, 0], yaw: 0, pitch: 0 };
  assert.equal(meant(all, me), near);
  assert.equal(meant([far, behind], me), null);
  assert.equal(meant(all, { ...me, talking: beside }), beside);
  assert.equal(meant(all, { ...me, blocked: (_, to) => to[0] === 0.2 }), beside);
});

test('what a friend says of whom they talk to is believed only when it could be so', () => {
  const size = { noon: 3, dusk: 2, lines: 5 };
  assert.deepEqual(believed(['noon', 2, 4, 10.5], size), { hour: 'noon', i: 2, line: 4, at: 10.5 });
  for (const bad of [null, 'noon', ['noon', 3, 0, 1], ['night', 0, 0, 1], ['dusk', 0, 5, 1], ['dusk', 0.5, 0, 1], ['dusk', 0, 0, NaN], ['dusk', 0, 0]]) assert.equal(believed(bad, size), null);
  assert.ok(loudAt(1) === 1 && loudAt(5) < loudAt(2) && loudAt(14) === 0);
});
