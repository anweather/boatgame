// A still noon on the way home: a grey hill nobody lives on, made here by sums (ribs, beds, a cliff to the sea), a sea cave in its foot, and the torch in one's hand, whose flame stands straight outside and leans in where the hill breathes.
import { linked, program, told } from './gl.js';
import { shared } from './shaders.js';
import { Shape, Thing, add, mix, noise, rough, soft, unit } from './shapes.js';

export const Mouth = [256, 300], Goes = 38, Stops = 23, Start = 40;
const Heart = [312, 648], Wide = 460, Deep = 350, Grey = [0.118, 0.123, 0.127], Pale = [0.172, 0.175, 0.17], Scrub = [0.07, 0.09, 0.042], Black = [0.045, 0.044, 0.043];
const tones = (a, b, u) => a.map((v, k) => mix(v, b[k], Math.max(0, Math.min(1, u))));

export function shoreAt(x, z) {
  const dx = (x - Heart[0]) / Wide, dz = (z - Heart[1]) / Deep, a = Math.atan2(dx, dz);
  return Math.hypot(dx, dz) * (1 + 0.075 * noise(Math.cos(a) * 2.6 + 9, Math.sin(a) * 2.6 + 4) + 0.03 * noise(Math.cos(a) * 9, Math.sin(a) * 9 + 3) + 0.012 * noise(Math.cos(a) * 31, Math.sin(a) * 31));
}

export function hillAt(x, z) {
  const u = 1 - shoreAt(x, z);
  if (u <= 0) return -9;
  const ribs = 1 - Math.abs(noise(x / 96 + 3, z / 96)), fine = 1 - Math.abs(noise(x / 34, z / 34 + 8)), cliff = 27 + 13 * noise(x / 60, z / 60, 4), rise = 232 * (0.62 * soft(u * 0.98) + 0.38 * u ** 1.7) * (0.8 + 0.26 * ribs), shoulder = 34 * Math.exp(-(((x - 402) / 58) ** 2 + ((z - 566) / 62) ** 2));
  return cliff * soft(u / 0.035) + rise + shoulder + 13 * (fine - 0.6) * soft(u * 6) + 5 * rough(x / 15, z / 15, 1, 3) * soft(u * 9);
}

const fronts = new Map();
export function frontAt(x) {
  const key = Math.round(x * 4);
  if (fronts.has(key)) return fronts.get(key);
  let a = Heart[1] - Deep * 1.35, b = Heart[1];
  for (let k = 0; k < 26; k++) shoreAt(x, (a + b) / 2) < 1 ? (b = (a + b) / 2) : (a = (a + b) / 2);
  fronts.set(key, b);
  return b;
}
const offset = () => frontAt(Mouth[0]) - Mouth[1];

function tunnel(depth) {
  const u = depth / Goes;
  return { x: Mouth[0] + 5.5 * soft((u - 0.58) * 2.6), wide: mix(8.2, 3.6, soft(u * 1.5)) - 1.2 * soft((u - 0.7) * 3), high: mix(5.9, 4.4, soft(u * 2)) - 4.9 * soft((u - 0.66) * 2.9), low: -3.4 };
}

export function roofAt(depth) {
  return tunnel(Math.max(0, Math.min(Goes, depth))).high;
}

export function hill(small) {
  const far = new Shape(), near = new Shape(), cave = new Shape(), back = offset(), step = small ? 13 : 8, across = Math.ceil((Wide * 2.4) / step), rows = Math.ceil((Deep * 2.4) / step), x0 = Heart[0] - Wide * 1.2, z0 = Heart[1] - Deep * 1.2, half = small ? 90 : 138, own = (x, z, y, steep) => {
    const beds = noise(x / 40, y / 5.5, z / 40), green = soft((1.25 - steep) * 1.9) * soft((y - 18) / 30) * soft(0.75 + 1.2 * noise(x / 27, z / 27) + 0.7 * noise(x / 8, z / 8));
    return tones(tones(Grey, Pale, 0.5 + 0.7 * beds), Scrub, green * 0.85);
  };
  const covered = (x, z) => Math.abs(x - Mouth[0]) < half - step * 1.5 && z < frontAt(x) + 50 - step * 1.5;
  far.sheet(rows, across, (i, j) => {
    const x = x0 + i * step, z = z0 + j * step, y = hillAt(x, z), steep = Math.hypot(hillAt(x + 4, z) - hillAt(x - 4, z), hillAt(x, z + 4) - hillAt(x, z - 4)) / 8;
    return { p: [x, y, z - back], colour: own(x, z, y, steep), open: 0.75 + 0.25 * soft(1.4 - steep) };
  }, (i, j) => {
    const x = x0 + (i + 0.5) * step, z = z0 + (j + 0.5) * step;
    return !covered(x, z) && Math.min(shoreAt(x, z), shoreAt(x - step, z), shoreAt(x + step, z), shoreAt(x, z + step)) < 1;
  });
  const fine = small ? 2.1 : 1.35, wallRows = small ? 22 : 36, over = 14, face = (x, y) => {
    const z = frontAt(x), out = 2.6 * rough(x / 9, y / 13, 2, 4) + 1.5 * (1 - Math.abs(noise(x / 5.2, y / 24, 7))) + 0.7 * noise(x / 40, y / 2.1, 3) + 0.0045 * y * y * 0.4, eaves = 1.6 * soft((Math.hypot((x - Mouth[0]) / 10.5, (y - 6.2) / 3.6) - 1.4) * -1.4);
    return z + (out - eaves) * soft((half - 2 - Math.abs(x - Mouth[0])) / 30);
  };
  const mouthed = (x, y, by = 1) => {
    const a = Math.atan2(y - 1.1, x - Mouth[0]), t = tunnel(0), bent = 1 + 0.24 * noise(Math.cos(a) * 1.9 + 5, Math.sin(a) * 1.9);
    return ((x - Mouth[0]) / (t.wide * bent * by)) ** 2 + (y > 1.1 ? (y - 1.1) / ((t.high - 1.1) * bent * by) : (1.1 - y) / (4.5 * by)) ** 2;
  };
  near.sheet(wallRows + over, Math.round((half * 2) / fine), (i, j) => {
    const x = Mouth[0] - half + i * fine, top = hillAt(x, frontAt(x) + 7);
    if (j <= wallRows) {
      const y = mix(-6, top, (j / wallRows) ** 1.12), z = face(x, y), crack = soft((noise(x / 5.2, y / 24, 7) ** 2 * 9) + 0.25), roofed = soft((Math.sqrt(mouthed(x, y)) - 0.96) * 2.2);
      return { p: [x, y, z - back], colour: tones(own(x, z, y, 3), tones(Black, tones(Grey, Pale, 0.45 + 0.8 * noise(x / 40, y / 3.4, 3)), 0.75 + 0.25 * crack), 0.8 * soft((half - 2 - Math.abs(x - Mouth[0])) / 50)), open: mix(0.76, (0.78 + 0.22 * crack) * mix(0.35, 1, roofed), soft((half - 2 - Math.abs(x - Mouth[0])) / 45)), sun: 10 + Math.min(3, Math.sqrt(mouthed(x, y))) };
    }
    const q = ((j - wallRows) / over) ** 1.6 * 62, z = frontAt(x) + 7 + q, y = hillAt(x, z) + 0.7 * soft((60 - q) / 20);
    return { p: [x, y, z - back], colour: own(x, z, y, 0.6), open: 0.92, sun: 12 };
  }, (i, j) => {
    if (j >= wallRows) return true;
    const at = (k, l) => near.at.slice((l * (Math.round((half * 2) / fine) + 1) + k) * 3, (l * (Math.round((half * 2) / fine) + 1) + k) * 3 + 2), [a, b] = at(i, j), [c, d] = at(i + 1, j + 1);
    return mouthed((a + c) / 2, (b + d) / 2) > 0.3;
  });
  const round = small ? 26 : 44, deep = small ? 38 : 68;
  cave.sheet(deep, round, (i, j) => {
    const depth = (j / deep) * Goes, t = tunnel(depth), a = (i / round) * Math.PI * 2, c = Math.cos(a), s = Math.sin(a), key = [c * 1.7 + 20, s * 1.7 + 20, depth / 4.2], flare = j === 0 ? 1.22 : j === 1 ? 1.06 : 1, bent = (depth < 0.8 ? 1 + 0.24 * noise(c * 1.9 + 5, s * 1.9) : 1 + 0.24 * noise(c * 1.9 + 5, s * 1.9) * Math.exp(-depth / 4) + 0.3 * rough(...key, 4) * soft(depth / 3)) * flare;
    const x = t.x + c * t.wide * bent, y = 1.1 + (s > 0 ? s * (t.high - 1.1) : s * 4.5) * bent, z = j < 2 ? face(x, y) - back + (j ? 0.55 : -0.05) : Math.max(face(t.x, 2) - back, Mouth[1] - 3) + depth + 0.5 * noise(c * 5, s * 5, depth / 2);
    const day = Math.exp(-Math.max(0, depth - 1) / 8.5), soot = soft((s - 0.75) * 5) * 0.5;
    return { p: [x, y, z], colour: tones(tones(Pale.map((c) => c * 1.5), Black, 0.15 + 0.6 * noise(x / 3, y / 1.3, z / 3)), Black, soot), open: 0.8 * day + 0.002, sun: soft(1 - depth / 2.4) * 0.8 };
  }, undefined, true);
  return { far, near, cave };
}

export const smokeFrom = () => {
  const x = 402, z = 566;
  return [x, hillAt(x, z) - 5, z - offset()];
};

const flameVert = `
uniform mat4 seen;
uniform vec3 foot, tip, aside;
uniform vec2 size;
out vec2 uv;
void main() {
  uv = vec2(float(gl_VertexID & 1) * 2.0 - 1.0, float(gl_VertexID >> 1));
  float v = uv.y, bend = v * v;
  vec3 up = vec3(0.0, 1.0, 0.0), p = foot + up * (size.y * v * (1.0 - 0.55 * length(tip.xz) * v)) + vec3(tip.x, 0.0, tip.z) * (size.y * bend * 1.05) + aside * uv.x * size.x;
  gl_Position = seen * vec4(p, 1.0);
}`;
const flameFrag = `${shared.air}
in vec2 uv;
uniform float strong, salt;
out vec4 colour;
void main() {
  float v = uv.y, wob = (fbm(vec2(v * 2.4 - clock * 2.6, salt + clock * 0.35)) - 0.46) * 1.5 * v, w = (0.62 * pow(max(v, 0.0), 0.34) * pow(max(1.0 - v, 0.0), 0.75) + 0.03) * 1.25, x = (uv.x - wob) / max(w, 0.02), tongue = fbm(vec2(uv.x * 2.8 + salt, v * 2.2 - clock * 3.2));
  float body = smoothstep(1.0, 0.25, abs(x)) * smoothstep(0.0, 0.05, v) * smoothstep(0.98, 0.55, v + 0.5 * (0.52 - tongue)), core = smoothstep(0.85, 0.0, abs(x)) * smoothstep(0.75, 0.02, v);
  vec3 c = mix(vec3(0.95, 0.17, 0.02), vec3(1.0, 0.5, 0.09), body) + vec3(0.5, 0.42, 0.2) * core;
  colour = vec4(toned(c * strong).rgb * body, body * 0.55);
}`;

export class Torch {
  constructor(gl) {
    const stick = new Shape();
    stick.tube([[0, -0.52, 0], [0.004, -0.2, 0.002], [0, 0.02, 0]], (u) => 0.0135 + 0.002 * u, [0.23, 0.15, 0.085], 7);
    stick.turned([0, -0.005, 0], [[0.016, -0.055], [0.034, -0.03], [0.04, 0.02], [0.033, 0.062], [0.012, 0.075]], (i, j) => [0.05, 0.035, 0.024].map((c) => c * (0.7 + 0.5 * ((i * 7 + j * 3) % 5) / 5)), 9);
    for (let k = 0; k < 4; k++) stick.tube(Array.from({ length: 13 }, (_, i) => [0.038 * Math.cos(i * 0.523), -0.03 + k * 0.024 + 0.004 * Math.sin(i), 0.038 * Math.sin(i * 0.523)]), 0.0045, [0.16, 0.12, 0.07], 4);
    const hand = new Shape(), skin = [0.42, 0.25, 0.155];
    for (let k = 0; k < 4; k++) hand.tube(Array.from({ length: 7 }, (_, i) => [0.03 * Math.cos(2.5 - i * 0.62), -0.335 + k * 0.0215, 0.03 * Math.sin(2.5 - i * 0.62)]), (u) => 0.0115 - 0.002 * u, skin.map((c) => c * (0.95 + 0.05 * k)), 7);
    hand.tube([[-0.028, -0.345, 0.014], [-0.012, -0.3, 0.036], [0.012, -0.262, 0.03]], (u) => 0.0135 - 0.003 * u, skin, 7);
    hand.tube([[-0.034, -0.27, 0.006], [-0.042, -0.31, -0.004], [-0.052, -0.36, -0.03], [-0.07, -0.47, -0.1], [-0.095, -0.66, -0.19]], (u) => 0.03 + 0.008 * Math.sin(u * 3) + 0.006 * u, skin, 10);
    Object.assign(this, { gl, stick: new Thing(gl, stick), hand: new Thing(gl, hand), s: linked(gl, program(gl, { vert: flameVert, frag: flameFrag })), vao: gl.createVertexArray(), lean: [0, 0, 0], lit: 0, kept: [0, 0, 0] });
  }

  holds({ eye, f, r }, dt, leans, dark, clock, sway = 0) {
    const flat = unit([f[0], 0, f[2]]), low = Math.max(-0.35, Math.min(0.3, f[1])), up = [0, 1, 0], breath = 0.82 + 0.13 * Math.sin(clock * 1.1) + 0.08 * Math.sin(clock * 2.7 + 1);
    this.foot = add(add(add(eye, flat, 0.56), r, 0.235 + 0.006 * Math.sin(clock * 0.9) + sway * 0.01), up, -0.17 + low * 0.5 + 0.004 * Math.sin(clock * 1.7));
    const tilt = unit([flat[0] * 0.16 - r[0] * 0.1, 1, flat[2] * 0.16 - r[2] * 0.1]), s = unit([tilt[1] * flat[2] - tilt[2] * flat[1], tilt[2] * flat[0] - tilt[0] * flat[2], tilt[0] * flat[1] - tilt[1] * flat[0]]), a = [s[1] * tilt[2] - s[2] * tilt[1], s[2] * tilt[0] - s[0] * tilt[2], s[0] * tilt[1] - s[1] * tilt[0]];
    this.stick.body = this.hand.body = new Float32Array([...s, 0, ...tilt, 0, ...a, 0, ...this.foot, 1]);
    for (let k = 0; k < 3; k += 2) this.lean[k] += (leans[k] * breath - this.lean[k]) * (1 - Math.exp(-dt * 3));
    this.dark = dark;
    this.right = r;
    this.light = [...add(add(this.foot, up, 0.16), this.lean, 0.09), mix(0.05, 3.4, dark) * (0.93 + 0.07 * Math.sin(clock * 9) * Math.sin(clock * 5.3))];
  }

  draw(all, counted) {
    if (!this.foot) return;
    this.stick.torch = this.hand.torch = [...this.light.slice(0, 3), this.light[3] * 0.4];
    this.stick.draw(all, counted);
    this.hand.draw(all, counted);
  }

  burns(all, counted) {
    if (!this.foot) return;
    const { gl, s } = this;
    gl.useProgram(s.p);
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.ONE, gl.ONE_MINUS_SRC_ALPHA);
    gl.depthMask(false);
    gl.disable(gl.CULL_FACE);
    gl.bindVertexArray(this.vao);
    for (const [salt, wide, tall] of [[3, 0.1, 0.27], [11, 0.075, 0.21]]) {
      told(gl, s, { ...all, foot: add(this.foot, [0, 1, 0], 0.03), tip: this.lean, aside: this.right, size: [wide, tall], strong: mix(0.8, 0.72, this.dark), salt });
      gl.drawArrays(gl.TRIANGLE_STRIP, 0, 4);
      counted.draws++;
      counted.triangles += 2;
    }
    gl.depthMask(true);
    gl.disable(gl.BLEND);
  }
}
