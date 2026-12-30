using System;
using System.Collections.Generic;
using UnityEngine;

// The island cut in two (brief 421), a kind of the island maker's own, made from a seed: a table of red sandstone whose layers all dip a few degrees one way, weathered to coves, side valleys and skirts of fallen rock, split from top to sea by one cut a ship can sail. The cut bends once, so that nobody in it sees both ends at the water, yet high up it is wide enough for one straight look through the whole island; half way lies a beach, from it a ravine climbs behind the wall to a stone wedged high over the water, and on to the top. Every opening is a void with a wall and a floor of its own (Voids); Rock is what they leave as a solid, Ground what a height map can hold of it: each floor, and the table's top as far as the solid hides the height map's own steep faces. Metres from the island's middle, x east, z north, heights from the sea. A pure function of the seed and the cut's bearing; any thread.
public sealed partial class CutIsle : IChasm
{
    int IChasm.Seed => seed;
    Vector2 IChasm.Along => along;
    float IChasm.LongHalf => longHalf;

    public float HalfOver(float v)
    {
        float mid = Mid(v);
        return 0.5f * (HalfWide(mid + 1f, v, 4f) + HalfWide(mid - 1f, v, 4f));
    }

    public float BehindTheRim(Vector2 p)
    {
        var (u, v) = In(p);
        float top = TopAt(p);
        return Mathf.Abs(u - MidAt(v, top)) - HalfWide(u, v, top);
    }

    public const float Deep = 34f, Edge = 12f, Dip = 0.09f, SeaFalls = 0.2f, Narrowest = 7.6f, ChannelDeep = 21f, ReliefMost = 13f, StoneWide = 16f, CleftHalf = 4.6f, RavineHalf = 6.5f, BeachHalf = 21f, BeachIn = 34f, NoWall = 1e6f, Level = 38f, Talus = 0.7f, SunkIn = 6f, FromTheCut = 54f, FromTheWay = 185f, FromTheMouth = 120f, FootTo = 8f, WidestHalf = 1152f;

    public readonly int seed;
    public readonly float bearing, inside, high, longHalf, wideHalf, half, reach, bendDeep, beachAt, stoneAt, stoneHigh, side, grade, peak, landingBearing;
    public readonly Vector2 along, across, landing, top;
    public readonly Vector3 stone;
    public readonly StoneLayers layers;
    public readonly CutLine ravine, cleft;
    public readonly CutLine[] valleys;
    public readonly Stack[] stacks;
    public readonly Block[] blocks;
    public readonly Color tint;

    readonly Vector2 noiseAt;
    readonly float ravineTo, levelFrom, pinchSide;

    public readonly struct Stack
    {
        public readonly Vector2 at;
        public readonly float round, top;

        public Stack(Vector2 at, float round, float top) => (this.at, this.round, this.top) = (at, round, top);
    }

    public readonly struct Block
    {
        public readonly Vector3 at, size;
        public readonly float turn, tilt;

        public Block(Vector3 at, Vector3 size, float turn, float tilt) => (this.at, this.size, this.turn, this.tilt) = (at, size, turn, tilt);
    }

    float U(int k) => Seeded.Plan(seed, 4210 + k);

    public CutIsle(int seed, float bearing)
    {
        this.seed = seed;
        this.bearing = Mathf.Repeat(bearing, 180f);
        along = IslandShape.Compass(this.bearing);
        across = new Vector2(along.y, -along.x);
        noiseAt = new Vector2(U(1) * 900f, U(2) * 900f);
        high = Mathf.Lerp(270f, 350f, U(3));
        longHalf = Mathf.Lerp(430f, 590f, U(4));
        wideHalf = Mathf.Lerp(560f, 800f, U(5));
        side = across.x > 0f ? -1f : 1f;
        if (Mathf.Abs(across.x) < 0.25f) side = U(8) < 0.5f ? -1f : 1f;
        bendDeep = side * Mathf.Lerp(95f, 103f, U(6));
        float way = U(9) < 0.5f ? -1f : 1f;
        beachAt = -way * Mathf.Lerp(20f, 60f, U(10));
        stoneAt = beachAt + way * Mathf.Lerp(190f, 225f, U(11));
        reach = Mathf.Max(longHalf, wideHalf) * 1.22f;
        half = Mathf.Ceil((reach + 170f) / 8f) * 8f;
        inside = ReliefMost + half * 2f / 640f * 1.25f + 2f;
        layers = new StoneLayers(Page(U(12)), seed, 300f);
        tint = Color.Lerp(new Color(0.54f, 0.2f, 0.065f), new Color(0.58f, 0.35f, 0.125f), U(13));

        float from = Mid(beachAt) + side * BeachIn, turn = side * Mathf.Lerp(94f, 106f, U(14));
        Vector2 a = At(from, beachAt), b = At(Mid(beachAt) + turn, beachAt + way * 26f), c = At(Mid(stoneAt - way * 70f) + turn * 1.08f, stoneAt - way * 70f), d = At(Mid(stoneAt) + turn, stoneAt), e = At(Mid(stoneAt) + turn * 1.9f, stoneAt + way * 95f), f = At(Mid(stoneAt) + turn * 3.6f, stoneAt + way * 60f);
        ravine = CutLine.Rounded(3, a, b, c, d, e, f);
        ravineTo = Mathf.Max(TopAt(f), 90f) + 0.5f;
        levelFrom = ravine.Near(d).along;
        grade = (ravineTo - 3.6f) / (ravine.Length - 2f * Level);
        stoneHigh = RavineFloor(levelFrom);
        var stoneMid = At(MidAt(stoneAt, stoneHigh), stoneAt);
        cleft = new CutLine(d, stoneMid);
        pinchSide = side;
        stone = new Vector3(stoneMid.x, stoneHigh - 0.42f * StoneWide, stoneMid.y);
        top = f;

        int many = 2 + (U(15) < 0.55f ? 1 : 0);
        valleys = new CutLine[many];
        landingBearing = 90f + Mathf.Lerp(-22f, 22f, U(16));
        float lowEnd = this.bearing, offTheCut = Mathf.DeltaAngle(lowEnd, landingBearing);
        if (Mathf.Abs(offTheCut) < FromTheCut) landingBearing = lowEnd + (lowEnd < 90f ? FromTheCut : -FromTheCut);
        for (int k = 0; k < many; k++)
        {
            float to = k == 0 ? landingBearing : IslandShape.Bearing(across * (k == 1 ? side : -side) + along * ((U(20 + k) - 0.5f) * 2.2f)), deepIn = k == 0 ? 0.62f : Mathf.Lerp(0.36f, 0.5f, U(24 + k)), bends = 0.06f * (U(28 + k) - 0.5f) * 2f;
            valleys[k] = Bitten(to, deepIn, bends);
            for (int tried = 1; k > 0 && tried < 40 && !ClearOfTheWay(valleys[k]); tried++) valleys[k] = Bitten(to + (tried % 2 == 0 ? 6f : -6f) * (tried / 2), deepIn * (1f - 0.012f * tried), bends);
        }
        landing = LandingAt();
        stacks = StacksAt();
        blocks = BlocksAt();
        float most = 0f;
        for (float x = -reach; x <= reach; x += 24f)
            for (float z = -reach; z <= reach; z += 24f)
                if (Outline(new Vector2(x, z), high) > 0f) most = Mathf.Max(most, TopAt(new Vector2(x, z)));
        peak = most;
    }

    CutLine Bitten(float to, float deepIn, float bends)
    {
        var outer = IslandShape.Compass(to);
        float shore = ShoreAt(outer);
        var bent = new Vector2(-outer.y, outer.x) * (bends * shore);
        return new CutLine(outer * (shore * 1.14f), outer * (shore * 0.86f) + bent * 0.4f, outer * (shore * Mathf.Lerp(0.86f, 1f - deepIn, 0.5f)) + bent, outer * (shore * (1f - deepIn)));
    }

    bool ClearOfTheWay(CutLine valley)
    {
        for (float s = 0f; s <= valley.Length; s += 12f)
        {
            var p = valley.Along(s);
            var (u, v) = In(p);
            if (ravine.Near(p).off < FromTheWay || Mathf.Abs(u - Mid(v)) < FromTheMouth) return false;
        }
        return true;
    }

    static LayerPage Page(float share) => new()
    {
        name = "the cut's sandstone", rock = "sandstone", like = "the Noup of Noss, Kalbarri, Kicker Rock",
        thick = Mathf.Lerp(7f, 11f, share), uneven = 0.95f, dip = Dip, dipEast = -1f, dipNorth = 0f, swell = 0f,
        softLeast = 1f, softMost = 2.2f, softBack = 2.6f, softOneIn = 2.6f, runsOn = 0.7f, brow = 0f, turfToTheRim = true,
        breaks = LayerBreak.Buttresses, wide = 11f, standing = 1f, relief = 2.6f, stubs = 0f, proud = 1.5f,
        cleft = 1.6f, cleftDeep = 3f, geo = 4.6f, geoDeep = 6.5f,
        upright = 0.6f, ledge = 0.7f, climbs = 0f, nose = 3f, noseWide = 37f, gully = 0f, gullyWide = 0.13f, worn = 0f, notch = 1f,
        lineEvery = 0f, lineWide = 1f, lineDark = 0f, stripes = 0.3f, runs = 0.5f, threads = 0f, birds = 0.7f, plants = 0.5f,
        colour = new Vector3(0.36f, 0.215f, 0.125f), softColour = new Vector3(0.2f, 0.115f, 0.07f), own = 0.85f,
    };

    public float Lumps(float x, float y, float z, int salt) => PeakRock.Noise(x + noiseAt.x, y, z + noiseAt.y, 4210 + salt);

    public Vector2 At(float u, float v) => across * u + along * v;

    public (float u, float v) In(Vector2 p) => (Vector2.Dot(p, across), Vector2.Dot(p, along));

    public float Mid(float v)
    {
        float t = Mathf.Clamp(v / longHalf, -1.15f, 1.15f);
        return bendDeep * (1f - Mathf.Abs(t * t * t)) - 0.4f * bendDeep;
    }

    struct Void
    {
        public float floor, own;
        public int kind;
    }

    const int Most = 8, Shore = 0, Cut = 1, Way = 2, Side = 3, Valley = 4;

    int Voids(Vector2 p, Span<Void> into)
    {
        int n = 0;
        float off = Off(p);
        if (off < 110f) into[n++] = new Void { kind = Shore, floor = TalusAt(p, off), own = off };
        var (u, v) = In(p);
        if (Mathf.Abs(u - Mid(v)) < 120f) into[n++] = new Void { kind = Cut, floor = CutFloor(p), own = 0f };
        var (d, s) = ravine.Near(p);
        if (d < 110f) into[n++] = new Void { kind = Way, floor = RavineFloor(s), own = s };
        (d, _) = cleft.Near(p);
        if (d < 60f) into[n++] = new Void { kind = Side, floor = stoneHigh, own = d };
        for (int k = 0; k < valleys.Length; k++)
        {
            (d, s) = valleys[k].Near(Worn(p));
            if (d < 230f) into[n++] = new Void { kind = Valley + k, floor = ValleyFloor(k, s) + (k == 0 && s < 0.3f * valleys[0].Length ? 0f : 0.045f * d + 1.3f * Lumps(p.x / 17f, 0f, p.y / 17f, 22)), own = s };
        }
        return n;
    }

    float Wall(in Void o, Vector2 p, float y)
    {
        switch (o.kind)
        {
            case Shore: return Outline(p, y);
            case Cut: return CutWall(p, y);
            case Way: return ravine.Near(p).off - RavineWide(y, o.floor, o.own);
            case Side: return o.own - CleftHalf - 0.05f * Mathf.Max(0f, y - o.floor);
            default: return (valleys[o.kind - Valley].Near(Worn(p)).off - ValleyWide(o.kind - Valley, y, o.floor, o.own)) * 0.85f;
        }
    }

    float Least(in Void o, Vector2 p, float top)
    {
        float least = float.MaxValue;
        for (int k = 0; k <= 6; k++) least = Mathf.Min(least, Wall(o, p, Mathf.Lerp(Mathf.Min(o.floor, top) + 1f, top, k / 6f)));
        return least;
    }

    public float Ground(Vector2 p) => Ground(p, inside);

    public float Ground(Vector2 p, float inside)
    {
        Span<Void> voids = stackalloc Void[Most];
        int n = Voids(p, voids);
        for (int k = 1; k < n; k++)
            for (int j = k; j > 0 && voids[j].floor > voids[j - 1].floor; j--) (voids[j], voids[j - 1]) = (voids[j - 1], voids[j]);
        float ground = TopAt(p);
        for (int k = 0; k < n; k++)
            if (voids[k].floor < ground && Least(voids[k], p, ground) < inside) ground = voids[k].floor;
        return Mathf.Max(ground, -Deep);
    }

    float Under(Span<Void> voids, int n, int own, Vector2 p, float floor, float high, float inside)
    {
        float under = floor - high;
        if (under < -SunkIn) return under;
        if (under > SunkIn + 1f) return under - SunkIn;
        float least = NoWall;
        for (int k = 0; k < n; k++)
            if (k != own && voids[k].floor < floor - 3f) least = Mathf.Min(least, Least(voids[k], p, floor));
        return under - SunkIn * Smooth(inside + 4f, inside + 16f, least);
    }

    float Set(Vector3 p, int kind)
    {
        float share = kind == Way || kind == Side ? 0.3f : kind == Cut ? 0.85f : 1f;
        if (kind != Way && kind != Side) p.y = Mathf.Max(p.y, FootTo);
        var here = layers.At(p.x, p.y, p.z);
        var joint = layers.JointAt(here, p.x, p.z);
        return share * layers.StandsBack(here, joint, p.x, p.y, p.z, 0f);
    }

    public float Rock(Vector3 p) => Rock(p, inside);

    public float Rock(Vector3 p, float inside)
    {
        var flat = new Vector2(p.x, p.z);
        Span<Void> voids = stackalloc Void[Most];
        int n = Voids(flat, voids);
        float solid = Under(voids, n, -1, flat, TopAt(flat), p.y, inside);
        for (int k = 0; k < n && solid > -40f; k++)
        {
            float under = voids[k].floor - p.y, wall = Wall(voids[k], flat, p.y);
            if (wall > -4f && wall < ReliefMost + 4f && under < 4f) wall -= Set(p, voids[k].kind);
            if (wall < under) wall = Mathf.Max(wall, Under(voids, n, k, flat, voids[k].floor, p.y, inside));
            solid = Mathf.Min(solid, wall);
        }
        return Mathf.Max(Mathf.Max(solid, Wedged(p)), Mathf.Max(Standing(p), Fallen(p)));
    }

    public float Wedged(Vector3 p)
    {
        var q = p - stone;
        if (q.sqrMagnitude > 900f) return -14f;
        float u = q.x * across.x + q.z * across.y, v = q.x * along.x + q.z * along.y, tilt = 0.22f;
        float a = Mathf.Abs(u + tilt * q.y) / (0.62f * StoneWide), b = Mathf.Abs(v - 0.8f * tilt * q.y) / (0.5f * StoneWide), c = Mathf.Abs(q.y) / (0.42f * StoneWide);
        float round = Mathf.Pow(Mathf.Pow(a, 3.4f) + Mathf.Pow(b, 3.4f) + Mathf.Pow(c, 4.4f), 1f / 3.8f);
        float worn = q.y > 0.36f * StoneWide ? 0f : 0.7f * Lumps(p.x / 4f, p.y / 4f, p.z / 4f, 16) + 0.35f * Lumps(p.x / 1.7f, p.y / 1.7f, p.z / 1.7f, 17);
        return (1f - round) * 0.42f * StoneWide + worn;
    }

    public bool Bare(Vector2 p, float room)
    {
        if ((p - new Vector2(stone.x, stone.z)).magnitude < StoneWide) return true;
        float ground = Ground(p, inside);
        return Rock(new Vector3(p.x, ground + 1f, p.y)) > -room || Rock(new Vector3(p.x, ground + 4f, p.y)) > -room;
    }

    public float StandsOn(Vector2 p, float ground)
    {
        float from = ground + 1.5f;
        if (new Vector2(p.x - stone.x, p.y - stone.z).magnitude < 0.8f * StoneWide) from = stoneHigh + 3f;
        else
        {
            var (d, _) = cleft.Near(p);
            if (d < CleftHalf + 1f && Rock(new Vector3(p.x, stoneHigh + 2.5f, p.y)) < 0f) from = stoneHigh + 2.5f;
            else if (Rock(new Vector3(p.x, from, p.y)) > 0f) from = TopAt(p) + 3f;
        }
        for (float y = from; y > ground; y -= 0.5f)
        {
            if (Rock(new Vector3(p.x, y, p.y)) <= 0f) continue;
            float low = y, up = y + 0.5f;
            for (int k = 0; k < 6; k++)
            {
                float mid = 0.5f * (low + up);
                if (Rock(new Vector3(p.x, mid, p.y)) > 0f) low = mid;
                else up = mid;
            }
            return Mathf.Max(low, ground);
        }
        return ground;
    }

    Vector2 LandingAt()
    {
        var line = valleys[0];
        for (float s = 0f; s < line.Length; s += 1f)
            if (Ground(line.Along(s)) > 0.9f) return line.Along(s);
        return line.First;
    }

    public Vector2 BeachMiddle => At(Mid(beachAt) + side * 22f, beachAt);

    public bool SeenThrough(float from, float y)
    {
        float open = float.MaxValue, closed = float.MinValue;
        for (float v = -longHalf; v <= longHalf; v += 8f)
        {
            float mid = MidAt(v, y), lean = Mathf.Tan((from - bearing) * Mathf.Deg2Rad) * v;
            open = Mathf.Min(open, mid + HalfWide(mid + 1f, v, y) - lean);
            closed = Mathf.Max(closed, mid - HalfWide(mid - 1f, v, y) - lean);
        }
        return open > closed;
    }
}
