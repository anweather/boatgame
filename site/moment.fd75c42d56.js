import { cleaned, Typed } from './deeds.296b88b849.js';
import { isRow, Memory } from './memory.2d4cfe429a.js';
import { SeaThings } from './world.0a17e5f351.js';

export const Whys = ['spoken', 'said', 'words', 'given', 'happened', 'idle'], Hours = ['morning', 'day', 'evening', 'night'], Sails = ['up', 'down', 'none'];
export const Whatever = ['granted', 'company', 'asked come', 'asked stay', 'asked steer', 'asked back', 'asked mast', 'has mast', 'asked line', 'has lantern', 'mast lies', 'swims', 'pulled', 'aboard', 'no sail', 'has sea thing', 'points', 'sits', 'comes', 'asked board', 'nears'];
const Topics = ['verse', 'who', 'why', 'missing', 'asks'], Things = ['mast', 'line', 'raft', 'dock', 'sea', 'seat'], some = (v, list, most) => (Array.isArray(v) ? [...new Set(v)].filter((x) => list.includes(x)).slice(0, most) : []), yes = (v) => v === true;

export function sound(p, world, now = 0) {
  const person = p && typeof p === 'object' && typeof p.who === 'string' ? world.people.get(p.who) : null;
  if (!person || !Whys.includes(p.why) || (p.why === 'happened' && !Whatever.includes(p.what)) || !world.sails(p.place)) return null;
  const places = [...world.places.keys()], me = Number.isInteger(p.me) && p.me >= 0 && p.me < 8 ? p.me : 0, rows = (Array.isArray(p.rows) ? p.rows.slice(-12) : []).filter((r) => isRow(r, world) && r[1] === person.id), memory = new Memory(rows, { [person.id]: Math.max(-3, Math.min(3, Number.isInteger(p.worn) ? p.worn : 0)) }), day = Number.isInteger(p.day) && p.day > 0 && p.day < 1e5 ? p.day : 1, want = world.wants(person.id, memory.granted(person.id), day);
  const m = {
    who: person.id, is: person.crew ? 'crew' : 'villager', why: p.why, place: p.place, afloat: yes(p.afloat) && !!person.crew, seen: some(p.seen, places.filter((k) => world.sails(k) && k !== p.place), 4), near: some(p.near, [...Things, ...world.people.keys()].filter((t) => t !== person.id), 9), held: SeaThings.includes(p.held) ? p.held : null, holds: SeaThings.includes(p.holds) ? p.holds : null,
    legs: !!(person.crew || person.walks), sits: yes(p.sits), spoken: ['spoken', 'said', 'words', 'given'].includes(p.why) || (p.why === 'happened' && yes(p.spoken)), comes: yes(p.comes), steers: yes(p.steers), busy: yes(p.busy), hinted: yes(p.hinted), quiet: yes(p.quiet), laid: Number.isInteger(p.laid) && p.laid > 0 ? Math.min(p.laid, 10) : 0, lit: Number.isInteger(p.lit) && p.lit > 0 ? Math.min(p.lit, 10) : 0, together: yes(p.together), sail: Sails.includes(p.sail) ? p.sail : 'none', hour: Hours.includes(p.hour) ? p.hour : 'day', fresh: yes(p.fresh), day, me, rows,
    want: want && { id: want.id, at: want.place }, feels: memory.feels(person.id, person.dislikes, me), remembers: memory.tells(person.id, me, world, now), after: memory.granted(person.id).at(-1) ?? null, count: Number.isInteger(p.count) ? p.count : 0,
    talk: (Array.isArray(p.talk) ? p.talk.slice(-8) : []).filter((t) => Array.isArray(t) && typeof t[1] === 'string').map(([who, text]) => [who === 1 ? 1 : 0, cleaned(text, Typed)]).filter((t) => t[1]),
  };
  if (m.why === 'given' && !m.held) return null;
  if (m.why === 'happened') Object.assign(m, { what: p.what, ...(world.knows(String(p.thing ?? '')) && p.thing ? { thing: p.thing } : {}), ...(p.what === 'granted' && world.wantOf(person.id, p.done) ? { done: p.done } : {}) });
  if (m.why === 'said') m.chose = { do: 'say', with: Topics.includes(p.chose?.with) ? p.chose.with : '', say: cleaned(p.chose?.say, 48) };
  Object.assign(m, { topics: some(p.topics, Topics, 4), askedWhy: Array.isArray(p.topics) && p.topics.includes('why') });
  if (m.why === 'words') m.words = cleaned(p.words, Typed);
  return (m.why === 'words' && !m.words) || (m.why === 'said' && !m.chose.say) ? null : m;
}
