// The note of the wind in a gap (brief 427) is low and its own: nearly all of it stands about the tone it is made at, it swells and sinks and does not stop, and it is never clipped.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class GapRecipesTests
{
    static double At(float[] data, double hz)
    {
        double re = 0, im = 0;
        for (int i = 0; i < Noise.Rate * 4; i++)
        {
            double a = 2.0 * System.Math.PI * hz * i / Noise.Rate;
            re += data[i] * System.Math.Cos(a);
            im += data[i] * System.Math.Sin(a);
        }
        return re * re + im * im;
    }

    [Test]
    public void ItStandsAboutItsLowTone()
    {
        var data = GapRecipes.Note.Looped();
        double Band(double from, double to) => Enumerable.Range(0, (int)((to - from) * 4)).Sum(k => At(data, from + k * 0.25));
        double low = Band(GapRecipes.Hz - 10, GapRecipes.Hz + 10), below = Band(30, 50), above = Band(150, 170);
        TestContext.Out?.WriteLine($"at the tone {low:0}, below {below:0}, above {above:0}, peak {data.Max(Mathf.Abs):0.00}");
        Assert.Greater(low, 12 * below);
        Assert.Greater(low, 12 * above);
        Assert.Less(data.Max(Mathf.Abs), 0.99f);
    }

    [Test]
    public void ItSwellsAndNeverStops()
    {
        var data = GapRecipes.Note.Looped();
        var loud = Enumerable.Range(0, data.Length / Noise.Rate).Select(s => Mathf.Sqrt(data.Skip(s * Noise.Rate).Take(Noise.Rate).Average(v => v * v))).ToList();
        Assert.Greater(loud.Min(), 0.01f, "it stops");
        Assert.Greater(loud.Max(), 1.5f * loud.Min(), "it stands still");
    }
}
