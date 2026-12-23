// The slowest crews' way to the ship (#1655), tried in three ways on the crews of the second evening: what they bring counts (bringsWorth coins off at the yard for each shore they were told of and each thing half way; tallyMilli, the thousandths of its worth that a job's pay in goods is good for at the yard, cut on a stick, when nobody there can buy it or the raft cannot carry it, up to tallyMost coins at a time), the village gives (Goals' VillageGift: a cloth on the home board, told of wherever somebody lives), and the wright trusts them (Shipyard's BeginOnTheirWord: whoever the village gave to, or played alone, whoever left her slip empty as long as the village would wait). A crew that has taken the cloth or owes the wright goes to the yard as soon as it holds what the next piece, or the debt, costs; no other crew does.
using System;

public sealed partial class EveningCrew
{
    readonly VillageGift gift = new();
    bool heardOfTheCloth, called;
    int brought, notches, jobsCut;
    double cutAt = -1.0;

    partial void LyingElsewhere(ref long coins) => coins += gift.cloth.coins;

    partial void Evenings()
    {
        if (!way.gift || shipPaid) return;
        gift.beforeTheKeel = way.giftFirst;
        gift.betweenPieces = way.giftNext;
        gift.fromEach = way.giftEach;
        gift.most = way.giftMost;
        if (!VillageGift.Evening(Hour) || !gift.Wanted(yard, now)) return;
        if (gift.Lay(economy.At(Home), economy.At(Home).chest.coins / 2, now) is var laid && laid > 0) told_.gifts.Add((played, now, laid));
        heardOfTheCloth = false;
    }

    void TakesTheCloth()
    {
        if (at != Home || !gift.Lies) return;
        int coins = gift.Take(purse);
        called = true;
        New("gift", "a cloth on the board");
        Say($"A cloth lay on the board with {Coins_(coins)} in it, small ones. By the fire somebody said why.");
    }

    bool Called() => (called || brought > 0 && way.bringsStanding > 0 || notches > 0) && (yard.owed > 0 ? Held + Tallied >= yard.owed : yard.Next != null && Held + Tallied >= yard.Quote(economy, City, journal, kit).Total);

    int HomeOrYard()
    {
        if (shipPaid || !way.gift && !way.trust && way.bringsStanding == 0 && way.tallyMilli == 0) return -1;
        if (gift.Lies && economy.At(at) != null && sea.KmBetween(at, Home) <= way.heardKm && !heardOfTheCloth)
        {
            heardOfTheCloth = true;
            Say("Somebody says there is a cloth on the board at home.");
        }
        if (gift.Lies && heardOfTheCloth && at != Home && at != City && WayMinutes(at, Home) <= way.goesHomeMinutes) return Home;
        if (Called() && !CityKnown && Held + Tallied >= WayTemper.SetsOutWith(temper)) setOut = carriesAll = true;
        return Called() && at != City && CityKnown && !double.IsInfinity(WaySeconds(at, City)) ? City : -1;
    }

    partial void OnTheirWord()
    {
        yard.vouched = way.gift ? gift.Vouches : now >= (yard.paidAt.Count > 0 ? yard.DoneAt(yard.paidAt.Count - 1) + way.giftNext * GameDay.Seconds : way.giftFirst * GameDay.Seconds);
        if (!way.trust || !yard.Trusts(City)) return;
        var piece = yard.Next;
        int owes = yard.BeginOnTheirWord(economy, City, journal, kit, now);
        if (owes < 0) return;
        called = true;
        this.piece = yard.paidAt.Count;
        told_.trusted++;
        told_.stillOwed = owes;
        New("ship", piece.name);
        Say($"The wright has begun {piece.name} on your word. She wants {Coins_(owes)} for it, when you can.");
    }

    void Brings()
    {
        if (way.bringsWorth > 0 && !shipPaid) brought++;
    }

    partial void BringsToTheYard()
    {
        if (brought == 0 && notches == 0) return;
        var chest = economy.At(City).chest;
        int coins = Math.Min(Tallied, chest.coins);
        journal.Stands(City, brought * way.bringsStanding + jobsCut * way.tallyStanding);
        brought = notches = jobsCut = 0;
        chest.MoveCoins(purse, coins);
        e.paid.Add((played, "tally", coins));
        told_.tallied += coins;
        Say($"The yard counted the tally: {Coins_(coins)}.");
    }

    partial void OnTheStick(string good, ref bool cut) => cut = way != null && !shipPaid && way.tallyMilli > 0 && at != City && notches + purse.Has(good) * Goods.Value(good) * way.tallyMilli <= way.tallyMost * 1000;

    int Tallied => brought * way.bringsWorth + notches / 1000;

    partial void LeftBehind(string good, int count)
    {
        if (way == null || shipPaid || way.tallyMilli == 0 || count <= 0 || at == City) return;
        notches = Math.Min(way.tallyMost * 1000, notches + count * Goods.Value(good) * way.tallyMilli);
        if (played == cutAt) return;
        cutAt = played;
        jobsCut++;
    }
}
