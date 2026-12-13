using System.Collections.Generic;
using System.Text;
using UnityEngine;

// The boat workbench's numbers and faults for one vessel (C179, BoatWorkbenchPlan): its drawn parts by group (hull, rigging, gear, inside), its triangles and draws, the parts that float clear of every other (BoatWorkbenchPlan.FloatingClear on their world bounds) and the bare shapes (a part drawn as a plain cube, sphere, cylinder or capsule); and a group shown or hidden. For the Editor's workbench window and tools/measure/boats/workbench.mjs. And the cloth sweep (C181, Cloth): every sail through its whole trim, both bellies and slack, at three heels, its cloth tested against the rigging, the other sails and the hull.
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

    static List<string> PathOf(GameObject vessel, Renderer r)
    {
        var path = new List<string>();
        for (var t = r.transform; t != null && t != vessel.transform; t = t.parent) path.Insert(0, t.name);
        return path;
    }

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
            var m = r.localToWorldMatrix;
            int owner = names.Count;
            names.Add(string.Join("/", PathOf(vessel, r)));
            for (int i = 0; i < tris.Length; i++) { corners.Add(m.MultiplyPoint3x4(verts[tris[i]])); if (i % 3 == 0) owners.Add(owner); }
            int teeth = BoatWorkbenchPlan.Teeth(verts, tris);
            if (teeth > 0) { s.teeth += teeth; s.toothedNames.Add(names[owner] + " " + teeth); }
        }
        foreach (var (a, b, at) in BoatWorkbenchPlan.Fighting(corners, owners))
        {
            s.fighting++;
            var local = vessel.transform.InverseTransformPoint((corners[3 * at] + corners[3 * at + 1] + corners[3 * at + 2]) / 3f);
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

    public static readonly float[] SweptFills = { -1f, 0f, 1f }, SweptHeels = { -20f, 0f, 20f };
    public const float SweptStep = 2f;

    public struct ClothSweep
    {
        public int poses, rigging, hull;
        public List<string> riggingNames, hullNames;
    }

    public static ClothSweep Cloth(GameObject vessel)
    {
        var s = new ClothSweep { riggingNames = new List<string>(), hullNames = new List<string>() };
        var boat = vessel != null ? vessel.GetComponentInChildren<Boat>() : null;
        if (boat == null || boat.design.sailArea <= 0f) return s;
        var root = boat.transform;
        var ship = boat.GetComponent<ShipLook>();
        var was = root.rotation;
        var cloths = new List<MeshRenderer>();
        foreach (var r in vessel.GetComponentsInChildren<MeshRenderer>(true))
            if (r.name == "Sail" && r.transform.parent != null && r.transform.parent.name == "Boom" && r.TryGetComponent<MeshFilter>(out var f) && f.sharedMesh != null) cloths.Add(r);
        var still = new BoatWorkbenchPlan.TriangleGrid();
        var stillNames = new List<string>();
        var stillRigging = new List<bool>();
        var moving = new List<MeshRenderer>();
        foreach (var r in vessel.GetComponentsInChildren<MeshRenderer>())
        {
            if (!r.enabled || StandIn(vessel, r) || Unseen(r) || cloths.Contains(r) || r.name.StartsWith("Furled sail") || InPennant(r)) continue;
            if (!r.TryGetComponent<MeshFilter>(out var f) || f.sharedMesh == null || !f.sharedMesh.isReadable) continue;
            if (Moves(r)) { moving.Add(r); continue; }
            int owner = stillNames.Count;
            stillNames.Add(string.Join("/", PathOf(vessel, r)));
            stillRigging.Add(GroupOf(vessel, r) == BoatWorkbenchPlan.PartGroup.Rigging);
            AddTo(still, r, root, owner);
        }
        var seen = new HashSet<string>();
        try
        {
            foreach (float heel in SweptHeels)
            {
                root.rotation = was * Quaternion.Euler(0f, 0f, heel);
                for (float boom = boat.Sail.minBoom; boom <= boat.Sail.maxBoom + 0.01f; boom += SweptStep)
                    foreach (float side in new[] { 1f, -1f })
                        foreach (float fill in SweptFills)
                        {
                            boat.Rig.Posed(side * boom, fill);
                            if (ship != null) ship.BraceYards();
                            s.poses++;
                            var turning = new BoatWorkbenchPlan.TriangleGrid();
                            var turningNames = new List<string>();
                            var turningYard = new List<bool>();
                            var turningBoom = new List<bool>();
                            foreach (var r in moving)
                            {
                                int owner = turningNames.Count;
                                turningNames.Add(string.Join("/", PathOf(vessel, r)));
                                turningYard.Add(r.name.Contains("Yard"));
                                turningBoom.Add(r.name == "Boom spar");
                                AddTo(turning, r, root, owner);
                            }
                            var clothGrids = new List<BoatWorkbenchPlan.TriangleGrid>();
                            foreach (var c in cloths)
                            {
                                var g = new BoatWorkbenchPlan.TriangleGrid();
                                AddTo(g, c, root, 0);
                                clothGrids.Add(g);
                            }
                            for (int k = 0; k < cloths.Count; k++)
                            {
                                var mesh = cloths[k].GetComponent<MeshFilter>().sharedMesh;
                                var verts = mesh.vertices;
                                var tris = mesh.triangles;
                                var m = root.worldToLocalMatrix * cloths[k].localToWorldMatrix;
                                int headFrom = SailShape.Across * (SailShape.Up - 1) * 6;
                                string at = $" at {side * boom:0} deg, fill {fill:0}, heel {heel:0}";
                                for (int t = 0; t + 2 < tris.Length; t += 3)
                                {
                                    var a = m.MultiplyPoint3x4(verts[tris[t]]);
                                    var b = m.MultiplyPoint3x4(verts[tris[t + 1]]);
                                    var c = m.MultiplyPoint3x4(verts[tris[t + 2]]);
                                    bool head = t >= headFrom, foot = t < SailShape.Across * 6;
                                    var own = cloths[k].transform;
                                    int hit = still.Crossed(a, b, c);
                                    if (hit >= 0)
                                    {
                                        bool rig = stillRigging[hit];
                                        if (rig) s.rigging++; else s.hull++;
                                        if (seen.Add(cloths[k].transform.parent.parent.name + "~" + stillNames[hit])) (rig ? s.riggingNames : s.hullNames).Add(cloths[k].transform.parent.parent.name + " ~ " + stillNames[hit] + at + Where(a, b, c));
                                        continue;
                                    }
                                    hit = turning.Crossed(a, b, c, o => !moving[o].transform.IsChildOf(own) && !(head && turningYard[o]) && !(foot && turningBoom[o]));
                                    if (hit >= 0)
                                    {
                                        s.rigging++;
                                        if (seen.Add(cloths[k].transform.parent.parent.name + "~" + turningNames[hit])) s.riggingNames.Add(cloths[k].transform.parent.parent.name + " ~ " + turningNames[hit] + at + Where(a, b, c));
                                        continue;
                                    }
                                    for (int other = 0; other < clothGrids.Count; other++)
                                    {
                                        if (other == k || clothGrids[other].Crossed(a, b, c) < 0) continue;
                                        s.rigging++;
                                        if (seen.Add(cloths[k].transform.parent.parent.name + "~sail " + other)) s.riggingNames.Add(cloths[k].transform.parent.parent.name + " ~ " + cloths[other].transform.parent.parent.name + "'s sail" + at);
                                        break;
                                    }
                                }
                            }
                        }
            }
        }
        finally
        {
            root.rotation = was;
        }
        return s;
    }

    static string Where(Vector3 a, Vector3 b, Vector3 c)
    {
        var m = (a + b + c) / 3f;
        return $" ({m.x:0.0}, {m.y:0.0}, {m.z:0.0})";
    }

    static void AddTo(BoatWorkbenchPlan.TriangleGrid grid, Renderer r, Transform root, int owner)
    {
        var mesh = r.GetComponent<MeshFilter>().sharedMesh;
        var verts = mesh.vertices;
        var tris = mesh.triangles;
        var m = root.worldToLocalMatrix * r.localToWorldMatrix;
        for (int t = 0; t + 2 < tris.Length; t += 3)
            grid.Add(m.MultiplyPoint3x4(verts[tris[t]]), m.MultiplyPoint3x4(verts[tris[t + 1]]), m.MultiplyPoint3x4(verts[tris[t + 2]]), owner);
    }

    static bool Moves(Renderer r)
    {
        for (var t = r.transform; t != null; t = t.parent)
            if (t.name == "Boom" || t.name.StartsWith("Yards ")) return true;
        return false;
    }

    static bool InPennant(Renderer r)
    {
        for (var t = r.transform; t != null; t = t.parent)
            if (t.name == "Pennant") return true;
        return false;
    }

    public static string ClothReport(string vessel)
    {
        var s = Cloth(Find(vessel));
        var sb = new StringBuilder();
        sb.Append(vessel).Append(": cloth swept ").Append(s.poses).Append(" poses, through the rigging or another sail ").Append(s.rigging);
        if (s.rigging > 0) sb.Append(" [").Append(string.Join("; ", s.riggingNames)).Append(']');
        sb.Append(", through the hull or gear ").Append(s.hull);
        if (s.hull > 0) sb.Append(" [").Append(string.Join("; ", s.hullNames)).Append(']');
        return sb.ToString();
    }
}
