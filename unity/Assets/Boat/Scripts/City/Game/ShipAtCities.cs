using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// The crew's ship at the great cities in play (-ship-made, ShipMade): calling at one (ShipCalls: lying still by its quay) hangs that city's keepsake aboard her (CityKind.keepsake, ShipStory.CallAt), and while a new ship is building at a city's yard, the pieces of her that are paid for stand on that yard's slip (ShipMadeSlip, ShipStory.Stage), her bow up the slip and her stern to the water, laid again as each is paid (worked out on a worker, laid a few skins a frame). A piece is paid for from the Debug page until the yard itself sells them (#1655). Made once the scene loads, beside the cities. With -ship-on-the-slip the slip is SlipInPlay's, and nothing is stood on it here.
public class ShipAtCities : MonoBehaviour
{
    public const int YardRows = 210;
    public const float LooksEvery = 1f;
    public const int SkinsAFrame = 8;

    static ShipAtCities instance;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!ShipMade.On || instance != null) return;
        var go = new GameObject("The ship at the cities");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<ShipAtCities>();
        MenuRows.Place(YardRows, true, add =>
        {
            var city = Here;
            var yard = CrewBook.Here.Yard;
            if (!Shared.Keeper || yard == null || city == null || city.Plan.slip == null || city.theme != CrewBook.Here.YardTheme) return;
            if (yard.Next is { } piece) add($"Pay for {piece.name} at {city.Plan.name}'s yard", () => CrewBook.Here.PayAPieceByHand(GameClock.World));
            else add($"{city.Plan.name}'s slip empty again", yard.EmptiedByHand);
        });
    }

    static CityScene Here => CitiesInWorld.Instance != null && CitiesInWorld.Instance.Laid != null && CitiesInWorld.Instance.Laid.Laid ? CitiesInWorld.Instance.Laid : null;

    static ShipStory Story => OwnRafts.TheStory;

    float next;
    Transform slip;
    string laid = "";
    CityScene at;
    Task<List<(string name, KitMesh.Skin skin)>> making;
    readonly Queue<(string name, KitMesh.Skin skin)> laying = new();

    void Update()
    {
        using var cost = Cost.Of("ShipAtCities.Update");
        Lay();
        Says();
        if (!GameClock.Reached(next)) return;
        next = GameClock.Next(LooksEvery);
        var city = Here;
        var story = Story;
        if (city == null || story == null)
        {
            Clear();
            return;
        }
        Call(city);
        if (SlipLaid.On) return;
        Build(city, story);
        Special(city, story);
    }

    int paid = -1;
    string named;
    TalkShown.Spoken said;
    WordsShown words;
    Vector3 speaks;

    void Special(CityScene city, ShipStory story)
    {
        int now = CrewBook.Here.PiecesPaid;
        bool whole = paid >= 0 && paid < now && CrewBook.Here.Yard is { Next: null }, renamed = named != null && named != story.Name;
        (paid, named) = (now, story.Name);
        if (!whole && !renamed || slip == null || WordsShown.Letters == null) return;
        var wright = new Person { town = new TalkTown { seed = 0, place = 0, voice = city.theme }, index = 0, name = "The wright" };
        var thanks = wright.CityVoice.thanks;
        string word = renamed || thanks == null || thanks.Length == 0 ? story.Name : thanks[0];
        var line = new TalkLine { kind = TalkKind.Own, who = wright, moment = paid, words = word };
        var beats = Murmur.Said(line);
        said = new TalkShown.Spoken { line = line, beats = beats, mouth = new List<VoiceBeat>(), from = GameClock.Time, seconds = Murmur.Seconds(beats), read = true, moment = renamed ? SpecialMoment.ShipNamed : SpecialMoment.ShipPaidFor };
        speaks = slip.position + Vector3.up * 1.6f;
    }

    readonly List<(TalkShown.Spoken said, float shown)> told = new();
    System.Func<int, Vector3?> speaksAt;

    void Says()
    {
        if (said == null || Camera.main == null) return;
        float t = GameClock.Time, shown = TalkShown.StillRead(said, t, false);
        var eye = Camera.main.transform;
        if (shown <= 0f)
        {
            words?.Dispose();
            (said, words) = (null, null);
            return;
        }
        words ??= new WordsShown(WordsShown.Letters);
        told.Clear();
        told.Add((said, shown));
        words.Draw(told, t, speaksAt ??= _ => speaks, eye.position, eye.forward);
    }

    static void Call(CityScene city)
    {
        var ship = OwnRafts.TheShip;
        if (ship.Stowed || ship.remote) return;
        var quay = city.World(new Vector3(city.Plan.quay.x, 0f, city.Plan.quay.y));
        var end = city.World(new Vector3(city.Plan.quayEnd.x, 0f, city.Plan.quayEnd.y));
        var here = ship.transform.position;
        float speed = ship.Afloat.Resting ? 0f : ship.Body.linearVelocity.magnitude;
        if (!ShipCalls.At(new Vector2(here.x, here.z), new Vector2(quay.x, quay.z), new Vector2(end.x, end.z), speed)) return;
        var kind = CityKinds.Find(city.theme);
        if (kind != null && ship.TryGetComponent(out ShipLook look)) look.CalledAt(city.Plan.name, kind.keepsake);
    }

    void Clear()
    {
        KitDrawn.Gone(slip);
        slip = null;
        laid = "";
        at = null;
        making = null;
        laying.Clear();
    }

    void Lay()
    {
        if (making != null && making.IsCompleted)
        {
            var done = making;
            making = null;
            if (done.IsFaulted) Debug.LogException(done.Exception);
            else foreach (var k in done.Result) laying.Enqueue(k);
        }
        if (slip == null || laying.Count == 0 || !FrameShare.Now.Begin("ShipAtCities.Lay", GameClock.Frame, GameClock.WorkerSeconds)) return;
        for (int n = 0; n < SkinsAFrame && laying.Count > 0 && FrameShare.Now.Left(GameClock.WorkerSeconds); n++)
        {
            var (name, skin) = laying.Dequeue();
            KitDrawn.Skin(slip, name, skin, false);
        }
        FrameShare.Now.End(GameClock.WorkerSeconds);
    }

    static List<(string, KitMesh.Skin)> Made(ShipDress dress)
    {
        var all = new List<(string, KitMesh.Skin)>();
        void Add(string name, KitRecipe recipe)
        {
            foreach (var k in KitMesh.Of(recipe).skins) all.Add((name, k));
        }
        Add("The slip", ShipMadeSlip.Laid(dress));
        foreach (var p in ShipMade.Pieces(dress)) Add("Made " + p.name, p.recipe);
        return all;
    }

    void Build(CityScene city, ShipStory story)
    {
        var bed = city.Plan.slip;
        int paid = CrewBook.Here.PiecesPaid;
        bool here = paid > 0 && city.theme == CrewBook.Here.YardTheme && bed != null && !bed.afloat;
        string wants = here ? ShipStory.StageOf(paid) + " " + story.Name : "";
        if (wants == laid && city == at) return;
        Clear();
        laid = wants;
        at = city;
        if (!here) return;
        var (place, turn) = ShipMadeSlip.Place(city.World(new Vector3(bed.shipFrom.x, bed.keelFrom, bed.shipFrom.y)), city.World(new Vector3(bed.shipTo.x, bed.keelTo, bed.shipTo.y)));
        slip = KitDrawn.Root(city.transform, "The ship on the slip");
        slip.SetPositionAndRotation(place, turn);
        var dress = story.SlipDress(paid);
        making = LowWork.Run(() => Made(dress));
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "SHIP on {0}'s slip: {1} of {2} pieces, at ({3:0.0}, {4:0.0}, {5:0.0})", city.Plan.name, paid, CrewBook.Here.Yard.pieces.Length, place.x, place.y, place.z));
    }
}
