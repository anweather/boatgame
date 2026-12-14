// The ice wall's face painted and lit (W03), shared by the wall (IceWall.shader) and its mirror in calm water (IceReflect.shader): upright columns of mixed width broken into flat-faced blocks with melted edges and dark joints that stand out or back and throw their shadows on one another (the mirror keeps round-seven's melted mounds), a few deep upright gashes, soft melt bumps and a centimetre grain; weathered ice matte, white and sparkling, blue only in fresh breaks and low down, dirty grey-brown strata across it, granular snow on its shelves and a soft snow cornice along its top; lit by the sun and a whitish sky, light scattered through it coming out blue where the sun does not reach and lifted under cloud, its brightest whites eased short of clipping, its shade along the face worked out from its neighbours; the brash white over blue.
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
    float sparkle;
    float2 grit;
    float shelf;
};

struct IceLump
{
    float h;
    float2 grad;
    float occlusion;
    float groove;
    float tone;
    float hole;
};

float3 IceBump(float2 at)
{
    float2 i = floor(at), f = at - i;
    float2 u = f * f * (3.0 - 2.0 * f), du = 6.0 * f * (1.0 - f);
    float a = IceHash(i.x + i.y * 57.0), b = IceHash(i.x + 1.0 + i.y * 57.0);
    float c = IceHash(i.x + (i.y + 1.0) * 57.0), d = IceHash(i.x + 1.0 + (i.y + 1.0) * 57.0);
    float k = a - b - c + d;
    return float3(a + (b - a) * u.x + (c - a) * u.y + k * u.x * u.y, du.x * (b - a + k * u.y), du.y * (c - a + k * u.x));
}

float3 IceBumps(float2 face, float scale, float seed)
{
    float2x2 turn = float2x2(0.8, -0.6, 0.6, 0.8);
    float3 b = IceBump(mul(turn, face) / scale + seed);
    return float3(b.x - 0.5, mul(b.yz, turn) / scale);
}

float2 IceWarp(float2 face, float2 scale, float seed)
{
    float2 coarse = float2(IceNoise2(face / (scale * 1.7) + seed), IceNoise2(face / (scale * 1.7) + seed + 7.3)) - 0.5;
    float reach = min(scale.x, scale.y);
    float3 fine = IceBumps(face, reach, seed + 3.1);
    return coarse * 0.3 * scale + fine.yz * reach * float2(0.12, 0.2) * reach;
}

IceLump IceLumps(float2 face, float2 scale, float rise, float slope, float bulge, float depth, float width, float seed, float cracked)
{
    float2 q = face + IceWarp(face, scale, seed);
    float2 at = q / scale;
    float2 i = floor(at), f = at - i;
    float reach = min(scale.x, scale.y);
    float d1 = 1e5, d2 = 1e5;
    float2 o1 = f, o2 = f, c1 = i, c2 = i;
    float sum = 0.0, h = 0.0, tone = 0.0, hole = 0.0;
    float2 g = 0.0, dirs = 0.0, hDir = 0.0;
    [unroll] for (int k = 0; k < 9; k++)
    {
        float2 cell = i + float2(k % 3 - 1, k / 3 - 1);
        float2 o = cell - i + 0.1 + IceHash2(cell + seed) * 0.8;
        float2 from = (f - o) * scale;
        float d = length(from);
        if (d < d1) { d2 = d1; o2 = o1; c2 = c1; d1 = d; o1 = o; c1 = cell; }
        else if (d < d2) { d2 = d; o2 = o; c2 = cell; }
        float hash = IceHash(cell.x * 7.31 + cell.y * 13.7 + seed);
        float isHole = step(0.975, frac(hash * 37.17));
        float2 tilt = (frac(hash * float2(91.7, 57.3)) - 0.5) * float2(slope, slope * 0.6);
        float dome = bulge * lerp(0.1, 1.6, frac(hash * 13.71)) / reach;
        float sharp = lerp(1.5, 5.0, frac(hash * 5.17)) / reach;
        float w = exp(-d * sharp);
        float hk = hash * hash * rise - isHole * rise * 1.6 + dot(tilt, from) - dome * d * d;
        float2 dk = from / max(d, 1e-4) * sharp;
        sum += w;
        h += w * hk;
        g += w * (tilt - 2.0 * dome * from);
        dirs += w * dk;
        hDir += w * hk * dk;
        tone += w * hash;
        hole += w * isHole;
    }
    h /= sum;
    g = (g - (hDir - h * dirs)) / sum;
    float2 u = normalize((o2 - o1) * scale + 1e-5);
    float edge = max((d2 - d1) * 0.5, 0.0);
    float split = step(0.75, abs(u.x)) * step(1.0 - cracked, IceHash((c1.x + c2.x) * 5.3 + (c1.y + c2.y) * 17.9 + abs(c1.x - c2.x) * 3.1 + seed));
    float rag = IceNoise2(q / (scale * 0.35) + seed * 0.7);
    float wide = width * lerp(0.4, 1.6, rag);
    float deepHere = depth * lerp(0.6, 1.3, rag) * split;
    float t = saturate(edge / wide);
    float groove = (1.0 - t) * (1.0 - t);
    IceLump lump;
    lump.h = h - deepHere * groove;
    lump.grad = g - deepHere * 0.8 * (1.0 - t) * step(t, 0.999) / wide * u;
    lump.occlusion = saturate(groove * deepHere / max(depth, 1e-3) * 0.9 + hole / sum * 0.5);
    lump.groove = groove * lerp(0.6, 1.0, rag) * split;
    lump.tone = tone / sum;
    lump.hole = saturate(hole / sum * 1.6 - 0.3);
    return lump;
}

#define ICE_COLUMN 9.0

struct IceBlock
{
    float h;
    float2 grad;
    float shadow;
    float crease;
    float tone;
    float slot;
};

float IceColumnEdge(float c, float seed)
{
    return (c + (IceHash(c * 3.71 + seed) - 0.5) * 0.8) * ICE_COLUMN;
}

float4 IceBlockPlane(float c, float x, float y, float left, float seed, out float2 span)
{
    float tall = lerp(6.0, 26.0, IceHash(c * 5.31 + seed));
    float slant = (IceHash(c * 7.13 + seed) - 0.5) * 0.7;
    float shift = IceHash(c * 2.93 + seed);
    float rag = (IceNoise(x / 2.2 + c * 3.0) - 0.5) * 1.6;
    float yr = y + slant * (x - left) + rag;
    float r = floor(yr / tall + shift);
    float hb = IceHash(c * 13.1 + r * 71.7 + seed);
    float bottom = (r - shift) * tall;
    span = float2(bottom + tall, bottom) - slant * (x - left) - rag;
    float stand = (hb - 0.5) * 4.6;
    float along = (frac(hb * 91.7) - 0.5) * 0.6;
    float lean = (frac(hb * 57.3) - 0.45) * 0.6;
    float h = stand + along * (x - left - ICE_COLUMN * 0.5) + lean * (yr - bottom - tall * 0.5);
    return float4(h, along + lean * slant, lean, hb);
}

IceBlock IceBlocks(float2 face, float2 lightAlong, float lightOut, float pixel, float seed)
{
    float x = face.x + (IceNoise(face.y / 9.0 + seed) - 0.5) * 3.0 + (IceNoise(face.y / 2.1 + seed * 2.0) - 0.5) * 0.8 + (IceNoise(face.y / 0.5 + seed) - 0.5) * 0.15;
    float y = face.y;
    float c = floor(x / ICE_COLUMN);
    float left = IceColumnEdge(c, seed), right = IceColumnEdge(c + 1.0, seed);
    if (x < left) { c -= 1.0; right = left; left = IceColumnEdge(c, seed); }
    else if (x > right) { c += 1.0; left = right; right = IceColumnEdge(c + 1.0, seed); }
    float2 span, unused;
    float4 here = IceBlockPlane(c, x, y, left, seed, span);
    float top = span.x;
    float4 atLeft = IceBlockPlane(c - 1.0, left, y, IceColumnEdge(c - 1.0, seed), seed, unused);
    float4 atRight = IceBlockPlane(c + 1.0, right, y, right, seed, unused);
    float4 above = IceBlockPlane(c, x, top + 0.01, left, seed, unused);
    float hereLeft = here.x - here.y * (x - left);
    float hereRight = here.x + here.y * (right - x);
    float hereTop = here.x + here.z * (top - y);
    float stepLeft = atLeft.x - hereLeft, stepRight = atRight.x - hereRight, stepUp = above.x - hereTop;
    float dl = x - left, dr = right - x, du = top - y, dd = y - span.y;
    float soft = 0.06 + pixel * 0.5;
    float outward = max(lightOut, 0.02);
    float shadow = 0.0;
    if (lightAlong.x > 0.0) shadow = max(shadow, saturate((stepRight - dr * outward / lightAlong.x) / soft));
    else shadow = max(shadow, saturate((stepLeft - dl * outward / -lightAlong.x) / soft));
    if (lightAlong.y > 0.0) shadow = max(shadow, saturate((stepUp - du * outward / lightAlong.y) / soft));
    IceBlock b;
    b.h = here.x;
    float melt = 0.55;
    float4 near = saturate(1.0 - float4(dl, dr, du, dd) / melt);
    near *= near;
    b.grad = here.yz + float2(near.x - near.y, near.w - near.z) * 0.9;
    b.shadow = shadow;
    float4 joint = exp(-float4(dl, dr, du, dd) / max(0.22, pixel * 1.5));
    b.crease = saturate(max(stepLeft, 0.0) / (dl + 0.2) * 0.35 + max(stepRight, 0.0) / (dr + 0.2) * 0.35 + max(stepUp, 0.0) / (du + 0.2) * 0.25 + max(max(joint.x, joint.y), max(joint.z, joint.w)) * 0.22);
    b.tone = here.w;
    float slotLeft = step(0.72, IceHash(c * 4.17 + seed)) * lerp(0.3, 1.1, IceHash(c * 9.3 + seed));
    float slotRight = step(0.72, IceHash((c + 1.0) * 4.17 + seed)) * lerp(0.3, 1.1, IceHash((c + 1.0) * 9.3 + seed));
    float ragged = lerp(0.6, 1.4, IceNoise(y / 3.0 + c * 1.7));
    b.slot = max(slotLeft * saturate(1.0 - dl / max(slotLeft * ragged, pixel)), slotRight * saturate(1.0 - dr / max(slotRight * ragged, pixel)));
    return b;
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
    float gashOn = smoothstep(0.45, 0.7, IceNoise(y / 9.0 + gashCell * 7.7)) * step(0.7, IceHash(gashCell * 5.1 + 2.0));
    float gashWide = lerp(0.04, 0.34, IceNoise(y / 1.5 + gashCell * 3.0)) * gashOn + 1e-3;
    float gashT = saturate(abs(gashX) / gashWide);
    float gash = (1.0 - gashT) * gashOn * saturate(gashWide / max(pixel, 1e-4) - 0.5);
    float gashDeep = 1.0;
    grad.x += gashDeep * step(gashT, 0.999) / gashWide * sign(gashX) * gashOn * saturate(gashWide / max(pixel, 1e-4) - 0.5);
    float gashToward = -sign(gashX) * lightAlong.x;
    float gashShadow = gashToward > 0.02 ? saturate((gashDeep * gash - lightOut * (gashWide + abs(gashX)) / gashToward) / 0.2) : 0.0;
    sun *= 1.0 - gashShadow * gashOn;
    sky *= 1.0 - gash * 0.7;
    float blocky = coarse * lerp(0.35, 1.0, rugged);
    IceBlock blocks = (IceBlock)0;
#ifdef ICE_MIRROR
    IceLump l1 = IceLumps(face, float2(3.0, 8.0), 0.9 * rugged, 0.38, 0.35 * rugged, 1.1, 0.45, 17.0, lerp(0.1, 0.22, shattered));
    grad += l1.grad * coarse;
    sky *= 1.0 - l1.occlusion * 0.8 * coarse;
    blocks.tone = l1.tone;
    blocky = 0.0;
#endif
    [branch] if (blocky > 0.0) blocks = IceBlocks(face, lightAlong, lightOut, pixel, 41.0);
    grad += blocks.grad * blocky;
    sun *= 1.0 - blocks.shadow * blocky;
    sky *= 1.0 - blocks.crease * 0.7 * blocky;
    groove = max(gash, saturate(blocks.slot * 1.6) * blocky);
    sky *= 1.0 - saturate(blocks.slot * 1.6) * 0.6 * blocky;
    s.tone = blocks.tone;
    s.shelf = saturate((-blocks.grad.y - 0.11) * 8.0) * blocky;
    float mid = saturate(1.6 - pixel * 10.0);
#ifdef ICE_MIRROR
    mid = 0.0;
#endif
    [branch] if (mid > 0.0)
    {
        float rugged2 = lerp(lerp(0.15, 0.8, smoothstep(0.4, 0.7, IceNoise2(face / float2(7.0, 11.0) + 8.0))), 1.0, shattered) * lerp(1.0, 0.15, slab);
        float3 b1 = IceBumps(face * float2(1.0, 0.6), 1.1, 2.3);
        float3 b2 = IceBumps(face * float2(1.0, 0.75), 0.42, 7.9);
        float2 bumpGrad = b1.yz * float2(1.0, 0.6) * 0.5 + b2.yz * float2(1.0, 0.75) * 0.2;
        grad += bumpGrad * rugged2 * mid * 0.45;
        sky *= 1.0 - saturate(0.5 - b1.x - b2.x * 0.6) * 0.3 * rugged2 * mid;
    }
    float grainy = saturate(1.3 - pixel * 60.0);
#ifdef ICE_MIRROR
    grainy = 0.0;
#endif
    [branch] if (grainy > 0.0)
    {
        grad += IceBumps(face, 0.05, 9.1).yz * 0.014 * grainy;
    }
    float2 grit = floor(face / 0.018);
    float gritOn = step(0.93, IceHash(grit.x * 1.731 + grit.y * 57.3));
    sparkle = gritOn * saturate(1.6 - pixel / 0.018);
    s.grit = (IceHash2(grit + 7.0) - 0.5) * 1.6;
    fluting *= detail;
    float3 tilted = keep * (along * (tilt.x - fl * 0.35 * fluting) + up * tilt.y);
    s.n = normalize(n + tilted - keep * (along * grad.x + up * grad.y));
    s.fresh = step(0.8, IceHash(big.id.x * 7.0 + big.id.y * 13.0 + 5.0)) * keep;
    s.hollow = smoothstep(0.42, 0.18, h0) * keep;
    s.gloss = 0.6 * saturate(s.fresh + slab * saturate(1.0 - y / 35.0)) * keep;
    s.sparkle = sparkle;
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
    ice = lerp(ice, glass, isFresh * (0.35 + 0.25 * grain));
    float weathered = smoothstep(0.4, 0.1, fresh) * (1.0 - s.fresh);
    ice = lerp(ice, half3(0.8, 0.8, 0.79), weathered * (0.15 + 0.25 * IceNoise2(face / float2(30.0, 50.0))));
    float pixel = max(fwidth(x), fwidth(y));
    ice *= lerp(1.0, lerp(0.72, 1.08, IceHash(floor(x / 0.03) * 3.7 + floor(y / 0.03) * 91.1)), saturate(1.6 - pixel / 0.03)) * lerp(1.0, lerp(0.94, 1.04, IceNoise2(face / 0.11)), saturate(1.6 - pixel / 0.11));
    float blotch = IceNoise2(face / float2(11.0, 19.0) + fresh * 17.0) * 0.6 + IceNoise2(face / float2(3.5, 6.0)) * 0.4;
    ice *= lerp(0.95, 1.03, blotch);
    float toned = saturate(1.4 - pixel * 0.6);
    ice = IceStrata(x, y + (s.tone - 0.5) * 3.0 * toned, ice, isFresh);
    float basal = saturate(1.0 - y / 22.0) * smoothstep(0.3, 0.7, IceNoise2(face / float2(9.0, 3.0)));
    ice = lerp(ice, half3(0.4, 0.41, 0.4), basal * 0.55);
    float streak = smoothstep(0.9, 1.0, IceNoise(x / 2.3 + 7.0)) * smoothstep(0.5, 0.8, IceNoise(y / 40.0 + x / 90.0)) * IceNoise2(face / float2(3.0, 25.0)) * saturate(1.0 - y / 90.0);
    ice = lerp(ice, half3(0.58, 0.64, 0.68), streak * 0.35);
    ice = lerp(ice, half3(0.2, 0.42, 0.6), s.hollow * 0.18);
    float low = saturate(1.0 - y / 40.0);
    float blueHere = saturate(isFresh + low * 0.8);
    half3 tint = lerp(half3(0.86, 0.87, 0.88), half3(1.08, 1.08, 1.07), smoothstep(0.08, 0.2, s.tone));
    tint = lerp(tint, lerp(half3(1.04, 1.05, 1.06), half3(0.88, 0.95, 1.0), blueHere), smoothstep(0.72, 0.84, s.tone));
    float across = IceNoise2(face / float2(2.6, 4.5) + s.tone * 9.0) * 0.6 + IceNoise2(face / float2(0.9, 1.6) + s.tone * 5.0) * 0.4;
    tint = lerp(tint, lerp(half3(0.98, 1.0, 1.03), half3(0.56, 0.77, 0.95), blueHere), smoothstep(0.9, 0.96, s.tone) * smoothstep(0.25, 0.75, across));
    ice *= lerp(half3(1.0, 1.0, 1.0), tint, toned * lerp(0.55, 1.0, across));
    float runs = smoothstep(0.55, 0.9, IceNoise2(face / float2(0.7, 9.0) + 3.0)) * smoothstep(0.3, 0.7, IceNoise2(face / float2(6.0, 20.0) + 1.7));
    ice = lerp(ice, half3(0.64, 0.64, 0.62), runs * 0.2 * toned);
    ice *= lerp(0.9, 1.05, IceNoise2(face / float2(0.5, 3.5) + 6.1));
    ice = lerp(ice, half3(0.7, 0.8, 0.87) * lerp(0.9, 1.05, grain), s.slab * lerp(0.1, 0.4, low));
    ice = lerp(ice, half3(0.58, 0.54, 0.48) * lerp(0.85, 1.05, grain), s.dirty * 0.55);
    ice *= lerp(0.93, 1.04, IceNoise2(face / float2(0.45, 0.35)));
    ice = lerp(ice, oldBlue * lerp(0.75, 1.05, grain), saturate(deep));
    float smear = smoothstep(0.45, 0.8, IceNoise2(face / float2(0.9, 7.0) + 5.0)) * smoothstep(0.3, 0.7, IceNoise2(face / float2(6.0, 14.0)));
    ice = lerp(ice, half3(0.47, 0.4, 0.33), saturate(s.groove * 1.3) * saturate(smear + s.dirty * 0.6) * 0.75);
    ice = lerp(ice, half3(0.03, 0.12, 0.18), saturate(pow(s.groove, 1.5) * 0.85 + s.hole * 0.85));
    float notch = saturate(1.0 - abs(y - 3.8) / 3.6);
    ice = lerp(ice, half3(0.06, 0.22, 0.34), notch * 0.75);
    float washed = saturate(1.0 - abs(y - 0.2) / 0.8);
    ice = lerp(ice, half3(0.12, 0.22, 0.25), washed * 0.5);
    float cap = smoothstep(ICE_SNOW_ROW - 0.4, ICE_SNOW_ROW + 0.25, row);
    float ledge = saturate(smoothstep(0.55, 0.85, n.y) * saturate((y - 12.0) / 6.0) + s.shelf * saturate((y - 6.0) / 6.0) * (1.0 - s.slab) * 0.85);
    half3 snow = half3(0.9, 0.91, 0.93) * lerp(0.94, 1.02, IceNoise2(face / float2(2.0, 1.5)));
    return lerp(ice, snow, saturate(cap + ledge));
}

half3 BrashColour(float y, float size, float shade)
{
    half3 side = lerp(half3(0.3, 0.55, 0.72), half3(0.6, 0.76, 0.84), shade);
    half3 top = half3(0.88, 0.9, 0.91) * lerp(0.9, 1.0, shade);
    return lerp(side, top, smoothstep(-0.1, 0.25 * size, y));
}

float IceEdge(float v)
{
    return saturate(v * 8.0 + 0.5);
}

float IceSheltered(float3 shelter)
{
    float3 light = GetMainLight().direction;
    float facing = -light.z;
    float left = light.x < 0.0 ? IceEdge(shelter.x * -light.x - facing) : 0.0;
    float right = light.x > 0.0 ? IceEdge(shelter.y * light.x - facing) : 0.0;
    float above = light.y > 0.0 ? IceEdge(shelter.z * light.y - facing) : 0.0;
    return 1.0 - max(max(left, right), above);
}

float IceTucked(float3 shelter)
{
    return 1.0 - 0.45 * saturate((shelter.x + shelter.y) * 0.25 + shelter.z * 0.5);
}

half3 IceShoulder(half3 c)
{
    half3 over = max(c - 0.78, 0.0);
    return min(c, 0.78) + 0.2 * (1.0 - exp(-over / 0.2));
}

half3 IceLit(float3 p, float3 n, half3 ice, float deep, float hollow, float sunKept, float skyKept, float thin)
{
    Light light = GetMainLight();
    float sunHere = CloudShadow(p.xz);
    float wrap = saturate((dot(n, light.direction) + 0.25) / 1.25);
    float sunLit = wrap * sunHere * sunKept * lerp(1.0, 0.35, deep) * (1.0 - 0.25 * hollow);
    half3 shade = lerp(half3(0.9, 0.95, 1.02), half3(1.0, 1.0, 1.0), sunLit);
    half3 sky = SampleSH(n);
    sky = lerp(sky, dot(sky, half3(0.3, 0.4, 0.3)).xxx, 0.45) * half3(0.98, 0.97, 1.02);
    float facing = saturate(0.45 + 0.7 * n.y + 0.5 * dot(n.xz, normalize(light.direction.xz + 1e-4)));
    float open = (0.4 + 0.6 * facing) * skyKept * skyKept;
    float skyLum = dot(sky, half3(0.3, 0.4, 0.3));
    float unlit = 1.0 - sunLit;
    half3 body = ice * lerp(half3(1.0, 1.0, 1.0), half3(0.76, 0.89, 1.0), unlit * 0.6);
    float clouded = saturate(1.0 - dot(light.color, half3(0.3, 0.4, 0.3)) * sunHere / 0.45);
    half3 lit = light.color * sunLit * 0.8 + sky * (1.85 + 2.4 * clouded) * shade * open * lerp(1.0, 0.6, deep) * (1.0 - 0.25 * hollow) + 0.006;
    half3 fill = light.color * wrap * sunHere * (1.0 - sunKept) * 0.3 * skyKept;
    lit += fill;
    half3 glow = half3(0.05, 0.28, 0.5) * light.color * sunHere * (1.0 - sunLit) * thin * 0.18;
    half3 through = half3(0.06, 0.2, 0.34) * saturate(1.0 - n.y) * saturate(dot(-n, light.direction) + 0.4) * light.color * sunHere;
    half3 scattered = half3(0.07, 0.3, 0.42) * skyLum * (0.35 + 2.7 * clouded) * unlit * lerp(1.6, 1.0, skyKept) * (1.0 - deep * 0.5);
    half3 c = body * lit + glow + through + scattered;
    float whiten = 0.35 * (1.0 - clouded) * sunHere * lerp(0.5, 1.0, skyKept) * (1.0 - deep);
    return IceShoulder(lerp(c, dot(c, half3(0.3, 0.45, 0.25)).xxx * half3(0.98, 1.0, 1.02), whiten));
}

half3 IceLit(float3 p, float3 n, half3 ice, float deep, float hollow, float sunKept, float skyKept)
{
    return IceLit(p, n, ice, deep, hollow, sunKept, skyKept, 0.0);
}

half3 IceLit(float3 p, float3 n, half3 ice, float deep, float hollow)
{
    return IceLit(p, n, ice, deep, hollow, 1.0, 1.0);
}

half3 IceSparkle(float3 p, float3 n, float2 grit, float sparkle, float sunKept)
{
    Light light = GetMainLight();
    float3 along = normalize(float3(1.0, 0.0, 0.0) - n * n.x);
    float3 m = normalize(n + along * grit.x + cross(n, along) * grit.y);
    float3 half_ = normalize(light.direction + normalize(_WorldSpaceCameraPos - p));
    float glint = pow(saturate(dot(m, half_)), 40.0) * 3.0;
    return light.color * glint * sparkle * sunKept * CloudShadow(p.xz) * step(0.0, dot(m, light.direction));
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
