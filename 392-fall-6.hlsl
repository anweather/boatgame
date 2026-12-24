// INITIAL HLSL BEGIN

#pragma warning( disable: 3081 3556 3557 3571 )
struct _sLight_0
{
    float3 _udirection;
    float3 _ucolor;
    float _ushadowAttenuation;
};
#pragma pack_matrix(row_major)
struct rm__sLight_0
{
    float3 _udirection;
    float3 _ucolor;
    float _ushadowAttenuation;
};
#pragma pack_matrix(column_major)
struct std__sLight_0
{
    float3 _udirection;
    float3 _ucolor;
    float _ushadowAttenuation;
};
#pragma pack_matrix(row_major)
struct std_rm__sLight_0
{
    float3 _udirection;
    float3 _ucolor;
    float _ushadowAttenuation;
};
#pragma pack_matrix(column_major)
struct std_fp__sLight_0
{
    float3 _udirection;
    float pad_0;
    float3 _ucolor;
    float _ushadowAttenuation;
};
#pragma pack_matrix(row_major)
struct std_rm_fp__sLight_0
{
    float3 _udirection;
    float pad_1;
    float3 _ucolor;
    float _ushadowAttenuation;
};
#pragma pack_matrix(column_major)
struct _sVaryings_0
{
    float4 _upositionCS;
    float3 _uworld;
    float3 _unormal;
    float4 _uwall;
    float _uedge;
    float _ustone;
};
#pragma pack_matrix(row_major)
struct rm__sVaryings_0
{
    float4 _upositionCS;
    float3 _uworld;
    float3 _unormal;
    float4 _uwall;
    float _uedge;
    float _ustone;
};
#pragma pack_matrix(column_major)
struct std__sVaryings_0
{
    float4 _upositionCS;
    float3 _uworld;
    float3 _unormal;
    float4 _uwall;
    float _uedge;
    float _ustone;
};
#pragma pack_matrix(row_major)
struct std_rm__sVaryings_0
{
    float4 _upositionCS;
    float3 _uworld;
    float3 _unormal;
    float4 _uwall;
    float _uedge;
    float _ustone;
};
#pragma pack_matrix(column_major)
struct std_fp__sVaryings_0
{
    float4 _upositionCS;
    float3 _uworld;
    float pad_2;
    float3 _unormal;
    float pad_3;
    float4 _uwall;
    float _uedge;
    float _ustone;
    float pad_4;
    float pad_5;
};
#pragma pack_matrix(row_major)
struct std_rm_fp__sVaryings_0
{
    float4 _upositionCS;
    float3 _uworld;
    float pad_6;
    float3 _unormal;
    float pad_7;
    float4 _uwall;
    float _uedge;
    float _ustone;
    float pad_8;
    float pad_9;
};
#pragma pack_matrix(column_major)
_sLight_0 _sLight_0_ctor(float3 x0, float3 x1, float x2)
{
    _sLight_0 structure = { x0, x1, x2};
    return structure;
}
_sVaryings_0 _sVaryings_0_ctor(float4 x0, float3 x1, float3 x2, float4 x3, float x4, float x5)
{
    _sVaryings_0 structure = { x0, x1, x2, x3, x4, x5};
    return structure;
}
float float_ctor_int(int x0)
{
    return float(x0);
}
float2 vec2_ctor(float x0, float x1)
{
    return float2(x0, x1);
}
float2 vec2_ctor_int_int(int x0, int x1)
{
    return float2(x0, x1);
}
float3 vec3_ctor(float x0)
{
    return float3(x0, x0, x0);
}
float3 vec3_ctor(float x0, float x1, float x2)
{
    return float3(x0, x1, x2);
}
float4 vec4_ctor(float3 x0, float x1)
{
    return float4(x0, x1);
}
// Uniforms

uniform float3 _ueye : register(c0);
uniform float3 _usunWay : register(c1);
uniform float3 _usunLight : register(c2);
uniform float3 _uskyMean : register(c3);
uniform float3 _uskyRise : register(c4);
uniform float3 _uskyBend : register(c5);
uniform float3 _uhigh : register(c6);
uniform float3 _ulow : register(c7);
uniform float3 _uglow : register(c8);
uniform float4 _uhaze : register(c9);
uniform float4 _uember : register(c10);
uniform float _uclock : register(c11);
uniform float _udisc : register(c12);
uniform float4x4 _ufarSun : register(c13);
uniform float4x4 _unearSun : register(c17);
uniform float4x4 _ufolkSun : register(c21);
uniform float4x4 _uringSun : register(c25);
uniform float _ufolks : register(c29);
uniform float _uringed : register(c30);
uniform float2 _ushadeStep : register(c31);
uniform float _uplainly : register(c32);
uniform float _u_FallFlow : register(c33);
static const uint _ufarShade = 0;
static const uint _unearShade = 1;
static const uint _ufolkShade = 2;
static const uint _uringShade = 3;
static const uint textureIndexOffset2D_comparison = 0;
static const uint samplerIndexOffset2D_comparison = 0;
uniform Texture2D textures2D_comparison[4] : register(t0);
uniform SamplerComparisonState samplers2D_comparison[4] : register(s0);
#define ANGLE_USES_DISCARD_REWRITING
#ifdef ANGLE_ENABLE_LOOP_FLATTEN
#define LOOP [loop]
#define FLATTEN [flatten]
#else
#define LOOP
#define FLATTEN
#endif
// Varyings
static  float3 _uworld_ = {0, 0, 0};
static  float3 _unormal_ = {0, 0, 0};
static  float4 _uwall_ = {0, 0, 0, 0};
static  float2 _umore_ = {0, 0};

static float4 out_colour = {0, 0, 0, 0};
static float4 gl_FragCoord = float4(0, 0, 0, 0);

cbuffer DriverConstants : register(b1)
{
    float4 dx_ViewCoords : packoffset(c1);
    float2 dx_FragCoordOffset : packoffset(c3);
    float3 dx_DepthFront : packoffset(c2);
    float2 dx_ViewScale : packoffset(c3.z);
    uint dx_Misc : packoffset(c2.w);
    struct SamplerMetadata
    {
        int baseLevel;
        int wrapModes;
        int2 padding;
        int4 intBorderColor;
    };
    SamplerMetadata samplerMetadata[4] : packoffset(c4);
};

float gl_texture2D_comparison(uint samplerIndex, float3 t)
{
    const uint textureIndex = samplerIndex - textureIndexOffset2D_comparison;
    const uint samplerArrayIndex = samplerIndex - samplerIndexOffset2D_comparison;
    return textures2D_comparison[textureIndex].SampleCmp(samplers2D_comparison[samplerArrayIndex], float2(t.x, t.y), t.z);
}

#define GL_USES_FRAG_COORD
;
;
static float3 sca8 = {0.0, 1.0, 0.0};
float f_powed(in float sbba, in float sbbb)
{
return pow(max(sbba, 0.0), sbbb);
}
float3 f_powed(in float3 sbc4, in float3 sbc5)
{
return pow(max(sbc4, float3(0.0, 0.0, 0.0)), sbc5);
}
float2 f_straight(in float2 sbc9)
{
return (sbc9 * rsqrt(max(dot(sbc9, sbc9), 1e-30)));
}
float3 f_straight(in float3 sbcb)
{
return (sbcb * rsqrt(max(dot(sbcb, sbcb), 1e-30)));
}
float3 f_skyLight(in float3 sbe2)
{
return max(((_uskyMean + (_uskyRise * sbe2.y)) + (_uskyBend * (((1.5 * sbe2.y) * sbe2.y) - 0.5))), 0.0);
}
float3 f_airOf(in float3 sbf1)
{
float sbf2 = clamp(sbf1.y, 0.0, 1.0);
float sbf3 = max(dot(sbf1, _usunWay), 0.0);
float3 sbf4 = lerp(_ulow, _uhigh, (1.0 - f_powed((1.0 - sbf2), 2.4000001)));
float scff = {0};
if ((_udisc > 0.0))
{
(scff = 0.449999988);
}
else
{
(scff = 1.0);
}
(sbf4 += (_uglow * (((0.550000012 * f_powed(sbf3, 6.0)) * (1.0 - (0.600000024 * sbf2))) + ((0.600000024 * f_powed(sbf3, 60.0)) * scff))));
if ((_uember.w > 0.0))
{
(sbf4 += ((_uember.xyz * exp(((-sbf2) * 7.5))) * f_powed(max(dot(f_straight((sbf1.xz + 9.99999975e-06)), f_straight(_usunWay.xz)), 0.0), 5.0)));
}
return sbf4;
}
float3 f_hazed(in float3 sc2e, in float3 sc2f)
{
float3 sc30 = (sc2f - _ueye);
float sc31 = length(sc30);
float sc32 = (1.0 - exp(((-max((sc31 - _uhaze.y), 0.0)) / _uhaze.x)));
return lerp(sc2e, f_airOf(f_straight(vec3_ctor(sc30.x, ((abs(sc30.y) * 0.25) + 0.00100000005), sc30.z))), sc32);
}
float4 f_toned(in float3 sc34)
{
float3 sd00 = {0, 0, 0};
if ((dot(sc34, sc34) < 1000000000.0))
{
(sd00 = max(sc34, 0.0));
}
else
{
(sd00 = _ulow);
}
(sc34 = sd00);
float sc35 = max(sc34.x, max(sc34.y, sc34.z));
float sc36 = {0.75};
float sd01 = {0};
if ((sc35 <= sc36))
{
(sd01 = sc35);
}
else
{
(sd01 = (sc36 + ((1.0 - sc36) * (1.0 - exp(((-(sc35 - sc36)) / (1.0 - sc36)))))));
}
float sc37 = sd01;
float3 sd02 = {0, 0, 0};
if ((sc35 > 9.99999975e-06))
{
(sd02 = (sc34 * (sc37 / sc35)));
}
else
{
(sd02 = sc34);
}
float3 sc38 = sd02;
float sd03 = {0};
if ((sc35 <= 1.0))
{
(sd03 = 0.0);
}
else
{
(sd03 = (1.0 - exp(((-(sc35 - 1.0)) / 0.600000024))));
}
(sc38 = lerp(sc38, vec3_ctor(sc37), sd03));
return vec4_ctor(lerp((sc38 * 12.9200001), ((1.05499995 * f_powed(max(sc38, 9.99999975e-06), float3(0.416666657, 0.416666657, 0.416666657))) - 0.0549999997), step(0.00313080009, sc38)), 1.0);
}
float f_sampled(const uint sc50, in float3 sc51, in float sc52)
{
if ((_uplainly > 0.5))
{
return gl_texture2D_comparison(sc50, sc51);
}
float sc53 = {0.0};
{LOOP for(int sc54 = {0}; (sc54 < 4); (sc54++))
{
(sc53 += gl_texture2D_comparison(sc50, (sc51 + vec3_ctor((((float_ctor_int((sc54 & 1)) - 0.5) * 1.5) * sc52), (((float_ctor_int((sc54 >> 1)) - 0.5) * 1.5) * sc52), 0.0))));
}
}
return (sc53 * 0.25);
}
float f_still(in float3 sc56, in float3 sc57)
{
float sc58 = (1.0 - clamp(dot(sc57, _usunWay), 0.0, 1.0));
float3 sc59 = ((mul(transpose(_unearSun), vec4_ctor(((sc56 + (sc57 * (0.0199999996 + (0.0500000007 * sc58)))) + (_usunWay * 0.0299999993)), 1.0)).xyz * 0.5) + 0.5);
float2 sc5a = abs((sc59.xy - 0.5));
bool sd04 = (max(sc5a.x, sc5a.y) < 0.49000001);
if (sd04)
{
(sd04 = (sc59.z < 1.0));
}
FLATTEN if (sd04)
{
return f_sampled(_unearShade, sc59, _ushadeStep.x);
}
(sc59 = ((mul(transpose(_ufarSun), vec4_ctor(((sc56 + (sc57 * (0.0799999982 + (0.200000003 * sc58)))) + (_usunWay * 0.119999997)), 1.0)).xyz * 0.5) + 0.5));
float sd05 = {0};
FLATTEN if ((sc59.z >= 1.0))
{
(sd05 = 1.0);
}
else
{
(sd05 = f_sampled(_ufarShade, sc59, _ushadeStep.y));
}
return sd05;
}
float f_ring(in float3 sc5c, in float3 sc5d)
{
if ((_uringed < 0.5))
{
return 1.0;
}
float3 sc5e = ((mul(transpose(_uringSun), vec4_ctor(((sc5c + (sc5d * 1.20000005)) + (_usunWay * 1.5)), 1.0)).xyz * 0.5) + 0.5);
bool sd06 = any((sc5e < float3(0.0, 0.0, 0.0)));
if ((!sd06))
{
(sd06 = any((sc5e > float3(1.0, 1.0, 1.0))));
}
if (sd06)
{
return 1.0;
}
float sc5f = {0.0};
{LOOP for(int sc60 = {0}; (sc60 < 4); (sc60++))
{
(sc5f += gl_texture2D_comparison(_uringShade, (sc5e + vec3_ctor(((float_ctor_int((sc60 & 1)) - 0.5) / 700.0), ((float_ctor_int((sc60 >> 1)) - 0.5) / 700.0), 0.0))));
}
}
return (sc5f * 0.25);
}
float f_sunned(in float3 sc62, in float3 sc63)
{
float sc64 = f_still(sc62, sc63);
FLATTEN if ((sc64 > 0.00999999978))
{
(sc64 *= f_ring(sc62, sc63));
}
bool sd07 = (_ufolks < 0.5);
if ((!sd07))
{
(sd07 = (sc64 < 0.00999999978));
}
if (sd07)
{
return sc64;
}
float3 sc65 = ((mul(transpose(_ufolkSun), vec4_ctor(((sc62 + (sc63 * 0.0299999993)) + (_usunWay * 0.0399999991)), 1.0)).xyz * 0.5) + 0.5);
float2 sc66 = abs((sc65.xy - 0.5));
float sd08 = {0};
bool sd0a = (max(sc66.x, sc66.y) < 0.49000001);
if (sd0a)
{
(sd0a = (sc65.z < 1.0));
}
bool sd09 = sd0a;
if (sd09)
{
(sd09 = (sc65.z > 0.0));
}
if (sd09)
{
(sd08 = (sc64 * gl_texture2D_comparison(_ufolkShade, sc65)));
}
else
{
(sd08 = sc64);
}
return sd08;
}
_sLight_0 f_GetMainLight_float4(in float4 scaa)
{
return _sLight_0_ctor(_usunWay, _usunLight, f_sunned(scaa.xyz, sca8));
}
float f_Hash(in float2 scb3)
{
(scb3 = frac((scb3 * float2(0.103100002, 0.103))));
(scb3 += dot(scb3, (scb3.yx + 33.3300018)));
return frac(((scb3.x + scb3.y) * scb3.y));
}
float f_Noise(in float2 scb5)
{
float2 scb6 = floor(scb5);
float2 scb7 = frac(scb5);
(scb7 = ((scb7 * scb7) * (3.0 - (2.0 * scb7))));
return lerp(lerp(f_Hash(scb6), f_Hash((scb6 + float2(1.0, 0.0))), scb7.x), lerp(f_Hash((scb6 + float2(0.0, 1.0))), f_Hash((scb6 + 1.0)), scb7.x), scb7.y);
}
float f_Relief(in float2 scb9, in float scba)
{
float2 scbb = ((scb9 + vec2_ctor((0.600000024 * f_Noise((scb9 * 0.400000006))), (0.5 * f_Noise(((scb9.yx * 0.349999994) + 9.0))))) + 60.0);
float scbc = f_Noise(vec2_ctor((scbb.x * 0.349999994), (scbb.y * 1.89999998)));
float scbd = f_Noise(vec2_ctor((scbb.x * 1.60000002), ((scbb.y * 0.800000012) + 4.0)));
float scbe = (smoothstep(-0.0299999993, 0.170000002, abs((f_Noise(vec2_ctor((scbb.x * 0.899999976), (scbb.y * 0.330000013))) - 0.5))) * smoothstep(-0.0299999993, 0.150000006, abs((f_Noise(vec2_ctor(((scbb.x * 0.209999993) + 7.0), (scbb.y * 0.850000024))) - 0.5))));
return ((((0.419999987 * scbc) + (0.340000004 * scbd)) + (0.239999995 * scbe)) + (scba * ((0.200000003 * f_Noise((scbb * 5.30000019))) + (0.100000001 * f_Noise((scbb * 13.0))))));
}
float2 f_Pebbles(in float2 scc0)
{
float2 scc1 = floor(scc0);
float2 scc2 = frac(scc0);
float scc3 = {9.0};
float scc4 = {9.0};
float scc5 = {0.0};
{ for(int scc6 = {-1}; (scc6 <= 1); (scc6++))
{
{ for(int scc7 = {-1}; (scc7 <= 1); (scc7++))
{
float2 scc8 = (scc1 + vec2_ctor_int_int(scc7, scc6));
float scc9 = length((((vec2_ctor_int_int(scc7, scc6) + 0.150000006) + (0.699999988 * vec2_ctor(f_Hash((scc8 + 5.0)), f_Hash((scc8 + 17.0))))) - scc2));
if ((scc9 < scc3))
{
(scc4 = (scc3 + 0.0));
(scc3 = (scc9 + 0.0));
(scc5 = (f_Hash((scc8 + 31.0)) + 0.0));
}
else
{
(scc4 = (min(scc4, scc9) + 0.0));
}
}
}
}
}
float scca = (0.219999999 + (0.239999995 * scc5));
return vec2_ctor((smoothstep((scca + 0.0599999987), (scca * 0.349999994), scc3) * smoothstep(0.0, 0.119999997, (scc4 - scc3))), scc5);
}
float4 f_Gravel__sVaryings_0(in _sVaryings_0 sccc)
{
float2 sccd = (sccc._uwall.xy + 80.0);
if ((((((0.920000017 - sccc._uedge) - (0.75 * f_Noise((sccd * 1.29999995)))) + 0.25) - (0.200000003 * f_Noise((sccd * 5.0)))) < 0.0))
{
discard;
}
float3 scce = sccc._uworld;
float3 sccf = f_straight((_ueye - scce));
float3 scd0 = f_straight(sccc._unormal);
float scd1 = clamp((1.5 - (length(fwidth(sccd)) * 9.0)), 0.0, 1.0);
float2 scd2 = f_Pebbles(((sccd * 4.30000019) + (0.5 * f_Noise((sccd * 2.0)))));
float2 scd3 = f_Pebbles((sccd * 11.0));
float scd4 = (step(0.0199999996, scd2.x) * step(0.349999994, scd2.y));
float scd5 = lerp(0.449999988, lerp(scd3.x, scd2.x, scd4), scd1);
float scd6 = lerp(0.5, frac((lerp(scd3.y, scd2.y, scd4) * 7.30000019)), scd1);
float scd7 = clamp((smoothstep(0.349999994, 0.699999988, (f_Noise(((sccd * 0.550000012) + 9.0)) + (0.300000012 * sccc._uedge))) + (0.600000024 * (1.0 - smoothstep(0.0, 0.25, scd5)))), 0.0, 1.0);
float3 scd8 = (lerp(float3(0.0850000009, 0.0700000003, 0.0549999997), float3(0.25999999, 0.219999999, 0.170000002), scd6) * (0.349999994 + (0.649999976 * scd5)));
float3 scd9 = (lerp(float3(0.419999987, 0.330000013, 0.189999998), float3(0.0949999988, 0.061999999, 0.0340000018), sccc._uwall.w) * (0.800000012 + (0.400000006 * f_Noise((sccd * 6.0)))));
float3 scda = (lerp(scd8, scd9, scd7) * lerp(1.0, 0.5, sccc._uwall.z));
_sLight_0 scdb = f_GetMainLight_float4(vec4_ctor(scce, 1.0));
float3 scdc = (scdb._ucolor * ((scdb._ushadowAttenuation * 1.0) * 1.0));
float3 scdd = (scda * ((scdc * clamp(dot(scd0, scdb._udirection), 0.0, 1.0)) + f_skyLight(f_straight(scd0))));
(scdd += ((sccc._uwall.z * f_skyLight(f_straight(reflect((-sccf), scd0)))) * (0.0299999993 + (0.300000012 * f_powed((1.0 - clamp(dot(scd0, sccf), 0.0, 1.0)), 5.0)))));
return vec4_ctor(f_hazed(scdd, scce), 1.0);
}
float4 f_Frag__sVaryings_0(in _sVaryings_0 scdf)
{
FLATTEN if ((scdf._ustone < 0.5))
{
return f_Gravel__sVaryings_0(scdf);
}
float3 sce0 = scdf._uworld;
float3 sce1 = f_straight((_ueye - sce0));
float3 sce2 = f_straight(scdf._unormal);
float2 sce3 = scdf._uwall.xy;
float sce4 = length(fwidth(sce3));
float sce5 = clamp((1.60000002 - (sce4 * 14.0)), 0.0, 1.0);
float sce6 = clamp((1.5 - (sce4 * 2.20000005)), 0.0, 1.0);
float2 sce7 = vec2_ctor(max(0.0399999991, (sce4 * 0.699999988)), 0.0);
float sce8 = f_Relief(sce3, sce5);
float sce9 = f_Relief((sce3 + sce7.xy), sce5);
float scea = f_Relief((sce3 + sce7.yx), sce5);
float3 sceb = f_straight((cross(float3(0.0, 1.0, 0.0), sce2) + float3(9.99999975e-05, 0.0, 0.0)));
float3 scec = cross(sce2, sceb);
(sce2 = f_straight((sce2 - ((((sceb * (sce9 - sce8)) + (scec * (scea - sce8))) * ((0.550000012 * sce6) / sce7.x)) * 0.5))));
float sced = clamp(((scdf._uwall.z * lerp(0.649999976, 1.14999998, _u_FallFlow)) + (0.349999994 * (f_Noise(vec2_ctor((sce3.x * 1.10000002), (sce3.y * 0.159999996))) - 0.449999988))), 0.0, 1.0);
float scee = clamp(((((((1.10000002 * sce2.y) + (0.899999976 * scdf._uwall.w)) + (0.850000024 * (f_Noise(((sce3 * 0.550000012) + 3.0)) - 0.400000006))) + (0.400000006 * (0.620000005 - sce8))) + (((0.349999994 * sced) * (1.0 - sced)) * 4.0)) - 0.319999993), 0.0, 1.0);
(scee *= clamp((scdf._ustone - 1.0), 0.0, 1.0));
float scef = smoothstep(0.180000007, 0.5, (scee - (0.550000012 * smoothstep(0.800000012, 1.0, scdf._uwall.z))));
float3 scf0 = lerp(float3(0.0520000011, 0.0430000015, 0.0359999985), float3(0.170000002, 0.135000005, 0.104999997), clamp(((sce8 * 0.899999976) + (0.349999994 * (f_Noise((sce3 * float2(0.180000007, 0.5))) - 0.5))), 0.0, 1.0));
(scf0 = lerp(scf0, (scf0 * float3(1.35000002, 0.980000019, 0.720000029)), (0.699999988 * smoothstep(0.5, 0.75, f_Noise((vec2_ctor((sce3.x * 0.800000012), (sce3.y * 0.119999997)) + 20.0))))));
float3 scf1 = lerp(float3(0.0219999999, 0.0500000007, 0.0120000001), float3(0.075000003, 0.129999995, 0.0250000004), clamp((((0.5 * f_Noise((sce3 * 1.70000005))) + ((0.600000024 * sce5) * f_Noise((sce3 * 9.0)))) + (0.25 * sce2.y)), 0.0, 1.0));
float3 scf2 = lerp((scf0 * lerp(1.0, 0.340000004, sced)), (scf1 * lerp(1.0, 0.720000029, sced)), scef);
float scf3 = smoothstep(0.25, 0.800000012, ((scdf._uedge + (0.5 * (f_Noise(((sce3 * 0.800000012) + 30.0)) - 0.5))) + (0.25 * sce2.y)));
(scf2 = lerp(scf2, lerp(float3(0.075000003, 0.0500000007, 0.0270000007), float3(0.0280000009, 0.075000003, 0.0120000001), smoothstep(0.300000012, 0.600000024, (f_Noise(((sce3 * 0.349999994) + 5.0)) + (0.300000012 * sce2.y)))), scf3));
(sced *= (1.0 - scf3));
_sLight_0 scf4 = f_GetMainLight_float4(vec4_ctor(sce0, 1.0));
float3 scf5 = (scf4._ucolor * ((scf4._ushadowAttenuation * 1.0) * 1.0));
float scf6 = lerp(0.449999988, 1.0, clamp((sce8 * 1.29999995), 0.0, 1.0));
float3 scf7 = (scf2 * ((scf5 * clamp(dot(sce2, scf4._udirection), 0.0, 1.0)) + (f_skyLight(f_straight(sce2)) * scf6)));
float3 scf8 = f_straight((scf4._udirection + sce1));
float3 scf9 = reflect((-sce1), sce2);
float scfa = (0.0299999993 + (0.5 * f_powed((1.0 - clamp(dot(sce2, sce1), 0.0, 1.0)), 5.0)));
float scfb = ((sced * (1.0 - (0.800000012 * scef))) * clamp((0.550000012 + (0.899999976 * (f_Noise(vec2_ctor((sce3.x * 3.0999999), ((sce3.y * 0.449999988) + (_uclock * 1.29999995)))) - 0.400000006))), 0.0, 1.0));
(scf7 += (scfb * (((f_skyLight(f_straight(scf9)) * scfa) * 1.29999995) + (scf5 * (0.349999994 * f_powed(clamp(dot(sce2, scf8), 0.0, 1.0), 42.0))))));
return vec4_ctor(f_hazed(scf7, sce0), 1.0);
}
@@ PIXEL OUTPUT @@

PS_OUTPUT main(@@ PIXEL MAIN PARAMETERS @@){
@@ MAIN PROLOGUE @@
(sca8 = f_straight(_unormal_));
(out_colour = f_toned(f_Frag__sVaryings_0(_sVaryings_0_ctor(gl_FragCoord, _uworld_, _unormal_, _uwall_, _umore_.x, _umore_.y)).xyz));
return generateOutput();
}

// INITIAL HLSL END



// FRAGMENT SHADER END
