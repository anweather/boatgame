using System.Collections.Generic;

// The whole castle town made from its plan (#1824): every face of it, laid in the order it was built. What a step is: 1 the castle, 2 the road and the docks, 3 the town, 4 the town's wall, 5 fields and what is stood about. The cliff is CastleRock's, which adds itself to the same mason.
public sealed class CastleTown
{
    public readonly CastlePlan plan;
    public readonly CastleMason mason = new();

    public CastleTown(CastlePlan plan)
    {
        this.plan = plan;
        var m = mason;
        plan.folk.Clear();
        plan.beasts.Clear();
        plan.turning.Clear();
        plan.smokes.Clear();
        plan.lamps.Clear();
        plan.burning.Clear();
        plan.bushes.Clear();
        plan.rooms.Clear();
        m.step = 1;
        m.Stand(plan.middle, plan.recipe.castle.ground + CastleHouse.Base, new UnityEngine.Vector2(0f, 1f));
        new CastleHouse(m, plan).Lay();
        new CastleWalls(plan, m).Lay();
        m.step = 1;
        new CastleWard(plan, m).Lay();
        m.step = 2;
        new CastleDocks(plan, m).Lay();
        m.step = 3;
        new CastleHomes(plan, m).Lay();
        new CastleYardSteps(plan, m).Lay();
        new CastleLife(plan, m).Lay();
        m.step = 0;
        m.Set(CastleMason.Flat);
    }

    public IReadOnlyList<CastleFace> Faces => mason.faces;
}
