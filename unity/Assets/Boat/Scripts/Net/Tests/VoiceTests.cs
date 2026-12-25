using NUnit.Framework;
using UnityEngine;

// How far a voice carries (NetVoice, B64): loud at arm's length, 3 dB fainter each time the distance doubles, gone past its reach; and through the horn, heard where a plain voice is long gone.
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
    public void AlongADeckAVoiceIsTheSameNearAndCarriesFurther()
    {
        const float reach = 40f;
        var plain = Source(false);
        var deck = Source(false);
        NetVoice.Configure(deck, false, reach);
        try
        {
            for (float d = NetVoice.Near; d <= NetVoice.Far * 0.6f; d += 0.5f)
                Assert.AreEqual(NetVoice.Gain(plain, d), NetVoice.Gain(deck, d), 0.02f, $"nothing changes near (at {d} m)");
            Assert.AreEqual(Voices.Fall(NetVoice.Near, reach, 24f, NetVoice.Steep), NetVoice.Gain(deck, 24f), 0.02f, "the bow, from the wheel");
            Assert.AreEqual(0f, NetVoice.Gain(deck, reach + 1f), 1e-4f, "gone past its reach");
        }
        finally
        {
            Object.DestroyImmediate(plain.gameObject);
            Object.DestroyImmediate(deck.gameObject);
        }
    }

    [Test]
    public void AVoiceIsLouderTheNearerAndTheHornCarries()
    {
        var plain = Source(false);
        var horn = Source(true);
        try
        {
            Assert.AreEqual(1f, NetVoice.Gain(plain, NetVoice.Near), 0.03f, "full at arm's length");
            Assert.AreEqual(Noise.Amplitude(-3f), NetVoice.Gain(plain, 2f * NetVoice.Near), 0.03f, "3 dB fainter twice as far");
            Assert.AreEqual(Noise.Amplitude(-9f), NetVoice.Gain(plain, 8f * NetVoice.Near), 0.03f, "9 dB fainter eight times as far");
            float last = 1f;
            for (float d = NetVoice.Near; d <= NetVoice.Far; d += 0.5f)
            {
                float g = NetVoice.Gain(plain, d);
                Assert.LessOrEqual(g, last + 1e-4f, $"never louder further off (at {d} m)");
                Assert.GreaterOrEqual(NetVoice.Gain(horn, d), g, $"the horn is never quieter (at {d} m)");
                last = g;
            }
            Assert.Less(NetVoice.Gain(plain, 20f), Noise.Amplitude(-16f), "faint by twenty metres");
            Assert.AreEqual(0f, NetVoice.Gain(plain, NetVoice.Far + 1f), 1e-4f, "gone past its reach");
            Assert.Greater(NetVoice.Gain(horn, 100f), 0.3f, "the horn is heard at a hundred metres");
            Assert.AreEqual(0f, NetVoice.Gain(horn, NetVoice.HornFar + 1f), 1e-4f, "and it too has an end");
            Assert.Greater(NetVoice.LoudDb, 0f, "a voice is made louder as it arrives, to be heard over a storm close to");
        }
        finally
        {
            Object.DestroyImmediate(plain.gameObject);
            Object.DestroyImmediate(horn.gameObject);
        }
    }
}
