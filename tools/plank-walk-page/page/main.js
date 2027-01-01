const $ = (id) => document.getElementById(id), view = $('view'), told = JSON.parse($('told').textContent), gl = view.getContext('webgl2', { antialias: false, alpha: false, powerPreference: 'high-performance' });
const Eye = 1.6, ShadeSize = 2048;
const state = { yaw: 0, pitch: 0, keys: new Set(), clock: 20, drawn: 0, light: 'noon', share: 1, still: null, led: false, holds: false, looks: 0 };
const bytes64 = (from) => Uint8Array.from(atob(from.textContent), (c) => c.charCodeAt(0));
const mul = (a, b) => Float32Array.from({ length: 16 }, (_, i) => a[i % 4] * b[i - (i % 4)] + a[(i % 4) + 4] * b[i - (i % 4) + 1] + a[(i % 4) + 8] * b[i - (i % 4) + 2] + a[(i % 4) + 12] * b[i - (i % 4) + 3]);
const norm = (v) => { const l = Math.hypot(...v) || 1; return v.map((x) => x / l); };
const cross = (a, b) => [a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0]], dot = (a, b) => a[0] * b[0] + a[1] * b[1] + a[2] * b[2];

function looking(from, f) {
  const r = norm(cross([0, 1, 0], f)), u = cross(f, r);
  return Float32Array.from([r[0], u[0], f[0], 0, r[1], u[1], f[1], 0, r[2], u[2], f[2], 0, -dot(r, from), -dot(u, from), -dot(f, from), 1]);
}

function program(name, vert, frag) {
  const p = gl.createProgram(), parts = [[gl.VERTEX_SHADER, vert], [gl.FRAGMENT_SHADER, frag]].map(([kind, text]) => {
    const s = gl.createShader(kind);
    gl.shaderSource(s, `#version 300 es\nprecision highp float;\nprecision highp int;\n${text}`);
    gl.compileShader(s);
    gl.attachShader(p, s);
    return s;
  });
  gl.linkProgram(p);
  if (!gl.getProgramParameter(p, gl.LINK_STATUS)) throw new Error(`${name}: ${parts.map((s) => gl.getShaderInfoLog(s)).join('\n')}${gl.getProgramInfoLog(p)}`);
  const at = {};
  for (let i = 0; i < gl.getProgramParameter(p, gl.ACTIVE_UNIFORMS); i++) {
    const u = gl.getActiveUniform(p, i);
    at[u.name] = gl.getUniformLocation(p, u.name);
  }
  return { p, at };
}

function layout(buffer, tris, parts, each) {
  const a = gl.createVertexArray();
  gl.bindVertexArray(a);
  gl.bindBuffer(gl.ARRAY_BUFFER, buffer);
  let off = 0;
  parts.forEach(([size, type, normal], k) => {
    gl.enableVertexAttribArray(k);
    gl.vertexAttribPointer(k, size, type, normal, each, off);
    off += size * (type === gl.FLOAT ? 4 : type === gl.HALF_FLOAT ? 2 : 1);
  });
  if (tris) gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, tris);
  return a;
}

function kept(kind, data, use = gl.STATIC_DRAW) {
  const b = gl.createBuffer();
  gl.bindVertexArray(null);
  gl.bindBuffer(kind, b);
  gl.bufferData(kind, data, use);
  return b;
}

const programs = () => Object.fromEntries(Object.entries(looks).map(([k, l]) => [k, program(k, l.vert, l.frag)]));

const target = { size: '' };

function targets(w, h) {
  if (target.size === `${w} ${h}`) return;
  for (const [kind, x] of target.own ?? []) gl[`delete${kind}`](x);
  target.size = `${w} ${h}`;
  const deep = gl.getExtension('EXT_color_buffer_float') || gl.getExtension('EXT_color_buffer_half_float'), kind = deep ? gl.RGBA16F : gl.RGBA8, most = Math.min(4, gl.getInternalformatParameter(gl.RENDERBUFFER, kind, gl.SAMPLES)[0] ?? 0);
  const [fine, plain, c, d] = [gl.createFramebuffer(), gl.createFramebuffer(), gl.createRenderbuffer(), gl.createRenderbuffer()], t = gl.createTexture();
  gl.bindRenderbuffer(gl.RENDERBUFFER, c);
  gl.renderbufferStorageMultisample(gl.RENDERBUFFER, most, kind, w, h);
  gl.bindRenderbuffer(gl.RENDERBUFFER, d);
  gl.renderbufferStorageMultisample(gl.RENDERBUFFER, most, gl.DEPTH_COMPONENT24, w, h);
  gl.bindFramebuffer(gl.FRAMEBUFFER, fine);
  gl.framebufferRenderbuffer(gl.FRAMEBUFFER, gl.COLOR_ATTACHMENT0, gl.RENDERBUFFER, c);
  gl.framebufferRenderbuffer(gl.FRAMEBUFFER, gl.DEPTH_ATTACHMENT, gl.RENDERBUFFER, d);
  gl.activeTexture(gl.TEXTURE0);
  gl.bindTexture(gl.TEXTURE_2D, t);
  gl.texStorage2D(gl.TEXTURE_2D, 1, kind, w, h);
  for (const [k, v] of [[gl.TEXTURE_MIN_FILTER, gl.LINEAR], [gl.TEXTURE_MAG_FILTER, gl.LINEAR], [gl.TEXTURE_WRAP_S, gl.CLAMP_TO_EDGE], [gl.TEXTURE_WRAP_T, gl.CLAMP_TO_EDGE]]) gl.texParameteri(gl.TEXTURE_2D, k, v);
  if (deep) gl.getExtension('OES_texture_float_linear');
  gl.bindFramebuffer(gl.FRAMEBUFFER, plain);
  gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.COLOR_ATTACHMENT0, gl.TEXTURE_2D, t, 0);
  Object.assign(target, { fine, plain, t, w, h, own: [['Framebuffer', fine], ['Framebuffer', plain], ['Renderbuffer', c], ['Renderbuffer', d], ['Texture', t]] });
}

function resolved() {
  gl.bindFramebuffer(gl.READ_FRAMEBUFFER, target.fine);
  gl.bindFramebuffer(gl.DRAW_FRAMEBUFFER, target.plain);
  gl.blitFramebuffer(0, 0, target.w, target.h, 0, 0, target.w, target.h, gl.COLOR_BUFFER_BIT, gl.NEAREST);
  gl.bindFramebuffer(gl.FRAMEBUFFER, target.fine);
}


const line = Object.assign(game.PlankLine$.fresh(), { from: told.line.from, at: told.line.at.map(flat), seaward: told.line.seaward.map(flat) }), feet = game.PlankFeet$.fresh();
function flat([x, y]) { const v = game.Vector2$.fresh(); [v.x, v.y] = [x, y]; return v; }
function vector([x, y, z]) { const v = game.Vector3$.fresh(); [v.x, v.y, v.z] = [x, y, z]; return v; }
const plain = (v) => [v.x, v.y, v.z];
for (const [a, b, c, d, from, to, open, landing] of told.floors) feet.floors.push(Object.assign(game.PlankFloor$.fresh(), { a: flat(a), b: flat(b), c: flat(c), d: flat(d), from, to, open: !!open, landing: !!landing }));
Object.assign(feet, { shoreFrom: told.shore.from, shoreEvery: told.shore.every, shore: Float32Array.from(told.shore.face) });
const tread = game.PlankTread$.make(told.boards.map(([a, b, wideA, wideB, thick, own, from, to, offA, offB, kind, first, last]) => Object.assign(game.PlankBoard$.fresh(), { a: vector(a), b: vector(b), wideA: flat(wideA), wideB: flat(wideB), thick, own, from, to, offA, offB, kind, first, last })), Float32Array.from(told.beams));
for (const [along_, off, up] of told.pebbles) tread.pebbles.push(Object.assign(game.PlankPebble$.fresh(), { along: along_, off, up }));
const me = game.PlankBody$.fresh(), other = game.PlankBody$.fresh();
let second = false, secondOn = 0, rings = 0;

function stand(place) {
  state.still = place.boat ? place : null;
  const d = norm(ahead_(place.eye, place.at));
  [state.yaw, state.pitch, state.led] = [Math.atan2(d[0], d[2]), Math.asin(d[1]), false];
  if (!place.boat) me.Stand(feet, vector([place.eye[0], place.eye[1] - Eye, place.eye[2]]));
  state.lifted = place.boat ? 0 : place.eye[1] - me.at.y - Eye;
  state.shades = true;
  if (second) joins();
  tell();
}
const wayNear = (p) => told.way.reduce((best, w, k) => (Math.hypot(w[0] - p.x, (w[1] - p.y) * 2, w[2] - p.z) < Math.hypot(told.way[best][0] - p.x, (told.way[best][1] - p.y) * 2, told.way[best][2] - p.z) ? k : best), 0);
function joins() {
  secondOn = Math.min(wayNear(me.at) + 5, told.way.length - 1);
  other.Stand(feet, vector(told.way[secondOn]));
}
function tell() {
  $('led').textContent = state.led ? 'Stop here' : 'Lead me along';
  $('holds').setAttribute('aria-pressed', String(state.holds));
  $('second').setAttribute('aria-pressed', String(second));
}
function lit(name) {
  state.light = name;
  state.shades = true;
  for (const b of $('lights').children) b.setAttribute('aria-pressed', String(b.dataset.light === name));
}
const holding = () => { state.holds = !state.holds; tell(); };
function handled(ear) {
  const press = (into, text, does, light) => { const b = document.createElement('button'); b.type = 'button'; b.textContent = text; b.onclick = does; if (light) b.dataset.light = light; $(into).append(b); };
  for (const place of told.places) press('places', place.name, () => stand(place));
  for (const [name, light] of Object.entries(lights)) press('lights', light.said, () => lit(name), name);
  lit(/evening|fog|storm/.exec(location.hash)?.[0] ?? 'noon');
  $('led').onclick = () => { if (state.still) stand(told.places[0]); state.led = !state.led; tell(); };
  $('holds').onclick = holding;
  $('second').onclick = () => { second = !second; if (second) joins(); tell(); };
  $('bell').onclick = () => { rings++; ear.play('bell', told.bell, state.eye, 9, 0.9); state.rung = state.clock; };
  $('heard').onclick = () => { ear.turn(!ear.on); $('heard').textContent = ear.on ? 'Sound off' : 'Sound on'; $('heard').setAttribute('aria-pressed', String(ear.on)); };
  addEventListener('keydown', (e) => { if (e.code === 'KeyE' && !e.repeat) holding(); state.keys.add(e.code); if (/^(Key[WASD]|Arrow)/.test(e.code)) { state.led = false; tell(); if (e.code.startsWith('Arrow')) e.preventDefault(); } });
  addEventListener('keyup', (e) => state.keys.delete(e.code));
  addEventListener('blur', () => state.keys.clear());
  view.addEventListener('pointerdown', (e) => { view.setPointerCapture(e.pointerId); view.focus(); state.drag = [e.clientX, e.clientY]; });
  view.addEventListener('pointermove', (e) => {
    if (!state.drag) return;
    state.yaw -= (e.clientX - state.drag[0]) * 0.0042;
    state.pitch = Math.max(-1.45, Math.min(1.3, state.pitch + (e.clientY - state.drag[1]) * 0.0042));
    state.drag = [e.clientX, e.clientY];
  });
  for (const n of ['pointerup', 'pointercancel']) view.addEventListener(n, () => { state.drag = null; });
}

function wished() {
  const k = state.keys, ahead = (k.has('KeyW') || k.has('ArrowUp') ? 1 : 0) - (k.has('KeyS') || k.has('ArrowDown') ? 1 : 0), side = (k.has('KeyD') || k.has('ArrowRight') ? 1 : 0) - (k.has('KeyA') || k.has('ArrowLeft') ? 1 : 0);
  if (!ahead && !side) return [0, 0];
  const pace = (k.has('ShiftLeft') || k.has('ShiftRight') ? 2.4 : 1.5) / Math.hypot(ahead, side);
  return [(Math.sin(state.yaw) * ahead + Math.cos(state.yaw) * side) * pace, (Math.cos(state.yaw) * ahead - Math.sin(state.yaw) * side) * pace];
}
function ledWish(dt) {
  if (me.state === 2) { const x = told.landing[0] - me.at.x, z = told.landing[2] - me.at.z, near = line.Near(me.at), l = Math.hypot(x, z) || 1, out = line.Seaward(near.x), clear = near.y < feet.Shore(near.x) + 3 ? 0.8 : 0; return [x / l + out.x * clear, z / l + out.y * clear]; }
  let k = wayNear(me.at), to = told.way[Math.min(k + 2, told.way.length - 1)];
  const look = told.way[Math.min(k + 8, told.way.length - 1)], x = to[0] - me.at.x, z = to[2] - me.at.z, l = Math.hypot(x, z) || 1;
  if (k >= told.way.length - 2) { state.led = false; tell(); }
  if (!state.drag) { const turn = Math.atan2(look[0] - me.at.x, look[2] - me.at.z) - state.yaw; state.yaw += Math.atan2(Math.sin(turn), Math.cos(turn)) * Math.min(dt * 1.4, 1); state.pitch += (-0.12 - state.pitch) * Math.min(dt * 0.6, 1); }
  return [x / l * 1.4, z / l * 1.4];
}
function secondWish() {
  const goal = Math.min(wayNear(me.at) + 5, told.way.length - 3), here = wayNear(other.at);
  if (Math.abs(goal - here) < 2) return [0, 0];
  const to = told.way[here + Math.sign(goal - here) * 2] ?? told.way[here], x = to[0] - other.at.x, z = to[2] - other.at.z, l = Math.hypot(x, z) || 1, pace = Math.min(1.7, 0.5 + 0.35 * Math.abs(goal - here));
  return [x / l * pace, z / l * pace];
}

async function begin() {
  const all = await new Response(new Blob([bytes64($('made'))]).stream().pipeThrough(new DecompressionStream('gzip'))).arrayBuffer();
  $('made').remove();
  $('told').remove();
  const F = gl.FLOAT, B = gl.BYTE, U = gl.UNSIGNED_BYTE, H = gl.HALF_FLOAT, part = (name, Kind = Uint8Array) => new Kind(all, told[name].from, told[name].bytes / Kind.BYTES_PER_ELEMENT), Thing = [[3, F, false], [4, B, true], [4, U, true], [4, H, false], [4, H, false]];
  const mesh = (name, parts, each) => ({ a: layout(kept(gl.ARRAY_BUFFER, part(name)), kept(gl.ELEMENT_ARRAY_BUFFER, part(`${name}Tris`)), parts, each), n: told[`${name}Tris`].count });
  const cliff = mesh('cliff', [[3, F, false], [4, B, true], [4, U, true]], 20), thing = (name) => mesh(name, Thing, 36), near = [], middle = [];
  for (let k = 0; k < told.stretches; k++) { near.push(thing(`near${k}`)); middle.push(thing(`middle${k}`)); }
  const far = thing('far'), steps = thing('steps'), boat = thing('boat');
  const people = limbs((v, t) => ({ a: layout(kept(gl.ARRAY_BUFFER, Float32Array.from(v.flatMap((r) => [...r.slice(0, 6), 0, ...r.slice(6), 0.5, 7, 0, 0, 0, 0, 0, 0, 0]))), kept(gl.ELEMENT_ARRAY_BUFFER, Uint32Array.from(t)), [[3, F, false], [4, F, false], [4, F, false], [4, F, false], [4, F, false]], 76), n: t.length }));
  const surf = gl.createTexture(), side = told.map[2];
  gl.bindTexture(gl.TEXTURE_2D, surf);
  gl.pixelStorei(gl.UNPACK_ALIGNMENT, 1);
  gl.texImage2D(gl.TEXTURE_2D, 0, gl.R8, side, side, 0, gl.RED, U, part('surf'));
  for (const [k, v] of [[gl.TEXTURE_MIN_FILTER, gl.LINEAR], [gl.TEXTURE_MAG_FILTER, gl.LINEAR], [gl.TEXTURE_WRAP_S, gl.CLAMP_TO_EDGE], [gl.TEXTURE_WRAP_T, gl.CLAMP_TO_EDGE]]) gl.texParameteri(gl.TEXTURE_2D, k, v);
  const net = [], netTris = [], Net = 220;
  for (let j = 0; j <= Net; j++) for (let i = 0; i <= Net; i++) { const s = (v) => { const t = v / Net * 2 - 1; return Math.sign(t) * (0.35 * Math.abs(t) + 1.75 * Math.abs(t) ** 3); }; net.push(s(i), s(j)); }
  for (let j = 0; j < Net; j++) for (let i = 0; i < Net; i++) { const a = j * (Net + 1) + i; netTris.push(a, a + Net + 1, a + 1, a + 1, a + Net + 1, a + Net + 2); }
  const sea = { a: layout(kept(gl.ARRAY_BUFFER, Float32Array.from(net)), kept(gl.ELEMENT_ARRAY_BUFFER, Uint32Array.from(netTris)), [[2, F, false]], 8), n: netTris.length };
  const roots = (rows) => { const a = layout(kept(gl.ARRAY_BUFFER, Float32Array.from(rows.flat())), null, [[4, F, false]], 16); gl.bindVertexArray(a); gl.vertexAttribDivisor(0, 1); gl.bindVertexArray(null); return { a, n: rows.length }; };
  const luck = (n) => { const v = Math.sin(n * 91.7 + 3.1) * 43758.5453; return v - Math.floor(v); };
  const sprays = roots(Array.from({ length: 130 }, (_, k) => { const s = -34 + 158 * (Math.floor(k / 3) + luck(Math.floor(k / 3))) / 44, p = line.Place(s, 0, feet.Shore(s) + 0.5 + 1.4 * luck(k + 500)); return [p.x + luck(k + 9), 0, p.z + luck(k + 19), luck(Math.floor(k / 3)) + 0.004 * luck(k + 31)]; }));
  const gulls = roots(Array.from({ length: 13 }, (_, k) => { const s = 4 + 8 * k, p = line.Place(s, 0, 15 + 12 * luck(k)); return [p.x, 9 + 15 * luck(k + 50) + (k % 5 === 0 ? 22 : 0), p.z, luck(k + 90)]; }));
  const drops = layout(kept(gl.ARRAY_BUFFER, Float32Array.from(Array.from({ length: 5200 }, (_, k) => { const n = k >> 1; return [luck(n), luck(n + 7000), luck(n + 14000), luck(n + 21000)]; }).flat())), null, [[4, F, false]], 16);
  const moteRoom = kept(gl.ARRAY_BUFFER, 32 * 400, gl.DYNAMIC_DRAW), moteA = layout(moteRoom, null, [[4, F, false], [4, F, false]], 32), motes = [];
  const made = programs(), empty = gl.createVertexArray(), shade = gl.createTexture(), shadeTo = gl.createFramebuffer();
  gl.bindTexture(gl.TEXTURE_2D, shade);
  gl.texImage2D(gl.TEXTURE_2D, 0, gl.DEPTH_COMPONENT24, ShadeSize, ShadeSize, 0, gl.DEPTH_COMPONENT, gl.UNSIGNED_INT, null);
  for (const [k, v] of [[gl.TEXTURE_MIN_FILTER, gl.LINEAR], [gl.TEXTURE_MAG_FILTER, gl.LINEAR], [gl.TEXTURE_COMPARE_MODE, gl.COMPARE_REF_TO_TEXTURE], [gl.TEXTURE_COMPARE_FUNC, gl.LEQUAL], [gl.TEXTURE_WRAP_S, gl.CLAMP_TO_EDGE], [gl.TEXTURE_WRAP_T, gl.CLAMP_TO_EDGE]]) gl.texParameteri(gl.TEXTURE_2D, k, v);
  gl.bindFramebuffer(gl.FRAMEBUFFER, shadeTo);
  gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.DEPTH_ATTACHMENT, gl.TEXTURE_2D, shade, 0);
  gl.drawBuffers([gl.NONE]);
  gl.bindFramebuffer(gl.FRAMEBUFFER, null);

  const ear = hearing(), Still = Float32Array.from([1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1]), values = { put: Still, map: [told.map[0], told.map[1], 0], beams: new Float32Array(64), pressed: new Float32Array(24) }, Samplers = { shade: 1, surf: 2, lit: 0 };
  function use(one) {
    gl.useProgram(one.p);
    for (const [k, where] of Object.entries(one.at)) {
      const v = values[k];
      if (k in Samplers) gl.uniform1i(where, Samplers[k]);
      else if (k.endsWith('[0]')) gl.uniform4fv(where, values[k.slice(0, -3)]);
      else if (v === undefined) throw new Error(`nobody says ${k}`);
      else if (v.length === 16) gl.uniformMatrix4fv(where, false, v);
      else if (v.length) gl[`uniform${v.length}fv`](where, v);
      else gl.uniform1f(where, v);
    }
  }
  const drawnAs = (m) => { gl.bindVertexArray(m.a); gl.drawElements(gl.TRIANGLES, m.n, gl.UNSIGNED_INT, 0); };
  function walkDrawn(eye, one, crowd) {
    const middles = near.map((_, k) => { const s = Math.min(k * 13 + 6.5, told.length), p = line.Place(s, 28, 0); return Math.hypot(p.x - eye[0], p.y - eye[1], p.z - eye[2]); }), least = Math.min(...middles);
    if (least > 116) drawnAs(far);
    else middles.forEach((d, k) => drawnAs(d < 33 ? near[k] : middle[k]));
    drawnAs(steps);
    for (const [name, put] of crowd) { gl.uniformMatrix4fv(one.at.put, false, put); drawnAs(people[name]); }
    gl.uniformMatrix4fv(one.at.put, false, Still);
  }
  function shaded(eye, crowd) {
    const wide = state.still ? 105 : 27, sun = values.sunWay, mid = state.still ? [34, 26, 4] : eye.map((v, k) => Math.round((v + (k === 1 ? 0 : 0)) * 0.5) * 2), cam = looking(mid.map((v, k) => v + sun[k] * 100), sun.map((v) => -v)), box = Float32Array.from([1 / wide, 0, 0, 0, 0, 1 / wide, 0, 0, 0, 0, 1 / 100, 0, 0, 0, -1, 1]);
    values.toShade = values.seen = mul(box, cam);
    gl.bindFramebuffer(gl.FRAMEBUFFER, shadeTo);
    gl.viewport(0, 0, ShadeSize, ShadeSize);
    gl.activeTexture(gl.TEXTURE1);
    gl.bindTexture(gl.TEXTURE_2D, null);
    gl.clear(gl.DEPTH_BUFFER_BIT);
    gl.enable(gl.POLYGON_OFFSET_FILL);
    gl.polygonOffset(1.5, 2);
    use(made.shadowCliff);
    drawnAs(cliff);
    use(made.shadow);
    walkDrawn(eye, made.shadow, crowd);
    gl.disable(gl.POLYGON_OFFSET_FILL);
    gl.bindFramebuffer(gl.FRAMEBUFFER, null);
  }
  const Drift = [0.9, 0, -0.44];
  function dusts(t, loud) {
    const p = line.Place(t.along, t.up, t.off);
    for (let k = 0; k < 7 + 6 * loud; k++) motes.push({ at: [p.x + 0.5 * (luck(state.clock * 7 + k) - 0.5), p.y - 0.03, p.z + 0.5 * (luck(state.clock * 9 + k * 3) - 0.5)], v: [0.1 * (luck(k + state.clock) - 0.5), -0.2 - 0.5 * luck(k * 5), 0.1 * (luck(k * 9) - 0.5)], size: 0.006 + 0.012 * luck(k * 13), life: 0, long: 1.6 + luck(k), tint: [0.4, 0.34, 0.26, 0.55], falls: 0.7 });
  }
  function splashed(p, big) { for (let k = 0; k < (big ? 70 : 9); k++) { const a = luck(k) * 6.28, s = (big ? 2.4 : 0.8) * luck(k + 40); motes.push({ at: [p[0], 0.1, p[2]], v: [Math.cos(a) * s, (big ? 5.5 : 2) * (0.4 + luck(k + 80)), Math.sin(a) * s], size: (big ? 0.09 : 0.03) * (0.5 + luck(k + 120)), life: 0, long: 1.5, tint: [0.85, 0.9, 0.92, 0.8], falls: 9.8 }); } }
  function moted(dt) {
    for (const m of motes) { m.life += dt; m.v[1] -= m.falls * dt; for (let k = 0; k < 3; k++) m.at[k] += (m.v[k] + (m.falls < 5 ? Drift[k] * 0.05 * values.gust : 0)) * dt; }
    for (let k = motes.length - 1; k >= 0; k--) if (motes[k].life > motes[k].long) motes.splice(k, 1);
    const rows = motes.slice(-380).map((m) => [...m.at, m.size, ...m.tint.slice(0, 3), m.tint[3] * (1 - m.life / m.long)]);
    for (const one of tread.pebbles) if (!one.fallen) { const t = Math.max(0, one.gone - 0.7), p = line.Place(one.along, game.PlankTread$.PebbleUp(one), one.off + Math.min(one.gone, 0.7) * 0.3 + t * 0.4); rows.push([p.x, p.y, p.z, 0.05, 0.3, 0.28, 0.24, 1]); }
    return rows.slice(-400);
  }
  let walked = 0, walked2 = 0, moving = 0, moving2 = 0, facing2 = 0, was = [0, 0], splashes = 0;
  function step(dt) {
    const light = lights[state.light], gust = game.PlankWind$.Gust(state.clock, light.wind), along_ = line.Near(me.at).x, onIt = me.state === 0 && along_ > 0 && me.at.y > 20, holds = state.holds && onIt;
    values.gust = gust;
    const share = me.state === 0 ? game.PlankWind$.Pace(onIt ? gust : 0, light.wet, holds) : 1, wish = state.led ? ledWish(dt) : wished();
    if (state.led && gust > 7 && onIt && !state.holds) holding();
    me.holds = holds;
    me.Step(dt, feet, line, flat(wish), share, onIt ? game.PlankWind$.PressesOut(gust, holds) : 0, second ? other : null);
    const now = [me.at.x, me.at.z], far_ = Math.hypot(now[0] - was[0], now[1] - was[1]);
    was = now;
    moving += (Math.min(far_ / dt / 1.2, 1) - moving) * Math.min(dt * 8, 1);
    walked += far_ / 1.36;
    if (me.splashes !== splashes) { splashes = me.splashes; splashed(plain(me.at), true); ear.play('splash', plain(me.at), state.eye, 6, 1); }
    const loads = [];
    const load = (b) => { const n = line.Near(b.at); if (b.state === 0 && n.x > -0.1 && b.at.y > 20) loads.push(Object.assign(game.PlankLoad$.fresh(), { along: n.x, off: n.y, weight: 1, lands: b.lands })); };
    load(me);
    if (second) {
      const a = [other.at.x, other.at.z], w = secondWish();
      other.Step(dt, feet, line, flat(w), game.PlankWind$.Pace(gust, light.wet, true) || 0.3, 0, me);
      const b = Math.hypot(other.at.x - a[0], other.at.z - a[1]);
      walked2 += b / 1.36;
      moving2 += (Math.min(b / dt / 1.1, 1) - moving2) * Math.min(dt * 8, 1);
      const way = Math.hypot(...w) > 0.1 ? Math.atan2(w[0], w[1]) : Math.atan2(me.at.x - other.at.x, me.at.z - other.at.z), turn = way - facing2;
      facing2 += Math.atan2(Math.sin(turn), Math.cos(turn)) * Math.min(dt * 4, 1);
      load(other);
    }
    tread.Step(dt, loads);
    for (const t of tread.told) {
      const p = plain(line.Place(t.along, t.up, t.off));
      if (t.what === 0) ear.play('creak', p, state.eye, 2.2, 0.55 * t.loud, 0.8 + 0.45 * t.own);
      if (t.what === 1) ear.play('knock', p, state.eye, 2, 0.75 * t.loud, 0.85 + 0.35 * t.own);
      if (t.what === 2) dusts(t, t.loud);
      if (t.what === 3) ear.play('stone', p, state.eye, 2, 0.6);
      if (t.what === 5) { ear.play('plop', p, state.eye, 14, 0.5); splashed(p, false); }
    }
    if (me.lands && !loads.length) ear.play('stone', plain(me.at), state.eye, 2, 0.16, 0.5);
    values.beams.fill(0);
    values.beams.set(tread.beamAt.slice(0, 64));
    values.pressed.fill(-9);
    let k = 0;
    tread.boardAt.forEach((v, n) => { if (Math.abs(v) > 2e-4 && k < 6) { values.pressed.set([n + 1, v, 0, 0], k * 4); k++; } });
    return gust;
  }
  function reaching(b, facing, ahead) { const n = line.Near(b.at), s = n.x + ahead; if (s < 0.4 || s > told.length - 3 || b.at.y < 20) return null; const near_ = told.pins.reduce((best, p, k) => { const d = Math.hypot(p[0] - b.at.x, p[2] - b.at.z); return d < best[0] ? [d, k] : best; }, [99, 0])[1], up = b.at.y + 0.93, inner = plain(line.Place(s, up, 0)), out = line.Seaward(s), right = [Math.cos(facing), -Math.sin(facing)], side = out.x * right[0] + out.y * right[1] > 0 ? -1 : 1, pin = told.pins[near_], off = (pin[0] - inner[0]) * out.x + (pin[2] - inner[2]) * out.y; return { side, at: plain(line.Place(s, up, off + 0.02)) }; }
  let last = 0, shadeFrom = null;
  function draw(now) {
    const dt = Math.min(Math.max((now - last) / 1000, 0.001), 0.05), light = lights[state.light];
    last = now;
    state.clock += dt;
    const gust = step(dt), gives = me.state === 0 && me.at.y > 20 ? (() => { const n = line.Near(me.at); return tread.Gives(n.x, n.y); })() : 0;
    if (me.state !== 0 || moving > 0.2 && state.keys.size + (state.led ? 1 : 0)) state.lifted = (state.lifted ?? 0) * Math.exp(-dt * 2);
    const sways = game.PlankWind$.PressesOut(gust, me.holds) * 0.05, out = line.Seaward(line.Near(me.at).x);
    let eye = [me.at.x + out.x * sways, me.at.y + (me.state === 2 ? 0.32 : Eye) + (state.lifted ?? 0) + gives * 1.6 - 0.018 * moving * Math.abs(Math.sin(walked * 6.283)), me.at.z + out.y * sways];
    if (state.still) { const p = state.still.eye, t = state.clock; eye = [p[0], p[1] + 0.34 * Math.sin(-0.075 * p[0] - 0.052 * p[2] - t * 0.95), p[2]]; }
    state.eye = eye;
    const under = eye[1] < -0.05;
    Object.assign(values, light, { sunWay: norm(light.sunWay), clock: state.clock, eye, lampAt: told.lamp, cloth: game.PlankWind$.ClothLifts(gust), gustWay: norm([0.75, 0.12, -0.35]), wind: gust, shadeAt: eye, shadeWide: 27 });
    if (state.rung && state.clock - state.rung < 3) values.lampLight = light.lampLight;
    if (under) Object.assign(values, { hazeFar: 5, hazeLight: light.skyLow.map((v, k) => v * [0.12, 0.6, 0.66][k]), wet: 0 });
    const crowd = second ? posed([other.at.x, other.at.y + (() => { const n = line.Near(other.at); return other.at.y > 20 && n.x > 0 ? tread.Gives(n.x, n.y) : 0; })(), other.at.z], facing2, walked2, moving2, reaching(other, facing2, 0.28), [0, 0, 0], false) : [];
    if (me.holds && !state.still) { const r = reaching(me, state.yaw, 0.42); if (r) { const f = [Math.sin(state.yaw), 0, Math.cos(state.yaw)], rt = [f[2], 0, -f[0]], shoulder = plus(plus([eye[0], eye[1] - 0.3, eye[2]], rt, 0.2 * r.side), f, -0.06), [elbow, wrist] = bent(shoulder, r.at, 0.34, 0.3, [0, -1, 0]); crowd.push(['upper', along(shoulder, elbow, f)], ['lower', along(elbow, wrist, f)], ['hand', along(wrist, plus(wrist, f, 1), [0, 1, 0])]); } }
    gl.enable(gl.DEPTH_TEST);
    gl.disable(gl.BLEND);
    if (state.shades || !shadeFrom || Math.hypot(...ahead_(shadeFrom, eye)) > 2.5 || crowd.length && state.drawn % 2 === 0) { shaded(eye, crowd); [shadeFrom, state.shades] = [eye, false]; }
    const ratio = Math.min(devicePixelRatio || 1, 1.5) * state.share, w = Math.round(view.clientWidth * ratio), h = Math.round(view.clientHeight * ratio);
    if (view.width !== w || view.height !== h) [view.width, view.height] = [w, h];
    const way = [Math.sin(state.yaw) * Math.cos(state.pitch), Math.sin(state.pitch), Math.cos(state.yaw) * Math.cos(state.pitch)], cam = looking(eye, way), tall = Math.tan((h > w ? 38 : state.fov ?? 31) * Math.PI / 180), close = 0.07, end = 7000;
    values.seen = mul(Float32Array.from([h / w / tall, 0, 0, 0, 0, 1 / tall, 0, 0, 0, 0, (end + close) / (end - close), 1, 0, 0, -2 * end * close / (end - close), 0]), cam);
    values.back = Float32Array.from([cam[0] * tall * w / h, cam[4] * tall * w / h, cam[8] * tall * w / h, 0, cam[1] * tall, cam[5] * tall, cam[9] * tall, 0, 0, 0, 0, 0, cam[2], cam[6], cam[10], 1]);
    values.screen = [w, h];
    targets(w, h);
    gl.bindFramebuffer(gl.FRAMEBUFFER, target.fine);
    gl.viewport(0, 0, w, h);
    gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT);
    gl.activeTexture(gl.TEXTURE1);
    gl.bindTexture(gl.TEXTURE_2D, shade);
    gl.activeTexture(gl.TEXTURE2);
    gl.bindTexture(gl.TEXTURE_2D, surf);
    use(made.things);
    walkDrawn(eye, made.things, crowd);
    const boats = [[told.landing[0] + 1.8, told.landing[2] + 2.6, 0.5]];
    if (state.still) boats.push([eye[0] - 0.2, eye[2] - 0.6, Math.atan2(34 - eye[0], -eye[2]) + 0.25]);
    for (const [x, z, turn] of boats) { const t = state.clock, rock_ = 0.04 * Math.sin(t * 0.9 + x), up = state.still && x === eye[0] - 0.2 ? eye[1] - 1.45 : 0.25 * Math.sin(-0.075 * x - 0.052 * z - t * 0.95) + 0.05, c = Math.cos(turn), s = Math.sin(turn); gl.uniformMatrix4fv(made.things.at.put, false, Float32Array.from([c, rock_, -s, 0, 0, 1, 0, 0, s, rock_ * 0.5, c, 0, x, up, z, 1])); drawnAs(boat); }
    use(made.cliff);
    drawnAs(cliff);
    use(made.gulls);
    gl.bindVertexArray(gulls.a);
    gl.drawArraysInstanced(gl.TRIANGLES, 0, 30, gulls.n);
    use(made.sea);
    drawnAs(sea);
    use(made.sky);
    gl.bindVertexArray(empty);
    gl.depthMask(false);
    gl.drawArrays(gl.TRIANGLES, 0, 3);
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
    use(made.spray);
    gl.bindVertexArray(sprays.a);
    gl.drawArraysInstanced(gl.TRIANGLES, 0, 6, sprays.n);
    const rows = moted(dt);
    if (rows.length) { gl.bindBuffer(gl.ARRAY_BUFFER, moteRoom); gl.bufferSubData(gl.ARRAY_BUFFER, 0, Float32Array.from(rows.flat())); use(made.motes); gl.bindVertexArray(moteA); gl.drawArrays(gl.POINTS, 0, rows.length); }
    if (light.wet > 0.5 && !under) { use(made.rain); gl.bindVertexArray(drops); gl.drawArrays(gl.LINES, 0, 5200); }
    gl.depthMask(true);
    gl.disable(gl.BLEND);
    gl.disable(gl.DEPTH_TEST);
    resolved();
    gl.bindFramebuffer(gl.FRAMEBUFFER, null);
    gl.activeTexture(gl.TEXTURE0);
    gl.bindTexture(gl.TEXTURE_2D, target.t);
    use(made.tone);
    gl.bindVertexArray(empty);
    gl.drawArrays(gl.TRIANGLES, 0, 3);
    gl.bindTexture(gl.TEXTURE_2D, null);
    const foot = line.Near(vector(eye)), inside = Math.hypot(eye[0] - told.hollow[0], eye[2] - told.hollow[2]) < 1.9;
    ear.step(eye, state.yaw, gust, game.PlankWind$.RopeHums(state.clock, light.wind), under, inside, state.clock, plain(line.Place(foot.x, 0, feet.Shore(foot.x) + 1)), plain(line.Place(foot.x, eye[1] - 0.5, 0)));
    $('bell').hidden = state.still || Math.hypot(...ahead_(eye, told.bell)) > 3.4;
    const says = state.still || me.state !== 0 ? '' : gust >= 18 && !me.holds && me.at.y > 20 && foot.x > 0 ? 'Not a step in this without a hand on the chain' : '';
    if ($('tells').textContent !== says) $('tells').textContent = says;
    state.drawn++;
    if (!document.hidden && !state.held) requestAnimationFrame(draw);
  }
  document.addEventListener('visibilitychange', () => { if (!document.hidden) requestAnimationFrame(draw); });
  handled(ear);
  stand(told.places[Number(location.hash.match(/place-(\d+)/)?.[1] ?? 1)]);
  window.plank = { state, told, me, other, feet, line, tread, step, draw, stand, lit, ear, with(on) { second = on; if (on) joins(); tell(); }, get second() { return second; }, target };
  $('wait').hidden = true;
  requestAnimationFrame(draw);
}
if (!gl) $('wait').textContent = 'This browser cannot draw the cliff (it has no WebGL 2)';
else begin().catch((e) => { console.error(e); $('wait').hidden = false; $('wait').textContent = `The cliff could not be drawn here: ${e.message.slice(0, 600)}`; });
