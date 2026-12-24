// The leaves with a drawn edge, by the game's own sums (Look/Shaders/CutLeaf, Sway and World/Shaders/LeafLight, turned by hlsl.mjs into leafshaders.js): each plant that has them stands where flora.js picked it, its sprays cut from one of a few sheets (page/leaves-<n>.webp, or the place's own leaves.webp), moved in the wind and lit as the game does. A sheet comes after the first step; until then a plant stands with its stems alone, and its leaves come in with it.
import { readied, program, told } from './gl.js';
import { shared } from './shaders.js';
import * as paint from './leafshaders.js';

const Stride = 24, Own = 9, Alone = { 0: 6, 1: 5, 2: 5, 3: 0, [Own]: 6 }, Farther = 0.24;
const Rock = [0.31, 0.53, 1.1, 2.3], Bend = [0.012, 0.008, 0.15, 0], Flap = [0.0328, 0.012, 0, 0];

const wind = `uniform vec4 _SwayBend, _SwayFlap, _SwayPhase;
uniform vec4 _SeaWind;
#define saturate(x) clamp(x, 0.0, 1.0)
float GrassGust(vec2 xz) {
  float n = 0.3 * sin(dot(xz, vec2(0.071, 0.047)) - _SwayPhase.x) + 0.22 * sin(dot(xz, vec2(-0.03, 0.11)) - _SwayPhase.y) + 0.14 * sin(dot(xz, vec2(0.19, 0.08)) - _SwayPhase.x * 2.0);
  return max(0.35, 1.0 + 0.45 * clamp(n * 2.4, -1.0, 1.4));
}
${paint.sway.replace(/^vec4 _Sway[^;]*;/m, '')}`;

const placed = `${wind}
${paint.edges.split('\n')[0]}
uniform mat4 seen;
uniform float step_;
uniform vec4 crown;
layout(location=0) in vec3 corner;
layout(location=1) in vec3 facing;
layout(location=2) in float lightly;
layout(location=3) in vec4 foot;
layout(location=4) in vec4 turn;
layout(location=5) in float deep;
layout(location=6) in vec2 on;
layout(location=7) in vec3 tint_;
layout(location=8) in float grew;
layout(location=9) in vec4 sways;
${paint.tone}
vec3 at;
vec4 cut;
vec3 normal, tint;
vec3 turned_(vec3 v) {
  vec4 q = vec4(turn.xyz, sqrt(max(0.0, 1.0 - dot(turn.xyz, turn.xyz))));
  vec3 t = 2.0 * cross(q.xyz, v);
  return v + q.w * t + cross(q.xyz, t);
}
vec3 back_(vec3 v) {
  vec4 q = vec4(-turn.xyz, sqrt(max(0.0, 1.0 - dot(turn.xyz, turn.xyz))));
  vec3 t = 2.0 * cross(q.xyz, v);
  return v + q.w * t + cross(q.xyz, t);
}
void grown() {
  vec3 size = vec3(foot.w, turn.w, deep), own = (corner - 32768.0) * step_;
  float told_ = floor(lightly * 255.0 + 0.5), open = floor(told_ / 16.0) / CutSteps, loose = mod(told_, 16.0) / CutSteps;
  vec4 sway = vec4(sways.x * 16.0, sways.y, sways.z * 6.2831853, sways.w * 8.0);
  vec2 way = SwayWay();
  cut = vec4(on, open, loose);
  normal = normalize(turned_(facing / size));
  vec2 f = foot.xz;
  tint = tint_ * tint_ * 2.0 * mix(0.86, 1.14, fract(sin(dot(f, vec2(12.9898, 78.233))) * 43758.5453));
  float phase = SwayTreePhase(f);
  if (crown.w == 1.0) {
    vec3 lee = normalize(back_(vec3(way.x, 0.0, way.y)) * size);
    vec2 shiver = SwayShiver(vec2(sway.z * 3.0 + sway.y * 4.0, sway.z * 5.0));
    vec3 blown = SwayMoved(own, sway, vec4(crown.xyz, SwayWayMark + grew * 6.2831853), lee, vec3(0.0, 1.0, 0.0), GrassGust(f), phase);
    blown.y += (shiver.x + shiver.y) * sway.y * sway.w * 0.35;
    at = foot.xyz + turned_(blown * size);
    return;
  }
  at = foot.xyz + turned_(own * size);
  float high = clamp((at.y - foot.y) / 6.0, 0.0, 1.0);
  if (crown.w == 2.0) {
    tint = vec3(mix(0.88, 1.12, CutTone(at * 0.8)));
    sway = vec4(0.0, loose, dot(at, vec3(1.1, 0.7, 0.9)), CutHangs);
    phase = 0.0;
    high = 0.5;
  } else {
    tint *= mix(vec3(0.9, 1.0, 1.08), vec3(1.14, 1.0, 0.84), fract(sin(dot(f, vec2(39.3467, 11.135))) * 24634.6345));
    sway = vec4(sway.x * turn.w, loose, sway.z, CutHangs);
  }
  at += SwayBough(at, phase, way) * (CutBoughs * high);
  at = SwayMoved(at, sway, vec4(0.0), vec3(way.x, 0.0, way.y), vec3(0.0, 1.0, 0.0), GrassGust(at.xz), phase);
}`;

const sheeted = `uniform sampler2D leaves_;
uniform vec2 leavesSize;
uniform float _CutAloneFrom;
#define clip(x) if ((x) < 0.0) discard
vec4 leafAt(vec2 uv) {
  vec4 c = texture(leaves_, uv);
  vec2 x = dFdx(uv) * leavesSize, y = dFdy(uv) * leavesSize;
  c.a *= 1.0 + ${Farther} * clamp(0.5 * log2(max(max(dot(x, x), dot(y, y)), 1.0)), 0.0, 5.0);
  return c;
}
#define SAMPLE_TEXTURE2D(a, b, uv) leafAt(uv)`;

const drawn = (palm) => ({
  vert: `${placed}
out vec3 at_, normal_, own_;
out vec4 cut_;
void main() {
  grown();
  at_ = at;
  normal_ = normal;
  own_ = tint;
  cut_ = cut;
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${shared.air}${shared.lit}
${palm ? '#define CUT_PALM\n' : ''}${wind}
${sheeted}
uniform vec4 _LeafLight;
uniform float _AlphaToMaskAvailable, under;
in vec3 at_, normal_, own_;
in vec4 cut_;
out vec4 colour;
vec4 lampHere;
struct Light { vec3 direction, color; float shadowAttenuation; };
struct Varyings { vec4 positionCS; vec3 positionWS, normalWS; vec4 cut; vec3 tint; vec2 band; };
#define _WorldSpaceCameraPos eye
#define SampleSH(n) (skyLight(normalize(n)) * openSky(lampHere.a, n))
#define TransformWorldToShadowCoord(p) p
#define CloudShadow(p) 1.0
#define GreatShadow(p) 1.0
#define StandInClip(a, b)
#define FireLightOn(a, b, c, d) vec3(0.0)
#define CutLamps(p, n, c) (lampHere.rgb * lamps)
#define Aired(c, p) hazed(c, p)
Light GetMainLight(vec3 p) { return Light(sunWay, sunLight, sunned(p + sunWay * 0.12, normalize(normal_))); }
${paint.light.replace(/^vec4 _LeafLight;/m, '')}
${paint.edges}
${paint.seen}
void main() {
  if (at_.y < under) discard;
  lampHere = lampsAt(at_, normalize(normal_));
  vec4 c = Frag(Varyings(gl_FragCoord, at_, normal_, cut_, own_, vec2(0.0)));
  colour = vec4(toned(c.rgb).rgb, c.a);
}`,
});

const cast = {
  vert: `${placed}
out vec2 uv_;
out vec4 at_;
uniform float _CutAloneFrom;
${paint.edges.slice(paint.edges.indexOf('bool CutAlone'), paint.edges.indexOf('float CutEdge'))}
void main() {
  grown();
  uv_ = on;
  at_ = vec4(at, CutAlone(on) ? 0.0 : 1.0);
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `uniform sampler2D leaves_;
uniform vec3 sunWay;
in vec2 uv_;
in vec4 at_;
${paint.gap}
void main() {
  if (texture(leaves_, uv_).a < 0.42) discard;
  if (at_.w > 0.5 && CutGap(at_.xyz, sunWay) < 0.0) discard;
}`,
};

export class Leafage {
  constructor(town) {
    const f = town.facts.flora, s = town.section('flora-leaves'), n = f.leafCorners;
    this.corners = new Uint8Array(n * Stride);
    [0, 2, 4, 1, 3, 5].forEach((to, k) => this.taken(s, n, [0, 2, 4, 1, 3, 5][k], to));
    for (let c = 6; c < 22; c++) this.taken(s, n, c, c);
    const t = f.leafFaces * 3, from = n * 22;
    this.tris = new Uint16Array(t);
    for (let i = 0; i < t; i++) this.tris[i] = s[from + i] | (s[from + t + i] << 8);
    let corner = 0, face = 0;
    this.sheets = new Set();
    for (const k of f.kinds)
      for (const l of k.levels) {
        if (!l.leaf) continue;
        Object.assign(l.leaf, { corner, face });
        this.sheets.add(l.leaf.sheet);
        corner += l.leaf.corners;
        face += l.leaf.tris;
      }
  }

  taken(s, n, column, to) {
    for (let i = 0, o = column * n; i < n; i++) this.corners[i * Stride + to] = s[o + i];
  }
}

const crownOf = (k) => (k.crown ? [...k.crown, 1] : /^(Village sprays|Fall ferns)/.test(k.name) ? [0, 0, 0, 2] : [0, 0, 0, 0]);

const between = (from, to, v) => {
  const t = Math.min(1, Math.max(0, (v - from) / (to - from)));
  return t * t * (3 - 2 * t);
};
const deg = (d) => Math.sin((d * Math.PI) / 180);

export class Leaves {
  constructor(gl, kept, buffers, small) {
    Object.assign(this, { gl, kept, small, buffers: [gl.createBuffer(), gl.createBuffer()], sheets: {}, making: { whole: program(gl, drawn(false)), palm: program(gl, drawn(true)), shade: program(gl, cast) }, samples: gl.getParameter(gl.SAMPLES) > 1 ? 1 : 0, vaos: {} });
    gl.bindVertexArray(null);
    gl.bindBuffer(gl.ARRAY_BUFFER, this.buffers[0]);
    gl.bufferData(gl.ARRAY_BUFFER, kept.corners, gl.STATIC_DRAW);
    gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, this.buffers[1]);
    gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, kept.tris, gl.STATIC_DRAW);
    this.bytes = kept.corners.length + kept.tris.byteLength;
  }

  async readies() {
    for (const [name, p] of Object.entries(this.making)) {
      while (!this.away && !(this[name] = readied(this.gl, p))) await new Promise((r) => setTimeout(r, 30));
      if (this.away) return;
    }
  }

  async comes(folder) {
    const ready = this.readies();
    await Promise.all([...this.kept.sheets].map(async (n) => {
      const r = await fetch(n === Own ? `${folder}/leaves.webp` : `leaves-${n}.webp`);
      if (!r.ok) throw new Error(`the leaves did not come: ${r.status}`);
      const picture = await createImageBitmap(await r.blob(), { colorSpaceConversion: 'none', premultiplyAlpha: 'none', ...(this.small ? { resizeWidth: 1024, resizeHeight: 512, resizeQuality: 'high' } : {}) });
      await ready;
      if (!this.away) this.sheet(n, picture);
    }));
  }

  sheet(n, picture) {
    const { gl } = this, t = gl.createTexture(), more = gl.getExtension('EXT_texture_filter_anisotropic');
    gl.bindTexture(gl.TEXTURE_2D, t);
    gl.texImage2D(gl.TEXTURE_2D, 0, gl.SRGB8_ALPHA8, gl.RGBA, gl.UNSIGNED_BYTE, picture);
    gl.generateMipmap(gl.TEXTURE_2D);
    for (const [k, v] of [[gl.TEXTURE_WRAP_S, gl.CLAMP_TO_EDGE], [gl.TEXTURE_WRAP_T, gl.CLAMP_TO_EDGE], [gl.TEXTURE_MIN_FILTER, gl.LINEAR_MIPMAP_LINEAR], [gl.TEXTURE_MAG_FILTER, gl.LINEAR], [gl.TEXTURE_MAX_LEVEL, 5]]) gl.texParameteri(gl.TEXTURE_2D, k, v);
    if (more) gl.texParameteri(gl.TEXTURE_2D, more.TEXTURE_MAX_ANISOTROPY_EXT, this.small ? 2 : 4);
    this.sheets[n] = { picture: t, size: [picture.width, picture.height] };
    this.bytes += picture.width * picture.height * 5.4;
    this.fresh = true;
  }

  gone() {
    const { gl } = this;
    this.away = true;
    for (const b of this.buffers) gl.deleteBuffer(b);
    for (const s of Object.values(this.sheets)) gl.deleteTexture(s.picture);
    for (const v of Object.values(this.vaos)) gl.deleteVertexArray(v);
    for (const p of Object.values(this.making)) gl.deleteProgram(p);
  }

  said(clock, sun) {
    const dusk = between(deg(3), deg(-2), sun[1]), round = (hz) => ((clock * hz) % 1) * 2 * Math.PI;
    return { _SwayBend: Bend, _SwayFlap: Flap, _SwayPhase: Rock.map(round), _SeaWind: [0.92, -0.39, 0, 4], _LeafLight: [1, 0.7 * dusk, between(deg(10), deg(35), sun[1]), 0.7 * dusk], _AlphaToMaskAvailable: 0 };
  }

  call(which, set, name, all, counted, wanted = () => true) {
    const { gl } = this, shade = which === 'shade', soft = !shade && this.samples && all.under < -1e3, said = this.said(all.clock ?? 0, all.sunWay), begun = new Set();
    gl.disable(gl.CULL_FACE);
    if (soft) gl.enable(gl.SAMPLE_ALPHA_TO_COVERAGE);
    for (const d of set.drawn) {
      const { leaf } = d.level, sheet = leaf && this.sheets[leaf.sheet];
      if (!sheet || !wanted(d)) continue;
      const s = shade ? this.shade : d.k.crown ? this.palm : this.whole;
      gl.useProgram(s.p);
      if (!begun.has(s)) told(gl, s, { ...all, ...said, _AlphaToMaskAvailable: soft ? 1 : 0 });
      begun.add(s);
      gl.bindVertexArray((this.vaos[name] ??= gl.createVertexArray()));
      gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, this.buffers[1]);
      gl.bindBuffer(gl.ARRAY_BUFFER, this.buffers[0]);
      const o = leaf.corner * Stride;
      for (const [i, size, kind, unit, at] of [[0, 3, gl.UNSIGNED_SHORT, false, 0], [1, 3, gl.BYTE, true, 6], [2, 1, gl.UNSIGNED_BYTE, true, 9], [6, 2, gl.UNSIGNED_SHORT, true, 10], [7, 3, gl.UNSIGNED_BYTE, true, 14], [8, 1, gl.UNSIGNED_BYTE, true, 17], [9, 4, gl.UNSIGNED_BYTE, true, 18]]) {
        gl.enableVertexAttribArray(i);
        gl.vertexAttribPointer(i, size, kind, unit, Stride, o + at);
      }
      gl.bindBuffer(gl.ARRAY_BUFFER, set.buffer);
      for (const [i, size, at] of [[3, 4, 0], [4, 4, 16], [5, 1, 32]]) {
        gl.enableVertexAttribArray(i);
        gl.vertexAttribPointer(i, size, gl.FLOAT, false, 36, d.from * 36 + at);
        gl.vertexAttribDivisor(i, 1);
      }
      told(gl, s, { leaves_: sheet.picture, leavesSize: sheet.size, _CutAloneFrom: Alone[leaf.sheet], step_: d.k.step, crown: crownOf(d.k) });
      gl.drawElementsInstanced(gl.TRIANGLES, leaf.tris * 3, gl.UNSIGNED_SHORT, leaf.face * 6, d.count);
      counted.triangles += leaf.tris * d.count;
      counted.draws++;
    }
    gl.disable(gl.SAMPLE_ALPHA_TO_COVERAGE);
    gl.bindVertexArray(null);
  }
}
