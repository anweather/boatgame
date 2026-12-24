// The few things round the people of the reef on their page, made by sums: a ledge to sit on, kelp to sleep tied to, a bundle to carry, parrotfish to herd, a child's bell of air to hold out, and the great bell of the meeting with its water's skin and the fire inside it. Each is one mesh, drawn in the stage's own light.
import { linked, program, told } from './gl.js';
import { light } from './water.js';

const Vert = `
uniform mat4 seen;
uniform vec4 stands;
uniform float turns, waterClock;
layout(location=0) in vec3 corner;
layout(location=1) in vec3 facing;
layout(location=2) in vec4 tint;
layout(location=3) in float sways;
out vec3 at, normal, own;
out float kind;
void main() {
  float s = sin(turns), c = cos(turns);
  vec3 p = corner * stands.w, n = facing;
  if (tint.a > 1.5 && tint.a < 2.5) p.x += sin(waterClock * 9.0 + stands.x * 7.0 + corner.z * 9.0) * 0.16 * sways * stands.w;
  else p += vec3(sin(waterClock * 0.8 + corner.y * 1.7 + stands.x), 0.0, sin(waterClock * 0.63 + corner.y * 1.3 + stands.z)) * 0.22 * sways;
  p = vec3(p.x * c + p.z * s, p.y, -p.x * s + p.z * c);
  normal = vec3(n.x * c + n.z * s, n.y, -n.x * s + n.z * c);
  at = p + stands.xyz;
  own = tint.rgb;
  kind = tint.a;
  gl_Position = seen * vec4(at, 1.0);
}`;
const Solid = {
  vert: Vert,
  frag: `${light}
in vec3 at, normal, own;
in float kind;
out vec4 colour;
void main() {
  vec3 n = normalize(normal);
  if (dot(n, eyeAt - at) < 0.0) n = -n;
  colour = seenAs(own, at, n, 0.0, kind > 0.5 ? 0.9 : 0.1);
}`,
};
const Clear = {
  vert: Vert,
  frag: `${light}
in vec3 at, normal, own;
in float kind;
uniform float brightly;
out vec4 colour;
void main() {
  vec3 n = normalize(normal), v = normalize(eyeAt - at);
  if (dot(n, v) < 0.0) n = -n;
  float rim = pow(1.0 - dot(n, v), 2.2);
  if (kind > 2.5) {
    vec2 q = at.xz * 9.0;
    vec3 w = normalize(vec3(0.10 * sin(q.x + waterClock * 1.7 + sin(q.y)), 1.0, 0.10 * cos(q.y * 1.1 - waterClock * 1.4 + sin(q.x))));
    vec3 r = reflect(-v, w);
    float fire = pow(max(dot(normalize(fireAt - at), r), 0.0), 24.0) * warmth;
    vec3 c = mix(waterAt(vec3(r.x, abs(r.y), r.z)) * 1.3, vec3(0.80, 0.92, 0.95), 0.18) + vec3(1.0, 0.48, 0.14) * fire * 1.6;
    colour = vec4(film(c), 1.0) * (0.42 + 0.4 * rim);
    return;
  }
  vec3 inside = vec3(1.0, 0.46, 0.14) * warmth * (0.22 + 0.8 / (0.5 + dot(fireAt - at, fireAt - at)));
  vec3 c = own * (0.5 + 0.5 * n.y) * 0.5 + rim * vec3(0.55, 0.85, 0.88) + inside;
  colour = vec4(film(c), 1.0) * clamp(0.05 + 0.50 * rim + 0.05 * warmth, 0.0, 0.9);
}`,
};
const Fire = {
  vert: `
uniform mat4 seen;
uniform vec3 fireAt, across;
uniform float big;
out vec2 uv;
void main() {
  uv = vec2(float(gl_VertexID & 1), float(gl_VertexID >> 1)) * 2.0 - 1.0;
  gl_Position = seen * vec4(fireAt + across * uv.x * 0.11 * big + vec3(0.0, (uv.y * 0.5 + 0.38) * 0.30 * big, 0.0), 1.0);
}`,
  frag: `
in vec2 uv;
uniform float waterClock, warmth;
out vec4 colour;
void main() {
  float up = uv.y * 0.5 + 0.5, t = waterClock;
  float x = uv.x + 0.22 * up * sin(t * 7.0 + up * 5.0) + 0.10 * up * sin(t * 13.0 + up * 9.0);
  float wide = 0.62 * pow(max(up + 0.04, 0.0), 0.45) * pow(max(1.0 - up, 0.0), 0.75) * 1.25, d = abs(x) / max(wide, 1e-3);
  float on = smoothstep(1.0, 0.35, d) * smoothstep(0.0, 0.10, up);
  vec3 c = mix(vec3(1.0, 0.30, 0.04), vec3(1.0, 0.86, 0.45), smoothstep(0.9, 0.1, d + up * 0.45));
  colour = vec4(c, 0.55) * on * warmth;
}`,
};

const lin = (r, g, b) => [r, g, b].map((v) => (v / 255) ** 2.2);

class Built {
  constructor() {
    this.all = [];
    this.tri = [];
  }

  grid(rows, cols, at, tint, kind = 0, sways = () => 0, round = true) {
    const first = this.all.length, P = [];
    for (let i = 0; i < rows; i++) for (let j = 0; j < cols; j++) P.push(at(i / (rows - 1), round ? j / cols : j / (cols - 1)));
    const N = P.map(() => [0, 0, 0]);
    for (let i = 0; i < rows - 1; i++) for (let j = 0; j < cols - (round ? 0 : 1); j++) {
      const a = i * cols + j, b = i * cols + ((j + 1) % cols), quad = [[a, b, a + cols], [b, b + cols, a + cols]];
      for (const [x, y, z] of quad) {
        const u = P[y].map((v, k) => v - P[x][k]), w = P[z].map((v, k) => v - P[x][k]), n = [u[1] * w[2] - u[2] * w[1], u[2] * w[0] - u[0] * w[2], u[0] * w[1] - u[1] * w[0]];
        for (const v of [x, y, z]) for (let k = 0; k < 3; k++) N[v][k] += n[k];
        this.tri.push(first + x, first + y, first + z);
      }
    }
    P.forEach((p, i) => {
      const m = Math.hypot(...N[i]) || 1, u = Math.floor(i / cols) / (rows - 1), v = (i % cols) / cols;
      this.all.push([...p, ...N[i].map((n) => n / m), ...(typeof tint === 'function' ? tint(u, v, p) : tint), kind, sways(u, v)]);
    });
    return this;
  }

  lathe(profile, cols, tint, kind, sways, wobble = () => 1) {
    return this.grid(profile.length, cols, (u, v) => {
      const [r, y] = profile[Math.round(u * (profile.length - 1))], a = v * Math.PI * 2, w = wobble(u, a);
      return [Math.sin(a) * r * w, y, Math.cos(a) * r * w];
    }, tint, kind, sways);
  }

  tube(points, r, tint, kind = 0, sways = () => 0) {
    return this.grid(points.length, 6, (u, v) => {
      const p = points[Math.round(u * (points.length - 1))], a = v * Math.PI * 2;
      return [p[0] + Math.cos(a) * r, p[1] + Math.sin(a) * r * 0.4, p[2] + Math.sin(a) * r];
    }, tint, kind, sways);
  }
}

const lump = (a, y, s) => 1 + 0.16 * Math.sin(a * 3 + s) + 0.10 * Math.sin(a * 5 + y * 6 + s * 2) + 0.05 * Math.sin(a * 11 + y * 13);
export const Bell = { wide: 1.28, foot: 1.12, high: 1.42 };

function ledge() {
  const b = new Built(), stone = (u, v, p) => lin(...(p[1] > -0.04 ? [142, 128, 104] : [96, 92, 88]).map((c, k) => c * (1 + 0.13 * Math.sin(p[0] * 9 + p[2] * 7 + p[1] * 11)) + k * 0));
  b.lathe([[0.001, 0.0], [0.30, 0.0], [0.52, -0.02], [0.60, -0.09], [0.55, -0.24], [0.66, -0.45], [0.86, -0.72], [1.05, -1.0]], 22, stone, 0, () => 0, (u, a) => (u < 0.2 ? 1 : lump(a, u, 1)));
  for (let i = 0; i < 9; i++) {
    const a = i * 2.4 + 0.6, r = 0.62 + 0.14 * Math.sin(i * 5), y = -0.42 - 0.25 * Math.abs(Math.sin(i * 3)), t = [lin(196, 120, 96), lin(176, 104, 132), lin(204, 164, 92)][i % 3], s = 0.07 + 0.05 * Math.abs(Math.sin(i * 7));
    b.grid(6, 9, (u, v) => [Math.sin(a) * r + Math.sin(v * 6.283) * Math.sin(u * 3.14) * s * (1 + 0.2 * Math.sin(v * 25)), y + Math.cos(u * 3.14) * s * 1.1, Math.cos(a) * r + Math.cos(v * 6.283) * Math.sin(u * 3.14) * s], t);
  }
  return b;
}

function kelp() {
  const b = new Built(), high = 5.2, olive = lin(98, 104, 44), gold = lin(134, 122, 52);
  b.tube(Array.from({ length: 22 }, (_, i) => [0.05 * Math.sin(i * 0.7), (i / 21) * high, 0.05 * Math.cos(i * 0.5)]), 0.016, olive, 1, (u) => u * u * 2.6);
  for (let i = 1; i < 44; i++) {
    const y = (i / 44) * high, a = i * 2.4, long = 0.42 + 0.14 * Math.sin(i * 3), s = Math.sin(a), c = Math.cos(a);
    b.grid(7, 3, (u, v) => {
      const w = (v - 0.5) * 0.17 * Math.sin(Math.PI * Math.min(1, u * 0.92 + 0.08)), droop = 0.10 * u + 0.18 * u * u;
      return [s * long * u + c * w, y + droop + 0.012 * Math.sin(u * 14 + v * 5), c * long * u - s * w];
    }, (u, v) => (Math.round(v * 3) === 1 ? gold : olive), 1, (u) => (y / high) ** 2 * 2.6 + u * 0.18, false);
  }
  return b;
}

function load() {
  const b = new Built(), net = lin(124, 104, 66);
  b.grid(9, 14, (u, v) => {
    const a = v * 6.283, r = 0.17 * Math.sin(Math.PI * Math.min(1, u * 0.96 + 0.02)) ** 0.7 * (1 + 0.08 * Math.sin(a * 5 + u * 9));
    return [Math.sin(a) * r * 1.35, 0.15 - 0.30 * u, Math.cos(a) * r];
  }, (u, v) => ((Math.round(u * 8) + Math.round(v * 14)) % 2 ? lin(202, 128, 98) : net), 0);
  for (let i = 0; i < 6; i++) b.tube(Array.from({ length: 5 }, (_, k) => [0.20 * Math.sin(i * 1.05) * (1 - 0.1 * k), 0.10 + 0.05 * k + 0.02 * Math.sin(i * 3), 0.14 * Math.cos(i * 1.05) * (1 - 0.1 * k)]), 0.016, [lin(232, 206, 168), lin(206, 112, 118), lin(214, 172, 84)][i % 3]);
  return b;
}

function fish() {
  const b = new Built(), side = (u, v) => (Math.abs(v - 0.5) < 0.2 ? lin(196, 124, 104) : u < 0.16 ? lin(214, 160, 84) : lin(38, 112, 118));
  b.grid(9, 8, (u, v) => {
    const a = v * 6.283, r = 0.085 * Math.sin(Math.PI * Math.min(1, u * 0.93 + 0.05)) ** 0.75;
    return [Math.sin(a) * r * 0.42, Math.cos(a) * r, 0.18 - 0.36 * u];
  }, side, 2, (u) => u * u);
  b.grid(4, 3, (u, v) => [0, (v - 0.5) * (0.05 + 0.15 * u), -0.17 - 0.10 * u + 0.05 * Math.abs(v - 0.5) * u], lin(206, 150, 80), 2, (u) => 1 + u * 0.5, false);
  b.grid(3, 6, (u, v) => [0, 0.075 + 0.035 * u - 0.02 * v, 0.10 - 0.22 * v - 0.02 * u], lin(222, 132, 120), 2, (u, v) => v * v, false);
  return b;
}

const dome = (wide, high, foot, rows = 12) => Array.from({ length: rows }, (_, i) => {
  const a = (i / (rows - 1)) * Math.PI * 0.5;
  return [Math.max(0.001, Math.sin(a) ** 0.8 * wide), foot + Math.cos(a) * high];
});

function bellFrame() {
  const b = new Built(), bone = lin(176, 162, 134), cord = lin(112, 92, 58), { wide, foot, high } = Bell, line = dome(wide, high, foot, 14);
  for (let i = 0; i < 9; i++) {
    const a = (i / 9) * 6.283 + 0.2;
    b.tube(line.map(([r, y]) => [Math.sin(a) * r * 1.01, y + 0.01, Math.cos(a) * r * 1.01]), 0.022, bone, 1);
  }
  for (const [k, r] of [[13, 0.030], [9, 0.014], [6, 0.014]]) b.grid(2 + 5, 48, (u, v) => {
    const a = v * 6.283, c = u * 6.283;
    return [Math.sin(a) * (line[k][0] + Math.cos(c) * r), line[k][1] + Math.sin(c) * r, Math.cos(a) * (line[k][0] + Math.cos(c) * r)];
  }, k === 13 ? bone : cord, 0);
  for (let i = 0; i < 5; i++) {
    const a = (i / 5) * 6.283;
    b.tube(Array.from({ length: 8 }, (_, k) => [Math.sin(a) * (wide + 0.16 * (k / 7)), foot - (foot + 0.9) * (k / 7), Math.cos(a) * (wide + 0.16 * (k / 7))]), 0.010, cord);
    b.grid(6, 9, (u, v) => [Math.sin(a) * (wide + 0.16) + Math.sin(v * 6.283) * Math.sin(u * 3.14) * 0.17, -0.86 + Math.cos(u * 3.14) * 0.13, Math.cos(a) * (wide + 0.16) + Math.cos(v * 6.283) * Math.sin(u * 3.14) * 0.15], lin(112, 106, 98));
  }
  return b;
}

const Made = {
  ledge, kelp, load, fish, bellFrame,
  bellSkin: () => new Built().lathe(dome(Bell.wide, Bell.high, Bell.foot, 18), 40, lin(150, 170, 160), 0),
  bellWater: () => new Built().grid(6, 40, (u, v) => [Math.sin(v * 6.283) * Bell.wide * 0.985 * u, Bell.foot + 0.03, Math.cos(v * 6.283) * Bell.wide * 0.985 * u], [1, 1, 1], 3),
  smallFrame: () => new Built().lathe([[0.006, 0.17], [0.02, 0.165], [0.03, 0.15]], 10, lin(226, 214, 188)).lathe([[0.128, -0.10], [0.137, -0.107], [0.128, -0.114]], 24, lin(226, 214, 188)),
  smallSkin: () => new Built().lathe(dome(0.13, 0.25, -0.105, 12), 24, lin(170, 200, 200), 0),
  torch: () => new Built().tube(Array.from({ length: 5 }, (_, i) => [0, -0.42 + i * 0.10, 0]), 0.017, lin(110, 78, 48)).lathe([[0.02, -0.06], [0.036, -0.04], [0.038, 0.02], [0.024, 0.05]], 9, lin(60, 44, 34)),
};

export class Props {
  constructor(gl) {
    Object.assign(this, { gl, solid: linked(gl, program(gl, Solid)), clear: linked(gl, program(gl, Clear)), fire: linked(gl, program(gl, Fire)), none: gl.createVertexArray(), meshes: {}, list: [], flame: 0 });
  }

  mesh(name) {
    if (!this.meshes[name]) {
      const gl = this.gl, m = Made[name](), vao = gl.createVertexArray();
      gl.bindVertexArray(vao);
      gl.bindBuffer(gl.ARRAY_BUFFER, gl.createBuffer());
      gl.bufferData(gl.ARRAY_BUFFER, new Float32Array(m.all.flat()), gl.STATIC_DRAW);
      [[3, 0], [3, 12], [4, 24], [1, 40]].forEach(([n, at], i) => (gl.enableVertexAttribArray(i), gl.vertexAttribPointer(i, n, gl.FLOAT, false, 44, at)));
      gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, gl.createBuffer());
      gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, new Uint32Array(m.tri), gl.STATIC_DRAW);
      gl.bindVertexArray(null);
      this.meshes[name] = { vao, count: m.tri.length };
    }
    return this.meshes[name];
  }

  draw(all, m, counted) {
    const gl = this.gl, lay = (s, things) => {
      gl.useProgram(s.p);
      told(gl, s, { ...all, eyeAt: all.eye });
      for (const { name, at, size = 1, yaw = 0 } of things) {
        const o = this.mesh(name);
        told(gl, s, { stands: [...at, size], turns: yaw });
        gl.bindVertexArray(o.vao);
        gl.drawElements(gl.TRIANGLES, o.count, gl.UNSIGNED_INT, 0);
        if (counted) {
          counted.triangles += o.count / 3;
          counted.draws++;
        }
      }
    }, see = (o) => /Skin|Water/.test(o.name);
    lay(this.solid, this.list.filter((o) => !see(o)));
    const clear = this.list.filter(see).sort((a, b) => Math.hypot(...b.at.map((v, i) => v - all.eye[i])) - Math.hypot(...a.at.map((v, i) => v - all.eye[i])));
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.ONE, gl.ONE_MINUS_SRC_ALPHA);
    gl.depthMask(false);
    if (this.flame > 0) {
      gl.useProgram(this.fire.p);
      told(gl, this.fire, { ...all, across: m.r, big: this.flame });
      gl.bindVertexArray(this.none);
      gl.drawArrays(gl.TRIANGLE_STRIP, 0, 4);
    }
    if (clear.length) lay(this.clear, clear);
    gl.depthMask(true);
    gl.disable(gl.BLEND);
    gl.bindVertexArray(null);
  }
}
