using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// What the game's own growth and rock leave alone on the castle island (#1823): no grass, bush or loose stone on its ways, places, fields, pond and streams (bare), no broken cliff within a few steps of them or of a tree (Rounds); and the ferns and moss of the game's bamboo wood under the island's own trees, which stand for the wood (Wood).
public sealed class CastleSpared : IWildWood
{
    public const string BiomeId = "bamboo";
    public const float Beside = 0.35f, RockBeside = 5f, Every = 2f, RoundWhole = 1.9f, RoundFades = 2.2f, TreeWhole = 1.5f, TreeFades = 1f, PondRound = 1.2f, FieldRound = 1.4f, StreamRound = 0.6f, Islet = 8f, BridgeRound = 4.6f;

    readonly CastleIsle isle;
    readonly float[] off = new float[CastleIsleRaised.Wide * CastleIsleRaised.Wide];
    public readonly KeptGround bare;

    public CastleSpared(CastleIsle isle)
    {
        this.isle = isle;
        bare = new KeptGround(CastleIsleRaised.At(0, 0), CastleIsleRaised.At(CastleIsleRaised.Wide - 1, CastleIsleRaised.Wide - 1), 1f);
        Parallel.For(0, CastleIsleRaised.Wide, j =>
        {
            for (int i = 0; i < CastleIsleRaised.Wide; i++)
            {
                int c = j * CastleIsleRaised.Wide + i;
                off[c] = Off(CastleIsleRaised.At(i, j), c);
                bare.cells[(j + 2) * bare.wide + i + 2] = (byte)(255f * Mathf.Clamp01(0.5f - (off[c] - Beside) * 0.5f));
            }
        });
    }

    bool Tilled(Vector2 p)
    {
        for (int k = 0; k < 9; k++)
            if (isle.land.fields.Holds(p + new Vector2(k % 3 - 1, k / 3 - 1) * FieldRound, 0f)) return true;
        return false;
    }

    public float Trod(Vector2 p)
    {
        int i = Mathf.Clamp(Mathf.RoundToInt(p.x) + CastleIsleRaised.Wide / 2, 0, CastleIsleRaised.Wide - 1), j = Mathf.Clamp(Mathf.RoundToInt(p.y) + CastleIsleRaised.Wide / 2, 0, CastleIsleRaised.Wide - 1);
        return isle.land.fields.Holds(p, 0f) ? 99f : Mathf.Min(off[j * CastleIsleRaised.Wide + i], isle.land.waters.OffCrossing(p) - BridgeRound);
    }

    float Off(Vector2 p, int c)
    {
        Vector2 lo = CastleIslePlan.CourtMin, hi = CastleIslePlan.CourtMax;
        float court = Mathf.Max(Mathf.Max(lo.x - p.x, p.x - hi.x), Mathf.Max(lo.y - p.y, p.y - hi.y)), pond = Mathf.Min(CastlePond.Off(p), (p - CastlePond.At).magnitude - Islet);
        float least = Mathf.Min(Mathf.Min(court, isle.land.walked[c]), pond - PondRound);
        if (pond > 9f) least = Mathf.Min(least, isle.land.trodden[c]);
        if (Tilled(p)) least = Mathf.Min(least, -FieldRound);
        return isle.land.waters.bed[c] > 0.02f ? Mathf.Min(least, -StreamRound) : least;
    }

    public List<KeptRound> Rounds()
    {
        var all = new List<KeptRound>();
        void Round(Vector2 at, float whole, float fades) => all.Add(new KeptRound(new Vector3(at.x, isle.land.Height(at), at.y), whole, fades));
        int by = (int)Every;
        for (int j = 0; j < CastleIsleRaised.Wide; j += by)
            for (int i = 0; i < CastleIsleRaised.Wide; i += by)
                if (off[j * CastleIsleRaised.Wide + i] < RockBeside) Round(CastleIsleRaised.At(i, j), RoundWhole, RoundFades);
        foreach (var t in isle.woods.all)
            if (t.when != CastleIsleWoods.Before) Round(new Vector2(t.at.x, t.at.z), TreeWhole, TreeFades);
        return all;
    }

    public PlantedIsland Wood(CastleIslePlace place) => new() { biome = BiomeId, seed = CastleIsleRock.Seed, weatherFrom = Vector2.up, peak = CastleIsleGround.Peak, bySquares = true, wild = (_, _) => this };

    public void Clear(PlantedIsland planted)
    {
    }

    public bool Bare(Vector2 at) => bare.Kept(at);

    public void Grown(List<PlantedPiece> pieces, System.Func<Vector2, float> height) => pieces.RemoveAll(Refuses);

    public bool Refuses(PlantedPiece p) => p.kind is not (IslandPlant.Bracken or IslandPlant.MossCushion or IslandPlant.Strewn) || p.stem > 0f || Bare(p.Local);
}
