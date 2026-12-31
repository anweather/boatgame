using System.Collections.Generic;
using UnityEngine;

// An island on a stem (brief 420), a kind of the island maker's own, made from a seed: a land in the air, wooded, on one old pillar of rock, with the sea under its brim. Land is the sea's bed and the one bar of shingle; Rock is everything over it, more than nought inside, about in metres: the brim laid bed on bed, each jutting past the one below; a bay where part of it fell, and the blocks that fell; the pillar with its ribs and the notch the tide has eaten; a second pillar that nearly joins. In the pillar is the way up: a crack one brings a raft into, a shaft with a ledge winding round it, out into a hollow in the wood; and near that a hole through the land, straight over one's own raft. Metres from the pillar's middle, x east, y up from the sea, z north. LandPlan/StemCliffs skins it, StemPlaces says where it stands.
public enum StemKind { Bridge, One, Leaning, Crag }

public sealed partial class StemIsle
{
    public const float Deep = 34f, NoRock = -40f, Edge = 12f, EdgeOver = 150f, WidestHalf = 1120f, Beyond = 5000f, SecondSpread = 30f, LedgeWide = 3.7f, LedgeHigh = 4.6f, ShaftIn = 8.6f, CrackHalf = 4.1f, CrackHigh = 34f, CrackDeep = -4.2f, BridgeUnder = 11.5f, ShoreHigh = 1.3f, BowlWide = 46f, HoleWide = 9f, Bed = 11f, Spread = 46f, Turn = 2f * Mathf.PI;
    public const int Falls = 3, KindKey = 65;

    public struct Block
    {
        public Vector3 at, half;
        public Vector3 right, up, ahead;
        public float reach;
    }

    public struct Lip
    {
        public Vector3 at;
        public Vector2 outward;
        public float wide;
    }

    public readonly int seed;
    public readonly StemKind kind;
    public readonly float stem, brim, stretch, low, high, thick, half, reach, peak, crackBearing, biteBearing, biteWide, mouth, pitch, handed, startAngle, turns;
    public readonly Vector2 cap, bite, hole, second, tallest, tiltWay, ribWay;
    readonly float tilt;
    public readonly Vector2 long_, crackWay;
    public readonly List<Block> blocks = new();
    public readonly List<Lip> lips = new();
    public readonly List<Vector2> valleys = new();
    public readonly List<Vector3> way = new();
    public readonly List<Vector2> trail = new();
    public readonly float holeTop;
    readonly float beds, scarpHigh, pillar, gap;

    float U(int k) => Seeded.Plan(seed, k);

    public StemIsle(int seed)
    {
        this.seed = seed;
        kind = (StemKind)Mathf.Min(3, Mathf.FloorToInt(4f * U(KindKey)));
        stem = Mathf.Lerp(52f, 86f, U(1));
        brim = Mathf.Lerp(240f, 400f, U(2));
        stretch = Mathf.Lerp(1f, 1.75f, U(3) * U(3));
        low = Mathf.Lerp(62f, 108f, U(4));
        thick = Mathf.Lerp(32f, 58f, U(5));
        high = low + thick + (kind == StemKind.Leaning ? 14f : kind == StemKind.Crag ? Mathf.Lerp(120f, 165f, U(6)) : Mathf.Lerp(38f, 82f, U(6)));
        beds = U(7) * 40f;
        scarpHigh = kind == StemKind.Leaning ? 0f : kind == StemKind.Crag ? 9f : Mathf.Lerp(12f, 27f, U(22));
        pillar = kind == StemKind.Bridge ? Mathf.Lerp(3.4f, 4.6f, U(25)) : kind == StemKind.Leaning ? 0f : Mathf.Lerp(0.8f, 1.5f, U(25));
        gap = kind == StemKind.Bridge ? -14f : 2.6f;
        float turned = U(8) * 360f, side = U(9) < 0.5f ? -1f : 1f;
        long_ = IslandShape.Compass(turned);
        crackBearing = Mathf.Repeat(turned + side * Mathf.Lerp(60f, 110f, U(10)), 360f);
        biteBearing = Mathf.Repeat(crackBearing + side * Mathf.Lerp(72f, 128f, U(11)), 360f);
        crackWay = IslandShape.Compass(crackBearing);
        cap = IslandShape.Compass(biteBearing + 180f) * (Mathf.Lerp(0.2f, 0.42f, U(12)) * brim);
        biteWide = Mathf.Lerp(0.3f, 0.52f, U(13)) * brim;
        var biteWay = IslandShape.Compass(biteBearing);
        bite = biteWay * (EdgeAlong(biteWay) + Mathf.Lerp(-0.1f, 0.3f, U(14)) * biteWide);
        tilt = kind == StemKind.Leaning ? Mathf.Lerp(0.15f, 0.2f, U(19)) : Mathf.Lerp(0.03f, 0.085f, U(19));
        tiltWay = IslandShape.Compass(biteBearing + 180f + 90f * (U(20) - 0.5f));
        ribWay = IslandShape.Compass(crackBearing + side * Mathf.Lerp(150f, 210f, U(21)));
        bite = biteWay * Mathf.Max(bite.magnitude, stem + 62f + biteWide);
        tallest = cap + IslandShape.Compass(biteBearing + 180f + 150f * (U(15) - 0.5f)) * (Mathf.Lerp(0.1f, 0.55f, U(27)) * brim);
        second = IslandShape.Compass(crackBearing - side * Mathf.Lerp(48f, 85f, U(16))) * (stem + Mathf.Lerp(62f, 88f, U(17)));
        if (kind == StemKind.Bridge)
        {
            var over = IslandShape.Compass(biteBearing + 180f);
            float off = stem + 60f;
            while (off < 1.6f * brim && Inside(over * (off + 80f)) > 0f) off += 5f;
            second = over * off;
        }
        float out1 = stem + Mathf.Lerp(38f, 100f, U(18) * U(18));
        while (out1 > stem + 38f && Inside(crackWay * out1) < 45f) out1 -= 4f;
        hole = crackWay * out1;
        handed = side;
        reach = Reach();
        half = Mathf.Ceil((reach + EdgeOver) / 8f) * 8f;
        for (int k = 0; k < Falls; k++) AddLip(k);
        mouth = low + thick + 14f;
        startAngle = Mathf.Atan2(-crackWay.y, -crackWay.x);
        turns = Mathf.Round((mouth - ShoreHigh) / 34f * 2f) / 2f;
        pitch = (mouth - ShoreHigh) / turns;
        holeTop = Top(hole + crackWay * (HoleWide * 2.4f));
        peak = Peak();
        Fall();
        Ways();
    }

    float N(float x, float y, float z, int salt) => PeakRock.Noise(x + seed % 977 * 3.7f, y, z - seed % 613 * 1.9f, salt);

    static float Joined(float a, float b, float over)
    {
        float t = Mathf.Max(over - Mathf.Abs(a - b), 0f) / over;
        return Mathf.Max(a, b) + t * t * over * 0.25f;
    }

    static float Cut(float a, float b, float over) => -Joined(-a, -b, over);

    static float Bump(float x) => Mathf.Exp(-x * x);

    float Round(Vector2 way) => brim * (1f + 0.2f * N(way.x * 1.7f, 0f, way.y * 1.7f, 301) + 0.13f * N(way.x * 4.1f, 2f, way.y * 4.1f, 302) + 0.03f * N(way.x * 10f, 3f, way.y * 10f, 303));

    float EdgeAlong(Vector2 way)
    {
        float off = brim * 2.4f;
        while (off > stem && Whole(way * off) < 0f) off -= 4f;
        return off;
    }

    float Whole(Vector2 q)
    {
        var to = q - cap;
        float along = Vector2.Dot(to, long_) / stretch, across = (to.x * long_.y - to.y * long_.x) * Mathf.Sqrt(stretch), far = Mathf.Sqrt(along * along + across * across);
        if (far < 1f) return brim;
        return (Round(new Vector2(along / far, across / far)) - far) * 0.92f;
    }

    public float Inside(Vector2 q)
    {
        float whole = Whole(q), off = (q - bite).magnitude;
        if (off > biteWide * 1.6f) return whole;
        var way = off > 0.1f ? (q - bite) / off : Vector2.up;
        return Cut(whole, off - biteWide * (1f + 0.16f * N(way.x * 2.3f, 5f, way.y * 2.3f, 304) + 0.07f * N(way.x * 7f, 6f, way.y * 7f, 305)), 30f);
    }

    float Reach()
    {
        float most = 0f;
        for (int k = 0; k < 180; k++) most = Mathf.Max(most, EdgeAlong(IslandShape.Compass(2f * k)));
        return most + 10f;
    }

    void AddLip(int k)
    {
        float from = biteBearing + 180f + (k - 1) * Mathf.Lerp(66f, 88f, U(30 + k)) + 24f * (U(40 + k) - 0.5f);
        var out_ = IslandShape.Compass(from);
        float off = reach + 6f;
        while (off > stem && Inside(out_ * off) < 1f) off -= 1f;
        lips.Add(new Lip { at = new Vector3(out_.x * off, 0f, out_.y * off), outward = out_, wide = Mathf.Lerp(5f, 13f, U(50 + k)) });
        valleys.Add(out_ * off);
        var l = lips[k];
        l.at.y = Top(out_ * (off - 3f));
        lips[k] = l;
    }

    public float Top(Vector2 q)
    {
        float inside = Inside(q), t = Mathf.Clamp01(inside / (0.55f * brim)), climbs = 1f - (1f - t) * (1f - t), toward = (q - tallest).magnitude / (0.62f * brim);
        float scarp = N(q.x / 150f, 7f, q.y / 150f, 343) + 0.35f * N(q.x / 38f, 8f, q.y / 38f, 344) + 1.35f * (1f - toward) - 0.4f, up = Mathf.SmoothStep(0f, 1f, scarp / 0.09f) * Mathf.Clamp01((inside - 14f) / 20f) * Mathf.SmoothStep(0f, 1f, (q.magnitude - hole.magnitude - 24f) / 26f);
        float top = Tilted(q) + scarpHigh * up + low + thick + 0.16f * (high - low - thick) * climbs + (high - low - thick) * Bump(kind == StemKind.Crag ? toward * 2.1f : toward) * climbs * 1.05f;
        if (kind == StemKind.Crag) top += 26f * Bump(toward * 1.7f) * Mathf.Abs(N(q.x / 60f, 11f, q.y / 60f, 349)) + 11f * Bump(toward * 1.7f) * N(q.x / 19f, 12f, q.y / 19f, 350);
        top += t * (13f * N(q.x / 95f, 0f, q.y / 95f, 306) + 5f * N(q.x / 34f, 1f, q.y / 34f, 307)) - 5f * (1f - Mathf.Clamp01(inside / 22f)) + 1.1f * N(q.x / 9f, 2f, q.y / 9f, 308);
        top -= Valley(q);
        float bowl = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.42f, 1.5f, q.magnitude / BowlWide));
        if (bowl < 1f) top = Mathf.Lerp(low + thick + 14f + 0.05f * Mathf.Max(0f, q.magnitude - 14f) + 0.35f * N(q.x / 8f, 2f, q.y / 8f, 308) * Mathf.Clamp01((q.magnitude - 14f) / 8f), top, bowl);
        float by = (q - hole).magnitude;
        if (by < 60f && holeTop > 0f) top = Mathf.Lerp(holeTop + 0.3f * N(q.x / 7f, 2f, q.y / 7f, 308), top, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(20f, 60f, by)));
        return top;
    }

    float Valley(Vector2 q)
    {
        float deep = 0f;
        for (int k = 0; k < valleys.Count; k++)
        {
            var v = valleys[k];
            float m = v.magnitude, down = Mathf.Clamp(Vector2.Dot(q, v) / m, 0f, m + 20f), aside = Mathf.Abs((q.x * v.y - q.y * v.x) / m + 14f * N(down / 60f, k, 0f, 309));
            float much = Mathf.Clamp01((down / m - 0.3f) / 0.4f), wide = Mathf.Lerp(40f, 13f, down / m);
            deep += much * (6f + 6f * down / m) * Bump(aside / wide);
        }
        return deep;
    }

    float Peak()
    {
        float most = 0f;
        for (float x = -reach; x <= reach; x += 12f)
            for (float z = -reach; z <= reach; z += 12f)
                if (Inside(new Vector2(x, z)) > 0f) most = Mathf.Max(most, Top(new Vector2(x, z)));
        return most;
    }

    float Stem(Vector2 way, float y)
    {
        float ribs = Mathf.Abs(N(way.x * 2.6f, y / 170f, way.y * 2.6f, 310)), flutes = Mathf.Abs(N(way.x * 7.5f, y / 120f, way.y * 7.5f, 311));
        float notch = 8.5f * Bump((y - 1.6f) / 3.3f), foot = 9f * Mathf.Clamp01((-1.5f - y) / 4f);
        return stem + 15f * (ribs - 0.3f) * Mathf.Clamp01(1.25f - y / 90f) + 6f * (flutes - 0.3f) - notch + foot;
    }

    float SecondStem(Vector2 way, float y) => 9f * pillar + 9f * (Mathf.Abs(N(way.x * 2.2f, y / 120f, way.y * 2.2f, 351)) - 0.3f) - 6f * Bump((y - 1.6f) / 3.3f);

    float Bedded(Vector2 q, float y, out float edge, out float juts)
    {
        float level = (y + beds + 0.03f * Vector2.Dot(q, long_) + 2.2f * N(q.x / 130f, 0f, q.y / 130f, 312)) / Bed, k = Mathf.Floor(level), up = level - k;
        edge = Mathf.Min(up, 1f - up) * Bed;
        float risen = up < 0.5f ? Mathf.Lerp(0f, 0.5f, Mathf.SmoothStep(0f, 1f, up / 0.16f)) : Mathf.Lerp(0.5f, 1f, Mathf.SmoothStep(0f, 1f, (up - 0.84f) / 0.16f));
        juts = 4.2f * (Unit(k + 77f) - 0.5f) + 3.4f * N(q.x / 47f, k * 7.3f, q.y / 47f, 313);
        float thin = level * 2.6f, own = Mathf.Floor(thin);
        juts += 1.5f * N(q.x / 17f, own * 5.1f, q.y / 17f, 314) - 2.2f * Mathf.Clamp01(1f - 6f * Mathf.Abs(N(q.x / 26f, k * 3f, q.y / 26f, 315)));
        return y + (risen - up) * Bed * 0.9f;
    }

    float Unit(float k) => Seeded.Unit(seed, (int)k + 500, 316);

    public float Under(Vector2 q)
    {
        float r = q.magnitude, inside = Inside(q);
        float beside = kind == StemKind.Bridge ? 1f - Mathf.Exp(-Mathf.Max(0f, (q - second).magnitude - 9f * pillar) / SecondSpread) : 1f;
        return Roof(q, inside) * beside * (1f - Mathf.Exp(-Mathf.Max(0f, r - stem) / SpreadTo(r > 0.5f ? q / r : Vector2.up)));
    }

    float Roof(Vector2 q, float inside)
    {
        float slab = 2.4f * N(q.x / 120f, 0f, q.y / 120f, 317) + 0.5f, whole = Mathf.Floor(slab), broken = whole + Mathf.SmoothStep(0f, 1f, (slab - whole - 0.42f) / 0.16f);
        return Mathf.Max(low + Tilted(q) + Mathf.Min(10f * broken + 9f * Mathf.Clamp01(1f - inside / 60f), thick - 17f - Valley(q)), 0.42f * low);
    }

    float SpreadTo(Vector2 way) => Spread * (0.95f + 0.75f * N(way.x * 1.35f, 4f, way.y * 1.35f, 342) + 0.75f * Bump(Mathf.Acos(Mathf.Clamp(Vector2.Dot(way, ribWay), -1f, 1f)) / 0.38f));

    float Tilted(Vector2 q) => tilt * Vector2.Dot(q, tiltWay) * Mathf.SmoothStep(0f, 1f, (q.magnitude - 60f) / 90f);

    float Plain(Vector3 p, bool farther)
    {
        var q = new Vector2(p.x, p.z);
        float r = q.magnitude;
        if (p.y > peak + 12f && peak > 0f) return -(p.y - peak);
        var way = r > 0.5f ? q / r : Vector2.up;
        float level = Bedded(q, p.y, out float edge, out float juts);
        if (farther) (level, juts) = (p.y, 0f);
        float inside = r > reach + 30f ? reach - r : Inside(q), roof = Roof(q, inside), spread = SpreadTo(way);
        float body = Stem(way, p.y) + juts * 0.75f + (level >= roof - 0.01f ? Beyond : -spread * Mathf.Log(1f - Mathf.Max(level, 0f) / roof)) - r;
        float over = level - roof * (1f - Mathf.Exp(-Mathf.Max(0f, r - stem) / spread)) + 0.4f * juts;
        if (!farther && r > stem + 8f && over > -1f && over < 14f) over -= Gone(p) * Mathf.Clamp01((r - stem - 8f) / 20f);
        float under = Mathf.Abs(body) < Mathf.Abs(over) || p.y < 2f || r < stem ? body : over;
        if (kind == StemKind.Bridge)
        {
            var from = q - second;
            float away = from.magnitude, wide = SecondStem(away > 0.5f ? from / away : Vector2.up, p.y) + 0.75f * juts;
            float beside = wide + (level >= roof - 0.01f ? Beyond : -SecondSpread * Mathf.Log(1f - Mathf.Max(level, 0f) / roof)) - away, above = level - roof * (1f - Mathf.Exp(-Mathf.Max(0f, away - wide) / SecondSpread)) + 0.4f * juts;
            under = Mathf.Max(under, Mathf.Abs(beside) < Mathf.Abs(above) || p.y < 2f || away < wide ? beside : above);
        }
        float rim = p.y > low * 0.3f ? inside + 1.5f * juts + 4f - 0.16f * Mathf.Max(0f, low + thick + Tilted(q) - p.y) : under;
        float top = inside > -30f || p.y > low ? (Top(q) - p.y) * 0.93f : 40f;
        float all = Mathf.Min(Mathf.Min(under, top), Mathf.Min(rim, 1e3f));
        all += 0.7f * N(p.x / 6f, p.y / 5f, p.z / 6f, 318) * Mathf.Clamp01(top / 3f);
        float most = 3.1f + 2f * edge;
        return !farther && Mathf.Abs(all) > most && Mathf.Abs(all) < 30f ? Mathf.Sign(all) * most : all;
    }

    float Gone(Vector3 p)
    {
        float a = Vector2.Dot(new Vector2(p.x, p.z), long_), b = p.x * long_.y - p.z * long_.x;
        float gone = 0f, wide = 31f, deep = 4.6f;
        for (int size = 0; size < 3; size++)
        {
            float u = a / wide + 0.35f * N(b / (wide * 2.1f), size, 0f, 345), row = Mathf.Floor(u), v = b / (wide * 0.72f) + 0.5f * Unit(row + 13f * size) + 0.3f * N(a / (wide * 1.7f), size, 3f, 346), along = Mathf.Floor(v);
            float joint = Mathf.Min(Mathf.Min(u - row, 1f - u + row) * wide, Mathf.Min(v - along, 1f - v + along) * wide * 0.72f), fell = Seeded.Unit(seed % 9973 + size, (int)row * 131 + (int)along, 347);
            gone += deep * (fell > 0.45f ? (fell - 0.45f) * 1.8f : 0f) + 0.5f * deep * Mathf.Clamp01(1f - joint / 0.9f);
            (wide, deep) = (wide * 0.38f, deep * 0.42f);
        }
        return gone;
    }

    public float BedTone(Vector3 p)
    {
        var q = new Vector2(p.x, p.z);
        float level = (p.y + beds + 0.03f * Vector2.Dot(q, long_) + 2.2f * N(q.x / 130f, 0f, q.y / 130f, 312)) / Bed, thin = level * 2.6f;
        return 0.6f * Unit(Mathf.Floor(level) + 31f) + 0.4f * Unit(Mathf.Floor(thin) + 431f);
    }

    float Pillar(Vector3 p)
    {
        var to = new Vector2(p.x, p.z) - second;
        float r = to.magnitude;
        if (pillar <= 0f || kind == StemKind.Bridge) return NoRock;
        if (r > 34f + 30f * pillar) return 26f * pillar + 4f - r;
        var way = r > 0.5f ? to / r : Vector2.up;
        float bend = 3f * N(p.y / 30f, 0f, 1f, 319), waist = low * 0.62f;
        float round = pillar * (6f + 5f * Mathf.Abs(N(way.x * 2f, p.y / 60f, way.y * 2f, 320))) + bend * 0.3f - 3f * Bump((p.y - 1.6f) / 3f) + 0.9f * N(way.x * 3f, Mathf.Floor(p.y / 4f) * 3.1f, way.y * 3f, 321);
        float stands = round + 11f * pillar * Mathf.Pow(Mathf.Clamp01(1f - p.y / waist), 1.6f) - r, hangs = Mathf.Min(round * 0.8f + 26f * pillar * Mathf.Pow(Mathf.Clamp01((p.y - waist) / (low - waist)), 1.9f) - r, low + 0.5f * thick - p.y);
        return Mathf.Max(Cut(stands, waist - gap - p.y + 1.5f * way.x, 5f), Cut(hangs, p.y - waist - gap, 5f));
    }

    void Fall()
    {
        var out_ = IslandShape.Compass(biteBearing);
        var aside = new Vector2(-out_.y, out_.x);
        const int many = 24;
        for (int k = 0; k < many; k++)
        {
            float big = Mathf.Lerp(4.5f, 21f, Mathf.Pow(U(100 + k), 2.2f)) * (k < 2 ? 1.6f : 1f), far = stem + 26f + (bite.magnitude + 0.25f * biteWide - stem - 26f) * Mathf.Sqrt(U(130 + k)), off = (U(160 + k) - 0.5f) * 1.7f * biteWide;
            var at = out_ * far + aside * off;
            var turn = Quaternion.Euler(28f * (U(190 + k) - 0.5f), 360f * U(220 + k), 30f * (U(250 + k) - 0.5f));
            var half_ = new Vector3(big, big * Mathf.Lerp(0.45f, 0.8f, U(280 + k)), big * Mathf.Lerp(0.6f, 1f, U(310 + k)));
            blocks.Add(new Block { at = new Vector3(at.x, Mathf.Max(Land(at) + half_.y * 0.7f, half_.y * Mathf.Lerp(-0.5f, 0.35f, U(340 + k))), at.y), half = half_, right = turn * Vector3.right, up = turn * Vector3.up, ahead = turn * Vector3.forward, reach = half_.magnitude + 4f });
        }
        var along = (Bar - crackWay * (stem + 8f)).normalized;
        Stone(Bar + along * 15f + crackWay * 4f, 4.6f, 400);
        Stone(Bar + along * 6f + crackWay * 7f, 0.95f, 404);
    }

    void Stone(Vector2 at, float big, int k)
    {
        var turn = Quaternion.Euler(18f * (U(k) - 0.5f), 360f * U(k + 1), 14f * (U(k + 2) - 0.5f));
        var half_ = new Vector3(big, big * 0.8f, big * 0.9f);
        blocks.Add(new Block { at = new Vector3(at.x, Land(at) + half_.y * 0.7f, at.y), half = half_, right = turn * Vector3.right, up = turn * Vector3.up, ahead = turn * Vector3.forward, reach = half_.magnitude + 4f });
    }

    float Fallen(Vector3 p)
    {
        float most = NoRock;
        foreach (var b in blocks)
        {
            var to = p - b.at;
            if (to.sqrMagnitude > b.reach * b.reach)
            {
                most = Mathf.Max(most, b.reach - 4f - to.magnitude);
                continue;
            }
            float x = b.half.x - Mathf.Abs(Vector3.Dot(to, b.right)), y = b.half.y - Mathf.Abs(Vector3.Dot(to, b.up)), z = b.half.z - Mathf.Abs(Vector3.Dot(to, b.ahead));
            most = Mathf.Max(most, Cut(Cut(x, z, 3f), y, 2f) + 0.9f * N(p.x / 7f, p.y / 4f, p.z / 7f, 333) - 0.7f * Mathf.Clamp01(1f - 5f * Mathf.Abs(N(p.x / 11f, p.y / 9f, p.z / 11f, 334))));
        }
        return most;
    }

    public float Rock(Vector3 p) => Rock(p, false);

    public float Rock(Vector3 p, bool farther)
    {
        float rock = Mathf.Max(Mathf.Max(Plain(p, farther), Pillar(p)), Fallen(p));
        return Mathf.Min(rock, -Mathf.Max(Shaft(p), Hole(p)));
    }

    public Vector2 Bar => (crackWay * (stem + 8f)) + new Vector2(-crackWay.y, crackWay.x) * (handed * 33f);

    public float Land(Vector2 p)
    {
        float r = p.magnitude, bed = -6.5f - Mathf.Max(0f, r - stem - 70f) * 0.055f + 1.3f * N(p.x / 45f, 0f, p.y / 45f, 335);
        bed = Mathf.Max(bed, -Deep);
        float off = (p - Bar).magnitude + 3.5f * N(p.x / 14f, 1f, p.y / 14f, 336);
        return Mathf.Max(bed, (22f - off) * 0.12f);
    }

    public float FromLand(Vector2 p) => Mathf.Max(stem - p.magnitude, 21f - (p - Bar).magnitude);

    public float FloorAt(Vector2 q, float from, float least = -6f)
    {
        float y = from;
        while (y > least && Rock(new Vector3(q.x, y, q.y)) <= 0f) y -= 0.5f;
        if (y <= least) return least;
        float lo = y, hi = y + 0.5f;
        for (int k = 0; k < 7; k++)
        {
            float m = 0.5f * (lo + hi);
            if (Rock(new Vector3(q.x, m, q.y)) > 0f) lo = m;
            else hi = m;
        }
        return lo;
    }

    public bool Over(Vector2 q) => Inside(q) > 0f;

    public bool Open(Vector2 q, float round) => q.magnitude < ShaftIn + LedgeWide + round || (q - hole).magnitude < HoleWide + 8f + round;
}
