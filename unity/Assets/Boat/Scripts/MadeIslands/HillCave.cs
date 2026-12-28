using System.Collections.Generic;
using UnityEngine;

// The cave of a sleeping hill in which nobody lives (brief 407), as a plan from the hill's own seed, in the net of passages the city's ways are made of (PassageNet, PassageRock), in metres from the island's middle: a sea cave at the foot of a cliff, a way worn inland, a dry hall under the back's shoulder, and over the hall a shaft up to a hole in the turf that one finds from above or not at all. The ground above it is not other than it would be without it, so nobody can tell from the sea which hill holds one. A plan alone: no rock of it is raised yet, and until it is no opening is cut (HillsHanded).
public sealed class HillCave
{
    public const float LeastOver = 9f, LeastLong = 150f, MostLong = 520f, Step = 26f, MouthWide = 9f, MouthHigh = 7f, ShaftWide = 3.4f;

    public readonly SleepingHill hill;
    public readonly PassageNet net;
    public readonly Vector2 mouth, inland;
    public readonly Vector3 hall;
    public readonly float hallRound, hallHigh, length;
    public readonly Vector3 hole;

    HillCave(SleepingHill hill, Vector2 mouth, Vector2 inland, List<Vector2> way, float round, float high)
    {
        (this.hill, this.mouth, this.inland, hallRound, hallHigh) = (hill, mouth, inland, round, high);
        var last = way[^1];
        hall = new Vector3(last.x, 2.2f, last.y);
        length = way.Count * Step;
        hole = new Vector3(last.x, hill.Height(last), last.y);
        net = new PassageNet(hill.seed * 13 + 407);
        net.Add("the mouth", PassageKind.Tube, true, 0f, 0f, new[] { At(mouth - inland * 16f, -4.6f, 15f, 12f), At(mouth, -1.4f, MouthWide + 3f, MouthHigh + 3f), At(mouth + inland * 14f, 0.5f, MouthWide, MouthHigh) });
        var worn = new List<PassagePoint> { At(mouth + inland * 14f, 0.5f, MouthWide, MouthHigh) };
        for (int k = 1; k < way.Count; k++)
        {
            float along = k / (way.Count - 1f), narrow = 0.5f + 0.5f * Mathf.Cos(along * Mathf.PI * 2f);
            worn.Add(At(way[k], Mathf.Lerp(0.5f, 2.2f, along), Mathf.Lerp(2.1f, 4.6f, narrow), Mathf.Lerp(3.4f, 5.6f, narrow)));
        }
        net.Add("the way", PassageKind.Canyon, true, 0.9f, 0f, worn.ToArray());
        net.Hall("the hall", hall.x, hall.y, hall.z, round, round * 0.8f, high, 0.45f);
        net.Add("the shaft", PassageKind.Shaft, false, 0.9f, 0f, new[] { At(last, hall.y + high * 0.75f, ShaftWide * 1.5f, ShaftWide * 1.5f), At(last, (hole.y + hall.y + high) * 0.5f, ShaftWide, ShaftWide), At(last, hole.y + 1f, ShaftWide * 1.3f, ShaftWide * 1.3f) });
        float comesFrom = Mathf.Atan2(way[^2].y - last.y, way[^2].x - last.x);
        for (int k = 0; k < 9; k++)
        {
            float a = comesFrom + Mathf.Lerp(1f, 5.28f, Seeded.Unit(hill.seed, 4075, k)), r = round * Mathf.Lerp(0.42f, 0.7f, Seeded.Unit(hill.seed, 4076, k)), tall = Mathf.Lerp(1.2f, 4f, Seeded.Unit(hill.seed, 4077, k));
            net.stones.Add(new CaveStone { kind = k % 3 == 0 ? CaveStoneKind.Block : CaveStoneKind.Standing, at = new Vector3(hall.x + Mathf.Cos(a) * r, hall.y, hall.z + Mathf.Sin(a) * r), half = k % 3 == 0 ? new Vector3(1.4f, 0.8f, 1.1f) : new Vector3(0.7f, tall, 0.7f), turn = a });
        }
    }

    static PassagePoint At(Vector2 p, float y, float wide, float high) => new(p.x, y, p.y, wide, high);

    public static HillCave Of(SleepingHill hill)
    {
        if (hill.cape != null) return null;
        int first = (int)(Seeded.Unit(hill.seed, 4078, 0) * 180f);
        HillCave best = null;
        float most = 0f;
        for (int k = 0; k < 180; k++)
        {
            if (From(hill, (first + k * 7) % 180 * 2f) is not { } cave) continue;
            float worth = hill.CliffShare(cave.mouth + cave.inland * 20f) - cave.length / 900f;
            if (best != null && worth <= most) continue;
            (best, most) = (cave, worth);
        }
        return best;
    }

    static HillCave From(SleepingHill hill, float bearing)
    {
        var way = new Vector2(Mathf.Sin(bearing * Mathf.Deg2Rad), Mathf.Cos(bearing * Mathf.Deg2Rad));
        float r = hill.reach;
        while (r > 200f && hill.Inland(way * r) < 0f) r -= 4f;
        var mouth = way * r;
        var inland = Uphill(hill, mouth);
        if (hill.CliffShare(mouth + inland * 20f) < 0.8f || hill.Height(mouth + inland * 14f) < MouthHigh + 6f || hill.Height(mouth - inland * 30f) > -4f) return null;
        float high = Mathf.Lerp(16f, 24f, Seeded.Unit(hill.seed, 4079, 1)), round = Mathf.Lerp(17f, 27f, Seeded.Unit(hill.seed, 4079, 2));
        var line = new List<Vector2> { mouth + inland * 14f };
        for (float d = Step; d <= MostLong; d += Step)
        {
            var toward = Uphill(hill, line[^1]);
            float bend = 0.7f * hill.Grain(line[^1], 90f, 141);
            line.Add(line[^1] + new Vector2(toward.x * Mathf.Cos(bend) - toward.y * Mathf.Sin(bend), toward.x * Mathf.Sin(bend) + toward.y * Mathf.Cos(bend)) * Step);
            if (hill.Height(line[^1]) < 6f + LeastOver) return null;
            if (d >= LeastLong && Over(hill, line[^1], round) > 2.2f + high + LeastOver) return new HillCave(hill, mouth, inland, line, round, high);
        }
        return null;
    }

    static float Over(SleepingHill hill, Vector2 at, float round)
    {
        float least = hill.Height(at);
        for (int k = 0; k < 12; k++) least = Mathf.Min(least, hill.Height(at + new Vector2(Mathf.Cos(k * Mathf.PI / 6f), Mathf.Sin(k * Mathf.PI / 6f)) * round));
        return least;
    }

    static Vector2 Uphill(SleepingHill hill, Vector2 p)
    {
        const float E = 30f;
        return new Vector2(hill.Inland(p + Vector2.right * E) - hill.Inland(p - Vector2.right * E), hill.Inland(p + Vector2.up * E) - hill.Inland(p - Vector2.up * E)).normalized;
    }
}
