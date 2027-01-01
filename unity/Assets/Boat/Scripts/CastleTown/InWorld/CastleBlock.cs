using System.Collections.Generic;

// How one block of the castle town's ground goes from the pieces that are shown to the next (691): the next are asked for by the distances of its squares and then held to until all of them hang, however far the eye goes on meanwhile, so a fast flight never waits for ever; then all change in one frame, and no square is ever drawn twice at a fineness or not at all. A piece no longer shown is let go when one that is shown holds the same squares, or once it is farther off than its fineness is kept.
public sealed class CastleBlock
{
    readonly List<CastleGathered.Piece> now = new();
    List<CastleGathered.Piece> next = new(), shown = new();

    public IReadOnlyList<CastleGathered.Piece> Next => next;
    public IReadOnlyList<CastleGathered.Piece> Shown => shown;

    public bool Asks(IReadOnlyList<(CastlePieces.Square square, float away)> squares)
    {
        now.Clear();
        CastleGathered.Cover(squares, now);
        if (next == shown || next.Count == 0)
            if (!Same(now, shown)) next = new List<CastleGathered.Piece>(now);
        return Same(now, next);
    }

    public bool Turns()
    {
        if (next == shown) return false;
        shown = next;
        return true;
    }

    public bool Shows(CastleGathered.Piece piece) => Among(shown, piece);

    static bool Among(List<CastleGathered.Piece> pieces, CastleGathered.Piece one)
    {
        foreach (var p in pieces)
            if (p.Equals(one)) return true;
        return false;
    }

    static bool Same(List<CastleGathered.Piece> a, List<CastleGathered.Piece> b)
    {
        if (a.Count != b.Count) return false;
        for (int k = 0; k < a.Count; k++)
            if (!a[k].Equals(b[k])) return false;
        return true;
    }

    public bool LetsGo(CastleGathered.Piece piece, float away)
    {
        if (Among(shown, piece) || Among(next, piece)) return false;
        foreach (var s in shown)
            if (s.Meets(piece)) return true;
        return away > CastleAtRest.KeptTimes * CastleAtRest.Till(piece.level);
    }
}
