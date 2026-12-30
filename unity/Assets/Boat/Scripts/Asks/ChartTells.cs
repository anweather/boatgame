// What play does with the crew's chart and home's asks once a second (#1569, D25), on the host, whoever of the crew saw it: Feed tells what is new on the chart (ChartDeeds) and sets every ask to see something to what the chart now holds; Landed is a first step ashore; HeldUp is a chart in anybody's hands ShownWithin of a village's board, which gives it to every ask there that waits for it, as often as it is held, since a token may be taken with the chart already in the other hand. Another chart (a load's) is begun from as it stands and tells nothing it held before.
public sealed class ChartTells
{
    public const float ShownWithin = 3f;

    Chart chart;
    ChartDeeds deeds;

    void Reads(Chart now)
    {
        if (ReferenceEquals(now, chart)) return;
        chart = now;
        deeds = new ChartDeeds(now);
    }

    public void Landed(Chart now, UnityEngine.Vector2 where)
    {
        Reads(now);
        deeds.Landed(where);
    }

    public int Feed(Chart now, CrewAsks asks, double world)
    {
        Reads(now);
        int told = 0;
        foreach (var deed in deeds.Look(world))
        {
            asks.Tell(deed);
            told++;
        }
        if (asks.sending != null)
            foreach (var ask in asks.journal.asks) asks.sending.CatchesUp(ask);
        return told;
    }

    public int HeldUp(CrewAsks asks, int board, float metresOff, double world)
    {
        if (asks.sending == null || metresOff > ShownWithin) return 0;
        int done = 0;
        while (asks.journal.asks.Exists(a => asks.sending.WaitsForTheChart(a, board, world)) && asks.Tell(new Deed(DeedKind.Gave, ChartDeeds.ChartGood, board, 1, world)) > 0) done++;
        return done;
    }
}
