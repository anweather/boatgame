using System;
using System.Collections.Generic;
using UnityEngine;

// The new village as a game world holds it on the Evening Door (#1631, D8, behind -new-home): the plan (NewVillage), the same in every world and for every player, found on the island's own ground and then set down on the ground as it is drawn and walked, with no earth moved: a home on stones stands on as many as the slope asks for (OnTheGround). The island is told what is taken (Clear), so nothing grows where a home, a way or the camp will be, and which ground is trodden (Worn) by who is there as the island is raised: each way from the day somebody first goes along it, darker for ten days; the ground at what is done there; and the camp's bare ring, which has greened over by the thirtieth day. Laid the first time somebody asks, on the worker that asks.
public sealed class NewHomeLaid
{
    public const string Flag = "-new-home";
    public const int Seed = 1;
    public const float HutKeeps = 2.2f, WayKeeps = 1.1f, PieceKeeps = 1.2f, CampKeeps = 1.5f, FringeWide = 1.1f, WornMost = 0.85f, LifeKeeps = 1.3f, WearsIn = 10f, GreenedBy = 30f, WaterFrom = 3f;

    public static readonly Vector2 SeenFrom = new(EveningDoorIsle.GateSea - 58f, EveningDoorIsle.SeawayNorth);

    public static bool On => CommandLine.Has(Flag);

    static NewHomeLaid handed;

    public static NewHomeLaid Handed => IslandWorld.Current.EveningDoorGround == null ? null : handed;

    public static Func<VillageRising> Now;
    public Func<Vector2, bool> alsoClear;
    public Func<Vector2, VillageRising, float> alsoWorn;

    public readonly EveningDoorIsle isle;
    readonly Func<Vector2, float> drawn;
    readonly Lazy<NewVillagePlan> plan;

    public NewHomeLaid(EveningDoorIsle isle, Func<Vector2, float> drawn)
    {
        this.isle = isle;
        this.drawn = drawn;
        plan = new Lazy<NewVillagePlan>(() =>
        {
            var laid = OnTheGround(isle.LaidVillage(Seed), drawn);
            laid.seenFrom = SeenFrom;
            return laid;
        });
    }

    public NewVillagePlan Plan => plan.Value;

    Vector2[] toTheWater;
    VillageRising asked;
    List<LifeNow> lived;

    public Vector2[] ToTheWater => toTheWater ??= NewHomeFeet.On(Plan).Way(Plan.village.huts[HomeVillageData.Kept].DoorOut, EveningDoorIsle.WaterDrawn).ToArray();

    public float Ground(Vector2 p) => drawn(p);

    public static NewHomeLaid HandIn(EveningDoorIsle isle, MadeGround ground)
    {
        var laid = handed = isle == null ? null : new NewHomeLaid(isle, p => ground.Shape(p, out _, out _, out _));
        if (laid == null) return null;
        isle.shape.kept.clear = laid.Clear;
        var before = ground.covers;
        ground.covers = (look, at, colour) =>
        {
            var c = before == null ? colour : before(look, at, colour);
            float worn = Now == null ? 0f : laid.Worn(at, Now());
            return worn <= 0f ? c : Color.Lerp(c, look == MadeLook.Beach ? c * 0.86f : RisingHome.Trodden, worn * WornMost);
        };
        return laid;
    }

    public static NewVillagePlan OnTheGround(NewVillagePlan laid, Func<Vector2, float> drawn)
    {
        var v = laid.village;
        v.site.height = (x, z) => drawn(new Vector2(x, z));
        v.works = null;
        v.pads.Clear();
        foreach (var h in v.huts)
        {
            float was = h.floor, low = float.MaxValue, high = float.MinValue;
            foreach (var p in h.Footprint(0.4f))
            {
                float g = drawn(p);
                low = Mathf.Min(low, g);
                high = Mathf.Max(high, g);
            }
            (h.groundLow, h.groundHigh, h.pad) = (low, high, -1);
            if (h.raise == HomeRaise.Platform) h.raise = HomeRaise.Footing;
            h.floor = h.form == HomeForm.Shed ? low : h.raise == HomeRaise.Stilts ? Mathf.Max(high + HomeVillage.StiltClear, low + HomeVillage.StiltClear + HomeVillage.StiltLowest) : high + HomeVillage.FloorUp;
            if (h.raise == HomeRaise.Stilts) h.stepFootHigh = drawn(h.stepFoot);
            foreach (var t in v.things)
                if (t.hut == h.index) t.y = t.inside ? t.y + h.floor - was : t.under ? drawn(t.at) : drawn(t.at) + (t.onWall ? h.floor - was : 0f);
        }
        return laid;
    }

    public bool Near(Vector2 p) => (p - EveningDoorIsle.VillageFire).sqrMagnitude < 130f * 130f || (p - EveningDoorIsle.Landing).sqrMagnitude < 110f * 110f;

    public bool Clear(Vector2 p)
    {
        if (!Near(p)) return false;
        var v = Plan.village;
        foreach (var h in v.huts)
            if (h.Outside(p) < HutKeeps + (h.form == HomeForm.Shed ? 0f : 0.8f)) return true;
        foreach (var w in v.ways)
            if (w.Distance(p) < w.wide * 0.5f + WayKeeps) return true;
        foreach (var piece in v.pieces)
            if (piece.keep > 0f && NewVillage.WorkOf(piece.kind) < 0 && piece.Outside(p) < PieceKeeps) return true;
        foreach (var s in v.shore)
            if (s.Outside(p) < PieceKeeps) return true;
        foreach (var o in NewHomeLife.On(Plan).places)
            if (o.Outside(p) < LifeKeeps) return true;
        if (alsoClear != null && alsoClear(p)) return true;
        return (p - Plan.camp.fire).magnitude < NewCamp.Round + CampKeeps || (p - v.site.middle).magnitude < 8f || NewHomeStands.HopsAt(v) is { } hops && (hops - p).magnitude < 3f;
    }

    static float Along(Vector2 p, Vector2[] line)
    {
        float least = float.MaxValue;
        for (int i = 1; i < line.Length; i++) least = Mathf.Min(least, HomeWay.Segment(p, line[i - 1], line[i]));
        return least;
    }

    public float Worn(Vector2 p, VillageRising rising)
    {
        if (rising == null || rising.PeopleAshore == 0 || !Near(p)) return 0f;
        var v = Plan.village;
        float most = 0f;
        void At(float outside, float share) => most = Mathf.Max(most, Mathf.Clamp01(1f - outside / FringeWide) * share);
        float day = (float)rising.DaysSinceLanding;
        float Since(double done, float from, float to, float over = WearsIn) => double.IsInfinity(done) || done > rising.now ? 0f : Mathf.Lerp(from, to, Mathf.Clamp01((float)((rising.now - done) / rising.settings.daySeconds) / over));
        float left = 0f;
        foreach (var t in rising.things)
            if (t.kind == RisingKind.Home && rising.Landed(t.which)) left = double.IsInfinity(t.done) ? float.PositiveInfinity : Mathf.Max(left, (float)((t.done - rising.deeds.FirstLanding) / rising.settings.daySeconds));
        float greened = float.IsInfinity(left) || day <= left ? 0f : Mathf.Clamp01((day - left) / Mathf.Max(4f, GreenedBy - left));
        At((p - Plan.camp.fire).magnitude - (NewCamp.SailsOut + 1.5f) * (1f - 0.75f * greened), (0.55f + 0.35f * Mathf.Clamp01(day / 3f)) * (1f - greened));
        At((p - Plan.camp.fire).magnitude - 1f, 0.7f);
        foreach (var h in v.huts)
        {
            if (rising.Home(h.index) < RisingStage.Ground) continue;
            At(h.Outside(p) - 0.8f, 0.85f);
            At((p - h.DoorOut).magnitude - 0.9f, 1f);
        }
        var commons = rising.things[0];
        double lived_ = double.PositiveInfinity;
        foreach (var t in rising.things)
            if (t.kind == RisingKind.Home) lived_ = Math.Min(lived_, t.done);
        foreach (var w in v.ways)
        {
            double from = w.hut >= 0 ? (rising.Thing(RisingKind.Home, w.hut) ?? rising.Thing(RisingKind.CanoeShed, w.hut))?.raisedFrom ?? double.PositiveInfinity : w.kind is HomeWayKind.Landing ? commons.begun : w.kind is HomeWayKind.Work or HomeWayKind.Shed && rising.PeopleHoused > 12 ? lived_ : double.PositiveInfinity;
            float worn = Since(from, 0.4f, 0.6f + 0.4f * w.worn);
            if (worn > 0f) At(w.Distance(p) - w.wide * 0.5f, worn);
        }
        if (commons.Begun) At((p - v.site.middle).magnitude - 4.5f, 0.95f);
        if (asked != rising) (lived, asked) = (NewHomeLife.On(Plan).Of(rising), rising);
        var now = lived;
        foreach (var n in now)
        {
            if (n.Thing.kind is LifeKind.WhiteStones or LifeKind.OldBoard) continue;
            float share = Since(n.begun, 0.3f, n.Thing.kind is LifeKind.YoungPalms ? 0.45f : 0.85f);
            if (n.Thing.kind != LifeKind.Garden || n.Whole) At(n.place.Outside(p) - (n.Thing.kind is LifeKind.Swing or LifeKind.NetFrame ? 0.9f : 0.35f), share);
            foreach (var t in NewHomeLife.On(Plan).trails)
                if (t.kind == n.Thing.kind) At(Along(p, t.line) - t.wide * 0.5f, Since(n.begun, 0.12f, t.kind == LifeKind.Lookout ? 0.8f : 0.7f));
        }
        if (alsoWorn != null) most = Mathf.Max(most, alsoWorn(p, rising));
        float water = Since(lived_, 0.1f, 0.75f, 14f);
        if (water > 0f) At(Along(p, ToTheWater) - 0.35f, water);
        return most;
    }
}
