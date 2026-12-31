using System.Collections.Generic;
using UnityEngine;

// What stands in the castle town's rooms, in the game (#1824): cut on a worker once one comes to where a room may be looked into and hung a skin or two a frame, shown only from there and let go when one has been away a while; the panes' light and the colours they throw only by day, the candles' flames only after it. With -dark-places each room gives its own light too, as it was laid beforehand (CastleLightKept), its candles out by day.
public sealed class CastleRoomsShown
{
    public const float KeptSeconds = 60f;

    sealed class One
    {
        public CastlePieces.Within cut;
        public CastleRoom room;
        public Transform on;
        public readonly Transform[] parts = new Transform[3];
        public int hung;
        public System.Threading.Tasks.Task<List<CastlePieces.Skin>[]> cutting;
        public System.Threading.Tasks.Task<CastlePieces.Skin> joining;
        public bool laid;
        public float seenAt;
        public DarkPlace dark;
    }

    readonly Transform root;
    readonly CastleDrawn drawn;
    readonly CastlePieces pieces;
    readonly List<One> all = new();

    public CastleRoomsShown(Transform root, CastlePieces pieces, IReadOnlyList<CastleRoom> rooms, CastleLightKept light)
    {
        (this.root, this.pieces) = (root, pieces);
        drawn = new CastleDrawn(pieces.roomLooks);
        foreach (var cut in pieces.within)
        {
            var one = new One { cut = cut, room = rooms[cut.room - 1] };
            all.Add(one);
            if (!one.room.laid || !DarkPlaces.On) continue;
            one.dark = DarkPlaces.Give(one, () => light?.Of(one.room)?.Box() ?? CastleRoomLight.Lay(one.room, pieces.laidBy), p => p - root.position);
        }
    }

    public void Show(Vector3 eye, bool byDay)
    {
        bool asked = false, turn = false;
        foreach (var one in all)
        {
            bool seen = one.room.Seen(eye);
            one.dark?.Burns(CastleRoomLight.FromDusk, byDay ? 0f : 1f);
            if (seen) one.seenAt = GameClock.Time;
            if (seen && !one.laid && !asked) (asked, turn) = (true, FrameShare.Now.Begin("CastleRoomsShown.Hang", GameClock.Frame, GameClock.WorkerSeconds));
            if (seen && turn && FrameShare.Now.Left(GameClock.WorkerSeconds)) Hang(one);
            if (one.on == null && !seen && GameClock.Time - one.seenAt > KeptSeconds) one.cutting = null;
            if (one.on == null) continue;
            if (one.on.gameObject.activeSelf != seen) one.on.gameObject.SetActive(seen);
            if (one.parts[1].gameObject.activeSelf != byDay) one.parts[1].gameObject.SetActive(byDay);
            if (one.parts[2].gameObject.activeSelf == byDay) one.parts[2].gameObject.SetActive(!byDay);
            if (!seen && GameClock.Time - one.seenAt > KeptSeconds) Let(one);
        }
        if (turn) FrameShare.Now.End(GameClock.WorkerSeconds);
    }

    void Hang(One one)
    {
        if (one.laid) return;
        one.cutting ??= LowWork.First(() => pieces.CutRoom(one.cut));
        if (!one.cutting.IsCompleted) return;
        if (one.cutting.IsFaulted)
        {
            one.laid = true;
            Debug.LogException(one.cutting.Exception);
            return;
        }
        if (one.on == null)
        {
            one.on = new GameObject(one.room.name).transform;
            one.on.SetParent(root, false);
            for (int k = 0; k < 3; k++)
            {
                one.parts[k] = new GameObject(k == 0 ? "Always" : k == 1 ? "By day" : "By candle").transform;
                one.parts[k].SetParent(one.on, false);
            }
        }
        int at = 0, part = 0;
        foreach (var skins in one.cutting.Result)
        {
            foreach (var skin in skins)
            {
                if (at++ < one.hung) continue;
                drawn.Hung(one.parts[part], skin, false);
                one.hung++;
                if (!FrameShare.Now.Left(GameClock.WorkerSeconds)) return;
            }
            part++;
        }
        LaidFirst(one);
        if (one.laid) one.cutting = null;
    }

    void LaidFirst(One one)
    {
        if (!DepthFirst.Pays)
        {
            one.laid = true;
            return;
        }
        if (one.joining == null)
        {
            var hiding = one.cutting.Result[CastlePieces.Always].FindAll(drawn.Hides);
            one.joining = LowWork.First(() => CastlePieces.Together(hiding));
        }
        if (!one.joining.IsCompleted) return;
        one.laid = true;
        if (one.joining.IsFaulted) Debug.LogException(one.joining.Exception);
        else if (one.joining.Result.tris.Count > 0) drawn.Together(one.parts[0], one.joining.Result, false);
        one.joining = null;
    }

    void Let(One one)
    {
        foreach (var filter in one.on.GetComponentsInChildren<MeshFilter>(true)) drawn.Drop(filter.sharedMesh);
        Object.Destroy(one.on.gameObject);
        (one.on, one.hung, one.laid, one.cutting, one.joining) = (null, 0, false, null, null);
    }

    public void Drop()
    {
        foreach (var one in all)
            if (one.dark != null) DarkPlaces.Take(one);
        all.Clear();
        drawn.Drop();
    }
}
