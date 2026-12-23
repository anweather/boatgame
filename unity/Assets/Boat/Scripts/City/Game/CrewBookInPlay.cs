using System.Threading.Tasks;
using UnityEngine;

// The crew's one book (CrewBook) in play: opened on a worker for the world being sailed, with the nearest great city whose yard builds ships (ShipCity, read off the seed's islands), when the ship or the raft is drawn from it (-ship-made, -raft-made); kept and written by the host or a lone player, sent to the others as the chart is, and asked once a second whether the raft's drawing still holds. With neither switch it is never opened, and a save's text goes through it unread. The Debug page's rows for the raft's rack and shelter write it; the ship's row is ShipAtCities'.
public class CrewBookInPlay : MonoBehaviour
{
    public const int RaftRows = 215;
    public const float LooksEvery = 1f, SendsEvery = 2f, ResendsEvery = 10f;
    const int MostCities = 9;

    static CrewBookInPlay instance;

    static bool On => ShipMade.On || RaftSteps.On;

    static CrewBook Book => CrewBook.Here;

    public static string YardTheme { get; private set; } = "";

    static (int pieces, string yard) before;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        CrewBook.Here.Close();
        if (!On || instance != null) return;
        var go = new GameObject("The crew's book");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<CrewBookInPlay>();
        RaftMadeShown.Bought = step => Book.Has(ThingOf(step));
        if (!RaftSteps.On) return;
        MenuRows.Place(RaftRows, true, add =>
        {
            if (!Shared.Keeper || !Book.IsOpen) return;
            foreach (var thing in RaftThings.All)
                if (!Book.Has(thing)) add($"Buy the {thing.name} for the raft", () => Book.GiveByHand(thing));
        });
    }

    static RaftThing ThingOf(RaftStep step) => step == RaftStep.CargoRack ? RaftThings.Rack : RaftThings.Shelter;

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

    static string Said => $"{Book.PiecesPaid} of the ship's pieces paid for, the raft has {(Book.IsOpen ? string.Join(" and ", Book.Asks.raft.Names) : "")}";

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
        next = GameClock.Next(LooksEvery);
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

    void Tell()
    {
        if (!Shared.Keeper || !Shared.Together || !Shared.Joined || !GameClock.Reached(nextSend)) return;
        nextSend = GameClock.Next(SendsEvery);
        string text = Book.Text;
        if (text == sent && !GameClock.Reached(nextResend)) return;
        nextResend = GameClock.Next(ResendsEvery);
        sent = text;
        Shared.Send.AsksText(text, Book.WorldSeed);
    }
}
