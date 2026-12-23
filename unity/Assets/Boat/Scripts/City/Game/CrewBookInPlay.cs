using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// The crew's one book (CrewBook) in play: opened on a worker for the world being sailed, with the nearest great city whose yard builds ships (ShipCity, read off the seed's islands), when the ship or the raft is drawn from it (-ship-made, -raft-made) or the village trades (-trade: TradeInPlay steps this same book); kept and written by the host or a lone player, sent to the others as the chart is, and asked once a second whether the raft's drawing still holds. With none of the three it is never opened, and a save's text goes through it unread. The Debug page's rows for the raft's rack and shelter write it; the ship's row is ShipAtCities'.
public class CrewBookInPlay : MonoBehaviour
{
    public const int RaftRows = 215;
    public const float LooksEvery = 1f, SendsEvery = 2f, ResendsEvery = 10f, TradesLookEvery = 0.4f;
    const int MostCities = 9;

    static CrewBookInPlay instance;

    static bool Trades => HomeVillageLaid.Trades;

    static bool On => ShipMade.On || RaftSteps.On || Trades;

    static readonly int NotFromTheStall = (1 << RaftEarned.Count) - 1 & ~(1 << RaftEarned.Rack | 1 << RaftEarned.Shelter);

    static CrewBook Book => CrewBook.Here;

    public static string YardTheme { get; private set; } = "";

    static (int pieces, string yard) before;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
    static void Hand()
    {
        if (On) RaftMadeShown.Earned = StepsEarned;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        CrewBook.Here.Close();
        if (!On || instance != null) return;
        var go = new GameObject("The crew's book");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<CrewBookInPlay>();
        if (!RaftSteps.On) return;
        MenuRows.Place(RaftRows, true, add =>
        {
            if (!Shared.Keeper || !Book.IsOpen) return;
            foreach (var thing in RaftThings.All)
                if (!Book.Has(thing)) add($"Buy the {thing.name} for the raft", () => Book.GiveByHand(thing));
        });
    }

    static int StepsEarned() => (Trades ? 0 : NotFromTheStall) | (Book.IsOpen ? Book.Asks.raft.Mask() : 0);

    float next, nextSend, nextResend;
    string sent = "";
    Task<(ShipCity city, string theme)> finding;
    int findingFor;

    static int Seed => Islands.Instance != null ? Islands.Instance.seed : Islands.FirstSeed;

    public static System.Action BeforeSaved;

    public static string SaveText()
    {
        BeforeSaved?.Invoke();
        return Book.Text;
    }

    public static void Load(string asks, string olderStory)
    {
        before = ShipStory.PaidBefore(olderStory);
        var read = Book.Take(asks, Seed);
        if (Book.IsOpen) Debug.Log("BOOK loaded (" + read + "): " + Said);
        TakeOver();
    }

    static string Said => $"{Book.PiecesPaid} of the ship's pieces paid for, the raft has {(Book.IsOpen ? string.Join(" and ", System.Array.FindAll(RaftThings.All, Book.Has).Select(t => t.name)) : "")}";

    static void TakeOver()
    {
        if (!Book.IsOpen || before.pieces == 0) return;
        if (before.yard == YardTheme)
            while (Book.PiecesPaid < before.pieces && Book.PayAPieceByHand(0.0)) { }
        before = default;
    }

    void Update()
    {
        using var cost = Cost.Of("CrewBookInPlay.Update");
        if (!GameClock.Reached(next)) return;
        next = GameClock.Next(Trades ? TradesLookEvery : LooksEvery);
        if (!Opened()) return;
        RaftMadeShown.Follow();
        Tell();
    }

    bool Opened()
    {
        int seed = Seed;
        if (Book.IsOpen && Book.WorldSeed == seed) return true;
        if (finding == null || findingFor != seed)
        {
            findingFor = seed;
            finding = LowWork.Run(() => Nearest(seed));
            return false;
        }
        if (!finding.IsCompleted) return false;
        if (finding.IsFaulted)
        {
            Debug.LogException(finding.Exception);
            enabled = false;
            return false;
        }
        if (Book.IsOpen) Book.Close();
        var (city, theme) = finding.Result;
        YardTheme = theme;
        var read = Book.Open(seed, plan => Flax.Stands(plan).Count > 0, city);
        TakeOver();
        Debug.Log($"BOOK open ({read}): {Said}; her yard {(theme.Length > 0 ? "in the " + theme + " city" : "nowhere, for no great city is raised")}");
        return true;
    }

    static (ShipCity, string) Nearest(int seed)
    {
        if (IslandPlan.Source is not MadeIslands made) return (null, "");
        var cities = new NearestCity();
        for (int n = 1; n <= MostCities && cities.Nth(seed, World.HomeCentre, n, out var at); n++)
        {
            var placed = made.CityAt(seed, at, out string theme);
            var kind = placed != null ? CityKinds.Find(theme) : null;
            if (kind == null) continue;
            var offer = CityKinds.Yard(kind);
            if (offer.Offers(YardWork.Order)) return (new ShipCity(placed.key, placed.recipe.biome.goods, placed.recipe.biome.fish, offer), theme);
        }
        return (null, "");
    }

    public static void TellSoon()
    {
        if (instance == null) return;
        instance.next = instance.nextSend = 0f;
    }

    void Tell()
    {
        if (!Shared.Keeper || !Shared.Together || !Shared.Joined || !GameClock.Reached(nextSend)) return;
        nextSend = GameClock.Next(Trades ? TradesLookEvery : SendsEvery);
        string text = Book.TextFor(true);
        if (text == sent && !GameClock.Reached(nextResend)) return;
        nextResend = GameClock.Next(ResendsEvery);
        sent = text;
        Shared.Send.AsksText(text, Book.WorldSeed);
    }
}
