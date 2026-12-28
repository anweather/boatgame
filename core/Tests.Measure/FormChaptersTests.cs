// The chapters of the shaders' recording (FormChapters): each view is in one chapter and is one the bench has, home comes first, in every weather, and what is seen from far off next, and the files sort in that order with what was played by hand last.
using System;
using System.IO;
using System.Linq;
using NUnit.Framework;

public class FormChaptersTests
{
    static string BenchViews()
    {
        for (var at = new DirectoryInfo(AppContext.BaseDirectory); at != null; at = at.Parent)
        {
            string file = Path.Combine(at.FullName, "unity/Assets/Boat/Scripts/Measure/BenchViews.cs");
            if (File.Exists(file)) return File.ReadAllText(file);
        }
        throw new FileNotFoundException("BenchViews.cs");
    }

    [Test]
    public void EachViewIsTheBenchsAndInOneChapter()
    {
        string bench = BenchViews();
        var views = FormChapters.Views().ToList();
        Assert.That(views, Is.Unique);
        var places = views.Select(v => FormChapters.InWeather(v, out string place, out _, out _) ? place : v);
        Assert.That(places.Where(v => !System.Text.RegularExpressions.Regex.IsMatch(v, @"^city-[\d.]+km-h[\d.]+$") && !bench.Contains($"\"{v}\"")), Is.Empty);
    }

    [Test]
    public void HomeIsFirstAndTheFilesSortInOrder()
    {
        Assert.That(FormChapters.All.Take(4).Select(c => c.name), Is.EqualTo(new[] { "home", "walk", "weather", "far" }));
        var files = Enumerable.Range(0, FormChapters.All.Length).Append(-1).Select(FormChapters.FileOf).ToList();
        Assert.That(files, Is.EqualTo(files.OrderBy(f => f, StringComparer.Ordinal)));
        Assert.That(FormChapters.FileOf(FormChapters.Of("under-way")), Is.EqualTo("01-home"));
    }

    [Test]
    public void AViewInAnotherWeatherIsRead()
    {
        Assert.That(FormChapters.InWeather("dock-noon@rain-h18.1", out string place, out string weather, out float hour), Is.True);
        Assert.That((place, weather, hour), Is.EqualTo(("dock-noon", "rain", 18.1f)));
        Assert.That(FormChapters.InWeather("dock-noon", out _, out _, out _), Is.False);
        Assert.That(FormChapters.InWeather("city-8km-h12", out _, out _, out _), Is.False);
    }

    [Test]
    public void OnlyTheChaptersAskedForAreGoneThrough()
    {
        Assert.That(FormChapters.Views("home"), Is.EqualTo(FormChapters.All[0].views));
        Assert.That(FormChapters.Views("walk"), Is.Empty, "it is played, not looked at");
        Assert.That(FormChapters.Views("home,weather").Count, Is.EqualTo(FormChapters.All[0].views.Length + FormChapters.All[2].views.Length));
        Assert.That((FormChapters.Named("weather"), FormChapters.Named("nowhere"), FormChapters.Named(null)), Is.EqualTo((2, -1, -1)));
    }
}
