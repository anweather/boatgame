const $ = (id) => document.getElementById(id), view = $('view'), told = JSON.parse($('told').textContent), gl = view.getContext('webgl2', { antialias: true, alpha: false, powerPreference: 'high-performance' });
if (!gl) { $('wait').textContent = 'This browser cannot draw it: it needs WebGL 2.'; throw new Error('no webgl2'); }
const Eye = 1.62, Pace = 1.7, Hurry = 4.2, Dark = 4096;
const state = { at: [0, 0, 0], feet: 0, yaw: 0, pitch: 0, keys: new Set(), light: 'morning', stuff: 1, age: 0.62, used: 0.7, clock: 3, drawn: 0, moved: 0, places: true, falls: 0 };
const mul = (a, b) => Float32Array.from({ length: 16 }, (_, i) => a[i % 4] * b[i - (i % 4)] + a[(i % 4) + 4] * b[i - (i % 4) + 1] + a[(i % 4) + 8] * b[i - (i % 4) + 2] + a[(i % 4) + 12] * b[i - (i % 4) + 3]);
const looking = (from, f) => { const r = norm(cross([0, 1, 0], f)), u = cross(f, r); return Float32Array.from([r[0], u[0], f[0], 0, r[1], u[1], f[1], 0, r[2], u[2], f[2], 0, -dot(r, from), -dot(u, from), -dot(f, from), 1]); };

const Lights = {
  morning: { sun: [-0.62, 0.55, -0.56], sunny: [3.1, 2.55, 1.85], sky: [1.15, 1.3, 1.32], blue: [0.5, 0.62, 0.72], soil: [0.6, 0.5, 0.36], haze: [0.62, 0.68, 0.66], glow: [0.5, 0.4, 0.22], thick: 0.0085 },
  noon: { sun: [0.24, 0.9, -0.36], sunny: [2.5, 2.3, 1.9], sky: [1.15, 1.36, 1.55], blue: [0.2, 0.4, 0.74], soil: [0.68, 0.58, 0.42], haze: [0.47, 0.6, 0.73], glow: [0.2, 0.18, 0.12], thick: 0.0045 },
  evening: { sun: [0.8, 0.24, 0.55], sunny: [2.9, 1.6, 0.7], sky: [0.95, 0.92, 1.08], blue: [0.42, 0.45, 0.6], soil: [0.55, 0.4, 0.28], haze: [0.74, 0.56, 0.45], glow: [0.95, 0.5, 0.2], thick: 0.0075 },
};
const Stuffs = ['Logs', 'Squared timbers', 'Slabs of the ledge', 'Hewn in the rock', 'Driftwood'];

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
  for (let i = 0; i < gl.getProgramParameter(p, gl.ACTIVE_UNIFORMS); i++) { const u = gl.getActiveUniform(p, i); at[u.name] = gl.getUniformLocation(p, u.name); }
  return { p, at };
}
const Kinds = { rock: 'rock', ground: 'ground', steps: 'steps', wood: 'wood', leaves: 'leaves', sea: 'sea', sky: 'sky' }, paints = {}, darks = {};
for (const k in Kinds) {
  paints[k] = program(k, looks[k].vert, looks[k].frag);
  if (k !== 'sea' && k !== 'sky') darks[k] = program(`${k} dark`, looks[k].vert, darkFrag(k === 'leaves'));
}

const unpacked = async (id) => new Uint8Array(await new Response(new Blob([Uint8Array.from(atob($(id).textContent), (c) => c.charCodeAt(0))]).stream().pipeThrough(new DecompressionStream('gzip'))).arrayBuffer());
const buffer = (data, kind = gl.ARRAY_BUFFER) => { const b = gl.createBuffer(); gl.bindBuffer(kind, b); gl.bufferData(kind, data, gl.STATIC_DRAW); return b; };

function meshed(parts, tris, many) {
  const vao = gl.createVertexArray();
  gl.bindVertexArray(vao);
  const held = [];
  for (const [slot, size, data, step = 0] of parts) {
    held.push(buffer(data));
    gl.enableVertexAttribArray(slot);
    gl.vertexAttribPointer(slot, size, gl.FLOAT, false, 0, 0);
    gl.vertexAttribDivisor(slot, step);
  }
  held.push(buffer(tris, gl.ELEMENT_ARRAY_BUFFER));
  gl.bindVertexArray(null);
  return { vao, count: tris.length, many, held };
}
const freed = (m) => { m.held.forEach((b) => gl.deleteBuffer(b)); gl.deleteVertexArray(m.vao); };

function texture(source, sharp) {
  const t = gl.createTexture();
  gl.bindTexture(gl.TEXTURE_2D, t);
  gl.pixelStorei(gl.UNPACK_PREMULTIPLY_ALPHA_WEBGL, sharp);
  gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGBA8, gl.RGBA, gl.UNSIGNED_BYTE, source);
  gl.pixelStorei(gl.UNPACK_PREMULTIPLY_ALPHA_WEBGL, false);
  gl.generateMipmap(gl.TEXTURE_2D);
  gl.texParameteri(gl.TEXTURE_2D, gl.TEXTURE_MIN_FILTER, gl.LINEAR_MIPMAP_LINEAR);
  const most = gl.getExtension('EXT_texture_filter_anisotropic');
  if (most) gl.texParameterf(gl.TEXTURE_2D, most.TEXTURE_MAX_ANISOTROPY_EXT, 4);
  return t;
}

function noised() {
  const N = 32, r = seeded(77), data = new Uint8Array(N * N * N * 4);
  for (let i = 0; i < data.length; i++) data[i] = Math.floor(r() * 256);
  const t = gl.createTexture();
  gl.bindTexture(gl.TEXTURE_3D, t);
  gl.texImage3D(gl.TEXTURE_3D, 0, gl.RGBA8, N, N, N, 0, gl.RGBA, gl.UNSIGNED_BYTE, data);
  gl.texParameteri(gl.TEXTURE_3D, gl.TEXTURE_MIN_FILTER, gl.LINEAR);
  gl.texParameteri(gl.TEXTURE_3D, gl.TEXTURE_MAG_FILTER, gl.LINEAR);
  return t;
}

const things = [], hold = {};
const [gx, gz, gw, gl_, ge] = told.grid, [wx, wz, ww, wl, we, wm] = told.walk;
let bare, walk, cut, laid;

function read(grid, x, z) {
  const u = Math.min(Math.max((x - gx) / ge, 0), gw - 1.001), v = Math.min(Math.max((z - gz) / ge, 0), gl_ - 1.001), i = Math.floor(u), k = Math.floor(v), n = k * gw + i, a = u - i, b = v - k;
  return (grid[n] * (1 - a) + grid[n + 1] * a) * (1 - b) + (grid[n + gw] * (1 - a) + grid[n + gw + 1] * a) * b;
}

function gridMesh(high, x0, z0, wide, long, step) {
  const at = new Float32Array(wide * long * 3), up = new Float32Array(wide * long * 3), tris = new Uint32Array((wide - 1) * (long - 1) * 6);
  for (let k = 0; k < long; k++) for (let i = 0; i < wide; i++) {
    const n = k * wide + i, dx = high[k * wide + Math.min(i + 1, wide - 1)] - high[k * wide + Math.max(i - 1, 0)], dz = high[Math.min(k + 1, long - 1) * wide + i] - high[Math.max(k - 1, 0) * wide + i];
    at.set([x0 + i * step, high[n], z0 + k * step], n * 3);
    up.set(norm([-dx, 2 * step, -dz]), n * 3);
  }
  let t = 0;
  for (let k = 0; k + 1 < long; k++) for (let i = 0; i + 1 < wide; i++) { const n = k * wide + i; tris.set([n, n + wide, n + 1, n + 1, n + wide, n + wide + 1], t); t += 6; }
  return meshed([[0, 3, at], [1, 3, up]], tris);
}

function stepped() {
  const v2 = (x, y) => { const v = kit.Vector2$.fresh(); v.x = x; v.y = y; return v; }, line = told.way.map(([x, z]) => v2(x, z)), path = kit.WornPath$.Along(line, 0.72, 1, 3, told.seed);
  path.halfWide.length = 0;
  path.halfWide.push(...told.half);
  laid = kit.StepsLaid$.make(path, (p) => read(bare, p.x, p.y), state.stuff, state.age, state.used);
  cut = bare.slice();
  const near = new Set();
  for (const [x, z] of told.way) for (let k = -7; k <= 7; k++) for (let i = -7; i <= 7; i++) near.add((Math.round((z - gz) / ge) + k) * gw + Math.round((x - gx) / ge) + i);
  for (const n of near) if (n >= 0 && n < cut.length) cut[n] -= laid.Under(v2(gx + (n % gw) * ge, gz + Math.floor(n / gw) * ge));
  const s = kit.StepsShapes$.Of(laid), three = (l) => { const f = new Float32Array(l.length * 3); l.forEach((p, i) => f.set([p.x, p.y, p.z], i * 3)); return f; }, four = new Float32Array(s.told.length * 4), two = new Float32Array(s.grain.length * 2);
  s.told.forEach((c, i) => four.set([c.r, c.g, c.b, c.a], i * 4));
  s.grain.forEach((c, i) => two.set([c.x, c.y], i * 2));
  if (hold.steps) { freed(hold.steps.mesh); freed(hold.ground.mesh); }
  hold.steps ??= { kind: 'steps' };
  hold.ground ??= { kind: 'ground', hole: [0, 0, 0, 0] };
  hold.steps.mesh = meshed([[0, 3, three(s.verts)], [1, 3, three(s.normals)], [2, 4, four], [3, 2, two]], Uint32Array.from(s.tris));
  hold.ground.mesh = gridMesh(cut, gx, gz, gw, gl_, ge);
  hold.stepTris = s.tris.length / 3;
  state.moved = 1;
}

const stepHigh = (x, z) => { const v = kit.Vector2$.fresh(); v.x = x; v.y = z; return laid.Height(v); };

function stands(x, z, feet, up) {
  let best = null;
  const i = Math.round((x - wx) / we), k = Math.round((z - wz) / we);
  if (i < 0 || k < 0 || i >= ww || k >= wl) return null;
  for (let n = 0; n < wm; n++) {
    const h = walk[(k * ww + i) * wm + n];
    if (h > -32768 && h * 0.002 <= feet + up) best = h * 0.002;
  }
  if (best === null) return null;
  const g = read(bare, x, z);
  return Math.abs(best - read(bare, wx + i * we, wz + k * we)) < 0.12 ? stepHigh(x, z) : best;
}

function grown(kinds, places, leaf, low) {
  kinds.forEach((shape, k) => {
    const mine = places.filter((p) => p.kind % kinds.length === k);
    if (!mine.length) return;
    const place = new Float32Array(mine.length * 4), turn = new Float32Array(mine.length * 2), lean = new Float32Array(mine.length * 3);
    mine.forEach((p, i) => { place.set([...p.at, p.size], i * 4); turn.set([p.turn * Math.PI / 180, p.own], i * 2); lean.set(p.up, i * 3); });
    const parts = [[0, 3, Float32Array.from(shape.at)], [1, 3, Float32Array.from(shape.up)], [2, 2, Float32Array.from(shape.on)], [4, 4, place, 1], [5, 2, turn, 1]];
    if (leaf) parts.push([6, 3, lean, 1]);
    things.push({ kind: leaf ? 'leaves' : 'wood', leaf, low, mesh: meshed(parts, Uint32Array.from(shape.tris), mine.length), near: low ? 60 : 0 });
  });
}

function planted() {
  const r = seeded(31), of = (g, k) => ({ at: g.slice(0, 3), up: g.slice(3, 6), size: g[6], turn: g[7], kind: k, own: r() });
  const kinds = [tree(1, 23, 0.36, 2.5), tree(2, 27, 0.46, 2.7), tree(3, 19, 0.24, 2.2), tree(4, 25, 0.3, 2.4)], stands_ = told.trees.map((g, i) => of(g, i % 4)), spray = texture(sprays(3, ['#41591f', '#4f6a26', '#364c1c', '#61782f', '#4a6124']), false), green = texture(sprays(8, ['#55702c', '#6a8534', '#7b9440']), false);
  grown(kinds.map((k) => k.wood), stands_, null, 0);
  grown(kinds.map((k) => k.leaves), stands_, spray, 0);
  const bushes = [];
  for (let k = 0; k < 700 && bushes.length < 230; k++) {
    const x = -46 + r() * 90, z = -46 + r() * 92, near = told.way.reduce((m, p) => Math.min(m, Math.hypot(p[0] - x, p[1] - z)), 99), over = (x - 27.5) * 0.86 + (z - 36.2) * 0.51;
    if (near < 5.5 || over > -5 && over < 7 || stands(x, z, 99, 0) === null && Math.abs(x) < 28) continue;
    bushes.push({ at: [x, over > 7 ? farHigh(x, z) : x > gx && z > gz && x < gx + gw * ge && z < gz + gl_ * ge ? read(bare, x, z) : farHigh(x, z), z], up: [0, 1, 0], size: 0.7 + 1.3 * r() * r(), turn: r() * 360, kind: Math.floor(r() * 3), own: r() });
  }
  grown([bush(1), bush(2), bush(3)], bushes, green, 0);
  const slope = [];
  for (let k = 0; k < 900; k++) { const a = r(), x = 30 + a * 60 + r() * 20, z = 0 + r() * 100, over = (x - 27.5) * 0.86 + (z - 36.2) * 0.51; if (over > 9 && over < 60) slope.push({ at: [x, farHigh(x, z), z], up: [0, 1, 0], size: 1.4 + 2.2 * r(), turn: r() * 360, kind: Math.floor(r() * 3), own: r() }); }
  grown([bush(4), bush(5), bush(6)], slope, spray, 0);
  const blades = [];
  for (let k = 0; k < 9000 && blades.length < 2600; k++) {
    const x = 14 + r() * 30, z = 20 + r() * 34, over = (x - 27.5) * 0.86 + (z - 36.2) * 0.51, near = told.way.reduce((m, q) => Math.min(m, Math.hypot(q[0] - x, q[1] - z)), 99);
    if (over < -7 || over > 12 || near < 0.9 || Math.sin(x * 1.3 + 2 * Math.sin(z * 0.7)) + Math.sin(z * 1.7) < -0.7) continue;
    const g = read(bare, x, z), h = stands(x, z, g + 1.5, 0.3);
    if (h === null || h > g + 0.06) continue;
    blades.push({ at: [x, g - 0.02, z], up: norm([0.25, 1, 0.12]), size: 0.13 + 0.2 * r(), turn: r() * 360, kind: Math.floor(r() * 3), own: r() });
  }
  grown([turf(1), turf(2), turf(3)], blades, texture(grass(), false), 1);
  const fronds = texture(frond(), false);
  grown([fern(1, 9), fern(2, 11), fern(3, 6), fern(4, 7)], told.ferns.map((g) => of(g, (g[8] ? 2 : 0) + (r() < 0.5 ? 0 : 1))), fronds, 1);
  const leaves = [];
  for (let k = 0; k < 26000 && leaves.length < 7000; k++) {
    const p = told.way[Math.floor(r() * (told.way.length - 6))], x = p[0] + (r() - 0.5) * 9 * Math.sqrt(r()), z = p[1] + (r() - 0.5) * 9 * Math.sqrt(r()), near = told.way.reduce((m, q) => Math.min(m, Math.hypot(q[0] - x, q[1] - z)), 99);
    if (r() > Math.min(1, 0.16 + near * 0.5)) continue;
    const h = stands(x, z, read(bare, x, z) + 2.5, 0.1);
    if (h === null) continue;
    leaves.push({ at: [x, h + 0.004, z], up: norm([(r() - 0.5) * 0.5, 1, (r() - 0.5) * 0.5]), size: 0.07 + 0.06 * r(), turn: r() * 360, kind: Math.floor(r() * 8), own: r() });
  }
  grown(Array.from({ length: 8 }, (_, k) => deadLeaf(k)), leaves, texture(deadLeaves(), false), 1);
}

let farOf;
const farHigh = (x, z) => { const [fx, fz, fw, fe] = told.far, i = Math.min(Math.max(Math.round((x - fx) / fe), 0), fw - 1), k = Math.min(Math.max(Math.round((z - fz) / fe), 0), fw - 1); return farOf[k * fw + i]; };

async function begun() {
  const [rock, ground, far, walked] = await Promise.all(['rock', 'ground', 'far', 'walk'].map(unpacked)), N = told.corners;
  walk = new Int16Array(walked.buffer);
  farOf = new Float32Array(far.buffer);
  const many = gw * gl_;
  bare = new Float32Array(ground.buffer.slice(0, many * 4));
  const vao = gl.createVertexArray();
  gl.bindVertexArray(vao);
  buffer(rock.subarray(0, N * 20));
  for (const [slot, size, kind, from] of [[0, 4, gl.SHORT, 0], [1, 4, gl.BYTE, 8], [2, 4, gl.UNSIGNED_BYTE, 12], [3, 2, gl.SHORT, 16]]) { gl.enableVertexAttribArray(slot); gl.vertexAttribPointer(slot, size, kind, true, 20, from); }
  const tris = new Uint32Array(rock.buffer.slice(N * 20));
  buffer(tris, gl.ELEMENT_ARRAY_BUFFER);
  gl.bindVertexArray(null);
  things.push({ kind: 'rock', mesh: { vao, count: tris.length } });
  const lies = new Uint8Array(many * 4);
  for (let i = 0; i < many; i++) lies.set([ground[many * 4 + i], ground[many * 5 + i], ground[many * 6 + i], 255], i * 4);
  hold.lies = gl.createTexture();
  gl.bindTexture(gl.TEXTURE_2D, hold.lies);
  gl.texImage2D(gl.TEXTURE_2D, 0, gl.RGBA8, gw, gl_, 0, gl.RGBA, gl.UNSIGNED_BYTE, lies);
  for (const [k, v] of [[gl.TEXTURE_MIN_FILTER, gl.LINEAR], [gl.TEXTURE_MAG_FILTER, gl.LINEAR], [gl.TEXTURE_WRAP_S, gl.CLAMP_TO_EDGE], [gl.TEXTURE_WRAP_T, gl.CLAMP_TO_EDGE]]) gl.texParameteri(gl.TEXTURE_2D, k, v);
  hold.noise = noised();
  hold.litter = texture(litter(), false);
  stepped();
  things.push(hold.steps, hold.ground, { kind: 'ground', hole: [gx + 0.3, gz + 0.3, (gw - 1) * ge - 0.6, (gl_ - 1) * ge - 0.6], mesh: gridMesh(farOf, told.far[0], told.far[1], told.far[2], told.far[2], told.far[3]) });
  const boat = told.boat, up = new Float32Array(boat.verts.length);
  for (let t = 0; t < boat.tris.length; t += 3) { const [a, b, c] = [0, 1, 2].map((k) => boat.verts.slice(boat.tris[t + k] * 3, boat.tris[t + k] * 3 + 3)), n = cross(b.map((v, k) => v - a[k]), c.map((v, k) => v - a[k])); for (let k = 0; k < 3; k++) for (let m = 0; m < 3; m++) up[boat.tris[t + k] * 3 + m] += n[m]; }
  for (let i = 0; i < up.length; i += 3) up.set(norm([...up.subarray(i, i + 3)]), i);
  const V = boat.verts.length / 3, what = new Float32Array(V * 4), grain = new Float32Array(V * 2);
  for (let i = 0; i < V; i++) { what.set([0.85, 0, 0.2, 0.25], i * 4); grain.set([boat.verts[i * 3] * told.out[0] + boat.verts[i * 3 + 2] * told.out[1] + 90, boat.verts[i * 3 + 1] + boat.verts[i * 3]], i * 2); }
  things.push({ kind: 'steps', carved: true, mesh: meshed([[0, 3, Float32Array.from(boat.verts)], [1, 3, up], [2, 4, what], [3, 2, grain]], Uint32Array.from(boat.tris)) });
  planted();
  const sea = [], sees = [];
  for (let ring = 0; ring < 30; ring++) for (let k = 0; k <= 48; k++) { const far_ = ring === 0 ? 0 : 6 * Math.pow(1.262, ring), a = k / 48 * 6.2832; sea.push(Math.cos(a) * far_, -23.4, Math.sin(a) * far_); }
  for (let ring = 0; ring < 29; ring++) for (let k = 0; k < 48; k++) { const a = ring * 49 + k; sees.push(a, a + 1, a + 49, a + 1, a + 50, a + 49); }
  things.push({ kind: 'sea', mesh: meshed([[0, 3, Float32Array.from(sea)]], Uint32Array.from(sees)) });
  things.push({ kind: 'ground', isle: true, hole: [0, 0, 0.001, 0.001], mesh: isle() });
  things.push({ kind: 'sky', mesh: meshed([[0, 3, Float32Array.from([-1, -1, -1, 1, -1, -1, 1, 1, -1, -1, 1, -1, -1, -1, 1, 1, -1, 1, 1, 1, 1, -1, 1, 1])]], Uint32Array.from([0, 1, 2, 0, 2, 3, 4, 6, 5, 4, 7, 6, 0, 4, 5, 0, 5, 1, 3, 2, 6, 3, 6, 7, 0, 3, 7, 0, 7, 4, 1, 5, 6, 1, 6, 2])) });
  hold.dark = gl.createTexture();
  gl.bindTexture(gl.TEXTURE_2D, hold.dark);
  gl.texImage2D(gl.TEXTURE_2D, 0, gl.DEPTH_COMPONENT24, Dark, Dark, 0, gl.DEPTH_COMPONENT, gl.UNSIGNED_INT, null);
  for (const [k, v] of [[gl.TEXTURE_MIN_FILTER, gl.LINEAR], [gl.TEXTURE_MAG_FILTER, gl.LINEAR], [gl.TEXTURE_COMPARE_MODE, gl.COMPARE_REF_TO_TEXTURE], [gl.TEXTURE_WRAP_S, gl.CLAMP_TO_EDGE], [gl.TEXTURE_WRAP_T, gl.CLAMP_TO_EDGE]]) gl.texParameteri(gl.TEXTURE_2D, k, v);
  hold.frame = gl.createFramebuffer();
  gl.bindFramebuffer(gl.FRAMEBUFFER, hold.frame);
  gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.DEPTH_ATTACHMENT, gl.TEXTURE_2D, hold.dark, 0);
  gl.bindFramebuffer(gl.FRAMEBUFFER, null);
  $('wait').remove();
  if (!window.claude?.hot?.data?.at) go(0);
  requestAnimationFrame(frame);
}

function isle() {
  const wide = 60, high = new Float32Array(wide * wide), r = seeded(5), at = [27 + told.out[0] * 1500, 36 + told.out[1] * 1500];
  for (let k = 0; k < wide; k++) for (let i = 0; i < wide; i++) { const x = (i / wide - 0.5) * 2, z = (k / wide - 0.5) * 2, a = Math.exp(-(((x + 0.3) ** 2) * 7 + z * z * 6)), b = Math.exp(-(((x - 0.35) ** 2) * 12 + (z - 0.1) ** 2 * 10)); high[k * wide + i] = -34 + 105 * a + 58 * b + 5 * Math.sin(i * 0.9) * Math.sin(k * 0.8) * (a + b); }
  return gridMesh(high, at[0] - 300, at[1] - 300, wide, wide, 10);
}

function shone(l) {
  const f = norm(l.sun).map((v) => -v), middle = [3, 6, 14], from = middle.map((v, k) => v - f[k] * 90), see = looking(from, f), half = 46;
  return mul(Float32Array.from([1 / half, 0, 0, 0, 0, 1 / half, 0, 0, 0, 0, 2 / 180, 0, 0, 0, -1, 1]), see);
}

function drawn(t, prog, see, l) {
  const { p, at } = prog;
  gl.useProgram(p);
  gl.uniformMatrix4fv(at.uSee, false, see);
  if (at.uShade) gl.uniformMatrix4fv(at.uShade, false, hold.shade);
  if (at.uEye) gl.uniform3fv(at.uEye, state.eye);
  if (at.uSun) gl.uniform3fv(at.uSun, norm(l.sun));
  if (at.uSunny) gl.uniform3fv(at.uSunny, l.sunny);
  if (at.uSky) gl.uniform3fv(at.uSky, l.sky);
  if (at.uBlue) gl.uniform3fv(at.uBlue, l.blue);
  if (at.uSoil) gl.uniform3fv(at.uSoil, l.soil);
  if (at.uHaze) gl.uniform3fv(at.uHaze, l.haze);
  if (at.uGlow) gl.uniform3fv(at.uGlow, l.glow);
  if (at.uThick) gl.uniform1f(at.uThick, t.isle ? 0.0012 : l.thick);
  if (at.uClock) gl.uniform1f(at.uClock, state.clock);
  if (at.uGrid) gl.uniform4f(at.uGrid, gx - ge / 2, gz - ge / 2, gw * ge, gl_ * ge);
  if (at.uBedUp) gl.uniform3fv(at.uBedUp, told.bedUp);
  if (at.uHole) gl.uniform4fv(at.uHole, t.hole);
  if (at.uStuff) gl.uniform1f(at.uStuff, t.carved ? 1 : state.stuff);
  if (at.uAge) gl.uniform1f(at.uAge, t.carved ? 0.25 : state.age);
  if (at.uLow) gl.uniform1f(at.uLow, t.low ? 1 : 0);
  let unit = 0;
  for (const [name, kind, tex] of [['uDark', gl.TEXTURE_2D, hold.dark], ['uNoise', gl.TEXTURE_3D, hold.noise], ['uLies', gl.TEXTURE_2D, hold.lies], ['uLitter', gl.TEXTURE_2D, hold.litter], ['uLeaf', gl.TEXTURE_2D, t.leaf]]) {
    if (!at[name]) continue;
    gl.activeTexture(gl.TEXTURE0 + unit);
    gl.bindTexture(kind, tex);
    gl.uniform1i(at[name], unit++);
  }
  gl.bindVertexArray(t.mesh.vao);
  if (t.mesh.many) gl.drawElementsInstanced(gl.TRIANGLES, t.mesh.count, gl.UNSIGNED_INT, 0, t.mesh.many);
  else gl.drawElements(gl.TRIANGLES, t.mesh.count, gl.UNSIGNED_INT, 0);
}

function shaded(l) {
  hold.shade = shone(l);
  gl.bindFramebuffer(gl.FRAMEBUFFER, hold.frame);
  gl.viewport(0, 0, Dark, Dark);
  gl.clear(gl.DEPTH_BUFFER_BIT);
  gl.enable(gl.POLYGON_OFFSET_FILL);
  gl.polygonOffset(1.5, 3);
  const none = hold.dark;
  hold.dark = null;
  for (const t of things) if (darks[t.kind] && !t.isle) drawn(t, darks[t.kind], hold.shade, l);
  hold.dark = none;
  gl.disable(gl.POLYGON_OFFSET_FILL);
  gl.bindFramebuffer(gl.FRAMEBUFFER, null);
  hold.shadedAs = state.light;
  state.moved = 0;
}

function draw() {
  const l = Lights[state.light], ratio = Math.min(devicePixelRatio || 1, 2) * (hold.share ?? 1), w = Math.round(view.clientWidth * ratio), h = Math.round(view.clientHeight * ratio);
  if (view.width !== w || view.height !== h) [view.width, view.height] = [w, h];
  gl.enable(gl.DEPTH_TEST);
  if (hold.shadedAs !== state.light || state.moved) shaded(l);
  const c = Math.cos(state.pitch), f = [Math.sin(state.yaw) * c, Math.sin(state.pitch), Math.cos(state.yaw) * c];
  state.eye = [state.at[0], state.at[1] + Eye - (state.sits ? 0.5 : 0), state.at[2]];
  const near = 0.08, far = 3000, up = 1 / Math.tan((w > h ? 0.5 : 0.62) * (hold.zoom ?? 1)), see = mul(Float32Array.from([up * h / w, 0, 0, 0, 0, up, 0, 0, 0, 0, (far + near) / (far - near), 1, 0, 0, -2 * far * near / (far - near), 0]), looking(state.eye, f));
  gl.viewport(0, 0, w, h);
  gl.clear(gl.DEPTH_BUFFER_BIT | gl.COLOR_BUFFER_BIT);
  for (const t of things) drawn(t, paints[t.kind], see, l);
  state.drawn++;
}

function step(dt) {
  const k = state.keys, on = (k.has('w') || k.has('arrowup') || state.led ? 1 : 0) - (k.has('s') || k.has('arrowdown') ? 1 : 0), by = (k.has('d') || k.has('arrowright') ? 1 : 0) - (k.has('a') || k.has('arrowleft') ? 1 : 0);
  if (on || by) {
    state.sits = false;
    const pace = (k.has('shift') ? Hurry : Pace) * dt / Math.hypot(on, by), s = Math.sin(state.yaw), c = Math.cos(state.yaw), dx = (s * on + c * by) * pace, dz = (c * on - s * by) * pace;
    for (const [x, z] of [[dx, dz], [dx, 0], [0, dz]]) {
      if (!x && !z) continue;
      const to = stands(state.at[0] + x, state.at[2] + z, state.feet, 0.48);
      if (to === null) continue;
      state.at[0] += x;
      state.at[2] += z;
      break;
    }
  }
  const to = stands(state.at[0], state.at[2], state.feet, 0.48);
  if (to !== null) {
    if (state.feet - to > 0.5) { state.falls += 9.8 * dt; state.feet = Math.max(to, state.feet - state.falls * dt); } else { state.falls = 0; state.feet = to; }
  }
  state.at[1] += (state.feet - state.at[1]) * Math.min(1, dt * 9);
  if (state.feet < state.at[1] - 1) state.at[1] = state.feet;
}

const along = (s) => { let gone = -8; for (let i = 1; i < told.way.length; i++) { const [a, b] = [told.way[i - 1], told.way[i]], l = Math.hypot(b[0] - a[0], b[1] - a[1]); if (gone + l >= s) { const t = (s - gone) / l; return [a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t]; } gone += l; } return told.way.at(-1); };
const Places = [
  { name: 'The mouth', s: 0.6, to: 9.5, up: 1.5 }, { name: 'By the pillar', s: 4.4, to: 12.5, up: 1.7 }, { name: 'On the steps', s: 6.5, to: 14.5, up: 1.3 }, { name: 'Under the lip', s: 12.8, to: 21, up: 1.9 },
  { name: 'The turn', s: 18.2, to: 25.5, up: 2.2 }, { name: 'The last climb', s: 30.5, to: 40, up: 1.9 }, { name: 'The high place', s: 45.2, look: 'sea' }, { name: 'The seat', look: 'seat' }, { name: 'What was left', look: 'left' }, { name: 'Back down', s: 24, to: 16, up: 0.2 },
];

function go(k) {
  const p = typeof k === 'number' ? Places[k] : k, face = (from, to) => { const d = to.map((v, i) => v - from[i]); state.yaw = Math.atan2(d[0], d[2]); state.pitch = Math.atan2(d[1], Math.hypot(d[0], d[2])); };
  const put = (x, z) => { const g = stands(x, z, read(bare, x, z) + 1, 0.3) ?? read(bare, x, z); state.at = [x, g, z]; state.feet = g; return [x, g + Eye, z]; }, o = told.out;
  state.sits = false;
  if (p.look === 'seat') { const e = told.seat; put(e[0] - o[0] * 2.6 - o[1] * 1.6, e[2] - o[1] * 2.6 + o[0] * 1.6); face([state.at[0], state.at[1] + Eye, state.at[2]], [e[0] + o[0] * 2, e[1] + 0.35, e[2] + o[1] * 2]); }
  else if (p.look === 'left') { const e = told.left; put(e[0] - o[0] * 0.95 - o[1] * 0.42, e[2] - o[1] * 0.95 + o[0] * 0.42); state.at[1] = e[1] + 0.42 - Eye; face([state.at[0], state.at[1] + Eye, state.at[2]], [e[0], e[1] + 0.13, e[2]]); }
  else {
    const a = p.eye ?? along(p.s), e = put(a[0] + (p.off ?? 0), a[1]);
    if (p.look === 'sea') face(e, [e[0] + o[0] * 30, e[1] - 2.2, e[2] + o[1] * 30]);
    else { const b = p.at ?? along(p.to), g = read(bare, b[0], b[1]); face(e, [b[0] + (p.aside ?? 0), g + p.up, b[1]]); }
  }
  document.querySelectorAll('#places button').forEach((b, i) => b.classList.toggle('on', i === k));
}

let last = 0;
function frame(now) {
  const dt = Math.min((now - last) / 1000, 0.05);
  last = now;
  if (!state.held) { state.clock += dt; step(dt); draw(); }
  if (hold.asked && now - hold.asked > 160) { hold.asked = 0; stepped(); }
  requestAnimationFrame(frame);
}

Places.forEach((p, k) => { const b = document.createElement('button'); b.textContent = p.name; b.onclick = () => go(k); $('places').append(b); });
for (const name in Lights) { const b = document.createElement('button'); b.textContent = name[0].toUpperCase() + name.slice(1); b.dataset.light = name; b.onclick = () => { state.light = name; document.querySelectorAll('#lights button').forEach((x) => x.classList.toggle('on', x === b)); }; b.classList.toggle('on', name === state.light); $('lights').append(b); }
const said = () => { $('kind-said').textContent = Stuffs[state.stuff]; $('age-said').textContent = state.age < 0.2 ? 'just laid' : state.age < 0.5 ? 'some years' : state.age < 0.8 ? 'a lifetime' : 'older than anybody knows'; $('used-said').textContent = state.used < 0.25 ? 'seldom' : state.used < 0.65 ? 'now and then' : 'every day'; };
for (const [id, name] of [['kind', 'stuff'], ['age', 'age'], ['used', 'used']]) { $(id).value = state[name]; $(id).oninput = () => { state[name] = Number($(id).value); said(); hold.asked = performance.now(); }; }
said();
addEventListener('keydown', (e) => { if (e.target.tagName === 'INPUT' && e.key.startsWith('Arrow')) return; state.keys.add(e.key.toLowerCase()); if (e.key.startsWith('Arrow') || e.key === ' ') e.preventDefault(); });
addEventListener('keyup', (e) => state.keys.delete(e.key.toLowerCase()));
addEventListener('blur', () => state.keys.clear());
view.addEventListener('pointerdown', (e) => { view.setPointerCapture(e.pointerId); hold.drag = [e.clientX, e.clientY]; document.activeElement?.blur(); });
view.addEventListener('pointermove', (e) => { if (!hold.drag) return; state.yaw -= (e.clientX - hold.drag[0]) * 0.0042; state.pitch = Math.min(1.45, Math.max(-1.45, state.pitch + (e.clientY - hold.drag[1]) * 0.0042)); hold.drag = [e.clientX, e.clientY]; });
for (const k of ['pointerup', 'pointercancel']) view.addEventListener(k, () => { hold.drag = null; });
for (const k of ['pointerdown', 'pointerup', 'pointerleave', 'pointercancel']) $('walk-on').addEventListener(k, (e) => { state.led = k === 'pointerdown'; e.preventDefault(); });
window.claude?.hot?.snapshot(() => ({ light: state.light, stuff: state.stuff, age: state.age, used: state.used, at: state.at, feet: state.feet, yaw: state.yaw, pitch: state.pitch }));
Object.assign(state, window.claude?.hot?.data ?? {});
window.ledges = { state, hold, go, step, draw, stepped, stands, told, Places, things, along, Lights };
begun().catch((e) => { ($('wait') ?? document.body).textContent = `It could not be drawn: ${e.message}`; throw e; });
