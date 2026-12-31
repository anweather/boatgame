// People with minds in the page: sees what the player does and what happens (a mast taken up, a lantern hung, somebody in the water, a coconut held out), tells it to the one it concerns as a moment (minds/moment.js), has it thought about by the server if a mind stands behind it and by the rules if not or if it takes too long, and lets the deed that comes back be done by Rar's hands (hand.js) or a villager (soul.js). It keeps what they remember of this player on this device, tells the party what was done, and draws the mark, the three things by the thumb and nothing else (beside.js). While a second player is here the pair of hands steps back.
import { Said } from './cast.js';
import { Deeds, defaultLabel, passes } from './deeds.js';
import { Memory } from './memory.js';
import { sound } from './moment.js';
import { Scripted } from './scripted.js';
import { thinksNow, tierOf } from './tiers.js';
import { World } from './world.js';
import { Beside } from './beside.js';
import { nameOf } from './drift.js';
import { Who } from './friends.js';
import { Hand, Key } from './hand.js';
import { Heap, Hook } from './caps.js';
import { Fire } from './furnacespots.js';
import { Block } from './saltspots.js';
import { Crutch } from './longmast.js';
import { portOf } from './ports.js';
import { Rest$ } from './rules.js';
import { Soul } from './soul.js';
import { around, flatFar } from './walker.js';

const Ways = { home: [[1322.4, 872.6], [1336.4, 874.8]], caps: [[299.8, 134.4], [300, 104]], mountain: [[450, 303.4], [450, 266]], salt: [[239.4, 69], [235, 63.6]], cay: [] }, Near = 3.1, Seen = 16, Walks = 45, Reaches = 2.3, Leaves = 5.5, Hears = 8, Within = 2500, Rests = 26, Every = 20, SitsFor = 9, Day = 86400e3, HeadHigh = 0.42, Shelf = 'minds', Asks = /^asked/, ComesAfter = 10, Berth = 13, MendsFrom = 9;
const world = new World(Said), scripted = new Scripted(world), stored = (v) => {
  try {
    if (v) localStorage.setItem(Shelf, JSON.stringify(v));
    return JSON.parse(localStorage.getItem(Shelf) ?? 'null');
  } catch {
    return null;
  }
};

export class Minds {
  constructor(voyage) {
    const kept = stored() ?? {}, me = voyage.page.state.who, rows = (Array.isArray(kept.rows) ? kept.rows : []).filter((r) => Array.isArray(r) && r.length === 5 && world.people.has(r[1])).map((r) => [me, ...r.slice(1)]);
    Object.assign(this, { voyage, world, own: new Memory(rows, kept.worn), all: new Memory(rows, kept.worn), souls: new Map(), hand: null, meets: null, asking: null, next: null, owes: new Map(), counts: new Map(), farOff: new Set(), lines: [], saidAt: -99, idleAt: 0, clock: 0, sat: 0, satFor: new Set(), seen: {}, tellsAt: 0, queue: [], log: [] });
    this.beside = new Beside({ touch: voyage.page.touch, chosen: (o) => this.chooses(o), typed: (text) => this.typed(text), note: () => (this.line?.minds ? 'A computer answers, over a company\u2019s line. No names, no addresses, please.' : 'A computer answers, here in this page.') });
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

  get busy() {
    return !!this.meets || this.lines.length > 0;
  }

  get alone() {
    for (const [k, f] of this.voyage.page.together.friends) if (k !== Key && f.at) return false;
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
    line.onDid((all) => {
      const me = this.voyage.page.state.who, own = new Set(this.sent ?? []);
      this.all = new Memory(this.own.rows, this.own.worn);
      for (const r of all) if (world.people.has(r[1]) && !(r[0] === me && own.has(r.slice(1, 4).join()))) this.all.adds(r);
    });
  }

  adds(who, what, thing = '') {
    const row = [this.voyage.page.state.who, who, what, thing, Date.now()];
    this.own.adds(row);
    this.all.adds(row);
    stored({ rows: this.own.rows, worn: this.own.worn });
    (this.sent ??= []).push(row.slice(1, 4).join());
    this.queue.push(row.slice(0, 4));
  }

  knows(who) {
    return this.all.of(who).length > 0;
  }

  who(id) {
    return id === this.hand?.person.id ? this.hand : (this.souls.get(id) ?? null);
  }

  finds() {
    const { voyage: v } = this, home = v.places['home-village'], who = home?.town?.facts.who;
    if (!home || !who || !home.life) return;
    if (!this.hand) {
      const rar = [...world.people.values()].find((p) => p.crew);
      this.hand = new Hand(v, rar, who[rar.n], (what, more) => this.happens(what, more));
      if (this.all.granted(rar.id).length) this.hand.band = Who[v.page.state.who].look;
    }
    if (this.lives === home.life) return;
    this.lives = home.life;
    this.souls.clear();
    for (const list of [home.life.by.noon, home.life.by.dusk, home.life.all]) for (let i = list.length - 1; i >= 0; i--) if (list[i].n === this.hand.n) list.splice(i, 1);
  }

  villagers() {
    const { voyage: v, lives } = this, home = v.places['home-village'];
    if (!lives || v.key !== 'home-village') return;
    for (const p of world.people.values()) {
      const was = this.souls.get(p.id), one = p.crew ? null : was && lives.all.includes(was.v) ? was.v : lives.all.find((o) => o.n === p.n && !o.way);
      if (!one || was?.v === one) continue;
      const soul = new Soul(v, home, one, p);
      this.souls.set(p.id, soul);
      if (this.all.granted(p.id).length) soul.wearsYours(Who[v.page.state.who].look);
    }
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
    this.company();
    this.villagers();
    this.hand.step(dt);
    for (const [id, s] of this.souls) {
      s.minds = this.meets?.id === id || this.asking?.id === id;
      s.thinks = this.asking?.id === id ? this.clock - this.asking.at : 0;
      if (s.here) s.step(dt, player, eyes);
    }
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
    const alone = this.alone, { hand } = this;
    if (alone === this.wasAlone) return;
    const first = this.wasAlone === undefined;
    this.wasAlone = alone;
    if (alone) return void (hand.away = false);
    if (hand.comes && !first && hand.far() < Hears) this.asks(hand.person.id, { why: 'happened', what: 'company' }, true);
    hand.lets();
    Object.assign(hand, { comes: false, sits: true });
    this.leaving = hand.on ? 'raft' : null;
  }

  watches(dt) {
    const { voyage: v, hand, seen: s } = this, mast = v.key === 'home-village' && !v.on ? v.mast : null, line = v.key === 'cap-landing' && !v.on ? v.ways?.thing : null, fire = v.key === 'cone-landing' && !v.on ? v.ways?.thing : null, saw = v.key === 'salt-quarter' && !v.on ? v.ways?.thing : null, rar = hand.person.id, near = hand.far() < 50 && hand.here && this.alone;
    if (this.leaving === 'raft' && !hand.on) this.leaving = null;
    if (!this.alone && this.leaving && !hand.friend?.figure.inView) hand.goesHome(), (this.leaving = null);
    if (mast) {
      if (mast.end && !s.end && near && !hand.busy()) this.asks(rar, { why: 'happened', what: 'has mast' }, true);
      if (s.round !== undefined && mast.round > s.round && mast.cheer > 0 && s.mast) this.mastLies(mast.laid.at(-1)?.[1] === hand.who);
      if (hand.job?.holds && !s.holds && mast.end) this.look = { for: 1.6 };
      s.holds = !!hand.job?.holds;
      Object.assign(s, { end: mast.end, round: mast.round, mast: true });
    } else s.mast = false;
    if (line) {
      const has = line.has || line.hauls;
      if (has && !s.has && near && !hand.busy()) this.asks(rar, { why: 'happened', what: line.has ? 'has lantern' : 'asked line' }, true);
      if (s.lits !== undefined && line.round > s.lits && line.cheer > 0 && s.line) this.hung(near && hand.far() < 24);
      Object.assign(s, { has, lits: line.round, line: true });
    } else s.line = false;
    if (fire) {
      const pipe = fire.has === 1;
      if (pipe && !s.pipe && near && !hand.busy()) this.asks(rar, { why: 'happened', what: 'has pipe' }, true);
      if (s.floats !== undefined && fire.round > s.floats && fire.cheer > 0 && s.fire && fire.hung.at(-1)?.[1] === hand.who) this.adds(rar, 'blew', 'glass');
      Object.assign(s, { pipe, floats: fire.round, fire: true });
    } else s.fire = false;
    if (saw) {
      if (saw.end && !s.saws && near && !hand.busy()) this.asks(rar, { why: 'happened', what: 'has saw' }, true);
      if (s.slabs !== undefined && saw.round > s.slabs && saw.cheer > 0 && s.saw && saw.hung.at(-1)?.[1] === hand.who) this.adds(rar, 'sawed', 'slab');
      Object.assign(s, { saws: saw.end, slabs: saw.round, saw: true });
    } else s.saw = false;
    if (this.leads && this.clock > this.leads && !this.meets) {
      this.leads = 0;
      if (hand.here && line) this.walks(hand, 'line', true, hand.spot);
    }
    this.mends();
    this.arrives();
    this.comesOver(dt, rar, near);
    this.sits(dt);
    this.seaThing();
    if (hand.on && v.on === 'raft' && this.alone) this.aboard(dt);
    if (this.alone && hand.comes && !hand.job && !v.thing?.held && hand.far() < 12) this.idles();
    else if (this.alone && hand.steers) this.idles();
    if (hand.keeps && this.clock > hand.keeps) {
      hand.keeps = 0;
      v.drift.gives(hand.me);
    }
    for (const [id, want] of this.owes) {
      const one = this.who(id);
      if (this.meets || this.asking || one.busy() || !(one.far(this.player) < 9)) continue;
      this.owes.delete(id);
      this.asks(id, { why: 'happened', what: 'granted', done: want }, true);
    }
  }

  mends() {
    const { voyage: v } = this, m = v.morning;
    if (this.mended || !m?.mastless || v.on || v.key !== 'home-village' || !v.pose || !v.page.body().stands || !(v.mast?.laid.length || this.own.rows.some((r) => r[2] === 'met'))) return;
    const at = this.player, far = flatFar(v.pose.at, at), off = Math.abs(around(Math.atan2(v.pose.at[0] - at[0], v.pose.at[2] - at[2]) - v.page.state.yaw));
    if (far < MendsFrom || (far < 30 && off < 1)) return;
    this.mended = true;
    v.worker.postMessage({ mends: true });
  }

  before() {
    if (this.voyage.ownWay && this.hand.far() < 5) return this.player;
    const [x, y, z] = this.player, { yaw } = this.voyage.page.state;
    return [x + Math.sin(yaw) * 2.6, y, z + Math.cos(yaw) * 2.6];
  }

  comesOver(dt, rar, near) {
    const { voyage: v, hand } = this, m = v.morning;
    if (this.cameOver || this.knows(rar) || !near || v.on || this.place !== 'home') return;
    this.ashoreFor = this.meets || this.asking || v.thing?.held || (m && !m.done && (m.greets >= 0 || (m.met && m.met.t < 13))) || !v.page.body().stands ? Math.min(this.ashoreFor ?? 0, ComesAfter - 4) : (this.ashoreFor ?? 0) + dt;
    if (this.ashoreFor < ComesAfter) return;
    this.cameOver = true;
    hand.does('walk', { near: 1, stays: 25, to: () => this.before(), then: () => this.asks(rar, { why: 'happened', what: 'comes' }) });
  }

  mastLies(together) {
    const { hand } = this, sukir = [...this.souls.values()].find((o) => o.person.walks), met = [...world.people.values()].filter((p) => p.dislikes?.includes('carried') && this.knows(p.id));
    if (together) this.adds(hand.person.id, 'carried', 'mast');
    for (const p of met) this.adds(p.id, 'carried', 'mast');
    this.grants((w) => w.kind === 'raised');
    if (together) hand.does('walk', { near: 1, stays: 7, to: () => this.before(), then: () => this.asks(hand.person.id, { why: 'happened', what: 'mast lies' }, true) });
    if (!sukir) return;
    const at = [Crutch[0] + 1.5, Crutch[1] - 1.3];
    sukir.goes(at, 'hammering', 22, () => {
      const want = this.owes.get(sukir.person.id);
      this.owes.delete(sukir.person.id);
      if (sukir.far(this.player) < 16) this.asks(sukir.person.id, want ? { why: 'happened', what: 'granted', done: want } : { why: 'happened', what: 'mast lies' }, true);
    });
    sukir.job.faces = Crutch;
  }

  hung(together) {
    if (together) this.adds(this.hand.person.id, 'hung', 'lantern');
    this.grants((w, p) => w.kind === 'hung' && (!p.crew || together));
  }

  grants(fits, only = null) {
    for (const p of world.people.values()) {
      if (only && p.id !== only) continue;
      const want = world.wants(p.id, this.all.granted(p.id), this.day);
      if (!want || !fits(want, p) || !(this.knows(p.id) || want.kind === 'raised')) continue;
      this.adds(p.id, 'granted', want.id);
      this.owes.set(p.id, want.id);
      const one = this.who(p.id);
      if (one === this.hand) one.wearsYours();
      else one?.wearsYours(Who[this.voyage.page.state.who].look);
    }
  }

  get day() {
    return Math.floor(Date.now() / Day);
  }

  arrives() {
    const { voyage: v, hand, seen: s } = this, at = v.on ? null : this.place;
    if (!at) return;
    if (s.place && s.place !== at) s.came = at;
    s.place = at;
    if (s.came !== at || hand.on || hand.home !== at || !hand.here) return;
    s.came = null;
    if (this.goal === at) this.goal = null;
    if (!hand.comes) return;
    this.adds(hand.person.id, 'sailed', at);
    this.grants((w, p) => w.kind === 'taken' && w.place === at && p.crew);
  }

  sits(dt) {
    const { voyage: v } = this, down = !v.on && (!!v.page.state.sat || Rest$.Seated(v.page.body().own.pose)), one = down && this.nearest(3.6);
    this.sat = one ? this.sat + dt : 0;
    if (!one || this.sat < SitsFor || this.satFor.has(one.id)) return;
    this.satFor.add(one.id);
    this.adds(one.id, 'sat', '');
    this.grants((w) => w.kind === 'company', one.id);
  }

  seaThing() {
    const { voyage: v, seen: s } = this, o = v.drift.of(v.me), k = o?.is === 2 ? o.k : null;
    if (k !== null && s.k !== k && this.hand.on && v.on === 'raft') this.asks(this.hand.person.id, { why: 'happened', what: 'has sea thing', thing: nameOf(k) });
    s.k = k;
  }

  aboard(dt) {
    const { voyage: v, hand } = this, id = hand.person.id;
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
    if (this.bare > 5) {
      this.bare = -20;
      this.asks(id, { why: 'happened', what: 'no sail' });
    }
  }

  idles() {
    if (this.meets || this.asking || this.clock - this.idleAt < Every) return;
    this.idleAt = this.clock;
    this.asks(this.hand.person.id, { why: 'idle' });
  }

  happens(what, more = {}) {
    const { voyage: v, hand } = this, id = hand.person.id;
    if (what === 'left') return this.adds(id, 'left', hand.home);
    if (what === 'pulled') this.adds(id, 'pulled', 'sea');
    if (what === 'given') return this.given(id, nameOf(more.k));
    if (what === 'there') return;
    if (what === 'aboard') Object.assign(this, { idleAt: this.clock });
    this.asks(id, { why: 'happened', what }, what === 'pulled');
    v.told_ = -9;
  }

  get people() {
    return this.hand ? [this.hand, ...this.souls.values()] : [];
  }

  nearest(within = Near) {
    const { voyage: v } = this, at = this.player, { yaw } = v.page.state, all = [];
    for (const one of this.people) {
      const spot = one.at ?? one.spot, far = one === this.hand ? one.far() : one.far(at);
      if (!spot || !(far < within) || Math.abs(spot[1] - at[1]) > 1.2 || (one === this.hand && (!one.friend?.at || !this.alone))) continue;
      const off = Math.abs(around(Math.atan2(spot[0] - at[0], spot[2] - at[2]) - yaw));
      if (off < (far < 1.2 ? 1.3 : 0.85)) all.push({ one, id: one.person.id, far: far + off });
    }
    return all.sort((a, b) => a.far - b.far)[0] ?? null;
  }

  get held() {
    const { voyage: v } = this, o = v.drift.of(v.me);
    return o?.is === 2 && v.on !== 'sea' ? nameOf(o.k) : null;
  }

  open() {
    const { voyage: v } = this, m = v.morning;
    if (this.meets || this.asking?.spoken || v.on === 'sea' || v.climb || v.works || v.pulls || v.thing?.held || v.thing?.hauls || v.page.state.wakes || (m && !v.on && (m.greets >= 0 || (m.met && !m.done && m.met.t < 7)))) return null;
    const near = this.nearest() ?? (v.on || this.goesTo ? null : (this.pointedOut() ?? this.farther()));
    if (near && !v.on && (v.page.body().swims || this.player[1] < -0.8 || (!near.out && this.walled(near.one)))) return null;
    return near && !this.owes.has(near.id) && !(near.one.job && near.one !== this.hand && !near.one.job.there) ? near : null;
  }

  farther() {
    const at = this.player, { yaw } = this.voyage.page.state, all = [];
    for (const one of this.people) {
      const spot = one.at ?? one.spot, far = one === this.hand ? one.far() : one.far(at);
      if (!spot || !(far < Seen) || (one === this.hand && (!one.friend?.at || !this.alone || one.comes || one.job)) || !one.friend.figure.inView) continue;
      const off = Math.abs(around(Math.atan2(spot[0] - at[0], spot[2] - at[2]) - yaw));
      if (off < 0.5 && !this.walled(one)) all.push({ one, id: one.person.id, away: true, far: far + off * 6 });
    }
    return all.sort((a, b) => a.far - b.far)[0] ?? null;
  }

  pointedOut() {
    const { sends: sent } = this, one = sent && this.clock < sent.till && this.who(sent.id), spot = one && (one.at ?? one.spot);
    if (!spot || (one === this.hand && !one.friend?.at) || (one !== this.hand && !one.here)) return null;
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
    if (g.path?.length > 1 && (flatFar(g.path[0], at) < 1.2 || flatFar(at, g.path[1]) < flatFar(...g.path))) g.path.shift();
    const spot = g.path ? (g.path[0] ?? at) : one && (one.at ?? one.spot), far = spot ? flatFar(spot, at) : 99, near = g.path ? 1 : Reaches;
    g.for -= dt;
    if ((far < near && !(g.path?.length > 1)) || g.for < 0 || v.ownWay || v.on || (!g.path && far > Seen * 1.5 && this.sends?.id !== g.id)) {
      v.walksOn(false);
      this.goesTo = null;
      if (g.then) far < near && g.then();
      else if (far < Near) this.begins(g.id);
      return;
    }
    g.stuck = g.was && flatFar(g.was, at) < 0.35 * dt ? (g.stuck ?? 0) + dt : Math.max(0, (g.stuck ?? 0) - dt * 0.4);
    g.was = [...at];
    const aside = g.stuck > 0.4 ? 1.35 * (Math.floor(g.for / 3) % 2 ? 1 : -1) : 0, on = Math.atan2(spot[0] - at[0], spot.at(-1) - at[2]) + aside;
    v.facesBy(at[0] + Math.sin(on) * 5, at[2] + Math.cos(on) * 5);
    v.walksOn();
  }

  turnsTo(dt) {
    const { look: l, voyage: v } = this, spot = l && this.hand.spot;
    if (!l || (l.for -= dt) < 0 || v.page.state.look || !spot) return void (this.look = null);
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
    const f = one === this.hand ? one.friend?.figure : one.v.figure;
    return f?.head ?? null;
  }

  draws() {
    const { voyage: v } = this, near = this.open(), head = near && this.head(near.one);
    let at = head && v.shownAt([head[0], head[1] + (this.lines[0]?.one === near.one ? -0.55 : HeadHigh), head[2]]);
    if (near?.out) at = this.edge(near.one) ?? at;
    if (at && at[0] < 1e8) {
      at = [Math.max(46, Math.min(innerWidth - 46, at[0])), Math.max(92, Math.min(innerHeight - 220, at[1]))];
      const ring = document.getElementById('ring'), other = ring?.classList.contains('on') && /translate\(([-\d.]+)px, ([-\d.]+)px/.exec(ring.style.transform);
      if (other && Math.hypot(other[1] - at[0], other[2] - at[1]) < 74) at = [at[0] + (at[0] > innerWidth / 2 ? -78 : 78), at[1]];
    } else at = null;
    this.markFor = at && { id: near.id, at, away: near.away };
    this.beside.marks(at, this.held ? 'gives' : 'meets', near?.away);
    const l = this.lines[0];
    if (l && this.clock > l.till) this.lines.shift();
    const h = l?.plain && this.head(l.one), spot = h && v.shownAt([h[0], h[1] + 0.35, h[2]]);
    this.beside.says(spot && spot[0] < 1e8 ? spot : null, l?.plain ? l.text : null);
  }

  pressed(t) {
    const m = this.markFor;
    if (!m) return false;
    const at = document.pointerLockElement ? [innerWidth / 2, innerHeight / 2] : [t.x, t.y];
    if (Math.hypot(at[0] - m.at[0], at[1] - m.at[1]) > (document.pointerLockElement ? 170 : 40)) return false;
    if (m.away) this.goesTo = { id: m.id, for: Walks };
    else if (this.held) this.given(m.id, this.held);
    else this.begins(m.id);
    return true;
  }

  tappedOn(x, y) {
    const { voyage: v } = this;
    if (this.meets || v.on === 'sea') return false;
    for (const near of [this.nearest(), v.on ? null : this.farther()]) {
      const f = near && (near.one === this.hand ? near.one.friend.figure : near.one.v.figure), [a, b] = f?.head ? [v.shownAt([f.head[0], f.head[1] + 0.25, f.head[2]]), v.shownAt(f.at)] : [];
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
    const fresh = !this.knows(id);
    if (this.sends?.id === id) this.sends = null;
    this.meets = { id, talk: [], topics: [], at: this.clock, still: this.clock };
    if (id === this.hand?.person.id && this.hand.job?.does === 'walk') this.hand.job = null;
    if (fresh) this.adds(id, 'met', '');
    this.asks(id, { why: 'spoken', fresh }, true);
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
    const one = this.who(m.id), far = one === this.hand ? one.far() : one.far(this.player);
    if (this.beside.writing || this.asking?.id === m.id) m.still = this.clock;
    const spot = one.at ?? one.spot, { state } = this.voyage.page;
    if (spot && this.clock - m.at < 1.4 && !this.voyage.ownWay && !state.look) this.regards(one, spot);
    if (!(far < Leaves) || this.voyage.on === 'sea' || this.voyage.works || this.clock - m.still > Rests) this.ends();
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
    this.meets = null;
    this.beside.shows(null);
  }

  chooses(o) {
    const m = this.meets;
    if (!m) return this.beside.shows(null);
    m.still = this.clock;
    this.log.push(['player', o.do, o.with, o.say]);
    m.talk.push([0, o.say]);
    if (o.do === 'leave') return this.ends();
    if (o.do === 'say') {
      const topics = [...m.topics];
      if (o.with) m.topics.push(o.with);
      return this.asks(m.id, { why: 'said', chose: { with: o.with, say: o.say }, topics }, true);
    }
    this.playerDoes(m.id, o);
  }

  typed(text) {
    const m = this.meets;
    if (!m) return;
    m.still = this.clock;
    m.talk.push([0, text]);
    this.log.push(['player', 'words', '', text]);
    this.beside.redraws();
    this.beside.waits(true);
    this.asks(m.id, { why: 'words', words: text }, true);
  }

  playerDoes(id, { do: does, with: thing }) {
    const { voyage: v } = this, asked = (what, more = {}) => this.asks(id, { why: 'happened', what, ...more }, true);
    if (does === 'give' && this.held) return this.given(id, this.held);
    if (does === 'come') return v.page.state.waves++, asked('asked come');
    if (does === 'stay') return asked('asked stay');
    if (does === 'row') return asked(thing === 'back' ? 'asked back' : 'asked steer');
    if (does === 'haul' && thing === 'mast') {
      if (v.mast) v.mast.walking = 45;
      return asked('asked mast');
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
    if (does === 'haul') {
      const l = v.ways?.thing;
      if (l && !l.has) Object.assign(l, { walking: 28, walksFor: 'takes' });
      return asked('asked line');
    }
    if (does === 'board') {
      this.goesTo = { path: this.wayAboard(), for: Walks, then: () => v.goesToHer() };
      asked('asked board');
      return this.ends();
    }
    if (does === 'sit') {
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
    if (thing === 'line') return Hook;
    if (thing === 'lantern') return Heap;
    if (thing === 'fire') return Fire;
    if (thing === 'saw') return Block;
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

  moment(id, p) {
    const { voyage: v, hand } = this, one = this.who(id), mine = one === hand, afloat = mine && !!hand.on, { place } = this, spot = one.at ?? one.spot ?? this.player, near = [], put = (t, at, far) => at && flatFar(at, spot) < far && near.push(t);
    if (!afloat && place === 'home') put('mast', v.mast?.ends[0], 60), put('dock', this.spotOf('dock'), 90);
    if (!afloat && place === 'caps' && v.ways?.thing) put('line', Hook, 150);
    if (!afloat && place === 'mountain' && v.ways?.thing) put('fire', Fire, 90);
    if (!afloat && place === 'salt' && v.ways?.thing) put('saw', Block, 90);
    if (v.pose) put('raft', [v.pose.at[0], v.pose.at[2]], 60);
    near.push('sea');
    if (!mine) near.push('seat');
    for (const other of [hand, ...this.souls.values()]) if (other !== one && !afloat) put(other.person.id, other.at ?? other.spot, 90);
    const t = v.page.state.t, seated = v.page.state.sat || Rest$.Seated(v.page.body().own.pose), count = this.counts.get(id) ?? 0, places = [...world.places.keys()].filter((k) => world.sails(k) && k !== place && (k !== 'cay' || place === 'home'));
    this.counts.set(id, count + 1);
    return {
      who: id, me: v.page.state.who, place, afloat, seen: afloat ? [...new Set([...(place === 'home' ? [] : ['home']), ...places])] : places, near, held: this.held, holds: mine && v.drift.of(hand.me)?.is === 2 ? nameOf(v.drift.of(hand.me).k) : null, sits: mine ? hand.sits : ['sit', 'floor'].includes(one.v.kind), comes: mine && hand.comes, steers: this.steers, busy: one.busy(), together: !!seated, sail: v.bare ? 'none' : v.sailDown ? 'down' : 'up',
      hour: v.morning?.light ? 'morning' : t < 0.35 ? 'day' : t < 1.2 ? 'evening' : 'night', rows: this.all.of(id), worn: this.all.worn[id] ?? 0, day: this.day, count, talk: this.meets?.id === id ? this.meets.talk.slice(-8) : [], topics: this.meets?.topics ?? [], hinted: !!this.hinted?.has(id), quiet: this.clock - this.saidAt > 55, laid: v.mast?.laid.length ?? 0, lit: (place === 'caps' && v.ways?.thing?.hung.length) || 0, to: afloat ? this.heads() : null, ...p,
    };
  }

  async asks(id, p, first = false) {
    if (this.asking) {
      if (first && !(this.next?.first && !this.meets)) this.next = { id, p, first };
      return;
    }
    const spoken = this.meets?.id === id && (Asks.test(p.what ?? '') || ['points', 'sits', 'granted'].includes(p.what)), told = this.moment(id, { spoken, ...p }), m = sound(told, world, Date.now()), own = this.who(id);
    if (!m || !own) return this.beside.waits(false);
    const asking = (this.asking = { id, at: this.clock, spoken: m.spoken }), tier = tierOf({ base: own.person.tier, spoken: m.spoken, aboard: m.comes || m.afloat });
    let answer = null;
    if (this.line?.minds && thinksNow(tier, { why: m.why, spoken: m.spoken, alone: document.hidden })) {
      own.over?.(own === this.hand ? own.friend : 'shading the eyes, standing', 'shading the eyes, standing');
      const said = await this.line.thinks(told, m.why === 'idle' ? 6000 : Within);
      answer = said && passes(said, { ...m, deals: undefined }, world);
      if (answer?.why) answer = null;
      if (answer) answer.by = said.tier;
    }
    answer ??= { ...passes(scripted.thinks(m), m, world), by: 'scripted' };
    if (this.asking !== asking) return;
    this.asking = null;
    if (this.meets?.id === id && answer.say) this.meets.at = this.clock;
    this.log.push([id, answer.by, m.why, m.what ?? '', answer.deed, answer.with, answer.say]);
    this.does(id, own, answer, m);
  }

  does(id, own, a, m) {
    const { voyage: v } = this, mine = own === this.hand, h = this.hand, spot = own.at ?? own.spot, spoken = this.meets?.id === id;
    if (!Deeds.includes(a.deed) || !spot) return;
    if (m.why === 'words' && a.deed === 'walk' && a.with === 'away') this.adds(id, 'rude', '');
    if (a.deed === 'point' || a.deed === 'look') {
      const yaw = a.with === 'you' ? own.toward(this.player) : this.bearing(a.with, spot);
      if (yaw !== null) a.deed === 'point' ? own.pointsAt(yaw) : own.looksAlong(yaw);
    }
    if (mine && a.deed === 'point' && m.why === 'words' && (m.comes || m.afloat) && world.sails(a.with) && a.with !== this.place) this.goesFor(a.with);
    const want = m.want && world.wantOf(id, m.want.id);
    if (want && ['point', 'look', 'walk'].includes(a.deed) && a.with === want.shows.split(' ')[1]) (this.hinted ??= new Set()).add(id);
    if (world.people.has(a.with)) this.sends = { id: a.with, till: this.clock + 90 };
    if (a.deed === 'take') this.takes(id, own, m.held);
    if (a.deed === 'give' && mine) v.drift.throws(h.me, v.row[0], v.row[2], v.me);
    if (a.deed === 'walk' && !(spoken && mine && a.with !== 'away')) this.walks(own, a.with, mine, spot);
    if (mine) {
      if (a.deed === 'haul') h.does(a.with);
      if (a.deed === 'come') Object.assign(h, { comes: true, sits: false });
      if (a.deed === 'stay') Object.assign(h, { comes: false, sits: true });
      if (a.deed === 'sit') h.sit();
      if (a.deed === 'row') h.does(a.with === 'oar' ? 'steer' : 'row', { to: this.heads() });
      if (a.deed === 'wait' && m.what === 'asked back') h.sit();
    }
    if (mine && m.what === 'granted' && world.wants(id, this.all.granted(id), this.day)?.kind === 'hung' && this.place === 'caps') this.leads = this.clock + 4;
    if (a.say) this.speaks(id, own, a.say, spoken);
    if (!spoken) return;
    this.meets.still = this.clock;
    if (a.deed === 'walk' && a.with === 'away') return this.ends();
    if (m.why === 'given' || m.spoken) this.beside.shows(a.offers.map((o) => ({ ...o, say: o.say || defaultLabel(o) })));
    else this.beside.waits(false);
  }

  takes(id, own, thing) {
    const { voyage: v } = this, mine = own === this.hand, who = mine && v.drift.of(own.me) ? own.me : v.me;
    if (who === v.me) v.drift.gives(v.me);
    else own.keeps = this.clock + 9;
    this.adds(id, 'gave', thing);
    this.grants((w) => w.kind === 'sea' && w.thing === thing, id);
    if (this.owes.get(id)) this.owes.delete(id);
    v.morning?.noise('takes');
  }

  walks(own, thing, mine, spot) {
    const away = thing === 'away', to = away ? [spot[0] - Math.sin(own.toward(this.player)) * 7, spot[2] - Math.cos(own.toward(this.player)) * 7] : this.spotOf(thing);
    if (!to) return;
    if (mine && ['raft', 'line'].includes(thing)) this.sends = { id: own.person.id, till: this.clock + 75 };
    if (mine) return own.does('walk', { at: to, near: away ? 0.6 : 1.4, faces: away ? null : to, stays: away ? 20 : thing === 'raft' ? 60 : thing === 'line' ? 75 : 12, looks: thing === 'raft' ? this.seaward() : null });
    if (own.person.walks) own.goes(to, 'hands on the hips, standing', 6);
    else own.looksAlong(own.toward(this.player) + Math.PI * 0.8, 9);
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
    const { id, own, text, till } = this.unseen;
    if (this.clock > till) this.unseen = null;
    else this.speaks(id, own, text, false);
  }

  speaks(id, own, text, spoken) {
    const now = this.clock, far = own === this.hand ? own.far() : own.far(this.player), seen = far < Hears;
    if (!spoken && now - this.saidAt < 6 && this.lines.length) return;
    if (!spoken && !own.friend?.figure.inView) return void (this.unseen = { id, own, text, till: this.unseen?.text === text ? this.unseen.till : now + 14 });
    this.unseen = null;
    this.saidAt = now;
    if (this.meets?.id === id) this.meets.talk.push([1, text]);
    const v = own.friend, talk = window.townTalk?.now, lasts = 1.8 + text.length * 0.07, stays = this.meets?.id === id ? 14 : 7;
    own.speaksFor = lasts;
    if (own === this.hand && v) this.hand.over(v, this.hand.sits || this.hand.on ? 'nodding, standing' : 'talking, standing');
    if (!v || far > 16) return;
    if (talk && v.figure.head) talk.freely(v, text, 0.05, own.person.name, seen, stays);
    if (seen) this.lines = [{ one: own, text, till: now + Math.max(lasts, stays), plain: !talk }];
  }

  gone() {
    this.beside.ends();
    this.hand?.isGone();
  }
}
