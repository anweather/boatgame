// The ship's parts from the towns, tried on the study's crews (docs/design/studies/ship-from-the-towns.md): which part a town makes by the ground it stands on (TriedParts), and one way of the thought as numbers (TownWay): how many shares the yard builds itself, how many parts she wants besides, what one costs, whether two alike count, whether the yard makes plain ones and at what price, whether a town wants a job done first, and whether a crew with the coins for a part sails on for one (to a place it knows makes one, or to smoke it has not been to). Beside it what each crew sailed of water new to it and which towns it saw.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class TriedParts
{
    public const string Plain = "a plain one of the yard's";

    static readonly (string part, string[] grounds, string city)[] By =
    {
        ("the mast", new[] { "pines", "jungle", "bamboo", "mangrove" }, "stilt"),
        ("the sails", new[] { "downs", "moor" }, "chalk"),
        ("the rigging", new[] { "giant", "palms" }, "giant"),
        ("the anchor and bell", new[] { "rust" }, "hulks"),
        ("the ballast of salt", new[] { "salt", "thorn" }, "grid"),
        ("the stern lantern", new[] { "cone", "ashgarden", "glass", "geode" }, "cone"),
        ("the figurehead", new[] { "whalefall", "ice", "dryreef" }, "bone"),
        ("the crow's nest", new[] { "birdmount", "organ" }, "cliff"),
        ("the grown lamps", new[] { "fungus", "glowmoss" }, "caps"),
    };

    public static string Of(Isle i)
    {
        foreach (var (part, grounds, city) in By)
            if (i.theme.Length > 0 ? city == i.theme : Array.IndexOf(grounds, i.biome) >= 0) return part;
        return null;
    }
}

public sealed class TownWay
{
    public int parts = 4, coins = 190, plainMilli = 1000, standingBefore;
    public bool alikeCount, plain = true, cityMakesItsOwn = true, jobFirst = true, seeks, homeToo, villagesOnly, cityOnly, game;
}

public sealed partial class EveningCrew
{
    const float NewWaterCell = 2000f, LongestStride = 500f;
    readonly List<string> hadParts = new();
    readonly HashSet<int> townsPaid = new();
    readonly HashSet<(int, int)> water = new();
    Vector2 waterAt;
    (int, int) waterCell = (int.MinValue, 0);
    bool waterNew;
    int plainBought;

    TownWay Towns => way?.towns;

    int PartsLeft => Towns == null ? 0 : Towns.game ? Math.Max(0, yard.pieces.Length - Math.Max(1, yard.paidAt.Count) - yard.PartsWaiting) : Math.Max(0, Towns.parts - hadParts.Count);

    int PlainAsks => Towns.coins * Towns.plainMilli / 1000;

    int PartsCost => Towns == null || Towns.game ? 0 : PartsLeft * (Towns.plain ? PlainAsks : Towns.coins);

    int HullStanding => yard.Left > 0 ? yard.pieces[^1].standing : 0;

    int StandingForTheTownsShip => Math.Max(HullStanding, PartsLeft > 0 && Towns.plain ? Towns.standingBefore + plainBought + PartsLeft : 0);

    int Covered => Towns is { game: true } && yard.Left > 0 ? yard.pieces.Skip(yard.paidAt.Count).Sum(p => p.coins) - yard.Quote(economy, City, journal, kit, yard.Left).building : 0;

    bool MustFindParts => Towns is { plain: false } && PartsLeft > 0 && (yard.Left == 0 || CoinsReady && StandingReady);

    string PartAt(int place)
    {
        var i = sea.Of(place);
        if (Towns is { game: true })
        {
            var makes = i.people == null || place == Home && !Towns.homeToo ? null : TownParts.Of(i.biome, i.theme);
            return yard.PartRefused(journal, place, makes) is null or "a job done here first" ? makes?.id : null;
        }
        if (Towns == null || PartsLeft == 0 || i.people == null || townsPaid.Contains(place)) return null;
        if (place == Home && !Towns.homeToo || place == City && !Towns.cityMakesItsOwn) return null;
        if (Towns.cityOnly || Towns.villagesOnly && i.people < SettlementKind.SmallVillage) return null;
        var part = TriedParts.Of(i);
        return part == null || !Towns.alikeCount && hadParts.Contains(part) ? null : part;
    }

    void AtATown(Settlement s)
    {
        if (PartAt(at) is not { } part) return;
        carriesAll = true;
        if (JobFirst && journal.Standing(at) < 1 || purse.coins < Towns.coins + temper.floatCoins && at != City || purse.coins < Towns.coins) return;
        if (Towns.game)
        {
            if (yard.BuyPart(economy, journal, purse, at, sea.Of(at).biome, sea.Of(at).theme, now) < 0) return;
        }
        else purse.MoveCoins(s.chest, Towns.coins);
        Spent("the ship", Towns.coins);
        hadParts.Add(part);
        townsPaid.Add(at);
        told_.parts.Add((played, part, sea.Of(at).biome));
        New("ship", part);
        Say($"{Called(at)} makes {part} for the ship, for {Coins_(Towns.coins)}, and sends it on to the yard.");
    }

    void TheTownsShipAtTheYard()
    {
        while (yard.Left == 0 && PartsLeft > 0 && Towns.plain && purse.coins >= PlainAsks && journal.Standing(City) >= Towns.standingBefore + plainBought + 1)
        {
            purse.MoveCoins(economy.At(City).chest, PlainAsks);
            Spent("the ship", PlainAsks);
            plainBought++;
            hadParts.Add(TriedParts.Plain);
            told_.parts.Add((played, TriedParts.Plain, ""));
            New("ship", $"a plain part, the yard's {plainBought}");
            Say($"The yard makes a plain part of its own, for {Coins_(PlainAsks)}.");
        }
        if (yard.Left > 0 || PartsLeft > 0) return;
        e.orderedAt = played;
        finished = true;
    }

    bool JobFirst => Towns.game ? yard.price.partStanding > 0 : Towns.jobFirst;

    bool SailsOnForAPart()
    {
        if (Towns is not { seeks: true } || PartsLeft == 0 || Held < Towns.coins + temper.floatCoins) return false;
        int to = -1;
        double least = double.PositiveInfinity;
        foreach (var i in world.isles)
        {
            if (i.key == at || i.key == City || !sea.sighted.Contains(i.key) || PartAt(i.key) == null || sea.KmBetween(at, i.key) > temper.farKm) continue;
            if (sea.visited.Contains(i.key) && JobFirst && journal.Standing(i.key) < 1) continue;
            double m = WayMinutes(at, i.key);
            if (m >= least) continue;
            least = m;
            to = i.key;
        }
        if (to < 0) return false;
        Say(sea.visited.Contains(to) ? $"With {Coins_(Held)} in hand, {Crew.ToLowerInvariant()} went back to {Called(to)} for its part of the ship." : $"Smoke over {Called(to)}: {Crew.ToLowerInvariant()} sailed on to see what they make there.");
        if (!sea.visited.Contains(to)) told_.sailedOn++;
        return Set(to);
    }

    void Track(string what)
    {
        float stride = (pos - waterAt).magnitude;
        waterAt = pos;
        var cell = (Mathf.FloorToInt(pos.x / NewWaterCell), Mathf.FloorToInt(pos.y / NewWaterCell));
        if (cell != waterCell)
        {
            waterCell = cell;
            waterNew = water.Add(cell);
        }
        if (what == "sailing" && waterNew && stride < LongestStride) told_.newWaterKm += stride / 1000.0;
    }
}
