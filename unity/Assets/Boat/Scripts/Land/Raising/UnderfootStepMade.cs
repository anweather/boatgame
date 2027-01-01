using System.Collections.Generic;
using UnityEngine;

// The loose things near the eye on an island (#1709, -ground-underfoot), the half the core holds: what the laying asks of the island's ground (its height, the crowns over it, its sand, its ways and trodden ground), gathered once off the main thread, the runnels in the mud the water left (MudRunnels) and the finer reading of what it left (LeftFine), and the gravel along its streams (GravelFine, -gravel-streams); and the map of what stands in that ground (FootMap); laying them round the eye and drawing them is UnderfootStep.cs.
public sealed partial class UnderfootStep : RaisingStep
{
    public sealed partial class Made
    {
        public UnderfootBits bits;
        public GravelFine gravel;
        public MudRunnels runnels;
        public LeftFine leftFine;
        public FootMap feet;
    }

    public const float SandUnder = 2.6f;

    public override int MakeOrder => 76;
    public override int RaiseOrder => 80;
    public override int DrawRound => 1;

    public override void Make(RaisedIsland island)
    {
        if (!UnderfootLook.On) return;
        var plan = island.plan;
        var (heights, n, step) = (island.heights, island.n, island.step);
        var (fine, shade, made, gravel) = (island.fine, island.shade, plan.made, island.Of<Made>().gravel);
        var look = island.Of<GroundLookStep.Made>();
        var rock = island.Of<BrokenCliffsStep.Made>().rock;
        var path = look.pathNear;
        var village = look.villageMap;
        island.Of<Made>().runnels = MudRunnels.On(made as ILeftByWater, heights, n, step, plan.half, plan.seed);
        island.Of<Made>().leftFine = LeftFine.On(made as ILeftByWater, heights, n, step, plan.half);
        var feet = island.Of<Made>().feet = new FootMap(island.Of<RocksStep.Made>().rocks?.feet ?? new StoneFeet(), new List<Vector2>(island.standing), at => IslandRocks.GroundAt(heights, n, step, plan.half, at), GroundLayers.WeatherFrom(island.worldSeed));
        bool Sand(Vector2 at)
        {
            if (made == null) return IslandRocks.GroundAt(heights, n, step, plan.half, at) < SandUnder;
            made.UnderAt(at, out float sand);
            return sand > 0f;
        }
        UnderfootBits bits = null;
        island.Of<Made>().bits = bits = new UnderfootBits
        {
            seed = island.worldSeed + Mathf.RoundToInt(plan.centre.x) * 3 + Mathf.RoundToInt(plan.centre.y),
            floor = UnderfootFloor.Of(plan),
            stone = Color.Lerp(made != null ? made.Look(MadeLook.Cliff) : GroundPalette.For(plan.kind).rock, GroundPalette.Home.sand, 0.3f),
            sheet = CutLeaves.On && plan.planted != null ? IslandLeaves.Of(plan.planted.biome, plan.planted.living != null) : null,
            ground = at => fine != null && fine.HeightAt(at, out float h) ? h : IslandRocks.GroundAt(heights, n, step, plan.half, at),
            crown = at => shade == null ? 0f : Inside(shade, at) ? shade.At(at).y : 0f,
            caught = feet.CaughtAt,
            sand = Sand,
            closed = at => rock != null && rock.FellFrom(at, bits.ground(at)) || gravel != null && gravel.InWater(at) || made is ILeftByWater { Left: true } left && left.InWater(at) || path != null && path.On(at, UnderfootBits.WayRoom) || made != null && made.WayAt(at) is { z: > 0f } way && new Vector2(way.x, way.y).magnitude < way.z || village != null && village.TroddenAt(at) > 0.3f || plan.built != null && plan.built.Kept(at),
        };
    }

    static bool Inside(PalmPlan.ShadeMap shade, Vector2 at) => at.x > shade.corner.x && at.y > shade.corner.y && at.x < shade.corner.x + shade.width * shade.texel && at.y < shade.corner.y + shade.height * shade.texel;
}
