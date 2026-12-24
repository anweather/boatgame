// How the people of the reef move. Every move of our own people is theirs too (its rows, laid on their longer bones); the water has its own, made by sums: hanging still, swimming with the whole body, turning, darting, sitting in a current, sleeping tied to a kelp, holding a child, carrying a load, greeting, and what a body does when it is glad, afraid, angry or laughs. Needs no browser.
import { Still, about, add, back, between, brought, by, cross, dot, less, long, mix, mixed, soft, times, turned, unit } from './turns.js';

export const Bone = { Root: 0, Hips: 1, Thigh: [2, 6], Shin: [3, 7], Foot: [4, 8], Toes: [5, 9], Spine: 10, Chest: 11, Upper: 12, Shoulder: [13, 14], Arm: [15, 18], Fore: [16, 19], Hand: [17, 20], Neck: 21, Head: 22, Fingers: [23, 25], Tips: [24, 26] };
const X = [1, 0, 0], Y = [0, 1, 0], Z = [0, 0, 1], Round = Math.PI * 2, sin = Math.sin, cos = Math.cos;
const pitch = (a) => about(X, a), yaw = (a) => about(Y, a), roll = (a) => about(Z, a);
const breath = (t, every, off = 0) => sin((t / every) * Round + off);

export class Body {
  constructor(build, parents) {
    Object.assign(this, { build, parents, joints: build.joints });
    this.off = build.joints.map((j, i) => (parents[i] < 0 ? j : less(j, build.joints[parents[i]])));
    this.armLong = long(this.off[16]) + long(this.off[17]);
    this.legLong = long(this.off[3]) + long(this.off[4]);
    this.k = build.height / 1.76;
    this.rest();
  }

  rest() {
    this.q = this.joints.map(() => Still);
    this.hips = [0, 0, 0];
    this.whole = this.joints.map(() => Still);
    this.at = this.joints.map((j) => j);
    this.child = null;
    this.prop = null;
    return this;
  }

  solve(from = 0) {
    for (let i = from; i < this.q.length; i++) {
      const p = this.parents[i];
      if (p < 0) {
        this.whole[i] = this.q[i];
        this.at[i] = this.joints[i];
      } else {
        this.whole[i] = times(this.whole[p], this.q[i]);
        this.at[i] = add(this.at[p], turned(this.whole[p], this.off[i]));
        if (i === 1) this.at[i] = add(this.at[i], this.hips);
      }
    }
    return this;
  }

  turn(bone, q) {
    this.q[bone] = times(q, this.q[bone]);
    return this;
  }

  points(bone, whole) {
    this.whole[bone] = whole;
    this.q[bone] = times(back(this.whole[this.parents[bone]]), whole);
  }

  limb(first, to, bend, rest, restBend, over = 0.998) {
    const a = this.at[first], u = long(this.off[first + 1]), l = long(this.off[first + 2]), way = less(to, a), far = Math.max(0.15 * (u + l), Math.min(long(way), (u + l) * over)), n = unit(way), along = (u * u - l * l + far * far) / (2 * far), aside = Math.sqrt(Math.max(0, u * u - along * along));
    const b = unit(less(bend, by(n, dot(bend, n)))), mid = add(a, add(by(n, along), by(b, aside))), end = add(a, by(n, far));
    this.points(first, brought(rest, restBend, less(mid, a), b));
    this.at[first + 1] = add(a, turned(this.whole[first], this.off[first + 1]));
    this.points(first + 1, brought(rest, restBend, less(end, mid), b));
    this.at[first + 2] = add(this.at[first + 1], turned(this.whole[first + 1], this.off[first + 2]));
  }

  arm(s, v, bend, hand) {
    const x = s ? 1 : -1, chest = this.whole[Bone.Upper], here = (w) => turned(chest, [w[0] * x, w[1], w[2]]);
    this.limb(Bone.Arm[s], add(this.at[Bone.Arm[s]], by(here(v), this.armLong)), here(bend), [x, 0, 0], [0, 0, -1]);
    const h = Bone.Hand[s];
    if (hand) this.points(h, brought([x, 0, 0], [0, -1, 0], here(hand.along), here(hand.palm)));
    else this.whole[h] = times(this.whole[Bone.Fore[s]], this.q[h]);
    this.fingers(s, hand?.curl ?? 0.12);
    return this;
  }

  fingers(s, curl, tips = curl * 1.2) {
    const x = s ? 1 : -1;
    this.q[Bone.Fingers[s]] = about(Z, -x * curl);
    this.q[Bone.Tips[s]] = about(Z, -x * tips);
    this.solve(23);
    return this;
  }

  leg(s, v, bend, toes) {
    const x = s ? 1 : -1, hips = this.whole[Bone.Hips], here = (w) => turned(hips, [w[0] * x, w[1], w[2]]);
    this.limb(Bone.Thigh[s], add(this.at[Bone.Thigh[s]], by(here(v), this.legLong)), here(bend), [0, -1, 0], Z);
    const f = Bone.Foot[s];
    if (toes) {
      const n = here(toes), shin = turned(this.whole[Bone.Shin[s]], Y);
      this.points(f, brought(Z, Y, n, Math.abs(dot(n, shin)) > 0.97 ? turned(this.whole[Bone.Shin[s]], Z) : shin));
    } else this.whole[f] = times(this.whole[Bone.Shin[s]], this.q[f]);
    this.whole[f + 1] = times(this.whole[f], this.q[f + 1]);
    this.at[f + 1] = add(this.at[f], turned(this.whole[f], this.off[f + 1]));
    return this;
  }

  spine(a, side = 0, twist = 0) {
    for (const b of [10, 11, 12]) this.turn(b, times(yaw(twist / 3), times(roll(-side / 3), pitch(a / 3))));
    return this;
  }

  floats(t, much = 1, off = 0) {
    this.hips = [0.012 * breath(t, 7.3, off) * much, (0.035 * breath(t, 4.6, off) + 0.012 * breath(t, 2.9, off * 2)) * much, 0.016 * breath(t, 6.1, off + 1) * much];
    return this;
  }

  treads(t, much = 1, off = 0, lean = 0) {
    much *= this.build.treads ?? 1;
    for (const s of [0, 1]) {
      const a = (t / 3.1) * Round + (s ? Math.PI : 0) + off, out = 0.07 + 0.03 * cos(a);
      this.leg(s, [out, -0.90 + 0.06 * sin(a) * much, 0.12 + (0.20 * cos(a) + lean) * much], [0.25, 0.05, 1], [0.12, -0.80 - 0.2 * sin(a + 0.8), 0.55 + 0.4 * sin(a + 0.8)]);
    }
    return this;
  }

  sculls(s, t, off = 0, much = 1) {
    const a = (t / 2.6) * Round + off + s * 0.5;
    return this.arm(s, [0.34 + 0.07 * cos(a) * much, -0.78 + 0.03 * sin(a * 2), 0.20 + 0.09 * sin(a) * much], [0.8, -0.2, -0.8], { along: [0.55, -0.62 + 0.16 * sin(a), 0.48], palm: [-0.35 + 0.3 * cos(a), -0.6, 0.55 * cos(a)], curl: 0.20 + 0.10 * sin(a) });
  }
}

function still(b, t, off, lean = 0.05) {
  b.rest().floats(t, 1, off).turn(1, times(roll(0.025 * breath(t, 6.6, off)), pitch(lean + 0.03 * breath(t, 5.2, off))));
  return b.spine(-0.03 + 0.02 * breath(t, 4.6, off), 0.02 * breath(t, 8, off)).solve();
}

function swims(b, t, { every = 1.35, tilt = 1.36, wave = 1, pull = 1, turns = 0, near = 0, up = 0 } = {}) {
  const a = (t / every) * Round, w = 0.16 * wave;
  b.rest();
  b.hips = [0, 0.05 * sin(a + 0.4) * wave, 0];
  b.turn(1, times(roll(-turns * 0.8), times(yaw(turns * 0.25), pitch(tilt + w * 0.9 * sin(a)))));
  [10, 11, 12].forEach((i, k) => b.turn(i, times(roll(turns * 0.12), pitch(-w * 0.75 * sin(a + 0.55 + k * 0.35) - 0.03))));
  b.turn(21, pitch(-0.42 - up - w * 0.5 * sin(a + 1.5))).turn(22, pitch(-0.52 - w * 0.4 * sin(a + 1.7)));
  b.solve();
  for (const s of [0, 1]) {
    const lag = s * 0.18, k = sin(a - 0.9 - lag), f = sin(a - 1.9 - lag);
    b.leg(s, [0.07 + near * 0.02, -0.97 + 0.055 * Math.max(0, k) * wave, 0.20 * k * wave], [0.12, 0, 1], [0.10, -0.92, 0.12 + 0.5 * f * wave]);
    const u = (t / (every * 2.6) + s * 0.5) % 1, pulls = soft(u / 0.42) * (1 - soft((u - 0.62) / 0.38)), reach = 1 - pulls;
    if (pull > 0.5) b.arm(s, [0.20 + 0.42 * sin(Math.PI * pulls), 0.90 * reach - 0.86 * pulls, 0.10 + 0.30 * sin(Math.PI * pulls)], [1, 0.1, -0.3], { along: [0.12 + 0.3 * sin(Math.PI * pulls), reach - pulls * 0.9, 0.15], palm: [-0.25, -0.35 * sin(Math.PI * pulls), 1], curl: 0.03 });
    else b.arm(s, [0.17 + 0.03 * sin(a), -0.96, 0.02 + 0.06 * sin(a - 0.6)], [0.7, 0, -0.8], { along: [0.10, -1, 0.05 * sin(a)], palm: [-0.9, 0, 0.3], curl: 0.03 });
  }
  return b;
}

const speaking = (b, t, off, much = 1) => {
  still(b, t, off).treads(t, 0.8, off);
  const u = breath(t, 2.3, off), v = breath(t, 1.7, off + 2);
  b.arm(1, [0.30 + 0.08 * v, -0.28 + 0.12 * u * much, 0.60], [0.7, -0.9, -0.2], { along: [0.25 + 0.2 * v, 0.55 + 0.25 * u, 0.7], palm: [-0.5 - 0.2 * u, 0.55, 0.35], curl: 0.22 + 0.16 * v });
  b.arm(0, [0.36, -0.55 + 0.05 * v, 0.42], [0.8, -0.6, -0.4], { along: [0.35, 0.05 + 0.2 * v, 0.9], palm: [-0.2, 0.9, 0.2], curl: 0.2 });
  b.turn(22, times(roll(0.07 * v), pitch(0.05 * u))).solve(21);
  return b;
};

function idles(b, t, o) {
  const k = b.build.idle ?? 0, w = breath(t, 5.7, o), v = breath(t, 3.9, o + 1);
  still(b, t, o, k === 4 ? 0.20 : k === 6 ? 0.02 : 0.05);
  if (k === 6) b.turn(1, times(roll(0.10 * w), pitch(0.10)));
  b.turn(22, times(roll([0, 0.06, -0.08, 0.10, -0.05, 0.13, -0.16][k] + 0.02 * w), pitch(0.02 * v))).solve(1).treads(t, k === 6 ? 1.35 : k === 3 ? 0.6 : 0.8, o);
  if (k === 0) return b.sculls(0, t, o).sculls(1, t, o);
  if (k === 1) {
    b.arm(0, [0.02 + 0.02 * v, -0.38, 0.42], [0.95, -0.55, 0], { along: [-0.9, 0.18, 0.25], palm: [0.1, -0.2, -1], curl: 0.25 });
    return b.arm(1, [-0.02, -0.46, 0.46], [0.95, -0.5, 0], { along: [-0.95, 0.05, 0.2], palm: [0.1, 0.1, -1], curl: 0.3 });
  }
  if (k === 2) {
    b.arm(0, [0.36, -0.70, 0.02], [1, 0.05, -0.75], { along: [-0.55, -0.45, 0.45], palm: [-0.75, 0.1, -0.35], curl: 0.5 });
    return b.arm(1, [0.38, -0.70, 0.02], [1, 0.05, -0.75], { along: [-0.55, -0.45, 0.45], palm: [-0.75, 0.1, -0.35], curl: 0.5 });
  }
  if (k === 3) {
    b.arm(0, [-0.10, -0.62 + 0.01 * v, 0.46], [0.9, -0.5, -0.1], { along: [-0.75, -0.25, 0.5], palm: [-0.2, 0.75, -0.5], curl: 0.45 });
    return b.arm(1, [-0.10, -0.58 + 0.01 * v, 0.50], [0.9, -0.5, -0.1], { along: [-0.75, -0.30, 0.4], palm: [0.1, -0.8, -0.5], curl: 0.5 });
  }
  if (k === 4) {
    b.arm(0, [0.12, -0.84, -0.26], [0.8, 0.1, -1], { along: [-0.5, -0.8, -0.3], palm: [-0.3, 0.2, -1], curl: 0.3 });
    return b.arm(1, [0.20 + 0.03 * w, -0.52, 0.52], [0.8, -0.7, -0.2], { along: [0.05, 0.2, 1], palm: [-0.6, -0.7, 0.1], curl: 0.25 + 0.05 * v });
  }
  if (k === 5) {
    b.arm(0, [0.30, -0.74, 0.22], [0.85, -0.1, -0.8], { along: [0.25, -0.85, 0.45], palm: [-0.75, -0.2, 0.2], curl: 0.35 });
    return b.arm(1, [0.02, -0.34, 0.44], [0.95, -0.6, 0], { along: [-0.6, 0.55, 0.1], palm: [0.1, 0.1, -1], curl: 0.35 });
  }
  b.arm(0, [0.62 + 0.05 * w, -0.40 + 0.10 * v, 0.24], [0.8, 0, -0.8], { along: [0.8, -0.1 + 0.3 * v, 0.4], palm: [0, -1, 0.2], curl: 0.06 });
  return b.arm(1, [0.58 + 0.05 * v, -0.30 + 0.10 * w, 0.30], [0.8, 0, -0.8], { along: [0.75, 0.1 + 0.3 * w, 0.4], palm: [0, -1, 0.2], curl: 0.06 });
}

export function grips(b, act, t) {
  const g = b.build.grips;
  if (!g || !['hanging still', 'speaking', 'listening', 'angry, made large', 'sitting in a current'].includes(act)) return;
  const [s, how] = g, w = breath(t, 6.3, s);
  if (how === 'upright') b.arm(s, [0.26, -0.42 + 0.01 * w, 0.52], [0.85, -0.6, -0.2], { along: [-0.15, 0.08, 1], palm: [-1, 0, -0.15] });
  else b.arm(s, [0.32, -0.88, 0.16 + 0.01 * w], [0.8, 0, -0.8], { along: [0.12, -1, 0.08], palm: [-0.8, 0, -0.2] });
  b.fingers(s, 1.15, 1.45);
}

export const Water = {
  'hanging still': (b, t, o = 0) => idles(b, t, o),
  swimming: (b, t) => swims(b, t),
  turning: (b, t) => swims(b, t, { every: 1.2, tilt: 1.15, turns: 0.75 + 0.1 * breath(t, 3), near: 1 }),
  darting: (b, t) => swims(b, t, { every: 0.46, tilt: 1.46, wave: 1.15, pull: 0, up: 0.22 }),
  'sitting in a current': (b, t, o = 0) => {
    const g = breath(t, 5.3, o) * 0.6 + breath(t, 3.1, o + 1) * 0.4;
    b.rest();
    b.hips = [0, -b.joints[2][1] + 0.12 * b.k, -0.08 * b.k];
    b.turn(1, times(roll(0.05 * g), pitch(-0.16 + 0.03 * g))).spine(0.10 + 0.05 * g, 0.09 * g + 0.04).turn(22, roll(-0.05 * g)).solve();
    b.leg(0, [0.02, -0.46, 0.62], [0.1, 1, 0.6], [0.1, -0.45, 1]);
    b.leg(1, [0.00, -0.40, 0.72], [0.05, 1, 0.5], [0.05, -0.1, 1]);
    b.arm(1, [0.42, -0.76, -0.14], [0.8, 0, -0.8], { along: [0.45, -0.75, -0.5], palm: [0, -0.7, 0.6], curl: 0.5 });
    return b.arm(0, [-0.05, -0.38, 0.60], [0.9, -0.4, 0], { along: [-0.6, -0.15, 0.75], palm: [0, -1, 0], curl: 0.35 });
  },
  'sleeping, tied to a kelp': (b, t, o = 0) => {
    const g = breath(t, 7.5, o), h = breath(t, 5.1, o + 2);
    b.rest();
    b.hips = [0.05 * g, 0.03 * h, 0.04 * h];
    b.turn(1, times(roll(0.12 * g), pitch(0.26 + 0.05 * h))).spine(0.34 + 0.03 * h, 0.06 * h).turn(21, pitch(0.25)).turn(22, times(roll(0.16 + 0.04 * g), pitch(0.30))).solve();
    for (const s of [0, 1]) {
      b.leg(s, [0.12 + 0.02 * g, -0.82 + 0.02 * h, 0.06 - (s ? 0.12 : 0.02)], [0.3, 0, 1], [0.1, -0.95, 0.30]);
      b.arm(s, [0.34 + 0.03 * h, -0.06 + 0.05 * g - 0.12 * s, 0.66], [0.8, -0.8, 0], { along: [0.15, -0.35, 0.9], palm: [-0.1, -1, -0.2], curl: 0.42 });
    }
    return b;
  },
  'holding a child': (b, t, o = 0) => {
    still(b, t, o, 0.0).treads(t, 0.7, o);
    b.turn(22, times(yaw(-0.35), times(roll(-0.14), pitch(0.16)))).solve(21);
    b.arm(0, [0.02, -0.62 + 0.01 * breath(t, 2.6), 0.40], [0.9, -0.5, -0.2], { along: [-0.95, -0.05, 0.3], palm: [0.1, 0.9, -0.3], curl: 0.4 });
    b.arm(1, [-0.24, -0.44, 0.66], [0.9, -0.7, 0.1], { along: [-0.9, 0.3, 0.05], palm: [0, 0.05, -1], curl: 0.35 });
    b.child = { at: [-0.10 * b.k, 0.97 * b.k, 0.27 * b.k], yaw: 2.2 };
    return b;
  },
  'held, as a child': (b, t, o = 0) => {
    b.rest();
    b.turn(1, pitch(0.10)).spine(0.16).turn(22, times(roll(0.30), pitch(0.15 + 0.03 * breath(t, 4)))).solve();
    for (const s of [0, 1]) {
      b.leg(s, [0.42, -0.42, 0.46], [0.9, 0.6, 0.5], [0.1, -0.7, 0.4]);
      b.arm(s, [0.22, 0.10 + 0.04 * s, 0.70], [0.9, -0.5, 0], { along: [-0.5, 0.4, 0.75], palm: [-0.4, 0, 0.8], curl: 0.35 });
    }
    return b;
  },
  'carrying a load': (b, t, o = 0) => {
    const a = (t / 1.9) * Round;
    b.rest().floats(t, 0.8, o).turn(1, pitch(0.42 + 0.06 * sin(a))).spine(-0.16 - 0.05 * sin(a + 0.6)).turn(21, pitch(-0.10)).turn(22, pitch(-0.16)).solve();
    for (const s of [0, 1]) {
      const k = sin(a - 0.7 + s * Math.PI);
      b.leg(s, [0.08, -0.90 + 0.05 * Math.max(0, k), 0.20 * k - 0.05], [0.15, 0, 1], [0.1, -0.85, 0.3 + 0.35 * sin(a - 1.6 + s * Math.PI)]);
      b.arm(s, [-0.04, -0.34, 0.56], [1, -0.6, 0], { along: [-0.62, -0.2, 0.72], palm: [-0.55, 0.7, -0.3], curl: 0.35 });
    }
    b.prop = 'load';
    return b;
  },
  greeting: (b, t, o = 0) => {
    const u = soft(Math.min(1, t / 0.8)), w = breath(t, 2.8, o);
    still(b, t, o, 0.02).treads(t, 0.7, o);
    b.turn(22, pitch(0.16 * soft(t / 1.4) * (1 - soft((t - 1.8) / 0.9)))).solve(21);
    for (const s of [0, 1]) b.arm(s, mixed([0.42, -0.62, 0.26], [0.34 + 0.03 * w, -0.02 + 0.03 * w, 0.58], u), [0.75, -0.95, -0.1], { along: mixed([0.72, -0.12, 0.62], [0.24, 1, 0.18], u), palm: mixed([0, -1, 0], [0.0, -0.12, 1], u), curl: 0.02 });
    return b;
  },
  speaking,
  'upside down, not noticing': (b, t, o = 0) => {
    b.rest().floats(t, 1.2, o);
    b.turn(1, times(roll(0.10 * breath(t, 6, o)), pitch(Math.PI - 0.14))).spine(-0.10).turn(21, pitch(-0.20)).turn(22, pitch(-0.24)).solve();
    for (const s of [0, 1]) {
      b.leg(s, [0.14, -0.70 - 0.10 * s, 0.26 - 0.34 * s], [0.3, 0.1, 1], [0.1, -0.9, 0.3]);
      b.arm(s, [0.42 + 0.03 * breath(t, 3, s), -0.36, 0.44], [0.8, -0.3, -0.6], { along: [0.35, 0.2, 0.9], palm: [-0.2, 0.7, 0.4], curl: 0.2 });
    }
    return b;
  },
  listening: (b, t, o = 0) => {
    still(b, t, o, 0.10).treads(t, 0.6, o).sculls(0, t, o, 0.6);
    b.turn(22, times(roll(0.16 + 0.02 * breath(t, 5, o)), pitch(0.05))).solve(21);
    return b.arm(1, [0.02, -0.46, 0.42], [0.9, -0.5, -0.1], { along: [-0.75, 0.25, 0.4], palm: [-0.2, -0.3, -1], curl: 0.3 });
  },
  'glad, all of it': (b, t, o = 0) => {
    const a = (t / 1.5) * Round;
    b.rest().floats(t, 1.4, o).turn(1, times(yaw(0.22 * sin(a / 2)), pitch(-0.10))).spine(-0.16 + 0.07 * sin(a), 0.13 * sin(a / 2)).turn(22, times(roll(-0.12 * sin(a / 2)), pitch(-0.10))).solve().treads(t * 1.5, 1.1, o);
    for (const s of [0, 1]) b.arm(s, [0.62 + 0.08 * sin(a + s), 0.24 + 0.16 * sin(a + s * 0.6), 0.42], [0.6, -1, -0.2], { along: [0.55, 0.85, 0.2], palm: [-0.25, 0.1, 1], curl: 0.02 });
    return b;
  },
  'afraid, drawn in': (b, t, o = 0) => {
    const j = 0.006 * sin(t * 37) + 0.004 * sin(t * 51 + 1);
    b.rest();
    b.hips = [j, 0.02 * breath(t, 4, o), -0.10 * b.k];
    b.turn(1, times(yaw(0.38), pitch(0.10))).spine(0.52 + j).turn(21, pitch(-0.10)).turn(22, times(yaw(-0.38), pitch(-0.32 + j))).solve();
    b.leg(0, [0.05, -0.50, 0.36], [0.1, 0.5, 1], [0, -0.9, 0.3]).leg(1, [0.05, -0.60, 0.28], [0.1, 0.4, 1], [0, -0.9, 0.3]);
    b.arm(0, [-0.18, -0.10, 0.44], [0.8, -0.9, 0], { along: [-0.35, 0.92, 0.1], palm: [0.1, -0.15, 1], curl: 0.30 });
    return b.arm(1, [-0.14, -0.34, 0.40], [0.8, -0.9, 0], { along: [-0.75, 0.6, 0.1], palm: [0, 0, 1], curl: 0.45 });
  },
  'angry, made large': (b, t, o = 0) => {
    const a = breath(t, 1.1, o);
    b.rest().floats(t, 0.4, o).turn(1, pitch(0.16)).spine(-0.10 + 0.015 * a).turn(21, pitch(0.02)).turn(22, pitch(0.10)).solve();
    for (const s of [0, 1]) {
      b.leg(s, [0.30, -0.88, 0.05 - 0.14 * s], [0.4, 0, 1], [0.35, -0.6, 0.7]);
      b.arm(s, [0.70, -0.42 + 0.015 * a, 0.28], [0.7, 0.35, -0.9], { along: [0.62, -0.58, 0.55], palm: [-0.25, -0.35, 0.9], curl: 0.02 });
    }
    return b;
  },
  'laughing at it': (b, t, o = 0) => {
    const h = Math.abs(sin(t * 5.2)) * (0.6 + 0.4 * breath(t, 3.4, o));
    b.rest().floats(t, 1, o);
    b.hips[1] += 0.02 * h;
    b.turn(1, times(roll(0.12), pitch(-0.05 + 0.03 * h))).spine(0.18 + 0.09 * h, -0.10).turn(22, times(roll(-0.20), pitch(-0.26 + 0.09 * h))).solve().treads(t * 1.2, 0.9, o);
    b.arm(0, [-0.26, -0.55, 0.30], [0.9, -0.3, -0.2], { along: [-0.9, 0, 0.2], palm: [0, 0, -1], curl: 0.3 });
    return b.arm(1, [0.36, -0.10 + 0.04 * h, 0.55], [0.8, -0.9, 0], { along: [0.30, 0.8, 0.45], palm: [-0.4, 0.5, 0.6], curl: 0.15 + 0.25 * h });
  },
  'treading, head in the air': (b, t, o = 0) => {
    still(b, t, o, 0.02).treads(t, 0.8, o).sculls(0, t, o, 1.2);
    return b.arm(1, [0.10, -0.24 + 0.02 * breath(t, 3, o), 0.50], [0.9, -0.8, 0], { along: [0.05, 0.75, 0.65], palm: [-0.2, -0.65, 0.75], curl: 0.10 });
  },
  'holding up a fire': (b, t) => {
    const w = 0.012 * breath(t, 4.8);
    b.rest().turn(10, pitch(0.02 + w)).turn(22, pitch(0.02)).solve();
    b.arm(0, [0.14, -0.72, 0.30], [0.8, -0.2, -0.8], { along: [-0.1, -0.5, 0.85], palm: [-0.8, -0.4, 0], curl: 0.2 });
    return b.arm(1, [0.02, 0.10 + w, 0.62], [0.9, -0.8, 0], { along: [-0.1, 0.1, 1], palm: [-1, 0, 0], curl: 0.9 });
  },
  'holding out a bell': (b, t, o = 0) => {
    still(b, t, o, 0.10).treads(t, 0.7, o);
    b.turn(22, pitch(0.02)).solve(21);
    for (const s of [0, 1]) b.arm(s, [0.02 + 0.08 * s, 0.02 + 0.02 * breath(t, 3, o), 0.78], [0.9, -0.6, 0], { along: [-0.1, 0.35, 0.9], palm: [-0.85, 0.2, 0.1], curl: 0.22 });
    b.prop = 'bell';
    return b;
  },
};
Object.assign(Water, {
  'shaking out a cloth': (b, t, o = 0) => {
    const u = ((t + o) / 1.7) % 1, up = soft(u / 0.45) * (1 - soft((u - 0.5) / 0.16));
    still(b, t, o, 0.10 - 0.12 * up).treads(t, 0.8, o);
    b.turn(22, pitch(0.10 - 0.16 * up)).solve(21);
    for (const s of [0, 1]) b.arm(s, [0.20, -0.34 + 0.44 * up, 0.72 - 0.10 * up], [0.9, -0.7, 0], { along: [0.05, 0.1 + 0.5 * up, 0.9], palm: [0, -1, 0.2], curl: 1.0 });
    return b;
  },
  'asleep, wrapped in a leaf': (b, t, o = 0) => {
    const g = breath(t, 6.5, o), h = breath(t, 9.1, o + 2);
    b.rest();
    b.hips = [0.02 * h, 0.015 * g, 0.02 * h];
    b.turn(1, times(yaw(0.95 + 0.06 * h), pitch(0.10))).spine(0.34 + 0.035 * g, 0.10).turn(21, pitch(0.22)).turn(22, times(roll(0.24), pitch(0.34 + 0.02 * g))).solve();
    b.leg(0, [0.0, -0.985, 0.04], [0.05, 0.1, 1], [0.05, -0.95, 0.1]).leg(1, [-0.02, -0.965, 0.08], [0.05, 0.1, 1], [0.05, -0.95, 0.1]);
    b.arm(0, [-0.16, 0.10, 0.34], [0.35, -1, 0.1], { along: [-0.1, 0.95, 0.1], palm: [0.6, 0.2, -0.7], curl: 0.35 });
    return b.arm(1, [-0.34, 0.02, 0.36], [0.35, -1, 0.1], { along: [-0.3, 0.9, 0.1], palm: [-0.6, 0.2, -0.6], curl: 0.4 });
  },
  'shouting, arms flung': (b, t, o = 0) => {
    const a = breath(t, 0.9, o), k = Math.max(0, sin(t * 6.1 + o));
    b.rest().floats(t, 0.5, o).turn(1, pitch(0.34 + 0.05 * k)).spine(0.10 + 0.05 * k).turn(21, pitch(-0.12)).turn(22, pitch(-0.22 + 0.10 * k)).solve();
    for (const s of [0, 1]) {
      b.leg(s, [0.34, -0.80, -0.12 - 0.16 * s], [0.4, 0, 1], [0.35, -0.8, 0.2]);
      b.arm(s, [0.72, 0.16 + 0.16 * a * (s ? 1 : -1) + 0.14 * k, 0.34], [0.6, -0.8, -0.6], { along: [0.55, 0.75, 0.35], palm: [-0.35, 0.35, 0.85], curl: 0.02 });
    }
    return b;
  },
  'shouting, pointing at it': (b, t, o = 0) => {
    const k = Math.max(0, sin(t * 7.3 + o)) ** 2;
    b.rest().floats(t, 0.5, o).turn(1, times(yaw(-0.18), pitch(0.36 + 0.06 * k))).spine(0.12, 0, -0.1).turn(21, pitch(-0.12)).turn(22, pitch(-0.24 + 0.12 * k)).solve();
    b.leg(0, [0.26, -0.84, 0.14], [0.4, 0, 1], [0.35, -0.8, 0.2]).leg(1, [0.30, -0.80, -0.24], [0.4, 0, 1], [0.3, -0.9, 0]);
    b.arm(1, [0.02, -0.02 + 0.05 * k, 0.80 + 0.14 * k], [0.8, -0.8, 0], { along: [-0.05, 0.02, 1], palm: [-0.4, -0.9, 0], curl: 0.0 });
    return b.arm(0, [0.50, 0.42, 0.36], [0.7, -0.9, -0.3], { along: [0.1, 0.95, 0.2], palm: [-0.2, 0.3, 0.9], curl: 0.7 });
  },
  'taking it badly': (b, t, o = 0) => {
    const a = breath(t, 1.3, o);
    b.rest().floats(t, 0.5, o).turn(1, pitch(-0.06)).spine(-0.16 + 0.02 * a).turn(21, pitch(0.10)).turn(22, times(yaw(0.12), pitch(0.24))).solve();
    for (const s of [0, 1]) b.leg(s, [0.28, -0.90, 0.02 - 0.12 * s], [0.4, 0, 1], [0.3, -0.7, 0.6]);
    b.arm(0, [-0.16, -0.40, 0.44], [0.95, -0.5, 0], { along: [-0.95, 0.10, 0.2], palm: [0, 0.1, -1], curl: 1.2 });
    return b.arm(1, [-0.14, -0.50, 0.50], [0.95, -0.5, 0], { along: [-0.95, 0.05, 0.2], palm: [0, 0.1, -1], curl: 1.2 });
  },
  'leading by the wrist': (b, t) => {
    swims(b, t, { every: 0.95, tilt: 1.30, wave: 1.1, pull: 0 });
    b.arm(1, [0.06, 0.86, 0.22], [1, 0.1, -0.3], { along: [0.05, 1, 0.1], palm: [-0.3, 0, 1], curl: 0.05 });
    b.arm(0, [0.34, -0.90, -0.24], [0.8, 0, -0.8], { along: [0.15, -1, -0.15], palm: [-0.8, 0, 0.4], curl: 1.25 });
    b.turn(22, yaw(0.35)).solve(21);
    return b.fingers(0, 1.25, 1.4);
  },
  'led by the wrist': (b, t) => {
    const g = breath(t, 2.2);
    b.rest().turn(1, pitch(0.95 + 0.04 * g)).spine(-0.10).turn(21, pitch(-0.3)).turn(22, pitch(-0.35)).solve();
    for (const s of [0, 1]) b.leg(s, [0.10, -0.95, -0.12 + 0.10 * sin(t * 3 + s * 2.6)], [0.1, 0, 1], [0.1, -0.95, 0.1]);
    b.arm(0, [0.25, -0.75, 0.35], [0.8, 0, -0.8], { along: [0.2, -0.8, 0.5], palm: [-0.8, 0, 0.2], curl: 0.3 });
    return b.arm(1, [0.10, 0.80, 0.52], [0.9, -0.3, -0.4], { along: [0.05, 0.8, 0.6], palm: [0, -0.6, 0.8], curl: 0.35 });
  },
});
export const Theirs = Object.keys(Water);
export const ByFeeling = { calm: 'hanging still', glad: 'glad, all of it', afraid: 'afraid, drawn in', angry: 'angry, made large', joke: 'laughing at it' };

export class Rows {
  constructor(said, bytes) {
    this.acts = Object.fromEntries(said.acts.map((a) => [a.name, a]));
    this.wide = 73;
    this.likes = {};
    for (const [name, m] of Object.entries(said.moves)) {
      const n = said.rows * this.wide, all = new Float32Array(n);
      for (let c = 0, i = 0; c < this.wide; c++) for (let r = 0, was = 0; r < said.rows; r++, i++) {
        was += ((bytes[m.at + i] | (bytes[m.at + n + i] << 8)) << 16) >> 16;
        all[r * this.wide + c] = was / (c < 69 ? 4095 : c < 72 ? 4096 : 255);
      }
      this.likes[name] = { rows: all, joints: m.joints, leg: m.leg };
    }
  }

  lay(b, name, t, like = b.build.like) {
    const a = this.acts[name], { rows, joints, leg } = this.likes[like], n = a.rows, u = a.loops ? (t / a.seconds - Math.floor(t / a.seconds)) * n : Math.min(1, Math.max(0, t / a.seconds)) * (n - 1), k = Math.min(Math.floor(u), n - 1), next = a.loops ? (k + 1) % n : Math.min(k + 1, n - 1), s = u - k;
    b.rest();
    const at = (r, i) => {
      const o = (a.row + r) * this.wide + i * 3, [x, y, z] = [rows[o], rows[o + 1], rows[o + 2]];
      return [x, y, z, Math.sqrt(Math.max(0, 1 - x * x - y * y - z * z))];
    };
    for (let i = 0; i < 23; i++) b.q[i] = between(at(k, i), at(next, i), s);
    const share = (b.joints[2][1] - b.joints[4][1]) / leg, o = (a.row + k) * this.wide + 69, p = (a.row + next) * this.wide + 69;
    b.hips = [0, 1, 2].map((c) => mix(rows[o + c], rows[p + c], s) * share);
    if (!b.build.ours) for (const side of [0, 1]) {
      b.q[Bone.Fingers[side]] = about(Z, side ? -0.30 : 0.30);
      b.q[Bone.Tips[side]] = about(Z, side ? -0.36 : 0.36);
    }
    return b.solve();
  }
}
