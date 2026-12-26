// What the graphics card is told here (#1761): the ice wall outside by the game's own sums (IceFace.hlsl), the cave's ice inside: scooped smooth, clear and blue where daylight comes through it, white where it is full of air, bands of dirt; the game's drifting ice (IceDrift.shader); the boats; and the water by the game's own sums, milky where the meltwater runs, with the ice mirrored in it and rings where it drips.
import { shared } from './walk/shaders.js';
import { adrift, ice as iceSums, sea as seaSums } from './walk/seashaders.js';

const HandedOver = `#define saturate(x) clamp(x, 0.0, 1.0)
#define _WorldSpaceCameraPos eye
#define SampleSH(n) skyLight(normalize(n))
#define TransformWorldToShadowCoord(p) vec4(p, 1.0)
#define AiredToward(c, p) hazed(c, p)
#define CloudShadow(p) 1.0
#define DulledFar(c, p, x) (c)
#define ClipBehindTheSea(p)
#define EffectTile(c, n) (c)
#define fmod(a, b) ((a) - (b) * trunc((a) / (b)))
#define MainLightRealtimeShadow(p) sunned(p.xyz, shadedBy)
vec3 shadedBy = vec3(0.0, 1.0, 0.0);
struct Light { vec3 direction, color; float shadowAttenuation; };
Light GetMainLight() { return Light(sunWay, sunLight, 1.0); }
vec2 mul(mat2 m, vec2 v) { return v * m; }
vec2 mul(vec2 v, mat2 m) { return m * v; }
`;
const head = `${shared.air}${shared.lit}
uniform float last, eyes, dry;
vec4 told_(vec3 c) { return last > 0.5 ? toned(c * eyes) : vec4(c, 1.0); }
${HandedOver}
uniform sampler2D onWater;
uniform vec4 onAt;
vec4 daylit(vec2 q) {
  vec2 g = (q - onAt.xy) / onAt.z;
  if (g.x < 0.6 || g.y < 0.6 || g.x > 33.4 || g.y > 66.4) return vec4(0.0);
  vec4 c = texture(onWater, vec2(g.x / 34.0, (g.y + onAt.w * 67.0) / 201.0));
  return vec4(c.rgb * c.rgb * 2.0, c.a);
}`;

const round = `uniform vec4 rings;
vec2 ringed_(vec2 middle, out float r) {
  int across = int(rings.x), i = gl_VertexID % (across + 1), j = gl_VertexID / (across + 1);
  r = j == 0 ? 0.0 : rings.y * exp(float(j) * rings.z);
  float a = float(i % across) / rings.x * 6.2831853;
  return middle + r * vec2(cos(a), sin(a));
}`;

const swells = `float heaveAt(vec2 p, float calm, out vec2 slope) {
  float h = 0.0;
  slope = vec2(0.0);
  vec4 A[4] = vec4[4](vec4(0.92, 0.39, 17.0, 0.085), vec4(0.99, -0.12, 9.5, 0.05), vec4(0.6, 0.8, 6.1, 0.03), vec4(0.3, 0.95, 27.0, 0.07));
  for (int k = 0; k < 4; k++) {
    float w = 6.2831853 / A[k].z, f = dot(p, A[k].xy) * w - clock * sqrt(9.81 * w) + float(k) * 1.7;
    h += sin(f) * A[k].w * calm;
    slope += A[k].xy * (cos(f) * w * A[k].w * calm);
  }
  return h;
}`;

const wallVert = `uniform mat4 seen;
layout(location=0) in vec3 place;
layout(location=1) in vec3 facing;
layout(location=2) in vec3 rowed;
layout(location=3) in vec3 sheltered_;
layout(location=4) in vec4 fromIn;
layout(location=5) in vec3 falls_;
layout(location=6) in vec3 through_;
out vec3 at, normal, look, shelter, falls, through;
out vec4 comes;
void main() {
  at = place;
  normal = facing;
  look = rowed;
  shelter = sheltered_;
  comes = fromIn;
  falls = falls_ * falls_ * 2.0;
  through = through_ * through_ * 2.0;
  gl_Position = seen * vec4(at, 1.0);
}`;

export const wall = {
  vert: wallVert,
  frag: `${head}
${iceSums}
in vec3 at, normal, look, shelter, falls, through;
in vec4 comes;
out vec4 colour;
vec3 deepHash(vec3 p) {
  p = fract(p * vec3(0.1031, 0.1030, 0.0973));
  p += dot(p, p.yxz + 33.33);
  return fract((p.xxy + p.yxx) * p.zyx);
}
float deepNoise(vec3 p) {
  vec3 i = floor(p), f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  float a = mix(mix(deepHash(i).x, deepHash(i + vec3(1, 0, 0)).x, f.x), mix(deepHash(i + vec3(0, 1, 0)).x, deepHash(i + vec3(1, 1, 0)).x, f.x), f.y);
  float b = mix(mix(deepHash(i + vec3(0, 0, 1)).x, deepHash(i + vec3(1, 0, 1)).x, f.x), mix(deepHash(i + vec3(0, 1, 1)).x, deepHash(i + vec3(1, 1, 1)).x, f.x), f.y);
  return mix(a, b, f.z);
}
vec4 scooped(vec3 p) {
  vec3 i = floor(p - 0.5), f = p - i, best = vec3(9.0);
  float one = 9.0, two = 9.0;
  for (int k = 0; k < 8; k++) {
    vec3 c = vec3(float(k & 1), float((k >> 1) & 1), float(k >> 2)), o = f - c - 0.12 - 0.76 * deepHash(i + c);
    float d = dot(o, o);
    if (d < one) { two = one; one = d; best = o; }
    else two = min(two, d);
  }
  return vec4(best, sqrt(two) - sqrt(one));
}
vec3 faced() {
  vec3 p = at, n = normalize(normal);
  float x = at.x + 500.0, deep = saturate(look.y / 28.0);
  IceSurface s = IceShaped(x, at.y, n, look.x);
  float sheltered = IceSheltered(shelter), shade_ = mix(1.0, sunned(p, n), smoothstep(420.0, 260.0, length(p.xz)));
  vec3 c = IceLit(p, s.n, FaceColour(x, at.y, deep, look.z, n, s, look.x), deep, s.hollow, s.sun * sheltered * shade_, s.sky * IceTucked(shelter), saturate(s.groove + 0.4 * saturate(1.0 - at.y / 25.0) + 0.2)) + IceGlint(p, s.n, s.gloss * (1.0 - deep) * sheltered) * shade_;
  if (s.sparkle > 0.0) c += IceSparkle(at, s.n, s.grit, s.sparkle * (1.0 - deep) * (1.0 - s.slab), s.sun * sheltered) * shade_;
  return c;
}
vec3 caved() {
  vec3 p = at, n = normalize(normal), v = normalize(eye - p), comes_ = normalize(comes.xyz + n * 0.02);
  float pixel = max(length(dFdx(p)), length(dFdy(p))), big_ = saturate(1.5 - pixel * 1.6), small_ = saturate(1.4 - pixel * 6.0);
  vec3 q = p * vec3(1.0, 1.15, 0.8) + 0.4 * vec3(deepNoise(p * 0.7), deepNoise(p * 0.7 + 9.0), deepNoise(p * 0.7 + 17.0)) + 0.13 * vec3(deepNoise(p * 2.6), deepNoise(p * 2.6 + 9.0), deepNoise(p * 2.6 + 17.0));
  float wide_ = mix(0.5, 0.85, smoothstep(0.3, 0.7, deepNoise(p * 0.13 + 41.0)));
  vec4 a = scooped(q / 0.68), b = scooped(q / 0.21 + 5.0);
  float little = small_ * smoothstep(0.35, 0.65, deepNoise(p * 0.33 + 3.0));
  vec3 lean = a.xyz * (wide_ * 1.15 * big_) + b.xyz * (0.5 * little);
  lean -= n * dot(lean, n);
  vec3 m = normalize(n - lean);
  float rim = (1.0 - smoothstep(0.0, 0.16, a.w)) * big_, layer = p.y + 0.10 * p.x + 0.16 * p.z + 1.1 * deepNoise(p * vec3(0.16, 0.1, 0.16)) + 0.12 * deepNoise(p * 1.1) + 0.03 * deepNoise(p * 5.0);
  float airy = deepNoise(vec3(p.x * 0.14, layer * 0.55, p.z * 0.14)) * 0.6 + deepNoise(p * vec3(0.17, 0.24, 0.17) + 21.0) * 0.6 + 0.16 * deepNoise(vec3(p.x * 0.9, layer * 4.5, p.z * 0.9)), air_ = smoothstep(0.60, 0.74, airy + 0.05 * deepNoise(p * 3.1) - 0.025);
  float dirt = 0.0, at_ = layer * 0.36;
  float band = floor(at_), in_ = fract(at_), pick = hash(vec2(band, 7.0));
  if (pick > 0.45) {
    float off_ = abs(in_ - 0.3 - 0.4 * hash(vec2(band, 3.0))), thin_ = fract(in_ * (7.0 + 12.0 * fract(pick * 17.0)) + pick * 7.0 + 0.4 * deepNoise(p * 0.9));
    dirt = smoothstep(0.12 + 0.10 * pick, 0.02, off_ + 0.05 * deepNoise(p * 2.3)) * (0.62 + 0.5 * smoothstep(0.4, 0.05, abs(thin_ - 0.5) + 0.2 * deepNoise(p * 6.0))) * smoothstep(0.32, 0.55, deepNoise(p * vec3(0.22, 0.6, 0.22) + 5.0));
    dirt = min(dirt, 1.0);
  }
  float grit = smoothstep(0.62, 0.8, deepNoise(p * 17.0)) * small_;
  vec3 into = refract(-v, m, 0.76), depths = vec3(0.0);
  float flaws = 0.0;
  for (int k = 1; k < 4; k++) {
    vec3 r = p + into * (0.16 * float(k * k));
    float crack = 1.0 - smoothstep(0.0, 0.035 + pixel, abs(deepNoise(r * vec3(0.8, 1.3, 0.8) + float(k) * 4.0) - 0.5));
    float bubbles = smoothstep(0.72, 0.86, deepNoise(r * 6.5 + float(k) * 11.0)) * small_;
    flaws += (0.5 * crack * smoothstep(0.4, 0.7, deepNoise(r * 0.5 + 2.0)) + 0.35 * bubbles) * exp(-0.35 * float(k));
  }
  flaws *= saturate(1.3 - pixel * 7.0);
  float outer = 1.0 - smoothstep(0.945, 0.99, comes.w), white_ = mix(saturate(air_ + 0.45 * flaws * (1.0 - air_)), 1.0, 0.72 * outer * smoothstep(-3.0, -8.0, p.z) * smoothstep(0.25, 0.6, deepNoise(p * vec3(0.3, 0.16, 0.3) + 13.0) + 0.05 * p.y));
  white_ *= 1.0 - 0.75 * outer * smoothstep(-8.5, -4.0, p.z) * smoothstep(8.5, 6.0, length(vec2(p.x, max(p.y - 1.5, 0.0) * 1.15)));
  vec3 own = mix(vec3(0.16, 0.34, 0.46), vec3(0.70, 0.79, 0.83), white_);
  own = mix(own, vec3(0.17, 0.145, 0.115) * (0.7 + 0.6 * deepNoise(p * 9.0)), dirt * (0.55 + 0.4 * grit));
  float ripples = 0.0;
  if (at.y > 0.0 && at.y < 6.0) {
    vec2 w = p.xz * 0.9 + n.xz * p.y * 0.5;
    float r1 = 1.0 - abs(2.0 * noise(w + vec2(clock * 0.22, 0.0)) - 1.0), r2 = 1.0 - abs(2.0 * noise(w * 1.7 - vec2(0.0, clock * 0.26)) - 1.0);
    ripples = (pow(r1 * r2, 3.0) * 1.6 - 0.25) * exp(-p.y * 0.35) * saturate(1.3 - pixel * 5.0);
  }
  float turned_ = (0.42 + 0.58 * max(dot(m, comes_), 0.0)) / (0.42 + 0.58 * max(dot(n, comes_), 0.0)), seen_ = 0.86 + 0.14 * smoothstep(0.0, 0.3, a.w);
  vec3 lit_ = falls * turned_ * seen_ * (1.0 + 0.55 * ripples), shines = mix(through, vec3(0.40, 0.92, 1.22) * dot(through, vec3(0.2, 0.5, 0.3)) * 1.35, 0.62 * white_) * (1.0 - 0.8 * dirt) * (1.0 + 0.07 * rim + 0.75 * dot(lean, vec3(0.25, 0.8, 0.1)));
  shines *= 1.55 * (1.0 - (0.6 + 0.25 * smoothstep(-7.0, -1.0, p.z)) * outer);
  float sun_ = sunned(p + n * 0.05, n);
  vec3 c = own * (lit_ + sunLight * max(dot(m, sunWay), 0.0) * sun_) + shines + vec3(0.02, 0.10, 0.15) * sunLight * sun_ * (1.0 - white_);
  vec3 r = reflect(-v, m);
  float fresnel = 0.02 + 0.98 * pow(1.0 - max(dot(m, v), 0.0), 5.0), to = max(dot(r, comes_), 0.0);
  c = mix(c, (min(falls, vec3(0.35)) + through) * (0.45 + 4.0 * pow(to, 9.0)), min(fresnel + 0.03, 0.6) * (1.0 - 0.5 * dirt));
  c += min(falls, vec3(0.16)) * pow(to, 70.0) * 1.5 * (1.0 - dirt) * smoothstep(0.93, 1.0, comes.w) * saturate(1.2 - pixel * 24.0);
  float wet = 1.0 - smoothstep(0.05, 0.4, at.y + 0.12 * noise(p.xz * 2.0 + clock * 0.3));
  c *= mix(1.0, 0.72, wet);
  return c;
}
void main() {
  if (at.y < dry) discard;
  float in_ = saturate(comes.w);
  vec3 c = vec3(0.0);
  if (in_ < 1.0) c += (1.0 - in_) * faced();
  if (in_ > 0.0) c += in_ * caved();
  colour = told_(hazed(c, at));
}`,
};

export const drift = {
  vert: `uniform mat4 seen;
uniform float clock;
layout(location=0) in vec3 place;
layout(location=1) in vec3 facing;
layout(location=2) in vec3 piece_;
out vec3 at, normal;
out vec3 lump;
void main() {
  at = place;
  at.y += (0.05 + 0.03 * sin(piece_.y * 9.0)) * sin(clock * (0.7 + 0.4 * fract(piece_.y * 7.0)) + piece_.y * 40.0) * smoothstep(12.0, 1.0, piece_.x);
  normal = facing;
  lump = piece_;
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${head}
${iceSums}
struct Varyings { vec3 trueWS, normalWS; vec4 piece; };
${adrift}
in vec3 at, normal, lump;
out vec4 colour;
void main() {
  if (at.y < dry) discard;
  shadedBy = normalize(normal);
  vec4 c = Frag(Varyings(at, normal, vec4(lump.xy, 0.0, lump.z)));
  colour = told_(c.rgb);
}`,
};

export const drop = {
  vert: `uniform mat4 seen;
uniform vec3 eye;
uniform float clock;
uniform vec4 drips[16];
out float up_;
out vec2 on_;
void main() {
  vec4 d = drips[gl_InstanceID];
  float every = d.w, left = every - mod(clock + every * fract(float(gl_InstanceID) * 0.37), every), falls = sqrt(2.0 * d.z / 9.8), t = falls - left;
  vec2 c = vec2(float(gl_VertexID & 1) * 2.0 - 1.0, float(gl_VertexID >> 1));
  vec2 side = normalize(vec2(eye.z - d.y, d.x - eye.x));
  float long_ = 0.02 + 0.012 * 9.8 * max(t, 0.0);
  on_ = d.xy;
  up_ = c.y;
  vec3 at = vec3(d.x, d.z - 4.9 * t * t + c.y * long_, d.y) + vec3(side.x, 0.0, side.y) * (c.x * 0.0036 * (1.0 - c.y));
  gl_Position = t < 0.0 ? vec4(2.0, 2.0, 2.0, 1.0) : seen * vec4(at, 1.0);
}`,
  frag: `${head}
in float up_;
in vec2 on_;
out vec4 colour;
void main() { colour = told_(daylit(on_).rgb * (1.7 - 0.8 * up_)); }`,
};

export const boat = {
  vert: `uniform mat4 seen, stands_;
layout(location=0) in vec3 place;
layout(location=1) in vec3 facing;
layout(location=2) in vec4 look;
out vec3 at, normal, own, body;
void main() {
  at = (stands_ * vec4(place, 1.0)).xyz;
  body = place;
  normal = mat3(stands_) * facing;
  own = look.rgb * look.rgb;
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${head}
in vec3 at, normal, own, body;
out vec4 colour;
void main() {
  if (at.y < dry) discard;
  vec3 n = normalize(normal);
  if (dot(n, eye - at) < 0.0) n = -n;
  float grain = 0.82 + 0.3 * noise(vec2(body.z * 1.7 + body.y * 5.0, body.x * 21.0 + body.y * 17.0)) * noise(body.xz * 3.1 + 4.0), wet = smoothstep(0.35, 0.05, body.y);
  vec4 day = daylit(at.xz);
  vec3 c = own * grain * mix(1.0, 0.55, wet);
  colour = told_(hazed(c * (sunLight * (clamp(dot(n, sunWay), 0.0, 1.0) * sunned(at, n)) + mix(skyLight(n), day.rgb, day.a) * (0.75 + 0.25 * n.y)), at));
}`,
};
export const boatCast = {
  vert: `uniform mat4 seen, stands_;
layout(location=0) in vec3 place;
void main() { gl_Position = seen * stands_ * vec4(place, 1.0); }`,
  frag: 'void main() {}',
};
export const cast = {
  vert: `uniform mat4 seen;
layout(location=0) in vec3 place;
void main() { gl_Position = seen * vec4(place, 1.0); }`,
  frag: 'void main() {}',
};

export const sky = {
  vert: `out vec3 way;
uniform mat4 back;
void main() {
  vec2 c = vec2(float(gl_VertexID & 1), float(gl_VertexID >> 1)) * 4.0 - 1.0;
  way = (back * vec4(c, 0.0, 1.0)).xyz;
  gl_Position = vec4(c, 0.99999, 1.0);
}`,
  frag: `${shared.air}
in vec3 way;
uniform float last, eyes;
out vec4 colour;
void main() {
  vec3 c = skyOf(normalize(way));
  colour = last > 0.5 ? toned(c * eyes) : vec4(c, 1.0);
}`,
};
export const water = {
  vert: `uniform mat4 seen;
uniform vec3 eye;
uniform float clock;
uniform sampler2D onWater;
uniform vec4 onAt;
uniform float level;
${round}
${swells}
out vec3 at;
out vec2 lean;
out float calm, tall;
void main() {
  float r;
  vec2 q = ringed_(eye.xz, r);
  vec2 g = (q - onAt.xy) / onAt.z;
  float in_ = g.x < 0.6 || g.y < 0.6 || g.x > 33.4 || g.y > 66.4 ? 0.0 : textureLod(onWater, vec2(g.x / 34.0, (g.y + onAt.w * 67.0) / 201.0), 0.0).a;
  calm = mix(0.55, 0.10, in_);
  float shown_ = 1.0 - smoothstep(60.0, 260.0, r);
  tall = heaveAt(q, calm * shown_, lean);
  at = vec3(q.x, level + tall, q.y);
  gl_Position = seen * vec4(at, 1.0);
  gl_Position.z = min(gl_Position.z, gl_Position.w * 0.99999);
}`,
  frag: `${head}
#define half3 vec3
uniform vec4 _SkyHere;
uniform float _SunDim;
const vec4 _Night = vec4(0.0), _Afterglow = vec4(0.0), _SunsetBlue = vec4(0.0);
${seaSums}
uniform float level;
uniform highp sampler2D scene, depths;
uniform sampler2D stoneOff, silted, turnedOver;
uniform vec4 siltAt, drips[16];
uniform vec4 stoneAt, lens;
uniform vec3 ahead;
uniform mat4 seen;
uniform vec2 screen;
in vec3 at;
in vec2 lean;
in float calm, tall;
out vec4 colour;
float farOf(vec2 uv) {
  float d = textureLod(depths, uv, 0.0).r * 2.0 - 1.0;
  return lens.x / (lens.y - d * lens.z);
}
vec2 rippled(vec2 p, float footprint, out float lost) {
  vec2 slope = vec2(0.0);
  float turn = 0.35, wide = 7.3, tall_ = 0.030, gust = 0.45 + 1.1 * noise(p * 0.011 + clock * 0.02) * noise(p * 0.041 - clock * 0.03) * 2.0;
  lost = 0.0;
  for (int k = 0; k < 11; k++) {
    vec2 way = vec2(cos(turn), sin(turn));
    float w = 6.2831853 / wide, bend = 1.6 * noise(p / (wide * 2.7) + float(k) * 3.1) * 6.2831853, f = dot(p, way) * w + bend - clock * sqrt(9.81 * w) * (k > 6 ? 0.6 : 1.0), kept = clamp(wide / max(footprint, 1e-4) * 0.35 - 0.7, 0.0, 1.0);
    slope += way * (cos(f) * tall_ * gust * kept);
    lost += tall_ * tall_ * gust * gust * 0.5 * (1.0 - kept);
    turn += 1.05 + 0.9 * fract(float(k) * 0.618);
    turn = turn > 1.75 ? turn - 2.9 : turn;
    wide *= 0.66;
    tall_ *= 0.97;
  }
  return slope;
}
vec2 milkAt(vec2 q) {
  vec2 g = (q - siltAt.xy) / siltAt.z;
  if (min(g.x, g.y) < 0.002 || max(g.x, g.y) > 0.998) return vec2(-16.0, 0.0);
  vec2 c = texture(silted, g).rg;
  float in_ = (c.r * 2.0 - 1.0) * siltAt.w;
  if (abs(in_) < 9.0) in_ += (1.5 * (noise(q * 0.31 + 3.0) - 0.5) + 0.7 * (noise(q * 0.93 + vec2(clock * 0.03, 0.0)) - 0.5)) * smoothstep(20.0, 60.0, -q.y);
  return vec2(in_, c.g);
}
vec2 dripRings(vec2 q, out float splash) {
  vec2 sum = vec2(0.0);
  splash = 0.0;
  for (int k = 0; k < 16; k++) {
    vec2 o = q - drips[k].xy;
    float d = length(o);
    if (d > 3.4) continue;
    float every = drips[k].w, t = mod(clock + every * fract(float(k) * 0.37), every);
    for (int past = 0; past < 2; past++) {
      float front = t * 0.62, x = d - front;
      sum += o / max(d, 0.02) * sin(x * 26.0) * exp(-x * x * 26.0) * 0.17 * exp(-t * 0.75) * smoothstep(3.4, 2.2, d);
      t += every;
    }
  }
  return sum;
}
void main() {
  vec3 p = at, to = eye - p, v = normalize(to);
  float away = length(to), here = dot(p - eye, ahead), footprint = max(length(dFdx(p.xz)), length(dFdy(p.xz)));
  vec2 uv = gl_FragCoord.xy / screen;
  float behind = farOf(uv);
  vec4 day = daylit(p.xz);
  vec2 milk = milkAt(p.xz);
  float in_ = day.a, depth = mix(40.0, 4.5, in_), lost, splash, line_ = max(max(-0.4 - milk.x, milk.x - 0.4), 0.0), thick_ = milk.y * mix(0.0, 1.0, smoothstep(-0.2 - footprint * 0.3, 0.2 + footprint * 0.3, milk.x));
  thick_ = max(thick_, in_);
  vec2 slope = lean + rippled(p.xz, footprint, lost) * calm * mix(1.15, 1.7, thick_ * (1.0 - in_) * smoothstep(90.0, 20.0, away)) * mix(1.0, 0.85, thick_);
  if (in_ > 0.0 && away < 60.0) slope += dripRings(p.xz, splash);
  vec3 up = vec3(0.0, 1.0, 0.0), n = normalize(vec3(-slope.x, 1.0, -slope.y));
  float mss = 0.0022 + 2.0 * lost * calm * calm + 0.010 * smoothstep(0.2, 3.0, footprint), shadow = sunned(p + up * 0.1, up);
  Light light = Light(sunWay, sunLight, shadow);
  half3 sun = light.color * (mix(0.35, 0.0, in_) + mix(0.65, 1.0, in_) * shadow), over = mix(SampleSH(up), day.rgb, in_);
  half3 absorbed = vec3(0.3, 0.07, 0.045), scattered = vec3(0.0015, 0.003, 0.0055);
  half3 body = 1.1 * scattered / (absorbed + scattered), color = body * (over + sun * light.direction.y * 0.6);
  float blueOpen = smoothstep(BlueShoal, BlueOpen, depth), into = BlueInto(-n.xz / max(n.y, 0.2), v, light.direction), sunward = BlueSunward(-v, light.direction);
  half3 blueLight = over + sun * light.direction.y * 0.6;
  BlueUp = BlueSunUp(light.direction.y);
  BlueShut = BlueShutUnder(over, light.direction.y);
  color = mix(color, mix(BlueOverSand, vec3(1.0), blueOpen) * BlueWater(blueLight, into, 0.0, 0.0, sunward), max(blueOpen, BlueShoalKept));
  color = mix(color, dot(color, vec3(0.3, 0.5, 0.2)) * vec3(0.8, 0.96, 1.02), 0.6 * (1.0 - in_));
  float open_ = 1.0 - in_, near_ = open_ * saturate(1.25 - footprint * 1.3);
  vec2 run_ = mat2(0.94, 0.34, -0.34, 0.94) * (p.xz + 13.0 * vec2(noise(p.xz * 0.06 + 3.0), noise(p.xz * 0.06 + 19.0))) + vec2(0.0, clock * 0.12);
  float cloud_ = noise(run_ * vec2(0.5, 0.11)) * 0.45 + noise(run_ * vec2(1.5, 0.4) + 7.0) * 0.35 + (0.6 * noise(run_ * vec2(3.6, 1.3) + 2.0) + 0.4 * noise(run_ * vec2(9.0, 3.1) + 5.0)) * 0.2, billow = (smoothstep(0.25, 0.75, cloud_) - 0.5) * near_;
  thick_ *= 1.0 - open_ * 0.2 * smoothstep(0.55, 0.2, cloud_) * saturate(1.25 - footprint * 0.4);
  vec3 milky = mix(vec3(0.026, 0.135, 0.165), vec3(0.085, 0.265, 0.255), saturate(thick_ + 0.55 * billow)) * (0.93 + 0.14 * noise(p.xz * 0.045 + 3.0)) * (1.0 + 0.16 * billow) * (over + sun * (0.12 + 0.88 * light.direction.y));
  color = mix(color, milky, 0.96 * smoothstep(0.0, 0.6, thick_));
  absorbed += vec3(1.7) * thick_;
  float facing = max(dot(-v, ahead), 0.2), down = sqrt(1.0 - (1.0 - v.y * v.y) / 1.78), thick = max(0.0, behind - here) / facing * down;
  vec2 bend = vec2(n.x * lens.w - 0.0, n.z) * min(0.05 * thick, 0.22) / max(1.0 + 0.06 * away, 1.0) * 0.35, bent = clamp(uv + bend, 0.001, 0.999);
  float bentBehind = farOf(bent);
  if (bentBehind > here) behind = bentBehind;
  else bent = uv;
  float along = max(0.0, behind - here) / facing, under = along * down, path = along + along * down / max(light.direction.y, 0.2);
  half3 lit_ = over + light.color * (shadow * max(light.direction.y, 0.0));
  color = ShallowSeen(color, textureLod(scene, bent, 0.0).rgb, along, under, path, lit_, absorbed, 0.0, 0.0);
  float alpha = sqrt(mss), sigma = sqrt(0.5 * mss), nv = clamp(dot(n, v), 0.0, 1.0);
  vec3 mirrored = reflect(-v, n);
  mirrored.y = abs(mirrored.y);
  mirrored = normalize(mirrored + vec3(0.0, 2.5 * alpha * (1.0 - nv), 0.0));
  mirrored = normalize(BlueMirrored(mirrored, into, sunward));
  half3 sky_ = airOf(mirrored);
  float share = BlueMirror(dot(n, v), sigma, into, clamp(v.y, 0.0, 1.0), sunward);
  share = mix(share, 0.02 + 0.98 * pow(1.0 - max(dot(n, v), 0.0), 5.0), in_);
  share = min(share, mix(mix(1.0, mix(0.45, 0.13, thick_), smoothstep(60.0, 420.0, away)), 1.0, in_)) * mix(1.0, mix(1.0, 0.62, smoothstep(30.0, 160.0, away)), thick_ * open_);
  sky_ = BlueSky(sky_, blueLight, light.direction.y, sunward);
  vec4 thing = textureLod(turnedOver, clamp(uv + vec2(n.x, n.z * 0.6) * mix(0.16, 0.34, in_) / (1.0 + 0.02 * away), 0.001, 0.999), 0.0);
  sky_ = mix(sky_, thing.rgb, thing.a * mix(mix(0.6, 0.9, thick_ * smoothstep(90.0, 30.0, away)) * exp(-away / 300.0), 1.0, in_));
  color *= mix(1.0, BlueUnderDark(sky_, over), blueOpen * (1.0 - thick_));
  float edge = smoothstep(0.0, 0.12, max(depth, under));
  color = mix(color, sky_, share * mix(0.35, 1.0, edge));
  color = mix(color, BlueSeen(color), BlueShut * (1.0 - BlueUp));
  vec3 h = normalize(light.direction + v);
  float nh = clamp(dot(n, h), 0.0, 1.0), nl = clamp(dot(n, light.direction), 0.0, 1.0), lh = clamp(dot(light.direction, h), 0.0, 1.0), d = nh * nh * (mss - 1.0) + 1.0, facets = mss / (3.14159265 * d * d);
  float seenBoth = 0.5 / max(nl * (nv * (1.0 - alpha) + alpha) + nv * (nl * (1.0 - alpha) + alpha), 1e-3), wideness = clamp((alpha - 0.12) / 0.2, 0.0, 1.0);
  half3 glinted = sun * min(mix(4.0, 11.0, wideness) * facets * seenBoth * (0.02 + 0.98 * pow(1.0 - lh, 5.0)) * nl, 60.0) * shadow;
  color = BlueGlint(color, glinted * BlueFacets(nh, mss, v.y), sun, dot(n, v), v, light.direction);
  vec2 s = (p.xz - stoneAt.xy) / stoneAt.zw;
  float white = 0.0, stone = 12.0;
  if (all(greaterThan(s, vec2(0.004))) && all(lessThan(s, vec2(0.996)))) {
    stone = texture(stoneOff, s).r * 13.0 - 1.0;
  }
  float surge = 0.5 + 0.5 * sin(clock * 1.15 + 5.0 * noise(p.xz * 0.05)), wash = 0.0;
  if (stone < 7.0) {
    float reach = 0.6 + 1.9 * surge * noise(p.xz * 0.11 + 7.0) + 1.2 * noise(p.xz * 0.27 + clock * 0.12) * noise(p.xz * 0.07 + 2.0);
    wash = 0.95 * (1.0 - smoothstep(0.1 * reach, reach, stone)) + 0.42 * (1.0 - smoothstep(reach, reach + 3.0, stone)) * smoothstep(0.45, 0.8, noise(p.xz * 0.3 - clock * 0.08));
  }
  wash *= mix(0.55, 0.0, in_);
  float froth = (1.0 - smoothstep(0.1, 0.9 + footprint, line_)) * smoothstep(0.35, 0.7, noise(p.xz * 0.12 + 5.0) * 0.7 + 0.5 * noise(p.xz * 0.6)) * step(p.z, -20.0);
  white = max(wash, 0.5 * froth);
  if (white > 0.01) {
    vec2 q = p.xz * 0.9 + 0.15 * vec2(sin(clock * 0.7 + p.z), cos(clock * 0.6 + p.x));
    float dense = clamp(white * 0.85 + 0.3 * WashNoise(q * 0.55 + 3.0, 6.0) + 0.2 * WashNoise(q * 2.6, 8.0), 0.0, 1.0), gone = 1.0 - dense, big = LaceHoles(q * 2.6, 0.95 * smoothstep(0.0, 0.8, gone), 0.1 + footprint * 2.6, 11.0), middle = LaceHoles(q * 7.3 + 3.0, 0.8 * smoothstep(0.05, 0.75, gone), 0.14 + footprint * 7.3, 17.0);
    float foam = (1.0 - big) * (1.0 - 0.9 * middle) * smoothstep(0.05, 0.3, dense) * smoothstep(0.02, 0.3, white);
    color = mix(color, vec3(0.72, 0.75, 0.76) * LaceThick(q, 0.0) * (sunLight * (clamp(sunWay.y, 0.0, 1.0) * 0.72 * shadow) + over * mix(0.45, 0.9, shadow)), clamp(foam, 0.0, 1.0) * 0.92);
  }
  color = mix(textureLod(scene, uv, 0.0).rgb, color, smoothstep(0.0, 0.035, max(under, stone < 1.0 ? 0.05 : 0.0)));
  colour = toned(hazed(color, p) * eyes);
}`,
};
