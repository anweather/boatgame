// A river's fall torn (-torn-falls, 597, 612; its shape is LandPlan/Rivers/TornFall's, one sheet that knows how much water hangs at each place), for RiverWater.shader with _RIVER_TORN: glass bent over the lip, then ropes with gaps where the rock shows, their threads moving with the drops themselves, so the pattern stretches as they quicken, and swaying as they fall; white and scattered below a ledge; loose drops in the gaps and past the sides; lit by the sky and the sun, lit through with the sun behind it; and soft puffs of mist turned to the eye where it strikes. How much of a dot is covered is asked first, and a gap asks for no light. What is too small for a dot is not worked out, so from afar only the ropes of the shape itself are left.
#ifndef BOAT_TORN_FALL
#define BOAT_TORN_FALL

TEXTURE2D(_TornPicture);
SAMPLER(sampler_TornPicture);

static const float TornWhole = 24.0, TornPlain = 37.0, TornLeast = 0.012, TornLives = 0.42, TornSpeed = 1.25, TornBig = 0.61, TornSmall = 2.27;

float TornNoise(float2 p)
{
    float2 i = floor(p), f = p - i;
    f = f * f * (3.0 - 2.0 * f);
    float2 x = float2(i.x, i.x + 1.0) * 0.7548777, y = float2(i.y, i.y + 1.0) * 0.5698403;
    float4 h = frac(x.xyxy + y.xxyy);
    h *= h + 33.33;
    h = frac(h * (h + h));
    float2 across = lerp(h.xz, h.yw, f.x);
    return lerp(across.x, across.y, f.y);
}

float TornNear(float3 p) { return smoothstep(TornPlain, TornWhole, distance(p, _WorldSpaceCameraPos)); }

float3 TornPuff(float3 centre, float4 run, float4 way, out float age)
{
    age = frac(_RiverClock * (0.2 + 0.08 * run.z) + run.z * 7.3);
    float size = way.w * (0.65 + 0.85 * age) * TornNear(centre);
    centre += float3(way.x, 0.0, way.y) * (0.7 * age) + float3(0.0, way.w * (0.25 + 0.7 * age), 0.0);
    return centre + UNITY_MATRIX_V[0].xyz * (run.x * size * 1.3) + UNITY_MATRIX_V[1].xyz * (run.y * size);
}

half4 TornMist(Varyings i, half3 sky, half3 sunlight)
{
    float2 q = i.run.xy;
    float age = i.more.w, round_ = saturate(1.0 - dot(q, q));
    [branch] if (round_ <= 0.0) return 0.0;
    float clump = TornNoise(q * 1.7 + i.run.z * 53.0 + float2(0.0, -_RiverClock * 0.4));
    float a = round_ * round_ * (0.35 + 0.9 * clump) * saturate(4.0 * age * (1.0 - age)) * lerp(0.24, 0.52, i.froth.x);
    return half4((1.35 * sky + sunlight * 0.22) * a, a);
}

float TornPath(float since)
{
    float q = max(since, 0.0);
    return TornSpeed * since + 4.905 * q * q;
}

half4 TornWater(Varyings i)
{
    half3 sky = i.sky.rgb;
    Light light = GetMainLight();
    [branch] if (i.run.w > 1.5) return TornMist(i, sky, light.color);
    float since = i.run.y, x = i.more.x, down = i.more.y, edge = i.more.z, struck = i.more.w, peat = i.run.w, foot = i.froth.y;
    [branch] if (edge < -0.6) return 0.0;
    half4 slow = SAMPLE_TEXTURE2D_LOD(_TornPicture, sampler_TornPicture, float2(x * 0.19, (_RiverClock - since) * 0.31), 4.0);
    float broad = max(fwidth(x), fwidth(down)), fallen = smoothstep(0.0, 0.6, down + 0.5 * (slow.b - 0.5)), low = saturate(down * 0.16);
    x += (slow.r - 0.5) * (0.12 + 0.5 * low);
    float turn = _RiverClock / TornLives, first = floor(turn), a = turn - first, second = floor(turn + 0.5), b = turn + 0.5 - second;
    float wa = 1.0 - abs(2.0 * a - 1.0), wb = 1.0 - wa, even = 1.0 / sqrt(wa * wa + wb * wb);
    wa *= even;
    wb *= even;
    float2 atA = float2(x, TornPath(since - a * TornLives)), atB = float2(x, TornPath(since - b * TornLives));
    float2 offA = frac(first * float2(0.7548777, 0.5698403)), offB = frac(second * float2(0.7548777, 0.5698403) + 0.37);
    half4 bigA = SAMPLE_TEXTURE2D(_TornPicture, sampler_TornPicture, atA * TornBig + offA), bigB = SAMPLE_TEXTURE2D(_TornPicture, sampler_TornPicture, atB * TornBig + offB);
    half4 smallA = SAMPLE_TEXTURE2D(_TornPicture, sampler_TornPicture, atA * TornSmall + offB), smallB = SAMPLE_TEXTURE2D(_TornPicture, sampler_TornPicture, atB * TornSmall + offA);
    half4 big = (bigA - 0.5) * wa + (bigB - 0.5) * wb, small_ = (smallA - 0.5) * wa + (smallB - 0.5) * wb;
    float fine = saturate(1.35 - broad * 22.0), lumps = 0.5 + big.r * lerp(0.95, 0.66, fine) + small_.r * 0.68 * fine, drops = max(smallA.g * saturate(wa * 1.6), smallB.g * saturate(wb * 1.6));
    float amount = i.run.x + (slow.g - 0.3) * 0.7 * fallen;
    amount *= smoothstep(-0.35, 0.3, edge + big.r * 0.5);
    float blur = 0.1 + 0.5 * saturate(broad * 5.0);
    float cover = smoothstep(1.0 - amount - blur, 1.0 - amount + blur, lumps), thick = saturate((amount - 0.62) * 1.7);
    float single = smoothstep(0.86 - 0.45 * amount, 0.96 - 0.3 * amount, drops) * smoothstep(0.0, 0.12, amount) * fallen;
    float a_ = max(max(cover, single), thick * 0.9);
    float glassy = (1.0 - fallen) * (1.0 - cover);
    a_ = lerp(a_, 0.45, glassy);
    [branch] if (a_ < TornLeast) return 0.0;
    float3 sun = normalize(_SunDirection.xyz), view = normalize(i.world - _WorldSpaceCameraPos), side = float3(i.place.w, 0.0, -i.place.z);
    half3 sunlight = light.color * GetMainLight(TransformWorldToShadowCoord(i.world)).shadowAttenuation;
    float2 leans = big.ba * 1.3 + small_.ba * 1.1;
    float3 n = normalize(float3(i.place.z, 0.25, i.place.w) - side * (leans.x * 1.6) + float3(0.0, leans.y * 1.6, 0.0));
    float through = pow(saturate(dot(view, sun)), 5.0);
    half3 tint = lerp(half3(0.93, 0.94, 0.94), lerp(half3(0.93, 0.88, 0.76), half3(0.88, 0.68, 0.36), thick), peat);
    half3 c = tint * (sky * (0.3 + 0.35 * n.y + 0.5 * lumps) + sunlight * (0.06 + 0.4 * saturate(dot(n, sun)) * (0.25 + 1.1 * lumps)));
    c += tint * sunlight * (through * (0.9 - 0.45 * thick));
    float3 thrown = reflect(view, n);
    half3 glass = lerp(half3(0.04, 0.07, 0.06), half3(0.09, 0.05, 0.015), peat) * (sky + sunlight * 0.5) + SampleSH(thrown) * 0.12;
    c = lerp(c, glass, glassy);
    return half4(c * a_, a_);
}

#endif
