using System.Collections.Generic;
using UnityEngine;

// A rock at sea ready to be drawn (-sea-on-the-way), all plain arrays made on any thread: its broken skin (SeaRockBody by RockSkin) light in three finenesses (LightSkin), each corner with its way and its look (how much the birds have whitened it, its block's tone, what it is of, how open it lies), as the broken cliffs' corners are laid; the wind-bent bush of the one that has a bush; and its foot (SeaRockFoot).
public sealed class SeaRockMade
{
    public const int Levels = 3;
    public const byte Stone = 0, SoftBed = 90, Bark = 170, Leaf = 255;
    public const float DrawnUnder = -4.2f;
    const float Crease = 0.72f;
    static readonly float[] slack = { 0.018f, 0.09f, 0.3f };

    public readonly CliffPiece.Part[] levels = new CliffPiece.Part[Levels];
    public readonly SeaRockFoot foot;
    public readonly SeaRockForm form;
    public readonly SeaStone stone;
    public float top => foot.top;

    public float wide => foot.wide;

    readonly SeaRockBody body;
    readonly int seed;

    public SeaRockMade(SeaRockForm form, SeaStone stone, int seed, bool bush = true)
    {
        (this.form, this.stone, this.seed) = (form, stone, seed);
        body = new SeaRockBody(form, stone, seed);
        foot = new SeaRockFoot(body, seed);
        float step = Mathf.Lerp(0.2f, 0.32f, Mathf.Clamp01(top / 10f)), half = wide * 1.7f + 3f;
        var skin = new RockSkin(body).Made(new Vector3(-half, SeaRockForms.Foot - 0.6f, -half), new Vector3(half, top + 2.5f, half), step);
        var light = new LightSkin(skin.at.ToArray(), Rooted(skin.at, skin.tris));
        var root = body.shape.bush;
        if (body.shape.bushy) root.y = foot.TopAt(root.x, root.z) - 0.12f;
        for (int k = 0; k < Levels; k++)
        {
            light.Down(slack[k] * (k == 0 && body.shape.flare > 0f ? 1.35f : 1f) * (k == 0 ? 1f : Mathf.Lerp(0.55f, 1f, Mathf.Clamp01(top / 6f))));
            var (at, tris) = light.Now();
            var made = new Making();
            Rock(made, at, tris);
            if (body.shape.bushy && bush) SeaRockBush.Grow(seed, root, k, made.Put, made.tris);
            levels[k] = made.Done();
        }
    }

    static int[] Rooted(List<Vector3> at, List<int> tris)
    {
        var of = new int[at.Count];
        for (int i = 0; i < of.Length; i++) of[i] = i;
        int Root(int i)
        {
            while (of[i] != i) i = of[i] = of[of[i]];
            return i;
        }
        for (int t = 0; t < tris.Count; t += 3)
        {
            of[Root(tris[t + 1])] = Root(tris[t]);
            of[Root(tris[t + 2])] = Root(tris[t]);
        }
        var stands = new HashSet<int>();
        for (int i = 0; i < of.Length; i++)
            if (at[i].y < SeaRockForms.Foot + 1f) stands.Add(Root(i));
        var rooted = new List<int>(tris.Count);
        for (int t = 0; t < tris.Count; t += 3)
            if (stands.Contains(Root(tris[t]))) rooted.AddRange(new[] { tris[t], tris[t + 1], tris[t + 2] });
        return rooted.ToArray();
    }

    sealed class Making
    {
        public readonly List<CliffPiece.Corner> corners = new();
        public readonly List<int> tris = new();

        public int Put(Vector3 at, Vector3 way, byte white, byte tone, byte kind, float open)
        {
            corners.Add(new CliffPiece.Corner { at = at, way = CliffPiece.Packed(way), look = new Color32(white, tone, kind, (byte)(255f * Mathf.Clamp01(open))) });
            return corners.Count - 1;
        }

        public CliffPiece.Part Done() => new() { corners = corners.ToArray(), tris = tris.ToArray(), curtain = tris.Count };
    }

    void Rock(Making into, Vector3[] at, int[] tris)
    {
        var kept = new List<int>(tris.Length);
        for (int t = 0; t < tris.Length; t += 3)
            if (Mathf.Max(at[tris[t]].y, Mathf.Max(at[tris[t + 1]].y, at[tris[t + 2]].y)) > DrawnUnder) kept.AddRange(new[] { tris[t], tris[t + 1], tris[t + 2] });
        int faces = kept.Count / 3;
        var ways = new Vector3[faces];
        var tones = new byte[faces];
        var kinds = new byte[faces];
        var round = new List<int>[at.Length];
        for (int f = 0; f < faces; f++)
        {
            Vector3 a = at[kept[3 * f]], b = at[kept[3 * f + 1]], c = at[kept[3 * f + 2]];
            ways[f] = Vector3.Cross(b - a, c - a);
            var block = body.In((a + b + c) / 3f - ways[f].normalized * 0.08f);
            (tones[f], kinds[f]) = ((byte)(block.tone * 255f), block.soft ? SoftBed : Stone);
            for (int k = 0; k < 3; k++) (round[kept[3 * f + k]] ??= new List<int>(6)).Add(3 * f + k);
        }
        var place = new int[kept.Count];
        for (int v = 0; v < at.Length; v++)
            for (int i = 0; round[v] != null && i < round[v].Count; i++)
            {
                int c = round[v][i], f = c / 3;
                if (c < 0) continue;
                place[c] = into.corners.Count;
                var way = Joined(round[v], i, f, o => tones[o] == tones[f] && kinds[o] == kinds[f], ways, place);
                into.Put(at[v], way, (byte)(255f * White(at[v])), tones[f], kinds[f], Open(at[v], way));
            }
        foreach (int c in place) into.tris.Add(c);
    }

    static Vector3 Joined(List<int> mine, int first, int face, System.Func<int, bool> alike, Vector3[] ways, int[] place)
    {
        Vector3 way = ways[face], facing = way.normalized;
        for (int j = first + 1; j < mine.Count; j++)
        {
            int o = mine[j];
            if (o < 0 || !alike(o / 3) || Vector3.Dot(ways[o / 3].normalized, facing) < Crease) continue;
            way += ways[o / 3];
            place[o] = place[mine[first]];
            mine[j] = -1;
        }
        return way.sqrMagnitude > 0f ? way.normalized : Vector3.up;
    }

    float White(Vector3 p) => top < 1.6f ? 0f : Mathf.Clamp01((p.y / top - 0.3f) / 0.6f) * Mathf.Clamp01((p.y - 1.4f) / 1.2f);

    float Open(Vector3 p, Vector3 way)
    {
        float shut = 0f;
        for (int k = 0; k < 4; k++)
        {
            float t = 0.35f * Mathf.Pow(2f, k), sky = 0.5f + 0.5f * way.y;
            shut += (0.62f * Mathf.Clamp01(1f - body.Away(p + way * t) / t) + 0.38f * Mathf.Clamp01(1f - body.Away(p + (way * 0.4f + Vector3.up * 0.9f) * t) / t) * sky) * 0.3f;
        }
        return Mathf.Clamp01(1.05f - shut);
    }

    public static float From(int level, float top) => level == 0 ? 0f : level == 1 ? 45f + 5f * top : 130f + 12f * top;

    public static int LevelAt(float away, float top) => away < From(1, top) ? 0 : away < From(2, top) ? 1 : 2;
}
