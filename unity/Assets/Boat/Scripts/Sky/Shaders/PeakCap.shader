// The cloud that stands on an island's peak (B148, #1689; drawn by ForestBeacon with the sky's looks, FarCap's solid heaps without them): one thin cloud
// born on the weather slope, whole over the summit and poured down the lee side, where it tears and is gone. It is the stuff of the sky's own heaps
// (HeapStuff) read at a seventh of their size, a real cloud's thickness (CapDense), lit by the sky's sums at a sample, against a low sun as the clouds
// near by are, at any distance, and under an overcast the overcast's own grey. It is marched through a box of its own, so no other pixel pays for it, and ends softly
// at the ground (_PeakCapGround, the peak's heights); nearer land hides it by the depth test (no read of the screen, D20). Over a saddle it is the sea of cloud pouring down the lee side
// (CloudPour.cs, SKY_POUR). With _PeakCap.w at 3 it is a table's cloth instead (TableCloth, brief 407): flat on the top, over the lee rim and down as far as _PeakCapReach.y, by the same heights.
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
            #pragma multi_compile_fragment _ LOW_HAZE
            #pragma multi_compile _ SKY_FLUFF SKY_HEAPS SKY_ALL SKY_MIXED
            #pragma multi_compile_fragment _ SKY_POUR
            #include "SkyCommon.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Random.hlsl"

            float4 _PeakCap, _PeakCapAt, _PeakCapWay, _PeakCapReach;

            static const float CapScale = 7.0, CapNear = 4.0, CapDense = 0.95, CapTailThin = 0.9, CapEnds = 0.02, CapUnder = 0.6, CapHighest = 1.2, CapFound = 0.985;
            static const float CapTailWide = 1.3, CapPours = 0.55, CapPouredBy = 0.4, CapTorn = 0.34, CapTornLee = 1.0, CapLeast = 0.03, CapWhole = 0.4;
            static const float CapFine = 18.0, CapFineFar = 0.0015, CapStride = 3.0, CapSunFirst = 18.0, CapSunGrows = 2.4, CapLightLeast = 0.03, CapMeetsGround = 18.0;
            static const float CapSkyKept = 0.85, CapDeepens = 0.8, CapSeeps = 0.4, CapFootShade = 0.62,  CapPulled = 0.998;
            static const float3 CapGrey = float3(0.84, 0.98, 1.2);
            static const float CapFallKept = 2.2, CapGreyFoot = 0.52, CapGreyCrown = 0.95;
            static const int CapSteps = 64, CapSunSteps = 3;

            static const float ClothCap = 2.5, ClothRim = 290.0, ClothFlat = 25.0, ClothSinks = 1.15, ClothStride = 45.0, ClothThick = 400.0, ClothFiner = 5.0;
            static const float ClothScale = 4.0, ClothTorn = 0.32, ClothTornLow = 1.0;
            static const int ClothReads = 9;

            TEXTURE2D(_PeakCapGround); SAMPLER(sampler_PeakCapGround);
            float4 _PeakCapGroundAt;

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 trueWS : TEXCOORD0;
                nointerpolation float cast : TEXCOORD1;
            };

            float CapUnderCast()
            {
                float whole;
                return SeaOfCloudSeen() ? 0.0 : CastShare(_PeakCapAt.xz, whole);
            }

            Varyings Vert(float4 positionOS : POSITION)
            {
                Varyings o;
                o.trueWS = TransformObjectToWorld(positionOS.xyz);
                o.positionCS = TransformWorldToHClip(EarthBent(o.trueWS));
                o.cast = CapUnderCast();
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

            float2 CapGrounds(float3 q)
            {
                float2 xz = _PeakCapAt.xz + float2(_PeakCapWay.y, -_PeakCapWay.x) * q.x + _PeakCapWay.xy * q.z;
                return SAMPLE_TEXTURE2D_LOD(_PeakCapGround, sampler_PeakCapGround, (xz - _PeakCapGroundAt.xy) / (2.0 * _PeakCapGroundAt.z) + 0.5, 0).rg;
            }

            float CapGroundUp(float3 q)
            {
                return CapGrounds(q).r;
            }

            float ClothUp(float2 q)
            {
                float2 along = _PeakCapWay.xy, aside = float2(along.y, -along.x), xz = _PeakCapAt.xz + aside * q.x + along * q.y;
                return SAMPLE_TEXTURE2D_LOD(_PeakCapGround, sampler_PeakCapGround, (xz - _PeakCapGroundAt.xy) / (2.0 * _PeakCapGroundAt.z) + 0.5, 0).r - _PeakCapAt.y;
            }

            float ClothEnvelope(float3 q, out float local)
            {
                local = 1.0;
                if (q.y > _PeakCapReach.w || q.y < -_PeakCapReach.y) return 0.0;
                float lies = ClothUp(q.xz), upper = lies;
                [loop] for (int k = 1; k <= ClothReads && upper < -ClothFlat; k++)
                {
                    float up = ClothUp(float2(q.x, q.z - ClothStride * k));
                    if (up > -ClothRim) lies = max(lies, up - ClothSinks * ClothStride * k);
                    upper = max(upper, up);
                }
                if (upper <= -ClothRim) return 0.0;
                float2 flowed = CapFlowed(q).xz;
                float lumps = CapBroad(flowed, 700.0, 0.13), torn = 0.6 * CapBroad(flowed + q.y * 0.5, 620.0, 0.57) + 0.4 * CapBroad(flowed - q.y * 0.4, 210.0, 0.23);
                float fallen = saturate(-q.y / _PeakCapReach.y);
                float top = _PeakCapWay.w * (0.45 + 0.75 * lumps) * lerp(1.0, 0.7, fallen), h = (q.y - lies) / top;
                if (h >= 1.0 || q.y < lies - ClothThick) return 0.0;
                local = saturate(h);
                float whole = (1.0 - local * local) * smoothstep(-ClothThick, -0.4 * ClothThick, q.y - lies) * (1.0 - 0.7 * smoothstep(0.4, 1.0, fallen));
                float worn = (torn * 0.6 + lumps * 0.4) * lerp(ClothTorn, ClothTornLow, smoothstep(0.1, 1.0, fallen));
                return saturate(whole * lerp(0.7, 1.4, _PeakCap.x) - worn);
            }

            float CapTail(float3 q)
            {
                return _PeakCap.w > ClothCap ? saturate(-q.y / _PeakCapReach.y) : saturate(q.z / _PeakCapAt.w);
            }

            float CapEnvelope(float3 q, out float local)
            {
                [branch] if (_PeakCap.w > ClothCap) return ClothEnvelope(q, local);
                local = 1.0;
                float wide = _PeakCapWay.z, tall = _PeakCapWay.w, tail = saturate(q.z / _PeakCapAt.w);
                if (q.z < -wide || q.z > _PeakCapAt.w) return 0.0;
                float before = min(q.z, 0.0) / wide, poured = q.y + tall * (CapPours * smoothstep(0.0, CapPouredBy, tail) + 0.45 * before * before);
#ifdef SKY_POUR
                poured = q.y + _PeakCapAt.y - CapGroundUp(q) + tall * 0.3 * before * before;
                tail = pow(tail, CapFallKept);
#endif
                if (abs(q.x) > wide * (1.0 + CapTailWide * tail) || poured > tall * CapHighest || poured < -CapUnder * tall) return 0.0;
                float2 flowed = CapFlowed(q).xz;
                float bend = (CapBroad(flowed, 2600.0, 0.31) - 0.5);
                float across = (q.x - bend * wide * tail) / (wide * lerp(1.0, CapTailWide, tail));
                float round = saturate(1.0 - across * across - before * before);
                if (round <= 0.0) return 0.0;
                round = sqrt(round);
                float lumps = CapBroad(flowed, 520.0, 0.13), torn = CapBroad(flowed + q.y * 0.6, 300.0, 0.57);
                float top = tall * (0.25 + 0.75 * round) * (0.75 + 0.6 * lumps) * lerp(1.0, 0.45, smoothstep(0.0, 0.6, tail));
                float h = poured / top;
                if (h >= 1.0) return 0.0;
                local = saturate(h);
                float whole = round * (1.0 - local * local) * smoothstep(-CapUnder * tall, 0.1 * tall, poured);
                return saturate(whole * lerp(0.8, 1.15, _PeakCap.x) - (torn * 0.6 + lumps * 0.4) * lerp(CapTorn, CapTornLee, smoothstep(0.05, 0.75, tail)) + CapWhole * (1.0 - tail) * whole);
            }

            float CapGrain()
            {
                return _PeakCap.w > ClothCap ? ClothScale : CapScale;
            }

            float CapStuff(float tail)
            {
                return CapDense * _CloudDensity * (1.0 - CapTailThin * tail);
            }

            float CapGround(float3 q)
            {
                if (_PeakCapGroundAt.z <= 0.0) return 1.0;
                float2 up = CapGrounds(q);
                return saturate((q.y + _PeakCapAt.y - (_PeakCap.w > ClothCap ? up.g : up.r)) / CapMeetsGround);
            }

            float CapToSun(float3 q, float3 toSun)
            {
                float depth = 0.0, step = CapSunFirst, t = 0.0;
                [loop] for (int j = 0; j < CapSunSteps; j++)
                {
                    float local;
                    float3 at = q + toSun * (t + step * 0.5);
                    float envelope = CapEnvelope(at, local);
                    if (envelope >= CapLeast) depth += HeapStuffLight(envelope, local, CapFlowed(at) * CapGrain()) * step * CapStuff(CapTail(at));
                    t += step;
                    step *= CapSunGrows;
                }
                return depth;
            }

            float3 CapLateLit(float3 l, float y, float3 d, float3 sun, float mu, float dist, float od, float local, float dens, float kept)
            {
                [branch] if (_Afterglow.x > 0.0) l = GlowComesIn(l, (SeaOfCloudSeen() ? GlowFromAbove(GlowAllRound(d, sun), d, sun, float3(0.0, y, 0.0), dist, exp(-od), local,
                    0.0) : GlowOnCloud(d, sun, float3(0.0, y, 0.0), dist, od, local, 0.0)) * kept);
                [branch] if (Silver > 0.0) l = lerp(l, SilverCloud(mu, od, local, dens, SunAt(y, sun) * _CloudLight * kept), Silver);
                return l;
            }

            float3 CapLit(float y, float3 d, float3 sun, float mu, float od, float local, float cast)
            {
                float phase = lerp(Phase(mu, -0.15), Phase(mu, 0.7), 0.45), body = lerp(1.0, LowSunBody, RaysShown(sun));
                float high = smoothstep(0.3, 0.7, sun.y), rim = _CloudRim.x * GlowLeaves() * smoothstep(0.2, 0.9, mu);
                float rimLobe = rim > 0.0 ? RimComesIn() * GlowLeaves() * _CloudRim.z * Phase(mu, _CloudRim.y) * smoothstep(0.2, 0.5, mu) : 0.0;
                od = lerp(od, min(od, FluffNoonDeepest), high) * (1.0 + CapDeepens * rim);
                float kept = 1.0 - (1.0 - RimBodyKept) * rim, gold = _CloudGold.x, front = FacesTheSun(mu) * gold, skyKept = lerp(1.0, lerp(CapSkyKept, FrontSkyKept, front), gold);
                float sunlit = lerp(max(exp(-od), FluffFloor * exp(-0.22 * od) * body * kept), GoldInFront(od), front) * phase + rimLobe * exp(-_CloudRim.w * od);
                float seep = (1.0 - exp(-0.5 * od)) / (1.0 + 0.35 * od) * CapSeeps;
                float3 ambient = lerp(_AmbientBottom, _AmbientTop, saturate(0.3 + local)) * lerp(CapFootShade, 1.0, saturate(local * 1.4))
                    * (0.6 + 0.4 * exp(-0.3 * od)) * lerp(0.5, 1.0, _SunDim) * skyKept;
                float3 sunAtIt = SunAt(y, sun), sunHere = Golden(sunAtIt, gold, front);
                float neutral = FluffTopWhite * high;
                sunHere = lerp(sunHere, dot(sunHere, Luminance709), neutral);
                ambient = lerp(ambient, dot(ambient, Luminance709) * FluffShadeTint, neutral);
                float3 l = GoldHeld(sunHere * _CloudLight * (sunlit + seep * body * skyKept) + ambient, gold, front);
                l *= 1.0 + GatherTopLift * saturate(local * 1.6 - 0.5) * smoothstep(0.25, 0.6, sun.y);
                float3 grey = dot(_AmbientTop, Luminance709) * CapGrey * lerp(CapGreyFoot, CapGreyCrown, saturate(local + 0.4 * exp(-0.5 * od)));
                return lerp(l, grey, cast);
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
                float finer = _PeakCap.w > ClothCap ? ClothFiner : 1.8;
                float fine = max(CapFine + start * CapFineFar, (end - start) / (CapSteps * finer)), t = start + fine * InterleavedGradientNoise(i.positionCS.xy, 0), transmit = 1.0, mu = dot(d, sun);
                float3 light = 0.0, last = 0.0;
                bool lit = false;
                float first = t;
                int close = 0;
                [loop] for (int k = 0; k < CapSteps; k++)
                {
                    if (t > end || transmit < CapEnds) break;
                    float local;
                    float3 q = o + l * t;
                    float envelope = CapEnvelope(q, local);
                    [branch] if (envelope < CapLeast)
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
                    float ground = CapGround(q);
                    if (ground <= 0.0) break;
                    float dens = HeapStuff(envelope, local, CapFlowed(q) * CapGrain(), t * CapNear) * ground;
                    [branch] if (dens > 0.001)
                    {
                        float tr = exp(-dens * CapStuff(CapTail(q)) * fine), share = transmit * (1.0 - tr);
                        [branch] if (!lit || share >= CapLightLeast)
                        {
                            float y = q.y + _PeakCapAt.y, od = CapToSun(q, toSun);
                            last = CapLateLit(CapLit(y, d, sun, mu, od, local, i.cast), y, d, sun, mu, t, od, local, dens, 1.0 - i.cast);
                            lit = true;
                        }
                        light += share * last;
                        transmit *= tr;
                        if (begins < 0.0 && transmit < CapFound) begins = t;
                    }
                    t += fine;
                }
                float4 front = TransformWorldToHClip(_WorldSpaceCameraPos + (EarthBent(_WorldSpaceCameraPos + d * (begins > 0.0 ? begins : end)) - _WorldSpaceCameraPos) * CapPulled);
                depth = front.z / front.w;
                float shown = saturate((1.0 - transmit) / (1.0 - CapEnds)), dist = length(i.trueWS - _WorldSpaceCameraPos);
                float kept = (0.4 + 0.6 * AirSeenAt(i.trueWS)) * (_PeakCap.z > 0.0 ? smoothstep(_PeakCap.z * 0.5, _PeakCap.z * 2.0, distance(_PeakCapAt.xyz, _WorldSpaceCameraPos)) : 1.0);
                float3 seen = AiredToward(light / max(1.0 - transmit, 1e-4), i.trueWS);
                [branch] if (StarlitShare() > 0.0) seen = Starlit(seen, Atmosphere(d, sun) + NightGlowAt(d));
                return half4(seen, 1.0) * shown * kept;
            }
            ENDHLSL
        }
    }
}
