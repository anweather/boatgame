using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The bench's layouts and its clock (#1442): the raft beside the ship, both floating at their own level on a still sea, her sides soaked to the waterline; two of the village's huts a gap apart; a run that lights one, steps the crossing and then each thing, and keeps when the other first smoked, had a square metre smoking, caught and had a square metre alight.
public sealed class Told
{
    public float lit = float.NaN, smoke = float.NaN, metre = float.NaN, caught = float.NaN, alight = float.NaN;
    public string first = "";
    public int most, ended;
    public bool Catches => !float.IsNaN(caught);
    public float Warning => caught - smoke;
}

public static class Bench
{
    public const float Sun = 0.5f, Fresh = 8f;
    public static readonly float[] Winds = { 4f, 8f, 13f, 20f, 28f };

    static HullWater WaterOf(BoatDesign d)
    {
        var (verts, tris) = HullPlan.Shell(d);
        var w = new HullWater { waterlineLength = d.WaterlineLength, dragMass = d.mass };
        w.Load(verts.ToArray(), tris.ToArray(), verts.Max(v => v.z) - verts.Min(v => v.z));
        return w;
    }

    static readonly Lazy<float> shipLevel = new(() => -WaterOf(BoatDesign.Ship).Afloat(BoatDesign.Ship.mass)), raftLevel = new(() => -WaterOf(BoatDesign.Raft).Afloat(BoatDesign.Raft.mass));

    public static Standing Ship()
    {
        var s = new Standing("the ship", BoatPatches.Ship()) { at = new Vector3(0f, -shipLevel.Value, 0f) };
        new BoatSoak(s.fire.weather, s.set, true).Soak(p => shipLevel.Value, float.NegativeInfinity);
        return s;
    }

    public static Standing Raft()
    {
        var s = new Standing("the raft", BoatPatches.Raft()) { at = new Vector3(0f, -raftLevel.Value, 0f) };
        s.fire.weather.SoakUnder(p => raftLevel.Value);
        return s;
    }

    public static void Beside(Standing ship, Standing raft, float gap)
    {
        float side = 0f;
        for (int i = 0; i < ship.set.Count; i++)
        {
            var p = ship.World(i);
            if (p.y > 0f && p.y < 1.5f && Mathf.Abs(p.z) < 2f) side = Mathf.Max(side, Mathf.Abs(p.x));
        }
        raft.at = new Vector3(-side - gap - BoatDesign.Raft.beam * 0.5f, raft.at.y, 0f);
    }

    public static void LightRaft(Standing raft)
    {
        if (raft.fire.DropLantern(new Vector3(0f, 0f, 0f)) == 0) throw new InvalidOperationException("the lantern missed the raft's deck");
    }

    public static readonly HutPlan.Hut AHut = HutPlan.Of(1, Vector3.zero, 30f, 0);

    public static Standing Hut(string name, Vector3 at, float doorTo)
    {
        var h = new HutPlan.Hut(Vector3.zero, AHut.r, AHut.wall, AHut.roofHigh, AHut.eaves, doorTo);
        return new Standing(name, BuildingPatches.Hut(h)) { at = at };
    }

    public static (Standing up, Standing down) TwoHuts(float gap) =>
        (Hut("the windward hut", Vector3.zero, 270f), Hut("the leeward hut", new Vector3(AHut.r * 2f + gap, 0f, 0f), 90f));

    public static int[] TorchOn(Standing hut, Vector3 toward)
    {
        var way = (Quaternion.Inverse(hut.turn) * new Vector3(toward.x, 0f, toward.z)).normalized;
        var wall = hut.set.Skins.First(s => s.material.name == PatchMaterial.Wattle.name);
        int low = Enumerable.Range(wall.first, wall.Count).Where(i => hut.set.PlaceOf(i).y < hut.set.PlaceOf(wall.first).y + 0.6f).OrderByDescending(i => Vector3.Dot(hut.set.PlaceOf(i), way)).ThenBy(i => i).First();
        return hut.fire.Within(hut.set.PlaceOf(low) + way * 0.3f, VillageTorchReach).ToArray();
    }

    public const float VillageTorchReach = 0.6f, TorchBurns = 600f;

    public static Told Run(IReadOnlyList<Standing> things, Standing taker, Vector3 wind, CrossDials d, float minutes, int[] torch = null, Standing torched = null, Func<float, Told, bool> each = null)
    {
        var told = new Told();
        float step = taker.set.StepSeconds;
        int steps = Mathf.RoundToInt(minutes * 60f / step);
        for (int s = 0; s < steps; s++)
        {
            float t = (s + 1) * step;
            if (torch != null && t < TorchBurns) foreach (int i in torch) torched.fire.HoldFlame(i);
            FireCrossTrial.GiveAll(things, wind, d);
            foreach (var a in things) a.fire.Step(new PatchAir(0f, Sun, wind));
            if (float.IsNaN(told.lit) && things.Any(a => a != taker && a.set.BurningCount > 0)) told.lit = t;
            int smoking = 0, caught = 0;
            for (int i = 0; i < taker.set.Count; i++)
            {
                if (taker.set.Smokes(i)) smoking++;
                if (!taker.set.Caught(i)) continue;
                if (caught++ == 0 && float.IsNaN(told.caught)) told.first = taker.set.SkinOf(i).name;
            }
            told.most = Math.Max(told.most, smoking);
            told.ended = caught;
            if (smoking > 0 && float.IsNaN(told.smoke)) told.smoke = t;
            if (smoking >= 16 && float.IsNaN(told.metre)) told.metre = t;
            if (caught > 0 && float.IsNaN(told.caught)) told.caught = t;
            if (caught >= 16 && float.IsNaN(told.alight)) told.alight = t;
            if (each != null && !each(t, told)) break;
            if (each == null && (caught >= 16 || t > TorchBurns && things.All(a => a.set.BurningCount == 0 && a.fire.Pools == 0))) break;
        }
        return told;
    }

    public static Told RaftAndShip(CrossDials d, float gap, Vector3 wind, float minutes = 20f, Func<float, Told, Standing, bool> each = null)
    {
        var ship = Ship();
        var raft = Raft();
        Beside(ship, raft, gap);
        LightRaft(raft);
        return Run(new[] { ship, raft }, ship, wind, d, minutes, each: each == null ? null : (t, told) => each(t, told, raft));
    }

    public static Told Drifted(CrossDials d, float gap, Vector3 wind, float burnt)
    {
        var ship = Ship();
        var raft = Raft();
        LightRaft(raft);
        for (int s = 0; s < burnt / raft.set.StepSeconds; s++) raft.fire.Step(new PatchAir(0f, Sun, wind));
        Beside(ship, raft, gap);
        return Run(new[] { ship, raft }, ship, wind, d, 15f);
    }

    public static Told Huts(CrossDials d, float gap, Vector3 wind, float rained = 0f, float minutes = 30f)
    {
        var (up, down) = TwoHuts(gap);
        int rain = Mathf.RoundToInt(rained * 60f / down.set.StepSeconds);
        for (int s = 0; s < rain; s++) down.fire.Step(new PatchAir(1f, 0f, wind));
        return Run(new[] { up, down }, down, wind, d, minutes, TorchOn(up, Vector3.left), up);
    }
}
