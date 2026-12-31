const $ = (id) => document.getElementById(id), view = $('view'), tolds = { fall: JSON.parse($('told-fall').textContent) }, gl = view.getContext('webgl2', { antialias: false, alpha: false, powerPreference: 'high-performance' });
const Eye = 1.65, Pace = 2.6, Hurry = 6.5, Deepest = 1.0, Steepest = 1.25, ShadeWide = 60, ShadeSize = 2048, Blades = 15, BladeEvery = 0.24;
const bytes64 = (from) => Uint8Array.from(atob(from.textContent), (c) => c.charCodeAt(0));
const state = { at: [0, 0, 0], yaw: 0, pitch: 0, led: false, on: 0, keys: new Set(), clock: 20, drawn: 0, light: 'day', share: 1 };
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
  gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, tris);
  return a;
}

function kept(kind, data, use = gl.STATIC_DRAW) {
  const b = gl.createBuffer();
  gl.bindVertexArray(null);
  gl.bindBuffer(kind, b);
  gl.bufferData(kind, data, use);
  return b;
}

async function leaves(from) {
  const image = await createImageBitmap(new Blob([bytes64(from)], { type: 'image/webp' }), { premultiplyAlpha: 'none', colorSpaceConversion: 'none' }), t = gl.createTexture();
  gl.bindTexture(gl.TEXTURE_2D, t);
  gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGBA, gl.RGBA, gl.UNSIGNED_BYTE, image);
  gl.generateMipmap(gl.TEXTURE_2D);
  gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_MIN_FILTER, gl.LINEAR_MIPMAP_LINEAR);
  gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_MAX_LOD, 4);
  return t;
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

async function torn() {
  const from = $('torn'), all = new Uint8Array(await new Response(new Blob([bytes64(from)]).stream().pipeThrough(new DecompressionStream('gzip'))).arrayBuffer()), side = Math.sqrt(all.length / 4), t = gl.createTexture();
  from.remove();
  gl.bindTexture(gl.TEXTURE_2D, t);
  gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGBA8, side, side, 0, gl.RGBA, gl.UNSIGNED_BYTE, all);
  gl.generateMipmap(gl.TEXTURE_2D);
  gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_MIN_FILTER, gl.LINEAR_MIPMAP_LINEAR);
  return t;
}

const scenes = {};
let shown = null, made = null;

const tell = () => { $('led').textContent = state.led ? 'Stop here' : 'Lead me behind the water'; };

function lit(name) {
  state.light = name;
  state.shades = true;
  for (const b of $('lights').children) b.setAttribute('aria-pressed', String(b.dataset.light === name));
}

function handled() {
  for (const place of tolds.fall.places) {
    const b = document.createElement('button');
    b.type = 'button';
    b.textContent = place.name;
    b.onclick = () => go('fall', place);
    $('places').append(b);
  }
  for (const [name, light] of Object.entries(lights)) {
    const b = document.createElement('button');
    b.type = 'button';
    b.textContent = light.said;
    b.dataset.light = name;
    b.onclick = () => lit(name);
    $('lights').append(b);
  }
  lit(/night|low/.exec(location.hash)?.[0] ?? 'day');
  $('led').onclick = () => shown?.led();
  $('heard').onclick = () => {
    state.heard = !state.heard;
    $('heard').textContent = state.heard ? 'Sound off' : 'Sound on';
    $('heard').setAttribute('aria-pressed', String(state.heard));
    shown?.ear.turn(state.heard);
  };
  addEventListener('keydown', (e) => { state.keys.add(e.code); if (/^(Key[WASD]|Arrow)/.test(e.code)) { state.led = false; tell(); if (e.code.startsWith('Arrow')) e.preventDefault(); } });
  addEventListener('keyup', (e) => state.keys.delete(e.code));
  addEventListener('blur', () => state.keys.clear());
  view.addEventListener('pointerdown', (e) => { view.setPointerCapture(e.pointerId); view.focus(); state.drag = [e.clientX, e.clientY]; });
  view.addEventListener('pointermove', (e) => {
    if (!state.drag) return;
    state.yaw -= (e.clientX - state.drag[0]) * 0.0042;
    state.pitch = Math.max(-1.3, Math.min(1.3, state.pitch + (e.clientY - state.drag[1]) * 0.0042));
    state.drag = [e.clientX, e.clientY];
  });
  for (const n of ['pointerup', 'pointercancel']) view.addEventListener(n, () => { state.drag = null; });
}

async function go(which, place) {
  if (!scenes[which]) $('wait').hidden = false;
  const next = await (scenes[which] ??= begin(which));
  $('wait').hidden = true;
  const other = shown !== next;
  if (other) shown?.ear.turn(false);
  shown = next;
  window.river = next;
  next.stand(place);
  if (other) next.begins();
}

async function begin(which) {
  const told = tolds[which];
  const stream = new Blob([bytes64($(`river-${which}`))]).stream().pipeThrough(new DecompressionStream('gzip')), all = await new Response(stream).arrayBuffer();
  $(`river-${which}`).remove();
  const part = (name, Kind = Uint8Array) => new Kind(all, told[name].from, told[name].bytes / Kind.BYTES_PER_ELEMENT);
  const mesh = (name, parts, each) => ({ a: layout(kept(gl.ARRAY_BUFFER, part(name)), kept(gl.ELEMENT_ARRAY_BUFFER, part(`${name}Tris`)), parts, each), n: told[`${name}Tris`].count });
  const F = gl.FLOAT, B = gl.BYTE, U = gl.UNSIGNED_BYTE, H = gl.HALF_FLOAT, W = [[3, F, false], [4, F, false], [4, F, false], [4, F, false]];
  const ground = mesh('ground', [[3, F, false], [4, B, true], [4, U, true], [4, U, true]], 24), things = mesh('things', [[3, F, false], [4, B, true], [4, H, false], [4, H, false]], 32), pool = mesh('water', [...W, [4, F, false]], 76), falls = mesh('falls', W, 60);
  const sheets = await Promise.all([...document.querySelectorAll(`.leaves-${which}`)].map(leaves)), feet = part('feet', Int16Array), below = part('below', Int16Array), picture = await torn(), wet = part('wet', Int16Array), turf = part('turf');
  const plants = told.plants.map((plant, k) => {
    const places = part(`plant${k}p`, Float32Array), levels = plant.levels.map((l, n) => {
      const room = kept(gl.ARRAY_BUFFER, plant.count * 48, gl.DYNAMIC_DRAW), a = layout(kept(gl.ARRAY_BUFFER, part(`plant${k}v${n}`)), kept(gl.ELEMENT_ARRAY_BUFFER, part(`plant${k}t${n}`)), [[3, F, false], [4, B, true], [4, U, true], [2, F, false]], 28);
      gl.bindBuffer(gl.ARRAY_BUFFER, room);
      for (let c = 0; c < 4; c++) {
        gl.enableVertexAttribArray(4 + c);
        gl.vertexAttribPointer(4 + c, 3, F, false, 48, c * 12);
        gl.vertexAttribDivisor(4 + c, 1);
      }
      return { ...l, a, room, n: 0, held: new Float32Array(plant.count * 12) };
    });
    return { ...plant, places, levels };
  });
  const blade = [];
  for (let k = 0; k < 6; k++) for (const [x, y] of [[-1, 0], [1, 0], [-0.7, 0.5], [0.7, 0.5], [0, 1]]) blade.push(x, y, (k - 2.5) / 2.5, k);
  const order = Array.from({ length: 6 }, (_, k) => [0, 1, 2, 2, 1, 3, 2, 3, 4].map((i) => i + k * 5)).flat(), roots = kept(gl.ARRAY_BUFFER, 16 * 20000, gl.DYNAMIC_DRAW);
  const grass = { a: layout(kept(gl.ARRAY_BUFFER, Float32Array.from(blade)), kept(gl.ELEMENT_ARRAY_BUFFER, Uint32Array.from(order)), [[4, F, false]], 16), n: 0, from: [1e9, 0], held: new Float32Array(4 * 20000) };
  gl.bindBuffer(gl.ARRAY_BUFFER, roots);
  gl.enableVertexAttribArray(1);
  gl.vertexAttribPointer(1, 4, F, false, 16, 0);
  gl.vertexAttribDivisor(1, 1);
  gl.bindVertexArray(null);
  made ??= programs();
  const empty = gl.createVertexArray(), shade = gl.createTexture(), shadeTo = gl.createFramebuffer();
  gl.bindTexture(gl.TEXTURE_2D, shade);
  gl.texImage2D(gl.TEXTURE_2D, 0, gl.DEPTH_COMPONENT24, ShadeSize, ShadeSize, 0, gl.DEPTH_COMPONENT, gl.UNSIGNED_INT, null);
  for (const [k, v] of [[gl.TEXTURE_MIN_FILTER, gl.LINEAR], [gl.TEXTURE_MAG_FILTER, gl.LINEAR], [gl.TEXTURE_COMPARE_MODE, gl.COMPARE_REF_TO_TEXTURE], [gl.TEXTURE_COMPARE_FUNC, gl.LEQUAL], [gl.TEXTURE_WRAP_S, gl.CLAMP_TO_EDGE], [gl.TEXTURE_WRAP_T, gl.CLAMP_TO_EDGE]]) gl.texParameteri(gl.TEXTURE_2D, k, v);
  gl.bindFramebuffer(gl.FRAMEBUFFER, shadeTo);
  gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.DEPTH_ATTACHMENT, gl.TEXTURE_2D, shade, 0);
  gl.drawBuffers([gl.NONE]);
  gl.bindFramebuffer(gl.FRAMEBUFFER, null);

  const f = told.feet, on = (of, x, z) => {
    const u = Math.min(Math.max((x - f.low[0]) / f.step, 0), f.wide - 1.001), v = Math.min(Math.max((z - f.low[1]) / f.step, 0), f.tall - 1.001), i = u | 0, j = v | 0, k = j * f.wide + i, a = u - i, b = v - j;
    return ((of[k] * (1 - a) + of[k + 1] * a) * (1 - b) + (of[k + f.wide] * (1 - a) + of[k + f.wide + 1] * a) * b) / 100;
  };
  const under = (x, z) => below[Math.round((z - f.low[1]) / f.step) * f.wide + Math.round((x - f.low[0]) / f.step)] > -32000, roofed = (x, z, y) => under(x, z) && y < told.fall.top - 5;
  const stands = (x, z, y) => {
    if (!roofed(x, z, y)) return on(feet, x, z);
    const u = (x - f.low[0]) / f.step, v = (z - f.low[1]) / f.step, i = u | 0, j = v | 0, a = u - i, b = v - j, one = (p, q) => { const k = q * f.wide + p; return (below[k] > -32000 ? below[k] : feet[k]) / 100; };
    return (one(i, j) * (1 - a) + one(i + 1, j) * a) * (1 - b) + (one(i, j + 1) * (1 - a) + one(i + 1, j + 1) * a) * b;
  };
  const level = (x, z) => Math.max(wet[Math.round((z - f.low[1]) / f.step) * f.wide + Math.round((x - f.low[0]) / f.step)] / 100, 0), inside = (x, z) => x > f.low[0] + 3 && z > f.low[1] + 3 && x < f.low[0] + f.wide * f.step - 3 && z < f.low[1] + f.tall * f.step - 3;

  function stand(place) {
    state.at = [place.eye[0], stands(place.eye[0], place.eye[2], place.eye[1]), place.eye[2]];
    const d = norm([place.at[0] - place.eye[0], place.at[1] - place.eye[1], place.at[2] - place.eye[2]]);
    [state.yaw, state.pitch, state.led] = [Math.atan2(d[0], d[2]), Math.asin(d[1]), false];
    state.lifted = place.eye[1] - state.at[1] - Eye;
    tell();
  }
  const led = () => {
    state.led = !state.led;
    if (state.led) state.on = told.way.reduce((best, w, k) => (Math.hypot(w[0] - state.at[0], w[2] - state.at[2]) < Math.hypot(told.way[best][0] - state.at[0], told.way[best][2] - state.at[2]) ? k : best), 0);
    if (state.on > told.way.length - 12) state.on = 0;
    tell();
  };

  function step(dt) {
    const k = state.keys, ahead = (k.has('KeyW') || k.has('ArrowUp') ? 1 : 0) - (k.has('KeyS') || k.has('ArrowDown') ? 1 : 0), side = (k.has('KeyD') || k.has('ArrowRight') ? 1 : 0) - (k.has('KeyA') || k.has('ArrowLeft') ? 1 : 0);
    let [x, y, z] = state.at, dx = 0, dz = 0;
    if (ahead || side || state.led) state.lifted = (state.lifted ?? 0) * Math.exp(-dt * 2);
    if (state.led) {
      while (state.on < told.way.length - 1 && Math.hypot(told.way[state.on][0] - x, told.way[state.on][2] - z) < 1.6) state.on++;
      const to = told.way[state.on], d = Math.hypot(to[0] - x, to[2] - z) || 1, look = told.way[Math.min(state.on + 9, told.way.length - 1)];
      if (state.on >= told.way.length - 1 && d < 1.7) { state.led = false; tell(); }
      [dx, dz] = [((to[0] - x) / d) * Pace * dt, ((to[2] - z) / d) * Pace * dt];
      if (!state.drag) {
        const turn = Math.atan2(look[0] - x, look[2] - z) - state.yaw, near = Math.atan2(Math.sin(turn), Math.cos(turn));
        state.yaw += near * Math.min(dt * 1.1, 1);
        state.pitch += (Math.atan2(look[1] + 1 - y - Eye, 9) - state.pitch) * Math.min(dt * 0.7, 1);
      }
    } else if (ahead || side) {
      const deep = roofed(x, z, y) ? 0 : level(x, z) - y, pace = (k.has('ShiftLeft') || k.has('ShiftRight') ? Hurry : Pace) * (deep > 0.15 ? 0.62 : 1) / Math.hypot(ahead, side) * dt;
      [dx, dz] = [(Math.sin(state.yaw) * ahead + Math.cos(state.yaw) * side) * pace, (Math.cos(state.yaw) * ahead - Math.sin(state.yaw) * side) * pace];
    }
    for (const [ax, az] of [[dx, dz], [dx, 0], [0, dz]]) {
      const far = Math.hypot(ax, az);
      if (far < 1e-6 || !inside(x + ax, z + az)) continue;
      const nx = x + ax / far * Math.max(far, 0.3), nz = z + az / far * Math.max(far, 0.3), h = stands(nx, nz, y), now = stands(x, z, y);
      if (!state.led && ((h - now) / Math.max(far, 0.3) > Steepest || !roofed(nx, nz, y) && level(nx, nz) - h > Deepest && h < now)) continue;
      [x, z] = [x + ax, z + az];
      break;
    }
    y += (stands(x, z, y) - y) * Math.min(dt * 12, 1);
    state.at = [x, y, z];
  }

  function planted(eye) {
    for (const plant of plants) {
      plant.levels.forEach((l) => { l.n = 0; });
      for (let k = 0; k < plant.count; k++) {
        const far = Math.hypot(plant.places[k * 12 + 9] - eye[0], plant.places[k * 12 + 11] - eye[2]);
        if (far > plant.far) continue;
        const l = plant.levels[far < plant.whole ? 0 : 1];
        l.held.set(plant.places.subarray(k * 12, k * 12 + 12), l.n++ * 12);
      }
      for (const l of plant.levels) {
        gl.bindBuffer(gl.ARRAY_BUFFER, l.room);
        gl.bufferSubData(gl.ARRAY_BUFFER, 0, l.held, 0, l.n * 12);
      }
    }
  }

  function bladed(eye) {
    grass.n = 0;
    grass.from = [eye[0], eye[2]];
    const i0 = Math.floor((eye[0] - Blades) / BladeEvery), i1 = Math.ceil((eye[0] + Blades) / BladeEvery), j0 = Math.floor((eye[2] - Blades) / BladeEvery), j1 = Math.ceil((eye[2] + Blades) / BladeEvery);
    for (let j = j0; j <= j1; j++) for (let i = i0; i <= i1; i++) {
      const a = Math.abs(Math.sin(i * 12.9898 + j * 78.233) * 43758.5453) % 1, b = Math.abs(Math.sin(i * 39.346 + j * 11.135) * 24634.6345) % 1, x = (i + a) * BladeEvery, z = (j + b) * BladeEvery;
      if (Math.hypot(x - eye[0], z - eye[2]) > Blades + 2 || !inside(x, z) || grass.n >= 20000) continue;
      if (turf[Math.round((z - f.low[1]) / f.step) * f.wide + Math.round((x - f.low[0]) / f.step)] / 255 < 0.25 + 0.6 * b) continue;
      const h = on(feet, x, z);
      if (Math.abs(on(feet, x + 0.5, z) - h) + Math.abs(on(feet, x, z + 0.5) - h) > 0.55) continue;
      grass.held.set([x, h, z, a * 9.7 + b], grass.n++ * 4);
    }
    gl.bindBuffer(gl.ARRAY_BUFFER, roots);
    gl.bufferSubData(gl.ARRAY_BUFFER, 0, grass.held, 0, grass.n * 4);
  }

  let sun = norm(lights.day.sunWay);
  const values = {};
  function use(made, cut) {
    gl.useProgram(made.p);
    for (const [k, where] of Object.entries(made.at)) {
      const v = values[k];
      if (k === 'cut') gl.uniform1f(where, cut ? 1 : 0);
      else if (k === 'shade') gl.uniform1i(where, 1);
      else if (k === '_TornPicture') gl.uniform1i(where, 2);
      else if (k === '_CameraOpaqueTexture' || k === 'lit') gl.uniform1i(where, 3);
      else if (k === 'leaves') gl.uniform1i(where, 0);
      else if (v === undefined) throw new Error(`nobody says ${k}`);
      else if (v.length === 16) gl.uniformMatrix4fv(where, false, v);
      else if (v.length === 4) gl.uniform4fv(where, v);
      else if (v.length === 3) gl.uniform3fv(where, v);
      else if (v.length === 2) gl.uniform2fv(where, v);
      else gl.uniform1f(where, v);
    }
  }
  function growing(made, levels, shadow) {
    use(made, false);
    gl.activeTexture(gl.TEXTURE0);
    for (const plant of plants) {
      if (shadow && !plant.shadow) continue;
      gl.bindTexture(gl.TEXTURE_2D, sheets[plant.sheet]);
      for (const l of plant.levels) {
        if (!l.n) continue;
        gl.bindVertexArray(l.a);
        for (const [cut, from, n] of [[0, 0, l.cut], [1, l.cut, l.tris - l.cut]]) {
          if (!n) continue;
          gl.uniform1f(made.at.cut, cut);
          gl.drawElementsInstanced(gl.TRIANGLES, n, gl.UNSIGNED_INT, from * 4, l.n);
        }
      }
    }
  }
  function shaded(eye) {
    values.shadeAt = [Math.round(eye[0] / 4) * 4, eye[1], Math.round(eye[2] / 4) * 4];
    const cam = looking(values.shadeAt.map((v, k) => v + sun[k] * 90), sun.map((v) => -v)), box = Float32Array.from([1 / ShadeWide, 0, 0, 0, 0, 1 / ShadeWide, 0, 0, 0, 0, 1 / 90, 0, 0, 0, -1, 1]);
    values.toShade = values.seen = mul(box, cam);
    gl.bindFramebuffer(gl.FRAMEBUFFER, shadeTo);
    gl.viewport(0, 0, ShadeSize, ShadeSize);
    gl.activeTexture(gl.TEXTURE1);
    gl.bindTexture(gl.TEXTURE_2D, null);
    gl.clear(gl.DEPTH_BUFFER_BIT);
    gl.enable(gl.POLYGON_OFFSET_FILL);
    gl.polygonOffset(2, 3);
    use(made.shadow);
    gl.bindVertexArray(things.a);
    gl.drawElements(gl.TRIANGLES, things.n, gl.UNSIGNED_INT, 0);
    gl.bindVertexArray(ground.a);
    gl.drawElements(gl.TRIANGLES, told.groundTris.fine, gl.UNSIGNED_INT, 0);
    growing(made.shadowPlants, 2, true);
    gl.disable(gl.POLYGON_OFFSET_FILL);
    gl.bindFramebuffer(gl.FRAMEBUFFER, null);
  }

  const fire = oldFire(told.fire);
  let held = false;
  const nearFire = () => Math.hypot(state.at[0] - told.fire.at[0], state.at[2] - told.fire.at[2]) < 3.4;
  $('torch').onclick = () => { held = !held; };
  const life = living(told.life, on.bind(null, feet)), ear = hearing(told.heard, (p) => (under(p.x, p.y) ? told.fall.at[1] + 2 : on(feet, p.x, p.y)) + (inside(p.x, p.y) && turf[Math.round((p.y - f.low[1]) / f.step) * f.wide + Math.round((p.x - f.low[0]) / f.step)] > 128 ? 1 : 0));
  let last = 0, shadeFrom = null, plantFrom = null;
  function draw(now) {
    if (shown !== self) return;
    const dt = Math.min((now - last) / 1000, 0.05);
    last = now;
    state.clock += dt;
    step(dt);
    const eye = [state.at[0], state.at[1] + Eye + (state.lifted ?? 0), state.at[2]];
    if (!plantFrom || Math.hypot(plantFrom[0] - eye[0], plantFrom[2] - eye[2]) > 2) { planted(eye); plantFrom = eye; shadeFrom = null; }
    if (Math.hypot(grass.from[0] - eye[0], grass.from[1] - eye[2]) > 1.2) bladed(eye);
    gl.enable(gl.DEPTH_TEST);
    gl.disable(gl.BLEND);
    const light = lights[state.light];
    Object.assign(values, light, { sunWay: norm(light.sunWay), clock: state.clock, eye, lampAt: [eye[0] + 0.35 * Math.cos(state.yaw) + 0.5 * Math.sin(state.yaw), eye[1] - 0.35, eye[2] - 0.35 * Math.sin(state.yaw) + 0.5 * Math.cos(state.yaw)] });
    if (fire.burning || !nearFire()) held = false;
    fire.step(dt, held);
    $('torch').hidden = fire.burning || !nearFire();
    $('torch').textContent = held ? 'Holding a torch to it ...' : 'Hold a torch to the old wood';
    const glows = fire.share * (0.9 + 0.1 * Math.sin(state.clock * 9.1) + 0.06 * Math.sin(state.clock * 21.7));
    Object.assign(values, { fireAt: [told.fire.at[0], told.fire.at[1] + 0.4, told.fire.at[2]], fireLight: [5.4 * glows, 2.7 * glows, 1.0 * glows], burns: fire.share });
    sun = values.sunWay;
    if (state.shades) [shadeFrom, state.shades] = [null, false];
    if (!shadeFrom || Math.hypot(shadeFrom[0] - eye[0], shadeFrom[2] - eye[2]) > 4) { shaded(eye); shadeFrom = eye; }
    const ratio = Math.min(devicePixelRatio || 1, 1.5) * state.share, w = Math.round(view.clientWidth * ratio), h = Math.round(view.clientHeight * ratio);
    if (view.width !== w || view.height !== h) [view.width, view.height] = [w, h];
    const way = [Math.sin(state.yaw) * Math.cos(state.pitch), Math.sin(state.pitch), Math.cos(state.yaw) * Math.cos(state.pitch)], cam = looking(eye, way), tall = Math.tan((h > w ? 38 : 30) * Math.PI / 180), near = 0.12, far = 6000;
    const lens = Float32Array.from([h / w / tall, 0, 0, 0, 0, 1 / tall, 0, 0, 0, 0, (far + near) / (far - near), 1, 0, 0, -2 * far * near / (far - near), 0]);
    values.seen = mul(lens, cam);
    values.eye = eye;
    values.back = Float32Array.from([cam[0] * tall * w / h, cam[4] * tall * w / h, cam[8] * tall * w / h, 0, cam[1] * tall, cam[5] * tall, cam[9] * tall, 0, 0, 0, 0, 0, cam[2], cam[6], cam[10], 1]);
    values.turnedView = cam;
    values.screen = [w, h];
    targets(w, h);
    gl.bindFramebuffer(gl.FRAMEBUFFER, target.fine);
    gl.viewport(0, 0, w, h);
    gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT);
    gl.activeTexture(gl.TEXTURE1);
    gl.bindTexture(gl.TEXTURE_2D, shade);
    for (const [name, m] of [['ground', ground], ['things', things]]) {
      use(made[name]);
      gl.bindVertexArray(m.a);
      gl.drawElements(gl.TRIANGLES, m.n, gl.UNSIGNED_INT, 0);
    }
    life.step(dt, state.at);
    ear.step(state, eye, life);
    use(made.things);
    life.draw(eye);
    growing(made.plants, 2, false);
    use(made.blades);
    gl.bindVertexArray(grass.a);
    gl.drawElementsInstanced(gl.TRIANGLES, order.length, gl.UNSIGNED_INT, 0, grass.n);
    use(made.sky);
    gl.bindVertexArray(empty);
    gl.depthMask(false);
    gl.drawArrays(gl.TRIANGLES, 0, 3);
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
    use(made.sea);
    gl.drawArrays(gl.TRIANGLE_STRIP, 0, 4);
    gl.activeTexture(gl.TEXTURE2);
    gl.bindTexture(gl.TEXTURE_2D, picture);
    gl.activeTexture(gl.TEXTURE3);
    gl.bindTexture(gl.TEXTURE_2D, null);
    gl.enable(gl.POLYGON_OFFSET_FILL);
    gl.polygonOffset(-1, -8);
    for (const [name, m] of [['pool', pool], ['falls', falls]]) {
      resolved();
      gl.activeTexture(gl.TEXTURE3);
      gl.bindTexture(gl.TEXTURE_2D, target.t);
      use(made[name]);
      gl.bindVertexArray(m.a);
      gl.drawElements(gl.TRIANGLES, m.n, gl.UNSIGNED_INT, 0);
      gl.bindTexture(gl.TEXTURE_2D, null);
    }
    gl.disable(gl.POLYGON_OFFSET_FILL);
    if (fire.burning) {
      gl.blendFunc(gl.ONE, gl.ONE);
      use(made.flame);
      gl.bindVertexArray(empty);
      gl.drawArrays(gl.TRIANGLES, 0, 24);
    }
    gl.depthMask(true);
    gl.disable(gl.BLEND);
    gl.disable(gl.DEPTH_TEST);
    resolved();
    gl.bindFramebuffer(gl.FRAMEBUFFER, null);
    gl.bindTexture(gl.TEXTURE_2D, target.t);
    use(made.tone);
    gl.bindVertexArray(empty);
    gl.drawArrays(gl.TRIANGLES, 0, 3);
    gl.bindTexture(gl.TEXTURE_2D, null);
    state.drawn++;
    if (!document.hidden) requestAnimationFrame(draw);
  }
  document.addEventListener('visibilitychange', () => { if (!document.hidden && shown === self) requestAnimationFrame(draw); });
  const self = { fire, burn(seconds) { for (let t = 0; t < seconds; t += 0.25) fire.step(0.25, !fire.burning); }, life, ear, state, stand, told, step, led, draw, on: (x, z) => on(feet, x, z), stands, roofed, under, begins() { shadeFrom = null; plantFrom = null; grass.from = [1e9, 0]; ear.turn(!!state.heard); requestAnimationFrame(draw); } };
  return self;
}
if (!gl) $('wait').textContent = 'This browser cannot draw the fall (it has no WebGL 2)';
else {
  handled();
  go('fall', tolds.fall.places[Number(location.hash.match(/place-(\d+)/)?.[1] ?? 0)] ?? tolds.fall.places[0]).catch((e) => { console.error(e); $('wait').hidden = false; $('wait').textContent = `The fall could not be drawn here: ${e.message.slice(0, 400)}`; });
}
