// The old fire behind a great fall kept as the game's other fires are (688): one for the world whether its island stands or not, so a save holds it like every other thing's patches (PatchThings) and the one who keeps the world works it out and tells the others (HostPatchShare); a crew mate who holds a torch to it says where the flame is, for the keeper may be far off. Plain sums; what is drawn of it is RiverRaisingStep's.
using System.Collections.Generic;
using UnityEngine;

public sealed class OldFireKept
{
    public const string Name = "the old fire behind the great fall";
    public const int DeedFlame = 1;
    public const float TorchReach = 0.6f, HeldFor = 0.6f, TellsEvery = 0.25f, Near = 1.5f, CoolsFor = 90f;
    const int StepsAtOnce = 8;

    public interface IToTheOthers
    {
        bool Keeper { get; }
        bool Together { get; }
        bool Crew { get; }
        void Patches(byte[] message);
        void Ask();
        void Flame(Vector3 at);
    }

    readonly IToTheOthers others;
    public readonly OldFireBurns burns = new(Vector3.zero, Sticks());
    readonly List<Vector3> flames = new();
    Vector3 told;
    float toldFor, telling, owed, awakeFor;
    HostPatchShare share;
    bool asked;

    public OldFireKept(IToTheOthers others)
    {
        this.others = others;
        share = new HostPatchShare(burns.set, others.Keeper);
        PatchThings.Keep(Name, burns.set, Taken, Asked, null, Deed);
    }

    static List<RiverTrunk> Sticks()
    {
        var sticks = new List<RiverTrunk>();
        for (int k = 0; k < OldFire.Laid; k++)
        {
            Vector3 out_ = new(RiverNoise.Wave(k / (float)OldFire.Laid + 0.25f), 0f, RiverNoise.Wave(k / (float)OldFire.Laid));
            sticks.Add(new RiverTrunk { from = out_ * 0.27f + Vector3.up * 0.03f, to = out_ * -0.05f + Vector3.up * 0.32f, thick = OldFire.StickThick });
        }
        return sticks;
    }

    public bool Burning => burns.Burning;

    public bool BurntDown => !burns.Burning && burns.Burnt > 0.5f;

    void Taken(byte[] message)
    {
        if (share.WorksThemOut) return;
        try { share.Take(message); }
        catch (System.FormatException) { asked = false; }
    }

    void Asked()
    {
        if (share.WorksThemOut && others.Together) others.Patches(share.ForJoiner());
    }

    void Deed(int deed, Vector3 at)
    {
        if (deed == DeedFlame && share.WorksThemOut) (told, toldFor) = (at, HeldFor);
    }

    public void Step(float seconds, in PatchAir air, IReadOnlyList<Vector3> torches)
    {
        if (share.WorksThemOut != others.Keeper) (share, asked) = (new HostPatchShare(burns.set, others.Keeper), false);
        if (share.WorksThemOut) Keeps(seconds, air, torches);
        else Tells(seconds, torches);
    }

    void Keeps(float seconds, in PatchAir air, IReadOnlyList<Vector3> torches)
    {
        flames.Clear();
        for (int k = 0; k < torches.Count; k++)
            if (torches[k].sqrMagnitude < Near * Near) flames.Add(torches[k]);
        if (toldFor > 0f) flames.Add(told);
        toldFor -= seconds;
        awakeFor = flames.Count > 0 || Burning ? CoolsFor : awakeFor - seconds;
        if (awakeFor > 0f)
        {
            float step = burns.set.StepSeconds;
            owed = Mathf.Min(owed + seconds, step * StepsAtOnce);
            for (; owed >= step; owed -= step) burns.Step(step, air, flames, TorchReach);
        }
        if (others.Together && share.Due() is { } due) others.Patches(due);
    }

    void Tells(float seconds, IReadOnlyList<Vector3> torches)
    {
        if (!asked && others.Crew)
        {
            asked = true;
            others.Ask();
        }
        telling -= seconds;
        if (telling > 0f) return;
        for (int k = 0; k < torches.Count; k++)
        {
            var t = torches[k];
            if (t.sqrMagnitude > Near * Near) continue;
            telling = TellsEvery;
            others.Flame(t);
            return;
        }
    }
}
