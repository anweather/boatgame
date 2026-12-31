// The view and the walk for two thumbs, or for one: a slow drag aims and a quick one turns far, a thumb that rests at the picture's edge goes on turning; the walking thumb slid sideways turns one on the spot, and pushed slantwise walks slantwise; whoever walks towards somebody has them brought to the middle, stops by themselves where one can talk, and walks past if the thumb stays; a view left in the sky or at one's feet comes level while one walks. Whether the view goes with the thumb or the picture is pulled along by it is the player's to say (screen.js). A thumb on the view always wins, and what it turned away from is left alone for a while. It knows people only as spots with a head; voyage.js says who they are.
export const Aims = 0.0044, Flings = 0.0082, Lifts = 0.0045, Edge = 30, Goes = 1.7, Steers = 1.25, Stops = 1.9, Seen = 16, Lets = 6, Pushes = 1.6, Level = 0.3, Beside = 3.2, Before = 1.4;
const Slow = 400, Quick = 1200, Rests = 0.7, Turns = 0.85, Faces = 8, Slides = 40, Waits = 0.25;
export const around = (a) => Math.atan2(Math.sin(a), Math.cos(a));
const soft = (v) => (v <= 0 ? 0 : v >= 1 ? 1 : v * v * (3 - 2 * v)), clamp = (v, a, b) => Math.max(a, Math.min(b, v));

export const reach = (speed) => Aims + (Flings - Aims) * soft((speed - Slow) / (Quick - Slow));
export const cone = (far) => Math.min(0.6, Math.asin(Math.min(1, Beside / far)));
export const slowed = (far, runs) => clamp((far - Stops) / (runs ? 2.4 : 1), 0, 1);

export class Gaze {
  constructor(state, { people = () => [], wide = () => globalThis.innerWidth, follows = () => 1 } = {}) {
    Object.assign(this, { state, people, wide, follows, clock: 0, looked: -9, speed: 0, left: new Map(), with: null, held: 0, faces: null, over: 0 });
  }

  turns(dx, dy, ms, x = null, x0 = null) {
    const { state } = this, speed = (Math.hypot(dx, dy) / Math.max(4, ms)) * 1000, way = this.follows();
    this.speed += (speed - this.speed) * (ms > 120 ? 1 : 0.5);
    state.yaw += dx * way * reach(this.speed);
    state.pitch = clamp(state.pitch - dy * way * Lifts, -1.45, 1.45);
    this.over = x === null ? 0 : x > this.wide() - Edge && x - x0 > Slides ? 1 : x < Edge && x0 - x > Slides ? -1 : 0;
    if (dx || dy) this.looks();
  }

  get isLooking() {
    return !!this.state.look || this.clock < this.looked + Rests * 2;
  }

  looks() {
    this.looked = this.clock;
    this.faces = null;
    const { with: one } = this;
    if (one && Math.abs(around(one.way - this.state.yaw)) > 0.25) this.leaves(one.id);
  }

  leaves(id) {
    this.left.set(id, this.clock + Lets);
    if (this.with?.id === id) this.with = null;
    if (this.faces?.id === id) this.faces = null;
  }

  nearest(at) {
    const all = [];
    for (const p of this.people()) {
      const far = Math.hypot(p.at[0] - at[0], p.at[1] - at[2]), way = Math.atan2(p.at[0] - at[0], p.at[1] - at[2]), off = Math.abs(around(way - this.state.yaw));
      if (far > Seen || off > cone(far) || !(this.clock > (this.left.get(p.id) ?? -1))) continue;
      all.push({ id: p.id, far, way, off, head: p.head });
    }
    return all.sort((a, b) => a.far + a.off * 6 - b.far - b.off * 6)[0] ?? null;
  }

  step(dt, { at, eye, free = true }) {
    this.clock += dt;
    const { state } = this, { stick, look } = state, walks = free && !!stick && stick.id >= 0, ahead = state.ahead ?? 0, aside = state.aside ?? 0;
    if (!look) this.over = 0;
    this.rests = this.over ? (this.rests ?? 0) + dt : 0;
    if (look && this.rests > Waits) state.yaw += this.over * this.follows() * Goes * dt, (this.looked = this.clock);
    if (look || this.clock < this.looked + Rests) return void (this.with = free ? this.nearest(at) : null);
    if (walks && ahead > -0.1 && Math.abs(aside) > 0.25) {
      state.yaw += Math.sign(aside) * Steers * ((Math.abs(aside) - 0.25) / 0.75) ** 1.6 * (1 - 0.85 * soft(ahead / 0.5)) * dt;
      if (Math.abs(aside) > 0.6 * ahead) return void (this.with = null);
    }
    this.with = free ? this.nearest(at) : null;
    const { with: one } = this;
    if (walks && ahead > 0.4) {
      if (one && one.far > 0.8) state.yaw += clamp(around(one.way - state.yaw) * 2.2, -Turns, Turns) * dt;
      if (Math.abs(state.pitch) > Level) state.pitch -= (state.pitch - Math.sign(state.pitch) * Level * 0.6) * (1 - Math.exp(-dt * 1.2));
    }
    this.meets(dt, eye);
  }

  meets(dt, eye) {
    const { faces: f, state } = this;
    if (!f || !eye) return;
    if ((f.for -= dt) < 0 || (state.stick && state.stick !== this.haltedBy)) return void (this.faces = null);
    const now = this.people().find((p) => p.id === f.id);
    if (!now) return void (this.faces = null);
    const k = 1 - Math.exp(-dt * 3.4), to = Math.atan2(now.head[1] - 0.25 - eye[1], Math.max(0.8, Math.hypot(now.head[0] - eye[0], now.head[2] - eye[2])));
    state.yaw += around(Math.atan2(now.at[0] - eye[0], now.at[1] - eye[2]) - state.yaw) * k;
    state.pitch += (clamp(to, -0.45, 0.3) - state.pitch) * k;
  }

  turnsOnTheSpot(vx, vz) {
    const { stick, look, ahead = 0, aside = 0, yaw } = this.state;
    if (!stick || !(stick.id >= 0) || look || this.clock < this.looked + Rests || Math.abs(aside) <= 0.25 || ahead < -0.1) return [vx, vz];
    const [ux, uz] = [Math.cos(yaw), -Math.sin(yaw)], over = (vx * ux + vz * uz) * (1 - soft(ahead / 0.6));
    return [vx - ux * over, vz - uz * over];
  }

  halts(vx, vz, runs, dt) {
    [vx, vz] = this.turnsOnTheSpot(vx, vz);
    const { with: one, state } = this, { stick } = state;
    if (!one || !stick || !(stick.id >= 0)) return void (this.held = 0), [vx, vz, runs];
    const [ux, uz] = [Math.sin(one.way), Math.cos(one.way)], to = vx * ux + vz * uz, much = slowed(one.far, runs);
    if (to <= 0 || much === 1 || one.far * Math.sin(Math.min(Math.PI / 2, one.off)) > Before) return [vx, vz, runs];
    if (much < 0.25) {
      this.held += dt;
      if (this.held > Pushes) return (this.held = 0), this.leaves(one.id), [vx, vz, runs];
      if (this.haltedBy !== stick) Object.assign(this, { haltedBy: stick, faces: { id: one.id, for: Faces } });
    }
    const round = Math.abs(state.aside) > 0.5 ? 1 : much, on = to * much;
    return [ux * on + (vx - ux * to) * round, uz * on + (vz - uz * to) * round, runs && much > 0.6];
  }
}
