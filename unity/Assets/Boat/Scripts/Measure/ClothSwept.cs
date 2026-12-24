using System.Collections.Generic;
using System.Text;
using UnityEngine;

// The boat workbench's cloth sweep (C181; tools/measure/boats/workbench.mjs): every sail of a vessel through its whole trim, both bellies and slack, at three heels, its cloth tested against what stands still (the hull, the gear, the rigging), what turns with the yards and booms, and the other sails. A sail's head may touch its yard and its foot its boom.
public sealed class ClothSwept
{
    const float Step = 2f;
    const int HeadFrom = SailShape.Across * (SailShape.Up - 1) * 6, FootTo = SailShape.Across * 6;

    static readonly float[] Fills = { -1f, 0f, 1f }, Heels = { -20f, 0f, 20f }, Sides = { 1f, -1f };

    readonly GameObject vessel;
    readonly Transform root;
    readonly List<MeshRenderer> cloths = new(), moving = new();
    readonly BoatWorkbenchPlan.TriangleGrid still = new();
    readonly List<string> stillNames = new(), movingNames = new(), throughRigging = new(), throughHull = new();
    readonly List<bool> stillRigging = new();
    readonly HashSet<string> seen = new();
    int poses, rigging, hull;

    ClothSwept(GameObject vessel, Transform root)
    {
        this.vessel = vessel;
        this.root = root;
        foreach (var r in vessel.GetComponentsInChildren<MeshRenderer>(true))
            if (r.name == "Sail" && r.transform.parent != null && r.transform.parent.name == "Boom" && r.TryGetComponent<MeshFilter>(out var f) && f.sharedMesh != null) cloths.Add(r);
        foreach (var r in vessel.GetComponentsInChildren<MeshRenderer>())
        {
            if (!WorkbenchFaults.Swept(vessel, r) || cloths.Contains(r) || r.name.StartsWith("Furled sail") || Under(r, n => n == "Pennant")) continue;
            if (!r.TryGetComponent<MeshFilter>(out var f) || f.sharedMesh == null || !f.sharedMesh.isReadable) continue;
            if (Under(r, n => n == "Boom" || n.StartsWith("Yards ")))
            {
                moving.Add(r);
                movingNames.Add(WorkbenchFaults.NameIn(vessel, r));
                continue;
            }
            stillNames.Add(WorkbenchFaults.NameIn(vessel, r));
            stillRigging.Add(WorkbenchFaults.GroupOf(vessel, r) == BoatWorkbenchPlan.PartGroup.Rigging);
            AddTo(still, r, stillNames.Count - 1);
        }
    }

    public static string Report(string name, GameObject vessel)
    {
        var boat = vessel != null ? vessel.GetComponentInChildren<Boat>() : null;
        ClothSwept s = null;
        if (boat != null && boat.design.sailArea > 0f)
        {
            s = new ClothSwept(vessel, boat.transform);
            s.Sweep(boat);
        }
        var sb = new StringBuilder();
        sb.Append(name).Append(": cloth swept ").Append(s?.poses ?? 0).Append(" poses, through the rigging or another sail ").Append(s?.rigging ?? 0);
        if (s != null && s.rigging > 0) sb.Append(" [").Append(string.Join("; ", s.throughRigging)).Append(']');
        sb.Append(", through the hull or gear ").Append(s?.hull ?? 0);
        if (s != null && s.hull > 0) sb.Append(" [").Append(string.Join("; ", s.throughHull)).Append(']');
        return sb.ToString();
    }

    void Sweep(Boat boat)
    {
        var ship = boat.GetComponent<ShipLook>();
        var was = root.rotation;
        try
        {
            foreach (float heel in Heels)
            {
                root.rotation = was * Quaternion.Euler(0f, 0f, heel);
                for (float boom = boat.Sail.minBoom; boom <= boat.Sail.maxBoom + 0.01f; boom += Step)
                    foreach (float side in Sides)
                        foreach (float fill in Fills)
                        {
                            boat.Rig.Posed(side * boom, fill);
                            if (ship != null) ship.BraceYards();
                            poses++;
                            TryPose($" at {side * boom:0} deg, fill {fill:0}, heel {heel:0}");
                        }
            }
        }
        finally
        {
            root.rotation = was;
        }
    }

    void TryPose(string at)
    {
        var turning = new BoatWorkbenchPlan.TriangleGrid();
        for (int m = 0; m < moving.Count; m++) AddTo(turning, moving[m], m);
        var others = new List<BoatWorkbenchPlan.TriangleGrid>();
        foreach (var c in cloths)
        {
            var g = new BoatWorkbenchPlan.TriangleGrid();
            AddTo(g, c, 0);
            others.Add(g);
        }
        for (int k = 0; k < cloths.Count; k++) TryCloth(k, turning, others, at);
    }

    void TryCloth(int k, BoatWorkbenchPlan.TriangleGrid turning, List<BoatWorkbenchPlan.TriangleGrid> others, string at)
    {
        var cloth = cloths[k].transform;
        var mesh = cloths[k].GetComponent<MeshFilter>().sharedMesh;
        var verts = mesh.vertices;
        var tris = mesh.triangles;
        var m = root.worldToLocalMatrix * cloths[k].localToWorldMatrix;
        for (int t = 0; t + 2 < tris.Length; t += 3)
        {
            Vector3 a = m.MultiplyPoint3x4(verts[tris[t]]), b = m.MultiplyPoint3x4(verts[tris[t + 1]]), c = m.MultiplyPoint3x4(verts[tris[t + 2]]);
            bool head = t >= HeadFrom, foot = t < FootTo;
            int hit = still.Crossed(a, b, c);
            if (hit >= 0)
            {
                Through(k, stillNames[hit], at + Where(a, b, c), stillRigging[hit]);
                continue;
            }
            hit = turning.Crossed(a, b, c, o => !moving[o].transform.IsChildOf(cloth) && !(head && moving[o].name.Contains("Yard")) && !(foot && moving[o].name == "Boom spar"));
            if (hit >= 0)
            {
                Through(k, movingNames[hit], at + Where(a, b, c), true);
                continue;
            }
            int other = others.FindIndex(g => g != others[k] && g.Crossed(a, b, c) >= 0);
            if (other >= 0) Through(k, "sail " + other, at, true, SailOf(other) + "'s sail");
        }
    }

    string SailOf(int k) => cloths[k].transform.parent.parent.name;

    void Through(int k, string part, string where, bool rig, string said = null)
    {
        string sail = SailOf(k);
        if (rig) rigging++; else hull++;
        if (seen.Add(sail + "~" + part)) (rig ? throughRigging : throughHull).Add(sail + " ~ " + (said ?? part) + where);
    }

    static string Where(Vector3 a, Vector3 b, Vector3 c)
    {
        var m = (a + b + c) / 3f;
        return $" ({m.x:0.0}, {m.y:0.0}, {m.z:0.0})";
    }

    void AddTo(BoatWorkbenchPlan.TriangleGrid grid, Renderer r, int owner)
    {
        var mesh = r.GetComponent<MeshFilter>().sharedMesh;
        var verts = mesh.vertices;
        var tris = mesh.triangles;
        var m = root.worldToLocalMatrix * r.localToWorldMatrix;
        for (int t = 0; t + 2 < tris.Length; t += 3)
            grid.Add(m.MultiplyPoint3x4(verts[tris[t]]), m.MultiplyPoint3x4(verts[tris[t + 1]]), m.MultiplyPoint3x4(verts[tris[t + 2]]), owner);
    }

    static bool Under(Renderer r, System.Predicate<string> named)
    {
        for (var t = r.transform; t != null; t = t.parent)
            if (named(t.name)) return true;
        return false;
    }
}
