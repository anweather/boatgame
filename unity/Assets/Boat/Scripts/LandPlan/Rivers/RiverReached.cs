// Where a river's land reaches at all (#1756): a map of squares round its courses and still waters, asked before anything else of a place, so that the rest of an island costs next to nothing. And what a fall washes off the rock it comes down: no gravel lies on a face (688).
using System.Collections.Generic;
using UnityEngine;

public sealed partial class RiverLand
{
    public readonly List<RiverStrike> strikes = new();
    public GreatFall great;

    public bool Reached(Vector2 p) => reaches.At(p);

    static RiverHere WashedOff(RiverHere here)
    {
        if (here.face > 0f && here.beyond < 0f) here.gravel *= 1f - here.face;
        return here;
    }

    const float Spills = 0.5f;

    static void CutDown(float to, RiverStill by, ref RiverHere here)
    {
        here.ground = to;
        if (here.beyond > 0f && here.level > by.level && here.level - to > Spills) here.level = -1000f;
    }

    static float StillRound(RiverStill still) => Mathf.Max(still.half.x, still.half.y) + 24f;

    sealed class Reaching
    {
        const float Beyond = 60f;

        readonly RiverLand land;
        readonly Vector2 from;
        readonly int wide, deep;
        readonly bool[] here;
        int stills;

        public Reaching(RiverLand land)
        {
            this.land = land;
            from = land.low - Vector2.one * Beyond;
            (wide, deep) = (Down((land.high.x - land.low.x + 2f * Beyond) / Cell) + 1, Down((land.high.y - land.low.y + 2f * Beyond) / Cell) + 1);
            here = new bool[wide * deep];
            foreach (var course in land.courses)
                for (int k = 0; k < course.steps.Length; k += EveryStation) Round(course.steps[k].at, Marked);
            Stills();
        }

        void Round(Vector2 at, float round)
        {
            int i0 = Mathf.Max(Down((at.x - round - from.x) / Cell), 0), i1 = Mathf.Min(Down((at.x + round - from.x) / Cell), wide - 1), j0 = Mathf.Max(Down((at.y - round - from.y) / Cell), 0), j1 = Mathf.Min(Down((at.y + round - from.y) / Cell), deep - 1);
            for (int j = j0; j <= j1; j++)
                for (int i = i0; i <= i1; i++) here[j * wide + i] = true;
        }

        void Stills()
        {
            for (; stills < land.stills.Count; stills++) Round(land.stills[stills].at, StillRound(land.stills[stills]) + Cell);
        }

        public bool At(Vector2 p)
        {
            if (stills < land.stills.Count) Stills();
            int i = Down((p.x - from.x) / Cell), j = Down((p.y - from.y) / Cell);
            return i >= 0 && j >= 0 && i < wide && j < deep && here[j * wide + i];
        }
    }
}
