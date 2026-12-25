// Holds the page's rules with no browser: every line is the person's own from the game and none tells where the story ends; the same talk goes on whatever way it is shown; what each way lets one read near, far, looking away and with three talks at once; how large letters may be; and a raised hand that is answered.
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import test from 'node:test';
import { Answers, Circles, People } from './page/lines.js';
import { Round, meant } from './page/round.js';
import { Foot, Listens, Mouth, Over, capitalAt, clearness, phrases, shown } from './page/ways.js';

const theirs = JSON.parse(readFileSync(new URL('../walk-page/Talk/theirs.json', import.meta.url), 'utf8'))['home-village'], Tall = Math.tan((62 * Math.PI) / 360);
const lasts = (text) => {
  const words = text.split(' ').map((w, i) => ({ text: w, at: 0.15 + i * 0.32 }));
  return { words, beats: words.map((w) => ({ at: w.at, seconds: 0.2, loud: 0.5 })), seconds: words.length * 0.32 + 0.3 };
};
const village = (o = {}) => {
  const people = People.map((p) => ({ ...p, head: [p.at[0], 3.6 + { sit: 1.15, floor: 0.8, stand: 1.55 }[p.kind], p.at[2]] }));
  return new Round({ people, circles: Circles, answers: Answers, lasts, ...o });
};
const facing = (p, far, turn = 0, off = 0) => {
  const eye = [p.head[0] + Math.sin(turn) * far, 5.2, p.head[2] + Math.cos(turn) * far], d = p.head.map((v, i) => v - eye[i]);
  return { eye, yaw: Math.atan2(d[0], d[2]) + off, pitch: Math.atan2(d[1], Math.hypot(d[0], d[2])), hand: false };
};
const goes = (round, seconds, me, listens = new Listens()) => {
  for (let t = 0; t < seconds; t += 0.05) {
    const now = typeof me === 'function' ? me(round.now) : me;
    round.step(0.05, now);
    listens.step(0.05, round, now);
  }
  return listens;
};

test('every line is the person\'s own, and none tells the story\'s end', () => {
  const own = (n) => {
    const t = theirs[String(n)];
    return new Set([...t.hello, t.bye, ...t.noon, ...t.dusk, ...t.night]);
  }, by = Object.fromEntries(People.map((p) => [p.name, own(p.n)])), said = [];
  for (const c of Circles) for (const talk of c.talks) for (const [name, text] of talk) said.push([name, text]);
  for (const [name, a] of Object.entries(Answers)) for (const text of [a.hello, ...a.own, a.bye].filter(Boolean)) said.push([name, text]);
  for (const [name, text] of said) {
    assert.ok(by[name].has(text), `${name}: ${text}`);
    assert.doesNotMatch(text, /chair|rope|river|song|salt|stair|door/i);
  }
  assert.ok(said.length > 50);
});

test('the talk is the same whoever listens, until a hand is raised', () => {
  const near = village(), far = village(), of = (r) => {
    const all = [];
    r.hears = (l) => all.push(`${l.from.toFixed(1)} ${l.text}`);
    return all;
  }, a = of(near), b = of(far);
  goes(near, 120, facing(near.by.Zer, 2));
  goes(far, 120, facing(far.by.Zer, 30));
  assert.deepEqual(a, b);
  assert.ok(a.length > 12);
});

test('letters are never larger than their share of the picture, and never too small to read', () => {
  for (const far of [0.2, 0.5, 1, 1.5, 3, 5, 8]) for (const way of [Mouth, Over]) {
    const c = capitalAt(way, far, Tall);
    assert.ok(c <= way.most && c >= way.least, `${far} ${c}`);
    assert.ok(c * 1080 >= 16, `${c * 1080}`);
  }
  assert.ok(Foot.capital < 0.026);
});

test('by the mouth: words to eight metres and none past it', () => {
  const r = village(), p = r.by.Loth, line = { ...lasts('She will leak.'), id: 1, who: p, to: r.by.Sukir, circle: r.circles[2] }, at = (far) => shown(1, line, { round: r, me: facing(p, far), listens: new Listens() });
  assert.equal(at(4).much, 1);
  assert.ok(at(7.6).much > 0 && at(7.6).much < 1);
  assert.equal(at(8.2).words, 0);
});

test('at the foot: only who is looked at, or who speaks to one', () => {
  const r = village(), p = r.by.Zer, me = facing(p, 4), listens = goes(r, 9, me), fish = { circle: r.circles[1], who: r.by.Sano, to: r.by.Moralik }, whale = { circle: r.circles[0], who: p, to: r.by.Famer };
  assert.equal(shown(2, whale, { round: r, me, listens }).words, 1);
  assert.equal(shown(2, fish, { round: r, me, listens }).words, 0);
  assert.equal(shown(2, { ...fish, to: 'me' }, { round: r, me, listens }).words, 1);
});

test('overheard: one talk at a time has words, however many go on', () => {
  const r = village({ begins: [1, 1, 1] }), me = facing(r.by.Zer, 3.5, 1.2), listens = new Listens();
  let three = 0;
  for (let t = 0; t < 14; t += 0.05) {
    goes(r, 0.04, me, listens);
    const now = r.lines.filter((l) => !r.over(l)), read = now.filter((l) => shown(3, l, { round: r, me, listens }).words > 0);
    if (now.length === 3) three++;
    assert.ok(new Set(read.map((l) => l.circle)).size <= 1);
  }
  assert.ok(three > 20, `three at once in ${three} steps`);
});

test('overheard: murmur from afar, some words while one passes, all of them when one stands or looks', () => {
  assert.equal(clearness(9, true, true), 0);
  assert.ok(clearness(5, false, false) > 0.1 && clearness(5, false, false) < 0.5);
  assert.equal(clearness(5, true, false), 1);
  assert.equal(clearness(5, false, true), 1);
});

test('a line is parted where it is spoken apart, and nothing is lost', () => {
  for (const c of Circles) for (const talk of c.talks) for (const [, text] of talk) {
    const { words } = lasts(text), parts = phrases(words);
    assert.equal(parts.map(([a, b]) => words.slice(a, b).map((w) => w.text).join(' ')).join(' '), text);
    for (const [a, b] of parts) assert.ok(words.slice(a, b).map((w) => w.text).join(' ').length <= Over.phrase + 1, text);
  }
});

test('somebody looked at within four metres shows it, and nobody farther off', () => {
  const r = village(), p = r.by.Zenogok;
  goes(r, 1, facing(p, 6));
  assert.equal(p.sees, null);
  goes(r, 1, facing(p, 3.5));
  assert.ok(p.minds && p.sees !== null);
});

test('a raised hand is answered: they stop, say hello, then one thing of their own, and good-bye when one goes', () => {
  const r = village(), p = r.by.Sano, said = [];
  r.hears = (l) => l.to === 'me' && said.push(l.text);
  goes(r, 9, facing(p, 3));
  goes(r, 0.6, { ...facing(p, 3), hand: true });
  assert.equal(r.mine.who, p);
  goes(r, 12, facing(p, 3));
  assert.deepEqual(said, [Answers.Sano.hello, Answers.Sano.own[0]]);
  goes(r, 0.6, { ...facing(p, 3), hand: true });
  goes(r, 8, facing(p, 3));
  assert.equal(said.length, 3);
  goes(r, 6, facing(p, 7));
  assert.equal(said.at(-1), Answers.Sano.bye);
  goes(r, 6, facing(p, 7));
  assert.equal(r.mine, null);
});

test('their own talk waits while one of them answers, and goes on after', () => {
  const r = village({ begins: [1, 60, 60] }), p = r.by.Zer, all = [];
  r.hears = (l) => all.push(l);
  goes(r, 5, facing(p, 3));
  goes(r, 0.6, { ...facing(p, 3), hand: true });
  goes(r, 9, facing(p, 3));
  const from = r.mine.from;
  assert.ok(!all.some((l) => l.circle && l.from > from + 0.1));
  goes(r, 12, { ...facing(p, 14), yaw: 0 });
  assert.ok(all.some((l) => l.circle && l.from > from + 9));
});

test('of two side by side the one looked at is meant', () => {
  const r = village();
  for (const p of r.people) for (const far of [1.5, 3, 4.5]) assert.equal(meant(r.people, facing(p, far, p.turn + (p.kind === 'stand' ? 1.4 : 0)))?.name, p.name);
});

test('past five metres a raised hand gets a hand, and no words', () => {
  const r = village(), p = r.by.Loth, said = [];
  r.hears = (l) => l.to === 'me' && said.push(l);
  goes(r, 1, { ...facing(p, 8), hand: true });
  assert.ok(p.hails > 0);
  goes(r, 5, facing(p, 8));
  assert.equal(said.length, 0);
});
