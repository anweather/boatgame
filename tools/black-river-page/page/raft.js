// The raft drawn as the game makes her (raft.json, as the crossing's page has her), her mast with its furled sail coming down about its foot, and what lies on her: the pole, the paddle, the rope on its post, the ember in its lidded pot, the lamp on its hook; and the shapes one holds.
import { Shapes, luck } from './cave/tubes.js';

const Wood = [0.36, 0.24, 0.12, 0.1], Pale = [0.5, 0.38, 0.22, 0.1], Hemp = [0.42, 0.31, 0.17, 0.05], Clay = [0.24, 0.12, 0.07, 0.25], Iron = [0.07, 0.065, 0.06, 0.6];
const add = (a, b, k = 1) => a.map((v, i) => v + b[i] * k), unit = (v) => v.map((x) => x / (Math.hypot(...v) || 1));

export function facesOf(told, name) {
  const { corners, faces } = told[name], bytes = Uint8Array.from(atob(faces), (c) => c.charCodeAt(0)), view = new DataView(bytes.buffer), v = new Array(corners * 10);
  for (let i = 0; i < corners; i++) {
    const o = i * 12, look = told.looks[view.getInt16(o + 6, true)];
    for (let k = 0; k < 3; k++) {
      v[i * 10 + k] = view.getInt16(o + k * 2, true) / told.scale;
      v[i * 10 + 3 + k] = view.getInt8(o + 8 + k) / 127;
      v[i * 10 + 6 + k] = look[k] * 0.9;
    }
    v[i * 10 + 9] = 0.1;
  }
  const s = new Shapes();
  s.v = v;
  return s;
}

export const bodyOf = (raft) => {
  const c = Math.cos(raft.yaw), s = Math.sin(raft.yaw), { x, y, z } = raft.at;
  return new Float32Array([c, raft.lean, -s, 0, 0, 1, 0, 0, s, -raft.dip, c, 0, x, y, z, 1]);
};

export function times(a, b) {
  const out = new Float32Array(16);
  for (let c = 0; c < 4; c++) for (let r = 0; r < 4; r++) for (let k = 0; k < 4; k++) out[c * 4 + r] += a[k * 4 + r] * b[c * 4 + k];
  return out;
}

export function mastAt(stands) {
  const a = (1 - stands) * 1.5, c = Math.cos(a), s = Math.sin(a);
  return new Float32Array([1, 0, 0, 0, 0, c, -s, 0, 0, s, c, 0, 0, 0.14 * (1 - stands), 1.4, 1]);
}

export function furled(told) {
  const s = facesOf(told, 'pole'), high = told.top - 0.4;
  s.tube(Array.from({ length: 13 }, (_, i) => [(i - 6) * 0.31, high, 0.1]), 0.034, Pale, 8);
  s.tube(Array.from({ length: 25 }, (_, i) => [(i - 12) * 0.145, high - 0.1 - 0.025 * Math.sin(i * 1.7), 0.14 + 0.015 * Math.sin(i * 2.3)]), Array.from({ length: 25 }, (_, i) => 0.105 + 0.02 * Math.sin(i * 1.57) - (i === 0 || i === 24 ? 0.05 : 0)), [0.5, 0.45, 0.33, 0.02], 10);
  for (let i = -5; i <= 5; i++) s.tube(Array.from({ length: 9 }, (_, k) => [i * 0.3, high - 0.09 + 0.135 * Math.cos(k * 0.785), 0.135 + 0.135 * Math.sin(k * 0.785)]), 0.009, Hemp, 5);
  return s;
}

export function pole(s, from, to) {
  const n = 9, w = [0, 1, 2].map((k) => (to[k] - from[k]) / n);
  s.tube(Array.from({ length: n + 1 }, (_, i) => from.map((v, k) => v + w[k] * i + (k === 1 ? 0.004 * Math.sin(i * 2.1) : 0))), Array.from({ length: n + 1 }, (_, i) => 0.023 - 0.0008 * i + 0.002 * luck(i, 7)), Pale, 9);
  for (const i of [2, 5, 7]) s.ball(from.map((v, k) => v + w[k] * i), [0.026, 0.024, 0.026], Pale, 0, i, 6);
  s.tube([to, add(to, unit(w), 0.12)], [0.021, 0.008], Iron, 7);
  return s;
}

export function paddle(s, top, way, side) {
  const w = unit(way), at = (d) => add(top, w, d);
  s.tube([add(top, side, -0.09), add(top, side, 0.09)], 0.017, Wood, 8);
  s.tube([top, at(0.4), at(0.85), at(1.05)], [0.015, 0.016, 0.017, 0.022], Wood, 9);
  const flat = [w[1] * side[2] - w[2] * side[1], w[2] * side[0] - w[0] * side[2], w[0] * side[1] - w[1] * side[0]], shape = [[0.98, 0.02], [1.1, 0.07], [1.25, 0.095], [1.45, 0.1], [1.58, 0.075], [1.62, 0.02]];
  for (const m of [-1, 1]) for (let i = 0; i + 1 < shape.length; i++) {
    const [d, r] = shape[i], [e, q] = shape[i + 1], n = flat.map((v) => v * m), thick = 0.009 * m, a = add(add(at(d), side, -r), flat, thick), b = add(add(at(d), side, r), flat, thick), c = add(add(at(e), side, -q), flat, thick), f = add(add(at(e), side, q), flat, thick);
    s.tri(a, b, c, n, n, n, Wood);
    s.tri(b, f, c, n, n, n, Wood);
  }
  return s;
}

export function lantern(s, at, lit) {
  const [x, y, z] = at;
  s.tube([[x, y - 0.1, z], [x, y - 0.085, z]], [0.062, 0.058], Iron, 10);
  s.ball([x, y - 0.075, z], [0.04, 0.022, 0.04], Clay, 0, 0, 7);
  for (let k = 0; k < 4; k++) {
    const a = k * 1.571 + 0.78, c = Math.cos(a) * 0.056, d = Math.sin(a) * 0.056;
    s.tube([[x + c, y - 0.09, z + d], [x + c, y + 0.085, z + d]], 0.0045, Iron, 5);
  }
  s.tube([[x, y + 0.08, z], [x, y + 0.1, z], [x, y + 0.13, z]], [0.068, 0.055, 0.016], Iron, 10);
  s.tube(Array.from({ length: 9 }, (_, i) => [x + 0.045 * Math.cos((i / 8) * Math.PI), y + 0.13 + 0.06 * Math.sin((i / 8) * Math.PI), z]), 0.0045, Iron, 5);
  if (!lit) s.tube([[x, y - 0.06, z], [x, y - 0.035, z]], [0.004, 0.002], [0.03, 0.02, 0.02, 0], 5);
  return s;
}

export function onDeck(crew, lamp, swing) {
  const s = new Shapes();
  if (crew.every((c) => c.polesFree)) pole(s, [-0.98, 0.1, -2.05], [-0.94, 0.1, 2.0]);
  if (crew.every((c) => c.paddleFree)) paddle(s, [0.94, 0.09, -1.35], [0.02, 0.004, 1], [0, 0.35, 0.02].map((v, i) => (i === 0 ? 0.94 : v)));
  if (crew.every((c) => c.ropeFree)) for (let k = 0; k < 4; k++) s.tube(Array.from({ length: 17 }, (_, i) => [(0.13 + 0.012 * (k % 2)) * Math.cos(i * 0.3927), 0.12 + k * 0.055 + 0.01 * Math.sin(i), -1.78 + (0.13 + 0.012 * (k % 2)) * Math.sin(i * 0.3927)]), 0.017, Hemp, 6);
  const e = [-0.38, 0.05, 1.6];
  s.tube([e, add(e, [0, 0.05, 0]), add(e, [0, 0.12, 0]), add(e, [0, 0.17, 0]), add(e, [0, 0.19, 0])], [0.07, 0.105, 0.11, 0.08, 0.075], Clay, 12);
  s.ball(add(e, [0, 0.185, 0]), [0.058, 0.014, 0.058], [0.9, 0.16, 0.02, 2], 0.4, 4, 7);
  s.tube([add(e, [0.11, 0.01, 0.06]), add(e, [0.13, 0.1, 0.075])], [0.075, 0.07], Clay, 10, 0.25);
  const own = new Shapes();
  own.tube([[0.95, -0.05, 1.78], [0.95, 0.4, 1.78], [0.95, 0.55, 1.77], [0.95, 0.56, 1.72]], [0.026, 0.021, 0.014, 0.01], Wood, 8);
  if (!lamp.holder && !lamp.lost) lantern(own, lamp.hangs ? [0.95 + swing[0], 0.36, 1.72 + swing[1]] : [lamp.lies.x, 0.17, lamp.lies.z], lamp.lit);
  return [s, own];
}
