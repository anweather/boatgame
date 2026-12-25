// The five places on home's island (#1759) and the laying over the whole of it: a boulder slope, an outcrop on a hilltop, the foot of a broken cliff, a beach, and a small cliff of nothing but the one rock beside our broken cliff; and on a level meadow the four of the family side by side, with nothing else laid near them.
using System.Linq;
using UnityEngine;

public static class Five
{
    public static readonly Vector2 Family = new(-711f, 90f);

    public static readonly Told.Place[] Places =
    {
        new() { key = "slope", at = new Vector2(196f, 29f), reach = 45f },
        new() { key = "outcrop", at = new Vector2(738f, 148f), reach = 45f },
        new() { key = "foot", at = new Vector2(105f, 89f), reach = 45f },
        new() { key = "beach", at = new Vector2(-497f, 420f), reach = 45f },
        new() { key = "cliff", at = new Vector2(222f, -322f), reach = 45f },
        new() { key = "family", at = Family, reach = 10f },
    };

    public static readonly Vector2 CliffLo = new(192f, -345f), CliffHi = new(231f, -312f);

    public static bool OwnCliff(Vector2 p) => p.x > CliffLo.x && p.x < CliffHi.x && p.y > CliffLo.y && p.y < CliffHi.y;

    public static OneRockLaid Lay(Isle isle, OneRock[] of, int seed)
    {
        float Ground(Vector2 p) => OwnCliff(p) ? isle.Height(p) : isle.rock.StandsAt(p.x, p.y);
        var stands = isle.island.standing.GroupBy(s => (Mathf.FloorToInt(s.x / 8f), Mathf.FloorToInt(s.y / 8f))).ToDictionary(g => g.Key, g => g.ToArray());
        bool Free(Vector2 p)
        {
            if (of.Length > 1 && (p - Family).magnitude < 24f) return false;
            if (isle.cliffs.InHole(p.x, p.y) && !OwnCliff(p) && isle.rock.Changed(p.x, p.y)) return false;
            int i = Mathf.FloorToInt(p.x / 8f), j = Mathf.FloorToInt(p.y / 8f);
            for (int b = -1; b <= 1; b++)
                for (int a = -1; a <= 1; a++)
                    if (stands.TryGetValue((i + a, j + b), out var some) && some.Any(s => (s - p).sqrMagnitude < 4f)) return false;
            return true;
        }
        var laying = new OneRockLaid(of, seed, Ground, Free);
        laying.stream = isle.Stream;
        for (int k = 0; k < of.Length && of.Length > 1; k++) laying.Lay(Family + new Vector2(0f, 7.4f * (k - 1.5f)), 1.5f, 0.36f, 0.3f, new OneRockLaid.Mix(k, k));
        laying.Cliff(CliffLo, CliffHi, p => OwnCliff(p));
        laying.Island(new Vector2(-840f, -580f), new Vector2(900f, 600f));
        laying.Joined();
        return laying;
    }
}
