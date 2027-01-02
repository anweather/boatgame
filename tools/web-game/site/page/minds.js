// People with minds in the page: sees what the player does and what happens (a mast taken up, a lantern hung, somebody in the water, a coconut held out), tells it to the one it concerns as a moment (minds/moment.js), has it thought about by the server if a mind stands behind it and by the rules if not or if it takes too long, and lets the deed that comes back be done by Rar's hands (hand.js) or a villager (soul.js). It keeps what they remember of this player on this device and, where a world is kept, in it, lets what one is to them be seen in how they stand, come near and turn away (regard.js), tells the party what was done, and draws the mark, the three things by the thumb and nothing else (beside.js). What a mind takes long over is hidden: the answer to the one thing to say by the thumb is asked for as soon as it stands there (thinksAhead), a line is said sentence by sentence as it comes (hearsSome), and till then the person turns, thinks with their hands and after two seconds says a word of their own that fits whatever comes (ponders). With several players one page keeps each of the pairs of hands and the others show them (keeping.js); what is for two is left to the two. When several talk with one of them, each sees over them whom a line was for, one's own answer first, and they turn to whom they answered last.
import { Says } from './says.js';
import { Said } from './cast.js';
import { Deeds, defaultLabel, fits, Long, passes, Short } from './deeds.js';
import { Memory } from './memory.js';
import { broughtIn } from './hears.js';
import { atOnce, partOf } from './knock.js';
import { joined, lifeOf, marks, mattersIn, trusted, withMatters } from './matters.js';
import { leanly, sound } from './moment.js';
import { Bands } from './brings.js';
import { frees, hearsTone, isFreedBy, isSorry, mannersOf, moodOf, regardOf, worthOf } from './regard.js';
import { isRude, Scripted } from './scripted.js';
import { Depth, talkOf, thinksNow, tierOf } from './tiers.js';
import { isSeen, Today } from './today.js';
import { World } from './world.js';
import { Beside } from './beside.js';
import { folkBack } from './comeback.js';
import { nameOf } from './drift.js';
import { Who } from './friends.js';
import { AtTheMast, Hand, isOwn, KeyKas } from './hand.js';
import { Hold, Stood, Works } from './hold.js';
import { Errands } from './errands.js';
import { goalOf, orderIn } from './order.js';
import { goesBy, heardBoth } from './telling.js';
import { Keeping } from './keeping.js';
import { Overhears } from './overhears.js';
import { Villager } from './life.js';
import { Heap, Hook, Posts } from './caps.js';
import { Fire } from './furnacespots.js';
import { Block } from './saltspots.js';
import { Crutch } from './longmast.js';
import { portOf } from './ports.js';
import { Gestures } from './folk.js';
import { kept } from './screen.js';
import { Rest$ } from './rules.js';
import { Soul } from './soul.js';
import { around, flatFar } from './walker.js';

const Ways = { home: [[1322.4, 872.6], [1336.4, 874.8]], caps: [[299.8, 134.4], [300, 104]], mountain: [[450, 303.4], [450, 266]], salt: [[239.4, 69], [235, 63.6]], cay: [] }, Near = 3.1, Seen = 16, Walks = 45, Reaches = 2.3, Leaves = 5.5, Hears = 13, Within = 2500, WithinTyped = 6000, Rests = 26, Every = 20, SitsFor = 9, SeaRests = 30, Holds = 3.2, Looks = 1.2, Signs = 40, Places_ = [...new World(Said).places.keys()], Day = 86400e3, HeadHigh = 0.42, Shelf = 'minds', Asks = /^asked/, Spots = { zer: { at: [1340.1, 1, 872.9], turn: 1.83, kind: 'floor', does: ['hands in the lap, on the ground'] }, niloth: { at: [1331.4, 1, 875.2], turn: 1.4 }, loth: { at: Stood.loth.at, turn: Stood.loth.turn, does: ['scraping a hull', 'hands on the hips, standing', 'scraping a hull'] } }, Made = { widow: { at: [297.7, 138.7], turn: 2.9, does: ['standing easy'], n: 901, size: 0.95, old: 1 }, pilot: { ...Stood.pilot, does: ['shading the eyes, standing', 'standing easy', 'hands on the hips, standing'], n: 902, size: 1.02 }, blower: { ...Stood.blower, does: ['hands on the hips, standing', 'standing easy', 'listening, standing'], n: 903, size: 0.98 } }, Widow = { dark: [297.1, 139.9] }, TheOne = [[295.1, 135.9], [300.3, 137.9]], ComesAfter = 10, Berth = 13, MendsFrom = 9, Rejoins = 2 * 3600e3, Echoes = 7, LandsWithin = 32, SitsWithin = 2, WordsUnder = 0.36, TalksWithin = 4, ComesWithin = 7, WordsHigh = 215, WordsLow = 175, Beside_ = 1.5, Ponders = [2, 5.5], Slack = 1800, Grows = 8, GreetsFrom = 12, Nears = 1, TurnsOff = 1.4, ThinksFor = 12, Ahead = 60, MendsAfter = 6, Weighs = 1;
const world = new World(Said), scripted = new Scripted(world), shelf = () => (globalThis.partyLine?.party ? `${Shelf} ${globalThis.partyLine.party}` : Shelf), stored = (v) => {
  try {
    if (v) localStorage.setItem(shelf(), JSON.stringify(v));
    return JSON.parse(localStorage.getItem(shelf()) ?? 'null');
  } catch {
    return null;
  }
}, lived = (v) => {
  try {
    if (v) localStorage.setItem(`${shelf()} matters`, JSON.stringify(v));
    const was = JSON.parse(localStorage.getItem(`${shelf()} matters`) ?? 'null');
    return { been: (Array.isArray(was?.been) ? was.been : []).filter((k) => world.sails(k)), falls: Number.isInteger(was?.falls) ? was.falls : 0, matters: mattersIn(was?.matters, world) };
  } catch {
    return v ?? { been: [], falls: 0, matters: mattersIn(null) };
  }
}, keyed = (r) => r.slice(1, 4).join(), daysOf = (v) => {
  try {
    if (v) localStorage.setItem(`${shelf()} today`, JSON.stringify(v));
    const was = JSON.parse(localStorage.getItem(`${shelf()} today`) ?? 'null');
    return { at: Number.isFinite(was?.at) ? was.at : 0, used: Object.fromEntries(Object.entries(was?.used ?? {}).filter(([, by]) => Array.isArray(by))), rows: (Array.isArray(was?.rows) ? was.rows : []).filter((r) => Array.isArray(r) && Number.isFinite(r[3]) && isSeen([r[0], r[1], r[2], 0], world)) };
  } catch {
    return v ?? { at: 0, rows: [], used: {} };
  }
};

export function together(kept, own) {
  const many = (rows, k) => rows.filter((r) => keyed(r) === k), keys = [...new Set([...kept, ...own].map(keyed))];
  return keys.flatMap((k) => (many(kept, k).length >= many(own, k).length ? many(kept, k) : many(own, k))).sort((a, b) => a[4] - b[4]);
}

export class Minds {
  constructor(voyage) {
    const kept = stored() ?? {}, me = voyage.page.state.who, sound_ = (rows) => (Array.isArray(rows) ? rows : []).filter((r) => Array.isArray(r) && r.length === 5 && world.people.has(r[1])).map((r) => [me, ...r.slice(1)]), theirs = globalThis.partyLine?.world, known = sound_(theirs?.rows), rows = together(known, sound_(kept.rows)), worn = { ...kept.worn, ...theirs?.worn };
    Object.assign(this, { keeping: null, voyage, world, lately: new Map(), own: new Memory(rows, worn), all: new Memory(rows, worn), souls: new Map(), hand: null, meets: null, asking: null, next: null, owes: new Map(), counts: new Map(), turned: new Map(), ownTill: 0, farOff: new Set(), lines: [], saidAt: -99, readTill: -99, idleAt: 0, clock: 0, sat: 0, satFor: new Set(), seen: {}, tellsAt: 0, queue: theirs?.crew ? rows.filter((r) => !known.some((k) => keyed(k) === keyed(r))).map((r) => r.slice(0, 4)) : [], sent: rows.map(keyed), log: [], asked: new Map(), made: new Map(), greeted: new Set(), nearing: null, regard: theirs?.regard ?? kept.regard ?? {}, stages: new Map(), moods: new Map(), stood: new Map() });
    const { at, rows: seen, used } = theirs?.day ? daysOf(theirs.day) : daysOf(), away = at ? Math.floor((Date.now() - at) / Day) : 0;
    const own = lived();
    this.today = new Today(seen, used);
    this.life = { been: [...new Set([...own.been, ...(theirs?.been ?? [])])], falls: Math.max(own.falls, theirs?.falls ?? 0), matters: joined(mattersIn(theirs?.matters, world), own.matters) };
    if (away) this.saw('back after', '', Math.min(away, 99));
    else if (!at && !rows.length && voyage.morning && !voyage.keptFolk) this.saw('washed up');
    this.hold = new Hold(this);
    this.errands = new Errands(this, Said.errands);
    this.overhears = new Overhears(this, Said.overheard ?? []);
    this.beside = new Beside({ touch: voyage.page.touch, chosen: (o) => this.chooses(o), typed: (text) => this.typed(text), note: () => (this.line?.minds ? Says.aiNote : Says.computerNote) });
    this.listens();
  }

  get line() {
    return globalThis.partyLine ?? null;
  }

  get player() {
    const { voyage: v } = this;
    return v.on ? v.feet() : v.page.body().at;
  }

  get steers() {
    return !!this.hand?.steers;
  }

  get talks() {
    return !!this.meets;
  }

  isComingTo(id = null, within = ComesWithin) {
    const { with: one, faces } = this.voyage.gaze ?? {};
    return !!one && (this.voyage.ownWay || !!faces) && one.far < within && (!id || one.id === id);
  }

  get busy() {
    return !!this.meets || this.lines.length > 0;
  }

  get alone() {
    return !this.friendsNear(60).length;
  }

  friendsNear(within, at = this.player) {
    return [...this.voyage.page.together.friends].filter(([k, f]) => !isOwn(k) && f.at && f.said && flatFar(f.at, at) < within).map(([, f]) => f);
  }

  indexAt(place) {
    return Math.max(0, Places_.indexOf(place));
  }

  placeAt(i) {
    return world.sails(Places_[i]) ? Places_[i] : 'home';
  }

  otherTalker(id) {
    const all = this.keeping?.talkersTo(id) ?? [], to = all.find((peer) => peer === this.turned.get(id));
    if (this.meets?.id === id && !to) return null;
    return this.voyage.page.together.friends.get(to ?? all.at(-1))?.at ?? null;
  }

  comerTo(id) {
    const [first] = this.keeping?.comersTo(id) ?? [];
    return this.voyage.page.together.friends.get(first)?.at ?? null;
  }

  talkerTo(id) {
    return this.otherTalker(id) ?? (this.meets?.id === id ? this.player : null);
  }

  tells() {
    return this.keeping?.tells(this.meets?.id ?? null, this.isComingTo() ? this.voyage.gaze.with.id : null) ?? null;
  }

  asksOar() {
    this.keeping.begs(this.hand.person.id, 'sit', '');
    return true;
  }

  keyOf(town) {
    return world.placeOf(town);
  }

  townOf(place) {
    return world.places.get(place).town;
  }

  get place() {
    const at = this.keyOf(this.voyage.key);
    return at && world.sails(at) ? at : 'home';
  }

  listens() {
    const { line } = this;
    if (!line?.onDid || this.heard === line) return;
    this.heard = line;
    line.onRegard?.((all) => ((this.regard = all), this.weighs()));
    line.onDid((all) => {
      const me = this.voyage.page.state.who, own = new Set(this.sent ?? []);
      this.all = new Memory(this.own.rows, this.own.worn);
      for (const r of all) if (world.people.has(r[1]) && !(r[0] === me && own.has(r.slice(1, 4).join()))) this.all.adds(r[0] === me && globalThis.walkSite?.isCommon ? [(me + 1) % 16, ...r.slice(1)] : r);
      this.wearsAll();
    });
  }

  adds(who, what, thing = '') {
    const row = [this.voyage.page.state.who, who, what, thing, Date.now()];
    this.own.adds(row);
    this.all.adds(row);
    if (isFreedBy(this.regard[who], what, worthOf(world.people.get(who), what, thing))) this.regard = { ...this.regard, [who]: frees(this.regard[who]) };
    this.keepsOwn();
    this.weighs();
    (this.sent ??= []).push(row.slice(1, 4).join());
    this.queue.push(row.slice(0, 4));
  }

  keepsOwn() {
    stored({ rows: this.own.rows, worn: this.own.worn, regard: this.regard });
  }

  weighs() {
    for (const p of world.people.values()) {
      const is = regardOf(this.own.of(p.id), this.own.worn[p.id], this.regard[p.id], p);
      this.stages.set(p.id, is.stage);
      this.moods.set(p.id, moodOf(is));
    }
  }

  stageOf(id) {
    return this.stages.get(id) ?? 'stranger';
  }

  makesUp(id) {
    if (this.stageOf(id) === 'wronged') this.adds(id, 'mended', '');
  }

  saw(what, thing = '', n = 0) {
    this.line?.saw?.([what, thing, n]);
    this.today.sees(what, thing, n);
    this.keepsToday();
    if (what === 'sailed to' && !this.life.been.includes(thing)) this.keepsLife({ been: [...this.life.been, thing] });
    if (what === 'fell in') this.keepsLife({ falls: this.life.falls + 1 });
  }

  keepsLife(more) {
    this.life = { ...this.life, ...more };
    lived(this.life);
  }

  get lived() {
    return lifeOf({ rows: this.own.rows, ...this.life });
  }

  marksMatter(what, thing, n = 0) {
    const was = this.life.matters, now = marks(was, [what, thing, n], this.lived, world, Date.now(), this.friendsNear(40).length);
    if (now === was) return;
    this.keepsLife({ matters: now });
    this.line?.saw?.([what, thing, n]);
    this.log.push(['matter', what, thing]);
  }

  tookUp({ opened, hinted, late, recalled }, typed) {
    for (const [what, thing] of Object.entries({ opened, hinted, late, recalled })) if (thing) this.marksMatter(what, thing, typed ? 1 : 0);
  }

  keepsToday() {
    daysOf({ at: Date.now(), rows: this.today.rows, used: this.today.used });
  }

  knows(who) {
    return this.all.of(who).some((r) => r[2] !== 'saw');
  }

  learns(who, word, what = 'heard') {
    if (!this.all.words().includes(word)) this.adds(who, what, word);
  }

  who(id) {
    return this.hands.find((h) => h.person.id === id) ?? this.souls.get(id) ?? null;
  }

  get hands() {
    return this.keeping?.hands ?? [];
  }

  finds() {
    const { voyage: v } = this, home = v.places['home-village'], who = home?.town?.facts.who;
    this.makes();
    if (!home?.drawn && !this.fetched && v.pose && (portOf(v.key) || [...v.others.values()].some((o) => o.said.place === v.key && o.said.folk?.h.some((r) => r[6])))) {
      this.fetched = true;
      v.brings('home-village');
    }
    if (!home || !who || !home.life) return;
    if (!this.hand) {
      const made = (id, more) => new Hand(v, world.people.get(id), who[world.people.get(id).n], (what, how) => this.happens(id, what, how), more);
      this.hand = made('rar', {});
      this.kas = made('kas', { is: 1, key: KeyKas, seats: AtTheMast, colours: [5, 7] });
      this.keeping = Object.assign(new Keeping(v, [this.hand, this.kas], (i) => this.townOf(this.placeAt(i))), { onSaid: (me, e) => this.hearsSaid(me, e), onAsked: (me, o) => this.isAsked(o) });
    }
    this.keepsPlace();
    if (this.lives === home.life) return;
    this.lives = home.life;
    const lists = [home.life.by.noon, home.life.by.dusk, home.life.all];
    for (const list of lists) for (let i = list.length - 1; i >= 0; i--) if (this.hands.some((h) => h.n === list[i].n)) list.splice(i, 1);
    for (const p of world.people.values()) {
      const one = !p.n || p.crew || p.hands ? null : (home.life.by.noon.find((o) => o.n === p.n && !o.way) ?? home.life.by.dusk.find((o) => o.n === p.n && !o.way)), spot = Spots[p.id];
      if (!one) continue;
      for (const list of lists) {
        for (let i = list.length - 1; i >= 0; i--) if (list[i].n === p.n) list.splice(i, 1);
        list.push(one);
      }
      for (const o of one.round) if (o !== one) Object.assign(o, { round: o.round.filter((x) => x !== one) }), (o.place = o.round.indexOf(o));
      Object.assign(one, { round: [one], place: 0, later: undefined, stands: spot.at.length > 2 ? spot.at : [spot.at[0], home.town.heightAt(...spot.at), spot.at[1]], turn: spot.turn, kind: spot.kind ?? 'stand', p: { n: p.n, ...(spot.does ? { a: spot.does } : one.p.a ? { a: one.p.a } : {}) } });
      this.souled(home, one, p);
    }
  }

  keepsPlace() {
    const at = (v) => {
      try {
        if (v) sessionStorage.setItem('where', JSON.stringify(v));
        return JSON.parse(sessionStorage.getItem('where') ?? 'null');
      } catch {
        return null;
      }
    }, { hand } = this, party = this.line?.party ?? null;
    if (!this.placed) {
      this.placed = true;
      if (this.voyage.keptFolk) return this.placesKept(this.voyage.keptFolk);
      const was = at();
      if (was && was.party === party && Date.now() - was.when < Rejoins && world.sails(was.home) && !hand.mine && !hand.heard) hand.heard = { ...was.state, home_: was.home, key_: this.townOf(was.home), to_: 'home', raft: 0, job: null, term: 0, with: 0 };
      return;
    }
    if (!hand.mine || hand.on || this.clock - (this.keptAt ?? -9) < 2) return;
    this.keptAt = this.clock;
    at({ party, when: Date.now(), home: hand.home, state: hand.state() });
  }

  placesKept(folk) {
    const { voyage: v } = this;
    for (const hand of this.hands) {
      const was = folkBack(folk, (key) => this.indexAt(key), hand.is), state = was?.state;
      if (!was || !world.sails(was.home) || hand.mine || hand.heard) continue;
      const by = state.with === 1 ? v.me : 0, aboard = (state.raft || by) && v.on === 'raft' && v.touched;
      if (state.raft && !aboard) Object.assign(hand, { home: was.home, key: this.townOf(was.home) });
      else hand.heard = { ...state, ...(aboard && !state.raft ? { at: [-0.55, 0.02, 0.35] } : {}), home_: was.home, key_: this.townOf(this.placeAt(state.place)), to_: 'home', raft: aboard ? v.raft : 0, job: null, term: 0, with: by };
    }
  }

  makes() {
    for (const p of world.people.values()) {
      const place = p.town && this.voyage.places[p.town], stood = Made[p.id];
      if (!stood || !place?.life || !place.folk || this.made.get(p.id) === place.life) continue;
      this.made.set(p.id, place.life);
      const build = place.folk.builds.find((b) => b.name === p.look.b), wears = build.wears.map((c) => c);
      wears[2] = wears[3] = p.look.cloth;
      wears[5] = wears[6] = p.look.cloth.map((c) => Math.round(c * 0.8));
      const [x, z] = stood.at, y = stood.high ?? place.town.heightAt(x, z), one = new Villager(place.folk, { n: stood.n, k: 0, at: [x, y, z], t: stood.turn, a: stood.does }, stood.n, { b: p.look.b, w: wears, z: stood.size, old: stood.old });
      Object.assign(one, { round: [one], place: 0, beatOff: 0 });
      one.figure.wears.even = true;
      for (const list of new Set([place.life.by.noon, place.life.by.dusk, place.life.all])) list.push(one);
      this.souled(place, one, p);
    }
  }

  souled(place, one, p) {
    const soul = new Soul(this.voyage, place, one, p);
    this.souls.set(p.id, soul);
    this.wearsAll();
  }

  step(dt) {
    const { voyage: v } = this;
    this.clock += dt;
    if (!v.page.state.walking || !v.here?.drawn?.basis) return;
    this.listens();
    this.finds();
    if (!this.hand) return;
    this.passesOn();
    const player = this.player, eyes = v.here.drawn.basis.eye;
    this.errands.step(dt);
    this.keeping.step(dt);
    this.company();
    if (!(this.weighedAt > this.clock - Weighs)) (this.weighedAt = this.clock), this.weighs();
    for (const h of this.hands) (h.manner = mannersOf(this.moods.get(h.person.id))), h.step(dt);
    for (const [id, s] of this.souls) {
      if (!s.here) continue;
      s.manner = mannersOf(this.moods.get(id));
      const by = this.otherTalker(id);
      s.minds = this.meets?.id === id || this.asking?.id === id || !!by;
      s.thinks = this.asking?.id === id ? this.clock - this.asking.at : 0;
      s.step(dt, by ?? player, by ? [by[0], by[1] + 1.6, by[2]] : eyes);
    }
    this.hold.step(dt);
    this.overhears.step(dt);
    this.watches(dt);
    this.goesThere(dt);
    this.turnsTo(dt);
    this.meeting();
    if (this.unseen && (this.clock > this.unseen.till || this.unseen.own.friend?.figure.inView)) this.unseenSays();
    this.draws();
    if (this.next && !this.asking) {
      const { id, p } = this.next;
      this.next = null;
      this.asks(id, p);
    }
  }

  passesOn() {
    if (!this.queue.length || this.clock < this.tellsAt || this.line?.state !== 'in') return;
    this.tellsAt = this.clock + 0.6;
    this.line.did?.(this.queue.shift());
  }

  company() {
    const { hand } = this, n = this.friendsNear(14).length;
    if (n > (this.wereNear ?? n) && hand.mine && hand.far() < Hears && !this.meets) this.asks(hand.person.id, { why: 'happened', what: hand.on ? 'friend' : 'company' });
    this.wereNear = n;
  }

  waited(what, busy, dt) {
    this.waits_ ??= {};
    this.waits_[what] = busy ? (this.waits_[what] ?? 0) + dt : 0;
    if (!busy || this.waits_[what] < (this.friendsNear(24).length ? 6 : 0)) return false;
    this.waits_[what] = -8;
    return true;
  }

  helps(hand, within = 50) {
    return hand.mine && hand.here && !hand.busy() && hand.far() < within ? hand : null;
  }

  watches(dt) {
    const { voyage: v, hand, kas, seen: s } = this, mast = v.key === 'home-village' ? v.mast : null, line = v.key === 'cap-landing' ? v.ways?.thing : null, fire = v.key === 'cone-landing' ? v.ways?.thing : null, saw = v.key === 'salt-quarter' ? v.ways?.thing : null, theirs = (t) => t.mates.filter((m) => !m.f.said.own);
    if (mast) {
      const drags = !!mast.end || theirs(mast).length === 1, helper = mast.end && theirs(mast).length ? null : (this.helps(kas, 60) ?? this.helps(hand));
      if (this.waited('mast', drags && !mast.mates.some((m) => m.f.said.own) && helper && !this.hands.some((h) => h.job?.does === 'mast'), dt)) this.asks(helper.person.id, { why: 'happened', what: 'has mast' }, true);
      if (s.round !== undefined && mast.round > s.round && mast.cheer > 0 && s.mast) this.mastLies(!!s.end, this.hands.find((h) => h.who === mast.laid.at(-1)?.[1]) ?? null);
      const holds = this.hands.find((h) => h.job?.holds);
      if (holds && !s.holds && mast.end) this.look = { for: 1.6, at: holds };
      s.holds = !!holds;
      Object.assign(s, { end: mast.end, round: mast.round, mast: true, mates: mast.end ? theirs(mast).length : s.mates });
    } else s.mast = false;
    if (line?.hung) {
      const has = line.has || line.hauls || theirs(line).length, own = this.widow?.job?.does;
      if (this.waited('line', has && !(line.hauls && !line.has && (line.forHer > 0 || this.meets?.id === 'widow' || own === 'tends')) && !(theirs(line).length && (line.has || line.hauls)) && !(own && own !== 'late' && !line.has) && this.helps(hand), dt)) this.asks(hand.person.id, { why: 'happened', what: line.hauls ? 'asked line' : 'has lantern' }, true);
      if (s.lits !== undefined && line.round > s.lits && line.cheer > 0 && s.line) this.hung(line.hung.at(-1), !!(s.has_ || s.hauls_));
      Object.assign(s, { lits: line.round, line: true, has_: line.has, hauls_: line.hauls });
      this.tends(line, dt);
    } else s.line = false;
    if (fire?.stones) {
      const pipe = fire.has === 1;
      if (this.waited('fire', pipe && this.helps(hand), dt)) this.asks(hand.person.id, { why: 'happened', what: 'has pipe' }, true);
      if (s.floats !== undefined && fire.round > s.floats && fire.cheer > 0 && s.fire && fire.hung.at(-1)?.[1] === hand.who) this.adds(hand.person.id, 'blew', 'glass');
      Object.assign(s, { floats: fire.round, fire: true });
    } else s.fire = false;
    if (saw?.saws) {
      if (this.waited('saw', saw.end && !theirs(saw).some((m) => m.end) && this.helps(hand), dt)) this.asks(hand.person.id, { why: 'happened', what: 'has saw' }, true);
      if (s.slabs !== undefined && saw.round > s.slabs && saw.cheer > 0 && s.saw && saw.hung.at(-1)?.[1] === hand.who) this.adds(hand.person.id, 'sawed', 'slab');
      Object.assign(s, { slabs: saw.round, saw: true });
    } else s.saw = false;
    if (this.leads && this.clock > this.leads && !this.meets) {
      this.leads = 0;
      if (hand.mine && hand.here && line) this.walks(hand, 'line', true, hand.spot);
    }
    this.seesTheDay();
    this.greetsAhead(dt);
    if (this.asking?.minds) this.ponders(this.asking, this.who(this.asking.id));
    this.mends();
    this.makesUpBy(dt);
    this.warms();
    this.arrives();
    this.comesOver(dt, hand.person.id, hand.mine && hand.here && hand.far() < 50);
    this.sits(dt);
    this.looksAt(dt);
    this.signs(dt);
    this.lands();
    this.byTheRaft();
    this.seaThing();
    if (hand.mine && hand.on && v.on === 'raft') this.aboard(dt);
    if (hand.mine && ((hand.comes && !hand.job && !v.thing?.held && hand.far() < 12) || hand.steers)) this.idles();
    if (hand.keeps_ && this.clock > hand.keeps_) {
      hand.keeps_ = 0;
      v.drift.gives(hand.me);
    }
    for (const [id, want] of this.owes) {
      const one = this.who(id);
      if ((this.meets && this.meets.id !== id) || this.asking || !one || (one.busy() && !one.job?.there && !one.on) || !(one.far(this.player) < 9)) continue;
      this.owes.delete(id);
      this.asks(id, { why: 'happened', what: 'granted', which: want }, true);
    }
  }

  seesTheDay() {
    const { voyage: v, seen: s } = this, { on } = v, bare = !!v.morning?.mastless, many = on === 'raft' && v.dockFar > 60 ? v.mates().filter((f) => !f.said.own).length + 1 : 0, blown = v.key === 'cone-landing' ? v.ways?.thing : null, sawn = v.key === 'salt-quarter' ? v.ways?.thing : null;
    if (on === 'sea' && s.on_ === 'raft') this.saw('fell in');
    if (bare && s.bare_ === false && on === 'raft') this.saw('lost mast');
    if (many > 2 && many > (this.today.rows.find((r) => r[0] === 'sailed many')?.[2] ?? 0)) this.saw('sailed many', '', many);
    for (const [what, thing] of [['blew', blown?.stones && blown], ['sawed', sawn?.saws && sawn]]) {
      const own = thing ? thing.hung.filter(([who]) => who === v.page.state.who).length : undefined;
      if (own > s[what] && thing.cheer > 0) this.saw(what);
      s[what] = own;
    }
    Object.assign(s, { on_: on, bare_: bare });
  }

  get widow() {
    return this.souls.get('widow') ?? null;
  }

  tends(line, dt) {
    const { widow: w, voyage: v } = this, [post, hook] = TheOne, wants = world.wants('widow', this.all.granted('widow'), this.day, 'caps'), did = this.all.granted('widow');
    Object.assign(line, { tended: did.includes('post'), pale: did.includes('own') });
    if (!w?.here) return;
    const at = w.at, near = ([x, z], far) => Math.hypot(at[0] - x, at[2] - z) < far, high = (x, z) => v.here.town.heightAt(x, z), dark = did.includes('post') && !did.includes('own');
    line.keeper = { figure: w.v.figure, hauls: w.job?.does === 'hauls' && w.job.there, tends: w.job?.does === 'tends' && w.job.there, dark: dark && !(w.job?.does === 'tends' && w.job.own) ? [Widow.dark[0], high(...Widow.dark) + 0.78, Widow.dark[1]] : null };
    if (line.keeper.dark && w.job?.does === 'tends') line.keeper.dark = null;
    const holding = line.hauls && !line.has, held = wants?.kind === 'held' && holding && !this.heldOnce;
    if (!holding) this.heldOnce = false;
    if (held && !w.job) {
      w.goes(hook, 'standing easy', Holds, () => {}, { does: 'tends', quick: 1.05, faces: [Hook[0], 0, Hook[1]] });
      line.glance = 30;
    }
    if (w.job?.does === 'tends' && w.job.there) {
      if (line.down < 0.45) w.job.gone = 0;
      else if (holding && w.job.gone > Holds - 0.3 && !w.job.done) {
        w.job.done = true;
        const [is] = world.left('widow', did).filter((x) => x.kind === 'held');
        this.heldOnce = true;
        if (is) this.grants((x) => x === is, 'widow');
        line.forHer = 0;
        if (line.hauls) line.lets();
      }
      if (!holding && !line.hauler) w.job.for = 0;
    }
    if (this.glances && this.clock > this.glances) (this.glances = 0), Object.assign(line, { glance: 3, up: true });
    if (line.glance <= 0) line.up = false;
    this.alone_ = line.has && !line.hauler && !this.helps(this.hand) && this.hand.job?.does !== 'line' ? (this.alone_ ?? 0) + dt : 0;
    if (this.alone_ > 4 && !w.job && !this.meets) {
      this.alone_ = 0;
      w.goes(post, 'hauling', 26, () => {}, { does: 'hauls', quick: 1.2, faces: [Posts[0][0], 0, Posts[0][1]] });
      this.says(w, world.people.get('widow').lines.hauls);
    }
    if (w.job?.does === 'hauls' && w.job.there && !w.job.sign && !line.has) w.job.for = Math.min(w.job.for, w.job.gone + 0.4);
    const player = this.player;
    line.beckons = !v.on && !did.includes('post') && !this.meets && this.tried && flatFar(player, post) < 17 && !line.has;
    if (v.on || this.meets || w.job || flatFar(player, at) > 24 || this.clock < (this.triesAt ?? 0) || did.includes('post') || line.busy) return;
    this.triesAt = this.clock + 26;
    this.tried = true;
    w.goes(post, 'hauling', 2.4, () => {}, { does: 'hauls', sign: true, quick: 0.9, faces: [Posts[0][0], 0, Posts[0][1]], next: () => w.goes(hook, 'standing easy', 1.6, () => {}, { does: 'late', quick: 1.25, faces: [Hook[0], 0, Hook[1]] }) });
  }

  get keepsTheView() {
    const { voyage: v } = this;
    return !!v.page.state.look || v.ownWay || v.gaze?.with?.far < TalksWithin;
  }

  looksAt(dt) {
    const { voyage: v } = this;
    if (this.keepsTheView) this.turns_ = null;
    if (this.turns_ && (this.turns_.for -= dt) > 0 && !v.page.state.look) v.page.state.yaw += around(this.turns_.yaw - v.page.state.yaw) * (1 - Math.exp(-dt * 3));
    if (!v.on && this.place === 'caps' && v.ways?.thing?.hung) {
      const to = Math.atan2(Hook[0] - this.player[0], Hook[1] - this.player[2]);
      this.sawFor = flatFar([Hook[0], Hook[1]], this.player) < 15 && Math.abs(around(to - v.page.state.yaw)) < 0.7 ? (this.sawFor ?? 0) + dt : 0;
      if (this.sawFor > 1.5) this.learns('zer', 'burns', 'saw');
    }
    for (const p of world.people.values()) {
      const want = world.left(p.id, this.all.granted(p.id)).find((w) => w.kind === 'looks'), one = want && this.who(p.id);
      if (!one || v.on || !this.hinted?.has(`${p.id} ${want.id}`) || !(one.far(this.player) < 9)) continue;
      const to = this.bearing(want.shows.split(' ')[1], this.player);
      this.looked = to !== null && Math.abs(around(to - v.page.state.yaw)) < 0.3 ? (this.looked ?? 0) + dt : 0;
      if (this.looked > Looks) this.grants((w) => w === want, p.id);
    }
  }

  signs(dt) {
    if (this.meets || this.asking || this.voyage.thing?.held) return void (this.nearFor = 0);
    const near = this.nearest(9, true), want = near && world.wants(near.id, this.all.granted(near.id), this.day, this.place), one = near?.one;
    this.nearFor = near && near.id === this.nearTo ? (this.nearFor ?? 0) + dt : 0;
    this.nearTo = near?.id;
    this.signedAt ??= new Map();
    if (this.nearFor < 3.5 || !want || one.busy() || one.taken || one.comes || this.isComingTo() || this.clock - (this.signedAt.get(near.id) ?? -99) < Signs || !one.friend?.figure.inView) return;
    this.signedAt.set(near.id, this.clock);
    const [deed, thing] = want.shows.split(' ');
    if (one.on || (one === this.hand && want.kind === 'sailed')) return;
    this.does(near.id, one, { deed, with: thing, say: '', offers: [] }, { why: 'sign', want, spoken: false });
  }

  lands() {
    if (!this.soon?.length || this.meets || this.asking || this.lines.length) return;
    this.soon = this.soon.filter((l) => this.clock < l.till);
    const now = this.soon.find((l) => {
      const one = this.clock > l.from && !this.voyage.on === !l.afloat && !this.owes.has(l.id) && this.who(l.id);
      return one && one.far(this.player) < l.within && one.friend?.figure.inView;
    });
    if (!now) return;
    this.soon = this.soon.filter((l) => l !== now);
    if (!now.afloat && !(this.sends?.till > this.clock)) this.sends = { id: now.id, till: this.clock + 25 };
    this.log.push(['lands', now.id, now.what]);
    this.asks(now.id, { why: 'happened', what: now.what });
  }

  byTheRaft() {
    const { voyage: v, hand } = this, want = world.wants('rar', this.all.granted('rar'), this.day, 'home');
    if (this.clock < (this.raftAt ?? 0) || v.on || this.place !== 'home' || !hand.mine || !hand.here || hand.with || hand.job || this.meets || !want || want.kind === 'company' || !v.pose || !this.knows('rar') || this.stageOf('rar') === 'wronged' || flatFar(v.pose.at, this.player) > 9) return;
    this.raftAt = this.clock + 60;
    this.walks(hand, 'raft', true, hand.spot);
  }

  mends() {
    const { voyage: v } = this, m = v.morning;
    if (this.mended || !m?.mastless || v.on || v.key !== 'home-village' || !v.pose || !v.page.body().stands || !(v.mast?.laid.length || this.own.rows.some((r) => r[2] === 'met'))) return;
    const at = this.player, far = flatFar(v.pose.at, at), off = Math.abs(around(Math.atan2(v.pose.at[0] - at[0], v.pose.at[2] - at[2]) - v.page.state.yaw));
    if (far < MendsFrom || (far < 30 && off < 1)) return;
    this.mended = true;
    v.worker.postMessage({ mends: true });
  }

  wantNow(id) {
    return world.wants(id, this.all.granted(id), this.day, this.place);
  }

  letGo(id) {
    this.overhears.did.add(`let ${id}`);
    this.asks(id, { why: 'happened', what: 'let go' }, true);
  }

  stands() {
    const { voyage: v } = this;
    this.goesTo = null;
    if (v.on) return;
    if (v.thing?.walking) v.thing.walking = 0;
    v.walksOn(false);
    v.page.state.stick = null;
  }

  before() {
    if (this.voyage.ownWay && this.hand.far() < 5) return this.player;
    const [x, y, z] = this.player, { yaw } = this.voyage.page.state;
    return [x + Math.sin(yaw) * 2.6, y, z + Math.cos(yaw) * 2.6];
  }

  comesOver(dt, rar, near) {
    const { voyage: v, hand } = this, m = v.morning;
    const awaited = !!this.comerTo(rar);
    if (hand.job?.comes && (awaited || (this.isComingTo(null, Seen) && !this.isComingTo(rar)))) hand.lets(), Object.assign(this, { cameOver: false, ashoreFor: 0 });
    if (this.cameOver || this.own.rows.some((r) => r[2] === 'met') || !near || v.on || this.place !== 'home') return;
    this.ashoreFor = this.meets || this.asking || v.ownWay || awaited || this.isComingTo(null, Seen) || v.thing?.held || (m && !m.done && (m.greets >= 0 || (m.met && m.met.t < 13))) || !v.page.body().stands ? Math.min(this.ashoreFor ?? 0, ComesAfter - 4) : (this.ashoreFor ?? 0) + dt;
    if (this.ashoreFor < ComesAfter) return;
    this.cameOver = true;
    hand.does('walk', { comes: true, near: 1, stays: 25, to: () => this.before(), then: () => this.asks(rar, { why: 'happened', what: 'comes' }) });
  }

  mastLies(mine, hand) {
    const { kas } = this;
    if (mine) {
      if (hand) this.saw('mast with', hand.person.id);
      else this.saw(this.seen.mates ? 'mast by two' : 'mast alone');
      if (hand) this.adds(hand.person.id, 'carried', 'mast');
      this.grants((w) => w.kind === 'raised');
      for (const id of ['loth', 'kas']) this.makesUp(id);
    }
    if (kas.mine && kas.here) kas.does('walk', { at: [Crutch[0] + 1.3, Crutch[1] - 1.1], near: 0.7, faces: Crutch, stays: 22, then: () => kas.far() < Hears && !this.owes.has('kas') && this.asks('kas', { why: 'happened', what: 'mast lies' }) });
    if (mine && hand) this.look = { for: 1.8, at: hand, from: this.clock + 2.5 };
    if (mine) this.awaits('zer', 'mast lies', 40);
  }

  hung([one, two] = [], mine = false) {
    const { hand } = this, his = one === hand.who || two === hand.who;
    if (!mine) return;
    this.saw('hung');
    this.learns('zer', 'second', 'saw');
    if (his) {
      this.adds(hand.person.id, 'hung', 'lantern');
      this.grants((w) => w.kind === 'hung', hand.person.id);
    }
    this.awaits('widow', 'hung', 60);
    if (this.widow?.here && this.widow.far(this.player) < 9.5) this.look = { for: 2, at: this.widow, from: this.clock + 4.5 };
  }

  awaits(id, what, seconds, more = {}) {
    (this.soon ??= []).push({ id, what, till: this.clock + seconds, from: this.clock + 1, within: 9.5, ...more });
  }

  grants(fits, only = null) {
    for (const p of world.people.values()) {
      if (only && p.id !== only) continue;
      const want = world.left(p.id, this.all.granted(p.id)).find((w) => fits(w, p));
      if (!want || !(this.knows(p.id) || want.kind === 'raised')) continue;
      this.adds(p.id, 'granted', want.id);
      this.owes.set(p.id, want.id);
    }
    this.wearsAll();
  }

  wearsAll() {
    for (const p of world.people.values()) {
      const by = this.all.of(p.id).filter((r) => r[2] === 'granted').at(-1)?.[0], one = this.who(p.id);
      if (by === undefined || !one || one.wearsOf === by || (one instanceof Hand && !one.mine)) continue;
      one.wearsOf = by;
      one.wearsYours(by);
    }
  }

  makesUpBy(dt) {
    const { voyage: v } = this, line = v.key === 'cap-landing' ? v.ways?.thing : null, near = (id, far) => !v.on && !this.meets && (this.who(id)?.far(this.player) ?? Infinity) < far, holds = { widow: !!line?.hauls && !line.has && near('widow', 14), pilot: near('pilot', 3.4), zer: !!this.camehome && near('zer', 5) };
    for (const [id, does] of Object.entries(holds)) {
      const was = this.stood.get(id) ?? 0;
      this.stood.set(id, does ? was + dt : 0);
      if (does && was < MendsAfter && was + dt >= MendsAfter) this.makesUp(id);
    }
  }

  warms() {
    for (const h of this.hands) {
      const far = h.far(), { notices, comes } = h.manner ?? {};
      if (!comes || !h.mine || !h.here || far > notices + 3) h.hasCome = false;
      if (!comes || h.hasCome || !h.mine || !h.here || h.comes || h.taken || h.job || this.meets || this.voyage.on || far > notices || far < comes + 1) continue;
      h.hasCome = true;
      this.log.push(['comes to meet', h.person.id]);
      h.does('walk', { near: comes, stays: 9, to: () => this.before() });
    }
  }

  get day() {
    return Math.floor(Date.now() / Day);
  }

  arrives() {
    const { voyage: v, hand, seen: s } = this, at = v.on ? null : this.place, id = hand.person.id;
    if (v.on) this.atSea = true;
    if (!at) return;
    if (s.place && s.place !== at) s.came = at;
    if (this.atSea && s.place && s.place !== at) {
      this.camehome = at === 'home' && this.hour !== 'night';
      if (this.camehome && hand.comes) this.makesUp(id);
      this.saw('sailed to', at);
      if (this.hour === 'night') this.saw('in the dark', at);
    }
    if (this.atSea && (s.place !== at || this.wasOut)) {
      const meets = { caps: 'widow', home: 'zer', mountain: 'blower' }[at];
      if (meets) this.awaits(meets, 'lands', 70);
      if (at === 'caps') this.awaits('pilot', 'lands', 40);
      if (meets !== 'zer' && meets) this.sends = { id: meets, till: this.clock + 120 };
    }
    this.atSea = this.wasOut = false;
    s.place = at;
    if (s.came !== at || hand.on || hand.home !== at || !hand.here || !hand.mine) return;
    s.came = null;
    if (this.goal === at) this.goal = null;
    if (!hand.comes) return;
    const from = this.all.of(id).filter((r) => r[2] === 'sailed').at(-1)?.[3];
    this.adds(id, 'sailed', at);
    if (at === 'caps' && world.wants(id, this.all.granted(id), this.day, at)?.kind === 'hung') this.leads = this.clock + 6;
    this.grants((w) => w.kind === 'taken' && w.place === at, id);
    if (at === 'home' && from === 'caps') this.grants((w) => w.kind === 'back');
  }

  get isSeated() {
    const { on, page } = this.voyage;
    return !on && (!!page.state.sat || Rest$.Seated(page.body().own.pose));
  }

  sits(dt) {
    const down = this.isSeated, one = down && this.nearest(3.8, true);
    this.sat = one && one.id === this.satBy ? this.sat + dt : 0;
    this.satBy = one?.id;
    if (this.visits && !down && this.clock > this.visits + SitsWithin) this.visits = 0;
    if (!one || this.sat < SitsFor || this.satFor.has(one.id)) return;
    this.satFor.add(one.id);
    if (!this.knows(one.id)) this.adds(one.id, 'met', '');
    this.adds(one.id, 'sat', '');
    this.grants((w) => w.kind === 'company', one.id);
  }

  seaThing() {
    const { voyage: v, seen: s } = this, o = v.drift.of(v.me), k = o?.is === 2 ? o.k : null;
    if (k !== null && s.k !== k && this.hand.on && v.on === 'raft') this.hand.mine && this.asks(this.hand.person.id, { why: 'happened', what: 'has sea thing', thing: nameOf(k) });
    s.k = k;
  }

  aboard(dt) {
    const { voyage: v, hand } = this, id = hand.person.id;
    if (v.dockFar > 60 && !v.tied) this.wasOut = true, this.grants((w) => w.kind === 'sailed', id);
    this.bare = !v.tied && !v.works && !v.morning?.rows && (v.bare || v.sailDown) && !hand.rows && !hand.job && v.dockFar > 12 ? (this.bare ?? 0) + dt : 0;
    for (const { key, town } of world.places.values()) {
      const to = portOf(town)?.head, far = to && Math.hypot(v.row[0] - to[0], v.row[2] - to[1]);
      if (!to) continue;
      if (far > 420) this.farOff.add(key);
      else if (far < 230 && this.farOff.has(key) && this.seen.place !== key && !this.asking) {
        this.farOff.delete(key);
        this.asks(id, { why: 'happened', what: 'nears', thing: key });
      }
    }
    this.nearsLand();
    if (this.bare > 5) {
      this.bare = -20;
      this.asks(id, { why: 'happened', what: 'no sail' });
    }
  }

  nearsLand() {
    const { voyage: v, hand } = this;
    for (const { key, town } of world.places.values()) {
      const head = town && world.sails(key) && key !== 'cay' ? v.headOf(town) : null, far = head && Math.hypot(v.row[0] - head[0], v.row[2] - head[1]);
      if (!head) continue;
      if (far > 120) (this.outside ??= new Set()).add(key);
      else if (far < LandsWithin && this.outside?.delete(key) && !hand.hasHer && !v.sailDown && !v.bare && v.here && this.place === key) {
        v.hauls(true);
        hand.does('row', { to: key });
        this.says(hand, hand.person.lines.sailDown);
      }
    }
  }

  idles() {
    if (this.meets || this.asking || this.clock - this.idleAt < Every) return;
    this.idleAt = this.clock;
    this.asks(this.hand.person.id, { why: 'idle' });
  }

  happens(id, what, more = {}) {
    const { voyage: v } = this, hand = this.who(id);
    if (what === 'left') return this.adds(id, 'left', hand.home);
    if (what === 'pulled') {
      if (this.clock < (this.pulledAt ?? -99) + 25) return;
      this.pulledAt = this.clock;
      this.adds(id, 'pulled', 'sea');
    }
    if (what === 'given') return this.given(id, nameOf(more.k));
    if (what === 'there') return;
    if (what === 'aboard') {
      this.idleAt = this.clock;
      if (this.place === 'home' && this.knows('niloth')) this.awaits('niloth', 'goes', 40, { afloat: true, within: 14 });
    }
    this.asks(id, { why: 'happened', what }, what === 'pulled');
    v.told_ = -9;
  }

  get people() {
    return [...this.hands, ...[...this.souls.values()].filter((o) => o.here)];
  }

  get standing() {
    return this.people.filter((o) => !o.comes && !(o instanceof Hand && o.job));
  }

  nearest(within = Near, any = false) {
    const { voyage: v } = this, at = this.player, { yaw } = v.page.state, all = [];
    for (const one of this.people) {
      const spot = one.at ?? one.spot, far = one.far(at);
      if (!spot || !(far < within) || Math.abs(spot[1] - at[1]) > 1.2 || !one.friend?.figure || (one instanceof Hand && !one.friend.at)) continue;
      const off = Math.abs(around(Math.atan2(spot[0] - at[0], spot[2] - at[2]) - yaw));
      if (any || off < (far < 1.2 ? 1.3 : 0.85)) all.push({ one, id: one.person.id, far: far + (any ? 0 : off * 2.5 + (one.comes ? Beside_ : 0)) });
    }
    return all.sort((a, b) => a.far - b.far)[0] ?? null;
  }

  get held() {
    const { voyage: v } = this, o = v.drift.of(v.me);
    return o?.is === 2 && v.on !== 'sea' ? nameOf(o.k) : null;
  }

  open() {
    const { voyage: v } = this, m = v.morning;
    if (this.meets || this.hold.has || this.asking?.spoken || v.on === 'sea' || v.climb || v.works || v.pulls || v.thing?.held || v.thing?.hauls || v.page.state.wakes || (m && !v.on && (m.greets >= 0 || (m.met && !m.done && m.met.t < 7)))) return null;
    const near = this.preferred() ?? (v.on || this.goesTo ? null : (this.farther() ?? this.pointedOut()));
    if (near && !v.on && (v.page.body().swims || this.player[1] < -0.8 || (!near.out && this.walled(near.one)))) return null;
    return near && !this.owes.has(near.id) ? near : null;
  }

  aside(one) {
    const spot = one.at ?? one.spot, at = this.player;
    return Math.abs(around(Math.atan2(spot[0] - at[0], spot[2] - at[2]) - this.voyage.page.state.yaw));
  }

  preferred() {
    const close = this.nearest();
    if (!close?.one.comes || this.voyage.on || this.aside(close.one) < 0.25) return close;
    const other = this.farther();
    return other && this.aside(other.one) < 0.3 ? other : close;
  }

  farther() {
    const at = this.player, { yaw } = this.voyage.page.state, all = [];
    for (const one of this.people) {
      const spot = one.at ?? one.spot, far = one.far(at), hand = one instanceof Hand;
      if (!spot || !(far < Seen) || (hand && (!one.friend?.at || one.comes || one.job)) || !one.friend?.figure.inView) continue;
      const off = Math.abs(around(Math.atan2(spot[0] - at[0], spot[2] - at[2]) - yaw));
      if (off < 0.5 && !this.walled(one)) all.push({ one, id: one.person.id, away: true, far: far + off * 6 });
    }
    return all.sort((a, b) => a.far - b.far)[0] ?? null;
  }

  pointedOut() {
    const { sends: sent } = this, one = sent && this.clock < sent.till && this.who(sent.id), spot = one && (one.at ?? one.spot);
    const away = one ? (one.away?.(this.player) ?? one.far(this.player)) : Infinity, fresh = !(away < 12) ? this.people.filter((o) => o !== one && !this.knows(o.person.id) && o.far(this.player) < 8 && o.friend?.figure && !(o instanceof Hand && !o.friend.at)).sort((a, b) => a.far(this.player) - b.far(this.player))[0] : null;
    if (fresh) return { one: fresh, id: fresh.person.id, away: true, out: true, far: fresh.far(this.player) };
    if (!spot || !one.friend?.figure || !(away < 200)) return null;
    return { one, id: sent.id, away: true, out: true, far: flatFar(spot, this.player) };
  }

  edge(one) {
    const spot = one.at ?? one.spot, { yaw } = this.voyage.page.state, off = around(Math.atan2(spot[0] - this.player[0], spot[2] - this.player[2]) - yaw);
    return Math.abs(off) < 0.35 ? null : [off > 0 ? innerWidth - 34 : 34, innerHeight * 0.4];
  }

  goesThere(dt) {
    const { goesTo: g, voyage: v } = this;
    if (!g) return;
    const one = this.who(g.id), at = this.player;
    if (!g.path && one && !v.on) {
      const via = g.through ? null : (this.route(one.at ?? one.spot)[0] ?? null);
      g.through ||= !!g.via && !via;
      g.via = via;
    }
    if (g.path?.length > 1 && (flatFar(g.path[0], at) < 1.2 || flatFar(at, g.path[1]) < flatFar(...g.path))) g.path.shift();
    const spot = g.path ? (g.path[0] ?? at) : (g.via ?? (one && (one.at ?? one.spot))), far = spot ? flatFar(spot, at) : 99, near = g.path ? 1 : g.via ? -1 : Reaches;
    g.for -= v.paced(dt);
    if ((far < near && !(g.path?.length > 1)) || g.for < 0 || v.ownWay || v.on || (!g.path && far > Seen * 1.5 && this.sends?.id !== g.id)) {
      v.walksOn(false);
      this.goesTo = null;
      if (g.then) far < near && g.then();
      else if (far < Near) this.begins(g.id);
      return;
    }
    v.walksTo([spot[0], spot.at(-1)], dt);
  }

  turnsTo(dt) {
    const { look: l, voyage: v } = this, of = l && (l.at ?? this.hand), spot = of && (of.spot ?? of.at);
    if (l && this.clock < (l.from ?? 0)) return;
    if (!l || (l.for -= dt) < 0 || this.keepsTheView || !spot) return void (this.look = null);
    v.facesBy(spot[0], spot[2], 4);
    v.page.state.pitch += (-0.12 - v.page.state.pitch) * (1 - Math.exp(-dt * 3));
  }

  walled(one) {
    if (this.clock - (one.wallAt ?? -9) > 0.25) {
      const head = this.head(one), { eye } = this.voyage.here.drawn.basis;
      Object.assign(one, { wallAt: this.clock, wall: !head || !!this.voyage.here.solid.between(eye, [head[0], head[1] - 0.05, head[2]]) });
    }
    return one.wall;
  }

  head(one) {
    return one.friend?.figure.head ?? null;
  }

  underWords(at, [, y]) {
    return [at[0], Math.max(at[1], y + (y < innerHeight * WordsUnder ? WordsHigh : WordsLow))];
  }

  holds_(at) {
    const { ring } = this.voyage.morning ?? {}, s = this.meets ? null : this.hold.sign(), p = s && this.voyage.shownAt(s.at), seen = p && p[0] < 1e8 && p[0] > 20 && p[0] < innerWidth - 20 && p[1] > 60 && p[1] < innerHeight - 40;
    this.holdAt = seen ? { thing: s.thing, x: p[0], y: at && Math.hypot(at[0] - p[0], at[1] - p[1]) < 74 ? at[1] + 78 : p[1] } : null;
    if (this.place === 'mountain') return;
    if (this.holdAt) ring?.offers([this.holdAt.x, this.holdAt.y], 'hand');
    else if (this.heldSign) ring?.offers(null);
    this.heldSign = !!this.holdAt;
  }

  draws() {
    const { voyage: v } = this, near = this.open(), head = near && this.head(near.one);
    let at = head && v.shownAt([head[0], head[1] + (near.one.wordsTill > this.clock ? -0.55 : HeadHigh), head[2]]);
    if (at && near.one.wordsTill > this.clock) at = this.underWords(at, v.shownAt(head));
    if (near?.out) at = this.edge(near.one) ?? at;
    if (at && at[0] < 1e8) {
      at = kept(at, 220);
      const ring = document.getElementById('ring'), other = ring?.classList.contains('on') && /translate\(([-\d.]+)px, ([-\d.]+)px/.exec(ring.style.transform);
      if (other && Math.hypot(other[1] - at[0], other[2] - at[1]) < 74) at = [at[0] + (at[0] > innerWidth / 2 ? -78 : 78), at[1]];
    } else at = null;
    this.holds_(at);
    this.markFor = at && { id: near.id, at, away: near.away };
    this.beside.marks(at, this.held ? 'gives' : 'meets', near?.away);
    const l = this.lines[0];
    if (l && this.clock > l.till) this.lines.shift();
    const isPlain = l && (l.plain || l.by !== window.townTalk?.now), h = isPlain && this.head(l.one), spot = h && v.shownAt([h[0], h[1] + 0.35, h[2]]);
    this.beside.says(spot && spot[0] < 1e8 ? spot : null, isPlain ? l.text : null);
  }

  ponders(asking, own) {
    const { said = 0, at, id } = asking, next = Ponders[said], list = own.person.lines.waits;
    if (next === undefined || asking.told || this.clock - at < next || this.meets?.id !== id) return;
    asking.said = said + 1;
    this.pondered = (this.pondered ?? -1) + 1;
    const text = list[this.pondered % list.length], v = own.friend, talk = window.townTalk?.now;
    if (own instanceof Hand && own.mine) this.gestures(own, 1);
    this.log.push(['waits', id, text]);
    if (talk && v?.figure.head) talk.freely(v, text, 0.05, own.person.name, true, 2.5);
    this.lines = [{ one: own, text, till: this.clock + 2.5, plain: !talk, by: talk }];
  }

  gestures(own, n) {
    const how = own.sits || own.on ? 'on a seat' : 'standing', name = own.person.thinks[n];
    own.acts([`${name}, ${how}`, `${name}, standing`, `chin in hand, ${how}`].find((g) => Gestures.includes(g)));
  }

  pressed(t) {
    const one = this.meets && this.who(this.meets.id);
    if (one?.friend && window.townTalk?.now?.whole(one.friend)) return true;
    const h = this.holdAt;
    if (h && !this.meets && Math.hypot(t.x - h.x, t.y - h.y) < 46) return this.goesHold(h.thing), true;
    const m = this.markFor;
    if (!m) return false;
    const at = document.pointerLockElement ? [innerWidth / 2, innerHeight / 2] : [t.x, t.y];
    if (Math.hypot(at[0] - m.at[0], at[1] - m.at[1]) > (document.pointerLockElement ? 170 : 40)) return false;
    if (m.away) this.goesTo = { id: m.id, for: Walks };
    else if (this.held) this.given(m.id, this.held);
    else this.begins(m.id);
    return true;
  }

  route(to) {
    const at = this.player, foot = Ways[this.place]?.[0], out = { home: (x) => x > 1323.6, caps: (_, z) => z < 131, mountain: (_, z) => z < 301 }[this.place];
    if (!foot || !out || out(at[0], at[2]) === out(to[0], to.at(-1))) return [];
    const on = this.place === 'mountain' && !out(at[0], at[2]) ? [450, 304.5] : foot;
    return flatFar(on, at) < 1.6 ? [] : [[...on]];
  }

  goesHold(thing) {
    const { one } = Works[thing];
    this.stands();
    if (flatFar(one, this.player) < 1.1) return this.hold.takes(thing);
    this.goesTo = { path: [...this.route(one), [...one]], for: Walks, then: () => this.hold.takes(thing) };
  }

  tappedOn(x, y) {
    const { voyage: v } = this;
    if (this.meets || v.on === 'sea') return false;
    for (const near of [this.nearest(), v.on ? null : this.farther()]) {
      const f = near?.one.friend.figure, [a, b] = f?.head ? [v.shownAt([f.head[0], f.head[1] + 0.25, f.head[2]]), v.shownAt(f.at)] : [];
      if (!a || !(b[1] - a[1] > 8) || Math.abs(x - a[0]) > Math.max(26, (b[1] - a[1]) * 0.24) || y < a[1] - 14 || y > b[1] + 12) continue;
      near.away ? (this.goesTo = { id: near.id, for: Walks }) : this.begins(near.id);
      return true;
    }
    return false;
  }

  waved(v) {
    if (!v.mind || !this.souls.has(v.mind)) return false;
    if (this.open()) this.begins(v.mind);
    return true;
  }

  begins(id) {
    this.line?.saw?.(['talks', id, 1]);
    const fresh = !this.knows(id);
    if (this.sends?.id === id) this.sends = null;
    this.stands();
    if (this.errands.hasTaleOf(id)) return this.errands.tells();
    if (!this.asked.has(id)) this.asked.set(id, []);
    this.meets = { id, talk: [], topics: this.asked.get(id), at: this.clock, still: this.clock };
    const one = this.who(id);
    if (one?.mine !== false && one?.job && (!(one instanceof Hand) || one.job.does === 'walk')) one.job = null;
    if (fresh) this.adds(id, 'met', '');
    const first = !this.greeted.has(id);
    this.greeted.add(id);
    this.asks(id, { why: 'spoken', fresh, first }, true);
  }

  given(id, thing) {
    const m = (this.meets?.id === id ? this.meets : (this.meets = { id, talk: [], topics: [], at: this.clock, still: this.clock }));
    if (!this.knows(id)) this.adds(id, 'met', '');
    m.talk.push([0, `(holds out ${world.called(thing)})`]);
    this.asks(id, { why: 'given', held: thing }, true);
  }

  meeting() {
    const m = this.meets;
    if (!m) return;
    const one = this.who(m.id), far = one.far(this.player);
    if (this.beside.writing || this.asking?.id === m.id) m.still = this.clock;
    const spot = one.at ?? one.spot, { state } = this.voyage.page;
    if (spot && this.clock - m.at < 1.4 && !this.voyage.ownWay && !state.look) this.regards(one, spot);
    if (!(far < Leaves) || this.voyage.on === 'sea' || this.voyage.works || this.clock - m.still > Rests) {
      if (this.beside.writing && far < Hears && this.voyage.on !== 'sea') return;
      if (!(far < Leaves) && !this.voyage.on && (one.speaksFor > 0 || this.asking?.id === m.id)) this.marksMatter('off', m.id);
      else if (far < Leaves && !this.voyage.on && !this.voyage.works && !document.hidden && m.talk.at(-1)?.[0] === 1) this.marksMatter('silent', m.id);
      this.ends();
    }
  }

  regards(one, spot) {
    const { voyage: v } = this, { state } = v.page, head = this.head(one), eye = v.here.drawn.basis.eye;
    v.facesBy(spot[0], spot[2], 4);
    if (!head) return;
    const to = Math.atan2(head[1] - eye[1], Math.max(0.8, Math.hypot(head[0] - eye[0], head[2] - eye[2]))) - (v.page.tall() ? 0.2 : 0.1);
    state.pitch += (Math.max(-0.5, Math.min(0.3, to)) - state.pitch) * (1 - Math.exp(-v.real * 4));
  }

  ends() {
    if (this.meets) {
      this.voyage.told_ = -9;
      const v = this.who(this.meets.id)?.friend;
      if (v && !(this.clock - this.saidAt < 3)) window.townTalk?.now?.words.ends(v), (this.lines = []);
    }
    if (this.meets) this.line?.talkIsOver?.();
    this.meets = this.ahead = null;
    this.beside.shows(null);
  }

  chooses(o) {
    const m = this.meets;
    if (!m) return this.beside.shows(null);
    m.still = this.clock;
    this.log.push(['player', o.do, o.with, o.say]);
    m.talk.push([0, o.say]);
    if (o.do === 'leave') return this.ends();
    if (o.do === 'say' || o.do === 'open') {
      const topics = [...m.topics];
      if (o.with && o.do === 'say') m.topics.push(o.with);
      return this.asks(m.id, { why: 'said', chose: { do: o.do, with: o.with, say: o.say }, topics }, true);
    }
    this.playerDoes(m.id, o);
  }

  typed(text) {
    const m = this.meets, same = (a) => a.toLowerCase().replace(/[^\p{L}\p{N}]+/gu, ''), button = this.beside.offers?.find((o) => ['say', 'open'].includes(o.do) && same(o.say) && same(o.say) === same(text));
    if (!m) return;
    if (button) return this.beside.redraws(), this.beside.waits(true), this.chooses(button);
    m.still = this.clock;
    m.talk.push([0, text]);
    this.log.push(['player', 'words', '', text]);
    const word = broughtIn(text, m.id, { words: world.words, knows: this.all.words(), told: this.all.told(m.id), granted: this.all.granted(m.id) });
    this.beside.redraws();
    this.beside.waits(true);
    if (word) return this.playerDoes(m.id, { do: 'tell', with: word });
    const order = this.orderIn(m.id, text);
    if (order) return void this.orders(m.id, order, { words: text });
    this.asks(m.id, { why: 'words', words: text }, true);
  }

  playerDoes(id, { do: does, with: thing, say: label = '' }) {
    const { voyage: v } = this, asked = (what, more = {}) => this.asks(id, { why: 'happened', what, ...more }, true);
    if (does === 'give' && this.held) return this.given(id, this.held);
    if (does === 'tell') {
      this.adds(id, 'told', thing);
      this.grants((w) => w.id === world.words.get(thing).grants, id);
      this.owes.delete(id);
      return asked('told', { thing });
    }
    if (does === 'look') {
      this.turns_ = { yaw: this.bearing(thing, this.player), for: 4 };
      return asked('looks', { thing });
    }
    if (does === 'send') return void this.orders(id, { goal: goalOf(thing) }, { label });
    if (does === 'call') return this.errands.callsBack(), asked('called back');
    if (does === 'come') return v.page.state.waves++, asked('asked come');
    if (does === 'stay') return asked('asked stay');
    if (does === 'row') return asked(thing === 'back' ? 'asked back' : 'asked steer');
    if (does === 'haul' && thing === 'mast') {
      if (v.mast) v.mast.walking = 45;
      return asked('asked mast');
    }
    if (does === 'haul' && Works[thing]) {
      this.goesHold(thing);
      return asked('asked hold');
    }
    if (does === 'haul' && thing === 'fire') {
      const f = v.ways?.thing;
      if (f?.stones && !f.has) Object.assign(f, { walking: 28, walksFor: 'takesPipe' });
      return asked('asked fire');
    }
    if (does === 'haul' && thing === 'saw') {
      const saw = v.ways?.thing;
      if (saw?.saws && !saw.held) saw.walksToTheSaw();
      return asked('asked saw');
    }
    if (does === 'haul' && id === 'widow') {
      const l = v.ways?.thing;
      if (l) Object.assign(l, { forHer: 60, walking: 28, walksFor: 'hauls_' });
      return asked('asked line');
    }
    if (does === 'haul') {
      const l = v.ways?.thing;
      if (l && !l.has) Object.assign(l, { walking: 28, walksFor: 'takes' });
      return asked('asked line');
    }
    if (does === 'board' && v.on === 'raft') return this.ends();
    if (does === 'board') {
      this.goesTo = { path: this.wayAboard(), for: Walks, then: () => v.goesToHer() };
      asked('asked board');
      return this.ends();
    }
    if (does === 'sit') {
      this.visits = this.clock;
      if (!v.page.state.sat && !Rest$.Seated(v.page.body().own.pose)) document.getElementById('sit')?.click();
      return asked('sits', { together: true });
    }
    if (does === 'point') {
      const yaw = this.bearing(thing, this.player);
      if (yaw !== null) v.page.state.yaw = yaw, v.pointsAlong(yaw, 0.04);
      if (world.sails(thing) && thing !== this.place) this.goesFor(thing);
      return asked('points', { thing });
    }
    this.beside.waits(false);
  }

  get atTheLanding() {
    const { pose } = this.voyage, end = Ways[this.place]?.at(-1);
    return !!end && !!pose && flatFar(end, pose.at) < Berth;
  }

  wayAboard() {
    const { pose } = this.voyage, at = this.player;
    if (this.atTheLanding) return Ways[this.place].map((p) => [...p]);
    const by = [at[0] - pose.at[0], at[2] - pose.at[2]], l = Math.hypot(...by) || 1, off = Math.min(l, 4);
    return [[pose.at[0] + (by[0] / l) * off, pose.at[2] + (by[1] / l) * off]];
  }

  goesFor(place) {
    this.goal = place;
    const { job } = this.hand;
    if (job?.to && (this.seen.place ?? 'home') === 'home' && typeof job.to === 'string') Object.assign(job, { to: place, least: undefined });
  }

  spotOf(thing) {
    const { voyage: v } = this, f = v.frame, at = (w) => f.here(...w), town = world.places.get(thing)?.town, c = v.crossing;
    const other = this.who(thing), stood = other && (other.at ?? other.spot);
    if (stood) return [stood[0], stood[2]];
    if (town) return town === v.key && !v.on ? null : at(town === 'the-cay' ? c.told.slice(10, 12) : v.headOf(town));
    if (thing === 'mast') return v.mast ? v.mast.ends[0] : null;
    if (thing === 'line' || thing === 'amber') return Hook;
    if (thing === 'lantern') return Heap;
    if (thing === 'fire') return Fire;
    if (thing === 'saw') return Block;
    if (Works[thing]) return Works[thing].one;
    if (thing === 'crutches') return Crutch;
    if (thing === 'raft') return this.atTheLanding ? Ways[this.place].at(-1) : [v.pose.at[0], v.pose.at[2]];
    if (thing === 'dock') return at(c.home.dockHead);
    if (thing === 'sea') return at([v.headOf(v.key)[0] + 200, c.home.dockHead[1] - 60]);
    if (thing === 'you' || thing === 'seat') return [this.player[0], this.player[2]];
    return null;
  }

  bearing(thing, from) {
    const to = this.spotOf(thing);
    return to ? Math.atan2(to[0] - from[0], to[1] - from.at(-1)) : null;
  }

  get hour() {
    const { voyage: v } = this, { t } = v.page.state;
    return v.morning?.light ? 'morning' : t < 0.35 ? 'day' : t < 1.2 ? 'evening' : 'night';
  }

  moment(id, p, peeks = false) {
    const { voyage: v, hand } = this, one = this.who(id), mine = one instanceof Hand, afloat = mine && !!one.on, { place } = this, spot = one.at ?? one.spot ?? this.player, near = [], put = (t, at, far) => at && flatFar(at, spot) < far && near.push(t);
    if (!afloat && place === 'home') put('mast', v.mast?.ends[0], 60), put('dock', this.spotOf('dock'), 90), put('cord', Works.cord.one, 60), put('crutches', Crutch, 60);
    if (!afloat && place === 'caps' && v.ways?.thing) put('line', Hook, 150), put('amber', Hook, 150), put('lantern', Heap, 150), put('pole', Works.pole.one, 60);
    if (!afloat && place === 'mountain' && v.ways?.thing) put('fire', Fire, 90);
    if (!afloat && place === 'salt' && v.ways?.thing) put('saw', Block, 90);
    if (v.pose) put('raft', [v.pose.at[0], v.pose.at[2]], 60);
    near.push('sea');
    if (!mine) near.push('seat');
    for (const other of this.people) if (other !== one && !afloat) put(other.person.id, other.at ?? other.spot, 90);
    const seated = v.page.state.sat || Rest$.Seated(v.page.body().own.pose), count = this.counts.get(id) ?? 0, places = [...world.places.keys()].filter((k) => world.sails(k) && k !== place && (k !== 'cay' || place === 'home'));
    if (!peeks) this.counts.set(id, count + 1);
    return {
      who: id, me: v.page.state.who, wears: [v.page.state.who, Bands[v.page.state.who], 0], place, afloat, seen: afloat ? [...new Set([...(place === 'home' ? [] : ['home']), ...places])] : places, near, held: this.held, holds: mine && v.drift.of(one.me)?.is === 2 ? nameOf(v.drift.of(one.me).k) : null, sits: mine ? one.sits : ['sit', 'floor'].includes(one.v.kind), comes: mine && one.comes, taken: mine && (one.taken || (!one.comes && this.keeping.talkersTo(id).length > 0)), steers: mine && one.steers, busy: one.busy(), together: !!seated, sail: v.bare ? 'none' : v.sailDown ? 'down' : 'up',
      hour: this.hour, today: this.today.tells(Date.now(), id), rows: this.all.of(id), worn: this.all.worn[id] ?? 0, day: this.day, count, talk: this.meets?.id === id ? this.meets.talk.slice(-8) : [], topics: this.meets?.topics ?? [], hinted: !!this.hinted?.has(`${id} ${world.wants(id, this.all.granted(id), this.day, place, afloat)?.id}`), quiet: this.clock - this.saidAt > 40, knows: this.all.words(), done: [...world.people.keys()].flatMap((k) => this.all.granted(k).map((g) => `${k} ${g}`)), friends: this.friendsNear(20).length, met: [...world.people.keys()].filter((k) => this.knows(k)), yours: !!v.works, said: this.lately.get(id) ?? [], behind: afloat && v.dockFar < 60 && this.friendsNear(90).some((f) => !f.said.on), laid: v.mast?.laid.length ?? 0, lit: (place === 'caps' && v.ways?.thing?.hung?.length) || (this.all.words().includes('second') ? 1 : 0), to: afloat ? this.heads() : null, out: this.errands.outFor(place), ...p,
    };
  }

  async asks(id, p, first = false) {
    const typed = p.why === 'words';
    if (this.asking && (!typed || this.asking.typed)) {
      if (first && !(this.next?.first && !this.meets) && (typed || this.next?.p.why !== 'words')) this.next = { id, p, first };
      return;
    }
    if (this.stageOf(id) === 'wronged' && this.moods.get(id) !== 'sorry' && isSorry(p.words ?? p.chose?.say)) this.adds(id, 'sorry', '');
    const spoken = this.meets?.id === id && (Asks.test(p.what ?? '') || ['points', 'sits', 'granted', 'told', 'looks'].includes(p.what)), told = this.moment(id, { spoken, ...p }), m = sound(told, world, Date.now(), this.regard[id]), own = this.who(id);
    if (m) withMatters(m, this.lived, world, Date.now());
    if (!m || !own) return p.what === 'is back' && this.errands.toldIt(false), this.beside.waits(false);
    if (m.spoken || typed) this.turned.delete(id);
    const ready = this.takesAhead(id, p), asking = (this.asking = { id, at: this.clock, spoken: m.spoken, typed }), tier = tierOf({ base: own.person.tier, spoken: m.spoken, typed, aboard: m.comes || m.afloat, talk: talkOf(m) }), mind = !!this.line?.minds && !document.hidden, once = mind && !isRude(m.words ?? '') ? atOnce(m, own.person, { minds: true }) : null, asks = mind && !once && thinksNow(tier, { why: m.why, spoken: m.spoken });
    let answer = once && { ...passes(once, m, world), by: 'at once' };
    if (answer?.why) answer = null;
    if (typed && this.line && !asks && !answer) this.unasked = (this.unasked ?? 0) + (this.line.hasMinds ? 1 : 0);
    if (asks) {
      asking.minds = m.spoken;
      if ((m.spoken || m.what === 'granted') && own.mine !== false) {
        own.looksAlong(own.toward(this.player), ThinksFor);
        if (own instanceof Hand) this.gestures(own, 0);
      }
      const says = (say) => this.asking === asking && this.hearsSome(id, own, say, asking), more = { notAsked: this.unasked ?? 0, had: this.hadReady ?? 0, says: m.spoken ? says : null };
      let said = ready && await this.fromAhead(ready, says);
      if (!said && this.asking === asking) {
        this.unasked = this.hadReady = 0;
        said = await this.line.thinks(leanly(told, world), Depth[tier].within ? Depth[tier].within + Slack : m.why === 'idle' || typed ? WithinTyped : Within, more);
      } else if (said) this.hadReady = (this.hadReady ?? 0) + 1;
      answer = said && { ...passes(said, { ...m, deals: undefined, matters: m.matters && trusted(said, world), ...(said.hint ? { hint: { id: said.hint } } : {}) }, world), by: said.tier };
      if (asking.told && !answer?.say?.startsWith(asking.told)) answer = { ...passes({ say: asking.told, deed: 'look', with: 'you', offers: said?.offers ?? [] }, m, world), by: said?.tier ?? 'broken off' };
      if (answer && said?.used) answer.used = said.used;
      if (answer) for (const k of ['opened', 'hinted', 'late', 'recalled']) answer[k] = said?.[k];
      if (answer?.why) answer = null;
    }
    answer ??= { ...passes(scripted.thinks(m), m, world), by: 'scripted' };
    if (this.asking !== asking) return;
    this.asking = null;
    this.telling = asking.told ? { id, said: asking.told } : null;
    if (this.meets?.id === id && answer.say) this.meets.at = this.clock;
    this.log.push([id, answer.by, m.why, m.what ?? '', answer.deed, answer.with, answer.say]);
    if (answer.by !== 'scripted' && (talkOf(m) === 'joke' || partOf(m)?.part === 'end')) this.saw('heard joke', id);
    if (partOf(m)?.part === 'hears') this.saw('told joke', id), this.adds(id, 'joked', '');
    if (answer.tone) (this.regard = { ...this.regard, [id]: hearsTone(this.regard[id], answer.tone, own.person, Date.now()) }), this.keepsOwn(), this.weighs();
    this.tookUp(answer, typed);
    this.does(id, own, answer, m);
    this.telling = null;
    if (m.what === 'is back') this.errands.toldIt(true);
    if (answer.deed === 'go') return void this.orders(id, { goal: null }, { words: m.words, isSaid: true });
    if (answer.used) {
      for (const key of answer.used) this.today.uses(key, id);
      this.keepsToday();
    }
    this.thinksAhead(id, answer);
  }

  hearsSome(id, own, say, asking) {
    if (!say.startsWith(asking.told ?? '') || say === asking.told || this.meets?.id !== id) return;
    this.telling = asking.told ? { id, said: asking.told } : null;
    asking.told = say;
    this.meets.at = this.meets.still = this.clock;
    this.speaks(id, own, say, true);
    this.telling = null;
    this.keeping.says(id, 'say', '', 0, say);
  }

  thinksAhead(id, { offers = [] }) {
    const { meets: m } = this, o = offers.find((x) => x.do === 'say' || x.do === 'open');
    this.ahead = null;
    if (o && m?.id === id && !this.asking && this.line?.minds && !document.hidden) this.asksAhead(id, { why: 'said', chose: { do: o.do, with: o.with, say: o.say }, talk: [...m.talk, [0, o.say]].slice(-8) }, o.say);
  }

  asksAhead(id, p, say) {
    const told = this.moment(id, { spoken: true, ...p }, true), ahead = { id, say, why: p.why, at: this.clock, long: this.meets?.talk.length ?? 0, so: '', hears: null, over: false }, sent = sound(told, world, Date.now(), this.regard[id]), own = this.who(id);
    if (!sent || atOnce(sent, own.person, { minds: true })) return;
    ahead.answer = this.line.thinks(leanly(told, world), Depth[tierOf({ base: own.person.tier, spoken: true, talk: talkOf(sent) })].within + Slack || WithinTyped, { ahead: true, says: (line) => {
      ahead.so = line;
      ahead.hears?.(line);
    } }).then((a) => ((ahead.over = true), a));
    this.ahead = ahead;
  }

  greetsAhead(dt) {
    const { voyage: v, nearing: n, ahead: a } = this, goes = this.goesTo?.id, one = this.meets || this.asking || v.on || document.hidden || !this.line?.minds ? null : goes ? this.who(goes) : this.farther()?.one, id = one?.person.id, far = one?.far(this.player) ?? Infinity;
    if (a?.why === 'spoken' && (!(this.who(a.id)?.far(this.player) < GreetsFrom + 2) || (!this.meets && this.aside(this.who(a.id)) > TurnsOff))) this.ahead = null;
    if (!id || this.greeted.has(id) || far > GreetsFrom || this.ahead) return void (this.nearing = null);
    if (n?.id !== id) return void (this.nearing = { id, from: far, for: 0 });
    n.for += dt;
    if (far > n.from) Object.assign(n, { from: far, for: 0 });
    if (n.from - far < Nears || this.clock - (this.triedAt?.get(id) ?? -99) < Ahead) return;
    (this.triedAt ??= new Map()).set(id, this.clock);
    this.asksAhead(id, { why: 'spoken', fresh: !this.knows(id), first: true }, null);
  }

  takesAhead(id, { why, chose }) {
    const { ahead: a, meets: m } = this;
    if (m?.id === id || a?.id === id) this.ahead = null;
    if (why === 'spoken' && a?.why === why && a.id === id && this.clock - a.at < Ahead) return a;
    return a && a.id === id && why === 'said' && chose.say === a.say && m?.talk.length === a.long + 1 && this.clock - a.at < Ahead ? a : null;
  }

  fromAhead(ahead, says) {
    ahead.hears = says;
    if (ahead.so && !ahead.over) says(ahead.so);
    return ahead.answer;
  }

  does(id, own, a, m) {
    const mine = own instanceof Hand, spot = own.at ?? own.spot, spoken = this.meets?.id === id && m.why !== 'sign', bodily = ['haul', 'come', 'stay', 'sit', 'row', 'wait'].includes(a.deed);
    if (!Deeds.includes(a.deed) || !spot) return;
    if (m.why === 'words' && a.deed === 'walk' && a.with === 'away' && (isRude(m.words) || a.tone === 'unkind')) (this.adds(id, 'rude', ''), this.saw('rude', id));
    const holdsOut = !mine && a.deed === 'haul' && !!Works[a.with], turns = a.deed === 'point' || a.deed === 'look', yaw = !turns ? null : a.with === 'you' ? own.toward(this.player) : this.bearing(a.with, spot), learns = a.learns ?? (m.why === 'said' && m.chose?.do === 'say' && a.say && world.people.get(id).topics[m.chose?.with]?.learns);
    if (mine && !own.mine && !own.taken && (bodily || a.deed === 'walk')) own.keeps(own.term + 1, 0);
    if (mine && !own.mine) (bodily || (turns && a.with !== 'you')) && this.keeping.begs(id, a.deed, a.with);
    else if (yaw !== null) a.deed === 'point' ? own.pointsAt(yaw) : own.looksAlong(yaw);
    if (m.why !== 'sign' && (a.say || (turns && a.with !== 'you'))) this.keeping.says(id, holdsOut ? 'say' : a.deed, holdsOut ? '' : a.with, yaw ?? 0, a.say);
    if (holdsOut) this.hold.shows(a.with);
    if (m.why === 'spoken' && this.stageOf(id) === 'mended') this.showsItsGood(id, own, a);
    if (learns) this.learns(id, learns);
    if (a.faces) this.turns_ = { yaw: this.bearing(a.faces, this.player) ?? this.voyage.page.state.yaw, for: 3 };
    if (id === 'widow' && a.with === 'amber' && this.meets?.id === id && !['spoken'].includes(m.why)) this.glances = this.clock + 1.6;
    if (mine && a.deed === 'point' && m.why === 'words' && (m.comes || m.afloat) && world.sails(a.with) && a.with !== this.place) this.goesFor(a.with);
    const want = m.want && world.wantOf(id, m.want.id);
    if (want && ['point', 'look', 'walk'].includes(a.deed) && a.with === want.shows.split(' ')[1]) (this.hinted ??= new Set()).add(`${id} ${want.id}`);
    if (world.people.has(a.with)) this.sends = { id: a.with, till: this.clock + 90 };
    if (a.deed === 'take') this.takes(id, own, m.held);
    if (a.deed === 'give' && mine) this.voyage.drift.throws(own.me, this.voyage.row[0], this.voyage.row[2], this.voyage.me);
    if (a.deed === 'walk' && !(spoken && mine && a.with !== 'away') && own.mine !== false) this.walks(own, a.with, mine, spot);
    if (mine && own.mine && bodily) this.moves(own, a.deed, a.with, m.what);
    if (a.say) this.speaks(id, own, a.say, spoken);
    if (!spoken) return;
    this.meets.still = this.clock;
    if ((a.deed === 'walk' && a.with === 'away') || ['asked mast', 'asked line', 'asked fire', 'asked hold', 'called back'].includes(m.what)) return this.ends();
    if (m.why === 'given' || m.spoken) this.beside.shows(a.offers.map((o) => ({ ...o, say: o.say || defaultLabel(o) })), own.person.name.replace(/^the /, 'The '));
    else this.beside.waits(false);
  }

  showsItsGood(id, own, a) {
    if (own instanceof Hand) return own.mine && own.acts(own.sits ? 'clapping, on a seat' : 'nodding, standing');
    if (a.deed !== 'look' || a.with !== 'you') return;
    if (id === 'loth' && this.hold.isOpen('cord')) return this.hold.shows('cord');
    const to = own.person.points !== false && this.wantNow(id)?.shows.split(' ')[1], yaw = to && to !== 'you' ? this.bearing(to, own.at) : null;
    if (yaw !== null && yaw !== false) own.pointsAt(yaw);
  }

  moves(h, deed, thing, what = '') {
    if (deed === 'haul') h.does(thing);
    if (deed === 'come') Object.assign(h, { comes: true, sits: false });
    if (deed === 'stay') Object.assign(h, { comes: false, sits: true });
    if (deed === 'sit') h.sit();
    if (deed === 'row') h.does(thing === 'oar' ? 'steer' : 'row', { to: this.heads() });
    if (deed === 'wait' && what === 'asked back') h.sit();
  }

  isAsked({ id, deed, with: thing }) {
    const h = this.hands.find((o) => o.person.id === id);
    if (!h?.mine) return;
    if (['point', 'look'].includes(deed) && (world.knows(thing) || world.people.has(thing))) {
      const yaw = this.bearing(thing, h.spot ?? this.player);
      if (yaw !== null) deed === 'point' ? h.pointsAt(yaw) : h.looksAlong(yaw);
      if (deed === 'point' && world.sails(thing) && h.on) this.goesFor(thing);
    } else if ((deed === 'haul' && ['mast', 'line', 'fire'].includes(thing) && !h.on) || (deed === 'row' && h.on) || deed === 'sit' || deed === 'wait') this.moves(h, deed, thing);
  }

  hearsSaid(me, { id, deed, with: thing, yaw, say, to = null }) {
    const one = this.who(id);
    if (!one || (!(one instanceof Hand) && !one.here) || !(one.far(this.player) < 40)) return;
    if (!(one instanceof Hand) && thing !== 'you') deed === 'point' ? one.pointsAt(yaw) : deed === 'look' && one.looksAlong(yaw);
    if (deed === 'haul' && Works[thing]) return this.hold.isTaken(thing, [...this.voyage.others].find(([, o]) => o.said.me === me)?.[0]);
    if (say && to) this.turned.set(id, to);
    const ownFirst = to && this.meets?.id === id && (this.asking?.spoken || this.asking?.typed || this.clock < this.ownTill);
    if (!(say && !ownFirst && !(this.meets && this.meets.id !== id) && one.far(this.player) < Echoes && fits(say, Long.letters, Long.words) && !/[<>]/.test(say))) return;
    const was = this.friendSaid?.id === id && this.friendSaid.me === me && this.clock - this.friendSaid.at < Grows && say.startsWith(this.friendSaid.said) ? this.friendSaid.said : '';
    this.telling = was ? { id, said: was } : null;
    this.speaks(id, one, say, false, true, to && (this.voyage.page.together.friends.get(to)?.called ?? 'somebody else'));
    this.telling = null;
    this.friendSaid = { id, me, said: say, at: this.clock };
  }

  says(one, list) {
    const id = one.person.id, line = [list].flat().find((l) => !(this.lately.get(id) ?? []).includes(l));
    if (!line) return;
    this.keeping.says(id, 'say', '', 0, line);
    this.speaks(id, one, line, false);
  }

  hearsTale(id, tale) {
    this.stands();
    if (!this.asked.has(id)) this.asked.set(id, []);
    this.meets = { id, talk: [], topics: this.asked.get(id), at: this.clock, still: this.clock };
    this.greeted.add(id);
    this.asks(id, { why: 'happened', what: 'is back', spoken: true, tale }, true);
  }

  orderIn(id, text) {
    if (!world.people.get(id).errands || this.voyage.on || this.errands.isOut) return null;
    const order = orderIn(text, world, this.errands.there());
    return !order?.goal || (this.place !== 'home' && this.line?.minds) ? null : order;
  }

  async orders(id, order, { words = '', label = '', isSaid = false }) {
    const own = this.who(id), stage = this.stageOf(id), sorry = this.moods.get(id) === 'sorry', { lately } = this, told = this.moment(id, { spoken: true, ...(words ? { why: 'words', words } : { why: 'said', chose: { with: '', say: label } }) }), m = sound(told, world, Date.now(), this.regard[id]);
    if (!m || !own) return this.beside.waits(false);
    const asking = (this.asking = { id, at: this.clock, spoken: true, typed: !!words, minds: !!this.line?.minds });
    if (own.mine) own.looksAlong(own.toward(this.player), ThinksFor), asking.minds && this.gestures(own, 0);
    const no = own.taken ? 'taken' : this.place !== 'home' ? 'elsewhere' : this.errands.isOut ? 'out' : stage === 'wronged' && !sorry ? 'wronged' : '', a = no ? { no } : await this.errands.sends({ ...order, there: this.errands.there(), halves: stage === 'wronged' }, leanly(told, world));
    if (this.asking !== asking) return;
    this.asking = null;
    if (!a) return isSaid || !words ? this.beside.waits(false) : this.asks(id, { why: 'words', words }, true);
    const line = isSaid && a.n ? '' : (a.say ?? goesBy({ ...a, goal: a.goal ?? order.goal }, world, { lately: lately.get(id), n: m.count })), say = a.n ? heardBoth(line, order.more || a.more, world, m.count) : line, { offers } = passes({ say: '', deed: 'look', with: 'you', offers: scripted.offers(m, own.person), by: 'rules' }, { ...m, why: 'spoken' }, world);
    this.log.push([id, a.say ? 'a plan' : 'scripted', 'errand', a.no ?? '', 'go', a.goal ? `${a.goal.does} ${a.goal.thing}` : '', say]);
    this.does(id, own, { deed: 'look', with: 'you', say, offers }, m);
    if (!a.n) return;
    this.adds(id, 'sent', '');
    this.ends();
  }

  saysOn(own, text) {
    const v = own.friend, talk = window.townTalk?.now;
    this.log.push(['sings', own.person.id, text]);
    if (talk && v?.figure.head) talk.freely(v, text, 0.05, own.person.name, true, 3.4);
  }

  saysAloud(id, own, text) {
    const v = own.v ?? own.friend, talk = window.townTalk?.now, at = own.at ?? own.spot, name = own.person?.name ?? 'a neighbour';
    this.log.push(['overheard', id, text]);
    if (own.person) {
      this.keeping.says(id, 'say', '', 0, text);
      this.lately.set(id, [...(this.lately.get(id) ?? []), text].slice(-12));
      own.speaksFor = 1.8 + text.length * 0.07;
      if (own instanceof Hand) own.acts('talking, standing');
    }
    if (!v?.figure || !(flatFar(at, this.player) < 15)) return;
    if (talk && v.figure.head) talk.freely(v, text, 0.05, name, true, 3.4);
    this.saidAt = this.clock;
  }

  takes(id, own, thing) {
    const { voyage: v } = this, mine = own instanceof Hand, who = mine && v.drift.of(own.me) ? own.me : v.me;
    if (who === v.me) v.drift.gives(v.me);
    else own.keeps_ = this.clock + 9;
    this.adds(id, 'gave', thing);
    this.grants((w) => w.kind === 'sea' && w.thing === thing, id);
    if (this.owes.get(id)) this.owes.delete(id);
    v.morning?.noise('takes');
  }

  walks(own, thing, mine, spot) {
    const away = thing === 'away', to = away ? [spot[0] - Math.sin(own.toward(this.player)) * 7, spot[2] - Math.cos(own.toward(this.player)) * 7] : this.spotOf(thing);
    if (!to) return;
    if (mine && thing === 'raft') this.sends = { id: own.person.id, till: this.clock + 75 };
    if (mine) return own.does('walk', { at: to, near: away ? 0.6 : 1.4, faces: away ? null : to, stays: away ? 20 : thing === 'raft' ? 60 : thing === 'line' ? 75 : 12, looks: thing === 'raft' ? this.seaward() : null });
    own.looksAlong(own.toward(this.player) + Math.PI * 0.8, 9);
  }

  seaward() {
    const want = world.wants(this.hand.person.id, this.all.granted(this.hand.person.id), this.day);
    return want && want.place !== this.place ? this.spotOf(want.place) : null;
  }

  heads() {
    const { voyage: v } = this, from = this.seen.place ?? 'home', want = world.wants(this.hand.person.id, this.all.granted(this.hand.person.id), this.day);
    if (from !== 'home') return 'home';
    const { other } = v.ways, out = v.touched && v.dockFar > 150 && portOf(other) ? this.keyOf(other) : null;
    return this.goal ?? out ?? (want?.kind === 'taken' || want?.kind === 'hung' ? want.place : v.key === 'the-cay' ? 'cay' : 'caps');
  }

  unseenSays() {
    const { id, own, text, till, echo, to } = this.unseen;
    if (this.clock > till) this.unseen = null;
    else this.speaks(id, own, text, false, echo, to);
  }

  speaks(id, own, text, spoken, echo = false, to = null) {
    const before = this.telling?.id === id && text.startsWith(this.telling.said) ? this.telling.said : '', inAir = (line) => (to ? Says.toOther(to, line) : spoken && this.keeping.talkersTo(id).length ? Says.toYou(line) : line);
    if (before === text) return;
    const now = this.clock, far = own.far(this.player), seen = far < Hears, hand = own instanceof Hand, waits = hand && own.on && !spoken && !echo && text !== own.person.lines.pulls && now - this.saidAt < SeaRests;
    if (!spoken && !echo && now < this.readTill && this.lines.length) return;
    if (waits || (!spoken && !own.friend?.figure.inView)) return void (this.unseen = { id, own, text, echo, to, till: this.unseen?.text === text ? this.unseen.till : now + (waits ? SeaRests : 14) });
    this.unseen = null;
    this.saidAt = now;
    this.lately.set(id, [...(this.lately.get(id) ?? []).filter((l) => !before || l !== before), text].slice(-40));
    if (this.meets?.id === id && !to) {
      if (before && this.meets.talk.at(-1)?.[1] === before) this.meets.talk.pop();
      this.meets.talk.push([1, text]);
    }
    const shown = inAir(text), v = own.friend, talk = window.townTalk?.now, lasts = 1.8 + shown.length * 0.07, stays = this.meets?.id === id ? 14 : 7;
    own.speaksFor = lasts;
    this.readTill = now + Math.max(6, text.length > Short.letters ? lasts : 0);
    if (spoken) this.ownTill = now + lasts;
    if (hand && own.mine) own.acts(own.sits || own.on ? 'nodding, standing' : 'talking, standing');
    if (!v || far > 16) return;
    own.wordsTill = now + Math.max(lasts, stays) + 1.5;
    if (talk && v.figure.head) talk.freely(v, shown, 0.05, own.person.name, seen, stays, before && inAir(before));
    if (seen) this.lines = [{ one: own, text: shown, till: now + Math.max(lasts, stays), plain: !talk, by: talk }];
  }

  gone() {
    this.beside.ends();
    this.errands.ends();
    for (const h of this.hands) h.isGone();
  }
}
