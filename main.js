// The ice cave (#1761), to row about in: keys 1 to 6 a view each, T the light; W A S D rows, one looks by dragging. The ice, the drift and the boats are drawn upside down first for the water to mirror, then into a picture with its depth for the water to be looked through; then all to the screen, the water over it. The eye gets used to the dark inside, slowly, and no more than it says in `used`.
import { eyeMatrix, linked, mirrored, program, sunMatrix, texture, told, within } from './walk/gl.js';
import * as paint from './paint.js';
import { Lights, Views } from './places.js';

const canvas = document.getElementById('picture'), gl = canvas.getContext('webgl2', { antialias: true, alpha: false, powerPreference: 'high-performance' }), wait = document.getElementById('wait');
gl.getExtension('EXT_color_buffer_float') ?? gl.getExtension('EXT_color_buffer_half_float');
const Shade = 2048, NearHalf = 70, FarHalf = 330, Near = 0.12, Far = 14000, Water = [512, 0.35, 0.026, 0], WaterRings = 400, rad = Math.PI / 180, level = 0;
const state = { view: 0, light: 0, on: 'raft', eye: [0, 0, 0], yaw: 0, pitch: 0, fov: 60, keys: new Set(), clock: 40, held: false, eyes: 1, raft: { x: 0, z: 0, way: 0, speed: 0 }, ship: { x: -150, z: -905, way: 1.2, speed: 0 } };

const got = async (name) => {
  const raw = await (await fetch(`${name}.gz`)).arrayBuffer(), first = new Uint8Array(raw, 0, 2);
  return first[0] === 31 && first[1] === 139 ? new Response(new Blob([raw]).stream().pipeThrough(new DecompressionStream('gzip'))).arrayBuffer() : raw;
};
const [saidRaw, wallRaw, wallTris, caveRaw, caveTris, lightRaw, driftRaw, driftTris, onRaw, siltRaw, offRaw, boatsRaw] = await Promise.all(['said.json', 'wall.bin', 'wall-tris.bin', 'cave.bin', 'cave-tris.bin', 'cave-light.bin', 'drift.bin', 'drift-tris.bin', 'onwater.bin', 'silt.bin', 'off.bin', 'boats.bin'].map(got));
const said = JSON.parse(new TextDecoder().decode(saidRaw));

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
const corner = [[0, 3, gl.FLOAT, false, 0], [1, 3, gl.BYTE, true, 12], [2, 4, gl.UNSIGNED_BYTE, true, 16]], iced = [[0, 3, gl.FLOAT, false, 0], [1, 3, gl.BYTE, true, 12], [2, 3, gl.FLOAT, false, 16], [3, 3, gl.FLOAT, false, 28]];
const sea = ringsMade(Water[0], WaterRings), wallVao = layered(buffer(wallRaw), iced, 40, buffer(wallTris, gl.ELEMENT_ARRAY_BUFFER)), wallCount = wallTris.byteLength / 4, caveCount = caveTris.byteLength / 4;
const caveCorners = buffer(caveRaw), caveIndex = buffer(caveTris, gl.ELEMENT_ARRAY_BUFFER), caveLight = buffer(lightRaw), caves = [0, 1, 2].map((l) => {
  const vao = layered(caveCorners, iced, 40, caveIndex);
  gl.bindBuffer(gl.ARRAY_BUFFER, caveLight);
  for (const [at, size, type, from] of [[4, 4, gl.BYTE, 0], [5, 3, gl.UNSIGNED_BYTE, 4 + 8 * l], [6, 3, gl.UNSIGNED_BYTE, 8 + 8 * l]]) {
    gl.enableVertexAttribArray(at);
    gl.vertexAttribPointer(at, size, type, true, 28, from);
  }
  return vao;
});
const driftVao = layered(buffer(driftRaw), [[0, 3, gl.FLOAT, false, 0], [1, 3, gl.BYTE, true, 12], [2, 3, gl.FLOAT, false, 16]], 28, buffer(driftTris, gl.ELEMENT_ARRAY_BUFFER)), driftCount = driftTris.byteLength / 4, boats = layered(buffer(boatsRaw), corner, 20), empty = gl.createVertexArray();
const stoneOff = texture(gl, { wide: said.off.wide, deep: said.off.tall, inside: gl.R8, format: gl.RED, type: gl.UNSIGNED_BYTE, data: new Uint8Array(offRaw), filter: gl.LINEAR });
const onWater = texture(gl, { wide: 34, deep: 201, inside: gl.RGBA8, format: gl.RGBA, type: gl.UNSIGNED_BYTE, data: new Uint8Array(onRaw), filter: gl.LINEAR });
const silted = texture(gl, { wide: said.silt.wide, deep: said.silt.wide, inside: gl.RG8, format: gl.RG, type: gl.UNSIGNED_BYTE, data: new Uint8Array(siltRaw), filter: gl.LINEAR });
gl.generateMipmap(gl.TEXTURE_2D);
gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_MIN_FILTER, gl.LINEAR_MIPMAP_LINEAR);
const shades = [NearHalf, FarHalf].map((size) => {
  const picture = texture(gl, { wide: Shade, deep: Shade, inside: gl.DEPTH_COMPONENT24, format: gl.DEPTH_COMPONENT, type: gl.UNSIGNED_INT, filter: gl.LINEAR, compare: true }), into = gl.createFramebuffer();
  gl.bindFramebuffer(gl.FRAMEBUFFER, into);
  gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.DEPTH_ATTACHMENT, gl.TEXTURE_2D, picture, 0);
  return { size, picture, into, told: '' };
});
const none = texture(gl, { wide: 1, deep: 1, inside: gl.DEPTH_COMPONENT24, format: gl.DEPTH_COMPONENT, type: gl.UNSIGNED_INT, data: new Uint32Array([4294967295]), filter: gl.NEAREST, compare: true });
const air = texture(gl, { wide: 1, deep: 1, high: 1, inside: gl.RGBA8, format: gl.RGBA, type: gl.UNSIGNED_BYTE, data: new Uint8Array(4), filter: gl.NEAREST });

const frames = {};
function framed(name, wide, high) {
  const was = frames[name];
  if (was && was.wide === wide && was.high === high) return was;
  if (was) {
    for (const t of [was.scene, was.depths]) gl.deleteTexture(t);
    gl.deleteFramebuffer(was.into);
  }
  const into = gl.createFramebuffer(), scene = texture(gl, { wide, deep: high, inside: gl.RGBA16F, format: gl.RGBA, type: gl.HALF_FLOAT, filter: gl.LINEAR }), depths = texture(gl, { wide, deep: high, inside: gl.DEPTH_COMPONENT24, format: gl.DEPTH_COMPONENT, type: gl.UNSIGNED_INT, filter: gl.NEAREST });
  gl.bindFramebuffer(gl.FRAMEBUFFER, into);
  gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.COLOR_ATTACHMENT0, gl.TEXTURE_2D, scene, 0);
  gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.DEPTH_ATTACHMENT, gl.TEXTURE_2D, depths, 0);
  return (frames[name] = { wide, high, into, scene, depths });
}

const off = new Uint8Array(offRaw), on = new Uint8Array(onRaw);
function iceBy(x, z) {
  const i = Math.floor((x - said.off.x) / said.off.step), j = Math.floor((z - said.off.z) / said.off.step);
  let best = i < 0 || j < 0 || i >= said.off.wide || j >= said.off.tall ? (z > -60 ? -1 : 12) : (off[j * said.off.wide + i] / 255) * 13 - 1;
  for (const [a, b, r] of said.solid) if (Math.abs(a - x) < 40 && Math.abs(b - z) < 40) best = Math.min(best, Math.hypot(a - x, b - z) - r);
  return best;
}
function daylit(x, z) {
  const i = Math.round((x - said.onwater.x - 1) / 2), j = Math.round((z - said.onwater.z - 1) / 2);
  if (i < 0 || j < 0 || i >= 34 || j >= 67) return { light: 1, inside: 0 };
  const k = ((state.light * 67 + j) * 34 + i) * 4;
  return { light: [0.3, 0.55, 0.15].reduce((s, w, c) => s + w * (on[k + c] / 255) ** 2 * 2, 0), inside: on[k + 3] / 255 };
}
const used = () => {
  const d = daylit(state.eye[0], state.eye[2]);
  return 1 + d.inside * (Math.min(8, Math.max(1, (0.3 / Math.max(d.light, 1e-4)) ** 0.62)) - 1);
};
function heaved(x, z) {
  const calm = 0.55 - 0.45 * daylit(x, z).inside;
  return [[0.92, 0.39, 17, 0.085], [0.99, -0.12, 9.5, 0.05], [0.6, 0.8, 6.1, 0.03], [0.3, 0.95, 27, 0.07]].reduce((h, [a, b, wide, tall], k) => h + Math.sin(((a * x + b * z) * 2 * Math.PI) / wide - state.clock * Math.sqrt((9.81 * 2 * Math.PI) / wide) + k * 1.7) * tall * calm, 0);
}
function standing(b, long) {
  const s = Math.sin(b.way), c = Math.cos(b.way), h = (f, r) => heaved(b.x + s * f + c * r, b.z + c * f - s * r), y = level + (h(long, 0) + h(-long, 0) + h(0, 1) + h(0, -1)) / 4, pitch = Math.atan2(h(-long, 0) - h(long, 0), 2 * long), roll = Math.atan2(h(0, 1.2) - h(0, -1.2), 2.4) * (long > 5 ? 0.3 : 0.8), cp = Math.cos(pitch), sp = Math.sin(pitch), cr = Math.cos(roll), sr = Math.sin(roll), X = [c * cr + s * sp * sr, sr * cp, -s * cr + c * sp * sr], Y = [-c * sr + s * sp * cr, cr * cp, s * sr + c * sp * cr], Z = [s * cp, -sp, c * cp];
  return { m: new Float32Array([...X, 0, ...Y, 0, ...Z, 0, b.x, y, b.z, 1]), to: ([x, h_, z]) => [b.x + X[0] * x + Y[0] * h_ + Z[0] * z, y + X[1] * x + Y[1] * h_ + Z[1] * z, b.z + X[2] * x + Y[2] * h_ + Z[2] * z] };
}
const drips = new Float32Array(said.drips.flat()), Stands = { raft: [0.75, said.boats.raft.deck + 1.62, 1.15] };

const inAt = (s) => {
  const k = Math.min(said.way.length - 2, Math.max(0, Math.floor(s / 5) + 3)), f = s / 5 + 3 - k;
  return [0, 1].map((c) => said.way[k][c] + (said.way[k + 1][c] - said.way[k][c]) * f);
};
function go(k) {
  const v = Views[k], at = v.into !== undefined ? inAt(v.into) : v.line !== undefined ? [said.line[0] + 3, said.line[1] - v.line] : v.at, to = typeof v.look === 'number' ? inAt(v.look) : v.look, way = Math.atan2(to[0] - at[0], to[1] - at[1]) + (v.turn ?? 0) * rad;
  Object.assign(state, { view: k, on: 'raft', yaw: way, pitch: v.up * rad, fov: v.fov ?? 60 });
  Object.assign(state.raft, { x: at[0], z: at[1], way, speed: 0 });
  eyeAt();
  state.eyes = used();
}

function light() {
  const l = Lights[state.light], a = l.from * rad, h = l.high * rad;
  return { ...l, sunWay: [Math.sin(a) * Math.cos(h), Math.sin(h), Math.cos(a) * Math.cos(h)] };
}

function ices(m, sees, values, shadeOnly) {
  gl.useProgram(m.p);
  told(gl, m, values);
  gl.bindVertexArray(wallVao);
  gl.vertexAttrib4f(4, 0, 0, 1, 0);
  gl.vertexAttrib4f(5, 0, 0, 0, 0);
  gl.vertexAttrib4f(6, 0, 0, 0, 0);
  if (!shadeOnly) {
    gl.enable(gl.POLYGON_OFFSET_FILL);
    gl.polygonOffset(1, 2);
  }
  gl.drawElements(gl.TRIANGLES, wallCount, gl.UNSIGNED_INT, 0);
  if (!shadeOnly) gl.disable(gl.POLYGON_OFFSET_FILL);
  gl.bindVertexArray(caves[state.light]);
  gl.drawElements(gl.TRIANGLES, caveCount, gl.UNSIGNED_INT, 0);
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
  if (state.on === 'raft') state.eye = standing(state.raft, 1.8).to(Stands.raft);
}

function draw() {
  const wide = Math.round(canvas.clientWidth * Math.min(devicePixelRatio, 2)), high = Math.round(canvas.clientHeight * Math.min(devicePixelRatio, 2));
  if (canvas.width !== wide || canvas.height !== high) [canvas.width, canvas.height] = [wide, high];
  eyeAt();
  const f = framed('seen', wide, high), below = framed('below', wide >> 1, high >> 1), eye = state.eye, way = [Math.sin(state.yaw) * Math.cos(state.pitch), Math.sin(state.pitch), Math.cos(state.yaw) * Math.cos(state.pitch)], l = light(), sees = eyeMatrix(eye, way, state.fov, wide / high, Near, Far);
  gl.enable(gl.DEPTH_TEST);
  gl.disable(gl.BLEND);
  gl.disable(gl.CULL_FACE);
  shades.forEach((s, k) => {
    const middle = k ? [0, 60, -60] : [eye[0], 5, eye[2]].map((v, c) => (c === 1 ? v : Math.round((v + way[c] * NearHalf * 0.5) / 12) * 12)), key = [state.light, ...middle].join();
    if (k && s.told === key) return;
    s.told = key;
    s.seen = sunMatrix(l.sunWay, middle, s.size, s.size * 3 + 260);
    gl.bindFramebuffer(gl.FRAMEBUFFER, s.into);
    gl.viewport(0, 0, Shade, Shade);
    gl.clear(gl.DEPTH_BUFFER_BIT);
    gl.enable(gl.POLYGON_OFFSET_FILL);
    gl.polygonOffset(k ? 3 : 2.5, 8);
    ices(made.cast, s.seen, { seen: s.seen }, true);
    gl.bindVertexArray(driftVao);
    gl.drawElements(gl.TRIANGLES, driftCount, gl.UNSIGNED_INT, 0);
    if (!k) floats(made.boatCast, s.seen, {});
    gl.disable(gl.POLYGON_OFFSET_FILL);
  });
  const values = {
    eye, clock: state.clock, sunWay: l.sunWay, sunLight: l.sun, skyMean: l.mean, skyRise: l.rise, skyBend: [0, 0, 0], high: l.high_, low: l.low, glow: l.glow, haze: [l.haze, 120, 0, 0], clouds: l.clouds, ember: [0, 0, 0, 0], firstStar: [0, 1, 0, 0], discTint: l.sun, skyTurn: [0, 0], disc: 0, stars: 0, dotted: 0,
    nearShade: shades[0].picture, farShade: shades[1].picture, folkShade: none, ringShade: none, nearSun: shades[0].seen, farSun: shades[1].seen, folks: 0, ringed: 0, shadeStep: [1 / Shade, 1 / Shade], plainly: 0, lampLight: air, lampWay: air,
    onWater, onAt: [said.onwater.x, said.onwater.z, said.onwater.step, state.light], eyes: state.eyes, dry: -100, level, stoneOff, stoneAt: [said.off.x, said.off.z, said.off.wide * said.off.step, said.off.tall * said.off.step], silted, siltAt: [said.silt.x, said.silt.z, said.silt.size, said.silt.most],
    _SkyHere: [l.shut, 0, l.shut, 0], _SunDim: l.shut ? 0.35 : 1, screen: [wide, high], ahead: way, lens: [2 * Far * Near, Far + Near, Far - Near, high / wide],
  };
  const stands = (last, more = {}, sight = sees.seen) => {
    const all = { ...values, last, seen: sight, ...more };
    floats(made.boat, sight, all);
    ices(made.wall, sight, all);
    gl.useProgram(made.drift.p);
    told(gl, made.drift, all);
    gl.bindVertexArray(driftVao);
    gl.drawElements(gl.TRIANGLES, driftCount, gl.UNSIGNED_INT, 0);
  }, skied = (last) => {
    gl.depthFunc(gl.LEQUAL);
    gl.useProgram(made.sky.p);
    told(gl, made.sky, { ...values, back: sees.back, last });
    gl.bindVertexArray(empty);
    gl.drawArrays(gl.TRIANGLES, 0, 3);
    gl.depthFunc(gl.LESS);
  };
  gl.bindFramebuffer(gl.FRAMEBUFFER, below.into);
  gl.viewport(0, 0, below.wide, below.high);
  gl.clearColor(0, 0, 0, 0);
  gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT);
  stands(0, { eye: [eye[0], -eye[1], eye[2]], dry: -0.45 }, mirrored(sees.seen, level));
  gl.bindFramebuffer(gl.FRAMEBUFFER, f.into);
  gl.viewport(0, 0, wide, high);
  gl.clearColor(0.5, 0.65, 0.8, 1);
  gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT);
  stands(0);
  skied(0);
  gl.bindFramebuffer(gl.FRAMEBUFFER, null);
  gl.viewport(0, 0, wide, high);
  gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT);
  stands(1, { dry: -0.6 });
  gl.useProgram(made.drop.p);
  told(gl, made.drop, { ...values, last: 1, seen: sees.seen });
  gl.uniform4fv(made.drop.at.drips.where, drips);
  gl.bindVertexArray(empty);
  gl.drawArraysInstanced(gl.TRIANGLE_STRIP, 0, 4, 16);
  gl.useProgram(made.water.p);
  told(gl, made.water, { ...values, seen: sees.seen, rings: Water, scene: f.scene, depths: f.depths, turnedOver: below.scene });
  gl.uniform4fv(made.water.at.drips.where, drips);
  gl.bindVertexArray(sea.vao);
  gl.drawElements(gl.TRIANGLES, sea.count, gl.UNSIGNED_INT, 0);
  skied(1);
  window.shown.cost = { triangles: (wallCount + caveCount + driftCount) / 3, eyes: +state.eyes.toFixed(2) };
}

function pressed(k) {
  if (k >= '1' && k <= '6') go(+k - 1);
  if (k === 't') {
    state.light = (state.light + 1) % Lights.length;
    state.eyes = used();
  }
  for (const b of document.querySelectorAll('#keys button')) b.setAttribute('aria-pressed', b.dataset.key === String(state.view + 1));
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
  const k = state.keys, held = (...names) => names.some((x) => k.has(x)), f = held('w', 'arrowup') - held('s', 'arrowdown'), s = held('d', 'arrowright') - held('a', 'arrowleft'), fast = k.has('shift'), b = state.raft;
  b.speed += (f * 1.5 * (fast ? 5 : 1) - b.speed) * Math.min(1, dt * 1.2);
  const turn = s * dt * 0.7, way = b.way + turn, x = b.x + Math.sin(way) * b.speed * dt, z = b.z + Math.cos(way) * b.speed * dt, room = (p, q, w) => Math.min(...[2, 0, -2].map((e) => iceBy(p + Math.sin(w) * e, q + Math.cos(w) * e))), was = room(b.x, b.z, b.way);
  if (room(x, z, way) > Math.min(1.3, was + 0.001)) {
    [b.x, b.z, b.way] = [x, z, way];
    state.yaw += turn;
  } else b.speed *= -0.2;
  state.eyes += (used() - state.eyes) * Math.min(1, dt * 0.5);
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

window.shown = { state, go, pressed, draw, said, iceBy, moved, used };
go(0);
pressed('1');
draw();
wait.remove();
window.shown.ready = true;
requestAnimationFrame(turn);
