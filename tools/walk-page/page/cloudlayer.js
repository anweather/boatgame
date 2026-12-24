// What stands round the game's clouds on a page: the corners' halves for its shaders, the clouds' distance kept from frame to frame, their blinding edges held and softened, a plain sea seen from high up, the clouds laid by distance over a place's picture, a mountain's shadow on them with the ring of light round one's own head, and the picture written to the screen.
export const Plain = `#version 300 es
precision highp float;
out vec2 in_var_TEXCOORD0;
void main() {
  vec2 c = vec2(float((gl_VertexID << 1) & 2), float(gl_VertexID & 2));
  in_var_TEXCOORD0 = c;
  gl_Position = vec4(c * 2.0 - 1.0, 0.5, 1.0);
}`;

export const Curved = `#version 300 es
precision highp float;
uniform vec3 _CloudViewRight, _CloudViewUp, _CloudViewForward;
uniform vec2 _CloudViewTan;
out vec3 in_var_TEXCOORD0;
void main() {
  vec2 c = vec2(float((gl_VertexID << 1) & 2), float(gl_VertexID & 2)), n = c * 2.0 - 1.0;
  in_var_TEXCOORD0 = _CloudViewForward + n.x * _CloudViewTan.x * _CloudViewRight + n.y * _CloudViewTan.y * _CloudViewUp;
  gl_Position = vec4(n, 0.5, 1.0);
}`;

const Head = `#version 300 es
precision highp float;
precision highp sampler3D;
in vec2 in_var_TEXCOORD0;
#define uv in_var_TEXCOORD0
`;

export const Far = `${Head}
uniform sampler2D traced, was;
uniform float valid;
out vec4 made;
void main() {
  float now = texture(traced, uv).g, met = now > 0.0 && now < 64.0 ? 1.0 : 0.0;
  vec2 before = texture(was, uv).rg, here = vec2(now * met, met);
  made = vec4(valid > 0.5 ? mix(before, here, 0.12) : here, 0.0, 1.0);
}`;

export const Coming = `${Head}
uniform sampler2D clouds, rays;
uniform float come;
layout(location = 0) out vec4 made;
layout(location = 1) out float shade;
const float Blinds = 1.4;
vec4 held(vec2 at) {
  vec4 c = textureLod(clouds, at, 0.0);
  return vec4(c.rgb * min(1.0, Blinds * (1.0 - c.a) / max(max(c.r, max(c.g, c.b)), 1e-4)), c.a);
}
vec4 softened() {
  vec4 own = held(uv), all = own * 2.0;
  vec2 texel = 1.0 / vec2(textureSize(clouds, 0));
  for (int k = 0; k < 12; k++) {
    float turn = float(k) * 2.4, away = 0.9 + 0.32 * float(k);
    all += held(uv + texel * away * vec2(cos(turn), sin(turn)));
  }
  all /= 14.0;
  return mix(own, all, smoothstep(0.45, 0.9, max(all.r, max(all.g, all.b)) * 1.3));
}
void main() {
  made = come > 0.0 ? mix(vec4(0.0, 0.0, 0.0, 1.0), softened(), come) : vec4(0.0, 0.0, 0.0, 1.0);
  shade = come > 0.0 ? mix(1.0, texture(rays, uv).r, come) : 1.0;
}`;

export const FarAt = `
float farAt(sampler2D far, vec2 at) {
  vec2 kept = textureLod(far, at, 0.0).rg;
  return kept.g > 0.002 ? kept.r / kept.g * 1000.0 : 64000.0;
}
`;

export const Layer = `${Head}${FarAt}uniform sampler2D sky, clouds, far, noise;
uniform vec3 _CloudViewRight, _CloudViewUp, _CloudViewForward, _SunDirection, _SunColor, _AmbientTop, _HorizonColor, _WorldSpaceCameraPos;
uniform vec2 _CloudViewTan;
uniform vec3 eye;
uniform vec4 peak, flashAt;
uniform vec3 flash;
uniform float paler, rim;
out vec4 made;
const float Falls = 2.5e-7;

float met(vec3 d, float high) {
  float inside = d.y * d.y - 4.0 * Falls * high;
  return d.y < 0.0 && inside > 0.0 ? (-d.y - sqrt(inside)) / (2.0 * Falls) : -1.0;
}

float grain(vec2 at) {
  return texture(noise, at).r - 0.5;
}

vec3 seaSeen(vec3 d, float t, vec3 haze, float open) {
  vec2 at = _WorldSpaceCameraPos.xz + d.xz * t;
  float fine = clamp(9000.0 / t, 0.0, 1.0);
  vec3 n = normalize(vec3((grain(at / 2100.0) + 0.7 * grain(at.yx / 830.0 + 0.3)) * 0.05 * fine, 1.0, (grain(at.yx / 1900.0 + 0.6) + 0.7 * grain(at / 770.0)) * 0.05 * fine));
  float c = max(dot(-d, n), 0.0), fresnel = 0.02 + 0.98 * pow(1.0 - c, 5.0) * 0.62;
  vec3 low = _SunColor * exp(-vec3(0.05, 0.12, 0.26) / (max(_SunDirection.y, 0.0) + 0.06));
  vec3 water = vec3(0.022, 0.052, 0.082) * (_AmbientTop + _SunColor * max(_SunDirection.y, 0.0) * 0.55 * open);
  vec3 h = normalize(_SunDirection - d);
  float rough = 0.045, k = max(dot(n, h), 0.0), e = (1.0 - k * k) / (k * k) / rough;
  vec3 glitter = low * open * exp(-e) / (rough * 3.14 * 4.0 * max(k * k * k * k, 0.1)) * (0.02 + 0.98 * pow(1.0 - max(dot(-d, h), 0.0), 5.0)) * smoothstep(-0.02, 0.05, _SunDirection.y);
  vec3 seen = water + mix(_AmbientTop * 0.55, haze, 0.35) * fresnel + min(glitter, vec3(3.0) * low);
  return mix(haze, seen, exp(-t / 26000.0));
}

float shadowed(vec3 p) {
  if (peak.w <= 0.0) return 1.0;
  vec3 s = _SunDirection, q = p - peak.xyz;
  if (s.y < 0.004) return 1.0;
  float flat_ = dot(s.xz, s.xz), t = clamp(-dot(q.xz, s.xz) / flat_, 0.0, 200000.0), best = -1e5, soft = 1.0;
  for (int i = 0; i < 5; i++) {
    float u = t * (0.7 + 0.15 * float(i));
    vec3 r = q + s * u;
    float round_ = atan(r.x, r.z), ragged = 1.0 + 0.09 * sin(round_ * 3.0 + 1.0) + 0.05 * sin(round_ * 7.0 + 4.0) + 0.03 * sin(round_ * 17.0);
    float over = -length(r.xz) * peak.w * ragged - r.y;
    if (over > best) {
      best = over;
      soft = 25.0 + 0.0047 * u;
    }
  }
  return 1.0 - 0.72 * smoothstep(-soft, soft, best);
}

vec3 ringed(float away) {
  vec3 long_ = vec3(1.0, 0.82, 0.68), x = away / (long_ * 0.021);
  vec3 one = exp(-(x - 2.05) * (x - 2.05) * 5.0), two = 0.42 * exp(-(x - 3.75) * (x - 3.75) * 4.0), three = 0.16 * exp(-(x - 5.4) * (x - 5.4) * 4.0), core = 0.55 * exp(-x * x * 0.8);
  return one + two + three + core;
}

void main() {
  vec2 n = uv * 2.0 - 1.0;
  vec3 look = _CloudViewForward + n.x * _CloudViewTan.x * _CloudViewRight + n.y * _CloudViewTan.y * _CloudViewUp, d = normalize(look);
  vec3 seen = texture(sky, uv).rgb;
  vec4 c = texture(clouds, uv);
  float thick = 1.0 - c.a, t = farAt(far, uv), line = met(d, eye.y);
  float dip = sqrt(4.0 * Falls * max(eye.y, 0.0)), under = step(-0.004, -d.y - dip);
  float clear_ = 1.0 - smoothstep(1450.0, 1550.0, eye.y) * (1.0 - smoothstep(1950.0, 2100.0, eye.y));
  if (line > 0.0 && clear_ > 0.0 && c.a > 0.002) seen = mix(seen, seaSeen(d, line, seen, 0.75), clear_);
  if (thick > 0.0 && t < 60000.0) {
    vec3 p = d * t;
    p.y += eye.y + Falls * dot(p.xz, p.xz);
    float shade = shadowed(p);
    float away = acos(clamp(dot(d, -_SunDirection), -1.0, 1.0)), lit = (shade - 0.28) / 0.72;
    c.rgb *= 1.0 + paler;
    c.rgb = c.rgb * mix(vec3(1.0), vec3(0.78, 0.9, 1.12), 1.0 - shade) * shade;
    if (away < 0.16) c.rgb += thick * ringed(away) * _SunColor * 0.16 * (0.25 + 0.75 * lit) * smoothstep(0.02, 0.12, _SunDirection.y + 0.06) * smoothstep(25000.0, 4000.0, t);
  }
  vec3 glow = vec3(0.0);
  if (flash.r > 0.0 && thick > 0.0) {
    vec3 to = flashAt.xyz - _WorldSpaceCameraPos;
    float along = max(dot(to.xz, d.xz) / max(dot(d.xz, d.xz), 1e-4), 0.0), high = _WorldSpaceCameraPos.y + d.y * along;
    to.y += clamp(high - flashAt.y, -300.0, 3000.0);
    float beside = length(to - d * dot(to, d)), away = length(vec2(beside, 0.3 * max(abs(min(t, 60000.0) - length(to)) - 2500.0, 0.0)));
    float folds = clamp(dot(c.rgb, vec3(0.2126, 0.7152, 0.0722)) / max(thick * dot(_AmbientTop, vec3(0.2126, 0.7152, 0.0722)), 1e-5), 0.0, 1.6);
    glow = thick * flash * 1.5 * exp(-away / 1500.0) * (0.25 + 0.75 * folds);
  }
  c.rgb += glow;
  seen = under > 0.5 ? c.rgb + seen * c.a : seen + glow;
  if (rim > 0.0) seen = mix(seen, texture(sky, uv + vec2(0.0, 0.05 / _CloudViewTan.y)).rgb, rim * smoothstep(-0.028, 0.004, d.y + dip) * smoothstep(0.075, 0.035, d.y + dip));
  seen = mix(seen, c.rgb / max(thick, 0.02), (1.0 - clear_) * smoothstep(0.02, 0.2, thick));
  made = vec4(seen, 1.0);
}`;

export const Shown = `${Head}
uniform sampler2D toned;
uniform float frame;
out vec4 made;
void main() {
  vec3 c = clamp(texture(toned, uv).rgb, 0.0, 1.0);
  c = mix(c * 12.92, 1.055 * pow(c, vec3(1.0 / 2.4)) - 0.055, step(vec3(0.0031308), c));
  float grain = fract(52.9829189 * fract(dot(gl_FragCoord.xy + frame * 5.588238, vec2(0.06711056, 0.00583715))));
  made = vec4(c + (grain - 0.5) / 255.0, 1.0);
}`;


export const Behind = `#version 300 es
precision highp float;
out vec2 in_var_TEXCOORD0;
void main() {
  vec2 c = vec2(float((gl_VertexID << 1) & 2), float(gl_VertexID & 2));
  in_var_TEXCOORD0 = c;
  gl_Position = vec4(c * 2.0 - 1.0, 1.0, 1.0);
}`;

export const Slices = 10;

export const Tile = 4;

export const Near = `${Head}
uniform sampler2D clouds, far;
out vec4 made;
ivec4 round_(sampler2D of, vec2 tiles) {
  vec2 wide = vec2(textureSize(of, 0)), at = floor(gl_FragCoord.xy);
  return ivec4(ivec2(floor(at / tiles * wide - 0.5)), ivec2(ceil((at + 1.0) / tiles * wide - 0.5)));
}
void main() {
  vec2 tiles = floor(gl_FragCoord.xy / in_var_TEXCOORD0 + 0.5);
  ivec4 a = round_(clouds, tiles), b = round_(far, tiles);
  float thick = 0.0, near = 64000.0;
  ivec2 most = textureSize(clouds, 0) - 1, last = textureSize(far, 0) - 1;
  for (int y = a.y; y <= a.w; y++) for (int x = a.x; x <= a.z; x++) thick = max(thick, 1.0 - texelFetch(clouds, clamp(ivec2(x, y), ivec2(0), most), 0).a);
  for (int y = b.y; y <= b.w; y++) for (int x = b.x; x <= b.z; x++) {
    vec2 kept = texelFetch(far, clamp(ivec2(x, y), ivec2(0), last), 0).rg;
    if (kept.g > 0.0) near = min(near, kept.r / kept.g * 1000.0);
  }
  made = vec4(thick >= 0.004 ? 1.0 : 0.0, near / 1000.0, 0.0, 1.0);
}`;

const Reach = `const float Grows = 1.5, First = 0.075;
float reach(float k) {
  return First * (pow(Grows, k) - 1.0) / (Grows - 1.0);
}`;

export const Veiling = `#version 300 es
precision highp float;
uniform highp sampler2D near;
uniform float stands;
out vec2 in_var_TEXCOORD0;
flat out int slice;
${Reach}
void main() {
  ivec2 tiles = textureSize(near, 0);
  int one = gl_VertexID / 6, corner = gl_VertexID % 6, each = tiles.x * tiles.y, tile = one % each;
  ivec2 at = ivec2(tile % tiles.x, tile / tiles.x), side = ivec2(corner == 1 || corner == 2 || corner == 4 ? 1 : 0, corner == 2 || corner == 4 || corner == 5 ? 1 : 0);
  slice = ${Slices - 1} - one / each;
  vec2 has = texelFetch(near, at, 0).rg, c = vec2(at + side) / vec2(tiles);
  in_var_TEXCOORD0 = c;
  bool close = has.g < 2.5;
  gl_Position = has.r > 0.5 && (slice == 0 || close) && has.g * 980.0 * (close ? min(0.9, reach(float(slice))) : 0.9) < stands ? vec4(c * 2.0 - 1.0, 0.0, 1.0) : vec4(2.0, 2.0, 2.0, 1.0);
}`;

export const Veil = `${Head}${FarAt}
uniform sampler2D toned, clouds, far;
uniform vec3 forward, right, over, eye;
uniform vec2 tans;
uniform float much;
uniform mat4 seen;
flat in int slice;
out vec4 made;
${Reach}
void main() {
  float thick = 1.0 - texture(clouds, uv).a, t = farAt(far, uv), near = smoothstep(2500.0, 300.0, t);
  if (thick < 0.004 || t > 60000.0 || (near <= 0.0 && slice > 0)) discard;
  float grain = fract(52.9829189 * fract(dot(gl_FragCoord.xy, vec2(0.06711056, 0.00583715)))), k = float(slice), s = reach(k + grain), last = float(${Slices}), all = 1.0 - exp(-reach(last));
  float upto = 1.0 - thick * (1.0 - exp(-reach(k))) / all, on = 1.0 - thick * (1.0 - exp(-reach(k + 1.0))) / all, share = near > 0.0 ? 1.0 - max(on, 0.0005) / max(upto, 0.0005) : thick;
  vec2 n = uv * 2.0 - 1.0;
  vec3 d = normalize(forward + n.x * tans.x * right + n.y * tans.y * over);
  vec4 at = seen * vec4(eye + d * t * mix(0.9, s, near), 1.0);
  gl_FragDepth = clamp(0.5 + 0.5 * at.z / at.w, 0.0, 1.0);
  if (gl_FragDepth >= 0.9999999) discard;
  vec3 c = clamp(texture(toned, uv).rgb, 0.0, 1.0);
  made = vec4(mix(c * 12.92, 1.055 * pow(c, vec3(1.0 / 2.4)) - 0.055, step(vec3(0.0031308), c)), share * much);
}`;
