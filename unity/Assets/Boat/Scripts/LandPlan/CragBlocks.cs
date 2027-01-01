// A great outcrop as rock in beds (684): one set of tilted beds and one pair of leaning joints run through the whole mass, the same ones the shader paints its cracks along (RockClose.hlsl), and part it into a few squat blocks of unlike size. Each block stands back, turns and tips by a little of its own, as the masses of the cliffs do (656), so one hangs over the bed below and the next leaves a ledge. The mass steps down the slope; the block that is missing there lies below it, tipped, with rubble round it. What no eye can see, one block's face against another's, is left out. What each corner is told besides its place: how light its own block is, dark where two beds meet, and how much moss lies there, thick on a ledge and hanging a little over its edge.
using System.Collections.Generic;
using UnityEngine;

public sealed class CragTold
{
    public readonly List<float> tone = new(), moss = new();

    static bool Same(List<float> a, List<float> b)
    {
        if (a.Count != b.Count) return false;
        for (int k = 0; k < a.Count; k++)
            if (a[k] != b[k]) return false;
        return true;
    }

    public override bool Equals(object other) => other is CragTold told && Same(told.tone, tone) && Same(told.moss, moss);

    public override int GetHashCode() => tone.Count * 397 + moss.Count;
}

sealed class CragBlocks
{
    const int Tries = 16, Plainest = 6, Poor = 86, Poorest = 78;
    const float Lower = 0.8f, BedsDip = 0.16f, JointLeans = 0.22f, HangsMost = -0.07f, Sunk = 0.22f, Under = 0.12f, Inner = 0.5f, Overlaps = 0.22f, Shoots = 1.2f, Around = 0.95f, OnTheLevel = 0.74f, Slopes = 0.3f, Hidden = -0.08f, Touches = 0.3f, Alike = 0.14f;
    const float Crease = 0.42f, Beneath = 0.36f, LedgeIs = 0.72f, Rim = 0.62f;

    sealed class Block
    {
        public readonly List<(Vector3 way, float off)> planes = new();
        public HewnStone cut;
        public float low, top, tone, mossy, drapes;
        public bool lies;

        public bool Holds(Vector3 p, float by)
        {
            foreach (var (way, off) in planes)
                if (Vector3.Dot(way, p) > off + by) return false;
            return true;
        }
    }

    readonly System.Func<float, float, float> R;
    readonly System.Func<Vector2, float> ground;
    readonly Vector3 at, along, across, bed;
    readonly float x, z, high, reachAlong, reachAcross;
    readonly Quaternion back;
    readonly List<Block> blocks = new();
    readonly List<(Vector3 from, Vector3 to)> moved = new();
    int less;

    CragBlocks(System.Func<float, float, float> R, float own, Vector3 at, Vector3 size, Quaternion turn, System.Func<Vector2, float> ground)
    {
        (this.R, this.at, this.ground) = (R, at, ground);
        (x, z, high, back) = (size.x * 0.5f, size.z * 0.5f, size.y * Lower, Quaternion.Inverse(turn));
        float t = (0.1f + 0.8f * own) * 2f * Mathf.PI, other = t + Mathf.PI * 0.5f + R(-0.24f, 0.24f);
        var painted = new Vector3(Mathf.Cos(t), JointLeans, Mathf.Sin(t));
        var second = new Vector3(Mathf.Cos(other), R(-0.2f, 0.2f), Mathf.Sin(other));
        bed = new Vector3(BedsDip * Mathf.Cos(t), 1f, BedsDip * Mathf.Sin(t)).normalized;
        float d = size.x * 0.5f;
        var down = new Vector3(G(-d, 0f) - G(d, 0f), 0f, G(0f, -d) - G(0f, d));
        high *= Mathf.Lerp(OnTheLevel, 1f, down.magnitude / (2f * d * Slopes));
        if (down.magnitude < 0.02f * d) down = painted;
        bool first = Mathf.Abs(Vector3.Dot(painted, down)) > Mathf.Abs(Vector3.Dot(second, down));
        (along, across) = first ? (painted, second) : (second, painted);
        if (Vector3.Dot(along, down) < 0f) along = -along;
        if (R(0f, 1f) < 0.5f) across = -across;
        (reachAlong, reachAcross) = (Far(along), Far(across));
    }

    float G(float east, float north) => ground(new Vector2(at.x + east, at.z + north)) - at.y;

    float Far(Vector3 way)
    {
        var flat = back * new Vector3(way.x, 0f, way.z).normalized;
        return Mathf.Sqrt(x * x * flat.x * flat.x + z * z * flat.z * flat.z);
    }

    public static bool Is(IslandRocks.Kind kind, Vector3 size) => kind == IslandRocks.Kind.Outcrop && size.x >= RockCrag.GreatFrom;

    internal static CragTold Lay(IslandRocks.Rock of, List<IslandRocks.Rock> beside, CragFeet[] feet, int most, System.Func<Vector2, float> ground, List<Vector3> verts, List<int> tris)
    {
        int thrown = 0;
        float R(float from, float to) => from + (to - from) * Seeded.Unit(of.seed, 667, ++thrown);
        var crag = new CragBlocks(R, of.own, of.at, RockCrag.Drawn(of.kind, of.size), of.turn, ground);
        var pile = (RockShape)Mathf.Min(3, Mathf.FloorToInt(4f * R(0f, 1f)));
        var told = new CragTold();
        int first = verts.Count, plainer = most < Poorest ? 4 : most < Poor ? 3 : 0;
        var stood = new bool[2];
        bool Keeps(int which)
        {
            if (!stood[which])
            {
                feet[which].Round(new Vector2(of.at.x, of.at.z), of.size.x * Around, ground, 0.5f * which);
                foreach (var r in beside) feet[which].Laid(verts, r.first, r.count);
                feet[which].Stands();
                stood[which] = true;
            }
            else feet[which].Again();
            feet[which].Laid(verts, first, verts.Count - first);
            return feet[which].Keeps(float.MaxValue, out _) > 0;
        }
        for (int tried = 1; ; tried++)
        {
            crag.blocks.Clear();
            crag.Piled(pile, plainer);
            crag.Given(most, verts, tris, told);
            bool dear = verts.Count - first > 3 * most;
            if (dear ? plainer == Plainest && tried >= Tries : tried >= Tries || !Keeps(0) && !Keeps(1)) return told;
            if (dear) plainer = Mathf.Min(plainer + 1, Plainest);
            verts.RemoveRange(first, verts.Count - first);
            tris.RemoveRange(first, tris.Count - first);
            told.tone.Clear();
            told.moss.Clear();
        }
    }

    void Piled(RockShape pile, int plainer)
    {
        float parted = R(-0.3f, 0.3f), one = R(0.32f, 0.42f), two = R(0.66f, 0.8f), hangs = R(0.05f, 0.13f), open = 0.015f;
        bool few = plainer >= 3;
        less = plainer switch { 2 or 5 => 1, 6 => 3, _ => 0 };
        switch (pile)
        {
            case RockShape.Split:
                if (few) Beds(-0.95f, 0.8f, -0.92f, parted - 0.04f, 0f, one * 1.4f, 1);
                else
                {
                    Beds(-0.95f, 0.1f, -0.92f, parted - 0.04f, 0f, one, 0);
                    Beds(0.12f, 0.88f, -0.8f, parted - 0.02f, 0f, one * 1.1f, 1);
                }
                Beds(-0.88f, R(0.2f, 0.4f) + hangs, -0.96f, parted - 0.03f, few ? one * 1.4f : one, 1f, few ? 3 : 2);
                Beds(-0.9f, 0.7f, parted + 0.03f, 0.94f, 0f, one * (few ? 1.6f : 1.2f), 1);
                if (!few) Beds(-0.96f, R(0.1f, 0.36f), parted + 0.05f, 0.86f, one * 1.2f, two, 1);
                break;
            case RockShape.Slabs:
                if (few) Beds(-0.94f, 0.7f, -0.9f, 0.86f, 0f, one * 0.8f, 1);
                else
                {
                    Beds(-0.94f, 0.78f, -0.9f, parted + 0.1f, 0f, one * 0.8f, 1);
                    Beds(-0.9f, 0.5f, parted + 0.12f, 0.86f, 0f, one * 0.8f, 0);
                }
                Beds(-0.98f, 0.72f + hangs, -0.96f, parted - open, one * 0.8f, two * 0.86f, 1);
                Beds(-0.9f, R(0.3f, 0.56f), parted + open, 0.97f, one * 0.8f, two * 0.86f, 1);
                if (!few) Beds(-0.92f, R(0f, 0.3f), -1f, R(0.15f, 0.45f), two * 0.86f, 1f, 1);
                break;
            case RockShape.Crumbled:
                Beds(-0.92f, 0.78f, -0.94f, parted - open, 0f, one, 1);
                Beds(-0.95f, 0.62f, parted + open, 0.92f, 0f, one, 1);
                Beds(-0.96f, R(0.4f, 0.56f) + hangs, -1f, parted + 0.1f, one, few ? 0.96f : two, 1);
                if (few) break;
                Beds(-0.9f, R(-0.1f, 0.2f), parted + 0.12f, 0.9f, one, two, 1);
                Beds(-0.88f, R(0f, 0.3f), -0.96f, R(0.1f, 0.5f), two, 1f, 1);
                break;
            default:
                Beds(-0.94f, 0.84f, -0.94f, parted - open, 0f, one * 1.2f, 1);
                Beds(-0.9f, 0.66f, parted + open, 0.92f, 0f, one * 1.2f, 1);
                Beds(-0.92f, few ? R(0.1f, 0.4f) : R(-0.1f, 0.1f), -1f, R(0.4f, 0.66f), one * 1.2f, 1f, 2);
                if (!few) Beds(R(-0.24f, -0.16f), R(0.5f, 0.6f) + hangs, -0.98f, R(0.1f, 0.4f), one * 1.2f, 0.84f, 1);
                break;
        }
        if (plainer < 5) Slid(R(1.1f, 1.24f));
        int stones = plainer switch { 0 => 4, 1 or 3 => 2, _ => 0 };
        for (int k = 0; k < stones; k++) Rubble(k, stones);
    }

    void Beds(float from, float to, float left, float right, float low, float top, int broken)
    {
        var b = new Block { low = low * high, top = top * high, tone = R(1.6f, 2.5f), mossy = R(0.55f, 1f), drapes = R(0f, 1f) < 0.55f ? R(0.45f, 0.75f) : R(0f, 0.3f), cut = new HewnStone(x * 4f, z * 4f, -high * 3f, high * 3f) };
        bool crown = top > 0.99f;
        float turned = R(-0.2f, 0.2f), tips = R(-0.05f, 0.12f);
        Vector3 Own(Vector3 way, bool inner)
        {
            float by = (inner ? 0f : turned) + R(-0.04f, 0.04f), c = Mathf.Cos(by), s = Mathf.Sin(by);
            return new Vector3(way.x * c - way.z * s, inner ? 0f : Mathf.Clamp(way.y * 0.6f + tips + (crown ? R(0.12f, 0.42f) : R(0f, 0.2f)), HangsMost, crown ? 0.6f : 0.45f), way.x * s + way.z * c).normalized;
        }
        var middle = Vector3.up * (0.5f * (low + top) * high);
        void Side(Vector3 way, float off, float share)
        {
            bool inner = share < Inner;
            var foot = Flat(way) * (off + (inner ? Overlaps : 0f)) + middle;
            var to_ = Own(way, inner);
            Cut(b, to_, Vector3.Dot(to_, foot));
        }
        float back = R(0f, 0.05f);
        Side(along, (to - back) * reachAlong, 1f);
        Side(-along, (-from - R(0f, 0.06f)) * reachAlong, -from);
        Side(across, (right - (right > 0.6f ? R(0f, 0.08f) : 0f)) * reachAcross, right);
        Side(-across, (-left - (left < -0.6f ? R(0f, 0.08f) : 0f)) * reachAcross, -left);
        var lid = (bed + new Vector3(R(-0.1f, 0.1f), 0f, R(-0.1f, 0.1f)) * (crown ? 2.2f : 1f)).normalized;
        Cut(b, lid, lid.y * top * high);
        if (low > 0f) Cut(b, -bed, -bed.y * (low * high - Under));
        for (int k = 0; k < broken - less; k++)
        {
            float side = k == 0 ? (Mathf.Abs(right) > Mathf.Abs(left) ? 1f : -1f) : (Mathf.Abs(right) > Mathf.Abs(left) ? -1f : 1f), end = k == 0 ? 1f : R(0f, 1f) < 0.5f ? 1f : -1f;
            var way = Flat(along) * end * R(0.6f, 1.1f) + Flat(across) * side * R(0.6f, 1.1f) + Vector3.up * R(0.25f, 0.8f);
            way = way.normalized;
            Cut(b, way, Furthest(b, way) - R(0.2f, 0.42f) * Mathf.Min(x, z));
        }
        Edged(b, lid, Flat(along), crown ? 1.8f : 1f);
        if (crown) Edged(b, lid, Flat(across), 1.4f);
        Floored(b);
    }

    static Vector3 Flat(Vector3 way) => new Vector3(way.x, 0f, way.z).normalized;

    static void Cut(Block b, Vector3 way, float off)
    {
        way = way.normalized;
        b.planes.Add((way, off));
        b.cut.By(way, off);
    }

    static float Furthest(Block b, Vector3 way)
    {
        float far = float.MinValue;
        foreach (var f in b.cut.faces)
            foreach (var p in f.rim) far = Mathf.Max(far, Vector3.Dot(way, p));
        return far;
    }

    void Edged(Block b, Vector3 lid, Vector3 way, float much)
    {
        var over = (lid + way * R(0.5f, 1.2f)).normalized;
        Cut(b, over, Furthest(b, over) - R(0.12f, 0.4f) * much);
    }

    (Vector3 slope, float low) Floor()
    {
        float d = Mathf.Max(x, z) * 0.9f;
        var slope = new Vector3(G(-d, 0f) - G(d, 0f), 2f * d, G(0f, -d) - G(0f, d)).normalized;
        return (slope, slope.y * (0.25f * (G(-d, 0f) + G(d, 0f) + G(0f, -d) + G(0f, d)) - Sunk));
    }

    void Floored(Block b)
    {
        var (slope, low) = Floor();
        b.cut.By(-slope, -low);
        b.cut.faces.RemoveAll(f => Vector3.Dot(Out(f), slope) < -0.999f);
        foreach (var f in b.cut.faces)
            for (int k = 0; k < f.rim.Count; k++)
            {
                var p = f.rim[k];
                float g = G(p.x, p.z);
                if (Vector3.Dot(slope, p) < low + 0.02f) f.rim[k] = new Vector3(p.x, g - Sunk, p.z);
            }
        Uneven(b, (b.lies ? 0.1f : 0.075f) * (b.lies ? 1f : Mathf.Min(x, z)));
        b.cut.faces.RemoveAll(f => f.rim.TrueForAll(p => p.y < G(p.x, p.z) - 0.02f));
        if (b.cut.faces.Count > 0) blocks.Add(b);
    }

    void Uneven(Block b, float much)
    {
        moved.Clear();
        foreach (var f in b.cut.faces)
            for (int k = 0; k < f.rim.Count; k++)
            {
                var p = f.rim[k];
                int known = 0;
                while (known < moved.Count && (moved[known].from - p).sqrMagnitude >= Alike * Alike) known++;
                if (known == moved.Count)
                {
                    bool low = p.y < G(p.x, p.z);
                    moved.Add((p, low ? p : p + new Vector3(R(-much, much), R(-0.6f * much, 0.6f * much), R(-much, much))));
                }
                f.rim[k] = moved[known].to;
            }
        foreach (var f in b.cut.faces) HewnStone.Close(f.rim);
        b.cut.faces.RemoveAll(f => f.rim.Count < 3);
    }

    static Vector3 Out(HewnFace f)
    {
        var sum = Vector3.zero;
        for (int k = 1; k + 1 < f.rim.Count; k++) sum += Vector3.Cross(f.rim[k] - f.rim[0], f.rim[k + 1] - f.rim[0]);
        return sum.normalized;
    }

    void Slid(float off) => Lying(Flat(along) * (off * reachAlong) + Flat(across) * (R(-0.55f, 0.55f) * reachAcross), R(0.26f, 0.34f) * reachAlong, R(0.3f, 0.44f) * reachAcross, R(0.2f, 0.3f) * high, R(0.4f, 0.75f), true);

    void Rubble(int k, int of)
    {
        float a = Mathf.Lerp(-1.1f, 1.1f, (k + R(0.1f, 0.9f)) / of), wide = R(0.14f, 0.36f) * (k == 0 ? 1.4f : 1f);
        Lying(Flat(along) * (Mathf.Cos(a) * R(1f, 1.35f) * reachAlong) + Flat(across) * (Mathf.Sin(a) * R(0.95f, 1.25f) * reachAcross), wide, wide * R(0.7f, 1.2f), wide * R(0.7f, 1.1f), R(0.1f, 0.5f), false);
    }

    void Lying(Vector3 where, float longer, float wider, float thick, float tipped, bool great)
    {
        var b = new Block { lies = true, tone = R(1.4f, 2.4f), mossy = R(0.3f, 1f), cut = new HewnStone(x * 4f, z * 4f, -high * 3f, high * 3f) };
        float ground = G(where.x, where.z);
        var middle = where + Vector3.up * (ground + thick * (great ? 0.55f : 0.35f));
        var over = Quaternion.AngleAxis(R(-50f, 50f), Vector3.up) * Quaternion.AngleAxis(tipped * Mathf.Rad2Deg, Vector3.Cross(Vector3.up, Flat(along)));
        (b.low, b.top) = (float.MinValue, float.MaxValue);
        void Side(Vector3 way, float far)
        {
            way = (over * way).normalized;
            Cut(b, way, Vector3.Dot(way, middle) + far);
        }
        Vector3 one = Flat(along), two = Flat(across);
        if (great) Side(one + Vector3.up * R(-0.1f, 0.3f), longer);
        Side(-one + Vector3.up * R(-0.1f, 0.4f), longer * R(0.8f, 1f));
        if (great)
        {
            Side(two + one * R(-0.4f, 0.4f) + Vector3.up * R(-0.1f, 0.25f), wider);
            Side(-two + one * R(-0.4f, 0.4f) + Vector3.up * R(0.2f, 0.7f), wider);
        }
        else
        {
            Side(two + one * R(0.4f, 0.7f) + Vector3.up * R(0f, 0.3f), wider);
            Side(-two + one * R(0.4f, 0.7f) + Vector3.up * R(0f, 0.3f), wider);
        }
        Side(Vector3.up + one * R(-0.15f, 0.15f), thick);
        if (great)
        {
            var corner = (one * R(-1f, 1f) + two + Vector3.up * R(0.4f, 1f)).normalized;
            var way = (over * corner).normalized;
            Cut(b, way, Furthest(b, way) - R(0.3f, 0.5f) * Mathf.Min(longer, wider));
        }
        var (slope, low) = Floor();
        b.cut.By(-slope, -low);
        foreach (var way in new[] { one, -one, two, -two })
        {
            float most = Vector3.Dot(way, where) + Mathf.Max(longer, wider);
            if (Furthest(b, way) > most + Shoots * Mathf.Max(longer, wider)) Cut(b, way, most);
        }
        Floored(b);
    }

    bool Covered(Block of, HewnFace f)
    {
        var middle = HewnFace.Mean(f.rim);
        foreach (var other in blocks)
        {
            if (other == of) continue;
            bool all = other.Holds(middle, Hidden);
            for (int k = 0; all && k < f.rim.Count; k++) all = other.Holds(f.rim[k], Hidden) || f.rim[k].y < G(f.rim[k].x, f.rim[k].z);
            if (all) return true;
        }
        return false;
    }

    void Given(int budget, List<Vector3> verts, List<int> tris, CragTold told)
    {
        var seen = new List<(Block of, HewnFace face)>();
        foreach (var b in blocks)
            foreach (var f in b.cut.faces)
                if (f.rim.Count >= 3 && !Covered(b, f)) seen.Add((b, f));
        int count = 0;
        foreach (var (_, f) in seen) count += f.Triangles;
        var order = new List<(Block of, HewnFace face)>(seen);
        order.Sort((a, b) => b.face.Area.CompareTo(a.face.Area));
        foreach (var (of, f) in order)
            if (f.rim.Count > 3 && count + 2 <= budget)
            {
                f.whole = true;
                count += 2;
            }
        foreach (var (of, f) in seen) Face(of, f, verts, tris, told);
    }

    void Face(Block of, HewnFace f, List<Vector3> verts, List<int> tris, CragTold told)
    {
        var way = Out(f);
        void Corner(Vector3 p, float tone, float moss)
        {
            tris.Add(verts.Count);
            verts.Add(at + p);
            told.tone.Add(tone);
            told.moss.Add(moss);
        }
        bool ledge = way.y > LedgeIs, under = way.y < -0.5f;
        float Tone(Vector3 p) => of.tone * (under ? Beneath : of.lies || ledge ? 1f : Vector3.Dot(bed, p) < bed.y * of.low + Touches && of.low > 0f ? Crease : 1f);
        float Moss(Vector3 p) => ledge ? Rim * of.mossy : under || of.lies && way.y < 0.3f ? 0f : Vector3.Dot(bed, p) > bed.y * of.top - 0.35f ? of.drapes : 0f;
        var rim = f.rim;
        if (!f.whole)
        {
            for (int k = 1; k + 1 < rim.Count; k++)
                foreach (int c in new[] { 0, k, k + 1 }) Corner(rim[c], Tone(rim[c]), Moss(rim[c]));
            return;
        }
        float wide = Mathf.Sqrt(f.Area), bulge = ledge ? R(0.03f, 0.05f) * wide : R(0.03f, 0.1f) * wide;
        var middle = HewnFace.Mean(rim) + way * bulge;
        float light = of.tone * (under ? Beneath : 1f), mossy = ledge ? of.mossy : 0f;
        for (int k = 0; k < rim.Count; k++)
        {
            var next = rim[(k + 1) % rim.Count];
            Corner(middle, light, under ? 0f : mossy);
            Corner(rim[k], Tone(rim[k]), Moss(rim[k]));
            Corner(next, Tone(next), Moss(next));
        }
    }
}
