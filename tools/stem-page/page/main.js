// A page to sail in under an island on a stem and climb it: the rock's pieces, the plants, falls and birds as the game makes them (tools/stem-page/make.mjs), and the game's own rock, StemIsle, turned into rules.js, for whatever a body or a raft bumps into.
import { $classes } from './rules.js';
import { programs } from './shaders.js';

const { StemIsle, Vector2, Vector3 } = $classes;
const el = (id) => document.getElementById(id), canvas = el('view'), hash = new URLSearchParams(location.hash.slice(1));
const phone = matchMedia('(pointer: coarse)').matches || hash.has('phone');
const gl = canvas.getContext('webgl2', { antialias: !phone, powerPreference: 'high-performance', preserveDrawingBuffer: hash.has('see') });
const V2 = (x, y) => new Vector2().$new(x, y), V3 = (x, y, z) => new Vector3().$new_Single_Single_Single(x, y, z);
const clamp = (v, a, b) => Math.min(b, Math.max(a, v)), mix = (a, b, t) => a + (b - a) * t;
const Tall = 1.65, Round = 0.32, Walks = 2.3, Sails = 6, Drop = 1.25;

async function fetched(name, parts) {
  const all = await Promise.all(Array.from({ length: parts }, (_, k) => fetch(`${name}-${k}.json`).then((r) => r.json())));
  const text = atob(all.join('')), bytes = new Uint8Array(text.length);
  for (let k = 0; k < bytes.length; k++) bytes[k] = text.charCodeAt(k);
  return new Response(new Blob([bytes]).stream().pipeThrough(new DecompressionStream('gzip'))).arrayBuffer();
}

function program([vert, frag]) {
  const made = gl.createProgram();
  for (const [type, text] of [[gl.VERTEX_SHADER, vert], [gl.FRAGMENT_SHADER, frag]]) {
    const s = gl.createShader(type);
    gl.shaderSource(s, text);
    gl.compileShader(s);
    gl.attachShader(made, s);
    made[type] = s;
  }
  gl.linkProgram(made);
  return made;
}

function linked(made) {
  if (!gl.getProgramParameter(made, gl.LINK_STATUS)) throw new Error(gl.getProgramInfoLog(made) || gl.getShaderInfoLog(made[gl.VERTEX_SHADER]) || gl.getShaderInfoLog(made[gl.FRAGMENT_SHADER]));
  const at = {};
  for (let k = gl.getProgramParameter(made, gl.ACTIVE_UNIFORMS) - 1; k >= 0; k--) {
    const u = gl.getActiveUniform(made, k);
    at[u.name] = gl.getUniformLocation(made, u.name);
  }
  return { made, at };
}

const buffer = (type, data, how = gl.STATIC_DRAW) => {
  const b = gl.createBuffer();
  gl.bindBuffer(type, b);
  gl.bufferData(type, data, how);
  return b;
};
const attribute = (k, size, type, norm, stride, at, each = 0) => {
  gl.enableVertexAttribArray(k);
  gl.vertexAttribPointer(k, size, type, norm, stride, at);
  gl.vertexAttribDivisor(k, each);
};
function mesh(lay) {
  const vao = gl.createVertexArray();
  gl.bindVertexArray(vao);
  lay();
  gl.bindVertexArray(null);
  return vao;
}

const M = {
  times(a, b) { const o = new Float32Array(16); for (let c = 0; c < 4; c++) for (let r = 0; r < 4; r++) o[c * 4 + r] = a[r] * b[c * 4] + a[r + 4] * b[c * 4 + 1] + a[r + 8] * b[c * 4 + 2] + a[r + 12] * b[c * 4 + 3]; return o; },
  view(eye, yaw, pitch) {
    const cp = Math.cos(pitch), f = [Math.sin(yaw) * cp, Math.sin(pitch), Math.cos(yaw) * cp], r = [Math.cos(yaw), 0, -Math.sin(yaw)], u = [r[2] * f[1] - r[1] * f[2], r[0] * f[2] - r[2] * f[0], r[1] * f[0] - r[0] * f[1]];
    const d = (a) => -(a[0] * eye[0] + a[1] * eye[1] + a[2] * eye[2]);
    return { f, r, u, m: new Float32Array([r[0], u[0], -f[0], 0, r[1], u[1], -f[1], 0, r[2], u[2], -f[2], 0, d(r), d(u), -d(f), 1]) };
  },
  lens(fov, wide, near, far) { const t = 1 / Math.tan(fov / 2); return new Float32Array([t / wide, 0, 0, 0, 0, t, 0, 0, 0, 0, (far + near) / (near - far), -1, 0, 0, 2 * far * near / (near - far), 0]); },
  turned(m) {
    const inv = new Float32Array(16), a = m, s = [], c = [];
    s[0] = a[0] * a[5] - a[4] * a[1]; s[1] = a[0] * a[6] - a[4] * a[2]; s[2] = a[0] * a[7] - a[4] * a[3]; s[3] = a[1] * a[6] - a[5] * a[2]; s[4] = a[1] * a[7] - a[5] * a[3]; s[5] = a[2] * a[7] - a[6] * a[3];
    c[5] = a[10] * a[15] - a[14] * a[11]; c[4] = a[9] * a[15] - a[13] * a[11]; c[3] = a[9] * a[14] - a[13] * a[10]; c[2] = a[8] * a[15] - a[12] * a[11]; c[1] = a[8] * a[14] - a[12] * a[10]; c[0] = a[8] * a[13] - a[12] * a[9];
    const d = 1 / (s[0] * c[5] - s[1] * c[4] + s[2] * c[3] + s[3] * c[2] - s[4] * c[1] + s[5] * c[0]);
    inv[0] = (a[5] * c[5] - a[6] * c[4] + a[7] * c[3]) * d; inv[1] = (-a[1] * c[5] + a[2] * c[4] - a[3] * c[3]) * d; inv[2] = (a[13] * s[5] - a[14] * s[4] + a[15] * s[3]) * d; inv[3] = (-a[9] * s[5] + a[10] * s[4] - a[11] * s[3]) * d;
    inv[4] = (-a[4] * c[5] + a[6] * c[2] - a[7] * c[1]) * d; inv[5] = (a[0] * c[5] - a[2] * c[2] + a[3] * c[1]) * d; inv[6] = (-a[12] * s[5] + a[14] * s[2] - a[15] * s[1]) * d; inv[7] = (a[8] * s[5] - a[10] * s[2] + a[11] * s[1]) * d;
    inv[8] = (a[4] * c[4] - a[5] * c[2] + a[7] * c[0]) * d; inv[9] = (-a[0] * c[4] + a[1] * c[2] - a[3] * c[0]) * d; inv[10] = (a[12] * s[4] - a[13] * s[2] + a[15] * s[0]) * d; inv[11] = (-a[8] * s[4] + a[9] * s[2] - a[11] * s[0]) * d;
    inv[12] = (-a[4] * c[3] + a[5] * c[1] - a[6] * c[0]) * d; inv[13] = (a[0] * c[3] - a[1] * c[1] + a[2] * c[0]) * d; inv[14] = (-a[12] * s[3] + a[13] * s[1] - a[14] * s[0]) * d; inv[15] = (a[8] * s[3] - a[9] * s[1] + a[10] * s[0]) * d;
    return inv;
  },
};

function boxes(list) {
  const at = [], tris = [];
  for (const [x, y, z, sx, sy, sz, c] of list)
    for (let f = 0; f < 6; f++) {
      const axis = f >> 1, sign = f & 1 ? -1 : 1, first = at.length / 5, n = [0, 0, 0];
      n[axis] = sign;
      for (const [a, b] of [[-1, -1], [1, -1], [1, 1], [-1, 1]]) {
        const p = [0, 0, 0];
        p[axis] = sign;
        p[(axis + 1) % 3] = a;
        p[(axis + 2) % 3] = b;
        at.push([x + p[0] * sx / 2, y + p[1] * sy / 2, z + p[2] * sz / 2], n, c, 0, 0);
      }
      tris.push(first, first + 1, first + 2, first, first + 2, first + 3);
    }
  const count = at.length / 5, bytes = new ArrayBuffer(count * 20), v = new DataView(bytes);
  for (let k = 0; k < count; k++) {
    const p = at[k * 5], n = at[k * 5 + 1], c = at[k * 5 + 2];
    for (let i = 0; i < 3; i++) { v.setFloat32(k * 20 + i * 4, p[i], true); v.setInt8(k * 20 + 12 + i, n[i] * 127); v.setUint8(k * 20 + 16 + i, Math.sqrt(c[i]) * 255); }
  }
  return { vao: mesh(() => { buffer(gl.ARRAY_BUFFER, bytes); looseLaid(); buffer(gl.ELEMENT_ARRAY_BUFFER, new Uint32Array(tris)); }), count: tris.length };
}
function looseLaid() {
  attribute(0, 3, gl.FLOAT, false, 20, 0);
  attribute(1, 4, gl.BYTE, true, 20, 12);
  attribute(2, 4, gl.UNSIGNED_BYTE, true, 20, 16);
}

const sent = await fetch('sent.json').then((r) => r.json());
const told = await fetch('isle.json').then((r) => r.json());
const isle = new StemIsle().$new(told.seed);
const compiled = Object.fromEntries(Object.entries(programs).map(([name, text]) => [name, program(text)]));
const First = ['first', 'falls', 'bed'], data = {};
const bring = async (names) => { for (const [name, bytes] of await Promise.all(names.map(async (n) => [n, await fetched(n, sent[n])]))) data[name] = bytes; };
await bring(First);
const use = Object.fromEntries(Object.entries(compiled).map(([name, made]) => [name, linked(made)]));

const chunks = told.chunks.map(([level, x, y, z, at, corners, tris, lx, ly, lz, size, finer]) => ({ from: level === 0 ? 'first' : 'finer', at: level === 0 ? at : at - told.finer, corners,
  level, key: `${level},${x},${y},${z}`, over: `${level - 1},${x >> 1},${y >> 1},${z >> 1}`, box: [lx, ly, lz, size], mid: [lx + size / 2, ly + size / 2, lz + size / 2], round: size * 0.6, tris, finer,
  vao: null,
}));
const laid = (c) => {
  c.vao = mesh(() => {
    buffer(gl.ARRAY_BUFFER, new Uint8Array(data[c.from], c.at, c.corners * 16));
    attribute(0, 3, gl.UNSIGNED_SHORT, true, 16, 0);
    attribute(1, 3, gl.BYTE, true, 16, 8);
    attribute(2, 4, gl.UNSIGNED_BYTE, true, 16, 12);
    buffer(gl.ELEMENT_ARRAY_BUFFER, new Uint16Array(data[c.from], c.at + c.corners * 16, c.tris));
  });
};
const byKey = new Map(chunks.map((c) => [c.key, c]));
for (const c of chunks) c.under = [];
for (const c of chunks) byKey.get(c.over)?.under.push(c);
const roots = chunks.filter((c) => c.level === 0);
roots.forEach(laid);

let plants = new Float32Array(0), many = 0, shades = [], loose = null, birds = null;
const shapeOf = new Map();
function grown() {
  plants = new Float32Array(data.plants);
  many = plants.length / 8;
for (const [kind, lod, at, corners, tris] of told.shapes) {
  const each = gl.createBuffer();
  shapeOf.set(`${kind},${lod}`, {
    tris, each, count: 0,
    vao: mesh(() => {
      buffer(gl.ARRAY_BUFFER, new Uint8Array(data.shapes, at, corners * 20));
      looseLaid();
      buffer(gl.ELEMENT_ARRAY_BUFFER, new Uint32Array(data.shapes.slice(at + corners * 20, at + corners * 20 + tris * 4)));
      gl.bindBuffer(gl.ARRAY_BUFFER, each);
      attribute(3, 4, gl.FLOAT, false, 28, 0, 1);
      attribute(4, 3, gl.FLOAT, false, 28, 16, 1);
    }),
  });
}
shades = told.shapes.filter(([, lod]) => lod === 2).map(([kind, , at, corners, tris]) => {
  const feet = [];
  for (let k = 0; k < many; k++) if (plants[k * 8 + 7] === kind && plants[k * 8 + 3] > 1.6) feet.push(plants[k * 8], plants[k * 8 + 1], plants[k * 8 + 2], plants[k * 8 + 3]);
  return [kind, mesh(() => {
    buffer(gl.ARRAY_BUFFER, new Uint8Array(data.shapes, at, corners * 20));
    attribute(0, 3, gl.FLOAT, false, 20, 0);
    buffer(gl.ELEMENT_ARRAY_BUFFER, new Uint32Array(data.shapes.slice(at + corners * 20, at + corners * 20 + tris * 4)));
    buffer(gl.ARRAY_BUFFER, new Float32Array(feet));
    attribute(3, 4, gl.FLOAT, false, 16, 0, 1);
  }), tris, feet.length / 4];
}).filter(([, , , count]) => count);
}
const loosed = () => (loose = { count: told.loose[1], vao: mesh(() => { buffer(gl.ARRAY_BUFFER, new Uint8Array(data.loose, 0, told.loose[0] * 20)); looseLaid(); buffer(gl.ELEMENT_ARRAY_BUFFER, new Uint32Array(data.loose, told.loose[0] * 20, told.loose[1])); }) });
const falls = { count: told.falls[1], vao: mesh(() => { buffer(gl.ARRAY_BUFFER, new Uint8Array(data.falls, 0, told.falls[0] * 56)); [3, 3, 4, 4].reduce((at, n, k) => (attribute(k, n, gl.FLOAT, false, 56, at), at + n * 4), 0); buffer(gl.ELEMENT_ARRAY_BUFFER, new Uint32Array(data.falls, told.falls[0] * 56, told.falls[1])); }) };
const flown = () => (birds = { count: told.birds[1], vao: mesh(() => { buffer(gl.ARRAY_BUFFER, new Uint8Array(data.birds, 0, told.birds[0] * 48)); [3, 3, 2, 4].reduce((at, n, k) => (attribute(k, n, gl.FLOAT, false, 48, at), at + n * 4), 0); buffer(gl.ELEMENT_ARRAY_BUFFER, new Uint32Array(data.birds, told.birds[0] * 48, told.birds[1])); }) });

const Rings = phone ? 90 : 150, Spokes = phone ? 96 : 180;
const seaAt = new Float32Array((Rings + 1) * Spokes * 2), seaTris = [];
for (let r = 0; r <= Rings; r++)
  for (let s = 0; s < Spokes; s++) {
    const far = r === 0 ? 0 : 0.6 * r + 9000 * (r / Rings) ** 6, a = 6.28318 * (s + 0.5 * (r & 1)) / Spokes, k = r * Spokes + s, n = r * Spokes + (s + 1) % Spokes;
    seaAt[k * 2] = Math.cos(a) * far;
    seaAt[k * 2 + 1] = Math.sin(a) * far;
    if (r < Rings) seaTris.push(k, k + Spokes, n, n, k + Spokes, n + Spokes);
  }
const sea = { count: seaTris.length, vao: mesh(() => { buffer(gl.ARRAY_BUFFER, seaAt); attribute(0, 2, gl.FLOAT, false, 8, 0); buffer(gl.ELEMENT_ARRAY_BUFFER, new Uint32Array(seaTris)); }) };
const whole = mesh(() => { buffer(gl.ARRAY_BUFFER, new Float32Array([-1, -1, 3, -1, -1, 3])); attribute(0, 2, gl.FLOAT, false, 8, 0); });
const Drops = phone ? 1500 : 4200, dropAt = Float32Array.from({ length: Drops * 4 }, Math.random);
const drops = mesh(() => { buffer(gl.ARRAY_BUFFER, new Float32Array([-1, 0, 1, 0, 1, 1, -1, 0, 1, 1, -1, 1])); attribute(0, 2, gl.FLOAT, false, 8, 0); buffer(gl.ARRAY_BUFFER, dropAt); attribute(1, 4, gl.FLOAT, false, 16, 0, 1); });

const wood = [0.13, 0.085, 0.045], cloth = [0.75, 0.66, 0.46], red = [0.5, 0.07, 0.035], skin = [0.28, 0.14, 0.075], raftShape = [];
for (let k = 0; k < 9; k++) raftShape.push([(k - 4) * 0.51, 0.22, 0.25 * (k % 3), 0.46, 0.46, 8.6, wood.map((c) => c * (0.8 + 0.05 * (k * 5 % 9)))]);
for (let k = 0; k < 4; k++) raftShape.push([0, 0.52, -3.3 + 2.2 * k, 4.6, 0.14, 0.2, wood.map((c) => c * 0.8)]);
raftShape.push([0, 4.6, -0.6, 0.17, 8.3, 0.17, wood], [0.2, 7.9, -0.45, 5.2, 0.12, 0.12, wood]);
const friend = [[-0.1, 0.95, 0, 0.15, 0.84, 0.17, red.map((c) => c * 0.5)], [0.1, 0.95, 0.05, 0.15, 0.84, 0.17, red.map((c) => c * 0.5)], [0, 1.65, 0, 0.42, 0.6, 0.25, red], [-0.27, 1.6, 0.05, 0.11, 0.6, 0.13, red], [0.27, 1.6, 0.05, 0.11, 0.6, 0.13, red], [0, 2.1, 0, 0.19, 0.24, 0.21, skin]].map(([x, y, z, ...rest]) => [x - 1.45, y, z + 3.5, ...rest]);
const raftDrawn = boxes([...raftShape, ...friend]), sailDrawn = boxes([[0.2, 5.4, -0.38, 4.9, 4.8, 0.04, cloth]]), furled = boxes([[0.2, 7.66, -0.42, 4.9, 0.36, 0.36, cloth]]);

const bedPicture = gl.createTexture();
gl.bindTexture(gl.TEXTURE_2D, bedPicture);
gl.pixelStorei(gl.UNPACK_ALIGNMENT, 1);
gl.texImage2D(gl.TEXTURE_2D, 0, gl.RG8, 512, 512, 0, gl.RG, gl.UNSIGNED_BYTE, new Uint8Array(data.bed));
for (const [k, v] of [[gl.TEXTURE_MIN_FILTER, gl.LINEAR], [gl.TEXTURE_MAG_FILTER, gl.LINEAR], [gl.TEXTURE_WRAP_S, gl.CLAMP_TO_EDGE], [gl.TEXTURE_WRAP_T, gl.CLAMP_TO_EDGE]]) gl.texParameteri(gl.TEXTURE_2D, k, v);
const ShadeWide = phone ? 1536 : 3072, shade = gl.createTexture(), shadeInto = gl.createFramebuffer();
gl.bindTexture(gl.TEXTURE_2D, shade);
gl.texStorage2D(gl.TEXTURE_2D, 1, gl.DEPTH_COMPONENT24, ShadeWide, ShadeWide);
for (const [k, v] of [[gl.TEXTURE_MIN_FILTER, gl.LINEAR], [gl.TEXTURE_MAG_FILTER, gl.LINEAR], [gl.TEXTURE_WRAP_S, gl.CLAMP_TO_EDGE], [gl.TEXTURE_WRAP_T, gl.CLAMP_TO_EDGE], [gl.TEXTURE_COMPARE_MODE, gl.COMPARE_REF_TO_TEXTURE], [gl.TEXTURE_COMPARE_FUNC, gl.LEQUAL]]) gl.texParameteri(gl.TEXTURE_2D, k, v);
gl.bindFramebuffer(gl.FRAMEBUFFER, shadeInto);
gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.DEPTH_ATTACHMENT, gl.TEXTURE_2D, shade, 0);
gl.drawBuffers([gl.NONE]);
gl.readBuffer(gl.NONE);
gl.bindFramebuffer(gl.FRAMEBUFFER, null);

const free = hash.has('debug') || hash.has('see');
const world = { hour: Number(hash.get('hour') ?? (free ? 10 : 18.02)), rain: 0, rains: hash.has('rain') || !free, cloud: 0, sheltered: 0, whole: false, wet: 0, time: Number(hash.get('time') ?? 100), sun: [0, 1, 0], shadedFor: -9 };
const crack = isle.crackWay, aside = V2(-crack.y, crack.x);
const raft = { x: 0, z: 0, yaw: 0, fast: 0, sail: 1 };
const me = { x: 0, y: 0, z: 0, yaw: 0, pitch: 0, fall: 0, aboard: true, grounded: true, swims: false, seen: 0 };
const keys = new Set(), stick = { x: 0, y: 0 };

function light() {
  const share = clamp((world.hour - 6) / 12.6, 0, 1), up = Math.sin(Math.PI * share) * 1.08 - 0.015, az = mix(1.45, 4.85, share), flat = Math.cos(Math.max(up, 0));
  const sun = [Math.sin(az) * flat, Math.sin(up), Math.cos(az) * flat], low = Math.exp(-Math.max(sun[1], 0) * 3.4), dull = 1 - 0.95 * world.cloud, day = clamp(sun[1] * 6 + 0.25, 0, 1);
  world.sun = sun;
  world.sunColour = [3.1, mix(2.85, 1.3, low), mix(2.55, 0.36, low)].map((c) => c * dull * day * mix(1, 0.42, low));
  world.skyUp = [mix(0.52, 0.42, low), mix(0.72, 0.46, low), mix(1.02, 0.62, low)].map((c, k) => mix(c, [0.36, 0.4, 0.46][k], world.cloud) * mix(0.5, 1, day));
  world.skyLow = world.skyUp.map((c, k) => c * [0.42, 0.46, 0.46][k]);
  world.fog = [mix(0.62, 0.95, low), mix(0.75, 0.68, low), mix(0.88, 0.5, low)].map((c, k) => mix(c, [0.34, 0.38, 0.42][k], world.cloud) * mix(0.45, 1, day));
}

function shadeInto_() {
  const s = world.sun[1] < 0.03 ? [world.sun[0], 0.03, world.sun[2]] : world.sun, len = Math.hypot(...s), f = s.map((c) => -c / len), flat = Math.hypot(f[0], f[2]) || 1, r = [f[2] / flat, 0, -f[0] / flat], u = [r[1] * f[2] - r[2] * f[1], r[2] * f[0] - r[0] * f[2], r[0] * f[1] - r[1] * f[0]].map((c) => -c), h = told.reach + 30, mid = [0, 90, 0], d = (a) => -(a[0] * mid[0] + a[1] * mid[1] + a[2] * mid[2]), far = 900;
  const up = u[1] < 0 ? u.map((c) => -c) : u, tall = Math.min(h, h * Math.abs(f[1]) + 170);
  return new Float32Array([r[0] / h, up[0] / tall, f[0] / far, 0, r[1] / h, up[1] / tall, f[1] / far, 0, r[2] / h, up[2] / tall, f[2] / far, 0, d(r) / h, d(up) / tall, d(f) / far, 1]);
}

function shaded() {
  if (Math.abs(world.shadedFor - world.hour) < 0.02) return;
  world.shadedFor = world.hour;
  world.into = shadeInto_();
  gl.bindFramebuffer(gl.FRAMEBUFFER, shadeInto);
  gl.viewport(0, 0, ShadeWide, ShadeWide);
  gl.clear(gl.DEPTH_BUFFER_BIT);
  gl.enable(gl.DEPTH_TEST);
  gl.enable(gl.POLYGON_OFFSET_FILL);
  gl.polygonOffset(2, 4);
  const p = use.cast;
  gl.useProgram(p.made);
  gl.uniformMatrix4fv(p.at.uShadowInto, false, world.into);
  gl.uniform1f(p.at.uTree, 0);
  for (const c of phone || !world.whole ? roots : chunks.filter((c) => c.level === 1)) {
    gl.uniform4fv(p.at.uBox, c.box);
    gl.bindVertexArray(c.vao);
    gl.drawElements(gl.TRIANGLES, c.tris, gl.UNSIGNED_SHORT, 0);
  }
  gl.uniform4f(p.at.uBox, 0, 0, 0, 1);
  if (loose) { gl.bindVertexArray(loose.vao); gl.drawElements(gl.TRIANGLES, loose.count, gl.UNSIGNED_INT, 0); }
  gl.uniform1f(p.at.uTree, 1);
  for (const [kind, vao, tris, count] of shades) { gl.bindVertexArray(vao); gl.drawElementsInstanced(gl.TRIANGLES, tris, gl.UNSIGNED_INT, 0, count); }
  gl.disable(gl.POLYGON_OFFSET_FILL);
  gl.bindFramebuffer(gl.FRAMEBUFFER, null);
}

let plantedAt = null;
function planted(eye) {
  if (plantedAt && Math.hypot(plantedAt[0] - eye[0], plantedAt[1] - eye[1], plantedAt[2] - eye[2]) < 5) return;
  plantedAt = [...eye];
  const into = new Map(), near = phone ? 14 : 42, mid = phone ? 45 : 150;
  for (let k = 0; k < many; k++) {
    const o = k * 8, x = plants[o] - eye[0], y = plants[o + 1] - eye[1], z = plants[o + 2] - eye[2], high = plants[o + 3], away = Math.sqrt(x * x + y * y + z * z);
    if (high < 1.6 && away > (phone ? 22 : 48)) continue;
    const key = `${plants[o + 7]},${away < near ? (high < 1.6 && away > 12 ? 1 : 0) : away < mid ? 1 : 2}`;
    let list = into.get(key);
    if (!list) into.set(key, list = []);
    list.push(plants[o], plants[o + 1], plants[o + 2], high, plants[o + 4], plants[o + 5], plants[o + 6]);
  }
  for (const [key, shape] of shapeOf) {
    const list = into.get(key);
    shape.count = list ? list.length / 7 : 0;
    if (!list) continue;
    gl.bindBuffer(gl.ARRAY_BUFFER, shape.each);
    gl.bufferData(gl.ARRAY_BUFFER, new Float32Array(list), gl.DYNAMIC_DRAW);
  }
}

const rockAt = (x, y, z) => isle.Rock_Vector3(V3(x, y, z)), landAt = (x, z) => isle.Land(V2(x, z));
const floorAt = (x, z, from) => Math.max(isle.FloorAt(V2(x, z), from, from - 4), landAt(x, z));

function sails(dt, go, turn) {
  const hurry = keys.has('shift') ? 2.6 : 1;
  const blown = free || !begun || me.x === 0 || world.sheltered ? 0 : 1.6;
  raft.fast += ((go > 0 ? go : go * 0.4) * Sails * hurry + (go < 0 ? 0 : blown) - raft.fast) * (1 - Math.exp(-dt * (go ? 0.55 : 0.3)));
  raft.yaw += turn * dt * 0.55 * clamp(0.35 + Math.abs(raft.fast) / 4, 0, 1);
  const s = Math.sin(raft.yaw), c = Math.cos(raft.yaw), nx = raft.x + s * raft.fast * dt, nz = raft.z + c * raft.fast * dt;
  let px = 0, pz = 0, hit = false;
  for (const [a, b] of [[-2.2, 4.3], [2.2, 4.3], [-2.2, 0], [2.2, 0], [-2.2, -4.2], [2.2, -4.2]]) {
    const x = nx + a * c + b * s, z = nz + b * c - a * s;
    if (Math.max(rockAt(x, 0.5, z), landAt(x, z) + 0.35) <= 0) continue;
    hit = true;
    const e = 0.6, gx = rockAt(x + e, 0.5, z) - rockAt(x - e, 0.5, z) + landAt(x + e, z) - landAt(x - e, z), gz = rockAt(x, 0.5, z + e) - rockAt(x, 0.5, z - e) + landAt(x, z + e) - landAt(x, z - e), m = Math.hypot(gx, gz) || 1;
    px -= gx / m;
    pz -= gz / m;
  }
  if (!hit) [raft.x, raft.z] = [nx, nz];
  else {
    raft.fast *= Math.exp(-dt * 5);
    const m = Math.hypot(px, pz) || 1;
    raft.x += px / m * dt * 0.9;
    raft.z += pz / m * dt * 0.9;
  }
  if (hash.get('see') === null && Math.hypot(raft.x, raft.z) > 1500) raft.yaw += dt * 0.4;
}

function walks(dt, go, side) {
  const s = Math.sin(me.yaw), c = Math.cos(me.yaw), fast = (me.swims ? 1.1 : Walks) * (keys.has('shift') ? 2 : 1), m = Math.max(1, Math.hypot(go, side));
  let vx = (s * go + c * side) / m * fast, vz = (c * go - s * side) / m * fast;
  for (let part = 0, parts = Math.max(1, Math.ceil(dt / 0.034)); part < parts; part++) {
    const t = dt / parts;
    if (vx || vz) {
      for (const [x, z] of [[me.x + vx * t, me.z + vz * t], [me.x + vx * t, me.z], [me.x, me.z + vz * t]]) {
        let tx = x, tz = z;
        for (let k = 0; k < 3; k++) {
          let out = 0, gx = 0, gz = 0;
          for (const h of [0.75, 1.5]) {
            const v = rockAt(tx, me.y + h, tz) + Round;
            if (v <= out) continue;
            const e = 0.25;
            out = v;
            gx = rockAt(tx + e, me.y + h, tz) - rockAt(tx - e, me.y + h, tz);
            gz = rockAt(tx, me.y + h, tz + e) - rockAt(tx, me.y + h, tz - e);
          }
          if (out <= 0) break;
          const g = Math.hypot(gx, gz) || 1;
          tx -= gx / g * Math.min(out, 0.12);
          tz -= gz / g * Math.min(out, 0.12);
        }
        if (rockAt(tx, me.y + 0.9, tz) > -0.05) continue;
        const floor = floorAt(tx, tz, me.y + 0.7);
        if (floor - me.y > 0.62 || me.grounded && !me.swims && me.y - floor > Drop && me.y > 0.5 && !keys.has(' ')) continue;
        [me.x, me.z] = [tx, tz];
        break;
      }
    }
    const floor = floorAt(me.x, me.z, me.y + 0.7);
    me.swims = floor < -1.15 && me.y < -1.05;
    if (me.swims) {
      me.y += (-1.2 - me.y) * (1 - Math.exp(-4 * t));
      me.fall = 0;
      me.grounded = true;
    } else if (me.y <= floor + 0.03 && me.fall <= 0) {
      me.y += clamp(floor - me.y, 0, 3.2 * t) || floor - me.y;
      me.fall = 0;
      me.grounded = true;
    } else {
      me.fall -= 9.8 * t;
      me.y = Math.max(floor, me.y + me.fall * t);
      me.grounded = me.y <= floor + 0.35 && me.fall <= 0;
      if (me.grounded && me.fall > -3) me.y = floor;
    }
  }
}

function stepped() {
  if (me.aboard) {
    let best = null, least = 1e9;
    for (let far = 2.6; far < 11.5; far += 0.6)
      for (let k = 0; k < 24; k++) {
        const x = raft.x + Math.sin(k * 0.2618) * far, z = raft.z + Math.cos(k * 0.2618) * far, y = floorAt(x, z, 2.4);
        if (y < 0.1 || y > 2.2 || rockAt(x, y + 0.9, z) > -0.3 || far >= least) continue;
        least = far;
        best = [x, y, z];
      }
    if (!best) return;
    [me.x, me.y, me.z] = best;
    [me.aboard, me.fall] = [false, 0];
    raft.fast = 0;
  } else if (Math.hypot(me.x - raft.x, me.z - raft.z) < 11.5 && me.y < 3) me.aboard = true;
}

function put(where) {
  const way = isle.way, on = (k, up = 0) => { const p = way[Math.round(k)]; me.x = p.x; me.z = p.z; me.y = floorAt(p.x, p.z, p.y + 1 + up); }, look = (x, y, z) => { me.yaw = Math.atan2(x - me.x, z - me.z); me.pitch = Math.atan2(y - me.y - Tall, Math.hypot(x - me.x, z - me.z)); };
  const moor = (off, by = 0) => { raft.x = crack.x * off + aside.x * by; raft.z = crack.y * off + aside.y * by; raft.yaw = Math.atan2(-crack.x, -crack.y); raft.fast = 0; };
  [me.fall, me.swims] = [0, false];
  me.aboard = where === 'sea' || where === 'brim' || where === 'squall';
  if (where === 'squall') { let off = isle.reach + 20; while (isle.Inside(V2(crack.x * off, crack.y * off)) < 0) off -= 4; moor(off + 120, 14); }
  else if (where === 'sea') moor(isle.reach + 230, 40);
  else moor(where === 'brim' ? isle.stem + 105 : Math.hypot(isle.Moored.x, isle.Moored.z));
  if (me.aboard) { me.yaw = raft.yaw; me.pitch = where === 'brim' ? 0.2 : where === 'sea' ? 0.06 : 0.08; }
  else if (where === 'foot') { on(2); look(-me.x * 0.2, 60, -me.z * 0.2); }
  else if (where === 'half') { on(3 + (way.length - 3) * 0.47); look(-me.x * 1.4, me.y + 17, -me.z * 1.4); }
  else if (where === 'wood') { const p = isle.trail[2], q = isle.trail[5]; [me.x, me.z] = [p.x, p.y]; me.y = floorAt(p.x, p.y, isle.mouth + 6); look(q.x, me.y + 3, q.y); }
  else { const p = isle.Spot; [me.x, me.y, me.z] = [p.x, p.y, p.z]; look(isle.Moored.x * 0.55 + p.x * 0.45, p.y - 60, isle.Moored.z * 0.55 + p.z * 0.45); me.pitch = Math.max(me.pitch, -1.25); }
  plantedAt = null;
}

let ears = null;
function begunToHear() {
  const c = new (window.AudioContext ?? window.webkitAudioContext)(), noise = c.createBuffer(1, c.sampleRate * 4, c.sampleRate), d = noise.getChannelData(0);
  for (let k = 0, last = 0; k < d.length; k++) d[k] = last = last * 0.3 + (Math.random() * 2 - 1) * 0.7;
  const voice = (type, hz, q) => { const s = c.createBufferSource(), f = c.createBiquadFilter(), g = c.createGain(); s.buffer = noise; s.loop = true; f.type = type; f.frequency.value = hz; f.Q.value = q; g.gain.value = 0; s.connect(f).connect(g).connect(c.destination); s.start(0, Math.random() * 3); return { f, g }; };
  ears = { c, sea: voice('lowpass', 420, 0.4), rain: voice('highpass', 1500, 0.3), around: voice('bandpass', 620, 0.5), fall: voice('bandpass', 1300, 0.6) };
}
function hears() {
  if (!ears) return;
  const t = ears.c.currentTime, roof = roofed(me.x, me.y, me.z), to = (v, g, hz) => { v.g.gain.setTargetAtTime(g, t, 0.5); if (hz) v.f.frequency.setTargetAtTime(hz, t, 0.5); }, high = clamp(1 - me.y / 160, 0.1, 1), in_ = Math.hypot(me.x, me.z) < 14 && me.y < isle.mouth ? 1 : 0;
  to(ears.sea, (0.10 + 0.05 * Math.sin(world.time * 0.7) * Math.sin(world.time * 0.31)) * high * (in_ ? 0.45 : 1));
  to(ears.rain, roof ? 0 : 0.10 * world.rain);
  to(ears.around, roof ? 0.13 * world.rain * (in_ ? 0.4 : 1) : 0.03 * world.rain);
  to(ears.fall, in_ ? 0.05 : 0.012 * high);
}
const roofed = (x, y, z) => { const i = Math.round((x / (2 * told.half) + 0.5) * 512 - 0.5), j = Math.round((z / (2 * told.half) + 0.5) * 512 - 0.5), over = i >= 0 && j >= 0 && i < 512 && j < 512 ? bedBytes[2 * (j * 512 + i) + 1] : 255; return over < 200 && over > y + 1; };
const bedBytes = new Uint8Array(data.bed);

function given(p, view) {
  gl.useProgram(p.made);
  const a = p.at, three = (name, v) => a[name] && gl.uniform3fv(a[name], v), one = (name, v) => a[name] && gl.uniform1f(a[name], v);
  gl.uniformMatrix4fv(a.uView, false, view.whole);
  three('uEye', view.eye); three('uSun', world.sun); three('uSunColour', world.sunColour); three('uSkyUp', world.skyUp); three('uSkyLow', world.skyLow); three('uFog', world.fog);
  one('uTime', world.time); one('uHalf', told.half); one('uRain', world.rain); one('uWet', world.wet); one('uCloud', world.cloud);
  if (a.uShadowInto) gl.uniformMatrix4fv(a.uShadowInto, false, world.into);
  if (a.uShadow) gl.uniform1i(a.uShadow, 1);
  if (a.uBed) gl.uniform1i(a.uBed, 0);
  return a;
}

const spent = { tris: 0, draws: 0 };
const drawn = (count, type = gl.UNSIGNED_INT, each = 0) => { spent.draws++; spent.tris += count / 3 * (each || 1); if (each) gl.drawElementsInstanced(gl.TRIANGLES, count, type, 0, each); else gl.drawElements(gl.TRIANGLES, count, type, 0); };

function frame(eye, yaw, pitch) {
  const wide = canvas.width / canvas.height, fov = wide > 1 ? 1.15 : 1.35, looks = M.view(eye, yaw, pitch), view = { eye, ...looks, whole: M.times(M.lens(fov, wide, 0.12, 14000), looks.m) };
  const cone = Math.atan(Math.tan(fov / 2) * Math.hypot(1, wide)) + 0.03, ccos = Math.cos(cone), csin = Math.sin(cone);
  const seen = (mid, round) => { const x = mid[0] - eye[0], y = mid[1] - eye[1], z = mid[2] - eye[2], along = x * looks.f[0] + y * looks.f[1] + z * looks.f[2], off = Math.sqrt(Math.max(x * x + y * y + z * z - along * along, 0)); return off * ccos - along * csin < round * 1.6; };
  shaded();
  planted(eye);
  gl.viewport(0, 0, canvas.width, canvas.height);
  gl.clear(gl.DEPTH_BUFFER_BIT);
  gl.enable(gl.DEPTH_TEST);
  gl.disable(gl.BLEND);
  gl.activeTexture(gl.TEXTURE1);
  gl.bindTexture(gl.TEXTURE_2D, shade);
  gl.activeTexture(gl.TEXTURE0);
  gl.bindTexture(gl.TEXTURE_2D, bedPicture);
  spent.tris = spent.draws = 0;
  const rock = given(use.rock, view), Near = phone ? 50 : 210, Close = phone ? 14 : 30;
  const lay = (c) => {
    const away = Math.max(0, Math.hypot(c.mid[0] - eye[0], c.mid[1] - eye[1], c.mid[2] - eye[2]) - c.round);
    if (c.whole && (c.level === 0 ? away < Near : c.finer && away < Close)) { c.under.forEach(lay); return; }
    if (!seen(c.mid, c.round)) return;
    gl.uniform4fv(rock.uBox, c.box);
    gl.bindVertexArray(c.vao);
    drawn(c.tris, gl.UNSIGNED_SHORT);
  };
  roots.forEach(lay);
  given(use.plant, view);
  for (const shape of shapeOf.values()) if (shape.count) { gl.bindVertexArray(shape.vao); drawn(shape.tris, gl.UNSIGNED_INT, shape.count); }
  const own = given(use.loose, view), rocks = 0.12 * Math.sin(world.time * 0.9), s = Math.sin(raft.yaw), c = Math.cos(raft.yaw);
  gl.uniformMatrix4fv(own.uPlace, false, [1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1]);
  if (loose) { gl.bindVertexArray(loose.vao); drawn(loose.count); }
  gl.uniformMatrix4fv(own.uPlace, false, [c, 0.02 * rocks, -s, 0, 0, 1, 0, 0, s, 0.12 * rocks, c, 0, raft.x, rocks, raft.z, 1]);
  for (const part of [raftDrawn, raft.sail > 0.5 ? sailDrawn : furled]) { gl.bindVertexArray(part.vao); drawn(part.count); }
  given(use.birds, view);
  if (birds && world.hour > 6 && world.hour < 18.9) { gl.bindVertexArray(birds.vao); drawn(birds.count); }
  given(use.sea, view);
  gl.bindVertexArray(sea.vao);
  drawn(sea.count);
  const sky = given(use.sky, view);
  gl.uniformMatrix4fv(sky.uBack, false, M.turned(view.whole));
  gl.depthFunc(gl.LEQUAL);
  gl.bindVertexArray(whole);
  gl.drawArrays(gl.TRIANGLES, 0, 3);
  gl.enable(gl.BLEND);
  gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
  gl.depthMask(false);
  const f = given(use.falls, view), wind = [-2.0 - 1.5 * world.rain, 0, 0.8];
  gl.uniform3fv(f.uWind, wind);
  gl.uniform3fv(f.uRight, looks.r);
  gl.uniform3fv(f.uUp, looks.u);
  gl.bindVertexArray(falls.vao);
  drawn(falls.count);
  if (world.rain > 0.02) {
    const r = given(use.rain, view);
    gl.uniform3f(r.uFall, wind[0], -11, wind[2]);
    gl.bindVertexArray(drops);
    gl.drawArraysInstanced(gl.TRIANGLES, 0, 6, Drops);
  }
  gl.depthMask(true);
}

function sized() {
  const most = phone ? 1.4 : 1.75, k = Math.min(devicePixelRatio || 1, most) * world.sharp;
  const w = Math.round(innerWidth * k), h = Math.round(innerHeight * k);
  if (canvas.width !== w || canvas.height !== h) [canvas.width, canvas.height] = [w, h];
}
world.sharp = 1;

let last = 0, slow = 16, looked = 0, begun = false;
function passes(dt) {
  if (free) {
    world.rain = clamp(world.rain + (world.rains ? 1 : -1) * dt / 5, 0, 1);
    world.cloud = world.rain;
  } else if (begun) {
    if (world.sheltered || roofed(me.x, me.y, me.z)) world.sheltered += dt;
    const t = world.sheltered, ease = (from, over) => { const u = clamp((t - from) / over, 0, 1); return u * u * (3 - 2 * u); };
    world.cloud = 1 - ease(5, 14);
    world.rain = 1 - 0.45 * ease(8, 14) - 0.55 * ease(55, 35);
    world.hour = Math.min(world.hour + dt * 0.0004, 18.3);
  }
  world.wet = Math.max(world.rain, world.wet - dt / 240);
}

function turn(now) {
  const dt = Math.min((now - last) / 1000, 0.1);
  last = now;
  slow = mix(slow, dt * 1000, 0.05);
  if (begun && now - looked > 2500) {
    looked = now;
    if (slow > 30 && world.sharp > 0.55) world.sharp *= 0.85;
    else if (slow < 13 && world.sharp < 1) world.sharp = Math.min(1, world.sharp * 1.1);
  }
  sized();
  if (!hash.has('still')) world.time += dt;
  passes(dt);
  light();
  const go = clamp((keys.has('w') || keys.has('arrowup') ? 1 : 0) - (keys.has('s') || keys.has('arrowdown') ? 1 : 0) + stick.y, -1, 1), side = clamp((keys.has('d') || keys.has('arrowright') ? 1 : 0) - (keys.has('a') || keys.has('arrowleft') ? 1 : 0) + stick.x, -1, 1);
  if (me.aboard) {
    const was = raft.yaw;
    sails(dt, go, side);
    me.yaw += raft.yaw - was;
    raft.sail = Math.hypot(raft.x, raft.z) > isle.stem + 45 ? 1 : 0;
    const s = Math.sin(raft.yaw), c = Math.cos(raft.yaw);
    [me.x, me.y, me.z] = [raft.x + 0.7 * c + 0.35 * s, 0.6 + 0.12 * Math.sin(world.time * 0.9), raft.z - 0.7 * s + 0.35 * c];
  } else walks(dt, go, side);
  frame([me.x, me.y + (me.swims ? 1.4 : Tall), me.z], me.yaw, me.pitch);
  hears();
  if (hash.has('debug')) el('debug').textContent = `${(1000 / slow).toFixed(0)} a second, sharp ${world.sharp.toFixed(2)}\n${Math.round(spent.tris / 1000)} thousand triangles, ${spent.draws} draws\n${me.x.toFixed(1)} ${me.y.toFixed(1)} ${me.z.toFixed(1)}`;
  requestAnimationFrame(turn);
}

const moved = (dx, dy, k) => { me.yaw += dx * k; me.pitch = clamp(me.pitch - dy * k, -1.45, 1.45); };
addEventListener('keydown', (e) => {
  const k = e.key.toLowerCase();
  if (e.target instanceof HTMLSelectElement || e.repeat && k !== ' ') return;
  if (k === ' ' || k.startsWith('arrow')) e.preventDefault();
  document.activeElement?.blur?.();
  keys.add(k);
  if (k === 'e') stepped();
  if (free && k === 'r') rains();
  if (k === ' ') leaps();
  if (free && ['1', '2', '3', '4', '5', '6'].includes(k)) put(['sea', 'brim', 'foot', 'half', 'wood', 'hole'][k - 1]);
});
addEventListener('keyup', (e) => keys.delete(e.key.toLowerCase()));
addEventListener('blur', () => keys.clear());
const leaps = () => { if (!me.aboard && me.grounded && !me.swims) [me.fall, me.grounded, me.y] = [3.6, false, me.y + 0.05]; };
const rains = () => { world.rains = !world.rains; el('rain').textContent = world.rains ? 'No rain' : 'Rain'; };
el('rain').onclick = rains;
for (const b of document.querySelectorAll('.step')) b.onclick = stepped;
el('jump').onclick = leaps;
el('to').onchange = (e) => { if (e.target.value) put(e.target.value); e.target.value = ''; e.target.blur(); };
el('hour').oninput = (e) => { world.hour = Number(e.target.value); };
el('hour').onchange = (e) => e.target.blur();
const thumbs = new Map();
canvas.addEventListener('pointerdown', (e) => {
  if (e.pointerType === 'mouse') { canvas.requestPointerLock?.()?.catch?.(() => {}); thumbs.set(e.pointerId, { looks: true, x: e.clientX, y: e.clientY }); return; }
  thumbs.set(e.pointerId, { looks: e.clientX > innerWidth * 0.42, x: e.clientX, y: e.clientY, fx: e.clientX, fy: e.clientY });
});
addEventListener('pointermove', (e) => {
  if (document.pointerLockElement === canvas) return moved(e.movementX, e.movementY, 0.0024);
  const t = thumbs.get(e.pointerId);
  if (!t) return;
  if (t.looks) moved(e.clientX - t.x, e.clientY - t.y, 0.0052);
  else { stick.x = clamp((e.clientX - t.fx) / 55, -1, 1); stick.y = clamp((t.fy - e.clientY) / 55, -1, 1); }
  [t.x, t.y] = [e.clientX, e.clientY];
});
for (const end of ['pointerup', 'pointercancel']) addEventListener(end, (e) => { if (thumbs.get(e.pointerId)?.looks === false) stick.x = stick.y = 0; thumbs.delete(e.pointerId); });

function begin() {
  el('first').style.display = 'none';
  el('bar').style.display = free ? 'flex' : 'none';
  el('hands').style.display = phone ? 'flex' : 'none';
  begun = true;
  if (!ears && !hash.has('see')) begunToHear();
}
if (world.rains) world.rain = world.wet = world.cloud = 1;
el('hour').value = world.hour;
put(hash.get('at') ?? (free ? 'sea' : 'squall'));
if (hash.has('see')) begin();
el('go').disabled = false;
el('go').textContent = 'Set sail';
el('go').onclick = begin;
window.stem = { isle, me, raft, world, put, walks, sails, stepped, keys, spent, frame, floorAt, rockAt, landAt, use };
document.documentElement.dataset.ready = '1';
last = performance.now();
requestAnimationFrame(turn);
(async () => {
  await bring(['plants', 'shapes', 'loose', 'birds']);
  grown();
  loosed();
  flown();
  plantedAt = null;
  await bring(['finer']);
  const left = chunks.filter((c) => c.level > 0), turnOver = () => new Promise((r) => requestAnimationFrame(r));
  while (left.length) {
    left.splice(0, hash.has('see') ? 999 : 6).forEach(laid);
    await turnOver();
  }
  for (const c of chunks) c.whole = c.under.length > 0;
  world.whole = true;
  world.shadedFor = -9;
  document.documentElement.dataset.whole = '1';
})();
