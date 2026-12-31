// The minds on the server: a page of somebody who sits in a party asks what one person does now, in small words both know (minds/moment.js); here it is checked, the tier worked out, the purse asked, the words put together (minds/prompt.js), the door asked, and the answer let through the gate (minds/deeds.js) or not at all. `null` means: let the rules answer. One thought at a time for a seat, and none without a player there.
import { existsSync, readFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { priceOf, tokensOf } from './purse.mjs';

const home = ['./minds/', '../minds/'].map((d) => new URL(d, import.meta.url)).find((d) => existsSync(fileURLToPath(new URL('world.js', d)))), read = (f) => JSON.parse(readFileSync(new URL(f, home), 'utf8')), part = (f) => import(new URL(f, home).href);
const [{ World }, { passes }, { sound }, { Shape, now: nowOf, stands }, { asksMachine, isRude }, { Depth, thinksNow, tierOf }] = await Promise.all(['world.js', 'deeds.js', 'moment.js', 'prompt.js', 'scripted.js', 'tiers.js'].map(part));
export const Within = 2400, Patient = 6000, Day = 86400e3;

export function worldIn() {
  const { people, words } = read('people.json');
  return new World({ places: read('places.json'), people, words, story: read('story.json'), sheets: Object.fromEntries(people.map(({ id }) => [id, read(`people/${id}.json`)])) });
}

export class Minds {
  constructor({ door, purse, world = worldIn(), clock = () => Date.now(), within = Within, patient = Patient }) {
    Object.assign(this, { door, purse, world, clock, within, patient, asking: new Set() });
  }

  get on() {
    return !!this.door;
  }

  async thinks(p, { party, address, seat }) {
    if (!this.door || this.asking.has(seat)) return null;
    const now = this.clock(), m = sound({ ...p, day: Math.floor(now / Day) }, this.world, now);
    if (!m) return this.purse.count('unsound'), null;
    if (m.why === 'words' && (isRude(m.words) || asksMachine(m.words))) return null;
    const person = this.world.people.get(m.who), tier = tierOf({ base: person.tier, spoken: m.spoken, aboard: m.comes || m.afloat, sinks: this.purse.sinks() }), depth = Depth[tier];
    if (!thinksNow(tier, { why: m.why, spoken: m.spoken })) return null;
    const stays = stands(this.world, m.who, tier), text = nowOf(m, this.world, tier), kept = tokensOf(stays.join('').length), fresh = tokensOf(text.length), pays = this.purse.takes(priceOf(depth.model, { kept, fresh, out: depth.out }) * 2, { party, address });
    if (!pays) return null;
    const began = performance.now(), stop = new AbortController(), within = m.spoken || m.why === 'happened' ? this.within : this.patient, late = setTimeout(() => stop.abort(new Error('late')), within);
    this.asking.add(seat);
    this.purse.count('calls');
    let price = priceOf(depth.model, { kept, fresh, out: depth.out });
    try {
      const { text: said, used } = await this.door({ model: depth.model, stays, now: text, shape: Shape, out: depth.out, within, signal: stop.signal });
      price = priceOf(depth.model, used ?? { kept, fresh, out: tokensOf(said.length) });
      this.purse.took(performance.now() - began, `${m.who}, ${tier}`);
      const answer = passes(JSON.parse(said), m, this.world);
      if (answer.why) return this.purse.count('refused'), this.purse.count(`why ${answer.why.split(':')[0]}`), null;
      return { ...answer, tier };
    } catch (e) {
      this.purse.count(stop.signal.aborted ? 'late' : e instanceof SyntaxError ? 'refused' : 'failed');
      return null;
    } finally {
      clearTimeout(late);
      this.asking.delete(seat);
      pays(price);
    }
  }
}
