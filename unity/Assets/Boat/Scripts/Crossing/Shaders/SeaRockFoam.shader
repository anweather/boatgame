// The white water round a rock at sea (-sea-on-the-way; Rocks/SeaRockFoam.cs lays its sheet): a sheet that lies on the sea's own surface, each corner carried by the very
// waves the sea is drawn with (SeaWaves.hlsl), so it rises and falls with the swell. How far off the stone is and how high it stands is read from the rock's own map
// (_RockPlan). The surf is the sea's own froth (FoamFroth.hlsl) in the sea's own white and light: thick where the swell strikes, on the crest and just behind it, torn into patches
// and then threads as it is dragged down the swell's back, gone in the trough, thin in the lee, and next to none in a near calm (Force). The stirred water between is paler.
// Round the stone spray bursts where the swell strikes, on broad soft cards that face the eye: its head breaks into drops, blown down the wind and falling back as rain. Over a shelf that hardly
// shows (_RockTide.w) every swell heaps up steep and breaks, one behind the other, and the water between is pale, so that it is seen from afar. Waves too short for the sheet's
// corners or the eye are not summed (Carried). Where the water is torn at night it shines with the sea's own light (SeaGlow).
Shader "Boat/Sea Rock Foam"
{
    Properties
    {
        [NoScaleOffset] _RockPlan ("How far off the stone is, how high it stands", 2D) = "black" {}
        _RockLies ("Its place on the sea's sheet, its map's half side, its turn", Vector) = (0, 0, 20, 0)
        _RockTide ("The sea's height, the way of the swell, whether it breaks over a shelf", Vector) = (0.5, 0, 1, 0)
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-15" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Cull Off
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ LOW_HAZE
            #pragma target 4.5
            #define AIR_LOOKS
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "../../Sea/Shaders/SeaWaves.hlsl"
            #include "../../Air/Shaders/CloudShadow.hlsl"
            #include "../../Air/Shaders/Air.hlsl"
            #include "../../World/Shaders/EffectClock.hlsl"
            #include "RockLight.hlsl"
            float4 _SeaGlow, _Night, _SeaStreakA, _SeaStreakB;
            #include "../../Sea/Shaders/FoamByLowSun.hlsl"
            #include "../../Sea/Shaders/FoamFroth.hlsl"

            TEXTURE2D(_RockPlan);
            CBUFFER_START(UnityPerMaterial)
            float4 _RockLies, _RockTide;
            CBUFFER_END

            static const float PlanFar = 8.0, PlanLow = -1.4, PlanHigh = 2.6, SprayMost = 7.0;
            static const half3 SurfWhite = half3(0.7, 0.73, 0.76), SurfThread = half3(0.55, 0.68, 0.78), SurfStirred = half3(0.09, 0.3, 0.4);

            struct Attributes
            {
                float4 positionOS : POSITION;
                float4 look : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 trueWS : TEXCOORD0;
                float4 more : TEXCOORD1;
                float2 rest : TEXCOORD2;
            };

            float2 Turned(float2 v, float turn)
            {
                float s = sin(turn), c = cos(turn);
                return float2(v.x * c + v.y * s, v.y * c - v.x * s);
            }

            float2 PlanAt(float2 fromRock)
            {
                float2 at = Turned(fromRock, -_RockLies.w) / (2.0 * _RockLies.z) + 0.5;
                float2 seen = SAMPLE_TEXTURE2D_LOD(_RockPlan, sampler_LinearClamp, at, 0).rg;
                return float2(seen.x * PlanFar, lerp(PlanLow, PlanHigh, seen.y));
            }

            float3 Carried(float2 x0, float shortest)
            {
                float3 offset = 0.0;
                float2 world = x0 + _SeaOrigin.xy;
                float other = SeaSeamOther(world), low = SeaLeeWaves(world), steepest = 6.2831853 / shortest;
                for (int i = 0; i < _SeaWaveCount; i++)
                {
                    float4 A = _SeaWaveSetA[i];
                    [branch] if (A.z >= steepest) continue;
                    float4 B = _SeaWaveSetB[i];
                    float a = A.w * saturate((6.2831853 / (A.z * shortest) - 1.0) * 2.0) * SeaShare(B.w, world, low), c, s;
                    sincos(A.z * dot(A.xy, x0) - B.y, s, c);
                    if (other > 0.0) SeaSeamTurn(i, other, c, s);
                    offset.xz += B.x * a * A.xy * c;
                    offset.y += a * s;
                }
                return offset * SeaRough(world);
            }

            float Heaps(float2 fromRock)
            {
                float2 toward = _RockTide.yz;
                float across = dot(fromRock, float2(toward.y, -toward.x)), wave = dot(fromRock, toward) / 15.0 - _EffectTime / 6.4 + 0.16 * sin(across * 0.31 + 1.7) + 0.05 * sin(across * 0.9);
                float number = floor(wave), rises = 0.5 + 0.5 * sin(6.2831853 * (wave - number));
                return rises * rises * rises * (0.55 + 0.6 * FrothValue(float2(number * 3.7, 3.1))) * (0.7 + 0.5 * FrothValue(float2(across * 0.35, number * 5.3)));
            }

            float Force()
            {
                return smoothstep(0.32, 0.8, _RockTide.x);
            }

            Varyings Vert(Attributes input)
            {
                Varyings o;
                float2 out_ = Turned(input.positionOS.xz, _RockLies.w), toward = _RockTide.yz;
                float3 middle = TransformObjectToWorld(float3(0.0, 0.0, 0.0));
                float3 offset = Carried(_RockLies.xy + out_, clamp(0.03 * length(_WorldSpaceCameraPos - middle), 3.0, 24.0));
                float2 toRock = -normalize(out_ + 1e-4);
                float2 plan = PlanAt(out_);
                float held = saturate(plan.x / 2.5), half_ = max(_RockTide.x, 0.15);
                float3 p = float3(middle.x + out_.x + offset.x * held, _SeaLevel + offset.y + 0.1, middle.z + out_.y + offset.z * held);
                float swell = offset.y / half_, back = clamp(dot(offset.xz, toward) / (0.5 * half_), -1.0, 1.0), strikes = 0.5 + 0.5 * dot(toRock, toward);
                float wash = saturate(0.4 + 0.42 * swell + 0.3 * back), wall = input.positionOS.y, heaped = 0.0;
                [branch] if (_RockTide.w > 0.5)
                {
                    float shoal = smoothstep(6.5, 0.6, plan.x), heap = Heaps(out_), tall = 0.95 + 0.8 * _RockTide.x;
                    heaped = shoal * heap;
                    p.y += shoal * (0.22 + 0.16 * FrothValue(out_ / 1.7 + float2(0.4, -0.3) * _EffectTime)) + heaped * tall;
                    p.xz += toward * (heaped * 0.9);
                    wash = max(wash, saturate(1.6 * heaped));
                    strikes = max(strikes, 0.8);
                }
                o.rest = out_;
                o.more = float4(wash, strikes, 0.0, heaped);
                if (wall > 0.0)
                {
                    float round_ = input.look.r * _RockLies.z * 3.0, side = 2.0 * input.look.g - 1.0, own = FrothValue(float2(round_ / 3.1, 0.11 * _EffectTime));
                    float burst = saturate(swell * 1.5 - 0.1) * strikes * strikes * smoothstep(0.1, 0.7, own) * Force();
                    burst = max(burst, saturate(1.7 * heaped) * (0.45 + 0.55 * own));
                    float high = _RockTide.w > 0.5 ? 2.6 * burst : SprayMost * (1.0 - exp(-_RockTide.x * 3.2 * burst / SprayMost)), wide = burst > 0.02 ? 1.0 + 0.6 * high : 0.0;
                    float2 across = normalize(p.xz - _WorldSpaceCameraPos.xz + 1e-3).yx * float2(1.0, -1.0);
                    p.xz += across * (side * wide) + (toward * (0.2 + 0.12 * _RockTide.x) * wall - toRock * 0.15) * (high * wall) - toRock * 0.3;
                    p.y += wall * high - 0.3;
                    o.rest = float2(side * wide + round_, wall * high);
                    o.more = float4(high, side, wall, burst);
                }
                o.trueWS = p;
                float3 toEye = _WorldSpaceCameraPos - p;
                o.positionCS = TransformWorldToHClip(WorldBent(p) + toEye * min(0.008, 0.6 / max(length(toEye), 1.0)));
                return o;
            }

            float SprayAt(float2 at, float high, float side, float wall, float burst, float pixel)
            {
                float falls = at.y - high + 1.6 * _EffectTime, body = saturate(1.35 * (1.0 - side * side / (0.35 + 0.65 * wall))), thins = saturate(1.0 - wall - 0.3 * side * side);
                float cloud = FrothNoise(float2(at.x, at.y + 0.7 * _EffectTime), 0.8, pixel, 5.0), clots = FrothNoise(float2(at.x + 0.3 * at.y, falls * 0.8), 0.26, pixel, 19.0);
                float drops = FrothNoise(float2(at.x - 0.2 * at.y, falls * 0.5), 0.065, pixel, 51.0);
                float thick = saturate(burst * 2.0) * body * sqrt(thins), torn = 0.5 + 1.8 * (0.42 * cloud + 0.33 * clots + 0.25 * drops - 0.5);
                return max(0.4 * thick * saturate(1.6 * cloud - 0.3), 0.8 * smoothstep(1.05 - thick, 1.6 - thick, torn)) * smoothstep(0.0, 0.25, thins * body);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float3 p = input.trueWS;
                float t = _EffectTime, wash = input.more.x, strikes = input.more.y, wall = input.more.z, white = 0.0, thread = 0.0, stirred = 0.0, fresh = 0.0, froth = 0.5;
                float pixel = FrothPixel(ddx(input.rest), ddy(input.rest));
                [branch] if (wall > 0.0)
                {
                    white = SprayAt(input.rest, wash, strikes, wall, input.more.w, pixel);
                    fresh = 0.6 * input.more.w;
                    froth = 0.7;
                }
                else
                {
                    float2 plan = PlanAt(input.rest), toward = _RockTide.yz;
                    float force = Force(), lee = 1.0 - strikes, big = saturate(0.5 * _RockTide.x);
                    float reach = (0.9 + (2.9 + 2.4 * big) * strikes) * (0.3 + 0.85 * wash), trails = 0.42 * lee * (0.5 + 0.5 * big);
                    float shelf = _RockTide.w > 0.5 ? 1.0 : 0.0, most = max(reach, trails > 0.02 ? 6.5 : 0.0) + 0.9;
                    clip(max(most * step(0.01, force), shelf * PlanFar) - plan.x - 0.001);
                    float2 drawn = input.rest - toward * (0.3 * t), dragged = float2(dot(drawn, toward) * 0.42, dot(drawn, float2(toward.y, -toward.x)));
                    float broad = FrothNoise(drawn, 2.6, pixel, 3.0), torn = FrothNoise(dragged, 0.75, pixel, 41.0);
                    float crumbs = FrothNoise(drawn.yx + 0.12 * t, 0.31, pixel, 77.0), specks = FrothNoise(drawn, 0.085, pixel, 131.0);
                    float lines_ = FrothNoise(dragged + 1.3 * float2(broad, crumbs * 0.35), 0.95, pixel, 11.0), lost = smoothstep(0.12, 1.1, pixel);
                    froth = 0.5 + 2.1 * (0.27 * broad + 0.3 * torn + 0.25 * crumbs + 0.18 * specks - 0.5);
                    float off = plan.x + 1.9 * (broad - 0.5), stands = p.y - _SeaLevel - plan.y, over = plan.x <= 0.02 ? saturate(1.2 - stands / 0.8) * step(0.0, stands) : 0.0;
                    float close = saturate(1.0 - off / reach), cover = close * (0.4 + 0.75 * strikes) * (0.45 + 0.65 * wash);
                    cover = force * max(max(cover, 0.72 * over * wash), trails * saturate(1.15 - off / 6.0) * (0.45 + 0.55 * wash));
                    [branch] if (shelf > 0.5)
                    {
                        float shoal = smoothstep(6.8, 1.2, off), heaped = input.more.w;
                        cover = max(cover, saturate(1.5 * heaped + 0.5 * shoal * shoal - 0.12));
                        stirred = 0.62 * shoal;
                    }
                    float ends = saturate((PlanFar - 0.6 - plan.x) / 1.5);
                    white = lerp(smoothstep(1.0 - cover, 1.3 - 0.75 * cover, froth), cover * cover, lost) * saturate(cover * 4.0) * ends;
                    thread = smoothstep(0.8, 0.97, 1.0 - abs(2.0 * lines_ - 1.0)) * smoothstep(0.3, 0.7, 0.5 * torn + 0.5 * crumbs) * smoothstep(0.03, 0.3, cover) * (1.0 - lost) * ends;
                    stirred = max(stirred, 0.5 * saturate(1.5 * cover)) * ends;
                    fresh = saturate(white * wash * (0.3 + 0.9 * strikes));
                }
                float laid = max(0.94 * white, 0.5 * thread), alpha = 1.0 - (1.0 - laid) * (1.0 - stirred);
                clip(alpha - 0.01);
                Light light = GetMainLight();
                float2 gets = RockLight(p.xz, light.direction.y);
                half3 sky = SampleSH(half3(0.0, 1.0, 0.0)), sun = light.color * gets.x;
                half3 lit = FoamLitLow(sky * lerp(1.7 * gets.y, 1.0, saturate(_Night.x)) + sun * 0.5, sky * gets.y, sun, light.direction.y, light.direction.y);
                half3 foam = lerp(SurfThread, SurfWhite, white) * (0.72 + 0.4 * saturate(froth)) * lit;
                half3 colour = lerp(SurfStirred * lit, foam, laid / max(alpha, 1e-3));
                float moon = saturate(2.0 * (1.0 - _Night.y)), dark = _SeaGlow.x * _Night.x * _Night.x * (1.0 - _SeaGlow.y * moon);
                colour += half3(0.012, 0.27, 0.95) * (0.9 * dark * fresh * (0.25 + 0.75 * fresh) * (0.4 + 1.2 * saturate(froth)));
                return half4(AiredToward(DulledFar(colour, p, 0.0), p), alpha);
            }
            ENDHLSL
        }
    }
}
