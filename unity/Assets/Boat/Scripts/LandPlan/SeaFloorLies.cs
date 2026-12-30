using UnityEngine;

// What lies on the sea's floor round an island where the water's dirt stays (#1819, -dirt-stays), as the sea reads it: two bytes at each point of the island's own grid, the one the sea's bed is made on, how much of the floor there is gravel and how much mud, eased over the points beside it so no edge is hard. Nought on high ground, where the sea never comes, and nothing at all for an island without. Near says whether anything lies by a point, kept in the shore way's fourth number so the sea asks for the rest only there. Handed over by SurfStep, drawn by Sea/Shaders/SeaFloor.hlsl.
public static class SeaFloorLies
{
    public const float Highest = 1.5f, Deepest = -26f;
    const int Least = 5;

    public static byte[] Of(ILeftByWater left, float[] heights, int n, float step, float half)
    {
        if (left is not { Left: true }) return null;
        var lies = new Vector2[n * n];
        System.Threading.Tasks.Parallel.For(0, n, j =>
        {
            for (int i = 0; i < n; i++)
            {
                int k = j * n + i;
                if (heights[k] > Highest || heights[k] < Deepest) continue;
                var there = left.Lies(new Vector2(i * step - half, j * step - half));
                lies[k] = new Vector2(there.Stony, there.Muddy);
            }
        });
        var to = new byte[n * n * 2];
        System.Threading.Tasks.Parallel.For(0, n, j =>
        {
            for (int i = 0; i < n; i++)
            {
                var sum = Vector2.zero;
                for (int o = 0; o < 9; o++) sum += lies[Mathf.Clamp(j + o / 3 - 1, 0, n - 1) * n + Mathf.Clamp(i + o % 3 - 1, 0, n - 1)] * ((o / 3 == 1 ? 2 : 1) * (o % 3 == 1 ? 2 : 1) / 16f);
                (to[(j * n + i) * 2], to[(j * n + i) * 2 + 1]) = ((byte)Mathf.RoundToInt(sum.x * 255f), (byte)Mathf.RoundToInt(sum.y * 255f));
            }
        });
        return to;
    }

    public static bool Near(byte[] lies, int n, int k)
    {
        for (int o = 0; o < 9; o++)
        {
            int there = (Mathf.Clamp(k / n + o / 3 - 1, 0, n - 1) * n + Mathf.Clamp(k % n + o % 3 - 1, 0, n - 1)) * 2;
            if (lies[there] + lies[there + 1] > Least) return true;
        }
        return false;
    }
}
