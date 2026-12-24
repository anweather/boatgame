using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

// A town's hands in play (-town-hands beside -town <place>; without it a town is drawn and walked as before): its door leaves and small goods, lifted out of its shapes as it was read (TownLeaves), each drawn by itself; the leaves swung by TownDoorsHeld for whoever pushes one with an empty hand or walks into it, the town's walkers too, agreed between players by the city doors' own messages; its ladders and seats said to the sailor (TownWalk); what sounds struck by an empty hand (TownStruck); a loaf or a cup in the hand while the hand is closed (TownGoodsTaken). Only what the ways hands have now can carry: no caption and no button.
public sealed class TownHandsInWorld : MonoBehaviour, ISharedDoors
{
    public const string Flag = "-town-hands";
    public const float Near = 6f, GoodReach = 1.5f, GoodWithin = 14f, SoundReach = 1.6f, SoundRound = 0.3f, TellsEvery = 5f, Stormy = 0.35f;

    public static bool On => CommandLine.Has(Flag);

    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    TownKept town;
    TownLaid laid;
    TownDoorsHeld doors;
    TownStruck struck;
    TownGoodsTaken taken;
    ISharedDoors before;
    Transform[] leaves, goods;
    BoxCollider[] solids;
    ClimbLine[] ladders;
    TownWalk.Rest[] rests;
    readonly List<Object> made = new();
    readonly List<Vector3> bodies = new(), heading = new();
    static readonly List<TownHandsInWorld> all = new();
    readonly List<ClimbLine> climbs = new();
    readonly List<TownWalk.Rest> seats = new();
    readonly int[] held = { -1, -1 };
    Vector3 lastFeet;
    float nextTold;
    bool pointed, elsewhere;

    Vector2 Middle => new(transform.position.x + town.land.size * 0.5f, transform.position.z + town.land.size * 0.5f);

    static int Today => (int)System.Math.Floor(GameClock.World / GameDay.Seconds);

    public void Begin(TownKept town, TownLaid laid)
    {
        (this.town, this.laid) = (town, laid);
        doors = new TownDoorsHeld(town.hands);
        doors.At(Hour);
        struck = new TownStruck(town.hands);
        taken = new TownGoodsTaken(town.hands, new Settlement(0, SettlementKind.Village, Mathf.Max(12, town.folk.Max(f => f.Count)), HandWords.Goods, new[] { HandWords.Caught }) { barters = true });
        leaves = town.leaves.doors.Select((l, i) => Drawn(l, "Door, " + town.hands.doors[i].who)).ToArray();
        solids = new BoxCollider[leaves.Length];
        for (int i = 0; i < leaves.Length; i++)
        {
            if (leaves[i] == null) continue;
            var d = town.hands.doors[i];
            leaves[i].localPosition = d.hinge;
            solids[i] = leaves[i].gameObject.AddComponent<BoxCollider>();
            solids[i].center = new Vector3((d.near + d.far) * 0.5f, d.high * 0.5f, d.wide * 0.5f);
            solids[i].size = new Vector3(Mathf.Max(0.05f, d.far - d.near), d.high, d.wide);
            Swing(i);
        }
        goods = town.leaves.goods.Select((l, i) => Drawn(l, town.hands.goods[i].good + ", " + town.hands.goods[i].who)).ToArray();
        for (int i = 0; i < goods.Length; i++) Lay(i);
        var to = transform.position;
        ladders = town.hands.ladders.Where(l => l.Climbed).Select(l => l.Line.Moved(Quaternion.identity, to)).ToArray();
        rests = town.hands.seats.Where(s => s.Free).Select(s => new TownWalk.Rest(s.at + to, s.facing, s.Lying, s.takes)).ToArray();
        all.Add(this);
        TownWalk.Ladders = LaddersBy;
        TownWalk.Rests = RestsBy;
        foreach (var k in Shared.DoorsKept.Take(Middle)) doors.Told(k.doorway, k.open, k.under);
        Debug.Log($"TOWN HANDS {ladders.Length} ladders, {leaves.Count(l => l != null)} doors, {rests.Length} seats and beds, {struck.sounds.Count} that sound, {goods.Count(g => g != null)} to take");
    }

    void OnDestroy()
    {
        all.Remove(this);
        if (all.Count == 0 && TownWalk.Ladders == LaddersBy) TownWalk.Ladders = null;
        if (all.Count == 0 && TownWalk.Rests == RestsBy) TownWalk.Rests = null;
        if (Shared.Doors == (ISharedDoors)this) Shared.Doors = Alive(before) ? before : null;
        foreach (var m in made) Destroy(m);
        foreach (var drawn in leaves.Concat(goods)) if (drawn != null) Destroy(drawn.gameObject);
    }

    bool Heard(ISharedDoors d) => d is TownHandsInWorld t && t != null && (t == this || Heard(t.before));

    static bool Alive(ISharedDoors d) => d is Object o && o != null;

    static IReadOnlyList<ClimbLine> LaddersBy(Vector3 at)
    {
        var climbs = all[0].climbs;
        climbs.Clear();
        foreach (var t in all)
            foreach (var l in t.ladders)
                if (new Vector2(l.foot.x - at.x, l.foot.z - at.z).sqrMagnitude < Near * Near) climbs.Add(l);
        return climbs;
    }

    static IReadOnlyList<TownWalk.Rest> RestsBy(Vector3 at)
    {
        var seats = all[0].seats;
        seats.Clear();
        foreach (var t in all)
            foreach (var r in t.rests)
                if ((r.at - at).sqrMagnitude < Near * Near) seats.Add(r);
        return seats;
    }

    Transform Drawn(TownLeaf leaf, string name)
    {
        if (leaf.Triangles == 0) return null;
        var at = new GameObject(name).transform;
        at.SetParent(transform, false);
        foreach (var s in leaf.skins)
        {
            var r = KitDrawn.Skin(at, name, s, false);
            if (r != null) made.Add(r.GetComponent<MeshFilter>().sharedMesh);
        }
        return at;
    }

    void Lay(int i)
    {
        if (goods[i] == null) return;
        var g = town.hands.goods[i];
        goods[i].SetParent(transform, false);
        goods[i].localPosition = g.at;
        goods[i].localRotation = Quaternion.Euler(0f, g.turn, 0f);
    }

    void Swing(int i) => leaves[i].localRotation = Quaternion.Euler(0f, doors.doors[i].Yaw(doors.Share(i)), 0f);

    float Hour => theSky.Here ? theSky.Hour : 12f;

    void Update()
    {
        using var cost = Cost.Of("TownHandsInWorld.Update");
        if (doors == null) return;
        if (!Heard(Shared.Doors)) (before, Shared.Doors) = (Shared.Doors, this);
        doors.At(Hour);
        Bodies();
        var s = LandCrew.Mine;
        if (pointed && s != null) s.LooseAt = null;
        pointed = false;
        if (s != null && TownWalk.At(s.transform.position)) Mine(s);
        Doors();
    }

    void Bodies()
    {
        bodies.Clear();
        heading.Clear();
        laid.Walkers(bodies, heading);
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsSpawned && !c.IsOwner) bodies.Add(c.Feet);
        if (LandCrew.Mine is { } me) bodies.Add(me.transform.position);
        for (int i = 0; i < bodies.Count; i++) bodies[i] -= transform.position;
    }

    void Doors()
    {
        if (Shared.Keeper || !Shared.Together)
        {
            foreach (int i in doors.Fallen(GameClock.Step, bodies)) Say(i, false);
            for (int b = 0; b < heading.Count; b++)
            {
                int by = doors.WalkedInto(bodies[b], heading[b]);
                if (by >= 0 && doors.Push(by, bodies[b], out bool open)) Say(by, open);
            }
        }
        doors.Step(GameClock.Step, bodies);
        for (int i = 0; i < leaves.Length; i++)
        {
            if (leaves[i] == null) continue;
            Swing(i);
            solids[i].enabled = !doors.Turning(i);
        }
        if (!Shared.Together || !Shared.Keeper || !GameClock.Reached(nextTold)) return;
        nextTold = GameClock.Next(TellsEvery);
        foreach (var (door, open, under) in doors.Swung()) Shared.Send.DoorSwung(Middle, door, open, under);
    }

    void Say(int door, bool open)
    {
        Sounds.Once("Door: planks", transform.TransformPoint(doors.doors[door].Middle(0f) + Vector3.up), 0.5f, open ? 1f : 0.92f, 2f, 30f);
        if (Shared.Crew) Shared.Send.Door(Middle, door, open, doors.Part);
        else if (Shared.Together) Shared.Send.DoorSwung(Middle, door, open, doors.Part);
    }

    void Mine(ILandCrew s)
    {
        var feet = s.transform.position - transform.position;
        int walked = doors.WalkedInto(feet, feet - lastFeet);
        lastFeet = feet;
        if (walked >= 0) Push(walked, feet);
        for (int h = 0; h < 2; h++) Carried(s, h);
        var cam = Camera.main;
        if (cam == null || s.Aboard || s.Hanging || s.Diving || s.LooseAt != null) return;
        Vector3 eye = cam.transform.position - transform.position, look = cam.transform.forward;
        int hand = s.Closed(0) && Free(s, 0) ? 0 : s.Closed(1) && Free(s, 1) ? 1 : -1;
        int good = Pointed(eye, look);
        if (good >= 0)
        {
            Point(s, town.hands.goods[good].at);
            if (hand >= 0) Take(s, good, hand);
            return;
        }
        for (int i = 0; i < struck.sounds.Count; i++)
        {
            var q = struck.sounds[i];
            if (!q.Reached || !Pointing.AtPoint(eye, look, s.ArmsReach + SoundReach, q.at, Mathf.Max(SoundRound, q.size.x * 0.5f))) continue;
            Point(s, q.at);
            if (hand >= 0) Strike(i);
            return;
        }
        int door = doors.Pointed(eye, look);
        if (door < 0) return;
        Point(s, doors.doors[door].Middle(doors.Share(door)) + Vector3.up * 1.05f);
        if (hand >= 0) Push(door, feet);
    }

    void Point(ILandCrew s, Vector3 at)
    {
        s.LooseAt = transform.position + at;
        pointed = true;
    }

    bool Free(ILandCrew s, int hand) => held[hand] < 0 && !s.Laden[hand] && !s.Holds(hand);

    void Push(int door, Vector3 from)
    {
        if (doors.Push(door, from, out bool open)) Say(door, open);
        else Sounds.Once("Door: bar", transform.TransformPoint(doors.doors[door].Middle(0f) + Vector3.up), 0.6f, 1f, 2f, 30f);
    }

    int Pointed(Vector3 eye, Vector3 look)
    {
        int best = -1;
        float least = GoodWithin;
        for (int i = 0; i < goods.Length; i++)
        {
            if (goods[i] == null) continue;
            var to = town.hands.goods[i].at - eye;
            if (to.sqrMagnitude > GoodReach * GoodReach) continue;
            float angle = Vector3.Angle(look, to);
            if (angle >= least || !taken.Lies(i, Today)) continue;
            (best, least) = (i, angle);
        }
        return best;
    }

    string Crew => "the crew";

    void Take(ILandCrew s, int good, int hand)
    {
        var at = town.hands.goods[good].at;
        bool seen = town.folk[laid.Hour].Any(f => !f.Walks && TownGoodsTaken.Sees(at, f.who.at, f.who.turn));
        var says = taken.Take(good, Crew, Shared.Me.ToString(CultureInfo.InvariantCulture), Today, seen);
        held[hand] = good;
        s.Laden[hand] = true;
        Said(good, says);
    }

    void Carried(ILandCrew s, int hand)
    {
        int good = held[hand];
        if (good < 0) return;
        var palm = s.Palm(hand, out var facing);
        if (s.Down(hand))
        {
            goods[good].position = palm;
            goods[good].rotation = Quaternion.LookRotation(facing, Vector3.up);
            var walks = taken.Walks(good, Crew, palm - transform.position);
            if (walks != TownSays.Nods) Said(good, walks);
            return;
        }
        held[hand] = -1;
        s.Laden[hand] = false;
        if (taken.PutBack(good, palm - transform.position)) Lay(good);
        else if (Physics.Raycast(palm, Vector3.down, out var under, 3f)) goods[good].position = under.point + Vector3.up * (town.hands.goods[good].size.y * 0.5f);
    }

    void Said(int good, TownSays says) => Debug.Log($"TOWN HANDS {town.hands.goods[good].good} of {town.hands.goods[good].who}: {says}{(says is TownSays.HoldsOutAHand or TownSays.AsksWhatIsOwedFirst ? ", worth " + taken.Price(good, Crew) : "")}");

    bool Danger => theSky.Here && theSky.StormAt(Middle) > Stormy;

    void Strike(int i)
    {
        var s = struck.sounds[i];
        var answer = struck.Strike(i, GameClock.Now, Danger);
        float far = struck.HeardTo(i, answer);
        string sound = answer == TownAnswer.OnlyKnocks || s.what is HandWords.Drum or HandWords.Rattle or HandWords.ShellString ? "Peg: knock" : s.what == HandWords.Gong ? "Gong" : "Bell: rung";
        if (sound != "Peg: knock") ScarHeard.Struck(transform.position + s.at, GameClock.World);
        Sounds.Once(sound, transform.position + s.at, 0.8f, s.what == HandWords.ShellBell ? 1.7f : s.what == HandWords.Drum ? 0.5f : 1f, 3f, far);
        Debug.Log($"TOWN HANDS struck {s.what} of {s.who}: {answer}, {struck.LookUp(i, answer, bodies).Count()} on their feet look up");
    }

    public bool Holds(Vector2 at)
    {
        elsewhere = !KeptDoors.SameCity(Middle, at);
        return !elsewhere || Alive(before) && before.Holds(at);
    }

    public void AskedHere(int doorway, bool open, int under)
    {
        if (elsewhere)
        {
            before.AskedHere(doorway, open, under);
            return;
        }
        if (!doors.Told(doorway, open, under)) return;
        Shared.Send.DoorSwung(Middle, doorway, open, under);
    }

    public void Shown(int doorway, bool open, int under)
    {
        if (elsewhere) before.Shown(doorway, open, under);
        else doors.Told(doorway, open, under);
    }
}
