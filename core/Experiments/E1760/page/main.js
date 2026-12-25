// The sand bank and the spires (#1760), to sail, walk and fly in: keys 1 to 7 a view each, T the light, H high or low water, E steps off the raft or the ship onto the sand and back; W A S D sails what one stands on, walks or flies. Everything that stands in the sea is drawn first into a picture with its depth; the water is drawn over it by the game's own sums from that picture.
import { eyeMatrix, linked, program, sunMatrix, texture, told, within } from './walk/gl.js';
import * as paint from './paint.js';
import { Lights, Views } from './places.js';

const canvas = document.getElementById('picture'), gl = canvas.getContext('webgl2', { antialias: true, alpha: false, powerPreference: 'high-performance' }), wait = document.getElementById('wait');
gl.getExtension('EXT_color_buffer_float') ?? gl.getExtension('EXT_color_buffer_half_float');
const Shade = 2048, NearHalf = 95, FarHalf = 330, Near = 0.2, Far = 9500, Bed = [512, 0.5, 0.0245, 0], Water = [512, 0.35, 0.026, 0], BedRings = 370, WaterRings = 385, Cards = [44, 16], Eye = { raft: 1.62, ship: 1.62 };
const state = { view: 0, light: 0, tide: 0, wantsTide: 1, on: 'raft', eye: [0, 0, 0], yaw: 0, pitch: 0, fov: 60, keys: new Set(), clock: 40, held: false, kind: 'broken', raft: { x: 0, z: 0, way: 0, speed: 0 }, ship: { x: 0, z: 0, way: 0, speed: 0 } };

const got = async (name) => {
  const raw = await (await fetch(`${name}.gz`)).arrayBuffer(), first = new Uint8Array(raw, 0, 2);
  return first[0] === 31 && first[1] === 139 ? new Response(new Blob([raw]).stream().pipeThrough(new DecompressionStream('gzip'))).arrayBuffer() : raw;
};
const [saidRaw, bedRaw, looksRaw, offRaw, spiresRaw, spireTris, scrubRaw, boatsRaw] = await Promise.all(['said.json', 'bed.bin', 'looks.bin', 'off.bin', 'spires.bin', 'spires-tris.bin', 'scrub.bin', 'boats.bin'].map(got));
const said = JSON.parse(new TextDecoder().decode(saidRaw)), halves = new Uint16Array(bedRaw), Half = said.bed.half, half = (h) => {
  const e = (h >> 10) & 31, f = h & 1023;
  return (h & 32768 ? -1 : 1) * (e ? 2 ** (e - 15) * (1 + f / 1024) : (2 ** -14 * f) / 1024);
};

const made = Object.fromEntries(Object.entries(paint).map(([k, v]) => [k, program(gl, v)]));
for (const k in made) made[k] = linked(gl, made[k]);
const buffer = (data, kind = gl.ARRAY_BUFFER) => {
  const b = gl.createBuffer();
  gl.bindVertexArray(null);
  gl.bindBuffer(kind, b);
  gl.bufferData(kind, data, gl.STATIC_DRAW);
  return b;
};
const layered = (b, rows, stride, tris, divisor = 0) => {
  const vao = gl.createVertexArray();
  gl.bindVertexArray(vao);
  gl.bindBuffer(gl.ARRAY_BUFFER, b);
  for (const [at, size, type, norm, from] of rows) {
    gl.enableVertexAttribArray(at);
    gl.vertexAttribPointer(at, size, type, norm, stride, from);
    gl.vertexAttribDivisor(at, divisor);
  }
  if (tris) gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, tris);
  return vao;
};
function ringsMade(across, many) {
  const t = new Uint32Array(across * many * 6);
  for (let j = 0, k = 0; j < many; j++)
    for (let i = 0; i < across; i++) {
      const a = j * (across + 1) + i, b = a + across + 1;
      t.set([a, b, a + 1, a + 1, b, b + 1], k);
      k += 6;
    }
  const vao = gl.createVertexArray();
  gl.bindVertexArray(vao);
  gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, buffer(t, gl.ELEMENT_ARRAY_BUFFER));
  gl.bindVertexArray(vao);
  gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, gl.createBuffer());
  gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, t, gl.STATIC_DRAW);
  return { vao, count: t.length };
}
const corner = [[0, 3, gl.FLOAT, false, 0], [1, 3, gl.BYTE, true, 12], [2, 4, gl.UNSIGNED_BYTE, true, 16]];
const bed = ringsMade(Bed[0], BedRings), sea = ringsMade(Water[0], WaterRings), spires = layered(buffer(spiresRaw), corner, 20, buffer(spireTris, gl.ELEMENT_ARRAY_BUFFER)), scrub = layered(buffer(scrubRaw), [[3, 4, gl.FLOAT, false, 0]], 16, null, 1), boats = layered(buffer(boatsRaw), corner, 20), empty = gl.createVertexArray();
const n = said.bed.n, bedMap = texture(gl, { wide: n, deep: n, inside: gl.R16F, format: gl.RED, type: gl.HALF_FLOAT, data: halves, filter: gl.LINEAR });
const looks = texture(gl, { wide: said.bed.fine, deep: said.bed.fine, inside: gl.RG8, format: gl.RG, type: gl.UNSIGNED_BYTE, data: new Uint8Array(looksRaw), filter: gl.LINEAR });
gl.generateMipmap(gl.TEXTURE_2D);
gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_MIN_FILTER, gl.LINEAR_MIPMAP_LINEAR);
const stoneOff = texture(gl, { wide: said.off.n, deep: said.off.n, inside: gl.RG8, format: gl.RG, type: gl.UNSIGNED_BYTE, data: new Uint8Array(offRaw), filter: gl.LINEAR });
const shades = [NearHalf, FarHalf].map((size) => {
  const picture = texture(gl, { wide: Shade, deep: Shade, inside: gl.DEPTH_COMPONENT24, format: gl.DEPTH_COMPONENT, type: gl.UNSIGNED_INT, filter: gl.LINEAR, compare: true }), into = gl.createFramebuffer();
  gl.bindFramebuffer(gl.FRAMEBUFFER, into);
  gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.DEPTH_ATTACHMENT, gl.TEXTURE_2D, picture, 0);
  return { size, picture, into, told: '' };
});
const none = texture(gl, { wide: 1, deep: 1, inside: gl.DEPTH_COMPONENT24, format: gl.DEPTH_COMPONENT, type: gl.UNSIGNED_INT, data: new Uint32Array([4294967295]), filter: gl.NEAREST, compare: true });
const air = texture(gl, { wide: 1, deep: 1, high: 1, inside: gl.RGBA8, format: gl.RGBA, type: gl.UNSIGNED_BYTE, data: new Uint8Array(4), filter: gl.NEAREST });

let frame = null;
function framed(wide, high) {
  if (frame && frame.wide === wide && frame.high === high) return frame;
  if (frame) {
    for (const t of [frame.scene, frame.depths]) gl.deleteTexture(t);
    gl.deleteFramebuffer(frame.into);
  }
  const into = gl.createFramebuffer(), scene = texture(gl, { wide, deep: high, inside: gl.RGBA16F, format: gl.RGBA, type: gl.HALF_FLOAT, filter: gl.LINEAR }), depths = texture(gl, { wide, deep: high, inside: gl.DEPTH_COMPONENT24, format: gl.DEPTH_COMPONENT, type: gl.UNSIGNED_INT, filter: gl.NEAREST });
  gl.bindFramebuffer(gl.FRAMEBUFFER, into);
  gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.COLOR_ATTACHMENT0, gl.TEXTURE_2D, scene, 0);
  gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.DEPTH_ATTACHMENT, gl.TEXTURE_2D, depths, 0);
  return (frame = { wide, high, into, scene, depths });
}

function bedOn(x, z) {
  const u = (x + Half) / said.bed.step, v = (z + Half) / said.bed.step, i = Math.floor(u), j = Math.floor(v), a = u - i, b = v - j;
  if (i < 0 || j < 0 || i >= n - 1 || j >= n - 1) return -46;
  const H = (p, q) => half(halves[q * n + p]);
  return (H(i, j) * (1 - a) + H(i + 1, j) * a) * (1 - b) + (H(i, j + 1) * (1 - a) + H(i + 1, j + 1) * a) * b;
}
const off = new Uint8Array(offRaw), stoneBy = (x, z) => {
  const i = Math.floor(x - said.off.x), j = Math.floor(z - said.off.z);
  return i < 0 || j < 0 || i >= said.off.n || j >= said.off.n ? 12 : (off[(j * said.off.n + i) * 2] / 255) * 13 - 1;
};
const level = () => (state.tide * 2 - 1) * said.tide, rad = Math.PI / 180;

function heaved(x, z) {
  const calm = 0.28 + 0.72 * Math.min(1, Math.max(0, (level() - bedOn(x, z) - 2) / 14));
  return [[0.92, 0.39, 17, 0.085], [0.99, -0.12, 9.5, 0.05], [0.6, 0.8, 6.1, 0.03], [0.3, 0.95, 27, 0.07]].reduce((h, [a, b, wide, tall], k) => h + Math.sin(((a * x + b * z) * 2 * Math.PI) / wide - state.clock * Math.sqrt((9.81 * 2 * Math.PI) / wide) + k * 1.7) * tall * calm, 0);
}
function standing(b, long) {
  const s = Math.sin(b.way), c = Math.cos(b.way), h = (f, r) => heaved(b.x + s * f + c * r, b.z + c * f - s * r), y = level() + (h(long, 0) + h(-long, 0) + h(0, 1) + h(0, -1)) / 4, pitch = Math.atan2(h(-long, 0) - h(long, 0), 2 * long), roll = Math.atan2(h(0, 1.2) - h(0, -1.2), 2.4) * (long > 5 ? 0.3 : 0.8), cp = Math.cos(pitch), sp = Math.sin(pitch), cr = Math.cos(roll), sr = Math.sin(roll), X = [c * cr + s * sp * sr, sr * cp, -s * cr + c * sp * sr], Y = [-c * sr + s * sp * cr, cr * cp, s * sr + c * sp * cr], Z = [s * cp, -sp, c * cp];
  return { m: new Float32Array([...X, 0, ...Y, 0, ...Z, 0, b.x, y, b.z, 1]), to: ([x, h_, z]) => [b.x + X[0] * x + Y[0] * h_ + Z[0] * z, y + X[1] * x + Y[1] * h_ + Z[1] * z, b.z + X[2] * x + Y[2] * h_ + Z[2] * z] };
}
const Stands = { raft: [0.75, said.boats.raft.deck + 1.6, 0.4], ship: [1.7, said.boats.ship.wheel + 1.62, -8.9] };

function channelAt(t) {
  const c = said.channel, k = Math.min(c.length - 2, Math.floor(t * (c.length - 1))), f = t * (c.length - 1) - k;
  return { at: [c[k][0] + (c[k + 1][0] - c[k][0]) * f, c[k][1] + (c[k + 1][1] - c[k][1]) * f], way: Math.atan2(c[k + 1][0] - c[k][0], c[k + 1][1] - c[k][1]) };
}
function go(k) {
  const v = Views[k];
  state.view = k;
  state.on = v.on;
  let at = v.at, way = (v.way ?? 0) * rad;
  if (v.channel !== undefined) ({ at, way } = channelAt(v.channel));
  if (v.spire !== undefined) {
    const s = said.each[v.spire];
    at = [s.x + v.from[0], s.z + v.from[1]];
    way = Math.atan2(-v.from[0], -v.from[1]);
  }
  if (v.arch !== undefined) {
    const a = said.arch;
    at = [a.x - a.way[0] * v.arch, a.z - a.way[1] * v.arch];
    way = Math.atan2(a.way[0], a.way[1]);
  }
  state.yaw = way + (v.turn ?? 0) * rad;
  state.pitch = v.up * rad;
  state.fov = v.fov ?? 60;
  if (v.on === 'fly') state.eye = [at[0], v.high, at[1]];
  else Object.assign(state[v.on], { x: at[0], z: at[1], way, speed: 0 });
  if (v.on !== 'ship') Object.assign(state.ship, { x: channelAt(0.36).at[0], z: channelAt(0.36).at[1], way: channelAt(0.36).way, speed: 0 });
  if (v.on !== 'raft') Object.assign(state.raft, { x: Views[0].at[0], z: Views[0].at[1], way: Views[0].way * rad, speed: 0 });
}

function light() {
  const l = Lights[state.light], a = l.from * rad, h = l.high * rad;
  return { ...l, sunWay: [Math.sin(a) * Math.cos(h), Math.sin(h), Math.cos(a) * Math.cos(h)] };
}

function things(sees, eye, coarser, only) {
  let sum = 0;
  gl.bindVertexArray(spires);
  for (const s of said.spires) {
    if (s.part !== 'stones' && s.part !== state.kind) continue;
    const away = Math.hypot(...[0, 1, 2].map((c) => Math.max(0, s.lo[c] - eye[c], eye[c] - s.hi[c]))), wants = Math.min(2, (away < 130 ? 0 : away < 520 ? 1 : 2) + coarser);
    if (s.level !== wants || !within(sees, s.lo, s.hi)) continue;
    gl.drawElements(gl.TRIANGLES, s.count, gl.UNSIGNED_INT, s.first * 4);
    sum += s.count / 3;
  }
  return sum;
}
function floats(m, sees, values) {
  gl.useProgram(m.p);
  gl.bindVertexArray(boats);
  for (const who of ['raft', 'ship']) {
    const b = said.boats[who];
    told(gl, m, { ...values, seen: sees, stands_: standing(state[who], who === 'raft' ? 1.8 : 10).m });
    gl.drawArrays(gl.TRIANGLES, b.first, b.count);
  }
}

function eyeAt() {
  if (state.on === 'raft' || state.on === 'ship') state.eye = standing(state[state.on], state.on === 'raft' ? 1.8 : 10).to(state.on === 'raft' && Views[state.view].back ? [0.75, Stands.raft[1], -Views[state.view].back] : Stands[state.on]);
  if (state.on === 'walk') state.eye[1] = Math.max(bedOn(state.eye[0], state.eye[2]), level() - 1.2) + 1.62;
}

function draw() {
  const wide = Math.round(canvas.clientWidth * Math.min(devicePixelRatio, 2)), high = Math.round(canvas.clientHeight * Math.min(devicePixelRatio, 2));
  if (canvas.width !== wide || canvas.height !== high) [canvas.width, canvas.height] = [wide, high];
  eyeAt();
  const f = framed(wide, high), eye = state.eye, way = [Math.sin(state.yaw) * Math.cos(state.pitch), Math.sin(state.pitch), Math.cos(state.yaw) * Math.cos(state.pitch)], l = light(), sees = eyeMatrix(eye, way, state.fov, wide / high, Near, Far), cost = { spires: 0, shade: 0 };
  gl.enable(gl.DEPTH_TEST);
  gl.disable(gl.BLEND);
  gl.disable(gl.CULL_FACE);
  shades.forEach((s, k) => {
    const middle = k ? [said.middle[0], 20, said.middle[1]] : [eye[0], 5, eye[2]].map((v, c) => (c === 1 ? v : Math.round((v + way[c] * NearHalf * 0.55) / 12) * 12)), key = [state.light, state.kind, ...middle].join();
    if (k && s.told === key) return;
    s.told = key;
    s.seen = sunMatrix(l.sunWay, middle, s.size, s.size * 3 + 160);
    gl.bindFramebuffer(gl.FRAMEBUFFER, s.into);
    gl.viewport(0, 0, Shade, Shade);
    gl.clear(gl.DEPTH_BUFFER_BIT);
    gl.enable(gl.POLYGON_OFFSET_FILL);
    gl.polygonOffset(k ? 3 : 2.5, 8);
    gl.useProgram(made.cast.p);
    told(gl, made.cast, { seen: s.seen });
    cost.shade += things(s.seen, k ? [said.middle[0], 20, said.middle[1]] : eye, 1);
    gl.useProgram(made.scrubCast.p);
    told(gl, made.scrubCast, { seen: s.seen, clock: state.clock });
    gl.bindVertexArray(scrub);
    gl.drawArraysInstanced(gl.TRIANGLES, 0, Cards[1] * 6, said.scrub);
    if (!k) floats(made.boatCast, s.seen, {});
    gl.disable(gl.POLYGON_OFFSET_FILL);
  });
  const values = {
    eye, clock: state.clock, sunWay: l.sunWay, sunLight: l.sun, skyMean: l.mean, skyRise: l.rise, skyBend: [0, 0, 0], high: l.high_, low: l.low, glow: l.glow, haze: [l.haze, 120, 0, 0], clouds: l.clouds, ember: [0, 0, 0, 0], firstStar: [0, 1, 0, 0], discTint: l.sun, skyTurn: [0, 0], disc: 0, stars: 0, dotted: 0,
    nearShade: shades[0].picture, farShade: shades[1].picture, folkShade: none, ringShade: none, nearSun: shades[0].seen, farSun: shades[1].seen, folks: 0, ringed: 0, shadeStep: [1 / Shade, 1 / Shade], plainly: 0, lampLight: air, lampWay: air,
    bedMap, bedAt: [Half, said.bed.step, n, 0], level: level(), looks, stoneOff, stoneAt: [said.off.x, said.off.z, said.off.n * said.off.step, state.tide],
    _RockOld: [0.52, 0.485, 0.42, 1], _RockDark: [0.21, 0.198, 0.178, 1], _RockFresh: [0.70, 0.64, 0.54, 1], _RockSoft: [0.31, 0.205, 0.135, 1], _RockTurf: [0.085, 0.115, 0.034, 1],
    _SkyHere: [l.shut, 0, l.shut, 0], _SunDim: l.shut ? 0.35 : 1, screen: [wide, high], ahead: way, lens: [2 * Far * Near, Far + Near, Far - Near, high / wide],
  };
  const on = (m, more = {}) => {
    gl.useProgram(m.p);
    told(gl, m, { ...values, seen: sees.seen, ...more });
  };
  const afar = Math.hypot(eye[0] - said.middle[0], eye[1], eye[2] - said.middle[1]) > 520, cards = Cards[afar ? 1 : 0];
  cost.scrub = cards * 2 * said.scrub;
  const standsInIt = (last) => {
    on(made.rock, { last });
    cost.spires = things(sees.seen, eye, 0);
    floats(made.boat, sees.seen, { ...values, last });
    on(made.scrub, { last });
    gl.bindVertexArray(scrub);
    gl.drawArraysInstanced(gl.TRIANGLES, 0, cards * 6, said.scrub);
    on(made.bed, { rings: Bed, last });
    gl.bindVertexArray(bed.vao);
    gl.drawElements(gl.TRIANGLES, bed.count, gl.UNSIGNED_INT, 0);
  }, skied = (last) => {
    gl.depthFunc(gl.LEQUAL);
    on(made.sky, { back: sees.back, last });
    gl.bindVertexArray(empty);
    gl.drawArrays(gl.TRIANGLES, 0, 3);
    gl.depthFunc(gl.LESS);
  };
  gl.bindFramebuffer(gl.FRAMEBUFFER, f.into);
  gl.viewport(0, 0, wide, high);
  gl.clearColor(0.5, 0.65, 0.8, 1);
  gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT);
  standsInIt(0);
  skied(0);
  gl.bindFramebuffer(gl.FRAMEBUFFER, null);
  gl.viewport(0, 0, wide, high);
  gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT);
  standsInIt(1);
  on(made.water, { rings: Water, scene: f.scene, depths: f.depths });
  gl.bindVertexArray(sea.vao);
  gl.drawElements(gl.TRIANGLES, sea.count, gl.UNSIGNED_INT, 0);
  skied(1);
  window.shown.cost = cost;
}

function stepped() {
  if (state.on === 'raft' || state.on === 'ship') {
    state.from = state.on;
    state.on = 'walk';
    const b = state[state.from];
    let best = null;
    for (let r = 3; r < 140 && !best; r += 3) for (let a = 0; a < 24; a++) {
      const x = b.x + Math.sin(a * 15 * rad) * r, z = b.z + Math.cos(a * 15 * rad) * r;
      if (level() - bedOn(x, z) < 0.9 && stoneBy(x, z) > 1) best = [x, 0, z];
    }
    if (best) state.eye = best;
    else state.on = state.from;
  } else if (state.on === 'walk') state.on = state.from ?? 'raft';
}
function pressed(k) {
  if (k >= '1' && k <= '7') go(+k - 1);
  if (k === 't') state.light = (state.light + 1) % Lights.length;
  if (k === 'h') state.wantsTide = 1 - state.wantsTide;
  if (k === 'e') stepped();
  for (const b of document.querySelectorAll('#keys button')) b.setAttribute('aria-pressed', b.dataset.key === String(state.view + 1) || (b.dataset.key === 'h' && state.wantsTide === 1));
}
addEventListener('keydown', (e) => {
  if (e.ctrlKey || e.metaKey) return;
  const k = e.key.toLowerCase();
  state.keys.add(k);
  if (!e.repeat) pressed(k);
});
addEventListener('keyup', (e) => state.keys.delete(e.key.toLowerCase()));
addEventListener('blur', () => state.keys.clear());
for (const b of document.querySelectorAll('#keys button')) b.onclick = () => (pressed(b.dataset.key), b.blur());
canvas.onpointerdown = (e) => canvas.setPointerCapture(e.pointerId);
canvas.onpointermove = (e) => {
  if (!canvas.hasPointerCapture(e.pointerId)) return;
  state.yaw -= (e.movementX * state.fov) / 14000;
  state.pitch = Math.max(-1.5, Math.min(1.5, state.pitch + (e.movementY * state.fov) / 14000));
};

function moved(dt) {
  const k = state.keys, held = (...names) => names.some((x) => k.has(x)), f = held('w', 'arrowup') - held('s', 'arrowdown'), s = held('d', 'arrowright') - held('a', 'arrowleft'), fast = k.has('shift');
  state.tide += Math.sign(state.wantsTide - state.tide) * Math.min(Math.abs(state.wantsTide - state.tide), dt / 4);
  for (const who of ['raft', 'ship']) {
    const b = state[who], mine = state.on === who, needs = said.draws[who] + 0.15, long = who === 'raft' ? 2 : 13, wide = who === 'raft' ? 1.4 : 3.6;
    const wants = mine ? f * (who === 'raft' ? 2.6 : 5) * (fast ? 4 : 1) : 0;
    b.speed += (wants - b.speed) * Math.min(1, dt * (who === 'raft' ? 1.2 : 0.5));
    const turn = mine ? s * dt * (who === 'raft' ? 0.7 : 0.22) : 0;
    if (mine) state.yaw += turn;
    b.way += turn;
    const x = b.x + Math.sin(b.way) * b.speed * dt, z = b.z + Math.cos(b.way) * b.speed * dt, ends = [1, 0, -1].map((e) => [x + Math.sin(b.way) * long * e, z + Math.cos(b.way) * long * e]);
    if (ends.every(([p, q]) => level() - bedOn(p, q) > needs && stoneBy(p, q) > wide)) [b.x, b.z] = [x, z];
    else b.speed = 0;
  }
  if (state.on === 'fly' || state.on === 'walk') {
    const flies = state.on === 'fly', pace = (flies ? Math.max(6, state.eye[1] * 0.6) : 3.2) * (fast ? 4 : 1) * dt, up = flies ? Math.sin(state.pitch) : 0, flat = flies ? Math.cos(state.pitch) : 1, x = state.eye[0] + (Math.sin(state.yaw) * flat * f + Math.cos(state.yaw) * s) * pace, z = state.eye[2] + (Math.cos(state.yaw) * flat * f - Math.sin(state.yaw) * s) * pace;
    if (flies || (level() - bedOn(x, z) < 1.25 && stoneBy(x, z) > 0.4)) [state.eye[0], state.eye[2]] = [x, z];
    if (flies) state.eye[1] = Math.max(level() + 1, Math.max(bedOn(x, z) + 1, state.eye[1] + up * f * pace));
  }
}
let last = performance.now();
function turn(t) {
  const dt = Math.min(0.1, (t - last) / 1000);
  last = t;
  state.clock += dt;
  moved(dt);
  if (!state.held) draw();
  requestAnimationFrame(turn);
}

window.shown = { state, go, pressed, draw, said, bedOn, stoneBy, level, moved, channelAt };
state.tide = 1;
go(0);
pressed('1');
draw();
wait.remove();
window.shown.ready = true;
requestAnimationFrame(turn);
