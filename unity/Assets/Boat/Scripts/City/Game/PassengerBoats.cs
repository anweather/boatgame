using System.Collections.Generic;
using UnityEngine;

// Which boat somebody comes along on, and where she lies (PassengerInPlay): the crew's raft, a friend's own or the ship, whichever lies at a village's shore with somebody of the crew nearest her, a raised hand before all others, and once they are aboard the one they are on; the ship's gangway while it is down; the shore told of that she lies at and where one steps ashore there; the palms of whoever hauls somebody in; and what of the crew's is meant for somebody over the water.
public sealed partial class PassengerInPlay
{
    Vector3[] UpThePier(HomeVillageAlive home)
    {
        if (!Gangway.LaidTo(raft, out var pier, out var foot, out var head)) return null;
        var way = new List<Vector3>(AshoreWay.ToTheGangway(home.plan, pier.from, pier.way, pier.length, foot));
        way.RemoveRange(0, 2);
        way.Add(head);
        return way.ToArray();
    }

    static float Ground(Vector2 at) => Islands.Instance != null ? Islands.Instance.HeightAt(at) : -100f;

    void ToldLand()
    {
        var weaver = Told.all[PassengerWords.Weaver];
        bool ashore = weaver.shore == PassengerShores.Told && weaver.at is not PassengerIs.Aboard;
        if (Told.goal == 0L || raft == null && !ashore)
        {
            (landed, lands) = (default, false);
            scene.villages[PassengerShores.Told] = null;
            return;
        }
        var lay = ashore ? World.InScene(Told.from) : Flat(raft.transform.position);
        if (World.Distance(World.Of(lay), Told.goalAt) > Told.goalHalf + ToldWithin)
        {
            (landed, lands) = (default, false);
            scene.villages[PassengerShores.Told] = null;
            return;
        }
        if (landed.goal == Told.goal && landed.want == Told.want && (landed.lay - lay).magnitude < Same) return;
        landed = (Told.goal, Told.want, lay);
        lands = PassengerWays.Landing(Ground, lay, World.InScene(Told.goalAt), Told.Want?.kind ?? WantKind.See, out var steps, out var does);
        scene.villages[PassengerShores.Told] = new BareShore(Ground);
        scene.asks[PassengerShores.Told] = new Vector3(steps.x, Ground(steps), steps.y);
        scene.looksAt = new Vector3(does.x, Ground(does), does.y);
    }

    Vector3? Palms(int who)
    {
        Vector3? held = null;
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsSpawned && c.Who == who && !c.IsOwner) held = c.BothHeldOut ? (c.Palm(0, out _) + c.Palm(1, out _)) * 0.5f : c.HandHeldOut ? c.Palm(1, out _) : null;
        if (who == Shared.Me && Crews.Here is { HandHeldOut: true } me && Camera.main is { } eye) held = eye.transform.position + eye.transform.forward * me.ArmsReach - Vector3.up * 0.25f;
        if (held is not { } palms || raft == null) return null;
        var on = raft.transform.InverseTransformPoint(palms);
        return Mathf.Abs(on.x) < PassengerSeats.HalfWide + PalmsWithin && Mathf.Abs(on.z) < PassengerSeats.HalfLong + PalmsWithin && on.y > -0.2f ? palms : null;
    }

    static bool Takes(Boat b) => b != null && !b.Stowed && b.LashedTo == null && (b.IsTheRaft || b.ownRaft || b == OwnRafts.TheShip);

    static float LiesWithin(Boat b) => b != OwnRafts.TheShip ? SameLand : b.Afloat.Alongside ? PierWithin : ShipWithin;

    Boat Lying()
    {
        if (Told.Along >= 0 || Told.all[PassengerWords.Weaver].shore == PassengerShores.Told)
        {
            if (Told.boat.Length == 0) return CityBoats.Raft;
            foreach (var b in Every<Boat>.All)
                if (b != null && !b.Stowed && b.name == Told.boat) return b;
            return null;
        }
        Boat best = null;
        float least = float.PositiveInfinity;
        foreach (var b in Every<Boat>.All)
        {
            if (!Takes(b)) continue;
            var at = Flat(b.transform.position);
            bool lies = false;
            for (int k = 0; k < PassengerShores.Told; k++) lies |= scene.villages[k] != null && (at - Flat(scene.asks[k])).magnitude < LiesWithin(b);
            if (!lies) continue;
            float far = FromTheCrew(at) - (b == raft ? Same : 0f);
            if (far < least) (least, best) = (far, b);
        }
        return best != null ? best : CityBoats.Raft;
    }

    static float FromTheCrew(Vector2 boat)
    {
        float far = float.PositiveInfinity;
        void From(Vector3 feet, bool hand) => far = Mathf.Min(far, (Flat(feet) - boat).magnitude - (hand ? 1000f : 0f));
        if (Crews.Here != null) From(Crews.Here.transform.position, Crews.Here.HandRaised || Crews.Here.HandHeldOut);
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsSpawned && !c.IsOwner) From(c.Feet, c.HandRaised || c.HandHeldOut);
        return far;
    }

    void PutTheToldShore()
    {
        seen.toldHere = 0L;
        seen.asks[PassengerShores.Told] = Told.goalAt;
        if (raft == null || seen.atShore != PassengerShores.Nowhere) return;
        long here = 0L;
        if (Told.goal != 0L && World.Distance(seen.at, Told.goalAt) < Told.goalHalf + ToldWithin) here = Told.goal;
        foreach (var x in seen.told)
            if (here == 0L && World.Distance(seen.at, x.at) < x.half + ToldWithin) here = x.key;
        if (here == 0L) return;
        bool ashore = Ground(Flat(raft.transform.position)) > (theSea.Here ? theSea.Level : 0f) - Grounded;
        foreach (var c in seen.crew) ashore |= !c.aboard && !c.swims && World.Distance(c.at, seen.at) < AshoreWithin;
        var weaver = Told.all[PassengerWords.Weaver];
        bool waits = weaver.shore == PassengerShores.Told && weaver.at != PassengerIs.Aboard, stillThere = waits && lands && World.Distance(seen.at, World.Of(Flat(scene.asks[PassengerShores.Told]))) < AshoreWithin;
        if (waits ? stillThere : ashore && (here != Told.goal || lands)) seen.toldHere = here;
        if (seen.toldHere != 0L && (waits || weaver.at == PassengerIs.Aboard)) seen.otherLand = false;
    }

    int CarriesFor()
    {
        if (seen.atShore == PassengerShores.Near) return PassengerShores.Home;
        if (CrewBook.Here.Asks is { } asks)
            foreach (var a in asks.journal.asks)
                if (a.state == AskState.Taken && Parcels.Is(a)) return PassengerShores.Near;
        if (LooseThings.Instance == null) return PassengerShores.Nowhere;
        foreach (var x in LooseThings.Instance.All)
            if (x != null && x.IsFound && x.State == LooseState.Held && Finds.Of(FoundThings.FindOf(x.Kind)).to != null) return PassengerShores.Near;
        return PassengerShores.Nowhere;
    }
}
