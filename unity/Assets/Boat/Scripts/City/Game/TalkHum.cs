using System.Collections.Generic;

// A person's line made into the voice everybody near hears (D50, #1567): the talk's beats as the notes the sound module hums, and the mouth they come from, that person's own for life by who they are in the village (their row: a man, a woman, a child, old, tall or short) and the town's seed.
public static class TalkHum
{
    public const int MouthSalt = 1567;

    public static HumMouth MouthOf(Person p, PersonRow row)
    {
        int seed = unchecked(p.town.seed * 92821 + p.town.place * 131 + p.index * 17 + MouthSalt);
        bool woman = row != null ? row.woman : Seeded.Unit(seed, 1) < 0.5f;
        return HumMouth.Of(seed, woman, p.age == AgeBand.Child, p.age == AgeBand.Old, row != null ? row.height : 1f);
    }

    public static HumLine Of(TalkLine line, HumMouth mouth) => new() { notes = Notes(Murmur.Said(line)), mouth = mouth, moment = (int)(line.moment % 100003) * 32 + (int)line.kind };

    public static List<HumNote> Notes(IReadOnlyList<MurmurBeat> beats)
    {
        var notes = new List<HumNote>(beats.Count);
        foreach (var b in beats) notes.Add(new HumNote(b.at, b.seconds, b.pitch, b.loud, b.stressed && !b.small, b.ends, b.onset, b.vowel));
        return notes;
    }

    public static List<VoiceBeat> Mouthed(IReadOnlyList<MurmurBeat> beats)
    {
        var all = new List<VoiceBeat>(beats.Count);
        foreach (var b in beats) all.Add(new VoiceBeat(b.at, b.seconds, b.loud));
        return all;
    }
}
