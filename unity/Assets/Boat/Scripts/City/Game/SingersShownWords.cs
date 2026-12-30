using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// What the singers of the old song say (SingersShown's other half): each line hummed from its singer's mouth as it is told and written beside their head for the player it is for, and a line that has come home written as it is found.
public sealed partial class SingersShown
{
    string NameOf(string cast) => typeof(HomeCast).GetField(cast)?.GetValue(null) is int k ? alive.home.life.people[k].name : cast;

    void Speak(SongTold told, float t, double world)
    {
        for (int k = words.Count - 1; k >= 0; k--)
            if (t > words[k].from + WordsLaid.Lasts(words[k].line.words, words[k].seconds) + 1f || t < words[k].from - 60f) words.RemoveAt(k);
        foreach (var w in told.said.Values)
        {
            int i = alive.IndexOf(w.place);
            if (i < 0 || world < w.at || heardAt.TryGetValue(w.place, out double was) && was == w.at) continue;
            heardAt[w.place] = w.at;
            if (world - w.at <= SongKeeping.SaysFor && mouths.TryGetValue(i, out var mouth)) Speak(told, w, i, mouth, t, world);
        }
        Finds(told, t);
        var eye = Camera.main;
        if (letters != null && eye != null && words.Count + letters.Standing > 0) letters.Draw(Read(t), t, mouthNow ??= who => mouths.TryGetValue(who, out var m) ? m : (Vector3?)null, eye.transform.position, eye.transform.forward);
    }

    System.Func<int, Vector3?> mouthNow;

    void Speak(SongTold told, SingerWords w, int i, Vector3 mouth, float t, double world)
    {
        var from = World.Of(new Vector2(mouth.x, mouth.z));
        var spoken = new SpokenWhen { part = SpokenWhen.PartAt(hour), sign = alive.sky?.At(hour) ?? TalkSign.Fair, evening = (int)TalkSettings.Default.Day(world, World.HomeCentre) };
        float at = t - (float)(world - w.at);
        foreach (string said in SongWay.Lines(alive.singers[i], w, from, alive.cities, VillagePeopleNow + told.story.HomeOn.Count - 1, spoken, NameOf, TalkSettings.InPlay))
        {
            var line = new TalkLine { kind = TalkKind.Own, who = speakers[i], moment = (long)w.at + words.Count, words = said };
            var beats = Murmur.Said(line);
            float seconds = Murmur.Seconds(beats);
            words.Add(new TalkShown.Spoken { person = i, to = w.to, line = line, beats = beats, mouth = TalkHum.Mouthed(beats), from = at, seconds = seconds, read = true });
            Hums.Said(TalkHum.Of(line, MouthOf(alive.singers[i])), MouthOf(i, mouth), t - at);
            at += seconds + Between;
        }
    }

    void Finds(SongTold told, float t)
    {
        int now = 0;
        for (int line = 0; line < SongPieces.Lines; line++)
            if (told.story.Heard.Knows(line)) now |= 1 << line;
        int fresh = known < 0 ? 0 : now & ~known;
        known = now;
        for (int line = 0; line < SongPieces.Lines; line++)
        {
            if ((fresh & 1 << line) == 0) continue;
            int i = alive.IndexOf(told.story.VoiceOf(line));
            if (i < 0 || !mouths.TryGetValue(i, out var mouth) || (mouth - Here).magnitude > Ear) continue;
            var said = new TalkLine { kind = TalkKind.Own, who = speakers[i], moment = 1628 + line, words = OldSong.Words[line] };
            var beats = Murmur.Said(said);
            words.Add(new TalkShown.Spoken { person = i, to = Shared.Me, line = said, beats = beats, mouth = new List<VoiceBeat>(), from = t, seconds = Murmur.Seconds(beats), read = true, moment = SpecialMoment.SongLineFound });
        }
    }

    IEnumerable<(TalkShown.Spoken said, float shown)> Read(float t)
    {
        foreach (var w in words)
            if (w.to == Shared.Me && t >= w.from && TalkShown.StillRead(w, t, false) is > 0f and var shown) yield return (w, shown);
    }
}
