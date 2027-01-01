using System.Collections.Generic;
using UnityEngine;
using static CastleShape;

// The dam itself (701): courses of great fitted blocks, each set back from the one below, so the dry face is a steep stair of ledges; the crest one walks along with its kerbs; the stair hung on the face; the two mouths of the sluice; the places mended since in small red stone and in timber; and where it weeps.
public sealed class DamWall
{
    public readonly CastleShape face = new(), crest = new(), stair = new(), lakeside = new();
    public readonly List<(Vector3 at, float wet, float s)> ledges = new();
    public readonly List<(float s, float high, float wide)> seeps = new() { (-19f, 25f, 2.2f), (-7.5f, 22f, 1.6f), (12.5f, 27f, 2.6f), (18f, 19f, 2f), (0.4f, 15f, 1.8f), (4.5f, 17f, 4.2f), (-25f, 29f, 1.5f), (8.5f, 11f, 2f) };
    public readonly List<Vector3> treads = new();
    static readonly Color Pale = new(0.58f, 0.535f, 0.455f), Grey = new(0.43f, 0.42f, 0.385f), Red = new(0.56f, 0.38f, 0.29f), Dark = new(0.10f, 0.095f, 0.085f);
    public static readonly Color Beams = Color.Lerp(CastleColours.Cedar, CastleColours.Granite, 0.42f) * 0.70f;
    readonly DamLand land;
    int turn;

    float U(float a, float b) => Mathf.Lerp(a, b, Seeded.Unit(DamSite.Seed, 31, turn++));

    public DamWall(DamLand land)
    {
        this.land = land;
        Face();
        Mouths();
        Lakeside();
        Crest();
        Stair();
        Shored();
        Weep(face);
        Weep(stair);
    }

    void Weep(CastleShape shape)
    {
        for (int k = 0; k < shape.at.Count; k++)
        {
            if (shape.stuff[k] != CastleIsleStuff.Block) continue;
            var p = shape.at[k];
            float wet = Wet(DamSite.On(new Vector2(p.x, p.z)).s, p.y);
            var c = shape.colour[k];
            shape.colour[k] = Color.Lerp(c, new Color(c.r * 0.52f, c.g * 0.585f, c.b * 0.46f), wet);
        }
    }

    public float Wet(float s, float y)
    {
        float wet = 0f;
        foreach (var w in seeps)
            if (y < w.high + 0.6f) wet = Mathf.Max(wet, Mathf.Clamp01(1.35f - Mathf.Abs(s - w.s + 0.7f * Mathf.Sin(y * 0.6f + w.s)) / (w.wide * (0.6f + 0.05f * (w.high - y)))) * Mathf.Clamp01((w.high + 0.6f - y) * 0.8f));
        return Mathf.Max(wet, 0.75f * Mathf.Clamp01((9.5f - y) / 3f));
    }

    static bool Spilled(float s, float y) => Mathf.Abs(s - DamSite.SpillAt) < DamSite.SpillHalf + 0.4f && y > DamSite.SpillSill - 0.6f;

    static bool Mouthed(float s, float y, float more = 0f) => y > DamSite.MouthSill - more && y < DamSite.MouthSill + DamSite.MouthHigh + 0.3f + more && Mathf.Abs(Mathf.Abs(s - DamSite.GateAt) - DamSite.MouthApart) < DamSite.MouthHalf + more;

    static bool Mended(float s, float y) => new Vector2((s - 15f) / 6.5f, (y - 23.5f) / 3.6f).magnitude + 0.25f * (DamNoise.Of(s * 0.8f, y * 0.8f, 40) - 0.5f) < 1f;

    readonly List<(float from, float to, float up)> proud = new(), next = new();

    void Face()
    {
        float y = 2.4f;
        while (y < DamSite.CrestHigh - 0.45f)
        {
            float tall = Mathf.Min(U(0.62f, 1.12f) + 0.5f * Mathf.Clamp01((16f - y) / 12f) * U(0f, 1f), DamSite.CrestHigh - 0.35f - y);
            if (tall < 0.6f) tall = DamSite.CrestHigh - 0.35f - y + 0.001f;
            bool last = y + tall > DamSite.CrestHigh - 0.5f;
            float s = -DamSite.HalfLong - U(0f, 2f);
            while (s < DamSite.HalfLong) s += Laid(s, y, tall, last);
            Firm(y - 0.4f, y + tall, DamSite.Face(y));
            Core(y, y + tall, DamSite.Face(y) + 0.24f);
            proud.Clear();
            proud.AddRange(next);
            next.Clear();
            y += tall;
        }
    }

    void Core(float low, float high, float off)
    {
        const float Each = 2.7f;
        face.firm = false;
        for (float s = -DamSite.HalfLong; s < DamSite.HalfLong; s += Each)
        {
            float mid = s + Each * 0.5f, half = (low + high) * 0.5f;
            if (Spilled(mid, half) || Mouthed(mid, half, Each * 0.5f)) continue;
            Put(face, mid);
            face.Quad(V(-Each * 0.5f, low, off), V(Each * 0.5f, low, off), V(Each * 0.5f, high, off), V(-Each * 0.5f, high, off), CastleIsleStuff.Earth, Dark * 1.6f, Vector3.back);
        }
        face.firm = true;
    }

    float Long(float half) => U(0f, 1f) switch
    {
        < 0.26f => U(0.50f, 0.85f),
        < 0.80f => U(1.0f, 1.9f),
        _ => U(2.0f, 3.1f),
    } + 0.4f * Mathf.Clamp01((14f - half) / 8f);

    float Laid(float s, float y, float tall, bool last)
    {
        float half = y + tall * 0.5f, wide = Long(half), off = DamSite.Face(y), beyond = DamSite.Face(y + tall), from = y;
        bool mended = Mended(s + wide * 0.5f, half);
        if (mended) wide = U(0.5f, 0.85f);
        else if (Mended(s + wide, half)) wide = Mathf.Max(0.7f, wide * 0.5f);
        foreach (var p in proud)
            if (s >= p.from - 0.01f && s < p.to - 0.05f) (wide, from) = (p.to - s, y + p.up);
            else if (p.from > s && p.from < s + wide) wide = p.from - s;
        float mid = s + wide * 0.5f, high = y + tall;
        var front = DamSite.At(mid, off);
        if (land.Height(front) >= y + tall + 2.6f || Spilled(mid, half) || Mouthed(mid, half, -0.1f)) return wide;
        if (Mended(mid, half)) Patched(mid, wide, from, high - from, off);
        else
        {
            if (!last && from == y && wide is > 0.9f and < 2.2f && U(0f, 1f) < 0.17f)
            {
                float up = U(0.20f, 0.40f);
                next.Add((s, s + wide, up));
                high += up;
            }
            Stones(mid, wide, from, high - from, off, beyond + 0.35f);
        }
        ledges.Add((new Vector3(front.x, high, front.y) + Out(mid) * -((beyond - off) * 0.55f), Wet(mid, y + tall), mid));
        return wide;
    }

    Color Own() => Color.Lerp(Grey, Pale, U(0f, 1f)) * (U(0f, 1f) < 0.12f ? U(0.62f, 0.78f) : U(0.84f, 1.12f));

    void Stones(float mid, float wide, float y, float tall, float front, float back)
    {
        float how = U(0f, 1f);
        if (how < 0.13f && tall > 0.6f)
        {
            float cut = tall * U(0.36f, 0.62f), across = U(-0.22f, 0.22f) * wide;
            Worn(mid, wide, y, cut, front, back);
            Worn(mid - wide * 0.25f + across * 0.5f, wide * 0.5f + across, y + cut, tall - cut, front, back);
            Worn(mid + wide * 0.25f + across * 0.5f, wide * 0.5f - across, y + cut, tall - cut, front, back);
        }
        else Worn(mid, wide, y, tall, front, back);
    }

    void Worn(float mid, float wide, float y, float tall, float front, float back)
    {
        chip = U(0f, 1f) < 0.22f ? (int)U(0f, 3.99f) : -1;
        gone = U(0.07f, 0.20f) * Mathf.Min(1f, wide);
        Block(face, mid, wide, y, tall, front - U(0f, 0.12f) + (U(0f, 1f) < 0.07f ? 0.12f : 0f), back, Own(), Mathf.Min(U(0.035f, 0.11f), tall * 0.2f));
        chip = -1;
    }

    int chip = -1;
    float gone;

    Vector3 Chipped(int corner, Vector3 p, float side, float deeper)
    {
        if (corner != chip) return p;
        return p + V(corner is 0 or 3 ? gone : -gone, corner < 2 ? gone * 0.6f : -gone * 0.6f, -side * gone * deeper);
    }

    void Patched(float mid, float wide, float y, float tall, float off)
    {
        int rows = Mathf.Max(2, Mathf.RoundToInt(tall / 0.36f));
        for (int r = 0; r < rows; r++) Block(face, mid, wide, y + tall * r / rows, tall / rows, off + U(0f, 0.05f), off + 1.1f, Color.Lerp(Red, Pale, U(0f, 0.35f)) * U(0.82f, 1.08f), 0.02f);
    }

    static Vector3 Out(float s) => new(-Mathf.Sin(s / DamSite.Bow), 0f, -Mathf.Cos(s / DamSite.Bow));

    void Firm(float low, float high, float off)
    {
        const float Each = 2.7f;
        for (float s = -DamSite.HalfLong; s < DamSite.HalfLong; s += Each)
        {
            if (Spilled(s + Each * 0.5f, high - 0.05f)) continue;
            Put(face, s + Each * 0.5f);
            face.Solid(-Each * 0.5f - 0.05f, Each * 0.5f + 0.05f, low, high, off, DamSite.LakeFace(high) - 0.1f);
        }
    }

    static void Put(CastleShape to, float s)
    {
        var c = DamSite.At(s, 0f);
        to.Frame(new Vector3(c.x, 0f, c.y), DamSite.Degrees(s));
    }

    void Block(CastleShape to, float s, float wide, float y, float tall, float front, float back, Color c, float round, bool faceLake = false)
    {
        Put(to, s);
        float side = faceLake ? 1f : -1f, w = wide * 0.5f * (DamSite.Bow + front) / DamSite.Bow - 0.012f;
        var own = c;
        own.a = 1f;
        const CastleIsleStuff stuff = CastleIsleStuff.Block;
        float z = front, z1 = front - side * round;
        Vector3 J() => V(U(-0.025f, 0.025f), U(-0.02f, 0.02f), U(-0.03f, 0.03f));
        Vector3 a = V(-w + round, y + round, z) + J(), b = V(w - round, y + round, z) + J(), d = V(w - round, y + tall - round, z) + J(), e = V(-w + round, y + tall - round, z) + J();
        (a, b, d, e) = (Chipped(0, a, side, 0.25f), Chipped(1, b, side, 0.25f), Chipped(2, d, side, 0.25f), Chipped(3, e, side, 0.25f));
        Vector3 a1 = V(-w, y + 0.008f, z1), b1 = V(w, y + 0.008f, z1), d1 = V(w, y + tall - 0.008f, z1), e1 = V(-w, y + tall - 0.008f, z1), look = V(0f, 0f, side);
        (a1, b1, d1, e1) = (Chipped(0, a1, side, 1f), Chipped(1, b1, side, 1f), Chipped(2, d1, side, 1f), Chipped(3, e1, side, 1f));
        to.Quad(a, b, d, e, stuff, own, look);
        to.Quad(e, d, d1, e1, stuff, own * 1.06f, look + Vector3.up);
        to.Quad(a, b, b1, a1, stuff, own * 0.72f, look + Vector3.down);
        to.Quad(b, d, d1, b1, stuff, own * 0.86f, look + Vector3.right);
        to.Quad(a, e, e1, a1, stuff, own * 0.86f, look + Vector3.left);
        to.Quad(e1, d1, V(w, y + tall - 0.008f, back), V(-w, y + tall - 0.008f, back), stuff, own * 0.96f, Vector3.up);
        float deep = z1 - side * 0.35f;
        to.Quad(b1, d1, V(w, y + tall, deep), V(w, y, deep), stuff, own * 0.4f, Vector3.right);
        to.Quad(a1, e1, V(-w, y + tall, deep), V(-w, y, deep), stuff, own * 0.4f, Vector3.left);
    }

    void Mouths()
    {
        foreach (int which in new[] { -1, 1 })
        {
            float s = DamSite.GateAt + which * DamSite.MouthApart, y = DamSite.MouthSill, half = DamSite.MouthHalf, off = DamSite.Face(y), top = y + DamSite.MouthHigh;
            Put(face, s);
            face.Room(-half - 0.6f, half + 0.6f, y - 0.2f, top + 0.6f, off + 0.35f, 1f, 0.10f);
            face.firm = false;
            face.Quad(V(-half, y, off - 0.3f), V(half, y, off - 0.3f), V(half, y, 0f), V(-half, y, 0f), CastleIsleStuff.Moss, Dark * 2.2f, Vector3.up);
            face.Quad(V(-half, y, off), V(-half, y, 0f), V(-half, top, 0f), V(-half, top, off + 1f), CastleIsleStuff.Moss, Dark * 2f, Vector3.right);
            face.Quad(V(half, y, off), V(half, y, 0f), V(half, top, 0f), V(half, top, off + 1f), CastleIsleStuff.Moss, Dark * 2f, Vector3.left);
            face.Quad(V(-half, top, off + 1f), V(half, top, off + 1f), V(half, top, 0f), V(-half, top, 0f), CastleIsleStuff.Moss, Dark, Vector3.down);
            face.Quad(V(-half, y, -1.2f), V(half, y, -1.2f), V(half, top, -1.2f), V(-half, top, -1.2f), CastleIsleStuff.Wood, Dark * 0.8f, Vector3.back);
            face.Box(-half - 0.25f, half + 0.25f, y - 0.55f, y + 0.02f, off - 1.5f, off + 0.7f, CastleIsleStuff.Moss, new Color(0.30f, 0.31f, 0.25f));
            const int Stones = 7;
            for (int k = 0; k < Stones; k++)
            {
                float a0 = Mathf.PI * k / Stones + 0.02f, a1 = Mathf.PI * (k + 1) / Stones - 0.02f, r0 = half + 0.02f, r1 = half + 0.62f + (k == 3 ? 0.18f : 0f), spring = top - half * 0.55f, f = DamSite.Face(top) - 0.10f - (k == 3 ? 0.12f : 0f), flat = 0.62f;
                Vector3 P(float r, float a, float z) => V(-Mathf.Cos(a) * r, spring + Mathf.Sin(a) * r * flat, z);
                var c = Color.Lerp(Grey, Pale, U(0.1f, 0.6f)) * U(0.75f, 0.95f);
                face.Quad(P(r0, a0, f), P(r1, a0, f), P(r1, a1, f), P(r0, a1, f), CastleIsleStuff.Block, c, Vector3.back);
                face.Quad(P(r0, a0, f), P(r0, a1, f), P(r0, a1, f + 1.4f), P(r0, a0, f + 1.4f), CastleIsleStuff.Block, c * 0.5f, Vector3.down);
                face.Quad(P(r1, a0, f), P(r1, a1, f), P(r1, a1, f + 1.4f), P(r1, a0, f + 1.4f), CastleIsleStuff.Block, c * 0.9f, Vector3.up);
            }
            for (int k = 0; k < 2; k++) face.Box(which * -1f * (half + 0.3f) - 0.34f + 0f, which * -1f * (half + 0.3f) + 0.34f, y + 1.1f * k, y + 1.1f * (k + 1) - 0.03f, DamSite.Face(y + 1f) - 0.12f, DamSite.Face(y + 1f) + 1f, CastleIsleStuff.Block, Grey * U(0.8f, 1f));
            face.firm = true;
        }
    }

    void Lakeside()
    {
        float y = 12f;
        while (y < DamSite.CrestHigh - 0.4f)
        {
            float tall = Mathf.Min(U(0.9f, 1.4f), DamSite.CrestHigh - 0.35f - y), off = DamSite.LakeFace(y), s = -DamSite.HalfLong + U(-1f, 1f);
            if (tall < 0.4f) break;
            while (s < DamSite.HalfLong)
            {
                float wide = U(1.6f, 3.3f), mid = s + wide * 0.5f;
                float line = Mathf.Clamp01((y - 28.4f) / 1.6f);
                if (land.Height(DamSite.At(mid, off)) < y + tall && !Spilled(mid, y + tall * 0.5f)) Block(lakeside, mid, wide, y, tall, off + U(0f, 0.05f), off - 1f, Color.Lerp(new Color(0.56f, 0.545f, 0.49f), Grey, line) * U(0.86f, 1.08f), 0.04f, true);
                s += wide;
            }
            y += tall;
        }
    }

    void Crest()
    {
        float s = -DamSite.HalfLong - 3f;
        while (s < DamSite.HalfLong + 3f)
        {
            float wide = U(1.1f, 2f), mid = s + wide * 0.5f, split = U(-0.6f, 0.6f);
            if (Mathf.Abs(mid - DamSite.SpillAt) > DamSite.SpillHalf + wide * 0.4f) Slabs(mid, wide * 0.5f - 0.012f, split);
            s += wide;
        }
        for (float t = 10.8f; t < 19.4f; t += 2.1f) Rail(t, t + 2.1f, -DamSite.CrestHalf + 0.12f);
        Bridge();
    }

    void Slabs(float mid, float w, float split)
    {
        Put(crest, mid);
        float y = DamSite.CrestHigh, lift = U(-0.02f, 0.02f);
        crest.firm = false;
        crest.Box(-w, w, y - 0.4f, y + lift, -DamSite.CrestHalf - 0.12f, split - 0.012f, CastleIsleStuff.Block, Color.Lerp(Grey, Pale, U(0.3f, 0.9f)) * U(0.86f, 1.02f), Sides.Lid);
        crest.Box(-w, w, y - 0.4f, y - lift, split + 0.012f, DamSite.CrestHalf + 0.12f, CastleIsleStuff.Block, Color.Lerp(Grey, Pale, U(0.3f, 0.9f)) * U(0.86f, 1.02f), Sides.Lid);
        crest.firm = true;
        crest.Solid(-w - 0.05f, w + 0.05f, y - 0.8f, y, -DamSite.CrestHalf - 0.12f, DamSite.CrestHalf + 0.12f);
        if (Mathf.Abs(mid) >= DamSite.HalfLong - 4f) return;
        bool timber = mid > 10.5f && mid < 19.5f, stairs = Mathf.Abs(mid - StairTop) < 1.1f + w, house = Mathf.Abs(mid - DamSite.GateAt) < 3.4f, gone = Mathf.Abs(mid + 27f) < 1.6f;
        if (!timber && !stairs && !gone) Kerb(-DamSite.CrestHalf - 0.05f, w, U(0.69f, 0.76f));
        if (!house) Kerb(DamSite.CrestHalf - 0.38f, w, U(0.68f, 0.75f));
    }

    void Kerb(float z, float w, float tall)
    {
        var c = Color.Lerp(Grey, Pale, U(0.1f, 0.8f)) * U(0.86f, 1.04f);
        crest.Box(-w, w, DamSite.CrestHigh, DamSite.CrestHigh + tall, z, z + 0.43f, CastleIsleStuff.Block, c, Sides.Lid);
    }

    void Rail(float s0, float s1, float z)
    {
        Put(crest, (s0 + s1) * 0.5f);
        float y = DamSite.CrestHigh, half = (s1 - s0) * 0.5f;
        crest.firm = false;
        crest.Post(-half, z, y - 0.3f, y + 1.0f, 0.075f, CastleIsleStuff.Wood, Beams, 6, -1f, false);
        crest.Tube(new[] { V(-half - 0.15f, y + 0.92f, z - 0.02f), V(half + 0.15f, y + 0.95f, z + 0.03f) }, new[] { 0.055f, 0.05f }, 6, CastleIsleStuff.Wood, Beams * 1.1f, true);
        crest.Tube(new[] { V(-half - 0.1f, y + 0.5f, z + 0.03f), V(half + 0.1f, y + 0.47f, z - 0.02f) }, new[] { 0.05f, 0.05f }, 6, CastleIsleStuff.Wood, Beams * 0.95f, true);
        crest.firm = true;
        crest.Solid(-half, half, y, y + 0.95f, z - 0.06f, z + 0.06f);
    }

    void Bridge()
    {
        Put(crest, DamSite.SpillAt);
        float half = DamSite.SpillHalf + 0.75f, y = DamSite.CrestHigh;
        crest.firm = false;
        foreach (float z in new[] { -0.95f, 0f, 0.95f }) crest.Tube(new[] { V(-half - 0.6f, y - 0.30f, z), V(0f, y - 0.22f, z), V(half + 0.6f, y - 0.30f, z) }, new[] { 0.19f, 0.2f, 0.18f }, 7, CastleIsleStuff.Wood, Beams * 0.9f, true);
        for (float x = -half; x < half; x += 0.32f) crest.Box(x + 0.012f, x + 0.305f, y - 0.09f, y + U(-0.015f, 0.015f), -1.3f + U(-0.09f, 0.05f), 1.3f + U(-0.05f, 0.09f), CastleIsleStuff.Boards, Beams * U(0.85f, 1.25f));
        crest.firm = true;
        crest.Solid(-half - 0.4f, half + 0.4f, y - 0.4f, y, -1.35f, 1.35f);
        for (int side = -1; side <= 1; side += 2)
        {
            float z = side * 1.28f;
            crest.firm = false;
            for (int k = 0; k < 4; k++) crest.Post(Mathf.Lerp(-half, half, k / 3f), z, y - 0.4f, y + 1f, 0.065f, CastleIsleStuff.Wood, Beams, 6, -1f, false);
            crest.Tube(new[] { V(-half - 0.2f, y + 0.95f, z), V(0f, y + 0.92f, z), V(half + 0.2f, y + 0.96f, z) }, new[] { 0.05f, 0.05f, 0.05f }, 6, CastleIsleStuff.Wood, Beams * 1.15f, true);
            crest.firm = true;
            crest.Solid(-half, half, y, y + 0.95f, z - 0.06f, z + 0.06f);
        }
    }

    public const float StairTop = -19f, Going = 0.31f, Riser = 0.19f, Broad = 1.35f;

    void Stair()
    {
        float y = Mathf.Max(6.6f, land.Height(DamSite.At(-2.5f, DamSite.Face(6.8f) - 0.6f)));
        float s = -2.5f;
        int way = -1, flight = 0;
        while (y < DamSite.CrestHigh - Riser * 0.6f)
        {
            y += Riser;
            float left = way < 0 ? s + 15.5f : -2.5f - s, t = Mathf.Clamp01((6.8f - left) / 2.4f);
            Tread(s, Going, y, flight < 2 ? Broad * 1.04f * t * t * (3f - 2f * t) : 0f);
            s += way * Going;
            bool turnHere = way < 0 && s < -15.5f || way > 0 && s > -2.5f;
            if (flight > 1 || !turnHere) continue;
            for (int k = 0; k < 4; k++) Tread(s + way * 0.45f * k, 0.46f, y, Broad * 1.04f);
            way = -way;
            flight++;
        }
        float at = s;
        for (; Mathf.Abs(at - StairTop) > 0.2f; at += Mathf.Sign(StairTop - at) * 0.4f) Tread(at, 0.46f, DamSite.CrestHigh);
        for (int k = -2; k <= 2; k++) Tread(StairTop + k * 0.4f, 0.46f, DamSite.CrestHigh);
    }

    void Tread(float s, float wide, float y, float aside = 0f)
    {
        Put(stair, s);
        float off = DamSite.Face(y - 0.2f), w = wide * 0.5f * (DamSite.Bow + off) / DamSite.Bow + 0.015f;
        var c = Color.Lerp(Grey, Pale, U(0.3f, 0.9f)) * U(0.86f, 1.04f);
        c.a = 1f;
        float tall = U(0.42f, 0.55f), outer = off - Broad - aside - U(0f, 0.05f);
        stair.firm = false;
        stair.Box(-w, w, y - tall, y, outer, off + 0.75f, CastleIsleStuff.Block, c);
        stair.firm = true;
        treads.Add(stair.World(V(0f, y, off - aside - Broad * 0.52f)));
        stair.Solid(-w - 0.02f, w + 0.02f, y - tall, y, outer, off + 0.8f);
    }

    void Shored()
    {
        const float S = -22.5f;
        float low = 19.5f;
        Put(face, S);
        face.firm = false;
        for (int k = 0; k < 4; k++)
        {
            float y = low + 0.6f + k * 1.7f, off = DamSite.Face(y);
            face.Tube(new[] { V(-3.1f + U(-0.3f, 0.3f), y, off - 0.62f), V(3f + U(-0.3f, 0.3f), y + U(-0.12f, 0.12f), off - 0.55f) }, new[] { 0.19f, 0.16f }, 8, CastleIsleStuff.Wood, Beams * U(0.9f, 1.15f), true);
        }
        foreach (float x in new[] { -2.4f, -0.1f, 2.2f }) face.Tube(new[] { V(x, low - 1.2f, DamSite.Face(low - 1.2f) - 0.75f), V(x + 0.1f, low + 6.9f, DamSite.Face(low + 6.9f) - 0.9f) }, new[] { 0.21f, 0.17f }, 8, CastleIsleStuff.Wood, Beams * 0.92f, true);
        for (int k = 0; k < 9; k++) face.Tube(new[] { V(-2.35f + k * 0.57f, low + 0.3f, DamSite.Face(low + 0.3f) - 0.34f), V(-2.35f + k * 0.57f + U(-0.05f, 0.05f), low + 6.0f + U(-0.3f, 0.3f), DamSite.Face(low + 6.0f) - 0.42f) }, new[] { 0.27f, 0.25f }, 5, CastleIsleStuff.Boards, Beams * U(0.8f, 1.15f), true);
        face.firm = true;
    }
}
