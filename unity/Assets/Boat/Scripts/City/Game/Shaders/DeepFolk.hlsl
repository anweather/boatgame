// A person of the city under the sea put where their act has them (brief 361, DeepFolkShown.cs), as the towns' crowd is (CrowdPerson.hlsl), with four bones a corner and fingers:
// _FolkBones holds a build's acts, a frame a row, two texels a bone, its turn and its place; _FolkLooks a row a person: their family's colours and pattern, their eyes, what they wear. A
// corner's fourth number says what it is of (skin, fin, eye, cloth), which feeling lifts it (crest, hands, mouth, brows) and which colour it wears.
#ifndef BOAT_DEEP_FOLK
#define BOAT_DEEP_FOLK

#define FOLK_NECK 21
#define FOLK_HEAD 22

TEXTURE2D(_FolkBones);
TEXTURE2D(_FolkLooks);
float4 _FolkNeck;

UNITY_INSTANCING_BUFFER_START(DeepFolks)
    UNITY_DEFINE_INSTANCED_PROP(float4, _FolkNow)
    UNITY_DEFINE_INSTANCED_PROP(float4, _FolkWas)
    UNITY_DEFINE_INSTANCED_PROP(float4, _FolkSays)
    UNITY_DEFINE_INSTANCED_PROP(float4, _FolkFeels)
    UNITY_DEFINE_INSTANCED_PROP(float4, _FolkTurns)
    UNITY_DEFINE_INSTANCED_PROP(float4, _FolkFlow)
    #if defined(_DEEP_BEATS)
    UNITY_DEFINE_INSTANCED_PROP(float4, _FolkBeats)
    #endif
UNITY_INSTANCING_BUFFER_END(DeepFolks)

struct FolkCorner
{
    float4 at : POSITION;
    float4 normal : NORMAL;
    float4 bones : COLOR;
    float4 shares : TEXCOORD0;
    float4 lifts : TEXCOORD1;
    float4 uv : TEXCOORD2;
    UNITY_VERTEX_INPUT_INSTANCE_ID
};

struct FolkStood
{
    float3 at, normal, rest, restNormal, ray, painted;
    int part, hue;
};

float3 FolkTurned(float4 q, float3 v)
{
    return v + 2.0 * cross(q.xyz, cross(q.xyz, v) + q.w * v);
}

float3 FolkNods(float3 v, float2 by)
{
    float2 s, c;
    sincos(by, s, c);
    v = float3(v.x, v.y * c.y + v.z * s.y, v.z * c.y - v.y * s.y);
    return float3(v.x * c.x + v.z * s.x, v.y, v.z * c.x - v.x * s.x);
}

void FolkRow(int row, FolkCorner a, float3 p, float2 turns, out float3 at, out float3 normal)
{
    at = normal = 0.0;
    for (int i = 0; i < 4; i++)
    {
        float share = a.shares[i];
        if (share <= 0.0) continue;
        int bone = (int)(a.bones[i] * 255.0 + 0.5);
        float4 turn = LOAD_TEXTURE2D(_FolkBones, int2(bone * 2, row));
        float3 q = FolkTurned(turn, p) + LOAD_TEXTURE2D(_FolkBones, int2(bone * 2 + 1, row)).xyz, n = FolkTurned(turn, a.normal.xyz);
        if (bone == FOLK_NECK || bone == FOLK_HEAD)
        {
            float2 by = turns * (bone == FOLK_HEAD ? 1.0 : 0.4);
            float3 about = FolkTurned(LOAD_TEXTURE2D(_FolkBones, int2(FOLK_NECK * 2, row)), _FolkNeck.xyz) + LOAD_TEXTURE2D(_FolkBones, int2(FOLK_NECK * 2 + 1, row)).xyz;
            q = about + FolkNods(q - about, by);
            n = FolkNods(n, by);
        }
        at += q * share;
        normal += n * share;
    }
}

void FolkMixed(float3 rows, FolkCorner a, float3 p, float2 turns, out float3 at, out float3 normal)
{
    float3 p1, n1;
    FolkRow((int)(rows.x + 0.5), a, p, turns, at, normal);
    FolkRow((int)(rows.y + 0.5), a, p, turns, p1, n1);
    at = lerp(at, p1, rows.z);
    normal = lerp(normal, n1, rows.z);
}

float4 FolkLook(int column)
{
    return LOAD_TEXTURE2D(_FolkLooks, int2(column, (int)(UNITY_ACCESS_INSTANCED_PROP(DeepFolks, _FolkWas).w + 0.5)));
}

FolkStood FolkStands(FolkCorner a)
{
    FolkStood o;
    float4 now = UNITY_ACCESS_INSTANCED_PROP(DeepFolks, _FolkNow), was = UNITY_ACCESS_INSTANCED_PROP(DeepFolks, _FolkWas), says = UNITY_ACCESS_INSTANCED_PROP(DeepFolks, _FolkSays);
    float4 turns = UNITY_ACCESS_INSTANCED_PROP(DeepFolks, _FolkTurns);
    int what = (int)(a.at.w * 32767.0 + 0.5), chan = (what / 16) % 16;
    o.part = what % 16;
    o.hue = what / 256;
    float3 p = a.at.xyz * (32767.0 / 8192.0), m = a.lifts.xyz * 0.127;
    o.ray = m / 0.12;
    o.painted = o.part == 9 ? a.lifts.xyz : m;
    float lifts = chan == 1 ? says.x : chan == 2 || chan == 3 ? says.y : chan == 4 ? says.z : chan == 5 ? says.w : 0.0;
    p += o.part == 9 ? 0.0 : m * lifts;
    o.rest = p * (1.76 / FolkLook(4).z);
    o.restNormal = a.normal.xyz;
    FolkMixed(now.xyz, a, p, turns.xy, o.at, o.normal);
    if (now.w < 1.0)
    {
        float3 p1, n1;
        FolkMixed(was.xyz, a, p, turns.xy, p1, n1);
        o.at = lerp(p1, o.at, now.w);
        o.normal = lerp(n1, o.normal, now.w);
    }
    float loose = max(a.normal.w, 0.0), t = turns.w;
    float3 q = o.at, sways = float3(sin(t * 1.3 + q.y * 5.0 + a.at.x * 69.0), 0.35 * sin(t * 0.9 + q.x * 6.0), sin(t * 1.1 + q.y * 4.0 + a.at.z * 75.0 + 1.7));
    o.normal = normalize(TransformObjectToWorldNormal(o.normal));
    o.at = TransformObjectToWorld(q) + (TransformObjectToWorldDir(sways * 0.04, false) + UNITY_ACCESS_INSTANCED_PROP(DeepFolks, _FolkFlow).xyz * 0.3
        + o.normal * (0.018 * sin(t * 1.9 + a.uv.x * 22.0 + q.y * 7.0))) * loose;
    return o;
}

#endif
