using System;
using System.IO;
using System.Text;

// The picture of the sand one lands on (LandingSand) as the graphics card holds it: four of its six pictures packed to a byte a dot (FineBlocks), and the last two whole, for strangers saw the gulls' toes smudged and the pebbles rougher when those were packed: 17 MB where it was 34 (660). Every size is packed by itself, on the workers that give way to the game (LowWork), once a build, and read from the disk at every later start. Seen says what the card reads out of it, for the benches and the tests.
public static class LandingSandPacked
{
    public const int Pictures = LandingSand.Shingle, Kept = LandingSand.Pictures - Pictures;
    const string What = "the sand one lands on, packed";

    public static byte[][] Levels()
    {
        if (!WorkKept.On) return Of(LandingSand.Levels());
        string print = Named();
        byte[][] levels = null;
        if (WorkKept.Read(print, r => levels = Taken(r))) return levels;
        levels = Of(LandingSand.Levels());
        RockKept.Write(print, w =>
        {
            foreach (var level in levels) w.Write(level);
        });
        return levels;
    }

    static string Named()
    {
        var print = RockKept.Print.New();
        print.Add(Encoding.UTF8.GetBytes(What + "\n" + typeof(LandingSand).Module.ModuleVersionId.ToString("N")));
        return print.Said();
    }

    public static int Whole(int level) => (LandingSand.Side >> level) * (LandingSand.Side >> level) * LandingSand.Channels;

    public static int Bytes(int level) => FineBlocks.Bytes(LandingSand.Side >> level, LandingSand.Side >> level);

    static byte[][] Taken(BinaryReader r)
    {
        var levels = new byte[LandingSand.Sizes][];
        for (int level = 0; level < levels.Length; level++)
        {
            int bytes = Bytes(level) * Pictures + Whole(level) * Kept;
            levels[level] = r.ReadBytes(bytes);
            if (levels[level].Length != bytes) throw new InvalidDataException("half a picture of sand");
        }
        return levels;
    }

    public static byte[][] Of(byte[][] whole)
    {
        var levels = new byte[whole.Length][];
        for (int n = 0; n < whole.Length; n++)
        {
            int level = n, side = LandingSand.Side >> n, rows = (side + 3) / 4, all = side * side * LandingSand.Channels;
            var to = levels[n] = new byte[Bytes(n) * Pictures + all * Kept];
            Array.Copy(whole[n], Pictures * all, to, Bytes(n) * Pictures, all * Kept);
            LowWork.For(0, rows * Pictures, k => FineBlocks.Row(whole[level], k / rows * all, side, side, k % rows, to, k / rows * Bytes(level)));
        }
        return levels;
    }

    public static byte[][] Seen(byte[][] packed)
    {
        var levels = new byte[packed.Length][];
        for (int level = 0; level < packed.Length; level++)
        {
            int side = LandingSand.Side >> level, all = side * side * LandingSand.Channels;
            levels[level] = new byte[all * LandingSand.Pictures];
            Array.Copy(packed[level], Bytes(level) * Pictures, levels[level], Pictures * all, all * Kept);
            for (int picture = 0; picture < Pictures; picture++) FineBlocks.Unpacked(packed[level].AsSpan(picture * Bytes(level), Bytes(level)).ToArray(), side, side).CopyTo(levels[level], picture * all);
        }
        return levels;
    }
}
