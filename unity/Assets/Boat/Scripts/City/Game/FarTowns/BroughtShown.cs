using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// What stands in a far town by the crew's own hands, drawn (D67): CityMarks says what there is on a day, BroughtThings its shapes, BroughtPlaces where; laid anew only when one of them has changed, and the fires of it handed to the far lights as points (LidLampsFar.Others). It decides nothing.
public sealed class BroughtShown
{
    public const float PointFrom = 40f, DeepSeenTo = 2500f, ClothTurn = 270f, LampWide = 0.55f, OilWide = 1.1f;
    static readonly Color Halo = new(1f, 0.74f, 0.4f, 0.8f);

    readonly FarStand stand;
    Transform root;
    SmallGlow gate, oil;
    Vector3 gateAt, oilAt;
    Transform swings;
    BlueCloth cloth;
    string shown;
    int fishBefore = -1;
    float hungAt;

    public BroughtShown(FarStand stand) => this.stand = stand;

    static string Key(CityMarks m) => string.Format(CultureInfo.InvariantCulture, "{0} {1} {2} {3} {4} {5} {6} {7} {8} {9} {10:0.0} {11:0.0} {12}", m.fish, m.oilFire, m.blueCloth, m.bench, m.gateLamp, m.stagePlanks, m.boat, m.colour, m.palms, m.flax, m.palmHigh, m.flaxHigh, m.flames);

    public void Show(Transform parent, CityBook book, double day, int crew)
    {
        var m = CityMarks.Of(book, stand.town, day);
        string key = Key(m) + " " + crew + " " + book.Count(FarTown.Peak, Brought.Salt) + " " + System.Math.Min(book.Of(stand.town).visits, 4);
        if (key == shown) return;
        shown = key;
        Fall();
        bool newFish = fishBefore >= 0 && m.fish > fishBefore;
        fishBefore = m.fish;
        var mesh = KitMesh.Made();
        void Put(string name, Vector3 at, float yaw, System.Action<KitRecipe> make)
        {
            var r = TradeThings.New(name);
            make(r);
            mesh.Add(r, at, Quaternion.Euler(0f, yaw, 0f));
        }
        if (stand.town == FarTown.Peak) Peak(m, book, crew, newFish, Put);
        if (stand.town == FarTown.Hollow) Hollow(m, book, Put);
        if (stand.town == FarTown.Deep) Deep(m, Put);
        root = KitDrawn.Draw(parent, "Brought by hand", mesh, true);
        root.SetPositionAndRotation(stand.town == FarTown.Deep ? ((DeepStand)stand).InTown(Vector3.zero) : stand.Foot, stand.Turn);
        (gate, gateAt) = m.gateLamp && stand.town == FarTown.Hollow ? (new SmallGlow(root), stand.World(BroughtPlaces.GatePost(stand.UnderAHill) + BroughtThings.PostLamp)) : (null, default);
        (oil, oilAt) = m.oilFire && stand.town == FarTown.Peak ? (new SmallGlow(root), stand.World(BroughtPlaces.Lip + BroughtThings.OilFlame)) : (null, default);
        if (newFish) Hangs(m.fish - 1);
        if (m.blueCloth) cloth = new BlueCloth(root, stand.World(BroughtPlaces.LipCloth), stand.Turn * Quaternion.Euler(0f, ClothTurn, 0f));
    }

    void Hangs(int k)
    {
        var mesh = KitMesh.Made();
        var r = TradeThings.New("the fish just hung");
        BroughtThings.Fish(r, Vector3.zero, Quaternion.identity, k);
        mesh.Add(r, Vector3.zero, Quaternion.identity);
        swings = KitDrawn.Draw(root, "The fish just hung", mesh, false);
        var rack = BroughtPlaces.Of(FarTown.Peak, Brought.Fish);
        var turn = Quaternion.Euler(0f, rack.turn, 0f);
        swings.SetLocalPositionAndRotation(rack.at + turn * BroughtThings.Tail(k), turn * BroughtThings.Hangs(k));
        hungAt = GameClock.Time;
    }

    public void Moves(CityBook book, double day, Vector3 eye, int seed, float dt)
    {
        gate?.Shows(gateAt, LampWide, Halo, 1f, PointFrom * 1.5f);
        oil?.Shows(oilAt, OilWide, Halo, SmallGlow.InTheHour(), PointFrom * 1.5f);
        if (cloth != null)
        {
            cloth.Step(eye, seed, CityMarks.Of(book, stand.town, day).tears, dt);
            if (Shared.Keeper && cloth.InAGale) CityMarks.Torn(book, day);
        }
        if (swings == null) return;
        float since = GameClock.Time - hungAt;
        int k = fishBefore - 1;
        swings.localRotation = Quaternion.Euler(0f, BroughtPlaces.Of(FarTown.Peak, Brought.Fish).turn, 0f) * BroughtThings.Hangs(k) * Quaternion.Euler(BroughtThings.Flips(since), 0f, BroughtThings.Swings(since));
    }

    void Peak(CityMarks m, CityBook book, int crew, bool newFish, System.Action<string, Vector3, float, System.Action<KitRecipe>> put)
    {
        var fish = BroughtPlaces.Of(FarTown.Peak, Brought.Fish);
        put("the fish hooks", fish.at, fish.turn, r =>
        {
            BroughtThings.Rack(r);
            for (int k = 0; k < m.fish - (newFish ? 1 : 0); k++) BroughtThings.Fish(r, BroughtThings.Tail(k), BroughtThings.Hangs(k), k);
        });
        if (book.Shows(FarTown.Peak, Brought.Salt)) put("the salt dish", BroughtPlaces.Of(FarTown.Peak, Brought.Salt).at, 0f, r => BroughtThings.Dish(r, book.Count(FarTown.Peak, Brought.Salt)));
        if (m.oilFire) put("the oil fire", BroughtPlaces.Lip, 0f, BroughtThings.OilFire);
        if (m.blueCloth) put("the pole of the blue cloth", BroughtPlaces.LipCloth, ClothTurn, r => BroughtThings.Cord(r, BroughtThings.ClothWide + 0.3f));
        if (!m.bench && book.Shows(FarTown.Peak, Brought.Timber)) put("two stones with nothing on them", BroughtPlaces.LipBench, 90f, r => BroughtThings.BenchStones(r, crew));
        if (m.bench) put("the crew's bench", BroughtPlaces.LipBench, 90f, r => BroughtThings.Bench(r, crew));
    }

    void Hollow(CityMarks m, CityBook book, System.Action<string, Vector3, float, System.Action<KitRecipe>> put)
    {
        if (book.Shows(FarTown.Hollow, Brought.Nut) || m.flax > 0) put("the box by the lamps", BroughtPlaces.Of(FarTown.Hollow, Brought.Nut).at, 0f, r =>
            {
                BroughtThings.Box(r, m.palms, m.palmHigh, m.flax, m.flaxHigh);
                for (int k = 0; k < m.palms; k++) BroughtThings.Nut(r, BroughtThings.PalmFoot(k) + Vector3.up * 0.05f, Quaternion.Euler(70f, 40f * k, 0f), TradeThings.NutSize);
            });
        if (m.gateLamp) put("the lamp at the gate", BroughtPlaces.GatePost(stand.UnderAHill), 0f, BroughtThings.GatePost);
        if (m.stagePlanks > 0) put("the landing stage", BroughtPlaces.Stage, 190f, r => BroughtThings.Stage(r, m.stagePlanks));
        if (m.boat) put("the boat", BroughtPlaces.Skiff, 70f, BroughtThings.Skiff);
        if (!m.colour && book.Shows(FarTown.Hollow, Brought.Cloth)) put("a line with nothing on it", BroughtPlaces.Colour, 0f, r => BroughtThings.Cord(r, 3.7f));
        if (m.colour) put("the crew's cloth", BroughtPlaces.Colour, 0f, r => BroughtThings.HungCloth(r, 2.2f, 3.4f, CityLooks.Madder, CityLooks.Madder));
    }

    static void Deep(CityMarks m, System.Action<string, Vector3, float, System.Action<KitRecipe>> put)
    {
        for (int k = 0; k < Mathf.Max(1, m.flames); k++)
        {
            bool lit = k < m.flames;
            put("the glass", BroughtPlaces.GlassAt(k), 0f, r => BroughtThings.Glass(r, lit));
        }
    }

    public void Flames(CityBook book, double day, float hour, float sea, float seas, List<FarFlame> into)
    {
        var m = CityMarks.Of(book, stand.town, day);
        void Add(Vector3 at, float candles, float to) => into.Add(new FarFlame { at = at, candles = candles, from = PointFrom, to = to });
        if (m.oilFire) Add(stand.World(BroughtPlaces.Lip + BroughtThings.OilFlame), FarFlame.OilOnTheLip, FarFlame.Farthest);
        if (m.gateLamp) Add(stand.World(BroughtPlaces.GatePost(stand.UnderAHill) + BroughtThings.PostLamp), FarFlame.LampAtTheGate, FarFlame.Farthest);
        if (m.flames == 0 || hour is > 5f and < 20f || sea >= 3f) return;
        var glass = ((DeepStand)stand).InTown(BroughtPlaces.GlassAt(0));
        Add(new Vector3(glass.x, glass.y - BroughtPlaces.GlassAt(0).y + FarFlame.LitWater(seas), glass.z), FarFlame.UnderTheSea, DeepSeenTo);
    }

    public void Fall()
    {
        cloth?.Fall();
        cloth = null;
        (swings, gate, oil) = (null, null, null);
        if (root == null) return;
        foreach (var f in root.GetComponentsInChildren<MeshFilter>(true)) Object.Destroy(f.sharedMesh);
        Object.Destroy(root.gameObject);
        root = null;
    }
}
