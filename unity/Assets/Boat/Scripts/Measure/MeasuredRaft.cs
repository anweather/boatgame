// The crew's own raft among the boats, for the measurers.
public static class MeasuredRaft
{
    public static Boat Last(bool stowedToo = false)
    {
        Boat raft = null;
        foreach (var b in Every<Boat>.All)
            if (b.IsTheRaft && (stowedToo || !b.Stowed)) raft = b;
        return raft;
    }
}
