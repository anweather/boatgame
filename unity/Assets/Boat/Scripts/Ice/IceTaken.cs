using System.Collections.Generic;
using UnityEngine;

// The drifting pieces blocks have been cut from and how many each has given (W24, D57), in the order first cut, the oldest forgotten past Most; a piece that has given all it has leaves the book and breaks up, which the ice broken remembers (IceBreaks). Kept in the save.
public sealed class IceTaken
{
    public const int Most = 256;

    readonly List<IceTakenSaved> pieces = new List<IceTakenSaved>();

    public int Count => pieces.Count;

    public int From(in IceDrift.Piece p)
    {
        long key = IceBreaks.KeyOf(p);
        int k = pieces.FindIndex(x => x.piece == key);
        return k < 0 ? 0 : pieces[k].blocks;
    }

    public IceLump Take(in IceDrift.Piece p, double world, out IceBreaks.Shatter? used)
    {
        long key = IceBreaks.KeyOf(p);
        int k = pieces.FindIndex(x => x.piece == key), blocks = (k < 0 ? 0 : pieces[k].blocks) + 1;
        used = null;
        if (blocks >= IceGather.BlocksIn(p))
        {
            if (k >= 0) pieces.RemoveAt(k);
            used = new IceBreaks.Shatter { piece = p, at = world, id = IceBreaks.IdOf(IceDrift.XAt(p.u, world), p.z, world) };
            return IceGather.FromDrift(p);
        }
        var now = new IceTakenSaved { piece = key, blocks = blocks };
        if (k >= 0) pieces[k] = now;
        else pieces.Add(now);
        if (pieces.Count > Most) pieces.RemoveAt(0);
        return IceGather.FromDrift(p);
    }

    public List<IceTakenSaved> Saved() => new List<IceTakenSaved>(pieces);

    public void Load(List<IceTakenSaved> saved)
    {
        pieces.Clear();
        if (saved != null) pieces.AddRange(saved);
    }
}
