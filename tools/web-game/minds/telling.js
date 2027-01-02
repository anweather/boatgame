// What is told of an errand when it is over. Its facts come from the tale alone (factsFor: for a mind, in the words of steering/words.json); by rules he tells it with the lines of errands.json (toldBy); and whatever a mind makes of it is held against the tale (wrongTold): he says he has what he has and nothing else, finds nothing where nothing was, names whom he asked and what it was about. Colour is his own. Here too the lines with which he goes, goes by halves, or does not. No browser, no server.
import { filled } from './steering.js';

const spotIn = (world, key) => world.errands.spots.find((s) => s.key === key)?.name ?? world.called(key), saysIn = (world, key) => world.errands.says[key] ?? world.called(key), many = (n, w) => w.counts?.[n - 1] ?? String(n);
const takenIn = (tale) => tale.found.filter(([what]) => what === 'took').map(([, thing]) => thing), isHad = ({ goal, has }) => has?.[0] === goal.thing;

export const wantIn = (world, tale) => {
  const [, who, , id] = tale.found.find(([what]) => what === 'wants') ?? [];
  return who ? { who, want: id ? world.wantOf(who, id) : null } : null;
};

export const goalCalled = (world, { does, thing, to = '' }) => filled(world.steering.words.errand.goals[does], { thing: does === 'see' ? spotIn(world, thing) : world.called(thing), to: to && world.called(to) });

export function factsFor(tale, world) {
  const { errand: w } = world.steering.words, f = w.facts, out = [], put = (name, slots) => out.push(filled(f[name], slots)), called = (k) => world.called(k);
  put('asked', { goal: goalCalled(world, tale.goal) });
  if (tale.odd) put('odd');
  if (tale.halves) put('halves');
  for (const [what, thing, n, spot] of tale.found) {
    if (what === 'saw') put('saw', { what: world.people.has(thing) ? called(thing) : Object.hasOwn(world.errands.things, thing) ? `${called(thing)}${n > 1 ? filled(f.times, { n }) : ''}` : filled(w.sights[thing], { n }), spot: spotIn(world, spot) });
    if (what === 'took') put('took', { thing: called(thing), spot: spotIn(world, spot), more: n > 1 ? f['one more'] : '' });
    if (what === 'lost') put('lost', { spot: spotIn(world, spot) });
    if (what === 'knows') put('knows', { thing: called(thing), spot: spotIn(world, spot) });
    if (what === 'heard') put('heard', { who: called(thing), from: called(spot) });
    if (what === 'came') put('came');
    if (what === 'gave') put('gave', { who: called(thing), thing: called(spot) });
  }
  const w_ = wantIn(world, tale);
  if (w_) put(w_.want ? 'wants' : 'wants nothing', { who: called(w_.who), asks: w_.want?.asks });
  for (const [, thing, why, spot] of tale.failed) put(`failed ${why}`, { thing: called(why === 'nothing' ? tale.goal.thing : thing), spot: spotIn(world, spot), who: called(thing) });
  if (tale.has) put(tale.laid ? 'laid' : 'has', { thing: called(tale.has[0]) });
  else if (['fetch', 'carry'].includes(tale.goal.does) && !tale.found.some(([what]) => what === 'gave')) put('empty');
  if (tale.why) put(tale.why);
  put(tale.long > 1 ? 'long' : 'short', { n: tale.long });
  return out.map((x) => `- ${x}`).join('\n');
}

const No = /\b(no|not|none|nothing|never|nobody|nowhere|without|empty|only|cannot)\b|n't\b/i, Claims = /\b(brought|bring|have|has|got|found|took|carried|carry|here|hold|holding|take|yours|picked|lay|lies|lying|saw|there (is|was|are|were))\b/i;
const Things = { driftwood: /\b(drift ?wood|wood|sticks?|logs?|branch(es)?)\b/i, coconut: /\b(coconuts?|nuts?)\b/i, other: /\b(gold|treasures?|pearls?|coins?|chests?|maps?|swords?|keys?|bottles?|letters?|rings?|jewels?|silver|wrecks?|skulls?|bones?|caves?|doors?|footprints?|monsters?|sharks?|whales?|dolphins?|ghosts?|pirates?)\b/i }, Common = new Set('that this then them there with would could should somebody one ones long look take good well have been from over into your mine'.split(' '));
const sentences = (say) => say.split(/(?<=[.!?\u2026])\s+|,\s+but\s+|;\s+/), wordsOf = (text) => text.toLowerCase().match(/[a-z]{4,}/g)?.filter((x) => !Common.has(x)) ?? [];

export function wrongTold(say, tale, world) {
  const seen = new Set([...takenIn(tale), ...tale.found.filter(([what]) => ['saw', 'knows', 'gave'].includes(what)).flatMap(([, a, , b]) => [a, b])]), claims = (is, known) => !known && sentences(say).some((s) => is.test(s) && Claims.test(s) && !No.test(s) && !/\?/.test(s));
  const denies = (thing, word) => tale.found.some(([what, a]) => ['saw', 'took'].includes(what) && a === thing) && !tale.failed.some(([, a, why]) => a === thing && why === 'none') && new RegExp(`\\b(no|not any|never any|not one|not a single)\\s+(\\w+\\s+)?(${word})\\b`, 'i').test(say);
  if (denies('driftwood', 'drift ?wood|wood|sticks?') || denies('coconut', 'coconuts?')) return 'not so';
  if (claims(Things.driftwood, seen.has('driftwood')) || claims(Things.coconut, seen.has('coconut')) || claims(Things.other, false)) return 'not so';
  if (tale.has && !Things[tale.has[0]].test(say)) return 'not told';
  if (!tale.has && tale.goal.does === 'fetch' && !No.test(say)) return 'not told';
  const own = wantIn(world, tale), names = (who) => new RegExp(`\\b(${who}|she|he|her|him)\\b`, 'i').test(say);
  if (!own) return tale.goal.does === 'ask' && !No.test(say) && tale.failed.length ? 'not told' : '';
  if (!names(own.who)) return 'not told';
  if (!own.want) return No.test(say) ? '' : 'not told';
  const about = new Set([own.want.asks, own.want.shown, own.want.why, own.want.thing ?? '', own.want.id].flat().flatMap((x) => wordsOf(typeof x === 'string' ? x : (x.say ?? ''))));
  return wordsOf(say).some((x) => about.has(x) || about.has(x.replace(/s$/, ''))) ? '' : 'not told';
}

const pickIn = (list, lately, n) => [list].flat().find((l, i, all) => !lately.includes(all[(i + n) % all.length])) && [list].flat().map((_, i, all) => all[(i + n) % all.length]).find((l) => !lately.includes(l)) || [list].flat()[n % [list].flat().length];

export function toldBy(tale, world, { lately = [], n = 0 } = {}) {
  const { tells: l } = world.errands.lines, pick = (name, slots = {}) => filled(pickIn(l[name], lately, n), slots), { goal: { does, thing } } = tale, out = [], where = (k) => saysIn(world, k), own = wantIn(world, tale), sights = tale.found.filter(([what]) => what === 'saw').map(([, k, many_]) => (k === 'way' ? l.sights.way : world.people.has(k) ? filled(l.sights.who, { who: world.people.get(k).name }) : filled(l.sights[many_ > 1 && l.sights[`${k}s`] ? `${k}s` : k] ?? '', { n: many_ }))).filter(Boolean), gone = tale.failed.find(([, , why]) => why === 'none')?.[3];
  if (tale.why) out.push(pick(tale.why));
  if (tale.halves) out.push(pick('halves'));
  if (tale.odd && tale.has) return [...out, pick('odd')].join(' ');
  if (does === 'see' && sights.length) out.push(`${filled(l.at, { where: where(thing) })} ${sights.slice(0, 2).join(' ')}`);
  if (does === 'ask' && own) out.push(own.want ? filled(l.wants, { who: world.people.get(own.who).name, asks: own.want.asks }) : filled(l['wants nothing'], { who: world.people.get(own.who).name }));
  if (does === 'ask' && !own && !tale.why) out.push(sights.length && tale.halves ? filled(l['not asked'], { who: world.people.get(thing).name }) : filled(l.away, { who: world.people.get(thing).name }));
  if (does === 'watch') out.push(tale.found.some(([what]) => what === 'came') ? pick('came') : pick('nobody'));
  if (does === 'carry' && tale.found.some(([what]) => what === 'gave')) out.push(filled(l.gave, { who: world.people.get(tale.goal.to).name }));
  else if (['fetch', 'carry'].includes(does)) {
    const lost = tale.found.find(([what]) => what === 'lost');
    if (!tale.has) out.push(pick('empty'));
    else if (!isHad(tale)) out.push(pick(tale.failed.some(([, , why]) => why === 'nothing') ? 'instead asked' : 'instead'));
    else if (lost) out.push(filled(l.lost, { where: where(lost[3]) }));
    else if (gone && tale.found.some(([what]) => what === 'knows')) out.push(filled(l.knew, { where: where(takenAt(tale)) }));
    else out.push(filled(pickIn(l[thing], lately, n), { where: where(takenAt(tale)) }));
  }
  return out.filter(Boolean).join(' ') || pick('nothing');
}
const takenAt = (tale) => tale.found.findLast(([what]) => what === 'took')?.[3] ?? 'far';

export function goesBy({ no = '', halves = false, odd = false, goal = null }, world, { lately = [], n = 0 } = {}) {
  const { goes: l } = world.errands.lines, name = no || (halves ? 'halves' : odd ? 'odd' : goal?.does ?? 'see');
  return filled(pickIn(l[name] ?? l.see, lately, n), { where: goal ? saysIn(world, goal.thing) : '' });
}

export function whereGone({ does, thing, at, by, name = '' }, who, world) {
  const { gone: l } = world.errands.lines, where = does === 'see' || !at ? saysIn(world, does === 'see' ? thing : 'about') : saysIn(world, at);
  return [filled(l[who] ?? l.other, { where }), by === 'you' ? l['by you'] : by === 'there' ? (name ? filled(l['by name'], { name }) : l['by another']) : ''].filter(Boolean).join(' ');
}
