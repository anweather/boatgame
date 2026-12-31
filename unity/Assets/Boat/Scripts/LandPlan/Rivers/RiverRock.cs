// How the rock of a wall by a river is broken (#1770, RiverWall.broken): one mass split by a few great cracks aslant, each part split again and again by lesser ones until it is let be, so that a block of six metres lies beside one of half a metre. A part keeps the face of what it was split from and stands a little out or back from it, by its size, so the great shapes are read first. Over a fall the wall leans back on one side and hangs over on the other, the rim is parted in a slanting notch by the water, and a slab juts out for the water to strike. Where no wall stands but a ledge, it is a few such masses lying in the turf (RockMass). Plain sums, the same on every machine; Land/RiverRockShape makes the shape and ValleyLife hangs ferns on the ledges.
using System.Collections.Generic;
using UnityEngine;

public sealed class RiverRock
{
    public const float LeanLeast = 0.2f, LeanMost = 0.85f, DipLeast = 0.1f, DipMost = 0.34f, Whole = 0.8f, Bedded = 0.68f, StandsOut = 0.17f, OutMost = 1.15f, Turns = 0.2f, Least = 0.75f, GateRoom = 0.35f, LipRoom = 0.8f, Stands = 0.3f, SheetRoom = 0.32f, Overhangs = 1.5f, LeansBack = 0.2f;
    const float Gravity = 9.81f, Speed = 1.35f;

    public readonly RiverWallLine on;
    public readonly List<RockBlock> blocks = new();
    public readonly List<RockMass> masses = new();
    readonly RiverWall wall;
    readonly float one, dip, hangs, gateAt, gateLeft, gateRight;
    readonly float[] behind;
    int made;

    float U(int id, int what) => RiverNoise.Hash(wall.seed + 540 + what, id, 5);

    public const float StrikeLeast = 3f;

    public static void Strike(RiverLand land)
    {
        foreach (var fall in land.EveryFall)
        {
            if (fall.High < StrikeLeast) continue;
            var wall = land.walls.Find(w => w.gateHalf > 0f && (w.sprayFrom - fall.at - fall.way).sqrMagnitude < 0.01f);
            if (wall == null) continue;
            float one = RiverNoise.Hash(wall.seed + 543, 0, 5) < 0.5f ? 1f : -1f, high = 0.4f * fall.High, t = Mathf.Sqrt(2f * (fall.High - high) / Gravity);
            wall.strike = new RiverStrike { at = fall.at, way = fall.way, side = one * 0.98f * fall.half, wide = 0.66f * fall.half, high = fall.foot + high, out_ = Speed * t + 0.35f };
            land.strikes.Add(wall.strike);
        }
    }

    public float Long => on.Across * on.every;

    public RiverRock(RiverWallLine on)
    {
        this.on = on;
        wall = on.wall;
        one = wall.gateHalf > 0f ? 1f : 0.62f;
        dip = (U(0, 1) < 0.5f ? -1f : 1f) * Mathf.Lerp(DipLeast, DipMost, U(0, 2));
        hangs = U(0, 3) < 0.5f ? -1f : 1f;
        if (wall.ledge)
        {
            Lie();
            return;
        }
        if (wall.gateHalf > 0f) (gateAt, gateLeft, gateRight) = Gate();
        behind = new float[on.line.Length];
        GridRows.Each(behind.Length, k => behind[k] = RoomBehind(k));
        float high = on.low;
        foreach (float t in on.tops) high = Mathf.Max(high, t);
        var all = new RockBlock();
        foreach (var p in new[] { new Vector2(0f, on.low - 0.4f), new Vector2(Long, on.low - 0.4f), new Vector2(Long, high + 1f), new Vector2(0f, high + 1f) })
        {
            all.ring.Add(p);
            all.open.Add(false);
        }
        all.Measured();
        if (wall.gateHalf <= 0f)
        {
            Break(all, 0);
            LetFall();
            return;
        }
        float left = Lean(1, 4), right = Lean(2, 4);
        var rim = new Vector2(gateLeft - GateRoom, on.lip);
        var from = Vector2.right * (gateRight - gateLeft + 2f * GateRoom);
        var way = new Vector2(-left, 1f);
        Break(all.Cut(rim, way, false), 0);
        var rest = all.Cut(rim, -way, false);
        way = new Vector2(right, 1f);
        Break(rest.Cut(rim + from, -way, false), 0);
        Break(rest.Cut(rim + from, way, false), 0);
        LetFall();
        if (wall.strike.wide > 0f) Fallen();
    }

    float RoomBehind(int at)
    {
        float free = Deepest;
        for (float back = 0.6f; back <= Deepest; back += 0.4f)
        {
            var p = on.line[at] - on.outs[at] * back;
            for (int k = 0; k < on.line.Length; k++)
                if (Mathf.Abs(k - at) * on.every > back + 0.5f && (on.line[k] - p).sqrMagnitude < 1.4f * 1.4f) return Mathf.Max(back - 0.8f, 0.3f);
        }
        return free;
    }

    const float Deepest = 3.2f;

    public float Back(float along, float asked) => Mathf.Min(asked, behind[Mathf.Clamp(Mathf.RoundToInt(along / on.every), 0, behind.Length - 1)]);

    void Fallen()
    {
        Vector2 way = wall.gateWay, side = new(-way.y, way.x), fall = wall.sprayFrom - way;
        var s = wall.strike;
        float turn = Mathf.Atan2(-side.y, side.x) * Mathf.Rad2Deg, lies = dip * Mathf.Rad2Deg;
        void Lay(float aside, float before, float up, Vector3 half, float pitch, float yaw, float roll, int salt)
        {
            var p = fall + side * aside + way * before;
            masses.Add(new RockMass { at = new Vector3(p.x, up, p.y), half = half, turned = Quaternion.Euler(0f, turn + yaw, 0f) * Quaternion.Euler(pitch, 0f, roll), salt = wall.seed * 17 + salt });
        }
        float sign = Mathf.Sign(s.side), foot = wall.foot + 0.7f;
        Lay(s.side, s.out_ - 1.55f, s.high - 0.52f, new Vector3(s.wide, 0.5f, 1.4f), 6f, 7f * sign, 0.5f * lies, 1);
        Lay(-sign * (wall.gateHalf + 1.9f), 2.3f, foot + 0.35f, new Vector3(1.55f, 0.75f, 1.05f), 12f, 38f, 24f * sign, 2);
        Lay(sign * (wall.gateHalf + 2.6f), 3.1f, foot + 0.05f, new Vector3(0.95f, 0.55f, 0.75f), -9f, -25f, -14f * sign, 3);
        Lay(sign * (wall.gateHalf + 1.1f), 3.9f, foot - 0.15f, new Vector3(0.6f, 0.4f, 0.5f), 5f, 60f, 9f, 4);
    }

    (float at, float left, float right) Gate()
    {
        int near = 0;
        float Off(int k) => Aside(on.line[k]) * Aside(on.line[k]) + Mathf.Max(0f, Before(on.line[k]));
        for (int k = 1; k < on.line.Length; k++)
            if (Off(k) < Off(near)) near = k;
        int left = near, right = near;
        while (left > 0 && Mathf.Abs(Aside(on.line[left])) < wall.gateHalf) left--;
        while (right < on.Across && Mathf.Abs(Aside(on.line[right])) < wall.gateHalf) right++;
        return (near * on.every, left * on.every, right * on.every);
    }

    float FromTheGate(float along) => Mathf.Max(gateLeft - along, along - gateRight);

    public float Before(Vector2 p) => Vector2.Dot(p - wall.sprayFrom, wall.gateWay) + 1f;

    public float Aside(Vector2 p) => (p.x - wall.sprayFrom.x) * -wall.gateWay.y + (p.y - wall.sprayFrom.y) * wall.gateWay.x;

    float Lean(int id, int what) => Mathf.Lerp(LeanLeast, LeanMost, U(id, what) * U(id, what + 1) + 0.35f * U(id, what + 2));

    void Break(RockBlock part, int deep)
    {
        if (part == null || part.size < 0.12f) return;
        part.id = ++made;
        int id = part.id;
        var (wide, high) = part.Spans();
        float size = part.size / one;
        bool great = wide > 1.7f * high;
        if (part.ring.TrueForAll(p => p.y > Top(p.x) + 0.6f) || part.ring.TrueForAll(p => p.y < Foot(p.x) - 0.5f)) return;
        if (!great && (size < Least || deep > 1 && U(id, 10) < Whole * Mathf.Clamp01(1.5f - 0.16f * size) || deep > 9))
        {
            Settle(part);
            return;
        }
        RockBlock[] halves = null;
        bool level = false;
        for (int tried = 0; tried < Tries && halves == null; tried++) halves = Halves(part, id + 7919 * tried, great, wide, high, out level);
        if (halves == null)
        {
            Settle(part);
            return;
        }
        for (int k = 0; k < 2; k++)
        {
            var half = halves[k];
            if (half == null) continue;
            int own = id * 2 + k;
            float s = Mathf.Min(half.size, 5f);
            half.depth += Mathf.Clamp(StandsOut * s * (2f * U(own, 20) - 1f), -OutMost, OutMost) * (level && k == 0 ? 0.6f : 1f);
            float turns = Turns * Mathf.Clamp01(s / (3f * one));
            half.across = 0.75f * half.across + turns * (2f * U(own, 21) - 1f);
            half.up = 0.75f * half.up + turns * (1.7f * U(own, 22) - 0.95f);
            Break(half, deep + 1);
        }
    }

    const int Tries = 5;

    RockBlock[] Halves(RockBlock part, int id, bool great, float wide, float high, out bool level)
    {
        level = !great && (high > 1.15f * wide || U(id, 11) < Bedded);
        float side = U(id, 12) < 0.5f ? -1f : 1f, share = 0.5f + (U(id, 13) - 0.5f) * (great ? 0.5f : 0.72f), least = float.MaxValue, most = float.MinValue;
        var way = (level ? new Vector2(1f, dip + 0.3f * (U(id, 14) - 0.5f)) : new Vector2(side * Lean(id, 15), 1f)).normalized;
        var across = new Vector2(way.y, -way.x);
        foreach (var p in part.ring) (least, most) = (Mathf.Min(least, Vector2.Dot(p, across)), Mathf.Max(most, Vector2.Dot(p, across)));
        var at = across * Mathf.Lerp(least, most, share) + way * Vector2.Dot(part.middle, way);
        var halves = new[] { part.Cut(at, way, false), part.Cut(at, -way, false) };
        return !great && (Sliver(halves[0]) || Sliver(halves[1])) ? null : halves;
    }

    static bool Sliver(RockBlock b)
    {
        if (b == null) return true;
        float round = 0f;
        for (int k = 0; k < b.ring.Count; k++) round += (b.ring[(k + 1) % b.ring.Count] - b.ring[k]).magnitude;
        return b.size * b.size < 0.026f * round * round;
    }

    void LetFall()
    {
        for (int round = 0; round < 3; round++)
            if (blocks.RemoveAll(Hangs) == 0) return;
    }

    bool Hangs(RockBlock b)
    {
        float low = float.MaxValue;
        foreach (var p in b.ring) low = Mathf.Min(low, p.y);
        if (low < Foot(b.middle.x) + 0.6f) return false;
        for (int k = 0; k < b.ring.Count; k++)
        {
            Vector2 a = b.ring[k], c = b.ring[(k + 1) % b.ring.Count], p = 0.5f * (a + c);
            if (c.x - a.x > 0.12f && BlockAt(p - Vector2.up * 0.1f) != null) return false;
        }
        return true;
    }

    void Settle(RockBlock part)
    {
        float at = part.middle.x;
        var (wide, _) = part.Spans();
        float left = Top(at - 0.33f * wide), right = Top(at + 0.33f * wide), top = Mathf.Min(0.5f * (left + right), Top(at) + 0.35f) + Stands * one + 0.35f * one * (U(part.id, 30) - 0.35f);
        bool gated = wall.gateHalf > 0f && FromTheGate(at) < GateRoom + 0.5f * wide;
        if (gated && FromTheGate(at) < LipRoom) top = Mathf.Min(top, on.lip - 0.04f);
        float leans = Mathf.Clamp((right - left) / Mathf.Max(0.66f * wide, 0.5f), -1.1f, 1.1f) + 0.5f * (U(part.id, 31) - 0.5f) * (gated ? 0.2f : 1f);
        if (gated && FromTheGate(at) < LipRoom) leans = 0.1f * (U(part.id, 31) - 0.5f);
        float toEdge = (at < gateAt ? gateLeft - 0.3f : gateRight + 0.3f) - at;
        if (gated && Mathf.Abs(toEdge) > 0.1f && top + leans * toEdge > on.lip) leans = (on.lip - top) / toEdge;
        var cut = part.Cut(new Vector2(at, top), new Vector2(-1f, -leans).normalized, true);
        if (cut == null || cut.size < 0.1f) return;
        if (cut.size < 0.8f * part.size && Sliver(cut)) return;
        cut.id = part.id;
        for (int k = 0; k < 9 && Buried(cut); k++) cut.depth += 0.25f;
        cut.atTheTop = cut.open.Contains(true);
        blocks.Add(cut);
    }

    bool Buried(RockBlock b)
    {
        for (int k = -1; k < b.ring.Count; k++)
        {
            var p = k < 0 ? b.middle : Vector2.Lerp(b.middle, b.ring[k], 0.7f);
            var at = Place(p, b.Front(p));
            var plan = new Vector2(at.x, at.z);
            if (p.y > Foot(p.x) + 0.6f && wall.under(plan) > at.y + 0.05f && !(wall.gateHalf > 0f && Mathf.Abs(Aside(plan)) < wall.gateHalf + 0.4f)) return true;
        }
        return false;
    }

    float On(float along, out int k)
    {
        float f = Mathf.Clamp(along / on.every, 0f, on.Across - 0.001f);
        k = (int)f;
        return f - k;
    }

    public float Top(float along)
    {
        float t = On(along, out int k);
        return Mathf.Lerp(on.tops[k], on.tops[k + 1], t);
    }

    public float Foot(float along)
    {
        float t = On(along, out int k);
        return Mathf.Lerp(on.feet[k], on.feet[k + 1], t);
    }

    public Vector2 At(float along, float out_)
    {
        float t = On(along, out int k);
        return Vector2.Lerp(on.line[k], on.line[k + 1], t) + Vector2.Lerp(on.outs[k], on.outs[k + 1], t) * out_;
    }

    public float Bulges(Vector2 p)
    {
        float foot = Foot(p.x), tall = Mathf.Max(Top(p.x) - foot, 0.5f), up = (p.y - foot) / tall;
        float swells = Mathf.Min(0.2f * tall, 0.9f) * RiverNoise.At(wall.seed + 541, p.x / (2.2f + 0.7f * tall), p.y / (1.6f + 0.45f * tall)), dents = 0.07f * RiverNoise.At(wall.seed + 542, p.x / 0.8f, p.y / 0.65f);
        float back = -LeansBack * (up - 0.4f) * tall * 0.55f;
        if (wall.gateHalf <= 0f) return swells * 0.6f + dents + back * 1.4f;
        float off = (p.x - gateAt) * hangs, over = RiverNoise.Ease(0.4f, 2f, off) * RiverNoise.Ease(8.5f, 5f, off), worn = RiverNoise.Ease(2.4f, 0f, FromTheGate(p.x)) * RiverNoise.Ease(1.1f, 0f, on.lip - p.y);
        return swells + dents + Mathf.Lerp(back, Overhangs * (RiverNoise.Ease(0.15f, 0.75f, up) - 0.62f), over) - 0.45f * worn;
    }

    public float Sheet(float up)
    {
        float t = Mathf.Sqrt(Mathf.Max(on.lip - up, 0f));
        return -0.25f + Speed * t * Mathf.Sqrt(2f / Gravity);
    }

    public Vector3 Place(Vector2 p, float depth)
    {
        float out_ = depth + Bulges(p);
        var at = At(p.x, out_);
        if (wall.gateHalf > 0f)
        {
            float aside = Mathf.Abs(Aside(at)), before = Before(at), room = RiverNoise.Ease(wall.gateHalf + 1.3f, wall.gateHalf + 0.25f, aside), over = before - ((wall.strike.wide > 0f ? wall.strike.Pushes(Aside(at), p.y, Sheet(p.y)) : Sheet(p.y)) - SheetRoom);
            if (over > 0f && before < 5f) at -= wall.gateWay * (over * room);
            float into = wall.gateHalf + 0.1f - Mathf.Abs(Aside(at));
            if (into > 0f && p.y > on.lip && before is > -2f and < 5f) at += new Vector2(-wall.gateWay.y, wall.gateWay.x) * (Mathf.Sign(Aside(at)) * into * RiverNoise.Ease(on.lip, on.lip + 0.1f, p.y));
        }
        return new Vector3(at.x, p.y, at.y);
    }

    public static bool By(List<RiverWall> walls, Vector2 p, float room) => walls.Exists(w => w.broken && !w.crag && w.line.Exists(q => (q - p).sqrMagnitude < room * room));

    RockBlock BlockAt(Vector2 p)
    {
        foreach (var b in blocks)
        {
            bool within = true;
            for (int k = 0; k < b.ring.Count && within; k++)
            {
                Vector2 a = b.ring[k], c = b.ring[(k + 1) % b.ring.Count];
                within = (c.x - a.x) * (p.y - a.y) - (c.y - a.y) * (p.x - a.x) >= 0f;
            }
            if (within) return b;
        }
        return null;
    }

    public const float FernLedge = 0.16f, FernShare = 0.3f, FernSpray = 0.8f;

    public List<(Vector3 at, Vector2 faces)> Ferns()
    {
        var all = new List<(Vector3, Vector2)>();
        foreach (var b in blocks)
            for (int k = 0; k < b.ring.Count; k++)
            {
                Vector2 a = b.ring[k], c = b.ring[(k + 1) % b.ring.Count], edge = c - a, p = Vector2.Lerp(a, c, 0.25f + 0.5f * U(b.id * 9 + k, 60));
                if (edge.x > -0.35f || Mathf.Abs(edge.y) > -0.8f * edge.x) continue;
                var over = BlockAt(p + Vector2.up * 0.12f);
                float ledge = over == null ? 0.6f : b.Front(p) - over.Front(p);
                var at = Place(p, b.Front(p) - 0.5f * Mathf.Min(ledge, 0.5f));
                var plan = new Vector2(at.x, at.z);
                float spray = wall.sprayTo > 0f ? RiverNoise.Ease(wall.sprayTo * 1.6f, wall.sprayTo * 0.5f, (plan - wall.sprayFrom).magnitude) : 0f;
                if (ledge < FernLedge || U(b.id * 9 + k, 61) > Mathf.Lerp(FernShare, FernSpray, spray) || wall.under(plan) > at.y - 0.1f && over != null) continue;
                if (wall.gateHalf > 0f && Mathf.Abs(Aside(plan)) < wall.gateHalf + 0.4f && Before(plan) > -2f) continue;
                all.Add((new Vector3(at.x, Mathf.Max(at.y, wall.under(plan)) - 0.04f, at.z), (At(p.x, 1f) - At(p.x, 0f)).normalized));
            }
        return all;
    }

    void Lie()
    {
        var goes = (on.line[on.Across] - on.line[0]).normalized;
        float turn = Mathf.Atan2(goes.x, goes.y) * Mathf.Rad2Deg - 90f, along = 0f;
        for (int k = 0; along < Long && k < 12; k++)
        {
            float big = U(k, 40) * U(k, 41), wide = Mathf.Lerp(0.55f, 2.4f, big), at = Mathf.Min(along + wide * 0.8f, Long), top = Top(at) + 0.25f * (U(k, 42) - 0.6f), foot = Foot(at) + 0.3f;
            along += wide * Mathf.Lerp(1.1f, 2.3f, U(k, 43));
            float tall = top - foot;
            if (tall < 0.35f) continue;
            tall *= Mathf.Lerp(0.62f, 1f, Mathf.Clamp01(big * 3f));
            var p = At(at, 0.7f * (U(k, 44) - 0.65f));
            masses.Add(new RockMass
            {
                at = new Vector3(p.x, foot + 0.35f * tall, p.y), half = new Vector3(wide, 0.65f * tall, Mathf.Lerp(0.7f, 1.35f, U(k, 45)) * Mathf.Min(wide, 1.3f)),
                turned = Quaternion.Euler(8f * (U(k, 47) - 0.3f), turn + 34f * (U(k, 48) - 0.5f), dip * Mathf.Rad2Deg + 9f * (U(k, 49) - 0.5f)), salt = wall.seed * 31 + k,
            });
        }
    }
}
