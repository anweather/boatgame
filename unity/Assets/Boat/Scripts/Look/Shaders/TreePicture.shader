// A whole tree far off as one card (#1766, Land/TreePictures.cs): the near tree drawn once from twelve sides at four heights of the eye into three sheets (its colour with its cover; its
// normal and how deep it lies; how open it is to the sky), and the card shown out of the nearest, the next taking over within a tenth of the way between them. The card hangs on the stem,
// and its dots are moved by the crown's broad depth alone (each leaf's own tore the crown), so the tree turns as one walks round it, and is lit as its leaves are near by (CutLight.hlsl),
// by the hour's own sun, sky, shade and haze. A tree a few dozen dots high (614, TreeFarther) has what no dot of it would show worked out at its card's corners: where in the sheets a dot lies,
// the haze, the clouds' shade and whether a fire reaches it; between TreePlainFrom and TreePlainWhole dots its dots go over one by one, so nothing jumps as one sails in.
// The colours are kept times their cover, so nothing of the empty sheet bleeds into an edge.
Shader "Boat/Tree Picture"
{
    Properties
    {
        [NoScaleOffset] _TreeColour ("Colour and cover", 2D) = "black" {}
        [NoScaleOffset] _TreeShape ("Normal, depth", 2D) = "gray" {}
        [NoScaleOffset] _TreeOpen ("How open to the sky", 2D) = "gray" {}
    }
    SubShader
    {
        Tags { "RenderType" = "TransparentCutout" "Queue" = "AlphaTest" "RenderPipeline" = "UniversalPipeline" }
        Cull Off

        HLSLINCLUDE
        #define _MAIN_LIGHT_SHADOWS_CASCADE 1
        #define _SHADOWS_SOFT 1
        #define AIR_LOOKS
        #define STAND_IN_FADES
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "../../Air/Shaders/CloudShadow.hlsl"
        #include "../../Air/Shaders/GreatShadow.hlsl"
        #define PEAK_CLOUD
        #include "../../Air/Shaders/Air.hlsl"
        #include "StandIn.hlsl"

        TEXTURE2D(_TreeColour);
        SAMPLER(sampler_TreeColour);
        TEXTURE2D(_TreeShape);
        SAMPLER(sampler_TreeShape);
        TEXTURE2D(_TreeOpen);
        StructuredBuffer<float4x4> _Trees;
        float4 _TreeMiddle, _TreeSize, _TreeOutline[9];
        float _TreeShaped, _TreeTones, _TreeWhole;

        static const float TreeSides = 12.0, TreeHeights = 4.0, TreeStep = 0.52359878, TreeTurns = 0.1, TreeBroad = 3.0, TreeBroadEdge = 0.0625, TreeBright = 1.09;
        static const float TreeSoftEdge = 3.0, TreeSlopesTo = 110.0, TreePlainFrom = 90.0, TreePlainWhole = 70.0, TreePlainLod = 0.5, TreeFlatFrom = 34.0, TreeFlatWhole = 22.0;
        static const float4 TreeUps = float4(0.0, 0.38397244, 0.78539816, 1.36135682);

        void TreeWays(float side, float up, out float3 toEye, out float3 right, out float3 over)
        {
            float a = side * TreeStep;
            toEye = float3(cos(up) * sin(a), sin(up), cos(up) * cos(a));
            right = float3(cos(a), 0.0, -sin(a));
            over = float3(-sin(up) * sin(a), cos(up), -sin(up) * cos(a));
        }

        float2 TreeHalf(float up)
        {
            return float2(_TreeSize.x, _TreeSize.y * cos(up) + _TreeSize.x * sin(up));
        }

        struct TreeCard
        {
            float4 positionCS : SV_POSITION;
            float3 at : TEXCOORD0;
            nointerpolation float3 eye : TEXCOORD1;
            nointerpolation float4 between : TEXCOORD2;
            nointerpolation float2 band : TEXCOORD3;
            nointerpolation float2 fine : TEXCOORD4;
            nointerpolation uint id : TEXCOORD5;
            nointerpolation half3 tint : TEXCOORD6;
            float4 plain : TEXCOORD7;
            nointerpolation float4 tiles : TEXCOORD8;
            nointerpolation float2 plainly : TEXCOORD9;
            nointerpolation float4 turns : TEXCOORD13;
        };

        float2 TreePlainAt(float side, float row, float3 p, float3 ray, float round, out float2 turns)
        {
            float3 toEye, right, over;
            float up = TreeUps[(int)row];
            TreeWays(side, up, toEye, right, over);
            float2 half2 = TreeHalf(up);
            turns = float2(dot(ray, right), dot(ray, over)) / half2 / min(dot(ray, toEye), -0.1) * round;
            return float2(dot(p, right), dot(p, over)) / half2 - turns * dot(p, toEye);
        }

        void TreePlain(inout TreeCard o, float dots)
        {
            float3 ray = normalize(o.at - o.eye), middle = normalize(_TreeMiddle.xyz - o.eye), q = o.at - _TreeMiddle.xyz;
            float3 p = q + ray * clamp(-dot(q.xz, ray.xz) / max(dot(ray.xz, ray.xz), 0.02), -_TreeSize.z, _TreeSize.z);
            float across = smoothstep(0.5 - TreeTurns, 0.5 + TreeTurns, o.between.y), above = smoothstep(0.5 - TreeTurns, 0.5 + TreeTurns, o.between.w);
            float2 first = float2(across > 0.5 ? 1.0 : 0.0, above > 0.5 ? 1.0 : 0.0), other = first;
            float sideways = min(across, 1.0 - across), upward = min(above, 1.0 - above);
            if (sideways > upward) other.x = 1.0 - other.x;
            else other.y = 1.0 - other.y;
            o.tiles = float4(fmod(o.between.x + first.x, TreeSides), o.between.z + first.y, fmod(o.between.x + other.x, TreeSides), o.between.z + other.y);
            float round = saturate((dots - TreeFlatWhole) / (TreeFlatFrom - TreeFlatWhole));
            float2 one, two;
            o.plain = float4(TreePlainAt(o.tiles.x, o.tiles.y, p, middle, round, one), TreePlainAt(o.tiles.z, o.tiles.w, p, middle, round, two));
            o.turns = float4(one, two) * _TreeSize.z;
            o.plainly = float2(_TreeWhole > 0.5 || o.fine.x < TreePlainLod ? 0.0 : saturate((TreePlainFrom - dots) / (TreePlainFrom - TreePlainWhole)), max(sideways, upward));
        }

        float2 TreeCorner(float3 corner, float row, float fine)
        {
            int level = (int)(corner.y + 0.5);
            float4 two = _TreeOutline[(int)row * 3 + level / 2];
            float2 at = (level & 1) != 0 ? two.zw : two.xy;
            return float2(corner.x * min(1.0, at.x + TreeSoftEdge * exp2(ceil(fine)) / _TreeSize.w), at.y);
        }

        TreeCard TreeCardAt(float3 corner, uint id)
        {
            TreeCard o = (TreeCard)0;
            float4x4 place = _Trees[id];
            float3 foot = float3(place._m03, place._m13, place._m23);
            float3x3 turn = (float3x3)place;
            float3 size2 = float3(dot(turn._m00_m10_m20, turn._m00_m10_m20), dot(turn._m01_m11_m21, turn._m01_m11_m21), dot(turn._m02_m12_m22, turn._m02_m12_m22));
            float drop = foot.y - WorldBent(foot).y;
            float3 eye = mul(_WorldSpaceCameraPos + float3(0.0, drop, 0.0) - foot, turn) / size2;
            float3 way = normalize(eye - _TreeMiddle.xyz);
            float side = atan2(way.x, way.z) / TreeStep, up = clamp(asin(clamp(way.y, -1.0, 1.0)), TreeUps.x, TreeUps.w);
            side += side < 0.0 ? TreeSides : 0.0;
            float row = up < TreeUps.y ? 0.0 : up < TreeUps.z ? 1.0 : 2.0;
            o.band = StandInBand(place);
            float3 toEye, right, over;
            TreeWays(side, up, toEye, right, over);
            float2 half2 = TreeHalf(up);
            float metres = distance(_WorldSpaceCameraPos, foot), dots = 2.0 * half2.y * sqrt(size2.y) * abs(UNITY_MATRIX_P._m11) * 0.5 * _ScreenParams.y / max(metres, 1.0);
            o.fine = float2(clamp(log2(_TreeSize.w / max(dots, 1.0)) + _TreeMiddle.w, 0.0, 4.0), _TreeShaped * clamp(1.5 * dots / _TreeSize.w, 1.0, 4.0));
            float2 held = TreeCorner(corner, row, o.fine.x);
            o.at = _TreeMiddle.xyz + right * (held.x * half2.x) + over * (held.y * half2.y);
            if (StandInGone(o.band)) o.at = float3(0.0, 0.0, 0.0);
            o.eye = eye;
            o.between = float4(floor(side), frac(side), row, saturate((up - TreeUps[(int)row]) / (TreeUps[(int)row + 1] - TreeUps[(int)row])));
            float3 world = mul(place, float4(o.at, 1.0)).xyz;
            o.positionCS = BentClip(world);
            o.id = id;
            TreePlain(o, dots);
            o.tint = TreeBright * lerp(0.86, 1.14, frac(sin(dot(foot.xz, float2(12.9898, 78.233))) * 43758.5453))
                * lerp(half3(1.0, 1.0, 1.0), lerp(half3(0.9, 1.0, 1.08), half3(1.14, 1.0, 0.84), frac(sin(dot(foot.xz, float2(39.3467, 11.135))) * 24634.6345)), _TreeTones);
            return o;
        }

        float2 TreeSheetAt(float side, float row, float2 at, float edge)
        {
            float2 tile = clamp(at * 0.5 + 0.5, edge, 1.0 - edge);
            return (float2(side, row) + tile) / float2(TreeSides, TreeHeights);
        }

        struct TreeSeen
        {
            half3 colour;
            half cover, open;
            float3 n, at;
        };

        TreeSeen TreeLooked(TreeCard c, bool shaded)
        {
            float3 ray = normalize(c.at - c.eye), q = c.at - _TreeMiddle.xyz;
            float lod = c.fine.x, edge = 0.5 * exp2(lod) / _TreeSize.w;
            float across = smoothstep(0.5 - TreeTurns, 0.5 + TreeTurns, c.between.y), above = smoothstep(0.5 - TreeTurns, 0.5 + TreeTurns, c.between.w);
            float round = max(dot(ray.xz, ray.xz), 0.02);
            float byStem = clamp(-dot(q.xz, ray.xz) / round, -_TreeSize.z, _TreeSize.z);
            half4 colour = half4(0.0, 0.0, 0.0, 0.0);
            float3 n = float3(0.0, 0.0, 0.0);
            float open = 0.0, far = 0.0;
            for (int k = 0; k < 4; k++)
            {
                float2 which = float2(k & 1, k >> 1);
                float w = (which.x > 0.5 ? across : 1.0 - across) * (which.y > 0.5 ? above : 1.0 - above);
                if (w < 0.02) continue;
                float side = fmod(c.between.x + which.x, TreeSides), row = c.between.z + which.y, up = TreeUps[(int)row];
                float3 toEye, right, over;
                TreeWays(side, up, toEye, right, over);
                float2 half2 = TreeHalf(up);
                float steep = dot(ray, toEye), t = byStem;
                for (int s = 0; s < 2; s++)
                {
                    float3 near = q + ray * t;
                    float2 broad = TreeSheetAt(side, row, float2(dot(near, right), dot(near, over)) / half2, TreeBroadEdge);
                    float deep = SAMPLE_TEXTURE2D_LOD(_TreeShape, sampler_TreeShape, broad, TreeBroad).a + 0.5 - 0.5 * SAMPLE_TEXTURE2D_LOD(_TreeColour, sampler_TreeColour, broad, TreeBroad + 1.0).a;
                    t = ((deep * 2.0 - 1.0) * _TreeSize.z - dot(q, toEye)) / steep;
                }
                float3 p = q + ray * t;
                float2 at = float2(dot(p, right), dot(p, over)) / half2;
                if (any(abs(at) > 1.0)) continue;
                float2 uv = TreeSheetAt(side, row, at, edge);
                half4 rgba = SAMPLE_TEXTURE2D_LOD(_TreeColour, sampler_TreeColour, uv, lod);
                if (rgba.a <= 0.0) continue;
                colour += rgba * w;
                if (!shaded) continue;
                float finer = max(lod, 1.0), covered = max(SAMPLE_TEXTURE2D_LOD(_TreeColour, sampler_TreeColour, uv, finer).a, 0.02);
                n += (w * rgba.a) * (SAMPLE_TEXTURE2D_LOD(_TreeShape, sampler_TreeShape, uv, finer - 1.0).xyz * 2.0 / covered - 1.0);
                open += (w * rgba.a) * saturate(SAMPLE_TEXTURE2D_LOD(_TreeOpen, sampler_TreeShape, uv, finer - 1.0).r / covered);
                far += w * rgba.a * t;
            }
            TreeSeen o;
            float whole = max(colour.a, 0.001);
            o.cover = saturate((colour.a - 0.5) * c.fine.y + 0.5);
            o.colour = colour.rgb / whole;
            o.open = saturate(open / whole);
            float4x4 place = _Trees[c.id];
            o.n = normalize(mul((float3x3)place, n + float3(0.0, 0.0001, 0.0)));
            o.at = mul(place, float4(c.at + ray * (far / whole), 1.0)).xyz;
            return o;
        }

        bool TreePlainHere(TreeCard c)
        {
            return c.plainly.x > 0.0 && StandInDither(c.positionCS.xy + 17.0) < c.plainly.x;
        }

        half4 TreePlainRead(TreeCard c, bool first, float edge, out float2 uv)
        {
            float2 at = first ? c.plain.xy : c.plain.zw, tile = first ? c.tiles.xy : c.tiles.zw, turns = first ? c.turns.xy : c.turns.zw;
            [branch] if (any(turns != 0.0))
            {
                float2 broad = TreeSheetAt(tile.x, tile.y, at, TreeBroadEdge);
                at += turns * (SAMPLE_TEXTURE2D_LOD(_TreeShape, sampler_TreeShape, broad, TreeBroad).a * 2.0 - SAMPLE_TEXTURE2D_LOD(_TreeColour, sampler_TreeColour, broad, TreeBroad + 1.0).a);
            }
            uv = TreeSheetAt(tile.x, tile.y, at, edge);
            return any(abs(at) > 1.0) ? half4(0.0, 0.0, 0.0, 0.0) : SAMPLE_TEXTURE2D_LOD(_TreeColour, sampler_TreeColour, uv, c.fine.x);
        }

        TreeSeen TreeFarther(TreeCard c, bool shaded)
        {
            float lod = c.fine.x, edge = 0.5 * exp2(lod) / _TreeSize.w;
            float2 one, two = float2(0.0, 0.0);
            half4 a = TreePlainRead(c, true, edge, one) * (half)(1.0 - c.plainly.y), b = half4(0.0, 0.0, 0.0, 0.0);
            [branch] if (c.plainly.y > 0.02) b = TreePlainRead(c, false, edge, two) * (half)c.plainly.y;
            half4 colour = a + b;
            TreeSeen o;
            float whole = max(colour.a, 0.001);
            o.cover = saturate((colour.a - 0.5) * c.fine.y + 0.5);
            o.colour = colour.rgb / whole;
            o.open = 0.0;
            o.n = float3(0.0, 1.0, 0.0);
            o.at = float3(0.0, 0.0, 0.0);
            [branch] if (shaded && o.cover > 0.004)
            {
                float2 uv = a.a >= b.a ? one : two;
                float share = max(a.a, b.a) / (a.a >= b.a ? 1.0 - c.plainly.y : max(c.plainly.y, 0.02));
                float4 shape = SAMPLE_TEXTURE2D_LOD(_TreeShape, sampler_TreeShape, uv, lod - 1.0) / max(share, 0.02);
                o.open = saturate(SAMPLE_TEXTURE2D_LOD(_TreeOpen, sampler_TreeShape, uv, lod - 1.0).r / max(share, 0.02));
                float3x3 turn = (float3x3)_Trees[c.id];
                o.n = normalize(mul(turn, shape.xyz * 2.0 - 1.0 + float3(0.0, 0.0001, 0.0)));
                o.at.x = (saturate(shape.w) * 2.0 - 1.0) * _TreeSize.z * length(turn._m01_m11_m21);
            }
            return o;
        }
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            AlphaToMask On

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fragment _ LOW_HAZE
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #include "../../Light/Shaders/FireLight.hlsl"
            #include "../../Light/Shaders/LeafLight.hlsl"
            #define CUT_CROWNED
            #include "CutLight.hlsl"

            struct TreeCardLit
            {
                TreeCard card;
                float4 world : TEXCOORD10;
                half4 haze : TEXCOORD11;
                nointerpolation float fires : TEXCOORD12;
            };

            TreeCardLit Vert(float4 corner : POSITION, uint id : SV_InstanceID)
            {
                TreeCardLit o;
                o.card = TreeCardAt(corner.xyz, id);
                float4x4 place = _Trees[id];
                float3 world = mul(place, float4(o.card.at, 1.0)).xyz, foot = float3(place._m03, place._m13, place._m23);
                half3 behind = Aired(half3(0.0, 0.0, 0.0), world);
                o.haze = half4(behind, Aired(half3(1.0, 1.0, 1.0), world).g - behind.g);
                o.world = float4(world, CloudShadow(world.xz) * GreatShadow(world));
                float round = 2.0 * _TreeSize.z * max(length(place._m01_m11_m21), length(place._m00_m10_m20));
                o.fires = 0.0;
                for (int i = 0; i < 8; i++) if (_FireLightAt[i].w > 0.0 && distance(_FireLightAt[i].xyz, foot) < _FireLightAt[i].w + round) o.fires = 1.0;
                return o;
            }

            half4 TreePlainLit(TreeCardLit given)
            {
                TreeCard input = given.card;
                TreeSeen s = TreeFarther(input, true);
                half cover = s.cover;
                if (_AlphaToMaskAvailable < 0.5) cover = cover >= 0.5 ? 1.0 : 0.0;
                clip(cover - 0.004);
                float3 view = normalize(_WorldSpaceCameraPos - given.world.xyz), p = given.world.xyz + view * s.at.x;
                Light light = GetMainLight();
                half3 sun = light.color * (half)(given.world.w * CutOwnShade(p, _Trees[input.id], light.direction));
                half3 lit = CutLitBy(p, s.n, view, s.colour * input.tint, s.open, sun, light.direction, input.positionCS, given.fires > 0.5);
                lit /= 1.0 + CutSoft * max(max(lit.r, lit.g), lit.b);
                return half4(lit * given.haze.a + given.haze.rgb, cover);
            }

            half4 Frag(TreeCardLit given) : SV_Target
            {
                TreeCard input = given.card;
                StandInClip(input.positionCS.xy, input.band);
                [branch] if (TreePlainHere(input)) return TreePlainLit(given);
                TreeSeen s = TreeLooked(input, true);
                half cover = s.cover;
                if (_AlphaToMaskAvailable < 0.5) cover = cover >= 0.5 ? 1.0 : 0.0;
                clip(cover - 0.004);
                float3 p = s.at, view = normalize(_WorldSpaceCameraPos - p);
                Light light = GetMainLight(TransformWorldToShadowCoord(p));
                half3 sun = light.color * (light.shadowAttenuation * CloudShadow(p.xz) * GreatShadow(p) * CutOwnShade(p, _Trees[input.id], light.direction));
                half3 lit = CutLit(p, s.n, view, s.colour * input.tint, s.open, sun, light.direction, input.positionCS);
                lit /= 1.0 + CutSoft * max(max(lit.r, lit.g), lit.b);
                half3 rgb = Aired(lit, p);
                return half4(rgb, cover);
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            TreeCard Vert(float4 corner : POSITION, uint id : SV_InstanceID)
            {
                return TreeCardAt(corner.xyz, id);
            }

            half4 Frag(TreeCard input) : SV_Target
            {
                StandInClip(input.positionCS.xy, input.band);
                bool plain = TreePlainHere(input);
                half cover = 0.0;
                [branch] if (plain) cover = TreeFarther(input, false).cover;
                else cover = TreeLooked(input, false).cover;
                clip(cover - 0.5);
                return 0;
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }
            ZWrite On

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            TreeCard Vert(float4 corner : POSITION, uint id : SV_InstanceID)
            {
                return TreeCardAt(corner.xyz, id);
            }

            half4 Frag(TreeCard input) : SV_Target
            {
                StandInClip(input.positionCS.xy, input.band);
                bool plain = TreePlainHere(input), slopes = input.positionCS.w < TreeSlopesTo;
                TreeSeen s;
                [branch] if (plain) s = TreeFarther(input, slopes);
                else s = TreeLooked(input, slopes);
                clip(s.cover - 0.5);
                return half4(s.n, 0.0);
            }
            ENDHLSL
        }

        Pass
        {
            Name "Taken"
            Tags { "LightMode" = "TreeTaken" }
            ZWrite On
            ZTest LEqual

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 4.5

            TEXTURE2D(_CutSheet);
            SAMPLER(sampler_CutSheet);
            float4 _TakenView;
            float _CutAloneFrom;
            static const float BarkOpen = 0.5, BarkWorn = 0.8;

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                half4 color : COLOR;
                float4 cut : TEXCOORD2;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 at : TEXCOORD0;
                float3 n : TEXCOORD1;
                half3 colour : TEXCOORD2;
                float3 cut : TEXCOORD3;
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                float3 toEye, right, over;
                float up = TreeUps[(int)_TakenView.y];
                TreeWays(_TakenView.x, up, toEye, right, over);
                o.at = input.positionOS.xyz - _TreeMiddle.xyz;
                float2 at = float2(dot(o.at, right), dot(o.at, over)) / TreeHalf(up);
                float2 sheet = (_TakenView.xy + at * 0.5 + 0.5) / float2(TreeSides, TreeHeights) * 2.0 - 1.0;
                #if UNITY_UV_STARTS_AT_TOP
                sheet.y = -sheet.y;
                #endif
                float deep = 0.5 + 0.5 * dot(o.at, toEye) / _TreeSize.z;
                #if !UNITY_REVERSED_Z
                deep = 1.0 - deep;
                #endif
                o.positionCS = float4(sheet, deep, 1.0);
                o.n = input.normalOS;
                o.colour = input.color.rgb;
                float2 whole = floor(input.cut.xy);
                o.cut = float3(input.cut.xy - whole, whole.x / 15.0);
                return o;
            }

            void Frag(Varyings input, out float4 colour : SV_Target0, out float4 shape : SV_Target1, out float4 sky : SV_Target2, out uint covered : SV_Coverage)
            {
                float3 toEye, right, over;
                TreeWays(_TakenView.x, TreeUps[(int)_TakenView.y], toEye, right, over);
                half3 rgb = input.colour * (_TakenView.z > 0.5 ? 1.0 : BarkWorn);
                float open = BarkOpen, cover = 1.0;
                if (_TakenView.z > 0.5)
                {
                    half4 leaf = SAMPLE_TEXTURE2D(_CutSheet, sampler_CutSheet, input.cut.xy);
                    float3 flat = cross(ddx(input.at), ddy(input.at));
                    float facing = abs(dot(flat, toEye)) * rsqrt(max(dot(flat, flat), 1e-20));
                    bool alone = floor(input.cut.x * 4.0) + 4.0 * floor(input.cut.y * 2.0) >= _CutAloneFrom;
                    float a = alone ? leaf.a : leaf.a - 0.5 * (1.0 - smoothstep(0.2, 0.52, facing));
                    cover = saturate((a - 0.5) / max(fwidth(a), 0.0001) + 0.5);
                    rgb *= leaf.rgb;
                    open = input.cut.z;
                }
                covered = (1u << (uint)round(cover * 4.0)) - 1u;
                if (covered == 0u) discard;
                float3 n = normalize(input.n);
                colour = float4(saturate(rgb), 1.0);
                sky = open;
                shape = float4(n * 0.5 + 0.5, 0.5 + 0.5 * dot(input.at, toEye) / _TreeSize.z);
            }
            ENDHLSL
        }
    }
}
