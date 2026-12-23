using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The giant landing at one moment of the giant's clock (GiantBreath's numbers) as the kit bench draws it: the back lifted by the breath, the pearl lamps swaying on their cords, the garlands about the blowhole drawn in and the water sunk in its well before the spout, the spout itself, and the shut eye open once a day.
public static class GiantAlive
{
    const float Hung = 0.75f, Lit = 0.42f;

    public static PlaceMoment At(float time, IReadOnlyList<Vector3> lamps)
    {
        var well = GiantLandingGround.Blowhole;
        float drawn = GiantBreath.Drawn(time), sunk = GiantBreath.WellDrop(time);
        var foot = new Vector3(well.x, GiantLandingGround.HeightAt(well.x, well.y) + 1.4f, well.y);
        var sways = lamps.Select((at, k) => GiantBreath.LampSways(at.x, at.z, time, k) * Hung).ToArray();
        var cells = lamps.Select((at, k) => (at, sway: sways[k])).GroupBy(l => (Mathf.FloorToInt(l.at.x), Mathf.FloorToInt(l.at.z))).ToDictionary(g => g.Key, g => g.ToList());
        var grid = new Dictionary<(int, int), float>();
        float Lift(float x, float z)
        {
            (x, z) = (x * 0.5f, z * 0.5f);
            int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(z);
            float On(int a, int b) => grid.TryGetValue((a, b), out float l) ? l : grid[(a, b)] = GiantBreath.Lift(a * 2f, b * 2f, time);
            return Mathf.Lerp(Mathf.Lerp(On(i, j), On(i + 1, j), x - i), Mathf.Lerp(On(i, j + 1), On(i + 1, j + 1), x - i), z - j);
        }
        Vector2 Sway(Vector3 v)
        {
            for (int a = -1; a <= 1; a++)
                for (int b = -1; b <= 1; b++)
                    if (cells.TryGetValue((Mathf.FloorToInt(v.x) + a, Mathf.FloorToInt(v.z) + b), out var here))
                        foreach (var (at, sway) in here)
                            if (Vector3.Distance(at, v) < Lit) return sway;
            return Vector2.zero;
        }
        Vector3 Moved(Vector3 v, string look)
        {
            look ??= "";
            var off = new Vector2(v.x, v.z) - well;
            float far = off.magnitude, over = v.y - foot.y;
            if (drawn != 0f && far is > 1f and < 15f && over > 0.4f && !look.StartsWith("giant.thicket") && !look.StartsWith("giant.scale"))
                v += new Vector3(off.x, 0f, off.y) / far * (drawn * 0.42f * Mathf.Clamp01(over / 3f) * Mathf.Sin(Mathf.PI * Mathf.Clamp01((far - 1f) / 13f)));
            if (sunk > 0f && far < 3.5f && look == CityLooks.Slate && over < 0f) v.y -= sunk;
            if (look.StartsWith(GiantGrowth.Pearl) || look.StartsWith(CityLooks.PearlLit))
            {
                var sway = Sway(v);
                v += new Vector3(sway.x, 0f, sway.y);
            }
            return v + Vector3.up * Lift(v.x, v.z);
        }
        var m = new PlaceMoment { lift = Lift, moved = Moved, sways = k => sways[k], piece = r => r.type == "the shut eye" ? GiantLandingWorks.Eye(q => GiantLandingGround.HeightAt(q.x, q.y), GiantBreath.EyeOpen(time), GiantBreath.EyeLooksAt(time)) : r };
        foreach (var (at, size, mist) in GiantBreath.Spout(GiantBreath.SinceSpout(time))) m.spray.Add((foot + at, size, mist));
        return m;
    }
}
