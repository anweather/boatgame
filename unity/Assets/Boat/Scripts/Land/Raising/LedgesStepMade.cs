using System.Collections.Generic;
using UnityEngine;

// The pass through broken ledges on an island that has it (704, -ledges-pass), the half the core holds: its rock turned to where it stands and told as the island's own loose rocks are (its stone's colour by bed and by how much sky it sees, moss where the damp lies, lichen where the sun comes, its height over the ground), in quarters at three finenesses, for near, for some way off and for afar; and the boat somebody carved, in the steps' own corners. Raising it is LedgesStep.cs.
public sealed partial class LedgesStep : RaisingStep
{
    public const float SeenTo = 1400f, BoatSeenTo = 45f;
    public static readonly float[] From = { 34f, 130f };

    public sealed class Quarter
    {
        public LandLevels square;
        public RocksStep.Level[] levels;
    }

    public sealed partial class Made
    {
        public List<Quarter> quarters;
        public PathStepsStep.Form boat;
        public Vector3 boatAt;
    }

    public override int MakeOrder => 62;
    public override int RaiseOrder => 22;

    public override void Make(RaisedIsland island)
    {
        if (LedgesGround.In(island.plan.made) is not { } land) return;
        var g = island.Of<Made>();
        var quarters = new Quarter[4];
        GridRows.Each(4, q => quarters[q] = QuarterOf(island, land, q));
        g.quarters = new List<Quarter>(quarters);
        (g.boat, g.boatAt) = (BoatOf(land), land.Placed(land.pass.Left));
    }

    static Quarter QuarterOf(RaisedIsland island, LedgesGround land, int q)
    {
        var quarter = new Quarter { square = new LandLevels(From), levels = new RocksStep.Level[land.kept.levels.Length] };
        for (int l = 0; l < quarter.levels.Length; l++) quarter.levels[l] = LevelOf(island, land, land.kept.levels[l][q]);
        foreach (var v in quarter.levels[0].verts) (quarter.square.lo, quarter.square.hi) = (Vector3.Min(quarter.square.lo, v), Vector3.Max(quarter.square.hi, v));
        return quarter;
    }

    static RocksStep.Level LevelOf(RaisedIsland island, LedgesGround land, LedgesKept.Piece piece)
    {
        var told = LedgesTold.Rock(land, piece, GroundLayers.WeatherFrom(island.worldSeed), Mathf.Clamp01(RockKnown.DampOf(island.plan.made, land.spot.at)));
        return new RocksStep.Level { verts = told.at, normals = told.normals, colors = told.colors, looks = told.looks, lichens = told.lichens, tris = piece.tris };
    }

    static PathStepsStep.Form BoatOf(LedgesGround land)
    {
        var (told, tris, grains) = LedgesTold.Boat(land);
        return new PathStepsStep.Form { verts = told.at, normals = told.normals, tints = told.looks, tells = told.lichens, grains = grains, tris = tris };
    }
}
