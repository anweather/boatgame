// The people, the places and the week are whole and fit one another: every wish can be granted by deeds that exist with things that are there, everybody's words are short enough, nobody waits for a player, and no file names anything of the story.
import assert from 'node:assert/strict';
import { readFileSync, readdirSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import test from 'node:test';
import { foreign } from '../../site/cut.mjs';
import { now, people, read, shape, stays, wordsIn, wrong } from './put.mjs';

const here = dirname(fileURLToPath(import.meta.url)), all = people(), one = Object.values(all), places = read('places.json'), open = places.open, answer = read('answer.json'), week = read('storyteller.json');
const minds = Object.keys(answer.deeds), theirs = answer.players;
const there = (at, thing) => open[at].things[thing] || all[thing];

test('eight people: two main, two who come aboard, four simple', () => {
  assert.equal(one.length, 8);
  for (const [tier, n] of [['main', 2], ['crew', 2], ['simple', 4]]) assert.equal(one.filter((p) => p.tier === tier).length, n, tier);
  for (const p of one) assert.ok(open[p.home].lives.includes(p.key), p.key);
  for (const [k, p] of Object.entries(open)) for (const who of p.lives) assert.equal(all[who]?.home, k, who);
});

test('each is less than a page, with six short lines of their own', () => {
  const said = new Set();
  for (const p of one) {
    assert.ok(wordsIn(JSON.stringify([p.is, p.day, p.good, p.bad, p.speaks, p.lines, p.likes, p.avoids, p.hands, p.never])) < 400, p.key);
    assert.equal(p.lines.length, 6, p.key);
    for (const l of p.lines) {
      assert.ok(wordsIn(l) <= answer.bounds.line, l);
      assert.ok(!said.has(l), l);
      said.add(l);
    }
    for (const k of [...Object.keys(p.likes), ...Object.keys(p.avoids)]) assert.ok(all[k] && k !== p.key, `${p.key}: ${k}`);
    assert.equal(p.grows.five.length, 5, p.key);
    for (const k of ['stranger', 'known', 'relied', 'wrong', 'gone', 'mended']) assert.ok(p.grows[k], `${p.key}: ${k}`);
  }
});

test('every wish is shown, granted by what is there, leaves a mark, and does without a player', () => {
  for (const p of one) for (const size of ['small', 'middling', 'large']) {
    const w = p.wants[size];
    for (const k of ['what', 'shows', 'mark', 'else']) assert.ok(w[k], `${p.key} ${size}: ${k}`);
    for (const b of w.by) {
      assert.ok(theirs.includes(b.does) && open[b.at], `${p.key} ${size}: ${JSON.stringify(b)}`);
      assert.ok(all[b.with] || open[b.at].things[b.with]?.does.includes(b.does), `${p.key} ${size}: nobody can ${b.does} ${b.with} at ${b.at}`);
      if (b.does === 'sail') assert.ok(b.to === 'round' || open[b.to], b.to);
      if (b.does === 'come') assert.notEqual(all[b.with].aboard, 'never', b.with);
    }
  }
});

test('the words fit: 700 for a simple mind, 1,500 for the main one', () => {
  for (const p of one) {
    assert.ok(wordsIn(stays(p, 'simple')) <= 700, `${p.key} ${wordsIn(stays(p, 'simple'))}`);
    assert.ok(wordsIn(stays(p)) <= 1500, p.key);
    assert.equal(stays(p), stays(structuredClone(p)), 'the same every time');
  }
});

test('the week goes on by itself', () => {
  assert.deepEqual(week.days.map((d) => d.day), [1, 2, 3, 4, 5, 6, 7]);
  for (const d of week.days) {
    assert.ok(d.alone && d.moves.length > 2, `day ${d.day}`);
    for (const [who, size] of Object.entries(d.wants)) assert.ok(all[who].wants[size], `${d.day} ${who}`);
    for (const m of [...d.moves, ...d.turns.flatMap((t) => t.then)]) {
      assert.ok(all[m.who] && week.parts.includes(m.part) && minds.includes(m.does) && open[m.at], JSON.stringify(m));
      assert.ok(there(m.at, m.with), JSON.stringify(m));
      assert.ok(all[m.who].home === m.at || all[m.who].aboard !== 'never', JSON.stringify(m));
    }
    for (const t of d.turns) assert.ok(theirs.includes(t.if.does) && t.so, JSON.stringify(t));
  }
  const { opposite, owes, left } = week.between;
  assert.ok(opposite.length && owes.length && left.length && week.days.some((d) => d.missing));
});

test('a new place is an entry and nothing else', () => {
  const more = { ...open, skerry: { name: 'the skerry', lives: [], things: { bell: { what: 'a bell', does: ['haul'] } } } }, wish = { by: [{ does: 'haul', with: 'bell', at: 'skerry' }] };
  for (const b of wish.by) assert.ok(more[b.at].things[b.with].does.includes(b.does));
  const m = { where: 'At home.', hour: 'Noon.', near: 'nobody', doing: 'sitting', wish: 'large', does: ['nothing', 'point'], with: ['skerry'], theirs: ['walk'], they: 'look at you.' }, someone = { ...all.zer, wants: { large: { what: 'To hear the bell on the skerry.', shows: 'She listens that way.', ...wish } } };
  assert.match(now(someone, m), /bell on the skerry/);
});

test('an answer is held to what is there', () => {
  const m = { does: ['nothing', 'sit', 'say'], with: ['dock-end', 'raft'], theirs: ['sit', 'walk', 'say'] }, good = { does: 'sit', with: 'dock-end', says: '', ways: { one: { does: 'sit', with: 'dock-end', words: 'Sit down too' }, two: { does: 'say', with: 'dock-end', words: 'What is out there?' }, away: { does: 'walk', with: 'raft', words: 'Back to the raft' } } };
  assert.deepEqual(wrong(good, m), []);
  assert.ok(wrong({ ...good, does: 'fly' }, m).length);
  assert.ok(wrong({ ...good, with: 'castle' }, m).length);
  assert.ok(wrong({ ...good, says: 'Of course! I would be happy to help you with that today.' }, m).length);
  assert.ok(wrong({ ...good, ways: { ...good.ways, one: { does: 'say', with: 'raft', words: 'Tell me' } } }, m).includes('no deed among the ways'));
  const s = shape(m, 'main', all.zer.plan);
  assert.deepEqual(s.required, ['does', 'with', 'says', 'ways', 'later']);
  assert.deepEqual(s.properties.does.enum, m.does);
});

test('nothing of the story is in any file', () => {
  const secret = /evening door|old song|new home|great storm|ruin|the arch\b/i;
  for (const f of readdirSync(here).filter((f) => f.endsWith('.json') || f.endsWith('.md'))) {
    const text = readFileSync(join(here, f), 'utf8');
    assert.equal(foreign(text), null, f);
    assert.ok(!secret.test(text), f);
  }
});
