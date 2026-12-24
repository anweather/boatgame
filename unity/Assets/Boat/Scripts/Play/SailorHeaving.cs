using UnityEngine;

// Two hands on a raft ashore (#1705, D7, behind -pulled-up): closed together on her while she is looked at, they hold her by the edge nearest, and walking then pulls or pushes her the way one walks, in tugs, the walker going with her. One hand opened while she floats, the other climbs aboard. The hands let go as they open, in water too deep to stand, and by themselves as she drops into her place.
public partial class Sailor
{
    public const float HeaveStands = 0.6f, HandsApart = 0.28f, HeaveBends = 0.55f, HeaveCloses = 5f, FloatsOver = 0.35f;

    readonly TwoHandsOn twoHands = new();
    Boat heaved;
    Vector3 heaveLocal, heaveOut;
    ushort thudsWere;

    public bool Heaving => heaved != null;

    bool HeaveRaft(Vector3 heading, bool[] hand, ref bool took, float dt)
    {
        var aimed = CouldBoard;
        bool raft = aimed != null && !Reaching && Carrying == 0 && !Swimming && !InAir && aimed.OnSand.Able && aimed.LashedTo == null && aimed.Afloat.TiedTo == null;
        var does = twoHands.Step(hand[0], hand[1], took && raft, raft, dt, heaved != null && Floats(heaved));
        if (does == TwoHandsOn.Does.Boards && heaved != null)
        {
            var on = heaved;
            LetGoOfRaft();
            Board(on, on.transform.TransformPoint(heaveLocal));
            return true;
        }
        if (raft || Heaving) took = false;
        if (does == TwoHandsOn.Does.Boards) took = true;
        if (does == TwoHandsOn.Does.Heaves && heaved == null && !raft) twoHands.Spend();
        if (!twoHands.Heaving)
        {
            LetGoOfRaft();
            return false;
        }
        if (heaved == null) TakeRaft(aimed);
        var held = heaved.transform;
        var grip = held.TransformPoint(heaveLocal);
        var outward = SailorDeeds.Flat(held.TransformDirection(heaveOut)).normalized;
        var stands = grip + outward * HeaveStands;
        stands.y = Ground(new Vector3(stands.x, at.y, stands.z));
        bool deep = theSea.Here && theSea.HeightAt(stands) - stands.y > swimDepth;
        if (heaved.Stowed || deep || heaved.OnSand.Thuds != thudsWere)
        {
            twoHands.Spend();
            LetGoOfRaft();
            return false;
        }
        var way = new Vector2(heading.x, heading.z);
        if (!heaved.remote) heaved.OnSand.Take(this, way);
        Shoving = heaved;
        ShoveForce = heading;
        ShoveAt = grip;
        stroke = SailorDeeds.Stroked(stroke, stands - at, false);
        moving = SailorSums.Moving(moving, Vector2.zero, dt);
        at = Vector3.MoveTowards(at, stands, HeaveCloses * dt);
        at.y = stands.y;
        fly = Vector3.zero;
        rise = 0f;
        lean = HeaveBends;
        transform.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f));
        return true;
    }

    bool Floats(Boat raft)
    {
        var middle = raft.transform.position;
        return theSea.Here && theSea.HeightAt(middle) - Ground(middle) > FloatsOver;
    }

    void TakeRaft(Boat raft)
    {
        heaved = raft;
        thudsWere = raft.OnSand.Thuds;
        StandUp();
        var d = raft.design;
        (heaveLocal, heaveOut) = SailorSums.RimBy(raft.transform.InverseTransformPoint(at), d.beam * 0.5f, d.length * 0.5f);
    }

    void LetGoOfRaft()
    {
        if (heaved == null) return;
        heaved = null;
        Shoving = null;
        lean = 0f;
    }

    Vector3? HeaveHand(int i)
    {
        if (heaved == null) return null;
        var along = Vector3.Cross(Vector3.up, heaveOut);
        var one = heaved.transform.TransformPoint(heaveLocal + along * HandsApart);
        var other = heaved.transform.TransformPoint(heaveLocal - along * HandsApart);
        var right = Quaternion.Euler(0f, yaw, 0f) * Vector3.right;
        bool oneRight = Vector3.Dot(one - other, right) > 0f;
        return (i == 1) == oneRight ? one : other;
    }
}
