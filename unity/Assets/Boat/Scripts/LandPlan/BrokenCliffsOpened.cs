// The squares an island's broken cliffs are drawn in, opened as far as the rock is truly cut (#1770, -old-land): they are chosen before the rock is, by how far a cut should reach, and where it reaches farther the bank under the last square's edge lay in a square nobody opened, so one looked in under the turf to the sea. At a cliff's foot it is the other way about: there no rock lies under the last square's far edge, so the rock is held up to the ground along that edge (Rims) and nothing is opened. Elsewhere, from the open squares outward, each beside one that has air under its ground is opened too, until none has.
using System.Collections.Generic;
using UnityEngine;

public sealed partial class BrokenCliffs
{
    const int Looks = 4;
    const float TurfDeep = 0.25f, LooksDown = 1.6f;

    const float FootLooks = 22f, FootUnder = 4f, FootOver = 2f;

    readonly List<int> opened = new();
    RareGrid rim;

    float[] Rims(bool onlyAtAFoot)
    {
        int q = n - 1;
        var all = new float[n * n];
        LowWork.For(1, q - 1, j =>
        {
            for (int i = 1; i < q; i++)
            {
                int k = j * q + i, some = (hole[k] ? 1 : 0) + (hole[k - 1] ? 1 : 0) + (hole[k - q] ? 1 : 0) + (hole[k - q - 1] ? 1 : 0);
                if (some > 0 && some < 4 && (!onlyAtAFoot || AtAFoot(i, j))) all[j * n + i] = 1f;
            }
        });
        return all;
    }

    bool AtAFoot(int i, int j)
    {
        int round = Mathf.CeilToInt(FootLooks / step);
        float here = heights[j * n + i], over = 0f, below = 0f;
        for (int b = Mathf.Max(0, j - round); b <= Mathf.Min(n - 1, j + round); b++)
            for (int a = Mathf.Max(0, i - round); a <= Mathf.Min(n - 1, i + round); a++)
            {
                float off = heights[b * n + a] - here;
                over = Mathf.Max(over, off);
                below = Mathf.Max(below, -off);
            }
        return over > FootUnder && over > FootOver * below;
    }

    internal float Rim(float x, float z) => rim == null ? 0f : Read(rim, x, z);

    void Open(int[] squares)
    {
        foreach (int k in squares)
        {
            if (hole[k]) continue;
            hole[k] = true;
            holes++;
        }
        ForgetLowest();
    }

    void OpenWhereCut()
    {
        int q = n - 1, had = opened.Count;
        var asked = new bool[q * q];
        var line = new List<int>();
        for (int k = 0; k < hole.Length; k++)
            if (hole[k]) Beside(k);
        while (line.Count > 0)
        {
            var these = line.ToArray();
            var cut = new bool[these.Length];
            LowWork.For(0, these.Length, k => cut[k] = Cut(these[k] % q, these[k] / q));
            line.Clear();
            for (int k = 0; k < these.Length; k++)
            {
                if (!cut[k]) continue;
                opened.Add(these[k]);
                Beside(these[k]);
            }
        }
        Open(opened.GetRange(had, opened.Count - had).ToArray());

        void Beside(int k)
        {
            int i = k % q, j = k / q;
            if (i > 1) Ask(k - 1);
            if (i < q - 2) Ask(k + 1);
            if (j > 1) Ask(k - q);
            if (j < q - 2) Ask(k + q);
        }

        void Ask(int k)
        {
            if (hole[k] || asked[k]) return;
            asked[k] = true;
            line.Add(k);
        }
    }

    bool Cut(int i, int j)
    {
        var seen = new Seen();
        for (int k = 0; k < Looks * Looks; k++)
        {
            float x = (i + k % Looks / (Looks - 1f)) * step - half, z = (j + k / Looks / (Looks - 1f)) * step - half, ground = Drawn(x, z);
            for (float down = TurfDeep; down < CutsTo; down += LooksDown)
                if (At(new Vector3(x, ground - down, z), seen, out _) == RockSide.Air) return true;
        }
        return false;
    }

    const float Within = 0.2f;

    void OpenWhereFallen()
    {
        var line = new List<int>();
        for (int k = 0; k < hole.Length; k++)
            if (hole[k]) line.Add(k);
        while (line.Count > 0)
        {
            var these = line.ToArray();
            var beside = new List<int>[these.Length];
            LowWork.For(0, these.Length, k => beside[k] = Lower(these[k] % (n - 1), these[k] / (n - 1)));
            line.Clear();
            foreach (var some in beside) line.AddRange(some.FindAll(Opens));
        }
        ForgetLowest();
    }

    bool Opens(int square)
    {
        if (hole[square]) return false;
        hole[square] = true;
        holes++;
        opened.Add(square);
        return true;
    }

    List<int> Lower(int i, int j)
    {
        int q = n - 1;
        var found = new List<int>();
        for (int e = 0; e < 4; e++)
        {
            int a = e == 0 ? 1 : e == 1 ? -1 : 0, b = e == 2 ? 1 : e == 3 ? -1 : 0, x = i + a, z = j + b;
            if (x >= 1 && z >= 1 && x <= q - 2 && z <= q - 2 && !hole[z * q + x] && LowerAt(i, j, a, b)) found.Add(z * q + x);
        }
        return found;
    }

    bool LowerAt(int i, int j, int a, int b)
    {
        var seen = new Seen();
        for (int k = 0; k < Looks; k++)
        {
            float along = (k + 0.5f) / Looks * step, x = i * step - half + (a > 0 ? step - Within : a < 0 ? Within : along), z = j * step - half + (b > 0 ? step - Within : b < 0 ? Within : along);
            if (Top(x, z, seen) <= Drawn(x, z) - TurfDeep || LetGo(x, z, seen)) return true;
        }
        return false;
    }

    const float LetGoStep = 2f;

    bool LetGo(float x, float z, Seen seen)
    {
        var hold = Hold(CliffKey.CellOf(CliffKey.Feet));
        int gx = Mathf.RoundToInt(x / hold.cell), gz = Mathf.RoundToInt(z / hold.cell);
        float ground = Drawn(x, z);
        for (float down = 1f; down < CutsTo; down += LetGoStep)
            if (hold.Gone(gx, Mathf.RoundToInt((ground - down) / hold.cell), gz, seen.Broadly)) return true;
        return false;
    }
}
