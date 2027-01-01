using System.Collections.Generic;
using UnityEngine;

// The raft under way as the page asks for her: the core's own boat (CoreBoat) on the core's own sea in the first trip's wind and gusts, stepped as the game steps her but half as often (she sails the same: asked.mjs), with up to four aboard; and the little that Unity's rigid bodies did and no plain file does: the ground under her logs, the posts she can lie against, the line that holds her until somebody takes the sheet, and the wind that turns once she has lain where it brought her (Lull). Run by .NET (Told) and, turned to JavaScript, by the page.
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

    public const float Step = CoreBody.PhysicsStep * 2f, SheetRate = 30f, Gathered = 0.14f, Lowers = 0.55f, Hoists = 0.35f;
    const int Disagrees = 20;
    const float LogsLow = -0.3f, GroundStiff = 14f, GroundEase = 5f, GroundRub = 0.9f, ShoveFast = 0.9f, BowOff = 0.5f, PostStiff = 22f, PostEase = 6f, Beside = 4f;

    public readonly CoreBoat boat;
    public readonly SeaWaves waves = new SeaWaves();
    public readonly WindGusts gusts = new WindGusts();
    public readonly List<Vector3> posts = new List<Vector3>();
    public System.Func<Vector2, float> bedAt;
    public SeaWeather weather;
    public const float ShoalFrom = 0.2f, ShoalTo = 3.2f, LeastSea = 0.15f;
    public bool aground, touching;
    public float gust = 1f;
    public const int Asks = 2;
    public int leg;
    public double turnsFrom = -1.0;
    public float share = 1f, lain, shoal = 1f;
    public bool turned, ownSheet, furled, tended, rowedByTwo, scrapes;
    public readonly List<Vector3> reefs = new List<Vector3>();
    public const float Lends = 0.35f, TrimmedWell = 16f, Scrapes = 2.6f, Dragged = 0.8f;
    public float beats;
    int stands;
    public float steerHeard, haulHeard;
    public Vector2 cay, home;
    public readonly List<Vector2> further = new List<Vector2>();
    Vector2 way;
    readonly int seed;
    readonly SeaWeather first;
    int legLaid;
    public float drawn, blown, puffed;

    public Afloat(int seed, SeaWeather weather, double clock, Vector3 at, float yaw)
    {
        this.seed = seed;
        this.weather = first = weather;
        waves.Build(seed, weather);
        waves.Advance(clock);
        var sea = new OpenSea(waves) { strength = weather.windStrength, every = Asks };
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
        public Vector2 ToTheVillage(int seed) => steering;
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
        return weather.Wind * (gust * share);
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

    public void Reef(float x, float z, float round) => reefs.Add(new Vector3(x, z, round));

    void Tends(float dt)
    {
        var sail = boat.step.Sail;
        bool well = tended && !boat.step.tied && !boat.step.MastBroken && !Low && !sail.SheetParted && Mathf.Abs(sail.sheet - sail.BestSheet()) < TrimmedWell;
        drawn = Mathf.MoveTowards(drawn, well || rowedByTwo ? 1f : 0f, dt * 0.4f);
        puffed = Mathf.MoveTowards(puffed, boat.step.tied || boat.step.MastBroken || Low || sail.SheetParted ? 0f : blown, dt * 0.5f);
        if (drawn + puffed > 0f) boat.body.AddForce(boat.body.Forward * (boat.body.Mass * Lends * (drawn + puffed) * share));
    }

    void OverReefs()
    {
        scrapes = false;
        var body = boat.body;
        foreach (var r in reefs)
        {
            float x = body.position.x - r.x, z = body.position.z - r.y;
            if (x * x + z * z < r.z * r.z) scrapes = true;
        }
        if (!scrapes) return;
        var v = body.velocity;
        float speed = Mathf.Sqrt(v.x * v.x + v.z * v.z);
        if (speed > Dragged) body.AddForce(new Vector3(v.x, 0f, v.z) * (-body.Mass * Scrapes * (speed - Dragged) / speed));
    }

    public void Post(float x, float z, float round) => posts.Add(new Vector3(x, z, round));

    public float Fold => Breakers.FoldAt(weather.windStrength);

    public void Whole()
    {
        if (boat.step.MastBroken) boat.step.StepMast(boat.design.sailArea);
        boat.step.Sail.set = 1f;
        furled = false;
    }

    public bool Low => boat.step.Sail.set < 0.5f;

    void Hands(float dt)
    {
        if (boat.step.MastBroken) return;
        var sail = boat.step.Sail;
        sail.set = Mathf.MoveTowards(sail.set, furled ? Gathered : 1f, dt * (furled ? Lowers : Hoists));
    }

    public void Put(float x, float z, float yaw)
    {
        CastOff();
        boat.body.position = new Vector3(x, 0f, z);
        boat.body.rotation = Quaternion.Euler(0f, yaw, 0f);
        boat.sea.AsksAnew();
        boat.LayOnSea();
    }

    public void Lies(float cayX, float cayZ, float homeX, float homeZ)
    {
        cay = new Vector2(cayX, cayZ);
        home = new Vector2(homeX, homeZ);
    }

    public void Further(float x, float z)
    {
        further.Add(new Vector2(x, z));
    }

    public const int ToHome = 0, Out = 1, HomeFromFurther = 2, MostFurther = 3, OutAnew = HomeFromFurther + MostFurther, Legs = OutAnew + MostFurther - 1;
    const int TheCay = -1;

    const float Touched = 6f, Leaves = 15f;
    public const float Faced = 0.9f;
    bool steered, chosen;

    bool GoesFurther => further.Count > 0;

    public static bool IsOut(int way) => way == Out || way >= OutAnew;

    static int Aims(int way) => way == Out ? 0 : way - OutAnew + 1;

    public bool Chooses(int side)
    {
        if (side < 0 || side >= further.Count || (At - home).magnitude > Lull.Near) return false;
        leg = OutTo(side);
        turnsFrom = -1.0;
        Blows(leg);
        chosen = true;
        return true;
    }

    void Faces()
    {
        var to = (Ends - At).normalized;
        var bow = boat.body.Forward;
        if (Vector2.Dot(new Vector2(bow.x, bow.z), to) > Faced || (At - home).magnitude > Lull.Near) chosen = false;
    }

    static int OutTo(int side) => side == 0 ? Out : OutAnew + side - 1;

    Vector2 FurtherOf(int way) => way - HomeFromFurther < further.Count ? further[way - HomeFromFurther] : home;

    Vector2 WindOf(int way)
    {
        if (way == ToHome) return first.windToward;
        if (!GoesFurther) return -first.windToward;
        if (!IsOut(way)) return (home - FurtherOf(way)).normalized;
        int side = (At - home).magnitude < Points ? TheCay : Side;
        return (further[side == TheCay ? Aims(way) % further.Count : side] - home).normalized;
    }

    public const float Clear = 40f, Points = 240f, Draws = 1.5f, DrawsNear = 5f;

    void DrawsRound(float dt)
    {
        if (!GoesFurther || leg == ToHome || boat.step.tied || (At - Begun).magnitude < (steered ? Leaves : Clear) || (At - Ends).magnitude < Clear) return;
        var to = Ends - At;
        float turns = steered && (At - home).magnitude < Points ? DrawsNear : Draws;
        float now = Mathf.Atan2(weather.windToward.x, weather.windToward.y) * Mathf.Rad2Deg, by = Mathf.DeltaAngle(now, Mathf.Atan2(to.x, to.y) * Mathf.Rad2Deg);
        float turned = (now + Mathf.Clamp(by, -turns * dt, turns * dt)) * Mathf.Deg2Rad;
        weather.windToward = new Vector2(Mathf.Sin(turned), Mathf.Cos(turned)) * weather.windToward.magnitude;
    }

    Vector2 At => new Vector2(boat.body.position.x, boat.body.position.z);

    int Side
    {
        get
        {
            var off = At - home;
            if (GoesFurther && !steered && IsOut(leg) && off.magnitude < Points) return Aims(leg) % further.Count;
            var bow = boat.body.Forward;
            var to = off.magnitude < Points ? new Vector2(bow.x, bow.z) : off;
            int side = TheCay;
            float most = Vector2.Dot(to, (cay - home).normalized);
            for (int i = 0; i < further.Count; i++)
            {
                float by = Vector2.Dot(to, (further[i] - home).normalized);
                if (by <= most) continue;
                most = by;
                side = i;
            }
            return side;
        }
    }

    Vector2 Ends => !IsOut(leg) ? home : Side == TheCay ? cay : further[Side];

    int Next(int way) => way == ToHome ? Out : !IsOut(way) ? OutTo((way - HomeFromFurther + 1) % Mathf.Max(1, further.Count)) : Side == TheCay ? ToHome : HomeFromFurther + Side;

    public void Told(int[] word, bool whole)
    {
        var step = boat.step;
        int is_ = word[HerWord.Is];
        step.Rudder.set = word[HerWord.Set] * 0.1f;
        step.Rudder.angle = word[HerWord.Oar] * 0.1f;
        steerHeard = word[HerWord.Steer] * 0.01f;
        haulHeard = ownSheet ? 0f : word[HerWord.Haul] * 0.01f;
        if (whole || !ownSheet) step.Sail.sheet = word[HerWord.Sheet] * 0.1f;
        step.Sail.SheetParted = (is_ & HerWord.Sheeted) == 0;
        bool noMast = (is_ & HerWord.NoMast) != 0;
        if (noMast && !step.MastBroken) step.BreakMast();
        stands = !noMast && step.MastBroken ? stands + 1 : 0;
        if (step.MastBroken && !noMast && (whole || stands > Disagrees)) Whole();
        furled = (is_ & HerWord.Furled) != 0;
        if (whole && !step.MastBroken) step.Sail.set = furled ? Gathered : 1f;
        if (whole) step.Sail.Show(word[HerWord.Boom] * 0.1f);
        leg = word[HerWord.Leg];
        turnsFrom = word[HerWord.Turns] < 0 ? -1.0 : word[HerWord.Turns] * 0.001;
        if ((is_ & HerWord.Tied) == 0) CastOff();
        else TiedAt(word[HerWord.Post] * 0.001f, word[HerWord.Post + 1] * 0.001f, word[HerWord.Slack] * 0.001f, (is_ & HerWord.ByTheStern) != 0);
        if (whole) boat.sea.AsksAnew();
    }

    public float SeaAt(float x, float z)
    {
        var at = new Vector2(x, z);
        float there = share * (bedAt != null ? Shelter(at) : 1f), here = share * shoal;
        return waves.Sample(at, 4, there / here).height;
    }

    public void Begins(int way)
    {
        leg = way;
        turnsFrom = -1.0;
        Blows(way);
    }

    void Blows(int way)
    {
        legLaid = way;
        steered = chosen = false;
        weather = first;
        if (way != ToHome) weather.windToward = WindOf(way);
        waves.Build(seed, weather);
        waves.Advance(boat.time);
        boat.sea.AsksAnew();
        turned = true;
    }

    public void Lingers(float dt)
    {
        if (turnsFrom >= 0.0) return;
        var to = Ends;
        var at = boat.body.position;
        var v = boat.body.velocity;
        way += (new Vector2(v.x, v.z) - way) * (dt / Lull.Steadies);
        lain = way.magnitude < Lull.Slow ? lain + dt : 0f;
        if (!Lull.Begins(lain, boat.crew.Count > 0, new Vector2(at.x - to.x, at.z - to.y).magnitude)) return;
        turnsFrom = boat.time;
        lain = 0f;
    }

    void Weathers()
    {
        double since = boat.time - turnsFrom;
        if (turnsFrom >= 0.0 && since >= Lull.Whole)
        {
            leg = Next(leg);
            turnsFrom = -1.0;
        }
        bool turning = turnsFrom >= 0.0;
        share = turning ? Lull.Share(since) : 1f;
        int blows = turning && Lull.Turned(since) ? Next(leg) : leg;
        if (blows != legLaid) Blows(blows);
        shoal = bedAt != null ? Shelter(new Vector2(boat.body.position.x, boat.body.position.z)) : 1f;
        waves.Calm(share * shoal);
    }

    public void CastOff() => boat.step.tied = false;

    public void Sheeted(float push, float dt)
    {
        var sail = boat.step.Sail;
        sail.sheet = Mathf.Clamp(sail.sheet + push * SheetRate * dt, sail.minBoom, sail.maxBoom);
    }

    public void SheetTo(float wanted, float dt)
    {
        var sail = boat.step.Sail;
        sail.sheet = Mathf.MoveTowards(sail.sheet, Mathf.Clamp(wanted, sail.minBoom, sail.maxBoom), SheetRate * 2f * dt);
    }

    public const float LongestLine = 25f;

    void Parts()
    {
        var post = boat.step.post;
        if (boat.step.tied && (new Vector2(post.x, post.z) - At).magnitude > boat.step.tieLength + LongestLine) CastOff();
    }

    public void Tick(float dt = Step)
    {
        aground = touching = false;
        Parts();
        Weathers();
        if (chosen) Faces();
        steered |= !chosen && !boat.step.tied && Mathf.Abs(boat.step.Rudder.angle) > Touched;
        DrawsRound(dt);
        Hands(dt);
        if (bedAt != null) Ground(dt);
        if (posts.Count > 0) Posts();
        Tends(dt);
        if (reefs.Count > 0) OverReefs();
        boat.Tick(dt);
    }

    public float Shelter(Vector2 at) => Mathf.Lerp(LeastSea, 1f, (-bedAt(at) - ShoalFrom) / (ShoalTo - ShoalFrom));

    Vector3 Corner(int i) => new Vector3((i % 3 - 1) * boat.design.beam * 0.48f, LogsLow, (i / 3 - 1) * boat.design.length * 0.5f);

    Vector2 Begun => leg == ToHome ? cay : IsOut(leg) ? home : FurtherOf(leg);

    bool Shoves => (leg == ToHome || GoesFurther) && !boat.step.tied && !Low && boat.crew.Count > 0 && (At - Begun).magnitude < Lull.Near;

    void ShovesOff()
    {
        var body = boat.body;
        var way = new Vector3(weather.windToward.x, 0f, weather.windToward.y).normalized;
        var ahead = body.Forward;
        float off = Vector3.Dot(ahead, way), side = ahead.x * way.z - ahead.z * way.x;
        body.AddForce(way * (body.Mass * Mathf.Max(0f, ShoveFast - Vector3.Dot(body.velocity, way)) * 2f));
        if (off < 0.8f && !(steered && GoesFurther)) body.AddTorque(new Vector3(0f, (side > 0f ? -1f : 1f) * body.Mass * Mathf.Max(0f, 0.5f - Mathf.Abs(body.angularVelocity.y)) * 4f, 0f));
    }

    void Ground(float dt)
    {
        bool shoves = Shoves;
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
            var rub = speed > 1e-4f ? along * (-Mathf.Min((shoves ? 0.1f : 1f) * GroundRub * up, share * speed / dt * 0.5f) / speed) : Vector3.zero;
            body.AddForceAtPosition(new Vector3(rub.x, up, rub.z), at);
        }
        if (shoves && (chosen || aground || touching || Vector3.Dot(body.Forward, new Vector3(weather.windToward.x, 0f, weather.windToward.y).normalized) < BowOff)) ShovesOff();
    }

    void Posts()
    {
        var body = boat.body;
        float wide = boat.design.beam * 0.5f, length = boat.design.length * 0.5f;
        foreach (var post in posts)
        {
            if (Mathf.Abs(post.x - body.position.x) > Beside || Mathf.Abs(post.y - body.position.z) > Beside) continue;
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
