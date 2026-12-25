using System;

// The trial rule of #1342: a strike's harm is the struck mast's charge times TakenIn(set), the share of the odds its sail leaves; under CrackFrom the masthead is scorched and the sail's head singed, under SplitFrom the mast is cracked (its sail sets only reefed until mended), from SplitFrom it splits as MastLightning does today.
public static class StrikeHarmTrial
{
    public enum Band { Scorched, Cracked, Split }

    public const float CrackFrom = 1f / 3f, SplitFrom = 2f / 3f, CrackedSetsAtMost = 0.5f;

    public static float Harm(float charge, float set) => charge * MastLightning.TakenIn(set);

    public static Band Of(float harm) => harm < CrackFrom ? Band.Scorched : harm < SplitFrom ? Band.Cracked : Band.Split;

    public static void Check()
    {
        bool held = HeldGlow.On;
        HeldGlow.On = false;
        Expect(Of(Harm(1f, 1f)) == Band.Split, "a full sail at a charge of 1 splits the mast");
        Expect(Of(Harm(1f, 0f)) == Band.Cracked, "furled at a charge of 1 (half the odds as built) cracks it");
        Expect(Of(Harm(0.41f, 1f)) == Band.Cracked, "the raft's mast in a great storm's heart cracks");
        Expect(Of(Harm(0.41f, 0f)) == Band.Scorched, "the raft furled is scorched");
        Expect(Of(Harm(2f, 0f)) == Band.Split, "at the most, furled as built still splits");
        HeldGlow.On = true;
        Expect(Of(Harm(1f, 0f)) == Band.Scorched, "held, furled at a charge of 1 keeps a fifth: scorched");
        Expect(Of(Harm(2f, 0f)) == Band.Cracked, "held, furled at the most: cracked");
        HeldGlow.On = held;
    }

    static void Expect(bool ok, string what)
    {
        if (!ok) throw new InvalidOperationException("band check failed: " + what);
        Console.Error.WriteLine("ok: " + what);
    }
}
