using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using UnityEngine;

// The beach one wakes on, told in numbers: the raft's parts as the game makes them (WreckParts) in faces with a colour each, and where they lie on the made cay in the page's own seed (CayPlan.LogsLie and MastLies, as Castaway lays them), in the cay's own metres. The page begins with four logs in the frame, so that two gaps are left and two logs lie; the game begins with two.
public static class BeachTold
{
    public const int LaidAtFirst = 4;
    const float Middle = 160f;

    static RaftSkins Of(List<BuiltParts.Part> parts)
    {
        var s = new RaftSkins();
        foreach (var p in parts) s.Add(p);
        return s;
    }

    static RaftSkins Beams(float thick, float length)
    {
        var s = new RaftSkins();
        foreach (float z in new[] { -0.3f * length, 0.3f * length })
            s.Take(Of(WreckParts.Log(0.13f, thick * RaftBuilding.Logs + 0.35f)).Turned(Quaternion.Euler(0f, 90f, 0f), new Vector3(0f, thick * 0.55f, z)));
        return s;
    }

    static RaftSkins Lashed(float thick, float length)
    {
        var s = new RaftSkins();
        foreach (float z in new[] { -0.3f * length, 0.3f * length })
            s.Take(Of(WreckParts.CrossLashing(new Vector3(0f, thick * 0.55f, z), 0.13f, new Vector3(0f, 0f, z), thick)));
        return s;
    }

    public static int Tell(string to)
    {
        PlanFacesFilled.Fill();
        IslandPlan.FocusSeed = QuickRun.Seed;
        var world = new IslandWorld(new IslandOptions(homeGrown: true, cayMade: true));
        IslandWorld.Use(world);
        var plan = world.Wreck(QuickRun.Seed);
        var cay = plan.cay;
        var d = BoatDesign.Raft;
        float thick = d.beam / RaftBuilding.Logs, length = d.length;
        float High(Vector2 local) => plan.Height(plan.centre + local);
        var lie = new List<float>();
        void Lies(CayPlan.Spot spot, float kind, float up, float half)
        {
            var own = cay.Dry(spot, High);
            var turn = Quaternion.Euler(0f, spot.turn, 0f);
            var way = turn * Vector3.forward * half;
            float Under(float side, float ahead) => High(cay.Local(new Vector2(side, ahead)));
            float a = Under(own.x - way.x, own.y - way.z), b = Under(own.x + way.x, own.y + way.z);
            turn = Quaternion.LookRotation(new Vector3(way.x * 2f, b - a, way.z * 2f), Vector3.up);
            lie.AddRange(new[] { kind, own.x + Middle, Mathf.Max((a + b) * 0.5f, Under(own.x, own.y)) + up, own.y + Middle, turn.x, turn.y, turn.z, turn.w });
        }
        for (int i = 0; i < RaftBuilding.Logs - LaidAtFirst; i++) Lies(CayPlan.LogsLie[i], 1f, thick * 0.42f, length * 0.4f);
        Lies(CayPlan.MastLies, 2f, 0.14f, 1.6f);
        var site = cay.Own(plan.dockFrom - plan.centre);
        var looks = new List<float[]>();
        var by = new Dictionary<string, int>(StringComparer.Ordinal);
        File.WriteAllText(to, JsonSerializer.Serialize(new
        {
            scale = 4000, looks, laid = LaidAtFirst, site = new[] { site.x + Middle, site.y + Middle }, thick, length, mastForward = d.mastForward, lie,
            across = Enumerable.Range(0, RaftBuilding.Logs).Select(i => RaftBuilding.Across(i, thick)).ToArray(),
            log = RaftTold.Faces(Of(WreckParts.Log(thick, length)), looks, by),
            beams = RaftTold.Faces(Beams(thick, length), looks, by),
            lashed = RaftTold.Faces(Lashed(thick, length), looks, by),
            mast = RaftTold.Faces(Of(WreckParts.RolledSail(0.11f, 0.26f, 2.2f, 0.5f)), looks, by),
        }));
        Console.WriteLine($"{to}: {new FileInfo(to).Length} bytes, {looks.Count} looks, {lie.Count / 8} things lie");
        return 0;
    }
}
