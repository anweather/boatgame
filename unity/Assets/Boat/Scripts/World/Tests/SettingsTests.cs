using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// The player's settings (B14, B405's edge smoothing): their defaults, kept as set, and a value out of its range in PlayerPrefs
// brought back into it. Each test leaves PlayerPrefs and the settings as it found them.
public class SettingsTests
{
    static Dictionary<string, string> Keep()
    {
        var kept = new Dictionary<string, string>();
        foreach (var k in Settings.Keys)
        {
            string key = Settings.KeyOf(k);
            if (!PlayerPrefs.HasKey(key)) continue;
            if (k == "pictureCard")
            {
                kept[key] = "s" + PlayerPrefs.GetString(key);
                continue;
            }
            float f = PlayerPrefs.GetFloat(key, float.NaN);
            kept[key] = !float.IsNaN(f) ? "f" + f.ToString("R", System.Globalization.CultureInfo.InvariantCulture) : "i" + PlayerPrefs.GetInt(key);
        }
        return kept;
    }

    static void PutBack(Dictionary<string, string> kept)
    {
        foreach (var k in Settings.Keys) PlayerPrefs.DeleteKey(Settings.KeyOf(k));
        foreach (var e in kept)
        {
            if (e.Value[0] == 's') PlayerPrefs.SetString(e.Key, e.Value.Substring(1));
            else if (e.Value[0] == 'f') PlayerPrefs.SetFloat(e.Key, float.Parse(e.Value.Substring(1), System.Globalization.CultureInfo.InvariantCulture));
            else PlayerPrefs.SetInt(e.Key, int.Parse(e.Value.Substring(1)));
        }
        PlayerPrefs.Save();
        Settings.Load();
    }

    [Test]
    public void WithNothingKeptTheyAreTheDefaults()
    {
        var kept = Keep();
        try
        {
            foreach (var k in Settings.Keys) PlayerPrefs.DeleteKey(Settings.KeyOf(k));
            Settings.Load();
            Assert.AreEqual(Settings.SoundDefault, Settings.Sound);
            Assert.AreEqual(Settings.VoicesDefault, Settings.Voices);
            Assert.AreEqual(1f, Settings.Mouse);
            Assert.AreEqual(1f, Settings.Pad);
            Assert.IsFalse(Settings.InvertY);
            Assert.IsTrue(Settings.FullScreen);
            Assert.AreEqual(0, Settings.Width);
            Assert.AreEqual(1, Settings.Detail);
            Assert.AreEqual(60f, Settings.Fov);
            Assert.IsFalse(Settings.ThirdPerson);
            Assert.AreEqual(EdgeSmoothing.ByItself, Settings.Smoothing, "the edges smoothed unless the player turns it off (the user, 2026-12-19)");
        }
        finally { PutBack(kept); }
    }

    [Test]
    public void SmoothingTurnedOffStaysOff()
    {
        var kept = Keep();
        try
        {
            Settings.Reset();
            Settings.Smoothing = EdgeSmoothing.Off;
            Settings.Save();
            Settings.Reset();
            Assert.AreEqual(EdgeSmoothing.ByItself, Settings.Smoothing);
            Settings.Load();
            Assert.AreEqual(EdgeSmoothing.Off, Settings.Smoothing);
        }
        finally { PutBack(kept); }
    }

    [Test]
    public void WhatIsSavedIsWhatIsLoaded()
    {
        var kept = Keep();
        try
        {
            Settings.Reset();
            Settings.Sound = 0.2f; Settings.Voices = 0.4f; Settings.Mouse = 0.5f; Settings.Pad = 2.5f; Settings.InvertY = true;
            Settings.FullScreen = false; Settings.Width = 1280; Settings.Height = 720; Settings.Detail = 2; Settings.Fov = 85f; Settings.ThirdPerson = true; Settings.WordsSize = 2; Settings.WordsGlow = 1; Settings.WordsUnder = true;
            Settings.Save();
            Settings.Reset();
            Settings.Load();
            Assert.AreEqual(0.2f, Settings.Sound, 1e-6f);
            Assert.AreEqual(0.4f, Settings.Voices, 1e-6f);
            Assert.AreEqual(0.5f, Settings.Mouse, 1e-6f);
            Assert.AreEqual(2.5f, Settings.Pad, 1e-6f);
            Assert.IsTrue(Settings.InvertY);
            Assert.IsFalse(Settings.FullScreen);
            Assert.AreEqual(1280, Settings.Width);
            Assert.AreEqual(720, Settings.Height);
            Assert.AreEqual(2, Settings.Detail);
            Assert.AreEqual(85f, Settings.Fov, 1e-6f);
            Assert.IsTrue(Settings.ThirdPerson);
            Assert.AreEqual((2, 1, true), (Settings.WordsSize, Settings.WordsGlow, Settings.WordsUnder));
        }
        finally { PutBack(kept); }
    }

    [Test]
    public void APictureMadeSmallerForThisSessionIsNotKept()
    {
        var kept = Keep();
        try
        {
            Settings.Reset();
            Settings.PictureRung = 0;
            Settings.PictureKeptFor = "Some Card 5";
            Settings.RungThisSession = 3;
            Assert.AreEqual((3, "Another"), (Settings.RungNow, Settings.RungNowFor("Another")));
            Settings.Pictures = 90;
            Settings.Save();
            Settings.Reset();
            Settings.Load();
            Assert.AreEqual((0, "Some Card 5"), (Settings.RungNow, Settings.RungNowFor("Another")));
            Assert.AreEqual(90, Settings.Pictures);
            Assert.IsFalse(Settings.DetailGiven, "nobody gave this run a detail");
        }
        finally { PutBack(kept); }
    }

    [Test]
    public void TheSmallerPictureIsKeptWithItsCard()
    {
        var kept = Keep();
        try
        {
            Settings.Reset();
            Settings.PictureSize = 85;
            Settings.PictureRung = 4;
            Settings.PictureKeptFor = "Some Card 5";
            Settings.Save();
            Settings.Reset();
            Assert.AreEqual(0, Settings.PictureSize);
            Assert.AreEqual(Settings.NoRungKept, Settings.PictureRung);
            Settings.Load();
            Assert.AreEqual(85, Settings.PictureSize);
            Assert.AreEqual(4, Settings.PictureRung);
            Assert.AreEqual("Some Card 5", Settings.PictureKeptFor);
        }
        finally { PutBack(kept); }
    }

    [Test]
    public void OutOfRangeIsBroughtBack()
    {
        var kept = Keep();
        try
        {
            PlayerPrefs.SetFloat(Settings.KeyOf("sound"), 7f);
            PlayerPrefs.SetFloat(Settings.KeyOf("mouse"), -2f);
            PlayerPrefs.SetFloat(Settings.KeyOf("pad"), 50f);
            PlayerPrefs.SetInt(Settings.KeyOf("detail"), 9);
            PlayerPrefs.SetFloat(Settings.KeyOf("fov"), 10f);
            PlayerPrefs.SetInt(Settings.KeyOf("width"), 5);
            Settings.Load();
            Assert.AreEqual(1f, Settings.Sound);
            Assert.AreEqual(0.25f, Settings.Mouse);
            Assert.AreEqual(3f, Settings.Pad);
            Assert.AreEqual(2, Settings.Detail);
            Assert.AreEqual(60f, Settings.Fov);
            Assert.AreEqual(0, Settings.Width, "a size too small to be one is the screen's own");
        }
        finally { PutBack(kept); }
    }
}
