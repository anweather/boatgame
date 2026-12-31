using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// The forest island's cliffs drawn and solid (C185): every chunk of the cut rock at 2 m made on a worker with the island and raised with its near ground (in its LoD's near half, so far off the height map's own far ground stands in), each solid; near the eye the chunks at 1 m within NearReach and at 0.5 m within FineReach made on workers a few at a time, raised, baked and made solid within a slice of the frame, a mid chunk given way to its finer ones only once all of them stand, and taken back past the let-go lines; the rock's beds, column joints and the island's middle handed to the cliff shader as globals.
public sealed partial class CliffRockStep : RaisingStep
{
    public sealed partial class Chunk
    {
        public Mesh mesh;
        public MeshRenderer part;
        public MeshCollider solid;

        public bool Moves => mesh == null ? making.IsCompleted : baking is { IsCompleted: true };
    }

    public sealed partial class Made
    {
        public GameObject root;
        public Texture2D joints;
        public MaterialPropertyBlock block;
    }

    static readonly int JointsId = Shader.PropertyToID("_CliffJoints"), JointsSizeId = Shader.PropertyToID("_CliffJointsSize"), BedsId = Shader.PropertyToID("_CliffBeds"),
        ShiftId = Shader.PropertyToID("_CliffShift"), DipId = Shader.PropertyToID("_CliffDip"), CentreId = Shader.PropertyToID("_CliffCentre");

    public override void Raise(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.rock == null || g.midPieces == null) return;
        var material = island.owner.cliffRock;
        g.root = new GameObject("Cliffs") { hideFlags = HideFlags.DontSave | HideFlags.NotEditable };
        g.root.transform.SetParent(island.root.transform, false);
        foreach (var piece in g.midPieces)
        {
            var chunk = new Chunk { key = piece.key, piece = piece, ready = true };
            if (!piece.Empty)
            {
                chunk.mesh = MeshOf(piece, "Cliff " + piece.key);
                chunk.part = RaisedIsland.Part(g.root.transform, "Cliff " + piece.key, chunk.mesh, material);
                island.near.Add(chunk.part);
            }
            chunk.piece = null;
            g.mid.Add(chunk);
        }
        g.midPieces = null;
        g.joints = Joints(g.rock.cliffs);
        Hand(island, g);
    }

    public static Mesh MeshOf(ForestRock.Piece piece, string name)
    {
        var mesh = new Mesh { name = name, hideFlags = HideFlags.DontSave, indexFormat = piece.verts.Length > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
        mesh.SetVertices(piece.verts);
        mesh.SetNormals(piece.normals);
        mesh.SetColors(piece.paint);
        mesh.SetUVs(0, piece.along);
        mesh.SetTriangles(piece.tris, 0, false);
        mesh.bounds = new Bounds((piece.lowest + piece.highest) * 0.5f, piece.highest - piece.lowest + Vector3.one * 0.5f);
        return mesh;
    }

    static void Hand(RaisedIsland island, Made g)
    {
        var cliffs = g.rock.cliffs;
        var beds = cliffs.beds.beds;
        var bedRows = new Vector4[MostBeds];
        var shifts = new Vector4[MostBeds * 2];
        var faces = new[] { cliffs.sea, cliffs.falls };
        for (int b = 0; b < Mathf.Min(beds.Count, MostBeds); b++)
        {
            var bed = beds[b];
            bedRows[b] = new Vector4(bed.bottom, bed.top, (int)bed.kind, bed.joint);
            for (int f = 0; f < 2; f++)
                shifts[f * MostBeds + b] = new Vector4(Seeded.Unit(cliffs.seed, faces[f].salt + 52, b) * 6.2832f, Seeded.Unit(cliffs.seed, faces[f].salt + 53, b) * 6.2832f, 0f, 0f);
        }
        Shader.SetGlobalVectorArray(BedsId, bedRows);
        Shader.SetGlobalVectorArray(ShiftId, shifts);
        Shader.SetGlobalVector(DipId, new Vector4(cliffs.beds.dip.x, cliffs.beds.dip.y, cliffs.beds.pinAt.x, cliffs.beds.pinAt.y));
        Shader.SetGlobalVector(CentreId, new Vector4(island.plan.centre.x, island.plan.centre.y, Mathf.Min(beds.Count, MostBeds), 0f));
        Shader.SetGlobalTexture(JointsId, g.joints);
        Shader.SetGlobalVector(JointsSizeId, new Vector4(JointTexels, Mathf.Min(beds.Count, MostBeds) * 2, Texel(cliffs.sea), Texel(cliffs.falls)));
    }

    static Texture2D Joints(ForestCliffs cliffs)
    {
        var data = JointRows(cliffs, out int count);
        var tex = new Texture2D(JointTexels, count * 2, TextureFormat.RGFloat, false, true) { name = "Cliff joints", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Point, hideFlags = HideFlags.DontSave };
        tex.SetPixelData(data, 0);
        tex.Apply(false, true);
        return tex;
    }

    public override IEnumerable<Mesh> Solids(RaisedIsland island)
    {
        var g = island.Of<Made>();
        foreach (var c in g.mid)
            if (c.mesh != null) yield return c.mesh;
    }

    public override void Collide(RaisedIsland island)
    {
        var g = island.Of<Made>();
        foreach (var c in g.mid)
        {
            if (c.part == null) continue;
            c.solid = c.part.gameObject.AddComponent<MeshCollider>();
            c.solid.sharedMesh = c.mesh;
            c.solid.enabled = c.shown == ForestRock.Mid;
            island.colliders.Add(c.solid);
        }
    }

    public override void EveryFrame(Islands islands)
    {
        var eye = Camera.main;
        if (eye == null) return;
        foreach (var island in islands.Raised)
        {
            if (island.root == null || island.raising != null || !island.solid) continue;
            var g = island.Of<Made>();
            if (g.rock == null || g.root == null) continue;
            Stream(island, g, eye.transform.position - island.root.transform.position);
        }
    }

    static readonly List<(float away, Chunk mid, int level)> asked = new();

    static void Stream(RaisedIsland island, Made g, Vector3 eye)
    {
        int making = 0;
        foreach (var c in g.fine.Values)
            if (c.making != null && !c.making.IsCompleted) making++;
        asked.Clear();
        foreach (var m in g.mid)
        {
            float away = Away(g.rock, m.key, eye);
            int want = Wanted(away, m.shown);
            if (want != m.shown) asked.Add((away, m, want));
        }
        if (asked.Count > 1) asked.Sort(static (a, b) => a.away.CompareTo(b.away));
        g.busy = asked.Count > 0;
        foreach (var (_, m, want) in asked)
        {
            if (want == ForestRock.Mid)
            {
                ShowLevel(island, g, m, ForestRock.Mid);
                continue;
            }
            bool all = true;
            foreach (var k in Within(m.key, want))
            {
                if (want == ForestRock.Fine && !g.fineListed.Contains(k)) continue;
                if (!g.fine.TryGetValue(k, out var c))
                {
                    if (making >= MostMaking)
                    {
                        all = false;
                        continue;
                    }
                    var rock = g.rock;
                    var key = k;
                    c = new Chunk { key = k, making = LowWork.Run(() => rock.Mesh(key)) };
                    g.fine[k] = c;
                    making++;
                }
                if (!c.ready && c.Moves && FrameShare.Now.Begin("CliffRockStep.Advance", GameClock.Frame, GameClock.WorkerSeconds))
                {
                    Advance(island, g, c);
                    FrameShare.Now.End(GameClock.WorkerSeconds);
                }
                if (!c.ready) all = false;
            }
            if (all) ShowLevel(island, g, m, want);
            else if (want > m.shown) ShowLevel(island, g, m, ForestRock.Mid);
        }
    }

    static void Advance(RaisedIsland island, Made g, Chunk c)
    {
        if (c.mesh == null && c.making.IsCompleted)
        {
            if (c.making.IsFaulted)
            {
                Debug.LogException(c.making.Exception);
                c.ready = true;
                return;
            }
            var piece = c.making.Result;
            if (piece.Empty)
            {
                c.ready = true;
                return;
            }
            c.mesh = MeshOf(piece, "Cliff " + piece.key);
            var id = c.mesh.GetEntityId();
            c.baking = LowWork.Run(() => Physics.BakeMesh(id, false));
            return;
        }
        if (c.mesh != null && c.baking != null && c.baking.IsCompleted && c.part == null)
        {
            c.part = RaisedIsland.Part(g.root.transform, "Cliff " + c.key, c.mesh, island.owner.cliffRock);
            c.part.enabled = false;
            Shade(g, c.part);
            c.solid = c.part.gameObject.AddComponent<MeshCollider>();
            c.solid.sharedMesh = c.mesh;
            c.solid.enabled = false;
            island.colliders.Add(c.solid);
            c.ready = true;
            g.fineMade++;
        }
    }

    static void Shade(Made g, Renderer part)
    {
        foreach (var m in g.mid)
        {
            if (m.part == null) continue;
            g.block ??= new MaterialPropertyBlock();
            m.part.GetPropertyBlock(g.block);
            part.SetPropertyBlock(g.block);
            return;
        }
    }

    static void ShowLevel(RaisedIsland island, Made g, Chunk m, int level)
    {
        m.shown = level;
        if (m.part != null) m.part.enabled = level == ForestRock.Mid;
        if (m.solid != null) m.solid.enabled = level == ForestRock.Mid;
        foreach (int other in new[] { ForestRock.Fine, ForestRock.Near })
            foreach (var k in Within(m.key, other))
            {
                if (!g.fine.TryGetValue(k, out var c)) continue;
                bool on = other == level;
                if (c.part != null)
                {
                    c.part.enabled = on;
                    c.solid.enabled = on;
                }
                if (!on && (c.making == null || c.making.IsCompleted) && (c.baking == null || c.baking.IsCompleted) && !Kept(other, level))
                {
                    Forget(island, c);
                    g.fine.Remove(k);
                }
            }
    }

    static void Forget(RaisedIsland island, Chunk c)
    {
        c.baking?.Wait();
        if (c.solid != null) island.colliders.Remove(c.solid);
        if (c.part != null) RaisedIsland.Destroy(c.part.gameObject);
        RaisedIsland.Destroy(c.mesh);
    }

    public override bool InHand(RaisedIsland island)
    {
        foreach (var c in island.Of<Made>().fine.Values)
            if (c.baking is { IsCompleted: false }) return true;
        return false;
    }

    public override void Drop(RaisedIsland island)
    {
        var g = island.Of<Made>();
        foreach (var c in g.fine.Values) Forget(island, c);
        g.fine.Clear();
        foreach (var c in g.mid) RaisedIsland.Destroy(c.mesh);
        g.mid.Clear();
        RaisedIsland.Destroy(g.joints);
        g.joints = null;
        g.root = null;
    }
}

public partial class Islands
{
    public Material cliffRock;

    public float GroundBelow(Vector3 at)
    {
        var xz = new Vector2(at.x, at.z);
        var b = Under(xz);
        if (b == null) return -100f;
        var rock = b.root != null ? CliffsStep.RockOf(b) : null;
        if (rock != null)
        {
            var local = at - b.root.transform.position;
            float h = rock.GroundBelow(local);
            if (!float.IsNaN(h)) return h;
        }
        return BrokenCliffsStep.TopUnder(b, at) ?? b.plan.Height(xz);
    }
}
