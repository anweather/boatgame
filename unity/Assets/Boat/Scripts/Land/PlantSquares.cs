// How much of each level an ordinary island's plants show, square by square and kind by kind (#202), as plain sums: a kind in a square fades toward the levels its distance asks for (TreeLevels), at once when the square comes into view or leaves it. A square is gone through only when it came into view, left it, crossed one of its kinds' lines or is still fading; else nothing of it can have changed and it is passed by. The kinds that must be gathered again are marked stale.
using System.Collections.Generic;

public sealed class PlantSquares
{
    public sealed class Held
    {
        public int slot, square;
        public float shown, whole, distant;
        public bool shades;
    }

    sealed class Square
    {
        public readonly List<Held> held = new List<Held>();
        public bool seen, settled, low;
        public int between = -1;
    }

    readonly IslandPlantShapes.Levels[] slots;
    readonly float shadowReach;
    readonly float[] lines;
    readonly Square[] squares;
    public readonly bool[] stale;

    public int GoneThrough { get; private set; }

    public PlantSquares(IslandPlantShapes.Levels[] slots, int count, float shadowReach)
    {
        this.slots = slots;
        this.shadowReach = shadowReach;
        var all = new List<float>();
        for (int low = 0; low < 2; low++)
        {
            Line(all, StandIns.To(shadowReach, low == 1));
            foreach (var to in slots)
            {
                Line(all, StandIns.To(to.whole, low == 1));
                Line(all, StandIns.To(to.low, low == 1));
                Line(all, Gone(to, low == 1));
            }
        }
        lines = all.ToArray();
        squares = new Square[count];
        for (int k = 0; k < count; k++) squares[k] = new Square();
        stale = new bool[slots.Length];
        for (int k = 0; k < stale.Length; k++) stale[k] = true;
    }

    static void Line(List<float> all, float at)
    {
        int k = 0;
        while (k < all.Count && all[k] < at) k++;
        if (k == all.Count || all[k] != at) all.Insert(k, at);
    }

    static float Gone(IslandPlantShapes.Levels to, bool low) => StandIns.To(to.far, low && !to.shadow);

    public Held Add(int square, int slot)
    {
        var held = new Held { slot = slot, square = square };
        squares[square].held.Add(held);
        return held;
    }

    public bool Seen(int square) => squares[square].seen;

    int Between(float away, int last)
    {
        if (last >= 0 && (last == 0 || lines[last - 1] <= away) && (last == lines.Length || away < lines[last])) return last;
        int k = 0;
        while (k < lines.Length && lines[k] <= away) k++;
        return k;
    }

    public void Look(int square, bool seen, float away, float seconds, bool low = false)
    {
        var s = squares[square];
        bool was = s.seen;
        s.seen = seen;
        if (!seen && !was) return;
        int between = Between(away, s.between);
        if (seen && was && s.settled && between == s.between && low == s.low) return;
        s.between = between;
        s.low = low;
        s.settled = true;
        GoneThrough++;
        float at = seen && was ? seconds : -1f;
        foreach (var h in s.held)
        {
            var to = slots[h.slot];
            bool shows = away < Gone(to, low), whole = away < StandIns.To(to.whole, low), distant = away >= StandIns.To(to.low, low), shades = to.shadow && away < StandIns.To(shadowReach, low);
            float nowShown = TreeLevels.Toward(h.shown, shows, at), nowWhole = TreeLevels.Toward(h.whole, whole, at), nowDistant = TreeLevels.Toward(h.distant, distant, at);
            if (seen != was || nowShown != h.shown || nowWhole != h.whole || nowDistant != h.distant || shades != h.shades) stale[h.slot] = true;
            if (nowShown != (shows ? 1f : 0f) || nowWhole != (whole ? 1f : 0f) || nowDistant != (distant ? 1f : 0f)) s.settled = false;
            h.shown = nowShown;
            h.whole = nowWhole;
            h.distant = nowDistant;
            h.shades = shades;
        }
    }
}
