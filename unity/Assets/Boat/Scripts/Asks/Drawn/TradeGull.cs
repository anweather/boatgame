using UnityEngine;

// The gull at the stall as one machine shows it (#1564, GullTax): its day's visit read from the clock and the seed, the fish it has chosen as it stoops, its cry as it comes over and as it leaves, and the bird itself made again each frame it is about.
public sealed class TradeGull : IRemembersTime
{
    Transform drawn;
    int day = -1;
    double nowFrom = double.NaN;
    bool chosen, has, cried, left;
    Vector3 fish;

    public int Thing { get; private set; } = -1;
    public bool Takes { get; private set; }
    public bool Decided { get; private set; }

    public TradeGull() => WentBack.Tells(this);

    public void ClockWentBack(double was, double now) => (day, nowFrom) = (-1, double.NaN);

    public void Now(double world) => nowFrom = world;

    public void Has(bool took) => (has, Decided) = (took, true);

    public void Step(int seed, int today, float hour, float secondsAnHour, double world, TradeFrame stall, Transform under, System.Func<(int thing, Vector3 at)> choose)
    {
        Takes = false;
        if (day != today)
        {
            day = today;
            chosen = has = cried = left = Decided = false;
            Thing = -1;
        }
        float since = double.IsNaN(nowFrom) ? GullTax.Since(seed, today, hour, secondsAnHour) : (float)(world - nowFrom);
        if (!chosen && since >= GullTax.CirclesFor && since < GullTax.TakesAt)
        {
            chosen = true;
            var (thing, at) = choose();
            Thing = thing;
            fish = stall.Local(at);
        }
        var gull = GullTax.At(since, fish, has);
        if (gull.does == GullDoes.Away)
        {
            if (!double.IsNaN(nowFrom) && since > 1f)
            {
                nowFrom = double.NaN;
                chosen = has = cried = left = Decided = false;
            }
            Drop();
            return;
        }
        if (!cried || !left && gull.does == GullDoes.Leaves)
        {
            left = gull.does == GullDoes.Leaves;
            cried = true;
            Sounds.Once("Trade: gull", stall.Point(gull.at), 0.8f, 1f, 6f, 90f);
        }
        Takes = chosen && since >= GullTax.TakesAt;
        if (InSight(stall.Point(gull.at))) Draw(gull, stall, under);
        else Drop();
    }

    const float SeenWithin = 400f;

    static bool InSight(Vector3 at) => Camera.main is not { } cam || (cam.transform.position - at).sqrMagnitude < SeenWithin * SeenWithin;

    void Draw(GullNow gull, TradeFrame stall, Transform under)
    {
        Drop();
        var r = TradeThings.New("the gull");
        TradeThings.Gull(r, gull, false);
        var mesh = KitMesh.Made();
        mesh.Add(r, stall.at, stall.Way);
        drawn = KitDrawn.Draw(under, "Gull", mesh, false);
    }

    void Drop()
    {
        if (drawn == null) return;
        TradeStand.Dropped(drawn);
        drawn = null;
    }
}
