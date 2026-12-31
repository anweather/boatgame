using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// The places of the tour that records the shaders' forms (tools/measure/play/forms-tour.mjs), as words any scripted player takes (ScriptedPlayer): place <name> says that what is drawn from here on is that place's (FormsRecorded), round <seconds> looks once about, level, up and down; isles <seconds> stands on the island nearest home of every kind there is and on the dinosaurs', off its shore, on its shore and inland; river <seconds> goes up the valley isle's river from the sea to its spring; castle-isle <seconds> goes to every place of the island with the Japanese castle. Whatever cannot be reached says NOT, and the tour goes on.
public static class FormsTour
{
    const float StandsWithin = 150f, Settles = 3f, High = 60f, Afoot = 1.7f, OverTheSea = 2.5f, Off = 250f, ShoreStep = 8f, Aside = 7f;

    const string Wild = "dinosaurs";

    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static IEnumerator Deed(string[] w, System.Action<string> say) => w[0] switch
    {
        "place" => Place(w[1], say),
        "round" => Round(Seconds(w)),
        "isles" => Isles(Seconds(w), say),
        "river" => River(Seconds(w), say),
        "castle-isle" => CastleIsle(Seconds(w), say),
        _ => null,
    };

    static float Seconds(string[] w) => float.Parse(w[1], Inv);

    static IEnumerator Place(string name, System.Action<string> say)
    {
        say("PLACE " + name);
        FormsRecorded.At(name);
        yield return null;
    }

    static IEnumerator Round(float seconds)
    {
        var s = Sailor.Mine;
        float from = GameClock.RealSeconds;
        s.TestLook(() =>
        {
            float share = Mathf.Clamp01((GameClock.RealSeconds - from) / seconds);
            return s.view.transform.position + Quaternion.Euler(-25f * Mathf.Sin(share * 4f * Mathf.PI), share * 360f, 0f) * Vector3.forward * 50f;
        });
        yield return GameClock.WaitReal(seconds);
        s.TestLook(null);
    }

    static float Floor(Vector2 at) => Physics.Raycast(new Vector3(at.x, 400f, at.y), Vector3.down, out var hit, 500f, ~0, QueryTriggerInteraction.Ignore) ? Mathf.Max(hit.point.y + Afoot, OverTheSea) : OverTheSea;

    static IEnumerator Stood(Vector2 at, Vector2 toward, float seconds)
    {
        var eye = new Vector3(at.x, Floor(at), at.y);
        CityStandMeasured.FlyTo(eye, new Vector3(toward.x, eye.y + 1f, toward.y));
        yield return GameClock.WaitReal(Settles);
        yield return Round(seconds);
    }

    static bool Stands(Vector2 centre)
    {
        foreach (var r in Islands.Instance.Raised)
            if ((new Vector2(r.Centre.x, r.Centre.z) - centre).sqrMagnitude < 1e4f) return r.Stands && Islands.Instance.ShowsNear(r.plan);
        return false;
    }

    static IEnumerator Raised(Vector2 centre)
    {
        CityStandMeasured.FlyTo(new Vector3(centre.x, High, centre.y), new Vector3(centre.x + 100f, 0f, centre.y));
        double until = GameClock.RealSeconds + StandsWithin;
        while (!Stands(centre) && GameClock.RealSeconds < until) yield return null;
        yield return GameClock.WaitReal(Settles);
    }

    static IEnumerator Isles(float seconds, System.Action<string> say)
    {
        int seed = Islands.Instance.seed;
        var nearest = new SortedDictionary<string, PlacedIsland>(System.StringComparer.Ordinal);
        var home = World.HomeCentre;
        var (placed, sites) = IslandHomes.World(seed);
        foreach (var p in placed)
        {
            string kind = sites.GrantOf(p) == SiteGrant.Wild ? Wild : p.recipe.biome.id;
            if (!nearest.TryGetValue(kind, out var had) || (p.centre - home).sqrMagnitude < (had.centre - home).sqrMagnitude) nearest[kind] = p;
        }
        foreach (var (kind, p) in nearest)
        {
            yield return Place("isle-" + kind, say);
            yield return Raised(p.centre);
            if (!Stands(p.centre))
            {
                say("NOT raised: the island of " + kind);
                continue;
            }
            var way = (home - p.centre).normalized;
            float shore = Shore(p.centre, way);
            yield return Stood(p.centre + way * (shore + Off), p.centre, seconds);
            yield return Stood(p.centre + way * (shore - ShoreStep), p.centre, seconds);
            yield return Stood(p.centre + way * (shore * 0.5f), p.centre, seconds);
            say(string.Format(Inv, "stood on the island of {0} at {1:0} {2:0}", kind, p.centre.x, p.centre.y));
        }
    }

    static float Shore(Vector2 centre, Vector2 way)
    {
        float last = 0f;
        for (float r = 0f; r < 3000f; r += ShoreStep)
            if (Floor(centre + way * r) > OverTheSea) last = r;
        return last;
    }

    static IEnumerator River(float seconds, System.Action<string> say)
    {
        var isle = IslandPlan.Valley(Islands.Instance.seed);
        if (isle == null)
        {
            say("NOT at the river: this world has no valley isle");
            yield break;
        }
        yield return Place("valley", say);
        yield return Raised(isle.centre);
        if (!Stands(isle.centre)) say("NOT raised: the valley isle");
        var spots = new (string name, Vector2 at, Vector2 toward)[]
        {
            ("off the mouth", ValleyRiver.Mouth + new Vector2(110f, -60f), ValleyRiver.Mouth), ("the mouth", ValleyRiver.Mouth, ValleyRiver.Lake), ("the lake", ValleyRiver.Lake, ValleyRiver.End),
            ("the riffles", new Vector2(90f + Aside, -12f), ValleyRiver.End), ("the falls", new Vector2(100f + Aside, 168f), ValleyRiver.End), ("the spring", ValleyRiver.Spring + new Vector2(Aside, 0f), ValleyRiver.End),
            ("the ridge", new Vector2(0f, 0f), ValleyRiver.Spring),
        };
        foreach (var (name, at, toward) in spots)
        {
            yield return Stood(isle.centre + at, isle.centre + toward, seconds);
            say("stood at " + name + " of the valley isle");
        }
    }

    static IEnumerator CastleIsle(float seconds, System.Action<string> say)
    {
        if (CastleStandsIn.Of(IslandWorld.Current, Islands.Instance.seed) is not { } isle)
        {
            say("NOT at the castle island: none stands in this world");
            yield break;
        }
        yield return Raised(isle.centre);
        if (!Stands(isle.centre)) say("NOT raised: the castle island");
        yield return Stood(isle.centre + new Vector2(CastleStandsIn.BeforeTheGate.x, CastleStandsIn.BeforeTheGate.z), isle.centre, seconds);
        foreach (var p in CastleIslesHanded.Whole.land.plan.places)
        {
            yield return Stood(isle.centre + p.at, isle.centre + CastleIslePlan.Keep, seconds);
            say("stood at the castle island's " + p.name);
        }
    }
}
