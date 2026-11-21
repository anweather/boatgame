// Sailing's quick run without Unity (T16): `dotnet run --project core/Sailing -c Release -- [trip] [calm] [swell] [way]` prints QuickRun's lines (all four with none named), each as the scripted run or its Editor tool prints it, the scenes run side by side on the machine's cores and printed in order; tools/sailing.mjs says how long it took.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

var known = new[] { "trip", "calm", "swell", "way", "cross", "roll" };
var asked = args.Length == 0 ? known.Where(k => k != "cross" && k != "roll").ToArray() : args;
foreach (var a in asked)
    if (!known.Contains(a))
    {
        Console.Error.WriteLine($"unknown scene {a}: trip, calm, swell, way, cross or roll");
        return 2;
    }
var jobs = new List<Func<string>>();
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
                    foreach (bool outbound in new[] { true, false })
                    {
                        int sd = seed;
                        bool o = outbound;
                        var c = craft;
                        jobs.Add(() => QuickRun.Cross(sd, o, c).line);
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
                        return $"B202 the village canoe in the core{(o ? "" : " without its outrigger")}, seated, held at each heading, {(w > 0f ? "the wind's waves at level " + w.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) : "the wind's waves stilled")}: {QuickRun.WeatherSaid(weather)}\n" + string.Join("\n", feels.Select(QuickRun.Said));
                    });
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
var running = jobs.Select(j => Task.Factory.StartNew(j, TaskCreationOptions.LongRunning)).ToArray();
foreach (var t in running) Console.WriteLine(t.Result);
return 0;
