// A village's smoke and the great tree its hearth lies under, in one honest order from every side: where the smoke has risen into the crown's height, all of it
// lies before the crown when the hearth is nearer the eye than the trunk, and all of it behind when the trunk is, so no leaf cuts through a puff. Told from
// the world's own places, never from the screen's depth (D20). Each puff changes over at a moment of its own as the eye goes round. Off where
// _SmokeCrown.z is 0. Included after Air.hlsl; its places come from Far/SmokeLaid.cs.
#ifndef BOAT_BESIDE_CROWN
#define BOAT_BESIDE_CROWN

float4 _SmokeCrown, _SmokeHearth;

static const float CrownTurns = 7.0, CrownRises = 4.0, CrownFrom = 1.3, CrownWhole = 1.9;

float BesideCrown(float3 trueWS, float3 fromWS, float own)
{
    [branch] if (_SmokeCrown.z <= 0.0) return 1.0;
    float trunk = distance(fromWS.xz, _SmokeCrown.xy), hearth = distance(fromWS.xz, _SmokeHearth.xy), away = max(distance(fromWS.xz, trueWS.xz), 1.0);
    float applies = smoothstep(_SmokeCrown.z * CrownFrom, _SmokeCrown.z * CrownWhole, trunk) * smoothstep(_SmokeCrown.w - CrownRises, _SmokeCrown.w, trueWS.y);
    float laid = trunk - hearth > (own - 0.5) * CrownTurns ? min(away, max(trunk - _SmokeCrown.z, 1.0)) : max(away, trunk + _SmokeCrown.z);
    return lerp(1.0, laid / away, applies);
}

float4 LaidBesideCrown(float4 clip, float3 trueWS, float own)
{
    float by = BesideCrown(trueWS, _WorldSpaceCameraPos, own);
    [branch] if (by != 1.0)
    {
        float4 laid = TransformWorldToHClip(EarthBent(_WorldSpaceCameraPos + (trueWS - _WorldSpaceCameraPos) * by));
        clip.z = laid.z / laid.w * clip.w;
    }
    return clip;
}

#endif
