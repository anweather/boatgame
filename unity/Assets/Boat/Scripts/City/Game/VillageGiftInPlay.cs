using UnityEngine;

// The village's gift in play (#1655, VillageGift, behind VillageGiftSwitch): the machine that keeps the world asks the crew's book once a second whether the village gives this evening (CrewAsks.VillageGives); while a cloth lies there every machine draws it on the made village's board (GiftCloth), and whoever closes an empty hand on it has its coins in their purse, by the keeper's hand alone, so that two who close at once are paid once. It hands the talk the gift's number for whoever the crew meets on any shore, for such news gets about, and the one nobody by the fire has yet said why of (KnownHere). The book is the crew's one (CrewBook): the save and the friends have the gift with it. The Debug page brings the cloth on, and has the wright begin a piece on the crew's word and be paid what she is owed, until her own bench does (#1655).
public sealed class VillageGiftInPlay : MonoBehaviour
{
    public const int GiftRows = 216;
    public const float LooksEvery = 1f;

    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    static VillageGiftInPlay instance;

    float next;
    Transform cloth;
    int drawn;
    bool pointed, wasClosed;

    static CrewAsks Asks => CrewBook.Here.Reads ? CrewBook.Here.Asks : null;

    static VillageGift Gift => Asks?.gift;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!VillageGiftSwitch.On || instance != null) return;
        var go = new GameObject("The village's gift");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<VillageGiftInPlay>();
        MenuRows.Place(GiftRows, true, add =>
        {
            if (!Shared.Keeper || Asks is not { yard: not null } asks) return;
            if (!asks.gift.Lies && asks.gift.given < VillageGift.Most) add("The village gives, now", () => asks.gift.Lay(asks.Home, asks.Home.chest.coins / 2, GameClock.World));
            if (asks.yard.owed > 0) add($"Pay the wright the {Coins.Say(asks.yard.owed)} owed her", () => asks.SettleWithTheWright(OwnRafts.MyKey));
            else if (asks.yard.Trusts(asks.yard.city)) add($"The wright begins {asks.yard.Next.name} on our word", () => asks.BeginOnTheirWord(OwnRafts.MyKey, GameClock.World));
        });
    }

    void Awake()
    {
        KnownHere.Cloth = _ => Gift is { Lies: true } gift ? gift.given : KnownHere.NoCloth;
        KnownHere.WhyUnsaid = () => Gift is { WhyUnsaid: true } gift ? gift.given : KnownHere.NoCloth;
        KnownHere.SaysWhy = number =>
        {
            if (Shared.Keeper && Gift is { } gift) gift.whySaid = Mathf.Max(gift.whySaid, number);
        };
        Shared.ClothAsked = Takes;
    }

    void OnDestroy()
    {
        if (instance != this) return;
        instance = null;
        KnownHere.Cloth = null;
        KnownHere.WhyUnsaid = null;
        KnownHere.SaysWhy = null;
        Shared.ClothAsked = null;
    }

    static void Takes(string player)
    {
        if (!Shared.Keeper || Asks is not { } asks) return;
        int coins = asks.TakeTheCloth(player);
        if (coins > 0) Debug.Log($"GIFT taken: {Coins.Say(coins)} from the cloth on the board");
    }

    void Update()
    {
        using var cost = Cost.Of("VillageGiftInPlay.Update");
        if (GameClock.Reached(next))
        {
            next = GameClock.Next(LooksEvery);
            if (Shared.Keeper && theSky.Here && Asks is { } asks && asks.VillageGives(GameClock.World, theSky.HourAt(GameClock.World, World.InScene(World.HomeCentre)))) Debug.Log($"GIFT a cloth lies on the village's board with {Coins.Say(asks.gift.cloth.coins)} in it");
            Draw();
        }
        Hand();
    }

    static IslandPlan Home => IslandPlan.Home(Islands.Instance != null ? Islands.Instance.seed : Islands.FirstSeed);

    void Draw()
    {
        int wants = Gift is { Lies: true } gift ? gift.given : 0;
        var home = wants > 0 ? Home : null;
        if (home != null && !HomeVillageLaid.Ready(home)) wants = 0;
        if (wants == drawn) return;
        if (cloth != null) Destroy(cloth.gameObject);
        cloth = null;
        drawn = wants;
        if (wants == 0) return;
        var plan = HomeVillageLaid.PlanOf(home);
        var (at, turn) = ClothOnTheBoard.Peg(plan);
        cloth = KitDrawn.Draw(transform, "A cloth on the board", KitMesh.Of(GiftCloth.Of(Gift.cloth.coins, plan.site.seed + wants)), false);
        cloth.SetPositionAndRotation(at, turn);
    }

    void Hand()
    {
        var me = Crews.Here;
        if (pointed && me != null) me.LooseAt = null;
        pointed = false;
        var cam = Camera.main;
        if (me == null || cam == null) return;
        bool closed = me.HandClosed;
        if (cloth != null && !me.Aboard && !me.Swimming && !me.Diving && !me.Hanging && me.HandsEmpty && me.LooseAt == null)
        {
            var middle = cloth.TransformPoint(GiftCloth.Middle);
            if (Pointing.AtPoint(cam.transform.position, cam.transform.forward, me.ArmsReach + GiftCloth.Reaches, middle, GiftCloth.Reaches))
            {
                me.LooseAt = middle;
                pointed = true;
                if (closed && !wasClosed) Close();
            }
        }
        wasClosed = closed;
    }

    static void Close()
    {
        if (Shared.Crew) Shared.Send.ClothTaken(OwnRafts.MyKey);
        else Takes(OwnRafts.MyKey);
    }
}
