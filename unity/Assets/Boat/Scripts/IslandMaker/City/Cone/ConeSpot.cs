using System;
using UnityEngine;

// A place on the cone's landing quarter as its works are drawn there (ConeLandingWorks): how far out and along, its height, the pen, and where a point of the mountain lies as the piece sees it.
public sealed class ConeSpot
{
    public ConePen p;
    public float r0, s0, y;
    Vector3 corner;
    Quaternion back;

    public ConeSpot(float r, float s, float y, ConePen p, Vector3 corner, float turn)
    {
        (r0, s0, this.y, this.p, this.corner) = (r, s, y, p, corner);
        back = Quaternion.Euler(0f, -turn, 0f);
    }

    public Vector3 On(float r, float s, float up = 0f)
    {
        var q = ConeLandingGround.At(r, s);
        return back * (new Vector3(q.x, corner.y + up, q.y) - corner);
    }

    public float Ground(Vector3 local)
    {
        var w = corner + Quaternion.Inverse(back) * local;
        return ConeLandingGround.HeightAt(w.x, w.z) - corner.y;
    }

    public static void Put(SettlementPlan plan, string what, float r, float s, float y, Action<ConeSpot> laid)
    {
        var recipe = new KitRecipe("plain", what, BuildingRole.Street, true, 1f, 1f, plan.pieces.Count);
        var at = ConeLandingGround.At(r, s);
        float turn = FishingQuarter.Bearing(-ConeLandingGround.Out(r, s));
        var corner = new Vector3(at.x, y, at.y);
        var pen = new ConePen(recipe);
        laid(new ConeSpot(r, s, y, pen, corner, turn));
        plan.pieces.Add((recipe, corner, turn));
    }
}
