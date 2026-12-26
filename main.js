// The erosion page: turns the dials, asks the worker for the C#'s answers and draws them. An island before and after its thousands of years, its longest stream on half-metre ground, a storm played in ten seconds, a small town's bank kept or forsaken.
import { All } from './looks.js';
import { house, mesh, tree, works } from './things.js';

const $ = (id) => document.getElementById(id), canvas = $('view'), gl = canvas.getContext('webgl2', { antialias: true, preserveDrawingBuffer: true });
if (!gl) $('said').textContent = 'This browser cannot draw it: the page needs WebGL 2.';
const Rocks = [['hard lava', 20000], ['lava', 38000], ['lava and ash', 60000], ['ash', 90000], ['loose ash', 130000]], Winds = ['east', 'east-northeast', 'northeast', 'north-northeast', 'north', 'north-northwest', 'northwest', 'west-northwest', 'west', 'west-southwest', 'southwest', 'south-southwest', 'south', 'south-southeast', 'southeast', 'east-southeast'], Keeps = [[0, 'forsaken'], [70, 'mostly gone'], [130, 'let go'], [190, 'a stake or two gone'], [256, 'kept']];
const state = { isle: null, storm: null, frame: 0, plays: false, mixes: 1, mode: 'orbit', aim: [0, 0, 0], yaw: 0.6, pitch: 0.6, far: 1500, foot: [0, 0], look: [0, 0], keys: new Set(), turn: 0, time: 0, quiet: 0, view: 'island' };
window.page = { state, ready: false };

const programs = {};
for (const [name, { vert, frag }] of Object.entries(All)) {
  const p = gl.createProgram();
  for (const [kind, text] of [[gl.VERTEX_SHADER, vert], [gl.FRAGMENT_SHADER, frag]]) {
    const s = gl.createShader(kind);
    gl.shaderSource(s, text);
    gl.compileShader(s);
    gl.attachShader(p, s);
  }
  gl.linkProgram(p);
  if (!gl.getProgramParameter(p, gl.LINK_STATUS)) throw new Error(`${name}: ${gl.getProgramInfoLog(p)} ${gl.getAttachedShaders(p).map((s) => gl.getShaderInfoLog(s)).join('\n')}`);
  const at = {};
  for (let i = 0; i < gl.getProgramParameter(p, gl.ACTIVE_UNIFORMS); i++) {
    const u = gl.getActiveUniform(p, i);
    at[u.name] = { where: gl.getUniformLocation(p, u.name), type: u.type };
  }
  programs[name] = { p, at };
}

function use(name, values) {
  const { p, at } = programs[name];
  gl.useProgram(p);
  let unit = 0;
  for (const [n, u] of Object.entries(at)) {
    const v = values[n];
    if (v === undefined) continue;
    if (u.type === gl.SAMPLER_2D) {
      gl.activeTexture(gl.TEXTURE0 + unit);
      gl.bindTexture(gl.TEXTURE_2D, v);
      gl.uniform1i(u.where, unit++);
    } else if (u.type === gl.FLOAT) gl.uniform1f(u.where, v);
    else if (u.type === gl.INT) gl.uniform1i(u.where, v);
    else if (u.type === gl.INT_VEC2) gl.uniform2iv(u.where, v);
    else if (u.type === gl.FLOAT_VEC2) gl.uniform2fv(u.where, v);
    else if (u.type === gl.FLOAT_VEC3) gl.uniform3fv(u.where, v);
    else if (u.type === gl.FLOAT_VEC4) gl.uniform4fv(u.where, v);
    else if (u.type === gl.FLOAT_MAT3) gl.uniformMatrix3fv(u.where, false, v);
    else gl.uniformMatrix4fv(u.where, false, v);
  }
}

function picture(old, wide, tall, inside, format, type, data) {
  const t = old ?? gl.createTexture();
  gl.activeTexture(gl.TEXTURE0);
  gl.bindTexture(gl.TEXTURE_2D, t);
  gl.pixelStorei(gl.UNPACK_ALIGNMENT, 1);
  gl.texImage2D(gl.TEXTURE_2D, 0, inside, wide, tall, 0, format, type, data);
  for (const k of [gl.TEXTURE_MIN_FILTER, gl.TEXTURE_MAG_FILTER]) gl.texParameteri(gl.TEXTURE_2D, k, gl.NEAREST);
  for (const k of [gl.TEXTURE_WRAP_S, gl.TEXTURE_WRAP_T]) gl.texParameteri(gl.TEXTURE_2D, k, gl.CLAMP_TO_EDGE);
  return t;
}

function laid(old, parts, index) {
  if (old) {
    gl.deleteVertexArray(old.vao);
    for (const b of old.buffers) gl.deleteBuffer(b);
  }
  const vao = gl.createVertexArray(), buffers = [];
  gl.bindVertexArray(vao);
  parts.forEach(([data, size, each], k) => {
    const b = gl.createBuffer();
    buffers.push(b);
    gl.bindBuffer(gl.ARRAY_BUFFER, b);
    gl.bufferData(gl.ARRAY_BUFFER, data, gl.STATIC_DRAW);
    gl.enableVertexAttribArray(k);
    gl.vertexAttribPointer(k, size, gl.FLOAT, false, 0, 0);
    if (each) gl.vertexAttribDivisor(k, 1);
  });
  let many = parts.length ? parts[0][0].length / parts[0][1] : 0;
  if (index) {
    const b = gl.createBuffer();
    buffers.push(b);
    gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, b);
    gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, index, gl.STATIC_DRAW);
    many = index.length;
  }
  gl.bindVertexArray(null);
  return { vao, buffers, many, indexed: !!index };
}

const F = (a) => new Float32Array(a), chance = (a, b) => {
  let h = (Math.imul(a, 374761393) + Math.imul(b, 668265263)) | 0;
  h = Math.imul(h ^ (h >>> 13), 1274126177);
  return ((h ^ (h >>> 16)) >>> 0) / 4294967296;
};
const drawn = { sea: laid(null, [[F([-1, 0, -1, 1, 0, -1, 1, 0, 1, -1, 0, -1, 1, 0, 1, -1, 0, 1]), 3]]), none: laid(null, []) }, tex = {}, oak = tree();

function bilinear(g, x, y) {
  const { wide, step } = state.isle, u = Math.max(0, Math.min(wide - 1.001, x / step)), v = Math.max(0, Math.min(wide - 1.001, y / step)), i = Math.floor(u), j = Math.floor(v), c = j * wide + i, s = u - i, t = v - j;
  return (g[c] * (1 - s) + g[c + 1] * s) * (1 - t) + (g[c + wide] * (1 - s) + g[c + wide + 1] * s) * t;
}

function groundAt(x, y, frame = Math.floor(state.frame)) {
  const s = state.storm;
  if (s) {
    const i = Math.round((x - s.left) * 2), j = Math.round((y - s.low) * 2), k = i < 0 || j < 0 || i >= s.wide || j >= s.tall ? -1 : s.where[j * s.wide + i];
    if (k >= 0) return s.frames[frame].ground[k];
  }
  return bilinear(state.isle.after, x, y);
}

function islandCame(d) {
  const same = state.isle?.title === d.title;
  state.isle = d;
  state.storm = null;
  const w = d.wide;
  tex.before = picture(tex.before, w, w, gl.R32F, gl.RED, gl.FLOAT, d.before);
  tex.after = picture(tex.after, w, w, gl.R32F, gl.RED, gl.FLOAT, d.after);
  tex.litBefore = picture(tex.litBefore, w, w, gl.RG8, gl.RG, gl.UNSIGNED_BYTE, d.litBefore);
  tex.litAfter = picture(tex.litAfter, w, w, gl.RG8, gl.RG, gl.UNSIGNED_BYTE, d.litAfter);
  const index = [];
  for (let y = 0; y < w - 1; y++)
    for (let x = 0; x < w - 1; x++) {
      const c = y * w + x;
      if (Math.max(d.before[c], d.before[c + 1], d.before[c + w], d.before[c + w + 1]) < -14) continue;
      index.push(c, c + 1, c + w, c + 1, c + w + 1, c + w);
    }
  drawn.land = laid(drawn.land, [], Uint32Array.from(index));
  const size = (w - 1) * d.step;
  state.size = size;
  if (!same) {
    let sx = 0, sy = 0, n = 0;
    for (let c = 0; c < d.after.length; c += 7) if (d.after[c] > 1) {
      sx += c % w;
      sy += Math.floor(c / w);
      n++;
    }
    state.middle = [(sx / n) * d.step, (sy / n) * d.step];
  }
  drawn.trees = null;
  state.mixes = 0;
  state.frame = 0;
  state.plays = false;
  if (!same) seen('island');
  askStorm();
}

function threaded() {
  const d = state.isle;
  const ribbon = { place: [], cell: [] };
  d.streams.forEach((s, which) => {
    const end = which === d.longest ? Math.max(1, s.x.length - 165) : s.x.length;
    let last = null, gone = 0;
    for (let k = 0; k < end; k++) {
      const a = Math.max(0, k - 1), b = Math.min(s.x.length - 1, k + 1), dx = s.x[b] - s.x[a], dy = s.y[b] - s.y[a], l = Math.hypot(dx, dy) || 1, r = s.half[k] * Math.min(1, k / 14) * 0.82, y = Math.max(s.bed[k] + Math.max(0.16, s.bank[k] * 0.4), groundAt(s.x[k], s.y[k], 0) + 0.12, groundAt(s.x[k] - (dy / l) * r * 0.6, s.y[k] + (dx / l) * r * 0.8, 0) + 0.1, groundAt(s.x[k] + (dy / l) * r * 0.6, s.y[k] - (dx / l) * r * 0.8, 0) + 0.1);
      gone += 2;
      const now = [[s.x[k] - (dy / l) * r, y, -(s.y[k] + (dx / l) * r), -1, gone], [s.x[k] + (dy / l) * r, y, -(s.y[k] - (dx / l) * r), 1, gone]];
      if (last) for (const v of [last[0], last[1], now[0], last[1], now[1], now[0]]) {
        ribbon.place.push(v[0], v[1], v[2]);
        ribbon.cell.push(v[3], v[4]);
      }
      last = now;
    }
  });
  drawn.threads = laid(drawn.threads, [[F(ribbon.place), 3], [F(ribbon.cell), 2]]);
}

function stormCame(s) {
  state.storm = s;
  state.frame = 0;
  state.plays = false;
  tex.shown = [-1, -1];
  if (s) {
    const n = s.cellX.length, cell = new Float32Array(n * 2), flow = new Float32Array(n * 4), index = [], first = new Float32Array(s.wide * s.tall).fill(-999);
    for (let i = 0; i < n; i++) {
      cell[i * 2] = s.cellX[i];
      cell[i * 2 + 1] = s.cellY[i];
      first[s.cellY[i] * s.wide + s.cellX[i]] = s.frames[0].ground[i];
      flow[i * 4] = s.flowX[i];
      flow[i * 4 + 1] = s.flowY[i];
      flow[i * 4 + 2] = s.aside[i];
      flow[i * 4 + 3] = s.past[i];
      if (s.cellX[i] === s.wide - 1 || s.cellY[i] === s.tall - 1) continue;
      const c = s.cellY[i] * s.wide + s.cellX[i], a = s.where[c + 1], b = s.where[c + s.wide], o = s.where[c + s.wide + 1];
      if (a >= 0 && b >= 0 && o >= 0) index.push(i, a, b, a, o, b);
    }
    s.first1 = first;
    drawn.bank = laid(drawn.bank, [[cell, 2], [flow, 4]], Uint32Array.from(index));
    tex.first = picture(tex.first, s.wide, s.tall, gl.R32F, gl.RED, gl.FLOAT, first);
    const m = mesh(), high = (x, y) => groundAt(x, y, 0), spots = [];
    for (let k = s.from + 3, n1 = 0; k < s.to - 1; k += 6, n1++) {
      const [x, y, half] = s.line[k], [ex, ey] = s.line[k + 1], dx = (ex - x) / 2, dy = (ey - y) / 2, side = n1 % 2 ? -1 : 1, out = half + 8.2 + (n1 % 3) * 0.6, hx = x - dy * out * side, hy = y + dx * out * side;
      if (spots.some(([a, b]) => Math.hypot(a - hx, b - hy) < 8) || s.line.some(([a, b, h]) => Math.hypot(a - hx, b - hy) < h + 5.6) || state.isle.streams.some((t, w) => w !== state.isle.longest && t.x.some((a, i) => Math.hypot(a - hx, t.y[i] - hy) < t.half[i] + 5))) continue;
      spots.push([hx, hy]);
      house(m, [hx, high(hx, hy) + 0.1, -hy], -Math.atan2(dy, dx) + (side > 0 ? 0 : Math.PI), 0.92);
    }
    state.spots = spots;
    works(m, s.works, high, s.kept === 0);
    drawn.built = laid(drawn.built, [[F(m.place), 3], [F(m.way), 3], [F(m.paint), 3]]);
  }
  threaded();
  planted();
  if (state.view === 'bank' || state.view === 'stream' || state.view === 'beach') seen(state.view);
  says();
  page.ready = true;
}

function planted() {
  const d = state.isle, all = [], s = state.storm;
  for (let k = 0; k < 40000 && all.length < 9500 * 4; k++) {
    const x = chance(k, 1) * state.size, y = chance(k, 2) * state.size, h = bilinear(d.after, x, y);
    if (h < 2.6 || chance(k, 5) > 0.35 + 0.65 * Math.min(1, h / 20)) continue;
    const g = Math.hypot(bilinear(d.after, x + 4, y) - bilinear(d.after, x - 4, y), bilinear(d.after, x, y + 4) - bilinear(d.after, x, y - 4)) / 8;
    if (g > 0.95) continue;
    all.push(x, y, 0.75 + 0.75 * chance(k, 3), chance(k, 4));
  }
  const clear = [];
  const near = new Map(), put = (x, y, r) => {
    const key = `${Math.floor(x / 16)},${Math.floor(y / 16)}`;
    if (!near.has(key)) near.set(key, []);
    near.get(key).push([x, y, r]);
  };
  d.streams.forEach((t) => t.x.forEach((x, k) => k % 2 || put(x, t.y[k], t.half[k] + 2.6)));
  (s ? state.spots : []).forEach(([x, y]) => put(x, y, 7.5));
  for (let k = 0; k < all.length; k += 4) {
    let fine = true;
    for (let i = -1; i <= 1 && fine; i++)
      for (let j = -1; j <= 1 && fine; j++)
        for (const [x, y, r] of near.get(`${Math.floor(all[k] / 16) + i},${Math.floor(all[k + 1] / 16) + j}`) ?? []) if (Math.hypot(x - all[k], y - all[k + 1]) < r) fine = false;
    if (fine) clear.push(all[k], all[k + 1], all[k + 2], all[k + 3]);
  }
  drawn.trees = laid(drawn.trees, [[F(oak.place), 3], [F(oak.way), 3], [F(oak.paint), 1], [F(clear), 4, true]]);
  drawn.trees.each = clear.length / 4;
}

function frameUp(slot, f) {
  if (tex.shown[slot] === f) return;
  if (slot === 0 && tex.shown[1] === f) {
    [tex.was, tex.comes] = [tex.comes, tex.was];
    tex.shown.reverse();
    return;
  }
  const s = state.storm, d = new Float32Array(s.wide * s.tall * 2).fill(-999), { ground, level } = s.frames[f];
  for (let i = 0; i < ground.length; i++) {
    const c = (s.cellY[i] * s.wide + s.cellX[i]) * 2;
    d[c] = ground[i];
    d[c + 1] = level[i];
  }
  const name = slot ? 'comes' : 'was';
  tex[name] = picture(tex[name], s.wide, s.tall, gl.RG32F, gl.RG, gl.FLOAT, d);
  tex.shown[slot] = f;
}

const cross = (a, b) => [a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0]], unit = (a) => a.map((v) => v / (Math.hypot(...a) || 1)), minus = (a, b) => a.map((v, i) => v - b[i]), dot = (a, b) => a[0] * b[0] + a[1] * b[1] + a[2] * b[2];

function eyed(shape) {
  let eye, to;
  if (state.mode === 'foot') {
    const [x, y] = state.foot, d = [Math.cos(state.look[0]) * Math.cos(state.look[1]), Math.sin(state.look[1]), -Math.sin(state.look[0]) * Math.cos(state.look[1])];
    const goal = Math.max(groundAt(x, y), -0.7) + 1.65;
    state.stands = state.stands === undefined || Math.abs(goal - state.stands) > 4 ? goal : state.stands + (goal - state.stands) * 0.2;
    eye = [x, state.stands, -y];
    to = eye.map((v, i) => v + d[i]);
  } else {
    const c = Math.cos(state.pitch);
    eye = [state.aim[0] - Math.cos(state.yaw) * c * state.far, state.aim[1] + Math.sin(state.pitch) * state.far, state.aim[2] + Math.sin(state.yaw) * c * state.far];
    const under = state.isle ? Math.max(0, groundAt(eye[0], -eye[2])) + 1.2 : 1;
    eye[1] = Math.max(eye[1], under);
    to = state.aim;
  }
  const f = unit(minus(to, eye)), r = unit(cross(f, [0, 1, 0])), u = cross(r, f), wide = state.mode === 'foot' ? 0.62 : 0.42, tall = Math.min(wide, (wide * 1.5) / shape < wide ? wide : (wide * 1.35) / Math.max(shape, 0.75)), near = state.mode === 'foot' ? 0.15 : Math.max(0.4, state.far * 0.01), far = 30000, a = 1 / (tall * shape), b = 1 / tall, z = (far + near) / (near - far), w = (2 * far * near) / (near - far);
  const v = [r[0] * a, u[0] * b, -f[0] * z, f[0], r[1] * a, u[1] * b, -f[1] * z, f[1], r[2] * a, u[2] * b, -f[2] * z, f[2], -dot(r, eye) * a, -dot(u, eye) * b, dot(f, eye) * z + w, -dot(f, eye)];
  return { eye, view: F(v), looks: F([...r.map((x) => x * tall * shape), ...u.map((x) => x * tall), ...f]) };
}

function draws(name, thing, values, kind = gl.TRIANGLES) {
  if (!thing || (!thing.many && name !== 'Sky' && name !== 'Rain')) return;
  use(name, values);
  gl.bindVertexArray(thing.vao);
  if (thing.each !== undefined) gl.drawArraysInstanced(kind, 0, thing.many, thing.each);
  else if (thing.indexed) gl.drawElements(kind, thing.many, gl.UNSIGNED_INT, 0);
  else gl.drawArrays(kind, 0, thing.many || 3);
}

function scene(x, wide, tall, was) {
  const d = state.isle, s = state.storm, played = s && state.frame > 0, mixes = was && !played ? 0 : state.mixes * state.mixes * (3 - 2 * state.mixes), patches = s && mixes >= 1 ? 1 : 0, at = was ? 0 : state.frame;
  gl.viewport(x, 0, wide, tall);
  gl.scissor(x, 0, wide, tall);
  gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT);
  const { eye, view, looks } = eyed(wide / tall), here = s ? s.frames[Math.floor(at)] : null, next = s ? s.frames[Math.min(s.frames.length - 1, Math.floor(at) + 1)] : null, part = at - Math.floor(at), high = s ? here.high + (next.high - here.high) * part : 0, brown = Math.min(1, high * 1.4), gloom = was ? 0 : Math.min(0.9, high * 1.1);
  const all = { eye, view, looks, gloom, time: state.time, brown, before: tex.before, after: tex.after, litBefore: tex.litBefore, litAfter: tex.litAfter, mixes, metre: d.step, wide: d.wide, patches, half1: 0.5, corner: [0, 0], span: [1, 1], first: tex.before, was: tex.before, comes: tex.before, between: 0, level: 0, reach: 0, falls: was ? 0 : Math.min(1, high * 1.5), shape: wide / tall, lies: [eye[0], eye[2], 28000, 0], mouth: [0, 0, 1, 0] };
  if (patches) {
    frameUp(0, Math.floor(at));
    frameUp(1, Math.min(s.frames.length - 1, Math.floor(at) + 1));
    const a = s.line[s.mouth - 3], b = s.line[s.mouth], l = Math.hypot(b[0] - a[0], b[1] - a[1]) || 1;
    Object.assign(all, { corner: [s.left, s.low], span: [s.wide, s.tall], first: tex.first, was: tex.was, comes: tex.comes, between: part, mouth: [b[0], b[1], (b[0] - a[0]) / l, (b[1] - a[1]) / l] });
  }
  gl.disable(gl.BLEND);
  gl.depthMask(true);
  gl.enable(gl.DEPTH_TEST);
  draws('Land', drawn.land, all);
  if (patches) {
    gl.enable(gl.POLYGON_OFFSET_FILL);
    gl.polygonOffset(-1, -3);
    draws('Bank', drawn.bank, all);
    gl.disable(gl.POLYGON_OFFSET_FILL);
    draws('Built', drawn.built, all);
  }
  if ($('trees').checked && drawn.trees && mixes >= 1) draws('Tree', drawn.trees, all);
  gl.depthFunc(gl.LEQUAL);
  draws('Sky', drawn.none, all);
  gl.enable(gl.BLEND);
  gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
  gl.depthMask(false);
  draws('Sea', drawn.sea, all);
  if (mixes >= 1) draws('Thread', drawn.threads, all);
  if (patches) draws('Stream', drawn.bank, { ...all, level: 1 });
  if (all.falls > 0.02) {
    gl.disable(gl.DEPTH_TEST);
    draws('Rain', drawn.none, all);
  }
  gl.depthMask(true);
}

let before = 0;
function tick(ms) {
  const dt = Math.min(0.1, (ms - before) / 1000);
  before = ms;
  requestAnimationFrame(tick);
  if (!state.isle) return;
  state.time += dt;
  if (state.mixes < 1) state.mixes = Math.min(1, state.mixes + dt / 2.2);
  if (state.plays && state.storm) {
    const last = state.storm.frames.length - 1;
    state.frame = Math.min(last, state.frame + dt * (state.frame < 21 ? 2.1 : 1.6));
    if (state.frame >= last) state.plays = false;
    says();
  }
  walks(dt);
  page.draw();
}

page.draw = () => {
  const sharp = Math.min(devicePixelRatio || 1, page.sharp ?? 1.75), w = Math.round(canvas.clientWidth * sharp), h = Math.round(canvas.clientHeight * sharp);
  if (canvas.width !== w || canvas.height !== h) Object.assign(canvas, { width: w, height: h });
  gl.enable(gl.SCISSOR_TEST);
  if ($('beside').checked) {
    const half = Math.floor(w / 2);
    scene(0, half, h, true);
    scene(half, w - half, h, false);
  } else scene(0, w, h, false);
};

function walks(dt) {
  const k = state.keys, on = (...a) => a.some((c) => k.has(c)), f = on('KeyW', 'ArrowUp') - on('KeyS', 'ArrowDown') + (state.push?.[1] ?? 0), s = on('KeyD', 'ArrowRight') - on('KeyA', 'ArrowLeft') + (state.push?.[0] ?? 0);
  if (!f && !s) return;
  if (state.mode === 'foot') {
    const v = (k.has('ShiftLeft') ? 6 : 2.6) * dt, c = Math.cos(state.look[0]), n = Math.sin(state.look[0]);
    state.foot[0] += (c * f + n * s) * v;
    state.foot[1] += (n * f - c * s) * v;
  } else {
    const v = state.far * 0.7 * dt, c = Math.cos(state.yaw), n = Math.sin(state.yaw);
    state.aim[0] += (c * f + n * s) * v;
    state.aim[2] -= (n * f - c * s) * v;
  }
}

const Views = { island: 'The island', valleys: 'Its valleys', stream: 'The stream', bank: 'On the bank', beach: 'The beach' };
export function seen(name) {
  state.view = name;
  const s = state.storm, d = state.isle;
  Object.assign(state, { mode: 'orbit', stands: undefined });
  if (name === 'island') Object.assign(state, { aim: [state.middle[0], 20, -state.middle[1]], yaw: 1.15, pitch: 0.52, far: state.size * 0.86 });
  if (name === 'island' && innerWidth < 621) Object.assign(state, { aim: [state.middle[0], -state.size * 0.38, -state.middle[1]], far: state.size * 1.7 });
  if (name === 'valleys') {
    let top = 0;
    for (let c = 0; c < d.after.length; c++) if (d.after[c] > d.after[top]) top = c;
    Object.assign(state, { aim: [(top % d.wide) * d.step, d.after[top] * 0.5, -Math.floor(top / d.wide) * d.step], yaw: 0.75, pitch: 0.3, far: 760 });
  }
  if (s && name === 'stream') {
    const k = Math.round((s.from + s.to) / 2), [x, y] = s.line[k], [ex, ey] = s.line[s.mouth];
    Object.assign(state, { aim: [x, groundAt(x, y), -y], yaw: Math.atan2(ey - y, ex - x) + 0.5, pitch: 0.55, far: 95 });
  }
  if (s && name === 'beach') {
    const [x, y] = s.line[s.mouth - 2], [ex, ey] = s.line[s.mouth - 9];
    Object.assign(state, { aim: [x, 0.5, -y], yaw: Math.atan2(y - ey, x - ex) + 0.85, pitch: 0.46, far: 66 });
  }
  if (s && name === 'bank') {
    let best = s.from + 6;
    const worth = (k) => {
      const side = s.line[k][3] > 0 ? -1 : 1;
      return Math.abs(s.line[k][3]) - s.works.filter((w) => w.side === side && w.station >= k - 8 && w.station <= k + 1 && w.kind).length * 0.08;
    };
    for (let k = s.from + 4; k < s.to - 4; k++) if (worth(k) > worth(best)) best = k;
    const a = Math.max(1, best - 7), side = s.line[best][3] > 0 ? -1 : 1, [x, y, half] = s.line[a], [ex, ey] = s.line[a + 1], dx = (ex - x) / 2, dy = (ey - y) / 2, out = (half + 2.4) * side, [bx, by, bh, bb] = s.line[best + 1], foot = [x - dy * out, y + dx * out];
    Object.assign(state, { mode: 'foot', foot, look: [Math.atan2(by - foot[1], bx - foot[0]), -0.2] });
  }
  for (const b of $('views').children) b.setAttribute('aria-pressed', b.dataset.view === name);
}
page.seen = seen;
for (const [k, words] of Object.entries(Views)) {
  const b = document.createElement('button');
  b.textContent = words;
  b.dataset.view = k;
  b.onclick = () => state.isle && seen(k);
  $('views').append(b);
}

const worker = new Worker('worker.js', { type: 'module' });
worker.onerror = (e) => { $('said').textContent = `The rule stopped: ${e.message}`; };
worker.onmessage = ({ data }) => {
  if (data.told === 'wrong') {
    $('said').textContent = 'The rule stopped. Turn a dial to try again.';
    page.wrong = data.words;
    console.error(data.words);
  } else if (data.turn !== state.turn) return;
  else if (data.told === 'ages') islandCame(data);
  else stormCame(data.storm);
};

function askAges() {
  page.ready = false;
  $('said').textContent = 'Working out the island.';
  const a = ($('weather').value / 16) * Math.PI * 2;
  worker.postMessage({ ask: 'ages', turn: ++state.turn, island: $('island').value, years: Number($('years').value), soft: Rocks[$('rock').value][1], east: Math.round(Math.cos(a) * 100), north: Math.round(Math.sin(a) * 100) });
}

function askStorm() {
  page.ready = false;
  worker.postMessage({ ask: 'storm', turn: state.turn, kept: Keeps[$('kept').value][0] });
}

function says() {
  const s = state.storm, at = s?.frames[Math.floor(state.frame)];
  $('storm').disabled = !s || state.plays;
  $('again').disabled = !s || state.frame === 0;
  if (!s) $('said').textContent = 'Give it more years: no stream here is long enough for a storm yet.';
  else if (state.frame === 0) $('said').textContent = 'Fair weather. The stream runs low and clear, and the sea has closed the beach over its mouth.';
  else if (at.day) $('said').textContent = `${at.day} ${at.day === 1 ? 'day' : 'days'} after. The sea fills the beach again; the bank stays as the storm left it.`;
  else $('said').textContent = `${at.minute} ${at.minute === 1 ? 'minute' : 'minutes'} into the storm. In all it cuts ${Math.round(s.cut / 10) * 10} cubic metres of ground here.`;
  $('storm').textContent = state.frame > 0 && !state.plays ? 'Play it again' : 'Let a storm come';
}

function named() {
  $('yearsSaid').textContent = Number($('years').value).toLocaleString('en');
  $('rockSaid').textContent = Rocks[$('rock').value][0];
  $('weatherSaid').textContent = Winds[$('weather').value];
  $('keptSaid').textContent = Keeps[$('kept').value][1];
}
for (const id of ['years', 'rock', 'weather', 'kept']) $(id).oninput = named;
for (const id of ['years', 'rock', 'weather', 'island']) $(id).onchange = askAges;
$('kept').onchange = askStorm;
$('beside').onchange = () => { $('halves').hidden = !$('beside').checked; };
$('storm').onclick = () => {
  if (!state.storm) return;
  if (state.view === 'island' || state.view === 'valleys') seen('stream');
  Object.assign(state, { frame: 0.001, plays: true });
};
$('again').onclick = () => {
  Object.assign(state, { frame: 0, plays: false });
  says();
};
$('folds').onclick = () => {
  const open = $('panel').hidden;
  $('panel').hidden = !open;
  $('folds').setAttribute('aria-expanded', open);
  $('folds').textContent = open ? 'Hide the dials' : 'Show the dials';
};

const held = new Map();
canvas.onpointerdown = (e) => {
  canvas.setPointerCapture(e.pointerId);
  held.set(e.pointerId, [e.clientX, e.clientY]);
};
canvas.onpointermove = (e) => {
  const was = held.get(e.pointerId);
  if (!was) return;
  const dx = e.clientX - was[0], dy = e.clientY - was[1], other = [...held].find(([k]) => k !== e.pointerId)?.[1];
  held.set(e.pointerId, [e.clientX, e.clientY]);
  if (other) {
    if (state.mode === 'foot') state.push = [Math.max(-1, Math.min(1, dx / 6)), Math.max(-1, Math.min(1, -dy / 6))];
    else state.far = Math.max(8, Math.min(6000, (state.far * Math.hypot(was[0] - other[0], was[1] - other[1])) / Math.max(1, Math.hypot(e.clientX - other[0], e.clientY - other[1]))));
  } else if (state.mode === 'foot') {
    state.look[0] += dx * 0.004;
    state.look[1] = Math.max(-1.3, Math.min(1.2, state.look[1] + dy * 0.004));
  } else {
    state.yaw -= dx * 0.005;
    state.pitch = Math.max(0.04, Math.min(1.5, state.pitch + dy * 0.004));
  }
};
canvas.onpointerup = canvas.onpointercancel = (e) => {
  held.delete(e.pointerId);
  state.push = null;
};
canvas.addEventListener('wheel', (e) => {
  e.preventDefault();
  if (state.mode === 'orbit') state.far = Math.max(8, Math.min(6000, state.far * Math.exp(e.deltaY * 0.001)));
}, { passive: false });
addEventListener('keydown', (e) => !/INPUT|SELECT/.test(e.target.tagName) && state.keys.add(e.code));
addEventListener('keyup', (e) => state.keys.delete(e.code));
addEventListener('blur', () => state.keys.clear());
named();
askAges();
requestAnimationFrame(tick);
