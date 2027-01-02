// Some thousand sound plans of every kind, drawn from the tools by a fixed seed over many worlds and tides, each played by the clock: none comes home with what he was sent for untried while there was time for it, and every sentence of what he then tells by rules is held against a log of what really happened, kept here and not by the errand. Run: node --test tools/web-game/minds/errand-plans.test.mjs
import assert from 'node:assert/strict';
import test from 'node:test';
import { fits } from './deeds.js';
import { Distant, Gives, isGoal, MostFilled, taleIn, wrongWith } from './errand.js';
import { worldOf } from './hears.mjs';
import { piecesOf, Tide } from './lies.js';
import { Outings } from './outings.js';
import { stepsIn } from './planning.js';
import { factsFor, toldBy, wrongTold } from './telling.js';

const world = worldOf(), { errands: data } = world, by = 'a'.repeat(20), people = Object.keys(data.doing), places = data.spots.filter((s) => s.go).map((s) => s.key), things = Object.keys(data.things), Many = 5000, First = Math.floor(Date.UTC(2027, 0, 2, 12) / Tide) * Tide;
const goal = (does, thing, to = '') => ({ does, thing, to }), Goals = [...[...places, ...Distant].map((k) => goal('see', k)), ...things.flatMap((k) => [goal('fetch', k), goal('fetch', k)]), ...people.map((k) => goal('ask', k)), goal('watch', 'raft'), ...things.flatMap((k) => people.map((to) => goal('carry', k, to)))];

function drawer(seed) {
  let s = seed;
  const next = () => ((s = (Math.imul(s, 1103515245) + 12345) >>> 0) >>> 8) / 2 ** 24;
  return { one: (list) => list[Math.floor(next() * list.length)], many: (most) => Math.floor(next() * most), chance: (p) => next() < p };
}

function planOf(d, g) {
  const steps = [], put = (tool, thing = '') => steps.push({ tool, with: thing });
  for (let i = 0, n = 1 + d.many(3); i < n && steps.length < 4; i++) {
    const who = d.one(people), what = d.one(things), spot = d.one(places);
    d.one([() => put('look', spot), () => put('look', d.one(Distant)), () => put('ask', who), () => (put('ask', who), put('go', 'told'), put('fetch', what)), () => (put('go', d.one(data.tide[what].lies)[0]), put('fetch', what)), () => put('carry', who), () => put('wait'), () => put('watch', 'raft'), () => put('go', spot), () => put({ see: 'look', fetch: 'fetch', ask: 'ask', watch: 'watch', carry: 'carry' }[g.does], g.does === 'carry' ? g.to : g.thing)])();
  }
  return [...steps.slice(0, 4), { tool: 'back', with: '' }, { tool: 'tell', with: '' }];
}

class Watched extends Outings {
  how(w, is, now) {
    const how = super.how(w, is, now), log = (w.log ??= []), says = (name, of) => (...all) => {
      const out = how[name](...all);
      log.push(of(out, ...all));
      return out;
    };
    return { ...how, sees: says('sees', (out, key) => ['sees', key, out]), takes: says('takes', (n, thing, spot) => ['takes', thing, n, spot]), puts: (to, at, many) => {
      const held = w.fetched.filter((f) => f.is === 'held');
      how.puts(to, at, many);
      log.push(['puts', to.to ?? '', held[0]?.thing, held.length - w.fetched.filter((f) => f.is === 'held').length]);
    }, loses: (spot, at, when) => {
      log.push(['drops', w.fetched.find((f) => f.is === 'held').thing, spot]);
      how.loses(spot, at, when);
    }, where: says('where', (spot, thing) => ['where', thing, spot, w.errand.steps.at(-1).with]), wants: says('wants', (id, who) => ['wants', who, id]) };
  }
}

const o = new Watched(data), { ways } = o, seat = ways.at.get('seat');
function plays(n) {
  const d = drawer(n * 7919 + 17), g = d.one(Goals), given = planOf(d, g), { steps, why } = stepsIn(given, ways);
  if (why) return null;
  const now = First + d.many(40) * Tide + d.many(Tide), w = { code: `P${d.many(500)}`, fetched: [] }, away = new Set(people.filter(() => d.chance(0.12))), halves = d.chance(0.08), soft = d.chance(0.1), odd = g.does === 'fetch' && g.thing === 'coconut' && d.chance(0.3), raft = d.chance(0.5) ? now + d.many(300) * 1000 : 0, called = d.chance(0.06) ? now + 5000 + d.many(200) * 1000 : 0, begins = piecesOf(w, now, data);
  const wants = Object.fromEntries(people.map((who) => [who, d.chance(0.15) ? null : d.one(world.left(who)).id])), is = { isHere: (who) => !away.has(who), isThere: () => true, wants: (who) => wants[who], cameIn: (a, b) => (raft > a && raft <= b ? raft : null), lit: d.many(3) };
  o.begins(w, { who: 'rar', by, goal: g, start: seat, steps, gives: d.one(Gives), halves, soft, odd, wish: odd && d.chance(0.5) ? 'moon' : '' }, now);
  let steps_ = [];
  for (let t = now, was = false; w.errand && t < now + 3600e3; t += 1000 + d.many(4000)) {
    if (called && t >= called && !was) was = true, o.back(w, by, t);
    steps_ = w.errand.steps;
    o.looks(w, is, t);
  }
  return { n, g, given, steps, w, away, halves, soft, odd, raft, called, now, wants, begins, went: steps_, log: w.log ?? [], tale: w.tales?.[by] };
}

const long = (a, b) => ways.long(a, b) / data.pace;
function isTried({ g, log, went, away, begins }) {
  const over = (tool, thing) => went.some((s) => s.tool === tool && s.with === thing && s.over && s.why !== 'called'), last = (f) => log.findLastIndex(f), got = last(([what, thing, n]) => what === 'takes' && thing === g.thing && n > 0), none = begins.every((p) => p.thing !== g.thing);
  if (g.does === 'see') return over('look', g.thing);
  if (g.does === 'ask') return over('ask', g.thing);
  if (g.does === 'watch') return over('watch', 'raft') || log.length > 0;
  if (g.does === 'carry') return log.some(([what, to, thing]) => what === 'puts' && to === g.to && thing === g.thing) || (away.has(g.to) && over('carry', g.to)) || none || log.some(([what, thing, n]) => what === 'takes' && thing === g.thing && !n);
  return none || (got >= 0 && got > last(([what, , thing]) => what === 'puts' && thing === g.thing)) || log.slice(Math.max(0, got)).some(([what, thing, n]) => what === 'takes' && thing === g.thing && !n);
}

function takes({ g }, from) {
  const spot = (k) => ways.at.get(k), via = (k, secs, then = null) => long(from, spot(k)) + secs + (then ? long(spot(k), spot(then)) + long(spot(then), seat) : long(spot(k), seat));
  if (g.does === 'see') return via(Distant.includes(g.thing) ? 'pier' : g.thing, 14);
  if (g.does === 'ask') return via(g.thing, 30);
  if (g.does === 'watch') return via('pier', 20);
  return Math.max(...data.tide[g.thing].lies.map(([k]) => via(k, 18, g.does === 'carry' ? g.to : null)));
}

const name = (k) => world.people.get(k).name, idOf = (called) => people.find((k) => name(k) === called), spotOf = (said) => [...Object.entries(data.says), ...Distant.map((k) => [k, world.called(k)])].filter(([, v]) => v.toLowerCase() === said.toLowerCase()).map(([k]) => k), lineOf = (text) => new RegExp(`^${text.replace(/[.*+?^$()|[\]\\]/g, '\\$&').replace(/\{(\w+)\}/g, '(?<$1>.+?)')}$`, 'i');
function claims() {
  const { tells: l } = data.lines, all = [], on = (lines, is) => [lines].flat().forEach((text) => all.push({ text, line: lineOf(text), is }));
  const saw = (r, k, n) => r.log.some(([what, , out]) => what === 'sees' && out.some(([x, many]) => x === k && (n === undefined || many === Number(n)))), took = (r, thing, spot) => r.log.some(([what, t, n, at]) => what === 'takes' && t === thing && n && spotOf(spot).includes(at)), failed = (r, thing) => r.log.some(([what, t, n]) => what === 'takes' && t === thing && !n), holds = (r, thing) => r.tale.has?.[0] === thing, gave = (r, who, thing) => r.log.some(([what, to, t]) => what === 'puts' && to === idOf(who) && t === thing), blind = (r, who, thing) => r.log.some(([what, t, spot, by_]) => what === 'where' && t === thing && !spot && by_ === idOf(who)), asked = (r, who) => r.went.some((s) => s.tool === 'ask' && s.with === idOf(who) && !r.away.has(s.with)), looked = (r, where) => r.log.some(([what, k]) => what === 'sees' && spotOf(where).includes(k));
  on(l.called, (r) => !!r.called && r.tale.why === 'called');
  on(l.late, (r) => r.tale.why === 'late');
  on(l.halves.see, (r, { where }) => r.halves && looked(r, where) && !looked(r, data.says[r.g.thing] ?? world.called(r.g.thing)));
  on(l.halves.fetch, (r) => r.halves && r.log.filter(([what]) => what === 'takes').length === 1);
  on(l.halves.ask, (r) => r.halves && !r.went.some((s) => s.tool === 'ask'));
  on(l.halves.watch, (r) => r.halves && r.went.find((s) => s.tool === 'watch').done - r.went.find((s) => s.tool === 'watch').begun <= 60e3);
  on(l.halves.carry, (r) => r.halves && !r.log.some(([what]) => what === 'puts'));
  on([...l.odd, ...l.wished], (r, { wish }) => r.odd && holds(r, 'coconut') && (!wish || wish.toLowerCase() === 'the moon'));
  on(l.at, (r, { where }) => looked(r, where));
  for (const [k, text] of Object.entries(l.sights)) if (text && k !== 'who') on(text, (r, { n }) => saw(r, { driftwoods: 'driftwood', coconuts: 'coconut' }[k] ?? k, n ?? (things.includes(k) ? 1 : undefined)) && (k !== 'sand' || !r.log.some(([what, at, out]) => what === 'sees' && out.some(([x]) => x === 'sand') && r.begins.some((p) => p.spot === at && !r.log.some(([x, , , s]) => x === 'takes' && s === at)))));
  on(l.sights.who, (r, { who }) => saw(r, idOf(who)) && !r.away.has(idOf(who)));
  on(l.wants, (r, { who, asks }) => asked(r, who) && world.wantOf(idOf(who), r.wants[idOf(who)]).asks === asks);
  on(l['wants nothing'], (r, { who }) => asked(r, who) && r.wants[idOf(who)] === null);
  on(l.away, (r, { who }) => r.away.has(idOf(who)));
  on(l['knew no more'], (r, { from }) => asked(r, from));
  on(l['not near'], (r, { who }) => r.halves && saw(r, idOf(who)));
  on(l['could say'], (r, { who, from }) => asked(r, from) && !r.away.has(idOf(who)) && !asked(r, who));
  on(l['not reached'], (r, { what }) => (idOf(what) ? !asked(r, what) : !looked(r, what)));
  on(l.came, (r) => r.went.some((s) => s.tool === 'watch' && r.raft > s.begun && r.raft <= s.done));
  on(l['told raft'], (r, { who }) => asked(r, who) && r.raft > r.now && r.raft < r.tale.ended);
  on(l.nobody, (r) => r.went.some((s) => s.tool === 'watch' && !(r.raft > s.begun && r.raft <= s.done)));
  on(l.gave, (r, { who }) => gave(r, who, r.g.thing));
  on(l.beside.gave, (r, { who, thing }) => gave(r, who, thing));
  on(l.beside.left, (r, { thing, where }) => r.log.some(([what, t, at]) => what === 'drops' && t === thing && spotOf(where).includes(at)));
  on(l.beside.soft, (r) => r.soft);
  on(l['given away'], (r, { who, thing }) => !r.tale.has && gave(r, who, thing));
  on(l['not there'], (r, { who, thing }) => holds(r, thing) && r.away.has(idOf(who)));
  on(l.empty, (r) => !r.tale.has && failed(r, r.g.thing));
  on(l['only asked'], (r, { who, thing }) => !r.tale.has && asked(r, who) && blind(r, who, thing));
  on(l['instead asked'], (r, { who, thing }) => holds(r, 'coconut') && asked(r, who) && blind(r, who, thing) && failed(r, thing));
  on(l['instead only asked'], (r, { who, thing }) => holds(r, 'coconut') && asked(r, who) && blind(r, who, thing));
  on(l.other, (r, { thing, other }) => holds(r, other) && thing !== other);
  on(l['no hands'], (r) => !r.tale.has);
  on(l.instead, (r, { thing }) => holds(r, 'coconut') && failed(r, thing));
  on(l.lost, (r, { where }) => holds(r, 'driftwood') && r.log.some(([what, t, at]) => what === 'drops' && t === 'driftwood' && spotOf(where).includes(at)));
  on(l.knew, (r, { who, where, thing: said }, thing = said.toLowerCase()) => holds(r, thing) && took(r, thing, where) && r.log.some(([what, t, spot, by_]) => what === 'where' && t === thing && spotOf(where).includes(spot) && by_ === idOf(who)));
  for (const thing of things) on(l[thing], (r, { where }) => holds(r, thing) && took(r, thing, where));
  on(l.nothing, () => true);
  on(l.way.met, (r, { who, doing }) => !r.away.has(idOf(who)) && data.doing[idOf(who)] === doing && r.went.some((s) => s.over && ways.passes(s.from, s.to, ways.at.get(idOf(who)))));
  on(l.way.verse, (r, { n }) => !r.soft && Number(n) > 1);
  on(l.way.tide, (r) => r.tale.ended % Tide < 3600e3);
  return all;
}

const sides = (text) => {
  const { see } = data.lines.tells.beside, at = lineOf(see).exec(text)?.groups;
  return at ? [`${data.lines.tells.at.replace('{where}', at.where)}`, at.is] : [text];
};

function heldTo(say, r, all, used) {
  const at = JSON.stringify([r.n, r.g, r.given.map((s) => `${s.tool} ${s.with}`), [...r.away], r.tale, say]);
  let left = say;
  while (left) {
    const ends = [...left.matchAll(/[.!?]"?(?= |$)/g)].map((e) => e.index + e[0].length).reverse(), end = ends.find((n) => sides(left.slice(0, n)).every((text) => all.some((c) => c.line.test(text) && c.is(r, c.line.exec(text).groups ?? {}) && used.add(c.text))));
    assert.ok(end, `not true, or a sentence nobody vouches for: ${left}\n${at}`);
    left = left.slice(end).trim();
  }
}

const Runs = Array.from({ length: Many }, (_, n) => plays(n)).filter(Boolean);

test('what he was sent for is tried, or there was no time for it; a thing on the side ends nothing', () => {
  const kinds = new Set(Runs.map((r) => r.given.map((s) => s.tool).join()));
  assert.ok(Runs.length > 3000 && kinds.size > 100, `${Runs.length} plans of ${kinds.size} kinds`);
  for (const g of Goals) assert.ok(isGoal(g, ways));
  let late = 0;
  for (const r of Runs) {
    const at = JSON.stringify([r.n, r.g, r.given.map((s) => `${s.tool} ${s.with}`), [...r.away], r.tale]);
    assert.ok(r.tale && r.tale.ended - r.now <= data.most * 1000 + 1000, at);
    assert.deepEqual(taleIn(JSON.parse(JSON.stringify(r.tale))), r.tale, at);
    assert.equal(wrongWith(r.steps, ways, { most: MostFilled }), '', at);
    if (r.halves || r.tale.why === 'called' || isTried(r)) continue;
    const back = r.went.find((s) => s.tool === 'back');
    late++;
    assert.ok(r.tale.why === 'late' && (back.begun - r.now) / 1000 + takes(r, back.from) > data.most - 10, `untried, and there was time: ${at}`);
  }
  assert.ok(late < Runs.length / 25, `${late}`);
});

test('every sentence he tells by rules is true to what happened, and the gate lets it through', () => {
  const all = claims(), used = new Set();
  for (const r of Runs) for (const n of [0, 1, 2]) {
    const say = toldBy(r.tale, world, { n });
    assert.ok(fits(say, 220, 37), say);
    assert.doesNotMatch(say + factsFor(r.tale, world), /undefined|\{/);
    heldTo(say, r, all, used);
    assert.equal(wrongTold(say, r.tale, world), '', JSON.stringify([say, r.tale]));
  }
  const never = [...new Set(all.map((c) => c.text))].filter((text) => !used.has(text));
  assert.ok(never.length < 4, `never told: ${never.join(' | ')}`);
});
