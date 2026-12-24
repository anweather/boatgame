// A hash over whole numbers in order (FNV-1a, a byte at a time), the same on every machine: how two copies of a thing's patches are known to be alike.
struct PatchHash
{
    public ulong Sum { get; private set; }

    public static PatchHash Begun => new() { Sum = 14695981039346656037UL };

    public void Mix(int v)
    {
        for (int b = 0; b < 4; b++)
        {
            Sum ^= (byte)(v >> (8 * b));
            Sum *= 1099511628211UL;
        }
    }
}
