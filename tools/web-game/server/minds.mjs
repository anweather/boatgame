// The minds on the server: a page of somebody who sits in a party asks what one person does now, in small words both know (minds/moment.js); here it is checked, the tier worked out, the purse asked for the most it can cost, the words put together (minds/prompt.js), the door asked, and the answer let through the gate (minds/deeds.js) or not at all. `null` means: let the rules answer; it never throws, whatever it is told. One thought at a time for a seat, but a sentence somebody typed breaks off the one under way or waits for it, has more time, and is asked once more when nothing or nothing that can be said came back; a few for an address, so many for all, and none without a player there. Small talk goes to the person's own model, what counts to the large one, which thinks first (minds/tiers.js): its line is told sentence by sentence as it comes, each through the gate before it is said, and what was said is never taken back; when three seconds before its limit not one word of it has come the middle model is asked too, and its answer stands in when the large one is late, refused or too dear (and the person's own model for that one). A page may also ask ahead, for the one thing to say that stands under the thumb or for the greeting of somebody one walks up to: that is thought in a lane of its own, dropped when something else is said, and not done at all when the purse runs low. The end a mind made with the name of a knock-knock is kept for that seat until it is asked for. A door that fails again and again, or refuses the key, is left alone for a while. How long each kind of talk took is kept (purse.timed). Why the rules had to answer is counted by its reason, for what was typed, chosen and walking up each by itself, and never kept in words.
import { existsSync, readFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';
import { mostOf, paidFor } from './purse.mjs';
import { Standing } from './standing.mjs';
import { Steers } from './steering.mjs';

const home = ['./minds/', '../minds/'].map((d) => new URL(d, import.meta.url)).find((d) => existsSync(fileURLToPath(new URL('world.js', d)))), read = (f) => JSON.parse(readFileSync(new URL(f, home), 'utf8')), part = (f) => import(new URL(f, home).href);
const [{ World }, { keepsTo, passes, sayIn, soFar }, { sound }, { Shape, now: nowOf, onceMore, stands }, { asksMachine, isRude }, { Depth, isDeep, talkOf, thinksNow, tierOf }, { isRow }, { atOnce, nameIn, partOf }, { filled, Files, steeringOf, wrongIn, wrongInSheet }, { notable, NoteShape }, { changeAsked, onceMoreAsked, planAsked, planIn, planShape }, { wrongWith }] = await Promise.all(['world.js', 'deeds.js', 'moment.js', 'prompt.js', 'scripted.js', 'tiers.js', 'memory.js', 'knock.js', 'steering.js', 'notes.js', 'planning.js', 'errand.js'].map(part));
export const Within = 2400, Heard = 5700, Patient = 6000, Patience = 1300, Spare = 3000, Rest = 4000, Plans = 600e3, Day = 86400e3, AtOnce = { all: 24, address: 8 }, Fails = 4, Rests = 60e3, RestsLong = 300e3;
const steeringIn = () => ({ rules: readFileSync(new URL(`steering/${Files[0]}`, home), 'utf8'), words: read(`steering/${Files[1]}`) });
const BrokenOff = 'broken off', TooDear = 'the purse is empty', Hows = { words: 'typed', said: 'chosen', spoken: 'walked up' }, Busy = [429, 529], NotPaid = (e) => (e?.status >= 400 && e.status < 500 && ![408, 499].includes(e.status)) || e?.status === 529, wait = (ms) => new Promise((r) => setTimeout(r, ms));

export function worldIn() {
  const { people, words, overheard } = read('people.json');
  return new World({ places: read('places.json'), people, words, story: read('story.json'), errands: read('errands.json'), overheard, steering: steeringOf(steeringIn()), sheets: Object.fromEntries(people.map(({ id }) => [id, read(`people/${id}.json`)])) });
}

export const remembers = new Standing(worldIn());

export class Minds {
  constructor({ door, purse, world = worldIn(), clock = () => Date.now(), within = Within, heard = Heard, patient = Patient, patience = Patience, most = AtOnce, again = 150, spare = null, slower = 1, words = null }) {
    Object.assign(this, { door, purse, world, clock, within, heard, patient, patience, most, again, spare, slower, asking: new Map(), aheads: new Map(), planned: new Map(), talked: new Map(), thoughtAhead: new Map(), standing: new Standing(world), failed: 0, restsTill: 0, steers: new Steers({ own: steeringIn(), sheets: world.sheets, folder: words, checks: { steeringOf, wrongIn, wrongInSheet }, clock }) });
    this.steers.looks(world);
  }

  get on() {
    return !!this.door;
  }

  knows(row) {
    return isRow([...row, 0], this.world);
  }

  async thinks(p, whose, { says = null, ahead = false } = {}) {
    const began = performance.now(), times = { talk: null, first: null };
    let said;
    try {
      said = await this.thought(p, whose, { ahead, times, says: (say, whole) => {
        times.first ??= performance.now() - began;
        says?.(say, whole);
      } });
    } catch {
      this.purse.count('broke');
      said = 'broke';
    }
    if (said === 'no door') return null;
    if (typeof said !== 'string') this.plans(whose.seat, p, said);
    if (typeof said !== 'string' && times.talk) this.purse.timed(`${times.talk}${ahead ? ', ahead' : ''}`, times.first, performance.now() - began);
    return ahead ? this.countsAhead(said) : this.counts(p, said);
  }

  countsAhead(said) {
    this.purse.count('thought ahead: asked');
    if (typeof said === 'string') return this.purse.count(`thought ahead: not, ${said}`), null;
    return said;
  }

  hadReady(many, seat = null) {
    this.purse.count('thought ahead: taken', many);
    this.thoughtAhead.get(seat)?.();
    this.thoughtAhead.delete(seat);
  }

  plans(seat, p, { say, then }) {
    if (then) this.planned.set(seat, { who: p.who, name: nameIn(say), then, till: this.clock() + Plans });
    for (const [k, plan] of this.planned) if (plan.till < this.clock()) this.planned.delete(k);
  }

  endFor(seat, m) {
    const plan = this.planned.get(seat), at = partOf(m);
    if (at?.part !== 'end' || plan?.who !== m.who || plan.name !== at.name) return null;
    const a = passes({ say: plan.then, deed: 'look', with: 'you', offers: [{ do: 'say', with: '', say: 'Another one!' }] }, m, this.world);
    return a.why ? null : a;
  }

  counts(p, said) {
    const how = Hows[p?.why] ?? 'by itself';
    this.purse.turns();
    this.purse.count(`${how}: asked`);
    this.purse.count(`${how}: ${typeof said === 'string' ? `by the rules, ${said}` : 'answered'}`);
    return typeof said === 'string' ? null : said;
  }

  notAsked(many) {
    for (let i = 0; i < many; i++) this.counts({ why: 'words' }, 'the page never asked');
  }

  isFull(address) {
    const all = [...this.asking.values()];
    return all.length >= this.most.all || all.filter((a) => a.address === address).length >= this.most.address;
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

  async thought(p, whose, how) {
    const now = this.clock(), { crew = null, seat } = whose, kept = crew && this.world.people.has(p?.who) ? this.standing.looksAt(p, crew, { now, isWith: whose.isWith }) : null, m = sound({ ...p, day: Math.floor(now / Day) }, this.world, now, kept?.entry, kept?.isWith);
    if (!this.door) return 'no door';
    if (!m) return this.purse.count('unsound'), 'unsound';
    if (kept) Object.assign(m, kept, { entry: undefined, isWith: undefined, kind: ['joke', 'story'].includes(talkOf(m)) ? kept.kind : null });
    m.wears &&= kept ? m.wears : null;
    if (kept) Object.assign(m, this.standing.brings(m, crew, { now, news: whose.news ?? [] }));
    const answer = await this.thinksOf(m, whose, { ...how, now });
    if (crew && typeof answer !== 'string') this.learns(m, whose, answer, { now, ahead: how.ahead, seat });
    return answer;
  }

  learns(m, whose, answer, { now, ahead, seat }) {
    const { crew, mates = () => [], touches = () => {} } = whose, own = mates(), does = () => this.standing.heard(crew, m, answer, { now, mates: own, isJoke: talkOf(m) === 'joke' });
    if (ahead) return this.thoughtAhead.set(seat, does);
    does();
    if (answer.tone) touches([crew, ...own]);
    if (m.why !== 'words') return;
    if (this.talked.get(seat)?.who !== m.who) this.over(seat);
    this.talked.set(seat, { who: m.who, crew, whose, talk: [...m.talk, [1, answer.say]] });
  }

  async thinksOf(m, { seat, ...whose }, { says, ahead, times, now }) {
    this.steers.looks(this.world);
    if (m.why === 'words' && asksMachine(m.words)) return 'asks a machine';
    if ([m.words, m.chose?.say].some((text) => text && isRude(text))) return 'rude';
    if (ahead && !['said', 'spoken'].includes(m.why)) return 'nothing to say';
    m.talk = m.talk.filter(([, text]) => !isRude(text));
    const person = this.world.people.get(m.who), typed = m.why === 'words', sinks = this.purse.sinks(), ready = sinks < 3 ? atOnce(m, person, { minds: true }) : null, known = ready ? passes(ready, m, this.world) : this.endFor(seat, m);
    if (known && !known.why) return { ...known, tier: 'at once' };
    const lows = this.purse.lows(whose), talk = talkOf(m), of = { base: person.tier, spoken: m.spoken, typed, aboard: m.comes || m.afloat, sinks }, small = tierOf(of), tier = tierOf({ ...of, talk, lows });
    if (ahead && (sinks || lows)) return 'the purse is low';
    if (!thinksNow(tier, { why: m.why, spoken: m.spoken })) return tier === 'scripted' ? 'the purse is low' : 'not worth a thought';
    if (now < this.restsTill && this.restsTill - now <= RestsLong) return this.purse.count('rests'), 'the door rests';
    const lane = ahead ? this.aheads : this.asking;
    this.aheads.get(seat)?.stop.abort(new Error(BrokenOff));
    const waits = !ahead && lane.has(seat) && await this.comesFirst(seat, typed);
    if (waits) return waits;
    if (ahead ? this.aheads.size >= this.most.all / 2 : this.isFull(whose.address)) return this.purse.count('crowded'), 'crowded';
    times.talk = talk;
    let over;
    const on = { address: whose.address, typed, stop: new AbortController(), over: new Promise((r) => (over = r)) }, asked = { m, whose, on, now, says };
    lane.set(seat, on);
    try {
      return await (isDeep(tier) ? this.deeply({ ...asked, tier, small: small === 'scripted' ? 'simple' : small }) : this.quickly({ ...asked, tier, small, within: Depth[tier].within ?? (typed ? this.heard : m.spoken || m.why === 'happened' ? this.within : this.patient) }));
    } finally {
      if (lane.get(seat) === on) lane.delete(seat);
      over();
    }
  }

  async quickly({ tier, small, within, ...asked }) {
    const { m, on } = asked, typed = m.why === 'words', till = performance.now() + within, late = setTimeout(() => on.stop.abort(new Error('late')), within), text = nowOf(m, this.world, tier), { signal } = on.stop;
    try {
      const first = await this.once({ ...asked, tier, within, signal }, text);
      if (first.why === TooDear && tier === 'middle' && small !== 'scripted') return await this.quickly({ ...asked, tier: small, small, within });
      if (!first.why || !typed || first.ends || till - performance.now() < this.patience) return first.why ?? first;
      this.purse.count('asked once more');
      const second = await this.once({ ...asked, tier, within: Math.ceil(till - performance.now()), signal }, onceMore(text, first.why, m, this.world));
      return second.why ?? second;
    } finally {
      clearTimeout(late);
    }
  }

  async deeply({ tier, small, says, ...asked }) {
    const { m, on } = asked, limit = Depth[tier].within * this.slower, deep = new AbortController(), other = new AbortController(), gives = (c) => () => c.abort(on.stop.signal.reason), all = [deep, other].map(gives);
    let said = '', late = setTimeout(() => deep.abort(new Error('late')), limit), spare = null;
    const hears = (say, whole) => {
      if (!said) clearTimeout(late), clearTimeout(waits), (late = setTimeout(() => deep.abort(new Error('late')), Rest)), other.abort(new Error(BrokenOff));
      said = say;
      says(say, whole);
    }, asksOne = (by, why) => this.once({ ...asked, tier: by, within: this.heard, signal: other.signal }, why ? onceMore(nowOf(m, this.world, by), why, m, this.world) : nowOf(m, this.world, by)), asksOther = (why = null) => (spare ??= asksOne('middle', why).then((a) => (a.why && a.why !== BrokenOff ? asksOne(small, why) : a))), waits = setTimeout(asksOther, this.spare ?? limit - Spare);
    for (const f of all) on.stop.signal.addEventListener('abort', f);
    try {
      const first = await this.once({ ...asked, tier, within: limit + Rest, signal: deep.signal, says: hears }, nowOf(m, this.world, tier));
      if (!first.why) return first;
      if (first.why === BrokenOff || on.stop.signal.aborted) return BrokenOff;
      clearTimeout(waits);
      this.purse.count('another model stood in');
      const second = await Promise.race([asksOther(first.ends ? null : first.why), wait(first.why === 'late' ? this.patience : this.heard).then(() => ({ why: 'late' }))]);
      if (!second.why) says(second.say, true);
      return second.why ? first.why : second;
    } finally {
      clearTimeout(late);
      clearTimeout(waits);
      other.abort(new Error(BrokenOff));
      for (const f of all) on.stop.signal.removeEventListener('abort', f);
    }
  }

  async once({ m, tier, whose, within, now, signal, says = null }, text) {
    const { model, out, effort } = Depth[tier], stays = stands(this.world, m.who, tier), pays = this.purse.takes(mostOf(model, { stays, now: text, out }), whose);
    if (!pays) return { why: TooDear, ends: true };
    const began = performance.now(), by = `words ${this.world.steering.version}, ${model}`, how = Hows[m.why] ?? 'by itself', hears = says && ((json) => {
      const so = signal.aborted ? null : sayIn(json), say = so && (so.whole || !said) ? soFar(so, m, this.world) : '';
      if (say.length > said.length && say.startsWith(said)) says((said = say), so.whole);
    });
    let paid = 0, said = '';
    try {
      await this.purse.sure();
      signal.throwIfAborted();
      this.purse.count('calls');
      this.purse.count(`${by}: asked`);
      paid = null;
      const { text: json, used } = await this.asks({ model, effort, stays, now: text, shape: Shape, out, within, signal, hears });
      paid = paidFor(model, used);
      if (!json) this.purse.count(`${tier}: thought too long`);
      this.failed = 0;
      this.purse.took(performance.now() - began, `${m.who}, ${tier}`);
      const answer = passes(JSON.parse(json), m, this.world), { cut, ...does } = said ? keepsTo(said, answer, m, this.world) : answer;
      if (cut) this.purse.count(`${how}: cut short`);
      if (answer.why === 'too long') this.purse.count(`${how}: thrown away, too long`);
      this.purse.count(`${by}: ${does.why ? `refused, ${answer.why.split(':')[0]}` : 'answered'}`);
      if (!does.why) return { ...does, tier };
      this.purse.count('refused');
      this.purse.count(`why ${answer.why.split(':')[0]}`);
      return { why: answer.why.split(':')[0] };
    } catch (e) {
      if (NotPaid(e)) paid = 0;
      if (e?.used) paid = paidFor(model, e.used);
      const broken = signal.aborted && signal.reason?.message === BrokenOff;
      this.purse.count(`${by}: ${broken ? 'broken off' : signal.aborted ? 'late' : e instanceof SyntaxError ? 'refused, no sense' : 'failed'}`);
      if (broken) this.purse.count('broken off');
      else if (e instanceof SyntaxError) this.purse.count('refused');
      else this.fails(e, signal.aborted, now);
      if (said && !broken) return { ...keepsTo(said, { why: 'late' }, m, this.world), tier, cut: undefined };
      return broken ? { why: BrokenOff, ends: true } : e instanceof SyntaxError ? { why: 'no sense' } : { why: signal.aborted ? 'late' : 'failed', ends: true };
    } finally {
      pays(paid);
    }
  }

  async over(seat) {
    const on = this.talked.get(seat);
    this.talked.delete(seat);
    if (!on || !this.door || this.purse.sinks() > 1 || on.talk.filter(([who]) => !who).length < 2) return false;
    const { notes: w } = this.world.steering.words, { model, effort, out } = Depth.note, now = filled(w.talk, { talk: on.talk.map(([who, said]) => `${who ? this.world.called(on.who) : 'The player'}: ${said.replace(/[<>]/g, ' ')}`).join('\n') }), stays = [filled(w.asks, { name: this.world.called(on.who) })], pays = this.purse.takes(mostOf(model, { stays, now, out }), on.whose);
    if (!pays) return false;
    let paid = null, note = null;
    try {
      const { text: json, used } = await this.asks({ model, effort, stays, now, shape: NoteShape, out, within: this.heard, signal: AbortSignal.timeout(this.heard), hears: null });
      paid = paidFor(model, used);
      note = notable(JSON.parse(json).note, this.world);
    } catch (e) {
      if (NotPaid(e)) paid = 0;
    } finally {
      pays(paid);
    }
    this.purse.count(`notes of talks: ${note ? 'kept' : 'not kept'}`);
    if (note) this.standing.notes(on.crew, on.who, note, this.clock());
    return !!note;
  }

  async plansErrand(p, order, { crew = null, ...whose }, ways) {
    const now = this.clock(), kept = crew && this.world.people.has(p?.who) ? this.standing.looksAt(p, crew, { now, isWith: whose.isWith }) : null, m = sound({ ...p, day: Math.floor(now / Day) }, this.world, now, kept?.entry, kept?.isWith);
    if (!m || [m.words, m.chose?.say].some((text) => text && isRude(text)) || this.isFull(whose.address)) return null;
    m.talk = m.talk.filter(([, text]) => !isRude(text));
    return this.planned_({ text: planAsked(m, order, this.world), m, whose: { ...whose, crew }, takes: (a) => planIn(a, { m, ways, world: this.world, isTyped: order }), fine: (a) => a.will === 'no' || !a.why });
  }

  async changesErrand(e, left, hour, whose, ways, since) {
    const m = { who: e.who, place: 'home', hour }, last = e.steps.at(-1), at = { at: last?.at, holds: e.holds?.thing ?? null, told: !!e.told, since };
    return this.planned_({ text: changeAsked(e, { left, hour }, this.world), m, whose, once: true, takes: ({ steps, gives }) => {
      const all = Array.isArray(steps) ? steps.map((s) => ({ tool: String(s?.tool ?? ''), with: String(s?.with ?? '') })) : [], why = wrongWith(all, ways, at);
      return why ? { why } : { steps: all, gives };
    }, fine: (a) => !a.why });
  }

  async planned_({ text, m, whose, takes, fine, once = false }) {
    this.steers.looks(this.world);
    const now = this.clock(), how = once ? 'a change of plan' : 'a plan';
    if (!this.door || this.purse.sinks() > 1 || now < this.restsTill) return this.purse.count(`${how}: by the rules, not asked`), null;
    const { model, effort, out, within } = Depth.plan, stays = stands(this.world, m.who, 'plan'), till = performance.now() + within, signal = AbortSignal.timeout(within);
    let asked = text;
    for (let time = 0; time < (once ? 1 : 2); time++) {
      const pays = this.purse.takes(mostOf(model, { stays, now: asked, out }), whose);
      if (!pays) return this.purse.count(`${how}: by the rules, ${TooDear}`), null;
      let paid = null, a = null;
      try {
        await this.purse.sure();
        this.purse.count('calls');
        const { text: json, used } = await this.asks({ model, effort, stays, now: asked, shape: planShape(this.world.errands), out, within: Math.max(1, Math.ceil(till - performance.now())), signal, hears: null });
        paid = paidFor(model, used);
        this.failed = 0;
        a = takes(JSON.parse(json));
      } catch (e) {
        if (NotPaid(e)) paid = 0;
        if (e?.used) paid = paidFor(model, e.used);
        this.purse.count(`${how}: by the rules, ${signal.aborted ? 'late' : e instanceof SyntaxError ? 'no sense' : 'failed'}`);
        if (!signal.aborted && !(e instanceof SyntaxError)) this.fails(e, false, now);
        return null;
      } finally {
        pays(paid);
      }
      if (fine(a)) return this.purse.count(`${how}: answered${time ? ', at the second try' : ''}`), a;
      this.purse.count(`${how}: refused, ${a.why}`);
      if (till - performance.now() < this.patience) break;
      asked = onceMoreAsked(text, a.why, this.world);
    }
    this.purse.count(`${how}: by the rules, twice unsound`);
    return null;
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
