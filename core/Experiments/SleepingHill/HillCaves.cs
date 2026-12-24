using System.Linq;
using UnityEngine;

// What of the greatest hill's caves an eye outside can see (brief 407), as the game has it: the ground left out where HillsHanded opens it, the two ways' own rock near the eye (WaysMade), the river's cove full to its bar, and through the hole in the roof the hall's own chimney, going dark, with the town's lamps at its foot. The lamps are plain sparks; the game lays the town's own light.
public sealed partial class HillDrawn
{
    const float Rock = 5f, Spark = 8f, RockNear = 95f, HoleNear = 90f;

    GroundOpening[] openings;

    GroundOpening[] Openings => openings ??= hill.cape == null ? System.Array.Empty<GroundOpening>() : HillsHanded.OpeningsOf(hill).ToArray();

    bool Opens(Vector2 p, float high) => Openings.Any(o => Mathf.Abs(p.x - Snapped(o.at).x) < Laid(o) && Mathf.Abs(p.y - Snapped(o.at).y) < Laid(o));

    const float PatchGrid = 1.2f;

    static Vector2 Snapped(Vector2 p) => new(Mathf.Round(p.x / PatchGrid) * PatchGrid, Mathf.Round(p.y / PatchGrid) * PatchGrid);

    static float Laid(GroundOpening o) => Mathf.Ceil(o.reach / PatchGrid) * PatchGrid;

    void Patches()
    {
        foreach (var o in Openings)
        {
            if ((flat - o.at).magnitude > 700f) continue;
            var middle = Snapped(o.at);
            float half = Laid(o) + PatchGrid;
            int n = Mathf.RoundToInt(half * 2f / PatchGrid) + 1;
            var heights = new float[n * n];
            for (int k = 0; k < heights.Length; k++) heights[k] = Drawn(middle + new Vector2(k % n, k / n) * PatchGrid - Vector2.one * half, PatchGrid) - 0.03f;
            var here = new GroundOpening { name = o.name, reach = Laid(o) - 0.01f, fine = o.fine, height = p => Drawn(p + middle, PatchGrid) - 0.03f, air = p => o.air(p + new Vector3(middle.x, 0f, middle.y)) };
            var patch = GroundPatch.Of(here, heights, n, PatchGrid, half);
            int first = vertices.Count / 8;
            for (int k = 0; k < patch.verts.Length; k++) Vertex(patch.verts[k] + new Vector3(middle.x, 0f, middle.y), patch.normals[k], 0f, Ground);
            foreach (int t in patch.tris) triangles.Add((uint)(first + t));
        }
    }

    bool Bare(Vector2 p, float within)
    {
        if (hill.cape == null) return false;
        var w = HillCape.InWays(p);
        if (w.x < -58f && w.x > HillCape.BarX - 60f && Mathf.Abs(w.y - HillCape.CoveZ) < HillCape.CoveWide + within) return true;
        return Openings.Any(o => (p - o.at).magnitude < o.reach * 0.8f + within * (o.name == "the hole in the roof" ? 2.2f : 0.5f));
    }

    static Vector3 OnIsland(Vector3 hall) => new(hall.x + HillCape.Hall.x, hall.y, hall.z + HillCape.Hall.y);

    void Caves()
    {
        if (hill.cape == null || (flat - HillCape.Hall).magnitude > 1400f) return;
        var here = new Vector3(flat.x - HillCape.Hall.x, eye.y, flat.y - HillCape.Hall.y);
        var ways = HollowWays.ToWays(here);
        CoveWater();
        Patches();
        if ((new Vector2(here.x, here.z) - new Vector2(HollowPlan.Cove.x, HollowPlan.Cove.z)).magnitude < 260f) Gate();
        if (ways.x < 60f && ways.y < 60f)
            foreach (var piece in new WaysMade(HillsHanded.Ways, p => (p - ways).magnitude < RockNear && p.x < 20f).pieces)
                foreach (var part in new[] { piece.near, piece.bed })
                {
                    int first = vertices.Count / 8;
                    for (int k = 0; k < part.at.Length; k++)
                    {
                        var at = part.at[k] + piece.foot;
                        float deep = HollowWays.ToWays(at) is var w && w.z > -30f ? w.x + 12f : w.x + 66f;
                        Vertex(OnIsland(at), part.way.Length > 0 ? part.way[k] : Vector3.up, deep > 0f ? Packed(new Color(0.3f, 0.28f, 0.24f) * Mathf.Exp(-deep / 5f)) : 0f, deep > 0f ? Plain : Rock);
                    }
                    foreach (int t in part.tris) triangles.Add((uint)(first + t));
                }
        if ((flat - HillCape.Pins[0].at).magnitude < HoleNear) Chimney();
    }

    void CoveWater()
    {
        const float Step = 6f;
        for (float x = HillCape.BarX - 6f; x < -50f; x += Step)
            for (float z = HillCape.CoveZ - 54f; z < HillCape.CoveZ + 54f; z += Step)
            {
                int first = vertices.Count / 8;
                foreach (var (a, b) in new[] { (0f, 0f), (Step, 0f), (0f, Step), (Step, Step) })
                {
                    var p = HillCape.OnIsland(x + a, z + b);
                    Vertex(new Vector3(p.x, HillCape.CoveLevel, p.y), Vector3.up, 0f, Water);
                }
                Face(first, first + 2, first + 1);
                Face(first + 1, first + 2, first + 3);
            }
    }

    static float[] Lines(float from, float to, float step) => Enumerable.Range(0, Mathf.CeilToInt((to - from) / step) + 1).Select(k => from + k * step).ToArray();

    bool Gone(Vector3 p) => HollowSeaward.Gone(p, (x, z) => hill.Height(HillCape.Hall + new Vector2(x, z)));

    void Gate()
    {
        var skin = HollowSkin.Made(solid, Lines(108f, 172f, 0.7f), Lines(-7f, 42f, 0.7f), Lines(-196f, -96f, 0.7f));
        int first = vertices.Count / 8;
        foreach (var p in skin.at) Vertex(OnIsland(p), solid.Out(p), 0f, Rock);
        for (int t = 0; t < skin.tris.Count; t += 3)
        {
            var middle = (skin.at[skin.tris[t]] + skin.at[skin.tris[t + 1]] + skin.at[skin.tris[t + 2]]) / 3f;
            if (Gone(middle)) continue;
            for (int c = 0; c < 3; c++) triangles.Add((uint)(first + skin.tris[t + c]));
        }
    }

    void Chimney()
    {
        void Skin(HollowSkin skin, System.Func<Vector3, Color> tone)
        {
            int first = vertices.Count / 8;
            var way = skin.at.AsParallel().AsOrdered().Select(p => solid.Out(p)).ToArray();
            var tint = skin.at.AsParallel().AsOrdered().Select(tone).ToArray();
            for (int k = 0; k < way.Length; k++) Vertex(OnIsland(skin.at[k]), way[k], Packed(tint[k]), Plain);
            for (int t = 0; t < skin.tris.Count; t += 3)
            {
                if (Gone((skin.at[skin.tris[t]] + skin.at[skin.tris[t + 1]] + skin.at[skin.tris[t + 2]]) / 3f)) continue;
                for (int c = 0; c < 3; c++) triangles.Add((uint)(first + skin.tris[t + c]));
            }
        }
        var lamps = new System.Collections.Generic.List<Vector3>();
        foreach (var way in HollowPlan.Ways)
            for (int k = 1; k < way.at.Length; k++)
            {
                var step = way.at[k] - way.at[k - 1];
                int many = Mathf.Max(1, Mathf.RoundToInt(step.magnitude / 9f));
                for (int n = 0; n < many; n++) lamps.Add(way.at[k - 1] + step * ((n + 0.5f) / many) + Vector3.up * 2.4f);
            }
        Color Lit(Vector3 p)
        {
            float sum = 0f;
            foreach (var at in lamps) sum += 1f / (1f + (at - p).sqrMagnitude / 7f);
            return new Color(1f, 0.52f, 0.2f) * Mathf.Min(1f, 0.55f * sum);
        }
        Skin(HollowSkin.Made(solid, Lines(-22f, 38f, 1.2f), Lines(74f, 151f, 1f), Lines(-122f, -50f, 1.2f)), p => new Color(0.2f, 0.186f, 0.165f) * Mathf.Clamp01(Mathf.Exp((p.y - 146f) / 17f)));
        Skin(HollowSkin.Made(solid, Lines(-90f, 110f, 3f), Lines(-1f, 32f, 1.5f), Lines(-100f, 100f, 3f)), Lit);
        foreach (var at in lamps) Lamp(at);
    }

    readonly HollowSolid solid = new();

    void Lamp(Vector3 at)
    {
        const float Wide = 0.8f;
        int first = vertices.Count / 8;
        foreach (var d in new[] { Vector3.right, Vector3.up, Vector3.forward, -Vector3.right, -Vector3.up, -Vector3.forward }) Vertex(OnIsland(at + d * Wide), d, 0.1f, Spark);
        foreach (var (a, b, c) in new[] { (0, 1, 2), (2, 1, 3), (3, 1, 5), (5, 1, 0), (2, 4, 0), (3, 4, 2), (5, 4, 3), (0, 4, 5) }) Face(first + a, first + b, first + c);
    }
}
