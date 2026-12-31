// The minds on the server: a page of somebody who sits in a party asks what one person does now, in small words both know (minds/moment.js); here it is checked, the tier worked out, the purse asked for the most it can cost, the words put together (minds/prompt.js), the door asked, and the answer let through the gate (minds/deeds.js) or not at all. `null` means: let the rules answer; it never throws, whatever it is told. One thought at a time for a seat, a few for an address, so many for all, and none without a player there. A door that fails again and again, or refuses the key, is left alone for a while. What failed is counted by its kind and never kept in words.
import { existsSync, readFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { mostOf, paidFor } from './purse.mjs';

const home = ['./minds/', '../minds/'].map((d) => new URL(d, import.meta.url)).find((d) => existsSync(fileURLToPath(new URL('world.js', d)))), read = (f) => JSON.parse(readFileSync(new URL(f, home), 'utf8')), part = (f) => import(new URL(f, home).href);
const [{ World }, { passes }, { sound }, { Shape, now: nowOf, stands }, { asksMachine, isRude }, { Depth, thinksNow, tierOf }, { isRow, Memory }] = await Promise.all(['world.js', 'deeds.js', 'moment.js', 'prompt.js', 'scripted.js', 'tiers.js', 'memory.js'].map(part));
export const Within = 2400, Patient = 6000, Day = 86400e3, AtOnce = { all: 24, address: 8 }, Fails = 4, Rests = 60e3, RestsLong = 300e3;
const Busy = [429, 529], NotPaid = (e) => (e?.status >= 400 && e.status < 500 && ![408, 499].includes(e.status)) || e?.status === 529, wait = (ms) => new Promise((r) => setTimeout(r, ms));

export function remembers({ rows, worn }, row) {
  const all = new Memory(rows, worn);
  all.adds(row);
  return { rows: all.rows, worn: all.worn };
}

export function worldIn() {
  const { people, words } = read('people.json');
  return new World({ places: read('places.json'), people, words, story: read('story.json'), sheets: Object.fromEntries(people.map(({ id }) => [id, read(`people/${id}.json`)])) });
}

export class Minds {
  constructor({ door, purse, world = worldIn(), clock = () => Date.now(), within = Within, patient = Patient, atOnce = AtOnce, again = 150 }) {
    Object.assign(this, { door, purse, world, clock, within, patient, atOnce, again, asking: new Map(), failed: 0, restsTill: 0 });
  }

  get on() {
    return !!this.door;
  }

  knows(row) {
    return isRow([...row, 0], this.world);
  }

  async thinks(p, whose) {
    try {
      return await this.thought(p, whose);
    } catch {
      this.purse.count('broke');
      return null;
    }
  }

  isFull(address) {
    return this.asking.size >= this.atOnce.all || [...this.asking.values()].filter((a) => a === address).length >= this.atOnce.address;
  }

  async thought(p, { party, address, seat, common, person: whoAsks }) {
    if (!this.door || this.asking.has(seat)) return null;
    const now = this.clock(), m = sound({ ...p, day: Math.floor(now / Day) }, this.world, now);
    if (!m) return this.purse.count('unsound'), null;
    if ((m.why === 'words' && asksMachine(m.words)) || [m.words, m.chose?.say, ...m.talk.map(([, text]) => text)].some((text) => text && isRude(text))) return null;
    const person = this.world.people.get(m.who), tier = tierOf({ base: person.tier, spoken: m.spoken, aboard: m.comes || m.afloat, sinks: this.purse.sinks() }), { model, out } = Depth[tier];
    if (!thinksNow(tier, { why: m.why, spoken: m.spoken })) return null;
    if (now < this.restsTill && this.restsTill - now <= RestsLong) return this.purse.count('rests'), null;
    if (this.isFull(address)) return this.purse.count('crowded'), null;
    const stays = stands(this.world, m.who, tier), text = nowOf(m, this.world, tier), pays = this.purse.takes(mostOf(model, { stays, now: text, out }), { party, address, common, person: whoAsks });
    if (!pays) return null;
    this.asking.set(seat, address);
    const began = performance.now(), within = m.spoken || m.why === 'happened' ? this.within : this.patient, stop = new AbortController(), late = setTimeout(() => stop.abort(new Error('late')), within);
    let paid = 0;
    try {
      await this.purse.sure();
      this.purse.count('calls');
      paid = null;
      const { text: said, used } = await this.asks({ model, stays, now: text, shape: Shape, out, within, signal: stop.signal });
      paid = paidFor(model, used);
      this.failed = 0;
      this.purse.took(performance.now() - began, `${m.who}, ${tier}`);
      const answer = passes(JSON.parse(said), m, this.world);
      if (answer.why) return this.purse.count('refused'), this.purse.count(`why ${answer.why.split(':')[0]}`), null;
      return { ...answer, tier };
    } catch (e) {
      if (NotPaid(e)) paid = 0;
      if (e instanceof SyntaxError) return this.purse.count('refused'), null;
      this.fails(e, stop.signal.aborted, now);
      return null;
    } finally {
      clearTimeout(late);
      this.asking.delete(seat);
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
