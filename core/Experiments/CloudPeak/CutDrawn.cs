// An island cut in two (brief 421) for the sea bench, the game's own: its ground as its plan holds it, its walls as CutCliffs cuts them, coarse far off and fine by the eye; a stand-in wood of trees 8 to 15 m high, birds of 1.3 m across their wings and a raft of nine metres with two people for a measure. `cut <seed> <cut>` prints its numbers, `cut-land <folder> <seed> <cut> <eye> <x> <z>` writes what is drawn for one eye (Eyes), `cut-plan <file.pgm> <seed> <cut>` its ground from above.
using System;
using System.Linq;
using UnityEngine;

public sealed class CutDrawn : IsleDrawn
{
    public readonly CutIsle isle;
    public readonly CutCliffs rock;

    CutDrawn(CutIsle isle, Vector2 centre) : base(CutLand.Shape(isle), isle.half, isle.reach, CutLand.Step(isle), isle.peak, centre)
    {
        this.isle = isle;
        skin = rock = new CutCliffs(isle, heights, n, step, isle.half);
    }

    public CutDrawn(int seed, float cut, Vector2 centre) : this(new CutIsle(seed, cut), centre) { }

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
        made.Levels();
        Console.WriteLine($"  from afar {CutFar.Of(isle).tris.Length / 3} triangles");
        return 0;
    }

    public static int Plan(string file, int seed, float cut)
    {
        var isle = new CutIsle(seed, cut);
        return Above(file, isle.half, isle.peak, isle.Ground);
    }

    protected override bool Kept(Vector2 p) => isle.ravine.Near(p).off <= 2.6f;

    protected override (Color colour, float smooth, Vector3 cover) Floor(Vector2 p, float h, float slope, float wood)
    {
        float dry = 0.5f + 0.5f * isle.Lumps(p.x / 60f, 0f, p.y / 60f, 33);
        var c = Color.Lerp(Color.Lerp(new Color(0.12f, 0.13f, 0.04f), new Color(0.23f, 0.2f, 0.085f), dry), new Color(0.07f, 0.095f, 0.03f), wood);
        if (h < 2.6f) c = new Color(0.36f, 0.23f, 0.14f);
        var (off, s) = isle.ravine.Near(p);
        if (off < 1.3f && h > 2.6f && h < isle.RavineFloor(s) + 2f) c = new Color(0.27f, 0.17f, 0.1f);
        return (c, Mathf.Lerp(0.95f, 0.6f, wood), new Vector3(Mathf.Clamp01((slope - 0.85f) / 0.6f) * (1f - 0.6f * wood), h < 2.6f ? 1f : 0f, 1f - wood));
    }

    protected override float Wood(Vector2 p, float h)
    {
        float low = Mathf.Clamp01((isle.TopAt(p) - h - 8f) / 14f), clumps = Mathf.Clamp01(0.5f + 1.3f * isle.Lumps(p.x / 95f, 7f, p.y / 95f, 50) + 0.5f * isle.Lumps(p.x / 28f, 7f, p.y / 28f, 51));
        return Mathf.Clamp01((h - 3f) / 4f) * (1f - Mathf.Clamp01((Slope(p) - 0.95f) / 0.5f)) * Mathf.Lerp(0.55f * clumps, 0.55f + 0.45f * clumps, low);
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
            Vector3 fore = new(Mathf.Sin(turn), 0f, Mathf.Cos(turn)), wing = new(fore.z, 0f, -fore.x);
            foreach (float s in new[] { -1f, 1f }) Quad(at + fore * 0.14f, at + wing * (0.65f * s) + Vector3.up * beat, at + wing * (0.6f * s) + Vector3.up * beat - fore * 0.12f, at - fore * 0.16f, Vector3.up, white, 2f);
            Quad(at + fore * 0.3f, at + Vector3.up * 0.08f, at - fore * 0.32f, at - Vector3.up * 0.08f, wing, white, 2f);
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
        return made.Written(folder, eye, isle.peak, isle.tint, CutIslesHanded.LookOf(isle), $"\"_SeaWallsAt\": {V(walls.At(new Vector2(x, z)))}, \"_SeaWallsBy\": {V(walls.by)}, \"_SeaWallsHigh\": {V(walls.high)}, \"_SeaWallsRock\": {V(walls.rock)}, \"_SeaWallsLine\": [{string.Join(", ", walls.line.SelectMany(o => new[] { N(o.x), N(o.y), N(o.z), N(o.w) }))}]");
    }
}
