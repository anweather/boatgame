// The ice wall's face painted and lit (W03), shared by the wall (IceWall.shader) and its mirror in calm water (IceReflect.shader): fractured facets, vertical fluting and shadowed hollows at several scales bending the light; old blocks white and weathered, fresh breaks glassy and deep blue, dirty grey-brown strata across them, blue in its crevasses, notch and shade; a soft snow cornice along its top; the brash white over blue.
#ifndef BOAT_ICE_FACE_INCLUDED
#define BOAT_ICE_FACE_INCLUDED

#define ICE_SNOW_ROW 14.0

float2 IceHash2(float2 c)
{
    return float2(IceHash(c.x * 17.0 + c.y * 131.0 + 3.0), IceHash(c.x * 59.0 + c.y * 23.0 + 11.0));
}

struct IceCell
{
    float2 id;
    float edge;
    float2 toward;
};

IceCell IceCells(float2 at)
{
    float2 i = floor(at - 0.5), f = at - i;
    float near = 8.0, second = 8.0;
    float2 nearAt = f, secondAt = f + 1.0;
    float2 best = i;
    [unroll] for (int y = 0; y <= 1; y++)
    [unroll] for (int x = 0; x <= 1; x++)
    {
        float2 c = float2(x, y);
        float2 o = c + 0.15 + IceHash2(i + c) * 0.7;
        float d = length(o - f);
        if (d < near) { second = near; secondAt = nearAt; near = d; nearAt = o; best = i + c; }
        else if (d < second) { second = d; secondAt = o; }
    }
    IceCell cell;
    cell.id = best;
    cell.edge = second - near;
    cell.toward = normalize(secondAt - nearAt + 1e-5);
    return cell;
}

float IceFlutes(float x, float y)
{
    float bend = IceNoise(y / 23.0) * 2.0;
    float wobble = IceNoise(x / 9.0) * 2.5;
    return (1.0 - abs(sin(x * 0.61 + bend + wobble))) * 0.35 + (1.0 - abs(sin(x * 0.23 + bend * 1.7 + 1.3 + wobble * 0.4))) * 0.9 + (1.0 - abs(sin(x * 0.083 + bend * 0.6 + 4.1))) * 1.2;
}

struct IceSurface
{
    float3 n;
    float fresh;
    float hollow;
    float gloss;
    float sun;
    float sky;
    float groove;
    float tone;
    float hole;
    float slab;
    float dirty;
};

struct IceLump
{
    float h;
    float2 grad;
    float shadow;
    float occlusion;
    float groove;
    float tone;
    float hole;
};

float2 IceWarp(float2 face, float2 scale, float seed)
{
    float2 coarse = float2(IceNoise2(face / (scale * 1.7) + seed), IceNoise2(face / (scale * 1.7) + seed + 7.3)) - 0.5;
    float2 fine = float2(IceNoise2(face / (scale * 0.22) + seed + 3.1), IceNoise2(face / (scale * 0.22) + seed + 11.7)) - 0.5;
    return (coarse * 0.3 + fine * 0.14) * scale;
}

float2 IceWarpOnce(float2 face, float2 scale, float seed)
{
    float2 fine = float2(IceNoise2(face / (scale * 0.3) + seed + 3.1), IceNoise2(face / (scale * 0.3) + seed + 11.7)) - 0.5;
    return fine * 0.2 * scale;
}

IceLump IceLumps(float2 face, float2 scale, float rise, float slope, float bulge, float depth, float width, float2 lightAlong, float lightOut, float seed, bool ragged)
{
    float2 q = face + (ragged ? IceWarp(face, scale, seed) : IceWarpOnce(face, scale, seed));
    float2 at = q / scale;
    float2 i = floor(at - 0.5), f = at - i;
    float d1 = 1e5, d2 = 1e5;
    float2 o1 = f, o2 = f, c1 = i, c2 = i;
    [unroll] for (int y = 0; y <= 1; y++)
    [unroll] for (int x = 0; x <= 1; x++)
    {
        float2 c = float2(x, y);
        float2 o = c + 0.15 + IceHash2(i + c + seed) * 0.7;
        float d = length((o - f) * scale);
        if (d < d1) { d2 = d1; o2 = o1; c2 = c1; d1 = d; o1 = o; c1 = i + c; }
        else if (d < d2) { d2 = d; o2 = o; c2 = i + c; }
    }
    float2 u = normalize((o2 - o1) * scale + 1e-5);
    float edge = max(dot(((o1 + o2) * 0.5 - f) * scale, u), 0.0);
    float hashA = IceHash(c1.x * 7.31 + c1.y * 13.7 + seed), hashB = IceHash(c2.x * 7.31 + c2.y * 13.7 + seed);
    float holeA = step(0.96, frac(hashA * 37.17)), holeB = step(0.96, frac(hashB * 37.17));
    float2 tiltA = (IceHash2(c1 * 1.37 + seed + 5.0) - 0.5) * float2(slope, slope * 0.6);
    float2 tiltB = (IceHash2(c2 * 1.37 + seed + 5.0) - 0.5) * float2(slope, slope * 0.6);
    float baseA = hashA * hashA * rise - holeA * rise * 1.6, baseB = hashB * hashB * rise - holeB * rise * 1.6;
    float split = step(0.65, IceHash((c1.x + c2.x) * 5.3 + (c1.y + c2.y) * 17.9 + abs(c1.x - c2.x) * 3.1 + seed));
    float rag = IceNoise2(q / (scale * 0.35) + seed * 0.7);
    float wide = width * lerp(0.35, 1.7, rag);
    float deepHere = depth * lerp(0.55, 1.35, rag) * lerp(0.12, 1.0, split);
    float t = saturate(edge / wide);
    float groove = 1.0 - t;
    float2 fromMiddle = (f - o1) * scale;
    float bulgeA = bulge * lerp(0.25, 1.4, frac(hashA * 13.71)), bulgeB = bulge * lerp(0.25, 1.4, frac(hashB * 13.71));
    float h = baseA + dot(tiltA, fromMiddle) - bulgeA * d1 - deepHere * groove;
    float topB = baseB + dot(tiltB, (f - o2) * scale) - bulgeB * d2;
    IceLump lump;
    lump.h = h;
    lump.grad = tiltA - bulgeA * fromMiddle / max(d1, 1e-4) - deepHere * step(t, 0.999) / wide * u;
    float toward = dot(lightAlong, u);
    float gain = lightOut * (edge + wide) / max(toward, 1e-3);
    lump.shadow = toward > 0.02 ? saturate((topB - h - gain) / (depth * 0.3 + rise * 0.1)) : 0.0;
    lump.occlusion = saturate(groove * groove * 0.9 * deepHere / depth + saturate((topB - h) / (rise + depth)) * 0.3 + holeA * 0.4);
    lump.groove = groove * lerp(0.5, 1.0, rag) * split;
    lump.tone = hashA;
    lump.hole = holeA * saturate(edge / (0.3 * min(scale.x, scale.y)));
    return lump;
}

IceSurface IceShaped(float x, float y, float3 n, float row)
{
    IceSurface s;
    float2 face = float2(x, y);
    float3 along = normalize(float3(1.0, 0.0, 0.0) - n * n.x);
    float3 up = normalize(cross(n, along) * sign(cross(n, along).y + 1e-4));
    IceCell big = IceCells(face / float2(16.0, 34.0));
    float2 tiltBig = IceHash2(big.id + 31.0) - 0.5;
    float fluting = smoothstep(0.35, 0.7, IceNoise2(face / float2(55.0, 80.0))) * saturate((y - 8.0) / 10.0);
    float fl = (IceFlutes(x + 0.2, y) - IceFlutes(x - 0.2, y)) / 0.4;
    float pixel = max(fwidth(x), fwidth(y));
    float detail = saturate(1.6 - pixel * 1.2);
    float2 tilt = tiltBig * 0.24;
    float h0 = IceNoise2(face / float2(13.0, 17.0)) * 0.6 + IceNoise2(face / float2(4.0, 5.0)) * 0.4;
    float3 light = GetMainLight().direction;
    float2 lightAlong = float2(dot(light, along), dot(light, up));
    float lightOut = dot(light, n);
    float cap = smoothstep(ICE_SNOW_ROW - 0.4, ICE_SNOW_ROW + 0.2, row);
    float keep = (1.0 - cap);
    float2 grad = 0.0;
    float sun = 1.0, sky = 1.0, groove = 0.0, hole = 0.0, sparkle = 0.0;
    float coarse = saturate(1.6 - pixel * 3.0);
    float region = IceNoise2(face / float2(90.0, 120.0) + 21.0) * 0.75 + IceNoise2(face / float2(30.0, 40.0) + 2.0) * 0.25;
    float slab = smoothstep(0.42, 0.2, region), shattered = smoothstep(0.55, 0.78, region);
    float dirty = smoothstep(0.55, 0.85, IceNoise2(face / float2(70.0, 55.0) + 5.0));
    float rugged = lerp(0.35, 1.0, smoothstep(0.3, 0.7, IceNoise2(face / float2(22.0, 30.0) + 3.3))) * lerp(1.0, 0.2, slab);
    rugged = lerp(rugged, 1.0, shattered);
    float gx = x + (IceNoise(y / 3.0 + 4.1) - 0.5) * 1.2 + (IceNoise(y / 0.8 + 9.0) - 0.5) * 0.35;
    float gashCell = floor(gx / 4.0);
    float gashX = gx - (gashCell + 0.2 + 0.6 * IceHash(gashCell * 3.3 + 1.0)) * 4.0;
    float gashOn = smoothstep(0.45, 0.7, IceNoise(y / 9.0 + gashCell * 7.7)) * step(0.35, IceHash(gashCell * 5.1 + 2.0));
    float gashWide = lerp(0.04, 0.34, IceNoise(y / 1.5 + gashCell * 3.0)) * gashOn + 1e-3;
    float gashT = saturate(abs(gashX) / gashWide);
    float gash = (1.0 - gashT) * gashOn * saturate(gashWide / max(pixel, 1e-4) - 0.5);
    float gashDeep = 1.0;
    grad.x += gashDeep * step(gashT, 0.999) / gashWide * sign(gashX) * gashOn * saturate(gashWide / max(pixel, 1e-4) - 0.5);
    float gashToward = -sign(gashX) * lightAlong.x;
    float gashShadow = gashToward > 0.02 ? saturate((gashDeep * gash - lightOut * (gashWide + abs(gashX)) / gashToward) / 0.2) : 0.0;
    sun *= 1.0 - gashShadow * gashOn;
    sky *= 1.0 - gash * 0.7;
    IceLump l1 = IceLumps(face, float2(2.4, 8.0), 0.9 * rugged, 0.3, 0.3 * rugged, 0.7 * rugged, 0.3, lightAlong, lightOut, 17.0, true);
    grad += l1.grad * coarse;
    sun *= 1.0 - l1.shadow * coarse;
    sky *= 1.0 - l1.occlusion * 0.8 * coarse;
    groove = max(l1.groove * coarse, gash);
    hole = l1.hole;
    s.tone = l1.tone;
    float mid = saturate(1.6 - pixel * 10.0);
    [branch] if (mid > 0.0)
    {
        float rugged2 = lerp(lerp(0.2, 1.0, smoothstep(0.35, 0.65, IceNoise2(face / float2(7.0, 11.0) + 8.0))), 1.0, shattered) * lerp(1.0, 0.15, slab);
        IceLump l2 = IceLumps(face, float2(0.8, 2.1), 0.3 * rugged2, 0.25 * rugged2, 0.3 * rugged2, 0.25 * rugged2, 0.12, lightAlong, lightOut, 41.0, false);
        grad += l2.grad * mid;
        sun *= 1.0 - l2.shadow * mid * (1.0 - 0.5 * l1.shadow);
        sky *= 1.0 - l2.occlusion * 0.7 * mid;
        groove = max(groove, l2.groove * 0.4 * mid);
        float fine = saturate(1.6 - pixel * 32.0);
        [branch] if (fine > 0.0)
        {
            IceLump l3 = IceLumps(face, float2(0.26, 0.62), 0.09, 0.15, 0.12, 0.02, 0.03, lightAlong, lightOut, 73.0, false);
            grad += l3.grad * fine;
            sun *= 1.0 - l3.shadow * fine * 0.5;
            sky *= 1.0 - l3.occlusion * 0.35 * fine;
            
            sparkle = step(0.9, l3.tone) * fine;
        }
    }
    fluting *= detail;
    float3 tilted = keep * (along * (tilt.x - fl * 0.35 * fluting) + up * tilt.y);
    s.n = normalize(n + tilted - keep * (along * grad.x + up * grad.y));
    s.fresh = step(0.8, IceHash(big.id.x * 7.0 + big.id.y * 13.0 + 5.0)) * keep;
    s.hollow = smoothstep(0.42, 0.18, h0) * keep;
    s.gloss = (0.6 * saturate(s.fresh + slab) + sparkle * 0.6) * keep;
    s.slab = slab * keep;
    s.dirty = dirty * keep;
    s.sun = lerp(1.0, sun, keep);
    s.sky = lerp(1.0, sky, keep);
    s.groove = groove * keep;
    s.hole = hole * coarse * keep;
    return s;
}

half3 IceStrata(float x, float y, half3 ice, float fresh)
{
    float warp = IceNoise(x / 140.0) * 6.0 + IceNoise(x / 37.0) * 1.5 + x * 0.004;
    float dirt = 0.0;
    [unroll] for (int i = 0; i < 6; i++)
    {
        float at = 9.0 + i * 17.0 + IceHash(i * 7.0 + 2.0) * 9.0 + warp;
        float thick = 2.6 + 5.0 * IceHash(i * 11.0 + 5.0);
        float strength = 0.35 + 0.65 * IceHash(i * 3.0 + 1.0);
        float d = abs(y - at);
        dirt = max(dirt, (1.0 - smoothstep(thick * 0.6, thick, d + (IceNoise2(float2(x / 9.0, y / 3.0)) - 0.5) * thick * 0.35)) * strength * (0.6 + 0.4 * IceNoise2(float2(x / 70.0, y / 6.0))));
    }
    return lerp(ice, half3(0.5, 0.45, 0.42), dirt * 0.85 * (1.0 - 0.6 * fresh) * lerp(0.75, 1.1, IceNoise2(float2(x / 1.6, y / 0.9))));
}

half3 FaceColour(float x, float y, float deep, float fresh, float3 n, IceSurface s, float row)
{
    float2 face = float2(x, y);
    float grain = IceNoise2(face / float2(1.7, 1.3)) * 0.4 + IceNoise2(face / float2(5.0, 4.0)) * 0.3 + IceNoise2(face / float2(17.0, 13.0)) * 0.3;
    half3 white = half3(0.88, 0.9, 0.91);
    half3 oldBlue = half3(0.16, 0.4, 0.62);
    half3 glass = half3(0.42, 0.66, 0.83);
    half3 ice = white * lerp(0.86, 1.04, grain);
    float isFresh = saturate(smoothstep(0.72, 0.82, fresh) + s.fresh);
    ice = lerp(ice, glass, isFresh * (0.45 + 0.3 * grain));
    float weathered = smoothstep(0.4, 0.1, fresh) * (1.0 - s.fresh);
    ice = lerp(ice, half3(0.76, 0.77, 0.76), weathered * (0.3 + 0.3 * IceNoise2(face / float2(30.0, 50.0))));
    float blotch = IceNoise2(face / float2(11.0, 19.0) + fresh * 17.0) * 0.6 + IceNoise2(face / float2(3.5, 6.0)) * 0.4;
    ice *= lerp(0.95, 1.03, blotch);
    float toned = saturate(1.4 - max(fwidth(x), fwidth(y)) * 0.6);
    ice = IceStrata(x, y + (s.tone - 0.5) * 3.0 * toned, ice, isFresh);
    float basal = saturate(1.0 - y / 22.0) * smoothstep(0.3, 0.7, IceNoise2(face / float2(9.0, 3.0)));
    ice = lerp(ice, half3(0.4, 0.41, 0.4), basal * 0.55);
    float streak = smoothstep(0.9, 1.0, IceNoise(x / 2.3 + 7.0)) * smoothstep(0.5, 0.8, IceNoise(y / 40.0 + x / 90.0)) * IceNoise2(face / float2(3.0, 25.0)) * saturate(1.0 - y / 90.0);
    ice = lerp(ice, half3(0.58, 0.64, 0.68), streak * 0.35);
    ice = lerp(ice, half3(0.2, 0.42, 0.6), s.hollow * 0.18);
    half3 tint = s.tone < 0.18 ? half3(0.86, 0.86, 0.82) : (s.tone < 0.6 ? half3(1.1, 1.09, 1.07) : (s.tone < 0.86 ? half3(0.8, 0.92, 1.0) : half3(0.55, 0.76, 0.95)));
    ice *= lerp(half3(1.0, 1.0, 1.0), tint, toned);
    ice = lerp(ice, half3(0.5, 0.7, 0.86) * lerp(0.9, 1.05, grain), s.slab * 0.7);
    ice = lerp(ice, half3(0.58, 0.54, 0.48) * lerp(0.85, 1.05, grain), s.dirty * 0.55);
    ice *= lerp(0.93, 1.04, IceNoise2(face / float2(0.45, 0.35)));
    ice = lerp(ice, oldBlue * lerp(0.75, 1.05, grain), saturate(deep));
    float smear = smoothstep(0.45, 0.8, IceNoise2(face / float2(0.9, 7.0) + 5.0)) * smoothstep(0.3, 0.7, IceNoise2(face / float2(6.0, 14.0)));
    ice = lerp(ice, half3(0.47, 0.4, 0.33), saturate(s.groove * 1.3) * saturate(smear + s.dirty * 0.6) * 0.75);
    ice = lerp(ice, half3(0.04, 0.18, 0.25), saturate(pow(s.groove, 1.5) * 0.85 + s.hole * 0.5));
    float notch = saturate(1.0 - abs(y - 3.8) / 3.6);
    ice = lerp(ice, half3(0.06, 0.22, 0.34), notch * 0.75);
    float washed = saturate(1.0 - abs(y - 0.2) / 0.8);
    ice = lerp(ice, half3(0.12, 0.22, 0.25), washed * 0.5);
    float cap = smoothstep(ICE_SNOW_ROW - 0.4, ICE_SNOW_ROW + 0.25, row);
    float ledge = smoothstep(0.55, 0.85, n.y) * saturate((y - 12.0) / 6.0);
    half3 snow = half3(0.95, 0.96, 0.98) * lerp(0.94, 1.02, IceNoise2(face / float2(2.0, 1.5)));
    return lerp(ice, snow, saturate(cap + ledge));
}

half3 BrashColour(float y, float size, float shade)
{
    half3 side = lerp(half3(0.3, 0.55, 0.72), half3(0.6, 0.76, 0.84), shade);
    half3 top = half3(0.88, 0.9, 0.91) * lerp(0.9, 1.0, shade);
    return lerp(side, top, smoothstep(-0.1, 0.25 * size, y));
}

float IceSheltered(float3 shelter)
{
    float3 light = GetMainLight().direction;
    float facing = -light.z;
    float left = light.x < 0.0 ? saturate((shelter.x * -light.x - facing) * 6.0) : 0.0;
    float right = light.x > 0.0 ? saturate((shelter.y * light.x - facing) * 6.0) : 0.0;
    float above = light.y > 0.0 ? saturate((shelter.z * light.y - facing) * 6.0) : 0.0;
    return 1.0 - max(max(left, right), above);
}

float IceTucked(float3 shelter)
{
    return 1.0 - 0.45 * saturate((shelter.x + shelter.y) * 0.25 + shelter.z * 0.5);
}

half3 IceLit(float3 p, float3 n, half3 ice, float deep, float hollow, float sunKept, float skyKept, float thin)
{
    Light light = GetMainLight();
    float sunHere = CloudShadow(p.xz);
    float wrap = saturate((dot(n, light.direction) + 0.05) / 1.05);
    float sunLit = wrap * sunHere * sunKept * lerp(1.0, 0.35, deep) * (1.0 - 0.25 * hollow);
    half3 shade = lerp(half3(0.6, 0.78, 1.05), half3(1.0, 1.0, 1.0), sunLit);
    half3 sky = SampleSH(n);
    sky = lerp(sky, dot(sky, half3(0.3, 0.4, 0.3)).xxx, 0.15) * half3(0.96, 0.94, 1.04);
    float facing = saturate(0.45 + 0.7 * n.y + 0.5 * dot(n.xz, normalize(light.direction.xz + 1e-4)));
    float open = (0.2 + 0.8 * facing * facing) * skyKept * skyKept;
    half3 body = ice * lerp(half3(1.0, 1.0, 1.0), half3(0.86, 0.95, 1.0), (1.0 - sunLit) * 0.6);
    half3 lit = light.color * sunLit + sky * 1.6 * shade * open * lerp(1.0, 0.6, deep) * (1.0 - 0.25 * hollow) + 0.006;
    half3 fill = light.color * wrap * sunHere * (1.0 - sunKept) * 0.3 * skyKept;
    lit += fill;
    half3 glow = half3(0.05, 0.28, 0.5) * light.color * sunHere * (1.0 - sunLit) * thin * 0.18;
    half3 through = half3(0.06, 0.2, 0.34) * saturate(1.0 - n.y) * saturate(dot(-n, light.direction) + 0.4) * light.color * sunHere;
    return body * lit + glow + through;
}

half3 IceLit(float3 p, float3 n, half3 ice, float deep, float hollow, float sunKept, float skyKept)
{
    return IceLit(p, n, ice, deep, hollow, sunKept, skyKept, 0.0);
}

half3 IceLit(float3 p, float3 n, half3 ice, float deep, float hollow)
{
    return IceLit(p, n, ice, deep, hollow, 1.0, 1.0);
}

half3 IceGlint(float3 p, float3 n, float gloss)
{
    Light light = GetMainLight();
    float3 view = normalize(_WorldSpaceCameraPos - p);
    float3 half_ = normalize(light.direction + view);
    float facing = saturate(dot(n, half_));
    float glint = pow(facing, 24.0) * 0.22 + pow(facing, 140.0) * 1.8;
    return light.color * glint * gloss * CloudShadow(p.xz) * step(0.0, dot(n, light.direction));
}

#endif
