// Draws what a challenge asks for: its shapes by their sixteen numbers, its ground, the sea and the sky, one view for one or two for two. It decides nothing.
const Common = `#version 300 es
precision highp float;
precision highp sampler2DShadow;
`, Air = `
uniform vec3 eye, sun;
vec3 heaven(vec3 d) {
  float up = clamp(d.y, 0.0, 1.0);
  vec3 c = mix(vec3(0.80, 0.88, 0.92), vec3(0.22, 0.48, 0.78), pow(up + 0.0001, 0.55));
  float near = max(dot(d, sun), 0.0);
  return c + vec3(1.0, 0.78, 0.5) * (0.22 * pow(near + 0.0001, 8.0) + 0.6 * smoothstep(0.9994, 0.9998, near));
}
float hash(vec2 p) { return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453); }
float noise(vec2 p) {
  vec2 i = floor(p), f = p - i;
  f = f * f * (3.0 - 2.0 * f);
  return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), f.x), mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), f.x), f.y);
}
vec3 aired(vec3 c, vec3 at) {
  vec3 way = at - eye;
  float far = length(way);
  return mix(c, heaven(normalize(vec3(way.x, abs(way.y) * 0.3 + 0.001, way.z))), 1.0 - exp(-far * 0.0055));
}
vec3 toned(vec3 c) { c = max(c * 0.78, vec3(0.0)); c = c * (2.51 * c + 0.03) / (c * (2.43 * c + 0.59) + 0.14); return pow(clamp(c, 0.0, 1.0), vec3(0.4545)); }
`, Lit = `
uniform sampler2DShadow shades;
uniform mat4 shadeOf;
uniform vec4 dark, spot;
uniform float darkTop;
float sunlit(vec3 at, vec3 n) {
  vec4 p = shadeOf * vec4(at + n * 0.07, 1.0);
  vec3 q = p.xyz * 0.5 + 0.5;
  if (q.x < 0.01 || q.x > 0.99 || q.y < 0.01 || q.y > 0.99 || q.z > 0.99) return 1.0;
  float s = 0.0, t = 0.85 / 2048.0;
  s += texture(shades, vec3(q.xy + vec2(-t, -t), q.z - 0.0009));
  s += texture(shades, vec3(q.xy + vec2(t, -t), q.z - 0.0009));
  s += texture(shades, vec3(q.xy + vec2(-t, t), q.z - 0.0009));
  s += texture(shades, vec3(q.xy + vec2(t, t), q.z - 0.0009));
  return s * 0.25;
}
vec3 light(vec3 c, vec3 n, vec3 at) {
  float face = max(dot(n, sun), 0.0) * sunlit(at, n);
  vec3 all = vec3(1.75, 1.5, 1.15) * face + mix(vec3(0.34, 0.31, 0.27), vec3(0.42, 0.54, 0.68), n.y * 0.5 + 0.5);
  if (dark.z > dark.x && at.x > dark.x - 0.02 && at.x < dark.z + 0.02 && at.z > dark.y && at.z < dark.w && at.y < darkTop - 0.02) {
    float off = length(at - spot.xyz), lit = spot.w > 0.01 ? 1.0 - smoothstep(spot.w * 0.72, spot.w * 1.15, off) : 0.0;
    all = vec3(0.022, 0.026, 0.034) + vec3(1.9, 1.55, 1.0) * lit * (0.35 + 0.65 * max(n.y, 0.0)) + vec3(0.10, 0.08, 0.05) * spot.w / (1.0 + off * off * 0.5);
  }
  return c * all;
}
`;
const Shape = {
  vert: `${Common}
layout(location=0) in vec3 p; layout(location=1) in vec3 n;
layout(location=2) in vec3 at; layout(location=3) in vec3 ax; layout(location=4) in vec3 ay; layout(location=5) in vec3 az; layout(location=6) in vec4 tint;
uniform mat4 view;
out vec3 where, facing, local; out vec4 colour;
void main() {
  where = at + ax * p.x + ay * p.y + az * p.z;
  vec3 a = cross(ay, az), b = cross(az, ax), c = cross(ax, ay);
  float hand = dot(ax, a) < 0.0 ? -1.0 : 1.0;
  facing = normalize((a * n.x + b * n.y + c * n.z) * hand + vec3(1e-9));
  local = vec3(p.x * length(ax), p.y * length(ay), p.z * length(az));
  colour = tint;
  gl_Position = view * vec4(where, 1.0);
}`,
  frag: `${Common}${Air}${Lit}
in vec3 where, facing, local; in vec4 colour; out vec4 put;
void main() {
  vec3 n = normalize(facing), c = colour.rgb;
  float grain = noise(vec2(local.x * 9.0 + local.z * 7.0, local.y * 2.3)) * 0.16 + noise(local.xz * 31.0 + local.y * 17.0) * 0.06;
  c = c * c * (0.9 + grain);
  vec3 lit = light(c, n, where);
  lit = mix(lit, c * 3.2, colour.a);
  put = vec4(toned(aired(lit, where)), 1.0);
}`,
};
const Ground = {
  vert: `${Common}
layout(location=0) in vec3 p; layout(location=1) in vec3 n; uniform mat4 view; out vec3 where, facing;
void main() { where = p; facing = n; gl_Position = view * vec4(p, 1.0); }`,
  frag: `${Common}${Air}${Lit}
uniform float drift;
in vec3 where, facing; out vec4 put;
void main() {
  vec3 n = normalize(facing);
  vec2 g = where.xz + vec2(0.0, drift);
  float big = noise(g * 0.35), small = noise(g * 5.0), fine = noise(g * 23.0), h = where.y;
  vec3 sand = mix(vec3(0.70, 0.56, 0.34), vec3(0.83, 0.70, 0.46), big) * (0.88 + 0.12 * small + 0.08 * fine);
  float ripple = sin(g.y * 9.0 + sin(g.x * 1.3) * 1.6 + big * 7.0) * 0.5 + 0.5;
  sand *= 0.95 + 0.06 * ripple;
  sand = mix(sand * vec3(0.62, 0.60, 0.60), sand, smoothstep(0.02, 0.22, h));
  vec3 grass = mix(vec3(0.16, 0.27, 0.07), vec3(0.34, 0.42, 0.13), small * 0.6 + big * 0.4) * (0.75 + 0.35 * fine);
  vec3 rock = vec3(0.30, 0.28, 0.25) * (0.7 + 0.4 * small + 0.2 * fine);
  vec3 c = mix(sand, grass, smoothstep(0.75, 1.5, h + big * 0.7));
  c = mix(rock, c, smoothstep(0.62, 0.8, n.y));
  put = vec4(toned(aired(light(c, n, where), where)), 1.0);
}`,
};
const Sea = {
  vert: `${Common}
layout(location=0) in vec4 p; layout(location=1) in float lift; uniform mat4 view; out vec3 where; out float deep, high;
void main() { where = vec3(p.x, lift, p.z); deep = lift - p.w; high = lift; gl_Position = view * vec4(where, 1.0); }`,
  frag: `${Common}${Air}${Lit}
uniform float clock, drift;
in vec3 where; in float deep, high; out vec4 put;
vec2 wave(vec2 p, vec2 way, float much, float fast) { return way * cos(dot(p, way) + clock * fast) * much; }
void main() {
  if (deep < 0.0) discard;
  vec2 g = where.xz + vec2(0.0, drift);
  vec2 s = wave(g, vec2(1.7, 0.9), 0.030, 1.6) + wave(g, vec2(-1.1, 2.3), 0.026, 1.9) + wave(g, vec2(4.1, -2.6), 0.012, 2.9) + wave(g, vec2(-3.3, -5.2), 0.009, 3.4) + (vec2(noise(g * 2.6 + clock * 0.5), noise(g * 2.6 - clock * 0.4 + 9.0)) - 0.5) * 0.10;
  vec3 way = where - eye;
  float far = length(way), calm = 1.0 / (1.0 + far * 0.03);
  vec3 big = normalize(cross(dFdy(where), dFdx(where)) + vec3(0.0, 1e-6, 0.0));
  if (big.y < 0.0) big = -big;
  vec3 n = normalize(big + vec3(-s.x, 0.0, -s.y) * calm * 1.4), d = way / max(far, 0.001), r = reflect(d, n);
  float fresnel = 0.03 + 0.97 * pow(clamp(1.0 - max(dot(-d, n), 0.0), 0.0, 1.0), 5.0), shade = 0.45 + 0.55 * sunlit(where, vec3(0.0, 1.0, 0.0));
  vec3 body = mix(vec3(0.05, 0.42, 0.42), vec3(0.008, 0.10, 0.19), 1.0 - exp(-deep * 0.42)) * shade + vec3(0.02, 0.10, 0.09) * max(high, 0.0);
  vec3 c = mix(body, heaven(normalize(vec3(r.x, abs(r.y) + 0.02, r.z))), fresnel);
  c += vec3(1.5, 1.2, 0.8) * pow(max(dot(r, sun), 0.0001), 180.0) * shade;
  float lace = noise(g * 3.1 + vec2(clock * 0.25, -clock * 0.2)) * 0.6 + noise(g * 9.0 - clock * 0.3) * 0.4, edge = (1.0 - smoothstep(0.02, 0.32 + 0.1 * sin(clock * 1.1 + g.x * 0.4), deep)) + smoothstep(0.75, 1.5, high) * 0.7;
  float foam = smoothstep(0.52, 0.75, lace + edge * 0.45 - 0.12) * clamp(edge * 1.6, 0.0, 1.0);
  c = mix(c, vec3(0.82, 0.88, 0.88) * (0.55 + 0.45 * shade), foam);
  float seen = clamp(1.0 - exp(-deep * 1.5), 0.0, 1.0);
  if (dark.z > dark.x && where.x > dark.x && where.x < dark.z && where.z > dark.y && where.z < dark.w) {
    float lit = spot.w > 0.01 ? 1.0 - smoothstep(spot.w * 0.72, spot.w * 1.15, length(where.xz - spot.xz)) : 0.0;
    c = c * (0.035 + 0.6 * lit);
    seen = 1.0;
  }
  put = vec4(toned(aired(c, where)), max(max(seen, fresnel), foam));
}`,
};
const Sky = {
  vert: `${Common}
layout(location=0) in vec2 p; uniform vec3 ahead, aside, up; uniform vec2 wide; out vec3 way;
void main() { way = ahead + aside * p.x * wide.x + up * p.y * wide.y; gl_Position = vec4(p, 0.99999, 1.0); }`,
  frag: `${Common}${Air}
uniform float clock; in vec3 way; out vec4 put;
void main() {
  vec3 d = normalize(way), c = heaven(d);
  if (d.y > 0.02) {
    vec2 q = d.xz / (d.y + 0.12) * 1.5 + clock * 0.006;
    float f = noise(q) * 0.5 + noise(q * 2.1 + 3.0) * 0.27 + noise(q * 4.3 + 7.0) * 0.14 + noise(q * 8.7) * 0.09, lump = smoothstep(0.52, 0.78, f), under = noise(q * 2.1 + 3.25);
    c = mix(c, mix(vec3(0.74, 0.80, 0.86), vec3(1.25, 1.2, 1.12), clamp(under * 1.1, 0.0, 1.0)), lump * 0.75 * smoothstep(0.02, 0.2, d.y));
  }
  put = vec4(toned(c), 1.0);
}`,
};
const Shade = {
  vert: `${Common}
layout(location=0) in vec3 p; layout(location=2) in vec3 at; layout(location=3) in vec3 ax; layout(location=4) in vec3 ay; layout(location=5) in vec3 az; uniform mat4 view;
void main() { gl_Position = view * vec4(at + ax * p.x + ay * p.y + az * p.z, 1.0); }`,
  frag: `${Common}void main() {}`,
};
export const Shaders = { Shape, Ground, Sea, Sky, Shade };

const cross = (a, b) => [a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0]], dot = (a, b) => a[0] * b[0] + a[1] * b[1] + a[2] * b[2], unit = (a) => { const m = Math.hypot(...a) || 1; return a.map((v) => v / m); };

function solids() {
  const box = [[], []], faces = [[0, 1], [1, 1], [2, 1], [0, -1], [1, -1], [2, -1]];
  for (const [k, s] of faces) for (const [u, v] of [[-1, -1], [1, -1], [1, 1], [-1, -1], [1, 1], [-1, 1]]) {
    const p = [0, 0, 0], n = [0, 0, 0];
    p[k] = s / 2;
    p[(k + 1) % 3] = u / 2;
    p[(k + 2) % 3] = v / 2;
    n[k] = s;
    box[0].push(...p);
    box[1].push(...n);
  }
  const ball = [[], []], A = 18, B = 11, on = (i, j) => { const a = (i / A) * Math.PI * 2, b = (j / B) * Math.PI; return [Math.sin(b) * Math.cos(a), Math.cos(b), Math.sin(b) * Math.sin(a)]; };
  for (let i = 0; i < A; i++) for (let j = 0; j < B; j++) for (const [x, y] of [[0, 0], [1, 0], [1, 1], [0, 0], [1, 1], [0, 1]]) {
    const n = on(i + x, j + y);
    ball[0].push(...n.map((v) => v / 2));
    ball[1].push(...n);
  }
  const round = (top) => {
    const all = [[], []], C = 14, put = (p, n) => (all[0].push(...p), all[1].push(...n));
    for (let i = 0; i < C; i++) {
      const [a, b] = [i, i + 1].map((k) => [Math.cos((k / C) * Math.PI * 2), Math.sin((k / C) * Math.PI * 2)]), at = ([x, z], y) => [(x / 2) * (y > 0 ? top : 1), y / 2, (z / 2) * (y > 0 ? top : 1)], n = ([x, z]) => unit([x, top ? 0 : 0.5, z]);
      for (const [q, y] of [[a, -1], [b, -1], [b, 1], [a, -1], [b, 1], [a, 1]]) put(at(q, y), n(q));
      put([0, -0.5, 0], [0, -1, 0]);
      put(at(a, -1), [0, -1, 0]);
      put(at(b, -1), [0, -1, 0]);
      if (!top) continue;
      put([0, 0.5, 0], [0, 1, 0]);
      put(at(a, 1), [0, 1, 0]);
      put(at(b, 1), [0, 1, 0]);
    }
    return all;
  };
  return [box, ball, round(1), round(0)];
}

export class Drawn {
  constructor(canvas) {
    const gl = (this.gl = canvas.getContext('webgl2', { antialias: true, powerPreference: 'high-performance' }));
    if (!gl) throw new Error('This page needs WebGL 2, and this browser has none.');
    this.canvas = canvas;
    this.programs = Object.fromEntries(Object.entries(Shaders).map(([k, s]) => [k, this.program(s)]));
    this.sun = unit([-0.45, 0.72, -0.42]);
    this.kinds = solids().map(([p, n]) => {
      const vao = gl.createVertexArray(), each = gl.createBuffer();
      gl.bindVertexArray(vao);
      this.fills(0, 3, p);
      this.fills(1, 3, n);
      gl.bindBuffer(gl.ARRAY_BUFFER, each);
      gl.bufferData(gl.ARRAY_BUFFER, 900 * 64, gl.DYNAMIC_DRAW);
      for (let k = 0; k < 5; k++) {
        gl.enableVertexAttribArray(2 + k);
        gl.vertexAttribPointer(2 + k, k === 4 ? 4 : 3, gl.FLOAT, false, 64, k * 12);
        gl.vertexAttribDivisor(2 + k, 1);
      }
      return { vao, each, points: p.length / 3 };
    });
    this.sheet = gl.createVertexArray();
    gl.bindVertexArray(this.sheet);
    this.fills(0, 2, [-1, -1, 3, -1, -1, 3]);
    this.shades = gl.createTexture();
    gl.bindTexture(gl.TEXTURE_2D, this.shades);
    gl.texStorage2D(gl.TEXTURE_2D, 1, gl.DEPTH_COMPONENT24, 2048, 2048);
    for (const [k, v] of [[gl.TEXTURE_MIN_FILTER, gl.LINEAR], [gl.TEXTURE_MAG_FILTER, gl.LINEAR], [gl.TEXTURE_COMPARE_MODE, gl.COMPARE_REF_TO_TEXTURE], [gl.TEXTURE_WRAP_S, gl.CLAMP_TO_EDGE], [gl.TEXTURE_WRAP_T, gl.CLAMP_TO_EDGE]]) gl.texParameteri(gl.TEXTURE_2D, k, v);
    this.under = gl.createFramebuffer();
    gl.bindFramebuffer(gl.FRAMEBUFFER, this.under);
    gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.DEPTH_ATTACHMENT, gl.TEXTURE_2D, this.shades, 0);
    gl.bindFramebuffer(gl.FRAMEBUFFER, null);
    this.packed = new Float32Array(900 * 16);
  }

  program({ vert, frag }) {
    const gl = this.gl, p = gl.createProgram();
    for (const [kind, text] of [[gl.VERTEX_SHADER, vert], [gl.FRAGMENT_SHADER, frag]]) {
      const s = gl.createShader(kind);
      gl.shaderSource(s, text);
      gl.compileShader(s);
      gl.attachShader(p, s);
      if (!gl.getShaderParameter(s, gl.COMPILE_STATUS) && !gl.isContextLost()) throw new Error(gl.getShaderInfoLog(s));
    }
    gl.linkProgram(p);
    if (!gl.getProgramParameter(p, gl.LINK_STATUS) && !gl.isContextLost()) throw new Error(gl.getProgramInfoLog(p));
    const at = {};
    for (let i = 0; i < gl.getProgramParameter(p, gl.ACTIVE_UNIFORMS); i++) {
      const u = gl.getActiveUniform(p, i);
      at[u.name] = gl.getUniformLocation(p, u.name);
    }
    return { p, at };
  }

  fills(place, wide, numbers) {
    const gl = this.gl, b = gl.createBuffer();
    gl.bindBuffer(gl.ARRAY_BUFFER, b);
    gl.bufferData(gl.ARRAY_BUFFER, new Float32Array(numbers), gl.STATIC_DRAW);
    gl.enableVertexAttribArray(place);
    gl.vertexAttribPointer(place, wide, gl.FLOAT, false, 0, 0);
    return b;
  }

  lays(challenge) {
    const gl = this.gl, N = 190, M = 110, spread = (i, n, far) => { const t = (i / n) * 2 - 1; return Math.sign(t) * (Math.abs(t) * 34 + (far - 34) * Math.abs(t) ** 4); }, mesh = (n, far, each) => {
      const index = new Uint32Array(n * n * 6);
      for (let j = 0, k = 0; j < n; j++) for (let i = 0; i < n; i++) for (const v of [0, 1, n + 2, 0, n + 2, n + 1]) index[k++] = j * (n + 1) + i + v;
      for (let j = 0; j <= n; j++) for (let i = 0; i <= n; i++) each(spread(i, n, far), spread(j, n, far) + 6);
      return index;
    };
    const p = [], n = [], h = (x, z) => challenge.Ground(x, z);
    const land = mesh(N, 150, (x, z) => { const e = 0.12, y = h(x, z), u = unit([h(x - e, z) - h(x + e, z), 2 * e, h(x, z - e) - h(x, z + e)]); p.push(x, y, z); n.push(...u); });
    const w = [], wide = [];
    const water = mesh(M, 700, (x, z) => { w.push(x, 0, z, Math.abs(x) > 150 || Math.abs(z) > 150 ? -4 : h(x, z)); wide.push([x, z]); });
    for (const old of [this.land, this.water]) if (old) gl.deleteVertexArray(old.vao);
    const vao = (fill, index) => {
      const v = gl.createVertexArray(), e = gl.createBuffer();
      gl.bindVertexArray(v);
      const kept = fill();
      gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, e);
      gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, index, gl.STATIC_DRAW);
      return { vao: v, many: index.length, kept };
    };
    this.land = vao(() => (this.fills(0, 3, p), this.fills(1, 3, n)), land);
    this.water = vao(() => (this.fills(0, 4, w), this.fills(1, 1, new Float32Array(w.length / 4))), water);
    this.lifts = new Float32Array(w.length / 4);
    this.wide = wide;
  }

  uses(name, view, more = {}) {
    const gl = this.gl, { p, at } = this.programs[name];
    gl.useProgram(p);
    const put = (k, v) => {
      if (!(k in at)) return;
      if (typeof v === 'number') gl.uniform1f(at[k], v);
      else if (v.length === 2) gl.uniform2fv(at[k], v);
      else if (v.length === 3) gl.uniform3fv(at[k], v);
      else if (v.length === 4) gl.uniform4fv(at[k], v);
      else gl.uniformMatrix4fv(at[k], false, v);
    };
    for (const [k, v] of Object.entries({ view, ...this.shared, ...more })) put(k, v);
    if ('shades' in at) gl.uniform1i(at.shades, 0);
  }

  shapes(shown) {
    const gl = this.gl;
    this.kinds.forEach((k, i) => {
      const many = shown.many[i];
      if (!many) return;
      const from = shown.shapes[i];
      for (let j = 0; j < many * 16; j++) this.packed[j] = from[j];
      gl.bindBuffer(gl.ARRAY_BUFFER, k.each);
      gl.bufferSubData(gl.ARRAY_BUFFER, 0, this.packed, 0, many * 16);
      gl.bindVertexArray(k.vao);
      gl.drawArraysInstanced(gl.TRIANGLES, 0, k.points, many);
    });
  }

  shaded(challenge, shown, middle) {
    const gl = this.gl, f = this.sun.map((v) => -v), r = unit(cross([0, 1, 0], f)), u = cross(f, r), wide = 24, deep = 60;
    const m = new Float32Array([r[0] / wide, u[0] / wide, f[0] / deep, 0, r[1] / wide, u[1] / wide, f[1] / deep, 0, r[2] / wide, u[2] / wide, f[2] / deep, 0, -dot(r, middle) / wide, -dot(u, middle) / wide, -dot(f, middle) / deep, 1]);
    gl.bindFramebuffer(gl.FRAMEBUFFER, this.under);
    gl.viewport(0, 0, 2048, 2048);
    gl.clear(gl.DEPTH_BUFFER_BIT);
    gl.enable(gl.POLYGON_OFFSET_FILL);
    gl.polygonOffset(1.5, 3);
    this.shared = {};
    challenge.Shows(shown, -1);
    this.uses('Shade', m);
    this.shapes(shown);
    gl.disable(gl.POLYGON_OFFSET_FILL);
    gl.bindFramebuffer(gl.FRAMEBUFFER, null);
    return m;
  }

  frame(challenge, shown, views, darkTop) {
    const gl = this.gl, two = challenge.two, c = challenge.clock;
    gl.enable(gl.DEPTH_TEST);
    const at = views.length === 1 ? [views[0].eye[0] + views[0].ahead[0] * 9, 0, views[0].eye[2] + views[0].ahead[2] * 9] : [(two[0].at.x + two[1].at.x) / 2, 0, (two[0].at.z + two[1].at.z) / 2];
    const shadeOf = this.shaded(challenge, shown, at);
    for (let i = 0; i < this.lifts.length; i++) this.lifts[i] = Math.abs(this.wide[i][0]) < 80 && Math.abs(this.wide[i][1]) < 90 ? challenge.Swell(this.wide[i][0], this.wide[i][1]) : 0;
    gl.bindBuffer(gl.ARRAY_BUFFER, this.water.kept);
    gl.bufferSubData(gl.ARRAY_BUFFER, 0, this.lifts);
    gl.activeTexture(gl.TEXTURE0);
    gl.enable(gl.SCISSOR_TEST);
    const d = challenge.Darkness, s = challenge.Spot;
    for (const v of views) {
      const [x, y, w, h] = v.box, { eye, ahead, aside } = v, up = cross(ahead, aside), high = Math.tan((w / h > 1.2 ? 33 : 38) * Math.PI / 180), wide = high * w / h, near = 0.06, far = 900, A = (far + near) / (far - near), B = (-2 * far * near) / (far - near);
      const m = new Float32Array([aside[0] / wide, up[0] / high, ahead[0] * A, ahead[0], aside[1] / wide, up[1] / high, ahead[1] * A, ahead[1], aside[2] / wide, up[2] / high, ahead[2] * A, ahead[2], -dot(aside, eye) / wide, -dot(up, eye) / high, -dot(ahead, eye) * A + B, -dot(ahead, eye)]);
      gl.viewport(x, y, w, h);
      gl.scissor(x, y, w, h);
      gl.clear(gl.DEPTH_BUFFER_BIT | gl.COLOR_BUFFER_BIT);
      gl.bindTexture(gl.TEXTURE_2D, this.shades);
      this.shared = { eye, sun: this.sun, shadeOf, dark: [d.x, d.y, d.z, d.w], spot: [s.x, s.y, s.z, s.w], darkTop, clock: c, drift: challenge.Drift };
      challenge.Shows(shown, v.who);
      this.uses('Shape', m);
      this.shapes(shown);
      this.uses('Ground', m);
      gl.bindVertexArray(this.land.vao);
      gl.drawElements(gl.TRIANGLES, this.land.many, gl.UNSIGNED_INT, 0);
      this.uses('Sky', m, { ahead, aside, up, wide: [wide, high] });
      gl.depthFunc(gl.LEQUAL);
      gl.bindVertexArray(this.sheet);
      gl.drawArrays(gl.TRIANGLES, 0, 3);
      gl.enable(gl.BLEND);
      gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
      this.uses('Sea', m);
      gl.bindVertexArray(this.water.vao);
      gl.drawElements(gl.TRIANGLES, this.water.many, gl.UNSIGNED_INT, 0);
      gl.disable(gl.BLEND);
    }
    gl.disable(gl.SCISSOR_TEST);
  }
}
