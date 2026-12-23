// A dinosaur's hide from its place on the animal at rest (Beast.shader): scales as cells, creases that run round a limb where the skin
// folds, the bars and flecks cut sharp and ragged from the corners' marks, a coat's strands, a vane's barbs, an eye.
#ifndef BEAST_HIDE_INCLUDED
#define BEAST_HIDE_INCLUDED

struct Hide
{
    half3 colour;
    float height;
    float open;
    float gloss;
    float tight;
    float thin;
};

float3 HideHash(float3 p)
{
    p = frac(p * float3(0.1031, 0.1030, 0.0973));
    p += dot(p, p.yxz + 33.33);
    return frac((p.xxy + p.yxx) * p.zyx);
}

float HideNoise(float3 p)
{
    float3 i = floor(p), f = frac(p);
    f = f * f * (3.0 - 2.0 * f);
    float4 a = float4(HideHash(i).x, HideHash(i + float3(1, 0, 0)).x, HideHash(i + float3(0, 1, 0)).x, HideHash(i + float3(1, 1, 0)).x);
    float4 b = float4(HideHash(i + float3(0, 0, 1)).x, HideHash(i + float3(1, 0, 1)).x, HideHash(i + float3(0, 1, 1)).x, HideHash(i + float3(1, 1, 1)).x);
    float4 c = lerp(a, b, f.z);
    float2 d = lerp(c.xy, c.zw, f.y);
    return lerp(d.x, d.y, f.x);
}

float2 HideCells(float3 p)
{
    float3 i = floor(p), f = p - i;
    float near = 9.0, next = 9.0;
    for (int z = -1; z <= 1; z++)
        for (int y = -1; y <= 1; y++)
            for (int x = -1; x <= 1; x++)
            {
                float3 g = float3(x, y, z), o = g + HideHash(i + g) * 0.8 + 0.1 - f;
                float d = dot(o, o);
                next = min(next, max(near, d));
                near = min(near, d);
            }
    return sqrt(float2(near, next));
}

Hide Skinned(float3 rest, float3 n, float4 mark, half3 base, float away, float metre)
{
    Hide h;
    float near = saturate(1.6 - away * metre / 420.0), mid = saturate(1.5 - away * metre / 2600.0);
    float rough = HideNoise(rest * metre * 0.55), broad = HideNoise(rest * metre * 0.12);
    float ragged = (rough - 0.5) * 0.35 * mid;
    float bar = smoothstep(-0.09, 0.09, mark.x + ragged), fleck = smoothstep(-0.03, 0.045, mark.y + ragged * 0.3);
    float2 cells = near > 0.0 ? HideCells(rest * metre * float3(1.0, 1.15, 0.85)) : float2(0.3, 0.6);
    float2 small = near > 0.3 ? HideCells(rest * metre * 3.1) : float2(0.3, 0.6);
    float plate = smoothstep(0.02, 0.3, cells.y - cells.x), grain = smoothstep(0.0, 0.35, small.y - small.x);
    float lines = rest.y * metre * 0.62 + (rough - 0.5) * 2.2 + rest.z * metre * 0.14;
    float crease = pow(abs(sin(lines * 1.7)), 0.45) * lerp(1.0, pow(abs(sin(lines * 0.61 + 1.3)), 0.3), 0.6);
    float deep = mark.z * mid;
    h.colour = base * (0.8 + 0.42 * broad) * lerp(1.0, 0.86 + 0.28 * rough, mid);
    h.colour *= lerp(half3(1, 1, 1), _BarColour.rgb, bar * 0.9);
    h.colour *= lerp(half3(1, 1, 1), _FleckColour.rgb, fleck * (1.0 - bar) * 0.75);
    h.colour *= lerp(1.0, (0.72 + 0.28 * plate) * (0.78 + 0.22 * grain), near * 0.85) * lerp(1.0, 0.6 + 0.4 * crease, deep);
    h.height = ((plate * 0.04 + grain * 0.022) * near / metre + crease * 0.2 * deep / metre + rough * 0.12 * mid / metre);
    h.open = lerp(1.0, 0.55 + 0.45 * crease, deep * 0.8);
    h.gloss = 0.045 * (0.4 + 0.6 * plate);
    h.tight = 14.0;
    h.thin = 0.0;
    return h;
}

Hide Feathered(float3 rest, float3 n, float4 mark, half3 base, float away, float metre)
{
    Hide h;
    float near = saturate(1.6 - away / 14.0), mid = saturate(1.5 - away / 60.0);
    float rough = HideNoise(rest * 34.0), broad = HideNoise(rest * 7.0);
    float2 cells = HideCells(float3(rest.x, rest.y + rest.z * 0.25, rest.z * 0.5) * 26.0);
    float lap = saturate((cells.y - cells.x) * 1.6), round = saturate(1.1 - cells.x);
    float strands = HideNoise(float3(rest.x * 210.0, rest.y * 210.0, rest.z * 38.0));
    float bar = smoothstep(-0.12, 0.12, mark.x + (rough - 0.5) * 0.6), fleck = smoothstep(-0.04, 0.05, mark.y + (rough - 0.5) * 0.12);
    h.colour = base * (0.72 + 0.5 * broad) * lerp(1.0, 0.7 + 0.6 * strands, mid * 0.8) * lerp(1.0, 0.8 + 0.28 * lap * round, mid * 0.6);
    h.colour *= lerp(half3(1, 1, 1), _BarColour.rgb, bar * 0.92);
    h.colour *= lerp(half3(1, 1, 1), _FleckColour.rgb, fleck * (1.0 - bar) * 0.8);
    h.height = (round * lap * 0.003 * mid + strands * 0.003 * near);
    h.open = lerp(1.0, 0.75 + 0.25 * lap, mid);
    h.gloss = 0.05;
    h.tight = 9.0;
    h.thin = 0.12;
    return h;
}

Hide Laid(float3 rest, float3 n, float4 mark, half3 base, float away, float shiver)
{
    Hide h;
    h.colour = base;
    h.open = 1.0;
    h.thin = 0.0;
    h.height = 0.0;
    float near = saturate(1.6 - away / 22.0);
    if (mark.w < 5.5)
    {
        float r = length(rest.xz);
        h.height = shiver * 0.0045 * sin(r * 46.0 - _EffectTime * 21.0) * near + 0.0006 * near * HideNoise(float3(rest.xz * 9.0, _EffectTime * 0.7));
        h.gloss = 3.0;
        h.tight = 420.0;
        return h;
    }
    if (mark.w < 6.5)
    {
        float lumps = HideNoise(rest * 16.0) * 0.6 + HideNoise(rest * 41.0) * 0.4;
        h.colour = base * (0.7 + 0.6 * lumps);
        h.height = lumps * 0.012 * near;
        h.gloss = 0.05 + 0.3 * saturate(1.0 - base.r * 9.0);
        h.tight = 38.0;
        return h;
    }
    h.colour = base * (0.8 + 0.4 * HideNoise(rest * 3.0));
    h.gloss = 0.08;
    h.tight = 20.0;
    h.thin = 1.0;
    return h;
}

Hide HideAt(float3 rest, float3 n, float4 mark, half3 base, float away, float metre)
{
    Hide h;
    if (mark.w < 0.5) return Skinned(rest, n, mark, base, away, metre);
    if (mark.w > 4.5) return Laid(rest, n, mark, base, away, metre);
    if (mark.w > 2.5 && mark.w < 3.5) return Feathered(rest, n, mark, base, away, metre);
    h.colour = base;
    h.height = 0.0;
    h.open = 1.0;
    h.gloss = 0.12;
    h.tight = 40.0;
    h.thin = 0.0;
    if (mark.w < 1.5)
    {
        float side = abs(n.x), up = n.y, ahead = n.z - 0.18;
        float round = sqrt(up * up + ahead * ahead), pupil = smoothstep(0.03, -0.03, length(float2(ahead * 3.1, up)) - 0.55) * step(0.3, side);
        float iris = 0.6 + 0.8 * HideNoise(float3(atan2(up, ahead) * 7.0, round * 5.0, 1.0));
        h.colour = lerp(base * iris * lerp(1.6, 0.25, smoothstep(0.45, 0.8, round)), half3(0.004, 0.004, 0.005), pupil);
        h.gloss = 2.2;
        h.tight = 260.0;
    }
    else if (mark.w < 2.5) h.colour *= 0.7 + 0.6 * HideNoise(float3(rest.x * 30.0, rest.y * 30.0, rest.z * 8.0));
    else
    {
        float barbs = 0.5 + 0.5 * sin((mark.z * 60.0 - abs(mark.y) * 14.0)), shaft = smoothstep(0.1, 0.02, abs(mark.y));
        float bar = mark.x > 3.0 ? 0.0 : smoothstep(-0.1, 0.1, sin(mark.z * 17.0 + mark.x * 6.0) - 0.25);
        float near = saturate(1.6 - away / 9.0);
        h.colour *= lerp(1.0, 0.72 + 0.4 * barbs, near) * lerp(half3(1, 1, 1), _BarColour.rgb, bar * 0.85);
        h.colour = lerp(h.colour, h.colour * 1.6 + 0.02, shaft * 0.6 * near);
        h.gloss = 0.1;
        h.tight = 18.0;
        h.thin = 0.8;
    }
    return h;
}

float3 HideBump(float3 n, float3 p, float height)
{
    float3 dx = ddx(p), dy = ddy(p), rx = cross(dy, n), ry = cross(n, dx);
    float det = dot(dx, rx), hx = ddx(height), hy = ddy(height);
    float3 slope = sign(det) * (hx * rx + hy * ry);
    float3 bent = abs(det) * n - slope;
    return dot(bent, bent) > 1e-20 ? normalize(lerp(n, normalize(bent), 0.85)) : n;
}

#endif
