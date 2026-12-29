using UnityEngine;

// The reasons a town can have to stand where it does (#1794), each asked of the land at one place: what it is that made people stop here, where exactly it lies, and how good a one it is.
public sealed class TownReasons
{
    public const float FordWithin = 60f, SpringWithin = 80f, FaceWithin = 95f, FaceSteep = 0.3f, FaceOver = 2.5f, PitBehind = 24f, FaceHigh = 7f, ShoreWithin = 85f, Across = 56f, SaddleLeast = 2.5f, ChannelWithin = 60f, Every = 8f, BoatsReach = 60f, FirmWithin = 40f, FirmHigh = 1f;

    readonly LandRead read;
    readonly FreshLand land;
    readonly TownBy by;
    readonly Vector2 quay;

    public TownReasons(FreshCity city, TownBy by)
    {
        (read, land, this.by) = (city.read, city.land, by);
        quay = city.districts.quay;
    }

    public string Said => by switch { TownBy.Ford => "where the road crosses the stream", TownBy.Spring => "where a spring rises", TownBy.Quarry => "under a face of good stone", TownBy.Shore => "at a second shore that takes boats", TownBy.Pass => "where the road goes over between two heights", TownBy.FirmGround => "where the mud ends and firm ground begins", _ => "where a channel runs through the flats" };

    public bool At(Vector2 p, out Vector2 at, out float worth)
    {
        (at, worth) = (p, float.MinValue);
        switch (by)
        {
            case TownBy.Ford: Ford(p, ref at, ref worth); break;
            case TownBy.Spring: Spring(p, ref at, ref worth); break;
            case TownBy.Quarry: Quarry(p, ref at, ref worth); break;
            case TownBy.Shore: Shore(p, ref at, ref worth); break;
            case TownBy.Pass: Pass(p, ref worth); break;
            case TownBy.FirmGround: FirmGround(p, ref at, ref worth); break;
            default: Channel(p, ref at, ref worth); break;
        }
        return worth > float.MinValue;
    }

    void Ford(Vector2 p, ref Vector2 at, ref float worth)
    {
        if (read.toStream[p] > FordWithin) return;
        foreach (var s in land.streams.all)
            for (int k = 8; k < s.many - 8; k += 3)
            {
                var q = land.Station(s, k);
                float off = (q - p).magnitude;
                if (off > FordWithin || off < 22f) continue;
                Vector2 way = (land.Station(s, k + 3) - land.Station(s, k - 3)).normalized, side = new(way.y, -way.x);
                float banks = Mathf.Abs(read.Height(q + side * 14f) - read.Height(q - side * 14f)) + Mathf.Max(read.Height(q + side * 14f), read.Height(q - side * 14f)) - FreshLand.Bed(s, k), w = 3f - banks * 0.4f + Mathf.Min(1f, FreshLand.Half(s, k) * 0.4f) - off * 0.01f;
                if (w > worth) (worth, at) = (w, q);
            }
    }

    void Spring(Vector2 p, ref Vector2 at, ref float worth)
    {
        foreach (var q in read.springs)
            if ((q - p).magnitude is var off && off < SpringWithin && off > 14f && 2.5f - off * 0.015f > worth) (worth, at) = (2.5f - off * 0.015f, q);
    }

    void Quarry(Vector2 p, ref Vector2 at, ref float worth)
    {
        for (float y = -FaceWithin; y <= FaceWithin; y += Every)
            for (float x = -FaceWithin; x <= FaceWithin; x += Every)
            {
                var q = p + new Vector2(x, y);
                float off = (q - p).magnitude;
                if (off > FaceWithin || off < 34f || !land.worn.Holds(q) || read.Height(q) < read.Height(p) + FaceOver || read.slope[q] < FaceSteep) continue;
                float over = read.Height(q + (q - p) / off * PitBehind) - read.Height(q), w = 1f + Mathf.Min(1.5f, read.slope[q] * 1.2f) + Mathf.Clamp(over * 0.12f, -1f, 1.5f) - off * 0.008f;
                if (over > FaceHigh && w > worth) (worth, at) = (w, q);
            }
    }

    void Shore(Vector2 p, ref Vector2 at, ref float worth)
    {
        for (int k = 0; k < 24; k++)
        {
            float a = k * Mathf.PI / 12f;
            var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            float off = Every;
            while (off < ShoreWithin && land.bed[p + way * off] > 0.6f) off += 2f;
            var q = p + way * off;
            if (off >= ShoreWithin || off < 26f || read.toDeep[q] > BoatsReach) continue;
            float w = 2f - off * 0.012f + read.shelter[p] + Mathf.Min(1f, (q - quay).magnitude / 600f);
            if (w > worth) (worth, at) = (w, q);
        }
    }

    void Pass(Vector2 p, ref float worth)
    {
        for (int k = 0; k < 8; k++)
        {
            float a = k * Mathf.PI / 8f, h = read.Height(p);
            Vector2 along = new(Mathf.Cos(a), Mathf.Sin(a)), side = new(along.y, -along.x);
            float up = Mathf.Min(read.Height(p + side * Across), read.Height(p - side * Across)) - h, down = h - Mathf.Max(read.Height(p + along * Across), read.Height(p - along * Across));
            if (Mathf.Min(up, down) > SaddleLeast && Mathf.Min(up, down) * 0.3f + 1f > worth) worth = Mathf.Min(up, down) * 0.3f + 1f;
        }
    }

    void FirmGround(Vector2 p, ref Vector2 at, ref float worth)
    {
        for (int k = 0; k < 16; k++)
        {
            float a = k * Mathf.PI / 8f;
            var q = p + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * FirmWithin;
            if (land.bed[p] > 0f || land.bed[q] < FirmHigh) continue;
            float w = 1.5f + Mathf.Min(1f, land.bed[q] * 0.3f);
            if (w > worth) (worth, at) = (w, q);
        }
    }

    void Channel(Vector2 p, ref Vector2 at, ref float worth)
    {
        if (land.flats == null) return;
        foreach (var c in land.flats.creeks)
            for (int k = 1; k < c.line.Count - 1; k++)
            {
                float off = (c.line[k] - p).magnitude, w = 1.5f + Mathf.Min(1f, c.half[k] * 0.2f) - Mathf.Abs(off - 24f) * 0.03f;
                if (off < ChannelWithin && off > c.half[k] + 8f && w > worth) (worth, at) = (w, c.line[k]);
            }
    }
}
