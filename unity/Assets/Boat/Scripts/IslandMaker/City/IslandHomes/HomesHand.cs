using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// A people's hand on the ordinary islands (HomesHand): what the maker of a farmstead, a hamlet or a small village asks of the people who live there: which houses and works they raise and how large (HomesLot), who lives in each, where a house's door is, whether the game's feet can live there yet (InPlay: not the stilt people's, whose high floors have no deck a body can stand on), what the first three raise on the brow of a hill that hides them from the sea (Mark), what they keep as the one odd thing of a place, how what stands between the houses is made, what they wear, and the one thing that stands on the brow of the hill over an inland farmstead, to be seen from a boat (Brow). After dark a place shows one lamp, the landing's (Dark takes the rest, where only a picture is made: OneLight; the game keeps the doors' lamps and lights them near). A country people is its city's cousin: the city's own stuff and shapes, smaller, older and mended. HomesHands is the list of them.
public enum HomesPart { Home, Barn, Store, Work }

public sealed class HomesLot
{
    public const string BoatHouse = "boat house";
    public string kit, form, trade, called;
    public HomesPart part = HomesPart.Home;
    public float wide, deep, high;
    public Standing standing = Standing.Low;
    public int grown, children, old;

    public int People => grown + children + old;
}

public sealed class HomesOdd
{
    public string name, told;
    public HomesPlace place;
    public float reach = 1.6f, high = 3f;
    public Action<KitRecipe, int> make;
}

public enum HomesPlace { Height, Shore, Heart }

public abstract class HomesHand
{
    public abstract string People { get; }

    public virtual string Keeps => "Goose";

    public virtual bool TiesThem => false;

    public virtual bool KeepsDark => false;
    public abstract string Country { get; }
    public abstract PlaceKit Kit { get; }
    public abstract PlaceGlow[] Glows { get; }
    public abstract PersonDress Dress { get; }
    public abstract string[] Cloths { get; }
    public abstract (string name, string shown)[] Goods { get; }
    public abstract string[] Finds { get; }
    public abstract IReadOnlyList<HomesOdd> Odd { get; }
    public abstract List<HomesLot> Lots(HomesKind kind, int homes, int seed);
    public abstract SettlementBuilding Building(HomesHouse h, int seed, string biome);
    public abstract void Lay(HomesLaying l);
    public virtual bool InPlay => true;
    public virtual bool Marked => false;
    public virtual void Mark(KitRecipe r, int seed) { }
    public virtual float DoorOff(HomesHouse h) => 0f;
    public virtual HomesOdd Brow => null;
    public virtual bool Squared => false;

    public const string SeaLamp = "the landing's lamp";

    public static bool OneLight;

    public static int Dark(KitRecipe r) => !OneLight ? 0 : r.glows.RemoveAll(g => g.shape != SolidShape.Box && g.look != CityLooks.SmokeHole && !g.look.StartsWith("kit.homeflame"));

    protected static PlaceKit Kept(string[] kinds, Func<SettlementBuilding, Func<Vector2, float>, KitRecipe> make) => new(kinds, (h, below) =>
    {
        var r = make(h, below);
        lock (r.glows)
        {
            Dark(r);
            if (h.household.lived) HouseMats.Lay(r, h.household.people, () => make(h, below));
        }
        return r;
    }, b => $"{b.household.name}: {b.household.use}", b => new[] { b.household.use, b.wall });

    public virtual KitRecipe Piece(string type, int seed) => new(People, type, BuildingRole.Street, false, 1f, 1f, seed);
}

public static class HomesHands
{
    public static readonly HomesHand[] All = { new CountryBone(), new CountryChalk(), new CountryHulks(), new CountryGiant(), new CountryCone(), new CountryCliff(), new CountryCaps(), new CountryGrid(), new CountryStilt() };

    public static HomesHand Of(string people) => Array.Find(All, h => h.People == people);

    public static readonly string[] Names = { "Runa", "Osla", "Tarn", "Veli", "Hesk", "Mirra", "Jorun", "Sten", "Alda", "Brek", "Eyra", "Falk", "Gerd", "Hollin", "Ivo", "Jass", "Keld", "Liv", "Morv", "Nessa", "Orm", "Pike", "Ragna", "Signe", "Tove", "Ulf", "Wyn", "Yrsa", "Anker", "Dunna", "Corrin", "Emmer" };

    public static float U(int seed, int k, int salt) => 0.5f + 0.5f * KitNoise.Hash(seed, k, salt);

    public static int Pick(int seed, int k, int salt, int of) => Mathf.Min(of - 1, (int)(U(seed, k, salt) * of));

    public static void Name(List<HomesLot> lots, int seed)
    {
        int first = Pick(seed, 1, 9751, Names.Length);
        for (int i = 0; i < lots.Count; i++) lots[i].called = lots[i].part == HomesPart.Home ? $"{Names[(first + i * 5) % Names.Length]} the {lots[i].trade}'s" : $"the {lots[i].trade}";
        foreach (var twice in lots.GroupBy(l => l.called).Where(g => g.Count() > 1))
            foreach (var (l, k) in twice.Select((l, k) => (l, k)).Skip(1)) l.called = $"{l.called.Replace("the ", "the other ")}{(k > 1 ? $" {k}" : "")}";
    }

    public static void Household(HomesLot l, int seed, int k)
    {
        float u = U(seed, k, 9753);
        l.grown = u < 0.18f ? 1 : 2;
        l.children = u is > 0.3f and < 0.62f ? 1 : u >= 0.62f ? 2 : 0;
        l.old = U(seed, k, 9755) < 0.3f || l.grown == 1 && l.children == 0 && U(seed, k, 9757) < 0.6f ? 1 : 0;
        if (l.People > 4) l.old = 0;
    }

    public const int PeopleMost = 30;

    public static void Few(List<HomesLot> lots)
    {
        for (int k = lots.Count - 1; lots.Sum(l => l.People) > PeopleMost; k = k > 0 ? k - 1 : lots.Count - 1)
            if (lots[k].children > 1) lots[k].children--;
            else if (lots[k].grown > 1) lots[k].grown--;
            else if (lots.All(l => l.children <= 1 && l.grown <= 1)) break;
    }
}
