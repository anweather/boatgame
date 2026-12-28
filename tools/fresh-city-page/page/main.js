// The fresh city's page: fetches what each step made (city.json, city.bin), lays it on the land, and lets one walk in it or look from above while a slider takes the city from bare hills to a day's life.
import * as looks from './looks.js';

const $ = (id) => document.getElementById(id), canvas = $('view'), gl = canvas.getContext('webgl2', { antialias: true });
const state = { step: 8, shown: 8, walks: false, at: [0, 0], up: 0, yaw: 0, pitch: -0.4, far: 330, over: [0, 0, 8], keys: new Set(), late: 0, time: 0, plays: false };
window.page = { ready: false, state };
const Names = ['The hills as made', 'Worn by water', 'The land read', 'Districts', 'Main ways', 'People level the ground', 'Side streets', 'Houses', 'Work and life'];

const mul = (a, b) => { const o = new Float32Array(16); for (let c = 0; c < 4; c++) for (let r = 0; r < 4; r++) for (let k = 0; k < 4; k++) o[c * 4 + r] += a[k * 4 + r] * b[c * 4 + k]; return o; };
const lens = (fov, wide, near, far) => { const f = 1 / Math.tan(fov / 2); return new Float32Array([f / wide, 0, 0, 0, 0, f, 0, 0, 0, 0, (far + near) / (near - far), -1, 0, 0, (2 * far * near) / (near - far), 0]); };
const unit = (v) => { const l = Math.hypot(...v); return v.map((x) => x / l); };
const cross = (a, b) => [a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0]];
const dot = (a, b) => a[0] * b[0] + a[1] * b[1] + a[2] * b[2];
const looking = (eye, way) => { const z = unit(way.map((x) => -x)), x = unit(cross([0, 1, 0], z)), y = cross(z, x); return new Float32Array([x[0], y[0], z[0], 0, x[1], y[1], z[1], 0, x[2], y[2], z[2], 0, -dot(x, eye), -dot(y, eye), -dot(z, eye), 1]); };
const box = (wide, deep) => new Float32Array([1 / wide, 0, 0, 0, 0, 1 / wide, 0, 0, 0, 0, -1 / deep, 0, 0, 0, 0, 1]);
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
    if (!gl.getShaderParameter(s, gl.COMPILE_STATUS)) throw new Error(gl.getShaderInfoLog(s));
    gl.attachShader(p, s);
  }
  gl.linkProgram(p);
  if (!gl.getProgramParameter(p, gl.LINK_STATUS)) throw new Error(gl.getProgramInfoLog(p));
  const at = {};
  for (let k = 0; k < gl.getProgramParameter(p, gl.ACTIVE_UNIFORMS); k++) {
    const u = gl.getActiveUniform(p, k);
    at[u.name.replace('[0]', '')] = { where: gl.getUniformLocation(p, u.name), type: u.type };
  }
  const set = (values) => {
    let unit = 0;
    for (const [name, u] of Object.entries(at)) {
      const v = values[name];
      if (v === undefined) throw new Error(`${name} not given`);
      if (u.type === gl.SAMPLER_2D || u.type === gl.SAMPLER_2D_SHADOW) {
        gl.activeTexture(gl.TEXTURE0 + unit);
        gl.bindTexture(gl.TEXTURE_2D, v);
        gl.uniform1i(u.where, unit++);
      } else if (u.type === gl.FLOAT) gl.uniform1f(u.where, v);
      else if (u.type === gl.INT) gl.uniform1i(u.where, v);
      else if (u.type === gl.FLOAT_VEC2) gl.uniform2fv(u.where, v);
      else if (u.type === gl.FLOAT_VEC3) gl.uniform3fv(u.where, v);
      else if (u.type === gl.FLOAT_VEC4) gl.uniform4fv(u.where, v);
      else gl.uniformMatrix4fv(u.where, false, v);
    }
  };
  return { use: (values) => { gl.useProgram(p); set(values); } };
}

const picture = (wide, tall, inner, format, type, data) => {
  const t = gl.createTexture();
  gl.bindTexture(gl.TEXTURE_2D, t);
  gl.texImage2D(gl.TEXTURE_2D, 0, inner, wide, tall, 0, format, type, data);
  for (const k of [gl.TEXTURE_MIN_FILTER, gl.TEXTURE_MAG_FILTER]) gl.texParameteri(gl.TEXTURE_2D, k, gl.NEAREST);
  for (const k of [gl.TEXTURE_WRAP_S, gl.TEXTURE_WRAP_T]) gl.texParameteri(gl.TEXTURE_2D, k, gl.CLAMP_TO_EDGE);
  return t;
};
const grid = (wide) => {
  const i = new Uint32Array((wide - 1) * (wide - 1) * 6);
  let k = 0;
  for (let y = 0; y < wide - 1; y++) for (let x = 0; x < wide - 1; x++) { const a = y * wide + x; i[k++] = a; i[k++] = a + 1; i[k++] = a + wide; i[k++] = a + wide; i[k++] = a + 1; i[k++] = a + wide + 1; }
  const v = gl.createVertexArray(), b = gl.createBuffer();
  gl.bindVertexArray(v);
  gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, b);
  gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, i, gl.STATIC_DRAW);
  gl.bindVertexArray(null);
  return { draw: () => { gl.bindVertexArray(v); gl.drawElements(gl.TRIANGLES, k, gl.UNSIGNED_INT, 0); } };
};
const strips = (corners) => {
  const v = gl.createVertexArray();
  gl.bindVertexArray(v);
  gl.bindBuffer(gl.ARRAY_BUFFER, gl.createBuffer());
  gl.bufferData(gl.ARRAY_BUFFER, new Float32Array(corners), gl.STATIC_DRAW);
  gl.enableVertexAttribArray(0);
  gl.vertexAttribPointer(0, 4, gl.FLOAT, false, 24, 0);
  gl.enableVertexAttribArray(1);
  gl.vertexAttribPointer(1, 2, gl.FLOAT, false, 24, 16);
  gl.bindVertexArray(null);
  const n = corners.length / 6;
  return { draw: () => { if (n) { gl.bindVertexArray(v); gl.drawArrays(gl.TRIANGLES, 0, n); } } };
};
const solids = (bytes, n) => {
  const v = gl.createVertexArray();
  gl.bindVertexArray(v);
  gl.bindBuffer(gl.ARRAY_BUFFER, gl.createBuffer());
  gl.bufferData(gl.ARRAY_BUFFER, bytes, gl.STATIC_DRAW);
  gl.enableVertexAttribArray(0);
  gl.vertexAttribPointer(0, 4, gl.SHORT, false, 16, 0);
  gl.enableVertexAttribArray(1);
  gl.vertexAttribPointer(1, 4, gl.BYTE, false, 16, 8);
  gl.enableVertexAttribArray(2);
  gl.vertexAttribPointer(2, 4, gl.UNSIGNED_BYTE, true, 16, 12);
  gl.bindVertexArray(null);
  return { draw: () => { gl.bindVertexArray(v); gl.drawArrays(gl.TRIANGLES, 0, n); } };
};

let city, draws, far, near, tall, stages, streets, streams, sea, bodies, shadeTo, told, shadeFor = '', paints;

function ribbon(line, half, more = () => 0) {
  const o = [];
  let along = 0;
  for (let k = 1; k < line.length; k++) {
    const side = (j) => { const a = line[Math.max(0, j - 1)], b = line[Math.min(line.length - 1, j + 1)], l = Math.hypot(b[0] - a[0], b[1] - a[1]) || 1; return [(b[1] - a[1]) / l, -(b[0] - a[0]) / l]; };
    const a = line[k - 1], b = line[k], l = Math.hypot(b[0] - a[0], b[1] - a[1]), cuts = Math.max(1, Math.round(l)), sa = side(k - 1), sb = side(k), wide = typeof half === 'number' ? [half, half] : [half[k - 1], half[k]], across = Math.max(2, Math.round(wide[0] * 2));
    const spot = (t, u) => { const h = wide[0] + (wide[1] - wide[0]) * t, s = [sa[0] + (sb[0] - sa[0]) * t, sa[1] + (sb[1] - sa[1]) * t]; return [a[0] + (b[0] - a[0]) * t + s[0] * h * u, a[1] + (b[1] - a[1]) * t + s[1] * h * u, more(k, t), 0, h * u, along + l * t]; };
    for (let i = 0; i < cuts; i++) for (let j = 0; j < across; j++) {
      const t0 = i / cuts, t1 = (i + 1) / cuts, u0 = (j / across) * 2 - 1, u1 = ((j + 1) / across) * 2 - 1;
      o.push(...spot(t0, u0), ...spot(t1, u0), ...spot(t0, u1), ...spot(t0, u1), ...spot(t1, u0), ...spot(t1, u1));
    }
    along += l;
  }
  return o;
}
const disc = (at, r) => {
  const o = [];
  for (let ring = 0; ring < r; ring += 1.5) for (let k = 0; k < 48; k++) {
    const p = (q, a) => { const x = Math.cos((a * Math.PI) / 24) * q, y = Math.sin((a * Math.PI) / 24) * q; return [at[0] + x, at[1] + y, 0, 0, x, y]; }, r1 = Math.min(r, ring + 1.5);
    o.push(...p(ring, k), ...p(r1, k), ...p(ring, k + 1), ...p(ring, k + 1), ...p(r1, k), ...p(r1, k + 1));
  }
  return o;
};
const boards = (from, to, wide, y, thick, low) => {
  const o = [], l = Math.hypot(to[0] - from[0], to[1] - from[1]), d = [(to[0] - from[0]) / l, (to[1] - from[1]) / l], s = [d[1], -d[0]];
  const block = (a, b, u0, u1, y0, y1) => {
    const p = (t, u, h) => [from[0] + d[0] * t + s[0] * u, h, from[1] + d[1] * t + s[1] * u];
    for (const [q, n] of [[[p(a, u0, y1), p(b, u0, y1), p(a, u1, y1), p(b, u1, y1)], [0, 1, 0]], [[p(a, u0, y0), p(b, u0, y0), p(a, u0, y1), p(b, u0, y1)], [-s[0], 0, -s[1]]], [[p(a, u1, y0), p(b, u1, y0), p(a, u1, y1), p(b, u1, y1)], [s[0], 0, s[1]]], [[p(b, u0, y0), p(b, u1, y0), p(b, u0, y1), p(b, u1, y1)], [d[0], 0, d[1]]]]) for (const k of [0, 1, 2, 2, 1, 3]) o.push([q[k], n]);
  };
  for (let t = 0; t < l; t += 0.5) block(t, Math.min(l, t + 0.46), -wide / 2, wide / 2, y - thick, y);
  for (let t = 1; t < l && low !== undefined; t += 5) for (const u of [-wide / 2, wide / 2 - 0.3]) block(t, t + 0.3, u, u + 0.3, low, y + 0.7);
  const bytes = new DataView(new ArrayBuffer(o.length * 16));
  o.forEach(([p, n], k) => {
    p.forEach((v, j) => bytes.setInt16(k * 16 + j * 2, Math.round(v * 100), true));
    n.forEach((v, j) => bytes.setInt8(k * 16 + 8 + j, Math.round(v * 127)));
    bytes.setInt8(k * 16 + 11, 4);
    [122, 100, 74, 255].forEach((v, j) => bytes.setUint8(k * 16 + 12 + j, v));
  });
  return solids(bytes, o.length);
};

async function begin() {
  city = await (await fetch('city.json')).json();
  $('wait').textContent = 'Laying the city.';
  const raw = await new Response((await fetch('city.bin')).body.pipeThrough(new DecompressionStream('deflate-raw'))).arrayBuffer(), [mx, my] = city.middle, P = city.parts, here = (p) => [p[0] - mx, p[1] - my, ...p.slice(2)];
  const heights = (name) => Float32Array.from(new Int16Array(raw, P[name].from, P[name].wide ** 2), (v) => v / 100);
  gl.getExtension('EXT_color_buffer_float');
  const line = (wide, data) => picture(wide, wide, gl.R32F, gl.RED, gl.FLOAT, data);
  far = { wide: P.hills.wide, metre: P.hills.cell, corner: here(P.hills.at), hills: heights('hills'), worn: heights('worn') };
  far.pictures = [line(far.wide, far.hills), line(far.wide, far.worn)];
  near = { wide: P.ground.wide, metre: P.ground.cell, corner: here(P.ground.at) };
  const nearer = (h) => {
    const o = new Float32Array(near.wide ** 2);
    for (let c = 0; c < o.length; c++) {
      const x = (near.corner[0] + (c % near.wide) * near.metre - far.corner[0]) / far.metre, y = (near.corner[1] + Math.floor(c / near.wide) * near.metre - far.corner[1]) / far.metre, i = Math.max(0, Math.min(far.wide - 2, Math.floor(x))), j = Math.max(0, Math.min(far.wide - 2, Math.floor(y))), u = Math.min(1, Math.max(0, x - i)), v = Math.min(1, Math.max(0, y - j)), k = j * far.wide + i;
      o[c] = (h[k] * (1 - u) + h[k + 1] * u) * (1 - v) + (h[k + far.wide] * (1 - u) + h[k + far.wide + 1] * u) * v;
    }
    return o;
  };
  tall = [nearer(far.hills), nearer(far.worn), heights('levelled'), heights('ground6'), heights('ground')];
  stages = tall.map((h) => line(near.wide, h));
  far.grid = grid(far.wide);
  near.grid = grid(near.wide);
  told = picture(P.maps.wide, P.maps.wide, gl.RGBA8, gl.RGBA, gl.UNSIGNED_BYTE, new Uint8Array(raw, P.maps.from, P.maps.bytes));
  paints = new Float32Array(30);
  city.districts.forEach((d, k) => paints.set(d.paint, k * 3));
  const inNear = (p) => Math.abs(p[0]) < city.half - 2 && Math.abs(p[1]) < city.half - 2;
  streets = [4, 5, 6].map((step) => ({ step, strip: strips([...city.ways.filter((w) => w.step === step).flatMap((w) => ribbon(w.line.map((p) => here([p[0], p[1]])).filter(inNear), w.half)), ...(step === 5 ? city.courts.flatMap((c) => disc(here(c.at), c.radius)) : [])]) }));
  streams = strips(city.streams.flatMap((s) => { const l = s.map(here); return ribbon(l, s.map((p) => p[3] + 0.4), (k, t) => l[k - 1][2] + (l[k][2] - l[k - 1][2]) * t); }));
  const S = 6000, cuts = 24, wet = [];
  for (let j = -cuts; j < cuts; j++) for (let i = -cuts; i < cuts; i++) for (const [a, b] of [[0, 0], [1, 0], [0, 1], [0, 1], [1, 0], [1, 1]]) { const f = (v) => Math.sign(v) * (Math.abs(v) / cuts) ** 2 * S; wet.push(f(i + a), f(j + b), 0, 0, 0, 0); }
  sea = strips(wet);
  const solid = (name) => solids(new Uint8Array(raw, P[name].from, P[name].bytes), P[name].corners);
  const quayFrom = here(city.shore), quayTo = here(city.quayEnd), ways = here(city.seaward.map((v, k) => v + city.middle[k]));
  bodies = [
    { from: 5, until: 6, mesh: solid('walls5') }, { from: 6, until: 7, mesh: solid('walls6') }, { from: 7, mesh: solid('walls') }, { from: 7, mesh: solid('houses'), high: 14 }, { from: 8, mesh: solid('squares'), high: 9 }, { from: 8, mesh: solid('things'), high: 4 },
    { from: 8, mesh: solid('people10'), high: 2.2, noon: true }, { from: 8, mesh: solid('people18'), high: 2.2, evening: true },
    { from: 5, mesh: boards([quayFrom[0] + ways[0] * 0.5, quayFrom[1] + ways[1] * 0.5], quayTo, 7, 1.7, 0.25, -5), high: 6 }, ...city.bridges.map(([a, b, y]) => ({ from: 4, mesh: boards(here(a), here(b), 6.4, y + 0.08, 0.4), high: 3 })),
  ];
  draws = Object.fromEntries(Object.entries(looks.All).map(([k, v]) => [k, program(v)]));
  shadeTo = { size: 2048, to: gl.createFramebuffer(), depth: gl.createTexture() };
  gl.bindTexture(gl.TEXTURE_2D, shadeTo.depth);
  gl.texStorage2D(gl.TEXTURE_2D, 1, gl.DEPTH_COMPONENT24, 2048, 2048);
  for (const [k, v] of [[gl.TEXTURE_COMPARE_MODE, gl.COMPARE_REF_TO_TEXTURE], [gl.TEXTURE_COMPARE_FUNC, gl.LEQUAL], [gl.TEXTURE_MIN_FILTER, gl.LINEAR], [gl.TEXTURE_MAG_FILTER, gl.LINEAR], [gl.TEXTURE_WRAP_S, gl.CLAMP_TO_EDGE], [gl.TEXTURE_WRAP_T, gl.CLAMP_TO_EDGE]]) gl.texParameteri(gl.TEXTURE_2D, k, v);
  gl.bindFramebuffer(gl.FRAMEBUFFER, shadeTo.to);
  gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.DEPTH_ATTACHMENT, gl.TEXTURE_2D, shadeTo.depth, 0);
  gl.drawBuffers([gl.NONE]);
  gl.bindFramebuffer(gl.FRAMEBUFFER, null);
  Views.forEach(([name, go]) => {
    const b = document.createElement('button');
    b.textContent = name;
    b.onclick = () => { go(here); canvas.focus(); };
    $('views').append(b);
  });
  window.page.seen = (name) => Views.find(([n]) => n === name)[1](here);
  Views[0][1](here);
  for (const id of ['grow', 'tools', 'keys']) $(id).hidden = false;
  $('wait').remove();
  told2(8);
  window.page.ready = true;
  requestAnimationFrame(frame);
}

const stood = (at, to) => { Object.assign(state, { walks: true, up: -99, at: [...at], yaw: Math.atan2(to[0] - at[0], to[1] - at[1]), pitch: 0.02 }); $('go').hidden = false; };
const Views = [
  ['From above', (h) => { const m = h(city.market); Object.assign(state, { walks: false, far: 330, yaw: Math.atan2(-city.seaward[0], -city.seaward[1]), pitch: -0.62, over: [m[0], m[1], 8] }); $('go').hidden = true; }],
  ['From a boat', (h) => { const q = h(city.shore), s = city.seaward; stood([q[0] + s[0] * 230, q[1] + s[1] * 230], h(city.market)); }],
  ['The landing', (h) => { const q = h(city.shore), s = city.seaward; stood([q[0] + s[0] * 9, q[1] + s[1] * 9], [q[0] - s[0] * 60, q[1] - s[1] * 60]); }],
  ['The market', (h) => { const m = h(city.market), q = h(city.shore), l = Math.hypot(q[0] - m[0], q[1] - m[1]), at = (r) => [m[0] + ((q[0] - m[0]) / l) * r, m[1] + ((q[1] - m[1]) / l) * r]; stood(at(8.6), at(-12)); }],
  ['The hall', (h) => { const w = city.ways.find((x) => x.name === 'Hall Street').line, a = h(w[Math.floor(w.length * 0.45)]), b = h(w[w.length - 1]); stood(a, b); }],
];

const ground = (x, y, h = tall[stageOf(state.shown)[1]]) => {
  const u = (x - near.corner[0]) / near.metre, v = (y - near.corner[1]) / near.metre;
  if (u < 0 || v < 0 || u >= near.wide - 1 || v >= near.wide - 1) {
    const a = (x - far.corner[0]) / far.metre, b = (y - far.corner[1]) / far.metre, k = Math.max(0, Math.min(far.wide - 1, Math.round(b))) * far.wide + Math.max(0, Math.min(far.wide - 1, Math.round(a)));
    return far.worn[k];
  }
  const i = Math.floor(u), j = Math.floor(v), p = u - i, q = v - j, k = j * near.wide + i;
  return (h[k] * (1 - p) + h[k + 1] * p) * (1 - q) + (h[k + near.wide] * (1 - p) + h[k + near.wide + 1] * p) * q;
};
const stageOf = (t) => (t <= 1 ? [0, 1, t] : t <= 4 ? [1, 1, 0] : t <= 5 ? [1, 2, t - 4] : t <= 6 ? [2, 3, t - 5] : [3, 4, Math.min(1, t - 6)]);

function firm(x, y) {
  const [mx, my] = city.middle;
  let h = ground(x, y);
  const s = [city.shore[0] - mx, city.shore[1] - my], e = [city.quayEnd[0] - mx, city.quayEnd[1] - my], on = (a, b, half) => { const l = Math.hypot(b[0] - a[0], b[1] - a[1]), t = ((x - a[0]) * (b[0] - a[0]) + (y - a[1]) * (b[1] - a[1])) / l, u = ((x - a[0]) * (b[1] - a[1]) - (y - a[1]) * (b[0] - a[0])) / l; return t > -3 && t < l && Math.abs(u) < half; };
  if (on(s, e, 3.4)) h = Math.max(h, 1.7);
  if (state.step >= 4) for (const [a, b, up] of city.bridges) if (on([a[0] - mx, a[1] - my], [b[0] - mx, b[1] - my], 3)) h = Math.max(h, up);
  return h;
}
function barred(x, y) {
  if (state.step < 7) return false;
  const [mx, my] = city.middle;
  return city.boxes.some(([a, b, fx, fy, w, d], k) => { const u = x + mx - a, v = y + my - b; return Math.abs(u * fx + v * fy) < d / 2 + 0.35 && Math.abs(u * fy - v * fx) < w / 2 + 0.35; });
}
function move(by) {
  const k = (...c) => (c.some((x) => state.keys.has(x)) ? 1 : 0), ahead = k('KeyW', 'ArrowUp', 'go') - k('KeyS', 'ArrowDown'), aside = k('KeyD', 'ArrowRight') - k('KeyA', 'ArrowLeft');
  if (!ahead && !aside) return;
  const pace = (state.walks ? 3.4 : state.far * 0.5) * (k('ShiftLeft', 'ShiftRight') ? 2.6 : 1) * by, s = Math.sin(state.yaw), c = Math.cos(state.yaw), to = [(s * ahead + c * aside) * pace, (c * ahead - s * aside) * pace];
  if (!state.walks) { state.over[0] += to[0]; state.over[1] += to[1]; return; }
  const was = barred(...state.at), sea1 = firm(...state.at) < -0.6;
  for (const [x, y] of [to, [to[0], 0], [0, to[1]]]) {
    const n = [state.at[0] + x, state.at[1] + y], up = firm(...n);
    if (barred(...n) && !was || !sea1 && (up < -0.6 || up - firm(...state.at) > 0.9 + Math.hypot(x, y))) continue;
    state.at = n;
    return;
  }
}

function told2(step) {
  state.step = step;
  $('step').value = step;
  $('name').textContent = `${step ? `${step}. ` : ''}${Names[step]}`;
  $('said').textContent = step ? city.said[step] : 'A chalk island before the water.';
  $('map').value = step === 2 ? '1' : step === 3 || step === 4 ? '3' : '0';
  [...$('marks').children].forEach((l, k) => l.classList.toggle('on', k === step));
  $('whys').replaceChildren(...(step === 3 ? city.districts.map((d) => [d.kind, d.why, d.paint]) : step === 4 ? city.ways.filter((w) => w.step === 4).map((w) => [w.name, w.why]) : []).map(([name, why, paint]) => {
    const l = document.createElement('li'), b = document.createElement('b');
    b.textContent = name;
    if (paint) b.style.borderBottom = `3px solid rgb(${paint.map((v) => Math.round(v * 255))})`;
    l.append(b, ` ${why}`);
    return l;
  }));
  $('whys').hidden = step !== 3 && step !== 4;
  labelled();
}
let labels = [];
function labelled() {
  $('labels').replaceChildren();
  const [mx, my] = city.middle, add = (text, at, high, small, within) => { const d = document.createElement('div'); d.textContent = text; if (small) d.className = 'small'; $('labels').append(d); labels.push({ d, at: [at[0] - mx, at[1] - my], high, within }); };
  labels = [];
  if (state.step === 3) for (const d of city.districts) add(d.kind, d.at, 6);
  if (state.step === 4) for (const w of city.ways.filter((x) => x.step === 4)) add(w.name, w.line[w.line.length >> 1], 4);
  if (state.step === 6) for (const c of city.corners) add(c.why, c.at, 3, true, 170);
  if (state.step === 5) for (const c of city.courts) add(c.name, c.at, 4);
}
function placed(all, eye, wide, high) {
  for (const l of labels) {
    const y = ground(...l.at) + l.high, p = [l.at[0], y, -l.at[1]], v = [0, 1, 2, 3].map((r) => all[r] * p[0] + all[4 + r] * p[1] + all[8 + r] * p[2] + all[12 + r]), away = Math.hypot(p[0] - eye[0], p[1] - eye[1], p[2] - eye[2]);
    const seen = v[3] > 0 && Math.abs(v[0] / v[3]) < 1 && Math.abs(v[1] / v[3]) < 1 && (!l.within || away < Math.max(l.within, state.walks ? 0 : state.far * 1.7));
    l.d.style.display = seen ? '' : 'none';
    if (seen) l.d.style.transform = `translate(${((v[0] / v[3]) * 0.5 + 0.5) * wide}px,${(0.5 - (v[1] / v[3]) * 0.5) * high}px) translate(-50%,-100%)`;
  }
}

const Sharp = Math.min(devicePixelRatio || 1, 1.75);
function draw() {
  const wide = canvas.clientWidth, high = canvas.clientHeight;
  if (canvas.width !== Math.round(wide * Sharp) || canvas.height !== Math.round(high * Sharp)) Object.assign(canvas, { width: Math.round(wide * Sharp), height: Math.round(high * Sharp) });
  const t = state.shown, [a, b, mixes] = stageOf(t), way = [Math.sin(state.yaw) * Math.cos(state.pitch), Math.sin(state.pitch), -Math.cos(state.yaw) * Math.cos(state.pitch)];
  let eye;
  if (state.walks) {
    const f = Math.max(firm(...state.at), 0.35);
    state.up += (f - state.up) * (Math.abs(f - state.up) > 4 ? 1 : 0.25);
    eye = [state.at[0], state.up + 1.65, -state.at[1]];
  } else {
    eye = [state.over[0] - way[0] * state.far, state.over[2] - way[1] * state.far, -state.over[1] - way[2] * state.far];
    eye[1] = Math.max(eye[1], Math.max(0, ground(eye[0], -eye[2])) + 3);
  }
  const all = mul(lens(1.05, wide / high, state.walks ? 0.15 : 2, 9000), looking(eye, way)), sun = unit(state.late ? [-0.78, 0.17, 0.42] : [-0.55, 0.68, 0.46]), over = state.walks ? [state.at[0], state.at[1]] : [state.over[0], state.over[1]], round = state.walks ? 130 : Math.min(340, Math.max(150, state.far * 0.8));
  const mid = [Math.round(over[0] / 8) * 8, 5, -Math.round(over[1] / 8) * 8], shadeView = mul(box(round, 500), looking(mid, sun.map((v) => -v))), common = { eye, sun, late: state.late, shade: shadeTo.depth, shadeView };
  const nearLand = { before: stages[a], after: stages[b], mixes, metre: near.metre, wide: near.wide, corner: near.corner }, farLand = { before: far.pictures[0], after: far.pictures[1], mixes: Math.min(1, t), metre: far.metre, wide: far.wide, corner: far.corner };
  const standing = bodies.map((o) => ({ o, up: Math.min(1, Math.max(0, t - o.from + 1)) * (o.until && t > o.until - 0.5 ? 0 : 1) })).filter(({ o, up }) => up > 0.01 && !(o.noon && state.late) && !(o.evening && !state.late));
  const key = `${mid} ${round} ${t.toFixed(3)} ${state.late}`;
  gl.enable(gl.DEPTH_TEST);
  gl.disable(gl.BLEND);
  if (key !== shadeFor) {
    shadeFor = key;
    gl.bindFramebuffer(gl.FRAMEBUFFER, shadeTo.to);
    gl.viewport(0, 0, 2048, 2048);
    gl.clear(gl.DEPTH_BUFFER_BIT);
    draws.ShadeLand.use({ ...nearLand, view: shadeView });
    near.grid.draw();
    for (const { o, up } of standing) { draws.ShadeShapes.use({ view: shadeView, sunk: (1 - up) * (o.high ?? 4) }); o.mesh.draw(); }
    gl.bindFramebuffer(gl.FRAMEBUFFER, null);
  }
  gl.viewport(0, 0, canvas.width, canvas.height);
  gl.clear(gl.DEPTH_BUFFER_BIT | gl.COLOR_BUFFER_BIT);
  const map = Number($('map').value), land = { ...common, view: all, told, toldAt: [...far.corner, far.metre, far.wide], map, chosen: -1, paints };
  draws.Land.use({ ...land, ...nearLand, hole: [0, 0, 0, 0] });
  near.grid.draw();
  const h = city.half - 1;
  draws.Land.use({ ...land, ...farLand, hole: [-h, -h, h, h] });
  far.grid.draw();
  streets.forEach((s, k) => {
    const shown = Math.min(1, Math.max(0, t - s.step + 1));
    if (shown <= 0.01) return;
    draws.Street.use({ ...common, ...nearLand, view: all, lift: 0.07 + k * 0.012, shown });
    gl.enable(gl.POLYGON_OFFSET_FILL);
    gl.polygonOffset(-1 - k, -2 - k);
    s.strip.draw();
    gl.disable(gl.POLYGON_OFFSET_FILL);
  });
  for (const { o, up } of standing) { draws.Shapes.use({ ...common, view: all, sunk: (1 - up) * (o.high ?? 4) }); o.mesh.draw(); }
  draws.Sky.use({ ...common, back: turnedBack(all) });
  gl.depthFunc(gl.LEQUAL);
  gl.bindVertexArray(null);
  gl.drawArrays(gl.TRIANGLES, 0, 3);
  gl.enable(gl.BLEND);
  gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
  if (t > 0.6) { draws.Water.use({ ...common, ...farLand, view: all, time: state.time, sea: 0 }); streams.draw(); }
  draws.Water.use({ ...common, ...farLand, view: all, time: state.time, sea: 1 });
  sea.draw();
  placed(all, eye, wide, high);
}
Object.assign(window.page, { draw, firm, barred, city: () => city });

let last = 0;
function frame(now) {
  const by = Math.min(0.1, (now - last) / 1000);
  last = now;
  state.time += by;
  const pace = by * (state.plays ? 0.55 : 1.6);
  state.shown = Math.abs(state.step - state.shown) <= pace ? state.step : state.shown + Math.sign(state.step - state.shown) * pace;
  if (state.plays && state.shown === state.step) {
    state.rest = (state.rest ?? 0) + by;
    if (state.step === 8) { state.plays = false; $('play').textContent = 'Watch it grow'; } else if (state.rest > 2.2) { state.rest = 0; told2(state.step + 1); }
  }
  move(by);
  draw();
  requestAnimationFrame(frame);
}

$('step').oninput = (e) => { state.plays = false; $('play').textContent = 'Watch it grow'; told2(Number(e.target.value)); };
[...$('marks').children].forEach((l, k) => { l.onclick = () => { state.plays = false; told2(k); }; });
$('play').onclick = () => {
  state.plays = !state.plays;
  $('play').textContent = state.plays ? 'Stop' : 'Watch it grow';
  if (!state.plays) return;
  state.shown = 0;
  state.rest = 0;
  told2(1);
};
$('hour').onclick = () => { state.late = 1 - state.late; $('hour').textContent = state.late ? 'Morning' : 'Evening'; };
const held = new Map();
canvas.onpointerdown = (e) => { canvas.setPointerCapture(e.pointerId); held.set(e.pointerId, [e.clientX, e.clientY]); };
canvas.onpointermove = (e) => {
  const was = held.get(e.pointerId);
  if (!was) return;
  const other = [...held].find(([k]) => k !== e.pointerId)?.[1], dx = e.clientX - was[0], dy = e.clientY - was[1];
  held.set(e.pointerId, [e.clientX, e.clientY]);
  if (other && !state.walks) { state.far = Math.min(900, Math.max(25, (state.far * Math.hypot(was[0] - other[0], was[1] - other[1])) / Math.max(20, Math.hypot(e.clientX - other[0], e.clientY - other[1])))); return; }
  state.yaw += dx * (state.walks ? -0.0038 : 0.005);
  state.pitch = Math.min(state.walks ? 1.2 : -0.06, Math.max(-1.5, state.pitch + dy * (state.walks ? 0.0034 : -0.004)));
};
canvas.onpointerup = canvas.onpointercancel = (e) => held.delete(e.pointerId);
canvas.addEventListener('wheel', (e) => { e.preventDefault(); if (!state.walks) state.far = Math.min(900, Math.max(25, state.far * Math.exp(e.deltaY * 0.0011))); }, { passive: false });
addEventListener('keydown', (e) => { if (/INPUT|SELECT/.test(e.target.tagName)) return; state.keys.add(e.code); if (e.code.startsWith('Arrow')) e.preventDefault(); });
addEventListener('keyup', (e) => state.keys.delete(e.code));
addEventListener('blur', () => state.keys.clear());
$('go').onpointerdown = () => state.keys.add('go');
$('go').onpointerup = $('go').onpointerleave = $('go').onpointercancel = () => state.keys.delete('go');

if (!gl) $('wait').textContent = 'This page needs WebGL 2, which this browser does not have.';
else begin().catch((e) => { window.page.wrong = e.message; $('wait')?.replaceChildren(`The page could not start: ${e.message}`); console.error(e); });
