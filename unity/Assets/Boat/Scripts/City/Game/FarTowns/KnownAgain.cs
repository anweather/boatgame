using UnityEngine;

// Somebody in a far town who says a line to a crew that comes near (D67): whoever of its people stands nearest, within NearTo, says what CityVisits has next for this visit, one line in EveryFor seconds at the soonest, hummed and written as all talk is (OneSpeaks). The machine whose player stands there chooses by its own copy of the book and tells the keeper, so a friend who is there alone is spoken to as well.
public sealed class KnownAgain
{
    public const float NearTo = 4.5f, EveryFor = 22f, Mouth = 1.4f;

    readonly OneSpeaks speaks = new();
    readonly FarStand stand;
    Material letters;
    float next;
    string heard = "";

    public KnownAgain(FarStand stand) => this.stand = stand;

    string Voice => stand.town == FarTown.Peak ? "peak" : "hollow";

    public void Written()
    {
        if (letters != null) speaks.Written(GameClock.Time, letters);
    }

    public void Look(CityBook book, double day, float hour, Vector3 me)
    {
        if (stand.town == FarTown.Deep || !GameClock.Reached(next) || stand.Somebody(me, NearTo, hour) is not { } at) return;
        if (CityVisits.Says(book, stand.town, day, SentOut.On) is not { } line) return;
        if (!Shared.Keeper) Shared.Send.FarTownDid(CityBook.Word("said", stand.town, line.id));
        next = GameClock.Next(EveryFor);
        heard = line.words;
        letters ??= Letters();
        var who = new Person { town = new TalkTown { seed = 0, centre = World.Of(new Vector2(at.x, at.z)), name = "", voice = Voice, kind = SettlementKind.City }, index = 0, name = "somebody", trade = "", age = AgeBand.Grown };
        speaks.Says(new TalkLine { kind = TalkKind.Reason, who = who, words = heard, moment = TalkSettings.Default.Moment(GameClock.World) }, null, GameClock.Time, _ => at + Vector3.up * Mouth);
        Debug.Log($"BROUGHT somebody in the {stand.town} said: {heard}");
    }

    static Material Letters()
    {
        foreach (var p in Object.FindObjectsByType<VillagePeople>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (p.talkLetters != null) return p.talkLetters;
        return null;
    }

    public void Dispose() => speaks.Dispose();
}
