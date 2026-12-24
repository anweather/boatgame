using System.Collections.Generic;
using System.Globalization;

// Where each sound of living lies in its bank (-ears), read from the plain list tools/sound/living_cut.py writes beside the banks (Resources/LivingSound/clips.txt): its bank, whether it is a bed that goes round, and each take's place and length in samples.
public sealed class LivingClips
{
    public const string Folder = "LivingSound/", File = "clips", Common = "common", Beds = "beds";

    public sealed class Clip
    {
        public string name, bank;
        public bool loops;
        public (int from, int length)[] takes;
    }

    public readonly Dictionary<string, Clip> all = new();

    public LivingClips(string text)
    {
        foreach (var raw in text.Split('\n'))
        {
            var row = raw.Trim().Split(' ');
            if (row.Length < 5) continue;
            var takes = new (int, int)[(row.Length - 3) / 2];
            for (int i = 0; i < takes.Length; i++) takes[i] = (Whole(row[3 + 2 * i]), Whole(row[4 + 2 * i]));
            all[row[0]] = new Clip { name = row[0], bank = row[1], loops = row[2] == "loop", takes = takes };
        }
    }

    static int Whole(string s) => int.Parse(s, CultureInfo.InvariantCulture);

    public IEnumerable<string> Banks
    {
        get
        {
            var seen = new HashSet<string>();
            foreach (var c in all.Values)
                if (seen.Add(c.bank)) yield return c.bank;
        }
    }

    public static float[] Cut(float[] bank, (int from, int length) take)
    {
        var part = new float[System.Math.Max(0, System.Math.Min(take.length, bank.Length - take.from))];
        System.Array.Copy(bank, take.from, part, 0, part.Length);
        return part;
    }
}
