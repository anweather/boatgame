const $ = (id) => document.getElementById(id), view = $('view'), gl = view.getContext('webgl2', { antialias: false, alpha: false, powerPreference: 'high-performance' });
const state = { round: Object.keys(rounds).at(-1), fall: 'wide', far: 'photo', light: 'soft', photo: 0, might: 1, peat: 0.6, at: [0, 1.7, 14], yaw: 0, pitch: 0, clock: 40, still: false, keys: new Set(), drawn: 0, share: 1 };
const falls = { wide: 'Wide, 16 m', tall: 'Tall and narrow, 5 m', thin: 'Thin, 2 m' }, fars = { photo: 'As the photograph', 3: '3 m', 5: '5 m', 10: '10 m', 40: '40 m', 150: '150 m' };
const mul = (a, b) => Float32Array.from({ length: 16 }, (_, i) => a[i % 4] * b[i - (i % 4)] + a[(i % 4) + 4] * b[i - (i % 4) + 1] + a[(i % 4) + 8] * b[i - (i % 4) + 2] + a[(i % 4) + 12] * b[i - (i % 4) + 3]);
const norm = (v) => { const l = Math.hypot(...v) || 1; return v.map((x) => x / l); }, cross = (a, b) => [a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0]], dot = (a, b) => a[0] * b[0] + a[1] * b[1] + a[2] * b[2];
const bytes64 = (t) => Uint8Array.from(atob(t), (c) => c.charCodeAt(0)), ungz = async (t) => new Uint8Array(await new Response(new Blob([bytes64(t)]).stream().pipeThrough(new DecompressionStream('gzip'))).arrayBuffer());

function program(name, { vert, frag }) {
  const p = gl.createProgram(), parts = [[gl.VERTEX_SHADER, vert], [gl.FRAGMENT_SHADER, frag]].map(([kind, text]) => {
    const s = gl.createShader(kind);
    gl.shaderSource(s, `#version 300 es\nprecision highp float;\nprecision highp int;\nprecision highp sampler2D;\n${text}`);
    gl.compileShader(s);
    gl.attachShader(p, s);
    return s;
  });
  gl.linkProgram(p);
  if (!gl.getProgramParameter(p, gl.LINK_STATUS)) throw new Error(`${name}: ${parts.map((s) => gl.getShaderInfoLog(s)).join('\n')}${gl.getProgramInfoLog(p)}`);
  const at = {};
  for (let i = 0; i < gl.getProgramParameter(p, gl.ACTIVE_UNIFORMS); i++) {
    const u = gl.getActiveUniform(p, i);
    at[u.name] = [gl.getUniformLocation(p, u.name), u.type];
  }
  return { p, at };
}

function uses(program_, values) {
  gl.useProgram(program_.p);
  for (const [name, [where, type]] of Object.entries(program_.at)) {
    const v = values[name];
    if (v === undefined) throw new Error(`no ${name}`);
    if (type === gl.FLOAT_MAT4) gl.uniformMatrix4fv(where, false, v);
    else if (type === gl.FLOAT_VEC3) gl.uniform3fv(where, v);
    else if (type === gl.FLOAT) gl.uniform1f(where, v);
    else gl.uniform1i(where, v);
  }
}

function laid(corners, tris, sizes) {
  const a = gl.createVertexArray(), each = sizes.reduce((s, n) => s + n, 0) * 4;
  gl.bindVertexArray(a);
  gl.bindBuffer(gl.ARRAY_BUFFER, gl.createBuffer());
  gl.bufferData(gl.ARRAY_BUFFER, corners, gl.STATIC_DRAW);
  sizes.reduce((off, n, k) => (gl.enableVertexAttribArray(k), gl.vertexAttribPointer(k, n, gl.FLOAT, false, each, off), off + n * 4), 0);
  gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, gl.createBuffer());
  gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, tris, gl.STATIC_DRAW);
  gl.bindVertexArray(null);
  return { a, count: tris.length, kind: tris instanceof Uint32Array ? gl.UNSIGNED_INT : gl.UNSIGNED_SHORT };
}

const ease = (a, b, v) => { const t = Math.min(1, Math.max(0, (v - a) / (b - a))); return t * t * (3 - 2 * t); };
const hash = (x, y) => { const s = Math.sin(x * 127.1 + y * 311.7) * 43758.5453; return s - Math.floor(s); };
const soft = (x, y) => { const i = Math.floor(x), j = Math.floor(y), u = ease(0, 1, x - i), v = ease(0, 1, y - j), l = (a, b, t) => a + (b - a) * t; return l(l(hash(i, j), hash(i + 1, j), u), l(hash(i, j + 1), hash(i + 1, j + 1), u), v); };

function grid(across, down, corner, sizes) {
  const v = [], t = [];
  for (let j = 0; j <= down; j++) for (let i = 0; i <= across; i++) v.push(...corner(i / across, j / down));
  for (let j = 0; j < down; j++) for (let i = 0; i < across; i++) { const k = j * (across + 1) + i, u = k + across + 1; t.push(k, k + 1, u, k + 1, u + 1, u); }
  return laid(Float32Array.from(v), Uint32Array.from(t), sizes);
}

function wall({ half, high }) {
  const wide = Math.max(half * 4.6, 18), ends = (x) => 1 - ease(wide * 0.62, wide, Math.abs(x)), top = (x) => { const off = Math.abs(x) - half * 0.97; return off < 0 ? high - 0.1 : high + ease(0, 1.5, off) * (0.5 + 1.6 * soft(x * 0.35, 3)) + 0.12 * Math.max(off, 0) - (1 - ends(x)) * (high + 0.5); };
  const at = (u, v) => {
    const x = (u * 2 - 1) * wide, h = top(x), side = Math.max(Math.abs(x) - half * 1.15, 0);
    if (v <= 0.6) {
      const y = -1.2 + (v / 0.6) * (h + 1.2), share = Math.min(1, Math.max(0, y / h));
      const steps = 0.5 * Math.floor(y * 0.9 + 2 * soft(x * 0.2, 1)) * 0.12, rough = (soft(x * 0.55, y * 0.8) - 0.5) * 0.9 + (soft(x * 1.9, y * 2.3) - 0.5) * 0.35;
      return [x, y, -0.35 - (1 - share ** 4) * Math.min(0.08 * high + 0.35, 1.6) * (1 - ease(0, half + 2, side)) + rough * ease(1, 0.93, share) * 0.8 - steps * 0.4 + side * side * 0.035 + side * 0.12];
    }
    const back = (v - 0.6) / 0.4, past = Math.max(back - 0.06, 0) / 0.94, z = -0.35 - back * 7 - past * past * 16, over = Math.abs(x) > half ? 1 : ease(0.03, 0.16, back);
    return [x * (1 + past * 3), h + past * (0.8 * high + 8) * (0.15 + 0.85 * ends(x)) + ease(0, 0.12, back) * 0.4 * over + (soft(x * 0.9 + 40, back * 34) - 0.35) * (0.5 + 6 * past) * over, z + side * side * 0.035 * (1 - back) + side * 0.12];
  };
  return grid(200, 150, (u, v) => {
    const p = at(u, v), e = 0.004, a = at(u + e, v).map((x, k) => x - at(u - e, v)[k]), b = at(u, v + e).map((x, k) => x - at(u, v - e)[k]), n = norm(cross(a, b)), x = (u * 2 - 1) * wide;
    return [...p, ...n, 1 - ease(half * 0.9, half * 1.5 + 0.6, Math.abs(x)), Math.max(ease(0.61, 0.64, v) * (Math.abs(x) > half * 0.96 || v > 0.67 ? 1 : 0), ease(1.5, 5, Math.abs(x) - half) * 0.55 * soft(x * 0.7, v * 14))];
  }, [3, 3, 2]);
}

const strikes = (fall) => 1.25 * Math.sqrt((2 * fall.high) / 9.81) + 0.2;

function pool(fall) {
  const wide = Math.max(fall.half * 3, 12), deep = Math.max(24, fall.high * 2.5), foot = strikes(fall), power = Math.min(1, 0.35 + fall.high * 0.1);
  return grid(150, 150, (u, v) => {
    const x = (u * 2 - 1) * wide, z = -2.4 + v * v * deep + v * 3, off = Math.hypot(Math.max(Math.abs(x) - fall.half * 0.85, 0), z - foot), churn = power * Math.exp(-off * off / (1.2 + fall.high * 0.35)), carried = power * ease(foot + 6 + fall.high * 0.4, foot, z) * ease(fall.half + 3, fall.half, Math.abs(x));
    return [x, 0, z, x, z, 0.12 * (1 - v), 0.55, 1.3, 0.5, 0, churn, 0, 1, 0, carried];
  }, [3, 4, 4, 4]);
}

function tornPool(fall) {
  const wide = Math.max(fall.half * 3, 12), deep = Math.max(24, fall.high * 2.5), n = fall.lands.length - 1;
  const lands = (x) => { const k = Math.min(n - 0.001, Math.max(0, (x / fall.across + 1) * 0.5 * n)), i = Math.floor(k); return fall.lands[i] + (fall.lands[i + 1] - fall.lands[i]) * (k - i); };
  return grid(150, 150, (u, v) => {
    const x = (u * 2 - 1) * wide, z = -2.4 + v * v * deep + v * 3, off = Math.hypot(x, z - 0.95 - 0.12 * fall.high), churn = Math.min(1, Math.max(0, 1.25 - off / (1.1 + fall.half * 1.15 + 0.25 * fall.high))) ** 2.5, foot = lands(-x);
    const carried = 0.6 * ease(foot + 9 + fall.high * 0.4, foot + 2, z) * ease(foot, foot + 3, z) * ease(fall.half + 3, fall.half, Math.abs(x));
    return [x, 0, z, -x, z, 0.12 * (1 - v), 0.55, 1.3, 0.5, 0, churn, 0, 1, 0, carried, z - foot, fall.from - x, fall.half * 0.93 - Math.abs(x), fall.high];
  }, [3, 4, 4, 4, 4]);
}

const ground = (fall) => grid(60, 60, (u, v) => { const wide = 120, x = (u * 2 - 1) * wide, z = v * 200 - 4, r = Math.max(Math.abs(x) - fall.half * 2.2 - 4, z - Math.max(24, fall.high * 2.3)); return [x, r > 0 ? Math.min(0.09 * r, 6) + 0.3 * soft(x * 0.6, z * 0.6) - 0.2 : -1.2 + 0.4 * soft(x, z), z, 0, 1, 0, r > 0 ? 0 : 1, ease(1, 5, r)]; }, [3, 3, 2]);

const made = { programs: {}, scenes: {}, falls: {}, pictures: {} };

async function readied(name) {
  const r = rounds[name];
  made.programs[name] ??= program(name, fallLooks(r.fall));
  if (r.pool) made.programs[`${name} pool`] ??= program(`${name} pool`, poolLooks(r.pool));
  for (const n of Object.keys(falls)) {
    if (made.falls[name + n]) continue;
    const all = await ungz(r[n]), corners = new Uint32Array(all.buffer, 0, 1)[0];
    made.falls[name + n] = laid(new Float32Array(all.buffer, 4, corners * 15), new Uint16Array(all.buffer, 4 + corners * 60), [3, 4, 4, 4]);
  }
  if (r.torn && !made.pictures[name]) {
    const raw = await ungz(r.torn), side = Math.sqrt(raw.length / 4), t = gl.createTexture();
    gl.bindTexture(gl.TEXTURE_2D, t);
    gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGBA8, side, side, 0, gl.RGBA, gl.UNSIGNED_BYTE, raw);
    gl.generateMipmap(gl.TEXTURE_2D);
    gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_MIN_FILTER, gl.LINEAR_MIPMAP_LINEAR);
    made.pictures[name] = t;
  }
}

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
  gl.bindTexture(gl.TEXTURE_2D, t);
  gl.texStorage2D(gl.TEXTURE_2D, 1, kind, w, h);
  gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_MIN_FILTER, gl.NEAREST);
  gl.bindFramebuffer(gl.FRAMEBUFFER, plain);
  gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.COLOR_ATTACHMENT0, gl.TEXTURE_2D, t, 0);
  Object.assign(target, { fine, plain, t, own: [['Framebuffer', fine], ['Framebuffer', plain], ['Renderbuffer', c], ['Renderbuffer', d], ['Texture', t]] });
}

function goes() {
  const f = rounds[state.round].falls[state.fall], far = state.far === 'photo' ? { wide: 14.5, tall: 6.2, thin: 2.9 }[state.fall] : Number(state.far), z = strikes(f) * 0.5 + far;
  const aside = state.far === 'photo' && state.fall === 'wide' ? 0.42 : 0.18, way = [Math.sin(aside), Math.cos(aside)];
  state.at = [-way[0] * far, far > 60 ? 9 : far > 30 ? 3 : 1.6, z * way[1]];
  const to = [state.far === 'photo' && state.fall === 'wide' ? 1.6 : 0, Math.min(f.high * 0.5, far * 0.55 + 1.2), 0.3], d = norm(to.map((x, k) => x - state.at[k]));
  [state.yaw, state.pitch] = [Math.atan2(d[0], -d[2]), Math.asin(d[1])];
}

function draws() {
  const f = rounds[state.round].falls[state.fall], ready = made.programs[state.round] && made.falls[state.round + state.fall];
  if (!ready) return;
  const wide = Math.round(view.clientWidth * Math.min(devicePixelRatio, 2) * state.share), w = state.size?.[0] ?? wide, h = state.size?.[1] ?? Math.round((wide * 9) / 16);
  if (view.width !== w || view.height !== h) [view.width, view.height] = [w, h];
  targets(w, h);
  const scene = (made.scenes[state.fall] ??= { wall: wall(f), pool: pool(f), ground: ground(f) });
  const front = [Math.sin(state.yaw) * Math.cos(state.pitch), Math.sin(state.pitch), -Math.cos(state.yaw) * Math.cos(state.pitch)], right = norm(cross(front, [0, 1, 0])), up = cross(right, front), e = state.at;
  const seesFrom = Float32Array.of(right[0], up[0], -front[0], 0, right[1], up[1], -front[1], 0, right[2], up[2], -front[2], 0, -dot(right, e), -dot(up, e), dot(front, e), 1);
  const tall = Math.tan(Math.PI / 6), [n, z] = [0.1, 900], lens = Float32Array.of(h / w / tall, 0, 0, 0, 0, 1 / tall, 0, 0, 0, 0, -(z + n) / (z - n), -1, 0, 0, (-2 * z * n) / (z - n), 0);
  const back = Float32Array.of(...right.map((x) => (x * tall * w) / h), 0, ...up.map((x) => x * tall), 0, 0, 0, 0, 0, ...front, 1), light = lights[state.light];
  const values = { ...light, sunWay: norm(light.sunWay), seen: mul(lens, seesFrom), turnedView: Float32Array.of(...right, 0, ...up, 0, ...front.map((x) => -x), 0, 0, 0, 0, 1), back, eye: e, clock: state.clock, might: state.might, peat: state.peat, peaty: rounds[state.round].fall.includes('peat') ? 1 : 0, _TornPicture: 0, lit: 0 };
  const shows = (p, m) => { uses(p, values); gl.bindVertexArray(m.a); gl.drawElements(gl.TRIANGLES, m.count, m.kind, 0); };
  gl.bindFramebuffer(gl.FRAMEBUFFER, target.fine);
  gl.viewport(0, 0, w, h);
  gl.enable(gl.DEPTH_TEST);
  gl.depthFunc(gl.LEQUAL);
  gl.depthMask(true);
  gl.disable(gl.BLEND);
  gl.clearColor(0, 0, 0, 1);
  gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT);
  gl.activeTexture(gl.TEXTURE0);
  if (!state.bare) {
    shows(made.programs.rock, scene.wall);
    shows(made.programs.rock, scene.ground);
    uses(made.programs.sky, values);
    gl.bindVertexArray(made.none);
    gl.drawArrays(gl.TRIANGLES, 0, 3);
  }
  gl.enable(gl.BLEND);
  gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
  gl.depthMask(false);
  gl.bindTexture(gl.TEXTURE_2D, made.pictures[state.round] ?? null);
  if (!state.bare) {
    if (rounds[state.round].pool) shows(made.programs[`${state.round} pool`], (scene.torn ??= tornPool(f)));
    else shows(made.programs.pool, scene.pool);
  }
  if (!state.dry) {
    shows(made.programs[state.round], made.falls[state.round + state.fall]);
  }
  gl.disable(gl.BLEND);
  gl.disable(gl.DEPTH_TEST);
  gl.bindFramebuffer(gl.READ_FRAMEBUFFER, target.fine);
  gl.bindFramebuffer(gl.DRAW_FRAMEBUFFER, target.plain);
  gl.blitFramebuffer(0, 0, w, h, 0, 0, w, h, gl.COLOR_BUFFER_BIT, gl.NEAREST);
  gl.bindFramebuffer(gl.FRAMEBUFFER, null);
  gl.bindTexture(gl.TEXTURE_2D, target.t);
  uses(made.programs.tone, values);
  gl.bindVertexArray(made.none);
  gl.drawArrays(gl.TRIANGLES, 0, 3);
  gl.bindTexture(gl.TEXTURE_2D, null);
  state.drawn++;
}

function buttons(id, all, key, then = () => {}) {
  $(id).replaceChildren(...Object.entries(all).map(([k, said]) => {
    const b = document.createElement('button');
    b.textContent = said;
    b.onclick = async () => { state[key] = key === 'photo' ? Number(k) : k; await then(); shown(); };
    b.dataset.is = k;
    b.dataset.key = key;
    return b;
  }));
}

function shown() {
  for (const b of document.querySelectorAll('button[data-key]')) b.setAttribute('aria-pressed', String(state[b.dataset.key]) === b.dataset.is);
  const p = photographs[state.photo];
  $('which').textContent = `Drawn: ${rounds[state.round].said}, ${falls[state.fall].toLowerCase()}, ${lights[state.light].said.toLowerCase()}`;
  $('photo').src = `data:image/jpeg;base64,${p.data}`;
  $('photo').alt = p.name;
  $('foot').textContent = `${rounds[state.round].said}. The page as of ${made_on}. Drag to look, W A S D to walk.`;
  $('by').textContent = `${p.name}. ${p.by}`;
}

async function begins() {
  made.none = gl.createVertexArray();
  for (const [name, look] of Object.entries(looks)) made.programs[name] = program(name, look);
  await readied(state.round);
  buttons('rounds', Object.fromEntries(Object.entries(rounds).reverse().map(([k, r]) => [k, r.said])), 'round', () => readied(state.round));
  buttons('falls', falls, 'fall', goes);
  buttons('fars', fars, 'far', goes);
  buttons('lights', Object.fromEntries(Object.entries(lights).map(([k, l]) => [k, l.said])), 'light');
  buttons('photos', Object.fromEntries(photographs.map((p, k) => [k, p.name])), 'photo');
  for (const id of ['might', 'peat']) $(id).oninput = () => (state[id] = Number($(id).value));
  $('still').onclick = () => { state.still = !state.still; $('still').setAttribute('aria-pressed', state.still); $('still').textContent = state.still ? 'Let it run' : 'Stop the clock'; };
  goes();
  shown();
  let last = 0, held = null, slow = 0;
  view.onpointerdown = (e) => { held = [e.clientX, e.clientY]; view.setPointerCapture(e.pointerId); };
  view.onpointermove = (e) => { if (!held) return; state.yaw -= (e.clientX - held[0]) * 0.0022; state.pitch = Math.max(-1.4, Math.min(1.4, state.pitch + (e.clientY - held[1]) * 0.0022)); held = [e.clientX, e.clientY]; };
  view.onpointerup = view.onpointercancel = () => (held = null);
  onkeydown = (e) => state.keys.add(e.code);
  onkeyup = (e) => state.keys.delete(e.code);
  onblur = () => state.keys.clear();
  const turn = (now) => {
    const step = Math.min(0.1, (now - last) / 1000), k = (c) => (state.keys.has(c) ? 1 : 0), ahead = k('KeyW') - k('KeyS'), aside = k('KeyD') - k('KeyA'), pace = 4 * step;
    slow = slow * 0.95 + (now - last) * 0.05;
    last = now;
    if (state.drawn > 60 && slow > 24 && state.share > 0.5) [state.share, slow] = [state.share * 0.85, 16];
    state.at[0] += (Math.sin(state.yaw) * ahead + Math.cos(state.yaw) * aside) * pace;
    state.at[2] += (-Math.cos(state.yaw) * ahead + Math.sin(state.yaw) * aside) * pace;
    if (!state.still) state.clock += step;
    if (!state.held) draws();
    requestAnimationFrame(turn);
  };
  requestAnimationFrame(turn);
}

window.water = { state, readied, goes, draws, shown, made };
begins().catch((e) => { $('wait').textContent = `This page could not be drawn here: ${e.message}`; console.error(e); });
