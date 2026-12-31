using UnityEngine;

// One of an island's people saying one line to whoever stands by (HomesPeople, NearPeople): hummed from their mouth, and, behind -talk, written in the air beside their head for whoever is within ReadWithin, until it has been said and read.
public sealed class OneSpeaks
{
    public const float ReadWithin = 9f;

    TalkShown.Spoken said;
    System.Func<float, Vector3> mouth;
    WordsShown words;
    float at;
    System.Func<int, Vector3?> mouthNow;
    readonly System.Collections.Generic.List<(TalkShown.Spoken said, float shown)> told = new();

    public void Says(TalkLine line, PersonRow row, float t, System.Func<float, Vector3> mouth)
    {
        this.mouth = mouth;
        if (!CommandLine.Has(VillageTalk.Flag)) return;
        Hums.Said(TalkHum.Of(line, TalkHum.MouthOf(line.who, row)), () => mouth(t));
        var beats = Murmur.Said(line);
        said = new TalkShown.Spoken { person = line.who.index, line = line, beats = beats, from = t, seconds = Murmur.Seconds(beats), read = true };
    }

    public void Written(float t, Material letters)
    {
        if (said == null || letters == null || Camera.main == null) return;
        float shown = TalkShown.StillRead(said, t, false);
        if (shown <= 0f)
        {
            said = null;
            Dispose();
            return;
        }
        words ??= new WordsShown(letters);
        var eyes = Camera.main.transform;
        bool near = (mouth(t) - eyes.position).magnitude < ReadWithin;
        told.Clear();
        if (near) told.Add((said, shown));
        at = t;
        words.Draw(told, t, mouthNow ??= _ => mouth(at), eyes.position, eyes.forward);
    }

    public void Dispose()
    {
        words?.Dispose();
        words = null;
    }
}
