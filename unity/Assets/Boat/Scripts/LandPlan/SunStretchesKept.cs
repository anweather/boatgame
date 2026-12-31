// What of a village's shade the sun meets first over its whole path (SunStretches), kept on the disk after it was worked out once: on four cores it is most of a minute's work at every start, and the same as long as the village is built of the same corners. Named by all of them, so a storm's village, another world or another build of the game has a file of its own (WorkKept, RockKept).
using System.IO;

public static class SunStretchesKept
{
    public static string Print(SunStretches of)
    {
        if (!WorkKept.On) return null;
        var print = WorkKept.Print("what the sun meets first", null);
        foreach (var ways in of.Ways) print.Add(ways);
        foreach (var level in of.Throwing)
        {
            print.Add(level.Count);
            for (int k = 0; k < level.Count; k++)
            {
                if (k == 0 || level[k].at != level[k - 1].at)
                {
                    print.Add(level[k].at);
                    print.Add(level[k].ways);
                }
                print.Add(level[k].tris);
                print.Add(level[k].square);
            }
        }
        return print.Said();
    }

    public static bool Read(SunStretches into, string print)
    {
        if (print == null) return false;
        var known = new (uint[] only, int triangles)[SunStretches.Count][];
        if (!WorkKept.Read(print, r =>
        {
            for (int s = 0; s < known.Length; s++) known[s] = Taken(into, r.Take<int>(), r.Take<uint>());
        })) return false;
        into.Taken(known);
        return true;
    }

    static (uint[] only, int triangles)[] Taken(SunStretches of, int[] triangles, uint[] bits)
    {
        var all = new (uint[] only, int triangles)[triangles.Length];
        int one = 0, from = 0;
        foreach (var level in of.Throwing)
            foreach (var part in level)
            {
                var only = new uint[Words(part)];
                System.Array.Copy(bits, from, only, 0, only.Length);
                all[one] = (only, triangles[one]);
                from += only.Length;
                one++;
            }
        return one == all.Length && from == bits.Length ? all : throw new InvalidDataException("another village's shade");
    }

    static int Words(SunMeets.Part part) => (part.tris.Length / 3 + 31) / 32;

    public static void Keep(SunStretches of, string print)
    {
        if (print == null) return;
        RockKept.Write(print, w =>
        {
            for (int s = 0; s < SunStretches.Count; s++)
            {
                var told = of.Told(s);
                var bits = new System.Collections.Generic.List<uint>();
                foreach (var (only, _) in told) bits.AddRange(only);
                w.Put(System.Array.ConvertAll(told, t => t.triangles));
                w.Put(bits.ToArray());
            }
        });
    }
}
