using System.Collections.Generic;
using System.Text;
using UnityEngine;

// The boat workbench's numbers and faults for one vessel (C179, BoatWorkbenchPlan): its drawn parts by group (hull, rigging, gear, inside), its triangles and draws, the parts that float clear of every other (BoatWorkbenchPlan.FloatingClear on their world bounds) and the bare shapes (a part drawn as a plain cube, sphere, cylinder or capsule); and a group shown or hidden. For the Editor's workbench window and tools/measure/boats/workbench.mjs. The sweep of its sails' cloth is ClothSwept's.
public static class WorkbenchFaults
{
    public struct Count
    {
        public int parts, triangles, draws, clear, bare;
        public int[] groups;
        public List<string> clearNames, bareNames;
    }

    public static GameObject Find(string vessel) => BoatWorkbenchPlan.TryNamed(vessel, out var v) ? GameObject.Find(BoatWorkbenchPlan.NameOf(v)) : null;

    public static Count Of(GameObject vessel)
    {
        var c = new Count { groups = new int[4], clearNames = new List<string>(), bareNames = new List<string>() };
        if (vessel == null) return c;
        var lows = new List<Vector3>();
        var highs = new List<Vector3>();
        var shown = new List<Renderer>();
        foreach (var r in vessel.GetComponentsInChildren<Renderer>())
        {
            if (!r.enabled || r is ParticleSystemRenderer || StandIn(vessel, r)) continue;
            var filter = r.GetComponent<MeshFilter>();
            var mesh = filter != null ? filter.sharedMesh : null;
            if (mesh == null) continue;
            c.parts++;
            c.groups[(int)GroupOf(vessel, r)]++;
            c.draws += Mathf.Max(1, r.sharedMaterials.Length);
            for (int s = 0; s < mesh.subMeshCount; s++) c.triangles += (int)mesh.GetIndexCount(s) / 3;
            if (BoatWorkbenchPlan.Bare(mesh.name)) { c.bare++; c.bareNames.Add(r.name); }
            lows.Add(r.bounds.min);
            highs.Add(r.bounds.max);
            shown.Add(r);
        }
        foreach (int i in BoatWorkbenchPlan.FloatingClear(lows, highs)) c.clearNames.Add(shown[i].name);
        c.clear = c.clearNames.Count;
        return c;
    }

    public static string Report(string vessel)
    {
        var c = Of(Find(vessel));
        var sb = new StringBuilder();
        sb.Append(vessel).Append(": parts ").Append(c.parts).Append(" (hull ").Append(c.groups[0]).Append(", rigging ").Append(c.groups[1]).Append(", gear ").Append(c.groups[2]).Append(", inside ").Append(c.groups[3]).Append("), triangles ").Append(c.triangles).Append(", draws ").Append(c.draws).Append(", floating clear ").Append(c.clear);
        if (c.clear > 0) sb.Append(" [").Append(string.Join(", ", c.clearNames)).Append(']');
        sb.Append(", bare shapes ").Append(c.bare);
        if (c.bare > 0) sb.Append(" [").Append(string.Join(", ", c.bareNames)).Append(']');
        return sb.ToString();
    }

    public static int Show(GameObject vessel, BoatWorkbenchPlan.PartGroup group, bool on)
    {
        int n = 0;
        if (vessel == null) return 0;
        foreach (var r in vessel.GetComponentsInChildren<Renderer>(true))
            if (!StandIn(vessel, r) && GroupOf(vessel, r) == group) { r.enabled = on; n++; }
        return n;
    }

    public static BoatWorkbenchPlan.PartGroup GroupOf(GameObject vessel, Renderer r) => BoatWorkbenchPlan.GroupOf(PathOf(vessel, r));

    public static string NameIn(GameObject vessel, Renderer r) => string.Join("/", PathOf(vessel, r));

    static List<string> PathOf(GameObject vessel, Renderer r)
    {
        var path = new List<string>();
        for (var t = r.transform; t != null && t != vessel.transform; t = t.parent) path.Insert(0, t.name);
        return path;
    }

    public static bool Swept(GameObject vessel, Renderer r) => r.enabled && !StandIn(vessel, r) && !Unseen(r);

    static bool Unseen(Renderer r) => r.sharedMaterial != null && r.sharedMaterial.shader.name.Contains("Mask");

    static bool StandIn(GameObject vessel, Renderer r)
    {
        for (var t = r.transform; t != null && t != vessel.transform; t = t.parent)
            if (t.name == "Stand-ins") return true;
        return false;
    }

    public struct Sweep
    {
        public int fighting, teeth;
        public List<string> fightingNames, toothedNames;
    }

    public static Sweep Close(GameObject vessel)
    {
        var s = new Sweep { fightingNames = new List<string>(), toothedNames = new List<string>() };
        if (vessel == null) return s;
        var corners = new List<Vector3>();
        var owners = new List<int>();
        var names = new List<string>();
        foreach (var r in vessel.GetComponentsInChildren<MeshRenderer>())
        {
            if (!r.enabled || StandIn(vessel, r) || Unseen(r) || !r.TryGetComponent<MeshFilter>(out var f) || f.sharedMesh == null || !f.sharedMesh.isReadable) continue;
            var mesh = f.sharedMesh;
            var verts = mesh.vertices;
            var tris = mesh.triangles;
            var m = vessel.transform.worldToLocalMatrix * r.localToWorldMatrix;
            int owner = names.Count;
            names.Add(NameIn(vessel, r));
            for (int i = 0; i < tris.Length; i++) { corners.Add(m.MultiplyPoint3x4(verts[tris[i]])); if (i % 3 == 0) owners.Add(owner); }
            int teeth = BoatWorkbenchPlan.Teeth(verts, tris);
            if (teeth > 0) { s.teeth += teeth; s.toothedNames.Add(names[owner] + " " + teeth); }
        }
        foreach (var (a, b, at) in BoatWorkbenchPlan.Fighting(corners, owners))
        {
            s.fighting++;
            var local = (corners[3 * at] + corners[3 * at + 1] + corners[3 * at + 2]) / 3f;
            s.fightingNames.Add((a == b ? names[a] + " (itself)" : names[a] + " ~ " + names[b]) + $" at ({local.x:0.00}, {local.y:0.00}, {local.z:0.00})");
        }
        return s;
    }

    public static string SweepReport(string vessel)
    {
        var s = Close(Find(vessel));
        var sb = new StringBuilder();
        sb.Append(vessel).Append(": z-fighting ").Append(s.fighting);
        if (s.fighting > 0) sb.Append(" [").Append(string.Join("; ", s.fightingNames)).Append(']');
        sb.Append(", jagged teeth ").Append(s.teeth);
        if (s.teeth > 0) sb.Append(" [").Append(string.Join("; ", s.toothedNames)).Append(']');
        var sea = WorkbenchSeaInside.Last(vessel);
        if (sea != null) sb.Append(", sea inside ").Append(sea);
        return sb.ToString();
    }

    public static string ClothReport(string vessel) => ClothSwept.Report(vessel, Find(vessel));
}
