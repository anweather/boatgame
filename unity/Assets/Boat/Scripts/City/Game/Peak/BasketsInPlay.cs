using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// The three baskets of the way up in the played world (WayUpInPlay): what they do the rule says (BasketRides over CloudPeakLift). The host's machine decides; a friend's machine tells it which basket they stand in and how many hands they have on its brake, and goes on between two tellings by the basket's pace. Each machine carries its own player with its own basket, before the player steps, so that one stands, looks and walks in it as on a floor at rest; a friend is shown in the basket as this machine has it (Shared.Rides). The brake is taken with the hands and nothing else: one looks at it and closes a hand. The basket is solid, and its open side is shut by a bar while it is away from its ends.
[DefaultExecutionOrder(-60)]
public sealed class BasketsInPlay : MonoBehaviour
{
    const float SideHigh = 1.05f, Thick = 0.1f, LooksAtIt = 0.72f, TellsOut = 0.1f, TellsRest = 2f, SaysAgain = 1f, ClicksEvery = 3.1f, RingsEvery = 2.2f, SeenWithin = 1600f, HoldsFor = 600f, BrokenFor = 25f;
    static readonly Vector3 Grip = new(0.6f, 1.18f, 0.06f), Pivot = new(0.78f, 0.62f, 0f);

    sealed class Drawn
    {
        public Transform basket, barrel, lever, bar;
        public BoxCollider gate;
        public BasketStage was;
        public float clicked, rung;
    }

    readonly List<BasketOne> crew = new();
    readonly Dictionary<int, (int basket, int hands)> asked = new();
    readonly HashSet<Object> made = new();
    BasketRides rides;
    Drawn[] drawn;
    float[] arrived;
    int mine = -1, held, saidBasket = -1, saidHands;
    float nextTell, nextSay;
    bool pointed;

    static Vector3 Corner => TownInWorld.Instance.Corner;

    public bool Rides => mine >= 0;

    public static BasketsInPlay Begin(Transform way)
    {
        var go = new GameObject("The baskets");
        go.transform.SetParent(way, false);
        return go.AddComponent<BasketsInPlay>();
    }

    void Awake()
    {
        rides = new BasketRides();
        var place = PlaceList.Find(PeakHanging.Key);
        var shapes = TownLift.Shapes.Of(place);
        var basket = Shape(PeakHangingWorks.BasketAlone());
        KitMesh lever = Shape(Lever()), bar = Shape(Bar());
        drawn = new Drawn[rides.all.Length];
        for (int i = 0; i < drawn.Length; i++) drawn[i] = Raised(rides.all[i], basket, shapes.barrel, shapes.rope, lever, bar);
        Shared.BasketAsked = (who, basket_, hands) => asked[who] = (Mathf.Clamp(basket_, -1, drawn.Length - 1), Mathf.Clamp(hands, 0, 2));
        Shared.BasketTold = told => arrived = told;
        Shared.Rides = Ridden;
        FairPlace.Knows(Fair);
        Stand();
    }

    void OnDestroy()
    {
        Shared.BasketAsked = null;
        Shared.BasketTold = null;
        Shared.Rides = null;
        FairPlace.Forgets(Fair);
        if (pointed && LandCrew.Mine is { } me) me.LooseAt = null;
        foreach (var o in made) if (o != null) Destroy(o);
    }

    Vector3? Fair(int who, Vector3 feet) => TownInWorld.Instance != null && rides.NearestLanding(feet - Corner) is { } at ? Corner + at : null;

    static KitMesh Shape(KitRecipe recipe)
    {
        var shape = new KitMesh();
        shape.Add(recipe, Vector3.zero, Quaternion.identity);
        return shape;
    }

    static KitRecipe Lever()
    {
        var r = new KitRecipe(PeakHanging.Key, "the brake's lever", BuildingRole.Street, true, 1f, 1f, 1);
        r.near.Add(new KitSolid(SolidShape.Box, PeakParts.Pale, -1, new Vector3(0f, 0.34f, 0f), new Vector3(0.06f, 0.8f, 0.08f), Quaternion.identity, 0));
        r.near.Add(new KitSolid(SolidShape.Round, PeakParts.Rope, -1, new Vector3(0f, 0.62f, 0f), new Vector3(0.1f, 0.24f, 0.1f), Quaternion.identity, 0));
        r.near.Add(new KitSolid(SolidShape.Box, PeakParts.Dark, -1, new Vector3(0.1f, -0.3f, 0f), new Vector3(0.12f, 0.66f, 0.14f), Quaternion.identity, 0));
        return r;
    }

    static KitRecipe Bar()
    {
        var r = new KitRecipe(PeakHanging.Key, "the basket's bar", BuildingRole.Street, true, 1f, 1f, 1);
        foreach (float y in new[] { 0.5f, 0.98f }) r.near.Add(new KitSolid(SolidShape.Box, PeakParts.Cane, -1, new Vector3(0f, y, 0f), new Vector3(PeakHangingWorks.BasketHalf * 2f + 0.16f, 0.07f, 0.07f), Quaternion.identity, 0));
        return r;
    }

    Transform Laid(Transform under, string name, KitMesh shape)
    {
        var at = new GameObject(name).transform;
        at.SetParent(under, false);
        KitDrawn.Skins(at, name, shape.skins, false);
        foreach (var mesh in at.GetComponentsInChildren<MeshFilter>()) made.Add(mesh.sharedMesh);
        return at;
    }

    Drawn Raised(BasketRide ride, KitMesh basket, KitMesh barrel, KitMesh rope, KitMesh lever, KitMesh bar)
    {
        var p = ride.pitch;
        var d = new Drawn { basket = Laid(transform, "The basket " + p.name, basket), barrel = Laid(transform, "The barrel " + p.name, barrel) };
        d.basket.localRotation = d.barrel.localRotation = Quaternion.Euler(0f, p.Turn, 0f);
        d.lever = Laid(d.basket, "The brake", lever);
        d.lever.localPosition = Pivot;
        d.bar = Laid(d.basket, "The bar", bar);
        d.bar.localPosition = new Vector3(0f, 0f, PeakHangingWorks.BasketHalf);
        Hang(Laid(transform, "The basket's rope " + p.name, rope), p.foot + Vector3.up * PeakPitch.HangsUnder, p.head + Vector3.up * PeakPitch.HangsUnder);
        Hang(Laid(transform, "The barrel's rope " + p.name, rope), p.barrelFoot + Vector3.up * PeakPitch.BarrelUnder, p.barrelHead + Vector3.up * PeakPitch.BarrelUnder);
        d.basket.gameObject.AddComponent<Rigidbody>().isKinematic = true;
        const float h = PeakHangingWorks.BasketHalf;
        Side(d.basket, new Vector3(0f, -Thick * 0.5f, 0f), new Vector3(2f * h, Thick, 2f * h));
        foreach (float s in new[] { -1f, 1f }) Side(d.basket, new Vector3(s * h, SideHigh * 0.5f, 0f), new Vector3(Thick, SideHigh, 2f * h));
        Side(d.basket, new Vector3(0f, SideHigh * 0.5f, -h), new Vector3(2f * h, SideHigh, Thick));
        d.gate = Side(d.basket, new Vector3(0f, SideHigh * 0.5f, h), new Vector3(2f * h, SideHigh, Thick));
        return d;
    }

    static void Hang(Transform rope, Vector3 from, Vector3 to)
    {
        rope.localPosition = from;
        rope.localRotation = Quaternion.FromToRotation(Vector3.up, to - from);
        rope.localScale = new Vector3(1f, (to - from).magnitude, 1f);
    }

    static BoxCollider Side(Transform of, Vector3 middle, Vector3 size)
    {
        var box = of.gameObject.AddComponent<BoxCollider>();
        box.center = middle;
        box.size = size;
        return box;
    }

    (Vector3 on, Vector3 within)? Ridden(Vector3 place)
    {
        if (TownInWorld.Instance == null) return null;
        foreach (var r in rides.all)
            if (r.pitch.Rides(place - Corner, r.lift.climbed) is { } within) return (Corner + r.Basket, within);
        return null;
    }

    static bool Afoot(ILandCrew s) => s != null && !s.Aboard && !s.Swimming && !s.Diving && !s.Hanging;

    void Hands(ILandCrew s)
    {
        if (s == null) return;
        if (pointed) s.LooseAt = null;
        pointed = false;
        int now = 0;
        var eye = Camera.main;
        if (mine >= 0 && eye != null && s.HandsEmpty)
        {
            var grip = drawn[mine].basket.TransformPoint(Grip);
            bool looks = Vector3.Dot(eye.transform.forward, (grip - eye.transform.position).normalized) > LooksAtIt;
            if ((looks || held > 0) && s.LooseAt == null)
            {
                s.LooseAt = grip;
                pointed = true;
                now = (s.Down(0) ? 1 : 0) + (s.Down(1) ? 1 : 0);
            }
            if (now > held) s.Touch(drawn[mine].lever, Quaternion.Inverse(drawn[mine].lever.localRotation) * (Grip - Pivot), HoldsFor);
        }
        if (now < held && now == 0 && mine >= 0) s.Touch(drawn[mine].lever, Grip - Pivot, 0f);
        held = now;
        if (!Shared.Crew || mine == saidBasket && held == saidHands && !GameClock.Reached(nextSay)) return;
        (saidBasket, saidHands, nextSay) = (mine, held, GameClock.Next(SaysAgain));
        Shared.Send.BasketHand(mine, held);
    }

    void Crew(ILandCrew s)
    {
        crew.Clear();
        if (Afoot(s)) crew.Add(new BasketOne { who = Shared.Me, basket = mine, hands = held, feet = s.transform.position - Corner });
        foreach (var c in Crews.Shared)
        {
            if (!Crews.Alive(c) || !c.IsSpawned || c.IsOwner || c.InWater || c.Deck != null) continue;
            var (basket, hands) = asked.TryGetValue(c.Who, out var told) ? told : (-1, 0);
            crew.Add(new BasketOne { who = c.Who, basket = basket, hands = hands, feet = basket >= 0 ? rides.all[basket].Basket : c.Feet - Corner });
        }
    }

    void Update()
    {
        using var cost = Cost.Of("BasketsInPlay.Update");
        if (TownInWorld.Instance == null) return;
        var s = LandCrew.Mine;
        float dt = GameClock.Step;
        mine = Afoot(s) ? rides.In(s.transform.position - Corner) : -1;
        var was = mine >= 0 ? drawn[mine].basket.position : Vector3.zero;
        Hands(s);
        if (Shared.Crew)
        {
            if (arrived != null && !rides.Hears(arrived)) Debug.LogError($"BASKET what the host told would not be heard: {arrived.Length} numbers");
            rides.Follows(dt);
        }
        else
        {
            Crew(s);
            rides.Step(dt, crew);
            Tell();
        }
        arrived = null;
        Stand();
        if (mine >= 0 && drawn[mine].basket.position != was)
        {
            Physics.SyncTransforms();
            s.Carried(drawn[mine].basket.position - was);
        }
        Heard();
    }

    void Tell()
    {
        if (!Shared.Together || !Shared.Keeper || !GameClock.Reached(nextTell)) return;
        nextTell = GameClock.Next(rides.Busy ? TellsOut : TellsRest);
        Shared.Send.BasketSaid(rides.Told());
    }

    void Stand()
    {
        var eye = Camera.main != null ? Camera.main.transform.position - transform.position : Vector3.zero;
        for (int i = 0; i < drawn.Length; i++)
        {
            var (r, d) = (rides.all[i], drawn[i]);
            var at = r.Basket;
            if (d.basket.localPosition != at) d.basket.localPosition = at;
            d.barrel.localPosition = r.Barrel;
            bool there = !(r.stage == BasketStage.Mends && r.since < BrokenFor) && (r.Barrel - eye).sqrMagnitude < SeenWithin * SeenWithin;
            if (d.barrel.gameObject.activeSelf != there) d.barrel.gameObject.SetActive(there);
            if (d.gate.enabled != r.Shut) d.gate.enabled = r.Shut;
            if (d.bar.gameObject.activeSelf != r.Shut) d.bar.gameObject.SetActive(r.Shut);
            int hands = i == mine ? Mathf.Max(held, r.hands) : r.hands;
            d.lever.localRotation = Quaternion.Slerp(d.lever.localRotation, Quaternion.Euler(0f, 0f, hands >= 2 ? 24f : hands == 1 ? 12f : -10f), 1f - Mathf.Exp(-GameClock.Step / 0.09f));
        }
    }

    void Heard()
    {
        for (int i = 0; i < drawn.Length; i++)
        {
            var (r, d) = (rides.all[i], drawn[i]);
            var at = transform.position + r.Basket + Vector3.up * PeakPitch.HangsUnder;
            if (r.stage != d.was) Turned(r, at, d.was);
            d.was = r.stage;
            if (r.Moves && Mathf.Abs(r.lift.climbed - d.clicked) > ClicksEvery)
            {
                d.clicked = r.lift.climbed;
                Sounds.Once("Peg: knock", at, 0.22f + 0.02f * Mathf.Abs(r.lift.pace), 0.8f + 0.03f * Mathf.Abs(r.lift.pace), 1.5f, 40f);
            }
            if (!r.Warns || !GameClock.Reached(d.rung)) continue;
            d.rung = GameClock.Next(RingsEvery);
            Sounds.Once("Bell: rung", transform.position + (r.up ? r.pitch.head : r.pitch.foot) + Vector3.up * 3f, 0.9f, 1.15f, 30f, 260f);
        }
    }

    void Turned(BasketRide r, Vector3 at, BasketStage was)
    {
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "BASKET {0}: {1}, {2:0} m up at {3:0.0} m/s, {4} in it, {5} hands", r.pitch.name, r.stage, r.lift.climbed, r.lift.pace, r.lift.riders, r.hands));
        if (r.stage == BasketStage.Fills)
        {
            Sounds.Once("Door: bar", at, 0.7f, 1f, 2f, 40f);
            Sounds.Once("Ice: trickle", transform.position + (r.up ? r.pitch.barrelHead : r.pitch.barrelFoot), 1f, 0.9f, 12f, 200f);
        }
        if (was is not (BasketStage.Runs or BasketStage.Comes) || r.Moves) return;
        if (r.stage == BasketStage.Mends) Sounds.Once("Pole: strike", transform.position + r.Barrel, 1f, 0.7f, 8f, 260f);
        else Sounds.Once(r.ended == CloudPeakLift.End.Bumps ? "Pole: fend" : "Peg: knock", at, 0.9f, 0.8f, 3f, 80f);
    }
}
