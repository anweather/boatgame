// What the graphics card is told, by hand: the one air of the page (sky, haze and the tone at the end, the kit bench's own sums from tools/kit-bench), the light on the town, its ground, its grass, its rooms, its water and the soft halos round its lamps.
const heaved = `
uniform highp sampler2D heaveMap;
uniform vec4 heaveAt, heave, keelLean;
uniform vec3 keelAt;
vec3 lifted(vec3 p) {
  float much = textureLod(heaveMap, (p.xz - heaveAt.xy) / heaveAt.zw, 0.0).r;
  if (keelLean.w != 1.0 && much > 0.0) {
    vec3 v = p - keelAt;
    vec2 across = vec2(keelLean.y, -keelLean.x);
    float side = dot(v.xz, across), s = keelLean.z * much, c = 1.0 + (keelLean.w - 1.0) * much;
    p.xz += across * (side * c + v.y * s - side);
    p.y = keelAt.y + v.y * c - side * s;
  }
  return p + vec3(0.0, much * (heave.x + heave.y * cos(p.z * heave.z - heave.w)), 0.0);
}`;

const air = `
uniform vec3 eye, sunWay, sunLight, skyMean, skyRise, skyBend, high, low, glow;
uniform vec4 haze, clouds, ember, firstStar;
uniform vec3 discTint;
uniform vec2 skyTurn;
uniform float clock, disc, stars, dotted;
uniform highp sampler2D specks;
vec3 skyLight(vec3 n) { return max(skyMean + skyRise * n.y + skyBend * (1.5 * n.y * n.y - 0.5), 0.0); }
float hash(vec2 p) { return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453); }
vec2 wrapped(vec2 i) { return i - 1021.0 * floor(i / 1021.0); }
float noise(vec2 p) {
  vec2 i = floor(p), f = fract(p);
  return textureLod(specks, (wrapped(i) + f * f * (3.0 - 2.0 * f) + 0.5) / 1021.0, 0.0).r;
}
float fbm(vec2 p) {
  float sum = 0.0, share = 0.5;
  for (int k = 0; k < 4; k++) {
    vec2 i = floor(p), f = fract(p);
    sum += share * textureLod(specks, (i + f * f * (3.0 - 2.0 * f) + 0.5) / 1021.0, 0.0).r;
    p = vec2(p.x * 1.6 + p.y * 1.2, -p.x * 1.2 + p.y * 1.6) + 7.3;
    share *= 0.5;
  }
  return sum;
}
vec3 airOf(vec3 way) {
  float up = clamp(way.y, 0.0, 1.0), sun = max(dot(way, sunWay), 0.0);
  vec3 sky = mix(low, high, 1.0 - pow(1.0 - up, 2.4));
  sky += glow * (0.55 * pow(sun, 6.0) * (1.0 - 0.6 * up) + 0.6 * pow(sun, 60.0) * (disc > 0.0 ? 0.45 : 1.0));
  if (ember.w > 0.0) sky += ember.rgb * exp(-up * 7.5) * pow(max(dot(normalize(way.xz + 1e-5), normalize(sunWay.xz)), 0.0), 5.0);
  return sky;
}
vec3 starsOf(vec3 way, float wide) {
  if (stars <= 0.0 && firstStar.w <= 0.0) return vec3(0.0);
  float clear = smoothstep(0.03, 0.3, way.y), size = dotted * wide, off = acos(clamp(dot(way, firstStar.xyz), -1.0, 1.0)), tremble = 0.86 + 0.14 * sin(clock * 3.1) * sin(clock * 1.7 + 1.0);
  vec3 sum = vec3(1.0, 0.95, 0.84) * firstStar.w * tremble * (1.5 * smoothstep(size * 1.7, size * 0.4, off) + 0.25 * exp(-off / (size * 2.2)));
  if (stars <= 0.0) return sum;
  vec3 a = abs(way);
  float most = max(a.x, max(a.y, a.z)), face = most == a.y ? 1.0 : most == a.x ? 2.0 : 3.0;
  vec2 flat2 = most == a.y ? way.xz / way.y : most == a.x ? way.zy / way.x : way.xy / way.z;
  if (most != a.y) face += 0.5 * sign(most == a.x ? way.x : way.z);
  for (int layer = 0; layer < 2; layer++) {
    vec2 at = flat2 * (layer == 0 ? 17.0 : 43.0), cell = floor(at), salt = cell + face * 37.0 + float(layer) * 91.0;
    float own = hash(salt), order = hash(salt + 5.3), bright = layer == 0 ? 0.5 + 0.8 * own * own : 0.12 + 0.3 * own * own;
    vec2 place = cell + 0.18 + 0.64 * vec2(hash(salt + 1.7), hash(salt + 9.1));
    float d = length(at - place) / (layer == 0 ? 17.0 : 43.0) * most, shown = smoothstep(order * 0.8, order * 0.8 + 0.2, stars) * step(hash(salt + 3.3), layer == 0 ? 0.5 : 0.8);
    vec3 tint = mix(vec3(0.72, 0.82, 1.0), vec3(1.0, 0.86, 0.66), hash(salt + 7.7));
    sum += tint * bright * shown * smoothstep(size * (0.7 + 0.7 * bright), size * 0.15, d) * (0.88 + 0.12 * sin(clock * (2.0 + 3.0 * own) + order * 30.0));
  }
  vec3 band = normalize(vec3(0.35, 0.42, -0.84));
  float river = exp(-pow(dot(way, band) * 4.2, 2.0)) * (0.35 + 0.65 * fbm(way.xz * 5.0 + way.y * 3.0));
  return (sum + vec3(0.02, 0.024, 0.036) * river * stars * stars) * clear;
}
vec4 sunDisc(vec3 way) {
  if (disc <= 0.0) return vec4(0.0);
  float off = acos(clamp(dot(way, sunWay), -1.0, 1.0)) * 57.2958, deep = clamp(1.0 - off / disc, 0.0, 1.0);
  if (off > disc) return vec4(0.0);
  float over = clamp(0.5 + (asin(clamp(way.y, -1.0, 1.0)) - asin(clamp(sunWay.y, -1.0, 1.0))) * 57.2958 / disc * 0.5, 0.0, 1.0), bars = 1.0 - 0.16 * smoothstep(0.5, 0.75, noise(vec2(way.z * 9.0, way.y * 210.0)));
  return vec4(min(discTint * (0.8 + 0.2 * sqrt(deep)) * mix(vec3(1.0, 0.72, 0.5), vec3(1.0, 1.14, 1.3), over) * bars, vec3(1.0)), smoothstep(disc, disc * 0.94, off));
}
vec3 sunSeen(vec3 way) {
  if (disc <= 0.0) return vec3(0.0);
  float off = acos(clamp(dot(way, sunWay), -1.0, 1.0)) * 57.2958;
  return sunLight * (0.13 * exp(-off / (disc * 1.3)) + 0.05 * exp(-off / 8.0));
}
vec3 skyOf(vec3 way) {
  vec4 sun_ = sunDisc(way);
  vec3 sky = mix(airOf(way) + sunSeen(way) + starsOf(way, 1.0), sun_.rgb, sun_.a);
  if (clouds.x <= 0.0 || way.y < 0.004) return sky;
  vec2 turnedWay = way.xz + vec2(way.x * skyTurn.x + way.z * skyTurn.y, way.z * skyTurn.x - way.x * skyTurn.y), turnedSun = sunWay.xz + vec2(sunWay.x * skyTurn.x + sunWay.z * skyTurn.y, sunWay.z * skyTurn.x - sunWay.x * skyTurn.y), at = turnedWay / (way.y + 0.09) * clouds.y + clouds.zw;
  float thick = fbm(at), toward = fbm(at + turnedSun * 0.22), sun = max(dot(way, sunWay), 0.0);
  float cover = smoothstep(1.0 - clouds.x, 1.25 - clouds.x, thick + 0.12) * clamp(way.y * 14.0, 0.0, 1.0), lit = clamp(0.62 + 2.2 * (thick - toward), 0.0, 1.0);
  vec3 cloud = mix(low * 0.62 + high * 0.2, low * 0.75 + sunLight * 0.34, lit) + glow * pow(sun, 5.0) * 0.7;
  return mix(sky, cloud, cover * 0.9);
}
vec3 glowing(vec3 own, float much) {
  float most = max(own.r, max(own.g, own.b)), least = min(own.r, min(own.g, own.b)), pure = most > 0.0 ? (most - least) / most : 0.0, bright = most * much, held = mix(2.2, 0.66, smoothstep(0.62, 0.86, pure));
  return own * much * min(1.0, held / max(bright, 1e-4));
}
vec3 hazed(vec3 c, vec3 at) {
  vec3 to = at - eye;
  float away = length(to);
  if (away <= haze.y) return c;
  float far = 1.0 - exp((haze.y - away) / haze.x);
  return mix(c, airOf(normalize(vec3(to.x, abs(to.y) * 0.25 + 0.001, to.z))), far);
}
vec4 toned(vec3 c) {
  c = max(c, 0.0);
  float m = max(c.r, max(c.g, c.b)), k = 0.75, held = m <= k ? m : k + (1.0 - k) * (1.0 - exp(-(m - k) / (1.0 - k)));
  vec3 kept = m > 1e-5 ? c * (held / m) : c;
  kept = mix(kept, vec3(held), m <= 1.0 ? 0.0 : 1.0 - exp(-(m - 1.0) / 0.6));
  return vec4(mix(kept * 12.92, 1.055 * pow(max(kept, 1e-5), vec3(1.0 / 2.4)) - 0.055, step(0.0031308, kept)), 1.0);
}`;

const lit = `
uniform highp sampler2DShadow farShade, nearShade, folkShade;
uniform highp sampler3D lampLight, lampWay;
uniform mat4 farSun, nearSun, folkSun, ringSun;
uniform highp sampler2DShadow ringShade;
uniform float folks, ringed;
uniform vec3 boxFrom, boxSize;
uniform vec2 shadeStep;
uniform float lamps, least, plainly, kindles, bounces;
uniform vec3 doorAt;
uniform vec4 hearth;
float sampled(highp sampler2DShadow map, vec3 at, float texel) {
  if (plainly > 0.5) return texture(map, at);
  float sum = 0.0;
  for (int i = 0; i < 4; i++) sum += texture(map, at + vec3((float(i & 1) - 0.5) * 1.5 * texel, (float(i >> 1) - 0.5) * 1.5 * texel, 0.0));
  return sum * 0.25;
}
float still(vec3 p, vec3 n) {
  float lean = 1.0 - clamp(dot(n, sunWay), 0.0, 1.0), coarse = max(1.0, shadeStep.x * 1024.0);
  vec3 at = (nearSun * vec4(p + (n * (0.02 + 0.05 * lean) + sunWay * 0.03) * coarse, 1.0)).xyz * 0.5 + 0.5;
  vec2 edge = abs(at.xy - 0.5);
  if (max(edge.x, edge.y) < 0.49 && at.z < 1.0) return sampled(nearShade, at, shadeStep.x);
  at = (farSun * vec4(p + n * (0.08 + 0.2 * lean) + sunWay * 0.12, 1.0)).xyz * 0.5 + 0.5;
  return at.z >= 1.0 ? 1.0 : sampled(farShade, at, shadeStep.y);
}
float ring(vec3 p, vec3 n) {
  if (ringed < 0.5) return 1.0;
  vec3 at = (ringSun * vec4(p + n * 1.2 + sunWay * 1.5, 1.0)).xyz * 0.5 + 0.5;
  if (any(lessThan(at, vec3(0.0))) || any(greaterThan(at, vec3(1.0)))) return 1.0;
  if (plainly > 0.5) return texture(ringShade, at);
  float sum = 0.0;
  for (int i = 0; i < 4; i++) sum += texture(ringShade, at + vec3((float(i & 1) - 0.5) / 700.0, (float(i >> 1) - 0.5) / 700.0, 0.0));
  return sum * 0.25;
}
float sunned(vec3 p, vec3 n) {
  float share = still(p, n);
  if (share > 0.01) share *= ring(p, n);
  if (folks < 0.5 || share < 0.01) return share;
  vec3 at = (folkSun * vec4(p + n * 0.03 + sunWay * 0.04, 1.0)).xyz * 0.5 + 0.5;
  vec2 edge = abs(at.xy - 0.5);
  return max(edge.x, edge.y) < 0.49 && at.z < 1.0 && at.z > 0.0 ? share * texture(folkShade, at) : share;
}
vec4 lampsAt(vec3 p, vec3 n) {
  vec3 at = (p + n * 0.5 - boxFrom) / boxSize;
  vec4 l = texture(lampLight, at), w = texture(lampWay, at);
  vec3 way = w.xyz * 2.0 - 1.0;
  if (any(lessThan(at, vec3(0.0))) || any(greaterThan(at, vec3(1.0)))) return vec4(0.0, 0.0, 0.0, 1.0);
  if (hearth.w > 0.0) {
    vec3 to = hearth.xyz - p;
    float d2 = dot(to, to), leaps = 0.88 + 0.12 * sin(clock * 9.1 + 2.0 * sin(clock * 5.3)) * sin(clock * 3.7);
    l.rgb = sqrt(l.rgb * l.rgb + vec3(1.0, 0.42, 0.13) * (hearth.w * leaps * clamp(dot(n, to / sqrt(d2)) * 0.68 + 0.32, 0.0, 1.0) / (d2 + 13.0) / max(8.0 * max(lamps, 0.1) * clamp(dot(n, way) * 0.75 + 0.25, 0.08, 1.0), 0.2)));
  }
  float facing = max(clamp(dot(n, way) * 0.75 + 0.25, 0.08, 1.0), bounces * clamp(-n.y, 0.0, 1.0));
  return vec4(l.rgb * l.rgb * 8.0 * facing, l.a);
}
float kindled(vec3 p) {
  if (kindles < 0.5) return 1.0;
  vec3 at = (p - boxFrom) / boxSize;
  if (any(lessThan(at, vec3(0.0))) || any(greaterThan(at, vec3(1.0)))) return 1.0;
  return smoothstep(0.1, 0.26, texture(lampLight, at).r);
}
vec3 embered(vec3 p, vec3 n) {
  if (ember.w <= 0.0) return vec3(0.0);
  vec3 to = doorAt - p;
  float far = length(to);
  return ember.rgb * (0.3 + 1.7 * clamp(dot(n, to / far), 0.0, 1.0)) * exp(-far / 75.0) * 2.4;
}
float noise3(vec3 p) {
  float z = floor(p.z), f = fract(p.z);
  return mix(noise(p.xy + z * 17.3), noise(p.xy + (z + 1.0) * 17.3), f * f * (3.0 - 2.0 * f));
}
const mat3 turnA = mat3(0.36, 0.8, -0.48, -0.93, 0.29, -0.21, -0.03, 0.52, 0.85), turnB = mat3(0.71, -0.42, 0.57, 0.12, 0.87, 0.48, -0.69, -0.27, 0.67);
float grained(vec3 p, inout vec3 n, float far, float reach) {
  float close = clamp(1.0 - far / reach, 0.0, 1.0);
  if (close <= 0.0) return 1.0;
  vec3 q = turnA * p, r = turnB * p;
  float a = noise3(q * 1.7), b = noise3(r * 5.3), c = noise3(q * 14.0 + b * 2.0) * 0.6 + noise3(r * 37.0) * 0.4 * clamp(1.0 - far / (reach * 0.25), 0.0, 1.0), layer = noise(vec2(p.y * 6.5 + 1.6 * a, dot(p.xz, vec2(0.21, 0.17)))), crack = smoothstep(0.03, 0.0, abs(noise3(r * vec3(1.1, 0.8, 1.1) + 9.0) - 0.5)) * smoothstep(0.35, 0.6, a) * step(reach, 100.0) * step(43.0, reach);
  vec3 tilt = vec3(noise3(r * 5.3 + vec3(0.3, 0.0, 0.0)), noise3(r * 5.3 + vec3(0.0, 0.3, 0.0)), noise3(r * 5.3 + vec3(0.0, 0.0, 0.3))) - b;
  n = normalize(n - transpose(turnB) * tilt * 0.55 * close);
  return mix(1.0, (0.74 + 0.2 * a + 0.16 * b + 0.2 * c + 0.1 * layer) * (1.0 - 0.38 * crack), close);
}
float shadeOf(float open) { return mix(0.22, 1.0, open * open * (1.6 - 0.6 * open)); }
float openSky(float open, vec3 n) { return mix(least, 1.0, open) * mix(1.0, 0.4, clamp(-n.y, 0.0, 1.0)); }
vec3 surfaced(vec3 own, float smoothness, vec3 p, vec3 n, float sky, vec3 more, float sunShare) {
  vec3 toEye = normalize(eye - p);
  float rough = max((1.0 - smoothness) * (1.0 - smoothness), 0.0078), r2 = rough * rough;
  vec3 h = normalize(sunWay + toEye);
  float nh = clamp(dot(n, h), 0.0, 1.0), lh = clamp(dot(sunWay, h), 0.0, 1.0), d = nh * nh * (r2 - 1.0) + 1.00001;
  float shine = 0.04 * r2 / (d * d * max(0.1, lh * lh) * (rough * 4.0 + 2.0));
  float away = 1.0 - clamp(dot(n, toEye), 0.0, 1.0), fresnel = away * away * away * away;
  vec3 c = (own * 0.96 + min(shine, 4.0)) * sunLight * clamp(dot(n, sunWay), 0.0, 1.0) * sunShare;
  c += (skyLight(n) * own * 0.96 + skyLight(reflect(-toEye, n)) * mix(0.04, clamp(smoothness + 0.04, 0.0, 1.0), fresnel) / (r2 + 1.0)) * sky;
  return c + own * more;
}`;

const paint = `
uniform highp sampler2D sheet;
uniform float painted;
uniform vec2 sheetSize;
in vec2 on;
flat in vec4 lies, gain;
vec4 paintOn(vec3 own) {
  vec2 dx = dFdx(on) * lies.zw, dy = dFdy(on) * lies.zw, x = dx * sheetSize, y = dy * sheetSize;
  float one = length(x), other = length(y), wide = max(min(one, other), max(one, other) / (plainly > 0.5 ? 2.0 : 4.0)), much = painted * (1.0 - smoothstep(9.0, 26.0, wide));
  if (much <= 0.0) return vec4(own, 1.0);
  vec3 c = textureGrad(sheet, lies.xy + fract(on) * lies.zw, dx, dy).rgb * gain.rgb;
  if (gain.w < 0.0) c = mix(c, own, -gain.w);
  else if (gain.w > 0.0) c = own * mix(1.0, dot(c, vec3(1.0)) / max(dot(own, vec3(1.0)), 1e-4), gain.w);
  return vec4(mix(own, c, much), clamp(mix(1.0, dot(c, vec3(1.0)) / max(dot(own, vec3(1.0)), 1e-4), much), 0.0, 1.0));
}`;

export const town = {
  vert: `${heaved}
uniform mat4 seen;
uniform vec3 from;
uniform highp sampler2D looks;
layout(location=0) in uvec4 corner;
layout(location=1) in vec4 facing;
layout(location=2) in vec2 place;
uniform float painted;
out vec3 at, normal;
out vec2 on;
flat out vec4 lies, gain;
flat out vec4 own;
flat out vec2 burns;
flat out vec4 nightly;
out float open;
void main() {
  open = facing.w;
  at = from + vec3(corner.xyz) * 0.002;
  normal = facing.xyz;
  own = texelFetch(looks, ivec2(0, corner.w), 0);
  burns = texelFetch(looks, ivec2(1, corner.w), 0).xy;
  nightly = texelFetch(looks, ivec2(2, corner.w), 0);
  lies = painted > 0.0 && place.x > -32767.0 ? texelFetch(looks, ivec2(3, corner.w), 0) : vec4(0.0);
  gain = painted > 0.0 ? texelFetch(looks, ivec2(4, corner.w), 0) : vec4(0.0);
  on = place / 1024.0;
  gl_Position = seen * vec4(lifted(at), 1.0);
}`,
  frag: `${air}${lit}${paint}
in vec3 at, normal;
flat in vec4 own;
flat in vec2 burns;
flat in vec4 nightly;
in float open;
uniform float lit, under, wakes, turned;
out vec4 colour;
vec3 flame(vec3 p, vec3 n, vec3 own) {
  float side = (p.x - p.z) * 1.9, up = p.y * 2.1 - clock * 2.3, tongue = noise(vec2(side * 1.6 + 0.8 * noise(vec2(up, side)), up)), small = noise(vec2(side * 5.0, up * 2.6 + 4.0));
  float low = clamp((own.g / max(own.r, 1e-4) - 0.17) * 2.4, 0.0, 1.0), faced = abs(dot(n, normalize(eye - p))), heat = 0.18 + 0.42 * low + 0.5 * (tongue - 0.4) + 0.22 * (small - 0.5) + 0.34 * (faced - 0.45);
  return mix(mix(vec3(0.017, 0.0011, 0.0001), vec3(0.034, 0.0075, 0.0005), smoothstep(0.0, 0.42, heat)), vec3(0.037, 0.0235, 0.0052), smoothstep(0.38, 0.85, heat));
}
void main() {
  if (at.y < under) discard;
  vec3 n = normalize(gl_FrontFacing ? normal : -normal);
  if (burns.y > 1.5) {
    colour = toned(hazed(flame(at, n, own.rgb) * burns.x, at));
    return;
  }
  vec4 l = lampsAt(at, n);
  vec4 skin = lies.z > 0.0 ? paintOn(own.rgb) : vec4(own.rgb * (0.93 + 0.14 * noise(at.xz * 9.0 + at.y * 7.0)), 1.0);
  if (nightly.a > 0.5) skin.rgb *= grained(at, n, distance(at, eye), 46.0);
  vec3 c = surfaced(skin.rgb, own.a * skin.a, at, n, openSky(l.a, n) * shadeOf(open) * mix(0.5, 1.0, skin.a), l.rgb * lamps * mix(1.0, shadeOf(open), 0.75) * mix(0.35, 1.0, skin.a) + embered(at, n), sunned(at, n) * mix(1.0, shadeOf(open), 0.25));
  if (burns.x > 0.0) c += glowing(mix(own.rgb, nightly.rgb, turned) * (lies.z > 0.0 ? skin.a : 1.0), burns.x * (burns.y > 0.5 ? 1.0 : (min(lit, 1.0) + 1.6 * lit) * kindled(at))) + own.rgb * own.rgb * wakes;
  colour = toned(hazed(c, at));
}`,
};

export const room = {
  vert: town.vert,
  frag: `${air}${lit}${paint}
#define ROOMS 4
#define SMALL 10
in vec3 at, normal;
flat in vec4 own;
flat in vec2 burns;
flat in vec4 nightly;
in float open;
uniform int rooms;
uniform vec4 roomAt[ROOMS], roomSize[ROOMS], roomDoor[8], roomFire[ROOMS], roomLamp[ROOMS], roomPane[16], small[40], smallColour[40];
uniform vec3 burning;
uniform float turned;
out vec4 colour;
float falls(float d, float reach) { float r = d / reach; r = 1.0 / (1.0 + r * r); return r * r; }
vec3 warm(vec3 n, vec4 light, float reach, vec3 tint) {
  vec3 to = light.xyz - at;
  float d = length(to);
  return tint * (light.w * falls(d, reach) * clamp((dot(n, to / max(d, 1e-3)) + 0.35) / 1.35, 0.0, 1.0));
}
void main() {
  vec3 n = normalize(gl_FrontFacing ? normal : -normal), more = vec3(0.0), round_ = vec3(0.0);
  float sky = 0.35;
  for (int i = 0; i < rooms; i++) {
    vec3 d = at - roomAt[i].xyz;
    vec2 way = vec2(roomAt[i].w, roomSize[i].w);
    if (abs(dot(d.xz, way)) > roomSize[i].x + 0.3 || abs(d.z * way.x - d.x * way.y) > roomSize[i].z + 0.3 || d.y < -0.4 || d.y > roomSize[i].y + (bounces > 0.0 ? 0.5 : 0.0)) continue;
    sky = 0.025;
    for (int k = 0; k < 2; k++) {
      vec4 door = roomDoor[i * 2 + k];
      if (door.w < 0.5) break;
      vec3 to = door.xyz - at;
      float far = length(to), from = falls(far, 1.4);
      sky += (1.0 - sky) * from;
      more += skyLight(to / far) * (1.8 * from * clamp(dot(n, to / far), 0.0, 1.0));
    }
    for (int k = 0; k < 4; k++) {
      vec4 pane = roomPane[i * 4 + k];
      if (pane.w <= 0.0) break;
      vec3 to = pane.xyz - at;
      float far = length(to), from = falls(far, 1.4 * pane.w);
      sky += (1.0 - sky) * from;
      more += skyLight(to / far) * (1.8 * min(pane.w, 1.0) * from * clamp(dot(n, to / far), 0.0, 1.0));
    }
    more += warm(n, roomFire[i], 0.85, vec3(1.0, 0.52, 0.22)) + warm(n, roomLamp[i], 0.75, vec3(1.0, 0.7, 0.4));
    for (int k = 0; k < SMALL; k++) {
      vec4 l = small[i * SMALL + k];
      if (l.w <= 0.0) break;
      vec3 to = l.xyz - at;
      float d2 = dot(to, to), edge = clamp(1.0 - d2 * d2 / (l.w * l.w * l.w * l.w), 0.0, 1.0);
      round_ += smallColour[i * SMALL + k].rgb * (edge / (d2 + 1.2));
      more += smallColour[i * SMALL + k].rgb * (max(clamp(dot(n, to / sqrt(max(d2, 1e-4))) * 0.58 + 0.42, 0.0, 1.0), 0.24) * edge * edge / (d2 + 0.35));
    }
    break;
  }
  more += round_ * bounces * clamp(-n.y * 1.3 - 0.2, 0.0, 1.0);
  vec4 skin = lies.z > 0.0 ? paintOn(own.rgb) : vec4(own.rgb * (0.93 + 0.14 * noise(at.xz * 9.0 + at.y * 7.0)), 1.0);
  vec3 c = surfaced(skin.rgb, own.a * skin.a, at, n, sky * shadeOf(open) * mix(0.5, 1.0, skin.a), more * mix(1.0, shadeOf(open), 0.8) * mix(0.35, 1.0, skin.a), sunned(at, n));
  c += mix(own.rgb, nightly.rgb, turned) * (lies.z > 0.0 ? skin.a : 1.0) * burns.x * (burns.y > 0.5 ? 1.0 : burning.x);
  colour = toned(hazed(c, at));
}`,
};

export const shade = {
  vert: `
uniform mat4 seen;
uniform vec3 from;
layout(location=0) in uvec4 corner;
void main() { gl_Position = seen * vec4(from + vec3(corner.xyz) * 0.002, 1.0); }`,
  frag: `void main() {}`,
};

const heights = `
uniform highp sampler2D heights;
uniform vec4 grid;
uniform vec2 gridSize;
float heightOf(ivec2 k) { return texelFetch(heights, clamp(k, ivec2(0), ivec2(gridSize) - 1), 0).r; }
float heightAt(vec2 p) {
  vec2 u = (p - grid.xy) / grid.z;
  ivec2 k = ivec2(floor(u));
  vec2 f = u - vec2(k);
  float a = heightOf(k), b = heightOf(k + ivec2(1, 0)), c = heightOf(k + ivec2(0, 1)), d = heightOf(k + 1);
  return f.x >= f.y ? a + (b - a) * f.x + (d - b) * f.y : a + (d - c) * f.x + (c - a) * f.y;
}`;

export const ground = {
  vert: `${heights}${heaved}
uniform mat4 seen;
uniform vec3 patchAt;
layout(location=0) in vec3 place;
out vec3 at;
void main() {
  vec2 p = min(patchAt.xy + place.xy * patchAt.z, grid.xy + (gridSize - 1.0) * grid.z);
  at = vec3(p.x, heightAt(p) - place.z, p.y);
  gl_Position = seen * vec4(lifted(at), 1.0);
}`,
  frag: `${air}${lit}
uniform highp sampler2D slopes, colours;
uniform vec4 grid;
uniform vec2 gridSize;
uniform vec4 hole;
uniform float water, under, sunk;
in vec3 at;
out vec4 colour;
void main() {
  if (at.y < under) discard;
  if (at.x > hole.x && at.z > hole.y && at.x < hole.z && at.z < hole.w) discard;
  if (at.y < sunk) {
    vec3 plain = texture(colours, ((at.xz - grid.xy) / grid.z + 0.5) / gridSize).rgb;
    colour = toned(plain * plain * (skyMean + skyRise + sunLight * max(sunWay.y, 0.0)));
    return;
  }
  vec2 uv = ((at.xz - grid.xy) / grid.z + 0.5) / gridSize;
  vec2 s = clamp(texture(slopes, uv).rg, -3.0, 3.0);
  vec3 n = normalize(vec3(-s.x, 1.0, -s.y));
  vec4 own = texture(colours, uv);
  float far = length(at - eye), fine = noise(at.xz / 0.09), mid = noise(at.xz / 0.35), wide = noise(at.xz / 3.0);
  float grain = 1.0 + 0.14 * (wide - 0.5) + 0.16 * (mid - 0.5) + 0.12 * (fine - 0.5) * clamp(1.0 - far / 40.0, 0.0, 1.0);
  float bare = (1.0 - own.a) * clamp(1.0 - far / 14.0, 0.0, 1.0);
  if (bare > 0.0) {
    float seen = clamp(1.4 - length(fwidth(at.xz)) / 0.016, 0.0, 1.0), speck = mix(0.5, noise(mat2(0.8, 0.6, -0.6, 0.8) * at.xz / 0.013 + 5.0 * fine), seen), ripple = noise(vec2(at.x * 1.1 + at.z * 5.5 + 1.6 * mid, at.z * 0.7 - at.x * 0.5)), beside = noise(vec2((at.x + 0.05) * 1.1 + (at.z + 0.08) * 5.5 + 1.6 * mid, at.z * 0.7 - at.x * 0.5));
    grain *= 1.0 + bare * (0.2 * (speck - 0.5) * clamp(1.0 - far / 5.0, 0.0, 1.0) + 0.1 * (ripple - 0.5)) - bare * 0.35 * smoothstep(0.93, 0.98, noise(at.xz / 0.05 + 40.0));
    n = normalize(n + bare * clamp(sunWay.y * 5.0, 0.12, 1.0) * vec3((ripple - beside) * 0.07 + (fine - 0.5) * 0.08, 0.0, (ripple - beside) * 0.12 + (mid - 0.5) * 0.08));
  }
  own.rgb *= grain;
  own.rgb = pow(max(own.rgb, 0.0), vec3(2.2));
  vec4 l = lampsAt(at, n);
  float wet = clamp((water + 0.3 - at.y) * 4.0, 0.0, 1.0);
  vec3 c = surfaced(own.rgb * mix(1.0, 0.72, wet), mix(0.05, 0.5, wet), at, n, openSky(l.a, n), l.rgb * lamps, sunned(at, n));
  colour = toned(hazed(c, at));
}`,
};

export const holedGround = {
  vert: ground.vert,
  frag: ground.frag.replace('void main() {', 'uniform highp sampler2D holes;\nuniform vec3 holeAt;\nvoid main() {\n  if (texelFetch(holes, ivec2(floor((at.xz - holeAt.xy) / holeAt.z)), 0).r > 0.5) discard;'),
};

export const grass = {
  vert: `${heights}${heaved}
uniform mat4 seen;
uniform highp sampler2D colours;
uniform vec3 patchAt;
uniform vec3 eye;
uniform vec3 lush, dry;
uniform vec2 spread;
uniform float clock, water;
layout(location=0) in vec4 blade;
layout(location=1) in vec3 more;
out vec3 at, own;
void main() {
  vec2 p = patchAt.xy + blade.xy * patchAt.z;
  vec2 u = (p - grid.xy) / grid.z;
  vec4 c = texelFetch(colours, clamp(ivec2(u + 0.5), ivec2(0), ivec2(gridSize) - 1), 0);
  float far = distance(p, eye.xz), keep = c.a * smoothstep(spread.y, spread.y * 0.65, far) * step(spread.x, far + more.z * 1.5 - 0.75);
  float h = heightAt(p);
  if (blade.z > keep || h < water + 0.05) {
    gl_Position = vec4(2.0, 2.0, 2.0, 1.0);
    return;
  }
  float turn = blade.w * 6.2832, k = float(gl_VertexID % 3), tall = mix(0.09, 0.27, c.a) * (0.5 + 0.9 * more.x), wide = (0.006 + 0.006 * more.y) * max(1.0, far * 0.16);
  vec3 side = vec3(cos(turn), 0.0, sin(turn));
  vec2 lean = vec2(-side.z, side.x) * tall * (0.15 + 0.45 * more.z) + 0.02 * vec2(sin(clock * 1.7 + p.x), cos(clock * 1.3 + p.y));
  at = vec3(p.x, h - 0.01, p.y) + (k < 0.5 ? -side * wide : k < 1.5 ? side * wide : vec3(lean.x, tall, lean.y));
  own = pow(c.rgb, vec3(2.2)) * (k > 1.5 ? 1.55 : 1.0) * (0.85 + 0.4 * more.x);
  gl_Position = seen * vec4(lifted(at), 1.0);
}`,
  frag: `${air}${lit}
in vec3 at, own;
out vec4 colour;
void main() {
  vec3 n = vec3(0.0, 1.0, 0.0);
  vec4 l = lampsAt(at, n);
  colour = toned(hazed(surfaced(own, 0.1, at, n, openSky(l.a, n), l.rgb * lamps, sunned(at, n)), at));
}`,
};

export const sky = {
  vert: `
uniform mat4 back;
out vec3 way;
void main() {
  vec2 p = vec2(float((gl_VertexID << 1) & 2), float(gl_VertexID & 2)) * 2.0 - 1.0;
  way = back[0].xyz * p.x + back[1].xyz * p.y + back[3].xyz;
  gl_Position = vec4(p, 1.0, 1.0);
}`,
  frag: `${air}
in vec3 way;
out vec4 colour;
void main() {
  vec3 c = skyOf(normalize(way));
  colour = toned(c) + (hash(gl_FragCoord.xy) - 0.5) / 255.0;
}`,
};

export const shared = { air, heights, lit };

const Ripples = Array.from({ length: 7 }, (_, k) => {
  const turn = 0.7 + 2.17 * k, wide = 4.6 * 0.64 ** k, n = (v) => v.toFixed(7);
  return `  slope += rippled(p, vec2(${n(Math.cos(turn))}, ${n(Math.sin(turn))}), vec2(${n(k * 1.9)}, ${n(k * 2.4)}), ${n(6.2832 / wide)}, ${n(0.45 * Math.sqrt((9.8 * 6.2832) / wide))}, ${n(0.024 * 0.93 ** k)}, ${n(wide * 45)} * near - 0.06);`;
}).join('\n');

export const water = {
  vert: `
uniform mat4 seen;
uniform vec3 eye;
uniform float level;
out vec3 at;
layout(location=0) in vec2 place;
void main() {
  at = vec3(eye.x + place.x, level, eye.z + place.y);
  gl_Position = seen * vec4(at, 1.0);
  gl_Position.z = min(gl_Position.z, gl_Position.w * 0.99999);
}`,
  frag: `${air}${heights}${lit}
uniform sampler2D mirror;
uniform vec2 screen;
uniform vec3 shallow, deepest;
uniform float mirrors, clearTo, dries;
uniform vec4 dryAt;
uniform vec2 dryEnds;
uniform float dryHalf[33];
in vec3 at;
out vec4 colour;
vec2 rippled(vec2 p, vec2 way, vec2 salt, float each, float runs, float tall, float shown) {
  if (shown <= 0.0) return vec2(0.0);
  return way * (cos(dot(p, way) * each + 1.7 * sin(dot(p, vec2(-way.y, way.x)) * each / 2.3 + salt.x) + salt.y - clock * runs) * tall * min(shown, 1.0));
}
vec2 rippled(vec2 p, float far) {
  float near = 1.0 / max(far, 1.0);
  vec2 slope = vec2(0.0);
${Ripples}
  return slope;
}
bool dry(vec2 p) {
  vec2 off = p - dryAt.xy;
  float along = dot(off, dryAt.zw), k = (along - dryEnds.x) / (dryEnds.y - dryEnds.x) * 32.0;
  if (k <= 0.0 || k >= 32.0) return false;
  int i = int(k);
  return abs(off.x * dryAt.w - off.y * dryAt.z) < mix(dryHalf[i], dryHalf[i + 1], fract(k));
}
void main() {
  if (dries > 0.5 && dry(at.xz)) discard;
  vec3 to = at - eye;
  float far = length(to);
  vec2 slope = rippled(at.xz, far);
  vec3 n = normalize(vec3(-slope.x, 1.0, -slope.y)), ray = to / far;
  float deep = at.y - heightAt(at.xz);
  vec2 end = grid.xy + gridSize * grid.z;
  if (any(lessThan(at.xz, grid.xy)) || any(greaterThan(at.xz, end))) deep = 9.0;
  if (deep < 0.0) discard;
  vec3 flipped = reflect(ray, n);
  flipped.y = abs(flipped.y);
  float open_ = smoothstep(140.0, 700.0, far);
  vec3 glassy = normalize(vec3(ray.x + n.x * 0.12, abs(ray.y) + 0.002, ray.z + n.z * 0.12)), mirrored = airOf(flipped) + (sunSeen(flipped) + sunDisc(flipped).a * discTint) * (1.0 - open_) + starsOf(glassy, 1.5) * 0.9;
  float clears = 1.0;
  if (mirrors > 0.5) {
    vec2 uv = gl_FragCoord.xy / screen + vec2(n.x, n.z) * vec2(0.35, 0.9) / (1.0 + far * 0.02);
    vec4 m = texture(mirror, clamp(uv, 0.002, 0.998));
    clears = 1.0 - m.a;
    mirrored = mix(mirrored, pow(m.rgb, vec3(2.2)), m.a);
  }
  float facing = clamp(dot(-ray, normalize(vec3(n.x * 0.4, 1.0, n.z * 0.4))), 0.0, 1.0), fresnel = 0.03 + 0.97 * pow(1.0 - facing, 5.0), sun = clamp(sunWay.y, 0.0, 1.0) * 0.6 + 0.25;
  vec3 body = mix(shallow, deepest, clamp(deep / clearTo, 0.0, 1.0)) * (sunLight * sun * 0.7 * mix(0.25, 1.0, ring(at, vec3(0.0, 1.0, 0.0))) + low * 0.5);
  float edge = clamp(deep / 0.1, 0.0, 1.0);
  vec3 c = mix(body, mirrored, clamp(fresnel * 1.15 + 0.1, 0.0, 1.0) * mix(0.6, 1.0, edge));
  c += (disc > 0.0 ? discTint * 0.9 * smoothstep(-0.03, 0.02, sunWay.y) : sunLight * 3.0) * pow(max(dot(flipped, sunWay), 0.0), 700.0) * clears * (1.0 - open_);
  if (open_ > 0.0) {
    vec2 toward = normalize(sunWay.xz + 1e-6), mine = normalize(ray.xz);
    float aside = acos(clamp(dot(toward, mine), -1.0, 1.0)) * 57.3, down = asin(clamp(-ray.y, 0.0, 1.0)) * 57.3, glints = 0.35 + 0.95 * smoothstep(0.45, 0.8, noise(vec2(dot(at.xz, vec2(-toward.y, toward.x)) / (6.0 + far * 0.012), dot(at.xz, toward) / (3.0 + far * 0.05) - clock * 0.4)));
    c += (disc > 0.0 ? discTint : sunLight) * smoothstep(-0.03, 0.02, sunWay.y) * open_ * clears * glints * exp(-pow(aside / (1.4 + down * 0.5), 2.0)) * exp(-down / 7.0) * 0.9;
  }
  colour = toned(hazed(c, at));
  colour.a = mix(0.72, 1.0, clamp(deep / 0.5, 0.0, 1.0));
}`,
};

export const brook = {
  vert: `
uniform mat4 seen;
layout(location=0) in vec4 place;
layout(location=1) in vec4 told;
out vec3 at;
out vec4 way;
void main() {
  at = place.xyz;
  way = vec4(place.w, told.xyz);
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${air}
in vec3 at;
in vec4 way;
uniform vec3 body, stain;
uniform float shaded;
out vec4 colour;
void main() {
  float side = way.y, far = distance(at, eye), quick = 0.55 + 0.75 * way.z, s = way.x - clock * quick;
  float bank = 0.86 + 0.14 * noise(vec2(way.x * 1.3, side * 2.0 + 9.0)) - abs(side);
  if (bank < 0.0) discard;
  float fades = clamp(14.0 / max(far, 1.0), 0.0, 1.0);
  vec2 k = vec2(s * 1.6 + 0.8 * noise(vec2(way.x * 0.7, side * 3.0)), side * 5.0 + 0.6 * sin(way.x * 0.9));
  float a = noise(k), b = noise(k + vec2(0.18, 0.0)), c = noise(k + vec2(0.0, 0.18)), fine = noise(k * vec2(2.7, 1.9) + 5.0);
  vec3 n = normalize(vec3((a - b) * 1.5 * fades, 1.0, (a - c) * 1.5 * fades)), ray = (at - eye) / far, flipped = reflect(ray, n);
  flipped.y = mix(0.65, abs(flipped.y), shaded);
  float facing = clamp(dot(-ray, n), 0.0, 1.0), fresnel = 0.05 + 0.95 * pow(1.0 - facing, 4.0);
  vec3 own = mix(body, stain, way.w * (0.45 + 0.4 * noise(vec2(s * 0.5, side * 2.5)))) * (0.8 + 0.3 * a);
  vec3 lit = own * (skyLight(vec3(0.0, 1.0, 0.0)) + sunLight * clamp(sunWay.y, 0.0, 1.0) * 0.6);
  lit = mix(lit, airOf(flipped) * shaded, clamp(fresnel, 0.0, 0.85));
  lit += shaded * shaded * sunLight * pow(max(dot(flipped, sunWay), 0.0), 220.0) * 1.6;
  float foam = smoothstep(0.62, 0.86, a * 0.6 + fine * 0.5) * (0.25 + 0.75 * way.z) + smoothstep(0.14, 0.02, bank) * smoothstep(0.35, 0.7, fine);
  lit = mix(lit, vec3(0.86) * (skyLight(vec3(0.0, 1.0, 0.0)) + sunLight * 0.45), clamp(foam, 0.0, 1.0) * 0.6);
  colour = toned(hazed(lit, at));
  colour.a = clamp(bank / 0.12, 0.0, 1.0) * 0.94;
}`,
};

export const halo = {
  vert: `${heaved}
uniform mat4 seen;
uniform vec3 eye;
uniform vec2 shape;
uniform float lit;
layout(location=0) in vec4 lamp;
layout(location=1) in vec3 tint;
out vec2 uv;
out vec3 own;
void main() {
  uv = vec2(float(gl_VertexID & 1), float(gl_VertexID >> 1)) * 2.0 - 1.0;
  vec3 to = normalize(eye - lamp.xyz);
  float far = distance(eye, lamp.xyz), round = lamp.w * 1.6 + 0.22 + far * 0.006;
  gl_Position = seen * vec4(lifted(lamp.xyz + to * min(lamp.w * 0.6 + 0.2, far * 0.5)), 1.0);
  gl_Position.xy += uv * shape * round;
  own = tint * lit * (0.10 + 0.05 * clamp(far / 60.0, 0.0, 1.0)) * smoothstep(0.6, 2.2, far);
}`,
  frag: `
in vec2 uv;
in vec3 own;
out vec4 colour;
void main() {
  float d = length(uv);
  if (d > 1.0) discard;
  colour = vec4(own * (exp(-d * d * 5.0) - 0.0067), 0.0);
}`,
};

export const smoke = {
  vert: `
uniform mat4 seen;
uniform vec3 across, upward;
uniform vec2 smokeWay;
uniform float clock;
layout(location=0) in vec4 foot;
layout(location=1) in vec4 form;
layout(location=2) in vec3 puff;
out vec2 uv;
out vec3 at;
out vec4 own;
out float salt;
void main() {
  float slow = 2.6 / (form.x + 6.0), t = fract(puff.x + clock * slow * 0.16), up = t * form.x, spread = 0.75 + 2.1 * t;
  uv = vec2(float(gl_VertexID & 1), float(gl_VertexID >> 1)) * 2.0 - 1.0;
  float round = foot.w * spread * (0.85 + 0.5 * puff.y);
  vec3 middle = foot.xyz + vec3(smokeWay.x * form.y * up * (0.35 + 0.65 * t), up, smokeWay.y * form.y * up * t) + foot.w * 0.45 * spread * vec3(sin(puff.y * 40.0), 0.6 * sin(puff.z * 33.0), cos(puff.z * 40.0));
  at = middle + (across * uv.x + upward * uv.y) * round;
  own = vec4(form.z, form.w * exp(-up / (foot.w * 3.2)), smoothstep(0.0, 0.05, t) * pow(1.0 - t, 1.2), foot.w > 5.0 ? 0.62 : 0.8);
  salt = puff.z * 37.0 + puff.y * 11.0;
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${air}
in vec2 uv;
in vec3 at;
in vec4 own;
in float salt;
out vec4 colour;
void main() {
  float d = dot(uv, uv);
  if (d > 1.0 || (1.0 - d) * own.z * own.w < 0.002) discard;
  float torn = fbm(uv * 1.7 + salt + vec2(0.0, -clock * 0.05)), thick = (1.0 - d) * smoothstep(0.3, 0.6, torn + 0.25 * (1.0 - d));
  if (thick * own.z * own.w < 0.002) discard;
  vec3 bulge = normalize(uv.x * cross(vec3(0.0, 1.0, 0.0), normalize(at - eye)) + vec3(0.0, uv.y, 0.0) - 0.7 * normalize(at - eye));
  vec3 c = mix(vec3(0.34), vec3(0.72), own.x) * (skyLight(bulge) * 0.75 + sunLight * (0.12 + 0.34 * clamp(dot(bulge, sunWay) * 0.6 + 0.4, 0.0, 1.0))) + vec3(1.0, 0.28, 0.06) * own.y * 0.9 * (1.2 - 0.6 * uv.y);
  colour = toned(hazed(c, at));
  colour.a = thick * own.z * own.w;
}`,
};

const boned = `
uniform mat4 seen;
uniform highp sampler2D bones;
uniform float grain, seatGrain;
uniform vec3 neck;
layout(location=0) in ivec4 corner;
layout(location=1) in vec4 facing;
layout(location=2) in ivec4 seat;
layout(location=3) in uvec4 hung;
layout(location=4) in vec4 one;
mat3x4 bone(uint b) {
  int x = int(b) * 3, y = int(one.x);
  return mat3x4(texelFetch(bones, ivec2(x, y), 0), texelFetch(bones, ivec2(x + 1, y), 0), texelFetch(bones, ivec2(x + 2, y), 0));
}
bool shown() {
  int thing = int(hung.x), held = int(one.z);
  return thing == 0 || thing == 254 || (thing == 255 ? mod(one.w, 2.0) > 0.5 : thing == held % 16 || thing == held / 16);
}
vec4 laid(out vec3 normal) {
  mat3x4 m = bone(hung.y) * (float(hung.w) / 255.0) + bone(hung.z) * (1.0 - float(hung.w) / 255.0);
  vec3 p = vec3(corner.xyz) / grain + vec3(seat.xyz) / seatGrain * (hung.x == 254u ? mod(one.w, 2.0) : one.y);
  p.y -= 0.013 * max(0.0, -facing.w) * floor(mod(one.w, 64.0) / 2.0) / 15.0;
  if (one.w > 127.5 && (hung.w > 127u ? hung.y : hung.z) > 20u) p = neck;
  normal = vec4(facing.xyz, 0.0) * m;
  return vec4(vec4(p, 1.0) * m, 1.0);
}`;

export const person = {
  vert: `${boned}${heaved}
uniform highp sampler2D colours;
uniform float lid;
out vec3 at, normal, own;
void main() {
  if (!shown()) {
    gl_Position = vec4(2.0, 2.0, 2.0, 1.0);
    return;
  }
  vec4 p = laid(normal);
  at = p.xyz;
  bool shut = facing.w > 0.5 && mod(one.w, 128.0) > 63.5;
  own = pow(texelFetch(colours, ivec2(shut ? int(lid) : int(corner.w), int(one.x)), 0).rgb, vec3(2.2)) * (shut ? 0.82 : 1.0);
  gl_Position = seen * vec4(lifted(at), 1.0);
}`,
  frag: `${air}${lit}
in vec3 at, normal, own;
uniform float under;
out vec4 colour;
void main() {
  if (at.y < under) discard;
  vec3 n = normalize(normal);
  vec4 l = lampsAt(at, n);
  vec3 c = surfaced(own, 0.16, at, n, openSky(l.a, n), l.rgb * lamps, sunned(at, n));
  colour = toned(hazed(c, at));
}`,
};

export const personBurning = {
  vert: person.vert.replace('out vec3 at, normal, own;', 'out vec3 at, normal, own;\nout float burns;').replace('  gl_Position = seen *', '  burns = shut ? 0.0 : step(8.5, texelFetch(colours, ivec2(int(corner.w), int(one.x)), 0).a * 255.0);\n  gl_Position = seen *'),
  frag: person.frag.replace('in vec3 at, normal, own;', 'in vec3 at, normal, own;\nin float burns;').replace('  colour = toned', '  c = mix(c, own * 1.15, burns);\n  colour = toned'),
};

export const personShade = {
  vert: `${boned}
void main() {
  vec3 n;
  gl_Position = shown() ? seen * laid(n) : vec4(2.0, 2.0, 2.0, 1.0);
}`,
  frag: `void main() {}`,
};

export const foot = {
  vert: `${heaved}
uniform mat4 seen;
layout(location=0) in vec4 one;
out vec2 uv;
void main() {
  uv = vec2(float(gl_VertexID & 1), float(gl_VertexID >> 1)) * 2.0 - 1.0;
  gl_Position = seen * vec4(lifted(vec3(one.x + uv.x * one.w, one.y + 0.022, one.z + uv.y * one.w)), 1.0);
}`,
  frag: `
in vec2 uv;
out vec4 colour;
void main() {
  float d = 1.0 - min(1.0, dot(uv, uv));
  colour = vec4(vec3(1.0 - 0.5 * d * d), 1.0);
}`,
};

export const bird = {
  vert: `
uniform mat4 seen;
uniform float beats, share, risen, rises;
layout(location=0) in vec4 round;
layout(location=1) in vec4 own;
out vec3 at;
out float pale;
const vec3 shape[12] = vec3[12](vec3(0.0, 0.0, 0.5), vec3(0.07, 0.0, 0.0), vec3(-0.07, 0.0, 0.0), vec3(0.07, 0.0, 0.0), vec3(0.0, 0.0, -0.5), vec3(-0.07, 0.0, 0.0), vec3(0.05, 0.0, 0.18), vec3(1.0, 1.0, -0.12), vec3(0.05, 0.0, -0.14), vec3(-0.05, 0.0, 0.18), vec3(-1.0, 1.0, -0.12), vec3(-0.05, 0.0, -0.14));
void main() {
  float a = own.x + beats * own.y, wide = round.w * mix(1.0, 0.25 + 0.75 * risen, rises);
  vec3 middle = round.xyz + vec3(sin(a) * wide, rises * risen * (6.0 + 22.0 * own.w) + 1.5 * sin(beats * 0.4 + own.w * 20.0), cos(a) * wide * 0.8);
  vec3 ahead = normalize(vec3(cos(a), 0.0, -sin(a) * 0.8)) * sign(own.y), side = vec3(ahead.z, 0.0, -ahead.x);
  float glides = smoothstep(0.1, 0.5, sin(beats * 0.5 + own.w * 30.0)) * (1.0 - rises), flap = sin(beats * (9.0 + 3.0 * own.w) + own.w * 40.0) * (1.0 - 0.85 * glides) + 0.15;
  vec3 s = shape[gl_VertexID] * own.z * share;
  at = middle + side * s.x * (1.0 - 0.2 * abs(flap)) + ahead * s.z + vec3(0.0, s.y * flap * 0.6, 0.0);
  pale = shape[gl_VertexID].y;
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${air}
in vec3 at;
in float pale;
out vec4 colour;
void main() {
  vec3 own = mix(vec3(0.72, 0.7, 0.66), vec3(0.16, 0.16, 0.18), smoothstep(0.75, 1.0, pale));
  colour = toned(hazed(own * (skyLight(vec3(0.0, 0.4, 0.0)) + sunLight * 0.35), at));
}`,
};

export const risen = {
  vert: `
uniform mat4 seen;
uniform vec3 eye;
uniform float since, share, quick, small;
layout(location=0) in vec4 from;
layout(location=1) in vec4 own;
out vec2 uv;
out float bright;
void main() {
  uv = vec2(float(gl_VertexID & 1), float(gl_VertexID >> 1)) * 2.0 - 1.0;
  float t = max(0.0, since - own.x * 14.0), up = t * quick * from.w;
  vec3 p = from.xyz + vec3(sin(t * 0.5 + own.y * 20.0) * 0.8 + up * 0.08, up, cos(t * 0.4 + own.z * 20.0) * 0.8), to = normalize(eye - p), across = normalize(cross(vec3(0.0, 1.0, 0.0), to)), rise = cross(to, across);
  bright = share * smoothstep(0.0, 1.5, t) * (0.75 + 0.25 * sin(t * 7.0 + own.w * 30.0));
  gl_Position = seen * vec4(p + (across * uv.x + rise * uv.y) * 0.75 * small, 1.0);
}`,
  frag: `
in vec2 uv;
in float bright;
uniform vec3 tint;
out vec4 colour;
void main() {
  float d = length(uv);
  if (d > 1.0) discard;
  colour = vec4(tint * bright * (smoothstep(0.24, 0.16, d) * 0.9 + 0.4 * (exp(-d * d * 7.0) - 0.0009)), 0.0);
}`,
};

export const shine = {
  vert: `${heaved}
uniform mat4 seen;
uniform vec3 eye;
layout(location=0) in vec4 place;
out vec3 at;
out float pane;
void main() {
  pane = place.w;
  at = lifted(place.xyz);
  gl_Position = seen * vec4(at + normalize(eye - at) * min(0.03 + 0.0012 * distance(eye, at), 0.2), 1.0);
}`,
  frag: `${air}${lit}
in vec3 at;
in float pane;
uniform float lit;
uniform vec3 lampTint, paneTint;
out vec4 colour;
void main() {
  float much = smoothstep(0.12, 0.6, lit) * kindled(at);
  colour = toned(hazed(mix(lampTint, paneTint, pane) * (0.6 + 0.4 * much), at));
  colour.a = much;
}`,
};

export const vista = {
  vert: `
uniform mat4 seen;
uniform vec3 eye;
uniform float nearer;
layout(location=0) in vec3 place;
layout(location=1) in vec3 tint;
out vec3 at, own;
void main() {
  at = place;
  own = pow(tint, vec3(2.2));
  gl_Position = seen * vec4(eye + (place - eye) * nearer, 1.0);
}`,
  frag: `${air}${lit}
uniform float under;
in vec3 at, own;
out vec4 colour;
void main() {
  if (at.y < under) discard;
  vec3 n = normalize(cross(dFdx(at), dFdy(at))), to = eye - at;
  if (dot(n, to) < 0.0) n = -n;
  float grain = 0.84 + 0.22 * noise(at.xz / 5.0 + at.y / 4.0) + 0.1 * noise(vec2(at.x + at.z, at.y) * 1.3);
  vec3 own_n = n;
  float off = distance(at, eye), rough_ = grained(at * 0.3, own_n, off, 520.0);
  n = normalize(mix(n, own_n, 0.45));
  grain *= mix(1.0, rough_, 0.8) * (off < 40.0 ? grained(at, n, off, 40.0) : 1.0);
  colour = toned(hazed(surfaced(own * grain, 0.05, at, n, 0.9, embered(at, n), ring(at, n)), at));
}`,
};

export const vistaAloft = {
  vert: vista.vert,
  frag: vista.frag.replace('colour = toned(', 'float sunk = smoothstep(-450.0, -740.0, at.y + 60.0 * noise(at.xz / 90.0));\n  colour = toned(mix(').replace(', at));\n}', ', at), (skyLight(vec3(0.0, 1.0, 0.0)) * 0.85 + sunLight * 0.3) * 0.9, sunk));\n}'),
};

export const cast = {
  vert: `
uniform mat4 seen;
layout(location=0) in vec3 place;
void main() { gl_Position = seen * vec4(place, 1.0); }`,
  frag: `void main() {}`,
};

export const fall = {
  vert: `
uniform mat4 seen;
layout(location=0) in vec3 place;
layout(location=1) in vec2 told;
out vec3 at;
out vec2 way;
void main() {
  at = place;
  way = told;
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${air}
uniform float tall;
in vec3 at;
in vec2 way;
out vec4 colour;
void main() {
  float down = way.y * tall, speed = 9.0 + 8.0 * way.y, run = down - clock * speed;
  float threads = noise(vec2(way.x * 7.0, run * 0.16)) * 0.6 + noise(vec2(way.x * 17.0 + 3.0, run * 0.4)) * 0.4;
  float much = smoothstep(1.0, 0.35, abs(way.x) + 0.35 * (1.0 - threads)) * (0.45 + 0.75 * threads), mist = smoothstep(0.86, 1.0, way.y) * 0.4;
  vec3 c = vec3(0.8, 0.86, 0.88) * (skyLight(vec3(0.0, 0.7, 0.0)) * 0.95 + sunLight * 0.12);
  colour = toned(hazed(c, at));
  colour.a = clamp(much + mist * (1.0 - abs(way.x)), 0.0, 0.92) * smoothstep(0.0, 0.03, way.y);
}`,
};

export const surf = {
  vert: `
uniform mat4 seen;
uniform float level;
layout(location=0) in vec4 place;
layout(location=1) in float ends;
out vec3 at, way;
void main() {
  float crest = 1.0 - place.z * place.z;
  at = vec3(place.x, level + 0.04 + 0.16 * crest, place.y);
  way = vec3(place.z, place.w, ends);
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${air}
in vec3 at, way;
out vec4 colour;
void main() {
  float comes = clock * 0.11 + 0.35 * noise(vec2(way.y * 0.05, 3.0)), beat = fract(comes), crest = mix(-0.7, 0.7, beat), off = way.x - crest;
  float torn = fbm(vec2(way.y * 0.55, way.x * 2.4 - clock * 0.25)), fine = noise(vec2(way.y * 3.1, way.x * 7.0 + clock * 0.6));
  float front = smoothstep(0.24, 0.0, abs(off)) * sin(beat * 3.1416), wash = smoothstep(0.75, 0.0, abs(way.x)) * 0.55;
  float much = clamp((front + wash) * smoothstep(0.28, 0.62, torn + 0.22 * fine + 0.2 * front), 0.0, 1.0) * way.z;
  if (much < 0.02) discard;
  vec3 c = vec3(0.86, 0.9, 0.9) * (skyLight(vec3(0.0, 1.0, 0.0)) + sunLight * (0.18 + 0.5 * clamp(sunWay.y, 0.0, 1.0)));
  colour = toned(hazed(c, at));
  colour.a = much * 0.92;
}`,
};

export const rope = {
  vert: `${heaved}
uniform mat4 seen;
layout(location=0) in vec4 place;
out vec3 at;
out float side;
void main() {
  at = place.xyz;
  side = place.w;
  gl_Position = seen * vec4(lifted(at), 1.0);
}`,
  frag: `${air}${lit}
in vec3 at;
in float side;
out vec4 colour;
void main() {
  vec3 n = normalize(vec3(0.0, 0.8, 0.0) + normalize(eye - at) * 0.6);
  vec4 l = lampsAt(at, n);
  vec3 own = vec3(0.42, 0.33, 0.2) * (1.0 - 0.45 * side * side) * (0.85 + 0.3 * sin((at.x + at.y + at.z) * 160.0 + side * 2.0));
  colour = toned(hazed(own * (skyLight(n) * openSky(l.a, n) + sunLight * 0.6 * sunned(at, n) + l.rgb * lamps), at));
}`,
};

const planted = `
uniform mat4 seen;
uniform float step_, tall, clock;
layout(location=0) in vec3 corner;
layout(location=1) in vec3 facing;
layout(location=2) in vec4 tint;
layout(location=3) in vec4 foot;
layout(location=4) in vec4 turn;
layout(location=5) in float deep;
layout(location=6) in float gloss;
vec3 turned_(vec3 v) {
  vec4 q = vec4(turn.xyz, sqrt(max(0.0, 1.0 - dot(turn.xyz, turn.xyz))));
  vec3 t = 2.0 * cross(q.xyz, v);
  return v + q.w * t + cross(q.xyz, t);
}
vec3 planted_() {
  vec3 p = foot.xyz + turned_((corner - 32768.0) * step_ * vec3(foot.w, turn.w, deep));
  float gust = 0.55 + 0.45 * sin(dot(foot.xz, vec2(0.071, 0.047)) - clock * 0.8), own = clock * (1.4 + 0.6 * fract(foot.x * 3.7)) + foot.x * 1.3 + foot.z;
  p.xz += tint.x * tall * turn.w * gust * vec2(0.05 + 0.045 * sin(own), 0.035 * cos(own * 0.83));
  return p;
}`;

export const flora = {
  vert: `${planted}
uniform float lies;
out vec3 at, normal, own;
out float shine, low_, salt;
void main() {
  at = planted_();
  normal = turned_(facing / vec3(foot.w, turn.w, deep));
  own = tint.yzw * tint.yzw * (0.88 + 0.24 * fract(foot.x * 7.31 + foot.z * 3.17));
  shine = gloss;
  salt = fract(foot.x * 1.7 + foot.z * 2.3);
  low_ = lies > 0.5 ? 1.0 : clamp(0.62 + ((corner.y - 32768.0) * step_ * turn.w) * 1.1, 0.62, 1.0);
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${air}${lit}
in vec3 at, normal, own;
in float shine, low_, salt;
uniform float under, lit, tall;
uniform vec4 glowing_, through_;
out vec4 colour;
void main() {
  if (at.y < under) discard;
  vec3 n = normalize(normal), to = normalize(eye - at);
  if (dot(n, to) < -0.12) n = -n;
  vec4 l = lampsAt(at, n);
  float sun_ = sunned(at + n * clamp(tall * 0.045 - 0.05, 0.0, 0.24), n) * (tall > 3.0 ? smoothstep(-0.02, 0.28, dot(n, sunWay)) : 1.0), through = clamp(-dot(n, sunWay), 0.0, 1.0) * 0.3 * (1.0 - shine);
  float grain = 0.92 + 0.16 * noise(at.xz * 7.0 + at.y * 5.0);
  vec3 base = own * grain * (glowing_.a >= 0.6 ? 0.62 : 1.0), c = surfaced(base, shine * 0.3, at, n, openSky(l.a, n) * low_, l.rgb * lamps, sun_);
  c += base * sunLight * through * sun_;
  if (through_.a > 0.0) c += through_.rgb * sunLight * clamp(-n.y, 0.0, 1.0) * clamp(sunWay.y + 0.25, 0.0, 1.0) * own * 1.25;
  float most = max(own.r, max(own.g, own.b)), pure = most > 0.0 ? 1.0 - min(own.r, min(own.g, own.b)) / most : 0.0;
  if (glowing_.a > 0.0) c += own * glowing_.rgb * glowing_.a * smoothstep(0.25, 0.7, pure) * clamp(lit, 0.0, 1.6) * (0.8 + 0.2 * sin(clock * 0.9 + salt * 40.0));
  colour = toned(hazed(c, at));
}`,
};

export const floraShade = {
  vert: `${planted}
void main() { gl_Position = seen * vec4(planted_(), 1.0); }`,
  frag: `void main() {}`,
};

export const heat = {
  vert: `
uniform mat4 seen;
uniform vec3 eye;
uniform float clock;
layout(location=0) in vec4 spot;
out vec2 uv, on;
out float much, salt;
void main() {
  uv = vec2(float(gl_VertexID & 1), float(gl_VertexID >> 1));
  vec3 to = eye - spot.xyz;
  float far = length(to.xz);
  vec3 across = normalize(vec3(to.z, 0.0, -to.x) + 1e-5);
  vec3 p = spot.xyz + across * (uv.x - 0.5) * spot.w * 2.0 + vec3(0.0, uv.y * spot.w * 0.85 - 0.1, 0.0);
  gl_Position = seen * vec4(p, 1.0);
  on = gl_Position.xy / gl_Position.w * 0.5 + 0.5;
  much = smoothstep(1.2, 4.0, far) * smoothstep(75.0, 30.0, far) / (1.0 + far * 0.045);
  salt = spot.x + spot.z;
}`,
  frag: `
precision highp float;
uniform sampler2D behind;
uniform vec2 screen;
uniform float clock;
in vec2 uv, on;
in float much, salt;
out vec4 colour;
float h_(vec2 p) { return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453); }
float n_(vec2 p) {
  vec2 i = floor(p), f = fract(p);
  f = f * f * (3.0 - 2.0 * f);
  return mix(mix(h_(i), h_(i + vec2(1, 0)), f.x), mix(h_(i + vec2(0, 1)), h_(i + vec2(1, 1)), f.x), f.y);
}
void main() {
  float edge = smoothstep(0.0, 0.3, uv.x) * smoothstep(1.0, 0.7, uv.x) * smoothstep(0.0, 0.12, uv.y) * smoothstep(1.0, 0.35, uv.y);
  vec2 q = vec2(uv.x * 7.0 + salt, uv.y * 4.0 - clock * 1.5), r = vec2(uv.x * 15.0 - salt, uv.y * 8.0 - clock * 2.6);
  vec2 off = (vec2(n_(q), n_(q + 31.7)) - 0.5) + 0.5 * (vec2(n_(r), n_(r + 17.3)) - 0.5);
  float strong = edge * much;
  if (strong < 0.01) discard;
  vec3 c = texture(behind, clamp(gl_FragCoord.xy / screen + off * vec2(0.016, 0.022) * strong, 0.001, 0.999)).rgb;
  colour = vec4(c * (1.0 + 0.10 * strong * (off.y + 0.35)), min(1.0, strong * 3.0));
}`,
};

export const snail = {
  vert: `
uniform mat4 seen;
layout(location=0) in vec3 corner;
layout(location=1) in vec3 facing;
layout(location=2) in vec4 tint;
layout(location=3) in vec4 foot;
layout(location=4) in vec4 way;
uniform float clock;
out vec3 at, normal, own;
void main() {
  vec3 p = corner;
  if (tint.a > 0.5) p = mix(p, vec3(corner.x * 0.4, 0.2, 0.5), way.y * 0.92) + vec3(0.012 * sin(clock * 0.7 + foot.x * 9.0 + corner.x * 4.0), 0.0, 0.0) * (1.0 - way.y) * smoothstep(0.25, 0.5, corner.y);
  else if (corner.y < 0.25) p.z *= 1.0 - 0.16 * way.y + 0.03 * sin(clock * 1.1 + foot.z * 7.0);
  float s = sin(way.x), c = cos(way.x);
  at = foot.xyz + vec3(p.x * c + p.z * s, p.y, p.z * c - p.x * s) * foot.w;
  normal = vec3(facing.x * c + facing.z * s, facing.y, facing.z * c - facing.x * s);
  own = tint.rgb * (0.8 + 0.5 * fract(foot.x * 3.1 + foot.z * 1.7));
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${air}${lit}
in vec3 at, normal, own;
out vec4 colour;
void main() {
  vec3 n = normalize(normal);
  vec4 l = lampsAt(at, n);
  colour = toned(hazed(surfaced(own, 0.62, at, n, openSky(l.a, n), l.rgb * lamps, sunned(at, n)), at));
}`,
};

export const snailTrail = {
  vert: `
uniform mat4 seen;
layout(location=0) in vec3 corner;
layout(location=1) in vec2 told;
out vec3 at;
out vec2 uv;
void main() {
  at = corner;
  uv = told;
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${air}${lit}
in vec3 at;
in vec2 uv;
out vec4 colour;
void main() {
  float far = distance(at, eye), across = 1.0 - uv.x * uv.x;
  vec3 n = normalize(vec3(uv.x * 0.35 + 0.3 * (noise(at.xz * 45.0) - 0.5), 1.0, 0.3 * (noise(at.zx * 45.0 + 9.0) - 0.5))), ray = (at - eye) / far, flipped = reflect(ray, n);
  vec4 l = lampsAt(at, n);
  float sun_ = pow(max(dot(flipped, sunWay), 0.0), 26.0) * sunned(at, n), sheen = pow(1.0 - clamp(dot(-ray, n), 0.0, 1.0), 3.0);
  vec3 c = sunLight * sun_ * 1.6 + l.rgb * lamps * 0.9 + airOf(vec3(flipped.x, abs(flipped.y), flipped.z)) * (0.12 + sheen);
  colour = toned(c + 0.02);
  colour.a = across * uv.y * clamp(0.08 + 0.75 * max(c.r, max(c.g, c.b)), 0.0, 0.7) * smoothstep(20.0, 9.0, far);
}`,
};

export const motes = {
  vert: `
uniform mat4 seen;
uniform vec3 eye, across, upward, box;
uniform float clock, falls, size, blinks, floor_;
out vec2 uv;
out float bright;
float h_(float n) { return fract(sin(n * 78.233 + 1.7) * 43758.5453); }
void main() {
  float i = float(gl_InstanceID), a = h_(i), b = h_(i + 71.0), c = h_(i + 137.0), t = clock * (0.6 + 0.8 * c);
  uv = vec2(float(gl_VertexID & 1), float(gl_VertexID >> 1)) * 2.0 - 1.0;
  vec3 drift = vec3(sin(t * 0.23 + a * 40.0) * 0.6 + sin(t * 0.61 + b * 30.0) * 0.2, -falls * clock * (0.6 + 0.8 * a) + 0.25 * sin(t * 0.37 + c * 20.0), cos(t * 0.19 + b * 40.0) * 0.6), own = vec3(a, b, c) * box + drift;
  vec3 p = eye + mod(own - eye, box) - box * 0.5;
  float far = distance(p, eye), edge = smoothstep(0.5, 0.38, max(abs(p.x - eye.x) / box.x, max(abs(p.y - eye.y) / box.y, abs(p.z - eye.z) / box.z)));
  bright = edge * smoothstep(0.25, 1.0, far) * (blinks > 0.0 ? pow(max(0.0, sin(clock * (0.7 + 0.6 * a) + b * 50.0)), 6.0) : 0.55 + 0.45 * sin(t * 0.9 + a * 60.0));
  if (p.y < floor_) bright = 0.0;
  gl_Position = seen * vec4(p + (across * uv.x + upward * uv.y) * size * (0.6 + 0.8 * c) * (1.0 + far * 0.12) * 2.5, 1.0);
}`,
  frag: `
in vec2 uv;
in float bright;
uniform vec3 tint;
uniform float much;
out vec4 colour;
void main() {
  float d = length(uv);
  if (d > 1.0) discard;
  colour = vec4(tint * bright * much * (smoothstep(0.42, 0.2, d) * 0.7 + 0.35 * (1.0 - d) * (1.0 - d)), 0.0);
}`,
};

export const whale = {
  vert: `
uniform mat4 seen;
uniform vec3 at_, bent;
layout(location=0) in vec3 corner;
layout(location=1) in vec3 facing;
layout(location=2) in vec3 tint;
out vec3 at, normal, own;
void main() {
  float a = bent.y + bent.z * corner.z / 14.0, c = cos(a), s = sin(a);
  vec3 p = vec3(corner.x, corner.y * c + corner.z * s, corner.z * c - corner.y * s), n = vec3(facing.x, facing.y * c + facing.z * s, facing.z * c - facing.y * s);
  float t = sin(bent.x), k = cos(bent.x);
  at = at_ + vec3(p.x * k + p.z * t, p.y, p.z * k - p.x * t);
  normal = vec3(n.x * k + n.z * t, n.y, n.z * k - n.x * t);
  own = tint;
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${air}${lit}
in vec3 at, normal, own;
out vec4 colour;
void main() {
  vec3 n = normalize(gl_FrontFacing ? normal : normal);
  if (dot(n, eye - at) < 0.0) n = -n;
  colour = toned(hazed(surfaced(own * (0.8 + 0.5 * noise(at.xz * 2.0)), 0.72, at, n, 1.0, vec3(0.0), 1.0), at));
}`,
};

export const blow = {
  vert: `
uniform mat4 seen;
uniform vec3 across, upward, hole;
uniform float blown;
out vec2 uv;
out vec3 at;
out float much;
float h_(float n) { return fract(sin(n * 91.7 + 4.1) * 43758.5453); }
void main() {
  float i = float(gl_InstanceID), a = h_(i), b = h_(i + 33.0), c = h_(i + 67.0), t = max(0.0, blown - 0.5 * a);
  uv = vec2(float(gl_VertexID & 1), float(gl_VertexID >> 1)) * 2.0 - 1.0;
  float high = (4.4 + 2.4 * b) * (1.0 - exp(-t * 2.6)) - 0.5 * t * t * 0.35;
  vec3 p = hole + vec3((c - 0.5) * (0.4 + high * 0.3) + 0.55 * t, max(high, 0.0) * (0.25 + 0.75 * b), (a - 0.5) * (0.4 + high * 0.3));
  at = p + (across * uv.x + upward * uv.y) * (0.35 + 0.55 * t * (0.6 + 0.8 * c));
  much = smoothstep(0.0, 0.15, t) * exp(-t * 0.95) * step(0.5 * a, blown);
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${air}
in vec2 uv;
in vec3 at;
in float much;
out vec4 colour;
void main() {
  float d = dot(uv, uv);
  if (d > 1.0) discard;
  float thick = (1.0 - d) * smoothstep(0.15, 0.7, fbm(uv * 1.6 + at.xz) + 0.4 * (1.0 - d));
  colour = toned(hazed(vec3(0.86) * (skyLight(vec3(0.0, 1.0, 0.0)) + sunLight * 0.4), at));
  colour.a = thick * much * 0.62;
}`,
};

export const tern = {
  vert: `
uniform mat4 seen;
uniform float clock;
layout(location=0) in vec3 corner;
layout(location=1) in vec3 facing;
layout(location=2) in vec4 tint;
layout(location=3) in vec4 stands;
layout(location=4) in vec4 flies;
out vec3 at, normal, own;
void main() {
  vec3 p = corner, n = facing;
  if (tint.a > 0.5) {
    float out_ = abs(p.x), beat = sin(clock * (13.0 * flies.w) + flies.z) * flies.w;
    p.x *= flies.y;
    p.y += out_ * (0.12 + 0.75 * beat * smoothstep(0.0, 0.45, out_)) * flies.y;
    n = normalize(vec3(-sign(corner.x) * beat * 0.6, 1.0, 0.0));
    if (flies.y < 0.02) p = vec3(0.0, 0.12, 0.0);
  } else if (p.y < 0.06) p.y = mix(p.y, 0.07, flies.y);
  float r = flies.x, c = cos(r), s = sin(r);
  p = vec3(p.x * c - (p.y - 0.12) * s, p.x * s + (p.y - 0.12) * c + 0.12, p.z);
  n = vec3(n.x * c - n.y * s, n.x * s + n.y * c, n.z);
  float t = sin(stands.w), k = cos(stands.w);
  at = stands.xyz + vec3(p.x * k + p.z * t, p.y, p.z * k - p.x * t) * 1.12;
  normal = vec3(n.x * k + n.z * t, n.y, n.z * k - n.x * t);
  own = tint.rgb;
  gl_Position = seen * vec4(at, 1.0);
}`,
  frag: `${air}${lit}
in vec3 at, normal, own;
out vec4 colour;
void main() {
  vec3 n = normalize(normal);
  if (dot(n, eye - at) < 0.0) n = -n;
  colour = toned(hazed(surfaced(own, 0.15, at, n, 1.0, vec3(0.0), sunned(at, n)), at));
}`,
};
