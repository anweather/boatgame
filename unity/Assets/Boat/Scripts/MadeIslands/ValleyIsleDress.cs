using System.Collections.Generic;
using UnityEngine;

// The island maker's dress for the valley isle (I23, D55): the land outside the valley, never the valley itself, dressed as a made island is: the biome its place calls for by the maker's own climate (warmth by latitude, strangeness by distance from home, wetness the isle's own), that biome's nature, its looks on the beaches and the green ground outside the valley (the rock, the roads and the water keep the file's, so the ridge round the valley has no seam at the valley's edge; the green blends from the file's into the dress over a band of Blend metres outside the valley, I30), and in each of the user's five circles (docs/design/studies/valley-isle/) one site or sight whose need the circle's ground meets (a major site before a sight, a sight before a minor site, then the one the most of the circle suits; no kind twice), laid at the suiting spot nearest the circle's middle, its whole footprint inside the circle and clear of the valley, the sea and the water.
public sealed class ValleyPlace
{
    public int circle;
    public SiteType site;
    public SightType sight;
    public Vector2 at;
    public float radius;

    public string Id => site != null ? site.id : sight.id;

    public string Name => site != null ? site.name : sight.name;
}

public readonly struct ValleyCircle
{
    public readonly Vector2 middle, half;

    public ValleyCircle(float east, float north, float halfEast, float halfNorth)
    {
        middle = new Vector2(east, north);
        half = new Vector2(halfEast, halfNorth);
    }

    public bool Holds(Vector2 local)
    {
        var d = local - middle;
        float u = d.x / half.x, v = d.y / half.y;
        return u * u + v * v <= 1f;
    }
}

public sealed class ValleyIsleDress
{
    public const float MajorWeight = 3f, SightWeight = 2f, MinorWeight = 1f, ValleyHalf = 432f, Blend = 60f, Step = 12f, IsleWetness = 0.6f, FlatMost = 0.08f, SlopeLeast = 0.1f, SlopeMost = 0.5f, InlandLeast = 60f, ShoreMost = 40f, SummitAround = 40f, WaterNear = 12f, SightLeast = 6f, SightMost = 30f;

    public static readonly ValleyCircle[] Circles =
    {
        new ValleyCircle(-810f, 595f, 190f, 390f),
        new ValleyCircle(-285f, 825f, 300f, 190f),
        new ValleyCircle(795f, 390f, 200f, 175f),
        new ValleyCircle(-865f, -430f, 200f, 500f),
        new ValleyCircle(-445f, -795f, 255f, 270f),
    };

    public readonly Biome biome;
    public readonly IslandNature nature;
    public readonly Color[] outside;
    public readonly List<ValleyPlace> places = new();
    IsleFileGround ground;

    public void Wear(string folder = null) => ground = folder != null && WornKept.Read(folder, ground) is { } kept ? kept : WornValley.Of(ground, places.ConvertAll(p => p.at));

    public void Floor() => ground = ValleyFloor.Of(ground, RiverIn(ground));

    public static bool Dressed(MadeLook look) => look == MadeLook.Beach || look == MadeLook.Low || look == MadeLook.Mid || look == MadeLook.Field;

    public static bool InTheValley(Vector2 local) => Mathf.Abs(local.x) <= ValleyHalf && Mathf.Abs(local.y) <= ValleyHalf;

    public static float Warmth => IslandRecipe.WarmthAt(IslandPlan.ValleyCentre.y);

    public static float Strangeness => IslandRecipe.StrangenessAt(IslandPlan.ValleyCentre.x, IslandPlan.ValleyCentre.y);

    public static Biome BiomeOf()
    {
        Biome best = null;
        float most = float.MinValue;
        foreach (var b in Biomes.All)
        {
            float fit = b.Fit(Warmth, IsleWetness, Strangeness);
            if (fit > most)
            {
                most = fit;
                best = b;
            }
        }
        return best;
    }

    public ValleyIsleDress(IsleFileGround ground)
    {
        this.ground = ground;
        biome = BiomeOf();
        var recipe = IslandRecipe.Of(biome, Seed, IslandScale.Large);
        nature = IslandNature.For(recipe, SiteSize.Large);
        outside = new Color[IsleFileGround.Plain.Length];
        for (int k = 0; k < outside.Length; k++)
        {
            var look = (MadeLook)k;
            outside[k] = Dressed(look) ? biome.Look(MadeGround.GroundOf(look)).colour : IsleFileGround.Plain[k];
        }
        var used = new HashSet<string>();
        for (int c = 0; c < Circles.Length; c++)
        {
            var place = Lay(c, used);
            if (place == null) continue;
            used.Add(place.Id);
            places.Add(place);
        }
    }

    public const int Seed = 1728;

    public IsleFileGround Ground => ground.Dressed(outside, ValleyHalf, Blend);

    public static ValleyIsleDress Of(IsleFileGround ground) => new ValleyIsleDress(ground);

    public static ValleyIsleDress HandIn(IslandWorld world, string folder, bool river = false, bool worn = false, ValleyRock rock = ValleyRock.Broken)
    {
        var dress = Of(IsleFileGround.Read(folder).AsItLies(river));
        if (worn) dress.Wear(river && !IsleFileGround.Coast ? folder : null);
        if (worn && river) dress.Floor();
        var under = dress.Ground;
        if (!river)
        {
            world.ValleyGround = under;
            return dress;
        }
        if (worn) (under.rock, under.rockFile) = (rock, rock == ValleyRock.Broken ? System.IO.Path.Combine(folder, WornRockKept.Name) : null);
        var rivered = Rivered(under, worn && rock == ValleyRock.Broken);
        if (worn)
            WornValleyCliffs.ByTheRiver(rivered.land, under.Look(MadeLook.Cliff), rock);
        world.ValleyPlanted = worn ? ValleyPlanted.Hand(rivered, under, dress) : null;
        world.ValleyGround = rivered;
        return dress;
    }

    static RiverLand RiverIn(IsleFileGround ground, bool broken = false) => ValleyRiver.Of(ground.HeightAt, p => ground.GroundAt(p) == MadeLook.Sea, broken);

    public static RiverGround Rivered(IsleFileGround ground, bool broken = false) => new RiverGround(ground, RiverIn(ground, broken));

    ValleyPlace Lay(int c, HashSet<string> used)
    {
        var circle = Circles[c];
        var cells = new List<Vector2>();
        for (float y = circle.middle.y - circle.half.y; y <= circle.middle.y + circle.half.y; y += Step)
            for (float x = circle.middle.x - circle.half.x; x <= circle.middle.x + circle.half.x; x += Step)
            {
                var p = new Vector2(x, y);
                if (circle.Holds(p) && !InTheValley(p)) cells.Add(p);
            }
        ValleyPlace best = null;
        float bestScore = 0f;
        foreach (var s in SiteTypes.All)
        {
            if (s.tier == SiteTier.Great || s.work != SiteWork.None || used.Contains(s.id) || !s.Suits(biome, Strangeness, SiteSize.Large)) continue;
            Try(c, cells, NeedOf(s.need), s.radius, s.tier == SiteTier.Major ? MajorWeight : MinorWeight, s, null, ref best, ref bestScore);
        }
        foreach (var s in SightTypes.All)
        {
            if (used.Contains(s.id) || s.flat || !Suits(s)) continue;
            Try(c, cells, NeedOf(s.place), Mathf.Clamp(s.size * 0.5f, SightLeast, SightMost), SightWeight, null, s, ref best, ref bestScore);
        }
        return best;
    }

    bool Suits(SightType s)
    {
        if (Strangeness < s.strangeFrom - 0.15f || Strangeness > s.strangeTo + 0.15f) return false;
        if (s.biomes.Length == 0) return true;
        foreach (var b in s.biomes)
            if (b == biome.id) return true;
        return false;
    }

    enum Need
    {
        None,
        Summit,
        Slope,
        Flat,
        Inland,
        Shore,
        Cliff,
        Lake,
        River,
    }

    static Need NeedOf(SiteNeed need) => need switch
    {
        SiteNeed.Anywhere => Need.Inland,
        SiteNeed.Summit => Need.Summit,
        SiteNeed.Slope => Need.Slope,
        SiteNeed.Flat => Need.Flat,
        SiteNeed.Inland => Need.Inland,
        SiteNeed.Shore => Need.Shore,
        SiteNeed.Cliff => Need.Cliff,
        SiteNeed.Lake => Need.Lake,
        _ => Need.None,
    };

    static Need NeedOf(SightPlace place) => place switch
    {
        SightPlace.Summit => Need.Summit,
        SightPlace.Ridge => Need.Summit,
        SightPlace.Slope => Need.Slope,
        SightPlace.Hollow => Need.Flat,
        SightPlace.Inland => Need.Inland,
        SightPlace.Lake => Need.Lake,
        SightPlace.River => Need.River,
        SightPlace.Shore => Need.Shore,
        SightPlace.Cliff => Need.Cliff,
        _ => Need.None,
    };

    void Try(int c, List<Vector2> cells, Need need, float radius, float weight, SiteType site, SightType sight, ref ValleyPlace best, ref float bestScore)
    {
        if (need == Need.None) return;
        int suiting = 0;
        Vector2 nearest = default;
        float nearestAway = float.MaxValue;
        foreach (var p in cells)
        {
            if (!Meets(need, p) || !Clear(c, p, radius, need)) continue;
            suiting++;
            float away = (p - Circles[c].middle).sqrMagnitude;
            if (away < nearestAway)
            {
                nearestAway = away;
                nearest = p;
            }
        }
        if (suiting == 0) return;
        float score = weight + suiting / (float)cells.Count;
        if (score <= bestScore) return;
        bestScore = score;
        best = new ValleyPlace { circle = c, site = site, sight = sight, at = nearest, radius = radius };
    }

    bool Clear(int c, Vector2 at, float radius, Need need)
    {
        for (int k = 0; k <= 8; k++)
        {
            var p = k == 8 ? at : at + new Vector2(Mathf.Cos(k * Mathf.PI / 4f), Mathf.Sin(k * Mathf.PI / 4f)) * radius;
            if (!Circles[c].Holds(p) || InTheValley(p)) return false;
            var look = ground.GroundAt(p);
            if (look == MadeLook.Sea) return false;
            if (need != Need.Lake && need != Need.River && MadeLooks.Water(look)) return false;
        }
        return true;
    }

    float Slope(Vector2 p)
    {
        float h = Step * 0.5f;
        float dx = ground.HeightAt(p + new Vector2(h, 0f)) - ground.HeightAt(p - new Vector2(h, 0f));
        float dy = ground.HeightAt(p + new Vector2(0f, h)) - ground.HeightAt(p - new Vector2(0f, h));
        return new Vector2(dx, dy).magnitude / Step;
    }

    bool Near(Vector2 p, MadeLook want)
    {
        for (int k = 0; k < 8; k++)
            if (ground.GroundAt(p + new Vector2(Mathf.Cos(k * Mathf.PI / 4f), Mathf.Sin(k * Mathf.PI / 4f)) * WaterNear) == want) return true;
        return false;
    }

    bool Meets(Need need, Vector2 p)
    {
        var look = ground.GroundAt(p);
        if (look == MadeLook.Sea || MadeLooks.Water(look)) return false;
        float h = ground.Shape(p, out _, out _, out float ashore);
        switch (need)
        {
            case Need.Summit:
                for (int k = 0; k < 8; k++)
                    if (ground.HeightAt(p + new Vector2(Mathf.Cos(k * Mathf.PI / 4f), Mathf.Sin(k * Mathf.PI / 4f)) * SummitAround) > h) return false;
                return look != MadeLook.Cliff;
            case Need.Slope:
                float s = Slope(p);
                return s >= SlopeLeast && s <= SlopeMost && look != MadeLook.Cliff;
            case Need.Flat:
                return Slope(p) <= FlatMost && (look == MadeLook.Low || look == MadeLook.Mid || look == MadeLook.Field);
            case Need.Inland:
                return ashore >= InlandLeast && look != MadeLook.Cliff && look != MadeLook.Beach;
            case Need.Shore:
                return ashore <= ShoreMost && look == MadeLook.Beach;
            case Need.Cliff:
                return look != MadeLook.Cliff && Near(p, MadeLook.Cliff);
            case Need.Lake:
                return Near(p, MadeLook.Lake);
            case Need.River:
                return Near(p, MadeLook.River);
        }
        return false;
    }
}
