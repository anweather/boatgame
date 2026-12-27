// A fire's or a lamp's light close by, held (LampHeld.cs, the same sums): a point of light grows without end toward its middle,
// so what stood by it was burnt to white; past LampHeldFrom its strength now rises only slowly, its colour kept, and farther
// off, where it is under that, is as it was.
#ifndef BOAT_LAMP_HELD
#define BOAT_LAMP_HELD

static const float LampHeldFrom = 1.2;
static const float LampHeldGains = 0.12;

float LampHeldShare(float3 light)
{
    float over = max(light.r, max(light.g, light.b)) * (1.0 / LampHeldFrom);
    float square = min(over * over, 1.0e8);
    return pow(1.0 + square * square, (LampHeldGains - 1.0) * 0.25);
}

#endif
