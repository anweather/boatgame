using UnityEngine;

// The game's fair-weather cloud in plain C# for experiments #1141 and #1181: the heaps and sheets of SkyCommon.hlsl's Density with no storm, tower, rain sheet or island in it, from the same noise tables (CloudNoise) read the same way, with the layer's base a number to try; and the heap's footprint alone at a place, which is what stands overhead.
public sealed class CloudTrial
{
    public const float Coverage = 0.9f, Thick = 0.03f, Lean = 2500f;

    static readonly byte[] shape = CloudNoise.Volume(CloudNoise.ShapeSize, CloudNoise.Shape), detail = CloudNoise.Volume(CloudNoise.DetailSize, CloudNoise.Detail);
    static readonly byte[] footR, footG;

    static CloudTrial() => CloudNoise.Footprints(CloudNoise.FootprintSize, out footR, out footG);

    public float cloudBase = Sky.DefaultCloudBase, cloudTop = Sky.DefaultCloudTop;
    public Vector2 windWay = Vector2.right, drift;

    public struct Cover
    {
        public float heap, sheet, type, solid, top;
    }

    public Cover Over(Vector2 q, float humidity, float overcast)
    {
        var warp = new Vector2(Noise(q / 24000f, 0.21f), Noise(q / 24000f, 0.71f)) - new Vector2(0.5f, 0.5f);
        return Over(q, warp, humidity, overcast);
    }

    static Cover Over(Vector2 q, Vector2 warp, float humidity, float overcast)
    {
        float air = Mathf.Clamp01(Mathf.Max(humidity * Coverage, overcast * 1.4f));
        float type = Mathf.Clamp01(0.75f + (Noise(q / 20000f, 0.77f) - 0.5f) * 0.5f - S(0.5f, 0.8f, air) * 0.9f);
        var cells = Foot((q + warp * 3000f) / 24000f);
        float heap = Mathf.Clamp01((cells.x - (1f - air * (0.8f + 0.4f * cells.y))) / 0.5f);
        var push = new Vector2(Noise(q / 3000f, 0.29f), Noise(q / 3000f, 0.83f)) - new Vector2(0.5f, 0.5f);
        var small = Foot((q * 4f + warp * 1500f + push * 2400f) / 24000f);
        float sheet = Mathf.Clamp01((small.x * 0.85f + cells.x * 0.15f - (1f - air * (1.2f + 0.3f * cells.y))) / 0.35f);
        float foot = Mathf.Lerp(sheet, heap, type);
        return new Cover
        {
            heap = heap,
            sheet = sheet,
            type = type,
            solid = foot * Mathf.Lerp(1f, S(0.05f, 0.24f, foot), type),
            top = Mathf.Lerp((0.03f + 0.06f * cells.y) * (0.55f + 0.45f * small.x), 0.16f, type) * Mathf.Lerp(1f, 0.015f + 0.985f * Mathf.Pow(heap, 1.35f), type),
        };
    }

    public float Density(Vector3 p, float dist, float humidity, float overcast, out float local)
    {
        local = 0f;
        float layer = (p.y - cloudBase) / (cloudTop - cloudBase);
        if (layer < 0f || layer > 0.16f) return 0f;
        var flat = new Vector2(p.x, p.z) - drift - windWay * (layer * Lean);
        var warp = new Vector2(Noise(flat / 24000f, 0.21f), Noise(flat / 24000f, 0.71f)) - new Vector2(0.5f, 0.5f);
        var c = Over(flat, warp, humidity, overcast);
        if (c.solid < 0.02f || layer >= c.top) return 0f;
        local = layer / c.top;
        float roof = Mathf.Pow(Mathf.Clamp01(1f - local), Mathf.Lerp(0.3f, 0.8f, c.type)), side = Mathf.Clamp01(c.solid * Mathf.Lerp(2.2f, 1.3f, c.type));
        float envelope = side * roof * Mathf.Clamp01(layer / 0.012f);
        if (envelope < 0.03f) return 0f;
        var q = new Vector3(flat.x, p.y, flat.y);
        float big = Mathf.Lerp(0.25f, 0.5f, c.type), n = Shape(q / 4000f) * big + Shape(q / 1500f + new Vector3(0.31f, 0.31f, 0.31f)) * (1f - big);
        float v = envelope - Mathf.Lerp(0.5f, 0.8f, c.type) * (1f - n) - 0.03f;
        float seen = 1f - S(25000f, 50000f, dist);
        if (seen > 0f && v > -0.15f)
        {
            float dn = Read(detail, CloudNoise.DetailSize, q / 600f);
            v -= Mathf.Lerp(1f - dn, dn, Mathf.Clamp01(local * 3f)) * Mathf.Lerp(0.3f, 0.15f, c.type) * seen;
        }
        return Mathf.Clamp01(v * 4f) * 2f * Mathf.Lerp(0.6f, 1f, c.type);
    }

    static float Noise(Vector2 uv, float slice)
    {
        var s = Smooth(uv, CloudNoise.ShapeSize);
        return Read(shape, CloudNoise.ShapeSize, new Vector3(s.x, slice, s.y));
    }

    static float Shape(Vector3 q) => Read(shape, CloudNoise.ShapeSize, q);

    static Vector2 Foot(Vector2 uv)
    {
        const int n = CloudNoise.FootprintSize;
        var s = Smooth(uv, n) * n - new Vector2(0.5f, 0.5f);
        int x = Mathf.FloorToInt(s.x), y = Mathf.FloorToInt(s.y);
        float fx = s.x - x, fy = s.y - y;
        int x0 = x & (n - 1), x1 = (x + 1) & (n - 1), y0 = (y & (n - 1)) * n, y1 = ((y + 1) & (n - 1)) * n;
        float R(byte[] t) => Mathf.Lerp(Mathf.Lerp(t[y0 + x0], t[y0 + x1], fx), Mathf.Lerp(t[y1 + x0], t[y1 + x1], fx), fy) / 255f;
        return new Vector2(R(footR), R(footG));
    }

    static Vector2 Smooth(Vector2 uv, float n)
    {
        var t = uv * n - new Vector2(0.5f, 0.5f);
        float ix = Mathf.Floor(t.x), iy = Mathf.Floor(t.y), fx = t.x - ix, fy = t.y - iy;
        return new Vector2(ix + fx * fx * (3f - 2f * fx) + 0.5f, iy + fy * fy * (3f - 2f * fy) + 0.5f) / n;
    }

    static float Read(byte[] t, int n, Vector3 uvw)
    {
        float x = uvw.x * n - 0.5f, y = uvw.y * n - 0.5f, z = uvw.z * n - 0.5f;
        int xi = Mathf.FloorToInt(x), yi = Mathf.FloorToInt(y), zi = Mathf.FloorToInt(z), m = n - 1;
        float fx = x - xi, fy = y - yi, fz = z - zi;
        int x0 = xi & m, x1 = (xi + 1) & m, y0 = (yi & m) * n, y1 = ((yi + 1) & m) * n, z0 = (zi & m) * n * n, z1 = ((zi + 1) & m) * n * n;
        float a = t[z0 + y0 + x0] + (t[z0 + y0 + x1] - t[z0 + y0 + x0]) * fx, b = t[z0 + y1 + x0] + (t[z0 + y1 + x1] - t[z0 + y1 + x0]) * fx;
        float c = t[z1 + y0 + x0] + (t[z1 + y0 + x1] - t[z1 + y0 + x0]) * fx, d = t[z1 + y1 + x0] + (t[z1 + y1 + x1] - t[z1 + y1 + x0]) * fx;
        a += (b - a) * fy;
        c += (d - c) * fy;
        return (a + (c - a) * fz) / 255f;
    }

    static float S(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }
}
