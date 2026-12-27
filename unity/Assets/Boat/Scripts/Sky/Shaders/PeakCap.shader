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
            #include "PeakCapForm.hlsl"

            static const float CapNear = 4.0, CapEnds = 0.02, CapFound = 0.985;
            static const float CapFine = 18.0, CapFineFar = 0.0015, CapStride = 3.0, CapSunFirst = 18.0, CapSunGrows = 2.4, CapLightLeast = 0.03;
            static const float CapSkyKept = 0.85, CapDeepens = 0.8, CapSeeps = 0.4, CapFootShade = 0.62,  CapPulled = 0.998;
            static const float3 CapGrey = float3(0.84, 0.98, 1.2);
            static const float CapGreyFoot = 0.52, CapGreyCrown = 0.95;
            static const int CapSteps = 64, CapSunSteps = 3;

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

            float CapToSun(float3 q, float3 toSun)
            {
                float depth = 0.0, step = CapSunFirst, t = 0.0;
                [loop] for (int j = 0; j < CapSunSteps; j++)
                {
                    float local;
                    float3 at = q + toSun * (t + step * 0.5);
                    float envelope = CapEnvelope(at, local);
                    if (envelope >= CapLeast) depth += HeapStuff(envelope, local, CapFlowed(at) * CapGrain(), -1.0) * step * CapStuff(CapTail(at));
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
                float whole = od;
                od = lerp(od, min(od, FluffNoonDeepest), high) * (1.0 + CapDeepens * rim);
                float kept = 1.0 - (1.0 - RimBodyKept) * rim, gold = _CloudGold.x, front = FacesTheSun(mu) * gold, skyKept = lerp(1.0, lerp(CapSkyKept, FrontSkyKept, front), gold);
                float sunlit = lerp(max(exp(-od), FluffFloor * exp(-0.22 * od) * body * kept), GoldInFront(od), front) * phase + rimLobe * exp(-_CloudRim.w * od);
                sunlit = HighSunLit(sunlit, HighSunHeld(phase, sun), whole, HighSunIntoHeart(mu, sun), 0.0);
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
                float3 along, aside, o, l;
                float start, end, begins = -1.0;
                CapAlong(d, along, aside, o, l, start, end);
                if (end <= start) return 0.0;
                float3 lightFrom = _Afterglow.x > 0.0 ? GlowWay(sun, false) : sun, toSun = float3(dot(lightFrom, aside), lightFrom.y, dot(lightFrom, along));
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
                float kept = CapKeptOf(AirSeenAt(i.trueWS));
                float through = HighSunThrough(saturate((transmit - CapEnds) / (1.0 - CapEnds)), lerp(Phase(mu, -0.15), Phase(mu, 0.7), 0.45)) * HighSunBeside(mu, sun);
                light += dot(SunAt(_PeakCapAt.y + _PeakCapAt.w, sun), Luminance709) * _CloudLight * through * (1.0 - i.cast);
                float3 seen = AiredToward(light / max(1.0 - transmit, 1e-4), i.trueWS);
                [branch] if (StarlitShare() > 0.0) seen = Starlit(seen, Atmosphere(d, sun) + NightGlowAt(d));
                return half4(seen, 1.0) * shown * kept;
            }
            ENDHLSL
        }
    }
}
