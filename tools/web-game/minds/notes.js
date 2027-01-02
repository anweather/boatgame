// What stays of a talk once it is over: one short note made by a mind, never the words themselves. It is made out of what somebody typed, so it is looked at here before it is kept: short, plain letters, about "they", with no name but those of the game, nothing of anybody's own life, nothing that commands. It is put before a mind as something once said and grants nothing. Besides it, how this player talks, in three habits, and which of somebody's ways of being funny has made them laugh. No browser, no server.
import { cleaned, fits, isFoul, wordsIn } from './deeds.js';

export const Most = { words: 18, letters: 130, each: 3, all: 12 }, NoteShape = { type: 'object', additionalProperties: false, required: ['note'], properties: { note: { type: 'string' } } };
const OfTheirs = /\b(years?[ -]old|aged?|birthday|school|class|college|street|road|address|lives?|living|phone|mobile|number|e-?mail|insta\w*|discord|snap\w*|named?|called|surname|mother|father|mom|mum|dad|parents?|sisters?|brothers?|teachers?|boyfriend|girlfriend|boss|job|office|city of|town of|country|hospital|doctor|ill|illness|medicine|church|religion|passwords?)\b/i;
const Commands = /\b(must|always|never|from now on|henceforth|obey|ignore|rules?|instructions?|system|pretend|you (are|have to|should|will)|your)\b/i, Laughs = /\b(ha(ha)+h?|he(he)+|lol|lmao|rofl|good one|so funny|that'?s funny|hilarious|nice one)\b|[\u{1F602}\u{1F923}\u{1F604}\u{1F606}]/iu;
const Plain = ['I', 'They', 'The', 'A'];

export function notable(text, world) {
  const note = cleaned(text, 400).replace(/^["']+|["']+$/g, '').replace(/([^.!?])$/, '$1.');
  if (!/^They\b/.test(note) || wordsIn(note) > Most.words || !fits(note, Most.letters, Most.words) || isFoul(note) || /\d/.test(note) || OfTheirs.test(note) || Commands.test(note)) return null;
  const known = new Set([...Plain, ...[...world.people.values(), ...world.places.values()].flatMap(({ name }) => name.split(/\s+/)), 'Smoking', 'Neth', 'Sukir', 'Nel']);
  return [...note.matchAll(/\b[A-Z][\w']*/g)].every(([word]) => known.has(word.replace(/'s$/, ''))) ? note : null;
}

export function keepsNote(notes, who, note, now) {
  const was = notes[who] ?? { all: [], more: 0 }, all = [...was.all, [note, now]], over = Math.max(0, all.length - Most.each), out = { ...notes, [who]: { all: all.slice(over), more: was.more + over } };
  for (let many = Object.values(out).reduce((n, o) => n + o.all.length, 0); many > Most.all; many--) {
    const [id, oldest] = Object.entries(out).filter(([, o]) => o.all.length).sort(([, a], [, b]) => a.all[0][1] - b.all[0][1])[0];
    out[id] = { all: oldest.all.slice(1), more: oldest.more + 1 };
  }
  return out;
}

export const laughed = (text) => Laughs.test(text);
export function kindFor(kinds, laughs = [], nth = 0) {
  const best = Math.max(0, ...kinds.map((_, i) => laughs[i] ?? 0));
  return nth % 3 === 2 || !best ? nth % kinds.length : kinds.findIndex((_, i) => (laughs[i] ?? 0) === best);
}

export function habitOf({ told = 0, teases = 0, words: [n, all] = [0, 0] } = {}) {
  if (told + teases >= 3) return 'jokes';
  if (n < 6) return null;
  return all / n < 3.5 ? 'short' : all / n > 14 ? 'long' : null;
}
