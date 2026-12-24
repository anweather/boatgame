using UnityEngine;

// A driftwood log as a shape from numbers (#1709), a unit across and a unit long: a tapering, bent stem worn silver and brown, split along its grain by cracks that wander, its ends broken, with the stubs of its roots and of one bough. Plain arithmetic for the core.
public static class DriftwoodShape
{
    public const int Round = 9, Cracks = 3, Along = 9, Roots = 4;
    public static readonly Color Bleached = new(0.48f, 0.45f, 0.4f, 0f), Brown = new(0.3f, 0.23f, 0.155f, 0f), Crack = new(0.12f, 0.095f, 0.07f, 0f);

    public static ForestShapes.Shape Make()
    {
        var s = new ForestShapes.Shape();
        const int round = Round + 2 * Cracks;
        for (int j = 0; j <= Along; j++)
        {
            float t = j / (float)Along;
            for (int i = 0; i <= round; i++)
            {
                float turn = Turn(i % round, t, out bool crack) + (i == round ? 2f * Mathf.PI : 0f);
                float grain = Seeded.Short(251, i % round), patch = Seeded.Short(252, i % round / 3 * 31 + j / 2);
                var way = new Vector3(Mathf.Cos(turn), Mathf.Sin(turn), 0f);
                float r = Thick(t) * (1f + 0.05f * Mathf.Sin(3f * turn + 5f * t));
                float ragged = j == 0 ? -0.05f * grain : j == Along ? 0.03f * grain : 0f;
                s.verts.Add(Middle(t) + way * r + Vector3.forward * ragged);
                s.normals.Add(way);
                var wood = Color.Lerp(Bleached, Brown, 0.55f * grain * grain + 0.45f * patch * patch) * Mathf.Lerp(0.5f, 0.95f, Seeded.Short(253, i % round));
                s.colors.Add(crack ? Crack : Color.Lerp(wood, Brown * 0.6f, 0.75f * Mathf.Clamp01(-way.y)));
            }
        }
        for (int j = 0; j < Along; j++)
            for (int i = 0; i < round; i++)
            {
                int a = j * (round + 1) + i, b = a + 1, c = a + round + 1, d = c + 1;
                s.tris.AddRange(new[] { a, b, d, a, d, c });
            }
        End(s, 0, round, Middle(0f) + Vector3.forward * 0.03f, Vector3.back);
        End(s, Along * (round + 1), round, Middle(1f) - Vector3.forward * 0.02f, Vector3.forward);
        for (int k = 0; k < Roots; k++)
        {
            float turn = 0.5f + k * 1.7f, back = -0.05f - 0.05f * Seeded.Short(254, k);
            var way = new Vector3(Mathf.Cos(turn), Mathf.Sin(turn), 0f);
            Snag(s, Middle(0.05f) + way * 0.2f, Middle(0f) + way * Mathf.Lerp(0.5f, 0.62f, Seeded.Short(255, k)) + Vector3.forward * back, 0.17f);
        }
        Snag(s, Middle(0.62f) + Vector3.up * 0.2f, Middle(0.74f) + new Vector3(0.35f, 0.62f, 0f), 0.11f);
        for (int i = 0; i < s.verts.Count; i++) s.sway.Add(Vector4.zero);
        return s;
    }

    static float Thick(float t) => Mathf.Lerp(0.46f, 0.27f, t) * (1f + 0.22f * Mathf.Exp(-t * 14f));

    static Vector3 Middle(float t) => new(0.13f * Mathf.Sin(t * 3.4f + 0.4f) - 0.06f, 0.46f + 0.07f * Mathf.Sin(t * 5f), t - 0.5f);

    static float Turn(int i, float t, out bool crack)
    {
        const int run = Round / Cracks, group = run + 2;
        int lane = i / group, on = i % group;
        crack = on == 1;
        float wander = 0.16f * Mathf.Sin(t * 7f + lane * 2.1f), slot = 0.075f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(t * 1.25f - 0.12f * lane)) + 0.06f;
        float from = lane * 2f * Mathf.PI / Cracks + 0.35f + wander;
        return on < 3 ? from + (on - 1) * slot : from + 2f * Mathf.PI / Cracks * (on - 2) / run;
    }

    static void End(ForestShapes.Shape s, int ring, int round, Vector3 middle, Vector3 way)
    {
        for (int i = 0; i < round; i++)
        {
            var p0 = s.verts[ring + i];
            var p1 = s.verts[ring + i + 1];
            var wood = Color.Lerp(Brown, Crack, 0.6f * Seeded.Short(256, i));
            if (way.z < 0f) s.Quad(middle, p1, p0, middle, way, wood);
            else s.Quad(middle, p0, p1, middle, way, wood);
        }
    }

    static void Snag(ForestShapes.Shape s, Vector3 from, Vector3 to, float thick)
    {
        const int sides = 5;
        var up = (to - from).normalized;
        var a = Vector3.Cross(up, Vector3.forward).normalized;
        var b = Vector3.Cross(up, a);
        int first = s.verts.Count;
        for (int i = 0; i <= sides; i++)
        {
            float turn = 2f * Mathf.PI * (i % sides) / sides;
            var way = a * Mathf.Cos(turn) + b * Mathf.Sin(turn);
            for (int e = 0; e < 2; e++)
            {
                s.verts.Add((e == 0 ? from : to) + way * (e == 0 ? thick : thick * 0.3f));
                s.normals.Add(way);
                s.colors.Add(Color.Lerp(Brown, Bleached, e == 0 ? 0.35f : 0.9f));
            }
        }
        for (int i = 0; i < sides; i++)
        {
            int k = first + i * 2;
            s.tris.AddRange(new[] { k, k + 3, k + 1, k, k + 2, k + 3 });
        }
        int tip = s.verts.Count;
        s.verts.Add(to + up * thick * 0.25f);
        s.normals.Add(up);
        s.colors.Add(Bleached);
        for (int i = 0; i < sides; i++) s.tris.AddRange(new[] { first + i * 2 + 1, first + i * 2 + 3, tip });
    }
}
