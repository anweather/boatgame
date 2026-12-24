using UnityEngine;

// A boat laid somewhere by a two-player run, on every copy at once: her body and what is drawn of her moved together, stopped, and the other copies told to jump with her.
public static class RunBoats
{
    public static void LayOffDock(Boat raft)
    {
        var way = RunPlaces.Seaward(Village.Instance.seed);
        LayUpright(raft, way * RunPlaces.OffDock, new Vector3(way.z, 0f, -way.x));
    }

    public static void LayUpright(Boat raft, Vector3 fromDock, Vector3 facing)
    {
        var at = Village.Instance.DockHead + fromDock;
        at.y = RunPlaces.Afloat;
        var turn = Quaternion.LookRotation(facing, Vector3.up);
        LetLoose(raft);
        raft.Sail.set = 0f;
        MoveStopped(raft, at, turn);
        Tell(raft, at, turn);
    }

    public static void LayRiding(Boat raft, Vector3 at, Quaternion turn)
    {
        LetLoose(raft);
        raft.Sail.set = 0f;
        MoveStopped(raft, at, turn);
        raft.Afloat.LayOnSeaAgain();
        Tell(raft, at, turn);
    }

    public static void LayLevel(Boat raft, Vector3 at, Vector3 facing)
    {
        var sea = SeaInScene.Handed;
        at = raft.Afloat.Floating(sea, at);
        var turn = raft.Afloat.Level(sea, at, Quaternion.LookRotation(facing, Vector3.up));
        LetLoose(raft);
        MoveStopped(raft, at, turn);
        raft.Afloat.LayOnSeaAgain();
        Tell(raft, at, turn);
    }

    public static Vector3 LayFloating(Boat boat, Vector3 at, Quaternion turn)
    {
        at = boat.Afloat.Floating(SeaInScene.Handed, at);
        Stop(boat);
        boat.Sail.set = 0f;
        Move(boat, at, turn);
        Tell(boat, at, turn);
        return at;
    }

    public static void LayAwake(Boat boat, Vector3 at, Quaternion turn)
    {
        boat.Body.isKinematic = false;
        LayFloating(boat, at, turn);
    }

    public static void Steer(Boat raft, float offWind)
    {
        var pilot = raft.GetComponent<Autopilot>();
        if (pilot == null) pilot = raft.gameObject.AddComponent<Autopilot>();
        pilot.offWind = offWind;
        pilot.enabled = true;
    }

    static void MoveStopped(Boat boat, Vector3 at, Quaternion turn)
    {
        Move(boat, at, turn);
        Stop(boat);
    }

    public static void Tell(Boat boat, Vector3 at, Quaternion turn)
    {
        if (boat.TryGetComponent(out NetBoat shared)) shared.Jump(at, turn);
    }

    static void LetLoose(Boat boat)
    {
        boat.Afloat.MakeFast(null, 0f);
        boat.Anchor.Stow();
    }

    static void Move(Boat boat, Vector3 at, Quaternion turn)
    {
        boat.Body.position = at;
        boat.Body.rotation = turn;
        boat.transform.SetPositionAndRotation(at, turn);
    }

    static void Stop(Boat boat) => boat.Body.linearVelocity = boat.Body.angularVelocity = Vector3.zero;
}
