// Where one can sail from home besides the cay: the town in the caps, its landing's head in the raft's world and the way its street runs from there, laid so that one wind out of home serves for both; and when the page asks for it, which is once somebody is on the way, never before (the shape of it on the horizon alone comes at home). Only the web game goes there: the walking page has the town in its list.
import { dayAt } from './day.js';
import { Frame } from './frames.js';

export const Caps = 'cap-landing', Head = [777.7, 159.4], Ahead = [0.9659258, -0.2588190], Middle = [300, 98.4], Foot = [300, 134], Off = 34, Beside = 90, Shown = 'caps-far.json', Lighter = 0.62;

const Broad = { from: [293.6, 97.4], to: [306.8, 101.6] }, Stem = [297.7, 302.5], Shore = 124, Apart = 0.85;
export function piles() {
  const all = [], row = (from, to, put) => {
    for (let v = from; v <= to + 0.01; v += Apart) all.push([...put(v), 0.16]);
  }, { from: [x0, z0], to: [x1, z1] } = Broad;
  row(x0, x1, (x) => [x, z0]);
  row(x0, Stem[0], (x) => [x, z1]);
  row(Stem[1], x1, (x) => [x, z1]);
  for (const x of [x0, x1]) row(z0, z1, (z) => [x, z]);
  for (const x of Stem) row(z1, Shore, (z) => [x, z]);
  return all;
}

export const goesFurther = (list) => !!(globalThis.walkSite || globalThis.sailsFurther) && list.some((p) => p.key === Caps);
export const capsFrame = () => new Frame(Head, Ahead, Middle);
export const isLamp = (v) => Array.isArray(v) && v.length === 2 && v.every((n) => n === 0 || n === 1);

const far = (a, b) => Math.hypot(a[0] - b[0], a[1] - b[1]);

export class Ways {
  constructor(voyage) {
    Object.assign(this, { voyage, other: 'the-cay' });
  }

  get at() {
    const { voyage: v } = this;
    return v.on === 'sea' ? v.sea : [v.row[0], v.row[2]];
  }

  toward([x, z]) {
    const { told, home: { dockHead: [a, b] } } = this.voyage.crossing, way = ([c, d]) => [c - a, d - b].map((v) => v / far([a, b], [c, d])), caps = way(Head), cay = way(told.slice(10, 12));
    return (x - a) * (caps[0] - cay[0]) + (z - b) * (caps[1] - cay[1]) > 0 ? Caps : 'the-cay';
  }

  step() {
    const { voyage: v } = this;
    if (v.key !== 'the-cay') this.shows();
    if (!v.morning && !this.turned && v.page.state.hourTurn > 0) this.turns();
    if (!v.morning && !v.touched && !v.on && v.row) this.theirs();
    if (!v.on || !v.row) return;
    const { at } = this, home = v.crossing.home.dockHead;
    if (v.key !== Caps) this.other = this.toward(at);
    if (this.other === Caps && v.key !== Caps && far(at, home) > Off && far(at, Head) < far(home, Head) - Off / 2) v.brings(Caps);
    if (v.key === Caps) v.brings('home-village');
  }

  theirs() {
    const { voyage: v } = this, here = [v.row[0], v.row[2]], near = [...v.fleet].find(([, o]) => far([o.at[0], o.at[2]], here) < Beside);
    if (near) v.goesWith(near[0]);
  }

  async turns() {
    this.turned = true;
    const { voyage: v } = this;
    for (const p of Object.values(v.places)) if (p.town) p.town.facts.hours = await dayAt(v.frames, p.key, true);
  }

  async shows() {
    if (this.asked) return;
    this.asked = true;
    try {
      const [{ CapsSeen, LampLine }, said] = await Promise.all([import('./caps.js'), fetch(Shown).then((r) => r.json())]);
      Object.assign(this, { LampLine, seen: new CapsSeen(this.voyage, said) });
    } catch (e) {
      console.error(e);
      setTimeout(() => (this.asked = false), 5000);
    }
  }

  get thing() {
    const { voyage: v } = this, p = v.places[Caps];
    if (v.key !== Caps || !this.LampLine || !p?.body) return null;
    this.line ??= new this.LampLine(v, p);
    this.line.place = p;
    return this.line;
  }
}
