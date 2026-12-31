// The old fire behind a great fall lit again (646), by the game's own rule for fires (PatchFire, D38) and nothing of its own: the sticks laid in its ring are cut in patches of timber over a few of dry heather, a lit torch held within a torch's reach heats them until the heather catches and the sticks from it, and they burn through; the rock over them is a skin that shelters and never burns, so the rain that puts out every fire under the sky does not reach this one. Plain sums.
using System.Collections.Generic;
using UnityEngine;

public sealed class OldFireBurns
{
    const int ALong = 5, RoofAcross = 9;
    const float RoofWide = 0.3f, RoofUp = 2.2f;

    public readonly Patches set = new();
    public readonly PatchFire fire;
    readonly Vector3 middle;
    float owed;

    public OldFireBurns(OldFire old)
    {
        middle = old.at;
        foreach (var stick in old.laid) set.AddSkin("a stick", PatchMaterial.MastTimber, ALong, 1, 0.1f, (int c, int r, out Vector3 at) => Told(Vector3.Lerp(stick.from, stick.to, (c + 0.5f) / ALong), out at), false, 0.16f);
        var heather = set.AddSkin("dry heather", PatchMaterial.Thatch, 2, 2, 0.1f, (int c, int r, out Vector3 at) => Told(old.at + new Vector3((c - 0.5f) * 0.12f, 0.08f, (r - 0.5f) * 0.12f), out at), false, 0.2f);
        for (int a = 0; a < old.laid.Count; a++) set.LinkSkins(heather, set.Skins[a], 0.24f);
        for (int a = 0; a < old.laid.Count; a++)
            for (int b = a + 1; b < old.laid.Count; b++) set.LinkSkins(set.Skins[a], set.Skins[b], 0.22f);
        set.AddSkin("the rock over it", PatchMaterial.MastTimber, RoofAcross, RoofAcross, RoofWide, (int c, int r, out Vector3 at) => Told(old.at + new Vector3((c - RoofAcross / 2) * RoofWide, RoofUp, (r - RoofAcross / 2) * RoofWide), out at));
        set.Finish();
        fire = new PatchFire(new PatchWeather(set));
    }

    static bool Told(Vector3 is_, out Vector3 at)
    {
        at = is_;
        return true;
    }

    public bool Burning => set.BurningCount > 0;

    public float Burns => Mathf.Clamp01(set.BurningCount / 8f);

    public float Warmed
    {
        get
        {
            for (int i = 0; i < set.Count; i++) if (set.Smokes(i)) return 1f;
            return 0f;
        }
    }

    public void Step(float seconds, in PatchAir air, IEnumerable<Vector3> torches, float reach)
    {
        owed = Mathf.Min(owed + seconds, 2f);
        while (owed >= set.StepSeconds)
        {
            owed -= set.StepSeconds;
            foreach (var head in torches)
                if ((head - middle).sqrMagnitude < 9f)
                    foreach (int i in fire.Within(head, reach)) fire.HoldFlame(i);
            fire.Step(air);
        }
    }
}
