using UnityEngine;

// The far sea's waves as a pattern (F23, unity/docs/sea-and-waves.md "The far sea keeps its waves"): where the sea's mesh is too coarse to carry a wave, the pixel draws what is left of it from the same drawn waves (SeaWaves.hlsl's sums, Sea.shader's FarWaves in SeaFar.hlsl), each as much as the pixel can resolve less what the mesh already carries, so mesh and pattern add up to the one sea with no line between them; it comes in as the eye rises off the deck and sums only the swells and the steepest of the wind sea's waves, fewer at the lower detail.
public static class FarWaves
{
    public const float EyeFrom = 4f, EyeFull = 30f, MeshFrom = 2f, MeshFade = 0.5f, PixelsFrom = 1.5f, PixelsFade = 0.67f;
    public const int Picked = 12, LowDetailPicked = 6, SwellsPicked = 3, PickMost = 16;
    public const float CapCell = 22f, CapRadius = 3f, CapLayers = 2f, CapShareMost = 0.7f, CapsOnCrests = 1.5f;

    public static int Wanted(int detail) => detail <= 0 ? LowDetailPicked : Picked;

    public static int Pick(Vector4[] waveA, Vector4[] waveB, int drawn, int detail, int[] into)
    {
        int want = Mathf.Min(Wanted(detail), into.Length), n = 0;
        for (int i = 0; i < drawn && n < SwellsPicked && n < want; i++)
            if (waveB[i].w > 0.5f && waveB[i].w < 1.5f) into[n++] = i;
        while (n < want)
        {
            int best = -1;
            float most = 0f;
            for (int i = 0; i < drawn; i++)
            {
                if (waveB[i].w >= 0.5f || System.Array.IndexOf(into, i, 0, n) >= 0) continue;
                float slope = waveA[i].w * waveA[i].z;
                if (slope > most) (best, most) = (i, slope);
            }
            if (best < 0) break;
            into[n++] = best;
        }
        return n;
    }

    public static void Packed(Vector4[] waveA, Vector4[] waveB, int[] picked, int count, Vector4[] intoA, Vector4[] intoB)
    {
        System.Array.Sort(picked, 0, count, Longest.Of(waveA));
        for (int j = 0; j < intoA.Length; j++)
        {
            if (j >= count)
            {
                intoA[j] = intoB[j] = Vector4.zero;
                continue;
            }
            int i = picked[j];
            intoA[j] = waveA[i];
            intoB[j] = new Vector4(waveB[i].y, 2f * Mathf.PI / waveA[i].z, waveB[i].w > 0.5f ? 1f : 0f, i);
        }
    }

    sealed class Longest : System.Collections.Generic.IComparer<int>
    {
        Vector4[] waves;
        static readonly Longest Shared = new();

        public static Longest Of(Vector4[] waves)
        {
            Shared.waves = waves;
            return Shared;
        }

        public int Compare(int x, int y) => waves[x].z != waves[y].z ? waves[x].z.CompareTo(waves[y].z) : x.CompareTo(y);
    }

    public static float EyeShare(float eyeOverSea)
    {
        float t = Mathf.Clamp01((eyeOverSea - EyeFrom) / (EyeFull - EyeFrom));
        return t * t * (3f - 2f * t);
    }

    public static float InMesh(float wavelength, float spacing) => Mathf.Clamp01((wavelength / spacing - MeshFrom) * MeshFade);

    public static float Resolved(float wavelength, float footprint) => Mathf.Clamp01((wavelength / Mathf.Max(footprint, 1e-3f) - PixelsFrom) * PixelsFade);

    public static float Drawn(float wavelength, float spacing, float footprint) => Mathf.Max(Resolved(wavelength, footprint) - InMesh(wavelength, spacing), 0f);

    public static float CapsPerCover => CapCell * CapCell / (Mathf.PI * CapRadius * CapRadius * 0.5f * CapLayers);

    public static float CapShare(float cover) => Mathf.Min(cover * CapsPerCover * CapsOnCrests, CapShareMost);

    public static float BeyondCaps(float cover) => Mathf.Max(cover - CapShare(cover) / (CapsPerCover * CapsOnCrests), 0f);

    public static Vector4 Packed(int count, bool on) => new(count, EyeFrom, EyeFull, on ? 1f : 0f);

    public static Vector4 Pixels => new(PixelsFrom, PixelsFade, 0f, 0f);

    public static Vector4 Caps => new(CapCell, CapRadius, CapsPerCover * CapsOnCrests, CapShareMost);
}
