// When the garbage collector begins and how long a slice of it runs in a picture, told by how much more C# memory is in use than when it was last through: left to itself it began about 150 times a minute while land and towns came in, and each time held every thread for 30 to 40 ms, with a gigabyte of room unused. It takes longer slices when it falls behind, so the memory in use is bounded, and where its last step holds every thread and does not come to an end in its slice, which it then tried again in each picture for up to ninety pictures of 40 ms, the next slice is long enough to end it.
public sealed class CollectorPace
{
    public const long Mega = 1L << 20;
    public const float LongestSlice = 8f, Ends = 100f, HeldOver = 15f;

    readonly long every;
    readonly float slice;
    long after = -1;
    bool held;

    public CollectorPace(long every, float slice) => (this.every, this.slice) = (every, slice);

    public bool Running { get; private set; }

    public static long Every(int machineMb) => (machineMb >= 24000 ? 512 : 256) * Mega;

    public float Slice(long used)
    {
        if (after < 0 || used < after) after = used;
        long grown = used - after;
        if (grown >= every) Running = true;
        if (!Running) return 0f;
        if (held) return Ends;
        float behind = (float)(grown - every) / every;
        return behind <= 0f ? slice : System.Math.Min(LongestSlice, slice * (1f + behind * 8f));
    }

    public void Took(float ms) => held |= ms > HeldOver;

    public void Through(long used) => (Running, held, after) = (false, false, used);
}
