float lerp(float a, float b, float t) { return mix(a, b, t); }
vec2 lerp(vec2 a, vec2 b, float t) { return mix(a, b, t); }
vec2 lerp(vec2 a, vec2 b, vec2 t) { return mix(a, b, t); }
vec2 lerp(float a, float b, vec2 t) { return mix(vec2(a), vec2(b), t); }
vec2 lerp(float a, vec2 b, float t) { return mix(vec2(a), b, t); }
vec2 lerp(vec2 a, float b, float t) { return mix(a, vec2(b), t); }
vec3 lerp(vec3 a, vec3 b, float t) { return mix(a, b, t); }
vec3 lerp(vec3 a, vec3 b, vec3 t) { return mix(a, b, t); }
vec3 lerp(float a, float b, vec3 t) { return mix(vec3(a), vec3(b), t); }
vec3 lerp(float a, vec3 b, float t) { return mix(vec3(a), b, t); }
vec3 lerp(vec3 a, float b, float t) { return mix(a, vec3(b), t); }
vec4 lerp(vec4 a, vec4 b, float t) { return mix(a, b, t); }
vec4 lerp(vec4 a, vec4 b, vec4 t) { return mix(a, b, t); }
vec4 lerp(float a, float b, vec4 t) { return mix(vec4(a), vec4(b), t); }
vec4 lerp(float a, vec4 b, float t) { return mix(vec4(a), b, t); }
vec4 lerp(vec4 a, float b, float t) { return mix(a, vec4(b), t); }
float dot_(vec2 a, vec2 b) { return dot(a, b); }
float dot_(vec2 a, float b) { return dot(a, vec2(b)); }
float dot_(float a, vec2 b) { return dot(vec2(a), b); }
float dot_(vec3 a, vec3 b) { return dot(a, b); }
float dot_(vec3 a, float b) { return dot(a, vec3(b)); }
float dot_(float a, vec3 b) { return dot(vec3(a), b); }
float dot_(vec4 a, vec4 b) { return dot(a, b); }
float dot_(vec4 a, float b) { return dot(a, vec4(b)); }
float dot_(float a, vec4 b) { return dot(vec4(a), b); }
#define AIR_LOOKS
#define _MAIN_LIGHT_SHADOWS_CASCADE 1
#define PEAK_CLOUD
struct Varyings { vec4 positionCS; vec4 run; vec4 more; vec3 world; vec4 place; vec2 froth;
};


float Hash(vec2 p) { p = fract(p * vec2(0.1031, 0.1030)); p += dot_(p, p.yx + 33.33); return fract((p.x + p.y) * p.y); }
float Noise(vec2 p)
{
vec2 i = floor(p), f = fract(p);
f = f * f * (3.0 - 2.0 * f);
return lerp(lerp(Hash(i), Hash(i + vec2(1, 0)), f.x), lerp(Hash(i + vec2(0, 1)), Hash(i + 1.0), f.x), f.y);
}
vec3 NoiseLeans(vec2 p, vec2 scale)
{
p *= scale;
vec2 i = floor(p), f = fract(p), u = f * f * (3.0 - 2.0 * f), du = 6.0 * f * (1.0 - f);
float a = Hash(i), b = Hash(i + vec2(1, 0)), c = Hash(i + vec2(0, 1)), d = Hash(i + 1.0);
float x = b - a, y = c - a, xy = a - b - c + d;
return vec3(a + x * u.x + y * u.y + xy * u.x * u.y, du * vec2(x + xy * u.y, y + xy * u.x) * scale);
}
float Heaves(vec2 p, float churn, float deep)
{
vec2 q = p * 0.9;
return saturate(deep * 4.0) * churn * churn * (0.17 * Noise(q + _RiverClock * vec2(1.1, -0.7)) + 0.12 * Noise(q * 2.1 - _RiverClock * 1.7) - 0.08);
}
vec2 Hash2(vec2 p) { vec3 r = fract(p.xyx * vec3(0.1031, 0.1030, 0.0973)); r += dot_(r, r.yzx + 33.33); return fract((r.xx + r.yz) * r.zy); }
vec2 Bubble(vec2 q)
{
vec2 base = floor(q);
float near = 8.0, second = 8.0;
for (int k = 0; k < 9; k++)
{
vec2 c = base + vec2(k % 3 - 1, k / 3 - 1);
vec2 d = q - c - 0.5 - 0.7 * (Hash2(c + 3.7) - 0.5);
float far = dot_(d, d);
second = min(second, max(far, near));
near = min(near, far);
}
return vec2(sqrt(near), sqrt(second) - sqrt(near));
}
float Froth(vec2 q, float thick)
{
vec2 big = Bubble(q * 7.0), small = Bubble(q * 19.0 + 5.0);
float film = smoothstep(0.34, 0.06, big.y) * 0.55 + smoothstep(0.4, 0.05, small.y) * 0.45;
return saturate(film * (0.35 + 0.9 * thick) + smoothstep(0.45, 1.0, thick) * (0.55 + 0.45 * smoothstep(0.5, 0.1, small.x)));
}
float Ribs(vec2 q)
{
vec2 along = q + 0.42 * vec2(Noise(q * 0.55), Noise(q * 0.55 + 9.0));
float run = dot_(along, vec2(0.83, 0.56)) * 8.2 + 0.7 * Noise(q * 2.3);
float t = fract(run);
return smoothstep(0.0, 0.7, t) * smoothstep(1.0, 0.72, t);
}
struct Flow { float share, first, second; };
Flow FlowNow()
{
Flow f;
float turn = _RiverClock * 0.42;
f.first = fract(turn);
f.second = fract(turn + 0.5);
f.share = abs(f.first * 2.0 - 1.0);
return f;
}
const vec3 Finest = vec3(1.0, 0.8, 0.8);
vec3 Running(vec2 p)
{
vec3 long_ = NoiseLeans(p, vec2(1.7, 0.75)), short_ = NoiseLeans(p + vec2(7.0 / 4.1, 7.0 / 1.9), vec2(4.1, 1.9));
return long_ * 0.5 + short_ * 0.32 + NoiseLeans(p + vec2(3.0 / 9.0, 3.0 / 5.2), vec2(9.0, 5.2)) * Finest * 0.18;
}
vec3 Lapping(vec2 still)
{
float t = _RiverClock;
return NoiseLeans(still + t * (0.17 / 0.9), vec2(0.9)) * 0.5 + NoiseLeans(still - t * (0.29 / 2.3), vec2(2.3)) * 0.3 + NoiseLeans(still + t * (0.6 / 5.6), vec2(5.6)) * Finest * 0.2;
}
vec4 Frag(Varyings i)
{
vec3 off = i.world - _WorldSpaceCameraPos;
float far = length(off);
vec3 view = off / max(far, 1e-3), sun = normalize(_SunDirection.xyz);
vec2 q = i.place.xy;
float footprint = length(fwidth(q)), fine = saturate(1.35 - footprint * 7.0), middling = saturate(1.35 - footprint * 1.6);
Light light = GetMainLight(TransformWorldToShadowCoord(i.world));
float lit = light.shadowAttenuation, t = _RiverClock;
vec3 sky = SampleSH(vec3(0, 1, 0)), day = sky + light.color * lit * 0.55;
vec3 foam = vec3(0.8, 0.84, 0.84) * (sky * 0.9 + light.color * lit * 0.5);
float wide = i.more.x, down = i.more.y, edge = i.more.z, rag = i.more.w;
float drops = down - t * (2.2 + 1.1 * down);
float sway = wide + 0.05 * Noise(vec2(wide * 3.0, drops * 0.7)) * down;
float threads = Noise(vec2(sway * 6.0 + 0.6 * rag, drops * 0.22)) * 0.42 + Noise(vec2(sway * 15.0, drops * 0.5 + 5.0)) * 0.33 + Noise(vec2(sway * 37.0, drops * 1.15)) * 0.25;
float parts = saturate(down * 0.3);
float white = saturate(lerp(0.12, 0.62, parts) + (threads - 0.5) * lerp(2.2, 1.5, parts) + 0.12 * (1.0 - edge));
float torn = smoothstep(0.02, 0.45, edge + (threads - 0.5) * 1.1) * saturate(0.72 + 0.5 * parts + (threads - 0.42) * 1.6);
float hides = saturate(torn) * lerp(0.62, 0.95, white);
vec3 glass = vec3(0.07, 0.11, 0.1) * day + SampleSH(vec3(0.0, 0.5, 0.0)) * 0.16;
vec3 c = lerp(glass, foam, white) * hides;
float a = hides;
vec3 cloud = vec3(PeakClouded(0.0, i.world)), clear = vec3(PeakClouded(1.0, i.world)) - cloud;
vec3 seen = vec3(AiredByAt(cloud + clear * clear * c / max(a, 1e-3), i.world));
return vec4(seen, a);
}