using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

// Where one stands at each place of the voyage when it is heard as one (all by ear): what is round the ears (walls, roofs, trees, the ground), the boat under them and how she is sailed, and whose living is heard, all laid as the game lays it: home's own village with its people, a great town's own crowd and its recordings, a hut's walls, a lane's, the arch's rock.
public static class AllByEar
{
    static readonly object gate = new();
    static HomeVillageAlive home;
    static LivingVillage lived;

    static void Home()
    {
        if (home != null) return;
        string People(string f) => File.ReadAllText(Path.Combine("unity/Assets/Boat/People", f));
        home = HomeVillageAlive.Of(IslandPlan.Home(1), new PeopleRows(People("people.txt"), People("parts.txt")), PersonFrame.Read(People("bodies.txt")), 3);
    }

    static float Shore(float inland) => inland < 0f ? Mathf.Max(inland * 0.06f, -30f) : 2.4f * (1f - Mathf.Exp(-inland / 14f));

    static EarScene Beach(float inland, Action<EarScene> trees = null)
    {
        var s = new EarScene { ground = q => Shore(q.y + inland) };
        trees?.Invoke(s);
        return s;
    }

    static void Stand(EarScene s, Groves.Kind kind, int many, Vector2 middle, float wide, float amount, int seed)
    {
        for (int i = 0; i < many; i++) s.groves.Add(kind, middle + new Vector2(Seeded.Unit(seed, i) - 0.5f, Seeded.Unit(seed + 1, i) - 0.5f) * wide, amount);
    }

    static Func<float, (Vector3, float)> Still(Vector3 at, float facing = 0f) => _ => (at, facing);

    public static void Dress(Voyage.Place p, OneSound.Banks banks)
    {
        lock (gate)
            switch (p.id)
            {
                case "waking":
                    p.land = new() { scene = Beach(9f, s => Stand(s, Groves.Kind.Palm, 7, new Vector2(4f, 13f), 16f, 3.5f, 11)) };
                    p.landEar = new Vector3(0f, Shore(9f) + 0.5f, 0f);
                    p.surfBearing = 150f;
                    p.land.walk = t => (new Vector3(0f, Shore(9f) + (t < 34f ? 0.4f : 1.6f), t < 38f ? 0f : -Mathf.Min((t - 38f) * 0.2f, 5f)), t < 38f ? 160f : 100f);
                    p.surfBearing = 20f;
                    break;
                case "building":
                    p.land = new() { scene = Beach(12f, s => Stand(s, Groves.Kind.Palm, 7, new Vector2(4f, 14f), 16f, 3.5f, 11)) };
                    p.landEar = new Vector3(0f, Shore(12f) + 1.6f, 0f);
                    p.land.walk = Still(p.landEar, 140f);
                    break;
                case "casting-off":
                    p.boat = new() { off = 100f, strength = 1.2f, set = t => t < 0f ? 0f : Mathf.Clamp01((t - 55f) / 7f), oars = t => t is > 20f and < 54f ? 1f : 0f };
                    break;
                case "crossing":
                    p.boat = new() { off = 110f, strength = 1.7f, heading = t => t is > 48f and < 54f ? 30f : 0f, turnsAt = 47f };
                    break;
                case "reef":
                    p.boat = new() { off = 110f, strength = 1.7f };
                    p.surfBearingAt = t => (float)(Math.Atan2(-60.0, 420.0 - 8.5 * t) * 180.0 / Math.PI);
                    p.reefWide = 40f;
                    break;
                case "wood":
                    p.land = new() { scene = new EarScene { ground = q => 24f + 0.05f * q.y }, walk = t => (new Vector3(0f, 25.6f, t < 4f ? 0f : Mathf.Min((t - 4f) * 1.3f, 20.8f)), 0f) };
                    Stand(p.land.scene, Groves.Kind.Leaf, 130, new Vector2(0f, 30f), 90f, 5f, 21);
                    Stand(p.land.scene, Groves.Kind.Palm, 12, new Vector2(-26f, -8f), 26f, 3.5f, 23);
                    Stand(p.land.scene, Groves.Kind.Grass, 20, new Vector2(0f, 4f), 30f, 0.5f, 25);
                    p.onto = _ => FootOn.Leaves;
                    break;
                case "home":
                case "walk":
                    HomeGround(p);
                    break;
                case "hut":
                    Hut(p);
                    break;
                case "anchored":
                    p.boat = new() { off = 20f, strength = 0.35f, gusts = 0f, swell = 0.3f, moored = true, set = _ => 0f };
                    break;
                case "below":
                    p.boat = new() { ship = true, below = true, off = 70f, strength = 1.6f, set = _ => 0.8f };
                    var hold = new EarScene { ground = _ => -30f };
                    hold.Box(-2.6f, 0.2f, -7f, 2.6f, 0.4f, 7f, Stuff.Wood).Box(-2.8f, 0.2f, -7f, -2.6f, 3f, 7f, Stuff.Wood).Box(2.6f, 0.2f, -7f, 2.8f, 3f, 7f, Stuff.Wood);
                    hold.Box(-2.8f, 0.2f, -7.2f, 2.8f, 3f, -7f, Stuff.Wood).Box(-2.8f, 0.2f, 7f, 2.8f, 3f, 7.2f, Stuff.Wood).Box(-2.8f, 2.6f, -7f, 2.8f, 2.8f, 4f, Stuff.Wood).Box(-2.8f, 2.6f, 5.2f, 2.8f, 2.8f, 7f, Stuff.Wood);
                    p.land = new() { scene = hold, rides = true };
                    p.landEar = new Vector3(0.6f, 1.4f, 0.5f);
                    break;
                case "gale":
                    p.boat = new() { ship = true, off = 40f, strength = 5f, gusts = 0.95f, set = t => t < 18f ? 0.3f : 0f };
                    break;
                case "market":
                case "lane":
                    City(p, banks);
                    break;
                case "arch":
                    p.boat = new() { off = 60f, strength = 1.3f, from = new Vector3(8f, 0f, -75f), oars = t => t is > 8f and < 40f ? 1f : 0f, set = _ => 0.6f };
                    var arch = new EarScene { ground = _ => -30f };
                    arch.Box(-75f, -5f, -26f, -46f, 80f, 26f, Stuff.Stone).Box(46f, -5f, -26f, 75f, 80f, 26f, Stuff.Stone).Box(-16f, 65f, -26f, 16f, 80f, 26f, Stuff.Stone);
                    for (int i = 0; i < 5; i++) arch.Box(-46f + 6f * i, 40f + 5f * i, -26f, -40f + 6f * i, 80f, 26f, Stuff.Stone).Box(46f - 6f * i, 40f + 5f * i, -26f, 40f - 6f * i, 80f, 26f, Stuff.Stone);
                    arch.breaks = q => Mathf.Abs(Mathf.Abs(q.x) - 44f) < 2f && Mathf.Abs(q.y) < 27f;
                    p.land = new() { scene = arch, line = true };
                    break;
            }
    }

    static void HomeGround(Voyage.Place p)
    {
        Home();
        var plan = home.plan;
        lived = LivingVillage.Home(home);
        var place = lived;
        float Ground(Vector2 q) => plan.Ground(q);
        Vector2 middle = plan.site.middle, sea = plan.site.toSea, across = new(-sea.y, sea.x);
        var scene = new EarScene { ground = Ground, breaks = q => Ground(q) is > -0.7f and < -0.05f };
        Stand(scene, Groves.Kind.Palm, 10, middle + sea * 24f + across * 10f, 34f, 3.5f, 31);
        Stand(scene, Groves.Kind.Palm, 6, middle - sea * 14f, 26f, 3.5f, 33);
        Stand(scene, Groves.Kind.Leaf, 110, middle - sea * 85f, 80f, 5f, 35);
        float from = home.SecondsAt(p.hour);
        p.land = new() { scene = scene, line = true, living = lived, clock = from, strength = 0.8f };
        p.land.stand = t =>
        {
            float s = from + (float)t;
            place.Stands(home.life.people.ConvertAll(q => home.life.Now(q, s)), s);
        };
        p.land.speakers = (_, into) => LivingTalk.Of(place, place.Persons, into);
        float toFire = Mathf.Atan2(-sea.x, -sea.y) * Mathf.Rad2Deg;
        Vector3 On(Vector2 q, float up) => new(q.x, Mathf.Max(Ground(q), 0f) + up, q.y);
        if (p.id == "home")
        {
            p.landEar = On(middle - sea * 3.1f, 0.75f);
            p.land.walk = Still(p.landEar, toFire + 180f);
            Fires(p, On(middle, 0.4f), 1f);
            return;
        }
        Vector2 At(float t) => middle + sea * (47f - 1.35f * Mathf.Clamp(t - 1f, 0f, 78f)) + across * (2.6f * Mathf.Exp(-Mathf.Pow((t - 36f) / 8f, 2f)));
        p.land.walk = t => (On(At(t), 1.6f), toFire);
        p.onto = t =>
        {
            float high = Ground(At((float)t)), up = Vector2.Dot(At((float)t) - middle, -sea);
            return high < 0.6f ? FootOn.WetSand : up < -16f ? FootOn.Sand : up < 24f ? FootOn.Earth : up < 48f ? FootOn.Grass : FootOn.Leaves;
        };
        Fires(p, On(middle, 0.4f), 1f);
    }

    static void Fires(Voyage.Place p, Vector3 at, float size)
    {
        var said = p.more;
        p.more = s =>
        {
            said?.Invoke(s);
            var fires = s.all.Where(h => h.group == "Fire" && h.loops).ToList();
            foreach (var f in fires) s.all.Remove(f);
            float loud = WorldRecipes.FireLevel * size * Truly.Share("Fire");
            var h = s.Loop("Fire", s.clips.Get("fire"), _ => loud, null, true);
            (h.near, h.far, h.fixedPlace, h.placed) = (1.5f * size, 70f * size, true, at);
        };
    }

    static void Hut(Voyage.Place p)
    {
        var s = new EarScene { ground = q => Shore(q.y + 75f) };
        s.Box(-3.6f, 0f, -3.6f, -3.4f, 4.9f, 3.6f, Stuff.Thatch).Box(3.4f, 0f, -3.6f, 3.6f, 4.9f, 3.6f, Stuff.Thatch).Box(-3.6f, 0f, -3.6f, 3.6f, 4.9f, -3.4f, Stuff.Thatch);
        s.Box(-3.6f, 0f, 3.4f, -0.5f, 4.9f, 3.6f, Stuff.Thatch).Box(0.5f, 0f, 3.4f, 3.6f, 4.9f, 3.6f, Stuff.Thatch).Box(-0.5f, 4.2f, 3.4f, 0.5f, 4.9f, 3.6f, Stuff.Thatch);
        s.Box(-4.2f, 4.9f, -4.2f, 4.2f, 5.2f, 4.2f, Stuff.Thatch);
        Stand(s, Groves.Kind.Palm, 8, new Vector2(4f, 24f), 20f, 3.5f, 41);
        p.land = new() { scene = s };
        p.landEar = new Vector3(0f, 2.4f + 1.1f, -0.6f);
        p.land.walk = Still(p.landEar);
    }

    static void City(Voyage.Place p, OneSound.Banks banks)
    {
        var (city, crowd, shape) = LivingScenes.City("cap");
        var town = crowd.town;
        bool lane = p.id == "lane";
        var at = LivingScenes.Stand(town, lane ? "lane" : "market", city);
        float High(Vector2 q) => shape.Height(q, out _, out _);
        var ear = new Vector3(at.x, Mathf.Max(0f, High(at)) + 1.6f, at.y);
        float floor = ear.y - 1.6f;
        var scene = new EarScene { ground = q => High(q), under = _ => Stuff.Stone };
        void Wall(float x0, float z0, float x1, float z1, float high) => scene.Box(at.x + x0, floor - 1f, at.y + z0, at.x + x1, floor + high, at.y + z1, Stuff.Stone);
        if (lane)
        {
            Wall(-9f, -26f, -1.7f, 24f, 5.5f);
            Wall(1.7f, -20f, 9f, 9f, 5f);
            Wall(1.7f, 12f, 9f, 30f, 6f);
        }
        else
        {
            Wall(-26f, -22f, -15f, 20f, 6f);
            Wall(16f, -20f, 27f, 6f, 7f);
            Wall(-12f, 17f, 22f, 26f, 6f);
        }
        var living = new LivingCity(crowd, q => Mathf.Max(0f, High(q))) { day = 3, Hour = p.hour };
        float secondsAnHour = (float)(crowd.folk.settings.daySeconds / 24.0), from = WalkedTime.Clock(p.hour) * secondsAnHour;
        p.landEar = ear;
        p.land = new()
        {
            scene = scene, living = living, clock = 40000.0, walk = Still(ear), stand = t => living.Hour = WalkedTime.Sky((from + (float)t) / secondsAnHour), speakers = (clock, into) => living.Speakers(clock, into),
            town = TownSounds.Read(File.ReadAllText("unity/Assets/Resources/TownSound/cap-landing.json")), townEar = lane ? new Vector3(300f, 11f, 236f) : new Vector3(297f, 10.4f, 187f),
        };
        p.onto = _ => FootOn.Earth;
    }
}
