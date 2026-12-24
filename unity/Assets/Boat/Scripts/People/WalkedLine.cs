// Where along a line somebody is who has walked so many metres of it: which of its pieces, and how much of that piece. For a place's people by the clock (VillageLife) and the walking page's.
public static class WalkedLine
{
    public static (int piece, float share) At(float[] along, float metres)
    {
        int lo = 0, hi = along.Length - 1;
        while (hi - lo > 1)
        {
            int mid = (lo + hi) / 2;
            if (along[mid] <= metres) lo = mid;
            else hi = mid;
        }
        float len = along[hi] - along[lo];
        return (lo, len > 1e-5f ? (metres - along[lo]) / len : 0f);
    }
}
