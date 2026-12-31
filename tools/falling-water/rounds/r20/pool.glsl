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
vec4 pool;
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
#ifndef BOAT_TORN_FALL
#define BOAT_TORN_FALL


const float TornWhole = 24.0, TornPlain = 37.0, TornLeast = 0.03, TornLives = 0.42, TornSpeed = 1.25, TornSmall = 1.53, TornPull = 0.8;
const float2x2 TornTurned = float2x2(0.55, 0.27, -0.27, 0.55);
float TornCell(float high) { return 0.42 + 0.4 * sqrt(high * 0.2039); }
vec3 TornStrand(float x, float wide, float since, float own)
{
float cell = floor(x / wide), h = fract(cell * 0.7548777 + own), g = fract(cell * 0.5698403 + own * 1.7), from = _RiverClock - since;
vec2 bends = sin(from * (vec2(7.0, 17.0) + vec2(3.0, 6.0) * h) + 40.0 * g);
float thick = min((0.1 + 0.3 * g * g + 0.03 * bends.y) * (1.0 + 0.25 * since), 0.42), room = 0.47 - thick, sways = (bends.x + 0.6 * bends.y) * (0.05 + 0.13 * since);
return vec3((x / wide - cell - 0.5 - clamp((h - 0.5) * 0.3 + sways, -room, room)) / thick, thick * wide, h);
}
#endif
#ifndef BOAT_TORN_POOL
#define BOAT_TORN_POOL
struct TornStruck { float white, shade, milk, peat; vec2 lean; };
const float TornCarried = 1.5, TornPeatStep = 128.0;
TornStruck TornPool(vec4 pool, float churn, float footprint)
{
TornStruck s;
s.white = 0.0;
s.shade = 1.0;
s.milk = 0.0;
s.lean = vec2(0.0, 0.0);
s.peat = floor(pool.w / TornPeatStep);
if (churn < 0.004) return s;
float ahead = pool.x, x = pool.y, edge = pool.z, high = pool.w - s.peat * TornPeatStep, since = sqrt(high * 0.2039), here = saturate(churn * 12.0), t = _RiverClock;
s.peat *= 0.1;
vec2 p = vec2(x, ahead);
float beyond = dFdx(x) * dFdx(edge) + dFdy(x) * dFdy(edge) < 0.0 ? 1.0 : -1.0;
float outside = max(-edge, 0.0), off = sqrt(outside * outside + ahead * ahead + 0.01), gently = sqrt(off * off + 0.9);
vec3 eddies = NoiseLeans(p + vec2(0.05, -0.03) * t, vec2(0.62, 0.62));
vec2 outward = vec2(outside * beyond, ahead) / gently, goes = outward * (0.55 * saturate(off * 1.2) * exp(-off * 0.4) + 0.12) + vec2(-eddies.z, eddies.y) * 0.55;
float first = fract(t / TornCarried), second = fract(t / TornCarried + 0.5), share = abs(first * 2.0 - 1.0);
vec2 atA = (p - goes * first * TornCarried) * 0.47, atB = (p - goes * second * TornCarried) * 0.47 + 0.37;
float dots = max(log2(max(footprint, 0.0001) * 120.0) - 0.6, 0.0) + 2.2 * saturate(eddies.x * 2.6 - 1.2);
vec4 foamA = SAMPLE_TEXTURE2D_LOD(_TornPicture, sampler_TornPicture, atA, dots), foamB = SAMPLE_TEXTURE2D_LOD(_TornPicture, sampler_TornPicture, atB, dots);
vec4 lace = lerp(foamA, foamB, share);
float lumps = saturate(0.5 + (lace.r - 0.5) / sqrt(share * share + (1.0 - share) * (1.0 - share)));
float boil = 0.0;
if (abs(ahead) < 1.3)
{
float cell = TornCell(high);
vec3 one = TornStrand(x, cell, since, 0.13), two = TornStrand(x + 0.37 * cell, cell * 0.71, since, 0.61);
vec2 fromOne = vec2(one.x * one.y, ahead - 0.12) / (one.y * 1.8 + 0.3), fromTwo = vec2(two.x * two.y, ahead - 0.12) / (two.y * 1.8 + 0.3);
boil = max(saturate(1.0 - dot_(fromOne, fromOne)), saturate(1.0 - dot_(fromTwo, fromTwo))) * smoothstep(-0.15, 0.2, edge);
}
float spent = exp(-off * lerp(1.5, 0.75, saturate(high * 0.12))), streams = smoothstep(0.13, 0.0, abs(eddies.x - 0.5)) * exp(-off * 0.28);
float thick = saturate(spent * 1.55 + 0.42 * streams * here) * saturate(2.3 * eddies.x - 0.25) + boil;
float film = smoothstep(0.35, 1.5, thick + 0.35 * lumps) * (0.4 + 0.5 * lumps), unlike = saturate(0.5 + 1.5 * eddies.y + 0.9 * eddies.z), breadth = lerp(0.08, 0.5, unlike) * (0.35 + 0.65 * spent), broken = saturate(lerp(0.15, 1.7, unlike) + 1.6 * spent - 0.3), threads = smoothstep(1.0 - thick * (0.6 + 0.5 * unlike), 1.0 - thick * (0.6 + 0.5 * unlike) + breadth + 0.06, lumps) * broken * (0.4 + 0.6 * lumps + 0.4 * boil);
s.white = saturate(film + threads * (1.0 - film)) * here;
s.shade = 0.5 + 0.62 * lumps + 0.22 * boil;
s.milk = saturate((spent * 1.1 + 0.5 * boil) * (0.35 + 0.9 * eddies.x)) * 0.8 * here;
float seen = saturate(1.35 - footprint * 7.0), ring = cos(off * 10.5 - t * 6.5 + 3.0 * eddies.x) * exp(-off * 0.3) * 0.3;
s.lean = (outward * ring + (lace.ba - 0.5) * 0.5 * spent) * seen * here;
return s;
}
#endif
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
float quick = i.run.z, slack = saturate(i.run.w * (1.0 - quick)), coarse = i.more.y, sandy = i.more.z, churn = i.more.w;
float deep = i.more.x;
Flow flow = FlowNow();
vec2 still = i.run.xy, ahead = normalize(i.place.zw + vec2(1e-4, 0.0));
float gone = lerp(0.55, 2.3, quick) * (1.0 - 0.75 * slack) * 2.38;
vec2 a0 = still - vec2(0.0, gone * flow.first), b0 = still - vec2(0.0, gone * flow.second) + 31.7;
float stirred = saturate(churn * 1.2);
float rough = lerp(lerp(0.085, 0.026, slack), 0.15, quick) + 0.12 * stirred;
vec3 ran = vec3(0.0), lapped = vec3(0.0);
if (slack < 0.995) ran = lerp(Running(a0), Running(b0), flow.share);
if (slack > 0.005) lapped = Lapping(q);
vec3 swell = lerp(ran, lapped, slack), humped = NoiseLeans(still, vec2(1.6, 1.25));
float h = swell.x, hump = humped.x;
vec2 lean = swell.yz * rough * middling + humped.yz * (0.17 * quick * (0.4 + 0.6 * coarse)) * middling;
vec2 across = vec2(-ahead.y, ahead.x), leaned = lerp(across * lean.x + ahead * lean.y, lean, slack);
TornStruck struck = TornPool(i.pool, churn, footprint);
leaned += across * struck.lean.x + ahead * struck.lean.y;
churn = 0.0;
vec3 n = normalize(vec3(-leaned.x, 1.0, -leaned.y));
float down = max(-view.y, 0.18), through = max(deep, 0.0) * (1.0 + 0.55 * (1.0 / down - 1.0));
vec3 pool = lerp(vec3(0.034, 0.05, 0.024), vec3(0.012, 0.03, 0.022), saturate(deep * 0.75)), blue = lerp(vec3(0.09, 0.21, 0.2), vec3(0.008, 0.075, 0.12), saturate(deep * 0.3));
vec3 body = lerp(pool, blue, saturate(sandy * 1.2)) * day;
float above = smoothstep(10.0, 55.0, far), hides = 1.0 - exp(-through * lerp(1.05, 0.55, sandy) * (1.0 + 1.6 * above));
hides = max(hides, 0.42 * above * smoothstep(0.0, 0.12, deep));
float bent = (h - 0.5) * 1.5 * middling * (1.0 - 0.6 * slack);
float wet = (0.5 + 0.55 * bent) * smoothstep(0.0, 0.05, deep) * (1.0 - 0.6 * sandy);
hides = max(hides, wet);
vec3 bounced = reflect(view, n);
bounced.y = max(abs(bounced.y), 0.02);
bounced = normalize(bounced);
float fresnel = 0.035 + 0.965 * pow(1.0 - saturate(dot_(-view, n)), 5.0);
fresnel = min(fresnel, lerp(0.62, 0.42, quick)) * (1.0 - 0.35 * quick);
float overBank = smoothstep(0.04, 0.42 - 0.24 * slack, bounced.y + 0.12 * (hump - 0.5));
overBank = max(overBank, slack * (0.5 + 0.25 * Noise(q * vec2(0.05, 0.21) + _RiverClock * 0.02)));
vec3 mirrored = lerp(vec3(0.05, 0.062, 0.03) * day, SampleSH(bounced) * 1.1, overBank);
float gleam = pow(saturate(dot_(bounced, sun)), lerp(300.0, 120.0, quick)) * lit * lerp(2.4, 1.6, quick) * (1.0 - _GlintLess);
float lee = i.froth.x, carried = i.froth.y * saturate(1.0 - 0.75 * slack);
float breaks = 0.0, torn = 0.5, white = 0.0;
if (quick > 0.01)
{
float crest = smoothstep(0.4, 0.8, hump * 0.75 + 0.25 * Noise(still * vec2(4.3, 2.6) + 3.0));
breaks = quick * quick * (0.3 + 0.7 * crest) + 0.62 * quick * crest;
}
if (max(max(breaks, churn), max(lee, max(carried, 0.5 - slack))) > 0.012)
{
vec2 stretch = vec2(2.7, 1.05);
float tearA = Noise(a0 * stretch) * 0.5 + Noise(a0 * stretch * 2.7 + 5.0) * 0.3 + Noise(a0 * stretch * 6.9 + 9.0) * 0.2;
float tearB = Noise(b0 * stretch) * 0.5 + Noise(b0 * stretch * 2.7 + 5.0) * 0.3 + Noise(b0 * stretch * 6.9 + 9.0) * 0.2;
torn = lerp(tearA, tearB, flow.share) + 0.14 * (1.0 - abs(flow.share * 2.0 - 1.0)) * 0.3;
float lace = 0.5;
if (fine > 0.002)
lace = lerp(0.5, lerp(Noise(a0 * vec2(21.0, 13.0)), Noise(b0 * vec2(21.0, 13.0)), flow.share) * 0.6 +
lerp(Noise(a0 * vec2(47.0, 31.0)), Noise(b0 * vec2(47.0, 31.0)), flow.share) * 0.4, fine);
float shreds = lerp(0.5, lerp(Noise(a0 * vec2(9.0, 5.0)), Noise(b0 * vec2(9.0, 5.0)), flow.share), middling);
float edge = torn + 0.42 + 0.34 * (shreds - 0.5) + 0.3 * (lace - 0.5);
white = smoothstep(1.03 - 0.56 * breaks, 1.13 - 0.54 * breaks, edge) * saturate(breaks * 1.7) * (0.5 + 0.62 * lace);
if (churn > 0.005)
{
vec2 round_ = q * 1.9 + vec2(t * 0.35, -t * 0.27);
float boil = Noise(round_) * 0.5 + Noise(q * 4.3 - t * 0.8) * 0.3 + Noise(q * 10.0 + t * 1.3) * 0.2;
white = max(white, smoothstep(0.86 - 0.75 * churn, 1.05 - 0.62 * churn, boil + 0.3) * saturate(churn * 1.6) * (0.55 + 0.55 * lace));
}
if (max(lee, carried) > 0.005)
{
vec2 lane = vec2(2.6, 0.27), weave = vec2(0.35 * Noise(still * vec2(0.3, 0.42) + 2.0), 0.0);
vec2 wovenA = (a0 + weave) * lane, wovenB = (b0 + weave) * lane;
float threadA = Noise(wovenA + 13.0) * 0.62 + Noise(wovenA * vec2(3.1, 2.2)) * 0.38;
float threadB = Noise(wovenB + 13.0) * 0.62 + Noise(wovenB * vec2(3.1, 2.2)) * 0.38;
float thread = lerp(threadA, threadB, flow.share), blown = lee * lee * (0.7 + 0.6 * (shreds - 0.3));
float trailing = smoothstep(0.7 - 0.24 * max(sqrt(lee), 0.62 * carried), 0.8 - 0.2 * lee, thread) * saturate(max(lee * 1.6, carried * 0.8));
white = max(white, max(smoothstep(0.42, 0.86, blown), 0.62 * trailing) * (0.55 + 0.5 * lace));
}
float drift = smoothstep(0.66, 0.8, Noise(a0 * vec2(3.1, 0.34)) * (1.0 - flow.share) + Noise(b0 * vec2(3.1, 0.34)) * flow.share) * smoothstep(0.45, 0.75, lace) *
(1.0 - slack) * 0.07;
white = saturate(white + drift * (1.0 - quick));
white *= smoothstep(0.0, 0.035, deep);
float held = 1.0;
if (white * fine > 0.02) held = lerp(Froth(a0, white), Froth(b0, white), flow.share);
white *= lerp(lerp(0.8, 1.0, white), 0.12 + 1.02 * held, fine);
foam *= lerp(1.0, 0.72 + 0.62 * lace + 0.5 * (h - 0.5), fine);
}
foam *= lerp(1.0, struck.shade * lerp(vec3(1.0, 1.0, 1.0), vec3(0.93, 0.8, 0.55), struck.peat), saturate(struck.white * 4.0));
white = max(white, struck.white * smoothstep(0.0, 0.035, deep));
float web = 0.45 * abs(h - 0.5) + abs(Noise(q * 3.1 + leaned * 2.0 + t * 0.31) - 0.5) + abs(Noise(q * 5.3 - t * 0.37 + 11.0) - 0.5);
float danced = pow(saturate(1.0 - web * 1.8), 4.0) * exp(-deep * 1.1) * smoothstep(0.06, 0.34, deep) * lit * middling * (1.0 - 0.7 * quick) * 0.3;
float f = saturate(fresnel) * smoothstep(0.0, 0.06, deep);
float a = 1.0 - (1.0 - hides) * (1.0 - f);
vec3 c = body * hides * (1.0 - f) + mirrored * f + light.color * (gleam * smoothstep(0.0, 0.05, deep) + danced * vec3(0.5, 0.47, 0.36) * (1.0 - f));
float milky = struck.milk * smoothstep(0.02, 0.3, deep) * (1.0 - white);
c = lerp(c, foam * lerp(vec3(0.4, 0.56, 0.52), vec3(0.42, 0.36, 0.22), struck.peat), milky);
a = lerp(a, 1.0, milky);
c = lerp(c, foam, white * 0.92);
a = lerp(a, 1.0, white * 0.92);
float ribbed = 0.0;
if (sandy > 0.3 && deep < 0.9 && middling > 0.0) ribbed = (Ribs(q) - 0.45) * smoothstep(0.3, 0.7, sandy) * middling * (1.0 - quick);
float trough = ribbed * smoothstep(0.02, 0.1, deep) * exp(-deep * 2.6) * (1.0 - white);
a = saturate(a + 0.3 * max(-trough, 0.0));
c += day * vec3(0.12, 0.1, 0.07) * max(trough, 0.0);
float shows = smoothstep(-0.012, 0.03, deep);
c *= shows;
a *= shows;
float brook = saturate(_GlintLess * 4.0), over = -deep, uneven = 0.09 * (Noise(q * 0.8) - 0.5) + 0.03 * (Noise(q * 3.7) - 0.5), up = over + uneven;
float soaked = smoothstep(lerp(0.12, 0.23, sandy), 0.0, up) * (1.0 - shows * lerp(0.3, 0.15, brook * sandy));
float left = 0.0;
if (sandy > 0.35 && over > 0.06)
{
float line_ = smoothstep(0.045, 0.0, abs(up - 0.245)) + 0.45 * smoothstep(0.025, 0.0, abs(up - 0.15));
float bits = smoothstep(0.5, 0.72, Noise(q * vec2(19.0, 23.0)) * 0.6 + Noise(q * 7.0 + 3.0) * 0.5 - 0.1 * (1.0 - line_));
left = line_ * lerp(0.4, bits, middling) * smoothstep(0.35, 0.7, sandy);
}
float ends_ = smoothstep(0.36, 0.31, over) * (1.0 - saturate(i.froth.x));
float skim = soaked * soaked * (0.12 + 0.75 * pow(1.0 - saturate(-view.y), 4.0)) * lerp(0.5, 1.0, sandy);
float darkens = saturate(0.56 * soaked + 0.3 * soaked * max(-ribbed, 0.0) * smoothstep(0.16, 0.0, over)) * ends_;
vec3 film = SampleSH(reflect(view, vec3(0.0, 1.0, 0.0))) * skim * ends_ + vec3(0.045, 0.034, 0.02) * day * left * 0.8 * ends_;
float covers = saturate(max(darkens, left * 0.8 * ends_));
c += film * (1.0 - a);
a = a + (1.0 - a) * covers;
float overSea = smoothstep(0.03 - 0.12 * brook, 0.34 - 0.28 * brook, i.world.y + 0.12 * (Noise(q * 0.7) - 0.5) + 0.05 * (torn - 0.5));
c *= overSea;
a *= overSea;
vec3 cloud = vec3(PeakClouded(0.0, i.world)), clear = vec3(PeakClouded(1.0, i.world)) - cloud;
vec3 seen = vec3(AiredByAt(cloud + clear * clear * c / max(a, 1e-3), i.world));
return vec4(seen, a);
}