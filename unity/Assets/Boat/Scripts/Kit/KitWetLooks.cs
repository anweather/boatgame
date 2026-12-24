using System.Collections.Generic;

// Which stuff each of the kit's looks is when it rains (#1110; WetStuff has the numbers): by the paint it is drawn in, but for the looks that are drawn in one stuff's paint and are another's (a mushroom's skin in shell's, limewash in stone's, garden leaves in cloth's: a shared look's here, a city's own said with it, CityLook.Wets), and what is lit from within or already water, which no rain changes. A worn, sheltered or indoor form of a look is the look's own stuff. Plain C#, built in the core.
public static class KitWetLooks
{
    static readonly Dictionary<string, WetStuff> byPaint = new()
    {
        { "WornPlank", WetStuff.RawWood }, { "FreshPlank", WetStuff.RawWood }, { "Log", WetStuff.RawWood }, { "Pole", WetStuff.RawWood }, { "Adzed", WetStuff.RawWood },
        { "Sealed", WetStuff.SealedWood }, { "Tarred", WetStuff.SealedWood },
        { "Rope", WetStuff.Rope }, { "Thatch", WetStuff.Thatch }, { "Mat", WetStuff.Reed }, { "Stone", WetStuff.Masonry },
        { "Cloth", WetStuff.Cloth }, { "Sail", WetStuff.Cloth }, { "Opening", WetStuff.Dry }, { "Resin", WetStuff.Shell }, { "Flax", WetStuff.Leaf },
        { "Shell", WetStuff.Shell }, { "Earth", WetStuff.Earth }, { "Fish", WetStuff.Shell },
    };

    static readonly Dictionary<string, WetStuff> byLook = Told(
        (WetStuff.Dry, new[] { CityLooks.Opening, CityLooks.Window, CityLooks.Glow, CityLooks.SmokeHole, CityLooks.Ember, CityLooks.HomeFire, CityLooks.Lining, CityLooks.Smoked, CityLooks.EarthFloor, CityLooks.Soot, CityLooks.HomeFlameLow, CityLooks.HomeFlameHigh, CityLooks.LampFlame, CityLooks.FireLight, CityLooks.WarmPane, CityLooks.OilPane, CityLooks.MilkPool, CityLooks.FreshWater, CityLooks.Tidepool, CityLooks.Missing }),
        (WetStuff.CapSkin, new[] { CityLooks.CapSkin, CityLooks.CapCrown, CityLooks.CapRim, CityLooks.CapBrown }),
        (WetStuff.CapFlesh, new[] { CityLooks.CapGill, CityLooks.CapFoot }),
        (WetStuff.Plaster, new[] { CityLooks.Limewash, CityLooks.OldLimewash, CityLooks.Cob }),
        (WetStuff.Leaf, new[] { CityLooks.Leafage, CityLooks.Grass, CityLooks.CliffTurf, CityLooks.Turf, CityLooks.Moss, CityLooks.Herb, CityLooks.PalmLeaf, CityLooks.Flame, CityLooks.FlameDeep, CityLooks.FlameGold }),
        (WetStuff.Rope, new[] { CityLooks.OldRope, CityLooks.GreatRope, CityLooks.RopeLay, CityLooks.BarkCord, CityLooks.Net }),
        (WetStuff.RawWood, new[] { CityLooks.TroddenPlank, CityLooks.HullBleached, CityLooks.HullBrown, CityLooks.OldRed }),
        (WetStuff.SealedWood, new[] { CityLooks.HullTar, CityLooks.HullOldTar, CityLooks.Gilding }),
        (WetStuff.Tile, new[] { CityLooks.Slate, CityLooks.Clay }));

    static Dictionary<string, WetStuff> Told(params (WetStuff stuff, string[] looks)[] said)
    {
        var d = new Dictionary<string, WetStuff>();
        foreach (var (stuff, looks) in said)
            foreach (string look in looks) d.Add(look, stuff);
        return d;
    }

    public static IEnumerable<string> Named => byLook.Keys;

    public static WetStuff Of(string look)
    {
        string plain = KitMesh.Unworn(KitMesh.Unsheltered(KitMesh.Outdoors(look)));
        return CityLooks.Of(plain)?.Stuff ?? (byLook.TryGetValue(plain, out var told) ? told : byPaint[KitMesh.PaintOf(plain)]);
    }

    public static WetStuff Of(KitLook paint) => byPaint[paint.ToString()];
}
