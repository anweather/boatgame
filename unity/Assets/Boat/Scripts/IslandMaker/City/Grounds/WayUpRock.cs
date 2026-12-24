using System;
using System.Collections.Generic;
using UnityEngine;

// The mountain's side the way up climbs, as a solid (docs/design/studies/city-from-ground/quarters/the-way-up/): a harbour's shelf under a wall, a gully with a stream, two woods on a slope, a wall a bare stair is cut along, a rib with nothing on either hand, a shoulder, and far above it the peak the town hangs on. The land's broad shape comes from the way itself, every point of it saying how the land leans to its left and right; the breaks, beds and boulders lie on top, calm where one walks. No seed.
public static class WayUpRock
{
    public const float Quay = 1.8f, Size = 1400f, Shoulder = 520f;
    public static readonly Vector3 LiftFoot = new(119f, 2f, 50f), LiftHead = new(1108.5f, 406f, 652f);
    static readonly Vector3 LiftOut = new(0.7071f, 0f, -0.7071f);

    public readonly struct Pad
    {
        public readonly float x0, x1, z0, z1, high;

        public Pad(float x0, float x1, float z0, float z1, float high)
        {
            this.x0 = x0;
            this.x1 = x1;
            this.z0 = z0;
            this.z1 = z1;
            this.high = high;
        }
    }

    public static readonly Pad[] Pads =
    {
        new(58f, 125f, 41f, 56.4f, Quay), new(59f, 80.6f, 56f, 62.4f, Quay), new(96f, 116f, 56f, 62.4f, Quay),
        new(66f, 91f, 62.8f, 71.6f, 5.4f), new(89.4f, 113f, 63f, 71.6f, 5.4f), new(68f, 89f, 74.4f, 83f, 9.7f), new(87.6f, 106f, 74.6f, 82.6f, 9.7f),
        new(1090f, 1106f, 645f, 674f, 406f),
    };

    static readonly (float x, float y, float z, float much)[] Holds =
    {
        (84f, -9f, 24f, 30f), (20f, -12f, 20f, 30f), (160f, -8f, 40f, 30f), (260f, -14f, 60f, 40f), (420f, -16f, 90f, 40f), (620f, -16f, 120f, 40f), (840f, -16f, 150f, 40f), (1060f, -16f, 200f, 40f), (1300f, -16f, 300f, 40f), (-60f, -14f, 10f, 40f),
        (50f, 60f, 98f, 26f), (20f, 40f, 80f, 20f), (92f, 74f, 116f, 18f), (70f, 120f, 150f, 30f), (110f, 104f, 150f, 26f), (128f, 128f, 190f, 30f), (180f, 150f, 260f, 30f),
        (300f, 170f, 340f, 40f), (420f, 200f, 420f, 40f), (560f, 250f, 470f, 40f), (680f, 330f, 540f, 40f), (790f, 420f, 560f, 50f), (880f, 500f, 590f, 50f), (930f, 430f, 600f, 40f),
        (1010f, 180f, 660f, 40f), (1080f, 230f, 760f, 30f), (1112f, 408f, 708f, 24f), (1138f, 424f, 742f, 40f), (1166f, 545f, 778f, 90f), (1212f, 690f, 812f, 90f), (1272f, 880f, 868f, 120f), (1312f, 1010f, 938f, 60f), (1120f, 600f, 860f, 60f), (1390f, 640f, 880f, 70f), (1360f, 640f, 1080f, 60f), (1240f, 700f, 1040f, 60f), (1060f, 200f, 900f, 60f), (900f, 420f, 760f, 60f), (700f, 420f, 760f, 80f), (400f, 320f, 760f, 80f), (100f, 260f, 500f, 80f),
    };

    const float Cell = 2f;
    const int Side = 600;
    static readonly Lazy<float[]> high = new(Broad);

    static float Smooth(float v)
    {
        v = Mathf.Clamp01(v);
        return v * v * (3f - 2f * v);
    }

    static float Flank(float x, float z)
    {
        float dx = (x - 1090f) / 1.15f, dz = z - 810f, a = Mathf.Atan2(dz, dx), far = Mathf.Sqrt(dx * dx + dz * dz), ribs = 1f + 0.16f * Mathf.Sin(5f * a + 0.6f) + 0.09f * Mathf.Sin(11f * a + 2f) + 0.05f * Mathf.Sin(23f * a);
        float past = Mathf.Max(0f, far / ribs - 95f);
        return 505f - 0.98f * past + 0.00045f * past * past + 9f * PeakRock.Noise(x / 31f, z / 31f, 0f, 261) + 4f * PeakRock.Noise(x / 12f, z / 12f, 0f, 262);
    }

    static float[] Broad()
    {
        var all = new float[Side * Side];
        var spots = new List<WaySpot>();
        for (int i = 0; i < WayUpLine.Spots.Length; i += 4) spots.Add(WayUpLine.Spots[i]);
        LowWork.For(0, Side, j =>
        {
            for (int i = 0; i < Side; i++)
            {
                float x = i * Cell * 1.25f - 80f, z = j * Cell - 40f, sum = 0f, whole = 0f;
                foreach (var s in spots)
                {
                    float dx = x - s.at.x, dz = z - s.at.z, lat = dx * s.side.x + dz * s.side.z, on = dx * s.along.x + dz * s.along.z, d = dx * dx + dz * dz, w = 1f / ((d + 6f) * (d + 6f)), most = 46f * (1f + Mathf.Min(1f, Mathf.Abs(lat) / 120f));
                    sum += w * (s.at.y + s.climbs * Mathf.Clamp(on, -20f, 20f) + (lat < 0f ? s.left * Mathf.Min(-lat, most) : s.right * Mathf.Min(lat, most)));
                    whole += w;
                }
                foreach (var h in Holds)
                {
                    float dx = x - h.x, dz = z - h.z, d = dx * dx + dz * dz, w = h.much / ((d + 60f) * (d + 60f));
                    sum += w * h.y;
                    whole += w;
                }
                float broad = sum / whole, off = float.MaxValue;
                foreach (var s in spots) off = Mathf.Min(off, (x - s.at.x) * (x - s.at.x) + (z - s.at.z) * (z - s.at.z));
                all[j * Side + i] = Mathf.Lerp(broad, Mathf.Min(broad, Flank(x, z)), Smooth((Mathf.Sqrt(off) - 12f) / 45f));
            }
        });
        return all;
    }

    static float At(float x, float z, out float dx, out float dz)
    {
        var all = high.Value;
        float u = Mathf.Clamp((x + 80f) / (Cell * 1.25f), 1f, Side - 3f), v = Mathf.Clamp((z + 40f) / Cell, 1f, Side - 3f);
        int i = (int)u, j = (int)v, k = j * Side + i;
        float a = u - i, b = v - j, h00 = all[k], h10 = all[k + 1], h01 = all[k + Side], h11 = all[k + Side + 1];
        float h = (h00 * (1f - a) + h10 * a) * (1f - b) + (h01 * (1f - a) + h11 * a) * b, less = h > Shoulder ? 0.12f : 1f;
        dx = ((h10 - h00) * (1f - b) + (h11 - h01) * b) / (Cell * 1.25f) * less;
        dz = ((h01 - h00) * (1f - a) + (h11 - h10) * a) / Cell * less;
        return h > Shoulder ? Shoulder + (h - Shoulder) * less : h;
    }

    public static float High(float x, float z) => At(x, z, out _, out _);

    static float Block(float along, float up, float wide, float tall, float soft, int salt)
    {
        float v = up / tall;
        int bed = Mathf.FloorToInt(v);
        float Of(int b)
        {
            float u = along / wide + 0.5f * PeakRock.Noise(b, 3f, 1f, salt), f = u - Mathf.Floor(u);
            int c = Mathf.FloorToInt(u);
            return Mathf.Lerp(PeakRock.Noise(c, b, 0f, salt), PeakRock.Noise(c + 1, b, 0f, salt), Smooth((f - (1f - soft)) / soft));
        }
        return Mathf.Lerp(Of(bed), Of(bed + 1), Smooth((v - bed - (1f - soft)) / soft));
    }

    static float Rough(Vector3 p, float steep, bool plain)
    {
        float along = 0.86f * p.x + 0.51f * p.z, far = Smooth((p.y - 410f) / 80f), wide = 1f + 2.4f * far, cliff = Smooth((steep - 0.8f) / 1.1f);
        float soft = 1.5f * PeakRock.Noise(p.x / 19f, p.y / 26f, p.z / 19f, 201) + 0.6f * PeakRock.Noise(p.x / 6.5f, p.y / 9f, p.z / 6.5f, 202);
        if (cliff <= 0f) return soft + (plain ? 0f : 0.16f * PeakRock.Noise(p.x / 1.7f, p.y / 1.7f, p.z / 1.7f, 203));
        float hard = 2f * wide * PeakRock.Noise(along / 26f, p.y / 34f, 0f, 204) + 5f * far * PeakRock.Noise(along / 60f, p.y / 130f, p.z / 90f, 205);
        if (!plain)
        {
            float turned = p.y + 0.12f * along + 1.1f * PeakRock.Noise(along / 9f, p.y / 9f, 3f, 206), skewed = along + 0.2f * p.y + 1.3f * PeakRock.Noise(along / 8f, p.y / 6f, 7f, 207);
            hard += 1.5f * Block(skewed, turned, 12f * wide, 8.2f, 0.08f, 208) + 0.85f * Block(skewed + 5f, turned, 5f * wide, 3.1f, 0.1f, 209) + 0.32f * Block(skewed + 3f, turned, 1.9f, 1.1f, 0.15f, 210) + 0.13f * PeakRock.Noise(p.x / 0.9f, p.y / 0.55f, p.z / 0.9f, 211);
        }
        return Mathf.Lerp(soft, hard, cliff);
    }

    static float Boulders(Vector3 p, float ground, float off)
    {
        if (p.y < 40f || p.y > 420f || off < 2.2f) return -9f;
        float most = -9f;
        const float each = 9f;
        int i = Mathf.FloorToInt(p.x / each), j = Mathf.FloorToInt(p.z / each);
        for (int b = -1; b <= 1; b++)
            for (int a = -1; a <= 1; a++)
            {
                float luck = PeakRock.Noise(i + a, j + b, 0f, 221);
                if (luck < 0.25f) continue;
                float x = (i + a + 0.5f + 0.35f * PeakRock.Noise(i + a, j + b, 1f, 222)) * each, z = (j + b + 0.5f + 0.35f * PeakRock.Noise(i + a, j + b, 2f, 223)) * each, round = 0.6f + 2f * (luck - 0.25f), own = WayUpLine.Off(x, z, out _, out _);
                if (own < round + 2f) continue;
                float dx = p.x - x, dz = p.z - z, dy = (p.y - High(x, z) - 0.15f * round) * 1.25f, d = Mathf.Sqrt(dx * dx + dy * dy + dz * dz);
                if (d < round * 1.8f) most = Mathf.Max(most, round * (1f + 0.26f * PeakRock.Noise(p.x / 0.8f / round, p.y / 0.8f / round, p.z / 0.8f / round, 224)) - d);
            }
        return most;
    }

    static float Padded(Vector3 p, float rock)
    {
        foreach (var q in Pads)
        {
            float inside = Mathf.Min(Mathf.Min(p.x - q.x0, q.x1 - p.x), Mathf.Min(p.z - q.z0, q.z1 - p.z)), down = q.high - p.y;
            if (inside < -4f || down > 14f || down < -9f) continue;
            rock = Mathf.Max(rock, Mathf.Min(inside + 0.25f - Mathf.Max(0f, down - 6f) * 0.2f, down));
            rock = Mathf.Min(rock, -Mathf.Min(inside, Mathf.Min(-down, 7f + down)));
        }
        return rock;
    }

    static float Lifted(Vector3 p, float rock)
    {
        float x = p.x - LiftHead.x, z = p.z - LiftHead.z, out_ = x * LiftOut.x + z * LiftOut.z, beside = Mathf.Abs(x * LiftOut.z - z * LiftOut.x);
        if (p.y < 120f || beside > 8f || out_ < -8f) return rock;
        return Mathf.Min(rock, -Mathf.Min(4.4f + 0.5f * PeakRock.Noise(p.y / 9f, out_ / 9f, 0f, 231) - beside, out_ + 2.4f + 0.4f * PeakRock.Noise(p.y / 5f, beside / 4f, 1f, 232)));
    }

    public static readonly Vector3[] Stream = Streamed();

    static Vector3[] Streamed()
    {
        var all = new List<Vector3>();
        foreach (var s in WayUpLine.Spots)
            if (s.at.y > 12f && s.at.y < 75f)
            {
                float off = 4.4f + 1.6f * PeakRock.Noise(s.gone / 17f, 0f, 0f, 241) + 1.2f * Smooth((s.at.y - 58f) / 14f);
                all.Add(new Vector3(s.at.x + s.side.x * off, s.at.y - 1.7f, s.at.z + s.side.z * off));
            }
        for (int i = all.Count - 2; i >= 0; i--) all[i] = new Vector3(all[i].x, Mathf.Min(all[i].y, all[i + 1].y - 0.02f), all[i].z);
        var stepped = new List<Vector3>();
        for (int i = 0; i < all.Count; i++)
        {
            float bed = all[i].y / 1.9f, whole = Mathf.Floor(bed), f = bed - whole;
            stepped.Add(new Vector3(all[i].x, 1.9f * (whole + Smooth((f - 0.35f) / 0.35f) * 0.86f + 0.14f * f), all[i].z));
        }
        return stepped.ToArray();
    }

    static float Watered(Vector3 p, float rock)
    {
        if (p.y < 6f || p.y > 82f || p.x > 262f || p.x < 88f) return rock;
        float best = 1e9f, floor = 0f;
        for (int i = 0; i < Stream.Length; i++)
        {
            float dx = p.x - Stream[i].x, dz = p.z - Stream[i].z, d = dx * dx + dz * dz;
            if (d < best) (best, floor) = (d, Stream[i].y);
        }
        float off = Mathf.Sqrt(best), up = p.y - floor;
        if (off > 7f || up < -4f || up > 7f) return rock;
        rock = Mathf.Max(rock, Mathf.Min(2.4f - off, -0.14f - up));
        return Mathf.Min(rock, -Mathf.Min(1.15f + 0.4f * PeakRock.Noise(p.x / 2f, p.y / 2f, p.z / 2f, 242) + 0.55f * Mathf.Max(0f, up) - off, up + 0.14f));
    }

    static float Rock(Vector3 p, bool plain) => p.x > 1090f && p.z < 675f ? Lifted(p, Whole(p, plain)) : Whole(p, plain);

    static float Whole(Vector3 p, bool plain)
    {
        float h = At(p.x, p.z, out float dx, out float dz), steep = Mathf.Sqrt(dx * dx + dz * dz), rock = (h - p.y) / Mathf.Sqrt(1f + steep * steep);
        if (rock > 14f || rock < -18f) return rock;
        float off = WayUpLine.Off(p.x, p.z, out float floor, out int near), up = p.y - floor;
        var s = WayUpLine.Spots[near];
        float half = WayUpLine.HalfOf(s.stage), calm = Smooth((off - half - 0.3f) / 3.2f) , over = Smooth((up - HeadOver) / 3f);
        rock += Rough(p, steep, plain) * Mathf.Max(s.stage == WayStage.Grey ? 0.3f : 0.08f, Mathf.Max(calm, over));
        if (!plain && s.stage is WayStage.Wood or WayStage.Moss) rock = Mathf.Max(rock, Boulders(p, h, off));
        if (p.x < 270f) rock = Watered(p, rock);
        if (p.x < 130f && p.z < 90f || p.x > 1080f && p.z > 635f && p.z < 685f) rock = Padded(p, rock);
        if (off < half + 4f && up > -7f && up < (s.stage == WayStage.Grey ? WayUpLine.HeadRoom + 1f : 14f))
        {
            float laid = WayUpLine.Stepped(s) ? 0.24f : 0f, down = -up - laid, ragged = plain ? 0f : 0.22f * PeakRock.Noise(p.x / 1.1f, p.y / 0.9f, p.z / 1.1f, 243);
            rock = Mathf.Max(rock, Mathf.Min(half + 0.42f + ragged + Mathf.Max(0f, down - 0.3f) * 0.3f - off, down));
            rock = Mathf.Min(rock, -Mathf.Min(half + 0.3f + ragged - off, s.stage == WayStage.Grey ? Mathf.Min(up + laid, WayUpLine.HeadRoom + ragged - up) : up + laid));
        }
        return rock;
    }

    const float HeadOver = 5f;

    public static float Rock(Vector3 p) => Rock(p, false);

    public static Vector3 Out(Vector3 p, float e)
    {
        float x = Rock(p + Vector3.right * e) - Rock(p - Vector3.right * e), y = Rock(p + Vector3.up * e) - Rock(p - Vector3.up * e), z = Rock(p + Vector3.forward * e) - Rock(p - Vector3.forward * e);
        var way = new Vector3(-x, -y, -z);
        return way.sqrMagnitude > 1e-12f ? way.normalized : Vector3.up;
    }

    public static float Floor(float x, float z, float from, float down = 14f)
    {
        for (float y = from; y > from - down; y -= 0.05f)
            if (Rock(new Vector3(x, y, z)) > 0f) return y;
        return float.NaN;
    }

    static readonly Vector3[] Rays = { Vector3.up, new Vector3(0.7f, 0.7f, 0f), new Vector3(-0.7f, 0.7f, 0f), new Vector3(0f, 0.7f, 0.7f), new Vector3(0f, 0.7f, -0.7f), new Vector3(0.9f, 0.2f, 0.4f), new Vector3(-0.9f, 0.2f, -0.4f), new Vector3(0.4f, 0.2f, -0.9f), new Vector3(-0.4f, 0.2f, 0.9f) };

    static float Open(Vector3 p, Vector3 way)
    {
        float sum = 0f, whole = 0f;
        foreach (var ray in Rays)
        {
            float faces = Vector3.Dot(ray, way) + 0.25f;
            if (faces < 0.05f) continue;
            whole += faces;
            float clear = 1f;
            foreach (float far in new[] { 0.8f, 2.6f, 7f })
            {
                if (Rock(p + way * 0.25f + ray * far, true) <= 0f) continue;
                clear = far < 2f ? 0.05f : far < 5f ? 0.3f : 0.6f;
                break;
            }
            sum += faces * clear;
        }
        return whole > 0f ? sum / whole : 1f;
    }

    public static Color32 Look(Vector3 p, Vector3 way)
    {
        float off = WayUpLine.Off(p.x, p.z, out float floor, out int near), up = way.y, open = Open(p, way), wide = 0.5f + 0.5f * PeakRock.Noise(p.x / 6f, p.y / 6f, p.z / 6f, 251), fine = 0.5f + 0.5f * PeakRock.Noise(p.x / 1.3f, p.y / 1.3f, p.z / 1.3f, 252);
        var stage = WayUpLine.Spots[near].stage;
        float half = WayUpLine.HalfOf(stage), wet = p.y < 200f ? 0.55f + 0.35f * wide : p.y < 300f ? 0.45f + 0.3f * wide : 0.12f + 0.2f * wide;
        bool path = off < half + 0.35f * fine && Mathf.Abs(p.y - floor) < 1f, soil = up > (stage == WayStage.Moss ? 0.3f : 0.62f) - 0.16f * wide;
        bool pad = p.x < 130f && p.z < 90f && up > 0.8f, high = p.y > 330f && off > 60f || p.y > 425f;
        if (stage is WayStage.Grey || high || pad && p.z < 62f || p.y < 1f) soil = false;
        if (stage == WayStage.Out && soil) soil = fine * 0.6f + wide * 0.6f > 0.62f && up > 0.7f && !path;
        if (!soil && p.y > 300f) wet = 0.5f * Mathf.Clamp01(PeakRock.Noise(p.x / 3.2f, p.y / 34f, p.z / 3.2f, 253) * 1.9f - 0.6f);
        if (!soil) return new Color32((byte)(255f * Mathf.Clamp01(wet)), (byte)(255f * (0.5f + 0.5f * PeakRock.Noise(p.x / 7f, p.y / 2.2f, p.z / 7f, 254))), PeakRock.Wall, (byte)(255f * open));
        float green = stage switch { WayStage.Wood => Smooth(1.7f * wide * fine + 0.25f * wide - 0.12f), WayStage.Moss => 0.62f + 0.38f * wide, WayStage.Out => 0.45f + 0.4f * wide, _ => 0.6f + 0.4f * fine };
        if (path) green *= stage == WayStage.Moss ? 0.35f * fine : 0.12f;
        return new Color32((byte)(255f * Mathf.Clamp01(wet * 0.8f)), (byte)(255f * Mathf.Clamp01(green)), PeakRock.Soil, (byte)(255f * open));
    }
}
