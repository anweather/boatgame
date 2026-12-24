// The wooden platform one stands on over the clouds: old boards on beams, posts and a rail of poles, all boxes and rounds with their grain by sums, lit by the hour's sun and sky and by the cloud below, its rails' shadows on its boards; drawn over the finished picture.
import { FarAt } from './cloudlayer.js';

export const Wide = 3.2, Deep = 2.6;
const High = 1.06, Post = 0.055, Rail = 0.034;

const spread = (n) => {
  const x = Math.sin(n * 127.1) * 43758.5453;
  return x - Math.floor(x);
};

function parts() {
  const all = [], put = (at, half, turn, kind, salt) => all.push({ at, half, turn, kind, salt });
  for (let k = 0, x = -Wide; x < Wide - 0.02; k++) {
    const w = 0.17 + 0.07 * spread(k), gap = 0.008 + 0.012 * spread(k + 40), over = 0.1 * spread(k + 9);
    put([x + w / 2, -0.03 + 0.007 * (spread(k + 70) - 0.5), 0.06 * (spread(k + 5) - 0.5)], [w / 2, 0.028, Deep + 0.05 + over], 0.006 * (spread(k + 3) - 0.5), 0, k);
    x += w + gap;
  }
  for (const z of [-Deep + 0.25, 0, Deep - 0.25]) put([0, -0.16, z], [Wide + 0.12, 0.1, 0.08], 0, 0, 80 + z);
  const posts = [];
  for (const s of [-1, 1]) for (const k of [-1, -1 / 3, 1 / 3, 1]) posts.push([k * (Wide - 0.09), s * (Deep - 0.09)]);
  for (const s of [-1, 1]) for (const k of [0]) posts.push([s * (Wide - 0.09), k]);
  posts.forEach(([x, z], k) => put([x, 0.44, z], [Post, 0.68 + 0.03 * spread(k + 20), Post], 0.05 * (spread(k) - 0.5), 1, 100 + k));
  const rails = [];
  for (const y of [0.52, High]) {
    for (const s of [-1, 1]) rails.push([[0, y + 0.012 * s, s * (Deep - 0.09)], [Wide + 0.09, Rail, Rail], 2], [[s * (Wide - 0.09), y - 0.03, 0], [Rail, Rail, Deep + 0.09], 3]);
  }
  rails.forEach(([at, half, kind], k) => put(at, half, 0, kind, 200 + k));
  posts.forEach(([x, z], k) => put([x, High - 0.012, z], [Post + 0.016, 0.05, Post + 0.016], 0, 4, 300 + k));
  return { all, posts };
}

function meshed({ all }) {
  const v = [], box = (p) => {
    const c = Math.cos(p.turn), s = Math.sin(p.turn), put = (q, n, at) => v.push(p.at[0] + q[0] * c + q[2] * s, p.at[1] + q[1], p.at[2] - q[0] * s + q[2] * c, n[0] * c + n[2] * s, n[1], -n[0] * s + n[2] * c, at[0], at[1], p.kind, p.salt);
    if (p.kind === 0) {
      for (let a = 0; a < 3; a++) for (const e of [-1, 1]) {
        const b = (a + 1) % 3, d = (a + 2) % 3, n = [0, 0, 0], corners = [[-1, -1], [1, -1], [1, 1], [-1, 1]];
        n[a] = e;
        for (const i of [0, 1, 2, 0, 2, 3]) {
          const q = [0, 0, 0];
          q[a] = e * p.half[a];
          q[b] = corners[i][0] * p.half[b];
          q[d] = corners[i][1] * p.half[d];
          const long = p.half[2] > p.half[0] ? 2 : 0;
          put(q, n, [q[long], q[(long + 2) % 4 === 0 ? 0 : 2] + q[1]]);
        }
      }
      return;
    }
    const along = p.half.indexOf(Math.max(...p.half)), b = (along + 1) % 3, d = (along + 2) % 3, Sides = 12, r = Math.min(...p.half), bent = (u) => 1 + 0.07 * Math.sin(u * 5 + p.salt);
    const Steps = p.kind === 4 ? 1 : 8, round = p.kind === 4 ? 1 : along;
    if (p.kind === 4) {
      for (let k = 0; k < 4; k++) ring(p, 1, 2, 0, p.half[0], -p.half[1] + (k * p.half[1]) / 2, -p.half[1] + ((k + 1) * p.half[1]) / 2 - 0.004, Sides, put, () => 1);
      return;
    }
    for (let k = 0; k < Steps; k++) ring(p, round, b, d, r, -p.half[along] + (2 * p.half[along] * k) / Steps, -p.half[along] + (2 * p.half[along] * (k + 1)) / Steps, Sides, put, bent);
    for (let i = 0; i < Sides; i++) for (const e of [-1, 1]) for (const a of [null, i, i + 1]) {
      const q = [0, 0, 0], n = [0, 0, 0], t = (a / Sides) * Math.PI * 2;
      q[along] = e * p.half[along];
      n[along] = e;
      if (a !== null) (q[b] = Math.cos(t) * r * bent(q[along])), (q[d] = Math.sin(t) * r * bent(q[along]));
      put(q, n, [q[b], q[d]]);
    }
  };
  all.forEach(box);
  return new Float32Array(v);
}

function ring(p, along, b, d, r, from, till, sides, put, bent) {
  for (let i = 0; i < sides; i++) for (const [a, l] of [[i, from], [i + 1, from], [i + 1, till], [i, from], [i + 1, till], [i, till]]) {
    const t = (a / sides) * Math.PI * 2, q = [0, 0, 0], n = [0, 0, 0];
    q[along] = l;
    q[b] = Math.cos(t) * r * bent(l);
    q[d] = Math.sin(t) * r * bent(l);
    n[b] = Math.cos(t);
    n[d] = Math.sin(t);
    put(q, n, [l, t * r]);
  }
}

const Vert = `#version 300 es
precision highp float;
layout(location=0) in vec3 at;
layout(location=1) in vec3 normal;
layout(location=2) in vec4 told;
uniform mat4 seen;
uniform sampler2D clouds, far;${FarAt}
out vec3 p, n;
out vec4 k;
flat out vec4 within;
void main() {
  vec4 sum = vec4(0.0);
  for (int i = 0; i < 20; i++) {
    vec2 uv = vec2((float(i % 5) + 0.5) / 5.0, (float(i / 5) + 0.5) / 4.0);
    vec4 c = textureLod(clouds, uv, 0.0);
    float in_ = (1.0 - c.a) * smoothstep(500.0, 80.0, farAt(far, uv));
    sum += vec4(c.rgb / max(1.0 - c.a, 0.05), 1.0) * in_;
  }
  within = vec4(sum.rgb / max(sum.a, 1e-3), smoothstep(0.35, 0.95, sum.a / 20.0));
  p = at; n = normal; k = told; gl_Position = seen * vec4(at, 1.0); }`;

const Frag = (posts) => `#version 300 es
precision highp float;
in vec3 p, n;
in vec4 k;
flat in vec4 within;
uniform vec3 eye, sun, sunColour, top, bottom, flash;
uniform float overcast;
out vec4 made;
const vec2 Posts[${posts.length}] = vec2[](${posts.map(([x, z]) => `vec2(${x.toFixed(4)}, ${z.toFixed(4)})`).join(', ')});
float hash(vec2 q) { q = fract(q * vec2(123.34, 456.21)); q += dot(q, q + 45.32); return fract(q.x * q.y); }
float noise(vec2 q) { vec2 i = floor(q), f = q - i; f = f * f * (3.0 - 2.0 * f); return mix(mix(hash(i), hash(i + vec2(1, 0)), f.x), mix(hash(i + vec2(0, 1)), hash(i + 1.0), f.x), f.y); }
float bar(float off, float half_, float soft) { return 1.0 - smoothstep(half_ - soft, half_ + soft, abs(off)); }
float lit(vec3 q) {
  if (sun.y < 0.01) return 1.0;
  float shade = 0.0;
  for (int e = 0; e < 4; e++) {
    float s = (e & 1) == 0 ? 1.0 : -1.0, along = e < 2 ? sun.z : sun.x, side = e < 2 ? s * ${(Deep - 0.09).toFixed(3)} - q.z : s * ${(Wide - 0.09).toFixed(3)} - q.x, t = side / (abs(along) < 1e-4 ? 1e-4 : along);
    if (t < 0.05) continue;
    vec3 r = q + sun * t;
    float reach = e < 2 ? step(abs(r.x), ${Wide.toFixed(2)}) : step(abs(r.z), ${Deep.toFixed(2)}), soft = 0.006 + t * 0.0047;
    shade = max(shade, reach * max(bar(r.y - ${High.toFixed(2)}, ${Rail}, soft), bar(r.y - 0.52, ${Rail}, soft)));
  }
  float flat_ = max(dot(sun.xz, sun.xz), 1e-5);
  for (int i = 0; i < ${posts.length}; i++) {
    vec2 o = Posts[i] - q.xz;
    float t = dot(o, sun.xz) / flat_;
    if (t < 0.12 || q.y + sun.y * t > 1.12) continue;
    shade = max(shade, bar(length(o - sun.xz * t), ${Post}, 0.006 + t * 0.0047));
  }
  return 1.0 - shade;
}
void main() {
  vec3 m = normalize(n), d = normalize(p - eye);
  vec2 g = k.xy;
  float salt = k.w * 7.31, near = 1.0 - smoothstep(2.0, 7.0, length(p - eye));
  float rings = noise(vec2(g.x * 2.2 + salt, g.y * 46.0 + 1.6 * noise(vec2(g.x * 1.3, salt)))), fine = noise(vec2(g.x * 9.0 + salt, g.y * 260.0)), broad = noise(vec2(g.x * 0.8 + salt, g.y * 5.0));
  vec3 wood = mix(vec3(0.17, 0.145, 0.12), vec3(0.36, 0.335, 0.30), 0.25 + 0.45 * rings + 0.3 * broad);
  wood *= mix(1.0, 0.72 + 0.5 * fine, near);
  float crack = smoothstep(0.035, 0.0, abs(noise(vec2(g.x * 0.9 + salt * 3.0, g.y * 24.0)) - 0.5)) * smoothstep(0.55, 0.75, noise(vec2(g.x * 1.7 + salt, 3.0)));
  wood *= 1.0 - 0.65 * crack * near;
  wood *= 0.82 + 0.34 * hash(vec2(k.w, 3.7));
  if (k.z > 3.5) wood = vec3(0.30, 0.25, 0.17) * (0.55 + 0.6 * smoothstep(0.2, 0.8, abs(fract(g.x * 80.0 + g.y * 3.0) - 0.5) * 2.0));
  float nail = k.z < 0.5 ? smoothstep(0.012, 0.008, length(vec2(abs(abs(p.z) - ${(Deep - 0.25).toFixed(2)}), g.y - 0.0))) : 0.0;
  wood = mix(wood, vec3(0.05), nail);
  float through = lit(p), up = m.y * 0.5 + 0.5;
  through *= 1.0 - within.a;
  wood *= mix(1.0, 0.72, within.a);
  vec3 light = sunColour * max(dot(m, sun), 0.0) * through + within.rgb * within.a * mix(0.35, 0.95, up) + mix(bottom, top, up) * (1.0 - 0.8 * within.a) * (0.75 + 0.25 * smoothstep(0.0, 0.5, p.y + 0.02)) + flash;
  vec3 h = normalize(sun - d);
  vec3 c = wood * light + sunColour * through * pow(max(dot(m, h), 0.0), 28.0) * 0.05 * (0.5 + fine);
  c = mix(within.rgb, c, exp(-length(p - eye) / 32.0 * within.a));
  float most = max(c.r, max(c.g, c.b)), held = most <= 0.75 ? most : 0.75 + 0.25 * (1.0 - exp(-(most - 0.75) / 0.25));
  c *= held / max(most, 1e-5);
  made = vec4(mix(c * 12.92, 1.055 * pow(max(c, 0.0), vec3(1.0 / 2.4)) - 0.055, step(vec3(0.0031308), c)), 1.0);
}`;

export class Platform {
  constructor(gl) {
    this.gl = gl;
    const made = parts(), data = meshed(made), p = (this.p = gl.createProgram());
    for (const [kind, text] of [[gl.VERTEX_SHADER, Vert], [gl.FRAGMENT_SHADER, Frag(made.posts)]]) {
      const s = gl.createShader(kind);
      gl.shaderSource(s, text);
      gl.compileShader(s);
      if (!gl.getShaderParameter(s, gl.COMPILE_STATUS)) throw new Error(gl.getShaderInfoLog(s));
      gl.attachShader(p, s);
    }
    gl.linkProgram(p);
    this.at = Object.fromEntries(['seen', 'eye', 'sun', 'sunColour', 'top', 'bottom', 'flash', 'clouds', 'far'].map((n) => [n, gl.getUniformLocation(p, n)]));
    this.held = gl.createVertexArray();
    gl.bindVertexArray(this.held);
    gl.bindBuffer(gl.ARRAY_BUFFER, gl.createBuffer());
    gl.bufferData(gl.ARRAY_BUFFER, data, gl.STATIC_DRAW);
    [[0, 3, 0], [1, 3, 12], [2, 4, 24]].forEach(([i, k, at]) => {
      gl.enableVertexAttribArray(i);
      gl.vertexAttribPointer(i, k, gl.FLOAT, false, 40, at);
    });
    gl.bindVertexArray(null);
    this.many = data.length / 10;
  }

  draw({ eye, right, over, forward, tans }, { sun, sunColour, top, bottom, flash }, { clouds, far: away }) {
    const gl = this.gl, near = 0.05, far = 60, a = (far + near) / (far - near), b = (-2 * far * near) / (far - near), dot = (u, v) => u[0] * v[0] + u[1] * v[1] + u[2] * v[2], seen = new Float32Array(16);
    [right.map((x) => x / tans[0]), over.map((x) => x / tans[1]), forward.map((x) => x * a), forward].forEach((row, i) => {
      for (let c = 0; c < 3; c++) seen[c * 4 + i] = row[c];
      seen[12 + i] = -dot(row, eye) + (i === 2 ? b : 0);
    });
    gl.useProgram(this.p);
    gl.enable(gl.DEPTH_TEST);
    gl.depthMask(true);
    gl.clear(gl.DEPTH_BUFFER_BIT);
    gl.uniformMatrix4fv(this.at.seen, false, seen);
    for (const [n, v] of Object.entries({ eye, sun, sunColour, top, bottom, flash })) gl.uniform3fv(this.at[n], v);
    [[clouds, this.at.clouds], [away, this.at.far]].forEach(([picture, where], unit) => {
      gl.activeTexture(gl.TEXTURE0 + unit);
      gl.bindTexture(gl.TEXTURE_2D, picture);
      gl.uniform1i(where, unit);
    });
    gl.bindVertexArray(this.held);
    gl.drawArrays(gl.TRIANGLES, 0, this.many);
    gl.bindVertexArray(null);
    gl.disable(gl.DEPTH_TEST);
  }
}
