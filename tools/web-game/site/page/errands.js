// Somebody of the game's own out on an errand, as a page shows it: no page moves him while he is out. The server (or, where there is none, this page for itself: outings.js) keeps only the steps and their times; here the place at this moment follows from the clock (errand.js), a body of the walk's own goes beside it over steps and planks, and he is drawn as if another page had told of him. When he is back whoever sent him has him come up and tell it. Here too: what the tide laid on the shore and what he carries, drawn where it is; the one line under the thumb while he is out, which calls him back; and the lines he sings on the way.
import { Drift } from './drift.js';
import { Ways, whereIs } from './errand.js';
import { Gestures } from './folk.js';
import { piecesOf } from './lies.js';
import { Outings, seenOf } from './outings.js';
import { Says } from './says.js';
import { flatFar, Walker } from './walker.js';

const Town = 'home-village', Seen = 60, Jumps = 4, Ahead = 0.3, Each = 0.09, Acts = 3.4, Comes = 26, Near = 1.8, Lost = 15, Shelf = 'errands', Looks = { driftwood: 1, coconut: 0 }, Own = { driftwood: [4, 1], coconut: [3, 0, 5, 2] };
const stored = (v) => {
  try {
    if (v) localStorage.setItem(Shelf, JSON.stringify(v));
    return JSON.parse(localStorage.getItem(Shelf) ?? 'null');
  } catch {
    return null;
  }
};

export class Errands {
  constructor(minds, data) {
    Object.assign(this, { minds, data, voyage: minds.voyage, ways: new Ways(data), is: null, off: 0, peer: null, tale: null, lies: [], holds: null, own: null, heard: null, walker: null, madeAt: -9, sang: 0, clock: 0 });
    this.line_ = Object.assign(document.createElement('button'), { id: 'errand', type: 'button' });
    this.line_.addEventListener('click', () => this.callsBack());
    document.body.append(this.line_);
  }

  get now() {
    return Date.now() + this.off;
  }

  get hand() {
    return this.minds.hand;
  }

  get isOut() {
    return !!this.is;
  }

  get isMine() {
    return !!this.is?.mine;
  }

  listens() {
    const { line } = this.minds;
    if (this.heard === line || !line?.onErrand) return;
    this.heard = line;
    line.onErrand((word) => this.hears(word));
  }

  hears({ now, errand, by, tale, holds, lies, rests }) {
    const was = this.is;
    Object.assign(this, { off: now - Date.now(), is: errand, peer: by, tale, holds, lies: lies.map(([thing, spot, ...at]) => ({ thing, spot, at })) });
    if (was && !errand) this.landsAt(was, rests);
  }

  get alone() {
    return !this.minds.line?.errand;
  }

  so() {
    const { minds } = this;
    return { lit: this.voyage.ways?.hung?.length ?? 0, isHere: (who) => who !== 'kas' || (!!minds.kas && !minds.kas.on && !minds.kas.with && minds.kas.home === 'home'), isThere: () => !this.voyage.on && this.voyage.key === Town, wants: (who) => minds.wantNow(who)?.id ?? null, cameIn: () => null };
  }

  keepsAlone() {
    if (!this.alone) return;
    this.own ??= Object.assign(new Outings(this.data), { world: { code: 'alone', fetched: [], ...stored() } });
    const { own } = this, { world } = own;
    if (!world.errand && !world.tales && this.clock < (this.looksAt ?? 0)) return;
    this.looksAt = this.clock + 2;
    const was = world.errand?.steps.length, had = !!world.errand;
    own.looks(world, this.so(), Date.now());
    if (had || world.errand) this.hearsOwn(had !== !!world.errand || was !== world.errand?.steps.length);
    else this.lies = piecesOf(world, Date.now(), this.data);
  }

  hearsOwn(changed) {
    const { own: { world } } = this, now = Date.now(), held = world.fetched.filter((f) => f.is === 'held');
    if (!changed) return;
    stored(world);
    this.hears({ now, errand: seenOf(world, ''), by: null, tale: world.tales?.[''] ?? null, holds: held.length ? [held[0].thing, held.length] : null, rests: world.rests, lies: piecesOf(world, now, this.data).map(({ thing, spot, at }) => [thing, spot, ...at]) });
  }

  async sends(o, p = null) {
    const start = this.hand.spot, at = start ? [start[0], start[2]] : this.ways.at.get('seat');
    if (!this.alone) return this.minds.line.sends({ ...o, at }, p);
    const e = this.own?.begins(this.own.world, { who: 'rar', by: '', start: at, ...o }, Date.now());
    if (e) this.hearsOwn(true);
    return e ? { n: e.n } : { no: 'out' };
  }

  callsBack() {
    if (!this.isMine) return;
    this.called = this.clock;
    if (!this.alone) this.minds.line.callsBack();
    else if (this.own.back(this.own.world, '', Date.now())) this.hearsOwn(true);
  }

  isTold(tale, gave) {
    this.tale = null;
    if (!this.alone) return this.minds.line.isTold(tale.n, gave);
    this.own.isTold(this.own.world, '', tale.n, gave, Date.now());
    this.hearsOwn(true);
  }

  step(dt) {
    this.clock += dt;
    this.listens();
    this.keepsAlone();
    const { hand, minds } = this;
    hand.out = this.isOut;
    if (this.isOut) this.moves(dt, hand);
    else this.walker = null;
    this.shows();
    if (this.telling && this.clock - this.toldAt > Lost && !minds.asking && !minds.next) this.telling = null;
    this.comesToTell();
  }

  there() {
    const { player, voyage: { page } } = this.minds;
    return this.voyage.key === Town ? this.ways.towards([player[0], player.at(-1)], page.state.yaw) : null;
  }

  outFor(place) {
    const s = this.is?.steps.at(-1), { goal } = this.is ?? {};
    if (!goal || place !== 'home') return null;
    return { does: goal.does, thing: goal.thing, tool: s?.tool ?? '', at: s?.at ?? '', by: this.isMine ? 'you' : this.peer ? 'there' : 'gone', name: this.voyage.page.together.friends.get(this.peer)?.called };
  }

  hasTaleOf(id) {
    return !!this.tale && !this.isOut && !this.telling && id === this.hand?.person.id;
  }

  at() {
    return whereIs({ ...this.is }, this.now, this.ways);
  }

  moves(dt, hand) {
    const is = this.at(), { place } = hand, { voyage: v } = this, there = v.key === Town && !!place;
    if (hand.on || hand.home !== 'home' || hand.key !== Town) Object.assign(hand, { on: null, raft: 0, home: 'home', key: Town });
    if (!there) this.walker = null;
    else this.walks(dt, place, is);
    if (this.clock - this.madeAt < Each && hand.heard?.me === 'clock') return;
    this.madeAt = this.clock;
    const w = this.walker, act = is.does ? [this.is.nth * 100 + Math.floor(is.for / Acts) + 1, Gestures.indexOf(is.does)] : (hand.heard?.me === 'clock' ? hand.heard.act : [hand.act?.[0] ?? 0, 0]);
    hand.isTold({ me: 'clock', is: 0, term: hand.term, age: 0, s: performance.now() / 1000, place: 0, home: 0, raft: 0, at: w ? [...w.at] : [is.at[0], 1, is.at[1]], yaw: w ? w.yaw : (is.yaw ?? 0), sits: false, with: 0, who: hand.who, band: hand.bandOf ?? -1, waves: hand.waves, pulls: 0, job: null, to: 0, hauls: false, lamp: 0, strokes: hand.strokes, ducks: false, steers: false, rows: null, points: [hand.points?.n ?? 0, 0], act, mast: null, saw: [0, hand.sawn, 0] });
    this.sings(is);
  }

  walks(dt, place, is) {
    const at3 = [is.at[0], 0, is.at[1]];
    if (this.walker?.place !== place || flatFar(this.walker.at, at3) > Jumps) {
      this.walker = new Walker(place, is.at, is.yaw ?? this.walker?.yaw ?? 1.9);
      return;
    }
    const w = this.walker, goal = whereIs({ ...this.is }, this.now + Ahead * 1000, this.ways).at, far = flatFar(w.at, goal), talks = this.minds.talkerTo(this.hand.person.id);
    if (is.walks || far > 0.25) return void w.walks(goal, Math.min(2.6, far / Ahead), dt, 0.06);
    w.stands(dt);
    w.turns(talks ? Math.atan2(talks[0] - w.at[0], talks.at(-1) - w.at[2]) : (is.yaw ?? w.yaw), dt, 4);
  }

  landsAt({ mine }, rests) {
    const { hand } = this, [x, z] = rests ?? this.ways.at.get('seat'), stood = this.walker?.at ?? hand.heard?.at, at = stood && flatFar(stood, [x, z]) < Jumps ? stood : [x, 1, z], yaw = this.walker?.yaw ?? 1.9;
    hand.out = false;
    this.walker = null;
    if (!hand.heard) return;
    Object.assign(hand.heard, { me: 0, at: [...at], yaw, sits: false, job: null, with: 0 });
    if (mine) hand.keeps(hand.term + 2, 0);
  }

  sings({ walks, tool }) {
    const { hand, minds } = this, n = this.is.nth, line = this.data.lines?.sings;
    if (!walks || !line || this.is.soft || tool === 'back' || this.sang === `${this.is.n} ${n}` || minds.meets || minds.asking || !hand.friend?.figure.inView || hand.far() > 14) return;
    this.sang = `${this.is.n} ${n}`;
    minds.saysOn(hand, line[(this.is.n + n) % line.length]);
  }

  words() {
    const { is } = this, s = is?.steps.at(-1), spot = (k) => this.data.says[k] ?? '';
    if (!is) return '';
    if (is.why === 'called' || ['back', 'tell'].includes(s?.tool) || this.called > this.clock - 3) return Says.errandBack(this.hand.person.name);
    if (s?.tool === 'ask') return Says.errandAsks(this.hand.person.name, this.minds.world.called(s.with));
    return Says.errandOff(this.hand.person.name, spot(s?.tool === 'go' && s.with !== 'told' ? s.with : (s?.at || is.goal.thing)) || spot('about'));
  }

  shows() {
    const { minds } = this, on = this.isMine && !this.voyage.on && !minds.meets && !minds.beside.writing && !document.getElementById('panel')?.classList.contains('on'), text = on ? this.words() : '';
    if (this.said_ === text) return;
    this.said_ = text;
    this.line_.textContent = text;
    this.line_.classList.toggle('on', !!text);
  }

  comesToTell() {
    const { tale, hand, minds, voyage: v } = this;
    if (!tale || this.isOut || this.telling || !hand.here || v.on || minds.meets || minds.asking || hand.taken || this.clock < (this.triesAt ?? 0)) return;
    const far = hand.far();
    if (!(far < Comes) || v.thing?.held || v.climb) return;
    if (!hand.mine) return hand.keeps(hand.term + 1, 0);
    if (far < Near + 0.9) return this.tells();
    if (hand.job?.tells) return;
    hand.does('walk', { tells: true, near: Near, stays: 12, to: () => minds.before(), then: () => this.tells() });
    this.triesAt = this.clock + 1;
  }

  tells() {
    const { tale, hand, minds } = this;
    if (!tale || this.telling || minds.meets) return;
    Object.assign(this, { telling: tale, toldAt: this.clock });
    hand.lets();
    minds.hearsTale(hand.person.id, tale);
  }

  toldIt(said) {
    const { telling: tale, hand, voyage: v, minds } = this;
    this.telling = null;
    if (!said || !tale) return void (this.triesAt = this.clock + 6);
    const thing = tale.has?.[0], gives = !!thing && v.touched && !minds.held && !v.drift.of(v.me) && !v.drift.of(hand.me), k = gives ? Own[thing].find((i) => !v.drift.all.has(i) || v.drift.all.get(i).is === 0) : undefined;
    if (k !== undefined) {
      v.drift.sets(k, 2, hand.me);
      v.drift.throws(hand.me, v.row[0], v.row[2], v.me);
    }
    this.isTold(tale, k !== undefined);
  }

  lays(loose, eye) {
    const { hand } = this, y = (at) => this.minds.hold.high(at), put = (thing, at, i) => loose.push(...Drift.limbs(Looks[thing] + (i % 2) * 3, at, 0).map(([a, b, w, tint, ...more]) => [a, b, w, tint, ...more]));
    if (!hand || this.voyage.key !== Town) return;
    this.lies.forEach(({ thing, at }, i) => Math.hypot(at[0] - eye[0], at[1] - eye[2]) < Seen && put(thing, [at[0], y(at) + 0.07, at[1]], i));
    const f = hand.friend?.figure, has = this.is?.holds ? [this.is.holds.thing, this.is.holds.n] : this.holds;
    if (!has || !f?.at || hand.far() > Seen) return;
    for (let i = 0; i < Math.min(2, has[1]); i++) put(has[0], [f.at[0] + Math.sin(f.yaw) * 0.34, f.at[1] + 1.02 + i * 0.1, f.at[2] + Math.cos(f.yaw) * 0.34], i);
  }

  ends() {
    this.line_.remove();
  }
}
