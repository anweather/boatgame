// A great city's kit seen through its face (C103; the study docs/design/studies/city-kind/, round 2): what a kit publishes to the plan, the look, the scene and the people, in plain numbers and names and never a mesh, so that none of them asks which city it is: the buildings it makes, the one list of a city's buildings (Needs, since C104 with the zone, floors, sign, word, trade, smoke, noise, water, berth the plan reads and whether the plan lays each), the roles a plan must lay for it (Must), its street furniture for each kind of thing the plan places (StreetPiece), the things it stands at a city's places by its own rule (PlaceThings), what is under foot (Footing, Ground), its play things, whether its wall is built of its own pieces, the pieces that stand solid in its rooms, the lamp by its doors at night, its people's looks (C111: their skin, hair and bone, and their clothes as data, KitPeople.clothes: a look and a shade each), how high its walls glow at night, and its own piece for each of a country settlement's roles (SettlementPiece, C110: a farmstead's, a village's or a fishing hamlet's yard wall, crop, fence, rack, landing, boat and the rest). A kit with none of a part says so by an empty list or null.
using System.Collections.Generic;
using UnityEngine;

public interface IKit
{
    string Id { get; }
    IReadOnlyList<KitNeed> Needs { get; }
    IReadOnlyList<BuildingRole> Must { get; }
    string StreetPiece(string kind);
    IReadOnlyList<KitPlaceThing> PlaceThings { get; }
    string Footing { get; }
    KitGround Ground { get; }
    IReadOnlyList<string> Play { get; }
    bool WallOfPieces { get; }
    IReadOnlyList<string> SolidIndoors { get; }
    string DoorLamp { get; }
    KitPeople People { get; }
    KitGlow Glow { get; }
    string SettlementPiece(SettlementRole role);
}

public enum SettlementRole
{
    Landing,
    YardWall,
    Crop,
    Greens,
    Fence,
    Midden,
    Rack,
    Line,
    Tools,
    Chest,
    Boat,
}

public readonly struct KitNeed
{
    public readonly string name, sign, word, trade, berth;
    public readonly BuildingRole role;
    public readonly CityZone zone;
    public readonly float frontage, depth;
    public readonly int floors;
    public readonly bool smoky, noisy, water, wades, floating, laid;

    public KitNeed(string name, BuildingRole role, float frontage, float depth, CityZone zone, int floors = 1, string sign = null, string word = null, string trade = null, bool smoky = false, bool noisy = false, bool water = false, bool wades = false, bool floating = false, string berth = null, bool laid = true)
    {
        this.name = name;
        this.role = role;
        this.frontage = frontage;
        this.depth = depth;
        this.zone = zone;
        this.floors = floors;
        this.sign = sign;
        this.word = word;
        this.trade = trade;
        this.smoky = smoky;
        this.noisy = noisy;
        this.water = water;
        this.wades = wades;
        this.floating = floating;
        this.berth = berth;
        this.laid = laid;
    }
}

public enum KitPlace
{
    MarketWay,
    BesideMarketWay,
    QuayLanding,
}

public readonly struct KitPlaceThing
{
    public readonly string piece;
    public readonly KitPlace place;
    public readonly bool onlyWithoutWallGates;

    public KitPlaceThing(string piece, KitPlace place, bool onlyWithoutWallGates = false)
    {
        this.piece = piece;
        this.place = place;
        this.onlyWithoutWallGates = onlyWithoutWallGates;
    }
}

public sealed class KitGround
{
    public readonly string paved, trodden, kerb, worn, square, deck, pier, wall;
    public readonly bool cobbled;

    public KitGround(string paved, string trodden, string kerb, string worn, string square, string deck, string pier, string wall, bool cobbled)
    {
        this.paved = paved;
        this.trodden = trodden;
        this.kerb = kerb;
        this.worn = worn;
        this.square = square;
        this.deck = deck;
        this.pier = pier;
        this.wall = wall;
        this.cobbled = cobbled;
    }
}

public readonly struct KitCloth
{
    public readonly string look;
    public readonly float shade;
    public readonly Color? dyed;

    public KitCloth(string look, float shade = 1f, Color? dyed = null)
    {
        this.look = look;
        this.shade = shade;
        this.dyed = dyed;
    }
}

public sealed class KitPeople
{
    public readonly string skin, dark, pale;
    public readonly IReadOnlyList<KitCloth> clothes;

    public readonly int everyday;
    public const float BestShare = 0.36f;

    public int ClothOf(float u)
    {
        int best = clothes.Count - everyday;
        return best <= 0 ? Mathf.Min(clothes.Count - 1, Mathf.FloorToInt(u * clothes.Count)) : u < BestShare ? everyday + Mathf.Min(best - 1, Mathf.FloorToInt(u / BestShare * best)) : Mathf.Min(everyday - 1, Mathf.FloorToInt((u - BestShare) / (1f - BestShare) * everyday));
    }

    public KitPeople(string skin, IReadOnlyList<KitCloth> clothes, string dark, string pale, int everyday = 0)
    {
        this.everyday = everyday > 0 ? everyday : clothes.Count;
        this.skin = skin;
        this.clothes = clothes;
        this.dark = dark;
        this.pale = pale;
    }
}

public sealed class KitGlow
{
    public readonly float low, top;

    public KitGlow(float low, float top)
    {
        this.low = low;
        this.top = top;
    }
}
