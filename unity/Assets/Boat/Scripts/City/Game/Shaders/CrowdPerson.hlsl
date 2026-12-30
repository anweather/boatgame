// A baked person's point put where their act has it (CrowdBake, CrowdDrawn, #149): the same sums as CrowdDrawn.cs, which the tests hold. Everybody is in one mesh (#607, CrowdTogether):
// a corner knows whose it is (the last number of bones), and _CrowdRows has a row a person, seven squares: where they stand and how big they are; which way they are turned; now, two
// rows of the acts, the mix between them and how far the act has taken over from the one before; was, that one's two rows, their mix and how much higher the seat is; who, the
// person's row of the colours, how far the head is turned, whether they wear a hat, and the part of the screen's dither they are drawn in; the neck in the arms-out stance, and
// their outfit's page of _CrowdBones; the face. A row of a page is a frame: two squares a bone, its turn, then its place and how far the body is seated.
// CrowdStood gives the point in the world, and in its last number how big the person is. With CROWD_FADES (#562, a city's people coming and going) the part of the dither, from and to
// in sixteenths, as PersonFade.shader has it, goes to the pixel as the whole part of the colours' place.
// With CROWD_FACE (#566, the nearest few) each point also has how far it moves for the lids, for an open mouth and for a round one, and the face says how much of each (FolkFace).
// With CROWD_CLOAK (#578) what is drawn is a cloak and its hood, not a body: a corner knows its own point and the other two of its face (bones), and a row of _CrowdDrape's page
// is where every point lies at a moment (CloakBake: a square a point, its place and how freely it hangs, under nothing how much of it goes with the head); the face is then
// the neck and the person's clock. The face's way is worked out from the three where they have come to; the wind (_CrowdWind, over the world, and the clock) takes what hangs.
// The same sums as CloakDrawn.cs.
#ifndef BOAT_CROWD_PERSON
#define BOAT_CROWD_PERSON

#include "../../../Air/Shaders/Air.hlsl"

#define CROWD_NECK 21
#define CROWD_HEAD 22

TEXTURE2D(_CrowdRows);
TEXTURE2D_ARRAY(_CrowdBones);
#ifdef CROWD_CLOAK
TEXTURE2D_ARRAY(_CrowdDrape);
float4 _CrowdWind;
#endif

struct CrowdOwn
{
    float4 place, turn, now, was, who, neck, face;
};

CrowdOwn CrowdOf(float whose)
{
    int row = (int)(whose + 0.5);
    CrowdOwn p;
    p.place = LOAD_TEXTURE2D(_CrowdRows, int2(0, row));
    p.turn = LOAD_TEXTURE2D(_CrowdRows, int2(1, row));
    p.now = LOAD_TEXTURE2D(_CrowdRows, int2(2, row));
    p.was = LOAD_TEXTURE2D(_CrowdRows, int2(3, row));
    p.who = LOAD_TEXTURE2D(_CrowdRows, int2(4, row));
    p.neck = LOAD_TEXTURE2D(_CrowdRows, int2(5, row));
#if defined(CROWD_FACE) || defined(CROWD_CLOAK)
    p.face = LOAD_TEXTURE2D(_CrowdRows, int2(6, row));
#else
    p.face = 0.0;
#endif
    return p;
}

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

void CrowdBone(int row, int bone, float3 p, float3 seated, float3 n, float headTurn, float4 neck, out float3 at, out float3 normal)
{
    int page = (int)(neck.w + 0.5);
    float4 turn = LOAD_TEXTURE2D_ARRAY(_CrowdBones, int2(bone * 2, row), page);
    float4 place = LOAD_TEXTURE2D_ARRAY(_CrowdBones, int2(bone * 2 + 1, row), page);
    at = CrowdTurned(turn, p + seated * place.w) + place.xyz;
    normal = CrowdTurned(turn, n);
    if (bone >= CROWD_NECK && headTurn != 0.0)
    {
        float3 about = CrowdTurned(LOAD_TEXTURE2D_ARRAY(_CrowdBones, int2(CROWD_NECK * 2, row), page), neck.xyz) + LOAD_TEXTURE2D_ARRAY(_CrowdBones, int2(CROWD_NECK * 2 + 1, row), page).xyz;
        float by = bone == CROWD_HEAD ? headTurn : headTurn * 0.4;
        at = about + CrowdAbout(at - about, by);
        normal = CrowdAbout(normal, by);
    }
}

void CrowdRow(int row, CrowdAttributes a, float headTurn, float4 neck, out float3 at, out float3 normal)
{
    float3 p0, n0, p1, n1;
    CrowdBone(row, (int)(a.bones.x + 0.5), a.positionOS.xyz, a.seated.xyz, a.normalOS, headTurn, neck, p0, n0);
    CrowdBone(row, (int)(a.bones.y + 0.5), a.positionOS.xyz, a.seated.xyz, a.normalOS, headTurn, neck, p1, n1);
    at = lerp(p1, p0, a.bones.z);
    normal = lerp(n1, n0, a.bones.z);
}

void CrowdMixed(float3 rows, CrowdAttributes a, float headTurn, float4 neck, out float3 at, out float3 normal)
{
    float3 p0, n0, p1, n1;
    CrowdRow((int)(rows.x + 0.5), a, headTurn, neck, p0, n0);
    CrowdRow((int)(rows.y + 0.5), a, headTurn, neck, p1, n1);
    at = lerp(p0, p1, rows.z);
    normal = lerp(n0, n1, rows.z);
}

#ifdef CROWD_FADES
void CrowdFades(float2 pixel, inout float2 colour)
{
    static const float bayer[16] = { 0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5 };
    uint2 px = (uint2)pixel % 4;
    float dither = bayer[px.y * 4 + px.x] + 0.5, band = floor(colour.x) + 0.5;
    float from = floor(band / 17.0), to = floor(band - from * 17.0);
    colour.x = frac(colour.x);
    clip(min(to - dither, dither - from));
}
#endif

float2 CrowdColour(float square, float4 who)
{
#ifdef CROWD_FADES
    return float2(square + floor(who.w + 0.5), who.x);
#else
    return float2(square, who.x);
#endif
}

void CrowdPlaced(inout CrowdAttributes a, CrowdOwn p, float3 at, float3 normal)
{
    a.positionOS = float4(p.place.xyz + CrowdTurned(p.turn, at * p.place.w), p.place.w);
    a.normalOS = CrowdTurned(p.turn, normal);
}

#ifdef CROWD_CLOAK
#define CLOAK_TAKES 0.42
#define CLOAK_FLUTTERS 0.05

float4 CloakRows(float3 rows, int corner, int page)
{
    return lerp(LOAD_TEXTURE2D_ARRAY(_CrowdDrape, int2(corner, (int)(rows.x + 0.5)), page), LOAD_TEXTURE2D_ARRAY(_CrowdDrape, int2(corner, (int)(rows.y + 0.5)), page), rows.z);
}

float3 CloakPoint(float corner, float4 now, float4 was, float headTurn, float4 neck, int page, float3 wind, float strong)
{
    int at = (int)(corner + 0.5);
    float4 p = CloakRows(now.xyz, at, page);
    if (now.w < 1.0) p = lerp(CloakRows(was.xyz, at, page), p, now.w);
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
    CrowdOwn p = CrowdOf(a.bones.w);
    colour = CrowdColour(a.square.x, p.who);
    if (a.square.y > 0.5 && p.who.z < 0.5)
    {
        CrowdPlaced(a, p, 0.0, float3(0.0, 1.0, 0.0));
        return;
    }
    float strong = length(_CrowdWind.xyz);
    float3 wind = CrowdTurned(float4(-p.turn.xyz, p.turn.w), _CrowdWind.xyz);
    float4 neck = float4(p.face.xyz, p.face.w + _CrowdWind.w);
    int page = (int)(p.neck.w + 0.5);
    float3 own = CloakPoint(a.bones.x, p.now, p.was, p.who.y, neck, page, wind, strong);
    float3 next = CloakPoint(a.bones.y, p.now, p.was, p.who.y, neck, page, wind, strong);
    float3 last = CloakPoint(a.bones.z, p.now, p.was, p.who.y, neck, page, wind, strong);
    float3 way = cross(next - own, last - own);
    CrowdPlaced(a, p, float3(own.x, own.y + p.was.w, own.z), way / max(1e-6, length(way)));
}
#endif

void CrowdStood(inout CrowdAttributes a, out float2 colour)
{
#ifdef CROWD_CLOAK
    CloakStood(a, colour);
#else
    CrowdOwn own = CrowdOf(a.bones.w);
    colour = CrowdColour(a.square.x, own.who);
    if (a.square.y > 0.5 && own.who.z < 0.5)
    {
        CrowdPlaced(a, own, 0.0, float3(0.0, 1.0, 0.0));
        return;
    }
#ifdef CROWD_FACE
    a.positionOS.xyz += a.lids.xyz * own.face.x + a.opens.xyz * own.face.y + a.rounds.xyz * own.face.z;
#endif
    float3 at, normal;
    CrowdMixed(own.now.xyz, a, own.who.y, own.neck, at, normal);
    if (own.now.w < 1.0)
    {
        float3 p, n;
        CrowdMixed(own.was.xyz, a, own.who.y, own.neck, p, n);
        at = lerp(p, at, own.now.w);
        normal = lerp(n, normal, own.now.w);
    }
    at.y += own.was.w;
    CrowdPlaced(a, own, at, normal / max(1e-6, length(normal)));
#endif
}

#endif
