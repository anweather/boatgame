using System.Collections.Generic;
using UnityEngine;

// One iceberg in the world (X25, docs/design/spells/iceberg.md), made by Icebergs from its plan (Iceberg): its pieces, each its lumps drawn at the level its distance from the eyes asks (IcebergShape: whole within 300 m, plain to 600, a block a lump past that), the spur under the sea on its side, a convex collider a lump and one for the spur on a kinematic body, and its growlers. Placed on the world's clock: where the plan's drift has it, risen over its rise from under the sea, heaving with the sea averaged at nine points over its waterline and tilting with it under a degree (so it rides the long waves only); from its calving its pieces part, tilt and sink, and its colliders go. Its body's collisions with a boat go to Icebergs.Struck (on the keeper, who runs the boats). It is never saved.
public class IcebergBody : MonoBehaviour
{
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public const int FramesBeforeMaking = 2;

    public const float RiseFrom = IcebergFloat.RiseFrom, MostTilt = IcebergFloat.MostTilt, PartTo = IcebergFloat.PartTo, SinkTilt = IcebergFloat.SinkTilt, GrowlerFloat = IcebergFloat.GrowlerFloat;

    public Iceberg Plan { get; private set; }
    public Rigidbody Body { get; private set; }
    public Vector3 Place { get; private set; }
    public IcebergFacets.Level Shown { get; private set; }
    public bool Cracked { get; private set; }
    public bool PiecesFell { get; private set; }
    public int Strikes { get; set; }

    Transform[] pieces;
    MeshRenderer[,] drawn;
    readonly List<Collider> colliders = new();
    readonly List<(Transform t, Vector2 off)> growlers = new();
    Vector3[] pieceMiddles;
    PhysicsMaterial ice;
    StrikeRules madeBy;
    Vector2 madeDownwind;
    int spurPiece, made;
    int waiting;

    public static IcebergBody Make(Iceberg plan, StrikeRules rules, Vector2 downwind)
    {
        var go = new GameObject($"Iceberg at ({plan.X:0}, {plan.Z:0}), tick {plan.Cast.Tick}");
        var berg = go.AddComponent<IcebergBody>();
        berg.Plan = plan;
        berg.Build(rules, downwind);
        return berg;
    }

    void Build(StrikeRules rules, Vector2 downwind)
    {
        using var cost = Cost.Of("IcebergBody.Build");
        Body = gameObject.AddComponent<Rigidbody>();
        Body.isKinematic = true;
        Body.interpolation = RigidbodyInterpolation.Interpolate;
        ice = new PhysicsMaterial("Ice") { bounciness = (float)rules.IcebergBounce, bounceCombine = PhysicsMaterialCombine.Maximum, dynamicFriction = 0.05f, staticFriction = 0.1f, frictionCombine = PhysicsMaterialCombine.Minimum };
        madeBy = rules;
        madeDownwind = downwind;
        int count = (int)rules.IcebergPieces;
        pieces = new Transform[count];
        pieceMiddles = new Vector3[count];
        drawn = new MeshRenderer[count, 3];
        spurPiece = IcebergFloat.SpurPiece(Plan);
        for (int p = 0; p < count; p++)
        {
            var piece = new GameObject("Piece " + p).transform;
            piece.SetParent(transform, false);
            pieces[p] = piece;
        }
        Shown = IcebergFacets.Level.Whole;
        Place = new Vector3((float)Plan.X, -1000f, (float)Plan.Z);
        transform.position = Place;
        Physics.SyncTransforms();
        waiting = FramesBeforeMaking;
    }

    public bool AllMade => made > pieces.Length;

    public int Steps => made;

    public void MakeNext()
    {
        if (AllMade) return;
        using var cost = Cost.Of("IcebergBody.MakeNext");
        if (made < pieces.Length) MakePiece(made);
        else MakeGrowlers();
        made++;
    }

    public void MakeAll()
    {
        while (!AllMade) MakeNext();
    }

    readonly List<Mesh> own = new();

    Mesh Own(Mesh mesh)
    {
        own.Add(mesh);
        return mesh;
    }

    void MakePiece(int p)
    {
        var piece = pieces[p];
        pieceMiddles[p] = IcebergFloat.PieceMiddle(Plan, p);
        foreach (var l in Plan.Lumps)
            if (l.Piece == p) Hull(piece, IcebergShape.Hull(Plan, l));
        for (int level = 0; level < 3; level++)
        {
            var shape = new GameObject(((IcebergFacets.Level)level).ToString());
            shape.transform.SetParent(piece, false);
            shape.AddComponent<MeshFilter>().sharedMesh = Own(IcebergShape.Piece(Plan, p, (IcebergFacets.Level)level, p == spurPiece));
            var r = shape.AddComponent<MeshRenderer>();
            r.sharedMaterials = IcebergShape.Materials(Cracked);
            r.enabled = level == (int)Shown;
            drawn[p, level] = r;
        }
        if (p == spurPiece) Hull(piece, IcebergShape.SpurHull(Plan));
    }

    void Hull(Transform piece, Mesh mesh)
    {
        var hull = piece.gameObject.AddComponent<MeshCollider>();
        hull.sharedMesh = Own(mesh);
        hull.convex = true;
        hull.sharedMaterial = ice;
        hull.enabled = !PiecesFell;
        colliders.Add(hull);
    }

    void MakeGrowlers()
    {
        var (way, side) = IcebergFloat.GrowlersWay(Plan, madeDownwind);
        int many = (int)madeBy.IcebergGrowlers;
        for (int i = 0; i < many; i++)
        {
            var (size, off, seed) = IcebergFloat.Growler(Plan, madeBy, way, side, i);
            var g = new GameObject("Growler " + i);
            g.transform.SetParent(transform.parent, false);
            g.AddComponent<MeshFilter>().sharedMesh = Own(IcebergShape.Growler(Plan, seed, size));
            g.AddComponent<MeshRenderer>().sharedMaterials = IcebergShape.Materials(false);
            g.SetActive(false);
            growlers.Add((g.transform, off));
        }
    }

    void OnDestroy()
    {
        foreach (var (t, _) in growlers)
            if (t != null) Destroy(t.gameObject);
        foreach (var mesh in own) Destroy(mesh);
        own.Clear();
    }

    public static float SeaAt(float x, float z) => SeaInScene.Handed.HeightAt(new Vector3(x, 0f, z));

    static readonly System.Func<float, float, float> SeaAtHere = SeaAt;

    public (Vector3 at, Quaternion tilt) Where(double tick) => IcebergFloat.Where(Plan, tick, Icebergs.Depth, SeaAtHere);

    void FixedUpdate()
    {
        using var cost = Cost.Of("IcebergBody.FixedUpdate");
        Vector3 at;
        Quaternion tilt;
        using (Cost.Of("IcebergBody.Where"))
            (at, tilt) = Where(Icebergs.TickNow);
        Place = at;
        Body.MovePosition(at);
        Body.MoveRotation(tilt);
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("IcebergBody.LateUpdate");
        if (waiting > 0) waiting--;
        else MakeNext();
        double tick = Icebergs.TickNow;
        bool cracking = Plan.Cracking(tick);
        if (cracking != Cracked)
        {
            Cracked = cracking;
            foreach (var r in drawn)
                if (r != null) r.sharedMaterials = IcebergShape.Materials(cracking);
        }
        double sink = Plan.SinkShare(tick);
        if (sink > 0.0)
        {
            if (!PiecesFell)
            {
                PiecesFell = true;
                foreach (var c in colliders) c.enabled = false;
            }
            float s = (float)sink;
            for (int p = 0; p < pieces.Length; p++)
            {
                var (sunkAt, sunkTurn) = IcebergFloat.Sunk(Plan, pieceMiddles[p], p, s);
                pieces[p].localPosition = sunkAt;
                pieces[p].localRotation = sunkTurn;
            }
        }
        var view = Camera.main;
        float far = view != null ? Vector3.Distance(view.transform.position, Place) : 0f;
        var level = IcebergFacets.LevelAt(far);
        if (level != Shown)
        {
            Shown = level;
            for (int p = 0; p < pieces.Length; p++)
                for (int l = 0; l < 3; l++)
                    if (drawn[p, l] != null) drawn[p, l].enabled = l == (int)level;
        }
        bool afloat = Plan.Risen(tick) && sink < 0.9;
        foreach (var (t, off) in growlers)
        {
            float gx = Place.x + off.x, gz = Place.z + off.y;
            if (t.gameObject.activeSelf != afloat) t.gameObject.SetActive(afloat);
            if (afloat) t.position = new Vector3(gx, SeaAt(gx, gz) - GrowlerFloat, gz);
        }
    }

    public bool Showing(IcebergFacets.Level level)
    {
        MakeAll();
        return drawn[0, (int)level].enabled;
    }

    public int Triangles(IcebergFacets.Level level)
    {
        MakeAll();
        int n = 0;
        for (int p = 0; p < pieces.Length; p++)
        {
            var m = drawn[p, (int)level].GetComponent<MeshFilter>().sharedMesh;
            for (int s = 0; s < m.subMeshCount; s++) n += (int)m.GetIndexCount(s) / 3;
        }
        return n;
    }

    public Bounds Drawn()
    {
        MakeAll();
        var b = new Bounds(Place, Vector3.zero);
        for (int p = 0; p < pieces.Length; p++)
        {
            var m = drawn[p, 0].GetComponent<MeshFilter>().sharedMesh.bounds;
            b.Encapsulate(new Bounds(Place + pieces[p].localPosition + m.center, m.size));
        }
        return b;
    }

    void OnCollisionEnter(Collision hit) => Icebergs.Struck(this, hit);
}
