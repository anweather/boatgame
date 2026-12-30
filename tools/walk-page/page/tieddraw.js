// What moves in hold the rope (page/tied.js), drawn anew each frame: ropes as round strands that lie, sag, hum and wind, the gutter that has slipped off its hook, the pole it is fished up with, the blue thread; the water that falls past it into the cloud or runs down the street once it hangs again; and the rags of cloud a gust lifts over the edge. Nothing of it is made where there is no rope to hold.
import { linked, program, told } from './gl.js';
import { shared } from './shaders.js';
import { buffered, strips } from './peak.js';

const Most = 26000, Wide = 11;
export const Hemp = [0.4, 0.31, 0.18], Blue = [0.04, 0.11, 0.52], Cane = [0.36, 0.3, 0.19], Dark = [0.16, 0.14, 0.11], Grey = [0.235, 0.21, 0.175];

export const solid = {
  vert: `uniform mat4 seen;
layout(location=0) in vec3 place;
layout(location=1) in vec3 facing;
layout(location=2) in vec3 tint;
layout(location=3) in vec2 lay;
out vec3 at, n, own;
out vec2 on;
void main() {
  at = place;
  n = facing;
  own = tint;
  on = lay;
  gl_Position = seen * vec4(place, 1.0);
}`,
  frag: `${shared.air}${shared.lit}
in vec3 at, n, own;
in vec2 on;
out vec4 colour;
void main() {
  vec3 way = normalize(n + vec3(0.0, 1e-6, 0.0)), c = max(own, 0.0);
  if (dot(way, eye - at) < 0.0) way = -way;
  if (on.y > -0.5) {
    float s = abs(fract(on.x * 19.0 + on.y * 3.0) - 0.5) * 2.0, wide = clamp(fwidth(on.x) * 38.0, 0.0, 1.0);
    c *= mix(0.3 + 0.86 * smoothstep(0.0, 0.62, s), 0.85, wide) * (0.9 + 0.2 * noise(vec2(on.x * 380.0, on.y * 24.0)));
    c *= 0.86 + 0.28 * noise(vec2(on.x * 60.0, on.y * 40.0));
  } else if (on.y > -1.5) c *= 0.8 + 0.4 * noise(at.xz * 23.0 + at.y * 17.0);
  vec4 l = lampsAt(at, way);
  colour = toned(hazed(surfaced(c, 0.12, at, way, openSky(l.a, way), l.rgb * lamps, sunned(at, way)), at));
}`,
};

export const running = {
  vert: `uniform mat4 seen;
layout(location=0) in vec3 place;
layout(location=1) in vec4 told_;
out vec3 at;
out vec4 more;
void main() {
  at = place;
  more = told_;
  gl_Position = seen * vec4(place, 1.0);
}`,
  frag: `${shared.air}${shared.lit}
uniform float reach;
in vec3 at;
in vec4 more;
out vec4 colour;
void main() {
  float front = reach - more.x;
  if (front < 0.0) discard;
  float s = more.x - clock * (1.1 + 1.1 * more.z), a = noise(vec2(s * 5.0, more.y * 2.2 + 3.0)), b = noise(vec2(s * 13.0, more.y * 5.0));
  vec3 way = vec3(0.0, 1.0, 0.0), n = normalize(way + vec3((a - 0.5) * 0.8, 0.0, (b - 0.5) * 0.9)), ray = normalize(at - eye), back_ = reflect(ray, n);
  back_.y = abs(back_.y);
  float glance = 0.06 + 0.94 * pow(1.0 - clamp(dot(-ray, n), 0.0, 1.0), 4.0), lit_ = sunned(at, way), white = max(smoothstep(0.55, 0.85, b * 0.6 + a * 0.45) * (0.25 + more.z), smoothstep(1.3, 0.1, front));
  vec3 c = airOf(back_) * glance * 1.15 + sunLight * lit_ * pow(max(dot(back_, sunWay), 0.0), 60.0) * 3.0 + vec3(0.05, 0.07, 0.075) * skyLight(way);
  c += white * (skyLight(n) + sunLight * lit_ * 0.7) * 0.6;
  colour = vec4(toned(hazed(c, at)).rgb, 0.7 + 0.3 * white);
}`,
};

export const falling = {
  vert: `uniform mat4 seen;
uniform vec3 from;
uniform vec4 falls;
uniform float clock, turnedBy;
out vec3 at;
out vec2 on;
void main() {
  float v = float(gl_VertexID >> 1) / 40.0, side = float(gl_VertexID & 1) * 2.0 - 1.0, d = falls.x * v * v * (falls.x > 30.0 ? 1.0 : 1.0 / max(v, 1e-3));
  float wide = falls.z * (0.06 + 0.014 * d) + 0.4 * falls.z * (0.025 * sin(clock * 5.1 - d * 0.9) + 0.02 * sin(clock * 9.7 - d * 2.3));
  at = from + vec3(falls.y * d * d * 0.0011 + side * wide * cos(turnedBy), -d, side * wide * sin(turnedBy));
  on = vec2(side, d);
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${shared.air}${shared.lit}
uniform vec4 falls;
in vec3 at;
in vec2 on;
out vec4 colour;
void main() {
  float time = sqrt(max(on.y, 0.0) * 0.204 + 0.02), s = time * 5.0 - clock * 5.0, a = noise(vec2(on.x * 2.6 + 7.0 + 0.5 * s, s * 2.1)), b = noise(vec2(on.x * 6.0 - 0.3 * s, s * 6.3)), c_ = noise(vec2(on.x * 13.0, s * 17.0)), beads = smoothstep(0.5, 13.0, on.y);
  float body_ = a * 0.6 + b * 0.35 + c_ * 0.2, edge = abs(on.x) + 0.35 * (b - 0.5) + 0.25 * (c_ - 0.5);
  float much = smoothstep(1.0, 0.25, edge) * mix(0.62 + 0.3 * b, smoothstep(0.42, 0.78, body_), beads) * (1.0 - smoothstep(38.0, 70.0, on.y));
  much *= mix(1.0, 0.35 + 1.1 * noise(vec2(on.x * 19.0 + b * 2.0, s * 1.3)) * noise(vec2(on.x * 7.0, s * 3.1 + 4.0)) * 1.9, smoothstep(9.0, 2.0, length(at - eye)));
  much *= max(0.0, 1.0 - on.x * on.x * on.x * on.x);
  if (falls.w > 0.5) much = smoothstep(1.0, 0.3, abs(on.x)) * smoothstep(0.62, 0.8, noise(vec2(falls.w * 7.0, time * 9.0 - clock * 9.0))) * (1.0 - smoothstep(0.7, 1.0, on.y / falls.x));
  float lit_ = sunned(at, vec3(0.0, 1.0, 0.0)), toward = pow(max(dot(normalize(at - eye), sunWay), 0.0), 6.0);
  vec3 c = vec3(0.86, 0.9, 0.93) * (skyLight(vec3(0.0, 0.6, 0.0)) * 0.8 + sunLight * lit_ * (0.35 + 1.2 * toward)) * (0.62 + 0.6 * b * b + 0.35 * c_);
  colour = vec4(toned(hazed(c, at)).rgb, clamp(much, 0.0, 0.95) * mix(1.0, smoothstep(0.25, 1.6, length(at - eye)), 0.85));
}`,
};

export const rags = {
  vert: `uniform mat4 seen;
uniform vec3 eye;
uniform vec4 puff;
out vec2 on;
out vec3 at;
void main() {
  vec2 q = vec2(float(gl_VertexID & 1), float(gl_VertexID >> 1)) * 2.0 - 1.0;
  vec3 way = normalize(puff.xyz - eye), side = normalize(cross(vec3(0.0, 1.0, 0.0), way)), up = cross(way, side);
  at = puff.xyz + (side * q.x * 1.5 + up * q.y) * puff.w;
  on = q;
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${shared.air}
uniform vec4 puff;
uniform float much, seed;
in vec2 on;
in vec3 at;
out vec4 colour;
void main() {
  float r = max(dot(on, on), 0.0), a = noise(on * 2.1 + seed + clock * 0.25), b = noise(on * 5.3 - seed - clock * 0.4), near = smoothstep(0.8, 3.2, length(at - eye));
  float thick = smoothstep(1.0, 0.1, r) * smoothstep(0.28, 0.85, a * 0.7 + b * 0.42) * much * near;
  vec3 c = vec3(0.93, 0.945, 0.97) * (skyMean * 1.02 + sunLight * (0.2 + 0.16 * a));
  colour = vec4(toned(c).rgb, clamp(thick * 0.75, 0.0, 1.0));
}`,
};

const less = (a, b) => [a[0] - b[0], a[1] - b[1], a[2] - b[2]], cross = (a, b) => [a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0]], unit = (v) => {
  const m = Math.hypot(...v) || 1;
  return [v[0] / m, v[1] / m, v[2] / m];
};

const between = (a, b, c, d, u) => a.map((v, k) => 0.5 * (2 * b[k] + (c[k] - v) * u + (2 * v - 5 * b[k] + 4 * c[k] - d[k]) * u * u + (3 * b[k] - v - 3 * c[k] + d[k]) * u ** 3)), Fine = 3;
const eased = (line) => line.flatMap((p, i) => (i === line.length - 1 ? [p] : Array.from({ length: Fine }, (_, k) => between(line[Math.max(0, i - 1)], p, line[i + 1], line[Math.min(line.length - 1, i + 2)], k / Fine)))), easedRounds = (r) => r.flatMap((v, i) => (i === r.length - 1 ? [v] : Array.from({ length: Fine }, (_, k) => v + (r[i + 1] - v) * (k / Fine))));

export class TiedDrawn {
  constructor(gl, said, street) {
    const offs = [5.6, 9.8, 10.8], waters = [[said.swings, said.head], [said.head, street.line[0]], street.line].flatMap((line, i) => {
      const at = strips([{ round: 0.085, line }]);
      for (let k = 3; k < at.length; k += 7) at[k] += offs[i];
      return at;
    });
    const run = [0];
    for (let i = 1; i < street.line.length; i++) run.push(run[i - 1] + Math.hypot(...less(street.line[i], street.line[i - 1])));
    const onStreet = (x) => {
      const i = Math.max(1, street.line.findIndex((p) => p[0] >= x)), a = street.line[i - 1], b = street.line[i], u = Math.max(0, Math.min(1, (x - a[0]) / (b[0] - a[0])));
      return [a.map((v, k) => v + (b[k] - v) * u), 10.8 + run[i - 1] + (run[i] - run[i - 1]) * u];
    };
    this.spouts = said.tubs.map((t) => {
      const [p, at] = onStreet(t[0]);
      return { from: [p[0], p[1] - 0.06, t[2] + 0.06], long: p[1] - t[1] - 0.42, wide: 0.55, at };
    }).concat(Array.from({ length: 7 }, (_, i) => {
      const u = [0.07, 0.16, 0.38, 0.45, 0.66, 0.71, 0.9][i], a = said.hook, b = said.swings;
      return { from: a.map((v, k) => v + (b[k] - v) * u - (k === 1 ? 0.08 : 0)), long: 3 + ((i * 1.7) % 1.3) * 3, wide: 0.13, at: 0.4 + 5 * u, drips: 1 + i };
    }));
    Object.assign(this, { gl, said, solid: linked(gl, program(gl, solid)), running: linked(gl, program(gl, running)), falling: linked(gl, program(gl, falling)), rags: linked(gl, program(gl, rags)), empty: gl.createVertexArray(), street: buffered(gl, waters, [3, 4]), gutter: buffered(gl, new Array(7 * 6).fill(0), [3, 4], gl.DYNAMIC_DRAW), made: buffered(gl, new Array(Most * Wide).fill(0), [3, 3, 3, 2], gl.DYNAMIC_DRAW), data: new Float32Array(Most * Wide), n: 0, reach: 0, hung: 0, puffs: [], blows: 0 });
  }

  begins() {
    this.n = 0;
  }

  corner(p, n, tint, u, v) {
    if (this.n >= Most) return;
    const o = this.n++ * Wide, d = this.data;
    d[o] = p[0]; d[o + 1] = p[1]; d[o + 2] = p[2];
    d[o + 3] = n[0]; d[o + 4] = n[1]; d[o + 5] = n[2];
    d[o + 6] = tint[0]; d[o + 7] = tint[1]; d[o + 8] = tint[2];
    d[o + 9] = u; d[o + 10] = v;
  }

  tube(line, round, tint, { sides = 7, twists = true, from = 0, plain = -1, flat = null } = {}) {
    if (plain === -2) {
      const n = line.length - 1, past = (a, b, by) => a.map((v, k) => v + (v - b[k]) * by);
      const tip = (a, b, r) => {
        const d = Math.hypot(...less(a, b)) || 1;
        return [0.5, 0.85, 1].map((u) => past(a, b, (u * r) / d));
      }, ends = (r) => [0.86, 0.52, 0.06].map((v) => v * r);
      [line, round] = [[...tip(line[0], line[1], round[0]).reverse(), ...line, ...tip(line[n], line[n - 1], round[n])], [...ends(round[0]).reverse(), ...round, ...ends(round[n])]];
    }
    let side = null, run = from, last = null;
    for (let i = 0; i < line.length; i++) {
      const way = unit(less(line[Math.min(line.length - 1, i + 1)], line[Math.max(0, i - 1)]));
      side = unit(side ? less(side, way.map((v) => v * (side[0] * way[0] + side[1] * way[1] + side[2] * way[2]))) : cross(way, Math.abs(way[1]) > 0.9 ? [1, 0, 0] : [0, 1, 0]));
      const up = cross(way, side), ring = [];
      if (i) run += Math.hypot(...less(line[i], line[i - 1]));
      for (let k = 0; k <= sides; k++) {
        const a = (k / sides) * Math.PI * 2, n = side.map((v, c) => v * Math.cos(a) + up[c] * Math.sin(a));
        const thin = flat ? (n[0] * flat.axis[0] + n[1] * flat.axis[1] + n[2] * flat.axis[2]) * (1 - flat.by) : 0;
        ring.push([line[i].map((v, c) => v + (n[c] - (flat ? flat.axis[c] * thin : 0)) * (round[i] ?? round)), n, run, twists ? k / sides : plain]);
      }
      if (last) for (let k = 0; k < sides; k++) for (const [p, n, u, v] of [last[k], ring[k], ring[k + 1], last[k], ring[k + 1], last[k + 1]]) this.corner(p, n, plain === -2 && sides === 8 && i % 6 === 2 ? tint.map((c) => c * 0.84) : tint, u, v);
      last = ring;
    }
  }

  trough(a, b, round, tint) {
    const way = unit(less(b, a)), side = unit(cross(way, [0, 1, 0])), up = cross(side, way), P = (p, k, r) => {
      const t = (Math.PI * k) / 8, n = side.map((v, c) => v * Math.cos(t) - up[c] * Math.sin(t));
      return [p.map((v, c) => v + n[c] * r), n];
    };
    for (let k = 0; k < 8; k++) for (const r of [round, round * 0.86]) {
      const q = [P(a, k, r), P(b, k, r), P(b, k + 1, r), P(a, k + 1, r)];
      for (const i of [0, 1, 2, 0, 2, 3]) this.corner(q[i][0], q[i][1], r === round ? tint : tint.map((v) => v * 0.7), 0, -1);
    }
    for (const u of [0.02, 0.34, 0.67, 0.985]) {
      const m = a.map((v, c) => v + (b[c] - v) * u);
      this.tube(Array.from({ length: 9 }, (_, k) => P(m, k, round * 1.06)[0]), 0.012, tint.map((v) => v * 0.6), { sides: 4, twists: false });
    }
  }

  hand({ at, arm, rope, shut, side }, colour, sore = 0) {
    const skin = colour.map((v) => (v / 255) ** 2.2 * 0.78), red = skin.map((v, i) => v * (1 + sore * [0.25, -0.35, -0.35][i])), out = unit(cross(rope, arm)), palmward = unit(cross(out, rope)), P = (a, b, c) => at.map((v, k) => v + rope[k] * a + out[k] * b + palmward[k] * c), limb = (line, rounds, tint = skin, sides = 9, flat = null) => this.tube(eased(line), easedRounds(rounds), tint, { sides, twists: false, plain: -2, flat });
    const wrist = at.map((v, k) => v - arm[k] * 0.128 + out[k] * 0.012 * side), up = at.map((v, k) => v - arm[k] * 0.3 + out[k] * 0.006 * side), palm = { axis: out, by: 0.46 }, finger = [1.04, 1.1, 0.9, 1.0, 0.86, 0.74], angles = shut ? [-0.5, 0.35, 1.15, 2.0, 2.9, 3.6] : [-0.5, -0.12, 0.24, 0.55, 0.82, 1.02], away = shut ? [0.026, 0.0275, 0.026, 0.0245, 0.0235, 0.023] : [0.027, 0.037, 0.051, 0.064, 0.075, 0.083];
    limb([up, wrist], [0.03, 0.026], skin, 11);
    limb([wrist, P(0.002, 0.014 * side, -0.082), P(0.004, 0.018 * side, -0.05), P(0.002, 0.02 * side, -0.018), P(0.001, 0.02 * side, 0.004)], [0.027, 0.036, 0.045, 0.044, 0.034], red, 13, palm);
    for (let j = 0; j < 4; j++) {
      const a = (1.5 - j) * 0.0195, thick = [0.0076, 0.0081, 0.0078, 0.0067][j];
      limb(angles.map((t, i) => P(a * (shut ? 1 : 1 + i * 0.1), Math.cos(t) * away[i] * side, Math.sin(t) * away[i])), finger.map((v) => thick * v), skin, 8);
    }
    limb(shut ? [P(0.02, 0.01 * side, -0.074), P(0.041, -0.006 * side, -0.052), P(0.047, -0.023 * side, -0.022), P(0.036, -0.0265 * side, 0.004), P(0.022, -0.024 * side, 0.02)] : [P(0.02, 0.01 * side, -0.074), P(0.044, -0.004 * side, -0.06), P(0.06, -0.02 * side, -0.042), P(0.068, -0.034 * side, -0.02), P(0.072, -0.044 * side, -0.004)], [0.019, 0.0145, 0.0104, 0.0106, 0.0084], skin, 8);
  }

  draw(all, counted) {
    if (!this.n) return;
    const { gl } = this;
    gl.useProgram(this.solid.p);
    told(gl, this.solid, all);
    gl.disable(gl.CULL_FACE);
    gl.bindVertexArray(this.made.vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, this.made.buffer);
    gl.bufferSubData(gl.ARRAY_BUFFER, 0, this.data.subarray(0, this.n * Wide));
    gl.drawArrays(gl.TRIANGLES, 0, this.n);
    gl.bindVertexArray(null);
    counted.draws++;
    counted.triangles += this.n / 3;
  }

  runs(all, counted) {
    const { gl, said } = this, caught = this.hung >= 1;
    gl.useProgram(this.running.p);
    if (this.reach > 0) {
      told(gl, this.running, { ...all, reach: this.reach });
      gl.bindVertexArray(this.street.vao);
      gl.drawArrays(gl.TRIANGLES, 0, this.street.n);
      gl.bindVertexArray(this.gutter.vao);
      gl.bindBuffer(gl.ARRAY_BUFFER, this.gutter.buffer);
      gl.bufferSubData(gl.ARRAY_BUFFER, 0, new Float32Array(strips([{ round: 0.085, line: [said.hook, said.swings] }])));
      gl.drawArrays(gl.TRIANGLES, 0, 6);
      counted.draws += 2;
    }
    gl.useProgram(this.falling.p);
    gl.bindVertexArray(this.empty);
    const long = caught ? said.spout[1] - said.hook[1] + 0.02 : 72;
    for (const turnedBy of [0.35, 1.9]) {
      told(gl, this.falling, { ...all, from: said.spout, falls: [long, this.blows, 1, 0], turnedBy });
      gl.drawArrays(gl.TRIANGLE_STRIP, 0, 82);
    }
    counted.draws += 2;
    for (const { from, long: drop, wide, at, drips = 0 } of this.spouts) {
      if (this.reach < at) continue;
      told(gl, this.falling, { from, falls: [drop, 0, wide, drips], turnedBy: 0.6 });
      gl.drawArrays(gl.TRIANGLE_STRIP, 0, 82);
      counted.draws++;
    }
    if (!this.puffs.length) return;
    gl.useProgram(this.rags.p);
    gl.depthMask(false);
    this.puffs.forEach(([x, y, z, size, much], i) => {
      told(gl, this.rags, { ...all, puff: [x, y, z, size], much, seed: i * 3.7 });
      gl.drawArrays(gl.TRIANGLE_STRIP, 0, 4);
    });
    gl.depthMask(true);
    counted.draws += this.puffs.length;
  }

  gone() {
    const { gl } = this;
    for (const p of [this.street, this.gutter, this.made]) {
      gl.deleteVertexArray(p.vao);
      gl.deleteBuffer(p.buffer);
    }
    for (const s of [this.solid, this.running, this.falling, this.rags]) gl.deleteProgram(s.p);
  }
}
