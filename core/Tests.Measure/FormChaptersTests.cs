// The chapters of the shaders' recording (FormChapters): each view is in one chapter and is one the bench has, home comes first and what is seen from far off next, and the files sort in that order with what was played by hand last.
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
        Assert.That(views.Where(v => !System.Text.RegularExpressions.Regex.IsMatch(v, @"^city-[\d.]+km-h[\d.]+$") && !bench.Contains($"\"{v}\"")), Is.Empty);
    }

    [Test]
    public void HomeIsFirstAndTheFilesSortInOrder()
    {
        Assert.That((FormChapters.All[0].name, FormChapters.All[1].name), Is.EqualTo(("home", "far")));
        var files = Enumerable.Range(0, FormChapters.All.Length).Append(-1).Select(FormChapters.FileOf).ToList();
        Assert.That(files, Is.EqualTo(files.OrderBy(f => f, StringComparer.Ordinal)));
        Assert.That(FormChapters.FileOf(FormChapters.Of("under-way")), Is.EqualTo("01-home"));
    }
}
