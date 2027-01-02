// Who keeps the game's own people when several play: one page moves each of them for all, and the others show them where it says they are. Whoever takes one along keeps them; one who is left where nobody of their page is goes to a page that is there; and when a keeper is not heard of, the next takes them up as they stood, by the same rule on every page. Besides that it carries what one of them says to a player to the others near by, whom it was said to if somebody was talking with them, what a player asks of one whom another keeps, and whom somebody is walking up to, so that he waits for them whoever keeps him, but no longer than a while (Patience). Who is out on an errand is kept by nobody: the clock says where he is (errands.js). It knows nothing of what they want.
import { cutTo, Short } from './deeds.js';
import { LineLong, packed, Told, unpacked } from './folk.js';

export const Quiet = 3.6, Listens = 3, Apart = 1, Patience = 12;
export const beats = (a, b) => a.term - b.term || a.age - b.age || b.me - a.me;

export function heirOf(state, all) {
  const near = (o) => (state.raft ? (o.on === 'raft' && o.raft === state.raft ? 0 : 1) : o.on !== 'raft' && o.place === state.place ? 0 : 1);
  return [...all].sort((a, b) => near(a) - near(b) || a.me - b.me)[0] ?? null;
}

export class Keeping {
  constructor(voyage, hands, places) {
    Object.assign(this, { voyage, hands, places, clock: 0, heardAs: new Map(), events: [], asks: null, n: 1 + Math.floor(Math.random() * 1e6), talkers: [], comers: new Map(), onSaid: () => {}, onAsked: () => {} });
  }

  others() {
    const now = performance.now() / 1000, out = [];
    for (const [peer, { said: s, at }] of this.voyage.others) if (!s.own && s.me && now - at < Quiet) out.push({ peer, me: s.me, on: s.on ?? null, raft: s.raft ?? 0, place: s.place ?? null, folk: s.folk ?? null });
    return out;
  }

  get own() {
    const { voyage: v } = this;
    return { me: v.me, on: v.on, raft: v.touched ? v.raft : 0, place: v.key };
  }

  step(dt) {
    this.clock += dt;
    const all = this.others(), here = [this.own, ...all];
    this.talkers = all.filter((o) => o.folk?.m);
    this.comers = new Map(all.filter((o) => o.folk?.c).map((o) => [o.peer, { id: o.folk.c, since: this.comers.get(o.peer)?.id === o.folk.c ? this.comers.get(o.peer).since : this.clock }]));
    for (const h of this.hands) if (!h.out) this.settles(h, dt, all, here);
    for (const o of all) if (o.folk) this.hears(o);
  }

  settles(h, dt, all, here) {
    const told = all.flatMap((o) => (o.folk?.h ?? []).filter((r) => r[0] === h.is).map((r) => ({ ...unpacked(r), me: o.me, by: o }))).sort((a, b) => beats(b, a))[0] ?? null;
    if (h.mine) {
      h.age += dt;
      if (told && beats(told, { term: h.term, age: h.age, me: this.voyage.me }) > 0) h.isTold(told);
      return;
    }
    if (told) {
      h.isTold(told);
      if (told.with === this.voyage.me) return h.keeps(told.term + 1, this.voyage.me);
      const gone = told.raft === 0 && told.with !== told.me && (told.by.on === 'raft' || told.by.place !== this.places(told.place));
      this.left = gone && !this.voyage.on && this.voyage.key === this.places(told.place) ? (this.left ?? 0) + dt : 0;
      if (this.left > Apart && heirOf({ ...told, place: this.places(told.place) }, here)?.me === this.voyage.me) h.keeps(told.term + 1, 0);
      return;
    }
    if (h.heard) {
      const { heard } = h;
      if (heirOf({ ...heard, place: this.places(heard.place) }, here)?.me === this.voyage.me) h.keeps(heard.term + 1, heard.with && heard.raft && this.beside(h) ? this.voyage.me : heard.with);
      return;
    }
    if (this.clock > (this.voyage.page.together.lobby.size || all.length ? Listens : 0)) h.keeps(1, 0);
  }

  beside(h) {
    const { voyage: v } = this;
    return h.on ? v.on === 'raft' && h.raft === v.raft : h.far() < 30;
  }

  tells(meets, comes = null) {
    const h = this.hands.filter((o) => o.mine && o.ready && !o.out).map((o) => packed(o.state()));
    return { h, ...(meets ? { m: meets } : {}), ...(comes ? { c: comes } : {}), ...(this.events.length ? { e: this.events } : {}), ...(this.long ? { l: this.long } : {}), ...(this.asks ? { o: this.asks } : {}) };
  }

  says(id, deed, thing, yaw, text) {
    const isLong = text.length > LineLong;
    this.events = [...this.events, [++this.n, id, deed, thing, Math.round((yaw ?? 0) * 1000), isLong ? cutTo(text, Short) : text]].slice(-Told);
    if (isLong) this.long = [this.n, text];
    else if (this.long && !this.events.some(([n]) => n === this.long[0])) this.long = null;
    this.voyage.told_ = -9;
  }

  begs(id, deed, thing) {
    this.asks = [++this.n, id, deed, thing];
    this.voyage.told_ = -9;
  }

  talkersTo(id) {
    return this.talkers.filter((o) => o.folk.m === id).map((o) => o.peer);
  }

  comersTo(id) {
    return [...this.comers].filter(([, c]) => c.id === id && this.clock - c.since < Patience).map(([peer]) => peer);
  }

  hears({ me, peer, folk }) {
    const e = folk.e ?? [], was = this.heardAs.get(me);
    this.heardAs.set(me, { said: Math.max(was?.said ?? 0, ...e.map((x) => x[0]), 0), asked: folk.o?.[0] ?? was?.asked ?? 0 });
    if (!was) return;
    for (const x of e) if (x[0] > was.said) this.onSaid(me, { id: x[1], deed: x[2], with: x[3], yaw: x[4] / 1000, say: folk.l?.[0] === x[0] ? folk.l[1] : x[5], to: folk.m === x[1] ? peer : null });
    if (folk.o && folk.o[0] !== was.asked) this.onAsked(me, { id: folk.o[1], deed: folk.o[2], with: folk.o[3] });
  }
}
