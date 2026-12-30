using System.Collections.Generic;
using UnityEngine;

// Where the thing in somebody's hands is at every frame of every act of one build (#562), worked out once beside the crowd's own frames (CrowdBake), so that whoever draws a street full of people lays no body to know where a basket goes.
public sealed class ThingsBaked
{
    readonly CrowdBake bake;
    readonly Dictionary<PersonAct, (Vector3 at, Quaternion turn)[]>[] hands = { new(), new() };

    public ThingsBaked(CrowdBake bake, PersonActing acting)
    {
        this.bake = bake;
        var pose = new PersonPose(bake.frame);
        foreach (var (act, clip) in bake.clips)
            for (int other = 0; other < 2; other++)
            {
                var thing = Thing(act, other);
                if (thing is PersonThing.None or PersonThing.Net) continue;
                var all = hands[other][act] = new (Vector3, Quaternion)[clip.frames];
                for (int f = 0; f < all.Length; f++)
                {
                    acting.Lay(pose, act, clip.loops ? f * clip.seconds / clip.frames : f * clip.seconds / (clip.frames - 1));
                    all[f] = PersonThings.At(thing, pose, act, other == 1);
                }
            }
    }

    public static PersonThing Thing(PersonAct act, int other) => other == 1 ? act.other : act.thing;

    public bool Has(PersonAct act, int other) => hands[other].ContainsKey(act);

    public (Vector3 at, Quaternion turn) At(PersonAct act, int other, float time)
    {
        var all = hands[other][act];
        var rows = bake.At(act, time);
        int first = bake.clips[act].row;
        var (a, b) = (all[rows.from - first], all[rows.to - first]);
        return (Vector3.Lerp(a.at, b.at, rows.share), PersonTurns.Mix(a.turn, b.turn, rows.share));
    }
}
