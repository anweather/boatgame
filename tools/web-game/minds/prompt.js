// Puts the words for a mind together; the words themselves are data (steering/, steering.js). First what never changes (what a good line does, how people are funny, what is protected, the places, one person), so that it is kept by whoever answers and paid once; then the moment, made by the game from names it knows, with what this player did today; and set apart at the end what a player typed, as something heard and not something to obey. What somebody never speaks of is not in it: only what one sees of it, and that there is something. The answer's shape is one for all, for a shape that changed with every moment would have to be learnt anew each time, and `say` stands first in it, so that it can be said while the rest is still being written: the list of the moment stands in the words, and the gate (deeds.js) holds to it. No browser, no server.
import { Deeds, Does, dealt, isAsked, mayDo, roomOf } from './deeds.js';
import { partOf, WhosThere, whoOf } from './knock.js';
import { wayOf } from './matters.js';
import { whenOf } from './memory.js';
import { Tones } from './regard.js';
import { factsOf, holds } from './scripted.js';
import { factsFor, goalCalled } from './telling.js';
import { filled } from './steering.js';
import { Depth } from './tiers.js';
import { mastOf, tellsToday } from './today.js';
import { wishOf } from './typed.js';

const text = { type: 'string' };
export const Shape = {
  type: 'object', additionalProperties: false, required: ['say', 'deed', 'with', 'offers', 'then', 'uses', 'tone'],
  properties: {
    say: text, deed: { type: 'string', enum: Deeds }, with: text,
    offers: { type: 'array', items: { type: 'object', additionalProperties: false, required: ['do', 'with', 'say'], properties: { do: { type: 'string', enum: Does }, with: text, say: text } } },
    then: text, uses: text, tone: { type: 'string', enum: Tones },
  },
};

const quoted = (said) => String(said).replace(/[<>]/g, ' ').replace(/["\u201c\u201d]/g, "'"), listed = (all) => Object.entries(all ?? {}).map(([k, why]) => `${k}: ${why}`).join('; '), lines = (all) => all.filter(Boolean).join('\n');

export function placesOf(world) {
  const { stands: w } = world.steering.words;
  return [...world.places.values()].map((p) => filled(w[p.reach === 'told' ? 'hearsay' : 'place'], p)).join('\n');
}

function takesOf({ takes = {} }, w) {
  const of = (sign) => Object.values(takes).filter(([much]) => much * sign > 0).map(([, is]) => is).join('; ');
  return of(1) && of(-1) ? filled(w.takes, { likes: of(1), dislikes: of(-1) }) : '';
}

export function sheetOf(world, who) {
  const s = world.sheets.get(who), { sheet: w } = world.steering.words;
  if (!s) return `${world.people.get(who).about}.`;
  return lines([filled(w.named, s), filled(w.day, s), filled(w.good, s), filled(w.bad, s), filled(w.speaks, s), filled(w.likes, { likes: listed(s.likes), avoids: listed(s.avoids) }), filled(w.funny, { kinds: s.funny.kinds.map(({ is, how }) => `- ${is}: ${how}`).join('\n'), asked: s.funny.asked }), takesOf(world.people.get(who), w), filled(w.hands, s), filled(w.silent, s.never), s.small && filled(w.small, { small: s.small.map(({ key, is }) => `- [${key}] ${is}`).join('\n') }), s.crew, s.main]);
}

export function stands(world, who, tier) {
  const { rules, words: w } = world.steering, p = world.people.get(who), said = world.sheets.get(who)?.lines ?? [p.topics.who.say, p.lines.shrug].flat().map((x) => x.say ?? x), depth = Depth[tier];
  return [filled(w.stands.all, { rules, places: placesOf(world), people: [...world.people.values()].map((o) => `- ${o.about}`).join('\n') }), filled(w.stands.person, { sheet: sheetOf(world, who), lines: said.filter(Boolean).map((x) => `- ${x}`).join('\n'), plans: depth?.plans ? w.stands.plans : '', way: w.ways[depth?.thinks ? 'deep' : 'quick'] })];
}

export const grantedBy = ({ kind, thing }, { granted }) => granted[kind === 'held' ? `held ${thing ?? 'line'}` : kind];
const Many = ['look', 'point', 'walk'], isOf = (all, ...names) => all[names.find((n) => Object.hasOwn(all, n))] ?? '';

function dealtOut(deals, world) {
  const { deeds: w } = world.steering.words, among = (d) => Many.includes(d.deed) && !Object.hasOwn(w, `${d.deed} ${d.with}`), lists = Many.map((deed) => [deed, deals.filter((d) => d.deed === deed && among(d))]).filter(([, all]) => all.length), named = (d) => `"${d.with}"${world.called(d.with).toLowerCase() === d.with ? '' : ` (${world.called(d.with)})`}`, alike = new Map();
  for (const [deed, all] of lists) ((of) => alike.set(of, [...(alike.get(of) ?? []), deed]))(all.map(named).sort().join(', '));
  return [...deals.filter((d) => !among(d)).map((d) => filled(w.one, { ...d, is: filled(isOf(w, `${d.deed} ${d.with}`, d.deed), { thing: world.called(d.with) }) })), ...[...alike].map(([all, deeds]) => filled(w.many, { deeds: deeds.map((deed) => filled(w.which, { deed, is: w[deed] })).join(w.or), all }))].join('\n');
}

function mayOut(may, world, m) {
  const { may: w } = world.steering.words;
  return may.map((d) => filled(w.one, { ...d, is: filled(isOf(w, `${d.do} ${d.with} ${d.how}`, `${d.do} ${d.with}`, d.do), { thing: world.called(d.with), word: world.words.get(d.with)?.is, ...(d.do === 'open' ? { about: world.matters.get(d.with).about, how: wayOf(world, m.matters.open.find(({ id }) => id === d.with)).how } : {}) }) })).join('\n');
}

function toTell(m, world) {
  const { matters: w } = world.steering.words, { matters: d } = m, of = (id) => world.matters.get(id);
  if (!d) return [];
  const { shut, late, left, tells, told, open } = d, isAsked_ = ['words', 'said'].includes(m.why);
  return [
    tells && filled(w.tells, { key: tells.id, is: of(tells.id).is, how: wayOf(world, tells).how }),
    m.why === 'words' && open.length && filled(w.open, { rows: open.map((o) => filled(w.row, { key: o.id, about: of(o.id).about, is: of(o.id).is })).join('\n') }),
    shut && filled(w[shut.door], { key: shut.id, ...of(shut.id) }), late && filled(w.late, { key: late, ...of(late).later }), left && w[left],
    isAsked_ && told.length && filled(w.told, { all: told.map((id) => of(id).short).join('; ') }),
  ].filter(Boolean);
}

const whenIn = (w, [key, n]) => filled(w[key], { n });
function remembered(m, world, most) {
  const { rows: w } = world.steering.words;
  return m.remembers.slice(-most).map((r) => (r.when ? filled(w.row, { one: r.mine ? w.player : w.another, is: filled(w[r.what], { thing: world.called(r.thing), word: world.words.get(r.thing)?.is, asks: world.wantOf(m.who, r.thing)?.asks }), when: r.n > 1 ? filled(w.times, { n: r.n === 2 ? w.twice : filled(w.often, { n: r.n }), when: whenIn(w, r.when) }) : whenIn(w, r.when) }) : w[r.what])).join('\n');
}

export function seenToday(m, world) {
  const { seen: w, now } = world.steering.words;
  return tellsToday(m.today, m.who, world).map(({ key, what, thing, n, when }) => filled(now['today row'], { key, is: filled(w[what], { n, thing: thing === m.who ? 'you' : world.called(thing), times: n > 2 ? filled(w.often, { n }) : n > 1 ? w.twice : '', days: n === 1 ? w['a day'] : filled(w.days, { n }) }), when: w[when] })).join('\n');
}

export function standsWith(m, world) {
  const { regard: w } = world.steering.words, { stage, company, wrong, sorry } = m.stands, first = !(m.talk ?? []).some(([who]) => who), { grows } = world.sheets.get(m.who) ?? {}, next = stage === 'relied' && world.left(m.who, m.granted).filter((x) => x.id !== m.want?.id && !x.needs).at(-1);
  return [grows && filled(w[stage], { how: grows[{ wronged: 'gone', mended: 'again' }[stage] ?? stage], wrong: w[wrong] }), stage === 'wronged' && first && !sorry && w.between, stage === 'wronged' && grows && filled(w[sorry ? 'sorry' : 'unsaid'], grows), company && filled(w[`company ${company}`]), next && filled(w.next, next)].filter(Boolean);
}

function broughtUp(m, world) {
  const { now: w, hints, news, wears } = world.steering.words, { hint: h, news: n } = m;
  if (h) return [h.step === 1 ? filled(w.look, { thing: world.called(h.look) }) : filled(w[h.step === 2 ? 'remark' : 'plain'], { is: hints[h.id][h.step === 2 ? 'remark' : 'plain'] })];
  if (m.wears) return [filled(w.wears, { is: filled(wears[m.wears.hat ? 'hat' : 'bare'], m.wears) })];
  return n ? [filled(w.news, { is: filled(news[n.what], { place: world.called(n.place), n: n.n }) })] : [];
}

function justNow(m, world) {
  const { just: w, happened } = world.steering.words;
  if (m.why === 'spoken') return w[m.fresh ? 'first' : 'again'];
  if (m.why === 'said') return filled(w.said, { text: quoted(m.chose?.say ?? '') });
  if (m.why === 'given') return filled(w.given, { thing: world.called(m.held) });
  if (m.why === 'words') return w.words;
  if (m.why === 'idle') return w[m.quiet ? 'quiet' : 'idle'];
  return `${happened[m.what] ?? w.other}${world.words.has(m.thing) ? filled(w.word, { word: world.words.get(m.thing).is }) : m.thing ? filled(w.about, { thing: world.called(m.thing) }) : ''}`;
}

export function now(m, world, tier) {
  const all = world.steering.words, { now: w } = all, deals = m.deals ?? dealt(m, world), may = m.spoken ? mayDo(m, world) : [], want = m.want && world.wantOf(m.who, m.want.id), depth = Depth[tier] ?? Depth.simple, day = world.dayOf(m.day), person = world.people.get(m.who), sheet = world.sheets.get(m.who), out = [], put = (name, slots) => out.push(filled(w[name], slots));
  put('is', { hour: m.hour ?? 'day', where: m.afloat ? w.afloat : filled(w.at, { place: world.called(m.place) }), sits: m.sits ? w.sits : '', along: m.comes && !m.afloat ? w.along : '', holds: m.holds ? filled(w.holds, { thing: world.called(m.holds) }) : '' });
  if (day) put('day', day);
  const { laid, own } = mastOf(m), by = w['laid by'];
  if (m.place === 'home') put(laid > 1 ? 'many laid' : laid ? 'one laid' : 'none laid', { n: laid, by: !own ? by.others : laid > 1 ? by['own of many'] : by.own });
  if (m.place === 'caps') put(m.lit > 1 ? 'lit' : m.lit ? 'one lit' : 'none lit', { n: m.lit });
  if (want && !(m.stands.stage === 'mended' && want.thing === 'cord')) put('want', { ...want, how: grantedBy(want, all) });
  if (want?.kind === 'raised' && !person.hands && !person.crew) put('no hands');
  if (want && m.spoken && !isAsked(m) && !m.hinted && (m.talk ?? []).some(([who]) => who)) put('shows', want);
  if (!want) put('no want');
  for (const f of sheet?.found ?? []) if (holds(f, factsOf(m))) out.push(f.is);
  for (const word of m.told ?? []) put('told', { word: world.words.get(word).is });
  if (m.behind) put('behind');
  if (m.friends) put(m.friends > 1 ? 'friends' : 'one friend', { n: m.friends });
  if (m.taken && m.is === 'crew') put('taken');
  if (m.out) put(person.errands ? 'out' : 'rar out', { goal: goalCalled(world, m.out), by: all.errand.by[m.out.by] });
  if (m.said?.length) put('said', { lines: m.said.slice(-4).join(' ') });
  if (m.own?.length) put('own', { keys: m.own.join(', ') });
  out.push(...standsWith(m, world));
  if (m.remembers?.length) put('remembers', { rows: remembered(m, world, depth.rows) });
  if (m.notes?.length) put('notes', { rows: [...m.notes.map((o) => filled(w.note, { when: whenIn(all.rows, whenOf(o.at, m.now)), note: o.text })), ...(m.older ? [w.older] : [])].join('\n') });
  if (m.habit) put(m.habit);
  out.push(...broughtUp(m, world), ...toTell(m, world));
  const talk = (m.talk ?? []).slice(-depth.talk);
  if (talk.length) put('talk', { rows: talk.map(([who, said]) => filled(w[who ? 'you said' : 'they said'], { name: world.called(m.who), text: quoted(said) })).join('\n') });
  if (m.today?.length) put('today', { rows: seenToday(m, world) });
  put('just', { just: justNow(m, world) });
  if (m.tale) put('tale', { facts: factsFor(m.tale, world) });
  put('can', { deeds: dealtOut(deals, world) });
  put(may.length ? 'they can' : 'they cannot', { deeds: mayOut(may, world, m) });
  if (may.some((d) => d.do === 'open')) out.push(all.matters.earned);
  const room = roomOf(m), at = partOf(m), wish = isAsked(m) && !at && wishOf(m.words ?? m.chose?.say ?? ''), twice = all['heard twice'];
  if (at) out.push(filled(all.knocks[at.part], { twice, name: quoted(at.name ?? ''), ask: at.name ? quoted(whoOf(at.name)) : WhosThere }));
  if (wish) out.push(filled(all.wishes[wish], { twice }));
  if (wish && Number.isInteger(m.kind) && sheet?.funny.kinds.length > 1) put('kind', { kind: sheet.funny.kinds[m.kind].is });
  if (!['begins', 'who', 'asks', 'name'].includes(at?.part)) put('room', { n: room.told });
  if (m.why === 'words') put('typed', { text: quoted(m.words) });
  return out.join('\n\n');
}

export function onceMore(before, why, m, world) {
  const { failed: w } = world.steering.words, { told: n } = roomOf(m), is = why.split(':')[0];
  return filled(w['once more'], { text: before, failed: filled(w[is] ?? w.other, { n }), n });
}

export const lettersOf = (world, m, tier) => ({ stays: stands(world, m.who, tier).join('\n\n').length, moment: now(m, world, tier).length });
