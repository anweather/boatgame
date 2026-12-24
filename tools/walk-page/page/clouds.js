// The game's own clouds in the browser, live: the sky's shaders as clouds.mjs turned them, a part of a small picture marched each frame and kept as the eye turns, laid over any place's picture by its depth. Given where the eye is, the hour, the weather and the moon; a ladder of three steps keeps it as light as the machine needs.
import { Behind, Coming, Curved, Far, Layer, Near, Plain, Shown, Slices, Tile, Veil, Veiling } from './cloudlayer.js';

export const Ladder = [
  { name: 'fine', shown: 1, kept: 1 / 2, most: 56, scale: 0.7 },
  { name: 'middle', shown: 0.8, kept: 0.4, most: 40, scale: 0.6 },
  { name: 'light', shown: 0.6, kept: 1 / 3, most: 28, scale: 0.5 },
];
const FloorWhole = 690, ComesIn = 48;
const Sparse = 4, Order = [0, 10, 2, 8, 5, 15, 7, 13, 1, 11, 3, 9, 4, 14, 6, 12], Blend = 0.2, RaysBlend = 0.15, Untraced = 0.1;
const SlowOver = 27, QuickUnder = 11, JudgedFor = 45, JudgedWithin = 1500, TallMost = 1080, CloudChurn = 1.5, KeptLeast = 200, HoldsDrift = 24000;
const Spell = 2.4, FlashTint = [0.72, 0.82, 1], StormWide = 2600, FlashesOf = 0.4, Tone = { _ToneKnee: [0.75], _ToneWhiteSpread: [0.6] };

const unzipped = async (base, files) => {
  const parts = await Promise.all(files.map(async (f) => {
    const got = await fetch(base + f);
    if (!got.ok) throw new Error(`${f}: ${got.status}`);
    return f.endsWith('.json') ? Uint8Array.from(atob(await got.json()), (c) => c.charCodeAt(0)) : got.arrayBuffer();
  }));
  return new Response(new Blob(parts).stream().pipeThrough(new DecompressionStream('gzip'))).arrayBuffer();
};

const cross = (a, b) => [a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0]];
const unit = (v) => v.map((x) => x / Math.hypot(...v));

const skyOf = (weather) => weather.split('-')[0];
export const kindFor = (weather, high, base = 1500) => `march-${skyOf(weather)}-${high >= base + FloorWhole ? 'above' : high > base ? 'within' : 'under'}`;
const endsFor = (march) => (march.startsWith('march-storm') ? 'ends-storm' : 'ends-fair');

export class Clouds {
  constructor(gl, base = 'clouds/') {
    Object.assign(this, { gl, base, programs: {}, pictures: {}, weathers: {}, step: 0, frame: 0, forced: null, drift: 0, times: [], valid: false, spent: {}, mountain: null, come: 0 });
    this.fine = Boolean(gl.getExtension('EXT_color_buffer_float'));
    if (!this.fine && !gl.getExtension('EXT_color_buffer_half_float')) throw new Error('This screen cannot keep a picture of light');
    this.aniso = gl.getExtension('EXT_texture_filter_anisotropic');
    this.parallel = gl.getExtension('KHR_parallel_shader_compile');
    this.timer = gl.getExtension('EXT_disjoint_timer_query_webgl2');
    this.block = gl.createBuffer();
    this.empty = gl.createVertexArray();
    this.asked = [];
  }

  async begins(weather, moon, onStep = () => {}) {
    const got = async (f) => (await fetch(this.base + f)).json();
    const [shaders, light] = await Promise.all([got('shaders.json'), got('light.json')]);
    Object.assign(this, { shaders, light });
    const plain = ['fields', 'wander', 'warp', 'push', 'table', 'tone', 'sky', 'resolve', 'airs'];
    onStep('the shaders');
    const own = { layer: [Plain, this.sees?.(Layer) ?? Layer], ...(this.opened ? { opened: [Plain, this.opened(Layer)] } : {}), far: [Plain, Far], coming: [Plain, this.softens?.(Coming) ?? Coming], near: [Plain, Near], shown: [Plain, Shown], behind: [Behind, Shown], veil: [Veiling, Veil] };
    for (const [name, [vert, frag]] of Object.entries(own)) this.programs[name] = this.linking(name, vert, frag);
    await Promise.all([this.taken(light.pictures), this.weather(weather, moon), ...plain.map((n) => this.program(n)), ...Object.keys(own).map((n) => this.ready(n))]);
    this.fieldsMade();
  }

  marching(high, weather = this.now.weather) {
    const march = kindFor(weather, high, this.file.still._CloudBase[0]);
    return Promise.all([endsFor(march), march].map((n) => this.program(n)));
  }

  marches(high) {
    const wanted = kindFor(this.now.weather, high, this.file.still._CloudBase[0]), made = (n) => this.programs[n]?.p && !this.programs[n].loading, ready = (n) => made(n) && made(endsFor(n));
    if (!this.programs[wanted]) this.marching(high).catch((e) => console.warn(`the clouds stay away: ${e.message}`));
    if (ready(wanted)) return (this.marched = wanted);
    const near = Object.keys(this.programs).filter((n) => n.startsWith('march-') && ready(n)), sky = wanted.slice(0, wanted.lastIndexOf('-'));
    return near.find((n) => n === `${sky}-within`) ?? near.find((n) => n.startsWith(sky)) ?? near.find((n) => n === this.marched) ?? near[0] ?? null;
  }

  linking(name, vert, frag) {
    const gl = this.gl, p = gl.createProgram(), parts = [[gl.VERTEX_SHADER, vert], [gl.FRAGMENT_SHADER, frag]].map(([kind, text]) => {
      const s = gl.createShader(kind);
      gl.shaderSource(s, text);
      gl.compileShader(s);
      gl.attachShader(p, s);
      return s;
    });
    gl.linkProgram(p);
    return { name, p, parts, begun: performance.now() };
  }

  async program(name) {
    if (this.programs[name]) return this.programs[name].loading ?? this.programs[name];
    const place = (this.programs[name] = {});
    place.loading = (async () => {
      const text = await (await fetch(`${this.base}${name}.glsl`)).text();
      Object.assign(place, this.linking(name, text.includes('vec3 in_var_TEXCOORD0') ? Curved : Plain, text));
      await this.ready(name);
      place.loading = null;
      return place;
    })();
    return place.loading;
  }

  async ready(name) {
    const gl = this.gl, made = this.programs[name];
    while (this.parallel && !gl.getProgramParameter(made.p, this.parallel.COMPLETION_STATUS_KHR)) await new Promise((r) => setTimeout(r, 15));
    if (!gl.getProgramParameter(made.p, gl.LINK_STATUS)) throw new Error(`${name}: ${made.parts.map((s) => gl.getShaderInfoLog(s)).join(' ')}${gl.getProgramInfoLog(made.p)}`);
    this.spent[name] = performance.now() - made.begun;
    gl.useProgram(made.p);
    made.at = {};
    made.images = [];
    for (let i = 0, n = gl.getProgramParameter(made.p, gl.ACTIVE_UNIFORMS); i < n; i++) {
      const u = gl.getActiveUniform(made.p, i), where = gl.getUniformLocation(made.p, u.name);
      if (!where) continue;
      if ([gl.SAMPLER_2D, gl.SAMPLER_3D].includes(u.type)) {
        gl.uniform1i(where, made.images.length);
        made.images.push([u.name, u.type === gl.SAMPLER_3D ? gl.TEXTURE_3D : gl.TEXTURE_2D]);
      } else made.at[u.name.replace('[0]', '')] = [where, u.type, u.size];
    }
    const told = this.shaders.programs[name];
    if (told?.size) {
      gl.uniformBlockBinding(made.p, gl.getUniformBlockIndex(made.p, 'Told'), 0);
      made.told = told.told;
      made.data = new Float32Array(told.size / 4);
    }
    return made;
  }

  async taken({ files, index }) {
    const all = await unzipped(this.base, files);
    for (const [name, p] of Object.entries(index)) this.pictures[name] = this.picture(p, all);
  }

  picture(p, all) {
    const gl = this.gl, t = gl.createTexture(), kind = p.dims === 3 ? gl.TEXTURE_3D : gl.TEXTURE_2D, one = p.channels === 1, two = p.channels === 2;
    const inside = p.eight ? (one ? gl.R8 : two ? gl.RG8 : gl.RGBA8) : p.half || p.filter === 'linear' ? gl.RGBA16F : gl.RGBA32F, format = one ? gl.RED : two ? gl.RG : gl.RGBA, type = p.eight ? gl.UNSIGNED_BYTE : p.half ? gl.HALF_FLOAT : gl.FLOAT;
    const wide = p.eight ? 1 : p.half ? 2 : 4, mips = p.eight ? p.mips : 1;
    gl.bindTexture(kind, t);
    gl.pixelStorei(gl.UNPACK_ALIGNMENT, 1);
    gl.pixelStorei(gl.UNPACK_FLIP_Y_WEBGL, false);
    for (let m = 0, at = p.at; m < mips; m++) {
      const w = Math.max(1, p.width >> m), h = Math.max(1, p.height >> m), d = p.dims === 3 ? Math.max(1, p.depth >> m) : 1, long = w * h * d * p.channels, data = p.eight ? new Uint8Array(all, at, long) : p.half ? new Uint16Array(all, at, long) : new Float32Array(all.slice(at, at + long * 4));
      if (p.dims === 3) gl.texImage3D(kind, m, inside, w, h, d, 0, format, type, data);
      else gl.texImage2D(kind, m, inside, w, h, 0, format, type, data);
      at += long * wide;
    }
    const near = p.filter === 'nearest', wrap = p.wrap === 'repeat' ? gl.REPEAT : gl.CLAMP_TO_EDGE;
    gl.texParameteri(kind, gl.TEXTURE_MAX_LEVEL, mips - 1);
    gl.texParameteri(kind, gl.TEXTURE_MIN_FILTER, near ? gl.NEAREST : mips > 1 ? gl.LINEAR_MIPMAP_LINEAR : gl.LINEAR);
    gl.texParameteri(kind, gl.TEXTURE_MAG_FILTER, near ? gl.NEAREST : gl.LINEAR);
    for (const w of [gl.TEXTURE_WRAP_S, gl.TEXTURE_WRAP_T, gl.TEXTURE_WRAP_R]) gl.texParameteri(kind, w, wrap);
    if (p.filter === 'aniso' && this.aniso) gl.texParameterf(kind, this.aniso.TEXTURE_MAX_ANISOTROPY_EXT, 8);
    return t;
  }

  async weather(weather, moon) {
    const own = this.light.weathers[weather], file = own.moons[moon];
    const [all, rows] = await Promise.all([own.kept ? null : unzipped(this.base, own.pictures.files), file.rows ?? unzipped(this.base, [file.file]).then((b) => new Float32Array(b))]);
    own.kept ??= Object.fromEntries(Object.entries(own.pictures.index).map(([n, p]) => [n, this.picture(p, all)]));
    file.rows = rows;
    file.wide = file.moves.reduce((n, [, k]) => n + k, 0);
    Object.assign(this, { now: { weather, moon }, own, file, valid: false, tableFor: null });
  }

  at(hour) {
    const { hours } = this.light, { moves, rows, wide, still } = this.file, of = (n) => {
      let at = 0;
      for (const [name, k] of moves) {
        if (name === n) return [at, k];
        at += k;
      }
      return null;
    };
    let i = hours.findIndex((h) => h > hour) - 1;
    if (i < -1) i = hours.length - 1;
    const j = (i + 1) % hours.length, from = hours[i], till = j ? hours[j] : 24, told = { ...still };
    let u = (hour - from) / (till - from);
    const discs = ['_SunDisc'].map((n) => of(n)).filter(Boolean);
    if (discs.some(([k]) => rows[i * wide + k] !== rows[j * wide + k])) u = Math.round(u);
    let at = 0;
    for (const [name, k] of moves) {
      told[name] = Array.from({ length: k }, (_, c) => rows[i * wide + at + c] * (1 - u) + rows[j * wide + at + c] * u);
      at += k;
    }
    const [way, light] = ['_SunDirection', '_SunColor'].map((n) => of(n)), one = (k, [from_, many]) => Array.from({ length: many }, (_, c) => rows[k * wide + from_ + c]);
    if (way && light && one(i, way).reduce((n, v, c) => n + v * one(j, way)[c], 0) < 0) Object.assign(told, { _SunDirection: one(u < 0.5 ? i : j, way), _SunColor: one(u < 0.5 ? i : j, light).map((v) => v * Math.abs(1 - 2 * u)) });
    for (const n of ['_SunDirection', '_TrueSun']) if (told[n]) told[n] = unit(told[n]);
    for (const n of ['_MoonDir', '_MoonSmall']) if (told[n]) told[n] = [...unit(told[n].slice(0, 3)), told[n][3]];
    return told;
  }

  like(sun, morning = false) {
    let best = null;
    for (let h = morning ? 0 : 12; h <= (morning ? 12 : 23.98); h += 0.02) {
      const own = this.at(h), true_ = own._TrueSun ?? own._SunDirection, off = Math.abs(true_[1] - sun[1]);
      if (!best || off < best.off) best = { off, hour: h, turn: Math.atan2(true_[0], true_[2]) - Math.atan2(sun[0], sun[2]) };
    }
    return best;
  }

  moonlike(moon) {
    let best = null;
    for (let h = 0; h < 24; h += 0.05) {
      const own = this.at(h), at = own._SunDirection;
      if ((own._TrueSun ?? at)[1] > -0.2) continue;
      const off = Math.abs(at[1] - moon[1]);
      if (!best || off < best.off) best = { off, hour: h, turn: Math.atan2(at[0], at[2]) - Math.atan2(moon[0], moon[2]) };
    }
    return best ?? { hour: 0, turn: 0 };
  }

  target(name, wide, deep, kinds, wrap) {
    const gl = this.gl, kept = (this.targets ??= {})[name];
    if (kept?.wide === wide && kept.deep === deep) return kept;
    if (kept) {
      kept.pictures.forEach((t) => gl.deleteTexture(t));
      gl.deleteFramebuffer(kept.into);
    }
    const into = gl.createFramebuffer(), Kinds = { whole: this.fine ? [gl.RGBA32F, gl.RGBA, gl.FLOAT, gl.NEAREST] : [gl.RGBA16F, gl.RGBA], four: [gl.RGBA16F, gl.RGBA], two: [gl.RG16F, gl.RG], one: [gl.R16F, gl.RED] };
    gl.bindFramebuffer(gl.FRAMEBUFFER, into);
    const pictures = kinds.map((k, i) => {
      const t = gl.createTexture(), [inside, format, type = gl.HALF_FLOAT, filter = gl.LINEAR] = Kinds[k];
      gl.bindTexture(gl.TEXTURE_2D, t);
      gl.texImage2D(gl.TEXTURE_2D, 0, inside, wide, deep, 0, format, type, null);
      for (const f of [gl.TEXTURE_MIN_FILTER, gl.TEXTURE_MAG_FILTER]) gl.texParameteri(gl.TEXTURE_2D, f, filter);
      for (const w of [gl.TEXTURE_WRAP_S, gl.TEXTURE_WRAP_T]) gl.texParameteri(gl.TEXTURE_2D, w, wrap ?? gl.CLAMP_TO_EDGE);
      gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.COLOR_ATTACHMENT0 + i, gl.TEXTURE_2D, t, 0);
      return t;
    });
    gl.drawBuffers(kinds.map((_, i) => gl.COLOR_ATTACHMENT0 + i));
    return (this.targets[name] = { into, pictures, wide, deep });
  }

  pass(name, into, told, images, corners = 3) {
    const gl = this.gl, made = this.programs[name];
    if (into) gl.bindFramebuffer(gl.FRAMEBUFFER, into.into);
    if (into) gl.viewport(0, 0, into.wide, into.deep);
    gl.useProgram(made.p);
    if (made.told) {
      made.data.fill(0);
      for (const [n, [at, , many, stride]] of Object.entries(made.told)) {
        const v = told[n];
        if (!v) continue;
        if (many) for (let k = 0; k * 4 < v.length && k < many; k++) made.data.set(v.slice(k * 4, k * 4 + 4), at + k * stride);
        else made.data.set(v, at);
      }
      gl.bindBufferBase(gl.UNIFORM_BUFFER, 0, this.block);
      gl.bufferData(gl.UNIFORM_BUFFER, made.data, gl.STREAM_DRAW);
    }
    for (const [n, [where, type, many]] of Object.entries(made.at)) {
      const v = told[n];
      if (v === undefined || type === gl.FLOAT_MAT4) continue;
      if (type === gl.FLOAT) gl.uniform1f(where, v[0]);
      else if (type === gl.FLOAT_VEC2) gl.uniform2fv(where, v.slice(0, 2));
      else if (type === gl.FLOAT_VEC3) gl.uniform3fv(where, v.slice(0, 3));
      else gl.uniform4fv(where, v.slice(0, 4 * many));
    }
    made.images.forEach(([n, kind], unitAt) => {
      gl.activeTexture(gl.TEXTURE0 + unitAt);
      gl.bindTexture(kind, images?.[n] ?? this.own?.kept[n] ?? this.pictures[n] ?? this.nothing());
    });
    gl.drawArrays(gl.TRIANGLES, 0, corners);
  }

  nothing() {
    return (this.black ??= this.picture({ dims: 2, width: 1, height: 1, depth: 1, mips: 1, channels: 4, wrap: 'clamp', filter: 'nearest', eight: true, at: 0 }, new ArrayBuffer(4)));
  }

  plainState() {
    const gl = this.gl;
    this.was = [gl.BLEND, gl.DEPTH_TEST, gl.CULL_FACE, gl.SCISSOR_TEST, gl.STENCIL_TEST].filter((c) => gl.isEnabled(c));
    for (const c of this.was) gl.disable(c);
    gl.depthMask(false);
    gl.colorMask(true, true, true, true);
    gl.bindVertexArray(this.empty);
  }

  asItWas() {
    const gl = this.gl;
    for (const c of this.was) gl.enable(c);
    gl.depthMask(true);
    gl.bindVertexArray(null);
    gl.activeTexture(gl.TEXTURE0);
  }

  fieldsMade() {
    this.plainState();
    const told = this.at(12);
    for (const [name, pass, side] of [['_CloudFields', 'fields', 1024], ['_CloudWander', 'wander', 256], ['_CloudWarp', 'warp', 64], ['_CloudPush', 'push', 64]]) {
      const into = this.target(name, side, side, ['four'], this.gl.REPEAT);
      this.pass(pass, into, told);
      this.pictures[name] = into.pictures[0];
    }
    this.gl.bindFramebuffer(this.gl.FRAMEBUFFER, null);
    this.asItWas();
  }

  judged(ms) {
    if (this.forced !== null) return void (this.step = this.forced);
    this.times.push(ms);
    if (this.times.length < 9 || (this.times.length < JudgedFor && this.times.reduce((n, v) => n + v, 0) < JudgedWithin)) return;
    const middle = [...this.times].sort((a, b) => a - b)[this.times.length >> 1];
    this.times = [];
    const own = this.gpu ?? middle;
    if (middle > SlowOver && this.step < Ladder.length - 1) {
      this.step++;
      this.fellFrom = this.step - 1;
    } else if (this.gpu && own < QuickUnder / 2 && this.step > 0 && this.step - 1 !== this.fellFrom) this.step--;
  }

  timed(draws) {
    const gl = this.gl, t = this.timer;
    this.asked = this.asked.filter((q) => {
      if (!gl.getQueryParameter(q, gl.QUERY_RESULT_AVAILABLE)) return true;
      if (!gl.getParameter(t.GPU_DISJOINT_EXT)) this.gpu = (this.gpu ?? 0) * 0.9 + (gl.getQueryParameter(q, gl.QUERY_RESULT) / 1e6) * (this.gpu ? 0.1 : 1);
      gl.deleteQuery(q);
      return false;
    });
    if (!t || this.asked.length > 4) return draws();
    const q = gl.createQuery();
    gl.beginQuery(t.TIME_ELAPSED_EXT, q);
    draws();
    gl.endQuery(t.TIME_ELAPSED_EXT);
    this.asked.push(q);
  }

  frameOf({ eye, way, up = [0, 1, 0], fov, hour, clock = 0, wide, deep, at = this.light.place, drifts = 8, turn = 0 }) {
    const s = Math.sin(turn), c = Math.cos(turn), turned = ([x, y, z]) => [x * c + z * s, y, z * c - x * s];
    eye = turned(eye);
    const forward = unit(turned(way)), right = unit(cross(turned(up), forward)), over = cross(forward, right), tall = Math.tan((fov * Math.PI) / 360), tans = [(tall * wide) / deep, tall], wind = this.file.still._CloudWindDir;
    const gone = drifts * clock, back = gone % (2 * HoldsDrift), drift = back < HoldsDrift ? back : 2 * HoldsDrift - back, from = [eye[0] + at[0] - wind[0] * drift, eye[1], eye[2] + at[1] - wind[1] * drift];
    const sky = this.at(((hour % 24) + 24) % 24);
    if (sky._CloudWind) sky._CloudWind = [sky._CloudWind[0], sky._CloudWind[1] + clock * CloudChurn, sky._CloudWind[2], sky._CloudWind[3] + clock];
    const haze = this.haze(sky);
    return {
      clock, turned, eye, forward, tans, from, right, over, hour, wide, deep,
      told: {
        ...sky, ...Tone, _WorldSpaceCameraPos: from, _SkyTableEye: [eye[1]], _SkyTableSize: [192, 108], _CloudViewRight: right, _CloudViewUp: over, _CloudViewForward: forward, _CloudViewTan: tans,
        _FarHaze: haze, unity_FogColor: [...this.mean(haze), 1], _ScaledScreenParams: [wide, deep, 1 + 1 / wide, 1 + 1 / deep],         unity_MatrixInvV: [...right, 0, ...over, 0, ...forward.map((v) => -v), 0, ...from, 1], glstate_matrix_projection: [1 / tans[0], 0, 0, 0, 0, 1 / tans[1], 0, 0, 0, 0, -1, -1, 0, 0, 0, 0], ...(this.leads?.(from) ?? {}),
      },
    };
  }

  turnedBy(turn, [x, y, z]) {
    const s = Math.sin(turn), c = Math.cos(turn);
    return [x * c + z * s, y, z * c - x * s];
  }

  haze(sky) {
    const ring = new Float32Array(1024), own = sky._Haze, ways = own.length / 3;
    for (let i = 0; i < 256; i++) {
      const at = ((i + 0.5) / 256) * ways - 0.5 + ways, a = Math.floor(at), u = at - a;
      for (let c = 0; c < 3; c++) ring[i * 4 + c] = own[(a % ways) * 3 + c] * (1 - u) + own[((a + 1) % ways) * 3 + c] * u;
      ring[i * 4 + 3] = 1;
    }
    return Array.from(ring);
  }

  mean(ring) {
    return [0, 1, 2].map((c) => ring.reduce((n, v, i) => n + (i % 4 === c ? v : 0), 0) / 256);
  }

  makes(seen) {
    if (seen.ms) this.judged(seen.ms);
    const rung = Ladder[this.step], most = Math.min(1, TallMost / seen.deep) * rung.shown, now = { ...this.frameOf(seen), quiet: seen.quiet };
    this.plainState();
    this.timed(() => this.drawn(now, rung, Math.round(seen.wide * most), Math.round(seen.deep * most)));
    this.gl.bindFramebuffer(this.gl.FRAMEBUFFER, null);
    this.gl.viewport(0, 0, seen.wide, seen.deep);
    this.asItWas();
  }

  draw(seen) {
    this.makes(seen);
    if (seen.quiet) return;
    this.plainState();
    this.shows('shown');
    this.asItWas();
  }

  shows(name) {
    this.pass(name, undefined, { frame: [this.frame % 64] }, { toned: this.targets.toned.pictures[0] });
  }

  behind(much = 1) {
    const gl = this.gl;
    this.plainState();
    gl.enable(gl.DEPTH_TEST);
    const was = gl.getParameter(gl.DEPTH_FUNC);
    gl.depthFunc(gl.LEQUAL);
    if (much < 1) {
      gl.enable(gl.BLEND);
      gl.blendColor(0, 0, 0, much);
      gl.blendFunc(gl.CONSTANT_ALPHA, gl.ONE_MINUS_CONSTANT_ALPHA);
    }
    this.shows('behind');
    gl.disable(gl.BLEND);
    gl.depthFunc(was);
    gl.disable(gl.DEPTH_TEST);
    this.asItWas();
  }

  veils({ eye, way, seen, up = [0, 1, 0], much = 1, stands = 1e9 }) {
    const gl = this.gl, { tans } = this.before, forward = unit(way), right = unit(cross(up, forward)), over = cross(forward, right), made = this.programs.veil;
    this.plainState();
    gl.enable(gl.DEPTH_TEST);
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
    gl.useProgram(made.p);
    gl.uniformMatrix4fv(made.at.seen[0], false, seen);
    this.pass('veil', undefined, { forward, right, over, eye, tans, much: [much], stands: [stands] }, { toned: this.targets.toned.pictures[0], ...this.seen }, 6 * Slices * this.targets.near.wide * this.targets.near.deep);
    gl.disable(gl.BLEND);
    gl.disable(gl.DEPTH_TEST);
    this.asItWas();
  }

  drawn(now, rung, wide, deep) {
    const { told } = now, before = this.before ?? now;
    const table = this.target('table', 192, 108, ['four']), tableFor = `${now.hour.toFixed(2)} ${Math.round(now.eye[1] / 20)} ${this.now.weather} ${this.now.moon}`;
    if (this.tableFor !== tableFor) this.pass('table', table, told);
    this.tableFor = tableFor;
    const share = Math.min(1, Math.max(rung.kept, KeptLeast / Math.min(wide, deep))), w = Math.max(16, Math.round(wide * share)), h = Math.max(16, Math.round(deep * share)), tw = Math.ceil(w / Sparse), th = Math.ceil(h / Sparse);
    if (this.keptWide !== w || this.keptDeep !== h) this.valid = false;
    Object.assign(this, { keptWide: w, keptDeep: h });
    const traced = this.target('traced', tw, th, ['four', 'two']), kept = [0, 1].map((k) => this.target(`kept${k}`, w, h, ['four', 'one'])), far = [0, 1].map((k) => this.target(`far${k}`, tw, th, ['two']));
    const turn = Order[this.frame % 16], was = kept[this.write ?? 1], next = kept[1 - (this.write ?? 1)], farWas = far[this.write ?? 1], farNext = far[1 - (this.write ?? 1)];
    const frame = {
      ...told, _PrevViewRight: before.right, _PrevViewUp: before.over, _PrevViewForward: before.forward, _PrevViewTan: before.tans, _CloudMoved: now.from.map((v, i) => v - before.from[i]), _CloudFrame: [this.frame % 1024], _CloudSparse: [turn % Sparse, Math.floor(turn / Sparse), Sparse, Untraced],
      _CloudTexel: [1 / w, 1 / h, w, h], _CloudStepScale: [rung.scale], _CloudStepsMost: [rung.most], _CloudBlend: [Blend], _CloudRaysBlend: [RaysBlend], _CloudHistoryValid: [this.valid ? 1 : 0], _CloudFreshSoft: [1],
    };
    const pictures = { _SkyTable: table.pictures[0], _CloudTraced: traced.pictures[0], _CloudRaysTraced: traced.pictures[1], _CloudHistory: was.pictures[0], _CloudRaysHistory: was.pictures[1] };
    const march = this.marches(now.eye[1]);
    if (march) {
      const airs = this.target('airs', tw, th, ['whole', 'whole']), marched = this.target('marched', tw, th, ['whole', 'whole', 'whole']);
      Object.assign(pictures, { _CloudAirs: airs.pictures[0], _CloudBreaks: airs.pictures[1], _CloudLightMet: marched.pictures[0], _CloudRimMet: marched.pictures[1], _CloudWhereMet: marched.pictures[2] });
      this.pass('airs', airs, frame, pictures);
      this.pass(march, marched, frame, pictures);
      this.pass(endsFor(march), traced, frame, pictures);
      this.pass('resolve', next, frame, pictures);
      this.pass('far', farNext, { valid: frame._CloudHistoryValid }, { traced: traced.pictures[1], was: farWas.pictures[0] });
      this.come = Math.min(1, this.come + 1 / ComesIn);
    }
    const shown = this.coming(next, w, h, told);
    if (!now.quiet) this.finished(told, frame, pictures, shown, farNext, now, [wide, deep]);
    this.write = 1 - (this.write ?? 1);
    this.frame++;
    this.valid = Boolean(march);
    this.before = now;
    const near = this.target('near', Math.ceil(tw / Tile), Math.ceil(th / Tile), ['two']);
    this.seen = { clouds: shown.pictures[0], far: farNext.pictures[0] };
    if (!now.quiet) this.pass('near', near, {}, this.seen);
    this.seen.near = near.pictures[0];
    this.reads = { traced: tw * th, kept: [w, h], shown: [wide, deep] };
  }

  coming(next, w, h, told = {}) {
    const into = this.target('coming', w, h, ['four', 'one']);
    this.pass('coming', into, { ...told, ...this.tells, come: [this.come * this.come * (3 - 2 * this.come)] }, { clouds: next.pictures[0], rays: next.pictures[1] });
    return into;
  }

  finished(told, frame, pictures, next, farNext, now, [wide, deep]) {
    const sky = this.target('sky', wide, deep, ['four']), laid = this.target('laid', wide, deep, ['four']);
    pictures._CloudsTex = next.pictures[0];
    pictures._CloudRaysTex = next.pictures[1];
    this.pass('sky', sky, { ...told, _CloudStepScale: [1] }, pictures);
    this.pass(this.opens?.() ? 'opened' : 'layer', laid, { ...frame, ...this.shaded(now) }, { sky: sky.pictures[0], clouds: next.pictures[0], far: farNext.pictures[0], noise: this.pictures._CloudFoot });
    const toned = this.target('toned', wide, deep, ['four']);
    this.pass('tone', toned, told, { _BlitTexture: laid.pictures[0] });
  }

  flashed(clock) {
    if (skyOf(this.now.weather) !== 'storm') return { flash: [0, 0, 0], flashAt: [0, 0, 0, 0] };
    const [east, north] = this.stormAt ?? this.light.weathers[this.now.weather].moons.full.still._StormAfar, often = this.flashesOf ?? FlashesOf;
    let best = 0, at = [0, 0, 0, 0];
    for (let n = Math.floor(clock / Spell), k = n - 1; k <= n; k++) {
      const luck = (i) => {
        const x = Math.sin(k * 127.1 + i * 311.7) * 43758.5453;
        return x - Math.floor(x);
      };
      const s = clock - (k + luck(1) * 0.9) * Spell, h = luck(2);
      if (luck(0) > often || s < 0 || s > 0.6) continue;
      const second = 0.08 + 0.07 * h, third = 0.2 + 0.12 * h, f = Math.min(1, Math.exp(-s / 0.04) + (s > second ? 0.7 * Math.exp(-(s - second) / 0.04) : 0) + (s > third ? 0.5 * Math.exp(-(s - third) / 0.05) : 0));
      if (f <= best) continue;
      best = f;
      at = [east + (luck(3) - 0.5) * 2 * StormWide, 2200 + 4200 * luck(4), north + (luck(5) - 0.5) * 2 * StormWide, 0];
    }
    return { flash: FlashTint.map((v) => v * best * (this.flashMuch ?? 2.2)), flashAt: at };
  }

  shaded(now) {
    const m = this.mountain, at = m && now.turned([m.at[0], m.top, m.at[1]]);
    return { ...this.flashed(this.flashClock ?? now.clock), ...this.tells, paler: [this.paler ?? 0], rim: [this.rim ?? 0], eye: [0, now.eye[1], 0], peak: m ? [at[0] - now.eye[0], m.top, at[2] - now.eye[2], m.slope] : [0, 0, 0, 0] };
  }
}
