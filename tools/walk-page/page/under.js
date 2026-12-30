// The world under the water, for any place of the page whose facts say `under` (where its water is and how clear: `level`, `clear`, `sea` its waves, `breath`, `airs`, what grows and swims there): the game's own sums for what water takes of each colour, its haze, the nets of light, the shafts and the surface from below (undershaders.js) laid into every program the place is drawn by, a line that cuts the view at the eye, drops that run after, and what floats before the eye. A place without it is drawn by its programs as they are, and none of this is compiled.
import { linked, program, told } from './gl.js';
import { shared } from './shaders.js';
import * as game from './undershaders.js';
import { UnderSurge$, UnderwaterClear$, Vector2$, Vector3$, Vector4$, WaterlinePlan$ } from './underrules.js';

const N = 256, Sizes = [37, 7.3, 1.45], Longest = 3.5, Loop = 120, EffectLoop = 600, Most = 48, Turn = Math.PI * 2, Mouth = 160, Unseen = -1e4;
const high = Sizes.map((s) => (Math.PI * N) / (2 * s)), low = Sizes.map((s, i) => (i ? high[i - 1] : Turn / Longest));

const begun = `
#define saturate(x) clamp(x, 0.0, 1.0)
#define rcp(x) (1.0 / (x))
#define atan2 atan
#define SAMPLE_TEXTURE2D_LOD(t, s, u, l) textureLod(t, u, l)
#define SAMPLE_TEXTURE2D(t, s, u) texture(t, u)
#define _WorldSpaceCameraPos eye
#define SampleSH skyLight
vec2 fmod(vec2 a, float b) { return a - b * trunc(a / b); }
struct Light { vec3 color, direction; };
uniform float _SeaUnder, _SeaLevel, _EffectTime;
uniform vec3 _Ahead;
uniform highp sampler2D _SeaSmall0;
Light GetMainLight() { return Light(sunLight, sunWay); }
float EffectTurns(float a) { return round(a * ${EffectLoop}.0 / 6.28318531) * 6.28318531 / ${EffectLoop}.0; }`;

const seen = `${begun}
${game.clear}
bool litBelow = false;
vec3 openSea(vec3 dir) {
  vec2 across = dir.xz / SunBent;
  vec3 down = vec3(across.x, -sqrt(max(1.0 - dot(across, across), 0.0)), across.y), sun = UnderSunLight(GetMainLight()) * SkyEnters;
  return UnderSent(down, OpenReach, UnderWay(ClearLost, ClearFalls, ClearSent), SampleSH(vec3(0.0, 1.0, 0.0)) * SkyEnters, sun, UnderSunWay(sunWay));
}
vec3 fromAbove(vec3 c, vec3 at, float deep) {
  vec3 dir = normalize(at - eye);
  vec2 across = dir.xz / SunBent;
  float down = sqrt(max(1.0 - dot(across, across), 0.0)), reach = deep / down, shoal = exp(-max(deep, 0.3) / ShoalFades);
  UnderWay way = UnderWay(mix(ClearLost, ShoalLost, shoal), mix(ClearFalls, ShoalFalls, shoal), mix(ClearSent, ShoalSent, shoal));
  return c * exp(-way.lost * reach) + UnderSent(vec3(across.x, -down, across.y), reach, way, SampleSH(vec3(0.0, 1.0, 0.0)) * SkyEnters, UnderSunLight(GetMainLight()) * SkyEnters, UnderSunWay(sunWay));
}
vec3 hazed(vec3 c, vec3 at) {
  float deep = _SeaLevel - at.y;
  if (deep > 0.0 && !litBelow) c *= UnderLit(UnderWayToward((at.xz - eye.xz) / ShoalReach), deep);
  if (UnderHere(at)) return deep < -0.7 ? UnderOpen(normalize(at - eye)) : UnderSeen(c, at);
  if (deep <= 0.0) return hazedInAir(c, at);
  float shore = length(at - eye), above = max(eye.y - _SeaLevel, 0.02) / max(eye.y - at.y, 0.02);
  return hazedInAir(fromAbove(c, at, deep), mix(eye, at, above));
}`;

const litBelow = `
vec3 surfaced(vec3 own, float smoothness, vec3 p, vec3 n, float sky, vec3 more, float sunShare) {
  float pixel = fwidth(p.x) + fwidth(p.z);
  if (p.y >= _SeaLevel) return surfacedInAir(own, smoothness, p, n, sky, more, sunShare);
  litBelow = true;
  return UnderLitThing(own, p, n, sunShare, pixel) * mix(0.6, 1.0, sky) + own * more;
}`;

const swapped = (text, from, to) => {
  if (!text.includes(from)) throw new Error(`under: a program has no ${from}`);
  return text.replace(from, to);
};

export function beneath({ vert, frag }) {
  if (!frag.includes('vec3 hazed(vec3 c, vec3 at) {')) return null;
  let t = swapped(frag, 'vec3 hazed(vec3 c, vec3 at) {', 'vec3 hazedInAir(vec3 c, vec3 at) {');
  t = swapped(t, 'vec4 toned(vec3 c) {', `${seen}\nvec4 toned(vec3 c) {`);
  if (t.includes('vec3 surfaced(vec3 own')) {
    const at = t.indexOf('vec3 surfaced(vec3 own'), end = t.indexOf('\n}', at) + 2;
    t = `${t.slice(0, at)}${t.slice(at, end).replace('vec3 surfaced(', 'vec3 surfacedInAir(')}${litBelow}${t.slice(end)}`;
  }
  if (t.includes('vec3 c = skyOf(normalize(way));')) t = t.replace('vec3 c = skyOf(normalize(way));', `vec3 dir = normalize(way), at = eye + dir * 900.0;
  vec3 c = UnderHere(at) ? UnderOpen(dir) : dir.y < 0.0 ? hazedInAir(openSea(dir), eye + dir * min(max(eye.y - _SeaLevel, 0.1) / max(-dir.y, 1e-4), 4000.0)) : skyOf(dir);`);
  return { vert, frag: t };
}

const banked = `
uniform vec4 wave[${Most}];
uniform vec2 lifts[${Most}];
uniform int many;
float roughOf(float deep) { return mix(0.15, 1.0, clamp((deep - 0.2) / 3.0, 0.0, 1.0)); }`;

const surface = (small) => ({
  vert: `${shared.heights}${banked}
uniform mat4 seen;
uniform vec3 eye;
uniform float _SeaLevel;
layout(location=0) in vec3 place;
out vec3 at;
out vec2 lean;
out float bed;
void main() {
  vec2 p = eye.xz + place.xy, end = grid.xy + (gridSize - 1.0) * grid.z;
  bool charted = all(greaterThan(p, grid.xy)) && all(lessThan(p, end));
  bed = _SeaLevel - (charted ? heightAt(p) : -40.0);
  float rough = roughOf(bed), up = 0.0;
  lean = vec2(0.0);
  for (int i = 0; i < many; i++) {
    float shown = clamp((6.2831853 / (wave[i].z * place.z) - 2.0) * 0.5, 0.0, 1.0);
    if (shown <= 0.0) continue;
    float f = wave[i].z * dot(wave[i].xy, p) - lifts[i].y;
    up += lifts[i].x * shown * sin(f);
    lean += wave[i].xy * (lifts[i].x * shown * wave[i].z * cos(f));
  }
  lean *= rough;
  at = vec3(p.x, _SeaLevel + up * rough, p.y);
  gl_Position = seen * vec4(at, 1.0);
  gl_Position.z = min(gl_Position.z, gl_Position.w * 0.99999);
}`,
  frag: `${shared.air.replace('vec3 hazed(vec3 c, vec3 at) {', 'vec3 hazedInAir(vec3 c, vec3 at) {')}${seen}
${small ? '#define FEW\n' : ''}uniform highp sampler2D _SeaSmall1, _SeaSmall2;
uniform vec4 _SeaSmallSize, _SeaSmallOctaves, _SeaWind, _Sand;
const float _Ripple = 1.6;
const vec4 _SeaSmallShiftA = vec4(0.0), _SeaSmallShiftB = vec4(0.0), _SeaFoamRect = vec4(0.0);
#define _SeaFoamTex _SeaSmall0
#define GlossyEnvironmentReflection(d, p, r, o, s) skyOf(d)
#define ddx dFdx
#define ddy dFdy
vec2 Wake(vec2 p, out float foam) { foam = 0.0; return vec2(0.0); }
vec2 SeaNear(vec2 p) { return p; }
float Bubbles(vec2 p, vec2 dx, vec2 dy, float a) { return 0.0; }
${game.surface}
in vec3 at;
in vec2 lean;
in float bed;
out vec4 colour;
void main() {
  vec3 up = normalize(vec3(-lean.x, 1.0, -lean.y)), to = at - eye;
  vec2 fx = dFdx(at.xz), fy = dFdy(at.xz);
  float far = length(to), pixel = max(length(fx), length(fy));
  vec3 below = UnderSurfaceSeen(at, up, at.xz, at.xz, max(bed, 0.2));
  bool wet = UnderHere(at), beneath = dot(to, up) > 0.0;
  if (_SeaUnder > 1.5 && wet != beneath) discard;
  if (wet) {
    colour = toned(below);
    return;
  }
  if (bed < 0.0) discard;
  vec3 ray = to / far;
  float near = clamp(1.0 - pixel / 0.5, 0.0, 1.0), strong = _Ripple * _Ripple * (0.003 + 0.00512 * _SeaWind.w);
  vec2 fine = (texture(_SeaSmall0, at.xz / _SeaSmallSize.x).xy + texture(_SeaSmall1, at.xz / _SeaSmallSize.y).xy) * sqrt(0.85 * strong) * near;
  vec3 n = normalize(vec3(up.x / up.y - fine.x, 1.0, up.z / up.y - fine.y)), flipped = reflect(ray, n);
  flipped.y = abs(flipped.y);
  float facing = clamp(dot(-ray, n), 0.02, 1.0), rough = 0.03 + (1.0 - near) * 0.14, fresnel = 0.02 + 0.98 * pow(1.0 - facing, 5.0) / (1.0 + 5.0 * rough);
  vec3 mirrored = airOf(normalize(vec3(flipped.x, flipped.y + rough * 1.6, flipped.z)));
  float tight = mix(1400.0, 120.0, clamp(rough * 5.0, 0.0, 1.0)), glint = pow(max(dot(flipped, sunWay), 0.0), tight) * (0.2 + tight / 700.0);
  float swash = 0.09 + 0.05 * sin(clock * 0.8 + 2.6 * noise(at.xz * 0.11)), lace = fbm(at.xz * 2.3 + vec2(clock * 0.06, 0.0)), white = smoothstep(swash * 1.7, swash * 0.3, bed) * smoothstep(0.36, 0.56, lace) + smoothstep(0.05, 0.13, length(lean)) * smoothstep(1.4, 0.5, bed) * smoothstep(0.5, 0.64, lace);
  white = clamp(white, 0.0, 1.0) * 0.8;
  vec3 light = skyLight(vec3(0.0, 1.0, 0.0)) + sunLight * (0.2 + 0.5 * max(sunWay.y, 0.0));
  vec3 c = mix(mirrored * fresnel, vec3(0.82, 0.87, 0.88) * light, white) + sunLight * glint;
  float alpha = clamp(max(fresnel, white) + min(glint, 1.0), 0.0, 1.0);
  colour = vec4(toned(hazedInAir(c / max(alpha, 0.02), at)).rgb, alpha);
}`,
});

const whole = `
void main() {
  gl_Position = vec4(vec2(float((gl_VertexID << 1) & 2), float(gl_VertexID & 2)) * 2.0 - 1.0, 0.0, 1.0);
}`;
const summed = (head, body) => ({
  vert: whole,
  frag: `
#define N 256u
#define TWO_PI 6.2831853
uniform highp sampler2D _In;
uniform vec4 _Sizes, _KLow, _KHigh, _Wind;
uniform float _SmallTime, _Omega0;
uniform int _Seed, _Stage, _Vertical, _First, _Cascade;
out vec4 out_;
uint reversebits(uint x) {
  x = ((x & 0x55555555u) << 1u) | ((x >> 1u) & 0x55555555u);
  x = ((x & 0x33333333u) << 2u) | ((x >> 2u) & 0x33333333u);
  x = ((x & 0x0f0f0f0fu) << 4u) | ((x >> 4u) & 0x0f0f0f0fu);
  x = ((x & 0x00ff00ffu) << 8u) | ((x >> 8u) & 0x00ff00ffu);
  return (x << 16u) | (x >> 16u);
}
${head}
void main() {
uvec3 id = uvec3(uvec2(gl_FragCoord.xy), uint(_Cascade));
${body}
}`,
});

export const shadersOf = (small) => ({ surface: surface(small), spectrum: summed(game.spectrum, game.spectrumOf), step: summed('', game.stepOf), assemble: summed('', game.assembleOf) });

export class SmallSea {
  constructor(gl, sea, small) {
    if (!gl.getExtension('EXT_color_buffer_float')) throw new Error('no float pictures to sum the small waves in');
    this.squares = small ? 2 : 3;
    Object.assign(this, { gl, sea, small, s: Object.fromEntries(['spectrum', 'step', 'assemble'].map((n) => [n, linked(gl, program(gl, shadersOf(small)[n]), true)])), bare: gl.createVertexArray(), turn: 0 });
    const made = (inside, type, mips) => {
      const t = gl.createTexture(), into = gl.createFramebuffer(), more = mips && gl.getExtension('EXT_texture_filter_anisotropic');
      gl.bindTexture(gl.TEXTURE_2D, t);
      gl.texStorage2D(gl.TEXTURE_2D, mips ? 9 : 1, inside, N, N);
      for (const [k, v] of [[gl.TEXTURE_WRAP_S, gl.REPEAT], [gl.TEXTURE_WRAP_T, gl.REPEAT], [gl.TEXTURE_MIN_FILTER, mips ? gl.LINEAR_MIPMAP_LINEAR : gl.NEAREST], [gl.TEXTURE_MAG_FILTER, mips ? gl.LINEAR : gl.NEAREST]]) gl.texParameteri(gl.TEXTURE_2D, k, v);
      if (more) gl.texParameteri(gl.TEXTURE_2D, more.TEXTURE_MAX_ANISOTROPY_EXT, small ? 2 : 8);
      gl.bindFramebuffer(gl.FRAMEBUFFER, into);
      gl.framebufferTexture2D(gl.FRAMEBUFFER, gl.COLOR_ATTACHMENT0, gl.TEXTURE_2D, t, 0);
      return { t, into };
    };
    this.work = [made(gl.RGBA32F), made(gl.RGBA32F)];
    this.kept = Array.from({ length: this.squares }, () => made(gl.RGBA16F, 0, true));
    gl.bindFramebuffer(gl.FRAMEBUFFER, null);
    const blows = Math.hypot(...sea.wind) || 1, at = [...sea.wind.map((v) => v / blows), low[0], 1 / (Turn * Math.log(high[2] / low[0]))];
    this.given = { _Sizes: [...Sizes, 0], _KLow: [...low, 0], _KHigh: [...high, 0], _Wind: at, _Omega0: Turn / Loop, _Seed: 1 };
    this.octaves = [0, 1, 2].map((i) => (i < this.squares ? Math.log2(high[i] / low[i]) : 0));
    this.octaves.push(Math.log2(high[this.squares - 1] / low[0]));
  }

  told() {
    return { _SeaSmall0: this.kept[0].t, _SeaSmall1: this.kept[1].t, _SeaSmall2: this.kept[this.squares - 1].t, _SeaSmallSize: [...Sizes, 1], _SeaSmallOctaves: this.octaves.map((v) => Math.max(v, 1e-3)), _SeaWind: [this.given._Wind[0], this.given._Wind[1], 0, this.sea.speed] };
  }

  step(now) {
    const { gl } = this, which = this.begun && this.small ? [this.turn++ % this.squares] : this.kept.map((_, i) => i);
    this.begun = true;
    gl.disable(gl.DEPTH_TEST);
    gl.viewport(0, 0, N, N);
    gl.bindVertexArray(this.bare);
    for (const c of which) {
      let into = 0;
      const pass = (s, given, to = this.work[into].into) => {
        gl.bindFramebuffer(gl.FRAMEBUFFER, to);
        gl.useProgram(s.p);
        told(gl, s, { ...this.given, _SmallTime: now % Loop, _Cascade: c, _In: this.work[1 - into].t, ...given });
        gl.drawArrays(gl.TRIANGLES, 0, 3);
        into = 1 - into;
      };
      pass(this.s.spectrum, {});
      for (const v of [0, 1]) for (let k = 0; k < 8; k++) pass(this.s.step, { _Vertical: v, _Stage: k, _First: k ? 0 : 1 });
      pass(this.s.assemble, {}, this.kept[c].into);
      gl.activeTexture(gl.TEXTURE0);
      gl.bindTexture(gl.TEXTURE_2D, this.kept[c].t);
      gl.generateMipmap(gl.TEXTURE_2D);
    }
    gl.bindFramebuffer(gl.FRAMEBUFFER, null);
    gl.bindVertexArray(null);
    gl.enable(gl.DEPTH_TEST);
  }

  gone() {
    for (const { t, into } of [...this.work, ...this.kept]) {
      this.gl.deleteTexture(t);
      this.gl.deleteFramebuffer(into);
    }
    for (const s of Object.values(this.s)) this.gl.deleteProgram(s.p);
  }
}

export const sheet = {
  vert: `out vec2 uv;
void main() {
  vec2 p = vec2(float((gl_VertexID << 1) & 2), float(gl_VertexID & 2));
  uv = p;
  gl_Position = vec4(p * 2.0 - 1.0, 0.0, 1.0);
}`,
  frag: `${shared.air.replace('vec3 hazed(vec3 c, vec3 at) {', 'vec3 hazedInAir(vec3 c, vec3 at) {')}${begun}
${game.clear}
${game.drops}
uniform highp sampler2D picture;
uniform vec4 look_;
uniform vec3 right_, up_;
uniform vec2 opens;
in vec2 uv;
out vec4 colour;
void main() {
  vec2 view = (uv * 2.0 - 1.0) * opens;
  vec3 toward = _Ahead + right_ * view.x + up_ * view.y;
  bool cut = _SeaUnder > 1.5;
  float over = cut ? UnderLineOver(toward) : -1.0, pixel = cut ? max(fwidth(over), 1e-5) : 1e-5, middle = UnderLineOver(_Ahead);
  vec2 at = uv;
  if (cut && over > 0.0) {
    vec2 rise = (vec2(UnderLineOver(_Ahead + right_ * 0.3), UnderLineOver(_Ahead + up_ * 0.3)) - middle) / 0.3, still_ = middle > 0.0 ? vec2(0.0) : -middle * rise / max(dot(rise, rise), 1e-6);
    at = (still_ + (view - still_) / (1.0 + look_.y)) / opens * 0.5 + 0.5;
  }
  vec3 c = texture(picture, at).rgb;
  vec3 day = UnderDayLight(GetMainLight());
  if (over <= 0.0 && look_.x > 0.0) {
    float since = look_.z, film = saturate(1.0 - since / 0.45), wavy = sin(uv.x * 21.0 + sin(uv.y * 9.0 + since * 14.0) * 1.7) * 0.5 + sin(uv.x * 47.0 - uv.y * 6.0) * 0.3;
    vec3 a = UnderDrop(uv, 0.16, look_.w, since, 3.0), b = UnderDrop(uv + 0.37, 0.075, look_.w, since * 0.7, 11.0), drop = a.z > b.z ? a : b;
    float hangs = smoothstep(0.3, -0.2, uv.y - (1.0 - since / 0.45) * 1.3 + 0.2 + wavy * 0.12) * film, rim = dot(drop.xy, drop.xy);
    vec2 bend = drop.z > hangs ? drop.xy * 0.55 : vec2(wavy * 0.05, 0.02);
    vec3 run = texture(picture, clamp((view * 0.7 - bend) / opens * 0.5 + 0.5, 0.002, 0.998)).rgb;
    run *= mix(1.0, 0.72, smoothstep(0.4, 1.0, rim) * step(hangs, drop.z));
    run += 0.35 * smoothstep(0.05, 0.0, length(drop.xy - vec2(-0.35, 0.4)) - 0.08) * step(0.5, drop.z) * min(day, vec3(1.0));
    c = mix(c, run, saturate(max(drop.z * saturate(look_.x * 1.6) * 0.92, hangs * (0.25 + 0.75 * saturate(0.5 + wavy)) * 0.45)));
  }
  if (cut) {
    float bright = smoothstep(-0.0009 - pixel, -0.0009, over) * smoothstep(pixel, 0.0, over), dark = smoothstep(-pixel, pixel, over) * smoothstep(0.006 + pixel, 0.0, over);
    c = mix(c, c * 0.6, dark * 0.8);
    c = mix(c, toned(day * vec3(0.62, 0.74, 0.8)).rgb, bright * 0.85);
  }
  float edge = length((uv - 0.5) * vec2(1.15, 1.0)) * 1.42;
  c *= 1.0 - _Dark * smoothstep(1.05 - _Dark * 1.1, 1.35 - _Dark * 0.75, edge + _Dark * 0.35);
  colour = vec4(c, 1.0);
}`.replace('in vec2 uv;', 'uniform float _Dark;\nin vec2 uv;'),
};

export const adrift = {
  vert: `uniform mat4 seen;
uniform vec3 eye, across, upward, drift;
uniform float clock, _SeaLevel, box_;
layout(location=0) in vec4 seed;
out vec2 corner;
out vec3 at;
out float strong;
void main() {
  corner = vec2(float(gl_VertexID & 1), float(gl_VertexID >> 1)) * 2.0 - 1.0;
  vec3 p = seed.xyz * box_ + drift + 0.25 * vec3(sin(clock * 0.31 + seed.w * 40.0), sin(clock * 0.23 + seed.w * 71.0), cos(clock * 0.27 + seed.w * 53.0));
  p = eye + mod(p - eye + 0.5 * box_, vec3(box_)) - 0.5 * box_;
  float far = length(p - eye), size = 0.0035 + 0.007 * seed.w * seed.w;
  strong = smoothstep(0.35, 0.9, far) * smoothstep(0.5 * box_, 0.28 * box_, far) * step(p.y, _SeaLevel - 0.05);
  at = p + (across * corner.x + upward * corner.y) * size;
  gl_Position = strong > 0.0 ? seen * vec4(at, 1.0) : vec4(2.0, 2.0, 2.0, 1.0);
}`,
  frag: `${shared.air}
in vec2 corner;
in vec3 at;
in float strong;
out vec4 colour;
void main() {
  float round = 1.0 - smoothstep(0.35, 1.0, length(corner));
  vec3 c = hazed(vec3(0.5, 0.56, 0.52) * (skyLight(vec3(0.0, 1.0, 0.0)) + sunLight * 0.7), at);
  colour = vec4(toned(c).rgb, round * strong * 0.42);
}`,
};

export const bubble = {
  vert: `uniform mat4 seen;
uniform vec3 across, upward, eye;
layout(location=0) in vec4 place;
layout(location=1) in vec4 kind;
out vec2 corner;
out vec3 at;
flat out vec4 own;
flat out float place_;
void main() {
  place_ = place.w;
  corner = vec2(float(gl_VertexID & 1), float(gl_VertexID >> 1)) * 2.0 - 1.0;
  float flat_ = kind.y > 0.5 ? 1.0 : 0.74 + 0.2 * sin(kind.z * 9.0);
  float close = kind.y > 0.5 ? 1.0 : smoothstep(0.22, 0.75, distance(place.xyz, eye));
  at = place.xyz + (across * corner.x + upward * corner.y * flat_) * place.w * close;
  own = kind;
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${shared.air}
in vec2 corner;
in vec3 at;
flat in vec4 own;
flat in float place_;
out vec4 colour;
void main() {
  float r = length(corner);
  if (r > 1.0) discard;
  if (own.y > 0.5) {
    float glow = exp(-r * r * 5.0) * own.x;
    colour = vec4(mix(vec3(0.012, 0.27, 0.95), vec3(0.13, 0.7, 1.0), glow) * glow * (place_ > 0.05 ? 0.3 : 2.2), 0.0);
    return;
  }
  vec3 day = skyLight(vec3(0.0, 1.0, 0.0)) + sunLight * 0.8;
  float rim = smoothstep(0.55, 0.96, r), spark = smoothstep(0.34, 0.1, length(corner - vec2(-0.3, 0.42)));
  vec3 c = hazed(vec3(0.62, 0.78, 0.84) * day * (0.35 + 0.65 * smoothstep(-0.6, 0.9, corner.y)) + day * spark, at);
  float a = (0.12 + 0.62 * rim * (0.45 + 0.55 * smoothstep(-0.9, 0.7, corner.y)) + 0.8 * spark) * own.x * smoothstep(1.0, 0.93, r);
  colour = vec4(toned(c).rgb * a, a);
}`,
};

export class Under {
  constructor(drawn, town) {
    const said = town.facts.under, { gl, small } = drawn;
    Object.assign(this, { gl, small, drawn, town, said, level: said.level ?? town.facts.water, clear: said.clear ?? 1, sea: said.sea, mode: 0, depth: -9, sinceUp: 99, dark: 0, given: {}, bubbles: [], more: [], scatter: 3141592653, breathIn: 1, drift: [0, 0, 0] });
    this.small_ = new SmallSea(gl, this.sea, small);
    this.waves = this.sea.waves.slice().sort((a, b) => b[3] - a[3]).slice(0, small ? 24 : Most);
    this.bank = new Float32Array(this.waves.flatMap(([x, z, k]) => [x, z, k, 0]));
    this.lifts = new Float32Array(this.waves.length * 2);
    this.ways = this.waves.map(([x, z, k, a]) => Vector4$.make(x, z, k, a));
    this.phases = this.waves.map(() => Vector4$.make(0, 0, 0, 0));
    this.surge = [0, 1, 2].map(() => Vector4$.make(0, 0, 0, 0));
    this.surface = linked(gl, program(gl, shadersOf(small).surface), true);
    this.line = linked(gl, program(gl, sheet), true);
    this.laid();
    this.floats();
    this.step(0, 0);
  }

  swaps() {
    const { gl } = this, latest = new Map([...(gl.made?.values() ?? [])].map((m) => [m.source.frag + m.source.vert, m]));
    this.twins = [];
    for (const made of latest.values()) this.twinned(made);
    for (const t of this.twins) this.wears(t);
    gl.diving = (made) => this.twinned(made) && this.wears(this.twins.at(-1));
  }

  twinned(made) {
    const twin = beneath(made.source);
    return twin && this.twins.push([made, { p: made.p, at: made.at }, program(this.gl, twin)]);
  }

  wears([made, , twin]) {
    const { p, at } = linked(this.gl, twin, true);
    Object.assign(made, { p, at });
  }

  laid() {
    const { gl, small } = this, at = [], tri = [], round = small ? 96 : 176, by = small ? 1.068 : 1.038, rings = [0];
    for (let r = 0.12; r < 40000; r *= r > 500 ? 1.5 : by) rings.push(r);
    rings.forEach((r, j) => {
      for (let i = 0; i < round; i++) {
        const a = ((i + (j & 1) * 0.5) / round) * Turn;
        at.push(Math.sin(a) * r, Math.cos(a) * r, Math.max(0.06, (r * Turn) / round, j ? r - rings[j - 1] : 0));
        if (!j) continue;
        const p = (j - 1) * round + i, q = (j - 1) * round + ((i + 1) % round), s = j * round + i, t = j * round + ((i + 1) % round);
        tri.push(...(j & 1 ? [p, s, q, q, s, t] : [p, s, t, p, t, q]));
      }
    });
    this.mesh = { vao: gl.createVertexArray(), count: tri.length, buffers: [gl.createBuffer(), gl.createBuffer()] };
    gl.bindVertexArray(this.mesh.vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, this.mesh.buffers[0]);
    gl.bufferData(gl.ARRAY_BUFFER, new Float32Array(at), gl.STATIC_DRAW);
    gl.enableVertexAttribArray(0);
    gl.vertexAttribPointer(0, 3, gl.FLOAT, false, 0, 0);
    gl.bindBuffer(gl.ELEMENT_ARRAY_BUFFER, this.mesh.buffers[1]);
    gl.bufferData(gl.ELEMENT_ARRAY_BUFFER, new Uint32Array(tri), gl.STATIC_DRAW);
    gl.bindVertexArray(null);
  }

  floats() {
    const { gl, small } = this, n = small ? 420 : 1100, data = Float32Array.from({ length: n * 4 }, () => this.next());
    this.specks = { s: linked(gl, program(gl, adrift)), vao: gl.createVertexArray(), n, buffers: [gl.createBuffer()] };
    gl.bindVertexArray(this.specks.vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, this.specks.buffers[0]);
    gl.bufferData(gl.ARRAY_BUFFER, data, gl.STATIC_DRAW);
    gl.enableVertexAttribArray(0);
    gl.vertexAttribPointer(0, 4, gl.FLOAT, false, 0, 0);
    gl.vertexAttribDivisor(0, 1);
    this.risen = { s: linked(gl, program(gl, bubble)), vao: gl.createVertexArray(), data: new Float32Array(Mouth * 8), buffers: [gl.createBuffer()] };
    gl.bindVertexArray(this.risen.vao);
    gl.bindBuffer(gl.ARRAY_BUFFER, this.risen.buffers[0]);
    gl.bufferData(gl.ARRAY_BUFFER, this.risen.data.byteLength, gl.DYNAMIC_DRAW);
    for (const i of [0, 1]) {
      gl.enableVertexAttribArray(i);
      gl.vertexAttribPointer(i, 4, gl.FLOAT, false, 32, i * 16);
      gl.vertexAttribDivisor(i, 1);
    }
    gl.bindVertexArray(null);
  }

  next() {
    let s = this.scatter;
    s ^= s << 13;
    s ^= s >>> 17;
    s ^= s << 5;
    this.scatter = s >>> 0;
    return (this.scatter >>> 8) / 16777216;
  }

  bedAt(x, z) {
    return this.level - this.town.landAt(x, z);
  }

  heightAt(x, z) {
    const deep = this.bedAt(x, z), rough = 0.15 + 0.85 * Math.max(0, Math.min(1, (deep - 0.2) / 3));
    let up = 0;
    this.waves.forEach(([dx, dz, k, a], i) => (up += a * Math.sin(k * (dx * x + dz * z) - this.lifts[i * 2 + 1])));
    return this.level + up * rough;
  }

  inAir([x, y, z]) {
    return (this.said.airs ?? []).find((a) => Math.hypot(x - a.at[0], z - a.at[1]) < a.wide && y > a.level && y < (a.top ?? this.level)) ?? null;
  }

  step(dt, now) {
    this.now = now;
    this.waves.forEach(([, , , a, , omega, phase], i) => {
      this.lifts[i * 2] = a;
      this.lifts[i * 2 + 1] = (((omega * now + phase) % Turn) + Turn) % Turn;
      this.phases[i].y = this.lifts[i * 2 + 1];
    });
    if (dt) this.sinceUp += dt;
    const s = this.sea.wind, blows = Math.hypot(...s) || 1;
    this.drift = [this.drift[0] + (s[0] / blows) * dt * 0.04, this.drift[1] + dt * 0.006, this.drift[2] + (s[1] / blows) * dt * 0.04];
  }

  looks(eye, { f, r, u, t }, aspect, sun, glow = 0) {
    const vec = (v) => Vector3$.make_Single_Single_Single(...v), level = this.heightAt(eye[0], eye[2]), airy = this.inAir(eye), was = this.depth;
    const far = Math.abs(level - eye[1]) > UnderwaterClear$.FarFrom || !!airy;
    let water, line;
    if (far) {
      water = { here: level, depth: airy ? -1 : level - eye[1], slope: { x: 0, y: 0 }, bend: { x: 0, y: 0, z: 0 } };
      line = { side: water.depth > 0 ? 1 : 0, overShare: water.depth > 0 ? 0 : 1 };
    } else {
      water = UnderwaterClear$.Round((off) => this.heightAt(eye[0] + off.x, eye[2] + off.y), eye[1]);
      line = UnderwaterClear$.Seen(water, vec(f), vec(r), vec(u), 1 / t, aspect);
    }
    this.mode = line.side;
    this.depth = water.depth;
    if (this.depth > 0) this.sinceUp = WaterlinePlan$.DropsFor;
    else if (was > 0) this.sinceUp = 0;
    if (was <= 0 && was > -0.6 && this.depth > 0 && this.now) this.bursts(eye);
    const under = Math.max(this.depth, 0), bed = UnderwaterClear$.Bed((off) => this.bedAt(eye[0] + off.x, eye[2] + off.y));
    UnderSurge$.Pick(this.ways, this.phases, this.waves.length, Vector2$.make(eye[0], eye[2]), Math.max(bed.x, 0.4), this.surge);
    const mode = far && !airy && this.depth <= 0 ? 0 : this.mode;
    this.look = [WaterlinePlan$.Drops(this.sinceUp), UnderwaterClear$.Larger(line.overShare), this.sinceUp, aspect];
    this.given = {
      _SeaUnder: mode, _SeaLevel: this.level, _EffectTime: this.now % EffectLoop, _Ahead: f, ...this.small_.told(),
      _UnderClear: [this.clear, under, UnderwaterClear$.SunThrough(1, sun[1]), 0], _UnderBed: [bed.x, bed.y, bed.z, 0], _UnderLine: [water.here, water.slope.x, water.slope.y, UnderwaterClear$.Lens], _UnderLineBend: [water.bend.x, water.bend.y, water.bend.z, UnderwaterClear$.BendWider],
      _UnderSurge: this.surge.flatMap((v) => [v.x, v.y, v.z, v.w]), _Sand: [...this.said.sand, 1],
    };
    this.glow = glow;
    this.eye = eye;
    this.small_.step(this.now);
    return this.given;
  }

  puts(at, way, size, lasts, glows = 0) {
    if (this.bubbles.length >= Mouth) this.bubbles.shift();
    this.bubbles.push({ at: [...at], way: [...way], size, lasts, whole: lasts, glows, salt: this.next() });
  }

  bursts(eye) {
    const r = () => this.next() - 0.5;
    for (let i = 0; i < 46; i++) this.puts([eye[0] + r() * 1.3, eye[1] + (this.next() * 0.9 - 0.2) * 1.3, eye[2] + r() * 1.3], [r() * 0.8, -0.5 * this.next(), r() * 0.8], 0.006 + 0.014 * this.next(), 0.8 + 1.1 * this.next());
  }

  breathes(dt, eye, way, holds) {
    this.breathIn -= dt;
    if (this.depth < 0.12 || this.breathIn > 0 || holds) return;
    this.breathIn = 2.2 + 1.6 * this.next();
    const flat = Math.hypot(way[0], way[2]) || 1, r = () => this.next() - 0.5, from = [eye[0] + (way[0] / flat) * 0.34, eye[1] - 0.2, eye[2] + (way[2] / flat) * 0.34];
    for (let i = 0; i < 3 + this.next() * 6; i++) this.puts(from.map((v) => v + r() * 0.12), [way[0] * 0.3 + r() * 0.2, 0.25, way[2] * 0.3 + r() * 0.2], 0.005 + 0.013 * this.next(), Math.min(9, Math.max(0.4, this.depth / 0.3)));
  }

  stirs(dt, eye, moved) {
    if (!(this.glow > 0.05) || this.depth < -0.5) return;
    this.stirred = (this.stirred ?? 0) + Math.min(moved, 0.2) * 150;
    const { f, r } = this.basis;
    while (this.stirred > 1) {
      this.stirred--;
      const side = (this.next() - 0.5) * 1.5, on = 0.25 + 0.7 * this.next();
      this.puts([eye[0] + r[0] * side + f[0] * on, eye[1] - 0.15 - 0.5 * this.next(), eye[2] + r[2] * side + f[2] * on], [0, 0, 0], this.next() < 0.12 ? 0.09 + 0.1 * this.next() : 0.01 + 0.022 * this.next(), 0.5 + 0.8 * this.next(), 1);
    }
  }

  moves(dt) {
    for (const b of this.bubbles) {
      b.lasts -= dt;
      if (!b.glows) b.way[1] += (0.24 + b.size * 7 - b.way[1]) * Math.min(1, dt * 5);
      for (const c of [0, 2]) b.way[c] *= Math.exp(-dt * 1.4);
      const sways = b.glows ? 0 : 0.09 * Math.sin(this.now * 6 + b.salt * 40);
      b.at[0] += (b.way[0] + sways) * dt;
      b.at[1] += b.way[1] * dt;
      b.at[2] += (b.way[2] + 0.09 * Math.cos(this.now * 5 + b.salt * 70) * (b.glows ? 0 : 1)) * dt;
      if (!b.glows && b.at[1] > this.level - 0.03) b.lasts = 0;
    }
    this.bubbles = this.bubbles.filter((b) => b.lasts > 0);
  }

  draw(all, counted) {
    const { gl, mesh } = this, given = { ...all, wave: this.bank, lifts: this.lifts, many: this.waves.length };
    if (this.mode > 0) this.drifts(all, counted);
    gl.disable(gl.CULL_FACE);
    gl.enable(gl.BLEND);
    gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
    gl.useProgram(this.surface.p);
    told(gl, this.surface, given);
    gl.bindVertexArray(mesh.vao);
    gl.drawElements(gl.TRIANGLES, mesh.count, gl.UNSIGNED_INT, 0);
    gl.disable(gl.BLEND);
    gl.bindVertexArray(null);
    counted.draws++;
    counted.triangles += mesh.count / 3;
  }

  drifts(all, counted) {
    const { gl, basis } = this, given = { ...all, across: basis.r, upward: basis.u, drift: this.drift, box_: 9 };
    gl.enable(gl.BLEND);
    gl.depthMask(false);
    gl.blendFunc(gl.SRC_ALPHA, gl.ONE_MINUS_SRC_ALPHA);
    gl.useProgram(this.specks.s.p);
    told(gl, this.specks.s, given);
    gl.bindVertexArray(this.specks.vao);
    gl.drawArraysInstanced(gl.TRIANGLE_STRIP, 0, 4, this.specks.n);
    counted.draws++;
    if (this.bubbles.length) {
      const { data, s, vao, buffers } = this.risen;
      this.bubbles.forEach((b, i) => data.set([...b.at, b.size, b.glows ? (b.lasts / b.whole) ** 2 * this.glow : Math.min(1, b.lasts * 4), b.glows, b.salt + this.now, 0], i * 8));
      gl.bindBuffer(gl.ARRAY_BUFFER, buffers[0]);
      gl.bufferSubData(gl.ARRAY_BUFFER, 0, data.subarray(0, this.bubbles.length * 8));
      gl.blendFunc(gl.ONE, gl.ONE_MINUS_SRC_ALPHA);
      gl.useProgram(s.p);
      told(gl, s, given);
      gl.bindVertexArray(vao);
      gl.drawArraysInstanced(gl.TRIANGLE_STRIP, 0, 4, this.bubbles.length);
      counted.draws++;
    }
    gl.depthMask(true);
    gl.disable(gl.BLEND);
  }

  ends(all, counted, [width, height]) {
    if (this.mode !== 2 && this.look[0] <= 0 && this.dark <= 0) return;
    const { gl, basis } = this;
    if (!this.picture || this.picture.width !== width || this.picture.height !== height) {
      if (this.picture) gl.deleteTexture(this.picture.t);
      const t = gl.createTexture();
      gl.activeTexture(gl.TEXTURE0);
      gl.bindTexture(gl.TEXTURE_2D, t);
      gl.texStorage2D(gl.TEXTURE_2D, 1, gl.RGB8, width, height);
      for (const [k, v] of [[gl.TEXTURE_WRAP_S, gl.CLAMP_TO_EDGE], [gl.TEXTURE_WRAP_T, gl.CLAMP_TO_EDGE], [gl.TEXTURE_MIN_FILTER, gl.LINEAR], [gl.TEXTURE_MAG_FILTER, gl.LINEAR]]) gl.texParameteri(gl.TEXTURE_2D, k, v);
      this.picture = { t, width, height };
    }
    gl.activeTexture(gl.TEXTURE0);
    gl.bindTexture(gl.TEXTURE_2D, this.picture.t);
    gl.copyTexSubImage2D(gl.TEXTURE_2D, 0, 0, 0, 0, 0, width, height);
    gl.disable(gl.DEPTH_TEST);
    gl.useProgram(this.line.p);
    told(gl, this.line, { ...all, picture: this.picture.t, look_: this.look, right_: basis.r, up_: basis.u, opens: [width / height / basis.t, 1 / basis.t], _Dark: this.dark });
    gl.bindVertexArray(this.small_.bare);
    gl.drawArrays(gl.TRIANGLES, 0, 3);
    gl.bindVertexArray(null);
    gl.enable(gl.DEPTH_TEST);
    counted.draws++;
  }

  gone() {
    const { gl } = this;
    gl.diving = null;
    for (const [made, was, twin] of this.twins ?? []) {
      Object.assign(made, was);
      gl.deleteProgram(twin);
    }
    this.small_.gone();
    for (const m of [this.mesh, this.specks, this.risen]) {
      gl.deleteVertexArray(m.vao);
      for (const b of m.buffers) gl.deleteBuffer(b);
    }
    for (const s of [this.surface, this.line, this.specks.s, this.risen.s]) gl.deleteProgram(s.p);
    if (this.picture) gl.deleteTexture(this.picture.t);
    for (const m of this.more) m.gone?.();
  }
}
