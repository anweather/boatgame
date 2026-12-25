using NUnit.Framework;
using UnityEngine;

// How a crew's second player sees the same fire (X17): a changed pace or a curse on one part reaches them once and is not sent again; no more is sent than the pace asked; and a save or a message cut short anywhere is refused with its reason, the boat left as new, never an error in the middle of a load.
public class PatchesSentTests
{
    const float Size = 0.25f;

    static (Patches set, Patches.Skin deck, Patches.Skin sail) Boat()
    {
        var set = new Patches();
        var deck = set.AddGrid("deck", PatchMaterial.Plank, Vector3.zero, Vector3.right * Size, Vector3.forward * Size, 6, 6);
        var sail = set.AddGrid("sail", PatchMaterial.Canvas, Vector3.up * 2f, Vector3.right * 0.5f, Vector3.up * 0.5f, 3, 3);
        set.Finish();
        return (set, deck, sail);
    }

    [Test]
    public void AChangedPaceAndACurseReachTheOtherPlayerOnceAndNothingIsSentOfABoatAtRest()
    {
        var (host, _, sail) = Boat();
        var (guest, _, guestSail) = Boat();
        var sends = new HostPatchShare(host, true);
        var takes = new HostPatchShare(guest, false);
        byte[] Next()
        {
            for (int s = 0; s < 4; s++) host.Step(0);
            return sends.Due();
        }
        takes.Take(sends.ForJoiner());
        Assert.IsNull(Next(), "at rest");
        host.Rules = host.Rules.With(PatchRule.FirePace, 1.5f);
        takes.Take(Next());
        Assert.AreEqual(1.5f, guest.Rules[PatchRule.FirePace]);
        Assert.IsNull(Next(), "the pace is not sent again");
        host.SetDials(sail, PatchDials.Flammable(2f));
        takes.Take(Next());
        Assert.AreEqual(PatchDials.Flammable(2f), guest.DialsOf(guestSail));
        Assert.IsNull(Next(), "nor the curse");
        Assert.IsNull(takes.Due(), "a guest sends nothing");
    }

    [Test]
    public void AFireIsSentNoOftenerThanAsked()
    {
        var (host, deck, _) = Boat();
        var sends = new HostPatchShare(host, true, 1f);
        sends.Due();
        host.Light(deck.At(3, 3));
        int sent = 0;
        for (int s = 0; s < 4 * 20; s++)
        {
            host.Step(0);
            if (sends.Due() != null) sent++;
        }
        Assert.That(sent, Is.InRange(18, 21), "once a second for twenty seconds");
        Assert.That(sends.Sends, Is.InRange(18, 22));
    }

    [Test]
    public void ASaveCutShortAnywhereLoadsAsNewWithItsReason()
    {
        var (set, deck, sail) = Boat();
        set.Light(deck.At(1, 1));
        set.Wet(sail.At(1, 1), Wetness.Soaked);
        for (int s = 0; s < 60; s++) set.Step(100);
        string text = PatchPack.SaveText(set);
        var (whole, _, _) = Boat();
        Assert.IsNull(PatchPack.Load(whole, text));
        Assert.AreEqual(set.Hash(), whole.Hash());
        for (int n = 1; n < text.Length; n++)
        {
            var (cut, _, _) = Boat();
            cut.Light(0);
            Assert.IsNotNull(PatchPack.Load(cut, text.Substring(0, n)), $"cut at {n}");
            Assert.AreEqual(0, cut.CountOf(cut.Caught), $"cut at {n}, as new");
        }
    }

    [Test]
    public void AMessageCutShortAnywhereIsRefusedAndChangesNothing()
    {
        var (host, deck, sail) = Boat();
        host.Light(deck.At(1, 1));
        host.Rules = host.Rules.With(PatchRule.FirePace, 1.5f);
        host.SetDials(sail, PatchDials.Flammable(2f));
        byte[] message = PatchPack.Whole(host);
        for (int n = 0; n < message.Length; n++)
        {
            var (guest, _, _) = Boat();
            ulong before = guest.Hash();
            var cut = new byte[n];
            System.Array.Copy(message, cut, n);
            Assert.Throws<System.FormatException>(() => PatchPack.Take(guest, cut), $"cut at {n} of {message.Length}");
            Assert.AreEqual(before, guest.Hash());
            Assert.AreEqual(PatchRules.Default, guest.Rules);
        }
    }

    [Test]
    public void AStillOfAThingIsWrittenAsItWasWhileItBurnsOn()
    {
        var set = new Patches();
        set.AddGrid("deck", PatchMaterial.Plank, Vector3.zero, Vector3.right * 0.25f, Vector3.forward * 0.25f, 12, 8);
        set.Finish();
        for (int i = 0; i < 20; i++) set.Wet(i, Wetness.Soaked);
        set.Light(60);
        for (int s = 0; s < 30; s++) set.Step(0.2f);
        string text = PatchPack.SaveText(set);
        var still = set.Still();
        for (int s = 0; s < 200; s++) set.Step(0.2f);
        Assert.AreEqual(text, PatchPack.SaveText(still));
        Assert.AreNotEqual(text, PatchPack.SaveText(set));
    }
}
