// The line beside home's dock where the glass from the Smoking Mountain hangs: whoever steps off the raft with a float aboard has it in the hand, the sign leads along the dock, and there it hangs in the colours of the two who blew it, for whoever comes by the same link. Before the first there is no line. What the party has hung is kept by its server (partyLine), as the long mast is.
import { Arms } from './arms.js';
import { Glows, shapeOf } from './horizon.js';
import { LongMast } from './longmast.js';
import { glassFloat } from './redlamp.js';
import { Who } from './friends.js';

const Most = 10, Back = [10, 5], Aside = 1.75, Reach = 3, Walks = 30, Cheers = 6, Takes = 24, Shows = 90, High = 2.7, Each = 8600, Wood = [0.26, 0.16, 0.09], Rope = [0.42, 0.33, 0.2];
const Still = { axes: [[1, 0, 0], [0, 1, 0], [0, 0, 1]] }, Whole = new Float32Array([1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1]);
const far = (a, b) => Math.hypot(a[0] - b[0], a[1] - b[1]), colour = (c) => c.map((x) => (x / 255) ** 2.2);

export function lineAt({ dockHead: [x, z], seaWay: [a, b] }) {
  const on = (back, aside) => [x - a * back - b * aside, z - b * back + a * aside];
  return { posts: Back.map((back) => on(back, Aside)), hook: on((Back[0] + Back[1]) / 2, Aside), stands: on((Back[0] + Back[1]) / 2, 0.5) };
}

export class GlassLine extends LongMast {
  constructor(voyage, place) {
    super(voyage, place);
    const { posts, hook, stands } = lineAt(voyage.crossing.home), here = (p) => place.frame.here(...p);
    Object.assign(this, { posts: posts.map(here), hook: here(hook), stands: here(stands), spot: here(hook), hung: [], has: null, hungAt: -1e9 });
  }

  finds(_, __, ___, ____, _____, ______, all = [], many = 0) {
    if (many < this.round) return;
    if (many > this.round && this.round > 0) this.cheer = Cheers;
    Object.assign(this, { hung: all.slice(-Most), round: many });
  }

  get held() {
    return !!this.has;
  }

  get busy() {
    return this.held || this.cheer > 0;
  }

  step(dt) {
    this.listens();
    const { voyage: v } = this, { ways } = v, afoot = !v.on && v.key === 'home-village', aboard = v.on === 'raft' && !v.climb;
    if (aboard) this.came = true;
    if (this.has && aboard) ways.loads(v.raft, this.has), (this.has = null);
    else if (!this.has && afoot && v.touched && v.pose && !v.mast?.held && this.place.body.stands && (this.came || !v.present().length) && far(this.at, [v.pose.at[0], v.pose.at[2]]) < Takes) this.has = ways.unloads(v.raft);
    this.goes(dt);
    if (afoot) this.cheers(dt);
    this.signs(afoot);
  }

  get near() {
    return far(this.at, this.stands) < Reach;
  }

  goes(dt) {
    const { voyage: v } = this;
    if (!this.walking) return;
    this.walking -= v.paced(dt);
    if (this.walking <= 0 || !this.has || v.on || v.ownWay || this.near) {
      v.walksOn(false);
      this.walking = 0;
      if (this.has && this.near && !v.on && !v.ownWay) this.hangs();
      return;
    }
    this.walksRound(dt, this.stands);
  }

  signs(afoot) {
    const { voyage: v } = this;
    this.signAt = null;
    if (!afoot || !this.has || far(this.at, this.hook) > Shows) {
      if (this.showing) this.ring.on(null);
      this.showing = false;
      return;
    }
    const p = v.shownAt([this.hook[0], this.top - 0.5, this.hook[1]]), seen = p[0] < 1e8 && p[0] > 0 && p[0] < innerWidth;
    this.signAt = seen ? [Math.max(46, Math.min(innerWidth - 46, p[0])), Math.max(84, Math.min(innerHeight - 60, p[1]))] : [this.turnsRight(this.hook) ? innerWidth - 46 : 46, innerHeight / 2];
    this.showing = true;
    this.ring.on(this.signAt, 'hangs');
  }

  pressed(t, mouse) {
    if (this.voyage.on || !this.has || !this.signAt) return false;
    const at = globalThis.document?.pointerLockElement ? [innerWidth / 2, innerHeight / 2] : [t.x, t.y];
    if (Math.hypot(at[0] - this.signAt[0], at[1] - this.signAt[1]) > (this.near ? (mouse ? 220 : 80) : 48)) return false;
    if (this.near) return this.hangs();
    this.walking = Walks;
    return true;
  }

  tapped(x, y) {
    return this.pressed({ x, y }, true);
  }

  lets() {
    return false;
  }

  hangs() {
    if (performance.now() - this.hungAt < Each) return true;
    globalThis.partyLine?.leaves?.([...this.has, 3]);
    Object.assign(this, { hung: [...this.hung, this.has].slice(-Most), round: this.round + 1, has: null, cheer: Cheers, hungAt: performance.now() });
    this.voyage.told_ = -9;
    this.voyage.morning?.noise('goes in');
    return true;
  }

  get top() {
    return this.deck + High;
  }

  get deck() {
    return (this.deckHigh ??= Math.max(0.9, this.place.body.floor(this.stands[0], this.stands[1], 3)));
  }

  hands() {
    for (const f of this.voyage.page.together.friends.values()) {
      if (!f.said?.bears || !f.at || f.said.on) continue;
      const s = Math.sin(f.figure.yaw), c = Math.cos(f.figure.yaw), [x, y, z] = f.at;
      f.figure.reaches = [[x + s * 0.42 - c * 0.1, y + 1.15, z + c * 0.42 + s * 0.1], [x + s * 0.42 + c * 0.1, y + 1.12, z + c * 0.42 - s * 0.1]];
    }
  }

  shaped(gl, eye) {
    const limbs = [], glows = [], arms = [], put = (...a) => limbs.push(a), lights = this.lit ?? 0, { yaw, who } = this.voyage.page.state, top = this.top;
    if (this.hung.length || this.has) {
      const [a, b] = this.posts.map(([x, z]) => [x, top, z]), along = (u) => [0, 1, 2].map((i) => a[i] + (b[i] - a[i]) * u - (i === 1 ? 0.3 * (1 - (2 * u - 1) ** 2) : 0));
      for (const [x, y, z] of [a, b]) put([x, -1.6, z], [x, y + 0.1, z], 0.07, Wood, 0.3, false);
      for (let i = 0; i < 4; i++) put(along(i / 4), along((i + 1) / 4), 0.018, Rope, 0.3, false);
      this.hung.forEach((two, i) => {
        const [x, y, z] = along(0.5 + Math.ceil(i / 2) * (i % 2 ? 1 : -1) * 0.09), at = [x, y - 0.4, z];
        put([x, y, z], [at[0], at[1] + 0.15, at[2]], 0.012, Rope, 0.3, false);
        glassFloat(at, 0.17, two, Math.max(0.12, lights), put, glows);
      });
    }
    for (const f of this.voyage.page.together.friends.values()) if (f.said?.bears && f.at && !f.said.on) glassFloat([f.at[0] + Math.sin(f.figure.yaw) * 0.55, f.at[1] + 1.1, f.at[2] + Math.cos(f.figure.yaw) * 0.55], 0.12, f.said.bears, Math.max(0.2, lights), put, glows);
    if (this.has && !this.voyage.on) {
      const s = Math.sin(yaw), c = Math.cos(yaw), { skin, look } = Who[who], hand = [eye[0] + s * 0.62 + c * 0.2, eye[1] - 0.3, eye[2] + c * 0.62 - s * 0.2];
      glassFloat([hand[0] + s * 0.24, hand[1] - 0.1, hand[2] + c * 0.24], 0.12, this.has, Math.max(0.3, lights), put, glows);
      arms.push({ shoulder: [eye[0] + c * 0.2, eye[1] - 0.3, eye[2] - s * 0.2], hand, skin: colour(skin), sleeve: colour(look), along: [c, 0, -s] });
    }
    this.arms ??= new Arms(gl);
    this.arms.shaped({ pose: Still, body: Whole, shade: (all) => ({ sunHere: all.sunWay, cloth: [1, 0, -1e4, 0], clothSize: [0.1, 0.1, 0.2, 0] }) }, null, arms, limbs);
    this.glows ??= new Glows(gl);
    this.glows.lays(glows);
    return (this.drawn ??= { draw: (all, counted) => {
      this.lit = all.lit;
      this.arms.draw(all, counted);
      this.glows.draw(all, shapeOf(this.voyage, this.voyage.fov), Math.max(0.3, Math.min(1.1, all.lit)), counted);
    } });
  }

  get seen() {
    return this.hung.length > 0 || !!this.has || [...this.voyage.page.together.friends.values()].some((f) => f.said?.bears);
  }
}
