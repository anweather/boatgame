// The effects' clock (X49, experiment #1164): the game's clock wrapped every _EffectLoop seconds in double before it becomes a float (EffectClockShown), for the fire, smoke, firelight, underwater light, the valley's burning ground, the ice and the reef in place of Unity's _Time, which grows for as long as a session and steps after hours. Each rate is made a whole number of turns, frames or noise cells over the loop, and each time noise tiles along time by its cells over the loop, so nothing jumps at the wrap.
#ifndef BOAT_EFFECT_CLOCK
#define BOAT_EFFECT_CLOCK

float _EffectTime;
float _EffectLoop;

float EffectRate(float rate)
{
    return _EffectLoop > 0.0 ? round(rate * _EffectLoop) / _EffectLoop : rate;
}

float2 EffectRate(float2 rate)
{
    return _EffectLoop > 0.0 ? round(rate * _EffectLoop) / _EffectLoop : rate;
}

float3 EffectRate(float3 rate)
{
    return _EffectLoop > 0.0 ? round(rate * _EffectLoop) / _EffectLoop : rate;
}

float EffectTurns(float radiansASecond)
{
    return _EffectLoop > 0.0 ? round(radiansASecond * _EffectLoop / 6.28318531) * 6.28318531 / _EffectLoop : radiansASecond;
}

float EffectFrames(float framesASecond, float loop)
{
    return _EffectLoop > 0.0 ? round(framesASecond * _EffectLoop / loop) * loop / _EffectLoop : framesASecond;
}

float2 EffectCells(float2 rate)
{
    return abs(round(rate * _EffectLoop));
}

float3 EffectCells(float3 rate)
{
    return abs(round(rate * _EffectLoop));
}

float2 EffectDrift(float2 rate)
{
    return _EffectTime * EffectRate(rate);
}

float3 EffectDrift(float3 rate)
{
    return _EffectTime * EffectRate(rate);
}

float2 EffectTile(float2 cell, float2 cells)
{
    float2 each = max(cells, 1.0);
    return lerp(cell, cell - each * floor(cell / each), step(0.5, cells));
}

float3 EffectTile(float3 cell, float3 cells)
{
    float3 each = max(cells, 1.0);
    return lerp(cell, cell - each * floor(cell / each), step(0.5, cells));
}

#endif
