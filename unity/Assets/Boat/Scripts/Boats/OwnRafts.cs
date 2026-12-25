// A raft of one's own (B182) and the berth at the village dock's end (B255): spare rafts, rigged and stowed until wanted. Striking the dock's bell (DockBell) while the berth beside the dock's head is empty brings the first spare no one owns alongside it, tied to the berth's post and resting cheaply on the water (Boat.Settle) until someone boards it (Strike); cast off by a player who has none, it becomes theirs, and the berth is empty for the next stroke. What the berth brings is a list (Brings: the raft; the ship, B247, first once ShipUnlocked, which is off: the berth is made for a raft and too small for it). The ship is laid at her mooring off the dock's head (LayShip, the Debug page's "A ship by the dock"; B282): a pile in water deep enough under her keel at the lowest sea wherever she swings on a rope from it (OwnRaftPlan.ShipMooring), made when she is first laid; one reaches her from the dock by swimming out and climbing her side. A save names the pile as TiedToHerMooring; a ship loaded tied with no one aboard rests on the water where she was saved (Boat.Settle) until someone boards her or casts her off, as a raft at the berth does. For tests, the host (or a lone player) can still give a player the one that is theirs (Ask, Give; OwnRaftBook), laid beside them on deep enough water or at the nearest such water off the shore they stand on, clear of the dock and of every other boat (OwnRaftPlan, B246: laid on a moored raft, the two fought). Each is a raft as any other: floated by the host, sailed by whoever is aboard, kept in a save with its owner, if any, and the dock post it is tied to (B226).
using System.Collections.Generic;
using UnityEngine;

public class OwnRafts : MonoBehaviour
{
    public const int ShipRows = 700;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void PlaceRows() => MenuRows.Place(ShipRows, true, add =>
    {
        var berth = Instance;
        if (berth != null && berth.ship != null && GameClock.SourceKind != GameClock.Kind.Host) add("A ship by the dock", berth.ShipForMe);
    });

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public const string RaftName = "Own raft";

    public Boat[] rafts = new Boat[0];
    public Boat ship;

    public static bool ShipUnlocked;

    public const int TiedToHerMooring = -2;
    Bollard mooring;
    public Bollard ShipMooring => mooring;

    public static OwnRafts Instance { get; private set; }

    OwnRaftBook book;
    readonly List<IslandPlan> near = new();

    public OwnRaftBook Book => book ??= new OwnRaftBook(rafts.Length);

    void OnEnable() => Instance = this;

    void Update()
    {
        using var cost = Cost.Of("OwnRafts.Update");
        if (ship != null && !Shared.Keeper && !ship.Stowed && mooring == null) ShipPost();
        if (ship != null && !ship.Stowed && ship.GetComponent<PatchesShown>() == null) ship.gameObject.AddComponent<PatchesShown>();
        for (int i = 0; i < rafts.Length; i++)
        {
            var r = rafts[i];
            if (r == null || !Shared.Keeper || r.Stowed || r.Afloat.Resting || r.Afloat.TiedTo != null || r.Crew.Count == 0 || Book.OwnerOf(i) != null) continue;
            string key = KeyOfCrew(r.Crew[0]);
            if (Book.Of(key) >= 0) continue;
            Book.Set(i, key);
            Debug.Log($"OWN RAFT {i + 1} cast off from the berth by {key}: theirs");
        }
        if (RaftAshore.On && Shared.Keeper) LostRaft();
    }

    readonly RaftAshore ashore = new();

    void LostRaft()
    {
        Boat raft = null;
        bool afloat = false;
        foreach (var b in Every<Boat>.All)
        {
            if (b == null || b.Stowed) continue;
            afloat |= b.Crew.Count > 0;
            if (b.IsTheRaft && !b.remote) raft = b;
        }
        var me = Crews.Here;
        if (raft == null || me == null || raft.LashedTo != null || raft.Lashing.Lashed.Count > 0 || BoatRope.RopedTo(raft) != null) return;
        var at = raft.transform.position;
        float nearest = float.MaxValue;
        var ear = me.transform.position;
        bool swims = me.Swimming;
        void From(Vector3 feet)
        {
            float d = new Vector2(feet.x - at.x, feet.z - at.z).magnitude;
            if (d >= nearest) return;
            nearest = d;
            ear = feet;
        }
        From(me.transform.position);
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsSpawned && !c.IsOwner)
            {
                From(c.Feet);
                swims |= c.InWater;
            }
        bool leftAlone = !afloat && !swims && raft.Afloat.TiedTo == null && !raft.Anchor.Holding && !raft.OnSand.Still && GroundAt(new Vector2(at.x, at.z)) < -RaftAshore.DeepUnder;
        if (!ashore.Step(leftAlone, nearest, GameClock.Step)) return;
        int seed = Islands.Instance != null ? Islands.Instance.seed : 1;
        IslandPlan.Near(seed, new Vector2(ear.x, ear.z), 50f, near);
        var island = IslandPlan.GroundUnder(near, p => p, new Vector2(ear.x, ear.z));
        if (island == null || RaftAshore.Where(island, new Vector2(at.x, at.z), raft.design.depth, TakenBy(raft)) is not { } lies) return;
        var turned = Quaternion.LookRotation(new Vector3(lies.inland.x, lies.slope, lies.inland.y), Vector3.up);
        raft.Gear.TakeInAnchors();
        raft.SetSails(0f);
        raft.Body.position = lies.at;
        raft.Body.rotation = turned;
        raft.transform.SetPositionAndRotation(lies.at, turned);
        raft.Sharing.Jump(lies.at, turned);
        raft.Body.linearVelocity = raft.Body.angularVelocity = Vector3.zero;
        raft.Afloat.Jumped();
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "RAFT lost off ({0:0}, {1:0}) washed up at ({2:0.0}, {3:0.0})", at.x, at.z, lies.at.x, lies.at.z));
    }

    System.Func<Vector2, bool> TakenBy(Boat raft) => spot =>
    {
        foreach (var b in Every<Boat>.All)
            if (b != raft && !b.Stowed && (new Vector2(b.transform.position.x, b.transform.position.z) - spot).magnitude < RaftAshore.Clear) return true;
        return false;
    };

    static string KeyOfCrew(ICrew c) => c is IShared n ? n.Key : MyKey;

    public static string[] Brings => ShipUnlocked ? new[] { "ship", "raft" } : new[] { "raft" };

    public Boat LayShip()
    {
        var village = Village.Instance;
        if (ship == null || village == null) return null;
        var sea = theSea;
        float level = sea.Here ? sea.Level : 0f;
        var spot = ShipBerth(level);
        Lay(ship, new Vector3(spot.at.x, level, spot.at.y), Quaternion.LookRotation(new Vector3(spot.facing.x, 0f, spot.facing.y), Vector3.up));
        HoldAlongside();
        if (ship.GetComponent<PatchesShown>() == null) ship.gameObject.AddComponent<PatchesShown>();
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "SHIP laid alongside the ship's pier at ({0:0.0}, {1:0.0}), her line to its post at ({2:0.0}, {3:0.0}), the gangway down", spot.at.x, spot.at.y, spot.post.x, spot.post.y));
        return ship;
    }

    void HoldAlongside()
    {
        ship.Afloat.HeldBy = mooring;
        ship.Afloat.ShowTie(mooring, (mooring.Top - ship.transform.TransformPoint(ship.Gear.PainterCleat)).magnitude + 0.3f);
        ship.Afloat.Settle();
    }

    public OwnRaftPlan.Pier Pier { get; private set; }

    public Bollard ShipPost()
    {
        if (mooring == null && ship != null && Village.Instance != null)
        {
            ShipBerth(theSea.Level);
            ship.Afloat.HeldBy = mooring;
        }
        return mooring;
    }

    public static int PostNumber(Bollard post) => post == null ? -1 : Instance != null && post == Instance.mooring ? TiedToHerMooring : post.Index;

    public static Bollard PostNumbered(int number) => number == TiedToHerMooring ? (Instance != null ? Instance.ShipPost() : null) : Bollard.At(number);

    public static Bollard PostNumbered(int number, Vector3 top) => number == TiedToHerMooring ? (Instance != null ? Instance.ShipPost() : null) : Bollard.At(number, top);

    OwnRaftPlan.Mooring ShipBerth(float level)
    {
        var plan = IslandPlan.Home(Village.Instance.seed);
        Pier = OwnRaftPlan.ShipPier(plan.dockFrom, plan.villageWay, plan.dockLength, Village.HeadDepth, ship.design.length, ship.design.beam, ShipPlan.Draft, GroundAt, level);
        BuildPier(Pier, level);
        return Pier.berth;
    }

    void BuildPier(OwnRaftPlan.Pier p, float level)
    {
        if (mooring != null) return;
        float deck = Village.Instance.deck;
        var root = new GameObject("The ship's pier").transform;
        root.SetParent(transform, false);
        var way = new Vector3(p.way.x, 0f, p.way.y);
        var side = new Vector3(p.side.x, 0f, p.side.y);
        var start = new Vector3(p.from.x, deck, p.from.y);
        float rampRun = OwnRaftPlan.PierRamp, lift = p.high - deck;
        var rampEnd = start + way * rampRun + Vector3.up * lift;
        Section(root, "Ramp", start, rampEnd, way, OwnRaftPlan.PierWidth);
        var end = new Vector3(p.to.x, p.high, p.to.y);
        Section(root, "Walk", rampEnd, end, way, OwnRaftPlan.PierWidth);
        var posts = new GameObject("Posts").transform;
        posts.SetParent(root, false);
        for (float along = 1.5f; along < p.length; along += 3f)
            for (int s = -1; s <= 1; s += 2)
            {
                var top = start + way * along + side * (s * (OwnRaftPlan.PierWidth * 0.5f - 0.1f));
                top.y = p.HighAt(along, deck) - 0.1f;
                var foot = new Vector3(top.x, Mathf.Max(GroundAt(new Vector2(top.x, top.z)), -12f) - 0.5f, top.z);
                BuildingKit.Post(posts, foot, top, 0.22f);
            }
        BuildingKit.Join(posts);
        var postAt = new Vector3(p.berth.post.x, p.high, p.berth.post.y);
        var post = BuildingKit.Post(root, postAt - Vector3.up * 0.2f, postAt + Vector3.up * 0.6f, 0.2f);
        post.name = "The ship's post";
        mooring = new GameObject("Bollard").AddComponent<Bollard>();
        mooring.transform.SetParent(post, true);
        mooring.transform.position = postAt + Vector3.up * 0.6f;
        var plank = new GameObject("The gangway").AddComponent<Gangway>();
        plank.transform.SetParent(root, false);
        plank.Set(ship, new Vector3(p.gangwayFoot.x, p.high, p.gangwayFoot.y), mooring);
    }

    static void Section(Transform root, string name, Vector3 from, Vector3 to, Vector3 way, float width)
    {
        var t = new GameObject(name).transform;
        t.SetParent(root, false);
        var along = to - from;
        t.SetPositionAndRotation(from, Quaternion.LookRotation(along.normalized, Vector3.up));
        BuildingKit.Decking(t, width, along.magnitude, width, 0.01f, 7);
        var walk = new GameObject("Boards").AddComponent<BoxCollider>();
        walk.transform.SetParent(t, false);
        walk.transform.localPosition = new Vector3(0f, -0.06f, along.magnitude * 0.5f);
        walk.size = new Vector3(width, 0.12f, along.magnitude);
    }

    public void ShipForMe()
    {
        var laid = LayShip();
        var s = Crews.Here;
        if (laid != null && s is IBoards b) b.Board(laid);
    }

    Boat BringShip()
    {
        if (!Berth(ship, out var at, out var turned, out var post)) return null;
        Lay(ship, at, turned);
        if (post != null) ship.Afloat.ShowTie(post, (post.Top - ship.transform.TransformPoint(ship.Gear.PainterCleat)).magnitude + 0.3f);
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "SHIP brought to the berth at ({0:0.0}, {1:0.0}): the berth is made for a raft, too small for it", at.x, at.z));
        return ship;
    }

    public bool Berth(Boat raft, out Vector3 at, out Quaternion turned, out Bollard post)
    {
        at = Vector3.zero;
        turned = Quaternion.identity;
        post = null;
        var village = Village.Instance;
        if (raft == null || village == null) return false;
        var plan = IslandPlan.Home(village.seed);
        var sea = theSea;
        float level = sea.Here ? sea.Level : 0f;
        var spot = OwnRaftPlan.Moorings(plan.dockFrom, plan.villageWay, plan.dockLength, village.dockWidth, raft.design.length, raft.design.beam, plan.Height, level)[OwnRaftPlan.Berth];
        at = new Vector3(spot.at.x, level, spot.at.y);
        turned = Quaternion.LookRotation(new Vector3(spot.facing.x, 0f, spot.facing.y), Vector3.up);
        float best = float.MaxValue;
        foreach (var b in Bollard.All)
        {
            float d = (new Vector2(b.transform.position.x, b.transform.position.z) - spot.post).sqrMagnitude;
            if (d < best) { best = d; post = b; }
        }
        return true;
    }

    public Boat AtBerth()
    {
        var any = System.Array.Find(rafts, r => r != null);
        if (!Berth(any, out var at, out _, out _)) return null;
        foreach (var b in Every<Boat>.All)
        {
            if (b.Stowed || b.LashedTo != null) continue;
            var p = b.transform.position;
            if (new Vector2(p.x - at.x, p.z - at.z).magnitude < OwnRaftPlan.BerthTaken) return b;
        }
        return null;
    }

    public Boat Strike()
    {
        if (AtBerth() != null) return null;
        if (ShipUnlocked && ship != null && ship.Stowed && !ship.remote) return BringShip();
        int i = -1;
        for (int k = 0; k < rafts.Length && i < 0; k++)
            if (rafts[k] != null && rafts[k].Stowed && !rafts[k].remote && Book.OwnerOf(k) == null) i = k;
        if (i < 0)
        {
            Debug.Log("OWN RAFT none left to bring to the berth");
            return null;
        }
        var raft = rafts[i];
        if (!Berth(raft, out var at, out var turned, out var post)) return null;
        Lay(raft, at, turned);
        if (post != null) raft.Afloat.ShowTie(post, (post.Top - raft.transform.TransformPoint(raft.Gear.PainterCleat)).magnitude + 0.3f);
        raft.Afloat.Settle();
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "OWN RAFT {0} brought to the berth at ({1:0.0}, {2:0.0}), tied to post {3}", i + 1, at.x, at.z, post != null ? post.Index : -1));
        return raft;
    }

    void OnDisable()
    {
        if (Instance == this) Instance = null;
    }


    public static string MyKey
    {
        get
        {
            var o = MyShared;
            return o != null ? o.Key : CrewKeys.Of(Settings.PlayerNumber, null, 0);
        }
    }

    public static IShared MyShared
    {
        get
        {
            foreach (var o in Crews.Shared)
                if (Crews.Alive(o) && o.IsSpawned && o.IsOwner) return o;
            return null;
        }
    }

    public int IndexOf(Boat raft) => System.Array.IndexOf(rafts, raft);

    public Boat Laid(int i) => i >= 0 && i < rafts.Length && rafts[i] != null && !rafts[i].Stowed ? rafts[i] : null;

    public static int Aboard(Boat b) => b != null && b.ownRaft && Instance != null ? Instance.IndexOf(b) : -1;

    public void Ask()
    {
        var s = Crews.Here;
        if (s == null) return;
        var feet = s.transform.position;
        var ahead = s.transform.forward;
        var facing = new Vector2(ahead.x, ahead.z);
        var mine = MyShared;
        if (mine != null && !mine.IsServer)
        {
            mine.AskOwnRaft(feet, facing);
            return;
        }
        var raft = Give(MyKey, feet, facing);
        if (raft != null && s is IBoards b) b.Board(raft);
    }

    public Boat Give(string owner, Vector3 feet, Vector2 facing)
    {
        int had = Book.Of(owner);
        int i = Book.Take(owner, k => rafts[k] != null && rafts[k].Stowed);
        if (i < 0)
        {
            Debug.Log($"OWN RAFT none left for {owner}");
            return null;
        }
        var sea = theSea;
        float level = sea.Here ? sea.Level : 0f;
        var from = new Vector2(feet.x, feet.z);
        var raft = rafts[i];
        if (!OwnRaftPlan.Where(from, facing, GroundAt, level, p => Clear(raft, p), out var at))
        {
            if (had < 0) Book.Set(i, null);
            Debug.Log($"OWN RAFT no water near ({feet.x:0}, {feet.z:0}) for {owner}");
            return null;
        }
        var way = OwnRaftPlan.Facing(from, at);
        Lay(raft, new Vector3(at.x, level, at.y), Quaternion.LookRotation(new Vector3(way.x, 0f, way.y), Vector3.up));
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "OWN RAFT {0} to {1} at ({2:0.0}, {3:0.0}), {4:0.0} m from them", i + 1, owner, at.x, at.y, (at - from).magnitude));
        return raft;
    }

    readonly List<(Vector2 at, float halfLength)> others = new();

    bool Clear(Boat raft, Vector2 at)
    {
        var village = Village.Instance;
        if (village != null)
        {
            var plan = IslandPlan.Home(village.seed);
            if (!OwnRaftPlan.ClearOfDock(at, plan.dockFrom, plan.villageWay, plan.dockLength, raft.design.length * 0.5f)) return false;
        }
        others.Clear();
        foreach (var b in Every<Boat>.All)
        {
            if (b == raft || b.Stowed || b.LashedTo != null) continue;
            var p = b.transform.position;
            others.Add((new Vector2(p.x, p.z), b.design.length * 0.5f));
        }
        return OwnRaftPlan.ClearOfBoats(at, raft.design.length * 0.5f, others);
    }

    public float GroundAt(Vector2 at)
    {
        int seed = Islands.Instance != null ? Islands.Instance.seed : 1;
        IslandPlan.Near(seed, at, 50f, near);
        float ground = -100f;
        foreach (var p in near) ground = Mathf.Max(ground, p.Height(at));
        return ground;
    }

    public void Lay(Boat raft, Vector3 at, Quaternion turned)
    {
        if (!raft.gameObject.activeSelf) raft.gameObject.SetActive(true);
        raft.Stow(false);
        raft.Afloat.Stir();
        raft.Gear.TakeInAnchors();
        raft.Afloat.ShowTie(null, 0f);
        var sea = theSea;
        if (sea.Here && !CavesHere.Awaited(at))
        {
            at = raft.Afloat.Floating(sea, at);
            turned = raft.Afloat.Level(sea, at, turned);
        }
        raft.Body.position = at;
        raft.Body.rotation = turned;
        raft.transform.SetPositionAndRotation(at, turned);
        raft.Sharing.Jump(at, turned);
        if (!raft.Body.isKinematic) raft.Body.linearVelocity = raft.Body.angularVelocity = Vector3.zero;
        raft.SetSails(0f);
        raft.Afloat.LayOnSeaAgain();
    }

    public List<SaveGame.OwnRaft> Saved()
    {
        var list = new List<SaveGame.OwnRaft>();
        for (int i = 0; i < rafts.Length; i++)
        {
            var r = rafts[i];
            if (r == null || r.Stowed) continue;
            list.Add(new SaveGame.OwnRaft { owner = Book.OwnerOf(i) ?? "", raft = i, at = r.transform.position, turn = r.transform.rotation, tiedTo = PostNumber(r.Afloat.TiedTo), tieLength = r.Afloat.TieLength, water = r.Bilge != null ? r.Bilge.Water : 0f,
                cloth = (int)r.Rig.Cloth, mastBroken = r.Rig.NeedsAMast, sailSet = r.Sail != null ? r.Sail.set : 0f, sheet = r.Sail != null ? r.Sail.sheet : 0f, rudder = r.Rudder != null ? r.Rudder.set : 0f,
                anchorOut = r.Anchor != null && !r.Gear.ConeOnLine ? r.Anchor.Out : 0f, anchorStone = r.Anchor != null ? r.Anchor.Stone : Vector3.zero, anchorOnBed = r.Anchor != null && r.Anchor.OnBed, sand = r.OnSand.Told });
        }
        return list;
    }

    public ShipStory Story => ship != null && ship.TryGetComponent(out ShipLook look) ? look.Story : null;

    public void SaveShip(SaveGame save)
    {
        save.shipLaid = ship != null && !ship.Stowed;
        save.shipStory = Story != null ? Story.Text : "";
        if (!save.shipLaid) return;
        bool goingDown = ship.Afloat.Carried != null && Story != null && Story.Launched;
        save.shipAt = goingDown ? Story.RestsAt : ship.transform.position;
        save.shipTurn = goingDown ? Quaternion.Euler(0f, Story.RestsTurn, 0f) : ship.transform.rotation;
        save.shipSets.Clear();
        save.shipSheets.Clear();
        for (int m = 0; m < ship.MastCount; m++)
        {
            save.shipSets.Add(ship.SailOf(m).set);
            save.shipSheets.Add(ship.SailOf(m).sheet);
        }
        save.shipTiedTo = ship.Afloat.TiedTo == null ? -1 : ship.Afloat.TiedTo == mooring ? TiedToHerMooring : ship.Afloat.TiedTo.Index;
        save.shipTieLength = ship.Afloat.TieLength;
        save.shipWater = ship.Bilge != null ? ship.Bilge.Water : 0f;
        bool streamed = ship.Gear.ConeOnLine && ship.SeaAnchor.Out > 0f;
        save.shipConeOut = streamed ? ship.SeaAnchor.Out : 0f;
        save.shipCone = streamed ? ship.SeaAnchor.Cone : Vector3.zero;
        bool down = !ship.Gear.ConeOnLine && ship.Anchor.Out > 0f;
        save.shipAnchorOut = down ? ship.Anchor.Out : 0f;
        save.shipAnchorStone = down ? ship.Anchor.Stone : Vector3.zero;
        save.shipAnchorOnBed = down && ship.Anchor.OnBed;
        save.shipBattened = ship.Gear.Battened;
        save.shipHoled = ship.Bilge != null ? Mathf.Max(0f, ship.Bilge.holed - ship.Bilge.burnt) : 0f;
    }

    public void LoadShip(SaveGame save)
    {
        if (ship == null || ship.remote) return;
        Story?.Take(save.ShipStoryKept ? save.shipStory : "");
        if (!save.shipLaid)
        {
            ship.Stow(true);
            return;
        }
        var at = save.shipAt;
        var turned = save.shipTurn;
        bool moored = save.shipTiedTo == TiedToHerMooring && Village.Instance != null;
        bool laidAgain = false;
        if (moored)
        {
            float level = theSea.Level;
            var spot = ShipBerth(level);
            laidAgain = OwnRaftPlan.LaidAgainAtBerth(new Vector2(at.x, at.z), spot.at);
            if (laidAgain)
            {
                at = new Vector3(spot.at.x, level, spot.at.y);
                turned = Quaternion.LookRotation(new Vector3(spot.facing.x, 0f, spot.facing.y), Vector3.up);
            }
        }
        Lay(ship, at, turned);
        for (int m = 0; m < ship.MastCount; m++)
        {
            if (m < save.shipSets.Count) ship.SailOf(m).set = save.shipSets[m];
            if (m < save.shipSheets.Count) ship.SailOf(m).sheet = save.shipSheets[m];
        }
        ship.Afloat.Flood(save.shipWater);
        if (ship.Bilge != null && save.HoledKept) ship.Bilge.holed = save.shipHoled;
        if (ship.Bilge != null) ship.Bilge.Battened = save.HatchKept && save.shipBattened;
        ship.Gear.ShowBatten(ship.Gear.Battened);
        ship.Gear.StreamCone(save.shipCone, save.shipConeOut);
        if (save.shipAnchorOut > 0f) ship.Anchor.Restore(save.shipAnchorStone, save.shipAnchorOut, save.shipAnchorOnBed);
        if (laidAgain) ship.Afloat.ShowTie(mooring, (mooring.Top - ship.transform.TransformPoint(ship.Gear.PainterCleat)).magnitude + 0.3f);
        else ship.Afloat.ShowTie(moored ? mooring : Bollard.At(save.shipTiedTo), save.shipTieLength);
        ship.Afloat.HeldBy = mooring;
        if (ship.Afloat.TiedTo != null && (ship.Crew.Count == 0 || ship.Afloat.Alongside)) ship.Afloat.Settle();
        TieToHerPost(save.ownRafts);
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "SHIP loaded at ({0:0.0}, {1:0.0}){2}{3}, {4:0.0} m3 in her{5}", at.x, at.z, save.shipTiedTo >= 0 ? " tied to post " + save.shipTiedTo : "", laidAgain ? string.Format(System.Globalization.CultureInfo.InvariantCulture, ", laid again at her berth from ({0:0.0}, {1:0.0})", save.shipAt.x, save.shipAt.z) : "", save.shipWater, save.shipConeOut > 0f ? string.Format(System.Globalization.CultureInfo.InvariantCulture, ", her sea anchor {0:0.0} m out", save.shipConeOut) : ""));
    }

    void TieToHerPost(List<SaveGame.OwnRaft> saved)
    {
        if (saved == null || mooring == null) return;
        foreach (var o in saved)
            if (o.tiedTo == TiedToHerMooring && o.raft >= 0 && o.raft < rafts.Length && rafts[o.raft] != null && !rafts[o.raft].Stowed)
                rafts[o.raft].Afloat.ShowTie(mooring, o.tieLength);
    }

    public void Load(List<SaveGame.OwnRaft> saved, bool rigSaved = true)
    {
        Book.Clear();
        foreach (var r in rafts) if (r != null && !r.remote) r.Stow(true);
        if (saved != null)
            foreach (var o in saved)
            {
                if (o.raft < 0 || o.raft >= rafts.Length || rafts[o.raft] == null) continue;
                string owner = CrewKeys.OwnerFromSave(o.owner, MyKey);
                if (owner != o.owner) Debug.Log($"OWN RAFT {o.raft + 1} saved as {(string.IsNullOrEmpty(o.owner) ? "no one's" : o.owner + "'s")}: now {(owner == null ? "no one's, for the bell to bring" : owner + "'s")}");
                Book.Set(o.raft, owner);
                Lay(rafts[o.raft], o.at, o.turn);
                rafts[o.raft].OnSand.LayAsSaved(o.sand, o.at, o.turn);
                var r = rafts[o.raft];
                r.Afloat.Flood(o.water);
                r.Afloat.ShowTie(o.tiedTo == TiedToHerMooring ? null : PostNumbered(o.tiedTo), o.tieLength);
                if (!rigSaved) continue;
                r.Rig.Fit((SailCloth)o.cloth);
                r.Sharing.ShowMast(o.mastBroken);
                if (r.Sail != null) { r.Sail.set = o.sailSet; r.Sail.sheet = o.sheet; }
                if (r.Rudder != null) r.Rudder.set = r.Rudder.angle = o.rudder;
                if (r.Anchor != null && o.anchorOut > 0f) r.Anchor.Restore(o.anchorStone, o.anchorOut, o.anchorOnBed);
            }
    }
}
