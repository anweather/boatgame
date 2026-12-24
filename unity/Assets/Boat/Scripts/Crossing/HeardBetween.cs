using UnityEngine;

// The three things that go by themselves between a mark and its city, in the sailing world (-hear-of-the-cities; Goals' CitiesHeard.Between, BetweenShapes, GoesByItself): laid when the eye comes within the distance each is seen from at that hour, going the way the city lies at its own slow pace by the world's clock, riding the water, let go past it. The kite is taken up with the light and lies on the water at night. Gulls keep company with what lies on the water. Each machine works it out alike, so nothing is sent; nothing in them can be taken yet.
public sealed class HeardBetween
{
    public const float LetGoPast = 1.2f, RaftReach = 2.2f, FloatReach = 1.1f, ClothReach = 5f, SwimmersTo = 900f;

    readonly HeardSign sign;
    readonly int seed;
    readonly long day;
    readonly Transform root, aloft;
    readonly Transform[] swimmers;
    readonly Vector3[] asked = new Vector3[5], flows = new Vector3[5];
    readonly float[] heights = new float[5];

    public HeardBetween(HeardSign sign, int seed, Transform parent, double now)
    {
        (this.sign, this.seed, day) = (sign, seed, DayOf(now));
        root = new GameObject($"Goes by itself: {sign.thing}").transform;
        root.SetParent(parent, false);
        if (sign.thing == HeardAs.SwimmingLine)
        {
            KitMesh plain = KitMesh.Of(BetweenShapes.Swimmer(seed, false)), lit = KitMesh.Of(BetweenShapes.Swimmer(seed, true));
            swimmers = new Transform[GoesByItself.Swimmers];
            for (int k = 0; k < swimmers.Length; k++) swimmers[k] = KitDrawn.Draw(root, "A fish of the line", GoesByItself.Lit(k) ? lit : plain, false);
            return;
        }
        KitDrawn.Draw(root, "Afloat", KitMesh.Of(HeardShapes.Of(sign.thing, seed)), sign.thing == HeardAs.WarmRaft);
        if (sign.thing == HeardAs.StrayKite) aloft = KitDrawn.Draw(root, "The kite", KitMesh.Of(BetweenShapes.Aloft(seed)), false);
    }

    static long DayOf(double now) => (long)System.Math.Floor(now / GameDay.Seconds);

    static double Since(double now, long day) => now - day * GameDay.Seconds;

    public static Vector2 At(HeardSign sign, double now, long day) => CitiesHeard.GoesTo(sign, Since(now, day));

    public static float Away(HeardSign sign, Vector2 here, double now) => World.Distance(here, At(sign, now, DayOf(now)));

    public static bool Seen(HeardSign sign, Vector2 here, double now, float hour) => Away(sign, here, now) < Mathf.Max(CitiesHeard.FinsKm, CitiesHeard.MetKm(sign.thing, hour)) * 1000f;

    public bool Shows(Vector2 here, double now, float hour) => World.Distance(here, At(sign, now, day)) < LetGoPast * Mathf.Max(CitiesHeard.FinsKm, CitiesHeard.MetKm(sign.thing, hour)) * 1000f;

    public int Lamps => sign.thing == HeardAs.WarmRaft ? 1 : sign.thing == HeardAs.SwimmingLine ? GoesByItself.Lights : 0;

    public Vector3 LampAt(int k) => swimmers != null ? swimmers[k * GoesByItself.LitEvery].TransformPoint(BetweenShapes.SwimmersLight) : root.TransformPoint(BetweenShapes.RaftLampAt);

    public float LampsWide => swimmers != null ? GoesByItself.LightWide : GoesByItself.LampWide;

    public void Goes(ISea sea, Vector3 eye, double now, float hour, SeaCompany gulls)
    {
        var flat = World.InScene(World.Near(At(sign, now, day), World.Of(new Vector2(eye.x, eye.z))));
        var at = new Vector3(flat.x, sea.Here ? sea.Level : 0f, flat.y);
        float away = new Vector2(at.x - eye.x, at.z - eye.z).magnitude;
        if (swimmers != null) Swim(sea, at, now, away);
        else Ride(sea, at, sign.thing switch { HeardAs.WarmRaft => RaftReach, HeardAs.FallenKite => ClothReach, _ => FloatReach });
        if (aloft != null)
        {
            aloft.gameObject.SetActive(sign.Shows(hour));
            aloft.localScale = Vector3.one * GoesByItself.Larger(away);
            aloft.rotation = Quaternion.Euler(0f, sign.toward, 0f) * GoesByItself.Kite(now);
        }
        else gulls.Keep(seed, at, now, away, sign.thing == HeardAs.WarmRaft ? 2f : 0f);
    }

    void Ride(ISea sea, Vector3 at, float reach)
    {
        var turn = Quaternion.Euler(0f, sign.toward, 0f);
        if (!sea.Here)
        {
            root.SetPositionAndRotation(at, turn);
            return;
        }
        Vector3 f = turn * Vector3.forward * reach, r = turn * Vector3.right * reach;
        (asked[0], asked[1], asked[2], asked[3], asked[4]) = (at, at + f, at - f, at + r, at - r);
        sea.SampleMany(asked, 5, heights, flows);
        at.y = heights[0];
        var along = new Vector3(f.x * 2f, heights[1] - heights[2], f.z * 2f);
        var across = new Vector3(r.x * 2f, heights[3] - heights[4], r.z * 2f);
        root.SetPositionAndRotation(at, Quaternion.LookRotation(along, Vector3.Cross(along, across)));
    }

    void Swim(ISea sea, Vector3 at, double now, float away)
    {
        root.SetPositionAndRotation(at, Quaternion.Euler(0f, sign.toward, 0f));
        for (int k = 0; k < swimmers.Length; k++)
        {
            var (place, turn) = GoesByItself.Swimmer(seed, k, now);
            var p = root.TransformPoint(place);
            if (sea.Here && away < SwimmersTo) p.y = sea.HeightAt(p) + place.y;
            swimmers[k].SetPositionAndRotation(p, root.rotation * turn);
        }
    }

    public void Gone() => Object.Destroy(root.gameObject);
}
