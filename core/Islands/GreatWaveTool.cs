// The great wave somebody calls from a beach of the home island, moment by moment, as the sea bench draws it (459): `great-wave <x> <z> <world> <seconds after the cast> [was]` prints, for an eye there, the words that lay the wave and the water it runs up with on the sea bench's sea (`--set ...`); `was` leaves the running up out.
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public static class GreatWaveTool
{
    const int Tps = 6;

    static string Set(string name, params Vector4[] v) => $"--set {name}=" + string.Join(",", v.SelectMany(q => new[] { q.x, q.y, q.z, q.w }).Select(n => n.ToString("0.#####", CultureInfo.InvariantCulture)));

    public static int Run(string[] args)
    {
        float N(int i) => float.Parse(args[i], CultureInfo.InvariantCulture);
        var eye = new Vector2(N(1), N(2));
        double world = N(3), cast = world - N(4);
        bool was = args.Length > 5 && args[5] == "was";
        PlanFacesFilled.Fill();
        var raised = new RaisedIsland(IslandPlan.MakeHome(1), 1);
        foreach (var step in RaisingStep.ByMake) if (step is GroundStep) step.Make(raised);
        float Land(Vector2 p) => BeachPlants.GroundAt(raised.heights, raised.n, raised.step, raised.plan.half, p - raised.plan.centre);
        var rules = StrikeRules.FromJson(File.ReadAllText(Path.Combine(SleepersTool.People, "..", "..", "StreamingAssets", "Chemistry", StrikeRules.FileName)));
        float Rises(Vector2 way) => Land(eye + way * 12f) - Land(eye - way * 12f);
        Vector2 back = -new Vector2(Rises(Vector2.right), Rises(Vector2.up)).normalized, aim = eye + back * 75f;
        var wave = RogueWave.Of(new MeteorCast(eye.x, eye.y, aim.x, aim.y, (long)(cast * Tps)), rules, Tps);
        var rise = new RingRise(wave);
        float shallow = (float)(rules.RogueShallowShare * wave.Length);
        var shore = SeaLandfall.Ahead(Land, aim, -back, 60f, 260f) ?? eye;
        var flood = SeaLandfall.Of(Land, shore, aim, shallow, 95f, (p, t) => (float)rise.HeightAt(p.x, p.y, t), cast, cast + 90.0, true, (float)wave.PhaseSpeed);
        rise.Drawn(world, out var place, out var crest, out var way);
        var f = wave.Focus;
        float taper = Mathf.Tan((float)((f.SectorDegrees - f.TaperDegrees) * Math.PI / 180.0)) / Mathf.Max(1e-6f, (float)way.tan);
        Vector4 none = Vector4.zero;
        Console.WriteLine(string.Join(" ", Set("_SeaRingCount", new Vector4(1f, 0f, 0f, 0f)).Replace(",0,0,0", ""),
            Set("_SeaRingPlaces", new Vector4((float)place.x, (float)place.z, (float)place.middle, (float)place.halfWidth), none, none, none),
            Set("_SeaRingCrests", new Vector4((float)crest.height, (float)crest.perMetre, (float)crest.shift, (float)f.BendRadius), none, none, none),
            Set("_SeaRingWays", new Vector4((float)way.x, (float)way.z, (float)way.tan, (float)way.waist), none, none, none),
            Set("_SeaRingMore", new Vector4(shallow, (float)f.BreaksOver, taper, (float)wave.FrontShare), none, none, none),
            Set("_SeaRingWhite", new Vector4(1f, 0f, 0f, 0f), none, none, none),
            Set("_SeaFlood", was ? none : new Vector4(flood.at.x, flood.at.y, flood.radius, flood.high)),
            Set("_SeaFloodSince", new Vector4((float)(world - flood.peaks), flood.DrawnBack(world), flood.breaks, flood.rolls)),
            Set("_SeaFloodWay", new Vector4(flood.seaward.x, flood.seaward.y, 0f, 0f))));
        Console.Error.WriteLine(string.Format(CultureInfo.InvariantCulture, "the line at {0:0.0}, {1:0.0}; breaks {2:0.0} m out at {3:0.0} s, at the line {4:0.0} s after the cast, {5:0.00} m", flood.at.x, flood.at.y, flood.breaks, flood.Breaks - cast, flood.peaks - cast, flood.high));
        return 0;
    }
}
