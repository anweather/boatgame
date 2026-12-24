using UnityEngine;

// The rock and the floors of the ring with one gap (brief 440, RingIsle): the rim between an outer face that goes up in a cliff, a slope and a headwall and an inner wall that stands on its own rubble, the gap's walls and its channel, the notch of the way up, the rock under the mouth's water, the lagoon's bed with its beach, and the hill.
public sealed partial class RingIsle
{
    static float OuterShare(float t)
    {
        if (t < 0.34f) return Mathf.Lerp(0f, 0.09f, t / 0.34f);
        if (t < 0.7f) return Mathf.Lerp(0.09f, 0.66f, (t - 0.34f) / 0.36f);
        return Mathf.Lerp(0.66f, 0.96f, (t - 0.7f) / 0.3f);
    }

    float Beside(Vector2 p) => 1f - Smooth(0.55f * Gate, 1.35f * Gate, gap.Near(p).off);

    public float GapWide(float s, float y)
    {
        float out_ = 1f - Smooth(MouthAt - 10f, MouthAt + 85f, s), home = Smooth(gap.Length - 130f, gap.Length - 40f, s), up = Mathf.Max(y, 0f);
        float worn = 1.3f * Lumps(s / 38f, 9f, 0f, 9) + Mathf.Clamp01(up / 30f) * 4.5f * Lumps(s / 60f, up / 50f, 3f, 10);
        return GapHalf + 1.3f + worn + (MouthHalf - GapHalf) * out_ + 16f * home + 0.15f * up + 0.0011f * up * up + 0.2f * up * out_;
    }

    float Whole(Vector2 p, float y)
    {
        float r = p.magnitude, b = IslandShape.Bearing(p), high = RimAt(b), out_ = ShoreAt(b), below = Mathf.Min(y, high - 45f), bent = 9f * Lumps(p.x / 75f, below / 130f, p.y / 75f, 11) + 4f * Lumps(p.x / 26f, below / 60f, p.y / 26f, 12);
        if (r > out_ + 60f) return out_ - r;
        float crest = out_ - Falls * high, up = Mathf.Max(y, 0f), t = Mathf.Clamp01(up / high + 0.13f * Lumps(p.x / 130f, 4f, p.y / 130f, 13));
        float outer = (out_ - Falls * high * OuterShare(t) - r + bent) * 0.8f;
        float near = Beside(p), inner = crest - 7f - Leans * (high - up);
        if (near > 0f) inner = Mathf.Lerp(inner, Mathf.Min(inner, EdgeAt(b) + 12f + 0.75f * up), near);
        float back = (r - inner + bent) * 0.9f, top = (high + 3f * Lumps(p.x / 12f, 1f, p.y / 12f, 14) - y) * 0.75f;
        float solid = Mathf.Min(Mathf.Min(outer, back), top);
        if (near <= 0f) return solid;
        var (off, s) = gap.Near(p);
        return Mathf.Min(solid, off - GapWide(s, y));
    }

    float Notched(float solid, Vector2 p, float y)
    {
        var (off, s) = way.Near(p);
        return off > 60f ? solid : Mathf.Min(solid, Mathf.Max(off - WayHalf - 0.35f * Mathf.Max(0f, y - WayFloor(s)), WayFloor(s) - y));
    }

    public float WayFloor(float s) => Mathf.Lerp(2.4f, colHigh - 8f, Mathf.Pow(Mathf.Clamp01(s / (way.Length - 16f)), 1.6f));

    const float ToEitherHand = 8f, RoomBeside = ReliefMost * 0.75f;

    float Core(Vector2 p)
    {
        if (Whole(p, 0f) < inside) return float.MinValue;
        var beside = new Vector2(p.y, -p.x) * (ToEitherHand / p.magnitude);
        float low = 0f, up = RimAt(IslandShape.Bearing(p)) + 10f;
        for (int k = 0; k < 9; k++)
        {
            float mid = 0.5f * (low + up);
            if (Whole(p, mid) >= inside && Whole(p + beside, mid) >= RoomBeside && Whole(p - beside, mid) >= RoomBeside) low = mid;
            else up = mid;
        }
        return low;
    }

    float LagoonGround(Vector2 p, float r, float b)
    {
        float x = r - EdgeAt(b), rough = 1.1f * Lumps(p.x / 19f, 0f, p.y / 19f, 15) + 2.6f * Lumps(p.x / 71f, 0f, p.y / 71f, 16);
        if (x < 0f)
        {
            float under = Mathf.Pow(0.5f + 0.5f * Mathf.Cos((b - stormFrom) * Mathf.Deg2Rad), 1.5f) * Smooth(0.25f, 0.7f, r / lagoon);
            return Mathf.Max(Mathf.Lerp(BeachRises * 1.05f, FallsAwayBy, under) * x, -Mathf.Lerp(LagoonDeep, UnderTheWallDeep, under) + rough);
        }
        float apron = x < 22f ? BeachRises * x : 2.2f + 0.085f * (x - 22f) + rough * Mathf.Clamp01((x - 22f) / 30f);
        float slope = (TalusShare * Read(broad, b) + 16f * Lumps(p.x / 90f, 1f, p.y / 90f, 17) - Talus * (ShoreAt(b) - Falls * Read(broad, b) - 7f - Leans * (1f - TalusShare) * Read(broad, b) - r)) * Smooth(4f, 60f, x);
        float over = Mathf.Max(0f, 14f - Mathf.Abs(apron - slope)) / 14f;
        return Mathf.Max(apron, slope) + 3.5f * over * over * Mathf.Clamp01(x / 40f);
    }

    float Outside(Vector2 p, float off, float b)
    {
        float tall = 26f + 78f * Lumps(p.x / 170f, 2f, p.y / 170f, 18) + 13f * Lumps(p.x / 43f, 2f, p.y / 43f, 19) - 130f * (1f - Smooth(40f, 170f, gap.Near(p).off));
        float cone = Mathf.Max(tall, -30f) + Talus * Mathf.Min(off - 4f, 0f), lumps = cone > -4f ? 2.4f * Lumps(p.x / 13f, 0f, p.y / 13f, 20) + 1.1f * Lumps(p.x / 6f, 0f, p.y / 6f, 21) : 0f;
        return Mathf.Max(Mathf.Max(cone + lumps, -5f + SeaFalls * Mathf.Min(off + 20f, 0f)), -Deep);
    }

    float Floor(Vector2 p, float r, float b)
    {
        float crest = CrestAt(b), floor;
        if (r > crest) floor = Outside(p, ShoreAt(b) - r, b);
        else
        {
            floor = LagoonGround(p, r, b);
            float near = Beside(p);
            if (near > 0f) floor = Mathf.Lerp(floor, Mathf.Min(floor, -6f), Smooth(0.3f, 0.75f, near));
            float d = (p - hill).magnitude + 7f * Lumps(p.x / 30f, 3f, p.y / 30f, 22);
            floor = Mathf.Max(floor, Mathf.Min(hillHigh - 0.42f * d, hillHigh - 15f + 0.5f * d));
        }
        var (off, s) = gap.Near(p);
        float wide = GapWide(s, 0f);
        if (off < wide + 30f) floor = Mathf.Lerp(Mathf.Min(floor, -ChannelDeep + 1.6f * Lumps(p.x / 22f, 0f, p.y / 22f, 23)), floor, Smooth(wide + 2f, wide + 28f, off));
        return floor;
    }

    public float Ground(Vector2 p) => Ground(p, true);

    public float Ground(Vector2 p, bool cored)
    {
        float r = p.magnitude, b = IslandShape.Bearing(p), ground = Floor(p, r, b);
        if (cored && r > EdgeAt(b) && r < ShoreAt(b)) ground = Mathf.Max(ground, Core(p));
        var (off, s) = way.Near(p);
        if (off < 46f)
        {
            float floor = WayFloor(s);
            ground = Whole(p, floor + 1f) > 0f || r > CrestAt(b) ? Mathf.Min(ground, floor + Mathf.Max(0f, off - WayHalf - inside - 3f) / 0.35f) : Mathf.Lerp(floor, ground, Smooth(2.2f, 15f, off));
        }
        ground = shelter.Pad(p, ground);
        return Mathf.Max(ground, -Deep);
    }

    float Set(Vector3 p)
    {
        p.y = Mathf.Max(p.y, 7f);
        var here = layers.At(p.x, p.y, p.z);
        return layers.StandsBack(here, layers.JointAt(here, p.x, p.z), p.x, p.y, p.z, 0f);
    }

    public static float Notch(float y)
    {
        float t = (y - 0.8f) / 1.7f;
        return 2.2f * Mathf.Exp(-t * t);
    }

    public float Rock(Vector3 p)
    {
        var flat = new Vector2(p.x, p.z);
        float solid = Whole(flat, p.y);
        if (solid > -6f && solid < ReliefMost + 5f) solid -= Set(p) * (gap.Near(flat).off < 60f ? 0.55f : 1f) * Mathf.Lerp(0.18f, 1f, Mathf.Clamp01((TopAt(flat) - p.y - 4f) / 32f)) + Notch(p.y);
        solid = Notched(solid, flat, p.y);
        return Mathf.Max(Mathf.Max(solid, shelter.Rock(p)), Reef(p));
    }

    public float Reef(Vector3 p)
    {
        float x = p.x - reef.x, z = p.z - reef.z, off = Mathf.Sqrt(x * x + z * z);
        if (off > 40f) return -10f;
        return (reef.y - 0.2f * off - 0.055f * off * off - p.y) * 0.7f + 0.5f * Lumps(p.x / 3f, p.y / 3f, p.z / 3f, 24);
    }

    public bool Bare(Vector2 p, float room)
    {
        float ground = Ground(p);
        return Rock(On(p, ground + 1f)) > -room || Rock(On(p, ground + 4f)) > -room;
    }

    public float StandsOn(Vector2 p, float ground)
    {
        var (off, s) = way.Near(p);
        float from = off < WayHalf + 1f ? WayFloor(s) + 2.5f : ground + 1.6f;
        if (Rock(On(p, from)) > 0f) from = TopAt(p) + 12f;
        for (float y = from; y > ground; y -= 0.5f)
        {
            if (Rock(On(p, y)) <= 0f) continue;
            float low = y, up = y + 0.5f;
            for (int k = 0; k < 6; k++)
            {
                float mid = 0.5f * (low + up);
                if (Rock(On(p, mid)) > 0f) low = mid;
                else up = mid;
            }
            return Mathf.Max(low, ground);
        }
        return ground;
    }
}
