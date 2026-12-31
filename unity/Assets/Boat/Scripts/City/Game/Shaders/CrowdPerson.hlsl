// A baked person's point put where their act has it (CrowdBake, CrowdDrawn, #149): the same sums as CrowdDrawn.cs, which the tests hold. A row of _CrowdBones is a frame:
// two squares a bone, its turn, then its place and how far the body is seated. _CrowdNow is two rows, the mix between them and how far the act has taken over from the one
// before; _CrowdWas that one's two rows, their mix and how much higher the seat is; _CrowdWho the person's row of the colours, how far the head is turned and whether they
// wear a hat. With CROWD_FADES (#562, a city's people coming and going) its last number is the part of a screen dither they are drawn in, from and to in sixteenths, as PersonFade.shader has it.
// With CROWD_FACE (#566, the nearest few) each point also has how far it moves for the lids, for an open mouth and for a round one, and _CrowdFace how much of each (FolkFace).
// With CROWD_CLOAK (#578) what is drawn is a cloak and its hood, not a body: a corner knows its own point and the other two of its face (bones), and a row of _CrowdDrape
// is where every point lies at a moment (CloakBake: a square a point, its place and how freely it hangs, under nothing how much of it goes with the head). The face's way is
// worked out from the three where they have come to; the wind (_CrowdWind, over the world, and the clock) takes what hangs. The same sums as CloakDrawn.cs.
#ifndef BOAT_CROWD_PERSON
#define BOAT_CROWD_PERSON

#include "../../../Air/Shaders/Air.hlsl"

#define CROWD_NECK 21
#define CROWD_HEAD 22

TEXTURE2D(_CrowdBones);
float4 _CrowdNeck;
#ifdef CROWD_CLOAK
TEXTURE2D(_CrowdDrape);
float4 _CrowdWind;
#endif

UNITY_INSTANCING_BUFFER_START(CrowdPeople)
    UNITY_DEFINE_INSTANCED_PROP(float4, _CrowdNow)
    UNITY_DEFINE_INSTANCED_PROP(float4, _CrowdWas)
    UNITY_DEFINE_INSTANCED_PROP(float4, _CrowdWho)
#if defined(CROWD_FACE) || defined(CROWD_CLOAK)
    UNITY_DEFINE_INSTANCED_PROP(float4, _CrowdFace)
#endif
UNITY_INSTANCING_BUFFER_END(CrowdPeople)

struct CrowdAttributes
{
    float4 positionOS : POSITION;
    float3 normalOS : NORMAL;
    float2 square : TEXCOORD0;
    float4 bones : TEXCOORD3;
    float4 seated : TEXCOORD4;
#ifdef CROWD_FACE
    float4 lids : TEXCOORD5;
    float4 opens : TEXCOORD6;
    float4 rounds : TEXCOORD7;
#endif
    UNITY_VERTEX_INPUT_INSTANCE_ID
};

float3 CrowdTurned(float4 q, float3 v)
{
    return v + 2.0 * cross(q.xyz, cross(q.xyz, v) + q.w * v);
}

float4 CrowdBent(float4 positionOS)
{
    return float4(TransformWorldToObject(WorldBent(TransformObjectToWorld(positionOS.xyz))), 1.0);
}

float3 CrowdAbout(float3 v, float angle)
{
    float s, c;
    sincos(angle, s, c);
    return float3(v.x * c + v.z * s, v.y, v.z * c - v.x * s);
}

void CrowdBone(int row, int bone, float3 p, float3 seated, float3 n, float headTurn, out float3 at, out float3 normal)
{
    float4 turn = LOAD_TEXTURE2D(_CrowdBones, int2(bone * 2, row));
    float4 place = LOAD_TEXTURE2D(_CrowdBones, int2(bone * 2 + 1, row));
    at = CrowdTurned(turn, p + seated * place.w) + place.xyz;
    normal = CrowdTurned(turn, n);
    if (bone >= CROWD_NECK && headTurn != 0.0)
    {
        float3 about = CrowdTurned(LOAD_TEXTURE2D(_CrowdBones, int2(CROWD_NECK * 2, row)), _CrowdNeck.xyz) + LOAD_TEXTURE2D(_CrowdBones, int2(CROWD_NECK * 2 + 1, row)).xyz;
        float by = bone == CROWD_HEAD ? headTurn : headTurn * 0.4;
        at = about + CrowdAbout(at - about, by);
        normal = CrowdAbout(normal, by);
    }
}

void CrowdRow(int row, CrowdAttributes a, float headTurn, out float3 at, out float3 normal)
{
    float3 p0, n0, p1, n1;
    CrowdBone(row, (int)(a.bones.x + 0.5), a.positionOS.xyz, a.seated.xyz, a.normalOS, headTurn, p0, n0);
    CrowdBone(row, (int)(a.bones.y + 0.5), a.positionOS.xyz, a.seated.xyz, a.normalOS, headTurn, p1, n1);
    at = lerp(p1, p0, a.bones.z);
    normal = lerp(n1, n0, a.bones.z);
}

void CrowdMixed(float3 rows, CrowdAttributes a, float headTurn, out float3 at, out float3 normal)
{
    float3 p0, n0, p1, n1;
    CrowdRow((int)(rows.x + 0.5), a, headTurn, p0, n0);
    CrowdRow((int)(rows.y + 0.5), a, headTurn, p1, n1);
    at = lerp(p0, p1, rows.z);
    normal = lerp(n0, n1, rows.z);
}

#ifdef CROWD_FADES
void CrowdFades(float2 pixel)
{
    static const float bayer[16] = { 0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5 };
    uint2 px = (uint2)pixel % 4;
    float dither = bayer[px.y * 4 + px.x] + 0.5, band = UNITY_ACCESS_INSTANCED_PROP(CrowdPeople, _CrowdWho).w + 0.5;
    float from = floor(band / 17.0), to = floor(band - from * 17.0);
    clip(min(to - dither, dither - from));
}
#endif

#ifdef CROWD_CLOAK
#define CLOAK_TAKES 0.42
#define CLOAK_FLUTTERS 0.05

float4 CloakRows(float3 rows, int corner)
{
    return lerp(LOAD_TEXTURE2D(_CrowdDrape, int2(corner, (int)(rows.x + 0.5))), LOAD_TEXTURE2D(_CrowdDrape, int2(corner, (int)(rows.y + 0.5))), rows.z);
}

float3 CloakPoint(float corner, float4 now, float4 was, float headTurn, float4 neck, float3 wind, float strong)
{
    int at = (int)(corner + 0.5);
    float4 p = CloakRows(now.xyz, at);
    if (now.w < 1.0) p = lerp(CloakRows(was.xyz, at), p, now.w);
    float3 place = p.xyz;
    if (p.w < 0.0) place = neck.xyz + CrowdAbout(place - neck.xyz, headTurn * -p.w);
    else if (strong > 0.0)
    {
        float3 way = wind / strong, outward = float3(place.x, 0.0, place.z) / max(1e-4, length(place.xz));
        float lee = saturate(0.35 + 0.65 * dot(outward, way)), ripple = sin(neck.w * (4.0 + 3.0 * strong) - place.y * 6.0 + place.x * 5.0 + place.z * 4.0), hang = p.w * strong;
        place += way * (hang * lee * CLOAK_TAKES) + (way * 0.6 + outward * 0.4) * (ripple * hang * CLOAK_FLUTTERS);
        place.y += hang * lee * CLOAK_TAKES * 0.3 * strong;
    }
    return place;
}

void CloakStood(inout CrowdAttributes a, out float2 colour)
{
    float4 now = UNITY_ACCESS_INSTANCED_PROP(CrowdPeople, _CrowdNow);
    float4 was = UNITY_ACCESS_INSTANCED_PROP(CrowdPeople, _CrowdWas);
    float4 who = UNITY_ACCESS_INSTANCED_PROP(CrowdPeople, _CrowdWho);
    float4 neck = UNITY_ACCESS_INSTANCED_PROP(CrowdPeople, _CrowdFace);
    colour = float2(a.square.x, who.x);
    if (a.square.y > 0.5 && who.z < 0.5)
    {
        a.positionOS = float4(0.0, 0.0, 0.0, 1.0);
        a.normalOS = float3(0.0, 1.0, 0.0);
        return;
    }
    float strong = length(_CrowdWind.xyz);
    float3 wind = mul((float3x3)GetWorldToObjectMatrix(), _CrowdWind.xyz);
    wind *= strong / max(1e-5, length(wind));
    neck.w += _CrowdWind.w;
    float3 own = CloakPoint(a.bones.x, now, was, who.y, neck, wind, strong);
    float3 next = CloakPoint(a.bones.y, now, was, who.y, neck, wind, strong);
    float3 last = CloakPoint(a.bones.z, now, was, who.y, neck, wind, strong);
    float3 way = cross(next - own, last - own);
    a.positionOS = float4(own.x, own.y + was.w, own.z, 1.0);
    a.normalOS = way / max(1e-6, length(way));
}
#endif

void CrowdStood(inout CrowdAttributes a, out float2 colour)
{
#ifdef CROWD_CLOAK
    CloakStood(a, colour);
#else
    float4 now = UNITY_ACCESS_INSTANCED_PROP(CrowdPeople, _CrowdNow);
    float4 was = UNITY_ACCESS_INSTANCED_PROP(CrowdPeople, _CrowdWas);
    float4 who = UNITY_ACCESS_INSTANCED_PROP(CrowdPeople, _CrowdWho);
    colour = float2(a.square.x, who.x);
    if (a.square.y > 0.5 && who.z < 0.5)
    {
        a.positionOS = float4(0.0, 0.0, 0.0, 1.0);
        a.normalOS = float3(0.0, 1.0, 0.0);
        return;
    }
#ifdef CROWD_FACE
    float4 face = UNITY_ACCESS_INSTANCED_PROP(CrowdPeople, _CrowdFace);
    a.positionOS.xyz += a.lids.xyz * face.x + a.opens.xyz * face.y + a.rounds.xyz * face.z;
#endif
    float3 at, normal;
    CrowdMixed(now.xyz, a, who.y, at, normal);
    if (now.w < 1.0)
    {
        float3 p, n;
        CrowdMixed(was.xyz, a, who.y, p, n);
        at = lerp(p, at, now.w);
        normal = lerp(n, normal, now.w);
    }
    at.y += was.w;
    a.positionOS = float4(at, 1.0);
    a.normalOS = normalize(normal);
#endif
}

#endif
