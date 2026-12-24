using System.IO;
using UnityEngine;

// The sailing in as pictures for a film (-sail-in-film): one each Every seconds of the game's clock while it is asked, numbered in a folder.
public sealed class SailInFilm
{
    const string Flag = "-sail-in-film";
    const float Every = 1f;

    readonly string folder;
    float next;

    public SailInFilm(string folder) => this.folder = folder;

    public int Taken { get; private set; }

    public void Step()
    {
        if (!CommandLine.Has(Flag) || !GameClock.Reached(next)) return;
        next = GameClock.Time + Every;
        Directory.CreateDirectory(folder);
        ScreenCapture.CaptureScreenshot(Path.Combine(folder, (Taken++).ToString("0000") + ".png"));
    }
}
