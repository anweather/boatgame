// The minds on the server: a page of somebody who sits in a party asks what one person does now, in small words both know (minds/moment.js); here it is checked, the tier worked out, the purse asked for the most it can cost, the words put together (minds/prompt.js), the door asked, and the answer let through the gate (minds/deeds.js) or not at all. `null` means: let the rules answer; it never throws, whatever it is told. One thought at a time for a seat, but a sentence somebody typed breaks off the one under way or waits for it, has more time, and is asked once more when nothing or nothing that can be said came back; a few for an address, so many for all, and none without a player there. A door that fails again and again, or refuses the key, is left alone for a while. Why the rules had to answer is counted by its reason, for what was typed, chosen and walking up each by itself, and never kept in words.
import { existsSync, readFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { mostOf, paidFor } from './purse.mjs';

const home = ['./minds/', '../minds/'].map((d) => new URL(d, import.meta.url)).find((d) => existsSync(fileURLToPath(new URL('world.js', d)))), read = (f) => JSON.parse(readFileSync(new URL(f, home), 'utf8')), part = (f) => import(new URL(f, home).href);
const [{ World }, { passes }, { sound }, { Shape, now: nowOf, onceMore, stands }, { asksMachine, isRude }, { Depth, thinksNow, tierOf }, { isRow, Memory }, { jokeIn, tellsJoke }] = await Promise.all(['world.js', 'deeds.js', 'moment.js', 'prompt.js', 'scripted.js', 'tiers.js', 'memory.js', 'jokes.js'].map(part));
export const Within = 2400, Heard = 5700, Patient = 6000, Patience = 1300, Day = 86400e3, AtOnce = { all: 24, address: 8 }, Fails = 4, Rests = 60e3, RestsLong = 300e3;
const BrokenOff = 'broken off', Hows = { words: 'typed', said: 'chosen', spoken: 'walked up' }, Busy = [429, 529], NotPaid = (e) => (e?.status >= 400 && e.status < 500 && ![408, 499].includes(e.status)) || e?.status === 529, wait = (ms) => new Promise((r) => setTimeout(r, ms));

export function remembers({ rows, worn }, row) {
  const all = new Memory(rows, worn);
  all.adds(row);
  return { rows: all.rows, worn: all.worn };
}

export function worldIn() {
  const { people, words, overheard } = read('people.json');
  return new World({ places: read('places.json'), people, words, story: read('story.json'), overheard, sheets: Object.fromEntries(people.map(({ id }) => [id, read(`people/${id}.json`)])) });
}

export class Minds {
  constructor({ door, purse, world = worldIn(), clock = () => Date.now(), within = Within, heard = Heard, patient = Patient, patience = Patience, atOnce = AtOnce, again = 150 }) {
    Object.assign(this, { door, purse, world, clock, within, heard, patient, patience, atOnce, again, asking: new Map(), failed: 0, restsTill: 0 });
  }

  get on() {
    return !!this.door;
  }

  knows(row) {
    return isRow([...row, 0], this.world);
  }

  async thinks(p, whose) {
    let said;
    try {
      said = await this.thought(p, whose);
    } catch {
      this.purse.count('broke');
      said = 'broke';
    }
    if (said === 'no door') return null;
    return this.counts(p, said);
  }

  counts(p, said) {
    const how = Hows[p?.why] ?? 'by itself';
    this.purse.turns();
    this.purse.count(`${how}: asked`);
    if (said.tier === 'jokes') this.purse.count(`${how}: a written joke`);
    else this.purse.count(`${how}: ${typeof said === 'string' ? `by the rules, ${said}` : 'answered'}`);
    return typeof said === 'string' ? null : said;
  }

  notAsked(many) {
    for (let i = 0; i < many; i++) this.counts({ why: 'words' }, 'the page never asked');
  }

  isFull(address) {
    const all = [...this.asking.values()];
    return all.length >= this.atOnce.all || all.filter((a) => a.address === address).length >= this.atOnce.address;
  }

  async comesFirst(seat, typed) {
    const on = this.asking.get(seat);
    if (!typed) return 'under way';
    if (on.waited) return 'too many';
    on.waited = true;
    if (!on.typed) on.stop.abort(new Error(BrokenOff));
    await on.over;
    return this.asking.has(seat) ? 'too many' : '';
  }

  told(person, m) {
    const talk = m.talk.flatMap(([who, text]) => (who && jokeIn(person, text) ? [jokeIn(person, text).id] : [])), before = person.jokes.slice(0, m.count % person.jokes.length).map((j) => j.id).filter((id) => !talk.includes(id));
    return [...before, ...talk];
  }

  async thought(p, { seat, ...whose }) {
    if (!this.door) return 'no door';
    const now = this.clock(), m = sound({ ...p, day: Math.floor(now / Day) }, this.world, now);
    if (!m) return this.purse.count('unsound'), 'unsound';
    if (m.why === 'words' && asksMachine(m.words)) return 'asks a machine';
    if ([m.words, m.chose?.say].some((text) => text && isRude(text))) return 'rude';
    m.talk = m.talk.filter(([, text]) => !isRude(text));
    const person = this.world.people.get(m.who), joke = tellsJoke(m, this.world, this.told(person, m));
    if (joke) return { ...joke, tier: 'jokes' };
    const typed = m.why === 'words', tier = tierOf({ base: person.tier, spoken: m.spoken, typed, aboard: m.comes || m.afloat, sinks: this.purse.sinks() });
    if (!thinksNow(tier, { why: m.why, spoken: m.spoken })) return tier === 'scripted' ? 'the purse is low' : 'not worth a thought';
    if (now < this.restsTill && this.restsTill - now <= RestsLong) return this.purse.count('rests'), 'the door rests';
    const waits = this.asking.has(seat) && await this.comesFirst(seat, typed);
    if (waits) return waits;
    if (this.isFull(whose.address)) return this.purse.count('crowded'), 'crowded';
    let over;
    const on = { address: whose.address, typed, stop: new AbortController(), over: new Promise((r) => (over = r)) }, within = typed ? this.heard : m.spoken || m.why === 'happened' ? this.within : this.patient, till = performance.now() + within, late = setTimeout(() => on.stop.abort(new Error('late')), within);
    this.asking.set(seat, on);
    try {
      const asked = { m, tier, whose, on, within, now }, text = nowOf(m, this.world, tier), first = await this.once(asked, text);
      if (!first.why || !typed || first.ends || till - performance.now() < this.patience) return first.why ?? first;
      this.purse.count('asked once more');
      const second = await this.once({ ...asked, within: Math.ceil(till - performance.now()) }, onceMore(text, first.why, m));
      return second.why ?? second;
    } finally {
      clearTimeout(late);
      this.asking.delete(seat);
      over();
    }
  }

  async once({ m, tier, whose, on, within, now }, text) {
    const { model, out } = Depth[tier], stays = stands(this.world, m.who, tier), pays = this.purse.takes(mostOf(model, { stays, now: text, out }), whose), { signal } = on.stop;
    if (!pays) return { why: 'the purse is empty', ends: true };
    const began = performance.now();
    let paid = 0;
    try {
      await this.purse.sure();
      signal.throwIfAborted();
      this.purse.count('calls');
      paid = null;
      const { text: said, used } = await this.asks({ model, stays, now: text, shape: Shape, out, within, signal });
      paid = paidFor(model, used);
      this.failed = 0;
      this.purse.took(performance.now() - began, `${m.who}, ${tier}`);
      const answer = passes(JSON.parse(said), m, this.world);
      const { cut, ...does } = answer, how = Hows[m.why] ?? 'by itself';
      if (cut) this.purse.count(`${how}: cut short`);
      if (!answer.why) return { ...does, tier };
      if (answer.why === 'too long') this.purse.count(`${how}: thrown away, too long`);
      this.purse.count('refused');
      this.purse.count(`why ${answer.why.split(':')[0]}`);
      return { why: answer.why.split(':')[0] };
    } catch (e) {
      if (NotPaid(e)) paid = 0;
      if (e instanceof SyntaxError) return this.purse.count('refused'), { why: 'no sense' };
      if (signal.aborted && signal.reason?.message === BrokenOff) return this.purse.count('broken off'), { why: 'broken off', ends: true };
      this.fails(e, signal.aborted, now);
      return { why: signal.aborted ? 'late' : 'failed', ends: true };
    } finally {
      pays(paid);
    }
  }

  async asks(asked) {
    try {
      return await this.door(asked);
    } catch (e) {
      if (!Busy.includes(e?.status) || asked.signal.aborted) throw e;
      await wait(this.again);
      if (asked.signal.aborted) throw e;
      return this.door(asked);
    }
  }

  fails(e, late, now) {
    this.failed++;
    this.purse.count(late ? 'late' : 'failed');
    if (Number.isInteger(e?.status)) this.purse.count(`why door ${e.status}`);
    const shut = [401, 402, 403].includes(e?.status);
    if (shut || this.failed >= Fails) Object.assign(this, { failed: 0, restsTill: now + (shut ? RestsLong : Rests) });
  }
}
