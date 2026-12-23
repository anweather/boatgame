// A great whale's body hung on her backbone (#1502; WhaleShape's points on WhalePose's joints): a point of the body goes with the joints before and behind it, her ribs
// widening with the breath; a flipper turns at its shoulder and bends toward its tip; the flukes go with the last joint and bend to the stroke.
#ifndef BOAT_WHALE_SKIN
#define BOAT_WHALE_SKIN

#define WHALE_JOINTS 13

float4 _WhaleAt[WHALE_JOINTS];
float4 _WhaleAlong[WHALE_JOINTS];
float4 _WhaleUp[WHALE_JOINTS];
float4 _WhaleBody;
float4 _WhaleMore;
float4 _WhaleSees;

static const float WhaleBone = 14.6, WhaleShoulderAt = 4.85, WhaleShoulderOut = 1.3, WhaleShoulderHigh = -0.62, WhaleFlipperLong = 4.7;

struct WhalePoint
{
    float3 world;
    float3 normal;
};

void WhaleFrame(float s, out float3 at, out float3 right, out float3 up, out float3 along)
{
    float j = clamp(s / WhaleBone * (WHALE_JOINTS - 1), 0.0, WHALE_JOINTS - 1.001);
    int i = (int)j;
    float t = j - i;
    float3 a = _WhaleAt[i].xyz, b = _WhaleAt[i + 1].xyz, run = a - b;
    float reach = length(run), t2 = t * t, t3 = t2 * t;
    at = a * (2.0 * t3 - 3.0 * t2 + 1.0) + b * (3.0 * t2 - 2.0 * t3) - _WhaleAlong[i].xyz * reach * (t3 - 2.0 * t2 + t) - _WhaleAlong[i + 1].xyz * reach * (t3 - t2);
    along = normalize(lerp(_WhaleAlong[i].xyz, _WhaleAlong[i + 1].xyz, t));
    up = lerp(_WhaleUp[i].xyz, _WhaleUp[i + 1].xyz, t);
    up = normalize(up - along * dot(up, along));
    right = cross(up, along);
    float past = s > WhaleBone ? WhaleBone - s : 0.0;
    at += along * past * _WhaleBody.x;
}

WhalePoint WhaleHung(float3 p, float3 n, float2 part)
{
    WhalePoint o;
    float3 at, right, up, along;
    [branch] if (part.x > 0.5 && part.x < 2.5)
    {
        float side = part.x < 1.5 ? -1.0 : 1.0, out_ = part.y;
        float beat = radians(part.x < 1.5 ? _WhaleBody.z : _WhaleBody.w) + radians(-9.0) * out_ * out_, swept = radians(34.0);
        WhaleFrame(WhaleShoulderAt, at, right, up, along);
        float cb = cos(beat), sb = sin(beat), cs = cos(swept), ss = sin(swept);
        float3 spanway = normalize(right * (side * cs * cb) + up * sb - along * (ss * cb));
        float3 chordway = normalize(-along * cs - right * (side * ss));
        chordway = normalize(chordway - spanway * dot(chordway, spanway));
        float3 thick = cross(chordway, spanway) * side;
        thick *= sign(dot(thick, up) + 1e-4);
        float3 root = at + (right * (side * WhaleShoulderOut * 0.86) + up * WhaleShoulderHigh) * _WhaleBody.x;
        o.world = root + (spanway * abs(p.x) + thick * p.y + chordway * p.z) * _WhaleBody.x;
        o.normal = normalize(thick * n.y + chordway * n.z);
        return o;
    }
    WhaleFrame(p.z, at, right, up, along);
    if (part.x < 0.5 || part.x > 3.5)
    {
        float ribs = (1.0 - _WhaleBody.y) * exp(-(p.z - 5.6) * (p.z - 5.6) / 5.5);
        p.x *= 1.0 - 0.045 * ribs;
        p.y *= 1.0 - 0.05 * ribs * step(p.y, 0.0);
    }
    if (part.x > 2.5 && part.x < 3.5) p.y -= _WhaleMore.x * 0.42 * part.y * part.y;
    o.world = at + (right * p.x + up * p.y) * _WhaleBody.x;
    o.normal = normalize(right * n.x + up * n.y - along * n.z);
    return o;
}

#endif
