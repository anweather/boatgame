// Home's waterfall as the game makes it (HomeFallShape, told by Hill/Fell.cs) and draws it (GorgeFalls, GorgeWater and FallsMist under _HOME_FALL, FallRock, turned by hlsl.mjs into homefallshaders.js): the water broken on its ledges, its pool behind the boulders, the stream in its bed, the stepping stones, the wet rock and the spray. What a place shows of it is `fell` in places.json. The rock and the stones hold a body up, and the pool is to swim in.
import { readied, program, told, within } from './gl.js';
import { shared } from './shaders.js';
import * as paint from './homefallshaders.js';

const Columns = 16, WallTo = 260, SprayTo = 1800, BedTo = 170, StepsTo = 150, WaterTo = 1400, Flow = 0.62, Cell = 12, Wind = [0.92, -0.39, 0, 4], Solid = ['wall', 'steps'];

export class FellKept {
  constructor(town) {
    const said = (this.said = town.facts.fell);
    this.pool = town.section('fell-pool');
    this.pieces = Object.fromEntries(said.shown.map((n) => [n, read(town.section(`fell-${n}`), said.pieces[n])]));
    const cells = new Map();
    for (const n of Solid) {
      const p = this.pieces[n];
      if (!p) continue;
      for (let t = 0; t < p.tri.length; t += 3) {
        const at = [0, 1, 2].flatMap((k) => [...p.at.subarray(p.tri[t + k] * Columns, p.tri[t + k] * Columns + 3)]), key = `${Math.floor(at[0] / Cell)},${Math.floor(at[2] / Cell)}`, c = cells.get(key) ?? { fell: [], lo: [1e9, 1e9, 1e9], hi: [-1e9, -1e9, -1e9], parts: [] };
        c.fell.push(...at);
        at.forEach((v, i) => {
          c.lo[i % 3] = Math.min(c.lo[i % 3], v);
          c.hi[i % 3] = Math.max(c.hi[i % 3], v);
        });
        cells.set(key, c);
      }
    }
    this.cells = [...cells.values()].map((c) => ({ ...c, fell: Float32Array.from(c.fell) }));
  }

  water(x, y, z) {
    const p = this.said.pool, i = Math.floor((x - p.x) / p.cell), j = Math.floor((z - p.z) / p.cell);
    return i >= 0 && j >= 0 && i < p.across && j < p.across && this.pool[j * p.across + i] && Math.abs(y - p.level) < 6 ? p.level : null;
  }
}

function read(bytes, { corners, tris }) {
  const raw = new Uint8Array(corners * Columns * 4), tri = new Uint32Array(tris * 3), from = corners * Columns * 4, n = tri.length;
  for (let c = 0; c < Columns; c++) for (let h = 0; h < 4; h++) for (let i = 0, o = (c * 4 + h) * corners; i < corners; i++) raw[(i * Columns + c) * 4 + h] = bytes[o + i];
  for (let t = 0, was = 0; t < n; t++) {
    const v = bytes[from + t] | (bytes[from + n + t] << 8) | (bytes[from + 2 * n + t] << 16);
    tri[t] = was += v & 1 ? -((v + 1) >>> 1) : v >>> 1;
  }
  return { at: new Float32Array(raw.buffer), tri };
}

const handed = (at) => `#define saturate(x) clamp(x, 0.0, 1.0)
#define _HOME_FALL
#define _WorldSpaceCameraPos eye
#define _MainLightColor vec4(sunLight * sunny_, 1.0)
#define SampleSH(n) skyLight(normalize(n))
#define TransformWorldToShadowCoord(p) vec4(p, 1.0)
#define AiredBy(c, f) hazed(c, ${at})
#define Aired(c, p) hazed(c, p)
#define CloudShadow(p) 1.0
#define GreatShadow(p) 1.0
#define clip(x) if ((x) < 0.0) discard
struct Light { vec3 direction, color; float shadowAttenuation; };
float sunny_ = 1.0;
vec3 shadedBy = vec3(0.0, 1.0, 0.0);
Light GetMainLight(vec4 p) { return Light(sunWay, sunLight, sunned(p.xyz, shadedBy)); }
`;
const uniforms = (text) => text.replace(/float _FallsClock, _FallFlow;/, '#define _FallsClock clock\nuniform float _FallFlow;').replace(/float _FallsClock;/, '#define _FallsClock clock').replace(/float _FallFlow;\nvec4 _SeaWind;/, 'uniform float _FallFlow;\nuniform vec4 _SeaWind;').replace(/vec4 _FallsFoot, _SunDirection;/, 'uniform vec4 _FallsFoot;\n#define _SunDirection vec4(sunWay, 0.0)').replace(/vec4 _SunDirection;/, '#define _SunDirection vec4(sunWay, 0.0)').replace(/vec4 _Night;/, '');
const corner = `uniform mat4 seen;
layout(location=0) in vec3 place;
layout(location=1) in vec2 across_;
layout(location=2) in vec4 told_;
layout(location=3) in vec4 tint;
layout(location=4) in vec3 facing;`;

const rock = (bed) => ({
  vert: `${corner}
out vec3 world_, normal_;
out vec4 wall_;
out vec2 more_;
void main() {
  world_ = place;
  normal_ = facing;
  wall_ = vec4(across_, told_.xy);
  more_ = told_.zw;
  gl_Position = seen * vec4(place, 1.0);
}`,
  frag: `${shared.air}${shared.lit}
${bed ? '#define _BED\n' : ''}${handed('i.world')}
in vec3 world_, normal_;
in vec4 wall_;
in vec2 more_;
out vec4 colour;
${uniforms(paint.rock)}
void main() {
  shadedBy = normalize(normal_);
  vec4 c = Frag(Varyings(gl_FragCoord, world_, normal_, wall_, more_.x, more_.y));
  colour = toned(c.rgb);
}`,
});

const stream = {
  vert: `${corner}
out vec3 world_;
out vec2 uv_;
out vec4 more_;
out float open_;
void main() {
  world_ = place;
  uv_ = across_;
  more_ = told_;
  open_ = tint.r;
  gl_Position = seen * vec4(place, 1.0);
}`,
  frag: `${shared.air}${shared.lit}
${handed('i.world')}
in vec3 world_;
in vec2 uv_;
in vec4 more_;
in float open_;
out vec4 colour;
${uniforms(paint.water)}
void main() {
  vec4 c = Frag(Varyings(gl_FragCoord, uv_, more_, world_, open_));
  colour = vec4(toned(c.rgb).rgb, c.a);
}`,
};

const sheet = {
  vert: `${corner}
uniform vec3 eye;
uniform float clock, _FallFlow, pixel_;
uniform vec4 _SeaWind;
out vec3 world_;
out vec2 uv_;
out vec4 more_, broke_;
${paint.falls.match(/const float HomeAside[^;]*;/)[0]}
#define saturate(x) clamp(x, 0.0, 1.0)
void main() {
  vec3 across = facing, middle = place - across * told_.y;
  float away = length(middle - eye), pixel = away * pixel_, half_ = length(across) * mix(0.55, 1.0, _FallFlow);
  float grown = max(half_, HomeThread * pixel), far = saturate((away - HomeFarFrom) / HomeFarOver), blows = min(_SeaWind.w * _SeaWind.w * 0.01, 2.2);
  float free = tint.g * tint.g, gust = 0.75 + 0.35 * sin(clock * 0.9 - told_.z * 1.3) + 0.2 * sin(clock * 2.3 - told_.z * 2.1);
  world_ = middle + across * (told_.y * grown / max(length(across), 1e-3)) + vec3(_SeaWind.x, 0.0, _SeaWind.y) * (blows * HomeAside * free * gust * (0.35 + 0.65 * told_.x));
  broke_ = vec4(1.0 - tint.r, tint.b * tint.a * mix(1.0, told_.w > 0.5 ? 0.0 : 1.0, far), half_ / grown, far);
  uv_ = across_;
  more_ = told_;
  gl_Position = seen * vec4(world_, 1.0);
}`,
  frag: `${shared.air}${shared.lit}
${handed('i.world')}
in vec3 world_;
in vec2 uv_;
in vec4 more_, broke_;
out vec4 colour;
${uniforms(paint.falls)}
void main() {
  vec4 c = Frag(Varyings(gl_FragCoord, uv_, more_, world_, broke_));
  colour = vec4(toned(c.rgb).rgb, c.a);
}`,
};

const spray = {
  vert: `${corner}
uniform vec3 across, upward;
uniform float clock, _FallFlow;
uniform vec4 _SeaWind;
out vec3 world_;
out vec2 uv_;
out vec4 tint_;
out float seed_;
void main() {
  float age = fract(clock / told_.z + told_.x), grown = told_.y * (0.45 + 0.9 * age);
  world_ = place + vec3(0.0, told_.w * sqrt(age), 0.0) + vec3(_SeaWind.x, 0.0, _SeaWind.y) * (min(_SeaWind.w, 14.0) * 0.09 * told_.z * age * age) + (across * across_.x + upward * across_.y) * grown;
  tint_ = tint;
  tint_.a *= sin(age * 3.14159265) * clamp(age * 6.0, 0.0, 1.0) * mix(0.35, 1.0, _FallFlow);
  uv_ = across_;
  seed_ = fract(told_.x + mod(floor(clock / told_.z + told_.x), 512.0) * 0.137);
  gl_Position = seen * vec4(world_, 1.0);
}`,
  frag: `${shared.air}${shared.lit}
${handed('i.world')}
in vec3 world_;
in vec2 uv_;
in vec4 tint_;
in float seed_;
out vec4 colour;
${uniforms(paint.mist)}
void main() {
  sunny_ = max(0.35, sunned(world_, vec3(0.0, 1.0, 0.0)));
  vec4 c = Frag(Varyings(gl_FragCoord, tint_, uv_, world_, seed_, skyLight(vec3(0.0, 1.0, 0.0)) * 1.1));
  colour = vec4(toned(c.rgb).rgb, c.a);
}`,
};

export class HomeFall {
  constructor(gl, town, small) {
    const { said, pieces } = town.fell;
    Object.assign(this, { gl, said, small, buffers: [], laid: {}, programs: {} });
    for (const [n, p] of Object.entries(pieces)) this.laid[n] = this.piece(p);
    const makes = { wall: () => rock(false), bed: () => rock(true), stream: () => stream, sheet: () => sheet, mist: () => spray };
    for (const [n, make] of Object.entries(makes)) if (this.laid[n] || (n === 'wall' && (this.laid.wallfar || this.laid.steps))) this.programs[n] = program(gl, make());
    this.own = { _FallFlow: Flow, _SeaWind: Wind, _FallsFoot: [said.foot[0], said.foot[2], 0, said.foot[1]] };
  }

  piece({ at, tri }) {
    const { gl } = this, vao = gl.createVertexArray(), held = gl.createBuffer(), names = gl.createBuffer(), lo = [1e9, 1e9, 1e9], hi = [-1e9, -1e9, -1e9];
    for (let i = 0; i < at.length; i += Columns) for (let k = 0; k < 3; k++) [lo[k], hi[k]] = [Math.min(lo[k], at[i + k]), Math.max(hi[k], at[i + k])];
    gl.bindVertexArray(vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, held);
    gl.bufferData(gl.ARRAY_BUFFER, at, gl.STATIC_DRAW);
    let from = 0;
    [3, 2, 4, 4, 3].forEach((size, i) => {
      gl.enableVertexAttribArray(i);
      gl.vertexAttribPointer(i, size, gl.FLOAT, false, Columns * 4, from * 4);
      from += size;
    });
    gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, names);
    gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, tri, gl.STATIC_DRAW);
    gl.bindVertexArray(null);
    this.buffers.push(held, names);
    return { vao, count: tri.length, lo: lo.map((v) => v - 3), hi: hi.map((v) => v + 3) };
  }

  gone() {
    for (const b of this.buffers) this.gl.deleteBuffer(b);
    for (const p of Object.values(this.laid)) this.gl.deleteVertexArray(p.vao);
    for (const s of Object.values(this.programs)) this.gl.deleteProgram(s.p ?? s);
  }

  shows(name, by, all, counted, more = {}) {
    const { gl } = this, p = this.laid[name];
    if (!p || !within(all.seen, p.lo, p.hi)) return;
    const s = this.programs[by].at ? this.programs[by] : readied(gl, this.programs[by]);
    if (!s) return;
    this.programs[by] = s;
    gl.useProgram(s.p);
    told(gl, s, { ...all, ...this.own, ...more, clock: all.clock % 4096 });
    gl.bindVertexArray(p.vao);
    gl.drawElements(gl.TRIANGLES, p.count, gl.UNSIGNED_INT, 0);
    gl.bindVertexArray(null);
    counted.triangles += p.count / 3;
    counted.draws++;
  }

  off(eye, at) {
    return Math.hypot(eye[0] - at[0], eye[2] - at[2]);
  }

  draw(all, eye, counted) {
    const { foot, stones, along } = this.said;
    this.gl.disable(this.gl.CULL_FACE);
    this.shows(this.laid.wall && this.off(eye, foot) < WallTo ? 'wall' : 'wallfar', 'wall', all, counted);
    if (this.off(eye, stones) < StepsTo) this.shows('steps', 'wall', all, counted);
    if (along.some((p) => this.off(eye, p) < BedTo)) this.shows('bed', 'bed', all, counted);
  }

  runs(all, cam, eye, counted) {
    const { gl } = this, off = this.off(eye, this.said.foot);
    gl.disable(gl.CULL_FACE);
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
    gl.depthMask(false);
    if (off < WaterTo) this.shows('stream', 'stream', all, counted);
    this.shows('sheet', 'sheet', all, counted, { pixel_: 2 / (cam.t * gl.drawingBufferHeight) });
    if (off < SprayTo) this.shows('mist', 'mist', all, counted, { across: cam.r, upward: cam.u });
    gl.depthMask(true);
    gl.disable(gl.BLEND);
  }
}
