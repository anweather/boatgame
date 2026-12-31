using System.Collections.Generic;
using UnityEngine;

// The sounds of the things that were new and silent (what one hears): each asked for by its name, how loud it is at its source, from where it begins to fall, where it is gone, and how much it matters when more sounds than the game allows are wanted at once (the least goes first; a sound not named here matters as Usual). Whoever has the thing says when and where, and hands it to Play with where the ears are; the sound module makes it (HereRecipes). A sound crosses the air at SoundSpeed and a heavy tread crosses the rock at RockSpeed, so it is felt before it is heard.
public struct HeardThing
{
    public string name;
    public Vector3 at;
    public float loud, pitch, late;
}

public static class HeardHere
{
    public const string Tread = "Ground: under a tread", Pool = "Pool: shivers", Ferns = "Ferns: brushed", SealBreath = "Seal: breathes", SealMoan = "Seal: moans", SeaLionBark = "Sea lion: barks", Canoe = "Canoe: knocks", CaskBumps = "Cask: against the side", CaskRolls = "Cask: rolls over", Mast = "Mast: groans", RockSurf = "Rock: the swell breaks on it", RockBird = "Rock: a bird calls", FisherCalls = "Fisher: answers a hail";
    public const string RoofLifts = "Roof: lifts", RoofTears = "Roof: tears", HouseFalls = "House: goes down", Drips = "Morning: drips", Settles = "Morning: a timber settles", Plank = "Plank: under a foot", Shallows = "Feet: in the shallows", Asleep = "Asleep: a breath", Cable = "Ship: at her cable", Mallet = "Mallet: on a post", OneCoin = "Palm: a coin", FewCoins = "Palm: coins", Frog = "Frog: calls";
    public const float SoundSpeed = 343f, RockSpeed = 1800f;
    public const int Usual = 5, AFew = 4;

    public readonly struct Way
    {
        public readonly string name, group;
        public readonly float loud, near, far;
        public readonly int matters;

        public Way(string name, string group, float loud, float near, float far, int matters)
        {
            this.name = name;
            this.group = group;
            this.loud = loud;
            this.near = near;
            this.far = far;
            this.matters = matters;
        }
    }

    public static readonly Way[] Ways =
    {
        new(Tread, "Beast", 0.8f, 40f, 330f, 7),
        new(Pool, "Beast", 0.34f, 2f, 16f, 6),
        new(Ferns, "Beast", 0.5f, 5f, 60f, 8),
        new(SealBreath, "Ashore", 0.62f, 9f, 90f, 3),
        new(SealMoan, "Ashore", 0.62f, 22f, 420f, 4),
        new(SeaLionBark, "Ashore", 0.85f, 24f, 560f, 5),
        new(Canoe, "Afloat", 0.72f, 13f, 230f, 6),
        new(CaskBumps, "Afloat", 0.55f, 4f, 45f, 6),
        new(CaskRolls, "Afloat", 0.34f, 3f, 40f, 3),
        new(Mast, "Afloat", 0.75f, 16f, 420f, 6),
        new(RockSurf, "Afloat", 1f, 40f, 900f, 6),
        new(RockBird, "Afloat", 0.8f, 34f, 640f, 5),
        new(FisherCalls, "Afloat", 0.85f, 24f, 420f, 7),
        new(RoofLifts, "Ruin", 1f, 125f, 520f, 9),
        new(RoofTears, "Ruin", 1f, 50f, 640f, 9),
        new(HouseFalls, "Ruin", 1f, 60f, 760f, 9),
        new(Drips, "Ruin", 0.3f, 2.5f, 26f, 1),
        new(Settles, "Ruin", 0.42f, 5f, 90f, 4),
        new(Plank, "Aboard", 0.5f, 4f, 70f, 4),
        new(Shallows, "Aboard", 0.5f, 8f, 60f, 3),
        new(Asleep, "Aboard", 0.16f, 1.2f, 7f, 2),
        new(Cable, "Aboard", 0.45f, 9f, 80f, 3),
        new(Mallet, "Ashore", 0.85f, 19f, 360f, 4),
        new(OneCoin, "Trade", 0.42f, 1.2f, 14f, 7),
        new(FewCoins, "Trade", 0.5f, 1.2f, 16f, 7),
        new(Frog, "Ashore", 0.42f, 5f, 120f, 2),
    };

    static readonly Dictionary<string, Way> byName = Read();

    static Dictionary<string, Way> Read()
    {
        var all = new Dictionary<string, Way>();
        foreach (var w in Ways) all[w.name] = w;
        return all;
    }

    public static string InThePalm(int coins) => coins == 1 ? OneCoin : FewCoins;

    public static bool Has(string name) => byName.ContainsKey(name);

    public static Way Of(string name) => byName[name];

    public static int Matters(string name) => byName.TryGetValue(name, out var w) ? w.matters : Usual;

    public static float Late(string name, float metres) => metres / (name == Tread ? RockSpeed : SoundSpeed);

    public static float Heard(string name, float metres) => Has(name) ? Of(name).loud * WhaleHeard.Fall(metres, Of(name).near, Of(name).far) : 0f;

    public static bool Reaches(in HeardThing h, Vector3 ear) => (h.at - ear).magnitude < Of(h.name).far;

    public static void Play(in HeardThing h, Vector3 ear)
    {
        if (!Reaches(h, ear)) return;
        var w = Of(h.name);
        Sounds.Once(h.name, h.at, w.loud * h.loud, h.pitch, w.near, w.far, late: h.late + Late(h.name, (h.at - ear).magnitude));
    }

    public static void Play(List<HeardThing> heard, Vector3 origin, Vector3 ear)
    {
        foreach (var h in heard)
        {
            var there = h;
            there.at += origin;
            Play(there, ear);
        }
        heard.Clear();
    }
}

public sealed class SeaLionTold
{
    public System.Action<string> told;
    public System.Func<int, float> loud;
}
