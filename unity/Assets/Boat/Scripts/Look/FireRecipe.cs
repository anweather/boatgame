using UnityEngine;

// A fire's recipe for the baked flipbooks (X37, the study docs/design/studies/fire-rendering.md; bolder and faster in X41): its grid (512 px a frame for the torch and the bonfire, drawn near on few big cards), its loop, its fuel's bed and the numbers its flow is stepped by, and the four the game bakes (the torch, the bonfire, the meadow's wall, the ship's fire); and its heat's contrast, an S-curve about the middle, so bodies read near-solid and edges crisp. Lengths are in frames (the frame is 1 by 1), times in seconds.
public sealed class FireRecipe
{
    public string Name;
    public int Seed = 37;
    public int Grid = 256;
    public int Frames = 64;
    public int BlendFrames = 16;
    public float LoopSeconds = 3f;
    public int StepsPerFrame = 3;
    public float WarmSeconds = 2.5f;
    public int PressurePasses = 40;
    public bool Tiles;

    public float BedCentre = 0.5f;
    public float BedWidth = 0.2f;
    public float BedHeight = 0.04f;
    public float BedFloor = 0.03f;
    public float BedSoft = 0.45f;
    public float Fuel = 1f;
    public float Rise = 0.25f;
    public float Licks = 6f;
    public float LickDepth = 0.75f;
    public float LickRate = 2f;
    public float PulseHz = 2f;
    public float PulseDepth = 0.3f;

    public float Burn = 1.8f;
    public float Heat = 5f;
    public float Soot = 0.25f;
    public float Cool = 8f;
    public float CoolHot = 1f;
    public float CoolFloor = 0.8f;
    public float Lift = 8f;
    public float SootWeight = 0.1f;
    public float Swirl = 3f;
    public float SootFade = 0.6f;
    public float Drag = 1.5f;
    public float Stir = 1.8f;
    public float StirScale = 10f;
    public float StirRate = 2f;
    public float StirClimb = 1f;
    public float HeatTop = 0.75f;
    public float Contrast = 1f;

    public float FrameSeconds => LoopSeconds / Frames;
    public float StepSeconds => FrameSeconds / StepsPerFrame;
    public float Pulses => Mathf.Max(1f, Mathf.Round(PulseHz * LoopSeconds));
    public float PulseAt(float t) => 1f + PulseDepth * Mathf.Sin(2f * Mathf.PI * Pulses * t / LoopSeconds);

    public float Shaped(float heat)
    {
        float h = Mathf.Clamp01(heat);
        if (Contrast == 1f || h <= 0f || h >= 1f) return h;
        float a = Mathf.Pow(h, Contrast), b = Mathf.Pow(1f - h, Contrast);
        return a / (a + b);
    }

    public FireRecipe Sized(int grid, int frames, int blend)
    {
        var r = (FireRecipe)MemberwiseClone();
        r.Grid = grid;
        r.Frames = frames;
        r.BlendFrames = blend;
        return r;
    }

    public static FireRecipe Torch() => new FireRecipe
    {
        Name = "torch",
        Seed = 371,
        LoopSeconds = 2f,
        BedWidth = 0.34f,
        BedHeight = 0.06f,
        Fuel = 1.2f,
        Rise = 0.9f,
        Licks = 2f,
        LickDepth = 0.6f,
        LickRate = 6f,
        PulseHz = 5f,
        PulseDepth = 0.3f,
        Burn = 4f,
        Lift = 7f,
        Stir = 2.2f,
        StirScale = 7f,
        StirRate = 4.5f,
        Soot = 0.15f,
        Swirl = 2f,
        Cool = 16f,
        BedSoft = 1f,
        CoolFloor = 2.5f,
        Grid = 512,
        PressurePasses = 80,
        Contrast = 1.5f,
        HeatTop = 0.7f,
        StepsPerFrame = 6,
    };

    public static FireRecipe Bonfire() => new FireRecipe
    {
        Name = "bonfire",
        Seed = 372,
        LoopSeconds = 4f,
        BedWidth = 0.7f,
        BedHeight = 0.08f,
        Fuel = 1f,
        Rise = 0.4f,
        Licks = 6f,
        LickDepth = 0.65f,
        LickRate = 2.1f,
        PulseHz = 2f,
        PulseDepth = 0.25f,
        Burn = 2.2f,
        Soot = 0.3f,
        Grid = 512,
        PressurePasses = 80,
        Lift = 9f,
        Heat = 5f,
        Cool = 8f,
        Contrast = 1.5f,
        StirRate = 2.4f,
        Stir = 2.4f,
        HeatTop = 0.75f,
        StepsPerFrame = 6,
    };

    public static FireRecipe MeadowWall() => new FireRecipe
    {
        Name = "meadow",
        Seed = 373,
        LoopSeconds = 3f,
        Tiles = true,
        BedWidth = 1f,
        BedHeight = 0.05f,
        Fuel = 1f,
        Rise = 0.25f,
        Licks = 12f,
        LickDepth = 0.5f,
        LickRate = 3f,
        PulseHz = 2f,
        PulseDepth = 0.15f,
        Burn = 4f,
        Lift = 6f,
        StirScale = 12f,
        Soot = 0.4f,
        Cool = 12f,
        Contrast = 1.6f,
        HeatTop = 0.7f,
    };

    public static FireRecipe ShipFire() => new FireRecipe
    {
        Name = "ship",
        Seed = 374,
        LoopSeconds = 4f,
        BedWidth = 0.8f,
        BedHeight = 0.1f,
        Fuel = 1.2f,
        Rise = 0.4f,
        Licks = 6f,
        LickDepth = 0.7f,
        LickRate = 2f,
        PulseHz = 1.5f,
        PulseDepth = 0.35f,
        Burn = 1.6f,
        Cool = 8f,
        Lift = 10f,
        Swirl = 4f,
        Stir = 2.2f,
        StirScale = 7f,
        Soot = 0.7f,
        SootFade = 0.25f,
        StirRate = 3f,
        Contrast = 1.4f,
        HeatTop = 0.8f,
        StepsPerFrame = 6,
    };

    public static FireRecipe[] All() => new[] { Torch(), Bonfire(), MeadowWall(), ShipFire() };
}
