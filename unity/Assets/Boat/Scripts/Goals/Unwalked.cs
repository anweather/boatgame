using System;
using System.Collections.Generic;

// The world as the first ask on a board sees it: only the shores the crew has not walked lie near, and each is taken as sighted, since the one who asks knows where it is. Everything else is the world's own.
public sealed class Unwalked : IAskWorld
{
    readonly IAskWorld world;
    readonly Func<int, bool> walked;

    public Unwalked(IAskWorld world, Func<int, bool> walked)
    {
        this.world = world;
        this.walked = walked;
    }

    public IReadOnlyList<int> Near(int place, int most)
    {
        var near = new List<int>();
        foreach (var p in world.Near(place, int.MaxValue))
            if (!walked(p) && near.Count < most) near.Add(p);
        return near;
    }

    public bool Charted(int place) => world.Charted(place);
    public bool Sighted(int place) => true;
    public string[] GoodsOf(int place) => world.GoodsOf(place);
    public string[] FishOf(int place) => world.FishOf(place);
    public string[] BeastsOf(int place) => world.BeastsOf(place);
    public string[] WrecksOf(int place) => world.WrecksOf(place);
    public bool Peopled(int place) => world.Peopled(place);
    public float KmBetween(int a, int b) => world.KmBetween(a, b);
}
