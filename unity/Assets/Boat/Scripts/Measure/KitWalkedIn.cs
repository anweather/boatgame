using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// One building of a great city walked into (CityWalkIn): from before its front door, opened by a hand if it is shut, through to a clear place in the middle of the room behind it, then into its nearest solid piece and against its back and side walls, and out again. It holds when the feet reached every mark, stayed within its rooms and thresholds, and were kept out of the piece.
public sealed class KitWalkedIn
{
    const float InReached = 0.3f, WalkedFor = 15f, PushedFor = 2.5f, PastMost = 0.1f, PieceIn = 0.05f, IntoTheWall = 20f, SettlesFor = 1f;

    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    readonly struct Mark
    {
        public readonly Vector3 to, push;
        public readonly string name;

        public Mark(Vector3 to, string name, Vector3 push = default)
        {
            this.to = to;
            this.name = name;
            this.push = push;
        }

        public bool Pushes => push != Vector3.zero;
        public bool AtADoor => name == TheDoor || name == TheDoorway;
        public float Within => name == TheMiddle || name == Outside ? InReached : CityDoorHand.Reached;
    }

    const string TheDoor = "the door", TheDoorway = "the doorway", TheMiddle = "the room's middle", Outside = "outside", ThePiece = "a piece";

    readonly CityScene c;
    readonly Sailor s;
    readonly CityIndoorsShown doors;
    readonly int kit, doorway;
    readonly CityBlocks.Laid k;
    readonly KitRecipe r;
    readonly Vector2 front;
    readonly List<KitRoom> ways;
    readonly Vector3 stand, outside, middle;
    string opened, stuckWhere = "", piece;
    Vector3 pieceLo, pieceHi;
    float past, inPiece = float.MinValue;
    bool reachedAll = true;

    public KitWalkedIn(CityScene c, Sailor s, CityIndoorsShown doors, int kit, int doorway)
    {
        this.c = c;
        this.s = s;
        this.doors = doors;
        this.kit = kit;
        this.doorway = doorway;
        k = c.Blocks.kits[kit];
        r = k.recipe;
        opened = doorway < 0 ? "no leaf" : "";
        front = new Vector2(-(k.turn * Vector3.forward).x, -(k.turn * Vector3.forward).z);
        ways = WayIn(r);
        var last = ways[ways.Count - 1];
        var room = RoomBehind(r, last);
        outside = At(Middle(Door), Door.Face - CityDoorHand.OutsideBy);
        stand = Indoors ? doors.Indoors.StandIn(kit, room, new Vector3(Middle(last), room.lo.y, last.hi.z + CityDoorHand.PastIt)) : new Vector3(Middle(room), 0f, (room.lo.z + room.hi.z) * 0.5f);
        middle = At(stand.x, stand.z);
    }

    KitRoom Door => ways[0];

    bool Indoors => doors != null && doors.Ready;

    static float Middle(KitRoom q) => (q.lo.x + q.hi.x) * 0.5f;

    static List<KitRoom> WayIn(KitRecipe r)
    {
        var all = new List<KitRoom>(r.thresholds);
        all.Sort((a, b) => a.lo.z.CompareTo(b.lo.z));
        var ways = new List<KitRoom> { all[0] };
        foreach (var w in all)
            if (w.lo.z > ways[ways.Count - 1].hi.z) ways.Add(w);
        return ways;
    }

    static KitRoom RoomBehind(KitRecipe r, KitRoom last)
    {
        var best = r.rooms.Find(q => q.walled);
        float bestFrom = float.MaxValue;
        foreach (var q in r.rooms)
        {
            if (!q.walled) continue;
            float from = Off(q, Middle(last), last.hi.z) * 100f - (q.hi.x - q.lo.x) * (q.hi.z - q.lo.z);
            if (from < bestFrom) { bestFrom = from; best = q; }
        }
        return best;
    }

    Vector3 At(float x, float z)
    {
        var p = CityBlocks.Placed(r, k.corner, front, k.mirrored, x, z);
        return c.World(new Vector3(p.x, c.GroundLocal(p), p.y));
    }

    (float x, float z) FeetInPlot()
    {
        var f = s.transform.position - c.World(Vector3.zero);
        var d = new Vector2(f.x - k.corner.x, f.z - k.corner.z);
        float x = -Vector2.Dot(d, new Vector2(front.y, -front.x)), z = -Vector2.Dot(d, front);
        return (k.mirrored ? r.frontage - x : x, z);
    }

    static float Off(KitRoom q, float x, float z)
    {
        float ux = Mathf.Max(0f, Mathf.Max(q.lo.x - x, x - q.hi.x)), uz = Mathf.Max(0f, Mathf.Max(q.lo.z - z, z - q.hi.z));
        return Mathf.Sqrt(ux * ux + uz * uz);
    }

    float PastItsWalls()
    {
        var (x, z) = FeetInPlot();
        float most = float.MaxValue;
        foreach (var q in r.rooms) most = Mathf.Min(most, Off(q, x, z));
        foreach (var q in r.thresholds) most = Mathf.Min(most, Off(q, x, z));
        return most;
    }

    float WithinThePiece()
    {
        var (x, z) = FeetInPlot();
        return Mathf.Min(Mathf.Min(x - pieceLo.x, pieceHi.x - x), Mathf.Min(z - pieceLo.z, pieceHi.z - z));
    }

    float From(Vector3 mark) => new Vector2(s.transform.position.x - mark.x, s.transform.position.z - mark.z).magnitude;

    void WalkToward(Vector3 mark)
    {
        s.TestLook(() => mark + Vector3.up * CityWalk.LooksOver);
        s.TestMove(Vector2.up);
    }

    public IEnumerator Walk()
    {
        s.TestMove(Vector2.zero);
        s.Fly(false);
        var look = middle - outside;
        s.Strand(outside, Mathf.Atan2(look.x, look.z) * Mathf.Rad2Deg);
        for (var settle = MeasurerWait.Game(SettlesFor); settle.MoveNext();) yield return settle.Current;
        if (doorway >= 0)
            for (var open = OpenTheDoor(); open.MoveNext();) yield return open.Current;
        FindThePiece();
        foreach (var mark in Marks())
        {
            for (var go = Go(mark); go.MoveNext();) yield return go.Current;
            if (!reachedAll) break;
        }
    }

    IEnumerator OpenTheDoor()
    {
        var before = At(Middle(Door), Door.Face - CityDoorHand.Before);
        WalkToward(before);
        float until = GameClock.Time + WalkedFor;
        while (GameClock.Time < until && From(before) > CityDoorHand.Reached) yield return null;
        s.TestMove(Vector2.zero);
        if (doors.Indoors.Open(doorway, doors.UnderNow(doorway)))
        {
            opened = "its door already open";
            yield break;
        }
        yield return CityDoorHand.Push(doors, doorway);
        opened = doors.OpenOf(doorway) ? string.Format(Inv, "its door opened by a hand to {0:0} degrees", doors.AngleOf(doorway)) : "its door NOT opened by a hand";
    }

    void FindThePiece()
    {
        var room = Indoors ? doors.Indoors.RoomOf(kit) : null;
        if (room == null) return;
        float nearest = float.MaxValue;
        foreach (var (lo, hi, name) in room.solid)
        {
            var m = (lo + hi) * 0.5f;
            float d = new Vector2(m.x - stand.x, m.z - stand.z).sqrMagnitude;
            if (d < nearest) (nearest, pieceLo, pieceHi, piece) = (d, lo, hi, name);
        }
    }

    List<Mark> Marks()
    {
        Mark Through(KitRoom w) => new(At(Middle(w), w.hi.z + CityDoorHand.PastIt), TheDoor);
        var aside = Vector3.Cross(Vector3.up, middle - outside).normalized;
        var marks = new List<Mark>();
        foreach (var w in ways) marks.Add(Through(w));
        marks.Add(new Mark(middle, TheMiddle));
        if (piece != null) marks.Add(new Mark(middle, ThePiece, At((pieceLo.x + pieceHi.x) * 0.5f, (pieceLo.z + pieceHi.z) * 0.5f) - middle));
        marks.Add(new Mark(middle, "the back wall", (middle - outside).normalized * IntoTheWall));
        marks.Add(new Mark(middle, "a side wall", aside * IntoTheWall));
        marks.Add(new Mark(middle, "the other side wall", -aside * IntoTheWall));
        for (int w = ways.Count - 1; w >= 0; w--) marks.Add(Through(ways[w]));
        marks.Add(new Mark(At(Middle(Door), (Door.Face + Door.hi.z) * 0.5f), TheDoorway));
        marks.Add(new Mark(outside, Outside));
        return marks;
    }

    IEnumerator Go(Mark mark)
    {
        var target = mark.to + mark.push;
        WalkToward(target);
        float until = GameClock.Time + (mark.Pushes ? PushedFor : WalkedFor);
        bool got = mark.Pushes;
        while (GameClock.Time < until)
        {
            yield return null;
            if (mark.name != Outside && !mark.AtADoor) past = Mathf.Max(past, PastItsWalls());
            if (mark.name == ThePiece) inPiece = Mathf.Max(inPiece, WithinThePiece());
            if (mark.Pushes || From(mark.to) >= mark.Within) continue;
            got = true;
            break;
        }
        s.TestMove(Vector2.zero);
        if (mark.Pushes)
            for (var back = BackToTheMiddle(); back.MoveNext();) yield return back.Current;
        if (got) yield break;
        reachedAll = false;
        stuckWhere = Stuck(mark.name, target);
    }

    IEnumerator BackToTheMiddle()
    {
        WalkToward(middle);
        float until = GameClock.Time + WalkedFor;
        while (GameClock.Time < until && From(middle) >= InReached) yield return null;
        s.TestMove(Vector2.zero);
    }

    string Stuck(string name, Vector3 target)
    {
        var (x, z) = FeetInPlot();
        float over = (s.transform.position - c.World(Vector3.zero)).y - k.corner.y;
        return string.Format(Inv, "stuck before {0} at ({1:0.00}, {2:0.00}) in its plot, feet {3:0.00} m over its floor, the door's threshold from {4:0.00} to {5:0.00}, across {7:0.00} to {8:0.00}; {6}", name, x, z, over, Door.lo.z, Door.hi.z, CityWalk.Ahead(s, target), Door.lo.x, Door.hi.x);
    }

    bool IntoThePiece => piece != null && inPiece > PieceIn;

    public bool Held => reachedAll && !IntoThePiece && past <= PastMost;

    string PieceSaid()
    {
        if (piece == null) return "";
        if (inPiece == float.MinValue) return "; its " + piece + " not reached";
        return string.Format(Inv, "; walked into its {0}: {1}", piece, IntoThePiece ? string.Format(Inv, "INTO it {0:0.00} m", inPiece) : string.Format(Inv, "held {0:0.00} m off it", -inPiece));
    }

    public string Said(string kind)
    {
        string how = Held ? "in, held by its walls, out" : past > PastMost ? string.Format(Inv, "through a wall ({0:0.00} m past it)", past) : stuckWhere;
        float step = k.corner.y + Door.lo.y - c.GroundLocal(CityBlocks.Placed(r, k.corner, front, k.mirrored, Middle(Door), Door.Face - 0.3f));
        int solid = Indoors && doors.Indoors.RoomOf(kit) is { } room ? room.solid.Count : 0;
        return string.Format(Inv, "CITY WALK IN {0}: {1}; {2:0.00} m past its walls at most; its floor {3:0.00} m over the ground before its door; {4}; {5} solid pieces in its room", kind, how + PieceSaid(), past, step, opened, solid);
    }
}
