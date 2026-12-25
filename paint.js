// What the graphics card is told here (#1760): the bed of sand, grass and coral; the spires and stones by the game's broken rock; scrub; the two boats; and the water, by the game's own sums: light taken out of it red first and then green along the way to the bed and back (ShallowSeen), the open sea's blue where it is deep (SeaBlue), over a picture of everything that stands in it.
import { shared } from './walk/shaders.js';
import { broken, sea as seaSums, skin } from './walk/seashaders.js';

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
uniform vec4 _RockOld, _RockDark, _RockFresh, _RockSoft, _RockTurf;
`;
const head = `${shared.air}${shared.lit}\nuniform float last;\nvec4 told_(vec3 c) { return last > 0.5 ? toned(c) : vec4(c, 1.0); }\n${HandedOver}`;

const bedOf = `uniform highp sampler2D bedMap;
uniform vec4 bedAt;
uniform float level;
float bedOn(vec2 q) {
  vec2 g = (q + bedAt.x) / bedAt.y, uv = (g + 0.5) / bedAt.z, away = max(abs(q) - bedAt.x + 4.0, 0.0);
  return mix(textureLod(bedMap, uv, 0.0).r, -46.0, clamp(length(away) / 200.0, 0.0, 1.0));
}
vec3 bedWay(vec2 q, float e) {
  return normalize(vec3(bedOn(q - vec2(e, 0.0)) - bedOn(q + vec2(e, 0.0)), 2.0 * e, bedOn(q - vec2(0.0, e)) - bedOn(q + vec2(0.0, e))));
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

export const bed = {
  vert: `uniform mat4 seen;
uniform vec3 eye;
${bedOf}
${round}
out vec3 at;
void main() {
  float r;
  vec2 q = ringed_(eye.xz, r);
  at = vec3(q.x, bedOn(q), q.y);
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${head}
${bedOf}
uniform sampler2D looks;
in vec3 at;
out vec4 colour;
float webbed(vec2 q) {
  vec2 a = q + 0.55 * vec2(noise(q * 0.9 + clock * 0.35), noise(q * 0.9 + 7.0 - clock * 0.3)), b = q * 1.27 + 0.6 * vec2(noise(q * 1.1 + 3.0 - clock * 0.4), noise(q * 1.1 + 11.0 + clock * 0.33));
  float x = 1.0 - abs(2.0 * noise(a * 1.05) - 1.0), y = 1.0 - abs(2.0 * noise(b * 1.05 + 5.0) - 1.0);
  return pow(x, 7.0) + pow(y, 7.0) + 0.9 * pow(x * y, 3.0);
}
void main() {
  vec2 q = at.xz;
  float footprint = max(length(dFdx(at)), length(dFdy(at))), deep = level - at.y, e = max(2.0, footprint);
  vec3 n = bedWay(q, e);
  vec2 l = texture(looks, (q + bedAt.x) / (2.0 * bedAt.x)).rg;
  l *= step(max(abs(q.x), abs(q.y)), bedAt.x - 4.0);
  float a = noise(q * 0.043), b = noise(q * 0.31 + 5.0), near_ = clamp(1.4 - footprint * 9.0, 0.0, 1.0), fine = near_ > 0.0 ? mix(0.5, noise(q * 6.1), near_) : 0.5;
  vec3 sand = mix(vec3(0.52, 0.435, 0.305), vec3(0.62, 0.53, 0.395), 0.25 + 0.5 * a + 0.3 * b) * (0.95 + 0.1 * fine);
  if (near_ > 0.0) {
    float way = 0.9 + 0.8 * noise(q * 0.02), line = dot(q + 0.35 * vec2(noise(q * 0.8), noise(q * 0.8 + 9.0)), vec2(cos(way), sin(way))) * 6.2831853 / 0.42, tall = near_ * (0.35 + 0.65 * noise(q * 0.13 + 3.0)) * smoothstep(-0.5, 0.2, deep);
    n = normalize(n + vec3(cos(way), 0.0, sin(way)) * (0.26 * tall * cos(line)));
    sand *= 1.0 + 0.07 * tall * sin(line);
  }
  float tufted = clamp(l.r * 1.25 + (0.5 * (noise(q * 0.9) - 0.5)) * clamp(1.5 - footprint * 0.9, 0.0, 1.0) + 0.3 * (noise(q * 3.7) - 0.5) * clamp(1.5 - footprint * 4.0, 0.0, 1.0) - 0.06, 0.0, 1.0), meadow = smoothstep(0.14, 0.78, tufted) * step(0.02, l.r);
  vec3 grass = mix(vec3(0.028, 0.048, 0.020), vec3(0.085, 0.105, 0.040), 0.55 * noise(q * 0.7) + 0.45 * fine);
  vec3 c = mix(sand, grass, meadow * 0.93);
  c *= mix(vec3(1.0), vec3(1.18, 1.24, 1.36), smoothstep(-0.05, -0.4, deep));
  float bumps = noise(q * 1.9) * 0.6 + noise(q * 5.7) * 0.4;
  vec3 coral = mix(vec3(0.045, 0.036, 0.022), mix(vec3(0.21, 0.145, 0.065), vec3(0.16, 0.085, 0.09), step(0.6, noise(q * 0.21))), bumps * bumps * 1.6);
  c = mix(c, coral, smoothstep(0.25, 0.6, l.g + 0.3 * (bumps - 0.5)));
  float wet = smoothstep(0.32, 0.04, -deep + 0.06 * (b - 0.5));
  c *= mix(vec3(1.0), vec3(0.66, 0.61, 0.54), wet * step(deep, 0.03) * 0.85);
  float sun = sunned(at, n), gathers = clamp(deep * 1.4, 0.0, 1.0) * exp(-deep * 0.16) * clamp(1.4 - footprint * 7.0, 0.0, 1.0);
  float web = gathers > 0.0 ? mix(1.0, 0.8 + 0.5 * webbed(q * 1.9), gathers) : 1.0;
  vec3 lit_ = sunLight * (clamp(dot(n, sunWay), 0.0, 1.0) * sun * web) + skyLight(n);
  c *= lit_;
  if (last > 0.5 && deep > 0.75) discard;
  colour = told_(deep > 0.0 ? c : hazed(c, at));
}`,
};

export const rock = {
  vert: `uniform mat4 seen;
layout(location=0) in vec3 place;
layout(location=1) in vec3 facing;
layout(location=2) in vec4 look;
out vec3 at, normal;
out float open_;
out vec3 kind_;
void main() {
  at = place;
  normal = facing;
  kind_ = look.rgb;
  open_ = look.a;
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${head}
${broken}
${skin}
in vec3 at, normal;
in float open_;
in vec3 kind_;
uniform float level;
out vec4 colour;
void main() {
  shadedBy = normalize(normal);
  vec4 c = Frag(Varyings(gl_FragCoord, at, normal, at, kind_, open_), gl_FrontFacing);
  float over = at.y - level, faces = shadedBy.y, sun = max(dot(shadedBy, sunWay), 0.0);
  if (at.y > 10.0) {
    float home_ = smoothstep(0.52, 0.78, 0.7 * RockNoise(at / vec3(11.0, 8.0, 11.0) + 71.0) * 0.5 + 0.5 + 0.15 * RockNoise(at / 2.9)) * smoothstep(10.0, 16.0, at.y), sits = smoothstep(0.45, 0.8, faces), runs = smoothstep(0.1, 0.55, RockNoise(vec3(at.x / 0.7, at.y / 9.0, at.z / 0.7) + 13.0)) * (1.0 - abs(faces));
    c.rgb = mix(c.rgb, hazed(vec3(0.60, 0.585, 0.53) * (sunLight * (sun * sunned(at, shadedBy)) + skyLight(shadedBy) * open_), at), 0.72 * home_ * max(sits, runs));
  }
  float hangs = at.y - 0.6 - 0.9 * noise(vec2(at.x + at.z, at.x - at.z) * 0.6) + 0.35 * noise(vec2(at.x + at.z, at.x - at.z) * 5.0);
  if (hangs < 0.25) {
    float frond = noise(vec2((at.x + at.z) * 9.0, at.y * 1.6)) * 0.6 + noise(vec2((at.x - at.z) * 17.0, at.y * 3.0)) * 0.4;
    c.rgb = mix(c.rgb, hazed(mix(vec3(0.010, 0.013, 0.004), vec3(0.075, 0.070, 0.018), frond * frond) * (sunLight * (sun * sunned(at, shadedBy)) + skyLight(shadedBy) * open_), at), 0.9 * smoothstep(0.25, 0.0, hangs));
  }
  if (over > -0.2 && over < 1.6) {
    float surge = 0.5 + 0.5 * sin(clock * 1.15 + 5.0 * noise(at.xz * 0.05)), high_ = 0.08 + 0.6 * surge * noise(at.xz * 0.35 + 3.0) + 0.3 * noise(at.xz * 1.3 + clock * 0.2), torn = noise(vec2(at.x + at.z, at.y * 2.0) * 3.1) * 0.35 + noise(vec2(at.x - at.z, at.y) * 8.0) * 0.35 + noise(vec2(at.x + at.z, at.y) * 27.0) * 0.3;
    c.rgb = mix(c.rgb, hazed(vec3(0.72, 0.75, 0.76) * (sunLight * (0.55 * sunned(at, shadedBy)) + skyLight(shadedBy) * (0.2 + 0.6 * open_)), at), smoothstep(0.42, 0.6, torn + 0.45 * (1.0 - over / high_) - 0.2) * smoothstep(high_, high_ * 0.7, over) * 0.8);
  }
  colour = told_(c.rgb);
}`,
};

const leafy = `out vec2 on_;
out vec3 at, normal;
out float own, deep_;
float hashed(float a) { return fract(sin(a * 91.17) * 43758.5453); }
void main() {
  int card = gl_VertexID / 6, corner = gl_VertexID % 6;
  vec2 c = vec2(corner == 1 || corner == 2 || corner == 4 ? 1.0 : -1.0, corner == 2 || corner == 4 || corner == 5 ? 1.0 : -1.0);
  float s = float(gl_InstanceID) * 7.31 + float(card) * 3.77, a = hashed(s) * 6.2832, up = hashed(s + 1.3), out_ = sqrt(hashed(s + 2.1));
  vec3 middle = vec3(cos(a) * out_ * 0.95, 0.12 + 0.95 * up * sqrt(max(0.0, 1.1 - out_ * out_)), sin(a) * out_ * 0.95);
  float t = hashed(s + 4.4) * 6.2832, lie = 0.35 + 0.9 * hashed(s + 5.9);
  vec3 side = vec3(cos(t), 0.0, sin(t)), rise = normalize(vec3(-sin(t) * lie, 0.8, cos(t) * lie));
  float sway = 0.03 * sin(clock * 1.9 + s + bush.x * 0.3) * middle.y;
  at = bush.xyz + (middle + (side * c.x + rise * c.y) * 0.46 + vec3(sway, 0.0, sway)) * bush.w;
  normal = normalize(middle + vec3(0.0, 0.15, 0.0));
  on_ = c;
  own = hashed(s + 8.0);
  deep_ = clamp(0.3 + 0.75 * length(middle) * (0.6 + 0.4 * middle.y), 0.0, 1.0);
  gl_Position = seen * vec4(at, 1.0);
}`;
const leaves = `float leafed(vec2 p, float s) {
  vec2 g = p * 2.6 + s * 17.0, c = floor(g), f = fract(g) - 0.5;
  float a = hash(c + 3.0) * 6.2832;
  vec2 r = vec2(f.x * cos(a) + f.y * sin(a), f.y * cos(a) - f.x * sin(a));
  return (1.0 - smoothstep(0.34, 0.44, length(r * vec2(0.8, 1.7)))) * step(0.2, hash(c + 9.0)) * step(length(p), 1.0 - 0.3 * hash(c));
}`;

export const scrub = {
  vert: `uniform mat4 seen;
uniform float clock;
layout(location=3) in vec4 bush;
${leafy}`,
  frag: `${head}
in vec2 on_;
in vec3 at, normal;
in float own, deep_;
out vec4 colour;
${leaves}
void main() {
  float there = mix(leafed(on_, own), step(length(on_), 0.86), clamp(fwidth(on_.x) * 1.6 - 0.25, 0.0, 1.0));
  if (there < 0.5) discard;
  vec3 n = normalize(normal), c = mix(vec3(0.018, 0.037, 0.012), vec3(0.082, 0.112, 0.030), own * 0.7 + 0.3 * noise(at.xz * 0.21)) * (0.45 + 0.75 * deep_);
  float sun = sunned(at, n), through = pow(clamp(dot(normalize(at - eye), sunWay), 0.0, 1.0), 3.0);
  vec3 lit_ = sunLight * (clamp(dot(n, sunWay) * 0.75 + 0.25, 0.0, 1.0) * sun) + skyLight(n) * (0.45 + 0.55 * deep_);
  colour = told_(hazed(c * lit_ + vec3(0.09, 0.13, 0.02) * sunLight * (through * sun * 0.35 * deep_), at));
}`,
};
export const scrubCast = {
  vert: scrub.vert,
  frag: `in vec2 on_;
in float own;
float hash(vec2 p) { return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453); }
${leaves}
void main() {
  float there = leafed(on_, own);
  if (there < 0.5) discard;
}`,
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
  vec3 n = normalize(normal);
  if (dot(n, eye - at) < 0.0) n = -n;
  float grain = 0.82 + 0.3 * noise(vec2(body.z * 1.7 + body.y * 5.0, body.x * 21.0 + body.y * 17.0)) * noise(body.xz * 3.1 + 4.0), wet = smoothstep(0.35, 0.05, body.y);
  vec3 c = own * grain * mix(1.0, 0.55, wet);
  colour = told_(hazed(c * (sunLight * (clamp(dot(n, sunWay), 0.0, 1.0) * sunned(at, n)) + skyLight(n) * (0.75 + 0.25 * n.y)), at));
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
uniform float last;
out vec4 colour;
void main() {
  vec3 c = skyOf(normalize(way));
  colour = last > 0.5 ? toned(c) : vec4(c, 1.0);
}`,
};
export const water = {
  vert: `uniform mat4 seen;
uniform vec3 eye;
uniform float clock;
${bedOf}
${round}
${swells}
out vec3 at;
out vec2 lean;
out float calm, tall;
void main() {
  float r;
  vec2 q = ringed_(eye.xz, r);
  calm = mix(0.28, 1.0, smoothstep(2.0, 16.0, level - bedOn(q)));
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
${bedOf}
uniform highp sampler2D scene, depths;
uniform sampler2D stoneOff;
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
vec4 mirroredThings(vec3 p, vec3 ray) {
  float t = 0.7, last = 0.0;
  vec4 got = vec4(0.0);
  for (int k = 0; k < 24; k++) {
    vec3 q = p + ray * t;
    vec4 c = seen * vec4(q, 1.0);
    if (c.w <= 0.1) break;
    vec2 uv = c.xy / c.w * 0.5 + 0.5;
    if (uv.x < 0.002 || uv.x > 0.998 || uv.y < 0.002 || uv.y > 0.998) break;
    float over = c.w - farOf(uv);
    if (over > 0.0) {
      if (over < 9.0 + 1.5 * (t - last)) {
        vec2 edge = smoothstep(vec2(0.0), vec2(0.08), min(uv, 1.0 - uv));
        got = vec4(textureLod(scene, uv, 0.0).rgb, edge.x * edge.y);
      }
      break;
    }
    last = t;
    t *= 1.34;
  }
  return got;
}
void main() {
  vec3 p = at, to = eye - p, v = normalize(to);
  float away = length(to), here = dot(p - eye, ahead), footprint = max(length(dFdx(p.xz)), length(dFdy(p.xz)));
  vec2 uv = gl_FragCoord.xy / screen;
  float behind = farOf(uv);
  float depth = level - bedOn(p.xz), lost;
  vec2 slope = lean + rippled(p.xz, footprint, lost) * calm * 1.15 * smoothstep(0.02, 0.5, depth + 0.1);
  vec3 up = vec3(0.0, 1.0, 0.0), n = normalize(vec3(-slope.x, 1.0, -slope.y));
  float mss = 0.0022 + 2.0 * lost * calm * calm + 0.010 * smoothstep(0.2, 3.0, footprint), shadow = sunned(p + up * 0.1, up);
  Light light = Light(sunWay, sunLight, shadow);
  half3 sun = light.color * (0.35 + 0.65 * shadow), over = SampleSH(up);
  half3 absorbed = vec3(0.3, 0.07, 0.045), scattered = vec3(0.0015, 0.003, 0.0055);
  half3 body = 1.1 * scattered / (absorbed + scattered), color = body * (over + sun * light.direction.y * 0.6);
  float blueOpen = smoothstep(BlueShoal, BlueOpen, depth), into = BlueInto(-n.xz / max(n.y, 0.2), v, light.direction), sunward = BlueSunward(-v, light.direction);
  half3 blueLight = over + sun * light.direction.y * 0.6;
  BlueUp = BlueSunUp(light.direction.y);
  BlueShut = BlueShutUnder(over, light.direction.y);
  color = mix(color, mix(BlueOverSand, vec3(1.0), blueOpen) * BlueWater(blueLight, into, 0.0, 0.0, sunward), max(blueOpen, BlueShoalKept));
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
  sky_ = BlueSky(sky_, blueLight, light.direction.y, sunward);
  if (away < 900.0) {
    vec3 ray = reflect(-v, normalize(mix(up, n, 0.45)));
    ray.y = max(ray.y, 0.02);
    vec4 thing = mirroredThings(p, normalize(ray));
    sky_ = mix(sky_, thing.rgb, thing.a * 0.75 * (1.0 - smoothstep(500.0, 900.0, away)));
  }
  color *= mix(1.0, BlueUnderDark(sky_, over), blueOpen);
  float edge = smoothstep(0.0, 0.12, max(depth, under));
  color = mix(color, sky_, share * mix(0.35, 1.0, edge));
  color = mix(color, BlueSeen(color), BlueShut * (1.0 - BlueUp));
  vec3 h = normalize(light.direction + v);
  float nh = clamp(dot(n, h), 0.0, 1.0), nl = clamp(dot(n, light.direction), 0.0, 1.0), lh = clamp(dot(light.direction, h), 0.0, 1.0), d = nh * nh * (mss - 1.0) + 1.0, facets = mss / (3.14159265 * d * d);
  float seenBoth = 0.5 / max(nl * (nv * (1.0 - alpha) + alpha) + nv * (nl * (1.0 - alpha) + alpha), 1e-3), wideness = clamp((alpha - 0.12) / 0.2, 0.0, 1.0);
  half3 glinted = sun * min(mix(4.0, 11.0, wideness) * facets * seenBoth * (0.02 + 0.98 * pow(1.0 - lh, 5.0)) * nl, 60.0) * shadow;
  color = BlueGlint(color, glinted * BlueFacets(nh, mss, v.y), sun, dot(n, v), v, light.direction);
  vec2 s = (p.xz - stoneAt.xy) / stoneAt.z;
  float white = 0.0, stone = 12.0;
  if (all(greaterThan(s, vec2(0.004))) && all(lessThan(s, vec2(0.996)))) {
    vec2 o = texture(stoneOff, s).rg * 13.0 - 1.0;
    stone = mix(o.x, o.y, clamp(stoneAt.w, 0.0, 1.0));
  }
  float surge = 0.5 + 0.5 * sin(clock * 1.15 + 5.0 * noise(p.xz * 0.05)), wash = 0.0;
  if (stone < 7.0) {
    float reach = 0.6 + 1.9 * surge * noise(p.xz * 0.11 + 7.0) + 1.2 * noise(p.xz * 0.27 + clock * 0.12) * noise(p.xz * 0.07 + 2.0);
    wash = 0.95 * (1.0 - smoothstep(0.1 * reach, reach, stone)) + 0.42 * (1.0 - smoothstep(reach, reach + 3.0, stone)) * smoothstep(0.45, 0.8, noise(p.xz * 0.3 - clock * 0.08));
  }
  float laps = depth < 0.7 ? (1.0 - smoothstep(0.02, 0.16 + 0.12 * surge, depth)) * (0.35 + 0.5 * noise(p.xz * 0.23 + clock * 0.1)) + 0.3 * (1.0 - smoothstep(0.0, 0.1, abs(depth - 0.36 - 0.12 * sin(clock * 0.8 + p.x * 0.05)))) * smoothstep(0.5, 0.8, noise(p.xz * 0.08 + 3.0)) : 0.0;
  white = max(wash, laps);
  if (white > 0.01) {
    vec2 q = p.xz * 0.9 + 0.15 * vec2(sin(clock * 0.7 + p.z), cos(clock * 0.6 + p.x));
    float dense = clamp(white * 0.85 + 0.3 * WashNoise(q * 0.55 + 3.0, 6.0) + 0.2 * WashNoise(q * 2.6, 8.0), 0.0, 1.0), gone = 1.0 - dense, big = LaceHoles(q * 2.6, 0.95 * smoothstep(0.0, 0.8, gone), 0.1 + footprint * 2.6, 11.0), middle = LaceHoles(q * 7.3 + 3.0, 0.8 * smoothstep(0.05, 0.75, gone), 0.14 + footprint * 7.3, 17.0);
    float foam = (1.0 - big) * (1.0 - 0.9 * middle) * smoothstep(0.05, 0.3, dense) * smoothstep(0.02, 0.3, white);
    color = mix(color, vec3(0.72, 0.75, 0.76) * LaceThick(q, 0.0) * (sunLight * (clamp(sunWay.y, 0.0, 1.0) * 0.72 * shadow) + over * mix(0.45, 0.9, shadow)), clamp(foam, 0.0, 1.0) * 0.92);
  }
  color = mix(textureLod(scene, uv, 0.0).rgb, color, smoothstep(0.0, 0.035, max(under, stone < 1.0 ? 0.05 : 0.0)));
  colour = toned(hazed(color, p));
}`,
};
