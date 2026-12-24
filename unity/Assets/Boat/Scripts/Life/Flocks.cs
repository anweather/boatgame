// The bodies of the birds near the view (D14), as plain sums: each flies after the place its colony gives it (Colony.cs), keeps apart from its flock-mates, flees a pirate or a hunter near it, robs or is robbed, and sits when it should be sitting. Birds.cs draws them.
using System.Collections.Generic;
using UnityEngine;

public sealed class Flocks
{
    public sealed class Flock
    {
        public Colony colony;
        public float storm, stays = 1f;
        public Colony robs;
        public Vector3[] at, speed;
        public Quaternion[] facing;
        public float[] beat, ahead, carrying, hungry, chased, taken, eating;
        public bool[] live, perched, under;
        public BirdAt[] plan;
        public int[] after;
        public Flock[] afterIn;
    }

    readonly List<Colony> colonies = new();
    readonly List<IslandPlan> islands = new(), scratchIslands = new();
    readonly List<Colony> scratch = new();
    readonly Dictionary<int, Flock> flocks = new();
    readonly List<int> gone = new();
    readonly List<Vector3> chasers = new();
    readonly List<GroundBelow> grounds = new();
    readonly System.Func<Vector2, float> storm, held;
    float heldHere;
    readonly System.Action<Vector3, float> splash;
    int frame;

    const int UnseenEvery = 8, LooksEvery = 8;
    const float OverTheWater = 0.8f, OverTheGround = 1.2f, Headroom = 2.5f, LooksAhead = 1.5f, SettlesWithin = 4f, GoneBeyond = 1.3f, EyeMoves = 200f;

    public Flocks(System.Func<Vector2, float> storm, System.Action<Vector3, float> splash, System.Func<Vector2, float> held = null)
    {
        this.storm = storm;
        this.held = held;
        this.splash = splash;
    }

    public const float LeavesUnseen = 70f;

    public Dictionary<int, Flock>.ValueCollection All => flocks.Values;

    public void Clear()
    {
        flocks.Clear();
        grounds.Clear();
    }

    public void Fly(Vector3 eye, float drawWithin, float sea, float hour, double clock, float dt)
    {
        frame++;
        GatherChasers();
        foreach (var flock in flocks.Values) Fly(flock, eye, drawWithin, sea, hour, clock, dt);
    }

    public void Look(int seed, Vector2 eye, float drawWithin, float hour, double clock)
    {
        Colony.Near(seed, eye, drawWithin, colonies, islands);
        heldHere = held?.Invoke(eye) ?? 0f;
        gone.Clear();
        foreach (int key in flocks.Keys) gone.Add(key);
        foreach (var colony in colonies)
        {
            gone.Remove(colony.seed);
            if (!flocks.TryGetValue(colony.seed, out var flock))
            {
                int n = colony.count;
                flocks[colony.seed] = flock = new Flock
                {
                    colony = colony, at = new Vector3[n], speed = new Vector3[n], facing = new Quaternion[n], beat = new float[n], ahead = new float[n],
                    carrying = new float[n], hungry = new float[n], chased = new float[n], taken = new float[n], eating = new float[n], live = new bool[n], perched = new bool[n],
                    under = new bool[n], plan = new BirdAt[n], after = new int[n], afterIn = new Flock[n],
                };
                for (int i = 0; i < n; i++)
                {
                    flock.after[i] = -1;
                    flock.hungry[i] = (i * 7919 % 40);
                    flock.facing[i] = Quaternion.Euler(0f, i * 137.5f, 0f);
                }
            }
            flock.storm = storm(new Vector2(colony.roost.x, colony.roost.z));
            flock.stays = RuinKept.BirdsHome?.Invoke(new Vector2(colony.roost.x, colony.roost.z), clock) ?? 1f;
            flock.robs = colony.kind.pirate ? Colony.Robbed(seed, colony, hour, clock, storm, scratch, scratchIslands) : null;
        }
        foreach (int key in gone) flocks.Remove(key);
        KeepGrounds(eye, drawWithin);
    }

    void KeepGrounds(Vector2 eye, float drawWithin)
    {
        float within = drawWithin * Mathf.Sqrt(GoneBeyond) + EyeMoves;
        islands.RemoveAll(island => (island.centre - eye).magnitude > within + island.half * 1.42f);
        grounds.RemoveAll(ground => !islands.Contains(ground.island));
        foreach (var island in islands)
            if (!grounds.Exists(ground => ground.island == island)) grounds.Add(new GroundBelow(island));
    }

    float Ground(float x, float z, bool landing = false)
    {
        float highest = float.NegativeInfinity;
        for (int i = 0; i < grounds.Count; i++)
            if (grounds[i].Under(x, z)) highest = Mathf.Max(highest, grounds[i].At(x, z, landing));
        return highest;
    }

    Vector3 AboveGround(Vector3 at) => new(at.x, Mathf.Max(at.y, Ground(at.x, at.z) + OverTheGround), at.z);

    float HighestAhead(Vector3 at, Vector3 speed, float toX, float toZ)
    {
        float far = Mathf.Sqrt(toX * toX + toZ * toZ), ahead = Mathf.Min(1f, Mathf.Sqrt(speed.x * speed.x + speed.z * speed.z) * LooksAhead / Mathf.Max(far, 1f));
        return Mathf.Max(Ground(at.x, at.z), Ground(at.x + toX * ahead, at.z + toZ * ahead));
    }

    static bool Settling(Flock f, int bird) => f.perched[bird] || f.plan[bird].perched;

    void GatherChasers()
    {
        chasers.Clear();
        foreach (var other in flocks.Values)
        {
            if (!other.colony.kind.pirate && !other.colony.kind.hunter) continue;
            for (int j = 0; j < other.colony.count; j++)
                if (other.live[j] && !Settling(other, j)) chasers.Add(other.at[j]);
        }
    }

    void Fly(Flock f, Vector3 eye, float drawWithin, float sea, float hour, double clock, float dt)
    {
        var colony = f.colony;
        var kind = colony.kind;
        Vector2? prey = f.robs != null ? f.robs.Ground(clock) : null;
        var shared = colony.Now(hour, clock, f.storm, prey, Hushes.Over(colony.island, clock));
        float within = drawWithin * drawWithin, turned = 1f - Mathf.Exp(-dt * 6f);
        for (int i = 0; i < colony.count; i++)
        {
            if (f.taken[i] > 0f)
            {
                f.taken[i] -= dt;
                f.live[i] = false;
                continue;
            }
            if (f.stays < 1f && Seeded.Unit(colony.seed, i, 16311) >= f.stays && (!f.live[i] || (f.at[i] - eye).magnitude > LeavesUnseen))
            {
                f.live[i] = false;
                f.after[i] = -1;
                continue;
            }
            if ((!f.live[i] || (f.perched[i] && f.plan[i].perched)) && (frame + i) % UnseenEvery != 0) continue;
            var plan = colony.At(i, hour, clock, f.storm, shared);
            if (heldHere > 0f && !plan.perched) plan.at.y = ShowerWind.BirdsAt(plan.at.y, sea, heldHere);
            f.plan[i] = plan;
            float away = (plan.at - eye).sqrMagnitude;
            bool appeared = !f.live[i];
            if (appeared)
            {
                if (away > within) continue;
                f.live[i] = true;
                f.at[i] = plan.perched ? plan.at : AboveGround(plan.at);
                f.speed[i] = Vector3.zero;
                f.perched[i] = plan.perched;
            }
            else if (away > within * GoneBeyond)
            {
                f.live[i] = false;
                f.after[i] = -1;
                continue;
            }

            var goal = plan.at;
            var to = goal - f.at[i];
            if (plan.perched && to.sqrMagnitude < 2.5f)
            {
                f.perched[i] = true;
                f.at[i] = goal;
                f.speed[i] = Vector3.zero;
                continue;
            }
            f.perched[i] = false;
            float fastest = kind.speed * (plan.doing == BirdDoing.Alarmed ? 2.2f : 1.5f);

            if (kind.hunter)
            {
                if (f.eating[i] > 0f)
                {
                    f.eating[i] -= dt;
                    goal = colony.At(i, 0f, clock, 0f, shared).at;
                    to = goal - f.at[i];
                    if (to.sqrMagnitude < 2.5f)
                    {
                        f.perched[i] = true;
                        f.at[i] = goal;
                        f.speed[i] = Vector3.zero;
                        continue;
                    }
                }
                else if (plan.doing == BirdDoing.Stooping)
                {
                    fastest = kind.speed * 2.6f;
                    float best = 45f * 45f;
                    Flock quarry = null;
                    int which = -1;
                    foreach (var other in flocks.Values)
                    {
                        if (other.colony.kind.hunter || other.colony.kind.pirate) continue;
                        for (int j = 0; j < other.colony.count; j++)
                        {
                            if (!other.live[j] || other.perched[j]) continue;
                            float sq = (other.at[j] - f.at[i]).sqrMagnitude;
                            if (sq < best)
                            {
                                best = sq;
                                quarry = other;
                                which = j;
                            }
                        }
                    }
                    if (quarry != null)
                    {
                        goal = quarry.at[which];
                        to = goal - f.at[i];
                        if (best < 9f)
                        {
                            quarry.taken[which] = 90f;
                            f.eating[i] = 30f;
                        }
                    }
                }
            }
            else if (kind.pirate)
            {
                f.hungry[i] += dt;
                if (f.after[i] < 0 && f.hungry[i] > 28f && plan.doing == BirdDoing.Soaring) Pick(f, i);
                if (f.after[i] >= 0)
                {
                    var prey2 = f.afterIn[i];
                    int j = f.after[i];
                    f.chased[i] += dt;
                    if (prey2 == null || j >= prey2.live.Length || !prey2.live[j] || prey2.carrying[j] <= 0f || f.chased[i] > 16f) f.after[i] = -1;
                    else
                    {
                        goal = prey2.at[j];
                        to = goal - f.at[i];
                        fastest = kind.speed * 2.3f;
                        if (to.sqrMagnitude < 14f)
                        {
                            prey2.carrying[j] = 0f;
                            f.hungry[i] = 0f;
                            f.after[i] = -1;
                        }
                    }
                }
            }
            else if (f.carrying[i] > 0f) f.carrying[i] -= dt;

            if (to.sqrMagnitude > 600f * 600f)
            {
                f.at[i] = AboveGround(goal);
                f.speed[i] = Vector3.zero;
                continue;
            }
            bool landing = plan.perched && to.x * to.x + to.z * to.z < SettlesWithin * SettlesWithin;
            if ((frame + i) % LooksEvery == 0 || appeared) f.ahead[i] = HighestAhead(f.at[i], f.speed[i], to.x, to.z);
            if (!landing) to.y = Mathf.Max(to.y, f.ahead[i] + Headroom - f.at[i].y);
            var want = Vector3.ClampMagnitude(to * 0.9f, fastest);
            var push = (want - f.speed[i]) * 2.4f;
            float apart = kind.apart;
            for (int k = 0, near = Colony.NeighbourCount(colony.count); k < near; k++)
            {
                int j = Colony.Neighbour(i, k, colony.count);
                if (!f.live[j] || f.perched[j] || (plan.perched && f.plan[j].perched)) continue;
                var d = f.at[i] - f.at[j];
                float sq = d.sqrMagnitude;
                if (sq < apart * apart && sq > 1e-4f) push += d * ((apart - Mathf.Sqrt(sq)) / Mathf.Sqrt(sq) * 5f);
            }
            if (!kind.pirate && !kind.hunter)
                foreach (var chaser in chasers)
                {
                    var d = f.at[i] - chaser;
                    float sq = d.sqrMagnitude;
                    if (sq < 40f * 40f && sq > 0.01f) push += d * (22f / Mathf.Sqrt(sq) - 22f / 40f) + Vector3.down * 3f;
                }
            f.speed[i] += push * dt;
            var was = f.at[i];
            f.at[i] += f.speed[i] * dt;
            float floor = Mathf.Max(sea + (plan.diving ? 0.1f : OverTheWater), Ground(f.at[i].x, f.at[i].z, landing) + OverTheGround);
            if (f.at[i].y < floor)
            {
                float climbs = was.y + fastest * dt;
                f.at[i] = floor <= climbs ? new Vector3(f.at[i].x, floor, f.at[i].z) : new Vector3(was.x, climbs, was.z);
                f.speed[i].y = Mathf.Max(f.speed[i].y, 0f);
            }
            bool down = plan.diving && f.at[i].y < sea + 0.6f;
            if (down && !f.under[i])
            {
                splash(new Vector3(f.at[i].x, sea, f.at[i].z), 0.3f + kind.span * 0.25f);
                if ((i * 31 + (int)(clock / 7.0)) % 3 != 0) f.carrying[i] = 18f;
            }
            f.under[i] = down;

            if (f.speed[i].sqrMagnitude > 1f)
            {
                var ahead = f.speed[i].normalized;
                var right = Vector3.Cross(Vector3.up, ahead);
                float bank = right.sqrMagnitude > 1e-4f ? Mathf.Clamp(Vector3.Dot(push, right.normalized) * -0.05f, -0.9f, 0.9f) : 0f;
                var look = Quaternion.LookRotation(ahead, Vector3.up) * Quaternion.Euler(0f, 0f, bank * Mathf.Rad2Deg);
                f.facing[i] = Quaternion.Slerp(f.facing[i], look, turned);
            }
            f.beat[i] += dt * (kind.pirate ? 3f : kind.hunter ? 9f : kind == BirdKind.Booby ? 17f : 26f) * (0.85f + 0.3f * ((i * 37 % 10) / 10f));
        }
    }

    void Pick(Flock f, int i)
    {
        float best = 320f * 320f;
        foreach (var other in flocks.Values)
        {
            if (other.colony.kind.pirate) continue;
            for (int j = 0; j < other.colony.count; j++)
            {
                if (!other.live[j] || other.carrying[j] <= 0f) continue;
                float sq = (other.at[j] - f.at[i]).sqrMagnitude;
                if (sq < best)
                {
                    best = sq;
                    f.after[i] = j;
                    f.afterIn[i] = other;
                    f.chased[i] = 0f;
                }
            }
        }
    }
}
