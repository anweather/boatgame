using System.Collections.Generic;
using __Game__.Rules;
using UnityEngine;
using Xunit;

// How walking and jumping must hold, whatever its numbers are.
public static class WalkerRun
{
    public static List<float> Numbers()
    {
        var said = new List<float>();
        var s = Walker.Make(Vector3.zero);
        Ground stairs = at => Mathf.Floor(Mathf.Repeat(at.x + at.z, 9f)) * 0.3f;
        for (int i = 0; i < 2000; i++)
        {
            float turns = i * 0.004f;
            Walker.Step(s, new Vector2(Mathf.Sin(turns), Mathf.Cos(turns)), i % 90 < 1 + i % 25, stairs, 1f / 60f);
            if (i % 10 != 0) continue;
            said.Add(s.at.x);
            said.Add(s.at.y);
            said.Add(s.at.z);
            said.Add(s.eye);
        }
        return said;
    }
}

public class WalkerTests
{
    static float Flat(Vector3 at) => 0f;

    static float Top(float dt, int letsGoAfter)
    {
        var s = Walker.Make(Vector3.zero);
        float top = 0f;
        for (int i = 0; i < 2f / dt; i++)
        {
            Walker.Step(s, Vector2.zero, i < letsGoAfter, Flat, dt);
            top = Mathf.Max(top, s.at.y);
        }
        Assert.True(s.stands);
        return top;
    }

    [Theory]
    [InlineData(1f / 30f)]
    [InlineData(1f / 60f)]
    [InlineData(1f / 144f)]
    public void A_jump_goes_as_high_as_it_says_at_any_frame_rate(float dt) => Assert.InRange(Top(dt, 999), Walker.JumpsUp * 0.95f, Walker.JumpsUp * 1.01f);

    [Fact]
    public void Letting_go_makes_it_lower() => Assert.True(Top(1f / 60f, 2) < Walker.JumpsUp * 0.75f);

    [Fact]
    public void A_wish_that_fades_to_nothing_asks_about_no_place_without_end()
    {
        var s = Walker.Make(Vector3.zero);
        float wish = 1f;
        for (int i = 0; i < 300; i++, wish *= 0.7f)
            Walker.Step(s, new Vector2(wish, wish * 1e-6f), false, at => { Assert.True(at.magnitude < 100f, $"asked about {at.x}, {at.z}"); return 0f; }, 1f / 60f);
    }

    [Fact]
    public void A_wall_higher_than_a_step_stops_one()
    {
        var s = Walker.Make(Vector3.zero);
        for (int i = 0; i < 300; i++) Walker.Step(s, new Vector2(0f, 1f), false, at => at.z > 3f ? Walker.StepsUp + 0.1f : 0f, 1f / 60f);
        Assert.InRange(s.at.z, 2f, 3f);
        Assert.Equal(0f, s.at.y);
    }
}
