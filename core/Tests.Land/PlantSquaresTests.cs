// An ordinary island's plants gone through square by square only where something can have changed (PlantSquares): the shares each kind shows are those of going through every one of them in every frame, over a walk that turns, stops and jumps, at low detail and not, and a stand looked at from one place goes through none.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class PlantSquaresTests
{
    const int Squares = 300, Slots = 40;
    const float Reach = 80f;

    sealed class Plain
    {
        public PlantSquares.Held held;
        public IslandPlantShapes.Levels to;
        public float shown, whole, distant;
        public bool shades;
    }

    static Vector2 Middle(int k) => new(Seeded.Unit(k, 1) * 900f, Seeded.Unit(k, 2) * 900f);

    static (PlantSquares squares, List<Plain> all, IslandPlantShapes.Levels[] slots) Planted()
    {
        var slots = new IslandPlantShapes.Levels[Slots];
        for (int k = 0; k < Slots; k++) slots[k] = IslandPlantShapes.LevelsOf((IslandPlant)(k * 2));
        var squares = new PlantSquares(slots, Squares, Reach);
        var all = new List<Plain>();
        for (int s = 0; s < Squares; s++)
            for (int k = 0; k < Slots; k++)
                if (Seeded.Unit(s, k, 3) < 0.3f) all.Add(new Plain { held = squares.Add(s, k), to = slots[k] });
        return (squares, all, slots);
    }

    [Test]
    public void EveryShareIsTheOneOfGoingThroughThemAllEachFrame()
    {
        var (squares, all, _) = Planted();
        var was = new bool[Squares];
        var seen = new bool[Squares];
        var away = new float[Squares];
        var stale = new bool[Slots];
        int passed = 0, frames = 1500;
        for (int f = 0; f < frames; f++)
        {
            float stands = f % 300 > 200 ? 200 + f / 300 * 300 : f, turn = stands * 0.02f;
            var eye = new Vector2(100f + stands * (f > 900 ? 1.7f : 0.3f), 300f + 200f * Mathf.Sin(stands * 0.004f));
            float step = f % 97 == 0 ? 0f : 0.016f;
            bool low = f % 700 >= 450;
            for (int s = 0; s < Squares; s++)
            {
                var to = Middle(s) - eye;
                away[s] = Mathf.Max(0f, to.magnitude - 16f);
                was[s] = seen[s];
                seen[s] = away[s] <= Reach || to.x * Mathf.Cos(turn) + to.y * Mathf.Sin(turn) > 0.5f * to.magnitude;
            }
            int before = squares.GoneThrough;
            System.Array.Clear(squares.stale, 0, Slots);
            System.Array.Clear(stale, 0, Slots);
            for (int s = 0; s < Squares; s++) squares.Look(s, seen[s], away[s], step, low);
            foreach (var p in all)
            {
                int s = p.held.square;
                if (seen[s] || was[s])
                {
                    float at = seen[s] && was[s] ? step : -1f;
                    float shown = TreeLevels.Toward(p.shown, away[s] < StandIns.To(p.to.far, low && !p.to.shadow), at), whole = TreeLevels.Toward(p.whole, away[s] < StandIns.To(p.to.whole, low), at), distant = TreeLevels.Toward(p.distant, away[s] >= StandIns.To(p.to.low, low), at);
                    bool shades = p.to.shadow && away[s] < StandIns.To(Reach, low);
                    if (seen[s] != was[s] || shown != p.shown || whole != p.whole || distant != p.distant || shades != p.shades) stale[p.held.slot] = true;
                    (p.shown, p.whole, p.distant, p.shades) = (shown, whole, distant, shades);
                }
                if ((p.shown, p.whole, p.distant, p.shades) != (p.held.shown, p.held.whole, p.held.distant, p.held.shades)) Assert.Fail($"frame {f}, square {s}, kind {p.held.slot}");
            }
            Assert.AreEqual(stale, squares.stale, "frame " + f);
            if (squares.GoneThrough == before) passed++;
        }
        Assert.Greater(passed, 200, "standing still goes through none");
    }
}
