using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// What a crew brings to the three far towns by hand, in play (D67), only with one of the towns' own switches (-town peak-hanging, -hollow, -the-deep): the machine that keeps the world sees who is there, what lies still in the places and who holds a flat hand on the bell's rim, hands it to the rules (BroughtRound, SeaTook over the crew's CityBook), takes away what is taken, lays down what is given, and tells the book to every other whole. Each machine draws by its own copy (BroughtShown, BlueKites). The book is in the save (FarTownsKept). It decides nothing itself.
public sealed class BroughtInPlay : MonoBehaviour
{
    public const float LooksEvery = 0.2f, SendsEvery = 0.4f, ResendsEvery = 10f, RimWithin = 0.42f, RimHigh = 0.5f, HandHeldFor = 0.7f;
    public const int Rows = 158;
    const string AtTheRim = "rim";

    public static BroughtInPlay Instance { get; private set; }

    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    public readonly CityBook book = new();
    readonly BroughtRound round = new();
    readonly ShipFull full = new();
    readonly List<ThingLying> lying = new();
    readonly List<LostThere> lost = new();
    readonly List<Vector3> crew = new();
    readonly Dictionary<int, float> stillSince = new();
    FarStand[] stands;
    BroughtShown[] shown;
    BlueKites kites;
    RimPoints points;
    LampsRound lamps;
    KnownAgain[] known;
    float nextLook, nextSend, nextResend, rimSince = -1f;
    int sent = -1;
    bool asks, awaits;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!FarTownsKept.Asked || Instance != null) return;
        var go = new GameObject("Brought by hand");
        DontDestroyOnLoad(go);
        go.AddComponent<BroughtInPlay>();
    }

    static double Day => GameDay.Of(GameClock.World);

    static float Seas => SeaInScene.Handed.InScene is { } sea ? sea.Waves.SignificantHeight : 0f;

    static int Seed => Islands.Instance != null ? Islands.Instance.seed : Islands.FirstSeed;

    void Awake()
    {
        Instance = this;
        stands = FarStand.Asked();
        shown = System.Array.ConvertAll(stands, s => new BroughtShown(s));
        kites = new BlueKites(transform);
        points = new RimPoints(transform);
        lamps = new LampsRound(transform);
        known = System.Array.ConvertAll(stands, s => new KnownAgain(s));
        FarTownsKept.Text = Saved;
        Shared.FarTownsTold = text =>
        {
            if (Shared.Keeper) return;
            CityBookText.Into(book, text);
            if (awaits && Bell() is { } deep) points.Goes(deep, book);
            awaits = false;
        };
        Shared.FarTownHeard = word =>
        {
            if (word == AtTheRim) RimAsked();
            else book.Heard(word);
        };
        MenuRows.Place(Rows, true, add =>
        {
            if (!Shared.Keeper || LandCrew.Mine is not { } me || LooseThings.Instance == null) return;
            foreach (var kind in new[] { LooseKind.Fish, LooseKind.SaltCake, LooseKind.Coconut, LooseKind.Timber, LooseKind.LidLamp, LooseKind.BlueKite })
                add($"At my feet: {kind}", () => LooseThings.Instance.MakeNew(kind, me.transform.position + me.transform.forward + Vector3.up * 0.6f, Quaternion.identity));
        });
    }

    void OnDestroy()
    {
        if (Instance != this) return;
        Instance = null;
        FarTownsKept.Text = null;
        Shared.FarTownsTold = null;
        Shared.FarTownHeard = null;
        LidLampsFar.Others.Clear();
        foreach (var k in known) k.Dispose();
    }

    public static string Kept(string deed) => Instance != null && Instance.book.days.TryGetValue(deed, out string day) ? day : null;

    string Saved()
    {
        if (TownInWorld.Instance != null && TownInWorld.Instance.RopeSaved is { } rope) book.Keeps(RopeInPlay.Kept, rope);
        if (HollowInWorld.Instance != null && HollowInWorld.Instance.ChairSaved is { } chair) book.Keeps(ChairInPlay.Kept, chair);
        return CityBookText.Of(book, true);
    }

    static void Opens()
    {
        if (TownInWorld.Instance != null) TownInWorld.Instance.RopeOpens(Kept(RopeInPlay.Kept));
        if (HollowInWorld.Instance != null) HollowInWorld.Instance.ChairOpens(Kept(ChairInPlay.Kept));
    }

    public void Did(FarTown town, string deed)
    {
        if (!book.Did(town, deed)) return;
        if (!Shared.Keeper) Shared.Send.FarTownDid(CityBook.Word("did", town, deed));
        Log($"{deed} done in the {town}");
    }

    void Update()
    {
        using var cost = Cost.Of("BroughtInPlay.Update");
        if (Shared.Keeper && FarTownsKept.Loaded != null)
        {
            var read = CityBookText.Into(book, FarTownsKept.Loaded);
            FarTownsKept.Loaded = null;
            Opens();
            if (read is CityBookText.ReadAs.Newer or CityBookText.ReadAs.WillNotRead) Debug.Log($"SAVE what was brought to the far towns would not read ({read}): forgotten");
        }
        var cam = Camera.main;
        if (cam == null) return;
        kites.Step(cam.transform.position, Seed, GameClock.FrameTookSeconds);
        Rim();
        points.Step(GameClock.FrameTookSeconds);
        lamps.Step(Bell(), book, (float)GameClock.Now);
        foreach (var k in known) k.Written();
        for (int i = 0; i < stands.Length; i++)
            if (stands[i].Laid) shown[i].Moves(book, Day, cam.transform.position, Seed, GameClock.FrameTookSeconds);
        ShipLost(GameClock.FrameTookSeconds);
        if (!GameClock.Reached(nextLook)) return;
        nextLook = GameClock.Next(LooksEvery);
        Crew();
        LidLampsFar.Others.Clear();
        for (int i = 0; i < stands.Length; i++)
        {
            if (!stands[i].Laid) continue;
            if (Shared.Keeper) Looks(stands[i]);
            if (Crews.Here != null && stands[i].Holds(Crews.Here.transform.position)) known[i].Look(book, Day, theSky.Here ? theSky.Hour : 12f, Crews.Here.transform.position);
            shown[i].Show(transform, book, Day, crew.Count);
            shown[i].Flames(book, Day, theSky.Here ? theSky.Hour : 12f, SeaInScene.Handed.Here ? SeaInScene.Handed.Weather.windStrength : 0f, Seas, LidLampsFar.Others);
        }
        OverTheWreck();
        if (Shared.Keeper) Tell();
    }

    void Crew()
    {
        crew.Clear();
        if (Crews.Here != null) crew.Add(Crews.Here.transform.position);
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsSpawned && !c.IsOwner) crew.Add(c.Feet);
    }

    void Looks(FarStand stand)
    {
        bool there = false;
        foreach (var feet in crew) there |= stand.Holds(feet);
        if (!there) return;
        if (book.There(stand.town, Day)) Log($"the crew comes to the {stand.town}, visit {book.Of(stand.town).visits}");
        Lying(stand);
        foreach (int id in round.Takes(book, stand.town, lying, GameClock.World))
        {
            var x = LooseThings.Instance.Find(id);
            Sounds.Once("Peg: knock", x.transform.position, 0.3f, 0.8f, 1.5f, 20f);
            Log($"{x.Kind} laid down in the {stand.town}");
            LooseThings.Instance.Remove(x);
        }
        var gift = round.Gives(book, stand.town, GameClock.World);
        if (gift != TownGift.None) Gives(stand, gift);
        if (stand is DeepStand deep) GivesBack(deep);
    }

    static Brought? BroughtOf(Loose x) => x.Kind switch
    {
        LooseKind.Fish => Brought.Fish,
        LooseKind.SaltCake => Brought.Salt,
        LooseKind.Timber => Brought.Timber,
        LooseKind.Coconut => Brought.Nut,
        LooseKind.Flax => Brought.Flax,
        LooseKind.Cloth => Brought.Cloth,
        LooseKind.LidLamp or LooseKind.Lamp or LooseKind.Torch => Brought.Flame,
        _ => null,
    };

    static bool Burns(Loose x) => x.TryGetComponent(out LidLamp lamp) ? lamp.Flame > 0f : x.TryGetComponent(out Torch torch) ? torch.Flame > 0f : x.IsLamp;

    void Lying(FarStand stand)
    {
        lying.Clear();
        if (LooseThings.Instance == null) return;
        foreach (var x in LooseThings.Instance.All)
        {
            if (x == null || BroughtOf(x) is not { } thing || BroughtPlaces.For(stand.town, thing, stand.Own(x.transform.position)) == null) continue;
            bool free = x.State is LooseState.Free or LooseState.Stood, slow = x.Body.isKinematic || x.Body.linearVelocity.sqrMagnitude < 0.02f;
            if (!free || !slow && !stand.Moves)
            {
                stillSince.Remove(x.Id);
                continue;
            }
            if (!stillSince.TryGetValue(x.Id, out float since)) stillSince[x.Id] = since = GameClock.Time;
            lying.Add(new ThingLying { id = x.Id, thing = thing, gotAt = x.GotAt, burns = Burns(x), wet = x.Wet, still = stand.Moves || GameClock.Time - since >= BroughtPlaces.StillFor, by = x.Who.ToString(CultureInfo.InvariantCulture) });
        }
    }

    void Gives(FarStand stand, TownGift gift)
    {
        var (at, yaw) = BroughtPlaces.GivesAt(stand.town, gift);
        var kind = gift switch { TownGift.Kite => LooseKind.BlueKite, TownGift.LidLamp => LooseKind.LidLamp, _ => LooseKind.SaltCake };
        LooseThings.Instance.MakeNew(kind, stand.World(at), stand.Turn * Quaternion.Euler(0f, yaw, 0f));
        Log($"{gift} laid ready in the {stand.town}");
    }

    void ShipLost(float dt)
    {
        if (!Shared.Keeper || !DeepInWorld.Asked || CityBoats.Ship is not { Bilge: { } bilge } ship) return;
        if (!full.Loses(bilge.Swamped, bilge.Fill, dt) || CrewBook.Here.Asks?.hoards.ShipLost(ship.transform.position) is not { } box) return;
        SeaTook.WentDown(book, box.number, Day);
        Log("the ship lies full of water and her strongbox has gone down");
    }

    public void Wanting(FarTown town, List<(Vector3 at, int player)> into)
    {
        into.Clear();
        if (LooseThings.Instance == null || System.Array.Find(stands, s => s.town == town) is not { Laid: true } stand) return;
        foreach (var x in LooseThings.Instance.All)
        {
            if (x == null || x.State != LooseState.Held || BroughtOf(x) is not { } thing || !CityWants.GoodEnough(thing, x.GotAt, GameClock.World, Burns(x), x.Wet) || !book.RoomFor(town, thing, Day)) continue;
            var place = BroughtPlaces.Of(town, thing);
            if (BroughtPlaces.Welcomes(place, stand.Own(x.transform.position))) into.Add((place.at, x.Who));
        }
    }

    void Own()
    {
        lost.Clear();
        var hoards = CrewBook.Here.Asks?.hoards;
        if (hoards != null)
            foreach (var pile in hoards.piles)
                if (pile.Sunk) lost.Add(new LostThere { key = -pile.number, x = pile.at.x, z = pile.at.z, own = true, day = SeaTook.DayOf(book, pile.number) });
    }

    void Lost()
    {
        Own();
        var cay = IslandPlan.Wreck(Seed).centre;
        lost.Add(new LostThere { key = 1, x = cay.x, z = cay.y });
        var shores = new KnownShores();
        if (shores.Take(ShoresKept.Saved) == KnownShores.ReadAs.Read && shores.Thing(System.Array.IndexOf(HalfWay.Things, HalfWay.Mast)) is { } mast) lost.Add(new LostThere { key = 2, x = mast.at.x, z = mast.at.y });
    }

    void GivesBack(DeepStand deep)
    {
        var hoards = CrewBook.Here.Asks?.hoards;
        if (hoards == null || !theSky.Here) return;
        Own();
        foreach (var l in lost)
            if (l.own && SeaTook.Brings(book, l, Day, theSky.Hour) && hoards.GivenBack(hoards.Pile((int)-l.key), deep.World(BroughtPlaces.GivesAt(FarTown.Deep, TownGift.SeaTook).at)) != null)
            {
                Log("the strongbox hangs in the bell, tied with a bow");
                return;
            }
    }

    DeepStand Bell()
    {
        foreach (var s in stands)
            if (s is DeepStand { Laid: true } deep) return deep;
        return null;
    }

    void Rim()
    {
        var me = LandCrew.Mine;
        bool on = false;
        var deep = Bell();
        if (me != null && deep is { AtTheTown: true } && DeepInWorld.Instance.Body.InTheRide)
            for (int h = 0; h < 2 && !on; h++)
            {
                if (!me.Down(h) || LooseThings.Instance == null || LooseThings.Instance.InHand(h) != null || me.Holds(h)) continue;
                var palm = deep.Own(me.Palm(h, out _));
                on = palm.y < RimHigh && Mathf.Abs(new Vector2(palm.x, palm.z).magnitude - DeepRide.Wide) < RimWithin;
            }
        if (!on)
        {
            rimSince = -1f;
            asks = false;
            return;
        }
        if (rimSince < 0f) rimSince = GameClock.Time;
        if (asks || GameClock.Time - rimSince < HandHeldFor) return;
        asks = true;
        if (Shared.Keeper) RimAsked();
        else
        {
            awaits = true;
            Shared.Send.FarTownDid(AtTheRim);
        }
    }

    void RimAsked()
    {
        if (!Shared.Keeper || Bell() is not { } deep) return;
        Lost();
        if (SeaTook.Asked(book, lost, deep.Foot.x, deep.Foot.z, Day) is not { } to) return;
        Log(string.Format(CultureInfo.InvariantCulture, "a hand under the sea points {0:0} degrees, {1} at {2:0} {3:0}", SeaTook.Bearing(to, deep.Foot.x, deep.Foot.z), to.own ? "the crew's own ship" : "a wreck", to.x, to.z));
        points.Goes(deep, book);
    }

    void OverTheWreck()
    {
        if (book.shown is not { reached: false } to) return;
        float level = SeaInScene.Handed.Here ? SeaInScene.Handed.Level : 0f;
        if (Shared.Keeper)
            foreach (var feet in crew)
                if (SeaTook.Comes(book, feet.x, feet.z)) Log("the crew comes to what was shown");
        float hour = theSky.Here ? theSky.Hour : 12f, sea = SeaInScene.Handed.Here ? SeaInScene.Handed.Weather.windStrength : 0f;
        if (Camera.main is { } cam && SeaTook.LampOver(book, cam.transform.position.x, cam.transform.position.z, hour >= 20f || hour < 5f, sea))
            LidLampsFar.Others.Add(new FarFlame { at = new Vector3(to.x, level + FarFlame.LitWater(Seas), to.z), candles = FarFlame.UnderTheSea, from = 0f, to = SeaTook.LampSeenTo });
    }

    void Tell()
    {
        if (!Shared.Together || !Shared.Joined || !(book.Changes != sent && GameClock.Reached(nextSend) || GameClock.Reached(nextResend))) return;
        sent = book.Changes;
        nextSend = GameClock.Next(SendsEvery);
        nextResend = GameClock.Next(ResendsEvery);
        Shared.Send.FarTownsText(CityBookText.Of(book));
    }

    static void Log(string said) => Debug.Log(string.Format(CultureInfo.InvariantCulture, "BROUGHT {0} at {1:0.0} s of the world's clock", said, GameClock.World));
}
