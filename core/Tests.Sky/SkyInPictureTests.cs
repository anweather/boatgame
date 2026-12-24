using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

// Whether any sky is in the picture (SkyInPicture): held against every dot of pictures turned every way, never saying none where one dot looks over the line, and saying none looking down at the ground.
public class SkyInPictureTests
{
    static (Vector3 right, Vector3 up, Vector3 forward, Vector2 tan) Looking(float yaw, float pitch, float roll, float fov, float aspect)
    {
        var turn = Quaternion.Euler(-pitch, yaw, roll);
        float tall = Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad);
        return (turn * Vector3.right, turn * Vector3.up, turn * Vector3.forward, new Vector2(tall * aspect, tall));
    }

    static bool AnyDot((Vector3 right, Vector3 up, Vector3 forward, Vector2 tan) l, float lowest)
    {
        for (int j = 0; j <= 40; j++)
            for (int i = 0; i <= 40; i++)
                if ((l.forward + l.right * (l.tan.x * (i / 20f - 1f)) + l.up * (l.tan.y * (j / 20f - 1f))).normalized.y > lowest) return true;
        return false;
    }

    [Test]
    public void NoneIsSaidOnlyWhereNoDotLooksOverTheLine()
    {
        int none = 0;
        for (int pitch = -90; pitch <= 90; pitch += 3)
            for (int roll = 0; roll < 360; roll += 15)
                foreach (float fov in new[] { 20f, 60f, 100f })
                    foreach (float eye in new[] { 1.6f, 120f })
                    {
                        var l = Looking(37f, pitch, roll, fov, 16f / 9f);
                        float lowest = SkyInPicture.Lowest(WorldShapes.Earth.HorizonDip(eye));
                        bool any = SkyInPicture.Any(l.right, l.up, l.forward, l.tan, lowest);
                        if (AnyDot(l, lowest)) Assert.That(any, Is.True, $"pitch {pitch}, roll {roll}, field {fov}");
                        if (!any) none++;
                    }
        Assert.That(none, Is.GreaterThan(100));
    }

    [TestCase(-45f, false)]
    [TestCase(-90f, false)]
    [TestCase(-33f, true)]
    [TestCase(-10f, true)]
    [TestCase(20f, true)]
    public void LookingDownAtTheBeachThereIsNone(float pitch, bool any)
    {
        var l = Looking(60f, pitch, 0f, 60f, 16f / 9f);
        Assert.That(SkyInPicture.Any(l.right, l.up, l.forward, l.tan, SkyInPicture.Lowest(WorldShapes.Earth.HorizonDip(2.6f))), Is.EqualTo(any));
    }

    [Test]
    public void TheCloudsAreAskedForBeforeTheShaderTracesAny()
    {
        string folder = TestContext.CurrentContext.TestDirectory;
        while (folder != null && !Directory.Exists(Path.Combine(folder, "unity", "Assets"))) folder = Path.GetDirectoryName(folder);
        string traced = File.ReadAllText(Path.Combine(folder, "unity/Assets/Boat/Scripts/Sky/Shaders/CloudTraced.hlsl"));
        Assert.That(float.Parse(Regex.Match(traced, @"CloudsUnderTheHorizon = ([\d.]+)").Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture), Is.EqualTo(SkyInPicture.TracedUnder));
    }
}
