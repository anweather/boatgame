using System;
using System.IO;

// The hum of the people of the reef as WAVs, an ear each (ReefHum, brief 317): `soundrender reef-hum <folder>` writes every feeling of six throats, for tools/reef-people's page and for an ear.
public static class ReefHums
{
    static readonly (string name, int seed, bool child, bool woman, bool old)[] Throats = { ("man", 3, false, false, false), ("woman", 5, false, true, false), ("child", 8, true, false, false), ("old", 11, false, true, true), ("young", 14, false, false, false), ("stout", 21, false, false, true) };

    public static int Render(string folder)
    {
        Directory.CreateDirectory(folder);
        foreach (var t in Throats)
            foreach (ReefHum.Feeling f in Enum.GetValues(typeof(ReefHum.Feeling)))
            {
                var who = ReefHum.Throat.Of(t.seed, t.child, t.woman, t.old);
                var beats = ReefHum.Beats(who, f, 1);
                for (int ear = 0; ear < 2; ear++)
                {
                    var made = ReefHum.Of(who, beats, ear);
                    new Track(made.Length / (float)Noise.Rate).Once(made, 0.0, 1f).Write(Path.Combine(folder, $"{t.name}-{f.ToString().ToLowerInvariant()}-{ear}.wav"));
                }
            }
        return 0;
    }
}
