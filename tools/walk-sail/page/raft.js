// The raft drawn: her logs, mast and oars as the kit made them (raft.json), the steering oar about its pivot, the yard and the cloth as the rules shaped it this frame, the two sheets, the pennant at her masthead and the ribbon on her mast at the eye's height, which tells of a squall (the game's SquallSigns). Her own shadow is the sail's alone, worked out where the sun's ray meets the cloth.
import { again, linked, program, renewed, told, within } from './gl.js';
import { Ropes } from './ropes.js';
import { shared } from './shaders.js';

const lit = `${shared.air}${shared.lit}
uniform mat4 body;
uniform vec3 sunHere;
uniform vec4 cloth, clothSize;
float sailShade(vec3 p) {
  vec2 yard = cloth.xy;
  vec3 n = vec3(yard.y, 0.0, -yard.x);
  float down = dot(sunHere, n);
  if (abs(down) < 0.02) return 1.0;
  float t = dot(vec3(0.0, 0.0, cloth.z) - p, n) / down;
  if (t < 0.12) return 1.0;
  vec3 hit = p + sunHere * t;
  float along = dot(hit - vec3(0.0, 0.0, cloth.z), vec3(yard.x, 0.0, yard.y)), soft = 0.03 + 0.03 * t;
  float in_ = smoothstep(clothSize.x + soft, clothSize.x - soft, abs(along)) * smoothstep(clothSize.y - soft, clothSize.y + soft, hit.y) * smoothstep(clothSize.z + soft, clothSize.z - soft, hit.y);
  return mix(1.0, 0.3, in_);
}`;
export const solid = {
  vert: `
uniform mat4 seen, body, own;
layout(location=0) in vec4 corner;
layout(location=1) in vec3 facing;
uniform vec3 looks_[16];
uniform float sized;
out vec3 at, local, n, tint;
void main() {
  vec4 p = own * vec4(corner.xyz / sized, 1.0);
  local = p.xyz;
  at = (body * p).xyz;
  n = mat3(body) * (mat3(own) * facing);
  tint = looks_[int(corner.w)];
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${lit}
uniform float even;
in vec3 at, local, n, tint;
out vec4 colour;
void main() {
  vec3 m = normalize(n);
  float grain = 0.8 + 0.28 * noise(vec2(local.x * 31.0 + local.y * 23.0, local.z * 2.6)) + 0.14 * noise(local.xz * 60.0), wet = smoothstep(0.1, -0.12, local.y + 0.05 * noise(local.xz * 7.0));
  vec3 own_ = tint * mix(grain, 1.0, even) * mix(1.0, 0.5, wet);
  float open_ = mix(0.45, 1.0, clamp(m.y * 0.5 + 0.75, 0.0, 1.0)) * mix(0.62, 1.0, smoothstep(-0.2, 0.05, local.y));
  colour = toned(hazed(surfaced(own_, mix(0.12, 0.55, wet), at, m, open_, vec3(0.0), sailShade(local)), at));
}`,
};
export const cloth = {
  vert: `
uniform mat4 seen, body;
layout(location=0) in vec3 place;
layout(location=1) in vec3 facing;
layout(location=2) in vec3 told_;
out vec3 at, n, tell;
void main() {
  at = (body * vec4(place, 1.0)).xyz;
  n = mat3(body) * facing;
  tell = told_;
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${shared.air}${shared.lit}
uniform vec3 sailTint, flagTint;
in vec3 at, n, tell;
out vec4 colour;
void main() {
  vec3 m = normalize(n), to = normalize(eye - at);
  if (dot(m, to) < 0.0) m = -m;
  float weave = 0.92 + 0.1 * noise(tell.xy * vec2(190.0, 24.0)) + 0.07 * noise(tell.xy * vec2(23.0, 170.0)), seam = smoothstep(0.018, 0.0, abs(fract(tell.x / 0.6 + 0.5) - 0.5) * 0.6), old = 0.9 + 0.16 * fbm(tell.xy * 1.7);
  vec3 own = mix(sailTint * weave * old * (1.0 - 0.22 * seam), flagTint, tell.z);
  float through = clamp(dot(-m, sunWay), 0.0, 1.0);
  vec3 c = surfaced(own, 0.05, at, m, 0.95, vec3(0.0), 1.0) + own * sunLight * through * mix(0.42, 0.7, tell.z) * vec3(1.0, 0.93, 0.8);
  colour = toned(hazed(c, at));
#ifdef LETS
  colour.a = mix(1.0 - 0.82 * lets, 1.0, 0.25 * seam);
#endif
}`,
};
export const seenThrough = { vert: cloth.vert, frag: `#define LETS\nuniform float lets;\n${cloth.frag}` };

const Reach = 6, RibbonHigh = 1.3, RibbonLong = 0.8, still = new Float32Array([1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1]);

export class Raft {
  constructor(gl, told_, first = true) {
    if (first) again(gl, this);
    Object.assign(this, { gl, told: told_, solid: linked(gl, program(gl, solid)), cloth: linked(gl, program(gl, cloth)), ropes: new Ropes(gl), through: {} });
    for (const part of ['still', 'helm', 'yard', 'pole']) this[part] = this.laid(told_[part]);
    const { across, up } = told_, tri = [], many = (across + 1) * (up + 1);
    for (let j = 0; j < up; j++) for (let i = 0; i < across; i++) {
      const a = j * (across + 1) + i, b = a + across + 1;
      tri.push(a, b, a + 1, a + 1, b, b + 1);
    }
    for (const from of [many, many + 14]) for (let i = 0; i < 6; i++) tri.push(...[0, 1, 2, 2, 1, 3].map((k) => from + i * 2 + k));
    this.data = new Float32Array((many + 28) * 9);
    Object.assign(this, { many, clothCount: tri.length, clothVao: gl.createVertexArray(), clothBuffer: gl.createBuffer() });
    gl.bindVertexArray(this.clothVao);
    gl.bindBuffer(gl.ARRAY_BUFFER, this.clothBuffer);
    gl.bufferData(gl.ARRAY_BUFFER, this.data.byteLength, gl.DYNAMIC_DRAW);
    for (const k of [0, 1, 2]) {
      gl.enableVertexAttribArray(k);
      gl.vertexAttribPointer(k, 3, gl.FLOAT, false, 36, k * 12);
    }
    gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, gl.createBuffer());
    gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, new Uint16Array(tri), gl.STATIC_DRAW);
    gl.bindVertexArray(null);
  }

  again() {
    renewed(this, new Raft(this.gl, this.told, false));
  }

  laid({ corners, faces }) {
    const { gl } = this, vao = gl.createVertexArray();
    gl.bindVertexArray(vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, gl.createBuffer());
    gl.bufferData(gl.ARRAY_BUFFER, Uint8Array.from(atob(faces), (c) => c.charCodeAt(0)), gl.STATIC_DRAW);
    gl.enableVertexAttribArray(0);
    gl.vertexAttribPointer(0, 4, gl.SHORT, false, 12, 0);
    gl.enableVertexAttribArray(1);
    gl.vertexAttribPointer(1, 3, gl.BYTE, true, 12, 8);
    gl.bindVertexArray(null);
    return { vao, count: corners };
  }

  shaped({ pose, points, turn, ahead, helm, blows, ribbon, now, hand, set = 1 }) {
    const { data, told: t, many } = this, a = (turn * Math.PI) / 180, c = Math.cos(a), s = Math.sin(a), wide = t.across + 1, lies = this.fallen ?? 0, fc = Math.cos(lies), fs = Math.sin(lies), falls = ([x, y, z]) => [x * fc - y * fs, x * fs + y * fc, z], out = (k) => falls([points[k * 3] * c + points[k * 3 + 2] * s, points[k * 3 + 1], points[k * 3 + 2] * c - points[k * 3] * s + t.mast[2]]);
    for (let k = 0; k < many; k++) data.set(out(k), k * 9);
    const at = (k) => [data[k * 9], data[k * 9 + 1], data[k * 9 + 2]];
    for (let j = 0; j <= t.up; j++) for (let i = 0; i < wide; i++) {
      const k = j * wide + i, p = at(j * wide + Math.max(0, i - 1)), q = at(j * wide + Math.min(t.across, i + 1)), o = at(Math.max(0, j - 1) * wide + i), u = at(Math.min(t.up, j + 1) * wide + i), d = q.map((v, n) => v - p[n]), e = u.map((v, n) => v - o[n]), x = [d[1] * e[2] - d[2] * e[1], d[2] * e[0] - d[0] * e[2], d[0] * e[1] - d[1] * e[0]], l = Math.hypot(...x) || 1;
      data.set([x[0] / l, x[1] / l, x[2] / l, (i / t.across) * 3.46, (j / t.up) * 3.46, 0], k * 9 + 3);
    }
    const strong = Math.hypot(blows[0], blows[2]), way = strong > 0.3 ? [blows[0] / strong, blows[2] / strong] : [0, -1], limp = Math.max(0, 1 - strong / 2.5);
    for (let i = 0; i < 7; i++) {
      const u = i / 6, far = 0.62 * u, waves = Math.sin(u * 8 - now * (5 + strong)) * 0.06 * u;
      for (let e = 0; e < 2; e++) data.set([...falls([way[0] * far * (1 - limp) - way[1] * waves, t.top - 0.03 - e * (0.16 - 0.1 * u) - far * limp + waves * 0.3, t.mast[2] + way[1] * far * (1 - limp) + way[0] * waves]), -way[1], 0.15, way[0], u, e, 1], (many + i * 2 + e) * 9);
    }
    const pulled = ribbon?.pulled ?? Math.min(1, Math.max(0, (strong - 0.5) / 8.5)), swings = Math.PI * (ribbon?.back ?? 0) + (0.07 + 0.25 * pulled) * Math.sin(now * (3 + 15 * pulled)), rc = Math.cos(swings), rs = Math.sin(swings), to = [way[0] * rc + way[1] * rs, way[1] * rc - way[0] * rs], hangs = 1.45 * (1 - pulled);
    for (let i = 0; i < 7; i++) {
      const u = i / 6, bent = Math.min(1.5, hangs * (0.5 + 0.8 * u)), waves = Math.sin(u * 7 - now * (4 + 14 * pulled)) * (0.02 + 0.07 * pulled) * u, flat = 0.06 + RibbonLong * u * Math.cos(bent), low = RibbonLong * u * Math.sin(bent);
      for (let e = 0; e < 2; e++) data.set([...falls([0.05 + to[0] * flat - to[1] * waves, RibbonHigh - e * 0.12 * (1 - 0.4 * u) - low + waves * 0.3, t.mast[2] + to[1] * flat + to[0] * waves]), -to[1], 0.15, to[0], u, e, 1], (many + 14 + i * 2 + e) * 9);
    }
    const h = (helm * Math.PI) / 180, k = [Math.cos(h), Math.sin(h)], [x, y, z] = t.pivot;
    Object.assign(this, {
      pose, body: pose.matrix(), turn: [s, c],
      helmAt: new Float32Array([k[0], 0, -k[1], 0, 0, 1, 0, 0, k[1], 0, k[0], 0, x, y, z, 1]),
      yardAt: new Float32Array([...falls([c * ahead, 0, -s * ahead]), 0, -fs, fc, 0, 0, ...falls([s, 0, c]), 0, ...falls([0, -this.lowered(set), 0]).map((v, k) => v + t.mast[k]), 1]),
      poleAt: new Float32Array([fc, fs, 0, 0, -fs, fc, 0, 0, 0, 0, 1, 0, ...t.mast, 1]),
      clews: [out(0), out(t.across)], tucked: [out(t.across >> 1), out(t.up * wide + (t.across >> 1))], hand,
    });
  }

  lowered(set) {
    return Math.max(0, 1 - set) * 3.1;
  }

  shade(all) {
    const { told: t, pose } = this, [r, u, f] = pose.axes, sun = all.sunWay;
    return { sunHere: this.fallen ? [0, 1, 0] : [r, u, f].map((a) => a[0] * sun[0] + a[1] * sun[1] + a[2] * sun[2]), cloth: [this.turn[0], this.turn[1], t.mast[2], 0], clothSize: [1.73, 0.4, 3.86, 0] };
  }

  unmasted(pose) {
    const body = pose.matrix(), looks_ = new Float32Array(48);
    this.told.looks.forEach((l, i) => looks_.set(l, i * 3));
    return { draw: (all, counted) => {
      const { gl, solid: s, told: t, still: part } = this, { at } = pose;
      if (!within(all.seen, [at[0] - 3, at[1] - 1, at[2] - 3], [at[0] + 3, at[1] + 1.5, at[2] + 3])) return;
      gl.useProgram(s.p);
      gl.disable(gl.CULL_FACE);
      told(gl, s, { ...all, sunHere: [0, 1, 0], cloth: [1, 0, -1e4, 0], clothSize: [0.1, 0.1, 0.2, 0], body, own: still, looks_, sized: t.scale, even: 0 });
      gl.bindVertexArray(part.vao);
      gl.drawArrays(gl.TRIANGLES, 0, part.count);
      gl.bindVertexArray(null);
      counted.draws++;
      counted.triangles += part.count / 3;
    } };
  }

  another() {
    return Object.assign(Object.create(this), { data: new Float32Array(this.data.length), pose: null });
  }

  lines() {
    const { clews: [a, b], told: t, pose, hand } = this, [port, starboard] = a[0] < b[0] ? [a, b] : [b, a], from = pose.out(t.cleats[1]), to = pose.out(starboard);
    const held = hand && hand[0] < 0 ? 0 : 1, trail = this.trailing ? [{ from: pose.out([0.9, 0.1, -1.95]), to: this.trailing, sag: 0.25, wide: 0.012 }] : [];
    return [...trail, { from: pose.out(this.tucked[1]), to: pose.out(this.tucked[0]), sag: 0, wide: 0.012 }, ...[[pose.out(t.cleats[0]), pose.out(port)], [from, to]].flatMap(([a, b], side) => (hand && side === held ? [{ from: a, to: pose.out(hand), sag: 0.02, wide: 0.011 }, { from: pose.out(hand), to: b, sag: 0.01, wide: 0.011 }] : [{ from: a, to: b, sag: 0.03, wide: 0.011 }]))];
  }

  draw(all, counted) {
    const { gl, solid: s, cloth: w, told: t, pose } = this;
    if (!pose) return;
    const { at } = pose;
    if (!within(all.seen, [at[0] - Reach, at[1] - 1.5, at[2] - Reach], [at[0] + Reach, at[1] + 6.5, at[2] + Reach])) return void this.ropes.draw(all, all.eye, this.lines(), counted);
    const looks_ = new Float32Array(48);
    t.looks.forEach((l, i) => looks_.set(l, i * 3));
    const shade = this.shade(all);
    gl.useProgram(s.p);
    gl.disable(gl.CULL_FACE);
    told(gl, s, { ...all, ...shade, body: this.body, looks_, sized: t.scale });
    for (const [part, own] of [[this.still, still], [this.helm, this.helmAt], [this.yard, this.yardAt], [this.pole, this.poleAt]]) {
      told(gl, s, { own });
      gl.bindVertexArray(part.vao);
      gl.drawArrays(gl.TRIANGLES, 0, part.count);
      counted.draws++;
      counted.triangles += part.count / 3;
    }
    if (!(this.lets > 0)) this.drawsCloth(all, counted, w);
    this.ropes.draw(all, all.eye, this.lines(), counted);
  }

  drawsAfter(all, counted) {
    const { gl, pose } = this;
    if (!pose) return;
    this.through.kept ??= linked(gl, program(gl, seenThrough));
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
    gl.disable(gl.CULL_FACE);
    told(gl, (gl.useProgram(this.through.kept.p), this.through.kept), { lets: this.lets });
    this.drawsCloth(all, counted, this.through.kept);
    gl.disable(gl.BLEND);
  }

  drawsCloth(all, counted, w) {
    const { gl, told: t, clothBuffer } = this;
    gl.useProgram(w.p);
    told(gl, w, { ...all, body: this.body, sailTint: t.sail, flagTint: [0.5, 0.06, 0.035] });
    gl.bindVertexArray(this.clothVao);
    gl.bindBuffer(gl.ARRAY_BUFFER, clothBuffer);
    gl.bufferSubData(gl.ARRAY_BUFFER, 0, this.data);
    gl.drawElements(gl.TRIANGLES, this.clothCount, gl.UNSIGNED_SHORT, 0);
    gl.bindVertexArray(null);
    counted.draws++;
    counted.triangles += this.clothCount / 3;
  }
}
