// The cloud cap on an island's peak and its stream downwind (B148), as the same soft stuff as the fair sky's banks (with -cloud-fluff, in
// place of FarCap's solid heaps, whose own outlines showed as scribbled loops; ForestBeacon draws the one or the other): a heap a seventh
// the size of the sky's banks (CapScale: the heaps' own body and edge, HeapStuff, read in a world seven times as large), a dome over the
// peak trailing downwind and parting into shreds, marched through a box round it, lit as the heaps are, drawn at the depth where the look
// enters it, so nearer land hides it by the depth test and the peak stands in it (no read of the screen, D20), and thinned by the air.
Shader "Boat/Peak Cap"
{
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-20" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite Off
            ZTest LEqual
            Cull Front

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ SKY_FLUFF SKY_HEAPS SKY_ALL SKY_MIXED
            #include "SkyCommon.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Random.hlsl"

            float4 _PeakCap, _PeakCapAt, _PeakCapWay, _PeakCapReach;

            static const float CapScale = 7.0, CapNear = 4.0, CapThick = 1.0, CapEnds = 0.02, CapTailWide = 0.7, CapTailTall = 0.5, CapParts = 0.8, CapUnder = 0.25;
            static const float CapFine = 11.0, CapFineFar = 0.004, CapStride = 3.0, CapRimKept = 0.35, CapUnderCast = 0.92, CapLitThrough = 0.3, CapBegins = 0.8;
            static const float CapPulled = 0.998;
            static const float3 CapSkyUnderCast = float3(0.6, 0.5, 0.36);
            static const int CapSteps = 110, CapSunSteps = 5;

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 trueWS : TEXCOORD0;
                nointerpolation float4 light : TEXCOORD1;
            };

            Varyings Vert(float4 positionOS : POSITION)
            {
                Varyings o;
                o.trueWS = TransformObjectToWorld(positionOS.xyz);
                o.positionCS = TransformWorldToHClip(EarthBent(o.trueWS));
                float whole, cast = CastShare(_PeakCapAt.xz, whole);
                o.light = 1.0 - float4(CapSkyUnderCast, CapUnderCast) * cast;
                return o;
            }

            float CapBroad(float2 xz, float size, float slice)
            {
                return SAMPLE_TEXTURE3D_LOD(_CloudShape, sampler_CloudShape, float3(xz.x / size, slice, xz.y / size), 1.0).r;
            }

            float3 CapFlowed(float3 q)
            {
                return float3(q.x + _PeakCap.w * 977.0, q.y, q.z - _PeakCap.y);
            }

            float CapEnvelope(float3 q, out float local)
            {
                local = 1.0;
                float wide = _PeakCapWay.z, tall = _PeakCapWay.w, tail = saturate(q.z / _PeakCapAt.w);
                if (q.y < -CapUnder * tall || q.y > tall * 1.5 || q.z < -wide || q.z > _PeakCapAt.w) return 0.0;
                float2 flowed = CapFlowed(q).xz;
                float bend = (CapBroad(flowed, 3600.0, 0.31) - 0.5) * 2.0, heaps = smoothstep(0.3, 0.7, CapBroad(flowed, 1200.0, 0.67));
                float across = (q.x - bend * wide * 1.2 * tail) / (wide * lerp(1.0, CapTailWide, tail) * (0.7 + 0.5 * heaps));
                float before = q.z < 0.0 ? q.z / wide : 0.0;
                float round = saturate(1.0 - across * across - before * before);
                if (round <= 0.0) return 0.0;
                round = sqrt(round);
                float lumps = CapBroad(flowed, 600.0, 0.13) - 0.5;
                float top = tall * (0.1 + 0.9 * round * sqrt(round)) * (1.0 + lumps * 0.5) * lerp(1.0, CapTailTall, tail) * lerp(lerp(0.75, 0.35, tail), 1.35, heaps);
                float h = q.y / top;
                if (h >= 1.0) return 0.0;
                local = saturate(h);
                return round * (1.0 - local * local * local) * smoothstep(-CapUnder * tall, 0.15 * tall, q.y + lumps * 0.5 * tall)
                    * (1.0 - smoothstep(0.15, 1.0, tail + (0.5 - heaps) * CapParts)) * lerp(0.8, 1.15, _PeakCap.x);
            }

            float CapToSun(float3 q, float3 toSun)
            {
                float depth = 0.0, step = 60.0 / CapScale, t = 0.0;
                [loop] for (int j = 0; j < CapSunSteps; j++)
                {
                    t += step;
                    float local;
                    float3 at = q + toSun * t;
                    float envelope = CapEnvelope(at, local);
                    if (envelope >= 0.03) depth += HeapStuffLight(envelope, local, CapFlowed(at) * CapScale) * step;
                    step *= 1.9;
                }
                return depth * CapScale * _CloudDensity * CapThick;
            }

            float3 CapLateLit(float3 l, float y, float3 d, float3 sun, float mu, float dist, float od, float local, float dens, float kept)
            {
                [branch] if (_Afterglow.x > 0.0) l = GlowComesIn(l, GlowOnCloud(d, sun, float3(0.0, y, 0.0), dist, od, local, 0.0, false) * kept);
                [branch] if (Silver > 0.0) l = lerp(l, SilverCloud(mu, od, local, dens, SunAt(y, sun) * _CloudLight * kept), Silver);
                return l;
            }

            float3 CapLit(float y, float3 d, float3 sun, float mu, float od, float local, float4 shaded)
            {
                float phase = lerp(Phase(mu, -0.15), Phase(mu, 0.7), 0.45), body = lerp(1.0, LowSunBody, RaysShown(sun));
                float low = 1.0 - smoothstep(0.1, 0.35, sun.y), high = smoothstep(0.3, 0.7, sun.y);
                float rim = _CloudRim.x * GlowLeaves() * smoothstep(0.2, 0.9, mu), rimLobe = rim > 0.0 ? RimComesIn() * GlowLeaves() * CapRimKept * _CloudRim.z * Phase(mu, _CloudRim.y)
                    * smoothstep(0.2, 0.5, mu) : 0.0;
                od *= 1.0 + FluffShade * smoothstep(0.3, 1.5, od);
                od = lerp(od, min(od, FluffNoonDeepest), high);
                od *= 1.0 + FluffLowShade * low * smoothstep(0.15, 1.0, od);
                float kept = 1.0 - (1.0 - RimBodyKept) * rim;
                od *= 1.0 + RimDeepens * rim;
                float gold = _CloudGold.x, front = FacesTheSun(mu) * gold, skyKept = lerp(1.0, lerp(_CloudGold.y, FrontSkyKept, front), gold);
                float sunlit = lerp(max(exp(-od), FluffFloor * exp(-0.22 * od) * body * kept * lerp(1.0, _CloudGold.y, gold)), GoldInFront(od), front) * phase + rimLobe * exp(-_CloudRim.w * od);
                float seep = (1.0 - exp(-0.5 * od)) / (1.0 + 0.35 * od) * 0.4;
                float3 ambient = lerp(_AmbientBottom, _AmbientTop, saturate(local * 1.2)) * (FluffHollow + (1.0 - FluffHollow) * saturate(local * 1.5))
                    * lerp(GatherBaseDark, 1.0, saturate(local * 2.5)) * (0.45 + 0.55 * exp(-0.1 * od)) * lerp(0.5, 1.0, _SunDim);
                ambient *= (SeaValleyDark + (1.0 - SeaValleyDark) * saturate(local * SeaValleyRise)) * skyKept * shaded.rgb;
                float3 sunHere = Golden(SunAt(y, sun), gold, front) * shaded.a;
                float neutral = FluffTopWhite * high;
                sunHere = lerp(sunHere, dot(sunHere, Luminance709), neutral);
                ambient = lerp(ambient, dot(ambient, Luminance709) * FluffShadeTint, neutral);
                float3 l = GoldHeld(sunHere * _CloudLight * (sunlit + seep * body * skyKept) + ambient, gold, front);
                float3 least = _AmbientTop * FluffShadeFloor;
                l += least * saturate(1.0 - dot(l, Luminance709) / max(dot(least, Luminance709) * 3.0, 1e-4));
                l *= lerp(lerp(FluffBaseTint, FluffBaseLowTint, low), 1.0, smoothstep(0.0, FluffGradeTop, local));
                l *= 1.0 + GatherTopLift * saturate(local * 1.6 - 0.5) * smoothstep(0.25, 0.6, sun.y);
                float against = saturate(_CloudRim.x) * gold * smoothstep(0.3, 0.8, mu) * smoothstep(FarHeapSunGone, FarHeapSunSets, sun.y) * GlowLeaves();
                [branch] if (against > 0.0) l = lerp(l, FarHeapLight(float3(0.0, y, 0.0), sun, mu, exp(-CapLitThrough * od)) * shaded.a, against);
                return l;
            }

            half4 Frag(Varyings i, out float depth : SV_Depth) : SV_Target
            {
                depth = i.positionCS.z;
                Silver = _MoonSilver;
                float3 d = normalize(i.trueWS - _WorldSpaceCameraPos), sun = normalize(_SunDirection);
                float3 along = float3(_PeakCapWay.x, 0.0, _PeakCapWay.y), aside = float3(along.z, 0.0, -along.x), from = _WorldSpaceCameraPos - _PeakCapAt.xyz;
                float3 o = float3(dot(from, aside), from.y, dot(from, along)), l = float3(dot(d, aside), d.y, dot(d, along));
                float3 lightFrom = _Afterglow.x > 0.0 ? GlowWay(sun, false) : sun, toSun = float3(dot(lightFrom, aside), lightFrom.y, dot(lightFrom, along));
                float3 inverse = 1.0 / (abs(l) < 1e-5 ? 1e-5 : l), a = (float3(-_PeakCapReach.x, -_PeakCapReach.y, -_PeakCapReach.z) - o) * inverse,
                    b = (float3(_PeakCapReach.x, _PeakCapReach.w, _PeakCapAt.w) - o) * inverse;
                float3 near = min(a, b), far = max(a, b);
                float start = max(max(near.x, max(near.y, near.z)), 0.0);
                float end = min(far.x, min(far.y, far.z)), begins = -1.0;
                if (end <= start) return 0.0;
                float fine = max(CapFine + start * CapFineFar, (end - start) / (CapSteps * 1.6)), t = start + fine * InterleavedGradientNoise(i.positionCS.xy, 0), transmit = 1.0, mu = dot(d, sun);
                float3 light = 0.0;
                float first = t;
                int close = 0;
                [loop] for (int k = 0; k < CapSteps; k++)
                {
                    if (t > end || transmit < CapEnds) break;
                    float local;
                    float3 q = o + l * t;
                    float envelope = CapEnvelope(q, local);
                    [branch] if (envelope < 0.03)
                    {
                        t += close > 0 ? fine : fine * CapStride;
                        close--;
                        continue;
                    }
                    [branch] if (close <= 0 && t > first)
                    {
                        close = (int)CapStride;
                        t = max(t - fine * (CapStride - 1.0), first);
                        continue;
                    }
                    close = (int)CapStride;
                    float dens = HeapStuff(envelope, local, CapFlowed(q) * CapScale, t * CapNear);
                    [branch] if (dens > 0.001)
                    {
                        float tr = exp(-dens * _CloudDensity * CapThick * CapScale * fine);
                        float y = q.y + _PeakCapAt.y, od = CapToSun(q, toSun);
                        float3 lit = CapLit(y, d, sun, mu, od, local, i.light);
                        light += transmit * (1.0 - tr) * CapLateLit(lit, y, d, sun, mu, t, od, local, dens, i.light.a);
                        transmit *= tr;
                        if (begins < 0.0 && transmit < CapBegins) begins = t;
                    }
                    t += fine;
                }
                float4 front = TransformWorldToHClip(_WorldSpaceCameraPos + (EarthBent(_WorldSpaceCameraPos + d * (begins > 0.0 ? begins : end)) - _WorldSpaceCameraPos) * CapPulled);
                depth = front.z / front.w;
                float shown = saturate((1.0 - transmit) / (1.0 - CapEnds)), dist = length(i.trueWS - _WorldSpaceCameraPos);
                float kept = (0.4 + 0.6 * AirSeen(dist)) * (_PeakCap.z > 0.0 ? smoothstep(_PeakCap.z * 0.5, _PeakCap.z * 2.0, distance(_PeakCapAt.xyz, _WorldSpaceCameraPos)) : 1.0);
                float3 seen = AiredToward(light / max(1.0 - transmit, 1e-4), i.trueWS);
                [branch] if (StarlitShare() > 0.0) seen = Starlit(seen, Atmosphere(d, sun) + NightGlowAt(d));
                return half4(seen, 1.0) * shown * kept;
            }
            ENDHLSL
        }
    }
}
