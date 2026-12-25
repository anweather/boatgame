// What the graphics card is told here: the ground and its tufts, today's rocks and the broken cliffs by the game's own sums, and the one rock: broken rock's sums in the world's metres, over which the world lays what does not turn with a stone: beds level through everything, moss and lichen above, dark and damp at the foot, soil or sand drifted against it. The foot is where the stone meets the ground or the next stone, never the model's end: a stone asks the ground's height under it and up to three neighbours' distance grids, and the ground asks a map of how far it is from any stone (footOf), drawn anew only when the eye has gone some metres.
import { shared } from './walk/shaders.js';
import { broken, colours, ground, layersAt, skin, today } from './walk/rockshaders.js';

const HandedOver = `#define saturate(x) clamp(x, 0.0, 1.0)
#define _WorldSpaceCameraPos eye
#define SampleSH(n) skyLight(normalize(n))
#define TransformWorldToShadowCoord(p) vec4(p, 1.0)
#define Aired(c, p) hazed(c, p)
#define CloudShadow(p) 1.0
#define StandInClip(a, b)
#define GroundShadeAt(p) 1.0
#define FireLightShadowedOn(a, b, c, d, e) vec3(0.0)
#define LowSunGrazing(a, b) 0.0
#define DulledFar(c, p, x) (c)
#define _SeaUnder 0.0
#define UnderWater(a, b) vec3(0.0)
#define AirSeen(a) 1.0
#define _SeaLevel 0.0
vec3 shadedBy = vec3(0.0, 1.0, 0.0);
struct Light { vec3 direction, color; float shadowAttenuation; };
Light GetMainLight(vec4 p) { return Light(sunWay, sunLight, sunned(p.xyz, shadedBy)); }
uniform float rained;
uniform vec4 _RockOld, _RockDark, _RockFresh, _RockSoft, _RockTurf;
`;

const high = `uniform highp sampler2D stands;
uniform vec4 standsAt;
float standsOn(vec2 q) {
  vec2 g = (q - standsAt.xy) / standsAt.z, f = fract(g);
  ivec2 i = ivec2(floor(g));
  float b = texelFetch(stands, i + ivec2(1, 0), 0).r, c = texelFetch(stands, i + ivec2(0, 1), 0).r;
  if (f.x + f.y < 1.0) {
    float a = texelFetch(stands, i, 0).r;
    return a + (b - a) * f.x + (c - a) * f.y;
  }
  float d = texelFetch(stands, i + ivec2(1, 1), 0).r;
  return d + (c - d) * (1.0 - f.x) + (b - d) * (1.0 - f.y);
}
vec3 standsWay(vec2 q) {
  return normalize(vec3(standsOn(q - vec2(1.5, 0.0)) - standsOn(q + vec2(1.5, 0.0)), 3.0, standsOn(q - vec2(0.0, 1.5)) - standsOn(q + vec2(0.0, 1.5))));
}`;

const feet = `uniform sampler2D feetNear, feetFar;
uniform vec4 feetAt;
uniform float pole;
vec2 feetOn(vec2 q) {
  vec2 a = (q - feetAt.xy) / 72.0, b = (q - feetAt.zw) / 288.0;
  vec2 near_ = textureLod(feetNear, a + 0.5, 0.0).rg, far_ = textureLod(feetFar, b + 0.5, 0.0).rg;
  vec2 e = abs(a), f = abs(b);
  float inNear = 1.0 - smoothstep(0.42, 0.49, max(e.x, e.y)), inFar = 1.0 - smoothstep(0.4, 0.49, max(f.x, f.y));
  return mix(vec2(1.0), mix(far_, near_, inNear), inFar) * vec2(2.5, 2.0) - vec2(0.5, 0.0);
}
float feetDown(vec2 q, vec3 n) {
  float e = 0.25, a = feetOn(q).x;
  vec2 away = vec2(feetOn(q + vec2(e, 0.0)).x - a, feetOn(q + vec2(0.0, e)).x - a);
  return clamp(dot(away / max(length(away), 0.02), n.xz) * 2.5, -1.0, 1.0);
}`;

const head = `${shared.air}${shared.lit}\n${HandedOver}\n${colours}`;

const floorOf = `
${feet}
${ground}
${layersAt}
vec3 floorColour(vec3 p, vec3 n, float footprint, out float green) {
  vec2 q = p.xz;
  float rough = GroundRough(q), patchy = Noise(q * 0.06), upright = n.y;
  green = GroundGreen(p.y, upright, rough, patchy);
  float bare = GroundBare(0.0, upright, rough, p.y), wet = 1.0 - smoothstep(0.1, 0.7, p.y);
  vec3 c = _Sand.rgb * (0.86 + 0.24 * rough);
  c = SandGrain(c, q, vec2(footprint));
  c *= mix(1.0, 0.72, wet);
  c = mix(c, c * vec3(0.72, 0.68, 0.6), smoothstep(0.18, 0.02, abs(p.y - 0.75 - 0.25 * patchy)) * 0.5);
  GroundLayer layer = GroundLayersAt(q, q, n.y, 0.0);
  vec3 turf = GroundTurf(layer, _Grass.rgb, _Lush.rgb, _Dry.rgb, _Earth.rgb, rough);
  turf = mix(turf, _Lush.rgb * vec3(0.8, 0.85, 0.8), smoothstep(0.58, 0.72, Noise(q * 0.16)) * 0.55 * (1.0 - layer.dry) * (1.0 - layer.earth));
  turf *= 1.0 + 0.5 * (Noise(q * 9.0) - 0.5) * clamp(1.5 - footprint * 14.0, 0.0, 1.0) + 0.45 * (Noise(q * 41.0) - 0.5) * clamp(1.5 - footprint * 60.0, 0.0, 1.0);
  float grown = green;
  vec2 foot = feetOn(q);
  float close = 1.0 - smoothstep(0.1, 1.15, foot.y + 0.45 * (Noise(q * 2.1 + 17.0) - 0.5));
  if (close > 0.0) {
    float down = feetDown(q, n), below = max(down, 0.0), stony = smoothstep(0.42, 0.95, close * (0.25 + 0.75 * below) + 0.5 * (Noise(q * 3.3 + 5.0) - 0.5) + 0.4 * (Noise(q * 13.0 + 2.0) - 0.5)) * (0.15 + 0.85 * below), salted = 1.0 - smoothstep(2.0, 4.0, p.y);
    turf = mix(turf, mix(_Lush.rgb * 1.3, _Grass.rgb * 0.8, 0.5) * (0.75 + 0.5 * rough), 0.75 * close * (1.0 - 0.5 * below));
    turf = mix(turf, _Earth.rgb * vec3(0.62, 0.72, 0.8) * (0.4 + 0.3 * Noise(q * 7.0)), max(stony, 0.5 * smoothstep(0.55, 1.0, close) * max(-down, 0.0)));
    vec2 cell = floor(q * 6.0), in_ = fract(q * 6.0) - 0.5 - 0.5 * (vec2(Hash(cell), Hash(cell + 7.7)) - 0.5);
    float bit = Hash(cell + 3.1), stone = smoothstep(0.34, 0.26, length(in_ * vec2(1.0, 1.3)) / (0.35 + 0.65 * bit)) * step(0.45, bit) * stony * clamp(1.4 - footprint * 14.0, 0.0, 1.0);
    turf = mix(turf, _Rock.rgb * (1.1 + 1.6 * Hash(cell + 9.0)) * (0.75 + 0.5 * in_.y), stone);
    green *= 1.0 - 0.75 * stony;
    c *= mix(1.0, 0.72, close * salted);
  }
  c = mix(c, turf, grown);
  c *= mix(0.5, 1.0, smoothstep(-0.12, 0.42, foot.y));
  c = mix(c, _Rock.rgb * (0.7 + 0.6 * rough) * CliffGrain(q, p.y), bare);
  green *= (1.0 - bare) * (1.0 - layer.earth);
  return c;
}
vec3 floorLit(vec3 c, vec3 p, vec3 n, float open, float sun) {
  vec3 view = normalize(eye - p);
  open *= mix(0.4, 1.0, smoothstep(-0.05, 0.7, feetOn(p.xz).y));
  float flat_ = smoothstep(0.93, 0.985, n.y), puddle = rained * flat_ * smoothstep(0.62, 0.8, 0.5 * Noise(p.xz * 0.35) + 0.5 * Noise(p.xz * 0.11 + 4.0) + 0.1);
  c *= mix(1.0, 0.72, rained);
  c = mix(c, c * 0.35, puddle);
  n = normalize(mix(n, vec3(0.0, 1.0, 0.0), puddle));
  vec3 lit_ = sunLight * (clamp(dot(n, sunWay), 0.0, 1.0) * sun) + skyLight(n) * open;
  float sheen = max(rained * 0.12, puddle * 0.9);
  return c * lit_ + sheen * (sunLight * (pow(clamp(dot(n, normalize(sunWay + view)), 0.0, 1.0), 90.0) * sun * 0.6) + skyLight(reflect(-view, n)) * (0.04 + 0.5 * pow(1.0 - clamp(dot(n, view), 0.0, 1.0), 5.0)) * open);
}`;

const wetStone = `
vec3 rainOn(vec3 c, vec3 p, vec3 n, float open, float sun) {
  if (rained <= 0.0) return vec3(0.0);
  vec3 view = normalize(eye - p);
  float runs = clamp(0.55 + 0.45 * n.y + 0.4 * (Noise(p.xz * 1.3 + p.y) - 0.5), 0.0, 1.0);
  return rained * runs * (sunLight * (pow(clamp(dot(n, normalize(sunWay + view)), 0.0, 1.0), 60.0) * sun * 0.4) + skyLight(reflect(-view, n)) * (0.03 + 0.2 * pow(1.0 - clamp(dot(n, view), 0.0, 1.0), 5.0)) * open);
}`;

export const land = {
  vert: `uniform mat4 seen;
layout(location=0) in vec3 place;
layout(location=1) in vec3 facing;
out vec3 at, normal;
void main() {
  at = place;
  normal = facing;
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${head}
${today}
${floorOf}
in vec3 at, normal;
out vec4 colour;
void main() {
  vec3 n = normalize(normal);
  float green, footprint = max(length(dFdx(at)), length(dFdy(at)));
  vec3 c = floorColour(at, n, footprint, green);
  colour = toned(hazed(floorLit(c, at, n, 1.0, sunned(at, n)), at));
}`,
};

export const tufts = {
  vert: `uniform mat4 seen;
uniform vec3 eye;
uniform float clock;
uniform vec2 tuftsFrom;
${high}
${ground}
${feet}
out vec3 at, foot;
out float up_;
float own(vec2 c, float s) { return fract(sin(dot(c, vec2(12.9898, 78.233)) + s) * 43758.5453); }
void main() {
  const float every = 0.3;
  const int wide = 150;
  int blade = gl_VertexID / 3, corner = gl_VertexID % 3;
  vec2 cell = floor(eye.xz / every) + vec2(float(gl_InstanceID % wide), float(gl_InstanceID / wide)) - float(wide / 2);
  vec2 q = (cell + vec2(own(cell, 1.0), own(cell, 2.0))) * every;
  float s = float(blade) * 7.0, a = own(cell, 3.0 + s) * 6.2832, far = length(q - eye.xz) / (every * float(wide / 2));
  q += vec2(cos(a), sin(a)) * 0.13 * own(cell, 4.0 + s);
  vec3 n = standsWay(q);
  float h = standsOn(q), green = GroundGreen(h, n.y, GroundRough(q), GroundNoise(q * 0.06)), tall = (0.1 + 0.24 * own(cell, 5.0 + s)) * (0.45 + 0.9 * GroundNoise(q * 0.4)) * smoothstep(0.35, 0.8, green) * (1.0 - smoothstep(0.6, 1.0, far));
  vec2 by = feetOn(q);
  float close = 1.0 - smoothstep(0.15, 0.95, by.y);
  if (close > 0.0) {
    float below = max(feetDown(q, n), 0.0);
    tall = mix(tall, max(tall * 1.7, (0.24 + 0.3 * own(cell, 8.0 + s)) * smoothstep(0.35, 0.7, green) * (1.0 - smoothstep(0.6, 1.0, far))), close * (1.0 - 0.7 * below)) * step(-0.04, by.x);
  }
  vec2 way = vec2(cos(a), sin(a)), side = vec2(-way.y, way.x);
  float lean = 0.35 + 0.4 * own(cell, 6.0 + s) + 0.12 * sin(clock * 1.7 + q.x * 0.6 + q.y * 0.4);
  foot = vec3(q.x, h, q.y);
  at = foot + vec3(0.0, -0.02, 0.0);
  if (corner == 2) at += vec3(way.x * tall * lean, tall, way.y * tall * lean);
  else at.xz += side * (corner == 0 ? 0.011 : -0.011) * (1.0 + 2.0 * far) * step(0.001, tall);
  up_ = corner == 2 ? 1.0 : 0.0;
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${head}
${today}
${high}
${floorOf}
in vec3 at, foot;
in float up_;
out vec4 colour;
void main() {
  vec3 n = standsWay(foot.xz);
  float green;
  vec3 c = floorColour(foot, n, 0.02, green) * mix(0.62, 1.5, up_);
  colour = toned(hazed(floorLit(c, at, n, mix(0.55, 1.0, up_), sunned(at, n)), at));
}`,
};

export const now = {
  vert: `uniform mat4 seen;
layout(location=0) in vec3 place;
layout(location=1) in vec3 facing;
layout(location=2) in vec4 told;
out vec3 at, normal;
out vec4 crust;
void main() {
  at = place;
  normal = facing;
  crust = vec4(told.xy, 1.0, told.w * 4.0 - 0.5);
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${head}
${today}
${wetStone}
in vec3 at, normal;
in vec4 crust;
out vec4 colour;
void main() {
  vec3 p = at, n = normalize(normal), flat_ = n;
  float rough = Noise(p.xz * 0.35) * 0.6 + Noise(p.xz * 1.7) * 0.4;
  vec3 c = _Rock.rgb * (0.7 + 0.6 * rough);
  c = StoneWorn(c, p, n);
  if (crust.x > 0.004) c = Lichened(c, p, n, crust.xy);
  if (crust.w < 0.7) c = StoneFoot(c, p, n, crust.w, mix(_Sand.rgb, mix(_Grass.rgb, _Dry.rgb, 0.4), smoothstep(1.7, 2.6, p.y)), smoothstep(1.7, 2.6, p.y));
  c *= mix(1.0, 0.62, rained);
  float sun = sunned(p, flat_);
  vec3 lit_ = sunLight * (clamp(dot(n, sunWay), 0.0, 1.0) * sun) + skyLight(n);
  colour = toned(hazed(c * lit_ + rainOn(c, p, n, 1.0, sun), p));
}`,
};

export const cliffs = {
  vert: `uniform mat4 seen;
layout(location=0) in vec3 place;
layout(location=1) in vec3 facing;
layout(location=2) in vec4 look;
out vec3 at, normal;
out float open_;
flat out vec3 kind_;
void main() {
  at = place;
  normal = facing;
  kind_ = look.rgb;
  open_ = look.a;
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${head}
${today}
${broken}
${skin}
${floorOf}
${wetStone}
uniform float turfed;
in vec3 at, normal;
in float open_;
flat in vec3 kind_;
out vec4 colour;
void main() {
  shadedBy = normalize(normal);
  if (turfed > 0.5) {
    float green, footprint = max(length(dFdx(at)), length(dFdy(at)));
    vec3 g = floorColour(at, shadedBy, footprint, green);
    colour = toned(hazed(floorLit(g, at, shadedBy, open_, sunned(at, shadedBy)), at));
    return;
  }
  vec4 c = Frag(Varyings(gl_FragCoord, at, normal, at, kind_, open_), gl_FrontFacing);
  c.rgb *= mix(1.0, 0.62, rained);
  colour = toned(c.rgb + (rained > 0.0 ? rainOn(c.rgb, at, shadedBy, open_, sunned(at, shadedBy)) : vec3(0.0)));
}`,
};

const offOf = `uniform highp sampler3D off;
uniform vec4 offReach;
float offOf(vec3 q, int kind) {
  vec3 inside = clamp(q, -offReach.xyz, offReach.xyz), g = inside / offReach.xyz * 0.5 + 0.5;
  g.z = (clamp(g.z * 32.0, 0.5, 31.5) + 32.0 * float(kind)) / 128.0;
  return (textureLod(off, g, 0.0).r * 2.0 - 1.0) * offReach.w + length(q - inside);
}`;

const laid = `layout(location=0) in vec3 place;
layout(location=1) in vec3 facing;
layout(location=2) in float open;
layout(location=3) in vec4 stand;
layout(location=4) in vec4 turn_;
layout(location=5) in vec4 own;
layout(location=6) in vec3 beside_;
uniform float lift;
vec3 turned(vec3 v) { return v + 2.0 * cross(turn_.xyz, cross(turn_.xyz, v) + turn_.w * v); }
vec3 mirrored(vec3 v) { return stand.w < 0.0 ? vec3(-v.x, v.yz) : v; }`;

export const one = {
  vert: `uniform mat4 seen;
${laid}
out vec3 at, normal;
out float open_;
flat out vec4 own_;
flat out vec3 place_, others;
flat out ivec3 kinds;
out vec3 one_, two_, three_;
uniform highp sampler2D stood;
#define saturate(x) clamp(x, 0.0, 1.0)
${ground}
${layersAt}
vec3 into(vec3 p, float who, out float size, out int kind) {
  size = -1.0;
  kind = 0;
  if (who < 0.0) return vec3(0.0);
  int k = int(who + 0.5);
  vec4 a = texelFetch(stood, ivec2((k * 2) & 1023, (k * 2) >> 10), 0), t = texelFetch(stood, ivec2((k * 2 + 1) & 1023, (k * 2 + 1) >> 10), 0);
  kind = int(abs(a.w) / 16.0);
  size = abs(a.w) - float(kind) * 16.0;
  vec3 q = (p - a.xyz) / size;
  q += 2.0 * cross(-t.xyz, cross(-t.xyz, q) + t.w * q);
  return a.w < 0.0 ? vec3(-q.x, q.yz) : q;
}
void main() {
  GroundLayer l = GroundLayersAt(stand.xz, stand.xz, 1.0, 0.0);
  float standing = stand.y;
  place_ = vec3(clamp(1.0 - 0.8 * l.dry + 0.25 * l.lush, 0.0, 1.0), 1.0 - smoothstep(1.8, 4.5, standing), 0.0);
  at = stand.xyz + turned(mirrored(place)) * abs(stand.w);
  normal = turned(mirrored(facing));
  open_ = open;
  own_ = own;
  one_ = into(at, beside_.x, others.x, kinds.x);
  two_ = into(at, beside_.y, others.y, kinds.y);
  three_ = into(at, beside_.z, others.z, kinds.z);
  gl_Position = seen * vec4(at + vec3(0.0, lift * own.y, 0.0), 1.0);
}`,
  frag: `${head}
uniform float lift;
${today}
${high}
${broken}
${floorOf}
${wetStone}
in vec3 at, normal;
in float open_;
flat in vec4 own_;
flat in vec3 place_, others;
flat in ivec3 kinds;
in vec3 one_, two_, three_;
out vec4 colour;
${offOf}
float besideOf(vec3 q, float size, int kind) {
  float d = 9.0;
  if (size > 0.0) {
    vec3 past = max(abs(q) - offReach.xyz, 0.0);
    if (dot(past, past) < 0.25) d = offOf(q, kind) * size;
  }
  return d;
}
void main() {
  vec3 p = at, n = normalize(normal), shown = p + vec3(0.0, lift * own_.y, 0.0);
  float footprint = max(length(dFdx(p)), length(dFdy(p))), foot = p.y - standsOn(p.xz), size = own_.x, worn = own_.w == 1.0 ? 1.0 : 0.0, big = smoothstep(1.7, 3.4, size);
  vec3 lie = standsWay(p.xz);
  foot *= mix(1.0, lie.y, 0.8);
  float next = min(besideOf(one_, others.x, kinds.x), min(besideOf(two_, others.y, kinds.y), besideOf(three_, others.z, kinds.z))), least = min(foot, max(next, 0.0) * 1.4 + 0.06);
  float a = Noise(p.xz * 1.1 + 3.0), b = Noise(p.xz * 5.3 + 9.0), c_ = mix(0.5, Noise(p.xz * 23.0), clamp(1.6 - footprint * 40.0, 0.0, 1.0));
  BrokenStone stone;
  stone.old = _RockOld.rgb;
  stone.dark = _RockDark.rgb;
  stone.pale = _RockFresh.rgb;
  stone.rust = _RockSoft.rgb;
  stone.turfDeep = mix(mix(_RockOld.rgb * 0.9, vec3(0.08, 0.09, 0.04), 0.3 + 0.6 * a), _RockTurf.rgb * 0.75, big);
  stone.turfPale = mix(mix(_RockOld.rgb * 1.15, vec3(0.12, 0.125, 0.06), 0.3 + 0.6 * a), _RockTurf.rgb * 1.3, big);
  float shut = mix(0.42, 1.0, smoothstep(-0.05, 0.25 + 0.35 * size, foot)), seamed = mix(0.4, 1.0, smoothstep(-0.02, 0.12 + 0.12 * size, next)), lies = clamp(open_ * mix(shut * seamed, 1.0, lift), 0.0, 1.0);
  BrokenRock rock = BrokenRockOf(stone, p + vec3(0.0, 2.1, 0.0), n, vec4(0.0, own_.z, 0.0, 0.0), lies, footprint);
  vec3 c = rock.colour * 0.82;
  float level = p.y + 0.05 * p.x + 0.03 * p.z + 0.12 * RockNoise(p / 6.0), bed = RockNoise(vec3(p.x / 70.0, level / 0.52, p.z / 70.0)), seam = (1.0 - smoothstep(0.0, 0.10 + footprint * 1.5, abs(bed))) * RockSeen(0.5, footprint) * smoothstep(0.75, 0.35, abs(n.y));
  seam *= 1.0 - 0.75 * worn;
  c *= (1.0 + 0.22 * bed) * (1.0 - 0.42 * seam);
  float hollow = clamp((0.86 - open_) * 2.4, 0.0, 1.0), salt = place_.y, moist = place_.x;
  float tongue = RockNoise(vec3(p.x / 0.55, p.y / 1.7, p.z / 0.55) + 17.0), blotch = RockNoise(p / 0.23 + 29.0), speck = footprint < 0.05 ? RockNoise(p / 0.05 + 3.0) * RockSeen(0.05, footprint) : 0.0, fuzz = footprint < 0.014 ? RockNoise(p / 0.014 + 13.0) * RockSeen(0.014, footprint) : 0.0;
  float damp = 1.0 - smoothstep(0.02, 0.16 + 0.14 * min(size, 2.5) + 0.12 * tongue, least);
  c *= mix(vec3(1.0), vec3(0.42, 0.41, 0.38), damp);
  float against = clamp(dot(n.xz, lie.xz) * -3.0, 0.0, 1.0), sandy = smoothstep(3.0, 1.6, p.y), top = (0.01 + 0.13 * a * a + 0.06 * b + 0.03 * c_) * (0.4 + 1.9 * against) * (0.6 + 0.4 * min(size, 2.5)) * (1.0 + 0.8 * sandy);
  float drift = 1.0 - smoothstep(top - 0.02 - 0.05 * c_, top + 0.015, foot), perched = smoothstep(0.8, 0.95, n.y) * smoothstep(0.5, 0.75, a * 0.6 + b * 0.4) * 0.6;
  c *= mix(1.0, 0.62, rained);
  if (footprint < 0.4) {
    float swell = RockNoise(p / 2.3 + 5.0) + 0.35 * RockNoise(p / 0.7 + 2.0), beds_ = level / 1.05 + 0.75 * swell, row = floor(beds_), up_ = fract(beds_), where = smoothstep(0.0, 0.5, RockNoise(p / 4.7 + 9.0)) * RockSeen(0.7, footprint), slant = RockHash(vec3(row, 3.0, 7.0));
    vec2 way = vec2(cos(slant * 6.2832), sin(slant * 6.2832));
    float across = dot(p.xz, way) / 1.7 + (slant - 0.5) * 2.6 * up_ + 0.5 * RockNoise(p / 1.3 + 31.0), cell = floor(across), in_ = fract(across), own = RockHash(vec3(cell, row, 5.0));
    float split = (1.0 - 0.8 * worn) * (1.0 - smoothstep(0.0, 0.028 + footprint * 1.1, min(in_, 1.0 - in_) * 1.7)) * step(0.45, own) * where;
    vec3 tilt = vec3(own, RockHash(vec3(cell, row, 9.0)), RockHash(vec3(row, cell, 13.0))) - 0.5;
    c *= (1.0 + 0.14 * tilt.y * where) * (1.0 - 0.3 * split);
    rock.bump = rock.bump * 0.8 - tilt * (0.2 * where);
  }
  float about = clamp(n.z * pole / max(length(n), 0.2), -1.0, 1.0), shady = clamp(0.5 + 0.5 * about, 0.0, 1.0), climbs = clamp(0.18 + 0.5 * size, 0.25, 2.0) * mix(0.3, 1.15, shady) * mix(0.35, 1.0, moist);
  float crept = least / (climbs * max(0.12, 0.62 + 0.75 * tongue + 0.8 * hollow));
  float thick = (1.0 - crept) + 0.36 * blotch + 0.34 * speck + 0.2 * fuzz + 0.25 * clamp(n.y, 0.0, 1.0) - 0.12 - 0.35 * (1.0 - moist);
  float edge = 0.05 + min(0.5, footprint * 1.5), moss = smoothstep(-edge, edge, thick) * step(0.0, 1.35 - crept) * (1.0 - salt) * smoothstep(-1.0, -0.5, n.y);
  vec3 mossy = mix(vec3(0.018, 0.036, 0.008), vec3(0.074, 0.098, 0.021), clamp(0.36 + 0.25 * blotch + 0.5 * speck + 0.6 * fuzz + 0.25 * n.y + 0.2 * thick, 0.0, 1.0));
  mossy = mix(mossy, vec3(0.105, 0.088, 0.034), clamp(0.55 - 1.4 * thick, 0.0, 1.0) * 0.6 + 0.3 * (1.0 - moist));
  float sunny = clamp(0.5 - 0.6 * about + 0.55 * n.y, 0.0, 1.0), up2 = smoothstep(0.7, 1.5, crept) * sunny * (1.0 - salt * 0.6);
  vec3 ages = abs(n);
  vec2 r2 = ages.y > 0.6 ? p.xz : ages.x > ages.z ? p.zy : p.xy;
  float crusts = up2 * 0.34 * mix(1.0, 0.7, moist), field = smoothstep(0.42, 0.8, 0.5 + 0.5 * RockNoise(p / 1.9 + 51.0));
  if (crusts * field > 0.02) {
    r2 += 0.05 * vec2(blotch, tongue) + 0.012 * speck;
    float cover = max(0.8 * Rosettes(r2, 4.3, crusts * field * 0.7, 1.0), max(Rosettes(r2 + 0.37, 11.0, crusts * field, 17.0), 0.8 * Rosettes(r2 + 0.71, 27.0, min(1.0, crusts * field * 1.8), 31.0)));
    c = mix(c, mix(_Lichen.rgb, _LichenPale.rgb, clamp(0.3 + 0.4 * blotch, 0.0, 1.0)) * vec3(0.96, 0.92, 0.86), cover * (0.55 + 0.25 * speck));
  }
  c = mix(c, mossy, moss * 0.94);
  float weedy = salt * (1.0 - smoothstep(0.0, 0.2 + 0.25 * min(size, 2.0) + 0.3 * tongue + 0.12 * speck, foot + 0.35 * max(0.0, p.y - 2.5)));
  c = mix(c, mix(vec3(0.016, 0.02, 0.008), vec3(0.045, 0.046, 0.016), clamp(0.5 + blotch * 0.6 + speck, 0.0, 1.0)), weedy * 0.92);
  rock.bump = mix(rock.bump, rock.bump * 0.25 + vec3(0.0, -0.25, 0.0), moss);
  c *= mix(0.5, 1.0, smoothstep(-0.03, 0.1 + 0.05 * size, least + 0.05 * tongue));
  vec3 bent = normalize(n - (rock.bump - n * dot(rock.bump, n)) + vec3(0.0, 0.25 * seam, 0.0));
  float sun = sunned(shown, n), open = clamp(0.78 + 0.3 * n.y, 0.0, 1.0) * mix(0.16, 1.05, lies * lies), facing_ = clamp(dot(bent, sunWay), 0.0, 1.0) * clamp(dot(n, sunWay) * 6.0 + 0.3, 0.0, 1.0);
  vec3 lit_ = sunLight * (facing_ * sun) + skyLight(bent) * open + sunLight * (0.14 * clamp(0.3 - n.y * 0.7, 0.0, 1.0) * clamp(sunWay.y, 0.0, 1.0) * mix(0.4, 1.0, lies));
  vec3 done = c * lit_ + rainOn(c, shown, bent, open, sun);
  if (footprint < 0.12) {
    float around = abs(n.x) > abs(n.z) ? p.z : p.x, lawn = smoothstep(1.7, 2.8, p.y) * smoothstep(0.35, 0.8, GroundGreen(p.y - foot, lie.y, GroundRough(p.xz), GroundNoise(p.xz * 0.06))), tuft = Noise(vec2(around * 2.3, 4.0)), blade = abs(fract(around * 17.0 + 0.6 * Noise(p.xz * 5.0) + foot * (Hash(vec2(floor(around * 17.0), 1.0)) - 0.5) * 3.0) - 0.5) * 2.0;
    drift = max(drift, lawn * smoothstep(0.0, 0.025, (0.02 + 0.3 * tuft * tuft) * (1.0 - blade) - foot));
  }
  drift = max(drift, perched * big * (1.0 - lift));
  if (drift > 0.002) {
    float green;
    vec3 g = floorColour(vec3(p.x, p.y - foot, p.z), lie, footprint, green);
    vec3 soil = mix(g, mix(g, _Earth.rgb * vec3(0.5, 0.56, 0.6) * (0.6 + 0.5 * b), (0.08 + 0.4 * against) * (1.0 - sandy)), 1.0) * mix(0.62, 1.0, smoothstep(-0.02, 0.2, foot) * against + sandy * 0.6);
    if (foot < -0.02) soil = mix(_Earth.rgb * 0.55, _Sand.rgb * 0.6, sandy) * (0.8 + 0.4 * b);
    vec3 m = normalize(mix(n, lie, 0.75));
    done = mix(done, floorLit(soil, shown, m, mix(0.75, 1.0, open_), sunned(shown, m)), drift);
  }
  colour = toned(hazed(done, shown));
}`,
};

export const footOf = {
  vert: `uniform vec4 frame;
layout(location=3) in vec4 stand;
layout(location=4) in vec4 turn_;
layout(location=5) in vec4 own;
flat out vec4 stand_, turned_;
flat out int kind;
out vec2 q;
void main() {
  stand_ = stand;
  turned_ = turn_;
  kind = int(own.w + 0.5);
  q = stand.xz + (vec2(float(gl_VertexID & 1), float(gl_VertexID >> 1)) * 2.0 - 1.0) * (own.x * frame.w + 2.2);
  gl_Position = vec4((q - frame.xy) / frame.z * 2.0, 0.0, 1.0);
}`,
  frag: `${high}
${offOf}
flat in vec4 stand_, turned_;
flat in int kind;
in vec2 q;
out vec4 told_;
void main() {
  float size = abs(stand_.w);
  vec3 p = (vec3(q.x, standsOn(q), q.y) - stand_.xyz) / size;
  p += 2.0 * cross(-turned_.xyz, cross(-turned_.xyz, p) + turned_.w * p);
  if (stand_.w < 0.0) p.x = -p.x;
  float d = offOf(p, kind) * size;
  told_ = vec4((d + 0.5) / 2.5, d / clamp(0.2 + 0.4 * size, 0.28, 1.5) * 0.5, 0.0, 1.0);
}`,
};

export const oneCast = {
  vert: `uniform mat4 seen;
${laid}
void main() { gl_Position = seen * vec4(stand.xyz + vec3(0.0, lift * own.y, 0.0) + turned(mirrored(place)) * abs(stand.w), 1.0); }`,
  frag: 'void main() {}',
};

export const cast = {
  vert: `uniform mat4 seen;
layout(location=0) in vec3 place;
void main() { gl_Position = seen * vec4(place, 1.0); }`,
  frag: 'void main() {}',
};

const whole = `out vec3 way;
uniform mat4 back;
void main() {
  vec2 c = vec2(float(gl_VertexID & 1), float(gl_VertexID >> 1)) * 4.0 - 1.0;
  way = (back * vec4(c, 0.0, 1.0)).xyz;
  gl_Position = vec4(c, 0.99999, 1.0);
}`;

export const sky = {
  vert: whole,
  frag: `${shared.air}
in vec3 way;
out vec4 colour;
void main() { colour = toned(skyOf(normalize(way))); }`,
};

export const sea = {
  vert: `uniform mat4 seen;
uniform vec3 eye;
out vec3 at;
void main() {
  vec2 c = vec2(float(gl_VertexID & 1), float(gl_VertexID >> 1)) * 2.0 - 1.0;
  at = vec3(eye.x + c.x * 9000.0, 0.0, eye.z + c.y * 9000.0);
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${head}
${today}
${high}
uniform vec2 standsWide;
in vec3 at;
out vec4 colour;
void main() {
  vec2 g = (at.xz - standsAt.xy) / standsAt.z;
  float deep = all(greaterThan(g, vec2(1.0))) && all(lessThan(g, standsWide - 2.0)) ? -standsOn(at.xz) : 6.0, far = length(at - eye);
  vec2 q = at.xz;
  float e = 0.12, calm = clamp(30.0 / far, 0.03, 1.0);
  #define WAVES(v) (0.5 * Noise(v * 0.7 + clock * 0.25) + 0.3 * Noise(v * 1.9 - clock * 0.4) + 0.12 * Noise(v * 5.0 + clock * 0.7))
  float w = WAVES(q);
  vec3 n = normalize(vec3((w - WAVES(q + vec2(e, 0.0))) * 0.35 * calm / e, 1.0, (w - WAVES(q + vec2(0.0, e))) * 0.35 * calm / e)), view = normalize(eye - at);
  float glance = 0.03 + 0.97 * pow(1.0 - clamp(dot(n, view), 0.0, 1.0), 5.0), clear_ = exp(-max(deep, 0.0) * 0.9);
  vec3 body = mix(vec3(0.012, 0.06, 0.08), vec3(0.05, 0.17, 0.17), exp(-max(deep, 0.0) * 0.35)) * (skyLight(vec3(0.0, 1.0, 0.0)) + sunLight * 0.35);
  vec3 up = reflect(-view, n);
  vec3 c = mix(body, airOf(vec3(up.x, abs(up.y), up.z)), glance) + sunLight * pow(clamp(dot(n, normalize(sunWay + view)), 0.0, 1.0), 300.0) * 0.8;
  float foam = smoothstep(0.62, 0.8, Noise(q * 1.7 + clock * 0.2) * 0.6 + 0.5 * exp(-max(deep, 0.0) * 9.0)) * exp(-max(deep, 0.0) * 5.0);
  c = mix(c, vec3(0.75) * (skyLight(vec3(0.0, 1.0, 0.0)) + sunLight * 0.5), foam);
  colour = vec4(toned(hazed(c, at)).rgb, max(1.0 - clear_ * (1.0 - glance), foam) * smoothstep(0.0, 0.03, deep));
}`,
};
