using System.Collections.Generic;
using UnityEngine;

// The second level of a city that lives among great caps (#1794, CityPlan.above): the land is one height at a place, so what lies over the streets is told here by its own heights, laid over the ground's net and never cut into it. Every great cap of the city's wood with the height of its foot (landing over nought: a deck lies round its stem that high over the foot; stair: a stair winds up to it), the bridges from deck to deck, the rooms hung on the decks' outer edges with their doors to the deck, and the queen, whose own stair goes on from her deck to a gallery under her cap. Plain numbers, kept with the island.
public sealed class GreatStem
{
    public string name;
    public Vector2 at, lean;
    public float round, high, reach, dome, landing;
    public bool stair;

    public const float LaneOff = CapLanding.LaneRound;
    CapTree tree;

    public CapTree Tree => tree ??= new CapTree(name, at.x, at.y, round, high, reach, dome, landing, lean.x, lean.y, stair, true);

    public GreatStem With(string named, float decked, bool climbed) => new() { name = named, at = at, lean = lean, round = round, high = high, reach = reach, dome = dome, landing = decked, stair = climbed };

    public (Vector3 at, float round) At(float up)
    {
        var (mid, most) = CapLanding.StemAt(Tree, up);
        return (new Vector3(at.x, 0f, at.y) + mid, most);
    }
}

public sealed class AboveKit
{
    public System.Func<CityAbove, int, System.Func<Vector2, float>, KitRecipe> stem;
    public System.Func<AboveSpan, KitRecipe> bridge;
    public System.Func<AboveRoom, KitRecipe> room;
    public System.Func<CityAbove, System.Func<Vector2, float>, KitRecipe> great;
}

public sealed class AboveRoom
{
    public int cap;
    public float angle;
    public Vector3 at;
    public int seed;

    public Vector3 Out => new(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
}

public sealed class AboveSpan
{
    public int from, to;
    public Vector3 a, b;

    public float Flat => new Vector2(b.x - a.x, b.z - a.z).magnitude;

    public Vector3 At(float t) => Vector3.Lerp(a, b, t) - Vector3.up * (4f * Sag * (b - a).magnitude * t * (1f - t));

    public const float Sag = 0.03f;
}

public sealed class CityAbove
{
    public const int Queen = -1;
    public const float RoomRound = 1.75f, RoomWall = 0.16f, RoomHigh = 2.35f, DoorHalf = 0.55f, RailHigh = 1.05f, BridgeHalf = 0.72f, Gallery = 30f, GalleryWide = 2.6f;

    public const float StepRise = CapLandingKit.StepRise, HerReach = CapLandingKit.QueenReach, HerRound = CapLandingKit.QueenRound;

    public static (Vector3 at, float round) Hers(float up) => CapLandingKit.QueenRoundAt(up);

    public float wide;
    public readonly List<GreatStem> caps = new();
    public readonly List<float> feet = new();
    public readonly List<AboveSpan> spans = new();
    public readonly List<AboveRoom> rooms = new();
    public int queenSteps;
    public float queenHead = float.NaN;
    public Vector2 queenAt, queenFront;
    public float queenFloor, queenDeck;

    public float QueensDoor => Mathf.Atan2(queenFront.y, queenFront.x);

    public bool Decked(int cap) => cap == Queen ? queenDeck > 0f : caps[cap].landing > 0f;

    public bool Stair(int cap) => cap == Queen || caps[cap].stair;

    public float DeckUp(int cap) => cap == Queen ? queenFloor + queenDeck : feet[cap] + caps[cap].landing;

    public (Vector3 at, float round) Stem(int cap, float up)
    {
        if (cap == Queen)
        {
            var (at, round) = Hers(up);
            return (new Vector3(queenAt.x, queenFloor, queenAt.y) + at, round);
        }
        var (on, most) = caps[cap].At(up);
        return (on + Vector3.up * feet[cap], most);
    }

    public (Vector3 at, float round) Deck(int cap)
    {
        var (at, round) = Stem(cap, cap == Queen ? queenDeck : caps[cap].landing);
        return (new Vector3(at.x, DeckUp(cap), at.z), round);
    }

    public float[] Ways(int cap)
    {
        var ways = new List<float>();
        var at = Deck(cap).at;
        foreach (var s in spans)
            if (s.from == cap || s.to == cap)
            {
                var e = s.from == cap ? s.a : s.b;
                ways.Add(Mathf.Atan2(e.z - at.z, e.x - at.x));
            }
        return ways.ToArray();
    }

    public IEnumerable<int> Decks()
    {
        for (int k = 0; k < caps.Count; k++)
            if (caps[k].landing > 0f) yield return k;
        if (queenDeck > 0f) yield return Queen;
    }

    public IEnumerable<AboveRoom> RoomsOf(int cap)
    {
        foreach (var r in rooms)
            if (r.cap == cap) yield return r;
    }
}
