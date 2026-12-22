using UnityEngine;

// An iceberg afloat as plain sums (X25, IcebergBody places it): where it rides and how it tilts on the sea under it, which piece carries the spur, where each piece's middle is, where its growlers drift and how big each is, and how its pieces part and sink as it falls.
public static class IcebergFloat
{
    public const float RiseFrom = 6f, MostTilt = 1f, PartTo = 14f, SinkTilt = 25f, GrowlerFloat = 0.25f;

    public static int SpurPiece(Iceberg plan)
    {
        int spurPiece = 0;
        double nearest = double.MaxValue;
        foreach (var l in plan.Lumps)
            if (System.Math.Abs(l.Along) < nearest)
            {
                nearest = System.Math.Abs(l.Along);
                spurPiece = l.Piece;
            }
        return spurPiece;
    }

    public static Vector3 PieceMiddle(Iceberg plan, int p)
    {
        var middle = Vector3.zero;
        int n = 0;
        foreach (var l in plan.Lumps)
        {
            if (l.Piece != p) continue;
            var (x, z) = plan.Local(l.Along, l.Across);
            middle += new Vector3((float)x, 0f, (float)z);
            n++;
        }
        if (n > 0) middle /= n;
        return middle;
    }

    public static (Vector3 at, Quaternion tilt) Where(Iceberg plan, double tick, System.Func<double, double, double> depth, System.Func<float, float, float> seaAt)
    {
        var (x, z) = plan.At(tick, depth);
        float cx = (float)x, cz = (float)z;
        float sum = seaAt(cx, cz), front = 0f, back = 0f, left = 0f, right = 0f;
        float a = (float)plan.Length * 0.5f, b = (float)plan.Width * 0.5f;
        for (int i = 0; i < 8; i++)
        {
            float t = i * Mathf.PI / 4f;
            var (ox, oz) = plan.Local(Mathf.Cos(t) * a, Mathf.Sin(t) * b);
            float h = seaAt(cx + (float)ox, cz + (float)oz);
            sum += h;
            front += Mathf.Cos(t) * h;
            left += Mathf.Sin(t) * h;
            back += Mathf.Abs(Mathf.Cos(t));
            right += Mathf.Abs(Mathf.Sin(t));
        }
        float y = sum / 9f - (float)((1.0 - plan.RiseShare(tick)) * (plan.Top + RiseFrom));
        float pitch = Mathf.Clamp(Mathf.Atan2(front / Mathf.Max(1e-3f, back), a) * Mathf.Rad2Deg, -MostTilt, MostTilt);
        float roll = Mathf.Clamp(Mathf.Atan2(left / Mathf.Max(1e-3f, right), b) * Mathf.Rad2Deg, -MostTilt, MostTilt);
        var along = new Vector3((float)plan.WayX, 0f, (float)plan.WayZ);
        var tilt = Quaternion.AngleAxis(-pitch, Vector3.Cross(Vector3.up, along)) * Quaternion.AngleAxis(roll, along);
        return (new Vector3(cx, y, cz), tilt);
    }

    public static (Vector2 way, Vector2 side) GrowlersWay(Iceberg plan, Vector2 downwind)
    {
        var way = downwind.sqrMagnitude > 1e-4f ? downwind.normalized : new Vector2((float)plan.WayX, (float)plan.WayZ);
        return (way, new Vector2(-way.y, way.x));
    }

    public static (float size, Vector2 off, int seed) Growler(Iceberg plan, StrikeRules rules, Vector2 way, Vector2 side, int i)
    {
        float within = (float)rules.IcebergGrowlersWithin;
        long key = Iceberg.PlaceKey(plan.X, plan.Z);
        float size = 1f + 2f * Seeded.Berg(key, 300 + i);
        float along = Mathf.Lerp((float)plan.Width * 0.6f, within, Seeded.Berg(key, 400 + i));
        float across = (Seeded.Berg(key, 500 + i) - 0.5f) * within * 0.8f;
        return (size, way * along + side * across, (int)(key & 0xFFFFFF) + i * 131);
    }

    public static (Vector3 at, Quaternion turn) Sunk(Iceberg plan, Vector3 middle, int p, float s)
    {
        var outward = middle.sqrMagnitude > 1f ? middle.normalized : Vector3.right * (p - 1);
        return (outward * PartTo * Mathf.Sqrt(s) + Vector3.down * ((float)(plan.Top + 4.0) * s * s), Quaternion.AngleAxis(SinkTilt * s, Vector3.Cross(Vector3.up, outward)));
    }
}
