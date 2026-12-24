using System.Collections.Generic;
using UnityEngine;

// The islands in chains (-no-rows, off): what stands in squares of 6 km when it is laid (IslandLayout) is drawn to bent lines, as islands stand along a ridge or an old arc of fire, the largest toward the middle of a line and the lines dying out at both ends, with open water between them. A line is one of the seed's (Lines: one to each Cell of the sea, bent, 40 to 100 km from end to end); an island goes to the nearest within Drawn of where it was laid, some way aside by the line's own breadth and no further than Furthest from where it was laid, so the warm south keeps its own, and one with no line near keeps about its place, a lone landmark. IslandRoom keeps water between them and says what never moves. The world is laid whole, once a seed, as it is without.
public static class IslandChains
{
    public const string Flag = "-no-rows";
    public const float Cell = 40000f, Drawn = 20000f, Aside = 8000f, Furthest = 24000f, Along = 0.3f, ToTheMiddle = 0.45f;
    const int Beads = 60, LineSalt = 975, OwnSalt = 1040;

    public static bool On => CommandLine.Has(Flag);

    public sealed class Line
    {
        public Vector2 from, bend, to;
        public float broad;

        public Vector2 At(float t) => from * ((1f - t) * (1f - t)) + bend * (2f * t * (1f - t)) + to * (t * t);
    }

    public static List<Line> Lines(int worldSeed)
    {
        var lines = new List<Line>();
        int across = Mathf.RoundToInt(World.Around / Cell);
        for (int j = -2; j <= 1; j++)
            for (int i = 0; i < across; i++) lines.Add(LineOf(worldSeed, i, j));
        return lines;
    }

    static Line LineOf(int worldSeed, int i, int j)
    {
        float U(int k) => Seeded.Unit(worldSeed, i, j, LineSalt + k);
        var middle = new Vector2(World.West + (i + 0.2f + 0.6f * U(0)) * Cell, (j + 0.3f + 0.4f * U(1)) * Cell * 0.8f);
        var way = Vector2.right;
        for (int k = 2; k < 20; k += 2)
        {
            way = new Vector2(U(k) * 2f - 1f, U(k + 1) * 2f - 1f);
            if (way.sqrMagnitude <= 1f && way.sqrMagnitude >= 0.05f) break;
        }
        way = way.normalized;
        var side = new Vector2(-way.y, way.x);
        float half = Mathf.Lerp(26000f, 48000f, U(40)), bow = (U(41) < 0.5f ? -1f : 1f) * Mathf.Lerp(0.35f, 0.9f, U(42)) * half;
        return new Line { from = middle - way * half - side * bow * 0.5f, bend = middle + side * bow, to = middle + way * half - side * bow * 0.5f, broad = Mathf.Lerp(900f, 3200f, U(43)) };
    }

    public static void Lay(int worldSeed, List<PlacedIsland> placed, IList<Vector3> avoid)
    {
        var room = new IslandRoom(worldSeed, placed, avoid);
        var lines = Lines(worldSeed);
        foreach (var b in room.bodies)
        {
            float U(int k) => Seeded.Unit(worldSeed, b.key, OwnSalt + k);
            var line = Nearest(lines, b.middle, out int bead);
            if (line == null) room.Near(b, b.middle + new Vector2(U(0) - 0.5f, U(1) - 0.5f) * Aside);
            else if (!OnTheLine(room, b, line, bead)) room.Near(b, b.middle);
        }
    }

    static Line Nearest(List<Line> lines, Vector2 at, out int bead)
    {
        Line best = null;
        float least = Drawn;
        bead = 0;
        foreach (var line in lines)
            for (int k = 0; k <= Beads; k++)
            {
                float d = World.Distance(line.At(k / (float)Beads), at);
                if (d >= least) continue;
                least = d;
                best = line;
                bead = k;
            }
        return best;
    }

    static bool OnTheLine(IslandRoom room, IslandRoom.Body b, Line line, int bead)
    {
        float large = Mathf.InverseLerp(100f, 2500f, b.reach);
        int wanted = Mathf.RoundToInt(Mathf.Lerp(bead, Beads * 0.5f, ToTheMiddle * large)), most = Mathf.RoundToInt(Beads * Along);
        for (int wider = 1; wider <= 3; wider++)
            for (int n = 0; n <= 2 * most; n++)
                if (StandsAt(room, b, line, wanted + (n % 2 == 0 ? n / 2 : -(n + 1) / 2), line.broad * wider)) return true;
        return false;
    }

    static bool StandsAt(IslandRoom room, IslandRoom.Body b, Line line, int bead, float aside)
    {
        if (bead < 0 || bead > Beads) return false;
        var on = line.At(bead / (float)Beads);
        if (World.Distance(on, b.middle) > Furthest) return false;
        float U(int s) => Seeded.Unit(room.worldSeed, b.key, OwnSalt + 10 + 2 * bead + s) * 2f - 1f;
        return room.At(b, on + new Vector2(U(0), U(1)) * aside);
    }
}
