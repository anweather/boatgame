// The paper table held against the kit: its words and numbers are the print's, its storms keep the signs' rule, and the kit's own three written-out plays come to the kit's own sums.
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { test } from 'node:test';
import { Pages, page } from './make.mjs';
import { Fire, Households, Landings, LastSet, Numbered, Rules, Things, Verse, signOf, stormOf } from './page/kit.js';
import { Ids, Pieces, ashore, copyOf, freeColumn, fresh, inZone, lay, nextDay, numbers, packed, refusal, report, sail, sweep, unpacked } from './page/moves.js';

const print = readFileSync(new URL('../../docs/design/paper/print/P16-a-new-home.html', import.meta.url), 'utf8');
const words = (html) => html.replace(/<svg[\s\S]*?<\/svg>/g, ' ').replace(/<[^>]*>/g, ' ').replace(/&#x27;/g, "'").replace(/&[lr]dquo;/g, '"').replace(/\s+/g, ' ').replace(/ ([.,:)])/g, '$1');
const drawn = [...print.matchAll(/<text[^>]*>([^<]*)<\/text>/g)].map((m) => m[1]).join(' ').replace(/\s+/g, ' ');
const Room = 298;
const play = (chart, set) => {
  const state = fresh(chart, set, ['A', 'B']);
  return {
    state,
    load: (deck, ...ids) => ids.forEach((id) => { const to = deck === 'tow' ? { zone: 'tow' } : { zone: deck, col: freeColumn(state, id, deck, freeStart(state, id, deck)) }; assert.equal(refusal(state, id, to), '', id); lay(state, id, to); }),
    until: (day) => { while (state.day < day) nextDay(state); },
    land: () => { sail(state, 'C'); ashore(state, Room); sail(state, 'home'); },
  };
};
const freeStart = (state, id, deck) => { for (let c = 0; c <= 12 - Pieces[id].squares; c++) if (freeColumn(state, id, deck, c) === c) return c; return 0; };

test('every rule, saying and card is the print, word for word', () => {
  const said = words(print);
  for (const [name, rule] of Rules) for (const part of rule.split(/<\/p>|<\/li>|<\/td>|<\/th>/).map(words).map((w) => w.trim()).filter(Boolean)) assert.ok(said.includes(part), `${name}: ${part}`);
  for (const h of Households) assert.ok(said.includes(h.says), h.name);
  for (const t of Things) for (const l of [t.came, t.left]) assert.ok(said.includes(l), t.name);
  for (const l of [Fire.opens]) assert.ok(said.includes(l));
  for (const [title, text] of Object.values(Numbered)) assert.ok(drawn.includes(`${title} ${text}`), title);
  for (const l of Object.values(Landings)) assert.ok(drawn.includes(l.front) && drawn.includes(l.back), l.name);
  for (const l of Verse) assert.ok(drawn.includes(l), l);
});
test('24 people and 31 squares of things, eight of them dear', () => {
  assert.equal(Households.reduce((n, h) => n + h.folk.length, 0), 24);
  assert.equal(Things.reduce((n, t) => n + t.squares, 0), 31);
  assert.equal(Things.filter((t) => t.of).length, 8);
});
test('every prepared storm keeps the signs\' rule, and no two are the same', () => {
  const all = new Set();
  for (let set = 3; set <= LastSet; set++) {
    const storm = stormOf(set), strikes = storm.indexOf('storm') + 1;
    all.add(storm.join());
    assert.match(storm.join(), /^(swell,){1,3}(cloud,){1,3}(birds,){1,3}(towers,){1,3}still,storm,storm$/);
    for (const [sign, soonest, latest] of [['swell', 5, 13], ['cloud', 4, 10], ['birds', 3, 7], ['towers', 2, 4], ['still', 1, 1]]) { const wait = strikes - storm.indexOf(sign) - 1; assert.ok(wait >= soonest && wait <= latest, `${set} ${sign} ${wait}`); }
  }
  assert.equal(all.size, LastSet - 2);
  assert.deepEqual([signOf(1, 10), signOf(1, 11), signOf(1, 12), signOf(1, 13), signOf(2, 3), signOf(2, 5)], ['still', 'storm', 'storm', 'fair', 'storm', 'fair']);
});
test('the kit\'s careful play: four dear things, nobody worn, day 31', () => {
  const t = play('one', 1);
  t.load('lower', 'fishers', 'growers', 'weavers'); t.load('open', 'reef', 'boatwrights', 'young');
  t.until(5); t.state.turned.C = true; t.land(); t.until(10);
  t.load('lower', 'mender', 'couple', 'tools', 'nuts', 'net', 'loom');
  t.until(14); sweep(t.state, 'open'); t.land();
  const n = numbers(t.state);
  assert.deepEqual([n.dear, n.worn, n.roof], [4, 0, 31]);
});
test('the kit\'s play with the storm first: four dear things, everyone worn, day 48', () => {
  const t = play('two', 2);
  t.load('lower', 'tools', 'nuts', 'net', 'loom', 'food');
  t.until(3); sweep(t.state, 'home'); sweep(t.state, 'open');
  assert.equal(inZone(t.state, 'sea').length, 7);
  t.until(5); t.load('open', 'growers', 'fishers', 'weavers');
  t.until(10); t.state.turned.C = true; t.land(); t.until(15);
  t.load('lower', 'mender', 'couple', 'reef', 'boatwrights', 'young'); t.until(19); t.land();
  const n = numbers(t.state);
  assert.deepEqual([n.dear, n.worn, n.roof, t.state.crossings], [4, 8, 48, 2]);
});
test('paper refuses only two pieces on one square', () => {
  const t = play('one', 1);
  t.load('open', 'growers', 'fishers');
  assert.equal(freeColumn(t.state, 'reef', 'open', 8), -1);
  assert.equal(freeColumn(t.state, 'young', 'open', 9), 10);
  assert.ok(refusal(t.state, 'reef', { zone: 'open', col: -1 }));
  t.load('tow', 'canoe');
  assert.ok(refusal(t.state, 'oldcanoe', { zone: 'tow' }));
});
test('a job counts once, and carried back it never was', () => {
  const t = play('one', 1);
  t.load('open', 'loom', 'post');
  assert.deepEqual([t.state.loaded.length, t.state.turn], [2, 0]);
  lay(t.state, 'post', { zone: 'home', x: 0, y: 0 });
  assert.deepEqual([t.state.loaded, t.state.turn], [['loom'], 1]);
});
test('a table copied as text is laid out again as it was, and other text is not', () => {
  const t = play('one', 40);
  t.load('open', 'loom');
  const game = { state: t.state, moves: [{ t: 1000, day: 1, text: 'x' }], notes: { name: 'Te Ao – ☀' }, past: [copyOf(t.state)], began: 0 };
  assert.deepEqual(unpacked(`Hello,\n${packed(game).replace(/(.{76})/g, '$1\n')}\n`), { ...game, past: [] });
  assert.equal(unpacked('hello'), null);
  assert.match(report(game), /Te Ao/);
  assert.equal(Ids.length, 20);
});
test('the made page asks for nothing outside itself', () => {
  for (const made of Object.keys(Pages).map(page)) {
  assert.doesNotMatch(made, /https?:|\bsrc=|<link|^import |^export /m);
  assert.doesNotMatch(made, /Math\.random/);
  }
});
