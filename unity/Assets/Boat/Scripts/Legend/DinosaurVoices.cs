using System.Collections.Generic;
using UnityEngine;

// What is heard of the dinosaurs between one moment and the next (K44), as plain sums, so every machine hears the same at the same time: each foot of a long-neck as it lands, a low call that one herd gives and another answers across the island, the bough torn and let go, the chew, the fall of eighty tons lying down; each step of the great ones runs through the rock ahead of its own sound, so it is felt first, and makes the rain in the nearest print shiver; and of the pack the click of the one that clicked, from where it is, and a little after it the ferns moving where another of them is. Each is a sound asked for by name, a place, how loud and how high, how far it carries and how late it comes.
public sealed class DinosaurVoices
{
    public const string Step = "Long-neck: step", Call = "Long-neck: call", Calf = "Long-neck: calf", Tear = "Long-neck: tears", Chew = "Long-neck: chews", Lies = "Long-neck: lies down", Click = "Raptor: click", Rush = "Raptor: rush";
    public const float StepFar = 190f, CallFar = 1500f, ChewFar = 60f, CallsEvery = 95f, AnswersAfter = 9f, ClickFar = 170f;

    public struct Heard
    {
        public string name;
        public Vector3 at;
        public float loud, pitch, near, far, late;
    }

    public const float PoolWithin = 14f, PoolFrom = 0.04f, PoolRests = 3f, FernsAfter = 0.9f, FernsMore = 0.9f;

    double pooled = double.MinValue;

    readonly DinosaurIsle isle;
    readonly DinosaurShow show;

    public DinosaurVoices(DinosaurShow show)
    {
        this.show = show;
        isle = show.Isle;
    }

    Vector3 On(Vector2 p, float up) => new(p.x, isle.height(p) + up, p.y);

    static bool Passes(double from, double to, double every, double at, out long nth)
    {
        nth = (long)System.Math.Floor((to - at) / every);
        return nth > (long)System.Math.Floor((from - at) / every);
    }

    static Heard Here(string name, Vector3 at, float loud, float pitch, float late = 0f)
    {
        var w = HeardHere.Of(name);
        return new Heard { name = name, at = at, loud = w.loud * loud, pitch = pitch, near = w.near, far = w.far, late = late };
    }

    void Trodden(Vector2 foot, Vector2 ear, double world, float own, List<Heard> heard)
    {
        float metres = (foot - ear).magnitude;
        if (metres < HeardHere.Of(HeardHere.Tread).far) heard.Add(Here(HeardHere.Tread, On(foot, 0f), 1f, 0.92f + 0.16f * own, metres / HeardHere.RockSpeed));
        float felt = LongNecks.Felt(metres, isle.range.settings.longNeckPace, isle.range.settings.shakeWithin);
        if (felt < PoolFrom || world - pooled < PoolRests && world >= pooled || show.PoolBy(ear, PoolWithin) is not { } pool) return;
        pooled = world;
        heard.Add(Here(HeardHere.Pool, pool, Mathf.Lerp(0.35f, 1f, Mathf.Clamp01(felt * 2f)), 0.9f + 0.2f * own, metres / HeardHere.RockSpeed));
    }

    public void Between(double from, double to, Vector2 ear, float storm, List<Heard> heard)
    {
        for (int h = 0; h < isle.herds.Herds; h++)
        {
            Calls(h, from, to, storm, heard);
            for (int m = isle.herds.HasCalf(h) ? -1 : 0; m < isle.herds.Count(h); m++)
            {
                bool calf = m < 0;
                LongNeckAt was = calf ? isle.herds.Calf(h, from, storm) : isle.herds.At(h, m, from, storm), now = calf ? isle.herds.Calf(h, to, storm) : isle.herds.At(h, m, to, storm);
                if ((now.at - ear).magnitude > HeardHere.Of(HeardHere.Tread).far + 30f) continue;
                var gait = calf ? LongNeckGaits.Calf : Gait.LongNeck;
                float own = show.Own(h, m), light = calf ? 0.1f : 1f;
                if (was.doing == LongNeckDoing.Walking && now.doing == LongNeckDoing.Walking && was.trail == now.trail)
                    for (int f = 0; f < 4; f++)
                    {
                        if (Mathf.FloorToInt(now.gone / gait.stride - gait.phase[f]) <= Mathf.FloorToInt(was.gone / gait.stride - gait.phase[f])) continue;
                        var foot = gait.At(f, now.gone, now.trail, LongNecks.TurnOver).at;
                        float stepped = Seeded.Unit(isle.key, f, (int)(now.gone / gait.stride)), metres = (foot - ear).magnitude;
                        if (metres < StepFar) heard.Add(new Heard { name = Step, at = On(foot, 0f), loud = 0.85f * light * (f < 2 ? 1f : 0.85f), pitch = (calf ? 1.9f : 1f) * (0.94f + 0.12f * stepped), near = calf ? 3f : 16f, far = calf ? 40f : StepFar, late = metres / HeardHere.SoundSpeed });
                        if (!calf) Trodden(foot, ear, to, stepped, heard);
                    }
                if (calf) continue;
                if (was.lying < 0.93f && now.lying >= 0.93f) heard.Add(new Heard { name = Lies, at = On(now.at, 1f), loud = 1f, pitch = 0.95f + 0.1f * own, near = 22f, far = 420f });
                if (now.doing != LongNeckDoing.Browsing || now.neck < 0.7f) continue;
                double starts = -own * 5.0 * LongNeckActs.BiteEvery;
                var mouth = On(now.at + now.heading * 16f, 23f);
                if (Passes(from, to, LongNeckActs.BiteEvery, starts + LongNeckActs.ReachFor + 0.4, out _)) heard.Add(new Heard { name = Tear, at = mouth, loud = 0.7f, pitch = 0.92f + 0.16f * own, near = 9f, far = 130f });
                for (int bite = 0; bite < 6; bite++)
                    if (Passes(from, to, LongNeckActs.BiteEvery, starts + LongNeckActs.ReachFor + LongNeckActs.PullFor + 1.8 + bite * 2.1, out _)) heard.Add(new Heard { name = Chew, at = mouth, loud = 0.4f, pitch = 0.9f + 0.2f * Seeded.Unit(isle.key, bite, m), near = 6f, far = ChewFar });
            }
        }
    }

    void Calls(int herd, double from, double to, float storm, List<Heard> heard)
    {
        double begins = herd * AnswersAfter + 20.0 * Seeded.Unit(isle.range.Mix(501), isle.key, 0);
        if (!Passes(from, to, CallsEvery, begins, out long nth)) return;
        if (Seeded.Unit(isle.range.Mix(502), isle.key, unchecked((int)nth)) > 0.62f) return;
        int who = (int)(Seeded.Unit(isle.range.Mix(503), herd, unchecked((int)nth)) * isle.herds.Count(herd));
        var a = isle.herds.At(herd, who, to, storm);
        if (a.lying > 0.5f) return;
        float own = show.Own(herd, who);
        heard.Add(new Heard { name = Call, at = On(a.at + a.heading * 14f, 20f), loud = 1f, pitch = 0.88f + 0.2f * own, near = 60f, far = CallFar });
        if (isle.herds.HasCalf(herd) && who == 0) heard.Add(new Heard { name = Calf, at = On(isle.herds.Calf(herd, to, storm).at, 4f), loud = 0.5f, pitch = 1f, near = 10f, far = 160f });
    }

    public void Told(in PackTold told, List<Heard> heard)
    {
        if (told.clicker >= 0) heard.Add(new Heard { name = Click, at = On(told.At(told.clicker), 1.4f), loud = 0.75f, pitch = 0.9f + 0.1f * told.clicker, near = 10f, far = ClickFar });
        if (told.clicker >= 0)
        {
            int other = (told.clicker + 1 + (int)(Seeded.Unit(isle.key, unchecked((int)(long)(told.clock * 10.0)), 7301) * (RaptorPack.Count - 1))) % RaptorPack.Count;
            float own = Seeded.Unit(isle.key, unchecked((int)(long)(told.clock * 10.0)), 7302);
            heard.Add(Here(HeardHere.Ferns, On(told.At(other), 0.8f), 0.75f + 0.25f * own, 0.9f + 0.2f * own, FernsAfter + FernsMore * own));
        }
        if (told.doing == PackDoing.Rushing && told.since < 0.051f)
            for (int k = 0; k < RaptorPack.Count; k++) heard.Add(new Heard { name = Rush, at = On(told.At(k), 1f), loud = 0.8f, pitch = 0.92f + 0.08f * k, near = 8f, far = 90f });
    }
}
