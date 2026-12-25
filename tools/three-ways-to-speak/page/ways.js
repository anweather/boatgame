// What each of the four ways lets one read of a line, as plain sums over where one stands and looks: nothing, the murmur alone, or words and how many of them; how large letters are; and how a line is parted for the way that lets one overhear. The drawing (drawn.js) and the count (count.mjs) both ask here.
import { aimOf, luck } from './round.js';

export const Ways = ['today', 'by the mouth', 'at the foot', 'overheard'];
export const OverhearsAt = 9, Hears = 14;
export const soft = (u) => (u <= 0 ? 0 : u >= 1 ? 1 : u * u * (3 - 2 * u));

export const Mouth = { to: 7, gone: 8, most: 0.0215, least: 0.0155, capital: 0.05, aside: 0.45, faint: 0.5 };
export const Foot = { capital: 0.0235, looksFor: 0.35, keeps: 1.4, to: 9 };
export const Over = { whole: 6, some: 3, none: 8.5, still: 0.7, looks: 0.4, most: 0.0205, least: 0.0155, capital: 0.046, phrase: 27 };

export const capitalAt = (way, far, tall) => Math.max(way.least, Math.min(way.most, way.capital / (2 * tall * Math.max(0.3, far))));

export class Listens {
  constructor() {
    Object.assign(this, { still: 0, circle: null, follows: null, followsAt: -99, was: null });
  }

  step(dt, round, me) {
    const moved = this.was ? Math.hypot(me.eye[0] - this.was[0], me.eye[2] - this.was[2]) / Math.max(dt, 1e-3) : 0;
    this.was = [...me.eye];
    this.still = moved < 0.35 ? this.still + dt : 0;
    const at = round.atFor >= Foot.looksFor ? round.at : null;
    if (at && aimOf(at, me).flat < Foot.to) {
      this.follows = at.circle ?? at;
      this.followsAt = round.now;
    } else if (round.now - this.followsAt > Foot.keeps) this.follows = null;
    this.circle = this.nearest(round, me);
  }

  nearest(round, me) {
    const talks = round.circles.filter((c) => c.line && (!round.over(c.line) || round.now < c.next + 0.4)), far = (c) => Math.min(...c.who.map((n) => aimOf(round.by[n], me).flat));
    if (this.follows && talks.includes(this.follows)) return this.follows;
    let best = null, least = Over.none;
    for (const c of talks) {
      const d = far(c) - (c === this.circle ? 1 : 0);
      if (d < least) [best, least] = [c, d];
    }
    return best;
  }
}

export function clearness(far, still, looks) {
  const near = 1 - soft((far - Over.some) / (Over.none - Over.some));
  if (far > Over.none) return 0;
  if ((still || looks) && far < Over.whole) return 1;
  return Math.min(1, still || looks ? near * 1.3 : near * 0.65);
}

export const heardWord = (line, k, much) => much >= 1 || (much > 0 && luck(line.id, k, 77) - 0.05 * (line.words[k].text.length - 4) < much);

export function shown(way, line, { round, me, listens }) {
  const { flat, aside } = aimOf(line.who, me), mine = line.to === 'me';
  if (way === 0) return { words: mine || flat < OverhearsAt ? 1 : 0, much: 1 };
  if (way === 1) {
    const much = mine ? 1 : 1 - soft((flat - Mouth.to) / (Mouth.gone - Mouth.to)), beside = aside < Mouth.aside ? 1 : Mouth.faint;
    return { words: much > 0 ? 1 : 0, much: much * (mine ? 1 : beside) };
  }
  if (way === 2) return { words: mine || (listens.follows && listens.follows === (line.circle ?? line.who)) ? 1 : 0, much: 1 };
  if (mine) return { words: 1, much: 1 };
  if (round.mine || listens.circle !== line.circle) return { words: 0, much: 0.5 };
  return { words: clearness(flat, listens.still > Over.still, listens.follows === line.circle), much: 1 };
}

export function phrases(words, most = Over.phrase) {
  const out = [];
  let from = 0, long = 0;
  words.forEach((w, k) => {
    const more = w.text.length + (k > from ? 1 : 0), after = k > from && /[.?!]$/.test(words[k - 1].text), pause = k > from && /,$/.test(words[k - 1].text) && long > most * 0.5;
    if (k > from && (long + more > most || after || pause)) {
      out.push([from, k]);
      [from, long] = [k, w.text.length];
    } else long += more;
  });
  out.push([from, words.length]);
  const last = out.at(-1), before = out.at(-2);
  if (before && last[1] - last[0] === 1 && !/[.?!]$/.test(words[last[0] - 1].text)) {
    if (before[1] - before[0] > 2) [before[1], last[0]] = [before[1] - 1, last[0] - 1];
  }
  return out;
}
