using UnityEngine;

// Stone steps out of the castle town's sunk back yards (brief 601): where houses shut a yard in on every side and it lies deeper than one jumps, its people have set blocks against the lowest edge. Each is where the lowest way out was found (core/Tests.Integration.Holds): its foot in the yard, and the edge one steps out over.
public sealed class CastleYardSteps
{
    const float Rise = 0.75f, Tread = 0.5f, Half = 0.55f, Deep = 1.2f;

    static readonly (Vector2 yard, Vector2 edge, float high)[] all =
    {
        (new(55.3f, -94.4f), new(55.7f, -94.4f), 54.8f),
        (new(116.2f, 54.8f), new(115.9f, 54.3f), 43.6f),
        (new(118.4f, -70.5f), new(118.1f, -71f), 43.4f),
    };

    readonly CastlePlan plan;
    readonly CastleMason m;

    public CastleYardSteps(CastlePlan plan, CastleMason mason) => (this.plan, m) = (plan, mason);

    public void Lay()
    {
        foreach (var (yard, edge, high) in all)
        {
            var into = (yard - edge).normalized;
            m.Stand(edge, 0f, into);
            m.Use(CastleStuff.Rubble, new Color32(158, 149, 131, 255), CastleSeen.Close);
            float low = plan.ground.High(yard + into * Tread);
            for (int k = 1; high - k * Rise > low; k++) m.Box(-Half, Half, low - Deep, high - k * Rise, (k - 1) * Tread, k * Tread, CastleMason.Side.Under);
        }
    }
}
