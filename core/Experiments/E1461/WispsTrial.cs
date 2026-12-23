using UnityEngine;

// The trial wisps (#1461): a tiling noise in the world, its patches as wide as asked with finer ones in them, carried by the wind; it takes the fog's thickness up and down by at most a third with its average kept, and, where asked, the fog's own brightness with it; and a view ray's colour summed through it in steps to where a shape is lost, by the game's own gaussian.
public sealed class WispsTrial
{
    public const int Cells = 32;
    public const float Told = 1.7308f, Most = 1f / 3f, SkyDepthInFog = 3f, LowestRise = 0.02f, FogTall = 60f;

    readonly float[] lattice = new float[Cells * Cells * Cells];
    readonly float widest, mean, patch;

    public WispsTrial(int seed, float patch)
    {
        this.patch = patch;
        for (int i = 0; i < lattice.Length; i++) lattice[i] = Seeded.Unit(seed, i, 1461) * 2f - 1f;
        float mean = 0f, square = 0f;
        const int looks = 20000;
        for (int i = 0; i < looks; i++)
        {
            float v = Raw(new Vector3(Seeded.Unit(seed, i, 1), Seeded.Unit(seed, i, 2), Seeded.Unit(seed, i, 3)) * (Cells * patch));
            mean += v / looks;
            square += v * v / looks;
        }
        widest = 2f * Mathf.Sqrt(square - mean * mean);
        this.mean = mean;
    }

    float Lattice(Vector3 p)
    {
        int x = Mathf.FloorToInt(p.x), y = Mathf.FloorToInt(p.y), z = Mathf.FloorToInt(p.z);
        float u = Ease(p.x - x), v = Ease(p.y - y), w = Ease(p.z - z);
        float a = Mathf.Lerp(Mathf.Lerp(Knot(x, y, z), Knot(x + 1, y, z), u), Mathf.Lerp(Knot(x, y + 1, z), Knot(x + 1, y + 1, z), u), v);
        float b = Mathf.Lerp(Mathf.Lerp(Knot(x, y, z + 1), Knot(x + 1, y, z + 1), u), Mathf.Lerp(Knot(x, y + 1, z + 1), Knot(x + 1, y + 1, z + 1), u), v);
        return Mathf.Lerp(a, b, w);
    }

    static float Ease(float t) => t * t * (3f - 2f * t);

    float Knot(int x, int y, int z) => lattice[((z & (Cells - 1)) * Cells + (y & (Cells - 1))) * Cells + (x & (Cells - 1))];

    float Raw(Vector3 p) => Lattice(p / (0.5f * patch)) * 0.7f + Lattice(p / (0.25f * patch) + new Vector3(7.3f, 3.1f, 11.7f)) * 0.3f;

    public float At(Vector3 p) => Mathf.Clamp((Raw(p) - mean) / widest, -1f, 1f);

    public readonly struct Look
    {
        public readonly bool wisps;
        public readonly float shade;
        public readonly int steps;

        public Look(bool wisps, float shade, int steps)
        {
            this.wisps = wisps;
            this.shade = shade;
            this.steps = steps;
        }
    }

    public float Along(Vector3 eye, Vector3 way, float far, float behind, Vector3 carried, float see, Look look, float fog)
    {
        float reach = Mathf.Min(far, 1.5f * see), step = reach / look.steps, thick = 0f, left = 1f, seen = 0f;
        for (int k = 0; k < look.steps; k++)
        {
            float n = look.wisps ? At(eye + way * ((k + 0.5f) * step) - carried) : 0f;
            thick += Told / see * step * (1f + Most * n);
            float now = Mathf.Exp(-thick * thick);
            seen += (left - now) * fog * (1f + look.shade * n);
            left = now;
        }
        if (far > reach)
        {
            thick += Told / see * (far - reach);
            float now = Mathf.Exp(-thick * thick);
            seen += (left - now) * fog;
            left = now;
        }
        return seen + left * behind;
    }
}
