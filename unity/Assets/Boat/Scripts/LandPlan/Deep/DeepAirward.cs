// How far every place in the water of the city under the sea is from air one can breathe, by swimming (brief 344): the sea's face, the bells in the rock and the hung ones, spread outward through all water a body fits in; half metres in a byte, on the grid of the water's light, so that whoever goes downhill in it is led to air.
using System.Collections.Generic;
using UnityEngine;

public static class DeepAirward
{
    sealed class Nearest
    {
        readonly List<(int i, float d)> all = new();

        public void Add(int i, float d)
        {
            int at = all.Count;
            all.Add((i, d));
            while (at > 0 && all[(at - 1) / 2].d > d)
            {
                all[at] = all[(at - 1) / 2];
                at = (at - 1) / 2;
            }
            all[at] = (i, d);
        }

        public bool Take(out int i, out float d)
        {
            (i, d) = all.Count > 0 ? all[0] : (0, 0f);
            if (all.Count == 0) return false;
            var last = all[^1];
            all.RemoveAt(all.Count - 1);
            int at = 0;
            while (at * 2 + 1 < all.Count)
            {
                int c = at * 2 + 1;
                if (c + 1 < all.Count && all[c + 1].d < all[c].d) c++;
                if (all[c].d >= last.d) break;
                all[at] = all[c];
                at = c;
            }
            if (all.Count > 0) all[at] = last;
            return true;
        }
    }

    static bool Fits(DeepField field, Vector3 from, Vector3 way, float most)
    {
        for (float t = 0f; t < most;)
        {
            float d = field.Off(from + way * t);
            if (d < 0.3f) return false;
            t += Mathf.Clamp((d - 0.25f) * 0.8f, 0.1f, 0.4f);
        }
        return true;
    }

    public static byte[] Of(DeepField field, Vector3Int32 n, float cell, out float most)
    {
        var far = new float[n.x * n.y * n.z];
        System.Array.Fill(far, 1e6f);
        var next = new Nearest();
        Vector3 At(int i) => DeepRock.Lo + new Vector3(i % n.x + 0.5f, i / n.x % n.y + 0.5f, i / n.x / n.y + 0.5f) * cell;
        void Reach(int i, float d)
        {
            if (d >= far[i]) return;
            far[i] = d;
            next.Add(i, d);
        }
        var bells = new List<Vector3>();
        foreach (bool upper in new[] { true, false }) bells.Add(DeepRock.BellAt(upper));
        foreach (var (at, _) in field.town.hung) bells.Add(at);
        for (int i = 0; i < far.Length; i++)
        {
            var p = At(i);
            if (p.y > -cell && field.Rock(p) > 0.4f) Reach(i, -p.y);
            foreach (var b in bells) if ((b + Vector3.down * 0.9f - p).magnitude < cell && field.Off(p) > 0.3f) Reach(i, (b - p).magnitude);
        }
        most = 0f;
        while (next.Take(out int i, out float d))
        {
            if (d > far[i]) continue;
            most = Mathf.Max(most, d);
            var p = At(i);
            for (int c = 0; c < 27; c++)
            {
                int x = i % n.x + c % 3 - 1, y = i / n.x % n.y + c / 3 % 3 - 1, z = i / n.x / n.y + c / 9 - 1;
                if (c == 13 || x < 0 || y < 0 || z < 0 || x >= n.x || y >= n.y || z >= n.z) continue;
                int o = (z * n.y + y) * n.x + x;
                var q = At(o);
                float m = (q - p).magnitude;
                if (d + m < far[o] && field.Off(q) > 0.4f && Fits(field, p, (q - p) / m, m)) Reach(o, d + m);
            }
        }
        var told = new byte[far.Length];
        for (int i = 0; i < far.Length; i++) told[i] = (byte)Mathf.Min(255, Mathf.RoundToInt(far[i] * 2f));
        return told;
    }
}
