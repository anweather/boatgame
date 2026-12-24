using System.Threading.Tasks;
using UnityEngine;

// The crew's one book (CrewBook) in play: on a worker it finds the nearest great city whose yard builds ships, read off the seed's islands, whenever the ship is made or the trade is on (-ship-made, -trade); with -trade the trade keeps the asks, and without it they are kept here, for the ship's pieces alone: begun or read from the save, written for the next, told to the others when they change, no day stepped and nothing sold. With neither switch nothing is made and a save's text goes through untouched (AsksKept).
public class CrewBookInPlay : MonoBehaviour
{
    public const float LooksEvery = 0.5f, SendsEvery = 2f, ResendsEvery = 10f;
    const int MostCities = 9;

    static CrewBookInPlay instance;

    static CrewBook Book => CrewBook.Here;

    static bool KeepsIt => !HomeVillageLaid.Trades;

    float next, nextSend, nextResend;
    string sent = "", told;
    Task<(ShipCity city, string theme, HomeSea sea)> finding;
    int findingFor;
    HomeSea sea;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Begin()
    {
        Book.Forget();
        if (!ShipMade.On && !HomeVillageLaid.Trades || instance != null) return;
        var go = new GameObject("The crew's book");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<CrewBookInPlay>();
    }

    static int Seed => Islands.Instance != null ? Islands.Instance.seed : Islands.FirstSeed;

    void OnEnable()
    {
        if (KeepsIt) Shared.AsksTold += Told;
    }

    void OnDisable()
    {
        if (KeepsIt) Shared.AsksTold -= Told;
    }

    void Told(string asks) => told = asks;

    void Update()
    {
        using var cost = Cost.Of("CrewBookInPlay.Update");
        if (Islands.Instance == null || !GameClock.Reached(next)) return;
        next = GameClock.Next(LooksEvery);
        int seed = Seed;
        if (!Found(seed) || !KeepsIt) return;
        if (AsksKept.Loaded != null) Load(AsksKept.Loaded, seed);
        if (told != null) Follow(seed);
        if (Book.Asks == null)
        {
            Book.Begun(seed, sea);
            Kept();
        }
        Tell();
    }

    void Kept() => AsksKept.Text = () => Book.Asks != null ? AsksSaved.Write(Book.Asks) : "";

    void Load(string saved, int seed)
    {
        var read = Book.Read(saved, seed, sea, out var asks);
        Book.Asks = asks;
        if (read is AsksSaved.Read.Read or AsksSaved.Read.Empty) AsksKept.Loaded = null;
        Kept();
        Debug.Log($"BOOK loaded ({read}): {Book.PiecesPaid} of the ship's pieces paid for");
    }

    void Follow(int seed)
    {
        if (!Shared.Keeper && Book.Read(told, seed, sea, out var asks) == AsksSaved.Read.Read) Book.Asks = asks;
        told = null;
    }

    bool Found(int seed)
    {
        if (Book.Knows(seed)) return true;
        if (finding == null || findingFor != seed)
        {
            findingFor = seed;
            finding = LowWork.OutOfSight(() => Look(seed));
            return false;
        }
        if (!finding.IsCompleted) return false;
        if (finding.IsFaulted)
        {
            Debug.LogException(finding.Exception);
            Book.Found(seed, null, "");
            enabled = !KeepsIt;
            return false;
        }
        var (city, theme, near) = finding.Result;
        sea = near;
        Book.Asks = null;
        Book.Found(seed, city, theme);
        KnownHere.Yard = city == null ? null : place => World.Distance(place, World.HomeCentre) < YardTold.HomeWithin ? YardTold.Words(city, PlacesTold.NameOf?.Invoke(city.at), Book.Asks) : null;
        Debug.Log($"BOOK the ship's yard stands {(city != null ? $"in the {theme} city" : "nowhere, for no great city is raised")}");
        return true;
    }

    static (ShipCity, string, HomeSea) Look(int seed)
    {
        var sea = KeepsIt ? HomeSea.Of(AskPlaces.Of(seed, p => Flax.Stands(p).Count > 0)) : null;
        if (IslandPlan.Source is not MadeIslands made) return (null, "", sea);
        var cities = new NearestCity();
        for (int n = 1; n <= MostCities && cities.Nth(seed, World.HomeCentre, n, out var at); n++)
        {
            var placed = made.CityAt(seed, at, out string theme);
            var kind = placed != null ? CityKinds.Find(theme) : null;
            if (kind == null) continue;
            var offer = CityKinds.Yard(kind);
            if (offer.Offers(YardWork.Order)) return (new ShipCity(placed.key, placed.recipe.biome.goods, placed.recipe.biome.fish, offer, placed.centre), theme, sea);
        }
        return (null, "", sea);
    }

    void Tell()
    {
        if (!Shared.Keeper || !Shared.Together || !Shared.Joined || !GameClock.Reached(nextSend)) return;
        nextSend = GameClock.Next(SendsEvery);
        string text = AsksSaved.Write(Book.Asks);
        if (text == sent && !GameClock.Reached(nextResend)) return;
        nextResend = GameClock.Next(ResendsEvery);
        sent = text;
        Shared.Send.AsksText(text);
    }
}
