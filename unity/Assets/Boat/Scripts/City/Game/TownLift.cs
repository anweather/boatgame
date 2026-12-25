using System.Collections.Generic;
using UnityEngine;

// The lift of a kept town in play (-town, PlaceLift): its basket and barrel lifted out of the town's still shapes and drawn by themselves, their ropes drawn as long as they hang; the basket solid, its floor and its sides, moved before the sailor steps, and whoever rides carried with it, so that they stand, look and walk in it as on a floor at rest. It rises once, with whoever begins here; at its head it stands.
[DefaultExecutionOrder(-60)]
public sealed class TownLift : MonoBehaviour
{
    const float SideHigh = 1.05f, Thick = 0.1f, RopeFrom = 3.5f, BarrelRopeFrom = 2.6f;

    PlaceLift lift;
    Transform basket, barrel, basketRope, barrelRope;
    readonly HashSet<Object> made = new();
    float gone = PlaceLift.Lasts;
    float? since;

    public float? SinceItLeft => since;

    public float Hurries => Rides ? PlaceLift.Hurries(gone) : 0f;

    public bool Rides => gone < PlaceLift.Lasts;

    public bool Bears(Vector3 at) => Rides && lift.Holds(at - basket.position);

    public sealed class Shapes
    {
        public PlaceLift lift;
        public KitMesh basket, barrel, rope;

        public static Shapes Of(MadePlace place)
        {
            if (place.lift is not { } lift) return null;
            return new Shapes { lift = lift, basket = Piece(place, lift.basket), barrel = Piece(place, lift.barrel), rope = Rope(place) };
        }

        public static KitMesh Rope(MadePlace place)
        {
            var rope = new KitRecipe(place.key, "a rope", default, true, 1f, 1f, 0);
            rope.near.Add(new KitSolid(SolidShape.Round, PeakParts.Rope, -1, new Vector3(0f, 0.5f, 0f), new Vector3(0.11f, 1f, 0.11f), Quaternion.identity, 0));
            return Laid(rope, 0f);
        }

        public static KitMesh Piece(MadePlace place, string name)
        {
            var (recipe, _, turn) = place.Plan.pieces.Find(p => p.recipe.type == name);
            return Laid(recipe, turn);
        }

        static KitMesh Laid(KitRecipe recipe, float turn)
        {
            var shape = new KitMesh();
            shape.Add(recipe, Vector3.zero, Quaternion.Euler(0f, turn, 0f));
            return shape;
        }
    }

    public void Begin(Shapes shapes)
    {
        lift = shapes.lift;
        basket = Drawn(transform, "The basket", shapes.basket, made);
        barrel = Drawn(transform, "The barrel", shapes.barrel, made);
        basketRope = Drawn(transform, "The basket's rope", shapes.rope, made);
        barrelRope = Drawn(transform, "The barrel's rope", shapes.rope, made);
        float h = lift.half;
        basket.gameObject.AddComponent<Rigidbody>().isKinematic = true;
        Side(new Vector3(0f, -Thick * 0.5f, 0f), new Vector3(2f * h, Thick, 2f * h));
        foreach (float s in new[] { -1f, 1f }) Side(new Vector3(s * h, SideHigh * 0.5f, 0f), new Vector3(Thick, SideHigh, 2f * h));
        Side(new Vector3(0f, SideHigh * 0.5f, -h), new Vector3(2f * h, SideHigh, Thick));
        Stand();
    }

    void Side(Vector3 middle, Vector3 size)
    {
        var box = basket.gameObject.AddComponent<BoxCollider>();
        box.center = middle;
        box.size = size;
    }

    public static Transform Drawn(Transform under, string name, KitMesh shape, HashSet<Object> made)
    {
        var at = new GameObject(name).transform;
        at.SetParent(under, false);
        KitDrawn.Skins(at, name, shape.skins, false);
        foreach (var drawn in at.GetComponentsInChildren<MeshFilter>()) made.Add(drawn.sharedMesh);
        return at;
    }

    public void Take(ILandCrew s)
    {
        gone = 0f;
        since = 0f;
        Stand();
        Physics.SyncTransforms();
        var look = lift.axle - lift.basketAt;
        s.Strand(basket.position + Vector3.up * 0.05f, Mathf.Atan2(-look.x, -look.z) * Mathf.Rad2Deg);
    }

    void Stand()
    {
        basket.localPosition = lift.BasketAt(gone);
        barrel.localPosition = lift.BarrelAt(gone);
        Hang(basketRope, basket.localPosition + Vector3.up * RopeFrom, lift.basketAt.y + RopeFrom);
        Hang(barrelRope, barrel.localPosition + Vector3.up * BarrelRopeFrom, lift.barrelAt.y + BarrelRopeFrom);
    }

    static void Hang(Transform rope, Vector3 from, float to)
    {
        rope.localPosition = from;
        rope.localScale = new Vector3(1f, Mathf.Max(0.01f, to - from.y), 1f);
    }

    void Update()
    {
        using var cost = Cost.Of("TownLift.Update");
        since += GameClock.Step;
        if (!Rides) return;
        var was = basket.position;
        gone = Mathf.Min(PlaceLift.Lasts, gone + GameClock.Step);
        Stand();
        Physics.SyncTransforms();
        if (LandCrew.Mine is { } s && lift.Holds(s.transform.position - was)) s.Carried(basket.position - was);
    }

    void OnDestroy()
    {
        foreach (var o in made) if (o != null) Destroy(o);
    }
}
