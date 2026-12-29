using System.Collections.Generic;
using UnityEngine;

// Step 2 of a fresh city (#1792): what the worn land offers, a map of each and no plan yet: how steep it is, where the streams run and what they flood, where the ground is dry and level, the ridges, the shelter from the weather, where a ship finds deep water, and the best harbour of the whole shore with the reasons in numbers.
public sealed class LandRead
{
    public const float FloodOver = 1.3f, StreamSees = 70f, ShelterTo = 240f, HarbourEvery = 12f, Behind = 280f, MouthWithin = 230f, OpenTo = 900f, WhaleWorth = 1.2f, CapsBehind = 120f, CapsWithin = 160f, CapsEnough = 9f, CapsWorth = 2.2f, WhaleOff = 34f, WhaleWithin = 70f, Surely = 1.0001f;

    public CityRecipe Recipe => land.recipe;
    public float ShipDeep => Recipe.read.shipDeep;
    public float Gentle => Recipe.read.gentle;
    public float Steep => Recipe.read.steep;
    public float WavesReach => Recipe.read.seaFlood;
    public float LongestDredge => Recipe.read.longestDredge;

    public readonly FreshLand land;
    public readonly LandField slope, toStream, overStream, flood, ridge, shelter, toDeep, smooth, alongWater;
    public readonly int[] streamAt;
    public readonly List<Vector2> springs = new();
    public readonly List<GreatCap> caps = new();
    public Harbour harbour;

    public sealed class Harbour
    {
        public Vector2 shore, seaward;
        public float deepOff, sheltered, ground, water, score;
    }

    public readonly LivingAsked living;

    public LandRead(FreshLand land, bool lifeFirst = false)
    {
        this.land = land;
        var h = land.worn;
        smooth = h.Blurred(14f);
        slope = LandField.Of(h.wide, h.cell, h.from, p => h.Uphill(p, 6f).magnitude);
        toStream = h.Like();
        overStream = h.Like();
        streamAt = new int[h.v.Length];
        Streams();
        if (land.flats != null && Recipe.ground.by == LevelledBy.Boards) Creeks();
        if (land.flats != null && Recipe.ground.by == LevelledBy.Boards) alongWater = toStream.Blurred(10f);
        flood = h.Like();
        for (int c = 0; c < h.v.Length; c++) flood.v[c] = h.v[c] > 0f && (h.v[c] < WavesReach || overStream.v[c] < FloodOver && toStream.v[c] < 40f) ? 1f : 0f;
        var broad = h.Blurred(60f);
        ridge = h.Like();
        for (int c = 0; c < h.v.Length; c++) ridge.v[c] = h.v[c] > 0f ? h.v[c] - broad.v[c] : 0f;
        shelter = LandField.Of(h.wide, h.cell, h.from, Sheltered);
        caps = land.recipe.land.caps > 0 ? GreatCap.Grown(this, land.recipe.land.caps) : new();
        toDeep = Deep();
        harbour = BestHarbour();
        living = new LivingAsked(lifeFirst ? new LivingLand(this) : null);
        living.Marsh(flood);
    }

    public readonly TownSite town;

    public LandRead(LandRead over, FreshLand land, TownSite town)
    {
        this.land = land;
        this.town = town;
        living = over.living;
        (slope, toStream, overStream, ridge, shelter, toDeep, smooth, alongWater, streamAt) = (over.slope, over.toStream, over.overStream, over.ridge, over.shelter, over.toDeep, over.smooth, over.alongWater, over.streamAt);
        springs = over.springs;
        caps = over.caps;
        flood = over.flood.Like();
        for (int c = 0; c < flood.v.Length; c++) flood.v[c] = town.taken[c] ? 1f : over.flood.v[c];
        harbour = new Harbour { shore = town.gate, seaward = town.toTheCity, deepOff = 0f };
    }

    public float Height(Vector2 p) => land.worn[p];

    public bool Dry(Vector2 p) => land.worn[p] > WavesReach && flood[p] < 0.5f;

    public bool Builds(int c) => land.worn.v[c] > WavesReach && flood.v[c] < 0.5f && slope.v[c] < Steep;

    void Streams()
    {
        var h = land.worn;
        System.Array.Fill(toStream.v, 9999f);
        System.Array.Fill(overStream.v, 9999f);
        System.Array.Fill(streamAt, -1);
        int r = Mathf.CeilToInt(StreamSees / h.cell);
        for (int s = 0; s < land.streams.all.Count; s++)
        {
            var b = land.streams.all[s];
            if (b.into < 0 || b.many > 40) springs.Add(land.Station(b, 0));
            for (int k = 0; k < b.many; k++)
            {
                var at = land.Station(b, k);
                float half = FreshLand.Half(b, k);
                int c = h.CellOf(at), x = c % h.wide, y = c / h.wide;
                for (int j = Mathf.Max(0, y - r); j <= Mathf.Min(h.wide - 1, y + r); j++)
                    for (int i = Mathf.Max(0, x - r); i <= Mathf.Min(h.wide - 1, x + r); i++)
                    {
                        int o = j * h.wide + i;
                        var off = h.At(o) - at;
                        float far = toStream.v[o] + half;
                        if (off.sqrMagnitude > far * far * Surely) continue;
                        float d = Mathf.Max(0f, off.magnitude - half);
                        if (d >= toStream.v[o]) continue;
                        toStream.v[o] = d;
                        overStream.v[o] = h.v[o] - FreshLand.Bed(b, k);
                        streamAt[o] = s * 65536 + k;
                    }
            }
        }
    }

    void Creeks()
    {
        foreach (var c in land.flats.creeks)
            for (int k = 0; k < c.line.Count; k++) Wet(c.line[k], c.half[k]);
    }

    void Wet(Vector2 at, float half)
    {
        var h = land.worn;
        int c = h.CellOf(at), r = Mathf.CeilToInt(StreamSees / h.cell), x = c % h.wide, y = c / h.wide;
        for (int j = Mathf.Max(0, y - r); j <= Mathf.Min(h.wide - 1, y + r); j++)
            for (int i = Mathf.Max(0, x - r); i <= Mathf.Min(h.wide - 1, x + r); i++)
            {
                int o = j * h.wide + i;
                float d = Mathf.Max(0f, (h.At(o) - at).magnitude - half);
                if (d < toStream.v[o]) (toStream.v[o], overStream.v[o]) = (d, BoardedGround.CreekOver);
            }
    }

    float Sheltered(Vector2 p)
    {
        var h = land.worn;
        float own = h[p], most = 0f;
        if (own <= 0f) return 0f;
        for (float d = 16f; d <= ShelterTo; d += 16f) most = Mathf.Max(most, (h[p + land.weatherFrom * d] - own - 2f) / d);
        return Mathf.Clamp01(most * 5f);
    }

    LandField Deep()
    {
        var h = land.worn;
        var open = h.Walked(new[] { (0, 0f) }, (a, b, step) => h.v[b] <= -ShipDeep ? step : float.MaxValue);
        var starts = new List<(int, float)>();
        for (int c = 0; c < h.v.Length; c++)
            if (open.v[c] < float.MaxValue) starts.Add((c, 0f));
        return h.Walked(starts, (a, b, step) => h.v[b] < 0.6f && h.v[a] < 0.6f ? step : float.MaxValue, null, 400f);
    }

    Harbour BestHarbour()
    {
        var h = land.worn;
        Harbour best = null;
        var ashore = land.dirt == null ? null : Ashore();
        var tried = new List<Vector2>();
        for (int c = 0; c < h.v.Length; c++)
        {
            if (h.v[c] < 0f || h.v[c] > 1.2f || toDeep.v[c] > LongestDredge * 2f) continue;
            var at = h.At(c);
            if (tried.Exists(q => (q - at).sqrMagnitude < HarbourEvery * HarbourEvery)) continue;
            tried.Add(at);
            var one = Judged(at);
            if (ashore != null && !Joined(ashore, h.CellOf(at - one.seaward * QuayIn))) continue;
            if (best == null || one.score > best.score) best = one;
        }
        return best;
    }

    public const float QuayIn = 10f, Walks = 0.5f;

    static bool Joined(LandField ashore, int c)
    {
        for (int j = -1; j <= 1; j++)
            for (int i = -1; i <= 1; i++)
                if (c + j * ashore.wide + i is var o && o >= 0 && o < ashore.v.Length && ashore.v[o] < float.MaxValue) return true;
        return false;
    }

    LandField Ashore()
    {
        var h = land.worn;
        int top = 0;
        for (int c = 0; c < h.v.Length; c++) if (h.v[c] > h.v[top]) top = c;
        return h.Walked(new[] { (top, 0f) }, (a, b, step) => h.v[b] >= Walks ? step : float.MaxValue);
    }

    Harbour Judged(Vector2 at)
    {
        var h = land.worn;
        var o = new Harbour { shore = at, seaward = -land.worn.Rises(at, 30f).normalized, deepOff = toDeep[at] };
        int shut = 0, all = 0;
        for (int k = -5; k <= 5; k++)
        {
            float a = Mathf.Atan2(o.seaward.y, o.seaward.x) + k * Mathf.PI / 12f;
            var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            all++;
            for (float d = 90f; d < OpenTo; d += 20f)
                if (h.Holds(at + way * d) && h[at + way * d] > 0.5f)
                {
                    shut++;
                    break;
                }
        }
        o.sheltered = shut / (float)all * 0.6f + 0.4f * Mathf.Clamp01(Vector2.Dot(o.seaward, -land.weatherFrom) * 0.5f + 0.5f);
        float ground = 0f;
        for (float y = -Behind; y <= Behind; y += 14f)
            for (float x = -Behind; x <= Behind; x += 14f)
            {
                var p = at + new Vector2(x, y);
                if (x * x + y * y > Behind * Behind || !h.Holds(p) || h[p] < WavesReach || h[p] > Recipe.read.highest || !Dry(p)) continue;
                ground += Mathf.Clamp01((Steep - slope[p]) / (Steep - Gentle)) * (1f - 0.5f * (x * x + y * y) / (Behind * Behind));
            }
        o.ground = ground / 600f;
        for (int k = 0; k < land.streams.all.Count; k++)
        {
            var s = land.streams.all[k];
            if (s.into >= 0) continue;
            float d = (land.Station(s, s.many - 1) - at).magnitude;
            if (d > 45f && d < MouthWithin) o.water = Mathf.Max(o.water, Mathf.Min(1f, s.many * 2f / 700f));
        }
        float bank = Mathf.Max(0f, h[at - o.seaward * 30f] - 4f);
        o.score = o.sheltered * 1f + o.ground * 1.6f + o.water * 1.1f - o.deepOff / LongestDredge * 0.5f - bank * 0.12f;
        o.score += GirthRows.AsAQuay(this, at);
        if (caps.Count > 0) o.score += Mathf.Min(1f, GreatCap.Shade(caps, at - o.seaward * CapsBehind, CapsWithin) / CapsEnough) * CapsWorth;
        foreach (var w in land.whales) o.score += WhaleWorth * Mathf.Clamp01(1f - Mathf.Abs((w.Tail - at).magnitude - WhaleOff) / WhaleWithin) / land.whales.Count * 3f;
        return o;
    }
}
