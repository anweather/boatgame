using NUnit.Framework;
using UnityEngine;

// How far a voice carries (NetVoice): plain near, fainter with distance, gone past its reach; and
// through the horn, heard where a plain voice is long gone.
public class VoiceTests
{
    static AudioSource Source(bool horn)
    {
        var go = new GameObject("voice") { hideFlags = HideFlags.HideAndDontSave };
        var source = go.AddComponent<AudioSource>();
        NetVoice.Configure(source, horn);
        return source;
    }

    [Test]
    public void AVoiceFallsOffWithDistanceAndTheHornCarries()
    {
        var plain = Source(false);
        var horn = Source(true);
        try
        {
            Assert.AreEqual(1f, NetVoice.Gain(plain, 1f), 1e-3f, "full beside you");
            Assert.AreEqual(1f, NetVoice.Gain(plain, NetVoice.Near), 0.02f, "full at arm's length");
            float last = 1f;
            for (float d = NetVoice.Near; d <= NetVoice.Far; d += 1f)
            {
                float g = NetVoice.Gain(plain, d);
                Assert.LessOrEqual(g, last + 1e-4f, $"never louder further off (at {d} m)");
                last = g;
            }
            Assert.Less(NetVoice.Gain(plain, 30f), 0.15f, "faint across a few boat's lengths");
            Assert.AreEqual(0f, NetVoice.Gain(plain, NetVoice.Far + 1f), 1e-4f, "gone past its reach");
            Assert.Greater(NetVoice.Gain(horn, 100f), 0.3f, "the horn is heard at a hundred metres");
            Assert.AreEqual(0f, NetVoice.Gain(horn, NetVoice.HornFar + 1f), 1e-4f, "and it too has an end");
        }
        finally
        {
            Object.DestroyImmediate(plain.gameObject);
            Object.DestroyImmediate(horn.gameObject);
        }
    }
}
