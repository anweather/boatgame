using System.Collections.Generic;
using UnityEngine;

// The purses, the open palms, the crew's two chests and what the village's people hold out, as one machine sees them (#1563, #1567), all drawn from the asks' one text and each player's own body, after the bodies are laid: a bag at every hip that has coins, fuller by steps, swinging and heard at a run; the coins of a purse that is out lying in the palm that holds it; a chest at home and the strongbox aboard with their lids up or down; a token or a villager's pay in their hand; the small mat of whoever waits for something. This player's own hand brings the purse out (OpenHand) and, let go, says what it was over. Coins that change place are heard where they went, by how many. Nothing here decides anything: a deed goes to the host.
[DefaultExecutionOrder(300)]
public sealed class HandsAndPurses : MonoBehaviour
{
    public const float SeenTo = 30f, HipRound = 0.17f, PalmRound = 0.13f, LidRound = 0.3f, PersonRound = 0.26f, PersonWithin = 1.9f, RunsFrom = 2.6f, StepsEvery = 0.36f;

    static readonly KitComing.Pictures oneAPicture = new();

    sealed class Drawn
    {
        public string key;
        public Transform at;
        int count;
        string id;

        public bool Is(bool there, int count, string id = null)
        {
            if (there ? key != null && count == this.count && id == this.id : key == null) return true;
            (this.count, this.id) = (count, id);
            return false;
        }

        public void Be(string wanted, Transform under, System.Action<KitRecipe> make)
        {
            if (wanted == key) return;
            if (wanted != null && !oneAPicture.Turn(GameClock.Frame))
            {
                (count, id) = (int.MinValue, null);
                return;
            }
            Gone();
            key = wanted;
            if (wanted == null) return;
            using (Cost.Of("HandsAndPurses.Make")) at = KitDrawn.Draw(under, wanted, TradeShapes.One(wanted, make), false);
        }

        public void Gone()
        {
            if (at != null) TradeStand.Dropped(at);
            at = null;
            key = null;
        }
    }

    sealed class Someone
    {
        public readonly Drawn bag = new(), palm = new();
        public Vector3 was;
        public float pace, nextStep, swing;
        public int coins = -1;
        public bool seen;
    }

    sealed class Box
    {
        public readonly Drawn shut = new();
        public Transform root;
        public int coins = -1;
        public bool up;
    }

    public CrewAsks Asks;
    public readonly List<TradeHands.On> all = new(), over = new();
    readonly OpenHand open = new();
    readonly Dictionary<string, Someone> crew = new();
    readonly SortedDictionary<int, Drawn> held = new(), mats = new();
    System.Threading.Tasks.Task<TradeFrame[]> matAt;
    readonly Box[] boxes = { null, new(), new() };
    readonly List<string> left = new();
    readonly List<int> put = new();
    readonly bool[] down = new bool[2], free = new bool[2];
    bool pointed;
    HomeVillagePlan plan;

    public bool AtHip { get; private set; }

    public int Hand => open.Hand;

    public static Vector3 HipOf(Vector3 hips, Quaternion facing, bool own) => hips + facing * (own ? PurseThings.OwnAtHip : PurseThings.AtHip);

    static bool Body(int who, bool own, int hand, out Vector3 hips, out Quaternion facing, out Vector3 palm, out Vector3 up)
    {
        palm = up = Vector3.zero;
        if (own)
        {
            var me = LandCrew.Mine;
            hips = Vector3.zero;
            facing = Quaternion.identity;
            if (me == null || !me.Hips(out hips, out facing)) return false;
            if (hand >= 0) palm = me.Palm(hand, out up);
            return true;
        }
        foreach (var c in Crews.Shared)
        {
            if (!Crews.Alive(c) || c.Who != who) continue;
            if (hand >= 0) palm = c.Palm(hand, out up);
            return c.Hips(out hips, out facing);
        }
        (hips, facing) = (Vector3.zero, Quaternion.identity);
        return false;
    }

    public void Stands(HomeVillagePlan home) => plan = home;

    public float OffOf(Transform eye, float reach)
    {
        if (open.Hand >= 0 || !HipAt(out var hip)) return float.PositiveInfinity;
        return LooseThings.Toward(eye, hip, hip + Vector3.down * PurseThings.BagLong, reach, out _, out float off) && off < HipRound ? 0f : float.PositiveInfinity;
    }

    bool HipAt(out Vector3 hip)
    {
        hip = Vector3.zero;
        var me = LandCrew.Mine;
        if (Asks == null || me == null || Asks.Purse(OwnRafts.MyKey).coins == 0 || !me.Hips(out var hips, out var facing)) return false;
        hip = HipOf(hips, facing, true);
        return true;
    }

    public bool Step(IReadOnlyList<TradeHands.On> prices, out TradeDeed deed)
    {
        deed = default;
        var me = LandCrew.Mine;
        var cam = Camera.main;
        var things = LooseThings.Instance;
        if (me == null || cam == null || things == null || Asks == null) return false;
        if (pointed)
        {
            me.LooseAt = null;
            me.LoosePuts = false;
        }
        pointed = false;
        for (int h = 0; h < 2; h++)
        {
            down[h] = me.Down(h);
            free[h] = things.InHand(h) == null && !me.Holds(h) && !me.Laden[h];
        }
        bool able = !MenuRows.Open && me.Carrying == 0 && !me.Hanging && !me.Diving && !me.Swimming && !me.Digging && me.Hips(out _, out _);
        var eye = cam.transform;
        AtHip = able && open.Hand < 0 && (free[0] || free[1]) && float.IsFinite(OffOf(eye, me.ArmsReach + TradeHands.Reach));
        var did = open.Step(GameClock.Time, AtHip, able, down, free);
        me.PurseHand = open.Hand;
        me.PurseReach = AtHip || open.Reaching >= 0;
        if (did == OpenHand.Did.CameOut) Sounds.Once("Purse: out", me.transform.position + Vector3.up, 0.4f, 1f, 1f, 10f);
        if (AtHip && HipAt(out var hip))
        {
            if (open.Reaching >= 0 && down[open.Reaching] && me.Closed(open.Reaching)) me.Touch(me.transform, me.transform.InverseTransformPoint(hip), OpenHand.HoldsFor * 1.6f);
            me.LooseAt = hip + Vector3.down * PurseThings.BagLong * 0.5f;
            pointed = true;
        }
        if (open.Hand < 0 && did != OpenHand.Did.LetGo) return false;
        for (int k = 0; k < prices.Count; k++) over.Add(prices[k]);
        int on = TradeHands.Best(over, eye, me.ArmsReach + TradeHands.Reach, out _);
        if (on < 0) return false;
        if (did == OpenHand.Did.LetGo)
        {
            deed = over[on].deed;
            return true;
        }
        me.LooseAt = over[on].at;
        me.LoosePuts = pointed = true;
        return false;
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("HandsAndPurses.LateUpdate");
        var cam = Camera.main;
        if (Asks == null || cam == null) return;
        var eye = cam.transform.position;
        all.Clear();
        over.Clear();
        People(eye);
        Boxes(eye);
        Villagers(eye);
    }

    void People(Vector3 eye)
    {
        foreach (var s in crew.Values) s.seen = false;
        foreach (var one in new CrewWalked())
        {
            var (who, key, own, feet, hand) = (one.id, one.key, one.own, one.feet, one.purse);
            if (key == null) continue;
            if (!crew.TryGetValue(key, out var s)) crew[key] = s = new Someone { was = feet };
            s.seen = true;
            int coins = Asks.purses.TryGetValue(key, out var purse) ? purse.coins : 0;
            bool near = (feet - eye).sqrMagnitude < SeenTo * SeenTo;
            Vector3 hips = feet + Vector3.up, palm = default, up = default;
            var facing = Quaternion.identity;
            bool body = near && Body(who, own, hand, out hips, out facing, out palm, out up);
            if (s.coins >= 0 && coins != s.coins && near) Heard(Mathf.Abs(coins - s.coins), body && hand >= 0 ? palm : hips);
            s.coins = coins;
            float dt = GameClock.Step;
            if (dt > 0f) s.pace = Mathf.Lerp(s.pace, Mathf.Min((feet - s.was).magnitude / dt, 8f), 1f - Mathf.Exp(-dt / 0.2f));
            s.was = feet;
            int fill = body && hand < 0 ? PurseThings.Fill(coins) : 0;
            if (!s.bag.Is(fill > 0, fill)) Bag(s.bag, fill);
            if (s.bag.at != null)
            {
                s.swing = Mathf.Sin(GameClock.Time * Mathf.PI / StepsEvery) * Mathf.Clamp01(s.pace / RunsFrom) * 14f;
                s.bag.at.SetPositionAndRotation(HipOf(hips, facing, own), facing * Quaternion.Euler(s.swing, 40f, s.swing * 0.4f));
                if (coins > 1 && s.pace >= RunsFrom && GameClock.Reached(s.nextStep))
                {
                    s.nextStep = GameClock.Next(StepsEvery);
                    Sounds.Once("Purse: at a run", hips, 0.12f + 0.05f * fill, 1.12f - 0.05f * fill, 1f, 9f);
                }
            }
            bool shows = body && hand >= 0;
            if (!s.palm.Is(shows, coins)) Palm(s.palm, shows, coins);
            if (!shows || s.palm.at == null) continue;
            s.palm.at.SetPositionAndRotation(palm + up * PurseThings.OverPalm, Quaternion.LookRotation(OpenPalm.Fingers(hand, facing, up), up));
            if (!own && coins > 0) all.Add(new TradeHands.On(palm, PalmRound, new TradeDeed(TradeAct.FromPalm, 0, key, 0, 0, 0, 0)));
        }
        left.Clear();
        foreach (var s in crew)
            if (!s.Value.seen) left.Add(s.Key);
        foreach (string key in left)
        {
            crew[key].bag.Gone();
            crew[key].palm.Gone();
            crew.Remove(key);
        }
    }

    void Bag(Drawn bag, int fill) => bag.Be(fill > 0 ? "purse " + fill : null, transform, r => PurseThings.Purse(r, fill));

    void Palm(Drawn palm, bool shows, int coins) => palm.Be(shows ? "palm " + coins : null, transform, r => PurseThings.Palm(r, coins));

    static void Lid(Box b, int coins, bool up, bool ships) =>
        b.shut.Be(up ? "chest up " + coins : "chest shut", b.root, r => PurseThings.Chest(r, coins, up, ships ? CityLooks.DarkWood : CityLooks.WornPlank, ships ? RigShapes.Iron : CityLooks.Drift));

    void InHand(Drawn d, Ask job, bool pays) => d.Be(pays ? "pay " + job.reward.coins : "token " + job.id, transform, r =>
    {
        if (pays) PurseThings.Palm(r, job.reward.coins);
        else TradeThings.InAPalm(r, new AskToken(job, GameClock.World));
    });

    void Mat(Drawn d, int person, TradeFrame mat) => d.Be("their mat " + person, transform, r => TradeThings.Mat(r, new TradeMat(Vector3.up * 0.01f, HoardPlaces.MatWide, HoardPlaces.MatDeep, (x, z) =>
    {
        var p = mat.Point(new Vector3(x, 0f, z));
        return plan.Ground(new Vector2(p.x, p.z)) - mat.at.y;
    }), CityLooks.Pandanus, CityLooks.Madder, person));

    static void Heard(int coins, Vector3 at)
    {
        if (coins > 12) Sounds.Once("Coins: poured", at, 0.5f, 1f, 1.2f, 18f);
        else HeardHere.Play(new HeardThing { name = HeardHere.InThePalm(coins), at = at, loud = 1f, pitch = 1f }, Camera.main != null ? Camera.main.transform.position : at);
    }

    public Transform BoxAt(int box) => boxes[box].root;

    void Boxes(Vector3 eye)
    {
        var ship = OwnRafts.TheShip;
        if (plan != null && boxes[CrewHoards.Chest].root == null)
        {
            var at = HoardPlaces.Chest(plan);
            Stand(CrewHoards.Chest, "The crew's chest", transform, at.at, at.Way);
        }
        var strong = boxes[CrewHoards.Strongbox];
        if (ship != null && strong.root == null) Stand(CrewHoards.Strongbox, "The ship's strongbox", ship.transform, ship.transform.TransformPoint(StrongboxAboard.At(PurseThings.ChestWide, PurseThings.ChestDeep, PurseThings.ChestHigh)), ship.transform.rotation * Quaternion.Euler(0f, StrongboxAboard.Turn, 0f));
        for (int k = CrewHoards.Chest; k <= CrewHoards.Strongbox; k++)
        {
            var b = boxes[k];
            if (b.root == null) continue;
            bool near = (b.root.position - eye).sqrMagnitude < SeenTo * SeenTo;
            if (b.root.gameObject.activeSelf != near) b.root.gameObject.SetActive(near);
            int coins = Asks.hoards.Box(k).coins;
            bool up = Asks.hoards.IsUp(k), was = b.up;
            if (near && b.coins >= 0 && up != was) Sounds.Once(up ? "Chest: lid up" : "Chest: lid down", b.root.position, 0.6f, 1f, 1.5f, 20f);
            (b.coins, b.up) = (coins, up);
            if (!near) continue;
            bool ships = k == CrewHoards.Strongbox;
            if (!b.shut.Is(true, up ? coins : -1)) Lid(b, coins, up, ships);
            var top = b.root.TransformPoint(up ? PurseThings.CoinsAt : new Vector3(0f, PurseThings.ChestHigh, 0f));
            all.Add(new TradeHands.On(top, LidRound, new TradeDeed(up ? TradeAct.Fill : TradeAct.Lid, k, "", 0, 0, 0, 0), true));
            if (up) over.Add(new TradeHands.On(top, LidRound, new TradeDeed(TradeAct.Pour, k, "", 0, 0, 0, 0)));
        }
    }

    void Stand(int box, string name, Transform under, Vector3 at, Quaternion turn)
    {
        var root = new GameObject(name).transform;
        root.SetParent(under, true);
        root.SetPositionAndRotation(at, turn);
        if (box == CrewHoards.Chest)
        {
            var solid = root.gameObject.AddComponent<BoxCollider>();
            solid.center = new Vector3(0f, PurseThings.ChestHigh * 0.5f, 0f);
            solid.size = new Vector3(PurseThings.ChestWide, PurseThings.ChestHigh, PurseThings.ChestDeep);
        }
        boxes[box].root = root;
        boxes[box].shut.key = null;
    }

    public bool MatOf(int person, out TradeFrame mat)
    {
        mat = default;
        var folk = VillageHands.Home.Folk;
        if (plan == null || folk == null || person < 0 || person >= folk.people.Count) return false;
        matAt ??= MatsOf(folk);
        int home = folk.town.homes.IndexOf(folk.people[person].home);
        if (home < 0 || !matAt.IsCompletedSuccessfully || home >= matAt.Result.Length) return false;
        mat = matAt.Result[home];
        return true;
    }

    System.Threading.Tasks.Task<TradeFrame[]> MatsOf(Folk folk) => LowWork.Run(() => HoardPlaces.Mats(plan, folk.town));

    void Villagers(Vector3 eye)
    {
        put.Clear();
        foreach (var (person, palm) in VillageHands.Home.Out)
        {
            var job = Asks.hands.Of(person);
            if (job == null || palm.pays != (job.state == AskState.Done) || job.state == AskState.Taken) continue;
            if (!held.TryGetValue(person, out var d)) held[person] = d = new Drawn();
            put.Add(person);
            if (!d.Is(true, palm.pays ? job.reward.coins : -1, palm.pays ? null : job.id)) InHand(d, job, palm.pays);
            var ahead = Vector3.ProjectOnPlane(palm.ahead, palm.up).normalized;
            if (d.at != null) d.at.SetPositionAndRotation(palm.at + palm.up * PurseThings.OverPalm, Quaternion.LookRotation(ahead, palm.up));
            all.Add(new TradeHands.On(palm.at, PalmRound, new TradeDeed(TradeAct.Hand, 0, job.id, 0, 0, 0, 0)));
        }
        foreach (var d in held)
            if (!put.Contains(d.Key)) d.Value.Gone();
        put.Clear();
        foreach (var job in Asks.hands.all)
        {
            int person = HandAsks.PersonOf(job);
            if (job.state != AskState.Taken || !MatOf(person, out var mat) || (mat.at - eye).sqrMagnitude > SeenTo * SeenTo) continue;
            if (!mats.TryGetValue(person, out var d)) mats[person] = d = new Drawn();
            put.Add(person);
            if (!d.Is(true, person)) Mat(d, person, mat);
            if (d.at != null) d.at.SetPositionAndRotation(mat.at, mat.Way);
        }
        foreach (var d in mats)
            if (!put.Contains(d.Key)) d.Value.Gone();
        if (open.Hand < 0 || VillageHands.Home.Stands == null || VillageHands.Home.Folk == null) return;
        for (int person = 0; person < VillageHands.Home.Folk.people.Count; person++)
            if (VillageHands.Home.Stands(person) is { } at && (at - eye).magnitude < PersonWithin) over.Add(new TradeHands.On(at, PersonRound, new TradeDeed(TradeAct.Gift, 0, "", person, 0, 0, 0)));
    }

    public void Forget()
    {
        foreach (var s in crew.Values) s.coins = -1;
        foreach (var b in boxes)
            if (b != null) b.coins = -1;
    }

    void OnDestroy()
    {
        if (boxes[CrewHoards.Strongbox].root != null) Destroy(boxes[CrewHoards.Strongbox].root.gameObject);
        if (LandCrew.Mine is { } me) (me.PurseHand, me.PurseReach) = (-1, false);
    }
}
