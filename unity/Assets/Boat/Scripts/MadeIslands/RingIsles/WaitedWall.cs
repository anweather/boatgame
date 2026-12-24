using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The wall by the landing of the ring with one gap where those who waited here before have scratched their boats (brief 440): the old ones by the island's seed, most worn faint and a few fresh, no two alike and none over another; and those of the world's own crews, each a boat as it was the day they came out of a storm here, in the world's save. A crew may scratch one when it has lain in the lagoon while a gale or worse went by outside and has died down again (Waits), one for each storm waited out. Places on the wall are metres along it from its middle and up from the floor, all in reach of a hand.
public sealed class WaitedWall
{
    public const int Old = 26, Fresh = 4, MostOwn = 24;
    public const float Low = 0.55f, HandsReach = 2.05f, Room = 0.07f, DaysAYear = 360f, GaleFrom = 4f, DiedDown = 2.6f, WaitedLeast = 300f;
    public const string First = "waited1";

    public readonly List<WaitedMark> old = new(), own = new();
    readonly List<(WaitedMark mark, double day)> kept = new();
    readonly int seed;

    public WaitedWall(int seed)
    {
        this.seed = seed;
        for (int k = 0, tried = 0; k < Old && tried < 4000; tried++)
        {
            float V(int c) => Seeded.Unit(seed, tried, c, 4407);
            var hull = V(0) < 0.45f ? WaitedMark.Hull.Raft : V(0) < 0.72f ? WaitedMark.Hull.Canoe : WaitedMark.Hull.Ship;
            float length = hull == WaitedMark.Hull.Ship ? Mathf.Lerp(14f, 30f, V(1)) : hull == WaitedMark.Hull.Canoe ? Mathf.Lerp(5f, 11f, V(1)) : Mathf.Lerp(6f, 13f, V(1));
            int masts = hull == WaitedMark.Hull.Ship ? 1 + (int)(V(2) * 2.99f) : V(2) < 0.75f ? 1 : 0;
            float years = k < Fresh ? 3f * V(3) : Mathf.Lerp(6f, 90f, V(3));
            var mark = new WaitedMark(hull, length, masts, V(4) < 0.7f, 1 + (int)(V(5) * (hull == WaitedMark.Hull.Ship ? 7.9f : 3.9f)), (int)(V(6) * V(6) * 5f), (int)(V(7) * 1e6f), years, 0f, 0f);
            if (old.Any(o => o.Like(mark)) || Free(mark, tried) is not { } at) continue;
            old.Add(mark.At(at.x, at.y));
            k++;
        }
    }

    bool Clear(in WaitedMark mark, float u, float up)
    {
        foreach (var o in old.Concat(own))
            if (Mathf.Abs(o.u - u) < 0.5f * (o.Wide + mark.Wide) + Room && up < o.up + o.Tall + Room && o.up < up + mark.Tall + Room) return false;
        return true;
    }

    Vector2? Free(in WaitedMark mark, int salt)
    {
        float wide = RingShelter.RoomHalf - 1f - 0.5f * mark.Wide, high = HandsReach - Low - mark.Tall;
        for (int k = 0; k < 300; k++)
        {
            float a = 2f * Seeded.Unit(seed, salt * 331 + k, 0, 4408) - 1f, u = 0.62f * wide * a * Mathf.Abs(a) + 0.38f * wide * a, up = Low + Mathf.Max(0f, high) * Seeded.Unit(seed, salt * 331 + k, 1, 4408);
            if (Clear(mark, u, up)) return new Vector2(u, up);
        }
        return null;
    }

    public WaitedMark? Scratch(WaitedMark boat, double day)
    {
        if (own.Count >= MostOwn || Free(boat, 9001 + own.Count) is not { } at) return null;
        var mark = boat.At(at.x, at.y);
        own.Add(mark);
        kept.Add((mark, day));
        return mark;
    }

    public string Saved => kept.Count == 0 ? "" : First + ";" + string.Join(";", kept.Select(k => k.mark.Text(k.day)));

    public bool Load(string text, double now)
    {
        own.Clear();
        kept.Clear();
        if (string.IsNullOrEmpty(text)) return true;
        var parts = text.Split(';');
        if (parts[0] != First) return false;
        foreach (string part in parts.Skip(1).Take(MostOwn))
        {
            if (!WaitedMark.TryRead(part, now, out var mark)) continue;
            own.Add(mark);
            kept.Add((mark, now - mark.years * DaysAYear));
        }
        return true;
    }

    public sealed class Waits
    {
        float waited;
        public bool MayScratch { get; private set; }

        public void Step(bool inTheLagoon, float windOutside, float dt)
        {
            if (!inTheLagoon) (waited, MayScratch) = (0f, false);
            else if (windOutside >= GaleFrom) waited += dt;
            else if (windOutside < DiedDown && waited > 0f) (waited, MayScratch) = (0f, MayScratch || waited >= WaitedLeast);
        }

        public bool Scratched()
        {
            bool may = MayScratch;
            MayScratch = false;
            return may;
        }
    }
}
