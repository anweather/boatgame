Shader "Boat/Sea"
{
    // The open sea (Sea.cs): a grid that follows the view, moved by the waves of SeaWaves.hlsl, the
    // same waves the CPU floats boats on (D3, D12). Its surface, near to far:
    //   - ripples: a tiling texture of small waves (Sea.cs paints it from numbers) laid three sizes
    //     deep at unrelated scales and turns, drifting with the wind, rougher the harder it blows;
    //   - the wake's ripples and foam round the view (Wake.cs);
    //   - seeing into the water: the sea is drawn after everything else and shows what is behind it
    //     (a hull, an oar, the bed), bent by the ripples. Light dies with the water it crosses, red
    //     first: down from the sun to the thing (further when the sun is low) and back up to the eye
    //     (further when you look along the surface than straight down, so the masthead sees deepest).
    //     Murk and rain on the water cut it short; the sun's glare off rough water and the sky's
    //     reflection lie over it; foam hides it; in a boat's shadow there is no glare;
    //   - the sky in the water and the sun's glitter, lit by how rough the water is in each pixel (the
    //     ripples too far or too glancing to see one by one), and
    //     its light through the thin tops of the crests;
    //   - things reflected in the water (an island, its palms, a boat), found on the screen;
    //   - the weather over each stretch of water (Sky.cs's regional textures): the sea is dark under a
    //     storm and bright where the sun gets through, rain pocks it, and it is white under a far gale;
    //   - streaks of foam down the wind when it blows hard;
    //   - foam where the crests fold (the waves' Jacobian), whitecaps on the highest crests in a
    //     strong wind, white water over reefs and at the sand.
    Properties
    {
        _Deep ("Deep (not used)", Color) = (0.015, 0.09, 0.14, 1)
        _WaterBright ("How bright the water's own colour is", Range(0, 3)) = 1.1
        _CrestBright ("How bright the light through the crests is", Range(0, 3)) = 1
        _ThroughBright ("How bright the sky's green light through steep waves is", Range(0, 3)) = 1
        _Sand ("The bed's colour (sand)", Color) = (0.8, 0.74, 0.56, 1)
        _Foam ("Foam", Color) = (0.93, 0.96, 0.96, 1)
        _FoamFold ("Foam starts where the Jacobian is under", Range(0, 1.2)) = 0.62
        _Ripple ("Ripple strength", Range(0, 4)) = 1
        _Streaks ("Foam streaks down the wind (off: they read as scratches so far)", Range(0, 1)) = 0
    }
    SubShader
    {
        // After everything solid, so the sea can show it through the water (the camera's opaque and
        // depth textures); it still writes depth, and draws before other see-through things.
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-100" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            ZWrite On
            Cull Off // (the underside is drawn too: seen from below on a dive)
            // Not inside an open hull (HullMask.shader marks it).
            Stencil
            {
                Ref 8
                ReadMask 8
                Comp NotEqual
            }

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            // Forward+ finds reflection probes per pixel: without these the sea reads a stale default sky
            // instead of the sky probe (Sky.cs), and never shows the sunset.
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BLENDING
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BOX_PROJECTION
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "SeaWaves.hlsl"
            #include "CloudShadow.hlsl"
            #include "Underwater.hlsl"
            #include "StarField.hlsl"
            #include "FoamStreaks.hlsl"
            #include "Air.hlsl"

            CBUFFER_START(UnityPerMaterial)
            half4 _Deep, _Sand, _Foam;
            float _WaterBright, _CrestBright, _ThroughBright;
            float _FoamFold, _Ripple, _Streaks;
            float _SeaUnder; // 1 when the view is under the water
            CBUFFER_END

            // Fires near the water (Land/Village): where each is (xyz) and how bright (w; 0: none), and their colour.
            float4 _FireAt[4];
            float4 _FogLook;
            half4 _FireColor;

            // The small waves (Sea.cs): rg a slope (x, z), b a height (0..1); it tiles.
            TEXTURE2D(_SeaDetail);
            SAMPLER(sampler_SeaDetail);
            float4 _SeaWind; // the way the wind blows toward (x, z), its strength (0 calm .. 4 gale), its speed (m/s)
            float4 _SeaDriftA, _SeaDriftB, _SeaDriftC; // how far each layer of ripples has drifted (in tiles)
            // The small waves (SmallWaves.cs): three tiling squares worked out each frame, for slopes with a
            // variance of 1. rg the slope (x, z), b the height, a the squeeze (crests).
            TEXTURE2D(_SeaSmall0); SAMPLER(sampler_SeaSmall0);
            TEXTURE2D(_SeaSmall1);
            TEXTURE2D(_SeaSmall2);
            float4 _SeaSmallSize; // each square's side (m); w: 1 when they are there
            float4 _SeaSmallShiftA, _SeaSmallShiftB; // where the sea's mesh is in each square's repeat (in tiles)
            float4 _SeaSmallOctaves; // the octaves of wavelength each square holds; w: all of them
            // Foam that stays (SeaFoam.cs): a square round the view, in the water's resting places.
            TEXTURE2D(_SeaFoamTex);
            TEXTURE2D(_SeaLace); // foam's pattern (Sea.cs): r big bubbles, g small; 0 on their walls, 1 in their middles
            float4 _SeaFoamFold; // foam starts where the Jacobian is under x, full by x - y
            float _SeaSpeedBy7[7], _SeaFoldBy7[7]; // the wind's speed, and the Jacobian crests break under, at each strength
            float4 _SeaFoamRect; // its corner from the sea mesh's place (x, z); 1 / its side; 1 when there is one
            float _SeaDetailKept[10]; // the share of the small waves' slope variance left in each smaller copy of the texture
            float _SeaMurk; // how fast light dies in the water, against clear water's 1
            float4 _SeaGust[5]; // the gusts' waves (Sea.cs): k x, k z, phase, share
            float _SeaGusts; // how gusty the wind is, 0 to 1
            float4 _SeaSquall, _SeaSquallWay;
            float4 _SeaBreeze4[4], _SeaBreezeWay4[4];
            float4 _SeaFlashAt;
            float4 _SeaFarFlash;
            static const float SharpSkyBelow = 0.03, SharpSkyFade = 0.02, GlassMirrorMost = 0.85, NightMirrorMost = 0.97, NightMirrorPower = 0.6;
            static const float StarSkyWidth = 1.7, StarAside = 2.5, StarsKeptTo = 12.0, StarsGoneAt = 24.0, StarEase = 0.0025, StarSwellShortest = 50.0, StarFoldBy = 2.0, StarSwellShare = 0.5;
            static const float FarFlashBelow = 0.10, FarFlashGone = 0.16, FarFlashCloudInner = 4000.0, FarFlashCloudOuter = 7000.0, FarFlashGlow = 0.1, FarFlashNoBrighter = 1.1;
            static const float FarWhiteMost = 0.35;
            static const float ThroughSteepFrom = 0.08, ThroughSteepFull = 0.25, ThroughCrestFrom = 0.25, ThroughCrestFull = 0.75, ThroughGlancingFrom = 0.35, ThroughGlancingFull = 0.12, ThroughBeyondUp = 0.2, ThroughPathThick = 5.0, ThroughPathThin = 1.5, ThroughGain = 1.4, ThroughGrey = 0.4, ThroughFlash = 0.2, ThroughFarKept = 0.3, ThroughSeaFrom = 1.5, ThroughSeaSpan = 2.0;
            static const float3 ThroughGreenAbsorbs = float3(0.05, 0.0, 0.2);
            static const int HorizonSearch = 12;
            static const float HorizonSearchStep = 5.0;
            static const float HorizonHazeBelow = 0.004, HorizonLandFrom = 1500.0, HorizonMirrorOver = 0.0003, SeaEdgeHazedFrom = 4000.0, SeaEdgeHazedTo = 5800.0;
            float4 _SeaStreakA, _SeaStreakB;
            float4 _SeaCalmBy[64];
            float4 _SeaCalm, _SeaCalmWay;

            // The weather by region (Sky.cs): humidity, tops, storm, overcast; and the high veil, the grey
            // veil, the rain sheet, stratus. A kilometre a texel, round the camera.
            TEXTURE2D(_CloudRegion);
            TEXTURE2D(_CloudRegion2);
            float4 _CloudRegionRect; // x0, z0, 1 / size
            float _CloudBase, _StormMurk;
            static const float SunWayAbove = 700.0, SunWayFarthest = 60000.0, SunWayHighFrom = 0.3, SunWayHighTo = 0.4, SunWayMurkGone = 0.6;

            // The wake round the view (Wake.cs): r the ripples' height (m), b foam.
            TEXTURE2D(_WakeTex);
            TEXTURE2D(_WakeBurst);
            float4 _WakeRect; // the square's corner x, z; 1 / its side; 1 when there is one
            float4 _WakeTexel; // a texel in uv, and in metres

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float4 surf : TEXCOORD2; // Jacobian, the crest's lift (m), distance from the view (m), depth (m)
                float airDist : TEXCOORD3;
                float4 local : TEXCOORD4; // the place from the sea mesh's middle (m): exact far from the world's; zw: where this water rests
                float3 swell : TEXCOORD5;
            };

            // The ripples' slope (dy/dx, dy/dz) and the wake's foam at a place.
            float2 Wake(float2 xz, out float foam)
            {
                foam = 0.0;
                if (_WakeRect.w < 0.5) return 0.0;
                float2 uv = (xz - _WakeRect.xy) * _WakeRect.z;
                float2 e = min(uv, 1.0 - uv);
                float edge = saturate(min(e.x, e.y) * 16.0);
                if (edge <= 0.0) return 0.0;
                float t = _WakeTexel.x;
                float dx = SAMPLE_TEXTURE2D(_WakeTex, sampler_LinearClamp, uv + float2(t, 0)).r - SAMPLE_TEXTURE2D(_WakeTex, sampler_LinearClamp, uv - float2(t, 0)).r;
                float dz = SAMPLE_TEXTURE2D(_WakeTex, sampler_LinearClamp, uv + float2(0, t)).r - SAMPLE_TEXTURE2D(_WakeTex, sampler_LinearClamp, uv - float2(0, t)).r;
                foam = saturate(SAMPLE_TEXTURE2D(_WakeTex, sampler_LinearClamp, uv).b + SAMPLE_TEXTURE2D(_WakeBurst, sampler_LinearClamp, uv).r) * edge;
                return float2(dx, dz) / (2.0 * _WakeTexel.y) * edge;
            }

            // A layer of the small waves: tiles of a size (m), turned by an angle (its cos and sin) so
            // the layers never line up, drifted. Its slope in the world's x and z, and its height.
            float3 Detail(float2 xz, float size, float2 turn, float2 drift)
            {
                float2 uv = float2(xz.x * turn.x - xz.y * turn.y, xz.x * turn.y + xz.y * turn.x) / size + drift;
                float3 t = SAMPLE_TEXTURE2D(_SeaDetail, sampler_SeaDetail, uv).rgb;
                return float3(t.x * turn.x + t.y * turn.y, -t.x * turn.y + t.y * turn.x, t.z);
            }

            // How much of the sun reaches the water under the weather (as Sky.cs dims the sun where you
            // are), and the storm and the rain there.
            float3 Weather(float2 xz)
            {
                if (_CloudRegionRect.z <= 0.0) return float3(1.0, 0.0, 0.0);
                float2 uv = (xz - _CloudRegionRect.xy) * _CloudRegionRect.z;
                float4 a = SAMPLE_TEXTURE2D_LOD(_CloudRegion, sampler_LinearClamp, uv, 0);
                float4 b = SAMPLE_TEXTURE2D_LOD(_CloudRegion2, sampler_LinearClamp, uv, 0);
                float light = lerp(1.0, 0.3, a.b) * lerp(1.0, 0.7, a.a) * lerp(1.0, 0.85, b.r) * lerp(1.0, 0.35, b.g) * lerp(1.0, 0.5, b.b) * lerp(1.0, 0.4, b.a);
                return float3(light, a.b, max(saturate((a.b - 0.35) * 2.5), b.b));
            }

            float SunWayLight(float2 xz, float here, float3 toSun)
            {
                float level = length(toSun.xz);
                float low = (1.0 - smoothstep(SunWayHighFrom, SunWayHighTo, toSun.y)) * (1.0 - saturate(_StormMurk / SunWayMurkGone));
                if (low <= 0.0 || level < 1e-3) return here;
                float reach = min((_CloudBase + SunWayAbove) / max(toSun.y / level, 0.02), SunWayFarthest);
                return max(here, lerp(here, Weather(xz + toSun.xz / level * reach).x, low));
            }

            // How much more or less than its steady speed the wind blows here now (Sea.Gust, the same maths).
            float Gust(float2 xz)
            {
                float n = 0.0;
                for (int i = 0; i < 5; i++) n += _SeaGust[i].w * sin(_SeaGust[i].x * xz.x + _SeaGust[i].y * xz.y + _SeaGust[i].z);
                return max(0.35, 1.0 + _SeaGusts * clamp(n * 2.4, -1.0, 1.4));
            }

            float Squall(float2 xz)
            {
                if (_SeaSquall.w <= 0.0) return 0.0;
                float2 d = xz - _SeaSquall.xy;
                float across = d.x * _SeaSquallWay.y - d.y * _SeaSquallWay.x;
                float up = -dot(d, _SeaSquallWay.xy) - _SeaSquall.z + 5.0 * sin(across * 0.071) + 2.5 * sin(across * 0.23 + 1.3);
                float inside = smoothstep(0.0, 9.0, up) * (1.0 - smoothstep(_SeaSquallWay.w - 14.0, _SeaSquallWay.w, up));
                float side = 1.0 - smoothstep(_SeaSquallWay.z * 0.55, _SeaSquallWay.z, abs(across));
                return inside * side * _SeaSquall.w;
            }

            float BreezeWater(float2 xz)
            {
                float most = 0.0;
                for (int i = 0; i < 4; i++)
                {
                    float4 at = _SeaBreeze4[i], way = _SeaBreezeWay4[i];
                    if (way.w <= 0.0) continue;
                    float2 d = xz - at.xy;
                    float2 local = float2((d.x * way.x + d.y * way.y) / way.z, -d.x * way.y + d.y * way.x);
                    float a = atan2(local.y, local.x);
                    float front = at.w + 45.0 * sin(a * 5.0 + at.x * 0.013) + 20.0 * sin(a * 13.0 + at.y * 0.011);
                    float r = length(local) - at.z;
                    float behind = smoothstep(-20.0, 15.0, r) * (1.0 - smoothstep(front - 90.0, front, r));
                    float edge = exp(-(r - front) * (r - front) / 1800.0) * step(0.0, at.w - 1.0);
                    most = max(most, way.w * max(0.22 * behind, 0.5 * edge));
                }
                return most;
            }

            float2 CalmSample(float since)
            {
                float i = clamp(since * _SeaCalm.y, 0.0, 62.999);
                int k = (int)i;
                return lerp(_SeaCalmBy[k].xy, _SeaCalmBy[k + 1].xy, i - k);
            }

            float CalmAt(float2 xz, out float ratio)
            {
                ratio = 1.0;
                if (_SeaCalm.w < 0.5) return 0.0;
                float along = dot(xz - _WorldSpaceCameraPos.xz, _SeaCalmWay.xy);
                float2 here = CalmSample(_SeaCalm.x);
                float2 there = CalmSample(_SeaCalm.x - along * _SeaCalm.z);
                ratio = there.x / max(here.x, 0.1);
                return there.y;
            }

            float Oily(float2 xz, float level, float2 dx, float2 dy)
            {
                float a = SAMPLE_TEXTURE2D_GRAD(_SeaDetail, sampler_SeaDetail, xz / 170.0 + float2(0.31, 0.77), dx / 170.0, dy / 170.0).b;
                float b = SAMPLE_TEXTURE2D_GRAD(_SeaDetail, sampler_SeaDetail, float2(xz.y, -xz.x) / 430.0 + float2(0.12, 0.45), float2(dx.y, -dx.x) / 430.0, float2(dy.y, -dy.x) / 430.0).b;
                float slick = smoothstep(0.3, 0.7, a * 0.6 + b * 0.4);
                return saturate(level * 1.6 - 0.6 * (1.0 - slick));
            }

            float CalmRough(float glass)
            {
                return max((1.0 - glass) * (1.0 - glass), 0.01);
            }

            // Foam streaks along one way: long thin lines of the small waves' texture, stretched.
            float Streaks(float2 xz, float4 way)
            {
                float2 uv = float2((xz.y * way.x - xz.x * way.y) / 1.7, (xz.x * way.x + xz.y * way.y - way.w) / 38.0);
                return smoothstep(0.7, 0.84, SAMPLE_TEXTURE2D(_SeaDetail, sampler_SeaDetail, uv).b) * way.z;
            }

            // A layer of the small waves seen from any distance: the further off, the bigger its tiles are
            // laid (each size 5.3 times the last, one fading into the next), so a tile is never small
            // enough on the screen for its repeats to show as a grid. Only the nearest size drifts.
            float3 DetailFrom(float2 xz, float size, float2 turn, float2 drift, float level)
            {
                float whole = floor(level);
                float bigger = pow(5.3, whole);
                float3 near = Detail(xz, size * bigger, turn, whole < 0.5 ? drift : float2(0.21, 0.63));
                float3 farther = Detail(xz, size * bigger * 5.3, turn, float2(0.37, 0.11));
                return lerp(near, farther, smoothstep(0.0, 1.0, level - whole));
            }

            // The share of a layer's slope variance a pixel still sees, by which copy of the texture it reads.
            float Kept(float lod)
            {
                lod = clamp(lod, 0.0, 8.99);
                int i = (int)lod;
                return lerp(_SeaDetailKept[i], _SeaDetailKept[i + 1], lod - i);
            }

            // The same for a layer laid bigger with distance (DetailFrom): two sizes fading into each other
            // (a blend of two unrelated pictures has less slope than either).
            float KeptFrom(float lod, float level)
            {
                float whole = floor(level), f = smoothstep(0.0, 1.0, level - whole);
                return (1.0 - f) * (1.0 - f) * Kept(lod - whole * 2.406) + f * f * Kept(lod - (whole + 1.0) * 2.406);
            }

            // Things in the water: the reflected ray is followed across the picture of everything solid
            // (drawn before the sea) in steps that grow, until it passes behind something; then the place
            // is found more exactly between the last two steps. rgb: what is there; a: how sure (0: the ray
            // met nothing, left the screen, or went behind something it can't see the back of).
            half4 Mirrored(float3 from, float3 ray, float2 pixel, float2 screen)
            {
                // (Which way up the screen is depends on what is being drawn to: the pixel's own place tells.)
                float2 own = ComputeNormalizedDeviceCoordinates(from, GetWorldToHClipMatrix());
                bool flip = abs(own.y - screen.y) > abs(1.0 - own.y - screen.y);
                float t = 0.3 * (0.8 + 0.4 * InterleavedGradientNoise(pixel, 0)), before = 0.0;
                bool found = false;
                for (int i = 0; i < 20; i++)
                {
                    float3 q = from + ray * t;
                    float eye = LinearEyeDepth(q, GetWorldToViewMatrix());
                    float2 uv = ComputeNormalizedDeviceCoordinates(q, GetWorldToHClipMatrix());
                    if (flip) uv.y = 1.0 - uv.y;
                    if (eye < 0.05 || any(uv < 0.0) || any(uv > 1.0)) break;
                    float solid = LinearEyeDepth(SAMPLE_TEXTURE2D_X_LOD(_CameraDepthTexture, sampler_PointClamp, uv, 0).r, _ZBufferParams);
                    if (solid < eye - 0.05)
                    {
                        found = eye - solid < max(1.5, (t - before) * 1.5);
                        break;
                    }
                    before = t;
                    t *= 1.45;
                }
                if (!found) return 0.0;
                float near = before, far = t;
                for (int j = 0; j < 4; j++)
                {
                    float mid = 0.5 * (near + far);
                    float3 q = from + ray * mid;
                    float2 uv = ComputeNormalizedDeviceCoordinates(q, GetWorldToHClipMatrix());
                    if (flip) uv.y = 1.0 - uv.y;
                    float solid = LinearEyeDepth(SAMPLE_TEXTURE2D_X_LOD(_CameraDepthTexture, sampler_PointClamp, uv, 0).r, _ZBufferParams);
                    if (solid < LinearEyeDepth(q, GetWorldToViewMatrix())) far = mid;
                    else near = mid;
                }
                float2 at = ComputeNormalizedDeviceCoordinates(from + ray * far, GetWorldToHClipMatrix());
                if (flip) at.y = 1.0 - at.y;
                float2 edge = min(at, 1.0 - at);
                return half4(SAMPLE_TEXTURE2D_X_LOD(_CameraOpaqueTexture, sampler_LinearClamp, at, 0).rgb, saturate(min(edge.x, edge.y) * 10.0));
            }

            half3 FlashOnWater(float3 p)
            {
                if (_SeaFlashAt.z <= 0.0) return 0.0;
                float2 off = p.xz - _SeaFlashAt.xy;
                return half3(0.72, 0.82, 1.0) * (_SeaFlashAt.z * exp(-dot(off, off) / (_SeaFlashAt.w * _SeaFlashAt.w)));
            }

            float FarFlashAlong(float3 ray, out float glow)
            {
                glow = 0.0;
                float kept = _SeaFarFlash.w;
                if (kept <= 0.001) return 0.0;
                float2 toFlash = _SeaFarFlash.xz - _WorldSpaceCameraPos.xz;
                float away = max(length(toFlash), 1.0);
                float across = acos(clamp(dot(normalize(ray.xz + 1e-6), toFlash / away), -1.0, 1.0));
                float aside = 1.0 - smoothstep(FarFlashCloudInner / away, FarFlashCloudOuter / away, across);
                glow = kept * FarFlashGlow * aside;
                return saturate(kept * 4.0) * (1.0 - smoothstep(FarFlashBelow, FarFlashGone, ray.y));
            }

            bool ScreenFlipped(float3 from, float2 screen)
            {
                float2 own = ComputeNormalizedDeviceCoordinates(from, GetWorldToHClipMatrix());
                return abs(own.y - screen.y) > abs(1.0 - own.y - screen.y);
            }

            half4 SkyOnScreen(float3 from, float3 ray, float2 screen, out float2 uv)
            {
                uv = 0.0;
                bool flip = ScreenFlipped(from, screen);
                float3 far = _WorldSpaceCameraPos + ray * 50000.0;
                if (LinearEyeDepth(far, GetWorldToViewMatrix()) < 1.0) return 0.0;
                uv = ComputeNormalizedDeviceCoordinates(far, GetWorldToHClipMatrix());
                if (flip) uv.y = 1.0 - uv.y;
                float2 edge = min(uv, 1.0 - uv);
                float inside = saturate(min(edge.x, edge.y) * 12.0);
                if (inside <= 0.0) return 0.0;
                float raw = SAMPLE_TEXTURE2D_X_LOD(_CameraDepthTexture, sampler_PointClamp, uv, 0).r;
            #if UNITY_REVERSED_Z
                bool open = raw <= 1e-6;
            #else
                bool open = raw >= 1.0 - 1e-6;
            #endif
                if (!open) return 0.0;
                return half4(SAMPLE_TEXTURE2D_X_LOD(_CameraOpaqueTexture, sampler_LinearClamp, uv, 0).rgb, inside);
            }

            float2 HorizonUV(float3 dir, float3 p, float2 screen, out bool onScreen)
            {
                float3 far = _WorldSpaceCameraPos + normalize(dir) * 50000.0;
                onScreen = LinearEyeDepth(far, GetWorldToViewMatrix()) >= 1.0;
                float2 uv = ComputeNormalizedDeviceCoordinates(far, GetWorldToHClipMatrix());
                if (ScreenFlipped(p, screen)) uv.y = 1.0 - uv.y;
                onScreen = onScreen && all(uv >= 0.0) && all(uv <= 1.0);
                return uv;
            }

            bool OpenSky(float2 uv)
            {
                float raw = SAMPLE_TEXTURE2D_X_LOD(_CameraDepthTexture, sampler_PointClamp, uv, 0).r;
            #if UNITY_REVERSED_Z
                return raw <= 1e-6;
            #else
                return raw >= 1.0 - 1e-6;
            #endif
            }

            half3 IntoHorizonHaze(half3 color, float3 p, float2 screen)
            {
                float3 view = normalize(p - _WorldSpaceCameraPos);
                float height = max(_WorldSpaceCameraPos.y - _SeaLevel, 0.5);
                float dip = sqrt(2.0 * height * WorldBend());
                float under = max(-view.y - dip, 0.0);
                float met = SeaMetBy(-view.y, height);
                float share = max(met > 0.0 ? 1.0 - AirSeen(met) : 1.0, smoothstep(SeaEdgeHazedFrom, SeaEdgeHazedTo, length(p.xz - _WorldSpaceCameraPos.xz)));
                if (share < 0.01) return color;
                float level = max(length(view.xz), 1e-4);
                bool onScreen;
                float2 uv = HorizonUV(float3(view.x / level, -dip - HorizonHazeBelow, view.z / level), p, screen, onScreen);
                if (!onScreen) return lerp(color, unity_FogColor.rgb, share);
                bool open = OpenSky(uv);
                float2 aside = float2(HorizonSearchStep * _ScreenSize.z, 0.0);
                [loop] for (int k = 1; k <= HorizonSearch && !open; k++)
                {
                    float2 left = uv - aside * k, right = uv + aside * k;
                    if (left.x >= 0.0 && OpenSky(left)) { uv = left; open = true; }
                    else if (right.x <= 1.0 && OpenSky(right)) { uv = right; open = true; }
                }
                half3 sky = open ? SAMPLE_TEXTURE2D_X_LOD(_CameraOpaqueTexture, sampler_PointClamp, uv, 0).rgb : unity_FogColor.rgb;
                bool mirrored;
                float2 above = HorizonUV(float3(view.x / level, -dip + under + HorizonMirrorOver, view.z / level), p, screen, mirrored);
                if (mirrored)
                {
                    float land = SAMPLE_TEXTURE2D_X_LOD(_CameraDepthTexture, sampler_PointClamp, above, 0).r;
                    if (LinearEyeDepth(land, _ZBufferParams) > HorizonLandFrom && LinearEyeDepth(land, _ZBufferParams) < _ProjectionParams.z * 0.999)
                        sky = SAMPLE_TEXTURE2D_X_LOD(_CameraOpaqueTexture, sampler_LinearClamp, above, 0).rgb;
                }
                return lerp(color, sky, share);
            }

            half3 WithoutStars(float2 uv, half3 here, float aside)
            {
                float2 step = float2(aside * _ScreenSize.z, 0.0);
                half3 round = max(SAMPLE_TEXTURE2D_X_LOD(_CameraOpaqueTexture, sampler_LinearClamp, uv + step, 0).rgb, SAMPLE_TEXTURE2D_X_LOD(_CameraOpaqueTexture, sampler_LinearClamp, uv - step, 0).rgb);
                return min(here, round);
            }

            half3 StarOnScreen(float3 way, bool flip, float aside)
            {
                float3 far = _WorldSpaceCameraPos + way * 50000.0;
                if (LinearEyeDepth(far, GetWorldToViewMatrix()) < 1.0) return 0.0;
                float2 uv = ComputeNormalizedDeviceCoordinates(far, GetWorldToHClipMatrix());
                if (flip) uv.y = 1.0 - uv.y;
                if (any(uv < 0.0) || any(uv > 1.0)) return 0.0;
                float raw = SAMPLE_TEXTURE2D_X_LOD(_CameraDepthTexture, sampler_PointClamp, uv, 0).r;
            #if UNITY_REVERSED_Z
                if (raw > 1e-6) return 0.0;
            #else
                if (raw < 1.0 - 1e-6) return 0.0;
            #endif
                half3 peak = SAMPLE_TEXTURE2D_X_LOD(_CameraOpaqueTexture, sampler_LinearClamp, uv, 0).rgb;
                return max(peak - WithoutStars(uv, peak, aside), 0.0);
            }

            float PixelsAwaySquared(float3 off, float3 sx, float3 sy, float pixel)
            {
                float ease = StarEase * pixel * pixel;
                float xx = dot(sx, sx) + ease, yy = dot(sy, sy) + ease, xy = dot(sx, sy);
                float rx = dot(sx, off), ry = dot(sy, off);
                float det = xx * yy - xy * xy;
                float a = (yy * rx - xy * ry) / det, b = (xx * ry - xy * rx) / det;
                float3 left = off - a * sx - b * sy;
                return a * a + b * b + dot(left, left) / (pixel * pixel);
            }

            half3 StarSpot(float3 star, float3 s, float3 sx, float3 sy, float pixel, float radius, bool flip)
            {
                float glow = exp(-PixelsAwaySquared(star - s, sx, sy, pixel) / (radius * radius));
                if (glow < 0.01) return 0.0;
                return StarOnScreen(FromStars(star), flip, StarAside * radius) * glow;
            }

            half3 StarsInWater(float3 ray, float3 rayDx, float3 rayDy, bool flip, float pixel)
            {
                float3 s = ToStars(ray), sx = ToStars(rayDx), sy = ToStars(rayDy);
                float spread = sqrt(max(dot(sx, sx), dot(sy, sy))) / pixel;
                float kept = 1.0 - smoothstep(StarsKeptTo, StarsGoneAt, spread);
                if (kept <= 0.0) return 0.0;
                float2 uv;
                float face;
                StarFace(s, uv, face);
                float size = max(StarSmallest, StarSkyWidth * pixel) / pixel;
                half3 seen = 0.0;
                float2 off;
                float3 h;
                if (StarInCell(uv, face, StarCellsCoarse, StarShareCoarse, off, h))
                {
                    float3 star = StarOffFace(uv - off, face);
                    float3 a = abs(star);
                    seen += StarSpot(star, s, sx, sy, pixel, size * StarCoarseLarger * max(a.x, max(a.y, a.z)), flip);
                }
                if (StarInCell(uv, face, StarCellsFine, StarShareFine, off, h))
                {
                    float3 star = StarOffFace(uv - off, face);
                    float3 a = abs(star);
                    seen += StarSpot(star, s, sx, sy, pixel, size * max(a.x, max(a.y, a.z)), flip);
                }
                seen += StarSpot(_PoleStar.xyz, s, sx, sy, pixel, size * StarFigureWidth, flip);
                seen += StarSpot(_StarPointer0.xyz, s, sx, sy, pixel, size * StarFigureWidth, flip);
                seen += StarSpot(_StarPointer1.xyz, s, sx, sy, pixel, size * StarFigureWidth, flip);
                seen += StarSpot(_StarPointer2.xyz, s, sx, sy, pixel, size * StarFigureWidth, flip);
                return seen * kept;
            }

            // The foam's holes: three sizes of bubble (Sea.Lace), laid a number of times bigger.
            float Bubbles(float2 at, float bigger)
            {
                float big = SAMPLE_TEXTURE2D(_SeaLace, sampler_SeaDetail, at / (11.3 * bigger)).r, mid = SAMPLE_TEXTURE2D(_SeaLace, sampler_SeaDetail, at.yx / (3.7 * bigger) + 0.37).r;
                float tiny = SAMPLE_TEXTURE2D(_SeaLace, sampler_SeaDetail, at / (1.9 * bigger) + 0.61).g;
                return min(big, mid + 0.25) * 0.7 + tiny * 0.2 + 0.1;
            }

            Varyings Vert(Attributes input)
            {
                Varyings o;
                float3 rest = TransformObjectToWorld(input.positionOS.xyz);
                float spacing = SeaSpacing(input.positionOS.xz);
                float3 offset, n;
                float jacobian;
                float4 bed;
                float3 p = SeaSurface(input.positionOS.xz, rest.xz, spacing, offset, n, jacobian, bed);
                float bedUnder = _SeaLevel - bed.x;
                float seenFrom = length(p - _WorldSpaceCameraPos);
                o.positionWS = p;
                o.positionCS = TransformWorldToHClip(p);
                o.normalWS = n;
                o.swell = SeaLongSlope(input.positionOS.xz, StarSwellShortest);
                o.surf = float4(jacobian, offset.y, seenFrom, bedUnder);
                o.local = float4(input.positionOS.xz + offset.xz, input.positionOS.xz);
                o.airDist = o.positionCS.w;
                return o;
            }

            half4 Frag(Varyings input, bool front : SV_IsFrontFace) : SV_Target
            {
                float3 p = input.positionWS;
                // From below (a dive): the sky shows through a round window overhead (light can't leave the
                // water at a flatter angle than about 48 degrees from straight up, nor come in), rippling
                // with the waves; outside it the surface is a dim mirror of the water under it.
                if (_SeaUnder > 0.5)
                {
                    float3 toEye = GetWorldSpaceNormalizeViewDir(p);
                    float3 under = normalize(float3(-input.normalWS.x, -abs(input.normalWS.y), -input.normalWS.z));
                    float steep = saturate(dot(toEye, under));
                    float window = smoothstep(0.62, 0.74, steep);
                    Light sunlight = GetMainLight();
                    half3 above = SampleSH(half3(0, 1, 0)) * 1.6 + sunlight.color * 0.5 * pow(saturate(dot(-toEye, sunlight.direction)), 24.0);
                    half3 mirror = _UnderColor.rgb * 0.7;
                    half3 from = lerp(mirror, above * half3(0.55, 0.9, 0.95) * exp(-_UnderColor.a / 14.0), window);
                    // (And the sun's shafts between the eye and the surface.)
                    // Far off it is lost in the water, as the water looks that way (with its shafts).
                    return half4(lerp(UnderWater(-toEye, _Time.y), from + _UnderColor.rgb * half3(1.6, 2.0, 1.8) * UnderRays(-toEye, _Time.y) * 0.8, AirSeen(input.airDist)), 1.0);
                }
                float far = saturate(input.surf.z / 400.0);
                // A gust is seen on the water before it is felt: its patch is ruffled and dark, a lull's smooth.
                float squall = max(Squall(p.xz), BreezeWater(p.xz));
                float gust = Gust(p.xz) + 1.6 * squall;
                float wind = _SeaWind.w * gust;
                float calmRatio;
                float calmLevel = CalmAt(p.xz, calmRatio);
                float2 calmDx = ddx(p.xz), calmDy = ddy(p.xz);
                float glass = 0.0;
                [branch] if (calmLevel > 0.0) glass = Oily(p.xz, calmLevel, calmDx, calmDy);
                float ruffle = saturate((calmRatio - 1.0) / 3.0);
                wind *= calmRatio;

                // The weather over this water against the weather over the eye (the sun's light is already
                // dimmed for there): darker under a storm, brighter where the sun gets through; its rain;
                // and how hard it blows there (a storm brings its own gale).
                float3 over = Weather(p.xz), mine = Weather(_WorldSpaceCameraPos.xz);
                float shade = clamp(over.x / max(mine.x, 0.05), 0.25, 3.0);
                float rain = over.z;
                float local = clamp(_SeaWind.z + 2.6 * (over.y - mine.y), 0.0, 5.999);
                float blow = local * lerp(1.0, gust, 0.8);
                // (The wind's speed and where crests start to break, at that strength.)
                int rung = (int)local;
                wind *= lerp(_SeaSpeedBy7[rung], _SeaSpeedBy7[rung + 1], local - rung) / max(_SeaWind.w, 0.1);
                float foldsAt = lerp(_SeaFoldBy7[rung], _SeaFoldBy7[rung + 1], local - rung);

                // The old picture of ripples, still read for its heights: they tear the foam's edges (the
                // slopes come from the small waves below).
                float level = clamp(log(max(input.surf.z, 1.0) / 40.0) / log(5.3), 0.0, 2.99);
                float3 a0 = DetailFrom(p.xz, 9.0, float2(1.0, 0.0), _SeaDriftA.xy, level);
                float3 a1 = DetailFrom(p.xz, 9.0, float2(0.809, 0.588), _SeaDriftA.zw, level);
                float3 b0 = DetailFrom(p.xz, 3.7, float2(0.857, 0.515), _SeaDriftB.xy, level);
                float3 b1 = DetailFrom(p.xz, 3.7, float2(-0.342, 0.940), _SeaDriftB.zw, level);
                float3 c0 = Detail(p.xz, 1.3, float2(0.391, 0.921), _SeaDriftC.xy);
                c0.z = lerp(0.5, c0.z, 1.0 - saturate(input.surf.z / 70.0));

                // The small waves themselves: three squares of sea, each the sum of thousands of waves running
                // at their own speeds (SmallWaves.cs). As steep as the wind here makes the sea (Cox and Munk's
                // slopes; rain pocks it steeper). What a pixel can't see of them (far off, or at a glancing
                // angle, it reads a blurred copy that has lost the shortest) is lit as roughness instead, so
                // the far sea is never a mirror; so are the waves smaller than the smallest here.
                float whole = _Ripple * _Ripple * (0.003 + 0.00512 * wind) * (1.0 + 0.8 * rain) * CalmRough(glass);
                float2 slope = 0.0;
                float seen = 0.0, squeeze = 0.0;
                if (_SeaSmallSize.w > 0.5)
                {
                    float2 fx = ddx(input.local.xy), fy = ddy(input.local.xy);
                    float major = max(length(fx), length(fy)), minor = min(length(fx), length(fy));
                    float lod = log2(max(sqrt(major * max(minor, major / 8.0)) * 256.0, 1e-4)); // for a square a metre wide
                    float4 s0 = SAMPLE_TEXTURE2D(_SeaSmall0, sampler_SeaSmall0, input.local.xy / _SeaSmallSize.x + _SeaSmallShiftA.xy);
                    float4 s1 = SAMPLE_TEXTURE2D(_SeaSmall1, sampler_SeaSmall0, input.local.xy / _SeaSmallSize.y + _SeaSmallShiftA.zw);
                    float4 s2 = SAMPLE_TEXTURE2D(_SeaSmall2, sampler_SeaSmall0, input.local.xy / _SeaSmallSize.z + _SeaSmallShiftB.xy);
                    float3 left = saturate(1.0 - max(lod - log2(_SeaSmallSize.xyz), 0.0) / _SeaSmallOctaves.xyz);
                    seen = dot(left, _SeaSmallOctaves.xyz) / _SeaSmallOctaves.w;
                    float steep = sqrt(0.85 * whole);
                    slope = (s0.xy + s1.xy + s2.xy) * steep;
                    squeeze = (s0.w + s1.w + s2.w) * steep;
                }
                float mss = max(whole * (1.0 - 0.85 * seen), lerp(0.0004, 0.00003, glass));

                // And the wake: bow waves, rings, the trail astern.
                float wakeFoam;
                float2 wake = Wake(p.xz, wakeFoam);
                float4 bedHere = SeaBedAt(p.xz);
                float surfHigh = 0.0, surfPresence = 0.0, surfBroken = 0.0, behindA = 1.0, behindB = 1.0;
                float2 surfSlope = 0.0;
                if (_SeaSurf.w > 0.5)
                {
                    float2 shoreward = SeaShoreWayAt(p.xz);
                    SurfEnvelope(bedHere, SurfHeight0(SeaRough(p.xz)) * SurfLee(shoreward) * SeaShelterAt(p.xz), surfHigh, surfPresence, surfBroken);
                    float wobble = SurfWobble(p.xz);
                    behindA = SurfBehind(bedHere.y, _SeaSurf.x, _SeaSurfPhase.x, wobble);
                    behindB = SurfBehind(bedHere.y, _SeaSurf.y, _SeaSurfPhase.y, wobble);
                    if (surfHigh > 0.0)
                    {
                        float2 travelSlope = -shoreward / sqrt(9.81 * clamp(_SeaLevel - bedHere.x, 0.4, 14.0));
                        float steepness = lerp(SurfShapeSlope(behindA, surfBroken) / _SeaSurf.x, SurfShapeSlope(behindB, surfBroken) / _SeaSurf.y, _SeaSurf.z);
                        surfSlope = clamp(surfHigh * steepness * travelSlope, -3.0, 3.0);
                    }
                }
                half3 n = normalize(input.normalWS - float3(slope.x + wake.x + surfSlope.x, 0, slope.y + wake.y + surfSlope.y));

                float3 v = GetWorldSpaceNormalizeViewDir(p);
                Light light = GetMainLight(TransformWorldToShadowCoord(p));
                // (And each cloud's own shadow, where the weather's broad shade doesn't already speak for a storm.)
                float cloud = lerp(CloudShadow(p.xz), 1.0, saturate(over.y * 2.0));
                float sunOver = SunWayLight(p.xz, over.x, light.direction);
                half3 sun = light.color * (0.35 + 0.65 * light.shadowAttenuation) * clamp(sunOver / max(mine.x, 0.05), 0.25, 3.0) * cloud;

                // The water's own colour: the light that goes down into it and is scattered back up. Water
                // absorbs red first, then green, then blue, and scatters blue the most, so deep clear water
                // sends back blue (its colour is what is scattered back over what is absorbed and scattered
                // back, for each of red, green and blue). Murk (what a rough sea stirs up) scatters every
                // colour and absorbs blue too: the water turns greener, greyer and brighter. Lit by the sky
                // and by the sun as it stands over the sea (not by each ripple: the light is gathered under
                // a wide patch of surface).
                float depth = input.surf.w;
                float murk = max(_SeaMurk - 1.0, 0.0);
                half3 absorbed = half3(0.3, 0.07, 0.045) * _SeaMurk + half3(0.0, 0.01, 0.04) * murk;
                half3 scattered = half3(0.0015, 0.003, 0.0055) + half3(0.006, 0.006, 0.005) * murk;
                half3 body = _WaterBright * scattered / (absorbed + scattered) * (1.0 - 0.35 * saturate(gust - 1.0)) * (1.0 - 0.3 * max(squall, ruffle));
                // (Under a cloud's shadow less light goes down into the water at all: the sea is darker there, seen from any side.)
                half3 flash = FlashOnWater(p);
                half3 color = body * (SampleSH(half3(0, 1, 0)) * sqrt(shade) * lerp(1.0, min(cloud, 1.6), 0.55) + sun * light.direction.y * 0.6 + flash * 0.5);

                // What is behind the water, seen through it, bent by the ripples (not onto something that
                // stands in front of the water). Light crosses the water down from the sun to the thing and
                // back up along the eye's ray, and dies as above. So sand shows pale turquoise under a metre
                // or two, green-blue under five, and not at all under twenty; a low sun or a glancing look
                // reaches less deep.
                float2 screen = GetNormalizedScreenSpaceUV(input.positionCS);
                float here = input.positionCS.w;
                float behind = LinearEyeDepth(SampleSceneDepth(screen), _ZBufferParams);
                float2 bent = screen + n.xz * 0.04 * saturate((behind - here) * 0.5);
                float bentBehind = LinearEyeDepth(SampleSceneDepth(bent), _ZBufferParams);
                if (bentBehind > here) behind = bentBehind;
                else bent = screen;
                float along = max(0.0, behind - here) / max(dot(-v, -UNITY_MATRIX_V[2].xyz), 0.2);
                float down = sqrt(1.0 - (1.0 - v.y * v.y) / 1.78); // the eye's ray bent into the water
                float water = along + along * down / max(light.direction.y, 0.2);
                half3 through = exp(-absorbed * water) * (1.0 - 0.75 * rain);
                // The small waves gather the sun's light into bright moving lines on a shallow bed (each crest
                // is a lens): brightest a metre or so down, washed out deeper.
                float under = along * down;
                float gathered = saturate(1.0 + squeeze * 2.2 * saturate(under / 0.7) * exp(-under / 5.0)) ;
                half3 bed = SampleSceneColor(bent) * lerp(1.0, gathered * gathered * 1.15, saturate(light.shadowAttenuation * shade) * 0.8);
                color = lerp(color, bed, through);

                // Light through the crests: the sun behind a wave shines through its thin top toward you.
                // Only the top of a wave is thin enough, the thinner the higher; the light is coloured by
                // the water it crossed (a metre or two at the tip: pale turquoise; more below: deep green).
                float tip = saturate(input.surf.y / max(_SeaHs * SeaRough(p.xz) * 0.55, 0.25) - 0.45); // (by the sea's height there)
                float toward = pow(saturate(dot(v, -light.direction) * 0.5 + 0.5), 4.0);
                half3 crossed = exp(-absorbed * lerp(7.0, 1.2, tip)) * (scattered / (scattered + 0.004));
                color += _CrestBright * crossed * sun * toward * tip * (1.0 - 0.6 * far) * 3.0;
                float faceSteep = length(input.normalWS.xz);
                float facing = saturate(dot(input.normalWS.xz, v.xz) / max(faceSteep * length(v.xz), 1e-4));
                float underCrest = smoothstep(ThroughCrestFrom, ThroughCrestFull, input.surf.y / max(_SeaHs * SeaRough(p.xz) * 0.5, 0.25));
                float steepFace = smoothstep(ThroughSteepFrom, ThroughSteepFull, faceSteep);
                float glancing = 1.0 - smoothstep(ThroughGlancingFull, ThroughGlancingFrom, v.y);
                float stormSea = saturate((_SeaHs * SeaRough(p.xz) - ThroughSeaFrom) / ThroughSeaSpan);
                float thin = underCrest * steepFace * facing * glancing * stormSea;
                float3 pastWave = normalize(float3(-v.x, max(-v.y, 0.0) + ThroughBeyondUp, -v.z));
                half3 beyondLight = SampleSH(pastWave) * sqrt(shade) + flash * ThroughFlash;
                half3 green = exp(-(absorbed + ThroughGreenAbsorbs * (1.0 + murk)) * lerp(ThroughPathThick, ThroughPathThin, underCrest));
                half3 bottleGreen = lerp(dot(green, half3(0.3, 0.59, 0.11)).xxx, green, 1.0 - ThroughGrey);
                color += _ThroughBright * bottleGreen * beyondLight * thin * lerp(1.0, ThroughFarKept, far) * ThroughGain;

                // The sky in the water and the sun's glitter, both by how rough the water is (GGX, with the
                // roughness from the slopes the pixel can't see). A rough sea reflects less at a glancing
                // angle than a mirror would (the facets you see face you: Bruneton's mean Fresnel), and
                // what it reflects comes from higher in the sky.
                float alpha = sqrt(mss);
                float sigma = sqrt(0.5 * mss);
                float nv = saturate(dot(n, v));
                half fresnel = 0.02 + 0.98 * pow(1.0 - nv, 5.0 * exp(-2.69 * sigma)) / (1.0 + 22.7 * pow(sigma, 1.5));
                float3 mirrored = reflect(-v, n);
                mirrored.y = abs(mirrored.y);
                mirrored = normalize(mirrored + float3(0.0, 1.0, 0.0) * 2.5 * alpha * (1.0 - nv));
                float2 starSwell = input.swell.xy * StarSwellShare * saturate(v.y * v.y / (StarFoldBy * input.swell.z * max(_WorldSpaceCameraPos.y - p.y, 0.5) + 1e-6));
                float3 starRay = reflect(-v, normalize(float3(-starSwell.x, 1.0, -starSwell.y)));
                starRay.y = abs(starRay.y);
                float3 starRayDx = ddx(starRay), starRayDy = ddy(starRay);
                half3 sky = GlossyEnvironmentReflection(mirrored, p, sqrt(alpha), 1.0, GetNormalizedScreenSpaceUV(input.positionCS));
                float sharp = saturate((SharpSkyBelow - alpha) / SharpSkyFade);
                float night = saturate(_Night.x);
                half3 points = 0.0;
                [branch] if (sharp > 0.0)
                {
                    float2 openAt;
                    half4 open = SkyOnScreen(p, mirrored, screen, openAt);
                    float glow;
                    float lit = FarFlashAlong(mirrored, glow);
                    half3 unlit = min(open.rgb, sky * FarFlashNoBrighter);
                    open.rgb = lerp(open.rgb, unlit * (1.0 + glow * half3(0.72, 0.82, 1.0)), lit);
                    [branch] if (night > 0.001)
                    {
                        float pixel = 2.0 / (abs(UNITY_MATRIX_P._m11) * _ScreenSize.y);
                        float aside = StarAside * StarCoarseLarger * max(StarSmallest, StarSkyWidth * pixel) / pixel;
                        if (open.a > 0.0) open.rgb = lerp(open.rgb, WithoutStars(openAt, open.rgb, aside), night);
                        points = StarsInWater(starRay, starRayDx, starRayDy, ScreenFlipped(p, screen), pixel) * (sharp * night * (1.0 - lit));
                    }
                    sky = lerp(sky, open.rgb, open.a * sharp);
                }
                // Things in the water (an island, its palms, a boat), where the water is smooth enough to
                // show them and looked at glancingly enough to reflect much. (By a calmer surface than the
                // ripples': each pixel's own tilt would scatter the picture to noise.)
                if (fresnel > 0.05 && alpha < 0.3)
                {
                    float3 ray = reflect(-v, normalize(lerp(input.normalWS, n, 0.35)));
                    ray.y = max(ray.y, 0.02);
                    half4 thing = Mirrored(p, normalize(ray), input.positionCS.xy, screen);
                    sky = lerp(sky, thing.rgb, thing.a * saturate(1.0 - alpha / 0.3));
                    points *= 1.0 - thing.a;
                }
                float mirrorMost = lerp(GlassMirrorMost, NightMirrorMost, night);
                float mirrorSeen = pow(saturate(fresnel), lerp(1.0, NightMirrorPower, night * sharp));
                float mirrorShare = min(mirrorSeen, lerp(1.0, mirrorMost, sharp)) * (1.0 - 0.4 * max(squall, ruffle));
                color = lerp(color, sky, mirrorShare);
                color += points;
                float3 h = normalize(light.direction + v);
                float nh = saturate(dot(n, h)), nl = saturate(dot(n, light.direction)), lh = saturate(dot(light.direction, h));
                float d = nh * nh * (mss - 1.0) + 1.0;
                float facets = mss / (PI * d * d);
                float seenBoth = 0.5 / max(nl * (nv * (1.0 - alpha) + alpha) + nv * (nl * (1.0 - alpha) + alpha), 1e-3);
                // (No glint where the cloud has the sun: only the dimmed light of the sky is left.)
                float direct = saturate(sunOver * 2.0 - 0.5);
                // (The sun is far brighter against the sky than the scene's light is: its glitter is scaled up to match.)
                // On a rough sea the glitter is a wide field of glints too small to see one by one, each
                // far brighter than the picture can hold: together they read as silver (white, and brighter
                // than their share of the sun's light alone), not as the water tinted by a dim sun.
                float wideness = saturate((alpha - 0.12) / 0.2);
                half3 glint = lerp(sun, dot(sun, half3(0.3, 0.6, 0.1)) * half3(1.0, 1.0, 1.02), 0.7 * wideness);
                color += glint * min(lerp(4.0, 11.0, wideness) * facets * seenBoth * (0.02 + 0.98 * pow(1.0 - lh, 5.0)) * nl, 60.0) * direct;

                // A fire's light on the water: its glitter, as the sun's is, drawn out toward the eye by the
                // ripples; fainter the further the water is from the fire.
                for (int f = 0; f < 4; f++)
                {
                    if (_FireAt[f].w <= 0.0) continue;
                    float3 toFire = _FireAt[f].xyz - p;
                    float away = length(toFire);
                    if (away > 400.0) continue;
                    float3 l = toFire / away;
                    float3 hf = normalize(l + v);
                    float fmss = max(mss, 0.006);
                    float fnh = saturate(dot(n, hf)), fnl = saturate(dot(n, l)), flh = saturate(dot(l, hf));
                    float fd = fnh * fnh * (fmss - 1.0) + 1.0;
                    float spread = fmss / (PI * fd * fd);
                    float both = 0.5 / max(fnl * (nv * (1.0 - alpha) + alpha) + nv * (fnl * (1.0 - alpha) + alpha), 1e-3);
                    float shine = min(spread * both * (0.02 + 0.98 * pow(1.0 - flh, 5.0)) * fnl, 40.0);
                    float fogged = _FogLook.y * away;
                    color += _FireColor.rgb * (_FireAt[f].w * shine * 260.0 / (away * away + 120.0) * exp(-fogged * fogged));
                }

                // Foam: where the crest folds over, torn up by the small waves' heights, and a thinner lace
                // trailing off it.
                float lace = saturate(a0.z * b1.z * 2.6 + (b0.z - 0.5) * 0.6);
                float fold = saturate((_FoamFold - input.surf.x) / 0.35);
                float foam = saturate(fold * (0.55 + 1.1 * lace) - (1.0 - fold) * 0.1);
                // Whitecaps: in a strong wind the highest crests break, more of them the harder it blows. On
                // a big sea the white is in patches tens of metres across (the small waves' texture again,
                // far bigger), not one sheet over every crest.
                float white = saturate((blow - 2.0) / 2.0);
                float top = saturate(input.surf.y / max(_SeaHs * 0.5, 0.1));
                float patch = smoothstep(0.38, 0.62, SAMPLE_TEXTURE2D(_SeaDetail, sampler_SeaDetail, p.xz / 67.0 + _SeaDriftA.xy * 0.13).b);
                // (The smallest waves only tear the foam close to: far off their tiles would show as a stipple.)
                float torn = saturate(lace + (c0.z - 0.5) * 0.5 * (1.0 - saturate(input.surf.z / 45.0)));
                foam = max(foam, white * saturate((top - 1.05 + 0.5 * white + (torn - 0.45) * 0.7) * 1.6) * (0.3 + 1.0 * torn) * lerp(1.0, 0.35 + 0.65 * patch, saturate(_SeaHs / 4.0 - 0.5)));
                // Streaks: over a strong wind the foam is blown into long lines down the wind, thickest in a
                // gale. (Along two fixed ways near the wind's, cross-faded, so a turning wind never swings
                // the lines round.)
                float blown = saturate((blow - 2.6) / 1.2);
                float lines = Streaks(p.xz, _SeaStreakA) + Streaks(p.xz, _SeaStreakB);
                // (In patches, as the small waves' bigger lumps have it: not a ruled sheet.)
                foam = max(foam, blown * lines * saturate(a1.z * 2.4 - 0.7) * (0.1 + 0.9 * lace) * 0.7 * _Streaks * (1.0 - far * 0.7) * saturate(input.surf.z / 30.0));
                // Foam that stays: round the view, the foam is where crests have broken in the last half minute
                // (SeaFoam.cs), thick where one just has and thinning to lace as it fades: it goes first
                // from the middles of its bubbles (a fixed pattern in the water, Sea.Lace), leaving strings.
                // (Pulled about by the old ripple picture, and three sizes of bubble, so it is never a net.)
                float2 still = input.local.zw + _SeaOrigin.xy;
                float3 pull = Detail(still, 23.0, float2(0.94, 0.342), 0.0), tug = Detail(still, 6.1, float2(0.5, 0.866), 0.0);
                float2 laced = still + pull.xy * 1.6 + tug.xy * 0.35;
                // The further off, the bigger the bubbles are laid (each size 3.3 times the last, one fading
                // into the next), so a patch far off is still torn into strings and holes that can be seen,
                // not a flat white sheet; and it whitens the water more by how much foam there is.
                float reach = clamp(log(max(input.surf.z, 1.0) / 22.0) / log(3.3), 0.0, 2.99);
                float nearer = pow(3.3, floor(reach));
                float holes = lerp(Bubbles(laced, nearer), Bubbles(laced, nearer * 3.3), smoothstep(0.0, 1.0, frac(reach)));
                holes = saturate(holes + (pull.z - 0.5) * 0.9 + (tug.z - 0.5) * 0.4);
                // (The strings between far bubbles are too thin to see: there the foam is torn by the old
                // ripple picture's lumps, which are also laid bigger with distance.)
                float lumps = saturate(0.5 + (a0.z - 0.5) * 2.4 + (b0.z - 0.5) * 1.8 + (pull.z - 0.5) * 1.2);
                holes = lerp(holes, lumps, saturate((input.surf.z - 20.0) / 60.0));
                float gain = lerp(2.2, 1.4, saturate(input.surf.z / 220.0));
                float farOff = saturate((input.surf.z - 20.0) / 60.0);
                float broken = 0.3 + 0.7 * saturate(1.3 - holes * 1.5);
                if (_SeaFoamRect.w > 0.5)
                {
                    float2 fuv = (input.local.zw - _SeaFoamRect.xy) * _SeaFoamRect.z;
                    float2 fe = min(fuv, 1.0 - fuv);
                    float within = saturate(min(fe.x, fe.y) * 12.0);
                    float kept = SAMPLE_TEXTURE2D(_SeaFoamTex, sampler_LinearClamp, fuv).r;
                    // (Thick foam far off is never one flat white: the bubbles still show in it.)
                    kept = min(kept, lerp(1.5, 0.72, saturate((input.surf.z - 15.0) / 70.0)));
                    float stays = saturate((kept * 1.5 - holes * 0.85) * gain) * saturate(kept * 5.0) * (1.0 - 0.3 * holes);
                    stays = lerp(stays, smoothstep(0.02, 1.0, kept) * broken * 0.9, farOff);
                    float streak = FoamStreaks(still, _SeaStreakA, _SeaStreakB);
                    stays = max(stays, _SeaFoamFold.z * saturate(kept * 3.0) * streak * streak * saturate(1.0 - holes * 1.2) * 0.8 * saturate((input.surf.z - 4.0) / 12.0) * saturate(2.0 - input.surf.z / 60.0));
                    // Beyond the square: where the surface is folding now, a little wider (for the patches
                    // that would be left), torn by the same pattern.
                    float folding = saturate((foldsAt + 0.1 - input.surf.x) / _SeaFoamFold.y) * 0.72;
                    float beyond = saturate((folding * 1.5 - holes * 0.85) * gain) * (1.0 - 0.3 * holes) * (1.0 - 0.5 * far);
                    beyond = lerp(beyond, folding * broken * 0.9, farOff);
                    foam = lerp(beyond, stays, within);
                }
                // Too far off to see a crest break (the mesh there is too coarse to fold): the sea is as white
                // as a sea in that wind is (Monahan's whitecap cover, and more of it seen at a glancing
                // look), in the lumps of the old ripple picture. So the water under a storm some
                // kilometres off is a pale, streaked band under its dark cloud.
                float cover = min(3.84e-6 * pow(max(wind, 0.0), 3.41) * 2.5, FarWhiteMost);
                foam = max(foam, cover * (0.4 + 1.2 * a1.z) * saturate((input.surf.z - 350.0) / 700.0));
                foam *= 1.0 - glass;
                float breakDepth = max(_SeaHs * 0.9, 0.35);
                float breaking = saturate((breakDepth - depth) / breakDepth) * saturate(depth * 4.0);
                float crest = saturate(input.surf.y / max(_SeaHs * 0.5, 0.1) + 0.6);
                float trailA = behindA < 0.0 ? exp(-behindA * behindA / 0.004) : exp(-behindA / 0.2);
                float trailB = behindB < 0.0 ? exp(-behindB * behindB / 0.004) : exp(-behindB / 0.2);
                float breaker = surfBroken * surfPresence * saturate(surfHigh / 0.05) * lerp(trailA, trailB, _SeaSurf.z);
                breaker *= 0.75 + 0.5 * a1.z;
                float washWobble = SurfWobble(p.xz);
                float shoreNear = saturate((bedHere.x - _SeaLevel + 1.2) / 0.6);
                float sheetDeep = along * saturate(v.y);
                float fringe = saturate(WashFringe(p.xz) * 0.75 + 0.5);
                float edgeAt = shoreNear * (0.003 + 0.065 * fringe * fringe);
                float wetShown = lerp(1.0, smoothstep(edgeAt, edgeAt + 0.012, sheetDeep), shoreNear);
                float rising = WashRising(washWobble);
                float frontLine = exp(-max(sheetDeep - edgeAt, 0.0) / lerp(0.01, 0.028, rising)) * lerp(0.4, 0.85, rising) * (0.45 + 0.55 * (1.0 - fringe));
                float washFoam = shoreNear * max(frontLine, saturate((0.12 - sheetDeep) / 0.12) * 0.4 * rising);
                float surf = max(max(breaking * crest * 0.4, breaker), washFoam);
                float frontA = behindA < 0.0 ? -0.5 : 0.35, frontB = behindB < 0.0 ? -0.5 : 0.35;
                color *= 1.0 + 0.5 * surfHigh * (1.0 - surfBroken) * lerp(frontA * exp(-behindA * behindA / 0.03), frontB * exp(-behindB * behindB / 0.03), _SeaSurf.z);
                foam = max(foam, saturate((surf * 1.5 - holes * 0.85) * gain) * (1.0 - 0.3 * holes));
                foam *= 1.0 - far * 0.5;
                // The wake's foam: churned water at the bow and a trail astern, breaking up as it fades.
                float churned = saturate((wakeFoam * 1.1 - holes * 0.85) * gain) * saturate(wakeFoam * 5.0) * (1.0 - 0.3 * holes);
                foam = max(foam, lerp(churned, wakeFoam * broken * 0.9, farOff));
                // Foam takes the light there is: the sky's, the sun's, a flash's (it doesn't shine by itself).
                color = lerp(color, _Foam.rgb * (SampleSH(half3(0, 1, 0)) * 1.7 * sqrt(shade) + sun * 0.5 + flash), foam);

                half3 drawn = IntoHorizonHaze(Aired(color, p), p, screen);
                return half4(lerp(SampleSceneColor(screen), drawn, wetShown), 1.0);
            }
            ENDHLSL
        }
    }
}
