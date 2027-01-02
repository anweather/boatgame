// What the boards of a plank walk do under feet (brief 700): a board bows a finger's breadth and springs back, the beams at its ends sink a little too, so that whoever stands on the next board feels the step; it creaks the more the older it is, dust falls through the gaps, and a pebble lying at the edge rolls off the first time its board is stepped on and is long in falling. No board fails: there is no number here for it. All of it follows from who steps where; nothing is rolled.
using System.Collections.Generic;
using UnityEngine;

public enum PlankSaid { Creak, Knock, Dust, Rolls, Falls, Stone }

public struct PlankTold
{
    public PlankSaid what;
    public float along, off, up, loud, own;
}

public struct PlankLoad
{
    public float along, off, weight;
    public bool lands;
}

public sealed class PlankPebble
{
    public float along, off, up, from, gone;
    public bool rolls, fallen;
}

public sealed class PlankTread
{
    public const float BoardGives = 0.017f, BeamGives = 0.008f, BoardBeat = 26f, BeamBeat = 17f, BoardDies = 0.16f, BeamDies = 0.14f, Lands = 1.7f, Tick = 1f / 120f, CreaksOver = 0.35f, Falls = 9.81f, RollsFor = 0.7f, QuietFor = 1.1f;

    public readonly PlankBoard[] boards;
    public readonly float[] beamsAlong, boardAt, beamAt;
    public readonly List<PlankPebble> pebbles = new();
    public readonly List<PlankTold> told = new();
    readonly float[] boardGoing, beamGoing, boardPush, beamPush;
    readonly float[] quiet;
    float left;

    public PlankTread(PlankBoard[] boards, float[] beamsAlong)
    {
        this.boards = boards;
        this.beamsAlong = beamsAlong;
        boardAt = new float[boards.Length];
        boardGoing = new float[boards.Length];
        boardPush = new float[boards.Length];
        quiet = new float[boards.Length];
        beamAt = new float[beamsAlong.Length];
        beamGoing = new float[beamsAlong.Length];
        beamPush = new float[beamsAlong.Length];
    }

    public int BoardUnder(float along, float off)
    {
        int best = -1;
        float least = 0.35f;
        for (int k = 0; k < boards.Length; k++)
        {
            var b = boards[k];
            if (along < b.from - 0.04f || along > b.to + 0.04f) continue;
            float t = Mathf.Clamp01((along - b.from) / (b.to - b.from)), away;
            if (b.kind == BoardKind.Across) away = Mathf.Abs(along - (b.from + b.to) * 0.5f) * 0.1f;
            else away = Mathf.Max(0f, Mathf.Abs(off - Mathf.Lerp(b.offA, b.offB, t)) - Mathf.Lerp(b.wideA.y, b.wideB.y, t));
            if (away < least)
            {
                least = away;
                best = k;
            }
        }
        return best;
    }

    static float Within(in PlankBoard b, float along, float off)
    {
        if (b.kind == BoardKind.Across) return Mathf.Clamp01((off - b.offA) / (b.offB - b.offA));
        return Mathf.Clamp01((along - b.from) / (b.to - b.from));
    }

    float BeamShare(int board, float along)
    {
        var b = boards[board];
        float a = beamsAlong[b.first], c = beamsAlong[b.last];
        return c > a ? Mathf.Clamp01((along - a) / (c - a)) : 0f;
    }

    public float Gives(float along, float off)
    {
        int k = BoardUnder(along, off);
        if (k < 0) return 0f;
        float t = Within(boards[k], along, off), s = BeamShare(k, along);
        return Mathf.Lerp(beamAt[boards[k].first], beamAt[boards[k].last], s) + boardAt[k] * 4f * t * (1f - t);
    }

    public void Step(float seconds, List<PlankLoad> on)
    {
        told.Clear();
        for (int k = 0; k < on.Count; k++) if (on[k].lands) Landed(on[k]);
        left = Mathf.Min(left + seconds, 0.1f);
        while (left >= Tick)
        {
            left -= Tick;
            Springs(on);
        }
        Rolling(seconds);
    }

    void Landed(PlankLoad load)
    {
        int k = BoardUnder(load.along, load.off);
        if (k < 0) return;
        var b = boards[k];
        float up = Mathf.Lerp(b.a.y, b.b.y, Within(b, load.along, load.off)), age = b.kind == BoardKind.Newer ? 0.15f : b.kind == BoardKind.Split ? 1f : 0.35f + 0.6f * b.own;
        Tell(PlankSaid.Knock, load, up, 0.4f + 0.3f * load.weight, b.own);
        if (age > CreaksOver && quiet[k] <= 0f)
        {
            quiet[k] = QuietFor;
            Tell(PlankSaid.Creak, load, up, age * load.weight, b.own);
        }
        Tell(PlankSaid.Dust, load, up - b.thick, age, b.own);
        for (int p = 0; p < pebbles.Count; p++)
        {
            var one = pebbles[p];
            if (one.rolls || one.fallen || one.along < b.from - 0.3f || one.along > b.to + 0.3f || Mathf.Abs(one.along - load.along) > 1.2f) continue;
            one.rolls = true;
            told.Add(new PlankTold { what = PlankSaid.Rolls, along = one.along, off = one.off, up = one.up, loud = 0.5f, own = b.own });
        }
        boardGoing[k] -= BoardGives * BoardBeat * 0.25f * load.weight;
    }

    void Tell(PlankSaid what, PlankLoad load, float up, float loud, float own) => told.Add(new PlankTold { what = what, along = load.along, off = load.off, up = up, loud = loud, own = own });

    void Springs(List<PlankLoad> on)
    {
        for (int k = 0; k < boardPush.Length; k++)
        {
            boardPush[k] = 0f;
            quiet[k] -= Tick;
        }
        for (int k = 0; k < beamPush.Length; k++) beamPush[k] = 0f;
        for (int n = 0; n < on.Count; n++)
        {
            var load = on[n];
            int k = BoardUnder(load.along, load.off);
            if (k < 0) continue;
            float t = Within(boards[k], load.along, load.off), s = BeamShare(k, load.along);
            boardPush[k] += load.weight * (0.35f + 0.65f * 4f * t * (1f - t));
            beamPush[boards[k].first] += load.weight * (1f - s);
            beamPush[boards[k].last] += load.weight * s;
        }
        for (int k = 0; k < boardAt.Length; k++)
        {
            float soft = boards[k].kind == BoardKind.Newer ? 0.6f : 0.8f + 0.4f * boards[k].own;
            boardGoing[k] += (-BoardGives * soft * Mathf.Min(boardPush[k], 1.6f) * BoardBeat * BoardBeat - BoardBeat * BoardBeat * boardAt[k] - 2f * BoardDies * BoardBeat * boardGoing[k]) * Tick;
            boardAt[k] = Mathf.Clamp(boardAt[k] + boardGoing[k] * Tick, -2f * BoardGives, BoardGives);
        }
        for (int k = 0; k < beamAt.Length; k++)
        {
            beamGoing[k] += (-BeamGives * Mathf.Min(beamPush[k], 2f) * BeamBeat * BeamBeat - BeamBeat * BeamBeat * beamAt[k] - 2f * BeamDies * BeamBeat * beamGoing[k]) * Tick;
            beamAt[k] = Mathf.Clamp(beamAt[k] + beamGoing[k] * Tick, -2.4f * BeamGives, BeamGives);
        }
    }

    void Rolling(float seconds)
    {
        for (int p = 0; p < pebbles.Count; p++)
        {
            var one = pebbles[p];
            if (!one.rolls || one.fallen) continue;
            float was = one.gone;
            one.gone += seconds;
            if (was < RollsFor && one.gone >= RollsFor) told.Add(new PlankTold { what = PlankSaid.Falls, along = one.along, off = one.off + 0.2f, up = one.up, loud = 0.3f });
            if (PebbleUp(one) > 0f) continue;
            one.fallen = true;
            told.Add(new PlankTold { what = PlankSaid.Stone, along = one.along, off = one.off + 0.2f + Mathf.Max(0f, one.gone - RollsFor) * 0.4f, up = 0f, loud = 0.6f });
        }
    }

    public static float PebbleUp(PlankPebble one)
    {
        float t = Mathf.Max(0f, one.gone - RollsFor);
        return one.up - 0.5f * Falls * t * t;
    }
}
