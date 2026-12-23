using System.Collections.Generic;
using __Game__.Rules;
using UnityEngine;
using Xunit;

// What must never happen to the flock, however it is tuned.
public static class FlockRun
{
    public static Vector3 Walker(int i) => Places.Flock + new Vector3(Mathf.Sin(i * 0.004f) * 12f, 0f, -12f + i * 0.02f);

    public static List<float> Numbers()
    {
        var said = new List<float>();
        var s = Flock.Make(Places.Flock, 7);
        for (int i = 0; i < 1500; i++)
        {
            Flock.Step(s, Walker(i), 3f, 1f / 60f);
            if (i % 50 != 0) continue;
            foreach (var b in s.birds)
            {
                said.Add(b.at.x);
                said.Add(b.at.y);
                said.Add(b.at.z);
                said.Add(b.turned);
            }
        }
        return said;
    }
}

public class FlockTests
{
    [Fact]
    public void Nobody_who_runs_can_touch_one()
    {
        var s = Flock.Make(Places.Flock, 7);
        var walker = Places.Flock + new Vector3(0f, 0f, -20f);
        float nearest = 99f;
        for (int i = 0; i < 480; i++)
        {
            walker.z += 5f / 60f;
            Flock.Step(s, walker, 5f, 1f / 60f);
            foreach (var b in s.birds) nearest = Mathf.Min(nearest, Vector3.Distance(b.at, walker));
        }
        Assert.True(nearest > 1.5f, $"one came to {nearest} m");
    }

    [Fact]
    public void All_come_down_again_and_near_home()
    {
        var s = Flock.Make(Places.Flock, 7);
        Flock.Step(s, Places.Flock, 5f, 1f / 60f);
        for (int i = 0; i < 60 * 30; i++) Flock.Step(s, Places.Flock + new Vector3(60f, 0f, 0f), 0f, 1f / 60f);
        foreach (var b in s.birds)
        {
            Assert.Equal(Flock.Mood.Pecks, b.mood);
            Assert.True(Vector3.Distance(b.at, Places.Flock) < Flock.CirclesWide * 2f + Flock.Spreads + Flock.LandsBeyond);
        }
    }
}
