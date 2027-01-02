// What becomes of what a player does and says, in that player's own entry of the world (learnt.mjs says how it lies there): a deed is counted, and a part of what it is worth falls on whoever came along (ties.mjs); a tone heard in typed words counts a little; a thing seen of the day is kept, so that it is there on another phone; a talk that is over leaves a short note. And what of all this stands before a mind when one of the people is asked something (`looksAt`). The sums are in ../minds (regard.js, notes.js), the same that the page does; here they are only kept. Nobody else is ever told any of it. Which matter was opened a page says; whether it stood open is looked up here (../minds/matters.js).
import { existsSync } from 'node:fs';
import { fileURLToPath } from 'node:url';

const home = ['./minds/', '../minds/'].map((d) => new URL(d, import.meta.url)).find((d) => existsSync(fileURLToPath(new URL('world.js', d)))), part = (f) => import(new URL(f, home).href);
const [{ Memory }, { byCompany, frees, hearsTone, isFreedBy, worthOf }, { isSeen, Today }, { habitOf, keepsNote, kindFor, laughed, notable }, { bringsUp, Did, happens, spreads, wearsOf, wornAs }, { lifeOf, Marks, marks: marked, withMatters }] = await Promise.all(['memory.js', 'regard.js', 'today.js', 'notes.js', 'brings.js', 'matters.js'].map(part));
const Away = 30 * 60e3, Own = 6, Counts = { granted: 'wishes', gave: 'gifts', pulled: 'rescues', joked: 'told' }, Seen = { 'fell in': 'falls', 'heard joke': 'heard' }, New = ['granted', 'carried', 'hung', 'blew', 'sawed', 'heard'];

const more = (stats, key, n = 1) => ({ ...stats, [key]: (stats[key] ?? 0) + n }), isNew = (crew) => (crew.stats = { ...crew.stats, newAt: crew.played });

export class Standing {
  constructor(world) {
    Object.assign(this, { world, offered: new WeakMap() });
  }

  finds(crew, what) {
    const { did = [] } = crew.stats, is = Object.hasOwn(Did, what) ? Did[what] : null;
    if (!is || did.includes(is)) return;
    crew.stats = { ...crew.stats, did: [...did, is] };
    isNew(crew);
  }

  tellsNews(kept, crew, [what, thing, n], now, many = 1) {
    const [is, place, much, at] = { 'sailed to': ['first', thing, many, thing], hung: ['lantern', 'caps', 1, 'caps'], 'mast alone': ['mast', 'home', 1, 'home'], 'mast with': ['mast', 'home', 1, 'home'], 'lost mast': ['storm', 'sea', 1, null], 'sailed many': ['six', 'sea', n, null] }[what] ?? [];
    if (!is || (is === 'six' && n < 6) || (is === 'first' && (thing === 'home' || kept.crew.some((c) => c !== crew && (c.stats.places?.includes(thing) || this.world.placeOf(c.mine?.place) === thing)) || crew.stats.places?.includes(thing)))) return;
    kept.news = happens(kept.news ?? [], [is, place, much, crew.id], now, at);
  }

  landed(kept, crew, from, to) {
    const [a, b] = [from, to].map((town) => this.world.placeOf(town));
    if (b) kept.news = spreads(kept.news ?? [], a, b).map((o) => (!o[6].length && o[5] === crew.id ? [...o.slice(0, 6), [b]] : o));
  }

  brings(m, crew, { now, news }) {
    const { marks, stats, rows, played, id } = crew, up = bringsUp(m, this.world.people.get(m.who), { stats, rows, played, hint: marks.hint, wore: marks.wore?.[m.who], wears: m.wears, news, told: marks.news ?? [], own: id, now });
    return { hint: null, wears: null, news: null, ...up };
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
    this.finds(crew, what);
    if (isFreedBy(crew.regard[who], what, much)) crew.regard = { ...crew.regard, [who]: frees(crew.regard[who]) };
    return this.falls(crew, who, much, mates, at);
  }

  falls(crew, who, much, mates, now) {
    for (const mate of much ? mates : []) mate.regard = { ...mate.regard, [who]: byCompany(mate.regard[who], much, crew.id, now) };
    return much ? mates : [];
  }

  lifeOf(crew) {
    return lifeOf({ rows: crew.rows, been: crew.stats.places, falls: crew.stats.falls, matters: crew.matters });
  }

  deals(m, crew, now) {
    return withMatters(m, this.lifeOf(crew), this.world, now);
  }

  saw(crew, [what, thing, n], now, friends = 0) {
    if (Marks.includes(what)) {
      const was = crew.matters;
      crew.matters = marked(this.lifeOf(crew).matters, [what, thing, n], this.lifeOf(crew), this.world, now, friends);
      return crew.matters !== was;
    }
    if (what === 'talks' && this.world.people.has(thing)) return (crew.stats = { ...crew.stats, talks: more(crew.stats.talks ?? {}, thing) }), true;
    if (!isSeen([what, thing, n || 1, 0], this.world)) return false;
    const day = new Today(crew.day?.rows, crew.day?.used), places = crew.stats.places ?? [];
    day.sees(what, thing, n, now);
    crew.day = { at: now, rows: day.rows, used: day.used };
    this.finds(crew, what);
    if (Seen[what]) crew.stats = more(crew.stats, Seen[what]);
    if (what === 'sailed to' && !places.includes(thing)) (crew.stats = { ...crew.stats, places: [...places, thing] }), isNew(crew);
    return true;
  }

  looksAt(m, crew, { now, isWith }) {
    const { marks, notes, stats } = crew, { all = [], more: older = 0 } = notes[m.who] ?? {}, kinds = this.world.sheets.get(m.who)?.funny.kinds ?? [];
    return { entry: crew.regard[m.who] ?? {}, isWith, carried: !!stats.did?.includes('mast'), own: marks.own?.[m.who] ?? [], notes: all.filter(([text]) => notable(text, this.world)).map(([text, at]) => ({ text, at })), older, habit: habitOf(stats), kind: kindFor(kinds, marks.laughs?.[m.who], marks.jokes?.[m.who] ?? 0), now };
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
    if (m.wears) put('wore', [wornAs(m.wears), now]);
    if (m.hint) crew.marks = { ...crew.marks, hint: { id: m.hint.id, step: Math.min(2, m.hint.step), at: crew.played, by: m.who } };
    if (m.news) this.spent(crew, `${m.news.id} ${m.who}`, !!answer.news);
  }

  spent(crew, key, isTold) {
    const all = this.offered.get(crew) ?? new Map(), many = (all.get(key) ?? 0) + 1;
    this.offered.set(crew, all.set(key, many));
    if (isTold || many > 1) crew.marks = { ...crew.marks, news: [...(crew.marks.news ?? []), key].slice(-48) };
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
