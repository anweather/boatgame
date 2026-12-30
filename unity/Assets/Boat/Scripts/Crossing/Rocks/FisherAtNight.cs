using UnityEngine;

// The fisher who lies at anchor over a shoal of home's ways by night with a lamp in the boat (-sea-on-the-way), as plain sums of the place, the seed and the clock: out from dusk to dawn (Out), the boat with its bow to the wind and slowly swinging; a hand raised in a boat within Hears is a hail, and the answer is a call and the lamp lifted twice (Lifted), the same on every machine that sees the hand. The boat is the dugout of the thing half way with somebody sitting in it (Boat).
public static class FisherAtNight
{
    public const float From = 17.6f, To = 6.4f, SeenFrom = 2600f, Hears = 170f, AnswersFor = 4.2f, AnswersAfter = 0.8f, Again = 9f, LampWide = 0.4f, FadesFrom = 1900f, NoPop = 700f;
    public static readonly Vector3 LampAt = new(0.02f, 1.28f, 1.1f);

    public static bool Out(float hour) => hour >= From || hour <= To;

    public static float Lit(float hour, float away) => Out(hour) ? Mathf.Clamp01((SeenFrom - away) / (SeenFrom - FadesFrom)) : 0f;

    public static float Turn(int seed, float toTheWind, double world)
    {
        float own = Seeded.Unit(seed, 1, 5790);
        return toTheWind + 14f * Mathf.Sin((float)(world / (31.0 + 12.0 * own) % 1.0) * 6.2831853f) + 6f * Mathf.Sin((float)(world / 11.3 % 1.0) * 6.2831853f);
    }

    public static bool Answers(double now, double hailed, double answered) => now - hailed < 0.5 && now - answered > Again;

    public static float Lifted(double sinceAnswered)
    {
        float t = (float)sinceAnswered - AnswersAfter;
        return t < 0f || t > AnswersFor ? 0f : Mathf.Abs(Mathf.Sin(t / AnswersFor * 2f * Mathf.PI));
    }

    public static KitRecipe Boat(int seed)
    {
        var r = HalfWayShapes.Canoe(seed);
        var g = new Grown(r);
        string cloak = Seeded.Unit(seed, 2, 5790) < 0.5f ? CityLooks.OldSail : CityLooks.TanSail;
        Vector3 seat = new(0f, 0.2f, 0.35f);
        g.Tube(new[] { seat + new Vector3(0f, -0.06f, -0.06f), seat + new Vector3(0f, 0.14f, -0.05f), seat + new Vector3(0f, 0.36f, 0.02f), seat + new Vector3(0f, 0.55f, 0.09f), seat + new Vector3(0f, 0.63f, 0.12f) }, t => t < 0.3f ? 0.25f : t < 0.75f ? 0.23f - 0.03f * t : 0.13f - 0.05f * (t - 0.75f) * 4f, 12, (_, _) => cloak);
        SmallThings.Loaf(g, seat + new Vector3(0f, 0.6f, 0.16f), new Vector3(0.2f, 0.24f, 0.23f), CityLooks.Hide);
        g.Tube(new[] { seat + new Vector3(0f, 0.8f, 0.14f), seat + new Vector3(0f, 0.84f, 0.15f), seat + new Vector3(0f, 0.93f, 0.15f) }, t => 0.3f * (1f - 0.93f * t), 12, (_, _) => CityLooks.HomeStraw);
        foreach (float s in new[] { -1f, 1f })
        {
            g.Tube(new[] { seat + new Vector3(s * 0.2f, 0.46f, 0.1f), seat + new Vector3(s * 0.25f, 0.24f, 0.28f), seat + new Vector3(s * 0.09f, 0.26f, 0.5f) }, t => 0.065f - 0.02f * t, 7, (_, _) => cloak);
            g.Tube(new[] { seat + new Vector3(s * 0.1f, 0.02f, 0.05f), seat + new Vector3(s * 0.15f, 0.2f, 0.38f), seat + new Vector3(s * 0.12f, -0.14f, 0.56f) }, t => 0.085f - 0.03f * t, 7, (_, _) => CityLooks.ShipGreyDark);
        }
        RigShapes.Spar(g, new Vector3(0.02f, -0.08f, LampAt.z + 0.12f), LampAt + new Vector3(0f, 0.16f, 0.12f), 0.026f, 0.02f, CityLooks.ShipOakPale, 6);
        RigShapes.Line(g, HalfWayShapes.Painter, HalfWayShapes.Painter + new Vector3(0f, -2.6f, 3.4f), 0.1f, 0.022f, 8, CityLooks.OldRope);
        return r;
    }
}
