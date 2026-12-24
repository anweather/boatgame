using System;
using System.Collections.Generic;
using UnityEngine;

// The crew's own coins (#1561, D25): a purse a player, the crew's chest at home, the strongbox of the ship the crew has, and the piles lying where they fell. A hand moves a handful (a gold's worth, or all there is when there is less) into a purse and pours a purse out whole; washing up drops half a purse in at most three piles at the places handed in, and a ship lost leaves her strongbox's coins where she sank. Every move is whole or not at all and written in the economy's ledger, and a pile is among what the economy counts as lying until a hand takes it. A box (the chest, the strongbox) gives and takes only while its lid is up, and a friend's purse only while it lies open in their palm, which play says (open). The village's own chest, which pays the asks, is not one of these: no hand here reaches into it.
public sealed class LyingCoins
{
    public readonly int number;
    public readonly Hoard hoard;
    public readonly Vector3 at;

    public LyingCoins(int number, Hoard hoard, Vector3 at)
    {
        this.number = number;
        this.hoard = hoard;
        this.at = at;
    }

    public bool Sunk => hoard.kind == HoardKind.Strongbox;
}

public sealed class CrewHoards
{
    public const int AHandful = global::Coins.Gold, MostPiles = 3, Chest = 1, Strongbox = 2;

    public readonly SortedDictionary<string, Hoard> purses = new(StringComparer.Ordinal);
    public readonly Hoard chest = new(HoardKind.Chest), strongbox = new(HoardKind.Strongbox);
    public readonly List<LyingCoins> piles = new();

    public readonly HashSet<string> open = new(StringComparer.Ordinal);
    public int lids;

    readonly Economy economy;
    int laid;

    public CrewHoards(Economy economy)
    {
        this.economy = economy;
        economy.ledger.Name(chest, "the crew's chest");
        economy.ledger.Name(strongbox, "the strongbox");
    }

    public Hoard Purse(string player)
    {
        player ??= "";
        if (purses.TryGetValue(player, out var purse)) return purse;
        purses[player] = purse = new Hoard(HoardKind.Purse);
        economy.ledger.Name(purse, $"purse {player}");
        return purse;
    }

    public Hoard[] Kept()
    {
        var kept = new Hoard[purses.Count + 2];
        purses.Values.CopyTo(kept, 0);
        kept[^2] = chest;
        kept[^1] = strongbox;
        return kept;
    }

    public Hoard Box(int box) => box == Chest ? chest : box == Strongbox ? strongbox : null;

    public bool IsUp(int box) => (lids & 1 << box) != 0;

    public bool Lid(int box, bool up)
    {
        if (Box(box) == null || IsUp(box) == up) return false;
        lids ^= 1 << box;
        return true;
    }

    public int FromBox(int box, string player) => IsUp(box) ? Handful(Box(box), Purse(player)) : 0;

    public int IntoBox(int box, string player) => IsUp(box) ? Pour(Purse(player), Box(box)) : 0;

    public int FromPalm(string friend, string player) => friend != player && friend != null && open.Contains(friend) && purses.ContainsKey(friend) ? Handful(Purse(friend), Purse(player)) : 0;

    bool Ours(Hoard hoard) => hoard != null && (hoard == chest || hoard == strongbox || purses.ContainsValue(hoard));

    public int Handful(Hoard from, Hoard purse)
    {
        if (!Ours(from) || !Ours(purse) || from == purse || purse.kind != HoardKind.Purse) return 0;
        return Moved(from, purse, Math.Min(AHandful, from.coins), "a handful");
    }

    public int Pour(Hoard purse, Hoard into)
    {
        if (!Ours(purse) || !Ours(into) || purse == into || purse.kind != HoardKind.Purse) return 0;
        return Moved(purse, into, purse.coins, "poured");
    }

    static int Moved(Hoard from, Hoard to, int coins, string why) => coins > 0 && from.MoveCoins(to, coins, why) ? coins : 0;

    public List<LyingCoins> WashedUp(string player, IReadOnlyList<Vector3> places)
    {
        var fell = new List<LyingCoins>();
        var purse = Purse(player);
        if (places.Count == 0 || purse.coins == 0 && purse.goods.Count == 0) return fell;
        var lost = purse.WashedUp();
        int sum = lost.coins, count = Math.Max(1, Math.Min(sum, Math.Min(MostPiles, places.Count)));
        for (int k = 0; k < count; k++)
        {
            var pile = k == 0 ? lost : new Hoard(HoardKind.Purse) { ledger = economy.ledger };
            pile.coins = sum / count + (k < sum % count ? 1 : 0);
            fell.Add(Lies(pile, places[k]));
        }
        return fell;
    }

    public LyingCoins ShipLost(Vector3 where)
    {
        var wreck = strongbox.Sunk();
        return wreck.coins > 0 || wreck.goods.Count > 0 ? Lies(wreck, where) : null;
    }

    public LyingCoins GivenBack(LyingCoins sunk, Vector3 at)
    {
        if (sunk == null || !sunk.Sunk || !piles.Remove(sunk)) return null;
        var up = new Hoard(HoardKind.Purse) { ledger = economy.ledger };
        Moved(sunk.hoard, up, sunk.hoard.coins, "given back by the sea");
        foreach (var good in new List<string>(sunk.hoard.goods.Keys)) sunk.hoard.MoveGood(up, good, sunk.hoard.Has(good));
        economy.lying.Remove(sunk.hoard);
        return Lies(up, at);
    }

    LyingCoins Lies(Hoard hoard, Vector3 at) => Lies(new LyingCoins(laid + 1, hoard, at));

    public LyingCoins Lies(LyingCoins pile)
    {
        laid = Math.Max(laid, pile.number);
        pile.hoard.ledger = economy.ledger;
        economy.Lies(pile.hoard);
        piles.Add(pile);
        return pile;
    }

    public LyingCoins Pile(int number) => piles.Find(p => p.number == number);

    public LyingCoins PileOf(Hoard hoard) => piles.Find(p => p.hoard == hoard);

    public int PickUp(LyingCoins pile, string player)
    {
        if (pile == null || pile.Sunk || !piles.Remove(pile)) return 0;
        var purse = Purse(player);
        int coins = Moved(pile.hoard, purse, pile.hoard.coins, "picked up");
        foreach (var good in new List<string>(pile.hoard.goods.Keys)) pile.hoard.MoveGood(purse, good, pile.hoard.Has(good));
        economy.lying.Remove(pile.hoard);
        return coins;
    }
}
