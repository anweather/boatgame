// The talk of the evening, the same whatever way it is shown: each circle says one of its talks a line at a time, rests, and says the next; and one's own talk with somebody, opened by a raised hand. Plain sums over a clock handed in, so that the page and the count step the very same talk.
export const Rests = [30, 55], Between = 0.75, Sees = 4, Reaches = 5, Hails = 12, Leaves = 5.5, SeesWithin = 0.16, MeansWithin = 0.5;
const Notices = 0.35, HandAfter = 0.22, Hello = 0.75, Follows = 1.7, LooksOff = 3.2, OwnMost = 3;

export function luck(a, b = 0, c = 0) {
  let h = Math.imul(a + 1, 374761393) ^ Math.imul(b + 7, 668265263) ^ Math.imul(c + 13, 1442695041);
  h = Math.imul(h ^ (h >>> 13), 1274126177);
  return ((h ^ (h >>> 16)) >>> 0) / 4294967296;
}

export const turnTo = (from, to) => ((((to - from + Math.PI) % (Math.PI * 2)) + Math.PI * 2) % (Math.PI * 2)) - Math.PI;

export function aimOf(p, me) {
  const d = p.head.map((v, i) => v - me.eye[i]), flat = Math.hypot(d[0], d[2]), far = Math.hypot(...d), way = [Math.sin(me.yaw) * Math.cos(me.pitch), Math.sin(me.pitch), Math.cos(me.yaw) * Math.cos(me.pitch)];
  return { flat, off: Math.acos(Math.max(-1, Math.min(1, (d[0] * way[0] + d[1] * way[1] + d[2] * way[2]) / Math.max(1e-6, far)))), aside: Math.abs(turnTo(me.yaw, Math.atan2(d[0], d[2]))) };
}

export function lookedAt(people, me, within, wide) {
  let best = null, least = Infinity;
  for (const p of people) {
    const { flat, off } = aimOf(p, me);
    if (flat > within || off > wide + 0.12 / Math.max(flat, 0.5)) continue;
    const score = off + flat * 0.02;
    if (score < least) [best, least] = [p, score];
  }
  return best;
}

export function meant(people, me, within = Reaches) {
  let best = null, least = Infinity;
  for (const p of people) {
    const { flat, aside } = aimOf(p, me), wide = flat < 1.8 ? 0.75 : MeansWithin;
    if (flat > within || aside > wide) continue;
    const score = aside * 2.5 + flat * 0.08;
    if (score < least) [best, least] = [p, score];
  }
  return best;
}

export class Round {
  constructor({ people, circles, answers, lasts, begins = [2, 8, 12.5] }) {
    Object.assign(this, { people, answers, lasts, now: 0, said: 0, mine: null, lines: [], hears: null });
    this.by = Object.fromEntries(people.map((p) => [p.name, p]));
    this.circles = circles.map((c, i) => ({ ...c, i, talk: 0, at: 0, line: null, next: begins[i] ?? 5 }));
    for (const c of this.circles) for (const name of c.who) this.by[name].circle = c;
    for (const p of people) Object.assign(p, { looked: 0, sees: null, seenAt: -99, hails: -99, minds: false });
  }

  begin(who, text, to, circle = null) {
    const made = this.lasts(text, who), line = { id: this.said++, who, text, to, circle, from: this.now, ...made, cut: null };
    this.lines.push(line);
    this.hears?.(line);
    return line;
  }

  ends(line) {
    return line.cut ?? line.from + line.seconds;
  }

  gives(line, lasts) {
    const next = this.lines.find((l) => l.id > line.id && l.circle === line.circle && (l.to === 'me') === (line.to === 'me'));
    return Math.min(this.ends(line) + lasts, next ? Math.max(this.ends(line), next.from + 0.1) : Infinity);
  }

  over(line) {
    return !line || this.now >= this.ends(line);
  }

  speaking(who) {
    return this.lines.find((l) => l.who === who && !this.over(l) && this.now >= l.from) ?? null;
  }

  cuts(line) {
    if (line && !this.over(line)) line.cut = this.now;
  }

  step(dt, me) {
    this.now += dt;
    this.lines = this.lines.filter((l) => this.now < this.ends(l) + 4);
    this.notices(dt, me);
    this.hand(dt, me);
    if (this.mine) this.answers_(me);
    for (const c of this.circles) this.goesOn(c);
  }

  goesOn(c) {
    const taken = this.mine && c.who.includes(this.mine.who.name);
    if (taken) {
      if (c.line && c.line.who === this.mine.who && !this.over(c.line)) {
        this.cuts(c.line);
        c.at--;
      }
      c.next = Math.max(c.next, this.now + 2.2);
      return;
    }
    if (this.now < c.next || !this.over(c.line)) return;
    const talk = c.talks[c.talk % c.talks.length];
    if (c.at >= talk.length) {
      c.at = 0;
      c.talk++;
      c.line = null;
      c.next = this.now + Rests[0] + (Rests[1] - Rests[0]) * luck(c.i, c.talk, 5);
      return;
    }
    const [name, text] = talk[c.at++], to = this.by[c.who.find((n) => n !== name)];
    c.line = this.begin(this.by[name], text, talk[c.at - 2] ? this.by[talk[c.at - 2][0]] : to, c);
    c.next = this.ends(c.line) + Between;
  }

  notices(dt, me) {
    const at = lookedAt(this.people, me, Sees, SeesWithin);
    this.at = lookedAt(this.people, me, 12, SeesWithin);
    this.atFor = this.at === this.atWas ? (this.atFor ?? 0) + dt : 0;
    this.atWas = this.at;
    for (const p of this.people) {
      p.looked = p === at ? p.looked + dt : 0;
      if (p.looked >= Notices) {
        if (this.now - p.seenAt > 8) p.sees = this.now;
        p.seenAt = this.now;
      }
      p.minds = this.now - p.seenAt < 1.4;
    }
  }

  hand(dt, me) {
    this.handFor = me.hand ? (this.handFor ?? 0) + dt : 0;
    if (!me.hand) this.handUsed = false;
    if (this.handUsed || this.handFor < HandAfter) return;
    this.handUsed = true;
    const who = this.mine && aimOf(this.mine.who, me).flat < Leaves && aimOf(this.mine.who, me).aside < 0.9 ? this.mine.who : this.at && aimOf(this.at, me).flat < Reaches ? this.at : meant(this.people, me);
    if (!who) {
      const far = meant(this.people, me, Hails);
      if (far) far.hails = this.now;
      return;
    }
    if (this.mine?.who === who) {
      if (!this.mine.parts) this.mine.asked = true;
      return;
    }
    this.lets();
    who.hails = this.now;
    this.mine = { who, from: this.now, line: null, count: 0, offFor: 0, next: this.now + Hello, asked: true };
  }

  lets() {
    if (!this.mine) return;
    this.cuts(this.mine.line);
    this.mine = null;
  }

  answers_(me) {
    const m = this.mine, { flat, aside } = aimOf(m.who, me), says = this.answers[m.who.name];
    m.offFor = aside > 0.9 || flat > Leaves ? m.offFor + (this.now - (m.was ?? this.now)) : 0;
    m.was = this.now;
    if (!this.over(m.line)) {
      m.next = this.ends(m.line) + Follows;
      return;
    }
    if (m.parts) return void (this.mine = null);
    if (flat > Leaves || m.offFor > LooksOff) {
      if (says.bye && m.count && flat < Hails) {
        m.parts = true;
        m.line = this.begin(m.who, says.bye, 'me');
      } else this.mine = null;
      return;
    }
    if (m.count > 1 && !m.asked && this.now > m.next + 9) return void (this.mine = null);
    if (this.now < m.next || m.count > 1 && !m.asked) return;
    if (m.count > OwnMost) return void (this.mine = null);
    const text = m.count === 0 ? says.hello : says.own[(m.count - 1) % says.own.length];
    if (m.count > 0 && m.count > says.own.length) {
      m.parts = true;
      m.line = says.bye ? this.begin(m.who, says.bye, 'me') : null;
      return;
    }
    m.line = this.begin(m.who, text, 'me');
    m.count++;
    m.asked = false;
  }
}
