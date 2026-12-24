// An island cut in two (brief 421) for the sea bench, the game's own: its ground as its plan holds it, its walls as CutCliffs cuts them, coarse far off and fine by the eye; a stand-in wood of trees 8 to 15 m high, birds of 1.3 m across their wings and a raft of nine metres with two people for a measure. `cut <seed> <cut>` prints its numbers, `cut-land <folder> <seed> <cut> <eye> <x> <z>` writes what is drawn for one eye (Eyes), `cut-plan <file.pgm> <seed> <cut>` its ground from above.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using UnityEngine;

public sealed class CutDrawn : IsleDrawn
{
    public readonly CutIsle isle;

    public CutDrawn(int seed, float cut, Vector2 centre) : this(new CutIsle(seed, cut), centre) { }

    CutDrawn(CutIsle isle, Vector2 centre) : base(isle, CutLand.Shape(isle), CutLand.Step(isle), isle.reach, isle.tint, centre) => this.isle = isle;

    public static int Numbers(int seed, float cut)
    {
        var made = new CutDrawn(seed, cut, Vector2.zero);
        var isle = made.isle;
        Console.WriteLine($"{seed}: highest {isle.peak:0} m, table {isle.high:0}, half {isle.longHalf:0} along and {isle.wideHalf:0} across, cut toward {isle.bearing:0}, bend {isle.bendDeep:0}, stone {isle.stoneHigh:0} m up, way {isle.ravine.Length:0} m at {isle.grade:0.00}, {isle.valleys.Length} valleys, landing toward {isle.landingBearing:0}, square {made.side:0} in steps of {made.step:0.0}");
        for (float y = 5f; y < isle.high; y += 50f)
        {
            var open = Enumerable.Range(0, 400).Select(k => isle.bearing - 20f + 0.1f * k).Where(a => isle.SeenThrough(a, y)).ToList();
            Console.WriteLine($"  day through it at {y:0} m: {(open.Count == 0 ? "none" : $"{open.Count * 0.1f:0.0} degrees round {open.Average():0.0}")}");
        }
        foreach (int level in new[] { 0, 1, 2, 3 })
        {
            var keys = made.rock.Chunks.At(level);
            if (level > made.rock.Chunks.KeptTo)
            {
                Console.WriteLine($"  {CliffKey.CellOf(level)} m: {keys.Count} pieces, made when near");
                continue;
            }
            var pieces = new CliffPiece[keys.Count];
            LowWork.For(0, keys.Count, k => pieces[k] = made.rock.Piece(keys[k], out _));
            Console.WriteLine($"  {CliffKey.CellOf(level)} m: {keys.Count} pieces, {pieces.Count(p => p.Triangles > 0)} with rock, {pieces.Sum(p => (long)p.Triangles)} triangles, {pieces.Sum(p => (long)p.Bytes) / 1048576.0:0.0} MB, most corners {pieces.Max(p => p.rock.corners.Length)}");
        }
        Console.WriteLine($"  from afar {CutFar.Of(isle).tris.Length / 3} triangles");
        return 0;
    }

    public static int Plan(string file, int seed, float cut)
    {
        var isle = new CutIsle(seed, cut);
        Lit(file, isle.half, isle.peak, isle.Ground);
        return 0;
    }

    float Wood(Vector2 p, float h)
    {
        float low = Mathf.Clamp01((isle.TopAt(p) - h - 8f) / 14f), clumps = Mathf.Clamp01(0.5f + 1.3f * isle.Lumps(p.x / 95f, 7f, p.y / 95f, 50) + 0.5f * isle.Lumps(p.x / 28f, 7f, p.y / 28f, 51));
        return Mathf.Clamp01((h - 3f) / 4f) * (1f - Mathf.Clamp01((Slope(p) - 0.95f) / 0.5f)) * Mathf.Lerp(0.55f * clumps, 0.55f + 0.45f * clumps, low);
    }

    void Trees(Vector3 eye)
    {
        const float apart = 6.5f;
        int m = Mathf.CeilToInt(isle.half / apart), wide = 2 * m + 1;
        Vector2 At(int i, int j) => new Vector2(i - m + 0.8f * Shaping.Unit(i, j, 1000), j - m + 0.8f * Shaping.Unit(i, j, 1001)) * apart;
        var stands = new float[wide * wide];
        LowWork.For(0, wide, j =>
        {
            for (int i = 0; i < wide; i++)
            {
                var p = At(i, j);
                float h = High(p.x, p.y);
                bool grows = h > 2.8f && Mathf.Abs(p.x) < isle.half - 20f && Mathf.Abs(p.y) < isle.half - 20f && isle.ravine.Near(p).off > 2.6f && Shaping.Unit(i, j, 1002) < Wood(p, h) && !rock.Changed(p.x, p.y);
                stands[j * wide + i] = grows ? h : float.NaN;
            }
        });
        for (int k = 0; k < stands.Length; k++)
        {
            float h = stands[k];
            if (float.IsNaN(h)) continue;
            int i = k % wide, j = k / wide;
            var p = At(i, j);
            float U(int c) => Shaping.Unit(i, j, 1000 + c);
            float off = (new Vector3(p.x, h, p.y) - eye).magnitude;
            if (off < 7f) continue;
            var plant = U(3) < 0.5f ? Plant.Broadleaf : U(3) < 0.72f ? Plant.Dome : Plant.Spreading;
            float high = plant == Plant.Broadleaf ? Mathf.Lerp(8f, 15f, U(4)) : Mathf.Lerp(5f, 10f, U(4));
            Put(Shapes.Of(plant, plant is Plant.Tiers or Plant.Spreading ? (U(6) < 0.6f ? 0 : 1) : 0, off < 45f ? 0 : off < 170f ? 1 : 2), new Vector3(p.x, h - 0.4f, p.y), high, U(7) * 6.283f, (plant == Plant.Broadleaf ? new Color(3.5f, 3.4f, 2.4f) : new Color(1.8f, 1.75f, 1.25f)) * (0.75f + 0.5f * U(5)));
        }
    }

    void Birds(Vector3 eye)
    {
        var white = Packed(new Color(0.75f, 0.74f, 0.7f));
        for (int k = 0; k < 420; k++)
        {
            float U(int c) => Shaping.Unit(k, isle.seed, 2000 + c);
            bool inside = k % 3 != 0;
            float v = (U(0) * 2f - 1f) * isle.longHalf * 0.95f, y = 14f + Mathf.Pow(U(1), 1.5f) * isle.high * 0.8f, w = isle.HalfWide(isle.MidAt(v, y) + (U(2) - 0.5f), v, y);
            var flat = inside ? isle.At(isle.MidAt(v, y) + (U(2) * 2f - 1f) * w * 0.7f, v) : IslandShape.Compass(U(3) * 360f) is var way ? way * (isle.ShoreAt(way) + 10f + 60f * U(4)) : default;
            var at = new Vector3(flat.x, y, flat.y);
            if (isle.Rock(at) > -1.5f || (at - eye).magnitude < 14f) continue;
            float turn = U(5) * 6.283f, beat = (U(6) - 0.3f) * 0.5f;
            Bird(at, turn, beat, white);
        }
    }

    void Cairn()
    {
        var on = new Vector2(isle.stone.x, isle.stone.z) + isle.across * (isle.side * 5.4f) - isle.along * (Mathf.Sign(isle.stoneAt - isle.beachAt) * 6.3f);
        float y = isle.StandsOn(on, High(on.x, on.y)) - 0.05f;
        for (int k = 0; k < 7; k++)
        {
            float wide = 0.85f - 0.11f * k, tall = 0.2f - 0.012f * k;
            Box(new Vector3(on.x + 0.05f * Mathf.Sin(k * 2.1f), y, on.y + 0.05f * Mathf.Cos(k * 3.3f)), k * 47f, new Vector3(0f, 0.5f * tall, 0f), new Vector3(wide, tall, wide * 0.8f), new Color(0.31f, 0.2f, 0.14f) * (0.85f + 0.1f * (k % 3)));
            y += tall;
        }
    }

    Vector2 From(float bearing, float away)
    {
        var way = IslandShape.Compass(bearing);
        return way * (isle.ShoreAt(way) + away);
    }

    Eye Sees(string which)
    {
        float along = isle.bearing, home = new[] { along + CutPlaces.Turned, along - CutPlaces.Turned }.OrderByDescending(b => Mathf.Abs(Mathf.Cos(b * Mathf.Deg2Rad))).First();
        Eye Afar(float bearing, float away, float fov, float raftAway, float aside)
        {
            Vector2 at = From(bearing, away), way = IslandShape.Compass(bearing), r = From(bearing, raftAway) + new Vector2(way.y, -way.x) * aside;
            float d = at.magnitude;
            return new Eye { at = On(at, 2.6f), to = new Vector3(0f, 2.6f + d * Mathf.Tan(fov * 0.2f * Mathf.Deg2Rad), 0f), fov = fov, raft = r, raftTurn = bearing + 115f };
        }
        Vector2 In(float u, float v) => isle.At(isle.Mid(v) + u, v);
        float to = isle.stoneAt > isle.beachAt ? 1f : -1f;
        switch (which)
        {
            case "8": return Afar(home, 8000f, 11f, 7700f, 18f);
            case "3": return Afar(home + 24f, 3000f, 24f, 2850f, -26f);
            case "1": return Afar(home + 12f, 1000f, 48f, 880f, 34f);
            case "through":
                float best = along, y = 0.62f * isle.high;
                var open = Enumerable.Range(0, 400).Select(k => along - 20f + 0.1f * k).Where(a => isle.SeenThrough(a, y)).ToList();
                if (open.Count > 0) best = open[open.Count / 2];
                return Afar(best + (to > 0f ? 180f : 0f), 1500f, 34f, 1330f, 30f);
            case "landing":
                Vector2 inland = (isle.valleys[0].Along(isle.valleys[0].Length * 0.5f) - isle.landing).normalized, stood = isle.landing - inland * 62f;
                return new Eye { at = On(stood, 2.2f), to = On(isle.landing + inland * 200f, 58f), fov = 66f, raft = isle.landing - inland * 24f + new Vector2(inland.y, -inland.x) * 9f, raftTurn = IslandShape.Bearing(inland) };
            case "half":
                return new Eye { at = On(In(isle.side * 1f, isle.beachAt - to * 66f), 2.4f), to = On(In(-isle.side * 1f, isle.beachAt + to * 60f), 34f), fov = 74f, raft = In(isle.side * 7f, isle.beachAt - to * 8f), raftTurn = along + (to > 0f ? 0f : 180f) + isle.side * 40f };
            case "gap":
                return new Eye { at = On(In(0f, isle.stoneAt - to * 80f), 2.4f), to = On(In(0f, isle.stoneAt + to * 30f), 85f), fov = 84f, raft = In(0f, isle.stoneAt - to * 22f), raftTurn = along + (to > 0f ? 0f : 180f) };
            case "spot":
                var foot = new Vector2(isle.stone.x, isle.stone.z) + isle.across * (isle.side * 2.5f) - isle.along * (to * 5.6f);
                return new Eye { at = On(foot, isle.StandsOn(foot, High(foot.x, foot.y)) + 1.65f), to = On(In(0f, isle.stoneAt - to * 200f), 12f), fov = 84f, raft = In(0f, isle.beachAt + to * 45f), raftTurn = along };
            case "back":
                float end = -to * (isle.longHalf + 230f);
                return new Eye { at = On(isle.At(isle.Mid(end) + 30f, end), 2.6f), to = On(In(0f, -to * isle.longHalf * 0.8f), 92f), fov = 70f, raft = In(4f, -to * (isle.longHalf + 70f)), raftTurn = along + (to > 0f ? 180f : 0f) };
        }
        throw new ArgumentException(which);
    }

    public static int Write(string folder, int seed, float cut, string which, float x, float z)
    {
        var made = new CutDrawn(seed, cut, new Vector2(x, z));
        var isle = made.isle;
        var eye = made.Sees(which);
        made.Ground();
        made.Rock(eye.at);
        made.Trees(eye.at);
        made.Birds(eye.at);
        made.Raft(eye.raft, eye.raftTurn);
        made.Cairn();
        if (which == "spot") made.Person(On(new Vector2(isle.stone.x, isle.stone.z) - isle.across * (isle.side * 3.4f) - isle.along * (isle.stoneAt > isle.beachAt ? 5.8f : -5.8f), isle.stoneHigh), 30f, Red);
        var walls = new CutWallsPacked(isle);
        made.Kept(folder, eye, $", \"sea\": {{ \"_SeaWallsAt\": {V(walls.At(new Vector2(x, z)))}, \"_SeaWallsBy\": {V(walls.by)}, \"_SeaWallsHigh\": {V(walls.high)}, \"_SeaWallsRock\": {V(walls.rock)}, \"_SeaWallsLine\": [{string.Join(", ", walls.line.SelectMany(o => new[] { N(o.x), N(o.y), N(o.z), N(o.w) }))}] }}");
        return 0;
    }

    protected override void Pictures(string folder)
    {
        var soft = new float[Cells * Cells * 4];
        var cover = new float[Cells * Cells * 4];
        float cell = side / Cells;
        Parallel.For(0, Cells, j =>
        {
            for (int i = 0; i < Cells; i++)
            {
                var p = new Vector2((i + 0.5f) * cell - isle.half, (j + 0.5f) * cell - isle.half);
                float h = High(p.x, p.y), wood = Wood(p, h), slope = Slope(p), dry = 0.5f + 0.5f * isle.Lumps(p.x / 60f, 0f, p.y / 60f, 33);
                var c = Color.Lerp(Color.Lerp(new Color(0.12f, 0.13f, 0.04f), new Color(0.23f, 0.2f, 0.085f), dry), new Color(0.07f, 0.095f, 0.03f), wood);
                if (h < 2.6f) c = new Color(0.36f, 0.23f, 0.14f);
                var (off, s) = isle.ravine.Near(p);
                bool trodden = off < 1.3f && h > 2.6f && h < isle.RavineFloor(s) + 2f;
                if (trodden) c = new Color(0.27f, 0.17f, 0.1f);
                int k = (j * Cells + i) * 4;
                (soft[k], soft[k + 1], soft[k + 2], soft[k + 3]) = (c.r, c.g, c.b, Mathf.Lerp(0.95f, 0.6f, wood));
                (cover[k], cover[k + 1], cover[k + 2], cover[k + 3]) = (Mathf.Clamp01((slope - 0.85f) / 0.6f) * (1f - 0.6f * wood), h < 2.6f ? 1f : 0f, 1f - wood, 0f);
            }
        });
        PeakDrawn.Halved(Path.Combine(folder, "soft.f32"), soft);
        PeakDrawn.Halved(Path.Combine(folder, "cover.f32"), cover);
    }
}
