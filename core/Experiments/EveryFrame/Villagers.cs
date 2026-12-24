// The home village's people as they are near: ten bodies posed a frame at four hours, one pose of a few acts, and a sum over every body in every act that says whether a mend has moved a single bone.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class Villagers
{
    public static (PeopleRows rows, Dictionary<string, PersonFrame> frames, PersonActing acting) Read()
    {
        string folder = GameFiles.At("Boat", "People");
        string Text(string name) => File.ReadAllText(Path.Combine(folder, name));
        var moves = new PersonMoves();
        foreach (var f in Directory.GetFiles(Path.Combine(folder, "Moves"), "*.bytes").OrderBy(f => f, StringComparer.Ordinal)) moves.Add(Path.GetFileNameWithoutExtension(f), File.ReadAllBytes(f));
        return (new PeopleRows(Text("people.txt"), Text("parts.txt")), PersonFrame.Read(Text("bodies.txt")), new PersonActing(moves));
    }

    static ulong Bits(float v) => (uint)BitConverter.SingleToInt32Bits(v);

    static ulong EveryPose(Dictionary<string, PersonFrame> frames, PersonActing acting)
    {
        ulong sum = 17;
        foreach (var frame in frames.OrderBy(f => f.Key, StringComparer.Ordinal))
            foreach (var act in PersonActs.All)
            {
                var pose = new PersonPose(frame.Value);
                for (int k = 0; k < 12; k++)
                {
                    acting.Lay(pose, act, k * 0.37f);
                    for (int b = 0; b < PersonBones.Count; b++)
                    {
                        var (at, q) = (pose.at[b], pose.whole[b]);
                        foreach (float v in new[] { at.x, at.y, at.z, q.x, q.y, q.z, q.w }) sum = unchecked((sum ^ Bits(v)) * 1099511628211UL);
                    }
                }
            }
        return sum;
    }

    public static void Time(Timed timed)
    {
        var (rows, frames, acting) = Read();
        Console.WriteLine($"every body in every act sums to {EveryPose(frames, acting):x}");
        var alive = HomeVillageAlive.Of(IslandPlan.Home(1), rows, frames, 3, null, _ => "Isle");
        var people = alive.life.people;
        foreach (float hour in new[] { 8f, 12.2f, 18.6f })
        {
            float from = alive.SecondsAt(hour);
            var bodies = people.ConvertAll(p => new LiveBody(p, acting, 1));
            timed.Row($"ten villagers near at {hour}, their bodies", 1, k =>
            {
                float t = from + k % 3000 * 0.016f;
                for (int i = 0; i < 10; i++) bodies[i * 2].Step(alive.life.Now(people[i * 2], t), t, 0.016f, Vector3.up);
            });
            timed.Row($"all {people.Count} villagers at {hour}, where each is", 1, k =>
            {
                float t = from + k % 3000 * 0.016f;
                foreach (var p in people) Timed.Kept = alive.life.Now(p, t).at.x;
            });
        }
    }
}
