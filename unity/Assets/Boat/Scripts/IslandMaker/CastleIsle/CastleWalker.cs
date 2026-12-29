using System;

// Feet on the castle island (#1823), the same for the page and the tests: a body `High` tall and `Round` wide that stands on the ground or on whatever firm thing (CastleSolid, nine numbers each) is under its feet, steps up `Knee` at most, is stopped by what stands before it and slides along it, and falls when nothing holds it. Metres: x east, z north.
public sealed class CastleWalker
{
    public const float High = 1.72f, Round = 0.26f, Knee = 0.42f, Steepest = 1.35f, Cell = 4f;
    const int Wide = 897, Half = 448, Cells = 226, Each = 9;
    readonly float[] ground, solids;
    readonly int[] first, listed;
    public float x, y, z, falls;
    public int stopped = -1;

    public CastleWalker(float[] ground, float[] solids)
    {
        this.ground = ground;
        this.solids = solids;
        int many = solids.Length / Each;
        first = new int[Cells * Cells + 1];
        for (int turn = 0; turn < 2; turn++)
        {
            if (turn == 1)
            {
                for (int c = 0; c < Cells * Cells; c++) first[c + 1] += first[c];
                listed = new int[first[Cells * Cells]];
            }
            for (int s = 0; s < many; s++)
            {
                float a = solids[s * Each], b = solids[s * Each + 1], u = solids[s * Each + 2], v = solids[s * Each + 3], cos = Math.Abs(solids[s * Each + 4]), sin = Math.Abs(solids[s * Each + 5]), across = u * cos + v * sin + 0.4f, along = u * sin + v * cos + 0.4f;
                int i0 = At(a - across), i1 = At(a + across), j0 = At(b - along), j1 = At(b + along);
                for (int j = j0; j <= j1; j++)
                    for (int i = i0; i <= i1; i++)
                    {
                        int c = j * Cells + i;
                        if (turn == 0) first[c + 1]++;
                        else listed[--first[c + 1]] = s;
                    }
            }
        }
        for (int c = 0; c < Cells * Cells; c++) first[c] = first[c + 1];
        first[Cells * Cells] = listed.Length;
    }

    static int At(float v) => Math.Max(0, Math.Min(Cells - 1, (int)Math.Floor((v + Half) / Cell)));

    public float Ground(float px, float pz)
    {
        float a = Math.Max(0f, Math.Min(Wide - 1.001f, px + Half)), b = Math.Max(0f, Math.Min(Wide - 1.001f, pz + Half));
        int i = (int)Math.Floor(a), j = (int)Math.Floor(b), c = j * Wide + i;
        a -= i;
        b -= j;
        return (ground[c] * (1f - a) + ground[c + 1] * a) * (1f - b) + (ground[c + Wide] * (1f - a) + ground[c + Wide + 1] * a) * b;
    }

    public float Under(float px, float pz, float feet)
    {
        float best = Ground(px, pz);
        int c = At(pz) * Cells + At(px);
        for (int k = first[c]; k < first[c + 1]; k++)
        {
            float top = Top(listed[k], px, pz, 0.12f);
            if (top > best && top <= feet + Knee) best = top;
        }
        return best;
    }

    float Top(int s, float px, float pz, float round)
    {
        int o = s * Each;
        float dx = px - solids[o], dz = pz - solids[o + 1], u = dx * solids[o + 4] + dz * solids[o + 5], v = dz * solids[o + 4] - dx * solids[o + 5], halfU = solids[o + 2], halfV = solids[o + 3];
        if (Math.Abs(u) > halfU + round || Math.Abs(v) > halfV + round) return -1000f;
        return solids[o + 7] + (solids[o + 8] == 0f ? 0f : solids[o + 8] * Math.Max(0f, Math.Min(1f, (u + halfU) / (2f * halfU))));
    }

    public int Stops(float px, float pz, float feet)
    {
        int c = At(pz) * Cells + At(px);
        for (int k = first[c]; k < first[c + 1]; k++)
        {
            int s = listed[k];
            float top = Top(s, px, pz, Round);
            if (top > feet + Knee && solids[s * Each + 6] + (solids[s * Each + 8] == 0f ? 0f : top - solids[s * Each + 7]) < feet + High) return s;
        }
        return -1;
    }

    bool Goes(float px, float pz)
    {
        stopped = Stops(px, pz, y);
        if (stopped >= 0) return false;
        float up = Under(px, pz, y) - y;
        if (up > Knee) return false;
        float l = (float)Math.Sqrt((px - x) * (px - x) + (pz - z) * (pz - z)), here = Ground(x, z);
        if (l > 0f && y < here + 0.05f && (Ground(px, pz) - here) / l > Steepest) return false;
        x = px;
        z = pz;
        return true;
    }

    public void Put(float px, float py, float pz)
    {
        x = px;
        y = py;
        z = pz;
        falls = 0f;
    }

    public void Step(float east, float north, float seconds)
    {
        float far = (float)Math.Sqrt(east * east + north * north) * seconds;
        int parts = Math.Max(1, (int)Math.Ceiling(far / 0.09f));
        for (int k = 0; k < parts; k++)
        {
            float dx = east * seconds / parts, dz = north * seconds / parts;
            if (far > 0f && !Goes(x + dx, z + dz) && !Goes(x + dx, z)) Goes(x, z + dz);
            float under = Under(x, z, y), t = seconds / parts;
            if (y > under + 0.02f && y - under > Knee)
            {
                falls += 9.8f * t;
                y = Math.Max(under, y - falls * t);
            }
            else
            {
                falls = 0f;
                y += (under - y) * Math.Min(1f, t * 14f);
            }
        }
    }
}
