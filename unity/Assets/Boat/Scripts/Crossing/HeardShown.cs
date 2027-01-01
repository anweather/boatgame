using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// The first signs of the three far cities in the sailing world (-hear-of-the-cities; HeardPlaced, HeardShapes, HeardStar): the low star from dusk to midnight where the round world, the clouds and the air let it be seen, once the crew's ship floats (lit before, it drew crews out by raft and cost them hours of their ship), with its path on the water on a still night; the fish and the net on home's beach by the dock, one day in four each, from first light to dusk; on each half-way island its mark on the bare shore that looks to the city, away from the landing, and the thing in use there near the landing; the ribs that stand on the reef's line in; and, once the ship floats, what goes there by itself on the way from the shore the crew lay at last (HeardBetween). What people say of them goes through KnownHere (Whose, after the canoe's own words). Everything is worked out by each machine alike from the world's seed and clock, so nothing is sent.
public sealed class HeardShown : MonoBehaviour
{
    public const float LooksEvery = 1f, ShownFrom = 2400f, HomeWithin = 900f, IsleWithin = 700f, BesideTheDock = 7f, LeavesWithin = 700f, CloudHides = 0.55f, Fades = 4f;

    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    Task<HeardPlaced> laying;
    HeardPlaced placed;
    readonly Dictionary<string, GameObject> laid = new();
    readonly HashSet<string> wanted = new();
    readonly WeatherCells.Systems systems = new();
    readonly Dictionary<HeardSign, HeardBetween> going = new();
    readonly List<HeardSign> past = new();
    List<HeardSign> between = new();
    long left = long.MinValue;
    readonly SeaCompany gulls = new();
    Mesh cards, path;
    Material material;
    MaterialPropertyBlock block;
    float nextLook, share, clear, still, lamps;

    static readonly int AtId = Shader.PropertyToID("_SignAt"), KindId = Shader.PropertyToID("_SignKind"), WindId = Shader.PropertyToID("_SignWind"), ColourId = Shader.PropertyToID("_SignColour"), ClockId = Shader.PropertyToID("_SignClock");

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!HearOfTheCitiesSwitch.On || !SomebodyKnowsSwitch.On) return;
        new GameObject("Heard of the cities").AddComponent<HeardShown>();
    }

    void OnDestroy()
    {
        gulls.Done();
        if (cards != null) Destroy(cards);
        if (path != null) Destroy(path);
        if (material != null) Destroy(material);
    }

    static int Day => (int)System.Math.Floor(GameClock.World / GameDay.Seconds + PaceSettings.NewWorldHour / 24.0);

    float Hour => theSky.Here ? theSky.HourAt(GameClock.World, World.InScene(World.HomeCentre)) : 12f;

    bool HangsNow(CityHeard c) => c.atHome.thing != HeardAs.LowStar && c.atHome.Shows(Hour) && CitiesHeard.HangsOn(c.city, placed.seed, Day);

    static bool Lit => CrewChart.Slowest() == AskBoat.Ship;

    string Says(Vector2 world)
    {
        if (placed == null) return null;
        bool home = World.Distance(world, World.HomeCentre) < HomeWithin;
        foreach (var c in placed.cities)
        {
            if (home && (HangsNow(c) || c.atHome.thing == HeardAs.LowStar && Lit && c.atHome.Shows(Hour) && clear > 0.5f)) return CityHeardWords.Say(c.atHome, Day, Lit);
            if (home) continue;
            for (int k = 0; k < c.onTheWay.Length; k++)
                if (World.Distance(world, c.onTheWay[k].at) < IsleWithin) return CityHeardWords.Say(c.onTheWay[k], k + Day, true);
        }
        return null;
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("HeardShown.LateUpdate");
        if (placed == null)
        {
            Lay();
            return;
        }
        var cam = Camera.main;
        if (cam == null) return;
        if (GameClock.Reached(nextLook))
        {
            nextLook = GameClock.Next(LooksEvery);
            Look(cam.transform.position);
        }
        Between(cam);
        Star(cam);
    }

    void Between(Camera cam)
    {
        if (going.Count == 0) return;
        var eye = cam.transform.position;
        double now = GameClock.World;
        float hour = Hour, pixel = Pixel(cam);
        foreach (var thing in going.Values)
        {
            thing.Goes(theSea, eye, now, hour, gulls);
            if (lamps <= 0.01f || thing.Lamps == 0 || !Ready()) continue;
            for (int k = 0; k < thing.Lamps; k++)
            {
                var lamp = thing.LampAt(k);
                var (at, kind, colour) = HeardStar.Lamp(lamp, (lamp - eye).magnitude, thing.LampsWide, lamps, pixel);
                Draw(cards, at, kind, new Vector4(0f, 0f, 0f, 1f), colour, eye);
            }
        }
    }

    void Goers(Vector2 here)
    {
        double now = GameClock.World;
        float hour = Hour;
        lamps = CitiesHeard.LampsLit(hour);
        if (Lit && placed.ShoreAt(here, LeavesWithin) is { } shore && shore.key != left)
        {
            left = shore.key;
            between = placed.Between(shore);
        }
        past.Clear();
        foreach (var known in going)
            if (!known.Value.Shows(here, now, hour)) past.Add(known.Key);
        foreach (var sign in past)
        {
            going[sign].Gone();
            going.Remove(sign);
        }
        foreach (var sign in between)
        {
            if (going.ContainsKey(sign) || !HeardBetween.Seen(sign, here, now, hour)) continue;
            going[sign] = new HeardBetween(sign, placed.seed, transform, now);
            Debug.Log($"HEARD {sign.thing} goes by itself, {HeardBetween.Away(sign, here, now):0} m off, towards {sign.toward:0} degrees");
        }
    }

    void Lay()
    {
        var isles = SomebodyKnows.Instance != null ? SomebodyKnows.Instance.Isles : null;
        if (isles == null) return;
        if (laying == null)
        {
            var pace = Pace.Settings;
            laying = LowWork.OutOfSight(() => new HeardPlaced(isles, pace));
        }
        if (!laying.IsCompleted) return;
        if (laying.IsFaulted)
        {
            Debug.LogException(laying.Exception);
            enabled = false;
            return;
        }
        placed = laying.Result;
        var before = KnownHere.Whose;
        KnownHere.Whose = at => before?.Invoke(at) ?? Says(at);
        foreach (var c in placed.cities) Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "HEARD {0} at {1:0},{2:0}: {3}; half way {4}; in by {5:0} degrees", c.city, c.at.x, c.at.y, c.atHome.thing, c.onTheWay.Length, c.inSight.toward));
    }

    void Look(Vector3 eye)
    {
        wanted.Clear();
        var here = World.Of(new Vector2(eye.x, eye.z));
        foreach (var c in placed.cities)
        {
            if (HangsNow(c) && World.Distance(here, World.HomeCentre) < ShownFrom) AtHome(c);
            if (c.city == HeardCity.UnderTheSea && World.Distance(here, c.stands) < ShownFrom) AtSea(c);
        }
        if (Islands.Instance != null)
            foreach (var b in Islands.Instance.Raised)
                if (b.root != null) HalfWay(b);
        var gone = new List<string>();
        foreach (var k in laid)
            if (!wanted.Contains(k.Key) || k.Value == null) gone.Add(k.Key);
        foreach (string k in gone)
        {
            if (laid[k] != null) KitDrawn.Gone(laid[k].transform);
            laid.Remove(k);
        }
        Goers(here);
        Clouds(here);
    }

    void Put(string key, Transform on, System.Func<KitRecipe> recipe, Vector3 at, float turn)
    {
        wanted.Add(key);
        if (laid.TryGetValue(key, out var known) && known != null) return;
        var root = KitDrawn.Draw(on, key, KitMesh.Of(recipe()), true);
        root.SetPositionAndRotation(at, Quaternion.Euler(0f, turn, 0f));
        laid[key] = root.gameObject;
        Debug.Log($"HEARD {key} stands at {at}");
    }

    void AtHome(CityHeard c)
    {
        var plan = IslandPlan.Home(placed.seed);
        var aside = new Vector2(plan.villageWay.y, -plan.villageWay.x) * (c.city == HeardCity.InTheCave ? BesideTheDock : -BesideTheDock);
        if (HeardPlaced.Level(plan.Standing, plan.dockFrom + aside) is not { } spot) return;
        var scene = World.InScene(spot);
        Put($"{c.atHome.thing}", transform, () => HeardShapes.Of(c.atHome.thing, placed.seed), new Vector3(scene.x, plan.Standing(spot), scene.y), CitiesHeard.Bearing(plan.villageWay));
    }

    void AtSea(CityHeard c)
    {
        var scene = World.InScene(c.stands);
        Put("the ribs", transform, () => HeardShapes.Ribs(placed.seed), new Vector3(scene.x, theSea.Here ? theSea.Level : 0f, scene.y), c.inSight.toward);
    }

    void HalfWay(RaisedIsland b)
    {
        long key = Chart.KeyOf(World.Of(b.plan.centre));
        foreach (var c in placed.cities)
            foreach (var sign in c.onTheWay)
            {
                if (sign.isle != key) continue;
                var view = b.plan.centre + (b.plan.planted?.view ?? Vector2.zero);
                var landed = b.plan.planted?.landing is { } l ? b.plan.centre + l : (Vector2?)null;
                if ((HeardPlaced.Shore(b.plan.Standing, b.plan.centre, b.plan.half, sign.toward, landed) ?? HeardPlaced.Level(b.plan.Standing, view)) is { } mark) Put($"{c.city} mark {key}", b.root.transform, () => HeardShapes.Mark(c.city, placed.seed), new Vector3(mark.x, b.plan.Standing(mark), mark.y), sign.toward);
                if (b.plan.planted?.landing is { } landing && HeardPlaced.Level(b.plan.Standing, b.plan.centre + landing + (view - b.plan.centre - landing).normalized * 14f) is { } used)
                    Put($"{sign.thing} {key}", b.root.transform, () => HeardShapes.Of(sign.thing, placed.seed), new Vector3(used.x, b.plan.Standing(used), used.y), CitiesHeard.Bearing(landing + b.plan.centre - used));
            }
    }

    void Clouds(Vector2 here)
    {
        share = 0f;
        clear = 0f;
        if (placed.cities.Length == 0 || placed.cities[0].atHome is not { thing: HeardAs.LowStar } star || !star.Shows(Hour) || !Lit) return;
        var city = placed.cities[0].at;
        var way = World.Offset(here, city);
        var now = WeatherAhead.At(placed.seed, here, GameClock.World, Pace.Settings, theSky.HourShift, Sky.DefaultLatitude, systems);
        float covered = now.local.overcast;
        covered = Mathf.Max(covered, WeatherAhead.LocalAt(placed.seed, World.Wrap(here + way * 0.3f), GameClock.World, Pace.Settings, theSky.HourShift, systems).overcast);
        clear = covered > CloudHides || now.fog > 0.3f || now.storm > 0.2f ? 0f : 1f;
        share = clear * HeardStar.Share(way.magnitude, now.local.humidity);
        still = HeardStar.PathSeen(now.wind.magnitude);
    }

    float shown;

    void Star(Camera cam)
    {
        shown = Mathf.MoveTowards(shown, share, GameClock.Step / Fades);
        if (shown <= 0.01f || !Ready()) return;
        var eye = cam.transform.position;
        float high = eye.y - (theSea.Here ? theSea.Level : 0f);
        var way = World.Offset(World.Of(new Vector2(eye.x, eye.z)), placed.cities[0].at);
        float up = CitiesHeard.StarUp(WorldShapes.Now.Horizon, high, way.magnitude);
        if (up <= 0f) return;
        float pixel = Pixel(cam);
        var (at, kind, colour) = HeardStar.Card(eye, way.normalized, up, shown, pixel);
        Draw(cards, at, kind, new Vector4(0f, 0f, 0f, 1f), colour, eye);
        if (still <= 0.01f) return;
        var (from, laidAs, along, warm) = HeardStar.Path(eye, theSea.Here ? theSea.Level : 0f, way.normalized, shown * still, pixel);
        Draw(path, from, laidAs, along, warm, eye);
    }

    static float Pixel(Camera cam) => 2f * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad) / Mathf.Max(1, cam.pixelHeight);

    void Draw(Mesh mesh, Vector4 at, Vector4 kind, Vector4 wind, Vector4 colour, Vector3 eye)
    {
        block.SetVector(AtId, at);
        block.SetVector(KindId, kind);
        block.SetVector(WindId, wind);
        block.SetVector(ColourId, colour);
        block.SetVector(ClockId, new Vector4(0f, (float)(GameClock.World % 7200.0), 0f, 0f));
        Graphics.RenderMesh(new RenderParams(material) { matProps = block, worldBounds = new Bounds(eye, Vector3.one * 60000f), shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off }, mesh, 0, Matrix4x4.identity);
    }

    bool Ready()
    {
        if (material != null) return true;
        var look = FindFirstObjectByType<ShoreSignsShown>() is { } signs ? signs.look : null;
        if (look == null) return false;
        material = new Material(look) { hideFlags = HideFlags.DontSave };
        block = new MaterialPropertyBlock();
        cards = CardsOf("Sign: the low star", HeardStar.Cards);
        path = CardsOf("Sign: its path on the water", HeardStar.PathCards);
        return true;
    }

    static Mesh CardsOf(string name, int count)
    {
        var (own, more, corner, tris) = ShoreSignCards.Cards(count);
        var mesh = new Mesh { name = name, hideFlags = HideFlags.DontSave };
        mesh.SetVertices(own);
        mesh.SetNormals(more);
        mesh.SetUVs(0, corner);
        mesh.SetTriangles(tris, 0);
        return mesh;
    }
}
