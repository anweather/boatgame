using System.Collections.Generic;

// The board's asks that send a crew out, as play holds them (#1569; -asks-that-send, off), the same on every machine and one for the game: the sea they are over (Sea, handed in once a worker has read it), the crew's chart as this machine has it, who holds it up and the marks on its sheet (ChartInPlay). Sets gives a book of asks its SendsOut, and is called for every book there is: one begun, a load's, a friend's copy of the host's; until the sea is known a board hangs what it did before. On the host Looks tells the asks what the chart shows, once a second, and Shows is a chart before a village's board, giving the asks it did. Marks hands the red marks to the chart's sheet, the same list until they change, so that a sheet is drawn again only then. Question is what the token at a place asks and Answer what they say to the chart, both from the asks' own text, so every machine says the same.
public sealed class SentOut
{
    public const string Flag = "-asks-that-send";

    public static bool On => CommandLine.Has(Flag);

    public static readonly SentOut Here = new(ChartInPlay.Here);

    static readonly (int, UnityEngine.Vector3)[] nobody = { };

    readonly ChartInPlay chart;
    readonly ChartTells tells = new();
    SentSea sea;
    string marked = "";

    public SentOut(ChartInPlay chart) => this.chart = chart;

    public IEnumerable<(int who, UnityEngine.Vector3 feet)> Held => chart.Held?.Invoke() ?? nobody;

    public bool KnowsTheSea(int worldSeed) => sea != null && sea.worldSeed == worldSeed;

    public void Knows(SentSea known, CrewAsks asks)
    {
        sea = known;
        Sets(asks);
    }

    public void Forget()
    {
        sea = null;
        marked = "";
        chart.Asked = null;
    }

    public void Sets(CrewAsks asks)
    {
        if (asks == null || asks.sending != null || chart.Now == null || !KnowsTheSea(asks.worldSeed) || asks.sea is not HomeSea home) return;
        home.Reads = chart.Now;
        home.Widens(sea.places);
        var over = sea;
        asks.sending = new SendsOut(asks, home, (_, island) => over.CoastOf(island.key)) { Signs = over.SignsOf };
    }

    public void Looks(CrewAsks asks, double world)
    {
        if (asks?.sending != null && chart.Now?.Invoke() is { } drawn) tells.Feed(drawn, asks, world);
    }

    public List<Ask> Shows(CrewAsks asks, int board, float metres, double now)
    {
        var done = new List<Ask>();
        if (asks?.sending == null || metres > ChartTells.ShownWithin) return done;
        Looks(asks, now);
        done.AddRange(asks.journal.asks.FindAll(a => asks.sending.WaitsForTheChart(a, board, now)));
        if (done.Count > 0) tells.HeldUp(asks, board, metres, now);
        done.RemoveAll(a => a.state != AskState.Done);
        return done;
    }

    public void Marks(CrewAsks asks)
    {
        var key = new System.Text.StringBuilder();
        if (asks?.sending != null)
            foreach (var ask in asks.journal.asks)
                if (HungAsk.Owed(ask) && asks.sending.Marked(ask) is { } at) key.Append(ask.id).Append(' ').Append(at.island).Append(';');
        string now = key.ToString();
        if (now == marked) return;
        marked = now;
        chart.Asked = now.Length > 0 ? AskMarks.Of(asks) : null;
    }

    static Ask SeesTo(CrewAsks asks, int place)
    {
        bool Is(Ask a) => SendsOut.Is(a) && a.sends == place;
        if (asks == null) return null;
        return asks.journal.asks.Find(a => Is(a) && HungAsk.Owed(a)) ?? asks.board.Find(Is) ?? asks.journal.asks.Find(Is);
    }

    public static string Question(CrewAsks asks, int place) => SeesTo(asks, place) is { } ask ? WhyThere.QuestionOf(ask) : null;

    public static string Answer(CrewAsks asks, int place) => SeesTo(asks, place) is { } ask ? WhyThere.AnswerTo(ask) : null;
}
