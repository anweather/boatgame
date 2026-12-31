// The town in the caps for whoever sails there from home (ports.js asks for this once home is reached): how it lies on the horizon, its broad caps and at dusk the glow of its lanterns; and the lamp line at its landing, the thing between two there. A heap of dark lanterns stands up the street; one hauls the line down at its post and another hangs a lantern on it, and as the line runs up the lantern lights, in the colours of who hung it and who hauled. It stays for whoever comes by the same link. What may be done is the rules' (LampLine.cs).
import { Arms } from './arms.js';
import { LampLine$ } from './crew.js';
import { FarIsle } from './farisle.js';
import { linked, program, told } from './gl.js';
import { LongMast } from './longmast.js';
import { halo } from './shaders.js';
import { Who } from './friends.js';

export const Posts = [[295.6, 137], [305, 137]], Hook = [300.3, 137], Heap = [303.6, 166], Most = 10;
const Shows = 46, Walks = 28, Cheers = 7, Dark = [0.34, 0.36, 0.28], Own = -2, Amber = [0.95, 0.62, 0.2], Cap = [0.4, 0.07, 0.035], Wood = [0.3, 0.2, 0.12], Rope = [0.42, 0.33, 0.2], Seen = 90, Fine = 6, Lit = 0.45, Still = { axes: [[1, 0, 0], [0, 1, 0], [0, 0, 1]] }, Whole = new Float32Array([1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1]);
const xy = ([x, z]) => ({ x, y: z }), far = (a, b) => Math.hypot(a[0] - b[0], a[1] - b[1]), colour = (c) => c.map((x) => (x / 255) ** 2.2);

export const dyeOf = (who) => {
  const hex = Who[who]?.mark ?? '#f4d58a';
  return colour([1, 3, 5].map((i) => parseInt(hex.slice(i, i + 2), 16)));
};

const unpacked = (text) => Uint8Array.from(atob(text), (c) => c.charCodeAt(0));

export class Glows {
  constructor(gl) {
    Object.assign(this, { gl, s: linked(gl, program(gl, halo)), vao: gl.createVertexArray(), buffer: gl.createBuffer(), n: 0 });
    gl.bindVertexArray(this.vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, this.buffer);
    for (const [i, size, at] of [[0, 4, 0], [1, 3, 16]]) {
      gl.enableVertexAttribArray(i);
      gl.vertexAttribPointer(i, size, gl.FLOAT, false, 28, at);
      gl.vertexAttribDivisor(i, 1);
    }
    gl.bindVertexArray(null);
  }

  lays(all) {
    const { gl } = this;
    this.n = all.length;
    gl.bindBuffer(gl.ARRAY_BUFFER, this.buffer);
    gl.bufferData(gl.ARRAY_BUFFER, new Float32Array(all.flat()), gl.DYNAMIC_DRAW);
  }

  draw(all, shape, lit, counted) {
    const { gl, s } = this;
    if (!this.n || lit <= 0) return;
    gl.useProgram(s.p);
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.ONE, gl.ONE);
    gl.depthMask(false);
    told(gl, s, { ...all, shape, lit });
    gl.bindVertexArray(this.vao);
    gl.drawArraysInstanced(gl.TRIANGLE_STRIP, 0, 4, this.n);
    gl.bindVertexArray(null);
    gl.depthMask(true);
    gl.disable(gl.BLEND);
    counted.draws++;
    counted.triangles += this.n * 2;
  }
}

const shapeOf = ({ page: { canvas } }, fov) => {
  const t = 1 / Math.tan((fov * Math.PI) / 360);
  return [(t * canvas.height) / canvas.width, t];
};

export class CapsSeen {
  constructor(voyage, { corners, grain, from, at, tint, faces, lamps }) {
    const p = new Uint16Array(unpacked(at).buffer), c = unpacked(tint), f = new Uint16Array(unpacked(faces).buffer), own = voyage.frames['cap-landing'];
    Object.assign(this, { voyage, own, corners, p, c, f, grain, from, lamps, all: new Map() });
  }

  laidIn(key) {
    const { p, c, f, own, grain, from, lamps, voyage } = this, to = voyage.frames[key], at = new Float32Array(f.length * 3), tint = new Uint8Array(f.length * 3), { gl } = voyage.places[key].drawn;
    f.forEach((v, i) => {
      const [x, y, z] = [0, 1, 2].map((k) => from[k] + p[v * 3 + k] * grain), [a, b] = to.here(...own.world(x, z));
      at.set([a, y, b], i * 3);
      tint.set(c.subarray(v * 3, v * 3 + 3), i * 3);
    });
    const isle = new FarIsle(gl, { at, tint }), glows = new Glows(gl);
    glows.lays(lamps.map(([x, y, z, much]) => {
      const [a, b] = to.here(...own.world(x, z));
      return [a, y, b, 0.6 + much * 0.25, 0.95, 0.72, 0.3];
    }));
    return { draw: (all, counted) => {
      isle.draw(all, counted);
      glows.draw(all, shapeOf(voyage, voyage.fov), all.lit - Lit, counted);
    } };
  }

  in(key) {
    if (!this.all.has(key)) this.all.set(key, this.laidIn(key));
    return this.all.get(key);
  }
}

export class LampLine extends LongMast {
  constructor(voyage, place) {
    super(voyage, place);
    Object.assign(this, { spot: Hook, hung: [], has: 0, hauls: 0, down: 0, glance: 0, sway: 0 });
  }

  finds(_, __, lit = [], lits = 0) {
    if (lits < this.round) return;
    const fresh = lits > this.round && this.round > 0 ? 1 : 0;
    Object.assign(this, { hung: lit.slice(-Most), round: lits });
    if (fresh && this.hauls) this.did();
  }

  get held() {
    return this.has > 0;
  }

  get busy() {
    return this.has > 0 || this.hauls > 0 || this.cheer > 0;
  }

  tells() {
    return [this.has, this.hauls];
  }

  hears() {
    this.mates = [];
    for (const f of this.voyage.page.together.friends.values()) if (f.said?.lamp && f.at && !f.said.on) this.mates.push({ f, has: f.said.lamp[0], hauls: f.said.lamp[1] });
  }

  get hauler() {
    return this.mates.find((m) => m.hauls) ?? null;
  }

  sets(what) {
    Object.assign(this, what);
    this.voyage.told_ = -9;
  }

  step(dt) {
    this.listens();
    this.hears();
    this.goes(dt);
    const { body } = this.place, afoot = !this.voyage.on && body.stands !== undefined;
    if (this.has && (!afoot || body.swims)) this.lets();
    if (this.hauls && (!afoot || !LampLine$.Reaches(xy(this.at), xy(Posts[0])))) this.sets({ hauls: 0 });
    this.down = LampLine$.Goes(this.down, !!(this.hauls || this.hauler), dt);
    this.sway += dt;
    this.cheers(dt);
    this.signs(afoot);
  }

  goes(dt) {
    const { voyage: v } = this;
    this.glance -= dt;
    if (this.cheer > Cheers - 4) this.looksAt(dt, this.lineHigh(0.5) - 0.3);
    else if (this.glance > 0 && !this.walking) this.looksAt(dt, this.hauls ? this.lineHigh(0.5) - 0.8 : this.ground(Hook) + 1.6);
    if (!this.walking) return;
    this.walking -= dt;
    const { wants } = this, to = wants.at, there = this.near(wants) && far(this.at, to) < 1.7;
    if (this.walking <= 0 || v.on || v.ownWay || there || wants.does !== this.walksFor) {
      v.walksOn(false);
      this.walking = 0;
      if (there && wants.does === this.walksFor && !v.on && !v.ownWay) this[wants.does]();
      return;
    }
    this.walksRound(dt, to);
  }

  looksAt(dt, high) {
    const { voyage: v } = this, { state } = v.page, away = Math.max(1.4, far(this.at, Hook));
    if (v.ownWay || v.on || state.look) return;
    v.facesBy(...Hook, 3);
    state.pitch += (Math.max(-0.3, Math.min(0.75, Math.atan2(high - state.high - 1.6, away))) - state.pitch) * (1 - Math.exp(-dt * 3));
  }

  get wants() {
    if (!this.has) return this.mates.some((m) => m.has) && !this.hauler ? { at: Posts[0], does: 'hauls_', mark: 'hauls' } : { at: Heap, does: 'takes', mark: 'lamp' };
    if (this.down >= LampLine$.Holds) return { at: Hook, does: 'hangs', mark: 'hangs' };
    return { at: Posts[0], does: 'hauls_', mark: 'hauls' };
  }

  near({ at, does }) {
    return does === 'hangs' ? LampLine$.Hangs(xy(this.at), xy(at), this.down) : LampLine$.Reaches(xy(this.at), xy(at));
  }

  signs(afoot) {
    const { voyage: v } = this, wants = this.wants, { at, does, mark } = wants, near = this.near(wants), away = far(this.at, at);
    this.signAt = null;
    if (!afoot || this.hauls && !this.has || away > Shows || (this.done && !this.has && away > 7)) {
      if (this.showing) this.ring.on(null);
      this.showing = false;
      return;
    }
    const high = does === 'takes' ? 0.5 : does === 'hauls_' ? 1.35 : this.lineHigh(0.5) - this.ground(Hook) - 0.1, p = v.shownAt([at[0], this.ground(at) + high, at[1]]), side = this.turnsRight(at) ? innerWidth - 46 : 46;
    this.signAt = p[0] < 1e8 && p[0] > 0 && p[0] < innerWidth ? [Math.max(46, Math.min(innerWidth - 46, p[0])), Math.max(84, Math.min(innerHeight - 60, p[1]))] : near ? [innerWidth / 2, innerHeight * 0.6] : [side, innerHeight / 2];
    this.showing = true;
    this.ring.on(this.signAt, near && does === 'takes' ? (v.page.touch ? 'finger' : 'mouse') : mark);
  }

  pressed(t, mouse) {
    if (this.voyage.on) return false;
    const at = globalThis.document?.pointerLockElement ? [innerWidth / 2, innerHeight / 2] : [t.x, t.y], { signAt } = this;
    if (!signAt) return false;
    const wants = this.wants, near = this.near(wants), off = Math.hypot(at[0] - signAt[0], at[1] - signAt[1]);
    if (off > (near ? (mouse ? 200 : 74) : 48)) return false;
    if (near) return this[wants.does]();
    Object.assign(this, { walking: Walks, walksFor: wants.does });
    return true;
  }

  takes() {
    this.sets({ has: 1, glance: 2 });
    this.voyage.morning?.noise('takes');
    return true;
  }

  hauls_() {
    this.sets({ hauls: 1, glance: 30 });
    this.voyage.morning?.noise('hauls');
    return true;
  }

  lets() {
    if (this.hauls) return this.sets({ hauls: 0, glance: 0 }), true;
    if (!this.has) return false;
    this.sets({ has: 0 });
    this.voyage.morning?.noise('falls');
    return true;
  }

  hangs() {
    this.hangsFor(this.voyage.page.state.who, this.hauler?.f.said.who ?? -1);
    this.sets({ has: 0, hauls: 0 });
    return true;
  }

  hangsFor(who, hauler) {
    const lit = [who, hauler, 1];
    globalThis.partyLine?.leaves?.(lit);
    Object.assign(this, { hung: [...this.hung, lit].slice(-Most), round: this.round + 1 });
    this.did();
    this.voyage.morning?.noise('goes in');
  }

  did() {
    Object.assign(this, { cheer: Cheers, done: true, glance: 0 });
  }

  ground([x, z]) {
    return this.high(x, z);
  }

  lineHigh(u) {
    return this.ground(Hook) + LampLine$.HighOf(this.down) + (Math.abs(u - 0.5) * 2) ** 2 * (0.35 + this.down * 1.6);
  }

  hands() {
    for (const { f, has, hauls } of this.mates) {
      const { yaw } = f.figure, s = Math.sin(yaw), c = Math.cos(yaw), at = f.at;
      if (hauls) f.figure.reaches = [[Posts[0][0], this.ground(Posts[0]) + 1.5, Posts[0][1]], [Posts[0][0], this.ground(Posts[0]) + 1.15, Posts[0][1]]];
      else if (has) f.figure.reaches = [[at[0] + s * 0.4 - c * 0.08, at[1] + 1.1, at[2] + c * 0.4 + s * 0.08], [at[0] + s * 0.4 + c * 0.08, at[1] + 1.1, at[2] + c * 0.4 - s * 0.08]];
    }
  }

  shaped(gl, eye) {
    const limbs = [], glows = [], put = (a, b, wide, tint, even = 0) => limbs.push([a, b, wide, tint, even]), close = far([eye[0], eye[2]], Hook) < Seen;
    const lantern = ([x, y, z], [one, two], lights, k = 1) => {
      const own = one === Own ? Amber : one >= 0 ? dyeOf(one) : null, tint = own ? own.map((v) => 0.06 + v * (0.55 + 0.6 * lights)) : Dark;
      if (own && lights > 0) glows.push([x, y - 0.36, z, 0.5, ...own.map((v) => (0.3 + v) * 3 * lights)]);
      if (!close) return;
      put([x, y - 0.36 * k, z], [x, y - 0.1 * k, z], 0.115 * k, tint, 1);
      const fine = Math.hypot(x - eye[0], z - eye[2]) < Fine;
      if (fine) for (const q of [-1, 1]) put([x + 0.07 * k * q, y - 0.05 * k, z], [x, y + 0.05 * k, z], 0.008 * k, Rope, 1);
      if (fine) for (const [a, c] of [[-1, 0], [1, 0], [0, -1], [0, 1]]) put([x + a * 0.112 * k, y - 0.37 * k, z + c * 0.112 * k], [x + a * 0.112 * k, y - 0.08 * k, z + c * 0.112 * k], 0.013 * k, Wood, 1);
      put([x, y - 0.12 * k, z], [x, y - 0.03 * k, z], 0.15 * k, Cap, 0.6);
      if (two >= 0) put([x, y - 0.46 * k, z], [x, y - 0.37 * k, z], 0.07 * k, dyeOf(two).map((v) => 0.1 + v * (0.55 + 0.6 * lights)), 1);
    };
    const [a, b] = Posts, along = (u) => [a[0] + (b[0] - a[0]) * u, this.lineHigh(u), a[1] + (b[1] - a[1]) * u], lights = 1 - this.down * 0.85;
    if (close) {
      for (const p of Posts) put([p[0], this.ground(p) - 0.3, p[1]], [p[0], this.ground(p) + 4.6, p[1]], 0.075, Wood);
      const n = 6, tops = [[a[0], this.ground(a) + 4.5, a[1]], ...Array.from({ length: n - 1 }, (_, i) => along((i + 1) / n)), [b[0], this.ground(b) + 4.5, b[1]]];
      for (let i = 0; i < n; i++) put(tops[i], tops[i + 1], 0.028, Rope);
      put([a[0] - 0.1, this.ground(a) + 0.9 - this.down * 0.5, a[1] - 0.1], [a[0] - 0.02, this.ground(a) + 4.5, a[1] - 0.08], 0.017, Rope);
      put([a[0] - 0.12, this.ground(a) + 1.15, a[1] - 0.12], [a[0] - 0.08, this.ground(a) + 1.6, a[1] - 0.1], 0.04, Rope, 0.4);
    }
    [[Own, -1], ...this.hung].forEach((who, i) => {
      const k = Math.ceil(i / 2) * (i % 2 ? 1 : -1), [x, y, z] = along(0.5 + k * 0.078);
      lantern([x + 0.03 * Math.sin(this.sway * 1.1 + i), y, z + 0.04 * Math.sin(this.sway * 0.9 + i * 2)], who, lights, 1.7);
    });
    if (far([eye[0], eye[2]], Heap) < Seen * 0.6) {
      const y = this.ground(Heap);
      put([Heap[0], y - 0.05, Heap[1]], [Heap[0], y + 0.3, Heap[1]], 0.16, Wood, 0.2);
      put([Heap[0], y + 0.3, Heap[1]], [Heap[0], y + 0.36, Heap[1]], 0.62, Wood, 0.2);
      for (const [x, z] of [[-0.3, -0.2], [0.3, -0.16], [0.02, 0.3]]) lantern([Heap[0] + x, y + 0.86, Heap[1] + z], [-1, -1], 0, 1.35);
    }
    for (const m of this.mates) if (m.has) {
      const { yaw } = m.f.figure;
      lantern([m.f.at[0] + Math.sin(yaw) * 0.42, m.f.at[1] + 1.12, m.f.at[2] + Math.cos(yaw) * 0.42], [-1, -1], 0);
    }
    const arms = [];
    if (this.has || this.hauls) {
      const { yaw, who } = this.voyage.page.state, { skin, look } = Who[who], s = Math.sin(yaw), c = Math.cos(yaw), shoulder = (q) => [eye[0] + c * 0.2 * q, eye[1] - 0.3, eye[2] - s * 0.2 * q], limb = (q, hand, along_) => arms.push({ shoulder: shoulder(q), hand, skin: colour(skin), sleeve: colour(look), along: along_ });
      if (this.has) {
        const at = [eye[0] + s * 0.72 + c * 0.22, eye[1] - 0.02, eye[2] + c * 0.72 - s * 0.22];
        lantern([at[0], at[1] - 0.03, at[2]], [-1, -1], 0);
        limb(1, at, [c, 0, -s]);
      }
      if (this.hauls) limb(-1, [Posts[0][0] - 0.08, Math.min(eye[1] - 0.1, this.ground(Posts[0]) + 1.45), Posts[0][1] - 0.1], [0, 1, 0]);
    }
    (this.arms ??= new Arms(gl)).shaped({ pose: Still, body: Whole, shade: (all) => ({ sunHere: all.sunWay, cloth: [1, 0, -1e4, 0], clothSize: [0.1, 0.1, 0.2, 0] }) }, null, arms, limbs);
    this.glows ??= new Glows(gl);
    this.glows.lays(glows);
    this.ends_ ??= { draw: (all, counted) => {
      this.arms.draw(all, counted);
      this.glows.draw(all, shapeOf(this.voyage, this.voyage.fov), Math.max(0.12, all.lit - 0.1), counted);
    } };
    return this.ends_;
  }
}
