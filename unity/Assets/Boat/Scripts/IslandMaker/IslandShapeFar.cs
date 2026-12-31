// What an island's shape answers without working out its shore (#1770): how it is turned, worked out once, and the flat bed so far out that no bend, cove or bay of its shore can reach there; and the grains its noise is asked for over and over, kept once it has been asked often. The same to the bit as asking.
using UnityEngine;

public sealed partial class IslandShape
{
    const float MostBend = 1.35f, Surely = 1f;

    sealed class Reach
    {
        public float turn, radius, rough, coast, stretch, c, s, flatFrom;
        public Landform form;

        public bool Of(IslandRecipe r) => turn == r.turn && radius == r.radius && rough == r.rough && coast == r.coast && stretch == r.stretch && form == r.form;
    }

    Reach reach;

    Reach Known
    {
        get
        {
            var known = System.Threading.Volatile.Read(ref reach);
            if (known != null && known.Of(recipe)) return known;
            float around = recipe.radius * (1f + Mathf.Abs(recipe.rough) * MostBend + Mathf.Abs(recipe.coast) * Mathf.Max(1f, IslandRecipe.CoveOut)), aside = recipe.form == Landform.Twins ? recipe.radius * recipe.stretch * 0.42f : 0f;
            known = new Reach { turn = recipe.turn, radius = recipe.radius, rough = recipe.rough, coast = recipe.coast, stretch = recipe.stretch, form = recipe.form, c = Mathf.Cos(-recipe.turn), s = Mathf.Sin(-recipe.turn), flatFrom = around + aside + SeaFlatFrom + Surely };
            System.Threading.Volatile.Write(ref reach, known);
            return known;
        }
    }

    (float c, float s) Turned => Known is var known ? (known.c, known.s) : default;

    bool FarAtSea(Vector2 p, out float inland)
    {
        inland = -SeaFlatFrom;
        if (recipe.deep > SeaFlatDeep || recipe.reefOut + recipe.reefWidth >= SeaFlatFrom || recipe.face > 0f || SleepingBody.Is(recipe) || worn != null && worn.Holds(p)) return false;
        float far = Known.flatFrom;
        return Local(p).sqrMagnitude > far * far;
    }

    const int GrainsWide = 256, GrainsDeep = 128, GrainsBefore = 16, OftenFrom = 4096;

    sealed class GrainsKept
    {
        public readonly float[] all = new float[GrainsWide * GrainsDeep];
        public int seed, x, y;
    }

    [System.NonSerialized] GrainsKept grains;
    [System.NonSerialized] int askedGrains;

    void Grains(int seed, int x, int y, out float a, out float b, out float c, out float d)
    {
        var known = System.Threading.Volatile.Read(ref grains);
        if (known == null && ++askedGrains > OftenFrom) known = KeepGrains(seed);
        if (known != null && known.seed == seed)
        {
            int i = x - known.x, j = y - known.y;
            if ((uint)i < GrainsWide - 1 && (uint)j < GrainsDeep - 1)
            {
                int k = j * GrainsWide + i;
                var all = known.all;
                (a, b, c, d) = (all[k], all[k + 1], all[k + GrainsWide], all[k + GrainsWide + 1]);
                return;
            }
        }
        (a, b, c, d) = (Seeded.Grain(seed, x, y) * 2f - 1f, Seeded.Grain(seed, x + 1, y) * 2f - 1f, Seeded.Grain(seed, x, y + 1) * 2f - 1f, Seeded.Grain(seed, x + 1, y + 1) * 2f - 1f);
    }

    GrainsKept KeepGrains(int seed)
    {
        var made = new GrainsKept { seed = seed, x = Mathf.FloorToInt(noiseAt.x) - GrainsBefore, y = Mathf.FloorToInt(noiseAt.y) - GrainsBefore };
        for (int k = 0; k < made.all.Length; k++) made.all[k] = Seeded.Grain(seed, made.x + k % GrainsWide, made.y + k / GrainsWide) * 2f - 1f;
        System.Threading.Volatile.Write(ref grains, made);
        return made;
    }
}
