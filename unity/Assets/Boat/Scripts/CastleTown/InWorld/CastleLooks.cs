using System.Collections.Generic;
using UnityEngine;

// What the castle town's stuffs are drawn with in the game (#1824): each a look of the building kit whose painting the material library keeps (KitGrain), in a few tones of the town's own near by, and one palette of its colours for whatever is farther off or has no painting.
public sealed class CastleLooks
{
    public const int Tones = 4, RoomTones = 14, Palette = 256;
    public const string Plain = CityLooks.Stone, Water = CityLooks.FreshWater, Lamp = CityLooks.OiledLamp;

    public static string Of(CastleStuff stuff) => stuff switch
    {
        CastleStuff.Ashlar => CityLooks.DressedCourse,
        CastleStuff.Rubble or CastleStuff.Rock => CityLooks.RoughCourse,
        CastleStuff.Plaster => CityLooks.Limewash,
        CastleStuff.Timber => CityLooks.DarkWood,
        CastleStuff.Slate => CityLooks.ShellOld,
        CastleStuff.Tile => CityLooks.ShellNew,
        CastleStuff.Thatch or CastleStuff.Corn => CityLooks.Combed,
        CastleStuff.Planks or CastleStuff.Boards => CityLooks.OldPlank,
        CastleStuff.Glass => CityLooks.LeadedPane,
        CastleStuff.Cloth => CityLooks.Linen,
        CastleStuff.Leaf => CityLooks.Leaf,
        CastleStuff.Earth or CastleStuff.Gravel => CityLooks.SporeEarth,
        CastleStuff.Setts => CityLooks.SarsenFoot,
        CastleStuff.Flags => CityLooks.ChalkStep,
        CastleStuff.Straw => CityLooks.OldThatch,
        CastleStuff.Grass => CityLooks.Turf,
        CastleStuff.Water => Water,
        CastleStuff.Lamp => Lamp,
        _ => Plain,
    };

    public static float Size(CastleStuff stuff) => stuff switch
    {
        CastleStuff.Ashlar => 1.25f,
        CastleStuff.Setts => 0.5f,
        CastleStuff.Rubble => 0.65f,
        _ => 1f,
    };

    public const float LampsTake = 6f;

    public static float Burns(float was, bool byDay, float seconds) => was < 0f ? byDay ? 0f : 1f : Mathf.MoveTowards(was, byDay ? 0f : 1f, seconds / LampsTake);

    public static bool AtEveryDistance(string look) => look is Water or Lamp;

    public static bool SeenWell(CastleStuff stuff) => stuff is CastleStuff.Ashlar or CastleStuff.Slate or CastleStuff.Rubble or CastleStuff.Tile or CastleStuff.Setts;

    readonly Dictionary<string, List<Color32>> tones = new();
    readonly List<Color32> palette;
    readonly Dictionary<(string, int), int> placed = new();
    readonly Dictionary<int, int> inPalette = new();

    public IReadOnlyList<Color32> Colours => palette;
    public Color32 Tone(string look, int k) => tones[look][k];

    public CastleLooks(IEnumerable<CastleFace> faces, bool rooms)
    {
        var all = new Dictionary<int, float>();
        var of = new Dictionary<string, Dictionary<int, float>>();
        foreach (var f in faces)
        {
            if (f.room > 0 != rooms) continue;
            int key = Key(Worn(f));
            float much = 0.02f + Vector3.Cross(f.b - f.a, f.c - f.a).magnitude;
            all[key] = all.GetValueOrDefault(key) + much;
            string look = Of(f.stuff);
            if (look == Plain) continue;
            if (!of.TryGetValue(look, out var its)) of[look] = its = new Dictionary<int, float>();
            its[key] = its.GetValueOrDefault(key) + much;
        }
        palette = Picked(all, Palette);
        foreach (var (look, its) in of) tones[look] = Picked(its, rooms ? RoomTones : Tones);
    }

    static int Key(Color32 c) => (c.r >> 2) << 12 | (c.g >> 2) << 6 | c.b >> 2;

    static Color32 Colour(int key) => new((byte)((key >> 12) * 4 + 2), (byte)((key >> 6 & 63) * 4 + 2), (byte)((key & 63) * 4 + 2), 255);

    public static Color32 Worn(in CastleFace f)
    {
        float wear = (f.wa + f.wb + f.wc + f.wd) * 0.25f - CastleMason.Plain, damp = 1f - 0.32f * Mathf.Clamp01(wear / 100f), moss = 0.45f * Mathf.Clamp01(-wear / 100f);
        byte Of(byte own, float green) => (byte)Mathf.Clamp(Mathf.Lerp(own * damp, green, moss), 0f, 255f);
        return new Color32(Of(f.tint.r, 74f), Of(f.tint.g, 86f), Of(f.tint.b, 48f), 255);
    }

    static float Apart(Color32 a, Color32 b)
    {
        float r = a.r - b.r, g = a.g - b.g, l = a.b - b.b;
        return r * r + 1.6f * g * g + 0.7f * l * l;
    }

    static List<Color32> Picked(Dictionary<int, float> from, int most)
    {
        var keys = new List<int>(from.Keys);
        keys.Sort((a, b) => from[b] != from[a] ? from[b].CompareTo(from[a]) : a.CompareTo(b));
        var picked = new List<Color32>();
        var off = new float[keys.Count];
        System.Array.Fill(off, 4000f);
        while (picked.Count < most && picked.Count < keys.Count)
        {
            int best = 0;
            float worst = -1f;
            for (int k = 0; k < keys.Count; k++)
                if (off[k] * Mathf.Sqrt(from[keys[k]]) is var bad && bad > worst) (best, worst) = (k, bad);
            if (worst <= 0f) break;
            picked.Add(Colour(keys[best]));
            for (int k = 0; k < keys.Count; k++) off[k] = Mathf.Min(off[k], Apart(Colour(keys[k]), picked[^1]));
        }
        return picked;
    }

    static int Nearest(List<Color32> among, Color32 to)
    {
        int best = 0;
        for (int k = 1; k < among.Count; k++)
            if (Apart(among[k], to) < Apart(among[best], to)) best = k;
        return best;
    }

    public int ToneOf(string look, Color32 colour)
    {
        var key = (look, Key(colour));
        return placed.TryGetValue(key, out int known) ? known : placed[key] = Nearest(tones[look], Colour(key.Item2));
    }

    public int InPalette(Color32 colour)
    {
        int key = Key(colour);
        return inPalette.TryGetValue(key, out int known) ? known : inPalette[key] = Nearest(palette, Colour(key));
    }
}
