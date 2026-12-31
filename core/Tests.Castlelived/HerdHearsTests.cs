// The castle town's herd takes its step on the worker that draws it (710): what it heard on the picture's own thread is its own copy, so the lists filled anew for the next picture change nothing, and it stands where a herd stands that took the step at once. Prints what one step costs with the town's people about.
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class HerdHearsTests
{
    const float Hour = 200f;

    static List<CastleBeast> Kept()
    {
        var at = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(at.FullName, "unity", "Assets"))) at = at.Parent;
        return CastleKept.Read(File.ReadAllBytes(Path.Combine(at.FullName, "unity", "Assets", "Resources", CastleKept.Folder, CastleKept.File + ".bytes"))).beasts;
    }

    [Test]
    public void AHerdThatHeardStandsWhereOneStandsThatStepped()
    {
        var kept = Kept();
        CastleHerd Herd() => new(kept, _ => 0f, Vector2.zero, 1, 3, Hour);
        CastleHerd atOnce = Herd(), later = Herd();
        var crew = new List<BeastCrew>();
        var others = new List<Vector3>();
        double took = 0.0;
        int steps = 0;
        bool anyGaveWay = false;
        for (int picture = 0; picture < 200; picture++)
        {
            float t = 11f * Hour + picture * 0.1f;
            crew.Clear();
            others.Clear();
            crew.Add(new BeastCrew { who = 0, feet = atOnce.all[picture % kept.Count].day.At(t).at + Vector3.right * 0.4f });
            for (int k = 0; k < 300; k++) others.Add(atOnce.all[k % kept.Count].day.At(t).at + new Vector3(0.3f + k * 0.01f, 0f, 0.05f * (picture % 7)));
            long from = Stopwatch.GetTimestamp();
            atOnce.Step(3600.0 + t, t, crew, others);
            took += Stopwatch.GetElapsedTime(from).TotalMilliseconds;
            steps++;
            later.Hears(3600.0 + t, t, crew, others);
            crew.Clear();
            for (int k = 0; k < others.Count; k++) others[k] = Vector3.zero;
            later.StepAsHeard();
            for (int k = 0; k < kept.Count; k++)
            {
                Assert.AreEqual(atOnce.all[k].aside, later.all[k].aside, $"beast {k} at picture {picture}");
                anyGaveWay |= later.all[k].aside != Vector2.zero;
            }
        }
        Assert.IsTrue(anyGaveWay);
        TestContext.Out?.WriteLine($"{kept.Count} beasts, 300 people about: {took / steps:0.00} ms a picture asked, ten a second");
    }
}
