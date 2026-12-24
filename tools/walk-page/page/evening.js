// The evening that goes to its end by itself, where a place has one (facts.sets): how many seconds of it have gone, what the hour is then, which house has lit its lamps, and what is sung. It runs on from the moment one came, or from where a hand set the hour; friends say how far on theirs is and the one further on is believed, so that all of them see the same at the same moment, whatever their own clocks say. An hour before its beginning stands still.
const clamp = (v, lo = 0, hi = 1) => Math.max(lo, Math.min(hi, v));
export const Apart = 0.35;

export function hourIn(sets, gone) {
  const m = sets.marks;
  if (gone <= 0) return Math.max(0, m[0][1] + gone / 100);
  for (let i = 1; i < m.length; i++) if (gone < m[i][0]) return m[i - 1][1] + ((m[i][1] - m[i - 1][1]) * (gone - m[i - 1][0])) / (m[i][0] - m[i - 1][0]);
  return m.at(-1)[1];
}

export function goneAt(sets, hour) {
  const m = sets.marks;
  if (hour < m[0][1]) return (hour - m[0][1]) * 100;
  for (let i = 1; i < m.length; i++) if (hour < m[i][1]) return m[i - 1][0] + ((m[i][0] - m[i - 1][0]) * (hour - m[i - 1][1])) / (m[i][1] - m[i - 1][1]);
  return m.at(-1)[0];
}

export class Evening {
  constructor(sets, now) {
    Object.assign(this, { sets, from: now, set: 0, turn: 0, jumps: 0 });
  }

  gone(now) {
    return this.set < 0 ? this.set : this.set + now - this.from;
  }

  passes(more) {
    if (this.set >= 0) this.set += more;
  }

  hour(now) {
    return hourIn(this.sets, this.gone(now));
  }

  turned(hour, now) {
    Object.assign(this, { set: goneAt(this.sets, hour), from: now, turn: this.turn + 1, jumps: this.jumps + 1 });
  }

  told(now) {
    return [Math.round(this.gone(now) * 100) / 100, this.turn];
  }

  heard([gone, turn], now) {
    const mine = this.gone(now);
    if (turn < this.turn || (turn === this.turn && gone < mine + (gone < 0 ? 1e-3 : Apart))) return false;
    Object.assign(this, { set: gone, from: now, turn, jumps: this.jumps + 1 });
    return true;
  }
}

export function kindledIn(sets, house, many, gone) {
  const [from, to] = sets.kindled;
  return gone >= from + ((to - from) * house) / Math.max(1, many - 1);
}

export function sungAt(song, joins, t) {
  const n = song.notes.find((o) => o[2] >= joins && t >= o[0] && t < o[0] + o[1]);
  if (!n) return 0;
  const u = (t - n[0]) / n[1], opens = clamp((t - n[0]) / 0.09) * clamp((n[0] + n[1] - t) / 0.14);
  return opens * n[3] * (0.85 + 0.15 * Math.sin(u * Math.PI));
}
