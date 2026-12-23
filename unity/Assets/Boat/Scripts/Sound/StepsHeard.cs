using System.Collections.Generic;
using UnityEngine;

// A footstep as a body makes it (223, -ears): a heel, the sole coming down after it and the toe pushing off, three small events cut from real footfalls on what is under the foot, their order, spacing and weight by how the body moves (slow, brisk, running, turning, stepping down, landing, carrying); a deck hollow between its beams and firm over one, a board that creaks always the same board (D2), no footfall the one before it. Numbers in, a list of pieces out (TouchMixer).
public enum FootOn { Sand, WetSand, Deck, Floor, Earth, Grass, Leaves, Rock, Shingle, Mat, Thatch, Rung, Wade }

public struct Footfall
{
    public FootOn on;
    public float speed, turning, kilos, drop, depth, beam, creak;
    public int count;
}

public static class StepsHeard
{
    public const float Walks = 1.4f, Runs = 3.2f, BoardWide = 0.42f, CreakyShare = 0.11f, BeamEach = 1.3f, BeamHalf = 0.16f, Uneven = 0.38f, OtherFoot = 0.86f, Hollow = 0.25f, LandsFrom = 1.2f;

    static readonly (TouchSet set, float loud, float pitch, float toe)[] grounds =
    {
        (TouchSet.Sand, 0.62f, 1f, 0.75f),
        (TouchSet.WetSand, 0.7f, 0.97f, 0.7f),
        (TouchSet.Deck, 1f, 0.96f, 0.5f),
        (TouchSet.Floor, 0.9f, 1f, 0.5f),
        (TouchSet.Earth, 0.62f, 0.94f, 0.55f),
        (TouchSet.Grass, 0.6f, 1f, 0.8f),
        (TouchSet.Leaves, 0.8f, 0.97f, 0.85f),
        (TouchSet.Rock, 0.6f, 0.97f, 0.5f),
        (TouchSet.Shingle, 0.85f, 0.97f, 0.8f),
        (TouchSet.Mat, 0.42f, 1f, 0.7f),
        (TouchSet.Straw, 0.55f, 1f, 0.8f),
        (TouchSet.Floor, 0.5f, 1.12f, 0.35f),
        (TouchSet.WadeAnkle, 0.7f, 1f, 0.8f),
    };

    static bool Boarded(FootOn on) => on is FootOn.Deck or FootOn.Floor;

    public static TouchSet SetOf(in Footfall f) => f.on != FootOn.Wade ? grounds[(int)f.on].set : f.depth < 0.3f ? TouchSet.WadeAnkle : f.depth < 0.7f ? TouchSet.WadeKnee : TouchSet.WadeWaist;

    public static float Loud(float speed) => Mathf.Clamp(Mathf.Pow(Mathf.Max(speed, 0.2f) / Walks, 0.7f), 0.35f, 1.9f);

    public static float ToeAfter(float speed) => Mathf.Clamp(0.12f * Mathf.Pow(Walks / Mathf.Max(speed, 0.3f), 0.8f), 0.035f, 0.24f);

    public static float PushAfter(float speed) => Mathf.Clamp(0.5f * Walks / Mathf.Max(speed, 0.5f), 0.2f, 0.75f);

    public static float OverBeam(float along)
    {
        float off = Mathf.Abs(Mathf.Repeat(along + 0.5f * BeamEach, BeamEach) - 0.5f * BeamEach);
        return 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.5f * BeamHalf, 2f * BeamHalf, off));
    }

    public static float CreakOf(int place, Vector2 at)
    {
        int board = Mathf.FloorToInt(at.x / BoardWide), length = Mathf.FloorToInt(at.y / (6f * BoardWide));
        float u = Seeded.Unit(TouchMixer.Seed + place, board, length);
        return u < CreakyShare ? 0.45f + 0.55f * u / CreakyShare : 0f;
    }

    public static void Lay(List<TouchLaid> into, in Footfall f)
    {
        if (f.drop > LandsFrom)
        {
            Landed(into, f);
            return;
        }
        Foot(into, f, 0f, Loud(f.speed) * (1f + 0.35f * Mathf.Clamp01(f.drop / LandsFrom)), f.count);
        if (f.turning > 60f) Scuffs(into, f, 0.06f, Mathf.Clamp01((f.turning - 60f) / 180f));
    }

    static void Foot(List<TouchLaid> into, in Footfall f, float at, float loud, int count)
    {
        var (set, level, pitch, toes) = grounds[(int)f.on];
        set = SetOf(f);
        bool wet = f.on == FootOn.Wade;
        float running = Mathf.InverseLerp(0.6f * Runs, Runs, f.speed), slow = Mathf.InverseLerp(1.1f, 0.5f, f.speed), laden = Mathf.Clamp01(f.kilos / 40f);
        float beam = Boarded(f.on) ? f.beam : 0f;
        loud *= level * (1f + 0.25f * laden) * (1f + Uneven * TouchMixer.Jig(count, 1)) * (count % 2 == 0 ? 1f : OtherFoot);
        pitch *= (1f + 0.055f * TouchMixer.Jig(count, 2)) * (1f - 0.06f * laden) * (1f + 0.05f * beam) * (wet ? 1f - 0.08f * Mathf.Clamp01(f.depth) : 1f);
        float cut = Mathf.Lerp(9500f, 4200f, slow);
        if (wet)
        {
            into.Add(new TouchLaid(set, TouchMixer.Take(set, count), at, loud, pitch, cut));
            into.Add(new TouchLaid(set, TouchMixer.Take(set, count + 3), at + PushAfter(f.speed) * 0.7f, loud * 0.45f, pitch * 1.06f, 6000f, FootPart.Toe));
            return;
        }
        float toe = ToeAfter(f.speed) * (1f + 0.22f * TouchMixer.Jig(count, 3));
        float heels = Mathf.Lerp(1f, 0.55f, slow) * (1f - 0.25f * running), soles = toes * Mathf.Lerp(1f, 1.35f, running) * (1f + 0.3f * TouchMixer.Jig(count, 4));
        into.Add(new TouchLaid(set, TouchMixer.Take(set, count), at, loud * heels, pitch, cut, FootPart.Heel));
        into.Add(new TouchLaid(set, TouchMixer.Take(set, count + 4), at + toe, loud * soles, pitch * (1.03f + 0.04f * TouchMixer.Jig(count, 6)), cut, FootPart.Toe));
        into.Add(new TouchLaid(set, TouchMixer.Take(set, count + 7), at + PushAfter(f.speed) * (1f + 0.08f * TouchMixer.Jig(count, 7)), loud * toes * Mathf.Lerp(0.24f, 0.4f, running), pitch * 1.1f, 3800f, FootPart.Toe, 0.2f));
        if (f.on == FootOn.Deck)
            into.Add(new TouchLaid(TouchSet.DeckUnder, TouchMixer.Take(TouchSet.DeckUnder, count), at + 0.003f, loud * Hollow * (1f - 0.8f * beam) * (1f + 0.4f * laden), pitch, 700f));
        if (f.on == FootOn.Rung)
        {
            into.Add(new TouchLaid(TouchSet.Flesh, TouchMixer.Take(TouchSet.Flesh, count), at, loud * 0.8f, 0.85f, 1500f));
            if (count % 3 == 1) into.Add(new TouchLaid(TouchSet.Creak, TouchMixer.Take(TouchSet.Creak, count), at + 0.05f, loud * 0.45f, 0.95f + 0.1f * TouchMixer.Jig(count, 8), 5000f));
        }
        if (f.creak > 0f && Boarded(f.on))
            into.Add(new TouchLaid(TouchSet.Creak, Mathf.Min((int)(f.creak * TouchMixer.Pieces(TouchSet.Creak)), TouchMixer.Pieces(TouchSet.Creak) - 1), at + 0.5f * toe, loud * 0.42f * f.creak * (1f + 0.4f * laden), 0.92f + 0.16f * f.creak, 5000f));
    }

    static void Scuffs(List<TouchLaid> into, in Footfall f, float at, float hard)
    {
        var rub = f.on is FootOn.Sand or FootOn.WetSand or FootOn.Earth ? TouchSet.SandRub : f.on is FootOn.Grass or FootOn.Leaves or FootOn.Thatch ? TouchSet.Straw : TouchSet.ClothRub;
        into.Add(new TouchLaid(rub, TouchMixer.Take(rub, f.count), at, 0.34f * hard * grounds[(int)f.on].loud, 1f + 0.1f * TouchMixer.Jig(f.count, 9), 3600f, FootPart.Whole, 0.22f));
    }

    static void Landed(List<TouchLaid> into, in Footfall f)
    {
        float hard = Mathf.Clamp(f.drop / 4f, 0.35f, 1.8f), apart = 0.022f + 0.02f * TouchMixer.Share(f.count, 10);
        var one = f;
        one.speed = Walks * (1f + hard);
        Foot(into, one, 0f, 0.7f + 0.65f * hard, f.count);
        Foot(into, one, apart, 0.55f + 0.5f * hard, f.count + 1);
        bool wood = Boarded(f.on);
        into.Add(new TouchLaid(TouchSet.Thump, TouchMixer.Take(TouchSet.Thump, f.count), 0.004f, (wood ? 0.8f : 0.4f) * hard * (1f - 0.5f * f.beam), 0.9f, wood ? 420f : 220f));
        into.Add(new TouchLaid(TouchSet.ClothRub, TouchMixer.Take(TouchSet.ClothRub, f.count), 0.01f, 0.22f * hard, 1f, 2500f, FootPart.Whole, 0.35f));
    }
}
