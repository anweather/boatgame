// The wing of sailcloth as one sees it (brief 334): undyed cloth on two bent poles and bamboo ribs, one panel of the deep blue, the sun coming through it; the frame, the wires and the bar with one's own two hands on it; the ribbon on its cord before one's eyes; and drops, which run over the cloth and hang under the bar and slide to the low side.
import { linked, program, told } from './gl.js';
import { shared } from './shaders.js';

const Ribs = 12, Along = 10, Nose = [0, 1.18, 2.55], Tail = [0, 1.32, -1.75], TipX = 4.6;
const poles = [[0.4, 0.29, 0.14], [0.5, 0.38, 0.2]], Wire = [0.13, 0.11, 0.09], lerp = (a, b, t) => a.map((v, i) => v + (b[i] - v) * t);

const front = (s) => [s * TipX, 1.18 + 0.62 * s ** 1.6, 2.55 - 3.05 * s ** 1.25];
const behind = (s) => [s * TipX, 1.32 + 0.5 * s ** 1.6 + 0.02, -1.75 + 0.95 * s ** 1.5 + 0.13 * Math.abs(Math.sin(s * Math.PI * Ribs / 2)) - 0.13];

const sheet = {
  vert: `uniform mat4 seen;
uniform vec3 base, right, upward, ahead;
uniform float clock, flutter;
layout(location=0) in vec3 place;
layout(location=1) in vec4 told_;
out vec3 at;
out vec4 on;
void main() {
  float loose = told_.z, back_ = told_.y, much = 0.012 + 0.085 * flutter;
  vec3 p = place;
  p.y += loose * 0.13 + much * loose * back_ * (sin(clock * 31.0 - back_ * 7.0 + p.x * 3.1) + 0.6 * sin(clock * 47.0 + p.x * 5.3)) + much * back_ * back_ * 0.7 * sin(clock * 38.0 + p.x * 6.0);
  at = base + right * p.x + upward * p.y + ahead * p.z;
  on = vec4(place.x, place.z, told_.x, told_.w);
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${shared.air}
uniform float wet, own_, quick;
uniform vec2 runs;
uniform vec3 upward;
in vec3 at;
in vec4 on;
out vec4 colour;
float drops(vec2 p, float cell, float keep, out float shine) {
  float tail = clamp(quick * 1.6, -0.34, 0.34);
  vec2 i = floor(p / cell), f = p / cell - i;
  float pick = hash(i + 3.7), size = 0.07 + 0.11 * hash(i + 9.1);
  vec2 c = vec2(0.36 + 0.28 * hash(i), 0.3 + 0.4 * hash(i + 5.0)), d = f - c;
  float along = clamp(d.x / (abs(tail) < 0.01 ? 1.0 : -tail), 0.0, 1.0) * step(0.01, abs(tail));
  d.x += tail * along;
  size *= 1.0 - 0.75 * along;
  float there = step(pick, keep), r = length(d);
  shine = there * smoothstep(0.5, 0.0, length(d - vec2(0.3, -0.3) * size) / size);
  return there * smoothstep(size, size * 0.75, r);
}
void main() {
  vec3 n = normalize(cross(dFdx(at), dFdy(at)));
  if (dot(n, eye - at) < 0.0) n = -n;
  float rib = min(fract(on.z), 1.0 - fract(on.z)) / ${Ribs.toFixed(1)} * 2.0 * ${TipX.toFixed(1)} * 2.0, seam = smoothstep(0.045, 0.02, rib), weave = 0.93 + 0.07 * noise(on.xy * 38.0) + 0.05 * noise(on.xy * 5.0);
  float panel = floor(on.z);
  vec3 own = panel == 8.0 ? vec3(0.035, 0.085, 0.3) : vec3(0.6, 0.545, 0.44) * (0.92 + 0.12 * hash(vec2(panel, 2.0)));
  own *= weave * mix(1.0, 0.72, wet);
  bool under = dot(n, upward) < 0.0;
  float through = clamp(-dot(n, sunWay), 0.0, 1.0), straight = clamp(dot(n, sunWay), 0.0, 1.0);
  vec3 c = own * (skyLight(n) * (under ? 0.62 : 1.0) + (under ? skyLight(-n) * mix(0.34, 0.62, wet) : vec3(0.0)) + sunLight * (straight + 0.62 * through * mix(1.0, 0.6, wet)));
  c *= mix(1.0, under ? 0.52 : 0.8, seam);
  if (wet > 0.02 && own_ > 0.5) {
    float s1, s2, far = length(at - eye);
    vec2 p = vec2(on.x, on.y);
    float gathers = clamp(1.0 + quick * on.x * 2.2, 0.12, 1.7);
    float a = drops(p - vec2(runs.x, -runs.y) * 1.0, 0.085, wet * 0.62 * gathers, s1), b = drops(p * vec2(1.0, 1.0) - vec2(runs.x, -runs.y) * 1.7 + 0.31, 0.15, wet * 0.5 * gathers, s2), much = clamp(a + b, 0.0, 1.0);
    c = mix(c, c * 0.62 + airOf(vec3(0.0, 1.0, 0.0)) * 0.12, much);
    c += (s1 + s2) * (airOf(vec3(0.0, 1.0, 0.0)) * 0.75 + sunLight * 0.12);
  }
  colour = vec4(toned(hazed(c, at)).rgb, 1.0);
}`,
};

const sticks = {
  vert: `uniform mat4 seen;
layout(location=0) in vec3 place;
layout(location=1) in vec3 facing;
layout(location=2) in vec4 tint;
out vec3 at, normal;
out vec4 own;
void main() {
  at = place;
  normal = facing;
  own = tint;
  gl_Position = seen * vec4(place, 1.0);
}`,
  frag: `${shared.air}
in vec3 at, normal;
in vec4 own;
out vec4 colour;
void main() {
  vec3 n = normalize(normal), ray = normalize(at - eye);
  vec3 c = own.rgb * (skyLight(n) + sunLight * clamp(dot(n, sunWay) * 0.85 + 0.15, 0.0, 1.0));
  if (own.a > 0.5) {
    float rim = 1.0 - min(abs(dot(n, ray)), 1.0);
    rim *= rim;
    c = airOf(normalize(vec3(-ray.x, 0.6, -ray.z))) * (0.35 + 0.9 * rim) + sunLight * pow(max(dot(reflect(ray, n), sunWay), 0.0), 30.0) + 0.5 * airOf(vec3(0.0, 1.0, 0.0)) * smoothstep(0.75, 0.95, dot(n, normalize(vec3(0.2, 1.0, 0.0) - ray)));
  }
  colour = toned(hazed(c, at));
}`,
};

const rags = {
  vert: `uniform mat4 back;
out vec3 way;
void main() {
  vec2 p = vec2(float((gl_VertexID << 1) & 2), float(gl_VertexID & 2)) * 2.0 - 1.0;
  way = back[0].xyz * p.x + back[1].xyz * p.y + back[3].xyz;
  gl_Position = vec4(p, 0.0, 1.0);
}`,
  frag: `${shared.air}
uniform float deep, bright;
in vec3 way;
out vec4 colour;
float shell(vec3 ray, float r, float grain) {
  vec3 p = (eye * 0.92 + ray * r) / grain;
  return noise(p.xz + p.y * vec2(0.71, -0.43)) * 0.6 + noise(p.xz * 2.3 - p.y * vec2(0.9, 1.3)) * 0.4;
}
void main() {
  vec3 ray = normalize(way);
  float a = shell(ray, 9.0, 5.5), b = shell(ray, 24.0, 15.0), c = shell(ray, 60.0, 41.0), thick = 0.22 * a + 0.38 * b + 0.4 * c;
  float up = 0.5 + 0.5 * ray.y, light = mix(0.66, 1.06, smoothstep(0.12, 0.95, up)) + 0.3 * (thick - 0.5);
  vec3 white = mix(vec3(0.5, 0.54, 0.59), vec3(0.93, 0.93, 0.92), bright) * light + vec3(0.36, 0.24, 0.1) * bright * bright * pow(max(dot(ray, sunWay), 0.0), 3.0);
  colour = vec4(toned(white).rgb, clamp(deep * (1.0 + 1.0 * thick), 0.0, 1.0));
}`,
};

function sheetLaid() {
  const at = [], put = (s, side, v) => {
    const a = front(s), b = behind(s), p = lerp(a, b, v), loose = Math.sin(Math.PI * Math.min(1, v * 1.02)) ** 0.8 * Math.abs(Math.sin(s * Math.PI * Ribs / 2)) * 0.7 + 0.3 * Math.sin(Math.PI * v), camber = 0.17 * Math.sin(Math.PI * Math.sqrt(v)) * (1 - 0.35 * s);
    at.push(side * p[0], p[1] + camber, p[2], (side * s * Ribs) / 2 + Ribs / 2 + (s === 0 ? 0.001 * side : 0), v, loose * (s < 0.985 ? 1 : 0.2), s);
  }, n = (Ribs / 2) * 5;
  for (const side of [-1, 1]) for (let i = 0; i < n; i++) for (let j = 0; j < Along; j++) for (const [p, q] of [[0, 0], [1, 0], [1, 1], [0, 0], [1, 1], [0, 1]]) put((i + p) / n, side, (j + q) / Along);
  return new Float32Array(at);
}

export const clothSources = [sheet, sticks, rags];

export class Cloth {
  constructor(gl) {
    Object.assign(this, { gl, s: linked(gl, program(gl, sheet)), t: linked(gl, program(gl, sticks)), w: linked(gl, program(gl, rags)), empty: gl.createVertexArray(), data: new Float32Array(90000 * 10) });
    const cloth = sheetLaid();
    this.n = cloth.length / 7;
    this.sheet = this.buffered(cloth, [3, 4], gl.STATIC_DRAW);
    this.sticks = this.buffered(this.data, [3, 3, 4], gl.DYNAMIC_DRAW);
  }

  buffered(data, sizes, use) {
    const { gl } = this, vao = gl.createVertexArray(), buffer = gl.createBuffer(), each = sizes.reduce((a, b) => a + b, 0) * 4;
    gl.bindVertexArray(vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, buffer);
    gl.bufferData(gl.ARRAY_BUFFER, data, use);
    sizes.reduce((from, size, i) => {
      gl.enableVertexAttribArray(i);
      gl.vertexAttribPointer(i, size, gl.FLOAT, false, each, from);
      return from + size * 4;
    }, 0);
    gl.bindVertexArray(null);
    return { vao, buffer };
  }

  put(p, n, own, wet = 0) {
    if (this.k + 10 > this.data.length) return;
    this.data.set([p[0], p[1], p[2], n[0], n[1], n[2], own[0], own[1], own[2], wet], this.k);
    this.k += 10;
  }

  tube(a, b, r, own, { sides = 7, r2 = r, wet = 0, caps = false } = {}) {
    const f = b.map((v, i) => v - a[i]), l = Math.hypot(...f) || 1, d = f.map((v) => v / l), o = Math.abs(d[1]) > 0.9 ? [1, 0, 0] : [0, 1, 0], u0 = [d[1] * o[2] - d[2] * o[1], d[2] * o[0] - d[0] * o[2], d[0] * o[1] - d[1] * o[0]], m = Math.hypot(...u0), u = u0.map((v) => v / m), v = [d[1] * u[2] - d[2] * u[1], d[2] * u[0] - d[0] * u[2], d[0] * u[1] - d[1] * u[0]];
    for (let k = 0; k < sides; k++) {
      const N = [k, k + 1].map((q) => u.map((c, i) => c * Math.cos((q / sides) * 6.2832) + v[i] * Math.sin((q / sides) * 6.2832))), P = (q, w, z) => q.map((c, i) => c + N[w][i] * z);
      for (const [q, w, z] of [[a, 0, r], [a, 1, r], [b, 1, r2], [a, 0, r], [b, 1, r2], [b, 0, r2]]) this.put(P(q, w, z), N[w], own, wet);
      if (caps) for (const [q, z, way] of [[a, r, -1], [b, r2, 1]]) {
        const tip = q.map((c, i) => c + d[i] * z * 0.8 * way), end = d.map((c) => c * way);
        for (const [p, n] of [[P(q, 0, z), N[0]], [P(q, 1, z), N[1]], [tip, end]]) this.put(p, n, own, wet);
      }
    }
  }

  ball(at, r, own, wet = 0, flat = 1, up = [0, 1, 0]) {
    const N = (i, j) => {
      const a = (i / 6) * 6.2832, b = (j / 4 - 0.5) * Math.PI;
      return [Math.cos(a) * Math.cos(b), Math.sin(b), Math.sin(a) * Math.cos(b)];
    }, P = (n) => at.map((c, i) => c + n[i] * r + up[i] * n[1] * r * (flat - 1));
    for (let i = 0; i < 6; i++) for (let j = 0; j < 4; j++) for (const [p, q] of [[0, 0], [1, 0], [1, 1], [0, 0], [1, 1], [0, 1]]) {
      const n = N(i + p, j + q);
      this.put(P(n), n, own, wet);
    }
  }

  strung(w, clock) {
    const { at, r, u, f } = w, L = ([x, y, z]) => at.map((c, i) => c + r[i] * x + u[i] * y + f[i] * z), bar = w.bar ?? 0, z = 0.98 - (bar > 0 ? 0.13 : 0.24) * bar, y = -0.46 + 0.03 * Math.max(0, bar) - 0.05 * Math.max(0, -bar), shift = -(w.lean ?? 0) * 0.16;
    const Bar = (x) => L([x + shift, y, z]), top = L([0, 1.2, 0.3]);
    this.tube(L(Nose), L(Tail), 0.032, poles[0]);
    for (const side of [-1, 1]) {
      let was = null;
      for (let i = 0; i <= 8; i++) {
        const p = front(i / 8), q = L([p[0] * side, p[1], p[2]]);
        if (was) this.tube(was, q, 0.03 - 0.0015 * i, poles[1]);
        was = q;
      }
      this.tube(L([0, 1.2, 0.55]), L([side * 3.2, 1.5, 0.62]), 0.026, poles[0]);
      for (let k = 1; k <= Ribs / 2; k++) {
        const s = (k * 2) / Ribs, a = front(s), b = behind(s), P = (v) => {
          const p = lerp(a, b, v);
          return L([side * p[0], p[1] + 0.17 * Math.sin(Math.PI * Math.sqrt(v)) * (1 - 0.35 * s) - 0.02, p[2]]);
        };
        for (let j = 0; j < 4; j++) this.tube(P(j / 4), P((j + 1) / 4), 0.011, poles[1], { sides: 4 });
      }
      this.tube(top, Bar(side * 0.72), 0.021, poles[0]);
      this.tube(Bar(side * 0.72), L(Nose), 0.004, Wire, { sides: 3 });
      this.tube(Bar(side * 0.72), L([side * 3.2, 1.5, 0.62]), 0.004, Wire, { sides: 3 });
      this.tube(Bar(side * 0.72), L(Tail), 0.004, Wire, { sides: 3 });
    }
    this.tube(Bar(-0.74), Bar(0.74), 0.019, poles[1], { sides: 9, caps: true });
    const tie = L([0, 1.16, 2.2]), hangs = L([0, 0.5, 2.05]);
    this.tube(tie, hangs, 0.004, Wire, { sides: 3 });
    const fast = Math.min(1, (w.fast ?? 11) / 11), a = (w.ribbon ?? 0) * 2.6, Blue = [0.04, 0.1, 0.42];
    let p = hangs;
    for (let i = 0; i < 9; i++) {
      const wave = 0.16 * Math.sin(clock * 13 - i * 0.9) * (0.3 + 0.1 * i), way = [Math.sin(a) + wave * 0.6, -0.62 - 0.6 * (1 - fast) + 0.12 * Math.sin(clock * 9 - i * 0.8), -Math.cos(a) * 0.75], l = Math.hypot(...way), n = p.map((c, k) => c + ((r[k] * way[0] + u[k] * way[1] + f[k] * way[2]) / l) * 0.1), h = 0.022;
      for (const [q, s, t] of [[p, 1, 1], [n, 1, 1], [n, -1, 1], [p, 1, 1], [n, -1, 1], [p, -1, 1]]) this.put(q.map((c, k) => c + u[k] * h * s), f.map((c) => -c), Blue);
      for (const [q, s] of [[p, 1], [n, 1], [n, -1], [p, 1], [n, -1], [p, -1]]) this.put(q.map((c, k) => c + (r[k] * 0.75 + u[k] * 0.5) * h * s), f.map((c) => -c), Blue);
      p = n;
    }
    if (w.own) this.hands(w, Bar, L);
    if (w.own && w.wet > 0.05) {
      const run = w.runs[0];
      for (let i = 0; i < 26; i++) {
        const h = ((i * 0.618) % 1), slid = run * (0.7 + 0.6 * ((i * 0.37) % 1)), u01 = (((h + slid / 1.44) % 1) + 1) % 1, size = 0.0085 + 0.006 * ((i * 0.77) % 1);
        if ((i * 0.29) % 1 > w.wet * Math.max(0.15, Math.min(1.6, 1 + (w.quick ?? 0) * (u01 - 0.5) * 6))) continue;
        this.ball(Bar(-0.7 + 1.4 * u01).map((c, k) => c - (k === 1 ? 0.019 + size * 0.7 : 0)), size, [1, 1, 1], 1, 1.35);
      }
    }
  }

  hands(w, Bar, L) {
    const { who } = w, skin = who.skin.map((v) => (v / 255) ** 2.2), sleeve = who.look.map((v) => (v / 255) ** 2.2 * 0.55 + 0.03), point = w.point ?? 0;
    for (const side of [-1, 1]) {
      const p = side > 0 ? point : 0, on = Bar(side * 0.4), out = w.at.map((c, i) => c + w.look[i] * 0.95 + w.r[i] * 0.16 - w.u[i] * 0.12), hand = lerp(on, out, p), elbow = lerp(L([side * 0.5 - (w.lean ?? 0) * 0.05, -0.62, 0.42 - 0.12 * (w.bar ?? 0)]), L([0.4, -0.42, 0.42]), p), wrist = lerp(elbow, hand, 0.84), shoulder = L([side * 0.36, -0.66, -0.4]);
      this.tube(shoulder, elbow, 0.062, sleeve, { r2: 0.054, sides: 14, caps: true });
      this.tube(elbow, lerp(elbow, wrist, 0.72), 0.053, sleeve, { r2: 0.044, sides: 14, caps: true });
      this.tube(lerp(elbow, wrist, 0.69), lerp(elbow, wrist, 0.735), 0.049, sleeve.map((v) => v * 0.7), { sides: 14, caps: true });
      this.tube(lerp(elbow, wrist, 0.65), wrist, 0.034, skin, { r2: 0.027, sides: 12 });
      const back_ = p > 0.5 ? hand : hand.map((c, i) => c + w.u[i] * 0.022 - w.f[i] * 0.014);
      for (const k of [-0.021, 0, 0.021]) this.tube(wrist.map((c, i) => c + w.r[i] * k * 0.7), back_.map((c, i) => c + w.r[i] * k * 1.35), 0.02, skin, { r2: 0.0165, sides: 8, caps: true });
      if (p <= 0.5) this.tube(lerp(wrist, hand, 0.45).map((c, i) => c - w.r[i] * side * 0.03), hand.map((c, i) => c - w.r[i] * side * 0.05 - w.u[i] * 0.024 + w.f[i] * 0.01), 0.013, skin, { r2: 0.011, sides: 7, caps: true });
      if (p > 0.5) this.tube(hand, hand.map((c, i) => c + w.look[i] * 0.1), 0.011, skin, { sides: 6, caps: true });
      else for (let k = 0; k < 4; k++) {
        const b = Bar(side * 0.4 + (k - 1.5) * 0.024), a = w.u, f = w.f;
        this.tube(b.map((c, i) => c + a[i] * 0.026 - f[i] * 0.012), b.map((c, i) => c + a[i] * 0.004 + f[i] * 0.03), 0.0115, skin, { sides: 6, caps: true });
        this.tube(b.map((c, i) => c + a[i] * 0.004 + f[i] * 0.03), b.map((c, i) => c - a[i] * 0.026 + f[i] * 0.01), 0.011, skin, { sides: 6, caps: true });
      }
    }
  }

  rags(all, deep, bright, counted) {
    const { gl } = this;
    gl.disable(gl.DEPTH_TEST);
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
    gl.useProgram(this.w.p);
    told(gl, this.w, { ...all, deep, bright });
    gl.bindVertexArray(this.empty);
    gl.drawArrays(gl.TRIANGLES, 0, 3);
    gl.disable(gl.BLEND);
    gl.enable(gl.DEPTH_TEST);
    counted.draws++;
  }

  draw(all, list, counted, { oar = null, spray = [] } = {}) {
    if (!list.length && !oar && !spray.length) return;
    const { gl } = this;
    gl.enable(gl.DEPTH_TEST);
    gl.disable(gl.CULL_FACE);
    gl.disable(gl.BLEND);
    this.k = 0;
    for (const w of list) this.strung(w, all.clock);
    for (const [x, y, z, r] of spray) this.ball([x, y, z], r, [0.75, 0.8, 0.84]);
    if (oar) {
      const { from, to } = oar, way = to.map((v, i) => v - from[i]), l = Math.hypot(...way), d = way.map((v) => v / l), end = from.map((v, i) => v + d[i] * Math.min(l, 3.3)), start = from.map((v, i) => v - d[i] * 0.5);
      this.tube(start, end, 0.03, poles[0]);
      this.tube(end, end.map((v, i) => v + d[i] * 0.75), 0.085, poles[1], { sides: 4, caps: true });
    }
    gl.useProgram(this.t.p);
    told(gl, this.t, all);
    gl.bindVertexArray(this.sticks.vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, this.sticks.buffer);
    gl.bufferSubData(gl.ARRAY_BUFFER, 0, this.data.subarray(0, this.k));
    gl.drawArrays(gl.TRIANGLES, 0, this.k / 10);
    gl.useProgram(this.s.p);
    told(gl, this.s, all);
    gl.bindVertexArray(this.sheet.vao);
    for (const w of list) {
      told(gl, this.s, { base: w.at, right: w.r, upward: w.u, ahead: w.f, flutter: w.flutter ?? 0, wet: w.wet ?? 0, own_: w.own ? 1 : 0, runs: w.runs ?? [0, 0], quick: w.quick ?? 0 });
      gl.drawArrays(gl.TRIANGLES, 0, this.n);
    }
    gl.bindVertexArray(null);
    counted.draws += 1 + list.length;
    counted.triangles += (this.k / 10 + this.n * list.length) / 3;
  }

  gone() {
    for (const o of [this.sheet, this.sticks]) this.gl.deleteBuffer(o.buffer);
    for (const s of [this.s, this.t, this.w]) this.gl.deleteProgram(s.p);
  }
}
