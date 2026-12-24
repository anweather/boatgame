// Experiment #1694's raft: the game's own (BoatDesign.Raft, her hull in the water, her step, her weight) with ground under her, run ashore by one aboard and left, or left on her stone or a dock's post, and what became of her: how far she lies from where she was left, whether one can still wade to her, and what a crew beside her in the first minute would have seen.
using System.Collections.Generic;
using UnityEngine;

public enum Left { Sand, SandSail, SandSailBefore, Stone, High, SandStone, WashedUp, Dock }

public sealed class LeftRaft
{
    public const float Wades = 1.2f, Far = 60f;

    sealed class Hand : ICrew
    {
        public Vector3 Place { get; set; }
        public bool HasTiller => true;
        public float Steer => 0f;
        public float Throttle => 0f;
        public float OarPort => 1f;
        public float OarStarboard => 1f;
        public bool Bailing => false;
        public float Anchoring => 0f;
        public float High => BoatWeight.CrewHigh;
    }

    static readonly BoatDesign design = BoatDesign.Raft;
    public readonly GroundedBody body;
    public HullWater water;
    public readonly BoatStep step;
    readonly List<ICrew> crew = new();
    readonly BoatWeight weight = new();
    readonly ShoreSea sea;
    readonly Skies skies;
    readonly Isle isle;
    readonly Vector3 dryCentre, dryInertia;
    double now;

    public Left how;
    public Vector2 leftAt;
    public Vector3 stoneAt;
    public float grounded, soonDeep = -1f, soonFar = -1f, soonAfloat = -1f, most, tipped, mast, firstMoved, firstWet, firstLift, windOffFirst, windOffGone, hsGone, tideGone, stoneMoved, dragged;
    public readonly float[] awayAt = new float[4], deepAt = new float[4];
    float lowFirst = float.MaxValue, highFirst = float.MinValue;
    public Vector2 At => new(body.position.x, body.position.z);
    public Vector2 out_;

    public LeftRaft(Isle isle, ShoreSea sea, Skies skies, bool? only = null)
    {
        this.isle = isle;
        this.sea = sea;
        this.skies = skies;
        this.only = only;
        played = Hull(HullPlan.Shell(design));
        coarse = Hull(HullPlan.Shell(design, 6, 4));
        water = played;
        var (cv, ct) = HullPlan.Shell(design, 8, 3);
        dryCentre = new Vector3(0f, -design.depth + design.centreOfMassHeight, 0f);
        dryInertia = CoreBody.InertiaOf(cv.ToArray(), ct.ToArray(), design.mass, dryCentre, out _, out _);
        var keel = cv.FindAll(v => v.y < -0.3f && (Mathf.Abs(v.x) > 1f || Mathf.Abs(v.x) < 0.1f));
        body = new GroundedBody(keel.ToArray()) { bed = isle.Height, linearDamping = design.LinearDamping, angularDamping = BoatDesign.TurnDamping };
        step = new BoatStep(design, design.sailArea, water, crew, body, sea.HeightAt, isle.Height, at => how == Left.SandSailBefore ? Vector3.zero : skies.WindAt(now, at));
        step.Anchor.cleat = new Vector3(0f, CrewSums.Floor(design) + 0.3f, design.AnchorPostForward);
        step.painterCleat = step.Anchor.cleat + new Vector3(-0.4f, -0.15f, -0.05f);
        step.SetAll(0f);
    }

    static HullWater Hull((List<Vector3> verts, List<int> tris) shell)
    {
        var w = new HullWater { waterlineLength = design.WaterlineLength, dragMass = design.mass, planingDrag = design.planingDrag, speedWall = design.speedWall, slips = design.slips, slipsAcross = design.slipsAcross };
        w.Load(shell.verts.ToArray(), shell.tris.ToArray(), design.length);
        return w;
    }

    readonly ShoreSea.Followed followed = new();
    public const float Lost = 400f;
    readonly bool? only;
    readonly HullWater played, coarse;
    public bool keepsOn;
    int look;
    bool high;
    public bool Gone { get; private set; }

    bool HighAndDry()
    {
        if (look-- > 0) return high;
        look = 8;
        high = false;
        if (crew.Count > 0 || step.tied || step.Anchor.Out > 0f || body.Touching < 3 || body.velocity.sqrMagnitude > 1e-4f || skies.WindAt(now, body.position).sqrMagnitude > 400f) return false;
        for (int x = -1; x <= 1; x++)
            for (int z = -1; z <= 1; z++)
            {
                var keel = body.TransformPoint(new Vector3(x * design.beam * 0.5f, -design.depth, z * design.length * 0.5f));
                if (sea.HeightAt(keel) > keel.y - 0.06f) return false;
            }
        return high = true;
    }

    public void Lie(Vector2 at, Vector2 bowTo, float lift = 0f)
    {
        Weigh();
        body.position = new Vector3(at.x, Mathf.Max(sea.HeightAt(new Vector3(at.x, 0f, at.y)) + water.Afloat(body.mass), isle.Height(at) + design.depth) + lift, at.y);
        body.rotation = Quaternion.Euler(0f, Mathf.Atan2(bowTo.x, bowTo.y) * Mathf.Rad2Deg, 0f);
        body.velocity = body.angularVelocity = Vector3.zero;
    }

    public void Boarded(float speed)
    {
        crew.Add(new Hand { Place = new Vector3(0f, 0f, -1.2f) });
        Weigh();
        body.velocity = body.Forward * speed;
    }

    public void Row(float ahead) => rows = ahead;

    public const float Shoves = 700f;
    public Vector2? bringTo;
    public float aground, landedIn = -1f;
    float landing;

    void Bring(float dt)
    {
        if (bringTo is not { } to) return;
        landing += dt;
        var way = (to - At).normalized;
        body.AddForce(new Vector3(way.x, 0f, way.y) * Shoves);
        var ahead = body.Forward;
        body.angularVelocity += Vector3.up * ((ahead.z * way.x - ahead.x * way.y) * 2f - body.angularVelocity.y) * dt;
        aground = body.Touching >= 3 && body.velocity.magnitude < 0.25f ? aground + dt : 0f;
        if (aground > 3f && landedIn < 0f) landedIn = landing;
    }

    public void HaulUp(float by)
    {
        var to = At - out_ * by;
        Lie(to, -out_);
        body.position.y = Mathf.Max(isle.Height(to + out_ * 2f), isle.Height(to - out_ * 2f)) + design.depth + 0.05f;
    }

    float rows;

    public void Leave(Left how)
    {
        this.how = how;
        crew.Clear();
        rows = 0f;
        bringTo = null;
        step.SetAll(how is Left.SandSail or Left.SandSailBefore ? 1f : 0f);
        leftAt = At;
        if (how == Left.SandStone)
        {
            var post = body.TransformPoint(step.Anchor.cleat);
            OnStone(new Vector2(post.x, post.z), 3f);
        }
        stoneAt = step.Anchor.Stone;
        grounded = body.Touching;
    }

    public bool WashUp(IslandPlan plan, Vector2 went)
    {
        if (RaftAshore.Where(plan, went, design.depth) is not { } lies) return false;
        Lie(new Vector2(lies.at.x, lies.at.z), lies.inland);
        body.position.y = lies.at.y + 0.05f;
        landedIn = 0f;
        return true;
    }

    public void OnStone(Vector2 stone, float line)
    {
        step.Anchor.Restore(new Vector3(stone.x, isle.Height(stone) + 0.15f, stone.y), line, true);
        stoneAt = step.Anchor.Stone;
    }

    public void Tied(Vector3 post, float line)
    {
        step.tied = true;
        step.post = post;
        step.tieLength = line;
    }

    void Weigh()
    {
        weight.Clear();
        weight.Hull(BoatWeight.HullMass(design), dryCentre, step.Bilge.Mass, step.Bilge.Centre, dryInertia, design.mass);
        foreach (var c in crew) weight.Load(BoatWeight.CrewMass, BoatWeight.CrewAt(BoatWeight.OnDeck(design, c.Place), c.High));
        weight.Sum();
        body.mass = weight.Mass;
        body.centerOfMass = weight.Centre;
        body.inertiaTensor = weight.Inertia;
    }

    public void Tick(double world, float dt)
    {
        now = world;
        if (Gone || only == null && HighAndDry()) return;
        Weigh();
        water = only ?? true ? coarse : played;
        sea.followed = only == null ? followed : null;
        water.Step(body, sea, true, dt);
        step.Fly(water.Submerged <= 0.0005f, water.Slam, dt);
        if (step.Step(design, rows, 0f, 0f, 0, crew.Count > 0, dt)) step.BreakMast();
        Bring(dt);
        if (step.tied) body.angularVelocity += Berth.Upright(body.Up, body.angularVelocity, dt);
        body.Integrate(dt);
    }

    public void Watch(float since, float dt)
    {
        if (Gone) return;
        var at = At;
        float away = (at - leftAt).magnitude, deep = sea.level - isle.Height(at);
        most = Mathf.Max(most, away);
        Gone = away > Lost && !keepsOn;
        tipped = Mathf.Max(tipped, Vector3.Angle(body.Up, Vector3.up));
        mast = Mathf.Max(mast, step.MastStrain);
        if (step.Anchor.Dragging) dragged += dt;
        stoneMoved = new Vector2(step.Anchor.Stone.x - stoneAt.x, step.Anchor.Stone.z - stoneAt.z).magnitude;
        bool sand = how is not (Left.Stone or Left.Dock);
        if (since <= 60f)
        {
            firstMoved = Mathf.Max(firstMoved, away);
            if (!high && water.Submerged > 0.02f) firstWet += dt;
            if (since > 3f)
            {
                lowFirst = Mathf.Min(lowFirst, body.position.y);
                highFirst = Mathf.Max(highFirst, body.position.y);
                firstLift = highFirst - lowFirst;
            }
            var w = skies.WindAt(now, body.position);
            windOffFirst += (w.x * out_.x + w.z * out_.y) * dt / 60f;
        }
        if (sand && soonDeep < 0f && deep > Wades)
        {
            soonDeep = since;
            var w = skies.WindAt(now, body.position);
            windOffGone = w.x * out_.x + w.z * out_.y;
            hsGone = sea.SignificantHeight;
            tideGone = sea.level;
        }
        if (soonFar < 0f && away > Far)
        {
            soonFar = since;
            if (soonDeep < 0f)
            {
                var w = skies.WindAt(now, body.position);
                windOffGone = w.x * out_.x + w.z * out_.y;
                hsGone = sea.SignificantHeight;
                tideGone = sea.level;
            }
        }
    }

    public void Read(int k)
    {
        awayAt[k] = (At - leftAt).magnitude;
        deepAt[k] = sea.level - isle.Height(At);
    }
}
