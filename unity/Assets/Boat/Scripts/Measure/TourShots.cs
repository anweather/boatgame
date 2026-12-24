using System.IO;
using UnityEngine;

// The scripted run's pictures of one of its legs (-tour-shots <folder>, -tour-shots-leg <number>): the swim's at its own moments, any other leg's each second.
public sealed class TourShots
{
    const string FolderFlag = "-tour-shots", LegFlag = "-tour-shots-leg", SwimLeg = "8";

    const float Every = 1f;

    static readonly float[] SwimAt = { 0.5f, 0.6f, 2f, 5f, 10f };

    readonly string folder = SwitchValue.After(FolderFlag), leg = SwitchValue.After(LegFlag) ?? SwimLeg;
    int taken;

    float NextAt => leg != SwimLeg ? (taken + 1) * Every : taken < SwimAt.Length ? SwimAt[taken] : float.MaxValue;

    public void Take(string stretch, float time)
    {
        if (string.IsNullOrEmpty(folder) || !stretch.StartsWith(leg + " ")) return;
        if (time < 0.05f) taken = 0;
        float at = NextAt;
        if (time < at) return;
        Directory.CreateDirectory(folder);
        string name = leg == SwimLeg ? "swim" : "leg" + leg;
        ScreenCapture.CaptureScreenshot(Path.Combine(folder, string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0}-{1:0.0}s.png", name, at)));
        taken++;
    }
}
