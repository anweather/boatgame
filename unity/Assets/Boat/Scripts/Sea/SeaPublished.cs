using UnityEngine;

// What the sea hands its shader each frame, as plain sums of its waves (Sea writes them to the shader's globals): each drawn wave packed in two vectors and its turn across the world's seam, the seam's place, a packed bend's numbers four to a vector, the height the mesh is too coarse to draw at a place, and the roughness by how far into a storm a place is.
public static class SeaPublished
{
    public static void Waves(SeaWaves w, Vector4[] waveA, Vector4[] waveB, Vector4[] seamTurn)
    {
        for (int i = 0; i < SeaWaves.MaxDrawn; i++)
        {
            if (i < w.drawn)
            {
                var wave = w.waves[i];
                waveA[i] = new Vector4(wave.dir.x, wave.dir.y, wave.k, wave.a);
                waveB[i] = new Vector4(wave.q, w.phase[i], wave.omega, wave.tag);
                var turn = w.SeamTurn(i);
                seamTurn[i] = new Vector4(turn.x, turn.y, 0f, 0f);
            }
            else
            {
                waveA[i] = new Vector4(1f, 0f, 1f, 0f);
                waveB[i] = Vector4.zero;
                seamTurn[i] = new Vector4(1f, 0f, 0f, 0f);
            }
        }
    }

    public static Vector4 Seam(SeaWaves w, double originX)
    {
        bool seamSeen = System.Math.Abs(originX + World.By.x + (w.SeamEast ? 0.0 : World.Around) - World.East) < World.SeamBand + Reach.SeaReach;
        return new Vector4(World.East - World.SeamBand - World.By.x, 0.5f / World.SeamBand, w.SeamEast ? 0f : World.Around, seamSeen ? (w.SeamEast ? 1f : -1f) : 0f);
    }

    public static void Spread(float[] packed, Vector4[] shown)
    {
        for (int i = 0; i < shown.Length; i++) shown[i] = new Vector4(packed[i * 4], packed[i * 4 + 1], packed[i * 4 + 2], packed[i * 4 + 3]);
    }

    public static float Undrawn(SeaWaves w, float spacing, float x, float z)
    {
        float undrawn = 0f;
        for (int i = 0; i < w.count; i++)
        {
            var wave = w.waves[i];
            float missing = Missing(wave.k, spacing);
            if (missing <= 0f) continue;
            undrawn += missing * wave.a * Mathf.Sin(wave.k * (wave.dir.x * x + wave.dir.y * z) - w.phase[i]);
        }
        return undrawn;
    }

    static float Missing(float k, float spacing) => 1f - Mathf.Clamp01((2f * Mathf.PI / k / spacing - 2f) * 0.5f);

    public static float UndrawnMost(SeaWaves w, float spacing)
    {
        float most = 0f;
        for (int i = 0; i < w.count; i++) most += Missing(w.waves[i].k, spacing) * Mathf.Abs(w.waves[i].a);
        return most;
    }

    public static float RoughMost(float[] roughBy)
    {
        float most = 0f;
        foreach (float rough in roughBy) most = Mathf.Max(most, rough);
        return most;
    }

    public static void RoughBy(float windStrength, float[] roughBy)
    {
        for (int i = 0; i < 9; i++) roughBy[i] = SeaWaves.Higher(windStrength, 2.6f * (i - 4) * 0.25f);
    }

    public static float Rough(float[] roughBy, float stormThere, float stormHere)
    {
        float d = Mathf.Clamp((stormThere - stormHere) * 4f + 4f, 0f, 7.999f);
        int i = (int)d;
        return Mathf.Lerp(roughBy[i], roughBy[i + 1], d - i);
    }
}
