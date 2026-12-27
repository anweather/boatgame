using System.Globalization;
using UnityEngine;

// The world set for one of the bench's views (BenchView): its clock, its hour and weather, held; the player aboard or not; what it lays out (the ship, a fire, a torch, sandcastles, a valley burning); and the camera where the view stands.
public static class BenchScene
{
    const string Holder = "the bench";
    const float Fov = 60f;

    static int Seed => SkyInScene.Handed.InScene != null ? SkyInScene.Handed.InScene.seed : 1;

    static float SeaLevel => SeaInScene.Handed.InScene != null ? SeaInScene.Handed.InScene.level : 0f;

    public static void Set(BenchView v, bool ownWeather = false)
    {
        double from = GameClock.TimeAsDouble;
        GameClock.AskSource(Holder, GameClock.Rank.Measurer, () => v.clock + (GameClock.TimeAsDouble - from));
        GameClock.AskSpeed(Holder, GameClock.Rank.Measurer, 1f);
        GameClock.MoveAheadTo(0.0);
        SetWeather(v, ownWeather);
        var helm = Object.FindFirstObjectByType<Helm>();
        if (helm != null)
        {
            helm.Aboard(v.aboard);
            if (helm.overview != null) helm.overview.enabled = false;
        }
        if (v.underWay) UnderSail();
        if (ValleyChemShown.Instance != null) ValleyChemShown.Instance.Watched = null;
        if (!v.aboard) Stand(v, Camera.main);
    }

    static void SetWeather(BenchView v, bool ownWeather)
    {
        if (SkyInScene.Handed.InScene is { } sky) sky.SetHour(v.hour);
        Weather(v.weather, v.ownSky, ownWeather);
    }

    public static void Weather(ViewWeather weather, bool ownSky = false, bool ownWeather = false)
    {
        var sky = SkyInScene.Handed.InScene;
        var sea = SeaInScene.Handed.InScene;
        if (sky != null)
        {
            sky.driveSea = false;
            sky.force = weather.Overhead && !ownSky ? weather.sky : null;
            sky.held = ownWeather || ownSky ? null : (at, into) => weather.Hold(sky.seed, at, into);
            sky.heldFog = weather.fog > 0f && !ownSky ? new Fog.Amounts { fog = weather.fog } : null;
        }
        if (sea != null) sea.weather = weather.Sea;
        CalmWater.held = weather.glass > 0f ? weather.glass : -1f;
        CalmWater.Again();
    }

    public static void ItsOwnWeather()
    {
        if (SkyInScene.Handed.InScene is { } sky)
        {
            sky.driveSea = true;
            sky.force = null;
            sky.held = null;
            sky.heldFog = null;
        }
        CalmWater.held = -1f;
        CalmWater.Again();
    }

    static void UnderSail()
    {
        foreach (var b in Every<Boat>.All)
        {
            if (b == null || !b.IsTheRaft) continue;
            b.Afloat.MakeFast(null, 0f);
            b.Afloat.Stir();
            b.Sail.set = 1f;
            b.steer = 0f;
        }
    }

    static void Stand(BenchView v, Camera cam)
    {
        if (v.arrive != null) Arriving(v, cam);
        else if (v.city > 0f) TowardTheCity(v, cam);
        else if (v.ship && OwnRafts.Instance != null && OwnRafts.Instance.LayShip() is { } ship) OnTheShip(v, cam, ship);
        else if (v.valley) InTheValley(v, cam);
        else if (v.place != null) AtAPlace(v, cam);
        else OverTheSea(v, cam);
    }

    static void Put(Camera cam, Vector3 at, Quaternion look)
    {
        cam.transform.SetPositionAndRotation(at, look);
        cam.fieldOfView = Fov;
    }

    static void Arriving(BenchView v, Camera cam)
    {
        var p = BenchViews.Arriving(v.arrive, Seed);
        var at = BenchViews.ArriveAt(p, BenchViews.From(v) + BenchViews.OffShore(v, p), SeaLevel);
        Put(cam, at, BenchViews.Toward(p, at));
    }

    static void TowardTheCity(BenchView v, Camera cam)
    {
        var city = BenchViews.NearestCityTo(Seed);
        var at = BenchViews.CityEye(city, v.city, SeaLevel);
        Put(cam, at, Quaternion.LookRotation(new Vector3(city.x - at.x, 0f, city.y - at.z)) * Quaternion.Euler(-BenchViews.CityLooksUp, 0f, 0f));
    }

    static void OnTheShip(BenchView v, Camera cam, Boat ship)
    {
        ship.Afloat.Settle();
        if (v.fire > 0 && ship.GetComponent<PatchesShown>() is { } patches) patches.LightAcrossDeck(v.fire, true);
        if (v.beside && ship.GetComponent<PatchesShown>() is { } side)
        {
            var hole = side.WaterlineAt(BenchViews.HoleAlong);
            if (v.holes > 0) side.BreakAround(hole, v.holes);
            var at = ship.transform.TransformPoint(hole + Vector3.right * BenchViews.BesideBy + Vector3.up * 0.8f);
            Put(cam, at, Quaternion.LookRotation(ship.transform.TransformPoint(hole) - at));
            return;
        }
        Put(cam, ship.transform.TransformPoint(ShipPlan.HelmEye), Quaternion.LookRotation(ship.transform.forward) * Quaternion.Euler(8f, 0f, 0f));
    }

    static void InTheValley(BenchView v, Camera cam)
    {
        var shown = ValleyChemShown.Instance;
        if (shown == null || !BenchPlaces.IsleLanding("valley", Seed, out _, out var shore, out var inward))
        {
            Debug.LogWarning("BENCH " + v.name + ": no valley isle or chemistry in this scene");
            return;
        }
        shown.Watched = shore;
        shown.Held = v.valleyWake;
        shown.Make();
        if (!v.valleyWake) shown.Step();
        var landing = shown.Valley.CellOf(shore);
        shown.Valley.MeadowNear(landing.x, landing.y, out var meadow);
        var fire = shown.Ground(meadow.x, meadow.y);
        if (v.valleyFire > 0f)
        {
            shown.Deed(() => shown.Valley.Light(meadow.x, meadow.y));
            shown.RunAhead(v.valleyFire);
        }
        var off = new Vector2(fire.x, fire.z) - inward * BenchViews.ValleyFireOff;
        var (ox, oy) = shown.Valley.CellOf(off);
        var eye = shown.Ground(ox, oy) + Vector3.up * BenchViews.ValleyEyeOver;
        Put(cam, eye, Quaternion.LookRotation(fire - eye));
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "BENCH {0}: the valley's meadow at cell {1},{2}; {3} chunks awake ({4} kept by fire), {5} cells burning after {6:0} s", v.name, meadow.x, meadow.y, shown.Valley.Awake, shown.Valley.KeptByFire, shown.Look.BurningCount, v.valleyFire));
    }

    static void AtAPlace(BenchView v, Camera cam)
    {
        int seed = Seed;
        BenchPlaces.Place(v.place, seed, out var at, out float yaw, out float pitch);
        Put(cam, at + Vector3.up * SeaLevel, Quaternion.Euler(-pitch, yaw, 0f));
        if (v.torch) StandATorch(cam.transform, yaw, seed);
        if (v.castles) BuildCastles(cam.transform, yaw, seed, SeaLevel);
    }

    static void OverTheSea(BenchView v, Camera cam)
    {
        var over = BenchPlaces.Over(v, Seed);
        float level = Mathf.Max(SeaLevel, IslandPlan.Home(Seed).Height(over));
        Put(cam, new Vector3(over.x, level + v.at.y, over.y), Quaternion.Euler(-v.pitch, v.yaw, 0f));
    }

    static void BuildCastles(Transform eye, float yaw, int seed, float level)
    {
        const int most = 6;
        var castles = Sandcastles.Instance;
        if (castles == null) return;
        castles.Clear();
        var wreck = IslandPlan.Wreck(seed);
        var turn = Quaternion.Euler(0f, yaw, 0f);
        int made = 0;
        for (float ahead = 3f; ahead < 14f && made < most; ahead += 0.5f)
            for (float side = -3f; side <= 3f && made < most; side += 1.5f)
            {
                var at = eye.position + turn * new Vector3(side, 0f, ahead);
                at.y = wreck.Height(new Vector2(at.x, at.z));
                if (at.y < level + 0.3f || at.y > level + 2.5f) continue;
                bool near = false;
                foreach (var h in castles.Book.heaps) near |= SandcastleBook.Flat(h.at, at) < 1.4f;
                if (near) continue;
                castles.Make(at, made % 3 != 2, yaw + made * 20f);
                made++;
            }
    }

    static void StandATorch(Transform eye, float yaw, int seed)
    {
        var things = LooseThings.Instance;
        var x = things != null ? things.Find(Torches.FirstId + Torches.OnPosts) : null;
        if (x == null || !x.TryGetComponent(out Torch torch)) return;
        var at = eye.position + Quaternion.Euler(0f, yaw, 0f) * new Vector3(0.9f, 0f, 2.4f);
        at.y = IslandPlan.Home(seed).Height(new Vector2(at.x, at.z)) + Torches.Length * 0.5f - Torches.SunkIn;
        things.Stand(x, -1, at, Torches.Upright(yaw));
        torch.Flame = 1f;
    }
}
