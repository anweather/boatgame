using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The water a city of hulks lies in (#1794), read before a ship is laid: how deep it is, how much of the open sea's swell comes round the island to a place and from where (every bearing weighed by how much of the swell runs along it, and shut where land stands within Sees), and the one place where the whole pack has water enough, the least swell, and an island near enough to be its shelter. The pack is laid in its own frame, the swell coming from its low side (HulkPack), and Place sets that frame on the sea.
public sealed class HulkWater
{
    public const float Sees = 1500f, Step = 25f, Tried = 40f, Shy = 14f, ShoreFrom = 30f, ShoreTo = 420f;
    public const int Bearings = 48;

    public readonly struct Feels
    {
        public readonly float high;
        public readonly Vector2 from;

        public Feels(float high, Vector2 from) => (this.high, this.from) = (high, from);
    }

    public sealed class Place
    {
        public Vector2 at, east, south;
        public float swell, water, shore, least, openly;

        public Vector2 World(Vector2 p) => at + east * (p.x - HulkLanding.FlagAt.x) - south * (p.y - HulkLanding.FlagAt.y);

        public Vector2 Way(Vector2 v) => east * v.x - south * v.y;

        public Vector2 Local(Vector2 w) => HulkLanding.FlagAt + new Vector2(Vector2.Dot(w - at, east), -Vector2.Dot(w - at, south));

        public float Turn => Mathf.Atan2(-south.x, -south.y) * Mathf.Rad2Deg;
    }

    public readonly FreshLand land;
    public readonly LandRead read;
    readonly HulkRecipe recipe;

    public HulkWater(FreshLand land, LandRead read, HulkRecipe recipe) => (this.land, this.read, this.recipe) = (land, read, recipe);

    public float Under(Vector2 world) => land.worn.Holds(world) ? -land.worn[world] : 30f;

    public Feels SwellAt(Vector2 p)
    {
        float all = 0f, comes = 0f;
        var from = Vector2.zero;
        for (int k = 0; k < Bearings; k++)
        {
            float a = 2f * Mathf.PI * k / Bearings;
            Vector2 way = new(Mathf.Cos(a), Mathf.Sin(a));
            float along = Mathf.Max(0f, 0.5f + 0.5f * Vector2.Dot(way, land.weatherFrom)), runs = along * along * along * along;
            all += runs;
            if (Shut(p, way)) continue;
            comes += runs;
            from += way * runs;
        }
        return new Feels(recipe.water.swell * Mathf.Sqrt(comes / all), from.sqrMagnitude > 1e-8f ? from.normalized : land.weatherFrom);
    }

    bool Shut(Vector2 p, Vector2 way)
    {
        for (float d = Step; d < Sees; d += Step)
        {
            var q = p + way * d;
            if (!land.worn.Holds(q)) return false;
            if (land.worn[q] > 0.5f) return true;
        }
        return false;
    }

    public Place Best(Vector2 low, Vector2 high, Func<Vector2, float> wants)
    {
        var h = land.worn;
        var places = new List<Vector2>();
        float half = (h.wide - 1) * h.cell * 0.5f;
        var mid = h.from + Vector2.one * half;
        for (float y = -half; y <= half; y += Tried)
            for (float x = -half; x <= half; x += Tried)
            {
                var p = mid + new Vector2(x, y);
                if (Under(p) >= recipe.water.deepest) places.Add(p);
            }
        Place best = null;
        float worth = float.MinValue;
        foreach (var p in places)
        {
            float shore = Shore(p);
            if (shore is < ShoreFrom or > ShoreTo) continue;
            var f = SwellAt(p);
            var place = new Place { at = p, swell = f.high, south = f.from, east = new Vector2(-f.from.y, f.from.x), shore = shore, water = Under(p), openly = recipe.water.swell };
            place.least = float.MaxValue;
            for (float z = low.y; z <= high.y; z += Shy)
                for (float x = low.x; x <= high.x; x += Shy) place.least = Mathf.Min(place.least, Under(place.World(new Vector2(x, z))) - wants(new Vector2(x, z)));
            float one = -2.4f * f.high - 0.004f * shore + Mathf.Min(0f, place.least) * 3f;
            if (one <= worth) continue;
            (best, worth) = (place, one);
        }
        return best ?? throw new Exception($"no water of {recipe.water.deepest} m within {ShoreTo} m of this island");
    }

    float Shore(Vector2 p)
    {
        float best = float.MaxValue;
        for (int k = 0; k < 16; k++)
        {
            float a = Mathf.PI * k / 8f;
            Vector2 way = new(Mathf.Cos(a), Mathf.Sin(a));
            for (float d = 10f; d < Mathf.Min(best, ShoreTo + 200f); d += 10f)
                if (land.worn.Holds(p + way * d) && land.worn[p + way * d] > 0f) best = d;
        }
        return best;
    }
}
