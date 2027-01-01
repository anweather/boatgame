// Whoever sails along while another has the oar: places on her, each one touch away, enough for all six. At the bow, on the side the wind comes from, one sits and sees the way, and two fit there; that is where one is set down by coming aboard second, or when the other takes the oar. Who finds the bow taken stands by the mast, where four fit, and sees further; beside the oar one tends the sail, and she goes faster for it. Whoever has no other place to go to is offered to show the others what they look at. Two who came to one place at once part again, by the same rule on both pages. It says too how far the sail lets one's own eye through, which nobody else sees, and has whoever is idle under a fallen mast ask the other for the oars by one touch.
import { Cries } from './looks.js';
import { Says } from './says.js';
import { kept, rimmed } from './screen.js';

export const Bow = 'bow', Mast = 'look', Rope = 'tends', MastZ = 1.4, Full = 2.2, None = 3.1, Lets = 0.82, Half = 0.55, Tells = 4, Free = 3, Room = 98;
export const LetsGo = 'letsgo', Shows = 'shows', Apart = 0.45;
const soft = (v) => (v <= 0 ? 0 : v >= 1 ? 1 : v * v * (3 - 2 * v)), around = (a) => Math.atan2(Math.sin(a), Math.cos(a));

export const placesOf = (what, side) => (what === Bow ? [[0.5, 1.66]] : [[0.8, 1.02], [0.85, 0.4]]).flatMap(([x, y]) => [side, -side].map((s) => ({ x: x * s, y })));

export function seen(z, aside, { oar = false, sheet = false, up = 1 } = {}) {
  if (oar || up < 0.4) return 0;
  const near = sheet ? Half : 1 - soft((MastZ - z - Full) / (None - Full));
  return z > MastZ + 0.2 ? 0 : near * (1 - soft((Math.abs(aside) - 1.1) / 0.6));
}

export class Along {
  constructor(voyage) {
    Object.assign(this, { voyage, place: null, comes: false, soft: 0, offered: null, at: null, sat: 0 });
  }

  get steeredByAnother() {
    const { voyage: v } = this;
    return v.on === 'raft' && v.touched && ((!!v.steersman && !v.helper) || (v.crew.oar !== 0 && v.crew.oar !== v.me));
  }

  get idle() {
    const { voyage: v } = this;
    return v.on === 'raft' && !v.works && !v.climb && !v.goesTo && !v.pulls && !v.morning?.rows;
  }

  get windward() {
    const { voyage: v } = this, [x, z] = v.frame.way(v.row[13], v.row[15]), [a, , b] = v.pose.axes[0];
    return x * a + z * b > 0 ? -1 : 1;
  }

  boarded() {
    this.comes = this.voyage.mates().length > 0;
    this.place = null;
  }

  goes(what) {
    const { voyage: v } = this;
    if (v.on !== 'raft' || v.climb || v.goesTo) return false;
    const at = this.freeAt(what);
    if (!at) return false;
    v.letsGo();
    v.how = 0;
    v.goesTo = { at, pitch: what === Bow ? -0.03 : 0, then: () => this.isThere(what, at) };
    v.page.state.stick = null;
    return true;
  }

  isTaken(at, by = () => true) {
    return this.voyage.mates().some(({ said: s }) => by(s) && Math.hypot(s.at[0] - at.x, s.at[2] - at.y) < Apart);
  }

  freeAt(what) {
    return placesOf(what, this.windward).find((at) => !this.isTaken(at)) ?? null;
  }

  settles() {
    return this.goes(Bow) || this.goes(Mast);
  }

  parts() {
    const { voyage: v } = this, at = { x: v.local[0], y: v.local[2] };
    if (!this.place || !this.isTaken(at, (s) => s.me < v.me && s.how === v.how)) return;
    this.place = null;
    this.settles();
  }

  isThere(what, at) {
    const { voyage: v } = this;
    Object.assign(this, { place: what, sat: v.clock });
    v.local = [at.x, v.local[1], at.y];
    v.how = what === Bow ? 2 : 0;
    v.told_ = -9;
  }

  takes(what) {
    if (what === LetsGo) return this.voyage.letGo = true, this.voyage.stops(), true;
    if (what === Cries.Row) return this.voyage.asksToRow();
    if (what === Shows) return this.voyage.pointsAlong(this.voyage.page.state.yaw, this.voyage.page.state.pitch);
    return what === Rope ? this.voyage.uses(true) : this.goes(what);
  }

  spots() {
    const { voyage: v } = this;
    if (!this.steeredByAnother || v.bare || v.sailDown) return null;
    const sits = !!this.freeAt(Bow), all = [[Rope, [-0.62, 0.45, -1.3]], [Mast, [0, 1.5, MastZ]], [Bow, [0, 0.3, 1.8]]];
    return all.filter(([what]) => what !== this.place && !(what === Rope && v.crew.sheet !== v.crew.oar && !v.steersman) && !(what === Bow && !sits) && !(what === Mast && ((this.place !== Bow && sits) || !this.freeAt(Mast))));
  }

  step(dt) {
    const { voyage: v } = this, { state } = v.page;
    if (v.on !== 'raft') return this.leaves();
    if (this.place && (v.works || v.ownWay || v.goesTo || v.morning?.rows)) this.place = null;
    if (this.comes && !v.climb) {
      this.comes = false;
      if (!v.ownWay && !v.works && v.mates().length) this.settles();
    }
    const by = this.steeredByAnother;
    if (by && !this.wasSteered && this.idle && !v.ownWay && !this.place && this.settles()) this.says(v);
    this.wasSteered = by;
    if (by) this.parts();
    const to = seen(v.local[2], around(state.yaw - v.pose.yaw), { oar: v.mine.oar || v.morning?.rows, sheet: v.mine.sheet, up: v.bare ? 0 : v.row[22] });
    this.soft += (to - this.soft) * (1 - Math.exp(-dt * 4));
    if (this.soft < 0.01) this.soft = 0;
    this.teaches();
    this.offers();
  }

  says(v) {
    if (v.letGo || v.oarHeld) v.tells_(Says.sails.steers(v.nameOf(v.present().find((f) => f.said.me === v.crew.oar))), 4);
  }

  leaves() {
    Object.assign(this, { place: null, comes: false, soft: 0 });
    this.shuts();
  }

  shuts() {
    if (this.at) this.voyage.morning?.ring.offers(null);
    this.at = this.offered = null;
  }

  teaches() {
    const { voyage: v } = this;
    if (this.place !== Bow || v.clock - this.sat < Tells || Math.hypot(v.row[7], v.row[9]) < 1 || v.morning?.warned) return;
    v.pointsTaught = true;
    v.tells_(Says.sails.bow(v.page.touch), 8, 'the bow');
  }

  askable() {
    const { voyage: v } = this;
    if (!this.idle || !(v.morning?.mastless || v.bare) || v.oarsTaken) return null;
    return v.present().find((f) => f.said.on === 'raft' && f.said.raft === v.raft && !f.said.own && !f.said.rows && f.said.how !== 1) ?? null;
  }

  letsGoSoon() {
    const { voyage: v } = this, held = v.thumbs.oar || v.thumbs.sheet || v.keys.size > 0;
    if (!v.mine.oar || held) this.rests = v.clock;
    return v.mine.oar && !v.tied && v.clock - (this.rests ?? v.clock) > Free && v.mates().some(({ said: s }) => !s.own);
  }

  stands(what, mark, at) {
    Object.assign(this, { offered: what, at: (at = this.clearOf(this.voyage.morning.signAt, this.voyage.offTheFaces(at))) });
    this.voyage.morning.ring.offers(at, mark);
  }

  offers() {
    const { voyage: v } = this, ring = v.morning?.ring, main = v.morning?.signIs, busy = !ring || v.shoreAt || v.landsSoon || v.climb || v.goesTo || v.morning.warned || v.morning.carries, asked = busy ? null : this.askable();
    if (busy) return void (this.at = this.offered = null);
    if (asked) return this.stands(Cries.Row, 'askrow', this.asksAt(asked));
    if (this.letsGoSoon()) return this.stands(LetsGo, LetsGo, [innerWidth / 2, innerHeight - 96]);
    const next = (this.spots() ?? []).filter(([what]) => what !== main && (this.idle || (what === Bow && v.mine.sheet)));
    if (!next.length) return v.morning.signAt || !this.idle || !v.mates().some(({ said: s }) => !s.own) ? this.shuts() : this.stands(Shows, Shows, [innerWidth / 2, innerHeight - 96]);
    const [what, local] = next[0];
    this.stands(what, what, this.signAt(what, local));
  }

  asksAt({ at: [x, y, z] }) {
    const p = this.voyage.shownAt([x, y + 1.5, z]), shows = p[0] > 0 && p[0] < innerWidth && p[1] > 0 && p[1] < innerHeight;
    return shows ? kept(p) : rimmed(true, innerHeight * 0.5);
  }

  signAt(what, local) {
    const p = this.voyage.shownAt(this.voyage.pose.out(local)), shows = p[0] > 0 && p[0] < innerWidth && p[1] > 0 && p[1] < innerHeight;
    return shows ? kept(p) : rimmed(what !== Rope, innerHeight * 0.58);
  }

  clearOf(other, [x, y]) {
    return other && Math.abs(other[0] - x) < 130 && Math.abs(other[1] - y) < Room ? [x, other[1] < y ? other[1] + Room : other[1] - Room] : [x, y];
  }

  pressed({ x, y }) {
    if (!this.at || this.offered === null || Math.hypot(x - this.at[0], y - this.at[1]) > 44) return false;
    const what = this.offered;
    this.shuts();
    return this.takes(what);
  }
}
