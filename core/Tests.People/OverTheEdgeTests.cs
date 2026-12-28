using NUnit.Framework;

// Going over the edge of a town with nothing under it (OverTheEdge): nothing happens above the height it says; under it the dark closes, the body is set back once while it is whole, and the dark lifts; it can happen again.
public class OverTheEdgeTests
{
    const float Dt = 1f / 60f, Under = -9f;

    [Test]
    public void WhoWalksAboveIsLeftAlone()
    {
        var edge = new OverTheEdge(Under);
        for (int k = 0; k < 600; k++) Assert.IsFalse(edge.Step(Under + 0.01f, Dt));
        Assert.IsFalse(edge.Falls);
        Assert.AreEqual(0f, edge.Dark);
    }

    [Test]
    public void OneIsSetBackOnceInTheDark([Values(1f / 144f, 1f / 60f, 0.4f, 5f)] float dt)
    {
        var edge = new OverTheEdge(Under);
        for (int twice = 0; twice < 2; twice++)
        {
            int back = 0;
            float feet = Under - 1f, took = 0f;
            do
            {
                took += dt;
                if (edge.Step(feet, dt))
                {
                    back++;
                    feet = 4f;
                    Assert.AreEqual(1f, edge.Dark);
                }
                else if (back == 0) feet -= 14f * dt;
            } while (edge.Falls);
            Assert.AreEqual(1, back);
            Assert.AreEqual(0f, edge.Dark);
            Assert.GreaterOrEqual(took, OverTheEdge.Over - 0.01f);
        }
    }

    [Test]
    public void ATownThatSaysNoHeightLosesNobody()
    {
        var edge = new OverTheEdge(float.NegativeInfinity);
        Assert.IsFalse(edge.Step(-5000f, 10f));
        Assert.IsFalse(edge.Falls);
    }
}
