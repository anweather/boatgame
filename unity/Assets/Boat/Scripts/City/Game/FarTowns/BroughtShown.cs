using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// What stands in a far town by the crew's own hands, drawn (D67): CityMarks says what there is on a day, BroughtThings its shapes, BroughtPlaces where; laid anew only when one of them has changed, and the fires of it handed to the far lights as points (LidLampsFar.Others). It decides nothing.
public sealed class BroughtShown
{
    public const float PointFrom = 40f, DeepSeenTo = 2500f;

    readonly FarStand stand;
    Transform root;
    string shown;

    public BroughtShown(FarStand stand) => this.stand = stand;

    static string Key(CityMarks m) => string.Format(CultureInfo.InvariantCulture, "{0} {1} {2} {3} {4} {5} {6} {7} {8} {9} {10:0.0} {11:0.0} {12}", m.fish, m.oilFire, m.blueCloth, m.bench, m.gateLamp, m.stagePlanks, m.boat, m.colour, m.palms, m.flax, m.palmHigh, m.flaxHigh, m.flames);

    public void Show(Transform parent, CityBook book, double day, int crew)
    {
        var m = CityMarks.Of(book, stand.town, day);
        string key = Key(m) + " " + crew + " " + book.Count(FarTown.Peak, Brought.Salt) + " " + System.Math.Min(book.Of(stand.town).visits, 4);
        if (key == shown) return;
        shown = key;
        Fall();
        var mesh = KitMesh.Made();
        void Put(string name, Vector3 at, float yaw, System.Action<KitRecipe> make)
        {
            var r = TradeThings.New(name);
            make(r);
            mesh.Add(r, at, Quaternion.Euler(0f, yaw, 0f));
        }
        if (stand.town == FarTown.Peak) Peak(m, book, crew, Put);
        if (stand.town == FarTown.Hollow) Hollow(m, book, Put);
        if (stand.town == FarTown.Deep) Deep(m, Put);
        root = KitDrawn.Draw(parent, "Brought by hand", mesh, true);
        root.SetPositionAndRotation(stand.town == FarTown.Deep ? ((DeepStand)stand).InTown(Vector3.zero) : stand.Foot, stand.Turn);
    }

    static void Peak(CityMarks m, CityBook book, int crew, System.Action<string, Vector3, float, System.Action<KitRecipe>> put)
    {
        var fish = BroughtPlaces.Of(FarTown.Peak, Brought.Fish);
        put("the fish hooks", fish.at, fish.turn, r =>
        {
            BroughtThings.Rack(r);
            BroughtGoods.Fish(r, m.fish);
        });
        if (book.Shows(FarTown.Peak, Brought.Salt)) put("the salt dish", BroughtPlaces.Of(FarTown.Peak, Brought.Salt).at, 0f, r => BroughtThings.Dish(r, book.Count(FarTown.Peak, Brought.Salt)));
        if (m.oilFire) put("the oil fire", BroughtPlaces.Lip, 0f, BroughtThings.OilFire);
        if (m.blueCloth) put("the blue cloth", BroughtPlaces.LipCloth, 270f, r => BroughtThings.HungCloth(r, BroughtThings.ClothLong, BroughtThings.ClothWide, CityLooks.Indigo, CityLooks.Indigo));
        if (!m.bench && book.Shows(FarTown.Peak, Brought.Timber)) put("two stones with nothing on them", BroughtPlaces.LipBench, 90f, r => BroughtThings.BenchStones(r, crew));
        if (m.bench) put("the crew's bench", BroughtPlaces.LipBench, 90f, r => BroughtThings.Bench(r, crew));
    }

    static void Hollow(CityMarks m, CityBook book, System.Action<string, Vector3, float, System.Action<KitRecipe>> put)
    {
        if (book.Shows(FarTown.Hollow, Brought.Nut) || m.flax > 0) put("the box by the lamps", BroughtPlaces.Of(FarTown.Hollow, Brought.Nut).at, 0f, r =>
            {
                BroughtThings.Box(r, m.palms, m.palmHigh, m.flax, m.flaxHigh);
                BroughtGoods.Nuts(r, m.palms);
            });
        if (m.gateLamp) put("the lamp at the gate", BroughtPlaces.GatePost, 0f, BroughtThings.GatePost);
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

    public void Flames(CityBook book, double day, float hour, float sea, List<FarFlame> into)
    {
        var m = CityMarks.Of(book, stand.town, day);
        void Add(Vector3 at, float candles, float to) => into.Add(new FarFlame { at = at, candles = candles, from = PointFrom, to = to });
        if (m.oilFire) Add(stand.World(BroughtPlaces.Lip + BroughtThings.OilFlame), FarFlame.OilOnTheLip, FarFlame.Farthest);
        if (m.gateLamp) Add(stand.World(BroughtPlaces.GatePost + BroughtThings.PostLamp), FarFlame.LampAtTheGate, FarFlame.Farthest);
        if (m.flames == 0 || hour is > 5f and < 20f || sea >= 3f) return;
        var glass = ((DeepStand)stand).InTown(BroughtPlaces.GlassAt(0));
        Add(new Vector3(glass.x, glass.y - BroughtPlaces.GlassAt(0).y + 0.1f, glass.z), FarFlame.UnderTheSea, DeepSeenTo);
    }

    public void Fall()
    {
        if (root == null) return;
        foreach (var f in root.GetComponentsInChildren<MeshFilter>(true)) Object.Destroy(f.sharedMesh);
        Object.Destroy(root.gameObject);
        root = null;
    }
}
