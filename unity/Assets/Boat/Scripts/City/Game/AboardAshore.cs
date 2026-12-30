using UnityEngine;

// The half of AboardInPlay that finds the shore her ship lies by: told to the machine that decides when only a friend's sees that land, and walked to by the village's people once she lies still.
public sealed partial class AboardInPlay : IRemembersTime
{
    public void ClockWentBack(double was, double now) => noShoreUntil = double.NegativeInfinity;

    void TellTheShore()
    {
        if (!GameClock.Reached(nextLook)) return;
        nextLook = GameClock.Next(LooksEvery);
        var land = Landing(Ship);
        if (land.there && Height(World.InScene(land.shore)) >= Unraised) Shared.TellPlace(LandingTold.Key(seed), LandingTold.Of(land, Height).Text());
    }

    LandedBy Landing(Boat ship)
    {
        if (ship == null || Told.Count(CarriedAt.Aboard) + Told.Count(CarriedAt.Landing) == 0 || ship.Afloat.Alongside || !ship.Afloat.Resting && ship.Body.linearVelocity.magnitude > StillUnder) return default;
        var at = ship.transform.position;
        if (EveningDoorPlace.Off(World.Of(new Vector2(at.x, at.z))) > EveningDoorPlace.Half) return default;
        var off = World.InScene(Told.land.shore) - new Vector2(at.x, at.z);
        if (Told.land.there && off.magnitude < AshoreWay.Farthest)
        {
            var same = Told.land;
            same.side = Vector2.Dot(off, new Vector2(ship.transform.right.x, ship.transform.right.z)) >= 0f ? 1 : -1;
            return same;
        }
        if (Shared.Keeper && ToldShore() is { } friends && Height(World.InScene(friends.land.shore)) < Unraised && friends.Within(World.Of(new Vector2(at.x, at.z)))) return friends.land;
        float turned = ship.transform.eulerAngles.y;
        if ((at - noShoreFrom).sqrMagnitude < 1f && Mathf.Abs(Mathf.DeltaAngle(turned, noShoreTurned)) < 2f && GameClock.World < noShoreUntil) return default;
        if (!AshoreWay.Find(at, turned, Height, out var land))
        {
            WentBack.Tells(this);
            (noShoreFrom, noShoreTurned, noShoreUntil) = (at, turned, GameClock.World + NoShoreFor);
            return default;
        }
        land.shore = World.Of(land.shore);
        return land;
    }
}
