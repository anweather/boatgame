const Light_ = `
uniform vec3 sunWay, sunLight, skyLow, skyHigh, skyUnder, hazeLight, eye, shadeAt, lampAt, lampLight;
uniform float hazeFar, clock, wet, wind, shadeWide;
uniform highp sampler2DShadow shade;
uniform mat4 toShade;
vec3 skyLight(vec3 n) { float up = clamp(n.y, -1.0, 1.0); return up > 0.0 ? mix(skyLow, skyHigh, sqrt(up)) : mix(skyLow, skyUnder, min(-up * 1.6, 1.0)); }
float sunned(vec3 p) {
  vec3 s = (toShade * vec4(p, 1.0)).xyz * 0.5 + 0.5;
  vec2 e = min(s.xy, 1.0 - s.xy);
  if (min(e.x, e.y) < 0.002 || s.z > 1.0) return 1.0;
  float k = 0.00055, lit = 0.0;
  lit += texture(shade, vec3(s.xy + vec2(0.35, 0.9) * k, s.z - 0.0006));
  lit += texture(shade, vec3(s.xy + vec2(-0.9, 0.35) * k, s.z - 0.0006));
  lit += texture(shade, vec3(s.xy + vec2(-0.35, -0.9) * k, s.z - 0.0006));
  lit += texture(shade, vec3(s.xy + vec2(0.9, -0.35) * k, s.z - 0.0006));
  return mix(1.0, lit * 0.25, smoothstep(0.002, 0.03, min(e.x, e.y)));
}
vec3 lamped(vec3 p, vec3 n) { vec3 to = lampAt - p; float d2 = dot(to, to); return lampLight * max(dot(n, to) / sqrt(max(d2, 1e-4)) * 0.8 + 0.2, 0.0) / (d2 + 0.4) * max(1.0 - d2 / 60.0, 0.0); }
vec3 hazed(vec3 c, vec3 p) { vec3 to = p - eye; float far = length(to), near = max(dot(to / max(far, 0.001), sunWay), 0.0); return mix(c, hazeLight + sunLight * 0.05 * pow(near, 8.0), 1.0 - exp(-far / hazeFar)); }
float hash(vec2 p) { vec3 q = fract(vec3(p.xyx) * 0.1031); q += dot(q, q.yzx + 33.33); return fract((q.x + q.y) * q.z); }
float noise(vec2 p) { vec2 i = floor(p), f = fract(p); f = f * f * (3.0 - 2.0 * f); return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), f.x), mix(hash(i + vec2(0.0, 1.0)), hash(i + 1.0), f.x), f.y); }
float hash3(vec3 p) { p = fract(p * 0.1031); p += dot(p, p.zyx + 31.32); return fract((p.x + p.y) * p.z); }
float noise3(vec3 p) { vec3 i = floor(p), f = fract(p); f = f * f * (3.0 - 2.0 * f);
  return mix(mix(mix(hash3(i), hash3(i + vec3(1.0, 0.0, 0.0)), f.x), mix(hash3(i + vec3(0.0, 1.0, 0.0)), hash3(i + vec3(1.0, 1.0, 0.0)), f.x), f.y), mix(mix(hash3(i + vec3(0.0, 0.0, 1.0)), hash3(i + vec3(1.0, 0.0, 1.0)), f.x), mix(hash3(i + vec3(0.0, 1.0, 1.0)), hash3(i + vec3(1.0, 1.0, 1.0)), f.x), f.y), f.z); }
`;
const Swell = `
float swell(vec2 p, float t) { return 0.34 * sin(dot(p, vec2(-0.075, -0.052)) - t * 0.95) + 0.2 * sin(dot(p, vec2(-0.13, 0.06)) - t * 1.24 + 1.3) + 0.11 * sin(dot(p, vec2(0.05, -0.24)) - t * 1.6 + 4.0); }
`;
const looks = {
  sky: {
    vert: `uniform mat4 back; out vec3 way; void main() { vec2 p = vec2(gl_VertexID == 1 ? 3.0 : -1.0, gl_VertexID == 2 ? 3.0 : -1.0); vec4 w = back * vec4(p, 0.0, 1.0); way = w.xyz; gl_Position = vec4(p, 0.99999, 1.0); }`,
    frag: `${Light_} in vec3 way; out vec4 colour; uniform vec3 zenith; uniform float clouds;
float land(float a, float far) { float k = noise(vec2(a * 7.0 + far, far)) * 0.6 + noise(vec2(a * 19.0, far + 3.0)) * 0.28 + noise(vec2(a * 61.0, far)) * 0.12; return smoothstep(0.42, 0.85, noise(vec2(a * 2.3 + far * 5.0, 1.0))) * k; }
void main() {
  vec3 v = normalize(way); float up = max(v.y, 0.0);
  float near = max(dot(v, sunWay), 0.0);
  vec3 c = mix(hazeLight, zenith, pow(up, 0.55));
  c += sunLight * (0.09 * pow(near, 5.0) + 0.16 * pow(near, 36.0) + 0.5 * pow(near, 400.0));
  vec2 q = v.xz / (up + 0.16) * 1.1 + clock * 0.0016;
  vec2 warp = vec2(noise(q * 1.3), noise(q * 1.3 + 7.0)) * 0.7;
  float cloud = noise(q * 0.9 + warp) * 0.5 + noise(q * 2.3 + warp) * 0.27 + noise(q * 5.1 + warp * 2.0) * 0.14 + noise(q * 11.0) * 0.09;
  float on = smoothstep(clouds, clouds + 0.26, cloud) * smoothstep(0.01, 0.16, up);
  float lit = noise(q * 0.9 + warp + sunWay.xz * 0.35) * 0.5 + noise(q * 2.3 + warp + sunWay.xz * 0.2) * 0.27;
  c = mix(c, mix(skyLow * 1.25, skyLow * 0.6 + sunLight * (0.3 + 0.5 * pow(near, 5.0)), clamp(1.15 - lit * 1.25, 0.0, 1.0)), on * 0.88);
  float a = atan(v.z, v.x);
  for (int k = 0; k < 3; k++) { float far = float(3 - k), h = land(a + far, far) * (0.034 - 0.007 * far) - 0.002; float in_ = smoothstep(h, h - 0.0012, v.y) * step(0.0, h); c = mix(c, mix(vec3(0.07, 0.085, 0.1) * (skyLow + sunLight * 0.25) * 2.0, hazeLight, 1.0 - exp(-far * 1500.0 / hazeFar * (0.55 + 0.2 * far))), in_); }
  c += sunLight * smoothstep(0.99990, 0.99996, dot(v, sunWay)) * 24.0 * (1.0 - on);
  colour = vec4(mix(c, hazeLight, smoothstep(300.0, 60.0, hazeFar) * smoothstep(0.75, 0.05, up)), 1.0);
}`,
  },
  cliff: {
    vert: `layout(location=0) in vec3 at; layout(location=1) in vec4 facing; layout(location=2) in vec4 look; uniform mat4 seen; out vec3 p; out vec3 n; out vec4 own; void main() { p = at; n = facing.xyz; own = look; gl_Position = seen * vec4(at, 1.0); }`,
    frag: `${Light_} in vec3 p; in vec3 n; in vec4 own; out vec4 colour;
float grain(vec3 q) { return noise3(q * vec3(1.9, 1.4, 1.9)) * 0.3 + noise3(q * vec3(5.1, 3.7, 5.1)) * 0.27 + noise3(q * 13.0) * 0.22 + noise3(q * 37.0) * 0.12 + noise3(q * 95.0) * 0.07; }
void main() {
  vec3 N = normalize(n), flat_ = normalize(cross(dFdx(p), dFdy(p)));
  if (dot(flat_, eye - p) < 0.0) flat_ = -flat_;
  float far = distance(p, eye), close = smoothstep(34.0, 6.0, far), middle = smoothstep(220.0, 40.0, far);
  N = normalize(mix(N, flat_, 0.45 * smoothstep(9.0, 30.0, far)));
  float e = 0.012 + 0.0016 * far, g0 = grain(p);
  if (far < 60.0) { vec3 d = vec3(grain(p + vec3(e, 0.0, 0.0)), grain(p + vec3(0.0, e, 0.0)), grain(p + vec3(0.0, 0.0, e))) - g0; N = normalize(N - d * (0.022 / e) * (1.6 * smoothstep(60.0, 20.0, far))); }
  float broad = noise3(p * 0.09), mid = noise3(p * vec3(0.5, 0.31, 0.5)), bed = p.y - 0.12 * (p.x + p.z) + 1.4 * noise3(p * 0.16);
  float band = noise(vec2(bed * 0.55, 3.0)) * 0.6 + noise(vec2(bed * 2.7, 8.0)) * 0.4;
  vec3 c = mix(vec3(0.25, 0.215, 0.17), vec3(0.39, 0.345, 0.275), broad * 0.6 + band * 0.5);
  c = mix(c, vec3(0.43, 0.285, 0.17), smoothstep(0.5, 0.8, noise3(p * 0.23 + 4.0) * 0.7 + band * 0.35) * 0.6);
  c *= 0.45 + 1.15 * mix(0.5, g0, 0.4 + 0.6 * middle);
  vec3 plain = normalize(n); vec2 along = vec2(dot(p.xz, abs(plain.x) > abs(plain.z) ? vec2(0.34, 0.94) : vec2(0.94, 0.34)), p.y);
  float run = noise(vec2(along.x * 1.5, p.y * 0.05)) * 0.6 + noise(vec2(along.x * 5.0, p.y * 0.12)) * 0.4;
  c *= 1.0 - 0.6 * smoothstep(0.48, 0.8, run) * (1.0 - abs(N.y));
  c = mix(c, vec3(0.62, 0.6, 0.54), 0.35 * smoothstep(0.66, 0.9, noise(vec2(along.x * 2.3 + 9.0, p.y * 0.07))) * smoothstep(8.0, 20.0, p.y));
  float crack = own.y;
  c *= mix(0.42, 1.0, smoothstep(0.0, 0.22, crack + 0.1 * (g0 - 0.5)));
  float lichen = smoothstep(0.56, 0.8, noise3(p * 1.4 + 11.0) * 0.5 + noise3(p * 6.0) * 0.28 + noise3(p * 21.0) * 0.22) * smoothstep(7.0, 14.0, p.y);
  c = mix(c, mix(vec3(0.36, 0.25, 0.07), vec3(0.36, 0.38, 0.32), smoothstep(0.42, 0.58, noise3(p * 0.7))), lichen * 0.42 * middle);
  float tide = p.y + 0.9 * (noise3(p * 0.5) - 0.5), dark = smoothstep(4.2, 1.6, tide);
  c = mix(c, c * vec3(0.36, 0.37, 0.36), dark);
  c = mix(c, vec3(0.045, 0.06, 0.02) * (0.6 + 0.9 * g0), smoothstep(1.3, 0.5, tide) * smoothstep(0.35, 0.6, noise3(p * 2.1) + 0.2));
  float green = smoothstep(0.32, 0.62, own.z + 0.5 * (noise3(p * 2.7) - 0.5) + 0.2 * (noise3(p * 11.0) - 0.5));
  float blade = noise(vec2((p.x - p.z) * 15.0, p.y * 4.0 + (p.x + p.z) * 3.0 + 2.0 * noise3(p * 3.0)));
  vec3 turf = mix(vec3(0.075, 0.105, 0.022), vec3(0.2, 0.19, 0.065), noise3(p * 0.4) * 0.6 + blade * 0.5) * (0.65 + 0.7 * mix(0.5, noise3(p * 13.0), close));
  c = mix(c, turf, green); N = normalize(mix(N, vec3(0.0, 1.0, 0.0), green * 0.55));
  if (own.w > 0.5) { float hew = noise(vec2(along.x * 3.0 + p.y * 5.0, p.y * 3.0 - along.x * 14.0)); c = vec3(0.27, 0.24, 0.195) * (0.55 + 0.5 * g0 + 0.35 * hew); }
  float open = own.x * (0.55 + 0.45 * smoothstep(0.0, 0.3, crack)), lit = max(dot(N, sunWay), 0.0);
  if (lit > 0.0) lit *= sunned(p + n * 0.04);
  float shine = wet * (0.4 + 0.6 * dark) + dark * 0.35;
  c *= 1.0 - 0.45 * wet;
  vec3 bounce = vec3(0.05, 0.085, 0.09) * (sunLight * 0.35 + skyLow) * max(-N.y * 0.6 + 0.4, 0.0) * smoothstep(40.0, 0.0, p.y) + vec3(0.09, 0.075, 0.055) * sunLight * open * (0.4 + 0.3 * abs(N.y));
  vec3 v = normalize(eye - p), h = normalize(v + sunWay);
  c = c * (sunLight * lit + skyLight(N) * open + bounce * open * 1.6 + lamped(p, N)) + sunLight * lit * shine * 0.4 * pow(max(dot(N, h), 0.0), 30.0) + skyLight(reflect(-v, N)) * shine * open * 0.1;
  colour = vec4(hazed(c, p), 1.0);
}`,
  },
  things: {
    vert: `layout(location=0) in vec3 at; layout(location=1) in vec4 facing; layout(location=2) in vec4 tint; layout(location=3) in vec4 more; layout(location=4) in vec4 sinks;
uniform mat4 seen, put; uniform vec4 beams[16]; uniform vec4 pressed[6]; uniform float clock, cloth; uniform vec3 gustWay; out vec3 p; out vec3 n; out vec4 tint_; out vec4 more_;
float beamAt(float b) { int i = int(b), j = min(i + 1, 63); return mix(beams[i / 4][i % 4], beams[j / 4][j % 4], b - float(i)); }
void main() {
  p = (put * vec4(at, 1.0)).xyz; n = mat3(put) * facing.xyz; tint_ = tint; more_ = more; more_.w = tint.a;
  if (more.x > 4.5 && more.x < 5.5) more_.w = sinks.y;
  else {
    if (sinks.w > 0.0) p.y += beamAt(sinks.z) * sinks.w;
    if (sinks.x > 0.5) for (int k = 0; k < 6; k++) if (abs(pressed[k].x - sinks.x) < 0.5) p.y += pressed[k].y * (0.25 + 3.0 * sinks.y * (1.0 - sinks.y));
  }
  if (more.x > 3.5 && more.x < 4.5) { float u = more.y, t = clock * (2.0 + 7.0 * cloth) + tint.a * 17.0, wave = sin(t - u * 6.0) * 0.06 + sin(t * 1.7 - u * 9.0) * 0.03; float lift = cloth * (0.55 + 0.45 * u); p.y += more.z * u * lift; p += gustWay * (more.z * u * sqrt(max(1.0 - (1.0 - lift) * (1.0 - lift), 0.0))); p += (n * wave + gustWay * wave * 0.4) * u * (0.25 + 2.2 * cloth); }
  gl_Position = seen * vec4(p, 1.0);
}`,
    frag: `${Light_} in vec3 p; in vec3 n; in vec4 tint_; in vec4 more_; out vec4 colour;
void main() {
  vec3 N = normalize(n), v = normalize(eye - p), c = tint_.rgb;
  float kind = floor(more_.x + 0.5), u = more_.y, w = more_.z, own = more_.w, far = distance(p, eye), gloss = 0.05, sharp = 20.0, open = 1.0;
  if (dot(N, v) < 0.0 && (kind == 4.0 || kind == 7.0)) N = -N;
  if (kind == 0.0) {
    c *= c;
    float end = step(20.0, w), close = smoothstep(16.0, 3.0, far);
    if (end > 0.5) { vec2 q = vec2(u, w - 40.0); float r = length(q * vec2(1.0, 1.0)); c *= 0.6 + 0.35 * sin(r * 320.0 + 3.0 * noise(q * 60.0)) * close * 0.4 + 0.2 * noise(q * 90.0); }
    else {
      vec2 q = vec2(u * 1.1 + own * 50.0, w * 34.0 + 1.6 * noise(vec2(u * 2.3 + own * 31.0, w * 7.0)));
      float grain = noise(q * vec2(1.0, 1.0)) * 0.45 + noise(q * vec2(3.0, 2.7)) * 0.35 + noise(q * vec2(9.0, 6.0)) * 0.2, lines = smoothstep(0.32, 0.2, noise(q * vec2(0.6, 1.9) + 5.0));
      vec2 k = vec2(u * 1.3 + own * 9.0, w * 6.0); vec2 kn = fract(k) - 0.5; float knot = hash(floor(k) + 3.0) > 0.86 ? smoothstep(0.32, 0.1, length(kn * vec2(1.6, 0.9))) : 0.0;
      c *= mix(1.1, 0.72 + 0.8 * grain, 0.4 + 0.6 * close) * (1.0 - 0.38 * lines * close) * (1.0 - 0.55 * knot * close);
      c = mix(c, vec3(0.16, 0.17, 0.09), 0.4 * smoothstep(0.58, 0.8, noise3(p * 4.0)));
      c *= 0.8 + 0.4 * noise3(p * 1.3 + own * 9.0);
      N = normalize(N + (dFdx(grain) * dFdx(p) + dFdy(grain) * dFdy(p)) * -30.0 * close * min(1.0, 0.02 / max(length(fwidth(p)), 1e-4)));
    }
    if (N.y > 0.6) c *= mix(1.0, 1.18, smoothstep(0.35, 0.7, noise3(p * vec3(2.0, 0.0, 2.0))));
    gloss = 0.03 + 0.5 * wet; c *= 1.0 - 0.5 * wet;
  } else if (kind == 1.0) { c *= 0.75; c = mix(c, vec3(0.2, 0.075, 0.025), noise3(p * 60.0) * 0.6); gloss = 0.3; sharp = 40.0; c = mix(c, vec3(0.11), smoothstep(0.62, 0.8, noise3(p * 23.0))); }
  else if (kind == 2.0) { c *= c * 1.6; c *= 0.55 + 0.4 * noise3(p * 3.0) + 0.4 * noise3(p * 13.0) + 0.25 * noise3(p * 41.0); float worn = N.y > 0.7 ? 1.0 : 0.0; c *= 0.75 + 0.6 * own; c = mix(c, c * vec3(1.42, 1.34, 1.18), worn); N = normalize(N + 0.35 * (vec3(noise3(p * 9.0), noise3(p * 9.0 + 5.0), noise3(p * 9.0 + 9.0)) - 0.5)); c = mix(c, vec3(0.09, 0.1, 0.03), (1.0 - worn) * 0.6 * smoothstep(0.5, 0.75, noise3(p * 2.0))); }
  else if (kind == 3.0) { c *= c; float ply = abs(fract(w * 3.0) - 0.5) * 2.0; c *= 0.4 + 0.75 * smoothstep(0.0, 0.7, ply); c *= 0.75 + 0.5 * noise3(p * 90.0); }
  else if (kind == 4.0) { c *= c * 1.4; c *= 0.75 + 0.4 * noise(vec2(u * 9.0, own * 40.0)); c = mix(c, vec3(0.5, 0.25, 0.2), 0.25 * u); }
  else if (kind == 5.0) {
    float size = own; vec3 t = normalize(cross(vec3(0.0, 1.0, 0.0), N)), b = cross(N, t); vec2 q = vec2(u, w);
    float ragged = 0.1 * noise3(p * 40.0); if (max(abs(q.x), abs(q.y)) > 0.92 - ragged) discard;
    vec3 d = vec3(dot(-v, t), dot(-v, b), dot(-v, N)); float along = dot(dFdx(p), t) * dFdx(u) + dot(dFdy(p), t) * dFdy(u) < 0.0 ? -1.0 : 1.0; q.x *= along; d.xy = mix(d.xy, vec2(1e-3), lessThan(abs(d.xy), vec2(1e-3)));
    vec2 wall = (sign(d.xy) - q) * size * 0.5 / d.xy;
    float go = min(wall.x, wall.y), deep = -d.z * go; float back = min(deep / 0.28, 1.0);
    c = vec3(0.3, 0.265, 0.21) * (0.7 + 0.5 * noise3((p - v * go) * 30.0)) * exp(-deep * 13.0) * (wall.y < wall.x ? (d.y < 0.0 ? 1.15 : 0.35) : 0.7);
    open = 1.0; gloss = 0.0; N = normalize(N + vec3(0.0, 0.5, 0.0)); if (back >= 1.0) c *= 0.4; c *= 0.55;
  } else if (kind == 7.0) { c *= c; float weave = noise(p.xy * 260.0 + p.z * 90.0); c *= 0.8 + 0.4 * noise3(p * 7.0); gloss = 0.02; }
  else { c = mix(c * c * 2.2, vec3(0.1, 0.24, 0.18), 0.75 * smoothstep(0.42, 0.7, noise3(p * vec3(8.0, 2.2, 8.0)))); gloss = 0.5; sharp = 50.0; }
  float lit = max(dot(N, sunWay), 0.0); if (kind == 4.0) lit = max(lit, 0.6 * max(-dot(N, sunWay), 0.0));
  if (lit > 0.0) lit *= sunned(p + N * 0.015);
  float under = N.y < -0.3 ? 0.55 : 0.85;
  vec3 h = normalize(v + sunWay);
  c = c * (sunLight * lit + skyLight(N) * under + sunLight * 0.05 + lamped(p, N)) + (sunLight * lit * pow(max(dot(N, h), 0.0), sharp) * 0.8 + skyLight(reflect(-v, N)) * 0.12) * gloss;
  colour = vec4(hazed(c, p), 1.0);
}`,
  },
  sea: {
    vert: `layout(location=0) in vec2 at; uniform mat4 seen; uniform vec3 eye; uniform float clock, wind; ${Swell} out vec3 p; void main() { float r = length(at); vec2 q = at * (1.0 + r * r * 9.0) * 110.0 + floor(eye.xz / 2.0) * 2.0; p = vec3(q.x, swell(q, clock) * (0.6 + wind * 0.07) * smoothstep(500.0, 60.0, distance(q, eye.xz)), q.y); gl_Position = seen * vec4(p, 1.0); }`,
    frag: `${Light_} ${Swell} uniform sampler2D surf; uniform vec3 map; in vec3 p; out vec4 colour;
float lace(vec2 q, float t) { vec2 a = q + vec2(noise(q * 0.9 + t * 0.12), noise(q * 0.9 + 9.0 - t * 0.1)) * 1.6; float one = abs(noise(a * 0.75) - 0.5), two = abs(noise(a * 1.9 + 5.0) - 0.5), three = abs(noise(a * 4.6) - 0.5); return 1.0 - smoothstep(0.02, 0.3, min(one * 1.3, min(two * 1.5, three * 2.2) + 0.03)); }
void main() {
  vec3 to = eye - p; float far = length(to), pixel = far * 0.0011 / max(abs(to.y / far), 0.03), t = clock; vec3 v = to / far; vec2 q = p.xz;
  vec2 lean = vec2(0.0); float e = 0.3;
  lean -= vec2(swell(q + vec2(e, 0.0), t) - swell(q - vec2(e, 0.0), t), swell(q + vec2(0.0, e), t) - swell(q - vec2(0.0, e), t)) / (2.0 * e) * (0.6 + wind * 0.07);
  float rough = 0.55 + 0.06 * wind;
  for (int k = 0; k < 4; k++) { float size = k == 0 ? 0.16 : k == 1 ? 0.45 : k == 2 ? 1.2 : 3.3, keep = smoothstep(1.4 / size, 0.2 / size, pixel); if (keep <= 0.0) continue; vec2 g = q * size * mat2(0.8, 0.6, -0.6, 0.8) + t * vec2(0.5, -0.35) * sqrt(size); float o = noise(g); lean += keep * rough * 0.42 * vec2(o - noise(g + vec2(0.25, 0.0)), o - noise(g + vec2(0.0, 0.25))); }
  vec3 N = normalize(vec3(lean.x, 1.0, lean.y)), r = reflect(-v, N); r.y = abs(r.y);
  vec2 m = (q - map.x) / map.y; float d = 32.0; if (all(greaterThan(m, vec2(0.003))) && all(lessThan(m, vec2(0.997)))) { float s = texture(surf, m).r; d = s * s * 32.0; }
  float f = 0.02 + 0.98 * pow(1.0 - max(dot(v, N), 0.0), 5.0); f = mix(f, min(f, 0.55), smoothstep(200.0, 2000.0, far));
  float shoal = exp(-d / 7.0), crest = swell(q, t);
  vec3 deep = mix(vec3(0.008, 0.055, 0.075), vec3(0.03, 0.17, 0.17), shoal * 0.8 + 0.18 * smoothstep(0.1, 0.6, crest));
  vec3 c = deep * (skyLow * 1.3 + sunLight * 0.55 * max(sunWay.y + 0.15, 0.0));
  c = mix(c, r.y < 0.12 ? mix(hazeLight, skyLight(r), r.y / 0.12) : skyLight(r) * 1.1, f);
  vec3 h = normalize(v + sunWay); float glint = pow(max(dot(N, h), 0.0), mix(420.0, 90.0, smoothstep(10.0, 700.0, far))); c += sunLight * glint * mix(2.6, 1.1, smoothstep(10.0, 700.0, far));
  float phase = swell(q * 0.7 + 30.0, t), back = 2.4 + 2.2 * noise(q * 0.13) + 2.6 * max(phase * 1.4, -0.4) + 0.12 * wind;
  float near = smoothstep(back, back * 0.25, d), old = smoothstep(back * 3.6, back * 0.8, d);
  float l1 = lace(q, t), l2 = lace(q * 0.5 + 40.0, t * 0.7), keep = smoothstep(3.0, 0.5, pixel);
  float foam = max(near * mix(0.75, 0.45 + 0.65 * l1, keep), old * mix(0.28, max(l1 * 0.8, l2 * 0.75), keep) * (0.55 + 0.45 * noise(q * 0.22 - t * 0.05)));
  float caps = smoothstep(0.62 - 0.018 * wind, 0.8 - 0.018 * wind, noise(q * vec2(0.09, 0.13) + t * vec2(0.18, 0.1)) * 0.6 + 0.5 * crest) * smoothstep(5.0, 13.0, wind); foam = max(foam, caps * mix(0.6, l1, keep));
  vec3 white = vec3(0.8, 0.84, 0.85) * (skyLow * 1.0 + skyHigh * 0.5 + sunLight * 0.42 * max(sunWay.y, 0.12) * sunned(p)) * (0.75 + 0.35 * noise(q * 3.0 + t));
  c = mix(c, white, clamp(foam, 0.0, 1.0));
  colour = vec4(hazed(c, p), 1.0);
}`,
  },
  spray: {
    vert: `layout(location=0) in vec4 root; uniform mat4 seen; uniform vec3 eye; uniform float clock, wind; ${Swell} out vec2 q; out float age; out vec3 p; out float own;
void main() {
  own = root.w; float every = 5.2 + 3.0 * fract(own * 7.3), t = clock / every + own; age = fract(t); float strong = smoothstep(0.25, 0.9, fract(sin(floor(t) * 12.9 + own * 78.2) * 43758.5)) * (0.6 + 0.06 * wind);
  int c = gl_VertexID % 6; q = vec2(c == 1 || c == 2 || c == 4 ? 1.0 : -1.0, c == 2 || c == 4 || c == 5 ? 1.0 : -1.0); float life = min(age * every / 2.6, 1.0); if (life >= 1.0) strong = 0.0;
  float up = (9.5 * life - 10.0 * life * life) * (0.35 + 0.75 * fract(own * 31.0)) * strong * 1.2, size = (0.5 + 2.4 * life) * strong * (0.6 + 0.6 * fract(own * 17.0)); age = life;
  p = vec3(root.x, 0.3 + max(up, -0.5), root.z); vec3 to = normalize(eye - p), side = normalize(cross(vec3(0.0, 1.0, 0.0), to)), over = cross(to, side); p += (side * q.x + over * q.y) * size; gl_Position = seen * vec4(p, 1.0);
}`,
    frag: `${Light_} in vec2 q; in float age; in vec3 p; in float own; out vec4 colour; void main() { float r = length(q); float k = noise(q * 2.6 + own * 40.0 + age) * 0.6 + noise(q * 7.0 + own * 90.0) * 0.4, a = smoothstep(1.0, 0.2, r + (k - 0.5) * 1.1) * smoothstep(1.0, 0.35, age) * smoothstep(0.0, 0.06, age); if (a < 0.02) discard; colour = vec4(hazed(vec3(0.85, 0.88, 0.9) * (skyLow * 1.2 + sunLight * 0.45), p), a * 0.7 * (0.4 + k)); }`,
  },
  gulls: {
    vert: `layout(location=0) in vec4 root; uniform mat4 seen; uniform float clock; out vec3 p; out vec3 n; out float shade_;
void main() {
  float own = root.w, turn = clock * (0.13 + 0.06 * own) * (own > 0.5 ? 1.0 : -1.0) + own * 40.0, wide = 9.0 + 16.0 * fract(own * 5.0), dir = own > 0.5 ? 1.0 : -1.0;
  vec3 at = root.xyz + vec3(cos(turn) * wide, 1.6 * sin(clock * 0.21 + own * 9.0), sin(turn) * wide * 0.6), way = normalize(vec3(-sin(turn), 0.1 * cos(clock * 0.21 + own * 9.0), cos(turn) * 0.6) * dir), side = normalize(cross(vec3(0.0, 1.0, 0.0), way)); vec3 up = cross(way, side); side = normalize(side + up * 0.35 * dir);
  up = cross(way, side); float beats = smoothstep(0.3, 0.8, sin(clock * 0.37 + own * 20.0)), flap = 0.14 + sin(clock * 9.0 + own * 30.0) * 0.55 * beats;
  int k = gl_VertexID; vec3 l; float s = k < 9 ? 1.0 : -1.0; int m = k % 9; shade_ = 0.0;
  if (k >= 18) { int b = k - 18; vec2 body[12] = vec2[](vec2(0.0, 0.26), vec2(0.055, 0.05), vec2(-0.055, 0.05), vec2(0.055, 0.05), vec2(-0.055, 0.05), vec2(0.0, -0.18), vec2(0.03, -0.1), vec2(0.07, -0.3), vec2(-0.07, -0.3), vec2(-0.03, -0.1), vec2(0.03, -0.1), vec2(-0.07, -0.3)); l = vec3(body[b].x, 0.02, body[b].y); }
  else { vec3 a = m == 0 ? vec3(0.03, 0.0, 0.1) : m == 1 || m == 3 ? vec3(0.03, 0.0, -0.09) : m == 2 || m == 4 || m == 6 ? vec3(0.3, 0.3, 0.13) : m == 5 || m == 7 ? vec3(0.3, 0.3, -0.05) : vec3(0.72, 0.42, -0.1); l = vec3(a.x * s, a.y * flap * 0.6, a.z); if (a.x > 0.6) shade_ = 1.0; }
  p = at + (side * l.x + up * l.y + way * l.z) * 0.95; n = up; gl_Position = seen * vec4(p, 1.0);
}`,
    frag: `${Light_} in vec3 p; in vec3 n; in float shade_; out vec4 colour; void main() { vec3 N = normalize(n); if (dot(N, eye - p) < 0.0) N = -N; vec3 c = N.y > 0.0 ? vec3(0.5, 0.53, 0.56) : vec3(0.75); c = mix(c, vec3(0.03), smoothstep(0.62, 0.8, shade_)); colour = vec4(hazed(c * (sunLight * (0.25 + 0.6 * max(dot(N, sunWay), 0.0)) + skyLight(N) * 0.8), p), 1.0); }`,
  },
  motes: {
    vert: `layout(location=0) in vec4 mote; layout(location=1) in vec4 tint; uniform mat4 seen; uniform vec2 screen; out vec4 tint_; out vec3 p; void main() { p = mote.xyz; tint_ = tint; gl_Position = seen * vec4(p, 1.0); gl_PointSize = clamp(mote.w * screen.y / gl_Position.w, 1.0, 60.0); }`,
    frag: `${Light_} in vec4 tint_; in vec3 p; out vec4 colour; void main() { float r = length(gl_PointCoord * 2.0 - 1.0); if (r > 1.0) discard; colour = vec4(hazed(tint_.rgb * (skyLow + sunLight * 0.5), p), tint_.a * smoothstep(1.0, 0.4, r)); }`,
  },
  rain: {
    vert: `layout(location=0) in vec4 root; uniform mat4 seen; uniform vec3 eye, gustWay; uniform float clock, wet; out float a; void main() { vec3 fall = normalize(vec3(gustWay.x * 0.45, -1.0, gustWay.z * 0.45)); float t = clock * 11.0 + root.w * 24.0; vec3 q = root.xyz * 24.0 + fall * t; q = mod(q - eye, 24.0) - 12.0 + eye; q += fall * (gl_VertexID % 2 == 0 ? 0.0 : 0.34); a = root.w < wet ? smoothstep(12.0, 5.0, distance(q, eye)) : 0.0; gl_Position = seen * vec4(q, 1.0); }`,
    frag: `${Light_} in float a; out vec4 colour; void main() { colour = vec4(hazeLight * 1.15, a * 0.3); }`,
  },
  tone: {
    vert: `void main() { vec2 p = vec2(gl_VertexID == 1 ? 3.0 : -1.0, gl_VertexID == 2 ? 3.0 : -1.0); gl_Position = vec4(p, 0.0, 1.0); }`,
    frag: `uniform sampler2D lit; uniform float bright; out vec4 colour; void main() { vec3 c = max(texelFetch(lit, ivec2(gl_FragCoord.xy), 0).rgb, vec3(0.0)) * bright; c = clamp(c * (2.51 * c + 0.03) / (c * (2.43 * c + 0.59) + 0.14), 0.0, 1.0); colour = vec4(pow(c, vec3(1.0 / 2.2)), 1.0); }`,
  },
};
looks.shadow = { vert: looks.things.vert, frag: `in vec4 more_; void main() { if (more_.x > 4.5 && more_.x < 5.5) discard; }` };
looks.shadowCliff = { vert: `layout(location=0) in vec3 at; uniform mat4 seen; void main() { gl_Position = seen * vec4(at, 1.0); }`, frag: `void main() {}` };
const lights = {
  noon: { said: 'Noon', sunWay: [0.38, 0.74, 0.55], sunLight: [2.05, 1.88, 1.58], skyLow: [0.4, 0.5, 0.6], skyHigh: [0.16, 0.28, 0.5], skyUnder: [0.13, 0.16, 0.16], hazeLight: [0.6, 0.74, 0.86], zenith: [0.075, 0.19, 0.47], hazeFar: 3200, bright: 0.86, clouds: 0.5, wind: 4, wet: 0, lampLight: [0, 0, 0] },
  evening: { said: 'Evening', sunWay: [0.9, 0.17, 0.4], sunLight: [2.5, 1.3, 0.55], skyLow: [0.38, 0.34, 0.37], skyHigh: [0.14, 0.18, 0.33], skyUnder: [0.1, 0.09, 0.09], hazeLight: [0.8, 0.47, 0.27], zenith: [0.09, 0.15, 0.36], hazeFar: 2100, bright: 0.92, clouds: 0.46, wind: 3, wet: 0, lampLight: [0.5, 0.26, 0.09] },
  fog: { said: 'Fog', sunWay: [0.38, 0.74, 0.55], sunLight: [0.16, 0.16, 0.15], skyLow: [0.5, 0.54, 0.56], skyHigh: [0.5, 0.54, 0.57], skyUnder: [0.22, 0.24, 0.25], hazeLight: [0.55, 0.59, 0.61], zenith: [0.55, 0.59, 0.61], hazeFar: 24, bright: 0.95, clouds: 0.9, wind: 1, wet: 0.35, lampLight: [1.5, 0.85, 0.35] },
  storm: { said: 'A storm coming', sunWay: [0.5, 0.6, 0.62], sunLight: [0.22, 0.23, 0.24], skyLow: [0.3, 0.34, 0.37], skyHigh: [0.2, 0.235, 0.27], skyUnder: [0.1, 0.12, 0.125], hazeLight: [0.33, 0.375, 0.4], zenith: [0.13, 0.16, 0.19], hazeFar: 420, bright: 1.15, clouds: 0.25, wind: 17, wet: 0.8, lampLight: [1, 0.55, 0.22] },
};
