using System.Collections.Generic;
using UnityEngine;

// The ways of the hanging side of the city above the clouds (docs/design/studies/city-from-ground/quarters/peak/plan.md), each a line of places one's feet pass with half its width and what it is made of: bare rock, planks over the drop, a plank stair, a rope bridge, or the stair hewn through the prow. PeakRock leaves the rock clear along them, PeakHangingWorks lays them, and the maps and tests walk them.
public enum PeakFooting { Rock, Planks, Stair, Bridge, Hewn }

public sealed class PeakWay
{
    public readonly string name;
    public readonly PeakFooting footing;
    public readonly Vector3[] line;
    public readonly float half;

    public PeakWay(string name, PeakFooting footing, float half, params Vector3[] line)
    {
        this.name = name;
        this.footing = footing;
        this.half = half;
        this.line = line;
    }
}

public static class PeakWays
{
    public const float HeadRoom = 2.6f;
    public const string Street = "the plank street", MarketWay = "the market", Homes = "the goats' ledge", Hollow = "the hollow", Hewn = "the dark stair", Lip = "the Lip", Row = "the hung row", Nether = "the nether row", Cleft = "the cleft stair", Long = "the long stair", Spur = "the spur stair", Ladder = "the ladder way";

    public static readonly Vector3 CrownAt = new(-125f, 100f, -52f);

    static readonly PeakWay[] Hanging =
    {
        new("the lift's head", PeakFooting.Rock, 1.6f, new(168f, 4f, 92f), new(146.5f, 4f, 92.3f)),
        new(Street, PeakFooting.Planks, 1.35f, new(147.5f, 4.04f, 92.3f), new(141.4f, 4.04f, 92.3f)),
        new(Street, PeakFooting.Stair, 1.35f, new(141.4f, 4.04f, 92.3f), new(136.4f, 7.4f, 92.3f)),
        new(Street, PeakFooting.Planks, 1.35f, new(136.4f, 7.4f, 92.3f), new(130.6f, 7.4f, 92.3f)),
        new(Street, PeakFooting.Stair, 1.35f, new(130.6f, 7.4f, 92.3f), new(123.4f, 12.04f, 92.5f)),
        new(Street, PeakFooting.Planks, 1.5f, new(123.4f, 12.04f, 92.5f), new(112.4f, 12.04f, 92.8f)),
        new(MarketWay, PeakFooting.Rock, 1.6f, new(113f, 12f, 92.6f), new(84f, 12f, 92.6f)),
        new(Hollow, PeakFooting.Stair, 1.1f, new(84.6f, 12.04f, 91.8f), new(80.6f, 14.02f, 94.6f)),
        new(Hollow, PeakFooting.Rock, 1.3f, new(80.6f, 14f, 94.8f), new(77f, 14f, 98.4f), new(66f, 14f, 101.6f), new(58.6f, 14f, 104.5f)),
        new(Hewn, PeakFooting.Hewn, 0.6f, PeakRock.Stair),
        new(Lip, PeakFooting.Planks, 1.6f, new(35.6f, 20.03f, 111.2f), new(22.6f, 20.03f, 111.2f)),
        new(Cleft, PeakFooting.Planks, 0.9f, new(118f, 12.04f, 94.25f), new(116.4f, 12.04f, 97f), new(116.4f, 12.04f, 101.4f)),
        new(Cleft, PeakFooting.Stair, 0.8f, new(116.4f, 12.04f, 101.4f), new(116.4f, 18f, 111f)),
        new(Cleft, PeakFooting.Planks, 0.95f, new(116.4f, 18f, 110.8f), new(116.8f, 18f, 112.4f), new(119.4f, 18f, 112.4f), new(119.8f, 18f, 110.8f)),
        new(Cleft, PeakFooting.Stair, 0.8f, new(119.8f, 18f, 111f), new(119.8f, 24.04f, 101.4f)),
        new(Cleft, PeakFooting.Planks, 0.9f, new(119.8f, 24.04f, 101.5f), new(119.8f, 24.04f, 95f)),
        new(Homes, PeakFooting.Rock, 1.6f, new(72.5f, 24f, 93.2f), new(114f, 24f, 93.4f)),
        new(Homes, PeakFooting.Planks, 1.5f, new(113.2f, 24.04f, 93.4f), new(122.8f, 24.04f, 93.4f)),
        new(Homes, PeakFooting.Rock, 1.6f, new(122f, 24f, 93.4f), new(131.2f, 24f, 93.2f)),
        new(Long, PeakFooting.Stair, 0.9f, new(88.6f, 12.04f, 88.4f), new(72.4f, 24.04f, 88.6f)),
        new(Long, PeakFooting.Planks, 1.2f, new(72.6f, 24.04f, 88.8f), new(70.4f, 24.04f, 89f), new(71.6f, 24.04f, 92f), new(73.4f, 24.04f, 93.2f)),
        new(Row, PeakFooting.Stair, 0.9f, new(132f, 24.04f, 93.2f), new(143.4f, 17f, 94f)),
        new(Row, PeakFooting.Planks, 0.95f, new(143.2f, 17f, 94f), new(170.6f, 17f, 94f)),
        new(Spur, PeakFooting.Stair, 0.85f, new(170.4f, 17f, 94f), new(180.4f, 10.6f, 93.6f)),
        new(Spur, PeakFooting.Planks, 1f, new(180.2f, 10.6f, 93.6f), new(181.6f, 10.6f, 93.2f), new(181.6f, 10.6f, 91.4f), new(180.2f, 10.6f, 91f)),
        new(Spur, PeakFooting.Stair, 0.85f, new(180.4f, 10.6f, 91f), new(170.2f, 4.04f, 91f)),
        new(Spur, PeakFooting.Planks, 1.1f, new(170.4f, 4.04f, 91f), new(167f, 4.04f, 91.6f)),
        new(Nether, PeakFooting.Stair, 0.9f, new(83.3f, 12.04f, 90.3f), new(76.2f, 7f, 91.6f)),
        new(Nether, PeakFooting.Planks, 0.95f, new(76.4f, 7f, 91.6f), new(56.6f, 7f, 92f)),
        new("the west gallery", PeakFooting.Planks, 0.9f, new(58.4f, 14.03f, 102.6f), new(59f, 14.03f, 99.4f), new(56.6f, 14.03f, 95.8f), new(44.4f, 14.03f, 95.2f)),
        new("the kite bridge", PeakFooting.Planks, 0.8f, new(97.4f, 12.04f, 79.4f), new(97.4f, 12.04f, 77.4f)),
        new("the kite bridge", PeakFooting.Stair, 0.75f, new(97.4f, 12.04f, 77.4f), new(98.6f, 17.05f, 69.2f)),
        new("the kite bridge", PeakFooting.Planks, 0.75f, new(98.6f, 17.05f, 69.4f), new(98.9f, 17.05f, 66.6f)),
        new("the reader's bridge", PeakFooting.Bridge, 0.7f, new(70.6f, 24.04f, 88.4f), new(62.4f, 27.02f, 73.6f)),
    };

    static readonly float[] LadderOut = { 91.1f, 93.2f, 95.9f, 99f, 102.2f, 105.4f, 108.8f, 112.4f };

    public static readonly Vector3 LadderHead = new(125f, 104.04f, 124.4f);

    static List<PeakWay> Ladders()
    {
        var all = new List<PeakWay>();
        const float low = 24.04f, first = 30f, west = 126.4f, east = 142.4f;
        float top = LadderHead.y;
        all.Add(new(Ladder, PeakFooting.Planks, 1.1f, new(130.6f, low, 92.6f), new(132f, low, LadderOut[0]), new(133.6f, low, LadderOut[0])));
        for (int k = 0; k < LadderOut.Length; k++)
        {
            bool goesEast = k % 2 == 0;
            float from = k == 0 ? 133.4f : goesEast ? west : east, to = goesEast ? east : west, over = goesEast ? 1.1f : -1.1f;
            float y0 = k == 0 ? low : Mathf.Lerp(first, top, (k - 1) / 7f), y1 = Mathf.Lerp(first, top, k / 7f);
            all.Add(new(Ladder, PeakFooting.Stair, 0.85f, new(from, y0, LadderOut[k]), new(to, y1, LadderOut[k])));
            if (k < LadderOut.Length - 1) all.Add(new(Ladder, PeakFooting.Planks, 0.95f, new(to - over * 0.2f, y1, LadderOut[k]), new(to + over, y1, LadderOut[k]), new(to + over, y1, LadderOut[k + 1]), new(to - over * 0.2f, y1, LadderOut[k + 1])));
            else all.Add(new(Ladder, PeakFooting.Planks, 1f, new(to + 0.2f, y1, LadderOut[k]), new(LadderHead.x, y1, LadderOut[k]), LadderHead));
        }
        return all;
    }

    public static readonly PeakWay[] All = Together();

    static PeakWay[] Together()
    {
        var ladder = Ladders();
        var all = new PeakWay[Hanging.Length + ladder.Count];
        for (int i = 0; i < all.Length; i++) all[i] = i < Hanging.Length ? Hanging[i] : ladder[i - Hanging.Length];
        return all;
    }

    public static readonly (float x0, float x1, float z0, float z1, float high)[] Decks =
    {
        (83.4f, 106.2f, 78.4f, 90.9f, 12.04f), (151f, 163.4f, 83.14f, 89.8f, 4.04f), (155.5f, 158.5f, 79.6f, 83.14f, 4.04f), (95.4f, 111.4f, 88.9f, 91.6f, 24.04f), (124f, 130f, 88.9f, 91.6f, 24.04f), (146.2f, 152f, 88.1f, 90.94f, 4.04f), (120.7f, 121.7f, 106f, 113.6f, 18f),
    };

    public static float Near(PeakWay w, Vector3 p, out float floor)
    {
        float best = float.MaxValue;
        floor = 0f;
        for (int i = 1; i < w.line.Length; i++)
        {
            Vector3 a = w.line[i - 1], b = w.line[i];
            float dx = b.x - a.x, dz = b.z - a.z, t = Mathf.Clamp01(((p.x - a.x) * dx + (p.z - a.z) * dz) / (dx * dx + dz * dz)), ex = a.x + dx * t - p.x, ez = a.z + dz * t - p.z, d = Mathf.Sqrt(ex * ex + ez * ez);
            if (d >= best) continue;
            best = d;
            floor = Mathf.Lerp(a.y, b.y, t);
        }
        return best;
    }

    const float StepsOff = 0.35f, Level = 0.9f;

    public static bool OnBoards(Vector3 feet)
    {
        foreach (var d in Decks)
            if (feet.x >= d.x0 && feet.x <= d.x1 && feet.z >= d.z0 && feet.z <= d.z1 && Mathf.Abs(feet.y - d.high) < Level) return true;
        float best = StepsOff;
        bool boards = false;
        foreach (var w in All)
        {
            float off = Near(w, feet, out float floor) - w.half;
            if (off >= best || Mathf.Abs(floor - feet.y) > Level) continue;
            (best, boards) = (off, w.footing is not (PeakFooting.Rock or PeakFooting.Hewn));
        }
        return boards;
    }

    public static float Clear(Vector3 p)
    {
        float most = -9f;
        foreach (var w in All)
        {
            if (w.footing == PeakFooting.Hewn) continue;
            float d = Near(w, p, out float floor), up = p.y - floor;
            if (up < -1f || up > HeadRoom + 3f || d > w.half + 4f) continue;
            most = Mathf.Max(most, Mathf.Min(w.half + 0.35f - d, Mathf.Min(up + (w.footing == PeakFooting.Rock ? 0f : 0.3f), HeadRoom - up)));
        }
        return most;
    }
}
