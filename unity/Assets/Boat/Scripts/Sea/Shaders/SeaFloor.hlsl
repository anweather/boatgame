// The sea taking the colour of what lies on its floor (#1819, -dirt-stays, SeaFloorLies.cs): paler over gravel and browner over mud, less with every
// metre of water, soft at the edges for the picture is. Asked only where the shore's picture, read already, says that something lies (SeaFloorSaid:
// where in the pictures, and whether). Close to the eye and at the water's own edge it gives way to the ground itself, seen through the water.
// Compiled in by SEA_MET (LooksCompiled), only while something of the kind is about, here an island with such a floor whose bed the sea holds.
#ifndef BOAT_SEA_FLOOR
#define BOAT_SEA_FLOOR

#ifdef SEA_MET
TEXTURE2D(_SeaFloorLies);

static const half3 FloorGravel = half3(0.27, 0.36, 0.31), FloorMud = half3(0.105, 0.078, 0.046), FloorSilt = half3(0.0, 0.05, 0.13);
static const float FloorSeenTo = 9.0, FloorPath = 1.15, FloorMeets = 0.8, FloorFrom = 14.0, FloorNears = 0.04, FloorEnds = 0.25;

half3 SeaOverFloor(half3 color, float under, float away, half3 absorbed, half3 light)
{
    [branch] if (SeaFloorSaid.z <= 0.0 || under <= 0.0 || under >= FloorSeenTo || away <= FloorFrom) return color;
    float2 lies = SAMPLE_TEXTURE2D_LOD(_SeaFloorLies, sampler_SeaBed, SeaFloorSaid.xy, 0).xy;
    float share = saturate(lies.x + lies.y);
    half3 floor_ = lerp(FloorGravel, FloorMud, lies.y / max(share, 0.001));
    float met = saturate(under / FloorMeets) * saturate((FloorSeenTo - under) * FloorEnds) * saturate((away - FloorFrom) * FloorNears) * _SeaBedShown;
    half3 seen = exp(-(absorbed + FloorSilt * lies.y) * (under * FloorPath)) * (share * met);
    return lerp(color, floor_ * light, seen);
}
#endif

#endif
