using System.Collections.Generic;
using UnityEngine;

// The drifting ice a hull strikes (W05, #1380): the pieces near each eye (IceSolidNear: the camera's and each boat's this machine runs) as a convex collider each of its own shape, held while wanted and set where the clock puts it every fixed step (Follow); taken from the set as drawn where that covers the eye, else from a small set laid round the eye itself (Around); each counted among the ice a hull is holed on (IceWallDrawn.Solid).
public sealed class IceDriftSolids
{
    sealed class Around
    {
        public Vector2 at;
        public double world;
        public int seed, changes;
        public bool used;
        public IceBreaks.Seen seen;
        public readonly List<IceDrift.Piece> pieces = new();
        public readonly List<Vector3> land = new();
    }

    sealed class Held
    {
        public GameObject go;
        public MeshCollider solid;
        public Mesh mesh;
        public long key = long.MinValue;
        public float u, z;
    }

    readonly Transform root;
    readonly List<Held> held = new();
    readonly Dictionary<long, Held> heldBy = new();
    readonly List<Vector3> shapePoints = new();
    readonly List<int> shapeTriangles = new();
    readonly List<IslandSeen> islands = new();
    readonly List<Vector2> laidEyes = new();
    readonly List<Around> around = new();
    readonly HashSet<long> wanted = new();
    readonly List<Vector2> oneEye = new() { Vector2.zero };

    public int Count { get; private set; }

    public IceDriftSolids(Transform root) => this.root = root;

    public void Follow(double now)
    {
        foreach (var h in held)
            if (h.go.activeSelf) h.go.transform.localPosition = new Vector3(IceDrift.XAt(h.u, now), 0f, h.z);
    }

    public void LetGo()
    {
        foreach (var h in held) IceWallDrawn.Solid.Remove(h.solid);
    }

    public void Set(int seed, double now, List<Vector2> eyes, IceDriftMake drawn, List<Vector3> land)
    {
        wanted.Clear();
        laidEyes.Clear();
        foreach (var a in around) a.used = false;
        bool laid = drawn != null && drawn.seed == seed;
        foreach (var eye in eyes)
        {
            if (!IceSolidNear.IceAbout(eye)) continue;
            if (laid && IceSolidNear.Covers(drawn.at, eye)) laidEyes.Add(eye);
            else
            {
                var a = AroundOf(seed, eye, now);
                Want(seed, a.pieces, a.land, a.seen, now, eye);
            }
        }
        if (laidEyes.Count > 0) Want(seed, drawn.pieces, land, drawn.seen, now, laidEyes);
        around.RemoveAll(a => !a.used);
        int solids = 0;
        foreach (var h in held)
        {
            bool keep = h.key != long.MinValue && wanted.Contains(h.key);
            if (!keep && h.key != long.MinValue)
            {
                heldBy.Remove(h.key);
                h.key = long.MinValue;
            }
            if (h.go.activeSelf != keep) h.go.SetActive(keep);
            if (keep) solids++;
        }
        Count = solids;
    }

    void Want(int seed, List<IceDrift.Piece> pieces, List<Vector3> by, IceBreaks.Seen seen, double now, Vector2 eye)
    {
        oneEye[0] = eye;
        Want(seed, pieces, by, seen, now, oneEye);
    }

    void Want(int seed, List<IceDrift.Piece> pieces, List<Vector3> by, IceBreaks.Seen seen, double now, List<Vector2> near)
    {
        foreach (var p in pieces)
        {
            float x = IceDrift.XAt(p.u, now);
            if (!IceSolidNear.Solid(p, x, near)) continue;
            if (IceDrift.Shown(IceDrift.ClearanceOf(seed, p, x, now, by, seen != null ? seen.Dent(x) : 0f)) < 0.5f) continue;
            long key = IceBreaks.KeyOf(p);
            if (!wanted.Add(key)) continue;
            if (!heldBy.ContainsKey(key)) Hold(seed, p, key);
        }
    }

    Around AroundOf(int seed, Vector2 eye, double now)
    {
        int changes = IceBreaks.Changes;
        foreach (var a in around)
            if (a.seed == seed && a.changes == changes && IceSolidNear.Fresh(a.at, a.world, eye, now))
            {
                a.used = true;
                return a;
            }
        var made = new Around { at = eye, world = now, seed = seed, changes = changes, used = true };
        IceDrift.LandNear(seed, eye, IceSolidNear.AroundReach + 3000f, islands, made.land);
        made.seen = IceBreaks.SeenNow(seed, eye.x, IceSolidNear.AroundReach, now);
        IceDrift.Near(seed, eye, now, IceSolidNear.AroundReach, made.land, made.pieces, made.seen);
        around.Add(made);
        return made;
    }

    void Hold(int seed, in IceDrift.Piece p, long key)
    {
        Held h = null;
        foreach (var free in held)
            if (free.key == long.MinValue) { h = free; break; }
        if (h == null)
        {
            h = new Held { go = new GameObject("Drifting ice solid") };
            h.go.transform.SetParent(root, false);
            h.solid = h.go.AddComponent<MeshCollider>();
            h.solid.convex = true;
            h.mesh = new Mesh { name = "Drifting ice solid" };
            IceWallDrawn.Solid.Add(h.solid);
            held.Add(h);
        }
        shapePoints.Clear();
        shapeTriangles.Clear();
        IceShape.Shape(seed, p, shapePoints, shapeTriangles);
        IceShape.Walled(shapePoints);
        h.mesh.Clear();
        h.mesh.SetVertices(shapePoints);
        h.mesh.SetTriangles(shapeTriangles, 0);
        h.solid.sharedMesh = null;
        h.solid.sharedMesh = h.mesh;
        h.key = key;
        h.u = p.u;
        h.z = p.z;
        h.go.transform.localPosition = new Vector3(p.x, 0f, p.z);
        h.go.SetActive(true);
        heldBy[key] = h;
    }
}
