// The host's islands as a friend is sent them (#1399): whether the made islands are on and the world's seed, packed into one long, so every int seed comes back whole; 0 is a host that has sent nothing yet.
public static class IslandsSent
{
    public static long Pack(bool made, int seed) => ((long)seed << 1) | (made ? 1L : 0L);

    public static bool Made(long sent) => (sent & 1L) != 0L;

    public static int Seed(long sent) => (int)(sent >> 1);
}
