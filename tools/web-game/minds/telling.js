// What is told of an errand when it is over. Its facts come from the tale alone (factsFor: for a mind, in the words of steering/words.json); by rules he tells it with the lines of errands.json (toldBy); and whatever a mind makes of it is held against the tale (wrongTold): he says no find, no number and nobody that the tale has not, nothing of what is hidden but that it is there, and of somebody he asked what they want. What is in his hand may go unnamed, for one sees it, and a boast that nobody can take for true is his own. Here too the lines with which he goes, goes by halves, or does not. No browser, no server.
import { filled } from './steering.js';

const spotIn = (world, key) => world.errands.spots.find((s) => s.key === key)?.name ?? world.called(key), saysIn = (world, key) => world.errands.says[key] ?? world.called(key);
const isHad = ({ goal, has }) => has?.[0] === goal.thing;

export const wantIn = (world, tale) => {
  const [, who, , id] = tale.found.find(([what]) => what === 'wants') ?? [];
  return who ? { who, want: id ? world.wantOf(who, id) : null } : null;
};

export const goalCalled = (world, { does, thing, to = '' }) => filled(world.steering.words.errand.goals[does], { thing: does === 'see' ? spotIn(world, thing) : world.called(thing), to: to && world.called(to) });

const passedBy = (tale) => (tale.way?.met ?? []).filter((who) => !askedIn(tale).has(who) && !tale.found.some(([what, k, , spot]) => (what === 'gave' && k === who) || (what === 'saw' && (spot === who || k === who))));
const sightsOf = (tale) => tale.found.filter(([what]) => what === 'saw').reduce((by, [, thing, n, spot]) => by.set(spot, [...(by.get(spot) ?? []).filter(([k]) => k !== thing), [thing, n]]), new Map()), isThing = (world, k) => Object.hasOwn(world.errands.things, k);

export function factsFor(tale, world) {
  const { errand: w } = world.steering.words, f = w.facts, out = [], put = (name, slots) => out.push(filled(f[name], slots)), called = (k) => world.called(k), named = (k) => (world.errands.says[k] ? spotIn(world, k) : called(k)), counted = (thing, n) => `${called(thing)}${n > 1 ? filled(f.times, { n }) : ''}`, { way } = tale;
  if (tale.odd) put(tale.wish ? 'wished' : 'odd', { wish: world.errands.wishes[tale.wish]?.is });
  else put('asked', { goal: goalCalled(world, tale.goal) });
  if (tale.odd && tale.has) put('odd had');
  if (tale.soft) put('soft');
  if (tale.halves && !tale.why) out.push(f.halves[tale.goal.does]);
  for (const [, thing, why, spot] of tale.failed) if (why !== 'nothing') put(`failed ${why}`, { thing: called(thing), spot: spotIn(world, spot), who: called(thing) });
  const seen = new Set();
  for (const [what, thing, n, spot, from = ''] of tale.found) {
    if (what === 'saw' && !seen.has(spot)) {
      const all = sightsOf(tale).get(spot), is = all.filter(([k]) => !world.people.has(k)).map(([k, many]) => (isThing(world, k) ? counted(k, many) : filled(w.sights[k], { n: many })));
      seen.add(spot);
      if (is.length) put('saw', { what: is.join(f.and), spot: spotIn(world, spot) });
      for (const [k] of all) if (world.people.has(k)) put('saw one', { who: called(k) });
    }
    if (what === 'took') put('took', { thing: called(thing), spot: spotIn(world, spot), more: n > 1 ? f['one more'] : '' });
    if (what === 'lost') put('lost', { spot: spotIn(world, spot) });
    if (what === 'left') put('left', { thing: called(thing), spot: spotIn(world, spot) });
    if (what === 'knows') put('knows', { thing: called(thing), spot: spotIn(world, spot), from: called(from || 'kas') });
    if (what === 'unknown') put(isThing(world, thing) ? 'none seen' : 'unknown', { thing: isThing(world, thing) ? thing : named(thing), from: called(from) });
    if (what === 'where') put('where', { who: called(thing), from: called(from) });
    if (what === 'told') put(['nothing', 'raft', 'noraft'].includes(thing) ? `told ${thing}` : 'told', { what: isThing(world, thing) ? counted(thing, n) : '', spot: spotIn(world, spot), from: called(from) });
    if (what === 'heard') put('heard', { who: called(thing), from: called(spot) });
    if (what === 'came') put('came');
    if (what === 'gave') put('gave', { who: called(thing), thing: called(spot) });
  }
  const own = wantIn(world, tale);
  if (own) put(own.want ? 'wants' : 'wants nothing', { who: called(own.who), asks: own.want?.asks });
  if (tale.has) put(tale.laid ? 'laid' : 'has', { thing: called(tale.has[0]) });
  else if (['fetch', 'carry'].includes(tale.goal.does)) put('empty');
  if (tale.why) put(tale.why);
  for (const who of passedBy(tale)) put('met', { who: called(who), doing: world.errands.doing[who] });
  if (way?.verse) put('verse', { n: way.verse });
  if (way?.tide) put(`tide ${way.tide}`);
  put(tale.long > 1 ? 'long' : 'short', { n: tale.long });
  return out.map((x) => `- ${x}`).join('\n');
}

const No = /\b(no|not|none|nothing|never|nobody|nowhere|without|empty|only|cannot)\b|n't\b/i, Claims = /\b(brought|bring|have|has|got|found|took|carried|carry|here|hold|holding|take|yours|picked|lay|lies|lying|saw|there (is|was|are|were))\b/i, Meets = /\b(saw|seen|found|met|spotted|brought|caught|there (is|was|are|were)|lay|lies|stood|stands)\b/i;
const Things = { driftwood: /\b(drift ?wood|wood|sticks?|logs?|branch(es)?)\b/i, coconut: /\b(coconuts?|nuts?)\b/i, other: /\b(gold|treasures?|pearls?|coins?|chests?|maps?|swords?|keys?|bottles?|letters?|rings?|jewels?|silver|wrecks?|skulls?|bones?|caves?|doors?|footprints?|shells?)\b/i };
const Beasts = /\b(sharks?|whales?|dolphins?|monsters?|ghosts?|pirates?|(a|an|the|some|two|another|old|young|strange) (\w+ )?(man|men|woman|women|boy|girl|child|stranger|sailor|king|queen|lady|friend)s?)\b/i;
const Shapes = /\b(houses?|huts?|roofs?|doors?|gates?|walls?|windows?|bells?|towers?|temples?|shrines?|stairs?|steps|statues?|stones?|graves?|tombs?|caves?|holes?|wells?|lamps?|lanterns?|lights?|fires?|trees?|ships?|boats?|animals?|cows?|goats?|(big|small|tall|round|old|wide|dark|white|red) (one|as|thing)|made of|looks? like|it (is|was|must be|may be|might be|could be) an?)\b/i;
const Counts = { two: 2, three: 3, four: 4, five: 5, six: 6, seven: 7, eight: 8, nine: 9, ten: 10, eleven: 11, twelve: 12, dozen: 12, twenty: 20, thirty: 30, forty: 40, fifty: 50, sixty: 60, hundred: 100, hundreds: 100, thousand: 1000, second: 2, third: 3, fourth: 4, fifth: 5, sixth: 6, seventh: 7, eighth: 8, ninth: 9, tenth: 10 }, Counted = new RegExp(`\\b(${Object.keys(Counts).join('|')}|\\d+)\\b(?=\\W*(\\w*))`, 'gi'), Verses = /^(verses?|lines?|songs?)$/i, OfHis = /^(legs?|arms?|feet|foot|hands?|eyes?|ears?|knees?|toes?|fingers?|shoulders?|thoughts?|ends?|minds?|things?|one|times?)$/i;
const wordsIn = (text) => text.split(/\s+/).filter(Boolean).length, sentences = (say) => say.split(/(?<=[.!?\u2026]["']?)\s+|,\s+but\s+|;\s+/), unquoted = (say, asks) => (asks ? say.split(asks).join(' ') : say);

const askedIn = (tale) => new Set([...tale.found.filter(([what]) => ['wants', 'heard', 'knows', 'unknown', 'where', 'told'].includes(what)).map(([what, who, , spot, from]) => (what === 'wants' ? who : what === 'heard' ? spot : (from ?? 'kas'))), ...tale.failed.filter(([tool]) => tool === 'ask').map(([, who]) => who)]);

function wrongCount(say, tale) {
  const own = new Set([...tale.found.map(([, , n]) => n), tale.has?.[1] ?? 0]), { verse = 0 } = tale.way ?? {};
  for (const { 1: word, 2: next = '', index } of say.matchAll(Counted)) {
    const before = /(\w+)\W+$/.exec(say.slice(0, index))?.[1] ?? '', after = Verses.test(before) ? before : next, n = Counts[word.toLowerCase()] ?? Number(word);
    if (Verses.test(after) ? n <= Math.max(verse, /^lines?$/i.test(after) ? 9 : 0) : /^minutes?$/i.test(after) ? n === tale.long : own.has(n) || (n === 2 && OfHis.test(after))) continue;
    return true;
  }
  return false;
}

const Deals = /\b(ask\w*|told|tells?|said|says?|gave|gives?|given|saw|seen|met|passed|found|has|had|have|knew|knows?|help\w*|took|takes?|wave[sd]?|waving|call(s|ed)|sen(t|ds)|wants?|was|were|is|came|stood|stands|sat|sits|sang|laugh\w*)\b/i;
function wrongPeople(say, tale, world) {
  const { goal, found, failed, way } = tale, asked = askedIn(tale), met = new Set([...asked, goal.thing, goal.to, 'rar', ...(way?.met ?? []), ...failed.flatMap(([, who, , spot]) => [who, spot]), ...found.flatMap(([, thing, , spot]) => [thing, spot])]), named = (text) => [...world.people.values()].filter(({ name }) => new RegExp(`\\b${name}\\b`, 'i').test(text)).map(({ id }) => id), wants = tale.found.some(([what]) => what === 'wants') ? [goal.thing] : [];
  if (sentences(say).some((s) => Deals.test(s) && named(s).some((who) => !met.has(who)))) return true;
  const known = new Set([...world.people.values(), ...world.places.values()].flatMap(({ name }) => name.split(/\W+/)));
  if (/[a-z,]\s+(?!I\b)([A-Z][a-z]+)/.test(say) && [...say.matchAll(/[a-z,]\s+([A-Z][a-z]+)/g)].some(([, word]) => !known.has(word))) return true;
  const isGone = (who) => failed.some(([, of, why]) => of === who && why === 'away') || found.some(([what, of]) => what === 'heard' && of === who);
  return sentences(say).some((s) => {
    const all = named(s), [, whom = ''] = /\b(?:I|and) (?:also )?asked ((?:(?!\b(?:about|where|what|whether|if|for|who|how|why)\b)[^.?!])*)/i.exec(s) ?? [];
    if (named(whom).some((who) => !asked.has(who))) return true;
    return all.some((who) => who !== 'rar' && !isGone(who) && (wants.includes(who) || asked.has(who)) && new RegExp(`\\b${world.people.get(who).name}\\b (was|is) (not (there|here)|away|gone)`, 'i').test(s));
  });
}

const Upthere = /\b(something|end|path|hill|up there|up|way|it|top|behind)\b/i;
export function wrongTold(say, tale, world) {
  const own = wantIn(world, tale), asks = own?.want?.asks, free = unquoted(say, asks), { found, failed, goal, has } = tale, seen = new Set(found.filter(([what]) => ['took', 'saw', 'knows', 'gave', 'told', 'lost', 'left'].includes(what)).flatMap(([, a, , b]) => [a, b])), claims = (is, known, as = Claims) => !known && sentences(free).some((s) => is.test(s) && (as.test(s) || (as === Claims && wordsIn(s) < 4)) && !No.test(s) && !/\?/.test(s));
  const isLone = found.filter(([what]) => what === 'saw').length < 2, denies = (thing, word) => found.some(([what, a]) => ['saw', 'took'].includes(what) && a === thing) && !failed.some(([, a, why]) => a === thing && why === 'none') && !found.some(([what, a]) => what === 'unknown' && a === thing) && new RegExp(`\\b(no|not any|never any|not one|not a single)\\s+(\\w+\\s+)?(${word})\\b`, 'i').test(free);
  if (denies('driftwood', 'drift ?wood|wood|sticks?') || denies('coconut', 'coconuts?')) return 'not so';
  if (claims(Things.driftwood, seen.has('driftwood')) || claims(Things.coconut, seen.has('coconut')) || claims(Things.other, false) || claims(Beasts, false, Meets)) return 'not so';
  if (wrongCount(free, tale) || wrongPeople(free, tale, world)) return 'not so';
  if (found.some(([what, k]) => what === 'saw' && k === 'way') && sentences(free).some((s) => (isLone || Upthere.test(s)) && Shapes.test(s.replace(/behind the (huts?|houses?)/gi, '')))) return 'not so';
  if (has && /\b(empty[- ]hand(s|ed)|hands are empty|(hold|brought|bring|have|found|got) (you )?nothing|nothing for you)\b/i.test(free)) return 'not so';
  if (tale.halves && /\b(went|go|walked|ran|been|was) (\w+ )?(all the way|the whole way|to the (very )?end)\b/i.test(free) && !No.test(free)) return 'not so';
  if (!has && ['fetch', 'carry'].includes(goal.does) && !found.some(([what]) => what === 'gave') && !No.test(free)) return 'not told';
  const names = (who) => new RegExp(`\\b(${who}|she|he|her|him)\\b`, 'i').test(say);
  if (!own) return goal.does === 'ask' && !No.test(free) && !tale.why ? 'not told' : '';
  if (!names(own.who)) return 'not told';
  const isNothing = /\bwants? (for )?nothing\b|\bdoes(n't| not) want (anything|a thing)\b/i.test(free);
  if (!own.want) return No.test(free) ? '' : 'not told';
  if (isNothing) return 'not so';
  return say.includes(asks) || new RegExp(`\\b(${world.errands.means[`${own.who} ${own.want.id}`] ?? own.want.id})\\b`, 'i').test(free) ? '' : 'not told';
}

const pickIn = (list, lately, n) => [list].flat().find((l, i, all) => !lately.includes(all[(i + n) % all.length])) && [list].flat().map((_, i, all) => all[(i + n) % all.length]).find((l) => !lately.includes(l)) || [list].flat()[n % [list].flat().length];

const Loud = /\b(sang|drummed)\b/, Room = { letters: 205, words: 35 }, capital = (text) => text.charAt(0).toUpperCase() + text.slice(1);

function sightsBy(l, all, world) {
  return all.map(([k, n]) => (k === 'way' ? l.sights.way : world.people.has(k) ? filled(l.sights.who, { who: world.people.get(k).name }) : filled(l.sights[n > 1 && l.sights[`${k}s`] ? `${k}s` : k] ?? '', { n }))).filter(Boolean);
}

export function toldBy(tale, world, { lately = [], n = 0 } = {}) {
  const { tells: l } = world.errands.lines, { halves, found, failed, has, way } = tale, pick = (name, slots = {}) => filled(pickIn(l[name], lately, n), slots), { does, thing, to } = tale.goal, out = [], where = (k) => saysIn(world, k), name = (who) => world.people.get(who)?.name ?? who, sights = sightsOf(tale), failedBy = (why, of) => failed.find(([, k, w]) => w === why && (!of || k === of)), of = (what, who) => found.findLast(([w, k]) => w === what && (!who || k === who));
  const own = wantIn(world, tale), gave = found.filter(([what]) => what === 'gave'), none = found.findLast(([what, k]) => what === 'unknown' && k === thing)?.[4], half = [...sights.keys()][0], used = new Set();
  if (tale.why) out.push(pick(tale.why));
  if (halves && !tale.why) out.push(filled(pickIn(l.halves[does], lately, n), { where: half ? where(half) : '' }));
  if (tale.odd && has) out.push(tale.wish ? capital(pick('wished', { wish: world.errands.wishes[tale.wish].is })) : pick('odd'));
  else if (does === 'see') {
    const at = halves ? half : thing, all = sights.get(at);
    used.add(at);
    if (all && halves) out.push(...sightsBy(l, all, world).slice(0, 2));
    else if (all) out.push(`${filled(l.at, { where: where(at) })} ${sightsBy(l, all, world).slice(0, 2).join(' ')}`);
    else if (!tale.why) out.push(filled(l['not reached'], { what: capital(where(thing)) }));
  } else if (does === 'ask') {
    const heard = of('heard', thing), said = of('where', thing);
    used.add(thing);
    if (own) out.push(own.want ? filled(l.wants, { who: name(own.who), asks: own.want.asks }) : filled(l['wants nothing'], { who: name(own.who) }));
    else if (failedBy('away', thing) || heard) out.push(filled(l.away, { who: name(thing) }), heard ? filled(l['knew no more'], { from: name(heard[3]) }) : '');
    else if (halves && of('saw', thing)) out.push(filled(l['not near'], { who: name(thing) }));
    else if (said) out.push(filled(l['could say'], { who: name(thing), from: name(said[4]) }));
    else if (!tale.why) out.push(filled(l['not reached'], { what: name(thing) }));
  } else if (does === 'watch') {
    if (of('came')) out.push(pick('came'));
    else if (of('told', 'raft')) out.push(filled(l['told raft'], { who: name(of('told', 'raft')[4]) }));
    else if (failedBy('nobody')) out.push(pick('nobody'));
  } else if (does === 'carry' && gave.some(([, who, , what]) => who === to && what === thing)) out.push(filled(l.gave, { who: name(to) })), used.add(`gave ${to}`);
  else if (!has && gave.some(([, , , what]) => what === thing)) {
    const [, who] = gave.find(([, , , what]) => what === thing);
    used.add(`gave ${who}`);
    out.push(filled(l['given away'][0], { thing, who: name(who) }));
  } else if (!has) {
    if (failedBy('none', thing)) out.push(pick('empty'));
    else if (none) out.push(filled(l['only asked'][0], { who: name(none), thing }));
    else out.push(l['no hands'][0]);
  } else if (!isHad(tale) && !(has[0] === 'coconut' && (none || failedBy('none', thing)))) out.push(filled(l.other[0], { thing, other: has[0] }));
  else if (!isHad(tale)) out.push(none ? filled(l[failedBy('none', thing) ? 'instead asked' : 'instead only asked'][0], { who: name(none), thing }) : pick('instead', { thing }));
  else if (does === 'carry' && !halves && failedBy('away', to)) out.push(filled(l['not there'][0], { who: name(to), thing }));
  else if (of('lost', thing)) out.push(filled(l.lost, { where: where(of('lost', thing)[3]) }));
  else if (of('knows', thing)?.[3] === takenAt(tale, thing)) out.push(filled(l.knew, { thing: capital(thing), who: name(of('knows', thing)[4] ?? 'kas'), where: where(takenAt(tale, thing)) }));
  else out.push(filled(pickIn(tale.soft ? l[thing].filter((x) => !Loud.test(x)) : l[thing], lately, n), { where: where(takenAt(tale, thing)) }));
  const sides = [...gave.filter(([, who]) => !used.has(`gave ${who}`)).map(([, who, , what]) => filled(l.beside.gave, { who: name(who), thing: what })), ...(of('left') ? [filled(l.beside.left, { thing: of('left')[1], where: where(of('left')[3]) })] : []), ...(tale.soft ? [l.beside.soft] : []), ...[...sights].filter(([k]) => !used.has(k) && !world.people.has(k)).map(([k, all]) => filled(l.beside.see, { where: where(k), is: sightsBy(l, all, world)[0] ?? '' }))];
  const ways = [...passedBy(tale).map((who) => filled(l.way.met, { who: name(who), doing: world.errands.doing[who] })), ...(way?.verse > 1 ? [filled(l.way.verse, { n: way.verse })] : []), ...(way?.tide === 'fresh' ? [l.way.tide] : [])];
  const all = out.filter(Boolean), fits = (x) => [...all, x].join(' ').length <= Room.letters && wordsIn([...all, x].join(' ')) <= Room.words;
  for (const x of sides) if (fits(x)) all.push(x);
  const small = ways[n % (ways.length || 1)];
  if (small && fits(small)) all.push(small);
  return all.join(' ') || pick('nothing');
}
const takenAt = (tale, thing) => tale.found.findLast(([what, k]) => what === 'took' && k === thing)?.[3] ?? 'far';

export const heardBoth = (say, more, world, n = 0) => (more && !/\b(second|other|both|one thing)\b/i.test(say) ? `${say} ${world.errands.lines.goes.more[n % world.errands.lines.goes.more.length]}`.trim() : say);

export function goesBy({ no = '', halves = false, odd = false, goal = null }, world, { lately = [], n = 0 } = {}) {
  const { goes: l } = world.errands.lines, name = no || (halves ? 'halves' : odd ? 'odd' : goal?.does ?? 'see');
  return filled(pickIn(l[name] ?? l.see, lately, n), { where: goal ? saysIn(world, goal.thing) : '' });
}

export function whereGone({ does, thing, at, by, name = '' }, who, world) {
  const { gone: l } = world.errands.lines, where = does === 'see' || !at ? saysIn(world, does === 'see' ? thing : 'about') : saysIn(world, at);
  return [filled(l[who] ?? l.other, { where }), by === 'you' ? l['by you'] : by === 'there' ? (name ? filled(l['by name'], { name }) : l['by another']) : ''].filter(Boolean).join(' ');
}
