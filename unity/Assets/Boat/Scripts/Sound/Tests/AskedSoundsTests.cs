using NUnit.Framework;

public class AskedSoundsTests
{
    [Test]
    public void TheSoundModuleAnswersInTheEditor() => Assert.IsTrue(Sounds.Answered);

    [Test]
    public void EverySoundTheLandAndTheBoatsAskForIsMade()
    {
        string[] asked = { "Bell: rung", "Bell: flat", "Gong", "Offering", "Calm stone", "Peg: knock", "Door: baleen", "Door: mat", "Door: planks", "Door: rattle", "Door: bar", "Hurry: sign", "Hurry: light", "Hurry: wind", "Charm: swell", "Charm: chime", "Charm: fizz", "Pole: strike", "Pole: fend" };
        string[] groups = { "Bell", "Bell", "Switch", "Switch", "Switch", "Peg", "Door", "Door", "Door", "Door", "Door", "Hurry", "Hurry", "Hurry", "Charm", "Charm", "Charm", "Pole", "Pole" };
        float[] seconds = { 2.6f, 0.35f, NewSounds.On ? 5f : 4f, 1.2f, 0.8f, 0.3f, 0.7f, 0.35f, 0.4f, 0.45f, 0.5f, 1f, 1.4f, 1.2f, 0.8f, 0.9f, 0.5f, 0.35f, 0.25f };
        for (int i = 0; i < asked.Length; i++)
        {
            var clip = AskedSounds.Clip(asked[i]);
            Assert.IsNotNull(clip, asked[i]);
            Assert.AreEqual(asked[i], clip.name);
            Assert.AreEqual((int)(seconds[i] * Noise.Rate), clip.samples, asked[i]);
            Assert.AreEqual(groups[i], AskedSounds.GroupOf(asked[i]));
            Assert.AreSame(clip, AskedSounds.Clip(asked[i]), "made once");
        }
        Assert.IsNull(AskedSounds.Clip("no such sound"));
    }
}
