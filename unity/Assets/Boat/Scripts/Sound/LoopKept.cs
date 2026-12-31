using System;

// A long loop that takes a second and more to make from numbers (a mountain of birds), evened, packed and its loudness known, kept on the disk after it was made once (MadeKept, brief 661): the same in every game. The short ones are made again sooner than they are worth a file.
public static class LoopKept
{
    const int Loud = 2;

    public static (HeldSamples loop, float lufs) Of(SoundRecipe recipe) => Of(recipe.name, recipe.Looped);

    public static (HeldSamples loop, float lufs) Of(string name, Func<float[]> make)
    {
        var all = MadeKept.Of("the loop " + name, typeof(LoopKept).Module, MadeKept.AnyLength, () => With(Made(name, make())));
        return (new HeldSamples(all.AsSpan(0, all.Length - Loud).ToArray()), BitConverter.Int32BitsToSingle(all[^2] << 16 | (ushort)all[^1]));
    }

    public static (HeldSamples loop, float lufs) Made(string name, float[] loop)
    {
        loop = Truly.Evened(name, loop);
        return (HeldSamples.Of(loop), Loudness.Of(loop, Noise.Rate));
    }

    static short[] With((HeldSamples loop, float lufs) made)
    {
        var all = new short[made.loop.Length + Loud];
        made.loop.all.CopyTo(all, 0);
        int bits = BitConverter.SingleToInt32Bits(made.lufs);
        (all[^2], all[^1]) = ((short)(bits >> 16), (short)bits);
        return all;
    }
}
