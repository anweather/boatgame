// The way down and back as a list of legs (score.json): where one is at a moment, gliding from leg to leg, and what is met there; laid into the sounds (under.js) a little ahead of the clock.
const Glide = ['depth', 'hour', 'reef', 'run', 'grotto', 'rain', 'sea'], Usual = { sea: 1 }, Tick = 0.1;

export class Sink {
  constructor(score) {
    let begins = 0;
    this.legs = score.legs.map((l) => {
      const leg = { ...l, begins, ends: begins + l.takes };
      begins = leg.ends;
      return leg;
    });
    this.long = begins;
    this.strokes = this.legs.flatMap((l) => (l.strokes ?? []).map((s) => ({ ...s, t: l.begins + s.at })));
    this.laid = 0;
    this.stroke = 0;
  }

  legAt(t) {
    return this.legs.find((l) => t < l.ends) ?? this.legs.at(-1);
  }

  place(t) {
    const l = this.legAt(t), was = this.legs[this.legs.indexOf(l) - 1] ?? l, s = Math.min(1, Math.max(0, (t - l.begins) / l.takes)), value = (o, k) => o[k] ?? Usual[k] ?? 0, p = Object.fromEntries(Glide.map((k) => [k, value(was, k) + (value(l, k) - value(was, k)) * s]));
    p.dry = l.dry ?? null;
    p.still = Boolean(l.still);
    if (l.dry) p.depth = l.depth;
    const hull = (was.hull ?? 0) + ((l.hull ?? 0) - (was.hull ?? 0)) * s;
    if (hull > 0.05 && !l.dry) p.hull = hull;
    if (l.pens) p.pens = { metres: (was.pens?.metres ?? 26) + (l.pens.metres - (was.pens?.metres ?? 26)) * s, side: l.pens.side };
    p.hums = this.legs.flatMap((o) => (o.hums ?? []).filter((h) => t >= o.begins + h.at && t < o.begins + h.at + (this.longs?.[h.clip] ?? 8)).map((h) => {
      const left = Math.max(0, t - o.ends), along = Math.min(1, (t - o.begins - h.at) / (o.takes - h.at));
      return { key: `${o.name}:${h.clip}:${h.at}`, ...h, gone: t - o.begins - h.at, metres: h.metres + ((h.to ?? h.metres) - h.metres) * along + left * 1.5 };
    }));
    return p;
  }

  begin(sounds, zero, from = 0) {
    this.sounds = sounds;
    this.zero = zero - from;
    this.laid = from;
    this.longs = Object.fromEntries(Object.entries(sounds.clips).filter(([, c]) => c.takes).map(([n, c]) => [n, c.takes[0][1]]));
    this.stroke = this.strokes.findIndex((s) => s.t >= from);
    if (this.stroke < 0) this.stroke = this.strokes.length;
  }

  lay(until) {
    const end = Math.min(until, this.long);
    for (; this.laid < end; this.laid += Tick) {
      this.sounds.step(this.zero + this.laid, this.place(this.laid));
      for (; this.stroke < this.strokes.length && this.strokes[this.stroke].t <= this.laid; this.stroke++) {
        const s = this.strokes[this.stroke];
        if (s.clip === 'voices') this.sounds.says(this.zero + s.t, 'voices', s.take, s.side, s.loud);
        else this.sounds.once(s.clip, this.zero + s.t, s.loud, { hz: s.hz ?? 0, side: s.side ?? 0, take: s.take ?? 0 });
      }
    }
  }
}
