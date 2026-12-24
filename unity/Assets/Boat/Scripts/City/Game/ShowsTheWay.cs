using System.Collections.Generic;
using UnityEngine;

// Somebody showing a shore they know (Tales): how far to the side of their own chest the arm goes when they point the way (measured once a body from the move itself, at its furthest reach), so that they can be turned until the arm lies along the line to that shore, and where their eyes go meanwhile: the horizon over it. One who sits cannot turn, and points only when the arm falls within Astray of the shore; else they say it with their eyes there.
public static class ShowsTheWay
{
    public const float HorizonMetres = 400f, EyeHigh = 1.5f, Astray = 45f;

    static readonly Dictionary<PersonFrame, float> off = new();

    public static float ArmOff(PersonActing acting, PersonFrame frame)
    {
        lock (off)
        {
            if (off.TryGetValue(frame, out float known)) return known;
            var act = VillageLife.ActFor("pointing the way", Posture.Stand);
            var pose = new PersonPose(frame);
            float furthest = 0f, turn = 0f, seconds = acting.SecondsOf(act);
            for (int k = 0; k <= 24; k++)
            {
                acting.Lay(pose, act, seconds * k / 24f);
                for (int side = 0; side < 2; side++)
                {
                    var reach = pose.at[PersonBones.Hand(side)] - pose.at[PersonBones.Head];
                    float far = new Vector2(reach.x, reach.z).magnitude;
                    if (far <= furthest) continue;
                    furthest = far;
                    turn = Mathf.Atan2(reach.x, reach.z) * Mathf.Rad2Deg;
                }
            }
            return off[frame] = turn;
        }
    }

    public static Vector3 Horizon(Vector3 from, Vector2 shore)
    {
        var way = (shore - new Vector2(from.x, from.z)).normalized * HorizonMetres;
        return new Vector3(from.x + way.x, from.y + EyeHigh, from.z + way.y);
    }
}
