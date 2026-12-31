using System.Collections.Generic;
using UnityEngine;

// How an island's rocks look (B82): bare by their kind, stained as the made island's stone, and lichen over them, thickest high up and on a shore the weather comes over, thin in the lee and none in the splash, on the faces turned up and to the weather.
public static class RockWeathering
{
    public const float LichenEverywhere = 0.2f, LichenHighFrom = 0.45f, LichenHighFull = 0.75f, SplashTop = 1.2f, ShoreAbove = 2.5f, ShoreLooks = 40f, LeeRise = 4f, LeeTakes = 0.65f, WornRound = 0.8f;

    internal static Vector3[] FlatNormals(Vector3[] verts)
    {
        var normals = new Vector3[verts.Length];
        for (int k = 0; k + 2 < verts.Length; k += 3)
        {
            var nrm = Vector3.Cross(verts[k + 1] - verts[k], verts[k + 2] - verts[k]).normalized;
            normals[k] = normals[k + 1] = normals[k + 2] = nrm;
        }
        return normals;
    }

    internal static Vector4[] Looks(IslandPlan plan, List<IslandRocks.Rock> rocks, int count)
    {
        if (plan.made == null && !rocks.Exists(r => r.told != null)) return null;
        var looks = new Vector4[count];
        foreach (var r in rocks)
        {
            if (plan.made == null && r.told == null) continue;
            var c = (plan.made != null ? plan.made.Stone(r.kind) : GroundPalette.For(plan.kind).rock).linear;
            var look = new Vector4(c.r, c.g, c.b, 1f);
            for (int k = 0; k < r.count; k++) looks[r.first + k] = r.told == null ? look : RockCrag.Toned(look, r.told.tone[k]);
        }
        return looks;
    }

    internal static void Weathered(IslandPlan plan, IslandRocks.Made made, System.Func<Vector2, float> ground, float peak, Vector2 from)
    {
        made.lichen = new float[made.rocks.Count];
        made.bright = new float[made.rocks.Count];
        made.moss = new float[made.rocks.Count];
        for (int k = 0; k < made.rocks.Count; k++)
        {
            var r = made.rocks[k];
            var at = new Vector2(r.at.x, r.at.z);
            float h = ground(at);
            bool seaUpwind = from != Vector2.zero && (ground(at + from * (ShoreLooks / 3f)) < 0f || ground(at + from * (ShoreLooks * 2f / 3f)) < 0f || ground(at + from * ShoreLooks) < 0f);
            float shelter = from == Vector2.zero ? 0f : Mathf.Max(ground(at + from * 6f), ground(at + from * 14f)) - h;
            r.round = RockEdges.RoundTold(plan.made == null ? null : RockForm.WearOf(plan.made, r.kind), r.size.x, r.shape == RockShape.Round && !RockCrag.Is(r.kind, r.size));
            made.rocks[k] = r;
            made.lichen[k] = LichenOfPlace(h, peak, seaUpwind, shelter);
            made.moss[k] = RockKnown.MossOfPlace(h, seaUpwind, shelter, RockKnown.DampOf(plan.made, at));
            made.bright[k] = BrightOfPlace(h, peak, seaUpwind, IslandRocks.U(plan, k, 41));
        }
    }

    public static float LichenOfPlace(float h, float peak, bool seaUpwind, float shelter)
    {
        float high = peak > 0f ? Smooth(LichenHighFrom * peak, LichenHighFull * peak, h) : 0f;
        float shore = seaUpwind ? Smooth(SplashTop, ShoreAbove, h) : 0f;
        return Mathf.Lerp(LichenEverywhere, 1f, Mathf.Max(high, shore)) * (1f - LeeTakes * Smooth(0f, LeeRise, shelter)) * Smooth(SplashTop * 0.5f, SplashTop, h);
    }

    public static float BrightOfPlace(float h, float peak, bool seaUpwind, float u) => Mathf.Clamp01((seaUpwind ? 0.5f : 0.1f) + (peak > 0f ? 0.15f * Smooth(LichenHighFrom * peak, peak, h) : 0f) + (u - 0.5f) * 0.2f);

    public static float LichenOnFace(float place, Vector3 normal, Vector2 from) => place * Mathf.Clamp01(0.8f * normal.y + 0.6f * Vector2.Dot(new Vector2(normal.x, normal.z), from) + 0.1f);

    static float Smooth(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }

    internal static Vector3[] WornNormals(IslandRocks.Made made, Vector3[] faces)
    {
        var worn = new Vector3[faces.Length];
        var corners = new Dictionary<Vector3, Vector3>();
        foreach (var r in made.rocks)
        {
            corners.Clear();
            for (int k = r.first; k < r.first + r.count; k++)
            {
                corners.TryGetValue(made.verts[k], out var sum);
                corners[made.verts[k]] = sum + faces[k];
            }
            for (int k = r.first; k < r.first + r.count; k++) worn[k] = Vector3.Lerp(faces[k], corners[made.verts[k]].normalized, WornRound).normalized;
        }
        return worn;
    }

    internal static Vector4[] Lichens(IslandRocks.Made made, Vector2 from, System.Func<Vector2, float> ground)
    {
        var lichens = new Vector4[made.normals.Length];
        for (int i = 0; i < made.rocks.Count; i++)
        {
            var r = made.rocks[i];
            bool great = RockCrag.Is(r.kind, r.size);
            for (int k = 0; k < r.count; k++)
                lichens[r.first + k] = new Vector4(LichenOnFace(made.lichen[i], made.normals[r.first + k], from) * (great ? RockCrag.LichenIn(made.verts[r.first + k]) : 1f), made.bright[i], RockKnown.Told(r.shape, r.own, r.round), made.verts[r.first + k].y - ground(new Vector2(made.verts[r.first + k].x, made.verts[r.first + k].z)));
        }
        return lichens;
    }

    public const float BankFrom = 0.05f, BankShare = 0.07f, BankMost = 0.24f, BankSteep = 0.4f;

    internal static void Banked(IslandRocks.Made made, System.Func<Vector2, float> ground)
    {
        foreach (var r in made.rocks)
        {
            var at = new Vector2(r.at.x, r.at.z);
            float d = Mathf.Max(0.5f, r.size.x * 0.5f);
            var rise = new Vector2(ground(at + new Vector2(d, 0f)) - ground(at - new Vector2(d, 0f)), ground(at + new Vector2(0f, d)) - ground(at - new Vector2(0f, d))) / (2f * d);
            float high = Mathf.Min(BankMost, BankFrom + BankShare * r.size.y) * Mathf.Clamp01(rise.magnitude / BankSteep);
            if (r.told != null) for (int k = r.first; k < r.first + r.count; k++) made.lichens[k].w -= RockCrag.SoilRound;
            if (r.told != null) high *= RockCrag.SoilAbove;
            if (high < 0.01f) continue;
            var uphill = rise.normalized;
            for (int k = r.first; k < r.first + r.count; k++) made.lichens[k].w -= high * Mathf.Max(0f, Vector2.Dot((new Vector2(made.verts[k].x, made.verts[k].z) - at).normalized, uphill));
        }
    }

    internal static Color[] Colours(IslandPlan plan, IslandRocks.Made made, Vector3[] faces)
    {
        var colors = new Color[faces.Length];
        var edges = RockKnown.Edges(made, faces);
        for (int i = 0; i < made.rocks.Count; i++)
        {
            var r = made.rocks[i];
            float bare = r.kind == IslandRocks.Kind.Column || r.kind == IslandRocks.Kind.Block ? 0.97f : r.kind == IslandRocks.Kind.Outcrop ? 0.88f : r.kind == IslandRocks.Kind.Boulder ? 0.8f : r.kind == IslandRocks.Kind.Scree ? 0.92f : 0.82f;
            float dry = StandsInWater(plan, r) ? 0f : 1f;
            bool great = RockCrag.Is(r.kind, r.size);
            for (int k = r.first; k < r.first + r.count; k++)
            {
                float moss = RockKnown.MossAt(made.moss[i], made.normals[k], made.lichens[k].w, r.size.y);
                colors[k] = new Color(r.told != null ? Mathf.Max(0.55f * moss, RockCrag.MossTold(made.moss[i], r.told.moss[k - r.first])) : great ? Mathf.Max(moss, RockCrag.MossOnALedge(made.moss[i], made.normals[k])) : moss, bare, edges[k], dry);
            }
        }
        return colors;
    }

    static bool StandsInWater(IslandPlan plan, IslandRocks.Rock r)
    {
        if (plan.made is not ILeftByWater { Left: true } left) return false;
        float reach = r.size.x * 0.6f;
        for (int k = 0; k < 4; k++)
            if (left.InWater(new Vector2(r.at.x + (k == 0 ? reach : k == 1 ? -reach : 0f), r.at.z + (k == 2 ? reach : k == 3 ? -reach : 0f)))) return true;
        return false;
    }
}
