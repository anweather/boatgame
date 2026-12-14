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
    float2 i = floor(at), f = frac(at);
    float near = 8.0, second = 8.0;
    float2 nearAt = f, secondAt = f + 1.0;
    float2 best = i;
    [unroll] for (int y = -1; y <= 1; y++)
    [unroll] for (int x = -1; x <= 1; x++)
    {
        float2 c = float2(x, y);
        float2 o = c + IceHash2(i + c) * 0.85;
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

IceCell IceCellsFour(float2 at)
{
    float2 i = floor(at - 0.5), f = at - i;
    float near = 8.0, second = 8.0;
    float2 nearAt = f, secondAt = f + 1.0;
    float2 best = i;
    [unroll] for (int y = 0; y <= 1; y++)
    [unroll] for (int x = 0; x <= 1; x++)
    {
        float2 c = float2(x, y);
        float2 o = c + 0.25 + IceHash2(i + c) * 0.5;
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
    float crack;
    float hollow;
    float gloss;
    float cavity;
};

float IceBevel(IceCell cell, float2 scale, float pixel, float wide)
{
    float metres = cell.edge * min(scale.x, scale.y) * 0.5;
    return 1.0 - smoothstep(pixel * 0.75, max(wide, pixel * 1.5), metres);
}

float2 IceBevelTilt(IceCell cell, float2 scale, float pixel, float wide, float strength)
{
    float2 toward = normalize(cell.toward / scale);
    float broken = step(0.5, IceHash(cell.id.x * 13.0 + cell.id.y * 7.0 + scale.x));
    float upright = 0.35 + 0.65 * abs(toward.x);
    return toward * IceBevel(cell, scale, pixel, wide) * strength * broken * upright;
}

float IceCrease(float2 at)
{
    return 1.0 - abs(IceNoise2(at) * 2.0 - 1.0);
}

float2 IceCreased(float2 face, float2 scale)
{
    float2 step_ = scale * 0.18;
    float c0 = IceCrease(face / scale), cx = IceCrease((face + float2(step_.x, 0.0)) / scale), cy = IceCrease((face + float2(0.0, step_.y)) / scale);
    return float2(cx - c0, cy - c0) / 0.18;
}

IceSurface IceShaped(float x, float y, float3 n, float row)
{
    IceSurface s;
    float2 face = float2(x, y);
    float3 along = normalize(float3(1.0, 0.0, 0.0) - n * n.x);
    float3 up = normalize(cross(n, along) * sign(cross(n, along).y + 1e-4));
    IceCell big = IceCells(face / float2(16.0, 34.0));
    IceCell small = IceCells(face / float2(4.5, 12.0));
    float2 tiltBig = IceHash2(big.id + 31.0) - 0.5, tiltSmall = IceHash2(small.id + 7.0) - 0.5;
    float fluting = smoothstep(0.35, 0.7, IceNoise2(face / float2(55.0, 80.0))) * saturate((y - 8.0) / 10.0);
    float fl = (IceFlutes(x + 0.2, y) - IceFlutes(x - 0.2, y)) / 0.4;
    float pixel = max(fwidth(x), fwidth(y));
    float detail = saturate(1.6 - pixel * 1.2);
    float near = saturate(1.6 - pixel * 5.0), nearest = saturate(1.6 - pixel * 16.0), centimetres = saturate(2.0 - pixel * 50.0);
    float2 slab = (frac(face / float2(16.0, 34.0)) - 0.5) * 0.25;
    float2 tilt = (tiltBig + slab) * 0.24 + tiltSmall * 0.2 * (1.0 - 0.5 * fluting) * detail;
    tilt += IceBevelTilt(big, float2(16.0, 34.0), pixel, 0.16, 1.1) * detail;
    tilt += IceBevelTilt(small, float2(4.5, 12.0), pixel, 0.07, 0.55) * detail;
    float sparkle = 0.0;
    [branch] if (near > 0.0)
    {
        IceCell fine = IceCellsFour(face / float2(1.3, 3.6));
        tilt += (IceHash2(fine.id + 53.0) - 0.5) * 0.05 * near * (1.0 - 0.4 * fluting);
        tilt += IceBevelTilt(fine, float2(1.3, 3.6), pixel, 0.03, 0.1) * near;
        [branch] if (nearest > 0.0)
        {
            IceCell finest = IceCellsFour(face / float2(0.4, 1.0));
            tilt += (IceHash2(finest.id + 91.0) - 0.5) * 0.03 * nearest;
            tilt += IceBevelTilt(finest, float2(0.4, 1.0), pixel, 0.012, 0.06) * nearest;
            sparkle = step(0.86, IceHash(finest.id.x * 3.0 + finest.id.y * 41.0)) * nearest;
        }
    }
    float h0 = IceNoise2(face / float2(13.0, 17.0)) * 0.6 + IceNoise2(face / float2(4.0, 5.0)) * 0.4;
    float hx = IceNoise2((face + float2(0.7, 0.0)) / float2(13.0, 17.0)) * 0.6 + IceNoise2((face + float2(0.7, 0.0)) / float2(4.0, 5.0)) * 0.4;
    float hy = IceNoise2((face + float2(0.0, 0.7)) / float2(13.0, 17.0)) * 0.6 + IceNoise2((face + float2(0.0, 0.7)) / float2(4.0, 5.0)) * 0.4;
    float2 bump = float2(1.1, 2.6);
    float b0 = IceNoise2(face / bump), bx = IceNoise2((face + float2(0.25, 0.0)) / bump), by = IceNoise2((face + float2(0.0, 0.25)) / bump);
    tilt += float2(bx - b0, by - b0) * 0.45 * near;
    float cavity = 0.0;
    [branch] if (centimetres > 0.0)
    {
        tilt += (IceCreased(face, float2(0.25, 1.2)) * 0.12 + IceCreased(face, float2(0.08, 0.3)) * 0.05) * centimetres;
        cavity = (smoothstep(0.75, 0.98, IceCrease(face / float2(0.25, 1.2))) * 0.6 + smoothstep(0.8, 0.98, IceCrease(face / float2(0.08, 0.3))) * 0.4) * centimetres;
    }
    float cap = smoothstep(ICE_SNOW_ROW - 0.4, ICE_SNOW_ROW + 0.2, row);
    float keep = (1.0 - cap);
    fluting *= detail;
    s.n = normalize(n + keep * (along * (tilt.x - fl * 0.35 * fluting + (hx - h0) * 2.5) + up * (tilt.y + (hy - h0) * 2.5)));
    s.fresh = step(0.8, IceHash(big.id.x * 7.0 + big.id.y * 13.0 + 5.0)) * keep;
    s.crack = (1.0 - smoothstep(0.01, 0.04, big.edge)) * smoothstep(0.4, 0.6, IceNoise2(face / float2(15.0, 30.0)));
    s.crack *= keep * detail;
    s.hollow = smoothstep(0.42, 0.18, h0) * keep;
    s.gloss = (0.25 + 0.75 * s.fresh + sparkle) * keep;
    s.cavity = saturate(cavity) * keep;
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
    return lerp(ice, half3(0.42, 0.37, 0.31), dirt * 0.85 * (1.0 - 0.6 * fresh) * lerp(0.75, 1.1, IceNoise2(float2(x / 1.6, y / 0.9))));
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
    ice = IceStrata(x, y, ice, isFresh);
    float basal = saturate(1.0 - y / 22.0) * smoothstep(0.3, 0.7, IceNoise2(face / float2(9.0, 3.0)));
    ice = lerp(ice, half3(0.4, 0.41, 0.4), basal * 0.55);
    float streak = smoothstep(0.9, 1.0, IceNoise(x / 2.3 + 7.0)) * smoothstep(0.5, 0.8, IceNoise(y / 40.0 + x / 90.0)) * IceNoise2(face / float2(3.0, 25.0)) * saturate(1.0 - y / 90.0);
    ice = lerp(ice, half3(0.58, 0.64, 0.68), streak * 0.35);
    ice = lerp(ice, half3(0.2, 0.42, 0.6), s.hollow * 0.18);
    ice = lerp(ice, half3(0.3, 0.5, 0.66), 0.18 * s.crack);
    ice *= lerp(0.93, 1.04, IceNoise2(face / float2(0.45, 0.35)));
    ice = lerp(ice, oldBlue * lerp(0.75, 1.05, grain), saturate(deep));
    ice = lerp(ice, ice * half3(0.62, 0.74, 0.86), s.cavity);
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

half3 IceLit(float3 p, float3 n, half3 ice, float deep, float hollow)
{
    Light light = GetMainLight();
    float sunHere = CloudShadow(p.xz);
    float wrap = saturate((dot(n, light.direction) + 0.15) / 1.15);
    float sunLit = wrap * sunHere * lerp(1.0, 0.35, deep) * (1.0 - 0.25 * hollow);
    half3 shade = lerp(half3(0.6, 0.8, 1.06), half3(1.0, 1.0, 1.0), sunLit);
    half3 sky = SampleSH(n);
    sky = lerp(sky, dot(sky, half3(0.3, 0.4, 0.3)).xxx, 0.35);
    float facing = saturate(0.6 + 0.4 * n.y + 0.25 * dot(n.xz, normalize(light.direction.xz + 1e-4)));
    half3 lit = light.color * sunLit + sky * 1.1 * shade * facing * lerp(1.0, 0.6, deep) * (1.0 - 0.25 * hollow) + 0.012;
    half3 through = half3(0.08, 0.24, 0.34) * saturate(1.0 - n.y) * saturate(dot(-n, light.direction) + 0.4) * light.color * sunHere;
    return ice * lit + through;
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
