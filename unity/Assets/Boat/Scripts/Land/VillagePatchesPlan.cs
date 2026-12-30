using System.Collections.Generic;
using UnityEngine;

// The village's burnt buildings as plain sums (X18, R47, from VillagePatches): when a hut's thatch has burnt through, which of its wall's panels are charred, the char's faces on them and the scorch marks on the dock's patches, and whether any patch smokes; VillagePatches draws what these lay.
public static class VillagePatchesPlan
{
    public const float ThatchGoneAt = 0.5f, PanelCharredAt = 0.35f, CharOut = 0.12f, ScorchUp = 0.012f, ScorchedShare = 1.35f;

    public static float Drying(float sun, float wind) => PatchRules.Default.Drying(sun, wind);

    public static bool RoofGone(Patches set, Patches.Skin thatch) => thatch != null && set.CountOf(i => set.BurntShare(i) >= 1f, thatch) >= thatch.Count * ThatchGoneAt;

    public static int Scorches(Patches set)
    {
        int n = 0;
        for (int i = 0; i < set.Count; i++)
            if (set.Scorched(i) || set.Caught(i)) n += set.BurntShare(i) >= 1f ? 2 : 1;
        return n;
    }

    public static void Scorch(Patches set, List<Vector3> verts, List<Vector3> normals, List<Color> colours, List<Vector2> uvs, List<int> tris)
    {
        for (int i = 0; i < set.Count; i++)
        {
            if (!set.Scorched(i) && !set.Caught(i)) continue;
            bool through = set.BurntShare(i) >= 1f;
            uint h = (uint)(i * 2654435761u);
            float half = set.SizeOf(i) * 0.5f * (through ? 1.25f : ScorchedShare * (0.9f + 0.3f * ((h & 255) / 255f)));
            float turn = ((h >> 8) & 255) / 255f * 90f - 45f;
            var q = Quaternion.Euler(0f, turn, 0f);
            var at = set.PlaceOf(i) + Vector3.up * (ScorchUp + ((h >> 16) & 7) * 0.0005f);
            int o = verts.Count;
            verts.Add(at + q * new Vector3(-half, 0f, -half));
            verts.Add(at + q * new Vector3(half, 0f, -half));
            verts.Add(at + q * new Vector3(-half, 0f, half));
            verts.Add(at + q * new Vector3(half, 0f, half));
            var tint = through ? new Color(0.35f, 0.33f, 0.32f) : Color.white;
            for (int k = 0; k < 4; k++)
            {
                normals.Add(Vector3.up);
                colours.Add(tint);
            }
            uvs.Add(new Vector2(0f, 0f));
            uvs.Add(new Vector2(1f, 0f));
            uvs.Add(new Vector2(0f, 1f));
            uvs.Add(new Vector2(1f, 1f));
            tris.AddRange(new[] { o, o + 2, o + 1, o + 1, o + 2, o + 3 });
        }
    }

    public static int PanelOf(HutPlan.Hut h, Vector3 at, int panels)
    {
        var d = at - h.middle;
        float a = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
        float step = 360f / panels;
        int k = Mathf.RoundToInt(Mathf.DeltaAngle(h.doorTo, a) / step);
        return ((k % panels) + panels) % panels;
    }

    public static bool Char(bool[] charred, Patches.Skin wall, HutPlan.Hut hut, Patches set)
    {
        int n = charred.Length;
        var burnt = new int[n];
        var all = new int[n];
        for (int i = wall.first; i < wall.End; i++)
        {
            int k = PanelOf(hut, set.PlaceOf(i), n);
            all[k]++;
            if (set.BurntShare(i) >= 1f) burnt[k]++;
        }
        bool changed = false;
        for (int k = 0; k < n; k++)
        {
            if (charred[k] || all[k] == 0 || burnt[k] < all[k] * PanelCharredAt) continue;
            charred[k] = true;
            changed = true;
        }
        return changed;
    }

    public static void CharFaces(HutPlan.Hut h, bool[] charred, List<Vector3> verts, List<Vector3> normals, List<Color> colours, List<Vector2> uvs, List<int> tris)
    {
        int n = charred.Length;
        float step = 360f / n, half = step * 0.5f * Mathf.Deg2Rad;
        float chord = 2f * h.r * Mathf.Sin(half) + 0.02f, inset = h.r * Mathf.Cos(half) + CharOut;
        void Face(Vector3 a, Vector3 c, Vector3 d, Vector3 e, Vector3 normal)
        {
            int o = verts.Count;
            verts.Add(a);
            verts.Add(c);
            verts.Add(d);
            verts.Add(e);
            for (int q = 0; q < 4; q++)
            {
                normals.Add(normal);
                colours.Add(Color.white);
            }
            uvs.Add(new Vector2(0f, 0f));
            uvs.Add(new Vector2(1f, 0f));
            uvs.Add(new Vector2(0f, 1f));
            uvs.Add(new Vector2(1f, 1f));
            tris.AddRange(new[] { o, o + 1, o + 2, o + 1, o + 3, o + 2 });
        }
        for (int k = 0; k < n; k++)
        {
            if (!charred[k]) continue;
            var turn = Quaternion.Euler(0f, h.doorTo + k * step, 0f);
            var middle = h.middle + turn * Vector3.forward * inset;
            var across = turn * Vector3.right * (chord * 0.5f);
            var outward = turn * Vector3.forward;
            float from = k == 0 ? HutPlan.DoorHigh : 0f;
            var lo = Vector3.up * from;
            var hi = Vector3.up * h.wall;
            Face(middle - across + lo, middle + across + lo, middle - across + hi, middle + across + hi, outward);
            var back = middle - outward * (2f * CharOut);
            Face(back + across + lo, back - across + lo, back + across + hi, back - across + hi, -outward);
        }
    }

    public static bool AnySmoke(Patches set)
    {
        for (int i = 0; i < set.Count; i++)
            if (set.Smokes(i) || set.Steams(i)) return true;
        return false;
    }
}
