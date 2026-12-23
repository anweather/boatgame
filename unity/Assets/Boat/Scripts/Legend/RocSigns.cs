using UnityEngine;

// What the giant bird leaves on its island all the year round (K43): one crag with a white streak down it broader than any gull's, and over it a ledge no bird nests on. Found on the island's own ground: the highest and steepest face with a flat place at its lip. Nothing says whose they are; there is no feather and no nest. Places are round the island's middle.
public sealed class RocSigns
{
    public const float Look = 6f, Face = 14f, LedgeBack = 10f, LedgeReach = 12f, StreakHalf = 2.7f, StreakLong = 26f, StreakStep = 0.8f;

    public Vector2 lip, down, ledge;
    public float drop;

    public static RocSigns Of(System.Func<Vector2, float> height, float reach)
    {
        RocSigns best = null;
        float most = 0f;
        for (float y = -reach; y <= reach; y += Look)
            for (float x = -reach; x <= reach; x += Look)
            {
                var at = new Vector2(x, y);
                float h = height(at);
                if (h < 12f) continue;
                for (int k = 0; k < 8; k++)
                {
                    float a = k * Mathf.PI / 4f;
                    var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                    float foot = height(at + way * Face), back = height(at - way * LedgeBack);
                    if (foot < 1.5f || back < h - 1.5f) continue;
                    var side = new Vector2(-way.y, way.x) * 7f;
                    var ledge = at - way * LedgeBack;
                    float uneven = Mathf.Abs(back - h) + Mathf.Abs(height(ledge + side) - back) + Mathf.Abs(height(ledge - side) - back);
                    float good = h - foot - 1.3f * uneven + 0.02f * h;
                    if (good <= most) continue;
                    most = good;
                    best = new RocSigns { lip = at, down = way, ledge = ledge, drop = h - foot };
                }
            }
        return best;
    }

    public float Wide(float along) => StreakHalf * Mathf.Lerp(0.55f, 1f, Mathf.SmoothStep(0f, 1f, along / 5f)) * Mathf.Lerp(1f, 0.7f, along / StreakLong);
}
