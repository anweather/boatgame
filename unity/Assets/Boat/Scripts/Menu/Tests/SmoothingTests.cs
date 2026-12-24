using NUnit.Framework;

// The edge smoothing setting (B405, #1647): on, the picture is drawn with four samples a pixel; off, with one, as before it.
public class SmoothingTests
{
    [Test]
    public void OnDrawsFourSamplesAndOffOne()
    {
        int was = Settings.Smoothing;
        try
        {
            Settings.Smoothing = EdgeSmoothing.On;
            SettingsApplied.Apply(false);
            Assert.AreEqual(4, SettingsApplied.SamplesDrawn);
            Settings.Smoothing = EdgeSmoothing.Off;
            SettingsApplied.Apply(false);
            Assert.AreEqual(1, SettingsApplied.SamplesDrawn);
        }
        finally
        {
            Settings.Smoothing = was;
            SettingsApplied.Apply(false);
        }
    }
}
