using System.Threading.Tasks;

// The island a new game's player wakes on, begun before home and ahead of all other work (#1708), for one cannot move before its ground is there: taken once, by its own plan, on its own seed and with the options it was made with (HomeAhead).
public sealed class CayAhead
{
    Task<RaisedIsland> begun;
    IslandOptions with;
    int seed;

    public void Begin(int worldSeed, System.Func<IslandPlan, bool> wanted = null)
    {
        seed = worldSeed;
        with = IslandWorld.Current.Options;
        LowWork.First(PlantStand.Prepare);
        LowWork.First(FloraStand.Prepare);
        begun = LowWork.First(() =>
        {
            var plan = IslandPlan.Wreck(worldSeed);
            if (wanted != null && !wanted(plan)) return null;
            var b = new RaisedIsland(plan, worldSeed);
            b.making = LowWork.First(() => Islands.Make(b));
            return b;
        });
    }

    public RaisedIsland Take(IslandPlan plan, int worldSeed)
    {
        var task = begun;
        if (task == null || plan.kind != IslandKind.Cay || worldSeed != seed || !with.Equals(IslandWorld.Current.Options)) return null;
        if (task.IsFaulted || !ReferenceEquals(task.Result?.plan, plan)) return null;
        begun = null;
        return task.Result;
    }

    public void Drop() => begun = null;
}
