using UnityEngine;

// A loose thing that burns (#1592): a bundle of flax, a rolled sail, the mat, the poles or a roll of roof lying dry on a raft or in a hand, cut into a few patches along its length by what it is made of (PatchMaterial, the ship's own). It burns wherever it is carried, is put out by water, by rain or by falling into the sea, and is gone when all of it has burnt through. What is wet, stone, shell or fish does not burn. Plain C#, built in the core.
public sealed class DryCargo : BurningThing
{
    public const string Kept = "loose thing ";

    public readonly int id;

    public DryCargo(int id, PatchMaterial material, float length) : base(Cut(material, length)) => this.id = id;

    public static string NameOf(int id) => Kept + id;

    public static PatchMaterial Of(LooseKind kind) => kind switch
    {
        LooseKind.Flax or LooseKind.ShelterRoll => PatchMaterial.Thatch,
        LooseKind.OldSail or LooseKind.WovenSail => PatchMaterial.Canvas,
        LooseKind.RaftMat => PatchMaterial.Wattle,
        LooseKind.RackPoles or LooseKind.Hook or LooseKind.Oar => PatchMaterial.Plank,
        _ => null,
    };

    static Patches Cut(PatchMaterial material, float length)
    {
        var set = new Patches();
        PatchShapes.Strip(set, "the bundle", material, Vector3.back * (length * 0.5f), Vector3.forward * (length * 0.5f));
        set.Finish();
        return set;
    }

    public override Vector3 LocalNow(int i) => set.PlaceOf(i);

    public bool Gone => set.CountOf(set.BurntThrough) == set.Count;

    public void Step(in RaftAir air)
    {
        for (int i = 0; i < now.Length; i++)
        {
            float sea = air.seaAt(now[i]);
            if (now[i].y <= sea) set.Wet(i, Wetness.Soaked);
            else if (now[i].y <= sea + air.spray) set.Wet(i, Wetness.Soaked);
        }
        fire.Step(air.rain, air.sun, air.Dries);
    }
}

public readonly struct RaftAir
{
    public readonly float rain, sun, spray;
    public readonly Vector3 wind;
    public readonly System.Func<Vector3, float> seaAt;

    public const float SprayFrom = 6f, SprayFull = 14f, SprayHigh = 0.9f, SprayCalm = 0.05f;

    public RaftAir(float rain, float sun, Vector3 wind, System.Func<Vector3, float> seaAt)
    {
        this.rain = rain;
        this.sun = sun;
        this.wind = wind;
        this.seaAt = seaAt;
        spray = SprayAt(wind.magnitude);
    }

    public float Dries => wind.magnitude;

    public static float SprayAt(float wind) => Mathf.Lerp(SprayCalm, SprayHigh, Mathf.InverseLerp(SprayFrom, SprayFull, wind));
}
