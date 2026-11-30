// Sailing's quick run without Unity (T16): `dotnet run --project core/Sailing -c Release -- [trip] [calm] [swell] [way] [cross] [roll] [ship] [course] [oars] [weather] [limit]` (or `leg <seed> <out|home> <craft> [<world>]`, one crossing leg; `plan`, the ship's plan as JSON for tools/measure/boats/ship-plan.py; `parts`, the ship's parts as JSON for its drawing from the parts) prints QuickRun's lines (all four with none named), each as the scripted run or its Editor tool prints it, the scenes run side by side on the machine's cores and printed in order; tools/check/sailing.mjs says how long it took.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

if (args.Length > 0 && args[0] == "sea")
{
    if (args.Length < 6 || (args.Length - 3) % 3 != 0)
    {
        Console.Error.WriteLine("sea <seed> <hour shift> <world> <x> <z> [<world> <x> <z> ...]");
        return 2;
    }
    var inv = System.Globalization.CultureInfo.InvariantCulture;
    int seaSeed = int.Parse(args[1], inv);
    var crossing = new CrossingSea(seaSeed, PaceSettings.Default, float.Parse(args[2], inv));
    for (int i = 3; i < args.Length; i += 3)
    {
        double world = double.Parse(args[i], inv);
        var place = new UnityEngine.Vector3(float.Parse(args[i + 1], inv), 0f, float.Parse(args[i + 2], inv));
        Console.WriteLine(QuickRun.SeaSaid(crossing, place, world));
    }
    return 0;
}
if (args.Length > 0 && args[0] == "plan")
{
    Console.WriteLine(ShipPlanJson.Of());
    return 0;
}
if (args.Length > 0 && args[0] == "parts")
{
    Console.WriteLine(ShipPartsJson.Of());
    return 0;
}
if (args.Length > 0 && args[0] == "leg")
{
    if (args.Length < 4)
    {
        Console.Error.WriteLine("leg <seed> <out|home> <sailed|paddled|raft> [<world>]: one leg; home sails the core's out leg first and sets off when it ends, unless a world time is given");
        return 2;
    }
    var inv = System.Globalization.CultureInfo.InvariantCulture;
    int legSeed = int.Parse(args[1], inv);
    var legCraft = args[3] switch { "sailed" => QuickRun.Craft.CanoePaddledAndSailed, "paddled" => QuickRun.Craft.CanoePaddled, _ => QuickRun.Craft.RaftWoven };
    bool legOut = args[2] == "out";
    double legWorld = QuickRun.TourClock;
    if (args.Length > 4) legWorld = double.Parse(args[4], inv);
    else if (!legOut)
    {
        var there = QuickRun.Cross(legSeed, true, legCraft);
        Console.WriteLine(there.line);
        legWorld = QuickRun.HomeFrom(there);
    }
    Console.WriteLine(QuickRun.Cross(legSeed, legOut, legCraft, legWorld).line);
    return 0;
}
var known = new[] { "trip", "calm", "swell", "way", "cross", "roll", "ship", "course", "oars", "weather", "limit", "today", "lean", "warns", "seas", "old", "reach", "cone", "table", "hull", "crests", "storm", "wheel", "speeds", "plans" };
var asked = args.Length == 0 ? known.Where(k => k != "cross" && k != "roll" && k != "ship" && k != "course" && k != "oars" && k != "weather" && k != "limit" && k != "today" && k != "lean" && k != "warns" && k != "seas" && k != "old" && k != "reach" && k != "cone" && k != "table" && k != "hull" && k != "crests" && k != "storm" && k != "wheel" && k != "speeds" && k != "plans").ToArray() : args;
QuickRun.OldWater = args.Contains("old");
foreach (var a in asked)
    if (!known.Contains(a))
    {
        Console.Error.WriteLine($"unknown scene {a}: trip, calm, swell, way, cross, roll, ship, course, oars, weather, limit, lean, warns, seas, reach, cone, table, hull, crests, storm or wheel (today: weather as before B280; old: seas with the water as before B284)");
        return 2;
    }
var jobs = new List<Func<string>>();
BoatDesign Weather() => args.Contains("today") ? QuickRun.AsToday(BoatDesign.Ship) : BoatDesign.Ship;
foreach (var a in asked)
    switch (a)
    {
        case "trip":
            jobs.Add(() => QuickRun.FirstTrip().line);
            break;
        case "calm":
            jobs.Add(() => QuickRun.Calm().line);
            break;
        case "swell":
            jobs.Add(() => QuickRun.SwellSaid(out _) + "\n" + string.Join("\n", QuickRun.Feels().Select(QuickRun.Said)));
            break;
        case "cross":
            foreach (var craft in new[] { QuickRun.Craft.CanoePaddledAndSailed, QuickRun.Craft.CanoePaddled, QuickRun.Craft.RaftWoven })
                for (int seed = 1; seed <= 3; seed++)
                {
                    int sd = seed;
                    var c = craft;
                    jobs.Add(() =>
                    {
                        var (o, h) = QuickRun.Both(sd, c);
                        return o.line + "\n" + h.line;
                    });
                }
            break;
        case "roll":
            foreach (bool outrigger in new[] { true, false })
                foreach (float wind in new[] { 0f, QuickRun.RollWind })
                {
                    float w = wind;
                    bool o = outrigger;
                    jobs.Add(() =>
                    {
                        var feels = QuickRun.Feels(40f, true, w, out var weather, o);
                        return $"B202 the village canoe in the core{(o ? "" : " without its outrigger")}, seated, held at each heading (emptied at each), {(w > 0f ? "the wind's waves at level " + w.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) : "the wind's waves stilled")}: {QuickRun.WeatherSaid(weather)}\n" + string.Join("\n", feels.Select(QuickRun.SaidWet));
                    });
                }
            break;
        case "ship":
            jobs.Add(() => QuickRun.ShipRights().line);
            foreach (var design in new[] { BoatDesign.Ship, QuickRun.ShipOf247 })
                for (int c = 0; c < QuickRun.ShipCourses.Length; c++)
                {
                    var dd = design;
                    int cc = c;
                    jobs.Add(() => QuickRun.ShipSailed(dd, cc).line);
                }
            for (int c = 0; c < QuickRun.ShipCourses.Length; c++)
            {
                int cc = c;
                jobs.Add(() => QuickRun.ShipSailed(BoatDesign.Ship, cc, held: true).line);
                jobs.Add(() => QuickRun.ShipAtThePlansSpeed(BoatDesign.Ship, cc).line);
            }
            break;
        case "course":
            foreach (var off in QuickRun.HoldOffs)
                foreach (var sails in QuickRun.HoldSets)
                {
                    float o = off;
                    string ss = sails;
                    jobs.Add(() => QuickRun.ShipBalanced(BoatDesign.Ship, o, ss).line);
                }
            foreach (var off in QuickRun.SwellOffs)
            {
                float o = off;
                jobs.Add(() => QuickRun.ShipInSwell(BoatDesign.Ship, o).line);
            }
            jobs.Add(() => QuickRun.ShipTurns(BoatDesign.Ship, QuickRun.TurnWind, "mfa", 90f, QuickRun.TurnSet).line);
            break;
        case "wheel":
            for (int n = 1; n <= 3; n++)
            {
                int nn = n;
                jobs.Add(() => QuickRun.ShipRowedIntoTheWind(BoatDesign.Ship, 0f, 2f, nn).line);
                foreach (var by in new[] { QuickRun.Steered.Helm, QuickRun.Steered.Wheel })
                {
                    var bb = by;
                    jobs.Add(() => QuickRun.ShipHeldIntoTheWind(BoatDesign.Ship, nn, bb).line);
                }
            }
            foreach (var by in new[] { QuickRun.Steered.Hands, QuickRun.Steered.Left })
            {
                var bb = by;
                jobs.Add(() => QuickRun.ShipHeldIntoTheWind(BoatDesign.Ship, 1, bb).line);
            }
            jobs.Add(() => QuickRun.ShipRowedIntoTheWind(BoatDesign.Ship, 40f).line);
            for (int n = 1; n <= 3; n++)
            {
                int nn = n;
                jobs.Add(() => QuickRun.ShipRowedInACalm(BoatDesign.Ship, nn).line);
            }
            jobs.Add(() => QuickRun.ShipTurnedByOars(BoatDesign.Ship).line);
            jobs.Add(() => QuickRun.ShipTurnedByOarsAndWheel(BoatDesign.Ship).line);
            jobs.Add(() => QuickRun.ShipStoppedByOars(BoatDesign.Ship).line);
            break;
        case "oars":
            for (int n = 1; n <= 3; n++)
            {
                int nn = n;
                jobs.Add(() => QuickRun.ShipRowedInACalm(BoatDesign.Ship, nn).line);
            }
            jobs.Add(() => QuickRun.ShipTurnedByOars(BoatDesign.Ship).line);
            jobs.Add(() => QuickRun.ShipStoppedByOars(BoatDesign.Ship).line);
            foreach (float off in new[] { 0f, 40f })
            {
                float o = off;
                jobs.Add(() => QuickRun.ShipRowedIntoTheWind(BoatDesign.Ship, o).line);
            }
            foreach (int c in new[] { 0, 1 })
            {
                int cc = c;
                jobs.Add(() => QuickRun.ShipRowedUnderSail(BoatDesign.Ship, QuickRun.ShipCourses[cc].off).line);
            }
            foreach (var off in QuickRun.SwellOffs)
            {
                float o = off;
                jobs.Add(() => QuickRun.ShipRowedInASwell(BoatDesign.Ship, o).line);
            }
            break;
        case "weather":
            jobs.Add(() => QuickRun.ShipRollsInStillWater(Weather()) + "\n" + QuickRun.ShipRollsInStillWater(Weather(), 30f) + "\n" + QuickRun.ShipWhereTheWaterMeets(Weather()));
            for (int sea = 0; sea < QuickRun.HeavySeas.Length; sea++)
            {
                int ss = sea;
                foreach (var way in QuickRun.SeaWays)
                {
                    float o = way.off;
                    jobs.Add(() => QuickRun.ShipRides(Weather(), ss, o, QuickRun.Riding.Lying).line);
                    jobs.Add(() => QuickRun.ShipRides(Weather(), ss, o, QuickRun.Riding.Rowed).line);
                }
                foreach (var way in QuickRun.SailWays)
                {
                    float o = way.off;
                    jobs.Add(() => QuickRun.ShipRides(Weather(), ss, o, QuickRun.Riding.Sailing).line);
                }
            }
            foreach (int sea in new[] { 1, 2 })
                foreach (var sails in QuickRun.HoldSets)
                {
                    int ss = sea;
                    string q = sails;
                    jobs.Add(() => QuickRun.ShipUnderEachSet(Weather(), ss, q));
                }
            foreach (float wind in new[] { 2.5f, 3f, 3.5f, 4f, 5f })
                foreach (var set in new[] { "m", "mf", "mfa" })
                    foreach (float off in new[] { 90f, 135f, 180f })
                    {
                        float ww = wind, oo = off;
                        string q = set;
                        jobs.Add(() => QuickRun.ShipSailsInto(Weather(), ww, q, oo).line);
                    }
            for (int sea = 0; sea < 3; sea++)
            {
                int ss = sea;
                jobs.Add(() => QuickRun.ShipFeels(Weather(), ss, 90f) + "\n" + QuickRun.RaftFeels(ss, 90f));
                jobs.Add(() => QuickRun.ShipFeels(Weather(), ss, 0f) + "\n" + QuickRun.RaftFeels(ss, 0f));
            }
            break;
        case "limit":
            foreach (float wind in new[] { 3f, 4f, 5f })
                foreach (var set in new[] { "m", "mf", "mfa" })
                    foreach (float off in new[] { 90f, 135f, 180f })
                    {
                        float ww = wind, oo = off;
                        string q = set;
                        jobs.Add(() => QuickRun.ShipSailsInto(BoatDesign.Ship, ww, q, oo).line);
                    }
            for (int c = 0; c < QuickRun.ShipCourses.Length; c++)
            {
                int cc = c;
                jobs.Add(() => QuickRun.ShipSailed(BoatDesign.Ship, cc, held: true).line);
            }
            for (int n = 1; n <= 3; n++)
            {
                int nn = n;
                jobs.Add(() => QuickRun.ShipRowedInACalm(BoatDesign.Ship, nn).line);
            }
            jobs.Add(() => "B278 the ship's waterline " + BoatDesign.Ship.WaterlineLength.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) + " m, her hull speed " + (0.4f * UnityEngine.Mathf.Sqrt(9.81f * BoatDesign.Ship.WaterlineLength) * 1.94384f).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + " knots");
            break;
        case "lean":
            foreach (int sea in new[] { 1, 2 })
                foreach (var sails in new[] { "m", "mf", "mfa" })
                {
                    int ss = sea;
                    string q = sails;
                    jobs.Add(() => QuickRun.ShipUnderEachSet(BoatDesign.Ship, ss, q));
                }
            foreach (float wind in new[] { 2f, 3f, 4f })
                foreach (float off in new[] { 90f, 135f })
                {
                    float ww = wind, oo = off;
                    jobs.Add(() => QuickRun.ShipSailsInto(BoatDesign.Ship, ww, "mfa", oo).line);
                }
            foreach (bool rowed in new[] { false, true })
                foreach (bool shut in new[] { false, true })
                    foreach (int sea in new[] { 1, 2 })
                    {
                        bool rr = rowed, sh = shut;
                        int ss = sea;
                        jobs.Add(() => QuickRun.ShipPortsInASea(BoatDesign.Ship, ss, 90f, sh, rr));
                    }
            for (int c = 0; c < QuickRun.ShipCourses.Length; c++)
            {
                int cc = c;
                jobs.Add(() => QuickRun.ShipSailed(BoatDesign.Ship, cc, held: true).line);
            }
            break;
        case "warns":
            foreach (float wind in new[] { 2f, 3f, 4f })
            {
                float ww = wind;
                jobs.Add(() => QuickRun.ShipWarns(BoatDesign.Ship, ww));
            }
            foreach (int sea in new[] { 1, 2 })
                foreach (float off in new[] { 0f, 90f })
                {
                    int ss = sea;
                    float oo = off;
                    jobs.Add(() => QuickRun.ShipPortsInASea(BoatDesign.Ship, ss, oo, true, true));
                }
            break;
        case "seas":
            for (int b = 0; b < QuickRun.SeaBoats.Length; b++)
            {
                int bb = b;
                jobs.Add(() => QuickRun.RollsInStillWater(bb).line);
            }
            for (int sea = 0; sea < QuickRun.Seas.Length; sea++)
            {
                int ss = sea;
                jobs.Add(() => QuickRun.BreakingShare(ss));
            }
            for (int sea = 0; sea < QuickRun.Seas.Length; sea++)
                for (int b = 0; b < QuickRun.SeaBoats.Length; b++)
                    foreach (float off in new[] { 90f, 0f })
                    {
                        int ss = sea, bb = b;
                        float oo = off;
                        jobs.Add(() => QuickRun.Lies(bb, ss, oo).line);
                    }
            break;
        case "cone":
            foreach (int b in new[] { 2, 3 })
                for (int sea = 1; sea < QuickRun.Seas.Length; sea++)
                    foreach (bool head in new[] { true, false })
                        foreach (bool cone in new[] { false, true })
                        {
                            int bb = b, ss = sea;
                            bool cc = cone, hh = head;
                            jobs.Add(() => QuickRun.Streams(bb, ss, cc, hh).line);
                        }
            break;
        case "hull":
            for (int c = 0; c < QuickRun.ShipCourses.Length; c++)
            {
                int cc = c;
                jobs.Add(() => QuickRun.ShipAtThePlansSpeed(BoatDesign.Ship, cc).line);
            }
            jobs.Add(() => QuickRun.ShipTurns(BoatDesign.Ship, QuickRun.TurnWind, "mfa", 90f, QuickRun.TurnSet).line);
            for (int n = 1; n <= 3; n++)
                foreach (float off in new[] { 0f, 40f })
                {
                    int nn = n;
                    float o = off;
                    jobs.Add(() => QuickRun.ShipRowedIntoTheWind(BoatDesign.Ship, o, 2f, nn).line);
                }
            for (int way = 0; way < QuickRun.StormWays.Length; way++)
            {
                int ww = way;
                jobs.Add(() => QuickRun.ShipLeftInAStorm(ww).line);
            }
            break;
        case "reach":
            for (int b = 0; b < QuickRun.SeaBoats.Length; b++)
                foreach (float off in QuickRun.ReachOffs)
                {
                    int bb = b;
                    float oo = off;
                    jobs.Add(() => QuickRun.SailsAt(bb, oo).line);
                }
            break;
        case "plans":
            for (int c = 0; c < QuickRun.ShipCourses.Length; c++)
            {
                int cc = c;
                float off = QuickRun.ShipCourses[c].off;
                jobs.Add(() => QuickRun.ShipAtThePlansSpeed(BoatDesign.Ship, cc).line);
                jobs.Add(() => QuickRun.ShipFromTheWheel(off, 2f, SailOrder.Full).line);
            }
            jobs.Add(() => QuickRun.ShipTurns(BoatDesign.Ship, QuickRun.TurnWind, "mfa", 90f, QuickRun.TurnSet).line);
            break;
        case "speeds":
            for (int b = 0; b < QuickRun.SeaBoats.Length; b++)
                foreach (float off in QuickRun.ReachOffs)
                {
                    int bb = b;
                    float oo = off;
                    jobs.Add(() => QuickRun.SailsAt(bb, oo).line);
                }
            foreach (var o in QuickRun.AllOared)
                foreach (float wind in new[] { 0f, 2f })
                {
                    var oo = o;
                    float ww = wind;
                    jobs.Add(() => QuickRun.RowedStraightIntoTheWind(oo, ww, oo == QuickRun.Oared.Ship ? QuickRun.ShipCrew : 1).line);
                }
            break;
        case "crests":
            foreach (var (wind, bailers) in new[] { (QuickRun.RollWind, 0), (3f, 1) })
                foreach (bool outrigger in new[] { false, true })
                    for (int h = 0; h < QuickRun.Headings.Length; h++)
                        for (int k = 0; k < QuickRun.CrestTries; k++)
                        {
                            float ww = wind;
                            int bb = bailers, hh = h, kk = k;
                            bool oo = outrigger;
                            jobs.Add(() => QuickRun.HeldInACrossing(oo, hh, ww, kk, bb).line);
                        }
            break;
        case "way":
            for (int i = 0; i < QuickRun.Ways.Length; i++)
            {
                int which = i;
                jobs.Add(() => QuickRun.Said(QuickRun.Sailed(which)));
            }
            break;
    }
if (asked.Contains("storm"))
    for (int way = 0; way < QuickRun.StormStartWays.Length; way++)
    {
        var fates = QuickRun.ShipOverStarts(way);
        Console.WriteLine(QuickRun.StormLine(fates));
        Console.WriteLine(QuickRun.WarningLine(fates));
    }
if (asked.Contains("table"))
{
    var cellJobs = new List<Task<QuickRun.Cell>>();
    for (int b = 0; b < QuickRun.SeaBoats.Length; b++)
        for (int sea = 0; sea < QuickRun.Seas.Length; sea++)
            foreach (bool head in new[] { false, true })
            {
                int bb = b, ss = sea;
                bool hh = head;
                cellJobs.Add(Task.Factory.StartNew(() => QuickRun.InTheSea(bb, ss, hh), TaskCreationOptions.LongRunning));
            }
    Console.WriteLine("B288 which boat lives in which sea: three minutes lying (the ship twelve), the sails down, the crew bailing, the ports shut; lived, filled or over and when (s from laid), the largest roll (degrees), the most water in her (of what she holds)");
    Console.WriteLine(QuickRun.Table(cellJobs.Select(t => t.Result).ToList()));
}
var running = jobs.Select(j => Task.Factory.StartNew(j, TaskCreationOptions.LongRunning)).ToArray();
foreach (var t in running) Console.WriteLine(t.Result);
return 0;
