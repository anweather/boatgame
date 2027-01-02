// What becomes of what a player does and says, in that player's own entry of the world (learnt.mjs says how it lies there): a deed is counted, and a part of what it is worth falls on whoever came along (ties.mjs); a tone heard in typed words counts a little; a thing seen of the day is kept, so that it is there on another phone; a talk that is over leaves a short note. And what of all this stands before a mind when one of the people is asked something (`looksAt`). The sums are in ../minds (regard.js, notes.js), the same that the page does; here they are only kept. Nobody else is ever told any of it.
import { existsSync } from 'node:fs';
import { fileURLToPath } from 'node:url';

const home = ['./minds/', '../minds/'].map((d) => new URL(d, import.meta.url)).find((d) => existsSync(fileURLToPath(new URL('world.js', d)))), part = (f) => import(new URL(f, home).href);
const [{ Memory }, { byCompany, frees, hearsTone, isFreedBy, worthOf }, { isSeen, Today }, { habitOf, keepsNote, kindFor, laughed }] = await Promise.all(['memory.js', 'regard.js', 'today.js', 'notes.js'].map(part));
const Away = 30 * 60e3, Own = 6, Counts = { granted: 'wishes', gave: 'gifts', pulled: 'rescues', joked: 'told' }, Seen = { 'fell in': 'falls', 'heard joke': 'heard' }, New = ['granted', 'carried', 'hung', 'blew', 'sawed', 'heard'];

const more = (stats, key, n = 1) => ({ ...stats, [key]: (stats[key] ?? 0) + n }), isNew = (crew) => (crew.stats = { ...crew.stats, newAt: crew.played });

export class Standing {
  constructor(world) {
    this.world = world;
  }

  came(crew, now) {
    if (now - crew.seen > Away && crew.played) crew.stats = more(crew.stats, 'back');
  }

  did(crew, row, mates = []) {
    const [, who, what, thing, at] = row, person = this.world.people.get(who), much = worthOf(person, what, thing), before = crew.rows.some((r) => r[1] === who && r[2] === what && r[3] === thing), all = new Memory(crew.rows, crew.worn);
    all.adds(row);
    Object.assign(crew, { rows: all.rows, worn: all.worn });
    if (Counts[what]) crew.stats = more(crew.stats, Counts[what]);
    if (!before && New.includes(what)) isNew(crew);
    if (isFreedBy(crew.regard[who], what, much)) crew.regard = { ...crew.regard, [who]: frees(crew.regard[who]) };
    return this.falls(crew, who, much, mates, at);
  }

  falls(crew, who, much, mates, now) {
    for (const mate of much ? mates : []) mate.regard = { ...mate.regard, [who]: byCompany(mate.regard[who], much, crew.id, now) };
    return much ? mates : [];
  }

  saw(crew, [what, thing, n], now) {
    if (what === 'talks' && this.world.people.has(thing)) return (crew.stats = { ...crew.stats, talks: more(crew.stats.talks ?? {}, thing) }), true;
    if (!isSeen([what, thing, n || 1, 0], this.world)) return false;
    const day = new Today(crew.day?.rows, crew.day?.used), places = crew.stats.places ?? [];
    day.sees(what, thing, n, now);
    crew.day = { at: now, rows: day.rows, used: day.used };
    if (Seen[what]) crew.stats = more(crew.stats, Seen[what]);
    if (what === 'sailed to' && !places.includes(thing)) (crew.stats = { ...crew.stats, places: [...places, thing] }), isNew(crew);
    return true;
  }

  looksAt(m, crew, { now, isWith }) {
    const { marks, notes, stats } = crew, { all = [], more: older = 0 } = notes[m.who] ?? {}, kinds = this.world.sheets.get(m.who)?.funny.kinds ?? [];
    return { entry: crew.regard[m.who] ?? {}, isWith, own: marks.own?.[m.who] ?? [], notes: all.map(([text, at]) => ({ text, at })), older, habit: habitOf(stats), kind: kindFor(kinds, marks.laughs?.[m.who], marks.jokes?.[m.who] ?? 0), now };
  }

  heard(crew, m, answer, { now, mates, isJoke }) {
    const person = this.world.people.get(m.who), { marks } = crew, put = (name, v) => (crew.marks = { ...crew.marks, [name]: { ...crew.marks[name], [m.who]: v } });
    if (m.why === 'words') {
      const [n, all] = crew.stats.words ?? [0, 0];
      crew.stats = { ...crew.stats, words: [n + 1, all + m.words.split(/\s+/).length] };
      if (answer.tone === 'teasing') crew.stats = more(crew.stats, 'teases');
      if (laughed(m.words) && marks.jokes?.[m.who]) {
        const own = [...(marks.laughs?.[m.who] ?? [])], i = kindFor(person && this.world.sheets.get(m.who)?.funny.kinds, own, marks.jokes[m.who] - 1);
        own[i] = (own[i] ?? 0) + 1;
        put('laughs', Array.from(own, (x) => x ?? 0));
      }
      if (answer.tone) this.tones(crew, m.who, answer.tone, { now, mates });
    }
    if (isJoke) put('jokes', (marks.jokes?.[m.who] ?? 0) + 1);
    if (answer.own) put('own', [...new Set([...(marks.own?.[m.who] ?? []), ...answer.own])].slice(-Own));
    for (const key of answer.used ?? []) this.uses(crew, key, m.who);
  }

  uses(crew, key, who) {
    if (!crew.day) return;
    const day = new Today(crew.day.rows, { ...crew.day.used });
    day.uses(key, who);
    crew.day = { ...crew.day, used: day.used };
  }

  tones(crew, who, tone, { now, mates = [] }) {
    const person = this.world.people.get(who), before = crew.regard[who]?.tone?.[0] ?? 0, entry = hearsTone(crew.regard[who], tone, person, now), much = (entry.tone?.[0] ?? 0) - before;
    crew.regard = { ...crew.regard, [who]: entry };
    this.falls(crew, who, much, mates, now);
  }

  notes(crew, who, note, now) {
    crew.notes = keepsNote(crew.notes, who, note, now);
  }
}
