using UnityEngine;

public partial class Sailor
{
    void StandUp()
    {
        Pose = Rest.Pose.Up;
        OnEdge = false;
    }

    void Settle(bool pressed, bool walking, bool free, System.Func<bool> sitHere, System.Func<bool> lieHere)
    {
        bool canLie = Pose == Rest.Pose.Lying || pressed && Pose == Rest.Pose.Sitting && lieHere();
        var next = Rest.Next(Pose, pressed, walking, Running, free, Carrying == 0, canLie);
        if (next == Pose) return;
        if (next == Rest.Pose.Sitting && !Rest.Seated(Pose))
        {
            BodyYaw = yaw;
            OnEdge = sitHere();
        }
        if (next == Rest.Pose.Lying) pitch = Mathf.Min(pitch, Rest.LieLooks);
        Pose = next;
        if (!Rest.Seated(Pose)) OnEdge = false;
    }

    Vector3 Way => Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
    Vector3 HeadBack => Quaternion.Euler(0f, BodyYaw, 0f) * Vector3.back * Rest.HeadAt;

    bool SitAshore(float ground)
    {
        var from = at;
        var way = Way;
        var sea = Sea.Instance;
        float Height(float d)
        {
            var p = from + way * d;
            float g = Ground(p);
            return sea != null ? Mathf.Max(g, sea.HeightAt(p)) : g;
        }
        if (!Rest.EdgeAt(ground, Height, out float seat)) return false;
        at = from + way * seat;
        at.y = Mathf.Max(Ground(at), ground - Rest.Level);
        return true;
    }

    bool LieAshore(float ground)
    {
        var head = at + HeadBack;
        float g = Ground(head), water = Sea.Instance != null ? Sea.Instance.HeightAt(head) : -1000f;
        return Rest.CanLie(ground, g) && water - g < Rest.Wet;
    }

    static bool OnBoard(BoatDesign d, Vector3 local) => Mathf.Abs(local.z) <= d.length * 0.5f && Mathf.Abs(local.x) <= HullShape.HalfWidth(d, local.z);

    bool SitAboard()
    {
        var d = boat.design;
        if (!d.awash) return false;
        var way = Way;
        for (float s = Rest.EdgeStep; s <= Rest.EdgeReach + 1e-4f; s += Rest.EdgeStep)
        {
            if (OnBoard(d, feet + way * s)) continue;
            feet += way * Mathf.Max(0f, s - Rest.EdgeIn);
            feet.y = Floor(d);
            return true;
        }
        return false;
    }

    bool LieAboard()
    {
        var d = boat.design;
        var head = feet + HeadBack;
        return OnBoard(d, head) && Mathf.Abs(head.x) <= HullShape.HalfWidth(d, head.z) * (d.awash ? 0.95f : 0.8f);
    }
}
