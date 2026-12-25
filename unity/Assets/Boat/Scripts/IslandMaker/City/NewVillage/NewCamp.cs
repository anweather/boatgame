using System.Collections.Generic;
using UnityEngine;

// The camp of the first days on the new island (S09, D8): by the landing, over where the surf runs up and off the way to the village's ground, one fire with its seats and round it the sails, each a sail over two spars: its high edge on the spars toward the fire, its low edge pegged down behind, mats under it. A household keeps together under one sail and small ones share. Beside it what was saved is stacked, and the timber the crew brings. A sleeping place for each of the 24. Plain data, the same for the same ground.
public enum SavedThing { Nets, Loom, Cloth, SeedNuts, Food, Chest, Canoes }

public sealed class CampSleeper
{
    public int hut;
    public HomeAge age;
    public Vector2 at;
    public float facing;
}

public sealed class CampSail
{
    public Vector2 at;
    public float turn, wide, deep, high, low;
    public readonly List<int> huts = new();
    public readonly List<CampSleeper> sleepers = new();

    public CampSail Raised(float share)
    {
        var so = new CampSail { at = at, turn = turn, wide = wide, deep = deep, high = Mathf.Lerp(low * 0.5f, high, share), low = Mathf.Lerp(low * 0.5f, low, share) };
        so.huts.AddRange(huts);
        return so;
    }

    public Vector2 Front => HomeVillageSite.Compass(turn);

    public Vector2 Across => new(Front.y, -Front.x);

    public Vector2 World(float across, float front) => at + Across * across + Front * front;

    public Vector2 Spar(int side) => World(side * wide * 0.5f, deep * 0.5f);

    public Vector2 Peg(int side) => World(side * wide * 0.5f, -deep * 0.5f);

    public bool Covers(Vector2 p, float slack = 0f)
    {
        var d = p - at;
        return Mathf.Abs(Vector2.Dot(d, Across)) <= wide * 0.5f + slack && Mathf.Abs(Vector2.Dot(d, Front)) <= deep * 0.5f + slack;
    }
}

public sealed class CampStack
{
    public SavedThing thing;
    public Vector2 at, half;
    public float turn;
}

public sealed class NewCamp
{
    public const int MostUnderASail = 5;
    public const float SleeperWide = 0.66f, SleeperLong = 1.9f, SailSpare = 0.5f, SailDeep = 2.6f, SailHigh = 1.9f, SailLow = 0.35f, SailsOut = 6.4f, SailsApart = 50f, Round = 9.5f, StacksOut = 7.2f, SeatOut = 2.2f, TideLine = 1.6f;

    public Vector2 fire;
    public float facing;
    public readonly List<CampSail> sails = new();
    public readonly List<CampStack> stacks = new();
    public readonly List<Vector2> seats = new();
    public Vector2 timber;

    public static List<List<int>> Shared(IReadOnlyList<HomeHutPlace> huts)
    {
        var order = new List<int>();
        for (int i = 0; i < huts.Count; i++)
            if (People(huts[i]) > 0) order.Add(i);
        order.Sort((a, b) => People(huts[b]) != People(huts[a]) ? People(huts[b]).CompareTo(People(huts[a])) : a.CompareTo(b));
        var groups = new List<List<int>>();
        foreach (int i in order)
        {
            var with = groups.Find(g =>
            {
                int n = People(huts[i]);
                foreach (int k in g) n += People(huts[k]);
                return n <= MostUnderASail;
            });
            if (with == null) groups.Add(with = new List<int>());
            with.Add(i);
        }
        return groups;
    }

    static int People(HomeHutPlace h) => h.grown + h.old + h.children;

    public static NewCamp Pitch(Vector2 fire, float facing, IReadOnlyList<HomeHutPlace> huts)
    {
        var camp = new NewCamp { fire = fire, facing = facing };
        var groups = Shared(huts);
        for (int k = 0; k < groups.Count; k++)
        {
            float a = facing + 180f + (k - (groups.Count - 1) * 0.5f) * SailsApart;
            int people = 0;
            foreach (int i in groups[k]) people += People(huts[i]);
            var sail = new CampSail { at = fire + HomeVillageSite.Compass(a) * SailsOut, turn = a + 180f, wide = people * SleeperWide + SailSpare, deep = SailDeep, high = SailHigh, low = SailLow };
            sail.huts.AddRange(groups[k]);
            int n = 0;
            foreach (int i in groups[k])
                for (int p = 0; p < People(huts[i]); p++, n++)
                    sail.sleepers.Add(new CampSleeper
                    {
                        hut = i, age = p < huts[i].grown ? HomeAge.Grown : p < huts[i].grown + huts[i].old ? HomeAge.Old : HomeAge.Child,
                        at = sail.World((n - (people - 1) * 0.5f) * SleeperWide, 0f), facing = sail.turn,
                    });
            camp.sails.Add(sail);
        }
        for (int k = 0; k < 3; k++) camp.seats.Add(fire + HomeVillageSite.Compass(facing + (k - 1) * 100f) * SeatOut);
        var things = new[] { SavedThing.Chest, SavedThing.Food, SavedThing.SeedNuts, SavedThing.Cloth, SavedThing.Loom, SavedThing.Nets };
        for (int k = 0; k < things.Length; k++)
        {
            float a = facing - 43f + 14.5f * k;
            camp.stacks.Add(new CampStack { thing = things[k], at = fire + HomeVillageSite.Compass(a) * StacksOut, half = Half(things[k]), turn = a });
        }
        camp.timber = fire + HomeVillageSite.Compass(facing + 46f) * StacksOut;
        return camp;
    }

    public static Vector2 Half(SavedThing t) => t switch
    {
        SavedThing.Loom => new Vector2(0.8f, 0.4f),
        SavedThing.Nets => new Vector2(0.75f, 0.6f),
        SavedThing.Food => new Vector2(0.7f, 0.5f),
        SavedThing.Chest => new Vector2(0.45f, 0.3f),
        _ => new Vector2(0.55f, 0.45f),
    };

    public static string Words(SavedThing t) => t switch
    {
        SavedThing.Nets => "the nets",
        SavedThing.Loom => "the loom",
        SavedThing.Cloth => "its cloth",
        SavedThing.SeedNuts => "the seed nuts",
        SavedThing.Food => "the food",
        SavedThing.Chest => "the village's chest",
        _ => "the canoes",
    };

    public IEnumerable<CampSleeper> Sleepers()
    {
        foreach (var s in sails)
            foreach (var p in s.sleepers) yield return p;
    }
}
