using UnityEngine;

// How narrow an island's land is at its narrowest (C95, the user, 2026-11-30, on Mawas's grown land read as a second island on a thin neck): the land cut into strips Strip metres wide and at least StripCells of the grid's cells (so a strip across them on the slant holds as many as one square to them) across each of Bearings, the narrowest strip with SideShare or more of the land on each side of it against the mean width that way (the land over its length), the worst bearing's; a round island reads about 1.1, a neck about a half.
public readonly struct IslandNeck
{
    public const int Bearings = 36, StripCells = 4;
    public const float SideShare = 0.2f, Strip = 32f;

    public readonly float narrowest, mean, bearing, land;

    IslandNeck(float narrowest, float mean, float bearing, float land)
    {
        this.narrowest = narrowest;
        this.mean = mean;
        this.bearing = bearing;
        this.land = land;
    }

    public float Ratio => mean > 0f ? narrowest / mean : 0f;

    public static IslandNeck Of(IslandShape shape, float step) => Of(shape.recipe.Reach, step, p => shape.Height(p) > 0f);

    public static IslandNeck Of(float half, float step, System.Func<Vector2, bool> isLand)
    {
        int n = Mathf.CeilToInt(2f * half / step);
        var cells = new System.Collections.Generic.List<Vector2>();
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                var p = new Vector2(-half + (i + 0.5f) * step, -half + (j + 0.5f) * step);
                if (isLand(p)) cells.Add(p);
            }
        return Of(cells, step);
    }

    public static IslandNeck Of(System.Collections.Generic.List<Vector2> cells, float step)
    {
        var worst = new IslandNeck(0f, 0f, 0f, cells.Count * step * step);
        float worstRatio = float.MaxValue;
        if (cells.Count == 0) return worst;
        float strip = Mathf.Max(Strip, step * StripCells), cell = step * step;
        for (int b = 0; b < Bearings; b++)
        {
            float a = b * Mathf.PI / Bearings;
            var d = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            int lo = int.MaxValue, hi = int.MinValue;
            var at = new int[cells.Count];
            for (int k = 0; k < cells.Count; k++)
            {
                at[k] = Mathf.FloorToInt(Vector2.Dot(cells[k], d) / strip);
                lo = Mathf.Min(lo, at[k]);
                hi = Mathf.Max(hi, at[k]);
            }
            var counts = new int[hi - lo + 1];
            foreach (int s in at) counts[s - lo]++;
            float mean = cells.Count * cell / (counts.Length * strip);
            int before = 0, least = int.MaxValue;
            float side = SideShare * cells.Count;
            foreach (int c in counts)
            {
                if (before >= side && cells.Count - before - c >= side) least = Mathf.Min(least, c);
                before += c;
            }
            if (least == int.MaxValue) continue;
            float ratio = least * cell / strip / mean;
            if (ratio < worstRatio)
            {
                worstRatio = ratio;
                worst = new IslandNeck(least * cell / strip, mean, Mathf.Repeat(90f - a * Mathf.Rad2Deg, 180f), cells.Count * step * step);
            }
        }
        return worst;
    }

    public override string ToString() => $"narrowest {narrowest:0} m against a mean {mean:0} m ({Ratio:0.00}, in strips square to {bearing:0} degrees)";
}
