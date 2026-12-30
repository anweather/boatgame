// The castle town page's shaders (#1824): the ground and what it is laid with, the shapes in their stuffs, trees, water and sky, by three hours of the day, and a last pass that darkens corners.
const Head = `#version 300 es
precision highp float;
precision highp int;
precision highp sampler2D;
precision highp sampler2DShadow;
precision highp sampler3D;
`;
const Air = `
uniform vec3 eye, sun, sunColour, skyHigh, skyLow, glow, bounce;
uniform float late;
uniform sampler2DShadow shadeNear, shadeFar;
uniform mat4 shadeNearView, shadeFarView;
float grain(vec2 p) {
  uvec2 q = uvec2(ivec2(floor(p)) + 40000);
  uint h = q.x * 374761393u + q.y * 668265263u;
  h = (h ^ (h >> 13u)) * 1274126177u;
  return float((h ^ (h >> 16u)) & 65535u) / 65535.0;
}
float noise(vec2 p) {
  vec2 i = floor(p), f = p - i;
  f = f * f * (3.0 - 2.0 * f);
  return mix(mix(grain(i), grain(i + vec2(1.0, 0.0)), f.x), mix(grain(i + vec2(0.0, 1.0)), grain(i + vec2(1.0, 1.0)), f.x), f.y);
}
float cloudy(vec2 p) { return noise(p) * 0.55 + noise(p * 2.13 + 7.0) * 0.29 + noise(p * 4.41 + 19.0) * 0.16; }
vec3 skyAt(vec3 d) {
  float up = clamp(d.y, 0.0, 1.0), low = pow(1.0 - up, 4.0), near = max(dot(d, sun), 0.0);
  float side = 0.5 + 0.5 * dot(normalize(d.xz + 1e-4), normalize(sun.xz));
  vec3 c = mix(skyHigh, mix(skyLow, glow, side * side * side * late), low);
  return c + sunColour * (0.05 * pow(near, 8.0) + 0.10 * pow(near, 80.0));
}
vec3 hazed(vec3 c, vec3 at) {
  vec3 way = at - eye;
  float far = length(way), much = 1.0 - exp(-far * 0.00021);
  return mix(c, skyAt(vec3(way.x, 0.04 * far, way.z) / max(far, 0.001)), much);
}
vec3 toned(vec3 c) {
  c = max(c, vec3(0.0));
  c = c * (2.51 * c + 0.03) / (c * (2.43 * c + 0.59) + 0.14);
  return sqrt(clamp(c, 0.0, 1.0));
}
float seenIn(sampler2DShadow of, vec3 q, float dot_, float less) {
  float lit = 0.0;
  for (int k = 0; k < 9; k++) {
    vec2 o = vec2(float(k % 3) - 1.0, float(k / 3) - 1.0) * dot_;
    lit += textureLod(of, vec3(q.xy + o, q.z - less), 0.0);
  }
  return lit / 9.0;
}
float sunlit(vec3 p, vec3 n) {
  float lean = 1.0 - max(dot(n, sun), 0.0);
  vec4 a = shadeNearView * vec4(p + n * (0.05 + 0.10 * lean), 1.0), b = shadeFarView * vec4(p + n * (0.3 + 0.6 * lean), 1.0);
  vec3 s = a.xyz * 0.5 + 0.5, t = b.xyz * 0.5 + 0.5;
  vec2 e = abs(a.xy), f = abs(b.xy);
  float near = seenIn(shadeNear, s, 0.6 / 2048.0, 0.0004), far = seenIn(shadeFar, t, 0.7 / 4096.0, 0.0007);
  float inNear = 1.0 - smoothstep(0.86, 0.97, max(e.x, e.y)), inFar = 1.0 - smoothstep(0.9, 0.98, max(f.x, f.y));
  return mix(mix(1.0, far, inFar), near, inNear);
}
uniform vec4 lamps[16];
vec3 lamped(vec3 p, vec3 n) {
  if (late < 0.1) return vec3(0.0);
  float sum = 0.0;
  for (int k = 0; k < 16; k++) {
    vec3 d = lamps[k].xyz - p;
    float l = dot(d, d), edge = max(0.0, 1.0 - l / 170.0);
    sum += lamps[k].w * edge * edge * (0.3 + 0.7 * max(dot(n, d) / sqrt(l + 0.01), 0.0)) / (0.5 + 0.55 * l);
  }
  return vec3(1.0, 0.52, 0.2) * min(sum * 5.5, 3.2) * late;
}
uniform sampler3D roomDay, roomNight, roomWay;
uniform vec4 roomLow, roomSize;
uniform float byDay, roomNightly;
vec4 inRoom(vec3 p, vec3 n, float lit, float shut) {
  if (roomLow.w < 0.5) return vec4(0.0);
  vec3 q = (vec3(p.x, p.y, -p.z) + vec3(n.x, n.y, -n.z) * 0.3 - roomLow.xyz) / roomSize.xyz;
  if (any(lessThan(q, vec3(0.0))) || any(greaterThan(q, vec3(1.0)))) return vec4(0.0);
  vec4 w = texture(roomWay, q), l = mix(texture(roomNight, q), texture(roomDay, q), byDay);
  l *= l;
  vec3 way = w.xyz * 2.0 - 1.0;
  float sure = length(way);
  way = vec3(way.x, way.y, -way.z) / max(sure, 0.001);
  float turned = mix(1.0, 0.30 + 1.15 * max(dot(n, way), 0.0), clamp(sure, 0.0, 1.0) * 0.75);
  vec3 sky = mix(skyLow, vec3(dot(skyLow, vec3(0.33))), 0.35) * roomSize.w * pow(l.a, 0.80) * (0.94 + 0.10 * n.y);
  vec3 c = sky + mix(vec3(dot(l.rgb, vec3(0.4, 0.4, 0.2))), l.rgb, 0.80) * 6.0 * turned * roomNightly + sunColour * max(dot(n, sun), 0.0) * lit * 1.3 + vec3(0.020, 0.017, 0.015) * mix(0.7, 2.6, byDay);
  return vec4(c, shut * smoothstep(0.2, 0.7, w.a));
}
vec3 light(vec3 n, float lit) {
  float up = n.y * 0.5 + 0.5;
  return sunColour * max(dot(n, sun), 0.0) * lit + mix(bounce, mix(skyLow, skyHigh, 0.45) * 1.05, up);
}
`;
const Laying = `
float gapOf(vec2 g, vec2 size) { return min(min(g.x, 1.0 - g.x) * size.x, min(g.y, 1.0 - g.y) * size.y); }
vec3 coursed(vec2 uv, vec2 size, float shift, float fine, out float gap) {
  float row = floor(uv.y / size.y), a = uv.x / size.x + shift * mod(row, 2.0) + 0.37 * grain(vec2(row, 3.0));
  vec2 g = vec2(fract(a), fract(uv.y / size.y)), cell = vec2(floor(a), row);
  gap = mix(1.0, smoothstep(0.0, size.y * 0.07, gapOf(g, size)), fine);
  return vec3(grain(cell), grain(cell + 41.0), gap);
}
vec4 stones(vec2 uv, float size) {
  vec2 g = uv / size, i = floor(g), f = g - i;
  float one = 9.0, two = 9.0, which = 0.0;
  for (int y = -1; y <= 1; y++)
    for (int x = -1; x <= 1; x++) {
      vec2 o = vec2(float(x), float(y)), q = o + 0.12 + 0.76 * vec2(grain(i + o), grain(i + o + 71.0)) - f;
      float d = max(abs(q.x) * 0.9 + abs(q.y) * 0.35, abs(q.y) * 1.15);
      if (d < one) { two = one; one = d; which = grain(i + o + 13.0); }
      else if (d < two) two = d;
    }
  return vec4(which, two - one, one, 0.0);
}
`;
const Heights = `
uniform sampler2D heights, before;
uniform vec4 heightsAt;
uniform vec2 heightsWide;
uniform float grown;
float tall(ivec2 c) {
  c = clamp(c, ivec2(0), ivec2(heightsWide) - 1);
  return mix(texelFetch(before, c, 0).r, texelFetch(heights, c, 0).r, grown);
}
float highAt(vec2 p) {
  vec2 g = (p - heightsAt.xy) / heightsAt.z, f = fract(g);
  ivec2 c = ivec2(floor(g));
  return mix(mix(tall(c), tall(c + ivec2(1, 0)), f.x), mix(tall(c + ivec2(0, 1)), tall(c + ivec2(1, 1)), f.x), f.y);
}
`;

export const Land = {
  vert: `${Head}${Heights}
uniform mat4 view;
out vec3 at;
void main() {
  int wide = int(heightsWide.x);
  ivec2 c = ivec2(gl_VertexID % wide, gl_VertexID / wide);
  vec2 p = heightsAt.xy + vec2(c) * heightsAt.z;
  at = vec3(p.x, tall(c), -p.y);
  gl_Position = view * vec4(at, 1.0);
}`,
  frag: `${Head}${Air}${Laying}${Heights}
uniform sampler2D laid, holes, crops;
uniform vec4 holesAt;
uniform vec4 laidAt, hole;
uniform vec2 laidWide;
uniform vec4 shows;
uniform sampler2D crowned;
uniform vec4 woodsAt;
in vec3 at;
out vec4 colour;
void main() {
  vec2 q = vec2(at.x, -at.z);
  bool gone = q.x > hole.x && q.y > hole.y && q.x < hole.z && q.y < hole.w;
  ivec2 rock2 = ivec2(floor((q - holesAt.xy) / holesAt.z)), all2 = textureSize(holes, 0);
  if (rock2.x >= 0 && rock2.y >= 0 && rock2.x < all2.x && rock2.y < all2.y && texelFetch(holes, rock2, 0).r > 0.5 && grown > 0.5) gone = true;
  if (gone) discard;
  float far = length(at - eye), e = heightsAt.z * 0.75;
  vec3 n = normalize(vec3(highAt(q - vec2(e, 0.0)) - highAt(q + vec2(e, 0.0)), 2.0 * e, highAt(q + vec2(0.0, e)) - highAt(q - vec2(0.0, e))));
  float close = clamp(1.0 - far / 50.0, 0.0, 1.0), fineTo = clamp(1.0 - far / 260.0, 0.0, 1.0);
  float big = cloudy(q / 47.0), mid = cloudy(q / 6.3), fine = mix(0.5, cloudy(q * 1.9), fineTo), tiny = mix(0.5, noise(q * 17.0), close);
  float blades = close * (noise(q * vec2(43.0, 31.0)) * 0.6 + noise(q * vec2(79.0, 97.0)) * 0.4 - 0.5);
  vec3 grass = mix(vec3(0.088, 0.118, 0.038), vec3(0.198, 0.196, 0.076), clamp(big * 1.5 - 0.35 + (mid - 0.5) * 0.7, 0.0, 1.0)) * (0.7 + 0.5 * fine + 0.3 * (tiny - 0.5) + 0.9 * blades);
  vec3 litter = mix(vec3(0.085, 0.062, 0.035), vec3(0.15, 0.115, 0.06), fine) * (0.75 + 0.4 * tiny + 0.5 * blades);
  vec3 rock = mix(vec3(0.20, 0.19, 0.17), vec3(0.36, 0.34, 0.30), fine) * (0.75 + 0.4 * tiny);
  vec3 sand = mix(vec3(0.36, 0.31, 0.21), vec3(0.48, 0.42, 0.30), fine) * (0.9 + 0.2 * tiny);
  vec3 mud = mix(vec3(0.16, 0.122, 0.078), vec3(0.27, 0.21, 0.14), fine) * (0.82 + 0.3 * tiny);
  vec2 l = (q - laidAt.xy) / laidAt.z + 0.5, u = l / laidWide;
  bool within = u.x > 0.002 && u.y > 0.002 && u.x < 0.998 && u.y < 0.998;
  vec4 t = (textureLod(laid, clamp(u, 0.0, 1.0), 0.0) * 255.0 - 128.0) / 32.0;
  if (!within) t = vec4(-4.0);
  float edge = (noise(q * 1.7) - 0.5) * 0.9 + (noise(q * 5.1) - 0.5) * 0.4 * close;
  float woods = smoothstep(0.42, 0.62, cloudy(q / 31.0 + 9.0)) * 0.9;
  vec3 c = mix(grass, litter, max(woods * 0.55, 1.0 - shows.w) * step(1.2, at.y));
  vec2 wide2 = vec2(textureSize(crowned, 0)), dot2 = (q - woodsAt.xy) / woodsAt.z;
  float crowns = textureLod(crowned, clamp((dot2 + 0.5) / wide2, 0.0, 1.0), 0.0).r, under = smoothstep(0.12, 0.62, crowns + (mid - 0.5) * 0.45 + (fine - 0.5) * 0.12) * step(1.2, at.y), dark = 1.0;
  if (under > 0.01) {
    vec2 heap = floor(q * 1.7 + 0.8 * vec2(noise(q * 3.0), noise(q * 3.0 + 19.0)));
    float needles = 0.0, fall = clamp(1.0 - far / 17.0, 0.0, 1.0);
    for (int k = 0; k < 3; k++) {
      float a = grain(heap + float(k) * 13.0) * 3.14159, across = cos(a), down = sin(a);
      needles = max(needles, smoothstep(0.66, 0.90, noise(vec2(q.x * across + q.y * down, q.y * across - q.x * down) * vec2(15.0, 170.0) + float(k) * 37.0)));
    }
    needles = (needles - 0.33) * fall + (tiny - 0.5) * 0.7 * close * (1.0 - fall);
    vec3 dry = mix(vec3(0.074, 0.046, 0.026), vec3(0.150, 0.094, 0.048), clamp(mid * 1.3 - 0.15 + (fine - 0.5) * 0.7, 0.0, 1.0)) * (0.92 + 0.30 * (tiny - 0.5)) + vec3(0.135, 0.078, 0.036) * needles;
    float twig = close * smoothstep(0.93, 0.97, noise(vec2(q.x * 0.6 + q.y * 0.8, q.y * 0.6 - q.x * 0.8) * vec2(2.1, 29.0))) * step(0.5, noise(q * 0.9 + 41.0));
    dry = mix(dry, vec3(0.055, 0.042, 0.032), twig);
    vec4 trunk = texelFetch(crowned, clamp(ivec2(floor(dot2 + 0.5)), ivec2(0), ivec2(wide2) - 1), 0);
    if (trunk.a > 0.5 && far < 60.0) {
      vec2 from = q - (woodsAt.xy + floor(dot2 + 0.5) * woodsAt.z + (trunk.gb * 2.0 - 1.0) * 6.0);
      float r = length(from), a = atan(from.y, from.x) + 0.5 * (noise(q * 1.4) - 0.5) * r, reach = 0.7 + 1.9 * grain(vec2(floor(a * 1.1141 + 0.5), 5.0) + trunk.gb * 91.0), side = abs(fract(a * 1.1141 + 0.5) - 0.5) * r / 1.1141, ridge = smoothstep(0.15, 0.02, side * (0.8 + 0.9 * r / reach)) * smoothstep(reach, reach * 0.45, r) * close;
      dry = mix(dry, mix(vec3(0.085, 0.058, 0.040), vec3(0.160, 0.115, 0.080), tiny), ridge * 0.9);
      dark = mix(0.45, 1.0, smoothstep(0.15, 1.7, r)) * mix(1.0, 0.72, smoothstep(0.30, 0.16, side) * (1.0 - ridge) * smoothstep(reach, reach * 0.4, r));
    }
    float mossy = smoothstep(0.56, 0.70, cloudy(q / 3.7 + 57.0) + 0.10 * (big - 0.5));
    dry = mix(dry, mix(vec3(0.050, 0.088, 0.018), vec3(0.110, 0.150, 0.036), fine) * (0.8 + 0.5 * tiny), mossy * 0.85);
    c = mix(c, dry, under * (0.96 - 0.5 * smoothstep(0.60, 0.74, cloudy(q / 9.0 + 23.0))));
    n = normalize(n + vec3(noise(q * 2.1) - noise(q * 2.1 + vec2(0.4, 0.0)), 0.0, noise(q * 2.1 + vec2(0.0, 0.4)) - noise(q * 2.1)) * 0.5 * under * close);
    c *= mix(1.0, dark * mix(1.0, 0.74, smoothstep(0.35, 0.95, crowns)), under);
  }
  float steep = 1.0 - n.y + (mid - 0.5) * 0.10;
  c = mix(c, rock, smoothstep(0.24, 0.38, steep));
  c = mix(c, sand, smoothstep(1.9, 1.1, at.y + (mid - 0.5) * 1.2));
  float ploughed = smoothstep(-0.25, 0.25, t.w + edge) * shows.z;
  if (ploughed > 0.01) {
    ivec2 dot0 = clamp(ivec2(l), ivec2(0), ivec2(laidWide) - 1);
    vec4 here = texelFetch(crops, dot0, 0), soft = textureLod(crops, clamp(u, 0.0, 1.0), 0.0);
    int crop = int(here.r * 255.0 / 32.0 + 0.5);
    vec2 e2 = vec2(0.9) / laidWide;
    float w0 = soft.g, wx = textureLod(crops, u + vec2(e2.x, 0.0), 0.0).g, wy = textureLod(crops, u + vec2(0.0, e2.y), 0.0).g, slope0 = sin(w0 * 12.5664), rise0 = 0.5 - 0.5 * cos(w0 * 12.5664), gx = abs(wx - w0) < 0.4 ? wx - w0 : 0.0, gy = abs(wy - w0) < 0.4 ? wy - w0 : 0.0, border = (soft.b * 255.0 - 128.0) / 32.0;
    vec2 down = vec2(gx, gy) * 9.0 * slope0;
    n = normalize(n + vec3(-down.x, 0.0, down.y) * 0.55 * ploughed * clamp(1.0 - far / 900.0, 0.2, 1.0));
    float furrow = 0.5 + 0.5 * cos(w0 * 6.2832 * 14.0);
    vec3 straw2 = mix(vec3(0.34, 0.26, 0.11), vec3(0.47, 0.37, 0.17), fine), turned = mix(vec3(0.115, 0.080, 0.050), vec3(0.20, 0.145, 0.092), fine) * mix(1.0, 0.72 + 0.5 * furrow, close);
    vec3 crop1 = crop == 1 ? straw2 * 0.55 : crop == 2 ? straw2 * vec3(0.62, 0.64, 0.6) : crop == 3 ? mix(turned, straw2 * 1.05, 0.62 + 0.38 * step(0.45, furrow) * close) : crop == 4 ? mix(turned * 0.8, mix(vec3(0.052, 0.105, 0.028), vec3(0.10, 0.17, 0.045), fine), smoothstep(0.30, 0.55, noise(q * 1.7) + 0.25 * furrow)) : crop == 5 ? turned : mix(grass, vec3(0.19, 0.185, 0.075), 0.45);
    if (crop < 3) crop1 = mix(crop1, straw2 * (crop == 1 ? vec3(1.02, 0.92, 0.72) : vec3(1.08, 1.02, 0.86)), smoothstep(150.0, 210.0, far));
    crop1 *= (0.84 + 0.30 * here.a) * (0.80 + 0.30 * rise0);
    c = mix(c, mix(grass * 0.95, crop1, smoothstep(-0.25, 0.15, border + edge * 0.4)), ploughed);
  }
  c = mix(c, mud, smoothstep(-0.7, 0.35, t.z + edge) * 0.92 * shows.y);
  float wear = 0.0;
  float laidFlags = smoothstep(-0.12, 0.12, t.y + edge * 0.35) * shows.x, laidSetts = smoothstep(-0.12, 0.12, t.x + edge * 0.45) * shows.y;
  float gap = 1.0;
  if (laidSetts > 0.01) {
    vec2 bent = q + vec2(noise(q * 0.7) - 0.5, noise(q * 0.7 + 9.0) - 0.5) * 0.35;
    float g1;
    vec3 s = coursed(bent, vec2(0.19, 0.125), 0.5, clamp(1.0 - far / 26.0, 0.0, 1.0), g1);
    gap = g1;
    vec3 k = mix(vec3(0.235, 0.215, 0.18), vec3(0.34, 0.315, 0.265), mix(0.5, s.x, clamp(1.0 - far / 42.0, 0.0, 1.0))) * (0.76 + 0.46 * mid) * mix(0.62, 1.0, gap);
    k = mix(k, mud * 0.9, smoothstep(0.55, 0.8, cloudy(q / 3.1 + 4.0)) * 0.55 + (1.0 - smoothstep(0.0, 1.1, t.x)) * 0.35);
    float drain = smoothstep(0.13, 0.05, abs(t.x - 0.42 - 0.10 * noise(q * 0.4))) * clamp(1.0 - far / 70.0, 0.0, 1.0);
    k = mix(k, vec3(0.085, 0.080, 0.068), drain * 0.6);
    vec2 blade = vec2(q.x * 0.8 + q.y * 0.6, q.y * 0.8 - q.x * 0.6), other = vec2(q.x * 0.5 - q.y * 0.87, q.y * 0.5 + q.x * 0.87);
    float straw = max(step(0.80, noise(blade * vec2(5.0, 61.0))), step(0.82, noise(other * vec2(6.0, 57.0)))) * smoothstep(0.50, 0.68, cloudy(q / 2.7 + 33.0)) * close;
    k = mix(k, vec3(0.42, 0.33, 0.15), straw * 0.8);
    k = mix(k, mud * 0.55, smoothstep(0.64, 0.80, cloudy(q / 1.6 + 71.0)) * 0.6);
    c = mix(c, k, laidSetts);
    wear = laidSetts;
  }
  if (laidFlags > 0.01) {
    float g2;
    vec3 s = coursed(q, vec2(1.05, 0.72), 0.5, clamp(1.0 - far / 60.0, 0.0, 1.0), g2);
    vec3 k = mix(vec3(0.34, 0.31, 0.25), vec3(0.50, 0.47, 0.39), mix(0.5, s.x, clamp(1.0 - far / 90.0, 0.0, 1.0))) * (0.82 + 0.35 * fine) * mix(0.6, 1.0, g2);
    c = mix(c, k, laidFlags);
    gap = mix(gap, g2, laidFlags);
  }
  if (wear > 0.0) n = normalize(n + vec3((noise(q * 9.0) - 0.5) * 0.28, 0.0, (noise(q * 9.0 + 31.0) - 0.5) * 0.28) * close);
  if (at.y < 0.5) c *= mix(0.5, 1.0, smoothstep(-0.4, 0.5, at.y));
  colour = vec4(toned(hazed(c * (light(n, sunlit(at, n)) + lamped(at, n)), at)), 1.0);
}`,
};

export const Shapes = {
  vert: `${Head}
layout(location = 0) in vec4 place;
layout(location = 1) in vec4 facing;
layout(location = 2) in vec4 paint;
uniform mat4 view;
uniform vec3 corner, hub, axle;
uniform vec3 travel;
uniform float time, spun, swell;
out float worn;
out vec3 at;
out vec3 up;
out vec3 own;
flat out int stuff;
flat out float indoors;
flat out vec3 facet;
void main() {
  vec3 p = place.xyz * 0.005 + corner;
  vec3 way1 = facing.xyz / 127.0;
  if (abs(spun) > 0.0) {
    vec3 r0 = (p - hub) * swell;
    float co = cos(spun), si = sin(spun);
    p = hub + r0 * co + cross(axle, r0) * si + axle * dot(axle, r0) * (1.0 - co);
    way1 = way1 * co + cross(axle, way1) * si + axle * dot(axle, way1) * (1.0 - co);
  }
  p += travel;
  stuff = int(place.w) & 255;
  worn = paint.a * 2.0 - 1.0039;
  if (stuff == 10 && worn > 0.01) {
    float swing = sin(time * 2.1 + p.x * 0.7 + p.z * 0.9 + p.y * 0.8) * 0.6 + sin(time * 3.7 + p.y * 1.7 + p.x) * 0.3;
    p += vec3(0.55, 0.12, 0.45) * worn * worn * (0.35 + 0.55 * swing);
  }
  at = vec3(p.x, p.y, -p.z);
  up = vec3(way1.x, way1.y, -way1.z);
  facet = up;
  own = paint.rgb * paint.rgb;
  int bits = int(place.w);
  indoors = float((bits >> 8) & 1);
  gl_Position = view * vec4(at, 1.0);
}`,
  frag: `${Head}${Air}${Laying}
uniform float time;
uniform vec3 heart;
vec3 bedOf(float of) {
  float one = grain(vec2(of, 61.0)), two = grain(vec2(of, 87.0));
  vec3 c = one < 0.30 ? vec3(1.20, 1.16, 1.08) : one < 0.52 ? vec3(0.74, 0.82, 0.90) : one < 0.72 ? vec3(1.06, 0.80, 0.60) : one < 0.86 ? vec3(0.54, 0.55, 0.58) : vec3(1.02, 1.00, 0.84);
  return c * (0.88 + 0.24 * two);
}
in vec3 at;
in vec3 up;
in vec3 own;
in float worn;
flat in int stuff;
flat in float indoors;
flat in vec3 facet;
out vec4 colour;
void main() {
  vec3 n = normalize(up);
  n *= dot(n, eye - at) < 0.0 ? -1.0 : 1.0;
  float far = length(at - eye), near = clamp(1.0 - far / 38.0, 0.0, 1.0), middle = clamp(1.0 - far / 170.0, 0.0, 1.0);
  vec2 flat1 = normalize(vec2(-facet.z, facet.x) + vec2(1e-4, 0.0));
  float along = dot(at.xz, flat1);
  vec2 uv = abs(facet.y) > 0.75 ? at.xz : vec2(along, at.y / max(0.35, sqrt(max(0.0, 1.0 - facet.y * facet.y))));
  vec3 c = own, more = vec3(0.0);
  float shine = 0.0, gap = 1.0, big = cloudy(uv / 5.7), fine = noise(uv * 11.0);
  vec2 bump = vec2(0.0);
  if (stuff == 0) {
    vec3 s = coursed(uv, vec2(1.05, 0.46), 0.5, clamp(1.0 - far / 75.0, 0.0, 1.0), gap);
    c *= (0.84 + 0.24 * mix(0.5, s.x, middle)) * mix(0.70, 1.0, gap) * (0.80 + 0.36 * big) * (0.94 + 0.12 * fine * near);
    c *= mix(vec3(1.0), vec3(1.05, 0.97, 0.86), step(0.72, s.y) * middle);
    bump = (vec2(s.x, s.y) - 0.5) * 0.12 * near;
    if (abs(n.y) < 0.4) c *= mix(vec3(1.0), vec3(0.76, 0.73, 0.66), smoothstep(0.50, 0.76, cloudy(vec2(uv.x * 0.9, uv.y * 0.13))) * 0.8);
  } else if (stuff == 1) {
    float tall = uv.y + 0.22 * noise(vec2(3.0, uv.y * 0.9)) + 0.05 * noise(uv * vec2(0.7, 0.4));
    float row = floor(tall / 0.24), run = uv.x / 0.42 + grain(vec2(row, 3.0)) * 7.0;
    run += 0.55 * noise(vec2(run * 0.9, row * 3.1));
    vec2 g = vec2(fract(run), fract(tall / 0.24)), cell = vec2(floor(run), row);
    float hold = clamp(1.0 - far / 55.0, 0.0, 1.0), one = grain(cell), two = grain(cell + 41.0);
    float inset = gapOf(g, vec2(0.42, 0.24)) - 0.012 * noise(uv * 19.0) - 0.010 * two;
    gap = mix(1.0, smoothstep(0.0, 0.028, inset), hold);
    vec3 stone = c * (0.70 + 0.46 * mix(0.5, one, middle)) * mix(vec3(1.0), mix(vec3(1.07, 0.98, 0.85), vec3(0.90, 0.95, 1.0), step(0.5, two)), 0.8 * middle) * (0.84 + 0.30 * fine * near + 0.08 * (1.0 - near));
    c = mix(c * 0.86, stone, gap) * (0.76 + 0.42 * big);
    float patched = smoothstep(0.66, 0.70, cloudy(uv / 4.3 + 90.0));
    c = mix(c, own * vec3(1.05, 0.98, 0.86) * (0.8 + 0.25 * fine), patched * 0.35);
    c = mix(c, c * vec3(0.70, 0.76, 0.58), smoothstep(0.56, 0.82, cloudy(uv / 3.3 + 40.0)) * 0.6);
    bump = ((vec2(one, two) - 0.5) * 0.30 + (smoothstep(vec2(0.0), vec2(0.16), g) - smoothstep(vec2(0.84), vec2(1.0), g) - vec2(0.0)) * vec2(-0.0, 0.0) + vec2(smoothstep(0.86, 1.0, g.x) - smoothstep(0.14, 0.0, g.x), smoothstep(0.80, 1.0, g.y) - smoothstep(0.20, 0.0, g.y)) * 0.45) * near;
  } else if (stuff == 2) {
    c *= 0.86 + 0.24 * big + 0.08 * (fine - 0.5) * near;
    c = mix(c, c * vec3(0.72, 0.64, 0.52), smoothstep(0.58, 0.86, cloudy(vec2(uv.x * 1.3, uv.y * 0.35) + 3.0)) * 0.5);
  } else if (stuff == 3 || stuff == 7 || stuff == 22) {
    float wide = stuff == 3 ? 0.9 : 0.24;
    vec2 g = stuff == 22 ? uv : abs(n.y) > 0.75 ? uv.yx : uv;
    float board = floor(g.x / wide), line = min(fract(g.x / wide), 1.0 - fract(g.x / wide)) * wide;
    c *= (0.80 + 0.34 * grain(vec2(board, 7.0))) * (0.84 + 0.30 * noise(vec2(g.x * 26.0, g.y * 1.7 + board * 5.0)));
    if (stuff != 3) c *= mix(1.0, smoothstep(0.0, 0.014, line) * 0.5 + 0.5, clamp(1.0 - far / 45.0, 0.0, 1.0));
    if (stuff == 22) shine = 0.12;
  } else if (stuff == 4) {
    vec3 s = coursed(uv, vec2(0.34, 0.27), 0.5, clamp(1.0 - far / 60.0, 0.0, 1.0), gap);
    c *= (0.70 + 0.55 * mix(0.5, s.x, clamp(1.0 - far / 130.0, 0.12, 1.0))) * mix(0.62, 1.0, gap) * (0.82 + 0.36 * big);
    bump = (vec2(s.x, s.y) - 0.5) * 0.22 * middle;
    shine = 0.30;
  } else if (stuff == 5) {
    vec3 s = coursed(uv, vec2(0.21, 0.30), 0.5, clamp(1.0 - far / 55.0, 0.0, 1.0), gap);
    float wave = 0.5 + 0.5 * cos(uv.x * 6.2832 / 0.21);
    c *= (0.68 + 0.58 * mix(0.5, s.x, clamp(1.0 - far / 150.0, 0.2, 1.0))) * mix(0.60, 1.0, gap) * mix(1.0, 0.72 + 0.45 * wave, clamp(1.0 - far / 50.0, 0.0, 1.0));
    c = mix(c, vec3(0.13, 0.14, 0.075), smoothstep(0.56, 0.84, cloudy(uv / 2.6 + 17.0)) * 0.55);
    bump = vec2((wave - 0.5) * 0.2, 0.0) * near;
  } else if (stuff == 6 || stuff == 17) {
    c *= 0.62 + 0.50 * noise(vec2(uv.x * 31.0, uv.y * 2.3)) + 0.26 * (noise(vec2(uv.x * 7.0, uv.y * 0.9)) - 0.3);
    c *= mix(1.0, 0.80 + 0.2 * smoothstep(0.0, 0.2, fract(uv.y / 0.9)), middle);
  } else if (stuff == 9) {
    vec2 g = vec2(uv.x + uv.y, uv.x - uv.y) / 0.19;
    vec2 cell = floor(g);
    float lead = min(min(fract(g.x), 1.0 - fract(g.x)), min(fract(g.y), 1.0 - fract(g.y)));
    vec3 way = normalize(at - eye), tilt = n + (vec3(grain(cell), grain(cell + 9.0), grain(cell + 27.0)) - 0.5) * 0.10 * middle;
    vec3 back = reflect(way, normalize(tilt));
    float mirror = 0.10 + 0.75 * pow(1.0 - max(dot(-way, n), 0.0), 3.0);
    more = skyAt(vec3(back.x, abs(back.y), back.z)) * mirror * (1.0 - indoors);
    c *= 0.4;
    float lit = (1.0 - indoors) * late * step(0.42, grain(floor(at.xz / 5.0) + floor(at.y / 4.0)));
    more += vec3(1.25, 0.66, 0.20) * lit * (0.65 + 0.5 * grain(cell + 3.0));
    float bar = mix(1.0, smoothstep(0.02, 0.09, lead), clamp(1.0 - far / 26.0, 0.0, 1.0));
    c *= bar;
    more *= 0.25 + 0.75 * bar;
  } else if (stuff == 10) {
    c *= 0.86 + 0.18 * noise(uv * vec2(60.0, 60.0)) * near + 0.12 * big;
  } else if (stuff == 11) {
    c *= 0.62 + 0.62 * noise(uv * 5.0) + 0.5 * near * (noise(uv * 23.0) - 0.5);
  } else if (stuff == 12) {
    float bed = noise(vec2(at.y * 0.32 + 3.0 * noise(at.xz / 17.0), 3.0)), crack = smoothstep(0.03, 0.12, abs(noise(uv * vec2(0.55, 0.22)) - 0.5));
    c *= (0.78 + 0.30 * bed + 0.25 * (fine - 0.5) * middle) * mix(0.66, 1.0, mix(1.0, crack, middle));
    c = mix(c, vec3(0.13, 0.17, 0.055), smoothstep(0.35, 0.75, n.y + (big - 0.5) * 0.7) * smoothstep(6.0, 16.0, at.y) * 0.85);
    c = mix(c, c * vec3(0.40, 0.42, 0.42), smoothstep(3.2, 0.8, at.y));
    vec3 w3 = at * vec3(0.42, 0.62, 0.42);
    vec2 r1 = vec2(w3.x + w3.z, w3.y), r2 = vec2(w3.x - w3.z, w3.y * 0.6);
    float rough0 = cloudy(r1) + 0.7 * cloudy(r2 * 2.6) + 0.35 * cloudy(r1 * 7.0), roughX = cloudy(r1 + vec2(0.16, 0.0)) + 0.7 * cloudy(r2 * 2.6 + vec2(0.3, 0.0)) + 0.35 * cloudy(r1 * 7.0 + vec2(0.4, 0.0)), roughY = cloudy(r1 + vec2(0.0, 0.16)) + 0.7 * cloudy(r2 * 2.6 + vec2(0.0, 0.3)) + 0.35 * cloudy(r1 * 7.0 + vec2(0.0, 0.4));
    bump = vec2(rough0 - roughX, rough0 - roughY) * 2.6 * mix(0.35, 1.0, clamp(1.0 - far / 1100.0, 0.0, 1.0));
    c *= 0.62 + 0.42 * rough0;
    c = mix(c, vec3(0.62, 0.60, 0.54), smoothstep(0.66, 0.84, cloudy(vec2(uv.x * 0.5, uv.y * 0.12) + 70.0)) * 0.35);
  } else if (stuff == 13) {
    c *= 0.74 + 0.5 * mix(0.5, noise(uv * 24.0), near);
  } else if (stuff == 14) {
    vec4 s = stones(uv, 0.21);
    c *= mix(0.55, 1.0, mix(1.0, smoothstep(0.02, 0.16, s.y), near)) * (0.62 + 0.3 * s.x);
  } else if (stuff == 15) {
    vec3 s = coursed(uv, vec2(1.1, 0.8), 0.5, clamp(1.0 - far / 60.0, 0.0, 1.0), gap);
    c *= (0.80 + 0.26 * mix(0.5, s.x, middle)) * mix(0.68, 1.0, gap) * (0.88 + 0.2 * big);
    shine = 0.10;
  } else if (stuff == 18) {
    shine = 1.4;
  } else if (stuff == 19) {
    c *= 0.70 + 0.35 * noise(uv * 3.0) + 0.9 * near * (noise(uv * vec2(47.0, 39.0)) - 0.45);
  } else if (stuff == 23) {
    vec2 r1 = abs(n.y) > 0.75 ? at.xz : vec2(along, at.y);
    float bed = noise(vec2(r1.x * 0.035, r1.y * 1.25)) * 0.6 + noise(vec2(r1.x * 0.11 + 4.0, r1.y * 3.7)) * 0.4, rough0 = cloudy(r1 * vec2(0.45, 0.6)), close = clamp(1.0 - far / 240.0, 0.0, 1.0);
    float leaf = floor(r1.y / 1.9 + noise(vec2(r1.x * 0.05, 2.0)) * 2.0), split = fract(r1.x / 3.1 + grain(vec2(leaf, 5.0)) + r1.y * 0.02), crack = smoothstep(0.0, 0.018, min(split, 1.0 - split)) * smoothstep(0.0, 0.06, abs(fract(r1.y / 1.9 + noise(vec2(r1.x * 0.05, 2.0)) * 2.0) - 0.5) * 2.0 * 0.9 + 0.1 * rough0);
    c *= mix(vec3(0.62, 0.58, 0.53), vec3(1.0, 0.99, 0.95), smoothstep(0.30, 0.66, noise(vec2(at.x * 0.006 + at.z * 0.008, at.y * 0.17 + 0.011 * at.x)))) * (0.50 + 0.42 * bed + 0.34 * rough0) * mix(1.0, 0.62 + 0.38 * crack, close) * (0.92 + 0.16 * fine * near);
    float dip = at.y * 0.21 + at.x * 0.004 - at.z * 0.0065 + 0.9 * noise(vec2(at.x * 0.011, at.z * 0.013)) + 0.16 * noise(vec2(along * 0.19, at.y * 0.5)), of = floor(dip), edge = smoothstep(0.90, 1.0, fract(dip));
    c *= mix(bedOf(of), bedOf(of + 1.0), edge) * mix(1.0, 0.74, smoothstep(0.86, 0.94, fract(dip)) * (1.0 - edge));
    c = mix(c, c * vec3(0.50, 0.47, 0.43), smoothstep(0.54, 0.74, cloudy(vec2(r1.x * 0.32, r1.y * 0.035) + 21.0)) * step(abs(n.y), 0.5) * 0.7);
    c = mix(c, vec3(0.45, 0.42, 0.30), smoothstep(0.62, 0.80, cloudy(r1 * 0.7 + 55.0)) * 0.30);
    float ledge = smoothstep(0.62, 0.86, n.y + (rough0 - 0.5) * 0.4) * smoothstep(7.0, 13.0, at.y);
    c = mix(c, mix(vec3(0.088, 0.112, 0.036), vec3(0.17, 0.165, 0.065), rough0) * (0.7 + 0.6 * fine), ledge * 0.9);
    c = mix(c, c * vec3(0.36, 0.38, 0.36), smoothstep(3.6, 1.2, at.y + rough0 * 1.2));
    c = mix(c, vec3(0.035, 0.05, 0.02), smoothstep(1.1, 0.1, at.y) * 0.6);
    float wash = smoothstep(1.5, 0.2, at.y - 1.3 * noise(at.xz * 0.21 + time * 0.22)) * smoothstep(0.35, 0.8, noise(at.xz * 1.9 + time * 0.3) * 0.6 + noise(at.xz * 5.3) * 0.4);
    c = mix(c, vec3(0.72, 0.76, 0.78), wash * 0.75);
    bump = (vec2(noise(r1 * vec2(1.3, 2.1)), noise(r1 * vec2(1.1, 3.3) + 9.0)) - 0.5) * 0.55 * mix(0.3, 1.0, close);
  } else if (stuff == 24) {
    float up2 = worn * 0.5 + 0.5, stalk = noise(vec2(along * 27.0, at.y * 1.3)), ears = noise(vec2(along * 13.0, 4.0)), top2 = 0.72 + 0.28 * ears;
    bool gone = abs(worn) > 0.02 && (up2 > top2 || (stalk < 0.42 && up2 > 0.12));
    if (gone && far < 190.0) discard;
    c *= mix(0.60, 1.12, smoothstep(0.0, 0.7, abs(worn) > 0.02 ? up2 : 0.9)) * (0.72 + 0.5 * stalk) * (0.86 + 0.28 * cloudy(at.xz * 0.35));
    c = mix(c, c * vec3(1.18, 1.05, 0.72), smoothstep(0.55, 0.85, up2));
  } else if (stuff == 25) {
    c *= 0.80 + 0.26 * noise(vec2(at.x + at.z, at.y) * vec2(9.0, 5.0)) + 0.14 * big;
    shine = 0.10;
  } else if (stuff == 26) {
    c *= 0.58 + 0.62 * noise(uv * 17.0) * near + 0.31 * (1.0 - near) + 0.22 * big;
  } else if (stuff == 21) {
    more = own * mix(0.7, 2.4, max(late, indoors)) * (0.92 + 0.08 * sin(time * 9.0 + at.x * 3.0));
    if (roomLow.w > 0.5 && indoors > 0.5) more = own.b > own.r * 0.62 ? own * skyLow * 4.6 : own * 2.6;
    c *= 0.1;
  }
  if (stuff < 2 && abs(worn) > 0.02) {
    float streak = noise(vec2(uv.x * 2.6, uv.y * 0.22)), ragged = cloudy(uv * vec2(1.1, 0.8) + 11.0);
    float damp = smoothstep(0.30, 0.95, max(worn, 0.0) * 1.25 + (streak - 0.5) * 0.9), moss = smoothstep(0.25, 0.85, max(-worn, 0.0) * 1.25 + (ragged - 0.5) * 1.1);
    c = mix(c, c * vec3(0.42, 0.40, 0.37), damp * 0.85);
    c = mix(c, mix(vec3(0.075, 0.095, 0.035), vec3(0.15, 0.17, 0.06), fine) * mix(0.7, 1.0, gap), moss * 0.78);
  }
  vec3 side = vec3(flat1.x, 0.0, flat1.y), lift = cross(side, n);
  vec3 m = normalize(n + side * bump.x + lift * bump.y);
  float lit = sunlit(at + n * 0.10 * indoors, n);
  vec3 falls = light(m, lit);
  vec2 off = at.xz - heart.xz;
  float well = exp(-dot(off, off) / 190.0) * step(heart.y - 1.0, at.y), rise = clamp((at.y - heart.y) / 32.0, 0.0, 1.0);
  vec3 within = sunColour * max(dot(m, sun), 0.0) * lit + (mix(bounce, skyLow, 0.55) * 0.80 + vec3(0.24, 0.17, 0.10)) * (0.80 + 0.36 * m.y + 0.13 * m.x + 0.07 * m.z);
  within += skyLow * well * (0.35 + 0.65 * rise) * (0.75 + 0.45 * m.y - 0.35 * dot(normalize(off + 0.001), m.xz)) * mix(1.0, 0.45, late);
  vec4 roomed = inRoom(at, m, lit, indoors);
  vec3 r = c * mix(mix(falls, within, indoors) + lamped(at, m), roomed.rgb, roomed.a) + more;
  if (shine > 0.0) {
    vec3 way = normalize(eye - at), half_ = normalize(way + sun);
    r += (sunColour * lit * pow(max(dot(m, half_), 0.0), 38.0) * 0.55 + skyLow * 0.16 * pow(1.0 - max(dot(way, m), 0.0), 3.0) * (1.0 - indoors)) * shine * mix(vec3(1.0), own * 1.8, step(1.0, shine));
  }
  colour = vec4(toned(hazed(r, at)), 1.0);
}`,
};

const Leaved = `
layout(location = 0) in vec4 place;
layout(location = 1) in vec4 facing;
layout(location = 2) in vec4 paint;
layout(location = 3) in vec4 tree;
layout(location = 4) in vec2 kind;
uniform mat4 view;
uniform float time, whole;
out vec3 at;
out vec3 up;
out vec4 own;
out vec3 leaf;
void main() {
  float a = tree.x * 7.13 + tree.y * 3.77, c = cos(a), s = sin(a), tall = kind.x / whole, wide = tall * (0.88 + 0.26 * fract(a * 1.7));
  vec3 p = place.xyz / 500.0 * vec3(wide, tall, wide), n = vec3(place.w, facing.xy) / 500.0;
  float high = clamp(place.y / 500.0 / whole, 0.0, 1.0), loose = paint.w / 500.0;
  vec3 blown = vec3(0.7, 0.0, 0.45) * (sin(time * 0.9 + a * 5.0) * high * high * 0.10 * sqrt(kind.x) + loose * 0.05 * sin(time * 3.1 + p.x * 2.0 + p.y * 3.0 + a));
  at = vec3(tree.x + c * p.x - s * p.z, tree.z + p.y, -tree.y + s * p.x + c * p.z) + blown;
  up = vec3(c * n.x - s * n.z, n.y, s * n.x + c * n.z);
  own = vec4(facing.zw, paint.x, fract(a * 3.1)) / vec4(500.0, 500.0, 500.0, 1.0);
  leaf = vec3(paint.yz / 500.0, high);
  gl_Position = view * vec4(at, 1.0);
}`;
const OneOf = `vec3 oneOf(float which) { return mix(vec3(0.88, 1.0, 1.04), vec3(1.16, 1.0, 0.80), which) * (0.86 + 0.28 * fract(which * 7.3)); }
`;
export const Trees = {
  vert: `${Head}${Leaved}`,
  frag: `${Head}${Air}${OneOf}
uniform sampler2D sheet;
uniform float broad;
in vec3 at;
in vec3 up;
in vec4 own;
in vec3 leaf;
out vec4 colour;
void main() {
  bool cut = leaf.x > -0.5;
  vec4 t = texture(sheet, clamp(leaf.xy, 0.0, 1.0));
  bool gone = cut && t.a < 0.42;
  if (gone) discard;
  vec3 n = normalize(up);
  float far = length(at - eye);
  vec3 c = own.rgb * (cut ? t.rgb * t.rgb : vec3(1.0));
  c *= (cut ? 1.55 : 1.9) * oneOf(own.w) * (cut ? 1.0 : 0.72 + 0.56 * noise(vec2(at.x + at.z, at.y) * 3.1));
  c *= broad > 0.5 ? vec3(0.40, 0.58, 0.42) : cut || own.r > own.g ? vec3(1.0) : vec3(1.30, 1.06, 0.62);
  c *= mix(0.62, 1.12, smoothstep(0.0, 0.8, leaf.z));
  float lit = sunlit(at, n), through = cut ? 0.55 * pow(max(dot(normalize(at - eye), sun), 0.0), 2.0) + 0.10 : 0.0;
  vec3 r = c * (light(n, lit) + sunColour * through * lit);
  colour = vec4(toned(hazed(r, at)), 1.0);
}`,
};

const Portrait = {
  vert: `${Head}${Leaved}`,
  frag: `${Head}
uniform sampler2D sheet;
uniform float broad;
in vec3 at;
in vec3 up;
in vec4 own;
in vec3 leaf;
layout(location = 0) out vec4 colour;
layout(location = 1) out vec4 way;
void main() {
  bool cut = leaf.x > -0.5;
  vec4 t = texture(sheet, clamp(leaf.xy, 0.0, 1.0));
  bool gone = cut && t.a < 0.42;
  if (gone) discard;
  vec3 c = own.rgb * (cut ? t.rgb * t.rgb * 1.55 : vec3(1.9));
  c *= broad > 0.5 ? vec3(0.40, 0.58, 0.42) : cut || own.r > own.g ? vec3(1.0) : vec3(1.30, 1.06, 0.62);
  c *= mix(0.62, 1.12, smoothstep(0.0, 0.8, leaf.z));
  colour = vec4(sqrt(clamp(c, 0.0, 1.0)), 1.0);
  way = vec4(normalize(up) * 0.5 + 0.5, 1.0 - gl_FragCoord.z);
}`,
};
const Stood = `
layout(location = 3) in vec4 tree;
layout(location = 4) in vec2 kind;
uniform mat4 view;
uniform vec4 seer;
uniform vec4 size;
uniform vec2 cell;
out vec3 at;
out vec2 place;
flat out vec3 toward;
flat out vec3 turn;
void main() {
  float a = tree.x * 7.13 + tree.y * 3.77, c = cos(a), s = sin(a), tall = kind.x / size.z, wide = tall * (1.0 + 0.295 * fract(a * 1.7));
  vec3 mid = vec3(tree.x, tree.z + size.w * tall, -tree.y), w = seer.w > 0.5 ? normalize(seer.xyz - mid) : seer.xyz;
  float high = w.y > 0.38 ? 1.0 : 0.0, lean = high * 0.7854, round_ = atan(w.x, w.z), own = atan(c * w.x + s * w.z, c * w.z - s * w.x);
  toward = vec3(sin(round_) * cos(lean), sin(lean), cos(round_) * cos(lean));
  vec3 aside = vec3(cos(round_), 0.0, -sin(round_)), up = cross(toward, aside);
  vec2 q = vec2(float(gl_VertexID % 3 == 1 || gl_VertexID == 4), float(gl_VertexID % 3 == 2 || gl_VertexID == 4)), o = q * 2.0 - 1.0;
  at = mid + aside * o.x * size.x * wide + up * o.y * size.y * tall;
  toward *= size.y * 2.0 * tall;
  place = (vec2(mod(floor(own / 0.7854 + 0.5), 8.0) + high * 8.0, kind.y > 6.5 ? kind.y - 3.0 : kind.y) + q) * cell;
  turn = vec3(c, s, fract(a * 3.1));
  gl_Position = view * vec4(at, 1.0);
}`;
const Stands = {
  vert: `${Head}${Stood}`,
  frag: `${Head}${Air}${OneOf}
uniform sampler2D faces, ways;
in vec3 at;
in vec2 place;
flat in vec3 toward;
flat in vec3 turn;
out vec4 colour;
void main() {
  vec4 t = texture(faces, place), w = texture(ways, place);
  bool gone = t.a < 0.34;
  if (gone) discard;
  vec3 c = t.rgb / t.a, n0 = w.rgb / t.a * 2.0 - 1.0, n = normalize(vec3(turn.x * n0.x - turn.y * n0.z, n0.y, turn.y * n0.x + turn.x * n0.z)), p = at + toward * (w.a / t.a - 0.5);
  c = c * c * oneOf(turn.z);
  float lit = sunlit(p, n), through = 0.55 * pow(max(dot(normalize(p - eye), sun), 0.0), 2.0) + 0.10;
  colour = vec4(toned(hazed(c * (light(n, lit) + sunColour * through * lit), p)), 1.0);
}`,
};
const ShadeStands = {
  vert: Stands.vert,
  frag: `${Head}
uniform sampler2D faces;
in vec2 place;
out vec4 colour;
void main() {
  float a = texture(faces, place).a;
  bool gone = a < 0.34;
  if (gone) discard;
  colour = vec4(1.0);
}`,
};

const Bodied = `
precision highp isampler2D;
layout(location = 0) in vec4 place;
layout(location = 1) in vec4 facing;
layout(location = 2) in vec4 hung;
layout(location = 3) in vec4 seat;
layout(location = 4) in vec4 stands;
layout(location = 5) in vec4 doing;
layout(location = 6) in vec4 holds;
uniform mat4 view;
uniform isampler2D bones;
out vec3 at;
out vec3 up;
flat out ivec2 dab;
vec3 turned(vec4 q, vec3 v) { return v + 2.0 * cross(q.xyz, cross(q.xyz, v) + q.w * v); }
void laid(int row, vec3 p, vec3 n, out vec3 q, out vec3 m) {
  int a = int(hung.x), b = int(hung.y);
  float much = hung.z / 255.0;
  p += seat.xyz / 400.0 * float(texelFetch(bones, ivec2(1, row), 0).w) / 4096.0;
  vec4 ta = vec4(texelFetch(bones, ivec2(a * 2, row), 0)) / 32767.0, tb = vec4(texelFetch(bones, ivec2(b * 2, row), 0)) / 32767.0;
  q = mix(turned(tb, p) + vec3(texelFetch(bones, ivec2(b * 2 + 1, row), 0).xyz) / 4096.0, turned(ta, p) + vec3(texelFetch(bones, ivec2(a * 2 + 1, row), 0).xyz) / 4096.0, much);
  m = mix(turned(tb, n), turned(ta, n), much);
}
void main() {
  vec3 p = place.xyz / 8192.0, n = facing.xyz / 127.0, a, b, na, nb;
  int thing = int(place.w), first = int(doing.x), many = int(doing.y), now = int(floor(doing.z)) % many;
  laid(first + now, p, n, a, na);
  laid(first + (now + 1) % many, p, n, b, nb);
  float f = fract(doing.z), c = cos(stands.w), s = sin(stands.w);
  p = mix(a, b, f);
  n = mix(na, nb, f);
  bool has = thing == 0 || thing == int(holds.x) || thing == int(holds.y) || thing == int(holds.z);
  if (!has || hung.w > 0.5 && holds.w < 0.5) p = vec3(0.0);
  at = vec3(stands.x + c * p.x + s * p.z, stands.z + p.y, -(stands.y - s * p.x + c * p.z));
  up = vec3(c * n.x + s * n.z, n.y, -(-s * n.x + c * n.z));
  dab = ivec2((int(facing.w) & 255) + 256 * (int(seat.w) & 255), int(doing.w));
  gl_Position = view * vec4(at, 1.0);
}`;
export const Folk = {
  vert: `${Head}${Bodied}`,
  frag: `${Head}${Air}
uniform sampler2D paints;
in vec3 at;
in vec3 up;
flat in ivec2 dab;
out vec4 colour;
void main() {
  vec3 n = normalize(up), c = texelFetch(paints, dab, 0).rgb;
  c = c * c * (0.90 + 0.16 * noise(vec2(at.x + at.z, at.y) * 70.0) * clamp(1.0 - length(at - eye) / 14.0, 0.0, 1.0));
  float lit = sunlit(at, n), rim = pow(1.0 - abs(dot(normalize(eye - at), n)), 3.0);
  vec4 roomed = inRoom(at, n, lit, 1.0);
  colour = vec4(toned(hazed(c * mix(light(n, lit) + lamped(at, n) + skyLow * rim * 0.25, roomed.rgb * (0.8 + rim * 0.3), roomed.a), at)), 1.0);
}`,
};
export const Smoke = {
  vert: `${Head}
layout(location = 0) in vec3 place;
uniform mat4 view;
uniform vec3 aside, high;
uniform float time;
out vec2 uv;
out vec3 at;
out vec2 age;
void main() {
  int k = gl_VertexID % 6, puff = gl_VertexID / 6;
  vec2 q = vec2(k == 1 || k == 2 || k == 4 ? 1.0 : -1.0, k == 2 || k == 4 || k == 5 ? 1.0 : -1.0);
  float own = fract(place.x * 0.37 + place.z * 0.71), t = fract(float(puff) / 12.0 + time * 0.045 + own), wide = 0.22 + 2.1 * pow(t, 0.8);
  vec3 p = vec3(place.x, place.y, -place.z) + vec3(5.2 * t * t + 0.5 * sin(t * 9.0 + own * 20.0) * t, 7.5 * pow(t, 0.75), -3.4 * t * t);
  at = p + (aside * q.x + high * q.y) * wide;
  uv = q;
  age = vec2(t, own * 17.0 + float(puff) * 3.1);
  gl_Position = view * vec4(at, 1.0);
}`,
  frag: `${Head}${Air}
in vec2 uv;
in vec3 at;
in vec2 age;
out vec4 colour;
void main() {
  float r = dot(uv, uv), torn = cloudy(uv * 1.7 + age.y);
  float much = smoothstep(1.0, 0.1, r + (torn - 0.5) * 1.3) * smoothstep(0.0, 0.06, age.x) * pow(1.0 - age.x, 1.5) * 0.34;
  vec3 c = mix(skyLow * 0.72, sunColour * 0.30 + skyLow * 0.4, clamp(0.5 + dot(uv, vec2(0.3, 0.4)) , 0.0, 1.0));
  colour = vec4(toned(hazed(c, at)), much);
}`,
};

export const Water = {
  vert: `${Head}
layout(location = 0) in vec4 place;
uniform mat4 view;
out vec3 at;
out float runs;
void main() {
  at = vec3(place.x, place.z, -place.y);
  runs = place.w;
  gl_Position = view * vec4(at, 1.0);
}`,
  frag: `${Head}${Air}${Heights}
uniform float time;
in vec3 at;
in float runs;
out vec4 colour;
void main() {
  vec3 way = normalize(at - eye);
  float far = length(at - eye), calm = clamp(1.0 - far / 900.0, 0.10, 1.0);
  vec2 p = vec2(at.x, -at.z);
  bool near = p.x > heightsAt.x && p.y > heightsAt.y && p.x < heightsAt.x + heightsAt.z * (heightsWide.x - 1.0) && p.y < heightsAt.y + heightsAt.z * (heightsWide.y - 1.0);
  float floor_ = near ? highAt(p) : -20.0, deep = max(at.y - floor_, 0.0);
  float open = clamp((-420.0 - p.x) / 120.0, 0.0, 1.0), still = runs > 0.5 ? 0.35 : mix(0.55, 1.5, open);
  float print = length(dFdy(at.xz)) + length(dFdx(at.xz)), size = runs > 0.5 ? 0.16 : 1.0, rough = 0.0;
  vec2 tilt = vec2(0.0), q = at.xz + vec2(0.0, runs * time * 0.7) + size * 2.6 * vec2(noise(at.xz / (9.0 * size)) - 0.5, noise(at.xz / (9.0 * size) + 31.0) - 0.5);
  float gust = 0.45 + 1.1 * cloudy(at.xz / 97.0 + time * 0.004);
  for (int k = 0; k < 5; k++) {
    float a = float(k) * 2.17 + 0.5, wave = size * (k == 0 ? 7.3 : k == 1 ? 3.7 : k == 2 ? 1.7 : k == 3 ? 0.74 : 0.31), seen = 1.0 - smoothstep(0.12 * wave, 0.6 * wave, print), steep = (k == 0 ? 0.035 : k == 1 ? 0.06 : k == 2 ? 0.13 : 0.17) * still * (k < 2 ? 1.0 : gust);
    rough += steep * (1.0 - seen);
    if (seen < 0.004) continue;
    vec2 e = vec2(cos(a), sin(a)), f = vec2(-e.y, e.x), u = vec2(dot(q, e) / wave + time * 0.42 / sqrt(wave), dot(q, f) / (wave * 1.35));
    float h = noise(u), hx = noise(u + vec2(0.3, 0.0)) - h, hy = noise(u + vec2(0.0, 0.3)) - h;
    tilt += (e * hx + f * hy * 0.62) / 0.3 * steep * seen;
  }
  vec3 n = normalize(vec3(-tilt.x, 1.0, -tilt.y));
  float away = 1.0 - max(dot(-way, n), 0.0), mirror = 0.02 + 0.98 * pow(away, 5.0) / (1.0 + 2.6 * rough);
  vec3 back = reflect(way, n);
  back.y = abs(back.y) + 0.55 * rough;
  back = normalize(back);
  float lit = sunlit(at, vec3(0.0, 1.0, 0.0));
  vec3 body = mix(vec3(0.085, 0.19, 0.17), vec3(0.012, 0.055, 0.085), clamp(deep / 9.0, 0.0, 1.0)) * (0.45 + 0.55 * lit) * mix(1.0, 0.6, late);
  if (runs > 0.5) body = vec3(0.05, 0.075, 0.05) * (0.5 + 0.5 * lit);
  vec3 c = mix(body, skyAt(back) * mix(0.6, 1.0, lit), mirror) + sunColour * pow(max(dot(back, sun), 0.0), 260.0) * calm * lit * 1.6;
  float shore = smoothstep(0.9 + 6.5 * open, 0.0, deep), swirl = noise(at.xz * 0.31 + vec2(time * 0.12, -time * 0.07)), lace = abs(noise(at.xz * 0.55 + swirl * 2.4 + time * 0.08) - 0.5) + abs(noise(at.xz * 1.35 - swirl * 1.7) - 0.5) * 0.6;
  float foam = shore * mix(1.0 - smoothstep(0.05, 0.34, lace), 1.0, smoothstep(0.45, 0.95, shore + (swirl - 0.5) * 0.7)) + open * smoothstep(0.66, 0.80, noise(at.xz * vec2(0.045, 0.021) + time * 0.03)) * (1.0 - smoothstep(0.03, 0.16, lace)) * 0.7;
  if (runs > 1.5) foam = max(foam, smoothstep(0.35, 0.75, noise(vec2(at.x + at.z, time * 2.0) * vec2(1.4, 1.0) + at.xz)) * 0.8);
  c = mix(c, (sunColour * 0.32 * lit + skyLow * 0.5) * 0.9, clamp(foam, 0.0, 1.0) * 0.72);
  colour = vec4(toned(hazed(c, at)), clamp(0.40 + deep * 0.22 + mirror + foam * 0.5, 0.0, 1.0));
}`,
};

export const Sky = {
  vert: `${Head}
uniform mat4 back;
out vec3 way;
void main() {
  vec2 p = vec2(float(gl_VertexID & 1) * 4.0 - 1.0, float(gl_VertexID >> 1) * 4.0 - 1.0);
  vec4 a = back * vec4(p, 1.0, 1.0), b = back * vec4(p, -1.0, 1.0);
  way = a.xyz / a.w - b.xyz / b.w;
  gl_Position = vec4(p, 0.99999, 1.0);
}`,
  frag: `${Head}${Air}
uniform float time;
in vec3 way;
out vec4 colour;
void main() {
  vec3 d = normalize(way), c = skyAt(d);
  float up = max(d.y, 0.0);
  if (up > 0.015) {
    vec2 q = d.xz / (up + 0.10);
    float thick = cloudy(q * 1.15 + time * 0.002) * 0.72 + cloudy(q * 3.7 + 11.0) * 0.28, thin = cloudy(vec2(q.x * 0.8 + q.y * 0.5, q.y * 1.3 - q.x * 0.4) * 1.3 + 31.0);
    float much = smoothstep(0.52, 0.70, thick) * smoothstep(0.015, 0.14, up), toward = cloudy(q * 1.15 + normalize(sun.xz) * 0.12 + time * 0.002) * 0.72 + cloudy(q * 3.7 + 11.0) * 0.28;
    vec3 cloud = mix(skyLow * 0.95, sunColour * 0.42 + skyLow * 0.55, clamp(0.55 + (thick - toward) * 5.0, 0.0, 1.0));
    c = mix(c, cloud, much * 0.88);
    c = mix(c, sunColour * 0.25 + skyLow * 0.7, smoothstep(0.55, 0.8, thin) * 0.22 * smoothstep(0.10, 0.45, up));
  }
  c += sunColour * 3.0 * smoothstep(0.99972, 0.9999, dot(d, sun));
  colour = vec4(toned(c), 1.0);
}`,
};

const Whole = `${Head}
out vec2 uv;
void main() {
  vec2 p = vec2(float(gl_VertexID & 1) * 4.0 - 1.0, float(gl_VertexID >> 1) * 4.0 - 1.0);
  uv = p * 0.5 + 0.5;
  gl_Position = vec4(p, 0.0, 1.0);
}`;
const Away = `
uniform sampler2D depth;
uniform vec4 lens;
uniform vec2 size;
in vec2 uv;
out vec4 colour;
float away(vec2 u) { return lens.z / (textureLod(depth, u, 0.0).r * 2.0 - 1.0 + lens.w); }
`;
export const Corners = {
  vert: Whole,
  frag: `${Head}${Away}
vec3 spot(vec2 u) {
  float z = away(u);
  return vec3((u * 2.0 - 1.0) * lens.xy * z, z);
}
void main() {
  float d = textureLod(depth, uv, 0.0).r, dark = 0.0;
  if (d < 0.9999) {
    vec3 p = spot(uv);
    vec2 e = 1.0 / size;
    vec3 r = spot(uv + vec2(e.x, 0.0)) - p, l = p - spot(uv - vec2(e.x, 0.0)), u = spot(uv + vec2(0.0, e.y)) - p, b = p - spot(uv - vec2(0.0, e.y));
    vec3 n = normalize(cross(abs(r.z) < abs(l.z) ? r : l, abs(u.z) < abs(b.z) ? u : b));
    n *= dot(n, p) > 0.0 ? -1.0 : 1.0;
    ivec2 g = ivec2(gl_FragCoord.xy) & 3;
    float turn = float((g.x * 5 + g.y * 11 + (g.x ^ g.y) * 3) & 15) / 16.0 * 6.2832;
    for (int k = 0; k < 14; k++) {
      float t = (float(k) + 0.5) / 14.0, a = turn + float(k) * 2.39996, wide = mix(0.10, 1.7, t * t);
      vec2 o = vec2(cos(a), sin(a)) * wide / (lens.xy * p.z) * 0.5;
      vec3 w = spot(uv + clamp(o, vec2(-0.12), vec2(0.12))) - p;
      float l2 = dot(w, w);
      dark += max(0.0, dot(w, n) - 0.02 - 0.0016 * p.z) / (l2 + 0.05) * step(l2, 6.0) * (0.5 + wide * 0.5);
    }
    dark = clamp(1.0 - dark * 0.16, 0.30, 1.0);
    dark = mix(1.0, dark, exp(-p.z * 0.0045));
  } else dark = 1.0;
  colour = vec4(dark);
}`,
};
export const Last = {
  vert: Whole,
  frag: `${Head}${Away}
uniform sampler2D picture, corners;
void main() {
  vec3 c = textureLod(picture, uv, 0.0).rgb;
  float here = away(uv), sum = 0.0, all = 0.0;
  for (int k = 0; k < 16; k++) {
    vec2 u = uv + (vec2(float(k & 3), float(k >> 2)) - 1.5) / size;
    float much = 1.0 / (0.02 + abs(away(u) - here) / max(here * 0.04, 0.10));
    sum += textureLod(corners, u, 0.0).r * much;
    all += much;
  }
  c *= sum / all;
  vec2 q = uv - 0.5;
  c *= 1.0 - dot(q, q) * 0.26;
  colour = vec4(c, 1.0);
}`,
};

const Only = `${Head}out vec4 colour;\nvoid main() { colour = vec4(1.0); }`;
export const ShadeLand = {
  vert: Land.vert,
  frag: `${Head}
uniform sampler2D holes;
uniform vec4 holesAt;
uniform float grown;
in vec3 at;
out vec4 colour;
void main() {
  ivec2 rock2 = ivec2(floor((vec2(at.x, -at.z) - holesAt.xy) / holesAt.z)), all2 = textureSize(holes, 0);
  bool gone = rock2.x >= 0 && rock2.y >= 0 && rock2.x < all2.x && rock2.y < all2.y && texelFetch(holes, clamp(rock2, ivec2(0), all2 - 1), 0).r > 0.5 && grown > 0.5;
  if (gone) discard;
  colour = vec4(1.0);
}`,
};
export const ShadeShapes = {
  vert: Shapes.vert,
  frag: `${Head}
flat in int stuff;
out vec4 colour;
void main() {
  if (stuff == 9) discard;
  colour = vec4(1.0);
}`,
};
export const ShadeTrees = {
  vert: Trees.vert,
  frag: `${Head}
uniform sampler2D sheet;
in vec3 leaf;
out vec4 colour;
void main() {
  float a = textureLod(sheet, clamp(leaf.xy, 0.0, 1.0), 1.0).a;
  bool gone = leaf.x > -0.5 && a < 0.42;
  if (gone) discard;
  colour = vec4(1.0);
}`,
};
export const ShadeFolk = { vert: Folk.vert, frag: Only };
export const All = { Folk, Smoke, ShadeFolk, Land, Shapes, Trees, Portrait, Stands, ShadeStands, Water, Sky, Corners, Last, ShadeLand, ShadeShapes, ShadeTrees };
