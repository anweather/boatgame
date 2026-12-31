using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using UnityEngine;

// Asks, coins and stalls in play (#1560, #1564), behind -trade, off, and only where the home village stands as made (-home-village-made). The host (or a lone player) keeps the crew's one CrewAsks: it steps it by the world's clock, looks a few times a second at what lies still on the mats (a mat keeps what is let go on it from rolling; a thing a taken ask wants is given and is the village's; on a trading mat it is laid for the stall to answer), does what a hand closed on (TradeRound; a crew member's comes as a TradeDeed), puts what is bought into that hand, drops half a purse where somebody washes up, and lets the gull have its fish. Every village with a board has its own (CrewAsks.AsksOf, the stand's place); a parcel taken off one is put in the hand that took it, laid on the other's mat it is given, laid back on its own it is given back, and who sent it or gets it is told to the talk (ParcelKin, VillageHands.ComesTo). The other village's stand is there on this machine too when only a friend is by it (NearIsleInWorld.Laid): where its ground is not raised, a thing let go lies on the plan's own height (LooseThings.HeldOffGround). The one text of it all (AsksSaved) goes to the crew when it changes and every ResendsEvery for one who joins, and is the save's field asks (KeptText.Asks). Every machine draws from that text: tokens, ribbons, coins, what was given, the fallen coins. With -asks-that-send a chart held up before a board does the asks that wait for it (SentOut), and whoever stands nearest says what they wonder as such a token is taken and what they say as the chart is held up. TRADE lines in the log, each with every coin there is.
public sealed class TradeInPlay : MonoBehaviour
{
    public const float MatEvery = 0.2f, StillFor = 0.5f, SendsEvery = 0.4f, ResendsEvery = 8f, ShownTo = 70f, KeeperWatches = 7f, SpeaksEvery = 10f, PileRound = 0.22f, PeopledWithin = 140f, CaughtUnder = 0.12f;
    public const int Rows = 910;

    public static TradeInPlay Instance { get; private set; }

    public CrewAsks Asks => CrewBook.Here.Asks;

    readonly SortedDictionary<int, TradeStand> stands = new();
    readonly TradeHands hands = new();
    readonly Dictionary<int, float> lonely = new();
    HandsAndPurses purses;
    readonly Dictionary<int, float> stillSince = new();
    readonly HashSet<int> fishKnown = new();
    readonly HashSet<string> spokenTo = new();
    readonly CrewLandings landings = new();
    readonly System.Text.StringBuilder written = new();
    readonly TradeGull gull = new();
    readonly SeaSentOver sentOver = new();
    Task<List<AskPlace>> places;
    Task<(HomeVillagePlan village, HomeSea sea)> ready;
    HomeSea sea;
    IslandPlan home;
    HomeVillagePlan village;
    Transform piles;
    readonly KitComing.Pictures pictures = new();
    KitComes pilesCome;
    string text = "", sent = "", pilesShown = "", told;
    float nextLook, nextSecond, nextSend, nextResend;
    double nextSpeaks;
    Vector3? watched;
    double watchedUntil;
    int watchedBy;
    bool allFishKnown;

    static bool On => HomeVillageLaid.Trades;

    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
    static void EarnTheRaft()
    {
        if (On && RaftSteps.On) RaftMadeShown.EarnFrom(0);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void PlaceRows()
    {
        if (!On) return;
        MenuRows.Place(Rows, true, add =>
        {
            var t = Instance;
            if (t == null || t.Asks == null) return;
            if (!Shared.Keeper) return;
            add("Fifty bronze from the village's chest", () => t.Lent(50));
            if (RaftSteps.On)
                foreach (int step in new[] { RaftEarned.Rack, RaftEarned.Shelter })
                    if (!t.Asks.raft.Has(step)) add($"The raft has the {(step == RaftEarned.Rack ? RaftEarned.RackGood : RaftEarned.ShelterGood)}", () => t.FitByHand(step));
            add("The gull, now", () =>
            {
                t.Asks.gullDay = -1;
                t.gull.Now(GameClock.World);
            });
        });
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!On || Instance != null) return;
        var go = new GameObject("Trade in play");
        DontDestroyOnLoad(go);
        go.AddComponent<TradeInPlay>();
    }

    int Seed => GroundHere.Seed;

    void Awake()
    {
        Instance = this;
        pilesCome = new KitComes("Fallen coins", pictures);
        SentOut.Here.Forget();
        purses = gameObject.AddComponent<HandsAndPurses>();
        LooseThings.Others = (eye, reach) => Mathf.Min(purses.OffOf(eye, reach), hands.OffOf(eye, reach));
        VillageHands.Home.Asked = person => Asks?.hands.Of(person);
        LooseThings.SpokenFor = OnAMat;
        LooseThings.CameAshore = WashedUp;
        VillagePeople.Watches = Watches;
        VillageTalk.Also = Knows;
        KnownHere.Board.tellsOfAnotherLand = SentOut.On;
        KnownHere.Board.Question = place => SentOut.Question(Asks, place);
        KnownHere.Board.Answer = place => SentOut.Answer(Asks, place);
        Shared.AsksTold += Told;
        Shared.TradeAsked += Asked;
        KeptText.Asks.Text = () => Asks != null ? AsksSaved.Write(Asks) : "";
    }

    void OnDestroy()
    {
        if (Instance != this) return;
        Instance = null;
        Shared.AsksTold -= Told;
        Shared.TradeAsked -= Asked;
        VillageHands.Home.Asked = null;
        LooseThings.Others = null;
        LooseThings.SpokenFor = null;
        LooseThings.CameAshore = null;
        VillagePeople.Watches = null;
        VillageTalk.Also = null;
        KnownHere.Board.Question = KnownHere.Board.Answer = null;
        KeptText.Asks.Text = null;
        CrewBook.Here.Asks = null;
    }

    public void Stand(TradeStand stand)
    {
        if (stands.TryGetValue(stand.place, out var had)) had.Fall();
        stands[stand.place] = stand;
        stand.Raise(transform);
    }

    public void Gone(int place)
    {
        if (!stands.TryGetValue(place, out var stand)) return;
        stand.Fall();
        stands.Remove(place);
        if (Asks != null && Asks.stalls.TryGetValue(place, out var stall)) stall.Mat.Clear();
    }

    void Update()
    {
        using var cost = Cost.Of("TradeInPlay.Update");
        if (GroundHere.Now == null || !Ready() || !CrewBook.Here.Knows(Seed)) return;
        if (KeptText.Asks.Loaded != null) Load(KeptText.Asks.Loaded);
        if (told != null) Follow();
        if (Asks == null && Shared.Keeper)
            using (Cost.Of("TradeInPlay.Begun")) Take(CrewBook.Here.Begun(Seed, sea));
        if (Asks == null) return;
        double now = GameClock.World;
        bool look = GameClock.Reached(nextLook), second = GameClock.Reached(nextSecond);
        if (look) nextLook = GameClock.Next(MatEvery);
        if (second)
        {
            nextSecond = GameClock.Next(1f);
            OtherVillageStands();
            HomeStandsWhereItsPeopleAre();
        }
        if (Shared.Keeper)
        {
            if (second && Asks.Advance(now)) Log("the board is laid", 0);
            if (second)
                using (Cost.Of("TradeInPlay.Errands")) LayTheHands(now);
            if (look) AtTheBench(now);
            Palms();
            if (look) LookAtTheMats(now);
            if (look) LookAtTheHands(now);
            if (look && SentOut.On) LookAtTheCharts(now);
            if (second) Crew(now);
            if (second) Wets();
        }
        if (second && SentOut.On) sentOver.Look(Seed, home, Asks, now);
        TheGull(now);
        if (purses.Step(prices, out var deed) || hands.Step(purses.all, purses.AtHip || BehindTheChart(), out deed))
        {
            if (Shared.Crew) Shared.Send.TradeDeed(deed.Pack());
            else DoHere(deed, Shared.Me, OwnRafts.MyKey);
        }
        if (Shared.Keeper && look) Tell();
        if (look)
            using (Cost.Of("TradeInPlay.Show")) Show(now);
        foreach (var stand in stands.Values) stand.Step();
        if (pilesCome.Step(transform) is not { } come) return;
        if (piles != null) TradeStand.Dropped(piles);
        piles = come;
    }

    static (HomeVillagePlan, HomeSea) MadeReady(int seed, IslandPlan island, List<AskPlace> found)
    {
        var plan = HomeVillageLaid.PlanOf(island);
        try
        {
            TradeFrame board = VillageTrade.Board(plan), stall = VillageTrade.Stall(plan);
            var asks = TradeReady.GoneThrough(seed, HomeSea.Of(found), stall, VillageTrade.Laid(plan, stall, TradePlaces.Trading), board, VillageTrade.Laid(plan, board, TradePlaces.Giving));
            asks.hands.Lay(asks.day, Errands.Of(new Folk(TalkTowns.Home(plan, null)), asks.day, 0.0, asks.pace.DaySeconds, asks.NotFromAHand()));
            HoardPlaces.Chest(plan);
        }
        catch (System.Exception e)
        {
            Debug.LogException(e);
        }
        return (plan, HomeSea.Of(found));
    }

    bool Ready()
    {
        if (sea != null) return true;
        if (places == null)
        {
            int seed = Seed;
            home = IslandPlan.Home(seed);
            places = LowWork.OutOfSight(() => AskPlaces.Of(seed, p => Flax.Stands(p).Count > 0));
            CoconutsLying.Begin(seed);
        }
        if (!places.IsCompleted || !HomeVillageLaid.Ready(home)) return false;
        if (ready == null)
        {
            var (seed, island, found) = (Seed, home, places.Result);
            ready = LowWork.OutOfSight(() => MadeReady(seed, island, found));
        }
        if (ready.IsFaulted)
        {
            Debug.LogException(ready.Exception);
            enabled = false;
        }
        if (!ready.IsCompletedSuccessfully || Village.Instance == null) return false;
        (village, sea) = ready.Result;
        purses.Stands(village);
        using (Cost.Of("TradeInPlay.Stands")) StandsAtHome();
        return true;
    }

    void StandsAtHome()
    {
        TradeFrame board = VillageTrade.Board(village), stall = VillageTrade.Stall(village);
        Stand(new TradeStand(HomeSea.Home, stall, VillageTrade.Laid(village, stall, TradePlaces.Trading), board, VillageTrade.Laid(village, board, TradePlaces.Giving), pictures));
    }

    BoardAt standsAt = BoardAt.OldVillage;

    void HomeStandsWhereItsPeopleAre()
    {
        var rising = NewHomeInPlay.Instance != null ? NewHomeInPlay.Instance.Rising : null;
        var at = BoardStands.Now(VillagePeople.Storm?.Invoke(), RuiningStorm.Since(Pace.Settings, GameClock.World), NewHomeKept.Lands != null, rising);
        if (Shared.Keeper) Asks.still = at == BoardAt.Nowhere;
        if (at == standsAt) return;
        standsAt = at;
        Gone(HomeSea.Home);
        if (at == BoardAt.Nowhere) return;
        if (at == BoardAt.OldVillage)
        {
            sea.MovesBack();
            StandsAtHome();
            return;
        }
        var plan = NewHomeInPlay.Instance.LaidVillage;
        var isle = new Vector3(EveningDoorPlace.Centre.x, 0f, EveningDoorPlace.Centre.y);
        TradeFrame board = VillageTrade.NewHomes(plan, HomePieceKind.AskBoard, isle), stall = VillageTrade.NewHomes(plan, HomePieceKind.Stall, isle);
        sea.MovesTo(new Vector2(board.at.x, board.at.z));
        Stand(new TradeStand(HomeSea.Home, stall, VillageTrade.Laid(plan, stall, TradePlaces.Trading, isle), board, VillageTrade.Laid(plan, board, TradePlaces.Giving, isle), pictures));
        Debug.Log("TRADE the board and the stall stand at the new home");
    }

    void OtherVillageStands()
    {
        HomeVillagePlan plan = null;
        var isle = Vector3.zero;
        bool there = NearIsleInWorld.Instance != null && NearIsleInWorld.Instance.Laid(out plan, out isle), stood = stands.ContainsKey(NearStall.Place);
        if (there == stood) return;
        if (stood)
        {
            Gone(NearStall.Place);
            return;
        }
        TradeFrame board = VillageTrade.Board(plan, isle), stall = VillageTrade.Stall(plan, isle);
        Stand(new TradeStand(NearStall.Place, stall, VillageTrade.Laid(plan, stall, TradePlaces.Trading, isle), board, VillageTrade.Laid(plan, board, TradePlaces.Giving, isle), pictures));
    }

    void Wets()
    {
        var things = LooseThings.Instance;
        var sky = SkyInScene.Handed;
        if (things == null || !sky.Here) return;
        foreach (var x in things.All)
        {
            if (x == null || !x.IsParcel || x.Wet) continue;
            var at = x.transform.position;
            var here = sky.WeatherAt(new Vector2(at.x, at.z));
            x.Wet = Parcels.RainWets(Mathf.Max(here.Rain, here.rainSheet), x.State == LooseState.Held, x.State == LooseState.Aboard && RaftSteps.On && Asks.raft.Has(RaftEarned.Shelter));
            if (x.Wet) Log("a parcel is rained on", 0);
        }
    }

    static Loose ParcelBy(LooseThings things, Vector3 at)
    {
        Loose nearest = null;
        float within = TalksFrom;
        foreach (var x in things.All)
            if (x != null && x.IsParcel && (x.transform.position - at).magnitude is var far && far < within) (nearest, within) = (x, far);
        return nearest;
    }

    void ParcelGoes(Ask ask, string deed, Vector3 at)
    {
        var (from, to) = ParcelKin.Of(Seed, ask);
        bool comes = deed is CrewWatched.Parcel or CrewWatched.ParcelWet;
        int person = comes ? to : from;
        var hands = VillageHands.Of(ParcelKin.VillageOf(comes ? ask.PaysAt : ask.giver));
        hands.ComesTo(person, deed);
        if (hands.Stands?.Invoke(person) is not { } stands) return;
        int nearest = Nearest(at, PaysWithin);
        if (nearest >= 0 && (stands - at).magnitude < TalksFrom) hands.SpeaksUp(person, nearest);
    }

    static int Nearest(Vector3 at, float within)
    {
        int nearest = -1;
        foreach (var c in new CrewWalked())
            if ((c.feet - at).magnitude is var far && far < within) (nearest, within) = (c.id, far);
        return nearest;
    }

    static float NearestOfTheCrew(Vector3 to)
    {
        float nearest = float.PositiveInfinity;
        foreach (var c in new CrewWalked()) nearest = Mathf.Min(nearest, new Vector2(c.feet.x - to.x, c.feet.z - to.z).magnitude);
        return nearest;
    }

    void Take(CrewAsks asks)
    {
        if (Asks != null && Asks != asks && Shared.Keeper) purses.Forget();
        CrewBook.Here.Asks = purses.Asks = asks;
        asks.givesTheRaft = RaftSteps.On;
        asks.eachToAnotherShore = true;
        if (ThreeHours.On) asks.shore.TaleWaits = () => KnownHere.From?.Invoke(World.HomeCentre) is { } waits && World.Distance(waits.at, waits.toward) < ThreeHours.HopKm * 1000f;
        asks.shore.Told = () => KnownHere.From?.Invoke(World.HomeCentre) is { } told ? sea.PlaceAt(told.toward) : NextShore.None;
        SentOut.Here.Sets(asks);
        if (RaftSteps.On) RaftMadeShown.Earn(asks.raft.Mask());
    }

    void Load(string saved)
    {
        KeptText.Asks.Loaded = null;
        var read = CrewBook.Here.Read(saved, Seed, sea, out var asks);
        Take(asks);
        landings.Opened();
        stillSince.Clear();
        heldNow.Clear();
        letGoAt.Clear();
        spokenTo.Clear();
        nextSpeaks = watchedUntil = 0.0;
        allFishKnown = false;
        Log($"loaded ({read})", 0);
    }

    void Told(string asks) => told = asks;

    void Follow()
    {
        if (!Shared.Keeper && CrewBook.Here.Read(told, Seed, sea, out var asks) == AsksSaved.Read.Read) Take(asks);
        told = null;
    }

    void Tell()
    {
        if (!Shared.Together || !Shared.Joined) return;
        AsksSaved.Into(Asks, written, true);
        if (!Same(written, text)) text = written.ToString();
        if (!(text != sent && GameClock.Reached(nextSend) || GameClock.Reached(nextResend))) return;
        nextSend = GameClock.Next(SendsEvery);
        nextResend = GameClock.Next(ResendsEvery);
        sent = text;
        Shared.Send.AsksText(text);
    }

    static bool Same(System.Text.StringBuilder a, string b)
    {
        if (a.Length != b.Length) return false;
        for (int k = 0; k < b.Length; k++)
            if (a[k] != b[k]) return false;
        return true;
    }

    void Log(string said, int coins, string by = "") => Debug.Log(string.Format(Inv, "TRADE {0}{1}{2}; {3} coins in all at {4:0.0} s of the world's clock", by.Length > 0 ? by + " " : "", said, coins != 0 ? $" ({coins:+0;-0})" : "", Asks.Coins, GameClock.World));

    void Lent(int coins)
    {
        if (Asks.Home.chest.MoveCoins(Asks.Purse(OwnRafts.MyKey), coins, "the Debug page")) Log("lent from the village's chest", coins, OwnRafts.MyKey);
    }

    bool OnAMat(Vector3 at)
    {
        foreach (var s in stands.Values)
            if (s.trading.Holds(s.stall.Local(at)) || s.board is { } b && s.giving.Holds(b.Local(at))) return true;
        return false;
    }

    static string KeyOf(int who)
    {
        if (who == Shared.Me) return OwnRafts.MyKey;
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.Who == who) return c.Key;
        return null;
    }

    void Asked(int who, string packed)
    {
        if (Shared.Keeper && Asks != null && KeyOf(who) is { } key && TradeDeed.Open(packed, out var deed)) DoHere(deed, who, key);
    }

    void DoHere(TradeDeed deed, int who, string key)
    {
        double now = GameClock.World;
        var things = LooseThings.Instance;
        if (!stands.TryGetValue(deed.place, out var stand) && deed.NeedsItsStall) return;
        var at = deed.act == TradeAct.Coins ? Asks.hoards.Pile(deed.count)?.at ?? transform.position : stand == null ? transform.position : deed.act == TradeAct.Token && stand.board is { } b ? b.Point(TradePlaces.Dish) : stand.stall.Point(TradePlaces.OfferAt(deed.what, stand.trading).coins);
        var parcel = deed.act == TradeAct.Token ? ParcelBy(things, at) : null;
        bool noneYet = Asks.jobs == 0;
        var did = TradeRound.Do(Asks, deed, key, now, parcel != null);
        if (!did.done) return;
        if (noneYet && Asks.jobs > 0) VillageHands.Home.TellTheShore(who);
        if (FirstHour.On && did.ask is { state: AskState.Taken } bound && bound.giver == HomeSea.Home && Asks.shore.OverTheWater(bound.steps[bound.steps.Count - 1].what)) VillageHands.Home.SetsOut(who);
        if (did.tookBack) things.Remove(parcel);
        if (did.inHand != null && TradeGoods.KindOf(did.inHand) is { } carried)
        {
            things.HandTo(who, deed.hand, carried, at);
            ParcelGoes(did.ask, CrewWatched.Sent, at);
        }
        if (did.ask is { state: AskState.Taken } sent && SendsOut.Is(sent)) VillageHands.Of(ParcelKin.VillageOf(deed.place)).SaysOfTheBoard(who, TalkKind.Sent, sent.sends);
        if (did.ask is { state: AskState.Failed }) ParcelGoes(did.ask, CrewWatched.ParcelLost, at);
        foreach (int id in did.gone) things.Remove(things.Find(id));
        if (did.handed != null && stand?.board is { } board && TradeGoods.KindOf(did.handed) is { } gift)
        {
            var lies = board.Point(TradePlaces.HandedAt(stand.giving));
            var turn = Quaternion.Euler(0f, board.turn + 70f, 0f);
            things.LieStill(things.MakeNew(gift, lies, turn), lies, turn);
        }
        if (deed.act == TradeAct.BuyFromPalm && did.bought != null && TradeGoods.KindOf(did.bought) is { } paid)
        {
            var beside = TradePlaces.BoughtAt(stand.trading);
            things.LieStill(things.MakeNew(paid, stand.stall.Point(beside), stand.stall.Way), stand.stall.Point(beside), stand.stall.Way);
        }
        else if (did.bought != null && TradeGoods.KindOf(did.bought) is { } kind) things.HandTo(who, deed.hand, kind, stand.stall.Point(TradePlaces.OfferAt(did.bought, stand.trading).thing));
        if (did.person >= 0) VillageHands.Home.Tell(did.person, who, did.coins > 0 ? TalkKind.Done : Asks.hands.Find(deed.what)?.state == AskState.Taken ? TalkKind.Taken : TalkKind.Refused);
        if (deed.act == TradeAct.Gift) VillageHands.Home.Tell(deed.count, who, TalkKind.Thanks);
        if (did.coins == 0 && deed.act != TradeAct.Lid) Sounds.Once("Peg: knock", at, 0.35f, 1.3f, 1.5f, 20f);
        Log(did.said, did.coins, key);
        Tell();
    }

    const float LidStays = 3f, LidWithin = 2.4f, HandedWithin = 0.8f, HandedFor = 2.5f, PaysWithin = 4f, TalksFrom = 6f;

    readonly List<TradeHands.On> prices = new();
    readonly HashSet<int> heldNow = new();
    readonly Dictionary<int, float> letGoAt = new();

    void AtTheBench(double now)
    {
        var bench = Asks.bench;
        if (bench.Laid == 0) return;
        if (bench.Step(now) is SlipPay.Answer.Cut or SlipPay.Answer.Settled or SlipPay.Answer.Refused)
        {
            Log("the wright's knife is through: " + CrewBook.Here.PiecesPaid + " pieces of the ship are paid for", 0);
            return;
        }
        if (bench.Bargained || SlipInPlay.Lies() is not { } slip || NearestOfTheCrew(slip.Bench) < BenchMindedWithin) return;
        bench.GiveBack();
        Log("the coins on the wright's bench go back to whose they were, for nobody is there", 0);
    }

    const float BenchMindedWithin = 90f, BenchRound = 0.4f;

    void LayTheHands(double now)
    {
        if (VillageHands.Home.Folk is not { } folk || Asks.hands.day >= Asks.day) return;
        if (Asks.hands.Lay(Asks.day, Errands.Of(folk, Asks.day, now, Asks.pace.DaySeconds, Asks.NotFromAHand(), p => Asks.hands.Of(p) is { state: not AskState.Offered }))) Log($"{Asks.hands.all.Count} jobs from people's hands", 0);
    }

    void Palms()
    {
        var hoards = Asks.hoards;
        hoards.open.Clear();
        foreach (var c in new CrewWalked())
            if (c.purse >= 0 && c.key is { } key) hoards.open.Add(key);
        for (int box = CrewHoards.Chest; box <= CrewHoards.Strongbox; box++)
        {
            var at = purses.BoxAt(box);
            if (at == null) continue;
            bool near = false;
            foreach (var c in new CrewWalked())
            {
                float off = (c.feet + Vector3.up * 0.4f - at.position).magnitude;
                near |= off < LidWithin;
                if (c.purse >= 0 && off < LidWithin * 0.6f) hoards.Lid(box, true);
            }
            if (near || !lonely.ContainsKey(box)) lonely[box] = GameClock.Time;
            else if (GameClock.Time - lonely[box] > LidStays) hoards.Lid(box, false);
        }
    }

    void LookAtTheHands(double now)
    {
        var things = LooseThings.Instance;
        if (things == null) return;
        SeeWhatIsLetGo(things);
        foreach (var job in Asks.hands.all)
        {
            if (job.state != AskState.Taken) continue;
            int person = HandAsks.PersonOf(job);
            var hand = VillageHands.Home.Stands?.Invoke(person);
            bool mat = purses.MatOf(person, out var on);
            for (int i = things.All.Count - 1; i >= 0 && job.state == AskState.Taken; i--)
            {
                var x = things.All[i];
                if (x == null || x.State != LooseState.Free || TradeGoods.HandedOf(x.Kind) is not { } good || !Asks.hands.Wants(person, good, now)) continue;
                var at = x.transform.position;
                bool handed = hand is { } h && JustLetGo(x) && new Vector2(at.x - h.x, at.z - h.z).magnitude < HandedWithin && at.y < h.y + 0.6f;
                if (!handed && !(mat && HoardPlaces.OnMat(on, at) && Still(x))) continue;
                if (!Asks.hands.Give(person, good, x.GotAt, now)) continue;
                things.Remove(x);
                Sounds.Once("Peg: knock", at, 0.3f, 0.8f, 1.5f, 20f);
                Log($"given to villager {person}: {good}", 0);
                int nearest = Nearest(hand ?? at, PaysWithin);
                if (nearest >= 0 && hand != null) VillageHands.Home.Tell(person, nearest, TalkKind.Yes);
            }
        }
    }

    bool chartUp;

    bool BehindTheChart()
    {
        if (!SentOut.On) return false;
        bool was = chartUp;
        chartUp = false;
        foreach (var (who, _) in SentOut.Here.Held) chartUp |= who == Shared.Me;
        return was || chartUp;
    }

    void LookAtTheCharts(double now)
    {
        foreach (var (who, feet) in SentOut.Here.Held)
            foreach (var (place, stand) in stands)
            {
                if (stand.board is not { } board) continue;
                foreach (var ask in SentOut.Here.Shows(Asks, place, new Vector2(feet.x - board.at.x, feet.z - board.at.z).magnitude, now))
                {
                    Sounds.Once("Peg: knock", board.Point(TradePlaces.Dish), 0.35f, 1.1f, 1.5f, 20f);
                    Log($"the chart held up does {ask}", 0, KeyOf(who) ?? "");
                    VillageHands.Of(ParcelKin.VillageOf(place)).SaysOfTheBoard(who, TalkKind.Answered, ask.sends);
                }
            }
    }

    void SeeWhatIsLetGo(LooseThings things)
    {
        foreach (var x in things.All)
        {
            if (x == null) continue;
            if (x.State == LooseState.Held) heldNow.Add(x.Id);
            else if (heldNow.Remove(x.Id)) letGoAt[x.Id] = GameClock.Time;
        }
    }

    bool JustLetGo(Loose x) => letGoAt.TryGetValue(x.Id, out float at) && GameClock.Time - at < HandedFor;

    void LookAtTheMats(double now)
    {
        var things = LooseThings.Instance;
        if (things == null) return;
        foreach (var (place, stand) in stands)
        {
            var stall = place == NearStall.Place ? Asks.OpenNear() : Asks.stalls[place];
            var gone = new List<int>();
            foreach (var laid in stall.Mat.Things)
            {
                var x = things.Find(laid.Key);
                if (x == null || x.State != LooseState.Free || !stand.trading.Holds(stand.stall.Local(x.transform.position))) gone.Add(laid.Key);
            }
            foreach (int id in gone) stall.Mat.TakeBack(id);
            for (int i = things.All.Count - 1; i >= 0; i--)
            {
                var x = things.All[i];
                if (x == null || TradeGoods.GoodOf(x.Kind) is not { } good) continue;
                bool giving = stand.board is { } b && stand.giving.Holds(b.Local(x.transform.position)), trading = !giving && stand.trading.Holds(stand.stall.Local(x.transform.position));
                if (!giving && !trading) continue;
                Keep(things, x, good, giving ? stand.board.Value : stand.stall, giving ? stand.giving : stand.trading);
                if (!Still(x)) continue;
                if (trading && !stall.Mat.Has(x.Id))
                {
                    stall.Mat.Lay(x.Id, good, x.GotAt);
                    Laid(place, stand, x, now);
                }
                if (!giving || !Given(Asks.AsksOf(place), x, good, now)) continue;
                things.Remove(x);
                Sounds.Once("Peg: knock", x.transform.position, 0.3f, 0.8f, 1.5f, 20f);
                Log($"given: {good}", 0);
            }
        }
        FishAndRaft(things);
    }

    bool Given(VillageAsks village, Loose x, string good, double now)
    {
        var at = x.transform.position;
        var comes = x.IsParcel ? village.ParcelComing(now) : null;
        if (village.Wants(good, now) && village.Give(good, x.GotAt, now, at, x.transform.eulerAngles.y))
        {
            if (comes != null) ParcelGoes(comes, x.Wet ? CrewWatched.ParcelWet : CrewWatched.Parcel, at);
            return true;
        }
        return x.IsParcel && village.ParcelSent is { } sent && Asks.GiveUp(sent);
    }

    static void Keep(LooseThings things, Loose x, string good, TradeFrame frame, TradeMat mat)
    {
        if (x.State != LooseState.Free || !x.Moved) return;
        var at = frame.Local(x.transform.position);
        float rests = mat.middle.y + mat.Up(at.x, at.z) + TradeThings.RestsAt(good);
        if (at.y > rests + CaughtUnder) return;
        at.y = rests;
        things.LieStill(x, frame.Point(at), TradeThings.Lies(good, x.transform.eulerAngles.y));
    }

    bool Still(Loose x)
    {
        if (x.State != LooseState.Free || !x.Body.isKinematic && x.Body.linearVelocity.sqrMagnitude > Haul.StillBelow * Haul.StillBelow)
        {
            stillSince.Remove(x.Id);
            return false;
        }
        if (stillSince.TryGetValue(x.Id, out float since)) return GameClock.Time - since >= StillFor;
        stillSince[x.Id] = GameClock.Time;
        return false;
    }

    void Laid(int place, TradeStand stand, Loose x, double now)
    {
        watched = x.transform.position;
        watchedUntil = now + KeeperWatches;
        int nearest = Nearest(x.transform.position, PaysWithin);
        Log($"laid on the mat at place {place}: {TradeGoods.GoodOf(x.Kind)}", 0);
        watchedBy = place == HomeSea.Home ? LiveVillage.HomeNumber : LiveVillage.NearNumber;
        if (place is not (HomeSea.Home or NearStall.Place) || nearest < 0 || KeyOf(nearest) is not { } key || now < nextSpeaks || !spokenTo.Add($"{Asks.day} {place} {key}")) return;
        nextSpeaks = now + SpeaksEvery;
        VillageHands.Of(watchedBy).SpeaksUp(KeeperOf(watchedBy), nearest);
    }

    static int KeeperOf(int village) => village == LiveVillage.NearNumber ? NearVillageFolk.Maru : HomeCast.Viri;

    Vector3? Watches(LiveVillage people, int person)
    {
        if (people.Folk == null || people.Number != watchedBy || person != KeeperOf(watchedBy) || watched is not { } at) return null;
        return GameClock.World < watchedUntil ? at : null;
    }

    CrewSeen Knows(CrewSeen seen)
    {
        if (Asks == null) return seen;
        seen.soldAFish |= Asks.stall.trades.ContainsKey(HomeStall.Sold(AskPlaces.FishGood));
        seen.landedNear |= Asks.raft.Landings(AskPlaces.Near) > 0;
        seen.soldAtTheNear |= Asks.stalls.TryGetValue(NearStall.Place, out var near) && near is NearCounter { TookCoconuts: true };
        seen.broughtResin |= Asks.PaidToday(AskPlaces.ResinGood);
        seen.broughtFlax |= Asks.PaidToday(AskPlaces.FlaxGood);
        seen.hut |= RaftSteps.On && Asks.raft.Has(RaftEarned.Shelter);
        seen.lamp |= RaftSteps.On && Asks.raft.Has(RaftEarned.Lamp);
        seen.lampFound |= RaftSteps.On && Asks.raft.lampFound;
        return seen;
    }

    void FishAndRaft(LooseThings things)
    {
        for (int i = things.All.Count - 1; i >= 0; i--)
        {
            var x = things.All[i];
            if (x == null) continue;
            if (x.IsFish && fishKnown.Add(x.Id) && allFishKnown && x.State != LooseState.Held && Asks.raft.FishLanded()) Earned("the line of drying fish");
            if (!x.IsRaftStep || x.State != LooseState.Aboard || x.On is not Boat boat || !RaftMadeShown.IsDressed(boat)) continue;
            if (x.IsLamp && Asks.raft.Has(RaftEarned.Lamp)) continue;
            string good = TradeGoods.GoodOf(x.Kind) ?? TradeGoods.StepOf(x.Kind);
            things.Remove(x);
            if (x.IsLamp ? Asks.raft.HangTheFound() : Asks.raft.Fit(RaftEarned.StepOf(good))) Earned(good);
        }
        allFishKnown = true;
    }

    void FitByHand(int step)
    {
        if (Asks.raft.Fit(step)) Earned(step == RaftEarned.Rack ? RaftEarned.RackGood : RaftEarned.ShelterGood);
    }

    void Earned(string what)
    {
        RaftMadeShown.Earn(Asks.raft.Mask());
        Sounds.Once("Peg: knock", Camera.main != null ? Camera.main.transform.position : null, 0.6f, 0.8f, 2f, 30f);
        Log($"the raft has {what}", 0);
    }

    void Crew(double now)
    {
        foreach (var c in new CrewWalked()) Asks.shore.Been(sea.PlaceAt(World.Of(new Vector2(c.feet.x, c.feet.z))));
        if (!RaftSteps.On) return;
        var sky = SkyInScene.Handed;
        foreach (var c in new CrewWalked())
        {
            var feet = c.feet;
            int place = 0;
            float hour = sky.Here ? sky.HourAt(now, new Vector2(feet.x, feet.z)) : 12f;
            if (stands.TryGetValue(HomeSea.Home, out var home) && (feet - home.stall.at).magnitude < PeopledWithin && Asks.raft.AtHome(RaftLamp.LitAt(hour))) Earned("a lamp of home's");
            foreach (var s in stands)
                if (s.Key != HomeSea.Home && (feet - s.Value.stall.at).magnitude < PeopledWithin) place = s.Key;
            if (!landings.Lands(c.id, place, now)) continue;
            if (Asks.raft.Landed(place, RaftLamp.LitAt(hour))) Earned("something from the people there");
        }
    }

    void WashedUp(int who, Vector3 cameTo)
    {
        if (!Shared.Keeper || Asks == null || KeyOf(who) is not { } key || Asks.Purse(key).coins == 0) return;
        var xz = new Vector2(cameTo.x, cameTo.z);
        var plan = Strewn.On(Seed, xz);
        var at = new List<Vector3>();
        if (plan != null)
        {
            var lying = new List<Vector2>();
            foreach (var x in LooseThings.Instance.All)
                if (x != null && (x.transform.position - cameTo).sqrMagnitude < 3600f) lying.Add(new Vector2(x.transform.position.x, x.transform.position.z));
            foreach (var p in Strewn.Places(plan, xz, Seed, CrewHoards.MostPiles, lying)) at.Add(p.at);
        }
        if (at.Count == 0) at.Add(cameTo);
        int fell = 0;
        foreach (var pile in Asks.hoards.WashedUp(key, at)) fell += pile.hoard.coins;
        Log($"washed up, half the purse in {Asks.hoards.piles.Count} heaps on the beach", -fell, key);
        Tell();
    }

    TradeFrame gullsStall;
    System.Func<(int thing, Vector3 at)> gullChooses;

    (int thing, Vector3 at) GullChooses()
    {
        var things = LooseThings.Instance;
        foreach (var laid in Asks.stall.Mat.Things)
        {
            if (laid.Value.good != AskPlaces.FishGood || things.Find(laid.Key) is not { } x) continue;
            bool minded = false;
            foreach (var c in new CrewWalked()) minded |= (c.feet - x.transform.position).magnitude < GullTax.Shoos;
            if (!minded) return (laid.Key, x.transform.position);
        }
        return (-1, gullsStall.Point(TradePlaces.GullPerch));
    }

    void TheGull(double now)
    {
        if (!stands.TryGetValue(HomeSea.Home, out var stand)) return;
        var sky = SkyInScene.Handed;
        var things = LooseThings.Instance;
        if (!sky.Here || things == null) return;
        float hour = sky.HourAt(now, village.site.middle);
        int day = (int)System.Math.Floor(Pace.Settings.ClockDays(now, sky.NightShift));
        gull.Step(Seed, day, hour, (float)(Pace.Settings.DaySeconds / 24.0), now, (gullsStall = stand.stall), transform, gullChooses ??= GullChooses);
        if (!gull.Takes || gull.Decided) return;
        bool took = gull.Thing >= 0 ? things.Find(gull.Thing) is { State: LooseState.Free } : Asks.Home.Stock(AskPlaces.FishGood) > 0;
        gull.Has(took);
        if (!Shared.Keeper || Asks.gullDay == day) return;
        Asks.gullDay = day;
        if (!took) return;
        if (gull.Thing >= 0)
        {
            things.Remove(things.Find(gull.Thing));
            Asks.stall.TakeBack(gull.Thing);
        }
        else Asks.Home.chest.Take(AskPlaces.FishGood, 1);
        Log(gull.Thing >= 0 ? "the gull took a fish off the mat" : "the gull took one of the stall's fish", 0);
    }

    void Show(double now)
    {
        var cam = Camera.main;
        if (cam == null) return;
        hands.all.Clear();
        prices.Clear();
        foreach (var (place, stand) in stands)
        {
            bool near = (stand.stall.at - cam.transform.position).magnitude < ShownTo;
            if (stand.root.gameObject.activeSelf != near) stand.root.gameObject.SetActive(near);
            if (!near || !Asks.stalls.TryGetValue(place, out var stall)) continue;
            Show(place, stand, stall, now);
        }
        Piles(cam.transform.position);
        if (SlipInPlay.Bench(Asks) is not { } bench || (bench - cam.transform.position).magnitude > PaysWithin) return;
        hands.all.Add(new TradeHands.On(bench, BenchRound, new TradeDeed(TradeAct.Bench, 0, "", 0, 0, 0, 0)));
        if (purses.Hand >= 0) prices.Add(new TradeHands.On(bench, BenchRound, new TradeDeed(TradeAct.BenchFromPalm, 0, "", 0, 0, 0, 0)));
    }

    void Show(int place, TradeStand stand, IStall stall, double now)
    {
        var key = new System.Text.StringBuilder();
        var offers = stall.ForSale();
        int flax = stall.Mat.Lying(AskPlaces.FlaxGood, now).Count;
        foreach (var o in offers)
        {
            key.Append(o.good).Append(o.coins).Append(o.withCount > 0 ? Mathf.Min(flax, o.withCount) : 0).Append(';');
            var (thing, _, coins) = TradePlaces.OfferAt(o.good, stand.trading);
            var buy = TradeDeed.Of(TradeAct.Buy, place, o, 0);
            hands.all.Add(new TradeHands.On(stand.stall.Point(thing), o.good == HomeStall.Sail ? 0.3f : 0.2f, buy));
            hands.all.Add(new TradeHands.On(stand.stall.Point(coins), 0.12f, buy));
            if (purses.Hand >= 0) prices.Add(new TradeHands.On(stand.stall.Point(coins), 0.2f, TradeDeed.Of(TradeAct.BuyFromPalm, place, o, 0)));
        }
        var things = LooseThings.Instance;
        var answers = new List<(int coins, Vector3 at)>();
        foreach (var a in stall.Answers(now))
        {
            var lying = new List<Vector3>();
            foreach (int id in stall.Mat.Lying(a.good, now))
                if (things != null && things.Find(id) is { } x) lying.Add(stand.stall.Local(x.transform.position));
            if (lying.Count == 0) continue;
            var at = TradePlaces.AnswerAt(stand.trading, lying);
            answers.Add((a.coins, at));
            key.AppendFormat(Inv, "a{0}@{1:0.00},{2:0.00};", a.coins, at.x, at.z);
            hands.all.Add(new TradeHands.On(stand.stall.Point(at), 0.16f, TradeDeed.Of(TradeAct.Sell, place, a, 0)));
        }
        List<AskToken> tokens = null;
        int done = 0;
        if (stand.board is { } board)
        {
            var village = Asks.AsksOf(place);
            var hanging = village != null ? village.Hanging() : new List<Ask>();
            tokens = hanging.ConvertAll(a => Asks.Token(a, now));
            for (int k = 0; k < hanging.Count && k < TradePlaces.Pegs; k++)
            {
                var a = hanging[k];
                if (a.state == AskState.Done) done += a.reward.coins;
                key.AppendFormat(Inv, "t{0},{1},{2},{3},{4:0.0};", a.id, (int)a.state, tokens[k].given, Asks.TakerOf(a) + tokens[k].PlaceDrawn, tokens[k].timeLeft * 20f);
                hands.all.Add(new TradeHands.On(board.Point(TradePlaces.TokenMiddle(k)), TradePlaces.ReachesToken, new TradeDeed(TradeAct.Token, place, a.id, 0, 0, 0, 0)));
            }
            key.Append("d").Append(done).Append("g").Append(village != null ? village.given.Count : 0);
        }
        string now_ = key.ToString();
        if (!stand.Changes(now_)) return;
        var given = new List<(string, Vector3, float)>();
        List<(AskToken, string)> hung = null;
        if (stand.board != null)
        {
            hung = tokens.ConvertAll(t => (t, Asks.Find(t.ask) is { } a && Asks.TakerOf(a) is { } taker ? TradeGoods.RibbonOf(DyeOf(taker)) : null));
            if (Asks.AsksOf(place) is { } here)
                foreach (var g in here.given) given.Add((g.good, g.at, g.yaw));
        }
        var (stall_, mat, up, paid) = (stand.stall, stand.trading, stand.board, done);
        stand.Show(now_, () => TradeShapes.Things(stall_, offers, flax, mat, answers, up, hung, paid, given));
    }

    static int DyeOf(string key)
    {
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.Key == key) return c.Look;
        return key == OwnRafts.MyKey ? 0 : key.Length;
    }

    void Piles(Vector3 eye)
    {
        var key = new System.Text.StringBuilder();
        foreach (var p in Asks.hoards.piles)
        {
            if (p.Sunk) continue;
            hands.all.Add(new TradeHands.On(p.at, PileRound, new TradeDeed(TradeAct.Coins, 0, "", p.number, 0, 0, 0)));
            key.Append(p.number).Append(',').Append(p.hoard.coins).Append(';');
        }
        string now = key.ToString();
        if (now == pilesShown) return;
        pilesShown = now;
        var heaps = new List<(int, int, Vector3)>();
        foreach (var p in Asks.hoards.piles)
            if (!p.Sunk) heaps.Add((p.number, p.hoard.coins, p.at));
        pilesCome.Ask(() => TradeShapes.Heaps(heaps));
    }
}
