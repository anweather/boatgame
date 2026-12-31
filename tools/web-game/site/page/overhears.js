// Two of the game's own people talk with each other about what the players did, and whoever stands near may hear it: the one who has to walks over, they look at one another and not at the player, a line each in turn, and it ends when somebody speaks to either. Which talk it is is worked out in minds/overheard.js; with friends near, one page lets them talk and the others hear it.
import { factsOfAll, overheardNow } from './overheard.js';

const Within = 12, After = 9, Between = 50, Stands = 1.5, Gone = 26, Line = 2.1, Letter = 0.062;

export class Overhears {
  constructor(minds, all) {
    Object.assign(this, { minds, all, had: [], did: new Set(), now: null, clock: 0, nextAt: 12, since: new Map() });
  }

  one(id) {
    if (id !== 'beside') {
      const one = this.minds.who(id);
      return one && one.here !== false && (one.at ?? one.spot) ? one : null;
    }
    const { minds: m } = this, by = m.souls.get('blower'), life = m.voyage.here?.life;
    if (!by?.here || !life) return null;
    const v = life.all.filter((o) => o.last && !o.way && !o.child && !o.mind && o.kind !== 'swim' && Math.hypot(o.last[0] - by.at[0], o.last[2] - by.at[2]) < 13).sort((a, b) => Math.hypot(a.last[0] - by.at[0], a.last[2] - by.at[2]) - Math.hypot(b.last[0] - by.at[0], b.last[2] - by.at[2]))[0];
    return v ? { v, at: v.last, plain: true } : null;
  }

  at(id) {
    const one = this.one(id);
    return one && (one.at ?? one.spot);
  }

  facts() {
    const all = this.minds.world.people, facts = factsOfAll([...all.keys()].flatMap((k) => this.minds.all.granted(k).map((g) => `${k} ${g}`)), this.did);
    for (const f of facts) if (!this.since.has(f)) this.since.set(f, this.clock);
    return new Set([...facts].filter((f) => this.clock - this.since.get(f) > After));
  }

  free(id) {
    const one = this.one(id);
    return !!one && (one.plain || (!one.job && !one.on && !one.comes && !one.taken && one.mine !== false));
  }

  step(dt) {
    this.clock += dt;
    const { minds: m } = this;
    if (this.now) return this.goes(dt);
    if (this.clock < this.nextAt) return;
    this.nextAt = this.clock + 1;
    if (m.voyage.on || m.meets || m.asking || m.lines.length || m.voyage.thing?.held || m.hold.has || m.isComingTo()) return;
    const t = overheardNow(this.all, { place: m.place, facts: this.facts(), had: this.had, here: (id) => this.free(id) }), stays = t && this.at(t.two.find((id) => id !== t.goes));
    if (!t || (!t.two.some((id) => this.one(id)?.does) && this.isTheirs()) || !this.isSeen(t) || !(Math.hypot(stays[0] - m.player[0], stays.at(-1) - m.player[2]) < Within)) return;
    this.had.push(t.id);
    this.now = { t, i: 0, waits: 0, gone: 0, walks: false };
  }

  isSeen(t) {
    return t.two.some((id) => {
      const one = this.one(id);
      return (one?.v ?? one?.friend)?.figure?.inView;
    });
  }

  isTheirs() {
    const { voyage: v } = this.minds;
    return [...v.others.values()].some(({ said: s }) => !s.own && s.me && s.me < v.me && s.place === v.key && !s.on);
  }

  goes(dt) {
    const { now: n, minds: m } = this, { t } = n, [a, b] = t.two.map((id) => this.at(id)), over = () => {
      this.now = null;
      this.nextAt = this.clock + Between;
      for (const one of t.two.map((id) => this.one(id))) if (one?.job?.talks) one.does ? (one.job = null) : (one.job.for = 0);
    };
    n.gone += dt;
    if (!a || !b || m.meets || m.voyage.on || n.gone > 60) return over();
    const apart = Math.hypot(a[0] - b[0], a.at(-1) - b.at(-1));
    if (t.goes && apart > Stands + 1.2 && n.i === 0) {
      if (n.gone > Gone) return over();
      if (!n.walks) this.walks(t), (n.walks = true);
      return;
    }
    if ((n.waits -= dt) > 0) return;
    if (n.i >= t.say.length) return over();
    const [who, text] = t.say[n.i++], id = t.two[who];
    n.waits = Line + text.length * Letter;
    this.looks(t);
    m.saysAloud(id, this.one(id), text);
  }

  walks(t) {
    const one = this.one(t.goes), to = this.at(t.two.find((id) => id !== t.goes)), from = this.at(t.goes), l = Math.hypot(from[0] - to[0], from.at(-1) - to.at(-1)) || 1, at = [to[0] + ((from[0] - to[0]) / l) * Stands, to.at(-1) + ((from.at(-1) - to.at(-1)) / l) * Stands];
    if (one.does) one.does('walk', { at, near: 0.6, faces: [to[0], to.at(-1)], looks: null, stays: 26, talks: true });
    else one.goes(at, 'listening, standing', 30, () => {}, { quick: 1.2, faces: [to[0], to.at(-1)], does: 'talks', talks: true });
  }

  looks(t) {
    const [a, b] = t.two.map((id) => this.one(id));
    for (const [one, other] of [[a, b], [b, a]]) if (one?.looksAlong) one.looksAlong(one.toward(other.at ?? other.spot), 7);
  }
}
