using System;
using System.Collections.Generic;
using UnityEngine;

// The trees of the castle town's island in the game (#1824): the pine wood is the game's own, planted by its own rules and kept off the town, its fields and its roads; the lord's avenue, the orchard, the hedges' bushes and the gardens' trees are the town's, planted where its plan has them.
public sealed class CastleWoods : IWildWood
{
    public const float PlainTall = 8f, OakStem = 0.42f, OtherStem = 0.16f, Beside = 2f;

    readonly CastlePlan plan;
    readonly List<CastleTree> trees;
    readonly Func<Vector2, bool> gone;
    readonly KeptGround paved;

    public CastleWoods(CastlePlan plan, List<CastleTree> trees, KeptGround paved, Func<Vector2, bool> gone) => (this.plan, this.trees, this.paved, this.gone) = (plan, trees, paved, gone);

    public void Clear(PlantedIsland planted)
    {
    }

    public bool Bare(Vector2 at)
    {
        if (gone != null && gone(at) || paved.Kept(at) || plan.InTown(at) || plan.InHold(at) || plan.land.stream.Off(at) < Beside) return true;
        foreach (var w in plan.ways)
            if (w.line.Off(at) < w.half + Beside) return true;
        return CastleTrees.Cleared(plan, at) > 0f;
    }

    public void Grown(List<PlantedPiece> pieces, Func<Vector2, float> height)
    {
        pieces.RemoveAll(p => Bare(p.Local));
        foreach (var t in trees)
            if (t.step >= CastleTrees.Stands && !(gone != null && gone(t.at)) && !plan.ways.Exists(w => w.line.Off(t.at) < w.half)) pieces.Add(Piece(t, pieces.Count));
    }

    static PlantedPiece Piece(CastleTree t, int k)
    {
        var kind = t.kind == CastleWood.Oak ? IslandPlant.Oak : IslandPlant.Hawthorn;
        float tall = PlantedCrowns.Tall(kind, 0), size = t.high / (tall > 0f ? tall : PlainTall);
        return new PlantedPiece { kind = kind, shape = (byte)(k % 2), at = new Vector3(t.at.x, t.foot, t.at.y), size = size, high = size, turn = 360f * Seeded.Unit(k, CastlePlace.Salt), stem = (kind == IslandPlant.Oak ? OakStem : OtherStem) * size, up = Vector3.up };
    }
}
