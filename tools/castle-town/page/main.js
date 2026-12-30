// The castle town's page (#1824): lays what E1824 packed (town.json, town.bin) and lets one walk in it, look from set places, turn the hour, draw the bridges up and see how the town grew.
import * as looks from './looks.js';

const $ = (id) => document.getElementById(id), canvas = $('view'), gl = canvas.getContext('webgl2', { antialias: false, powerPreference: 'high-performance' });
const Near = 1, Mid = 2, Far = 4, Sky = 8, Dists = [48, 170, 950], Eye = 1.65;
const state = { at: [470, -22], up: 0, yaw: -90, pitch: 2, flies: null, hour: 1, step: 5, up2: false, leaf: 1, keys: new Set(), time: 0, fov: 62 };
const page = (window.page = { ready: false, state });
const Hours = [
  { name: 'Morning', clock: 9, sun: [0.80, 0.42, -0.42], colour: [2.35, 1.95, 1.45], high: [0.13, 0.27, 0.50], low: [0.50, 0.60, 0.68], glow: [0.75, 0.62, 0.45], bounce: [0.17, 0.15, 0.11], late: 0.05 },
  { name: 'Afternoon', clock: 15.5, sun: [-0.52, 0.56, -0.64], colour: [2.6, 2.2, 1.62], high: [0.11, 0.26, 0.52], low: [0.48, 0.60, 0.70], glow: [0.70, 0.64, 0.52], bounce: [0.19, 0.165, 0.115], late: 0.0 },
  { name: 'Evening', clock: 19, sun: [-0.86, 0.17, -0.42], colour: [2.5, 1.22, 0.52], high: [0.085, 0.115, 0.26], low: [0.36, 0.30, 0.36], glow: [1.15, 0.52, 0.20], bounce: [0.11, 0.085, 0.085], late: 1.0 },
  { name: 'Night', clock: 22.5, sun: [0.42, 0.62, -0.38], colour: [0.20, 0.27, 0.40], high: [0.012, 0.020, 0.046], low: [0.034, 0.048, 0.082], glow: [0.040, 0.050, 0.080], bounce: [0.016, 0.018, 0.024], late: 1.0 },
];

const mul = (a, b) => { const o = new Float32Array(16); for (let c = 0; c < 4; c++) for (let r = 0; r < 4; r++) for (let k = 0; k < 4; k++) o[c * 4 + r] += a[k * 4 + r] * b[c * 4 + k]; return o; };
const lensOf = (fov, wide, near, far) => { const f = 1 / Math.tan(fov / 2); return new Float32Array([f / wide, 0, 0, 0, 0, f, 0, 0, 0, 0, (far + near) / (near - far), -1, 0, 0, (2 * far * near) / (near - far), 0]); };
const unit = (v) => { const l = Math.hypot(...v); return v.map((x) => x / l); };
const cross = (a, b) => [a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0]];
const dot = (a, b) => a[0] * b[0] + a[1] * b[1] + a[2] * b[2];
const looking = (eye, way) => { const z = unit(way.map((x) => -x)), x = unit(cross(Math.abs(z[1]) > 0.999 ? [0, 0, -1] : [0, 1, 0], z)), y = cross(z, x); return new Float32Array([x[0], y[0], z[0], 0, x[1], y[1], z[1], 0, x[2], y[2], z[2], 0, -dot(x, eye), -dot(y, eye), -dot(z, eye), 1]); };
const boxed = (wide, deep) => new Float32Array([1 / wide, 0, 0, 0, 0, 1 / wide, 0, 0, 0, 0, -1 / deep, 0, 0, 0, 0, 1]);
const turnedBack = (m) => {
  const a = Array.from({ length: 4 }, (_, r) => [...Array.from({ length: 4 }, (_, c) => m[c * 4 + r]), ...Array.from({ length: 4 }, (_, c) => (c === r ? 1 : 0))]);
  for (let c = 0; c < 4; c++) {
    let p = c;
    for (let r = c; r < 4; r++) if (Math.abs(a[r][c]) > Math.abs(a[p][c])) p = r;
    [a[c], a[p]] = [a[p], a[c]];
    const d = a[c][c];
    a[c] = a[c].map((x) => x / d);
    for (let r = 0; r < 4; r++) if (r !== c) { const k = a[r][c]; a[r] = a[r].map((x, j) => x - k * a[c][j]); }
  }
  return new Float32Array(Array.from({ length: 16 }, (_, i) => a[i % 4][4 + (i >> 2)]));
};

function program({ vert, frag }) {
  const p = gl.createProgram();
  for (const [kind, text] of [[gl.VERTEX_SHADER, vert], [gl.FRAGMENT_SHADER, frag]]) {
    const s = gl.createShader(kind);
    gl.shaderSource(s, text);
    gl.compileShader(s);
    if (!gl.getShaderParameter(s, gl.COMPILE_STATUS)) throw new Error(`${gl.getShaderInfoLog(s)}\n${text.split('\n').map((l, k) => `${k + 1} ${l}`).join('\n').slice(0, 200)}`);
    gl.attachShader(p, s);
  }
  gl.linkProgram(p);
  if (!gl.getProgramParameter(p, gl.LINK_STATUS)) throw new Error(gl.getProgramInfoLog(p));
  const at = {};
  let units = 0;
  for (let k = 0; k < gl.getProgramParameter(p, gl.ACTIVE_UNIFORMS); k++) { const u = gl.getActiveUniform(p, k); at[u.name] = { where: gl.getUniformLocation(p, u.name), type: u.type, unit: [gl.SAMPLER_2D, gl.SAMPLER_2D_SHADOW, gl.INT_SAMPLER_2D, gl.SAMPLER_3D].includes(u.type) ? units++ : 0 }; }
  const set = (values) => {
    for (const [name, u] of Object.entries(at)) {
      const v = values[name.replace('[0]', '')];
      if (v === undefined) { if (values.part) continue; throw new Error(`${name} not given`); }
      if (u.type === gl.SAMPLER_3D) { gl.activeTexture(gl.TEXTURE0 + u.unit); gl.bindTexture(gl.TEXTURE_3D, v); gl.uniform1i(u.where, u.unit); }
      else if (u.type === gl.SAMPLER_2D || u.type === gl.SAMPLER_2D_SHADOW || u.type === gl.INT_SAMPLER_2D) { gl.activeTexture(gl.TEXTURE0 + u.unit); gl.bindTexture(gl.TEXTURE_2D, v); gl.uniform1i(u.where, u.unit); }
      else if (u.type === gl.FLOAT) gl.uniform1f(u.where, v);
      else if (u.type === gl.INT) gl.uniform1i(u.where, v);
      else if (u.type === gl.FLOAT_VEC2) gl.uniform2fv(u.where, v);
      else if (u.type === gl.FLOAT_VEC3) gl.uniform3fv(u.where, v);
      else if (u.type === gl.FLOAT_VEC4) gl.uniform4fv(u.where, v);
      else gl.uniformMatrix4fv(u.where, false, v);
    }
  };
  return { use: (values) => { gl.useProgram(p); set(values); }, more: set };
}

const texture = (wide, tall, inner, format, type, data, soft = false) => {
  const t = gl.createTexture();
  gl.bindTexture(gl.TEXTURE_2D, t);
  gl.pixelStorei(gl.UNPACK_ALIGNMENT, 1);
  gl.texImage2D(gl.TEXTURE_2D, 0, inner, wide, tall, 0, format, type, data);
  for (const k of [gl.TEXTURE_MIN_FILTER, gl.TEXTURE_MAG_FILTER]) gl.texParameteri(gl.TEXTURE_2D, k, soft ? gl.LINEAR : gl.NEAREST);
  for (const k of [gl.TEXTURE_WRAP_S, gl.TEXTURE_WRAP_T]) gl.texParameteri(gl.TEXTURE_2D, k, gl.CLAMP_TO_EDGE);
  return t;
};
const shadeMap = (size) => {
  const depth = gl.createTexture(), to = gl.createFramebuffer();
  gl.bindTexture(gl.TEXTURE_2D, depth);
  gl.texStorage2D(gl.TEXTURE_2D, 1, gl.DEPTH_COMPONENT24, size, size);
  for (const [k, v] of [[gl.TEXTURE_COMPARE_MODE, gl.COMPARE_REF_TO_TEXTURE], [gl.TEXTURE_COMPARE_FUNC, gl.LEQUAL], [gl.TEXTURE_MIN_FILTER, gl.LINEAR], [gl.TEXTURE_MAG_FILTER, gl.LINEAR], [gl.TEXTURE_WRAP_S, gl.CLAMP_TO_EDGE], [gl.TEXTURE_WRAP_T, gl.CLAMP_TO_EDGE]]) gl.texParameteri(gl.TEXTURE_2D, k, v);
  gl.bindFramebuffer(gl.FRAMEBUFFER, to);
  gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.DEPTH_ATTACHMENT, gl.TEXTURE_2D, depth, 0);
  gl.drawBuffers([gl.NONE]);
  gl.readBuffer(gl.NONE);
  gl.bindFramebuffer(gl.FRAMEBUFFER, null);
  return { size, depth, to };
};

async function inflated(source) {
  return new Response(source.pipeThrough(new DecompressionStream('deflate-raw'))).arrayBuffer();
}
function unplaned(raw, { from, bytes }) {
  const many = bytes / 64, planes = new Uint8Array(raw, from, bytes).slice(), to = new Uint8Array(raw, from, bytes), v = new Int16Array(raw, from, bytes / 2);
  for (let k = 0; k < 64; k++) for (let q = 0; q < many; q++) to[q * 64 + k] = planes[k * many + q];
  for (let q = 0; q < many; q++)
    for (let c = 0; c < 4; c++)
      for (let k = 0; k < 8; k++) {
        const i = q * 32 + c * 8 + k, before = c ? i - 8 : k < 3 && q ? i - 32 : -1;
        if (before >= 0) v[i] = k < 3 ? v[i] + v[before] : v[i] ^ v[before];
      }
  return raw;
}
async function fetched() {
  const here = document.getElementById('town-bin');
  if (!here) { const [j, b] = await Promise.all([fetch('town.json'), fetch('town.bin')]); return [await j.json(), await b.arrayBuffer()]; }
  const text = here.textContent, raw = Uint8Array.from(atob(text), (c) => c.charCodeAt(0));
  here.remove();
  const told = JSON.parse(document.getElementById('town-json').textContent);
  return [told, unplaned(await inflated(new Blob([raw]).stream()), told.parts.shapes)];
}

let town, raw, draws, pieces, grounds, cells, waters, maps, target, protos, indices;
const part = (name, Kind) => { const p = town.parts[name]; return new Kind(raw, p.from, p.bytes / Kind.BYTES_PER_ELEMENT); };

function groundOf(name, before, after) {
  const { cell, wide, deep, at } = town.parts[name].told, n = wide * deep, i = new Uint32Array((wide - 1) * (deep - 1) * 6);
  let k = 0;
  for (let y = 0; y < deep - 1; y++) for (let x = 0; x < wide - 1; x++) { const a = y * wide + x; i[k++] = a; i[k++] = a + 1; i[k++] = a + wide; i[k++] = a + wide; i[k++] = a + 1; i[k++] = a + wide + 1; }
  const v = gl.createVertexArray();
  gl.bindVertexArray(v);
  gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, gl.createBuffer());
  gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, i, gl.STATIC_DRAW);
  gl.bindVertexArray(null);
  const metres = (of) => Float32Array.from(of, (x) => x / 200), h = metres(after), b = metres(before);
  return { cell, wide, deep, at, h, set: { heights: texture(wide, deep, gl.R32F, gl.RED, gl.FLOAT, h), before: texture(wide, deep, gl.R32F, gl.RED, gl.FLOAT, b), heightsAt: [...at, cell, 0], heightsWide: [wide, deep] }, draw: () => { gl.bindVertexArray(v); gl.drawElements(gl.TRIANGLES, n && k, gl.UNSIGNED_INT, 0); } };
}
function shapesOf() {
  const list = town.parts.shapes.told, most = Math.max(...list.map((l) => l[5])), bytes = part('shapes', Uint8Array), all = gl.createBuffer(), i = new Uint32Array(most * 6);
  for (let k = 0; k < most; k++) i.set([k * 4, k * 4 + 1, k * 4 + 2, k * 4, k * 4 + 2, k * 4 + 3], k * 6);
  indices = gl.createBuffer();
  gl.bindVertexArray(null);
  gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, indices);
  gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, i, gl.STATIC_DRAW);
  gl.bindBuffer(gl.ARRAY_BUFFER, all);
  gl.bufferData(gl.ARRAY_BUFFER, bytes, gl.STATIC_DRAW);
  pieces = list.map(([x, z, seen, step, from, quads, triangles, room]) => {
    const v = gl.createVertexArray(), o = from * 64;
    gl.bindVertexArray(v);
    gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, indices);
    gl.bindBuffer(gl.ARRAY_BUFFER, all);
    [[0, gl.SHORT, false, 0], [1, gl.BYTE, false, 8], [2, gl.UNSIGNED_BYTE, true, 12]].forEach(([k, kind, norm, at]) => { gl.enableVertexAttribArray(k); gl.vertexAttribPointer(k, 4, kind, norm, 16, o + at); });
    let lo = 1e9, hi = -1e9;
    const s = new Int16Array(raw, town.parts.shapes.from + o, quads * 32);
    for (let k = 1; k < s.length; k += 8) { lo = Math.min(lo, s[k]); hi = Math.max(hi, s[k]); }
    return { v, seen, step, room, quads, triangles, corner: [x, 60, z], mid: [x + (seen === 16 ? 8 : 32), lo * 0.0025 + hi * 0.0025 + 60, z + (seen === 16 ? 8 : 32)], reach: Math.hypot(seen === 16 ? 12 : 48, seen === 16 ? 12 : 48, (hi - lo) * 0.0025 + 4) };
  });
  gl.bindVertexArray(null);
}

const Low = new Set([5, 6, 7]);
function treeShapes() {
  const b = gl.createBuffer();
  gl.bindBuffer(gl.ARRAY_BUFFER, b);
  gl.bufferData(gl.ARRAY_BUFFER, part('wood', Int16Array), gl.STATIC_DRAW);
  protos = { b, kinds: town.parts.wood.told };
}
function sheetOf(name) {
  const { wide, high, mips } = town.parts[name].told, all = part(name, Uint8Array), t = gl.createTexture();
  gl.bindTexture(gl.TEXTURE_2D, t);
  gl.pixelStorei(gl.UNPACK_ALIGNMENT, 1);
  let from = 0;
  for (let k = 0; k < mips; k++) { const w = Math.max(1, wide >> k), h = Math.max(1, high >> k); gl.texImage2D(gl.TEXTURE_2D, k, gl.RGBA8, w, h, 0, gl.RGBA, gl.UNSIGNED_BYTE, all.subarray(from, from + w * h * 4)); from += w * h * 4; }
  gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_MAX_LEVEL, mips - 1);
  gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_MIN_FILTER, gl.LINEAR_MIPMAP_LINEAR);
  gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_MAG_FILTER, gl.LINEAR);
  return t;
}
function treesOf() {
  const all = part('trees', Float32Array), by = new Map(), Cell = 64;
  for (let k = 0; k < all.length; k += 6) { const key = `${Math.floor(all[k] / Cell)},${Math.floor(all[k + 1] / Cell)},${all[k + 4]},${all[k + 5]}`; (by.get(key) ?? by.set(key, []).get(key)).push(all[k], all[k + 1], all[k + 2], 0, all[k + 3], all[k + 4]); }
  cells = [...by].map(([key, list]) => {
    const [x, z, kind, step] = key.split(',').map(Number), b = gl.createBuffer(), hs = list.filter((_, k) => k % 6 === 2), y = hs.reduce((a, h) => a + h, 0) / hs.length + 7, own = protos.kinds.find((k) => k.kind === kind);
    gl.bindBuffer(gl.ARRAY_BUFFER, b);
    gl.bufferData(gl.ARRAY_BUFFER, new Float32Array(list), gl.STATIC_DRAW);
    const vaos = own.levels.map(([first, corners]) => {
      const v = gl.createVertexArray();
      gl.bindVertexArray(v);
      gl.bindBuffer(gl.ARRAY_BUFFER, protos.b);
      for (let k = 0; k < 3; k++) { gl.enableVertexAttribArray(k); gl.vertexAttribPointer(k, 4, gl.SHORT, false, 24, first * 24 + k * 8); }
      gl.bindBuffer(gl.ARRAY_BUFFER, b);
      gl.enableVertexAttribArray(3); gl.vertexAttribPointer(3, 4, gl.FLOAT, false, 24, 0); gl.vertexAttribDivisor(3, 1);
      gl.enableVertexAttribArray(4); gl.vertexAttribPointer(4, 2, gl.FLOAT, false, 24, 16); gl.vertexAttribDivisor(4, 1);
      return { v, corners };
    });
    const pictured = gl.createVertexArray();
    gl.bindVertexArray(pictured);
    gl.bindBuffer(gl.ARRAY_BUFFER, b);
    gl.enableVertexAttribArray(3); gl.vertexAttribPointer(3, 4, gl.FLOAT, false, 24, 0); gl.vertexAttribDivisor(3, 1);
    gl.enableVertexAttribArray(4); gl.vertexAttribPointer(4, 2, gl.FLOAT, false, 24, 16); gl.vertexAttribDivisor(4, 1);
    gl.bindVertexArray(null);
    return { vaos, pictured, kind, whole: own.high, sheet: own.sheet, many: list.length / 6, step, mid: [x * Cell + Cell / 2, y, z * Cell + Cell / 2], reach: 60 };
  }).sort((a, b) => a.sheet - b.sheet || a.kind - b.kind);
}
const Pictured = [0, 1, 2, 3, 4, 8, 9], Side = [160, 320], Rounds = 8, InFull = 125;
let stands;
function portraits() {
  const wide = Side[0] * Rounds * 2, tall = Side[1] * Pictured.length, to = gl.createFramebuffer(), depth = gl.createRenderbuffer(), one = gl.createBuffer(), mips = 5;
  const [faces, ways] = [0, 1].map(() => {
    const t = gl.createTexture();
    gl.bindTexture(gl.TEXTURE_2D, t);
    gl.texStorage2D(gl.TEXTURE_2D, mips, gl.RGBA8, wide, tall);
    for (const [k, v] of [[gl.TEXTURE_MIN_FILTER, gl.LINEAR_MIPMAP_LINEAR], [gl.TEXTURE_MAG_FILTER, gl.LINEAR], [gl.TEXTURE_WRAP_S, gl.CLAMP_TO_EDGE], [gl.TEXTURE_WRAP_T, gl.CLAMP_TO_EDGE]]) gl.texParameteri(gl.TEXTURE_2D, k, v);
    return t;
  });
  gl.bindFramebuffer(gl.FRAMEBUFFER, to);
  gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.COLOR_ATTACHMENT0, gl.TEXTURE_2D, faces, 0);
  gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.COLOR_ATTACHMENT1, gl.TEXTURE_2D, ways, 0);
  gl.bindRenderbuffer(gl.RENDERBUFFER, depth);
  gl.renderbufferStorage(gl.RENDERBUFFER, gl.DEPTH_COMPONENT24, wide, tall);
  gl.framebufferRenderbuffer(gl.FRAMEBUFFER, gl.DEPTH_ATTACHMENT, gl.RENDERBUFFER, depth);
  gl.drawBuffers([gl.COLOR_ATTACHMENT0, gl.COLOR_ATTACHMENT1]);
  gl.viewport(0, 0, wide, tall);
  gl.enable(gl.DEPTH_TEST);
  gl.disable(gl.BLEND);
  gl.clearColor(0, 0, 0, 0);
  gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT);
  const at = part('wood', Int16Array);
  stands = { faces, ways, cell: [1 / (Rounds * 2), 1 / Pictured.length], sizes: new Map() };
  Pictured.forEach((kind, row) => {
    const own = protos.kinds.find((k) => k.kind === kind), [first, corners] = own.levels[0];
    let round = 0;
    for (let k = first; k < first + corners; k++) round = Math.max(round, Math.hypot(at[k * 12], at[k * 12 + 2]) / 500);
    const half = own.high / 2, high = Math.max(half, (half + round) * Math.SQRT1_2) * 1.06, reach = round * 0.88 * 1.06, deep = high * 2;
    stands.sizes.set(kind, [reach, high, own.high, half]);
    const v = gl.createVertexArray();
    gl.bindVertexArray(v);
    gl.bindBuffer(gl.ARRAY_BUFFER, protos.b);
    for (let k = 0; k < 3; k++) { gl.enableVertexAttribArray(k); gl.vertexAttribPointer(k, 4, gl.SHORT, false, 24, first * 24 + k * 8); }
    gl.bindBuffer(gl.ARRAY_BUFFER, one);
    gl.bufferData(gl.ARRAY_BUFFER, new Float32Array([0, 0, 0, 0, own.high, kind]), gl.STATIC_DRAW);
    gl.enableVertexAttribArray(3); gl.vertexAttribPointer(3, 4, gl.FLOAT, false, 24, 0); gl.vertexAttribDivisor(3, 1);
    gl.enableVertexAttribArray(4); gl.vertexAttribPointer(4, 2, gl.FLOAT, false, 24, 16); gl.vertexAttribDivisor(4, 1);
    for (let k = 0; k < Rounds * 2; k++) {
      const a = (k % Rounds) * Math.PI * 2 / Rounds, lean = k < Rounds ? 0 : Math.PI / 4, w = [Math.sin(a) * Math.cos(lean), Math.sin(lean), Math.cos(a) * Math.cos(lean)];
      const lens = new Float32Array([1 / reach, 0, 0, 0, 0, 1 / high, 0, 0, 0, 0, -1 / deep * 2, 0, 0, 0, 0, 1]);
      gl.viewport(k * Side[0], row * Side[1], ...Side);
      draws.Portrait.use({ view: mul(lens, looking([0, half, 0], w.map((x) => -x))), time: 0, whole: own.high, broad: own.sheet, sheet: maps.sheets[own.sheet] });
      gl.drawArraysInstanced(gl.TRIANGLES, 0, corners, 1);
    }
    gl.deleteVertexArray(v);
  });
  gl.bindVertexArray(null);
  gl.bindFramebuffer(gl.FRAMEBUFFER, null);
  for (const t of [faces, ways]) { gl.bindTexture(gl.TEXTURE_2D, t); gl.generateMipmap(gl.TEXTURE_2D); }
  gl.deleteFramebuffer(to);
  gl.deleteRenderbuffer(depth);
  gl.deleteBuffer(one);
}
const Woods = { at: [-490, -660], cell: 1.5, wide: 800, deep: 940 };
function woodsOf() {
  const all = part('trees', Float32Array), { at, cell, wide, deep } = Woods, crowns = new Float32Array(wide * deep), nearest = new Float32Array(wide * deep).fill(6), to = new Uint8Array(wide * deep * 4);
  for (let k = 0; k < all.length; k += 6) {
    const [x, z, , high, kind, step] = all.subarray(k, k + 6), reach = kind === 0 ? high * 0.26 : kind === 1 ? high * 0.24 : kind === 3 ? high * 0.26 : 1.6;
    if (kind > 4 || (step > 0 && step < 90)) continue;
    for (let j = Math.max(0, Math.ceil((z - 8 - at[1]) / cell)); j <= Math.min(deep - 1, (z + 8 - at[1]) / cell); j++)
      for (let i = Math.max(0, Math.ceil((x - 8 - at[0]) / cell)); i <= Math.min(wide - 1, (x + 8 - at[0]) / cell); i++) {
        const dx = x - at[0] - i * cell, dz = z - at[1] - j * cell, off = Math.hypot(dx, dz), n = j * wide + i;
        crowns[n] += 0.75 * Math.exp((-off * off) / (reach * reach));
        if (kind === 4 || kind === 2 || off >= nearest[n]) continue;
        nearest[n] = off;
        to.set([(dx / 12 + 0.5) * 255, (dz / 12 + 0.5) * 255, 255], n * 4 + 1);
      }
  }
  for (let n = 0; n < crowns.length; n++) to[n * 4] = Math.min(255, crowns[n] * 255);
  return texture(wide, deep, gl.RGBA8, gl.RGBA, gl.UNSIGNED_BYTE, to, true);
}
const flight = (t) => {
  if (!t.every) return [0, 0, 0];
  const u = (state.time / t.every + t.phase) % 1, gone = ((u - 0.607) * t.every) / (Math.hypot(...t.travel) / 46), s = Math.min(1, gone);
  return gone < 0 || u > 0.97 ? [0, -400, 0] : [t.travel[0] * s, t.travel[1] * s + 4 * s * (1 - s) * Math.hypot(...t.travel) * 0.012, t.travel[2] * s];
};
const turned = (v, axis, a) => { const c = Math.cos(a), s = Math.sin(a), k = cross(axis, v), d = dot(axis, v) * (1 - c); return v.map((x, i) => x * c + k[i] * s + axis[i] * d); };
const less = (a, b) => a.map((x, i) => x - b[i]);
const leafOf = (gate) => town.turning.find((t) => t.gate === gate && t.part === 2);
function posed(t) {
  const axle = unit(t.axis), up = 1 - state.leaf;
  if (t.part < 2) return { hub: t.at, axle, spun: t.every ? 0 : (state.time * t.pace * Math.PI) / 180 + 1e-4, travel: flight(t), swell: 1 };
  if (t.part === 4) return { hub: t.at, axle, spun: up * 21 + 1e-4, travel: [0, 0, 0], swell: 1 };
  const swing = (-t.swing * up * Math.PI) / 180;
  if (t.part === 2) return { hub: t.at, axle, spun: swing + 1e-5, travel: [0, 0, 0], swell: 1 };
  const hinge = leafOf(t.gate).at, was = less(t.other, t.at), lip = turned(less(t.other, hinge), axle, swing).map((x, i) => x + hinge[i]), now = less(lip, t.at), flat = (v) => { const d = dot(v, axle); return v.map((x, i) => x - axle[i] * d); }, a = flat(was), b = flat(now);
  return { hub: t.at, axle, spun: Math.atan2(dot(axle, cross(a, b)), dot(a, b)) + 1e-5, travel: [0, 0, 0], swell: Math.hypot(...b) / Math.hypot(...a) };
}
let folk, smoke;
function folkOf() {
  const told = town.parts.folk.told, { bones, rows } = town.parts.bones.told, all = gl.createBuffer(), t = gl.createTexture();
  gl.bindBuffer(gl.ARRAY_BUFFER, all);
  gl.bufferData(gl.ARRAY_BUFFER, part('folk', Uint8Array), gl.STATIC_DRAW);
  gl.bindTexture(gl.TEXTURE_2D, t);
  gl.pixelStorei(gl.UNPACK_ALIGNMENT, 1);
  gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGBA16I, bones * 2, rows, 0, gl.RGBA_INTEGER, gl.SHORT, part('bones', Int16Array));
  for (const k of [gl.TEXTURE_MIN_FILTER, gl.TEXTURE_MAG_FILTER]) gl.texParameteri(gl.TEXTURE_2D, k, gl.NEAREST);
  const p = town.parts.paints.told, people = told.people.map((q) => {
    const f = told.figures[q.figure], [row, many, seconds] = f.acts[q.act], held = told.things[q.act];
    let long = 0;
    const along = [0];
    if (q.route) for (let k = 2; k < q.route.length; k += 2) along.push((long += Math.hypot(q.route[k] - q.route[k - 2], q.route[k + 1] - q.route[k - 1])));
    return { ...q, row, many, seconds, held: [held[0] ?? 0, held[1] ?? 0, held[2] ?? 0], long, along, x: q.at[0], z: q.at[1], y: q.at[2], yaw: (q.turn * Math.PI) / 180, frame: 0 };
  });
  folk = { bones: t, paints: texture(p.wide, p.deep, gl.RGBA8, gl.RGBA, gl.UNSIGNED_BYTE, part('paints', Uint8Array)), people, sets: told.figures.map((f, k) => {
    const v = gl.createVertexArray(), b = gl.createBuffer(), mine = people.filter((q) => q.figure === k), data = new Float32Array(mine.length * 12);
    gl.bindVertexArray(v);
    gl.bindBuffer(gl.ARRAY_BUFFER, all);
    const o = f.first * 20;
    [[0, gl.SHORT, 0], [1, gl.BYTE, 8], [2, gl.UNSIGNED_BYTE, 12], [3, gl.BYTE, 16]].forEach(([at, kind, off]) => { gl.enableVertexAttribArray(at); gl.vertexAttribPointer(at, 4, kind, false, 20, o + off); });
    gl.bindBuffer(gl.ARRAY_BUFFER, b);
    gl.bufferData(gl.ARRAY_BUFFER, data, gl.DYNAMIC_DRAW);
    [4, 5, 6].forEach((at, j) => { gl.enableVertexAttribArray(at); gl.vertexAttribPointer(at, 4, gl.FLOAT, false, 48, j * 16); gl.vertexAttribDivisor(at, 1); });
    gl.bindVertexArray(null);
    return { v, b, mine, data, body: f.body, things: f.things, corners: f.corners, plain: f.plain };
  }) };
  const v = gl.createVertexArray(), b = gl.createBuffer();
  gl.bindVertexArray(v);
  gl.bindBuffer(gl.ARRAY_BUFFER, b);
  gl.bufferData(gl.ARRAY_BUFFER, new Float32Array(town.smokes), gl.STATIC_DRAW);
  gl.enableVertexAttribArray(0);
  gl.vertexAttribPointer(0, 3, gl.FLOAT, false, 12, 0);
  gl.vertexAttribDivisor(0, 1);
  gl.bindVertexArray(null);
  smoke = { v, many: town.smokes.length / 3 };
}
function walkOn(q) {
  const whole = q.long * 2, d = (q.phase * whole + state.time * q.pace) % whole, back = d > q.long, m = back ? whole - d : d;
  let k = 1;
  while (k < q.along.length - 1 && q.along[k] < m) k++;
  const s = (m - q.along[k - 1]) / (q.along[k] - q.along[k - 1] || 1), r = q.route, i = k * 2 - 2, dx = r[i + 2] - r[i], dz = r[i + 3] - r[i + 1], side = back ? 0.7 : 0, l = Math.hypot(dx, dz) || 1;
  q.x = r[i] + dx * s - (dz / l) * side;
  q.z = r[i + 1] + dz * s + (dx / l) * side;
  const want = Math.atan2(back ? -dx : dx, back ? -dz : dz);
  q.yaw += Math.atan2(Math.sin(want - q.yaw), Math.cos(want - q.yaw)) * (page.still ? 1 : 0.15);
  const f = walk && floors(q.x, q.z), g = ground(q.x, q.z);
  let best = g;
  if (f?.length) { best = f[0] / 100; for (const v of f) if (Math.abs(v / 100 - g) < Math.abs(best - g)) best = v / 100; }
  const bridge = town.plan.gates.find((e) => { const u = q.x - e.at[0], w = q.z - e.at[1], a = u * e.outward[0] + w * e.outward[1]; return a > 0 && a < 16 && Math.abs(u * e.outward[1] - w * e.outward[0]) < 3; });
  if (bridge && f?.length) best = Math.max(...f) / 100 < bridge.level + 3 ? Math.max(...f) / 100 : best;
  q.y += (best - q.y) * (page.still || Math.abs(best - q.y) > 1 ? 1 : 0.2);
}
const Whole = 9, Crowd = 34, Shown = 150;
function folkMoved(eye) {
  for (const s of folk.sets) {
    const near = [], mid = [], far = [], hour = Hours[state.hour].clock;
    for (const q of s.mine) {
      if (hour < q.from || hour > q.to) continue;
      if (q.route && (page.still || !q.walked || Math.hypot(q.x - eye[0], q.z + eye[2]) < 220)) { walkOn(q); q.walked = true; }
      const d = Math.hypot(q.x - eye[0], q.y - eye[1], q.z + eye[2]);
      if (d < Shown) (d < Whole ? near : d < Crowd ? mid : far).push(q);
    }
    [...near, ...mid, ...far].forEach((q, n) => {
      const u = q.act === 'loosing an arrow' ? state.time / 6 + q.phase : (state.time * (q.route ? q.pace / 1.2 : 1)) / q.seconds + q.phase * 7;
      s.data.set([q.x, q.z, q.y, q.yaw, q.row, q.many, (u % 1) * q.many, q.variant, q.held[0], q.held[1], q.held[2], q.hat ? 1 : 0], n * 12);
    });
    [s.near, s.mid, s.far] = [near.length, mid.length, far.length];
    gl.bindBuffer(gl.ARRAY_BUFFER, s.b);
    gl.bufferSubData(gl.ARRAY_BUFFER, 0, s.data.subarray(0, (near.length + mid.length + far.length) * 12));
  }
}
function folkDrawn(view, set, shade, n) {
  if (state.step < 3) return;
  draws[shade ? 'ShadeFolk' : 'Folk'].use({ ...set, view, bones: folk.bones, paints: folk.paints });
  const some = (s, first, corners, from, many) => {
    if (!many) return;
    gl.bindBuffer(gl.ARRAY_BUFFER, s.b);
    [4, 5, 6].forEach((at, j) => gl.vertexAttribPointer(at, 4, gl.FLOAT, false, 48, from * 48 + j * 16));
    gl.drawArraysInstanced(gl.TRIANGLES, first, corners, many);
    n.folk += (corners / 3) * many;
    n.calls++;
  };
  for (const s of folk.sets) {
    gl.bindVertexArray(s.v);
    some(s, 0, s.things, 0, s.near);
    some(s, s.body, s.corners - s.body, s.near, s.mid);
    some(s, s.corners, s.plain, s.near + s.mid, s.far);
  }
}
const lit = new Map();
let none;
const box3 = (wide, high, deep, data) => {
  const t = gl.createTexture();
  gl.bindTexture(gl.TEXTURE_3D, t);
  gl.pixelStorei(gl.UNPACK_ALIGNMENT, 1);
  gl.texImage3D(gl.TEXTURE_3D, 0, gl.RGBA8, wide, high, deep, 0, gl.RGBA, gl.UNSIGNED_BYTE, data);
  for (const k of [gl.TEXTURE_MIN_FILTER, gl.TEXTURE_MAG_FILTER]) gl.texParameteri(gl.TEXTURE_3D, k, gl.LINEAR);
  for (const k of [gl.TEXTURE_WRAP_S, gl.TEXTURE_WRAP_T, gl.TEXTURE_WRAP_R]) gl.texParameteri(gl.TEXTURE_3D, k, gl.CLAMP_TO_EDGE);
  return t;
};
const meanOf = (bytes, from, n, sky) => {
  let sum = 0, many = 0;
  for (let k = 0; k < n; k += 4) {
    if (!bytes[from + 2 * n + k + 3]) continue;
    const at = from + (sky ? 0 : n) + k, sq = (v) => (v / 255) ** 2;
    sum += sky ? (bytes[at + 3] / 255) ** 1.6 : (sq(bytes[at]) * 0.4 + sq(bytes[at + 1]) * 0.4 + sq(bytes[at + 2]) * 0.2) * 6;
    many++;
  }
  return sum / many;
};
const lies = (p, a, b) => p.every((v, i) => v >= a[i] && v <= b[i]);
function roomsBy(eye) {
  const p = [eye[0], eye[1], -eye[2]], all = town.parts.rooms.told, off = (r) => Math.hypot(...p.map((v, i) => Math.max(r.low[i] - v, 0, v - r.high[i])));
  const seen = new Set([0]);
  all.forEach((r, k) => { if (lies(p, r.seenLow, r.seenHigh)) seen.add(k + 1); });
  const here = all.filter((r, k) => r.box && seen.has(k + 1)).sort((a, b) => off(a) - off(b))[0], byDay = Hours[state.hour].late < 0.5 ? 1 : 0;
  none ??= box3(1, 1, 1, new Uint8Array(4));
  if (!here) return { seen, set: { roomDay: none, roomNight: none, roomWay: none, roomLow: [0, 0, 0, 0], roomSize: [1, 1, 1, 0], roomNightly: 0, byDay } };
  const { low, size, across, up, deep, from } = here.box, n = across * up * deep * 4, bytes = part('rooms', Uint8Array);
  if (!lit.has(here)) lit.set(here, [0, 1, 2].map((k) => box3(across, up, deep, bytes.subarray(from + k * n, from + (k + 1) * n))));
  const [roomDay, roomNight, roomWay] = lit.get(here), [sky, lamps] = (here.means ??= [meanOf(bytes, from, n, 1), meanOf(bytes, from, n, 0)]);
  return { seen, set: { roomDay, roomNight, roomWay, roomLow: [...low, 1], roomSize: [...size, 0.50 / Math.max(0.004, sky) ** 0.80], roomNightly: byDay ? 0.55 : 0.36 / Math.max(0.05, lamps) ** 0.55, byDay } };
}
function lampsBy(eye) {
  const all = town.more.lamps, near = [], to = new Float32Array(64);
  for (let k = 0; k < all.length; k += 3) near.push([(all[k] - eye[0]) ** 2 + (all[k + 1] - eye[1]) ** 2 + (all[k + 2] + eye[2]) ** 2, k]);
  near.sort((a, b) => a[0] - b[0]);
  const last = near[16]?.[0] ?? 1e9;
  near.slice(0, 16).forEach(([off, k], i) => to.set([all[k], all[k + 1], -all[k + 2], state.step >= 3 ? Math.min(1, Math.max(0, (Math.sqrt(last) - Math.sqrt(off)) / 3)) : 0], i * 4));
  return to;
}
function watersOf() {
  const o = [], S = 9000, cuts = 26, f = (v) => Math.sign(v) * (Math.abs(v) / cuts) ** 2.4 * S;
  for (let j = -cuts; j < cuts; j++) for (let i = -cuts; i < cuts; i++) for (const [a, b] of [[0, 0], [1, 0], [0, 1], [0, 1], [1, 0], [1, 1]]) o.push(f(i + a), f(j + b), 0, 0);
  const strip = (line) => { for (let k = 1; k < line.length; k++) { const [a, b] = [line[k - 1], line[k]]; o.push(...a[0], ...b[0], ...a[1], ...a[1], ...b[0], ...b[1]); } };
  town.more.waters.forEach(strip);
  const v = gl.createVertexArray();
  gl.bindVertexArray(v);
  gl.bindBuffer(gl.ARRAY_BUFFER, gl.createBuffer());
  gl.bufferData(gl.ARRAY_BUFFER, new Float32Array(o), gl.STATIC_DRAW);
  gl.enableVertexAttribArray(0);
  gl.vertexAttribPointer(0, 4, gl.FLOAT, false, 16, 0);
  gl.bindVertexArray(null);
  waters = { draw: () => { gl.bindVertexArray(v); gl.drawArrays(gl.TRIANGLES, 0, o.length / 4); } };
}

function targetOf(wide, tall) {
  if (target?.wide === wide && target.tall === tall) return target;
  if (target) { [target.colour, target.depth, target.corners].forEach((t) => gl.deleteTexture(t)); [target.cb, target.db].forEach((b) => gl.deleteRenderbuffer(b)); [target.many, target.one, target.dark].forEach((b) => gl.deleteFramebuffer(b)); }
  const many = gl.createFramebuffer(), one = gl.createFramebuffer(), cb = gl.createRenderbuffer(), db = gl.createRenderbuffer(), samples = Math.min(4, gl.getParameter(gl.MAX_SAMPLES));
  gl.bindFramebuffer(gl.FRAMEBUFFER, many);
  gl.bindRenderbuffer(gl.RENDERBUFFER, cb); gl.renderbufferStorageMultisample(gl.RENDERBUFFER, samples, gl.RGBA8, wide, tall); gl.framebufferRenderbuffer(gl.FRAMEBUFFER, gl.COLOR_ATTACHMENT0, gl.RENDERBUFFER, cb);
  gl.bindRenderbuffer(gl.RENDERBUFFER, db); gl.renderbufferStorageMultisample(gl.RENDERBUFFER, samples, gl.DEPTH_COMPONENT32F, wide, tall); gl.framebufferRenderbuffer(gl.FRAMEBUFFER, gl.DEPTH_ATTACHMENT, gl.RENDERBUFFER, db);
  const colour = texture(wide, tall, gl.RGBA8, gl.RGBA, gl.UNSIGNED_BYTE, null, true), depth = texture(wide, tall, gl.DEPTH_COMPONENT32F, gl.DEPTH_COMPONENT, gl.FLOAT, null);
  gl.bindFramebuffer(gl.FRAMEBUFFER, one);
  gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.COLOR_ATTACHMENT0, gl.TEXTURE_2D, colour, 0);
  gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.DEPTH_ATTACHMENT, gl.TEXTURE_2D, depth, 0);
  const dark = gl.createFramebuffer(), corners = texture(wide, tall, gl.R8, gl.RED, gl.UNSIGNED_BYTE, null);
  gl.bindFramebuffer(gl.FRAMEBUFFER, dark);
  gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.COLOR_ATTACHMENT0, gl.TEXTURE_2D, corners, 0);
  gl.bindFramebuffer(gl.FRAMEBUFFER, null);
  return (target = { wide, tall, many, one, dark, cb, db, colour, depth, corners });
}

const highOf = (g, x, z) => { const u = (x - g.at[0]) / g.cell, v = (z - g.at[1]) / g.cell; if (u < 0 || v < 0 || u >= g.wide - 1 || v >= g.deep - 1) return null; const i = Math.floor(u), j = Math.floor(v), p = u - i, q = v - j, k = j * g.wide + i; return (g.h[k] * (1 - p) + g.h[k + 1] * p) * (1 - q) + (g.h[k + g.wide] * (1 - p) + g.h[k + g.wide + 1] * p) * q; };
const ground = (x, z) => highOf(grounds[0], x, z) ?? highOf(grounds[1], x, z) ?? -20;

let walk;
function walkOf() {
  if (!town.parts.walk) return null;
  const t = town.parts.walk.told, starts = part('walk', Uint32Array), highs = part('walkHigh', Int16Array);
  return { ...t, starts, highs };
}
function floors(x, z) {
  const i = Math.floor((x - walk.at[0]) / walk.cell), j = Math.floor((z - walk.at[1]) / walk.cell);
  if (i < 0 || j < 0 || i >= walk.wide || j >= walk.deep) return null;
  const k = j * walk.wide + i;
  return walk.highs.subarray(walk.starts[k], walk.starts[k + 1]);
}
function firm(x, z, from) {
  const f = walk ? floors(x, z) : null;
  if (!f) { const h = ground(x, z); return h > 0.2 && Math.abs(h - from) < 0.75 ? h : null; }
  let best = null;
  for (const v of f) { const h = v / 100; if (Math.abs(h - from) < 0.62 && (best === null || Math.abs(h - from) < Math.abs(best - from))) best = h; }
  if (best !== null && state.leaf < 0.985 && town.plan.gates.some((g) => { const u = x - g.at[0], w = z - g.at[1], a = u * g.outward[0] + w * g.outward[1], s = u * g.outward[1] - w * g.outward[0]; return a > 2.7 && a < 9 && Math.abs(s) < 3; })) return null;
  return best;
}
Object.assign(page, { firm, ground });

function move(by) {
  const k = (...c) => (c.some((x) => state.keys.has(x)) ? 1 : 0), ahead = k('KeyW', 'ArrowUp') - k('KeyS', 'ArrowDown'), aside = k('KeyD') - k('KeyA'), turn = k('ArrowRight') - k('ArrowLeft');
  state.yaw += turn * 85 * by;
  if (!ahead && !aside) return;
  const a = (state.yaw * Math.PI) / 180, s = Math.sin(a), c = Math.cos(a), l = Math.hypot(ahead, aside), quick = k('ShiftLeft', 'ShiftRight') ? 2.4 : 1;
  if (state.flies) { const p = (state.pitch * Math.PI) / 180, v = 40 * by * quick; state.flies[0] += (s * Math.cos(p) * ahead + c * aside) * v; state.flies[2] += (c * Math.cos(p) * ahead - s * aside) * v; state.flies[1] += Math.sin(p) * ahead * v; return; }
  const pace = (3.6 * quick * by) / l, to = [(s * ahead + c * aside) * pace, (c * ahead - s * aside) * pace], cuts = Math.max(1, Math.ceil(Math.hypot(...to) / 0.2));
  for (let n = 0; n < cuts; n++)
    for (const [x, z] of [to, [to[0], 0], [0, to[1]]]) {
      const p = [state.at[0] + x / cuts, state.at[1] + z / cuts], h = firm(...p, state.feet);
      if (h === null) continue;
      state.at = p;
      state.feet = h;
      break;
    }
}
function stand(x, z, yaw, pitch = 2, high = null) {
  let feet = high ?? ground(x, z);
  const f = walk && floors(x, z);
  if (f?.length) feet = [...f].map((v) => v / 100).reduce((a, b) => (Math.abs(b - feet) < Math.abs(a - feet) ? b : a));
  Object.assign(state, { at: [x, z], feet, up: feet, yaw, pitch, flies: null });
}
page.stand = stand;
page.move = move;
page.fly = (x, y, z, yaw, pitch) => Object.assign(state, { flies: [x, y, z], yaw, pitch });

const visible = (m, p, r) => {
  const q = [p[0], p[1], -p[2]];
  for (const [i, s] of [[0, 1], [0, -1], [1, 1], [1, -1], [2, 1]]) {
    const a = m[3] + s * m[i], b = m[7] + s * m[4 + i], c = m[11] + s * m[8 + i], d = m[15] + s * m[12 + i];
    if (a * q[0] + b * q[1] + c * q[2] + d < -r * Math.hypot(a, b, c)) return false;
  }
  return true;
};
const shown = (p) => p.step >= 200 ? state.step >= (town.turning[p.step - 200].gate >= 0 ? 4 : 5) : p.step <= state.step;
const levelOf = (eye, p) => { const d = Math.max(0, Math.hypot(p.mid[0] - eye[0], p.mid[1] - eye[1], p.mid[2] + eye[2]) - p.reach * 0.62); return d < Dists[0] ? Near : d < Dists[1] ? Mid : d < Dists[2] ? Far : Sky; };

function scene(view, eye, set, shade) {
  const S = shade ? 'Shade' : '';
  const n = { triangles: 0, ground: 0, trees: 0, folk: 0, calls: 0 };
  if (!shade) {
    const g = grounds[0], hole = [g.at[0] + 0.01, g.at[1] + 0.01, g.at[0] + (g.wide - 1) * g.cell - 0.01, g.at[1] + (g.deep - 1) * g.cell - 0.01], shows = [state.step >= 1 ? 1 : 0, state.step >= 2 ? 1 : 0, state.step >= 5 ? 1 : 0, state.step >= 3 ? 1 : state.step * 0.25], land = { ...set, view, crowned: maps.woods, woodsAt: [...Woods.at, Woods.cell, 0], holes: maps.holes, holesAt: [...town.parts.holes.told.at, town.parts.holes.told.cell, 0], laid: maps.laid, crops: maps.crops, laidAt: [...town.parts.laid.told.at, town.parts.laid.told.cell, 0], laidWide: [town.parts.laid.told.wide, town.parts.laid.told.deep], shows, grown: state.step >= 1 ? 1 : 0 };
    draws.Land.use({ ...land, ...grounds[0].set, hole: [0, 0, 0, 0] });
    grounds[0].draw();
    draws.Land.use({ ...land, ...grounds[1].set, hole });
    grounds[1].draw();
  } else { draws.ShadeLand.use({ view, holes: maps.holes, holesAt: [...town.parts.holes.told.at, town.parts.holes.told.cell, 0], ...grounds[0].set, grown: state.step >= 1 ? 1 : 0, part: true }); grounds[0].draw(); }
  const p = draws[`${S}Shapes`];
  p.use({ ...set, view, hub: [0, 0, 0], axle: [0, 0, 1], spun: 0, swell: 1, travel: [0, 0, 0], corner: [0, 0, 0], time: state.time, heart: [town.plan.middle[0], town.plan.hold + 1, -town.plan.middle[1]] });
  for (const b of pieces) {
    if (!shown(b) || (b.room && (shade || !set.seen.has(b.room) || (b.seen === 64 && !set.byDay) || (b.seen === 128 && set.byDay))) || !visible(view, b.mid, b.reach)) continue;
    const level = shade ? shade : levelOf(eye, b);
    if (b.room) ;
    else if (b.seen === 16 ? shade || Math.hypot(b.mid[0] - eye[0], b.mid[1] - eye[1], b.mid[2] + eye[2]) > 24 + b.reach : !(b.seen & level)) continue;
    const t = b.step >= 200 ? town.turning[b.step - 200] : null;
    p.more({ corner: b.corner, part: true, ...(t ? posed(t) : {}) });
    gl.bindVertexArray(b.v);
    gl.drawElements(gl.TRIANGLES, b.quads * 6, gl.UNSIGNED_INT, 0);
    n.triangles += b.triangles;
    n.calls++;
    if (t) p.more({ spun: 0, swell: 1, travel: [0, 0, 0], part: true });
  }
  if (shade !== Far) folkDrawn(view, set, shade, n);
  const wood = draws[`${S}Trees`];
  wood.use({ ...set, view, time: state.time, whole: 1, broad: 0, sheet: maps.sheets[0] });
  let sheet = 0, kind = -1;
  const afar = [], fine = shade ? 1 : Math.tan((state.fov * Math.PI) / 360) / 0.6;
  for (const c of cells) {
    if (c.step < 90 ? state.step >= c.step && c.step > 0 : state.step < c.step - 90) continue;
    if (!visible(view, c.mid, c.reach)) continue;
    const d = Math.hypot(c.mid[0] - eye[0], c.mid[1] - eye[1], c.mid[2] + eye[2]), low = Low.has(c.kind);
    if (low && d > (shade === Far ? 0 : 130)) continue;
    const level = shade ? (shade === Mid ? (d < 90 ? 0 : 1) : 2) : low ? (d < 90 ? 0 : 1) : d < InFull || (d * fine < InFull * 0.5 && d < InFull * 1.7) ? 0 : 2, v = c.vaos[level];
    if (level === 2 && !low) { afar.push(c); continue; }
    if (sheet !== c.sheet || kind !== c.kind) { wood.more({ part: true, broad: c.sheet, whole: c.whole, sheet: maps.sheets[c.sheet] }); [sheet, kind] = [c.sheet, c.kind]; }
    gl.bindVertexArray(v.v);
    gl.drawArraysInstanced(gl.TRIANGLES, 0, v.corners, c.many);
    n.trees += (v.corners / 3) * c.many;
    n.calls++;
  }
  const crowd = draws[`${S}Stands`];
  crowd.use({ ...set, view, seer: shade ? [...set.sun, 0] : [...eye, 1], faces: stands.faces, ways: stands.ways, cell: stands.cell, size: [1, 1, 1, 1] });
  kind = -1;
  for (const c of afar) {
    if (kind !== c.kind) crowd.more({ part: true, size: stands.sizes.get((kind = c.kind)) });
    gl.bindVertexArray(c.pictured);
    gl.drawArraysInstanced(gl.TRIANGLES, 0, 6, c.many);
    n.trees += 2 * c.many;
    n.calls++;
  }
  return n;
}

let shadeFor = ['', ''];
function shades(eye, sun) {
  const key = `${state.hour} ${state.step} ${state.leaf.toFixed(2)} ${Math.floor(state.time * 20)}`, high = eye[1] - ground(eye[0], -eye[2]);
  return [[maps.near, high > 60 ? 170 : 72, 10, Mid], [maps.far, Math.abs(eye[0]) > 700 || high > 60 ? 640 : 460, 60, Far]].map(([to, reach, snap, level], k) => {
    let mid = [eye[0], ground(eye[0], -eye[2]), eye[2]];
    if (k === 1) mid = [Math.max(-160, Math.min(200, eye[0])), 30, Math.max(-60, Math.min(60, eye[2]))];
    else { const a = (state.yaw * Math.PI) / 180, ahead = reach * 0.55; mid = [mid[0] + Math.sin(a) * ahead, Math.max(0, high > 60 ? 40 : eye[1] - Eye), mid[2] - Math.cos(a) * ahead]; }
    mid = mid.map((v) => Math.round(v / snap) * snap);
    const view = mul(boxed(reach, 900), looking(mid, sun.map((v) => -v))), now = `${k === 1 ? key.replace(/ [^ ]*$/, '') : key} ${mid} ${reach}`;
    if (now !== shadeFor[k]) {
      shadeFor[k] = now;
      gl.bindFramebuffer(gl.FRAMEBUFFER, to.to);
      gl.viewport(0, 0, to.size, to.size);
      gl.clear(gl.DEPTH_BUFFER_BIT);
      scene(view, eye, { time: state.time, sun }, level);
      gl.bindFramebuffer(gl.FRAMEBUFFER, null);
    }
    return view;
  });
}

function draw() {
  const sharp = page.sharp ?? Math.min(devicePixelRatio || 1, 1.5), wide = Math.round(canvas.clientWidth * sharp), tall = Math.round(canvas.clientHeight * sharp);
  if (canvas.width !== wide || canvas.height !== tall) Object.assign(canvas, { width: wide, height: tall });
  const a = (state.yaw * Math.PI) / 180, p = (state.pitch * Math.PI) / 180, way = [Math.sin(a) * Math.cos(p), Math.sin(p), -Math.cos(a) * Math.cos(p)];
  state.up += (state.feet - state.up) * (Math.abs(state.feet - state.up) > 2 ? 1 : 0.3);
  const eye = state.flies ? [state.flies[0], state.flies[1], -state.flies[2]] : [state.at[0], state.up + Eye, -state.at[1]];
  const hour = Hours[state.hour], sun = unit([hour.sun[0], hour.sun[1], -hour.sun[2]]), near = state.flies && eye[1] - ground(eye[0], -eye[2]) > 40 ? 1.5 : 0.12, far = 14000, fov = (state.fov * Math.PI) / 180, lens = lensOf(fov, wide / tall, near, far), view = mul(lens, looking(eye, way));
  gl.enable(gl.DEPTH_TEST);
  gl.disable(gl.BLEND);
  gl.depthFunc(gl.LEQUAL);
  folkMoved(eye);
  const [shadeNearView, shadeFarView] = shades(eye, sun);
  const rooms = roomsBy(eye), set = { eye, sun, sunColour: hour.colour, skyHigh: hour.high, skyLow: hour.low, glow: hour.glow, bounce: hour.bounce, late: hour.late, shadeNear: maps.near.depth, shadeFar: maps.far.depth, shadeNearView, shadeFarView, lamps: lampsBy(eye), ...rooms.set, seen: rooms.seen }, t = targetOf(wide, tall);
  gl.bindFramebuffer(gl.FRAMEBUFFER, t.many);
  gl.viewport(0, 0, wide, tall);
  gl.clear(gl.DEPTH_BUFFER_BIT | gl.COLOR_BUFFER_BIT);
  page.weight = scene(view, eye, set, 0);
  draws.Sky.use({ ...set, back: turnedBack(view), time: state.time });
  gl.bindVertexArray(null);
  gl.drawArrays(gl.TRIANGLES, 0, 3);
  gl.enable(gl.BLEND);
  gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
  draws.Water.use({ ...set, ...grounds[0].set, view, time: state.time, grown: state.step >= 1 ? 1 : 0 });
  waters.draw();
  if (state.step >= 3) {
    gl.depthMask(false);
    const side = unit(cross(way, [0, 1, 0]));
    draws.Smoke.use({ ...set, view, time: state.time, aside: side, high: cross(side, way) });
    gl.bindVertexArray(smoke.v);
    gl.drawArraysInstanced(gl.TRIANGLES, 0, 72, smoke.many);
    gl.depthMask(true);
  }
  gl.disable(gl.BLEND);
  gl.bindFramebuffer(gl.READ_FRAMEBUFFER, t.many);
  gl.bindFramebuffer(gl.DRAW_FRAMEBUFFER, t.one);
  gl.blitFramebuffer(0, 0, wide, tall, 0, 0, wide, tall, gl.COLOR_BUFFER_BIT, gl.NEAREST);
  gl.blitFramebuffer(0, 0, wide, tall, 0, 0, wide, tall, gl.DEPTH_BUFFER_BIT, gl.NEAREST);
  gl.disable(gl.DEPTH_TEST);
  gl.bindVertexArray(null);
  const last = { depth: t.depth, lens: [Math.tan(fov / 2) * (wide / tall), Math.tan(fov / 2), lens[14], lens[10]], size: [wide, tall] };
  gl.bindFramebuffer(gl.FRAMEBUFFER, t.dark);
  draws.Corners.use(last);
  gl.drawArrays(gl.TRIANGLES, 0, 3);
  gl.bindFramebuffer(gl.FRAMEBUFFER, null);
  gl.viewport(0, 0, wide, tall);
  draws.Last.use({ ...last, picture: t.colour, corners: t.corners });
  gl.drawArrays(gl.TRIANGLES, 0, 3);
}
page.draw = draw;

function tools() {
  $('places').querySelector('h1').textContent = town.plan.name;
  $('told').textContent = town.plan.line;
  for (const p of town.more.places) {
    const b = document.createElement('button');
    b.textContent = p.name;
    b.onclick = () => { page.see(p.name); canvas.focus(); };
    $('places').append(b);
  }
  page.see = (name) => { const p = town.more.places.find((x) => x.name === name); if (p.fly) page.fly(...p.at, p.yaw, p.pitch); else stand(p.at[0], p.at[2], p.yaw, p.pitch, p.at[1]); state.hour = p.hour ?? state.hour; state.fov = p.fov ?? 62; told(); };
  const told = () => { $('hour').textContent = `${Hours[state.hour].name} (T turns the hour)`; $('bridges').textContent = `${state.up2 ? 'Let the drawbridges down' : 'Draw the bridges up'} (B)`; };
  page.told = told;
  $('hour').onclick = () => { state.hour = (state.hour + 1) % Hours.length; told(); };
  $('bridges').onclick = () => { state.up2 = !state.up2; if (page.still) state.leaf = state.up2 ? 0 : 1; told(); };
  $('hide').onclick = () => hide();
  $('step').oninput = (e) => { state.step = Number(e.target.value); $('told').textContent = town.more.steps[state.step]; };
  for (const id of ['places', 'tools', 'told', 'keys']) $(id).hidden = false;
  told();
}
const hide = () => { for (const id of ['places', 'tools', 'told', 'keys']) $(id).hidden = !$(id).hidden; canvas.focus(); };
page.hide = hide;

async function begin() {
  if (!gl) throw new Error('it needs WebGL 2, which this browser does not have');
  gl.getExtension('EXT_color_buffer_float');
  [town, raw] = await fetched();
  page.town = town;
  grounds = [groundOf('before', part('before', Int16Array), part('after', Int16Array)), groundOf('land', part('land', Int16Array), part('land', Int16Array))];
  walk = walkOf();
  shapesOf();
  treeShapes();
  treesOf();
  watersOf();
  folkOf();
  const l = town.parts.laid.told;
  const h = town.parts.holes.told;
  maps = { woods: woodsOf(), crops: texture(town.parts.laid.told.wide, town.parts.laid.told.deep, gl.RGBA8, gl.RGBA, gl.UNSIGNED_BYTE, part('crops', Uint8Array), true), sheets: [sheetOf('sheetForest'), sheetOf('sheetDowns')], holes: texture(h.wide, h.deep, gl.R8, gl.RED, gl.UNSIGNED_BYTE, part('holes', Uint8Array)), laid: texture(l.wide, l.deep, gl.RGBA8, gl.RGBA, gl.UNSIGNED_BYTE, part('laid', Uint8Array), true), near: shadeMap(2048), far: shadeMap(4096) };
  draws = Object.fromEntries(Object.entries(looks.All).map(([k, v]) => [k, program(v)]));
  portraits();
  tools();
  page.see(town.more.places[0].name);
  $('wait').remove();
  page.ready = true;
  if (!page.still) requestAnimationFrame(frame);
}
let last = 0;
function frame(now) {
  const by = Math.min(0.1, (now - last) / 1000);
  last = now;
  state.time += by;
  state.leaf = Math.max(0, Math.min(1, state.leaf + (state.up2 ? -by / 6 : by / 4)));
  if (!page.still) { move(by); draw(); }
  requestAnimationFrame(frame);
}
let held = null;
canvas.onpointerdown = (e) => { canvas.setPointerCapture(e.pointerId); held = [e.clientX, e.clientY]; };
canvas.onpointermove = (e) => { if (!held) return; state.yaw -= (e.clientX - held[0]) * 0.2; state.pitch = Math.max(-88, Math.min(88, state.pitch + (e.clientY - held[1]) * 0.18)); held = [e.clientX, e.clientY]; };
canvas.onpointerup = canvas.onpointercancel = () => { held = null; };
addEventListener('keydown', (e) => {
  if (/INPUT/.test(e.target.tagName)) return;
  state.keys.add(e.code);
  if (e.code.startsWith('Arrow') || e.code === 'Space') e.preventDefault();
  if (e.code === 'KeyT') $('hour').click();
  if (e.code === 'KeyB') $('bridges').click();
  if (e.code === 'KeyH') hide();
});
addEventListener('keyup', (e) => state.keys.delete(e.code));
addEventListener('blur', () => state.keys.clear());
page.still = new URLSearchParams(location.search).has('still');
begin().catch((e) => { page.wrong = e.message; $('wait').textContent = `The page could not start: ${e.message}`; console.error(e); });
