// What stands round the game's clouds on a page: the corners' halves for its shaders, the clouds' distance kept from frame to frame, a plain sea seen from high up, the clouds laid by distance over a place's picture, a mountain's shadow on them with the ring of light round one's own head, and the picture written to the screen.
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
  float now = texture(traced, uv).g, before = texture(was, uv).r;
  now = now <= 0.0 ? 64.0 : min(now, 64.0);
  made = vec4(valid > 0.5 ? mix(before, now, 0.12) : now);
}`;

export const Layer = `${Head}
uniform sampler2D sky, clouds, far, placeColour, placeDepth, noise;
uniform vec3 _CloudViewRight, _CloudViewUp, _CloudViewForward, _SunDirection, _SunColor, _AmbientTop, _HorizonColor, _WorldSpaceCameraPos;
uniform vec2 _CloudViewTan, nearFar;
uniform float place, _SkyExposure, _CloudBase;
uniform vec3 eye;
uniform vec4 peak, flashAt;
uniform vec3 flash;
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
  vec3 water = vec3(0.022, 0.052, 0.082) * (_AmbientTop + _SunColor * max(_SunDirection.y, 0.0) * 0.55 * open);
  vec3 h = normalize(_SunDirection - d);
  float rough = 0.045, k = max(dot(n, h), 0.0), e = (1.0 - k * k) / (k * k) / rough;
  vec3 glitter = _SunColor * open * exp(-e) / (rough * 3.14 * 4.0 * max(k * k * k * k, 0.1)) * (0.02 + 0.98 * pow(1.0 - max(dot(-d, h), 0.0), 5.0)) * smoothstep(-0.02, 0.05, _SunDirection.y);
  vec3 seen = water + mix(_AmbientTop * 0.55, haze, 0.35) * fresnel + min(glitter, vec3(3.0) * _SunColor);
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
  float thick = 1.0 - c.a, t = texture(far, uv).r * 1000.0, line = met(d, eye.y);
  float dip = sqrt(4.0 * Falls * max(eye.y, 0.0)), under = smoothstep(-0.0045, -0.0035, -d.y - dip);
  if (line > 0.0) seen = seaSeen(d, line, seen, 0.75);
  float stand = 1e9;
  if (place > 0.5) {
    float z = texture(placeDepth, uv).r;
    if (z < 1.0) {
      stand = nearFar.x * nearFar.y / (nearFar.y - z * (nearFar.y - nearFar.x)) * length(look);
      seen = texture(placeColour, uv).rgb;
    }
  }
  if (thick > 0.0 && t < 60000.0) {
    vec3 p = d * t;
    p.y += eye.y + Falls * dot(p.xz, p.xz);
    float shade = shadowed(p);
    float away = acos(clamp(dot(d, -_SunDirection), -1.0, 1.0)), lit = (shade - 0.28) / 0.72;
    c.rgb = c.rgb * mix(vec3(1.0), vec3(0.78, 0.9, 1.12), 1.0 - shade) * shade;
    if (away < 0.16) c.rgb += thick * ringed(away) * _SunColor * 0.16 * (0.25 + 0.75 * lit) * smoothstep(0.02, 0.12, _SunDirection.y + 0.06) * smoothstep(25000.0, 4000.0, t);
  }
  if (flash.r > 0.0 && thick > 0.0) {
    vec3 p = _WorldSpaceCameraPos + d * min(t, 60000.0), source = vec3(flashAt.x, clamp(p.y, flashAt.y - 300.0, flashAt.y + 3000.0), flashAt.z);
    float folds = clamp(dot(c.rgb, vec3(0.2126, 0.7152, 0.0722)) / max(thick * dot(_AmbientTop, vec3(0.2126, 0.7152, 0.0722)), 1e-5), 0.0, 1.6);
    c.rgb += thick * flash * 3.0 * exp(-length(p - source) / 1500.0) * (0.25 + 0.75 * folds) * smoothstep(12.0, 0.0, length(p - source) / 1000.0);
  }
  float sharp = mix(1.0, 7.0, smoothstep(60.0, 2500.0, t)), before = stand > 1e8 ? 1.0 : 1.0 - exp(-pow(stand / max(t, 1.0), sharp) * 0.8);
  bool own = under > 0.0 || stand < 1e8;
  if (own) seen = mix(seen, c.rgb + seen * c.a, stand > 1e8 ? under : before);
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
