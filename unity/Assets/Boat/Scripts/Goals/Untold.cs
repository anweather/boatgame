using System.Collections.Generic;

// The world as a board, a trader or an elder may speak of it, with one place left out (S05: the new home the old song leads to, which nobody has seen in generations): it is near nothing, seen by nobody and on no chart, so no ask, price or tale can name it.
public sealed class Untold : IAskWorld
{
    public const int None = -1;

    static readonly string[] nothing = { };

    readonly IAskWorld world;
    readonly int place;

    public Untold(IAskWorld world, int place)
    {
        this.world = world;
        this.place = place;
    }

    public IReadOnlyList<int> Near(int from, int most)
    {
        var told = new List<int>();
        foreach (var p in world.Near(from, most + 1))
            if (p != place && told.Count < most) told.Add(p);
        return told;
    }

    public bool Charted(int at) => at != place && world.Charted(at);
    public bool Sighted(int at) => at != place && world.Sighted(at);
    public string[] GoodsOf(int at) => at == place ? nothing : world.GoodsOf(at);
    public string[] FishOf(int at) => at == place ? nothing : world.FishOf(at);
    public string[] BeastsOf(int at) => at == place ? nothing : world.BeastsOf(at);
    public string[] WrecksOf(int at) => at == place ? nothing : world.WrecksOf(at);
    public bool Peopled(int at) => at != place && world.Peopled(at);
    public float KmBetween(int a, int b) => world.KmBetween(a, b);
}
