// The paper table held against the kit: its words and numbers are the print's, its storms keep the signs' rule, and the kit's own three written-out plays come to the kit's own sums.
import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import { test } from 'node:test';
import { Pages, page } from './make.mjs';
import { Charts, Fire, Households, Landings, LastSet, Numbered, OnTheLedge, Plays, Rules, Things, Words, Verse, signOf, stormOf } from './page/kit.js';
import { Ids, Pieces, Square, Tall, ashore, copyOf, fireSteps, freeColumn, fresh, inZone, land, lay, lookPast, nextDay, numbers, packed, placesOf, refusal, report, sail, shoreLay, sweep, unpacked } from './page/moves.js';

const print = readFileSync(new URL('../../docs/design/paper/print/P16-a-new-home.html', import.meta.url), 'utf8'), writeUp = readFileSync(new URL('../../docs/design/paper/P16-a-new-home.md', import.meta.url), 'utf8').replace(/\*\*/g, '').replace(/\s+/g, ' ');
const words = (html) => html.replace(/<svg[\s\S]*?<\/svg>/g, ' ').replace(/<[^>]*>/g, ' ').replace(/&#x27;/g, "'").replace(/&[lr]dquo;/g, '"').replace(/\s+/g, ' ').replace(/ ([.,:)])/g, '$1');
const drawn = [...print.matchAll(/<text[^>]*>([^<]*)<\/text>/g)].map((m) => m[1]).join(' ').replace(/\s+/g, ' ');
const Room = 262;
const play = (chart, set) => {
  const state = fresh(chart, set, ['A', 'B']);
  return {
    state,
    load: (deck, ...ids) => ids.forEach((id) => { const to = deck === 'tow' ? { zone: 'tow' } : { zone: deck, col: freeColumn(state, id, deck, freeStart(state, id, deck)) }; assert.equal(refusal(state, id, to), '', id); lay(state, id, to); }),
    until: (day) => { while (state.day < day) nextDay(state); },
    land: (place = 'C') => { sail(state, place); ashore(state); },
    home: (day) => { while (state.day < day) nextDay(state); sail(state, 'home'); },
  };
};
const freeStart = (state, id, deck) => { for (let c = 0; c <= 12 - Pieces[id].squares; c++) if (freeColumn(state, id, deck, c) === c) return c; return 0; };

test('every rule, saying and card is the print, word for word', () => {
  const said = words(print);
  for (const [name, rule] of Rules) for (const part of rule.split(/<\/p>|<\/li>|<\/td>|<\/th>/).map(words).map((w) => w.trim()).filter(Boolean)) assert.ok(said.includes(part), `${name}: ${part}`);
  for (const h of Households) assert.ok(said.includes(h.says), h.name);
  for (const t of Things) for (const l of [t.came, t.left]) assert.ok(said.includes(l), t.name);
  for (const l of [Fire.opens, OnTheLedge.opens, Words.landing, ...Object.values(OnTheLedge).flatMap((one) => [one.came, one.left]).filter(Boolean)]) assert.ok(said.includes(l), l);
  for (const [title, text] of Object.values(Numbered)) assert.ok(drawn.includes(`${title} ${text}`), title);
  for (const l of Object.values(Landings)) assert.ok(drawn.includes(l.front) && drawn.includes(l.back), l.name);
  for (const l of Verse) assert.ok(drawn.includes(l), l);
});
test('the rules are the write-up too, word for word', () => {
  for (const [name, rule] of Rules.filter(([title]) => title !== 'Two examples' && title !== "The storm's signs")) for (const part of rule.split(/<\/p>|<\/li>/).map(words).map((w) => w.trim()).filter(Boolean)) assert.ok(writeUp.includes(part), `${name}: ${part}`);
});
test('play two\'s chart names no landing, and round the point is drawn once the island is found', () => {
  const state = fresh('two', 2, ['A']);
  assert.deepEqual(placesOf(state).map((p) => p.mark), [undefined, '1', '2', '3', '4', '5', '6', '7']);
  assert.ok(Object.values(Landings).every((l) => !JSON.stringify(Charts.two).includes(l.name) && !Plays.two.words.includes(l.name)));
  state.turned[7] = true;
  assert.equal(placesOf(state).at(-1).under, 'round the point');
  const sum = Rules.at(-1)[1];
  assert.ok(Object.values(Landings).every((l) => !sum.includes(l.name)));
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
test('the kit\'s careful play: four dear things, nobody worn, day 30', () => {
  const t = play('one', 1);
  t.load('lower', 'fishers', 'growers', 'weavers'); t.load('open', 'reef', 'boatwrights', 'young');
  t.until(5); land(t.state, 'C'); t.land(); t.home(9);
  t.load('lower', 'mender', 'couple', 'tools', 'nuts', 'net', 'loom');
  t.until(11); sweep(t.state, 'open'); t.until(13); t.land();
  const n = numbers(t.state);
  assert.deepEqual([n.dear, n.worn, n.roof], [4, 0, 30]);
});
test('the kit\'s play with the storm first: four dear things, everyone worn, day 47', () => {
  const t = play('two', 2);
  t.load('lower', 'tools', 'nuts', 'net', 'loom', 'food');
  t.until(3); sweep(t.state, 'home'); sweep(t.state, 'open');
  assert.equal(inZone(t.state, 'sea').length, 7);
  t.until(5); t.load('open', 'growers', 'fishers', 'weavers');
  t.until(10); land(t.state, 'C'); t.land(); t.home(14);
  t.load('lower', 'mender', 'couple', 'reef', 'boatwrights', 'young'); t.until(18); t.land();
  const n = numbers(t.state);
  assert.deepEqual([n.dear, n.worn, n.roof, t.state.crossings], [4, 8, 47, 2]);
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
test('the kit\'s play for the heart: all eight dear things, five households worn, day 39', () => {
  const t = play('one', 1);
  t.load('lower', 'growers', 'fishers', 'weavers'); t.load('open', 'post', 'loom'); t.load('tow', 'canoe');
  t.until(4); land(t.state, 'A'); t.land('AB'); t.home(7);
  t.load('lower', 'tools', 'nuts', 'net', 'oldcanoe', 'toys', 'fire'); assert.equal(t.state.loaded.length, 6);
  t.until(8); t.load('open', 'mender', 'couple', 'reef', 'boatwrights', 'young');
  t.until(11); t.land('AB');
  const n = numbers(t.state);
  assert.deepEqual([n.dear, n.worn, n.roof], [8, 5, 39]);
});
test('at home a thing moved between decks or carried off again is one job, and moved along its deck none', () => {
  const t = play('one', 1);
  t.load('open', 'loom', 'post');
  lay(t.state, 'post', { zone: 'open', col: 8 });
  assert.equal(t.state.loaded.length, 2);
  lay(t.state, 'post', { zone: 'lower', col: 0 });
  lay(t.state, 'post', { zone: 'home', x: 0, y: 0 });
  assert.deepEqual([t.state.loaded.length, t.state.turn, t.state.lastJob], [4, 0, 1]);
});
test('coming home puts everything ashore for no job, and the day\'s six are left for loading', () => {
  const t = play('one', 1);
  t.load('open', 'young'); t.until(3); sail(t.state, 'sea1'); t.home(5);
  ashore(t.state);
  assert.equal(t.state.loaded.length, 0);
  t.load('open', 'young', 'loom');
  assert.equal(t.state.loaded.length, 2);
  lay(t.state, 'loom', { zone: 'home', x: 0, y: 0 });
  assert.equal(t.state.loaded.length, 3);
});
test('a landing on a day of the storm: the sea takes its due from the open deck, then the rest comes ashore', () => {
  const t = play('one', 1);
  t.load('open', 'loom', 'young'); t.load('lower', 'tools', 'couple'); t.load('tow', 'canoe');
  t.until(12); land(t.state, 'C'); t.land();
  assert.deepEqual([inZone(t.state, 'sea'), inZone(t.state, 'new'), t.state.worn], [['loom', 'canoe'], ['young', 'couple', 'tools'], { young: true }]);
});
test('a landing looked at in passing costs a day and binds nobody; one chosen counts', () => {
  const { state } = play('one', 1);
  lookPast(state, 'A');
  assert.deepEqual([state.day, state.turned.A, state.landing, numbers(state).adds], [2, true, null, 0]);
  land(state, 'B');
  assert.deepEqual([state.landing, numbers(state).adds], ['B', 0]);
  land(state, 'A');
  assert.equal(numbers(state).adds, 6);
});
test('on the Ledge the first fire has no beach, no shallows and no trees', () => {
  const { state } = play('one', 1), read = () => fireSteps(state).map((step) => (step.kind === 'thing' ? (Pieces[step.thing.id].squares > 2 ? '' : step.thing.came) + step.thing.left : step.text)).join(' ');
  assert.match(read(), /beach.*shallows/);
  land(state, 'B');
  assert.doesNotMatch(read(), /beach|shallows|sand|tree|coconut|from the water/);
});
test('ashore everything lies in rows, and no piece over another', () => {
  for (const ids of [Ids, Ids.slice(0, 8), [...Ids].reverse(), ['loom']]) {
    const { state } = play('one', 1);
    ids.forEach((id) => lay(state, id, { zone: 'new' }));
    const { scale, at } = shoreLay(state, Room), boxes = ids.map((id) => [at[id][0], at[id][1], at[id][0] + Pieces[id].squares * Square * scale, at[id][1] + Tall * scale]);
    for (const [i, a] of boxes.entries()) {
      assert.ok(a[2] <= 860 && a[3] <= Room, `${ids[i]} is off the shore`);
      for (const b of boxes.slice(i + 1)) assert.ok(a[2] <= b[0] + .01 || b[2] <= a[0] + .01 || a[3] <= b[1] || b[3] <= a[1], ids[i]);
    }
  }
});
test('a table kept before the south island had its number is laid out again', () => {
  const old = fresh('two', 2, ['A']);
  delete old.landing; delete old.cameHome;
  Object.assign(old, { ship: 'AB', turned: { 1: true, 4: true, B: true } });
  const { state } = unpacked(packed({ state: old, moves: [], notes: {}, began: 0 }));
  assert.deepEqual([state.ship, state.landing, state.turned[7]], ['7', 'B', true]);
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
