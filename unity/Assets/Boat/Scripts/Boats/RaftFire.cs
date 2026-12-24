using System.Collections.Generic;
using UnityEngine;

// A raft on fire (#1592, the user, 2026-12-23: only what is dry on her burns, sail, rope, mats and cargo; the wet logs never do; she still floats afterwards): her sail, halyard, sheets and laid mat cut into the ship's own patches, and her logs and mast in patches that the sea keeps soaked, which by the patches' own rule never catch and only blacken. The sail's patches stand where the cloth is now, by how far it is hoisted and where its boom swings. A sail wet by rain or spray is wet through. The sail let down while it burns falls over the side and is out; so does one whose halyard has burnt through, and it cannot be hoisted until a new one is had ashore. What burns through is gone from the sail at once; nothing here ever touches her hull. Burning scraps fall from the cloth and blacken the logs under it. The black on her logs wears off by itself, the mast's when she is mended. BoatPatches.Raft is another thing: a bare boat of dry timber the patches' own tests burn. Plain C#, built in the core.
public sealed class RaftFire : BurningThing
{
    public const float FallsUnder = 0.15f, LeastSet = 0.04f, HalyardAside = 0.12f, HalyardFoot = 0.3f;
    public const float ClothSpreads = 0.42f, Scraps = 6f;
    public const float BlackensAt = 0.8f, WearsFrom = 1200f, WearsOver = 2400f, Calm = 3f;
    public const float BucketEvery = 3f, HandsEvery = 1.2f, BucketReach = 2.6f, HandsReach = 1.8f, HandsWide = 0.3f, BucketWide = 0.6f;

    public readonly Patches.Skin deck, mast, sail, halyard, port, starboard, mat;
    readonly bool[] wood, cloth;
    readonly Wetness[] was;
    readonly float[] worn;

    public float Hoisted { get; private set; } = 1f;
    public float Boom { get; private set; } = 60f;
    public bool HasMat { get; private set; }
    public bool SailWet { get; private set; }
    public int Fell { get; private set; }
    public float QuietFor { get; private set; }
    float rained, dried;
    Quaternion sailTurn = Quaternion.identity;
    Vector3 portClew, starboardClew;

    public RaftFire() : base(Cut())
    {
        deck = Named("the raft, the deck");
        mast = Named("the raft, the mast");
        sail = Named("the raft, the sail");
        halyard = Named("the halyard");
        port = Named("the port sheet");
        starboard = Named("the starboard sheet");
        mat = Named("the mat");
        wood = new bool[set.Count];
        cloth = new bool[set.Count];
        was = new Wetness[set.Count];
        worn = new float[set.Count];
        for (int i = 0; i < set.Count; i++)
        {
            wood[i] = set.SkinOf(i) == deck || set.SkinOf(i) == mast;
            cloth[i] = !wood[i];
            worn[i] = WearsFrom + WearsOver * Seeded.Unit(1592, i, 0);
        }
        set.SetDials(sail, new PatchDials(1f, ClothSpreads, 1f));
        Whole();
        Trim(1f, Boom);
        Place(Vector3.zero, Quaternion.identity);
    }

    static readonly BoatDesign D = RaftKeeps.Design;
    static float Clear => RaftKeeps.MastWidth * 0.5f + RaftKeeps.YardRound + SailShape.ClothGap;
    public static float YardHigh => RaftKeeps.SailFoot + RaftKeeps.Tall;

    static Patches Cut()
    {
        var set = new Patches();
        PatchShapes.Flat(set, "the raft, the deck", PatchMaterial.MastTimber, 0f, -D.length * 0.5f, D.length * 0.5f, D.beam * 0.5f, (x, z) => true);
        PatchShapes.Mast(set, "the raft, the mast", new Vector3(0f, 0f, D.mastForward), YardHigh + 0.4f, RaftKeeps.MastWidth);
        PatchShapes.Sail(set, "the raft, the sail", new Vector3(0f, RaftKeeps.SailFoot, D.mastForward + Clear), Vector3.right, RaftKeeps.Tall, RaftKeeps.Wide, RaftKeeps.Wide);
        PatchShapes.Strip(set, "the halyard", PatchMaterial.Canvas, new Vector3(HalyardAside, HalyardFoot, D.mastForward), new Vector3(HalyardAside, YardHigh, D.mastForward));
        foreach (int side in new[] { -1, 1 })
            PatchShapes.Strip(set, side < 0 ? "the port sheet" : "the starboard sheet", PatchMaterial.Canvas, RaftKeeps.Cleat(side), new Vector3(side * RaftKeeps.Wide * 0.5f, RaftKeeps.SailFoot, D.mastForward));
        var m = RaftSteps.Mat;
        float along = PatchShapes.WoodPatch;
        int cols = PatchShapes.Fit(m.hi.x - m.lo.x, along), rows = PatchShapes.Fit(m.hi.z - m.lo.z, along);
        set.AddSkin("the mat", PatchMaterial.Wattle, cols, rows, along, (int c, int r, out Vector3 p) =>
        {
            p = new Vector3(Mathf.Lerp(m.lo.x, m.hi.x, (c + 0.5f) / cols), m.hi.y, Mathf.Lerp(m.lo.z, m.hi.z, (r + 0.5f) / rows));
            return true;
        });
        set.Finish();
        return set;
    }

    Patches.Skin Named(string name)
    {
        foreach (var s in set.Skins)
            if (s.name == name) return s;
        throw new System.ArgumentException(name);
    }

    public override bool There(int i) => !set.Open(i) && (HasMat || set.SkinOf(i) != mat);

    public override float Feels(int i, Vector3 way) => way.y < 0f && set.SkinOf(i) == deck ? Scraps : 1f;

    public bool IsWood(int i) => wood[i];

    public override Vector3 LocalNow(int i)
    {
        var skin = set.SkinOf(i);
        if (skin == sail)
        {
            var (col, row) = set.SpotOf(i);
            return OnSail((col + 0.5f) / sail.cols, (row + 0.5f) / sail.rows);
        }
        if (skin == port || skin == starboard)
            return Vector3.Lerp(RaftKeeps.Cleat(skin == port ? -1 : 1), skin == port ? portClew : starboardClew, (set.SpotOf(i).row + 0.5f) / skin.rows);
        return set.PlaceOf(i);
    }

    Vector3 OnSail(float u, float v) =>
        sailTurn * new Vector3((u - 0.5f) * RaftKeeps.Wide, RaftKeeps.SailFoot + v * RaftKeeps.Tall * Mathf.Max(Hoisted, LeastSet), Boom < 0f ? -Clear : Clear) + new Vector3(0f, 0f, D.mastForward);

    public bool SailBurns => set.CountOf(set.Burning, sail) > 0;

    public bool Trim(float hoisted, float boom)
    {
        bool falls = Hoisted > FallsUnder && hoisted <= FallsUnder && set.BurningCount > 0 && SailBurns;
        Pose(hoisted, boom);
        if (!falls) return false;
        for (int i = sail.first; i < sail.End; i++)
            if (There(i)) set.Douse(i);
        SailWet = true;
        Fell++;
        return true;
    }

    public void Pose(float hoisted, float boom)
    {
        Hoisted = hoisted;
        Boom = boom;
        sailTurn = RaftKeeps.SailTurn(boom);
        Vector3 a = OnSail(0f, 0f), b = OnSail(1f, 0f);
        (portClew, starboardClew) = a.x < b.x ? (a, b) : (b, a);
    }

    public void Laid(bool mat)
    {
        if (HasMat == mat) return;
        HasMat = mat;
        QuietFor = 0f;
    }

    public void Whole()
    {
        for (int i = 0; i < set.Count; i++) set.Put(i, default);
        KeepSoaked();
        rained = dried = 0f;
        SailWet = false;
        System.Array.Clear(was, 0, was.Length);
        QuietFor = 0f;
    }

    public void Mend(bool newSail)
    {
        for (int i = 0; i < set.Count; i++)
        {
            var skin = set.SkinOf(i);
            if (skin == deck || skin == sail && !newSail) continue;
            set.Put(i, default);
            was[i] = Wetness.Dry;
        }
        if (newSail) SailWet = false;
        KeepSoaked();
        QuietFor = 0f;
    }

    public void Loaded()
    {
        KeepSoaked();
        for (int i = 0; i < was.Length; i++) was[i] = set.WetnessOf(i);
        QuietFor = 0f;
    }

    public int LightTheFoot()
    {
        int lit = 0;
        for (int c = sail.cols / 2 - 1; c <= sail.cols / 2; c++)
            if (set.Light(sail.At(c, 0))) lit++;
        QuietFor = 0f;
        return lit;
    }

    void KeepSoaked()
    {
        for (int i = 0; i < wood.Length; i++)
            if (wood[i]) set.Wet(i, Wetness.Soaked);
    }

    public void Struck()
    {
        var yard = at + turn * new Vector3(0f, RaftKeeps.SailFoot + RaftKeeps.Tall * Mathf.Max(Hoisted, LeastSet), D.mastForward);
        float reach = set.Rules[PatchRule.StrikeReach];
        for (int i = 0; i < now.Length; i++)
            if (There(i) && (now[i] - yard).sqrMagnitude <= reach * reach) set.Heat(i, set.Rules[PatchRule.StrikeHeat]);
        QuietFor = 0f;
    }

    public void Weather(float seconds, in RaftAir air)
    {
        if (air.rain > 0f)
        {
            dried = 0f;
            rained += air.rain * seconds;
            if (rained >= set.Rules[PatchRule.RainDamps]) SailWet = true;
        }
        else
        {
            rained = 0f;
            if (SailWet && (dried += set.Rules.Drying(air.sun, air.Dries) * seconds) >= PatchMaterial.Canvas.soakedDries + PatchMaterial.Canvas.dampDries) SailWet = false;
        }
    }

    public void Wake()
    {
        if (QuietFor < Calm) return;
        QuietFor = 0f;
        for (int i = 0; i < set.Count; i++)
            if (cloth[i])
            {
                if (SailWet) set.Wet(i, Wetness.Soaked);
                else if (There(i) && set.WetnessOf(i) != Wetness.Dry) set.Put(i, new PatchState(0, Wetness.Dry, false, false, set.Scorched(i), 0, set.StateOf(i).burnStep, 0));
                was[i] = set.WetnessOf(i);
            }
    }

    public bool Asleep => QuietFor >= Calm;

    public void Step(in RaftAir air)
    {
        Weather(set.StepSeconds, air);
        for (int i = 0; i < set.Count; i++)
        {
            if (!cloth[i] || !There(i)) continue;
            if (now[i].y <= air.seaAt(now[i]) + air.spray) set.Wet(i, Wetness.Soaked);
        }
        KeepSoaked();
        FireAcross.AmongParts(this, air.wind);
        fire.Step(air.rain, air.sun, air.Dries);
        bool hot = false;
        for (int i = 0; i < set.Count; i++)
        {
            if (wood[i])
            {
                Blacken(i);
                continue;
            }
            var w = set.WetnessOf(i);
            if (w == Wetness.Damp && was[i] == Wetness.Dry) set.Wet(i, w = Wetness.Soaked);
            was[i] = w;
            hot |= set.Smokes(i);
        }
        QuietFor = hot ? 0f : QuietFor + set.StepSeconds;
    }

    void Blacken(int i)
    {
        if (set.Scorched(i) || set.HeatOf(i) < PatchMaterial.MastTimber.catchHeat * set.Rules[PatchRule.SoakedHolds] * BlackensAt) return;
        var s = set.StateOf(i);
        set.Put(i, new PatchState(s.heat, s.wet, false, false, true, s.pitch, s.burnStep, s.dryMs, false));
        worn[i] = WearsFrom + WearsOver * Seeded.Unit(1592, i, 0);
    }

    public bool WearOff(float seconds)
    {
        bool any = false;
        for (int i = deck.first; i < deck.End; i++)
        {
            if (!set.Scorched(i) || (worn[i] -= seconds) > 0f) continue;
            var s = set.StateOf(i);
            set.Put(i, new PatchState(s.heat, s.wet, false, false, false, s.pitch, s.burnStep, s.dryMs, false));
            any = true;
        }
        if (any) QuietFor = 0f;
        return any;
    }

    public int Black => set.CountOf(set.Scorched, deck);

    public float SailBurnt => set.CountOf(set.BurntThrough, sail) / (float)sail.Count;

    public bool HalyardBurnt => set.CountOf(set.BurntThrough, halyard) > 0;

    public bool SheetBurnt => set.CountOf(set.BurntThrough, port) + set.CountOf(set.BurntThrough, starboard) > 0;

    public bool Harmed => SailBurnt > 0f || HalyardBurnt || SheetBurnt;

    public bool GoneFromSail(float u, float v)
    {
        int i = sail.At(Mathf.Clamp(Mathf.FloorToInt(u * sail.cols), 0, sail.cols - 1), Mathf.Clamp(Mathf.FloorToInt(v * sail.rows), 0, sail.rows - 1));
        return i >= 0 && set.BurntThrough(i);
    }
}
