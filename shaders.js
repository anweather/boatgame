// The programs of the page: rock, plants, sea, sky, falls, birds, rain. The light the sea throws up is Land/Shaders/SeaThrown.hlsl's sum, the falls and birds BlownFalls' and CliffBirds', said again in this language.
const Common = `#version 300 es
precision highp float;
precision highp sampler2DShadow;
uniform mat4 uView;
uniform vec3 uEye, uSun, uSunColour, uSkyUp, uSkyLow, uFog;
uniform float uTime, uHalf, uRain, uWet, uCloud;
`;
const Light = `
uniform sampler2DShadow uShadow;
uniform mat4 uShadowInto;
uniform sampler2D uBed;
float Hash(vec2 p) { vec3 q = fract(vec3(p.xyx) * 0.1031); q += dot(q, q.yzx + 33.33); return fract((q.x + q.y) * q.z); }
float Noise(vec2 p) { vec2 i = floor(p), f = fract(p); f = f * f * (3.0 - 2.0 * f); return mix(mix(Hash(i), Hash(i + vec2(1, 0)), f.x), mix(Hash(i + vec2(0, 1)), Hash(i + 1.0), f.x), f.y); }
float SunSeen(vec3 p, vec3 n) {
  vec4 at = uShadowInto * vec4(p + n * 0.9 + uSun * 0.5, 1.0);
  vec3 s = at.xyz * 0.5 + 0.5;
  vec2 e = min(s.xy, 1.0 - s.xy);
  float inside = step(0.0, min(e.x, e.y)) * step(s.z, 1.0), sum = 0.0;
  sum += texture(uShadow, s + vec3(0.0004, 0.0002, 0.0));
  sum += texture(uShadow, s + vec3(-0.0002, 0.0004, 0.0));
  sum += texture(uShadow, s + vec3(-0.0004, -0.0002, 0.0));
  sum += texture(uShadow, s + vec3(0.0002, -0.0004, 0.0));
  return mix(1.0, sum * 0.25, inside);
}
vec3 Aired(vec3 c, vec3 p) {
  float away = distance(p, uEye), low = exp(-max(p.y, 0.0) / 260.0);
  return mix(uFog, c, exp(-away * (0.00005 + 0.00011 * low + 0.0009 * uRain)));
}
vec3 Tone(vec3 c) { c = max(c, 0.0) * 0.5; c = c * (2.3 * c + 0.05) / (c * (2.1 * c + 0.55) + 0.12); return pow(c, vec3(1.0 / 2.2)); }
float RoofOf(float g) { return g > 200.0 ? 0.0 : g; }
float Net(vec2 at, float time) {
  at = mod(at, 6.2831853) - 250.0;
  vec2 i = at;
  float sum = 1.0;
  for (int k = 0; k < 4; k++) {
    float t = 23.0 + time * (k == 0 ? -1.25 : k == 1 ? -0.42 : k == 2 ? -0.13 : 0.09);
    i = at + vec2(cos(t - i.x) + sin(t + i.y), sin(t - i.y) + cos(t + i.x));
    sum += 1.0 / max(length(at * 0.005 / vec2(sin(i.x + t), cos(i.y + t))), 0.001);
  }
  float bright = abs(1.17 - pow(sum * 0.25, 1.4)), square = bright * bright;
  return min(square * square * bright / 0.268, 5.0);
}
float NetAt(vec2 at, float high, float pixel) {
  float wideStep = high < 26.0 ? 2.4 : 8.0;
  float far = Net(at * 1.4 / wideStep, uTime * 0.6);
  return mix(1.0, far, clamp(1.5 - 4.0 * pixel / wideStep, 0.0, 1.0) * clamp(abs(high - 26.0) * 0.25, 0.0, 1.0));
}
vec3 Thrown(vec3 p, vec3 n, float lies, float pixel) {
  float high = max(p.y, 0.0), low = max(uSun.y, 0.16), into = clamp(3.2 * lies - 0.5, 0.0, 1.0);
  float down = clamp(0.25 - n.y, 0.0, 1.0) * exp(-high / 120.0) * into;
  if (into <= 0.0 || down <= 0.0 && n.y > 0.5) return vec3(0.0);
  vec3 from = vec3(p.x + uSun.x / low * high, 0.4, p.z + uSun.z / low * high);
  float faces = clamp(0.3 + 0.8 * dot(n, normalize(vec3(uSun.x, -low, uSun.z))) + 0.35 * clamp(-n.y, 0.0, 1.0), 0.0, 1.0) * (1.0 + 1.9 * pow(1.0 - clamp(uSun.y, 0.0, 1.0), 4.0));
  float sunny = SunSeen(from, vec3(0.0, 1.0, 0.0)) * step(0.0, uSun.y);
  vec3 lit = uSunColour * mix(vec3(0.95, 0.95, 0.8), vec3(0.4, 1.05, 1.3), smoothstep(0.2, 0.6, uSun.y)) * (2.1 * faces * NetAt(from.xz, high, pixel) * exp(-high / 95.0) * into * sunny);
  return lit + uSkyUp * vec3(0.30, 0.86, 0.80) * (0.95 * down * (0.3 + 0.7 * NetAt(p.xz, high, pixel)));
}
`;
const Seen = `out vec4 oColour;\n`;
export const programs = {
  rock: [`${Common}
layout(location=0) in vec3 aAt; layout(location=1) in vec3 aWay; layout(location=2) in vec4 aLook;
uniform vec4 uBox;
out vec3 vAt, vWay; out vec4 vLook;
void main() { vAt = uBox.xyz + aAt * uBox.w; vWay = aWay; vLook = aLook; gl_Position = uView * vec4(vAt, 1.0); }`, `${Common}${Light}${Seen}
in vec3 vAt, vWay; in vec4 vLook;
void main() {
  vec3 p = vAt, n = normalize(vWay), toEye = uEye - p;
  float away = length(toEye), pixel = max(length(dFdx(p)), length(dFdy(p))), lies = vLook.a * vLook.a;
  float side = abs(n.z) > abs(n.x) ? p.x : p.z, steep = 1.0 - smoothstep(0.45, 0.8, abs(n.y));
  float fine = clamp(1.3 - pixel * 2.5, 0.0, 1.0), finer = clamp(1.3 - pixel * 14.0, 0.0, 1.0), broad = clamp(1.3 - pixel * 0.35, 0.0, 1.0);
  float bed = Noise(vec2(side * 0.03, p.y * 0.9 + 2.0 * Noise(vec2(side * 0.05, p.y * 0.1)))), thin = Noise(vec2(side * 0.09, p.y * 3.1)), grain = Noise(vec2(side, p.y) * 5.0 + p.zx) - 0.5, grit = Noise(p.xz * 6.0 + p.y * 4.0) - 0.5;
  float joint = smoothstep(0.06, 0.0, abs(Noise(vec2(side * 0.21, floor(p.y * 0.36) * 7.3)) - 0.5)) * steep * broad;
  vec3 stone = mix(vec3(0.40, 0.30, 0.19), vec3(0.56, 0.46, 0.32), vLook.g);
  stone *= 0.78 + 0.34 * bed * steep + 0.2 * (thin - 0.5) * steep * fine + 0.35 * grain * finer * steep + 0.4 * grit * finer * (1.0 - steep);
  stone = mix(stone, vec3(0.15, 0.12, 0.085), 0.28 * joint + 0.4 * vLook.r * steep) * 0.72;
  float soil = smoothstep(0.1, 0.2, vLook.b) * (1.0 - smoothstep(0.3, 0.4, vLook.b));
  vec3 turf = mix(vec3(0.05, 0.075, 0.022), vec3(0.12, 0.13, 0.045), Noise(p.xz * 0.35)) * (0.75 + 0.5 * mix(0.5, Noise(p.xz * 9.0), finer));
  stone = mix(stone, turf, soil * smoothstep(0.35, 0.6, n.y + 0.25 * (Noise(p.xz * 1.7) - 0.5)));
  float moss = smoothstep(0.55, 0.85, n.y) * smoothstep(20.0, 40.0, p.y) * (1.0 - soil) * smoothstep(0.25, 0.55, Noise(p.xz * 0.5) * 0.6 + Noise(p.xz * 2.3) * 0.4);
  stone = mix(stone, turf * 0.8, 0.85 * moss);
  float litter = smoothstep(0.6, 0.7, Noise(p.xz * 27.0 + 5.0 * Noise(p.xz * 5.0))) * smoothstep(0.35, 0.7, Noise(p.xz * 0.8)) * finer * max(moss, soil) * step(0.5, n.y);
  stone = mix(stone, mix(vec3(0.14, 0.085, 0.035), vec3(0.24, 0.17, 0.07), Noise(p.xz * 31.0)), 0.7 * litter);
  float weed = 1.0 - smoothstep(0.5, 1.3, p.y + 0.5 * Noise(vec2(side * 0.9, 3.0)));
  stone = mix(stone, mix(vec3(0.03, 0.045, 0.015), vec3(0.09, 0.075, 0.03), Noise(vec2(side * 3.0, p.y * 1.2))), weed * step(p.y, 3.0));
  float shells = smoothstep(0.62, 0.72, Noise(vec2(side, p.y) * 7.0)) * finer * step(p.y, 2.4) * step(1.0, p.y);
  stone = mix(stone, vec3(0.55, 0.52, 0.45), 0.7 * shells);
  float tide = smoothstep(0.3, 0.0, abs(p.y - 2.6 - 0.2 * Noise(vec2(side * 0.4, 1.0)))) * steep;
  stone = mix(stone, vec3(0.6, 0.57, 0.5), 0.5 * tide * step(0.35, lies));
  stone *= 1.0 - 0.45 * uWet * step(0.2, n.y) ;
  float sun = clamp(dot(n, uSun), 0.0, 1.0) * SunSeen(p, n);
  vec3 lit = uSunColour * sun + mix(uSkyLow, uSkyUp, 0.5 + 0.5 * n.y) * mix(0.27, 1.05, vLook.a) + Thrown(p, n, lies, pixel);
  oColour = vec4(Tone(Aired(stone * lit, p)), 1.0);
}`],
  plant: [`${Common}
layout(location=0) in vec3 aAt; layout(location=1) in vec4 aWay; layout(location=2) in vec4 aColour;
layout(location=3) in vec4 iFoot; layout(location=4) in vec4 iMore;
out vec3 vAt, vWay, vColour; out float vLeaf;
void main() {
  float c = cos(iMore.x), s = sin(iMore.x), lean = iMore.y, bent = lean * aAt.y * aAt.y;
  vec3 v = vec3(aAt.x * c + aAt.z * s - bent * 0.92, aAt.y * (1.0 - 0.35 * lean), aAt.z * c - aAt.x * s + bent * 0.39);
  v.xz += aAt.y * aAt.y * 0.018 * vec2(sin(uTime * 1.3 + iFoot.x * 0.3), cos(uTime * 1.1 + iFoot.z * 0.3)) * (1.0 + uRain);
  vAt = iFoot.xyz + v * iFoot.w;
  vWay = vec3(aWay.x * c + aWay.z * s, aWay.y, aWay.z * c - aWay.x * s);
  float p = iMore.z;
  vec3 tint = vec3(floor(p / 65536.0), mod(floor(p / 256.0), 256.0), mod(p, 256.0)) / 255.0;
  vColour = aColour.rgb * tint * tint * 4.0;
  vLeaf = aWay.w;
  gl_Position = uView * vec4(vAt, 1.0);
}`, `${Common}${Light}${Seen}
in vec3 vAt, vWay, vColour; in float vLeaf;
void main() {
  vec3 n = normalize(vWay), v = normalize(uEye - vAt);
  if (dot(n, v) < 0.0) n = -n;
  float seen = SunSeen(vAt, n), through = vLeaf * clamp(dot(-v, uSun), 0.0, 1.0);
  vec3 lit = uSunColour * seen * (clamp(dot(n, uSun) * 0.8 + 0.2 * vLeaf, 0.0, 1.0) + 0.5 * through) + mix(uSkyLow, uSkyUp, 0.5 + 0.5 * n.y) * 0.8;
  oColour = vec4(Tone(Aired(vColour * lit, vAt)), 1.0);
}`],
  loose: [`${Common}
layout(location=0) in vec3 aAt; layout(location=1) in vec4 aWay; layout(location=2) in vec4 aColour;
uniform mat4 uPlace;
out vec3 vAt, vWay, vColour; out float vLeaf;
void main() { vAt = (uPlace * vec4(aAt, 1.0)).xyz; vWay = mat3(uPlace) * aWay.xyz; vColour = aColour.rgb * aColour.rgb; vLeaf = aWay.w; gl_Position = uView * vec4(vAt, 1.0); }`, `${Common}${Light}${Seen}
in vec3 vAt, vWay, vColour; in float vLeaf;
void main() {
  vec3 n = normalize(vWay), v = normalize(uEye - vAt);
  if (dot(n, v) < 0.0) n = -n;
  float pixel = max(length(dFdx(vAt)), length(dFdy(vAt)));
  vec3 lit = uSunColour * SunSeen(vAt, n) * clamp(dot(n, uSun), 0.0, 1.0) + mix(uSkyLow, uSkyUp, 0.5 + 0.5 * n.y) * 0.7 + 0.5 * Thrown(vAt, n, 0.8, pixel);
  oColour = vec4(Tone(Aired(vColour * lit, vAt)), 1.0);
}`],
  cast: [`${Common}
layout(location=0) in vec3 aAt; layout(location=3) in vec4 iFoot;
uniform mat4 uShadowInto; uniform vec4 uBox; uniform float uTree;
void main() { vec3 p = uTree > 0.5 ? iFoot.xyz + aAt * iFoot.w : uBox.xyz + aAt * uBox.w; gl_Position = uShadowInto * vec4(p, 1.0); }`, `#version 300 es
precision mediump float; out vec4 oColour; void main() { oColour = vec4(1.0); }`],
  sea: [`${Common}
layout(location=0) in vec2 aAt;
uniform sampler2D uBed;
out vec3 vAt; out vec3 vSlope;
void main() {
  vec2 q = uEye.xz + aAt;
  vec2 bed = textureLod(uBed, q / (2.0 * uHalf) + 0.5, 0.0).rg * 255.0;
  bed.g = bed.g > 200.0 ? 0.0 : bed.g;
  float inside = step(max(abs(q.x), abs(q.y)), uHalf), calm = inside * smoothstep(0.0, 8.0, bed.g), much = mix(0.34, 0.14, calm) * (1.0 + 0.7 * uRain) * exp(-length(aAt) / 1500.0);
  float y = 0.0; vec2 slope = vec2(0.0);
  for (int k = 0; k < 5; k++) {
    float f = float(k), a = 0.6 + f * 1.9, wide = 46.0 / (1.0 + 0.85 * f), size = 1.0 / (1.0 + 0.9 * f);
    vec2 d = vec2(cos(a), sin(a)); float w = 6.2832 / wide, ph = dot(d, q) * w + uTime * sqrt(9.8 * w);
    y += size * sin(ph); slope += d * (w * size * cos(ph));
  }
  vAt = vec3(q.x, y * much, q.y); vSlope = vec3(slope * much, calm);
  gl_Position = uView * vec4(vAt, 1.0);
}`, `${Common}${Light}${Seen}
in vec3 vAt; in vec3 vSlope;
float Ringed(vec2 p) {
  float sum = 0.0;
  for (int k = 0; k < 3; k++) {
    float turned = 0.6 + 1.1 * float(k); mat2 way = mat2(cos(turned), -sin(turned), sin(turned), cos(turned));
    vec2 at = way * p * (1.7 + 0.8 * float(k)), cell = floor(at);
    float own = Hash(cell + 17.0 * float(k)), turn = uTime * (1.1 + own) + own * 7.0, life = fract(turn), round = floor(turn);
    vec2 mid = 0.5 + 0.5 * (vec2(Hash(cell + round), Hash(cell.yx + round + 3.0)) - 0.5);
    float struck = step(0.62, Hash(cell * 1.7 + round + 5.0)), wide = 0.08 + 0.17 * Hash(cell + round + 9.0);
    sum += struck * smoothstep(0.045, 0.0, abs(distance(fract(at), mid) - wide * life)) * (1.0 - life);
  }
  return sum;
}
vec3 Sky(vec3 d) { float up = clamp(d.y, 0.0, 1.0); return mix(uFog, uSkyUp * vec3(0.42, 0.62, 1.0), pow(up, 0.45)); }
void main() {
  vec3 p = vAt, toEye = uEye - p; float away = length(toEye); vec3 v = toEye / away;
  float pixel = max(length(dFdx(p.xz)), length(dFdy(p.xz)));
  vec2 bed = texture(uBed, p.xz / (2.0 * uHalf) + 0.5).rg * 255.0;
  float inside = step(max(abs(p.x), abs(p.z)), uHalf), deep = mix(34.0, max(34.0 - bed.r / 6.0, 0.0), inside) + p.y, roof = inside * RoofOf(bed.g);
  vec2 ripple = vec2(0.0);
  for (int k = 0; k < 4; k++) {
    float f = float(k), s = 0.22 * pow(2.3, f), much = clamp(1.4 - pixel * s * 1.6, 0.0, 1.0) * 0.085;
    vec2 at = p.xz * s + uTime * (0.35 + 0.2 * f) * vec2(cos(f * 2.1), sin(f * 2.1));
    ripple += much * vec2(Noise(at + 0.3) - Noise(at - 0.3), Noise(at.yx + 7.3) - Noise(at.yx + 6.7));
  }
  vec3 n = normalize(vec3(-vSlope.x - ripple.x * 1.6, 1.0, -vSlope.y - ripple.y * 1.6));
  float sun = SunSeen(p, vec3(0.0, 1.0, 0.0)), fresnel = 0.02 + 0.98 * pow(1.0 - clamp(dot(n, v), 0.0, 1.0), 5.0);
  vec3 mirror = reflect(-v, n); mirror.y = abs(mirror.y);
  float under = 0.0;
  for (int k = 1; k < 5; k++) {
    float far = 10.0 * float(k) * float(k); vec3 m = p + mirror * far;
    vec2 b = textureLod(uBed, m.xz / (2.0 * uHalf) + 0.5, 0.0).rg * 255.0;
    b.g = RoofOf(b.g);
    under = max(under, step(max(abs(m.x), abs(m.z)), uHalf) * step(0.5, b.g) * smoothstep(b.g - 26.0, b.g, m.y + 14.0));
  }
  vec3 rock = vec3(0.13, 0.14, 0.11) * (uSkyUp * 0.8 + uSunColour * 0.12);
  vec3 seen = mix(Sky(mirror), rock, under);
  vec3 clear = exp(-vec3(0.32, 0.062, 0.05) * deep * 1.5), light = uSunColour * (0.25 + 0.75 * sun) * max(uSun.y, 0.05) + uSkyUp * mix(1.0, 0.45, smoothstep(2.0, 20.0, roof));
  float nets = deep < 14.0 ? mix(1.0, Net(p.xz * 1.1 + ripple * 3.0, uTime * 0.7), clamp(1.4 - pixel * 3.0, 0.0, 1.0) * sun * 0.6) : 1.0;
  vec3 body = mix(vec3(0.008, 0.05, 0.085), vec3(0.42, 0.37, 0.27) * nets, clear) * light + vec3(0.0, 0.05, 0.05) * light * exp(-deep / 9.0);
  vec3 c = mix(body, seen, fresnel);
  c += uSunColour * sun * pow(max(dot(n, normalize(uSun + v)), 0.0), 420.0) * 5.0 * step(0.0, uSun.y) * (1.0 - uCloud);
  float edge = inside * (1.0 - smoothstep(0.15, 1.1, deep + 0.35 * sin(uTime * 0.8 + p.x * 0.2)));
  float foot = inside * step(0.5, roof) * (1.0 - smoothstep(1.0, 9.0, roof));
  float lace = smoothstep(0.45, 0.7, Noise(p.xz * 1.6 + uTime * 0.15) * 0.6 + Noise(p.xz * 4.0 - uTime * 0.2) * 0.4);
  c = mix(c, (uSkyUp * 0.8 + uSunColour * 0.7 * sun) * 0.8, clamp(edge + 0.55 * foot, 0.0, 1.0) * lace);
  float drops = uRain * smoothstep(22.0, 3.0, away) * (roof > 3.0 ? 0.0 : 1.0) * Ringed(p.xz);
  c += uSkyUp * 0.38 * drops;
  oColour = vec4(Tone(Aired(c, p)), 1.0);
}`],
  sky: [`${Common}
layout(location=0) in vec2 aAt; uniform mat4 uBack; out vec3 vWay;
void main() { vec4 f = uBack * vec4(aAt, 1.0, 1.0); vWay = f.xyz / f.w - uEye; gl_Position = vec4(aAt, 0.99999, 1.0); }`, `${Common}${Light}${Seen}
in vec3 vWay;
float Cloud(vec2 p) { return 0.5 * Noise(p) + 0.26 * Noise(p * 2.1 + 3.0) + 0.14 * Noise(p * 4.3 + 9.0) + 0.08 * Noise(p * 8.9) + 0.04 * Noise(p * 18.0); }
void main() {
  vec3 d = normalize(vWay); float up = clamp(d.y, 0.0, 1.0);
  vec3 c = mix(uFog, uSkyUp * vec3(0.42, 0.62, 1.0), pow(up, 0.45));
  float toSun = max(dot(d, uSun), 0.0);
  c += uSunColour * (0.12 * pow(toSun, 14.0) + 0.25 * pow(toSun, 120.0) + 30.0 * smoothstep(0.99990, 0.99996, toSun)) * step(-0.02, uSun.y) * (1.0 - uCloud);
  vec2 at = d.xz / (up + 0.11) * 1.5 + uTime * 0.0035;
  float much = Cloud(at), thick = smoothstep(mix(mix(0.54, 0.4, uRain), 0.18, uCloud), mix(0.8, 0.6, uCloud), much) * smoothstep(0.015, 0.14, up), lit = clamp(0.6 + 2.4 * (much - Cloud(at + uSun.xz * 0.12)), 0.0, 1.2);
  vec3 cloud = mix(uSkyUp * 0.62, uSkyUp * 0.55 + uSunColour * 0.55, lit) * mix(1.0, 0.55, uCloud);
  c = mix(c, cloud, thick * 0.92);
  oColour = vec4(Tone(c), 1.0);
}`],
  falls: [`${Common}
layout(location=0) in vec3 aAt; layout(location=1) in vec3 aOut; layout(location=2) in vec4 aCorner; layout(location=3) in vec4 aMore;
uniform vec3 uWind; uniform vec3 uRight, uUp;
out vec3 vAt; out vec4 vCorner; out vec2 vThick;
void main() {
  float still = aMore.w, age = aMore.x, asks = fract(aMore.z), kind = aCorner.z; vec3 wind = uWind * (1.0 - still), at = aAt;
  vec3 w = wind - aOut * (0.9 * min(0.0, dot(wind, aOut)));
  at += w * (age - (1.0 - exp(-0.3 * age)) / 0.3);
  float blows = length(wind.xz), holds = 22.0 + (kind < 0.5 ? aCorner.w : 0.0), left = 1.0 - clamp((blows * age - 0.3 * holds) / (0.7 * holds), 0.0, 1.0), runs = kind < 0.5 && aMore.z > 0.0 ? clamp((uWet - asks) * 5.0, 0.0, 1.0) : 1.0;
  vCorner = vec4(aCorner.xy, kind, aMore.y);
  if (kind < 0.5) {
    vec3 across = normalize(cross(vec3(0.0, 1.0, 0.0), uEye - at));
    at += across * (aCorner.x * (0.6 + 0.42 * age) * (1.0 - 0.78 * still) * (aMore.z >= 1.0 ? 0.4 : 1.0) * step(0.001, runs));
    vThick = vec2(left * runs * (1.0 - 0.25 * still), age);
  } else {
    float turn = uTime / aMore.z + aMore.y, life = fract(turn);
    at += vec3(wind.x, 0.0, wind.z) * (life * aMore.z * 0.75) * (kind > 1.5 ? 1.0 : 0.5) + vec3(0.0, (kind > 1.5 ? -2.2 : 1.6) * life * aMore.z * 0.5, 0.0);
    at += (uRight * aCorner.x + uUp * aCorner.y) * (aCorner.w * (0.5 + 1.1 * life));
    vThick = vec2(sin(3.1416 * life) * (kind > 1.5 ? 0.3 * clamp(blows * age / 22.0, 0.0, 1.0) : 0.45 * left), age);
    vCorner.w = aMore.y + 0.137 * floor(turn);
  }
  vAt = at; gl_Position = uView * vec4(at, 1.0);
}`, `${Common}${Light}${Seen}
in vec3 vAt; in vec4 vCorner; in vec2 vThick;
void main() {
  float thick;
  if (vCorner.z < 0.5) {
    float across = vCorner.x * (0.6 + 0.42 * vThick.y), run = vCorner.y - 7.0 * uTime;
    float strands = 0.5 * Noise(vec2(0.9 * across, 0.05 * run)) + 0.3 * Noise(vec2(2.3 * across + 5.0, 0.08 * run)) + 0.2 * Noise(vec2(5.1 * across, 0.17 * run));
    float parted = mix(0.12, 0.62, 1.0 - vThick.x * exp2(-0.12 * vThick.y));
    thick = 0.72 * smoothstep(parted, parted + 0.62, strands) * (1.0 - vCorner.x * vCorner.x) * mix(1.0, 0.75, clamp(0.3 * vThick.y, 0.0, 1.0)) * clamp(3.0 * vThick.x, 0.0, 1.0);
  } else {
    float puff = clamp(1.0 - length(vCorner.xy), 0.0, 1.0);
    thick = vThick.x * puff * puff * (3.0 - 2.0 * puff) * clamp(0.25 + 1.4 * Noise(1.9 * vCorner.xy + 61.0 * fract(7.31 * vCorner.w)), 0.0, 1.0);
  }
  vec3 lit = vec3(0.88, 0.92, 0.94) * (uSkyUp * 0.72 + uSunColour * 0.75 * SunSeen(vAt, vec3(0.0)));
  oColour = vec4(Tone(Aired(lit, vAt)), clamp(thick, 0.0, 1.0));
}`],
  birds: [`${Common}
layout(location=0) in vec3 aAt; layout(location=1) in vec3 aOut; layout(location=2) in vec2 aCorner; layout(location=3) in vec4 aRing;
out vec3 vAt; out float vShade;
void main() {
  vec3 along = vec3(-aOut.z, 0.0, aOut.x), at = aAt; float wide = aRing.x, phase = aRing.y, rounds = aRing.z, size = abs(aRing.w), clock = mod(uTime, 3600.0);
  float turn = 6.2832 * (phase + fract(rounds * (clock / 3600.0))), c = cos(turn), s = sin(turn);
  vec3 ahead = normalize((along * -s + aOut * (0.5 * c)) * sign(rounds)), right = vec3(ahead.z, 0.0, -ahead.x) * 0.77 + vec3(0.0, -0.64 * sign(rounds), 0.0);
  at += along * (wide * c) + aOut * (0.5 * wide * s) + vec3(0.0, 2.6 * sin(2.0 * turn + 6.2832 * phase), 0.0);
  float beats = 0.45 * 0.5 * sin((size < 0.6 ? 17.0 : 9.0) * clock + 40.0 * phase) * clamp(3.0 * sin(0.7 * clock + 90.0 * phase), 0.0, 1.0);
  at += (right * (0.5 * aCorner.x) + ahead * (0.42 * aCorner.y) + vec3(0.0, abs(aCorner.x) * beats, 0.0)) * size;
  vAt = at; vShade = size < 0.6 ? 0.06 : 0.8; gl_Position = uView * vec4(at, 1.0);
}`, `${Common}${Light}${Seen}
in vec3 vAt; in float vShade;
void main() { oColour = vec4(Tone(Aired(vShade * (uSkyUp * 0.8 + uSunColour * 0.4), vAt)), 1.0); }`],
  rain: [`${Common}
layout(location=0) in vec2 aAt; layout(location=1) in vec4 iAt;
uniform sampler2D uBed; uniform vec3 uFall;
out float vThin;
void main() {
  vec3 box = vec3(36.0, 26.0, 36.0), p = iAt.xyz * box + uFall * (uTime + iAt.w * 9.0);
  p = uEye + mod(p - uEye, box) - box * vec3(0.5, 0.42, 0.5);
  vec2 came = p.xz - uFall.xz / uFall.y * 60.0;
  float here = textureLod(uBed, p.xz / (2.0 * uHalf) + 0.5, 0.0).g * 255.0, there = textureLod(uBed, came / (2.0 * uHalf) + 0.5, 0.0).g * 255.0;
  float dry = here < 200.0 && there < 200.0 && here > p.y + 1.0 && there > p.y + 1.0 ? 1.0 : 0.0;
  vec3 across = normalize(cross(uFall, uEye - p)) * 0.007;
  p += uFall * (0.05 * aAt.y) + across * aAt.x;
  vThin = (1.0 - dry) * smoothstep(2.5, 5.0, distance(p, uEye)) * step(iAt.w, uRain) * step(0.0, p.y);
  gl_Position = vThin > 0.0 ? uView * vec4(p, 1.0) : vec4(2.0, 2.0, 2.0, 1.0);
}`, `${Common}${Seen}
in float vThin; void main() { oColour = vec4(pow(uSkyUp * 0.9 + uSunColour * 0.22, vec3(0.45)), 0.42 * vThin); }`],
};
