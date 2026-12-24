// Experiment #1705's raft: #1694's raft on the sand (LeftRaft, its ground and its surf) with the game's own rules of a raft pulled up over her (PulledUp, RaftRound), driven as the game drives them: hands heave her, or nobody does and the waves have her, and she goes round the island to other sand.
using UnityEngine;

public sealed class SandRaft
{
    public readonly LeftRaft raft;
    public readonly PulledUp rules = new(BoatDesign.Raft);
    readonly Isle isle;
    readonly ShoreSea sea;
    public RaftRound round;
    public float roundFor;
    public int people;
    public Vector2 way;
    public bool aboard, found, neverTaken;

    public SandRaft(LeftRaft raft, Isle isle, ShoreSea sea) => (this.raft, this.isle, this.sea) = (raft, isle, sea);

    public PulledUp.Sand Sand => new(isle.Height, p => sea.HeightAt(new Vector3(p.x, 0f, p.y)), sea.level, raft.water.Afloat(raft.body.mass));

    public void Tick(double world, float dt)
    {
        var body = raft.body;
        var sand = Sand;
        if (round != null)
        {
            if (people > 0 || aboard) round = null;
            else
            {
                roundFor += dt;
                var (at, yaw, there) = round.After(roundFor);
                (body.position, body.rotation) = rules.Pose(at, yaw, sand);
                Still(body);
                if (!there) return;
                round = null;
                rules.Lay(PulledUp.Lies.Up, body.position, body.rotation);
                found = true;
            }
            return;
        }
        var anchor = raft.step.Anchor;
        if (people > 0 && anchor.Holding) anchor.Restore(PulledUp.StoneFollows(anchor.Stone, body.TransformPoint(anchor.cleat), anchor.Out, isle.Height), anchor.Out, true);
        anchor.DugIn = people == 0 && anchor.Holding && PulledUp.StoneDugIn(anchor.Stone.y - 0.15f, sea.level);
        var pull = rules.Step(body.position, body.rotation, people, way, sand, dt, body.velocity);
        if (rules.Kinematic)
        {
            (body.position, body.rotation) = (rules.At, rules.Turned);
            Still(body);
            return;
        }
        var (push, turn) = rules.HalfIn(body.position, body.rotation, body.velocity, body.angularVelocity.y, people == 0 && !aboard && !raft.step.tied && !raft.step.Anchor.Holding, body.Touching > 0, neverTaken, sand, dt);
        var force = pull + push * body.mass;
        var was = body.position;
        body.AddForce(force);
        body.angularVelocity += Vector3.up * (turn * dt);
        raft.Tick(world, dt);
        if (body.position == was) body.AddForce(-force);
        if (!rules.GoesRound(people == 0 && !aboard && !anchor.Holding, body.Touching > 0, false, sea.level - isle.Height(raft.At), dt)) return;
        round = RaftRound.From(isle.plan, raft.At, Flow(raft.At), sea.level);
        roundFor = 0f;
    }

    Vector2 Flow(Vector2 at)
    {
        var f = sea.SteadyFlow(new Vector3(at.x, 0f, at.y));
        return new Vector2(f.x, f.z);
    }

    static void Still(GroundedBody body) => body.velocity = body.angularVelocity = Vector3.zero;
}
