using System.Collections.Generic;
using UnityEngine;

// The raft under way as the page asks for her: the core's own boat (CoreBoat) on the core's own sea in the first trip's wind and gusts, stepped as the game steps her, with one sailor or two aboard; and the little that Unity's rigid bodies did and no plain file does: the ground under her logs, the posts she can lie against, and the line that holds her until somebody takes the sheet. Run by .NET (Told) and, turned to JavaScript, by the page.
public sealed class Afloat
{
    public sealed class Sailor : ICrew
    {
        public Vector3 Place { get; set; }
        public bool HasTiller { get; set; }
        public float Steer { get; set; }
        public float Throttle => 0f;
        public float OarPort { get; set; }
        public float OarStarboard { get; set; }
        public bool Bailing => false;
        public float Anchoring => 0f;
        public float High { get; set; } = BoatWeight.CrewHigh;
    }

    public const float Step = CoreBody.PhysicsStep, SheetRate = 30f;
    const float LogsLow = -0.3f, GroundStiff = 14f, GroundEase = 5f, GroundRub = 0.9f, PostStiff = 22f, PostEase = 6f;

    public readonly CoreBoat boat;
    public readonly SeaWaves waves = new SeaWaves();
    public readonly WindGusts gusts = new WindGusts();
    public readonly List<Vector3> posts = new List<Vector3>();
    public System.Func<Vector2, float> bedAt;
    public SeaWeather weather;
    public const float ShoalFrom = 0.2f, ShoalTo = 3.2f, LeastSea = 0.15f;
    public bool aground, touching;
    public float gust = 1f;
    readonly int seed;

    public Afloat(int seed, SeaWeather weather, double clock, Vector3 at, float yaw)
    {
        this.seed = seed;
        this.weather = weather;
        waves.Build(seed, weather);
        waves.Advance(clock);
        var sea = new OpenSea(waves) { strength = weather.windStrength };
        boat = new CoreBoat(BoatDesign.Raft, sea, at, yaw) { time = clock };
        boat.windAt = Wind;
        boat.LayOnSea();
        boat.step.Sail.set = 1f;
        boat.step.Sail.SheetParted = true;
    }

    sealed class SkyTold : ISkyPlan
    {
        public Vector2 steering;
        public Vector2 Steering(int seed) => steering;
        public LaneEnds Lane(int seed) => new LaneEnds(Vector2.zero, Vector2.zero, false);
    }

    public static Afloat Told(float[] t)
    {
        if (!SkyFaces.PlanFilled) SkyFaces.FillPlan(new SkyTold { steering = new Vector2(t[13], t[14]) });
        return new Afloat((int)t[0], new SeaWeather { windStrength = t[1], gusts = t[2], windToward = new Vector2(t[3], t[4]), swellHeight = t[5], swellLength = t[6], swellToward = new Vector2(t[7], t[8]) }, t[9], new Vector3(t[10], 0f, t[11]), t[12]);
    }

    public Vector3 Wind(Vector3 at)
    {
        gusts.Set(seed, boat.time);
        gust = gusts.At(at, weather.gusts);
        return weather.Wind * gust;
    }

    public Sailor Aboard(Vector3 place)
    {
        var s = new Sailor { Place = place };
        boat.crew.Add(s);
        return s;
    }

    public void Ashore(Sailor s) => boat.crew.Remove(s);

    public void Tied(Vector3 post, float slack, bool byTheStern = false)
    {
        boat.step.tied = true;
        boat.step.post = post;
        boat.step.tieLength = slack;
        boat.step.painterCleat = new Vector3(0f, 0.05f, boat.design.length * (byTheStern ? -0.48f : 0.42f));
    }

    public void TiedAt(float x, float z, float slack, bool byTheStern) => Tied(new Vector3(x, 1f, z), slack, byTheStern);

    public void Post(float x, float z, float round) => posts.Add(new Vector3(x, z, round));

    public float Fold => Breakers.FoldAt(weather.windStrength);

    public void Whole()
    {
        if (boat.step.MastBroken) boat.step.StepMast(boat.design.sailArea);
        boat.step.Sail.set = 1f;
    }

    public void Put(float x, float z, float yaw)
    {
        CastOff();
        boat.body.position = new Vector3(x, 0f, z);
        boat.body.rotation = Quaternion.Euler(0f, yaw, 0f);
        boat.LayOnSea();
    }

    public void CastOff() => boat.step.tied = false;

    public void Sheeted(float push, float dt)
    {
        var sail = boat.step.Sail;
        sail.sheet = Mathf.Clamp(sail.sheet + push * SheetRate * dt, sail.minBoom, sail.maxBoom);
    }

    public void Tick()
    {
        aground = touching = false;
        if (bedAt != null && boat.sea.shelter == null) boat.sea.shelter = Shelter;
        if (bedAt != null) Ground();
        if (posts.Count > 0) Posts();
        boat.Tick(Step);
    }

    public float Shelter(Vector2 at) => Mathf.Lerp(LeastSea, 1f, (-bedAt(at) - ShoalFrom) / (ShoalTo - ShoalFrom));

    Vector3 Corner(int i) => new Vector3((i % 3 - 1) * boat.design.beam * 0.48f, LogsLow, (i / 3 - 1) * boat.design.length * 0.5f);

    void Ground()
    {
        var body = boat.body;
        for (int i = 0; i < 9; i++)
        {
            var at = body.TransformPoint(Corner(i));
            float deep = bedAt(new Vector2(at.x, at.z)) - at.y;
            if (deep <= 0f) continue;
            aground = true;
            float share = body.Mass / 9f;
            var v = body.GetPointVelocity(at);
            float up = Mathf.Max(0f, share * (GroundStiff * 9.81f * deep - GroundEase * v.y));
            var along = new Vector3(v.x, 0f, v.z);
            float speed = along.magnitude;
            var rub = speed > 1e-4f ? along * (-Mathf.Min(GroundRub * up, share * speed / Step * 0.5f) / speed) : Vector3.zero;
            body.AddForceAtPosition(new Vector3(rub.x, up, rub.z), at);
        }
    }

    void Posts()
    {
        var body = boat.body;
        float wide = boat.design.beam * 0.5f, length = boat.design.length * 0.5f;
        foreach (var post in posts)
        {
            var from = body.InverseTransformPoint(new Vector3(post.x, body.position.y, post.y));
            float x = Mathf.Abs(from.x) - wide - post.z, z = Mathf.Abs(from.z) - length - post.z;
            if (x >= 0f || z >= 0f) continue;
            touching = true;
            bool side = x > z;
            float deep = side ? -x : -z;
            var away = side ? new Vector3(-Mathf.Sign(from.x), 0f, 0f) : new Vector3(0f, 0f, -Mathf.Sign(from.z));
            var at = body.TransformPoint(new Vector3(Mathf.Clamp(from.x, -wide, wide), 0f, Mathf.Clamp(from.z, -length, length)));
            var way = body.TransformDirection(away);
            float push = body.Mass * Mathf.Max(0f, PostStiff * deep - PostEase * Vector3.Dot(body.GetPointVelocity(at), way));
            body.AddForceAtPosition(way * push, at);
        }
    }
}
