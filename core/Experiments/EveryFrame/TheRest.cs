// The mends of the second round (brief 363), each as it was asked before beside as it is asked now: what the home island's hills hide of 1,578 boxes, its plants' 5,148 kinds in 1,104 squares, its cliffs' chunks, the crew's chart as text and as a picture, the great shadow's picture, and the valley isle's chemistry.
using System;
using System.Collections.Generic;
using UnityEngine;

public static class TheRest
{
    static readonly BrokenCliffsIsle isle = new("1:home");

    public static void Hills(Timed timed)
    {
        const int Boxes = 1578;
        var hills = new HillsSeen(new HillGround(isle.heights, isle.n, isle.step, isle.half), HillsSeen.Every(4, isle.heights, isle.n, isle.step, isle.half, null), Vector3.zero, isle.half * 2f);
        var boxes = new HiddenBoxes();
        Vector3[] lo = new Vector3[Boxes], hi = new Vector3[Boxes];
        for (int k = boxes.Known(hills, Boxes); k < Boxes; k++)
        {
            float x = (Seeded.Unit(k, 1) - 0.5f) * isle.half * 1.6f, z = (Seeded.Unit(k, 2) - 0.5f) * isle.half * 1.6f, y = isle.plan.Height(isle.plan.centre + new Vector2(x, z));
            lo[k] = new Vector3(x - 16f, y - 2f, z - 16f);
            hi[k] = new Vector3(x + 16f, y + 9f, z + 16f);
            boxes.Add(lo[k], hi[k]);
        }
        var stands = Shore(0);
        hills.Look(stands, true);
        int Asked()
        {
            int hidden = 0;
            for (int k = 0; k < Boxes; k++)
                if (hills.Hides(lo[k], hi[k])) hidden++;
            return hidden;
        }
        int Read()
        {
            int hidden = 0;
            for (int k = boxes.Known(hills, Boxes); k < Boxes; k++) boxes.Add(lo[k], hi[k]);
            for (int k = 0; k < Boxes; k++)
                if (boxes[k]) hidden++;
            return hidden;
        }
        Console.WriteLine($"of {Boxes} boxes {Asked()} are hidden, {Read()} by the kept answer");
        timed.Row("hills, a frame that moved a metre: before, every box", 1, _ => Timed.Kept = Asked());
        timed.Row("hills, a frame that moved a metre: now", 1, _ => Timed.Kept = Read());
    }

    static Vector3 Shore(int i)
    {
        float turn = i * 0.002f;
        for (float r = isle.half; r > 0f; r -= 4f)
        {
            var at = new Vector2(Mathf.Sin(turn) * r, Mathf.Cos(turn) * r);
            float up = isle.plan.Height(isle.plan.centre + at);
            if (up > 1f) return new Vector3(at.x, up + 1.7f, at.y);
        }
        return Vector3.up * 2f;
    }

    sealed class Plain
    {
        public int square;
        public IslandPlantShapes.Levels to;
        public float shown, whole, distant;
        public bool shades;
    }

    public static void Plants(Timed timed)
    {
        const int Squares = 1104, Kinds = 5148;
        const float Reach = 80f;
        var slots = new IslandPlantShapes.Levels[60];
        for (int k = 0; k < slots.Length; k++) slots[k] = IslandPlantShapes.LevelsOf((IslandPlant)k);
        var now = new PlantSquares(slots, Squares, Reach);
        var before = new List<Plain>();
        for (int k = 0; k < Kinds; k++)
        {
            int square = k % Squares, slot = (int)(Seeded.Unit(k, 5) * slots.Length);
            now.Add(square, slot);
            before.Add(new Plain { square = square, to = slots[slot] });
        }
        float[] away = new float[Squares];
        var seen = new bool[Squares];
        void From(float x)
        {
            for (int s = 0; s < Squares; s++)
            {
                float dx = s % 33 * 32f - 500f - x, dz = s / 33 * 32f - 500f;
                away[s] = Mathf.Max(0f, Mathf.Sqrt(dx * dx + dz * dz) - 16f);
                seen[s] = away[s] <= Reach || dz > 0f;
            }
        }
        void Before()
        {
            foreach (var h in before)
            {
                if (!seen[h.square]) continue;
                float at = away[h.square];
                float shown = TreeLevels.Toward(h.shown, at < h.to.far, 0.016f), whole = TreeLevels.Toward(h.whole, at < h.to.whole, 0.016f), distant = TreeLevels.Toward(h.distant, at >= h.to.low, 0.016f);
                h.shades = h.to.shadow && at < Reach;
                (h.shown, h.whole, h.distant) = (shown, whole, distant);
            }
        }
        void Now()
        {
            for (int s = 0; s < Squares; s++) now.Look(s, seen[s], away[s], 0.016f);
        }
        From(0f);
        timed.Row("plants' squares, standing: before", 1, _ => Before());
        timed.Row("plants' squares, standing: now", 1, _ => Now());
        timed.Row("(where the walk below puts the squares, in both)", 0, i => From(i % 4000 * 0.06f));
        timed.Row("plants' squares, walking: before", 1, i => { From(i % 4000 * 0.06f); Before(); });
        timed.Row("plants' squares, walking: now", 1, i => { From(i % 4000 * 0.06f); Now(); });
    }

    public static void Cliffs(Timed timed)
    {
        var rock = new BrokenCliffs(isle.heights, isle.n, isle.step, isle.half, isle.RockSeed, WallSets.Of(GameFiles.At("StreamingAssets", WallSets.FolderName), isle.Rock), isle.kept);
        var stream = new CliffStream(rock);
        foreach (var key in stream.Coarsest) stream.Standing(key);
        foreach (var key in stream.Feet) stream.Standing(key);
        List<CliffKey> on = new(), off = new();
        var eye = stream.Feet[stream.Feet.Count / 2].Middle + Vector3.right * 20f;
        for (int frame = 0; frame < 20000; frame++)
        {
            stream.Look(eye);
            bool asked = false;
            while (stream.Asks(out var key))
            {
                stream.Made(key, false);
                asked = true;
            }
            var job = stream.Next();
            if (job.work == CliffWork.Nothing && !asked) break;
            stream.Did(job, on, off);
            if (job.work == CliffWork.Lay) stream.Baked(job.key);
        }
        var nowhere = new CliffKey(0, 9999, 9999, 9999);
        Console.WriteLine($"cliff chunks held: {stream.Held}");
        timed.Row("cliffs, standing at their foot: before", 1, _ => { stream.Baked(nowhere); stream.Look(eye); stream.Next(); });
        timed.Row("cliffs, standing at their foot: now", 1, _ => { stream.Look(eye); stream.Next(); });
    }

    public static void Charts(Timed timed)
    {
        var chart = new Chart(1);
        var home = IslandPlan.Home(1);
        var at = home.DockHead;
        for (int k = 0; k < 1500; k++)
        {
            at += new Vector2(Mathf.Sin(k * 0.004f), Mathf.Cos(k * 0.004f)) * 25f;
            chart.Sailed(at, "Raft");
            if (k % 4 == 0) chart.Look(at, 3f, 60000f);
        }
        var written = new System.Text.StringBuilder();
        string text = ChartSaved.Write(chart);
        char[] letters = null;
        int number = chart.Version;
        Console.WriteLine($"the chart's text: {text.Length} letters");
        timed.Row("chart as text, once a second: before", 1f / 60f, _ =>
        {
            ChartSaved.Into(chart, written);
            Timed.Kept = ChartSaved.Same(written, text, ref letters) ? 1f : 0f;
        });
        timed.Row("chart as text, once a second: now, nobody asking", 1f / 60f, _ => Timed.Kept = chart.Version == number ? 1f : 0f);
        var room = new ChartRoom();
        timed.Row("chart drawn on a worker each 3 s: before", 1f / 180f, _ => Timed.Kept = ChartDrawing.Draw(chart).cordKnots);
        timed.Row("chart drawn on a worker each 3 s: now, held or in sight", 1f / 180f, _ => Timed.Kept = ChartDrawing.Draw(chart, room: room).cordKnots);
    }

    public static void Shadow(Timed timed)
    {
        var sun = new Vector3(0.4f, 0.8f, -0.3f).normalized;
        var p = new RocPassing
        {
            begins = 0.0, reaches = 60.0, over = 100.0, leaves = 140.0, ends = 200.0, silent = 30.0, flat = 50.0, rises = 200.0, way = new Vector2(0.6f, 0.8f), overAt = new Vector2(30f, -20f), speed = 25f, span = 90f, birdHigh = 600f, showsOver = 1f,
            beatTakes = LegendSettings.Default.beatTakes, beatLift = LegendSettings.Default.beatLift, sun = _ => sun,
        };
        Vector3 right = Vector3.Cross(Vector3.up, -sun).normalized, up = Vector3.Cross(-sun, right);
        var cells = new byte[RocCookie.Size * RocCookie.Size];
        var ahead = new RocCookieAhead(work => LowWork.First(work));
        timed.Row("great shadow's picture: before", 1, i => RocCookie.Fill(p, 90.0 + i % 1000 * 0.02, 20f, right, up, cells));
        timed.Row("great shadow's picture: now, the main thread's share", 1, i => Timed.Kept = ahead.Look(p, 90.0 + i % 1000 * 0.02, 20f, right, up, false) ? 1f : 0f);
    }

    public static void Valley(Timed timed)
    {
        ValleyChemistry Make() => ValleyChemistry.Read(GameFiles.At("StreamingAssets", "Chemistry"), GameFiles.At("StreamingAssets", "ValleyIsle"));
        ValleyChemistry always = Make(), rests = Make();
        var players = new[] { IslandPlan.ValleyShore(IslandPlan.MakeValley(1, always.cells.ground)) };
        var look = new ValleyCellLook(rests);
        var rest = new ValleyRest(rests, look);
        for (int k = 0; k < 40; k++)
        {
            always.Step(players);
            if (rest.Rests(players)) continue;
            rests.Step(players);
            look.Look();
        }
        Console.WriteLine($"valley: {always.Awake} chunks awake, at rest {rest.Rested} of 40 ticks");
        timed.Row("valley's chemistry, nothing burning, 6 ticks a second: before", 0.1, _ => always.Step(players));
        timed.Row("valley's chemistry, nothing burning, 6 ticks a second: now", 0.1, _ =>
        {
            if (!rest.Rests(players)) throw new InvalidOperationException("it does not rest");
        });
    }
}
