// Who works a thing's patches out and how the others learn them (X17, D38; the user: "Host for now, but let's be flexible here if we change in future"). IPatchShare is the face the game calls, one a thing: WorksThemOut says whether this machine steps the patches (and so whether a guest's torch or bucket is done here or sent to the host as the hands' other deeds are), Due what to send the others now (called each frame), ForJoiner the whole set, which goes to every crew member when one joins and so brings them all up to now (B435: what changed before it is dropped, not sent after it again), Take what came. HostPatchShare is the one way built: the host steps and sends what changed a few times a second (PatchPack.Changes), with the rules and the dials when they change, and the whole set to everyone at once when the host's set was taken whole or its clock went back (B464: a load); a guest only takes. Lockstep, every machine stepping the same sums from the same deeds, could take its place behind the same face. Plain C#, built in the core.
public interface IPatchShare
{
    Patches Set { get; }
    bool WorksThemOut { get; }
    byte[] Due();
    byte[] ForJoiner();
    PatchPack.Taken Take(byte[] message);
}

public sealed class HostPatchShare : IPatchShare
{
    public const float SendsASecond = 4f;

    readonly bool host;
    readonly float every;
    PatchState[] sent;
    PatchRules rulesSent;
    PatchDials dialsSent;
    readonly System.Collections.Generic.List<PatchDials> skinDialsSent = new();
    double lastAt = double.NegativeInfinity;
    int settlesSeen;

    public HostPatchShare(Patches set, bool host, float sendsASecond = SendsASecond)
    {
        Set = set;
        this.host = host;
        every = 1f / sendsASecond;
        sent = PatchPack.Snapshot(set);
        rulesSent = set.Rules;
        dialsSent = set.CopyDials(skinDialsSent);
        settlesSeen = set.Settles;
    }

    public Patches Set { get; }

    public bool WorksThemOut => host;

    public long BytesSent { get; private set; }

    public int Sends { get; private set; }

    public byte[] Due()
    {
        if (!host) return null;
        if (Set.Settles != settlesSeen || Set.Seconds < lastAt)
        {
            lastAt = Set.Seconds;
            var whole = ForJoiner();
            BytesSent += whole.Length;
            Sends++;
            return whole;
        }
        if (Set.Seconds - lastAt < every - 1e-6) return null;
        lastAt = Set.Seconds;
        return Changed();
    }

    byte[] Changed()
    {
        bool rules = !Set.Rules.Equals(rulesSent);
        bool dialsChanged = !Set.HasDials(dialsSent, skinDialsSent);
        if (!rules && !dialsChanged && !PatchPack.AnyChange(Set, sent)) return null;
        var message = PatchPack.Changes(Set, sent, rules, dialsChanged);
        sent = PatchPack.Snapshot(Set, sent);
        rulesSent = Set.Rules;
        dialsSent = Set.CopyDials(skinDialsSent);
        BytesSent += message.Length;
        Sends++;
        return message;
    }

    public byte[] ForJoiner()
    {
        if (!host) return null;
        sent = PatchPack.Snapshot(Set, sent);
        rulesSent = Set.Rules;
        dialsSent = Set.CopyDials(skinDialsSent);
        settlesSeen = Set.Settles;
        return PatchPack.Whole(Set);
    }

    public PatchPack.Taken Take(byte[] message)
    {
        if (host) return null;
        var taken = PatchPack.Take(Set, message);
        settlesSeen = Set.Settles;
        sent = PatchPack.Snapshot(Set, sent);
        rulesSent = Set.Rules;
        dialsSent = Set.CopyDials(skinDialsSent);
        return taken;
    }
}
