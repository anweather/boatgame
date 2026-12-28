// A lit pane's light over its face (#1790, City Windows; the ashore bench draws by the same sums): never one flat sheet, but
// brighter by the lamp behind it and dimmer in the room's corners, and where a city glazes its windows in small leaded panes,
// the lead dark until it is finer than a dot.
#ifndef BOAT_PANE_LIGHT
#define BOAT_PANE_LIGHT

static const float PaneLead = 7.5, PaneLeadWide = 0.11;

float PaneLight(float3 at, float3 normal, float leaded)
{
    float along = dot(at, normalize(float3(-normal.z, 0.0, normal.x) + float3(1e-4, 0.0, 0.0)));
    float lit = 0.66 + 0.34 * sin(along * 2.7 + 1.3) * sin(at.y * 2.9 + along * 0.8);
    float2 small = float2(along + at.y * 0.62, along - at.y * 0.62) * PaneLead, wide = max(fwidth(small), 1e-4);
    float2 off = abs(frac(small) - 0.5), lead = smoothstep(0.5 - PaneLeadWide * 0.5 - wide, 0.5 - PaneLeadWide * 0.5 + wide, off);
    float shown = saturate(1.2 - 1.6 * max(wide.x, wide.y));
    return lit * (1.0 - 0.8 * leaded * shown * max(lead.x, lead.y)) * (1.0 - leaded * 0.8 * (1.0 - shown) * PaneLeadWide * 2.0);
}

#endif
