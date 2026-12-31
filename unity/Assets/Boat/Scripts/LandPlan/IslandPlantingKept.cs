using System.Collections.Generic;
using UnityEngine;

// An island's planting read from what was kept of it, or laid, seated on the rock and kept (#1708, brief 572): a small island's whole in a file of its own (WorkKept), a big one's trees a part of its land's (LandKept), its low plants still laid as one comes near.
public sealed partial class IslandPlanting
{
    public static IslandPlanting Kept(IslandPlan plan, float[] heights, int n, float step, List<Vector3> solid, System.Action<IslandPlanting> seat, LandKept land)
    {
        var planted = plan.planted;
        IslandPlanting Seated(IslandPlanting laid)
        {
            seat(laid);
            return laid;
        }
        if (planted.over is { } over) return Seated(Lay(planted, over, Heights(over, n, step, plan.half), n, step, plan.half, solid));
        if (planted.bySquares && RulesOf(planted) is { } rules) return Begun(planted, rules, plan.made, heights, n, step, plan.half, solid).BySquares(rules, seat, land);
        if (!WorkKept.On || planted.living != null) return Seated(Lay(planted, plan.made, heights, n, step, plan.half, solid));
        planted.home?.Ready();
        string print = PrintOf(plan, n, solid);
        IslandPlanting kept = null;
        if (WorkKept.Read(print, r =>
            {
                var g = new IslandPlanting(planted, plan.made, heights, n, step, plan.half);
                g.pieces.AddRange(r.Take<PlantedPiece>());
                g.shade.AddRange(r.Take<PalmPlan.Standing>());
                var crowned = r.Take<HomePlanted.FarCrown>();
                if (planted.home != null) planted.home.CrownsNow = crowned;
                kept = g;
            })) return kept;
        var made = Seated(Lay(planted, plan.made, heights, n, step, plan.half, solid));
        if (made == null) return null;
        var (pieces, shade, crowns) = (made.pieces.ToArray(), made.shade.ToArray(), planted.home?.CrownsNow);
        WorkKept.Write(print, w =>
        {
            w.Put(pieces);
            w.Put(shade);
            w.Put(crowns);
        });
        return made;
    }

    IslandPlanting BySquares(PlantRule[] rules, System.Action<IslandPlanting> seat, LandKept land)
    {
        foreach (var rule in rules) Roomiest = Mathf.Max(Roomiest, rule.room * rule.size.y);
        squares = new PlantSquares(this, rules, half);
        if (land.Read("trees", r =>
            {
                squares.TakeStanding(r);
                r.Take<float>().CopyTo(shades, 0);
                var (all, crowned) = (r.Take<PlantedPiece>(), r.Take<PalmPlan.Standing>());
                pieces.Clear();
                shade.Clear();
                pieces.AddRange(all);
                shade.AddRange(crowned);
            })) return this;
        squares.Standing(pieces, shade);
        var under = (float[])shades.Clone();
        seat?.Invoke(this);
        var (stand, over) = (pieces.ToArray(), shade.ToArray());
        land.Keep("trees", w =>
        {
            squares.PutStanding(w);
            w.Put(under);
            w.Put(stand);
            w.Put(over);
        });
        return this;
    }

    static string PrintOf(IslandPlan plan, int n, List<Vector3> solid)
    {
        var planted = plan.planted;
        var print = WorkKept.Print("planted " + planted.biome, plan);
        print.Add(planted.seed);
        print.Near(planted.peak);
        foreach (int many in new[] { n, solid.Count, planted.lines.Count, planted.rounds.Count, planted.built.Count, planted.trodden.Count, planted.streets.Count, planted.tors.Count }) print.Add(many);
        print.Near(planted.view ?? Vector2.zero);
        print.Near(planted.landing ?? Vector2.zero);
        foreach (var round in planted.rounds) print.Near(round.at);
        return print.Said();
    }
}
