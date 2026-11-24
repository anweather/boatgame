using UnityEngine;

// What a patch is made of (D38, X11): the heat it catches at (a damp patch must first be held at it for dampHolds seconds, smoking, while the heat drives the damp off; a soaked one never catches), how long it burns, the heat it gives each neighbour a second while it burns, and how long sun and a fresh wind take to dry it a step (damp to dry, soaked to damp). Worked into whole numbers a step (Patches.StepSeconds) once, so the step is the same sums on every machine. Its numbers follow the 5e game's materials (docs/design/studies/5e-effects-engine.md) and the deck prototype (issue #79): plank burns about 30 s, thatch and canvas fast, a mast's timber long, tar hot; a hut's woven wall (X12) between plank and thatch.
public sealed class PatchMaterial
{
    public const int HeatScale = 16, WeightOne = 16;

    public readonly string name;
    public readonly float catchHeat, burnSeconds, heatOut, dampHolds, dampDries, soakedDries;
    public readonly int catchAt, burnSteps, give, dampDryMs, soakedDryMs, heatDriesMs;

    public PatchMaterial(string name, float catchHeat, float burnSeconds, float heatOut, float dampHolds, float dampDries, float soakedDries)
    {
        this.name = name;
        this.catchHeat = catchHeat;
        this.burnSeconds = burnSeconds;
        this.heatOut = heatOut;
        this.dampHolds = dampHolds;
        this.dampDries = dampDries;
        this.soakedDries = soakedDries;
        catchAt = Mathf.RoundToInt(catchHeat * HeatScale);
        burnSteps = Mathf.Max(1, Mathf.RoundToInt(burnSeconds / Patches.StepSeconds));
        give = Mathf.Max(1, Mathf.RoundToInt(heatOut * Patches.StepSeconds * HeatScale));
        dampDryMs = Mathf.RoundToInt(dampDries * 1000f);
        soakedDryMs = Mathf.RoundToInt(soakedDries * 1000f);
        heatDriesMs = Mathf.Max(1, Mathf.RoundToInt(dampDries / Mathf.Max(dampHolds, Patches.StepSeconds) * Patches.StepSeconds * 1000f));
    }

    public static readonly PatchMaterial Plank = new("plank", 100f, 30f, 16f, 15f, 600f, 1200f);
    public static readonly PatchMaterial MastTimber = new("mast timber", 140f, 120f, 20f, 30f, 900f, 1800f);
    public static readonly PatchMaterial Canvas = new("canvas", 50f, 8f, 40f, 5f, 120f, 300f);
    public static readonly PatchMaterial Thatch = new("thatch", 40f, 15f, 60f, 6f, 300f, 900f);
    public static readonly PatchMaterial TarredPlank = new("tarred plank", 75f, 45f, 24f, 10f, 600f, 1200f);
    public static readonly PatchMaterial Wattle = new("woven wall", 60f, 20f, 30f, 8f, 400f, 900f);

    public static readonly PatchMaterial[] All = { Plank, MastTimber, Canvas, Thatch, TarredPlank, Wattle };

    public int CatchAt(Wetness wet) => wet == Wetness.Soaked ? int.MaxValue : catchAt;

    public int DriesInMs(Wetness wet) => wet == Wetness.Damp ? dampDryMs : wet == Wetness.Soaked ? soakedDryMs : 0;

    public override string ToString() => name;
}
