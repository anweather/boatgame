using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// How plainly the raft's own deck tells which side the swell comes from (brief 536): the raft lies on the game's sea at a moment of the seed's weather with nobody at the oars, and every stretch of so many seconds is asked for its answer by the one sum a body can do on a deck, which way she tips as she is lifted; the answer is held against where the swell truly goes.
public static class SwellFeltTrial
{
    public const float Stretch = 40f, Settles = 20f;
    const int Stretches = 4;

    public static (List<float> offs, float leans, float swings) Off(int seed, float strength, double world, float yaw)
    {
        var pace = PaceSettings.Default;
        pace[Storms.SwellStrength] = strength;
        var place = new Vector3(9000f, 0f, -14000f);
        var crossing = new CrossingSea(seed, pace);
        crossing.At(place, world);
        var boat = new CoreBoat(BoatDesign.Raft, crossing.sea, place, yaw) { wind = Vector3.zero };
        boat.step.SetAll(0f);
        boat.LayOnSea();
        var offs = new List<float>();
        int ticks = Mathf.RoundToInt((Settles + Stretch * Stretches) / CoreBody.PhysicsStep), each = Mathf.RoundToInt(Stretch / CoreBody.PhysicsStep), settles = Mathf.RoundToInt(Settles / CoreBody.PhysicsStep);
        var sum = Vector2.zero;
        var swing = new SwellCord();
        float leans = 0f, along = 0f, across = 0f;
        for (int i = 0; i < ticks; i++)
        {
            crossing.sea.waves.Advance(world + i * CoreBody.PhysicsStep);
            boat.Tick();
            swing.Move(boat.body.position + boat.body.rotation * RailPegPlan.CordHook, CoreBody.PhysicsStep);
            if (i < settles) continue;
            float lean = Vector3.Angle(swing.hangs, boat.body.rotation * Vector3.down);
            leans += lean * lean / (ticks - settles);
            var off = Quaternion.Inverse(boat.body.rotation) * swing.hangs;
            var ahead = boat.body.rotation * Vector3.forward;
            ahead = new Vector3(ahead.x, 0f, ahead.z).normalized;
            var seen = ahead * off.z + new Vector3(ahead.z, 0f, -ahead.x) * off.x;
            var going = Swells.Far(seed, crossing.moment.weather).toward;
            float with = seen.x * going.x + seen.z * going.y, aside = seen.x * going.y - seen.z * going.x;
            along += with * with;
            across += aside * aside;
            var up = boat.body.rotation * Vector3.up;
            sum += new Vector2(up.x, up.z) * boat.body.velocity.y;
            if ((i - settles + 1) % each != 0) continue;
            var toward = Swells.Far(seed, crossing.moment.weather).toward;
            offs.Add(Mathf.Abs(Vector2.SignedAngle(toward, sum)));
            sum = Vector2.zero;
        }
        return (offs, Mathf.Sqrt(leans), Mathf.Sqrt(along / Mathf.Max(across, 1e-9f)));
    }

    public static string Table()
    {
        var said = "| the swell | off by, the middle | within 30 degrees | on the wrong side | the shell hangs off the deck's plumb by | and swings the swell's way, times what it swings aside |\n|---|---|---|---|---|---|\n";
        foreach (float strength in new[] { 1f, Swells.TallerToFindTheWay })
        {
            var runs = new List<(int seed, double world, float yaw)>();
            for (int seed = 1; seed <= 6; seed++)
                for (int k = 0; k < 2; k++) runs.Add((seed, 4000.0 + 9000.0 * k, 70f * seed + 110f * k));
            var offs = new (List<float> offs, float leans, float swings)[runs.Count];
            Parallel.For(0, runs.Count, i => offs[i] = Off(runs[i].seed, strength, runs[i].world, runs[i].yaw));
            var all = offs.SelectMany(o => o.offs).OrderBy(o => o).ToArray();
            said += string.Format(CultureInfo.InvariantCulture, "| x {0:0.##} | {1:0} degrees | {2:0}% | {3:0}% | {4:0.0} degrees | {5:0.0} |\n", strength, all[all.Length / 2], 100f * all.Count(o => o < 30f) / all.Length, 100f * all.Count(o => o > 90f) / all.Length, offs.Average(o => o.leans), offs.Select(o => o.swings).OrderBy(x => x).ElementAt(offs.Length / 2));
        }
        return said;
    }
}
