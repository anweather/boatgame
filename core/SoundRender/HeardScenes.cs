using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// The page's sounds (what one hears): each new sound alone in the place it belongs to, twice or three times as no two are alike, and three scenes of a minute each: the dinosaurs' island at dusk, laid by hand at the herd's own pace and the pack's own waits; the night on the hill, from the great storm's own hours and the very seconds the village's houses go in it (HomeVillageRuin, HomeRuinHeard); the first landing, by the people's own pace. Each scene's lines in words are scenes.txt.
public static class HeardScenes
{
    static HeardThing At(string name, Vector3 at, float loud = 1f, float pitch = 1f, float late = 0f) => new() { name = name, at = at, loud = loud, pitch = pitch, late = late };

    static Vector3 Off(float bearing, float metres, float up = 0f) => new(Mathf.Sin(bearing * Mathf.Deg2Rad) * metres, up, Mathf.Cos(bearing * Mathf.Deg2Rad) * metres);

    sealed class One
    {
        public string file, title, says;
        public Func<HeardScene> make;
        public float louder = 1.6f;
    }

    static HeardScene Alone(HearingPlace place, float seconds, params (double when, HeardThing h)[] all)
    {
        var s = new HeardScene(seconds).Under(place);
        foreach (var (when, h) in all) s.Here(when, h, null);
        return s;
    }

    static IEnumerable<One> Sounds()
    {
        yield return new One { file = "tread", make = () => Treads(12f, null, new[] { 1f, 4.4f, 7.8f }, 130f, 90f) };
        yield return new One { file = "pool", make = () => Alone(HearingPlace.JungleDusk, 7f, (0.8, At(HeardHere.Pool, Off(20f, 2f))), (3.4, At(HeardHere.Pool, Off(20f, 2f), 0.8f, 0.94f))) };
        yield return new One { file = "ferns", make = Ferns };
        yield return new One { file = "birds-silent", make = Silence };
        yield return new One { file = "seals", make = () => Alone(HearingPlace.SeaDay, 15f, (0.8, At(HeardHere.SealBreath, Off(40f, 18f))), (3.2, At(HeardHere.SealMoan, Off(48f, 60f))), (7.2, At(HeardHere.SealBreath, Off(52f, 20f), 0.9f, 1.08f)), (9.4, At(HeardHere.SealMoan, Off(38f, 70f), 0.9f, 0.9f))) };
        yield return new One { file = "canoe", make = () => Alone(HearingPlace.SeaDay, 14f, (0.8, At(HeardHere.Canoe, Off(-40f, 24f))), (4.6, At(HeardHere.Canoe, Off(-40f, 22f), 0.8f, 1.05f)), (7f, At(HeardHere.Canoe, Off(-38f, 20f), 1f, 0.95f)), (11f, At(HeardHere.Canoe, Off(-36f, 18f)))) };
        yield return new One { file = "cask", make = () => Alone(HearingPlace.SeaDay, 13f, (0.6, At(HeardHere.CaskRolls, Off(60f, 7f))), (4.4, At(HeardHere.CaskBumps, Off(80f, 2.5f))), (7.6, At(HeardHere.CaskBumps, Off(80f, 2.5f), 0.8f, 1.06f)), (10.6, At(HeardHere.CaskBumps, Off(80f, 2.5f)))) };
        yield return new One { file = "mast", make = () => Alone(HearingPlace.SeaDay, 17f, (0.8, At(HeardHere.Mast, Off(10f, 45f))), (9.4, At(HeardHere.Mast, Off(10f, 42f), 0.9f, 1.06f))) };
        yield return new One { file = "roofs", louder = 1.2f, make = Roofs };
        yield return new One { file = "morning", louder = 2.6f, make = Morning };
        yield return new One { file = "plank", make = Plank };
        yield return new One { file = "asleep", louder = 3f, make = Asleep };
        yield return new One { file = "mallets", make = () => Mallets(new HeardScene(11f).Under(HearingPlace.HomeDay), 0.6, 10.5, false) };
        yield return new One { file = "coins", make = () => Alone(HearingPlace.SquareNight, 8f, (0.7, At(HeardHere.OneCoin, new Vector3(0.1f, -0.4f, 0.4f))), (2.8, At(HeardHere.FewCoins, new Vector3(0.1f, -0.4f, 0.4f))), (5.4, At(HeardHere.FewCoins, new Vector3(-0.1f, -0.4f, 0.4f), 1f, 0.95f))) };
        yield return new One { file = "frogs", make = Frogs };
    }

    static HeardScene Treads(float seconds, HeardScene on, float[] whens, float from, float to)
    {
        var s = on ?? new HeardScene(seconds).Under(HearingPlace.JungleDusk);
        for (int k = 0; k < whens.Length; k++) Tread(s, whens[k], Off(-50f + 12f * k, Mathf.Lerp(from, to, k / (float)(whens.Length - 1))), k, false);
        return s;
    }

    static void Tread(HeardScene s, double when, Vector3 foot, int k, bool words)
    {
        float metres = foot.magnitude, own = Seeded.Unit(1634, k, 3);
        s.Here(when, At(HeardHere.Tread, foot, 1f, 0.92f + 0.16f * own), words ? metres > DinosaurVoices.StepFar ? "a low push in the ground, nothing else with it" : "a push in the ground" : null);
        if (metres < DinosaurVoices.StepFar) s.Asked(when + metres / HeardHere.SoundSpeed, DinosaurVoices.Step, foot, 0.85f, 0.94f + 0.12f * own, 16f, DinosaurVoices.StepFar, words ? "a great foot set down, a moment after the push" : null);
        float felt = LongNecks.Felt(metres, 2f, 150f);
        if (felt > DinosaurVoices.PoolFrom && k % 2 == 0) s.Here(when + metres / HeardHere.RockSpeed, At(HeardHere.Pool, Off(25f, 2f), Mathf.Lerp(0.35f, 1f, Mathf.Clamp01(felt * 2f)), 0.9f + 0.2f * own), words ? "the rain in a hollow of the path shivers" : null);
    }

    static HeardScene Ferns()
    {
        var s = new HeardScene(12f).Under(HearingPlace.JungleDusk);
        Click(s, 0.8, 0, -60f, 70f, false);
        Click(s, 6.4, 1, 80f, -20f, false);
        return s;
    }

    static void Click(HeardScene s, double when, int who, float bearing, float other, bool words)
    {
        s.Asked(when + 0.06, DinosaurVoices.Click, Off(bearing, 20f), 0.75f, 0.9f + 0.1f * who, 10f, DinosaurVoices.ClickFar, words ? "something clicks three times, dry and quick" : null);
        s.Here(when, At(HeardHere.Ferns, Off(other, 13f), 0.9f, 1f, DinosaurVoices.FernsAfter + 0.4f * who), words ? "ferns are drawn aside and close again" : null);
    }

    static HeardScene Silence()
    {
        const float hush = 9f, seconds = 34f;
        var place = new HearingPlace { name = "among the birds", wind = 7f, waves = 1f, surf = 180f, grass = 0.9f };
        var s = new HeardScene(seconds).Under(place);
        var murmur = HereRecipes.Rookery.Looped();
        var told = new ColonyHush { silent = hush, flat = hush + 8, rises = 26.0 };
        var track = new Track(seconds).Loop(murmur, t => BirdsMurmur.Now(12f, told, t, 0f), _ => 1f);
        s.Laid(0.0, track.data, Off(0f, 40f), 1f, 1f, null);
        var cries = WorldRecipes.CriesPlayed.Select(r => r.Once()).ToArray();
        for (int k = 0; k < 18; k++) s.Laid(0.3 + 0.5 * k + 0.3 * Seeded.Unit(1633, k, 1), cries[k % 2], Off(360f * Seeded.Unit(1633, k, 2), 25f + 90f * Seeded.Unit(1633, k, 4), 15f), WorldRecipes.CryLevel * WhaleHeard.Fall(25f + 90f * Seeded.Unit(1633, k, 4), 4f, 260f), 0.9f + 0.2f * Seeded.Unit(1633, k, 5), null);
        s.Asked(hush, "Legend: hush", Off(0f, 60f), 0.6f, 1f, 160f, 900f, null);
        s.Asked(25.0, "Legend: first bird", Off(-30f, 60f), 0.75f, 1f, 60f, 900f, null);
        return s;
    }

    static HeardScene Morning()
    {
        var s = new HeardScene(16f).Under(HearingPlace.Morning);
        for (int k = 0; k < 13; k++) s.Here(0.4 + 1.15 * k + 0.7 * Seeded.Unit(1630, k, 1), At(HeardHere.Drips, Off(-120f + 240f * Seeded.Unit(1630, k, 2), 2.5f + 5f * Seeded.Unit(1630, k, 3)), 0.5f + 0.5f * Seeded.Unit(1630, k, 4), 0.8f + 0.5f * Seeded.Unit(1630, k, 5)), null);
        s.Here(7.5, At(HeardHere.Settles, Off(35f, 14f)), null);
        return s;
    }

    static HeardScene Plank()
    {
        var told = new PeopleCarried();
        int[] order = { HomeCast.Nel, HomeCast.Pogok, HomeCast.Vikir, HomeCast.Neth, HomeCast.Sukir };
        for (int k = 0; k < order.Length; k++) told.people[order[k]] = new CarriedOne { where = CarriedAt.Boarding, gate = 0.6 + PeopleCarried.GangwayApart * k };
        var s = new HeardScene(12f).Under(HearingPlace.BeachDay);
        var heard = new List<HeardThing>();
        for (double t = 0.0; t < 12.0; t += 1.0 / 60.0)
        {
            AboardHeard.Plank(told, new Vector3(-2f, -0.6f, 5f), new Vector3(2.4f, 1f, 6f), t, t + 1.0 / 60.0, heard);
            foreach (var h in heard) s.Here(t, h, null);
            heard.Clear();
        }
        return s;
    }

    static HeardScene Asleep()
    {
        var s = new HeardScene(18f).Under(HearingPlace.DeckNight);
        Sleepers(s, 0.0, 18.0, Vector3.zero, false);
        s.Here(8.0, At(HeardHere.Cable, Off(-20f, 11f)), null);
        return s;
    }

    static void Sleepers(HeardScene s, double from, double to, Vector3 off, bool words)
    {
        for (int k = 0; k < 4; k++)
        {
            float every = AboardHeard.BreathEvery + 0.5f * Seeded.Unit(k, 7243);
            for (long n = 0; n < 8; n++)
            {
                double when = Uneven.When(1631 + k, n, every, 0.14f);
                if (when >= from && when < to) s.Here(when, At(HeardHere.Asleep, off + Off(-70f + 45f * k, 1.1f + 0.2f * k), 0.7f + 0.3f * Uneven.Of(1631 + k, n, 1), 0.9f + 0.25f * Seeded.Unit(k, 7244)), words ? "a child breathes, asleep" : null);
            }
        }
    }

    static HeardScene Mallets(HeardScene s, double from, double to, bool words)
    {
        for (int who = 0; who < 2; who++)
            for (int n = 0; from + who * 0.37 + n < to; n++)
            {
                if (who == 1 && n % 7 > 4) continue;
                var blow = ActsHeard.Blow(1631, who, n, Off(who == 0 ? 30f : 48f, who == 0 ? 34f : 41f), Quaternion.identity);
                s.Here(from + who * 0.37 + n, blow, words && n == 0 ? who == 0 ? "a mallet on a post, a blow a second, on to the end" : "another mallet beside it, that falls between the first one's blows and rests now and then" : null);
            }
        return s;
    }

    static HeardScene Frogs()
    {
        var s = new HeardScene(16f).Under(HearingPlace.BankNight);
        for (int k = 0; k < 7; k++)
        {
            float every = 0.72f + 0.3f * Seeded.Unit(246, k, 10), small = Seeded.Unit(246, k, 12);
            for (int n = 0; n * every < 16f; n++)
            {
                double when = 0.3 + n * every + 0.4 * Seeded.Unit(246, k, 11);
                bool bout = Seeded.Unit(246, k, (int)(when / 7.0), 25) < 0.72f, near = k < 3 && when > 9.0;
                if (bout && !near && when < 15.8) s.Here(when, At(HeardHere.Frog, Off(-80f + 26f * k, 6f + 2.2f * k), 0.55f + 0.45f * Seeded.Unit(246, k, n, 1), Mathf.Lerp(0.82f, 1.24f, small) * (0.98f + 0.04f * Seeded.Unit(246, k, n, 2))), null);
            }
        }
        return s;
    }

    static HomeVillageRuin ruin;

    static HomeVillageRuin Ruin
    {
        get
        {
            var plan = HomeIslandGround.Made.Plan;
            return ruin ??= HomeVillageRuin.Of(plan, new HomeRuinStorm { way = -plan.site.toSea, wind = RuiningStorm.WindSpeed });
        }
    }

    static void Storm(HeardScene s, double starts, float from, float to, bool words)
    {
        var r = Ruin;
        var ear = new Vector3(r.refuge.x, r.plan.Ground(r.refuge) + 1.2f, r.refuge.y);
        var ahead = r.plan.site.middle - r.refuge;
        var turned = Quaternion.Euler(0f, -Mathf.Atan2(ahead.x, ahead.y) * Mathf.Rad2Deg, 0f);
        var heard = new List<HeardThing>();
        for (float t = from; t < to; t += 0.1f)
        {
            HomeRuinHeard.Between(r, t, t + 0.1f, heard);
            foreach (var h in heard)
            {
                var there = h;
                there.at = turned * (h.at - ear);
                s.Here(starts + t - from, there, words ? h.name == HeardHere.RoofLifts ? "thatch worries, flaps and is gone" : h.name == HeardHere.RoofTears ? "rafters tear out, one after another" : "a whole house leans, cracks and goes down" : null);
            }
            heard.Clear();
        }
    }

    static HeardScene Roofs()
    {
        var s = new HeardScene(26f).Under(HearingPlace.Hill, t => 35f * StormShape.Default.Blow(13f + (float)t));
        Storm(s, 0.0, 13f, 39f, false);
        return s;
    }

    static HeardScene Dusk()
    {
        var s = new HeardScene(62f).Under(HearingPlace.JungleDusk);
        for (int k = 0; k < 20; k++)
        {
            if (k == 0) s.Always(0.0, "all the while: a light wind in leaves, and surf a long way off");
            float t = 2f + 1.9f * k + 0.25f * Seeded.Unit(1634, k, 9), x = -230f + 25f * k;
            Tread(s, t, new Vector3(x, 0f, k < 10 ? 120f - 7.5f * k : 45f + 9f * (k - 10)), k, true);
        }
        Click(s, 41.5, 0, -100f, 60f, true);
        Click(s, 45.5, 2, 110f, -30f, true);
        foreach (int k in new[] { 0, 1, 2 }) s.Asked(59.0 + 0.12 * k, DinosaurVoices.Rush, Off(-100f + 100f * k, 14f), 0.8f, 0.92f + 0.08f * k, 8f, 90f, k >= 0 ? "running feet, close, and breath let out" : null);
        return s;
    }

    static HeardScene Night()
    {
        const float from = 648f;
        var s = new HeardScene(62f).Under(HearingPlace.Hill, t => 35f * StormShape.Default.Blow(from + (float)t), null, t => StormShape.Default.Rain(from + (float)t));
        s.Always(0.0, "almost no wind, no rain; heavy surf a long way off");
        s.Always(StormShape.Default.EyeTo - from + 4f, "the wind comes, and rain with it, louder by the second");
        s.Always(StormShape.Default.EyeTo - from + 32f, "wind and rain at their full height, and so to the end");
        Storm(s, 0.0, from, from + 62f, true);
        return s;
    }

    static HeardScene Landing()
    {
        const float next = 44f;
        var s = new HeardScene(62f).Under(HearingPlace.HomeDay, null, t => Mathf.Clamp01(Mathf.Abs((float)t - next) / 1.2f));
        s.Here(2.5, At(HeardHere.Cable, Off(-25f, 34f)), "a ship takes up on her cable and lets it go");
        for (int who = 0; who < 9; who++)
        {
            double from = 5.0 + 3.7 * who + 2.4 * Seeded.Unit(1631, who, 7);
            if (who == 0) s.Always(0.0, "all the while: a light wind, small waves on sand near by");
            float bearing = -38f + 9f * (who % 5), small = who % 3 == 1 ? 1f : 0f;
            for (int step = 0; step < 9; step++)
            {
                float deep = Mathf.Lerp(0.7f, 0.05f, step / 8f);
                var at = Vector3.Lerp(Off(bearing, 22f), Off(bearing * 0.5f + 40f, 6f), step / 8f);
                s.Here(from + step * (0.62 - 0.12 * small), At(HeardHere.Shallows, at, Mathf.Lerp(0.55f, 1f, Mathf.Clamp01(deep / 0.6f)) * (0.75f + 0.25f * Seeded.Unit(who, step, 7245)), Mathf.Lerp(1.2f, 0.85f, Mathf.Clamp01(deep / 0.8f)) * (1f + 0.12f * small)), step == 3 ? $"{(small > 0f ? "a child" : "somebody")} wades in from the ship, the water shallower at every step" : null);
            }
        }
        s.Always(next, "a short silence, and then the same place again, by its wind and waves");
        s.Here(24.0, At(HeardHere.Cable, Off(-25f, 34f), 0.8f, 1.06f), "the ship at her cable again");
        Mallets(s, next + 1.6, 61.0, true);
        return s;
    }

    public static readonly (string file, string title, Func<HeardScene> make, float louder)[] Three =
    {
        ("scene-dusk", "The dinosaurs' island at dusk: one stands on the small path under the trees, a hollow with rain in it at one's feet.", Dusk, 1.25f),
        ("scene-hill", "The night on the hill: one sits in the grass among the others, the village below in the dark, in the still middle of the storm, just before the wind comes back.", Night, 1.1f),
        ("scene-landing", "The first landing: one stands on the sand of the new home, the ship at anchor off the beach; and after the short silence, the same spot the next day.", Landing, 1.6f),
    };

    public static void Write(string folder)
    {
        _ = Ruin;
        var told = new string[Three.Length];
        var jobs = Sounds().Select(o => (Action)(() => o.make().Write(Path.Combine(folder, o.file + ".mp3"), o.louder))).ToList();
        for (int k = 0; k < Three.Length; k++)
        {
            int at = k;
            jobs.Add(() =>
            {
                var s = Three[at].make();
                told[at] = s.Told(Three[at].title) + FormattableString.Invariant($"\n  (loudest sample {s.Loudest * Three[at].louder:0.00})");
                s.Write(Path.Combine(folder, Three[at].file + ".mp3"), Three[at].louder);
            });
        }
        Parallel.ForEach(jobs, new ParallelOptions { MaxDegreeOfParallelism = 4 }, j => j());
        File.WriteAllText(Path.Combine(folder, "scenes.txt"), string.Join("\n\n", told) + "\n");
        Console.WriteLine(string.Join("\n\n", told));
    }
}
