// Seeing past the sail (B77, Boats/SailSeeThrough.cs): in this player's own view, where the sail is near the eye and
// near the view's middle, a fixed screen-door pattern leaves out some of its pixels so the way ahead shows through.
#ifndef BOAT_SAIL_SEE_THROUGH
#define BOAT_SAIL_SEE_THROUGH

float4 _SailSeeThrough;
float4 _SailSeeThroughMiddle;

static const float4x4 SailScreenDoor = float4x4(
    0.0, 8.0, 2.0, 10.0,
    12.0, 4.0, 14.0, 6.0,
    3.0, 11.0, 1.0, 9.0,
    15.0, 7.0, 13.0, 5.0);

float SailKept(float4 positionCS)
{
    float eye = LinearEyeDepth(positionCS.z, _ZBufferParams);
    float close = 1.0 - smoothstep(_SailSeeThrough.y, _SailSeeThrough.z, eye);
    float2 screen = _ScaledScreenParams.xy;
    float fromMiddle = length((positionCS.xy - 0.5 * screen) / screen.y);
    float middle = 1.0 - smoothstep(_SailSeeThroughMiddle.x, _SailSeeThroughMiddle.y, fromMiddle);
    return 1.0 - saturate(_SailSeeThrough.x) * _SailSeeThrough.w * close * middle;
}

void SailClip(float4 positionCS)
{
    if (_SailSeeThrough.x <= 0.0) return;
    int2 cell = int2(fmod(floor(positionCS.xy), 4.0));
    float threshold = (SailScreenDoor[cell.y][cell.x] + 0.5) / 16.0;
    clip(SailKept(positionCS) - threshold);
}

#endif
