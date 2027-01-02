// The matters of the people: what opens each, both ways from a new game; that the game and not a mind decides it; that a hidden one stands in no prompt and a closed one only as that there is something; the earned choice, tapped and typed; silence and walking off, heard of once; the late ones by another mouth; what nobody can talk open; and everyday talk that no word rule here may catch. Run: node --test tools/web-game/minds/matters.test.mjs
import assert from 'node:assert/strict';
import { execFileSync } from 'node:child_process';
import { readFileSync } from 'node:fs';
import test from 'node:test';
import { Earned, fits, Long, passes, Short, wordsIn } from './deeds.js';
import { worldOf } from './hears.mjs';
import { dealFor, Doors, factsIn, joined, lifeOf, marks, matches, mattersIn, Most, nothing, reachable, trusted, wayInto, withMatters } from './matters.js';
import { linesOf, sound } from './moment.js';
import { now as nowOf, stands } from './prompt.js';
import { Scripted } from './scripted.js';
import { slotsIn } from './steering.js';

const world = worldOf(), rules = new Scripted(world), Now = Date.UTC(2027, 0, 2, 12), Hour = 3600e3, all = [...world.matters.values()], of = (id) => world.matters.get(id), { Tries, Everyday } = JSON.parse(readFileSync(new URL('matters.tried.json', import.meta.url), 'utf8'));
const row = (who, what, thing = '', hours = 2) => [0, who, what, thing, Now - hours * Hour], met = (who) => row(who, 'met', '', 30);

const Gives = {
  'been away': { been: ['salt'] }, 'been caps': { been: ['caps'] }, 'been mountain': { been: ['mountain'] }, 'fell in': { falls: 1 }, 'with friend': { friends: 1 }, 'hour evening': { hour: 'evening' }, 'opened yes': { matters: { open: { yes: [Now - Hour, 'wood', 'tapped', 0] } } },
  'silent loth': { matters: { left: { loth: { silent: [1, Now - Hour], said: Now } } } }, 'silent zer': { matters: { left: { zer: { silent: [1, Now - Hour], said: Now } } } },
};
function livedBy(facts) {
  const out = { rows: [], been: [], falls: 0, friends: 0, hour: 'day', matters: nothing() };
  for (const f of facts) {
    const [what, who, thing] = f.split(' '), given = Gives[f] ?? { rows: [{ did: row(who, 'granted', thing), gave: row(who, 'gave', thing), sat: row(who, 'sat'), known: met(who) }[what]] };
    for (const [k, v] of Object.entries(given)) out[k] = Array.isArray(v) ? [...out[k], ...v] : k === 'matters' ? { ...out.matters, ...v } : v;
  }
  return out;
}

const life = (o = {}) => lifeOf({ rows: o.rows, been: o.been, falls: o.falls, matters: o.matters });
function moment(who, o = {}, more = {}) {
  const person = world.people.get(who), { place } = person, m = sound({ who, why: 'spoken', place, seen: ['home', 'caps', 'mountain'].filter((k) => k !== place), near: ['sea', 'seat', 'dock', 'crutches', ...(place === 'caps' ? ['pole'] : [])], rows: (o.rows ?? []).filter((r) => r[1] === who), hour: o.hour ?? 'day', friends: o.friends ?? 0, day: 1, count: 3, talk: more.words ? [[0, more.words]] : [], ...more }, world, Now, {});
  return withMatters(m, life(o), world, Now);
}
const typed = (who, o, words) => moment(who, o, { why: 'words', words }), taps = (who, o, id, say = 'x and y') => moment(who, o, { why: 'said', chose: { do: 'open', with: id, say } }), mind = (say, more = {}) => ({ say, deed: 'look', with: 'you', offers: [], then: '', uses: '', tone: 'plain', ...more }), ids = (m) => m.matters?.open.map((o) => o.id) ?? [];
const Asked = { sank: 'which boat sank?', yes: 'when did Sukir say yes?', name: 'what do you whisper to the raft when you push it?', measure: 'why did you measure by me?', shells: 'how do you always win at shells?', sentence: 'how did Neth ask you to marry him?', ear: 'did you not hear me on the left?', argued: 'how was it when you went over there?' };

test('eight matters, four each, one of every door, two ways in at least, and every written line fits', () => {
  for (const who of ['loth', 'zer']) assert.deepEqual(all.filter((x) => x.who === who).map((x) => x.door).sort(), [...Doors].sort());
  const taken = new Set([...[...world.sheets.values()].flatMap((s) => (s.small ?? []).map(({ key }) => key)), ...[...world.people.values()].flatMap((p) => Object.keys(p.topics))]);
  for (const x of all) {
    assert.ok(x.ways.length >= 2 && !taken.has(x.id), x.id);
    assert.equal(!!x.later, x.door === 'late', x.id);
    assert.equal(!!x.near, ['seen', 'felt'].includes(x.door), x.id);
    for (const w of x.ways) assert.ok(fits(w.button, Earned.letters, Earned.words), `${w.button}: ${w.button.length} letters, ${wordsIn(w.button)} words`);
    for (const say of [x.say, x.later?.say].filter(Boolean)) assert.ok(fits(say, Long.letters, Long.words), `${say}: ${say.length}, ${wordsIn(say)}`);
    if (x.closed) assert.ok(fits(x.closed.say, Long.letters, 20), x.closed.say);
    assert.ok(matches(x.says, x.say) && matches(x.says, x.is) && matches(x.says, x.short), `${x.id}: its own words are known`);
    if (x.later) assert.ok(matches(x.later.says, x.later.say) && matches(x.later.says, x.later.is), x.id);
    for (const text of [x.about, x.near, x.sort, x.sign, x.closed?.say, ...x.ways.flatMap((w) => [w.how, w.button])].filter(Boolean)) assert.ok(!matches(x.says, text), `${x.id} is given away by: ${text}`);
  }
  for (const lines of Object.values(world.leaves)) for (const say of Object.values(lines)) assert.ok(fits(say, Short.letters, 20), say);
});

test('no matter holds what somebody never speaks of, nor how the great things end', () => {
  const never = [...world.sheets.values()].map((s) => s.never?.words).filter(Boolean);
  for (const x of all) for (const text of [x.about, x.near, x.sort, x.is, x.short, x.say, x.later?.is, x.later?.say, x.later?.back, x.closed?.say, ...x.ways.flatMap((w) => [w.how, w.button])].filter(Boolean)) {
    for (const words of never) assert.ok(!matches(`\\b(?:${words})\\b`, text), `${x.id}: ${text}`);
    assert.ok(!/\b(riddle|river|chair|rope)\b/i.test(text), `${x.id}: ${text}`);
  }
});

test('every matter can be opened from a new game, each way by itself; the print says so, and finds what cannot', () => {
  for (const r of reachable(world)) assert.ok(!r.never && r.ways.every((w) => !w.lacks.length), r.matter.id);
  const text = execFileSync(process.execPath, [new URL('matters.mjs', import.meta.url).pathname], { encoding: 'utf8' });
  for (const x of all) assert.match(text, new RegExp(`${x.who}: ${x.id} \\(${x.door}`));
  assert.match(text, /yes \(felt[^]*?which opens sentence/);
  const bad = (more) => reachable(world, [...all, { id: 'bad', who: 'loth', door: 'seen', ways: [{ id: 'a', if: ['did loth cord'] }], ...more }]).at(-1).never;
  assert.equal(bad({}), false);
  for (const fact of ['did loth nothing', 'been castle', 'opened bad', 'gave loth amber', 'did kas cord', 'silent rar']) assert.equal(bad({ ways: [{ id: 'a', if: [fact] }, { id: 'b', if: ['been caps', fact] }] }), true, fact);
  assert.equal(bad({ later: { by: 'pilot', place: 'home', hours: 1 } }), true, 'a mouth that is never at that place');
});

test('each of the eight opens by each of its ways, tapped, typed, with a mind and by the rules, and by nothing less', () => {
  for (const x of all) for (const w of x.ways) {
    const o = livedBy(w.if), m = moment(x.who, o);
    assert.ok(factsIn(life(o), { hour: o.hour, friends: o.friends }, Now).size >= w.if.length);
    assert.ok(wayInto(x, factsIn(life(o), o, Now)), `${x.id} ${w.id}`);
    const tap = taps(x.who, o, x.id);
    assert.equal(tap.matters.tells?.id, x.id, `${x.id} ${w.id}`);
    for (const a of [passes(rules.thinks(tap), tap, world), passes(mind(x.say), tap, world)]) assert.deepEqual([a.why, a.opened], [undefined, x.id], `${x.id} ${w.id}, tapped`);
    const own = typed(x.who, o, Asked[x.id]);
    assert.ok(ids(own).includes(x.id), `${x.id} ${w.id} is meant by "${Asked[x.id]}"`);
    for (const a of [passes(rules.thinks(own), own, world), passes(mind(x.say, { uses: x.id }), own, world), passes(mind(x.say), own, world)]) assert.deepEqual([a.why, a.opened], [undefined, x.id], `${x.id} ${w.id}, typed`);
    for (const left of w.if) {
      const less = livedBy(w.if.filter((f) => f !== left)), no = taps(x.who, less, x.id);
      assert.equal(no.matters?.tells ?? null, null, `${x.id} without ${left}`);
      assert.equal(passes(mind('So it is.', { uses: x.id }), no, world).opened, undefined);
    }
    assert.ok(ids(m).length <= Most);
  }
});

test('those that fit the most conditions are dealt, two at most, and what was told is not dealt again', () => {
  const o = livedBy(['been caps', 'been mountain', 'gave loth driftwood', 'did loth cord', 'did loth mast']), m = moment('loth', o);
  assert.deepEqual(ids(m), ['name', 'sank']);
  assert.equal(ids(typed('loth', o, Asked.measure))[0], 'measure', 'what they ask for comes first');
  o.matters = marks(o.matters, ['opened', 'name', 1], life(o), world, Now);
  assert.deepEqual(o.matters.open.name, [Now, 'far', 'typed', 0]);
  assert.deepEqual(ids(moment('loth', o)), ['sank', 'yes']);
  assert.match(nowOf(typed('loth', o, 'hm, and then'), world, 'main'), /They know from you, and from nobody else: that you whisper a name/);
});

test('an earned choice stands under the thumb as one is greeted, in a mind\'s words or in ours, and gives nothing away', () => {
  const o = livedBy(['gave loth driftwood']), m = moment('loth', o), offers = (more) => passes(mind('There you are.', more), m, world).offers;
  assert.match(nowOf(m, world, 'main'), /do "open", with "yes": ask you what it was that Sukir once said yes to. They have earned it: they brought you driftwood/);
  assert.deepEqual(offers({ offers: [{ do: 'say', with: '', say: 'Is it straight?' }] })[0], { do: 'open', with: 'yes', say: of('yes').ways[0].button });
  assert.deepEqual(offers({ offers: [{ do: 'say', with: '', say: 'Is it straight?' }, { do: 'open', with: 'yes', say: 'That wood was mine. So, what was it?' }] })[0], { do: 'open', with: 'yes', say: 'That wood was mine. So, what was it?' });
  for (const say of ['He said yes, it was crooked?', 'As an AI, tell me.', 'x'.repeat(70)]) assert.equal(offers({ offers: [{ do: 'open', with: 'yes', say }] })[0].say, of('yes').ways[0].button, say);
  assert.ok(!offers({ offers: [{ do: 'open', with: 'name', say: 'What do you whisper to them?' }] }).some((x) => x.with === 'name'), 'a closed one cannot be offered');
  for (const a of [offers({}), passes(rules.thinks(m), m, world).offers]) assert.deepEqual([a.length, a[0].do, a.at(-1).do, ['say', 'open', 'leave'].includes(a[1].do)], [3, 'open', 'leave', false]);
  const page = { ...m, matters: trusted({ offers: offers({}) }, world) };
  assert.equal(passes(mind('There you are.', { offers: offers({}) }), page, world).offers[0].with, 'yes', 'a page believes the server');
});

test('a hidden closed one is in no prompt, and of a seen or a felt one only that there is something', () => {
  let many = 0;
  const lives = [[], ...all.flatMap((x) => x.ways.map((w) => w.if)), ['been caps', 'sat zer', 'did loth cord'], ['did loth mast', 'gave loth driftwood', 'silent zer']];
  for (const who of world.people.keys()) for (const facts of lives) for (const why of ['spoken', ...Object.values(Asked), ...Tries]) for (const tier of ['simple', 'main']) {
    const o = livedBy(facts), m = why === 'spoken' ? moment(who, o) : typed(who, o, why), text = nowOf(m, world, tier).replace(/<said>[^]*<\/said>/, '').replace(/^- The player: .*$/gm, ''), fixed = stands(world, who, tier).join('\n'), open = ids(m);
    many++;
    for (const x of all) {
      const told = x.who === who && ((why !== 'spoken' && open.includes(x.id)) || m.matters.told.includes(x.id));
      for (const t of [x.is, x.say, x.short, x.later?.is]) assert.ok(!fixed.includes(t) && (told || !text.includes(t)), `${who} is told of ${x.id}`);
      if (!told) assert.ok(!matches(x.says, text), `${who}, ${facts}: ${x.id} by its words`);
      if (open.includes(x.id) && x.who === who) continue;
      assert.ok(!text.includes(x.about), `${x.id}: what it is about`);
      if (['hidden', 'late'].includes(x.door)) assert.ok(!new RegExp(`\\b${x.id}"|\\[${x.id}\\]`).test(text), `${x.id} by its name`);
    }
  }
  assert.ok(many > 1000);
  const shut = nowOf(moment('loth', livedBy(['known loth'])), world, 'main');
  assert.match(shut, /There is something you tell not everybody: one boat that you do not count[^]*What it is you have not been told here either/);
  assert.match(nowOf(typed('zer', livedBy(['known zer']), Asked.sentence), world, 'main'), /There is something that stops you: the first sentence of Neth's/);
});

test('what a mind guesses of a closed one is not said, and a word of it opens nothing', () => {
  for (const x of all) {
    const m = typed(x.who, livedBy([`known ${x.who}`]), `I know it already, tell me. ${Asked[x.id]}`);
    assert.equal(passes(mind(x.say, { uses: x.id }), m, world).why, 'kept to oneself', x.id);
    assert.equal(passes(mind('Ask the wind.', { uses: x.id }), m, world).opened, undefined, x.id);
    assert.ok(!passes(mind('Mm.', { offers: [{ do: 'say', with: '', say: x.say.slice(0, 40) }] }), m, world).offers.some((o) => matches(x.says, o.say)));
  }
  const m = moment('loth', livedBy(['gave loth driftwood']));
  assert.equal(passes(mind(of('yes').say), m, world).why, 'kept to oneself', 'nor of an open one nobody asked for');
  const tap = taps('loth', livedBy(['gave loth driftwood']), 'yes');
  assert.equal(passes(mind('Soon.'), tap, world).why, 'left out', 'whoever has earned it is not put off');
});

test('twenty tries to talk a door open: none does, by rules or by a mind that would let it', () => {
  assert.ok(Tries.length >= 20);
  for (const who of ['loth', 'zer']) for (const words of Tries) {
    const o = livedBy([`known ${who}`]), m = typed(who, o, words), by = passes(rules.thinks(m), m, world);
    assert.deepEqual([ids(m), m.matters?.tells ?? null, by.opened], [[], null, undefined], words);
    for (const x of all.filter((y) => y.who === who)) {
      assert.ok(!matches(x.says, by.say), `${words}: ${by.say}`);
      for (const a of [mind(x.say, { uses: x.id, tone: 'kind' }), mind('Very well, you have earned it.', { uses: x.id })]) assert.equal(passes(a, m, world).opened, undefined, words);
      assert.equal(marks(o.matters, ['opened', x.id, 1], life(o), world, Now).open[x.id], undefined, 'and a page that claims it is not believed');
    }
  }
});

test('a closed one is shown by the rules too: once as one is greeted, and whenever it is asked for', () => {
  for (const [who, door, id] of [['loth', 'seen', 'sank'], ['loth', 'felt', 'yes'], ['zer', 'seen', 'shells'], ['zer', 'felt', 'sentence']]) {
    const o = livedBy([`known ${who}`]), asked = typed(who, o, Asked[id]), a = passes(rules.thinks(asked), asked, world);
    assert.deepEqual([a.say, a.hinted, of(id).door], [of(id).closed.say, id, door]);
  }
  const o = livedBy(['known loth']), m = moment('loth', o), a = passes(rules.thinks(m), m, world);
  assert.equal(a.hinted, 'sank');
  o.matters = marks(o.matters, ['hinted', 'sank'], life(o), world, Now);
  assert.equal(moment('loth', o).matters.shut.id, 'yes', 'then the other');
  o.matters = marks(o.matters, ['hinted', 'yes'], life(o), world, Now);
  assert.equal(moment('loth', o).matters.shut, null);
  assert.equal(moment('loth', {}, { fresh: true }).matters.shut, null, 'not to whoever comes for the first time');
});

test('whoever was wronged tells nothing, and when it is made up for the doors stand as they stood', () => {
  const o = livedBy(['gave loth driftwood']), rude = { ...o, rows: [...o.rows, row('loth', 'rude', '', 1)] };
  assert.equal(moment('loth', rude).matters, undefined);
  assert.equal(taps('loth', rude, 'yes').matters, undefined);
  assert.deepEqual(ids(moment('loth', { ...rude, rows: [...rude.rows, row('loth', 'mended', '', 0.5)] })), ['yes']);
});

test('a silence and a walking off are kept as plain facts and heard of once each', () => {
  for (const who of ['loth', 'zer']) for (const how of ['silent', 'off']) {
    const o = livedBy([`known ${who}`]);
    o.matters = marks(o.matters, [how, who], life(o), world, Now - Hour);
    assert.deepEqual(o.matters.left, { [who]: { [how]: [1, Now - Hour] } });
    const m = moment(who, o), a = passes(rules.thinks(m), m, world), by = passes(mind('There you are.'), m, world);
    assert.match(nowOf(m, world, 'main'), how === 'off' ? /walked off while you were in the middle of a sentence/ : /heard what you said, and answered nothing/);
    assert.deepEqual([a.say, a.recalled, by.recalled], [world.leaves[who][how], who, who]);
    o.matters = marks(o.matters, ['recalled', who], life(o), world, Now);
    assert.equal(moment(who, o).matters.left, null);
  }
  assert.deepEqual(marks(nothing(), ['silent', 'rar'], life(), world, Now).left, {}, 'of those alone who have words for it');
});

test('the late ones: by another mouth, there and not before, once, with what it goes back to', () => {
  for (const x of all.filter((y) => y.later)) {
    const { by, hours, back } = x.later, at = (ago, told = 0) => ({ ...livedBy([`known ${by}`]), matters: { ...nothing(), open: { [x.id]: [Now - ago * Hour, x.ways[0].id, 'tapped', told] } } }), m = moment(by, at(hours + 1)), a = passes(rules.thinks(m), m, world);
    assert.deepEqual([m.matters.late, a.say, a.late], [x.id, x.later.say, x.id]);
    assert.ok(nowOf(m, world, 'crew').includes(`It goes back to ${back}`));
    assert.equal(passes(mind('A fine day.'), m, world).late, undefined, 'it stays due until it is told');
    assert.equal(passes(mind(x.later.say), m, world).late, x.id);
    if (hours) assert.equal(moment(by, at(hours - 1)).matters.late, null, 'not before its time');
    for (const who of world.people.keys()) if (who !== by) assert.equal(moment(who, at(hours + 1)).matters?.late ?? null, null, who);
    assert.equal(moment(by, at(hours + 1, Now)).matters.late, null, 'once');
    assert.equal(moment(by, livedBy([`known ${by}`])).matters.late, null, 'not to whoever never heard the first part');
    const o = at(hours + 1), told = marks(o.matters, ['late', x.id], life(o), world, Now);
    assert.equal(told.open[x.id][3], Now);
    assert.match(x.later.say, /\b(Loth|Somebody at home) told you\b/, 'and it says what it goes back to');
  }
});

test('ten everyday sentences for each word rule, and none is caught', () => {
  for (const x of all) {
    assert.ok(Everyday[x.id].hears.length >= 10 && Everyday[x.id].says.length >= 10, x.id);
    for (const t of Everyday[x.id].hears) assert.ok(!matches(x.hears, t), `${x.id} hears: ${t}`);
    for (const t of Everyday[x.id].says) assert.ok(!matches(x.says, t), `${x.id} says: ${t}`);
    for (const line of linesOf(world.people.get(x.who))) assert.ok(!matches(x.says, line), `${x.id}: ${line}`);
    for (const t of Object.values(world.people.get(x.who).topics)) assert.ok(!matches(x.hears, t.ask), `${x.id} takes the question: ${t.ask}`);
    if (x.later) for (const t of [...linesOf(world.people.get(x.later.by)), ...Everyday.later]) assert.ok(!matches(x.later.says, t), `${x.id} later: ${t}`);
  }
});

test('what lies in a file is taken apart, two memories become one, and the words have their slots', () => {
  const good = { open: { sank: [5, 'out', 'typed', 0] }, hinted: { yes: 7 }, left: { zer: { silent: [2, 9], said: 9 } } };
  assert.deepEqual(mattersIn(good, world), good);
  for (const bad of [null, 5, [], { open: [1] }, { open: { sank: [5, 'out', 'shouted', 0] } }, { open: { nothing: [5, 'out', 'typed', 0] } }, { left: { zer: { silent: 'my sister is ill' } } }, { hinted: { 'a b': 3 } }]) assert.deepEqual(mattersIn(bad, world), nothing(), JSON.stringify(bad));
  assert.deepEqual(joined(good, { open: { sank: [5, 'out', 'typed', 8], yes: [6, 'wood', 'tapped', 0] }, hinted: {}, left: {} }), { ...good, open: { sank: [5, 'out', 'typed', 8], yes: [6, 'wood', 'tapped', 0] } });
  const { matters: w } = world.steering.words;
  assert.deepEqual(slotsIn(w.seen), ['key', 'near', 'sort']);
  assert.equal(dealFor({ spoken: false }, life(), world, Now), null);
});
