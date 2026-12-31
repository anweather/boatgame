using System.Threading.Tasks;
using UnityEngine;

// What lies on each metre of the dam's island (702): how near a trodden way is, the stream's gravel, the beach's sand, how deep under the full lake it lies, how thick the silt is there, how much the lake's wash has bared it, and how much leaf lies under trees. The page and the game both paint by it.
public sealed class DamCover
{
    public const float WashFrom = 29.4f, WashTo = 32.2f;
    public readonly float[] way = new float[DamLand.Wide * DamLand.Wide], stream = new float[DamLand.Wide * DamLand.Wide];
    readonly DamLand land;

    public DamCover(DamLand land)
    {
        this.land = land;
        const int wide = DamLand.Wide;
        Parallel.For(0, wide, j =>
        {
            for (int i = 0; i < wide; i++)
            {
                var p = new Vector2(i - DamLand.Half, j - DamLand.Half);
                float near = 99f;
                if (Mathf.Abs(p.x) < 115f && p.y > -262f && p.y < 45f)
                    foreach (var w in land.ways) near = Mathf.Min(near, w.From(p, out _) - w.half);
                way[j * wide + i] = near;
                stream[j * wide + i] = p.y < -125f && p.y > -290f && Mathf.Abs(p.x) < 60f ? land.stream.From(p, out _) - land.stream.half : 99f;
            }
        });
    }

    static int At(Vector2 p) => Mathf.Clamp(Mathf.RoundToInt(p.y) + DamLand.Half, 0, DamLand.Wide - 1) * DamLand.Wide + Mathf.Clamp(Mathf.RoundToInt(p.x) + DamLand.Half, 0, DamLand.Wide - 1);

    public float Way(Vector2 p) => DamLand.Read(way, p);

    public float OffStream(Vector2 p) => stream[At(p)];

    public bool Basin(Vector2 p) => DamBody.InLake(p.x, p.y) && land.Height(p) < WashTo + 0.8f;

    public float Under(Vector2 p) => Basin(p) ? DamWater.Full() - land.Height(p) : -99f;

    public float Silt(Vector2 p)
    {
        float under = Under(p), flat = land.Up(p).y;
        return Mathf.Clamp01((under - 0.8f) / 1.6f) * Mathf.Clamp01((flat - 0.72f) * 6f) * Mathf.Clamp01(1.25f - Mathf.Max(0f, 1.6f - Way(p)) * 0.4f);
    }

    public float Washed(Vector2 p)
    {
        float h = land.Height(p);
        return Basin(p) ? Mathf.Clamp01((h - WashFrom + 0.8f) / 0.8f) * Mathf.Clamp01((WashTo - h) / 0.5f) : 0f;
    }

    public float Leaves(Vector2 p) => land.Up(p).y > 0.6f && land.Height(p) > 4f ? Mathf.Clamp01(DamNoise.Heaped(p, 55f, 70) * 1.9f - 0.45f) : 0f;

    public float Sand(Vector2 p) => Mathf.Clamp01((2.6f + 1.4f * DamNoise.Of(p.x / 9f, p.y / 9f, 81) - land.Height(p)) / 1.2f) * Mathf.Clamp01((land.Up(p).y - 0.80f) * 8f);
}
