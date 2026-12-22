using NUnit.Framework;

// The edge smoothing setting (B405): on, the picture is drawn with four samples a pixel; off, with one, as before it.
public class SmoothingTests
{
    [Test]
    public void OnDrawsFourSamplesAndOffOne()
    {
        bool was = Settings.Smoothing;
        try
        {
            Settings.Smoothing = true;
            SettingsApplied.Apply(false);
            Assert.AreEqual(4, SettingsApplied.SamplesDrawn);
            Settings.Smoothing = false;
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
