using System;
using System.Collections.Generic;
using UnityEngine;

// The loose things on the crew's wall at home (-our-shelf, WallRests): where one a hand lets go of while the eyes are on the wall is put (OnOurWall), how it rests there, in no way of its own but as every standing thing is told and saved (LooseState.Stood with the wall's number for its slot), and where it rests while somebody of home has it in the hand (RestsAt), so that a save or a friend has it on the wall; and what the storm or home's people laid somewhere just so (WallRests.Laid), which is told and saved in the same way. Where the wall stands is handed in by whoever lays it (ShelfKept, OurShelfInPlay); with none nothing here is asked.
public partial class LooseThings
{
    [NonSerialized] public Func<Transform, float, (IGathered stone, Vector3 at)?> stonesLying;

    [NonSerialized] public Action<Transform, FarFind> drawsFar;

    public const float WallReach = 2f, WallHolds = 5f;

    readonly List<ShelfRest> resting = new();

    static (Vector3 foot, Quaternion turn)? Wall => ShelfKept.Now.wall;

    public static (LooseThings things, Islands islands)? OfHome => Instance != null && Islands.Instance != null ? (Instance, Islands.Instance) : null;

    public static (Vector3 at, Quaternion turn) RestsAt(Loose x) => x.OnTheWall ?? (x.transform.position, x.transform.rotation);

    public static ShelfRest OwnRest(Loose x, (Vector3 foot, Quaternion turn) wall)
    {
        var (at, turn) = RestsAt(x);
        var back = Quaternion.Inverse(wall.turn);
        return new ShelfRest(x.Kind, back * (at - wall.foot), back * turn);
    }

    public IReadOnlyList<ShelfRest> OnTheWallBut(Loose but)
    {
        resting.Clear();
        if (Wall is not { } wall) return resting;
        foreach (var x in All)
            if (x != null && x != but && x.OnTheWall is { } on && (on.at - wall.foot).sqrMagnitude < WallHolds * WallHolds) resting.Add(OwnRest(x, wall));
        return resting;
    }

    Put? OnOurWall(ILandCrew s, Transform eye, Loose x)
    {
        if (Wall is not { } wall || (wall.foot - eye.position).sqrMagnitude > 36f) return null;
        var back = Quaternion.Inverse(wall.turn);
        float yaw = eye.eulerAngles.y - wall.turn.eulerAngles.y;
        if (WallRests.Goes(x.Kind, back * (eye.position - wall.foot), back * eye.forward, yaw, s.ArmsReach + WallReach, OnTheWallBut(x)) is not { } rest) return null;
        return new Put { goes = Goes.Stands, slot = WallRests.Slot, at = wall.foot + wall.turn * rest.at, turn = wall.turn * rest.turn };
    }

    void LaidJust(Loose x, int slot, Vector3 at, Quaternion turn)
    {
        OffBoat(x);
        x.State = LooseState.Stood;
        x.Moved = true;
        x.Slot = slot;
        Settle(x);
        x.OnTheWall = slot == WallRests.Slot ? (at, turn) : null;
        if (!x.Pinned) x.transform.SetPositionAndRotation(at, turn);
    }

    public Loose MakeHomeFind(LooseKind kind, int id, Vector3 at, Quaternion turn)
    {
        var far = HomeFinds.FarOf(kind);
        var go = new GameObject(far != FarFind.None ? FarFinds.Said(far) : kind == LooseKind.Hat ? "Straw hat" : kind == LooseKind.BrokenMast ? "Broken-off mast" : "Stone from a shore");
        go.transform.SetPositionAndRotation(at, turn);
        go.AddComponent<BoxCollider>().size = WallRests.SizeOf(kind) * 0.92f;
        if (far != FarFind.None)
        {
            drawsFar?.Invoke(go.transform, far);
            OwnMeshes.Keep(go.transform);
        }
        else PartsDrawn.Draw(go.transform, "Look", HomeFinds.Of(kind), BuildingKit.Of(kind == LooseKind.Hat ? KitLook.Mat : kind == LooseKind.BrokenMast ? KitLook.Pole : KitLook.Stone));
        var x = Add(go.transform, kind, HomeFinds.Mass(kind), Mathf.Max(0.05f, HomeFinds.Lies(kind)), id);
        x.Moved = true;
        nextId = Mathf.Max(nextId, id + 1);
        return x;
    }

    Loose TakeStone(int stone, Vector3 at, int who, int hand)
    {
        var x = MakeNew(LooseKind.ShoreStone, at, Quaternion.identity);
        LooksLike(x, HomeFinds.MarkOf(stone));
        return Taken(x, who, hand);
    }

    static Loose Taken(Loose x, int who, int hand)
    {
        x.State = LooseState.Held;
        x.Who = who;
        x.Hand = hand;
        if (x.Solid != null) x.Solid.enabled = false;
        x.Body.isKinematic = true;
        return x;
    }

    public void TheOldMast(ILandBoat raft)
    {
        var piece = MakeNew(LooseKind.BrokenMast, raft.transform.position, raft.transform.rotation);
        PutAboard(piece, raft, Inside(raft.design, new Vector3(-HullShape.HalfWidth(raft.design, 0f) * 0.5f, raft.Floor + HomeFinds.MastThick * 0.5f, raft.design.mastForward - 0.6f)), Quaternion.Euler(0f, 6f, 0f));
        Debug.Log($"WALL the broken-off mast lies on the {raft.design.name}'s deck, thing {piece.Id}");
    }

    public Loose TheHatAfloat(long sea, Vector3 at, float yaw)
    {
        Flax.Pulls.Add(new FlaxPull { island = sea, stand = HomeFinds.HatTaken, at = GameClock.World });
        var hat = MakeNew(LooseKind.Hat, at, Quaternion.Euler(0f, yaw, 0f));
        DropAt(hat, at, hat.transform.rotation, Vector3.zero);
        return hat;
    }

    public static void LooksLike(Loose stone, float mark)
    {
        if (Mathf.Approximately(stone.Mark, mark)) return;
        stone.Mark = mark;
        Painted(stone.transform, HomeFinds.LookOf(HomeFinds.StoneBy(mark)));
    }
}
