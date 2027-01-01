using System.Collections.Generic;
using UnityEngine;

// What stands in the castle town's rooms, in the game (#1824): cut on a worker once one comes to where a room may be looked into and hung a part or two a frame, all its looks in one mesh (CastlePacked), shown only from there and let go when one has been away a while; the panes' light and the colours they throw only by day, the candles' flames only after it. With -dark-places each room gives its own light too, as it was laid beforehand (CastleLightKept), its candles out by day.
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
        public System.Threading.Tasks.Task<CastlePacked[]> cutting;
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

    static System.Threading.Tasks.Task<CastlePacked[]> Cutting(CastlePieces from, One one) => LowWork.First(() => System.Array.ConvertAll(from.CutRoom(one.cut), CastlePacked.Of));

    void Hang(One one)
    {
        if (one.laid) return;
        one.cutting ??= Cutting(pieces, one);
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
        while (one.hung < one.parts.Length)
        {
            drawn.Hung(one.parts[one.hung], one.cutting.Result[one.hung], false, one.hung == CastlePieces.Always);
            one.hung++;
            if (!FrameShare.Now.Left(GameClock.WorkerSeconds)) break;
        }
        one.laid = one.hung == one.parts.Length;
        if (one.laid) one.cutting = null;
    }

    void Let(One one)
    {
        foreach (var filter in one.on.GetComponentsInChildren<MeshFilter>(true)) drawn.Drop(filter.sharedMesh);
        Object.Destroy(one.on.gameObject);
        (one.on, one.hung, one.laid, one.cutting) = (null, 0, false, null);
    }

    public void Drop()
    {
        foreach (var one in all)
            if (one.dark != null) DarkPlaces.Take(one);
        all.Clear();
        drawn.Drop();
    }
}
