// The four shapes weather leaves a loose rock in (667): worn round, split in two along a joint, lying in slabs, or crumbling in steps with its own pieces at its foot. Which one, the island's stone says (StoneWear) and the seed. Each is cut within the kind's old triangles (a great outcrop and a column are RockCrag's, 676) by leaving out what lies in the ground: its sides go straight down past the grass, so it comes out of the ground and does not lie on it.
using System.Collections.Generic;
using UnityEngine;

public enum RockShape { Round, Split, Slabs, Crumbled }

public enum StoneWear { Round, Flat, Angular, Crumbly }

public interface IStoneWears
{
    StoneWear Wears(IslandRocks.Kind kind);
}

public static class RockForm
{
    public const float FootLeast = 0.1f, FootMost = 0.24f, FootShare = 0.16f;
    const float Crown = 1.06f, Alike = 0.004f, NotFlat = 0.05f;

    public static int Budget(IslandRocks.Kind kind) => kind switch
    {
        IslandRocks.Kind.Outcrop => 70,
        IslandRocks.Kind.Boulder => 64,
        IslandRocks.Kind.Block => 20,
        _ => 36,
    };

    public static int Budget(IslandRocks.Kind kind, Vector3 size) => !RockCrag.Is(kind, size) ? Budget(kind) : kind == IslandRocks.Kind.Column ? RockCrag.StandingBudget : RockCrag.GreatMost;

    static readonly float[][] Shares =
    {
        new[] { 0.5f, 0.26f, 0.06f, 0.18f },
        new[] { 0.1f, 0.12f, 0.62f, 0.16f },
        new[] { 0.06f, 0.42f, 0.16f, 0.36f },
        new[] { 0.3f, 0.12f, 0.1f, 0.48f },
    };

    public static StoneWear WearOf(IMadeGround ground, IslandRocks.Kind kind) => kind == IslandRocks.Kind.Scree ? StoneWear.Angular : ground is IStoneWears said ? said.Wears(kind) : StoneWear.Round;

    public const float SlabsMostHigh = 0.68f;

    public static RockShape Fitting(RockShape shape, Vector3 size, float own) => shape != RockShape.Slabs || size.y < size.x * SlabsMostHigh ? shape : own < 0.5f ? RockShape.Split : RockShape.Crumbled;

    public static RockShape Great(float own) => own < 0.6f ? RockShape.Round : RockShape.Split;

    public static RockShape Chosen(StoneWear wear, IslandRocks.Kind kind, bool rolled, float u)
    {
        if (rolled) return u < 0.85f ? RockShape.Round : RockShape.Split;
        if (kind == IslandRocks.Kind.Block) return u < 0.5f ? RockShape.Split : RockShape.Crumbled;
        var shares = Shares[(int)wear];
        for (int k = 0; k < shares.Length; k++)
        {
            if (u < shares[k]) return (RockShape)k;
            u -= shares[k];
        }
        return RockShape.Round;
    }

    public static CragTold Lay(int seed, IslandRocks.Kind kind, RockShape shape, Vector3 at, Vector3 size, Quaternion turn, System.Func<Vector2, float> ground, List<Vector3> verts, List<int> tris)
    {
        var given = size;
        bool great = RockCrag.Is(kind, size);
        if (great) size = RockCrag.Drawn(kind, size);
        int thrown = 0;
        float R(float from, float to) => from + (to - from) * Seeded.Unit(seed, 667, ++thrown);
        if (great && kind == IslandRocks.Kind.Outcrop)
        {
            var told = new CragTold();
            CragBlocks.Lay(R, Seeded.Unit(seed, 667), at, size, turn, ground, RockCrag.GreatBudget, verts, tris, told);
            return told;
        }
        float x = size.x * 0.5f, z = size.z * 0.5f, high = size.y * Crown, deep = Mathf.Clamp(size.y * FootShare, FootLeast, FootMost);
        int budget = Budget(kind, given);
        bool small = budget < 60;
        float Down(Vector3 p) => ground(new Vector2(p.x, p.z)) - deep;
        Vector3 Placed(Vector3 p)
        {
            var q = at + turn * p;
            return p.y <= 1e-3f ? new Vector3(q.x, Down(q), q.z) : q;
        }
        var faces = great ? RockCrag.Faces(R, shape, x, z, high) : shape switch
        {
            RockShape.Split => Split(R, x, z, high, small, kind == IslandRocks.Kind.Block),
            RockShape.Slabs => Slabs(R, x, z, high, small ? 2 : 3, small ? 5 : 6),
            RockShape.Crumbled => Crumbled(R, x, z, high, small, kind == IslandRocks.Kind.Block),
            _ => Round(R, x, z, high, small ? 8 : 10, small),
        };
        foreach (var f in faces)
            for (int k = 0; k < f.rim.Count; k++) f.rim[k] = Placed(f.rim[k]);
        if (shape == RockShape.Crumbled && kind != IslandRocks.Kind.Block && !great) Fallen(R, faces, at, size, ground, small ? 1 : 2);
        Welded(faces);
        Laid(faces, great ? RockCrag.StandingBulges : budget, size.x * NotFlat, R, verts, tris);
        return null;
    }

    static void Welded(List<HewnFace> faces)
    {
        var known = new List<Vector3>();
        foreach (var f in faces)
        {
            for (int k = 0; k < f.rim.Count; k++)
            {
                var p = f.rim[k];
                int at = known.FindIndex(q => (q - p).sqrMagnitude < Alike * Alike);
                if (at < 0) known.Add(p);
                else f.rim[k] = known[at];
            }
            HewnStone.Close(f.rim);
        }
        faces.RemoveAll(f => f.rim.Count < 3);
    }

    static void Laid(List<HewnFace> faces, int budget, float bulge, System.Func<float, float, float> R, List<Vector3> verts, List<int> tris)
    {
        int count = 0;
        foreach (var f in faces) count += f.Triangles;
        var order = new List<HewnFace>(faces);
        order.Sort((a, b) => b.Area.CompareTo(a.Area));
        foreach (var f in order)
            if (f.rim.Count > 3 && count + 2 <= budget)
            {
                f.whole = true;
                count += 2;
            }
        void Corner(Vector3 p)
        {
            tris.Add(verts.Count);
            verts.Add(p);
        }
        foreach (var f in faces)
        {
            var rim = f.rim;
            if (f.whole)
            {
                var middle = HewnFace.Mean(rim) + Vector3.Cross(rim[1] - rim[0], rim[2] - rim[0]).normalized * R(-0.6f * bulge, bulge);
                for (int k = 0; k < rim.Count; k++)
                {
                    Corner(middle);
                    Corner(rim[k]);
                    Corner(rim[(k + 1) % rim.Count]);
                }
                continue;
            }
            for (int k = 1; k + 1 < rim.Count; k++)
            {
                Corner(rim[0]);
                Corner(rim[k]);
                Corner(rim[k + 1]);
            }
        }
    }

    static List<HewnFace> Round(System.Func<float, float, float> R, float x, float z, float high, int sides, bool low)
    {
        float one = R(0f, 6.28f), two = R(0f, 6.28f), much = R(0.06f, 0.14f), more = R(0.03f, 0.09f), shoulder = R(0.3f, 0.42f), brow = R(0.72f, 0.82f);
        int few = sides / 2;
        var flats = new (Vector3 way, float off)[3];
        for (int k = 0; k < flats.Length; k++)
        {
            float a = R(0f, 6.28f);
            flats[k] = (new Vector3(Mathf.Cos(a), R(0.1f, 1.1f), Mathf.Sin(a)).normalized, R(0.74f, 0.9f));
        }
        List<Vector3> Ring(int count, float y, float r, float turned)
        {
            var ring = new List<Vector3>(count);
            for (int k = 0; k < count; k++)
            {
                float a = turned + (k + R(-0.18f, 0.18f)) * 2f * Mathf.PI / count, far = r * (1f + much * Mathf.Sin(a + one) + more * Mathf.Sin(2f * a + two) + R(-0.03f, 0.03f));
                var p = new Vector3(Mathf.Cos(a) * far, y + (y > 0f ? R(-0.06f, 0.06f) : 0f), Mathf.Sin(a) * far);
                foreach (var (way, off) in flats)
                {
                    float over = Vector3.Dot(way, p) - off;
                    if (over > 0f && y > 0f && y < 0.9f) p -= way * over;
                }
                ring.Add(new Vector3(p.x * x, Mathf.Max(p.y, y > 0f ? 0.05f : 0f) * high, p.z * z));
            }
            return ring;
        }
        float first = R(0f, 6.28f), step = Mathf.PI / sides;
        var foot = Ring(sides, 0f, 1f, first);
        var belly = Ring(sides, low ? 0.46f : shoulder, low ? 0.9f : 0.97f, first - step);
        var above = low ? null : Ring(sides, brow, R(0.66f, 0.76f), first);
        var crown = Ring(few, low ? 1.02f : 0.98f, low ? R(0.38f, 0.5f) : R(0.26f, 0.36f), first);
        var faces = new List<HewnFace>();
        void Three(Vector3 a, Vector3 b, Vector3 c) => faces.Add(new HewnFace(new List<Vector3> { a, b, c }));
        for (int i = 0; i < sides; i++)
        {
            int j = (i + 1) % sides;
            Three(foot[i], belly[j], foot[j]);
            Three(foot[j], belly[j], belly[(j + 1) % sides]);
            if (low) continue;
            Three(belly[i], above[i], belly[j]);
            Three(belly[j], above[i], above[j]);
        }
        var last = above ?? belly;
        for (int i = 0; i < sides; i++)
        {
            int j = (i + 1) % sides, here = i / 2 % few, next = (i + 1) / 2 % few;
            Three(last[i], crown[here], last[j]);
            if (next != here) Three(last[j], crown[here], crown[next]);
        }
        var top = new List<Vector3>(crown);
        top.Reverse();
        faces.Add(new HewnFace(top));
        return faces;
    }

    static HewnStone Lump(System.Func<float, float, float> R, float x, float z, float high, int sides, float lean, float turned)
    {
        var cut = new HewnStone(x * 3f, z * 3f, 0f, high * 1.3f);
        for (int k = 0; k < sides; k++)
        {
            float a = turned + (k + R(-0.24f, 0.24f)) * 2f * Mathf.PI / sides, far = Mathf.Sqrt(x * x * Mathf.Cos(a) * Mathf.Cos(a) + z * z * Mathf.Sin(a) * Mathf.Sin(a));
            cut.By(new Vector3(Mathf.Cos(a), R(0.05f, lean), Mathf.Sin(a)), far * R(0.86f, 1f));
        }
        return cut;
    }

    static List<HewnFace> Visible(HewnStone cut) => cut.faces.FindAll(f => !f.rim.TrueForAll(p => p.y <= 1e-3f));

    static List<HewnFace> Split(System.Func<float, float, float> R, float x, float z, float high, bool small, bool block)
    {
        float turned = R(0f, 6.28f), split = turned + R(-0.3f, 0.3f), leans = R(-0.22f, 0.22f);
        var dice = new float[64];
        for (int k = 0; k < dice.Length; k++) dice[k] = R(0f, 1f);
        HewnStone Of()
        {
            int at = 0;
            float D(float from, float to) => from + (to - from) * dice[at++ % dice.Length];
            var cut = Lump(D, x, z, high, block ? 4 : small ? 5 : 6, block ? 0.16f : 0.34f, turned);
            float a = D(0f, 6.28f);
            var tilt = new Vector3(Mathf.Cos(a) * D(0.05f, 0.3f), 1f, Mathf.Sin(a) * D(0.05f, 0.3f));
            cut.By(tilt, high / tilt.magnitude);
            if (!block)
                for (int k = 0; k < (small ? 1 : 2); k++)
                {
                    float b = a + (k == 0 ? 1.2f : 3.6f) + D(-0.5f, 0.5f);
                    var way = new Vector3(Mathf.Cos(b), D(0.7f, 1.3f), Mathf.Sin(b)).normalized;
                    float far = Mathf.Sqrt(x * x * way.x * way.x + high * high * way.y * way.y + z * z * way.z * way.z);
                    cut.By(way, far * D(0.86f, 0.96f));
                }
            return cut;
        }
        var joint = new Vector3(Mathf.Cos(split), leans, Mathf.Sin(split)).normalized;
        float where = Vector3.Dot(joint, new Vector3(0f, high * 0.5f, 0f)) + R(-0.2f, 0.2f) * x, open = Mathf.Clamp(R(0.02f, 0.06f) * x * 2f, 0.03f, 0.14f);
        var kept = Of();
        if (small || block)
        {
            if (!block) kept.By(joint, where + 0.45f * x);
            return Visible(kept);
        }
        kept.By(joint, where - open * 0.5f);
        var other = Of();
        other.By(-joint, -(where + open * 0.5f));
        float down = R(0.02f, 0.12f) * high, falls = R(2f, 7f);
        var over = Quaternion.AngleAxis(falls, Vector3.Cross(Vector3.up, joint));
        var foot = new Vector3(joint.x, 0f, joint.z) * where;
        other.Moved(p => p.y <= 1e-3f ? p : foot + over * (p - foot) - Vector3.up * Mathf.Min(down, p.y * 0.5f));
        var faces = Visible(kept);
        faces.AddRange(Visible(other));
        return faces;
    }

    static List<HewnFace> Slabs(System.Func<float, float, float> R, float x, float z, float high, int beds, int sides)
    {
        float turned = R(0f, 6.28f), dip = R(0.1f, 0.26f), dips = R(0f, 6.28f), from = 0f, wide = 1f;
        int thick = R(0f, 1f) < 0.5f ? 0 : 1;
        var reach = new float[sides];
        var uneven = new float[sides];
        for (int k = 0; k < sides; k++) uneven[k] = R(-0.26f, 0.26f);
        for (int k = 0; k < sides; k++) reach[k] = R(0.74f, 1.06f);
        var faces = new List<HewnFace>();
        var off = Vector2.zero;
        for (int bed = 0; bed < beds; bed++)
        {
            float to = bed == beds - 1 ? high : from + (high - from) / (beds - bed) * (bed == thick ? R(1.3f, 1.6f) : R(0.45f, 0.8f)), under = bed == 0 ? 0f : from - 0.06f * high;
            var low = new List<Vector3>();
            var up = new List<Vector3>();
            for (int k = 0; k < sides; k++)
            {
                float a = turned + (k + uneven[k]) * 2f * Mathf.PI / sides, far = wide * reach[k] * R(0.84f, 1.06f);
                Vector3 On(float r, float y) => new(off.x * x + Mathf.Cos(a) * r * x, y, off.y * z + Mathf.Sin(a) * r * z);
                var top = On(far * 0.955f, to);
                top.y += dip * ((top.x - off.x * x) * Mathf.Cos(dips) + (top.z - off.y * z) * Mathf.Sin(dips));
                low.Add(On(far, under));
                up.Add(top);
            }
            for (int k = 0; k < sides; k++) faces.Add(new HewnFace(new List<Vector3> { low[k], up[k], up[(k + 1) % sides], low[(k + 1) % sides] }));
            var lid = new List<Vector3>(up);
            lid.Reverse();
            faces.Add(new HewnFace(lid));
            if (bed > 0) faces.Add(new HewnFace(low));
            float less = R(0.66f, 0.92f), slack = wide * (1f - less) * 0.95f, way = R(0f, 6.28f);
            off += new Vector2(Mathf.Cos(way), Mathf.Sin(way)) * slack;
            wide *= less;
            from = to;
        }
        return faces;
    }

    static List<HewnFace> Crumbled(System.Func<float, float, float> R, float x, float z, float high, bool small, bool block)
    {
        float turned = R(0f, 6.28f), apart = R(-0.12f, 0.12f);
        var joints = new[] { new Vector3(Mathf.Cos(turned), 0f, Mathf.Sin(turned)), new Vector3(-Mathf.Sin(turned + apart), 0f, Mathf.Cos(turned + apart)) };
        float Far(Vector3 way) => Mathf.Sqrt(x * x * way.x * way.x + z * z * way.z * way.z);
        HewnStone Step(float left, float right, float back, float front, float top)
        {
            var cut = new HewnStone(x * 3f, z * 3f, 0f, high * 1.4f);
            Vector3 Leaning(Vector3 way) => way + Vector3.up * R(0.03f, 0.2f);
            cut.By(Leaning(joints[0]), Far(joints[0]) * right);
            cut.By(Leaning(-joints[0]), Far(joints[0]) * left);
            cut.By(Leaning(joints[1]), Far(joints[1]) * front);
            cut.By(Leaning(-joints[1]), Far(joints[1]) * back);
            var tilt = new Vector3(R(-0.2f, 0.2f), 1f, R(-0.2f, 0.2f));
            cut.By(tilt, high * top / tilt.magnitude);
            return cut;
        }
        if (block) return Visible(Step(0.96f, 0.96f, 0.96f, 0.96f, 1f));
        float cleft = R(-0.15f, 0.3f);
        var tall = Step(0.94f, cleft, R(0.75f, 0.95f), R(0.75f, 0.95f), 1f);
        var broken = joints[0] * R(-1f, -0.5f) + joints[1] * (R(0f, 1f) < 0.5f ? -1f : 1f) + Vector3.up * R(0.7f, 1.4f);
        broken = broken.normalized;
        tall.By(broken, Mathf.Sqrt(x * x * broken.x * broken.x + high * high * broken.y * broken.y + z * z * broken.z * broken.z) * R(0.7f, 0.85f));
        var faces = Visible(tall);
        if (small) return faces;
        var low = Step(-cleft + 0.12f, 0.95f, R(0.5f, 0.9f), R(0.5f, 0.9f), R(0.45f, 0.72f));
        var seen = Visible(low);
        faces.AddRange(seen);
        return faces;
    }

    static void Fallen(System.Func<float, float, float> R, List<HewnFace> faces, Vector3 at, Vector3 size, System.Func<Vector2, float> ground, int count)
    {
        float H(Vector2 p) => ground(p);
        var here = new Vector2(at.x, at.z);
        var down = new Vector2(H(here - Vector2.right) - H(here + Vector2.right), H(here - Vector2.up) - H(here + Vector2.up));
        float falls = down.sqrMagnitude > 1e-4f ? Mathf.Atan2(down.y, down.x) : R(0f, 6.28f);
        for (int k = 0; k < count; k++)
        {
            float a = falls + R(-0.5f, 0.5f) + (k == 0 ? -0.5f : 0.6f), wide = Mathf.Clamp(size.x * R(0.12f, 0.22f), 0.16f, 0.5f), reach = 0.5f * Mathf.Lerp(size.x, size.z, 0.5f) + wide * R(0.3f, 0.8f), high = wide * R(0.55f, 0.9f), spun = R(0f, 6.28f);
            var p = here + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * reach;
            float low = Mathf.Clamp(high * 0.4f, 0.06f, FootMost), slopes = R(-0.35f, 0.35f);
            var piece = new HewnStone(wide, wide, 0f, high * 1.5f);
            for (int i = 0; i < 4; i++)
            {
                float b = spun + i * Mathf.PI * 0.5f + R(-0.3f, 0.3f);
                piece.By(new Vector3(Mathf.Cos(b), R(0.05f, 0.5f), Mathf.Sin(b)), wide * R(0.4f, 0.62f));
            }
            piece.By(new Vector3(slopes, 1f, R(-0.35f, 0.35f)), high * 0.9f);
            var laid = Visible(piece);
            foreach (var f in laid)
                for (int i = 0; i < f.rim.Count; i++)
                {
                    var q = new Vector2(p.x + f.rim[i].x, p.y + f.rim[i].z);
                    f.rim[i] = new Vector3(q.x, (f.rim[i].y <= 1e-3f ? H(q) : H(p) + f.rim[i].y) - low, q.y);
                }
            faces.AddRange(laid);
        }
    }
}
