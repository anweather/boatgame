using NUnit.Framework;

// The clouds' gathering that counts how often each dot was worked out (CloudsAtOnce, brief 579): off unless asked for.
public class CloudsAtOnceTests
{
    [Test]
    public void OffUnlessAskedFor() => Assert.That(CloudsAtOnce.On, Is.False);
}
