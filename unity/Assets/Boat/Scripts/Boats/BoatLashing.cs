// Boats lashed into one craft with beams (R28, out of Boat): the lash, the beams' load and their snapping, a lashed boat's own body held still under the root's, and its keel laid under the root so both hulls ground.
using System.Collections.Generic;
using UnityEngine;

public sealed class BoatLashing
{
    readonly Boat boat;

    public BoatLashing(Boat boat) { this.boat = boat; }

    public readonly List<Boat> Lashed = new();
    public readonly List<Beam> Beams = new();

    public const float KeelInset = 0.99f;

    readonly Dictionary<Boat, Vector3> lastPointVelocity = new();
    internal readonly Dictionary<Collider, Boat> keels = new();
    internal Vector3 groundPush;
    Rigidbody heldBody;
    MeshCollider keel;

    public int BeamsTo(Boat other)
    {
        int n = 0;
        foreach (var beam in Beams) if (beam.other == other) n++;
        return n;
    }

    internal void Jumped()
    {
        lastPointVelocity.Clear();
        foreach (var beam in Beams)
        {
            beam.Age = 0f;
            beam.Load = 0f;
        }
    }

    internal void Strain(float dt)
    {
        var body = boat.Body;
        if (body.isKinematic)
        {
            Jumped();
            return;
        }
        foreach (var b in Lashed)
        {
            if (!b.Lashing.OnRootsBody)
            {
                lastPointVelocity.Remove(b);
                continue;
            }
            var at = b.transform.TransformPoint(b.Afloat.dryCentre);
            var v = body.GetPointVelocity(at);
            var accel = lastPointVelocity.TryGetValue(b, out var last) ? (v - last) / dt : Vector3.zero;
            lastPointVelocity[b] = v;
            float m = b.design.mass + b.Bilge.Mass;
            var pushed = b.Hull.Force + b.Sail.Force + m * Physics.gravity + b.Lashing.groundPush;
            b.Lashing.groundPush = Vector3.zero;
            var held = m * accel - pushed;
            float span = Mathf.Abs(b.transform.localPosition.x);
            int n = 0;
            foreach (var beam in Beams) if (beam.other == b) n++;
            if (n == 0) continue;
            float bending = Mathf.Abs(Vector3.Dot(held, boat.transform.up)) * span / n;
            foreach (var beam in Beams)
            {
                if (beam.other != b) continue;
                beam.Age += dt;
                if (beam.Age > Beam.Settle) beam.Load = Mathf.Lerp(beam.Load, bending, Mathf.Clamp01(dt / 0.3f));
            }
        }
        for (int i = 0; i < Beams.Count; i++)
        {
            if (Beams[i].Strain < 1f) continue;
            Snap(Beams[i]);
            break;
        }
    }

    public static (bool done, string said) Lash(Boat a, Boat b)
    {
        if (a == null || b == null || a == b) return (false, "");
        if (BoatRope.RopedTo(a) == b || BoatRope.RopedTo(b) == a)
        {
            var roped = BoatRope.RopedTo(a) == b ? a : b;
            BoatRope.CastOff(roped, "cast off by a hand");
            return (true, $"Cast off: the {roped.design.name}'s ropes let go.");
        }
        if (a.LashedTo == null && b.LashedTo == null && (LashPlan.Roped(a.design, b.design) || LashPlan.Roped(b.design, a.design)))
        {
            var heavy = LashPlan.Roped(a.design, b.design) ? a : b;
            var light = heavy == a ? b : a;
            if (BoatRope.RopedTo(light) != null) return (false, $"The {light.design.name} is roped to another already.");
            var at = heavy.transform.InverseTransformPoint(light.transform.position);
            if (Mathf.Abs(at.x) > LashPlan.Farthest(heavy.design, light.design) || Mathf.Abs(at.z) > heavy.design.length * 0.6f) return (false, "Too far apart: bring them alongside.");
            Rope(heavy, light, LashPlan.Placed(heavy.design, light.design, at));
            return (true, $"Roped alongside: the {light.design.name} rides beside the {heavy.design.name}.");
        }
        var root = a.Root;
        if (b.Root == root)
        {
            var other = a == root ? b : b == root ? a : null;
            if (other == null) return (false, "Lash each hull to the middle one.");
            int n = root.Lashing.BeamsTo(other);
            if (n >= LashPlan.MostBeams) return (false, "No room for another beam.");
            root.Lashing.AddBeam(other);
            return (true, $"Another beam: {n + 1} hold them now.");
        }
        Boat keep = root, join = b;
        if (b.Root.Lashing.Lashed.Count > 0 || b.LashedTo != null)
        {
            if (root.Lashing.Lashed.Count > 0) return (false, "Both are lashed up already.");
            keep = b.Root;
            join = a;
        }
        var p = keep.transform.InverseTransformPoint(join.transform.position);
        float apart = Mathf.Abs(p.x);
        if (apart > LashPlan.Farthest(keep.design, join.design) || Mathf.Abs(p.z) > keep.design.length * 0.6f) return (false, "Too far apart: bring them alongside.");
        if (Vector3.Angle(Flat(keep.transform.forward), Flat(join.transform.forward)) > 35f) return (false, "Bring them alongside, pointing the same way.");
        var placed = LashPlan.Placed(keep.design, join.design, p);
        foreach (var l in keep.Lashing.Lashed)
            if (Mathf.Sign(l.transform.localPosition.x) == Mathf.Sign(placed.x)) return (false, "A hull is lashed on that side already.");
        keep.Lashing.Take(join, placed);
        return (true, $"Lashed: the {keep.design.name} and the {join.design.name} move as one. One beam is weak: lash another.");
    }

    static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z).normalized;

    public static bool Restore(Boat keep, Boat join, int beams)
    {
        if (keep == null || join == null || keep == join) return false;
        if (LashPlan.Roped(keep.design, join.design))
        {
            if (BoatRope.RopedTo(join) == keep) return true;
            if (join.LashedTo != null || join.Lashing.Lashed.Count > 0 || BoatRope.RopedTo(join) != null) return false;
            var at = keep.transform.InverseTransformPoint(join.transform.position);
            float reach = LashPlan.Farthest(keep.design, join.design);
            at.x = Mathf.Clamp(at.x, -reach, reach);
            Rope(keep, join, LashPlan.Placed(keep.design, join.design, at));
            return true;
        }
        if (join.LashedTo == null)
        {
            if (join.Lashing.Lashed.Count > 0 || keep.LashedTo != null) return false;
            var p = keep.transform.InverseTransformPoint(join.transform.position);
            float far = LashPlan.Farthest(keep.design, join.design);
            p.x = Mathf.Clamp(p.x, -far, far);
            var placed = LashPlan.Placed(keep.design, join.design, p);
            foreach (var l in keep.Lashing.Lashed)
                if (Mathf.Sign(l.transform.localPosition.x) == Mathf.Sign(placed.x)) placed.x = -placed.x;
            keep.Lashing.Take(join, placed);
        }
        else if (join.LashedTo != keep) return false;
        while (keep.Lashing.BeamsTo(join) < Mathf.Min(beams, LashPlan.MostBeams)) keep.Lashing.AddBeam(join);
        return true;
    }

    static void Rope(Boat keep, Boat join, Vector3 placed)
    {
        keep.Afloat.Stir();
        join.Afloat.Stir();
        var at = keep.transform.TransformPoint(placed);
        var turned = Quaternion.LookRotation(Flat(keep.transform.forward), Vector3.up);
        join.transform.SetPositionAndRotation(at, turned);
        if (join.Body != null && !join.Body.isKinematic)
        {
            join.Body.position = at;
            join.Body.rotation = turned;
            join.Body.linearVelocity = keep.Body != null ? keep.Body.GetPointVelocity(at) : Vector3.zero;
            join.Body.angularVelocity = Vector3.zero;
        }
        join.Sharing.Jump(at, turned);
        BoatRope.Tie(keep, join, placed);
    }

    void Take(Boat b, Vector3 placed)
    {
        boat.Afloat.Stir();
        b.Afloat.Stir();
        var theirs = b.Lashing;
        if (b.Sharing.Shared == null) Object.DestroyImmediate(b.Body);
        else theirs.HoldOwnBody(boat, true);
        b.transform.SetParent(boat.transform, true);
        b.transform.SetLocalPositionAndRotation(placed, Quaternion.identity);
        if (theirs.heldBody != null) theirs.KeelUnder(boat);
        b.Sharing.Jump(b.transform.position, b.transform.rotation);
        b.Body = boat.Body;
        b.forces = new UnityBody(boat.Body, b.transform);
        b.Step.body = b.forces;
        b.Hull.Attach(boat.Body);
        b.LashedTo = boat;
        Lashed.Add(b);
        AddBeam(b);
    }

    public const float Thick = 0.12f;

    void AddBeam(Boat b)
    {
        int n = BeamsTo(b);
        var at = LashPlan.BeamAt(boat.design, b.design, b.transform.localPosition, n);
        var made = new Beam(boat, b, at.z, LashPlan.Strength(boat.beamStrength, b.design, b.transform.localPosition.x));
        float length = Mathf.Abs(b.transform.localPosition.x) + 0.6f;
        made.look = BoatLook.Round(boat.transform, "Beam", BuildingKit.Of(KitLook.Log) is { } log ? log : boat.trimMaterial, at, Thick, length, Quaternion.Euler(0f, 0f, 90f));
        var lashings = new GameObject("Lashings").transform;
        lashings.SetParent(made.look, false);
        lashings.localScale = new Vector3(1f / Thick, 2f / length, 1f / Thick);
        var turns = new System.Collections.Generic.List<BuiltParts.Part>();
        var across = Quaternion.Inverse(made.look.localRotation);
        float side = Mathf.Sign(b.transform.localPosition.x);
        foreach (var q in new[] { new Vector3(side * HullShape.HalfWidth(boat.design, at.z), at.y, at.z), new Vector3(b.transform.localPosition.x, at.y, at.z) })
            BuiltParts.Turns(turns, across * (q - at), Quaternion.Euler(-90f, 0f, 0f), Thick, RaftParts.BeamTurns);
        PartsDrawn.Draw(lashings, "Lashing", ShipMesh.Build(turns), boat.RopeLook);
        Beams.Add(made);
    }

    void Snap(Beam beam)
    {
        Beams.Remove(beam);
        Drop(beam.look);
        int left = BeamsTo(beam.other);
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "BEAM snapped between the {0} and the {1} at {2:0.0} s, {3} left", boat.design.name, beam.other.design.name, GameClock.Time, left));
        if (left == 0)
        {
            CutLoose(beam.other);
            boat.Tell($"The last beam snapped: the {beam.other.design.name} is loose!");
        }
        else boat.Tell($"A beam snapped! {left} left.");
    }

    public void LetAllGo()
    {
        for (int i = Beams.Count - 1; i >= 0; i--)
            if (Beams[i].look != null) Object.Destroy(Beams[i].look.gameObject);
        Beams.Clear();
        for (int i = Lashed.Count - 1; i >= 0; i--) CutLoose(Lashed[i]);
    }

    void CutLoose(Boat b)
    {
        var body = boat.Body;
        var v = body.GetPointVelocity(b.transform.position);
        Lashed.Remove(b);
        lastPointVelocity.Remove(b);
        b.transform.SetParent(null, true);
        b.LashedTo = null;
        var theirs = b.Lashing;
        if (theirs.heldBody != null) theirs.HoldOwnBody(boat, false);
        else if (b.TryGetComponent(out Rigidbody own)) b.Body = own;
        else b.Body = b.gameObject.AddComponent<Rigidbody>();
        b.forces = new UnityBody(b.Body, b.transform);
        b.Step.body = b.forces;
        b.Afloat.SetUpBody();
        b.Body.isKinematic = false;
        b.Body.linearVelocity = v;
        b.Body.angularVelocity = body.angularVelocity;
        b.Hull.Attach(b.Body);
    }

    void HoldOwnBody(Boat root, bool hold)
    {
        var own = hold ? boat.Body : heldBody;
        if (hold)
        {
            own.linearVelocity = Vector3.zero;
            own.angularVelocity = Vector3.zero;
            own.interpolation = RigidbodyInterpolation.None;
            own.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
            own.isKinematic = true;
            heldBody = own;
        }
        else
        {
            boat.Body = own;
            heldBody = null;
            DropKeel(root);
        }
        foreach (var mine in boat.GetComponentsInChildren<Collider>(true))
        {
            if (mine.attachedRigidbody != own) continue;
            foreach (var theirs in root.GetComponentsInChildren<Collider>(true))
                if (theirs.attachedRigidbody == root.Body) Physics.IgnoreCollision(mine, theirs, hold);
        }
    }

    void KeelUnder(Boat root)
    {
        if (keel != null || !boat.TryGetComponent(out MeshCollider hull)) return;
        var go = new GameObject("Lashed hull's keel");
        go.layer = boat.gameObject.layer;
        go.transform.SetParent(root.transform, false);
        go.transform.SetLocalPositionAndRotation(boat.transform.localPosition, boat.transform.localRotation);
        go.transform.localScale = Vector3.one * KeelInset;
        keel = go.AddComponent<MeshCollider>();
        keel.sharedMesh = hull.sharedMesh;
        keel.convex = true;
        keel.sharedMaterial = hull.sharedMaterial;
        root.Lashing.keels[keel] = boat;
        foreach (var mine in boat.GetComponentsInChildren<Collider>(true))
            if (mine.attachedRigidbody == heldBody) Physics.IgnoreCollision(mine, keel, true);
        foreach (var other in root.Lashing.Lashed)
            if (other != boat && other.Lashing.heldBody != null)
                foreach (var theirs in other.GetComponentsInChildren<Collider>(true))
                    if (theirs.attachedRigidbody == other.Lashing.heldBody) Physics.IgnoreCollision(theirs, keel, true);
    }

    void DropKeel(Boat root)
    {
        if (keel == null) return;
        root.Lashing.keels.Remove(keel);
        keel.enabled = false;
        Object.Destroy(keel.gameObject);
        keel = null;
    }

    public bool OnRootsBody => boat.LashedTo != null && boat.Body == boat.LashedTo.Body;

    public void RunLashed()
    {
        var root = boat.LashedTo;
        if (root == null || OnRootsBody || boat.Body == null) return;
        HoldOwnBody(root, true);
        boat.transform.SetLocalPositionAndRotation(LashPlan.Placed(root.design, boat.design, boat.transform.localPosition), Quaternion.identity);
        KeelUnder(root);
        boat.Body = root.Body;
        boat.forces = new UnityBody(root.Body, boat.transform);
        boat.Step.body = boat.forces;
        boat.Hull.Attach(root.Body);
        root.Lashing.Jumped();
    }

    public void ShowOnly()
    {
        var root = boat.LashedTo;
        if (root == null || heldBody == null) return;
        var own = heldBody;
        HoldOwnBody(root, false);
        own.isKinematic = true;
        boat.forces = new UnityBody(own, boat.transform);
        boat.Step.body = boat.forces;
        boat.Hull.Attach(own);
    }

    internal void ShowLashed(Boat root, int beams)
    {
        if (heldBody != null && boat.LashedTo != root) ShowOnly();
        if (boat.LashedTo != null && boat.LashedTo != root)
        {
            var was = boat.LashedTo.Lashing;
            for (int i = was.Beams.Count - 1; i >= 0; i--)
            {
                if (was.Beams[i].other != boat) continue;
                if (was.Beams[i].look != null) Object.Destroy(was.Beams[i].look.gameObject);
                was.Beams.RemoveAt(i);
            }
            was.Lashed.Remove(boat);
            boat.transform.SetParent(null, true);
            boat.LashedTo = null;
        }
        if (root == null) return;
        var theirs = root.Lashing;
        if (boat.LashedTo == null)
        {
            boat.transform.SetParent(root.transform, true);
            boat.LashedTo = root;
            theirs.Lashed.Add(boat);
        }
        while (theirs.BeamsTo(boat) < beams) theirs.AddBeam(boat);
        for (int i = theirs.Beams.Count - 1; i >= 0 && theirs.BeamsTo(boat) > beams; i--)
        {
            if (theirs.Beams[i].other != boat) continue;
            if (theirs.Beams[i].look != null) Object.Destroy(theirs.Beams[i].look.gameObject);
            theirs.Beams.RemoveAt(i);
        }
    }

    static void Drop(Transform piece)
    {
        if (piece == null) return;
        piece.SetParent(null, true);
        piece.gameObject.AddComponent<Rigidbody>().mass = Beam.Mass;
        piece.gameObject.AddComponent<CapsuleCollider>();
        Object.Destroy(piece.gameObject, 8f);
    }
}
