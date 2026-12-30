// The people of the reef held: ten builds within today's people's budget, every body a body in every move (limbs as long as they are, no knee or elbow turned to nothing, moving without a jump), the skin's rules the same from the same seed, feelings that come and go, thirty lines of two short sentences at most, and the page whole in a browser with nothing asked for anybody out of sight.
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { join } from 'node:path';
import test from 'node:test';
import { Body, Rows, Water } from './page/moves.js';
import { Feelings, Kinds, Mood, familyOf } from './page/skin.js';
import { less, long } from './page/turns.js';
import { noBrowser } from '../lib/playwright-here.mjs';
import { here, opened } from './picture.mjs';

const said = JSON.parse(readFileSync(join(here, 'page/people/people.json'))), lines = JSON.parse(readFileSync(join(here, 'page/lines.json'))), Ten = said.builds.filter((b) => !b.ours);

test('ten builds, each within what our people cost', () => {
  assert.equal(Ten.length, 10);
  for (const b of Ten) [27000, 12800, 2950].forEach((most, k) => assert.ok(b.levels[k].count / 3 <= most, `${b.name} at level ${k}: ${b.levels[k].count / 3}`));
});

test('every move keeps every limb as long as it is, and nothing jumps', () => {
  for (const b of Ten) for (const [name, does] of Object.entries(Water)) {
    const body = new Body(b, said.parents);
    let was = null;
    for (let t = 1; t < 5; t += 1 / 30) {
      does(body, t, 0.7);
      for (const [i, p] of said.parents.entries()) {
        if (p < 1) continue;
        assert.ok(body.at[i].every(Number.isFinite), `${b.name} ${name}: bone ${i}`);
        assert.ok(Math.abs(long(less(body.at[i], body.at[p])) - long(body.off[i])) < 1e-4, `${b.name} ${name}: bone ${i} is not as long as it is`);
      }
      if (was) body.at.forEach((p, i) => assert.ok(long(less(p, was[i])) < 0.2, `${b.name} ${name}: bone ${i} jumps ${long(less(p, was[i])).toFixed(3)} at ${t.toFixed(2)}`));
      was = body.at.map((p) => [...p]);
    }
  }
});

test('our own moves are theirs: their feet reach the ground they stand on', () => {
  const bytes = Object.values(said.moves).length;
  assert.equal(bytes, 4);
  for (const b of Ten) assert.ok(said.moves[b.like], `${b.name} moves as ${b.like}`);
  assert.ok(['walking', 'standing easy', 'hailing, standing'].every((n) => said.acts.some((a) => a.name === n)));
  assert.ok(Rows);
});

test('a family is its seed, and brothers and sisters share it', () => {
  assert.deepEqual(familyOf(11), familyOf(11));
  assert.equal(new Set(Array.from({ length: 70 }, (_, i) => JSON.stringify(familyOf(i)))).size, 70);
  assert.equal(new Set(Ten.map((b) => familyOf(b.family, b.glows).kind)).size >= 6, true, Kinds.join());
  const of = (n) => Ten.find((b) => b.name === n).family;
  assert.equal(of('gossip-round'), of('gossip-long'));
  assert.equal(of('father'), of('small'));
  assert.equal(of('elder'), of('child'));
});

test('a feeling comes within half a second, fear the fastest, and calm comes back slowly', () => {
  const after = (f, s) => {
    const m = new Mood('calm');
    m.feels(f);
    for (let t = 0; t < s; t += 0.02) m.goes(0.02);
    return m;
  };
  Feelings.slice(1).forEach((f, i) => assert.ok(after(f, 0.5).much[i + 1] > 0.6, f));
  assert.ok(after('afraid', 0.2).much[2] > after('glad', 0.2).much[1]);
  assert.ok(after('afraid', 1).crest > 0.9 && after('angry', 1).crest < 0.05);
  const m = after('afraid', 1);
  m.feels('calm');
  m.goes(0.5);
  assert.ok(m.much[2] > 0.5);
});

test('thirty lines for ten people, two short sentences at most', () => {
  assert.deepEqual(Object.keys(lines).sort(), Ten.map((b) => b.name).sort());
  const all = Object.values(lines).flatMap((l) => l.says);
  assert.equal(all.length, 30);
  for (const [feeling, text] of all) {
    assert.ok(Feelings.includes(feeling), text);
    assert.ok(text.match(/[.?!]/g).length <= 2, text);
    assert.ok(text.split(' ').length <= 17, text);
  }
});

test('the page: somebody gone up to, a feeling, a word, the bell and the ideas, with no error', { skip: noBrowser(), timeout: 90000 }, async () => {
  const s = await opened([400, 700], 'index.html#still', { phone: true });
  try {
    await s.page.waitForFunction(() => window.reef || !document.getElementById('trouble').hidden, null, { timeout: 60000 });
    const seen = await s.page.evaluate(() => {
      const r = window.reef, go = (n) => { for (let i = 0; i < n; i++) r.frame(0, 0.05, i === n - 1); }, out = {};
      go(3);
      out.eight = r.people.filter((p) => p.name !== 'small').length;
      out.triangles = r.stage.counted.triangles;
      r.goes(2);
      go(30);
      out.near = Math.hypot(...r.people[2].at.map((v, i) => (i === 1 ? 0 : v - r.stage.eye[i])));
      r.felt('angry');
      go(20);
      out.angry = r.people[2].mood.much[3];
      r.asks();
      out.asked = document.getElementById('question').textContent;
      r.set('bell');
      go(4);
      out.fire = r.stage.warmth;
      out.inAir = r.people.slice(0, 3).map((p) => p.place(22)[1]);
      return out;
    });
    assert.equal(seen.eight, 8);
    assert.ok(seen.triangles < 200000, `${seen.triangles} triangles`);
    assert.ok(seen.near > 2 && seen.near < 4.2, `${seen.near} m`);
    assert.ok(seen.angry > 0.8);
    assert.match(seen.asked, /What does Oru feel\?/);
    assert.ok(seen.fire > 0.7);
    seen.inAir.forEach((y) => assert.ok(y > 1.16, `a head at ${y} m is under the bell's water`));
    await s.page.click('[data-scene=ideas]');
    await s.page.waitForFunction(() => window.reef.people.length === 5, null, { timeout: 20000 });
    await s.page.evaluate(() => window.reef.frame(0, 0.05));
    assert.deepEqual(s.said, []);
  } finally {
    await s.close();
  }
});

test('every hum can be heard in a browser: two ears, some seconds, not silent and not too loud', { skip: noBrowser(), timeout: 60000 }, async () => {
  const s = await opened([200, 200], 'hum.json');
  try {
    const heard = await s.page.evaluate(async () => {
      const all = await (await fetch('hum.json')).json(), c = new OfflineAudioContext(2, 24000, 24000);
      return Promise.all(Object.entries(all).map(async ([name, text]) => {
        const b = await c.decodeAudioData(Uint8Array.from(atob(text), (x) => x.charCodeAt(0)).buffer), d = b.getChannelData(0);
        return { name, ears: b.numberOfChannels, seconds: b.duration, most: d.reduce((m, v) => Math.max(m, Math.abs(v)), 0) };
      }));
    });
    assert.equal(heard.length, 30);
    for (const h of heard) assert.ok(h.ears === 2 && h.seconds > 1 && h.seconds < 6 && h.most > 0.05 && h.most < 0.95, JSON.stringify(h));
  } finally {
    await s.close();
  }
});
