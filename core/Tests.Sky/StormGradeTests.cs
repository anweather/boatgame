using NUnit.Framework;
using UnityEngine;

// A storm's own light (B159): the grade is nothing in fair weather and under a light storm's edge, whole at a great storm's heart and most of the way in a gale's, and the air it clears near the eye leaves a shape that far as the clear air alone would, the far air as it was.
public class StormGradeTests
{
    static WeatherCells.Local Storm(float storm, float size) => new() { storm = storm, size = size };

    [Test]
    public void NoGradeInFairWeatherAndWholeAtAGreatStormsHeart()
    {
        Assert.AreEqual(0f, Sky.StormGrade(Storm(0f, 0f)));
        Assert.AreEqual(0f, Sky.StormGrade(Storm(0.3f, 0.2f)));
        Assert.AreEqual(1f, Sky.StormGrade(Storm(1f, 0.95f)), 0.01f);
        Assert.That(Sky.StormGrade(Storm(1f, 0.5f)), Is.InRange(0.5f, 0.9f));
    }

    [Test]
    public void TheClearedAirKeepsANearShapeAndTheFarAsItWas()
    {
        var air = Air.Of(Air.Clear, 1f, 1f, 0.9f, 0f, 0f, 0f, 1f, new Color(0.5f, 0.5f, 0.5f));
        var cleared = air.ClearNear(Sky.ClearNearest);
        Assert.AreEqual(air.Shaders, air.ClearNear(0f).Shaders);
        Assert.AreEqual(Mathf.Exp(-Sky.ClearNearest * air.Linear), cleared.Seen(Sky.ClearNearest), 1e-6f);
        Assert.Less(air.Seen(Sky.ClearNearest), cleared.Seen(Sky.ClearNearest));
        Assert.AreEqual(Sky.ClearNearest, cleared.Shaders.w);
    }
}
