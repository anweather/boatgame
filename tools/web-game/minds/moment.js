// The moment as a page tells it to the server and what is believed of it: small words from lists both know, numbers within bounds, and only what was typed and said as text, cut to length. Whatever is not in the lists is left out or refuses the whole, so that no page can put words of its own before a mind but those a player typed. What somebody can do now is dealt anew on the server from these. What is sent goes in one message of the room's, so the oldest of what was said is left out when it would not fit (leanly). No browser, no server.
import { cleaned, Long, Typed } from './deeds.js';
import { taleIn } from './errand.js';
import { outOf } from './order.js';
import { isRow, Memory } from './memory.js';
import { wearsOf } from './brings.js';
import { regardOf } from './regard.js';
import { isSeen, mastOf } from './today.js';
import { SeaThings } from './world.js';

export const Whys = ['spoken', 'said', 'words', 'given', 'happened', 'idle'], Hours = ['morning', 'day', 'evening', 'night'], Sails = ['up', 'down', 'none'];
export const Whatever = ['granted', 'company', 'asked come', 'asked stay', 'asked steer', 'asked back', 'asked mast', 'has mast', 'asked line', 'has lantern', 'asked fire', 'has pipe', 'asked saw', 'has saw', 'mast lies', 'swims', 'pulled', 'aboard', 'no sail', 'has sea thing', 'points', 'sits', 'comes', 'asked board', 'nears', 'told', 'lands', 'hung', 'goes', 'friend', 'looks', 'asked hold', 'let go', 'is back', 'called back'];
export const Sends = 4096;
const Things = ['mast', 'line', 'amber', 'lantern', 'fire', 'saw', 'cord', 'pole', 'crutches', 'raft', 'dock', 'sea', 'seat'], some = (v, list, most) => (Array.isArray(v) ? [...new Set(v)].filter((x) => list.includes(x)).slice(0, most) : []), yes = (v) => v === true;

const known = new WeakMap();
export function linesOf(person) {
  if (known.has(person)) return known.get(person);
  const all = new Set(), take = (v) => (typeof v === 'string' ? v && all.add(v) : v && typeof v === 'object' && Object.values(v).forEach(take));
  for (const w of person.wants) for (const k of ['shown', 'asks', 'why', 'thanks', 'after']) take(w[k]);
  take(person.lines);
  for (const t of Object.values(person.topics)) take(t.say);
  known.set(person, all);
  return all;
}

const sizeOf = (v) => new TextEncoder().encode(JSON.stringify(v)).length;
export function leanly(p, world, most = Sends) {
  const lines = linesOf(world.people.get(p.who)), out = { ...p, said: p.said.filter((l) => lines.has(l)), talk: [...p.talk], ...(p.out ? { out: { ...p.out, name: undefined } } : {}) };
  while (sizeOf(out) > most && (out.said.length || out.talk.length > 1)) (out.said.length ? out.said : out.talk).shift();
  return out;
}

export function sound(p, world, now = 0, entry = {}, isWith = undefined) {
  const person = p && typeof p === 'object' && typeof p.who === 'string' ? world.people.get(p.who) : null;
  if (!person || !Whys.includes(p.why) || (p.why === 'happened' && !Whatever.includes(p.what)) || !world.sails(p.place)) return null;
  const places = [...world.places.keys()], topics = [...Object.keys(person.topics), 'asks', ...places], me = Number.isInteger(p.me) && p.me >= 0 && p.me < 16 ? p.me : 0, rows = (Array.isArray(p.rows) ? p.rows.slice(-12) : []).filter((r) => isRow(r, world) && r[1] === person.id), memory = new Memory(rows, { [person.id]: Math.max(-3, Math.min(3, Number.isInteger(p.worn) ? p.worn : 0)) }), day = Number.isInteger(p.day) && p.day > 0 && p.day < 1e5 ? p.day : 1, granted = memory.granted(person.id), place = p.place, want = world.wants(person.id, granted, day, place, yes(p.afloat) && !!person.crew), lines = linesOf(person);
  const m = {
    who: person.id, is: person.crew ? 'crew' : 'villager', why: p.why, place, afloat: yes(p.afloat) && !!person.crew, seen: some(p.seen, places.filter((k) => world.sails(k) && k !== p.place), 4), near: some(p.near, [...Things, ...world.people.keys()].filter((t) => t !== person.id), 18), held: SeaThings.includes(p.held) ? p.held : null, holds: SeaThings.includes(p.holds) ? p.holds : null,
    legs: !!(person.crew || person.hands), sits: yes(p.sits), spoken: ['spoken', 'said', 'words', 'given'].includes(p.why) || (p.why === 'happened' && yes(p.spoken)), comes: yes(p.comes), steers: yes(p.steers), busy: yes(p.busy), hinted: yes(p.hinted), quiet: yes(p.quiet), laid: Number.isInteger(p.laid) && p.laid > 0 ? Math.min(p.laid, 10) : 0, lit: Number.isInteger(p.lit) && p.lit > 0 ? Math.min(p.lit, 10) : 0, together: yes(p.together), sail: Sails.includes(p.sail) ? p.sail : 'none', hour: Hours.includes(p.hour) ? p.hour : 'day', fresh: yes(p.fresh), first: yes(p.first) || yes(p.fresh), day, me, rows, to: world.sails(p.to) ? p.to : null,
    want: want && { id: want.id, at: want.place, shows: want.shows }, stands: (({ n, ...is }) => is)(regardOf(rows.filter((r) => r[0] === me), Number.isInteger(p.worn) ? p.worn : 0, entry, person, now, isWith)), remembers: memory.tells(person.id, me, now), after: granted.at(-1) ?? null, granted, told: memory.told(person.id), knows: some(p.knows, [...world.words.keys()], 12), done: some(p.done, [...world.people.values()].flatMap((o) => o.wants.map((w) => `${o.id} ${w.id}`)), 40), friends: Number.isInteger(p.friends) && p.friends > 0 ? Math.min(p.friends, 7) : 0, taken: yes(p.taken), behind: yes(p.behind), yours: yes(p.yours), met: some(p.met, [...world.people.keys()], 12), said: (Array.isArray(p.said) ? p.said.slice(-40) : []).filter((l) => lines.has(l)), count: Number.isInteger(p.count) ? p.count : 0,
    talk: (Array.isArray(p.talk) ? p.talk.slice(-8) : []).filter((t) => Array.isArray(t) && typeof t[1] === 'string').map(([who, text]) => [who === 1 ? 1 : 0, cleaned(text, Math.max(Typed, Long.letters))]).filter((t) => t[1]),
  };
  if (m.why === 'given' && !m.held) return null;
  if (m.why === 'happened' && p.what === 'told' && !world.words.has(p.thing)) return null;
  if (m.why === 'happened') Object.assign(m, { what: p.what, ...(typeof p.thing === 'string' && p.thing && (world.knows(p.thing) || world.words.has(p.thing)) ? { thing: p.thing } : {}), ...(p.what === 'granted' && world.wantOf(person.id, p.which) ? { which: p.which } : {}) });
  if (m.why === 'said') m.chose = world.matters?.get(p.chose?.do === 'open' ? p.chose.with : '')?.who === person.id ? { do: 'open', with: p.chose.with, say: cleaned(p.chose.say, 48) } : { do: 'say', with: topics.includes(p.chose?.with) ? p.chose.with : '', say: cleaned(p.chose?.say, 48) };
  Object.assign(m, { today: (Array.isArray(p.today) ? p.today.slice(-12) : []).filter((r) => isSeen(r, world)), topics: some(p.topics, topics, 12), wears: null });
  const wears = m.spoken ? wearsOf(p.wears) : null;
  if (wears) m.wears = wears;
  const out = place === world.errands?.place ? outOf(p.out, world) : null, tale = m.what === 'is back' ? taleIn(p.tale) : null;
  if (m.what === 'is back' && !(tale && world.errands)) return null;
  Object.assign(m, out ? { out } : {}, tale ? { tale: { ...tale, laid: p.tale.laid === true } } : {});
  if (m.today.some(([what]) => what === 'hung')) m.lit ||= 1;
  m.laid = mastOf(m).laid;
  if (m.why === 'words') m.words = cleaned(p.words, Typed);
  return (m.why === 'words' && !m.words) || (m.why === 'said' && !m.chose.say) ? null : m;
}
