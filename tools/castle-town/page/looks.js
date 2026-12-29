// The castle town page's shaders (#1824): the ground and what it is laid with, the shapes in their stuffs, trees, water and sky, by three hours of the day, and a last pass that darkens corners.
const Head = `#version 300 es
precision highp float;
precision highp int;
precision highp sampler2D;
precision highp sampler2DShadow;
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
uniform sampler2D laid;
uniform vec4 laidAt, hole;
uniform vec2 laidWide;
uniform vec4 shows;
in vec3 at;
out vec4 colour;
void main() {
  vec2 q = vec2(at.x, -at.z);
  bool gone = q.x > hole.x && q.y > hole.y && q.x < hole.z && q.y < hole.w;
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
  float steep = 1.0 - n.y + (mid - 0.5) * 0.10;
  c = mix(c, rock, smoothstep(0.24, 0.38, steep));
  c = mix(c, sand, smoothstep(1.9, 1.1, at.y + (mid - 0.5) * 1.2));
  float ploughed = smoothstep(-0.25, 0.25, t.w + edge) * shows.z;
  if (ploughed > 0.01) {
    float which = grain(floor(q / vec2(34.0, 52.0)) + 5.0), turn = which > 0.5 ? q.x : q.y, row = 0.5 + 0.5 * cos(turn * 6.2832 / 1.1);
    vec3 corn = mix(vec3(0.42, 0.33, 0.10), vec3(0.56, 0.45, 0.17), fine), kale = vec3(0.09, 0.17, 0.05) * (0.7 + 0.6 * fine), bare = mud * 1.05;
    vec3 crop = which < 0.34 ? corn : which < 0.62 ? kale : which < 0.8 ? bare : grass * 1.15;
    c = mix(c, mix(crop, mud * 0.8, (1.0 - row) * 0.6 * clamp(1.0 - far / 420.0, 0.15, 1.0) * step(which, 0.8)), ploughed);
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
  colour = vec4(toned(hazed(c * light(n, sunlit(at, n)), at)), 1.0);
}`,
};

export const Shapes = {
  vert: `${Head}
layout(location = 0) in vec4 place;
layout(location = 1) in vec4 facing;
layout(location = 2) in vec4 paint;
uniform mat4 view;
uniform vec3 corner;
out vec3 at;
out vec3 up;
out vec3 own;
flat out int stuff;
flat out float indoors;
void main() {
  vec3 p = place.xyz * 0.005 + corner;
  at = vec3(p.x, p.y, -p.z);
  up = vec3(facing.x, facing.y, -facing.z) / 127.0;
  own = paint.rgb * paint.rgb;
  int bits = int(place.w);
  stuff = bits & 255;
  indoors = float((bits >> 8) & 1);
  gl_Position = view * vec4(at, 1.0);
}`,
  frag: `${Head}${Air}${Laying}
uniform float time;
uniform vec3 heart;
in vec3 at;
in vec3 up;
in vec3 own;
flat in int stuff;
flat in float indoors;
out vec4 colour;
void main() {
  vec3 n = normalize(up);
  n *= dot(n, eye - at) < 0.0 ? -1.0 : 1.0;
  float far = length(at - eye), near = clamp(1.0 - far / 38.0, 0.0, 1.0), middle = clamp(1.0 - far / 170.0, 0.0, 1.0);
  vec2 flat1 = normalize(vec2(-n.z, n.x) + vec2(1e-4, 0.0));
  float along = dot(at.xz, flat1);
  vec2 uv = abs(n.y) > 0.75 ? at.xz : vec2(along, at.y / max(0.35, sqrt(max(0.0, 1.0 - n.y * n.y))));
  vec3 c = own, more = vec3(0.0);
  float shine = 0.0, gap = 1.0, big = cloudy(uv / 5.7), fine = noise(uv * 11.0);
  vec2 bump = vec2(0.0);
  if (stuff == 0) {
    vec3 s = coursed(uv, vec2(1.05, 0.46), 0.5, clamp(1.0 - far / 75.0, 0.0, 1.0), gap);
    c *= (0.86 + 0.20 * mix(0.5, s.x, middle)) * mix(0.74, 1.0, gap) * (0.80 + 0.36 * big) * (0.95 + 0.10 * fine * near);
    bump = (vec2(s.x, s.y) - 0.5) * 0.10 * near;
    if (abs(n.y) < 0.4) c *= mix(vec3(1.0), vec3(0.80, 0.77, 0.70), smoothstep(0.52, 0.78, cloudy(vec2(uv.x * 0.9, uv.y * 0.13))) * 0.75);
  } else if (stuff == 1) {
    vec2 bent = uv + vec2(noise(uv * 2.3) - 0.5, (noise(uv * 1.7 + 5.0) - 0.5) * 0.7) * 0.16;
    vec3 s = coursed(bent, vec2(0.50, 0.27), 0.5, clamp(1.0 - far / 60.0, 0.0, 1.0), gap);
    c *= mix(0.66, 1.0, gap) * (0.80 + 0.36 * mix(0.5, s.x, middle)) * (0.78 + 0.40 * big) * (0.90 + 0.20 * fine * near);
    c = mix(c, c * vec3(0.80, 0.90, 0.66), smoothstep(0.55, 0.85, cloudy(uv / 3.3 + 40.0)) * 0.6);
    bump = (vec2(s.x, s.y) - 0.5) * 0.24 * near;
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
    float lit = late * step(0.42, grain(floor(at.xz / 5.0) + floor(at.y / 4.0)));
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
  } else if (stuff == 21) {
    more = own * mix(0.7, 2.4, max(late, indoors)) * (0.92 + 0.08 * sin(time * 9.0 + at.x * 3.0));
  }
  vec3 side = vec3(flat1.x, 0.0, flat1.y), lift = cross(side, n);
  vec3 m = normalize(n + side * bump.x + lift * bump.y);
  float lit = sunlit(at, n);
  vec3 falls = light(m, lit);
  vec2 off = at.xz - heart.xz;
  float well = exp(-dot(off, off) / 190.0) * step(heart.y - 1.0, at.y), rise = clamp((at.y - heart.y) / 32.0, 0.0, 1.0);
  vec3 within = sunColour * max(dot(m, sun), 0.0) * lit + (mix(bounce, skyLow, 0.55) * 0.80 + vec3(0.24, 0.17, 0.10)) * (0.80 + 0.36 * m.y + 0.13 * m.x + 0.07 * m.z);
  within += skyLow * well * (0.35 + 0.65 * rise) * (0.75 + 0.45 * m.y - 0.35 * dot(normalize(off + 0.001), m.xz)) * mix(1.0, 0.45, late);
  vec3 r = c * mix(falls, within, indoors) + more;
  if (shine > 0.0) {
    vec3 way = normalize(eye - at), half_ = normalize(way + sun);
    r += (sunColour * lit * pow(max(dot(m, half_), 0.0), 38.0) * 0.55 + skyLow * 0.16 * pow(1.0 - max(dot(way, m), 0.0), 3.0) * (1.0 - indoors)) * shine * mix(vec3(1.0), own * 1.8, step(1.0, shine));
  }
  colour = vec4(toned(hazed(r, at)), 1.0);
}`,
};

export const Trees = {
  vert: `${Head}
layout(location = 0) in vec4 place;
layout(location = 1) in vec4 facing;
layout(location = 2) in vec4 tree;
layout(location = 3) in vec2 kind;
uniform mat4 view;
uniform float time;
out vec3 at;
out vec3 up;
out vec4 own;
void main() {
  float a = tree.x * 7.13 + tree.y * 3.77, c = cos(a), s = sin(a), wide = kind.x * (0.86 + 0.28 * fract(a * 1.7));
  vec3 p = place.xyz * vec3(wide, kind.x, wide);
  vec2 turned = vec2(c * p.x - s * p.z, s * p.x + c * p.z);
  float sway = place.y * place.y * 0.0022 * kind.x * sin(time * 1.1 + a * 5.0);
  at = vec3(tree.x + turned.x + sway, tree.z + p.y, -tree.y + turned.y);
  up = vec3(c * facing.x - s * facing.z, facing.y, s * facing.x + c * facing.z);
  own = vec4(place.w, fract(a * 3.1), facing.w, kind.y);
  gl_Position = view * vec4(at, 1.0);
}`,
  frag: `${Head}${Air}
in vec3 at;
in vec3 up;
in vec4 own;
out vec4 colour;
void main() {
  vec3 n = normalize(up);
  float far = length(at - eye), near = clamp(1.0 - far / 60.0, 0.0, 1.0);
  vec2 g = vec2(at.x + at.z, at.y);
  float leafy = noise(g * 2.6) * 0.6 + noise(g * 9.0 + 5.0) * 0.4;
  vec3 pine = mix(vec3(0.030, 0.062, 0.026), vec3(0.070, 0.105, 0.040), own.y), broad = mix(vec3(0.085, 0.145, 0.035), vec3(0.15, 0.19, 0.055), own.y);
  vec3 c = own.x < 0.5 ? vec3(0.13, 0.085, 0.055) * (0.6 + 0.7 * noise(vec2(g.x * 14.0, g.y * 2.0))) : mix(pine, broad, own.w) * (0.55 + 0.9 * mix(0.5, leafy, max(near, 0.35)));
  c *= mix(0.42, 1.18, own.z);
  float lit = sunlit(at, n), through = own.x < 0.5 ? 0.0 : 0.22 * pow(max(dot(normalize(at - eye), sun), 0.0), 3.0);
  vec3 r = c * (light(n, lit) + sunColour * through * lit);
  colour = vec4(toned(hazed(r, at)), 1.0);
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
  vec2 q = at.xz * (runs > 0.5 ? 1.3 : 0.21) + vec2(time * 0.16, time * 0.10 + runs * time * 0.7);
  vec2 tilt = vec2(noise(q) - noise(q + vec2(0.35, 0.0)), noise(q) - noise(q + vec2(0.0, 0.35))) + 0.55 * vec2(noise(q * 3.3) - noise(q * 3.3 + vec2(0.35, 0.0)), noise(q * 3.3) - noise(q * 3.3 + vec2(0.0, 0.35))) + 0.3 * calm * vec2(noise(q * 9.0) - noise(q * 9.0 + vec2(0.35, 0.0)), noise(q * 9.0) - noise(q * 9.0 + vec2(0.0, 0.35)));
  vec3 n = normalize(vec3(tilt.x * calm * 0.6 * still, 1.0, tilt.y * calm * 0.6 * still));
  float away = 1.0 - max(dot(-way, n), 0.0), mirror = 0.02 + 0.98 * pow(away, 5.0);
  vec3 back = reflect(way, n);
  back.y = abs(back.y);
  float lit = sunlit(at, vec3(0.0, 1.0, 0.0));
  vec3 body = mix(vec3(0.085, 0.19, 0.17), vec3(0.012, 0.055, 0.085), clamp(deep / 9.0, 0.0, 1.0)) * (0.45 + 0.55 * lit) * mix(1.0, 0.6, late);
  if (runs > 0.5) body = vec3(0.05, 0.075, 0.05) * (0.5 + 0.5 * lit);
  vec3 c = mix(body, skyAt(back) * mix(0.6, 1.0, lit), mirror) + sunColour * pow(max(dot(back, sun), 0.0), 260.0) * calm * lit * 1.6;
  float shore = smoothstep(0.9 + 1.6 * open, 0.0, deep), foam = shore * (0.35 + 0.65 * smoothstep(0.35, 0.65, noise(at.xz * 0.9 + time * 0.25))) + open * smoothstep(0.72, 0.80, noise(at.xz * vec2(0.05, 0.16) + time * 0.09)) * 0.5 * smoothstep(0.35, 0.7, noise(at.xz * 0.8));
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
export const ShadeLand = { vert: Land.vert, frag: Only };
export const ShadeShapes = { vert: Shapes.vert, frag: Only };
export const ShadeTrees = { vert: Trees.vert, frag: Only };
export const All = { Land, Shapes, Trees, Water, Sky, Corners, Last, ShadeLand, ShadeShapes, ShadeTrees };
