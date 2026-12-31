using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// What the game's own growth and rock leave alone on the dam's island (702): no grass, bush or loose stone on its ways, in its stream, on the wall and its overflow or anywhere the full lake covers (bare); no broken cliff within a few steps of a way, the wall, the overflow or a drowned house, nor under a tree (Rounds); and the ferns and moss of the game's wood under the island's own trees (Wood).
public sealed class DamSpared : IWildWood
{
    public const string GrowsAs = "bamboo";
    public const float Beside = 0.3f, RockBeside = 2.4f, IntoTheWall = 1.8f, Every = 2f, RoundWhole = 1.9f, RoundFades = 2.2f, TreeWhole = 1.2f, TreeFades = 1f, WallRound = 1.5f, StreamRound = 0.8f, HouseRound = 4f;

    readonly DamIsle isle;
    readonly float[] off = new float[DamLand.Wide * DamLand.Wide], rock = new float[DamLand.Wide * DamLand.Wide];
    public readonly KeptGround bare;

    public DamSpared(DamIsle isle)
    {
        this.isle = isle;
        var most = Vector2.one * DamLand.Half;
        bare = new KeptGround(-most, most, 1f);
        Parallel.For(0, DamLand.Wide, j =>
        {
            for (int i = 0; i < DamLand.Wide; i++)
            {
                int c = j * DamLand.Wide + i;
                var p = new Vector2(i - DamLand.Half, j - DamLand.Half);
                float trod = Trodden(p), stands = Mathf.Min(OffWall(p), OffOverflow(p));
                off[c] = Mathf.Min(trod, stands - WallRound);
                rock[c] = Mathf.Min(trod, stands + RockBeside + IntoTheWall);
                bare.cells[(j + 2) * bare.wide + i + 2] = (byte)(255f * Mathf.Clamp01(0.5f - (Mathf.Min(off[c], isle.cover.Under(p) > -0.7f ? -1f : 99f) - Beside) * 0.5f));
            }
        });
    }

    public static float OffWall(Vector2 p)
    {
        var (s, across) = DamSite.On(p);
        return Mathf.Max(Mathf.Abs(s) - DamSite.HalfLong - 3f, Mathf.Max(across - 7f, DamSite.Face(4f) - 2f - across));
    }

    public static float OffOverflow(Vector2 p)
    {
        var d = p - DamSpill.From;
        float along = Vector2.Dot(d, DamSpill.Goes), beside = Mathf.Abs(d.x * DamSpill.Goes.y - d.y * DamSpill.Goes.x);
        return Mathf.Max(beside - DamSite.SpillHalf - 1.6f, Mathf.Max(-5f - along, along - DamSpill.Long - 2f));
    }

    static float OffHouses(Vector2 p)
    {
        float near = Mathf.Min((p - DamDrowned.Tower).magnitude, (p - DamDrowned.Well).magnitude) - HouseRound;
        foreach (var h in DamDrowned.Stood) near = Mathf.Min(near, (p - new Vector2(h.x, h.z)).magnitude - HouseRound);
        return near;
    }

    float Trodden(Vector2 p) => Mathf.Min(Mathf.Min(isle.cover.Way(p), isle.cover.OffStream(p) - StreamRound), Mathf.Min(OffHouses(p), (p - DamSite.Pool).magnitude - 13f));

    public float Trod(Vector2 p) => isle.cover.Way(p);

    public List<KeptRound> Rounds()
    {
        var all = new List<KeptRound>();
        void Round(Vector2 at, float whole, float fades) => all.Add(new KeptRound(new Vector3(at.x, isle.land.Height(at), at.y), whole, fades));
        int by = (int)Every;
        for (int j = 0; j < DamLand.Wide; j += by)
            for (int i = 0; i < DamLand.Wide; i += by)
                if (rock[j * DamLand.Wide + i] < RockBeside) Round(new Vector2(i - DamLand.Half, j - DamLand.Half), RoundWhole, RoundFades);
        foreach (var t in isle.woods.all)
            if (CastlePlants.High(t.tree) * t.size > 3f) Round(new Vector2(t.at.x, t.at.z), TreeWhole, TreeFades);
        return all;
    }

    public PlantedIsland Wood() => new() { biome = GrowsAs, seed = DamSite.Seed, weatherFrom = Vector2.up, peak = DamIsleGround.Peak, bySquares = true, wild = (_, _) => this };

    public void Clear(PlantedIsland planted)
    {
    }

    public bool Bare(Vector2 at) => bare.Kept(at);

    public void Grown(List<PlantedPiece> pieces, System.Func<Vector2, float> height) => pieces.RemoveAll(Refuses);

    public bool Refuses(PlantedPiece p) => p.kind is not (IslandPlant.Bracken or IslandPlant.MossCushion or IslandPlant.Strewn) || p.stem > 0f || Bare(p.Local);
}
