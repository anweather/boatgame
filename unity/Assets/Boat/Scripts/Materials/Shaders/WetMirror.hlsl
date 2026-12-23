// The mirror in a town's puddles (#1110), one step over the picture once everything solid is drawn: a pixel that lies on the ground (its height WetGround's own) in a hollow that
// holds water sees the picture itself upside down, its ray followed up through the depth picture (WetSteps looks, then halved to a hit), so stalls, caps, people and lit windows stand
// doubled in the water with no second drawing of the town; where the ray leaves the picture or finds nothing, the sky's own light if the rain's roof says it is open there, a cap's
// dark underside if it is not, and the lamps by their places (KitWetLamps), which are most of what a night street mirrors and hang higher than the picture shows. Drops ring it
// (KitRings). Where a film runs over the way in the rain the same mirror lies thinner and blurred along the ground's own slope, in patches, and on whatever else lies level under the
// open sky, a quay's boards above all. WetLampAir is the soft ball of lit wet air round each lamp, from the same list, thicker in fog.
#ifndef BOAT_WET_MIRROR_INCLUDED
#define BOAT_WET_MIRROR_INCLUDED

static const int WetSteps = 30, WetHalvings = 5;
static const float WetMirrorReach = 60.0;
float4 _KitWetSkyHigh, _KitWetSkyLow, _KitWetUnder;
float _KitWetMist;

float WetEyeDepth(float2 uv)
{
    return LinearEyeDepth(SampleSceneDepth(uv), _ZBufferParams);
}

float3 WetOnScreen(float3 at)
{
    float4 clip = BentClip(at);
    float2 uv = clip.xy / clip.w * 0.5 + 0.5;
#if UNITY_UV_STARTS_AT_TOP
    uv.y = 1.0 - uv.y;
#endif
    return float3(uv, clip.w);
}

half3 WetBeyond(float3 at, float3 way)
{
    float up = saturate(way.y);
    half3 sky = lerp(_KitWetSkyLow.rgb, _KitWetSkyHigh.rgb, 1.0 - pow(1.0 - up, 2.4));
    float open = 0.0;
    [unroll] for (int k = 0; k < 3; k++) open += KitRainOpen(at + way * (k == 0 ? 6.0 : k == 1 ? 14.0 : 26.0), float3(0, 1, 0));
    return lerp(_KitWetUnder.rgb, sky, open / 3.0);
}

half4 WetSeen(float3 at, float3 way, float blur)
{
    float from = 0.05, last = 0.0;
    float reach = 0.12;
    for (int k = 0; k < WetSteps; k++)
    {
        float along = from + reach * (k + 0.5);
        reach *= 1.1;
        if (along > WetMirrorReach) break;
        float3 seen = WetOnScreen(at + way * along);
        if (seen.z <= 0.05 || any(seen.xy <= 0.0) || any(seen.xy >= 1.0)) break;
        float behind = seen.z - WetEyeDepth(seen.xy);
        if (behind > 0.0 && behind < 0.4 + 1.3 * (along - last))
        {
            float a = last, b = along;
            for (int j = 0; j < WetHalvings; j++)
            {
                float mid = 0.5 * (a + b);
                seen = WetOnScreen(at + way * mid);
                if (seen.z > WetEyeDepth(seen.xy)) b = mid;
                else a = mid;
            }
            seen = WetOnScreen(at + way * b);
            float2 edge = min(seen.xy, 1.0 - seen.xy);
            float spread = blur * b / seen.z;
            half3 sum = 0.0;
            [unroll] for (int t = -2; t <= 2; t++) sum += min(SampleSceneColor(saturate(seen.xy + float2(0.12 * (t % 2), 0.5 * t) * spread)), 4.0) * (3 - abs(t));
            return half4(sum / 9.0, saturate(edge.x * 14.0) * saturate(edge.y * 10.0));
        }
        last = along;
    }
    return 0.0;
}

half4 WetMirror(float3 at, float level)
{
    if (_KitWetOn < 0.5 || max(_KitWet.w, _KitWet.z) <= 0.0) return 0.0;
    float4 water = KitGroundWaterAt(at.xz);
    bool boards = abs(at.y - water.z) > KitGroundNear;
    if (boards && (level < 0.985 || at.y > _WorldSpaceCameraPos.y)) return 0.0;
    float open = KitRainOpen(at, float3(0, 1, 0));
    float near = (boards ? 0.8 : saturate((KitGroundNear - abs(at.y - water.z)) / 0.03)) * saturate(open * 1.6);
    if (near <= 0.01) return 0.0;
    float pool = boards ? 0.0 : KitPoolAt(water.x, at.xz) * near;
    float sheet = saturate(smoothstep(0.35, 0.75, KitWetNoise(at.xz / 1.3 + 2.7) * 0.65 + KitWetNoise(at.xz / 0.37 + 8.1) * 0.35) * 0.75 + (boards ? 0.25 : water.y)) * _KitWet.z * near * (1.0 - pool);
    if (pool + sheet <= 0.01) return 0.0;
    float3 to = at - _WorldSpaceCameraPos;
    float far = length(to);
    float2 ring = KitRings(at.xz, _KitWetNow.x * open, far) * 0.3;
    float2 breath = (float2(KitWetNoise(at.xz / 0.5 + _KitWetNow.y * 0.5), KitWetNoise(at.xz / 0.5 + 7.0 - _KitWetNow.y * 0.4)) - 0.5) * 0.02;
    float3 still = normalize(float3(-ring.x - breath.x, 1.0, -ring.y - breath.y)), run = boards ? float3(0, 1, 0) : KitGroundFacing(at.xz);
    float2 rough = 0.025 * KitWetSlope(at.xz / 0.21) * saturate(1.6 - far / 14.0);
    run = normalize(run + float3(rough.x, 0.0, rough.y));
    float3 n = normalize(lerp(run, still, saturate(pool / (pool + sheet))));
    float3 toEye = -to / far, way = reflect(-toEye, n);
    way.y = max(way.y, 0.02);
    float facing = saturate(dot(n, toEye)), fresnel = 0.03 + 0.97 * pow(1.0 - facing, 5.0);
    half4 seen = WetSeen(at, way, lerp(0.16, 0.012, saturate(pool / (pool + sheet))));
    half3 beyond = WetBeyond(at, way);
    half3 lamps = KitWetLamps(at, n, toEye, lerp(0.86, 0.95, saturate(pool / (pool + sheet))), 1.0) / max(fresnel, 1e-3);
    half3 mirrored = lerp(beyond, seen.rgb, seen.a) + lamps * (1.0 - 0.35 * seen.a);
    float share = saturate(fresnel * 1.25 + 0.05) * (pool + 0.7 * sheet);
    return half4(mirrored, share);
}

half3 WetLampAir(float3 way, float away)
{
    half3 sum = 0.0;
    if (_KitWetOn < 0.5 || _KitWetMist <= 0.0) return sum;
    for (int k = 0; k < (int)_KitWetLampCount; k++)
    {
        float3 to = _KitWetLampAt[k].xyz - _WorldSpaceCameraPos;
        float along = dot(to, way), off = sqrt(max(dot(to, to) - along * along, 0.0004)) + 0.3;
        float lit = (atan((away - along) / off) + atan(along / off)) / off;
        sum += _KitWetLampColour[k].rgb * (4.0 * _KitWetLampAt[k].w * _KitWetLampAt[k].w * max(lit, 0.0) * exp(-_KitWetMist * 0.2 * length(to)));
    }
    return sum * (_KitWetMist * _KitWetNow.w);
}

#endif
