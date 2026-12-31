using System.IO;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using NUnit.Framework;

// A loop given to a voice is that voice's own clip, long or short, and goes when the voice lets it go: Unity keeps a clip made in play until somebody destroys it. A clip handed in from elsewhere stays with who made it.
public class LoopsGoneTests
{
    static string Script(string name, [CallerFilePath] string here = "") => File.ReadAllText(Path.Combine(Path.GetDirectoryName(here), "../../unity/Assets/Boat/Scripts/Sound", name));

    [Test]
    public void AShortLoopGoesWithItsVoiceAsALongOneDoes()
    {
        string voices = Script("Voices.cs");
        Assert.AreEqual(3, Regex.Matches(voices, @"\bDropped\([\w.]+, (true|itsOwn)\);").Count, "at rest, given again, forgotten");
        StringAssert.Contains("if (clip is null || !(endless.Remove(clip) | itsOwn)) return;", voices);
        Assert.Less(voices.IndexOf("itsOwn = LoopsHeld.Gave(voice)"), voices.IndexOf("LoopsHeld.Leaves(voice)"), "asked before the voice leaves");
    }
}
