using System;

// Which of the clips that short sounds are laid into is the next (OneShots, -ears): one that has been heard out, of the length asked for or, when all of those still play, of the next longer; and only with every clip playing the one that ends first, so that a sound is not laid over another while that is heard.
public sealed class ClipsRound
{
    readonly (float seconds, int many)[] sizes;
    readonly double[][] until;
    readonly int[] next;

    public int LaidOver { get; private set; }

    public ClipsRound((float seconds, int many)[] sizes)
    {
        this.sizes = sizes;
        next = new int[sizes.Length];
        until = Array.ConvertAll(sizes, s => new double[s.many]);
    }

    public (int size, int clip) Next(double seconds, double now)
    {
        int least = 0;
        while (least < sizes.Length - 1 && sizes[least].seconds < seconds) least++;
        var first = (size: least, clip: 0);
        for (int s = least; s < sizes.Length; s++)
            for (int k = 0; k < until[s].Length; k++)
            {
                int i = (next[s] + k) % until[s].Length;
                if (until[s][i] <= now)
                {
                    next[s] = (i + 1) % until[s].Length;
                    return (s, i);
                }
                if (until[s][i] < until[first.size][first.clip]) first = (s, i);
            }
        LaidOver++;
        return first;
    }

    public void Plays((int size, int clip) at, double till) => until[at.size][at.clip] = Math.Max(until[at.size][at.clip], till);

    public void Begins((int size, int clip) at, double till) => until[at.size][at.clip] = till;
}
