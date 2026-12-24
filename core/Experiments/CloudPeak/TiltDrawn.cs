// A tilted island (brief 441) for the sea bench, the game's own ground and rock (IsleDrawn); stand-ins for the bushes low down, the sheep, the stones and the grass by one's hands, laid by the game's own wind on the edge (LipWind) as the birds are (LipBirds). `tilt <seed>` prints its numbers, `tilt-land <folder> <seed> <eye> <x> <z>` writes what is drawn for one eye (Sees), `tilt-plan <file.pgm> <seed>` its ground from above.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public sealed class TiltDrawn : IsleDrawn
{
    static readonly Vector2 Blows = new Vector2(1f, 0.12f).normalized * 9f;
    static readonly Color Thorn = new(2.9f, 3f, 2f), Fleece = new(0.62f, 0.6f, 0.54f), Grey = new(0.24f, 0.23f, 0.2f);

    public readonly TiltIsle isle;
    readonly LipWind wind;

    public TiltDrawn(int seed, Vector2 centre) : this(new TiltIsle(seed), centre) { }

    TiltDrawn(TiltIsle isle, Vector2 centre) : base(isle, TiltLand.Shape(isle), TiltLand.Step(isle), isle.reach, isle.tint, centre) => (this.isle, wind) = (isle, new LipWind(isle));

    public static int Numbers(int seed)
    {
        var made = new TiltDrawn(seed, Vector2.zero);
        var isle = made.isle;
        Console.WriteLine($"seed {seed}: the edge {isle.lipHigh:0} m at the spot, {isle.peak:0} m at its highest, the way {isle.way.Length:0} m, {2f * isle.wide:0} m wide, square {2f * isle.half:0} m, {isle.headlands.Length} headlands, {isle.undercuts.Length} eaten in, {isle.blocks.Length} blocks, stack {isle.stacks[0].top:0} m");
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
            Console.WriteLine($"  {CliffKey.CellOf(level)} m: {keys.Count} pieces, {pieces.Sum(p => (long)p.Triangles)} triangles, {pieces.Sum(p => (long)p.Bytes) / 1048576.0:0.0} MB, most corners {pieces.Max(p => p.rock.corners.Length)}");
        }
        for (float b = -1f; b < 14f; b += 1f)
        {
            var p = isle.lip - isle.lipOut * b;
            float y = isle.StandsOn(p, made.High(p.x, p.y));
            Console.WriteLine($"  {b:0} m behind: stands {y:0.00}, top {isle.TopAt(p):0.00}, ground {made.High(p.x, p.y):0.0}, off {isle.Off(p):0.0}, crack {isle.CrackAt(p):0.0}, soil {((ILayeredIsle)isle).Soil(new Vector3(p.x, y, p.y)):0.0}, faces {SolidPiece.Out(isle.Rock, new Vector3(p.x, y, p.y), 0.15f).y:0.00}");
        }
        Console.WriteLine($"  lip {isle.lip} out {isle.lipOut} stack {isle.stacks[0].at}");
        Console.WriteLine($"  from afar {CutFar.Of(isle).tris.Length / 3} triangles");
        foreach (var o in isle.undercuts) Console.WriteLine($"  eaten in at {o.at:0}, {2f * o.half:0} m long");
        return 0;
    }

    public static int Plan(string file, int seed)
    {
        var isle = new TiltIsle(seed);
        Lit(file, isle.half, isle.peak, isle.Ground);
        return 0;
    }

    protected override float BareRound => 0.04f;

    float Bushy(Vector2 p, float h)
    {
        float low = 1f - Mathf.Clamp01((h - 14f) / (0.3f * isle.high)), fold = Mathf.Clamp01(1.3f - isle.stream.Near(p).off / 40f) * Mathf.Clamp01(1.6f - h / (0.45f * isle.high));
        float clumps = Mathf.Clamp01(1.6f * isle.Lumps(p.x / 70f, 7f, p.y / 70f, 50) + 0.7f * isle.Lumps(p.x / 22f, 7f, p.y / 22f, 51) - 0.1f);
        return Mathf.Clamp01((h - 3.4f) / 3f) * Mathf.Clamp01(0.75f * low * clumps + 0.45f * fold * clumps);
    }

    bool Meadow(Vector2 p, out float h)
    {
        h = High(p.x, p.y);
        return Mathf.Abs(p.x) < isle.half - 20f && Mathf.Abs(p.y) < isle.half - 20f && h > 2.8f && isle.Off(p) > 16f && !rock.Changed(p.x, p.y);
    }

    void Grown(Vector3 eye)
    {
        const float apart = 5f;
        int m = Mathf.CeilToInt(isle.half / apart);
        for (int j = -m; j <= m; j++)
            for (int i = -m; i <= m; i++)
            {
                float U(int c) => Shaping.Unit(i + 900, j + 900, 1100 + c);
                var p = new Vector2(i + 0.9f * U(0), j + 0.9f * U(1)) * apart;
                if (!Meadow(p, out float h) || isle.way.Near(p).off < 2.4f) continue;
                float off = (new Vector3(p.x, h, p.y) - eye).magnitude;
                if (off < 4f) continue;
                if (U(2) < Bushy(p, h)) Put(Shapes.Of(Plant.Dome, 0, off < 45f ? 0 : off < 170f ? 1 : 2), new Vector3(p.x, h - 0.25f, p.y), Mathf.Lerp(1f, 3.2f, U(3) * U(3)), U(4) * 6.283f, Thorn * (0.7f + 0.5f * U(5)));
                else if (U(6) < 0.017f + 0.07f * Mathf.Clamp01(Slope(p) - 0.3f)) Stone(new Vector3(p.x, h, p.y), Mathf.Lerp(0.25f, 1.5f, U(7) * U(7)), U(8) * 360f, 0.8f + 0.4f * U(9));
                else if (U(10) < 0.004f * Mathf.Clamp01(h / 30f)) Sheep(new Vector3(p.x, h, p.y), U(11) * 360f);
            }
    }

    void Stone(Vector3 at, float big, float turn, float light)
    {
        Box(at, turn, new Vector3(0f, 0.12f * big, 0f), new Vector3(1.3f, 0.7f, 0.9f) * big, Grey * light);
        Box(at, turn + 34f, new Vector3(0.1f * big, 0.2f * big, 0f), new Vector3(0.9f, 0.75f, 0.8f) * big, Grey * (light * 1.1f));
    }

    void Sheep(Vector3 at, float turn)
    {
        Box(at, turn, new Vector3(0f, 0.55f, 0f), new Vector3(0.42f, 0.46f, 0.95f), Fleece);
        Box(at, turn, new Vector3(0f, 0.6f, 0.6f), new Vector3(0.2f, 0.24f, 0.3f), Fleece * 0.25f);
        foreach (float z in new[] { -0.32f, 0.32f }) Box(at, turn, new Vector3(0f, 0.17f, z), new Vector3(0.3f, 0.36f, 0.09f), Fleece * 0.3f);
    }

    void Blades(Vector3 eye)
    {
        int laid = 0;
        for (int k = 0; k < 26000; k++)
        {
            float U(int c) => Shaping.Unit(k, 77, 1200 + c);
            float away = 13f * U(0) * U(0) + 0.25f, turn = U(1) * 6.283f;
            var p = new Vector2(eye.x + away * Mathf.Cos(turn), eye.z + away * Mathf.Sin(turn));
            float y = isle.StandsOn(p, High(p.x, p.y));
            if (y < 3f || y > eye.y + 6f || Mathf.Abs(y - isle.TopAt(p)) > 0.6f || isle.CrackAt(p) > 0.2f || isle.way.Near(p).off < 0.35f + 0.3f * U(5)) continue;
            Vector2 lies = wind.GrassLies(p, Blows), own = new Vector2(U(2) - 0.5f, U(3) - 0.5f);
            float flat = wind.GrassFlat(p, Blows), tall = Mathf.Lerp(0.05f, 0.14f, U(4)), wide = 0.004f + 0.0012f * away;
            var goes = (lies.normalized * (1.6f * flat) + own).normalized;
            Vector3 foot = new(p.x, y - 0.01f, p.y), tip = foot + new Vector3(goes.x, 0f, goes.y) * (tall * Mathf.Lerp(0.35f, 0.95f, flat)) + Vector3.up * (tall * Mathf.Lerp(0.95f, 0.4f, flat)), across = new Vector3(-goes.y, 0f, goes.x) * wide;
            var c = Packed(Color.Lerp(new Color(0.075f, 0.11f, 0.025f), new Color(0.24f, 0.25f, 0.09f), U(6) * U(6)));
            laid++;
            Quad(foot - across, foot + across, tip + across * 0.3f, tip - across * 0.3f, Vector3.up, c, 2f);
        }
        Console.WriteLine($"{laid} blades by the eye");
    }

    void Birds(Vector3 eye)
    {
        float white = Packed(new Color(0.78f, 0.77f, 0.73f)), grey = Packed(new Color(0.4f, 0.41f, 0.43f));
        var hang = new LipBirds(isle, wind);
        for (int k = 0; k < hang.Many; k++)
            if (hang.Hangs(k, Blows, 100.0, out var at, out float heading) && (at - eye).magnitude > 1.2f)
            {
                if ((at - eye).magnitude < 30f) Gull(at, heading * Mathf.Deg2Rad);
                else Bird(at, heading * Mathf.Deg2Rad, 0.09f, k % 3 == 0 ? grey : white);
            }
        for (int k = 0; k < 520; k++)
        {
            float U(int c) => Shaping.Unit(k, isle.seed, 2100 + c);
            float z = (U(0) * 2f - 1f) * 0.8f * isle.wide, y = 10f + 0.75f * isle.high * U(1);
            var at = new Vector3(isle.West(z) - 12f - 60f * U(2) * U(2), y, z);
            if (isle.Rock(at) < -2f && (at - eye).magnitude > 25f) Bird(at, U(3) * 6.283f, (U(4) - 0.3f) * 0.5f, white);
        }
    }

    void Gull(Vector3 at, float turn)
    {
        Vector3 fore = new(Mathf.Sin(turn), 0f, Mathf.Cos(turn)), side = new(fore.z, 0f, -fore.x);
        float white = Packed(new Color(0.8f, 0.79f, 0.76f)), back = Packed(new Color(0.33f, 0.36f, 0.4f)), tip = Packed(new Color(0.03f, 0.03f, 0.03f)), beak = Packed(new Color(0.65f, 0.4f, 0.03f));
        Vector3 P(float x, float y, float z) => at + side * x + Vector3.up * y + fore * z;
        (float z, float r, float y)[] body = { (-0.34f, 0.012f, 0.01f), (-0.2f, 0.045f, 0f), (-0.04f, 0.075f, -0.005f), (0.1f, 0.068f, 0f), (0.18f, 0.045f, 0.02f), (0.23f, 0.042f, 0.03f), (0.275f, 0.014f, 0.025f) };
        for (int k = 0; k + 1 < body.Length; k++)
            for (int c = 0; c < 8; c++)
            {
                Vector3 On(int ring, float a) => P(body[ring].r * Mathf.Cos(a), body[ring].y + body[ring].r * Mathf.Sin(a), body[ring].z);
                float a = c * 0.7854f, b = a + 0.7854f;
                uint first = (uint)(vertices.Count / 8);
                foreach (var (ring, turned) in new[] { (k, a), (k, b), (k + 1, b), (k + 1, a) }) Vertex(On(ring, turned), side * Mathf.Cos(turned) + Vector3.up * Mathf.Sin(turned), white, 2f);
                foreach (uint t in new uint[] { 0, 1, 2, 0, 2, 3 }) triangles.Add(first + t);
            }
        Quad(P(-0.012f, 0.022f, 0.27f), P(0.012f, 0.022f, 0.27f), P(0f, 0.014f, 0.325f), P(0f, 0.01f, 0.325f), Vector3.up, beak, 2f);
        Quad(P(-0.03f, 0.012f, -0.24f), P(0.03f, 0.012f, -0.24f), P(0.075f, 0.01f, -0.42f), P(-0.075f, 0.01f, -0.42f), Vector3.up, white, 2f);
        foreach (float s in new[] { -1f, 1f })
        {
            (float x, float y, float lead, float trail)[] wing = { (0.04f, 0.03f, 0.13f, -0.09f), (0.2f, 0.085f, 0.17f, -0.07f), (0.36f, 0.085f, 0.13f, -0.06f), (0.52f, 0.055f, 0.03f, -0.09f), (0.66f, 0.02f, -0.12f, -0.15f) };
            for (int k = 0; k + 1 < wing.Length; k++)
                Quad(P(s * wing[k].x, wing[k].y, wing[k].lead), P(s * wing[k + 1].x, wing[k + 1].y, wing[k + 1].lead), P(s * wing[k + 1].x, wing[k + 1].y - 0.008f, wing[k + 1].trail), P(s * wing[k].x, wing[k].y - 0.008f, wing[k].trail), (Vector3.up + side * (s * (k == 0 ? -0.3f : 0.15f))).normalized, k == 3 ? tip : back, 2f);
        }
    }

    void Waves(Vector3 foot, float turn)
    {
        Person(foot, turn, Blue);
        Box(foot, turn, new Vector3(0.3f, 1.75f, 0f), new Vector3(0.12f, 0.75f, 0.12f), Blue);
    }

    Vector2 Out(float z, float away) => new(isle.West(z) - away, z);

    Eye Afar(float bearing, float away, float fov, float raftAway, float aside, float up = 0.2f)
    {
        Vector2 way = IslandShape.Compass(bearing), r = way * (away - raftAway) + new Vector2(way.y, -way.x) * aside;
        return new Eye { at = On(way * away, 2.6f), to = new Vector3(0f, 2.6f + away * Mathf.Tan(fov * up * Mathf.Deg2Rad), 0f), fov = fov, raft = r, raftTurn = bearing + 115f };
    }

    Eye Sees(string which)
    {
        var up = isle.way.Along(0.45f * isle.way.Length);
        switch (which)
        {
            case "8": return Afar(196f, 8000f, 12f, 260f, 16f);
            case "home": return Afar(90f, 3000f, 26f, 150f, -24f);
            case "3": return Afar(232f, 3000f, 27f, 150f, -26f);
            case "1":
                float z = isle.stacks[0].at.y, hand1 = Mathf.Sign(z - isle.lip.y);
                Vector2 runs = new Vector2(isle.skew, 1f).normalized * hand1, off = isle.stacks[0].at - runs * 930f + new Vector2(-300f, 0f), mid = isle.stacks[0].at + new Vector2(110f, 0f);
                return new Eye { at = On(off, 2.6f), to = On(mid, 84f), fov = 54f, raft = Vector2.Lerp(off, isle.stacks[0].at, 0.13f) + new Vector2(-14f, 0f), raftTurn = 20f };
            case "landing":
                Vector2 sea = isle.landing + new Vector2(95f, 26f);
                return new Eye { at = On(sea, 2.3f), to = On(isle.landing - new Vector2(400f, 0f), 56f), fov = 62f, raft = isle.landing + new Vector2(38f, -10f), raftTurn = -80f };
            case "half":
                var on = isle.way.Along(0.62f * isle.way.Length) - up;
                return new Eye { at = On(up, High(up.x, up.y) + 1.65f), to = On(up + on, isle.StandsOn(up + on, High(up.x + on.x, up.y + on.y)) + 9f), fov = 66f, raft = isle.landing + new Vector2(38f, -10f), raftTurn = -80f };
            case "last":
                Vector2 near = isle.lip - isle.lipOut * 24f;
                return new Eye { at = On(near, isle.StandsOn(near, High(near.x, near.y)) + 1.65f), to = On(isle.lip, isle.lipHigh + 1.2f), fov = 66f, raft = isle.lip + isle.lipOut * 52f, raftTurn = 30f };
            case "spot":
                Vector2 side = new(-isle.lipOut.y, isle.lipOut.x);
                float toward = Mathf.Sign(Vector2.Dot(side, isle.stacks[0].at - isle.lip));
                Vector2 face = isle.lip + isle.lipOut * 0.3f, looks = (isle.lipOut + side * (0.55f * toward)).normalized;
                return new Eye { at = On(face, isle.lipHigh + 0.42f), to = On(face + looks * 100f, isle.lipHigh - 85f), fov = 90f, raft = isle.lip + isle.lipOut * 62f + side * (toward * 22f), raftTurn = 30f };
            case "along":
                float hand = isle.undercuts.Length > 0 ? Mathf.Sign(isle.lip.y - isle.undercuts[0].at) : 1f, at = isle.undercuts.Length > 0 ? isle.undercuts[0].at : isle.lip.y;
                var stood = isle.LipAt(at + hand * 34f) + new Vector2(5f, 0f);
                var far = isle.LipAt(at - hand * 40f);
                return new Eye { at = On(stood, isle.StandsOn(stood, High(stood.x, stood.y)) + 1.65f), to = On(far + new Vector2(-8f, 0f), isle.TopAt(far) - 16f), fov = 72f, raft = Out(at - hand * 90f, 60f), raftTurn = 30f };
            case "crack":
                var o = isle.undercuts[^1];
                Vector2 edge = isle.LipAt(o.at), from1 = isle.LipAt(o.at + 7f) + new Vector2(4.6f, 0f);
                return new Eye { at = On(from1, isle.StandsOn(from1, High(from1.x, from1.y)) + 1.65f), to = On(edge + new Vector2(1.6f, -3f), isle.TopAt(edge + new Vector2(6f, 0f)) - 1.4f), fov = 72f, raft = Out(o.at - 60f, 90f), raftTurn = 30f };
            case "back":
                Vector2 b = isle.lip - isle.lipOut * 3f;
                return new Eye { at = On(b, isle.StandsOn(b, High(b.x, b.y)) + 1.65f), to = On(isle.landing, 0f), fov = 58f, raft = isle.landing + new Vector2(70f, -10f), raftTurn = -80f };
        }
        throw new ArgumentException(which);
    }

    public static int Write(string folder, int seed, string which, float x, float z)
    {
        var made = new TiltDrawn(seed, new Vector2(x, z));
        var isle = made.isle;
        var eye = made.Sees(which);
        made.Ground();
        made.Rock(eye.at);
        Console.WriteLine($"{made.triangles.Count / 3} triangles of ground and rock");
        made.Grown(eye.at);
        made.Birds(eye.at);
        if (which is "half" or "last" or "spot" or "back" or "along" or "crack") made.Blades(eye.at);
        made.Raft(eye.raft, eye.raftTurn);
        if (which == "spot") made.Waves(On(eye.raft + new Vector2(0.6f, 1.6f), 0.65f), 90f);
        if (which is "half" or "last" or "back" or "along")
        {
            var on = which == "half" ? isle.way.Along(0.45f * isle.way.Length + 24f) : which == "last" ? isle.lip - isle.lipOut * 6f : which == "back" ? isle.way.Along(isle.way.Length - 26f) : isle.LipAt(isle.undercuts[0].at) + new Vector2(6f, 0f);
            made.Person(On(on, isle.StandsOn(on, made.High(on.x, on.y))), which == "back" ? 90f : 270f, Red);
        }
        made.Kept(folder, eye);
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
                float h = High(p.x, p.y), slope = Slope(p), dry = Mathf.Clamp01(0.5f + 0.8f * isle.Lumps(p.x / 85f, 0f, p.y / 85f, 33) + 0.5f * isle.Lumps(p.x / 19f, 0f, p.y / 19f, 34)), rough = Mathf.Clamp01(1.2f - h / (0.35f * isle.high)) * dry;
                var c = Color.Lerp(new Color(0.085f, 0.13f, 0.03f), new Color(0.17f, 0.19f, 0.065f), dry);
                c = Color.Lerp(c, new Color(0.17f, 0.15f, 0.06f), 0.6f * rough);
                float off = isle.stream.Near(p).off;
                c = Color.Lerp(c, new Color(0.06f, 0.105f, 0.022f), Mathf.Clamp01(1.1f - off / 16f));
                if (off < 1.5f && h > 1f) c = new Color(0.05f, 0.055f, 0.045f);
                if (h < 2.6f) c = new Color(0.25f, 0.235f, 0.2f);
                else if (isle.way.Near(p).off < 0.9f) c = new Color(0.19f, 0.15f, 0.085f);
                int k = (j * Cells + i) * 4;
                (soft[k], soft[k + 1], soft[k + 2], soft[k + 3]) = (c.r, c.g, c.b, 0.9f);
                (cover[k], cover[k + 1], cover[k + 2], cover[k + 3]) = (Mathf.Clamp01((slope - 0.5f) / 0.5f), h < 2.6f ? 1f : 0f, 1f, 0f);
            }
        });
        PeakDrawn.Halved(Path.Combine(folder, "soft.f32"), soft);
        PeakDrawn.Halved(Path.Combine(folder, "cover.f32"), cover);
    }
}
