// What holding the rope is like for whoever has it, or hangs on it (brief 389): how far the hands are drawn out along it, how the eyes give, shake and are pulled, and what is heard and when. The second and a half before she falls is a creak and hands that lean out with her; as she drops the rope weighs nothing, the hands come back toward the chest and the hum is gone; when it goes taut the hands are torn out again, the eyes after them, and only then the rope is heard running and one's feet go. Sums alone, from what the rule says (RopeRound); who shows it lays it on the body and asks for the sounds.
using System.Collections.Generic;
using UnityEngine;

public enum RopeHeard { Tug, Creaks, Snaps, Runs, Drags, Strains, Wind, Hooked, Drop }

public readonly struct RopeCue
{
    public readonly RopeHeard what;
    public readonly float loud, pitch;

    public RopeCue(RopeHeard what, float loud, float pitch = 1f) => (this.what, this.loud, this.pitch) = (what, loud, pitch);
}

public sealed class RopeFelt
{
    public static (string name, float near, float far) Sound(RopeHeard what) => what switch
    {
        RopeHeard.Tug => ("Door: mat", 1f, 12f),
        RopeHeard.Creaks => ("Mast: groans", 6f, 60f),
        RopeHeard.Snaps => ("Pole: strike", 3f, 60f),
        RopeHeard.Runs or RopeHeard.Drags => ("Raft: over the sand", 1.5f, 16f),
        RopeHeard.Strains => ("Ship: at her cable", 2f, 20f),
        RopeHeard.Wind => ("Hurry: wind", 20f, 160f),
        RopeHeard.Hooked => ("Door: bar", 4f, 60f),
        _ => ("Morning: drips", 2f, 24f),
    };

    public const float Full = 420f, Drawn = 0.17f, Torn = 0.3f, Slack = -0.09f, Springs = 190f, Damps = 15f, Most = 0.34f, SnapsAt = 200f, SnapSpeed = 7.5f, TugSpeed = 1.1f, HandsLead = 0.62f, EyesGive = 0.05f, RunsEvery = 0.55f, StrainsEvery = 1.9f, DragsEvery = 0.4f, WindFrom = -34f;

    public float reach, leans, down, holds, shakes;
    public Vector3 eyes;
    public readonly List<RopeCue> cues = new();
    float going, clock, eased, untilRuns, untilStrains, untilDrags, pulled;
    int tugs = -1, creaks = -1, gusts = -1;
    bool fell, snapped, hung;

    static float To(float from, float to, float rate, float dt) => Mathf.Lerp(from, to, 1f - Mathf.Exp(-rate * dt));

    public void Step(float dt, RopeKeeping k, int me, bool sits)
    {
        cues.Clear();
        clock += dt;
        var r = k.round;
        bool has = k.Holds(me), outThere = k.Out(me);
        var mine = r.Holder(me);
        float pull = has ? mine.pull : outThere ? r.load : 0f, wind = r.gust.Here;
        holds = Mathf.MoveTowards(holds, has ? 1f : 0f, dt * 4f);
        bool falls = r.stage == RopeStage.Slips && r.drop > 0.01f && !snapped;
        if (has && falls && !fell) going = -1.4f;
        fell = r.stage == RopeStage.Slips && r.drop > 0.01f;
        if (!fell && r.stage != RopeStage.Hangs) snapped = false;
        if (fell && !snapped && r.load > SnapsAt)
        {
            snapped = true;
            if (has || outThere) going = SnapSpeed * (has ? mine.Closed * 0.5f : 1f);
            cues.Add(new RopeCue(RopeHeard.Snaps, has || outThere ? 1f : 0.45f, 0.8f));
        }
        if (tugs >= 0 && r.tugs > tugs)
        {
            if (has) going += TugSpeed;
            cues.Add(new RopeCue(RopeHeard.Tug, has || outThere ? 0.5f : 0.12f));
        }
        tugs = r.tugs;
        float to = !has ? 0f : falls ? Slack : Drawn * Mathf.Clamp01(pull / Full) + (r.stage == RopeStage.Slips && !fell ? 0.05f * Mathf.Clamp01(r.since / RopeRound.CreaksFor) : 0f);
        int parts = Mathf.Clamp(Mathf.CeilToInt(dt / 0.01f), 1, 20);
        for (int i = 0; i < parts; i++)
        {
            going += ((to - reach) * Springs - going * Damps) * dt / parts;
            reach = Mathf.Clamp(reach + going * dt / parts, -0.14f, Most);
        }
        Eyes(dt, r, has, outThere, sits, pull, wind);
        Hears(dt, r, has, outThere, pull, wind, k.Slides(me));
    }

    void Eyes(float dt, RopeRound r, bool has, bool outThere, bool sits, float pull, float wind)
    {
        leans = To(leans, has && r.stage != RopeStage.Offers && pull > RopeKeeping.Pulls ? sits ? 0.5f : 1f : 0f, 5f, dt);
        pulled = To(pulled, Mathf.Clamp01(pull / Full), 9f, dt);
        eased = To(eased, has || outThere ? 1f : 0.35f, 4f, dt);
        shakes = eased * (wind * 0.012f + (has ? Mathf.Clamp01(r.runs) * 0.02f : 0f));
        float torn = Mathf.Max(0f, reach - Drawn) / (Most - Drawn), t = clock;
        eyes = new Vector3(shakes * Mathf.Sin(t * 13f), shakes * Mathf.Sin(t * 17f + 1f) - EyesGive * pulled - 0.09f * leans - 0.13f * torn, 0.24f * leans * holds - (reach > 0f ? HandsLead * reach : 0.4f * reach) - 0.06f * pulled * holds);
        if (!outThere) return;
        eyes.z -= 0.9f * r.lean;
        eyes.y -= 0.35f * r.lean + (r.drop > 0f ? 0.25f : 0f);
    }

    bool Every(ref float until, float dt, float often, bool on)
    {
        until = on ? until - dt : Mathf.Min(until, 0f);
        if (!on || until > 0f) return false;
        until = often;
        return true;
    }

    void Hears(float dt, RopeRound r, bool has, bool outThere, float pull, float wind, float slides)
    {
        if (creaks >= 0 && r.creaks > creaks) cues.Add(new RopeCue(RopeHeard.Creaks, 1f, 0.9f));
        creaks = r.creaks;
        if (r.gust.many > gusts && gusts >= 0 && r.gust.front < WindFrom + 12f) cues.Add(new RopeCue(RopeHeard.Wind, 0.8f, 0.8f));
        gusts = r.gust.many;
        if (r.hung >= 1f && !hung && r.stage == RopeStage.Hooked) cues.Add(new RopeCue(RopeHeard.Hooked, 0.8f, 0.9f));
        hung = r.hung >= 1f;
        if (Every(ref untilRuns, dt, RunsEvery, has && r.runs > 0.15f)) cues.Add(new RopeCue(RopeHeard.Runs, 0.35f + 0.5f * Mathf.Clamp01(r.runs), 1.1f + 0.3f * Mathf.Clamp01(r.runs)));
        if (Every(ref untilDrags, dt, DragsEvery, slides > 0.12f)) cues.Add(new RopeCue(RopeHeard.Drags, 0.3f + 0.4f * Mathf.Clamp01(slides), 0.9f));
        if (Every(ref untilStrains, dt, StrainsEvery, (has || outThere) && pull > 90f)) cues.Add(new RopeCue(RopeHeard.Strains, 0.15f + 0.3f * Mathf.Clamp01(pull / Full), 1.25f));
    }
}
