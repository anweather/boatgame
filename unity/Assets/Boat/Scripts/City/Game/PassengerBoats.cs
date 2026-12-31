using System.Collections.Generic;
using UnityEngine;

// Which boat somebody comes along on, and where she lies (PassengerInPlay): the crew's raft, a friend's own or the ship, whichever lies at a village's shore with somebody of the crew nearest her, a raised hand before all others, and once they are aboard the one they are on; the ship's gangway while it is down; the shore the crew has come to with no boat that can take anybody (TooSmallAt); who is out of bed; the shore told of that she lies at ; whoever hauls somebody in, bent down to them (BentDown); and what of the crew's is meant for somebody over the water.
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

    static float Ground(Vector2 at) => Isles != null ? Isles.HeightAt(at) : -100f;

    void ToldLand()
    {
        var goer = Told.all[Told.OnAShore];
        if (goer.shore != PassengerShores.Told || goer.at == PassengerIs.Aboard || Told.on == null)
        {
            scene.villages[PassengerShores.Told] = null;
            return;
        }
        scene.villages[PassengerShores.Told] ??= new BareShore(Ground);
        scene.asks[PassengerShores.Told] = OnTheGround(World.InScene(Told.on.From));
        scene.looksAt = OnTheGround(World.InScene(Told.on.To));
    }

    static Vector3 OnTheGround(Vector2 at) => new(at.x, Ground(at), at.y);

    BentDown.Bend? Bends(int who)
    {
        if (shown == null || Told.hauledBy != who || shown.HaulingHands(GameClock.World) is not { } at) return null;
        return new BentDown.Bend(at.left, at.right, at.inboard, at.share);
    }

    static bool Takes(Boat b) => b != null && !b.Stowed && b.LashedTo == null && (b.IsTheRaft || b.ownRaft || b == OwnRafts.TheShip);

    static float LiesWithin(Boat b) => b != OwnRafts.TheShip ? SameLand : b.Afloat.Alongside ? PassengerPlaces.PierWithin : PassengerPlaces.ShipWithin;

    Boat Lying()
    {
        if (Told.Along >= 0 || Told.all[Told.OnAShore].shore == PassengerShores.Told)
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

    public const float NotFarOff = 900f, CameBy = 60f;

    int TooSmallAt()
    {
        if (seen.atShore != PassengerShores.Nowhere) return PassengerShores.Nowhere;
        foreach (var b in Every<Boat>.All)
        {
            if (b == null || b.Stowed || b.LashedTo != null || Takes(b)) continue;
            var at = Flat(b.transform.position);
            for (int k = 0; k < PassengerShores.Told; k++)
                if (scene.villages[k] != null && (at - Flat(scene.asks[k])).magnitude < SameLand && FromTheCrew(at) < CameBy && !OneThatTakesLiesNear(k)) return k;
        }
        return PassengerShores.Nowhere;
    }

    bool OneThatTakesLiesNear(int shore)
    {
        foreach (var b in Every<Boat>.All)
            if (Takes(b) && (Flat(b.transform.position) - Flat(scene.asks[shore])).magnitude < NotFarOff) return true;
        return false;
    }

    void WhoIsUp()
    {
        for (int who = 0; who < PassengerWords.Many; who++) seen.up[who] = PassengerPlaces.IsUp(scene, Told, who);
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
        var goer = Told.all[Told.OnAShore];
        bool waits = goer.shore == PassengerShores.Told && goer.at != PassengerIs.Aboard, stillThere = waits && Told.on != null && World.Distance(seen.at, World.Of(Flat(scene.asks[PassengerShores.Told]))) < AshoreWithin;
        if (waits ? stillThere : ashore) seen.toldHere = here;
        if (seen.toldHere != 0L && (waits || goer.at == PassengerIs.Aboard)) seen.otherLand = false;
    }

    int CarriesFor()
    {
        if (seen.atShore == PassengerShores.Near) return PassengerShores.Home;
        if (CrewBook.Here.Asks is { } asks)
            foreach (var a in asks.journal.asks)
                if (a.state == AskState.Taken && Parcels.Is(a)) return PassengerShores.Near;
        if (LooseThings.Instance is not { } things || things == null) return PassengerShores.Nowhere;
        foreach (var x in things.All)
            if (x != null && x.IsFound && x.State == LooseState.Held && Finds.Of(FoundThings.FindOf(x.Kind)).to != null) return PassengerShores.Near;
        return PassengerShores.Nowhere;
    }
}
