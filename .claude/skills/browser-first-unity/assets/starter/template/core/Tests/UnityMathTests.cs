using UnityEngine;
using Xunit;

// The stand-ins behave as Unity's own do where people most often trip: what clamps, what wraps, what "equal" means. The values are worked out from Unity's published formulas; hold them against your Editor once, in its console.
public class UnityMathTests
{
    [Fact]
    public void Lerp_clamps_and_its_unclamped_twin_does_not()
    {
        Assert.Equal(10f, Mathf.Lerp(0f, 10f, 2f));
        Assert.Equal(20f, Mathf.LerpUnclamped(0f, 10f, 2f));
        Assert.Equal(new Vector3(1f, 1f, 1f), Vector3.Lerp(Vector3.zero, Vector3.one, 5f));
    }

    [Fact]
    public void Angles_go_the_short_way_round()
    {
        Assert.Equal(-20f, Mathf.DeltaAngle(10f, 350f), 3);
        Assert.Equal(5f, Mathf.Repeat(MovesTo(350f, 20f), 360f), 3);
    }

    static float MovesTo(float from, float to) => Mathf.MoveTowardsAngle(from, to, 15f);

    [Fact]
    public void Nearly_equal_is_equal()
    {
        Assert.True(new Vector3(1f, 2f, 3f) == new Vector3(1f, 2f, 3.000001f));
        Assert.False(new Vector3(1f, 2f, 3f) == new Vector3(1f, 2f, 3.001f));
    }

    [Fact]
    public void Halves_round_to_even()
    {
        Assert.Equal(2, Mathf.RoundToInt(2.5f));
        Assert.Equal(4, Mathf.RoundToInt(3.5f));
    }

    [Fact]
    public void A_turn_about_up_goes_from_ahead_to_the_right()
    {
        var v = Quaternion.Euler(0f, 90f, 0f) * Vector3.forward;
        Assert.True(v == Vector3.right);
        Assert.True(Quaternion.LookRotation(Vector3.right) * Vector3.forward == Vector3.right);
    }
}
