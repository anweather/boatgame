// What bare hands and a mast do to a raft under rock (-hollow-ways): a free hand pressed on a wall or a roof within an arm's reach pushes her away from it, a roof pushed up at an angle pushes her on; and whether her mast meets the rock over her. The numbers are the river's own page's (RiverCrew); the rock is the triangles the game collides with.
using UnityEngine;

public sealed class RiverHands
{
    public const float Arm = RiverCrew.Arm, Strong = RiverCrew.HandStrong, OnTheRoof = RiverCrew.RoofStrong, MastFrom = 0.8f, MastEvery = 0.35f, Faces = 0.15f;

    readonly ICaveRock rock;

    public RiverHands(ICaveRock rock) => this.rock = rock;

    public Vector3? Pushes(Vector3 eye, Vector3 looks, int free)
    {
        looks = looks.normalized;
        var shoulder = eye - Vector3.up * 0.12f;
        for (float far = 0.15f; far < Arm; far += 0.05f)
        {
            var p = shoulder + looks * far;
            if (rock.Air(p.x, p.y, p.z) > 0.03f) continue;
            var n = rock.Out(p.x, p.y, p.z, 0.08f);
            if (Vector3.Dot(n, looks) > -Faces) continue;
            var flat = new Vector3(n.x, 0f, n.z);
            if (n.y < -0.7f)
            {
                var on = new Vector3(looks.x, 0f, looks.z);
                return on.normalized * (OnTheRoof * (0.5f + 0.5f * free)) + Vector3.down * (OnTheRoof * free);
            }
            return flat.magnitude < 0.2f ? null : flat.normalized * (Strong * free);
        }
        return null;
    }

    public bool MeetsTheRoof(Vector3 foot, Vector3 up, float high)
    {
        for (float on = MastFrom; on < high; on += MastEvery)
        {
            var p = foot + up * on;
            if (rock.Air(p.x, p.y, p.z) <= 0f) return true;
        }
        return false;
    }
}
