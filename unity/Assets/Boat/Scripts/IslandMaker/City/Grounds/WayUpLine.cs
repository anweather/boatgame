using System.Collections.Generic;
using UnityEngine;

// The walk up to the city above the clouds as a line (docs/design/studies/city-from-ground/quarters/the-way-up/): the points one's feet pass from the quay in the rain to the shoulder over the cloud, each with the land's lean to its left and its right, the stage it belongs to and how it is laid; and, for any place, how far it lies from that line and how high the line is there. Up is measured from the sea at the quay; the true way is longer (Trues). No seed: every number is written here.
public enum WayStage { Harbour, Stream, Wood, Moss, Grey, Out }

public readonly struct WayNode
{
    public readonly Vector3 at;
    public readonly float left, right;
    public readonly WayStage stage;

    public WayNode(WayStage stage, float x, float y, float z, float left, float right)
    {
        this.stage = stage;
        at = new Vector3(x, y, z);
        this.left = left;
        this.right = right;
    }
}

public readonly struct WaySpot
{
    public readonly Vector3 at, along, side;
    public readonly float left, right, gone, climbs;
    public readonly WayStage stage;

    public WaySpot(Vector3 at, Vector3 along, float left, float right, float gone, float climbs, WayStage stage)
    {
        this.at = at;
        this.along = along;
        side = new Vector3(along.z, 0f, -along.x);
        this.left = left;
        this.right = right;
        this.gone = gone;
        this.climbs = climbs;
        this.stage = stage;
    }
}

public static class WayUpLine
{
    public const float Every = 1f, HeadRoom = 3.1f, Rests = 17f;

    public static readonly WayNode[] Nodes =
    {
        new(WayStage.Harbour, 84f, 1.8f, 44f, 0.02f, 0.02f), new(WayStage.Harbour, 84f, 1.9f, 55f, 0.1f, 0.1f), new(WayStage.Harbour, 90f, 5.4f, 64f, 0.25f, 0.1f), new(WayStage.Harbour, 88f, 9.7f, 76f, 0.4f, 0.05f), new(WayStage.Harbour, 95f, 13f, 88f, 0.9f, -0.2f),
        new(WayStage.Stream, 105f, 18f, 103f, 1.2f, -0.35f), new(WayStage.Stream, 120f, 25f, 120f, 1.1f, -0.4f), new(WayStage.Stream, 139f, 32.5f, 134f, 1f, -0.4f), new(WayStage.Stream, 153f, 40f, 152f, 1.1f, -0.4f), new(WayStage.Stream, 161f, 47.5f, 174f, 1.2f, -0.5f), new(WayStage.Stream, 178f, 55f, 191f, 1f, -0.5f), new(WayStage.Stream, 200f, 62f, 201f, 0.8f, -0.45f), new(WayStage.Stream, 222f, 68.5f, 209f, 0.6f, -0.4f), new(WayStage.Stream, 242f, 74f, 220f, 0.5f, -0.4f),
        new(WayStage.Wood, 266f, 80f, 226f, 0.45f, -0.45f), new(WayStage.Wood, 292f, 86f, 221f, 0.45f, -0.45f), new(WayStage.Wood, 318f, 92f, 227f, 0.45f, -0.45f), new(WayStage.Wood, 339f, 98f, 243f, 0.4f, -0.45f), new(WayStage.Wood, 353f, 104f, 264f, 0.4f, -0.45f), new(WayStage.Wood, 373f, 110f, 281f, 0.45f, -0.45f), new(WayStage.Wood, 399f, 115.5f, 287f, 0.45f, -0.5f), new(WayStage.Wood, 425f, 121f, 282f, 0.45f, -0.5f), new(WayStage.Wood, 451f, 127f, 285f, 0.4f, -0.5f), new(WayStage.Wood, 474f, 133f, 299f, 0.4f, -0.5f), new(WayStage.Wood, 491f, 139f, 319f, 0.4f, -0.5f), new(WayStage.Wood, 512f, 145f, 335f, 0.45f, -0.5f), new(WayStage.Wood, 537f, 150f, 341f, 0.5f, -0.5f),
        new(WayStage.Moss, 562f, 155f, 338f, 0.55f, -0.55f), new(WayStage.Moss, 585f, 160f, 345f, 0.6f, -0.6f), new(WayStage.Moss, 603f, 165.5f, 362f, 0.6f, -0.6f), new(WayStage.Moss, 616f, 171f, 384f, 0.6f, -0.6f), new(WayStage.Moss, 634f, 176f, 403f, 0.65f, -0.65f), new(WayStage.Moss, 658f, 181f, 411f, 0.7f, -0.7f), new(WayStage.Moss, 684f, 186f, 409f, 0.7f, -0.7f), new(WayStage.Moss, 708f, 191.5f, 417f, 0.7f, -0.7f), new(WayStage.Moss, 725f, 197f, 435f, 0.7f, -0.8f), new(WayStage.Moss, 740f, 203f, 455f, 0.9f, -0.9f), new(WayStage.Moss, 760f, 209f, 469f, 1.4f, -1.3f), new(WayStage.Moss, 783f, 214f, 474f, 2.4f, -2.2f),
        new(WayStage.Grey, 804f, 220f, 474f, 4.5f, -3.6f), new(WayStage.Grey, 824f, 231f, 477f, 5f, -4.4f), new(WayStage.Grey, 845f, 243f, 480f, 5f, -4.6f), new(WayStage.Grey, 867f, 255.5f, 478f, 5f, -4.6f), new(WayStage.Grey, 888f, 268f, 481f, 5f, -4.6f), new(WayStage.Grey, 909f, 280f, 486f, 4.6f, -4.4f), new(WayStage.Grey, 929f, 291.5f, 485f, 3.4f, -4.2f), new(WayStage.Grey, 947f, 301f, 490f, 1.2f, -3.6f),
        new(WayStage.Out, 963f, 310f, 502f, -1.4f, -2.8f), new(WayStage.Out, 979f, 321f, 516f, -2.2f, -2.6f), new(WayStage.Out, 996f, 333f, 529f, -2.4f, -2.4f), new(WayStage.Out, 1011f, 345f, 544f, -2.4f, -2.4f), new(WayStage.Out, 1026f, 357f, 561f, -2.2f, -2.4f), new(WayStage.Out, 1043f, 368.5f, 576f, -2f, -2.4f), new(WayStage.Out, 1061f, 380f, 589f, -2f, -2.4f), new(WayStage.Out, 1075f, 391f, 606f, -1.8f, -2.4f), new(WayStage.Out, 1086f, 400.5f, 625f, -1.4f, -2.2f), new(WayStage.Out, 1092f, 405f, 641f, -0.6f, -1.4f), new(WayStage.Out, 1096f, 406f, 655f, -0.1f, -0.6f), new(WayStage.Out, 1098f, 406f, 670f, -0.1f, -0.4f),
    };

    public static readonly WaySpot[] Spots = Laid();

    static Vector3 Curved(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float t) => 0.5f * (2f * b + (c - a) * t + (2f * a - 5f * b + 4f * c - d) * (t * t) + (3f * b - a - 3f * c + d) * (t * t * t));

    static WaySpot[] Laid()
    {
        var at = new List<(Vector3 p, float left, float right, WayStage stage)>();
        float run = 0f;
        for (int i = 1; i < Nodes.Length; i++)
        {
            Vector3 a = Nodes[Mathf.Max(0, i - 2)].at, b = Nodes[i - 1].at, c = Nodes[i].at, d = Nodes[Mathf.Min(Nodes.Length - 1, i + 1)].at;
            int n = Mathf.CeilToInt((c - b).magnitude / Every);
            for (int k = 0; k < n; k++)
            {
                float t = k / (float)n;
                var p = Curved(a, b, c, d, t);
                run += (c - b).magnitude / n;
                float wild = Nodes[i - 1].stage switch { WayStage.Harbour => 0f, WayStage.Stream => 0.9f, WayStage.Grey => 0.35f, _ => 1.1f }, eases = Mathf.Min(1f, Mathf.Min(i + t - 5f, Nodes.Length - i - t) / 2f);
                var flat_ = new Vector3(c.z - b.z, 0f, b.x - c.x).normalized;
                if (eases > 0f) p += flat_ * (wild * eases * (PeakRock.Noise(run / 11f, 0f, 0f, 191) + 0.5f * PeakRock.Noise(run / 4.7f, 0f, 0f, 192))) + Vector3.up * (0.82f * eases * Rests / (2f * Mathf.PI) * (c.y - b.y) / (c - b).magnitude * Mathf.Sin(2f * Mathf.PI * run / Rests));
                at.Add((p, Mathf.Lerp(Nodes[i - 1].left, Nodes[i].left, t), Mathf.Lerp(Nodes[i - 1].right, Nodes[i].right, t), Nodes[i - 1].stage));
            }
        }
        at.Add((Nodes[^1].at, Nodes[^1].left, Nodes[^1].right, Nodes[^1].stage));
        var spots = new WaySpot[at.Count];
        float gone = 0f;
        for (int i = 0; i < at.Count; i++)
        {
            Vector3 way = at[Mathf.Min(at.Count - 1, i + 1)].p - at[Mathf.Max(0, i - 1)].p;
            float flat = new Vector2(way.x, way.z).magnitude;
            if (i > 0) gone += (at[i].p - at[i - 1].p).magnitude;
            spots[i] = new WaySpot(at[i].p, new Vector3(way.x / flat, 0f, way.z / flat), at[i].left, at[i].right, gone, way.y / flat, at[i].stage);
        }
        return spots;
    }

    public static bool Stepped(WaySpot s) => s.stage is WayStage.Stream or WayStage.Grey or WayStage.Out || s.stage == WayStage.Harbour && s.climbs > 0.16f;

    public static float HalfOf(WayStage stage) => stage switch { WayStage.Harbour => 1.5f, WayStage.Stream => 1.05f, WayStage.Wood => 1.15f, WayStage.Moss => 1f, WayStage.Grey => 0.85f, _ => 0.9f };

    public static float Off(float x, float z, out float floor, out int nearest)
    {
        nearest = Near(x, z);
        float best = float.MaxValue;
        floor = 0f;
        for (int i = Mathf.Max(1, nearest); i <= Mathf.Min(Spots.Length - 1, nearest + 1); i++)
        {
            Vector3 a = Spots[i - 1].at, b = Spots[i].at;
            float dx = b.x - a.x, dz = b.z - a.z, t = Mathf.Clamp01(((x - a.x) * dx + (z - a.z) * dz) / (dx * dx + dz * dz)), ex = a.x + dx * t - x, ez = a.z + dz * t - z, d = Mathf.Sqrt(ex * ex + ez * ez);
            if (d >= best) continue;
            best = d;
            floor = Mathf.Lerp(a.y, b.y, t);
        }
        return best;
    }

    const float Square = 4f;
    const int Wide = 300, Deep = 200;
    static readonly short[] nearestIn = Squares();

    static short[] Squares()
    {
        var all = new short[Wide * Deep];
        for (int j = 0; j < Deep; j++)
            for (int i = 0; i < Wide; i++) all[j * Wide + i] = (short)Best((i + 0.5f) * Square, (j + 0.5f) * Square, 0, Spots.Length);
        return all;
    }

    static int Best(float x, float z, int from, int to)
    {
        int best = from;
        float least = float.MaxValue;
        for (int i = from; i < to; i++)
        {
            float dx = Spots[i].at.x - x, dz = Spots[i].at.z - z, d = dx * dx + dz * dz;
            if (d < least) (best, least) = (i, d);
        }
        return best;
    }

    static int Near(float x, float z)
    {
        int i = Mathf.Clamp(Mathf.FloorToInt(x / Square), 0, Wide - 1), j = Mathf.Clamp(Mathf.FloorToInt(z / Square), 0, Deep - 1), at = nearestIn[j * Wide + i];
        return Best(x, z, Mathf.Max(0, at - 9), Mathf.Min(Spots.Length, at + 10));
    }
}
