// The ring of rock with one gap (brief 440) for the sea bench, the game's own ground and rock (IsleDrawn): a stand-in wood of trees 4 to 11 m high, birds of 1.3 m across their wings that go in and out over the gap, falls from the rim as the wind leaves them, white water at the outer walls' foot where RingSwell says the swell comes whole, the scratched boats on their wall and the raft. `ring <seed> <storms from>` prints its numbers, `ring-land <folder> <seed> <storms from> <eye> <x> <z> [wind]` writes what is drawn for one eye (Sees), `ring-plan <file.pgm> <seed> <storms from>` its ground from above.
using System;
using System.Linq;
using UnityEngine;

public sealed class RingDrawn : IsleDrawn
{
    readonly RingIsle isle;

    RingDrawn(RingIsle isle, Vector2 centre) : base(RingLand.Shape(isle), isle.half, isle.reach, RingLand.Step(isle), isle.peak, centre)
    {
        this.isle = isle;
        skin = new RingCliffs(isle, heights, n, step, isle.half);
    }

    public static int Numbers(int seed, float from)
    {
        var isle = new RingIsle(seed, from);
        var made = new RingDrawn(isle, Vector2.zero);
        float lowest = Enumerable.Range(0, 360).Min(b => isle.RimAt(b));
        Console.WriteLine($"{seed}: highest {isle.peak:0} m, lowest {lowest:0}, reach {isle.reach:0}, lagoon {2f * isle.lagoon:0} across, storms from {isle.stormFrom:0}, gap toward {isle.gapBearing:0}, {isle.gap.Length:0} m long, landing toward {isle.landingBearing:0}, way {isle.way.Length:0} m to {isle.colHigh:0} m, square {made.side:0} in steps of {made.step:0.0}");
        made.Levels();
        Console.WriteLine($"  from afar {RingFar.Of(isle).tris.Length / 3} triangles");
        return 0;
    }

    public static int Plan(string file, int seed, float from)
    {
        var isle = new RingIsle(seed, from);
        return Above(file, isle.half, isle.peak, isle.Ground);
    }

    protected override Color Leaves => new(1.5f, 1.75f, 1.1f);
    protected override float Tallest => 11f;

    protected override bool Kept(Vector2 p) => isle.way.Near(p).off < 2.4f || isle.shelter.In(p) is var (u, w) && Mathf.Abs(u) < RingShelter.Half + 3f && w > -20f && w < RingShelter.Thick + 2f;

    protected override float Wood(Vector2 p, float h)
    {
        float clumps = Mathf.Clamp01(0.5f + 1.3f * isle.Lumps(p.x / 95f, 7f, p.y / 95f, 50) + 0.6f * isle.Lumps(p.x / 28f, 7f, p.y / 28f, 51)), high = Mathf.Clamp01((230f - h) / 90f);
        return Mathf.Clamp01((h - 3.5f) / 5f) * (1f - Mathf.Clamp01((Slope(p) - 0.9f) / 0.5f)) * high * (0.12f + 0.85f * clumps * clumps);
    }

    protected override (Color colour, float smooth, Vector3 cover) Floor(Vector2 p, float h, float slope, float wood)
    {
        float dry = 0.5f + 0.5f * isle.Lumps(p.x / 60f, 0f, p.y / 60f, 33), fine = 0.5f + 0.5f * isle.Lumps(p.x / 9f, 0f, p.y / 9f, 34);
        var c = Color.Lerp(Color.Lerp(new Color(0.07f, 0.115f, 0.028f), new Color(0.135f, 0.165f, 0.05f), 0.6f * dry + 0.4f * fine), new Color(0.045f, 0.075f, 0.022f), wood);
        float sand = 1f - Mathf.Clamp01((h - 2.2f - 1.2f * fine) / 0.6f);
        if (isle.shelter.In(p) is var (u, w) && Mathf.Abs(u) < RingShelter.RoomHalf + 1f && w > -5f && w < RingShelter.RoomDeep + 2f) sand = 1f;
        c = Color.Lerp(c, new Color(0.034f, 0.032f, 0.031f), sand);
        var (off, s) = isle.way.Near(p);
        if (off < 1.1f && h > 2.6f && h < isle.WayFloor(s) + 2f) c = new Color(0.085f, 0.07f, 0.05f);
        return (c, Mathf.Lerp(0.95f, 0.6f, wood), new Vector3(Mathf.Clamp01((slope - 0.95f) / 0.6f) * (1f - 0.6f * wood), sand, 1f - wood));
    }

    void Bird(Vector3 at, float turn, float beat, Color colour)
    {
        float own = Packed(colour);
        Vector3 fore = new(Mathf.Sin(turn), 0f, Mathf.Cos(turn)), wing = new(fore.z, 0f, -fore.x);
        foreach (float s in new[] { -1f, 1f }) Quad(at + fore * 0.14f, at + wing * (0.65f * s) + Vector3.up * beat, at + wing * (0.6f * s) + Vector3.up * beat - fore * 0.12f, at - fore * 0.16f, Vector3.up, own, 2f);
        Quad(at + fore * 0.3f, at + Vector3.up * 0.08f, at - fore * 0.32f, at - Vector3.up * 0.08f, wing, own, 2f);
    }

    void Birds(Vector3 eye)
    {
        for (int k = 0; k < 260; k++)
        {
            float U(int c) => Shaping.Unit(k, isle.seed, 2000 + c);
            var on = isle.gap.Along(U(0) * isle.gap.Length) + new Vector2(U(1) - 0.5f, U(2) - 0.5f) * 34f;
            var at = new Vector3(on.x, 9f + 95f * U(3) * U(3), on.y);
            if (isle.Rock(at) < -1.5f && (at - eye).magnitude > 16f) Bird(at, U(4) * 6.283f, (U(5) - 0.3f) * 0.5f, new Color(0.75f, 0.74f, 0.7f));
        }
    }

    void Surf(float wind)
    {
        var swell = new RingSwell(isle);
        float high = Mathf.Lerp(0.9f, 6.5f, Mathf.Clamp01((wind - 1.5f) / 3f));
        for (int k = 0; k < 26000; k++)
        {
            float U(int c) => Shaping.Unit(k, isle.seed, 2300 + c);
            float b = 360f * U(0), r = isle.ShoreAt(b) + 45f;
            var way = IslandShape.Compass(b);
            while (r > isle.ShoreAt(b) - 60f && isle.Rock(On(way * r, 0.6f)) < -0.4f && High(way.x * r, way.y * r) < 0.1f) r -= 1f;
            r += 0.4f + 5f * U(1) * U(1);
            var at = way * r;
            if (isle.gap.Near(at).off < isle.GapWide(0f, 0f) + 5f || swell.Share(at, -way) < 0.9f) continue;
            float set = 0.5f + 0.5f * Mathf.Sin(b * 1.9f + 3f * isle.Lumps(way.x * 9f, 0f, way.y * 9f, 60)), tall = high * (0.25f + 0.75f * set) * U(2) * U(2) * U(2) + 0.15f, wide = 0.3f + 1.1f * U(3);
            Vector3 aside = new(way.y * wide, 0f, -way.x * wide), foot = On(at, -0.2f), back = On(way * (-0.35f * tall), 0f), lean = aside * (0.5f * (U(5) - 0.5f));
            float white = Packed(Color.white * (0.45f + 0.25f * U(4)));
            Quad(foot - aside, foot + aside, foot + aside * 0.45f + lean + back + Vector3.up * tall, foot - aside * 0.35f + lean + back + Vector3.up * (tall * 0.8f), new Vector3(way.x, 0.6f, way.y).normalized, white, 2f);
        }
    }

    void Falling(float wind)
    {
        var white = Packed(new Color(0.62f, 0.66f, 0.68f));
        foreach (var f in new RingFalls(isle).all)
        {
            var toward = IslandShape.Compass(isle.stormFrom + 180f);
            for (int k = 0; k < 46; k++)
            {
                float U(int c) => Shaping.Unit(k, isle.seed + f.salt, 2100 + c);
                var before = f.At(0f, wind, toward, U(0), U(1));
                float ends = f.Reaches(wind) * Mathf.Lerp(0.6f, 1f, U(2));
                for (int j = 1; j <= 14; j++)
                {
                    float t = ends * j / 14f, thin = 0.16f + 0.35f * t;
                    var at = f.At(t, wind, toward, U(0), U(1));
                    var wide = f.across * (thin * (0.5f + U(3)));
                    if (Shaping.Unit(k, j, 2160) > 0.35f * t / Mathf.Max(ends, 0.01f) + 0.05f) Quad(before - wide, before + wide, at + wide, at - wide, f.out_, white, 2f);
                    before = at;
                }
            }
        }
    }

    void Scratches()
    {
        var wall = new WaitedWall(isle.seed);
        var own = wall.Scratch(new WaitedMark(WaitedMark.Hull.Raft, 9f, 1, true, 2, 2, 440, 0f, 0f, 0f), 0.0);
        var s = isle.shelter;
        Vector3 across = new(s.across.x, 0f, s.across.y), out_ = -new Vector3(s.in_.x, 0f, s.in_.y);
        foreach (var mark in wall.old.Append(own.Value))
        {
            var colour = Packed(Color.Lerp(new Color(0.05f, 0.044f, 0.04f), new Color(0.42f, 0.36f, 0.3f), mark.Seen));
            foreach (var line in mark.Strokes())
                for (int k = 1; k < line.Length; k++)
                {
                    Vector2 a = line[k - 1], b = line[k], way = (b - a).normalized * 0.006f, wide = new Vector2(-way.y, way.x) * 1.1f;
                    Vector3 P(Vector2 q)
                    {
                        var on = s.OnTheWall(mark.u + q.x, mark.up + q.y) - out_ * 0.6f;
                        for (int t = 0; t < 60 && isle.Rock(on) > -0.012f; t++) on += out_ * 0.02f;
                        return on + out_ * 0.02f;
                    }
                    Vector3 pa = P(a), pb = P(b), up = Vector3.up * wide.y, aside = across * wide.x, run = across * way.x + Vector3.up * way.y;
                    Quad(pa - run - aside - up, pb + run - aside - up, pb + run + aside + up, pa - run + aside + up, out_, colour, 2f);
                }
        }
    }

    Vector2 From(float bearing, float away) => IslandShape.Compass(bearing) * (isle.ShoreAt(bearing) + away);

    Eye Sees(string which)
    {
        float s = isle.side, g = isle.gapBearing;
        Eye Afar(float bearing, float away, float fov, float raftAway, float aside)
        {
            Vector2 at = From(bearing, away), way = IslandShape.Compass(bearing), r = From(bearing, raftAway) + new Vector2(way.y, -way.x) * aside;
            return new Eye { at = On(at, 2.6f), to = new Vector3(0f, 2.6f + at.magnitude * Mathf.Tan(fov * 0.2f * Mathf.Deg2Rad), 0f), fov = fov, raft = r, raftTurn = bearing + 115f };
        }
        Vector2 Gap(float along, float aside = 0f)
        {
            var way = (isle.gap.Along(along + 3f) - isle.gap.Along(along - 3f)).normalized;
            return isle.gap.Along(along) + new Vector2(way.y, -way.x) * aside;
        }
        float Way(float along) => IslandShape.Bearing(isle.gap.Along(along + 3f) - isle.gap.Along(along - 3f));
        float bend = isle.gap.Length * 0.5f;
        switch (which)
        {
            case "8": return Afar(isle.stormFrom - s * 84f, 8000f, 15f, 7700f, 22f);
            case "3": return Afar(isle.stormFrom - s * 50f, 3000f, 30f, 2850f, -30f);
            case "1":
                Vector2 first = (isle.mouth - isle.gap.Along(110f)).normalized, off = isle.mouth + first * 920f;
                return new Eye { at = On(off, 2.6f), to = On(isle.gap.Along(110f), 175f), fov = 62f, raft = isle.mouth + first * 790f + new Vector2(first.y, -first.x) * 26f, raftTurn = IslandShape.Bearing(-first) + 25f };
            case "mouth":
                var before = isle.mouth + (isle.mouth - isle.gap.Along(60f)).normalized * 170f;
                return new Eye { at = On(before, 2.4f), to = On(Gap(130f), 46f), fov = 58f, raft = Vector2.Lerp(before, isle.mouth, 0.55f) + new Vector2(10f, 0f), raftTurn = Way(60f) };
            case "half": return new Eye { at = On(Gap(bend - 75f, 1f), 2.4f), to = On(Gap(bend + 10f), 25f), fov = 76f, raft = Gap(bend - 32f, 1.5f), raftTurn = Way(bend - 32f) };
            case "in":
                float last = isle.gap.Length - 60f;
                return new Eye { at = On(Gap(last), 2.6f), to = On(Vector2.zero, 60f), fov = 80f, raft = Gap(isle.gap.Length - 12f, 9f), raftTurn = Way(last) };
            case "landing":
                var w = IslandShape.Compass(isle.landingBearing);
                return new Eye { at = On(isle.landing - w * 74f, 2.4f), to = On(isle.landing + w * 120f, 34f), fov = 70f, raft = isle.landing - w * 20f + new Vector2(w.y, -w.x) * 13f, raftTurn = isle.landingBearing + 12f };
            case "wall":
                var h = isle.shelter;
                return new Eye { at = On(h.front + h.in_ * 2.6f - h.across * 7.5f, h.floor + 1.6f), to = h.OnTheWall(0.5f, 1.1f), fov = 62f, raft = isle.landing - h.in_ * 14f, raftTurn = isle.landingBearing };
            case "marks":
                var m = isle.shelter;
                return new Eye { at = m.OnTheWall(0f, 1.45f) - new Vector3(m.in_.x, 0f, m.in_.y) * 3.1f, to = m.OnTheWall(0f, 1.3f), fov = 56f, raft = isle.landing - m.in_ * 14f, raftTurn = isle.landingBearing };
            case "spot":
                var foot = isle.way.Along(isle.way.Length - 24f);
                return new Eye { at = On(foot, isle.StandsOn(foot, High(foot.x, foot.y)) + 1.65f), to = On(IslandShape.Compass(isle.stormFrom + s * 40f) * 300f, 30f), fov = 84f, raft = isle.berth, raftTurn = isle.stormFrom };
            case "back":
                var stood = isle.gap.Last + (isle.gap.Last - isle.gap.Along(isle.gap.Length - 60f)).normalized * 230f;
                return new Eye { at = On(stood, 2.6f), to = On(Gap(isle.gap.Length - 90f), 62f), fov = 74f, raft = Vector2.Lerp(stood, isle.gap.Last, 0.62f), raftTurn = Way(isle.gap.Length - 60f) + 160f };
            case "claws": return new Eye { at = On(isle.berth * 0.93f, 2.6f), to = On(IslandShape.Compass(isle.stormFrom) * 500f, 95f), fov = 78f, raft = isle.berth * 0.78f, raftTurn = isle.stormFrom };
        }
        throw new ArgumentException(which);
    }

    public static int Write(string folder, int seed, float from, string which, float x, float z, float wind)
    {
        var isle = new RingIsle(seed, from);
        var made = new RingDrawn(isle, new Vector2(x, z));
        var eye = made.Sees(which);
        made.Ground();
        made.Rock(eye.at);
        made.Trees(eye.at);
        made.Birds(eye.at);
        made.Falling(wind);
        made.Surf(wind);
        made.Raft(eye.raft, eye.raftTurn);
        if (which is "wall" or "marks" or "landing") made.Scratches();
        if (which == "wall") made.Person(isle.shelter.OnTheWall(3.2f, 0f) - new Vector3(isle.shelter.in_.x, 0f, isle.shelter.in_.y) * 0.8f, isle.shelter.bearing, Red);
        if (which == "wall") made.Person(isle.shelter.OnTheWall(6f, 0f) - new Vector3(isle.shelter.in_.x, 0f, isle.shelter.in_.y) * 2.2f, isle.shelter.bearing - 60f, Blue);
        if (which == "spot")
        {
            var on = isle.way.Along(isle.way.Length - 31f);
            made.Person(On(on, isle.StandsOn(on, made.High(on.x, on.y))), isle.stormFrom, Red);
        }
        var walls = new RingWallsPacked(isle, 0f);
        return made.Written(folder, eye, isle.peak, isle.tint, RingIslesHanded.LookOf(isle), $"\"_SeaWallsAt\": {V(walls.At(new Vector2(x, z)))}, \"_SeaWallsBy\": {V(walls.by)}, \"_SeaWallsHigh\": {V(walls.high)}, \"_SeaWallsRock\": {V(walls.rock)}, \"_SeaWallsLine\": [{string.Join(", ", walls.line.SelectMany(o => new[] { N(o.x), N(o.y), N(o.z), N(o.w) }))}]");
    }
}
