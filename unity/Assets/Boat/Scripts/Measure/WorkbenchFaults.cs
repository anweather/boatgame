using System.Collections.Generic;
using System.Text;
using UnityEngine;

// The boat workbench's numbers and faults for one vessel (C179, BoatWorkbenchPlan): its drawn parts by group (hull, rigging, gear, inside), its triangles and draws, the parts that float clear of every other (BoatWorkbenchPlan.FloatingClear on their world bounds) and the bare shapes (a part drawn as a plain cube, sphere, cylinder or capsule); and a group shown or hidden. For the Editor's workbench window and tools/measure/boats/workbench.mjs.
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
            if (!r.enabled || r is ParticleSystemRenderer) continue;
            var filter = r.GetComponent<MeshFilter>();
            var mesh = filter != null ? filter.sharedMesh : null;
            if (mesh == null) continue;
            c.parts++;
            c.groups[(int)BoatWorkbenchPlan.GroupOf(r.name)]++;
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
            if (BoatWorkbenchPlan.GroupOf(r.name) == group) { r.enabled = on; n++; }
        return n;
    }
}
