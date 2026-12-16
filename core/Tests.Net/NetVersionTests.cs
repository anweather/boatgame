// A join on another version is refused, naming both (B336).
using NUnit.Framework;

public class NetVersionTests
{
    [Test, Category("Smoke")]
    public void TheSameVersionJoinsAnotherIsRefusedNamingBoth()
    {
        Assert.IsNull(NetVersion.Refusal("0.0.13", NetVersion.Of(NetVersion.Data("0.0.13"))));
        var why = NetVersion.Refusal("0.0.13", NetVersion.Of(NetVersion.Data("0.0.12")));
        StringAssert.Contains("0.0.13", why);
        StringAssert.Contains("0.0.12", why);
        StringAssert.Contains("Start Boat again to update", why);
        StringAssert.Contains("unknown", NetVersion.Refusal("0.0.13", NetVersion.Of(null)));
    }
}
