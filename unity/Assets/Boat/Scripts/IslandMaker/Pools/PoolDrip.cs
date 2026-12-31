using System.Collections.Generic;
using UnityEngine;

// The row on an island of pools where things hang under the drip and turn to stone (brief 419, TurnsToStone): a pole on two forked posts before the highest wall one can stand under beside the way up, Pegs pegs along it, three things others hung there long ago and one hung some days since; the last peg is free. From the island's seed alone. Its shapes go into the stone's own (Lay), in its own colours: old wood and leather rusty, white as the stone comes.
public sealed class PoolDrip
{
    public const int Pegs = 5, Free = 4;
    public const float Apart = 0.52f, High = 1.62f, Off = 0.5f, LeastWall = 2.4f, WallAt = 1.7f, WallHolds = 1.3f, FromTheWay = 9f, Long = Apart * (Pegs - 1) + 0.7f;
    static readonly (HungThing thing, float days)[] Hung = { (HungThing.Sandal, 900f), (HungThing.SmallBoat, 900f), (HungThing.Doll, 900f), (HungThing.Glove, 3f) };

    public readonly Vector2 at, along, faces;
    public readonly float ground;
    public readonly TurnsToStone[] things;

    PoolDrip(Vector2 at, Vector2 faces, float ground)
    {
        (this.at, this.faces, this.ground, along) = (at, faces, ground, new Vector2(faces.y, -faces.x));
        things = new TurnsToStone[Hung.Length];
        for (int k = 0; k < Hung.Length; k++) things[k] = new TurnsToStone(Hung[k].thing, -Hung[k].days);
    }

    public Vector3 Peg(int k)
    {
        var p = at + along * (Apart * (k - 0.5f * (Pegs - 1)));
        return new Vector3(p.x, ground + High, p.y);
    }

    public static PoolDrip On(PoolIsle isle)
    {
        PoolDrip best = null;
        foreach (var b in isle.basins)
        {
            if (!b.Wet || b.hangs || b.level < isle.head * 0.3f || best != null && b.level < best.ground + LeastWall) continue;
            foreach (float middle in b.Crosses) best = Under(isle, b, b.Way(middle), b.at + b.Way(middle) * b.Edge(middle), best);
        }
        return best;
    }

    static PoolDrip Under(PoolIsle isle, PoolBasin b, Vector2 to, Vector2 lip, PoolDrip best)
    {
        for (float off = 0.5f; off < 2.2f; off += 0.2f)
        {
            var p = lip + to * (off + Off);
            float ground = isle.Top(p);
            if (b.Rim - ground < LeastWall || b.Rim - ground > 7f) continue;
            if ((best == null || ground > best.ground) && Stands(isle, p, to, ground)) best = new PoolDrip(p, to, ground);
        }
        return best;
    }

    static bool Stands(PoolIsle isle, Vector2 p, Vector2 faces, float ground)
    {
        if (isle.Top(p - faces * WallAt) < ground + WallHolds) return false;
        var along = new Vector2(faces.y, -faces.x);
        for (int k = -1; k <= 1; k++)
            for (float off = 0f; off < 1.3f; off += 0.6f)
                if (Mathf.Abs(isle.Top(p + along * (0.5f * Long * k) + faces * off) - ground) > 0.6f) return false;
        foreach (var on in isle.climb)
            if ((on - p).magnitude < FromTheWay && Mathf.Abs(isle.Top(on) - ground) < 2.5f) return true;
        return false;
    }

    public void Lay(PoolStone stone, float day)
    {
        Vector3 east = new(along.x, 0f, along.y), out1 = new(faces.x, 0f, faces.y), low = new(at.x, ground, at.y);
        var pole = low + Vector3.up * (High + 0.09f);
        stone.Lump(pole, Vector3.up * 0.035f, east * (0.5f * Long), out1 * 0.035f, 0.55f);
        foreach (float side in new[] { -1f, 1f })
        {
            var foot = low + east * (side * (0.5f * Long - 0.12f));
            stone.Lump(foot + Vector3.up * 0.25f * High, east * 0.05f, Vector3.up * (0.87f * High), out1 * 0.05f, 0.6f);
            stone.Lump(foot + Vector3.up * (High + 0.13f) + east * 0.07f, out1 * 0.025f, (Vector3.up + east * 0.6f) * 0.11f, east * 0.025f, 0.6f);
            stone.Lump(foot + Vector3.up * (High + 0.13f) - east * 0.07f, out1 * 0.025f, (Vector3.up - east * 0.6f) * 0.11f, east * 0.025f, 0.6f);
        }
        for (int k = 0; k < Pegs; k++)
        {
            stone.Lump(Peg(k) + out1 * 0.05f + Vector3.up * 0.07f, Vector3.up * 0.013f, out1 * 0.07f, east * 0.013f, 0.7f);
            if (k < things.Length) Lay(stone, things[k], Peg(k) + out1 * 0.08f, east, out1, day);
        }
    }

    public static void Lay(PoolStone stone, TurnsToStone hung, Vector3 peg, Vector3 east, Vector3 out1, float day)
    {
        float thick = hung.Thick(day), old = Mathf.Lerp(0.95f, 0.06f, Mathf.Sqrt(hung.Share(day)));
        void Part(float x, float down, float z, float wide, float tall, float deep, float leans = 0f)
        {
            Vector3 up = Vector3.up * Mathf.Cos(leans) + east * Mathf.Sin(leans), side = east * Mathf.Cos(leans) - Vector3.up * Mathf.Sin(leans);
            stone.Lump(peg + east * x - Vector3.up * down + out1 * z, side * (wide + thick), up * (tall + thick), out1 * (deep + thick), old);
        }
        Part(0f, 0.05f, 0f, 0.006f, 0.1f, 0.006f);
        switch (hung.thing)
        {
            case HungThing.Sandal:
                Part(0f, 0.28f, 0f, 0.05f, 0.14f, 0.012f);
                Part(0.012f, 0.2f, 0f, 0.045f, 0.06f, 0.014f);
                Part(-0.028f, 0.24f, 0.04f, 0.01f, 0.075f, 0.012f, -0.45f);
                Part(0.028f, 0.24f, 0.04f, 0.01f, 0.075f, 0.012f, 0.45f);
                break;
            case HungThing.SmallBoat:
                Part(0f, 0.3f, 0f, 0.19f, 0.045f, 0.055f);
                Part(-0.15f, 0.275f, 0f, 0.055f, 0.04f, 0.03f, -0.5f);
                Part(0.15f, 0.275f, 0f, 0.055f, 0.04f, 0.03f, 0.5f);
                Part(0f, 0.18f, 0f, 0.009f, 0.11f, 0.009f);
                Part(0.05f, 0.18f, 0f, 0.05f, 0.075f, 0.006f);
                break;
            case HungThing.Doll:
                Part(0f, 0.17f, 0f, 0.048f, 0.055f, 0.045f);
                Part(0f, 0.3f, 0f, 0.055f, 0.09f, 0.035f);
                Part(-0.085f, 0.27f, 0f, 0.055f, 0.018f, 0.018f, -0.5f);
                Part(0.085f, 0.27f, 0f, 0.055f, 0.018f, 0.018f, 0.5f);
                Part(-0.032f, 0.43f, 0f, 0.02f, 0.075f, 0.02f, 0.1f);
                Part(0.032f, 0.43f, 0f, 0.02f, 0.075f, 0.02f, -0.1f);
                break;
            case HungThing.Glove:
                Part(0f, 0.2f, 0f, 0.045f, 0.07f, 0.018f);
                for (int k = 0; k < 4; k++) Part(-0.034f + 0.023f * k, 0.3f + (k is 1 or 2 ? 0.012f : 0f), 0f, 0.01f, 0.05f, 0.012f);
                Part(0.062f, 0.24f, 0f, 0.012f, 0.045f, 0.013f, -0.6f);
                break;
            case HungThing.SailScrap:
                Part(0f, 0.27f, 0f, 0.11f, 0.16f, 0.008f);
                Part(0.05f, 0.4f, 0f, 0.05f, 0.07f, 0.008f, 0.3f);
                break;
            case HungThing.Coconut:
                Part(0f, 0.22f, 0f, 0.075f, 0.085f, 0.075f);
                break;
            default:
                Part(0f, 0.2f, 0f, 0.06f, 0.075f, 0.03f);
                Part(0.02f, 0.13f, 0f, 0.025f, 0.03f, 0.025f);
                break;
        }
    }
}
