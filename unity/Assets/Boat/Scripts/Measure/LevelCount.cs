using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using UnityEngine;

// What a camera draws of a place at a distance (lod-r1): a camera stood the distance off the place's middle (at eye height near, higher far off, looking at it), and every renderer under the given roots counted that its distance level (LODGroup, as Unity picks one by the share of the screen it fills) keeps and the camera's view holds: its triangles, its draws (one a submesh) and its materials, by the part each renderer is (its name's say: houses, thatch, insides, plants ...); as before, every level group's nearest level kept at every distance and the whole set drawn if any of it is in view, as one mesh a look over the village drew before the levels, its draws then a look each (its materials).
public static class LevelCount
{
    public static readonly float[] Distances = { 3f, 15f, 60f, 250f, 1000f };
    public const float Fov = 60f, Aspect = 16f / 9f, Far = 4000f, EyeHigh = 1.7f, Above = 0.25f;

    public struct Tally
    {
        public long triangles;
        public int draws;
        public HashSet<Material> materials;
    }

    public static Vector3 Eye(Vector3 middle, Vector3 away, float metres) => middle + away.normalized * metres + Vector3.up * (metres <= 15f ? EyeHigh : metres * Above);

    public static Dictionary<string, Tally> Count(Vector3 middle, Vector3 away, float metres, IEnumerable<Renderer> renderers, Func<Renderer, string> part, bool asBefore = false)
    {
        var eye = Eye(middle, away, metres);
        var look = Matrix4x4.Perspective(Fov, Aspect, 0.1f, Far) * Matrix4x4.TRS(eye, Quaternion.LookRotation(middle - eye), new Vector3(1f, 1f, -1f)).inverse;
        var planes = GeometryUtility.CalculateFrustumPlanes(look);
        var kept = asBefore ? Nearest(renderers) : Kept(eye, renderers);
        var whole = new Bounds();
        bool any = false;
        foreach (var r in renderers)
        {
            if (r == null) continue;
            if (any) whole.Encapsulate(r.bounds);
            else whole = r.bounds;
            any = true;
        }
        bool wholeSeen = any && GeometryUtility.TestPlanesAABB(planes, whole);
        var tally = new Dictionary<string, Tally>();
        foreach (var r in renderers)
        {
            if (r == null || !r.enabled || !r.gameObject.activeInHierarchy || !kept.Contains(r)) continue;
            if (asBefore ? !wholeSeen : !GeometryUtility.TestPlanesAABB(planes, r.bounds)) continue;
            var filter = r.GetComponent<MeshFilter>();
            var mesh = r is SkinnedMeshRenderer s ? s.sharedMesh : filter != null ? filter.sharedMesh : null;
            if (mesh == null) continue;
            string name = part(r);
            if (!tally.TryGetValue(name, out var t)) t = new Tally { materials = new HashSet<Material>() };
            for (int i = 0; i < mesh.subMeshCount; i++) t.triangles += mesh.GetIndexCount(i) / 3;
            t.draws += mesh.subMeshCount;
            foreach (var m in r.sharedMaterials) if (m != null) t.materials.Add(m);
            tally[name] = t;
        }
        return tally;
    }

    static HashSet<Renderer> Nearest(IEnumerable<Renderer> renderers)
    {
        var kept = new HashSet<Renderer>(renderers);
        var groups = new HashSet<LODGroup>();
        foreach (var r in renderers) if (r != null && r.GetComponentInParent<LODGroup>() is { } g) groups.Add(g);
        foreach (var g in groups)
        {
            var lods = g.GetLODs();
            Keep(kept, lods, 0);
        }
        return kept;
    }

    static void Keep(HashSet<Renderer> kept, LOD[] lods, int at)
    {
        var chosen = new HashSet<Renderer>();
        if (at < lods.Length) foreach (var r in lods[at].renderers) if (r != null) chosen.Add(r);
        foreach (var l in lods)
            foreach (var r in l.renderers)
                if (r != null && !chosen.Contains(r)) kept.Remove(r);
    }

    static HashSet<Renderer> Kept(Vector3 eye, IEnumerable<Renderer> renderers)
    {
        var kept = new HashSet<Renderer>(renderers);
        var groups = new HashSet<LODGroup>();
        foreach (var r in renderers) if (r != null && r.GetComponentInParent<LODGroup>() is { } g) groups.Add(g);
        float half = Mathf.Tan(Fov * 0.5f * Mathf.Deg2Rad);
        foreach (var g in groups)
        {
            var lods = g.GetLODs();
            var t = g.transform;
            float scale = Mathf.Max(Mathf.Abs(t.lossyScale.x), Mathf.Max(Mathf.Abs(t.lossyScale.y), Mathf.Abs(t.lossyScale.z)));
            float distance = Vector3.Distance(eye, t.TransformPoint(g.localReferencePoint)) / Mathf.Max(0.01f, QualitySettings.lodBias);
            float share = g.size * scale / (2f * Mathf.Max(0.01f, distance) * half);
            int at = lods.Length;
            for (int i = 0; i < lods.Length; i++)
                if (share >= lods[i].screenRelativeTransitionHeight) { at = i; break; }
            Keep(kept, lods, at);
        }
        return kept;
    }

    public static string Table(string place, Vector3 middle, Vector3 away, IEnumerable<Renderer> renderers, Func<Renderer, string> part, bool asBefore = false)
    {
        var list = renderers.Where(r => r != null).ToList();
        var sb = new StringBuilder();
        var counts = Distances.Select(d => Count(middle, away, d, list, part, asBefore)).ToList();
        var parts = counts.SelectMany(c => c.Keys).Distinct().OrderBy(p => p).ToList();
        Func<string, bool> built = p => p != "ground" && p != "plants" && p != "stones" && p != "other" && p != "all";
        sb.Append(place).Append(asBefore ? ", as before (every part whole, one mesh a look over the village)" : "").Append(": triangles (thousands) / draws / materials at ").Append(string.Join(", ", Distances.Select(d => d.ToString("0", CultureInfo.InvariantCulture) + " m"))).Append('\n');
        foreach (var p in parts.Append("all"))
        {
            sb.Append("  ").Append(p.PadRight(14));
            foreach (var c in counts)
            {
                long tris = 0;
                int draws = 0;
                var mats = new HashSet<Material>();
                foreach (var (k, t) in c)
                {
                    if (p != "all" && k != p) continue;
                    tris += t.triangles;
                    draws += asBefore && built(k) ? t.materials.Count : t.draws;
                    mats.UnionWith(t.materials);
                }
                sb.Append(string.Format(CultureInfo.InvariantCulture, " | {0,7:0.0} {1,4} {2,3}", tris / 1000f, draws, mats.Count));
            }
            sb.Append('\n');
        }
        return sb.ToString();
    }
}
