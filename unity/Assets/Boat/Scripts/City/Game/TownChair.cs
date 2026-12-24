using System.Collections.Generic;
using UnityEngine;

// The chair a kept town hangs over a gap (PlaceChair; the crown's ferry chair), in play: its shape lifted out of the town's still ones and hung where the world's clock has it, so that friends see it in one place with nothing sent; its floor, its back and its sides solid, a bar over its open side while it is under way; whoever stands in it carried with it, and its two ropes drawn from the gallows to its wheel. Moved before the sailors' bodies are.
[DefaultExecutionOrder(-60)]
public sealed class TownChair : MonoBehaviour
{
    const float High = 1f, Thick = 0.08f;

    PlaceChair chair;
    PlaceChair.Hung hung;
    Transform seat;
    readonly Transform[] ropes = new Transform[2];
    BoxCollider bar;
    readonly HashSet<Object> made = new();

    public sealed class Shapes
    {
        public PlaceChair chair;
        public KitMesh seat, rope;

        public static Shapes Of(MadePlace place) => place.chair is not { } chair ? null : new Shapes { chair = chair, seat = TownLift.Shapes.Piece(place, chair.piece), rope = TownLift.Shapes.Rope(place) };
    }

    public void Begin(Shapes shapes)
    {
        chair = shapes.chair;
        seat = TownLift.Drawn(transform, "The chair", shapes.seat, made);
        for (int i = 0; i < ropes.Length; i++) ropes[i] = TownLift.Drawn(transform, "The chair's rope", shapes.rope, made);
        seat.gameObject.AddComponent<Rigidbody>().isKinematic = true;
        float w = chair.wide, d = chair.deep;
        Side(new Vector3(0f, -Thick * 0.5f, 0f), new Vector3(w, Thick, d));
        Side(new Vector3(0f, High * 0.5f, d * 0.5f), new Vector3(w, High, Thick));
        foreach (float s in new[] { -0.5f, 0.5f }) Side(new Vector3(s * w, High * 0.5f, 0f), new Vector3(Thick, High, d));
        bar = Side(new Vector3(0f, High * 0.5f, -d * 0.5f), new Vector3(w, High, Thick));
        Hang(chair.At(GameClock.World));
    }

    BoxCollider Side(Vector3 middle, Vector3 size)
    {
        var box = seat.gameObject.AddComponent<BoxCollider>();
        box.center = middle;
        box.size = size;
        return box;
    }

    void Hang(PlaceChair.Hung now)
    {
        hung = now;
        seat.localPosition = now.at;
        seat.localRotation = now.Turn;
        bar.enabled = chair.Barred(now);
        var ends = chair.Ropes(now);
        for (int i = 0; i < ropes.Length; i++)
        {
            var along = ends[i].b - ends[i].a;
            ropes[i].localPosition = ends[i].a;
            ropes[i].localRotation = Quaternion.FromToRotation(Vector3.up, along);
            ropes[i].localScale = new Vector3(0.5f, along.magnitude, 0.5f);
        }
    }

    void Update()
    {
        using var cost = Cost.Of("TownChair.Update");
        if (chair == null) return;
        var was = hung;
        Hang(chair.At(GameClock.World));
        if (!was.Moves && !hung.Moves) return;
        Physics.SyncTransforms();
        if (LandCrew.Mine is not { } s || s.Aboard) return;
        var feet = s.transform.position - transform.position;
        if (chair.Holds(was, feet)) s.Carried(PlaceChair.Borne(was, hung, feet));
    }

    void OnDestroy()
    {
        foreach (var o in made) if (o != null) Destroy(o);
    }
}
