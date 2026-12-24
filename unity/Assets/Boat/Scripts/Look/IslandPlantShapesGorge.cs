using UnityEngine;

// The fern of a wet rock wall (#203), one of IslandPlantShapes' kinds: a crown of long fronds that arch and hang, dark at the heart and paler at their tips, leaflets either side near by; further off each frond is two or three drooping strips, so that a clump stays a soft hanging tuft and never a star.
public static partial class IslandPlantShapes
{
    static readonly Color WallFernDeep = new(0.016f, 0.036f, 0.01f, 0.05f), WallFernLit = new(0.06f, 0.115f, 0.028f, 0.05f);

    static ForestShapes.Shape WallFern(int shape, Level level)
    {
        var b = new PlantBrush(20300 + shape * 47);
        int fronds = By(level, 11, 9, 5), parts = By(level, 7, 3, 2);
        for (int f = 0; f < fronds; f++)
        {
            float a = f * 2.39996f + shape, length = b.U(0.55f, 1.05f), droop = b.U(1.5f, 2.2f);
            var way = PlantBrush.Way(a, b.U(0.9f, 1.35f));
            var at = V(0f, 0.02f, 0f);
            for (int k = 0; k < parts; k++)
            {
                float t = (k + 1f) / parts, wide = 0.2f * Mathf.Sin(Mathf.PI * Mathf.Min(1f, 0.22f + t * 0.74f));
                var next = at + way * (length / parts);
                var side = Vector3.Cross(way, Vector3.up).normalized;
                var up = V(way.x * 0.2f, 1f, way.z * 0.2f);
                if (level == Level.Whole)
                    foreach (float s in new[] { -1f, 1f }) b.Kite(next, side * s + way * 0.55f, up, wide, 0.11f, WallFernDeep, WallFernLit, 0.25f + 0.4f * t, 0.12f);
                else b.Kite(at - way * 0.03f, way, up, length / parts * 1.35f, wide * By(level, 0, 78, 100) * 0.01f, WallFernDeep, WallFernLit, 0.2f + 0.45f * t, 0.1f);
                at = next;
                way = (way + V(0f, -droop / parts, 0f)).normalized;
            }
            if (level == Level.Whole) b.Kite(at, way, Vector3.up, 0.16f, 0.06f, WallFernDeep, WallFernLit, 0.7f);
        }
        return b.Done(0.2f);
    }
}
