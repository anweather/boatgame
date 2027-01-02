// A height asked of an island read from its file waits for nobody: the line where its sand ends takes a worker most of a second, and the picture stood still that long when somebody asked a height meanwhile.
using System.Reflection;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

public class ValleyFirstAskedTests
{
    [Test]
    public void AHeightIsAnsweredWhileAWorkerStillLaysTheSand()
    {
        var ground = IsleFileGroundTests.Isle().Eased();
        float known = ground.Shape(new Vector2(351.5f, -240f), out _, out _, out _);
        object held = typeof(IsleFileGround).GetField("looks", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(ground);
        lock (held)
        {
            var asked = Task.Run(() => ground.Shape(new Vector2(351.5f, -240f), out _, out _, out _));
            Assert.That(asked.Wait(5000), Is.True, "the height waited for whoever works on the island's looks");
            Assert.That(asked.Result, Is.EqualTo(known));
        }
    }
}
