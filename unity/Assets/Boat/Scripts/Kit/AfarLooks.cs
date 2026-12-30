using System.Collections.Generic;

// What one worker keeps of its looks at a far-off building, used again for the next (Begin): what each look hits and how deep, and what is told of each dot.
public sealed class AfarLooks
{
    readonly List<(int[] hit, float[] deep)> looks = new();
    readonly List<AfarTold> told = new();
    int looked, tellings;

    public void Begin()
    {
        looked = 0;
        tellings = 0;
    }

    public (int[] hit, float[] deep) Look(int dots)
    {
        if (looked == looks.Count) looks.Add(default);
        if (looks[looked].hit is not { } had || had.Length < dots) looks[looked] = (new int[dots], new float[dots]);
        return looks[looked++];
    }

    public AfarTold Told()
    {
        if (tellings == told.Count) told.Add(new AfarTold(AfarLight.Suns));
        else told[tellings].Forget();
        return told[tellings++];
    }
}
