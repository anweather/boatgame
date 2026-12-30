using System.Collections.Generic;
using UnityEngine;

// The loose things shared in a session, the host's to keep and the others' to follow, and kept in the save (LooseShared, LooseThings).
public struct LooseShared : System.IEquatable<LooseShared>
{
    public int id, kind, state, who, hand, slot;
    public ulong on;
    public Vector3 at;
    public Quaternion turn;
    public float flame;

    public bool Equals(LooseShared o) => id == o.id && kind == o.kind && state == o.state && who == o.who && hand == o.hand && slot == o.slot && on == o.on && at == o.at && turn == o.turn && flame == o.flame;
}

public partial class LooseThings
{
    public static float MarkOf(Loose x) => x.IsPail ? x.Full : x.Kind == LooseKind.ShoreStone ? x.Mark : x.TryGetComponent(out Torch t) ? t.Flame : x.TryGetComponent(out LidLamp lamp) ? lamp.Told : 0f;

    public static void Marks(Loose x, float mark)
    {
        if (x.IsPail) x.Full = mark;
        else if (x.Kind == LooseKind.ShoreStone) LooksLike(x, mark);
        else if (x.TryGetComponent(out Torch torch)) torch.Flame = mark;
        else if (x.TryGetComponent(out LidLamp lamp)) lamp.Follow(mark);
    }

    public LooseShared ShareOf(Loose x)
    {
        bool aboard = x.State == LooseState.Aboard && !LandFaces.Gone(x.On);
        ulong on = 0;
        if (aboard && x.On.Shared is { IsSpawned: true } net) on = net.Id + 1;
        var towing = TowedBy(x);
        if (towing != null && towing.Shared is { IsSpawned: true } tn) on = tn.Id + 1;
        return new LooseShared
        {
            id = x.Id, kind = (int)x.Kind, state = (int)x.State, who = x.Who, hand = x.Hand, slot = x.Slot, on = on,
            at = aboard ? x.transform.localPosition : RestsAt(x).at, turn = aboard ? x.transform.localRotation : RestsAt(x).turn,
            flame = MarkOf(x),
        };
    }

    public void Follow(LooseShared sh)
    {
        var x = Find(sh.id);
        if (x == null)
        {
            if (!Made(sh.kind)) return;
            x = MakeThing((LooseKind)sh.kind, sh.id, sh.at, sh.turn);
            x.Body.isKinematic = true;
        }
        if (x.IsTimber)
        {
            FollowTimber(x, sh);
            return;
        }
        Marks(x, sh.flame);
        var state = (LooseState)sh.state;
        if (x.OneHanded && x.State == LooseState.Used && state != LooseState.Used && GameClock.Time - x.Taken < 1.5f) return;
        if (x == mine[0] || x == mine[1])
        {
            if (state == LooseState.Held && sh.who == Me || GameClock.Time - x.Taken < 1.5f) return;
            Forget(x);
        }
        else if (state == LooseState.Held && sh.who == Me && x.OneHanded && sh.hand >= 0 && mine[sh.hand] == null && x.State != LooseState.Held && GameClock.Time - x.LetGoAt >= StaleHeldFor)
        {
            x.State = LooseState.Held;
            x.Who = sh.who;
            x.Hand = sh.hand;
            x.Taken = GameClock.Time;
            if (x.Solid != null) x.Solid.enabled = false;
            mine[sh.hand] = x;
            return;
        }
        Lies(x, sh);
    }

    void Lies(Loose x, LooseShared sh)
    {
        var state = (LooseState)sh.state;
        x.State = state;
        x.Who = sh.who;
        x.Hand = sh.hand;
        x.Slot = sh.slot;
        if (state == LooseState.Aboard)
        {
            var boat = sh.on > 0 ? SpawnedBoat(sh.on - 1) : null;
            if (LandFaces.Gone(boat)) return;
            if (x.On != boat)
            {
                OffBoat(x);
                Settle(x);
                x.transform.SetParent(boat.transform, false);
                x.On = boat;
            }
            x.transform.localPosition = sh.at;
            x.transform.localRotation = sh.turn;
            return;
        }
        if (state != LooseState.Stood || !WallRests.Laid(sh.slot)) x.OnTheWall = null;
        OffBoat(x);
        if (state == LooseState.Hung)
        {
            var rack = FlaxRack.Instance;
            Settle(x);
            if (rack != null && sh.slot >= 0) x.transform.SetPositionAndRotation(rack.SlotAt(sh.slot), rack.SlotTurn(sh.slot));
            return;
        }
        if (state == LooseState.Stood)
        {
            if (WallRests.Laid(sh.slot))
            {
                LaidJust(x, sh.slot, sh.at, sh.turn);
                return;
            }
            Settle(x);
            x.transform.SetPositionAndRotation(sh.at, sh.turn);
            return;
        }
        if (x.OneHanded && x.Solid != null) x.Solid.enabled = state == LooseState.Free;
        if (state != LooseState.Free) return;
        bool far = (sh.at - x.transform.position).sqrMagnitude > 9f;
        float k = far ? 1f : 1f - Mathf.Exp(-GameClock.Step * 14f);
        x.transform.SetPositionAndRotation(Vector3.Lerp(x.transform.position, sh.at, k), Quaternion.Slerp(x.transform.rotation, sh.turn, k));
    }

    public void FollowGone(HashSet<int> listed)
    {
        for (int i = All.Count - 1; i >= 0; i--)
        {
            var x = All[i];
            if (x != null && (x.OneHanded || x.IsTimber) && !listed.Contains(x.Id)) Remove(x);
        }
    }

    void FollowTimber(Loose x, LooseShared sh)
    {
        var state = (LooseState)sh.state;
        if (x == hauling && GameClock.Time - x.Taken < 1.5f) return;
        if (x == hauling && !(state == LooseState.Held && (sh.who == Me || sh.slot == Me))) hauling = null;
        x.State = state;
        x.Who = sh.who;
        x.Hand = sh.hand;
        x.Slot = sh.slot;
        if (x.Solid != null) x.Solid.enabled = state != LooseState.Held;
        if (state == LooseState.Towed)
        {
            var boat = sh.on > 0 ? SpawnedBoat(sh.on - 1) : null;
            var tow = x.GetComponent<Tow>();
            if (!LandFaces.Gone(boat) && (tow == null || tow.Boat != boat))
            {
                if (tow == null) tow = x.gameObject.AddComponent<Tow>();
                tow.Tie(boat, NearEnd(x, boat.transform.TransformPoint(new Vector3(0f, 0f, -boat.design.length * 0.5f))));
            }
        }
        else Untow(x);
        if (state == LooseState.Held) return;
        bool far = (sh.at - x.transform.position).sqrMagnitude > 9f;
        float k = far ? 1f : 1f - Mathf.Exp(-GameClock.Step * 14f);
        x.transform.SetPositionAndRotation(Vector3.Lerp(x.transform.position, sh.at, k), Quaternion.Slerp(x.transform.rotation, sh.turn, k));
    }

    public List<LooseSaved> Save(ILandBoat raft, System.Func<ILandBoat, string> keyOf = null)
    {
        var saved = new List<LooseSaved>();
        foreach (var x in All)
        {
            if (x == null || x.IsGuests || !(x.OneHanded || x.IsTimber)) continue;
            string boat = x.State == LooseState.Aboard && !LandFaces.Gone(x.On) && x.On != raft && keyOf != null ? keyOf(x.On) : null;
            bool aboard = x.State == LooseState.Aboard && !LandFaces.Gone(x.On) && (x.On == raft || !string.IsNullOrEmpty(boat));
            bool towed = !LandFaces.Gone(raft) && TowedBy(x) == raft;
            var state = aboard ? LooseState.Aboard : towed ? LooseState.Towed : x.State == LooseState.Hung || x.State == LooseState.Stood ? x.State : LooseState.Free;
            saved.Add(new LooseSaved
            {
                kind = (int)x.Kind, state = (int)state, slot = state == LooseState.Hung || state == LooseState.Stood ? x.Slot : -1, moved = x.Moved,
                at = aboard ? x.transform.localPosition : RestsAt(x).at, turn = aboard ? x.transform.localRotation : RestsAt(x).turn,
                flame = MarkOf(x),
                boat = aboard ? boat ?? "" : "",
                gotAt = x.GotAt,
                wet = x.Wet,
                takenUp = x.From,
            });
        }
        return saved;
    }

    static ILandBoat AboardOf(LooseSaved s, ILandBoat raft, System.Func<string, ILandBoat> boatOf) => string.IsNullOrEmpty(s.boat) ? raft : boatOf?.Invoke(s.boat);

    public void Load(List<LooseSaved> saved, List<FlaxPull> pulls, ILandBoat raft, bool torchesSaved = true, bool mouldsSaved = true, bool timberSaved = true, System.Func<string, ILandBoat> boatOf = null, bool polesSaved = true, bool lampSaved = true, bool madeOnOlderLand = false)
    {
        if (!Keeper) return;
        hauling = null;
        fromOlderLand.Clear();
        bool marksSaved = saved != null && saved.Exists(s => s.kind is (int)LooseKind.MarkPole or (int)LooseKind.MarkStone);
        for (int i = All.Count - 1; i >= 0; i--)
            if (All[i] != null && (All[i].OneHanded || (All[i].IsTimber && timberSaved)) && (torchesSaved || !All[i].IsTorch) && (mouldsSaved || !All[i].IsMould) && (polesSaved || !All[i].IsPole) && (marksSaved || !All[i].IsMark) && (lampSaved || !All[i].IsLamp)) Remove(All[i]);
        if (timberSaved) landed.Clear();
        Flax.Pulls.Clear();
        if (pulls != null) Flax.Pulls.AddRange(pulls);
        if (saved == null) return;
        foreach (var s in saved)
        {
            var kind = (LooseKind)s.kind;
            if (!Made(s.kind) || (kind == LooseKind.Torch && !torchesSaved) || (kind == LooseKind.Mould && !mouldsSaved) || (kind == LooseKind.Timber && !timberSaved)) continue;
            var x = MakeThing(kind, nextId++, s.at, s.turn);
            Marks(x, x.IsLidLamp ? s.flame : Mathf.Clamp01(s.flame));
            if (s.gotAt > 0.0) x.GotAt = s.gotAt;
            x.Wet = s.wet;
            x.From = s.takenUp ?? "";
            if (s.state == (int)LooseState.Towed && x.IsTimber)
            {
                DropAt(x, s.at, s.turn, Vector3.zero);
                if (!LandFaces.Gone(raft)) TowBy(x, raft);
            }
            else if (s.state == (int)LooseState.Aboard && AboardOf(s, raft, boatOf) is ILandBoat on) PutAboard(x, on, s.at, s.turn);
            else if (s.state == (int)LooseState.Stood && (x.StandsUp || WallRests.Laid(s.slot)))
            {
                Stand(x, s.slot, s.at, s.turn);
                x.Moved = s.moved;
            }
            else if (s.state == (int)LooseState.Hung && kind == LooseKind.Flax) Hang(x, s.slot);
            else if (s.state == (int)LooseState.Free && !s.moved) PlaceStill(x, s.at, s.turn);
            else DropAt(x, s.at, s.turn, Vector3.zero);
            if (madeOnOlderLand && s.state is (int)LooseState.Free or (int)LooseState.Stood) fromOlderLand.Add(x);
        }
    }
}
